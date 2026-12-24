using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>De óculos, camisa social e gravata.</summary>
internal sealed class Necktie(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(0xf4b688, 0x74452a, 0xb4a4e2, ('K', 0x1c1426), ('W', 0xb4e0ff)),
        new(0x9a5e3a, 0x4a4056, 0x86c4a4, ('K', 0x1c1426), ('W', 0xb4e0ff), ('L', 0xc6885a)),
        new(0xfad0b0, 0xb4552c, 0xe8c88a, ('K', 0x1c1426), ('W', 0xb4e0ff)),
    ];

    protected override string[] Head { get; } =
    [
        "......HHHHHH..",
        "...HHHHiiHHHH.",
        "..HHHHHHHHHHH.",
        "..HHHHLLLLLH..",
        "..HHSLLLLLL...",
        "..HKWWWKWWW..",
        ".SDSWEWLWEW..",
        ".SDSLLLLLLL...",
        "...SSLLLLL....",
        "....SLmmLL....",
        "....SSSSS.....",
    ];

    protected override Point Mouth => new(7, -2);

    protected override char Eyelid => 'W';

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        canvas.Rect(x + 5, desk - 6, 5, 1, Canvas.Hex(0xf0ecfa));
        canvas.Rect(x + 7, desk - 5, 2, 5, Canvas.Hex(0xb02440));
        canvas.Set(x + 7, desk - 5, Canvas.Hex(0xd84060));
    }

    protected override void DrawPastime(Canvas canvas, int x, int desk, int frame) =>
        DrawMug(canvas, x, desk, frame, Canvas.Hex(0x965c3e));
}
