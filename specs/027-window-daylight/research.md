# Research: Horário do dia nas janelas

## Quando desenhar

- **Decision**: refazer o fundo quando o minuto muda.
- **Rationale**: árvores, balões e bandeirinhas passam na frente das janelas; pintá-las a cada quadro as poria por cima.
- **Alternatives considered**: pintar as janelas junto do que se mexe (cobriria os enfeites).

## Cores

- **Decision**: cores das quatro faixas do céu em horas-chave, com mistura linear entre elas, em ciclo.
- **Rationale**: passagem gradual, inclusive na meia-noite. A vista fixa do escritório comum vira a das 18h.

## Hora

- **Decision**: `TimeProvider` passado do `Program` à cena; a pintura recebe só a hora.
- **Rationale**: a pintura continua determinística, e os testes e a demonstração escolhem a hora.
