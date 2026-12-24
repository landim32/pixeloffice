namespace PixelOffice.Core.Office;

/// <summary>
/// Agentes fictícios do Modo Teste. A quantidade cresce até <see cref="GrowthLimit"/> enquanto subagentes
/// entram e saem. Não é thread-safe: menu e jogo usam a mesma thread.
/// </summary>
public sealed class AgentSimulation
{
    public const int GrowthLimit = 25;
    public const int MaxAgents = 100;

    // Sempre sobra lugar para que os agentes principais continuem iniciando subagentes.
    private const int MinSubagents = 3;

    private static readonly TimeSpan StepInterval = TimeSpan.FromMilliseconds(500);

    // A posição na lista é o personagem.
    private static readonly string[] Projects =
    [
        "demo-store", "demo-api", "demo-blog", "demo-games", "demo-bank",
        "demo-maps", "demo-music", "demo-travel", "demo-school", "demo-gifts", "demo-metal", "demo-action",
        "demo-arcade",
    ];

    private static readonly string[] SubagentTypes =
    [
        "Explore", "Plan", "code-review", "qa-developer", "ux-designer",
        "analyst", "web-developer", "general-purpose", "devops-engineer", "gift-wrapper",
        "roadie", "field-scout", "playtester",
    ];

    // As ações repetidas são as mais comuns.
    private static readonly AgentState[] Work =
    [
        AgentState.Reading, AgentState.Reading, AgentState.Reading,
        AgentState.Editing, AgentState.Editing, AgentState.Editing, AgentState.Editing,
        AgentState.Running, AgentState.Running, AgentState.Running,
        AgentState.Working, AgentState.Working,
        AgentState.Planning,
    ];

    private readonly TimeProvider _timeProvider;
    private readonly Random _random;
    private readonly SeatMap _seats;
    private readonly List<Actor> _actors = [];
    private int _created;
    private int _mainsCreated;

    // Quantidade desejada: sobe aos poucos, e os agentes entram para alcançá-la.
    private int _target = 1;
    private DateTimeOffset _nextStep;
    private DateTimeOffset _nextGrowth;
    private DateTimeOffset _nextArrival;

    public AgentSimulation(TimeProvider timeProvider, Random random)
    {
        _timeProvider = timeProvider;
        _random = random;
        _seats = new SeatMap(timeProvider);
        var now = timeProvider.GetUtcNow();
        _nextStep = now + StepInterval;
        _nextGrowth = now + GrowthInterval();
        AddMain(now);
        Snapshot = Publish();
    }

    public OfficeSnapshot Snapshot { get; private set; }

    public bool CanAdd => _actors.Count < MaxAgents && Mains < MaxAgents - MinSubagents;

    public bool CanRemove => _actors.Count > 0;

    private int Mains => _actors.Count(actor => actor.Parent is null);

    /// <summary>Inclui um agente principal.</summary>
    public void Add()
    {
        if (CanAdd)
        {
            AddMain(_timeProvider.GetUtcNow());
            _target = Math.Min(MaxAgents, _target + 1);
            Snapshot = Publish();
        }
    }

    /// <summary>Retira o agente principal mais recente e os seus subagentes.</summary>
    public void Remove()
    {
        if (_actors.FindLast(actor => actor.Parent is null) is { } last)
        {
            _actors.RemoveAll(actor => actor == last || actor.Parent == last);
            _target = _actors.Count;
            Snapshot = Publish();
        }
    }

    /// <summary>Avança a simulação até o momento atual.</summary>
    public void Update()
    {
        var now = _timeProvider.GetUtcNow();
        if (now < _nextStep)
        {
            return;
        }

        _nextStep = now + StepInterval;
        foreach (var actor in _actors.Where(actor => actor.NextChange <= now).ToArray())
        {
            Advance(actor, now);
        }

        if (now >= _nextGrowth)
        {
            _nextGrowth = now + GrowthInterval();
            if (_target < Math.Min(MaxAgents, Math.Max(GrowthLimit, Mains + MinSubagents)))
            {
                _target++;
            }
        }

        if (_actors.Count < _target && now >= _nextArrival)
        {
            _nextArrival = now + Seconds(1, 3);
            if (Mains <= _actors.Count / 4)
            {
                AddMain(now);
            }
            else
            {
                AddSubagent(now);
            }
        }

        Snapshot = Publish();
    }

