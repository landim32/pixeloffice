using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>Parede do escritório com seus objetos, e os dois que se mexem.</summary>
internal static class Background
{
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
        DrawWindow(canvas);
        DrawDecoration(canvas);
        DrawShelves(canvas);
        DrawWhiteboard(canvas);
        foreach (var x in new[] { 6, 52, 92, 132 })
        {
            canvas.Rect(x + 3, 0, 1, 1, Metal);
            canvas.Rect(x + 12, 0, 1, 1, Metal);
            canvas.Rect(x, 1, 16, 1, LightMetal);
            canvas.Rect(x + 1, 2, 14, 1, Canvas.Hex(0x7cc8f0));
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
        canvas.Rect(151, 9, 9, 44, Metal);
        for (var server = 0; server < 10; server++)
        {
            canvas.Rect(152, 11 + (server * 4), 8, 3, Canvas.Hex(0x1e1828));
            for (var led = 0; led < 3; led++)
            {
                if (((server * 5) + (led * 3) + step) % 4 != 0)
                {
                    canvas.Set(153 + (led * 2), 12 + (server * 4), Leds[((server * 3) + led) % Leds.Length]);
                }
            }
        }
    }

    private static void DrawWall(Canvas canvas)
    {
        canvas.Rect(0, 0, 160, 33, Canvas.Hex(0x2b2338));
        canvas.Rect(0, 33, 160, 57, Canvas.Hex(0x241d30));
        (int X, int Y)[] bricks =
        [
            (44, 20), (98, 27), (24, 3), (66, 6), (116, 3), (146, 29),
            (46, 44), (98, 41), (3, 46), (149, 62), (52, 70), (103, 66), (3, 62), (98, 82),
        ];
        foreach (var (x, y) in bricks)
        {
            var color = Canvas.Hex(y < 33 ? 0x342b44 : 0x2c243a);
            canvas.Rect(x, y, 5, 1, color);
            canvas.Rect(x + 3, y + 2, 4, 1, color);
        }
    }

    private static void DrawWindow(Canvas canvas)
    {
        canvas.Rect(0, 6, 21, 24, Metal);
        canvas.Rect(0, 7, 20, 5, Canvas.Hex(0x5a3a6c));
        canvas.Rect(0, 12, 20, 5, Canvas.Hex(0x8a4a6c));
        canvas.Rect(0, 17, 20, 5, Canvas.Hex(0xc0645c));
        canvas.Rect(0, 22, 20, 5, Canvas.Hex(0xe08a58));
        foreach (var (x, y) in new[] { (0, 21), (4, 24), (8, 19), (12, 23), (16, 20) })
        {
            canvas.Rect(x, y, 4, 29 - y, Canvas.Hex(0x3a2a4c));
        }

        foreach (var (x, y) in new[] { (1, 23), (9, 21), (10, 24), (17, 22), (5, 26), (18, 25) })
        {
            canvas.Set(x, y, Canvas.Hex(0xf0b060));
        }

        canvas.Rect(10, 7, 1, 22, Metal);
        canvas.Rect(0, 29, 22, 1, LightMetal);
    }

    private static void DrawDecoration(Canvas canvas)
    {
        canvas.Map(
            29,
            4,
            new Dictionary<char, Color> { ['k'] = Canvas.Hex(0x1a1422), ['r'] = Canvas.Hex(0xb03c3c), ['w'] = Canvas.Hex(0xd8c4a0) },
            "..kkk..",
            ".krwrk.",
            "krwkwrk",
            "kwkrkwk",
            "krwkwrk",
            ".krwrk.",
            "..kkk..");
        foreach (var (x, y) in new[] { (38, 6), (41, 9), (46, 6) })
        {
            canvas.Rect(x, y, 2, 2, Canvas.Hex(0xc8a850));
        }

        canvas.Rect(94, 3, 1, 3, Metal);
        canvas.Map(
            90,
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
        canvas.Map(100, 6, Canvas.Hex(0x4c9a5c), ".#...#.", ".#####.", "##.#.##", "#######", ".#...#.");
    }

    private static void DrawShelves(Canvas canvas)
    {
        canvas.Rect(43, 17, 12, 1, Wood);
        var x = 44;
        foreach (var (height, color) in new[] { (5, 0x8a4a44), (4, 0x4a6098), (5, 0xb09868), (5, 0x3e6a60), (3, 0x8a4a44), (4, 0x6a4a7c) })
        {
            canvas.Rect(x++, 17 - height, 1, height, Canvas.Hex(color));
        }

        canvas.Rect(72, 10, 16, 1, Wood);
        canvas.Rect(75, 6, 3, 1, Canvas.Hex(0x8cd0e4));
        canvas.Rect(73, 7, 7, 1, Canvas.Hex(0xa09cb8));
        canvas.Rect(75, 8, 3, 2, Canvas.Hex(0x6c6488));

        canvas.Rect(83, 6, 3, 1, Canvas.Hex(0xd04444));
        canvas.Rect(82, 7, 5, 1, Canvas.Hex(0xd04444));
        canvas.Set(84, 6, Canvas.Hex(0xf0e8e0));
        canvas.Rect(83, 8, 3, 2, Canvas.Hex(0xe8dcc8));
    }

    private static void DrawWhiteboard(Canvas canvas)
    {
        canvas.Rect(120, 5, 29, 22, LightMetal);
        canvas.Rect(121, 6, 27, 20, Canvas.Hex(0xb4b0cc));
        canvas.Map(138, 8, Ink, "...#...", ".#####.", "#.....#", "#.#.#.#", "#.....#", ".#####.");
        canvas.Map(123, 8, FadedInk, "....#", "...##", "..#..", ".#...");
        canvas.Map(139, 16, FadedInk, "..#..", "..#..", "#.#.#", ".###.", "..#..");
    }
}
