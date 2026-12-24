namespace PixelOffice.Core.Storage;

/// <summary>Escolhas do usuário, em <c>settings.json</c>.</summary>
public sealed class Preferences(string folder)
{
    private readonly JsonFile<Content> _file = new(Path.Combine(folder, "settings.json"));

    /// <summary>Informa o idioma gravado, se o arquivo mudou desde a última consulta.</summary>
    public bool TryReadLanguageChange(out string? language)
    {
        var changed = _file.TryReadChange(out var content);
        language = content?.Language;
        return changed;
    }

    public bool TrySaveLanguage(string language) => _file.TryUpdate(_ => new Content(language));

    private sealed record Content(string? Language);
}
