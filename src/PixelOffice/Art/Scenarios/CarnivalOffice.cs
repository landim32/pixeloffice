using Microsoft.Xna.Framework;
using PixelOffice.Localization;

namespace PixelOffice.Art.Scenarios;

/// <summary>O escritório decorado para o Carnaval, com confete quando alguém vai embora.</summary>
internal sealed class CarnivalOffice : Scenario
{
    private static readonly Color Pink = Canvas.Hex(0xf0509c);
    private static readonly Color Gold = Canvas.Hex(0xf8c83c);
    private static readonly Color Turquoise = Canvas.Hex(0x34c8c4);
    private static readonly Color Green = Canvas.Hex(0x5cc44c);
    private static readonly Color Violet = Canvas.Hex(0xa066e8);
    private static readonly Color Orange = Canvas.Hex(0xf4843c);
    private static readonly Color Stick = Canvas.Hex(0xb8842c);

    private static readonly Dictionary<char, Color> Palette = new()
    {
        ['p'] = Pink, ['P'] = Canvas.Hex(0xb4306c), ['y'] = Gold, ['Y'] = Stick,
        ['t'] = Turquoise, ['T'] = Canvas.Hex(0x208c94), ['g'] = Green, ['G'] = Canvas.Hex(0x388c3c),
        ['v'] = Violet, ['V'] = Canvas.Hex(0x7040b0), ['o'] = Orange, ['w'] = Canvas.Hex(0xf4ecf8),
        ['c'] = Canvas.Hex(0xf0dcb8), ['k'] = Canvas.Hex(0x1c1428), ['s'] = Canvas.Hex(0xc4cadc),
        ['b'] = Canvas.Hex(0x3458b8), ['r'] = Canvas.Hex(0xd83c44),
    };

    // A metade direita da máscara tem outra cor, como as de Veneza.
    private static readonly string[] WallMask =
    [
        "..g...y...p..",
        ".ggg.yyy.ppp.",
        "t.Gg.yYy.pP.v",
        "tt.GgyYypP.vv",
        ".tTtGgYpPvVv.",
        "yyyyyyoyyyyyy",
        "wwwwwwypppppp",
        "wkkkwwypPkkkp",
        "wwkkkwyPkkkpp",
        ".wwwwwyppppp.",
        "..www...ppp..",
    ];

    // Só a primeira fileira tem a parede livre para os enfeites altos.
    private static readonly string[] TallMask =
    [
        ".g...y...v.",
        "ggg.yyy.vvv",
        "gGg.yYy.vVv",
        "gGg.yYy.vVv",
        ".gGgyYyvVv.",
        "..gGgYvVv..",
        "yyyyyoyyyyy",
        "ttttttttttt",
        "tkkktttkkkt",
        "ttkkktkkktt",
        ".ttttTtttt.",
        "..tt...tt.Y",
        "..........Y",
        "..........Y",
        "..........Y",
        "..........Y",
        "..........Y",
    ];

    private static readonly string[] ShortMask =
    [
        "..g...y...v..",
        ".ggg.yyy.vvv.",
        "..gGgyYyvVv..",
        "...gGgYvVv...",
        ".yyyyyoyyyyy.",
        ".ttttttttttt.",
        ".tkkktttkkkt.",
        ".ttkkktkkktt.",
        "..ttttTtttt..",
        "...tt...tt.Y.",
        "...........Y.",
        "...........Y.",
        "...........Y.",
    ];

    private static readonly string[] TallFan =
    [
        ".....yyy.....",
        "..gg.yYy.pp..",
        ".gGg.yYy.pPp.",
        ".gGggyYyppPp.",
        "..gGgyYypPp..",
        "tt.gGgYpPp.vv",
        "tTt.gGYPp.vVv",
        ".tTTtgYpvVVv.",
        "..ttTToVVvv..",
        "....tooov....",
        ".....ooo.....",
        "......Y......",
        "......Y......",
        "......Y......",
        "......Y......",
        "......Y......",
    ];

    private static readonly string[] ShortFan =
    [
        ".....yyy.....",
        "..gg.yYy.pp..",
        ".gGg.yYy.pPp.",
        "..gGgyYypPp..",
        "tt.gGgYpPp.vv",
        "tTt.gGYPp.vVv",
        ".tTTtgYpvVVv.",
        "..ttTToVVvv..",
        "....tooov....",
        ".....ooo.....",
        "......Y......",
        "......Y......",
        "......Y......",
    ];

    private static readonly string[] Sun =
        ["...y...", ".y...y.", "..yyy..", "y.yyy.y", "..yyy..", ".y...y.", "...y..."];

    private static readonly string[] Star =
        ["...w...", "...w...", "wwwwwww", ".wwwww.", "..www..", ".ww.ww.", ".w...w."];

    // Cor, altura do meio, comprimento da onda e ponto de partida de cada serpentina.
    private static readonly (Color Color, double Middle, double Wave, double Start)[] Streamers =
        [(Turquoise, 2.5, 6.1, 2), (Gold, 2.5, 4.7, 0), (Pink, 2.5, 7.3, 1)];

    public override string Id => "carnival";

    public override string Name => Texts.ScenarioCarnival;

