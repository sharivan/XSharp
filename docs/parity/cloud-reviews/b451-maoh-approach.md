# B451. A porta de Maoh na Intro Stage de X3

## Volta pelo último checkpoint

A [aproximação de referência](b362-maoh-room.md) começa pelo
checkpoint 2. As visitas abaixo são da CPU de X3 USA, contadas a
partir do fim de READY. O [teste de entrada](../../../tools/parity/test_x3_maoh_spawn.py)
acompanha a descida e a primeira leitura do piso. O valor de X é 6528
durante toda a descida.

| Visita | Y de X | Contador da descida | Ação e passo | Imagem |
| ---: | ---: | ---: | :--- | ---: |
| 11 | 680 | 2 | `$22/02` | 60 |
| 12 | 688 | 1 | `$22/02` | 60 |
| 13 | 687 | 0 | `$22/02` | 60 |
| 14 | 687 | 0 | `$22/04` | 61 |

Na visita 13, `$04:9216` decrementa o contador e o piso passa
a participar da colisão. A correção de um pixel coloca X em 687.
Somente na visita 14 a rotina passa por `$04:9222`. As imagens da
aterrissagem são 61, 61, 66, 65, 64, 63, 62 e 0. Mantendo Direita,
a primeira mudança de X ocorre na visita 25.

Na [fase empacotada](../../../XSharp.Tests/X3OpeningReturnTests.cs),
a posição já era corrigida, mas a velocidade vertical chegava a zero
sem a chamada de aterrissagem. O contato anterior permanecia falso.
X ficava em `Spawn` mesmo após 1.500 atualizações. A correção registra
o contato ao final da física de X3 e o consome na visita seguinte.
A proteção cobre os dois modos de alocação, a troca de animação e o
início da caminhada. Os controles de X1 e X2 são independentes.
