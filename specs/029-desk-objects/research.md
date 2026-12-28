# Research: Objetos em cima das mesas

## Sorteio que não muda quando o escritório cresce

- **Decision**: sortear por fileira e coluna, em anéis: primeiro as 9 mesas iniciais (de 4 a 6 objetos, todos diferentes) e, a cada crescimento, cerca de metade das mesas do novo anel.
- **Rationale**: cada anel respeita a proporção de 40% a 70%, portanto qualquer tamanho também a respeita, e as mesas antigas não mudam.
- **Alternatives considered**: uma chance por mesa (a proporção variaria demais com 9 lugares); sortear de novo a cada tamanho (as mesas mudariam).

## Repetição

- **Decision**: ao sortear uma mesa, excluir os objetos das oito vizinhas já sorteadas.
- **Rationale**: são 8 tipos e, no anel, uma mesa nunca tem mais de 5 vizinhas já sorteadas, portanto sempre sobra opção.

## Lugar e camadas

- **Decision**: à direita do monitor, entre `seat.X + 38` e `seat.X + 45`, com até 10 pixels de altura, desenhado antes do monitor.
- **Rationale**: é a única parte livre do tampo. Desenhado primeiro, fica atrás do monitor que o Metaleiro e o Combatente empurram, das pessoas, do gato, dos fogos e do confete.
- **Alternatives considered**: à esquerda do personagem (os braços passam por ali).

## Quem guarda o sorteio

- **Decision**: a cena, que vive enquanto o programa está aberto; a pintura é refeita a cada mudança de tamanho ou cenário.
- **Rationale**: a pintura sem sorteio continua sem objetos, e os testes atuais não mudam.
