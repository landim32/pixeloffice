using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using PixelOffice.Localization;

namespace PixelOffice.Tests;

public class TextsTests
{
    [Fact]
    public void English_and_portuguese_are_available() =>
        Assert.Equal(["en", "pt-BR"], Texts.Languages.Select(language => language.Name));

    [Fact]
    public void Every_language_translates_every_text()
    {
        var expected = Read(Texts.Languages[0]);
        Assert.All(Texts.Languages, language =>
        {
            var texts = Read(language);
            Assert.Equal(expected.Keys.Order(), texts.Keys.Order());
            Assert.All(texts, text =>
            {
                Assert.False(string.IsNullOrWhiteSpace(text.Value));
                Assert.Equal(Placeholders(expected[text.Key]), Placeholders(text.Value));
            });
        });
    }

    [Fact]
    public void Every_text_used_by_the_program_exists()
    {
        var known = Read(Texts.Languages[0]).Keys;
        var used = typeof(Texts).GetMembers()
            .Where(member => member.Name is not (nameof(Texts.Languages) or nameof(Texts.Language) or nameof(Texts.Use)))
            .Where(member => member.DeclaringType == typeof(Texts) && !member.Name.StartsWith("get_"))
            .Select(member => member.Name);
        Assert.Equal(known.Order(), used.Order());
    }

    [Theory]
    [InlineData("en", "subagent")]
    [InlineData("pt-BR", "subagente")]
    public void Subagent_without_a_name_has_a_generic_one(string language, string expected) =>
        Assert.Equal(expected, Read(CultureInfo.GetCultureInfo(language))["UnnamedSubagent"]);

    [Theory]
    [InlineData("en", "pt-BR", "en")]
    [InlineData("PT-br", "en-US", "pt-BR")]
    [InlineData(null, "pt-BR", "pt-BR")]
    [InlineData(null, "pt-PT", "pt-BR")]
    [InlineData(null, "en-GB", "en")]
    [InlineData(null, "ja-JP", "en")]
    [InlineData("xx", "pt-BR", "pt-BR")]
    public void Saved_language_wins_then_windows_then_english(string? saved, string windows, string expected) =>
        Assert.Equal(expected, Texts.Choose(saved, CultureInfo.GetCultureInfo(windows)).Name);

    private static Dictionary<string, string> Read(CultureInfo language) =>
        new ResourceManager("PixelOffice.Localization.Strings", typeof(Texts).Assembly)
            .GetResourceSet(language, createIfNotExists: true, tryParents: false)!
            .Cast<DictionaryEntry>()
            .ToDictionary(entry => (string)entry.Key, entry => (string)entry.Value!);

    private static IEnumerable<string> Placeholders(string text) =>
        Regex.Matches(text, @"\{\d\}").Select(match => match.Value).Order();
}
