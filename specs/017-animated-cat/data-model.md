# Data Model: Gato Animado

| Dado | Regra |
|---|---|
| Lugar | fileira, coluna e distância na mesa; sempre sobre uma mesa ou em um pulo |
| Atividade | sentado, andando, pulando, dormindo, recebendo carinho ou assustado |
| Fugindo | multiplica a velocidade; termina ao chegar ao destino |
| Erros já vistos | agentes com erro na leitura anterior; só um erro novo assusta |

| De | Para | Quando |
|---|---|---|
| qualquer uma | assustado, depois fuga | um agente passa a ter erro e o gato não está fugindo |
| dormindo | sentado | acaba o cochilo ou alguém passa a aguardar |
| recebendo carinho | andando | acaba o tempo ou a pessoa deixa de estar parada |
| sentado | andando | acaba a pausa |

Nada é gravado.
