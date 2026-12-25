using System.ComponentModel;
using System.Diagnostics;
using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <param name="Key">Identifica a execução, diferente a cada vez que a sessão é aberta.</param>
/// <param name="Transcript">Caminho do transcript.</param>
public sealed record LocalSession(
    string Key, string Id, string Project, string Name, DateTimeOffset StartedAt, string Transcript);

/// <summary>Ferramenta que registra em arquivos as sessões abertas e o processo de cada uma.</summary>
public abstract class LocalSource(TimeProvider timeProvider) : AgentSource(timeProvider)
{
    private static readonly TimeSpan SessionInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan ClockTolerance = TimeSpan.FromSeconds(2);

    private IReadOnlyList<LocalSession> _sessions = [];
    private DateTimeOffset? _lastSearch;

    public override void Reset()
    {
        base.Reset();
        _sessions = [];
        _lastSearch = null;
    }

    protected override IEnumerable<Agent> ReadAgents()
    {
        if (_lastSearch is null || (Now - _lastSearch.Value).Duration() >= SessionInterval)
        {
            _sessions = [.. FindSessions()];
            _lastSearch = Now;
        }

        return _sessions.SelectMany(ReadSession);
    }

    /// <summary>Procura as sessões em execução que já receberam alguma mensagem.</summary>
    protected abstract IEnumerable<LocalSession> FindSessions();

    protected abstract IEnumerable<Agent> ReadSession(LocalSession session);

    /// <returns>O agente principal, ou <c>null</c> se a sessão ainda não foi usada.</returns>
    protected Agent? AgentOf(LocalSession session, TranscriptTail? tail)
    {
        if (tail?.Activity is not { LastActivity: { } last } activity)
        {
            return null;
        }

        // Um turno anterior a esta execução foi interrompido. Sem ação pendente, um turno parado há muito
        // tempo também foi: a interrupção nem sempre é registrada.
        var isActive = !activity.TurnEnded && last >= session.StartedAt
            && (activity.HasPending || Now - last < SleepAfter);
        return new Agent(
            session.Key,
            session.Project,
            session.Name,
            false,
            isActive ? activity.State : RestingState(last),
            session.StartedAt)
        {
            Model = activity.Model,
        };
    }

    /// <summary>
    /// Indica se o processo que abriu a sessão continua em execução. O Windows reutiliza os números de
    /// processo, então um que começou depois da sessão é outro programa.
    /// </summary>
    protected static bool IsRunning(int processId, DateTimeOffset sessionStart)
    {
        try
        {
            using var process = Process.GetProcessById(processId);
            return process.StartTime.ToUniversalTime() <= (sessionStart + ClockTolerance).UtcDateTime;
        }
        catch (Win32Exception)
        {
            // Existe, mas com privilégios maiores que os do PixelOffice.
            return true;
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return false;
        }
    }
}
