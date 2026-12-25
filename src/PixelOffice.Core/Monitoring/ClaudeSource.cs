using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <summary>Sessões do Claude Code e os subagentes delas.</summary>
public sealed class ClaudeSource(
    string directory,
    Func<CancellationToken, Task<IReadOnlyList<ClaudeSession>?>> readSessions,
    TimeProvider timeProvider) : AgentSource(timeProvider)
{
    public static readonly TimeSpan KeepStaleDataFor = TimeSpan.FromSeconds(30);

    private static readonly TimeSpan SessionInterval = TimeSpan.FromSeconds(2);

    private IReadOnlyList<ClaudeSession> _sessions = [];
    private DateTimeOffset? _lastSuccess;
    private Task<IReadOnlyList<ClaudeSession>?>? _query;
    private long _nextQuery;

    public static string DefaultDirectory => FolderOf("CLAUDE_CONFIG_DIR", ".claude");

    /// <summary>Se alguma consulta já terminou, com sucesso ou não.</summary>
    public bool HasAnswered { get; private set; }

    /// <summary>Se não há dados recentes das sessões.</summary>
    public bool HasFailed => HasAnswered && _lastSuccess is null;

    /// <summary>Recolhe a consulta de sessões que terminou e, se for a hora, inicia outra.</summary>
    /// <param name="enabled">Se <c>false</c>, só descarta a consulta que estava em andamento.</param>
    public void Poll(bool enabled, CancellationToken stop)
    {
        if (_query is { IsCompleted: true } completed)
        {
            _query = null;
            if (enabled)
            {
                UpdateSessions(completed.IsCompletedSuccessfully ? completed.Result : null);
            }
        }

        if (enabled && _query is null && Environment.TickCount64 >= _nextQuery)
        {
            _nextQuery = Environment.TickCount64 + (long)SessionInterval.TotalMilliseconds;
            _query = readSessions(stop);
        }
    }

    /// <summary>Aguarda a consulta encerrar o processo que abriu.</summary>
    public async Task WaitQueryAsync()
    {
        if (_query is not null)
        {
            await ((Task)_query).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    /// <summary>Recebe o resultado de uma consulta de sessões; <c>null</c> indica falha.</summary>
    public void UpdateSessions(IReadOnlyList<ClaudeSession>? sessions)
    {
        HasAnswered = true;
        if (sessions is not null)
        {
            _sessions = sessions;
            _lastSuccess = Now;
        }
        else if (_lastSuccess is null || Now - _lastSuccess > KeepStaleDataFor)
        {
            _sessions = [];
            _lastSuccess = null;
        }
    }

    public override void Reset()
    {
        base.Reset();
        _sessions = [];
        _lastSuccess = null;
        HasAnswered = false;
    }

    protected override IEnumerable<Agent> ReadAgents()
    {
        foreach (var session in _sessions)
        {
            var transcript = FindTranscript(Path.Combine(directory, "projects"), "", session.SessionId);
            if (transcript is null && IsUnused(session))
            {
                continue;
            }

            var activity = transcript is null
                ? null
                : ReadTail(transcript, path => new ClaudeTranscript(path))?.Activity;
            var agent = new Agent(
                session.Key, session.Project, session.Name, false, StateOf(session, activity), session.StartedAt)
            {
                Model = activity?.Model ?? "",
            };
            yield return agent;

            if (transcript is null)
            {
                continue;
            }

            var subagents = Path.Combine(Path.ChangeExtension(transcript, null), "subagents");
            foreach (var subagent in ReadSubagents(
                subagents, agent, metadata => metadata.IsTrue("finished"), path => new ClaudeTranscript(path)))
            {
                yield return subagent;
            }
        }
    }

    private AgentState StateOf(ClaudeSession session, AgentActivity? activity) => session.Activity switch
    {
        SessionActivity.WaitingPermission => AgentState.WaitingPermission,
        SessionActivity.WaitingAnswer => AgentState.WaitingAnswer,
        SessionActivity.Busy => activity?.State ?? AgentState.Working,
        _ => RestingState(activity?.LastActivity ?? session.StartedAt),
    };

    // O transcript nasce com a primeira mensagem. A extensão do VS Code, por exemplo, abre sessões que podem
    // nunca ser usadas. Sem um UUID, não há como saber se a conversa existe.
    private static bool IsUnused(ClaudeSession session) =>
        session.Activity == SessionActivity.Idle && Guid.TryParseExact(session.SessionId, "D", out _);
}
