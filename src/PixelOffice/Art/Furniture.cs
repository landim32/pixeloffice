using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>O que cerca cada personagem, e o gabinete. A altura de referência é o tampo da mesa.</summary>
internal static class Furniture
{
    public static void DrawEmptyChair(Canvas canvas, int x, int desk)
    {
        var color = Canvas.Hex(0x463a5e);
        canvas.Rect(x + 1, desk - 10, 9, 1, color);
        canvas.Rect(x, desk - 9, 11, 9, color);
        canvas.Rect(x, desk - 9, 1, 9, Canvas.Scale(color, 0.75));
        canvas.Rect(x + 2, desk - 4, 7, 1, Canvas.Scale(color, 0.75));
    }

    /// <summary>A parte do encosto que aparece atrás de quem está sentado.</summary>
    public static void DrawChair(Canvas canvas, int x, int desk)
    {
        var color = Canvas.Hex(0x463a5e);
        canvas.Rect(x, desk - 10, 5, 10, color);
        canvas.Rect(x, desk - 10, 1, 10, Canvas.Scale(color, 0.75));
    }

    public static void DrawDesk(Canvas canvas, int x, int desk)
    {
        var wood = Canvas.Hex(0x8a4a3a);
        canvas.Rect(x, desk, 46, 2, wood);
        canvas.Rect(x, desk, 46, 1, Canvas.Scale(wood, 1.2));
        canvas.Rect(x + 1, desk + 2, 44, 7, Canvas.Hex(0x2c2442));
        canvas.Rect(x + 1, desk + 2, 44, 1, Canvas.Hex(0x1c162c));
    }

    /// <summary>Monitor visto por trás, com o símbolo na cor do estado.</summary>
    public static void DrawMonitor(Canvas canvas, int x, int desk, Color symbol)
    {
        var body = Canvas.Hex(0x66646c);
        canvas.Rect(x, desk - 13, 15, 10, body);
        canvas.Rect(x, desk - 13, 15, 1, Canvas.Scale(body, 1.2));
        canvas.Rect(x + 14, desk - 12, 1, 9, Canvas.Scale(body, 0.8));
        canvas.Rect(x, desk - 4, 15, 1, Canvas.Scale(body, 0.8));
        canvas.Map(x + 6, desk - 9, symbol, ".#..", "#.##");
        canvas.Rect(x + 5, desk - 3, 5, 2, Canvas.Hex(0x4c4a52));
        canvas.Rect(x + 3, desk - 1, 9, 1, Canvas.Scale(body, 0.95));
    }

    public static void DrawBalloon(Canvas canvas, int x, int bottom)
    {
        var red = Canvas.Hex(0xd62c30);
        canvas.Rect(x + 1, bottom - 7, 5, 7, Color.White);
        canvas.Set(x, bottom, Color.White);
        canvas.Rect(x + 3, bottom - 6, 1, 3, red);
        canvas.Set(x + 3, bottom - 2, red);
    }

    public static void DrawSnore(Canvas canvas, int x, int y)
    {
        var color = Canvas.Hex(0x7c88b4);
        canvas.Map(x, y + 5, color, "####", "..#.", ".#..", "####");
        canvas.Map(x + 5, y, color, "####", "..#.", ".#..", "####");
    }

    /// <summary>Respingos ao redor da cabeça de quem está em apuros.</summary>
    public static void DrawPanic(Canvas canvas, int x, int desk) =>
        canvas.Map(
            x - 4,
            desk - 18,
            Canvas.Hex(0xd2f4ff),
            ".#.................#..",
            "..#...............#...",
            "",
            "",
            "#....................#");

    /// <summary>O gabinete do canto, na altura das mesas.</summary>
    public static void DrawCabinet(Canvas canvas, int x, int top)
    {
        canvas.Rect(x, top, 12, 1, Canvas.Hex(0x8c82a8));
        canvas.Rect(x, top + 1, 12, 9, Canvas.Hex(0x70668c));
        canvas.Rect(x + 2, top + 3, 5, 1, Canvas.Hex(0x5af078));
        canvas.Set(x + 9, top + 3, Canvas.Hex(0xffbe46));
    }
}
