namespace PixelOffice.Art.Characters;

/// <summary>Barbudo com a camiseta do invasor.</summary>
internal sealed class Bearded(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(0xe2986c, 0x5c3828, 0x4c4668),
        new(0xa0643c, 0x4c4054, 0x8a3a3a, ('L', 0xc98a5c)),
        new(0xf2c09a, 0xc8803a, 0x2f6a5c),
    ];

    protected override string[] Head { get; } =
    [
        "....HHHHHH....",
        "...HHHiiHHH...",
        "..HHHHHHLLL...",
        "..HHSLLLLLL...",
        "..HSSLELLEL...",
        ".SDSSLELLEL...",
        ".SDHSLLLLLL...",
        "..HHHHLLLHH...",
        "..hHHHHHHHH...",
        "..hHHHmmHHH...",
        "...hHHHHHH....",
        "....hhHHh.....",
    ];

    protected override bool ShortSleeves => true;

    protected override bool LeansBack => true;

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        canvas.Map(x + 4, desk - 4, Canvas.Hex(0x68d66e), ".#...#.", ".#####.", "##.#.##", "#.###.#");
    }
}
