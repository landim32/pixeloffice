using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>Descabelado de óculos.</summary>
internal sealed class WildHair() : Character(skin: 0xec9e6c, hair: 0x864a28, shirt: 0xba3030, ('K', 0x1c1426), ('W', 0xb4e0ff))
{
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
