using System.Text.Json;
using PixelOffice.Core.Office;
using PixelOffice.Core.Storage;

namespace PixelOffice.Core.Monitoring;

/// <summary>Observa os agentes em segundo plano e publica o retrato atual do escritório.</summary>
public sealed class AgentMonitor(
    string claudeDirectory,
    Func<CancellationToken, Task<IReadOnlyList<ClaudeSession>?>> readSessions,
    AgentHistory history,
    TimeProvider timeProvider) : IDisposable
{
    public static readonly TimeSpan SleepAfter = TimeSpan.FromMinutes(10);
    public static readonly TimeSpan KeepStaleDataFor = TimeSpan.FromSeconds(30);
    public static readonly TimeSpan AbandonedSubagentAfter = TimeSpan.FromMinutes(30);

    // O arquivo com o tipo do subagente pode surgir um instante depois do transcript.
    private static readonly TimeSpan WaitForMetadata = TimeSpan.FromSeconds(5);

    private static readonly TimeSpan TranscriptInterval = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan SessionInterval = TimeSpan.FromSeconds(2);

    private readonly CancellationTokenSource _stop = new();
    private readonly SeatMap _seats = new(timeProvider);
    private readonly Dictionary<string, string> _transcriptPaths = [];
    private Dictionary<string, TranscriptTail> _tails = [];
    private IReadOnlyList<ClaudeSession> _sessions = [];
    private DateTimeOffset? _lastSuccess;
    private volatile OfficeSnapshot _snapshot = OfficeSnapshot.Loading;
    private Task? _loop;

    public OfficeSnapshot Snapshot => _snapshot;

    public static string DefaultClaudeDirectory =>
        Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR") is { Length: > 0 } custom
            ? custom
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".claude");

    public void Start() => _loop ??= Task.Run(RunAsync);

    public void Dispose()
    {
        _stop.Cancel();
        _loop?.Wait(TimeSpan.FromMilliseconds(500));
    }

    /// <summary>Recebe o resultado de uma consulta de sessões; <c>null</c> indica falha.</summary>
    public void UpdateSessions(IReadOnlyList<ClaudeSession>? sessions)
    {
        var now = timeProvider.GetUtcNow();
        if (sessions is not null)
        {
            _sessions = sessions;
            _lastSuccess = now;
        }
        else if (_lastSuccess is null || now - _lastSuccess > KeepStaleDataFor)
        {
            _sessions = [];
            _lastSuccess = null;
        }
    }

    /// <summary>Lê as novidades dos transcripts e publica um novo retrato.</summary>
    public void Refresh()
    {
        var tails = new Dictionary<string, TranscriptTail>();
        var agents = new List<Agent>();
        foreach (var session in _sessions)
        {
            var transcript = FindTranscript(session.SessionId);
            if (transcript is null && IsUnused(session))
            {
                continue;
            }

            var tail = transcript is null ? null : ReadTail(transcript, tails);
            agents.Add(new Agent(
                session.Key, session.Project, session.Name, false, StateOf(session, tail), session.StartedAt));

            if (transcript is not null)
            {
                agents.AddRange(ReadSubagents(session, transcript, tails));
            }
        }

        _tails = tails;
        _snapshot = _lastSuccess is null
            ? _seats.Assign([], DataStatus.Unavailable)
            : _seats.Assign(history.Assign([.. agents.DistinctBy(agent => agent.Key)]), DataStatus.Ready);
    }

    private async Task RunAsync()
    {
        Task<IReadOnlyList<ClaudeSession>?>? query = null;
        var nextQuery = 0L;
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                if (query is null && Environment.TickCount64 >= nextQuery)
                {
                    nextQuery = Environment.TickCount64 + (long)SessionInterval.TotalMilliseconds;
                    query = readSessions(_stop.Token);
                }

                if (query is { IsCompleted: true })
                {
                    var completed = query;
                    query = null;
                    UpdateSessions(completed.IsCompletedSuccessfully ? completed.Result : null);
                    Refresh();
                }
                else if (_lastSuccess is not null)
                {
                    Refresh();
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Arquivo em uso ou removido: a próxima volta tenta de novo.
            }

            await Task.Delay(TranscriptInterval, _stop.Token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }

        if (query is not null)
        {
            // Aguarda a consulta encerrar o processo que abriu.
            await ((Task)query).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private AgentState StateOf(ClaudeSession session, TranscriptTail? tail) => session.Activity switch
    {
        SessionActivity.WaitingPermission => AgentState.WaitingPermission,
        SessionActivity.WaitingAnswer => AgentState.WaitingAnswer,
        SessionActivity.Busy => tail?.State ?? AgentState.Working,
        _ => timeProvider.GetUtcNow() - (tail?.LastActivity ?? session.StartedAt) >= SleepAfter
            ? AgentState.Sleeping
            : AgentState.Idle,
    };

    // O transcript nasce com a primeira mensagem. A extensão do VS Code, por exemplo, abre sessões que podem
    // nunca ser usadas. Sem um UUID, não há como saber se a conversa existe.
    private static bool IsUnused(ClaudeSession session) =>
        session.Activity == SessionActivity.Idle && Guid.TryParseExact(session.SessionId, "D", out _);

    private string? FindTranscript(string? sessionId)
    {
        // Só um UUID vira parte de um caminho.
        if (!Guid.TryParseExact(sessionId, "D", out _))
        {
            return null;
        }

        if (_transcriptPaths.TryGetValue(sessionId, out var known))
        {
            return known;
        }

        var projects = new DirectoryInfo(Path.Combine(claudeDirectory, "projects"));
        if (!projects.Exists)
        {
            return null;
        }

        var found = projects.EnumerateDirectories()
            .Select(project => Path.Combine(project.FullName, sessionId + ".jsonl"))
            .Where(File.Exists)
            .MaxBy(File.GetLastWriteTimeUtc);
        if (found is not null)
        {
            _transcriptPaths[sessionId] = found;
        }

        return found;
    }

    private IEnumerable<Agent> ReadSubagents(
        ClaudeSession session, string transcript, Dictionary<string, TranscriptTail> tails)
    {
        var folder = new DirectoryInfo(Path.Combine(Path.ChangeExtension(transcript, null), "subagents"));
        if (!folder.Exists)
        {
            yield break;
        }

        var oldest = timeProvider.GetUtcNow() - AbandonedSubagentAfter;
        if (session.StartedAt > oldest)
        {
            oldest = session.StartedAt;
        }

        foreach (var file in folder.EnumerateFiles("agent-*.jsonl", SearchOption.AllDirectories))
        {
            if (file.LastWriteTimeUtc < oldest.UtcDateTime)
            {
                continue;
            }

            var metadata = ReadMetadata(file.FullName);
            if (metadata is { Finished: true }
                || (metadata is null && timeProvider.GetUtcNow() - file.CreationTimeUtc < WaitForMetadata))
            {
                continue;
            }

            if (ReadTail(file.FullName, tails) is { TurnEnded: false } tail)
            {
                yield return new Agent(
                    file.FullName, session.Project, session.Name, true, tail.State, file.CreationTimeUtc)
                {
                    Type = metadata?.Type ?? "",
                };
            }
        }
    }

    /// <returns>Os dados do subagente, ou <c>null</c> se o arquivo não existe ou é inválido.</returns>
    private static (bool Finished, string? Type)? ReadMetadata(string transcript)
    {
        try
        {
            using var stream = new FileStream(
                Path.ChangeExtension(transcript, ".meta.json"),
                FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var document = JsonDocument.Parse(stream);
            return (document.RootElement.IsTrue("finished"), document.RootElement.Text("agentType"));
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    private TranscriptTail? ReadTail(string path, Dictionary<string, TranscriptTail> tails)
    {
        var tail = _tails.GetValueOrDefault(path) ?? new TranscriptTail(path);
        try
        {
            tail.ReadNew();
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Mantém o último estado conhecido.
        }

        tails[path] = tail;
        return tail;
    }
}
