# Tasks: Horário do dia nas janelas

**Input**: Design documents from `/specs/027-window-daylight/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Guardar, fora do repositório, a referência dos cenários atuais fora das janelas, gerada de `src/PixelOffice/Art/`

## Phase 2: User Story 1 - Hora do dia (P1)

**Independent Test**: cada cenário em seis horas do dia.

- [X] T002 [US1] Criar `src/PixelOffice/Art/Sky.cs` e usá-lo em `src/PixelOffice/Art/Background.cs`
- [X] T003 [US1] Passar a hora aos cenários em `src/PixelOffice/Art/Scenarios/` e refazer o fundo em `src/PixelOffice/Art/OfficePainter.cs`
- [X] T004 [US1] Levar o `TimeProvider` à cena em `src/PixelOffice/Program.cs`, `src/PixelOffice/OfficeGame.cs` e `src/PixelOffice/Scene.cs`
- [X] T005 [P] [US1] Testar fases, continuidade e cenários em `tests/PixelOffice.Tests/SkyTests.cs` e `tests/PixelOffice.Tests/ScenarioTests.cs`

## Phase 3: Polish

- [X] T006 [P] Atualizar `README.md` e `docs/LEIA-ME.txt`
- [X] T007 Comparar com a referência da T001
- [X] T008 Gerar `docs/design/janelas-proposta.png` com o desenho real
- [X] T009 Executar a cena com um dia acelerado

## Dependencies

T001 → T002 → T003 → T004 → T007 → T008 → T009. **Em paralelo**: T005 e T006.
