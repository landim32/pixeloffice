using System.Text.Json.Serialization;
using PixelOffice.Core.Office;

namespace PixelOffice.Core.Storage;

/// <summary>Escolhas do usuário. Nulo é o que ele ainda não escolheu.</summary>
/// <param name="QuickEntry">Se os subagentes sobem e descem por baixo da mesa, em vez de caminhar.</param>
public sealed record UserChoices(
    string? Language = null,
    string? Scenario = null,
    [property: JsonConverter(typeof(JsonStringEnumConverter<AgentTools>))] AgentTools DisabledTools = AgentTools.None,
    bool QuickEntry = true);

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

    public bool TrySaveQuickEntry(bool enabled) =>
        _file.TryUpdate(saved => (saved ?? new UserChoices()) with { QuickEntry = enabled });

    public bool TrySaveTool(AgentTools tool, bool enabled) => _file.TryUpdate(saved =>
    {
        var choices = saved ?? new UserChoices();
        return choices with
        {
            DisabledTools = enabled ? choices.DisabledTools & ~tool : choices.DisabledTools | tool,
        };
    });
}
