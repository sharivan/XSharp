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

## Limite da conclusão sobre a câmera

Na fase empacotada o ensaio começa na aproximação preparada da
escotilha, preserva a transição entre as duas formas e aplica os
dois golpes finais. Ele compara a posição da câmera em 1.274
atualizações por percurso, com os dois modos de alocação. A câmera
vai de 2560 até 1536, inclusive nos três percursos em que X fica
parado após aparecer o evento e recebe dano. Ainda precisamos localizar
as condições em que a câmera descrita em B433 aguarda a escalada.
