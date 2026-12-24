# Feature Specification: Configurações, idioma e histórico de agentes

**Feature Branch**: `006-settings-agent-history`
**Created**: 2026-12-23
**Status**: Draft
**Input**: User description: "Crie uma tela de configurações: opções de línguas, com inglês e português inicialmente, usando o padrão de internacionalização do .NET; na proteção de tela, deve ser acionada pelas configurações da proteção de tela; no executável de janela deve ter um main menu, com opções de Configurações e Sair; cada agente chamado fica armazenado em um arquivo de histórico, com um personagem gerado para ele; a tela deve listar todos os agentes configurados; o usuário pode excluir um agente e, quando ele for executado novamente, terá um personagem definido aleatoriamente; os personagens podem ter até 3 variações de cores, alterando cor de pele, cabelo e roupas; novas instâncias de um mesmo agente devem usar as variações."

**Decisões do usuário em 2026-12-23**:

- **O mesmo agente**: subagentes são identificados pelo tipo, em qualquer projeto; sessões principais, pelo projeto.
- **Variações**: 3 visuais no total por personagem, o aprovado e mais 2. Depois disso, os visuais se repetem.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Reconhecer o mesmo agente sempre pelo mesmo personagem (Priority: P1)

O usuário vê o `dotnet-developer` representado sempre pelo mesmo personagem, em qualquer projeto e em qualquer dia. Quando dois deles trabalham ao mesmo tempo, têm o mesmo personagem com cores diferentes.

**Why this priority**: O histórico e as variações são a base da feature; a tela apenas os administra.

**Independent Test**: Executar um agente, fechar e reabrir o PixelOffice, executar o agente de novo e depois três instâncias simultâneas.

**Acceptance Scenarios**:

1. **Given** um agente que nunca foi visto, **When** ele é executado com o PixelOffice aberto, **Then** recebe um personagem aleatório e é registrado no histórico.
2. **Given** um agente registrado, **When** é executado em outro dia ou, sendo subagente, em outro projeto, **Then** aparece com o mesmo personagem.
3. **Given** uma instância visível de um agente, **When** a segunda e a terceira são iniciadas, **Then** as três têm o mesmo personagem, cada uma com um visual diferente.
4. **Given** três instâncias visíveis, **When** a quarta é iniciada, **Then** ela repete um dos três visuais.
5. **Given** várias instâncias visíveis, **When** uma termina, **Then** as demais mantêm o próprio visual.

---

### User Story 2 - Abrir as configurações nos dois modos (Priority: P2)

O usuário abre a mesma tela de configurações pelo botão de configurações da proteção de tela do Windows ou pelo menu principal da janela. O menu também permite sair do programa.

**Why this priority**: Sem acesso à tela, o usuário não consegue mudar o idioma nem administrar os agentes.

**Independent Test**: Abrir a tela pelos dois caminhos e sair do programa pelo menu.

**Acceptance Scenarios**:

1. **Given** o PixelOffice escolhido como proteção de tela, **When** o usuário clica em "Configurações" no Windows, **Then** a tela de configurações é aberta.
2. **Given** o PixelOffice em janela, **When** o usuário escolhe "Configurações" no menu principal, **Then** a mesma tela é aberta e o escritório continua funcionando.
3. **Given** o PixelOffice em janela, **When** o usuário escolhe "Sair", **Then** o programa é encerrado.
4. **Given** a proteção de tela em exibição, **When** a cena aparece, **Then** não há menu.

---

### User Story 3 - Usar o PixelOffice em inglês ou português (Priority: P3)

O usuário escolhe o idioma na tela de configurações e passa a ver todos os textos do programa nele.

**Why this priority**: Amplia o público, mas o programa já é útil em um só idioma.

**Independent Test**: Trocar o idioma nos dois sentidos e percorrer todas as telas e estados.

**Acceptance Scenarios**:

