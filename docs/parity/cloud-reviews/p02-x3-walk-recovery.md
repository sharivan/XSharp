# P02 · Caminhada, salto vertical e recuperação do dash em X3

Em 01/01/2027, Frost Shield passou de [4.938 visitas](p02-x3-idle-orbit.md)
para 5.105 de 5.481 com ciclos da CPU, registros de desenho e ciclos do
CX4 iguais à referência. Os bytes de DMA conferem em 5.084 visitas com
a anterior disponível. As 21 esperas em 5.516 exibições são geradas pelo
motor. Faltam 376 visitas ordinárias. A verificação do relógio é parcial
e não certifica o estado completo da gravação.

## Como conferir

Use as variáveis de [retomada](RETOMADA.md) para a ROM dos EUA, gravações,
capturas e [exportação da CPU](p02-x3-clock-fork.md). A partir da raiz do
XSharp, confira que não houve testes ignorados.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_action_work \
  test_x3_player_idle test_x3_player_taps test_x3_frost_windup \
  test_x3_frost_recovery_calls test_x3_recovery_sweep
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3JumpReleaseClockTests|FullyQualifiedName~X3PostDash|FullyQualifiedName~X3PlayerIdleClockTests|FullyQualifiedName~X3PlayerTapClockTests|FullyQualifiedName~X3CatfishClimbTaskTests'
```

## As 167 visitas adicionais

* **Parada e retomada (76).** Em 286 e 322, $04:83E3..8441 conserva a
  velocidade horizontal e grava dez em +$4F. Sem mover X nem avançar a
  animação, a parada custa 888 ciclos. Em 1281 e 4765, a parada já ocorre
  na primeira célula da caminhada. Instalar a pose e reassociar a armadura
  leva o custo a 3.724 para a direita ou 3.756 para a esquerda. Só na visita
  seguinte, como 287 e 323, $04:82D0 zera a velocidade. Em 326, 4074 e 4768,
  $04:8338 consulta o contador após decrementá-lo. Se ainda sobrar tempo, X
  volta à ação 4 sem avançar a animação. Se antes havia um só, o pedido
  segue pela ação 2 e custa 38 ciclos a mais que com o contador zerado.
* **Salto e preparação da caminhada (67).** Em 3060, X solta a direção
  mantendo o gelo. A subida vertical pode repetir a imagem 34. Em 3216
  a 3220, a imagem 81 já aparece com fragmentos ativos. Na passagem ao
  primeiro quadro de queda, $04:84A4 encurta o teste em 68 ciclos se a
  velocidade vertical já mudou de sinal. Em 89 e 3064, $04:84DA reinicia
  a célula e os seguidores mesmo quando a imagem se repete. $04:8508 volta
  a ler a direção. O controle da CPU varia também o botão de salto.
* **Fim do dash e transferências de gelo (24).** $04:8B30 preserva a
  velocidade sem deslocamento. Só o primeiro quadro instala a recuperação.
  As duas células usam a mesma imagem. Em 175 e 458 o tempo expira, em
  427 o direcional já pede caminhada. Em 169 e 170 também há pedidos
  gráficos pendentes. $01:A702 emite $64 e depois $62 por 1.868 e 1.892
  ciclos, limpando +$30 no último. Em 4214, começar a andar durante a
  carga deixou a medição em 201.600 contra 205.006 ciclos. O teste isolado
  confirmou que o toque no direcional ainda custa 3.406 ciclos nesse caso.

## Próximo teste

Medir o disparo comum em 168, 1295 e 4212, separando o desenho
inicial do primeiro envio gráfico. O [desenho duplo](p02-x3-frost-live-order.md)
foi medido na variante carregada em 2760, 3508, 3819, 4573 e 5294.
Em 5032 a 5125, isolar o Crablaster danificado em $07:B714..B9C4 e a
descarga presa ao corpo em $04:F154. Conferir a relação entre as páginas
$1358 e $0D58 antes de reutilizar o custo da faísca móvel. Manter o
reconhecimento por estado da máquina. Os índices acima só identificam os
casos de regressão.

A exportação da CPU mostra a vida em +$27 do Crablaster passar de 12
para $83 em 5032 e 3 em 5033. O anel de tipo 1 é reservado em 5066,
inicializado em 5067 e visível em 5068. Os sete controles de
`test_x3_crablaster_drill` e `test_x3_crablaster_stride` passam. O ensaio
com a broca isola a reação ao dano e o vínculo com o pai. Ainda é preciso
medir esses custos durante a gravação com gelo.

## Regressão de 01/01/2027

* **P02 e controles da trilogia.** Passaram 843 testes .NET em Release
  e 112 em Python 3.14, sem casos ignorados. Entre os controles estão
  a câmera de Catfish, o relógio, as transferências e a ordem de desenho.
* **P01.** A bateria acima comparou novamente [Neons e Burner](p01-x2-moth-heart-video.md)
  com os bancos do jogador, nas 917 e 797 exibições após o estado inicial.
  Passaram também 86 testes de `X2MothSlopeStartTests` e `X2SchedulerStartTests`,
  incluindo [Slope Jumps](../x2-moth-interrupt-boundary.md#slope-jumps-display-and-stage-palette-split)
  com as 569 imagens de referência, contando a inicial.
* **P03.** Passaram 11 testes .NET dos [cinco percursos de X1](x1-port-replay.md#reprodução),
  incluindo os nove BK2. A comparação da nova exportação com o relatório
  versionado confirmou 12.422 amostras e 71.099 ocupações identificadas.
  Os 73 controles de leitura e comparação passaram em Python 3.14, inclusive
  o de Zstandard que o Python 3.12 ignora.
