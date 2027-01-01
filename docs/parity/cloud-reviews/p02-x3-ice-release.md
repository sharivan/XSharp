# P02 · Separação do gelo, subtanque e salto com dash

Em 01/01/2027 a medição de Frost Shield avançou de
[5.419 visitas](p02-x3-ice-floor.md#próxima-prova-de-cpu) para 5.473
das 5.481 visitas ordinárias. CPU e CX4 conferiram em todas as 5.473.
O DMA conferiu em 5.451 com amostra anterior consecutiva. Restam
8 sem estimativa. O teste usa entradas e resultados da gravação
como evidência. O motor decide pelas condições dos atores.

## Retirada de cada posição

A primeira regressão falhou em 3275. A fase 0A/00 espera enquanto
há fragmentos. O custo de cada posição ocupada é 220 ciclos.
Quando o contador em $0A82 chega a zero, $01:BD2A avança para
0A/01 com 258 ciclos e conserva a posição. Só na atualização
seguinte $01:BD36 desconta uma unidade tanto de $1F35 como de
$0A55 e chama $02:D933. Essa última etapa custa 538 ciclos.

| Visitas | Registros retirados |
| --- | --- |
| 3275–3276 e 5056–5057 | Escudo em $10D8 e gelo em $1118 |
| 3643–3644, 4192–4193 e 5462–5463 | Escudo em $10D8 |

## Separação do gelo e coleta de vida

Em 3166 e 4976 o último decremento do escudo em $01:BC07 inicia
quatro buscas de fragmentos antes de $01:BD43 reservar $1118.
O temporizador volta a 180. A segunda posição recebe o gelo ainda
na mesma passagem. Os ciclos da coluna do gelo incluem a instalação
da animação e o teste de visibilidade.

| Visita | Rotina inicial | Posições de efeitos já usadas | Escudo | Gelo | Imagem de X |
| --- | --- | ---: | ---: | ---: | ---: |
| 3166 | 06/04 | 9 | 15.670 | 5.064 | 59 |
| 4976 | 02/04 | 2 | 10.544 | 5.146 | 50 |

O ensaio isolado restabelece os índices de oito bits entre os
despachos. Sem esse passo, o LDX em $01:BAC8 lê um byte adicional
e superestima o início do gelo em oito ciclos. A regressão também
inverte a direção de X nas duas poses. Ainda falta testar a
separação sem espaço para o segundo projétil.

O outro bloqueio em 3166 era a coleta de vida com o medidor cheio.
A primeira reserva passou de $8D a $8E ao receber o item grande no
ar. O custo de 3.586 ciclos exclui os serviços de movimento,
colisão e visibilidade. Em 847 o item pequeno no piso levou a
reserva de $80 a $81 e consumiu 3.166 ciclos. Ambos passam direto
para 04/06. O crédito de duas unidades continua com a espera de
quatro visitas. Em 3167 e 4151, a expiração da pose de tiro custa
1.614 ciclos adicionais para restaurar as imagens 56 e 27 antes de
descontar um tempo da animação.

## Salto com dash

A regressão seguinte falhou em 80. Quando o jogador aperta os dois
botões juntos, $04:8A29 instala a primeira imagem do dash e só então
inicia o salto. Até $8A5D são 3.750 ciclos. A velocidade vertical
continua em 1.363 e a horizontal fica zerada por uma visita. X parado
chega a $04:A952 em 52 ciclos a partir de $A93F. A partir da caminhada
são 116. Cobertura em 80, 3535 e 3536. O ensaio de controles também
verifica a ausência de movimento horizontal nesse primeiro passo.

Em 4089 e 5340, X se eleva sem direção pressionada. Cada uma das
duas consultas de direção custa 330 ciclos. Ao retomar a direção em
4094, a velocidade horizontal armazenada ainda é 376. O relógio usa
a velocidade preservada pelo jogador, inclusive nos saltos de dash
que preservam 885.

## Fim da patrulha de Crablaster

A regressão falhou primeiro em 1394. Nessa visita e em 2097,
$07:B924 lê o sétimo passo em +$39 e inverte a direção. O inimigo
zera os passos, prepara a primeira salva e mantém a posição. São
770 ciclos de controle, sem consultar o piso nem a passagem à frente.
Em 3694 e 4758 o teste de câmera em $07:B71E desvia para $B753
antes de avançar a animação. Dos 752 ciclos, 294 pertencem à consulta
da janela e 458 ao inimigo. Os testes cobrem as duas direções.

## Seleção pelas teclas laterais

A primeira ausência foi em 90. A rotina $04:804B escolhe a arma
antes de $804E testar a mira e o Tornado Fang. O inventário tem
Frost Shield e Tornado Fang, este adquirido e sem energia. A busca
descendente ignora $14 e $12. Os ciclos de seleção incluem a
preparação da lista. A transferência só acontece na próxima passagem.

| Visitas | Seleção | Ciclos de seleção | Testes seguintes |
| --- | --- | ---: | ---: |
| 90 e 1219 | Buster para Fang | 25.990 | 530 |
| 112 e 1255 | Fang para Frost Shield | 22.120 | 438 |
| 996 | Frost Shield para Fang com carga | 19.104 | 848 |
| 997 | Ambos os botões, retorno ao Buster | 12.546 | 438 |

O ensaio sem a melhoria de braços em 997 reduz a seleção para 12.484.
Em 1219 o Buster ainda guardava o segundo tiro. O primeiro cálculo
excedeu o valor de referência em 6.190 ciclos. A limpeza em $B045
zera +$5B antes de $AF13 quando a troca ocorre sem carga. O cálculo
corrigido confere em todas as seis visitas. Outros inventários,
mudanças de nível de carga e trocas com a arma ativa ficam fora
deste ensaio.

## Fim do escudo comum no piso

A regressão falhou em 1928. Em 1928, 2417 e 2612 o escudo entra
em 02/0A com o temporizador já zerado. $01:A8FA faz as quatro buscas
de fragmentos e passa para 0A/0A antes de testar piso ou câmera.
O primeiro cálculo ficou 40 ciclos abaixo do esperado. Com os dois
primeiros espaços de efeitos ocupados, o despacho custa 9.520 ciclos.
Com a lista cheia são 31.084. O ensaio inclui endereços alinhados
e também o caso em que só cabem três dos quatro fragmentos.
O contador em +$3B que indica impacto prévio continua em dois,
independentemente da contagem global de fragmentos em $0A82.

## Tentativa de tiro no dash

A regressão falhou primeiro em 3265. Com as duas posições ocupadas,
$04:A34A rejeita o terceiro projétil. Com só o escudo aguardando os
fragmentos em 3611, $04:A361 ainda consulta +$7D. Em ambos os casos
a pose do dash avança normalmente. Entre $8A60 e $8A6F são 114 ciclos
sem apertar o botão, 530 com duas posições e 764 com uma. O acréscimo
de 46 ciclos na consulta de estoque em $AE38 é separado.

## Início do dash aéreo

A regressão de 4099 e 5360 cobre o disparo em curso com e sem direção
pressionada. A velocidade horizontal passa a ±885 e a vertical a −64
na pose 57. Os ensaios de CPU cobrem os dois sentidos. A entrada em
$04:A994 até $8210 custa 23.572 ciclos para a esquerda e 23.484 para
a direita, incluindo seis leituras nas laterais e duas nos cantos.
De $8AB6 a $8244 são mais 5.158 ou 5.114 ciclos, respectivamente.

## Dois envios na criação do escudo

O teste falhou em 3508. A criação modifica $1F35 durante a varredura.
$01:BAC8 roda antes e depois dos inimigos. A segunda passagem já
encontra a posição da arma e a partícula de carga já saiu. Os dois
envios contam para o CX4. O custo adicional de percorrer a lista e
chamar o controlador é 5.412 ciclos, além do corpo da segunda chamada.

| Visitas | Movimento | Primeira chamada | Segunda chamada |
| --- | --- | ---: | ---: |
| 2760 e 5294 | Salto e caminhada | 7.660 | 2.742 |
| 3508 e 4573 | Dash e fim do dash | 7.674 | 2.756 |
| 3819 | Caminhada com carga 8 | 7.692 | 2.774 |

De $04:AB6A a $820A são 7.816 ciclos com carga 10 e 7.764 com
carga 8. A chamada de $A32F até a volta de $A3ED custa 7.316. A
primeira estimativa contou o despacho indexado de $8241 duas vezes,
acrescentando 62 ciclos. Conferir a quantidade de registros do CX4
ainda deixa em aberto a [ordem por peça](p02-x3-frost-live-order.md)
e quantas vezes o renderizador de XSharp desenha o escudo.

## Earth Commander e o fim dos arcos

Em 1843 o tiro de Crablaster em $1418 sai em $04:F207 por 532 ciclos.
O primeiro teste falhou porque a reserva do arco na mesma posição
só aceitava outro arco como ocupante anterior. Em 2033 e 2058
o projétil comum de Frost Shield usa $B9F4 (14 × 7), tanto no voo como
na corrida. Confirmar o sinal da velocidade após a aceleração e testar
a sobreposição nos dois eixos antes de registrar a derrota.

Em 2059, depois da derrota, os dois arcos comuns custam 1.744 ciclos
cada e os dois giratórios, 1.780 cada. Em 4465 o último passo da
corrida ainda permite a salva. Em 4466 a saída 04/02 pede só a explosão,
por 2.394 ciclos com a lista vazia, 2.742 com dois lugares ocupados e
8.824 com a lista cheia. Em 4486 o último decremento dos dois arcos
comuns coincide com a retirada do dono e custa 1.816 ciclos por arco.

## Interceptações, recuo e retomada no salto

A seleção seguinte falhou em 4045 e depois em 2974. A correção usa
o estado do jogador no começo da visita e a posição do projétil no
fim de sua própria atualização.

* Em 2974 o arco giratório perde o dono em 04/00. Ainda muda de
  direção e é projetado por 1.912 ciclos, sem passar pela janela.
  O escudo o intercepta em $1418.
* Em 3137 o tiro de Crablaster em $1418 já avançou de 96 para 95
  e entrou na lista do CX4 antes da interceptação. O teste considera
  esse envio sem contar o tiro entre os atores vivos ao fim do quadro.
* Em 3212 o contato com o piso em +$5E faz $04:86D3 zerar +$2F,
  +$1C e +$1D. São 152 ciclos a partir de $86CD até $86D9, contra
  68 sem o contato. O recuo preserva a velocidade horizontal de −138
  e a gravidade deixa −64 na vertical. Manter o alcance anterior na
  consulta do terreno acrescentava 18 ciclos.
* Em 4045 a recuperação de vida termina com o salto já solto.
  $04:8215 restaura a ação 6 por 564 ciclos. $8467 reinstala a
  sequência de subida e $84DA a substitui pela de queda. Retirar
  a primeira dessas operações reduzia o cálculo em 3.208 ciclos.
  O ensaio isolado varia a pausa e verifica pose 34 e velocidade −64
  nos dois casos.

## Próximas medições

As oito visitas abaixo ficaram pendentes às 15h UTC e foram
[medidas no lote seguinte](p02-x3-recoil-budget.md). Os custos
da coluna final cobrem somente o trecho entre $04:8241 e $8244,
incluindo a chamada indexada. Reproduzir a partir da memória anterior
com os controles da visita atual. Manter separados o teste de contato,
o pedido de ação, a proteção, a animação e o desenho.

| Visita | Evento | Ciclos |
| --- | --- | ---: |
| 3182 | Contato com o corpo de Earth Commander durante a subida | 3.812 |
| 3183 | Pedido de recuo por dois pontos de dano | 3.850 |
| 3213 | Fim do recuo em solo, sem avançar a pose | 1.384 |
| 3214 | Retorno ao repouso durante a proteção | 3.492 |
| 3560 | Tiro de Crablaster durante a queda | 3.472 |
| 3561 | Pedido de recuo por três pontos e quebra do escudo | 3.850 |
| 3591 | Fim do recuo no ar | 2.356 |
| 3609 | Dash a partir do início da caminhada | 5.984 |

Em 3182 e 3560 o dano já altera a vida. O pedido $8E só muda a ação
na visita seguinte. Em 3213 e 3591 a proteção começa em 60. A saída
de $04:868D custa 1.118 ciclos em solo ou 2.090 no ar. Os testes de
`test_x3_frost_player_recoil` já conferem as escritas e os limites de
proteção. A medição seguinte inclui essas rotas no cálculo completo de XSharp.

## Validação do lote de 01/01 às 15h UTC

A execução Release no Linux passou em 9.953 dos 9.954 testes selecionados.
A teoria omitida foi `X1PenguinGraphicsFollowsTheOtherRoutes`. Faltam as
duas capturas históricas de X1 com os hashes de `X1StageGraphicsTests`.
A seleção incluiu o ensaio de CPU de Frost Shield, as oito rotas de
[Fishern em Bubble Crab](b453-fishern-reef.md) e a comparação de imagem
nos 917 quadros de Begin with Neons e nos 797 de Burner em X2.
Uma seleção adicional de 138 testes de Earth Commander, Crablaster,
proteção, recuo, dash e gelo passou por inteiro. Há sobreposição entre
as duas seleções. Passaram também 302 testes de CPU, fases e
infraestrutura em Python 3.14.

Uma execução adicional de `PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState`
gerou um traço novo, fora do repositório. Em todos os 5.516 estados,
incluindo a abertura, as 21 esperas e as oito visitas da tabela, o teste
`ObservedMovement.test_health` compara posição e velocidade nos dois eixos,
vida e tempo de invencibilidade. Os seis valores conferem em todos os
estados. Para evitar arredondamento, a comparação expande as coordenadas
e velocidades da referência para 16.16. A velocidade vertical troca
de sinal. A conferência do jogador independe da estimativa de ciclos.
O teste também exige as transições de controle em 12 pontos, incluindo
os dois pedidos de recuo, a pose 51 com quatro contagens nas pontas
do recuo e o braço ainda ativo no segundo caso. As nove verificações
do último comando abaixo usam a reprodução e as capturas privadas.

A prova das listas confere 123.419 pares com ocorrência única. Para os
dez pares restantes, o teste confirma a ordem em relação às duas
ocorrências, sem escolher uma delas. Isso ainda deixa a composição
visual e os demais campos da cena fora do resultado de paridade integral.

### Como repetir

Use a [exportação do relógio](p02-x3-clock-fork.md) e o
[procedimento para gravar a lógica](p02-x3-live-actors.md). Aponte
`XSHARP_TEST_X3_FROST_TRACE` para o novo arquivo privado de saída.
Confirme a presença dos testes na execução. Não registre uma reprodução
parcial em `verified-movies.json`.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3EarthCommanderClockTests|FullyQualifiedName~X3HorizontalAirDashClockTests|FullyQualifiedName~X3Frost'
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_action_work \
  test_x3_commander_break test_x3_crablaster_work test_x3_earth_arc_work \
  test_x3_frost_burst_work test_x3_frost_player_recoil test_x3_frost_submission_order
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_frost_live_order \
  test_x3_spawn_and_pickup_actions.ObservedMovement.test_health \
  test_x3_arm_repeat_pose.ArmRepeatPose.test_the_grounded_first_shot_matches_on_frost \
  test_x3_horizontal_air_spark.HorizontalAirSpark.test_both_frost_air_dashes_preserve_their_slots \
  test_x3_arm_orb_order.ArmOrbOrder.test_frost_matches_the_whole_first_orbit_and_its_retirement
```
