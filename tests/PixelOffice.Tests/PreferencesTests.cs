using PixelOffice.Core.Office;
using PixelOffice.Core.Storage;

namespace PixelOffice.Tests;

public sealed class PreferencesTests : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("pixeloffice-");

    public void Dispose() => _folder.Delete(recursive: true);

    [Fact]
    public void Choices_are_seen_by_another_program_and_do_not_erase_each_other()
    {
        var other = new Preferences(_folder.FullName);
        other.TryReadChange(out var choices);
        Assert.Equal(new UserChoices(), choices);
        Assert.False(other.TryReadChange(out _));

        Assert.True(new Preferences(_folder.FullName).TrySaveLanguage("en"));
        Assert.True(new Preferences(_folder.FullName).TrySaveScenario("christmas"));
        Assert.True(other.TryReadChange(out choices));
        Assert.Equal(new UserChoices("en", "christmas"), choices);

        Assert.True(new Preferences(_folder.FullName).TrySaveLanguage("pt-BR"));
        Assert.True(other.TryReadChange(out choices));
        Assert.Equal(new UserChoices("pt-BR", "christmas"), choices);
    }

    [Fact]
    public void File_from_a_previous_version_keeps_its_language()
    {
        File.WriteAllText(Path.Combine(_folder.FullName, "settings.json"), """{ "Language": "en" }""");

        Assert.True(new Preferences(_folder.FullName).TryReadChange(out var choices));
        Assert.Equal(new UserChoices("en", QuickEntry: true), choices);
    }

    [Fact]
    public void Quick_entry_is_on_until_turned_off()
    {
        var preferences = new Preferences(_folder.FullName);
        Assert.True(preferences.TrySaveLanguage("en"));
        preferences.TryReadChange(out var choices);
        Assert.True(choices.QuickEntry);

        Assert.True(preferences.TrySaveQuickEntry(false));
        Assert.True(preferences.TrySaveScenario("christmas"));
        Assert.True(new Preferences(_folder.FullName).TryReadChange(out choices));
        Assert.Equal(new UserChoices("en", "christmas", QuickEntry: false), choices);
    }

    [Fact]
    public void Tools_are_turned_off_and_on_one_at_a_time()
    {
        var preferences = new Preferences(_folder.FullName);
        Assert.True(preferences.TrySaveLanguage("en"));
        Assert.True(preferences.TrySaveTool(AgentTools.Claude, enabled: false));
        Assert.True(preferences.TrySaveTool(AgentTools.Copilot, enabled: false));
        Assert.True(new Preferences(_folder.FullName).TryReadChange(out var choices));
        Assert.Equal(new UserChoices("en", null, AgentTools.Claude | AgentTools.Copilot), choices);

        Assert.True(preferences.TrySaveTool(AgentTools.Claude, enabled: true));
        Assert.True(new Preferences(_folder.FullName).TryReadChange(out choices));
        Assert.Equal(AgentTools.Copilot, choices.DisabledTools);
    }
}
