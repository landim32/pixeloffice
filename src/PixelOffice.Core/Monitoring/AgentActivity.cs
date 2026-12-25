using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

/// <summary>O que um agente está fazendo, conforme as ações que começaram e terminaram.</summary>
public sealed class AgentActivity
{
    private readonly List<(string? Id, AgentState State)> _pending = [];
    private readonly HashSet<string> _permissions = [];
    private AgentState _action = AgentState.Working;

    public AgentState State => _permissions.Count > 0 ? AgentState.WaitingPermission : _action;

    public DateTimeOffset? LastActivity { get; set; }

    /// <summary>Último modelo de IA informado.</summary>
    public string Model { get; set; } = "";

    public bool TurnEnded { get; set; }

    public bool HasPending => _pending.Count > 0 || _permissions.Count > 0;

    public bool IsPending(string? id) => _pending.Any(action => action.Id == id);

    public void StartTurn()
    {
        TurnEnded = false;
        ForgetPending();
        _action = AgentState.Working;
    }

    public void EndTurn()
    {
        TurnEnded = true;
        ForgetPending();
    }

    public void ForgetPending()
    {
        _pending.Clear();
        _permissions.Clear();
    }

    public void Start(string? id, AgentState state)
    {
        _pending.Add((id, state));

        // Em um lote, a primeira ação sem resultado é a que está em andamento.
        _action = _pending[0].State;
    }

    public void Finish(string? id) => _pending.RemoveAll(action => action.Id == id);

    /// <summary>Registra um pedido de permissão ao usuário.</summary>
    public void Wait(string? request) => _permissions.Add(request ?? "");

    public void StopWaiting(string? request) => _permissions.Remove(request ?? "");

    public void Fail() => _action = AgentState.Error;

    /// <summary>Volta à ação ainda em andamento, se houver. Um erro dura até a próxima ação.</summary>
    public void Continue()
    {
        if (_action != AgentState.Error && _pending.Count > 0)
        {
            _action = _pending[0].State;
        }
    }
}
