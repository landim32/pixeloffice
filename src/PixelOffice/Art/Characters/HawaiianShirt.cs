using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>De óculos escuros, bigode e camisa havaiana.</summary>
internal sealed class HawaiianShirt() : Character(skin: 0xeaa470, hair: 0x8a4e24, shirt: 0xda3430, ('K', 0x1c1426), ('W', 0x6aa0e0), ('M', 0x583018))
{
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
