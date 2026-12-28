# Feature Specification: Objetos em cima das mesas

**Feature Branch**: `029-desk-objects`
**Created**: 2026-12-28
**Status**: Draft
**Input**: User description: "Crie objetos aleatórios em cima de algumas mesas, como copos, copo com flor, porta-retratos, um pato de borracha, etc."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver mesas com objetos variados (Priority: P1)

O usuário abre o PixelOffice e vê, em cima de algumas mesas, pequenos objetos do dia a dia: copo, copo com
flor, porta-retratos, pato de borracha e outros. As demais mesas ficam livres, e o escritório parece habitado.

**Why this priority**: É o pedido inteiro.

**Independent Test**: Abrir o escritório com 9, 16 e 25 lugares e conferir quais mesas têm objetos e quais são eles.

**Acceptance Scenarios**:

1. **Given** o escritório com 9 lugares, **When** a cena é exibida, **Then** de 4 a 6 mesas têm um objeto cada, todos diferentes entre si, e as outras não têm nenhum.
2. **Given** qualquer cenário, comum ou comemorativo, **When** a cena é exibida, **Then** os objetos aparecem do mesmo jeito.
3. **Given** uma mesa com objeto, **When** o lugar está vazio ou ocupado, **Then** o objeto continua no mesmo ponto da mesa e pode ser reconhecido.

---

### User Story 2 - Encontrar um escritório diferente a cada vez (Priority: P2)

A cada abertura do programa, os objetos e as mesas são sorteados de novo. Enquanto ele está aberto, nada muda
de lugar.

**Why this priority**: É o "aleatório" do pedido; dá variedade sem distrair.

**Independent Test**: Abrir o programa algumas vezes e comparar as mesas; depois, deixá-lo aberto enquanto agentes entram e saem.

**Acceptance Scenarios**:

1. **Given** o programa fechado, **When** o usuário o abre de novo, **Then** os objetos são sorteados outra vez.
2. **Given** a cena aberta, **When** agentes chegam, saem ou mudam de ação, ou o cenário é trocado, **Then** os objetos continuam os mesmos, nas mesmas mesas.
3. **Given** a cena aberta, **When** o escritório cresce, **Then** as mesas que já existiam mantêm os objetos e algumas das novas também têm; se ele encolher e crescer de novo, cada mesa volta com o mesmo objeto.

### Edge Cases

- **Gato na mesa**: ele passa na frente do objeto, sem derrubá-lo nem desviar.
- **Personagem que ocupa mais espaço ou mexe no monitor** (guitarra, metralhadora, almofada): fica na frente do objeto.
- **Fogos e confete**: passam na frente do objeto da mesa de quem saiu.
- **Enfeites entre as mesas** (árvore, balões, plumas): ficam atrás do objeto.
- **Escritório muito grande**: os objetos se repetem, mas nunca em mesas vizinhas.
- **Sorteio repetido**: dois sorteios seguidos podem, raramente, ser iguais.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST ter pelo menos 8 objetos diferentes: copo, copo com flor, porta-retratos, pato de borracha, caneca, cacto pequeno, pilha de livros e cubo colorido.
- **FR-002**: Cada mesa MUST ter no máximo um objeto, e de 40% a 70% das mesas MUST ter um.
- **FR-003**: Os objetos e as mesas MUST ser sorteados a cada abertura do programa.
- **FR-004**: Com a cena aberta, cada mesa MUST manter o seu objeto, ou a falta dele, mesmo com chegadas, saídas, troca de cenário e mudança de tamanho do escritório.
- **FR-005**: Um objeto MUST NOT se repetir em mesas vizinhas, na mesma fileira ou na de cima e na de baixo. Com 9 lugares, nenhum se repete.
- **FR-006**: O objeto MUST ficar apoiado no tampo, no espaço livre ao lado do monitor, sem sair da própria mesa.
- **FR-007**: O objeto MUST NOT encobrir personagem, gato, monitor, balão de aviso ou texto.
- **FR-008**: Cada objeto MUST ser reconhecível pela forma, e não só pela cor, e seguir o estilo dos outros móveis.
- **FR-009**: Os objetos MUST ficar parados e sem brilho nem piscada.
- **FR-010**: Os objetos MUST aparecer em todos os cenários, de 9 a 100 lugares, na janela, na proteção de tela e no Modo Teste.
- **FR-011**: Fora dos objetos, a cena MUST continuar idêntica.

### Key Entities

- **Objeto de mesa**: um tipo de enfeite, com desenho próprio.
- **Arrumação**: qual objeto, ou nenhum, cabe a cada mesa enquanto o programa está aberto; não é gravada.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% dos sorteios verificados, de 9 a 100 lugares, de 40% a 70% das mesas têm objeto, sem repetição entre vizinhas.
- **SC-002**: Em 100% dos tamanhos, nenhum objeto encobre personagem, gato, monitor, aviso ou texto.
- **SC-003**: Em pelo menos 9 de cada 10 aberturas, a arrumação é diferente da anterior.
- **SC-004**: O usuário reconhece cada objeto na janela de tamanho inicial, sem legenda.
- **SC-005**: Fora da área dos objetos, a cena fica idêntica à atual, pixel a pixel.

## Assumptions

- "Aleatório" é por mesa e por abertura do programa; os objetos não pertencem aos agentes.
- Os objetos são só decoração: ninguém os usa e não há opção para desligá-los.
- São os mesmos em todos os cenários; objetos próprios de cada data ficam para outra entrega.
- A caneca da mesa é independente da que alguns personagens já seguram quando estão ociosos.
- O porta-retratos mostra uma figura genérica, sem pessoa real.
