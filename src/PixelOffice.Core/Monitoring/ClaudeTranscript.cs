using System.Text.Json;

namespace PixelOffice.Core.Monitoring;

/// <summary>Transcript do Claude Code.</summary>
public sealed class ClaudeTranscript(string path) : TranscriptTail(path)
{
    protected override bool IsRelevant(ReadOnlySpan<byte> line) =>
        line.IndexOf("\"assistant\""u8) >= 0 || line.IndexOf("\"user\""u8) >= 0;

    protected override void Apply(JsonElement root)
    {
        var type = root.Text("type");
        if (type is not ("assistant" or "user") || root.IsTrue("isMeta")
            || root.Field("message") is not { ValueKind: JsonValueKind.Object } message)
        {
            return;
        }

        Activity.LastActivity = TimeOf(root) ?? Activity.LastActivity;
        var blocks = message.Items("content");
        if (type == "assistant")
        {
            // As mensagens criadas pelo próprio Claude Code, como as de erro, trazem "<synthetic>".
            if (message.Text("model") is { } model && !model.StartsWith('<'))
            {
                Activity.Model = model;
            }

            Activity.TurnEnded = message.Text("stop_reason") == "end_turn";
            if (Activity.TurnEnded)
            {
                Activity.ForgetPending();
            }

            foreach (var block in blocks.Where(block => block.Text("type") == "tool_use"))
            {
                Activity.Start(block.Text("id"), ToolClassifier.Classify(block.Text("name")));
            }

            return;
        }

        var results = blocks.Where(block => block.Text("type") == "tool_result").ToArray();
        if (results.Length == 0)
        {
            Activity.StartTurn();
            return;
        }

        Activity.TurnEnded = false;
        foreach (var result in results)
        {
            Activity.Finish(result.Text("tool_use_id"));
        }

        if (root.Text("toolDenialKind") is null && results.Any(result => result.IsTrue("is_error")))
        {
            Activity.Fail();
        }
        else
        {
            Activity.Continue();
        }
    }
}