    private void Advance(Actor actor, DateTimeOffset now)
    {
        var state = actor.State;
        if (state is AgentState.Idle && _random.Next(2) == 0)
        {
            Change(actor, AgentState.Sleeping, now + Seconds(6, 15));
            return;
        }

        if (state is AgentState.Idle or AgentState.Sleeping)
        {
            StartTask(actor, now);
            return;
        }

        actor.StepsLeft--;
        var interrupted = state is AgentState.Error or AgentState.WaitingPermission or AgentState.WaitingAnswer;
        if (!interrupted)
        {
            if (actor.StepsLeft <= 0 && TryFinish(actor, now))
            {
                return;
            }

            var chance = _random.Next(100);
            if (chance < 10 && state is AgentState.Editing or AgentState.Running)
            {
                Change(actor, AgentState.Error, now + Seconds(2, 5));
                return;
            }

            if (chance >= 85 && actor.Parent is null)
            {
                var wait = _random.Next(2) == 0 ? AgentState.WaitingPermission : AgentState.WaitingAnswer;
                Change(actor, wait, now + Seconds(4, 10));
                return;
            }
        }

        var choices = Work.Where(work => work != state).ToArray();
        Change(actor, choices[_random.Next(choices.Length)], now + Seconds(3, 8));
    }

    private bool TryFinish(Actor actor, DateTimeOffset now)
    {
        if (actor.Parent is null)
        {
            if (_actors.Any(other => other.Parent == actor))
            {
                return false;
            }

            Change(actor, AgentState.Idle, now + Seconds(4, 9));
            return true;
        }

        // Um por vez: o próximo só termina depois que entrar outro no lugar deste.
        if (_actors.Count < _target)
        {
            return false;
        }

        _actors.Remove(actor);
        _nextArrival = now + Seconds(1, 3);
        return true;
    }

    private void AddMain(DateTimeOffset now)
    {
        var character = _mainsCreated++ % Projects.Length;
        Enter(new Actor(NextKey(), null, Projects[character], $"test-{_mainsCreated:00}", "", character, now), now);
    }

    private void AddSubagent(DateTimeOffset now)
    {
        // Só quem está no meio de uma tarefa pede ajuda; se não houver ninguém assim, um deles começa outra.
        var mains = _actors.Where(actor => actor.Parent is null).ToArray();
        var busy = mains.Where(actor => actor.StepsLeft > 0 && Work.Contains(actor.State)).ToArray();
        Actor parent;
        if (busy.Length > 0)
        {
            parent = busy[_random.Next(busy.Length)];
        }
        else
        {
            parent = mains[_random.Next(mains.Length)];
            StartTask(parent, now);
        }

        var character = _random.Next(SubagentTypes.Length);
        Enter(
            new Actor(NextKey(), parent, parent.Project, parent.SessionName, SubagentTypes[character], character, now),
            now);
    }

    private void Enter(Actor actor, DateTimeOffset now)
    {
        StartTask(actor, now);
        _actors.Add(actor);
    }

    private void StartTask(Actor actor, DateTimeOffset now)
    {
        actor.StepsLeft = _random.Next(5, 13);
        Change(actor, _random.Next(2) == 0 ? AgentState.Planning : AgentState.Reading, now + Seconds(3, 6));
    }

    private static void Change(Actor actor, AgentState state, DateTimeOffset nextChange)
    {
        actor.State = state;
        actor.NextChange = nextChange;
    }

    private string NextKey() => $"test-{_created++}";

    private TimeSpan GrowthInterval() => Seconds(5, 8);

    private TimeSpan Seconds(double min, double max) =>
        TimeSpan.FromSeconds(min + (_random.NextDouble() * (max - min)));

    private OfficeSnapshot Publish() => _seats.Assign(
        [
            .. _actors.Select(actor => new Agent(
                actor.Key, actor.Project, actor.SessionName, actor.Parent is not null, actor.State, actor.StartedAt)
            {
                Type = actor.Type,
                Character = actor.Character,
            }),
        ],
        DataStatus.Ready);

    private sealed class Actor(
        string key, Actor? parent, string project, string sessionName, string type, int character,
        DateTimeOffset startedAt)
    {
        public string Key => key;

        public Actor? Parent => parent;

        public string Project => project;

        public string SessionName => sessionName;

        public string Type => type;

        public int Character => character;

        public DateTimeOffset StartedAt => startedAt;

        public AgentState State { get; set; }

        public DateTimeOffset NextChange { get; set; }

        public int StepsLeft { get; set; }
    }
}
