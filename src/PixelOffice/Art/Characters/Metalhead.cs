using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art.Characters;

/// <summary>
/// Metaleiro cabeludo, de colete com tachas. Bate cabeça ao entrar e sair, bate com a guitarra no monitor
/// quando dá erro e, em vez de dormir, ouve música.
/// </summary>
internal sealed class Metalhead(Look look) : Character(look)
{
    // Erguer, descer, bater duas vezes a vista e recuar: um golpe por segundo.
    private const int FramesPerStrike = 6;

    // Pegar o fone na mesa, levantá-lo e encaixá-lo na cabeça.
    private const int FramesToPutOnHeadphones = 9;

    private static readonly Color Stud = Canvas.Hex(0xd8dce8);
    private static readonly Color Spark = Canvas.Hex(0xffe678);

    private static readonly Dictionary<char, Color> Guitar = new()
    {
        ['r'] = Canvas.Hex(0xe03a34), ['d'] = Canvas.Hex(0xa02428), ['w'] = Canvas.Hex(0xf4f4fc),
        ['n'] = Canvas.Hex(0xc89058), ['k'] = Canvas.Hex(0xf4c84c),
    };

    private static readonly Dictionary<char, Color> Headphones = new()
    {
        ['b'] = Canvas.Hex(0xc4c8d8), ['C'] = Canvas.Hex(0x3cc4b4), ['c'] = Canvas.Hex(0x267c78),
    };

    // Escuras o bastante para não atrapalhar os nomes da fileira de trás, escritos por cima.
    private static readonly Color[] Notes = [Canvas.Hex(0x2e8c84), Canvas.Hex(0x9458b0)];

    public static Look[] Looks { get; } =
    [
        CreateLook(0xf0b890, 0xd8a040, 0x4a6a9c),
        CreateLook(0x9a5e3a, 0x584a70, 0x8c3444, ('L', 0xc6885a)),
        CreateLook(0xf4c4a4, 0xa8442c, 0x5c7048),
    ];

    protected override string[] Head { get; } =
    [
        "....HHHHHH....",
        "..HHHiiHHHHH..",
        ".HHiHHHHHHHHH.",
        ".BBBBBBBBBBBB.",
        "bbHSLLLLLLLH..",
        "bHHSLELLELLH..",
        ".HHSLELLELLHH.",
        ".HHSSLLLLLLHH.",
        ".HhSSHmmHLSHH.",
        ".HhHSHHHHShH..",
        ".HHhHSHHSH.h..",
        ".HHhH.........",
        ".hHhh.........",
        "..HhH.........",
        "..h.h.........",
    ];

    protected override Point Mouth => new(6, -6);

    protected override int HeadDrop => 3;

    protected override bool ShortSleeves => true;

    public override void Draw(
        Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame = int.MaxValue)
    {
        switch (state)
        {
            case AgentState.Error:
                DrawStrike(canvas, x, desk, frame % FramesPerStrike);
                break;
            case AgentState.Sleeping:
                DrawListening(canvas, x, desk, frame, poseFrame);
                break;
            case AgentState.Idle:
                DrawPlaying(canvas, x, desk, frame);
                break;
            default:
                base.Draw(canvas, x, desk, state, frame, poseFrame);
                break;
        }
    }

    /// <summary>O monitor salta quando é atingido.</summary>
    public override int MonitorShift(AgentState state, int frame) =>
        state != AgentState.Error ? 0 : (frame % FramesPerStrike) switch { 3 => 1, 4 => -1, _ => 0 };

    /// <summary>As faíscas e as notas acompanham a pose; não há susto nem ronco.</summary>
    public override void DrawEffect(Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame)
    {
    }

