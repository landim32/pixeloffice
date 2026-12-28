using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;
using PixelOffice.Core.Storage;
using PixelOffice.Localization;

namespace PixelOffice.Settings;

/// <summary>Tela de configurações: idioma, cenário, ferramentas monitoradas e agentes registrados.</summary>
internal sealed class SettingsForm : Form
{
    private const int PortraitSize = 48;

    private readonly AgentHistory _history = new(DataFolder.Default, TimeProvider.System);
    private readonly Preferences _preferences = new(DataFolder.Default);
    private readonly System.Windows.Forms.Timer _refresh = new() { Interval = 1000 };
    private readonly ImageList _portraits = new() { ColorDepth = ColorDepth.Depth32Bit };
    private readonly Label _languageLabel = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly ComboBox _language = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly Label _scenarioLabel = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly ComboBox _scenario = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly Label _toolsLabel = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly CheckBox[] _tools =
    [
        CreateTool("Claude Code", AgentTools.Claude),
        CreateTool("Qwen Code", AgentTools.Qwen),
        CreateTool("Copilot CLI", AgentTools.Copilot),
    ];

    private readonly CheckBox _quickEntry = new() { AutoSize = true, Margin = new Padding(3, 3, 12, 3) };

    private readonly Label _agentsLabel = new() { AutoSize = true, Margin = new Padding(3, 12, 3, 3) };
    private readonly Label _empty = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
    private readonly Label _version = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        AutoEllipsis = true,
        ForeColor = SystemColors.GrayText,
    };

    private readonly Button _character = CreateButton();
    private readonly Button _delete = CreateButton();
    private readonly Button _office = CreateButton();
    private readonly Button _close = CreateButton();
    private readonly ListView _agents = new()
    {
        Dock = DockStyle.Fill,
        View = View.Details,
        FullRowSelect = true,
        MultiSelect = false,
        HideSelection = false,
        ShowItemToolTips = true,
        HeaderStyle = ColumnHeaderStyle.Nonclickable,
    };

    private IReadOnlyList<AgentRecord> _records = [];

    public SettingsForm(bool offerOffice)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(740, 488);
        MinimumSize = new Size(740, 368);
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterParent;
        CancelButton = _close;
        _office.Visible = offerOffice;
        _agents.Columns.AddRange([new() { Width = 200 }, new() { Width = 120 }, new() { Width = 160 }, new() { Width = 140 }]);
        _agents.SmallImageList = _portraits;
        Controls.Add(CreateLayout());
        ResumeLayout(performLayout: true);

        _language.Items.AddRange([.. Texts.Languages.Select(language => new LanguageItem(language))]);
        _language.SelectedIndex = Texts.Languages.ToList().IndexOf(Texts.Language);
        _language.SelectionChangeCommitted += (_, _) => ChangeLanguage();
        _scenario.SelectionChangeCommitted += (_, _) => ChangeScenario();
        _preferences.TryReadChange(out var saved);
        foreach (var tool in _tools)
        {
            tool.Checked = !saved.DisabledTools.HasFlag((AgentTools)tool.Tag!);
            tool.Click += (_, _) => ChangeTool(tool);
        }

        _quickEntry.Checked = saved.QuickEntry;
        _quickEntry.Click += (_, _) => ChangeQuickEntry();
        _agents.SelectedIndexChanged += (_, _) => EnableButtons();
        _agents.ItemActivate += (_, _) => ChangeCharacter();
        _character.Click += (_, _) => ChangeCharacter();
        _agents.ClientSizeChanged += (_, _) =>
        {
            // Durante o redimensionamento, a lista manteria a barra de rolagem horizontal.
            if (IsHandleCreated)
            {
                BeginInvoke(FillWidth);
            }
        };
        _agents.KeyDown += (_, key) =>
        {
            if (key.KeyCode == Keys.Delete)
            {
                DeleteSelected();
            }
        };
        _delete.Click += (_, _) => DeleteSelected();
        _office.Click += (_, _) => OpenOffice();
        _close.Click += (_, _) => Close();
        _refresh.Tick += (_, _) => ShowAgents(force: false);

        ShowTexts();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        var size = PortraitSize * DeviceDpi / 96;
        _portraits.ImageSize = new Size(size, size);
        for (var character = 0; character < Agent.CharacterCount; character++)
        {
            _portraits.Images.Add(Portrait.Create(character, size));
        }

        ShowAgents(force: true);
        _refresh.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _refresh.Dispose();
            _portraits.Dispose();
        }

        base.Dispose(disposing);
    }

    private static Button CreateButton() => new()
    {
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        MinimumSize = new Size(88, 28),
        Padding = new Padding(6, 0, 6, 0),
    };

    private static CheckBox CreateTool(string name, AgentTools tool) => new()
    {
        Text = name,
        Tag = tool,
        AutoSize = true,
        Margin = new Padding(3, 3, 12, 3),
    };

    private static string NameOf(AgentRecord agent) =>
        agent.Name.Length > 0 ? agent.Name : agent.IsSubagent ? Texts.GenericAgent : Texts.NoProject;

    private TableLayoutPanel CreateLayout()
    {
        var choices = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Margin = Padding.Empty };
        choices.Controls.Add(_languageLabel, 0, 0);
        choices.Controls.Add(_language, 1, 0);
        choices.Controls.Add(_scenarioLabel, 0, 1);
        choices.Controls.Add(_scenario, 1, 1);

        var tools = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        tools.Controls.AddRange(_tools);
        choices.Controls.Add(_toolsLabel, 0, 2);
        choices.Controls.Add(tools, 1, 2);
        choices.Controls.Add(_quickEntry, 1, 3);

        var agents = new Panel { Dock = DockStyle.Fill };
        agents.Controls.AddRange([_agents, _empty]);

        var buttons = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 5, Margin = Padding.Empty };
        buttons.ColumnStyles.Add(new ColumnStyle());
        buttons.ColumnStyles.Add(new ColumnStyle());
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        buttons.Controls.Add(_character, 0, 0);
        buttons.Controls.Add(_delete, 1, 0);
        buttons.Controls.Add(_version, 2, 0);
        buttons.Controls.Add(_office, 3, 0);
        buttons.Controls.Add(_close, 4, 0);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(12) };
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle());
        layout.Controls.Add(choices, 0, 0);
        layout.Controls.Add(_agentsLabel, 0, 1);
        layout.Controls.Add(agents, 0, 2);
        layout.Controls.Add(buttons, 0, 3);
        return layout;
    }

    /// <summary>A coluna do nome ocupa o espaço que sobra, sem barra de rolagem horizontal.</summary>
    private void FillWidth()
    {
        var width = _agents.ClientSize.Width
            - _agents.Columns.Cast<ColumnHeader>().Skip(1).Sum(column => column.Width);
        if (width > 0 && width != _agents.Columns[0].Width)
        {
            _agents.Columns[0].Width = width;
        }
    }

    private void ShowTexts()
    {
        Text = Texts.SettingsTitle;
        _languageLabel.Text = Texts.LanguageLabel;
        _scenarioLabel.Text = Texts.ScenarioLabel;
        _toolsLabel.Text = Texts.ToolsLabel;
        _quickEntry.Text = Texts.QuickEntry;
        _agentsLabel.Text = Texts.Agents;
        _agents.AccessibleName = Texts.Agents.Replace("&", "");
        _agents.Columns[0].Text = Texts.ColumnAgent;
        _agents.Columns[1].Text = Texts.ColumnKind;
        _agents.Columns[2].Text = Texts.ColumnModel;
        _agents.Columns[3].Text = Texts.ColumnLastRun;
        _empty.Text = Texts.NoAgents;
        _version.Text = Texts.Version(Application.ProductVersion);
        _character.Text = Texts.ChangeCharacter;
        _delete.Text = Texts.Delete;
        _office.Text = Texts.OpenWindow;
        _close.Text = Texts.Close;
        ShowScenarios();
    }

    /// <summary>Lista a troca automática e os cenários no idioma em vigor, com a escolha atual selecionada.</summary>
    private void ShowScenarios()
    {
        ScenarioItem[] items =
        [
            new(Scenario.Automatic, Texts.ScenarioAutomatic),
            .. Scenario.All.Select(scenario => new ScenarioItem(scenario.Id, scenario.Name)),
        ];
        _scenario.Items.Clear();
        _scenario.Items.AddRange(items);
        var choice = Scenario.Choice;
        _scenario.SelectedItem = items.First(item => item.Choice == choice);
    }

    private void ShowAgents(bool force)
    {
        var records = _history.List();
        if (!force && records.SequenceEqual(_records))
        {
            return;
        }

        var selected = Selected;
        _records = records;
        _agents.BeginUpdate();
        _agents.Items.Clear();
        foreach (var record in records)
        {
            var name = NameOf(record);
            _agents.Items.Add(new ListViewItem(
                [
                    name,
                    record.IsSubagent ? Texts.KindSubagent : Texts.KindSession,
                    record.Model ?? "—",
                    record.LastRun.ToLocalTime().ToString("g", Texts.Language),
                ],
                record.Character)
            {
                Tag = record,
                ToolTipText = name,
                Selected = selected is not null
                    && (record.Name, record.IsSubagent) == (selected.Name, selected.IsSubagent),
            });
        }

        _agents.EndUpdate();
        _agents.Visible = records.Count > 0;
        EnableButtons();
    }

    private void EnableButtons() => _character.Enabled = _delete.Enabled = Selected is not null;

    private AgentRecord? Selected =>
        _agents.SelectedItems.Count > 0 ? (AgentRecord)_agents.SelectedItems[0].Tag! : null;

    private void ChangeLanguage()
    {
        var language = ((LanguageItem)_language.SelectedItem!).Culture;
        var saved = _preferences.TrySaveLanguage(language.Name);
        Texts.Use(language.Name);
        ShowTexts();
        ShowAgents(force: true);
        if (!saved)
        {
            ShowSaveError();
        }
    }

    private void ChangeScenario()
    {
        var choice = ((ScenarioItem)_scenario.SelectedItem!).Choice;
        if (_preferences.TrySaveScenario(choice))
        {
            Scenario.Use(choice);
            return;
        }

        ShowScenarios();
        ShowSaveError();
    }

    private void ChangeTool(CheckBox tool)
    {
        if (!_preferences.TrySaveTool((AgentTools)tool.Tag!, tool.Checked))
        {
            tool.Checked = !tool.Checked;
            ShowSaveError();
        }
    }

    private void ChangeQuickEntry()
    {
        if (!_preferences.TrySaveQuickEntry(_quickEntry.Checked))
        {
            _quickEntry.Checked = !_quickEntry.Checked;
            ShowSaveError();
        }
    }

    private void ChangeCharacter()
    {
        if (Selected is not { } agent)
        {
            return;
        }

        using var form = new CharacterForm(NameOf(agent), agent.Character, DeviceDpi) { TopMost = TopMost };
        if (form.ShowDialog(this) != DialogResult.OK || form.Character == agent.Character)
        {
            return;
        }

        if (!_history.TrySetCharacter(agent, form.Character))
        {
            ShowSaveError();
        }

        ShowAgents(force: false);
    }

    private void DeleteSelected()
    {
        if (Selected is not { } agent)
        {
            return;
        }

        var delete = new TaskDialogButton(Texts.ConfirmDelete);
        var cancel = new TaskDialogButton(Texts.Cancel);
        var answer = TaskDialog.ShowDialog(this, new TaskDialogPage
        {
            Caption = Text,
            Heading = Texts.DeleteQuestion(NameOf(agent)),
            Text = Texts.DeleteExplanation,
            Buttons = { delete, cancel },
            DefaultButton = cancel,
            AllowCancel = true,
        });
        if (answer != delete)
        {
            return;
        }

        if (!_history.TryDelete(agent))
        {
            ShowSaveError();
        }

        ShowAgents(force: false);
    }

    private void ShowSaveError() => TaskDialog.ShowDialog(this, new TaskDialogPage
    {
        Caption = Text,
        Icon = TaskDialogIcon.Error,
        Text = Texts.SaveFailed(DataFolder.Default),
        Buttons = { new TaskDialogButton(Texts.Close) },
        AllowCancel = true,
    });

    private void OpenOffice()
    {
        // Processo próprio, para liberar a tela de proteção de tela do Windows.
        Process.Start(new ProcessStartInfo(Environment.ProcessPath!, ["/w"]))?.Dispose();
        Close();
    }

    private sealed record ScenarioItem(string Choice, string Name)
    {
        public override string ToString() => Name;
    }

    /// <summary>Idioma com o nome escrito nele mesmo.</summary>
    private sealed record LanguageItem(CultureInfo Culture)
    {
        public override string ToString() =>
            Culture.TextInfo.ToUpper(Culture.NativeName[0]) + Culture.NativeName[1..];
    }
}