1. **Given** a primeira execução em um Windows em português, **When** o programa abre, **Then** os textos aparecem em português; em qualquer outro idioma do Windows, aparecem em inglês.
2. **Given** o programa em português, **When** o usuário escolhe inglês, **Then** a tela de configurações e a janela aberta mudam para inglês sem reiniciar.
3. **Given** um idioma escolhido, **When** o usuário reabre o programa ou a proteção de tela é ativada, **Then** o idioma escolhido é mantido.

---

### User Story 4 - Administrar os agentes registrados (Priority: P4)

O usuário consulta a lista dos agentes já vistos, com o personagem de cada um, e exclui aquele cujo personagem quer sortear de novo.

**Why this priority**: Dá controle ao usuário, mas os personagens já funcionam sem isso.

**Independent Test**: Excluir um agente, executá-lo de novo e verificar que ele volta à lista com um personagem sorteado.

**Acceptance Scenarios**:

1. **Given** agentes registrados, **When** o usuário abre as configurações, **Then** vê todos eles, cada um com nome, tipo (sessão principal ou subagente), imagem do personagem e data da última execução.
2. **Given** um agente na lista, **When** o usuário o exclui e confirma, **Then** ele sai da lista, e os demais não mudam.
3. **Given** um agente excluído, **When** uma nova instância dele é executada, **Then** ele recebe um personagem por sorteio e volta à lista.
4. **Given** um agente excluído com uma instância ainda visível, **When** a exclusão é confirmada, **Then** essa instância mantém o personagem até terminar e não faz o agente voltar à lista.
5. **Given** nenhum agente registrado, **When** o usuário abre as configurações, **Then** vê uma mensagem informando que os agentes aparecerão ali após serem executados.

### Edge Cases

- Histórico ausente, ilegível ou corrompido: o programa funciona com um histórico novo, sem mensagem sobre a proteção de tela; o arquivo ilegível é preservado como cópia.
- Falta de permissão ou de espaço para gravar: a cena continua normal, e os personagens valem até o programa fechar.
- Janela, proteção de tela e configurações abertas ao mesmo tempo: nenhuma apaga o que a outra registrou, e um agente excluído não volta por causa de dados antigos de outra.
- Mais de nove agentes registrados: personagens se repetem entre agentes diferentes; o nome continua a distingui-los.
- Agentes diferentes com o mesmo personagem visíveis ao mesmo tempo: usam visuais diferentes enquanto houver algum livre.
- Subagente sem tipo informado: é registrado como agente genérico.
- Registro com personagem ou idioma desconhecido, vindo de outra versão: o programa sorteia outro personagem ou usa o idioma padrão.
- Nome de agente muito longo: é abreviado na lista, com o texto completo disponível.
- Tela de configurações já aberta: pedir de novo traz a mesma para a frente.

## Requirements *(mandatory)*

### Functional Requirements

**Histórico e personagens**

- **FR-001**: O sistema MUST registrar, em um arquivo local, todo agente detectado enquanto o PixelOffice está aberto, inclusive os que não couberem na cena.
- **FR-002**: O sistema MUST identificar subagentes pelo tipo, em qualquer projeto, e sessões principais pelo nome do projeto.
- **FR-003**: Cada registro MUST conter somente a identificação do agente, se é sessão principal ou subagente, o personagem e a data da última execução.
- **FR-004**: O registro MUST NOT conter nome de sessão, descrição de tarefa, prompts, respostas, comandos nem conteúdo de arquivos.
- **FR-005**: Um agente sem registro MUST receber um personagem sorteado entre os menos usados no histórico.
- **FR-006**: Um agente registrado MUST aparecer sempre com o seu personagem, até ser excluído.
- **FR-007**: Os dados do PixelOffice MUST ficar no perfil do usuário do Windows, fora das pastas do Claude Code.

**Variações**

- **FR-008**: Cada um dos nove personagens MUST ter três visuais: o aprovado e duas variações, que mudam as cores de pele, cabelo e roupa.
- **FR-009**: As variações MUST manter forma, poses, passatempo e acessórios, e permitir reconhecer o personagem. Na Caveira, que não tem pele nem cabelo aparentes, mudam as cores do osso, dos fones e da roupa.
- **FR-010**: A primeira instância visível MUST usar o visual aprovado, se estiver livre; as seguintes, o próximo livre. Sem visual livre, o sistema repete o menos usado no momento.
- **FR-011**: Uma instância MUST manter o próprio visual enquanto estiver visível.

