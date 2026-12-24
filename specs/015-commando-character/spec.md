# Feature Specification: Personagem Combatente

**Feature Branch**: `015-commando-character`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Crie um personagem baseado no Rambo: quando ele some ou aparece como subagente, ele aparece vindo da lama; se ele ficar parado, ele dorme como os outros, mas às vezes ele acorda assustado com a faca na mão; ao entrar e sair, com a metralhadora na mão; quando der erro, ele metralha o monitor"

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **agente principal** é o que representa uma sessão; **subagente** é o iniciado por
um agente principal. O personagem é uma homenagem bem-humorada ao herói de filme de ação dos anos 80.

### User Story 1 - Ter o Combatente no escritório (Priority: P1)

O Combatente passa a ser o décimo segundo personagem: cabelo escuro na altura dos ombros, faixa na testa
com as pontas soltas, regata e cinto de munição cruzado no peito. Ele pode ser sorteado para um agente
novo ou escolhido nas configurações.

**Why this priority**: Sem o personagem, as animações próprias não têm onde aparecer.

**Independent Test**: Escolher o Combatente para um agente nas configurações e ver cada ação na cena.

**Acceptance Scenarios**:

1. **Given** a escolha de personagem nas configurações, **When** o usuário a abre, **Then** vê o Combatente entre as opções, com nome no idioma do programa.
2. **Given** um agente com o Combatente, **When** ele trabalha, lê, edita, planeja, executa ou espera, **Then** a pose e o aviso são os mesmos dos outros personagens.
3. **Given** um agente novo, **When** o personagem é sorteado, **Then** o Combatente participa com as mesmas regras dos demais.

---

### User Story 2 - Entrar e sair com a metralhadora (Priority: P1)

O agente principal caminha até a mesa, e de volta, com a metralhadora nas mãos.

**Why this priority**: É um dos comportamentos pedidos e aparece em toda sessão que usa o personagem.

**Independent Test**: Iniciar e encerrar uma sessão que usa o Combatente.

**Acceptance Scenarios**:

1. **Given** um agente principal com o Combatente, **When** ele entra ou sai, **Then** segura a metralhadora com as duas mãos durante toda a caminhada, apontada para o lado em que está virado.
2. **Given** o Combatente caminhando, **When** ele passa por outros agentes, **Then** não atira.
3. **Given** o Combatente já sentado, **When** a entrada termina, **Then** a metralhadora some e ele assume a pose da ação atual.

---

### User Story 3 - Surgir da lama como subagente (Priority: P1)

O subagente surge de uma poça de lama no próprio lugar, coberto de lama, e some afundando nela.

**Why this priority**: É a animação de chegada e saída pedida para os subagentes.

**Independent Test**: Iniciar e encerrar um subagente que usa o Combatente.

**Acceptance Scenarios**:

1. **Given** um subagente com o Combatente, **When** ele aparece, **Then** a lama borbulha no lugar dele, ele emerge coberto de lama e a lama escorre até ele ficar limpo.
2. **Given** um subagente com o Combatente, **When** ele some, **Then** a lama volta a cobri-lo e ele afunda nela.
3. **Given** a animação terminada, **When** o usuário olha a cena, **Then** não há resto de lama na mesa, na cadeira nem no chão.

---

### User Story 4 - Metralhar o monitor quando dá erro (Priority: P1)

Quando uma ferramenta dá erro, o Combatente pega a metralhadora e atira em rajadas no próprio monitor,
enquanto o erro durar.

**Why this priority**: É o comportamento mais marcante do pedido e destaca o erro na cena.

**Independent Test**: Provocar um erro em um agente com o Combatente e depois fazê-lo voltar ao trabalho.

**Acceptance Scenarios**:

1. **Given** o Combatente com erro, **When** o usuário olha a cena, **Then** ele dispara rajadas no próprio monitor, com clarão no cano, cápsulas saltando e o monitor tremendo e ganhando furos.
2. **Given** o Combatente atirando, **When** o agente volta a trabalhar, **Then** a metralhadora some e o monitor aparece inteiro.
3. **Given** o erro em andamento, **When** o usuário lê a mesa, **Then** a etiqueta "Erro", o nome do projeto e o da sessão continuam legíveis.

---

### User Story 5 - Acordar assustado com a faca (Priority: P2)

Quando o agente está há muito tempo parado, o Combatente dorme como os outros, com "ZZZ". De vez em
quando, acorda num susto, com a faca na mão, olha em volta e volta a dormir.

**Why this priority**: Completa a personalidade, mas depende de o agente ficar parado por muito tempo.

**Independent Test**: Deixar um agente com o Combatente dormindo por um minuto.

**Acceptance Scenarios**:

1. **Given** o Combatente dormindo, **When** não está em um susto, **Then** a pose e o "ZZZ" são os mesmos dos outros personagens.
2. **Given** o Combatente dormindo, **When** ele se assusta, **Then** ergue-se de repente, de olhos abertos e faca na mão, olha para os dois lados e volta a dormir, sem "ZZZ" durante o susto.
3. **Given** dois agentes com o Combatente dormindo, **When** o usuário observa a cena, **Then** eles não se assustam ao mesmo tempo.
4. **Given** o Combatente no meio de um susto, **When** o agente volta a trabalhar, **Then** a faca some e a pose de trabalho aparece.

### Edge Cases

