using PixelOffice.Art.Scenarios;

namespace PixelOffice.Tests;

/// <summary>Única classe que muda a escolha de cenário, que é estática: seus testes rodam um de cada vez.</summary>
public sealed class HolidaysTests : IDisposable
{
    // Terças de Carnaval de 2026 a 2050, para não repetir aqui a conta da Páscoa.
    private static readonly DateOnly[] Carnivals =
    [
        new(2026, 2, 17), new(2027, 2, 9), new(2028, 2, 29), new(2029, 2, 13), new(2030, 3, 5),
        new(2031, 2, 25), new(2032, 2, 10), new(2033, 3, 1), new(2034, 2, 21), new(2035, 2, 6),
        new(2036, 2, 26), new(2037, 2, 17), new(2038, 3, 9), new(2039, 2, 22), new(2040, 2, 14),
        new(2041, 3, 5), new(2042, 2, 18), new(2043, 2, 10), new(2044, 3, 1), new(2045, 2, 21),
        new(2046, 2, 6), new(2047, 2, 26), new(2048, 2, 18), new(2049, 3, 2), new(2050, 2, 22),
    ];

    private readonly string _choice = Scenario.Choice;

    public void Dispose() => Scenario.Use(_choice);

    [Theory]
    [InlineData(2024, 2, 13)]
    [InlineData(2025, 3, 4)]
    [InlineData(2026, 2, 17)]
    [InlineData(2027, 2, 9)]
    [InlineData(2028, 2, 29)]
    [InlineData(2030, 3, 5)]
    [InlineData(2038, 3, 9)]
    public void Carnival_is_on_the_right_tuesday(int year, int month, int day) =>
        Assert.Equal(new DateOnly(year, month, day), Holidays.Carnival(year));

    [Theory]
    [InlineData(2027, 2, 6, "common")]
    [InlineData(2027, 2, 7, "carnival")]
    [InlineData(2027, 2, 13, "carnival")]
    [InlineData(2027, 2, 14, "common")]
    [InlineData(2026, 12, 19, "common")]
    [InlineData(2026, 12, 20, "christmas")]
    [InlineData(2026, 12, 26, "christmas")]
    [InlineData(2026, 12, 27, "new-year")]
    [InlineData(2027, 1, 2, "new-year")]
    [InlineData(2027, 1, 3, "common")]

    // 1º de janeiro no domingo: a semana começa nele.
    [InlineData(2033, 12, 31, "christmas")]
    [InlineData(2034, 1, 1, "new-year")]
    [InlineData(2034, 1, 7, "new-year")]
    [InlineData(2034, 1, 8, "common")]

    // 1º de janeiro no sábado: a semana termina nele.
    [InlineData(2027, 12, 25, "christmas")]
    [InlineData(2027, 12, 26, "new-year")]
    [InlineData(2028, 1, 1, "new-year")]
    [InlineData(2028, 1, 2, "common")]
    public void Holiday_lasts_from_sunday_to_saturday(int year, int month, int day, string expected) =>
        Assert.Equal(expected, Holidays.ScenarioOn(new DateOnly(year, month, day)));

    [Fact]
    public void Every_holiday_from_2026_to_2050_has_its_whole_week()
    {
        // Começa no domingo da semana do Ano Novo de 2026, para ela entrar inteira.
        var weeks = new List<(string Scenario, List<DateOnly> Days)>();
        var previous = "common";
        for (var day = new DateOnly(2025, 12, 28); day.Year <= 2050; day = day.AddDays(1))
        {
            var scenario = Holidays.ScenarioOn(day);
            if (scenario != "common")
            {
                if (scenario != previous)
                {
                    weeks.Add((scenario, []));
                }

                weeks[^1].Days.Add(day);
            }

            previous = scenario;
        }

        var holidays = Carnivals.SelectMany(carnival => new[]
        {
            (Scenario: "new-year", Day: new DateOnly(carnival.Year, 1, 1)),
            (Scenario: "carnival", Day: carnival),
            (Scenario: "christmas", Day: new DateOnly(carnival.Year, 12, 25)),
        }).ToArray();

        // Nenhuma semana a mais nem a menos: o resto dos dias é do cenário comum.
        Assert.Equal(holidays.Select(holiday => holiday.Scenario), weeks.Select(week => week.Scenario));
        Assert.All(weeks.Zip(holidays), pair =>
        {
            var days = pair.First.Days;
            Assert.Equal(7, days.Count);
            Assert.Equal(DayOfWeek.Sunday, days[0].DayOfWeek);
            Assert.Equal(DayOfWeek.Saturday, days[^1].DayOfWeek);
            Assert.Contains(pair.Second.Day, days);
        });
    }

    [Theory]
    [InlineData("common")]
    [InlineData("christmas")]
    [InlineData("new-year")]
    [InlineData("carnival")]
    public void Chosen_scenario_ignores_the_date(string choice)
    {
        Scenario.Use(choice);

        Assert.Equal(choice, Scenario.Choice);
        DateOnly[] days = [new(2026, 12, 25), new(2027, 1, 1), new(2027, 2, 9), new(2027, 6, 15)];
        Assert.All(days, day => Assert.Same(Scenario.Find(choice), Scenario.On(day)));
    }

    [Fact]
    public void Automatic_choice_follows_the_date()
    {
        Scenario.Use(Scenario.Automatic);

        // A escolha continua sendo o automático, e não o cenário do dia.
        Assert.Equal("automatic", Scenario.Choice);
        Assert.Equal("christmas", Scenario.On(new DateOnly(2026, 12, 26)).Id);
        Assert.Equal("new-year", Scenario.On(new DateOnly(2026, 12, 27)).Id);
        Assert.Equal("common", Scenario.On(new DateOnly(2027, 1, 3)).Id);
        Assert.Equal("carnival", Scenario.On(new DateOnly(2027, 2, 9)).Id);
        Assert.Equal("automatic", Scenario.Choice);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("from-the-future")]
    public void Missing_or_unknown_choice_is_the_regular_office(string? choice)
    {
        Scenario.Use(Scenario.Automatic);
        Scenario.Use(choice);

        Assert.Equal("common", Scenario.Choice);
        Assert.IsType<CommonOffice>(Scenario.On(new DateOnly(2026, 12, 25)));
    }
}
