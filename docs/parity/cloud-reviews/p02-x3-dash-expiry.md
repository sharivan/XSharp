# P02 · Saídas do dash no solo em X3

Em 01/01/2027, o cálculo de custo em Frost Shield passou de
[5.307](p02-x3-landing.md) para 5.320 das 5.481 visitas ordinárias.
Conferem a CPU, o CX4 e os registros projetados. A comparação de DMA
com a visita anterior cobre 5.299 casos. As 21 esperas permanecem
nas 5.516 exibições. Esses testes medem o custo de execução. A
verificação integral do filme continua pendente.

## Como repetir

Configure a ROM local de X3 USA e `XSHARP_TEST_X3_CLOCK` conforme
a [retomada](RETOMADA.md) e a [exportação de referência](p02-x3-clock-fork.md).
Na raiz do XSharp, rode os testes com os dados privados fora do Git.
Confira se o teste de evidência foi executado.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_action_work
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3GroundDash|FullyQualifiedName~X3Frost'
```

## Resultados

As falhas de cobertura apareceram primeiro em 359, 526 e 3255.
Os índices identificam casos de teste. O motor usa o estado do
jogador e o comando recebido para distinguir os três caminhos.

* Em 359 a CPU mediu 175.042 ciclos após a pausa de vida. O caminho
  pela direção contrária em $04:B583 economiza 24 ciclos, inclusive
  quando o botão é solto. A estimativa anterior era de 175.066.
* Em 526 a 529, 3295, 3734 a 3736 e 4513, os testes cobrem o dash
  sem direção, a inversão e a recuperação com o botão pressionado.
  Sem direção, a velocidade se mantém e a animação avança. Na
  inversão não há passo nem avanço da animação.
* Em 3255, 3294 e 4512, $04:8AA1 ainda move X antes de $8AA4
  decrementar o contador em +$52 de zero para 255. O retorno em
  $8AA6 dispensa o avanço da animação e solicita a ação $20.
  A CPU isolada confirmou 1.188 ciclos mais o efeito de poeira e
  mais 20 à esquerda. A integração horizontal custa separadamente
  374 ciclos à direita ou 380 à esquerda.

## Início da pausa de vida

O teste isolado de CPU cobriu a entrada na pausa durante caminhada,
salto e dash, além da continuação. Com +$A3 em $98, a seleção de
$04:8215 até $823C custa 564 ciclos, limpa o pedido e instala a
ação $18. Na visita seguinte custa 22. Nos quatro casos a chamada
a $04:9364 custa 42 ciclos, sem alterar posição horizontal, velocidade
ou temporizador da imagem. Este controle ainda não calcula o custo dos
outros atores durante a pausa.

Passaram os 84 testes Python do [grupo de Catfish](p02-x3-landing.md#como-repetir)
e os 1.060 testes .NET de regressão selecionados para X1, X2 e X3.

## Pendências observadas ao fechar este lote

A [medição seguinte](p02-x3-health-pause.md) já inclui o item 1 e
o contato com o teto em 4985–4989. A [retomada](RETOMADA.md) indica
as prioridades atuais.

1. Das 161 visitas pendentes, 37 entram em `game.Freezing`. Estude
   349–357, 763–767, 3962–3970, 4035–4043 e 4363–4367. Na primeira
   visita de cada grupo a ação anterior ainda é dash, salto ou
   caminhada. Depois aparece $18. Em 353 e 357 o byte de vida em
   $09FF tem o bit alto ligado por uma visita. Separe o custo da
   coleta, da pausa e do retorno em 358, 768, 3971, 4044 e 4368.
   Preserve as comparações já disponíveis após o retorno.
2. Confira as quedas em 499 e 500 e a saída da borda em 916–918
   e 2718–2720. Evite extrapolar o passo em terreno plano.
3. Faltam as solicitações do braço em 1120–1127, o terreno em
   4985–4996, o impacto e os fragmentos em 5032 e 5033 e a
   [ordem do escudo carregado](p02-x3-frost-live-order.md).
