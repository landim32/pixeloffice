namespace PixelOffice.Tests;

public class LaunchModeTests
{
    [Theory]
    [InlineData("/s", LaunchMode.ScreenSaver)]
    [InlineData("/S", LaunchMode.ScreenSaver)]
    [InlineData("-s", LaunchMode.ScreenSaver)]
    [InlineData("/c", LaunchMode.Settings)]
    [InlineData("/c:12345", LaunchMode.Settings)]
    [InlineData("/p", LaunchMode.Preview)]
    [InlineData("/P:12345", LaunchMode.Preview)]
    [InlineData("/w", LaunchMode.Window)]
    [InlineData("/desconhecido", LaunchMode.Settings)]
    public void Parses_first_argument(string argument, LaunchMode expected) =>
        Assert.Equal(expected, LaunchArguments.Parse([argument, "12345"]));

    [Theory]
    [InlineData(true, "/w", "/top")]
    [InlineData(true, "-W", "-TOP")]
    [InlineData(false, "/w")]
    [InlineData(false, "/s", "/top")]
    [InlineData(false, "/top")]
    public void Only_the_window_can_stay_on_top(bool expected, params string[] arguments) =>
        Assert.Equal(expected, LaunchArguments.IsTopMost(arguments));

    [Fact]
    public void No_arguments_opens_settings() => Assert.Equal(LaunchMode.Settings, LaunchArguments.Parse([]));

    [Theory]
    [InlineData(0, "/c")]
    [InlineData(0)]
    [InlineData(0, "/c:abc")]
    [InlineData(1234, "/C:1234")]
    public void Reads_the_window_that_asked_for_the_settings(int expected, params string[] args) =>
        Assert.Equal((nint)expected, LaunchArguments.OwnerWindow(args));
}
