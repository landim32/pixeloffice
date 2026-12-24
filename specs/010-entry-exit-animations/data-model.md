# Data Model: Animações de entrada e saída

## Pessoa na cena

| Campo | Regra |
|---|---|
| Agente | último dado conhecido |
| Fileira e coluna | do lugar atribuído; quem sai mantém as suas |
| Lado | esquerda se a coluna está na metade esquerda ou no meio; senão, direita |
| Distância | em lugares, até a cadeira; 0 = na cadeira. Só o agente principal caminha |
| Sentado | de 0 (em pé ou sob a mesa) a 1 (sentado) |
| Saindo | inverte o sentido do movimento |

```text
principal: fora ──caminha──► na cadeira ──senta (0,4 s)──► sentado
subagente: sob a mesa ──sobe (0,6 s)──► sentado
saída: o mesmo caminho, no sentido inverso; no fim, a pessoa deixa a cena
```

- Só senta ou sobe se ninguém mais estiver na cadeira.
- Nome, etiqueta, monitor, gato e servidores consideram só quem está totalmente sentado.
- Se o escritório encolher e levar alguém sentado para a cadeira de quem ainda está saindo, quem sai some na hora.
