namespace PixelOffice.Core.Office;

/// <summary>
/// Distribui os agentes pelos lugares e dá um visual a cada instância. Quem continua visível mantém os
/// dois.
/// </summary>
public sealed class SeatMap
{
    public const int MaxVisibleAgents = 9;

    private readonly string?[] _keys = new string?[MaxVisibleAgents];
    private readonly int[] _characters = new int[MaxVisibleAgents];
    private readonly int[] _variants = new int[MaxVisibleAgents];

    public OfficeSnapshot Assign(IReadOnlyCollection<Agent> agents, DataStatus status)
    {
        var visible = agents
            .OrderBy(Priority)
            .ThenBy(agent => Array.IndexOf(_keys, agent.Key) < 0)
            .ThenBy(agent => agent.StartedAt)
            .ThenBy(agent => agent.Key, StringComparer.Ordinal)
            .Take(MaxVisibleAgents)
            .ToDictionary(agent => agent.Key);

        var seats = new Agent?[MaxVisibleAgents];
        var changed = new List<int>();
        for (var i = 0; i < seats.Length; i++)
        {
            if (_keys[i] is { } key && visible.Remove(key, out var seated))
            {
                seats[i] = seated with { Variant = _variants[i] };
                if (seated.Character != _characters[i])
                {
                    changed.Add(i);
                }
            }
        }

        // Quem trocou de personagem escolhe o visual de novo, sem contar os que ainda não escolheram.
        var waiting = changed.ConvertAll(i => seats[i]!);
        changed.ForEach(i => seats[i] = null);
        foreach (var (i, agent) in changed.Zip(waiting))
        {
            seats[i] = agent with { Variant = FreeVariant(agent.Character, seats) };
        }

        foreach (var newcomer in visible.Values.OrderBy(Priority).ThenBy(agent => agent.StartedAt))
        {
            seats[Array.IndexOf(seats, null)] = newcomer with { Variant = FreeVariant(newcomer.Character, seats) };
        }

        for (var i = 0; i < seats.Length; i++)
        {
            _keys[i] = seats[i]?.Key;
            _characters[i] = seats[i]?.Character ?? 0;
            _variants[i] = seats[i]?.Variant ?? 0;
        }

        return new OfficeSnapshot(seats, Math.Max(0, agents.Count - MaxVisibleAgents), status);
    }

    /// <summary>
    /// Escolhe o visual menos usado entre os visíveis com o mesmo personagem; no empate, o primeiro, que
    /// é o original.
    /// </summary>
    private static int FreeVariant(int character, IEnumerable<Agent?> seats)
    {
        var uses = new int[Agent.VariantCount];
        foreach (var agent in seats)
        {
            if (agent?.Character == character)
            {
                uses[agent.Variant]++;
            }
        }

        return Array.IndexOf(uses, uses.Min());
    }

    private static int Priority(Agent agent) => agent.IsWaiting ? 0 : agent.IsSubagent ? 2 : 1;
}
