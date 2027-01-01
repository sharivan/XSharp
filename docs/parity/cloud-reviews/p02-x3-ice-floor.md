# P02 · Gelo no piso e carapaça em Catfish

A medição de 01/01/2027 acrescentou 24 visitas às
[5.367 anteriores](p02-x3-health-pause.md). A CPU e o CX4 conferem em
5.391 das 5.481 visitas ordinárias, incluindo a sequência de 5024 a
5033. Em 5.369 há também uma observação anterior consecutiva para o
DMA. A contagem de 21 esperas em 5.516 exibições não mudou. Ainda
faltam 90 visitas e a comparação do estado completo da gravação.

## Gelo no piso

O primeiro teste de cobertura falhou em 5024. A peça solta entra em
$01:BCAC com velocidade horizontal de 256. O contato $04 em $BCB0
reposiciona a peça em Y=1176 e zera a velocidade vertical. O contador
$09CC já foi incrementado pela CPU e vale 152. Quando os três bits
baixos estão zerados, $BD65 procura o primeiro registro livre. Mesmo
com a lista cheia, $BCCE fixa a velocidade em ±768 para o passo seguinte.
Nas outras visitas o caminho de $BCBE a $BCDB leva 130 ciclos.

O primeiro efeito ocupa $18D8. $02:F263 inicializa a animação sem
enviá-la para desenho. A partir de 5025, $02:F36F copia os pixels
inteiros da peça e conserva as frações próprias. As imagens 58 a 61
têm 4, 5, 6 e 5 componentes. A tabela anterior devolvia zero na imagem
58. O teste agora percorre as 352 origens verticais e os quatro pares
de espelhamento de cada imagem, mais 5.632 comparações com a fonte.

Correção da hipótese anterior em 5030. O botão de tiro é pressionado
com os dois espaços ocupados. $04:AE4D consulta a reserva secundária,
+$7D impede iniciar uma carga e $04:A414 rejeita o tiro. Na CPU isolada
o custo sobe de 4.164 a 4.586 ciclos. A carga continua em zero. O
rastro é liberado em 5031 após a cópia da posição.

## Impacto no Crablaster

* Em 5032 o escudo atinge o receptor antes da atualização tardia da
  arma. A vida passa de 12 a 3 e o receptor seleciona a fase 08. A CPU
  repete a comparação das caixas em $04:D784. Para o contato lateral
  medido, $D794 ajusta X e $D81A copia Y. O receptor sobrevive, portanto
  o filho usa $01:BD19 e reserva um impacto em $18D8. A inicialização,
  o primeiro avanço e o teste de visibilidade custam juntos 2.966 ciclos.
* No fim da mesma visita outro fragmento libera $18B8. Em 5033 a rotina
  $07:B889 atualiza a pose e executa quatro buscas independentes a partir
  de $1818. Os pedaços ocupam $18B8, $18F8, $1918 e $1938. O impacto
  anterior continua no meio. A rotina passa para a descarga com quatro
  visitas no temporizador.

Os testes variam a distância horizontal, a ocupação e a liberação entre
as duas buscas. Os custos cobrem o contato lateral e os ramos de
alocação exercitados. Outras direções e a falta de espaço para as quatro
peças ainda podem impedir a estimativa.

## Como repetir

