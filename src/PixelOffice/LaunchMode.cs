namespace PixelOffice;

public enum LaunchMode
{
    Settings,
    ScreenSaver,
    Preview,
    Window,
}

public static class LaunchArguments
{
    public static LaunchMode Parse(IReadOnlyList<string> args)
    {
        var option = args.Count == 0 ? "" : args[0].Trim().ToLowerInvariant().Split(':')[0];
        return option switch
        {
            "/s" or "-s" => LaunchMode.ScreenSaver,
            "/p" or "-p" => LaunchMode.Preview,
            "/w" or "-w" => LaunchMode.Window,
            _ => LaunchMode.Settings,
        };
    }
}
