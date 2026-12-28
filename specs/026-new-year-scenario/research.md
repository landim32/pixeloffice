# Research: Cenário de Ano Novo

## Quem dispara os fogos

- **Decision**: `Choreography` registra a saída no instante em que a pessoa passa a sair e a mantém pelo tempo dos fogos.
- **Rationale**: é a única parte que conhece saídas caminhando, por baixo da mesa e por abdução. A saída rápida dura menos que os fogos, portanto eles não podem depender de quem se move.
- **Alternatives considered**: deduzir pelos `Movers` (perderia os fogos quando a pessoa some).

## Onde os fogos aparecem

- **Decision**: acima do lugar vago, sobre a cadeira e o monitor dele e atrás de quem está sentado.
- **Rationale**: pedido do usuário: fica claro quem saiu. O estouro cabe no espaço do lugar, sem alcançar vizinhos nem a fileira de trás.
- **Alternatives considered**: no alto da parede (primeira versão; longe de quem saiu); por cima de tudo (encobriria os avisos de espera).

## Flashes

- **Decision**: cada estouro é formado por pontos finos que se abrem e se apagam uma única vez.
- **Rationale**: sem clarão nem piscada.

## Ano

- **Decision**: `TimeProvider` injetado; o ano seguinte a partir de julho.
- **Rationale**: o número não muda na virada, com o programa aberto. Um número dispensa tradução.
