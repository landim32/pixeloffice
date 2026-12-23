using System.Globalization;
using System.Text.Json;
using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <summary>
/// Acompanha o fim de um transcript e guarda só o estado do agente. O conteúdo lido é descartado.
/// </summary>
public sealed class TranscriptTail(string path)
{
    public const int MaxReadBytes = 2 * 1024 * 1024;

    private readonly List<(string? Id, AgentState State)> _pending = [];
    private long _position;
    private bool _skipPartialLine;

    public AgentState State { get; private set; } = AgentState.Working;

    public DateTimeOffset? LastActivity { get; private set; }

    public bool TurnEnded { get; private set; }

    public void ReadNew()
    {
        using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var length = stream.Length;

        if (length < _position)
        {
            _position = 0;
            _skipPartialLine = false;
            _pending.Clear();
        }

        if (length - _position > MaxReadBytes)
        {
            _position = length - MaxReadBytes;
            _skipPartialLine = true;
        }

        if (length == _position)
        {
            return;
        }

        var buffer = new byte[length - _position];
        stream.Position = _position;
        var read = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);

        var start = 0;
        int lineLength;
        while ((lineLength = buffer.AsSpan(start, read - start).IndexOf((byte)'\n')) >= 0)
        {
            if (_skipPartialLine)
            {
                _skipPartialLine = false;
            }
            else
            {
                Apply(buffer.AsMemory(start, lineLength));
            }

            start += lineLength + 1;
        }

        // Uma linha ainda incompleta será relida quando terminar de ser escrita.
        _position += start;
    }

    private void Apply(ReadOnlyMemory<byte> line)
    {
        if (line.Span.IndexOf("\"assistant\""u8) < 0 && line.Span.IndexOf("\"user\""u8) < 0)
        {
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(line);
            Apply(document.RootElement);
        }
        catch (JsonException)
        {
            // Linha inválida: ignorada, conforme a constitution.
        }
    }

    private void Apply(JsonElement root)
    {
        var type = root.Text("type");
        if (type is not ("assistant" or "user") || root.IsTrue("isMeta")
            || root.Field("message") is not { ValueKind: JsonValueKind.Object } message)
        {
            return;
        }

        if (DateTimeOffset.TryParse(
            root.Text("timestamp"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var time))
        {
            LastActivity = time;
        }

        var blocks = message.Field("content") is { ValueKind: JsonValueKind.Array } content
            ? content.EnumerateArray().ToArray()
            : [];

        if (type == "assistant")
        {
            TurnEnded = message.Text("stop_reason") == "end_turn";
            if (TurnEnded)
            {
                _pending.Clear();
            }

            foreach (var block in blocks.Where(block => block.Text("type") == "tool_use"))
            {
                _pending.Add((block.Text("id"), ToolClassifier.Classify(block.Text("name"))));

                // Em um lote, a primeira ferramenta sem resultado é a que está em andamento.
                State = _pending[0].State;
            }

            return;
        }

        TurnEnded = false;
        var results = blocks.Where(block => block.Text("type") == "tool_result").ToArray();
        if (results.Length == 0)
        {
            _pending.Clear();
            State = AgentState.Working;
            return;
        }

        foreach (var result in results)
        {
            var id = result.Text("tool_use_id");
            _pending.RemoveAll(tool => tool.Id == id);
        }

        if (root.Text("toolDenialKind") is null && results.Any(result => result.IsTrue("is_error")))
        {
            State = AgentState.Error;
        }
        else if (State != AgentState.Error && _pending.Count > 0)
        {
            State = _pending[0].State;
        }
    }
}
