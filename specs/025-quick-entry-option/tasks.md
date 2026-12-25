# Tasks: Entrada e saída rápida opcional

**Input**: Design documents from `/specs/025-quick-entry-option/`

## Phase 1: Foundational

- [x] T001 Informar o modo em `src/PixelOffice/Art/Mover.cs` e usá-lo em `src/PixelOffice/Art/OfficePainter.cs`
- [x] T002 Guardar `QuickEntry` em `src/PixelOffice.Core/Storage/Preferences.cs`

## Phase 2: User Story 1 - Desativar a entrada e saída rápida (P1)

**Independent Test**: desmarcar a opção e ver um subagente entrar e sair caminhando.

- [x] T003 [P] [US1] Testar a caminhada dos subagentes e as exceções em `tests/PixelOffice.Tests/ChoreographyTests.cs`
- [x] T004 [US1] Escolher o modo por entrada e saída em `src/PixelOffice/Choreography.cs`
- [x] T005 [US1] Criar a opção em `src/PixelOffice/Settings/SettingsForm.cs` e os textos em `src/PixelOffice/Localization/`
- [x] T006 [US1] Levar a escolha à cena em `src/PixelOffice/Program.cs`, `OfficeGame.cs` e `Scene.cs`

## Phase 3: User Story 2 - Manter ou reativar a rápida (P2)

**Independent Test**: mudar a opção com o escritório aberto e reabrir o programa.

- [x] T007 [P] [US2] Testar padrão e gravação em `tests/PixelOffice.Tests/PreferencesTests.cs`
- [x] T008 [P] [US2] Testar a mudança da opção com alguém sentado ou em movimento em `tests/PixelOffice.Tests/ChoreographyTests.cs`

## Phase 4: Polish

- [x] T009 [P] Atualizar `README.md`
- [x] T010 Rodar `dotnet test` e o roteiro de `quickstart.md` em uma janela real

## Dependencies

T001 e T002 antes do resto; T003 antes de T004; T005 e T006 dependem de T002 e T004; T010 por último.
T003 e T007 podem ser feitos em paralelo. O MVP é a User Story 1.
