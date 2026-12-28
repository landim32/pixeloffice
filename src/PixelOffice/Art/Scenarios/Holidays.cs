namespace PixelOffice.Art.Scenarios;

/// <summary>Diz qual cenário vale em cada data. O de uma data comemorativa vale a semana toda em que ela cai.</summary>
internal static class Holidays
{
    /// <summary>Identificador do cenário do dia.</summary>
    public static string ScenarioOn(DateOnly today)
    {
        // De domingo a sábado.
        var sunday = today.AddDays(-(int)today.DayOfWeek);
        var saturday = sunday.AddDays(6);

        // A semana do Ano Novo pode começar em dezembro; o dia 1º é sempre do ano do sábado.
        if (IsThisWeek(new DateOnly(saturday.Year, 1, 1)))
        {
            return "new-year";
        }

        if (IsThisWeek(Carnival(today.Year)))
        {
            return "carnival";
        }

        return IsThisWeek(new DateOnly(today.Year, 12, 25)) ? "christmas" : "common";

        bool IsThisWeek(DateOnly holiday) => holiday >= sunday && holiday <= saturday;
    }

    /// <summary>A terça-feira de Carnaval, 47 dias antes da Páscoa.</summary>
    public static DateOnly Carnival(int year) => Easter(year).AddDays(-47);

    /// <summary>Domingo de Páscoa, pelo algoritmo gregoriano anônimo.</summary>
    private static DateOnly Easter(int year)
    {
        var a = year % 19;
        var (b, c) = Math.DivRem(year, 100);
        var (d, e) = Math.DivRem(b, 4);
        var g = ((8 * b) + 13) / 25;
        var h = ((19 * a) + b - d - g + 15) % 30;
        var (i, k) = Math.DivRem(c, 4);
        var l = (32 + (2 * e) + (2 * i) - h - k) % 7;
        var m = (a + (11 * h) + (22 * l)) / 451;
        var (month, day) = Math.DivRem(h + l - (7 * m) + 114, 31);
        return new DateOnly(year, month, day + 1);
    }
}
