using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class SeatMapTests
{
    private readonly SeatMap _seats = new();

    [Fact]
    public void Agent_keeps_seat_when_others_leave()
    {
        Assign(Session(1), Session(2), Session(3));

        var office = Assign(Session(3), Session(4));

        Assert.Equal("3", office.Seats[2]?.Key);
        Assert.Equal("4", office.Seats[0]?.Key);
        Assert.Null(office.Seats[1]);
    }

    [Fact]
    public void Sessions_come_before_subagents_and_the_rest_is_counted()
    {
        var subagents = Enumerable.Range(1, 6).Select(i => Session(i) with { IsSubagent = true });
        var sessions = Enumerable.Range(7, 6).Select(i => Session(i));

        var office = Assign([.. subagents, .. sessions]);

        Assert.Equal(6, office.Seats.Count(agent => agent is { IsSubagent: false }));
        Assert.Equal(3, office.Seats.Count(agent => agent is { IsSubagent: true }));
        Assert.Equal(3, office.Overflow);
    }

    [Fact]
    public void Waiting_session_takes_a_seat_without_moving_the_others()
    {
        var agents = Enumerable.Range(1, 10).Select(i => Session(i)).ToArray();
        var before = Assign(agents);
        Assert.DoesNotContain(before.Seats, agent => agent?.Key == "10");

        agents[9] = agents[9] with { State = AgentState.WaitingPermission };
        var after = Assign(agents);

        Assert.Contains(after.Seats, agent => agent?.Key == "10");
        Assert.Equal(8, before.Seats.Zip(after.Seats).Count(pair => pair.First?.Key == pair.Second?.Key));
        Assert.Equal(1, after.Overflow);
    }

    [Fact]
    public void Visible_agents_never_share_a_character()
    {
        var office = Assign([.. Enumerable.Range(1, 12).Select(Session)]);

        Assert.Equal(Enumerable.Range(0, SeatMap.MaxVisibleAgents), office.Seats.Select(agent => agent!.Character).Order());
    }

    [Fact]
    public void Agent_keeps_character_when_its_state_and_the_others_change()
    {
        var before = Assign([.. Enumerable.Range(1, 9).Select(Session)]);

        var after = Assign([.. Enumerable.Range(5, 9).Select(id => Session(id) with { State = AgentState.Error })]);

        foreach (var agent in after.Seats.Where(agent => int.Parse(agent!.Key) <= 9))
        {
            Assert.Equal(before.Seats.Single(old => old!.Key == agent!.Key)!.Character, agent!.Character);
        }

        Assert.Equal(9, after.Seats.Select(agent => agent!.Character).Distinct().Count());
    }

    [Fact]
    public void Session_gets_the_same_character_after_a_restart_regardless_of_seat()
    {
        // O valor fixo garante que a escolha não muda de uma execução para outra.
        var first = Assign(Session(7)).Seats[0]!.Character;
        Assert.Equal(6, first);

        var restarted = new SeatMap();
        restarted.Assign([Session(1)], DataStatus.Ready);
        var office = restarted.Assign([Session(1), Session(7)], DataStatus.Ready);

        Assert.Equal(first, office.Seats[1]!.Character);
    }

    private static Agent Session(int id) => new(
        id.ToString(), "projeto", "sessão", false, AgentState.Working, DateTimeOffset.UnixEpoch.AddMinutes(id));

    private OfficeSnapshot Assign(params Agent[] agents) => _seats.Assign(agents, DataStatus.Ready);
}
