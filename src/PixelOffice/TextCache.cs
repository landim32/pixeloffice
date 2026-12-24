using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Graphics;

namespace PixelOffice;

/// <summary>Gera texturas brancas de texto no tamanho real da tela; a cor é aplicada ao desenhar.</summary>
internal sealed class TextCache(GraphicsDevice device) : IDisposable
{
    private readonly Dictionary<(string Text, int MaxWidth, int Size), Texture2D> _textures = [];

    public Texture2D Get(string text, int maxWidth, int size)
    {
        var key = (text, maxWidth, size);
        if (_textures.TryGetValue(key, out var cached))
        {
            return cached;
        }

        return _textures[key] = Render(text, maxWidth, size);
    }

    /// <summary>Descarta as texturas se houver demais. Chamado entre quadros, quando nenhuma está em uso.</summary>
    public void Trim(int maxEntries)
    {
        if (_textures.Count > maxEntries)
        {
            Clear();
        }
    }

    public void Dispose() => Clear();

    private void Clear()
    {
        foreach (var texture in _textures.Values)
        {
            texture.Dispose();
        }

        _textures.Clear();
    }

    private Texture2D Render(string text, int maxWidth, int size)
    {
        using var font = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel);
        using var format = new StringFormat(StringFormat.GenericTypographic)
        {
            Trimming = StringTrimming.EllipsisCharacter,
        };
        format.FormatFlags |= StringFormatFlags.NoWrap;

        var height = (int)Math.Ceiling(size * 1.4f);
        int width;
        using (var probe = new Bitmap(1, 1))
        using (var measure = Graphics.FromImage(probe))
        {
            var measured = measure.MeasureString(text, font, new SizeF(maxWidth, height), format).Width;
            width = Math.Clamp((int)Math.Ceiling(measured) + 1, 1, maxWidth);
        }

        using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            graphics.DrawString(text, font, Brushes.White, new RectangleF(0, 0, width, height), format);
        }

        var data = bitmap.LockBits(
            new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var pixels = new int[width * height];
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        bitmap.UnlockBits(data);

        // Branco com a transparência do texto; o tom vem do SpriteBatch.
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] |= 0x00FFFFFF;
        }

        var texture = new Texture2D(device, width, height);
        texture.SetData(pixels);
        return texture;
    }
}
