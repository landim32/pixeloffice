# Research: Personagem Jogador Veterano

## Um desenho para todos os estados

- **Decision**: `VeteranPlayer` substitui o desenho das poses por um só, variando mãos, olhos e sobrancelhas.
- **Rationale**: a posição não deriva das poses comuns (sentado ereto); um desenho único garante que ela não muda.
- **Alternatives considered**: sobrescrever cada pose separadamente, o que repetiria o corpo e permitiria divergências.

## Chegar e sair por baixo

- **Decision**: `Character.Walks` indica quem caminha; `Character.ComesFromBelow(agent)` vale para subagentes e para quem não caminha.
- **Rationale**: coreografia e pintura precisam da mesma resposta; uma regra única evita que se contradigam.
- **Alternatives considered**: tratar o agente como subagente, o que mudaria nome, histórico e ordem dos lugares.

## Erro

- **Decision**: só a sobrancelha muda; o efeito de susto não é desenhado. Etiqueta e cor do monitor seguem o padrão.
- **Rationale**: o pedido é não mudar de posição, e o estado continua legível.

## Sono

- **Decision**: pálpebras fechadas atrás dos óculos e "ZZZ" 4 pixels mais à direita.
- **Rationale**: na posição padrão, o "ZZZ" cobriria o rosto, que é maior e mais alto do que o dos outros dormindo.

## Referência

- **Decision**: arquétipo próprio, com nome genérico; `docs/south-park.webp` fica fora do Git.
- **Rationale**: o repositório é público e a imagem pertence a terceiros.
