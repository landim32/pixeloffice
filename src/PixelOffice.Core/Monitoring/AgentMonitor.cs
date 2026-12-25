using PixelOffice.Core.Office;
using PixelOffice.Core.Storage;

namespace PixelOffice.Core.Monitoring;

/// <summary>Junta, em segundo plano, os agentes das ferramentas ativadas em um retrato do escritório.</summary>
public sealed class AgentMonitor(
    ClaudeSource claude,
    QwenSource qwen,
    CopilotSource copilot,
    Func<AgentTools> enabledTools,
    AgentHistory history,
    TimeProvider timeProvider) : IDisposable
{
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMilliseconds(500);

    private readonly CancellationTokenSource _stop = new();
    private readonly SeatMap _seats = new(timeProvider);
    private volatile OfficeSnapshot _snapshot = OfficeSnapshot.Loading;
    private Task? _loop;

    public OfficeSnapshot Snapshot => _snapshot;

    public void Start() => _loop ??= Task.Run(RunAsync);

    public void Dispose()
    {
        _stop.Cancel();
        _loop?.Wait(TimeSpan.FromMilliseconds(500));
    }

    /// <summary>Lê as novidades das ferramentas ativadas e publica um novo retrato.</summary>
    public void Refresh() => Refresh(enabledTools());

    private void Refresh(AgentTools tools)
    {
        var agents = new List<Agent>();
        foreach (var (tool, source) in new (AgentTools, AgentSource)[]
            { (AgentTools.Claude, claude), (AgentTools.Qwen, qwen), (AgentTools.Copilot, copilot) })
        {
            if (tools.HasFlag(tool))
            {
                agents.AddRange(source.Read());
            }
            else
            {
                source.Reset();
            }
        }

        var status = StatusOf(tools, agents.Count > 0);
        if (status != DataStatus.Loading)
        {
            _snapshot = _seats.Assign(history.Assign([.. agents.DistinctBy(agent => agent.Key)]), status);
        }
    }

    private DataStatus StatusOf(AgentTools tools, bool hasAgents)
    {
        if (tools == AgentTools.None)
        {
            return DataStatus.Disabled;
        }

        if (tools.HasFlag(AgentTools.Claude))
        {
            // Só na abertura: depois, reativar o Claude não pode tirar da cena os agentes das outras.
            if (!claude.HasAnswered && _snapshot.Status == DataStatus.Loading)
            {
                return DataStatus.Loading;
            }

            if (claude.HasFailed && !hasAgents)
            {
                return DataStatus.Unavailable;
            }
        }

        return DataStatus.Ready;
    }

    private async Task RunAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            try
            {
                var tools = enabledTools();
                claude.Poll(tools.HasFlag(AgentTools.Claude), _stop.Token);
                Refresh(tools);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Arquivo em uso ou removido: a próxima volta tenta de novo.
            }

            await Task.Delay(RefreshInterval, _stop.Token).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }

        await claude.WaitQueryAsync();
    }
}
