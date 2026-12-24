# Feature Specification: Gato Animado

**Feature Branch**: `017-animated-cat`
**Created**: 2026-12-24
**Status**: Draft
**Input**: User description: "O gato deve ser animado: pode ficar dormindo parte do tempo, mas não apenas em um lugar; deve ficar passeando pelo escritório, em cima das mesas; deve incluir uma animação em todos os personagens fazendo carinho no gato; apenas os personagens ociosos ou dormindo farão carinho nele; pode ter uma animação em que se assusta e corre quando ocorre um erro; pode pular entre as linhas de mesas e entre as mesas da mesma linha; deve se mover de forma lenta, a menos na hora em que foge"

## User Scenarios & Testing *(mandatory)*

Nesta especificação, **fileira** é uma linha de mesas; **pessoa parada** é o personagem de um agente
ocioso ou dormindo.

### User Story 1 - Ver o gato passear pelas mesas (Priority: P1)

O gato, hoje parado sobre o gabinete no canto, passa a andar devagar por cima das mesas, pulando de uma
para outra na mesma fileira e de uma fileira para a outra.

**Why this priority**: É o centro do pedido, e os outros comportamentos dependem dele.

**Independent Test**: Observar o escritório por alguns minutos, sem erros, e acompanhar o caminho do gato.

**Acceptance Scenarios**:

1. **Given** o gato acordado, **When** passeia, **Then** anda devagar sobre o tampo das mesas, com as patas em movimento, virado para o lado em que vai.
2. **Given** o gato na ponta de uma mesa, **When** segue para a mesa ao lado, **Then** pula o vão entre elas.
3. **Given** o gato em uma fileira, **When** decide mudar, **Then** pula para a fileira logo acima ou logo abaixo e cai sobre uma mesa.
4. **Given** o gato em qualquer ponto do passeio, **When** o usuário observa, **Then** ele nunca flutua, atravessa um vão andando nem some de um lugar e aparece em outro.

---

### User Story 2 - Ver o gato dormir em lugares diferentes (Priority: P1)

De tempos em tempos, o gato se deita e dorme um pouco onde estiver: sobre uma mesa ou sobre o gabinete
no canto. Depois acorda e volta a passear.

**Why this priority**: Foi pedido e dá ritmo à cena, que não fica em movimento o tempo todo.

**Independent Test**: Observar o escritório por 10 minutos e anotar onde o gato dormiu.

**Acceptance Scenarios**:

1. **Given** o gato passeando, **When** chega a hora de descansar, **Then** ele se deita, enrola-se e dorme.
2. **Given** o gato que acordou, **When** volta a dormir, **Then** escolhe um lugar diferente do anterior.
3. **Given** o gato dormindo, **When** algum agente passa a aguardar o usuário, **Then** ele acorda e não volta a dormir enquanto houver alguém aguardando.

---

### User Story 3 - Ver os personagens fazerem carinho no gato (Priority: P1)

Quando o gato para na mesa de uma pessoa parada, ela faz carinho nele. O gato aproveita e depois segue
o passeio.

**Why this priority**: Une o gato aos personagens e foi pedido para todos eles.

**Independent Test**: Deixar um agente ocioso e outro dormindo e esperar o gato passar por eles.

**Acceptance Scenarios**:

1. **Given** uma pessoa ociosa ou dormindo, **When** o gato para na mesa dela, **Then** ela estende a mão e passa pelas costas do gato algumas vezes, e o gato fecha os olhos.
2. **Given** uma pessoa dormindo, **When** o gato para na mesa dela, **Then** ela faz carinho sonolenta, de olhos fechados, e continua dormindo depois.
3. **Given** uma pessoa trabalhando, com erro ou aguardando o usuário, **When** o gato passa pela mesa dela, **Then** ela mantém a pose e não faz carinho.
4. **Given** um carinho em andamento, **When** o agente volta a trabalhar, **Then** a pessoa assume a pose de trabalho na hora, e o gato segue o passeio.
5. **Given** qualquer um dos doze personagens, em qualquer visual, **When** está parado e recebe o gato, **Then** faz o carinho com a própria aparência.

---

### User Story 4 - Ver o gato fugir quando ocorre um erro (Priority: P2)

Quando um agente dá erro, o gato leva um susto e foge correndo para longe dele.

**Why this priority**: Destaca o erro na cena com humor, mas o escritório já funciona sem isso.

**Independent Test**: Provocar um erro em um agente com o gato por perto e, depois, longe.

**Acceptance Scenarios**:

1. **Given** o gato passeando, parado, recebendo carinho ou dormindo, **When** um agente passa a ter erro, **Then** ele salta de susto, arregala os olhos, arrepia-se aos poucos, do rabo às costas, treme e corre para longe daquele agente.
2. **Given** o gato fugindo, **When** passa por vãos e fileiras, **Then** pula do mesmo jeito que no passeio, só que rápido.
3. **Given** o gato que terminou de fugir, **When** se acalma, **Then** volta a andar devagar, mesmo que o erro continue.

### Edge Cases

- **Vários erros ao mesmo tempo ou em seguida**: o gato foge uma vez só; um erro novo durante a fuga não o faz recomeçar.
- **Erro que já existia quando o programa abriu**: não assusta o gato.
- **Erro que continua**: o gato pode passar por aquela mesa, mas não dorme nela.
- **Escritório sem ninguém**: o gato passeia e dorme sobre as mesas vazias.
- **Escritório que cresce ou diminui com o gato no caminho**: ele continua sobre uma mesa existente, sem ficar no ar nem fora da cena.
- **Agente que sai durante o carinho**: a saída acontece normalmente, e o gato segue o passeio.
- **Alguém entrando ou saindo de um lugar em que o gato está**: ninguém para nem desvia.
- **Personagens com sono próprio**: o Papai Noel para de rir, o Metaleiro continua de fone e o Combatente não se assusta com a faca enquanto fazem carinho.
- **Troca de personagem durante o carinho**: o carinho continua com o novo personagem.
- **Cenário de Natal**: o gato usa o gorro em todos os movimentos.
- **Consulta aos agentes indisponível**: o gato continua passeando e dormindo.

