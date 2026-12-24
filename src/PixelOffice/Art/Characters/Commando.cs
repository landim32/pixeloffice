using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art.Characters;

/// <summary>
/// Combatente de faixa na testa, como os heróis de ação dos anos 80. Caminha com a metralhadora, surge da lama
/// quando é subagente, metralha o monitor quando dá erro e, dormindo, às vezes acorda assustado.
/// </summary>
internal sealed class Commando(Look look) : Character(look)
{
    // Quatro tiros em quadros alternados e uma pausa: o clarão pisca no máximo três vezes por segundo.
    private const int FramesPerBurst = 12;
    private const int ShotsPerBurst = 4;

    private const int FramesPerNap = 25 * OfficePainter.AnimationsPerSecond;
    private const int StartleFrames = 14;
    private const int SleepBeforeStartle = 5 * OfficePainter.AnimationsPerSecond;

    private static readonly Color Flash = Canvas.Hex(0xffe678);
    private static readonly Color Brass = Canvas.Hex(0xe0b040);
    private static readonly Color Blade = Canvas.Hex(0xdce4f0);
    private static readonly Color Handle = Canvas.Hex(0x4c8c58);

    private static readonly Color[] Mud = [Canvas.Hex(0x4c341f), Canvas.Hex(0x6b4a2c), Canvas.Hex(0x8a6238)];

    private static readonly Dictionary<char, Color> Gun = new()
    {
        ['k'] = Canvas.Hex(0x444654), ['g'] = Canvas.Hex(0x686c80), ['l'] = Canvas.Hex(0xa0a6b8),
        ['w'] = Canvas.Hex(0x8a5a34), ['y'] = Brass,
    };

    private static readonly string[] GunShape =
    [
        ".....ll........",
        "www.ggggggg....",
        "wwwwgggggglllll",
        "ww..kyyykk.k...",
        "....kk.yy......",
        "........y......",
    ];

    // Furos na tela, na ordem dos tiros, a partir do canto do monitor.
    private static readonly (int X, int Up)[] Holes = [(2, 9), (9, 11), (4, 6), (11, 7)];

    public static Look[] Looks { get; } =
    [
        CreateLook(0xe0a070, 0x3c2c34, 0x4a5c3c, 0xd83438),
        CreateLook(0x8c5434, 0x241c28, 0x6c6450, 0xe08030, ('L', 0xb4744c)),
        CreateLook(0xf0c098, 0x8c6440, 0x44505c, 0x3c90c8),
    ];

    protected override string[] Head { get; } =
    [
        "....HHHHHH....",
        "..HHHiiHHHHH..",
        ".HHiHHHHHHHHH.",
        ".HHHhHHHHhHHH.",
        "BBBBBBBBBBBBB.",
        "bHHSLLLLLLLH..",
        "BHHSLELLELLHH.",
        "bHHSLELLELLHH.",
        "BHDSSLLLLLLhH.",
        ".HHDSLLmmLLHH.",
        "BHhHSSLLLL.H..",
    ];

    protected override Point Mouth => new(7, -2);

    protected override bool SwingsArms => false;

    protected override Color TrousersColor => Canvas.Hex(0x5c6448);

    public override void Draw(
        Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame = int.MaxValue)
    {
        if (state == AgentState.Error)
        {
            DrawFiring(canvas, x, desk, frame % FramesPerBurst);
        }
        else if (state == AgentState.Idle)
        {
            DrawSharpening(canvas, x, desk, frame);
        }
        else if (state == AgentState.Sleeping && StartleAt(x, desk, frame, poseFrame) is { } startle)
        {
            DrawStartled(canvas, x, desk, startle);
        }
        else
        {
            base.Draw(canvas, x, desk, state, frame, poseFrame);
        }
    }

    /// <summary>O monitor treme a cada tiro.</summary>
    public override int MonitorShift(AgentState state, int frame) =>
        state == AgentState.Error && IsShooting(frame % FramesPerBurst) ? 1 : 0;

    /// <summary>Só o ronco, que para durante o susto; os tiros acompanham a pose.</summary>
    public override void DrawEffect(Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame)
    {
        if (state == AgentState.Sleeping && StartleAt(x, desk, frame, poseFrame) is null)
        {
            base.DrawEffect(canvas, x, desk, state, frame, poseFrame);
        }
    }

    public override void DrawStanding(Canvas canvas, int x, int floor, int step, int frame)
    {
        base.DrawStanding(canvas, x, floor, step, frame);
        DrawGun(canvas, x + 1, floor - LegLength - 5);
    }

