using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art.Characters;

/// <summary>
/// Cabeludo com chapéu de alumínio. Chega com medo, olhando para os lados, pula desesperado quando há erro e é
/// sempre levado embora por um disco voador.
/// </summary>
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

    // Com esta profundidade, só o chapéu e os olhos passam da mesa.
    private const int PeekDepth = 7;

    // Linha dos olhos e coluna esquerda de cada um, na cabeça.
    private const int EyeRow = 9;
    private static readonly int[] EyeColumns = [6, 9];

    private static readonly int[] JumpHeights = [0, 4, 6, 4];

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

    private string[] TurnedHead => [.. Head.Select(row => string.Concat(row.Reverse()))];

    protected override Point Mouth => new(7, -5);

    protected override bool ShortSleeves => true;

    protected override int HeadDrop => 2;

    protected override bool SwingsArms => false;

    public override bool IsAbducted => true;

    public override double SecondsToRise => 1.7;

    /// <summary>Sobe até os olhos, espia para os dois lados e só então termina de subir.</summary>
    public override int DepthAt(double shown) => (int)Math.Round(shown switch
    {
        < 0.2 => HiddenDepth - (shown / 0.2 * (HiddenDepth - PeekDepth)),
        < 0.75 => PeekDepth,
        _ => (1 - shown) / 0.25 * PeekDepth,
    });

    /// <summary>Caminha encolhido, com as mãos junto ao peito.</summary>
    public override void DrawStanding(Canvas canvas, int x, int floor, int step, int frame)
    {
        base.DrawStanding(canvas, x, floor, step, frame);
        var hip = floor - LegLength - (step % 2);
        DrawArm(canvas, true, (x + 11, hip - 4), (x + 8, hip - 2 - (frame % 2)));
        DrawArm(canvas, true, (x + 1, hip - 4), (x + 5, hip - 2 - (frame % 2)));
    }

    public override void DrawFloating(Canvas canvas, int x, int floor, int frame)
    {
        base.DrawStanding(canvas, x, floor, frame % 4, frame);
        DrawScream(canvas, x, floor - LegLength - (frame % 2), frame);
    }

    public override void Draw(
        Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame = int.MaxValue)
    {
        if (state != AgentState.Error)
        {
            base.Draw(canvas, x, desk, state, frame, poseFrame);
            return;
        }

        // Levanta-se no primeiro quadro e depois pula; a mesa esconde o que fica abaixo do tampo.
        var person = new Canvas(24, 48);
        var lift = poseFrame == 0 ? -2 : JumpHeights[frame % JumpHeights.Length];
        base.DrawStanding(person, 5, person.Height, step: lift > 0 ? frame % 4 : 1, frame);
        DrawScream(person, 5, person.Height - LegLength - (lift > 0 ? frame % 2 : 1), frame);
        canvas.Draw(person, x - 5, desk + 8 - lift - person.Height, bottom: desk, flip: false);
    }

    /// <summary>Em pé, as gotas de susto ficariam fora do lugar; os pulos já mostram o erro.</summary>
    public override void DrawEffect(Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame)
    {
        if (state != AgentState.Error)
        {
            base.DrawEffect(canvas, x, desk, state, frame, poseFrame);
        }
    }

    protected override void DrawMovingHead(Canvas canvas, int x, int chin, int frame) =>
        DrawScaredHead(canvas, x + (frame % 2), chin + 1, looksBack: frame % 4 >= 2);

    /// <summary>Braços agitados para o alto e boca aberta.</summary>
    private void DrawScream(Canvas canvas, int x, int hip, int frame)
    {
        var chin = hip - 5;
        var wave = frame % 2 * 2;
        DrawScaredHead(canvas, x, chin, looksBack: false);
        canvas.Rect(x + Mouth.X, chin + HeadDrop + Mouth.Y, 3, 3, MouthInside);
        DrawArm(canvas, true, (x + 1, hip - 5), (x - 2, hip - 9), (x - 2 + wave, hip - 14));
        DrawArm(canvas, true, (x + 11, hip - 5), (x + 13, hip - 9), (x + 13 - wave, hip - 14));
    }

    /// <summary>Olhos arregalados, para a frente ou, com a cabeça virada, para trás.</summary>
    private void DrawScaredHead(Canvas canvas, int x, int chin, bool looksBack)
    {
        var top = chin + HeadDrop - Head.Length + 1;
        canvas.Map(x, top, Palette, looksBack ? TurnedHead : Head);
        foreach (var column in EyeColumns)
        {
            var left = x + (looksBack ? Head[0].Length - 2 - column : column);
            canvas.Rect(left, top + EyeRow, 2, 2, Canvas.Hex(0xf6f6ff));
            canvas.Set(left + (looksBack ? 0 : 1), top + EyeRow + 1, Palette['E']);
        }
    }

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
