# P02 · Formação do Frost Shield, repouso e transferências

Em 01/01/2027, a reprodução sem esperas injetadas manteve as 21 esperas
em 5.516 exibições. Das 5.481 visitas com entrada de jogador na
[exportação da CPU](p02-x3-clock-fork.md), 4.860 coincidem em ciclos da
CPU, ciclos do CX4 e quantidade de registros. As 621 restantes ainda
não têm cálculo completo. O ponto anterior, após os
[contatos verticais](p02-x3-vertical-response.md), era 4.543.

## Como reproduzir

A partir da raiz do XSharp, use o ambiente indicado na
[retomada](RETOMADA.md) com `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES`,
`XSHARP_TEST_MOVIES` e `XSHARP_TEST_X3_CLOCK`. O teste do relógio
reproduz a gravação inteira antes de abrir a referência. Confira se
nenhum teste foi ignorado por falta de fonte.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3CatfishSpriteRowsTests|FullyQualifiedName~X3PlayerIdleClockTests'
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_idle \
  test_x3_frost_ice_pass test_x3_player_action_work
```

## O que mudou

* **Repouso, mais 123 visitas.** O teste falhava em 3598. Enquanto a
  rotina 10 aguarda os fragmentos, o valor de +$7D pode ser um ou dois.
  $04:AB6A impede outra carga, mas +$50 já vale 255. A rotina $04:A617
  continua a animação neutra. Com ou sem o botão de tiro, o controle
  isolado mediu 2.498 ciclos de preparação e 994 de repouso.
* **Formação, mais 194 visitas.** Faltava 2774 e a tabela de recorte
  declarava zero dos oito componentes da imagem 41. $01:BB81 testa a
  marca depois do avanço. Na troca 44 para 50, duas chamadas a $04:BCA2
  cercam a instalação do novo roteiro. Na fase 2, $01:BBDB testa a marca
  anterior. Ao passar para a fase 4, o temporizador continua em 360 e a
  primeira busca de projéteis fica para a visita seguinte. O controle
  isolado percorre 43 visitas em cada direção. A primeira projeção
  cobrou duas vezes a extensão de sinal dos dois deslocamentos do canhão.
  A diferença de 36 ciclos em 2761 desapareceu ao separar $01:8C24 do
  custo do chamador. A comparação de recorte inclui as imagens 41–44
  e 50–53, 352 posições verticais e as quatro combinações de espelhamento.
* **DMA.** O NMI consome a lista produzida na visita anterior. Uma troca
  de arma solicita gráficos antes da pose do jogador. O disparo comum
  solicita os seus depois. A nova asserção falhou em 91 com zero de
  1.792 bytes. As outras diferenças estavam em 113, 1220, 1256, 1298 e
  4215. Aplicar a mesma regra ao retorno ao Buster acrescentou 1.312
  bytes indevidos em 998. A [troca com os dois botões](p02-frost-stock.md)
  passa por $04:B024 e pula a chamada a $00:872F em $04:B061.
  As listas de $06:97AD e $05:E485 têm verificação independente
  de cada tamanho de pacote. O teste compara a soma de bytes apenas
  quando há uma visita imediatamente anterior na exportação. São 4.840
  comparações. As outras 20 visitas calculadas não oferecem esse par.

| Visita | CPU | CX4 | Registros | Bytes consumidos da lista anterior |
| ---: | ---: | ---: | ---: | ---: |
| 2761 | 99.990 | 3.932 | 5 | 1.504 |
| 2766 | 156.284 | 4.353 | 5 | 2.208 |
| 2771 | 155.752 | 4.035 | 5 | 64 |
| 2803 | 96.794 | 3.443 | 4 | 320 |
| 3605 | 126.572 | 7.379 | 9 | 0 |
| 4984 | 130.702 | 6.514 | 7 | 0 |

## Controle de Catfish

Na retomada de 01/01, o link da abertura de Catfish apontava para um
diretório temporário ausente. O teste de movimento e o teste de troca
de cena falharam ao abrir a gravação. A coleta local de
`Catfish Stage (begin)` com BSNES foi refeita pelo adaptador Linux de
`linux_x3_task_clock`. Foram validados 1.355 estados, incluindo o inicial,
e 29 janelas. Houve um aviso de hash do Waterbox e duas ocorrências
de X11 BadMatch. A referência de memória conferiu com o índice.
Verifique os destinos dos links antes da próxima execução de
`X3CatfishStageTaskTests` e `X3CatfishClimbTaskTests`. Os arquivos da
captura permanecem privados. A conferência local por `load_scene`
também validou os estados de Frost Shield (5.516), da subida para
a armadura (1.364), do trecho dos neons até o coração (702) e do
coração (482). Isso verifica as fontes de teste.

A bateria compartilhada de X1, X2 e X3 passou nos 731 testes .NET,
sem casos ignorados. Os 87 controles Python passaram, incluindo a execução contínua de
`test_x3_frost_switches.Replay`. Para repetir a bateria completa, acrescente
ao comando Python acima os módulos abaixo.

```text
test_x3_frost_scan test_x3_frost_object_uploads test_x3_frost_switches
test_x3_frost_shield_defeat test_x3_frost_animation_loops test_x3_frost_windup
test_x3_frost_launch_boxes test_x3_frost_fragment_camera test_cloud_resume
test_native_contact_followup
```

## Próximo diagnóstico

Examinar o retorno de `EligibleAir` para X parado com disparos já ativos
a partir de 1128 e as mudanças de caminhada para repouso em 286 e 322.
A varredura que cria o escudo ainda está aberta. Preservar as duas
chamadas originais de desenho e conferir a multiplicidade gerenciada
nos [cinco inícios](p02-x3-frost-live-order.md). O cálculo de DMA na
visita seguinte não demonstra a ordem dos desenhos nem o custo inteiro
da criação. A gravação continua parcial e fora do catálogo de paridade
integral.
