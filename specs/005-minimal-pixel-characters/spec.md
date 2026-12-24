# Feature Specification: Personagens e escritório em pixel art minimalista

**Feature Branch**: `005-minimal-pixel-characters`
**Created**: 2026-12-23
**Status**: Draft
**Input**: User description: "Use esse padrão nos personagens (docs/pixelart.jpg). Não precisa exibir as pernas. Cada personagem deve ter uma classe, eles podem ser usados em posições diferentes. Mais para a frente eles poderão ser configurados, mas faremos isso depois. Eles devem ter as aparências que passei, mas respeitando esse padrão. O fundo deve ter o mesmo padrão minimalista. Aumentar um pixel na largura dos óculos para centralizar a pupila. Ficou ótimo, pode fazer assim."

**Referências aprovadas pelo usuário em 2026-12-23**:

- [Personagens e poses](../../docs/design/personagens-proposta.png)
- [Cena completa](../../docs/design/cena-proposta.png)
- Estilo de origem: `docs/pixelart.jpg`, imagem de referência do usuário, mantida fora do repositório

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Reconhecer cada agente por um personagem no novo estilo (Priority: P1)

O usuário abre o PixelOffice e vê cada agente representado por um dos nove personagens aprovados, sentado à mesa, com a pose correspondente ao que o agente está fazendo.

**Why this priority**: Os personagens são o centro do produto; sozinhos já entregam a mudança pedida.

**Independent Test**: Exibir os nove personagens nos sete grupos de pose e comparar com a imagem aprovada.

**Acceptance Scenarios**:

1. **Given** nove agentes ativos, **When** a cena é exibida, **Then** aparecem os nove personagens aprovados, sem repetição e sem pernas visíveis.
2. **Given** um agente em qualquer estado, **When** a cena é exibida, **Then** o personagem usa a pose aprovada para esse estado.
3. **Given** um agente que muda de estado, **When** a cena se atualiza, **Then** o mesmo personagem muda de pose no mesmo lugar.
4. **Given** um personagem com óculos de grau, **When** está de olhos abertos, **Then** cada pupila aparece no centro da lente.

---

### User Story 2 - Ver o escritório inteiro no mesmo padrão (Priority: P2)

O usuário vê fundo, mesas, monitores, gato e personagens como uma única arte, com pixels do mesmo tamanho e cores chapadas.

**Why this priority**: O usuário pediu que o fundo siga o padrão dos personagens; sem isso a cena fica com dois estilos.

**Independent Test**: Exibir a cena sem agentes e com agentes e comparar com a cena aprovada.

**Acceptance Scenarios**:

1. **Given** a cena aberta, **When** o usuário a compara com a imagem aprovada, **Then** encontra os mesmos objetos, nas mesmas posições e cores.
2. **Given** um lugar sem agente, **When** a cena é exibida, **Then** a cadeira está vazia e o símbolo do monitor está apagado.
3. **Given** nenhum agente aguardando o usuário, **When** a cena é exibida, **Then** o gato dorme; **When** algum passa a aguardar, **Then** o gato acorda.

---

### User Story 3 - Personagens independentes do lugar (Priority: P3)

Qualquer personagem pode ocupar qualquer lugar do escritório, mantendo aparência e poses. Isso prepara uma configuração futura.

**Why this priority**: É um pedido explícito e base para a configuração, mas seu efeito visível é menor.

**Independent Test**: Colocar cada um dos nove personagens em cada um dos nove lugares e verificar que o desenho é o mesmo.

**Acceptance Scenarios**:

1. **Given** um personagem qualquer, **When** ele é exibido em dois lugares diferentes com o mesmo estado, **Then** aparência e pose são idênticas.
2. **Given** um agente em atividade, **When** outros entram ou saem, **Then** ele mantém o mesmo personagem.
3. **Given** a mesma sessão monitorada, **When** o PixelOffice é fechado e reaberto e o personagem dela está livre, **Then** ela volta com o mesmo personagem.

---

### User Story 4 - Uma cena com vida (Priority: P4)

O usuário percebe pequenos movimentos que mostram que o escritório está ativo.

**Why this priority**: Enriquece a cena, mas as poses já informam o estado.

**Independent Test**: Observar a cena por 30 segundos com agentes em estados diferentes.

**Acceptance Scenarios**:

1. **Given** agentes em estados diferentes, **When** o usuário observa a cena, **Then** vê os personagens respirarem, piscarem e digitarem, sem movimentos sincronizados entre todos.
2. **Given** um agente executando comandos, **When** o usuário observa os servidores, **Then** as luzes piscam; sem nenhum executando, ficam estáveis.

