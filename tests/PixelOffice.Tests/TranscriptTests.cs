using PixelOffice.Core.Monitoring;
using PixelOffice.Core.Office;

namespace PixelOffice.Tests;

public sealed class TranscriptTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();

    public void Dispose() => File.Delete(_path);

    [Theory]
    [InlineData("Write", AgentState.Editing)]
    [InlineData("Grep", AgentState.Reading)]
    [InlineData("Agent", AgentState.Planning)]
    [InlineData("PowerShell", AgentState.Running)]
    [InlineData("mcp__exemplo__acao", AgentState.Working)]
    [InlineData("write_file", AgentState.Editing)]
    [InlineData("apply_patch", AgentState.Editing)]
    [InlineData("grep_search", AgentState.Reading)]
    [InlineData("view", AgentState.Reading)]
    [InlineData("task", AgentState.Planning)]
    [InlineData("run_shell_command", AgentState.Running)]
    [InlineData("powershell", AgentState.Running)]
    [InlineData("ask_user_question", AgentState.WaitingAnswer)]
    [InlineData("ask_user", AgentState.WaitingAnswer)]
    [InlineData(null, AgentState.Working)]
    public void Classifies_tools(string? tool, AgentState expected) =>
        Assert.Equal(expected, ToolClassifier.Classify(tool));

    [Fact]
    public void Waits_for_the_line_to_be_complete()
    {
        var tail = new ClaudeTranscript(_path);
        var line = Lines.Tool("Edit");
        File.AppendAllText(_path, line[..40]);
        tail.ReadNew();
        Assert.Equal(AgentState.Working, tail.Activity.State);

        File.AppendAllText(_path, line[40..]);
        tail.ReadNew();
        Assert.Equal(AgentState.Editing, tail.Activity.State);
    }

    [Fact]
    public void Ignores_invalid_and_unknown_lines()
    {
        var tail = Read(
            Lines.Tool("Read"),
            "{\"type\":\"assistant\", quebrado\n",
            "[\"user\"]\n",
            "{\"type\":\"user\",\"message\":42}\n",
            "{\"type\":\"assistant\",\"message\":{\"content\":[7,{\"type\":\"tool_use\",\"name\":7}]},\"timestamp\":3}\n",
            Lines.Tool("Read"),
            "{\"type\":\"api-request-blob\",\"message\":{\"role\":\"assistant\",\"content\":[{\"type\":\"tool_use\",\"name\":\"Bash\"}]}}\n",
            "{\"type\":\"futuro\",\"role\":\"user\"}\n");

        Assert.Equal(AgentState.Reading, tail.Activity.State);
        Assert.Equal(Lines.Time, tail.Activity.LastActivity);
    }

    [Fact]
    public void Error_lasts_until_the_next_action()
    {
        var tail = Read(Lines.Tool("Bash"), Lines.Result(isError: true), Lines.Text("tool_use"));
        Assert.Equal(AgentState.Error, tail.Activity.State);

        File.AppendAllText(_path, Lines.Tool("Edit"));
        tail.ReadNew();
        Assert.Equal(AgentState.Editing, tail.Activity.State);
    }

    [Fact]
    public void Keeps_the_last_real_model()
    {
        const string Message = """{"type":"assistant","message":{"model":"MODELO","content":[]}}""" + "\n";
        var transcript = Read(Message.Replace("MODELO", "claude-a"), Message.Replace("MODELO", "claude-b"),
            Message.Replace("MODELO", "<synthetic>"), Lines.Text("end_turn"));
        Assert.Equal("claude-b", transcript.Activity.Model);
    }

    [Fact]
    public void Batch_shows_the_tool_in_progress()
    {
        var tail = Read(Lines.Tool("Bash", "a"), Lines.Tool("Read", "b"));
        Assert.Equal(AgentState.Running, tail.Activity.State);

        File.AppendAllText(_path, Lines.Result(isError: false, id: "a"));
        tail.ReadNew();
        Assert.Equal(AgentState.Reading, tail.Activity.State);
    }

    [Fact]
    public void Permission_denied_is_not_an_error()
    {
        var tail = Read(Lines.Tool("Bash"), Lines.Result(isError: true, denied: true));
        Assert.Equal(AgentState.Running, tail.Activity.State);
    }

    [Fact]
    public void Restarts_when_the_file_shrinks()
    {
        var tail = Read(Lines.Tool("Bash"), Lines.Tool("Bash"));
        File.WriteAllText(_path, Lines.Tool("Read"));
        tail.ReadNew();
        Assert.Equal(AgentState.Reading, tail.Activity.State);
    }

    [Fact]
    public void Reads_only_the_end_of_large_files()
    {
        var filler = "{\"type\":\"attachment\",\"x\":\"" + new string('a', TranscriptTail.MaxReadBytes) + "\"}\n";
        var tail = Read(Lines.Tool("Edit"), filler, Lines.Tool("Bash"));
        Assert.Equal(AgentState.Running, tail.Activity.State);
    }

    [Fact]
    public void Does_not_block_the_writer()
    {
        using var writer = new FileStream(
            _path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
        writer.Write(System.Text.Encoding.UTF8.GetBytes(Lines.Tool("Edit")));
        writer.Flush();

        var tail = new ClaudeTranscript(_path);
        tail.ReadNew();
        Assert.Equal(AgentState.Editing, tail.Activity.State);
    }

    private ClaudeTranscript Read(params string[] lines)
    {
        File.WriteAllText(_path, string.Concat(lines));
        var tail = new ClaudeTranscript(_path);
        tail.ReadNew();
        return tail;
    }
}
