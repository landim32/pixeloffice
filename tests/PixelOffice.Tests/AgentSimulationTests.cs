using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class AgentSimulationTests
{
    private const int StepsPerSecond = 4;

    private static readonly AgentState[] Work =
    [
        AgentState.Planning, AgentState.Reading, AgentState.Editing, AgentState.Running, AgentState.Working,
    ];

    private readonly FakeTime _time = new();

    public static TheoryData<int> Seeds => [1, 2, 3, 4, 5, 6, 7, 8];

    [Fact]
    public void Starts_with_one_main_agent()
    {
        var agent = Assert.Single(Agents(Start(1)));
        Assert.False(agent.IsSubagent);
        Assert.Contains(agent.State, new[] { AgentState.Planning, AgentState.Reading });
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void Always_grows_to_25_and_stays_near_it(int seed)
    {
        var counts = Run(Start(seed), minutes: 30).Select(agents => agents.Length).ToArray();

        var full = Array.IndexOf(counts, 25);
        Assert.InRange(full / (double)StepsPerSecond, 120, 240);
        const int window = 30 * StepsPerSecond;
        Assert.All(Enumerable.Range(0, full - window + 1), i => Assert.True(counts[i + window] > counts[i]));
        Assert.All(counts[full..], count => Assert.InRange(count, 20, 25));
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void Subagents_keep_starting_and_finishing(int seed)
    {
        var minutes = Run(Start(seed), minutes: 30).Chunk(60 * StepsPerSecond).ToArray();
        Assert.All(minutes[2..], minute =>
        {
            var moments = minute.Select(agents => Keys(agents, subagents: true)).ToArray();
            var pairs = moments.Zip(moments.Skip(1)).ToArray();
            Assert.Contains(pairs, pair => pair.Second.Except(pair.First).Any());
            Assert.Contains(pairs, pair => pair.First.Except(pair.Second).Any());
        });
    }

    [Theory]
    [MemberData(nameof(Seeds))]
    public void Actions_follow_a_plausible_order(int seed)
    {
        var last = new Dictionary<string, AgentState>();
        var changed = new Dictionary<string, int>();
        var seen = new HashSet<AgentState>();
        var mains = new HashSet<string>();
        var step = 0;
        foreach (var agents in Run(Start(seed), minutes: 30))
        {
            step++;
            Assert.Superset(mains, Keys(agents, subagents: false));
            mains = Keys(agents, subagents: false);
            foreach (var agent in agents)
            {
                var isNew = !last.TryGetValue(agent.Key, out var previous);
                if (isNew || previous != agent.State)
                {
                    Assert.True(IsPlausible(isNew ? null : previous, agent), $"{previous} → {agent.State}");
                    last[agent.Key] = agent.State;
                    changed[agent.Key] = step;
                }

                Assert.InRange(step - changed[agent.Key], 0, 60 * StepsPerSecond);
                if (step <= 10 * 60 * StepsPerSecond)
                {
                    seen.Add(agent.State);
                }
            }

            Assert.All(agents.Where(agent => agent.IsSubagent), subagent =>
            {
                var parent = Assert.Single(agents, a => !a.IsSubagent && a.SessionName == subagent.SessionName);
                Assert.Equal(parent.Project, subagent.Project);
                Assert.False(parent.State is AgentState.Idle or AgentState.Sleeping);
            });
        }

        Assert.Equal(Enum.GetValues<AgentState>(), seen.Order());
    }

    [Fact]
    public void Each_test_is_different_and_uses_every_character()
    {
        var first = Run(Start(1), minutes: 5).ToArray();
        var second = Run(Start(2), minutes: 5).ToArray();

        Assert.NotEqual(States(first), States(second));
        Assert.Equal(Agent.CharacterCount, first.SelectMany(a => a).Select(a => a.Character).Distinct().Count());
    }

    [Fact]
    public void Adding_passes_the_growth_limit_and_expands_the_office()
    {
        var simulation = Start(1);
        _ = Run(simulation, minutes: 5).Count();
        while (Agents(simulation).Length < 25)
        {
            Tick(simulation);
        }

        simulation.Add();

        Assert.Equal(26, Agents(simulation).Length);
        Assert.Equal(6, simulation.Snapshot.Size);
        Assert.All(Run(simulation, minutes: 5), agents => Assert.InRange(agents.Length, 25, 26));
    }

    [Fact]
    public void Removing_takes_the_newest_main_agent_and_its_subagents()
    {
        var simulation = Start(1);
        _ = Run(simulation, minutes: 5).Count();
        while (simulation.CanRemove)
        {
            var before = Agents(simulation);
            var newest = before.Where(agent => !agent.IsSubagent).MaxBy(agent => agent.StartedAt)!;
            simulation.Remove();
            Assert.Equal(
                before.Where(agent => agent.SessionName != newest.SessionName).Select(agent => agent.Key).Order(),
                Agents(simulation).Select(agent => agent.Key).Order());
        }

        Assert.Empty(Agents(simulation));
        simulation.Remove();
        Assert.Equal(25, Run(simulation, minutes: 5).Max(agents => agents.Length));
    }

    [Fact]
    public void Never_passes_100_and_still_has_subagents()
    {
        var simulation = Start(1);
        for (var i = 0; i < 150; i++)
        {
            simulation.Add();
        }

        Assert.False(simulation.CanAdd);
        var last = Run(simulation, minutes: 10).Select(agents =>
        {
            Assert.InRange(agents.Length, 90, 100);
            return Keys(agents, subagents: true);
        }).ToArray();
        Assert.True(last.SelectMany(keys => keys).Distinct().Count() > 3);
    }

    [Fact]
    public void Adding_many_main_agents_does_not_prevent_subagents()
    {
        var simulation = Start(1);
        for (var i = 0; i < 30; i++)
        {
            simulation.Add();
        }

        var subagents = Run(simulation, minutes: 5).SelectMany(agents => Keys(agents, subagents: true)).Distinct();
        Assert.True(subagents.Count() > 3);
    }

    private static bool IsPlausible(AgentState? previous, Agent agent) => agent.State switch
    {
        AgentState.Error => previous is AgentState.Editing or AgentState.Running,
        AgentState.WaitingPermission or AgentState.WaitingAnswer or AgentState.Idle =>
            !agent.IsSubagent && previous is { } work && Work.Contains(work),
        AgentState.Sleeping => previous is AgentState.Idle,
        AgentState.Planning or AgentState.Reading => true,
        _ => previous is not (null or AgentState.Idle or AgentState.Sleeping),
    };

    private static Agent[] Agents(AgentSimulation simulation) => [.. simulation.Snapshot.Seats.OfType<Agent>()];

    private static HashSet<string> Keys(Agent[] agents, bool subagents) =>
        [.. agents.Where(agent => agent.IsSubagent == subagents).Select(agent => agent.Key)];

    private static IEnumerable<string> States(Agent[][] moments) =>
        moments.Select(agents => string.Join(',', agents.Select(agent => agent.State)));

    private AgentSimulation Start(int seed) => new(_time, new Random(seed));

    private void Tick(AgentSimulation simulation)
    {
        _time.Now += TimeSpan.FromSeconds(1.0 / StepsPerSecond);
        simulation.Update();
    }

    private IEnumerable<Agent[]> Run(AgentSimulation simulation, int minutes)
    {
        for (var i = 0; i < minutes * 60 * StepsPerSecond; i++)
        {
            Tick(simulation);
            yield return Agents(simulation);
        }
    }
}
