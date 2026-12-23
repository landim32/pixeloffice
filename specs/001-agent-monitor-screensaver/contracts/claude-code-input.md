# Contrato: dados lidos do Claude Code

Somente leitura. Campos ausentes ou desconhecidos nunca interrompem o programa. Raiz: `CLAUDE_CONFIG_DIR`
ou `~/.claude`.

- **`claude agents --json`**: `sessionId`, `id`, `pid`, `cwd`, `name`, `startedAt`, `status`, `state`,
  `waitingFor`.
- **Transcript**: `type`, `timestamp`, `toolDenialKind`, `message.stop_reason` e, em `message.content[]`,
  `type`, `id`, `name`, `tool_use_id` e `is_error`.
- **`agent-*.meta.json`**: `finished`.

Nenhum outro campo é guardado, exibido ou registrado.

| Categoria | Ferramentas |
|---|---|
| `Editing` | `Edit`, `Write`, `NotebookEdit` |
| `Reading` | `Read`, `Grep`, `Glob`, `WebFetch`, `WebSearch`, `ToolSearch` |
| `Planning` | `Agent`, `Task`, `Workflow`, `EnterPlanMode`, `ExitPlanMode`, `TodoWrite`, `TaskCreate`, `TaskUpdate` |
| `Running` | `Bash`, `PowerShell` |
| `Working` | Qualquer outra |
