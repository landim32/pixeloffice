# Feature Specification: Personagem Papai Noel

**Feature Branch**: `012-santa-character`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Crie um personagem baseado no Papai Noel: quando ele some ou aparece como subagente, ele aparece com uma animação de magia, um brilho natalino; se ele ficar parado, ao invés do ZZZ, ele fica rindo falando HO HO HO; ao entrar e sair ele deve levar o saco de presentes"

## Clarifications

### Session 2026-12-24

- Q: Quando o Papai Noel entra no sorteio de personagens? → A: Sempre, como os outros, em qualquer cenário e época do ano.

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **agente principal** é o que representa uma sessão; **subagente** é o iniciado por
um agente principal.

### User Story 1 - Ter o Papai Noel no escritório (Priority: P1)

O Papai Noel passa a ser o décimo personagem: gorro, barba branca e roupa com barra branca. Ele pode ser
sorteado para um agente novo ou escolhido nas configurações, e faz todas as ações dos demais.

**Why this priority**: Sem o personagem, as animações próprias não têm onde aparecer.

**Independent Test**: Escolher o Papai Noel para um agente nas configurações e ver cada ação na cena.

**Acceptance Scenarios**:

1. **Given** a escolha de personagem nas configurações, **When** o usuário a abre, **Then** vê o Papai Noel entre as opções, com nome no idioma do programa.
2. **Given** um agente com o Papai Noel, **When** ele lê, edita, planeja, executa, espera ou tem erro, **Then** a pose e o aviso são os mesmos dos outros personagens.
3. **Given** um agente novo, **When** o personagem é sorteado, **Then** o Papai Noel tem a mesma chance dos demais.

---

### User Story 2 - Entrar e sair com o saco de presentes (Priority: P1)

Como agente principal, o Papai Noel entra caminhando com o saco de presentes nas costas e sai levando-o
de volta.

**Why this priority**: É um dos três comportamentos pedidos e dá identidade ao personagem na entrada.

**Independent Test**: Iniciar e encerrar uma sessão cujo agente usa o Papai Noel.

**Acceptance Scenarios**:

1. **Given** um agente principal com o Papai Noel, **When** ele entra, **Then** caminha com o saco nas costas, do lado oposto ao que está virado.
2. **Given** o Papai Noel sentado, **When** a sessão termina, **Then** ele se levanta e sai com o saco nas costas.
3. **Given** colegas na fileira, **When** ele passa, **Then** ele e o saco aparecem atrás dos colegas e dos móveis.

---

### User Story 3 - Aparecer e sumir com magia (Priority: P1)

Como subagente, o Papai Noel não sobe de baixo da mesa: surge na cadeira em meio a um brilho natalino e
desaparece da mesma forma.

**Why this priority**: É o principal efeito pedido.

**Independent Test**: Fazer um subagente com o Papai Noel começar e terminar.

**Acceptance Scenarios**:

1. **Given** um lugar vazio, **When** um subagente com o Papai Noel começa, **Then** surgem brilhos na cadeira e ele se forma aos poucos em meio a eles, já sentado.
2. **Given** um subagente com o Papai Noel, **When** ele termina, **Then** se desfaz em brilhos até sumir, sem descer.

---

### User Story 4 - Rir quando está parado (Priority: P2)

Parado, o Papai Noel ri e fala "HO HO HO", em vez de dormir com "ZZZ".

**Why this priority**: Completa a personalidade, mas depende de o agente ficar parado.

**Independent Test**: Deixar um agente com o Papai Noel ocioso e depois sem atividade por tempo suficiente para dormir.

**Acceptance Scenarios**:

1. **Given** o Papai Noel ocioso ou dormindo, **When** o usuário olha a cena, **Then** ele está acordado, balançando com a risada, com "HO HO HO" acima dele e sem "ZZZ".
2. **Given** o Papai Noel rindo, **When** o agente volta a trabalhar, **Then** a risada para e a pose de trabalho aparece.

### Edge Cases

