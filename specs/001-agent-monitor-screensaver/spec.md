# Feature Specification: Monitor de agentes em proteção de tela e janela

**Feature Branch**: `001-agent-monitor-screensaver`
**Created**: 2026-12-23
**Status**: Draft
**Input**: User description: "leitura dos agentes e estrutura da proteção de tela. Pode ser usando como proteção de tela, ocupando tela cheio ou uma pequena janela"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver os agentes em uma pequena janela (Priority: P1)

Enquanto trabalha, o usuário abre o PixelOffice em uma pequena janela e acompanha todas as sessões
abertas do Claude Code na máquina. Cada agente é um ocupante do escritório, com o nome do projeto, o
nome da sessão e a ação atual.

**Why this priority**: Entrega o valor central, saber o que os agentes estão fazendo, e valida a
leitura com dados reais sem depender da proteção de tela.

**Independent Test**: Com duas sessões abertas em projetos diferentes, abrir a janela e comparar os
ocupantes e as ações mostradas com o que cada sessão está fazendo.

**Acceptance Scenarios**:

1. **Given** duas sessões já abertas, **When** o usuário abre a janela, **Then** vê dois ocupantes, cada um com o nome do seu projeto, o nome da sua sessão e seu estado atual.
2. **Given** um agente ocioso, **When** ele começa a editar um arquivo, **Then** seu ocupante passa a mostrar "Editando".
3. **Given** uma sessão em andamento, **When** ela cria um subagente, **Then** surge um novo ocupante, que sai quando o subagente termina.
4. **Given** uma sessão exibida, **When** ela é encerrada, **Then** seu lugar fica vazio.
5. **Given** uma sessão aberta e ociosa, inclusive a que o usuário está usando no momento, **When** a cena é exibida, **Then** ela também tem seu ocupante.
6. **Given** a janela aberta, **When** o usuário a move, redimensiona, clica nela ou digita, **Then** ela continua aberta e a cena mantém a proporção.

---

### User Story 2 - Saber quando um agente aguarda permissão (Priority: P1)

O usuário percebe que um agente parou à espera da sua permissão e volta à sessão certa para responder.

**Why this priority**: Um agente bloqueado não avança até o usuário agir. É o aviso mais útil do monitor.

**Independent Test**: Provocar um pedido de permissão em uma sessão, conferir o aviso no ocupante
correspondente, responder no Claude Code e conferir que o aviso some.

**Acceptance Scenarios**:

1. **Given** um agente trabalhando, **When** ele pede permissão ao usuário, **Then** seu ocupante mostra um balão "!" e "Aguardando permissão".
2. **Given** um agente aguardando permissão, **When** o usuário aprova ou nega no Claude Code, **Then** o aviso some e o estado atual volta a ser exibido.
3. **Given** um agente que fez uma pergunta ao usuário, **When** a cena é atualizada, **Then** seu ocupante mostra o balão "!" e "Aguardando resposta".
4. **Given** um subagente que precisa de permissão, **When** o pedido aparece na sessão, **Then** o ocupante da sessão principal mostra o aviso.
5. **Given** mais de 9 agentes, **When** uma sessão sem lugar passa a aguardar o usuário, **Then** ela ganha um lugar na cena.

---

### User Story 3 - Usar como proteção de tela (Priority: P2)

O usuário seleciona o PixelOffice nas configurações de proteção de tela do Windows. Quando o computador
fica sem uso, o escritório ocupa a tela cheia e some assim que o usuário volta.

**Why this priority**: É o formato principal do produto, mas depende da leitura entregue nas histórias 1 e 2.

**Independent Test**: Selecionar o PixelOffice no Windows, aguardar o tempo configurado, conferir a cena
em tela cheia e mover o mouse para sair.

**Acceptance Scenarios**:

1. **Given** o PixelOffice selecionado, **When** o tempo de inatividade do Windows é atingido, **Then** o escritório ocupa todo o monitor principal, sem bordas nem cursor.
2. **Given** a proteção de tela ativa, **When** o usuário pressiona uma tecla, clica ou move o mouse de forma perceptível, **Then** ela encerra.
3. **Given** a proteção de tela ativa, **When** o mouse sofre apenas uma vibração mínima, **Then** ela continua ativa.
4. **Given** mais de um monitor, **When** a proteção de tela inicia, **Then** a cena aparece no principal e os demais ficam pretos.
5. **Given** a tela de configuração do Windows, **When** o usuário clica em "Configurações", **Then** é informado de que não há opções e pode abrir o PixelOffice em janela.
6. **Given** a tela de configuração do Windows, **When** ela pede a miniatura, **Then** nenhum erro ou janela avulsa aparece.

