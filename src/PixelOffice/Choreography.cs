using PixelOffice.Art;
using PixelOffice.Art.Characters;
using PixelOffice.Core.Office;

namespace PixelOffice;

/// <summary>
/// Compara cada retrato do escritório com quem está na cena e movimenta quem chega e quem sai: agentes
/// principais caminham pela lateral mais próxima, e subagentes sobem e descem por baixo da mesa, se a entrada
/// e saída rápida estiver ativada.
/// </summary>
internal sealed class Choreography
{
    private const double SeatsPerSecond = 1;
    private const double SecondsToSit = 0.4;
    private const double SecondsToAbduct = 3;

    // A coreografia não conhece o cenário: guarda cada saída pelo efeito mais longo.
    private static readonly double SecondsOfDeparture = Math.Max(Fireworks.Duration, Confetti.Duration);

    // Do primeiro lugar de cada lado até a pessoa ficar toda fora da cena, em lugares.
    private const double LeftMargin = 0.7;
    private const double RightMargin = 0.25;

    private readonly List<Person> _people = [];
    private readonly List<Departure> _departures = [];

    // Os agentes que já estavam em execução na primeira leitura aparecem sentados.
    private bool _animateArrivals;

    /// <summary>
    /// Se os subagentes usam a entrada e saída rápida, por baixo da mesa. Vale para os próximos movimentos: quem já
    /// começou a entrar ou sair termina do mesmo jeito.
    /// </summary>
    public bool QuickEntry { get; set; } = true;

    /// <summary>Quem está sentado em cada lugar.</summary>
    public IReadOnlyList<Agent?> Seated { get; private set; } = [];

    /// <summary>Há quantos segundos quem está em cada lugar assumiu a pose atual.</summary>
    public IReadOnlyList<double> PoseSeconds { get; private set; } = [];

    /// <summary>Quem está entrando ou saindo.</summary>
    public IReadOnlyList<Mover> Movers { get; private set; } = [];

    /// <summary>
    /// Quem começou a sair há pouco. Cada saída dura o tempo dos fogos ou do confete, mesmo que a pessoa já tenha
    /// sumido ou voltado.
    /// </summary>
    public IReadOnlyList<Departure> Departures { get; private set; } = [];

    /// <summary>Tira todos da cena sem animação.</summary>
    /// <param name="animateNext">Se os próximos a chegar entram animados, em vez de já sentados.</param>
    public void Clear(bool animateNext)
    {
        _people.Clear();
        _departures.Clear();
        Departures = [];
        _animateArrivals = animateNext;
    }

    /// <param name="elapsed">Segundos desde a chamada anterior.</param>
    public void Update(OfficeSnapshot office, double elapsed)
    {
        // Quem é desativado nas configurações vai embora andando; sem dados, todos somem.
        var hasData = office.Status is DataStatus.Ready or DataStatus.Disabled;
        if (!hasData)
        {
            Clear(animateNext: false);
        }

        AgeDepartures(office.Size, elapsed);
        Follow(office);
        _animateArrivals = hasData;

        foreach (var person in _people.Where(person => person.IsLeaving))
        {
            Leave(person, elapsed);
        }

        _people.RemoveAll(person => person.IsLeaving && person.IsOut(office.Size));
        foreach (var person in _people.Where(person => !person.IsLeaving))
        {
            Enter(person, elapsed);
        }

        var seated = new Agent?[office.Seats.Count];
        var poseSeconds = new double[office.Seats.Count];
        var movers = new List<Mover>();
        foreach (var person in _people)
        {
            var seat = (person.Row * office.Size) + person.Column;
            if (person is { IsLeaving: false, Sitting: >= 1 })
            {
                seated[seat] = person.Agent;
                poseSeconds[seat] = person.PoseSeconds;
                person.PoseSeconds += elapsed;
            }
            else
            {
                movers.Add(new Mover(
                    person.Agent, seat, person.FromLeft ? -person.Distance : person.Distance, person.Sitting,
                    FacesLeft: person.IsLeaving == person.FromLeft, person.Abduction, person.FromBelow));
            }
        }

        Seated = seated;
        PoseSeconds = poseSeconds;
        Movers = movers;
        Departures = [.. _departures];
    }

    private void AgeDepartures(int size, double elapsed)
    {
        for (var i = 0; i < _departures.Count; i++)
        {
            // O escritório pode ter encolhido durante os fogos ou o confete.
            var departure = _departures[i];
            _departures[i] = new Departure(
                Math.Min(departure.Row, size - 1), Math.Min(departure.Column, size - 1), departure.Seconds + elapsed);
        }

        _departures.RemoveAll(departure => departure.Seconds >= SecondsOfDeparture);
    }

