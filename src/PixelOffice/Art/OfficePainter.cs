using Microsoft.Xna.Framework;
using PixelOffice.Art.Characters;
using PixelOffice.Art.Scenarios;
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

    // Largura do corpo e a folga ao redor dele, para os braços.
    private const int BodyWidth = 14;
    private const int PersonMargin = 6;
    private const int PersonWidth = BodyWidth + (2 * PersonMargin);

    // Quem caminha pisa atrás da mesa; em pé, fica um pouco mais alto do que sentado.
    private const int FloorBelowDesk = 8;

    private readonly int _size;
    private readonly Canvas _canvas;
    private readonly Canvas _background;
    private readonly Scenario _scenario;
    private readonly Point[][] _rows;

    // Quem está em movimento é desenhado aqui e depois copiado, espelhado ou cortado pela mesa.
    private readonly Canvas _person = new(PersonWidth, 48);
    private readonly Canvas _catPicture = new(Cat.PictureSize, Cat.PictureSize);

    /// <param name="size">Quantidade de fileiras e de colunas.</param>
    public OfficePainter(int size, Scenario scenario)
    {
        // Mantém a cena em 16:9, com 160×90 para 3 fileiras, e quase um lugar a mais por passo.
        _size = size;
        _canvas = new Canvas((48 * size) + 16, (27 * size) + 9);
        _background = new Canvas(Width, Height);
        _scenario = scenario;
        _rows = [.. Enumerable.Range(0, size * size).Select(SeatAt).Chunk(size)];
        _scenario.DrawFixed(_background, _rows);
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

    /// <summary>Pinta a cena sem o gato, com todos os sentados já acomodados na pose.</summary>
    public void Paint(IReadOnlyList<Agent?> seats, int frame, params IReadOnlyList<Mover> movers) =>
        Paint(seats, [.. seats.Select(_ => double.PositiveInfinity)], frame, movers, cat: null);

    /// <param name="seats">Quem está sentado em cada lugar.</param>
    /// <param name="poseSeconds">Há quantos segundos cada um deles está na pose atual.</param>
    /// <param name="movers">Quem está entrando ou saindo.</param>
    /// <param name="cat">O gato, ou nulo para uma cena sem ele.</param>
    public void Paint(
        IReadOnlyList<Agent?> seats, IReadOnlyList<double> poseSeconds, int frame, IReadOnlyList<Mover> movers,
        Cat? cat)
    {
        // Quem faz carinho está na mesa em que o gato parou.
        int? pettingSeat = cat is { Pose: CatPose.Petted, From: var spot } ? (spot.Row * _size) + spot.Column : null;
        _canvas.CopyFrom(_background);
        _scenario.DrawMoving(_canvas, _rows, frame, seats.Any(agent => agent?.State == AgentState.Running));
        for (var seat = 0; seat < seats.Count; seat++)
        {
            if (seat % _size == 0)
            {
                // Antes dos lugares da fileira, para passar por trás deles.
                foreach (var mover in movers.Where(mover => mover.Seated <= 0 && mover.Seat / _size == seat / _size))
                {
                    DrawWalker(mover, frame);
                }
            }

            // Cada lugar tem o próprio ritmo, para as pessoas não se mexerem todas juntas.
            var poseFrame = (int)Math.Min(poseSeconds[seat] * AnimationsPerSecond, int.MaxValue);
            DrawSeat(SeatAt(seat), seats[seat], frame + (seat * 5), poseFrame, seat == pettingSeat);
            foreach (var mover in movers.Where(mover => mover.Seated > 0 && mover.Seat == seat))
            {
                DrawSitting(mover, frame);
            }
        }

        Furniture.DrawCabinet(_canvas, 0, Height - SpaceBelowLastDesk);
        if (cat is not null)
        {
            DrawCat(cat.Value, frame);
        }

        if (pettingSeat is { } petting && seats[petting] is { } person)
        {
            // Por cima do gato.
            var seat = SeatAt(petting);
            CharacterOf(person).DrawPettingHand(_canvas, seat.X + 6, seat.Y, frame + (petting * 5));
        }
    }

    /// <summary>Meio do gato e altura em que ele pisa.</summary>
    public Point Locate(Cat cat)
    {
        var (from, to) = (SeatAt((cat.From.Row * _size) + cat.From.Column), SeatAt((cat.To.Row * _size) + cat.To.Column));
        var (left, right) = (from.X + 1 + cat.From.X, to.X + 1 + cat.To.X);

        // O salto do susto é curto, para o gato terminar de se arrepiar na mesa.
        var (height, rise) = cat.Pose == CatPose.Startled ? (4, Math.Min(1, cat.Progress / 0.4)) : (6, cat.Progress);
        var lift = height * 4 * rise * (1 - rise);
        return new Point(
            (int)Math.Round(left + ((right - left) * cat.Progress)),
            (int)Math.Round(from.Y + ((to.Y - from.Y) * cat.Progress) - lift));
    }

    private void DrawCat(Cat cat, int frame)
    {
        var place = Locate(cat);
        _catPicture.Clear();
        _scenario.DrawOnCat(_catPicture, cat.Draw(_catPicture, frame, step: place.X / 2 % 4));
        _canvas.Draw(
            _catPicture, place.X - (Cat.PictureSize / 2), place.Y - Cat.PictureSize, bottom: place.Y, cat.FacesLeft);
    }

    private void DrawWalker(Mover mover, int frame)
    {
        if (mover.Agent.IsSubagent)
        {
            return;
        }

        var seat = SeatAt(mover.Seat);
        var walked = (int)Math.Round(mover.Offset * SeatWidth);
        var step = mover.Offset == 0 ? 1 : (Math.Abs(walked) / 5) % 4;
        DrawPerson(mover, seat.X + 6 + walked, seat.Y + FloorBelowDesk, step, frame, _canvas.Height);
    }

    private void DrawSitting(Mover mover, int frame)
    {
        var seat = SeatAt(mover.Seat);
        if (mover.Agent.IsSubagent)
        {
            _person.Clear();
            var character = CharacterOf(mover.Agent);
            character.DrawStill(_person, PersonMargin, _person.Height, frame);
            character.DrawAppearing(_canvas, _person, seat.X + 6 - PersonMargin, seat.Y, mover.Seated);
            return;
        }

        // Sentar é descer até o tronco encostar no tampo, que esconde as pernas.
        var drop = (int)Math.Round(mover.Seated * (Character.LegLength + 1 - FloorBelowDesk));
        DrawPerson(mover, seat.X + 6, seat.Y + FloorBelowDesk + drop, step: 1, frame, bottom: seat.Y);
    }

    private void DrawPerson(Mover mover, int x, int floor, int step, int frame, int bottom)
    {
        _person.Clear();
        CharacterOf(mover.Agent).DrawStanding(_person, PersonMargin, _person.Height, step, frame);
        _canvas.Draw(_person, x - PersonMargin, floor - _person.Height, bottom, mover.FacesLeft);
    }

    private static Character CharacterOf(Agent agent) => Character.All[agent.Character][agent.Variant];

    private void DrawSeat(Point seat, Agent? agent, int frame, int poseFrame, bool isPetting)
    {
        var (x, desk) = (seat.X + 6, seat.Y);
        var shift = agent is null ? 0 : CharacterOf(agent).MonitorShift(agent.State, frame);
        Furniture.DrawMonitor(_canvas, x + 17 + shift, desk, agent?.State switch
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
        if (isPetting)
        {
            CharacterOf(agent).DrawPetting(_canvas, x, desk, agent.State, frame);
            return;
        }

        CharacterOf(agent).Draw(_canvas, x, desk, agent.State, frame, poseFrame);
        if (agent.IsWaiting)
        {
            Furniture.DrawBalloon(_canvas, x + 12, desk - 15 - (frame / 3 % 2));
        }
        else
        {
            CharacterOf(agent).DrawEffect(_canvas, x, desk, agent.State, frame, poseFrame);
        }
    }
}
