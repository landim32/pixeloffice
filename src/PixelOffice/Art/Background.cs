using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>Parede do escritório com seus objetos, e os dois que se mexem.</summary>
internal static class Background
{
    private const int FloorTop = 33;
    private const int ExtraWall = 48;

    private static readonly Color Metal = Canvas.Hex(0x4a4260);
    private static readonly Color LightMetal = Canvas.Hex(0x5a5272);
    private static readonly Color Wood = Canvas.Hex(0x8a5a44);
    private static readonly Color Ink = Canvas.Hex(0x4a4478);
    private static readonly Color FadedInk = Canvas.Hex(0x7a74a4);

    private static readonly Color[] Leds =
        [Canvas.Hex(0x5ad878), Canvas.Hex(0xf0b048), Canvas.Hex(0x60b0f0), Canvas.Hex(0xe06058)];

    /// <summary>Desenha o que não muda.</summary>
    public static void DrawFixed(Canvas canvas)
    {
        DrawWall(canvas);
        DrawWindow(canvas, 0);
        DrawDartboard(canvas, 29);
        DrawNotes(canvas, 38);
        DrawBooks(canvas, 43);
        DrawHats(canvas, 72);
        DrawPlant(canvas, 90);
        canvas.Map(100, 6, Canvas.Hex(0x4c9a5c), ".#...#.", ".#####.", "##.#.##", "#######", ".#...#.");

        // Em um escritório maior, a parede que surge antes do quadro recebe mais objetos.
        var board = canvas.Width - 40;
        var hasWindow = true;
        for (var x = 112; x + ExtraWall <= board; x += ExtraWall)
        {
            if (hasWindow)
            {
                DrawWindow(canvas, x + 2);
                DrawBooks(canvas, x + 31);
            }
            else
            {
                DrawDartboard(canvas, x + 2);
                DrawHats(canvas, x + 14);
                DrawPlant(canvas, x + 35);
            }

            hasWindow = !hasWindow;
        }

        DrawWhiteboard(canvas, board);
        DrawLamp(canvas, 6);
        for (var x = 52; x + 16 <= canvas.Width; x += 40)
        {
            DrawLamp(canvas, x);
        }
    }

    /// <summary>Desenha a luminária de lava e os servidores, cujas luzes piscam com comandos em execução.</summary>
    public static void DrawMoving(Canvas canvas, int frame, bool commandsRunning)
    {
        canvas.Rect(52, 11, 1, 1, LightMetal);
        canvas.Rect(51, 12, 3, 3, Canvas.Hex(0xb03440));
        canvas.Rect(52, 13 - (frame / 9 % 2), 1, 2, Canvas.Hex(0xffb050));
        canvas.Rect(51, 15, 3, 2, LightMetal);

        var step = commandsRunning ? frame / 2 : 0;
        var left = canvas.Width - 9;
        canvas.Rect(left, 9, 9, 44, Metal);
        for (var server = 0; server < 10; server++)
        {
            canvas.Rect(left + 1, 11 + (server * 4), 8, 3, Canvas.Hex(0x1e1828));
            for (var led = 0; led < 3; led++)
            {
                if (((server * 5) + (led * 3) + step) % 4 != 0)
                {
                    canvas.Set(left + 2 + (led * 2), 12 + (server * 4), Leds[((server * 3) + led) % Leds.Length]);
                }
            }
        }
    }

    private static void DrawLamp(Canvas canvas, int x)
    {
        canvas.Rect(x + 3, 0, 1, 1, Metal);
        canvas.Rect(x + 12, 0, 1, 1, Metal);
        canvas.Rect(x, 1, 16, 1, LightMetal);
        canvas.Rect(x + 1, 2, 14, 1, Canvas.Hex(0x7cc8f0));
    }

    private static void DrawWall(Canvas canvas)
    {
        canvas.Rect(0, 0, canvas.Width, FloorTop, Canvas.Hex(0x2b2338));
        canvas.Rect(0, FloorTop, canvas.Width, canvas.Height - FloorTop, Canvas.Hex(0x241d30));
        (int X, int Y)[] bricks =
        [
            (44, 20), (98, 27), (24, 3), (66, 6), (116, 3), (146, 29),
            (46, 44), (98, 41), (3, 46), (149, 62), (52, 70), (103, 66), (3, 62), (98, 82),
        ];
        foreach (var (x, y) in bricks)
        {
            // As marcas se repetem na largura e, no piso, também na altura.
            var isWall = y < FloorTop;
            var color = Canvas.Hex(isWall ? 0x342b44 : 0x2c243a);
            for (var top = y; top < (isWall ? FloorTop : canvas.Height); top += 57)
            {
                for (var left = x; left < canvas.Width; left += 160)
                {
                    canvas.Rect(left, top, 5, 1, color);
                    canvas.Rect(left + 3, top + 2, 4, 1, color);
                }
            }
        }
    }

