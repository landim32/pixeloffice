# Tasks: Personagem Metaleiro

**Input**: Design documents from `/specs/014-metalhead-character/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` para 1.8.0

## Phase 2: Foundational

- [X] T002 Criar os pontos que um personagem pode mudar em `src/PixelOffice/Art/Characters/Character.cs`, ajustar `Santa.cs` e usá-los em `src/PixelOffice/Art/OfficePainter.cs`

## Phase 3: User Story 1 - Metaleiro no escritório (P1)

**Independent Test**: escolher o personagem e ver cada ação.

- [X] T003 [US1] Criar a aparência e o passatempo em `src/PixelOffice/Art/Characters/Metalhead.cs` e incluí-lo na lista e em `src/PixelOffice.Core/Office/Agent.cs`
- [X] T004 [P] [US1] Incluir o nome em `src/PixelOffice/Localization/` e a opção em `src/PixelOffice/Settings/CharacterForm.cs`
- [X] T005 [P] [US1] Incluí-lo no Modo Teste em `src/PixelOffice.Core/Office/AgentSimulation.cs`

## Phase 4: User Story 2 - Bater cabeça (P1)

**Independent Test**: iniciar e encerrar uma sessão e um subagente com o personagem.

- [X] T006 [US2] Desenhar a cabeça em movimento em `src/PixelOffice/Art/Characters/Metalhead.cs`

## Phase 5: User Story 3 - Guitarra no monitor (P1)

**Independent Test**: provocar um erro e voltar ao trabalho.

- [X] T007 [US3] Desenhar o golpe, as faíscas e o tremor em `src/PixelOffice/Art/Characters/Metalhead.cs`

## Phase 6: User Story 4 - Ouvir música (P2)

**Independent Test**: deixar o agente parado até dormir.

- [X] T008 [US4] Contar o tempo na pose em `src/PixelOffice/Choreography.cs` e repassá-lo em `src/PixelOffice/Scene.cs`
- [X] T009 [US4] Desenhar o fone e as notas em `src/PixelOffice/Art/Characters/Metalhead.cs`

## Phase 7: Polish

- [X] T010 Gerar `docs/design/metaleiro-proposta.png` com o desenho real e obter a aprovação do usuário
- [X] T011 [P] Testar os comportamentos em `tests/PixelOffice.Tests/MetalheadTests.cs` e `ChoreographyTests.cs`
- [X] T012 Executar o `quickstart.md` no executável publicado, com medição de CPU

## Dependencies

T001 → T002 → T003 → T006, T007 e T009 (mesmo arquivo, em sequência; T008 antes da T009) → T010 (aprovação) → T011 → T012.

**Em paralelo**: T004 e T005, depois da T003.

**MVP**: User Stories 1 a 3.
