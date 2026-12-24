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
    public const int Width = 160;
    public const int Height = 90;
    public const int AnimationsPerSecond = 6;

    private const int Columns = 3;
    private const int SeatWidth = 49;

    // Tampos das mesas de cada fila e recuo que intercala as filas.
    private static readonly int[] Desks = [31, 55, 80];
    private static readonly int[] Indents = [1, 5, 10];

    private readonly Canvas _canvas = new(Width, Height);
    private readonly Canvas _background = new(Width, Height);

    public OfficePainter() => Background.DrawFixed(_background);

    public Color[] Pixels => _canvas.Pixels;

    /// <summary>Canto esquerdo do lugar e altura do tampo da mesa.</summary>
    public static Point SeatAt(int seat) =>
        new(Indents[seat / Columns] + (seat % Columns * SeatWidth), Desks[seat / Columns]);

    public void Paint(IReadOnlyList<Agent?> seats, int frame)
    {
        _canvas.CopyFrom(_background);
        Background.DrawMoving(_canvas, frame, seats.Any(agent => agent?.State == AgentState.Running));
        for (var seat = 0; seat < seats.Count; seat++)
        {
            // Cada lugar tem o próprio ritmo, para as pessoas não se mexerem todas juntas.
            DrawSeat(SeatAt(seat), seats[seat], frame + (seat * 5));
        }

        Furniture.DrawCat(_canvas, 1, 80, frame, awake: seats.Any(agent => agent is { IsWaiting: true }));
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