### Edge Cases

- Mais agentes do que lugares: valem a prioridade e o contador já existentes.
- Dois agentes que teriam o mesmo personagem: o segundo recebe outro que esteja livre.
- Janela pequena ou com proporção diferente: a cena mantém a proporção, com faixas pretas, sem suavizar os pixels.
- Nome de projeto ou de sessão longo: é abreviado com reticências e permanece legível, mesmo onde encosta em um personagem.
- Falta de dados do Claude Code ou busca inicial: a cena vazia aparece com o aviso atual.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST oferecer nove personagens: Barbudo, Caveira, Chapéu de alumínio, Descabelado, Ruiva de coque, Gravata, Gamer de cabelo rosa, Camisa havaiana e Moletom com capuz, com a aparência da imagem aprovada.
- **FR-002**: Personagens, mobília, fundo e gato MUST usar pixels do mesmo tamanho, cores chapadas e nenhum contorno. Textos e etiquetas de estado podem usar a resolução da tela.
- **FR-003**: Os personagens MUST aparecer sentados atrás da mesa, sem pernas.
- **FR-004**: Cada personagem MUST ter as sete poses aprovadas: trabalhando, lendo, planejando, erro, esperando o usuário, ocioso e dormindo. Editando, Executando e Trabalhando compartilham a primeira; Aguardando permissão e Aguardando resposta compartilham a quinta.
- **FR-005**: A pose de ocioso MUST ser a própria de cada personagem, conforme a imagem aprovada.
- **FR-006**: As lentes dos óculos de grau MUST ter três pixels de largura, com a pupila no centro.
- **FR-007**: Cada personagem MUST ser definido de forma independente dos demais e do lugar que ocupa.
- **FR-008**: O sistema MUST atribuir personagens sem repetição entre os agentes visíveis, manter o personagem enquanto o agente estiver visível e preferir sempre o mesmo para a mesma sessão.
- **FR-009**: O monitor MUST ser visto por trás, com um símbolo na cor do estado, apagado quando não há agente ou quando ele dorme.
- **FR-010**: O estado MUST continuar identificado também por ícone e texto, nunca só pela cor.
- **FR-011**: O fundo MUST conter os objetos da cena aprovada: luminárias, janela, alvo, bilhetes, livros, luminária de lava, disco voador, cogumelo, planta, invasor, quadro com o robô e servidores.
- **FR-012**: O gato MUST dormir e acordar conforme haja alguém aguardando o usuário.
- **FR-013**: As animações MUST ser discretas, sem flashes intensos ou rápidos.
- **FR-014**: A nova arte MUST aparecer tanto na proteção de tela quanto no modo janela, preservando os textos, avisos e contador atuais.
- **FR-015**: O programa MUST NOT depender de arquivos de imagem para exibir a cena.

### Key Entities

- **Personagem**: nome, aparência (cabeça, roupa, cores) e passatempo; não conhece o lugar nem o agente.
- **Pose**: representação de um grupo de estados, comum a todos os personagens, exceto a de ocioso.
- **Lugar**: posição da mesa no escritório; recebe um agente e seu personagem.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: As 63 combinações de personagem e pose correspondem às da imagem aprovada, na avaliação do usuário.
- **SC-002**: As 81 combinações de personagem e lugar exibem o personagem de forma idêntica.
- **SC-003**: Uma pessoa identifica corretamente o estado de pelo menos 9 em cada 10 ocupantes.
- **SC-004**: Com 9 agentes, o uso médio de processador fica abaixo de 5% da capacidade total da máquina.
- **SC-005**: Um agente visível mantém o mesmo personagem em 100% das mudanças de estado e das entradas e saídas de outros agentes.
- **SC-006**: 100% dos elementos desenhados da cena, exceto textos e etiquetas, seguem a mesma grade de pixels.

## Assumptions

- As imagens aprovadas são a referência final. Diferenças de até um pixel causadas pela animação são aceitáveis.
- Escolher ou configurar personagens fica para uma feature futura; esta não cria opções, telas nem arquivos de configuração.
- A escolha automática do personagem parte da identidade da sessão ou do subagente, sem gravar nada em disco.
- Com o monitor de costas, o conteúdo da tela deixa de aparecer, e os pés na mesa do Camisa havaiana são removidos; o usuário foi avisado disso antes de aprovar.
- A arte detalhada anterior, ainda não publicada, é substituída por esta.
- As regras de arte da constitution 1.2.0 (cena de 640×360, contorno e luz) descrevem a arte anterior e precisam de emenda no planejamento.
- A leitura dos agentes, os estados, a prioridade de lugares e os modos de execução não mudam.
