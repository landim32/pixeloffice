# Research: Gato Animado

## Posição

- **Decision**: a posição é relativa a uma mesa (fileira, coluna e distância); o gabinete é a ponta esquerda da última fileira, que tem a mesma altura.
- **Rationale**: continua válida quando o escritório cresce ou diminui, e o gato só sai de uma mesa por um pulo.

## Passeio

- **Decision**: o gato escolhe um destino e vai mesa a mesa; prefere mesas não visitadas há mais tempo e, muitas vezes, quem está parado.
- **Rationale**: cobre todas as fileiras e torna o carinho frequente, sem caminho repetido.
- **Alternatives considered**: sorteio de vizinho a cada mesa (anda em círculos e demora a chegar a alguém).

## Sono

- **Decision**: cochilos de 24 a 50 segundos, com 30 a 50 acordado; os dois últimos lugares não são repetidos.
- **Rationale**: fica entre 25% e 60% do tempo e garante três lugares diferentes.

## Carinho

- **Decision**: uma só pose na classe base, com a pessoa sentada, de olhos fechados se dorme.
- **Rationale**: funciona para os doze, inclusive os que não têm a pose de dormir padrão.

## Fuga

- **Decision**: até três mesas, cada passo aumentando a distância do erro, a seis vezes a velocidade do passeio.
- **Rationale**: termina em menos de 5 segundos em qualquer tamanho e nunca passa pela mesa com erro.

## Desempenho

- **Decision**: a cena só é repintada quando o gato muda de pixel ou de pose.
- **Rationale**: o passeio lento custa pouco mais que as poses atuais.
