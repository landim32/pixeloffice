using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelOffice.Core.Office;

namespace PixelOffice;

/// <summary>
/// Desenha o escritório em uma cena de 480×270. A arte é provisória, feita de retângulos, até a
/// entrega das camadas.
/// </summary>
internal sealed class Scene : IDisposable
{
    public const int Width = 480;
    public const int Height = 270;

    private const int Columns = 3;
    private const int SeatWidth = 160;
    private const int SeatHeight = 80;
    private const int SeatsTop = 28;

    private static readonly Color Wall = new(58, 46, 84);
    private static readonly Color Floor = new(40, 32, 60);
    private static readonly Color Neon = new(120, 200, 255);
    private static readonly Color Wood = new(150, 104, 74);
    private static readonly Color WoodDark = new(92, 62, 52);
    private static readonly Color Device = new(120, 116, 140);
    private static readonly Color DeviceDark = new(26, 22, 38);
    private static readonly Color Muted = new(176, 168, 204);
    private static readonly Color Ink = new(24, 18, 34);

    private static readonly (Color Hair, Color Shirt, Color Skin)[] Looks =
    [
        (new(70, 46, 36), new(60, 64, 92), new(226, 160, 120)),
        (new(128, 78, 44), new(190, 50, 50), new(240, 180, 140)),
        (new(44, 38, 56), new(70, 62, 92), new(232, 232, 224)),
        (new(186, 98, 48), new(104, 84, 160), new(246, 192, 154)),
        (new(196, 200, 212), new(64, 70, 84), new(230, 166, 124)),
        (new(112, 74, 48), new(176, 160, 226), new(240, 184, 146)),
        (new(240, 80, 176), new(48, 42, 58), new(248, 200, 170)),
        (new(136, 82, 40), new(224, 72, 48), new(232, 170, 126)),
        (new(82, 54, 40), new(140, 140, 154), new(206, 142, 104)),
    ];

    private readonly GraphicsDevice _device;
    private readonly SpriteBatch _batch;
    private readonly Texture2D _pixel;
    private readonly TextCache _text;
    private float _scale = 1;
    private Vector2 _origin;

    public Scene(GraphicsDevice device, SpriteBatch batch)
    {
        _device = device;
        _batch = batch;
        _pixel = new Texture2D(device, 1, 1);
        _pixel.SetData([Color.White]);
        _text = new TextCache(device);
    }

    public void Draw(OfficeSnapshot office, double seconds)
    {
        _text.Trim();
        var viewport = _device.Viewport;
        _scale = Math.Max(0.1f, Math.Min(viewport.Width / (float)Width, viewport.Height / (float)Height));
        _origin = new Vector2(
            MathF.Floor((viewport.Width - (Width * _scale)) / 2),
            MathF.Floor((viewport.Height - (Height * _scale)) / 2));

        _device.Clear(Color.Black);
        _batch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp);
        DrawRoom(office, seconds);
        for (var i = 0; i < office.Seats.Count; i++)
        {
            DrawSeat(i, office.Seats[i], seconds);
        }

