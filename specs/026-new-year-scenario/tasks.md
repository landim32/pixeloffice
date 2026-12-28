# Tasks: Cenário de Ano Novo

**Input**: Design documents from `/specs/026-new-year-scenario/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Guardar, fora do repositório, a referência pixel a pixel dos cenários atuais, gerada de `src/PixelOffice/Art/`

## Phase 2: Foundational

- [X] T002 Mover janelas e vãos entre mesas de `src/PixelOffice/Art/Scenarios/ChristmasOffice.cs` para `src/PixelOffice/Art/Background.cs`
- [X] T003 [P] Incluir o nome do cenário em `src/PixelOffice/Localization/` (`Texts.cs`, `Strings.resx`, `Strings.pt-BR.resx`)

## Phase 3: User Story 1 - Decoração (P1)

**Independent Test**: conferir os enfeites com 9, 16 e 25 lugares.

- [X] T004 [US1] Criar `src/PixelOffice/Art/Scenarios/NewYearOffice.cs` e incluí-lo em `src/PixelOffice/Art/Scenarios/Scenario.cs`
- [X] T005 [P] [US1] Testar ano, luzes e camadas em `tests/PixelOffice.Tests/ScenarioTests.cs` e o gato em `tests/PixelOffice.Tests/CatPaintingTests.cs`

## Phase 4: User Story 2 - Fogos (P1)

**Independent Test**: "Remover agente" no Modo Teste.

- [X] T006 [US2] Criar `src/PixelOffice/Art/Departure.cs` e registrar as saídas em `src/PixelOffice/Choreography.cs`
- [X] T007 [US2] Criar `src/PixelOffice/Art/Fireworks.cs` e ligá-lo por `src/PixelOffice/Art/OfficePainter.cs`, `src/PixelOffice/Art/Scenarios/Scenario.cs` e `src/PixelOffice/Scene.cs`
- [X] T008 [P] [US2] Testar as saídas em `tests/PixelOffice.Tests/ChoreographyTests.cs` e os fogos em `tests/PixelOffice.Tests/ScenarioTests.cs`

## Phase 5: Polish

- [X] T009 [P] Atualizar `README.md` e `docs/LEIA-ME.txt`
- [X] T010 Comparar os cenários anteriores com a referência da T001
- [X] T011 Gerar `docs/design/ano-novo-proposta.png` com o desenho real
- [X] T012 Executar o `quickstart.md` no modo `/w`; a troca pelo formulário de configurações fica para a aprovação do usuário, para não alterar as preferências dele

## Phase 6: Ajuste pedido na aprovação

- [X] T013 [US2] Estourar os fogos no lugar de quem saiu, em `src/PixelOffice/Art/` e `tests/PixelOffice.Tests/ScenarioTests.cs`

## Dependencies

T001 → T002 → T004 → T007 → T010 → T011 → T012; T006 → T007.

**Em paralelo**: T003, T005, T008 e T009 alteram arquivos diferentes.

**MVP**: User Stories 1 e 2, juntas.
