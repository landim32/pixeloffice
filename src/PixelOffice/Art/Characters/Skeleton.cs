namespace PixelOffice.Art.Characters;

/// <summary>Caveira de capuz e fones de ouvido.</summary>
internal sealed class Skeleton(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(
            0xeee8d6, 0x3e3454, 0x3e3454,
            ('K', 0x3e3454), ('k', 0x2c243e), ('Y', 0xf0b034), ('y', 0x96602a), ('B', 0xf4eee0), ('b', 0xc4bcb4)),
        new(
            0xc4dcd4, 0x6a2c40, 0x6a2c40,
            ('K', 0x6a2c40), ('k', 0x431c2c), ('Y', 0x58c4d8), ('y', 0x2c6a7c), ('B', 0xd2ece4), ('b', 0x94b8b0)),
        new(
            0xe8c890, 0x2c5a44, 0x2c5a44,
            ('K', 0x2c5a44), ('k', 0x1a3a2c), ('Y', 0xe05a5a), ('y', 0x8a3030), ('B', 0xf0d8a0), ('b', 0xc0a068)),
    ];

    protected override string[] Head { get; } =
    [
        "....YYYYYY....",
        "...YKKKKKKK...",
        "..YKKKKKKKKK..",
        "..YKKkkkkkkK..",
        ".YYKkBBBBBBk..",
        ".YyKkBBBBBBB..",
        ".YyKkBEEBBEE..",
        ".YYKkBEEBBEE..",
        "..KKkbBBBEBB..",
        "..KKkkBBBBB...",
        "..kKKkBEBEB...",
        "...kKKbBBBB...",
        "....kKKKKK....",
    ];

    protected override char Eyelid => 'B';

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        canvas.Rect(x + 5, desk - 5, 1, 3, Canvas.Hex(0xe8e2ee));
        canvas.Rect(x + 8, desk - 5, 1, 2, Canvas.Hex(0xe8e2ee));
    }
}
