# Feature Specification: Animações de entrada e saída

**Feature Branch**: `010-entry-exit-animations`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Precisamos criar animações para os personagens, a ideia é animações distintas para alguns, mas deve ter um padrão. Agora iremos criar esse padrão. Deve ter duas animações, uma para agente e outra para subagente. A do agente pode ser mais lenta e a do subagente mais rápida. Do agente, ele deve caminhar pelo caminho mais curto por trás dos outros personagens e se sentar. Ao fechar, ele deve sair pelo caminho mais curto da mesma forma que entrou. Do subagente, ele deve aparecer por baixo da mesa e, para fechar, ele deve descer para baixo da mesa"

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **agente principal** é o que representa uma sessão; **subagente** é o iniciado por
um agente principal; **lugar** é a mesa com cadeira e monitor.

### User Story 1 - Agente principal entra e sai caminhando (Priority: P1)

Quando uma sessão começa, o personagem entra pela lateral do escritório mais próxima do seu lugar, caminha
por trás dos colegas da mesma fileira e se senta. Quando a sessão termina, ele se levanta e sai caminhando
pelo mesmo lado.

**Why this priority**: É a animação mais visível e deixa claro quem chegou e quem saiu, em vez de o personagem surgir ou sumir de repente.

**Independent Test**: Com o escritório aberto, iniciar e encerrar uma sessão e acompanhar o trajeto na entrada e na saída.

**Acceptance Scenarios**:

1. **Given** o escritório aberto, **When** uma sessão começa e seu lugar está mais perto da lateral esquerda, **Then** o personagem entra pela esquerda, caminha até o lugar e se senta.
2. **Given** um lugar mais perto da lateral direita, **When** uma sessão começa nele, **Then** o personagem entra pela direita.
3. **Given** colegas sentados entre a lateral e o lugar, **When** o personagem passa por eles, **Then** aparece atrás dos colegas, das mesas e dos monitores.
4. **Given** um personagem sentado, **When** a sessão termina, **Then** ele se levanta, caminha por trás dos colegas até a lateral mais próxima e sai da cena.
5. **Given** um personagem caminhando, **When** ele anda para a esquerda ou para a direita, **Then** aparece virado para o lado em que anda, com movimento de passos.

---

### User Story 2 - Subagente surge e some por baixo da mesa (Priority: P2)

Quando um subagente começa, o personagem sobe rapidamente de trás da mesa até ficar sentado. Quando termina,
desce para baixo da mesa e desaparece.

**Why this priority**: Diferencia subagentes de agentes principais e combina com a entrada e a saída frequentes deles.

**Independent Test**: Usar o Modo Teste e observar subagentes entrando e saindo.

**Acceptance Scenarios**:

1. **Given** um lugar vazio, **When** um subagente começa, **Then** o personagem sobe de baixo da mesa até ficar sentado, sem caminhar.
2. **Given** um subagente sentado, **When** ele termina, **Then** o personagem desce para baixo da mesa até desaparecer.
3. **Given** um subagente subindo ou descendo, **When** parte do corpo está abaixo do tampo, **Then** essa parte fica escondida pela mesa.
4. **Given** um agente principal e um subagente que entram juntos, **When** as animações ocorrem, **Then** a do subagente termina antes.

---

### User Story 3 - O mesmo padrão para todos os personagens (Priority: P3)

Os nove personagens, em todos os visuais, usam as mesmas duas animações, mantendo suas roupas, cabelos e
acessórios. Esse padrão serve de base para animações próprias de alguns personagens no futuro.

**Why this priority**: Garante consistência; as animações próprias só fazem sentido depois do padrão.

**Independent Test**: Ver cada personagem entrar e sair como agente principal e como subagente e comparar trajeto, ritmo e aparência.

**Acceptance Scenarios**:

1. **Given** qualquer um dos nove personagens, **When** ele entra ou sai, **Then** segue a animação do seu tipo, com a aparência que tem sentado.
2. **Given** o mesmo personagem como agente principal e como subagente, **When** cada um entra, **Then** o principal caminha e o subagente sobe de baixo da mesa.

### Edge Cases

- **Abrir o programa com agentes em execução**: eles já aparecem sentados; só quem começa depois é animado.
- **Lugar à mesma distância das duas laterais**: usa a esquerda.
- **Agente que termina antes de se sentar**: volta pelo mesmo lado, a partir de onde está.
- **Subagente que termina enquanto sobe**: desce a partir da altura em que está.
- **Lugar reocupado durante a saída**: quem chega só aparece no lugar depois que quem sai deixa a cadeira.
- **Agente principal encerrado com subagentes**: cada um faz a animação do seu tipo, ao mesmo tempo.
- **Vários principais entrando na mesma fileira**: caminham ao mesmo tempo e podem passar um pelo outro.
- **Escritório expande ou encolhe durante uma animação**: ela continua sem reiniciar, na posição equivalente do novo tamanho. Quem só muda de lugar por causa do encolhimento não caminha.
- **Iniciar ou parar o Modo Teste**: quem estava na cena sai sem animação. Ao parar, os agentes reais já aparecem sentados.
- **Falha temporária na leitura dos agentes**: ninguém sai nem entra animado por causa da falha.

