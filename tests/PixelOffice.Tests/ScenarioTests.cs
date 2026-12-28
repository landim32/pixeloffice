using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class ScenarioTests
{
    private static readonly Scenario Christmas = Scenario.Find("christmas");
    private static readonly Scenario NewYear = Scenario.Find("new-year");

    // Do começo ao fim dos fogos.
    private static readonly double[] Instants = [.. Enumerable.Range(0, 16).Select(i => i * Fireworks.Duration / 16)];

    public static TheoryData<int> Sizes => [3, 4, 5, 6, 7, 8, 9, 10];

    public static TheoryData<string, int> FestiveSizes
    {
        get
        {
            var data = new TheoryData<string, int>();
            for (var size = 3; size <= 10; size++)
            {
                data.Add("christmas", size);
                data.Add("new-year", size);
            }

            return data;
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("from-the-future")]
    [InlineData("common")]
    public void Regular_office_is_the_default(string? saved) => Assert.IsType<CommonOffice>(Scenario.Find(saved));

    [Fact]
    public void Scenarios_have_their_own_id_and_name()
    {
        Assert.IsType<ChristmasOffice>(Christmas);
        Assert.IsType<NewYearOffice>(NewYear);
        Assert.Equal(["common", "christmas", "new-year"], Scenario.All.Select(scenario => scenario.Id));
        Assert.Equal(Scenario.All.Count, Scenario.All.Select(scenario => scenario.Id).Distinct().Count());
        Assert.Equal(Scenario.All.Count, Scenario.All.Select(scenario => scenario.Name).Distinct().Count());
        Assert.All(Scenario.All, scenario => Assert.Same(scenario, Scenario.Find(scenario.Id)));
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Decoration_stays_behind_furniture_and_people(int size)
    {
        // Onde duas paredes lisas de cores diferentes dão o mesmo pixel, há um móvel ou uma pessoa.
        var white = new OfficePainter(size, new Plain(Color.White));
        var black = new OfficePainter(size, new Plain(Color.Black));
        var states = Enum.GetValues<AgentState>();
        foreach (var scenario in Scenario.All)
        {
            var painter = new OfficePainter(size, scenario);
            for (var frame = 0; frame < 24; frame++)
            {
                var seats = Enumerable.Range(0, size * size)
                    .Select(i => i % 4 == 3 ? null : new Agent($"{i}", "", "", false, states[(i + frame) % states.Length], default)
                    {
                        Character = i % Agent.CharacterCount,
                        Variant = i % Agent.VariantCount,
                    })
                    .ToArray();
                Mover[] movers = [new Mover(seats[1]!, 3, -0.02 * frame, 0, false)];
                white.Paint(seats, frame, movers);
                black.Paint(seats, frame, movers);
                painter.Paint(seats, frame, movers);
                for (var i = 0; i < painter.Pixels.Length; i++)
                {
                    if (white.Pixels[i] == black.Pixels[i])
                    {
                        Assert.Equal(white.Pixels[i], painter.Pixels[i]);
                    }
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(FestiveSizes))]
    public void Festive_lights_cover_the_whole_top_and_blink_slowly(string scenario, int size)
    {
        // Só a faixa do fio, acima das janelas.
        var painter = new OfficePainter(size, Scenario.Find(scenario));
        var changes = new int[painter.Width * 7];
        Color[]? previous = null;
        for (var frame = 0; frame <= OfficePainter.AnimationsPerSecond * 4; frame++)
        {
            painter.Paint(new Agent?[size * size], frame);
            var top = painter.Pixels[..changes.Length];
            for (var i = 0; previous is not null && i < top.Length; i++)
            {
                changes[i] += top[i] != previous[i] ? 1 : 0;
            }

            previous = top;
        }

        var columns = Enumerable.Range(0, changes.Length).Where(i => changes[i] > 0)
            .Select(i => i % painter.Width).Distinct().Order().ToArray();
        Assert.NotEmpty(columns);
        Assert.InRange(columns[0], 0, 5);
        Assert.InRange(columns[^1], painter.Width - 6, painter.Width - 1);
        Assert.All(columns.Zip(columns.Skip(1)), pair => Assert.InRange(pair.Second - pair.First, 1, 5));

        // Cada piscada são duas mudanças; o limite é de 3 piscadas por segundo, e foram 4 segundos.
        Assert.InRange(changes.Max(), 1, 3 * 2 * 4);
    }

    [Theory]
    [InlineData(2026, 6, 30, 2026)]
    [InlineData(2026, 7, 1, 2027)]
    [InlineData(2026, 12, 31, 2027)]
    [InlineData(2027, 1, 1, 2027)]
    public void New_year_is_the_next_one_from_july_on(int year, int month, int day, int expected) =>
        Assert.Equal(expected, NewYearOffice.YearFor(new DateTimeOffset(year, month, day, 12, 0, 0, TimeSpan.Zero)));

    [Fact]
    public void New_year_balloons_show_the_year()
    {
        static Color[] PaintAt(int year, int month)
        {
            var time = new FakeTime { Now = new DateTimeOffset(year, month, 15, 12, 0, 0, TimeSpan.Zero) };
            var painter = new OfficePainter(3, new NewYearOffice(time));
            painter.Paint(new Agent?[9], 0);
            return painter.Pixels;
        }

        var shown = PaintAt(2026, 10);
        Assert.Equal(shown, PaintAt(2027, 3));
        Assert.NotEqual(shown, PaintAt(2027, 10));
    }

    [Theory]
    [InlineData("common", false)]
    [InlineData("christmas", false)]
    [InlineData("new-year", true)]
    public void Only_the_new_year_has_fireworks(string scenario, bool hasFireworks)
    {
        var painter = new OfficePainter(3, Scenario.Find(scenario));
        var calm = PaintEmpty(painter);
        if (hasFireworks)
        {
            Assert.All(
                new[] { 1, 1.5, 2 },
                seconds => Assert.NotEqual(calm, PaintEmpty(painter, new Departure(1, 1, seconds))));
        }
        else
        {
            Assert.All(Instants, seconds => Assert.Equal(calm, PaintEmpty(painter, new Departure(1, 1, seconds))));
        }

        Assert.Equal(calm, PaintEmpty(painter, new Departure(1, 1, Fireworks.Duration)));
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Fireworks_burst_above_the_seat_of_who_left(int size)
    {
        var painter = new OfficePainter(size, NewYear);
        var seats = new Agent?[size * size];
        var calm = Paint(painter, seats);
        for (var seat = 0; seat < seats.Length; seat++)
        {
            foreach (var seconds in new[] { 0.4, 1.2, 2, 2.8 })
            {
                var scene = Paint(painter, seats, new Departure(seat / size, seat % size, seconds));
                AssertOnlyAbove(painter, seat, calm, scene);
                Assert.NotEqual(calm, scene);
            }
        }
    }

    [Theory]
    [InlineData(3, false)]
    [InlineData(3, true)]
    [InlineData(5, false)]
    [InlineData(5, true)]
    public void Fireworks_never_cover_people(int size, bool isSeatTaken)
    {
        var painter = new OfficePainter(size, NewYear);
        for (var seat = 0; seat < size * size; seat++)
        {
            var seats = Enumerable.Range(0, size * size)
                .Select(i => i == seat && !isSeatTaken ? null : new Agent($"{i}", "", "", false, AgentState.Working, default)
                {
                    Character = i % Agent.CharacterCount,
                })
                .ToArray();

            // Só as pessoas, sem móveis, para saber quais pixels são delas.
            var people = new Canvas(painter.Width, painter.Height);
            for (var i = 0; i < seats.Length; i++)
            {
                if (seats[i] is { } agent)
                {
                    var place = painter.SeatAt(i);
                    Character.Of(agent).Draw(people, place.X + 6, place.Y, agent.State, i * 5);
                }
            }

            var calm = Paint(painter, seats);
            foreach (var seconds in new[] { 0.4, 1.2, 2, 2.8 })
            {
                var scene = Paint(painter, seats, new Departure(seat / size, seat % size, seconds));
                AssertOnlyAbove(painter, seat, calm, scene);
                Assert.DoesNotContain(
                    Enumerable.Range(0, scene.Length), i => people.Pixels[i].A > 0 && scene[i] != calm[i]);
            }
        }
    }

    [Fact]
    public void Fireworks_never_flash_the_screen()
    {
        var painter = new OfficePainter(3, NewYear);
        var calm = PaintEmpty(painter);
        for (var seat = 0; seat < 9; seat++)
        {
            foreach (var seconds in Instants)
            {
                var scene = PaintEmpty(painter, new Departure(seat / 3, seat % 3, seconds));
                Assert.InRange(scene.Zip(calm).Count(pair => pair.First != pair.Second), 0, calm.Length / 10);
            }
        }
    }

    [Fact]
    public void Christmas_trees_increase_with_the_office_but_are_not_everywhere()
    {
        var star = Canvas.Hex(0xf4c84c);
        var previous = 0;
        for (var size = 3; size <= 10; size++)
        {
            // A ponta da estrela fica acima de três pontos iguais.
            var painter = new OfficePainter(size, Christmas);
            painter.Paint(new Agent?[size * size], 0);
            bool IsStar(int x, int y) => painter.Pixels[(y * painter.Width) + x] == star;
            var trees = (
                from y in Enumerable.Range(9, painter.Height - 11)
                from x in Enumerable.Range(1, painter.Width - 2)
                where IsStar(x, y) && !IsStar(x - 1, y) && !IsStar(x + 1, y)
                    && IsStar(x - 1, y + 1) && IsStar(x, y + 1) && IsStar(x + 1, y + 1)
                select x).Count();

            Assert.InRange(trees, size == 3 ? 2 : previous + 1, size * size / 2);
            previous = trees;
        }
    }

    [Theory]
    [InlineData("common", 3)]
    [InlineData("common", 6)]
    [InlineData("christmas", 3)]
    [InlineData("christmas", 6)]
    [InlineData("new-year", 3)]
    [InlineData("new-year", 6)]
    public void Time_of_day_only_changes_the_windows(string id, int size)
    {
        var scenario = Scenario.Find(id);
        var painter = new OfficePainter(size, scenario);
        var seats = new Agent?[size * size];
        var windows = Background.Windows(new Canvas(painter.Width, painter.Height)).ToArray();
        var scenes = new List<Color[]>();
        foreach (var time in SkyTests.Phases)
        {
            painter.Time = time;
            var scene = Paint(painter, seats);
            Assert.Equal(Paint(new OfficePainter(size, scenario) { Time = time }, seats), scene);
            foreach (var other in scenes)
            {
                Assert.NotEqual(other, scene);
                Assert.DoesNotContain(Enumerable.Range(0, scene.Length), i =>
                {
                    var (y, x) = Math.DivRem(i, painter.Width);
                    return scene[i] != other[i]
                        && (y is < 6 or > 29 || !windows.Any(left => x >= left - 2 && x <= left + 21));
                });
            }

            scenes.Add(scene);
        }
    }

    [Fact]
    public void Christmas_snow_also_falls_at_noon()
    {
        var painter = new OfficePainter(3, Christmas) { Time = new TimeOnly(12, 0) };
        int[] SnowAt(int frame)
        {
            // O vidro da primeira janela, abaixo do fio de luzes.
            painter.Paint(new Agent?[9], frame);
            return [.. Enumerable.Range(0, painter.Pixels.Length).Where(i =>
                i % painter.Width < 20 && i / painter.Width is > 7 and < 29 && painter.Pixels[i] == Canvas.Hex(0xe8f0fa))];
        }

        // A cada dois quadros, os flocos descem um pixel.
        Assert.NotEmpty(SnowAt(2).Except(SnowAt(0)));
    }

    private static Color[] PaintEmpty(OfficePainter painter, params Departure[] departures) =>
        Paint(painter, new Agent?[9], departures);

    private static Color[] Paint(OfficePainter painter, Agent?[] seats, params Departure[] departures)
    {
        painter.Paint(seats, [.. seats.Select(_ => double.PositiveInfinity)], 0, [], cat: null, departures);
        return [.. painter.Pixels];
    }

    private static void AssertOnlyAbove(OfficePainter painter, int seat, Color[] calm, Color[] scene)
    {
        var (left, desk) = painter.SeatAt(seat);
        Assert.DoesNotContain(Enumerable.Range(0, scene.Length), i =>
        {
            var (y, x) = Math.DivRem(i, painter.Width);
            return scene[i] != calm[i]
                && (x < left - 8 || x > left + 39 || y < desk - 24 || y > desk + 2);
        });
    }

    private sealed class Plain(Color wall) : Scenario
    {
        public override string Id => "plain";

        public override string Name => "";

        public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows, TimeOnly time) =>
            canvas.Rect(0, 0, canvas.Width, canvas.Height, wall);

        public override void DrawMoving(Canvas canvas, IReadOnlyList<Point[]> rows, int frame, bool commandsRunning)
        {
        }
    }
}
