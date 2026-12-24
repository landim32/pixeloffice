using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>Descabelado de óculos.</summary>
internal sealed class WildHair(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(0xec9e6c, 0x864a28, 0xba3030, ('K', 0x1c1426), ('W', 0xb4e0ff)),
        new(0x945834, 0x4c4058, 0x2f7a56, ('K', 0x1c1426), ('W', 0xb4e0ff), ('L', 0xc08254)),
        new(0xf8cfae, 0xd8a84c, 0x3a5cae, ('K', 0x1c1426), ('W', 0xb4e0ff)),
    ];

    protected override string[] Head { get; } =
    [
        "....H..H..H...",
        "..H.HH.HHiH.H.",
        "...HHiHHHHHH..",
        ".HHHHHHiHHHHH.",
        "..HiHHHHHHiH..",
        ".HHHHHHHHHHHH.",
        "..HHHHLHLLH...",
        ".HHSLLLLLLL...",
        "..HKWWWKWWW..",
        ".SDSWEWLWEW..",
        ".SDSLLLLLLL...",
        "..DSSLLLLL....",
        "...DSLmmLL....",
        "....SSSSS.....",
    ];

    protected override Point Mouth => new(7, -2);

    protected override char Eyelid => 'W';

    protected override bool ShortSleeves => true;
}
