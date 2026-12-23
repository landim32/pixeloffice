using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace PixelOffice.Core.Monitoring;

public enum SessionActivity
{
    Busy,
    Idle,
    WaitingPermission,
    WaitingAnswer,
}

public sealed record ClaudeSession(
    string Key,
    string? SessionId,
    string Project,
    string Name,
    SessionActivity Activity,
    DateTimeOffset StartedAt);

/// <summary>Lê as sessões abertas por <c>claude agents --json</c>, a interface documentada.</summary>
public static class SessionSource
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    /// <returns>As sessões, ou <c>null</c> se a consulta falhar.</returns>
    public static async Task<IReadOnlyList<ClaudeSession>?> ReadAsync(CancellationToken cancellationToken)
    {
        if (FindClaude() is not { } claude)
        {
            return null;
        }

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo(claude, ["agents", "--json"])
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            },
        };
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);

        try
        {
            process.Start();
            process.StandardInput.Close();
            var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            var error = process.StandardError.ReadToEndAsync(timeout.Token);
            await Task.WhenAll(output, error, process.WaitForExitAsync(timeout.Token)).ConfigureAwait(false);
            return process.ExitCode == 0 ? Parse(await output.ConfigureAwait(false)) : null;
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            return null;
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or IOException)
        {
            return null;
        }
    }

    public static IReadOnlyList<ClaudeSession>? Parse(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.ValueKind == JsonValueKind.Array
                ? document.RootElement.EnumerateArray()
                    .Select(ParseSession)
                    .OfType<ClaudeSession>()
                    .DistinctBy(session => session.Key)
                    .ToArray()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static ClaudeSession? ParseSession(JsonElement item)
    {
        var sessionId = item.Text("sessionId");
        var pid = item.Number("pid");
        if ((sessionId ?? item.Text("id") ?? pid?.ToString()) is not { } identity)
        {
            return null;
        }

        var startedAt = item.Number("startedAt") is { } milliseconds and >= 0 and < 253_402_300_800_000
            ? DateTimeOffset.FromUnixTimeMilliseconds(milliseconds)
            : DateTimeOffset.UnixEpoch;
        var project = Path.GetFileName((item.Text("cwd") ?? "").TrimEnd('\\', '/'));
        return new ClaudeSession(
            $"{identity}#{pid}",
            sessionId,
            project.Length > 0 ? project : "sem projeto",
            item.Text("name") ?? "",
            ParseActivity(item),
            startedAt);
    }

    private static SessionActivity ParseActivity(JsonElement item)
    {
        var status = item.Text("status");
        var state = item.Text("state");
        if (status == "waiting" || state == "blocked")
        {
            return item.Text("waitingFor") is "permission prompt" or "sandbox request"
                ? SessionActivity.WaitingPermission
                : SessionActivity.WaitingAnswer;
        }

        return status == "busy" || state == "working" ? SessionActivity.Busy : SessionActivity.Idle;
    }

    private static string? FindClaude()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var folders = (Environment.GetEnvironmentVariable("PATH") ?? "")
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Append(Path.Combine(home, ".local", "bin"))
            .Where(Path.IsPathFullyQualified);
        return folders
            .SelectMany(folder => new[] { Path.Combine(folder, "claude.exe"), Path.Combine(folder, "claude.cmd") })
            .FirstOrDefault(File.Exists);
    }
}
