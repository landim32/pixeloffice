# Feature Specification: Personagem Jogador Veterano

**Feature Branch**: `019-gamer-character`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Crie um personagem baseado no gordo do South Park em @docs/south-park.webp. Ele trabalha na mesma posição dessa imagem. tb dorme na mesma posição. Ele sempre aparece apenas vindo e saindo de baixo, mesmo o agente. Mesmo no erro ele não muda de posição"

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **agente principal** é o que representa uma sessão; **subagente** é o iniciado por
um agente principal. **Posição recostada** é a da imagem de referência: corpo grande tombado de lado e
afundado na almofada, cabeça apoiada nela, um braço esticado até o mouse e a outra mão no teclado.

### User Story 1 - Ter o Jogador Veterano trabalhando recostado (Priority: P1)

O Jogador Veterano passa a ser o décimo terceiro personagem: corpo grande, careca no alto com cabelo
desgrenhado dos lados, óculos, barba por fazer, camiseta cinza de mangas pretas e munhequeira. Ele
trabalha largado na almofada, mexendo só as mãos. Pode ser sorteado para um agente novo ou escolhido nas
configurações.

**Why this priority**: O personagem e a posição são o centro do pedido; sem eles, o resto não existe.

**Independent Test**: Escolher o personagem para um agente nas configurações e vê-lo trabalhar.

**Acceptance Scenarios**:

1. **Given** a escolha de personagem nas configurações, **When** o usuário a abre, **Then** vê o Jogador Veterano entre as opções, com nome no idioma do programa.
2. **Given** um agente com o personagem, **When** ele edita ou executa comandos, **Then** está na posição recostada, com uma mão no mouse e os dedos da outra no teclado em movimento.
3. **Given** um agente com o personagem, **When** ele lê, planeja, espera o usuário ou fica ocioso, **Then** continua na posição recostada, e a etiqueta, o ícone e o balão são os mesmos dos outros personagens.
4. **Given** um agente novo, **When** o personagem é sorteado, **Then** o Jogador Veterano participa com as mesmas regras dos demais.

---

### User Story 2 - Chegar e sair sempre por baixo (Priority: P1)

O Jogador Veterano nunca caminha pelo escritório. Seja agente principal ou subagente, ele sobe por baixo
da mesa ao chegar e desce por baixo dela ao sair.

**Why this priority**: É um comportamento pedido expressamente e muda a regra atual dos agentes principais.

**Independent Test**: Iniciar e encerrar uma sessão e um subagente que usam o personagem.

**Acceptance Scenarios**:

1. **Given** um agente principal com o personagem, **When** ele chega, **Then** sobe por baixo da própria mesa, já na posição recostada, sem atravessar o escritório.
2. **Given** um agente principal com o personagem, **When** ele sai, **Then** desce por baixo da própria mesa e some, sem ficar em pé nem caminhar.
3. **Given** um subagente com o personagem, **When** ele chega ou sai, **Then** o movimento é o mesmo do agente principal.

---

### User Story 3 - Não sair da posição quando dá erro (Priority: P1)

Quando uma ferramenta dá erro, o Jogador Veterano não se abala: continua recostado, com as mãos no mouse
e no teclado. O erro é percebido pela etiqueta e pelo rosto.

**Why this priority**: É um comportamento pedido expressamente e o que mais o diferencia dos demais.

**Independent Test**: Provocar um erro em um agente com o personagem e depois fazê-lo voltar ao trabalho.

**Acceptance Scenarios**:

1. **Given** o personagem com erro, **When** o usuário olha a cena, **Then** corpo, cabeça e braços estão na mesma posição do trabalho, sem mãos na cabeça, grito ou gotas de susto.
2. **Given** o personagem com erro, **When** o usuário lê a mesa, **Then** a etiqueta "Erro" aparece como nos outros personagens, e o rosto mostra só uma mudança discreta, como sobrancelhas franzidas.
3. **Given** o personagem com erro, **When** o agente volta a trabalhar, **Then** só o rosto, as mãos e a etiqueta mudam.

---

### User Story 4 - Dormir na mesma posição (Priority: P2)

Quando o agente está há muito tempo parado, o Jogador Veterano dorme ali mesmo, recostado, com as mãos
onde estavam.

**Why this priority**: Também foi pedido, mas depende de o agente ficar muito tempo parado.

**Independent Test**: Deixar um agente com o personagem dormindo e compará-lo com a posição de trabalho.

**Acceptance Scenarios**:

1. **Given** o personagem dormindo, **When** o usuário olha a cena, **Then** ele está na posição recostada, de olhos fechados, mãos paradas e respiração lenta, com o "ZZZ" dos outros personagens.
2. **Given** o personagem dormindo, **When** o agente volta a trabalhar, **Then** ele abre os olhos e volta a mexer as mãos, sem mudar de posição.

### Edge Cases

