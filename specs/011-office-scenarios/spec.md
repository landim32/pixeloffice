# Feature Specification: Cenários do escritório

**Feature Branch**: `011-office-scenarios`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Crie outras opções de cenário para o escritório: crie uma classe para cada cenário, o atual será o escritório comum; hoje é Natal, crie um cenário com o escritório decorado para o Natal, árvore de Natal atrás de algumas mesas, pisca-pisca na parte de cima, etc.; na parte de configurações deve ter a opção de alterar o cenário"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Ver o escritório decorado para o Natal (Priority: P1)

O usuário escolhe o cenário de Natal e vê o mesmo escritório, com os mesmos lugares e personagens,
decorado: pisca-pisca no alto, árvores de Natal atrás de algumas mesas, neve na janela e outros enfeites.

**Why this priority**: É o motivo do pedido e o que dá sentido a escolher um cenário.

**Independent Test**: Escolher o Natal e conferir cada enfeite em escritórios de 9, 16 e 25 lugares, com e sem agentes.

**Acceptance Scenarios**:

1. **Given** o cenário de Natal, **When** o escritório é exibido, **Then** há um pisca-pisca em toda a largura do alto da cena, com luzes coloridas que se alternam.
2. **Given** o cenário de Natal, **When** o escritório é exibido, **Then** há árvores enfeitadas atrás de algumas mesas, encobertas por móveis e personagens.
3. **Given** o cenário de Natal, **When** o escritório expande, **Then** a decoração acompanha o novo tamanho.
4. **Given** o cenário de Natal, **When** agentes entram, trabalham e saem, **Then** ações, etiquetas, avisos e animações funcionam como no escritório comum.

---

### User Story 2 - Escolher o cenário nas configurações (Priority: P1)

Na tela de configurações, o usuário escolhe entre "Escritório comum" e "Natal". A cena aberta muda em
seguida, e a escolha vale também para a proteção de tela.

**Why this priority**: Sem a opção, o novo cenário não pode ser usado.

**Independent Test**: Trocar o cenário nas configurações com o escritório aberto, fechar e reabrir o programa.

**Acceptance Scenarios**:

1. **Given** a tela de configurações, **When** o usuário a abre, **Then** vê o cenário atual selecionado e as opções disponíveis no idioma do programa.
2. **Given** o escritório aberto, **When** o usuário escolhe outro cenário, **Then** a cena muda sem reabrir o programa e sem tirar os agentes do lugar.
3. **Given** um cenário escolhido, **When** o programa é reaberto ou a proteção de tela é ativada, **Then** o mesmo cenário é exibido.
4. **Given** uma instalação em que nada foi escolhido, **When** o programa abre, **Then** mostra o escritório comum.

---

### User Story 3 - Manter o escritório comum como está (Priority: P2)

Quem não troca o cenário continua vendo o escritório de hoje, sem nenhuma diferença.

**Why this priority**: Protege o visual já aprovado.

**Independent Test**: Comparar a cena do escritório comum antes e depois da mudança.

**Acceptance Scenarios**:

1. **Given** o escritório comum, **When** a cena é comparada com a da versão anterior, na mesma situação, **Then** as imagens são idênticas.

### Edge Cases

- **Configurações abertas em outro processo** (pelo Windows): a janela do escritório muda mesmo assim.
- **Cenário gravado desconhecido**, vindo de outra versão: usa o escritório comum, sem erro.
- **Troca de cenário e depois de idioma, ou o contrário**: uma escolha não apaga a outra.
- **Falha ao gravar a escolha**: a tela mostra o mesmo aviso de erro já usado e volta a indicar o cenário em vigor.
- **Troca durante uma animação ou no Modo Teste**: a animação e o teste continuam.
- **Etiqueta, aviso ou personagem sobre um enfeite**: o enfeite fica sempre atrás.

## Requirements *(mandatory)*

### Functional Requirements

**Cenários**

