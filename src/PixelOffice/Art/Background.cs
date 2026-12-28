using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>Parede do escritório e objetos que os cenários compartilham.</summary>
internal static class Background
{
    private const int FloorTop = 33;
    private const int ExtraWall = 48;
    private const int GlassTop = 7;

    // Do lugar até o vão entre o monitor e a cadeira seguinte.
    private const int GapOffset = 40;

    private static readonly Color Metal = Canvas.Hex(0x4a4260);
    private static readonly Color LightMetal = Canvas.Hex(0x5a5272);
    private static readonly Color Wood = Canvas.Hex(0x8a5a44);
    private static readonly Color Ink = Canvas.Hex(0x4a4478);
    private static readonly Color FadedInk = Canvas.Hex(0x7a74a4);

    private static readonly Color Starlight = Canvas.Hex(0xc8d4f4);

    private static readonly Color[] Leds =
        [Canvas.Hex(0x5ad878), Canvas.Hex(0xf0b048), Canvas.Hex(0x60b0f0), Canvas.Hex(0xe06058)];

    private static readonly (int X, int Y)[] Stars =
    [
        (2, 10), (6, 13), (8, 9), (4, 17), (12, 15), (18, 12), (17, 17),
        (1, 14), (14, 11), (9, 17), (13, 20), (6, 22),
    ];

    // Cada janela dos prédios acende quando as luzes da cidade passam do limiar dela; duas varam a madrugada.
    private static readonly (int X, int Y, double Threshold)[] CityLights =
        [(1, 23, 0.6), (9, 21, 0.1), (10, 24, 0.45), (17, 22, 0.75), (5, 26, 0.2), (18, 25, 0.9)];

    /// <summary>Posição do alto dos prédios vistos pela janela.</summary>
    public static IReadOnlyList<(int X, int Y)> Roofs { get; } = [(0, 21), (4, 24), (8, 19), (12, 23), (16, 20)];

    private static int BoardLeft(Canvas canvas) => canvas.Width - 40;

    /// <summary>Em um escritório maior, os trechos de parede que surgem antes do quadro.</summary>
    public static IEnumerable<int> ExtraWalls(Canvas canvas)
    {
        for (var x = 112; x + ExtraWall <= BoardLeft(canvas); x += ExtraWall)
        {
            yield return x;
        }
    }

    /// <summary>Canto esquerdo das janelas: a primeira e, nos trechos que surgem, uma sim e outra não.</summary>
    public static IEnumerable<int> Windows(Canvas canvas) =>
        ExtraWalls(canvas).Where((_, i) => i % 2 == 0).Select(x => x + 2).Prepend(0);

    /// <summary>
    /// Alguns dos vãos entre uma mesa e a seguinte, de 13 pixels de largura, para enfeites atrás das mesas. Só a
    /// primeira fileira tem a parede livre para os altos.
    /// </summary>
    public static IEnumerable<(int X, int Desk, bool Tall)> Gaps(IReadOnlyList<Point[]> rows)
    {
        for (var row = 0; row < rows.Count; row++)
        {
            for (var column = 0; column < rows[row].Length - 1; column++)
            {
                if ((row + column) % 3 == 1)
                {
                    var (x, desk) = rows[row][column];
                    yield return (x + GapOffset, desk, row == 0);
                }
            }
        }
    }

    public static void DrawLavaLamp(Canvas canvas, int frame)
    {
        canvas.Rect(52, 11, 1, 1, LightMetal);
        canvas.Rect(51, 12, 3, 3, Canvas.Hex(0xb03440));
        canvas.Rect(52, 13 - (frame / 9 % 2), 1, 2, Canvas.Hex(0xffb050));
        canvas.Rect(51, 15, 3, 2, LightMetal);
    }

