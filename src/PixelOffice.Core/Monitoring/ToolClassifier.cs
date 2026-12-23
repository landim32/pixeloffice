using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

public static class ToolClassifier
{
    public static AgentState Classify(string? toolName) => toolName switch
    {
        "Edit" or "Write" or "NotebookEdit" => AgentState.Editing,
        "Read" or "Grep" or "Glob" or "WebFetch" or "WebSearch" or "ToolSearch" => AgentState.Reading,
        "Agent" or "Task" or "Workflow" or "EnterPlanMode" or "ExitPlanMode" or "TodoWrite"
            or "TaskCreate" or "TaskUpdate" => AgentState.Planning,
        "Bash" or "PowerShell" => AgentState.Running,
        _ => AgentState.Working,
    };
}
