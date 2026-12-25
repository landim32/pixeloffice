# Tasks: Novas animações do Chapéu de alumínio

**Input**: Design documents from `/specs/021-tinfoil-abduction/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` para 1.12.0

## Phase 2: Foundational

- [X] T002 Criar os pontos de extensão em `src/PixelOffice/Art/Characters/Character.cs` e o progresso em `src/PixelOffice/Art/Mover.cs`

## Phase 3: User Story 1 - Ser abduzido (P1)

**Independent Test**: encerrar uma sessão e um subagente com o personagem.

- [X] T003 [P] [US1] Desenhar disco e feixe em `src/PixelOffice/Art/FlyingSaucer.cs` e `src/PixelOffice/Art/Canvas.cs`
- [X] T004 [US1] Contar a abdução em `src/PixelOffice/Choreography.cs` e pintá-la em `src/PixelOffice/Art/OfficePainter.cs`

## Phase 4: User Story 2 - Chegar com medo (P1)

**Independent Test**: iniciar uma sessão e um subagente com o personagem.

- [X] T005 [US2] Desenhar a caminhada assustada e a espiada em `src/PixelOffice/Art/Characters/TinFoilHat.cs`

## Phase 5: User Story 3 - Pular no erro (P1)

**Independent Test**: provocar um erro e voltar ao trabalho.

- [X] T006 [US3] Desenhar os pulos em `src/PixelOffice/Art/Characters/TinFoilHat.cs`

## Phase 6: Polish

- [X] T007 Gerar `docs/design/abducao-proposta.png` e obter a aprovação do usuário
- [X] T008 Cobrir as animações em `tests/PixelOffice.Tests/TinFoilHatTests.cs`
- [X] T009 Comparar os outros doze personagens com a v0.3.0 e verificar a janela real

## Dependencies

T001 → T002 → T003 a T006 → T007 (aprovação) → T008 → T009.

**Em paralelo**: T003 com T005.

**MVP**: User Story 1.