- **Agente que termina antes de completar a entrada**: a saída começa do ponto em que está, com o saco ou com os brilhos.
- **Troca de personagem durante uma entrada ou saída**: o movimento continua, com a aparência e o efeito do novo personagem.
- **Agente principal e subagente com o Papai Noel**: cada um usa a animação do seu tipo; o subagente não leva o saco.
- **Vários agentes com o Papai Noel**: recebem visuais diferentes, como os demais.
- **"HO HO HO" ao lado da etiqueta de ação ou de um vizinho**: não encobre etiquetas nem nomes.
- **Agentes já registrados**: mantêm o personagem que têm.
- **Volta a uma versão anterior do programa**: quem usa o Papai Noel recebe outro sorteio nela, sem erro.

## Requirements *(mandatory)*

### Functional Requirements

**Personagem**

- **FR-001**: O sistema MUST ter o Papai Noel como décimo personagem, com gorro, barba branca e roupa com barra branca, reconhecível no estilo de pixel art aprovado, sem imagens externas.
- **FR-002**: MUST ter três visuais, como os demais, que mudam só as cores; o primeiro MUST ter a roupa vermelha.
- **FR-003**: MUST participar do sorteio com as mesmas regras dos demais, em qualquer cenário e data.
- **FR-004**: MUST aparecer na escolha de personagem das configurações, com nome em todos os idiomas do programa.
- **FR-005**: MUST ter as poses de todas as ações, com os mesmos avisos e etiquetas dos demais.
- **FR-006**: MUST aparecer no Modo Teste.

**Entrada e saída como agente principal**

- **FR-007**: MUST levar um saco de presentes nas costas durante toda a caminhada, na entrada e na saída.
- **FR-008**: Trajeto, lado, ritmo e ordem de desenho MUST ser os do padrão existente.
- **FR-009**: O saco MUST NOT aparecer com ele sentado, trabalhando.

**Entrada e saída como subagente**

- **FR-010**: MUST surgir e desaparecer no próprio lugar, em meio a brilhos natalinos em dourado, branco, vermelho e verde, sem subir nem descer pela mesa.
- **FR-011**: MUST se formar aos poucos na entrada e se desfazer na saída, em até 1 segundo, com a mesma duração dos outros subagentes.
- **FR-012**: Os brilhos MUST ficar no espaço do próprio lugar, terminar junto com o movimento e não piscar mais de 3 vezes por segundo no mesmo ponto.

**Parado**

- **FR-013**: Ocioso ou dormindo, MUST rir com movimento do corpo, de olhos abertos, com "HO HO HO" acima dele.
- **FR-014**: MUST NOT mostrar "ZZZ" nem a pose de dormir.
- **FR-015**: A etiqueta de ação MUST continuar mostrando o estado real do agente, "Ocioso" ou "Dormindo".
- **FR-016**: "HO HO HO" MUST ser igual em todos os idiomas e MUST NOT encobrir etiquetas e nomes.

**Demais personagens**

- **FR-017**: A aparência, as poses e as animações dos outros nove personagens MUST permanecer iguais.

### Key Entities

- **Personagem**: passa de nove para dez; pode ter efeito próprio de entrada, saída e repouso, com o padrão como regra para quem não tem.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: O usuário escolhe o Papai Noel para um agente em menos de 30 segundos a partir da janela aberta.
- **SC-002**: Em 100% das entradas e saídas como agente principal, o saco aparece durante toda a caminhada.
- **SC-003**: Em 100% das entradas e saídas como subagente, o efeito termina em até 1 segundo, sem deixar brilhos na cena.
- **SC-004**: Em nenhum momento o Papai Noel aparece com "ZZZ".
- **SC-005**: Em 100% das situações comparadas, os outros nove personagens ficam idênticos aos da versão anterior.
- **SC-006**: A fluidez da cena é a mesma da versão anterior.

## Assumptions

- "Parado" abrange os dois estados sem atividade: ocioso e dormindo. A etiqueta mantém o estado real, para não esconder que o agente está há muito tempo sem atividade.
- O saco é levado só por quem caminha; quem aparece por magia já surge sem ele.
- Durante o trabalho, o saco não fica ao lado da mesa.
- As animações próprias valem só para o Papai Noel; os demais seguem o padrão criado na 010.
- Antes do desenvolvimento, uma imagem do personagem e das animações será apresentada para aprovação, como nas mudanças visuais anteriores.
