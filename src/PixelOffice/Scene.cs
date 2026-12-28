using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelOffice.Art;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Office;
using PixelOffice.Localization;

namespace PixelOffice;

/// <summary>Leva a arte do <see cref="OfficePainter"/> para a tela e escreve os textos por cima.</summary>
internal sealed class Scene : IDisposable
{
    /// <summary>Medidas da cena com o menor escritório, que definem o tamanho inicial da janela.</summary>
    public const int InitialWidth = 640;
    public const int InitialHeight = 360;

    // Os textos são posicionados em uma grade quatro vezes mais fina que a da arte.
    private const int PixelSize = 4;

    // Espaço dos nomes no painel da mesa, e o menor em que o projeto ainda é legível.
    private const int NameWidth = 164;
    private const int MinProjectWidth = 16;

    private static readonly Color Muted = new(176, 168, 204);
    private static readonly Color Ink = new(24, 18, 36);

    private readonly GraphicsDevice _device;
    private readonly SpriteBatch _batch;
    private readonly TimeProvider _timeProvider;
    private readonly Texture2D _pixel;
    private readonly TextCache _text;
    private readonly Choreography _choreography = new();
    private readonly OfficeCat _cat = new(new Random());

    // Um sorteio por abertura: mudar o tamanho ou o cenário não mexe nas mesas.
    private readonly DeskObjects _objects = new(new Random());
    private OfficePainter _painter;
    private Texture2D _picture;
    private int _size = SeatMap.MinSize;
    private Scenario _scenario;
    private (OfficeSnapshot Office, TimeOnly Time, int Frame, CatPose Pose, int Stage, Point Cat, bool FacesLeft)? _painted;
    private bool _moving;
    private bool _departing;
    private double _lastDraw;
    private float _scale = 1;
    private Vector2 _origin;

