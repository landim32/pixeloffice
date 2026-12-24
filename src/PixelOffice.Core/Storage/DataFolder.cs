namespace PixelOffice.Core.Storage;

/// <summary>Única pasta em que o PixelOffice grava.</summary>
public static class DataFolder
{
    public static string Default { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PixelOffice");
}
