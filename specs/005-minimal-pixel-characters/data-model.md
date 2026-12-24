# Data Model

## Agent (alterado)

| Campo | Tipo | Regra |
|---|---|---|
| `Character` | `int` | 0 a 8; definido pelo `SeatMap`, único entre os agentes visíveis |

Regras do `SeatMap`: quem continua visível mantém lugar e personagem; quem chega recebe o personagem
preferido pela sua chave ou, se ocupado, o próximo livre. Há tantos personagens quanto lugares.

## Character (classe base)

Aparência: mapa da cabeça, cores de pele, cabelo e camisa, manga curta ou longa, posição da boca.
Comportamento próprio: detalhe da roupa e passatempo. Não conhece lugar nem agente.

| Pose | Estados |
|---|---|
| Digitando | Editing, Running, Working |
| Lendo | Reading |
| Planejando | Planning |
| Erro | Error |
| Esperando o usuário | WaitingPermission, WaitingAnswer |
| Ocioso (própria) | Idle |
| Dormindo | Sleeping |
