# Data Model

## Agent

| Campo | Descrição |
|---|---|
| `Key` | Identificador estável da sessão (com PID) ou do subagente |
| `Project` | Última pasta do diretório de trabalho |
| `SessionName` | Nome da sessão; vazio se não houver |
| `IsSubagent` | Diferencia subagente de sessão principal |
| `State` | Um `AgentState` |
| `StartedAt` | Início, usado como desempate |

## AgentState

`Editing`, `Reading`, `Planning`, `Running`, `Working`, `Error`, `WaitingPermission`, `WaitingAnswer`,
`Idle`, `Sleeping`.

Regras para sessões, na ordem:

1. Aguardando: `WaitingPermission` para `permission prompt` e `sandbox request`; `WaitingAnswer` nos demais.
2. Ociosa: `Sleeping` após 10 minutos sem atividade; antes disso, `Idle`.
3. Ocupada: a última atividade do transcript; sem atividade conhecida, `Working`.

Subagentes usam apenas a regra 3.

## TranscriptActivity

Estado reduzido de um transcript: categoria atual, último horário e se o turno terminou. Um resultado com
erro leva a `Error` até a próxima ação. Permissão negada pelo usuário não é erro.

## OfficeSnapshot

Imutável: 9 lugares (`Agent` ou vazio), quantidade sem lugar e se há dados disponíveis.

## SeatMap

Ordem: aguardando o usuário, demais sessões, subagentes. No empate, quem já tem lugar e depois o mais
antigo. Quem permanece visível não muda de lugar.
