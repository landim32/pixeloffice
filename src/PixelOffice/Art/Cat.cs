using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

internal enum CatPose
{
    Sitting,
    Walking,
    Jumping,
    Sleeping,
    Petted,
    Startled,
}

/// <summary>Um ponto sobre as mesas.</summary>
/// <param name="X">Meio do gato, em pixels a partir da ponta esquerda da mesa.</param>
internal readonly record struct CatSpot(int Row, int Column, double X)
{
    /// <summary>O gabinete é encostado na primeira mesa da última fileira, na mesma altura.</summary>
    public const double CabinetX = -6;

    public bool IsOnCabinet => X < 0;
}

/// <summary>O gato em um instante.</summary>
/// <param name="To">Onde o pulo termina; igual a <paramref name="From"/> quando não está pulando.</param>
/// <param name="Progress">Andamento do pulo ou do susto, de 0 a 1.</param>
internal readonly record struct Cat(CatPose Pose, CatSpot From, CatSpot To, double Progress, bool FacesLeft)
{
    /// <summary>Lado da imagem do gato, com folga para o gorro e o rabo.</summary>
    public const int PictureSize = 21;

    // O gato tem 11 pixels de largura e fica no meio da imagem.
    private const int Left = 5;
    private const int Floor = PictureSize;

    private static readonly Color Fur = Canvas.Hex(0xde8c3e);
    private static readonly Color Stripe = Canvas.Hex(0xa8602a);

    private static readonly Dictionary<char, Color> Palette = new()
    {
        ['o'] = Fur,
        ['s'] = Stripe,
        ['c'] = Canvas.Hex(0xfae2be),
        ['e'] = Canvas.Hex(0x1c1426),
        ['w'] = Color.White,
    };

    /// <summary>Do pelo ainda liso, 0, ao arrepiado, alternando 2 e 3 para tremer.</summary>
    public int BristlingStage => Progress switch
    {
        < 0.2 => 0,
        < 0.4 => 1,
        _ => (int)(Progress * 10) % 2 == 0 ? 2 : 3,
    };

    /// <summary>Desenha o gato virado para a direita, com as patas na borda de baixo da imagem.</summary>
    /// <param name="step">Passo da caminhada, de 0 a 3.</param>
    /// <returns>Canto esquerdo do alto da cabeça.</returns>
    public Point Draw(Canvas canvas, int frame, int step)
    {
        switch (Pose)
        {
            case CatPose.Walking:
                canvas.Map(
                    Left, Floor - 8, Palette,
                    "s.....o...o",
                    "s.....ooooo",
                    "s.....oeoeo",
                    ".oosososcco",
                    ".oososooooo",
                    ".oooooooo..",
                    step switch { 0 => "oo.s..s.oo.", 2 => ".soo..oos..", _ => ".oos..oos.." },
                    step switch { 0 => "o...ss...o.", 2 => "s..o..o..s.", _ => ".o.s..o.s.." });
                return new Point(Left + 6, Floor - 7);
            case CatPose.Jumping:
                canvas.Map(
                    Left, Floor - 7, Palette,
                    "......o...o",
                    "s.....ooooo",
                    "ss....oeoeo",
                    ".soososscco",
                    "..ososooooo",
                    ".oooooo..oo",
                    "oo.........");
                return new Point(Left + 6, Floor - 6);
            case CatPose.Startled:
                return DrawBristling(canvas);
            default:
                return DrawLying(canvas, frame);
        }
    }

    /// <summary>Arregala os olhos, arrepia-se do rabo às costas e treme até sair correndo.</summary>
    private Point DrawBristling(Canvas canvas)
    {
        var rows = BristlingStage switch
        {
            0 => new[]
            {
                "..s....o...o.",
                "..s....ooooo.",
                "..s....owowo.",
                "..s....oeoeo.",
                "..oososoocco.",
                "..oososooooo.",
                "..oooooooo...",
                "..oo...oo....",
                "..oo...oo....",
            },
            1 =>
            [
                ".s.....o...o.",
                "sss..s.ooooo.",
                "ssso.s.owowo.",
                ".ssososoeoeo.",
                "..osososocco.",
                "..ooooooooeo.",
                "..oooooooo...",
                "..oo...oo....",
                "..oo...oo....",
                "..oo...oo....",
            ],
            2 =>
            [
                "s.s..........",
                "sss.s.so...o.",
                "ssss.sosooooo",
                "sssososowowo.",
                ".ssososoeoeos",
                "s.osososocco.",
                "..oooooooeeo.",
                ".soooooooo.s.",
                "..oo...oo....",
                "..oo...oo....",
                "..oo...oo....",
            ],
            _ =>
            [
                ".s.s.........",
                "ssss.s.o...o.",
                ".sss.sssoooo.",
                "ssssososowowo",
                "s.sososoeoeo.",
                "..osososoccos",
                ".soooooooeeo.",
                "..oooooooos..",
                "..oo...oo....",
                "..oo...oo....",
                "..oo...oo....",
            ],
        };
        canvas.Map(Left - 1, Floor - rows.Length, Palette, rows);
        return new Point(Left + 6, Floor - rows.Length + (BristlingStage < 2 ? 1 : 2));
    }

    private Point DrawLying(Canvas canvas, int frame)
    {
        // Acordado, o gato levanta a cabeça; ele só abre os olhos se não estiver recebendo carinho.
        var awake = Pose != CatPose.Sleeping;
        var x = Left + 1;
        var head = awake ? Floor - 1 : Floor + 1;
        var breath = !awake && frame % 18 >= 9 ? 1 : 0;
        canvas.Rect(x + 1, Floor - 4 + breath, 6, 4 - breath, Fur);
        canvas.Rect(x, Floor - 3, 8, 3, Fur);
        canvas.Rect(x - 1, Floor - 1, 3, 1, Stripe);
        canvas.Rect(x + 2, Floor - 4 + breath, 1, 2, Stripe);
        canvas.Rect(x + 4, Floor - 4 + breath, 1, 2, Stripe);
        canvas.Rect(x + 5, head - 5, 5, 4, Fur);
        canvas.Set(x + 5, head - 6, Fur);
        canvas.Set(x + 9, head - 6, Fur);
        canvas.Rect(x + 7, head - 2, 2, 1, Palette['c']);
        var eye = Pose == CatPose.Sitting ? Palette['e'] : Stripe;
        canvas.Set(x + 6, head - 4, eye);
        canvas.Set(x + 8, head - 4, eye);
        return new Point(x + 5, head - 5);
    }
}
