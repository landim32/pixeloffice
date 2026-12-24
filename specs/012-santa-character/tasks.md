# Tasks: Personagem Papai Noel

**Input**: Design documents from `/specs/012-santa-character/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` para 1.6.0

## Phase 2: Foundational

- [X] T002 Criar os pontos que um personagem pode mudar em `src/PixelOffice/Art/Characters/Character.cs` e usá-los em `src/PixelOffice/Art/OfficePainter.cs`

## Phase 3: User Story 1 - Papai Noel no escritório (P1)

**Independent Test**: escolher o personagem e ver cada ação.

- [X] T003 [US1] Criar a aparência em `src/PixelOffice/Art/Characters/Santa.cs` e incluí-lo na lista e em `src/PixelOffice.Core/Office/Agent.cs`
- [X] T004 [P] [US1] Incluir o nome em `src/PixelOffice/Localization/` e a opção em `src/PixelOffice/Settings/CharacterForm.cs`
- [X] T005 [P] [US1] Incluí-lo no Modo Teste em `src/PixelOffice.Core/Office/AgentSimulation.cs`

## Phase 4: User Story 2 - Saco de presentes (P1)

**Independent Test**: iniciar e encerrar uma sessão com o personagem.

- [X] T006 [US2] Desenhar o saco na caminhada em `src/PixelOffice/Art/Characters/Santa.cs`

## Phase 5: User Story 3 - Magia (P1)

**Independent Test**: iniciar e encerrar um subagente com o personagem.

- [X] T007 [US3] Desenhar a magia em `src/PixelOffice/Art/Characters/Santa.cs`

## Phase 6: User Story 4 - Risada (P2)

**Independent Test**: ver o personagem ocioso e dormindo.

- [X] T008 [US4] Desenhar a risada em `src/PixelOffice/Art/Characters/Santa.cs`

## Phase 7: Polish

- [X] T009 Gerar `docs/design/papai-noel-proposta.png` com o desenho real e obter a aprovação do usuário
- [X] T010 [P] Testar os comportamentos em `tests/PixelOffice.Tests/SantaTests.cs` e ajustar `OfficePainterTests.cs`
- [X] T011 Executar o `quickstart.md` no executável publicado, com medição de CPU

## Dependencies

T001 → T002 → T003 → T006, T007 e T008 (mesmo arquivo, em sequência) → T009 (aprovação) → T010 → T011.

**Em paralelo**: T004 e T005, depois da T003.

**MVP**: User Stories 1 a 3.
