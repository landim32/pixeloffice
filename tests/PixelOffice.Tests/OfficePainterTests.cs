using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class OfficePainterTests
{
    private const int SceneWidth = 160;

    // Um estado para cada pose.
    private static readonly AgentState[] Poses =
    [
        AgentState.Working, AgentState.Reading, AgentState.Planning, AgentState.Error,
        AgentState.WaitingAnswer, AgentState.Idle, AgentState.Sleeping,
    ];

    [Fact]
    public void Every_character_has_all_the_variants()
    {
        Assert.Equal(Agent.CharacterCount, Character.All.Count);
        Assert.All(Character.All, looks => Assert.Equal(Agent.VariantCount, looks.Count));
    }

    [Fact]
    public void Variants_change_colors_but_not_the_shape()
    {
        for (var character = 0; character < Agent.CharacterCount; character++)
        {
            foreach (var pose in Poses)
            {
                var variants = Enumerable.Range(0, Agent.VariantCount)
                    .Select(variant => DrawAlone(character, pose, 0, 0, variant))
                    .ToArray();
                Assert.Equal(Agent.VariantCount, variants.Select(Text).Distinct().Count());
                Assert.Single(variants.Select(drawing => string.Concat(drawing.Select(color => color.A > 0 ? '#' : '.'))).Distinct());
            }
        }
    }

    [Fact]
    public void Every_character_looks_different_in_every_pose()
    {
        var drawings =
            from character in Enumerable.Range(0, Character.All.Count)
            from pose in Poses
            select Text(DrawAlone(character, pose, 0, 0));

        // Com óculos escuros, o da camisa havaiana só se distingue dormindo pelo "Zzz", desenhado à parte.
        // O Papai Noel ri do mesmo jeito ocioso e dormindo.
        Assert.Equal((Character.All.Count * Poses.Length) - 2, drawings.Distinct().Count());
    }

    [Fact]
    public void Character_looks_the_same_in_every_seat()
    {
        for (var character = 0; character < Character.All.Count; character++)
        {
            var expected = Text(DrawAlone(character, AgentState.Idle, 0, 0));
            foreach (var (x, desk) in SeatsOf(new OfficePainter(4, Scenario.All[0]), 4))
            {
                Assert.Equal(expected, Text(DrawAlone(character, AgentState.Idle, x, desk)));
            }
        }
    }

    [Fact]
    public void Smallest_office_keeps_the_approved_layout()
    {
        var painter = new OfficePainter(3, Scenario.All[0]);

        Assert.Equal((160, 90), (painter.Width, painter.Height));
        Assert.Equal(
            [new(1, 31), new(50, 31), new(99, 31), new(5, 55), new(54, 55), new(103, 55), new(10, 80), new(59, 80), new(108, 80)],
            SeatsOf(painter, 3));
    }

    [Fact]
    public void Every_office_has_the_same_proportion_and_room_for_every_seat()
    {
        const int DeskWidth = 47;
        for (var size = 3; size <= 20; size++)
        {
            var painter = new OfficePainter(size, Scenario.All[0]);
            Assert.Equal(painter.Width * 9, painter.Height * 16);

            var seats = SeatsOf(painter, size);
            Assert.All(seats, seat => Assert.InRange(seat.X + DeskWidth, 0, painter.Width));
            Assert.All(seats, seat => Assert.InRange(seat.Y, 31, painter.Height - 10));
            for (var i = size; i < seats.Length; i++)
            {
                Assert.True(seats[i].Y - seats[i - size].Y >= 24);
            }

            for (var i = 0; i < seats.Length - 1; i++)
            {
                Assert.True(i % size == size - 1 || seats[i + 1].X - seats[i].X >= DeskWidth);
            }

            painter.Paint(new Agent?[size * size], 1);
            Assert.All(painter.Pixels, color => Assert.Equal(255, color.A));
        }
    }

    [Fact]
    public void Cat_wakes_up_only_when_someone_is_waiting()
    {
        var cat = new Rectangle(0, 73, 12, 7);
        var calm = Crop(Paint(AgentState.Working), cat);

        Assert.Equal(calm, Crop(Paint(AgentState.Error), cat));
        Assert.NotEqual(calm, Crop(Paint(AgentState.WaitingPermission), cat));
        Assert.NotEqual(calm, Crop(Paint(AgentState.WaitingAnswer), cat));
    }

    [Fact]
    public void Server_lights_blink_only_while_commands_run()
    {
        var servers = new Rectangle(151, 9, 9, 44);

        Assert.Equal(Crop(Paint(AgentState.Working, 1), servers), Crop(Paint(AgentState.Working, 3), servers));
        Assert.NotEqual(Crop(Paint(AgentState.Running, 1), servers), Crop(Paint(AgentState.Running, 3), servers));
    }

    [Fact]
    public void Walkers_pass_behind_everyone_seated_in_the_row()
    {
        foreach (var (character, variant) in Looks())
        {
            var seats = new Agent?[9];
            seats[0] = Person(1);
            var walker = Person(character, variant);
            var still = PaintScene(seats);
            var visible = 0;
            for (var offset = -1.7; offset <= 0; offset += 0.05)
            {
                var moving = PaintScene(seats, new Mover(walker, 1, offset, 0, false));

                // Quem está sentado e o monitor dele ficam intactos; o resto do corpo aparece atrás.
                var alone = new Canvas(160, 90);
                Character.All[1][0].Draw(alone, 7, 31, AgentState.Working, 1);
                Furniture.DrawMonitor(alone, 24, 31, AgentLook.ColorOf(AgentState.Working));
                Assert.All(
                    Enumerable.Range(0, alone.Pixels.Length).Where(i => alone.Pixels[i].A > 0),
                    i => Assert.Equal(still[i], moving[i]));
                visible += still.SequenceEqual(moving) ? 0 : 1;
            }

            // Dos 35 passos, só alguns ficam fora da cena ou totalmente encobertos.
            Assert.InRange(visible, 25, 35);
        }
    }

    [Fact]
    public void Walkers_start_and_finish_out_of_the_scene()
    {
        foreach (var (character, variant) in Looks())
        {
            for (var size = 3; size <= 10; size++)
            {
                var painter = new OfficePainter(size, Scenario.All[0]);
                var empty = new Agent?[size * size];
                painter.Paint(empty, 1);
                var still = painter.Pixels.ToArray();
                for (var row = 0; row < size; row++)
                {
                    var first = row * size;
                    painter.Paint(
                        empty, 1,
                        new Mover(Person(character, variant), first, -0.7, 0, false),
                        new Mover(Person(character, variant), first + size - 1, 1.25, 0, true));
                    Assert.Equal(still, painter.Pixels);
                }
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Desk_hides_the_body_of_those_sitting_down(bool subagent)
    {
        var desk = new Rectangle(0, 55, 160, 6);
        var still = PaintScene(new Agent?[9]);
        foreach (var (character, variant) in Looks())
        {
            var person = Person(character, variant, subagent);
            for (var seated = 0.1; seated < 1; seated += 0.1)
            {
                var moving = PaintScene(new Agent?[9], new Mover(person, 4, 0, seated, false));
                Assert.Equal(Crop(still, desk), Crop(moving, desk));
                Assert.True(seated < 0.35 || !still.SequenceEqual(moving));
            }

            if (subagent)
            {
                Assert.Equal(still, PaintScene(new Agent?[9], new Mover(person, 4, 0, 0.001, false)));
            }
        }
    }

    private static IEnumerable<(int Character, int Variant)> Looks() =>
        from character in Enumerable.Range(0, Agent.CharacterCount)
        from variant in Enumerable.Range(0, Agent.VariantCount)
        select (character, variant);

    private static Agent Person(int character, int variant = 0, bool subagent = false) =>
        new("a", "", "", subagent, AgentState.Working, default) { Character = character, Variant = variant };

    private static Color[] PaintScene(Agent?[] seats, params Mover[] movers)
    {
        var painter = new OfficePainter(3, Scenario.All[0]);
        painter.Paint(seats, 1, movers);
        return painter.Pixels;
    }

    private static Point[] SeatsOf(OfficePainter painter, int size) =>
        [.. Enumerable.Range(0, size * size).Select(painter.SeatAt)];

    private static Color[] Paint(AgentState state, int frame = 1)
    {
        var painter = new OfficePainter(3, Scenario.All[0]);
        var seats = new Agent?[9];
        seats[0] = new Agent("a", "", "", false, state, default);
        painter.Paint(seats, frame);
        return painter.Pixels;
    }

    /// <summary>Desenha só o personagem, em uma imagem vazia, e recorta a área ao redor dele.</summary>
    private static Color[] DrawAlone(int character, AgentState state, int x, int desk, int variant = 0)
    {
        const int Margin = 30;
        var (width, height) = (300, 200);
        var canvas = new Canvas(width, height);
        Character.All[character][variant].Draw(canvas, x + Margin, desk + Margin, state, 1);
        Assert.All(canvas.Pixels.Skip((desk + Margin + 2) * width), color => Assert.Equal(0, color.A));
        return Crop(canvas.Pixels, new Rectangle(x + Margin - 10, desk + Margin - 25, 40, 27), width);
    }

    private static Color[] Crop(Color[] picture, Rectangle area, int width = SceneWidth) =>
    [
        .. from y in Enumerable.Range(area.Y, area.Height)
           from x in Enumerable.Range(area.X, area.Width)
           select picture[(y * width) + x],
    ];

    private static string Text(Color[] picture) => string.Concat(picture.Select(color => color.PackedValue.ToString("x8")));
}
