# Tasks: Personagem Jogador Veterano

**Input**: Design documents from `/specs/019-gamer-character/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` para 1.11.0

## Phase 2: Foundational

- [X] T002 Criar `Walks` e `ComesFromBelow` em `src/PixelOffice/Art/Characters/Character.cs` e usá-los em `src/PixelOffice/Art/OfficePainter.cs`

## Phase 3: User Story 1 - Trabalhar recostado (P1)

**Independent Test**: escolher o personagem e vê-lo trabalhar.

- [X] T003 [US1] Desenhar o personagem em `src/PixelOffice/Art/Characters/VeteranPlayer.cs` e registrá-lo em `src/PixelOffice.Core/Office/Agent.cs`
- [X] T004 [US1] Gerar `docs/design/jogador-veterano-proposta.png` e obter a aprovação do usuário
- [X] T005 [P] [US1] Incluir nome e opção em `src/PixelOffice/Localization/` e `src/PixelOffice/Settings/CharacterForm.cs`
- [X] T006 [P] [US1] Incluir no Modo Teste em `src/PixelOffice.Core/Office/AgentSimulation.cs`

## Phase 4: User Story 2 - Chegar e sair por baixo (P1)

**Independent Test**: iniciar e encerrar sessão e subagente com o personagem.

- [X] T007 [US2] Dispensar a caminhada em `src/PixelOffice/Choreography.cs`

## Phase 5: User Story 3 - Erro sem mudar de posição (P1)

**Independent Test**: provocar um erro e comparar com o trabalho.

- [X] T008 [US3] Franzir a testa e omitir o susto em `src/PixelOffice/Art/Characters/VeteranPlayer.cs`

## Phase 6: User Story 4 - Dormir na mesma posição (P2)

**Independent Test**: comparar o sono com o trabalho.

- [X] T009 [US4] Fechar os olhos e parar as mãos em `src/PixelOffice/Art/Characters/VeteranPlayer.cs`

## Phase 7: Polish

- [X] T010 Cobrir posição, mãos, erro, chegada e limites em `tests/PixelOffice.Tests/VeteranPlayerTests.cs`
- [X] T011 Comparar os outros doze personagens com a v0.2.7 e verificar a janela real e as configurações

## Dependencies

T001 → T002 → T003 → T004 (aprovação) → T007 a T009 → T010 → T011.

**Em paralelo**: T005 e T006, depois da T003.

**MVP**: User Stories 1 a 3.
