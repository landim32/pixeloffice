using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>Disco voador que desce, acende o feixe, puxa uma pessoa e vai embora por cima da cena.</summary>
/// <param name="center">Coluna do meio do disco.</param>
/// <param name="desk">Tampo da mesa sobre a qual ele para.</param>
/// <param name="progress">De 0 a 1, o quanto da abdução já passou.</param>
internal sealed class FlyingSaucer(int center, int desk, double progress)
{
    // Em que ponto da abdução cada etapa termina.
    private const double Arrived = 0.25;
    private const double BeamOn = 0.35;
    private const double Taken = 0.75;
    private const double BeamOff = 0.82;

    private const int HatchAboveDesk = 21;

    private static readonly Color Beam = Canvas.Hex(0xa8fff0);
    private static readonly Color[] Lights = [Canvas.Hex(0xffe678), Canvas.Hex(0xff6a78), Canvas.Hex(0x70f0a0)];

    private static readonly Dictionary<char, Color> Palette = new()
    {
        ['g'] = Canvas.Hex(0x7cc8e8),
        ['G'] = Canvas.Hex(0xc4f0ff),
        ['a'] = Canvas.Hex(0x70d868),
        ['e'] = Canvas.Hex(0x1a1622),
        ['m'] = Canvas.Hex(0xb8bace),
        ['M'] = Canvas.Hex(0xe4e6f2),
        ['d'] = Canvas.Hex(0x74768e),
    };

    private static readonly string[] Shape =
    [
        ".........gGGGgg.........",
        "........gGaaaagg........",
        "........gGeaeagg........",
        "........ggaaaagg........",
        ".....MMMMMMMMMMMMmm.....",
        "..MMMMMMmmmmmmmmmmmmmm..",
        "mmmmmmmmmmmmmmmmmmmmmmmm",
        "..dddddddddddddddddddd..",
        "......dddddddddddd......",
    ];

    /// <summary>Linha por onde a pessoa entra.</summary>
    public int Hatch => desk - HatchAboveDesk;

    /// <summary>De 0, onde a pessoa estava, a 1, dentro do disco.</summary>
    public double Lift => Smooth(Part(BeamOn, Taken));

    /// <summary>O feixe desce até a mesa e, no fim, recolhe-se.</summary>
    public void DrawBeam(Canvas canvas)
    {
        var length = progress < Taken ? Part(Arrived, BeamOn) : 1 - Part(Taken, BeamOff);
        for (var row = 0; row < length * HatchAboveDesk; row++)
        {
            var half = 6 + (row / 4);
            canvas.Light(center - half, Hatch + row, half * 2, Beam, 0.3);
            canvas.Light(center - half + 2, Hatch + row, (half * 2) - 4, Beam, 0.2);
        }
    }

    public void Draw(Canvas canvas, int frame)
    {
        var away = progress < Arrived ? 1 - Smooth(Part(0, Arrived)) : Smooth(Part(BeamOff, 1));
        var top = Hatch - Shape.Length - (int)Math.Round(away * Hatch);
        var left = center - (Shape[0].Length / 2);
        canvas.Map(left, top, Palette, Shape);
        for (var i = 0; i < 5; i++)
        {
            canvas.Rect(left + 3 + (i * 4), top + 6, 2, 1, Lights[(i + frame) % Lights.Length]);
        }
    }

    private static double Smooth(double value) => value * value * (3 - (2 * value));

    private double Part(double from, double to) => Math.Clamp((progress - from) / (to - from), 0, 1);
}