- **Agente que termina antes de completar a chegada**: desce a partir da altura em que está.
- **Agente que já está dormindo ou com erro ao chegar**: primeiro sobe; depois mostra o estado.
- **Lugar ainda ocupado por quem está saindo**: espera a cadeira vagar antes de subir, como os subagentes.
- **Gato na mesa enquanto ele está ocioso ou dormindo**: faz carinho só com a mão mais próxima do gato, sem tirar o corpo da posição; depois a mão volta ao lugar.
- **Troca de personagem durante a chegada ou a saída**: se quem caminhava vira o Jogador Veterano, ele some do caminho e sobe por baixo da mesa; quem já estava na cadeira continua da altura em que está.
- **Escritório cheio ou janela pequena**: corpo, almofada e braços não invadem o lugar do vizinho nem encobrem etiquetas, nomes ou o monitor.
- **Volta a uma versão anterior do programa**: quem usa o personagem recebe outro sorteio nela, sem erro.

## Requirements *(mandatory)*

### Functional Requirements

**Personagem**

- **FR-001**: O sistema MUST ter o Jogador Veterano como décimo terceiro personagem, com corpo grande, careca no alto e cabelo desgrenhado dos lados, óculos, barba por fazer, camiseta cinza de mangas pretas e munhequeira, no estilo de pixel art aprovado e sem imagens externas.
- **FR-002**: O nome mostrado MUST ser genérico ("Jogador Veterano" em português e "Veteran Player" em inglês), diferente do "Gamer" já existente e sem nome de série ou marca.
- **FR-003**: MUST ter três visuais, como os demais, que mudam só as cores de pele, cabelo e roupa.
- **FR-004**: MUST participar do sorteio com as mesmas regras dos demais e aparecer na escolha de personagem das configurações e no Modo Teste.

**Posição**

- **FR-005**: MUST usar a posição recostada em todos os estados: editar, executar, ler, planejar, aguardar o usuário, ocioso, erro e dormindo.
- **FR-006**: Entre os estados, MUST mudar apenas mãos, rosto, respiração e os avisos em volta dele; corpo, cabeça e almofada MUST permanecer no mesmo lugar, a menos do movimento da respiração.
- **FR-007**: Ao editar e executar, MUST mover as mãos no mouse e no teclado; ao ler e planejar, MUST mover só o mouse; ao aguardar o usuário, MUST ficar com as mãos paradas.
- **FR-008**: Etiquetas, ícones e balões de cada estado MUST ser iguais aos dos demais personagens, para que o estado seja reconhecido sem depender da pose.
- **FR-009**: Quando ocioso, MUST ter um passatempo próprio que não tire o corpo da posição: beber uma lata de energético com a mão do teclado.

**Chegada e saída**

- **FR-010**: MUST chegar subindo e sair descendo por baixo da própria mesa, tanto como agente principal quanto como subagente.
- **FR-011**: MUST NOT caminhar nem aparecer em pé em nenhuma situação.
- **FR-012**: A duração e a ordem de desenho MUST ser as da chegada e da saída atuais dos subagentes.

**Erro e sono**

- **FR-013**: Durante o erro, MUST manter a posição recostada, sem gesto de susto nem efeito no monitor, com a etiqueta de erro padrão e uma mudança discreta no rosto.
- **FR-014**: Dormindo, MUST manter a posição recostada, de olhos fechados e mãos paradas, com o "ZZZ" padrão.

**Geral**

- **FR-015**: O personagem MUST ficar dentro do próprio lugar, sem encobrir etiquetas, nomes nem o monitor.
- **FR-016**: Os outros doze personagens MUST continuar idênticos em aparência, poses, chegada e saída.

### Key Entities

- **Personagem**: passa de doze para treze; nenhum dado novo é gravado.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: O usuário escolhe o Jogador Veterano para um agente em menos de 30 segundos a partir da janela aberta.
- **SC-002**: Em 100% das chegadas e saídas, de agentes principais e subagentes, o personagem não aparece fora do próprio lugar.
- **SC-003**: Em 100% dos estados, corpo, cabeça e almofada ficam no mesmo lugar, com variação de no máximo um pixel da arte.
- **SC-004**: O usuário identifica o estado do agente, inclusive erro e sono, em até 2 segundos olhando a mesa.
- **SC-005**: Em 100% das situações comparadas, os outros doze personagens ficam idênticos aos da versão anterior.
- **SC-006**: A fluidez da cena é a mesma da versão anterior.

## Assumptions

- "Mesmo o agente" quer dizer que o agente principal, que normalmente entra caminhando, também chega e sai por baixo com este personagem.
- O pedido cita trabalho, sono e erro; a mesma posição vale para os demais estados, inclusive aguardar o usuário, que continua sinalizado pelo balão "!" e pela etiqueta.
- A posição segue a imagem; mesa, monitor e cadeira continuam onde estão, e o enquadramento é adaptado ao tamanho do lugar.
- "Baseado no" é entendido como o arquétipo do jogador largado na cadeira; o repositório é público, por isso nome e rosto não reproduzem o personagem da série, e a imagem de referência não vai para o Git.
- O fundo da imagem (sala, sofá, janela, objetos na mesa) está fora do escopo, exceto almofada, mouse, teclado e a lata do passatempo.
- As regras do projeto definem uma pose para cada estado e não preveem um personagem de posição única; elas serão atualizadas no planejamento para admiti-lo.
- Antes do desenvolvimento, uma imagem do personagem e das animações será apresentada para aprovação, como nas mudanças visuais anteriores.
