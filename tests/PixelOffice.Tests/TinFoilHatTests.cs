using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class TinFoilHatTests
{
    private const int TinFoil = 2;
    private const int Seat = 4;
    private const double Step = 1.0 / 12;

    private static readonly Color Alien = Canvas.Hex(0x70d868);
    private static readonly Color EyeWhite = Canvas.Hex(0xf6f6ff);
    private static readonly Color Pupil = Canvas.Hex(0x1c1426);
    private static readonly Color Scream = Canvas.Hex(0x5a1420);

    private readonly Choreography _choreography = new();

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Is_always_abducted_when_leaving(bool subagent)
    {
        Show(null);
        Play(Person(subagent));
        var leaving = Play(null);

        Assert.InRange(leaving.Count * Step, 2, 4);
        Assert.All(leaving, mover => Assert.Equal((Seat, 0.0, 1.0), (mover.Seat, mover.Offset, mover.Seated)));
        Assert.All(leaving, mover => Assert.True(mover.Abduction > 0));
        Assert.Contains(leaving, mover => Paint(null, 1, mover).Contains(Alien));
    }

    [Fact]
    public void Others_leave_without_a_saucer()
    {
        for (var character = 0; character < Agent.CharacterCount; character++)
        {
            Assert.Equal(character == TinFoil, Character.All[character][0].IsAbducted);
        }

        Show(null);
        Play(Person(false) with { Character = 0 });
        Assert.All(Play(null), mover => Assert.Equal(0, mover.Abduction));
    }

    [Theory]
    [InlineData(false, 6)]
    [InlineData(true, 10)]
    public void Leaving_before_sitting_is_abducted_from_the_same_point(bool subagent, int steps)
    {
        Show(null);
        for (var i = 0; i < steps; i++)
        {
            Show(Person(subagent));
        }

        var before = Assert.Single(_choreography.Movers);
        var leaving = Play(null);
        Assert.All(leaving, mover => Assert.Equal((before.Offset, before.Seated), (mover.Offset, mover.Seated)));
        Assert.True(leaving[^1].Abduction > 0.9);
    }

    [Fact]
    public void Coming_back_during_the_abduction_dismisses_the_saucer()
    {
        Show(null);
        Play(Person(false));
        for (var i = 0; i < 12; i++)
        {
            Show(null);
        }

        Show(Person(false));
        Assert.Empty(_choreography.Movers);
        Assert.NotNull(_choreography.Seated[Seat]);
        Show(null);
        Assert.InRange(Assert.Single(_choreography.Movers).Abduction, 0.001, 0.1);
    }

    [Fact]
    public void Chair_stays_taken_until_the_saucer_leaves()
    {
        Show(null);
        Play(Person(false));
        var next = Person(true) with { Key = "b", Character = 0 };
        do
        {
            Show(next);
            Assert.All(
                _choreography.Movers.Where(_ => _choreography.Movers.Any(mover => mover.Abduction > 0)),
                mover => Assert.True(mover.Agent.Key == "a" || mover.Seated == 0));
        }
        while (_choreography.Movers.Count > 0);

        Assert.Equal("b", _choreography.Seated[Seat]?.Key);
    }

    [Fact]
    public void Saucer_descends_lifts_and_leaves_nothing_behind()
    {
        for (var size = 3; size <= 5; size++)
        {
            for (var seat = 0; seat < size * size; seat++)
            {
                var painter = new OfficePainter(size, Scenario.All[0]);
                Color[] Scene(double abduction)
                {
                    var seats = new Agent?[size * size];
                    Mover[] movers = abduction < 0 ? [] : [new Mover(Person(false), seat, 0, 1, false, abduction)];
                    painter.Paint(seats, 1, movers);
                    return [.. painter.Pixels];
                }

                var empty = Scene(-1);
                Assert.Equal(10, Scene(0.3).Count(color => color == Alien) - empty.Count(color => color == Alien));
                Assert.Contains(Scream, Scene(0.45));
                Assert.DoesNotContain(EyeWhite, Scene(0.8).Except(empty));
                Assert.Equal(empty, Scene(1));
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Looks_both_ways_before_sitting(bool subagent)
    {
        // Qualquer que seja o quadro em que a chegada começa.
        for (var start = 0; start < 12; start++)
        {
            var choreography = new Choreography();
            choreography.Update(Office(null), Step);
            var glances = new HashSet<bool>();
            var tick = start;
            do
            {
                choreography.Update(Office(Person(subagent)), Step);
                foreach (var mover in choreography.Movers)
                {
                    var scene = Paint(null, tick * OfficePainter.AnimationsPerSecond / 12, mover);
                    if (scene.Count(color => color == EyeWhite) >= 6)
                    {
                        glances.Add(LooksRight(scene));
                    }
                }

                tick++;
            }
            while (choreography.Movers.Count > 0);

            Assert.Equal(2, glances.Count);
            Assert.InRange((tick - start) * Step, 0.5, subagent ? 2 : 4);
        }
    }

    [Fact]
    public void Jumps_in_place_while_there_is_an_error()
    {
        for (var variant = 0; variant < Agent.VariantCount; variant++)
        {
            var person = Person(false) with { State = AgentState.Error, Variant = variant };
            var heights = new HashSet<int>();
            for (var frame = 0; frame < 24; frame++)
            {
                var scene = Paint(person, frame);
                var empty = Paint(null, frame);
                Assert.Contains(Scream, scene);
                var changed = Enumerable.Range(0, scene.Length)
                    .Where(i => scene[i] != empty[i] && i % 160 is > 50 and < 72).ToArray();
                heights.Add(changed.Min(i => i / 160));

                // Dentro do próprio lugar, à esquerda da etiqueta e sem passar da mesa.
                Assert.All(changed, i => Assert.InRange(i / 160, 20, 54));
                Assert.All(changed, i => Assert.InRange(i % 160, 54, 81));
            }

            Assert.True(heights.Count >= 3);
            Assert.True(heights.Max() - heights.Min() >= 4);
        }
    }

    private static bool LooksRight(Color[] scene)
    {
        // A pupila fica do lado para onde ele olha.
        var white = Enumerable.Range(0, scene.Length).Where(i => scene[i] == EyeWhite).ToArray();
        return white.Count(i => scene[i + 1] == Pupil) > white.Count(i => scene[i - 1] == Pupil);
    }

    private static Color[] Paint(Agent? agent, int frame, params Mover[] movers)
    {
        var painter = new OfficePainter(3, Scenario.All[0]);
        var seats = new Agent?[9];
        seats[Seat] = agent;
        painter.Paint(seats, frame, movers);
        return painter.Pixels;
    }

    private List<Mover> Play(Agent? agent)
    {
        var movers = new List<Mover>();
        do
        {
            Show(agent);
            movers.AddRange(_choreography.Movers);
        }
        while (_choreography.Movers.Count > 0);

        return movers;
    }

    private void Show(Agent? agent) => _choreography.Update(Office(agent), Step);

    private static OfficeSnapshot Office(Agent? agent)
    {
        var seats = new Agent?[9];
        seats[Seat] = agent;
        return new OfficeSnapshot(seats, 3, DataStatus.Ready);
    }

    private static Agent Person(bool subagent) =>
        new("a", "", "", subagent, AgentState.Working, default) { Character = TinFoil };
}
