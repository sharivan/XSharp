# P02 · Disparo do braço de X3 em repouso

Em 01/01/2027, a gravação Frost Shield passou de
[4.860 visitas calculadas](p02-x3-formation.md) para 4.938 de 5.481.
As 78 novas visitas, de 1128 a 1205, coincidem com a referência em
ciclos da CPU, ciclos do CX4 e número de registros. Há 4.918 comparações
de bytes de DMA com uma visita anterior disponível. As 21 esperas em
5.516 exibições continuam ocorrendo sem injeção. Ainda faltam 543
visitas ordinárias. O ensaio mede o trabalho de cada tarefa e não
certifica a equivalência de todos os estados da gravação.

## Reprodução

Use a raiz do XSharp e as variáveis da [retomada](RETOMADA.md),
incluindo `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_MOVIES`,
`XSHARP_TEST_X3_CAPTURES` e `XSHARP_TEST_X3_CLOCK`. A
[exportação do relógio](p02-x3-clock-fork.md) fica fora do Git.
Verifique o total de testes ignorados.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3CatfishSpriteRowsTests|FullyQualifiedName~X3CatfishClimbTaskTests|FullyQualifiedName~X3ArmOrb|FullyQualifiedName~X3PlayerIdleClockTests'
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_climb_orbit_clock \
  test_x3_player_idle test_x3_arm_orb_order.ArmOrbOrder.test_the_core_skips_packing_while_each_orbiter_moves_between_both_lists
```

## O que a CPU mostrou

* O primeiro teste falhou em 1138. O núcleo não tem desenho próprio,
  mas conserva o resultado da janela para o próximo despacho. $01:C1CD
  troca a aceleração de 8 para 64 no último decremento. O deslocamento
  usa o valor inteiro antes de limitar a velocidade a 1.280 em módulo.
  Em $01:C1E2 e $01:C1F3, a igualdade com o limite tem custo diferente
  à esquerda e à direita. O controle varia direção, velocidade e timer.
* O teste seguinte falhou em 1172. Até a liberação do slot, a varredura
  de colisão ainda lê +$30. Descontar o slot como vazio perdia 54 ciclos.
  A rotina $01:C38E grava uma marca de fim por esfera. Os seis leitores
  de $01:8756 chegam a ela em momentos distintos entre 1175 e 1178.
  Para medir isso, o teste da CPU começa no disparo em 1127 e preserva
  as páginas de histórico da WRAM alta durante as interrupções. A última
  esfera é liberada em 1205.
* O recuo do intervalo até 1128 expôs as duas leituras iniciais da
  posição vazia $7F00 e as duas células finais de imagem 85. $04:93FC
  custa 1.448 ciclos ao mudar de célula, 874 ao mantê-la e 926 ao
  terminar. A instrução em $04:8241 fica com o chamador e custa 62.
  $04:82D0 reinstala a postura neutra e a armadura na visita seguinte.
  Os recortes do corpo e dos dois seguidores nas poses 84 e 85 têm
  verificação independente nas 352 alturas e quatro orientações.
* O teste de DMA acusou zero em vez de 512 bytes em 1128. Em $01:C2ED
  só a variante 1 solicita a imagem 7 da tabela $05:DCF0 para o grupo.
  A visita 1127 ainda não tem custo completo, mas já produz os dois
  pacotes de 256 bytes. A segunda célula com a mesma imagem do jogador
  em 1135 consome o passo de animação sem pedir nova transferência.

| Visita | CPU | CX4 | Registros | Bytes da lista anterior |
| ---: | ---: | ---: | ---: | ---: |
| 1128 | 122.086 | 5.894 | 7 | 512 |
| 1129 | 127.978 | 6.419 | 10 | 1.024 |
| 1135 | 129.360 | 6.944 | 13 | 0 |
| 1136 | 121.626 | 6.944 | 13 | 0 |
| 1137 | 137.054 | 7.152 | 13 | 0 |
| 1138 | 122.500 | 7.152 | 13 | 1.056 |
| 1172 | 112.080 | 6.808 | 11 | 0 |
| 1175 | 102.434 | 6.111 | 7 | 0 |
| 1178 | 86.656 | 5.586 | 4 | 0 |
| 1205 | 90.412 | 5.586 | 4 | 0 |

## Regressões do lote

Passaram 806 testes .NET e 95 em Python 3.14, sem casos ignorados. A
bateria inclui os controles de X1, a leitura de vídeo com bancos do
jogador de X2 em [Neons e Burner](p01-x2-moth-heart-video.md) e a
subida de Catfish em X3. O conjunto Python amplia o da [formação do
escudo](p02-x3-formation.md) com os seis casos de
`test_x3_climb_orbit_clock` e os dois controles de CPU de
`test_x3_arm_orb_order.ArmOrbOrder` que independem de um registro do
motor. A conferência dos índices de pesquisa também passou.

## Próxima comparação

Há 32 saídas da caminhada para o repouso sem orçamento. Em 286 e 322
a CPU entra em $04:83E3 e retorna em 888 ciclos, mantendo velocidade,
pose e temporizador. Em 287 e 323, $04:82C7 custa 3.430 à direita e
3.462 à esquerda. Conferir também a postura armada na visita 176 e a
retomada em 326. Ainda estão em aberto a preparação e a criação das
esferas em 1120–1127 e as duas submissões na criação do escudo.
Ao ampliar o cálculo, preservar as três interrupções já conferidas
na [subida de Catfish](p04-x3-catfish-climb-orbit.md).
