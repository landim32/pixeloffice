using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>Ruiva de coque e óculos.</summary>
internal sealed class Redhead() : Character(skin: 0xf8be92, hair: 0xc4642e, shirt: 0x6854a0, ('K', 0x1c1426), ('W', 0xb4e0ff))
{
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
