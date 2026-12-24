# Research: Escritório que expande

## Dimensões da cena

- **Decision**: largura `48n+16` e altura `27n+9`; lugares distribuídos por divisão inteira nesse espaço.
- **Rationale**: é a única progressão de 16 em 16:9 que resulta em 160×90 com n=3 e cresce quase um lugar
  (49×24,5 pixels) por passo. As posições atuais saem exatas da mesma fórmula.
- **Alternatives considered**: desenhar os lugares extras reduzidos sobre o fundo atual (pixels de tamanhos
  diferentes, proibido pela constitution); rolar ou alternar páginas (não mostra todos).

## Quando encolher

- **Decision**: guardar o maior tamanho necessário durante a espera de 30 segundos e encolher para ele.
- **Rationale**: o tamanho escolhido comprovadamente serviu durante toda a espera, sem ida e volta.
- **Alternatives considered**: encolher para o tamanho do instante final (pode crescer logo em seguida).

## Quem muda de lugar

- **Decision**: a posição guardada é fileira e coluna. Ao encolher, só quem estava fora do novo tamanho vai
  para o primeiro lugar livre, com o mesmo visual.

## Parede

- **Decision**: janela, prateleiras e planta ficam à esquerda; quadro e servidores, à direita. O espaço que
  surge entre eles recebe módulos de 48 pixels com objetos já aprovados, alternados.

## Textos

- **Decision**: o limite do cache de texturas acompanha a quantidade de agentes na cena.
- **Rationale**: com limite fixo, muitos agentes fariam o cache ser esvaziado e refeito a cada quadro.