    public Scene(GraphicsDevice device, SpriteBatch batch, TimeProvider timeProvider)
    {
        _device = device;
        _batch = batch;
        _timeProvider = timeProvider;
        _scenario = Scenario.On(DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime));
        _painter = new OfficePainter(_size, _scenario, _objects);
        _picture = new Texture2D(device, _painter.Width, _painter.Height);
        _pixel = new Texture2D(device, 1, 1);
        _pixel.SetData([Color.White]);
        _text = new TextCache(device);
    }

    // Quando o escritório cresce, a cena cresce junto e passa a ser mais reduzida para caber na tela.
    private int Width => _painter.Width * PixelSize;

    private int Height => _painter.Height * PixelSize;

    /// <summary>Tira todos da cena sem animação, porque os próximos agentes vêm de outra origem.</summary>
    public void Clear(bool animateNext)
    {
        _choreography.Clear(animateNext);
        _cat.ForgetErrors();
    }

    /// <param name="quickEntry">Se os subagentes sobem e descem por baixo da mesa, em vez de caminhar.</param>
    public void Draw(OfficeSnapshot office, bool quickEntry, double seconds)
    {
        // Uma leitura só, para a data do cenário e a hora das janelas serem do mesmo instante.
        var now = _timeProvider.GetLocalNow();
        var scenario = Scenario.On(DateOnly.FromDateTime(now.DateTime));
        if (office.Size != _size || scenario != _scenario)
        {
            _size = office.Size;
            _scenario = scenario;
            _painted = null;
            _painter = new OfficePainter(_size, _scenario, _objects);
            _picture.Dispose();
            _picture = new Texture2D(_device, _painter.Width, _painter.Height);
        }

        // Folga para que os textos à vista, dois por agente, nunca sejam refeitos a cada quadro.
        _text.Trim(maxEntries: 200 + (4 * office.Seats.Count));
        var viewport = _device.Viewport;
        _scale = Math.Max(0.1f, Math.Min(viewport.Width / (float)Width, viewport.Height / (float)Height));
        _origin = new Vector2(
            MathF.Floor((viewport.Width - (Width * _scale)) / 2),
            MathF.Floor((viewport.Height - (Height * _scale)) / 2));

        _choreography.QuickEntry = quickEntry;
        _choreography.Update(office, seconds - _lastDraw);
        _cat.Update(_choreography.Seated, _size, office.Status == DataStatus.Ready, seconds - _lastDraw);
        _lastDraw = seconds;

        _painter.Time = new TimeOnly(now.Hour, now.Minute);

        // Quem se move, os fogos e o confete avançam a cada quadro; as poses mudam mais devagar, e o gato, a cada pixel.
        var wasMoving = _moving;
        _moving = _choreography.Movers.Count > 0;
        var wasDeparting = _departing;
        _departing = _choreography.Departures.Count > 0;
        var frame = (int)(seconds * OfficePainter.AnimationsPerSecond);
        var cat = _cat.Current;
        var current = (
            office, _painter.Time, frame, cat.Pose, cat.BristlingStage, _painter.Locate(cat), cat.FacesLeft);
        if (_moving || wasMoving || _departing || wasDeparting || _painted != current)
        {
            _painter.Paint(
                _choreography.Seated, _choreography.PoseSeconds, frame, _choreography.Movers, cat,
                _choreography.Departures);
            _picture.SetData(_painter.Pixels);
            _painted = current;
        }

        _device.Clear(Color.Black);
        _batch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp);
        _batch.Draw(_picture, Area(0, 0, Width, Height), Color.White);
        for (var i = 0; i < _choreography.Seated.Count; i++)
        {
            if (_choreography.Seated[i] is { } agent)
            {
                DrawLabels(agent, _painter.SeatAt(i));
            }
        }

        DrawMessage(office, seconds);
        _batch.End();
    }

    public void Dispose()
    {
        _text.Dispose();
        _pixel.Dispose();
        _picture.Dispose();
    }

    private void DrawLabels(Agent agent, Point seat)
    {
        var color = AgentLook.ColorOf(agent.State);
        var (left, desk) = (seat.X * PixelSize, seat.Y * PixelSize);
        var width = 16 + (int)MathF.Ceiling(MeasureText(AgentLook.NameOf(agent.State), 98, 9));

        // Não invade o lugar vizinho nem sai da cena.
        var x = Math.Min(left + 100, Math.Min(left + (_painter.SeatWidth * PixelSize), Width) - width - 2);

        // Encosta no topo do monitor, para não cobrir o nome da sessão da fileira de trás.
        var y = desk - 60;
        Fill(x - 1, y - 1, width + 2, 14, color);
        Fill(x, y, width, 12, Ink);
        DrawIcon(x + 3, y + 3, agent.State, color);
        Text(AgentLook.NameOf(agent.State), x + 13, y, 98, 9, color);

        DrawName(agent, left + 13, desk + 11);
        Text(agent.SessionName, left + 13, desk + 23, NameWidth, 9, Muted);
    }

    /// <summary>Escreve o projeto e, se for o caso, o subagente. Quando não cabem, só o projeto é encurtado.</summary>
    private void DrawName(Agent agent, int x, int y)
    {
        const int size = 10;
        var project = agent.Project.Length > 0 ? agent.Project : Texts.NoProject;
        if (!agent.IsSubagent)
        {
            Text(project, x, y, NameWidth, size, Color.White);
            return;
        }

        var name = agent.Type.Length > 0 ? agent.Type : Texts.UnnamedSubagent;
        var suffix = $" - {name}";
        var projectWidth = NameWidth - (int)MathF.Ceiling(MeasureText(suffix, NameWidth, size));
        if (projectWidth < MinProjectWidth)
        {
            Text(name, x, y, NameWidth, size, Color.White);
            return;
        }

        Text(project, x, y, projectWidth, size, Color.White);
        Text(suffix, x + MeasureText(project, projectWidth, size), y, NameWidth, size, Color.White);
    }

    private void DrawMessage(OfficeSnapshot office, double seconds)
    {
        var message = office.Status switch
        {
            DataStatus.Loading => Texts.Searching + new string('.', 1 + ((int)(seconds * 2) % 3)),
            DataStatus.Unavailable => Texts.NoData,
            DataStatus.Disabled => Texts.NoTools,
            _ => "",
        };
        if (message.Length == 0)
        {
            return;
        }

        var width = (int)MathF.Ceiling(MeasureText(message, 150, 10)) + 12;
        Fill((Width - width) / 2, 18, width, 15, Ink);
        Text(message, ((Width - width) / 2) + 6, 18, 150, 10, Color.White);
    }

    private void DrawIcon(int x, int y, AgentState state, Color color)
    {
        var rows = AgentLook.IconOf(state);
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                if (rows[row][column] == '#')
                {
                    Fill(x + column, y + row, 1, 1, color);
                }
            }
        }
    }

    private void Fill(int x, int y, int width, int height, Color color) =>
        _batch.Draw(_pixel, Area(x, y, width, height), color);

    private Rectangle Area(int x, int y, int width, int height)
    {
        // Arredonda as bordas, e não o tamanho, para não abrir frestas entre retângulos vizinhos.
        var left = (int)MathF.Round(_origin.X + (x * _scale));
        var top = (int)MathF.Round(_origin.Y + (y * _scale));
        var right = (int)MathF.Round(_origin.X + ((x + width) * _scale));
        var bottom = (int)MathF.Round(_origin.Y + ((y + height) * _scale));
        return new Rectangle(left, top, right - left, bottom - top);
    }

    private float MeasureText(string text, int maxWidth, int size) => TextureOf(text, maxWidth, size).Width / _scale;

    private void Text(string text, float x, int y, int maxWidth, int size, Color color)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            var position = new Vector2(MathF.Round(_origin.X + (x * _scale)), MathF.Round(_origin.Y + (y * _scale)));
            _batch.Draw(TextureOf(text, maxWidth, size), position, color);
        }
    }

    private Texture2D TextureOf(string text, int maxWidth, int size) =>
        _text.Get(text, Math.Max(1, (int)(maxWidth * _scale)), Math.Max(1, (int)MathF.Round(size * _scale)));
}
