# Data Model: Modo Teste

## AgentSimulation

| Campo | Regra |
|---|---|
| Agentes | na ordem de entrada; no máximo 100 |
| Meta | quantidade desejada; sobe até 25, ou até principais + 3 se for maior |
| Snapshot | mesmo `OfficeSnapshot` dos agentes reais, com lugares do `SeatMap` |

"Adicionar" aumenta a meta em 1; "Remover" iguala a meta à quantidade restante.

## Agente simulado

Chave, principal (nulo se ele próprio for um), projeto, nome da sessão, tipo, personagem, ação, momento da
próxima mudança e passos restantes da tarefa.

## Ações

```text
início ──► Planejando | Lendo ──► qualquer ação de trabalho ◄──► ...
Editando | Executando ──► Erro ──► trabalho
trabalho (só principal) ──► Esperando permissão | resposta ──► trabalho
fim da tarefa: subagente ──► sai
               principal sem subagentes ──► Ocioso ──► (Dormindo) ──► início
               principal com subagentes ──► trabalho, sem iniciar outros
```

Ações de trabalho: Lendo, Planejando, Editando, Executando, Trabalhando.