    /// <summary>Emerge coberto de lama, que escorre até deixá-lo limpo; na saída, o inverso.</summary>
    public override void DrawAppearing(Canvas canvas, Canvas person, int x, int desk, double shown)
    {
        // A lama escorre da cabeça para baixo, em filetes desiguais.
        var clean = (shown - 0.6) / 0.33 * 27;
        for (var i = 0; i < person.Pixels.Length; i++)
        {
            var (row, column) = Math.DivRem(i, person.Width);
            var color = person.Pixels[i];
            if (color.A > 0 && row - (person.Height - 22) + (column * 7 % 5) >= clean)
            {
                var light = (color.R + color.G + color.B) / 3;
                person.Set(column, row, Mud[light < 70 ? 0 : light < 150 ? 1 : 2]);
            }
        }

        // Sai da lama antes de ela terminar de escorrer.
        base.DrawAppearing(canvas, person, x, desk, Math.Min(1, shown / 0.65));

        // A poça à frente dele cresce no começo e some no fim.
        var size = Math.Clamp(Math.Min(shown / 0.2, (1 - shown) / 0.15), 0, 1);
        var center = x + 13;
        for (var row = 0; row < 3; row++)
        {
            var half = (int)Math.Round(size * (10 - (row * 2)));
            canvas.Rect(center - half, desk - 1 - row, half * 2, 1, Mud[row == 2 ? 2 : 1]);
        }

        if (size >= 1)
        {
            var bubble = (int)(shown * 12);
            canvas.Rect(center - 9 + (bubble * 5 % 16), desk - 5, 2, 2, Mud[2]);
            canvas.Set(center - 8 + (bubble * 11 % 17), desk - 7 - (bubble % 3), Mud[1]);
        }
    }

