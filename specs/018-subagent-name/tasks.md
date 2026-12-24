# Tasks: Nome do Subagente

**Input**: Design documents from `/specs/018-subagent-name/`
**Prerequisites**: plan.md, spec.md, research.md

## Phase 1: Foundational

- [X] T001 Trocar `SubagentOf` pela palavra genérica em `src/PixelOffice/Localization/` (`Texts.cs` e os dois `.resx`)

## Phase 2: User Story 1 - Nome do subagente (P1)

**Independent Test**: acionar dois subagentes de tipos diferentes no mesmo projeto e ler as mesas.

- [X] T002 [US1] Escrever "projeto - subagente" em `src/PixelOffice/Scene.cs`

## Phase 3: User Story 2 - Projeto longo (P2)

**Independent Test**: usar um projeto de nome longo com um subagente `react-developer`.

- [X] T003 [US2] Encurtar só o projeto quando não couber, em `src/PixelOffice/Scene.cs`

## Phase 4: Polish

- [X] T004 [P] Conferir a palavra genérica nos dois idiomas em `tests/PixelOffice.Tests/TextsTests.cs`
- [X] T005 Executar o `quickstart.md` na janela real, em dois tamanhos

## Dependencies

T001 → T002 → T003 → T005; T004 depois da T001, em paralelo com as demais.

**MVP**: User Story 1.
