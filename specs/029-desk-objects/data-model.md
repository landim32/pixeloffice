# Data Model: Objetos em cima das mesas

## Objeto de mesa (`DeskObject`)

`Glass`, `FlowerGlass`, `PictureFrame`, `RubberDuck`, `Mug`, `Cactus`, `Books`, `Cube`

## Arrumação (`DeskObjects`, só em memória)

| Item | Regra |
|---|---|
| Chave | fileira e coluna |
| Valor | um objeto ou nenhum |
| 9 mesas iniciais | de 4 a 6 objetos, todos diferentes |
| Cada anel seguinte | de 40% a 70% das mesas novas |
| Vizinhança | sem repetir nas oito mesas em volta |

Uma mesa sorteada não muda mais. A arrumação é descartada ao fechar o programa.
