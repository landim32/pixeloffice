using Microsoft.Xna.Framework;
using PixelOffice.Localization;

namespace PixelOffice.Art.Scenarios;

/// <summary>O escritório decorado para o Natal.</summary>
internal sealed class ChristmasOffice : Scenario
{
    private const int WindowWidth = 20;
    private const int WindowHeight = 22;
    private const int WindowTop = 7;

    // Do lugar até o meio da árvore, que fica entre o monitor e a cadeira seguinte.
    private const int TreeOffset = 46;

    private static readonly Color Snow = Canvas.Hex(0xe8f0fa);
    private static readonly Color Red = Canvas.Hex(0xd23c40);
    private static readonly Color DarkRed = Canvas.Hex(0x962830);
    private static readonly Color Gold = Canvas.Hex(0xf4c84c);
    private static readonly Color Leaf = Canvas.Hex(0x2f7a48);
    private static readonly Color LightLeaf = Canvas.Hex(0x48a05c);
    private static readonly Color DarkLeaf = Canvas.Hex(0x225a38);

    private static readonly Color[] Lights = [Red, Canvas.Hex(0x58d070), Gold, Canvas.Hex(0x58a8f0)];

    private static readonly Dictionary<char, Color> Palette = new()
    {
        ['g'] = Leaf, ['G'] = LightLeaf, ['d'] = DarkLeaf, ['r'] = Red, ['R'] = DarkRed, ['y'] = Gold, ['w'] = Snow,
        ['b'] = Canvas.Hex(0x3c6cb4), ['p'] = Canvas.Hex(0x7a4a34),
    };

    // A primeira fileira tem a parede livre acima dela; nas outras, a mesa da frente deixa menos espaço.
    private static readonly string[] TallTree =
    [
        "......y......",
        ".....yyy.....",
        "......g......",
        ".....Ggd.....",
        "....Gggdd....",
        "...wwgggdd...",
        ".....Ggd.....",
        "....Ggggd....",
        "...Gggggdd...",
        "..Ggggwwwdd..",
        "....Ggggd....",
        "...Gggggdd...",
        "..Ggggggddd..",
        ".Gwwwggggddd.",
        "...Gggggdd...",
        "..Ggggggddd..",
        ".Ggggggggddd.",
        "Ggggggwwwwddd",
        ".....ppp.....",
        ".....ppp.....",
    ];

    private static readonly string[] ShortTree =
    [
        "......y......",
        ".....yyy.....",
        ".....Ggd.....",
        "....Gggdd....",
        "...wwgggdd...",
        ".....Ggd.....",
        "...Gggggdd...",
        "..Ggggwwwdd..",
        "....Ggggd....",
        "..Ggggggddd..",
        ".Gwwwggggddd.",
        "Ggggggggggddd",
        ".....ppp.....",
        ".....ppp.....",
    ];

    // Bolas da árvore, contadas a partir do tampo da mesa.
    private static readonly (int X, int Up)[] Balls = [(6, 11), (4, 8), (8, 9), (3, 4), (7, 5), (10, 4)];

    public override string Id => "christmas";

    public override string Name => Texts.ScenarioChristmas;

