# Data Model: Cenário de Carnaval e troca automática de cenário

## Escolha de cenário (`UserChoices.Scenario`)

| Valor | Significado |
|---|---|
| `common`, `christmas`, `new-year`, `carnival` | O cenário, o ano todo |
| `automatic` | O cenário do dia |
| nulo ou desconhecido | O cenário comum |

## Data comemorativa (`Holidays`)

| Data | Dia | Cenário |
|---|---|---|
| Ano Novo | 1º de janeiro | `new-year` |
| Carnaval | 47 dias antes da Páscoa | `carnival` |
| Natal | 25 de dezembro | `christmas` |

Vale do domingo ao sábado da semana que contém o dia; nas demais semanas, `common`. As semanas nunca coincidem.

## Confete

Deriva da `Departure` já existente (lugar e segundos). Dura até 3 segundos; nada é guardado.