    protected override void DrawMovingHead(Canvas canvas, int x, int chin, int frame)
    {
        switch (frame % 4)
        {
            case 0:
                DrawHead(canvas, x - 1, chin, closed: false);
                break;
            case 2:
                // Cabeça baixa, com o cabelo jogado para a frente.
                canvas.Map(
                    x, chin - 9, Palette,
                    "....HHHHHH.......",
                    "..HHHiiHHHHH.....",
                    ".HHiHHHHHHHHHH...",
                    ".HHHHHBBBBBBHHH..",
                    ".hHHBBBBbHHHHiHH.",
                    "..hHbbSSLHHHHHHH.",
                    "...hHHSSLHhHHhHH.",
                    "....hHHSSHhHHhHH.",
                    "......hhHHhHHhHh.",
                    "........HHhHh.H..",
                    "........hH.H..h..",
                    ".........h.h.....");
                break;
            default:
                DrawHead(canvas, x + 2, chin + 2, closed: true);
                break;
        }
    }

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        // Colete aberto sobre a camiseta preta, com um raio na estampa.
        canvas.Rect(x + 1, desk - 4, 3, 4, Palette['V']);
        canvas.Rect(x + 2, desk - 5, 2, 1, Palette['V']);
        canvas.Rect(x + 10, desk - 4, 3, 4, Palette['V']);
        canvas.Rect(x + 10, desk - 5, 2, 1, Palette['V']);
        canvas.Rect(x + 1, desk - 4, 1, 4, Palette['v']);
        canvas.Rect(x + 12, desk - 4, 1, 4, Palette['v']);
        canvas.Map(x + 6, desk - 4, Stud, ".#", "##", "#.");
        foreach (var (column, up) in new[] { (3, 4), (3, 2), (10, 4), (10, 2) })
        {
            canvas.Set(x + column, desk - up, Stud);
        }
    }

    private static Look CreateLook(
        int skin, int hair, int vest, params ReadOnlySpan<(char Key, int Color)> extras)
    {
        var look = new Look(skin, hair, 0x34303e, extras);
        look.Palette['B'] = Canvas.Hex(0xc83438);
        look.Palette['b'] = Canvas.Hex(0x8c2430);
        look.Palette['V'] = Canvas.Hex(vest);
        look.Palette['v'] = Canvas.Scale(Canvas.Hex(vest), 0.72);
        return look;
    }

    private void DrawPlaying(Canvas canvas, int x, int desk, int frame)
    {
        DrawTorso(canvas, x, desk);
        DrawHead(canvas, x, desk - 5 + (frame / 3 % 2), closed: frame % 24 == 0);
        canvas.Map(
            x - 2, desk - 7, Guitar,
            "................kk",
            "rrr...........nnkk",
            ".rrrr......nnn....",
            "..rrrrr.nnn.......",
            "..rrwwrrn.........",
            ".rrrrrr...........",
            "dddd..............");

        // Uma mão nas cordas e a outra correndo o braço da guitarra.
        DrawArm(canvas, true, (x, desk - 5), (x + 3, desk - 4 + (frame % 2)));
        DrawArm(canvas, true, (x + 11, desk - 3), (x + 12, desk - 3), (x + 10 + (frame / 4 % 2 * 2), desk - 5));
    }

    private void DrawStrike(Canvas canvas, int x, int desk, int phase)
    {
        var raised = phase is 0 or 1 or 5;
        if (raised)
        {
            canvas.Map(
                x - 5, desk - 24, Guitar,
                "rrr...............",
                ".rrrr.............",
                "...rrrr...........",
                "....rrwrnnnnnnnnkk",
                "...rrrr...........",
                ".rrrr.............",
                "ddd...............");
        }

        var lean = phase switch { 2 => 1, 3 or 4 => 2, _ => 0 };
        DrawTorso(canvas, x, desk);
        DrawHead(canvas, x + lean, desk - 5, closed: false);
        var (mouthX, mouthY) = (x + lean + Mouth.X, desk - 5 + HeadDrop + Mouth.Y);
        canvas.Rect(mouthX, mouthY, 2, 2, MouthInside);
        if (raised)
        {
            DrawArm(canvas, true, (x + 1, desk - 5), (x - 2, desk - 10), (x + 3, desk - 20));
            DrawArm(canvas, true, (x + 11, desk - 5), (x + 13, desk - 11), (x + 9, desk - 20));
        }
        else if (phase == 2)
        {
            canvas.Map(
                x + 10, desk - 23, Guitar,
                "r.....r", "rr...rr", "rrr.rrd", ".rrwrd.", "..rrd..", "...n...", "...n...", "...n...", "...n...", "...k...");
            DrawArm(canvas, true, (x + 1, desk - 4), (x + 5, desk - 8), (x + 11, desk - 13));
            DrawArm(canvas, true, (x + 11, desk - 5), (x + 14, desk - 9), (x + 13, desk - 15));
        }
        else
        {
            canvas.Map(
                x + 10, desk - 11, Guitar,
                "............rrr",
                "..........rrrr.",
                "........rrrr...",
                "kknnnnnrwrr....",
                "........rrrr...",
                "..........rrrr.",
                "............ddd");
            DrawArm(canvas, true, (x + 1, desk - 4), (x + 5, desk - 4), (x + 11, desk - 8));
            DrawArm(canvas, true, (x + 11, desk - 4), (x + 13, desk - 5), (x + 15, desk - 8));
            DrawSparks(canvas, x + 17, desk, spread: phase - 3);
        }
    }

    private static void DrawSparks(Canvas canvas, int x, int desk, int spread)
    {
        foreach (var (column, up, toX, toY) in new[]
        {
            (0, 12, -1, 1), (10, 10, 1, 1), (11, 7, 1, 0), (10, 4, 1, -1), (1, 4, -1, -1), (6, 11, 0, 1),
        })
        {
            var (left, top) = (x + column + (toX * spread * 2), desk - up - (toY * spread * 2));
            canvas.Set(left, top, Color.White);
            canvas.Set(left + (toX == 0 ? 1 : toX), top - toY, Spark);
        }
    }

    /// <summary>Quem ouvia música continua de fone.</summary>
    protected override void DrawPettingHead(Canvas canvas, int x, int chin, AgentState state, int frame)
    {
        base.DrawPettingHead(canvas, x, chin, state, frame);
        if (state == AgentState.Sleeping)
        {
            DrawHeadphones(canvas, x, chin + HeadDrop - Head.Length);
        }
    }

    private static void DrawHeadphones(Canvas canvas, int x, int top) =>
        canvas.Map(
            x, top, Headphones,
            "...bbbbbbb....",
            ".bb.......bb..",
            ".b.........b..",
            ".b.........b..",
            ".b.........b..",
            "CCc.......CCc.",
            "CCc.......CCc.",
            "CCc.......CCc.",
            "CCc.......CCc.");

    private void DrawListening(Canvas canvas, int x, int desk, int frame, int poseFrame)
    {
        // Fones ainda nas mãos: em frente ao peito, acima da cabeça e quase encaixados.
        var isOn = poseFrame >= FramesToPutOnHeadphones;
        var lift = isOn ? 0 : (poseFrame / 3) switch { 0 => -8, 1 => 6, _ => 2 };
        var nod = isOn && frame / 3 % 2 == 1 ? 1 : 0;
        var neck = desk - 5 + nod;
        DrawTorso(canvas, x, desk);
        DrawHead(canvas, x, neck, closed: isOn);
        var top = neck + HeadDrop - Head.Length - lift;
        DrawHeadphones(canvas, x, top);
        if (!isOn)
        {
            DrawArm(canvas, true, (x + 1, desk - 5), (x - 2, desk - 6), (x - 1, top + 7));
            DrawArm(canvas, true, (x + 11, desk - 5), (x + 13, desk - 6), (x + 12, top + 7));
            return;
        }

        DrawRestingArm(canvas, x, desk);

        // A outra mão marca o tempo na mesa.
        DrawArm(canvas, true, (x + 11, desk - 4), (x + 13, desk - 3), (x + 14, desk - 2 - nod));
        for (var i = 0; i < Notes.Length; i++)
        {
            // Cada nota sobe devagar, balançando, e recomeça embaixo.
            var rise = (frame + (i * 9)) % 18 / 3;
            var (left, y) = (x + 15 + (i * 8) + (rise / 2 % 2), desk - 18 - rise);
            if (i == 0)
            {
                canvas.Map(left, y, Notes[i], "..##", "..#.", "..#.", "###.", "###.");
            }
            else
            {
                canvas.Map(left, y, Notes[i], "######", "#....#", "#....#", "##..##", "##..##");
            }
        }
    }
}
