# Feature Specification: Novas animações do Chapéu de alumínio

**Feature Branch**: `021-tinfoil-abduction`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Mude as animações do chapeu de aluminio, ao ir embora ele deve ser abduzido por um disco voador. Ele sempre sair abduzido. Ao chegar ele deve chegar com medo, olhando para todos os dados. Ao dar erro, ele se levanta e pula desesperado"

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **agente principal** é o que representa uma sessão; **subagente** é o iniciado por
um agente principal. O personagem é o **Chapéu de alumínio**, já existente.

### User Story 1 - Ser abduzido ao ir embora (Priority: P1)

Quando o agente termina, um disco voador desce sobre o lugar do Chapéu de alumínio, acende um feixe de
luz, puxa o personagem para dentro e vai embora. Ele sai sempre assim, seja agente principal ou subagente.

**Why this priority**: É o primeiro pedido, e o que mais muda a cena.

**Independent Test**: Encerrar uma sessão e um subagente que usam o personagem e acompanhar a saída.

**Acceptance Scenarios**:

1. **Given** um agente principal com o personagem, **When** ele termina, **Then** o disco desce sobre ele, o feixe acende, ele sobe flutuando e se debatendo, some no disco, o feixe apaga e o disco sai por cima da cena.
2. **Given** um subagente com o personagem, **When** ele termina, **Then** a saída é a mesma do agente principal.
3. **Given** a abdução em andamento, **When** ela termina, **Then** restam só a cadeira vazia e o monitor apagado, sem disco nem luz.
4. **Given** dois agentes com o personagem que terminam juntos, **When** saem, **Then** cada um tem o próprio disco.

---

### User Story 2 - Chegar com medo (Priority: P1)

O Chapéu de alumínio chega desconfiado: encolhido, tremendo e olhando para todos os lados, como quem teme
estar sendo seguido.

**Why this priority**: Também foi pedido expressamente e é visto em toda chegada.

**Independent Test**: Iniciar uma sessão e um subagente com o personagem e acompanhar a chegada.

**Acceptance Scenarios**:

1. **Given** um agente principal com o personagem, **When** ele chega, **Then** caminha encolhido, de olhos arregalados, virando o rosto para a frente e para trás até sentar.
2. **Given** um subagente com o personagem, **When** ele chega, **Then** surge por baixo da mesa espiando primeiro só com os olhos, olha para os dois lados e termina de subir.
3. **Given** o personagem que acabou de se sentar, **When** a chegada termina, **Then** ele assume a pose normal do estado do agente.

---

### User Story 3 - Pular desesperado no erro (Priority: P1)

Quando uma ferramenta dá erro, o Chapéu de alumínio se levanta da cadeira e pula desesperado, com os
braços para o alto, até o erro passar.

**Why this priority**: É o terceiro pedido expresso e torna o erro muito mais visível.

**Independent Test**: Provocar um erro em um agente com o personagem e depois fazê-lo voltar ao trabalho.

**Acceptance Scenarios**:

1. **Given** o personagem trabalhando, **When** ocorre um erro, **Then** ele se levanta e passa a pular no próprio lugar, de braços agitados e boca aberta.
2. **Given** o personagem pulando, **When** o erro continua, **Then** os pulos se repetem sem parar.
3. **Given** o personagem pulando, **When** o agente volta a trabalhar, **Then** ele se senta e retoma a pose normal.
4. **Given** o personagem com erro, **When** o usuário lê a mesa, **Then** a etiqueta "Erro" continua visível e igual à dos outros personagens.

### Edge Cases

