using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art;

internal enum DeskObject
{
    Glass,
    FlowerGlass,
    PictureFrame,
    RubberDuck,
    Mug,
    Cactus,
    Books,
    Cube,
}

/// <summary>Sorteia o objeto de cada mesa e o desenha. Uma mesa sorteada não muda mais.</summary>
internal sealed class DeskObjects(Random random)
{
    // Espaço livre do tampo, entre o monitor e a borda.
    private const int Left = 38;

    private static readonly Dictionary<char, Color> Palette = new()
    {
        ['w'] = Canvas.Hex(0xf4f0e6), // branco
        ['v'] = Canvas.Hex(0xc8c0bc), // branco na sombra
        ['i'] = Canvas.Hex(0xc4dce8), // vidro
        ['e'] = Canvas.Hex(0x5c6484), // vidro vazio
        ['l'] = Canvas.Hex(0xa4e0f4), // água, na superfície
        ['b'] = Canvas.Hex(0x4aa4dc), // azul
        ['g'] = Canvas.Hex(0x58b45a), // verde
        ['d'] = Canvas.Hex(0x3c8848), // verde na sombra
        ['y'] = Canvas.Hex(0xffd23c), // amarelo
        ['a'] = Canvas.Hex(0xe0a42c), // amarelo na sombra
        ['o'] = Canvas.Hex(0xf47c28), // laranja
        ['r'] = Canvas.Hex(0xdc4444), // vermelho
        ['p'] = Canvas.Hex(0xf8b4cc), // rosa
        ['t'] = Canvas.Hex(0xcc7048), // barro
        ['u'] = Canvas.Hex(0xa45438), // barro na sombra
        ['s'] = Canvas.Hex(0xf0b890), // pele
        ['c'] = Canvas.Hex(0x5a3426), // café e cabelo
        ['m'] = Canvas.Hex(0x625a7c), // plástico do cubo
        ['k'] = Canvas.Hex(0x14101c), // preto
    };

    private readonly Dictionary<(int Row, int Column), DeskObject> _objects = [];
    private int _size;

    /// <summary>O objeto da mesa, ou nulo se ela não tiver nenhum.</summary>
    public DeskObject? At(int row, int column)
    {
        while (_size <= Math.Max(row, column))
        {
            Grow();
        }

        return _objects.TryGetValue((row, column), out var kind) ? kind : null;
    }

    /// <param name="seat">Canto esquerdo do lugar e altura do tampo da mesa.</param>
    public static void Draw(Canvas canvas, DeskObject kind, Point seat)
    {
        var rows = RowsOf(kind);
        canvas.Map(seat.X + Left, seat.Y - rows.Length, Palette, rows);
    }

    /// <summary>Sorteia as mesas do menor escritório ou, depois, só as da fileira e da coluna novas.</summary>
    private void Grow()
    {
        var known = _size;
        _size = Math.Max(SeatMap.MinSize, _size + 1);
        var desks = (
            from row in Enumerable.Range(0, _size)
            from column in Enumerable.Range(0, _size)
            where Math.Max(row, column) >= known
            select (Row: row, Column: column)).ToArray();
        random.Shuffle(desks);

        // De 40% a 70% das mesas novas, com as frações arredondadas para dentro.
        var count = random.Next(((desks.Length * 4) + 9) / 10, (desks.Length * 7 / 10) + 1);
        foreach (var desk in desks.Take(count))
        {
            // No menor escritório nada se repete; depois, só não se repete entre vizinhas.
            var taken = _objects
                .Where(other => known == 0 || (Math.Abs(other.Key.Row - desk.Row) <= 1
                    && Math.Abs(other.Key.Column - desk.Column) <= 1))
                .Select(other => other.Value);
            var free = Enum.GetValues<DeskObject>().Except(taken).ToArray();
            _objects[desk] = free[random.Next(free.Length)];
        }
    }

    private static string[] RowsOf(DeskObject kind) => kind switch
    {
        DeskObject.Glass =>
        [
            ".i....i.",
            ".ieeeei.",
            ".illlli.",
            ".ilbbbi.",
            ".ilbbbi.",
            ".ibbbbi.",
            ".ibbbbi.",
            "..iiii..",
        ],
        DeskObject.FlowerGlass =>
        [
            "..www...",
            ".wwyww..",
            "..www.g.",
            "...g.gg.",
            "...ggg..",
            ".iegeei.",
            ".ilglli.",
            ".ibgbbi.",
            ".ibbbbi.",
            "..iiii..",
        ],
        DeskObject.PictureFrame =>
        [
            "aaaaaaaa",
            "alllllla",
            "allcclla",
            "allsslla",
            "allsslla",
            "alrrrrla",
            "arrrrrra",
            "aaaaaaaa",
            "..u..u..",
        ],
        DeskObject.RubberDuck =>
        [
            "...yyy..",
            "..yyyky.",
            "..yyyyoo",
            "y..yyy..",
            "yyyyyyy.",
            "yyaayyy.",
            "yyyaayy.",
            ".aaaaa..",
        ],
        DeskObject.Mug =>
        [
            "wccccw..",
            "wwwwwwww",
            "wrwrwv.w",
            "wrrrwv.w",
            "wwrwwvww",
            "wwwwwv..",
            ".vvvv...",
        ],
        DeskObject.Cactus =>
        [
            "...pp...",
            "...gd...",
            "g..gd..g",
            "g..gd..g",
            "ggggd.dg",
            "...gddd.",
            "...gd...",
            ".tttttu.",
            "..tttu..",
            "..tttu..",
        ],
        DeskObject.Books =>
        [
            "..yyyyy.",
            "..ywwwv.",
            "..yyyyy.",
            "bbbbbbb.",
            "vwwwwwb.",
            "bbbbbbb.",
            ".rrrrrrr",
            ".rwwwwwv",
            ".rrrrrrr",
        ],
        _ =>
        [
            "rrmyymbb",
            "rrmyymbb",
            "mmmmmmmm",
            "ggmrrmww",
            "ggmrrmww",
            "mmmmmmmm",
            "bbmoomyy",
            "bbmoomyy",
        ],
    };
}
