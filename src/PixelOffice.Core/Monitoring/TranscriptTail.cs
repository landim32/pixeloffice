using System.Globalization;
using System.Text.Json;

namespace PixelOffice.Core.Monitoring;

/// <summary>
/// Acompanha o fim de um transcript e guarda só o estado do agente. O conteúdo lido é descartado.
/// </summary>
public abstract class TranscriptTail(string path)
{
    public const int MaxReadBytes = 2 * 1024 * 1024;

    private long _position;
    private bool _skipPartialLine;

    /// <summary>Atividade do agente principal do transcript.</summary>
    public AgentActivity Activity { get; } = new();

    public void ReadNew()
    {
        using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var length = stream.Length;

        if (length < _position)
        {
            _position = 0;
            _skipPartialLine = false;
            Activity.ForgetPending();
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

    /// <summary>Descarta, sem interpretar, as linhas que não informam o estado do agente.</summary>
    protected abstract bool IsRelevant(ReadOnlySpan<byte> line);

    protected abstract void Apply(JsonElement root);

    protected static DateTimeOffset? TimeOf(JsonElement root) =>
        DateTimeOffset.TryParse(
            root.Text("timestamp"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var time)
            ? time
            : null;

    private void Apply(ReadOnlyMemory<byte> line)
    {
        if (!IsRelevant(line.Span))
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
}
