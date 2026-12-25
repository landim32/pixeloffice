# Data Model: Escolha das ferramentas monitoradas

- **AgentTools**: `Claude`, `Qwen` e `Copilot`, combináveis.
- **UserChoices.DisabledTools**: ferramentas desativadas; vazio por padrão, gravado por nome em `settings.json`.
- **DataStatus.Disabled**: nenhuma ferramenta ativada. Os agentes vão embora com animação e a cena mostra um aviso.
- **LocalSession** (Qwen e Copilot): chave, projeto, nome, início e transcript.
- **Agent** e histórico: sem mudança. O mesmo projeto em duas ferramentas usa o mesmo registro.

| Situação | Estado |
|---|---|
| permissão pendente (Copilot) | esperando permissão |
| pergunta pendente | esperando resposta |
| ação em andamento | categoria da ação |
| turno encerrado | parado; dormindo após 10 min |
| sem ação pendente nem novidade por 10 min | dormindo |
