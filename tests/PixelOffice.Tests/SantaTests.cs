using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class SantaTests
{
    private const int Santa = 9;
    private const int Seat = 4;

    // Lugar do meio: do canto da cadeira até o monitor, e do alto do gorro até o tampo.
    private static readonly Rectangle SeatArea = new(54, 33, 23, 22);

    private static readonly Color Sack = Canvas.Hex(0x9c6c40);

    private readonly OfficePainter _painter = new(3, Scenario.All[0]);

    public static TheoryData<int> Variants => [0, 1, 2];

    [Fact]
    public void Is_the_tenth_character() => Assert.IsType<Santa>(Character.All[Santa][0]);

    [Theory]
    [MemberData(nameof(Variants))]
    public void Carries_the_sack_while_walking_but_not_at_the_desk(int variant)
    {
        for (var step = 0; step < 4; step++)
        {
            var standing = new Canvas(26, 48);
            Character.All[Santa][variant].DrawStanding(standing, 6, 48, step, 1);
            Assert.Contains(Sack, standing.Pixels);
        }

        foreach (var state in Enum.GetValues<AgentState>())
        {
            Assert.DoesNotContain(Sack, PaintSeated(Person(variant, state), 1));
        }

        for (var shown = 0.0; shown < 1; shown += 0.05)
        {
            Assert.DoesNotContain(Sack, Paint(new Mover(Person(variant, subagent: true), Seat, 0, shown, false, FromBelow: true)));
        }
    }

    [Fact]
    public void Sack_is_on_the_back()
    {
        int[] SackColumns(bool facesLeft)
        {
            var picture = Paint(new Mover(Person(0), Seat, 0, 0, facesLeft));
            return [.. Enumerable.Range(0, picture.Length).Where(i => picture[i] == Sack).Select(i => i % 160)];
        }

        // O corpo vai da coluna 60 à 73.
        Assert.True(SackColumns(facesLeft: false).Average() < 62);
        Assert.True(SackColumns(facesLeft: true).Average() > 71);
    }

    [Theory]
    [MemberData(nameof(Variants))]
    public void Subagent_appears_by_magic_in_place(int variant)
    {
        var empty = PaintSeated(null, 1);
        var changes = new int[empty.Length];
        var previous = empty;
        var visible = 0;
        for (var shown = 0.001; shown < 1; shown += 0.01)
        {
            var picture = Paint(new Mover(Person(variant, subagent: true), Seat, 0, shown, false, FromBelow: true));
            for (var i = 0; i < picture.Length; i++)
            {
                Assert.True(picture[i] == empty[i] || SeatArea.Contains(i % 160, i / 160), $"{i % 160},{i / 160}");
                changes[i] += picture[i] == previous[i] ? 0 : 1;
            }

            visible += picture.SequenceEqual(empty) ? 0 : 1;
            previous = picture;
        }

        Assert.InRange(visible, 90, 100);

        // Em 0,6 segundo, no máximo uma piscada por ponto: acende, muda de cor e apaga, mais a figura.
        Assert.InRange(changes.Max(), 1, 6);

        // No fim, sobra só a pessoa parada, sem brilhos.
        var still = new Canvas(160, 90);
        Character.All[Santa][variant].DrawStill(still, 60, 55, 1);
        Assert.All(
            Enumerable.Range(0, previous.Length).Where(i => still.Pixels[i].A == 0),
            i => Assert.Equal(empty[i], previous[i]));
        Assert.All(
            Enumerable.Range(0, previous.Length).Where(i => still.Pixels[i].A > 0 && !IsMonitor(i)),
            i => Assert.Equal(still.Pixels[i], previous[i]));
    }

    [Theory]
    [InlineData(AgentState.Idle)]
    [InlineData(AgentState.Sleeping)]
    public void Laughs_instead_of_sleeping(AgentState state)
    {
        var snore = Canvas.Hex(0x7c88b4);
        var ho = Canvas.Hex(0xc03c40);
        var frames = Enumerable.Range(0, 48).Select(frame => PaintSeated(Person(0, state), frame)).ToArray();

        Assert.All(frames, picture => Assert.DoesNotContain(snore, Crop(picture, new Rectangle(54, 30, 49, 24))));
        Assert.All(frames, picture => Assert.Contains(ho, Crop(picture, new Rectangle(74, 34, 28, 5))));
        Assert.True(frames.Select(p => string.Concat(Crop(p, SeatArea).Select(c => c.PackedValue))).Distinct().Count() > 1);

        // O sono dos demais continua igual.
        var other = PaintSeated(Person(0, AgentState.Sleeping) with { Character = 0 }, 1);
        Assert.Contains(snore, Crop(other, new Rectangle(54, 30, 49, 24)));
    }

    private static bool IsMonitor(int i) => i % 160 >= 77;

    private static Agent Person(int variant, AgentState state = AgentState.Working, bool subagent = false) =>
        new("a", "", "", subagent, state, default) { Character = Santa, Variant = variant };

    private static Color[] Crop(Color[] picture, Rectangle area) =>
        [.. picture.Where((_, i) => area.Contains(i % 160, i / 160))];

    private Color[] Paint(Mover mover)
    {
        _painter.Paint(new Agent?[9], 1, mover);
        return [.. _painter.Pixels];
    }

    private Color[] PaintSeated(Agent? agent, int frame)
    {
        var seats = new Agent?[9];
        seats[Seat] = agent;
        _painter.Paint(seats, frame);
        return [.. _painter.Pixels];
    }
}
