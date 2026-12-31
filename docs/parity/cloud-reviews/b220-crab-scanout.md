# B220 · Grupo da comporta e apresentação no checkpoint 1

A [leitura da CPU](b220-crab-arrival.md) descreve o feixe, o contato
com a água e a bolha. O teste de imagem também revelou uma diferença
em outro objeto que já estava ativo durante a entrada.

## Como reproduzir

Use a ROM de X2 USA e o firmware local do CX4 com a gravação privada
`Sea Canthller.bk2`. É um diagnóstico de checkpoint. O controle de CPU
que percorre as primeiras 805 entradas do filme usa a origem sem as
escritas a seguir e é um experimento separado.

* Use o lançador isolado do projeto em BSNESv115+, mudo, com limite de
  relógio a 100%, sem pular quadros. Com a instrumentação de
  `linux_movie_audit`, salve a amostra inicial antes de escrever na
  WRAM. Grave os bytes 1 em `$1FB4`, 6 em `$D2` e 1 em `$D6`.
  Capture também as 420 amostras seguintes nos modos normal e de
  avanço pausado, incluindo os domínios e a saída nativa de vídeo.
* As 421 leituras RGB24 de 256 × 224 coincidiram nas duas execuções e
  com a referência anterior. Coincidiram também as duas sequências de
  domínios e estados. O lançador registrou, em cada processo, um aviso
  do hash Waterbox e dois avisos X11 BadMatch.
* Em Release, execute `X2CrabCheckpointScanoutTests` junto com
  `X2CheckpointEntryTests`, `X2CheckpointReadyTests`,
  `X2CheckpointBeamTests` e `X2CrabCheckpointPaletteTests`. A fase
  empacotada usa a câmera nativa, 18 HP, semente 45320 e nenhuma entrada.
  A rotina de memória rasteriza as páginas e sprites na ordem recebida.
  A seleção das camadas, o cálculo das cores da água e o brilho passam
  pelo motor.

O estado de WRAM associa a visita t do motor à amostra t+61. A OAM
e a imagem apresentam aquele estado em t+62. O primeiro quadro do feixe
está em t272, WRAM 333, vídeo 334. Para conferir os resumos do teste,
calcule SHA-256 de cada quadro RGB24 com as linhas de cima para baixo.
Em cada intervalo indicado pelo teste, aplique SHA-256 à concatenação
dos resumos em bytes, na ordem, sem o texto hexadecimal.

## Inicialização do pai e dos componentes

A WRAM em `$0D18` mostra a primeira rotina em `$07:D776` terminando
em `$07:D7BE`. A rotina seguinte, `$07:D7BF`, reserva as peças. Só
então `$07:D80E` inicia o movimento. As posições abaixo estão em
unidades de 1/256 de pixel. Y fica em 1200 e a velocidade vertical em 0.

| Visita | Peças | X | Velocidade X | Observação |
| ---: | ---: | ---: | ---: | --- |
| 272 | 0 | 32768 | 0 | Corpo invisível |
| 273 | 8 | 32768 | 0 | Reservas |
| 274 | 8 | 33279 | 511 | Primeira integração |
| 275 | 8 | 33662 | 383 | Passo seguinte |
| 307 | 8 | 45918 | 383 | Entrada na operação da comporta |
| 308 | 8 | 45918 | 0 | Cursor 7 e contador 4 |

O motor sem limite iniciava as reservas em 272 e integrava o primeiro
passo em 273. A cada quatro visitas o comando atualiza um mapa de
16 × 16. As cinco escritas visíveis adiantadas em 323, 327, 331, 335
e 339 alteravam 10, 220, 220, 220 e 220 pixels. Todas ficavam nas
colunas 16 a 31. A reserva sem limite acrescenta as novas peças depois
do pai. No conjunto limitado, a peça que reutiliza um endereço anterior
ao pai só inicializa na próxima passagem.

O recorte de apresentação compreende 359 pares, dos quais 107 estão
pretos. É um teste de software dessa entrada preparada. O alinhamento
não vale como aprovação audiovisual de uma gravação desde a origem.
Não foi comparado áudio nem usado um dispositivo Direct3D 9.