- **FR-001**: O sistema MUST oferecer dois cenários: "Escritório comum" e "Natal".
- **FR-002**: O escritório comum MUST ser igual ao atual em todos os tamanhos e situações.
- **FR-003**: O cenário MUST mudar só a decoração; lugares, móveis de trabalho, personagens, ações, etiquetas, animações e detecção dos agentes MUST permanecer iguais.
- **FR-004**: Todo cenário MUST funcionar em qualquer tamanho de escritório, na janela, na proteção de tela, na miniatura do Windows e no Modo Teste.
- **FR-005**: Cada cenário MUST ser independente, de modo que incluir ou alterar um não mude a aparência dos outros.

**Natal**

- **FR-006**: MUST haver um pisca-pisca no alto, em toda a largura da cena, com luzes de pelo menos quatro cores que se alternam continuamente.
- **FR-007**: MUST haver árvores de Natal com enfeites e estrela atrás de algumas mesas: pelo menos duas com 9 lugares, e mais conforme o escritório cresce, sem estar em todos os lugares.
- **FR-008**: As janelas MUST mostrar neve caindo.
- **FR-009**: MUST haver pelo menos mais três enfeites entre guirlanda, meias penduradas, presentes e gorro de Papai Noel no gato.
- **FR-010**: Os enfeites MUST ficar atrás de personagens, móveis de trabalho e etiquetas, e MUST NOT dificultar a leitura das ações nem dos nomes.
- **FR-011**: As luzes MUST NOT ser confundidas com os avisos de espera e erro, nem piscar mais de 3 vezes por segundo.
- **FR-012**: A arte MUST seguir o estilo de pixel art minimalista aprovado, sem imagens externas.

**Configurações**

- **FR-013**: A tela de configurações MUST ter a opção "Cenário", com o cenário em vigor selecionado e acesso pelo teclado.
- **FR-014**: A escolha MUST valer imediatamente, sem botão de confirmação, como a do idioma.
- **FR-015**: O escritório aberto MUST mudar sem reiniciar, sem animar a entrada ou a saída dos agentes.
- **FR-016**: A escolha MUST ser mantida entre execuções e preservar o idioma escolhido, e vice-versa.
- **FR-017**: Sem escolha, ou com um valor desconhecido, MUST valer o escritório comum.
- **FR-018**: Os nomes dos cenários e da opção MUST estar em todos os idiomas do programa.

### Key Entities

- **Cenário**: decoração do escritório, com nome em cada idioma e partes fixas e animadas.
- **Preferências**: escolhas do usuário; passam a incluir o cenário, além do idioma.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: O usuário troca o cenário em menos de 30 segundos a partir da janela aberta.
- **SC-002**: A troca aparece no escritório aberto em até 2 segundos.
- **SC-003**: Em 100% das situações comparadas, o escritório comum fica idêntico ao da versão anterior.
- **SC-004**: Em 100% dos tamanhos de 9 a 100 lugares, o pisca-pisca cobre toda a largura e nenhum enfeite encobre personagem, móvel de trabalho ou etiqueta.
- **SC-005**: O cenário escolhido é mantido em 100% das reaberturas do programa.
- **SC-006**: Com o cenário de Natal, a fluidez é a mesma do escritório comum.

## Assumptions

- "Outras opções" são, nesta etapa, o escritório comum e o Natal; novos cenários poderão ser incluídos depois.
- O cenário de Natal não é ativado sozinho pela data: o escritório comum é o padrão, e o usuário escolhe.
- Restrição do usuário para o desenvolvimento: cada cenário deve ter a sua própria classe.
- Os personagens não ganham roupas ou gorros de Natal; só o gato pode ter gorro.
- Os objetos atuais da parede podem dar lugar a enfeites no cenário de Natal; servidores e quadro permanecem.
- Quem caminha por trás da fileira passa na frente das árvores.
- Esta funcionalidade parte das animações de entrada e saída (010), ainda não mescladas.
- Antes do desenvolvimento, uma imagem do cenário de Natal será apresentada para aprovação, como nas mudanças visuais anteriores.