        _batch.End();
    }

    public void Dispose()
    {
        _text.Dispose();
        _pixel.Dispose();
    }

    private void DrawRoom(OfficeSnapshot office, double seconds)
    {
        Fill(0, 0, Width, Height, Wall);
        for (var row = 0; row < Columns; row++)
        {
            Fill(0, SeatsTop + (row * SeatHeight) + 44, Width, 36, Floor);
        }

        foreach (var x in new[] { 150, 280 })
        {
            Fill(x, 4, 60, 5, Device);
            Fill(x + 2, 9, 56, 2, Neon);
        }

        Text("PixelOffice · arte provisória", 6, 5, 135, 9, Muted);
        var message = office.Status switch
        {
            DataStatus.Loading => "Procurando agentes" + new string('.', 1 + ((int)(seconds * 2) % 3)),
            DataStatus.Unavailable => "Sem dados do Claude Code",
            _ => office.Overflow > 0 ? $"+{office.Overflow}" : "",
        };
        if (message.Length > 0)
        {
            Text(message, 350, 5, 124, 10, Color.White);
        }
    }

    private void DrawSeat(int index, Agent? agent, double seconds)
    {
        var x = index % Columns * SeatWidth;
        var y = SeatsTop + (index / Columns * SeatHeight);
        var frame = (int)(seconds * 4) + index;

        Fill(x + 38, y + 22, 24, 26, new Color(74, 52, 84));
        if (agent is not null)
        {
            DrawPerson(x + 50, y + 16, Looks[index], agent.State, frame);
        }

        Fill(x + 14, y + 46, 132, 4, Wood);
        Fill(x + 14, y + 50, 132, 28, WoodDark);
        DrawMonitor(x + 86, y + 20, agent?.State, frame);

        if (agent is null)
        {
            return;
        }

        var color = ColorOf(agent.State);
        DrawIcon(x + 16, y + 3, agent.State, color);
        Text(NameOf(agent.State), x + 27, y, 125, 10, color);
        Text(agent.IsSubagent ? $"{agent.Project} · subagente" : agent.Project, x + 18, y + 51, 124, 10, Color.White);
        Text(agent.SessionName, x + 18, y + 63, 124, 9, Muted);
    }

    private void DrawPerson(int x, int y, (Color Hair, Color Shirt, Color Skin) look, AgentState state, int frame)
    {
        if (state == AgentState.Sleeping)
        {
            Fill(x - 9, y + 20, 20, 10, look.Shirt);
            Fill(x + 2, y + 21, 12, 9, look.Skin);
            Fill(x + 2, y + 18, 12, 5, look.Hair);
            Fill(x + 9, y + 26, 3, 1, Ink);
            Text("Z", x + 14, y + 8 - (frame / 2 % 3), 12, 9, Color.White);
            Text("z", x + 21, y + 3 - (frame / 2 % 3), 12, 8, Color.White);
            return;
        }

        Fill(x - 7, y + 15, 15, 15, look.Shirt);
        Fill(x - 5, y + 3, 11, 12, look.Skin);
        Fill(x - 6, y, 13, 4, look.Hair);
        Fill(x - 6, y + 3, 2, 6, look.Hair);
        Fill(x - 2, y + 7, 2, 2, Ink);
        Fill(x + 3, y + 7, 2, 2, Ink);

        switch (state)
        {
            case AgentState.Editing or AgentState.Running or AgentState.Working:
                var tap = frame % 2;
                Fill(x + 5, y + 21, 13, 3, look.Shirt);
                Fill(x + 18, y + 24 + tap, 4, 3, look.Skin);
                Fill(x + 12, y + 25 - tap, 4, 3, look.Skin);
                break;
            case AgentState.Reading:
                Fill(x + 6, y + 18, 4, 10, look.Shirt);
                Fill(x + 3, y + 13, 5, 4, look.Skin);
                break;
            case AgentState.Planning:
                Fill(x + 7, y + 12, 8, 4, look.Shirt);
                Fill(x + 14, y + 6 + (frame / 2 % 2), 3, 7, look.Skin);
                break;
            case AgentState.Error:
                Fill(x - 11, y + 4, 4, 14, look.Shirt);
                Fill(x + 8, y + 4, 4, 14, look.Shirt);
                Fill(x - 9, y, 4, 5, look.Skin);
                Fill(x + 6, y, 4, 5, look.Skin);
                Fill(x - 1, y + 10, 5, 4, Ink);
                break;
            case AgentState.WaitingPermission or AgentState.WaitingAnswer:
                var hop = frame / 2 % 2;
                Fill(x + 13, y + 1 - hop, 13, 14, Color.White);
                Fill(x + 11, y + 11 - hop, 4, 4, Color.White);
                Fill(x + 18, y + 3 - hop, 3, 6, new Color(214, 52, 52));
                Fill(x + 18, y + 11 - hop, 3, 2, new Color(214, 52, 52));
                break;
            case AgentState.Idle:
                Fill(x + 6, y + 18, 5, 4, look.Shirt);
                Fill(x + 9, y + 13, 6, 6, Color.White);
                Fill(x + 11, y + 9 + (frame / 2 % 2), 1, 3, Muted);
                break;
        }
    }

    private void DrawMonitor(int x, int y, AgentState? state, int frame)
    {
        Fill(x, y, 38, 22, Device);
        Fill(x + 14, y + 22, 10, 4, Device);
        Fill(x + 2, y + 2, 34, 18, DeviceDark);
        if (state is null or AgentState.Sleeping)
        {
            return;
        }

        var color = ColorOf(state.Value);
        var active = state is AgentState.Editing or AgentState.Running or AgentState.Working;
        for (var line = 0; line < 4; line++)
        {
            var width = 8 + (((line * 7) + (active ? frame : 0)) * 5 % 21);
            Fill(x + 5, y + 5 + (line * 4), width, 2, color);
        }
    }

    private void DrawIcon(int x, int y, AgentState state, Color color)
    {
        var rows = IconOf(state);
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

    private static string[] IconOf(AgentState state) => state switch
    {
        AgentState.Editing => [".....##", "....###", "...###.", "..###..", ".###...", "###....", "##....."],
        AgentState.Reading => [".###...", "#...#..", "#...#..", "#...#..", ".###...", "....##.", ".....##"],
        AgentState.Planning => ["..###..", ".#####.", ".#####.", ".#####.", "..###..", ".......", "..###.."],
        AgentState.Running => ["#......", ".#.....", "..#....", ".#.....", "#......", ".......", "...####"],
        AgentState.Working => ["...#...", ".#.#.#.", "..###..", "###.###", "..###..", ".#.#.#.", "...#..."],
        AgentState.Error => ["#.....#", ".#...#.", "..#.#..", "...#...", "..#.#..", ".#...#.", "#.....#"],
        AgentState.WaitingPermission or AgentState.WaitingAnswer =>
            ["..###..", "..###..", "..###..", "..###..", ".......", "..###..", "..###.."],
        AgentState.Idle => [".......", "#####..", "#####.#", "#####.#", "######.", "#####..", "......."],
        _ => ["#######", ".....#.", "....#..", "...#...", "..#....", ".#.....", "#######"],
    };

    private static string NameOf(AgentState state) => state switch
    {
        AgentState.Editing => "Editando",
        AgentState.Reading => "Lendo",
        AgentState.Planning => "Planejando",
        AgentState.Running => "Executando",
        AgentState.Working => "Trabalhando",
        AgentState.Error => "Erro",
        AgentState.WaitingPermission => "Aguardando permissão",
        AgentState.WaitingAnswer => "Aguardando resposta",
        AgentState.Idle => "Ocioso",
        _ => "Dormindo",
    };

    private static Color ColorOf(AgentState state) => state switch
    {
        AgentState.Editing => new Color(130, 230, 130),
        AgentState.Reading => new Color(130, 200, 255),
        AgentState.Planning => new Color(214, 170, 255),
        AgentState.Running => new Color(120, 240, 210),
        AgentState.Error => new Color(255, 130, 120),
        AgentState.WaitingPermission or AgentState.WaitingAnswer => new Color(255, 214, 90),
        AgentState.Idle or AgentState.Sleeping => Muted,
        _ => new Color(220, 226, 240),
    };

    private void Fill(int x, int y, int width, int height, Color color)
    {
        // Arredonda as bordas, e não o tamanho, para não abrir frestas entre retângulos vizinhos.
        var left = (int)MathF.Round(_origin.X + (x * _scale));
        var top = (int)MathF.Round(_origin.Y + (y * _scale));
        var right = (int)MathF.Round(_origin.X + ((x + width) * _scale));
        var bottom = (int)MathF.Round(_origin.Y + ((y + height) * _scale));
        _batch.Draw(_pixel, new Rectangle(left, top, right - left, bottom - top), color);
    }

    private void Text(string text, int x, int y, int maxWidth, int size, Color color)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        var texture = _text.Get(
            text, Math.Max(1, (int)(maxWidth * _scale)), Math.Max(1, (int)MathF.Round(size * _scale)));
        _batch.Draw(texture, new Vector2(MathF.Round(_origin.X + (x * _scale)), MathF.Round(_origin.Y + (y * _scale))), color);
    }
}