    public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows, TimeOnly time)
    {
        Background.DrawWall(canvas);

        // Antes das janelas: em um escritório maior, a ponta da prateleira encosta na seguinte.
        Background.DrawShelf(canvas, 98);
        DrawDrum(canvas, 101);
        DrawTambourine(canvas, 107);
        foreach (var x in Background.Windows(canvas))
        {
            Background.DrawWindow(canvas, x, time);
        }

        canvas.Map(28, 7, Palette, WallMask);
        Background.DrawBooks(canvas, 43);
        DrawBanner(canvas, 71, 'b', Sun);
        DrawCurl(canvas, 24, 10, Orange);
        DrawCurl(canvas, 58, 8, Green);
        DrawCurl(canvas, 66, 12, Violet);
        foreach (var x in Background.ExtraWalls(canvas))
        {
            if (Background.Windows(canvas).Contains(x + 2))
            {
                DrawCurl(canvas, x + 26, 11, Turquoise);
                Background.DrawShelf(canvas, x + 30);
                DrawTambourine(canvas, x + 31);
                DrawMaracas(canvas, x + 39);
            }
            else
            {
                canvas.Map(x + 1, 7, Palette, WallMask);
                DrawBanner(canvas, x + 18, 'P', Star);
                DrawCurl(canvas, x + 41, 9, Orange);
            }
        }

        Background.DrawWhiteboard(canvas);
        Background.DrawLamps(canvas);
        var index = 0;
        foreach (var (x, desk, tall) in Background.Gaps(rows))
        {
            var isMask = index++ % 2 == 0;
            var picture = isMask ? (tall ? TallMask : ShortMask) : tall ? TallFan : ShortFan;
            canvas.Map(x, desk - picture.Length, Palette, picture);

            // O bastão segue até o chão, visível no vão entre as mesas.
            canvas.Rect(x + picture[^1].IndexOf('Y'), desk, 1, 9, Stick);
        }
    }

    public override void DrawMoving(Canvas canvas, IReadOnlyList<Point[]> rows, int frame, bool commandsRunning)
    {
        base.DrawMoving(canvas, rows, frame, commandsRunning);

        // Vão e voltam um pixel por vez, em etapas de quatro quadros.
        var step = frame / 4 % 6;
        var shift = step < 4 ? step : 6 - step;
        for (var i = 0; i < Streamers.Length; i++)
        {
            DrawStreamer(canvas, i, i % 2 == 0 ? shift : 3 - shift);
        }
    }

    public override void DrawDeparture(Canvas canvas, Point seat, Departure departure) =>
        Confetti.Draw(canvas, seat, departure.Row + departure.Column, departure.Seconds);

    public override void DrawOnCat(Canvas canvas, Point head) =>
        canvas.Map(head.X, head.Y - 3, Palette, "g.y.p", "ggypp", ".gyp.", ".ooo.");

    private static void DrawStreamer(Canvas canvas, int index, int shift)
    {
        var (color, middle, wave, start) = Streamers[index];
        for (var x = 0; x < canvas.Width; x++)
        {
            // O avesso do papel, mais escuro, aparece a cada volta.
            var along = x + shift;
            var y = (int)Math.Round(middle + (2.4 * Math.Sin((along / wave) + start)));
            canvas.Rect(x, y, 1, 2, along % 10 < 7 ? color : Canvas.Scale(color, 0.65));
        }
    }

    /// <summary>Ponta de serpentina enrolada, pendurada no alto.</summary>
    private static void DrawCurl(Canvas canvas, int x, int height, Color color)
    {
        // Começa atrás das outras, para parecer presa a elas.
        string[] turns = ["##.", ".##", "..#", ".##", "##.", "#.."];
        for (var row = 0; row < height; row++)
        {
            canvas.Map(x, 4 + row, row % 6 is 4 or 5 ? Canvas.Scale(color, 0.65) : color, turns[row % 6]);
        }
    }

    /// <summary>Estandarte listrado, com um emblema no meio, haste e franja.</summary>
    private static void DrawBanner(Canvas canvas, int x, char middle, string[] emblem)
    {
        canvas.Rect(x, 7, 19, 1, Stick);
        canvas.Set(x, 7, Gold);
        canvas.Set(x + 18, 7, Gold);
        foreach (var (left, width, color) in new[] { (1, 17, 'g'), (2, 15, 'y'), (4, 11, 'p'), (5, 9, middle) })
        {
            canvas.Rect(x + left, 8, width, 7, Palette[color]);
        }

        canvas.Map(x + 6, 8, Palette, emblem);
        canvas.Rect(x + 1, 15, 17, 1, Gold);
        for (var i = 1; i < 18; i += 2)
        {
            canvas.Rect(x + i, 16, 1, 2, Gold);
        }
    }

    private static void DrawDrum(Canvas canvas, int x) => canvas.Map(
        x, 10, Palette, "wwwww", "sssss", "rwrwr", "rrwrr", "rwrwr", "sssss");

    private static void DrawTambourine(Canvas canvas, int x) => canvas.Map(
        x, 9, Palette, "..rsr..", ".rcccr.", "rcccccr", "scccccs", "rcccccr", ".rcccr.", "..rsr..");

    private static void DrawMaracas(Canvas canvas, int x) => canvas.Map(
        x, 9, Palette, ".p...g.", "ppp.ggg", "yyy.yyy", "ppp.ggg", ".Y...Y.", ".Y...Y.", ".Y...Y.");
}