---

### User Story 4 - Perceber rapidamente quem precisa de atenção (Priority: P3)

Ao olhar de longe, o usuário distingue quem trabalha, quem encontrou um erro e quem está parado, sem
que informações sensíveis fiquem expostas.

**Why this priority**: Torna o monitor útil à distância, mas só faz sentido com as anteriores prontas.

**Independent Test**: Reproduzir cada estado com dados fictícios e conferir se é identificável sem
depender de cor e sem expor conteúdo.

**Acceptance Scenarios**:

1. **Given** um agente cuja última ferramenta falhou, **When** a cena é atualizada, **Then** seu ocupante mostra o estado de erro até a próxima ação.
2. **Given** um agente ocioso há 10 minutos, **When** esse tempo é atingido, **Then** seu ocupante aparece dormindo, com "Zzz".
3. **Given** um agente executando um comando com dados sensíveis, **When** a cena é exibida, **Then** aparecem apenas o nome do projeto, o nome da sessão e "Executando".
4. **Given** 12 agentes ativos, **When** a cena é exibida, **Then** 9 têm lugar, conforme a ordem de prioridade, e um contador mostra "+3".

### Edge Cases

- **Nenhum agente aberto**: o escritório aparece vazio, sem mensagem de erro.
- **Claude Code ausente ou consulta às sessões falhando**: a cena continua aberta com um aviso discreto de que não há dados. Se já havia dados, mantém os últimos por até 30 segundos.
- **Registro incompleto, inválido ou de tipo desconhecido**: é ignorado, e os demais continuam sendo lidos.
- **Ferramenta desconhecida**: o agente aparece como "Trabalhando".
- **Sessão sem histórico de atividade**: aparece como ociosa.
- **Duas sessões no mesmo projeto**: ocupam lugares distintos e se diferenciam pelo nome da sessão.
- **Sessão sem nome**: mostra somente o nome do projeto.
- **Nome de sessão longo**: é encurtado com reticências, sem cobrir outros ocupantes.
- **Históricos muito grandes**: a abertura não espera a leitura completa.
- **Computador retomado da suspensão**: os estados são atualizados sem reiniciar o programa.
- **Erro inesperado em tela cheia**: o programa encerra e devolve a tela ao usuário.

## Requirements *(mandatory)*

### Functional Requirements

**Leitura dos agentes**

- **FR-001**: O sistema MUST identificar todas as sessões do Claude Code abertas na máquina pelo usuário atual, em qualquer projeto e estado, inclusive as ociosas, as iniciadas antes dele e a que o usuário está usando.
- **FR-002**: O sistema MUST identificar os subagentes em atividade e a sessão à qual pertencem.
- **FR-003**: O sistema MUST atribuir a cada agente um único estado: Editando, Lendo, Planejando, Executando, Trabalhando, Erro, Aguardando o usuário, Ocioso ou Dormindo.
- **FR-004**: O sistema MUST detectar quando uma sessão aguarda o usuário, diferenciando "Aguardando permissão" de "Aguardando resposta" (pergunta ou outra entrada), com base na indicação explícita do Claude Code e sem deduzir pelo tempo parado. Esse estado MUST prevalecer sobre os demais enquanto durar.
- **FR-005**: O sistema MUST mudar de Ocioso para Dormindo após 10 minutos sem atividade.
- **FR-006**: O sistema MUST atualizar a cena continuamente, sem ação do usuário.
- **FR-007**: O sistema MUST continuar funcionando diante de dados ausentes, inválidos ou desconhecidos.
- **FR-008**: O sistema MUST apenas observar: não pode controlar agentes, alterar arquivos ou configurações do Claude Code nem atrasar seu funcionamento.

**Cena**

- **FR-009**: O sistema MUST mostrar cada agente em um dos 9 lugares, com nome do projeto, nome da sessão, ícone e texto curto do estado. Subagentes mostram o nome da sessão de origem e uma marca que os identifica como subagentes.
- **FR-010**: O sistema MUST manter o agente no mesmo lugar enquanto ele estiver visível, exceto quando um agente de maior prioridade precisar do lugar (FR-011).
- **FR-011**: O sistema MUST continuar acompanhando todos os agentes quando houver mais de 9, dando lugar primeiro às sessões que aguardam o usuário, depois às demais sessões principais e por fim aos subagentes, e mostrar a quantidade dos que ficaram de fora.
- **FR-012**: O sistema MUST diferenciar os estados por ícone ou texto, nunca só por cor.
- **FR-013**: O sistema MUST usar substitutos simples e identificáveis enquanto a arte definitiva não for entregue.
- **FR-014**: O sistema MUST preservar a proporção da cena em qualquer tamanho, sem distorcê-la.

