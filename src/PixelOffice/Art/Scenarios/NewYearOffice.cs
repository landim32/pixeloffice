using System.Globalization;
using Microsoft.Xna.Framework;
using PixelOffice.Localization;

namespace PixelOffice.Art.Scenarios;

/// <summary>O escritório decorado para o Ano Novo, com fogos quando alguém vai embora.</summary>
internal sealed class NewYearOffice(TimeProvider timeProvider) : Scenario
{
    // Uma bandeirinha a cada cinco pixels, com uma luz entre ela e a seguinte.
    private const int FlagWidth = 5;

    private const int YearTop = 8;

    private static readonly Color Gold = Canvas.Hex(0xf4c84c);
    private static readonly Color LightGold = Canvas.Hex(0xfff0b0);
    private static readonly Color DarkGold = Canvas.Hex(0xb8842c);
    private static readonly Color Silver = Canvas.Hex(0xc4cadc);
    private static readonly Color Blue = Canvas.Hex(0x4c8ce0);
    private static readonly Color Pink = Canvas.Hex(0xe8609c);
    private static readonly Color Wire = Canvas.Hex(0x5a5272);
    private static readonly Color Thread = Canvas.Hex(0x8c86a8);
    private static readonly Color Star = Canvas.Hex(0xc8d4f4);

    private static readonly Color[] Flags = [Gold, Silver, Blue, Pink];
    private static readonly Color[] Lights = [LightGold, Canvas.Hex(0xff8cc0), Canvas.Hex(0x80e0ff)];

    private static readonly Dictionary<char, Color> Palette = new()
    {
        ['y'] = Gold, ['Y'] = LightGold, ['p'] = Pink, ['b'] = Blue, ['s'] = Silver,
        ['w'] = Canvas.Hex(0xf0ecf8), ['k'] = Canvas.Hex(0x2a2440), ['t'] = Canvas.Hex(0xa8a4c0),
        ['g'] = Canvas.Hex(0x2f7a48), ['G'] = Canvas.Hex(0x58b070), ['d'] = Canvas.Hex(0x225a38),
        ['c'] = Canvas.Hex(0xa8c4dc),
    };

    private static readonly string[][] Digits =
    [
        [".###.", "##.##", "##.##", "##.##", "##.##", "##.##", ".###."],
        ["..##.", ".###.", "..##.", "..##.", "..##.", "..##.", "..##."],
        ["####.", "...##", "...##", ".###.", "##...", "##...", "#####"],
        ["####.", "...##", "...##", ".###.", "...##", "...##", "####."],
        ["##.##", "##.##", "##.##", "#####", "...##", "...##", "...##"],
        ["#####", "##...", "##...", "####.", "...##", "...##", "####."],
        [".###.", "##...", "##...", "####.", "##.##", "##.##", ".###."],
        ["#####", "...##", "...##", "..##.", "..##.", ".##..", ".##.."],
        [".###.", "##.##", "##.##", ".###.", "##.##", "##.##", ".###."],
        [".###.", "##.##", "##.##", ".####", "...##", "...##", ".###."],
    ];

    // Canto esquerdo de cada balão do grupo e altura dele acima da mesa. A primeira fileira tem a parede livre.
    private static readonly (int X, int Up)[] TallGroup = [(0, 16), (4, 20), (8, 14)];
    private static readonly (int X, int Up)[] ShortGroup = [(0, 11), (4, 14), (8, 10)];

    public override string Id => "new-year";

    public override string Name => Texts.ScenarioNewYear;

    /// <summary>O ano que chega, de julho em diante, ou o que acabou de chegar.</summary>
    internal static int YearFor(DateTimeOffset now) => now.Month >= 7 ? now.Year + 1 : now.Year;

