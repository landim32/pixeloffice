using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art.Characters;

/// <summary>
/// Um funcionário do escritório. A classe base faz as poses; cada personagem define a aparência e o
/// que faz quando está ocioso. Nenhum deles conhece o lugar que ocupa.
/// </summary>
internal abstract class Character
{
    private static readonly Color Ink = Canvas.Hex(0x1c1426);
    private static readonly Color MouthInside = Canvas.Hex(0x5a1420);

    private readonly Dictionary<char, Color> _palette;
    private readonly Color _shade;

    protected Character(int skin, int hair, int shirt, params ReadOnlySpan<(char Key, int Color)> extras)
    {
        Skin = Canvas.Hex(skin);
        Shirt = Canvas.Hex(shirt);
        LitSkin = new Color(
            (int)((Skin.R * 0.55) + (255 * 0.45)),
            (int)((Skin.G * 0.55) + (240 * 0.45)),
            (int)((Skin.B * 0.55) + (250 * 0.45)));
        var hairColor = Canvas.Hex(hair);
        _shade = Canvas.Scale(Shirt, 0.72);
        _palette = new Dictionary<char, Color>
        {
            ['S'] = Skin,
            ['L'] = LitSkin,
            ['D'] = Canvas.Scale(Skin, 0.72),
            ['H'] = hairColor,
            ['h'] = Canvas.Scale(hairColor, 0.7),
            ['i'] = Canvas.Scale(hairColor, 1.3),
            ['E'] = Ink,
            ['m'] = Canvas.Hex(0x8a3c40),
        };
        foreach (var (key, color) in extras)
        {
            _palette[key] = Canvas.Hex(color);
        }
    }

    /// <summary>Todos os personagens, na ordem usada por <see cref="Agent.Character"/>.</summary>
    public static IReadOnlyList<Character> All { get; } =
    [
        new Bearded(), new Skeleton(), new TinFoilHat(), new WildHair(), new Redhead(), new Necktie(),
        new PinkGamer(), new HawaiianShirt(), new Hoodie(),
    ];

    protected Color Skin { get; }

    protected Color LitSkin { get; }

    protected Color Shirt { get; }

    /// <summary>
    /// Cabeça, um caractere por pixel: S pele, L pele iluminada, D sombra, H/h/i cabelo, E olho,
    /// m boca e as cores próprias de cada personagem.
    /// </summary>
    protected abstract string[] Head { get; }

    /// <summary>Boca, a partir da coluna esquerda e da última linha da cabeça.</summary>
    protected virtual Point Mouth => new(7, -3);

    /// <summary>Cor que cobre a parte de cima do olho fechado: a pele, a lente ou o osso.</summary>
    protected virtual char Eyelid => 'L';

    protected virtual bool ShortSleeves => false;

    /// <summary>Recosta-se com as mãos atrás da cabeça quando está ocioso ou dormindo.</summary>
    protected virtual bool LeansBack => false;

    /// <summary>Quanto a cabeça desce sobre o tronco, para barbas e cabelos compridos.</summary>
    protected virtual int HeadDrop => 0;

    /// <summary>Desenha a pessoa com o tampo da mesa em <paramref name="desk"/>.</summary>
    public void Draw(Canvas canvas, int x, int desk, AgentState state, int frame)
    {
        var closed = state == AgentState.Sleeping || frame % 24 == 0;
        var breath = frame % 18 >= 9 ? 1 : 0;
        var neck = desk - 5 + breath;

        if (LeansBack && state is (AgentState.Idle or AgentState.Sleeping))
        {
            DrawArm(canvas, false, (x + 1, desk - 5), (x - 3, desk - 9), (x, desk - 13));
            DrawArm(canvas, false, (x + 11, desk - 5), (x + 14, desk - 9), (x + 11, desk - 13));
            DrawTorso(canvas, x, desk);
            DrawHead(canvas, x - 1, neck, closed);
            return;
        }

        if (state == AgentState.Sleeping)
        {
            DrawTorso(canvas, x - 1, desk);
            DrawHead(canvas, x + 1, desk - 1 - breath, closed);
            DrawArm(canvas, true, (x, desk - 4), (x, desk - 2), (x + 13, desk - 2));
            return;
        }

        DrawTorso(canvas, x, desk);
        switch (state)
        {
            case AgentState.Reading:
                DrawHead(canvas, x + 1, neck, closed);
                DrawRestingArm(canvas, x, desk);
                DrawArm(canvas, true, (x + 11, desk - 3), (x + 12, desk - 3), (x + 10, desk - 6 + breath));
                break;
            case AgentState.Planning:
                var wave = frame / 3 % 2;
                DrawHead(canvas, x, neck, closed);
                if (wave == 0)
                {
                    canvas.Rect(x + Mouth.X, neck + HeadDrop + Mouth.Y, 2, 1, MouthInside);
                }

                DrawRestingArm(canvas, x, desk);
                DrawArm(canvas, true, (x + 11, desk - 4), (x + 13, desk - 5), (x + 13, desk - 10 - wave));
                canvas.Rect(x + 14, desk - 12 - wave, 1, 2, Skin);
                break;
            case AgentState.Error:
                var shake = frame / 2 % 2;
                neck = desk - 5;
                DrawHead(canvas, x + shake, neck, closed: false);
                var (mouthX, mouthY) = (x + shake + Mouth.X, neck + HeadDrop + Mouth.Y);
                canvas.Rect(mouthX, mouthY, 3, 2, MouthInside);
                canvas.Rect(mouthX, mouthY - 1, 3, 1, Canvas.Hex(0xf4f0f4));
                DrawArm(canvas, true, (x + 1, desk - 5), (x - 2, desk - 9), (x + 1 + shake, desk - 14));
                DrawArm(canvas, true, (x + 11, desk - 5), (x + 13, desk - 9), (x + 10 + shake, desk - 14));
                break;
            case AgentState.WaitingPermission or AgentState.WaitingAnswer:
                DrawHead(canvas, x, neck, closed);
                DrawArm(canvas, true, (x + 11, desk - 4), (x + 11, desk - 2), (x + 6, desk - 2));
                DrawArm(canvas, true, (x + 1, desk - 5), (x - 2, desk - 7), (x - 2, desk - 14 - (frame / 3 % 2)));
                break;
            case AgentState.Idle:
                DrawHead(canvas, x, neck, closed);
                DrawRestingArm(canvas, x, desk);
                DrawPastime(canvas, x, desk, frame);
                break;
            default:
                // As mãos se alternam no teclado.
                var tap = frame % 2 == 0 ? 1 : 0;
                DrawHead(canvas, x, neck, closed);
                DrawArm(canvas, true, (x + 10, desk - 4), (x + 12, desk - 3), (x + 15, desk - 3 + tap));
                DrawArm(canvas, true, (x + 1, desk - 4), (x + 2, desk - 2), (x + 10, desk - 2), (x + 13, desk - 2 - tap));
                break;
        }
    }

