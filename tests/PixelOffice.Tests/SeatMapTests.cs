using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public class SeatMapTests
{
    private readonly FakeTime _time = new();
    private readonly SeatMap _seats;

    public SeatMapTests() => _seats = new SeatMap(_time);

    [Fact]
    public void Agent_keeps_seat_when_others_leave()
    {
        Assign(Session(1), Session(2), Session(3));

        var office = Assign(Session(3), Session(4));

        Assert.Equal("3", office.Seats[2]?.Key);
        Assert.Equal("4", office.Seats[0]?.Key);
        Assert.Null(office.Seats[1]);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(9, 3)]
    [InlineData(10, 4)]
    [InlineData(16, 4)]
    [InlineData(17, 5)]
    [InlineData(26, 6)]
    [InlineData(100, 10)]
    public void Office_has_the_smallest_size_with_a_seat_for_everyone(int agents, int size)
    {
        var office = Assign(Sessions(agents));

        Assert.Equal(size, office.Size);
        Assert.Equal(size * size, office.Seats.Count);
        Assert.Equal(agents, office.Seats.OfType<Agent>().DistinctBy(agent => agent.Key).Count());
    }

    [Fact]
    public void Sessions_sit_before_subagents()
    {
        var office = Assign([.. Sessions(2).Select(agent => agent with { IsSubagent = true }), Session(3)]);

        Assert.Equal(["3", "1", "2"], office.Seats.OfType<Agent>().Select(agent => agent.Key));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(30)]
    public void Everyone_keeps_row_column_and_variant_when_the_office_grows(int agents)
    {
        var before = Assign(Sessions(9));

        var after = Assign(Sessions(agents));

        for (var i = 0; i < before.Seats.Count; i++)
        {
            Assert.Equal(before.Seats[i], after.Seats[(i / 3 * after.Size) + (i % 3)]);
        }
    }

    [Fact]
    public void Office_shrinks_after_a_while_and_moves_only_who_lost_the_seat()
    {
        var full = Assign(Sessions(16));
        Agent[] remaining = [Session(1), Session(6), Session(16)];

        Assert.Equal(4, Assign(remaining).Size);
        _time.Now += SeatMap.ShrinkAfter - TimeSpan.FromSeconds(1);
        Assert.Equal(4, Assign(remaining).Size);
        _time.Now += TimeSpan.FromSeconds(1);
        var office = Assign(remaining);

        Assert.Equal(3, office.Size);
        Assert.Equal("1", office.Seats[0]?.Key);
        Assert.Equal("6", office.Seats[4]?.Key);
        Assert.Equal(VariantsOf(full, "1", "6", "16"), VariantsOf(office, "1", "6", "16"));
    }

    [Fact]
    public void Office_does_not_resize_repeatedly_when_the_count_oscillates()
    {
        Assign(Sessions(9));
        for (var i = 0; i < 30; i++)
        {
            Assert.Equal(4, Assign(Sessions(i % 2 == 0 ? 10 : 9)).Size);
            _time.Now += TimeSpan.FromSeconds(10);
        }
    }

    [Fact]
    public void Office_shrinks_only_to_a_size_that_was_enough_all_along()
    {
        Assign(Sessions(25));
        Assign(Sessions(9));
        _time.Now += TimeSpan.FromSeconds(20);
        Assign(Sessions(12));
        _time.Now += TimeSpan.FromSeconds(10);

        Assert.Equal(4, Assign(Sessions(9)).Size);
        Assert.Equal(4, Assign(Sessions(9)).Size);
        _time.Now += SeatMap.ShrinkAfter;
        Assert.Equal(3, Assign(Sessions(9)).Size);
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

    private static Agent[] Sessions(int count) => [.. Enumerable.Range(1, count).Select(Session)];

    private static Agent Session(int id) => new(
        id.ToString(), "projeto", "sessão", false, AgentState.Working, DateTimeOffset.UnixEpoch.AddMinutes(id));

    private OfficeSnapshot Assign(params Agent[] agents) => _seats.Assign(agents, DataStatus.Ready);
}