**Tela de configurações e menu**

- **FR-012**: A tela MUST abrir pelo botão de configurações da proteção de tela do Windows, ao executar o programa sem parâmetros e pelo menu da janela.
- **FR-013**: O modo janela MUST ter um menu principal com "Configurações" e "Sair". A proteção de tela e sua miniatura MUST NOT exibir menu.
- **FR-014**: O menu MUST NOT cobrir a cena nem deformá-la.
- **FR-015**: A tela MUST listar todos os agentes registrados, dos mais recentes para os mais antigos.
- **FR-016**: O usuário MUST poder excluir um agente por vez, com confirmação.
- **FR-017**: A exclusão MUST valer conforme a User Story 4, sem interromper nem alterar o agente no Claude Code.
- **FR-018**: A tela e o menu MUST ser utilizáveis só com o teclado.
- **FR-023**: O usuário MUST poder escolher o personagem de um agente registrado. A escolha vale para as instâncias em execução e para as próximas. *(Incluído em 2026-12-23, a pedido do usuário.)*

**Idioma**

- **FR-019**: O sistema MUST oferecer inglês e português do Brasil, com cada idioma escrito em seu próprio nome.
- **FR-020**: Todos os textos do programa MUST seguir o idioma escolhido: menu, configurações, estados, avisos e erros. Nomes de projetos, sessões e agentes não são traduzidos.
- **FR-021**: O idioma inicial MUST ser português em um Windows em português e inglês nos demais casos.
- **FR-022**: A inclusão de um novo idioma MUST exigir apenas suas traduções, usando o padrão de internacionalização da plataforma, conforme pedido pelo usuário.

### Key Entities

- **Agente registrado**: identificação, categoria (sessão principal ou subagente), personagem e data da última execução.
- **Instância**: uma execução de um agente; tem um visual enquanto está visível e não é gravada.
- **Visual**: conjunto de cores de um personagem; três por personagem.
- **Preferências**: idioma escolhido pelo usuário.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% dos agentes registrados voltam com o mesmo personagem depois de o programa ser reaberto.
- **SC-002**: Até três instâncias simultâneas de um mesmo agente têm visuais diferentes em 100% dos casos em que nenhum outro agente visível usa o mesmo personagem.
- **SC-003**: O usuário troca o idioma ou exclui um agente em menos de 30 segundos a partir da janela aberta.
- **SC-004**: 100% dos textos do programa aparecem no idioma escolhido, sem cortes, em inglês e em português.
- **SC-005**: A troca de idioma e a exclusão aparecem na janela aberta em até 2 segundos.
- **SC-006**: Com 200 agentes registrados, a tela de configurações abre em menos de 2 segundos.
- **SC-007**: Os 27 visuais (9 personagens com 3 variações) são aprovados pelo usuário em imagem antes de serem desenvolvidos.

## Assumptions

- "Screenshot", no pedido, significa a proteção de tela (screensaver).
- Agentes executados com o PixelOffice fechado não entram no histórico.
- O sorteio após uma exclusão pode, por acaso, repetir o personagem anterior.
- Projetos em pastas diferentes com o mesmo nome contam como o mesmo agente, pois o programa os exibe da mesma forma.
- Escolher manualmente as cores de um agente fica fora desta feature, assim como excluir todos de uma vez.
- A regra da feature 005, de nunca repetir personagens entre os visíveis, é substituída por esta: o personagem agora pertence ao agente, e as variações distinguem as instâncias.
- A documentação do projeto continua em português; a tradução cobre os textos do programa.
- A constitution 1.3.0 define os textos da interface em pt-BR e o personagem sem repetição entre os visíveis, e não prevê a gravação de dados do programa. Esses pontos precisam de emenda no planejamento.
