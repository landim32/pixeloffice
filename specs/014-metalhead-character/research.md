# Research: Personagem Metaleiro

## Bater cabeça

- **Decision**: a classe base desenha a cabeça de quem se move por um método que o personagem pode trocar; o ritmo vem do quadro da animação, e não da distância.
- **Rationale**: um só ponto atende à caminhada, ao ato de sentar e ao subagente.
- **Alternatives considered**: usar o passo da caminhada (para ao sentar e não existe no subagente).

## Colocar o fone uma vez

- **Decision**: a coreografia conta o tempo de cada pessoa sentada no estado atual e a pintura o repassa ao personagem.
- **Rationale**: ela já guarda cada pessoa entre os quadros; a pintura é recriada quando o escritório cresce e repetiria o gesto.
- **Alternatives considered**: guardar a hora da mudança no agente (levaria animação para o Core).

## Guitarra e monitor

- **Decision**: o personagem informa o deslocamento do próprio monitor; guitarra e faíscas são desenhadas com a pose.
- **Rationale**: nada fica guardado, então o monitor volta inteiro assim que o erro acaba.

## Efeitos

- **Decision**: "ZZZ" e gotas de susto passam para um único método, que o Papai Noel e o Metaleiro trocam.
- **Rationale**: a pintura deixa de conhecer cada efeito.
