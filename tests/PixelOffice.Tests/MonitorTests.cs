using PixelOffice.Core.Monitoring;
using PixelOffice.Core.Office;
using PixelOffice.Core.Storage;

namespace PixelOffice.Tests;

public sealed class MonitorTests : IDisposable
{
    private const string Id = "11111111-2222-3333-4444-555555555555";

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("pixeloffice-");
    private readonly FakeTime _time = new();
    private readonly ClaudeSource _claude;
    private readonly AgentMonitor _monitor;
    private AgentTools _tools = AgentTools.All;

    public MonitorTests()
    {
        _claude = new ClaudeSource(_root.FullName, _ => Task.FromResult<IReadOnlyList<ClaudeSession>?>(null), _time);
        _monitor = new AgentMonitor(
            _claude,
            new QwenSource(Path.Combine(_root.FullName, "qwen"), _time),
            new CopilotSource(Path.Combine(_root.FullName, "copilot"), _time),
            () => _tools,
            new AgentHistory(Path.Combine(_root.FullName, "PixelOffice"), _time),
            _time);
    }

    public void Dispose()
    {
        _monitor.Dispose();
        _root.Delete(recursive: true);
    }

    [Fact]
    public void Shows_every_open_session_with_project_and_name()
    {
        var agents = Show($$"""
            [{"sessionId":"{{Id}}","pid":1,"cwd":"C:\\repos\\alfa","name":"Sessão A","status":"busy","campoNovo":[1]},
             {"sessionId":"outra","pid":2,"cwd":"C:\\repos\\beta\\","status":"idle","startedAt":{{Now()}}},
             {"id":"fundo","cwd":"C:\\repos\\beta","state":"working"},
             {"semIdentificador":true}, 5]
            """);

        Assert.Equal(["alfa", "beta", "beta"], agents.Select(agent => agent.Project).Order());
        Assert.Equal("Sessão A", agents.Single(agent => agent.Project == "alfa").SessionName);
    }

    [Theory]
    [InlineData("permission prompt", AgentState.WaitingPermission)]
    [InlineData("sandbox request", AgentState.WaitingPermission)]
    [InlineData("input needed", AgentState.WaitingAnswer)]
    [InlineData("motivo futuro", AgentState.WaitingAnswer)]
    public void Waiting_overrides_the_current_action(string reason, AgentState expected)
    {
        WriteTranscript(Lines.Tool("Bash"));
        Assert.Equal(expected, Show(Session("waiting", reason)).Single().State);
        Assert.Equal(AgentState.Running, Show(Session("busy")).Single().State);
    }

    [Fact]
    public void Blocked_background_session_is_waiting() =>
        Assert.Equal(AgentState.WaitingAnswer, Show("""[{"id":"fundo","state":"blocked"}]""").Single().State);

    [Fact]
    public void Idle_session_appears_only_after_the_first_message()
    {
        Assert.Empty(Show(Session("idle")));
        Assert.Equal(DataStatus.Ready, _monitor.Snapshot.Status);
        Assert.Single(Show(Session("busy")));
        Assert.Single(Show(Session("waiting", "permission prompt")));

        WriteTranscript(Lines.Text("end_turn"));
        Assert.Single(Show(Session("idle")));
    }

    [Fact]
    public void Idle_session_sleeps_after_ten_minutes()
    {
        WriteTranscript(Lines.Text("end_turn"));
        _time.Now = Lines.Time + TimeSpan.FromMinutes(9.9);
        Assert.Equal(AgentState.Idle, Show(Session("idle")).Single().State);

        _time.Now = Lines.Time + TimeSpan.FromMinutes(10);
        Assert.Equal(AgentState.Sleeping, Show(Session("idle")).Single().State);
    }

    [Fact]
    public void Subagent_appears_while_active()
    {
        WriteTranscript(Lines.Tool("Agent"));
        var path = WriteSubagent("um", Lines.Tool("Grep"), """{"finished":false,"agentType":"analyst"}""");
        var nested = WriteSubagent(Path.Combine("workflows", "wf", "dois"), Lines.Tool("Edit"), "inválido");

        // Sem um arquivo de dados válido, o subagente só é aceito, como genérico, após alguns segundos.
        Assert.DoesNotContain(Show(Session("busy")), agent => agent.Key == nested);
        _time.Now += TimeSpan.FromSeconds(10);
        var agents = Show(Session("busy"));
        Assert.Equal(3, agents.Length);
        Assert.Equal(AgentState.Reading, agents.Single(agent => agent.Key == path).State);
        Assert.Equal("analyst", agents.Single(agent => agent.Key == path).Name);
        Assert.Equal("Sessão", agents.Single(agent => agent.Key == nested).SessionName);
        Assert.Equal("", agents.Single(agent => agent.Key == nested).Name);

        File.AppendAllText(path, Lines.Text("end_turn"));
        File.WriteAllText(Path.ChangeExtension(nested, ".meta.json"), """{"finished":true}""");
        Assert.False(Show(Session("busy")).Single().IsSubagent);
    }

    [Fact]
    public void Session_that_changes_folder_keeps_its_subagents()
    {
        WriteTranscript(Lines.Tool("Bash"));
        Assert.Single(Show(Session("busy")));

        // Ao entrar em outra worktree, o Claude Code leva a conversa para a pasta do novo projeto.
        var projects = Path.Combine(_root.FullName, "projects");
        Directory.Move(Path.Combine(projects, "C--repos-alfa"), Path.Combine(projects, "C--repos-alfa-nova"));
        WriteSubagent("um", Lines.Tool("Grep"), """{"agentType":"analyst"}""", "C--repos-alfa-nova");

        var agents = Show(Session("busy"));
        Assert.Equal(AgentState.Running, agents.Single(agent => !agent.IsSubagent).State);
        Assert.Equal("analyst", agents.Single(agent => agent.IsSubagent).Name);
    }

