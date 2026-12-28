# Feature Specification: Horário do dia nas janelas

**Feature Branch**: `027-window-daylight`
**Created**: 2026-12-28
**Status**: Draft
**Input**: User description: "Em todos os cenários, a janela deve ter o horário do dia, amanhece às 6 da manhã e anoitece às 18h, deve mostrar nascer do sol, entardecer, anoitecer e a madrugada"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver pela janela a hora do dia (Priority: P1)

Em qualquer cenário, as janelas do escritório mostram o céu da hora local: o sol nasce às 6h, atravessa o
céu e se põe às 18h; depois vêm o anoitecer, a noite estrelada com lua e a madrugada.

**Why this priority**: É o pedido inteiro.

**Independent Test**: Exibir cada cenário em várias horas do dia e comparar as janelas.

**Acceptance Scenarios**:

1. **Given** 6h, **When** a cena é exibida, **Then** o sol aparece junto aos prédios, com o céu alaranjado do amanhecer.
2. **Given** 12h, **When** a cena é exibida, **Then** o céu é azul claro, com o sol no alto e sem estrelas.
3. **Given** 17h, **When** a cena é exibida, **Then** o céu está dourado, com o sol baixo do outro lado.
4. **Given** 18h30, **When** a cena é exibida, **Then** o sol já se pôs, o céu está arroxeado e as primeiras estrelas aparecem.
5. **Given** 3h, **When** a cena é exibida, **Then** o céu é o mais escuro do dia, com lua, estrelas e quase todas as janelas dos prédios apagadas.
6. **Given** a cena aberta por horas, **When** o tempo passa, **Then** o céu muda aos poucos, sem saltos e sem reabrir o programa.

### Edge Cases

- **Virada da meia-noite**: a mudança é contínua.
- **Relógio do Windows alterado ou horário de verão**: a janela segue a nova hora em até 1 minuto.
- **Escritório com várias janelas**: todas mostram a mesma hora.
- **Natal**: a neve continua a cair e a cobrir os prédios, de dia e de noite.
- **Ano Novo**: a lua e as estrelas fixas dão lugar às da hora.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: As janelas de todos os cenários MUST mostrar o céu da hora local do computador.
- **FR-002**: O sol MUST nascer às 6h e se pôr às 18h, todos os dias, e cruzar a janela entre as duas horas.
- **FR-003**: MUST haver aparências distintas para madrugada, nascer do sol, dia, entardecer, anoitecer e noite, com passagem gradual entre elas.
- **FR-004**: A lua e as estrelas MUST aparecer só com o céu escuro; as luzes dos prédios, só do entardecer ao amanhecer, e poucas na madrugada.
- **FR-005**: O céu MUST ser atualizado pelo menos uma vez por minuto com a cena aberta.
- **FR-006**: Nada fora das janelas MUST mudar em nenhum cenário.
- **FR-007**: Os enfeites próprios de cada cenário, como a neve do Natal, MUST continuar.
- **FR-008**: O recurso MUST funcionar de 9 a 100 lugares, na janela, na proteção de tela e no Modo Teste.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: As seis fases são distinguíveis à primeira vista em 100% dos cenários.
- **SC-002**: Entre dois minutos seguidos, a cor do céu nunca dá um salto perceptível.
- **SC-003**: Fora das janelas, a cena é idêntica à anterior, pixel a pixel.
- **SC-004**: A fluidez é a mesma de antes.

## Assumptions

- Os horários são fixos: não dependem de estação do ano, cidade ou previsão do tempo, o que exigiria rede.
- A luz dentro do escritório não muda; só a vista da janela.
- Não há opção para desligar.
