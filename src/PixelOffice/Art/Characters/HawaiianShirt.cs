using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>De óculos escuros, bigode e camisa havaiana.</summary>
internal sealed class HawaiianShirt(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(0xeaa470, 0x8a4e24, 0xda3430, ('K', 0x1c1426), ('W', 0x6aa0e0), ('M', 0x583018)),
        new(
            0xa0643c, 0x4e4256, 0x2a7f8c,
            ('K', 0x1c1426), ('W', 0x6aa0e0), ('M', 0x33283a), ('L', 0xc98c5e)),
        new(0xf6c8a2, 0xd0a050, 0x7a3a94, ('K', 0x1c1426), ('W', 0x6aa0e0), ('M', 0x8a6428)),
    ];

    protected override string[] Head { get; } =
    [
        "...HHHHHHH....",
        "..HHiiHHHHHH..",
        "..HHHHHHHHHH..",
        "..HHHLLLLLH...",
        "..HHSLLLLLL...",
        "..HKKKKKKKKK..",
        ".SDSKWKKKWK...",
        ".SDSLKKLLKK...",
        ".HHSSMMMMMM...",
        ".HHDSMLLLLM...",
        ".hHHSSSSS.....",
        "..h...........",
    ];

    protected override Point Mouth => new(7, -2);

    protected override bool ShortSleeves => true;

    protected override bool LeansBack => true;

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        foreach (var (flowerX, flowerY) in new[] { (3, -5), (6, -3), (9, -5), (10, -2), (3, -2) })
        {
            var blue = (flowerX, flowerY) == (9, -5);
            foreach (var (dx, dy) in new[] { (0, 0), (1, 0), (0, 1), (-1, 0), (0, -1) })
            {
                var (petalX, petalY) = (flowerX + dx, flowerY + dy);
                if (petalX is > 1 and < 12 && petalY is > -6 and < 0)
                {
                    canvas.Set(x + petalX, desk + petalY, Canvas.Hex(blue ? 0x4268ce : 0xffce42));
                }
            }

            canvas.Set(x + flowerX, desk + flowerY, Canvas.Hex(blue ? 0xf4f0f4 : 0xff783c));
        }
    }
}
