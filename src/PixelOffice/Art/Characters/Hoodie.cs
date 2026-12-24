namespace PixelOffice.Art.Characters;

/// <summary>Barbudo de cabelo cacheado e moletom com capuz.</summary>
internal sealed class Hoodie(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(0xd68e62, 0x5e3826, 0x8e8a9c),
        new(0x925836, 0x4c4258, 0x3f6a9a, ('L', 0xbe8056)),
        new(0xf4c6a0, 0xb8642e, 0x5c8a4a),
    ];

    protected override string[] Head { get; } =
    [
        "....HH.HHH....",
        "..HHiHHHiHHH..",
        ".HHHHHHHHHHH..",
        ".HiHHHHiHHHHH.",
        ".HHHHHHHHHHH..",
        "..HHSHLLHLH...",
        "..HSSLELLEL...",
        ".SDSSLELLEL...",
        ".SDHSLLLLLL...",
        "..HHHLLLLH....",
        "...hHHmmHH....",
        "....hHHHH.....",
    ];

    protected override void DrawTorso(Canvas canvas, int x, int desk)
    {
        canvas.Rect(x + 1, desk - 7, 4, 3, Canvas.Scale(Shirt, 0.72));
        base.DrawTorso(canvas, x, desk);
    }

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        canvas.Rect(x + 5, desk - 5, 1, 3, Canvas.Hex(0xf0e8f0));
        canvas.Rect(x + 8, desk - 5, 1, 2, Canvas.Hex(0xf0e8f0));
    }

    protected override void DrawPastime(Canvas canvas, int x, int desk, int frame)
    {
        // Gira um cubo mágico.
        int[] stickers = [0xe23430, 0xffce3c, 0x3cb054, 0x3868d6, 0xf4f0f4, 0xff8c32, 0xffce3c, 0xe23430, 0x3868d6];
        DrawArm(canvas, true, (x + 11, desk - 4), (x + 13, desk - 4), (x + 13, desk - 6));
        for (var i = 0; i < stickers.Length; i++)
        {
            canvas.Set(x + 9 + (i % 3), desk - 7 + (i / 3), Canvas.Hex(stickers[(i + (frame / 6)) % stickers.Length]));
        }
    }
}