    /// <summary>Desenha os servidores, cujas luzes piscam com comandos em execução.</summary>
    public static void DrawServers(Canvas canvas, int frame, bool commandsRunning)
    {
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

    public static void DrawLamps(Canvas canvas)
    {
        DrawLamp(canvas, 6);
        for (var x = 52; x + 16 <= canvas.Width; x += 40)
        {
            DrawLamp(canvas, x);
        }
    }

    public static void DrawInvader(Canvas canvas, int x) =>
        canvas.Map(x, 6, Canvas.Hex(0x4c9a5c), ".#...#.", ".#####.", "##.#.##", "#######", ".#...#.");

    public static void DrawShelf(Canvas canvas, int x) => canvas.Rect(x, 16, 16, 1, Wood);

    private static void DrawLamp(Canvas canvas, int x)
    {
        canvas.Rect(x + 3, 0, 1, 1, Metal);
        canvas.Rect(x + 12, 0, 1, 1, Metal);
        canvas.Rect(x, 1, 16, 1, LightMetal);
        canvas.Rect(x + 1, 2, 14, 1, Canvas.Hex(0x7cc8f0));
    }

    public static void DrawWall(Canvas canvas)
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

    /// <summary>Desenha a janela com a vista da hora pedida.</summary>
    public static void DrawWindow(Canvas canvas, int left, TimeOnly time)
    {
        var sky = new Sky(time);
        canvas.Rect(left - 1, 6, 22, 24, Metal);
        for (var band = 0; band < sky.Bands.Count; band++)
        {
            canvas.Rect(left, GlassTop + (band * 5), 20, 5, sky.Bands[band]);
        }

        foreach (var (x, y) in Stars)
        {
            canvas.Light(left + x, y, 1, Starlight, sky.Stars);
        }

        // O percurso dos astros não passa das bordas do vidro; embaixo, os prédios os encobrem.
        if (sky.Moon is { } moon)
        {
            DrawMoon(canvas, left + moon.X, GlassTop + moon.Y, sky.Stars);
        }

        if (sky.Sun is { } sun)
        {
            DrawSun(canvas, left + sun.X, GlassTop + sun.Y);
        }

        var building = Color.Lerp(Canvas.Hex(0x3a2a4c), Canvas.Hex(0x62688c), (float)sky.Daylight);
        foreach (var (x, y) in Roofs)
        {
            canvas.Rect(left + x, y, 4, 29 - y, building);
        }

        foreach (var (x, y, threshold) in CityLights)
        {
            if (sky.CityLights > threshold)
            {
                canvas.Set(left + x, y, Canvas.Hex(0xf0b060));
            }
        }

        canvas.Rect(left + 10, GlassTop, 1, 22, Metal);
        canvas.Rect(left - 2, 29, 24, 1, LightMetal);
    }

    private static void DrawMoon(Canvas canvas, int x, int y, double strength)
    {
        var moonlight = Canvas.Hex(0xfff0b0);
        canvas.Light(x, y - 1, 2, moonlight, strength);
        canvas.Light(x - 1, y, 2, moonlight, strength);
        canvas.Light(x - 1, y + 1, 2, moonlight, strength);
        canvas.Light(x, y + 2, 2, moonlight, strength);
    }

    private static void DrawSun(Canvas canvas, int x, int y)
    {
        // Alaranjado junto ao horizonte, clareia ao subir.
        var height = Math.Clamp((Sky.Horizon + GlassTop - y) / (float)(Sky.Horizon - Sky.ArcTop), 0, 1);
        var color = Color.Lerp(Canvas.Hex(0xffae3c), Canvas.Hex(0xfff2a4), height);
        canvas.Rect(x - 1, y - 2, 3, 5, color);
        canvas.Rect(x - 2, y - 1, 5, 3, color);
    }

    public static void DrawDartboard(Canvas canvas, int x)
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

    public static void DrawNotes(Canvas canvas, int x)
    {
        canvas.Rect(x, 6, 2, 2, Canvas.Hex(0xc8a850));
        canvas.Rect(x + 3, 9, 2, 2, Canvas.Hex(0xc8a850));
        canvas.Rect(x + 8, 6, 2, 2, Canvas.Hex(0xc8a850));
    }

    public static void DrawPlant(Canvas canvas, int x)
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

    public static void DrawBooks(Canvas canvas, int x)
    {
        canvas.Rect(x, 17, 12, 1, Wood);
        foreach (var (height, color) in new[] { (5, 0x8a4a44), (4, 0x4a6098), (5, 0xb09868), (5, 0x3e6a60), (3, 0x8a4a44), (4, 0x6a4a7c) })
        {
            canvas.Rect(++x, 17 - height, 1, height, Canvas.Hex(color));
        }
    }

    public static void DrawHats(Canvas canvas, int x)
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

    public static void DrawWhiteboard(Canvas canvas)
    {
        var x = BoardLeft(canvas);
        canvas.Rect(x, 5, 29, 22, LightMetal);
        canvas.Rect(x + 1, 6, 27, 20, Canvas.Hex(0xb4b0cc));
        canvas.Map(x + 18, 8, Ink, "...#...", ".#####.", "#.....#", "#.#.#.#", "#.....#", ".#####.");
        canvas.Map(x + 3, 8, FadedInk, "....#", "...##", "..#..", ".#...");
        canvas.Map(x + 19, 16, FadedInk, "..#..", "..#..", "#.#.#", ".###.", "..#..");
    }
}
