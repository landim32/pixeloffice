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

    /// <summary>Indica se a janela deve ficar à frente das outras (<c>/w /top</c>).</summary>
    public static bool IsTopMost(IReadOnlyList<string> args) =>
        Parse(args) == LaunchMode.Window
        && args.Skip(1).Any(arg => arg.Trim().ToLowerInvariant() is "/top" or "-top");
}