    protected virtual void DrawTorso(Canvas canvas, int x, int desk)
    {
        canvas.Rect(x + 4, desk - 6, 6, 1, Shirt);
        canvas.Rect(x + 2, desk - 5, 10, 1, Shirt);
        canvas.Rect(x + 1, desk - 4, 12, 4, Shirt);
        foreach (var (left, right, row, height) in new[] { (4, 9, 6, 1), (2, 11, 5, 1), (1, 12, 4, 4) })
        {
            canvas.Rect(x + left, desk - row, 1, height, _shade);
            canvas.Rect(x + right, desk - row, 1, height, _shade);
        }

        DrawClothing(canvas, x, desk);
    }

    protected virtual void DrawClothing(Canvas canvas, int x, int desk)
    {
    }

    /// <summary>O que o personagem faz com a mão livre quando está ocioso.</summary>
    protected virtual void DrawPastime(Canvas canvas, int x, int desk, int frame) =>
        DrawMug(canvas, x, desk, frame, Canvas.Hex(0xf0e2d6));

    protected void DrawMug(Canvas canvas, int x, int desk, int frame, Color color)
    {
        var y = desk - LiftAt(frame);
        DrawArm(canvas, false, (x + 11, desk - 4), (x + 13, desk - 4), (x + 12, y - 6));
        canvas.Rect(x + 10, y - 8, 3, 3, color);
        canvas.Rect(x + 10, y - 8, 3, 1, Canvas.Hex(0x5c3628));
        canvas.Rect(x + 13, y - 7, 1, 2, Skin);
    }

    /// <summary>De tempos em tempos, a mão sobe um pixel, para um gole ou uma garfada.</summary>
    protected static int LiftAt(int frame) => frame / 12 % 3 == 1 ? 1 : 0;

    /// <summary>Braço de dois pixels de espessura; em manga curta, só o primeiro trecho tem tecido.</summary>
    protected virtual void DrawArm(Canvas canvas, bool hand, params ReadOnlySpan<(int X, int Y)> points)
    {
        for (var i = 0; i + 1 < points.Length; i++)
        {
            var color = ArmColor(i);
            var shade = Canvas.Scale(color, 0.82);
            var (from, to) = (points[i], points[i + 1]);
            var (dx, dy) = (to.X - from.X, to.Y - from.Y);
            var steps = Math.Max(1, Math.Max(Math.Abs(dx), Math.Abs(dy)));
            for (var step = 0; step <= steps; step++)
            {
                // Arredonda o deslocamento, e não a posição, para o braço ser igual em qualquer lugar.
                var x = from.X + (int)Math.Round(dx * step / (double)steps);
                var y = from.Y + (int)Math.Round(dy * step / (double)steps);
                canvas.Rect(x, y, 2, 2, color);
                if (Math.Abs(dx) >= Math.Abs(dy))
                {
                    canvas.Rect(x, y + 1, 2, 1, shade);
                }
                else
                {
                    canvas.Set(x, y, shade);
                }
            }
        }

        if (hand)
        {
            var (x, y) = points[^1];
            canvas.Rect(x, y, 2, 2, Skin);
            canvas.Set(x + 1, y, LitSkin);
        }
    }

    protected virtual Color ArmColor(int segment) => ShortSleeves && segment > 0 ? Skin : Shirt;

    private void DrawRestingArm(Canvas canvas, int x, int desk) =>
        DrawArm(canvas, true, (x + 1, desk - 4), (x + 2, desk - 2), (x + 10, desk - 2));

    private void DrawHead(Canvas canvas, int x, int chin, bool closed)
    {
        var top = chin + HeadDrop - Head.Length + 1;
        canvas.Map(x, top, _palette, Head);
        if (!closed)
        {
            return;
        }

        // O olho fechado é um risco horizontal na altura da pupila.
        for (var row = 0; row < Head.Length; row++)
        {
            for (var column = 0; column < Head[row].Length; column++)
            {
                if (Head[row][column] != 'E')
                {
                    continue;
                }

                if (row + 1 < Head.Length && Head[row + 1][column] == 'E')
                {
                    canvas.Set(x + column, top + row, _palette[Eyelid]);
                }
                else
                {
                    canvas.Rect(x + column - 1, top + row, Eyelid == 'W' ? 3 : 2, 1, Ink);
                }
            }
        }
    }
}
