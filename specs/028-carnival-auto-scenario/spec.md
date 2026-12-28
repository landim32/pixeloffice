# Feature Specification: Cenário de Carnaval e troca automática de cenário

**Feature Branch**: `028-carnival-auto-scenario`
**Created**: 2026-12-28
**Status**: Draft
**Input**: User description: "Crie um novo cenário de Carnaval, com decoração de Carnaval (serpentina, máscaras, estandarte) e chuva de confete no lugar de quem sai da sala. Crie também, nas configurações, a opção de troca automática de cenário: conforme a data do computador, o cenário da data comemorativa vale a semana inteira, de domingo a sábado, em que cai aquele dia comemorativo; fora dessas semanas vale o cenário comum."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver o escritório decorado para o Carnaval (Priority: P1)

O usuário escolhe o cenário "Carnaval" nas configurações e vê o mesmo escritório decorado com serpentinas,
máscaras e um estandarte.

**Why this priority**: É a base do pedido e o cenário que a troca automática vai usar primeiro.

**Independent Test**: Escolher "Carnaval" e conferir os enfeites com 9, 16 e 25 lugares.

**Acceptance Scenarios**:

1. **Given** as configurações abertas, **When** o usuário escolhe "Carnaval", **Then** a cena aberta muda em até 2 segundos, sem tirar ninguém do lugar, e a escolha é mantida ao reabrir.
2. **Given** o cenário de Carnaval, **When** o escritório é exibido em qualquer tamanho, **Then** as serpentinas cobrem toda a largura do alto e há pelo menos um estandarte e uma máscara à vista.
3. **Given** o cenário de Carnaval, **When** as horas passam, **Then** as janelas continuam mostrando a hora do dia.

---

### User Story 2 - Trocar o cenário sozinho nas datas comemorativas (Priority: P1)

O usuário escolhe "Automático" na lista de cenários. A partir daí, o escritório se decora sozinho na semana
de cada data comemorativa, de domingo a sábado, e volta ao cenário comum no resto do ano.

**Why this priority**: É a segunda metade do pedido; dispensa lembrar de trocar o cenário a cada data.

**Independent Test**: Com "Automático" escolhido, simular datas dentro, no limite e fora de cada semana.

**Acceptance Scenarios**:

1. **Given** "Automático" escolhido, **When** a data vai de 7 a 13/fev/2027 (o Carnaval é na terça, 9), **Then** o cenário é o de Carnaval; em 6 e em 14/fev, é o comum.
2. **Given** "Automático" escolhido, **When** a data vai de 20 a 26/dez/2026 (o Natal é na sexta, 25), **Then** o cenário é o de Natal.
3. **Given** "Automático" escolhido, **When** a data vai de 27/dez/2026 a 2/jan/2027 (1º de janeiro é na sexta), **Then** o cenário é o de Ano Novo; em 3/jan, é o comum.
4. **Given** a cena aberta com "Automático", **When** passa da meia-noite e o novo dia pede outro cenário, **Then** a cena muda em até 1 minuto, sem tirar ninguém do lugar.
5. **Given** um cenário específico escolhido, **When** chega uma data comemorativa, **Then** nada muda.
6. **Given** "Automático" escolhido, **When** o usuário reabre as configurações, **Then** a lista mostra "Automático", e não o cenário em uso no dia.

---

### User Story 3 - Confete quando um personagem sai (Priority: P2)

No cenário de Carnaval, sempre que um personagem vai embora, uma chuva de confete colorido cai no lugar dele.

**Why this priority**: Dá vida ao cenário, mas ele já tem valor sem o confete.

**Independent Test**: No Modo Teste, usar "Remover agente" e observar o confete.

**Acceptance Scenarios**:

1. **Given** um agente sentado, **When** ele começa a sair, por qualquer tipo de saída, **Then** cai confete colorido no lugar dele, na mesma fileira.
2. **Given** vários agentes que saem juntos, **When** eles saem, **Then** cada lugar tem o seu confete.
3. **Given** outro cenário, **When** alguém sai, **Then** não há confete.

### Edge Cases

