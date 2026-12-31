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

## A última porta e a apresentação

O [controle da CPU](../../../tools/parity/test_x3_maoh_approach.py) começa no
checkpoint 2 e usa Direita com sete pulsos de Pulo. O
[teste da fase](../../../XSharp.Tests/X3MaohDoorTests.cs) usa as mesmas
entradas a partir da segunda descida. O teste compara duas sequências
separadas de 1.032 pares de inteiros de 32 bits com sinal e em ordem
little endian. A primeira contém as duas coordenadas de X em subpixels
de 1/256. A segunda contém o canto superior esquerdo da câmera em pixels,
incluindo o tremor. Os dois modos de alocação passam de t3 a t1034.

* O marcador de tipo 2, ID 10 em hexadecimal, é admitido antes do fim da
  porta. Ele suspende o plano de Maoh para evitar que o escurecimento
  comece durante a passagem. A porta solta X em t487. O controle da cena
  assume a caminhada e X chega a 6912 + 32/256 em t647.
* Os sete trabalhos de carga recebem 11, 3, 9, 3, 8, 3 e 5 concessões.
  O primeiro avança durante a transição. O fundo troca em t620, fica
  pronto em t809 e o corpo começa a subir em t810. A câmera desce
  dois pixels nas visitas ímpares de t811 a t935. O primeiro ataque
  começa após a liberação do jogador em t1034.

## Saída do encontro

O [teste da luta](../../../XSharp.Tests/MaohStageTests.cs) usa a semente
5034 em hexadecimal ao fim do enchimento. A derrota entrega a cena ao
ator fixo na visita 894 após o último acerto. O
[controle do parceiro](../../../XSharp.Tests/X3MaohDepartureTests.cs)
verifica os dois lados e a falta de uma vaga para a janela.

O programa 3C chama `$03:AFBA`. A janela fica centrada em (128, 48)
e se expande até as meias dimensões (96, 32). Usar as dimensões de
`$02:FCB1` iniciava a impressão oito visitas antes e terminava o fechamento
oito visitas depois. Com Tiro pressionado, o programa começa na visita 122,
retorna na 355 e perde a indicação de texto ativo na 389. Zero prepara
a partida na 450 e se retira na 475, antes da passagem do jogador.
O pedido de vitória começa com 480 visitas. A primeira redução ocorre
na atualização seguinte.

As medições de CPU e de envio ao renderizador não cobrem a saída final do
dispositivo de vídeo. A semente do combate é uma condição do ensaio.
