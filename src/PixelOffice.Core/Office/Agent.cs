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
    public const int CharacterCount = 13;
    public const int VariantCount = 3;

    /// <summary>Tipo do subagente, como <c>dotnet-developer</c>; vazio se não informado.</summary>
    public string Type { get; init; } = "";

    /// <summary>
    /// O que identifica o agente entre execuções: o tipo do subagente ou o projeto da sessão principal.
    /// </summary>
    public string Name => IsSubagent ? Type : Project;

    /// <summary>Modelo de IA em uso, como <c>claude-opus-5-6</c>; vazio se ainda não informado.</summary>
    public string Model { get; init; } = "";

    /// <summary>Personagem que representa o agente, guardado no histórico.</summary>
    public int Character { get; init; }

    /// <summary>Visual do personagem, definido pelo <see cref="SeatMap"/> para cada instância.</summary>
    public int Variant { get; init; }

    public bool IsWaiting => State is AgentState.WaitingPermission or AgentState.WaitingAnswer;

    public bool IsResting => State is AgentState.Idle or AgentState.Sleeping;
}
