using Microsoft.Xna.Framework;

namespace PixelOffice.Art.Scenarios;

/// <summary>
/// Decoração do escritório. Tudo é desenhado antes das fileiras, e por isso fica atrás de móveis, pessoas
/// e textos, exceto <see cref="DrawDeparture"/>, que fica sobre os móveis do lugar vago e atrás de quem está
/// sentado. Lugares, móveis e pessoas não dependem do cenário.
/// </summary>
internal abstract class Scenario
{
    private static volatile Scenario _current = new CommonOffice();

    public static IReadOnlyList<Scenario> All { get; } =
        [_current, new ChristmasOffice(), new NewYearOffice(TimeProvider.System)];

    /// <summary>Cenário em vigor.</summary>
    public static Scenario Current => _current;

    /// <summary>Identificador gravado nas preferências.</summary>
    public abstract string Id { get; }

    /// <summary>Nome no idioma em vigor.</summary>
    public abstract string Name { get; }

    public static void Use(string? id) => _current = Find(id);

    /// <summary>O cenário pedido, ou o escritório comum se ele não existir.</summary>
    public static Scenario Find(string? id) => All.FirstOrDefault(scenario => scenario.Id == id) ?? All[0];

    /// <summary>Desenha o que só muda com a hora, vista pelas janelas.</summary>
    /// <param name="rows">Canto esquerdo e altura da mesa de cada lugar, por fileira.</param>
    /// <param name="time">Hora local, em minutos inteiros.</param>
    public abstract void DrawFixed(Canvas canvas, IReadOnlyList<Point[]> rows, TimeOnly time);

    /// <summary>Desenha o que se mexe. Os servidores piscam com comandos em execução.</summary>
    public virtual void DrawMoving(Canvas canvas, IReadOnlyList<Point[]> rows, int frame, bool commandsRunning)
    {
        Background.DrawLavaLamp(canvas, frame);
        Background.DrawServers(canvas, frame, commandsRunning);
    }

    /// <summary>Marca a saída de quem foi embora há pouco, sobre os móveis do lugar que ficou vago.</summary>
    /// <param name="seat">Canto esquerdo do lugar e altura da mesa.</param>
    public virtual void DrawDeparture(Canvas canvas, Point seat, Departure departure)
    {
    }

    /// <summary>Enfeita o gato.</summary>
    /// <param name="head">Canto esquerdo do alto da cabeça.</param>
    public virtual void DrawOnCat(Canvas canvas, Point head)
    {
    }
}