Use a fonte local de X3 e os diretórios privados de capturas e relógios
indicados em [recuperação de vida](p02-x3-health-pause.md#como-repetir).
Confirme que os testes com evidência foram executados.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_frost_burst_work test_x3_player_action_work test_x3_crablaster_work
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~X3CatfishSpriteRowsTests|FullyQualifiedName~X3ShieldDefeatClockTests'
```

## Trocas de projéteis

As dez visitas de 5024 a 5033 levaram a 5.377. Outras 14 em `Carry`
levaram a 5.391. São 2825, 2834, 2972, 3027, 3086, 3135, 3921, 3978,
3981, 4647, 4654, 4726, 4740 e 4912.

Em 13 visitas há 25 reservas após a varredura dos projéteis. O ocupante
novo fornece posição e orientação. Até a primeira execução, +$20 conserva
o descritor anterior. Em 2825 o rotor herda $D1F9. Em 3135 as faíscas
herdam $D14D e $D173. O segundo descritor por si só não inverte a caixa.
Os arcos $80 e $81 ainda não gravaram o bit 7.

Em 2972 o escudo carregado alcança o rotor $1318 com deslocamento
(-1, 3). Os raios são 10 e 17, contra 5 e 7 do escudo comum. A rotina
$04:EB26 leva 12.124 ciclos, incluindo 4.506 no corpo. O corpo reserva
os arcos em $1418 e $1458 antes de o rotor sair. Em $04:CC0E o primeiro
contato ainda é com $1318. O custo é 3.862 ciclos. A busca termina ali,
sem comparar os dois descritores $D17D remanescentes dos arcos.

A regressão ampla passou em 1.417 casos .NET e 123 de CPU em Python.
Para repetir o trecho de contatos com as mesmas fontes privadas:

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_frost_launch_boxes test_x3_frost_rotor_damage test_x3_frost_scan
```

## Preparação e disparo do braço

Oito visitas anteriores ao [movimento em órbita](p02-x3-idle-orbit.md)
passaram a conferir. Em 01/01/2027 o total chegou a 5.399 de 5.481
visitas, com 5.377 verificações de DMA e 82 visitas em aberto. A tabela
indica o custo da visita inteira. O DMA usa a lista da visita anterior.

| Visita | CPU | CX4 | Registros | DMA em bytes |
| ---: | ---: | ---: | ---: | ---: |
| 1120 | 112.226 | 5.441 | 5 | 0 |
| 1121 | 109.410 | 5.441 | 5 | 960 |
| 1122 | 97.678 | 5.441 | 5 | 992 |
| 1123 | 98.752 | 5.265 | 4 | 0 |
| 1124 | 88.718 | 5.265 | 4 | 0 |
| 1125 | 96.400 | 5.265 | 4 | 0 |
| 1126 | 91.988 | 5.373 | 4 | 0 |
| 1127 | 193.758 | 5.894 | 7 | 864 |
| 1128 | 122.086 | 5.894 | 7 | 512 |

Em 1120, a carga máxima é liberada em repouso, com as duas reservas
disponíveis. Em $04:AD85 o Buster recupera a paleta de base em
5.630 ciclos. Os seguidores recebem a animação e a partícula de carga
é retirada. As imagens 82 e 83 têm o mesmo recorte vertical, mas
enfileiram comprimentos diferentes. O primeiro ensaio omitia o bit
zero de +$7E durante a preparação. A seleção de arma gastava 310
ciclos a mais em cada uma das visitas de 1121 a 1126.

Em 1127, $04:9CD9 cria o núcleo. Os corpos são visitados na ordem
0, 3, 2 e 1, com custos de 7.300, 20.736, 21.432 e 25.328 ciclos,
incluindo visibilidade. O núcleo voltado para a esquerda gasta 14
ciclos a menos. Cada parte móvel preenche o histórico e reserva dois
leitores, de subtipos 1 e 0. Cada espaço ocupado custa mais 174 ciclos
em cada busca. Só a variante 1 solicita as duas transferências de
256 bytes. Os seis leitores começam fora da janela e gastam 2.678
ciclos cada um. A regressão da CPU testa também a sequência de
reservas com buracos. Falta medir lançamentos parciais por falta de
espaço e outras formas de disparo.

```sh
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x3_player_action_work test_x3_arm_exit test_x3_climb_orbit_clock
```

## Início da queda

O primeiro teste falhou na visita 499. Ao tocar o teto, X passa da
ação 06/02 para 08/00 em $04:848E. O controlador gasta 550 ciclos,
mantém a imagem 23, o contador 1 e a velocidade vertical 1171. Só em
500 a ação 08/02 instala a imagem 25 e aplica a gravidade. O custo é
6.286 ciclos, incluindo movimento e animação. A mesma sequência
ocorre em 3695–3696 e 5133–5134. As visitas 866 e 951 soltam o salto
na imagem 24. Em 2947, 3346, 3647 e 5203, X volta a dirigir uma queda
que estava sem deslocamento horizontal. São 12 novas verificações.

Ao sair da plataforma em dash, o apoio traseiro ainda encontra piso
depois que o centro passou da borda. A primeira falha foi em 916.
Em 918 e 2720, $04:8A81 lê a perda de apoio e solicita a queda.
A imagem 56 continua por uma visita. Com as seis partículas já
emitidas o custo é 1.142 ciclos. Com quatro e sem nova emissão, são
1.206. Em 2720 a faísca ainda estava ativa e $01:F613 gasta outros
424 ciclos para removê-la. Falta medir a solicitação que coincida com
a busca de uma nova partícula.

Em 840 e 917 os dois arcos ainda leem a rotina 04 e fase 04 do
Earth Commander durante a retirada. A CPU projetou a velocidade pela
última vez e dispensou a animação. Considerar os dois campos zerados
superestimava o custo em 14 ciclos por arco. As visitas 840, 916–919
e 2719–2721 completam outras oito verificações.

O total é 5.419 de 5.481 visitas ordinárias. Há 5.397 comparações de
DMA com visita anterior consecutiva. Restam 62 visitas. A seguir,
verificar a preparação dos projéteis em 3166 e 3276 e as trocas de
ação ao receber dano em 3182–3183 e 3560–3561. Os tempos medidos
não substituem a comparação da gravação completa.

## Validação em 01/01 às 14h UTC

Na primeira execução ampla em Release passaram 9.810 testes .NET.
Ficou de fora X1PenguinGraphicsFollowsTheOtherRoutes por falta das
duas capturas de cena de X1 usadas nesse teste. As referências de
Moth, Tornado Fang, Stag e das duas entradas do Mechaniloid de X2
foram verificadas localmente. O teste de paleta agora confere os dez
campos posicionais e os dois campos exclusivos do formato nomeado
em separado, seguindo o serializador existente.

Após os ajustes de queda, passaram os 1.455 testes .NET do recorte e
os 176 testes Python, incluindo os controles de CPU do Fishern em
[B453](b453-fishern-reef.md). As seleções de testes se sobrepõem.
O caso de X1 continua dependendo das capturas. Nenhuma fonte privada,
gravação ou exportação foi adicionada aos repositórios.

### Próxima prova de CPU

O bloqueio em `PrepareSlots` ocorre com `Support <= 1`. Separe os
casos antes de ajustar essa condição. Na leitura de $00:D957 até
$00:DA3A, a visita 3166 muda o corpo $16 em $10D8 de 06/04 para
0A/00 e cria $21 em $1118 já em 02/0C. Em 4976 a origem é 02/04.
Na retirada, 3276 passa duas vezes por $01:BD2A e $01:BD36 e 3644
passa uma vez. Nesses dois casos a origem é 0A/01. Os custos do
trecho inteiro são 207.098, 129.872, 105.650 e 116.764 ciclos,
respectivamente. Isole o trabalho de cada ator antes de alterar o
relógio. Essas quatro visitas seguem fora das 5.419 validadas.
