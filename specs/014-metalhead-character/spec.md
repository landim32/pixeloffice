# Feature Specification: Personagem Metaleiro

**Feature Branch**: `014-metalhead-character`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Crie um personagem com o estereótipo Metaleiro: o dormindo dele deve ser ele colocando um fone de ouvido e escutando música; quando der erro ele deve bater com a guitarra no monitor; ele deve chegar e sair batendo cabeça"

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **agente principal** é o que representa uma sessão; **subagente** é o iniciado por
um agente principal. **Bater cabeça** é balançar a cabeça para a frente e para trás, com o cabelo
acompanhando, como em um show de metal.

### User Story 1 - Ter o Metaleiro no escritório (Priority: P1)

O Metaleiro passa a ser o décimo primeiro personagem: cabelo comprido, camiseta preta com estampa e
colete com tachas. Ele pode ser sorteado para um agente novo ou escolhido nas configurações.

**Why this priority**: Sem o personagem, as animações próprias não têm onde aparecer.

**Independent Test**: Escolher o Metaleiro para um agente nas configurações e ver cada ação na cena.

**Acceptance Scenarios**:

1. **Given** a escolha de personagem nas configurações, **When** o usuário a abre, **Then** vê o Metaleiro entre as opções, com nome no idioma do programa.
2. **Given** um agente com o Metaleiro, **When** ele trabalha, lê, edita, planeja, executa ou espera, **Then** a pose e o aviso são os mesmos dos outros personagens.
3. **Given** um agente novo, **When** o personagem é sorteado, **Then** o Metaleiro participa com as mesmas regras dos demais.

---

### User Story 2 - Chegar e sair batendo cabeça (Priority: P1)

O Metaleiro bate cabeça enquanto chega e enquanto sai.

**Why this priority**: É um dos três comportamentos pedidos e aparece em todo agente que usa o personagem.

**Independent Test**: Iniciar e encerrar uma sessão e um subagente que usam o Metaleiro.

**Acceptance Scenarios**:

1. **Given** um agente principal com o Metaleiro, **When** ele entra ou sai, **Then** bate cabeça durante toda a caminhada, para o lado em que está virado.
2. **Given** um subagente com o Metaleiro, **When** ele aparece ou some, **Then** sobe ou desce por trás da mesa, como os demais, batendo cabeça.
3. **Given** o Metaleiro já sentado, **When** a entrada termina, **Then** ele para de bater cabeça e assume a pose da ação atual.

---

### User Story 3 - Bater com a guitarra no monitor quando dá erro (Priority: P1)

Quando uma ferramenta dá erro, o Metaleiro ergue a guitarra e bate com ela no monitor, repetidamente,
enquanto o erro durar.

**Why this priority**: É o comportamento mais marcante do pedido e destaca o erro na cena.

**Independent Test**: Provocar um erro em um agente com o Metaleiro e depois fazê-lo voltar ao trabalho.

**Acceptance Scenarios**:

1. **Given** o Metaleiro com erro, **When** o usuário olha a cena, **Then** ele ergue a guitarra, bate no próprio monitor, e o monitor treme e solta faíscas a cada batida.
2. **Given** o Metaleiro batendo no monitor, **When** o agente volta a trabalhar, **Then** a guitarra some e o monitor aparece inteiro.
3. **Given** o erro em andamento, **When** o usuário lê a mesa, **Then** a etiqueta "Erro", o nome do projeto e o da sessão continuam legíveis.

---

### User Story 4 - Ouvir música em vez de dormir (Priority: P2)

Quando o agente está há muito tempo parado, o Metaleiro coloca um fone de ouvido e escuta música, em vez
de dormir com "ZZZ".

**Why this priority**: Completa a personalidade, mas depende de o agente ficar parado por muito tempo.

**Independent Test**: Deixar um agente com o Metaleiro sem atividade por tempo suficiente para dormir.

**Acceptance Scenarios**:

1. **Given** o Metaleiro sentado, **When** o agente passa a dormir, **Then** ele pega o fone, coloca na cabeça e começa a ouvir música.
2. **Given** o Metaleiro ouvindo música, **When** o usuário olha a cena, **Then** ele está sentado, de olhos fechados, com a cabeça no ritmo e notas musicais acima dele, sem "ZZZ".
3. **Given** o Metaleiro ouvindo música, **When** o agente volta a trabalhar, **Then** o fone e as notas somem e a pose de trabalho aparece.

### Edge Cases

