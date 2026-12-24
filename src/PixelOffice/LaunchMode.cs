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

    /// <summary>Janela do Windows que pediu as configurações (<c>/c:&lt;hwnd&gt;</c>), ou zero.</summary>
    public static nint OwnerWindow(IReadOnlyList<string> args) =>
        args.Count > 0 && args[0].Trim().Split(':') is [_, var handle] && nint.TryParse(handle, out var owner) ? owner : 0;
}
