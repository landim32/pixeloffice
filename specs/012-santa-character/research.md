# Research: Personagem Papai Noel

## Onde ficam os comportamentos próprios

- **Decision**: métodos virtuais na classe base, com o padrão atual; só `Santa` os muda.
- **Rationale**: a pintura continua sem conhecer personagens, e as próximas animações próprias usam os mesmos pontos.
- **Alternatives considered**: testar o número do personagem na pintura (espalharia a regra).

## Magia

- **Decision**: a figura se forma ponto a ponto, em ordem fixa que parece aleatória; cada brilho acende uma única vez durante o movimento.
- **Rationale**: depende só do progresso, então a saída é o inverso exato da entrada e nenhum ponto pisca repetidamente.

## HO HO HO

- **Decision**: letras em pixel art, uma sílaba por vez, à direita do gorro e acima da etiqueta.
- **Rationale**: mesmo espaço do "ZZZ"; os textos são desenhados depois da arte e nunca ficam encobertos.

## Versões anteriores

- **Decision**: não mudar o formato do histórico.
- **Rationale**: a versão anterior já descarta personagens desconhecidos e sorteia outro.
