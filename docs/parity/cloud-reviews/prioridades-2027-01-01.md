# Prioridades de 01/01 · chefes, veículos e obstáculos

Atualização de [B321–B323 e B238–B243](field-reports-2026-12-29.md).
As verificações de CPU usam os recursos locais. A reprodução automatizada
do motor permanece muda. O [índice](indice-2027-01-01.md) mantém as demais
pendências, inclusive a associação entre B68 e B240.
Ver [Mandrill e veículos](prioridades-2027-01-02.md#mandrill-e-veículos-em-0201) para a nova validação de B321–B323 e B238–B243.
Ver também as [barras de armas, a rampa e o motor](prioridades-2027-01-02.md#barras-de-armas-rampa-e-motor-em-0201) e a composição da entrada de Mandrill.

## B62 e B205 · alarme, chuva, neblina e sol

No relato de 01/01, o LevelSandbox no modo automático usava Direct3D 11
na GeForce GTX 770M com VSync desligado. A imagem da chuva marca 41,26 FPS
(24,24 ms). O alerta vermelho também provoca a queda. Os dois caminhos
passam pelo SDL. A otimização de soma vermelha do Direct3D 9 não cobre
o Direct3D 11. B227 permanece separado.

O motor criava a textura da cena com a projeção padrão de 1024 × 896,
mesmo em janelas de outros tamanhos. Os mapas e grupos OBJ elegíveis
passavam por leitura síncrona da textura, composição de cores e reenvio.
No sol há também a amostra do mapa adjacente. A grade da chuva já era
256 × 224. A repetição ocorria nas camadas às quais ela era aplicada.

Agora o SDL (Direct3D 11 e OpenGL) cria a cena, a apresentação atrasada
de X2 e os alvos intermediários em 256 × 224 com escala interna 1.
A projeção para o tamanho da janela e a opção de filtro ficam na saída.
Ao ler um estado anterior, o valor de escala não aumenta os alvos do SDL.
O campo segue no arquivo para os outros drivers. A alteração vale nas três
séries. Verificar também menu, HUD, água e distorção vertical em Windows.

Cada transferência BGRA completa cai de 917.504 para 57.344 amostras,
ou de 3.670.016 para 229.376 bytes. São 93,75% menos bytes em cada sentido.
A quantidade de sincronizações com a GPU permanece a mesma. B63 continua
em aberto para os shaders. A redução de bytes não é uma medição de FPS.

`X2WeatherPassTests` compara as quatro configurações no compositor da fase
com pixels controlados, incluindo transparência e a borda direita do sol.
Cada envio em 256 × 224, 1024 × 896 e 937 × 701 conserva a grade nativa
e equivale pixel a pixel à composição anterior repetida em 4×.
`X2AlarmPassTests` e `CentipedeAlarmTraceTests` cobrem a sequência do alarme
e os dois caminhos de soma vermelha. Esses testes usam dispositivos simulados.

Medição isolada em Linux, .NET 9 Release, compilação em camadas desligada.
Foram 30 aquecimentos e 101 chamadas cronometradas por condição de
`SnesWindowColorFrame.Apply` em BG1. A entrada repete o mesmo texel em
4×, com um padrão de tons de cinza e transparência a cada sete níveis.
O subplano sintético de chuva e neblina usa cinza $50 com uma lacuna
a cada cinco pixels. O alarme usa vermelho 15 e o sol usa (11,11,5).
A mediana em milissegundos por passagem foi de 0,160 para 0,010 no
alarme, 1,873 para 0,687 na chuva, 1,814 para 0,705 na neblina e
1,533 para 0,608 no sol. Exclui preparo do mapa, deslocamento do sol,
transferências, espera pela GPU e apresentação.

Em Windows, repetir no mesmo adaptador, driver, filtro e VSync, em Release.
Medir separadamente o trecho seco e cada clima na mesma plataforma de Sponge.
Em Centipede medir o corredor vazio, a varredura e uma rampa completa.
Registrar mediana e percentil 95 em ms por quadro, tamanho de janela e
leituras. Repetir em 1×, 4× e em janela redimensionada. Observar se a
composição respeita as prioridades dos sprites e se a apresentação cabe
nos 16,67 ms. Se persistir a queda, medir a espera de SDL_RenderReadPixels
por camada e comparar com a composição em shader sem leitura. Faltam os
tempos no dispositivo e a validação visual do filtro.

## B206 e B207 · cano e clima de Wire Sponge

O vento de [B206](b206-sponge-pipe.md) tira meio pixel da posição de X
antes da decisão de apoio. A cada 1.024 quedas com vento, 512 terminavam
na altura errada em cada ordem de física. Agora as 1.024 de cada ordem e
as 896 sem vento conferem em posição e apoio. Há também quatro casos de
borda em `X2SpongePipeTests`. A comparação usa a geometria da fase e
posições preparadas. Conferir uma travessia contínua com mudança do clima.

Em [B207](b207-sponge-sun-fog.md), o divisor da neblina recarrega com
três e o do sol com cinco. A última atualização da visita 726 ainda usa
a ação anterior. As sete colunas do controle conferem por 881 visitas.
Para repetir os dois controles, indique o build de testes atualizado em
`XSHARP_TEST_CURRENT_BUILD` e execute `test_x2_sponge_pipe.py` e
`test_x2_sponge_sun_fog.py` com os dados locais. A comparação histórica
continua disponível.

A composição agora desloca as linhas sob o sol e busca os pixels na
coluna seguinte. A neblina clareia cada canal da imagem. O teste
`X2SpongeSunFogAndReturnMatchEveryNativeLightAndScrollVisit` confere
a passagem de brilho 15 → 9 → 15, 191 visitas de sol e 500 de neblina
em 881 atualizações. São 28.672.000 pixels de teste para a neblina.
Os operandos vêm de `test_display_operands_for_the_managed_stage`.
Ainda falta validar a passagem entre telas com todos os objetos e
medir o desempenho do quadro final na GPU.

## B235 e B236 · entrada e tiros contra Raider Killer

A rotina de [Raider Killer](../native-code/x2/x2-actor-33.md) abre uma
janela entre as colunas 184 e 184. Ela chega às colunas 144 e 224 em
40 avanços, um por visita ímpar. A outra janela mantém as colunas 0 a
136 visíveis. A máscara afeta os dois grupos de paletas de objetos.
O ciclo de sete cores soma luz às paletas 4 a 7 e perde intensidade por
32 avanços. A liberação do jogador desliga a máscara. O controle da CPU
verifica as 144 visitas iniciais e a liberação. O compositor testa as
256 colunas em cada visita. Conferir a cena completa com um, dois e
três registros do scanner, inclusive as trocas de paleta.

Em B236, os contatos de X e do tiro usam o primeiro registro de cada
pose. O quinto byte zero encerra a lista. A leitura indevida do registro
seguinte excluía até sete pixels da lateral da descida. Na tabela, os
limites incluem o raio de quatro pixels do tiro comum. Para a direita,
inverta os sinais e a ordem dos extremos horizontais.

| Pose para a esquerda | Registro | Centro X relativo | Centro Y relativo |
| --- | --- | --- | --- |
| Em pé | $CE26 | −38 a 28 | −37 a 31 |
| Subida | $CE30 | −29 a 19 | −35 a 45 |
| Suspensão | $CE44 | −30 a 28 | −27 a 25 |
| Descida | $CE3A | −37 a 33 | −29 a 23 |

A primeira interseção após o movimento consome a visita. O impacto
comum ainda ocorre nas 29 visitas seguintes sem tirar HP. O seletor
4 ainda tira 8 HP e o 29 tira 1. A contagem expira após a consulta. O
teste `test_x2_raider_contact.py` mede 96 posições e 31 respostas de
resistência além da janela. O controle troca a coluna da tabela no
mesmo projétil. Faltam percursos das demais armas em combate real.
Filtre XSharp.Tests por `RaiderKiller`, `QuartzContact` e `AlarmRoom`.

## B286 · explosões azuis em X2 e X3

Ao retestar o relato, a correção já estava em `502f74809` e o ajuste
de Kaiser em `2b5401184`. No lote de 51 testes passaram as verificações
da textura de explosão e das cores 2 e 6 de OBJ 2 enviadas à renderização
na derrota de Sigma Virus e nas duas formas de Sigma em X3. O teste
`BossDefeatSmokeAndFlamesShareBlueObj2IndependentOfTheSceneFlash`
cobre a transição comum dos dois jogos. A rotina de X2 está em
`test_x2_bank2a_services.py`. Mantida a paleta comum fora da derrota.
Ainda falta conferir as imagens finais de cada chefe no dispositivo.

## B288 · destruição da coluna da abertura de X2

Antes a base explodia como um inimigo comum e removia a extensão.
Agora as duas partes de Bar Waying piscam por 60 visitas sem contato.
Quando a coluna está aberta, a extensão executa os sete efeitos e a
base só sorteia o item na saída. Na posição inicial, a própria base
gera os efeitos. Os pedidos ocorrem de oito em oito visitas e os sons
em 16, 32 e 48. Sem espaços disponíveis, o sorteio ainda avança.
Sair da área sem destruir a coluna não deve disparar a sequência.

Passaram os 72 testes focados. `test_x2_bar_waying_death.py` verifica
as rotinas de CPU da base e da ponta com a coluna invertida, com e
sem espaço, e a base já aberta. `X2BarWayingDeploymentTests` inclui
o tiro, o vínculo, os contadores e a lotação. Falta a passagem
contínua com os demais inimigos disputando os espaços.

## B291 · mísseis de Anglerge

Na visita 129, a CPU já buscava a primeira direção e o motor ainda
esperava o tubo terminar. As quatro rotas falharam antes da correção.
O teste de `$0F == $80` em `$82:93AD` e `$82:938A` passa na entrada
da última pose. A espera extra era de 20 visitas no lançamento e
duas por curva. Agora a pose final permanece até o comando seguinte.

`test_x1_anglerge_volley.py` percorre os eventos 19 e 33 da fase e
os quatro mísseis de cada uma das quatro rotas. A regressão de motor
`X1AnglergeVolleyMatchesAllNativeTurnsAndContactBoxes` lê as duas
colocações do pacote. Nas 9.082 visitas ativas coincidiram ação,
imagem, posição com frações e centro e dimensões do receptor.
Foram 75 testes de motor e 24 controles de CPU. X fica sem colisão
na comparação para não interromper as trajetórias. Restam testar
a destruição em voo e comparar a composição final na água.

## B331 e B333 · corredor de Vile

O percurso pelo checkpoint 1 distingue o degrau na posição 2424 da
falha de câmera. Com saltos na parede, X transpõe o degrau e cruza a
segunda porta. Antes da correção ele chegava a 2733 com a câmera
ainda presa entre 2560 e 2816. Faltava carregar o evento 47 do
pacote, tipo 2, ID `$0C`, em (2688,1392).

Em B333 o evento mantém o limite anterior até X atingir 2688. Aí
escreve 3840 como máximo do canto esquerdo, ou 4096 na borda
direita da tela de 256, e sai. Antes do limiar, o estado dois pode
pedir o grupo dez uma vez. `test_x1_fortress_corridor.py` confere
`$88:EBBA` com quatro estados em 2687, 2688 e 2689.
`X1FortressCorridorCameraFollowsXAfterTheSecondDoor` chega a 2864
por comandos de movimento nos dois modos de alocação. Um terceiro
caso injeta o estado de armadura destruída antes do limite e confere
o grupo. Isso não valida a luta ou o retorno espontâneo da sala.

Na B331, a conversa anterior à primeira porta agora depende
do evento 37, tipo 1, ID `$41` em (2251,1301) e da criação dinâmica
de `$66/00`. O marcador 45, `$66/06`, dá início aos sons da batalha
fora de cena depois da porta (B332). Os dois caminhos têm testes separados.

Para reproduzir a ordem, executar `test_x1_fortress_pursuit.py`.
As três provas usam a CPU com sinais de janela controlados. Só
iniciar em Y = 1439 com contato de chão e progresso zero. A partir
daí, o evento pousa em 35 e pede o parceiro em 101. A primeira
atualização do parceiro ocorre na visita seguinte. O contato com o
chão em 122 muda sua pose em 123. Na visita 131 o pedido de mensagem
é `$15` e o retrato é a variante 8. Neste controle, o sinal de janela
baixa em 175. As corridas começam em 237 e 257, com liberação de X
em 293. A duração da janela depende do jogador. Esses tempos
delimitam o teste e não devem virar uma espera fixa no motor.

No motor, o marcador aguarda também o fim do teletransporte de
chegada. No checkpoint 1 o chão é detectado antes do fim da animação.
Substituir a pose ali deixava X em (2176,1439) mesmo com a entrada
liberada. Os testes `X1FortressAmbushIntegrationTests` conferem a
pose e o som $0E em 103, a mensagem e o retrato, a fuga e os 56
passos entre o primeiro deslocamento de Vile e a liberação. Os dois
modos atravessam as portas. A espera extra de 120 visitas foi testada
no controlador. Repetir a aproximação desde a base da escada em
partida, inclusive com o grupo de inimigos cheio e com carga de tiro.

## B66 e B233 · chuva de blocos na sala dos monitores

A [entrada](b66-scanner-admission.md) e a [sequência de referência](b66-scanner-blocks.md)
separam o evento 59 da mira. O tipo 0/$15 ocupa um dos 16 espaços de
itens, começa em (3960,400) e acompanha os alertas. O tipo 3/$41 é
criado durante o jogo e ocupa um dos espaços de inimigo. O contador
de filhos e o bloqueio de coluna não terminam juntos.

O controle de colunas reproduz a primeira sequência. A cada visita são
sorteados seis valores distintos, inclusive com seis quedas ativas.
O primeiro candidato fora dos limites, já ocupado ou cheio impede
o uso dos seguintes naquela visita. Testadas as 65.536 sementes.
Para as 65.406 que terminam, bastam até 16 sorteios. As outras 130
entram em ciclo. A proteção nesses casos evita prender o jogo em um
estado salvo artificial.

| Visita da referência | X das admissões | Efeito |
| ---: | --- | --- |
| 402 | Nenhuma | Primeiro valor fora da área |
| 403 | 4240 | Y inicial 1472, duas etapas de seis pixels |
| 407 | 4272 e 4304 | Duas colunas aceitas |
| 408, 410 e 411 | 4208, 4336 e 4368 | Seis quedas em andamento |
| 448 | 4272 e 4304 | Primeira cópia de mapa, quatro quedas e seis colunas bloqueadas |
| 449 | 4272 e 4304 | Completa a fileira de baixo e libera as colunas |

Os nove testes iniciais conferem os sorteios e a cópia no mapa
empacotado com ambos os modos de alocação. A primeira escrita copia
o mapa 275 de (4264,2231) para (4264,1719), mantendo a origem.
As poses usam o grupo $77. O recurso $79 envia 64 blocos seguidos
e dois pares espaçados por uma linha. A CPU encontrou 1.000, 932,
794, 972 e 1.020 pixels opacos nessas cinco poses. Os quatro testes
de referência incluíram 1.655 visitas, 108
criações e 87 incrementos de altura. Esses totais são da CPU.

O evento 59 agora entra com o checkpoint 1 de Centipede, permanece
ativo durante a descida e sai em X 5336. A variante final não recebe
o evento. Na fase empacotada, a entrada direta na sala evita os quatro
alarmes anteriores. Por isso as seis colunas diferem da rota de CPU.
O teste de integração compara as cinco poses renderizadas e as células
de cada queda com a origem correspondente nos dois modos de alocação.
A verificação independente com as sementes da CPU mantém os X da
tabela e confere os mapas 275, 270 e 271 em três fileiras sucessivas.

B233 passa a entrega com limites. B66 continua parcial.

### Percurso a partir do checkpoint 1

A CPU e o motor percorrem as mesmas entradas, com semente $634B e relógio
inicial zero apenas na preparação. `test_x2_scanner_blocks.py --replay` e
`X2CentipedeBlockStageTests.CheckpointOneAlarmsFallingBlocksAndScans`
conferem um resumo SHA-256 das 666 visitas de 36 a 701. Para cada visita
entram X, Y, esquerda e topo da câmera e RNG em palavras little-endian,
seguidos por HP, capturas, alarmes, relógio e número de blocos ativos em
bytes e os pares de coordenadas dos blocos em palavras ordenadas.

O Scrambler resolve o contato após se mover (t133) e preserva +$2F
após sondar o terreno em $02:B550. Os alarmes ocorrem em 186, 227,
259 e 260. A primeira alocação em 403 também avança na visita de criação.
A caixa dos blocos inclui a borda no contato de 435. As quebras em 449 e
485 usam a posição pedida antes da correção horizontal e respeitam a
invulnerabilidade de X. Na captura pela mira a câmera fica em X 4139,
o contador marca um em 602 e X sai com 14 HP em 618. Os dez testes
de CPU incluem a repetição da rota.

[Atualização de 02/01](prioridades-2027-01-02.md#b66-e-b233--sala-dos-monitores).
A divergência em 702 descrita abaixo foi corrigida no controle nativo.

Resultado anterior. Depois do pouso em 700 e do pedido de salto com dash
em 701, a CPU chega a X 4518 e o motor a 4520. Comparar os valores
horizontais 376 e 885 a partir de $08:BBB8, $08:99B9 e $08:B9C8.
A segunda captura ficou em 1555 na CPU e 1505 na execução observada
do motor. Ainda conferir a carga, a disputa por vagas, as demais miras
e a duração da proteção. O contador de proteção não entra no resumo.

## B237 · teletransporte de Magna Centipede

O comando $0B não reduz o sprite inteiro. Ele distribui os pixels
ao redor de (20,28) em uma área de 40 × 56. A posição calculada
seleciona um bloco e uma linha. Cada escrita desloca o conteúdo
dessa linha e insere a nova cor pela direita, inclusive o índice
transparente. O grupo $42 mostra apenas os blocos previstos na
montagem de 11 peças com cauda ou 8 sem cauda. No último passo
da saída há 25 pixels coloridos no resultado com cauda e 20 chegam
à montagem. Sem a cauda são 18 e 14.

O XSharp prepara os 61 passos de cada pose a partir dos dois
recortes existentes na textura temporária. Preserva os índices
0–100 das outras animações. As poses novas usam a origem (7,35).
`test_x2_centipede_teleport.py` executa a página da referência e lê as
montagens em $0D:97BE. `X2MagnaCentipedeTeleportTests` compara a saída
indexada da fase nos 122 quadros (273.280 pixels). A chegada começa
no passo 60. A saída envia 0–59 e o retorno percorre 58–0 de dois
em dois. Sem transferência, manter o último passo até a próxima pose.
Faltam verificar no dispositivo a prioridade, a paleta durante dano
e a latência das sete cópias quando a fila de vídeo está ocupada.

## B290 e B289 · água e recifes em Launch Octopus

B290. Os marcadores 1 e 28 ($27, família 1) nos pontos (128,352)
e (4128,352) agora ativam a ondulação uma única vez. O segundo ponto
também funciona quando o jogador começa pelo checkpoint. O controlador
$80:F50E e a tabela $86:DFA1 deixam intactas as primeiras 760 linhas
de BG2. Depois disso, cada faixa de 16 linhas desloca a leitura entre
zero e três pixels a cada quatro visitas. O ciclo dura 64 visitas.
O primeiro plano não participa. Os caminhos DX9 e SDL aproveitam o
deslocamento por linha já existente.

A bateria de 36 testes incluiu o resumo das 43.008 linhas de 192
visitas, com a câmera de BG2 em 591, depois movendo quatro pixels
por visita até 847 e finalmente parada. Oito testes de referência
passaram. Falta conferir a imagem composta nas duas saídas, incluindo
o limite inferior e a primeira transferência.

B289 continua em teste. Quatro testes cobriram 42 posições de câmera
entre X 1488 e 4400, em Y 511, 543 e 544. Nos dois planos, as filas
de transferência e os blocos descomprimidos concordaram com a leitura
da fase, inclusive nos índices de paleta, prioridade e espelhamento.
Esses pontos ainda não reproduziram as emendas. Verificar a troca de
paleta e a composição durante o percurso contínuo antes de fechar.

## B285 · retorno de Sigma Virus ao centro

A transparência entre as linhas é compatível com os dois planos
produzidos pelo CX4. O índice zero não desenha cor sobre o cenário.
A referência `test_x2_room_effects.py` parte da derrota da primeira
forma, aplica o golpe e lê os dois comandos em $1E28. O bit de BG3
fica desligado em 435–494. Na visita 495 o rosto reaparece em
(3712,3456) com um segmento da cabeça e os 31 da mandíbula. O rosto
chega aos 114 segmentos em 608. A última escala visível é 1 em 995.
O plano volta a ficar oculto em 996.

Os 501 pares de comandos incluem 384 combinações distintas. Os
programas do CX4 executam as duas listas sem apagar a primeira.
`X2SigmaVirusControlTests` confere o resumo dos ângulos, escalas
e comprimentos e, separadamente, o dos 1.154.304 bytes em ordem de
blocos. Os dois coincidem. Em `X2FinalRouteTests`, quatro poses
das rotas com captura de quadros conferem cada faixa emitida,
a origem na tela (80,79) e as cores $0417, $6888 e $0411. Essas
verificações passaram no código existente. Falta comparar o quadro
composto no dispositivo com a mesma fase, inclusive a latência de
transferência e os cruzamentos com os sprites.

## B307 · esteira de Flame Mammoth

As nove saídas da fase 04 entram pelo evento de tipo 2, ID $1C.
As seis iniciais, em Y 523, usam parâmetro 3 e tentam nova emissão
após 143 atualizações elegíveis. As três da região das prensas, em
Y 265, usam parâmetro 0 e intervalo de 240. O temporizador espera
enquanto a separação em qualquer eixo for menor que 40 ou houver quatro
objetos ativos. Se o banco de inimigos estiver cheio ao tentar emitir,
consome o intervalo sem sortear a variante. Ao retornar com a câmera,
o marcador recupera o parâmetro original.

O [roteiro da fábrica](b307-factory-chute.md) descreve a região das
prensas. Para as seis saídas anteriores, a rotina `entrance` em
`native_x1_factory_chute.py` admite uma coluna por vez com a câmera
128 pixels à esquerda do marcador em Y 512. X fica 104 pixels à
esquerda em Y 680. Os dois valores iniciais de sorteio são os mesmos
da região das prensas. Acompanhar cada variante até a segunda emissão,
incluindo a atualização 143. São 1.716 visitas, além das 2.775 dos
seis percursos com prensa. Os 18 resumos conferem com o motor na
geometria empacotada. A comparação de trajetória fornece o instante
da compressão. O teste de integração verifica esse instante em separado,
com o objeto e a prensa se movendo livremente.

Cada visita usa 17 bytes. Gravar a fase, X e Y em três bytes cada
(fração antes do inteiro), as duas velocidades em palavras, o atributo,
o grupo, a pose sem o bit alto, o material e o ponteiro de colisão em
dois bytes. Todas as palavras têm o byte menos significativo primeiro.
O registro distingue a conversão de colisão da troca de pose posterior.

Repetir os dez testes de `test_x1_factory_chute.py` com a imagem local.
No motor, executar `X1FactoryChuteTests`, `X1Compressor`, `CompressorMotion`
e `CompressorSource`. Passaram 63 casos. O teste de integração confere
os quatro disparos, a visibilidade das duas variantes e os três tempos
de cada prensa na tabela de referência. X acompanha a carga em Y 380 e
pode saltar das duas laterais. Os testes de câmera cobrem a margem de
64 pixels e a saída a 65, com e sem limite de espaços.

Falta conferir a passagem completa desde a entrada, a ordem com vários
objetos sob uma prensa, o dano sob uma carga em queda, os efeitos de
impacto e a cor ao cair no material $33. A comparação dos atributos
não confirma o resultado final de cor no dispositivo.

## B309 · inimigo da escada de Flame Mammoth

A [investigação de cores](b309-factory-colors.md) localizou as duas
transferências do recurso $15. A preparação de Rolling Gabyoall usa
os primeiros 576 bytes em blocos de 320 e 256, com a paleta $0026 no
banco 5. Na pose 2 passam a aparecer 302 pixels opacos, antes eram 12.
O teste de textura confere o resumo SHA-256 do conjunto. Na fase 04,
`X1RollingGabyoallStageTests` verifica a contagem de pixels nas oito
poses em ambos os sentidos, nos sete pontos, com câmera reposicionada.
Os seis emissores $4C e as gotas $1F usam o grupo $0D e o recurso
$06 com a mesma paleta. A gota é criada na visita 58, aparece na 59
e começa a acelerar na 60. O teste da fase compara a área opaca de
14 poses e acompanha a primeira dupla com e sem limite de espaços.
O impacto verifica o material oito pixels abaixo antes de avançar,
corta o dano nesse instante, pede o som $56 uma vez na visita 14
do impacto e libera o espaço na 35.

| Posição X | Visita do impacto | Y com fração |
| ---: | ---: | ---: |
| 5760 | 89 | 699,75 |
| 5952 | 84 | 666 |
| 6144 | 84 | 714 |
| 6592 | 78 | 665,75 |
| 6752 | 84 | 698 |
| 6880 | 84 | 698 |

Com os oito espaços de projétil ocupados, o sorteio continua e o
emissor tenta novamente após 97 ou 135 visitas. Nove testes da
referência e 23 do motor passaram. Conferir a travessia contínua,
o contato em veículo e o áudio no dispositivo.

## B310 · borda das plataformas pequenas do Eagle

A [referência da CPU](b310-airport-returns.md) separa o apoio de
30 × 12 pixels, centrado 13 pixels acima do pivô, do contato lateral
de 46 × 10. A plataforma usava 48 × 10 para o apoio. Agora a distância
horizontal entre o centro de X em pé e o pivô pode chegar a 21 pixels.
Ao passar a 22, X ainda recebe o último deslocamento da plataforma e
perde o apoio. O contato para saltar da lateral alcança 29 pixels.

O teste `CircuitCarriesTheLastStepButCannotSupportXBesideTheRail`
ativa os dez circuitos da fase com câmera em (464,1040). Segue X
na borda de duas plataformas, uma subindo e outra descendo, nos dois
modos de alocação. Sem voo, a saída é forçada em um pixel. Os testes
de quina, lateral e parte inferior isolam a atualização da plataforma
em ambos os lados. As 19 verificações de CPU passaram em
`test_x1_airport_returns`, `test_x1_platform_contacts` e
`test_x1_crossing_platforms`. Repetir a saída por comando do jogador
e verificar o salto de parede em movimento.

A segunda fortaleza reutiliza a forma do circuito em `$86:DB98`.
A verificação antiga ainda esperava o topo em −18. Agora
`FortressPlatformsUseTheirOwnDeckAndPivot` verifica a área de 30 × 12
e o topo em −19 sem deslocar a imagem. As duas fases passaram.

## B311 · som do vidro na torre do Eagle

O impacto de um tiro simples nas duas janelas pede `$11` seguido de
`$1B` no mesmo quadro. Com os 31 espaços de efeitos ocupados, só fica
`$11`. A passagem abre nos dois casos. A CPU usa o lado para espelhar
os cacos, mas em `$87:B6C6` substitui o seletor pela coordenada X.
As duas janelas geram o efeito em (1912,604). Na janela esquerda, o
som precisa tocar mesmo com os cacos fora da câmera.

Execute `test_x1_airport_glass.py` com a referência local e filtre
XSharp.Tests por `X1Airport` e `AirportPellet`. Os testes reposicionam
X e a câmera após READY e usam o gerador da fase, um tiro e um canal
mudo com o banco Common, nos dois modos de alocação. A animação
usa as poses 6 a 9 do grupo `$7E` durante oito quadros. Falta ouvir
o volume e a posição do efeito no Windows.

## B312 · inimigos nas plataformas de Eagle

A volta de uma plataforma vertical após dez atualizações fora da
margem de 64 pixels permite criar um Flamer de 6 HP. O motor consome
a tentativa mesmo quando os 15 espaços estão cheios ou ainda há um
corpo ou uma chama. Ao reutilizar uma vaga, a primeira posição vem
do registro anterior. No passo seguinte o Flamer segue a plataforma
a 19 pixels acima dela. Na queda de X, o congelamento da física pode
deixar uma diferença de um pixel durante a morte. O teste de movimento
mantém X em voo para isolar a subida, a espera e a descida da plataforma.

Filtre XSharp.Tests por `X1AirportPassenger`. Sete casos passaram.
A travessia com a câmera seguindo X parte de (1400,779) e aciona
o script original nos dois modos de alocação. Aparecem doze
plataformas e há inimigos visíveis em X1968, X2624 e X3120.
O grupo inteiro sai após cruzar X3424. Testes isolados também
derrubam o passageiro sem apagar a plataforma, mantêm as duas
chamas restantes e conferem a próxima oportunidade de retorno.
A [referência de CPU](b310-airport-returns.md) cobre os dois sentidos.
No retorno de X3500 até antes de X1480 pelo mesmo script, há
passageiros visíveis em X3120, X2624 e X2128. Falta repetir sem voo.

## B318 e B320 · bolha e derrota de Thunder Slimer

Com a energia ligada, a [bolha](b318-slimer-shell.md) fica na camada
alta do segundo fundo, sobre a parte baixa do cenário. Na composição
por software, somente os pixels sobre objetos recebem a soma saturada
em cinco bits, com a metade da intensidade ou completa. A amostra
`$214C` e `$14A5` dá `$18E8` e `$35F1`. Os tiros usam OBJ 5, prioridade 3.
O caminho sem leitura dos pixels mantém a ordem aproximada das camadas.
Falta comparar o quadro completo e esse caminho na GPU.

Em XSharp.Tests, filtre por `Slimer`. Na fase, X parte de (2880,708)
com voo e invencibilidade. A descida aciona a troca de página e a
entrada da sala prende o fundo em (−56,1048). Para isolar a derrota,
o teste aplica o estado letal, o relógio e a semente após o impacto.
Nos dois [casos de CPU](b320-slimer-collapse.md), com relógio 198 e 199,
a bolha se deforma e some em faixas até a atualização 36 e 37.
O corpo continua piscando até soltar o fundo em 276 e 277. Os testes
conferem cada criação e pedido de som na [lista de efeitos](b320-slimer-effects.csv).
São 69 fragmentos e 38 explosões por caso. O primeiro pedido de explosão
pode coincidir com o da derrota. Ainda falta conferir o impacto por
tiro real, o áudio no dispositivo e os pixels da distorção durante a luta.
As referências locais usam `test_x1_slimer_shell.py` e `test_x1_slimer_collapse.py`.

## B234 · sinal da mira em Magna Centipede

Em X2, $03:C51C na captura e $03:C762 na apresentação do Raider Killer
chamam o mesmo consumidor em $03:C5FA. O marcador da pose 10 pede $75
em $03:C602. O motor agora solicita os dois pulsos em `Song-13`, sem
repetição nos demais quadros. As visitas da espera são 29 e 47 no nível
zero, 33 e 51 no nível um e 37 e 55 no nível dois. A apresentação usa o
último par e mantém a contagem de capturas. Fugir antes da trava é silencioso.

`test_x2_scanner_cues` executa os dois caminhos e confere os bytes da fila.
`X2RaiderKillerTests` mede os pedidos, poses, liberação e fuga no motor.
Falta ouvir a reprodução no dispositivo com o banco de efeitos instalado.

## B293 · som das colunas de Launch Octopus

$81:F543 testa os quatro bits baixos de $0B9C antes de decrementar o tempo
da fase 4. O controlador das quatro colunas envia um único $75 centralizado
quando os bits são zero. A primeira e a última visita ativa participam da
regra. Fora da região, na preparação e depois do recuo não há pedido.
O teste `test_native_x1_stage01_columns` verifica $75 e o parâmetro zero
na fila. `X1WhirlpoolTests` cobre dois alinhamentos do relógio e a fronteira
6143/6144. Conferir em áudio real se a sequência se mistura bem à fase.

## B294 e B295 · navio na superfície de Launch Octopus

**B294.** As duas páginas já chegavam ao plano de fundo, mas os blocos
de baixa prioridade do mar cobriam o casco. Ao pousar em X=5440, a prova
de composição encontrou 10.255 pixels opacos no plano alto de BG2. Só 150
mudavam ao desligar a camada na cena completa. Agora o plano alto de BG2
é desenhado sobre BG1 baixo enquanto o controlador do navio está ativo.
O teste compara a mesma cena com e sem BG2 e exige ao menos 9.000 pixels
alterados dentro da área do navio. Os atores e a água continuam na composição.

**B295.** A rotina $84:9C0E conta o contato exato como um pixel.
$82:D7D0 desconta esse pixel ao empurrar X por cima ou pelo lado.
O tratamento anterior ignorava a borda comum e perdia o apoio entre
quadros. No pivô (5472,392), X em pé alcança o casco em Y=391, de
X=5358 até 5586 inclusive. O teste `test_x1_launch_departure` confere
os limites, o deslocamento e os bits de contato do processador.

`X1WreckStageTests` usa a fase 01 a partir do primeiro checkpoint.
Reposiciona X depois de Anglerge, admite o navio pela câmera e parte de
Y=320 para a queda sobre cada superfície. Com invencibilidade, X permanece
apoiado durante 135 visitas, caminha e salta. Cobertos o casco, a ponte e
os lançadores. A prova de saída após o naufrágio continua passando.
Repetir desde a coluna sem reposicionar X, com dano e leitura de tela em
Direct3D 9, inclusive durante o afundamento.

## B325 · canhão retrátil na torre de Kuwanger

A transferência $86:F45E distribui os 23 blocos de $63 em duas linhas.
O carregamento usa os destinos 0–11 e 16–26 para compor as dez poses de
$69 na textura de cada peça. Os pivôs, os índices e o disparo permanecem.
Em $80:F563 o pequeno objeto $38:03 entra na frente das duas peças na
lista de sprites. O cenário cobre seus dez quadrados de 16 × 16. Em vez
de desenhar a máscara, o motor recorta as duas peças das oito posições
voltadas para a direita no limite 1568 enquanto o pequeno objeto está vivo.

`test_x1_slide_cannon_mask` confere a ordem, o tamanho e a prioridade nos
conjuntos 5–7. `X1SlideCannonPresentationTests` compara os pixels das dez
poses e mede a parte exposta na fase 07. Na visita 156 são 29 pixels do
canhão e 61 da base. Sem a máscara, ambos aparecem por inteiro. Repetir
`--x1-slide-cannon` em Direct3D 9 para verificar as imagens apresentadas.
O recorte se limita às peças deste marcador nas posições originais.

## B314 a B317 · embarque e entrada de Eagle

A [referência de CPU](b314-airport-scene.md) e os seis casos de
`X1AirportBoardingStageTests` distinguem o transporte da rota superior.
Os testes carregam a fase 05 no checkpoint 1 e posicionam câmera e X após
READY, com proteção contra dano e nos dois modos de alocação.

* B314. O desenho do transportador usa a orientação do atributo $40,
  preservando o deslocamento de cinco pixels do contato. A contagem de
  pixels opacos à esquerda nas visitas 0, 4, 8 e 12 é 1793, 1703, 1631 e
  1559. À direita são 501 em cada caso. Última visita visível em 160.
* B316. X era carregado em FALL até a visita 410. Agora entra em STAND
  na visita 1. A indicação de passageiro permanece nas visitas 0 e 1,
  desaparece de 2 a 16 e retorna na 17. O teste acompanha até a 410.
* B315. O painel tem prioridade 3 sobre o cenário alto. Na rota superior,
  durante as 75 visitas da travessia a passagem deve ficar aberta, com
  as seis células altas 365, 378, 378, 367, 380 e 392 sem colisão.
  O teste verifica o fechamento e a remoção dos canhões e tiros.
* B317. Os canhões 98 e 100 permanecem ativos fora da câmera até a
  limpeza. Destruídos, não reaparecem ao rever a coluna. O carregamento
  da fase permite nova admissão. A mudança vale apenas para as posições
  da fase 05.

Faltam vídeo e percurso contínuo das duas rotas desde a entrada da fase,
com combate, inclusive o contato de X ao passar do transporte para o navio.

## B296 · sobreposição do dragão de Octopus

Nos eventos 46 e 52, a [inicialização](../native-code/x1/x1-event-14.md)
escreve 4 em +$12 da cabeça, dos seis elos e da cauda. Na primeira visita
com a cauda visível (128 e 434, respectivamente), `test_x1_terminal_segment`
confere a lista de objetos com a CPU. A ordem vai de $0E68 a $1028 em
passos de 64, com prioridade 2. A fila 4 deixa X à frente do dragão.
O motor agora desenha da cauda até a cabeça nos dois perfis. Quatro
casos de `X1UtuborosUsesItsOwnEventPool` conferem as oito peças.
Falta conferir no vídeo as curvas com X sobre o corpo e a reutilização
de posições durante o combate.

## B299 · areia na aparição superior

O evento $12 faltava nas duas transições do dragão. A [rotina da CPU](../native-code/x1/x1-event-12.md)
e `test_x1_stage01_emitter` situam as origens em (6400, 752) e (6400, 695)
nas visitas 4 e 280 do caso controlado. O emissor ocupa o mesmo banco de
16 eventos da câmera e expira 120 visitas depois. Antes de expirar tenta
criar uma partícula $20 nos múltiplos de oito do relógio compartilhado,
com deslocamento de 0 a 31 pixels para a direita. O movimento começa
na visita seguinte. Ausência de espaço para o evento não bloqueia o mergulho.

Nos dois perfis, com semente zero e câmera em (6272, 496), os testes de
`X1Utuboros` verificam 15 emissões de 8 a 120 e 14 de 288 a 392. O primeiro
grão da primeira série começa fora da imagem e o da segunda fica visível.
A rota horizontal não emite areia na aproximação. Conferir o resultado
no dispositivo com a câmera em movimento e outras sementes.

## B300 · areia sobre os elos, em teste

`X1UtuborosStageTests` carrega a fase 01, fixa X em (6400, 608) sem
colisão e posiciona a câmera em (6272, 496), depois em (6400, 536).
O teste desenha uma peça por vez, sobrepõe o plano alto e compara os
pixels que mantêm a cor. Assim o elo vizinho não esconde o trecho medido.

Na saída, na visita 420, os elos 2 a 5 conservam 768/768, 667/768,
39/768 e 0/477 pixels. Na descida, o elo 6 passa de 93/492 na visita
660 a 0/492 na 670, enquanto a cauda conserva 908/1312. Na 680 ainda
aparecem 360 pixels da cauda. O caso reproduz o aspecto do relato.
Na visita 670, a CPU envia as duas peças com prioridade 2 em
(6593, 708) e (6593, 684). A comparação do plano alto no motor explica
o desaparecimento observado nesse recorte. Falta medir a transparência
por pixel no plano original e conferir o vídeo com a câmera livre.
Preservar a cobertura do terreno enquanto a diferença não for isolada.

## B306 · recuo e contra-ataque de Armadillo

A [comparação anterior](b306-armadillo-rebound.md) identificou contatos
repetidos. A 80 pixels o tiro médio causava três impulsos e o carregado,
quatro. A posição de disparo ficava 12 ou 16 pixels distante da inicial.
A defesa agora registra o ponto de contato na própria visita e impede
novo acerto. O tiro médio ou carregado se desloca para esse ponto na
atualização seguinte e a vaga fica livre na 15ª visita após o contato.
O tiro comum usa o desvio próprio. A transição para espera recarrega a
pose 11 com duração 20 duas vezes, como no [relógio da CPU](b306-armadillo-clock.md).

`test_x1_armadillo_rebound.Rebound.test_current_weapon_pass_matches_guard_recoil_and_launch`
compara o motor compilado com a CPU, usando `XSHARP_TEST_CURRENT_BUILD`
apontado para o diretório Release de XSharp.Tests e a imagem local de X1.
A comparação cobre 2.136 visitas de 32 casos sem intervenção. Parte de
espera ou rajada, nos dois lados, com tiro comum, médio e cheio.
Inclui falhas de defesa a 80 pixels e cargas a 79 e 81. Os testes
comparam os campos de contato enquanto existe uma vaga que já recebeu
um impacto. Antes do contato os bytes antigos dependem da alocação.

Na defesa bem-sucedida os tiros carregados causam apenas quatro pixels
de recuo. Os oito disparos saem 109 visitas após o contato. O tiro comum
não inicia o contra-ataque. Defesa falha deixa 31 HP. A ausência da
rajada relatada em R159 não se reproduziu aqui. Verificar uma luta
contínua, em particular [a onda com melhoria do braço](b306-armadillo-order.md)
a 54 e 55 pixels, a guarda durante a rolagem e a fase sem armadura.

## B308 · prensa de Flame Mammoth

A [rotina de desenho](b308-factory-press.md) restaura a coordenada
antes de montar os quadros. Foi removido o segundo deslocamento de
48 pixels no desenho. A placa mantém a sondagem a 48 pixels do pivô.
`X1CompressorStageTests` carrega a fase 04 com alocação nativa e posiciona
a câmera em cada prensa, com X sem colisão. Mede o último pixel opaco
e o limite da colisão em Y 310 no repouso. A borda termina em 431 nas
posições X 4576 e 5232 na visita 43 e em 399 nas posições 4818 e 4978
na visita 39. As esteiras começam em 432 e 400. Com o
[ator $2A de B307](b307-factory-chute.md), as prensas em 4576, 4818 e
4978 param seis pixels antes. Os pivôs terminam em Y 361, 329 e 329
para as duas variantes. Conferir a subida e a descida com passageiro.

## B326 · Dodge Blaster perto da escada de Kuwanger

O marcador da direita (1496,416) nasce sobre a parede. No motor, a
tentativa de descer meio pixel terminava meio pixel acima, mesmo sem X
atirar. O teste em (1490,416) confirmou que a causa era o encaixe.
A busca de parede e os deslocamentos verticais agora usam a colisão de
terreno `$86:C940`. O indicador `+$2F` começa em `$FF`. Começar em zero
antecipava o chão de Y465 para Y462. As plataformas móveis também
deixaram de deslocar o canhão lateralmente ao passar por ele.

Execute `test_x1_dodge_blaster.py` com a referência local e filtre
XSharp.Tests por `DodgeBlaster`. A CPU testa a entrada pelos 13 marcadores
e o movimento na escada. O motor verifica os encaixes nas fases 7, 9 e
10 e o evento da escada com câmera fixa em (1280,336), voo e invencibilidade.
Com X em (1420,530), o inimigo desce até alternar entre 465 e 465,5.
Ao mover X para Y350 na atualização 110, ele sobe até 398 e 398,5.

Quando X dispara a menos de 32 linhas da altura do canhão, é esperado
que ele se afaste por 16 atualizações. O teste com tiro em Y446 o leva
de Y430,5 para Y398,5 e depois a Y399. A pose restante de um tiro anterior
fora do alcance não ativa a esquiva. A indicação do motor marca o pedido
da pose. Falta comparar armas sem pose, bloqueio por falta de vagas
e o trajeto sem reposicionar X.

## B327 · armadura de X no veículo verde

O piloto de X1 usava só o desenho azul. Agora o capacete, os braços
e o peitoral acompanham o equipamento atual atrás da cabine.
As botas ficam ocultas. Sem equipamento visível, permanece o desenho
azul original. O relógio do piloto é independente do veículo.

Filtre XSharp.Tests por `X1Pilot`, `X1Boarding` e `RideArmorPilot`.
Os 23 pivôs de X1 conferem com a montagem `$6A`. A comparação entre
o piloto e a silhueta do atlas cobre as duas direções, inclusive
embarque, salto e soco. O teste de desenho com a partida importada
verifica os pedidos de renderização para 24 combinações de direção,
família e peças sem avançar a animação. O teste das silhuetas compara
a máscara opaca, sem afirmar equivalência de cores. Falta comparar
as imagens com a cabine durante o embarque e o desembarque na fase.

## B344 · ordem de desenho do Octopus

Na fase 01, o corpo estava no plano 0, X e as explosões no plano 1
e a fumaça no plano 0. A fumaça da derrota agora usa o mesmo plano
de X e das explosões. Na revanche da fase 11, todos usam o plano 0.
A fila do Octopus passa a ser explicitamente `$04`, atrás de X, das
explosões e da fumaça. Antes do ajuste, a revanche observada já
desenhava as explosões à frente, mas colocava o corpo à frente de X.
A ordem dependia de qual objeto havia sido inserido primeiro.

Os filtros `X1Sigma3DefeatTests` e `SigmaThreeBosses` verificam as
listas reais nas duas fases com o perfil estrito, a reutilização
da vaga baixa e ordens distintas de inserção. O teste de fase usa
a porta real e um golpe simulado da coluna 27. A
[análise da CPU](b344-sigma3-defeat.md) mede também a sobreposição
da água. Ainda falta confirmar o resultado final com a água no
renderizador Windows e a sequência no perfil comum.

## B345 · tromba do Mammoth

A tromba presa agora copia a transformação de cor e a transparência
do corpo. O perfil estrito retira os dois da tela em u374, contando
o impacto como u0. No perfil comum, o último alfa visível é 9 em
u444 e a tromba libera a vaga em u445, quando o corpo fica
transparente. Antes ela permanecia opaca até o fim da sequência.

A queda da tromba cortada começa no quadro seguinte ao corte.
O perfil estrito mantém o movimento no golpe fatal e no passo
seguinte, retomando em u62. A saída usa o contador lógico e as
margens da câmera nas visitas ímpares. Filtre XSharp.Tests por
`X1Sigma3DefeatTests`. Os testes entram pela porta das fases 04
e 11, simulam os golpes das colunas 13 e 27 e medem o resultado
no motor. Na revanche o teste posiciona X antes da porta.
A [análise histórica](b345-mammoth-trunk-clock.md) descreve o
comportamento anterior. Resta comparar as capturas finais e o
corte durante a derrota com a física comum.

## B37 e B38 · paredes de Slidame

No poço 40 da fase 09, a correção contra o teto acontecia antes do
empurrão dos segmentos móveis. Com quatro saltos, o primeiro desvio era
de dois pixels na visita 43 após o contato inicial. A partir de agora,
a atualização dos dois lados ocorre após o movimento de X e antes da
verificação final do teto. O passo do chefe usa o resultado já calculado.
O contato superior também vale para a decisão de subida seguinte.

Para repetir, execute `python -B tools/parity/test_x2_slidame_order.py --replay`
com a referência de X2 e filtre XSharp.Tests por `Slidame`. A
[análise da ordem das colisões](../native-x2-slidame-order/README.md)
descreve a falha antiga. O teste
`MovingBanksPushBeforeTheCeilingOnRepeatedWallKicks` prepara o jogador
à esquerda do poço com 16 HP, fixa a câmera e avança 280 atualizações
até o primeiro contato. Depois, mantenha Esquerda e Salto e solte apenas
Salto nas visitas indicadas, por uma atualização de cada vez.

| Solturas | Amostras antes de perder a vida | Contato letal | Posição final em unidades de 1/256 px |
| --- | ---: | ---: | --- |
| 25, 46, 58, 70 | 77 | 77 | 229824, 733908 |
| 45 | 80 | 80 | 229376, 736828 |

Posição e velocidade antes da morte conferem em ambos os modos de
alocação. Na visita letal, os testes comparam posição e vida. O motor
já zera a velocidade, enquanto a CPU ainda conserva o valor de entrada.
A rota da escada mantém os 16 HP e o salto de saída após a parada das
paredes. Restam essa transição de morte, a aproximação sem preparação
do poço, as outras rotas e a composição visual das emendas.

## B209 a B214 · Wire Sponge

* **B209 e B210**. Na marca de lançamento da fase, o gancho avançava
  34 pixels antes da hora. O motor agora visita o gancho de guarda,
  o dono e os elos na ordem de $00:CEAB. Ao inverter, $03:EE22 escolhe
  $06 diretamente. Os dez elos retornam juntos a partir da visita
  seguinte, sem aguardar que o contador de extensão chegue a cada índice.
  O [estudo de bordas](b209-b210-sponge-cable.md) e o
  [registro antigo](../native-wire-handoff/README.md) preservam o erro
  anterior. A regressão atual seleciona o giro após a entrada na sala
  da fase. Nos dois modos de alocação, testa as posições do gancho em
  n=0..41, sua saída em n=42 e os elos ativos em n=2..41. A ponta está a
  167 pixels do corpo em n=20 e 21 e a 160 em n=22. Resta comparar a
  composição em movimento e o ataque espelhado na revanche.
* **B211**. A rotina $03:DA3B usa a página do corpo para o seletor
  $26, pose 94. A referência antiga tratava o projétil como um efeito
  elétrico de 36 pixels. O recorte em (705,418) tem 52 pixels opacos
  e usa o mesmo pivô. As 113 poses do atlas, incluindo as dez de haste
  e ponta, conferem com a composição recalculada da VRAM e das paletas.
  Conferir a sequência de crescimento e rotação nas paredes.
* **B212 e B214**. O especial e o dano letal agora geram a explosão na
  ponta da planta. O primeiro disparo comum baixa a vida de 5 para 2.
  A carga do chefe ou um segundo tiro gera uma única explosão com o
  comando $23. As hastes desaparecem. Na CPU, com todos os espaços
  ocupados, ainda ocorre o comando. O teste da fase usa uma semente
  criada por controle, dois tiros posicionados ou a mudança para carga,
  e verifica o efeito e o pedido sonoro. Conferir em partida a saturação
  do grupo, as demais armas e o áudio no dispositivo.
* **B213**. Com a subida selecionada após entrar na sala, os elos da
  fila 8 ficam atrás da ponta da fila 6 e ambos atrás do corpo da fila 4.
  O teste confere o lançamento, a subida, a queda e o recolhimento
  nos dois modos de alocação. O gancho horizontal usa 2 no giro e 0
  durante o avanço e o retorno. Conferir o contato visual com a mão
  no dispositivo.

Para repetir, use os testes de `WireSponge` em XSharp.Tests e, com a
referência local de X2, rode em `tools/parity` o comando
`python -B -m unittest test_x2_bank03_wire test_x2_bank03_wire_order test_x2_sponge_thorns test_x2_sponge_cable test_native_wire_handoff`.
Os dois últimos conservam as observações históricas. A regressão de fase
`GuardHookMovesBeforeTheBodyAndLinksFollowOnTheSameVisit` verifica
as coordenadas do motor atual. O jogador fica invencível na sala
durante os testes dirigidos.

## B297 e B298 · saída do navio de Launch Octopus

O trecho no fim da segunda fileira do convés contém os blocos
531, 531, 531, 532, 533 e 534. A leitura sequencial anterior chegava
a 536, com colisão de espinho no lugar de água. A correção vale para
o cenário de fundo durante a descida e para o primeiro plano no leito
do mar. As quatro fileiras rompíveis usam a quilha em $CD9A.
Só o fundo e os rebotes usam a segunda área em $CDA4.

* Em `test_x1_ship_launch`, parta da derrota em X=5472 e Y=386+51/256.
  O relógio fica fora dos instantes de criação de destroços. Na CPU
  e em `WreckImpactsAndBothDecksFollowTheOceanMapPrograms`, o convés
  muda na visita 60, as quatro fileiras abrem em 134, 162, 191 e 219,
  os impactos seguintes ocorrem em 390, 437 e 466. A transferência
  final ocorre em 467 com Y=1152+243/256.
* Em `X1WreckStageTests`, carregue a fase 1 no ponto 1. O ensaio coloca
  X depois de Anglerge, ativa a varredura de câmera e aciona a derrota
  do navio. A partir daí, X usa comandos normais, com invencibilidade
  para isolar o terreno. Antes, os dois modos de alocação paravam em
  (5592, 1151) com câmera em (5464, 1023). Depois, X passa por baixo
  da parede, retorna à esquerda e volta a sair à direita com salto.
  A câmera acompanha a descida e o controle permanece liberado.
* Repetir no Windows sem invencibilidade, com o combate, as faixas de
  rolagem e o retorno desde o dragão. A prova não cobre a composição
  final dos pixels. Ver também os testes de superfície de B294 e B295.

## B238 · percurso da rampa de Crystal Snail

`X2SnailSlopeStageTests` percorre a fase 6 desde READY com os braços de
X2 e 12 unidades de Speed Burner. O salto vence o primeiro degrau.
A inclinação gera o impulso sem injetar velocidade. Ao passar X=715,
o dash percorre 885+1016 subpixels e a carga 1141+1016. A primeira
atualização de queda usa só 1008. A segunda soma 1000 à velocidade
própria. O tiro inicial e a carga deixam oito unidades. A chama
continua visível até a borda e se apaga na queda. Os quatro casos
cruzam as duas ações com os dois modos de alocação. X usa
invencibilidade para manter o controle durante a aproximação.
Ainda falta conferir a apresentação no dispositivo.

## Spark Mandrill

Os [dois cenários](b321-mandrill-planes.md) e o [estudo da versão anterior](b321-mandrill-profile.md)
separam a programação da entrada, os tiros e a derrota. No pacote da
fase 6, ponto 2, os três testes novos falharam antes das mudanças.
O controle da derrota no perfil estrito já passava.

* **B321.** Antes, a primeira amostra RGB (0, 248, 128) no cenário ficava
  inalterada, enquanto o efeito global tendia a branco. A rotina agora
  subtrai oito unidades por nível com saturação em zero, preservando alfa.
  A cena usa fundo preto. O corpo não aparece na seleção da pose em t60.
  Os pulsos começam em t61, t100 e t140. O efeito inclui o corpo em t180
  e chega a zero em t211. Os 32 níveis de teste por atualização conferem
  nos dois planos e no chefe até t212. O teste verifica também que o
  controle de tela inteira não altera as cores. Conferir os pixels finais
  em ambos os encontros e a compilação dos shaders de Direct3D 9.
* **B322.** A montagem usa uma terceira linha de cores em OBJ 6.
  A exportação e o teste de origem cobrem os 96 bytes a partir de
  $85:C840. O teste observa os dois disparos naturais por 120 atualizações.
  A linha do gelo continua separada. Conferir a composição com o corpo
  durante a descarga e ao virar nos cantos.
* **B323.** No perfil X1 comum o segundo passo após o impacto mantinha
  a imagem 3 em vez da 4. A animação do corpo agora avança também nesse
  perfil. A física de X e o tipo de explosão continuam seguindo a escolha
  do jogador. Os testes injetam o dano pendente após a apresentação e
  comparam a pose e a visibilidade em u0–375. Os dois perfis estabilizam
  na imagem 5 em u16 e deixam de desenhar o corpo em u374.

### Revanche no terceiro estágio da fortaleza

A nova regressão de B321–B323 abre a fase 11 no ponto zero, posiciona
X uma vez perto da porta em (1216, 675) e percorre as colunas de câmera
até a sala. Saltar as colunas omite o evento com a alocação original.
A porta fecha com a câmera em (1280, 512). O teste repete os 212 passos
da entrada, compara as cores dos dois planos e do chefe e verifica a
paleta das faíscas tanto na horizontal quanto na vertical.

Durante o combate, X fica invencível e usa o Buster a cada nove
atualizações. O teste aproxima X pelas teclas e observa a barra cair
dos 32 HP até zero. O disparo letal atingiu Mandrill durante a subida
em X1 e durante o impacto em X1Strict. As poses e a visibilidade do
corpo conferiram de u0 a u375 nos dois casos. Os 37 testes focados
passaram. Ainda falta observar o resultado na GPU em ambas as salas.

## Cristais e veículos

* **B238.** Os oito casos falharam antes da alteração. No perfil X2,
  $08:C624 consome a velocidade de rampa da visita anterior e subtrai
  oito subpixels da magnitude. A velocidade de X continua em 885 no
  dash e 1.141 no Speed Burner. O deslocamento adicional de 1.016 é
  aplicado no mesmo movimento, antes da resolução do piso em $00:CF10.
  Sem amostra anterior, a primeira visita só prepara o deslizamento.
  $08:D432 devolve a rampa sobre a base, inclusive no último apoio
  lateral. Ao sair pela direita, o impulso residual cai para 1.008 na
  entrada em queda. A visita seguinte soma 1.000 à velocidade de X.
  O controlador agora inicializa a gravidade em $08/00 sem somar um
  pixel da velocidade vertical retida do Speed Burner.

  As [97 visitas de CPU](b238-snail-motion.csv) cobrem as duas direções,
  com e sem amostra anterior. O teste chama os controladores de movimento
  na geometria local da fase 6 e verifica posição, apoio, queda, impulso e
  velocidade horizontal. A carga, o consumo de munição e a arte da chama
  ficam fora desses oito casos. O [estudo em repouso](../native-snail-slide/README.md)
  descreve a versão anterior.
* **B239.** O bloqueio de movimento do piloto também bloqueava os botões
  de troca. Os testes falhavam mantendo a primeira arma. A Ride Armor
  de X1 e a Rabbit autorizam os ombros com o piloto ainda oculto e travado.
  Verificamos uma troca por pressão, o retorno ao Buster com os dois botões,
  a direção contrária e a arma ao sair. A Ride Chaser e os veículos de X3
  conservam a regra anterior. No menu de pausa, a escolha de Homing
  Torpedo em X1 e Crystal Hunter em X2 preservou o veículo e manteve X
  oculto e com o movimento travado. Comparar o indicador e o traje na tela.
* **B240 e B68.** O último desenho usava a paleta do casco nas duas
  direções. A Rabbit agora desenha o piloto por último. A [referência](b68-rabbit-cockpit.md)
  tem 241 pixels do piloto básico e 256 com todas as peças, dos quais
  118 disputados com a máquina. A composição em memória da fase 6
  confere 12 poses nas duas direções, da entrada na máquina ao primeiro
  ciclo de caminhada. Compara o piloto isolado e a imagem combinada
  pixel a pixel nas áreas do piloto. Há 54 combinações, com e sem as
  quatro peças em cada pose, mais três trajes parciais em repouso por
  direção. Cada amostra usa a mesma posição para ambos os sentidos.
  Conferir no Windows o resultado do desenho final, inclusive salto,
  soco e saída.
* **B241.** O [evento 17, tipo 3, $4F](../native-code/x2/x2-actor-4f.md)
  faltava no registro. Ele testa a área do veículo contra o retângulo
  em (1472, 1208), com raios 64 e 16. A Rabbit ocupada alcança a
  borda em Y 1165, antes da correção de pouso. A rotina emite $2C,
  zera oito células da linha Y 1200 de X 1408 a 1520 e só então
  reserva os fragmentos de X 1504 a 1408 em passos de oito.
  A verificação cobre X a pé, bordas, células vizinhas e filas com
  zero, três e quarenta vagas. O teste adicional da fase 6 começa no
  ponto zero, posiciona X uma vez perto da Rabbit após READY e libera
  os limites de câmera. Com os dois modos de alocação, X embarcou,
  chegou à ponte e atravessou a abertura ainda na máquina. Conferir
  o desenho dos fragmentos e a câmera durante a aproximação completa.
* **B242.** Nos dois eventos de Ostrich, $00:8549 recebe $75 e $03
  no embarque e só $75 na virada. A [fila de som](../native-code/x2/x2-service-008549.md)
  entrega no máximo um comando por interrupção. O mixer tocava duas
  amostras independentes. Agora a auditoria preserva a ordem e registra
  $03 como substituto de $75 no embarque. A virada mantém $75 inteiro.
  Nos eventos 15 e 68, ao começar com o relógio global em zero, o
  primeiro pedido de motor entra na atualização 32 em $00:851E. A CPU
  emite $76 em velocidade comum e $77 com dash. O teste do motor no
  XSharp confere a mesma ordem e o mesmo instante no evento 15.

  Medição de efeitos sem música, com o driver local, contexto Song-17,
  300 quadros de preparação e 90 de observação por ensaio. Em 19 fases
  de início no bsnes-mercury v094 Accuracy a 32.040 Hz, 12 embarques
  ficaram mudos. Nos outros sete, o som durou até 360 amostras estéreo
  (11,24 ms). A virada durou cerca de 1,2 s. Na fase inicial, enfileirar
  o segundo comando junto ou uma visita depois produziu o mesmo PCM.
  O XSharp omite o transitório curto. Falta ouvir no dispositivo e
  conferir o início do motor em movimento com a trilha da fase.
  O teste RideChaserVoiceTests usa o carregador Snes9x do extrator.
  No Cloud ele passou em cópia temporária com a identificação do núcleo
  ajustada para BSNES e o firmware local. Não alteramos o extrator.
* **B243.** Antes o casco permanecia em 10 HP no contato e desmontava
  X imediatamente ao receber dano letal direto. Na CPU é preciso executar
  o jogador depois do veículo para que $0A62 encaminhe o contato a
  $08:DA72. $02:A166 libera a colisão na visita 20. Um golpe de 2 deixa
  8 HP no casco e 16 em X. A proteção começa em 121. Após o primeiro
  desconto o corpo fica visível em 120 e invisível em 119. Dano letal
  inicia dois contadores de 30 em $02:A083. $02:A810 atinge a fase
  terminal na atualização 494 sem interrupções. O jogador pode saltar
  antes disso.

  O teste da fase 7, ponto 1, chega à máquina com o controle para a
  direita e coloca um Road Rider ($47) 16 pixels à frente. O casco
  perde dois pontos, muda de cor por uma atualização e volta à paleta
  normal durante a proteção. Os 15 pares RGB da folha do casco
  conferem com as linhas em $85:B500 e $85:B240. A indexação da
  folha segue a ordem da primeira aparição de cada cor. Reutilizar a
  linha de brilho sem reordenar os índices alteraria os tons.

  Sem obstáculos, o dano letal aciona a linha OBJ 0 na confirmação e em
  mais 30 pulsos. Com o terreno fixo, o teste confere os pulsos até a
  atualização 494 e a restauração da linha 7 nos intervalos. Os quatro
  casos do brilho falharam antes do ajuste. A rotina de contato
  compartilhada exclui inimigos que controlam a própria colisão.

  **Percurso sem intervenção.** Na fase 7, ponto 1, basta segurar
  direita. Nos dois modos de alocação, os dois Crash Roaders do
  caminho reduzem a vida do veículo de 10 para 8 e depois para 6.
  X conserva os 16 HP. Ao atingir a parede em X=2531 sem segurar
  salto, a ejeção retomava o contato com o chão e cancelava a
  velocidade vertical. O motor esperava um novo pouso e mantinha
  X em GOING_UP mesmo em (2537, 5263), sem responder à esquerda.
  A saída de veículo em X2 agora consome o apoio já disponível.
  Os dois casos falharam antes do ajuste. Recuar e iniciar outro
  salto funciona nos dois modos. Ainda falta conferir os adversários
  com colisão própria e a composição final no dispositivo.

## Verificação

### Lote das 19h UTC

A seleção de 5.376 testes em Release passou sem falha nem salto.
Use o filtro de XSharp.Tests com os seguintes trechos de nome, em união.

```text
Slidame WireSponge SinkingShip WreckStage X1Ship X2Fishern SnailSlope
RideChaser PlayerVehicle VehicleLaunch X2RideArmor X3CapsuleDialogue
DopplerCorridor X3FinalRoute LadderGapPhysics X2WallJump X2WallSlide X2PlayerTerrain
```

Os 244 testes de Slidame e Wire Sponge fazem parte dessa seleção.
Na referência local, passaram 31 testes de Wire Sponge e contato da
moto, e dois de Slidame com `--replay`. Para o navio e a intervenção
final, veja `test_x1_ship_launch` e `test_x3_final_intervention`.

Uma recompilação durante a primeira execução geral substituiu uma DLL
compartilhada com o diretório de saída. Os três processos interrompidos
ficaram fora da contagem. A repetição terminou às 19h01 UTC com
a mesma compilação do lote, sem recompilar entre os grupos. No XSharp
`f21a8b3f0` foram 27.587 casos, 29 a mais que às 18h.

| Grupo pelo início do nome da classe | Passaram | Pulados | Falharam |
| --- | ---: | ---: | ---: |
| X2 | 4.656 | 0 | 0 |
| X1 ou X3 | 5.222 | 3 | 0 |
| Demais | 17.703 | 3 | 0 |
| Total | 27.581 | 6 | 0 |

**Rodada das 18h UTC em 01/01/2027.** Os três grupos de XSharp.Tests
usam a mesma compilação Release, em processos separados.

| Grupo pelo início do nome da classe | Passaram | Pulados | Falharam |
| --- | ---: | ---: | ---: |
| X2 | 4.638 | 0 | 0 |
| X1 ou X3 | 5.220 | 3 | 0 |
| Demais | 17.694 | 3 | 0 |
| Total | 27.552 | 6 | 0 |

O inventário por classe e método preserva os 27.534 casos anteriores.
Os 24 casos a mais incluem cinco de interceptação da faísca, um de
composição de Frost Shield e dois da revanche. Com as referências
privadas, a leitura das gravações de X1 passou a enumerar mais quatro
casos e os testes do CF-0 mais 12. Ao todo, 16 dos 22 testes sem dados
na rodada anterior voltaram a executar.

### Rodada das 17h UTC

| Grupo pelo início do nome da classe | Passaram | Pulados | Falharam |
| --- | ---: | ---: | ---: |
| X2 | 4.619 | 19 | 0 |
| X1 ou X3 | 5.209 | 7 | 0 |
| Demais | 17.669 | 11 | 0 |
| Antes das repetições | 27.497 | 37 | 0 |
| Com as verificações adicionais | 27.512 | 22 | 0 |

A comparação por nome e quantidade preservou os 27.531 casos da
execução anterior e acrescentou três. A primeira execução teve uma
falha na esteira. A repetição dos testes com o ajuste descrito abaixo
incluiu os dois modos de alocação. Na cópia temporária de verificação,
a compilação isolada sem geração dos recursos de fase foi descartada.
A repetição com os recursos incorporados passou nos 6.095 casos.

As 15 verificações recuperadas incluem o catálogo do sandbox, uma
verificação das 568 listas de Slope Jumps, 11 de Gap Jumps e duas de
Gator Capsule. A captura das listas registrou 569 estados e 16.772
chamadas, com um aviso de hash Waterbox e dois de X11 BadMatch.
Conferiram os instantes de seleção da página, partida do comando e
retorno. Gap Jumps e Gator Capsule conferiram com a referência de
memória em 4.187 e 7.396 estados. Os dados privados ficam fora do Git.
A rodada seguinte recuperou mais casos, detalhados abaixo.
Esses testes não certificam a paridade integral de uma gravação.

### Capturas recuperadas e dependências externas

* **X1.** As cinco rotas de X1PortMovieTests passaram ao apontar
  `XSHARP_TEST_X1_PORT_MOVIES` para a pasta das gravações de entrada.
  Foram conferidos o início, a cápsula, a Ride Armor, a rota sem gelo
  e as paredes. Manter separados os testes que pedem estados de memória.
* **P01.** Para o [agendamento de Neons e Burner](p01-neons-interrupts.md),
  as duas exportações de `x2_moth_interrupt_reference.py` contêm 2.631 e
  2.561 eventos. Use `XSHARP_TEST_X2_NEONS_SCHEDULER` e
  `XSHARP_TEST_X2_BURNER_SCHEDULER` com o CSV de cada rota. A captura
  histórica de 2.833 linhas continua sendo uma referência independente.
* **X2.** A [captura do CF-0](x2-mechaniloid.md) confere em 10.350
  quadros nas execuções normal e pausada. Use `XSHARP_TEST_X2_CF0` com
  as duas pastas e as saídas específicas de [interrupções](x2-mechaniloid-clock.md)
  e [portas](x2-mechaniloid-ports.md) em `XSHARP_TEST_X2_CF0_INTERRUPTS`
  e `XSHARP_TEST_X2_CF0_PORTS`. As cenas de abertura e do Sea Canthller
  entram por `XSHARP_TEST_X2_CHOP_SCENE` e `XSHARP_TEST_X2_SEA_SCENE`.
  A segunda usa 6.087 estados de WRAM.
* **B275.** A [repetição do poço de Sigma](b275-sigma-shaft-video.md)
  confere em 1.016 telas, 985 visitas e 102.211 observações de portas.
  Aponte `XSHARP_TEST_X2_SHAFT_VIDEO` para as duas capturas e index.bin.
* **P02.** Repetidos os blocos de 42 e 19 visitas de `x3_staging_work.py`
  em `XSHARP_TEST_X3_CLOCK`. Veja também a [comparação dos
  efeitos](p02-x3-frost-video.md) e a verificação dos fragmentos de gelo.

Os seis testes pulados dependem de dados privados ausentes. Dois usam
`XSHARP_TEST_X1_INTRO_CAPTURES` e dois usam `XSHARP_TEST_X1_CAPTURES`
para os conjuntos históricos de abertura e Penguin. Um usa
`XSHARP_TEST_X1_SNES9X_CAPTURE` para os 11 pares de estados e memória
da câmera. O último usa `XSHARP_TEST_X2_INTERRUPT` para o CSV histórico
citado acima. Preservar as versões originais dessas referências.

### Seleções anteriores e reprodução

Em Release, a seleção ampliada das 16h passou em 10.066 dos 10.067 casos.
O teste de Penguin pulado exige capturas históricas.
Os 567 testes selecionados passaram. Incluem os dois perfis
de X1, a troca de armas e regressões dos veículos de X3. A seleção de
Python 3.14 passou em 79 testes e pulou quatro. Na rodada seguinte, 89 de 93 testes de CPU e recursos passaram.
Os quatro restantes exigem a compilação histórica de Mandrill.
A reprodução nativa adicional da Ride Chaser passou em cinco e pulou três que exigem a
compilação histórica. Manter separadas as comparações com código antigo.

A seleção das nove prioridades inclui efeitos sonoros e movimento
compartilhado. Depois de recompilar
os projetos na árvore de integração, os 11 casos de ponte, cabine, dano,
motor e esteira passaram outra vez. As seleções se sobrepõem.

* O teste de Electric Spark agora lê o estado da cópia do controlador
  que recebeu a chamada do delegado. A alteração ficou no teste.
* Na [esteira da introdução de X2](../x2-intro-effect-levels.md#charging-above-the-conveyor)
  o perfil livre levava X à plataforma cedo demais. Um golpe em t1930
  deslocava X para a esquerda antes da medição. A mesma diferença de 13
  pixels ocorreu ao recompilar o motor com o movimento anterior à B238.
  O teste espera 28 atualizações antes de sair com os controles livres.
  Começa a medir oito atualizações depois, mantendo X em (6136,879)
  e a câmera em (6008,768) por 152 atualizações. Verifica os dois
  pedidos de explosão, 44 pedidos da esteira e uma carga. O roteiro
  com os limites originais continua igual.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X1Mandrill|FullyQualifiedName~MountedArmorCycles|FullyQualifiedName~RabbitDrawsThePilot|FullyQualifiedName~X2RideChaser|FullyQualifiedName~SnailDashCombines|FullyQualifiedName~CrystalBridge|FullyQualifiedName~MountedArmorAccepts|FullyQualifiedName~ChargingOnTheIntroPlatform|FullyQualifiedName~X1ElectricSparkTests'
PYTHONPATH=tools/parity python3.14 -B -m unittest test_x1_mandrill_planes test_x1_mandrill_profile test_x2_chaser_contact test_x2_bank02_vehicle test_x2_rabbit_cockpit test_x2_snail_vehicle
dotnet test AudioExtractor.Tests/AudioExtractor.Tests.csproj -c Release --filter FullyQualifiedName~RideChaserVoiceTests
python3.14 -B tools/parity/test_x2_ride_chaser_gear.py --replay
```
