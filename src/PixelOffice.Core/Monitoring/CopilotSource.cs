using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <summary>Sessões do Copilot CLI e os subagentes delas.</summary>
public sealed class CopilotSource(string directory, TimeProvider timeProvider) : LocalSource(timeProvider)
{
    public static string DefaultDirectory => FolderOf("COPILOT_HOME", ".copilot");

    protected override IEnumerable<LocalSession> FindSessions()
    {
        var folder = new DirectoryInfo(Path.Combine(directory, "session-state"));
        return folder.Exists
            ? folder.EnumerateDirectories().Select(FindSession).OfType<LocalSession>()
            : [];
    }

    protected override IEnumerable<Agent> ReadSession(LocalSession session)
    {
        var transcript = ReadTail(session.Transcript, path => new CopilotTranscript(path));
        if (AgentOf(session, transcript) is not { } agent)
        {
            return [];
        }

        var oldest = Now - AbandonedSubagentAfter;
        return transcript!.Subagents
            .Where(subagent => subagent.StartedAt >= session.StartedAt
                && (subagent.Activity.LastActivity ?? subagent.StartedAt) >= oldest)
            .Select(subagent => agent with
            {
                Key = $"{session.Key}/{subagent.Id}",
                IsSubagent = true,
                State = subagent.Activity.State,
                StartedAt = subagent.StartedAt,
                Type = subagent.Name,
                Model = subagent.Activity.Model,
            })
            .Prepend(agent);
    }

    private static LocalSession? FindSession(DirectoryInfo folder)
    {
        try
        {
            // inuse.<processo>.lock. A trava sobra no disco se o programa for morto.
            var transcript = Path.Combine(folder.FullName, "events.jsonl");
            var running = folder.EnumerateFiles("inuse.*.lock")
                .Where(file => int.TryParse(file.Name.Split('.')[1], out var pid) && IsRunning(pid, file.CreationTimeUtc))
                .MaxBy(file => file.CreationTimeUtc);
            if (running is null || !File.Exists(transcript))
            {
                return null;
            }

            var (project, name) = ReadWorkspace(Path.Combine(folder.FullName, "workspace.yaml"));
            return new LocalSession(
                $"copilot:{folder.Name}#{running.Name}", folder.Name, project, name, running.CreationTimeUtc, transcript);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Sessão removida durante a leitura.
            return null;
        }
    }

    private static (string Project, string Name) ReadWorkspace(string path)
    {
        if (!File.Exists(path))
        {
            return ("", "");
        }

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream);
        string? directory = null;
        string? name = null;
        while (reader.ReadLine() is { } line)
        {
            directory ??= ValueOf(line, "cwd: ");
            name ??= ValueOf(line, "name: ");
        }

        return (ProjectOf(directory), name ?? "");
    }

    /// <summary>Lê um valor simples de YAML. Um texto em bloco, de várias linhas, fica vazio.</summary>
    private static string? ValueOf(string line, string key)
    {
        if (!line.StartsWith(key, StringComparison.Ordinal))
        {
            return null;
        }

        var value = line[key.Length..].Trim();
        return value switch
        {
            ['|' or '>', ..] => "",
            ['\'', .. var text, '\''] => text.Replace("''", "'"),
            ['"', .. var text, '"'] => text.Replace("\\\"", "\"").Replace("\\\\", "\\"),
            _ => value,
        };
    }
}
