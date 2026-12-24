namespace PixelOffice.Core.Storage;

/// <summary>Escolhas do usuário. Nulo é o que ele ainda não escolheu.</summary>
public sealed record UserChoices(string? Language = null, string? Scenario = null);

/// <summary>Guarda as escolhas do usuário em <c>settings.json</c>.</summary>
public sealed class Preferences(string folder)
{
    private readonly JsonFile<UserChoices> _file = new(Path.Combine(folder, "settings.json"));

    /// <summary>Informa as escolhas gravadas, se o arquivo mudou desde a última consulta.</summary>
    public bool TryReadChange(out UserChoices choices)
    {
        var changed = _file.TryReadChange(out var content);
        choices = content ?? new UserChoices();
        return changed;
    }

    public bool TrySaveLanguage(string language) =>
        _file.TryUpdate(saved => (saved ?? new UserChoices()) with { Language = language });

    public bool TrySaveScenario(string scenario) =>
        _file.TryUpdate(saved => (saved ?? new UserChoices()) with { Scenario = scenario });
}
