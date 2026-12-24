# Data Model

## AgentRecord (`agents.json`)

| Campo | Tipo | Regra |
|---|---|---|
| `Name` | texto | tipo do subagente ou nome do projeto; vazio se não informado; sem diferenciar maiúsculas |
| `IsSubagent` | booleano | com `Name`, identifica o agente |
| `Character` | 0 a 8 | sorteado entre os menos usados; valor inválido é sorteado de novo |
| `LastRun` | data | início da instância mais recente |
| `DeletedAt` | data ou nulo | excluído; vale só para instâncias iniciadas antes |

Transições: inexistente → ativo (instância nova) → excluído (usuário) → removido (sem instância antiga).
Um agente pode ter um registro ativo e outro excluído enquanto a instância antiga estiver aberta.

## Agent (alterado)

`Type` (tipo do subagente), `Character` (vem do histórico) e `Variant` (0 a 2, definida pelo `SeatMap`:
a menos usada entre os visíveis com o mesmo personagem, mantida enquanto a instância estiver visível).

## Preferences (`settings.json`)

`Language`: código do idioma, como `en` ou `pt-BR`. Ausente ou desconhecido: idioma do Windows, se
disponível, ou inglês.

## Look

Cores de pele, cabelo e roupa e as cores próprias do personagem. O índice 0 é o visual aprovado na 005.
