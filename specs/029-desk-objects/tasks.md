# Tasks: Objetos em cima das mesas

**Input**: Design documents from `/specs/029-desk-objects/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md

## Phase 1: Setup

- [X] T001 Guardar, fora do repositório, a referência pixel a pixel da cena atual, gerada de `src/PixelOffice/Art/`

## Phase 2: User Story 1 - Mesas com objetos (P1)

**Independent Test**: conferir os objetos com 9, 16 e 25 lugares.

- [X] T002 [US1] Criar `src/PixelOffice/Art/DeskObjects.cs` com o desenho dos 8 objetos
- [X] T003 [US1] Desenhar o objeto de cada mesa, antes do monitor, em `src/PixelOffice/Art/OfficePainter.cs`
- [X] T004 [P] [US1] Testar limites, camadas e diferenças entre os objetos em `tests/PixelOffice.Tests/DeskObjectsTests.cs`

## Phase 3: User Story 2 - Sorteio (P2)

**Independent Test**: abrir algumas vezes; mudar o tamanho com a cena aberta.

- [X] T005 [US2] Sortear por anéis em `src/PixelOffice/Art/DeskObjects.cs` e guardar o sorteio em `src/PixelOffice/Scene.cs`
- [X] T006 [P] [US2] Testar proporção, vizinhança e permanência em `tests/PixelOffice.Tests/DeskObjectsTests.cs`

## Phase 4: Polish

- [X] T007 [P] Atualizar `README.md` e `docs/LEIA-ME.txt`
- [X] T008 Comparar a cena sem objetos com a referência da T001
- [X] T009 Gerar `docs/design/objetos-proposta.png` com o desenho real
- [X] T010 Executar no modo janela, com crescimento do escritório, sem alterar as preferências do usuário

## Dependencies

T002 → T003 → T005 → T008 → T009 → T010.

**Em paralelo**: T004 e T006 (testes) e T007 (documentação) com o código, pelo contrato do plano.

**MVP**: User Story 1.