    public override void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows)
    {
        Background.DrawWall(canvas);
        foreach (var x in Windows(canvas))
        {
            DrawWindow(canvas, x);
        }

        DrawWreath(canvas, 28);
        Background.DrawBooks(canvas, 43);
        DrawStockings(canvas, 44);
        DrawPresents(canvas, 70);
        DrawSnowflake(canvas, 104, 11);
        foreach (var x in Background.ExtraWalls(canvas))
        {
            if (Windows(canvas).Contains(x + 2))
            {
                Background.DrawBooks(canvas, x + 31);
                DrawStockings(canvas, x + 32);
            }
            else
            {
                DrawWreath(canvas, x + 1);
                DrawPresents(canvas, x + 14);
                DrawSnowflake(canvas, x + 37, 11);
            }
        }

        Background.DrawWhiteboard(canvas);
        Background.DrawLamps(canvas);
        foreach (var (x, desk, tall) in Trees(rows))
        {
            var tree = tall ? TallTree : ShortTree;
            canvas.Map(x, desk - tree.Length, Palette, tree);

            // O tronco segue até o chão, visível no vão entre as mesas.
            canvas.Rect(x + 5, desk, 3, 9, Canvas.Hex(0x4c2e26));
        }

        for (var x = 0; x < canvas.Width; x++)
        {
            canvas.Set(x, WireAt(x), DarkLeaf);
        }
    }

    public override void DrawMoving(Canvas canvas, IReadOnlyList<Point[]> rows, int frame, bool commandsRunning)
    {
        base.DrawMoving(canvas, rows, frame, commandsRunning);
        foreach (var left in Windows(canvas))
        {
            DrawSnowfall(canvas, left, frame);
        }

        for (var (x, i) = (2, 0); x < canvas.Width; x += 5, i++)
        {
            DrawLight(canvas, x, WireAt(x) + 1, i, frame, height: 2);
        }

        var tree = 0;
        foreach (var (x, desk, _) in Trees(rows))
        {
            for (var i = 0; i < Balls.Length; i++)
            {
                DrawLight(canvas, x + Balls[i].X, desk - Balls[i].Up, i + tree, frame, height: 1);
            }

            tree++;
        }
    }

    public override void DrawOnCat(Canvas canvas, Point head) =>
        canvas.Map(head.X - 1, head.Y - 3, Palette, "...rr..", "..rrrr.", ".rrrRRw", ".wwwww.");

    private static void DrawLight(Canvas canvas, int x, int y, int index, int frame, int height)
    {
        // Uma em cada três apaga, em etapas de quatro quadros.
        var color = Lights[index % Lights.Length];
        var isLit = (index + (frame / 4)) % 3 != 0;
        canvas.Rect(x, y, 1, height, isLit ? color : Canvas.Scale(color, 0.4));
    }

    // O fio faz uma barriga entre um prego e outro.
    private static int WireAt(int x) => (x % 20) switch { 0 => 3, < 4 or > 16 => 4, _ => 5 };

    private static IEnumerable<int> Windows(Canvas canvas) =>
        Background.ExtraWalls(canvas).Where((_, i) => i % 2 == 0).Select(x => x + 2).Prepend(0);

    private static IEnumerable<(int X, int Desk, bool Tall)> Trees(IReadOnlyList<Point[]> rows)
    {
        for (var row = 0; row < rows.Count; row++)
        {
            for (var column = 0; column < rows[row].Length - 1; column++)
            {
                if ((row + column) % 3 == 1)
                {
                    var (x, desk) = rows[row][column];
                    yield return (x + TreeOffset - 6, desk, row == 0);
                }
            }
        }
    }

    private static void DrawWindow(Canvas canvas, int left)
    {
        Background.DrawWindow(canvas, left, 0x1c2448, 0x26305c, 0x344070, 0x445284);
        foreach (var (x, y) in Background.Roofs)
        {
            canvas.Rect(left + x, y, 4, 1, Snow);
        }

        canvas.Rect(left - 1, 28, 9, 1, Snow);
        canvas.Rect(left + 12, 28, 8, 1, Snow);
    }

    private static void DrawSnowfall(Canvas canvas, int left, int frame)
    {
        for (var flake = 0; flake < 9; flake++)
        {
            var x = ((flake * 7) + (flake / 3)) % WindowWidth;
            var y = ((flake * 5) + (frame / 2)) % WindowHeight;

            // A divisória fica na frente da neve.
            if (x != WindowWidth / 2)
            {
                canvas.Set(left + x, WindowTop + y, Snow);
            }
        }
    }

    private static void DrawWreath(Canvas canvas, int x) => canvas.Map(
        x, 8, Palette, "...gGg..", "..GgrgG.", ".gG...Gg", ".rg...gr", ".gG...Gg", "..GrRrG.", "...rRr..", "..r...r.");

    private static void DrawStockings(Canvas canvas, int x)
    {
        for (var i = 0; i < 3; i++)
        {
            var (main, dark) = i == 1 ? ('G', 'g') : ('r', 'R');
            canvas.Map(
                x + (i * 4), 18, Palette, "ww.", $"{main}{dark}.", $"{main}{dark}.", $"{main}{main}{dark}");
        }
    }

    private static void DrawPresents(Canvas canvas, int x)
    {
        Background.DrawShelf(canvas, x);
        canvas.Map(x + 1, 11, Palette, ".y.y..", "rryrrr", "yyyyyy", "rryrrR", "rryrrR");
        canvas.Map(x + 8, 12, Palette, ".w.", "bwb", "bwb", "bwb");
        canvas.Map(x + 12, 13, Palette, ".r.", "GrG", "GrG");
    }

    private static void DrawSnowflake(Canvas canvas, int x, int y) =>
        canvas.Map(x, y, Canvas.Hex(0x8c94c4), "..#..", "#.#.#", ".###.", "#.#.#", "..#..");
}
