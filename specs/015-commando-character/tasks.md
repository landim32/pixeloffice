# Tasks: Personagem Combatente

**Input**: Design documents from `/specs/015-commando-character/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` para 1.9.0

## Phase 2: Foundational

- [X] T002 Permitir caminhar com as mãos ocupadas e repassar o tempo na pose ao efeito em `src/PixelOffice/Art/Characters/Character.cs` e `src/PixelOffice/Art/OfficePainter.cs`

## Phase 3: User Story 1 - Combatente no escritório (P1)

**Independent Test**: escolher o personagem e ver cada ação.

- [X] T003 [US1] Criar a aparência e o passatempo em `src/PixelOffice/Art/Characters/Commando.cs` e incluí-lo na lista e em `src/PixelOffice.Core/Office/Agent.cs`
- [X] T004 [P] [US1] Incluir o nome em `src/PixelOffice/Localization/` e a opção em `src/PixelOffice/Settings/CharacterForm.cs`
- [X] T005 [P] [US1] Incluí-lo no Modo Teste em `src/PixelOffice.Core/Office/AgentSimulation.cs`

## Phase 4: User Story 2 - Metralhadora na caminhada (P1)

**Independent Test**: iniciar e encerrar uma sessão com o personagem.

- [X] T006 [US2] Desenhar a caminhada armada em `src/PixelOffice/Art/Characters/Commando.cs`

## Phase 5: User Story 3 - Lama (P1)

**Independent Test**: iniciar e encerrar um subagente com o personagem.

- [X] T007 [US3] Desenhar a lama em `src/PixelOffice/Art/Characters/Commando.cs`

## Phase 6: User Story 4 - Rajada no monitor (P1)

**Independent Test**: provocar um erro e voltar ao trabalho.

- [X] T008 [US4] Desenhar tiros, cápsulas, furos e tremor em `src/PixelOffice/Art/Characters/Commando.cs`

## Phase 7: User Story 5 - Susto (P2)

**Independent Test**: observar o personagem dormindo por um minuto.

- [X] T009 [US5] Desenhar o susto em `src/PixelOffice/Art/Characters/Commando.cs`

## Phase 8: Polish

- [X] T010 Gerar `docs/design/combatente-proposta.png` com o desenho real e obter a aprovação do usuário
- [X] T011 [P] Testar os comportamentos em `tests/PixelOffice.Tests/CommandoTests.cs`
- [X] T012 Executar o `quickstart.md` no executável publicado, com medição de CPU

## Dependencies

T001 → T002 → T003 → T006 a T009 (mesmo arquivo, em sequência) → T010 (aprovação) → T011 → T012.

**Em paralelo**: T004 e T005, depois da T003.

**MVP**: User Stories 1 a 4.
