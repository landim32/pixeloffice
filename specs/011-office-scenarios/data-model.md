# Data Model: Cenários do escritório

## Cenário

| Campo | Regra |
|---|---|
| Identificador | texto fixo gravado nas preferências: `common` ou `christmas` |
| Nome | no idioma em vigor |
| Parte fixa | desenhada uma vez por tamanho de escritório |
| Parte animada | desenhada a cada pintura, ainda atrás das fileiras |
| Enfeite do gato | opcional |

## Preferências (`settings.json`)

| Campo | Regra |
|---|---|
| `Language` | como hoje |
| `Scenario` | identificador; ausente ou desconhecido = escritório comum |

## Árvores de Natal

Entre o monitor de um lugar e a cadeira do seguinte, nos lugares em que (fileira + coluna) dividido por 3
deixa resto 1, exceto na última coluna: 2 com 9 lugares, 4 com 16, e assim por diante.
