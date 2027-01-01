# P02 · Pouso, segundo disparo e marcadores de Catfish

Em 01/01/2027 a comparação da gravação Frost Shield passou de
[5.190](p02-x3-frost-ring.md) para 5.307 das 5.481 visitas ordinárias.
Os ciclos de CPU e CX4 e a contagem de registros conferem nessas
visitas. Há 5.286 comparações de DMA com a anterior disponível e
174 visitas pendentes. O teste preserva as 21 esperas nas 5.516
exibições. A cobertura é parcial. A lista de filmes verificados
continua inalterada.

## Como repetir

Use as [variáveis da retomada](RETOMADA.md), a ROM X3 USA e
`XSHARP_TEST_X3_CLOCK` com a [exportação independente](p02-x3-clock-fork.md).
Mantenha a ROM, as capturas e os controles locais fora do Git.
Na raiz de XSharp, execute os comandos e confira os testes ignorados.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_commander_break test_x3_commander_work test_x3_health_item_work \
  test_x3_rotor_work test_x3_marker_work test_x3_frost_camera_markers \
  test_x3_player_action_work test_x3_frost_windup test_x3_player_idle test_x3_player_taps test_cloud_resume
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3StageTaskAdmissionTests|FullyQualifiedName~X3CatfishSpriteRowsTests|FullyQualifiedName~X3MarkerClockTests|FullyQualifiedName~X3Frost'
```

O comando Python passou em 81 testes. O filtro .NET acima é a
parte específica da regressão, que também inclui os percursos
de P01, colisões, armaduras, itens e armas dos três jogos.
A regressão em Release passou em 1060 testes, sem testes ignorados.
Inclui os 917 quadros de Begin with Neons e os 797 de Burner com
os bancos do jogador.

## Origem das 117 novas visitas

| Grupo | Visitas | Controles |
| --- | ---: | --- |
| Pouso | 44 | O teste falhou primeiro em 105. Com direção, $04:8517 lê o contato anterior e $04:8608 transfere para a caminhada. As duas instalações de animação antecedem um único avanço. Em 510 a velocidade é −376, em 105, 882 e 931 é +376. |
| Segundo disparo e limite | 28 | O primeiro caso ausente era 583. A busca até $1118 soma 174 ciclos. Com dois tiros ativos, $04:A414 rejeita o pedido. A tentativa ainda custa 376 em repouso, 332 no início da caminhada e 416 durante a caminhada. |
| Marcadores | 28 | O teste falhou em 103. A primeira observação amostra o lado duas vezes. A igualdade em 127 conta como avanço. Cada um dos quatro seletores de paleta transfere 16 palavras. Em 5060 a saída limpa o vínculo e em 5112 há uma nova inicialização. |
| Earth Commander | 7 | Em 4026 o rotor lê a retirada antes de procurar armas. Contar a colisão e o desenho acrescentava 5.180 ciclos indevidos. Em 4467 o corpo sai após a explosão. A retirada em 5108 conserva a vida. |
| Itens de vida | 4 | Em 848 a coleta direta libera o endereço sem pausa. Em 769 e 3972 o retorno ao dash acrescenta 656 ciclos. Em 4369 são 542 e a caminhada começa na fase zero. |
| Impacto | 6 | Em 5034 a 5039 o efeito 09/01 avança antes do teste final. Em $01:F540 ainda resta um passo de animação. A liberação custa 508 ciclos além desse passo e dispensa a janela de desenho. |

Sem direção, 3023 e 3144 mantêm a velocidade vertical. O comando em
3025 interrompe o pouso. Já em 3146 aparece a segunda imagem, 3147
retorna sem avançar a animação e 3148 zera a velocidade vertical.
Em 3593 o temporizador do tiro termina no pouso e a restauração da
pose custa 1.614 ciclos. O teste de CPU varia as duas direções,
três valores do temporizador, contato e comando em 24 combinações.
O teste de recorte confere quatro orientações e todas as origens
verticais de −64 a 287 para as poses 28, 29, 37 e 38 de X e da
armadura, além das três imagens do impacto.

## Continuação

1. Investigar as 37 visitas com congelamento, começando em 349.
   Em 358 termina a pausa. Em 359 o controle anterior é dash e a
   saída é recuperação. Aplicar o retorno simples dá 175.066 ciclos,
   24 acima dos 175.042 medidos. $04:8215 até $823C custa 678
   contra 22 sem retorno. O teste isolado de $04:B583 encontrou
   a diferença de 24 ao soltar o dash com direção oposta. À direita
   o custo cai de 1.286 para 1.262, à esquerda de 1.306 para 1.282.
   Integrar em `DashRelease` e repetir a comparação completa em 359
   antes de liberar essa combinação. O cálculo atual exige a mesma
   ação antes e depois do retorno.
2. Em 4985 a 4996, seguir a consulta de terreno do escudo. Em 5032
   medir o impacto inicial, em 5033 a criação dos fragmentos e em
   5056 e 5057 a troca de arma. Os seis passos aqui confirmados
   cobrem somente o efeito já criado.
3. Rever a queda em 499 e 500, os comandos do braço em 1120 a 1127
   e o [desenho duplo do escudo carregado](p02-x3-frost-live-order.md).
   Não mudar os controles gravados nem inserir índices de visita no motor.
