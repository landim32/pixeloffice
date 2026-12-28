# Tasks: Cenário de Carnaval e troca automática de cenário

**Input**: Design documents from `/specs/028-carnival-auto-scenario/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Guardar, fora do repositório, a referência pixel a pixel dos cenários atuais, gerada de `src/PixelOffice/Art/`

## Phase 2: Foundational

- [X] T002 [P] Incluir `ScenarioCarnival` e `ScenarioAutomatic` em `src/PixelOffice/Localization/` (`Texts.cs`, `Strings.resx`, `Strings.pt-BR.resx`)

## Phase 3: User Story 1 - Decoração (P1)

**Independent Test**: conferir os enfeites com 9, 16 e 25 lugares.

- [X] T003 [US1] Criar `src/PixelOffice/Art/Scenarios/CarnivalOffice.cs` e incluí-lo em `src/PixelOffice/Art/Scenarios/Scenario.cs`
- [X] T004 [P] [US1] Testar serpentinas, camadas e janelas em `tests/PixelOffice.Tests/ScenarioTests.cs` e o gato em `tests/PixelOffice.Tests/CatPaintingTests.cs`

## Phase 4: User Story 2 - Troca automática (P1)

**Independent Test**: datas dentro, no limite e fora de cada semana.

- [X] T005 [P] [US2] Criar `src/PixelOffice/Art/Scenarios/Holidays.cs` com as datas e a regra da semana
- [X] T006 [US2] Trocar `Current` por `Automatic`, `Choice` e `On(DateOnly)` em `src/PixelOffice/Art/Scenarios/Scenario.cs` e usar o cenário do dia em `src/PixelOffice/Scene.cs`
- [X] T007 [US2] Incluir "Automático" na lista de `src/PixelOffice/Settings/SettingsForm.cs`
- [X] T008 [P] [US2] Testar as datas de 2026 a 2050 e a escolha em `tests/PixelOffice.Tests/HolidaysTests.cs`

## Phase 5: User Story 3 - Confete (P2)

**Independent Test**: "Remover agente" no Modo Teste.

- [X] T009 [US3] Criar `src/PixelOffice/Art/Confetti.cs`, ligá-lo ao `CarnivalOffice` e guardar a saída pelo efeito mais longo em `src/PixelOffice/Choreography.cs`
- [X] T010 [P] [US3] Testar o confete (lugar, pessoas, sem clarão, só no Carnaval) em `tests/PixelOffice.Tests/ScenarioTests.cs`

## Phase 6: Polish

- [X] T011 [P] Atualizar `README.md` e `docs/LEIA-ME.txt`
- [X] T012 Comparar os cenários anteriores com a referência da T001
- [X] T013 Gerar `docs/design/carnaval-proposta.png` com o desenho real
- [X] T014 Executar o cenário e a troca automática no modo janela, com data simulada, sem alterar as preferências do usuário

## Dependencies

T002 → T003 → T009; T005 → T006 → T007; tudo → T012 → T013 → T014.

**Em paralelo**: T004, T008, T010 (testes) e T011 (documentação) com o código, pelo contrato do plano.

**MVP**: User Stories 1 e 2.
