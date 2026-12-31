# B220 · Ativação da água e chegada no checkpoint 1 do Crab

O [ensaio de CPU](../../../tools/parity/test_x2_crab_arrival.py) executa a revisão
americana de X2 com o mapa da fase 3. Mantém a câmera no checkpoint e deixa a
rotina do jogo carregar as coordenadas, a espera da colisão e a sequência de
imagens. A referência de vídeo usa uma repetição controlada da gravação
`Sea Canthller`. Após a primeira amostra, ela seleciona o checkpoint 1,
a tarefa de retorno e o estado de reinício. Essa intervenção limita a conclusão
à chegada. A reprodução integral da gravação tem outro ponto de partida.

## Quando BG3 entra na tela

A marca 9 em `$29:DE48` ocupa a posição (360, 1104). A carga inicial prepara os
recursos da água. A visita que cria o READY em `$00:9868` ainda não executa
os efeitos pequenos. A visita seguinte passa por `$00:98B7`, `$00:D008` e
`$02:E394`. A partir daí `$02:E413` também atualiza o deslocamento.

| Estado em RAM | Primeiro READY (168) | Visita seguinte (169) |
| --- | --- | --- |
| Brilho `$B4` | 1 | 1 |
| Deslocamento de BG3 em `$BD/$BF` | 0, 0 | 272, 8 |
| TM/TS em `$C1/$C2` | `$13/$00` | `$17/$13` |
| CGWSEL/CGADSUB em `$C9/$CA` | `$00/$00` | `$02/$5F` |

A CPU confirma a ordem das escritas de camada. O brilho da tabela foi
lido na WRAM da captura. A CGRAM permanece idêntica entre as duas visitas.
O primeiro quadro visível usa o cenário sem a composição subaquática.
O seguinte já combina as camadas. O controle de CPU ignora a cópia de
recursos durante a preparação e não mantém a escrita em SRAM, ausente
nessa revisão. A ordem das rotinas de jogo fica intacta.

## Contato, posição e imagem

Os tempos abaixo contam a partir do primeiro despacho do jogador na sala.
Os dois primeiros mostram a imagem 60 sem deslocamento, na prioridade
OBJ 2. A descida começa na visita 2 e avança oito pixels por visita.

| Visita | Y | Observação |
| --- | --- | --- |
| 4 | 1016 | Ainda falta uma visita para reabrir a colisão |
| 5 | 1024 | O terreno grava `+$70 = 1` e o contador `+$71` continua em zero |
| 6 | 1032 | Primeiro incremento da respiração |
| 17 | 1119 | A posição integrada chega a 1120 antes do ajuste de piso |
| 18 a 25 | 1119 | Imagens 61, 61, 66, 65, 64, 63, 62, 62 |
| 64 | 1119 | Contador em 59 sem bolha |
| 65 | 1119 | Efeito `$0C/03` em X = 375 e Y = 1111,75 após a primeira integração |

No ensaio adicional, apenas o contador muda para 59 antes da visita 17.
`$08:C141` lê a posição integrada antes de `$08:D261`. A primeira atualização
da bolha reduz Y em 320 subpixels e termina em 1112,75. O ensaio isolado
tem o primeiro registro livre em `$1818`. No jogo completo a presença de outros
efeitos leva a primeira bolha a `$1898`.

Na captura, a primeira visita do jogador está em 333 na WRAM e em 334 na
imagem e na OAM. A imagem 63 de `$2F:A4AF` cobre as linhas 109 a 142 na
área visível. As imagens vizinhas também terminam na linha 142. O resultado
usa pixels nativos de 256 × 224. A comparação de vídeo em velocidade normal
e no avanço pausado cobre 421 quadros em cada execução do BSNESv115+.
Não houve medição de áudio neste ensaio.
