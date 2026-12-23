namespace PixelOffice.Core.Office;

/// <summary>Distribui os agentes pelos lugares, sem mover quem continua visível.</summary>
public sealed class SeatMap
{
    public const int MaxVisibleAgents = 9;

    private readonly string?[] _keys = new string?[MaxVisibleAgents];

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
        for (var i = 0; i < seats.Length; i++)
        {
            if (_keys[i] is { } key && visible.Remove(key, out var seated))
            {
                seats[i] = seated;
            }
        }

        foreach (var newcomer in visible.Values.OrderBy(Priority).ThenBy(agent => agent.StartedAt))
        {
            seats[Array.IndexOf(seats, null)] = newcomer;
        }

        for (var i = 0; i < seats.Length; i++)
        {
            _keys[i] = seats[i]?.Key;
        }

        return new OfficeSnapshot(seats, Math.Max(0, agents.Count - MaxVisibleAgents), status);
    }

    private static int Priority(Agent agent) => agent.IsWaiting ? 0 : agent.IsSubagent ? 2 : 1;
}
