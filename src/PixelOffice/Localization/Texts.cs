using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace PixelOffice.Localization;

/// <summary>
/// Textos da interface no idioma escolhido, vindos dos arquivos <c>Strings*.resx</c>. Para incluir um
/// idioma, basta criar o seu <c>Strings.&lt;código&gt;.resx</c>.
/// </summary>
internal static class Texts
{
    private static readonly CultureInfo Neutral = CultureInfo.GetCultureInfo("en");

    private static readonly ResourceManager Resources =
        new("PixelOffice.Localization.Strings", typeof(Texts).Assembly);

    private static readonly Lazy<IReadOnlyList<CultureInfo>> AllLanguages = new(FindLanguages);

    private static volatile CultureInfo _language = Neutral;

    /// <summary>Idiomas que têm traduções no programa.</summary>
    public static IReadOnlyList<CultureInfo> Languages => AllLanguages.Value;

    public static CultureInfo Language => _language;

    public static string Settings => Get();

    public static string Exit => Get();

    public static string TestMode => Get();

    public static string StartTest => Get();

    public static string StopTest => Get();

    public static string AddAgent => Get();

    public static string RemoveAgent => Get();

    public static string TestModeTitle(string title) => Format(title);

    public static string SettingsTitle => Get();

    public static string LanguageLabel => Get();

    public static string ScenarioLabel => Get();

    public static string ToolsLabel => Get();

    public static string QuickEntry => Get();

    public static string ScenarioCommon => Get();

    public static string ScenarioChristmas => Get();

    public static string ScenarioNewYear => Get();

    public static string ScenarioCarnival => Get();

    public static string ScenarioAutomatic => Get();

    public static string Agents => Get();

    public static string ColumnAgent => Get();

    public static string ColumnKind => Get();

    public static string ColumnModel => Get();

    public static string Version(string number) => Format(number);

    public static string ColumnLastRun => Get();

    public static string KindSession => Get();

    public static string KindSubagent => Get();

    public static string NoAgents => Get();

    public static string Delete => Get();

    public static string Close => Get();

    public static string OpenWindow => Get();

    public static string DeleteExplanation => Get();

    public static string ConfirmDelete => Get();

    public static string Cancel => Get();

    public static string NoProject => Get();

    public static string GenericAgent => Get();

    public static string Searching => Get();

    public static string NoData => Get();

    public static string NoTools => Get();

    public static string StateEditing => Get();

    public static string StateReading => Get();

    public static string StatePlanning => Get();

    public static string StateRunning => Get();

    public static string StateWorking => Get();

    public static string StateError => Get();

    public static string StateWaitingPermission => Get();

    public static string StateWaitingAnswer => Get();

    public static string StateIdle => Get();

    public static string StateSleeping => Get();

    public static string DeleteQuestion(string agent) => Format(agent);

    public static string SaveFailed(string folder) => Format(folder);

    public static string UnexpectedError(string type) => Format(type);

    public static string UnnamedSubagent => Get();

    public static string ChangeCharacter => Get();

    public static string ConfirmCharacter => Get();

    public static string CharacterBearded => Get();

    public static string CharacterSkeleton => Get();

    public static string CharacterTinFoilHat => Get();

    public static string CharacterWildHair => Get();

    public static string CharacterRedhead => Get();

    public static string CharacterNecktie => Get();

    public static string CharacterPinkGamer => Get();

    public static string CharacterHawaiianShirt => Get();

    public static string CharacterHoodie => Get();

    public static string CharacterSanta => Get();

    public static string CharacterMetalhead => Get();

    public static string CharacterCommando => Get();

    public static string CharacterVeteranPlayer => Get();

    public static string CharacterOf(string agent) => Format(agent);

    /// <summary>
    /// Passa a usar o idioma indicado. Se ele for nulo ou não tiver traduções, usa o do Windows e, na
    /// falta deste, o inglês.
    /// </summary>
    public static void Use(string? language) => _language = Choose(language, CultureInfo.CurrentUICulture);

    internal static CultureInfo Choose(string? language, CultureInfo windows) =>
        Languages.FirstOrDefault(known => known.Name.Equals(language, StringComparison.OrdinalIgnoreCase))
        ?? Languages.FirstOrDefault(known => known.TwoLetterISOLanguageName == windows.TwoLetterISOLanguageName)
        ?? Neutral;

    private static string Get([CallerMemberName] string name = "") => Resources.GetString(name, _language)!;

    private static string Format(object value, [CallerMemberName] string name = "") =>
        string.Format(_language, Get(name), value);

    private static CultureInfo[] FindLanguages() =>
    [
        Neutral,
        .. CultureInfo.GetCultures(CultureTypes.AllCultures)
            .Where(culture => !culture.Equals(CultureInfo.InvariantCulture) && !culture.Equals(Neutral))
            .Where(culture => Resources.GetResourceSet(culture, createIfNotExists: true, tryParents: false) is not null),
    ];
}
