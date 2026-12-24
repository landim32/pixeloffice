using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art.Characters;

/// <summary>
/// Jogador veterano, largado de lado na almofada, com uma mão no mouse e a outra no teclado. Só mexe as mãos e o
/// rosto: a posição é a mesma em qualquer estado, e ele chega e sai sempre por baixo da mesa.
/// </summary>
internal sealed class VeteranPlayer(Look look) : Character(look)
{
    // Da esquerda da pessoa até o mouse, e do tampo até o alto do tronco e da cabeça.
    private const int BodyLeft = 5;
    private const int BodyTop = 11;
    private const int HeadLeft = 1;
    private const int HeadTop = 20;

    private static readonly Color Plastic = Canvas.Hex(0x34304a);
    private static readonly Color Keys = Canvas.Hex(0xc4c2d8);
    private static readonly Color Rim = Canvas.Hex(0x201c30);
    private static readonly Color Red = Canvas.Hex(0xc02c38);

    // Canto de cada lente dos óculos, na cabeça.
    private static readonly (int Column, int Row)[] Lenses = [(5, 6), (9, 7)];

    private static readonly string[] Pillow =
    [
        ".....NNNNNNNNNN.",
        "...NNNNNNNNNNNNN",
        "..NNNNNNNNNNNNNN",
        ".NNNNNNNNNNNNNNN",
        ".NNNNNNNNNNNNNNn",
        ".NNNNNNNNNNNNNNn",
        "NNNNNNNNNNNNNNNn",
        "NNNNNNNNNNNNNNNn",
        "NNNNNNNNNNNNNNNn",
        "NNNNNNNNNNNNNNNn",
        "nNNNNNNNNNNNNNNn",
        ".nNNNNNNNNNNNNn.",
        "..nnnnnnnnnnnn..",
    ];

    private static readonly string[] Body =
    [
        "......KKKK..............",
        "....KKKKKKCC............",
        "...KKKKKKCCCCCCCCCCCKK..",
        "...SKKKKcCCCCCCCCCCCKKK.",
        "..SSSKKcCCCCCCCCCCCcKKK.",
        "..SSD.cCCCCCCCCCCCCcKKK.",
        ".VVVV.cCCCCCCCCCCCCcKKK.",
        ".wwww.cCCCCCCCCCCCCcKKK.",
        "......cCCCCCCCCCCCCcKKK.",
        "......ccCCCCCCCCCCCcKKK.",
        ".......ccccccccccccckk..",
    ];

    public static Look[] Looks { get; } =
    [
        CreateLook(0xf2c09c, 0x4a2c28, 0x8c90a8, 0x443e58, 0x44529c),
        CreateLook(0x9c6444, 0x241c28, 0x6c8c78, 0x344c48, 0x8c4054, ('L', 0xbc8058)),
        CreateLook(0xf8d0b0, 0xa85c30, 0xa07c78, 0x5c343c, 0x3a7a74),
    ];

    protected override string[] Head { get; } =
    [
        "........h..h...",
        "......SLLLLL...",
        ".....SLLLLLLL..",
        "..H.SLLLLLLLLH.",
        ".HHSLLLLLLLLLHH",
        "HHHSGGGGGLLLLHH",
        ".HHSGWEWGGGGGHH",
        "HHSSGWWWGWEWGH.",
        ".HSLGGGGGWWWGHH",
        "..SbLLLDDGGGLH.",
        "..bbbLLLLLLbb..",
        ".bbbbbmmmbbbb..",
        ".bbbbbbbbbbb...",
        "..DDDDDDDDD....",
    ];

    public override bool Walks => false;

    public override void Draw(
        Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame = int.MaxValue)
    {
        // As mãos se alternam ao trabalhar; ao ler e planejar, só o mouse se mexe.
        var isTyping = state is AgentState.Working or AgentState.Editing or AgentState.Running;
        var isPointing = isTyping || state is AgentState.Reading or AgentState.Planning;
        DrawLounging(canvas, x, desk, state, frame, mouse: isPointing && frame / 4 % 2 == 1 ? 1 : 0);
        if (state == AgentState.Idle)
        {
            DrawDrinking(canvas, x, desk, frame);
        }
        else
        {
            DrawTypingArm(canvas, x, desk, isTyping ? frame % 2 : 0);
        }
    }

    public override void DrawStill(Canvas canvas, int x, int desk, int frame)
    {
        DrawLounging(canvas, x, desk, AgentState.WaitingAnswer, frame, mouse: 0);
        DrawTypingArm(canvas, x, desk, tap: 0);
    }

    public override void DrawPetting(Canvas canvas, int x, int desk, AgentState state, int frame) =>
        DrawLounging(canvas, x, desk, state, frame, mouse: 0);

