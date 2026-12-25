# Feature Specification: Escolha das ferramentas monitoradas

**Feature Branch**: `022-agent-sources`
**Created**: 2026-12-25
**Status**: Draft
**Input**: User description: "Crie uma opção para ativar ou desativar o monitoramento Claude. Da mesma forma que está fazendo com o Claude, crie opções com o Qwen e o copilot tb"

## Clarifications

### Session 2026-12-25

- Q: Qual Copilot monitorar? → A: Só o Copilot CLI (comando `copilot`); o chat do VS Code fica de fora.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ligar e desligar o monitoramento do Claude (Priority: P1)

Nas configurações, o usuário marca ou desmarca o Claude Code. Desmarcado, os agentes dele deixam o escritório e
não aparecem mais até a opção ser marcada de novo.

**Why this priority**: é o primeiro pedido e a base das outras opções.

**Independent Test**: com uma sessão do Claude aberta, desmarcar, ver o agente ir embora, marcar e vê-lo voltar.

**Acceptance Scenarios**:

1. **Given** agentes do Claude no escritório, **When** o usuário desmarca o Claude, **Then** eles vão embora com a
   animação de saída, sem reabrir o programa.
2. **Given** o Claude desmarcado, **When** o usuário o marca, **Then** os agentes em execução aparecem.
3. **Given** uma escolha feita, **When** o programa é reaberto, em qualquer modo, **Then** ela continua valendo.

---

### User Story 2 - Ver os agentes do Qwen Code (Priority: P2)

As sessões e os subagentes do Qwen Code aparecem como os do Claude, com opção própria para ligar e desligar.

**Why this priority**: amplia o escritório para a segunda ferramenta.

**Independent Test**: abrir uma sessão do Qwen, enviar uma mensagem e acompanhar o personagem até fechá-la.

**Acceptance Scenarios**:

1. **Given** uma sessão do Qwen em uso, **When** ela edita, lê, executa ou falha, **Then** o personagem mostra a ação.
2. **Given** uma pergunta do Qwen ao usuário, **When** ela aguarda resposta, **Then** o personagem espera resposta.
3. **Given** um subagente do Qwen em execução, **When** ele termina, **Then** o personagem dele vai embora.

---

### User Story 3 - Ver os agentes do Copilot CLI (Priority: P2)

As sessões e os subagentes do Copilot CLI aparecem como os do Claude, com opção própria para ligar e desligar.

**Why this priority**: amplia o escritório para a terceira ferramenta.

**Independent Test**: abrir uma sessão do `copilot`, enviar uma mensagem e acompanhar o personagem até fechá-la.

**Acceptance Scenarios**:

1. **Given** uma sessão do Copilot em uso, **When** ela edita, lê, executa ou falha, **Then** o personagem mostra a ação.
2. **Given** um pedido de permissão do Copilot, **When** ele aguarda o usuário, **Then** o personagem espera permissão.
3. **Given** uma sessão encerrada à força, **When** sobram arquivos dela, **Then** ela não aparece no escritório.

### Edge Cases

- Todas desmarcadas: o escritório fica vazio e avisa que nenhum monitoramento está ativado.
- Ferramenta marcada, mas não instalada: é ignorada, sem erro, e não atrapalha as outras.
- Falha na leitura do Claude, sem agentes de outra ferramenta: aparece o aviso de falta de dados, como hoje.
- Sessão aberta e nunca usada: não aparece, como já acontece com o Claude.
- Mesmo projeto em duas ferramentas: dois personagens no escritório, com a mesma aparência e um só registro.
- Sessão interrompida sem registro do fim: passa a dormir após 10 minutos sem novidade.
- Modo Teste: não depende das opções.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: As configurações DEVEM ter uma opção independente para Claude Code, Qwen Code e Copilot CLI.
- **FR-002**: Todas DEVEM vir ativadas, inclusive para quem já usa o programa.
- **FR-003**: A escolha DEVE ser guardada e valer na janela e na proteção de tela, sem reabrir o programa.
- **FR-004**: Os dados de uma ferramenta desativada NÃO DEVEM ser lidos.
- **FR-005**: Sessões e subagentes do Qwen e do Copilot DEVEM usar as mesmas categorias de ação, descanso e sono.
- **FR-006**: Só DEVEM aparecer sessões cujo programa está em execução.
- **FR-007**: Permissão pendente DEVE aparecer no Copilot; pergunta pendente, no Qwen e no Copilot.
- **FR-008**: A falha ou a ausência de uma ferramenta NÃO DEVE esconder os agentes das outras.
- **FR-009**: As regras de privacidade DEVEM valer para as três; nada é escrito nas pastas delas.
- **FR-010**: Os textos DEVEM existir em português e inglês, e as opções DEVEM funcionar pelo teclado.

### Key Entities

- **Ferramenta monitorada**: Claude Code, Qwen Code ou Copilot CLI, ativada ou não.

## Success Criteria *(mandatory)*

- **SC-001**: O usuário liga ou desliga uma ferramenta em até 2 cliques depois de abrir as configurações.
- **SC-002**: A mudança chega ao escritório aberto em até 5 segundos.
- **SC-003**: Uma ação do Qwen ou do Copilot aparece no personagem em até 3 segundos.
- **SC-004**: Com só o Claude ativado, o escritório se comporta como na v0.3.1.

## Assumptions

- O escritório não indica de qual ferramenta é cada agente; isso não foi pedido.
- O Qwen não registra pedidos de permissão. Nesse momento, o personagem mostra a ação que aguarda liberação.
- Os formatos do Qwen e do Copilot podem mudar em versões futuras, como o do Claude.

## Out of Scope

- Chat do Copilot no VS Code e agentes do Copilot na nuvem.
