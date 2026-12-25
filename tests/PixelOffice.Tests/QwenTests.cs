using PixelOffice.Core.Monitoring;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public sealed class QwenTests : IDisposable
{
    private const string Id = "11111111-2222-3333-4444-555555555555";

    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("pixeloffice-");
    private readonly FakeTime _time = new();
    private readonly QwenSource _source;
    private readonly string _transcript;

    public QwenTests()
    {
        _source = new QwenSource(_root.FullName, _time);
        _transcript = Path.Combine(
            _root.CreateSubdirectory(Path.Combine("projects", "c--repos-alfa", "chats")).FullName, Id + ".jsonl");
        WriteSession(Environment.ProcessId, _time.Now);
    }

    public void Dispose() => _root.Delete(recursive: true);

    [Fact]
    public void Session_appears_after_the_first_message()
    {
        Assert.Empty(Read());
        Write("""{"type":"system","subtype":"slash_command"}""");
        Assert.Empty(Read());

        Write(Line("user", """{"text":"SEGREDO"}"""));
        var agent = Assert.Single(Read());
        Assert.Equal(("alfa", "Sessão", AgentState.Working), (agent.Project, agent.SessionName, agent.State));
        Assert.DoesNotContain("SEGREDO", agent.ToString());
    }

    [Fact]
    public void Shows_the_action_until_the_turn_ends()
    {
        Write(Line("user"), Call("edit", "a"), "quebrado", "[1]", """{"type":"assistant","message":7}"""[..20]);
        Assert.Equal(AgentState.Editing, State());

        Write(Result("a"), Call("read_file", "b"), Call("run_shell_command", "c"));
        Assert.Equal(AgentState.Reading, State());

        Write(Result("b"));
        Assert.Equal(AgentState.Running, State());

        Write(Result("c", "error"));
        Assert.Equal(AgentState.Error, State());

        Write(Call("ask_user_question", "d"));
        Assert.Equal(AgentState.WaitingAnswer, State());

        Write(Result("d"), Line("assistant", """{"text":"fim"}"""));
        Assert.Equal(AgentState.Idle, State());

        _time.Now += TimeSpan.FromMinutes(11);
        Assert.Equal(AgentState.Sleeping, State());
    }

    [Fact]
    public void Refused_action_ends_the_turn()
    {
        Write(Line("user"), Call("edit", "a"), Result("a", "cancelled"));
        Assert.Equal(AgentState.Idle, State());
    }

    [Fact]
    public void Interrupted_turn_sleeps_but_a_long_action_does_not()
    {
        Write(Line("user"));
        _time.Now += TimeSpan.FromMinutes(11);
        Assert.Equal(AgentState.Sleeping, State());

        Write(Call("run_shell_command", "a"));
        _time.Now += TimeSpan.FromMinutes(11);
        Assert.Equal(AgentState.Running, State());
    }

    [Fact]
    public void Turn_from_a_previous_run_is_not_in_progress()
    {
        Write(Line("user"), Call("edit", "a"));
        _time.Now += TimeSpan.FromMinutes(1);
        WriteSession(Environment.ProcessId, _time.Now);
        Assert.Equal(AgentState.Idle, State());
    }

    [Fact]
    public void Closed_session_leaves()
    {
        Write(Line("user"));
        Assert.Single(Read());

        WriteSession(int.MaxValue, _time.Now);
        Assert.Empty(Read());

        // Um processo iniciado depois da sessão só reutilizou o número.
        WriteSession(Environment.ProcessId, _time.Now.AddYears(-1));
        Assert.Empty(Read());

        File.WriteAllText(Path.Combine(_root.FullName, "sessions", "1.json"), "{");
        Assert.Empty(Read());
    }

    [Fact]
    public void Subagent_appears_while_running()
    {
        Write(Line("user"), Call("agent", "a"));
        var folder = _root.CreateSubdirectory(Path.Combine("projects", "c--repos-alfa", "subagents", Id)).FullName;
        var meta = Path.Combine(folder, "agent-um.meta.json");
        File.WriteAllText(Path.Combine(folder, "agent-um.jsonl"), Line("user") + "\n" + Call("glob", "b") + "\n");
        File.WriteAllText(meta, """{"agentType":"Explore","status":"running"}""");

        var agents = Read();
        Assert.Equal(AgentState.Planning, agents.Single(agent => !agent.IsSubagent).State);
        var subagent = agents.Single(agent => agent.IsSubagent);
        Assert.Equal(("Explore", "alfa", AgentState.Reading), (subagent.Name, subagent.Project, subagent.State));

        File.WriteAllText(meta, """{"agentType":"Explore","status":"completed"}""");
        Assert.False(Assert.Single(Read()).IsSubagent);
    }

    [Fact]
    public void Shows_the_model_of_the_session_and_of_the_subagent()
    {
        Write(Line("user"), Line("assistant", extra: ",\"model\":\"qwen-a\""));
        var folder = _root.CreateSubdirectory(Path.Combine("projects", "c--repos-alfa", "subagents", Id)).FullName;
        File.WriteAllText(Path.Combine(folder, "agent-um.jsonl"), Line("user") + "\n");
        File.WriteAllText(
            Path.Combine(folder, "agent-um.meta.json"), """{"agentType":"Explore","status":"running","model":"qwen-b"}""");

        Assert.Equal(
            [(false, "qwen-a"), (true, "qwen-b")],
            Read().Select(agent => (agent.IsSubagent, agent.Model)).Order());
    }

    private AgentState State() => Read().Single().State;

    private IReadOnlyList<Agent> Read()
    {
        // As sessões são procuradas a cada 2 segundos.
        _time.Now += TimeSpan.FromSeconds(3);
        return _source.Read();
    }

    private void Write(params string[] lines) => File.AppendAllLines(_transcript, lines);

    private void WriteSession(int process, DateTimeOffset startedAt) => File.WriteAllText(
        Path.Combine(_root.CreateSubdirectory("sessions").FullName, "1.json"),
        $$"""{"pid":{{process}},"sessionId":"{{Id}}","startedAt":{{startedAt.ToUnixTimeMilliseconds()}},"cwd":"C:\\repos\\alfa","name":"Sessão"}""");

    private string Line(string type, string part = "{}", string extra = "") =>
        $$$"""{"type":"{{{type}}}","timestamp":"{{{_time.Now:O}}}"{{{extra}}},"message":{"parts":[{{{part}}}]}}""";

    private string Call(string tool, string id) =>
        Line("assistant", $$$$"""{"functionCall":{"id":"{{{{id}}}}","name":"{{{{tool}}}}","args":{"x":"SEGREDO"}}}""");

    private string Result(string id, string status = "success") => Line(
        "tool_result",
        $$$"""{"functionResponse":{"id":"{{{id}}}"}}""",
        $$$""","toolCallResult":{"callId":"{{{id}}}","status":"{{{status}}}"}""");
}
