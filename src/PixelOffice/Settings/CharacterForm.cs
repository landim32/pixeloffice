using System.Drawing;
using System.Windows.Forms;
using PixelOffice.Localization;

namespace PixelOffice.Settings;

/// <summary>Escolha do personagem de um agente.</summary>
internal sealed class CharacterForm : Form
{
    private const int Columns = 6;
    private const int PortraitSize = 72;

    private readonly RadioButton[] _options;

    /// <param name="dpi">Resolução da tela em que a janela abrirá.</param>
    public CharacterForm(string agent, int current, int dpi)
    {
        // Mesma ordem de Character.All.
        string[] names =
        [
            Texts.CharacterBearded, Texts.CharacterSkeleton, Texts.CharacterTinFoilHat,
            Texts.CharacterWildHair, Texts.CharacterRedhead, Texts.CharacterNecktie,
            Texts.CharacterPinkGamer, Texts.CharacterHawaiianShirt, Texts.CharacterHoodie,
            Texts.CharacterSanta, Texts.CharacterMetalhead, Texts.CharacterCommando,
            Texts.CharacterVeteranPlayer,
        ];
        var size = PortraitSize * dpi / 96;
        _options = [.. names.Select((name, character) => new RadioButton
        {
            Appearance = Appearance.Button,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Checked = character == current,
            Image = Portrait.Create(character, size),
            Text = name,
            TextAlign = ContentAlignment.BottomCenter,
            TextImageRelation = TextImageRelation.ImageAboveText,
            Padding = new Padding(6),
        })];

        var characters = new TableLayoutPanel { AutoSize = true, ColumnCount = Columns, Margin = Padding.Empty };
        for (var column = 0; column < Columns; column++)
        {
            characters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / Columns));
        }

        characters.Controls.AddRange(_options);

        var choose = CreateButton(Texts.ConfirmCharacter, DialogResult.OK);
        var cancel = CreateButton(Texts.Cancel, DialogResult.Cancel);
        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 9, 0, 0),
            WrapContents = false,
        };
        buttons.Controls.AddRange([choose, cancel]);

        var layout = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, Padding = new Padding(12) };
        layout.Controls.Add(characters);
        layout.Controls.Add(buttons);

        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = Texts.CharacterOf(agent);
        AcceptButton = choose;
        CancelButton = cancel;
        Controls.Add(layout);
        ActiveControl = _options[current];
    }

    public int Character => Array.FindIndex(_options, option => option.Checked);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var option in _options)
            {
                option.Image?.Dispose();
            }
        }

        base.Dispose(disposing);
    }

    private static Button CreateButton(string text, DialogResult result) => new()
    {
        Text = text,
        DialogResult = result,
        AutoSize = true,
        MinimumSize = new Size(88, 28),
    };
}
