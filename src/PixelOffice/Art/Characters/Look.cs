using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>Cores de um visual do personagem. A forma e as poses são as mesmas em todos os visuais.</summary>
internal sealed class Look
{
    /// <param name="extras">Cores próprias do personagem, ou que substituem as calculadas aqui.</param>
    public Look(int skin, int hair, int shirt, params ReadOnlySpan<(char Key, int Color)> extras)
    {
        Skin = Canvas.Hex(skin);
        Shirt = Canvas.Hex(shirt);
        var hairColor = Canvas.Hex(hair);
        Palette = new Dictionary<char, Color>
        {
            ['S'] = Skin,
            ['L'] = new Color(
                (int)((Skin.R * 0.55) + (255 * 0.45)),
                (int)((Skin.G * 0.55) + (240 * 0.45)),
                (int)((Skin.B * 0.55) + (250 * 0.45))),
            ['D'] = Canvas.Scale(Skin, 0.72),
            ['H'] = hairColor,
            ['h'] = Canvas.Scale(hairColor, 0.7),
            ['i'] = Canvas.Scale(hairColor, 1.3),
            ['E'] = Canvas.Hex(0x1c1426),
            ['m'] = Canvas.Hex(0x8a3c40),
        };
        foreach (var (key, color) in extras)
        {
            Palette[key] = Canvas.Hex(color);
        }
    }

    public Color Skin { get; }

    public Color Shirt { get; }

    /// <summary>Cor de cada caractere do mapa da cabeça.</summary>
    public Dictionary<char, Color> Palette { get; }
}