    public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows)
    {
        var year = YearFor(timeProvider.GetLocalNow());
        Background.DrawWall(canvas);

        // Antes das janelas: em um escritório maior, a ponta da prateleira encosta na seguinte.
        DrawSparkling(canvas, 98);
        foreach (var x in Background.Windows(canvas))
        {
            DrawWindow(canvas, x);
        }

        DrawClock(canvas, 28);
        Background.DrawBooks(canvas, 43);
        DrawYear(canvas, 71, year);
        foreach (var x in Background.ExtraWalls(canvas))
        {
            if (Background.Windows(canvas).Contains(x + 2))
            {
                DrawSparkling(canvas, x + 30);
            }
            else
            {
                DrawClock(canvas, x + 2);
                DrawYear(canvas, x + 16, year);
            }
        }

        Background.DrawWhiteboard(canvas);
        Background.DrawLamps(canvas);
        var group = 0;
        foreach (var (x, desk, tall) in Background.Gaps(rows))
        {
            DrawBalloons(canvas, x, desk, tall ? TallGroup : ShortGroup, group % 2 == 0 ? Pink : Silver);
            group++;
        }

        DrawFlags(canvas);
    }

    public override void DrawMoving(Canvas canvas, IReadOnlyList<Point[]> rows, int frame, bool commandsRunning)
    {
        base.DrawMoving(canvas, rows, frame, commandsRunning);
        for (var (x, i) = (FlagWidth / 2, 0); x < canvas.Width; x += FlagWidth, i++)
        {
            // Uma em cada três apaga, em etapas de quatro quadros.
            var color = Lights[i % Lights.Length];
            var isLit = (i + (frame / 4)) % 3 != 0;
            canvas.Set(x, WireAt(x), isLit ? color : Canvas.Scale(color, 0.4));
        }
    }

    public override void DrawDepartures(
        Canvas canvas, IReadOnlyList<Point[]> rows, IReadOnlyList<Departure> departures)
    {
        foreach (var (row, column, seconds) in departures)
        {
            Fireworks.Draw(canvas, rows[row][column], row + column, seconds);
        }
    }

    public override void DrawOnCat(Canvas canvas, Point head) =>
        canvas.Map(head.X, head.Y - 3, Palette, "..Y..", "..p..", ".pbp.", ".bpb.");

    // O fio desce um pixel a cada duas bandeirinhas.
    private static int WireAt(int x) => (x + 2) % 20 < 10 ? 4 : 3;

    private static void DrawFlags(Canvas canvas)
    {
        for (var x = 0; x < canvas.Width; x++)
        {
            canvas.Set(x, WireAt(x), Wire);
        }

        for (var (middle, i) = (0, 0); middle - 2 < canvas.Width; middle += FlagWidth, i++)
        {
            var top = WireAt(middle) + 1;
            for (var row = 0; row < 3; row++)
            {
                canvas.Rect(middle - 2 + row, top + row, FlagWidth - (2 * row), 1, Flags[i % Flags.Length]);
            }
        }
    }

    private static void DrawWindow(Canvas canvas, int left)
    {
        Background.DrawWindow(canvas, left, 0x0e1434, 0x141c44, 0x1c2654, 0x263264);
        foreach (var (x, y) in new[] { (2, 10), (6, 13), (8, 9), (4, 17), (12, 15), (18, 12), (17, 17) })
        {
            canvas.Set(left + x, y, Star);
        }

        canvas.Map(left + 13, 9, LightGold, ".##", "##.", "##.", ".##");
    }

    /// <summary>Relógio com os ponteiros em cinco para a meia-noite.</summary>
    private static void DrawClock(Canvas canvas, int x) => canvas.Map(
        x,
        7,
        Palette,
        "..yyyyy..",
        ".ypwtwwy.",
        "ywwpkwwwy",
        "ywwpkwwwy",
        "ytwwkwwty",
        "ywwwwwwwy",
        "ywwwwwwwy",
        ".ywwtwwy.",
        "..yyyyy..");

    private static void DrawYear(Canvas canvas, int x, int year)
    {
        foreach (var character in year.ToString("0000", CultureInfo.InvariantCulture))
        {
            DrawDigit(canvas, x, Digits[character - '0']);
            x += 6;
        }
    }

    private static void DrawDigit(Canvas canvas, int x, string[] rows)
    {
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                if (!IsFilled(row, column))
                {
                    continue;
                }

                // A luz vem do alto, à esquerda.
                var isShaded = !IsFilled(row, column + 1);
                var isShiny = !IsFilled(row, column - 1) && !IsFilled(row - 1, column);
                canvas.Set(x + column, YearTop + row, isShaded ? DarkGold : isShiny ? LightGold : Gold);
            }
        }

        canvas.Rect(x + rows[^1].IndexOf('#') + 1, YearTop + rows.Length, 1, 2, Thread);

        bool IsFilled(int row, int column) =>
            row >= 0 && column >= 0 && column < rows[row].Length && rows[row][column] == '#';
    }

    /// <summary>Prateleira com espumante e duas taças.</summary>
    private static void DrawSparkling(Canvas canvas, int x)
    {
        Background.DrawShelf(canvas, x);
        canvas.Map(x + 2, 8, Palette, ".yy.", ".yy.", ".Gg.", "Gggd", "Gggd", "Gwwd", "Gggd", "Gggd");
        foreach (var glass in new[] { x + 8, x + 12 })
        {
            canvas.Map(glass, 10, Palette, "c.c", "cyc", "cyc", ".c.", ".c.", "ccc");
        }
    }

    private static void DrawBalloons(Canvas canvas, int x, int desk, (int X, int Up)[] group, Color third)
    {
        // Os barbantes se juntam na altura da mesa e seguem até o chão, visíveis no vão entre as mesas.
        var knot = x + 6;
        foreach (var (left, up) in group)
        {
            var from = x + left + 2;
            var length = up - 6;
            for (var i = 0; i < length; i++)
            {
                canvas.Set(from + (int)Math.Round((knot - from) * (double)i / length), desk - length + i, Thread);
            }
        }

        canvas.Rect(knot, desk, 1, 9, Thread);
        for (var i = 0; i < group.Length; i++)
        {
            var (left, top) = (x + group[i].X, desk - group[i].Up);
            var color = i switch { 0 => Gold, 1 => Blue, _ => third };
            canvas.Map(left, top, color, ".###.", "#####", "#####", "#####", ".###.", "..#..");
            canvas.Set(left + 1, top + 1, Color.Lerp(color, Color.White, 0.6f));
        }
    }
}
