using PixelOffice.Art;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class ChoreographyTests
{
    private const double Step = 1.0 / 12;

    private readonly Choreography _choreography = new();

    [Fact]
    public void Agents_already_running_appear_seated()
    {
        _choreography.Update(OfficeSnapshot.Loading, Step);
        Show(Office(3, (4, Principal("a")), (5, Sub("b"))));

        Assert.Empty(_choreography.Movers);
        Assert.Equal(["a", "b"], SeatedKeys());
    }

    [Theory]
    [InlineData(3, 0, true)]
    [InlineData(3, 1, true)]
    [InlineData(3, 2, false)]
    [InlineData(4, 1, true)]
    [InlineData(4, 2, false)]
    [InlineData(5, 2, true)]
    [InlineData(5, 3, false)]
    [InlineData(10, 4, true)]
    [InlineData(10, 5, false)]
    public void Main_agent_walks_in_and_out_by_the_nearest_side(int size, int column, bool left)
    {
        Open(size);
        var seat = size + column;
        var arriving = PlayUntilStill(Office(size, (seat, Principal("a"))));
        Assert.Equal(["a"], SeatedKeys());

        var leaving = PlayUntilStill(Office(size));
        Assert.Empty(SeatedKeys());

        Assert.All(arriving.Concat(leaving), mover => Assert.Equal(seat, mover.Seat));
        Assert.All(arriving.Concat(leaving), mover => Assert.True(left ? mover.Offset <= 0 : mover.Offset >= 0));
        Assert.All(arriving, mover => Assert.Equal(!left, mover.FacesLeft));
        Assert.All(leaving, mover => Assert.Equal(left, mover.FacesLeft));
        Assert.InRange(arriving.Count * Step, 1, size == 3 ? 3 : 7);
        Assert.InRange(leaving.Count - arriving.Count, -2, 2);
        AssertSmooth(arriving);
        AssertSmooth(leaving);
    }

    [Fact]
    public void Subagent_rises_and_sinks_in_place_in_less_than_a_second()
    {
        Open(3);
        var arriving = PlayUntilStill(Office(3, (4, Sub("a"))));
        Assert.Equal(["a"], SeatedKeys());
        var leaving = PlayUntilStill(Office(3));
        Assert.Empty(SeatedKeys());

        Assert.All(arriving.Concat(leaving), mover => Assert.Equal(0, mover.Offset));
        Assert.InRange(arriving.Count * Step, 0.3, 1);
        Assert.InRange(leaving.Count * Step, 0.3, 1);
        Assert.Equal(arriving.OrderBy(mover => mover.Seated), arriving);
        Assert.Equal(leaving.OrderByDescending(mover => mover.Seated), leaving);
    }

    [Fact]
    public void Without_quick_entry_a_subagent_moves_like_a_main_agent()
    {
        for (var character = 0; character < Core.Office.Agent.CharacterCount; character++)
        {
            var main = PlayVisit(Principal("a") with { Character = character });
            Assert.Equal(main, PlayVisit(Sub("a") with { Character = character }));
        }
    }

    [Fact]
    public void Turning_quick_entry_off_keeps_who_is_seated_until_the_exit()
    {
        Open(3, (4, Sub("a")));
        _choreography.QuickEntry = false;
        Show(Office(3, (4, Sub("a"))));
        Assert.Equal(["a"], SeatedKeys());

        var leaving = PlayUntilStill(Office(3));
        Assert.All(leaving, mover => Assert.False(mover.FromBelow));
        Assert.True(leaving[^1].Offset != 0);
        AssertSmooth(leaving);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void Changing_quick_entry_does_not_affect_a_movement_in_progress(bool quickEntry, bool leaving)
    {
        _choreography.QuickEntry = quickEntry;
        var present = Office(3, (4, Sub("a")));
        Open(3);
        if (leaving)
        {
            PlayUntilStill(present);
        }

        var next = leaving ? Office(3) : present;
        var moves = new List<Mover>();
        for (var i = 0; i < 3; i++)
        {
            Show(next);
            moves.Add(Assert.Single(_choreography.Movers));
        }

        _choreography.QuickEntry = !quickEntry;
        moves.AddRange(PlayUntilStill(next));
        Assert.All(moves, mover => Assert.Equal(quickEntry, mover.FromBelow));
        AssertSmooth(moves);
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(1.5)]
    [InlineData(1.9)]
    public void Leaving_before_sitting_goes_back_from_the_same_place(double after)
    {
        Open(3);
        var moves = new List<Mover>();
        for (var time = 0.0; time < after; time += Step)
        {
            Show(Office(3, (1, Principal("a"))));
            moves.Add(Assert.Single(_choreography.Movers));
        }

        moves.AddRange(PlayUntilStill(Office(3)));

        AssertSmooth(moves);
        Assert.Empty(SeatedKeys());
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void Chair_is_never_shared(bool leavingIsSubagent, bool arrivingIsSubagent)
    {
        Open(3, (0, Agent("old", leavingIsSubagent)));
        var next = Office(3, (0, Agent("new", arrivingIsSubagent)));
        do
        {
            Show(next);
            var inChair = _choreography.Movers.Count(mover => mover.Seated > 0) + SeatedKeys().Length;
            Assert.InRange(inChair, 0, 1);
        }
        while (_choreography.Movers.Count > 0);

        Assert.Equal(["new"], SeatedKeys());
    }

    [Fact]
    public void Growing_office_does_not_restart_the_walk()
    {
        Open(3);
        for (var i = 0; i < 6; i++)
        {
            Show(Office(3, (2, Principal("a"))));
        }

        var before = Assert.Single(_choreography.Movers);
        Show(Office(5, (2, Principal("a"))));
        AssertSmooth([before, Assert.Single(_choreography.Movers)]);
    }

    [Fact]
    public void Shrinking_office_moves_people_without_animation_and_keeps_chairs_for_one()
    {
        Open(4, (0, Principal("stays")), (1, Principal("leaves")), (15, Principal("moves")));
        Show(Office(4, (0, Principal("stays")), (15, Principal("moves"))));
        Show(Office(3, (0, Principal("stays")), (1, Principal("moves"))));

        Assert.Empty(_choreography.Movers);
        Assert.Equal(["moves", "stays"], SeatedKeys());
    }

    [Fact]
    public void Changing_the_character_does_not_animate()
    {
        Open(3, (0, Principal("a")));
        Show(Office(3, (0, Principal("a") with { Character = 5, State = AgentState.Idle })));

        Assert.Empty(_choreography.Movers);
        Assert.Equal(5, _choreography.Seated[0]!.Character);
    }

    [Fact]
    public void Agent_leaves_walking_when_every_tool_is_disabled()
    {
        Open(3, (0, Principal("a")));
        Show(Office(3) with { Status = DataStatus.Disabled });
        Assert.Single(_choreography.Movers);
        Assert.Empty(SeatedKeys());
    }

    [Fact]
    public void Read_failure_does_not_animate()
    {
        var office = Office(3, (0, Principal("a")));
        Open(3, (0, Principal("a")));
        Show(Office(3) with { Status = DataStatus.Unavailable });
        Assert.Empty(_choreography.Movers);
        Assert.Empty(SeatedKeys());

        Show(office);
        Assert.Empty(_choreography.Movers);
        Assert.Equal(["a"], SeatedKeys());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Changing_the_source_clears_the_scene(bool animateNext)
    {
        Open(3, (0, Principal("a")));
        _choreography.Clear(animateNext);
        Show(Office(3, (0, Principal("b"))));

        Assert.Equal(animateNext ? ["b"] : [], _choreography.Movers.Select(mover => mover.Agent.Key));
        Assert.Equal(animateNext ? [] : ["b"], SeatedKeys());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Thirty_minutes_of_test_mode_leave_nobody_behind(int seed)
    {
        var time = new FakeTime();
        var simulation = new AgentSimulation(time, new Random(seed));
        _choreography.Clear(animateNext: true);
        var moving = new Dictionary<string, int>();
        for (var i = 0; i < 30 * 60 * 12; i++)
        {
            time.Now += TimeSpan.FromSeconds(Step);
            simulation.Update();
            if (i % 2000 == 1999)
            {
                simulation.Remove();
            }

            _choreography.Update(simulation.Snapshot, Step);

            // Todos os agentes estão na cena, cada cadeira tem no máximo uma pessoa e ninguém fica pelo caminho.
            var movers = _choreography.Movers;
            var shown = movers.Select(mover => mover.Agent.Key).Concat(SeatedKeys()).ToArray();
            Assert.Equal(shown.Length, shown.Distinct().Count());
            Assert.Empty(simulation.Snapshot.Seats.OfType<Agent>().Select(agent => agent.Key).Except(shown));
            var chairs = movers.Where(mover => mover.Seated > 0).Select(mover => mover.Seat)
                .Concat(Enumerable.Range(0, _choreography.Seated.Count).Where(s => _choreography.Seated[s] is not null))
                .ToArray();
            Assert.Equal(chairs.Length, chairs.Distinct().Count());
            moving = movers.ToDictionary(mover => mover.Agent.Key, mover => moving.GetValueOrDefault(mover.Agent.Key) + 1);
            Assert.All(moving.Values, steps => Assert.InRange(steps * Step, 0, 10));
        }
    }

    [Fact]
    public void Pose_time_starts_when_sitting_down_or_changing_state()
    {
        var office = Office(3, (4, Principal("a")));
        var sleeping = Office(3, (4, Principal("a") with { State = AgentState.Sleeping }));

        // Quem já estava em execução na abertura conta como acomodado.
        _choreography.Update(OfficeSnapshot.Loading, Step);
        Show(sleeping);
        Assert.Equal(double.PositiveInfinity, _choreography.PoseSeconds[4]);

        Show(office);
        Assert.Equal(0, _choreography.PoseSeconds[4]);
        Show(office);
        Show(office);
        Assert.Equal(2 * Step, _choreography.PoseSeconds[4], 6);
        Show(sleeping);
        Assert.Equal(0, _choreography.PoseSeconds[4]);

        // Quem chega já dormindo só começa a contar depois de sentar.
        Open(3);
        PlayUntilStill(Office(3));
        PlayUntilStill(sleeping);
        Assert.Equal(["a"], SeatedKeys());
        Assert.InRange(_choreography.PoseSeconds[4], 0, 2 * Step);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Every_exit_is_one_departure_from_the_seat(bool subagent)
    {
        // Caminhando, por baixo da mesa ou abduzido, conforme o personagem.
        for (var character = 0; character < Core.Office.Agent.CharacterCount; character++)
        {
            var choreography = new Choreography();
            choreography.Update(Office(3, (5, Agent("a", subagent) with { Character = character })), Step);
            Assert.Empty(choreography.Departures);

            // Mais tempo do que os fogos duram, para notar uma saída repetida.
            var seconds = new List<double>();
            for (var i = 0; i < 60; i++)
            {
                choreography.Update(Office(3), Step);
                if (choreography.Departures.Count > 0)
                {
                    var departure = Assert.Single(choreography.Departures);
                    Assert.Equal((1, 2), (departure.Row, departure.Column));
                    Assert.Equal(i * Step, departure.Seconds, 6);
                    seconds.Add(departure.Seconds);
                }
            }

            Assert.InRange(seconds.Count * Step, Fireworks.Duration - Step, Fireworks.Duration + Step);
            Assert.Empty(choreography.Movers);
        }
    }

    [Fact]
    public void Everyone_leaving_together_has_a_departure()
    {
        Open(3, (0, Principal("a")), (4, Sub("b")), (8, Principal("c") with { Character = 2 }));
        Show(Office(3));

        Assert.Equal(
            [new Departure(0, 0, 0), new Departure(1, 1, 0), new Departure(2, 2, 0)],
            _choreography.Departures.OrderBy(departure => departure.Row));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Arriving_is_not_a_departure(bool subagent)
    {
        Open(3);
        var office = Office(3, (4, Agent("a", subagent)));
        do
        {
            Show(office);
            Assert.Empty(_choreography.Departures);
        }
        while (_choreography.Movers.Count > 0);
    }

    [Fact]
    public void Coming_back_keeps_the_departure_and_leaving_again_adds_another()
    {
        var present = Office(3, (4, Principal("a")));
        Show(present);
        Show(Office(3));
        Show(present);
        Assert.Equal(Step, Assert.Single(_choreography.Departures).Seconds, 6);

        Show(Office(3));
        var seconds = _choreography.Departures.Select(departure => departure.Seconds).Order().ToArray();
        Assert.Equal(2, seconds.Length);
        Assert.Equal(0, seconds[0]);
        Assert.Equal(2 * Step, seconds[1], 6);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Emptying_the_scene_discards_the_departures(bool clear)
    {
        Open(3, (0, Principal("a")), (1, Principal("b")));
        Show(Office(3, (1, Principal("b"))));
        Assert.Single(_choreography.Departures);

        if (clear)
        {
            _choreography.Clear(animateNext: true);
        }
        else
        {
            Show(Office(3) with { Status = DataStatus.Unavailable });
            Assert.Empty(_choreography.Departures);
        }

        // Quem ainda estava sentado também some sem fogos.
        Show(Office(3));
        Assert.Empty(_choreography.Departures);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Shrinking_office_keeps_the_departure_inside(bool alreadyLeaving)
    {
        Open(4, (15, Principal("a")));
        if (alreadyLeaving)
        {
            Show(Office(4));
            Assert.Equal(new Departure(3, 3, 0), Assert.Single(_choreography.Departures));
        }

        Show(Office(3));
        var departure = Assert.Single(_choreography.Departures);
        Assert.Equal((2, 2), (departure.Row, departure.Column));
        Assert.Equal(alreadyLeaving ? Step : 0, departure.Seconds, 6);
    }

    private static Agent Agent(string key, bool subagent) => new(key, "", "", subagent, AgentState.Working, default);

    private static Agent Principal(string key) => Agent(key, false);

    private static Agent Sub(string key) => Agent(key, true);

    private static OfficeSnapshot Office(int size, params (int Seat, Agent Agent)[] agents)
    {
        var seats = new Agent?[size * size];
        foreach (var (seat, agent) in agents)
        {
            seats[seat] = agent;
        }

        return new OfficeSnapshot(seats, size, DataStatus.Ready);
    }

    // Um quadro move no máximo um passo, e ninguém senta longe da cadeira.
    private static void AssertSmooth(List<Mover> moves)
    {
        Assert.All(moves.Zip(moves.Skip(1)), pair =>
        {
            Assert.InRange(Math.Abs(pair.Second.Offset - pair.First.Offset), 0, Step + 0.001);
            Assert.InRange(Math.Abs(pair.Second.Seated - pair.First.Seated), 0, 0.25);
        });
        Assert.All(moves, mover => Assert.True(mover.Seated <= 0 || mover.Offset == 0));
    }

    private void Open(int size, params (int Seat, Agent Agent)[] agents) => Show(Office(size, agents));

    private void Show(OfficeSnapshot office) => _choreography.Update(office, Step);

    private string[] SeatedKeys() => [.. _choreography.Seated.OfType<Agent>().Select(agent => agent.Key).Order()];

    // Entrada e saída completas, sem a entrada rápida e sem o que identifica o agente.
    private static List<Mover> PlayVisit(Agent agent)
    {
        var test = new ChoreographyTests();
        test._choreography.QuickEntry = false;
        test.Open(3);
        List<Mover> moves = [.. test.PlayUntilStill(Office(3, (4, agent))), .. test.PlayUntilStill(Office(3))];
        return [.. moves.Select(mover => mover with { Agent = Principal("") })];
    }

    private List<Mover> PlayUntilStill(OfficeSnapshot office)
    {
        var moves = new List<Mover>();
        for (Show(office); _choreography.Movers.Count > 0; Show(office))
        {
            moves.Add(Assert.Single(_choreography.Movers));
            Assert.InRange(moves.Count, 0, 200);
        }

        return moves;
    }
}
