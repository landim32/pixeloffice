# Research: Modo Teste

## Parar de ler os agentes reais

- **Decision**: encerrar o `AgentMonitor` ao iniciar o teste e criar outro ao parar.
- **Rationale**: encerra também a consulta em curso e garante que nada anterior ao teste reapareça.
- **Alternatives considered**: pausar o monitor (novo estado entre threads); só esconder o resultado (continuaria consultando).

## Onde a simulação roda

- **Decision**: no `Update` do jogo, a cada meio segundo; cliques no menu agem na hora.
- **Rationale**: menu e jogo usam a mesma thread, então não há concorrência a proteger.
- **Alternatives considered**: tarefa em segundo plano, como o monitor (exigiria sincronização sem ganho).

## Crescimento com subagentes terminando

- **Decision**: uma meta de quantidade sobe 1 a cada 5 a 8 s, até 25. Abaixo da meta, entra um agente a cada 1 a 3 s. Um subagente só termina quando a meta está atendida.
- **Rationale**: a quantidade fica no máximo 2 abaixo da meta, e a meta sobe ao menos 3 em 30 s; o crescimento do FR-011 é garantido, não provável.
- **Alternatives considered**: sortear entradas e saídas de forma independente (poderia diminuir).

## Principais e subagentes

- **Decision**: entra um principal quando eles são até 1/4 do total; senão, um subagente. Um principal que terminou a sua parte não inicia mais subagentes e fica ocioso quando os atuais saem.
- **Rationale**: chega a 25 com cerca de 7 principais e 18 subagentes, e todos passam por ocioso e dormindo.

## Aviso de que os agentes são simulados

- **Decision**: título da janela, "PixelOffice – Modo Teste", além dos projetos com prefixo `demo-`.
- **Rationale**: não cobre a cena.
