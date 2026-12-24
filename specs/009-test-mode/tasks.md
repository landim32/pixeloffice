# Tasks: Modo Teste

**Input**: Design documents from `/specs/009-test-mode/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

Nada a preparar: sem dependência nova nem emenda da constitution.

## Phase 2: Foundational

- [X] T001 [P] Incluir os textos do menu e do título em `src/PixelOffice/Localization/` (`Texts.cs`, `Strings.resx`, `Strings.pt-BR.resx`)

## Phase 3: User Story 1 - Ver o escritório sem agentes reais (P1)

**Independent Test**: iniciar, chegar a 25 agentes, parar e ver só os reais.

- [X] T002 [P] [US1] Testar crescimento, faixa de 20 a 25 e rotatividade em `tests/PixelOffice.Tests/AgentSimulationTests.cs`
- [X] T003 [US1] Criar a simulação com crescimento e subagentes em `src/PixelOffice.Core/Office/AgentSimulation.cs`
- [X] T004 [US1] Alternar entre monitor e simulação, com o título, em `src/PixelOffice/OfficeSource.cs`, `OfficeGame.cs` e `src/PixelOffice/Program.cs`
- [X] T005 [US1] Criar o submenu com iniciar e parar em `src/PixelOffice/MainMenu.cs`

## Phase 4: User Story 2 - Ações que fazem sentido (P2)

**Independent Test**: em 30 minutos simulados, toda mudança de ação respeita FR-020 a FR-024.

- [X] T006 [P] [US2] Testar a ordem das ações e a variação em `tests/PixelOffice.Tests/AgentSimulationTests.cs`
- [X] T007 [US2] Implementar a ordem das ações em `src/PixelOffice.Core/Office/AgentSimulation.cs`

## Phase 5: User Story 3 - Adicionar e remover (P3)

**Independent Test**: adicionar três, remover um e conferir a cena a cada clique.

- [X] T008 [P] [US3] Testar adicionar, remover e limites em `tests/PixelOffice.Tests/AgentSimulationTests.cs`
- [X] T009 [US3] Implementar adicionar e remover em `src/PixelOffice.Core/Office/AgentSimulation.cs` e `src/PixelOffice/MainMenu.cs`

## Phase 6: Polish

- [X] T010 [P] Descrever o Modo Teste em `docs/LEIA-ME.txt`
- [X] T011 Executar o `quickstart.md` no executável publicado

## Dependencies

T001 → T004, T005. T003 → T004 → T005. US2 e US3 completam a classe criada em T003. T010 é independente.

**Em paralelo**: T001, T002 e T010 alteram arquivos diferentes.

**MVP**: User Story 1.
