# Prioridades de 01/01 · chefes, veículos e obstáculos

Atualização de [B321–B323 e B238–B243](field-reports-2026-12-29.md).
As verificações de CPU usam os recursos locais. A reprodução automatizada
do motor permanece muda. O [índice](indice-2027-01-01.md) mantém as demais
pendências, inclusive a associação entre B68 e B240.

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
  final dos pixels nem a luta de superfície de B294 e B295.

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
ficaram fora da contagem. A repetição usa a mesma compilação do lote
sem recompilar entre os grupos. Conferir os totais antes de publicar a
nova contagem geral.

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
