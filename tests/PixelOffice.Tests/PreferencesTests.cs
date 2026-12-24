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
        Assert.Equal(new UserChoices("en"), choices);
    }
}
