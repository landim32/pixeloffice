# Tasks: Monitor de agentes em proteção de tela e janela

**Input**: Design documents from `/specs/001-agent-monitor-screensaver/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

**Tests**: obrigatórios para as áreas listadas na constitution, só com dados fictícios.

## Phase 1: Setup

- [X] T001 Instalar o SDK do .NET 10 e criar `PixelOffice.sln` com `src/PixelOffice.Core/`, `src/PixelOffice/` e `tests/PixelOffice.Tests/`
- [X] T002 [P] Criar `.gitignore` para .NET na raiz do repositório

## Phase 2: Foundational

- [X] T003 Criar `Agent`, `AgentState` e `OfficeSnapshot` em `src/PixelOffice.Core/Office/`
- [X] T004 [P] Implementar a interpretação de argumentos em `src/PixelOffice/LaunchMode.cs`, conforme `contracts/command-line.md`
- [X] T005 [P] Testar os argumentos em `tests/PixelOffice.Tests/LaunchModeTests.cs`

## Phase 3: User Story 1 - Ver os agentes em uma pequena janela (P1)

**Goal**: todas as sessões e subagentes reais em uma janela.
**Independent Test**: comparar a janela com `claude agents --json`.

- [X] T006 [P] [US1] Testar leitura parcial, linhas inválidas, arquivo truncado e classificação em `tests/PixelOffice.Tests/TranscriptTests.cs`
- [X] T007 [P] [US1] Testar a leitura das sessões e dos subagentes em `tests/PixelOffice.Tests/MonitorTests.cs`
- [X] T008 [P] [US1] Implementar a classificação em `src/PixelOffice.Core/Monitoring/ToolClassifier.cs`
- [X] T009 [US1] Implementar a leitura incremental em `src/PixelOffice.Core/Monitoring/TranscriptTail.cs`
- [X] T010 [P] [US1] Implementar a consulta de sessões em `src/PixelOffice.Core/Monitoring/SessionSource.cs`
- [X] T011 [US1] Implementar o laço em segundo plano em `src/PixelOffice.Core/Monitoring/AgentMonitor.cs`
- [X] T012 [P] [US1] Implementar texto e cena provisória em `src/PixelOffice/TextCache.cs` e `src/PixelOffice/Scene.cs`
- [X] T013 [US1] Implementar a janela em `src/PixelOffice/OfficeGame.cs` e `src/PixelOffice/Program.cs`

**Checkpoint**: a janela mostra os agentes reais.

## Phase 4: User Story 2 - Saber quando um agente aguarda permissão (P1)

**Goal**: aviso visível enquanto a sessão espera pelo usuário.
**Independent Test**: provocar um pedido de permissão real.

- [X] T014 [P] [US2] Testar espera por permissão, por resposta e permissão negada em `tests/PixelOffice.Tests/MonitorTests.cs`
- [X] T015 [US2] Implementar os estados de espera em `src/PixelOffice.Core/Monitoring/AgentMonitor.cs`
- [X] T016 [US2] Desenhar o balão "!" em `src/PixelOffice/Scene.cs`

## Phase 5: User Story 3 - Usar como proteção de tela (P2)

**Goal**: tela cheia que encerra quando o usuário volta.
**Independent Test**: executar `/s` e mover o mouse.

- [X] T017 [US3] Implementar a saída por entrada e as janelas pretas em `src/PixelOffice/ScreenSaverExit.cs`
- [X] T018 [US3] Integrar `/s`, `/c` e `/p` em `src/PixelOffice/Program.cs` e `src/PixelOffice/OfficeGame.cs`

## Phase 6: User Story 4 - Perceber rapidamente quem precisa de atenção (P3)

**Goal**: erro, sono e prioridade visíveis à distância.
**Independent Test**: reproduzir cada estado com dados fictícios.

- [X] T019 [P] [US4] Testar prioridade, estabilidade e contador em `tests/PixelOffice.Tests/SeatMapTests.cs`
- [X] T020 [US4] Implementar `src/PixelOffice.Core/Office/SeatMap.cs`
- [X] T021 [US4] Desenhar ícones por estado, "Zzz" e contador em `src/PixelOffice/Scene.cs`

## Phase 7: Polish

- [X] T022 Executar `dotnet test` e conferir `/w` e `/s` com sessões reais, conforme `quickstart.md`
- [ ] T023 Medir CPU, memória e tempos dos critérios SC-001 a SC-006 e SC-009 (pendente: 8 h seguidas, 9 agentes reais e tempos exatos de SC-001, SC-002 e SC-009)
- [X] T024 Publicar o `.scr` localmente, conforme `quickstart.md`

## Dependencies

- Setup → Foundational → US1. US2, US3 e US4 dependem de US1 e são independentes entre si, exceto
  pelas edições em `Scene.cs`, que são sequenciais.

## Parallel Example: User Story 1

T008, T010 e T012 alteram arquivos distintos e podem ser feitas ao mesmo tempo, assim como T006 e T007.

## Implementation Strategy

MVP: US1 e US2, ambas P1. Depois, US3 e US4.
