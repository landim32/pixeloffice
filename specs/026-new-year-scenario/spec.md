# Feature Specification: Cenário de Ano Novo

**Feature Branch**: `026-new-year-scenario`
**Created**: 2026-12-28
**Status**: Draft
**Input**: User description: "Crie um novo cenário para o ano novo, inclua uma decoração de ano novo, e sempre que um personagem sair da sala jogam fogos de artifício"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver o escritório decorado para o Ano Novo (Priority: P1)

O usuário escolhe o cenário "Ano Novo" nas configurações e vê o mesmo escritório decorado: bandeirinhas e
luzes no alto, balões atrás de algumas mesas, o ano que chega em balões dourados, relógio perto da
meia-noite e espumante.

**Why this priority**: É a base do pedido; sem o cenário não há onde soltar os fogos.

**Independent Test**: Escolher "Ano Novo" e conferir os enfeites com 9, 16 e 25 lugares.

**Acceptance Scenarios**:

1. **Given** as configurações abertas, **When** o usuário escolhe "Ano Novo", **Then** a cena aberta muda em até 2 segundos, sem tirar ninguém do lugar, e a escolha é mantida ao reabrir.
2. **Given** o cenário de Ano Novo, **When** o escritório é exibido em qualquer tamanho, **Then** as bandeirinhas cobrem toda a largura e há balões atrás de algumas mesas.
3. **Given** uma data de julho a dezembro, **When** a cena é exibida, **Then** os balões mostram o ano seguinte; de janeiro a junho, mostram o ano atual.

---

### User Story 2 - Fogos quando um personagem sai (Priority: P1)

No cenário de Ano Novo, sempre que um personagem vai embora, foguetes sobem do lugar dele e estouram
ali mesmo, na fileira dele.

**Why this priority**: É a segunda metade do pedido.

**Independent Test**: No Modo Teste, usar "Remover agente" e observar os fogos.

**Acceptance Scenarios**:

1. **Given** um agente sentado, **When** ele começa a sair, **Then** três foguetes sobem do lugar dele e estouram em cores logo acima, na mesma fileira.
2. **Given** um personagem que sai caminhando, por baixo da mesa ou abduzido, **When** ele sai, **Then** há fogos do mesmo jeito.
3. **Given** vários agentes que saem juntos, **When** eles saem, **Then** cada um tem os seus fogos.
4. **Given** o escritório comum ou o de Natal, **When** alguém sai, **Then** não há fogos.

### Edge Cases

- **Agente que volta enquanto saía**: os fogos já soltos terminam; uma nova saída solta outros.
- **Dados indisponíveis, ou início e fim do Modo Teste**: todos somem sem animação e sem fogos.
- **Escritório que muda de tamanho durante os fogos**: eles continuam, dentro da cena.
- **Lugar no canto**: os estouros não são cortados pela lateral.
- **Virada do ano com o programa aberto**: o ano mostrado continua certo.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST oferecer o cenário "Ano Novo" ("New Year" em inglês) junto dos atuais, com a mesma forma de escolha e gravação.
- **FR-002**: O cenário MUST ter bandeirinhas com luzes em toda a largura do alto, balões atrás de algumas mesas, o ano em balões, relógio perto da meia-noite, espumante com taças e chapéu de festa no gato.
- **FR-003**: O ano MUST ser o seguinte de julho a dezembro, e o atual de janeiro a junho.
- **FR-004**: Toda saída de personagem MUST soltar três foguetes, que partem do lugar dele, estouram logo acima, na mesma fileira, e somem em até 4 segundos.
- **FR-005**: Os fogos MUST começar junto com a saída e terminar mesmo que o personagem já tenha sumido.
- **FR-006**: Os fogos MUST aparecer só no cenário de Ano Novo.
- **FR-007**: Enfeites MUST ficar atrás de personagens, móveis e textos. Fogos MUST ficar atrás de textos e de quem está sentado, e só podem passar na frente dos móveis do lugar vago, da mesa da fileira de trás e de quem caminha por trás da fileira.
- **FR-008**: Os fogos MUST NOT clarear a tela inteira, e nenhuma luz MUST piscar mais de 3 vezes por segundo.
- **FR-009**: Os cenários comum e de Natal MUST continuar idênticos.
- **FR-010**: O cenário MUST funcionar de 9 a 100 lugares, na janela, na proteção de tela e no Modo Teste.

### Key Entities

- **Cenário de Ano Novo**: decoração, com partes fixas, animadas e fogos.
- **Saída**: lugar de quem foi embora e há quanto tempo a saída começou.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% das saídas animadas soltam fogos, qualquer que seja o personagem.
- **SC-002**: Em 100% dos tamanhos de 9 a 100 lugares, nenhum enfeite encobre personagem, móvel ou texto, e nenhum fogo encobre texto ou alguém sentado.
- **SC-003**: Os cenários anteriores ficam idênticos, pixel a pixel.
- **SC-004**: O usuário escolhe o cenário em menos de 30 segundos.

## Assumptions

- "Sair da sala" é o agente ir embora do escritório; os fogos começam quando ele começa a sair.
- O cenário não é ativado pela data: o usuário escolhe, como no Natal.
- Os fogos não têm som.
- O enfeite usa o número do ano, e não uma frase, para servir a todos os idiomas.
