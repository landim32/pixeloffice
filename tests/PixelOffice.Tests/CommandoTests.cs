using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class CommandoTests
{
    private const int Commando = 11;
    private const int Seat = 4;
    private const int BurstFrames = 12;
    private const int NapFrames = 150;

    // A pintura adianta cinco quadros por lugar; com isto, o quadro dos testes é o do próprio lugar.
    private const int FrameOffset = (2 * NapFrames) - (Seat * 5);

    // Do lugar do meio até o vizinho da direita, e do alto da faca até o tampo.
    private static readonly Rectangle SeatArea = new(54, 28, 49, 27);
    private static readonly Rectangle Monitor = new(77, 42, 15, 13);

    private static readonly Color Gun = Canvas.Hex(0x686c80);
    private static readonly Color Flash = Canvas.Hex(0xffe678);
    private static readonly Color Hole = Canvas.Hex(0x1a1622);
    private static readonly Color Blade = Canvas.Hex(0xdce4f0);
    private static readonly Color Snore = Canvas.Hex(0x7c88b4);
    private static readonly Color[] Mud = [Canvas.Hex(0x4c341f), Canvas.Hex(0x6b4a2c), Canvas.Hex(0x8a6238)];

    private readonly OfficePainter _painter = new(3, Scenario.All[0]);

    public static TheoryData<int> Variants => [0, 1, 2];

    [Fact]
    public void Is_the_twelfth_character() => Assert.IsType<Commando>(Character.All[Commando][0]);

    [Theory]
    [MemberData(nameof(Variants))]
    public void Walks_with_the_gun_pointing_forward_without_shooting(int variant)
    {
        foreach (var facesLeft in new[] { false, true })
        {
            for (var frame = 0; frame < BurstFrames; frame++)
            {
                var picture = PaintMover(variant, subagent: false, seated: 0, facesLeft, frame);
                var columns = Enumerable.Range(0, picture.Length).Where(i => picture[i] == Gun).Select(i => i % 160).ToArray();

                Assert.NotEmpty(columns);
                Assert.DoesNotContain(Flash, picture);
                var barrel = Enumerable.Range(0, picture.Length)
                    .Where(i => picture[i] == Canvas.Hex(0xa0a6b8)).Select(i => i % 160).ToArray();
                Assert.True(facesLeft ? barrel.Min() < columns.Min() : barrel.Max() > columns.Max());
            }
        }
    }

    [Theory]
    [MemberData(nameof(Variants))]
    public void Subagent_emerges_from_the_mud_and_leaves_none_behind(int variant)
    {
        var empty = Paint(null, 1);
        Assert.Equal(empty, PaintMover(variant, subagent: true, seated: 0.001, facesLeft: false, frame: 1));
        for (var shown = 0.1; shown < 0.9; shown += 0.05)
        {
            var picture = PaintMover(variant, subagent: true, shown, facesLeft: false, frame: 1);
            Assert.Contains(picture, color => Mud.Contains(color));
            Assert.DoesNotContain(Gun, Crop(picture, new Rectangle(54, 28, 23, 27)));
            var outside = Enumerable.Range(0, picture.Length)
                .Where(i => picture[i] != empty[i] && !SeatArea.Contains(i % 160, i / 160));
            Assert.Empty(outside);
        }

        var still = new Canvas(160, 90);
        Character.All[Commando][variant].DrawStill(still, 60, 55, 1);
        var arrived = PaintMover(variant, subagent: true, seated: 0.999, facesLeft: false, frame: 1);
        Assert.All(
            Enumerable.Range(0, arrived.Length).Where(i => i % 160 < Monitor.X),
            i => Assert.Equal(still.Pixels[i].A > 0 ? still.Pixels[i] : empty[i], arrived[i]));
    }

    [Theory]
    [MemberData(nameof(Variants))]
    public void Shoots_the_monitor_only_during_the_error(int variant)
    {
        var burst = Enumerable.Range(0, BurstFrames).Select(frame => PaintSeated(AgentState.Error, frame, variant: variant)).ToArray();

        // Quatro clarões em dois segundos, nunca em quadros seguidos: até três por segundo.
        Assert.Equal([0, 2, 4, 6], Enumerable.Range(0, BurstFrames).Where(frame => burst[frame].Contains(Flash)));
        Assert.All(burst, picture => Assert.Contains(Gun, Crop(picture, SeatArea)));
        Assert.All(burst, picture => Assert.Contains(Hole, Crop(picture, Monitor)));

        // Repete no mesmo ritmo, sem acumular dano.
        Assert.Equal(burst[7], PaintSeated(AgentState.Error, 7 + (BurstFrames * 40), variant: variant));

        foreach (var state in Enum.GetValues<AgentState>().Where(state => state is not (AgentState.Error or AgentState.Idle)))
        {
            var picture = PaintSeated(state, 3, variant: variant);
            Assert.DoesNotContain(Hole, Crop(picture, SeatArea));
            Assert.Equal(Crop(Paint(Person(state, 0), 3), Monitor), Crop(picture, Monitor));
        }
    }

    [Fact]
    public void Startles_now_and_then_while_sleeping()
    {
        var awake = StartledFrames(Seat);

        // Um susto por ciclo de 25 segundos, com a faca e sem ronco, por até 3 segundos.
        Assert.InRange(awake.Count, 1, 18);
        for (var frame = 0; frame < NapFrames; frame++)
        {
            var picture = Crop(PaintSeated(AgentState.Sleeping, frame), SeatArea);
            Assert.NotEqual(picture.Contains(Blade), picture.Contains(Snore));
        }
    }

    [Fact]
    public void Seats_do_not_startle_together()
    {
        var all = Enumerable.Range(0, 9).SelectMany(StartledFrames).ToArray();

        Assert.Equal(all.Length, all.Distinct().Count());
    }

    [Fact]
    public void Sleeps_for_five_seconds_before_the_first_startle()
    {
        for (var start = 0; start < NapFrames; start++)
        {
            for (var frame = 0; frame < 30; frame += 3)
            {
                var picture = PaintSeated(AgentState.Sleeping, start + frame, frame / 6.0);
                Assert.DoesNotContain(Blade, Crop(picture, SeatArea));
            }
        }
    }

    [Fact]
    public void Stays_within_its_own_seat()
    {
        foreach (var state in new[] { AgentState.Error, AgentState.Idle, AgentState.Sleeping })
        {
            for (var frame = 0; frame < NapFrames; frame++)
            {
                var empty = Paint(null, frame);
                var picture = PaintSeated(state, frame);
                var outside = Enumerable.Range(0, picture.Length)
                    .Where(i => picture[i] != empty[i] && !SeatArea.Contains(i % 160, i / 160));
                Assert.Empty(outside.Select(i => (state, frame, i % 160, i / 160)));
            }
        }
    }

    private static Color[] Crop(Color[] picture, Rectangle area) =>
        [.. picture.Where((_, i) => area.Contains(i % 160, i / 160))];

    private static Agent Person(AgentState state, int character = Commando, int variant = 0, bool subagent = false) =>
        new("a", "", "", subagent, state, default) { Character = character, Variant = variant };

    private List<int> StartledFrames(int seat)
    {
        var seats = new Agent?[9];
        seats[seat] = Person(AgentState.Sleeping);
        var frames = new List<int>();
        for (var frame = 0; frame < NapFrames; frame++)
        {
            _painter.Paint(seats, frame + NapFrames);
            if (_painter.Pixels.Contains(Blade))
            {
                frames.Add(frame);
            }
        }

        return frames;
    }

    private Color[] PaintMover(int variant, bool subagent, double seated, bool facesLeft, int frame)
    {
        _painter.Paint(
            new Agent?[9], frame + FrameOffset,
            new Mover(
                Person(AgentState.Working, variant: variant, subagent: subagent), Seat,
                seated > 0 ? 0 : -0.3, seated, facesLeft, FromBelow: subagent));
        return [.. _painter.Pixels];
    }

    private Color[] PaintSeated(AgentState state, int frame, double seconds = double.PositiveInfinity, int variant = 0) =>
        Paint(Person(state, variant: variant), frame, seconds);

    private Color[] Paint(Agent? agent, int frame, double seconds = double.PositiveInfinity)
    {
        var seats = new Agent?[9];
        seats[Seat] = agent;
        _painter.Paint(seats, [.. seats.Select(_ => seconds)], frame + FrameOffset, [], cat: null);
        return [.. _painter.Pixels];
    }
}