    /// <summary>Não se assusta com o erro; só ronca.</summary>
    public override void DrawEffect(Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame)
    {
        if (state == AgentState.Sleeping)
        {
            // Mais à direita do que o dos outros, para não cobrir o rosto.
            base.DrawEffect(canvas, x + 4, desk, state, frame, poseFrame);
        }
    }

    protected override Color ArmColor(int segment) => Skin;

    private static Look CreateLook(
        int skin, int hair, int shirt, int sleeves, int pillow, params ReadOnlySpan<(char Key, int Color)> extras) =>
        new(
            skin, hair, shirt,
            [
                ('C', shirt), ('c', Darken(shirt)), ('K', sleeves), ('k', Darken(sleeves)), ('N', pillow),
                ('n', Darken(pillow)), ('W', 0xe4ecf4), ('G', 0x8c8494), ('V', 0x8c5c48), ('w', 0x64423c), ('b', Darken(skin)), .. extras,
            ]);

    private static int Darken(int color) =>
        ((color >> 16) * 3 / 4 << 16) | (((color >> 8) & 255) * 3 / 4 << 8) | ((color & 255) * 3 / 4);

    /// <summary>Almofada, tronco, cabeça e a mão do mouse, que não saem do lugar.</summary>
    private void DrawLounging(Canvas canvas, int x, int desk, AgentState state, int frame, int mouse)
    {
        var closed = state == AgentState.Sleeping || frame % 24 == 0;
        var head = desk - HeadTop + (frame % 18 >= 9 ? 1 : 0);
        canvas.Map(x + 1, desk - 19, Palette, Pillow);
        canvas.Map(x - BodyLeft, desk - BodyTop, Palette, Body);
        DrawHead(canvas, x + HeadLeft, head + Head.Length - 1, closed: false);
        DrawBrows(canvas, x + HeadLeft, head, state == AgentState.Error ? 1 : 0);
        if (closed)
        {
            CloseEyes(canvas, x + HeadLeft, head);
        }
        else if (state is AgentState.Reading or AgentState.Planning)
        {
            Glance(canvas, x + HeadLeft, head, state == AgentState.Reading ? 1 : -1);
        }

        var hand = x - BodyLeft + mouse;
        canvas.Rect(hand, desk - 2, 4, 2, Red);
        canvas.Rect(hand, desk - 3, 4, 1, Palette['L']);
        canvas.Rect(hand + 1, desk - 2, 3, 1, Skin);

        canvas.Rect(x, desk - 2, 15, 1, Rim);
        canvas.Rect(x, desk - 1, 15, 1, Plastic);
        for (var key = x + 1; key < x + 14; key += 3)
        {
            canvas.Rect(key, desk - 1, 2, 1, Keys);
        }
    }

    /// <param name="frown">Quanto a ponta de fora se ergue.</param>
    private void DrawBrows(Canvas canvas, int x, int top, int frown)
    {
        canvas.Rect(x + 6, top + 4, 2, 1, Palette['H']);
        canvas.Set(x + 5, top + 4 - frown, Palette['H']);
        canvas.Rect(x + 9, top + 5, 2, 1, Palette['H']);
        canvas.Set(x + 11, top + 5 - frown, Palette['H']);
    }

    /// <summary>As pálpebras cobrem as lentes.</summary>
    private void CloseEyes(Canvas canvas, int x, int top)
    {
        foreach (var (column, row) in Lenses)
        {
            canvas.Rect(x + column, top + row, 3, 2, Skin);
            canvas.Rect(x + column, top + row + 1, 3, 1, Palette['E']);
        }
    }

    /// <summary>Desvia as pupilas: para a tela ao ler, para o outro lado ao planejar.</summary>
    private void Glance(Canvas canvas, int x, int top, int side)
    {
        foreach (var (column, row) in Lenses)
        {
            canvas.Set(x + column + 1, top + row, Palette['W']);
            canvas.Set(x + column + 1 + side, top + row, Palette['E']);
        }
    }

    private void DrawTypingArm(Canvas canvas, int x, int desk, int tap)
    {
        DrawArm(canvas, false, (x + 15, desk - 4), (x + 9, desk - 4));
        canvas.Rect(x + 6, desk - 4 + tap, 3, 1, Palette['L']);
        canvas.Rect(x + 7, desk - 3 + tap, 2, 1, Skin);
    }

    /// <summary>Goles de energético, sem tirar a outra mão do mouse.</summary>
    private void DrawDrinking(Canvas canvas, int x, int desk, int frame)
    {
        var can = desk - 7 - (2 * LiftAt(frame));
        DrawArm(canvas, false, (x + 15, desk - 4), (x + 13, can + 2));
        canvas.Rect(x + 11, can - 1, 3, 5, Plastic);
        canvas.Rect(x + 11, can - 2, 3, 1, Keys);
        canvas.Rect(x + 11, can + 1, 3, 1, Canvas.Hex(0xf0c038));
        canvas.Rect(x + 13, can + 1, 2, 2, Skin);
    }
}
