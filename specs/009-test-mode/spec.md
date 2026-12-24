# Feature Specification: Modo Teste

**Feature Branch**: `009-test-mode`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "Crie uma opção no menu de "Modo Teste". O sistema para de pegar os agentes reais e cria uma simulação crescente de agentes. Sempre faz alguma ação nos agentes (respeitando um padrão lógico com alguma aleatoriedade). Os agentes vão iniciando subagentes e fechando, mas sempre de forma crescente. No menu deve ter opções de adicionar agente, remover agente, iniciar e parar o teste. Os agentes devem ficar iniciando e finalizando subagentes"

## Clarifications

### Session 2026-12-24

- Q: Até onde a quantidade de agentes deve crescer sozinha? → A: Até 25 (escritório de 5×5), ficando nessa faixa.
- Q: O que acontece ao parar o teste? → A: Os agentes simulados somem e o escritório volta a mostrar os reais.

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **agente principal** é o que representa uma sessão; **subagente** é o iniciado por
um agente principal; **total** é a soma dos dois.

### User Story 1 - Ver o escritório funcionando sem agentes reais (Priority: P1)

O usuário abre o menu "Modo Teste" e escolhe "Iniciar teste". Os agentes reais saem da cena e entram
agentes simulados, que trabalham, iniciam e finalizam subagentes, e aumentam em quantidade. Ao escolher
"Parar teste", o escritório volta a mostrar os agentes reais.

**Why this priority**: É o pedido principal: permite ver todas as ações, a expansão e a troca de agentes sem abrir muitas sessões do Claude Code.

**Independent Test**: Iniciar o teste, observar o escritório até chegar a 25 agentes, parar e conferir que só os agentes reais aparecem.

**Acceptance Scenarios**:

1. **Given** o escritório com agentes reais, **When** o usuário inicia o teste, **Then** os agentes reais saem da cena e aparece o primeiro agente simulado.
2. **Given** o teste em andamento, **When** o tempo passa, **Then** o total aumenta aos poucos até 25 e o escritório expande de 9 para 16 e 25 lugares.
3. **Given** o teste em andamento, **When** um subagente termina, **Then** ele sai da cena e outros entram, sem interromper o crescimento.
4. **Given** 25 agentes simulados, **When** o tempo passa, **Then** o total fica entre 20 e 25, com subagentes entrando e saindo.
5. **Given** o teste em andamento, **When** o usuário para o teste, **Then** todos os simulados saem e os agentes reais do momento aparecem.
6. **Given** um computador sem o Claude Code, **When** o usuário inicia o teste, **Then** a simulação funciona normalmente.

---

### User Story 2 - Ver ações que fazem sentido (Priority: P2)

Cada agente simulado muda de ação seguindo uma ordem plausível, com escolhas e durações variadas, para
que a cena pareça trabalho de verdade e não uma troca aleatória de poses.

**Why this priority**: Sem uma lógica, a simulação não serve para avaliar como o escritório se comporta no uso real.

**Independent Test**: Acompanhar um agente por vários ciclos e comparar a sequência de ações com as regras desta especificação; repetir o teste e ver uma sequência diferente.

**Acceptance Scenarios**:

1. **Given** um agente que acabou de receber uma tarefa, **When** ele começa, **Then** planeja ou lê antes de editar ou executar comandos.
2. **Given** um agente com erro, **When** o erro passa, **Then** ele volta a trabalhar.
3. **Given** um agente esperando permissão ou resposta, **When** a espera termina, **Then** ele volta a trabalhar.
4. **Given** um agente principal com subagentes ativos, **When** ele muda de ação, **Then** não fica ocioso nem dorme enquanto houver subagentes.
5. **Given** dois testes iniciados em momentos diferentes, **When** são comparados, **Then** a ordem e a duração das ações são diferentes.

---

### User Story 3 - Adicionar e remover agentes (Priority: P3)

Com o teste em andamento, o usuário usa "Adicionar agente" e "Remover agente" para mudar a quantidade na
hora, sem esperar o crescimento automático.

**Why this priority**: Dá controle para verificar um tamanho específico do escritório, mas a simulação já tem valor sem isso.

**Independent Test**: Com o teste em andamento, adicionar três agentes e remover um, conferindo a cena a cada clique.

**Acceptance Scenarios**:

1. **Given** o teste em andamento, **When** o usuário adiciona um agente, **Then** um novo agente principal entra na cena.
2. **Given** o teste em andamento, **When** o usuário remove um agente, **Then** o agente principal mais recente sai junto com seus subagentes.
3. **Given** 25 agentes simulados, **When** o usuário adiciona outro, **Then** ele entra e o escritório expande para 36 lugares.
4. **Given** o teste parado, **When** o usuário abre o menu, **Then** só "Iniciar teste" está disponível.

### Edge Cases

- **Remover o último agente**: o escritório fica vazio e o crescimento automático recomeça em seguida.
- **Remover durante o crescimento**: a remoção vale na hora; o crescimento automático continua a partir da nova quantidade.
- **Total acima de 25 por adição manual**: nada é removido à força; novos subagentes só entram para substituir os que terminam, até o total voltar a 25 ou menos.
- **100 agentes simulados**: "Adicionar agente" fica indisponível até o total diminuir.
- **Parar e iniciar de novo**: a simulação recomeça do primeiro agente.
- **Sessões reais abertas ou fechadas durante o teste**: não aparecem na cena; ao parar, vale a situação do momento.
- **Fechar o programa durante o teste**: na próxima abertura, o escritório mostra os agentes reais.
- **Troca de idioma ou abertura das configurações durante o teste**: o teste continua, com o menu no novo idioma.

## Requirements *(mandatory)*

### Functional Requirements

**Menu**

