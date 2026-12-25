# Research: Escolha das ferramentas monitoradas

Verificado nesta máquina com o Qwen Code 0.29.9 e o Copilot CLI 1.0.112, só pela estrutura dos registros.

- **Sessões do Qwen**: ler `sessions/<pid>.json`. `qwen sessions ps --json` mostra os mesmos dados, mas abre o Node a
  cada consulta (cerca de 1 s). *Alternativa rejeitada*: `*.runtime.json`, que sobra de sessões antigas.
- **Sessões do Copilot**: `inuse.<pid>.lock` na pasta da sessão, com projeto e nome em `workspace.yaml`. A trava sobra
  se o programa for morto.
- **Processo certo**: o `<pid>` precisa existir e ter começado antes da sessão, para não confundir um número reutilizado.
- **Fim de turno**: no Qwen, resposta sem chamada de ferramenta, ou ferramenta cancelada. No Copilot, fim de etapa cuja
  última mensagem não pede ferramentas, `abort` ou `session.shutdown`. `session.idle` não é gravado.
- **Permissão**: o Copilot grava `permission.requested` e `permission.completed`. O Qwen não grava nada.
- **Perguntas**: a chamada (`ask_user_question`, `ask_user`) é gravada antes da resposta nas duas ferramentas.
- **Subagentes**: no Qwen, arquivos próprios, com `status` nos metadados. No Copilot, `subagent.started` e os eventos com
  `agentId`, no mesmo arquivo da sessão, conforme o schema instalado com ele.
- **Turno interrompido sem registro**: sem ação pendente, 10 minutos sem novidade passam a valer como sono.
- **Preferência**: guardar as desativadas, e não as ativadas; quem já usa o programa começa com todas ligadas.
