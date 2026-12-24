# Research

## Histórico compartilhado entre processos

- **Decision**: um JSON em `%APPDATA%\PixelOffice`. Toda alteração trava um mutex nomeado, relê o arquivo,
  aplica a mudança e troca o arquivo por um temporário. As leituras só acontecem quando o arquivo muda.
- **Rationale**: janela, proteção de tela e configurações podem estar abertas juntas; ninguém grava uma
  cópia antiga por cima.
- **Alternatives considered**: banco de dados (proibido pela constitution); comunicação entre processos.

## Exclusão com o agente em execução

- **Decision**: a exclusão marca o registro com a data. Instâncias iniciadas antes dela mantêm o
  personagem; a primeira iniciada depois cria um registro novo. O marcado some do arquivo quando não há
  mais instância antiga.
- **Rationale**: funciona mesmo que a exclusão ocorra em um processo e a cena esteja em outro.
- **Alternatives considered**: guardar as instâncias em memória, o que se perde ao abrir outro processo.

## Última execução

- **Decision**: data de início da instância mais recente.
- **Rationale**: uma gravação por instância, e não uma a cada leitura.

## Tipo do subagente

- **Decision**: campo `agentType` do `.meta.json`. Nos primeiros 5 s, um subagente sem esse arquivo é
  ignorado, para não ser registrado como genérico por engano.

## Idiomas

- **Decision**: `.resx` com `ResourceManager`; inglês neutro e `pt-BR` como assembly satélite. Os idiomas
  oferecidos são os que têm traduções no programa.
- **Rationale**: é o padrão do .NET, e um idioma novo exige só o seu `.resx`.

## Caixas de diálogo

- **Decision**: `TaskDialog` com botões próprios.
- **Rationale**: o `MessageBox` usa o idioma do Windows nos botões, e não o escolhido.

## Menu e tela na janela do MonoGame

- **Decision**: `MenuStrip` no topo, com a cena desenhada na área abaixo dele. A tela de configurações
  roda em uma thread STA própria.
- **Rationale**: o laço do jogo, a 12 quadros por segundo, deixaria a tela lenta, e um diálogo pararia a
  cena.
