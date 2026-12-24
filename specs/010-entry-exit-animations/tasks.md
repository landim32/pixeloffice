# Tasks: Animações de entrada e saída

**Input**: Design documents from `/specs/010-entry-exit-animations/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

Nada a preparar: sem dependência nova nem emenda da constitution.

## Phase 2: Foundational

- [X] T001 Incluir cópia com espelhamento e corte em `src/PixelOffice/Art/Canvas.cs`
- [X] T002 Criar as poses em pé e parada, comuns a todos, em `src/PixelOffice/Art/Characters/Character.cs`
- [X] T003 Desenhar quem caminha e quem senta ou sobe em `src/PixelOffice/Art/OfficePainter.cs`, com `Art/Mover.cs`
- [X] T004 Gerar `docs/design/animacoes-proposta.png` com o desenho real e obter a aprovação do usuário

## Phase 3: User Story 1 - Agente principal caminha (P1)

**Independent Test**: iniciar e encerrar uma sessão e acompanhar o trajeto.

- [X] T005 [P] [US1] Testar lado, ritmo, desistência, espera da cadeira e casos sem animação em `tests/PixelOffice.Tests/ChoreographyTests.cs`
- [X] T006 [US1] Criar as regras de movimento em `src/PixelOffice/Choreography.cs`
- [X] T007 [US1] Avançar os movimentos e mostrar etiquetas só de quem está sentado em `src/PixelOffice/Scene.cs`
- [X] T008 [US1] Limpar a cena ao iniciar ou parar o teste em `src/PixelOffice/OfficeGame.cs`

## Phase 4: User Story 2 - Subagente sob a mesa (P2)

**Independent Test**: no Modo Teste, subagentes sobem e descem em até 1 segundo.

- [X] T009 [US2] Testar e implementar a subida e a descida em `tests/PixelOffice.Tests/ChoreographyTests.cs` e `src/PixelOffice/Choreography.cs`

## Phase 5: User Story 3 - Mesmo padrão para todos (P3)

**Independent Test**: os nove personagens, em todos os visuais, entram e saem com a própria aparência.

- [X] T010 [P] [US3] Testar poses, ordem de desenho e corte na mesa em `tests/PixelOffice.Tests/OfficePainterTests.cs`

## Phase 6: Polish

- [X] T011 Executar o `quickstart.md` no executável publicado, com medição de CPU

## Dependencies

T001 → T002 → T003 → T004 (aprovação) → T006 → T007 → T008. T009 completa T006. T010 depende de T003.

**Em paralelo**: T005 e T010 alteram arquivos diferentes.

**MVP**: User Story 1.
