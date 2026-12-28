# Research: Cenário de Carnaval e troca automática de cenário

## Data do Carnaval

- **Decision**: calcular a Páscoa pelo algoritmo gregoriano anônimo e subtrair 47 dias.
- **Rationale**: vale para qualquer ano, sem rede e sem tabela.
- **Alternatives considered**: tabela de datas (acabaria um dia); `Calendar` do .NET (não calcula a Páscoa).

## Semana

- **Decision**: achar o domingo da data de hoje e ver qual data comemorativa cai entre ele e o sábado.
- **Rationale**: a semana do Ano Novo que começa em dezembro sai certa se forem testados o ano do domingo e o do sábado.
- **Alternatives considered**: comparar intervalos por ano (exige tratar a virada à parte).

## Quem decide o cenário do dia

- **Decision**: `Scenario.On(data)`, chamado pela cena a cada quadro com a data do `TimeProvider`.
- **Rationale**: a cena já lê o relógio a cada quadro e já refaz a pintura quando o cenário muda; a troca ocorre à meia-noite, sem temporizador.
- **Alternatives considered**: trocar o cenário atual no temporizador das preferências (dois donos do mesmo estado).

## Como oferecer a opção

- **Decision**: "Automático" é o primeiro item da lista de cenários, gravado como `automatic` no mesmo campo.
- **Rationale**: uma escolha só, sem combinações contraditórias. Uma versão antiga lê o valor desconhecido como cenário comum.
- **Alternatives considered**: caixa de seleção separada (deixaria a lista sem sentido quando marcada).

## Confete

- **Decision**: pedaços de um pixel ou dois que caem balançando de cima do lugar até a mesa, onde se apagam aos poucos.
- **Rationale**: cabe no espaço do lugar, como os fogos; sem clarão. A posição sai do índice do pedaço e do tempo, sem estado.
- **Alternatives considered**: chuva na tela toda (não mostraria quem saiu).
