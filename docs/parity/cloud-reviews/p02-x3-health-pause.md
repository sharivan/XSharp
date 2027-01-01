# P02 · Recuperação de vida em Catfish

Em 01/01/2027, o teste de Frost Shield passou das
[5.320 visitas](p02-x3-dash-expiry.md) para 5.362 das 5.481 visitas
ordinárias. Os custos de CPU, de CX4 e as contagens de registros
conferem. Há 5.340 comparações de DMA. O teste continua verificando as
21 esperas em 5.516 exibições. A validação integral do filme permanece
pendente.

## Como repetir

Na raiz de XSharp, configure os dados locais indicados em
[RETOMADA](RETOMADA.md), incluindo a ROM X3 USA e a
[exportação de CPU](p02-x3-clock-fork.md) em `XSHARP_TEST_X3_CLOCK`.
Preserve no ambiente privado os controles e a memória da gravação.
Verifique se o teste de evidência participou da execução.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_action_work test_x3_health_item_work
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3PlayerTapClockTests|FullyQualifiedName~X3Recovery|FullyQualifiedName~X3Frost'
```

A seleção ampliada de 01/01 passou em 1.248 testes .NET Release e
85 em Python 3.14, sem omissões. Incluiu a partida a frio de X2 e a
comparação RGB dos 917 quadros de Neons e 797 de Burner. A lista
acima seleciona os testes diretamente ligados à recuperação.

## Durante a pausa

A primeira falha de cobertura foi em 350. O teste agora inclui
350–357, 764–767, 3963–3970, 4036–4043 e 4364–4367. As 32 visitas
cobrem duas coletas grandes que atingem a capacidade no primeiro
incremento e três pequenas com dois incrementos. A câmera fica parada.
A vida muda a cada quatro visitas. A tarefa lê o valor anterior e o
item aplica o ganho depois do jogador.

* A CPU consome o pedido $98 só na entrada. O caminho de $04:8215 a
  $823C passa de 564 para 22 ciclos nas visitas seguintes. A ação
  $18 executa apenas o retorno em $04:9364.
* Com o disparo bloqueado, o nível 6 ou 8 conserva o contador de carga.
  Os dois casos falhavam no teste do relógio de comandos. Quando há
  escudo carregado em uso, +$7D encerra a rotina antes do teste de
  +$6E. A preparação custa 2.436 ciclos em vez de 2.870. Sem esse
  desvio, a estimativa excedia a CPU em 434 ciclos em 16 visitas.
* O cabeçalho com bit alto permite atualizar gelo, faísca, carga e
  paletas. A rotina dos demais objetos usa a visibilidade anterior.
  Os pedaços da carapaça preservam sua pose. A retirada de gelo em
  351 afeta o contador da visita seguinte. As duas peças de armadura
  continuam copiando a pose.

## Contato e liberação

Em 349, 763, 3962, 4035 e 4363 o jogador ainda executa a ação normal.
A coleta muda o modo de atualização a partir do próximo endereço da
lista de itens. O teste de terreno de X em $00:DA01 fica para depois.
Antecipá-lo acrescentava 16.260 ciclos no solo ou 21.924 no salto.

Em 358, 768, 3971, 4044 e 4368 o jogador ainda executa $18. O item
libera a câmera e os atores restantes. O cálculo do terreno usa a posição
salva antes do contato. A consulta aos projéteis considera a posição do
rotor antes de o corpo avançar e os escudos comuns continuam disponíveis
para colisões. Em 3971 a câmera reserva um novo inimigo, cuja primeira
visita ocorre em 3972. O teste de cobertura falhou primeiro em 349,
depois em 358 e em 3971 até incluir essas transições.

## Contato do gelo com o teto

O teste de cobertura falhou em 4985 antes do ajuste. A peça de gelo
em $1118 integra o movimento em $01:BCAC e consulta o terreno em
$01:BCB0. Com $08, a CPU corrige o Y inteiro e preserva a fração e a
velocidade calculadas. A verificação anterior comparava a posição
livre com a final antes de consultar o terreno. Em 4985–4989 a velocidade
vertical passa de 480 a 352. Em 4990 o movimento livre já conferia.

As cinco visitas adicionais elevam o total a 5.367 de 5.481 para CPU
e CX4, com 5.345 comparações de DMA. A alteração afeta a estimativa do
custo. O controle do projétil já aplicava a resposta do terreno.

## Continuação

Ao fechar este lote, restavam 114 visitas. O [lote seguinte](p02-x3-ice-floor.md)
cobriu o item 1, o impacto e a quebra da carapaça.

1. O próximo teste falhou em 5024. Inclua 5024–5031 nas exigências
   de cobertura ao tratar o piso. O contato $04 zera a velocidade
   vertical. Em 5024 a origem passa a Y=1176. O contador $09CC chega
   a 152 e o trecho $01:BCC9–BCDB cria o rastro em $18D8 e fixa
   a velocidade horizontal em 768. Na reprodução isolada, inicie
   $00:D957 com o contador **anterior**, pois a CPU já o incrementa.
   Carregar o valor final antecipa a fase e transfere a alocação
   para 5031. Com o valor anterior, a diferença entre o total de
   referência e o trecho até $00:DA3A fica em 2.952 ciclos nas oito
   visitas. Meça o alocador com outras ocupações antes de integrar.
   De 5025 a 5030, $02:F36F copia as coordenadas inteiras. Em 5030
   o jogador pede um tiro, mas a CPU bloqueia a carga. Em 5031 o marcador encerra o rastro
   via $02:F383. Separe o impacto em 5032 e os fragmentos em 5033.
2. Compare as 14 recusas durante a troca de dono de um projétil em
   `Carry`, começando em 2825, 2834, 2972 e 3027. O descritor antigo
   é lido antes da primeira chamada do novo dono.
3. As solicitações em 1120–1127, as quedas em 499–500 e a
   [ordem do escudo carregado](p02-x3-frost-live-order.md) ainda exigem
   medições independentes. Preserve o roteiro de controles.
