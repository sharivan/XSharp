# P02 · Frost Shield, contato e saída do recuo

Em 01/01/2027, a partir de `b130233e3`, as [oito visitas restantes](p02-x3-ice-release.md#próximas-medições)
passaram a ter estimativa completa. O teste `X3StageClockEvidenceTests`
exige uma projeção por visita e rejeita registros ausentes ou excedentes.
Entre 13 e 5514 são 5.481 visitas e 21 esperas. Conferem os ciclos da
CPU até a entrega ao CX4, o número de registros, o trabalho do CX4,
a direção e o temporizador do comando de dash. A conta inicial de
DMA compara as 5.459 visitas com amostra imediatamente anterior.

## Contato em 3182 e 3560

O corpo de Earth Commander ($BCD3) tira dois pontos durante a subida.
O tiro de Crablaster ($D1F9) tira três na queda. Em $04:CD74 o jogo
já escreve a proteção do contato e o pedido de recuo. A vida muda
nessa varredura, mas a ação de X só muda na seguinte.

| Visita | Par de colisão | Restante até $CE3B | Total a partir de $CB46 |
| --- | ---: | ---: | ---: |
| 3182 | 3.136 | 2.130 | 5.266 |
| 3560 | 3.082 | 2.130 | 5.212 |

O cálculo já reservava 254 ciclos para o caminho sem dano. A diferença
fora do par é de 1.876. As três tentativas seguintes de contato em 3560
usam a saída curta em $CB59. O teste de CPU acompanha a ordem dos pares,
o resultado do contato e os ciclos de cada trecho.

Em 3183 e 3561, $04:8215 consome o pedido $8E em 564 ciclos, contra
22 sem pedido. A chamada indexada em $8241 até $8244 custa 3.850,
incluindo os 62 de entrada e a instalação da animação. A velocidade
armazenada passa a (−138, 512) na convenção nativa. A posição permanece
igual e a imagem 51 começa com quatro contagens. Cada peça de armadura
gasta 716 ciclos. Em 3561 a atualização posterior da arma também
precisa acompanhar a quebra do escudo.

## Proteção em 3213, 3214 e 3591

O primeiro ensaio subestimou a saída no chão em 204 ciclos e
superestimou a aérea em 140. O trecho de $04:8613 a $868D custa
204 nos dois casos. A partir de $868D são 1.118 no chão e 2.090 no
ar. Ambos iniciam 60 contagens de proteção sem deslocamento nem avanço
da animação. No ar, $B8F4 instala diretamente a imagem 25 com quatro
contagens. Não há chamada a $A680. Cada peça de armadura consome 544
ciclos, uma redução conjunta de 344. A queda prossegue em 3592.

Em 3213 fica a imagem 51 com quatro contagens. Só em 3214 aparecem
a imagem 0 com 80 contagens e a proteção em 59, que oculta X nessa
visita. Mesmo com esquerda pressionada, o início da caminhada espera
até 3215.

## Dash em 3609

Na passagem de `PRE_WALK` para `PRE_DASH` com o escudo pendente,
$04:A941 executa seis consultas laterais em $CA52 e duas de canto
em $C9E3. Descontando terreno e paleta, a preparação custa 4.012,
6.680 e 4.076 ciclos para as ações 00, 02 e 04. A orientação inicial
à esquerda acrescenta 24. O acréscimo de 2.604 sobre a caminhada
regular pertence à ação 02. Os ensaios variam a ação e a direção.
Na ação 02, a chamada de $8241 a $8244 custa 5.984 à direita e 6.042
à esquerda. A imagem muda de 81 para 54 e o módulo da velocidade
horizontal de 256 para 885.

## Última visita e DMA

O primeiro teste estendido falhou em 5515. O relógio só publicava
a medição ao aceitar uma nova entrada. `FinishX3Task` encerra a medição
uma vez após a última entrada, sem consumir um novo controle, avançar
o jogo ou prever outra interrupção. A CPU de referência até a entrega
ao CX4 gasta 78.108 ciclos nessa visita. As três entradas custam 3.164
ciclos no dispositivo. O teste exige que a posição da gravação continue
em 5515 e que uma segunda chamada não produza outro registro.

O último retorno da pausa em `pause.jsonl` transfere apenas 544 bytes
de OAM. Não há transferência de pose em 13. As 21 interrupções com
ocupação em `visits.jsonl` passam por $22E0 sem transferir dados.
O próximo retorno normal usa a lista $A4 da tarefa concluída.
O teste deriva o próximo número de visita dessas interrupções e
compara os comprimentos em $0503, com passo de oito bytes. Quatro
listas que atravessam uma espera são não vazias, com 1.024 bytes em
735, 1.248 em 758, 896 em 802 e 1.056 em 2918. Não se aceita pular
outra amostra nem preencher a espera com nova varredura.

As 5.482 medições agora incluem CPU, CX4, quantidade de registros,
DMA de poses, direção e temporizador do comando. A seleção ampliada
passou nos 377 testes. Uma nova gravação da lógica sem assistência
passou nos nove testes de reprodução, incluindo os seis campos de X
nos 5.516 estados.

## Registros do CX4

O total de ciclos não distingue todas as imagens nem todos os
deslocamentos de um pixel. A nova verificação exige os 45.173 registros
das 5.482 visitas, inclusive as repetições. Ela compara o grupo gráfico,
os sete bits de imagem que indexam o diretório, os dois bits de espelhamento
e a altura Y absoluta de cada registro. Ordena as duas coleções dentro
de cada visita só para comparar o conteúdo. A ordem de empacotamento
é uma prova separada. A opção `TraceSprites` fica desligada no jogo.

A primeira divergência apareceu em 326. Das 350 diferenças, 347 eram
itens de vida. O relógio usava a imagem de queda para todas as poses
porque têm o mesmo número de componentes. A sequência em repouso
começa depois da primeira contagem de pouso. Nas oito posições, o
item pequeno usa 7, 8, 8, 9, 9, 8, 8, 7 e o grande usa 3, 4, 4, 5, 5, 4,
4, 3. A queda usa 6 e 2, respectivamente. A animação corrente distingue
esses casos inclusive na coleta, quando o contador de apoio pode passar
diretamente a −4.

As outras três diferenças foram na [saída da pausa de vida](p02-x3-health-pause.md#durante-a-pausa).
O ensaio `test_recovery_exit_checks_then_reanchors_the_rotor_before_packing`
observa o endereço $1318 na varredura de visibilidade e no empacotador.
O rotor de Earth Commander entra na lista com a altura anterior.
$07:9BE3 copia a posição do corpo antes da leitura para o CX4.

| Visita | Y em $02:D636 | Y em $03:8F70 |
| --- | ---: | ---: |
| 358 | 1.077 | 1.078 |
| 3971 | 1.064 | 1.063 |
| 4368 | 1.075 | 1.074 |

Depois de separar as duas leituras, conferiram todos os registros de
tempo, incluindo as duas ocorrências da imagem 41 na criação do escudo.
A seleção Release passou nos 377 testes e a bateria Python passou nos
305. Essas correções se limitam à projeção do relógio.

## Fila de objetos vivos

A ordem de atualização não é a ordem do desenho. O teste adicional
lê a fila de sprites antes de abrir a referência, retira sprites marcados
para remoção e aplica a mesma visibilidade intermitente de `Sprite.Render`.
Compara os endereços da frente para trás com os seis grupos da CPU.
Os 276 registros de efeito $32, em 48 visitas, são leitores lógicos do
histórico das esferas. Cada endereço e seletor é comparado com a lista
desses leitores. Eles não têm sprite próprio no motor.

Após separar os leitores e aplicar a visibilidade, 132 visitas diferiam.

* **120 na proteção de X.** O relógio já previa a fase da CPU, mas
  a intermitência genérica de XSharp começava um quadro cedo. $04:81EC
  testa a paridade antes de descontar um em $81F4. A saída em $8696
  instala 60 depois desse teste. As visitas 3213 e 3591 precisam ser
  visíveis. Nas seguintes, a contagem restante ímpar indica invisibilidade.
  Os testes em solo e no ar falharam primeiro na saída. Agora cada teste
  confere as 62 visitas desde a saída até uma visita além da proteção.
  A mudança se restringe ao recuo de X3. Os efeitos comuns mantêm a fase.
* **Seis no Earth Commander.** O golpe fatal no corpo em 2033, 2058,
  2973 e 3191 ou no rotor em 2043 e 4375 mantém a reserva até os
  fragmentos, mas desvia antes da submissão. O ensaio de CPU confere
  a rotina 04/00 e a ausência do endereço no empacotador. Em 4465
  o prazo da corrida termina sem zerar a vida. Ocultar também esse caso
  quebrou a comparação, por isso o teste exige o último desenho.
* **Seis com diferença entre registros e objetos vivos.** Em 2760, 3508,
  3819, 4573 e 5294 há dois registros adjacentes do mesmo objeto $10D8
  com grupo gráfico $10 e imagem 41. Em 3137 a faísca $1418 do
  Crablaster, grupo $20 e imagem 11, já entrou na lista quando o
  escudo a intercepta. O teste exige explicitamente esses seis casos,
  confere os registros de tempo com todas as cópias e verifica a
  ordem das identidades vivas sem criar outro objeto para a repetição.

As 5.482 filas de objetos vivos conferem. O teste compara ainda a
fila e os leitores com o estado anterior em cada uma das 21 esperas.
A [comparação de vídeo posterior](p02-x3-frost-video.md) identifica os
dois desenhos do escudo, a faísca liberada e os rastros na imagem exibida.
Com os rastros ativos, a nova contagem inclui mais 1.993 pares.

## Como conferir

Use a [exportação de CPU](p02-x3-clock-fork.md) e a
[gravação sem assistência](p02-x3-ice-release.md#como-repetir).
A primeira seleção Release passou nos 360 casos e os testes focados
em Python 3.14 passaram nos 59 casos. Para repetir a parte central
com as referências privadas configuradas, execute

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3TaskClockCaptureTests|FullyQualifiedName~X3RecoilBlink|FullyQualifiedName~X1RecoilBlink'
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_action_work test_x3_frost_player_recoil test_x3_frost_submission_order
```

A nova execução em Python 3.14 passou nos 307 testes e a reprodução
sem assistência passou nas nove verificações. A [prova de ordem](p02-x3-frost-live-order.md)
continua distinta da composição dos pixels e da paridade da cena inteira.
