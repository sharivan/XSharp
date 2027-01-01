# Abertura de fase e ocupação do READY

O controlador de abertura registra a reserva, o atraso e cada passo do
programa do READY em `other.timing.readyTask`. O comparador liga essa
tarefa ao endereço enquanto o controlador está ativo. Uma gravação antiga
sem essa informação continua sem atribuição. A reserva só permite medir
o ciclo de vida. A partir da primeira visita também há posição, estado do
desenho, atraso, ponteiro, duração, imagem e flags de animação. Uma tarefa ativa por si só
não prova que a imagem apareceu na posição esperada da fila gráfica.

| Gravação | Endereço | Reserva | Primeira visita | Desenho habilitado | Liberação |
| --- | --- | ---: | ---: | ---: | ---: |
| X2 Moth Stage (begin with neons) | $1CF8 | 24 | 25 | 58 | 188 |
| X2 Moth Stage (begin with burner) | $1CF8 | 24 | 25 | 58 | 188 |
| X3 Catfish Stage (begin) | $1CF8 | 75 | 76 | 109 | 239 |

Em cada execução desde o início, sem assistência, as 164 ocupações
consecutivas e as 1.305 medições disponíveis coincidiram com a captura
do jogo. Os índices começam em zero. No início de Penguin em X1 a tarefa
já ocupa $1CE8 no primeiro quadro e deixa esse endereço no quadro 127.
O [balanço de X1](x1-port-replay.md) inclui essas 127 amostras.

Para repetir a medição, registre a execução com
`PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState`, usando
`XSHARP_TRACE_MOVIE` e `XSHARP_TRACE_OUTPUT`. Compare com a captura
correspondente usando `tools/parity/compare_movie_scene.py` e selecione
o proprietário `stage:<jogo>/ready` no grupo de efeitos. Os testes
`MovieReadyTaskTests` e `test_movie_scene_ready.py` cobrem os limites e
a ausência de dados. A medição cobre esta tarefa durante a abertura.
A certificação da gravação inteira ainda exige os demais objetos, as
animações, camadas e a ordem de desenho em toda a cena.
