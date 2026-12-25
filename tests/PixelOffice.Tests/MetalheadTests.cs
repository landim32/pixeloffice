using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class MetalheadTests
{
    private const int Metalhead = 10;
    private const int Seat = 4;
    private const int StrikeFrames = 6;

    // Do lugar do meio até o vizinho da direita, e do alto da guitarra até o tampo.
    private static readonly Rectangle SeatArea = new(54, 28, 49, 27);
    private static readonly Rectangle Monitor = new(77, 42, 15, 13);

    private static readonly Color Guitar = Canvas.Hex(0xe03a34);
    private static readonly Color Spark = Canvas.Hex(0xffe678);
    private static readonly Color Headphones = Canvas.Hex(0x3cc4b4);
    private static readonly Color Note = Canvas.Hex(0x2e8c84);

    private readonly OfficePainter _painter = new(3, Scenario.All[0]);

    public static TheoryData<int> Variants => [0, 1, 2];

    [Fact]
    public void Is_the_eleventh_character() => Assert.IsType<Metalhead>(Character.All[Metalhead][0]);

    [Theory]
    [InlineData(false, 0.0)]
    [InlineData(false, 0.5)]
    [InlineData(true, 0.9)]
    public void Bangs_the_head_while_entering_and_leaving(bool subagent, double seated)
    {
        foreach (var facesLeft in new[] { false, true })
        {
            // Parado no mesmo ponto do caminho, só a cabeça pode mudar.
            int Poses(int character) => Enumerable.Range(0, 8)
                .Select(frame => Text(PaintMover(character, subagent, seated, facesLeft, frame)))
                .Distinct()
                .Count();

            Assert.Equal(3, Poses(Metalhead));
            Assert.Equal(1, Poses(0));
        }
    }

    [Theory]
    [MemberData(nameof(Variants))]
    public void Smashes_the_monitor_only_during_the_error(int variant)
    {
        var strike = Enumerable.Range(0, StrikeFrames)
            .Select(frame => PaintSeated(AgentState.Error, frame, variant: variant))
            .ToArray();

        Assert.All(strike, picture => Assert.Contains(Guitar, Crop(picture, SeatArea)));
        Assert.Equal(2, strike.Count(picture => picture.Contains(Spark)));
        Assert.Equal(2, strike.Count(picture => Crop(picture, Monitor).Contains(Guitar)));

        // Repete no mesmo ritmo, sem acumular dano.
        Assert.Equal(strike[3], PaintSeated(AgentState.Error, 3 + (StrikeFrames * 40), variant: variant));

        foreach (var state in Enum.GetValues<AgentState>().Where(state => state is not (AgentState.Error or AgentState.Idle)))
        {
            for (var frame = 0; frame < StrikeFrames; frame++)
            {
                var other = PaintSeated(state, frame, character: 0);
                var picture = PaintSeated(state, frame, variant: variant);
                Assert.DoesNotContain(Guitar, Crop(picture, SeatArea));
                Assert.Equal(Crop(other, Monitor), Crop(picture, Monitor));
            }
        }
    }

    [Fact]
    public void Monitor_shakes_when_hit()
    {
        var character = Character.All[Metalhead][0];

        Assert.Equal([0, 0, 0, 1, -1, 0], Enumerable.Range(0, StrikeFrames).Select(f => character.MonitorShift(AgentState.Error, f)));
        Assert.All(
            Enumerable.Range(0, StrikeFrames), frame => Assert.Equal(0, character.MonitorShift(AgentState.Working, frame)));
    }

    [Fact]
    public void Puts_on_the_headphones_once_and_then_listens()
    {
        // Um segundo e meio para colocar o fone; as notas só vêm depois.
        foreach (var seconds in new[] { 0, 0.6, 1.2 })
        {
            var picture = Crop(PaintSeated(AgentState.Sleeping, 1, seconds), SeatArea);
            Assert.Contains(Headphones, picture);
            Assert.DoesNotContain(Note, picture);
        }

        Assert.Equal(
            4, new[] { 0, 0.6, 1.2, 1.5 }.Select(s => Text(PaintSeated(AgentState.Sleeping, 1, s))).Distinct().Count());
        for (var frame = 0; frame < 36; frame++)
        {
            var picture = PaintSeated(AgentState.Sleeping, frame, 1.5);
            Assert.Equal(PaintSeated(AgentState.Sleeping, frame), picture);
            Assert.Contains(Headphones, Crop(picture, SeatArea));
            Assert.Contains(Note, Crop(picture, SeatArea));
            Assert.DoesNotContain(Canvas.Hex(0x7c88b4), Crop(picture, SeatArea));
        }

        Assert.DoesNotContain(Headphones, Crop(PaintSeated(AgentState.Working, 1), SeatArea));
    }

    [Fact]
    public void Stays_within_its_own_seat()
    {
        foreach (var state in new[] { AgentState.Error, AgentState.Idle, AgentState.Sleeping })
        {
            for (var frame = 0; frame < 36; frame++)
            {
                var empty = Paint(null, frame, 0);
                foreach (var seconds in new[] { 0, 0.6, 1.2, 99 })
                {
                    var picture = PaintSeated(state, frame, seconds);
                    var outside = Enumerable.Range(0, picture.Length)
                        .Where(i => picture[i] != empty[i] && !SeatArea.Contains(i % 160, i / 160));
                    Assert.Empty(outside.Select(i => (state, frame, i % 160, i / 160)));
                }
            }
        }
    }

    private static Color[] Crop(Color[] picture, Rectangle area) =>
        [.. picture.Where((_, i) => area.Contains(i % 160, i / 160))];

    private static string Text(Color[] picture) => string.Concat(picture.Select(color => color.PackedValue.ToString("x8")));

    private static Agent Person(AgentState state, int character, int variant = 0, bool subagent = false) =>
        new("a", "", "", subagent, state, default) { Character = character, Variant = variant };

    private Color[] PaintMover(int character, bool subagent, double seated, bool facesLeft, int frame)
    {
        _painter.Paint(
            new Agent?[9], frame,
            new Mover(Person(AgentState.Working, character, subagent: subagent), Seat, 0, seated, facesLeft, FromBelow: subagent));
        return [.. _painter.Pixels];
    }

    private Color[] PaintSeated(
        AgentState state, int frame, double seconds = double.PositiveInfinity, int character = Metalhead, int variant = 0) =>
        Paint(Person(state, character, variant), frame, seconds);

    private Color[] Paint(Agent? agent, int frame, double seconds)
    {
        // A pintura adianta cinco quadros por lugar; aqui o quadro é o do próprio lugar.
        var seats = new Agent?[9];
        seats[Seat] = agent;
        _painter.Paint(seats, [.. seats.Select(_ => seconds)], frame + (72 - (Seat * 5)), [], cat: null);
        return [.. _painter.Pixels];
    }
}
