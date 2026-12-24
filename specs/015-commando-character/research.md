# Research: Personagem Combatente

## Susto

- **Decision**: ciclo de 25 segundos com 2,3 segundos de susto, deslocado conforme a posição do lugar; um susto só vale se começou depois de 5 segundos de sono.
- **Rationale**: depende só do quadro, do lugar e do tempo na pose; nada é guardado, e os nove primeiros lugares não coincidem.
- **Alternatives considered**: sorteio (exigiria guardar estado e tornaria os testes instáveis).

## Rajada

- **Decision**: ciclo de 2 segundos, com quatro tiros em quadros alternados e uma pausa; cada tiro deixa um furo, e os furos somem na rajada seguinte.
- **Rationale**: o clarão fica em 3 piscadas por segundo, e o dano não se acumula.

## Lama

- **Decision**: o subagente sobe por trás da mesa, como no padrão, com as cores trocadas por tons de lama, que escorre de cima para baixo no fim; uma poça borbulha à frente dele.
- **Rationale**: a saída é o inverso exato da entrada, e a poça some nas duas pontas do movimento.

## Mãos ocupadas ao caminhar

- **Decision**: a classe base permite não balançar os braços.
- **Rationale**: sem isso, a arma teria de ser desenhada sobre braços soltos.
