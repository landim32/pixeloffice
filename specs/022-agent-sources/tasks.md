# Tasks: Escolha das ferramentas monitoradas

**Input**: Design documents from `/specs/022-agent-sources/`

## Phase 1: Setup

- [x] T001 Emendar `.specify/memory/constitution.md` para 1.13.0 via `/speckit.constitution`

## Phase 2: Foundational

- [x] T002 Separar formato e leitura em `src/PixelOffice.Core/Monitoring/TranscriptTail.cs`, `AgentActivity.cs` e `ClaudeTranscript.cs`
- [x] T003 Mover a leitura do Claude para `src/PixelOffice.Core/Monitoring/AgentSource.cs` e `ClaudeSource.cs`
- [x] T004 Unir as fontes ativadas em `src/PixelOffice.Core/Monitoring/AgentMonitor.cs`, com `AgentTools.cs` e `DataStatus.Disabled`

## Phase 3: User Story 1 - Ligar e desligar o monitoramento (P1)

**Independent Test**: desmarcar e marcar o Claude com uma sessão aberta.

- [x] T005 [P] [US1] Testar preferências e fontes desativadas em `tests/PixelOffice.Tests/PreferencesTests.cs` e `MonitorTests.cs`
- [x] T006 [US1] Guardar `DisabledTools` em `src/PixelOffice.Core/Storage/Preferences.cs`
- [x] T007 [US1] Criar as caixas de seleção em `src/PixelOffice/Settings/SettingsForm.cs` e os textos em `Localization/`
- [x] T008 [US1] Aplicar a escolha em `src/PixelOffice/Program.cs`, `Scene.cs` e `Choreography.cs`

## Phase 4: User Story 2 - Qwen Code (P2)

**Independent Test**: acompanhar uma sessão do Qwen até fechá-la.

- [x] T009 [P] [US2] Testar sessões, ações, perguntas e subagentes em `tests/PixelOffice.Tests/QwenTests.cs`
- [x] T010 [US2] Implementar `LocalSource.cs`, `QwenSource.cs` e `QwenTranscript.cs` em `src/PixelOffice.Core/Monitoring/`

## Phase 5: User Story 3 - Copilot CLI (P2)

**Independent Test**: acompanhar uma sessão do Copilot até fechá-la.

- [x] T011 [P] [US3] Testar sessões, permissões, erros e subagentes em `tests/PixelOffice.Tests/CopilotTests.cs`
- [x] T012 [US3] Implementar `CopilotSource.cs` e `CopilotTranscript.cs` em `src/PixelOffice.Core/Monitoring/`

## Phase 6: Polish

- [x] T013 [P] Atualizar `README.md`
- [x] T014 Conferir os leitores com os registros reais e a janela com dados isolados, conforme `quickstart.md`

## Dependencies

T002 → T003 → T004 → US1; US2 e US3 dependem de T004 e são independentes entre si; Polish no fim.

**MVP**: User Story 1.
