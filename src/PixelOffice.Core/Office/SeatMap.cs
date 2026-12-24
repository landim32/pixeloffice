namespace PixelOffice.Core.Office;

/// <summary>
/// Distribui os agentes pelos lugares e pelos personagens. Quem continua visível mantém os dois, e não
/// há personagens repetidos.
/// </summary>
public sealed class SeatMap
{
    public const int MaxVisibleAgents = 9;

    private readonly string?[] _keys = new string?[MaxVisibleAgents];
    private readonly int[] _characters = new int[MaxVisibleAgents];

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
        var taken = new bool[MaxVisibleAgents];
        for (var i = 0; i < seats.Length; i++)
        {
            if (_keys[i] is { } key && visible.Remove(key, out var seated))
            {
                seats[i] = seated with { Character = _characters[i] };
                taken[_characters[i]] = true;
            }
        }

        foreach (var newcomer in visible.Values.OrderBy(Priority).ThenBy(agent => agent.StartedAt))
        {
            seats[Array.IndexOf(seats, null)] = newcomer with { Character = TakeCharacter(newcomer.Key, taken) };
        }

        for (var i = 0; i < seats.Length; i++)
        {
            _keys[i] = seats[i]?.Key;
            _characters[i] = seats[i]?.Character ?? 0;
        }

        return new OfficeSnapshot(seats, Math.Max(0, agents.Count - MaxVisibleAgents), status);
    }

    /// <summary>
    /// Parte sempre do mesmo personagem para a mesma chave e, se ele estiver ocupado, pega o próximo
    /// livre. Usa FNV-1a porque <see cref="string.GetHashCode()"/> muda a cada execução.
    /// </summary>
    private static int TakeCharacter(string key, bool[] taken)
    {
        var hash = 2166136261u;
        foreach (var letter in key)
        {
            hash = unchecked((hash ^ letter) * 16777619u);
        }

        var character = (int)(hash % (uint)taken.Length);
        while (taken[character])
        {
            character = (character + 1) % taken.Length;
        }

        taken[character] = true;
        return character;
    }

    private static int Priority(Agent agent) => agent.IsWaiting ? 0 : agent.IsSubagent ? 2 : 1;
}
