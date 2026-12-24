# Tasks: Personagens e escritório em pixel art minimalista

**Input**: Design documents from `/specs/005-minimal-pixel-characters/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar as regras de arte em `.specify/memory/constitution.md` (1.3.0)

## Phase 2: Foundational

- [X] T002 Reduzir `src/PixelOffice/Art/Canvas.cs` a pixels, retângulos e mapas, sem contorno nem volume

## Phase 3: User Story 1 - Personagens no novo estilo (P1) 🎯 MVP

**Goal**: nove personagens com sete poses. **Independent Test**: 63 combinações iguais às aprovadas.

- [X] T003 [US1] Criar a base com as poses em `src/PixelOffice/Art/Characters/Character.cs`
- [X] T004 [P] [US1] Criar os nove personagens, um arquivo por classe, em `src/PixelOffice/Art/Characters/`
- [X] T005 [US1] Comparar as 63 combinações, pixel a pixel, com o rascunho de `docs/design/personagens-proposta.png`

## Phase 4: User Story 2 - Escritório no mesmo padrão (P2)

**Goal**: cena inteira em 160×90. **Independent Test**: cena igual à aprovada, com e sem agentes.

- [X] T006 [P] [US2] Desenhar o fundo em `src/PixelOffice/Art/Background.cs`
- [X] T007 [P] [US2] Desenhar cadeira, mesa, monitor, balão, "Zzz" e gato em `src/PixelOffice/Art/Furniture.cs`
- [X] T008 [US2] Montar a cena em `src/PixelOffice/Art/OfficePainter.cs`
- [X] T009 [US2] Ampliar a cena e reposicionar textos e etiquetas em `src/PixelOffice/Scene.cs`
- [X] T010 [US2] Remover a arte anterior (`src/PixelOffice/Art/Room.cs` e `People.cs`)

## Phase 5: User Story 3 - Personagens independentes do lugar (P3)

**Goal**: personagem escolhido pela sessão. **Independent Test**: mesmo desenho em qualquer lugar, sem repetição.

- [X] T011 [US3] Testar escolha única, estável e repetível em `tests/PixelOffice.Tests/SeatMapTests.cs`
- [X] T012 [US3] Escolher o personagem em `src/PixelOffice.Core/Office/SeatMap.cs` e `Agent.cs`

## Phase 6: User Story 4 - Cena com vida (P4)

**Goal**: movimentos discretos. **Independent Test**: observar por 30 segundos.

- [X] T013 [US4] Animar respiração, piscada, digitação, passatempos, luzes e gato em `src/PixelOffice/Art/`

## Phase 7: Polish

- [X] T014 Reescrever `tests/PixelOffice.Tests/OfficePainterTests.cs` para poses, lugares, gato e luzes
- [X] T015 Validar em janela e em tela cheia e medir o processador, conforme `quickstart.md`

## Dependencies

T002 → T003 → T004 → T005; T006 e T007 → T008 → T009 → T010; T011 → T012 → T008; tudo → T014 e T015.

## Parallel Example

T004, T006 e T007 usam arquivos diferentes e dependem apenas de T002 e T003.

## Implementation Strategy

MVP com a US1; US2 a US4 entram na mesma entrega, pois a cena aprovada depende de todas.