**Modos de exibição**

- **FR-015**: Usuários MUST poder usar o PixelOffice como proteção de tela do Windows, em tela cheia.
- **FR-016**: Usuários MUST poder abrir o PixelOffice em uma pequena janela que possa ser movida, redimensionada, minimizada e fechada.
- **FR-017**: O modo proteção de tela MUST encerrar com tecla, clique ou movimento perceptível do mouse; o modo janela MUST NOT encerrar por esses eventos.
- **FR-018**: Os dois modos MUST mostrar os mesmos agentes e estados.
- **FR-019**: O modo proteção de tela MUST mostrar a cena no monitor principal e deixar os demais pretos.
- **FR-020**: O sistema MUST responder aos pedidos de configuração e miniatura do Windows sem erro.
- **FR-021**: O sistema MUST NOT impedir a suspensão do computador nem deixar processos em execução depois de fechado.

**Privacidade**

- **FR-022**: O sistema MUST exibir somente o nome do projeto, o nome da sessão e a categoria da ação, nunca prompts, respostas, comandos, código, conteúdo ou caminhos completos de arquivos.
- **FR-023**: O sistema MUST NOT gravar em disco nem registrar em log o conteúdo lido dos agentes.
- **FR-024**: O sistema MUST NOT enviar dados para fora da máquina.

### Key Entities

- **Agente**: sessão principal ou subagente em atividade. Tem identificador, projeto, nome da sessão, estado, momento da última atividade e, se for subagente, a sessão de origem.
- **Atividade**: ação recente de um agente, reduzida à categoria, ao resultado (sucesso ou erro) e ao momento em que ocorreu.
- **Lugar**: uma das 9 posições da cena, vazia ou ocupada por um agente.
- **Modo de exibição**: tela cheia ou janela. Define como a cena aparece e quando encerra.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 95% dos casos, a mudança de ação de um agente aparece na cena em até 2 segundos após ser registrada pelo Claude Code.
- **SC-002**: Sessões abertas ou encerradas são refletidas na cena em até 5 segundos, e 100% das sessões abertas são representadas por um ocupante ou pelo contador.
- **SC-003**: A cena aparece em até 2 segundos após a abertura, e os agentes já existentes em até 5 segundos.
- **SC-004**: A proteção de tela devolve a tela ao usuário em até 1 segundo após tecla, clique ou movimento do mouse.
- **SC-005**: O programa funciona por 8 horas seguidas com 9 agentes sem falhar, travar ou aumentar continuamente o uso de memória.
- **SC-006**: Com 9 agentes, o uso médio de processador fica abaixo de 5% da capacidade total da máquina.
- **SC-007**: Em testes com conteúdo sensível fictício, nenhum trecho dele aparece na tela, em arquivos ou em logs, exceto o que fizer parte do nome da sessão.
- **SC-008**: Uma pessoa identifica corretamente o estado de pelo menos 9 em cada 10 ocupantes usando apenas ícones e textos.
- **SC-009**: Um pedido de permissão aparece na cena em até 5 segundos, e o aviso some em até 5 segundos após a resposta.

## Assumptions

- A feature atende um único usuário do Windows e observa apenas o Claude Code instalado nativamente; sessões no WSL, na nuvem ou em outras máquinas ficam fora do escopo.
- A janela abre com cerca de 480×270 pixels e se comporta como uma janela comum, sem lembrar tamanho e posição. Por padrão, não fica à frente das outras; um parâmetro opcional ativa isso.
- Os modos são escolhidos ao abrir o programa; não há troca entre eles durante a execução.
- Não há opções configuráveis nesta versão, e a miniatura do Windows pode ficar vazia.
- O Claude Code informa oficialmente, por sessão, quando ela aguarda o usuário e o motivo (documentação consultada em 2026-12-23). Falta validar com um pedido de permissão real.
- O nome da sessão pode resumir o assunto da conversa. O usuário aceitou exibi-lo nos dois modos, inclusive com a tela visível na sua ausência.
- A arte definitiva, as poses por ação, o comportamento do gato e o pacote de distribuição ficam para features seguintes. As camadas serão fornecidas pelo usuário.
