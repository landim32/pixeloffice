using System.Text.Json;
using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <param name="Id">Identificador da execução do subagente.</param>
/// <param name="Name">Tipo do subagente.</param>
public sealed record CopilotSubagent(string Id, string Name, DateTimeOffset StartedAt)
{
    public AgentActivity Activity { get; } = new();
}

/// <summary>
/// Eventos de uma sessão do Copilot CLI. Os dos subagentes ficam no mesmo arquivo e trazem <c>agentId</c>.
/// </summary>
public sealed class CopilotTranscript(string path) : TranscriptTail(path)
{
    private readonly Dictionary<string, CopilotSubagent> _subagents = [];
    private readonly HashSet<string> _withoutTools = [];

    public IReadOnlyCollection<CopilotSubagent> Subagents => _subagents.Values;

    protected override bool IsRelevant(ReadOnlySpan<byte> line) => line.Length > 0;

    protected override void Apply(JsonElement root)
    {
        if (root.Text("type") is not { } type || root.Field("data") is not { } data)
        {
            return;
        }

        var agentId = root.Text("agentId");
        var time = TimeOf(root);
        switch (type)
        {
            case "subagent.started":
                if ((agentId ?? data.Text("toolCallId")) is { } started && time is { } startedAt)
                {
                    _subagents[started] = new CopilotSubagent(started, data.Text("agentName") ?? "", startedAt);
                }

                return;
            case "subagent.completed" or "subagent.failed":
                _subagents.Remove(agentId ?? data.Text("toolCallId") ?? "");
                return;
            case "session.shutdown":
                _subagents.Clear();
                Activity.EndTurn();
                return;
        }

        var activity = agentId is null ? Activity : _subagents.GetValueOrDefault(agentId)?.Activity;
        if (activity is not null)
        {
            activity.Model = data.Text(type == "session.model_change" ? "newModel" : "model") ?? activity.Model;
        }

        if (activity is not null && Apply(activity, agentId ?? "", type, data))
        {
            activity.LastActivity = time ?? activity.LastActivity;
        }
    }

    /// <returns><c>false</c> se o evento não é uma atividade do agente.</returns>
    private bool Apply(AgentActivity activity, string agent, string type, JsonElement data)
    {
        switch (type)
        {
            case "user.message":
                activity.StartTurn();
                return true;
            case "assistant.turn_start":
                activity.TurnEnded = false;
                return true;
            case "assistant.message":
                // Um turno tem várias etapas; a última é a que não pede ferramentas.
                if (data.Items("toolRequests").Length == 0)
                {
                    _withoutTools.Add(agent);
                }
                else
                {
                    _withoutTools.Remove(agent);
                }

                return true;
            case "assistant.turn_end":
                if (_withoutTools.Contains(agent))
                {
                    activity.EndTurn();
                }

                return true;
            case "abort":
                activity.EndTurn();
                return true;
            case "session.error":
                activity.Fail();
                return true;
            case "tool.execution_start":
                activity.Start(data.Text("toolCallId"), ToolClassifier.Classify(data.Text("toolName")));
                return true;
            case "tool.execution_complete":
                Finish(activity, data);
                return true;
            case "permission.requested" when !data.IsTrue("resolvedByHook"):
                activity.Wait(data.Text("requestId"));
                return true;
            case "permission.completed":
                activity.StopWaiting(data.Text("requestId"));
                if (data.Field("result")?.Text("kind")?.StartsWith("denied", StringComparison.Ordinal) == true)
                {
                    // Uma recusa não é um erro: a falha da ação, registrada em seguida, é ignorada.
                    activity.Finish(data.Text("toolCallId"));
                    activity.Continue();
                }

                return true;
            default:
                return false;
        }
    }

    private static void Finish(AgentActivity activity, JsonElement data)
    {
        var id = data.Text("toolCallId");
        var failed = activity.IsPending(id) && data.Field("success") is { ValueKind: JsonValueKind.False };
        activity.Finish(id);
        if (failed)
        {
            activity.Fail();
        }
        else
        {
            activity.Continue();
        }
    }
}
