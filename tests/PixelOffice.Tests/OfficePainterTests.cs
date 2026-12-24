using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class OfficePainterTests
{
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
        Assert.Equal((Character.All.Count * Poses.Length) - 1, drawings.Distinct().Count());
    }

    [Fact]
    public void Character_looks_the_same_in_every_seat()
    {
        for (var character = 0; character < Character.All.Count; character++)
        {
            var expected = Text(DrawAlone(character, AgentState.Idle, 0, 0));
            for (var seat = 0; seat < SeatMap.MaxVisibleAgents; seat++)
            {
                var (x, desk) = OfficePainter.SeatAt(seat);
                Assert.Equal(expected, Text(DrawAlone(character, AgentState.Idle, x, desk)));
            }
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
    public void Picture_has_no_transparent_pixels() =>
        Assert.All(Paint(null), color => Assert.Equal(255, color.A));

    private static Color[] Paint(AgentState? state, int frame = 1)
    {
        var painter = new OfficePainter();
        var seats = new Agent?[SeatMap.MaxVisibleAgents];
        seats[0] = state is { } value ? new Agent("a", "", "", false, value, default) : null;
        painter.Paint(seats, frame);
        return painter.Pixels;
    }

    /// <summary>Desenha só o personagem, em uma imagem vazia, e recorta a área ao redor dele.</summary>
    private static Color[] DrawAlone(int character, AgentState state, int x, int desk, int variant = 0)
    {
        const int Margin = 30;
        var (width, height) = (OfficePainter.Width + (2 * Margin), OfficePainter.Height + (2 * Margin));
        var canvas = new Canvas(width, height);
        Character.All[character][variant].Draw(canvas, x + Margin, desk + Margin, state, 1);
        Assert.All(canvas.Pixels.Skip((desk + Margin + 2) * width), color => Assert.Equal(0, color.A));
        return Crop(canvas.Pixels, new Rectangle(x + Margin - 10, desk + Margin - 25, 40, 27), width);
    }

    private static Color[] Crop(Color[] picture, Rectangle area, int width = OfficePainter.Width) =>
    [
        .. from y in Enumerable.Range(area.Y, area.Height)
           from x in Enumerable.Range(area.X, area.Width)
           select picture[(y * width) + x],
    ];

    private static string Text(Color[] picture) => string.Concat(picture.Select(color => color.PackedValue.ToString("x8")));
}
