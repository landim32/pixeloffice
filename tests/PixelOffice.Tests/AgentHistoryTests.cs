using PixelOffice.Core.Office;
using PixelOffice.Core.Storage;

namespace PixelOffice.Tests;

public sealed class AgentHistoryTests : IDisposable
{
    private static readonly DateTimeOffset Start = new(2026, 12, 23, 12, 0, 0, TimeSpan.Zero);

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("pixeloffice-");
    private readonly FakeTime _time = new() { Now = Start.AddHours(1) };

    private string File => Path.Combine(_root.FullName, "agents.json");

    public void Dispose() => _root.Delete(recursive: true);

    [Fact]
    public void Agent_keeps_its_character_after_a_restart_in_any_project()
    {
        var first = Run(Open(), Subagent("dotnet-developer", project: "alfa"));

        for (var i = 0; i < 20; i++)
        {
            Assert.Equal(first, Run(Open(), Subagent("Dotnet-Developer", project: "beta", minute: i)));
        }

        Assert.Single(Open().List());
    }

    [Fact]
    public void Session_and_subagent_with_the_same_name_are_different_agents()
    {
        Open().Assign([Session("analyst"), Subagent("analyst")]);

        Assert.Equal([false, true], Open().List().Select(record => record.IsSubagent).Order());
    }

    [Fact]
    public void Draw_prefers_the_least_used_characters()
    {
        var agents = Open().Assign([.. Enumerable.Range(0, 2 * Agent.CharacterCount).Select(i => Subagent($"tipo-{i}"))]);

        Assert.All(agents.GroupBy(agent => agent.Character), group => Assert.Equal(2, group.Count()));
        Assert.Equal(Agent.CharacterCount, agents.Select(agent => agent.Character).Distinct().Count());
    }

    [Fact]
    public void List_shows_the_most_recent_run_first()
    {
        var history = Open();
        history.Assign([Session("alfa", 1), Session("beta", 2)]);
        history.Assign([Session("alfa", 3)]);

        Assert.Equal(["alfa", "beta"], history.List().Select(record => record.Name));
        Assert.Equal(Start.AddMinutes(3), history.List()[0].LastRun);
    }

    [Fact]
    public void Deleted_agent_returns_only_with_a_new_run()
    {
        var office = Open();
        var running = Subagent("analyst");
        var before = Run(office, running);

        // A exclusão ocorre em outro processo.
        Assert.True(Open().TryDelete(Open().List().Single()));

        Assert.Equal(before, Run(office, running));
        Assert.Equal(before, Run(Open(), running));
        Assert.Empty(Open().List());

        var next = Subagent("analyst", minute: 90);
        var agents = office.Assign([running, next]);
        Assert.Equal(before, agents[0].Character);
        Assert.Equal(agents[1].Character, office.List().Single().Character);
    }

    [Fact]
    public void Deleted_agent_leaves_the_file_when_its_last_run_ends()
    {
        var office = Open();
        office.Assign([Subagent("analyst"), Session("alfa")]);
        office.TryDelete(office.List().Single(record => record.IsSubagent));
        Assert.Contains("analyst", System.IO.File.ReadAllText(File));

        office.Assign([Session("alfa")]);

        Assert.DoesNotContain("analyst", System.IO.File.ReadAllText(File));
        Assert.Equal("alfa", office.List().Single().Name);
    }

    [Fact]
    public void Chosen_character_reaches_running_and_future_instances()
    {
        var office = Open();
        var running = Subagent("analyst");
        var chosen = (office.Assign([running, Session("alfa")])[0].Character + 1) % Agent.CharacterCount;
        var other = office.List().Single(record => record.Name == "alfa");

        // A escolha ocorre em outro processo.
        Assert.True(Open().TrySetCharacter(Open().List().Single(record => record.IsSubagent), chosen));

        Assert.Equal(chosen, Run(office, running));
        Assert.Equal(chosen, Run(Open(), Subagent("analyst", minute: 90)));
        Assert.Contains(other, Open().List());
    }

    [Fact]
    public void Change_with_the_same_size_and_time_is_noticed()
    {
        var office = Open();
        Run(office, Session("alfa"));
        Assert.True(office.TrySetCharacter(office.List().Single(), 1));
        Assert.Equal(1, office.List().Single().Character);
        var written = System.IO.File.GetLastWriteTimeUtc(File);

        // Outro processo grava dentro da mesma marcação do relógio.
        Assert.True(Open().TrySetCharacter(office.List().Single(), 2));
        System.IO.File.SetLastWriteTimeUtc(File, written);

        Assert.Equal(2, office.List().Single().Character);
    }

