using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Characters;

/// <summary>Gamer de cabelo rosa, com fones de gatinho.</summary>
internal sealed class PinkGamer(Look look) : Character(look)
{
    public static Look[] Looks { get; } =
    [
        new(
            0xfcccaa, 0xec42a6, 0x342a3e,
            ('K', 0x1c1426), ('W', 0xb4e0ff), ('P', 0xffb2d6), ('p', 0xfae6f0)),
        new(
            0xb87848, 0x3cb8d8, 0x5c3264,
            ('K', 0x1c1426), ('W', 0xb4e0ff), ('P', 0xffb2d6), ('p', 0xfae6f0), ('L', 0xdca070)),
        new(
            0x945a38, 0x9a5ce8, 0x2c5848,
            ('K', 0x1c1426), ('W', 0xb4e0ff), ('P', 0xffb2d6), ('p', 0xfae6f0), ('L', 0xc08458)),
    ];

    protected override string[] Head { get; } =
    [
        "..P.....P.....",
        "..PP...PPP....",
        "..PPPPPPPPP...",
        ".PPHHHHHHHHH..",
        ".PHHiHHHHHHHH.",
        ".PHHHHHiHLHHH.",
        "PPPHHLHLLLLHH.",
        "PpPKWWWKWWWH.",
        "PpPSWEWLWEWH.",
        "PPPSLLLLLLLH..",
        ".HHSSLLLLL.h..",
        ".HHhSLmmLL....",
        ".hH.SSSSS.....",
        "..h...........",
    ];

    protected override char Eyelid => 'W';

    protected override int HeadDrop => 1;

    protected override void DrawTorso(Canvas canvas, int x, int desk)
    {
        base.DrawTorso(canvas, x, desk);
        canvas.Rect(x + 1, desk - 4, 2, 4, Skin);
        canvas.Rect(x + 11, desk - 4, 2, 4, Skin);
    }

    protected override Color ArmColor(int segment) => Skin;

    protected override void DrawArm(Canvas canvas, bool hand, params ReadOnlySpan<(int X, int Y)> points)
    {
        base.DrawArm(canvas, hand, points);
        if (hand)
        {
            // Pulseira perto da mão.
            var (from, to) = (points[^2], points[^1]);
            var flat = Math.Abs(to.X - from.X) > Math.Abs(to.Y - from.Y);
            var x = from.X + (int)Math.Round((to.X - from.X) * 0.72);
            var y = from.Y + (int)Math.Round((to.Y - from.Y) * 0.72);
            canvas.Rect(x, y, flat ? 1 : 2, flat ? 2 : 1, Canvas.Hex(0x1c1426));
        }
    }

    protected override void DrawPastime(Canvas canvas, int x, int desk, int frame)
    {
        var lift = LiftAt(frame);
        for (var noodle = 0; noodle < 3; noodle++)
        {
            canvas.Rect(x + 8 + noodle, desk - 7 - lift, 1, 4 + lift, Canvas.Hex(noodle % 2 == 0 ? 0xffdc60 : 0xd89a30));
        }

        canvas.Rect(x + 7, desk - 4, 6, 1, Canvas.Hex(0xf4ece6));
        canvas.Rect(x + 7, desk - 3, 6, 1, Canvas.Hex(0xe23e48));
        canvas.Rect(x + 8, desk - 2, 4, 2, Canvas.Hex(0xf4ece6));
        DrawArm(canvas, true, (x + 12, desk - 4), (x + 13, desk - 5), (x + 12, desk - 7 - lift));
        canvas.Rect(x + 8, desk - 8 - lift, 4, 1, Canvas.Hex(0xd6a060));
    }
}
