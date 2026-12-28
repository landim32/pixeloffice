using Microsoft.Xna.Framework;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class CatPaintingTests
{
    [Fact]
    public void Every_pose_is_different_and_fits_the_picture()
    {
        var pictures = Enum.GetValues<CatPose>().Select(pose =>
        {
            var canvas = new Canvas(Cat.PictureSize, Cat.PictureSize);
            At(pose, 1, 1, 24).Draw(canvas, 1, 0);
            Assert.Contains(canvas.Pixels[^Cat.PictureSize..], color => color.A > 0);
            return string.Concat(canvas.Pixels.Select(color => color.PackedValue.ToString("x8")));
        });

        Assert.Equal(6, pictures.Distinct().Count());
    }

    [Fact]
    public void Startled_cat_bristles_little_by_little_and_trembles()
    {
        var startled = At(CatPose.Startled, 1, 1, 24);
        var stages = Enumerable.Range(0, 10).Select(i => (startled with { Progress = i / 10.0 }).BristlingStage).ToArray();
        Assert.Equal([0, 1, 2, 3], stages.Distinct().Order());
        Assert.Equal(stages[..5].Order(), stages[..5]);

        // O pelo arrepiado ocupa cada vez mais espaço.
        var sizes = new[] { 0, 0.25, 0.45 }.Select(progress =>
        {
            var canvas = new Canvas(Cat.PictureSize, Cat.PictureSize);
            (startled with { Progress = progress }).Draw(canvas, 1, 0);
            return canvas.Pixels.Count(color => color.A > 0);
        }).ToArray();
        Assert.True(sizes[0] < sizes[1] && sizes[1] < sizes[2]);
    }

    [Fact]
    public void Every_character_pets_with_its_own_look()
    {
        var pictures =
            from character in Enumerable.Range(0, Agent.CharacterCount)
            from variant in Enumerable.Range(0, Agent.VariantCount)
            from state in new[] { AgentState.Idle, AgentState.Sleeping }
            select string.Concat(Enumerable.Range(0, 6).Select(frame =>
            {
                var canvas = new Canvas(80, 60);
                var person = Character.All[character][variant];
                person.DrawPetting(canvas, 20, 40, state, frame + 1);
                person.DrawPettingHand(canvas, 20, 40, frame + 1);
                Assert.All(canvas.Pixels.Skip(42 * 80), color => Assert.Equal(0, color.A));
                return string.Concat(canvas.Pixels.Select(color => color.PackedValue.ToString("x8")));
            }));

        // Os óculos escuros da camisa havaiana escondem os olhos fechados.
        Assert.Equal((Agent.CharacterCount * Agent.VariantCount * 2) - Agent.VariantCount, pictures.Distinct().Count());
    }

    [Fact]
    public void Petting_changes_only_the_desk_where_the_cat_is()
    {
        var painter = new OfficePainter(3, Scenario.All[0]);
        var seats = Enumerable.Range(0, 9)
            .Select(i => (Agent?)new Agent($"{i}", "", "", false, AgentState.Sleeping, default) { Character = i })
            .ToArray();
        var alone = Paint(painter, seats, null);
        var petted = Paint(painter, seats, At(CatPose.Petted, 1, 1, 24));
        var seat = painter.SeatAt(4);

        for (var i = 0; i < alone.Length; i++)
        {
            var (y, x) = Math.DivRem(i, painter.Width);
            if (x < seat.X || x > seat.X + 47 || y < seat.Y - 28 || y >= seat.Y)
            {
                Assert.Equal(alone[i], petted[i]);
            }
        }

        Assert.NotEqual(alone, petted);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Whole_cat_is_visible_wherever_it_goes(int scenario)
    {
        foreach (var size in new[] { 3, 5 })
        {
            var painter = new OfficePainter(size, Scenario.All[scenario]);
            var cat = new OfficeCat(new Random(3));
            var seats = new Agent?[size * size];
            for (var i = 0; i < 3000; i++)
            {
                cat.Update(seats, size, true, 0.2);
                var place = painter.Locate(cat.Current);
                Assert.InRange(place.X, 5, painter.Width - 6);
                Assert.InRange(place.Y, 12, painter.Height - 10);
            }
        }
    }

    private static Cat At(CatPose pose, int row, int column, double x)
    {
        var spot = new CatSpot(row, column, x);
        return new Cat(pose, spot, spot, 0, false);
    }

    private static Color[] Paint(OfficePainter painter, Agent?[] seats, Cat? cat)
    {
        painter.Paint(seats, [.. seats.Select(_ => double.PositiveInfinity)], 1, [], cat);
        return [.. painter.Pixels];
    }
}
