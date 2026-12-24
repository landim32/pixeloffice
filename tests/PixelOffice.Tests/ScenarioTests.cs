using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class ScenarioTests
{
    private static readonly Scenario Christmas = Scenario.Find("christmas");

    public static TheoryData<int> Sizes => [3, 4, 5, 6, 7, 8, 9, 10];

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
                    // O gorro do gato é o único enfeite na frente, no canto dele.
                    var isCat = i % painter.Width < 14 && i / painter.Width >= painter.Height - 22;
                    if (!isCat && white.Pixels[i] == black.Pixels[i])
                    {
                        Assert.Equal(white.Pixels[i], painter.Pixels[i]);
                    }
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Christmas_lights_cover_the_whole_top_and_blink_slowly(int size)
    {
        var painter = new OfficePainter(size, Christmas);
        var changed = new HashSet<int>();
        var changes = new int[painter.Width * 9];
        Color[]? previous = null;
        for (var frame = 0; frame <= OfficePainter.AnimationsPerSecond * 4; frame++)
        {
            painter.Paint(new Agent?[size * size], frame);
            var top = painter.Pixels[..changes.Length];
            for (var i = 0; previous is not null && i < top.Length; i++)
            {
                if (top[i] != previous[i])
                {
                    changed.Add(i % painter.Width);

                    // A neve das janelas também passa por aqui, abaixo do fio.
                    changes[i] += i / painter.Width < 7 ? 1 : 0;
                }
            }

            previous = top;
        }

        var columns = changed.Order().ToArray();
        Assert.InRange(columns[0], 0, 5);
        Assert.InRange(columns[^1], painter.Width - 6, painter.Width - 1);
        Assert.All(columns.Zip(columns.Skip(1)), pair => Assert.InRange(pair.Second - pair.First, 1, 5));

        // Cada piscada são duas mudanças; o limite é de 3 piscadas por segundo, e foram 4 segundos.
        Assert.InRange(changes.Max(), 1, 3 * 2 * 4);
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

    private sealed class Plain(Color wall) : Scenario
    {
        public override string Id => "plain";

        public override string Name => "";

        public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows) =>
            canvas.Rect(0, 0, canvas.Width, canvas.Height, wall);

        public override void DrawMoving(Canvas canvas, IReadOnlyList<Point[]> rows, int frame, bool commandsRunning)
        {
        }
    }
}
