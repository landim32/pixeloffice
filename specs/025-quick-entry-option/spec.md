# Feature Specification: Entrada e saída rápida opcional

**Feature Branch**: `025-quick-entry-option`
**Created**: 2026-12-25
**Status**: Draft
**Input**: User description: "Torne a entrada e saida rápida uma opção configurável que pode ser desativada. Se for desativada até os subagentes devem usar a saida mais demorada"

## Termos

- **Entrada e saída rápida**: o personagem sobe e desce por baixo da mesa. É a dos subagentes hoje.
- **Entrada e saída demorada**: o personagem caminha entre a lateral da cena e o seu lugar. É a dos agentes
  principais hoje.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Desativar a entrada e saída rápida (Priority: P1)

Nas configurações, o usuário desmarca a entrada e saída rápida. A partir daí, os subagentes também entram e saem
caminhando, como os agentes principais.

**Why this priority**: é o pedido.

**Independent Test**: desmarcar a opção, iniciar um subagente, vê-lo entrar caminhando e, ao terminar, sair
caminhando.

**Acceptance Scenarios**:

1. **Given** a opção desativada, **When** um subagente começa, **Then** ele entra pela lateral mais próxima do seu
   lugar, caminha até ele e se senta.
2. **Given** a opção desativada, **When** um subagente termina, **Then** ele se levanta e sai caminhando pela
   lateral mais próxima.
3. **Given** a opção desativada, **When** um agente principal começa ou termina, **Then** nada muda para ele.

---

### User Story 2 - Manter ou reativar a rápida (Priority: P2)

Quem gosta do comportamento atual não precisa fazer nada, e quem desativou pode voltar atrás.

**Why this priority**: preserva o que já foi aprovado.

**Independent Test**: abrir o programa sem mexer na opção e ver um subagente surgir por baixo da mesa; desativar,
reativar e ver o mesmo.

**Acceptance Scenarios**:

1. **Given** um usuário que nunca mexeu na opção, **When** um subagente começa ou termina, **Then** ele sobe ou
   desce por baixo da mesa, como hoje.
2. **Given** o escritório aberto, **When** o usuário muda a opção, **Then** as próximas entradas e saídas seguem a
   escolha, sem reabrir o programa.
3. **Given** uma escolha feita, **When** o programa é reaberto, em qualquer modo, **Then** ela continua valendo.

### Edge Cases

- Opção mudada com subagentes sentados: ninguém se move, e a saída deles segue a nova escolha.
- Opção mudada durante uma entrada ou saída: ela termina do jeito que começou, sem saltos.
- Subagente que termina enquanto caminha para o lugar: volta do ponto em que está, como o agente principal.
- Vários subagentes ao mesmo tempo: todos caminham; quem chega espera a cadeira ficar livre, como hoje.
- Jogador Veterano: entra e sai sempre por baixo da mesa, porque não caminha nem como agente principal.
- Chapéu de alumínio: com a opção desativada, chega caminhando assustado; a saída é sempre a abdução.
- Agentes já em execução ao abrir o programa: aparecem sentados, como hoje.
- Falha ao gravar a escolha: o usuário é avisado, e a opção volta ao valor anterior.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: As configurações DEVEM ter uma opção para ativar ou desativar a entrada e saída rápida.
- **FR-002**: A opção DEVE vir ativada, inclusive para quem já usa o programa.
- **FR-003**: Com a opção ativada, o comportamento DEVE ser o da v0.3.4.
- **FR-004**: Com a opção desativada, os subagentes DEVEM entrar e sair como os agentes principais: mesmo trajeto,
  ritmo e animação de caminhada do personagem.
- **FR-005**: O Jogador Veterano DEVE continuar entrando e saindo por baixo da mesa, e o Chapéu de alumínio, saindo
  abduzido, com a opção ativada ou não.
- **FR-006**: A escolha DEVE ser guardada e valer na janela, na proteção de tela e no Modo Teste, sem reabrir o
  programa.
- **FR-007**: Mudar a opção NÃO DEVE mover quem está sentado nem alterar uma entrada ou saída em andamento.
- **FR-008**: O texto DEVE existir em português e inglês, e a opção DEVE funcionar pelo teclado.

### Key Entities

- **Preferência de entrada e saída rápida**: ativada ou desativada, junto das outras escolhas do usuário.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: O usuário muda a opção com 1 clique depois de abrir as configurações.
- **SC-002**: A mudança chega ao escritório aberto em até 5 segundos.
- **SC-003**: Com a opção desativada, 100% das entradas e saídas animadas de subagentes são caminhadas, exceto as do
  Jogador Veterano e a saída do Chapéu de alumínio.
- **SC-004**: Com a opção desativada, um subagente leva o mesmo tempo que um agente principal no mesmo lugar.

## Assumptions

- "Rápida" e "demorada" são os dois modos que já existem; nenhuma animação nova é criada.
- "Até os subagentes devem usar a saída mais demorada" vale também para a entrada, já que a opção é uma só.
- As exceções do Jogador Veterano e do Chapéu de alumínio foram pedidas antes e estão na constitution.
- Com a caminhada, um subagente muito curto pode terminar antes de chegar à cadeira.

## Out of Scope

- Ajustar a velocidade da caminhada.
- Fazer os agentes principais usarem a entrada e saída rápida.
- Entrada ou saída sem animação.
