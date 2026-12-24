# Data Model: Escritório que expande

| Entidade | Campo | Regra |
|---|---|---|
| `OfficeSnapshot` | `Seats` | n² lugares, por fileira; `null` se vazio |
| | `Size` | n, a raiz da quantidade de lugares; no mínimo 3 |
| | `Status` | sem mudança |
| `SeatMap` | lugares atuais | última ocupação, base para manter posição e visual |
| | espera para encolher | início e maior tamanho necessário desde então |

`OfficeSnapshot.Overflow` deixa de existir.

## Transições de tamanho

- Necessário = `max(3, ⌈√agentes⌉)`.
- Necessário ≥ atual: assume o necessário na hora e cancela a espera.
- Necessário < atual: inicia ou continua a espera; após 30 segundos, assume o maior necessário observado.
