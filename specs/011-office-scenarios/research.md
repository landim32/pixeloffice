# Research: Cenários do escritório

## O que pertence ao cenário

- **Decision**: a parede e seus objetos, a parte animada deles e o enfeite do gato. Lugares, móveis e pessoas ficam na pintura.
- **Rationale**: garante que nenhum cenário mude posições, ações ou animações.

## Como manter os enfeites atrás de tudo

- **Decision**: o cenário é desenhado antes de todas as fileiras, inclusive as árvores.
- **Rationale**: por construção, móveis, pessoas e textos passam na frente; a mesa da fileira de cima cobre a ponta de árvores altas, por isso só a primeira fileira tem árvores altas.
- **Alternatives considered**: desenhar as árvores entre as fileiras (cobririam os nomes da fileira de cima).

## Cenário em vigor

- **Decision**: valor global, como o idioma em `Texts`, atualizado pela mesma verificação do arquivo.
- **Rationale**: as configurações podem estar em outra thread ou em outro processo; um só caminho atende aos dois.

## Gravação

- **Decision**: campo opcional no mesmo arquivo; cada escolha altera só o seu campo.
- **Rationale**: arquivos antigos continuam válidos, e uma escolha não apaga a outra.
- **Limitação**: uma versão anterior à v0.1.10 que grave o idioma remove a escolha do cenário.

## Luzes

- **Decision**: cada luz tem cor fixa e apaga 1 a cada 3 etapas de 0,7 s; amarelo e vermelho do pisca-pisca ficam no alto, longe dos avisos.
- **Rationale**: bem abaixo do limite de 3 piscadas por segundo.
