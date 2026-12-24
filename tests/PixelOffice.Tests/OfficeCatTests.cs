using PixelOffice.Art;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class OfficeCatTests
{
    private const double Tick = 1 / 12.0;
    private const int TenMinutes = 600 * 12;

    public static TheoryData<int, int> SizesAndSeeds
    {
        get
        {
            var data = new TheoryData<int, int>();
            foreach (var size in new[] { 3, 4, 7 })
            {
                foreach (var seed in Enumerable.Range(1, 5))
                {
                    data.Add(size, seed);
                }
            }

            return data;
        }
    }

    public static TheoryData<int> Seeds => [.. Enumerable.Range(1, 20)];

    [Theory]
    [MemberData(nameof(SizesAndSeeds))]
    public void Cat_only_leaves_a_desk_by_jumping_to_a_neighbor(int size, int seed)
    {
        var cat = new OfficeCat(new Random(seed));
        var seats = Office(size, AgentState.Working);
        var last = Step(cat, seats, size);
        for (var i = 0; i < TenMinutes; i++)
        {
            var now = Step(cat, seats, size);
            AssertOnDesk(now.From, size);
            AssertOnDesk(now.To, size);
            var landed = last.Pose == CatPose.Jumping ? last.To : last.From;
            Assert.True(
                (now.From.Row, now.From.Column) == (last.From.Row, last.From.Column)
                || (now.From.Row, now.From.Column) == (landed.Row, landed.Column));
            Assert.InRange(Math.Abs(now.To.Row - now.From.Row) + Math.Abs(now.To.Column - now.From.Column), 0, 1);

            // Devagar: pelo menos quatro segundos para uma mesa de 46 pixels.
            if (now.Pose == CatPose.Walking && last.Pose == CatPose.Walking)
            {
                Assert.InRange(Math.Abs(now.From.X - last.From.X), 0, (46 / 4.0 * Tick) + 0.001);
            }

            last = now;
        }
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void Calm_cat_visits_every_row_and_naps_in_different_places(int seed)
    {
        var cat = new OfficeCat(new Random(seed));
        var seats = Office(3, AgentState.Working);
        var rows = new HashSet<int>();
        var naps = new List<(int Row, int Column, bool Cabinet)>();
        var asleep = 0;
        var wasAsleep = false;
        for (var i = 0; i < TenMinutes; i++)
        {
            var now = Step(cat, seats, 3);
            rows.Add(now.From.Row);
            var isAsleep = now.Pose == CatPose.Sleeping;
            asleep += isAsleep ? 1 : 0;
            if (isAsleep && !wasAsleep)
            {
                naps.Add((now.From.Row, now.From.Column, now.From.IsOnCabinet));
            }

            wasAsleep = isAsleep;
        }

        Assert.Equal(3, rows.Count);
        Assert.InRange(naps.Distinct().Count(), 3, 10);
        Assert.All(naps.Zip(naps.Skip(1)), pair => Assert.NotEqual(pair.First, pair.Second));
        Assert.InRange(asleep / (double)TenMinutes, 0.25, 0.6);
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void Cat_does_not_sleep_while_someone_waits(int seed)
    {
        var cat = new OfficeCat(new Random(seed));
        RunUntil(cat, Office(3, AgentState.Working), CatPose.Sleeping);
        var waiting = Office(3, AgentState.Working);
        waiting[8] = At(8, AgentState.WaitingAnswer);
        for (var i = 0; i < TenMinutes; i++)
        {
            Assert.NotEqual(CatPose.Sleeping, Step(cat, waiting, 3).Pose);
        }
    }

    [Fact]
    public void Cat_does_not_nap_next_to_an_error()
    {
        var cat = new OfficeCat(new Random(1));
        var seats = Office(3, AgentState.Error);
        seats[0] = seats[4] = null;
        for (var i = 0; i < TenMinutes; i++)
        {
            var now = Step(cat, seats, 3);
            Assert.True(
                now.Pose != CatPose.Sleeping || now.From.IsOnCabinet || now.From.Row == now.From.Column && now.From.Row < 2);
        }
    }

    [Theory]
    [InlineData(AgentState.Idle)]
    [InlineData(AgentState.Sleeping)]
    public void Only_someone_resting_pets_the_cat(AgentState resting)
    {
        foreach (var seed in Enumerable.Range(1, 8))
        {
            var cat = new OfficeCat(new Random(seed));
            var seats = Office(3, AgentState.Working);
            seats[4] = At(4, resting);
            var (petted, longest, run) = (0, 0, 0);
            for (var i = 0; i < TenMinutes; i++)
            {
                var now = Step(cat, seats, 3);
                run = now.Pose == CatPose.Petted ? run + 1 : 0;
                longest = Math.Max(longest, run);
                petted += run == 1 ? 1 : 0;
                Assert.True(run == 0 || (now.From.Row, now.From.Column, now.FacesLeft) == (1, 1, false));
            }

            Assert.True(petted > 0);
            Assert.InRange(longest * Tick, 3, 8.1);
        }
    }

    [Fact]
    public void Petting_stops_when_the_person_goes_back_to_work_or_leaves()
    {
        foreach (var next in new[] { At(4, AgentState.Working), null })
        {
            var cat = new OfficeCat(new Random(1));
            var seats = Office(3, AgentState.Working);
            seats[4] = At(4, AgentState.Idle);
            RunUntil(cat, seats, CatPose.Petted);
            seats[4] = next;

            Assert.NotEqual(CatPose.Petted, Step(cat, seats, 3).Pose);
        }
    }

    [Theory]
    [MemberData(nameof(SizesAndSeeds))]
    public void Cat_flees_from_a_new_error_at_any_moment(int size, int seed)
    {
        var random = new Random(seed);
        for (var round = 0; round < 60; round++)
        {
            var cat = new OfficeCat(new Random(random.Next()));
            var seats = Office(size, AgentState.Idle);
            for (var i = random.Next(120 * 12); i >= 0; i--)
            {
                Step(cat, seats, size);
            }

            var threat = random.Next(seats.Length);
            seats[threat] = At(threat, AgentState.Error);
            var (startled, ran, calm, end) = (0, 0, 0, cat.Current);
            var rows = new HashSet<int>();
            for (var i = 1; calm == 0; i++)
            {
                var now = Step(cat, seats, size);
                Assert.InRange(i * Tick, 0, 5.5);
                startled = startled == 0 && now.Pose == CatPose.Startled ? i : startled;
                if (startled > 0 && ran == 0 && now.Pose is CatPose.Walking or CatPose.Jumping)
                {
                    ran = i;
                }

                if (ran > 0)
                {
                    rows.Add(now.From.Row);
                }

                calm = ran > 0 && now.Pose == CatPose.Sitting ? i : 0;
                end = now;
            }

            Assert.InRange(rows.Count, 1, 2);
            Assert.InRange(ran * Tick, 0, 1);
            Assert.InRange((calm - startled) * Tick, 0, 5);
            var (row, column) = Math.DivRem(threat, size);
            var farthest = Math.Max(row, size - 1 - row) + Math.Max(column, size - 1 - column);
            Assert.True(Math.Abs(end.From.Row - row) + Math.Abs(end.From.Column - column) >= Math.Min(2, farthest));

            // O erro continua, mas o susto não se repete.
            for (var i = 0; i < 20 * 12; i++)
            {
                Assert.NotEqual(CatPose.Startled, Step(cat, seats, size).Pose);
            }
        }
    }

    [Fact]
    public void Errors_that_already_existed_do_not_scare_the_cat()
    {
        var failing = Office(3, AgentState.Error);
        var cat = new OfficeCat(new Random(1));
        AssertCalm(cat, failing);

        // Volta de uma falha na consulta.
        cat.Update(new Agent?[9], 3, false, Tick);
        AssertCalm(cat, failing);

        // Troca entre os agentes reais e o Modo Teste.
        cat.ForgetErrors();
        AssertCalm(cat, [.. failing.Select(agent => agent! with { Key = agent.Key + "novo" })]);

        static void AssertCalm(OfficeCat cat, Agent?[] seats)
        {
            for (var i = 0; i < 24; i++)
            {
                Assert.NotEqual(CatPose.Startled, Step(cat, seats, 3).Pose);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void Cat_stays_on_a_desk_when_the_office_changes_size(int seed)
    {
        var random = new Random(seed);
        var cat = new OfficeCat(random);
        for (var i = 0; i < 300; i++)
        {
            var size = random.Next(3, 9);
            var seats = i % 3 == 0 ? new Agent?[size * size] : Office(size, AgentState.Idle);
            for (var j = random.Next(1, 120); j > 0; j--)
            {
                var now = Step(cat, seats, size);
                AssertOnDesk(now.From, size);
                AssertOnDesk(now.To, size);
            }
        }
    }

    [Theory]
    [MemberData(nameof(SizesAndSeeds))]
    public void Cat_never_jumps_two_rows_in_a_row(int size, int seed)
    {
        var random = new Random(seed);
        var cat = new OfficeCat(random);
        var seats = Office(size, AgentState.Idle);
        var walked = 1.0;
        var last = Step(cat, seats, size);
        for (var i = 0; i < 3 * TenMinutes; i++)
        {
            // Um susto a cada cinco segundos, em média.
            if (random.Next(60) == 0)
            {
                var seat = random.Next(seats.Length);
                seats[seat] = At(seat, seats[seat]!.State == AgentState.Error ? AgentState.Idle : AgentState.Error);
            }

            var now = Step(cat, seats, size);
            var started = now.Pose == CatPose.Jumping && (last.Pose != CatPose.Jumping || now.To != last.To);
            if (started && now.To.Row != now.From.Row)
            {
                Assert.True(walked > 0);
                walked = 0;
            }
            else if (now.Pose is CatPose.Walking or CatPose.Sitting or CatPose.Sleeping or CatPose.Petted)
            {
                walked++;
            }

            last = now;
        }
    }

    private static void AssertOnDesk(CatSpot spot, int size)
    {
        Assert.InRange(spot.Row, 0, size - 1);
        Assert.InRange(spot.Column, 0, size - 1);
        var hasCabinet = spot.Row == size - 1 && spot.Column == 0;
        Assert.InRange(Math.Round(spot.X, 6), hasCabinet ? CatSpot.CabinetX : 6, 40);
    }

    private static void RunUntil(OfficeCat cat, Agent?[] seats, CatPose pose)
    {
        for (var i = 0; Step(cat, seats, 3).Pose != pose; i++)
        {
            Assert.True(i < TenMinutes);
        }
    }

    private static Cat Step(OfficeCat cat, Agent?[] seats, int size)
    {
        cat.Update(seats, size, true, Tick);
        return cat.Current;
    }

    private static Agent?[] Office(int size, AgentState state) =>
        [.. Enumerable.Range(0, size * size).Select(seat => At(seat, state))];

    private static Agent At(int seat, AgentState state) => new($"{seat}", "", "", false, state, default);
}
