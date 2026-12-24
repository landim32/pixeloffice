# Tasks: Cenários do escritório

**Input**: Design documents from `/specs/011-office-scenarios/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Guardar, fora do repositório, a referência pixel a pixel do desenho atual, gerada de `src/PixelOffice/Art/`

## Phase 2: Foundational

- [X] T002 Criar `src/PixelOffice/Art/Scenarios/Scenario.cs` e transformar `src/PixelOffice/Art/Background.cs` em peças compartilhadas
- [X] T003 [P] Incluir os textos em `src/PixelOffice/Localization/` (`Texts.cs`, `Strings.resx`, `Strings.pt-BR.resx`)

## Phase 3: User Story 3 - Escritório comum como está (P2, base das demais)

**Independent Test**: comparar com a referência da T001.

- [X] T004 [US3] Criar `src/PixelOffice/Art/Scenarios/CommonOffice.cs` e usar o cenário em `src/PixelOffice/Art/OfficePainter.cs`

## Phase 4: User Story 1 - Natal (P1)

**Independent Test**: conferir os enfeites com 9, 16 e 25 lugares.

- [X] T005 [US1] Criar `src/PixelOffice/Art/Scenarios/ChristmasOffice.cs`
- [X] T006 [US1] Gerar `docs/design/natal-proposta.png` com o desenho real e obter a aprovação do usuário
- [X] T007 [P] [US1] Testar pisca-pisca, árvores e enfeites atrás de tudo em `tests/PixelOffice.Tests/ScenarioTests.cs`

## Phase 5: User Story 2 - Escolha nas configurações (P1)

**Independent Test**: trocar com o escritório aberto, fechar e reabrir.

- [X] T008 [P] [US2] Testar gravação e valores desconhecidos em `tests/PixelOffice.Tests/PreferencesTests.cs`
- [X] T009 [US2] Gravar o cenário em `src/PixelOffice.Core/Storage/Preferences.cs`
- [X] T010 [US2] Trocar o cenário com o escritório aberto em `src/PixelOffice/Scene.cs` e `src/PixelOffice/Program.cs`
- [X] T011 [US2] Incluir a opção em `src/PixelOffice/Settings/SettingsForm.cs`

## Phase 6: Polish

- [X] T012 [P] Descrever a opção em `docs/LEIA-ME.txt`
- [X] T013 Executar o `quickstart.md` no executável publicado, com medição de CPU

## Dependencies

T001 → T002 → T004 → T005 → T006 (aprovação) → T009 → T010 → T011 → T013.

**Em paralelo**: T003, T007, T008 e T012 alteram arquivos diferentes.

**MVP**: User Stories 1 e 2, juntas.
