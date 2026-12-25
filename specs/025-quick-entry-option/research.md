# Research: Entrada e saída rápida opcional

## Onde o modo é decidido

- **Decision**: a `Choreography` decide por pessoa, ao começar a entrada e ao começar a saída de quem está sentado, e
  informa o modo em `Mover.FromBelow`.
- **Rationale**: hoje `Character.ComesFromBelow` é recalculado a cada quadro, na coreografia e no desenho. Com uma
  opção que muda a qualquer momento, isso causaria saltos no meio do movimento (FR-007).
- **Alternatives considered**: consultar a opção dentro de `Character` (salto no meio do caminho e estado global nos
  testes).

## Como a escolha chega à cena

- **Decision**: o temporizador do `Program`, que já relê as preferências a cada segundo, atualiza um campo, e a cena o
  consulta por uma função, como já ocorre com as ferramentas monitoradas.
- **Rationale**: vale também quando as configurações estão abertas em outro processo, sem ler arquivo na renderização.

## Valor padrão

- **Decision**: `QuickEntry` é `true` quando o arquivo não o informa.
- **Rationale**: arquivos das versões anteriores mantêm o comportamento atual (FR-002).

## Animações

- **Decision**: reutilizar as caminhadas. Todo personagem que caminha já o faz como agente principal, e o desenho não
  depende de ser subagente.
