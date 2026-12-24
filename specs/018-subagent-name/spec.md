# Feature Specification: Nome do Subagente

**Feature Branch**: `018-subagent-name`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Atualmente aparece "<nome-do-agente>" no agente e "<nome-do-agente> - subagente" para subagente. Deve aparecer o nome do subagente, ex.: "<nome-do-agente> - ux-designer", "<nome-do-agente> - react-developer" etc."

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **nome do agente** é o texto que já identifica o agente principal na mesa (o projeto),
e **nome do subagente** é o tipo com que ele foi acionado, como `ux-designer`.

### User Story 1 - Saber qual subagente está em cada mesa (Priority: P1)

O usuário olha para a mesa de um subagente e lê o nome do agente seguido do nome do subagente, em vez da
palavra genérica "subagente".

**Why this priority**: É o pedido. Hoje, vários subagentes do mesmo projeto têm o mesmo texto e não dá para distingui-los.

**Independent Test**: Acionar dois subagentes de tipos diferentes no mesmo projeto e ler as mesas.

**Acceptance Scenarios**:

1. **Given** um subagente `ux-designer` do projeto `loja-virtual`, **When** ele aparece no escritório, **Then** a mesa mostra "loja-virtual - ux-designer".
2. **Given** subagentes `ux-designer` e `react-developer` do mesmo projeto, **When** estão em atividade, **Then** cada mesa mostra o nome do seu próprio subagente.
3. **Given** um agente principal, **When** aparece no escritório, **Then** a mesa mostra só o nome do agente, como hoje.
4. **Given** o Modo Teste, **When** um subagente simulado aparece, **Then** a mesa mostra o nome dele no mesmo formato.

---

### User Story 2 - Ler o nome do subagente mesmo com projeto longo (Priority: P2)

Quando o texto não cabe na mesa, o nome do agente é encurtado, e o do subagente continua legível.

**Why this priority**: Sem isso, projetos de nome longo esconderiam justamente a informação pedida.

**Independent Test**: Usar um projeto de nome longo com um subagente `react-developer`.

**Acceptance Scenarios**:

1. **Given** um projeto de nome longo, **When** o texto não cabe na mesa, **Then** o nome do agente termina com reticências e " - react-developer" aparece inteiro.
2. **Given** um nome de subagente que, sozinho, não cabe na mesa, **When** é exibido, **Then** ele também é encurtado com reticências, sem sair da área da mesa.

### Edge Cases

- **Subagente sem nome informado**: mostra a palavra genérica de hoje, no idioma escolhido ("loja-virtual - subagente").
- **Nome conhecido só depois de o subagente aparecer**: a mesa passa a mostrar o nome assim que ele é conhecido.
- **Vários subagentes com o mesmo nome no mesmo projeto**: mostram o mesmo texto, sem numeração.
- **Subagente sem projeto conhecido**: usa o texto atual de projeto desconhecido, seguido do nome do subagente.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: A mesa de um subagente MUST mostrar "<nome do agente> - <nome do subagente>".
- **FR-002**: O nome do subagente MUST aparecer exatamente como foi informado, sem tradução nem mudança de maiúsculas.
- **FR-003**: Sem nome informado, MUST mostrar a palavra genérica "subagente" no idioma escolhido, no mesmo formato.
- **FR-004**: Quando o texto não couber, MUST encurtar primeiro o nome do agente e manter o nome do subagente inteiro; o do subagente só MUST ser encurtado se não couber sozinho.
- **FR-005**: A mesa do agente principal MUST continuar como está.
- **FR-006**: A regra MUST valer na janela, na proteção de tela e no Modo Teste.
- **FR-007**: A segunda linha da mesa, com o nome da sessão, e a etiqueta de estado MUST continuar como estão.
- **FR-008**: O sistema MUST NOT exibir a descrição da tarefa nem o texto do pedido feito ao subagente.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% dos subagentes com nome informado, a mesa mostra esse nome.
- **SC-002**: O usuário distingue dois subagentes de tipos diferentes do mesmo projeto só pela leitura das mesas.
- **SC-003**: Com projetos de até 40 caracteres, os nomes `ux-designer`, `react-developer`, `dotnet-developer` e `general-purpose` aparecem inteiros.
- **SC-004**: Nenhum texto sai da área da mesa em nenhum tamanho de escritório.

## Assumptions

- O nome do subagente é o tipo com que ele foi acionado, o mesmo já usado na lista de agentes das configurações, que não muda.
- O separador passa a ser " - ", como nos exemplos do pedido, no lugar do ponto usado hoje.
- O nome do subagente já é conhecido pelo programa; nenhum dado novo é lido nem gravado.
