namespace PixelOffice.Core.Office;

/// <summary>Ferramentas cujos agentes o PixelOffice mostra.</summary>
[Flags]
public enum AgentTools
{
    None = 0,
    Claude = 1,
    Qwen = 2,
    Copilot = 4,
    All = Claude | Qwen | Copilot,
}
