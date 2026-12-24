namespace PixelOffice.Art.Characters;

/// <summary>Barbudo com a camiseta do invasor.</summary>
internal sealed class Bearded() : Character(skin: 0xe2986c, hair: 0x5c3828, shirt: 0x4c4668)
{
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
