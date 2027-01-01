# P02 · Disparo comum de gelo e anel do Crablaster em X3

Em 01/01/2027 a comparação de Frost Shield passou das
[5.105 visitas anteriores](p02-x3-walk-recovery.md) para 5.190 de 5.481
com ciclos da CPU, quantidade de registros e ciclos do CX4 iguais aos
da referência. Os bytes de DMA conferem nas 5.169 visitas com a anterior
disponível. Faltam 291 visitas ordinárias. As 21 esperas nas 5.516
exibições continuam a ocorrer sem alteração do controle gravado. A
comparação é parcial e não certifica o filme.

## Repetir no Cloud

Use a ROM X3 USA e as variáveis da [retomada](RETOMADA.md), incluindo
`XSHARP_TEST_MOVIES`, `XSHARP_TEST_X3_CAPTURES` e
`XSHARP_TEST_X3_CLOCK` para a [exportação independente](p02-x3-clock-fork.md).
Na raiz do XSharp, confira que nenhum teste foi ignorado.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_action_work \
  test_x3_frost_windup test_x3_crablaster_work test_x3_crablaster_drill \
  test_x3_crablaster_stride test_x3_crablaster_charged
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3CatfishSpriteRowsTests|FullyQualifiedName~X3Crablaster|FullyQualifiedName~X3Frost'
```

A bateria de regressão passou com 897 testes .NET em Release e 133
em Python 3.14. O filtro .NET inclui os dois percursos de P01 com
bancos do jogador e o teste das esperas de P02. Após acrescentar os
controles da patrulha e da saída, os 55 testes Python do comando
acima também passaram. A última execução de 147 testes .NET com
o filtro ampliado para `Crablaster` confirmou os novos limites. Há
sobreposição entre essas execuções.

## Seis disparos

* O primeiro teste de integração falhou em 168. $04:A407..A4C9 reserva o
  primeiro endereço da arma e instala a pose de tiro antes do avanço
  comum. A preparação com o primeiro toque custa 3.262 ciclos sem a
  paleta. A ação de repouso consome 7.114 ou 7.152 conforme +$4F. No
  primeiro retorno do dash há duas instalações da animação. O teste de
  +$55 em $04:A511 acrescenta 94 ciclos e leva a ação a 9.332.
* A primeira projeção de 573 ficou 2.268 ciclos abaixo da CPU. $01:A6B6
  lê o terreno na saída do canhão, com deslocamento (0, 0). A confirmação
  usa a pilha e o controle da cena. O teste da rotina isolada já excluía
  essa consulta do subtotal do projétil.
* Em 168, 1295 e 4212 o primeiro pedido gráfico é $66. Em 573, 1925 e
  2134 os gráficos já estão carregados. Nas duas últimas visitas há
  outro tiro ativo em $1118. O endereço $10D8 continua livre para o
  lançamento. Os seis casos estão no teste de igualdade da CPU.

## Carapaça, anel e saída da câmera

* A primeira execução não calculava 5058. A comparação de recorte
  encontrou 18 peças na imagem 1 da folha $20, onde o motor estimava
  zero. Os dez quadros acrescentados incluem também os fragmentos 13 a
  16, a caminhada 21 a 23 e o anel 30 e 31. O teste compara as quatro
  orientações em cada origem vertical de −64 a 287.
* O corpo com pouca vida continua consultando armas até a reserva de
  5066. $07:B989 procura o primeiro endereço livre e $07:B85A desativa
  a consulta. A partir daí a comparação do corpo com X continua. O anel
  é inicializado em 5067 e aparece em 5068. $04:F143 compara +$38 com
  o estado anterior do corpo, antes do turno do inimigo. A mudança em
  5096 custa 24 ciclos.
* O anel tem seu próprio descritor $D203. Em 5071, $04:F17A suprime o
  desenho e reinicia a animação. O bit de contato permanece ativo na
  próxima visita. A supressão pelo relógio difere do recorte espacial.
* O teste de saída falhou primeiro em 5120. O corpo passa à rotina
  04/02 quando sai da janela. Em 5121 o anel vê essa rotina e adia a
  própria remoção. O corpo libera o vínculo de cenário na mesma visita.
  O anel só libera seu endereço em 5122. São 78 novos cálculos entre
  o impacto e a saída. O mesmo caminho de liberação do corpo também
  cobre 4759, com a carapaça intacta e 12 pontos de vida. Em 4758
  a rotina já era 04/02. Essa retirada não inicia uma explosão.

## Próximos controles

1. Medir a passagem direta de queda a caminhada em 105, 510, 882 e 931.
   Comparar a velocidade horizontal de 376 em módulo e a vertical zerada
   com a aterrissagem em 3023 e 3145 a 3148, que conserva a vertical
   até a entrada em repouso. Usar as duas direções na rotina da CPU.
2. Permanecem o impacto em 5032, a criação dos fragmentos em 5033,
   efeitos coexistentes em 5034 a 5039, a troca do escudo em 5056 e
   5057, as remoções em 5060 e 5108 e o marcador de 5112.
3. Manter separados a criação das esferas em 1127 e o
   [desenho duplo da variante carregada](p02-x3-frost-live-order.md).
   A nova medição do disparo comum não decide esses casos.