- **Agente que termina antes de completar a entrada**: a saída começa do ponto em que está, com a metralhadora ou com a lama no ponto correspondente.
- **Agente que já está dormindo ou com erro ao entrar**: primeiro chega; depois dorme ou atira.
- **Agente que termina durante o erro ou o susto**: sai pela animação normal de saída, sem furos no monitor e sem faca.
- **Erro que dura menos que uma rajada**: o movimento é interrompido, sem deixar clarão, cápsula ou furo.
- **Erro que dura muito**: as rajadas continuam no mesmo ritmo; o monitor não acumula dano.
- **Agente que acabou de dormir**: primeiro dorme por alguns segundos; o susto nunca é imediato.
- **Troca de personagem durante o erro ou o sono**: a pose passa a ser a do novo personagem, e o monitor aparece inteiro.
- **Escritório cheio**: tiros, cápsulas, lama e faca não invadem o lugar do vizinho nem encobrem etiquetas e nomes.
- **Volta a uma versão anterior do programa**: quem usa o Combatente recebe outro sorteio nela, sem erro.

## Requirements *(mandatory)*

### Functional Requirements

**Personagem**

- **FR-001**: O sistema MUST ter o Combatente como décimo segundo personagem, com cabelo escuro na altura dos ombros, faixa na testa com pontas soltas, regata e cinto de munição, no estilo de pixel art aprovado e sem imagens externas.
- **FR-002**: O nome mostrado MUST ser genérico ("Combatente" em português e "Commando" em inglês), sem nome de filme, ator ou marca.
- **FR-003**: MUST ter três visuais, como os demais, que mudam só as cores de pele, cabelo e roupa, e MUST ser distinguível do Metaleiro, que também usa bandana.
- **FR-004**: MUST participar do sorteio com as mesmas regras dos demais, aparecer na escolha de personagem das configurações e no Modo Teste.
- **FR-005**: MUST usar as poses padrão ao trabalhar, ler, editar, planejar, executar e aguardar o usuário, com os mesmos avisos e etiquetas dos demais.
- **FR-006**: MUST ter um passatempo próprio quando ocioso: afiar a faca.

**Entrada e saída**

- **FR-007**: Como agente principal, MUST segurar a metralhadora com as duas mãos durante toda a caminhada, na entrada e na saída, sem atirar.
- **FR-008**: Como subagente, MUST emergir de uma poça de lama no próprio lugar, coberto de lama que escorre, e MUST sair afundando nela.
- **FR-009**: Trajeto, duração e ordem de desenho MUST ser os do padrão existente; ao fim, MUST NOT sobrar lama na cena.

**Erro**

- **FR-010**: Durante o erro, MUST atirar em rajadas no próprio monitor, com uma pausa entre elas, até o estado mudar.
- **FR-011**: Durante a rajada, MUST haver clarão no cano, cápsulas saltando, e o monitor MUST tremer e mostrar furos; ao fim do erro, o monitor MUST aparecer inteiro.
- **FR-012**: Os tiros MUST atingir apenas o monitor do próprio lugar, nunca outra pessoa nem o gato, e MUST NOT mostrar sangue ou ferimento.
- **FR-013**: A etiqueta de erro MUST continuar igual à dos demais.

**Sono**

- **FR-014**: Dormindo, MUST usar a pose e o "ZZZ" padrão, exceto durante os sustos.
- **FR-015**: MUST acordar assustado de vez em quando, a cada 15 a 30 segundos, por até 3 segundos, com a faca na mão e olhando para os dois lados, e então voltar a dormir.
- **FR-016**: O primeiro susto MUST ocorrer só depois de pelo menos 5 segundos dormindo, e lugares diferentes MUST NOT se assustar em sincronia.
- **FR-017**: A etiqueta MUST continuar mostrando "Dormindo", o estado real do agente.

**Geral**

- **FR-018**: Os efeitos MUST ficar dentro do próprio lugar, sem encobrir etiquetas nem nomes; o clarão dos tiros MUST NOT piscar mais de 3 vezes por segundo.
- **FR-019**: O sistema MUST NOT emitir som.
- **FR-020**: Os outros onze personagens MUST continuar idênticos em aparência, poses e movimentos.

### Key Entities

- **Personagem**: passa de onze para doze; nenhum dado novo é gravado.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: O usuário escolhe o Combatente para um agente em menos de 30 segundos a partir da janela aberta.
- **SC-002**: Em 100% das entradas e saídas de agentes principais, a metralhadora aparece do começo ao fim da caminhada.
- **SC-003**: Em 100% dos erros com mais de 2 segundos, pelo menos uma rajada no monitor é vista.
- **SC-004**: Observando o Combatente dormir por 1 minuto, o usuário vê pelo menos um susto, e ele passa ao menos 80% do tempo dormindo.
- **SC-005**: Em 100% das mudanças de estado, nenhum resto de arma, clarão, cápsula, furo, faca ou lama fica na cena depois de 1 segundo.
- **SC-006**: Em 100% das situações comparadas, os outros onze personagens ficam idênticos aos da versão anterior.
- **SC-007**: A fluidez da cena é a mesma da versão anterior.

## Assumptions

- "Baseado no Rambo" é entendido como o arquétipo do herói de ação; o repositório é público, por isso o nome e o rosto não reproduzem o filme nem o ator.
- "Ficar parado" é o estado "Dormindo", porque o pedido fala em dormir e acordar. Ocioso, estado mais curto e anterior, usa o passatempo de afiar a faca.
- A metralhadora na entrada e na saída vale para o agente principal; o subagente usa a lama.
- Os furos no monitor são só visuais e duram apenas durante o erro.
- O tom é de desenho animado: ninguém é ferido.
- Antes do desenvolvimento, uma imagem do personagem e das animações será apresentada para aprovação, como nas mudanças visuais anteriores.
