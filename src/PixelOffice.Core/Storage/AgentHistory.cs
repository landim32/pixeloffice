using PixelOffice.Core.Office;

namespace PixelOffice.Core.Storage;

/// <summary>Agente guardado no histórico, com o seu personagem.</summary>
/// <param name="LastRun">Início da instância mais recente.</param>
/// <param name="DeletedAt">
/// Se excluído, quando. O registro continua valendo só para as instâncias iniciadas antes disso.
/// </param>
/// <param name="Model">Modelo de IA da instância mais recente, se conhecido.</param>
public sealed record AgentRecord(
    string Name,
    bool IsSubagent,
    int Character,
    DateTimeOffset LastRun,
    DateTimeOffset? DeletedAt = null,
    string? Model = null)
{
    internal bool IsOf(Agent agent) =>
        IsSubagent == agent.IsSubagent && string.Equals(Name, agent.Name, StringComparison.OrdinalIgnoreCase);

    /// <summary>Indica se o registro foi excluído quando a instância já estava em execução.</summary>
    internal bool WasDeletedDuring(Agent agent) => IsOf(agent) && agent.StartedAt < DeletedAt;
}

/// <summary>
/// Histórico de agentes, em <c>agents.json</c>. Liga cada agente a um personagem até o usuário excluí-lo.
/// </summary>
public sealed class AgentHistory(string folder, TimeProvider timeProvider)
{
    private static readonly TimeSpan RetrySaveAfter = TimeSpan.FromSeconds(30);

    private readonly JsonFile<List<AgentRecord>> _file = new(Path.Combine(folder, "agents.json"));
    private List<AgentRecord> _records = [];
    private DateTimeOffset? _saveFailedAt;

    /// <summary>Agentes registrados, dos mais recentes para os mais antigos.</summary>
    public IReadOnlyList<AgentRecord> List()
    {
        Load();
        return
        [
            .. _records
                .Where(record => record.DeletedAt is null)
                .OrderByDescending(record => record.LastRun)
                .ThenBy(record => record.Name, StringComparer.OrdinalIgnoreCase),
        ];
    }

    /// <summary>Registra os agentes em execução e devolve cada um com o seu personagem.</summary>
    public IReadOnlyList<Agent> Assign(IReadOnlyCollection<Agent> agents)
    {
        Load();
        var updated = Apply(_records, agents);
        var retry = _saveFailedAt is { } failedAt && timeProvider.GetUtcNow() - failedAt >= RetrySaveAfter;
        if (retry || !updated.SequenceEqual(_records))
        {
            var saved = _file.TryUpdate(stored => updated = Apply(WithUnsaved(Valid(stored)), agents));
            _records = updated;
            _saveFailedAt = saved ? null : timeProvider.GetUtcNow();
        }

        return [.. agents.Select(agent => agent with { Character = CharacterOf(agent) })];
    }

    /// <summary>
    /// Exclui um agente. As instâncias em execução mantêm o personagem; a próxima recebe outro sorteio.
    /// </summary>
    /// <returns><c>false</c> se não foi possível gravar.</returns>
    public bool TryDelete(AgentRecord agent) =>
        TryChange(agent, record => record with { DeletedAt = timeProvider.GetUtcNow() });

    /// <summary>Troca o personagem de um agente, inclusive nas instâncias em execução.</summary>
    /// <returns><c>false</c> se não foi possível gravar.</returns>
    public bool TrySetCharacter(AgentRecord agent, int character) =>
        TryChange(agent, record => record with { Character = character });

    private bool TryChange(AgentRecord agent, Func<AgentRecord, AgentRecord> change)
    {
        List<AgentRecord> updated = [];
        var saved = _file.TryUpdate(stored => updated =
        [
            .. Valid(stored).Select(record =>
                record.DeletedAt is null
                && record.IsSubagent == agent.IsSubagent
                && string.Equals(record.Name, agent.Name, StringComparison.OrdinalIgnoreCase)
                    ? change(record)
                    : record),
        ]);
        if (saved)
        {
            _records = updated;
        }

        return saved;
    }

    private static List<AgentRecord> Valid(List<AgentRecord>? stored) =>
    [
        .. (stored ?? []).Where(record =>
            record is { Name: not null, Character: >= 0 and < Agent.CharacterCount }),
    ];

    private void Load()
    {
        // Sem conseguir gravar, vale o que está na memória.
        if (_saveFailedAt is null && _file.TryReadChange(out var stored))
        {
            _records = Valid(stored);
        }
    }

    private List<AgentRecord> WithUnsaved(List<AgentRecord> stored) => _saveFailedAt is null
        ? stored
        : [.. stored, .. _records.Where(mine => !stored.Any(record =>
            record.IsSubagent == mine.IsSubagent
            && string.Equals(record.Name, mine.Name, StringComparison.OrdinalIgnoreCase)))];

    private List<AgentRecord> Apply(List<AgentRecord> records, IReadOnlyCollection<Agent> agents)
    {
        // Um registro excluído só é necessário enquanto houver uma instância anterior à exclusão.
        var updated = records
            .Where(record => record.DeletedAt is null || agents.Any(record.WasDeletedDuring))
            .ToList();
        foreach (var agent in agents.OrderBy(agent => agent.StartedAt).ThenBy(agent => agent.Key, StringComparer.Ordinal))
        {
            if (updated.Any(record => record.WasDeletedDuring(agent)))
            {
                continue;
            }

            var index = updated.FindIndex(record => record.DeletedAt is null && record.IsOf(agent));
            if (index < 0)
            {
                var startedAt = agent.StartedAt > DateTimeOffset.UnixEpoch ? agent.StartedAt : timeProvider.GetUtcNow();
                index = updated.Count;
                updated.Add(new AgentRecord(agent.Name, agent.IsSubagent, DrawCharacter(updated), startedAt));
            }
            else if (agent.StartedAt > updated[index].LastRun)
            {
                updated[index] = updated[index] with { LastRun = agent.StartedAt };
            }

            var isLatest = agent.StartedAt >= updated[index].LastRun || agent.StartedAt <= DateTimeOffset.UnixEpoch;
            if (isLatest && agent.Model.Length > 0)
            {
                updated[index] = updated[index] with { Model = agent.Model };
            }
        }

        return updated;
    }

    /// <summary>Sorteia um personagem entre os menos usados.</summary>
    private static int DrawCharacter(List<AgentRecord> records)
    {
        var uses = new int[Agent.CharacterCount];
        foreach (var record in records.Where(record => record.DeletedAt is null))
        {
            uses[record.Character]++;
        }

        var leastUsed = Enumerable.Range(0, uses.Length).Where(character => uses[character] == uses.Min()).ToArray();
        return leastUsed[Random.Shared.Next(leastUsed.Length)];
    }

    private int CharacterOf(Agent agent) =>
        (_records.Where(record => record.WasDeletedDuring(agent)).MinBy(record => record.DeletedAt)
            ?? _records.First(record => record.DeletedAt is null && record.IsOf(agent))).Character;
}
