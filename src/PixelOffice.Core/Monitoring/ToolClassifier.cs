using PixelOffice.Core.Office;

namespace PixelOffice.Core.Monitoring;

public static class ToolClassifier
{
    public static AgentState Classify(string? toolName) => toolName switch
    {
        // Claude Code
        "Edit" or "Write" or "NotebookEdit" => AgentState.Editing,
        "Read" or "Grep" or "Glob" or "WebFetch" or "WebSearch" or "ToolSearch" => AgentState.Reading,
        "Agent" or "Task" or "Workflow" or "EnterPlanMode" or "ExitPlanMode" or "TodoWrite"
            or "TaskCreate" or "TaskUpdate" => AgentState.Planning,
        "Bash" or "PowerShell" => AgentState.Running,

        // Qwen Code e Copilot CLI
        "edit" or "edit_file" or "write_file" or "notebook_edit" or "create" or "apply_patch"
            or "str_replace_editor" => AgentState.Editing,
        "read_file" or "read_many_files" or "list_directory" or "glob" or "grep" or "grep_search" or "rg" or "view"
            or "web_fetch" or "web_search" or "tool_search" => AgentState.Reading,
        "agent" or "task" or "todo_write" or "update_todo" or "enter_plan_mode" => AgentState.Planning,
        "run_shell_command" or "bash" or "powershell" or "read_bash" or "write_bash" or "read_powershell"
            or "write_powershell" => AgentState.Running,
        "ask_user_question" or "ask_user" or "exit_plan_mode" => AgentState.WaitingAnswer,
        _ => AgentState.Working,
    };
}
