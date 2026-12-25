using System.Text.Json;
using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <summary>Agentes de uma ferramenta. Guarda os transcripts abertos entre uma leitura e outra.</summary>
public abstract class AgentSource(TimeProvider timeProvider)
{
    public static readonly TimeSpan SleepAfter = TimeSpan.FromMinutes(10);
    public static readonly TimeSpan AbandonedSubagentAfter = TimeSpan.FromMinutes(30);

    private static readonly TimeSpan WaitForMetadata = TimeSpan.FromSeconds(5);

    private readonly Dictionary<string, string> _transcriptPaths = [];
    private Dictionary<string, TranscriptTail> _tails = [];
    private Dictionary<string, TranscriptTail> _tailsInUse = [];
    private IReadOnlyList<Agent> _agents = [];

    protected DateTimeOffset Now => timeProvider.GetUtcNow();

    /// <summary>Lê as novidades dos transcripts. Se os arquivos falharem, repete a última leitura.</summary>
    public IReadOnlyList<Agent> Read()
    {
        _tailsInUse = [];
        try
        {
            _agents = [.. ReadAgents()];
            _tails = _tailsInUse;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Arquivo em uso ou removido: a próxima leitura tenta de novo.
        }

        return _agents;
    }

    /// <summary>Esquece o que foi lido, para não mostrar dados antigos quando a ferramenta for reativada.</summary>
    public virtual void Reset()
    {
        _tails = [];
        _agents = [];
    }

    protected abstract IEnumerable<Agent> ReadAgents();

    protected AgentState RestingState(DateTimeOffset since) =>
        Now - since >= SleepAfter ? AgentState.Sleeping : AgentState.Idle;

    /// <param name="projects">Pasta que tem uma subpasta para cada projeto.</param>
    /// <param name="folder">Pasta dos transcripts dentro do projeto; vazio se for a própria.</param>
    protected string? FindTranscript(string projects, string folder, string? sessionId)
    {
        // Só um UUID vira parte de um caminho.
        if (!Guid.TryParseExact(sessionId, "D", out _))
        {
            return null;
        }

        // A sessão pode mudar de pasta, como ao entrar em uma worktree, e a conversa vai junto.
        if (_transcriptPaths.TryGetValue(sessionId, out var known) && File.Exists(known))
        {
            return known;
        }

        var root = new DirectoryInfo(projects);
        if (!root.Exists)
        {
            return null;
        }

        var found = root.EnumerateDirectories()
            .Select(project => Path.Combine(project.FullName, folder, sessionId + ".jsonl"))
            .Where(File.Exists)
            .MaxBy(File.GetLastWriteTimeUtc);
        if (found is not null)
        {
            _transcriptPaths[sessionId] = found;
        }

        return found;
    }

    /// <returns>O transcript atualizado, ou <c>null</c> se ele não existe mais.</returns>
    protected T? ReadTail<T>(string path, Func<string, T> open)
        where T : TranscriptTail
    {
        var tail = _tails.GetValueOrDefault(path) as T ?? open(path);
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

        _tailsInUse[path] = tail;
        return tail;
    }

    /// <summary>Lê os subagentes em execução que têm transcript próprio.</summary>
    protected IEnumerable<Agent> ReadSubagents(
        string path,
        Agent session,
        Func<JsonElement, bool> isFinished,
        Func<string, TranscriptTail> open)
    {
        var folder = new DirectoryInfo(path);
        if (!folder.Exists)
        {
            yield break;
        }

        var oldest = Now - AbandonedSubagentAfter;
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

            var metadata = ReadJson(
                Path.ChangeExtension(file.FullName, ".meta.json"),
                root => ((bool Finished, string? Type, string? Model)?)
                    (isFinished(root), root.Text("agentType"), root.Text("model")));
            if (metadata is { Finished: true }
                || (metadata is null && Now - file.CreationTimeUtc < WaitForMetadata))
            {
                continue;
            }

            if (ReadTail(file.FullName, open)?.Activity is { TurnEnded: false } activity)
            {
                yield return session with
                {
                    Key = file.FullName,
                    IsSubagent = true,
                    State = activity.State,
                    StartedAt = file.CreationTimeUtc,
                    Type = metadata?.Type ?? "",
                    Model = activity.Model is { Length: > 0 } model ? model : metadata?.Model ?? "",
                };
            }
        }
    }

    /// <returns>O que <paramref name="read"/> extrair, ou <c>default</c> se o arquivo falta ou é inválido.</returns>
    protected static T? ReadJson<T>(string path, Func<JsonElement, T?> read)
    {
        try
        {
            using var stream = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var document = JsonDocument.Parse(stream);
            return read(document.RootElement);
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return default;
        }
    }

    protected static string FolderOf(string variable, string name) =>
        Environment.GetEnvironmentVariable(variable) is { Length: > 0 } custom
            ? custom
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), name);

    protected static string ProjectOf(string? directory) =>
        Path.GetFileName((directory ?? "").TrimEnd('\\', '/'));
}