- **Data comemorativa no domingo ou no sábado**: a semana é a que contém o dia; no domingo ela começa nele, no sábado termina nele.
- **Semana que atravessa o ano**: a do Ano Novo pode começar em dezembro e terminar em janeiro.
- **1º de janeiro no domingo**: 31 de dezembro ainda pertence à semana do Natal; a do Ano Novo começa no dia 1º.
- **Data do computador alterada, ou volta da suspensão**: a cena passa ao cenário da nova data em até 1 minuto.
- **Troca de cenário durante uma saída**: o personagem termina de sair normalmente; o efeito do cenário anterior pode ser interrompido.
- **Agente que volta enquanto saía**: o confete já solto termina; uma nova saída solta outro.
- **Dados indisponíveis, ou início e fim do Modo Teste**: todos somem sem animação e sem confete.
- **Lugar no canto**: o confete não sai da cena.
- **Preferência gravada desconhecida**: vale o cenário comum, como hoje.

## Requirements *(mandatory)*

### Functional Requirements

**Cenário de Carnaval**

- **FR-001**: O sistema MUST oferecer o cenário "Carnaval" ("Carnival" em inglês) junto dos atuais, com a mesma forma de escolha e gravação.
- **FR-002**: O cenário MUST ter serpentinas em toda a largura do alto, máscaras e pelo menos um estandarte.
- **FR-003**: Toda saída animada de personagem MUST soltar confete de várias cores no lugar dele, começando junto com a saída e sumindo em até 4 segundos, mesmo que o personagem já tenha sumido.
- **FR-004**: O confete MUST aparecer só no cenário de Carnaval.
- **FR-005**: Enfeites MUST ficar atrás de personagens, móveis e textos. Confete MUST ficar atrás de textos e de quem está sentado.
- **FR-006**: O confete MUST NOT clarear a tela inteira, e nada no cenário MUST piscar mais de 3 vezes por segundo.
- **FR-007**: O cenário MUST funcionar de 9 a 100 lugares, na janela, na proteção de tela e no Modo Teste.

**Troca automática**

- **FR-008**: A lista de cenários das configurações MUST ter a opção "Automático" ("Automatic" em inglês), gravada e mantida como as demais.
- **FR-009**: Com "Automático", o sistema MUST usar o cenário da data comemorativa durante a semana inteira, de domingo a sábado, que contém o dia, pela data local do computador.
- **FR-010**: As datas MUST ser: Carnaval, na terça-feira 47 dias antes da Páscoa, calculada para qualquer ano; Natal, em 25 de dezembro; e Ano Novo, em 1º de janeiro.
- **FR-011**: Fora dessas semanas, "Automático" MUST usar o cenário comum.
- **FR-012**: Com a cena aberta, a troca MUST acontecer em até 1 minuto depois da mudança da data, sem reiniciar o programa e sem tirar ninguém do lugar.
- **FR-013**: Um cenário específico escolhido MUST valer o ano todo, sem influência da data.
- **FR-014**: Quem já usa o programa MUST manter o cenário escolhido; "Automático" só vale quando o usuário o escolhe.

**Geral**

- **FR-015**: Os cenários comum, de Natal e de Ano Novo MUST continuar com a mesma aparência.
- **FR-016**: Os textos novos MUST existir em todos os idiomas do programa.

### Key Entities

- **Cenário de Carnaval**: decoração, com partes fixas, animadas e confete.
- **Data comemorativa**: dia do ano, fixo ou móvel, e o cenário que ela ativa.
- **Escolha de cenário**: um cenário específico ou "Automático".

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 100% dos dias de 2026 a 2050, "Automático" indica o cenário certo, com exatamente 7 dias seguidos, de domingo a sábado, para cada data comemorativa.
- **SC-002**: 100% das saídas animadas no cenário de Carnaval soltam confete, qualquer que seja o personagem.
- **SC-003**: Em 100% dos tamanhos de 9 a 100 lugares, nenhum enfeite encobre personagem, móvel ou texto, e nenhum confete encobre texto ou alguém sentado.
- **SC-004**: Os cenários anteriores ficam idênticos, pixel a pixel, na mesma hora do dia.
- **SC-005**: O usuário ativa a troca automática em menos de 30 segundos e não precisa mexer nela de novo.

## Assumptions

- "Automático" é um item da lista de cenários, e não uma caixa separada: assim não há duas opções que se contradigam.
- O dia do Carnaval é a terça-feira. Pela regra de domingo a sábado, o sábado de Carnaval, anterior a ela, fica fora.
- O dia do Ano Novo é 1º de janeiro, e não 31 de dezembro.
- As semanas de Natal e Ano Novo nunca coincidem, pois os dois dias caem sempre no mesmo dia da semana, com 7 dias de distância.
- Novas datas comemorativas, como Páscoa e Festa Junina, ficam para outras entregas, junto dos seus cenários.
- O usuário não edita as datas nem escolhe quais participam da troca.
- O confete e a decoração não têm som.
