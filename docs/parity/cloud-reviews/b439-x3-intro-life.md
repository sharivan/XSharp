# B439 · Barra de vida na abertura de X3

A barra aparece no primeiro quadro de exibição após o pedido de READY.
O fim da fala sozinho não basta. A rotina de X aguarda a saída de Zero
e outras 20 atualizações antes de fazer o pedido.

## Medição

Repetimos a abertura de uma partida nova de X3 USA no BSNESv115+ do
BizHawk 2.11. Usamos o mesmo controle de
[abertura](../../../tools/parity/linux_x3_flight.py) nas duas execuções,
com velocidade de 100%, áudio de saída silenciado, sem pular quadros e
sem escrita em memória. Uma execução avança normalmente e a outra
pausa entre quadros. As amostras de 1720 a 2950 conferem em RGBA,
WRAM, VRAM, CGRAM, OAM e APURAM nos dois modos.

| Momento nesta entrada | Observação |
| --- | --- |
| 1720–2923 | Os helicópteros, a chegada dos pilotos, a conversa e o salto de Zero não têm barra de vida. |
| 2924 | O parceiro sai em `$03:A9FF`. A mesma atualização de X chega a `$04:9752`. |
| 2943 | O jogador permanece no passo `$1C`. A OAM ainda não inclui o medidor. |
| 2944 | A CPU chama `$04:976E` e `$04:977C`, passando ao passo `$1E`. |
| 2945–2950 | A exibição mostra a barra com os cinco objetos em X=8, Y=80, 64, 48, 48 e 32. |

O [teste do original](../../../tools/parity/test_linux_x3_flight.py) associa
a lista de objetos à chamada da CPU. A sequência de aperto dos botões
pode mudar os números de quadro. O código usa o estado de entrada da
fase. Os [testes do pacote](../../../XSharp.Tests/X3IntroLifeTests.cs)
verificam as chamadas reais de desenho da barra a cada visita da
abertura, em dois modos de alocação e com dois tempos de leitura,
e confirmam a presença da barra no ponto de retorno 1.

A partida nova começa com X sem armadura. A manutenção das peças do
jogador na seleção livre de fases tem uma verificação própria.
