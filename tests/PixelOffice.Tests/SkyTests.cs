using Microsoft.Xna.Framework;
using PixelOffice.Art;

namespace PixelOffice.Tests;

public class SkyTests
{
    // Madrugada, nascer do sol, dia, entardecer, anoitecer e noite.
    internal static readonly TimeOnly[] Phases =
        [new(3, 0), new(6, 0), new(12, 0), new(17, 0), new(18, 30), new(21, 0)];

    private static readonly Sky[] Day =
        [.. Enumerable.Range(0, 24 * 60).Select(minute => new Sky(TimeOnly.MinValue.AddMinutes(minute)))];

    [Theory]
    [InlineData(5, 59, false)]
    [InlineData(6, 0, true)]
    [InlineData(17, 59, true)]
    [InlineData(18, 0, false)]
    public void Sun_rises_at_six_and_sets_at_eighteen(int hour, int minute, bool isUp) =>
        Assert.Equal(isUp, new Sky(new TimeOnly(hour, minute)).Sun is not null);

    [Fact]
    public void Sun_crosses_to_the_right_and_is_highest_at_noon()
    {
        var path = Day.Select(sky => sky.Sun).OfType<Point>().ToArray();
        Assert.Equal(12 * 60, path.Length);
        Assert.Equal(path.OrderBy(sun => sun.X), path);
        Assert.True(path[0].X < path[^1].X);

        var noon = path[path.Length / 2];
        Assert.Equal(path.Min(sun => sun.Y), noon.Y);
        Assert.True(noon.Y < path[0].Y && noon.Y < path[^1].Y);
    }

    [Fact]
    public void Phases_are_different_from_the_darkest_to_the_brightest()
    {
        var skies = Phases.Select(time => new Sky(time).Bands).ToArray();
        Assert.All(skies, bands => Assert.Equal(4, bands.Count));
        Assert.Equal(skies.Length, skies.Select(bands => string.Join(' ', bands)).Distinct().Count());

        var brightness = skies.Select(bands => bands.Sum(color => color.R + color.G + color.B)).ToArray();
        Assert.All(brightness[1..], other => Assert.True(brightness[0] < other));
        Assert.All(brightness.Where((_, i) => i != 2), other => Assert.True(brightness[2] > other));
    }

    [Fact]
    public void Stars_and_moon_only_appear_in_a_dark_sky()
    {
        Assert.NotNull(Day[0].Moon);
        Assert.Equal(1, Day[0].Stars);
        Assert.All(Day.Where(sky => sky.Sun is not null || sky.Daylight >= 1), sky => Assert.Equal(0, sky.Stars));
        Assert.All(Day.Where(sky => sky.Stars <= 0), sky => Assert.Null(sky.Moon));
    }

    [Fact]
    public void Sky_changes_little_by_little_all_day_long()
    {
        for (var minute = 0; minute < Day.Length; minute++)
        {
            // Depois das 23:59 vem a meia-noite.
            var (now, next) = (Day[minute], Day[(minute + 1) % Day.Length]);
            foreach (var (a, b) in now.Bands.Zip(next.Bands))
            {
                Assert.InRange(Math.Abs(a.R - b.R), 0, 6);
                Assert.InRange(Math.Abs(a.G - b.G), 0, 6);
                Assert.InRange(Math.Abs(a.B - b.B), 0, 6);
            }

            AssertGradual(now.Stars, next.Stars);
            AssertGradual(now.Daylight, next.Daylight);
            AssertGradual(now.CityLights, next.CityLights);
        }
    }

    private static void AssertGradual(double now, double next)
    {
        Assert.InRange(now, 0, 1);
        Assert.InRange(Math.Abs(next - now), 0, 0.05);
    }
}