    private static void DrawWindow(Canvas canvas, int left)
    {
        canvas.Rect(left - 1, 6, 22, 24, Metal);
        canvas.Rect(left, 7, 20, 5, Canvas.Hex(0x5a3a6c));
        canvas.Rect(left, 12, 20, 5, Canvas.Hex(0x8a4a6c));
        canvas.Rect(left, 17, 20, 5, Canvas.Hex(0xc0645c));
        canvas.Rect(left, 22, 20, 5, Canvas.Hex(0xe08a58));
        foreach (var (x, y) in new[] { (0, 21), (4, 24), (8, 19), (12, 23), (16, 20) })
        {
            canvas.Rect(left + x, y, 4, 29 - y, Canvas.Hex(0x3a2a4c));
        }

        foreach (var (x, y) in new[] { (1, 23), (9, 21), (10, 24), (17, 22), (5, 26), (18, 25) })
        {
            canvas.Set(left + x, y, Canvas.Hex(0xf0b060));
        }

        canvas.Rect(left + 10, 7, 1, 22, Metal);
        canvas.Rect(left - 2, 29, 24, 1, LightMetal);
    }

    private static void DrawDartboard(Canvas canvas, int x)
    {
        canvas.Map(
            x,
            4,
            new Dictionary<char, Color> { ['k'] = Canvas.Hex(0x1a1422), ['r'] = Canvas.Hex(0xb03c3c), ['w'] = Canvas.Hex(0xd8c4a0) },
            "..kkk..",
            ".krwrk.",
            "krwkwrk",
            "kwkrkwk",
            "krwkwrk",
            ".krwrk.",
            "..kkk..");
    }

    private static void DrawNotes(Canvas canvas, int x)
    {
        canvas.Rect(x, 6, 2, 2, Canvas.Hex(0xc8a850));
        canvas.Rect(x + 3, 9, 2, 2, Canvas.Hex(0xc8a850));
        canvas.Rect(x + 8, 6, 2, 2, Canvas.Hex(0xc8a850));
    }

    private static void DrawPlant(Canvas canvas, int x)
    {
        canvas.Rect(x + 4, 3, 1, 3, Metal);
        canvas.Map(
            x,
            5,
            new Dictionary<char, Color>
            {
                ['g'] = Canvas.Hex(0x5c7a30), ['G'] = Canvas.Hex(0x82a03c), ['p'] = Canvas.Hex(0xb06446), ['P'] = Canvas.Hex(0x884a34),
            },
            "...G.G...",
            ".G.gGg.G.",
            "gGgGgGgGg",
            "G.gGgGg.G",
            "g.ppppp.g",
            "gGppppp.G",
            ".gpPPPp..",
            "G..PPP..g",
            "gG.......",
            ".g.......",
            "gG.......",
            ".G.......");
    }

    private static void DrawBooks(Canvas canvas, int x)
    {
        canvas.Rect(x, 17, 12, 1, Wood);
        foreach (var (height, color) in new[] { (5, 0x8a4a44), (4, 0x4a6098), (5, 0xb09868), (5, 0x3e6a60), (3, 0x8a4a44), (4, 0x6a4a7c) })
        {
            canvas.Rect(++x, 17 - height, 1, height, Canvas.Hex(color));
        }
    }

    private static void DrawHats(Canvas canvas, int x)
    {
        canvas.Rect(x, 10, 16, 1, Wood);
        canvas.Rect(x + 3, 6, 3, 1, Canvas.Hex(0x8cd0e4));
        canvas.Rect(x + 1, 7, 7, 1, Canvas.Hex(0xa09cb8));
        canvas.Rect(x + 3, 8, 3, 2, Canvas.Hex(0x6c6488));

        canvas.Rect(x + 11, 6, 3, 1, Canvas.Hex(0xd04444));
        canvas.Rect(x + 10, 7, 5, 1, Canvas.Hex(0xd04444));
        canvas.Set(x + 12, 6, Canvas.Hex(0xf0e8e0));
        canvas.Rect(x + 11, 8, 3, 2, Canvas.Hex(0xe8dcc8));
    }

    private static void DrawWhiteboard(Canvas canvas, int x)
    {
        canvas.Rect(x, 5, 29, 22, LightMetal);
        canvas.Rect(x + 1, 6, 27, 20, Canvas.Hex(0xb4b0cc));
        canvas.Map(x + 18, 8, Ink, "...#...", ".#####.", "#.....#", "#.#.#.#", "#.....#", ".#####.");
        canvas.Map(x + 3, 8, FadedInk, "....#", "...##", "..#..", ".#...");
        canvas.Map(x + 19, 16, FadedInk, "..#..", "..#..", "#.#.#", ".###.", "..#..");
    }
}