- **Agente que termina antes de completar a chegada**: é abduzido do ponto em que está, no caminho ou meio escondido pela mesa.
- **Agente que termina com erro, dormindo ou recebendo carinho do gato**: a abdução começa na posição sentada; o gato não é levado.
- **Agente que volta durante a abdução**: vale a regra atual de quem retorna enquanto sai: ele volta para a cadeira, e o disco some.
- **Outro agente que precisa do mesmo lugar**: espera a cadeira vagar, como hoje.
- **Fileira de cima**: o disco cabe na cena, cortado apenas pela borda superior ao entrar e sair.
- **Fileiras do meio e de baixo**: durante os poucos segundos da abdução, disco e feixe podem passar na frente do lugar de trás.
- **Troca de personagem durante a saída**: a saída continua com o jeito do novo personagem, sem pular pela cena.
- **Escritório que muda de tamanho durante a abdução**: o disco acompanha o lugar da pessoa.
- **Programa aberto ou retomado com agentes já ativos**: aparecem sentados, sem chegada, como hoje.
- **Modo Teste parado ou dados indisponíveis**: a cena é limpa sem abdução, como hoje.

## Requirements *(mandatory)*

### Functional Requirements

**Saída**

- **FR-001**: O Chapéu de alumínio MUST sair sempre abduzido por um disco voador, como agente principal e como subagente.
- **FR-002**: A abdução MUST ter, nesta ordem: disco descendo, feixe aceso, personagem subindo pelo feixe até sumir no disco, feixe apagado e disco indo embora por cima.
- **FR-003**: O personagem MUST NOT caminhar para fora nem afundar na mesa ao sair.
- **FR-004**: A abdução completa MUST durar entre 2 e 4 segundos.
- **FR-005**: Cada personagem abduzido MUST ter o próprio disco, e ao fim MUST NOT sobrar disco nem luz na cena.
- **FR-006**: O disco MUST seguir o estilo de pixel art aprovado, desenhado sem imagens externas.

**Chegada**

- **FR-007**: Como agente principal, MUST chegar caminhando encolhido e assustado, olhando repetidamente para os dois lados.
- **FR-008**: Como subagente, MUST surgir por baixo da mesa espiando, olhar para os dois lados e então terminar de subir.
- **FR-009**: Em qualquer chegada, MUST olhar ao menos uma vez para cada lado antes de se sentar.
- **FR-010**: O trajeto MUST ser o atual, e a chegada como subagente MUST durar no máximo 2 segundos.

**Erro**

- **FR-011**: Durante o erro, MUST ficar em pé no próprio lugar e pular repetidamente, com braços agitados e expressão de desespero, até o estado mudar.
- **FR-012**: Os pulos MUST NOT encobrir a etiqueta do próprio agente nem invadir os lugares ao lado.
- **FR-013**: Quando o erro termina, MUST voltar a ficar sentado.

**Geral**

- **FR-014**: As animações MUST valer para os três visuais do personagem.
- **FR-015**: As demais poses do personagem, inclusive trabalho, passatempo, sono e carinho no gato, MUST continuar iguais.
- **FR-016**: Os outros doze personagens MUST continuar idênticos em aparência, poses, chegada e saída.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% das saídas animadas do personagem, de agentes principais e subagentes, ele é levado pelo disco.
- **SC-002**: Em 100% das chegadas animadas, ele olha ao menos uma vez para cada lado antes de se sentar.
- **SC-003**: O usuário percebe o erro do personagem em até 2 segundos olhando a cena, mesmo sem ler a etiqueta.
- **SC-004**: Após 100% das abduções, a cena fica igual à de um lugar vazio em até 4 segundos.
- **SC-005**: Em 100% das situações comparadas, os outros doze personagens ficam idênticos aos da versão anterior.
- **SC-006**: A fluidez da cena é a mesma da versão anterior, inclusive com várias abduções ao mesmo tempo.

## Assumptions

- "Olhando para todos os dados" é entendido como "olhando para todos os lados".
- "Ele sempre sair abduzido" inclui os subagentes, que hoje descem por baixo da mesa.
- A chegada mantém os caminhos atuais: o agente principal vem caminhando, e o subagente surge por baixo da mesa. Muda só o comportamento assustado.
- O disco aparece apenas na saída; não há som, como no resto do programa.
- O programa mostra o estado "Erro" pelo mesmo tempo de hoje; se o erro durar pouco, os pulos também duram pouco.
- Antes do desenvolvimento, uma imagem das animações será apresentada para aprovação, como nas mudanças visuais anteriores.