    private static void Leave(Person person, double elapsed)
    {
        if (Character.Of(person.Agent).IsAbducted)
        {
            // Quem é abduzido fica onde está até o disco levá-lo.
            person.Abduction = Math.Min(1, person.Abduction + (elapsed / SecondsToAbduct));
        }
        else if (person.Sitting > 0)
        {
            person.Sitting = Math.Max(0, person.Sitting - (elapsed / person.SecondsToSit));
        }
        else
        {
            person.Distance += elapsed * SeatsPerSecond;
        }
    }

    private void Enter(Person person, double elapsed)
    {
        if (person.Distance > 0)
        {
            person.Distance = Math.Max(0, person.Distance - (elapsed * SeatsPerSecond));
        }
        else if (!_people.Any(other => other != person && other.Sitting > 0 && other.SharesChairWith(person)))
        {
            person.Sitting = Math.Min(1, person.Sitting + (elapsed / person.SecondsToSit));
        }
    }

    /// <summary>Atualiza quem continua, inclui quem chegou e põe para sair quem não está mais no retrato.</summary>
    private void Follow(OfficeSnapshot office)
    {
        var present = new HashSet<string>();
        for (var i = 0; i < office.Seats.Count; i++)
        {
            if (office.Seats[i] is not { } agent)
            {
                continue;
            }

            present.Add(agent.Key);
            var person = _people.Find(person => person.Agent.Key == agent.Key);
            var isNew = person is null;
            if (person is null)
            {
                person = new Person { Agent = agent };
                _people.Add(person);
            }

            if (person.Agent.State != agent.State || person.Sitting < 1)
            {
                person.PoseSeconds = 0;
            }

            person.Agent = agent;
            person.IsLeaving = false;
            person.Abduction = 0;
            if (isNew || !Character.Of(agent).Walks)
            {
                person.FromBelow = ComesFromBelow(agent);
            }

            if (person.FromBelow)
            {
                // Quem caminhava e trocou para um personagem que não caminha surge no próprio lugar.
                person.Distance = 0;
            }

            (person.Row, person.Column) = Math.DivRem(i, office.Size);
            if (isNew)
            {
                person.ChooseSide(office.Size);
                person.Distance = _animateArrivals && !person.FromBelow ? person.DistanceToExit(office.Size) : 0;
                person.Sitting = _animateArrivals ? 0 : 1;
                person.PoseSeconds = _animateArrivals ? 0 : double.PositiveInfinity;
            }
        }

        foreach (var person in _people.Where(person => !present.Contains(person.Agent.Key)))
        {
            // O escritório pode ter encolhido enquanto a pessoa saía.
            person.Row = Math.Min(person.Row, office.Size - 1);
            person.Column = Math.Min(person.Column, office.Size - 1);
            if (!person.IsLeaving && person.Sitting > 0)
            {
                person.ChooseSide(office.Size);
            }

            if (person is { IsLeaving: false, Sitting: >= 1 })
            {
                person.FromBelow = ComesFromBelow(person.Agent);
            }

            if (!person.IsLeaving)
            {
                _departures.Add(new Departure(person.Row, person.Column, Seconds: 0));
            }

            person.IsLeaving = true;
        }

        // Ao encolher, alguém já sentado pode ser levado para a cadeira de quem ainda está saindo.
        _people.RemoveAll(person => person is { IsLeaving: true, Sitting: > 0 }
            && _people.Exists(other => other is { IsLeaving: false, Sitting: > 0 } && other.SharesChairWith(person)));
    }

    private bool ComesFromBelow(Agent agent) =>
        (QuickEntry && agent.IsSubagent) || !Character.Of(agent).Walks;

    private sealed class Person
    {
        public required Agent Agent { get; set; }

        public int Row { get; set; }

        public int Column { get; set; }

        public bool FromLeft { get; private set; }

        /// <summary>Se a entrada ou a saída em andamento é por baixo da mesa.</summary>
        public bool FromBelow { get; set; }

        /// <summary>Caminho até a cadeira, em lugares.</summary>
        public double Distance { get; set; }

        /// <summary>De 0, em pé ou sob a mesa, a 1, sentado.</summary>
        public double Sitting { get; set; }

        /// <summary>Segundos sentado no estado atual; infinito para quem já estava aqui na abertura.</summary>
        public double PoseSeconds { get; set; }

        public bool IsLeaving { get; set; }

        /// <summary>De 0 a 1, o quanto da abdução já passou.</summary>
        public double Abduction { get; set; }

        public double SecondsToSit => FromBelow ? Character.Of(Agent).SecondsToRise : Choreography.SecondsToSit;

        public void ChooseSide(int size) => FromLeft = Column + LeftMargin <= size - Column + RightMargin;

        public double DistanceToExit(int size) => FromLeft ? Column + LeftMargin : size - Column + RightMargin;

        public bool IsOut(int size) => Character.Of(Agent).IsAbducted
            ? Abduction >= 1
            : Sitting <= 0 && (FromBelow || Distance >= DistanceToExit(size));

        public bool SharesChairWith(Person other) => (Row, Column) == (other.Row, other.Column);
    }
}
