namespace PixelOffice.Core.Office;

/// <summary>
/// Distribui os agentes pelos lugares e dá um visual a cada instância. O escritório tem o mesmo número de
/// fileiras e colunas e cresce para que todos apareçam; quem já estava nele mantém posição e visual.
/// </summary>
public sealed class SeatMap(TimeProvider timeProvider)
{
    public const int MinSize = 3;

    public static readonly TimeSpan ShrinkAfter = TimeSpan.FromSeconds(30);

    private int _size = MinSize;
    private Agent?[] _seats = new Agent?[MinSize * MinSize];

    // Desde quando um escritório menor basta, e o maior tamanho necessário desde então.
    private (DateTimeOffset Since, int Size)? _smaller;

    public OfficeSnapshot Assign(IReadOnlyCollection<Agent> agents, DataStatus status)
    {
        var size = ChooseSize(agents.Count);
        var seats = new Agent?[size * size];
        var arriving = agents.ToDictionary(agent => agent.Key);
        var displaced = new List<Agent>();
        var changed = new HashSet<string>();
        for (var i = 0; i < _seats.Length; i++)
        {
            if (_seats[i] is not { } previous || !arriving.Remove(previous.Key, out var agent))
            {
                continue;
            }

            if (agent.Character != previous.Character)
            {
                changed.Add(agent.Key);
            }

            agent = agent with { Variant = previous.Variant };
            var (row, column) = Math.DivRem(i, _size);
            if (row < size && column < size)
            {
                seats[(row * size) + column] = agent;
            }
            else
            {
                displaced.Add(agent);
            }
        }

        foreach (var agent in displaced)
        {
            seats[Array.IndexOf(seats, null)] = agent;
        }

        ChooseVariantsAgain(seats, changed);
        foreach (var newcomer in arriving.Values
            .OrderBy(agent => agent.IsSubagent)
            .ThenBy(agent => agent.StartedAt)
            .ThenBy(agent => agent.Key, StringComparer.Ordinal))
        {
            seats[Array.IndexOf(seats, null)] = newcomer with { Variant = FreeVariant(newcomer.Character, seats) };
        }

        _size = size;
        _seats = seats;
        return new OfficeSnapshot(seats, size, status);
    }

    /// <summary>Cresce na hora; só encolhe para um tamanho que bastou durante toda a espera.</summary>
    private int ChooseSize(int agents)
    {
        var needed = Math.Max(MinSize, (int)Math.Ceiling(Math.Sqrt(agents)));
        if (needed >= _size)
        {
            _smaller = null;
            return needed;
        }

        var now = timeProvider.GetUtcNow();
        var (since, size) = _smaller ?? (now, needed);
        size = Math.Max(size, needed);
        if (now - since < ShrinkAfter)
        {
            _smaller = (since, size);
            return _size;
        }

        _smaller = null;
        return size;
    }

    /// <summary>
    /// Quem trocou de personagem escolhe o visual de novo, sem contar os que ainda não escolheram.
    /// </summary>
    private static void ChooseVariantsAgain(Agent?[] seats, HashSet<string> changed)
    {
        var waiting = seats.Index().Where(seat => seat.Item is { } agent && changed.Contains(agent.Key)).ToArray();
        foreach (var (i, _) in waiting)
        {
            seats[i] = null;
        }

        foreach (var (i, agent) in waiting)
        {
            seats[i] = agent! with { Variant = FreeVariant(agent.Character, seats) };
        }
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
}
