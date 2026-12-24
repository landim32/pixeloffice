namespace PixelOffice.Art.Characters;

/// <summary>Caveira de capuz e fones de ouvido.</summary>
internal sealed class Skeleton() : Character(skin: 0xeee8d6, hair: 0x3e3454, shirt: 0x3e3454, ('K', 0x3e3454), ('k', 0x2c243e), ('Y', 0xf0b034), ('y', 0x96602a), ('B', 0xf4eee0), ('b', 0xc4bcb4))
{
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
