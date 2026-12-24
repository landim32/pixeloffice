# Research

## Resolução da cena

- **Decision**: 160×90, ampliada sem suavização. Os textos continuam na resolução da tela.
- **Rationale**: é a grade da imagem aprovada; dá 4 pixels por ponto na janela de 640×360 e 12 em 1080p.
- **Alternatives considered**: 640×360 com personagens ampliados, que mistura dois tamanhos de pixel.

## Representação dos personagens

- **Decision**: cabeça em mapa de caracteres; tronco e braços por formas simples na classe base.
- **Rationale**: a aparência fica legível no código, e as poses são escritas uma única vez.
- **Alternatives considered**: um mapa por pose e personagem (63 desenhos para manter).

## Escolha do personagem

- **Decision**: soma FNV-1a da chave do agente, módulo 9; se ocupado, o próximo livre.
- **Rationale**: dá o mesmo resultado a cada execução, sem gravar nada. `string.GetHashCode` muda a cada
  execução.
- **Alternatives considered**: personagem fixo por lugar (contraria o FR-007); gravar a escolha em disco.

## Conferência com o aprovado

- **Decision**: comparar cada combinação de personagem e pose, e o fundo, com o rascunho que gerou as
  imagens aprovadas.
