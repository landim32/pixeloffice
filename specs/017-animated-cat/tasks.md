# Tasks: Gato Animado

**Input**: Design documents from `/specs/017-animated-cat/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` para 1.10.0

## Phase 2: Foundational

- [X] T002 Separar o gabinete em `src/PixelOffice/Art/Furniture.cs` e desenhar as poses do gato em `src/PixelOffice/Art/Cat.cs`
- [X] T003 Receber o gato em `src/PixelOffice/Art/OfficePainter.cs` e atualizá-lo em `src/PixelOffice/Scene.cs`

## Phase 3: User Story 1 - Passeio (P1)

**Independent Test**: acompanhar o caminho do gato por alguns minutos.

- [X] T004 [US1] Andar e pular entre mesas e fileiras em `src/PixelOffice/OfficeCat.cs`

## Phase 4: User Story 2 - Sono (P1)

**Independent Test**: anotar onde o gato dormiu em 10 minutos.

- [X] T005 [US2] Dormir em lugares variados e acordar com avisos em `src/PixelOffice/OfficeCat.cs`

## Phase 5: User Story 3 - Carinho (P1)

**Independent Test**: deixar um agente ocioso e outro dormindo.

- [X] T006 [US3] Criar a pose de carinho em `src/PixelOffice/Art/Characters/Character.cs`, com o fone em `Metalhead.cs`
- [X] T007 [US3] Parar para receber carinho em `src/PixelOffice/OfficeCat.cs`

## Phase 6: User Story 4 - Fuga (P2)

**Independent Test**: provocar um erro com o gato por perto e longe.

- [X] T008 [US4] Assustar-se e fugir em `src/PixelOffice/OfficeCat.cs`

## Phase 7: Polish

- [X] T009 Gerar `docs/design/gato-proposta.png` e uma prévia animada com o desenho real e obter a aprovação do usuário
- [X] T010 [P] Testar o comportamento em `tests/PixelOffice.Tests/OfficeCatTests.cs`
- [X] T011 [P] Testar o desenho em `tests/PixelOffice.Tests/CatPaintingTests.cs` e ajustar `OfficePainterTests.cs`
- [X] T012 Executar o `quickstart.md` no executável publicado, com medição de CPU

## Dependencies

T001 → T002 → T003 → T004 → T005, T007 e T008 (mesmo arquivo, em sequência; T006 antes da T007) → T009 (aprovação) → T010 e T011 → T012.

**Em paralelo**: T010 e T011.

**MVP**: User Stories 1 a 3.
