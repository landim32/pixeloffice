using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>Ruiva de coque e óculos.</summary>
internal sealed class Redhead(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(0xf8be92, 0xc4642e, 0x6854a0, ('K', 0x1c1426), ('W', 0xb4e0ff)),
        new(0xa8683e, 0x5c3c44, 0xc05a66, ('K', 0x1c1426), ('W', 0xb4e0ff), ('L', 0xd0925f)),
        new(0xfbd3b4, 0xe2b85c, 0x2f7f7c, ('K', 0x1c1426), ('W', 0xb4e0ff)),
    ];

    protected override string[] Head { get; } =
    [
        ".HHH..........",
        "HiHHH.........",
        "HHHHhHHHHH....",
        ".HHhHHiiHHHH..",
        "..hHHHHHHHHH..",
        "..HHHHHLHHLH..",
        "..HHSLLLLLLL..",
        "..HKWWWKWWW..",
        ".HHSWEWLWEW..",
        ".HDSLLLLLLL...",
        ".H.SSLLLLL....",
        ".h..SLmmLL....",
        "....SSSSS.....",
    ];

    protected override Point Mouth => new(7, -2);

    protected override char Eyelid => 'W';
}
