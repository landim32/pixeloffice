using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>Imagem em memória, desenhada por pixels, retângulos e mapas de caracteres.</summary>
internal sealed class Canvas(int width, int height)
{
    public int Width { get; } = width;

    public int Height { get; } = height;

    public Color[] Pixels { get; } = new Color[width * height];

    public static Color Hex(int rgb) => new((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);

    public static Color Scale(Color color, double factor) => new(
        (int)Math.Min(255, color.R * factor),
        (int)Math.Min(255, color.G * factor),
        (int)Math.Min(255, color.B * factor));

    public void CopyFrom(Canvas source) => source.Pixels.CopyTo(Pixels, 0);

    public void Clear() => Array.Clear(Pixels);

    /// <summary>Copia os pixels pintados da outra imagem, sem passar da linha <paramref name="bottom"/>.</summary>
    public void Draw(Canvas source, int x, int y, int bottom, bool flip)
    {
        for (var row = 0; row < source.Height && y + row < bottom; row++)
        {
            for (var column = 0; column < source.Width; column++)
            {
                var color = source.Pixels[(row * source.Width) + (flip ? source.Width - 1 - column : column)];
                if (color.A > 0)
                {
                    Set(x + column, y + row, color);
                }
            }
        }
    }

    public void Set(int x, int y, Color color)
    {
        if (x >= 0 && y >= 0 && x < Width && y < Height)
        {
            Pixels[(y * Width) + x] = color;
        }
    }

    public void Rect(int x, int y, int w, int h, Color color)
    {
        for (var row = y; row < y + h; row++)
        {
            for (var column = x; column < x + w; column++)
            {
                Set(column, row, color);
            }
        }
    }

    /// <summary>Clareia o que já está pintado, misturando a cor da luz.</summary>
    public void Light(int x, int y, int w, Color light, double strength)
    {
        for (var column = Math.Max(0, x); column < Math.Min(Width, x + w) && y >= 0 && y < Height; column++)
        {
            ref var pixel = ref Pixels[(y * Width) + column];
            pixel = Color.Lerp(pixel, light, (float)strength);
        }
    }

    /// <summary>Desenha um pixel por caractere; os que não estão na paleta ficam transparentes.</summary>
    public void Map(int x, int y, IReadOnlyDictionary<char, Color> palette, params ReadOnlySpan<string> rows)
    {
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                if (palette.TryGetValue(rows[row][column], out var color))
                {
                    Set(x + column, y + row, color);
                }
            }
        }
    }

    /// <summary>Desenha em uma só cor os pixels marcados com <c>#</c>.</summary>
    public void Map(int x, int y, Color color, params ReadOnlySpan<string> rows) =>
        Map(x, y, new Dictionary<char, Color> { ['#'] = color }, rows);
}