    [Fact]
    public void Abandoned_subagent_is_ignored()
    {
        WriteTranscript(Lines.Tool("Agent"));
        var path = WriteSubagent("um", Lines.Tool("Grep"), "{}");
        File.SetLastWriteTimeUtc(path, _time.Now.UtcDateTime.AddMinutes(-31));
        Assert.Single(Show(Session("busy")));
    }

    [Fact]
    public void Failure_keeps_data_for_thirty_seconds()
    {
        Show(Session("busy"));
        _time.Now += TimeSpan.FromSeconds(30);
        Assert.Single(Show("falha"));
        Assert.Equal(DataStatus.Ready, _monitor.Snapshot.Status);

        _time.Now += TimeSpan.FromSeconds(1);
        Assert.Empty(Show("falha"));
        Assert.Equal(DataStatus.Unavailable, _monitor.Snapshot.Status);

        Assert.Single(Show(Session("busy")));
        Assert.Equal(DataStatus.Ready, _monitor.Snapshot.Status);
    }

    [Fact]
    public void Snapshot_never_carries_transcript_content()
    {
        WriteTranscript(Lines.Tool("Bash") + Lines.Result(isError: true));
        var agent = Show(Session("busy")).Single();
        Assert.DoesNotContain("SEGREDO", agent.ToString());
    }

    [Fact]
    public void Disabled_tool_leaves_the_office_and_comes_back()
    {
        WriteCopilot();
        Assert.Equal(["alfa", "gama"], Projects(Show(Session("busy"))));

        _tools = AgentTools.Copilot | AgentTools.Qwen;
        Assert.Equal(["gama"], Projects(Refresh()));

        // Reativado, o Claude não mostra dados antigos nem tira da cena os agentes das outras ferramentas.
        _tools = AgentTools.All;
        Assert.Equal(["gama"], Projects(Refresh()));
        Assert.Equal(DataStatus.Ready, _monitor.Snapshot.Status);
        Assert.Equal(["alfa", "gama"], Projects(Show(Session("busy"))));

        _tools = AgentTools.None;
        Assert.Empty(Refresh());
        Assert.Equal(DataStatus.Disabled, _monitor.Snapshot.Status);
    }

    [Fact]
    public void Claude_failure_does_not_hide_the_other_tools()
    {
        WriteCopilot();
        Assert.Empty(Refresh());
        Assert.Equal(DataStatus.Loading, _monitor.Snapshot.Status);

        Assert.Equal(["gama"], Projects(Show("falha")));
        Assert.Equal(DataStatus.Ready, _monitor.Snapshot.Status);
    }

    [Fact]
    public void Disabled_claude_is_not_queried()
    {
        var queries = 0;
        var claude = new ClaudeSource(
            _root.FullName,
            _ =>
            {
                queries++;
                return Task.FromResult(SessionSource.Parse(Session("busy")));
            },
            _time);

        claude.Poll(enabled: false, CancellationToken.None);
        Assert.Equal(0, queries);

        claude.Poll(enabled: true, CancellationToken.None);
        Assert.Equal(1, queries);

        // O resultado que chega depois de desativar é descartado.
        claude.Poll(enabled: false, CancellationToken.None);
        Assert.False(claude.HasAnswered);
        Assert.Empty(claude.Read());
    }

    private static IEnumerable<string> Projects(Agent[] agents) => agents.Select(agent => agent.Project).Order();

    private void WriteCopilot()
    {
        var folder = _root.CreateSubdirectory(Path.Combine("copilot", "session-state", Id)).FullName;
        File.WriteAllText(Path.Combine(folder, "workspace.yaml"), "cwd: C:\\repos\\gama\n");
        File.WriteAllText(Path.Combine(folder, $"inuse.{Environment.ProcessId}.lock"), "");
        File.WriteAllText(
            Path.Combine(folder, "events.jsonl"),
            $$$"""{"type":"user.message","timestamp":"{{{_time.Now.AddSeconds(1):O}}}","data":{}}""" + "\n");
    }

    private string Session(string status, string reason = "") => $$"""
        [{"sessionId":"{{Id}}","pid":1,"cwd":"C:\\repos\\alfa","name":"Sessão","status":"{{status}}","waitingFor":"{{reason}}"}]
        """;

    private long Now() => _time.Now.ToUnixTimeMilliseconds();

    private Agent[] Show(string json)
    {
        _claude.UpdateSessions(SessionSource.Parse(json));
        return Refresh();
    }

    private Agent[] Refresh()
    {
        _monitor.Refresh();
        return _monitor.Snapshot.Seats.OfType<Agent>().ToArray();
    }

    private void WriteTranscript(string content)
    {
        var project = _root.CreateSubdirectory(Path.Combine("projects", "C--repos-alfa"));
        File.WriteAllText(Path.Combine(project.FullName, Id + ".jsonl"), content);
    }

    private string WriteSubagent(string name, string content, string meta, string project = "C--repos-alfa")
    {
        var folder = Path.Combine(_root.FullName, "projects", project, Id, "subagents");
        var path = Path.Combine(folder, Path.GetDirectoryName(name)!, $"agent-{Path.GetFileName(name)}.jsonl");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        File.WriteAllText(Path.ChangeExtension(path, ".meta.json"), meta);
        return path;
    }
}
