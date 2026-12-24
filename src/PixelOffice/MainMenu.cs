using System.Globalization;
using System.Windows.Forms;
using PixelOffice.Localization;

namespace PixelOffice;

/// <summary>Menu do modo janela.</summary>
internal sealed class MainMenu
{
    private readonly MenuStrip _strip = new();
    private readonly ToolStripMenuItem _settings;
    private readonly ToolStripMenuItem _exit;
    private CultureInfo? _language;

    public MainMenu(Form form, Action openSettings, Action exit)
    {
        _settings = new ToolStripMenuItem("", null, (_, _) => openSettings()) { ShortcutKeys = Keys.F2 };
        _exit = new ToolStripMenuItem("", null, (_, _) => exit());
        _strip.Items.AddRange([_settings, _exit]);
        UpdateLanguage();
        form.Controls.Add(_strip);
        form.MainMenuStrip = _strip;
    }

    public int Height => _strip.Height;

    public void UpdateLanguage()
    {
        if (_language == Texts.Language)
        {
            return;
        }

        _language = Texts.Language;
        _settings.Text = Texts.Settings;
        _exit.Text = Texts.Exit;
    }
}