## Requirements *(mandatory)*

### Functional Requirements

**Passeio**

- **FR-001**: O gato MUST passear sobre o tampo das mesas de todo o escritório, incluindo o gabinete do canto, e não só em uma parte dele.
- **FR-002**: MUST pular os vãos entre mesas da mesma fileira e pular entre fileiras vizinhas, sempre caindo sobre uma mesa ou sobre o gabinete. MUST NOT pular duas fileiras em seguida: entre uma troca de fileira e outra, anda pela mesa ou para; em uma fuga, troca de fileira no máximo uma vez.
- **FR-003**: No passeio, MUST levar pelo menos 4 segundos para atravessar uma mesa.
- **FR-004**: O caminho MUST variar, sem repetir sempre a mesma sequência de mesas.
- **FR-005**: O gato MUST ser sempre um só e aparecer inteiro na cena.

**Sono**

- **FR-006**: MUST dormir de 25% a 60% do tempo em um escritório calmo, em cochilos de 20 a 60 segundos.
- **FR-007**: MUST NOT dormir duas vezes seguidas no mesmo lugar.
- **FR-008**: MUST acordar e ficar acordado enquanto algum agente aguardar o usuário.

**Carinho**

- **FR-009**: Ao passar pela mesa de uma pessoa parada, o gato MUST poder parar ali para receber carinho, de 3 a 8 segundos.
- **FR-010**: Todos os personagens MUST ter a animação de carinho, com a própria aparência, nos três visuais.
- **FR-011**: Só pessoas ociosas ou dormindo MUST fazer carinho; quem está em qualquer outro estado MUST manter a pose.
- **FR-012**: Durante o carinho, a etiqueta MUST continuar mostrando o estado real, e "ZZZ", "HO HO HO", notas e passatempos MUST parar; ao fim, a pessoa MUST voltar ao que fazia.
- **FR-013**: Se a pessoa deixar de estar parada, o carinho MUST terminar imediatamente.

**Fuga**

- **FR-014**: Quando um agente passa a ter erro, o gato MUST se assustar e correr para longe dele em até 1 segundo, mesmo que estivesse dormindo.
- **FR-015**: Na fuga, MUST se mover pelo menos 4 vezes mais rápido que no passeio e terminar a pelo menos 2 mesas de distância do erro, ou no ponto mais distante possível.
- **FR-016**: A fuga MUST durar no máximo 5 segundos; depois, MUST voltar ao ritmo lento.
- **FR-017**: MUST fugir uma vez por ocorrência de erro, e não enquanto o erro durar.

**Geral**

- **FR-018**: O gato MUST NOT encobrir etiquetas de estado, nomes de projeto nem de sessão, e MUST NOT impedir que se reconheça a pose de quem trabalha.
- **FR-019**: O movimento MUST ser contínuo, sem saltos de posição, em todos os tamanhos de escritório, cenários e modos (janela, proteção de tela e Modo Teste).
- **FR-020**: O gato MUST manter a aparência aprovada, com o gorro no cenário de Natal.
- **FR-021**: Fora do carinho, os personagens MUST continuar idênticos aos atuais.
- **FR-022**: O sistema MUST NOT emitir som nem gravar dados sobre o gato.

### Key Entities

- **Gato**: posição no escritório, lado em que está virado e atividade (passeando, pulando, dormindo, recebendo carinho ou fugindo). Existe só enquanto o programa está aberto.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em 10 minutos de observação de um escritório calmo de nove lugares, o gato passa por todas as fileiras e dorme em pelo menos três lugares diferentes.
- **SC-002**: Em 10 minutos com pelo menos uma pessoa parada, o usuário vê pelo menos um carinho.
- **SC-003**: Em 100% dos erros novos com o gato fora de uma fuga, ele começa a correr em até 1 segundo.
- **SC-004**: Em 100% dos carinhos observados, a pessoa está ociosa ou dormindo.
- **SC-005**: Em nenhum momento o gato aparece no ar fora de um pulo, fora da cena ou em dois lugares.
- **SC-006**: Em 100% da observação, etiquetas e nomes continuam legíveis.
- **SC-007**: O uso de processador fica no máximo 1 ponto percentual acima do da versão anterior, com as mesmas sessões.

## Assumptions

- O gabinete no canto continua na cena e é um dos lugares em que o gato pode ficar.
- A regra atual de o gato acordar quando alguém aguarda o usuário é mantida, porque chama a atenção para o aviso; o que muda é que, acordado, ele passeia.
- "Fazer carinho" depende do acaso do passeio: nem toda pessoa parada recebe o gato a cada passagem.
- O gato passa na frente das pessoas e dos monitores, e pode cobrir parte da tela do monitor por instantes.
- O gato só foge de erros; tiros e golpes de guitarra não têm reação própria, porque acontecem durante o erro.
- Só há um gato, sem opção para desligá-lo ou configurá-lo.
- A regra do projeto que descreve o gato precisará de emenda no planejamento.
- Antes do desenvolvimento, uma imagem das poses e uma prévia animada serão apresentadas para aprovação, como nas mudanças visuais anteriores.