    [Fact]
    public void Agent_stays_listed_when_the_deletion_cannot_be_saved()
    {
        var history = Open();
        Run(history, Session("alfa"));
        System.IO.File.SetAttributes(File, FileAttributes.ReadOnly);
        try
        {
            Assert.False(history.TryDelete(history.List().Single()));
            Assert.Single(history.List());
        }
        finally
        {
            System.IO.File.SetAttributes(File, FileAttributes.Normal);
        }
    }

    [Fact]
    public void Deleting_one_agent_does_not_change_the_others()
    {
        var history = Open();
        history.Assign([Subagent("um"), Subagent("dois"), Subagent("tres")]);
        var others = history.List().Where(record => record.Name != "dois").ToArray();

        history.TryDelete(history.List().Single(record => record.Name == "dois"));

        Assert.Equal(others, history.List());
    }

    [Fact]
    public async Task Simultaneous_programs_do_not_lose_each_other_agents()
    {
        var programs = Enumerable.Range(0, 8).Select(program => Task.Run(() =>
        {
            var history = Open();
            for (var i = 0; i < 5; i++)
            {
                history.Assign([Subagent($"{program}-{i}"), Subagent("comum")]);
            }
        }));
        await Task.WhenAll(programs);

        Assert.Equal(41, Open().List().Count);
    }

    [Theory]
    [InlineData("{ inválido")]
    [InlineData("""{"outro":"formato"}""")]
    public void Unreadable_file_is_kept_as_a_copy(string content)
    {
        System.IO.File.WriteAllText(File, content);

        Run(Open(), Session("alfa"));

        Assert.Single(Open().List());
        Assert.Equal(content, System.IO.File.ReadAllText(Path.ChangeExtension(File, ".corrupt.json")));
    }

    [Fact]
    public void Record_with_unknown_character_is_drawn_again()
    {
        System.IO.File.WriteAllText(
            File, """[{"Name":"alfa","Character":42,"Novo":1},{"Character":1},null]""");

        Assert.InRange(Run(Open(), Session("alfa")), 0, Agent.CharacterCount - 1);
        Assert.Equal("alfa", Open().List().Single().Name);
    }

    [Fact]
    public void Without_permission_to_save_characters_last_until_the_program_closes()
    {
        // Um arquivo no lugar da pasta impede qualquer gravação.
        var blocked = Path.Combine(_root.FullName, "bloqueada");
        System.IO.File.WriteAllText(blocked, "");
        var history = new AgentHistory(blocked, _time);

        var first = Run(history, Session("alfa"));

        Assert.Equal(first, Run(history, Session("alfa")));
        Assert.Single(history.List());

        System.IO.File.Delete(blocked);
        _time.Now += TimeSpan.FromMinutes(1);
        Run(history, Session("alfa"));
        Assert.Equal(first, new AgentHistory(blocked, _time).List().Single().Character);
    }

    [Fact]
    public void Shows_the_model_of_the_latest_run()
    {
        var history = Open();
        history.Assign([Session("alfa", 1)]);
        Assert.Null(history.List().Single().Model);

        // A ordem das instâncias não importa, e uma sem modelo não apaga o que já se sabe.
        history.Assign([Session("alfa", 3) with { Model = "novo" }, Session("alfa", 2) with { Model = "antigo" }]);
        history.Assign([Session("alfa", 2) with { Model = "antigo" }]);
        history.Assign([Session("alfa", 4)]);
        Assert.Equal("novo", Open().List().Single().Model);
    }

    [Fact]
    public void Reads_a_file_from_a_version_without_models()
    {
        System.IO.File.WriteAllText(
            File, """[{"Name":"alfa","IsSubagent":false,"Character":5,"LastRun":"2026-12-23T12:00:00+00:00"}]""");

        var record = Open().List().Single();
        Assert.Equal((5, null), (record.Character, record.Model));
    }

    [Fact]
    public void File_never_carries_the_session_name()
    {
        Run(Open(), Session("alfa") with { SessionName = "SEGREDO" });

        Assert.DoesNotContain("SEGREDO", System.IO.File.ReadAllText(File));
    }

    private static int Run(AgentHistory history, Agent agent) => history.Assign([agent]).Single().Character;

    private static Agent Session(string project, int minute = 0) =>
        new(Guid.NewGuid().ToString(), project, "", false, AgentState.Working, Start.AddMinutes(minute));

    private static Agent Subagent(string type, string project = "alfa", int minute = 0) =>
        Session(project, minute) with { IsSubagent = true, Type = type };

    private AgentHistory Open() => new(_root.FullName, _time);
}
