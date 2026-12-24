# Tasks: Escritório que expande

**Input**: Design documents from `/specs/008-expandable-office/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Emendar `.specify/memory/constitution.md` (1.5.0)

## Phase 2: Foundational

O desenho em qualquer tamanho é a base das três histórias.

- [X] T002 Estender a parede em `src/PixelOffice/Art/Background.cs` e `src/PixelOffice/Art/Canvas.cs`
- [X] T003 Calcular cena e lugares para cada tamanho em `src/PixelOffice/Art/OfficePainter.cs`
- [X] T004 Obter a aprovação do usuário para 16 e 25 lugares em `docs/design/escritorio-expandido-proposta.png`

## Phase 3: User Story 1 - Ver todos os agentes (P1)

**Independent Test**: de 1 a 100 agentes, o tamanho é o menor possível e todos têm lugar.

- [X] T005 [P] [US1] Testar os tamanhos em `tests/PixelOffice.Tests/SeatMapTests.cs`
- [X] T006 [P] [US1] Testar a cena de cada tamanho em `tests/PixelOffice.Tests/OfficePainterTests.cs`
- [X] T007 [US1] Escolher o tamanho e remover o contador em `src/PixelOffice.Core/Office/SeatMap.cs` e `OfficeSnapshot.cs`
- [X] T008 [US1] Trocar a cena quando o tamanho muda em `src/PixelOffice/Scene.cs` e `src/PixelOffice/TextCache.cs`
- [X] T009 [US1] Remover o texto do contador de `src/PixelOffice/Localization/`

## Phase 4: User Story 2 - Reconhecer o escritório (P2)

**Independent Test**: do 9º ao 10º agente, os nove primeiros mantêm fileira, coluna, personagem e cores.

- [X] T010 [US2] Manter fileira e coluna em `src/PixelOffice.Core/Office/SeatMap.cs` (testes em `SeatMapTests.cs`)

## Phase 5: User Story 3 - Voltar ao tamanho menor (P3)

**Independent Test**: com 9 agentes por 30 segundos, o escritório volta a 9 lugares.

- [X] T011 [US3] Encolher após a espera em `src/PixelOffice.Core/Office/SeatMap.cs` e `Monitoring/AgentMonitor.cs` (testes em `SeatMapTests.cs`)

## Phase 6: Polish

- [X] T012 Conferir o executável com 9, 10, 25 e 100 agentes: imagem, janela e uso de processador

## Dependencies

T002 → T003 → T004 → US1 → US2 → US3 → T012. T005 e T006 podem ser feitos em paralelo.
MVP: US1.
