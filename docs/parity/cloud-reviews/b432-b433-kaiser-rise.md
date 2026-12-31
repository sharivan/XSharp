# B432 e B433 · A lava na saída de Kaiser Sigma

## Imagens da superfície

O evento de subida de X3 usa o plano alto de BG2. Seu mapa de 32 por
11 células começa na linha 53. Treze padrões de oito por oito, de
`$11E` a `$12A`, são compartilhados com o piso. O material já está no
pacote local. Os três blocos de 416 bytes vêm de `$3E:B000`,
`$3E:B200` e `$3E:B400`. A rotina `$07:84EB` enfileira a transferência
para a palavra `$21E0` da VRAM.

O plano preparado anteriormente conservava apenas a terceira imagem.
Cada uma das cinco variantes do [teste da fase](../../../XSharp.Tests/DopplerEscapeStartTests.cs)
encontrou uma única textura durante os 68 desenhos avaliados. Agora a
[preparação da camada](../../../XSharp/Engine/X3AscentScenery.cs)
reutiliza a seleção já publicada pelo ator de transferência `$02/05`.
Os desenhos percorrem as três imagens. Repetir o desenho na mesma
atualização preserva a imagem. Quando falta o banco de piso em um
pacote antigo, ainda é possível exibir o mapa inicial.

## Controle com a imagem americana de X3

A [coleta privada](../../../tools/parity/linux_x3_kaiser_rise.py)
estende o percurso controlado de [B195](b195-kaiser-engine.md). Ela
seleciona a etapa final e reduz a vida dos dois corpos nos contatos
de derrota. Não há entradas depois de 7839. As duas execuções em
BizHawk 2.11 com BSNES usam 100%, áudio desligado, sem avanço rápido ou
descarte de quadros. Uma execução avança em pausa. A outra é contínua.
O [teste](../../../tools/parity/test_linux_x3_kaiser_rise.py)
confere as imagens de vídeo, os registros disponíveis dos domínios e
2.121 leituras adicionais de 8.192 bytes da WRAM entre 7400 e 9520.
Os 9.521 quadros de 256 × 224 coincidiram. Cada processo registrou
dois avisos X11 BadMatch e zero divergências de hash do Waterbox.
Os 13 testes do par, da câmera e das camadas passaram. O SHA-256
das imagens RGBA concatenadas é
`6896e19750c29049bad297f5371a77dec4b02fb86d2fc63a034089ac0db3ecbd`.

* Em 7950–8300, são 351 leituras consecutivas da VRAM. Os bytes de
  `$43C0` a `$455F` correspondem ao seletor do ator na visita anterior.
  Cada imagem permanece seis atualizações. Há mais 19 leituras de
  8320 a 8896. No intervalo amostrado de 8416 a 8640, a página do
  mapa e a linha de cores mantêm os mesmos dados.
* Sem escalada, a vida de X passa de três para dois em 8459. Os limites
  verticais mudam de 2560 para 2559 em 8467. A câmera passa para 2559
  em 8468. Há novos danos em 8561 e 8664, quando X perde a última
  unidade de vida. A câmera ainda avança até 2233 em 8896. Este
  percurso termina em morte e não confirma a chegada ao topo.

Para reproduzir, use o coletor com `--base`, `--capture`,
`--emulator`, `--rom` e `--cx4`. Defina `XSHARP_TEST_KAISER_RISE`
com a pasta externa indicada em `--base` e `XSHARP_TEST_ROM_X3` com
a imagem privada. Em `tools/parity` execute
`python -B -m unittest -v test_linux_x3_kaiser_rise`.

## B433 · O limite da sala durante a subida

Na fase empacotada o ensaio começa na aproximação preparada da
escotilha, preserva a transição entre as duas formas e aplica os
dois golpes finais. Ele compara a posição da câmera em 1.274
atualizações por percurso, com os dois modos de alocação. A câmera
vai de 2560 até 1536, inclusive nos três percursos em que X fica
parado após aparecer o evento e recebe dano.