- **Agente que termina antes de completar a entrada**: a saída começa do ponto em que está, batendo cabeça.
- **Agente que já está dormindo ou com erro ao entrar**: primeiro chega batendo cabeça; depois coloca o fone ou pega a guitarra.
- **Agente que termina durante o erro ou a música**: sai sem a guitarra e sem o fone.
- **Erro que dura menos que uma batida**: o movimento é interrompido, sem deixar guitarra, faíscas ou dano no monitor.
- **Erro que dura muito**: as batidas continuam no mesmo ritmo; o monitor não acumula dano.
- **Troca de personagem durante o erro ou a música**: a pose passa a ser a do novo personagem, e o monitor aparece inteiro.
- **Escritório cheio**: guitarra, faíscas e notas não invadem o lugar do vizinho nem encobrem etiquetas e nomes.
- **Agentes já registrados**: mantêm o personagem que têm.
- **Volta a uma versão anterior do programa**: quem usa o Metaleiro recebe outro sorteio nela, sem erro.

## Requirements *(mandatory)*

### Functional Requirements

**Personagem**

- **FR-001**: O sistema MUST ter o Metaleiro como décimo primeiro personagem, com cabelo comprido, camiseta preta com estampa e colete com tachas, no estilo de pixel art aprovado, sem imagens externas e sem nome ou logotipo de banda real.
- **FR-002**: MUST ter três visuais, como os demais, que mudam só as cores de pele, cabelo e roupa.
- **FR-003**: MUST participar do sorteio com as mesmas regras dos demais, em qualquer cenário.
- **FR-004**: MUST aparecer na escolha de personagem das configurações, com nome em todos os idiomas do programa.
- **FR-005**: MUST usar as poses padrão ao trabalhar, ler, editar, planejar, executar e aguardar o usuário, com os mesmos avisos e etiquetas dos demais.
- **FR-006**: MUST ter um passatempo próprio quando ocioso: tocar guitarra.
- **FR-007**: MUST aparecer no Modo Teste.

**Chegada e saída**

- **FR-008**: Como agente principal, MUST bater cabeça durante toda a caminhada, na chegada e na saída.
- **FR-009**: Como subagente, MUST bater cabeça enquanto sobe e enquanto desce.
- **FR-010**: Trajeto, duração e ordem de desenho MUST ser os do padrão existente.

**Erro**

- **FR-011**: Durante o erro, MUST erguer a guitarra e bater com ela no próprio monitor, repetindo o golpe até o estado mudar.
- **FR-012**: A cada batida, o monitor MUST tremer e soltar faíscas; ao fim do erro, MUST aparecer inteiro.
- **FR-013**: A etiqueta de erro MUST continuar igual à dos demais.

**Música**

- **FR-014**: Ao passar a dormir, MUST colocar o fone de ouvido uma vez e então ouvir música até o estado mudar.
- **FR-015**: Ouvindo música, MUST ficar sentado, de olhos fechados, com a cabeça no ritmo e notas musicais acima dele, sem "ZZZ" nem pose de dormir.
- **FR-016**: A etiqueta MUST continuar mostrando "Dormindo", o estado real do agente.
- **FR-017**: O sistema MUST NOT emitir som.

**Geral**

- **FR-018**: Os efeitos MUST ficar dentro do próprio lugar, sem encobrir etiquetas nem nomes, e MUST NOT piscar mais de 3 vezes por segundo no mesmo ponto.
- **FR-019**: Os outros dez personagens MUST continuar idênticos em aparência, poses e movimentos.

### Key Entities

- **Personagem**: passa de dez para onze; pode ter também uma pose própria de erro, que afeta o monitor do seu lugar, com o padrão como regra para quem não tem.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: O usuário escolhe o Metaleiro para um agente em menos de 30 segundos a partir da janela aberta.
- **SC-002**: Em 100% das chegadas e saídas, o Metaleiro bate cabeça do começo ao fim do movimento.
- **SC-003**: Em 100% dos erros com mais de 2 segundos, pelo menos uma batida no monitor é vista.
- **SC-004**: Em 100% das mudanças de estado, nenhum resto de guitarra, faísca, fone ou nota fica na cena depois de 1 segundo.
- **SC-005**: Em nenhum momento o Metaleiro aparece com "ZZZ".
- **SC-006**: Em 100% das situações comparadas, os outros dez personagens ficam idênticos aos da versão anterior.
- **SC-007**: A fluidez da cena é a mesma da versão anterior.

## Assumptions

- O pedido fala em "dormindo"; por isso a música vale só para esse estado. Ocioso, estado mais curto e anterior a ele, usa o passatempo de tocar guitarra.
- "Chegar e sair" vale para agentes principais e subagentes; o subagente mantém o movimento de subir e descer.
- O dano no monitor é só visual e dura apenas durante o erro.
- A guitarra só aparece no erro e no passatempo; ele não a carrega ao caminhar.
- A música é representada só pela imagem.
- A regra do projeto que descreve as poses de erro e de dormir precisará de emenda no planejamento, como ocorreu com o Papai Noel.
- Antes do desenvolvimento, uma imagem do personagem e das animações será apresentada para aprovação, como nas mudanças visuais anteriores.
