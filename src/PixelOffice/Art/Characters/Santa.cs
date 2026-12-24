using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art.Characters;

/// <summary>
/// Papai Noel. Caminha com o saco de presentes, surge e some por magia quando é subagente e, em vez de
/// dormir, ri.
/// </summary>
internal sealed class Santa(Look look) : Character(look)
{
    private const int FramesPerLaugh = 4;

    private static readonly Color Fur = Canvas.Hex(0xf4f4fc);
    private static readonly Color Gold = Canvas.Hex(0xffd65a);

    // Escuras o bastante para não atrapalhar os nomes da fileira de trás, escritos por cima.
    private static readonly Color DarkRed = Canvas.Hex(0xc03c40);
    private static readonly Color DarkGreen = Canvas.Hex(0x3a8c50);

    private static readonly Color[] Magic = [Gold, Fur, Canvas.Hex(0xf0504c), Canvas.Hex(0x5cd878)];

    // Coluna, altura acima da mesa e momento de cada brilho, de 0 a 1.
    private static readonly (int X, int Up, double At)[] Sparkles =
    [
        (6, 3, 0.15), (15, 6, 0.2), (3, 9, 0.28), (18, 12, 0.32), (10, 5, 0.38), (5, 16, 0.42), (14, 18, 0.48),
        (19, 4, 0.52), (2, 5, 0.56), (11, 12, 0.6), (17, 17, 0.66), (4, 12, 0.7), (9, 19, 0.76), (19, 9, 0.82),
    ];

    private static readonly Dictionary<char, Color> Sack = new()
    {
        ['b'] = Canvas.Hex(0x9c6c40), ['d'] = Canvas.Hex(0x74492c), ['l'] = Canvas.Hex(0xba8850),
        ['y'] = Gold, ['g'] = Canvas.Hex(0x48a05c), ['r'] = Canvas.Hex(0xd23c40),
    };

    public static Look[] Looks { get; } =
    [
        CreateLook(0xf2b890, 0xc83238),
        CreateLook(0x9a5e3a, 0x2f7f4c, ('L', 0xc6885a)),
        CreateLook(0xf8d0b0, 0x3a62b0),
    ];

    protected override string[] Head { get; } =
    [
        ".....RRRR.....",
        "...RRRRRRRR...",
        "..RRrRRRRRR...",
        ".RRrWWWWWWWW..",
        ".RrWWWWWWWWW..",
        "WWW.SLLLLLL...",
        "WWWHSLELLEL...",
        "WW.HSLELLEL...",
        "...HSSLLNLL...",
        "...HHHWWWWH...",
        "..HHHHmmHHH...",
        "..HHHHHHHHH...",
        "..hHHHHHHHH...",
        "...hHHHHHH....",
        "....hHHHh.....",
        "......HH......",
    ];

    protected override Point Mouth => new(6, -5);

    protected override int HeadDrop => 3;

    protected override Color TrousersColor => Canvas.Scale(Shirt, 0.85);

    public override void Draw(
        Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame = int.MaxValue)
    {
        if (state is not (AgentState.Idle or AgentState.Sleeping))
        {
            base.Draw(canvas, x, desk, state, frame, poseFrame);
            return;
        }

        // O corpo sacode e a boca abre a cada risada, com as mãos na barriga.
        var laugh = frame % FramesPerLaugh < 2 ? 1 : 0;
        var neck = desk - 5 - laugh;
        DrawTorso(canvas, x, desk);
        DrawHead(canvas, x, neck, closed: false);
        if (laugh > 0)
        {
            canvas.Rect(x + Mouth.X, neck + HeadDrop + Mouth.Y, 3, 2, MouthInside);
        }

        DrawArm(canvas, true, (x, desk - 4), (x - 1, desk - 2), (x + 4, desk - 2 - laugh));
        DrawArm(canvas, true, (x + 12, desk - 4), (x + 13, desk - 2), (x + 8, desk - 2 - laugh));
    }

    public override void DrawStanding(Canvas canvas, int x, int floor, int step, int frame)
    {
        var top = floor - LegLength - 11 - (step % 2);
        canvas.Map(
            x - 6, top, Sack,
            "..yy.g...", "..yyrg...", "...dd....", "..bbbb...", ".bllbbb..", "bblbbbbb.", "blbbbbbb.", "bbbbbbbd.",
            "bbbbbbbd.", "dbbbbbdd.", ".dddddd..");
        base.DrawStanding(canvas, x, floor, step, frame);

        // A alça passa por cima do ombro.
        canvas.Rect(x + 2, top + 6, 2, 1, Sack['l']);
        canvas.Rect(x + 4, top + 7, 1, 2, Sack['l']);
    }

    /// <summary>Forma-se ponto a ponto, no lugar, em meio a brilhos que acendem uma vez cada.</summary>
    public override void DrawAppearing(Canvas canvas, Canvas person, int x, int desk, double shown)
    {
        for (var i = 0; i < person.Pixels.Length; i++)
        {
            var (row, column) = Math.DivRem(i, person.Width);
            var order = ((column * 7) + (row * 11) + (column * row % 5)) % 16 / 16.0;
            if (person.Pixels[i].A > 0 && order < (shown - 0.2) / 0.6)
            {
                canvas.Set(x + column, desk - person.Height + row, person.Pixels[i]);
            }
        }

        for (var i = 0; i < Sparkles.Length; i++)
        {
            var (column, up, at) = Sparkles[i];
            var age = Math.Abs(shown - at);
            if (age >= 0.14)
            {
                continue;
            }

            var (centerX, centerY) = (x + column, desk - up);
            var color = Magic[i % Magic.Length];
            if (age < 0.08)
            {
                canvas.Rect(centerX - 1, centerY, 3, 1, color);
                canvas.Rect(centerX, centerY - 1, 1, 3, color);
                color = Color.White;
            }

            canvas.Set(centerX, centerY, color);
        }
    }

    public override void DrawEffect(Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame)
    {
        if (state is not (AgentState.Idle or AgentState.Sleeping))
        {
            base.DrawEffect(canvas, x, desk, state, frame, poseFrame);
            return;
        }

        // Um "HO" por risada, até três, e uma pausa.
        var laughs = Math.Min(3, 1 + (frame / FramesPerLaugh % 4));
        for (var i = 0; i < laughs; i++)
        {
            canvas.Map(x + 14 + (i * 9), desk - 21, i % 2 == 0 ? DarkRed : DarkGreen, "#.#.###", "#.#.#.#", "###.#.#", "#.#.#.#", "#.#.###");
        }
    }

    protected override void DrawClothing(Canvas canvas, int x, int desk)
    {
        canvas.Rect(x + 6, desk - 6, 2, 6, Fur);
        canvas.Rect(x + 1, desk - 2, 12, 1, Canvas.Hex(0x1c1426));
        canvas.Rect(x + 6, desk - 2, 2, 1, Gold);
    }

    private static Look CreateLook(int skin, int suit, params ReadOnlySpan<(char Key, int Color)> extras)
    {
        var look = new Look(skin, 0xeeeef8, suit, extras);
        look.Palette['R'] = look.Shirt;
        look.Palette['r'] = Canvas.Scale(look.Shirt, 0.72);
        look.Palette['W'] = Fur;
        look.Palette['h'] = Canvas.Hex(0xc2c4dc);
        look.Palette['N'] = Canvas.Hex(0xd8685c);
        return look;
    }
}
