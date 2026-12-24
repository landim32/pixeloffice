using System.Drawing;
using System.Drawing.Drawing2D;
using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Core.Office;

namespace PixelOffice.Settings;

/// <summary>Imagem de um personagem para a lista de agentes.</summary>
internal static class Portrait
{
    private const int Pixels = 24;

    /// <param name="size">Lado da imagem, em pixels da tela.</param>
    public static Bitmap Create(int character, int size)
    {
        var canvas = new Canvas(Pixels, Pixels);
        canvas.Rect(0, 0, Pixels, Pixels, Canvas.Hex(0x2b2338));
        Character.All[character][0].Draw(canvas, 5, Pixels, AgentState.WaitingAnswer, 1);

        using var picture = new Bitmap(Pixels, Pixels);
        for (var i = 0; i < canvas.Pixels.Length; i++)
        {
            var color = canvas.Pixels[i];
            picture.SetPixel(i % Pixels, i / Pixels, Color.FromArgb(color.R, color.G, color.B));
        }

        var portrait = new Bitmap(size, size);
        using var graphics = Graphics.FromImage(portrait);
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;
        graphics.DrawImage(picture, 0, 0, size, size);
        return portrait;
    }
}