A [travessia desde o checkpoint](../../../XSharp.Tests/DopplerAscentRoomTests.cs)
reproduziu a falha em sete casos antes do ajuste. X entra pelos dutos,
sobe as duas escadas, passa pela escotilha e enfrenta as duas formas.
O teste aplica o dano final em cada corpo e usa controles para colocar
X na metade direita da sala. Com X parado no chão, o gatilho da sala
renovava o limite 2560 a cada visita. A câmera chegava a 2559 e ficava
ali enquanto X sofria dano. Começar junto da escotilha deixava esse
gatilho de fora.

A [sonda de CPU](../../../tools/parity/test_x3_kaiser_camera_order.py)
repete a passagem de eventos de `$00:DA23` com a memória de 8466, 8467,
8468 e 8530. Na passagem seguinte à amostra 8467, o evento do
retângulo em `$1D38` escreve 2560 em `$1E7E` e `$1E78` por
`$03:DDEC`. Se for o único evento ativo, os
limites efetivos `$1E6A` e `$1E6C` permanecem em 2559. Na passagem
completa, o evento `$20` em `$1D48` diminui o par efetivo e grava
2558 nos dois pares por `$39:C15B` a `$39:C16A`, como observado na
amostra 8468. As amostras 8469 e 8531 repetem as posições da câmera
e os limites precedentes. A sonda confere as repetições e os avanços
em 8470 e 8532 sem descartar amostras. O resultado da CPU se mantém
ao repetir a passagem com X em (1977, 2728). Isolando o evento da
subida e alterando o pedido horizontal direito para 2560, o limite
efetivo direito continua em 1792 e o pedido fica em 2560. Nenhuma
escrita do evento toca nas quatro palavras horizontais. Com as mesmas
variáveis de ambiente da coleta, em `tools/parity` execute
`python -B -m unittest -v test_x3_kaiser_camera_order`.

Durante o deslocamento vertical o [evento de subida](../../../XSharp.Bosses.X3/DopplerSigmaVirus.cs)
agora usa os limites efetivos e atualiza os pedidos depois do retângulo
da sala. Na atualização 320 do teste, a câmera mostra 2489 e os dois
pares já valem 2488. O teste passa pelos perfis X1, X2 e X3 e inclui
armadura de X2 sobre X3. Com `NoCameraConstraints` o evento continua a
avançar e a câmera permanece livre. Um caso liga essa opção ao surgir
o evento. Um sétimo caso mantém a opção ligada desde o checkpoint com
a armadura de X2. Sem armadura e com a opção ligada desde o começo,
os mesmos comandos deixam X com seis unidades de energia antes da
escotilha e o contato com Kaiser consome as seis antes da subida.

Também repetimos a escalada desde o checkpoint nos dois modos de
alocação. Após os dois golpes dirigidos só usamos comandos do controle.
X sofre dano nas atualizações 807 e 992 e entra no corredor na 1240,
com a câmera em (1903, 1569). A energia no início da escalada era 6
com os slots originais e 5 com a alocação dinâmica. A diferença já
existe ao chegar à primeira escada. Os dois últimos danos antes dela
vêm de Walk Blaster e de um disparo do Ganseki Carrier com os slots
originais, e do disparo e do próprio Ganseki Carrier na dinâmica.
A coordenada Y na chegada ao corredor tem frações diferentes,
158/256 e 99/256 acima de 1695.

O retângulo superior pede 2560 na borda direita em 1207. O limite
efetivo ainda vale 1792 e passa para 1796 na atualização seguinte.
Aplicar o retângulo inteiro na subida antecipava esse movimento e
levava a câmera até X=1905 na entrada do corredor. A mudança
restrita ao eixo vertical preserva o momento de abertura anterior.
Ao comparar as versões anterior e corrigida no percurso com escalada
imediata, as 1.245 atualizações de cada modo de alocação coincidiram
na posição de X com fração, na câmera, nos limites e no início da
cena. A chegada ao alto foi verificada no XSharp. A gravação original
desta coleta termina com a morte de X antes desse ponto.
