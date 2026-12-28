# Data Model: Cenário de Ano Novo

## Saída (`Departure`, só em memória)

| Campo | Regra |
|---|---|
| `Row`, `Column` | lugar de quem saiu, limitado ao tamanho atual do escritório |
| `Seconds` | tempo desde o início da saída; removida ao chegar a `Fireworks.Duration` |

Descartadas junto com as pessoas quando a cena é esvaziada sem animação.

## Preferências

`Scenario` aceita também `new-year`. Uma versão anterior trata o valor como desconhecido: escritório comum.
