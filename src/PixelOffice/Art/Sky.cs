using Microsoft.Xna.Framework;

namespace PixelOffice.Art;

/// <summary>O céu visto pela janela em uma hora do dia. Todos os dias, o sol nasce às 6h e se põe às 18h.</summary>
internal sealed class Sky(TimeOnly time)
{
    private const double Sunrise = 6;
    private const double Sunset = 18;

    // Percurso do sol e da lua no vidro. No horizonte, metade do astro ainda fica acima dos prédios.
    private const int ArcLeft = 2;
    private const int ArcRight = 17;
    public const int ArcTop = 4;
    public const int Horizon = 12;

    private static readonly Color[] SmallHours = Shades(0x0a1030, 0x0e1538, 0x141c44, 0x1c2650);
    private static readonly Color[] Day = Shades(0x4c9ce8, 0x68b0f0, 0x88c4f4, 0xa8d8f8);
    private static readonly Color[] Night = Shades(0x10173c, 0x161f4a, 0x1e2a5a, 0x28346a);

    // Entre uma hora e a seguinte, as cores e as forças passam aos poucos de um valor ao outro.
    private static readonly (double Hour, Color[] Value)[] BandKeys =
    [
        (1, SmallHours),
        (4.5, SmallHours),
        (5.5, Shades(0x1c2450, 0x3a3468, 0x6c4470, 0xb0606c)),
        (6, Shades(0x4a5a98, 0x9a6c94, 0xe88868, 0xffc070)),
        (7, Shades(0x5c98d8, 0x88b4e0, 0xc0d0dc, 0xffe0b0)),
        (8, Day),
        (16, Day),
        (17, Shades(0x6090cc, 0xa0a4c0, 0xe8b080, 0xf8a860)),
        (18, Shades(0x5a3a6c, 0x8a4a6c, 0xc0645c, 0xe08a58)),
        (19, Shades(0x241f50, 0x3c2c64, 0x5c3c70, 0x7c4c70)),
        (20, Night),
        (23, Night),
    ];

    private static readonly (double Hour, double Value)[] StarKeys = [(4.75, 1), (5.75, 0), (18.25, 0), (19.5, 1)];
    private static readonly (double Hour, double Value)[] DaylightKeys = [(5.5, 0), (7, 1), (16.5, 1), (18.5, 0)];

    private static readonly (double Hour, double Value)[] CityKeys =
        [(0, 1), (1, 0.3), (5, 0.3), (7, 0), (16.5, 0), (18, 1)];

    private readonly double _hour = HourOf(time);

    /// <summary>Quatro cores, de cima para baixo.</summary>
    public IReadOnlyList<Color> Bands { get; } = BandsAt(HourOf(time));

    /// <summary>De 0 a 1, a força das estrelas e da lua.</summary>
    public double Stars { get; } = StrengthAt(StarKeys, HourOf(time));

    /// <summary>De 0, noite, a 1, dia claro.</summary>
    public double Daylight { get; } = StrengthAt(DaylightKeys, HourOf(time));

    /// <summary>De 0 a 1, quanto dos prédios está com as luzes acesas.</summary>
    public double CityLights { get; } = StrengthAt(CityKeys, HourOf(time));

    /// <summary>Meio do sol, a partir do canto do vidro, ou nulo quando ele não está no céu.</summary>
    public Point? Sun => _hour is >= Sunrise and < Sunset ? ArcAt(_hour - Sunrise) : null;

    /// <summary>Meio da lua, a partir do canto do vidro, ou nulo quando ela não está no céu.</summary>
    public Point? Moon => Stars > 0 ? ArcAt((_hour - Sunset + 24) % 24) : null;

    private static double HourOf(TimeOnly time) => time.ToTimeSpan().TotalHours;

    private static Color[] Shades(params ReadOnlySpan<int> colors)
    {
        var shades = new Color[colors.Length];
        for (var i = 0; i < colors.Length; i++)
        {
            shades[i] = Canvas.Hex(colors[i]);
        }

        return shades;
    }

    /// <summary>Sobe de um lado, passa pelo alto no meio do percurso e desce do outro, em 12 horas.</summary>
    private static Point ArcAt(double hours)
    {
        var part = hours / 12;
        return new Point(
            (int)Math.Round(ArcLeft + ((ArcRight - ArcLeft) * part)),
            (int)Math.Round(Horizon - ((Horizon - ArcTop) * Math.Sin(part * Math.PI))));
    }

    private static Color[] BandsAt(double hour)
    {
        var (from, to, part) = Between(BandKeys, hour);
        return [.. from.Zip(to, (first, second) => Color.Lerp(first, second, (float)part))];
    }

    private static double StrengthAt((double Hour, double Value)[] keys, double hour)
    {
        var (from, to, part) = Between(keys, hour);
        return from + ((to - from) * part);
    }

    /// <summary>Os valores antes e depois da hora, e quanto do caminho entre eles já passou.</summary>
    private static (T From, T To, double Part) Between<T>((double Hour, T Value)[] keys, double hour)
    {
        // Antes do primeiro horário do dia, vale o último da véspera.
        var last = Array.FindLastIndex(keys, key => key.Hour <= hour);
        var from = keys[last < 0 ? ^1 : last];
        var to = keys[(last + 1) % keys.Length];
        return (from.Value, to.Value, (hour - from.Hour + 24) % 24 / ((to.Hour - from.Hour + 24) % 24));
    }
}
