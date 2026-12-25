using System.Text.Json;
using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <summary>Transcript do Qwen Code, do agente principal ou de um subagente.</summary>
public sealed class QwenTranscript(string path) : TranscriptTail(path)
{
    // A maior parte das linhas é de telemetria e de cópias de arquivos, do tipo "system".
    protected override bool IsRelevant(ReadOnlySpan<byte> line) =>
        line.IndexOf("\"type\":\"system\""u8) < 0;

    protected override void Apply(JsonElement root)
    {
        var type = root.Text("type");
        if (type is not ("user" or "assistant" or "tool_result"))
        {
            return;
        }

        Activity.LastActivity = TimeOf(root) ?? Activity.LastActivity;
        var parts = root.Field("message")?.Items("parts") ?? [];
        switch (type)
        {
            case "user":
                Activity.StartTurn();
                break;
            case "assistant":
                Activity.Model = root.Text("model") ?? Activity.Model;
                var calls = parts.Select(part => part.Field("functionCall")).OfType<JsonElement>().ToArray();
                if (calls.Length == 0)
                {
                    Activity.EndTurn();
                    break;
                }

                Activity.TurnEnded = false;
                foreach (var call in calls)
                {
                    Activity.Start(call.Text("id"), ToolClassifier.Classify(call.Text("name")));
                }

                break;
            default:
                Finish(root, parts);
                break;
        }
    }

    private void Finish(JsonElement root, JsonElement[] parts)
    {
        foreach (var response in parts.Select(part => part.Field("functionResponse")).OfType<JsonElement>())
        {
            Activity.Finish(response.Text("id"));
        }

        switch (root.Field("toolCallResult")?.Text("status"))
        {
            case "cancelled":
                // O usuário recusou ou interrompeu a ação, e o turno para com ela.
                Activity.EndTurn();
                break;
            case "error":
                Activity.Fail();
                break;
            default:
                Activity.Continue();
                break;
        }
    }
}