## Requirements *(mandatory)*

### Functional Requirements

**Agente principal**

- **FR-001**: Ao começar, o agente principal MUST entrar pela lateral da cena mais próxima do seu lugar, caminhar até ele na sua própria fileira e se sentar.
- **FR-002**: Ao terminar, MUST se levantar e sair caminhando pela lateral mais próxima, com o mesmo trajeto e ritmo da entrada, no sentido inverso.
- **FR-003**: Durante a caminhada, MUST aparecer atrás dos personagens sentados, cadeiras, mesas e monitores da sua fileira, e na frente da parede e da decoração.
- **FR-004**: MUST estar virado para o lado em que anda e mover o corpo em passos.
- **FR-005**: O ritmo da caminhada MUST ser constante, de cerca de 1 segundo por lugar percorrido.

**Subagente**

- **FR-006**: Ao começar, o subagente MUST subir de baixo da mesa do seu lugar até ficar sentado.
- **FR-007**: Ao terminar, MUST descer para baixo da mesa até desaparecer.
- **FR-008**: A parte do corpo abaixo do tampo MUST ficar escondida.
- **FR-009**: A entrada e a saída MUST durar até 1 segundo cada e ser mais rápidas que as de um agente principal.

**Padrão comum**

- **FR-010**: Os nove personagens, em todos os visuais, MUST usar as mesmas duas animações, sem perder cabelo, roupa e acessórios.
- **FR-011**: As animações MUST seguir o estilo de pixel art aprovado, sem imagens externas.
- **FR-012**: O nome, a etiqueta de ação e o monitor ligado MUST aparecer quando o personagem se senta e sumir quando ele começa a sair.
- **FR-013**: Se o agente terminar durante a entrada, a saída MUST começar da posição atual, sem saltos.
- **FR-014**: Dois personagens MUST NOT ocupar a mesma cadeira ao mesmo tempo; quem chega espera a cadeira ficar livre.
- **FR-015**: Os agentes já em execução na primeira leitura, ao abrir o programa ou ao parar o Modo Teste, MUST aparecer sentados.
- **FR-016**: Mudança de tamanho do escritório, troca de personagem nas configurações e falha de leitura MUST NOT disparar entrada nem saída.
- **FR-017**: O comportamento MUST ser o mesmo na janela, na proteção de tela, na miniatura do Windows e no Modo Teste.
- **FR-018**: As animações MUST NOT alterar a detecção dos agentes, a quantidade de lugares nem as poses de trabalho existentes.

### Key Entities

- **Movimento**: entrada ou saída em andamento, com tipo (caminhada ou mesa), lugar, lado e progresso.
- **Agente em saída**: agente que já terminou e continua visível só até o fim da animação.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% das entradas e saídas ocorridas com o escritório aberto são animadas, exceto nos casos previstos no FR-015 e no FR-016.
- **SC-002**: A animação começa em até 3 segundos após o agente iniciar ou terminar, ou assim que a cadeira ficar livre.
- **SC-003**: Com 9 lugares, um agente principal se senta em até 3 segundos após começar a entrar; com 100 lugares, em até 7.
- **SC-004**: Subagentes completam a entrada ou a saída em até 1 segundo, em qualquer tamanho de escritório.
- **SC-005**: Em 100% dos lugares, o lado usado é o mais próximo, tanto na entrada quanto na saída.
- **SC-006**: Em nenhum quadro um personagem que caminha aparece na frente de um colega sentado da sua fileira.
- **SC-007**: Em 30 minutos de Modo Teste, nenhum personagem fica parado no meio do caminho nem permanece na cena depois de sair.
- **SC-008**: Com 100 agentes e várias animações simultâneas, a cena mantém a fluidez atual.

## Assumptions

- Esta etapa cria só o padrão. Animações próprias de alguns personagens serão especificadas depois.
- "Caminho mais curto" é o trajeto horizontal, na própria fileira, até a lateral mais próxima. O personagem não atravessa outras fileiras nem usa uma porta.
- As mesas e os monitores cobrem as pernas de quem caminha.
- "Mesma forma que entrou" significa o mesmo lado e trajeto, no sentido inverso. Se o escritório mudar de tamanho nesse meio-tempo, vale a lateral mais próxima no momento da saída.
- Um agente ocioso ou dormindo continua sentado; só o encerramento provoca a saída.
- No Modo Teste, a entrada animada conta como aparecer na cena, e a saída animada pode manter alguém visível por alguns segundos após "Remover agente".
- Antes do desenvolvimento, uma imagem com os quadros das duas animações será apresentada para aprovação, como nas mudanças visuais anteriores.
