using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <summary>Sessões do Qwen Code e os subagentes delas.</summary>
public sealed class QwenSource(string directory, TimeProvider timeProvider) : LocalSource(timeProvider)
{
    public static string DefaultDirectory => FolderOf("QWEN_HOME", ".qwen");

    protected override IEnumerable<LocalSession> FindSessions()
    {
        var folder = new DirectoryInfo(Path.Combine(directory, "sessions"));
        return folder.Exists
            ? folder.EnumerateFiles("*.json").Select(file => ReadSession(file.FullName)).OfType<LocalSession>()
            : [];
    }

    protected override IEnumerable<Agent> ReadSession(LocalSession session)
    {
        if (AgentOf(session, ReadTail(session.Transcript, path => new QwenTranscript(path))) is not { } agent)
        {
            return [];
        }

        // projects/<projeto>/chats/<id>.jsonl e projects/<projeto>/subagents/<id>/
        var project = Path.GetDirectoryName(Path.GetDirectoryName(session.Transcript))!;
        return ReadSubagents(
            Path.Combine(project, "subagents", session.Id),
            agent,
            metadata => metadata.Text("status") is { } status && status != "running",
            path => new QwenTranscript(path)).Prepend(agent);
    }

    private LocalSession? ReadSession(string path) => ReadJson(path, root =>
    {
        if (root.Text("sessionId") is not { } id
            || root.Number("pid") is not ({ } pid and > 0 and <= int.MaxValue)
            || root.Number("startedAt") is not ({ } milliseconds and >= 0 and < 253_402_300_800_000))
        {
            return null;
        }

        var startedAt = DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
        return IsRunning((int)pid, startedAt)
            && FindTranscript(Path.Combine(directory, "projects"), "chats", id) is { } transcript
            ? new LocalSession(
                $"qwen:{id}#{pid}", id, ProjectOf(root.Text("cwd")), root.Text("name") ?? "", startedAt, transcript)
            : null;
    });
}
