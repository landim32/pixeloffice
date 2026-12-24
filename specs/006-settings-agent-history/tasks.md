# Tasks: Configurações, idioma e histórico de agentes

**Input**: Design documents from `/specs/006-settings-agent-history/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` (1.4.0)
- [X] T002 Obter a aprovação do usuário para os 27 visuais em `docs/design/variacoes-proposta.png`

## Phase 2: Foundational

- [X] T003 Criar leitura e troca atômica de JSON entre processos em `src/PixelOffice.Core/Storage/JsonFile.cs`

## Phase 3: User Story 1 - Mesmo agente, mesmo personagem (P1) 🎯 MVP

**Goal**: personagem do agente guardado no histórico e variações por instância.
**Independent Test**: reabrir o programa e executar três instâncias do mesmo agente.

- [X] T004 [P] [US1] Testar registro, sorteio, exclusão, concorrência e arquivo corrompido em `tests/PixelOffice.Tests/AgentHistoryTests.cs`
- [X] T005 [US1] Implementar o histórico em `src/PixelOffice.Core/Storage/AgentHistory.cs`
- [X] T006 [US1] Ler o tipo do subagente e consultar o histórico em `src/PixelOffice.Core/Monitoring/AgentMonitor.cs` (testes em `MonitorTests.cs`)
- [X] T007 [US1] Distribuir as variações em `src/PixelOffice.Core/Office/SeatMap.cs` (testes em `SeatMapTests.cs`)
- [X] T008 [US1] Criar os três visuais por personagem em `src/PixelOffice/Art/Characters/`

## Phase 4: User Story 3 - Idiomas (P3)

**Goal**: textos em inglês e português. **Independent Test**: trocar o idioma nos dois sentidos.
Vem antes da US2 porque a tela e o menu já nascem traduzidos.

- [X] T009 [US3] Criar `Texts.cs`, `Strings.resx` e `Strings.pt-BR.resx` em `src/PixelOffice/Localization/` e trocar todos os textos fixos
- [X] T010 [US3] Guardar o idioma em `src/PixelOffice.Core/Storage/Preferences.cs`
- [X] T011 [P] [US3] Testar traduções completas e idioma inicial em `tests/PixelOffice.Tests/TextsTests.cs`

## Phase 5: User Story 2 - Configurações nos dois modos (P2)

**Goal**: tela única e menu. **Independent Test**: abrir pelos dois caminhos e sair pelo menu.

- [X] T012 [US2] Criar a tela e a garantia de uma só aberta em `src/PixelOffice/Settings/`
- [X] T013 [US2] Criar o menu e desenhar a cena abaixo dele em `src/PixelOffice/OfficeGame.cs`
- [X] T014 [US2] Abrir a tela com `/c` e sem parâmetros em `src/PixelOffice/Program.cs`

## Phase 6: User Story 4 - Administrar agentes (P4)

**Goal**: listar e excluir. **Independent Test**: excluir, executar de novo e ver o agente voltar.

- [X] T015 [US4] Listar e excluir agentes em `src/PixelOffice/Settings/SettingsForm.cs`

## Phase 7: Polish

- [X] T016 [P] Atualizar `docs/LEIA-ME.txt`
- [X] T017 Conferir o executável publicado em arquivo único: idiomas, menu, `/s`, tempos e processador

## Dependencies

T003 → T005 → T006 → T007; T002 → T008; T009 → T012 → T013, T014, T015; tudo → T017.

## Parallel Example

T004 e T011 usam arquivos diferentes; T008 é independente de T009 e T010.

## Implementation Strategy

A US1 já entrega valor sozinha. As demais entram na mesma versão, pois a exclusão depende da tela.
