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
    public void Instances_with_the_same_character_use_every_variant_before_repeating()
    {
        var office = Assign([.. Enumerable.Range(1, 5).Select(Session), Session(6) with { Character = 1 }]);

        Assert.Equal([0, 1, 2, 0, 1, 0], office.Seats.OfType<Agent>().Select(agent => agent.Variant));
    }

    [Fact]
    public void Instance_keeps_its_variant_and_a_newcomer_takes_the_free_one()
    {
        Assign(Session(1), Session(2), Session(3));

        Assert.Equal([1, 2], VariantsOf(Assign(Session(2), Session(3)), "2", "3"));
        Assert.Equal([1, 2, 0], VariantsOf(Assign(Session(2), Session(3), Session(4)), "2", "3", "4"));
    }

    [Fact]
    public void Instances_that_change_character_use_the_free_variants()
    {
        var other = Session(3) with { Character = 1 };
        Assign(Session(1), Session(2), other);

        var changed = new[] { Session(1) with { Character = 1 }, Session(2) with { Character = 1 }, other };
        var office = Assign(changed);

        Assert.Equal([1, 2, 0], VariantsOf(office, "1", "2", "3"));
        Assert.Equal(office.Seats, Assign(changed).Seats);
    }

    private static IEnumerable<int> VariantsOf(OfficeSnapshot office, params string[] keys) =>
        keys.Select(key => office.Seats.Single(agent => agent?.Key == key)!.Variant);

    private static Agent Session(int id) => new(
        id.ToString(), "projeto", "sessão", false, AgentState.Working, DateTimeOffset.UnixEpoch.AddMinutes(id));

    private OfficeSnapshot Assign(params Agent[] agents) => _seats.Assign(agents, DataStatus.Ready);
}
