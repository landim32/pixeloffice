using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>Cabeludo com chapéu de alumínio.</summary>
internal sealed class TinFoilHat(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(0xe89e70, 0x804c2c, 0x423c58, ('F', 0xd2d4e2), ('f', 0x9698ae), ('g', 0xf6f6ff)),
        new(
            0x94583a, 0x54465a, 0xa05a30,
            ('F', 0xd2d4e2), ('f', 0x9698ae), ('g', 0xf6f6ff), ('L', 0xbf8058)),
        new(0xf6cba8, 0xc89a4c, 0x2e5a78, ('F', 0xd2d4e2), ('f', 0x9698ae), ('g', 0xf6f6ff)),
    ];

    protected override string[] Head { get; } =
    [
        "......g.......",
        "......F.......",
        ".....gFf......",
        ".....FFf......",
        "....gFfFf.....",
        "...gFFFFff....",
        "..gFFfFFFFf...",
        "..fFfFFfFFff..",
        "..HHSLLLLLL...",
        "..HHSLELLEL...",
        "..HHDLELLEL...",
        "..HHHLLLLLL...",
        ".HHHHHLLLHH...",
        ".hHHHHHmmHH...",
        ".hHhHHHHHHH...",
        "..hHhHHHHH....",
        "..hh.hHHH.....",
    ];

    protected override Point Mouth => new(7, -5);

    protected override bool ShortSleeves => true;

    protected override int HeadDrop => 2;

    protected override void DrawPastime(Canvas canvas, int x, int desk, int frame)
    {
        // Joga uma bolinha de alumínio para cima.
        var toss = Math.Max(0, 3 - Math.Abs((frame % 18) - 12));
        DrawArm(canvas, true, (x + 11, desk - 4), (x + 13, desk - 4), (x + 13, desk - 7));
        canvas.Rect(x + 13, desk - 11 - toss, 3, 3, Canvas.Hex(0xd2d4e2));
        canvas.Set(x + 13, desk - 11 - toss, Canvas.Hex(0xf6f6ff));
        canvas.Set(x + 15, desk - 9 - toss, Canvas.Hex(0x9698ae));
    }
}
