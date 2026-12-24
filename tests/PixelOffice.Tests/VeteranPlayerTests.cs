using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class VeteranPlayerTests
{
    private const int Veteran = 12;
    private const int Seat = 4;
    private const int PictureWidth = 60;
    private const int Left = 15;
    private const int Desk = 40;
    private const double Step = 1.0 / 12;

    private static readonly AgentState[] States = Enum.GetValues<AgentState>();

    // Todas as animações do personagem se repetem dentro deste intervalo.
    private static readonly int[] Frames = [.. Enumerable.Range(1, 144)];

    [Fact]
    public void Is_the_thirteenth_character() => Assert.IsType<VeteranPlayer>(Character.All[Veteran][0]);

    [Fact]
    public void Keeps_the_same_position_in_every_state()
    {
        for (var variant = 0; variant < Agent.VariantCount; variant++)
        {
            var character = Character.All[Veteran][variant];
            foreach (var frame in Frames)
            {
                var expected = Still(Draw(canvas => character.DrawStill(canvas, Left, Desk, frame)));
                foreach (var state in States)
                {
                    Assert.Equal(expected, Still(Draw(canvas => character.Draw(canvas, Left, Desk, state, frame))));
                }

                Assert.Equal(
                    expected,
                    Still(Draw(canvas => character.DrawPetting(canvas, Left, Desk, AgentState.Sleeping, frame))));
            }
        }
    }

    [Fact]
    public void Hands_move_only_while_working()
    {
        Assert.True(HandPictures(AgentState.Editing) > 1);
        Assert.True(HandPictures(AgentState.Running) > 1);
        Assert.True(HandPictures(AgentState.Reading) > 1);
        Assert.Equal(1, HandPictures(AgentState.WaitingAnswer));
        Assert.Equal(1, HandPictures(AgentState.Error));
        Assert.Equal(1, HandPictures(AgentState.Sleeping));
    }

    [Fact]
    public void Error_changes_only_the_face()
    {
        var character = Character.All[Veteran][0];
        foreach (var frame in Frames)
        {
            var calm = Draw(canvas => character.Draw(canvas, Left, Desk, AgentState.WaitingAnswer, frame));
            var error = Draw(canvas => character.Draw(canvas, Left, Desk, AgentState.Error, frame));
            var changed = Enumerable.Range(0, calm.Length).Where(i => calm[i] != error[i]).ToArray();
            Assert.NotEmpty(changed);
            Assert.All(changed, i => Assert.InRange(i / PictureWidth, Desk - 18, Desk - 14));

            var effect = Draw(canvas => character.DrawEffect(canvas, Left, Desk, AgentState.Error, frame, frame));
            Assert.All(effect, color => Assert.Equal(0, color.A));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Rises_and_sinks_under_the_desk_even_as_a_main_agent(bool subagent)
    {
        var choreography = new Choreography();
        Show(choreography, null);
        var arriving = Play(choreography, Person(subagent));
        Assert.NotNull(choreography.Seated[Seat]);
        var leaving = Play(choreography, null);

        Assert.All(arriving.Concat(leaving), mover => Assert.Equal((Seat, 0.0), (mover.Seat, mover.Offset)));
        Assert.InRange(arriving.Count * Step, 0.3, 1);
        Assert.InRange(leaving.Count * Step, 0.3, 1);

        var area = new Rectangle(54, 28, 49, 27);
        var empty = Paint(null);
        foreach (var mover in arriving.Concat(leaving))
        {
            var scene = Paint(null, mover);
            Assert.All(
                Enumerable.Range(0, scene.Length).Where(i => scene[i] != empty[i]),
                i => Assert.True(area.Contains(i % 160, i / 160)));
        }
    }

    [Fact]
    public void Leaving_before_rising_sinks_from_the_same_height()
    {
        var choreography = new Choreography();
        Show(choreography, null);
        for (var i = 0; i < 4; i++)
        {
            Show(choreography, Person(false));
        }

        var height = Assert.Single(choreography.Movers).Seated;
        var leaving = Play(choreography, null);
        Assert.InRange(leaving[0].Seated, height - 0.2, height);
        Assert.Empty(choreography.Movers);
    }

    [Fact]
    public void Someone_walking_in_who_becomes_the_veteran_stops_walking()
    {
        var choreography = new Choreography();
        Show(choreography, null);
        Show(choreography, Person(false) with { Character = 0 });
        Assert.NotEqual(0, Assert.Single(choreography.Movers).Offset);

        Show(choreography, Person(false));
        Assert.Equal(0, Assert.Single(choreography.Movers).Offset);
    }

    [Fact]
    public void Stays_within_its_own_seat()
    {
        var area = new Rectangle(54, 28, 49, 27);
        var empty = Paint(null);
        foreach (var state in States)
        {
            foreach (var frame in Frames)
            {
                var scene = Paint(Person(false) with { State = state }, frame);
                var still = Paint(null, frame);
                Assert.All(
                    Enumerable.Range(0, scene.Length).Where(i => scene[i] != still[i] && i % 160 < 150),
                    i => Assert.True(
                        area.Contains(i % 160, i / 160) || (i / 160 < 28 && state is AgentState.Sleeping),
                        $"{state} {frame}: {i % 160},{i / 160}"));
            }
        }
    }

    private static int HandPictures(AgentState state) =>
        Frames.Select(frame =>
        {
            var picture = Draw(canvas => Character.All[Veteran][0].Draw(canvas, Left, Desk, state, frame));
            return string.Concat(picture.Skip((Desk - 4) * PictureWidth).Select(color => color.PackedValue));
        }).Distinct().Count();

    /// <summary>Almofada, ombro, pulseira, topo da cabeça, barba e barriga: o que não é mão, rosto nem lata.</summary>
    private static Color[] Still(Color[] picture) =>
        [.. picture.Where((_, i) =>
        {
            var (y, x) = Math.DivRem(i, PictureWidth);
            return y < Desk - 17 || (y < Desk - 4 && x < Left + 3) || (y is >= Desk - 7 and < Desk - 5 && x < Left + 9);
        })];

    private static Color[] Draw(Action<Canvas> draw)
    {
        var canvas = new Canvas(PictureWidth, 45);
        draw(canvas);
        return canvas.Pixels;
    }

    private static Color[] Paint(Agent? agent, params Mover[] movers) => Paint(agent, 1, movers);

    private static Color[] Paint(Agent? agent, int frame, params Mover[] movers)
    {
        var painter = new OfficePainter(3, Scenario.All[0]);
        var seats = new Agent?[9];
        seats[Seat] = agent;
        painter.Paint(seats, frame, movers);
        return painter.Pixels;
    }

    private static List<Mover> Play(Choreography choreography, Agent? agent)
    {
        var movers = new List<Mover>();
        do
        {
            Show(choreography, agent);
            movers.AddRange(choreography.Movers);
        }
        while (choreography.Movers.Count > 0);

        return movers;
    }

    private static void Show(Choreography choreography, Agent? agent)
    {
        var seats = new Agent?[9];
        seats[Seat] = agent;
        choreography.Update(new OfficeSnapshot(seats, 3, DataStatus.Ready), Step);
    }

    private static Agent Person(bool subagent) =>
        new("a", "", "", subagent, AgentState.Working, default) { Character = Veteran };
}