    protected override Color ArmColor(int segment) => Skin;

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        // Ombros de fora e o cinto de munição atravessado.
        canvas.Rect(x + 1, desk - 4, 2, 4, Skin);
        canvas.Rect(x + 11, desk - 4, 2, 4, Skin);
        canvas.Rect(x + 2, desk - 5, 2, 1, Skin);
        canvas.Rect(x + 10, desk - 5, 2, 1, Skin);
        for (var i = 0; i < 5; i++)
        {
            canvas.Rect(x + 3 + (i * 2) - (i / 4), desk - 5 + i, 2, 1, i % 2 == 0 ? Brass : Canvas.Scale(Brass, 0.7));
        }
    }

    private static bool IsShooting(int phase) => phase < ShotsPerBurst * 2 && phase % 2 == 0;

    /// <summary>Em que quadro do susto a pessoa está, ou nulo se dorme. A posição afasta os lugares entre si.</summary>
    private static int? StartleAt(int x, int desk, int frame, int poseFrame)
    {
        var phase = (frame + (x * 5) + (desk * 41)) % FramesPerNap;
        return phase < StartleFrames && poseFrame - phase >= SleepBeforeStartle ? phase : null;
    }

    private static Look CreateLook(
        int skin, int hair, int shirt, int band, params ReadOnlySpan<(char Key, int Color)> extras)
    {
        var look = new Look(skin, hair, shirt, extras);
        look.Palette['B'] = Canvas.Hex(band);
        look.Palette['b'] = Canvas.Scale(Canvas.Hex(band), 0.7);
        return look;
    }

    private void DrawGun(Canvas canvas, int x, int y)
    {
        canvas.Map(x, y, Gun, GunShape);
        DrawArm(canvas, true, (x, y + 2), (x + 2, y + 4), (x + 4, y + 3));
        DrawArm(canvas, true, (x + 10, y + 4), (x + 9, y + 3));
    }

    private void DrawFiring(Canvas canvas, int x, int desk, int phase)
    {
        var shooting = IsShooting(phase);
        var burst = phase < ShotsPerBurst * 2;
        var monitor = x + 17 + (shooting ? 1 : 0);
        foreach (var (column, up) in Holes.Take(Math.Min(ShotsPerBurst, (phase / 2) + 1)))
        {
            canvas.Rect(monitor + column, desk - up, 2, 2, Canvas.Hex(0x1a1622));
            canvas.Set(monitor + column - 1, desk - up - 1, Canvas.Hex(0xc8ccd8));
            canvas.Set(monitor + column + 2, desk - up + 1, Canvas.Hex(0xc8ccd8));
        }

        var recoil = shooting ? 1 : 0;
        DrawTorso(canvas, x, desk);
        DrawHead(canvas, x - recoil, desk - 5, closed: false);
        if (burst)
        {
            canvas.Rect(x - recoil + Mouth.X, desk - 5 + HeadDrop + Mouth.Y, 3, 2, MouthInside);
        }

        DrawGun(canvas, x + 1 - recoil, desk - 6);
        var muzzle = (X: x + 16 - recoil, Y: desk - 4);
        if (shooting)
        {
            canvas.Map(muzzle.X, muzzle.Y - 2, Flash, "#..#", ".##.", "####", ".##.", "#..#");
            canvas.Rect(muzzle.X, muzzle.Y, 2, 1, Color.White);
        }
        else if (burst)
        {
            // Cápsulas saltando entre o rosto e o monitor.
            canvas.Rect(x + 13, desk - 10, 2, 1, Brass);
            canvas.Rect(x + 15, desk - 13, 1, 2, Brass);
        }
        else
        {
            var rise = phase - (ShotsPerBurst * 2);
            canvas.Rect(muzzle.X - 1, muzzle.Y - 2 - rise, 1, 2, Canvas.Hex(0x8c8a98));
            canvas.Set(muzzle.X - (rise % 2 * 2), muzzle.Y - 4 - rise, Canvas.Hex(0x6c6a7c));
        }
    }

    private void DrawStartled(Canvas canvas, int x, int desk, int phase)
    {
        // Salta, olha para trás, olha para a frente e se acalma.
        var jump = phase < 2 ? 2 : phase < 11 ? 1 : 0;
        var neck = desk - 5 - jump;
        DrawTorso(canvas, x, desk);
        canvas.Rect(x + 4, desk - 6 - jump, 6, jump, Skin);
        DrawHead(canvas, x, neck, closed: false);
        var top = neck + HeadDrop - Head.Length;
        var look = phase is >= 3 and < 7 ? 0 : 1;
        foreach (var eye in new[] { 5, 8 })
        {
            canvas.Rect(x + eye, top + 7, 2, 2, Color.White);
            canvas.Rect(x + eye + look, top + 7 + (phase / 11), 1, 2 - (phase / 11), Canvas.Hex(0x1c1426));
        }

        if (phase < 11)
        {
            canvas.Rect(x + Mouth.X, neck + HeadDrop + Mouth.Y, 2, 2, MouthInside);
        }

        var hand = desk - 9 + (phase >= 11 ? 3 : 0);
        DrawKnife(canvas, x + 14, hand);
        DrawArm(canvas, true, (x + 11, desk - 4), (x + 13, desk - 4), (x + 14, hand));
        DrawArm(canvas, true, (x + 1, desk - 4), (x, desk - 2), (x + 4, desk - 2));
    }

    /// <summary>Faca em pé, com a mão no cabo em <paramref name="y"/>.</summary>
    private static void DrawKnife(Canvas canvas, int x, int y)
    {
        canvas.Rect(x, y + 1, 2, 2, Handle);
        canvas.Rect(x - 1, y - 1, 4, 1, Brass);
        canvas.Rect(x, y - 6, 2, 5, Blade);
        canvas.Rect(x + 1, y - 7, 1, 6, Canvas.Scale(Blade, 0.75));
    }

    private void DrawSharpening(Canvas canvas, int x, int desk, int frame)
    {
        var stroke = (frame / 2 % 4) switch { 0 => 0, 2 => 4, _ => 2 };
        DrawTorso(canvas, x, desk);
        DrawHead(canvas, x, desk - 5, closed: frame % 24 == 0);
        canvas.Rect(x + 3, desk - 3, 3, 2, Handle);
        canvas.Rect(x + 6, desk - 4, 1, 4, Brass);
        canvas.Rect(x + 7, desk - 3, 8, 1, Blade);
        canvas.Rect(x + 7, desk - 2, 7, 1, Canvas.Scale(Blade, 0.75));
        DrawArm(canvas, true, (x + 1, desk - 4), (x + 1, desk - 2), (x + 3, desk - 3));

        // A pedra corre pela lâmina e solta uma fagulha na ponta.
        canvas.Rect(x + 8 + stroke, desk - 4, 4, 1, Canvas.Hex(0x9894a8));
        DrawArm(canvas, true, (x + 11, desk - 5), (x + 13, desk - 7), (x + 9 + stroke, desk - 6));
        if (stroke == 4)
        {
            canvas.Set(x + 15, desk - 6, Flash);
        }
    }
}
