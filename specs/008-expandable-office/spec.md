# Feature Specification: Escritório que expande

**Feature Branch**: `008-expandable-office`
**Created**: 2026-12-23
**Status**: Draft
**Input**: User description: "O escritório deve poder expandir: começa com 9 espaços; ao atingir esses 9, o escritório deve expandir para um número que fique proporcional (se possível aumentando uma linha e uma coluna)"

## Clarifications

### Session 2026-12-23

- Q: Até que tamanho o escritório pode crescer? → A: Sem limite. Todos os agentes aparecem, mesmo que personagens e textos fiquem muito pequenos.
- Q: Quando expandir de 9 para 16 lugares? → A: No 10º agente. Com exatamente 9, o escritório fica cheio, no tamanho atual.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver todos os agentes (Priority: P1)

O usuário executa mais de nove agentes ao mesmo tempo. O escritório ganha uma fileira e uma coluna, e todos aparecem trabalhando, em vez de parte deles virar um contador "+N fora da cena".

**Why this priority**: É o pedido principal. Hoje, do décimo agente em diante, o usuário não vê o que está acontecendo.

**Independent Test**: Simular de 1 a 26 agentes e verificar o tamanho do escritório e a presença de todos.

**Acceptance Scenarios**:

1. **Given** de 0 a 9 agentes, **When** a cena é exibida, **Then** o escritório tem 9 lugares (3 fileiras de 3) e a aparência atual.
2. **Given** 9 agentes visíveis, **When** o 10º é iniciado, **Then** o escritório passa a ter 16 lugares (4 fileiras de 4) e mostra os 10.
3. **Given** 16 agentes visíveis, **When** o 17º é iniciado, **Then** o escritório passa a ter 25 lugares (5 fileiras de 5) e mostra os 17.
4. **Given** 12 agentes já em execução, **When** o usuário abre o PixelOffice, **Then** o escritório já aparece com 16 lugares.

---

### User Story 2 - Reconhecer o escritório depois da mudança (Priority: P2)

Quando o escritório muda de tamanho, o usuário continua encontrando cada agente: os que já estavam visíveis mantêm personagem, cores e posição relativa aos colegas.

**Why this priority**: Se todos trocassem de lugar a cada expansão, o usuário perderia a referência que construiu.

**Independent Test**: Com 9 agentes, iniciar o 10º e comparar fileira, coluna, personagem e cores dos 9 primeiros antes e depois.

**Acceptance Scenarios**:

1. **Given** 9 agentes visíveis, **When** o escritório expande, **Then** cada um continua na mesma fileira e na mesma coluna, com o mesmo personagem e as mesmas cores.
2. **Given** um escritório de qualquer tamanho, **When** ele é exibido, **Then** móveis, personagens e decoração mantêm as proporções, sem deformação, e o cenário preenche toda a cena.
3. **Given** a janela aberta em qualquer tamanho, **When** o escritório expande, **Then** a janela mantém o tamanho e a posição.

---

### User Story 3 - Voltar ao tamanho menor (Priority: P3)

Quando os agentes terminam, o escritório volta a um tamanho menor, e personagens e textos voltam a ficar grandes.

**Why this priority**: Sem isso, um pico de agentes deixaria tudo pequeno até o programa ser reaberto.

**Independent Test**: Com 16 lugares, encerrar agentes até restarem 9 e observar o escritório por um minuto.

**Acceptance Scenarios**:

1. **Given** 16 lugares e 10 agentes, **When** um deles termina e restam 9 por 30 segundos, **Then** o escritório volta a 9 lugares.
2. **Given** 16 lugares e 9 agentes há menos de 30 segundos, **When** outro agente é iniciado, **Then** o escritório continua com 16 lugares, sem encolher e crescer de novo.
3. **Given** o escritório prestes a encolher, **When** ele encolhe, **Then** só mudam de lugar os agentes que ocupavam a fileira ou a coluna removida.

### Edge Cases

