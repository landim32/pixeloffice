using System.Globalization;
using System.Windows.Forms;
using PixelOffice.Localization;

namespace PixelOffice;

/// <summary>Menu do modo janela.</summary>
internal sealed class MainMenu
{
    private readonly MenuStrip _strip = new();
    private readonly ToolStripMenuItem _settings;
    private readonly ToolStripMenuItem _test;
    private readonly ToolStripMenuItem _startTest;
    private readonly ToolStripMenuItem _stopTest;
    private readonly ToolStripMenuItem _addAgent;
    private readonly ToolStripMenuItem _removeAgent;
    private readonly ToolStripMenuItem _exit;
    private CultureInfo? _language;

    public MainMenu(Form form, Action openSettings, OfficeSource source, Action exit)
    {
        _settings = new ToolStripMenuItem("", null, (_, _) => openSettings()) { ShortcutKeys = Keys.F2 };
        _startTest = new ToolStripMenuItem("", null, (_, _) => source.StartTest());
        _stopTest = new ToolStripMenuItem("", null, (_, _) => source.StopTest());
        _addAgent = new ToolStripMenuItem("", null, (_, _) => source.Simulation?.Add());
        _removeAgent = new ToolStripMenuItem("", null, (_, _) => source.Simulation?.Remove());
        _test = new ToolStripMenuItem(
            "", null, _startTest, _stopTest, new ToolStripSeparator(), _addAgent, _removeAgent);
        _test.DropDownOpening += (_, _) =>
        {
            _startTest.Enabled = source.Simulation is null;
            _stopTest.Enabled = source.Simulation is not null;
            _addAgent.Enabled = source.Simulation is { CanAdd: true };
            _removeAgent.Enabled = source.Simulation is { CanRemove: true };
        };
        _exit = new ToolStripMenuItem("", null, (_, _) => exit());
        _strip.Items.AddRange([_settings, _test, _exit]);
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
        _test.Text = Texts.TestMode;
        _startTest.Text = Texts.StartTest;
        _stopTest.Text = Texts.StopTest;
        _addAgent.Text = Texts.AddAgent;
        _removeAgent.Text = Texts.RemoveAgent;
        _exit.Text = Texts.Exit;
    }
}
