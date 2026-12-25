using Microsoft.Xna.Framework;
using PixelOffice.Core.Office;

namespace PixelOffice.Art.Characters;

/// <summary>
/// Um funcionário do escritório. A classe base faz as poses e os movimentos; cada personagem define a
/// aparência e o que faz quando está ocioso, e pode ter movimentos próprios. Nenhum deles conhece o lugar que ocupa.
/// </summary>
internal abstract class Character(Look look)
{
    protected static readonly Color MouthInside = Canvas.Hex(0x5a1420);

    // O bastante para o personagem mais alto caber sob o tampo.
    protected const int HiddenDepth = 21;

    private readonly Dictionary<char, Color> _palette = look.Palette;
    private readonly Color _shade = Canvas.Scale(look.Shirt, 0.72);

    /// <summary>Altura das pernas, do chão ao tronco.</summary>
    public const int LegLength = 11;

    /// <summary>
    /// Os visuais de cada personagem, na ordem usada por <see cref="Agent.Character"/> e
    /// <see cref="Agent.Variant"/>.
    /// </summary>
    public static IReadOnlyList<IReadOnlyList<Character>> All { get; } =
    [
        Create(Bearded.Looks, look => new Bearded(look)),
        Create(Skeleton.Looks, look => new Skeleton(look)),
        Create(TinFoilHat.Looks, look => new TinFoilHat(look)),
        Create(WildHair.Looks, look => new WildHair(look)),
        Create(Redhead.Looks, look => new Redhead(look)),
        Create(Necktie.Looks, look => new Necktie(look)),
        Create(PinkGamer.Looks, look => new PinkGamer(look)),
        Create(HawaiianShirt.Looks, look => new HawaiianShirt(look)),
        Create(Hoodie.Looks, look => new Hoodie(look)),
        Create(Santa.Looks, look => new Santa(look)),
        Create(Metalhead.Looks, look => new Metalhead(look)),
        Create(Commando.Looks, look => new Commando(look)),
        Create(VeteranPlayer.Looks, look => new VeteranPlayer(look)),
    ];

    /// <summary>Se entra e sai caminhando quando é agente principal; não, para quem sempre vem por baixo da mesa.</summary>
    public virtual bool Walks => true;

    /// <summary>Se um disco voador o leva embora, de onde estiver, em vez de sair por conta própria.</summary>
    public virtual bool IsAbducted => false;

    /// <summary>Quanto demora para subir ou descer por baixo da mesa.</summary>
    public virtual double SecondsToRise => 0.6;

    protected Color Skin => look.Skin;

    protected Color Shirt => look.Shirt;

    /// <summary>
    /// Cabeça, um caractere por pixel: S pele, L pele iluminada, D sombra, H/h/i cabelo, E olho,
    /// m boca e as cores próprias de cada personagem.
    /// </summary>
    protected abstract string[] Head { get; }

    /// <summary>Boca, a partir da coluna esquerda e da última linha da cabeça.</summary>
    protected virtual Point Mouth => new(7, -3);

    /// <summary>Cor que cobre a parte de cima do olho fechado: a pele, a lente ou o osso.</summary>
    protected virtual char Eyelid => 'L';

    protected virtual Color TrousersColor => Canvas.Hex(0x4a4a72);

    /// <summary>Se balança os braços ao caminhar; não, para quem leva algo nas mãos.</summary>
    protected virtual bool SwingsArms => true;

    protected virtual bool ShortSleeves => false;

    /// <summary>Recosta-se com as mãos atrás da cabeça quando está ocioso ou dormindo.</summary>
    protected virtual bool LeansBack => false;

    /// <summary>Quanto a cabeça desce sobre o tronco, para barbas e cabelos compridos.</summary>
    protected virtual int HeadDrop => 0;

    protected IReadOnlyDictionary<char, Color> Palette => _palette;

    public static Character Of(Agent agent) => All[agent.Character][agent.Variant];

    /// <summary>Se o agente sobe e desce por baixo da mesa, em vez de caminhar.</summary>
    public static bool ComesFromBelow(Agent agent) => agent.IsSubagent || !Of(agent).Walks;

    /// <summary>Desenha a pessoa com o tampo da mesa em <paramref name="desk"/>.</summary>
    /// <param name="poseFrame">Quadros desde que a pessoa assumiu esta pose; por padrão, há muito tempo.</param>
    public virtual void Draw(
        Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame = int.MaxValue)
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

    /// <summary>
    /// Desenha a pessoa em pé, virada para a direita, com os pés em <paramref name="floor"/>. O passo vai de
    /// 0 a 3; nos ímpares, as pernas estão juntas.
    /// </summary>
    public virtual void DrawStanding(Canvas canvas, int x, int floor, int step, int frame)
    {
        var stride = step switch { 0 => 2, 2 => -2, _ => 0 };
        var hip = floor - LegLength - (stride == 0 ? 1 : 0);
        if (SwingsArms)
        {
            DrawArm(canvas, true, (x + 9, hip - 4), (x + 9 - stride, hip - 1));
        }

        DrawLeg(canvas, x + 7, hip, x + 7 - stride, floor, Canvas.Scale(TrousersColor, 0.75));
        DrawLeg(canvas, x + 4, hip, x + 4 + stride, floor, TrousersColor);
        DrawTorso(canvas, x, hip);
        DrawMovingHead(canvas, x, hip - 5, frame);
        if (SwingsArms)
        {
            DrawArm(canvas, true, (x + 3, hip - 4), (x + 3 + stride, hip - 1));
        }
    }

