using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>Confete de uma saída: cai balançando de cima do lugar, pousa na mesa e se apaga aos poucos.</summary>
internal static class Confetti
{
    /// <summary>Segundos do primeiro pedaço no ar até o último se apagar.</summary>
    public const double Duration = 3.0;

    private const int Pieces = 40;
    private const int Height = 21;

    // Os pedaços pousam no tampo, entre estas distâncias do canto do lugar, e balançam sem ir muito além.
    private const int FirstColumn = 1;
    private const int Columns = 33;
    private const double Sway = 2;

    private const double LastDelay = 1.1;
    private const double SecondsToFade = 0.4;

    private static readonly Color[] Colors =
    [
        Canvas.Hex(0xff5ca8), Canvas.Hex(0xffd23c), Canvas.Hex(0x3cd8d0),
        Canvas.Hex(0x7ce05c), Canvas.Hex(0xb07cff), Canvas.Hex(0xff8c3c),
    ];

    /// <param name="seat">Canto esquerdo do lugar e altura da mesa.</param>
    /// <param name="palette">Varia as cores de um lugar para outro.</param>
    /// <param name="seconds">Segundos desde o início da saída.</param>
    public static void Draw(Canvas canvas, Point seat, int palette, double seconds)
    {
        if (seconds >= Duration)
        {
            return;
        }

        for (var i = 0; i < Pieces; i++)
        {
            var delay = LastDelay * i / (Pieces - 1);
            var time = seconds - delay;
            if (time < 0)
            {
                continue;
            }

            var secondsToFall = 0.9 + (i * 3 % 7 * 0.06);
            var fallen = Math.Min(1, time / secondsToFall);
            var bottom = seat.Y + (i % 5 < 3 ? 0 : 1);
            var y = (int)Math.Round(bottom - (Height * (1 - fallen)));

            // O balanço diminui até o pouso. O multiplicador espalha os pedaços, para vizinhos não caírem juntos.
            var sway = Sway * (1 - fallen) * Math.Sin((time * 5) + i);
            var x = seat.X + FirstColumn + (i * 14 % Columns) + (int)Math.Round(sway);

            // Quem cai por último também some por último, sempre depois de pousar.
            var fadeStart = Duration - SecondsToFade - ((LastDelay - delay) * 0.15);
            var strength = Math.Clamp(1 - ((seconds - fadeStart) / SecondsToFade), 0, 1);
            var color = Colors[(palette + i) % Colors.Length];
            canvas.Light(x, y, i % 5 is 0 or 3 ? 2 : 1, color, strength);
            if (i % 5 == 1)
            {
                canvas.Light(x, y - 1, 1, color, strength);
            }
        }
    }
}
