# Research: Animações de entrada e saída

## Onde guardar quem está saindo

- **Decision**: na camada visual, comparando retratos sucessivos.
- **Rationale**: o `Core` continua dizendo só o que é verdade agora; histórico, lugares e Modo Teste não mudam.
- **Alternatives considered**: manter o agente no `SeatMap` até o fim da saída (misturaria animação com detecção e atrasaria o encolhimento).

## Posição durante a caminhada

- **Decision**: distância até a cadeira medida em lugares, a 1 lugar por segundo.
- **Rationale**: vale para qualquer tamanho de escritório; expandir no meio do caminho não reinicia nada, e inverter o sentido dá a saída antecipada sem saltos.
- **Alternatives considered**: posição em pixels (teria de ser convertida a cada mudança de tamanho).

## Fluidez

- **Decision**: 12 pinturas por segundo enquanto há movimento; 6 com todos sentados, como hoje.
- **Rationale**: a 6 por segundo, a caminhada saltaria 8 pixels por quadro.

## Virar para o lado em que anda

- **Decision**: desenhar a pessoa em uma imagem auxiliar e copiá-la espelhada, cortada no tampo quando preciso.
- **Rationale**: as cabeças olham para a direita; espelhar preserva os nove personagens sem desenhos novos.

## Troca de origem

- **Decision**: ao iniciar ou parar o teste, a cena esquece quem estava nela. Retrato sem dados também limpa a cena, e o primeiro com dados mostra todos sentados.
