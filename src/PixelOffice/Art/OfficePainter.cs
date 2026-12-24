using Microsoft.Xna.Framework;
using PixelOffice.Art.Characters;
using PixelOffice.Core.Office;

namespace PixelOffice.Art;

/// <summary>
/// Pinta o escritório por código, no estilo aprovado em docs/design. Os textos ficam por conta da
/// <see cref="Scene"/>, que os desenha na resolução da tela.
/// </summary>
internal sealed class OfficePainter
{
    public const int AnimationsPerSecond = 6;

    private const int FirstDesk = 31;
    private const int SpaceBelowLastDesk = 10;

    private readonly int _size;
    private readonly Canvas _canvas;
    private readonly Canvas _background;

    /// <param name="size">Quantidade de fileiras e de colunas.</param>
    public OfficePainter(int size)
    {
        // Mantém a cena em 16:9, com 160×90 para 3 fileiras, e quase um lugar a mais por passo.
        _size = size;
        _canvas = new Canvas((48 * size) + 16, (27 * size) + 9);
        _background = new Canvas(Width, Height);
        Background.DrawFixed(_background);
    }

    public int Width => _canvas.Width;

    public int Height => _canvas.Height;

    /// <summary>Distância entre lugares vizinhos; por arredondamento, alguns têm um pixel a mais.</summary>
    public int SeatWidth => (Width - 13) / _size;

    public Color[] Pixels => _canvas.Pixels;

    /// <summary>Canto esquerdo do lugar e altura do tampo da mesa.</summary>
    public Point SeatAt(int seat)
    {
        var (row, column) = Math.DivRem(seat, _size);

        // O recuo intercala as fileiras.
        var indent = 1 + (row * 9 / (_size - 1));
        var rows = Height - SpaceBelowLastDesk - FirstDesk;
        return new Point(indent + (column * (Width - 13) / _size), FirstDesk + (row * rows / (_size - 1)));
    }

    public void Paint(IReadOnlyList<Agent?> seats, int frame)
    {
        _canvas.CopyFrom(_background);
        Background.DrawMoving(_canvas, frame, seats.Any(agent => agent?.State == AgentState.Running));
        for (var seat = 0; seat < seats.Count; seat++)
        {
            // Cada lugar tem o próprio ritmo, para as pessoas não se mexerem todas juntas.
            DrawSeat(SeatAt(seat), seats[seat], frame + (seat * 5));
        }

        Furniture.DrawCat(_canvas, 1, Height - SpaceBelowLastDesk, frame, awake: seats.Any(agent => agent is { IsWaiting: true }));
    }

    private void DrawSeat(Point seat, Agent? agent, int frame)
    {
        var (x, desk) = (seat.X + 6, seat.Y);
        Furniture.DrawMonitor(_canvas, x + 17, desk, agent?.State switch
        {
            null => Canvas.Hex(0x4a4850),
            AgentState.Sleeping => Canvas.Hex(0x4a4458),
            var state => AgentLook.ColorOf(state.Value),
        });
        Furniture.DrawDesk(_canvas, seat.X + 1, desk);
        if (agent is null)
        {
            Furniture.DrawEmptyChair(_canvas, x, desk);
            return;
        }

        Furniture.DrawChair(_canvas, x - 1, desk);
        Character.All[agent.Character][agent.Variant].Draw(_canvas, x, desk, agent.State, frame);
        if (agent.IsWaiting)
        {
            Furniture.DrawBalloon(_canvas, x + 12, desk - 15 - (frame / 3 % 2));
        }
        else if (agent.State == AgentState.Sleeping)
        {
            Furniture.DrawSnore(_canvas, x + 13, desk - 22 - (frame / 6 % 2));
        }
        else if (agent.State == AgentState.Error && frame / 3 % 2 == 0)
        {
            Furniture.DrawPanic(_canvas, x, desk);
        }
    }
}
