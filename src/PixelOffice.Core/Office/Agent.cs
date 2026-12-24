namespace PixelOffice.Core.Office;

public enum AgentState
{
    Editing,
    Reading,
    Planning,
    Running,
    Working,
    Error,
    WaitingPermission,
    WaitingAnswer,
    Idle,
    Sleeping,
}

public sealed record Agent(
    string Key,
    string Project,
    string SessionName,
    bool IsSubagent,
    AgentState State,
    DateTimeOffset StartedAt)
{
    /// <summary>Personagem que representa o agente, definido pelo <see cref="SeatMap"/>.</summary>
    public int Character { get; init; }

    public bool IsWaiting => State is AgentState.WaitingPermission or AgentState.WaitingAnswer;
}
