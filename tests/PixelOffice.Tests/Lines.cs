namespace PixelOffice.Tests;

/// <summary>Linhas fictícias no formato dos transcripts.</summary>
internal static class Lines
{
    public static readonly DateTimeOffset Time = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private const string Stamp = "\"timestamp\":\"2026-01-01T12:00:00.000Z\"";

    public static string Tool(string name, string id = "t") =>
        $$$"""{"type":"assistant",{{{Stamp}}},"message":{"stop_reason":"tool_use","content":[{"type":"tool_use","id":"{{{id}}}","name":"{{{name}}}","input":{"command":"SEGREDO"}}]}}""" + "\n";

    public static string Text(string stopReason) =>
        $$$"""{"type":"assistant",{{{Stamp}}},"message":{"stop_reason":"{{{stopReason}}}","content":[{"type":"text","text":"SEGREDO"}]}}""" + "\n";

    public static string Result(bool isError, bool denied = false, string id = "t") =>
        $$$"""{"type":"user",{{{Stamp}}},{{{(denied ? "\"toolDenialKind\":\"user\"," : "")}}}"message":{"content":[{"type":"tool_result","tool_use_id":"{{{id}}}","is_error":{{{(isError ? "true" : "false")}}},"content":"SEGREDO"}]}}""" + "\n";
}