- **FR-001**: O modo janela MUST ter um menu "Modo Teste" com as opções "Iniciar teste", "Parar teste", "Adicionar agente" e "Remover agente".
- **FR-002**: Com o teste parado, só "Iniciar teste" MUST estar disponível. Com o teste em andamento, "Iniciar teste" MUST estar indisponível e as demais disponíveis, respeitados o FR-018 e a existência de um agente para remover.
- **FR-003**: Os textos MUST estar nos idiomas já oferecidos pelo programa.
- **FR-004**: Enquanto o teste estiver em andamento, a janela MUST indicar que os agentes exibidos são simulados.

**Agentes reais**

- **FR-005**: Durante o teste, o sistema MUST NOT consultar nem exibir os agentes reais.
- **FR-006**: Ao parar, o sistema MUST remover todos os simulados e voltar a mostrar os agentes reais do momento, sem exibir dados anteriores ao teste.
- **FR-007**: O teste MUST NOT iniciar, alterar ou encerrar sessões reais, nem depender do Claude Code instalado.
- **FR-008**: Agentes simulados MUST NOT entrar no histórico de agentes, e o teste MUST NOT alterar o histórico nem as preferências do usuário.

**Crescimento**

- **FR-009**: A simulação MUST começar com um agente principal e aumentar aos poucos, com agentes principais e subagentes, até o total de 25.
- **FR-010**: Agentes principais MUST ficar iniciando e finalizando subagentes durante todo o teste, inclusive depois de atingir 25.
- **FR-011**: Até o total chegar a 25, a quantidade no fim de qualquer intervalo de 30 segundos MUST ser maior que no início, exceto quando o usuário remover agentes.
- **FR-012**: Depois de atingir 25, o total MUST ficar entre 20 e 25, exceto quando o usuário adicionar ou remover agentes.
- **FR-013**: Só subagentes MUST terminar por conta própria; agentes principais saem apenas por remoção ou ao parar o teste.
- **FR-014**: Todo subagente MUST pertencer a um agente principal presente na cena e mostrar o mesmo projeto dele.

**Controle manual**

- **FR-015**: "Adicionar agente" MUST incluir um agente principal, mesmo que o total passe de 25.
- **FR-016**: "Remover agente" MUST retirar o agente principal mais recente e todos os seus subagentes.
- **FR-017**: Com o total em 25 ou mais, o crescimento automático MUST ficar suspenso; subagentes continuam sendo substituídos. Se restarem menos de 3 subagentes, a simulação MUST iniciar outros até chegar a 3, para que o FR-010 valha também com muitos agentes principais.
- **FR-018**: O total MUST NOT passar de 100.

**Ações**

- **FR-019**: Todo agente simulado MUST estar sempre em uma das ações já exibidas pelo escritório e mudar de ação periodicamente, com durações variadas.
- **FR-020**: Uma tarefa MUST começar por planejar ou ler e só depois editar, executar comandos ou trabalhar em geral.
- **FR-021**: Erro MUST ocorrer só depois de executar ou editar, e ser seguido de uma ação de trabalho.
- **FR-022**: Espera por permissão ou resposta MUST ocorrer só durante uma tarefa e ser seguida de uma ação de trabalho.
- **FR-023**: Só um agente principal que concluiu a tarefa e não tem subagentes MAY ficar ocioso; só um ocioso MAY dormir; depois disso, MUST começar outra tarefa.
- **FR-024**: Subagentes MUST NOT ficar ociosos nem dormir; ao concluir a tarefa, saem da cena.
- **FR-025**: A sequência e as durações MUST variar entre agentes e entre testes.
- **FR-026**: Os simulados MUST usar os nove personagens e as mesmas regras de lugar, expansão e etiquetas dos agentes reais, com nomes fictícios.

### Key Entities

- **Simulação**: teste em andamento ou parado, com seus agentes. Existe só enquanto o programa está aberto.
- **Agente simulado**: principal ou subagente, com projeto e nome fictícios, personagem e ação atual. O subagente pertence a um principal.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: O primeiro agente simulado aparece em até 1 segundo após "Iniciar teste", e nenhum agente real aparece durante o teste.
- **SC-002**: Sem intervenção, o total chega a 25 entre 2 e 4 minutos após o início.
- **SC-003**: Em 30 minutos de simulação sem intervenção, o crescimento segue o FR-011, o total fica entre 20 e 25 depois de atingir 25, e a cada minuto pelo menos um subagente entra e um sai após o segundo minuto.
- **SC-004**: Em 100% das mudanças de ação de um teste de 30 minutos, a sequência respeita os requisitos FR-020 a FR-024.
- **SC-005**: Todas as ações exibidas pelo escritório aparecem pelo menos uma vez em 10 minutos de teste.
- **SC-006**: O efeito de "Adicionar agente" e "Remover agente" aparece na cena em até 1 segundo.
- **SC-007**: Após "Parar teste", nenhum simulado permanece na cena e os agentes reais aparecem em até 5 segundos.
- **SC-008**: O histórico e as preferências ficam idênticos antes e depois de um teste.

## Assumptions

- O teste é acionado só pelo menu, que existe no modo janela. A proteção de tela e a miniatura do Windows não têm Modo Teste.
- O limite de 25 vale para o crescimento automático. O usuário pode passar dele com "Adicionar agente", até 100, maior quantidade já verificada no escritório.
- "Sempre crescente" se refere à tendência: o total pode cair por alguns segundos quando um subagente termina.
- "Adicionar agente" e "Remover agente" tratam de agentes principais; subagentes entram e saem por conta da simulação.
- Personagens escolhidos pelo usuário no histórico não se aplicam aos simulados.
- Depois de remover agentes, o escritório encolhe com a mesma espera de 30 segundos já existente.
- Velocidade e duração da simulação não são configuráveis.
