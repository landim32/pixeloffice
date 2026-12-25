# Data Model: Entrada e saída rápida opcional

## UserChoices (`settings.json`)

| Campo | Tipo | Padrão | Significado |
|---|---|---|---|
| `QuickEntry` | booleano | `true` | Subagentes sobem e descem por baixo da mesa |

## Modo de uma entrada ou saída

| Personagem | Agente | `QuickEntry` | Modo |
|---|---|---|---|
| Jogador Veterano | qualquer | qualquer | por baixo da mesa |
| outro | principal | qualquer | caminhando |
| outro | subagente | ativada | por baixo da mesa |
| outro | subagente | desativada | caminhando |

O modo é escolhido ao começar a entrada e, de novo, quando quem está sentado começa a sair. Quem desiste no meio do
caminho volta no mesmo modo. O Chapéu de alumínio sai abduzido em qualquer modo.
