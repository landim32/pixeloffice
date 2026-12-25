using System.Globalization;
using System.Windows.Forms;
using PixelOffice.Localization;

namespace PixelOffice;

/// <summary>Menu do modo janela, à vista só com o mouse no topo da janela ou depois da tecla ALT.</summary>
internal sealed class MainMenu
{
    private readonly Form _form;
    private readonly Strip _strip = new() { Visible = false };
    private readonly AltKey _altKey;
    private readonly ToolStripMenuItem _settings;
    private readonly ToolStripMenuItem _test;
    private readonly ToolStripMenuItem _startTest;
    private readonly ToolStripMenuItem _stopTest;
    private readonly ToolStripMenuItem _addAgent;
    private readonly ToolStripMenuItem _removeAgent;
    private readonly ToolStripMenuItem _exit;
    private CultureInfo? _language;
    private bool _inUse;

    public MainMenu(Form form, Action openSettings, OfficeSource source, Action exit)
    {
        _form = form;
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

        _strip.MenuActivate += (_, _) => _inUse = true;
        _strip.MenuDeactivate += (_, _) => _inUse = false;
        form.MouseMove += (_, e) => _strip.Visible |= e.Y < _strip.Height;
        _altKey = new AltKey(form, _strip);
    }

    /// <summary>Altura ocupada na janela: zero com o menu escondido.</summary>
    public int Height => _strip.Visible ? _strip.Height : 0;

    public void Update()
    {
        UpdateLanguage();
        if (_strip.Visible && !_inUse && !_strip.Bounds.Contains(_form.PointToClient(Cursor.Position)))
        {
            _strip.Visible = false;
        }
    }

    private void UpdateLanguage()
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

    private sealed class Strip : MenuStrip
    {
        public void Open(ref Message message)
        {
            Visible = true;
            WndProc(ref message);
        }
    }

    /// <summary>Entrega ao menu a tecla ALT, que a janela do MonoGame descarta.</summary>
    private sealed class AltKey : NativeWindow
    {
        private const int WmSysCommand = 0x0112;
        private const int ScKeyMenu = 0xF100;
        private const int Space = ' ';

        private readonly Strip _strip;

        public AltKey(Form form, Strip strip)
        {
            _strip = strip;
            AssignHandle(form.Handle);
        }

        protected override void WndProc(ref Message message)
        {
            // ALT+Espaço é o menu do sistema, não o do programa.
            if (message.Msg == WmSysCommand && (message.WParam & 0xFFF0) == ScKeyMenu && message.LParam != Space)
            {
                _strip.Open(ref message);
                return;
            }

            base.WndProc(ref message);
        }
    }
}
