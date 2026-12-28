using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>Fogos de uma saída: três foguetes que sobem do lugar e estouram no alto da parede.</summary>
internal static class Fireworks
{
    /// <summary>Segundos do primeiro foguete até o último estouro se apagar.</summary>
    public const double Duration = LastDelay + SecondsToRise + SecondsToBurst;

    private const double LastDelay = 1.0;
    private const double SecondsToRise = 0.8;
    private const double SecondsToBurst = 1.4;

    private const int Radius = 14;
    private const double InnerRing = 0.5;
    private const int OuterRays = 16;
    private const int InnerRays = 8;
    private const int OuterStreak = 5;
    private const int InnerStreak = 3;
    private const int RocketTrail = 6;

    // Parte do estouro em que ele fica com a força toda, antes de se apagar aos poucos.
    private const double FullStrength = 0.6;
    private const double Fall = 2;

    private static readonly Color Spark = Canvas.Hex(0xfff4d0);
    private static readonly Color Gold = Canvas.Hex(0xffd04c);
    private static readonly Color Pink = Canvas.Hex(0xff6ab0);
    private static readonly Color Cyan = Canvas.Hex(0x5ce0f8);
    private static readonly Color Green = Canvas.Hex(0x78ec7c);
    private static readonly Color Violet = Canvas.Hex(0xb484ff);

    // O anel interno contrasta com o externo.
    private static readonly (Color Outer, Color Inner)[] Colors =
        [(Gold, Cyan), (Pink, Color.White), (Cyan, Pink), (Green, Violet), (Violet, Gold)];

    // Atraso, desvio para o lado e altura do estouro de cada foguete.
    private static readonly (double Delay, int Shift, int Top)[] Rockets =
        [(0, -26, 13), (LastDelay / 2, 26, 11), (LastDelay, 0, 14)];

    /// <param name="seat">Canto esquerdo do lugar e altura da mesa.</param>
    /// <param name="palette">Varia as cores de um lugar para outro.</param>
    /// <param name="seconds">Segundos desde o início da saída.</param>
    public static void Draw(Canvas canvas, Point seat, int palette, double seconds)
    {
        var startX = seat.X + 13;
        for (var i = 0; i < Rockets.Length; i++)
        {
            var (delay, shift, top) = Rockets[i];

            // Longe das laterais, para o estouro não ser cortado.
            var x = Math.Clamp(startX + shift, Radius + 1, canvas.Width - Radius - 2);
            var time = seconds - delay;
            if (time is >= 0 and < SecondsToRise)
            {
                DrawRocket(canvas, new Point(startX, seat.Y), new Point(x, top), time / SecondsToRise);
            }
            else if (time is >= SecondsToRise and < SecondsToRise + SecondsToBurst)
            {
                var progress = (time - SecondsToRise) / SecondsToBurst;
                DrawBurst(canvas, x, top, Colors[(palette + i) % Colors.Length], progress);
            }
        }
    }

    private static void DrawRocket(Canvas canvas, Point from, Point to, double progress)
    {
        // Sobe cada vez mais devagar.
        var risen = 1 - Math.Pow(1 - progress, 2);
        var x = (int)Math.Round(from.X + ((to.X - from.X) * risen));
        var y = (int)Math.Round(from.Y + ((to.Y - from.Y) * risen));
        canvas.Light(x, y, 1, Spark, 1);
        canvas.Light(x, y + 1, 1, Spark, 1);
        for (var i = 0; i < RocketTrail; i++)
        {
            canvas.Light(x, y + 2 + i, 1, Gold, 0.9 * (RocketTrail - i) / RocketTrail);
        }
    }

    /// <summary>Abre e se apaga uma vez só, sem clarão nem cintilação.</summary>
    private static void DrawBurst(Canvas canvas, int x, int y, (Color Outer, Color Inner) colors, double progress)
    {
        var radius = Radius * (1 - Math.Pow(1 - progress, 3));
        var strength = Math.Min(1, (1 - progress) / (1 - FullStrength));
        var middle = y + (Fall * progress * progress);
        DrawRing(canvas, x, middle, OuterRays, radius, OuterStreak, colors.Outer, strength);
        DrawRing(canvas, x, middle, InnerRays, radius * InnerRing, InnerStreak, colors.Inner, strength);
    }

    private static void DrawRing(
        Canvas canvas, int x, double y, int rays, double radius, int streak, Color color, double strength)
    {
        // Do fim do traço, mais fraco, até a ponta. No começo, só existe o que já saiu do centro.
        for (var behind = streak - 1; behind >= 0; behind--)
        {
            var distance = radius - behind;
            if (distance < 0)
            {
                continue;
            }

            for (var ray = 0; ray < rays; ray++)
            {
                var (sin, cos) = Math.SinCos(ray * Math.Tau / rays);
                canvas.Light(
                    (int)Math.Round(x + (cos * distance)), (int)Math.Round(y + (sin * distance)), 1, color,
                    strength * (1 - (behind * 0.2)));
            }
        }
    }
}