    /// <summary>Desenha a pessoa sentada, parada e com as mãos na mesa.</summary>
    public virtual void DrawStill(Canvas canvas, int x, int desk, int frame)
    {
        DrawTorso(canvas, x, desk);
        DrawMovingHead(canvas, x, desk - 5, frame);
        DrawRestingArm(canvas, x, desk);
    }

    /// <summary>Desenha quem surge ou some no próprio lugar; por padrão, ele sobe e desce por baixo da mesa.</summary>
    /// <param name="person">A pessoa parada, com o tampo da mesa na borda de baixo.</param>
    /// <param name="shown">De 0, ausente, a 1, sentado.</param>
    public virtual void DrawAppearing(Canvas canvas, Canvas person, int x, int desk, double shown)
    {
        canvas.Draw(person, x, desk + DepthAt(shown) - person.Height, bottom: desk, flip: false);
    }

    /// <summary>Quantos pixels quem surge por baixo da mesa ainda está abaixo da posição sentada.</summary>
    /// <param name="shown">De 0, ausente, a 1, sentado.</param>
    public virtual int DepthAt(double shown) => (int)Math.Round((1 - shown) * HiddenDepth);

    /// <summary>Desenha quem está sendo levado pelo disco voador, já fora do chão.</summary>
    public virtual void DrawFloating(Canvas canvas, int x, int floor, int frame) =>
        DrawStanding(canvas, x, floor, frame % 4, frame);

    /// <summary>Desenha quem faz carinho no gato, sem a mão, que passa por cima dele.</summary>
    public virtual void DrawPetting(Canvas canvas, int x, int desk, AgentState state, int frame)
    {
        var breath = frame % 18 >= 9 ? 1 : 0;
        DrawTorso(canvas, x, desk);
        DrawPettingHead(canvas, x, desk - 5 + breath, state, frame);
        DrawRestingArm(canvas, x, desk);
    }

    /// <summary>A mão desliza pelas costas do gato e volta pelo ar.</summary>
    public void DrawPettingHand(Canvas canvas, int x, int desk, int frame)
    {
        var (reach, lift) = (frame % 6) switch { 4 => (2, 1), 5 => (1, 1), var slide => (slide, 0) };
        DrawArm(canvas, true, (x + 11, desk - 4), (x + 13, desk - 6 - lift), (x + 15 + reach, desk - 6 - lift));
    }

    /// <summary>Quanto o monitor sai do lugar, em pixels, por causa do que a pessoa está fazendo.</summary>
    public virtual int MonitorShift(AgentState state, int frame) => 0;

    /// <summary>Desenha o que aparece em volta da pessoa: o ronco ou as gotas de susto.</summary>
    public virtual void DrawEffect(Canvas canvas, int x, int desk, AgentState state, int frame, int poseFrame)
    {
        if (state == AgentState.Sleeping)
        {
            Furniture.DrawSnore(canvas, x + 13, desk - 22 - (frame / 6 % 2));
        }
        else if (state == AgentState.Error && frame / 3 % 2 == 0)
        {
            Furniture.DrawPanic(canvas, x, desk);
        }
    }

    /// <summary>Quem estava dormindo faz carinho de olhos fechados.</summary>
    protected virtual void DrawPettingHead(Canvas canvas, int x, int chin, AgentState state, int frame) =>
        DrawHead(canvas, x, chin, closed: state == AgentState.Sleeping || frame % 24 == 0);

    /// <summary>A cabeça de quem está entrando ou saindo.</summary>
    protected virtual void DrawMovingHead(Canvas canvas, int x, int chin, int frame) =>
        DrawHead(canvas, x, chin, closed: false);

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
            canvas.Set(x + 1, y, _palette['L']);
        }
    }

    protected virtual Color ArmColor(int segment) => ShortSleeves && segment > 0 ? Skin : Shirt;

    private static void DrawLeg(Canvas canvas, int hipX, int hip, int footX, int floor, Color color)
    {
        var knee = (hip + floor) / 2;
        canvas.Rect(hipX, hip, 3, knee - hip, color);
        canvas.Rect(footX, knee, 3, floor - knee, color);
        canvas.Rect(footX, floor - 1, 4, 1, Canvas.Hex(0x1c1426));
    }

    protected void DrawRestingArm(Canvas canvas, int x, int desk) =>
        DrawArm(canvas, true, (x + 1, desk - 4), (x + 2, desk - 2), (x + 10, desk - 2));

    protected void DrawHead(Canvas canvas, int x, int chin, bool closed)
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
                    canvas.Rect(x + column - 1, top + row, Eyelid == 'W' ? 3 : 2, 1, _palette['E']);
                }
            }
        }
    }

    private static Character[] Create(Look[] looks, Func<Look, Character> create) => [.. looks.Select(create)];
}
