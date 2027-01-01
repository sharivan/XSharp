# P02 · O que apareceu na tela em Frost Shield

Em 01/01/2027 foram corrigidos dois efeitos que faltavam no XSharp.
O rastro dos orbitadores já lia a posição certa, mas não desenhava nada.
A faísca de Crablaster sumia uma atualização antes da hora quando o escudo
a interceptava depois do envio para desenho. A análise também explicou
por que a segunda cópia do escudo não acrescentava pixels à imagem.

## Referência de vídeo

Duas execuções privadas de Frost Shield no BizHawk 2.11 com BSNESv115+,
relógio a 100%, sem som, uma normal e outra com pausas, reproduziram as
5.515 entradas a partir do mesmo estado. Conferem os 5.516 quadros de
256 × 224, o controle e os resumos de WRAM, VRAM, CGRAM, OAM e APURAM.
Cada processo registrou um aviso de divergência de hash do Waterbox e dois BadMatch do X11.
As 89 leituras binárias adicionais de OAM, CGRAM e VRAM coincidem entre
os processos e com os resumos individuais dos respectivos quadros.

A segunda dupla de processos usou o [observador de CPU e DMA](p02-x3-live-actors.md#paired-cpu-replay-on-31-december).
Os dois arquivos de cada tipo (domains.csv, beam.csv e ports.csv)
são idênticos byte a byte. Cada execução tem 5.516 amostras de memória,
93.396 chamadas e 49.425 registros de portas. Os mesmos avisos de
Waterbox e X11 ocorreram nas duas. Os 51 quadros selecionados por esse
observador são uma amostra separada da captura de vídeo contínua.

A [fila da CPU](p02-x3-recoil-budget.md#fila-de-objetos-vivos) da visita
`t` aparece na tela em `t + 1`. Para cada uma das 54 visitas abaixo,
o teste em Python localiza os objetos na OAM, lê as cores e os padrões,
resolve a disputa entre objetos e planos e confere os cinco bits altos
de cada canal com o PNG. São **12.432 amostras opacas**, contando as
sobreposições por peça. A coluna de cenário registra a cobertura por BG1.

| Origem | Peças | Com pelo menos um pixel visível | Pixels visíveis | Cobertos por OBJ | Cobertos pelo cenário |
| --- | ---: | ---: | ---: | ---: | ---: |
| Rastro em 1129–1176 | 276 | 216 | 5.746 | 6.138 | 0 |
| Escudo, primeira cópia | 40 | 40 | 199 | 0 | 1 |
| Escudo, segunda cópia | 40 | 0 | 0 | 200 | 0 |
| Faísca em 3137 | 1 | 1 | 144 | 4 | 0 |

* As três variantes do rastro usam os desenhos existentes em Weapons.png.
  Os seletores ocorreram 92, 90 e 94 vezes. O leitor agora é um efeito
  visual sem colisão. Conserva a posição fracionária, a vaga e a paleta.
* Em 2760, 3508, 3819, 4573 e 5294 há dois grupos consecutivos de oito
  peças de $10D8. A primeira cópia cobre toda a segunda. Basta desenhar
  o escudo uma vez. Em 3508, a peça 22 perde o ponto (161, 166) para BG1
  de alta prioridade, cor 33 da CGRAM.
* Em 3137, $04:F114 envia a imagem de $1418 antes da varredura em
  $04:CC0E. O motor libera a vaga e encerra as colisões de imediato.
  A imagem já enviada permanece até a próxima atualização. Há controles
  para interceptação anterior ao desenho, pisca, recorte e remoção.

O teste de XSharp.Tests reproduz as entradas e rasteriza esses efeitos
isolados nas 54 visitas. A imagem RGB de cada visita, reduzida aos mesmos
cinco bits por canal, coincide com a referência isolada. A faísca admite
dois desenhos na mesma atualização e desaparece na seguinte. **Ainda falta
validar a composição da cena inteira pelo motor**, inclusive o resultado na GPU.
A comparação com os PNGs completos nesta rodada é entre as duas execuções
de referência. No XSharp foram comparados os efeitos selecionados.

## Ordem, reservas e controles isolados

Com o rastro presente há 1.993 pares adicionais. A comparação direta
confirma 89.359 pares. A fila recupera mais 35.055 e as esperas mais
998, totalizando 125.412 sem divergência. Dez relações com endereços
repetidos conferem separadamente ao comparar todas as ocorrências.

O teste da fase completa percorre os 5.516 estados sem assistência. As
4.855 observações de fragmentos de gelo conferem por vaga e posição
fracionária. As 4.714 de poeira e 454 de faísca do dash conferem por
vaga e tipo. Isso inclui 3191–3273 e 3952–3971. As três verificações de `test_x3_frost_live_pieces` também passaram
com `XSHARP_TEST_X3_FROST_LIVE` apontando para a compilação Release.
Os ensaios que executam
só parte dos efeitos reservam vagas diferentes nesses intervalos.
No ensaio reduzido de congelamento, $18F8 substitui $18D8 com mais
32/256 em X e $1918 conserva mais 64/256 em Y enquanto ocupado.
Conservar esses controles de câmera e espera separados da gravação real.

Foram revistas também as expectativas dos testes auxiliares. Na saída
do braço em 1136, a imagem 85 com sete marcas restantes assume o repouso
e o seletor do braço passa a 255. O escudo conserva $BA na reutilização
em 1426–1495. A perda de vida em 3182 precede o recuo em 3183.
O observador reduzido emite 255 com o tiro desligado em 3183–3214,
enquanto o contador inativo na memória vale zero. A posição do escudo,
os dois eixos de velocidade e o período final de disparo agora conferem.

## Referências de CPU e resultados dos testes

A execução completa FZ confirmou os 5.515 comandos, inclusive a continuação
do estado inicial e a última chamada. A referência CF, usada pelo
[relógio do motor](p02-frost-engine.md), observa cinco janelas, 4.363
amostras e 31.377 chamadas por execução. Misturar as duas impediu a
validação do registro de reprodução. A nova variável
`XSHARP_TEST_X3_FROST_CF` permite informar a pasta CF ao mesmo tempo que
`XSHARP_TEST_X3_FROST_PAIR` e `XSHARP_TEST_X3_FROST_END` apontam para FZ.
O teste do relógio continua aceitando a configuração anterior com a pasta
CF em `XSHARP_TEST_X3_FROST_PAIR` quando a variável nova está ausente.
Passaram os seis testes do relógio na configuração anterior e os 14
testes de relógio e origem com as duas referências simultâneas.

No conjunto `test_x3_frost_*.py`, 238 dos 262 casos passaram de início.
Na repetição, as capturas FZ e CF e a compilação atual recuperaram sete
dos 24 pulados. São **245 aprovações e 17 casos históricos sem a compilação
correspondente**. Os 17 exigem os binários das revisões de referência,
incluindo símbolos quando a comparação verifica os fontes.

| Variável | Revisão | Casos |
| --- | --- | ---: |
| XSHARP_TEST_X3_WALL_MANAGED em test_x3_frost_managed_receivers | `999a448e` | 1 |
| XSHARP_TEST_X3_FROST_PIECES | `2be5ebaed` | 13 |
| XSHARP_TEST_X3_STOCK_BUILD | `ce0f310a6` | 3 |

Em separado, a seleção auxiliar de 62 casos com os controles de Catfish
e a seleção de 95 casos de ordem, vídeo e rotas passaram por inteiro.
Há testes em comum. Os totais não se somam.

## Como reproduzir

Use as [referências de tempo](p02-x3-clock-fork.md) e a
[gravação do motor sem assistência](p02-x3-ice-release.md#como-repetir)
em diretórios privados. Defina `XSHARP_TEST_X3_FROST_TRACE` com essa saída,
`XSHARP_TEST_X3_FROST_VIDEO` com uma pasta nova fora do Git e `BHDIR` com
a instalação local. Use Python 3.14 com Pillow. O capturador verifica os
arquivos de entrada antes e depois da execução. Não publique as saídas.

```sh
export PYTHONPATH=tools/parity
for mode in normal paused-a
do
  python3.14 -B tools/parity/linux_x3_frost_video.py --mode "$mode" \
    --emulator "$BHDIR/EmuHawk.exe" --movies "$XSHARP_TEST_MOVIES" \
    --rom "$XSHARP_TEST_ROM_X3" --cx4 "$XSHARP_TEST_CX4" \
    --output "$XSHARP_TEST_X3_FROST_VIDEO"
done
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X3StageClockEvidenceTests|FullyQualifiedName~CrablasterSpark|FullyQualifiedName~OnlyAnInterceptAfterSubmission|FullyQualifiedName~X3ArmOrbHistory'
export XSHARP_TEST_X3_EARTH_MANAGED="$PWD/XSharp.Tests/bin/Release/net9.0"
export XSHARP_TEST_X3_WALL_MANAGED="$XSHARP_TEST_X3_EARTH_MANAGED"
python3.14 -B -m unittest test_x3_frost_video test_x3_frost_live_order \
  test_x3_catfish_managed_arm test_x3_catfish_managed_arm_exit \
  test_x3_catfish_managed_frost_stride test_x3_catfish_managed_frost_charged \
  test_x3_catfish_managed_frost_freeze test_x3_catfish_managed_frost_camera \
  test_x3_catfish_managed_frost_spark
```
