using PixelOffice.Core.Monitoring;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public sealed class CopilotTests : IDisposable
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory("pixeloffice-");
    private readonly FakeTime _time = new();
    private readonly CopilotSource _source;
    private readonly string _session;

    public CopilotTests()
    {
        _source = new CopilotSource(_root.FullName, _time);
        _session = _root.CreateSubdirectory(Path.Combine("session-state", "sessao")).FullName;
        File.WriteAllText(
            Path.Combine(_session, "workspace.yaml"), "id: sessao\ncwd: C:\\repos\\alfa\nname: 'It''s: ok'\n");
        File.WriteAllText(Lock(Environment.ProcessId), "");
    }

    public void Dispose() => _root.Delete(recursive: true);

    [Fact]
    public void Session_appears_after_the_first_message()
    {
        Assert.Empty(Read());
        Write(Event("session.start"), Event("system.message"));
        Assert.Empty(Read());

        Write(Event("user.message", """{"content":"SEGREDO"}"""));
        var agent = Assert.Single(Read());
        Assert.Equal(("alfa", "It's: ok", AgentState.Working), (agent.Project, agent.SessionName, agent.State));
        Assert.DoesNotContain("SEGREDO", agent.ToString());
    }

    [Fact]
    public void Shows_the_action_until_the_turn_ends()
    {
        Write(Event("user.message"), Event("assistant.turn_start"), Message(tools: true), Start("create", "a"));
        Write("quebrado", "[1]", """{"type":"tool.execution_start"}""", """{"type":"futuro","data":3}""");
        Assert.Equal(AgentState.Editing, State());

        // O fim de uma etapa que pediu ferramentas não é o fim do turno.
        Write(Complete("a"), Event("assistant.turn_end"));
        Assert.Equal(AgentState.Editing, State());

        Write(Event("assistant.turn_start"), Message(tools: true), Start("powershell", "b"), Complete("b", success: false));
        Assert.Equal(AgentState.Error, State());

        Write(Start("ask_user", "c"));
        Assert.Equal(AgentState.WaitingAnswer, State());

        Write(Complete("c"), Event("assistant.turn_end"), Event("assistant.turn_start"), Message(tools: false));
        Write(Event("assistant.turn_end"));
        Assert.Equal(AgentState.Idle, State());

        _time.Now += TimeSpan.FromMinutes(11);
        Assert.Equal(AgentState.Sleeping, State());
    }

    [Fact]
    public void Waits_for_permission_and_a_refusal_is_not_an_error()
    {
        Write(Event("user.message"), Message(tools: true), Start("powershell", "a"));
        Write(Event("permission.requested", """{"requestId":"p"}"""));
        _time.Now += TimeSpan.FromMinutes(30);
        Assert.Equal(AgentState.WaitingPermission, State());

        Write(Event("permission.completed", """{"requestId":"p","toolCallId":"a","result":{"kind":"denied-by-user"}}"""));
        Write(Complete("a", success: false));
        Assert.Equal(AgentState.Running, State());
    }

    [Fact]
    public void Permission_resolved_by_a_hook_does_not_wait()
    {
        Write(Event("user.message"), Start("powershell", "a"));
        Write(Event("permission.requested", """{"requestId":"h","resolvedByHook":true}"""));
        Assert.Equal(AgentState.Running, State());
    }

    [Theory]
    [InlineData("abort")]
    [InlineData("session.shutdown")]
    public void Interruption_ends_the_turn(string type)
    {
        Write(Event("user.message"), Start("edit", "a"), Event(type));
        Assert.Equal(AgentState.Idle, State());
    }

    [Fact]
    public void Lock_left_by_a_closed_program_is_ignored()
    {
        Write(Event("user.message"));
        Assert.Single(Read());

        File.Delete(Lock(Environment.ProcessId));
        File.WriteAllText(Lock(int.MaxValue), "");
        File.WriteAllText(Path.Combine(_session, "inuse.x.lock"), "");
        Assert.Empty(Read());

        File.WriteAllText(Lock(Environment.ProcessId), "");
        File.SetCreationTimeUtc(Lock(Environment.ProcessId), DateTime.UtcNow.AddYears(-1));
        Assert.Empty(Read());
    }

    [Fact]
    public void Subagent_has_its_own_action()
    {
        Write(Event("user.message"), Start("task", "t"));
        Write(Event("subagent.started", """{"toolCallId":"t","agentName":"explore"}""", agent: "s"));
        Write(Start("grep", "g", agent: "s"), Start("edit", "x", agent: "desconhecido"));

        var agents = Read();
        Assert.Equal(2, agents.Count);
        Assert.Equal(AgentState.Planning, agents.Single(agent => !agent.IsSubagent).State);
        var subagent = agents.Single(agent => agent.IsSubagent);
        Assert.Equal(("explore", "alfa", AgentState.Reading), (subagent.Name, subagent.Project, subagent.State));

        Write(Event("subagent.completed", """{"toolCallId":"t"}""", agent: "s"));
        Assert.False(Assert.Single(Read()).IsSubagent);
    }

    [Fact]
    public void Shows_the_model_of_the_session_and_of_the_subagent()
    {
        Write(Event("user.message"), Event("session.model_change", """{"newModel":"modelo-a"}"""));
        Write(Event("subagent.started", """{"toolCallId":"t","agentName":"explore"}""", agent: "s"));
        Assert.Equal("", Read().Single(agent => agent.IsSubagent).Model);

        Write(Event("assistant.turn_start", """{"model":"modelo-b"}""", agent: "s"));
        Assert.Equal(
            [(false, "modelo-a"), (true, "modelo-b")],
            Read().Select(agent => (agent.IsSubagent, agent.Model)).Order());
    }

    private AgentState State() => Read().Single().State;

    private IReadOnlyList<Agent> Read()
    {
        // As sessões são procuradas a cada 2 segundos.
        _time.Now += TimeSpan.FromSeconds(3);
        return _source.Read();
    }

    private string Lock(int process) => Path.Combine(_session, $"inuse.{process}.lock");

    private void Write(params string[] lines) =>
        File.AppendAllLines(Path.Combine(_session, "events.jsonl"), lines);

    private string Event(string type, string data = "{}", string? agent = null) =>
        $$"""{"type":"{{type}}","timestamp":"{{_time.Now.AddSeconds(1):O}}",{{(agent is null ? "" : $"\"agentId\":\"{agent}\",")}}"data":{{data}}}""";

    private string Message(bool tools) =>
        Event("assistant.message", $$"""{"content":"SEGREDO","toolRequests":[{{(tools ? "{}" : "")}}]}""");

    private string Start(string tool, string id, string? agent = null) => Event(
        "tool.execution_start",
        $$$"""{"toolCallId":"{{{id}}}","toolName":"{{{tool}}}","arguments":{"command":"SEGREDO"}}""",
        agent);

    private string Complete(string id, bool success = true) => Event(
        "tool.execution_complete", $$"""{"toolCallId":"{{id}}","success":{{(success ? "true" : "false")}}}""");
}
