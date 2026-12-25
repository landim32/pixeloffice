using PixelOffice.Core.Monitoring;
using PixelOffice.Core.Office;

namespace PixelOffice;

/// <summary>De onde vêm os agentes da cena: das ferramentas monitoradas ou, no Modo Teste, da simulação.</summary>
internal sealed class OfficeSource : IDisposable
{
    private readonly Func<AgentMonitor> _createMonitor;
    private AgentMonitor? _monitor;

    public OfficeSource(Func<AgentMonitor> createMonitor)
    {
        _createMonitor = createMonitor;
        StopTest();
    }

    /// <summary>Simulação em andamento, ou <c>null</c> se os agentes são os reais.</summary>
    public AgentSimulation? Simulation { get; private set; }

    public OfficeSnapshot Snapshot => Simulation?.Snapshot ?? _monitor!.Snapshot;

    public void StartTest()
    {
        _monitor?.Dispose();
        _monitor = null;
        Simulation ??= new AgentSimulation(TimeProvider.System, Random.Shared);
    }

    /// <summary>Volta aos agentes reais com um monitor novo, sem dados anteriores ao teste.</summary>
    public void StopTest()
    {
        Simulation = null;
        if (_monitor is null)
        {
            _monitor = _createMonitor();
            _monitor.Start();
        }
    }

    public void Dispose() => _monitor?.Dispose();
}