- Muitos agentes de uma vez (por exemplo, de 5 para 30): o escritório vai direto ao tamanho necessário, sem passar pelos intermediários.
- Muitos agentes terminam de uma vez: depois do período de espera, vai direto ao menor tamanho em que todos cabem.
- Muitas dezenas de agentes: todos aparecem, ainda que textos fiquem ilegíveis. A cor da etiqueta e a pose continuam sendo desenhadas.
- Nome de projeto ou de sessão que não cabe no espaço do lugar: é encurtado com reticências, sem invadir o lugar vizinho.
- Falha temporária na leitura dos agentes: o escritório mantém o tamanho enquanto os últimos dados continuarem sendo exibidos.
- Mais instâncias do mesmo agente que visuais disponíveis: as cores se repetem, conforme a regra atual.

## Requirements *(mandatory)*

### Functional Requirements

**Tamanho**

- **FR-001**: O escritório MUST ter sempre o mesmo número de fileiras e de colunas, com no mínimo 3 de cada.
- **FR-002**: O sistema MUST usar o menor tamanho em que todos os agentes detectados tenham lugar: 9, 16, 25, 36 e assim por diante.
- **FR-003**: O escritório MUST expandir assim que um agente ficar sem lugar, sem limite de tamanho definido pelo produto.
- **FR-004**: O escritório MUST encolher somente depois que todos os agentes couberem em um tamanho menor por 30 segundos seguidos.
- **FR-005**: O contador "+N fora da cena" MUST deixar de existir, pois nenhum agente fica de fora.

**Continuidade**

- **FR-006**: Na expansão, cada agente visível MUST manter fileira, coluna, personagem e cores.
- **FR-007**: Ao encolher, MUST mudar de lugar apenas quem ocupava uma fileira ou coluna removida, mantendo personagem e cores.
- **FR-008**: Enquanto o tamanho não muda, cada agente MUST manter o lugar, como hoje.

**Aparência**

- **FR-009**: Com 9 lugares, a cena MUST ser igual à atual.
- **FR-010**: Em qualquer tamanho, o escritório MUST preencher a mesma área da cena atual, na mesma proporção entre largura e altura, sem deformar personagens ou móveis.
- **FR-011**: A decoração do escritório (janela, quadro, luminárias, servidores, gato) MUST continuar presente e se adequar ao espaço maior, no estilo aprovado.
- **FR-012**: Personagens, móveis e textos MUST diminuir na mesma proporção.
- **FR-013**: Etiquetas e nomes MUST NOT invadir os lugares vizinhos na mesma fileira.
- **FR-014**: A expansão MUST NOT alterar o tamanho nem a posição da janela.
- **FR-015**: O comportamento MUST ser o mesmo na janela, na proteção de tela e na miniatura do Windows.

### Key Entities

- **Escritório**: conjunto de lugares organizado em fileiras e colunas em igual número; tem um tamanho atual e muda conforme a quantidade de agentes.
- **Lugar**: posição identificada por fileira e coluna, vazia ou ocupada por um agente.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Com qualquer quantidade de 1 a 100 agentes, 100% deles aparecem na cena.
- **SC-002**: O escritório expande em até 3 segundos depois que o agente sem lugar é detectado.
- **SC-003**: Em 100% das expansões, os agentes que já estavam visíveis mantêm fileira, coluna, personagem e cores.
- **SC-004**: Oscilar entre 9 e 10 agentes a cada 10 segundos, por 5 minutos, causa uma única mudança de tamanho.
- **SC-005**: Com 25 agentes, o uso médio de processador fica abaixo de 5% da capacidade total da máquina.
- **SC-006**: Em tela cheia de 1920×1080 com 16 ou 25 lugares, o estado e o nome do projeto de cada agente podem ser lidos.
- **SC-007**: O usuário aprova em imagem os escritórios de 16 e 25 lugares antes de serem desenvolvidos.

## Assumptions

- O tamanho cresce de uma em uma fileira e coluna, como pedido: 3×3, 4×4, 5×5...
- Voltar ao tamanho menor não foi pedido explicitamente. Foi incluído porque, sem limite de crescimento, um pico deixaria a cena pequena permanentemente; os 30 segundos evitam idas e vindas.
- "Sem limite" vale para o produto. A legibilidade só é garantida até 25 lugares em tela cheia; o usuário aceitou que acima disso os textos fiquem ilegíveis.
- A mudança de tamanho é imediata, sem animação de transição.
- Escolher o tamanho manualmente fica fora desta feature.
- A regra da constitution sobre "mais de 9 agentes" (prioridade e contador) precisará ser emendada no planejamento.
