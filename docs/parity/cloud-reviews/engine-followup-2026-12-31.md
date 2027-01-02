# Retomada do XSharp em 31 de dezembro de 2026

Este registro complementa o [histórico de 430 casos](status-2026-12-31.md)
e o adendo de transferência até B415. Mantemos os IDs do relatório.
As contagens abaixo têm sobreposição. Cada medição é local ao teste indicado.

## Integração e referências

As duas branches de entrega continham as revisões de transferência. A
integração partiu dos descendentes `42079e206` e `f677a47`. A revisão
`b364da356` refez o estudo de contato com as fontes integradas. Falhavam
três verificações de assinaturas e a leitura local. Após a regeneração,
43 testes passaram. O replay verificou 26, 26 e 10 escritas de memória
e 26, 23 e 10 retângulos de contato em X1, X2 e X3, respectivamente.
O espelho foi gerado pelo sincronizador do projeto.

O lote seguinte passou em 510 testes Release com recursos locais,
35 controles de CPU e 11 testes de integração do espelho e do estudo
de contato. Após a mudança da comporta e da ordem na entrada do Moth,
passaram as 426 verificações de integração específicas. Os resultados
não incluem uma sessão Direct3D 9.

Os cinco patches do adendo passaram pela verificação individual de
aplicação. A integração incluiu testes e ajustes além dos rascunhos.
O gerador experimental de HUD ficou fora do projeto.

## Comportamento no motor

| ID | Verificação feita | Limite ou próximo passo |
|---|---|---|
| B195 | [Kaiser](b195-kaiser-engine.md) com cenário, paleta e prioridade entre objetos. Foram comparadas 48 amostras da CPU com a sala e 20 leituras de vídeo com OAM, VRAM e CGRAM. As duas rotas de saída reproduziram 7.751 imagens cada no BizHawk normal e pausado. | A projeção cobre 589 telas com BG2 ativo e a ordem em 490 atualizações. Em 7332 some o plano e em 7333 saem as peças da OAM. O lote de 16h15 acrescenta o míssil e a explosão. |
| B220 | [Chegada no Crab](b220-crab-arrival.md) com 18 e 32 HP. O feixe, a posição da pose 63, a ativação de BG3 e o primeiro ciclo de respiração agora usam as visitas da CPU. | O [teste de apresentação](b220-crab-scanout.md) cobre os dois modos de slots e a ordem da comporta. |
| B275 | [A descida](b275-sigma-shaft-alignment.md) agora para nas 12 visitas a partir de D319 e retém as duas velocidades ao orientar X. A mesma entrada produz a mesma posição nos dois trajetos. | Seis amostras cobrem BG1 e BG2 com prioridade e cores. Falta a imagem composta com os objetos. |
| B277/B278 | [Neo Sigma](b277-b278-engine.md) preserva a velocidade na saída do teto e a direção após a garra. A carga do feixe altera as cores OBJ. | Comparação de software. Falta o vídeo do dispositivo. |
| B403 | `f201cdd4f` mantém a visita de entrada da pausa após a lógica dos atores e usa a entrada real na pose parada do Ostrich. Passaram as oito admissões, os dois limites do enchimento e a retomada após Start. | Além das 19 ramificações de Ostrich, o lote de 16h15 cobre as oito salas no emulador e no motor. |
| B405/B406 | [Saída do hub](b405-rematch-engine.md) nos dois relógios e nas três formas de avançar a fala. A [campanha](b406-return-engine.md) passa pela senha e pelo seletor após a oitava vitória. Chega à fase 5, variante 4, ponto 0 e preserva a sessão. | Testadas seis senhas e cinco restaurações de estado. Conferir a coleta dos tanques durante a sessão e os pixels dos menus. |
| B407/B408/B409/B410 | [Zero e o piso](b409-floor-engine.md). Os dois controles de CPU e os casos no pacote distinguem três explosões superiores de quatro. A ordem, o comando de Zero e as três rotas normais continuam cobertos. | O [relógio do ataque](b275-sigma-shaft-alignment.md) explica os 54 e 46 HP alternados. Os controles exercitam as duas fases do contato e a virada de 255 para 0. |
| B411/B412 | [Bosspider](b411-b412-engine.md) mantém o corpo visível durante 24 visitas de invulnerabilidade. A linha 0 fica restrita ao impacto. As pontes usam a linha 5 no recolhimento. | Os testes cobrem paleta, dano e chamadas de desenho. |
| B413/B414 | [Rangda](b413-b414-engine.md) cobre as seis ordens de destruição e o retorno do nariz vivo nos dois modos. A ordem inclui os objetos do mesmo plano. | Quatro verificações históricas dependem da compilação antiga. |
| B415 | O catálogo corrigido em `bcd0343ec` já pertence à base. | Mantidos os seis pontos válidos da Sigma III de X1. |

## Capturas e gravações

Foram conferidos 39 BK2 e 82.987 entradas. As comparações de componentes
abaixo não habilitam nenhuma gravação em `verified-movies.json`.

* **B220.** Foram reproduzidas as 421 imagens originais do diagnóstico em
  BSNESv115+ com 256 × 224 pixels. As duas passagens coincidem entre si e
  com os hashes anteriores. O ensaio carrega o estado de *Sea Canthller*
  e, após a amostra zero, grava 1 em `$1FB4`, 6 em `$D2` e 1 em `$D6`.
  O motor parte do checkpoint 1 da fase 3, sem comandos, com 18 HP e
  semente 45320. Para o estado na WRAM, a visita t do motor corresponde
  a t+61 na captura. Comparar o vídeo assim produz 262/360 coincidências
  nos dois modos de slots.
  A OAM, a CGRAM e a imagem da visita só chegam à tela seguinte.
  No recorte de apresentação t+62, o total com os limites ativos
  passou de 332 para 359 coincidências em 359 pares, incluindo 107
  telas pretas e 252 visíveis. Sem limites, a correção da inicialização
  do pai e das peças elevou o resultado de 354 para 359. As diferenças
  na comporta em t323, 327, 331, 335 e 339 desapareceram. O ensaio usa o
  compositor de software.
  Em separado, a CPU reproduziu as entradas 1 a 805 de *Sea Canthller*
  sem os três ajustes desse diagnóstico.
* **P01 · Begin with Neons.** O [ensaio de interrupções](../x2-moth-interrupt-boundary.md)
  chegou ao display 917. Inclui a vida extra, a descida até o coração,
  a retomada após a coleta, a carga ao pousar e a inversão do dash.
  No trecho de 492 a 917 foram conferidos 3.319 tempos e 23.004 bytes
  selecionados. O controle recebe dados do estado original e verifica
  componentes da fase. As 727 chamadas produziram 4.597 registros.
  Com o carregamento correto dos atributos, desapareceram 1.485 diferenças
  de prioridade e paleta e 14 de altura das faíscas. O endereço de origem
  confirmou a ordem dos oito pares empatados. O lote de 16h15 acrescenta a OAM
  final e a composição dos pixels.
* **P02/P04 · Frost Shield.** A [retomada da pausa](p02-x3-pause-effects.md)
  e as [marcas da câmera](p02-x3-camera-markers.md) preservam os efeitos
  e as paletas. A [ordem de envio](p02-x3-sprite-submission.md) coincide
  nos 12.927 pares comparados, inclusive 2.844 que antes se invertiam na mesma lista. As
  [transferências gráficas](p02-x3-object-uploads.md) totalizam 431 pacotes
  de 181.568 bytes nas 721 chamadas, com 181 solicitações de paleta
  completa e 26 parciais. A [leitura do estado inicial](p02-x3-starting-links.md)
  recupera os vínculos de 151 eventos. O relógio controlado detecta a espera em 733.
  A simulação independente diverge em 734. O [ensaio da recuperação](p02-x3-recovery-clock.md)
  ainda usa custos externos. As capturas de quatro trajetos do Catfish e
  de *Tornado Fang* permitiram testar câmera e componentes da armadura.

A validação audiovisual final ainda requer a mesma origem, os quadros
consecutivos RGB24 e os blocos PCM16 sincronizados. O comparador é opcional.
Não há áudio real emparelhado neste lote.

## Lote de 16h15 UTC

* **B403.** As [oito salas de revanche](b403-all-rooms.md) aceitaram Start
  nas 32 tentativas de abrir o menu durante a entrada ou a apresentação.
  As duas capturas concordaram em 5.472 registros. O teste varia o destino
  do mesmo teletransportador. O motor passou a executar a primeira visita
  do chefe antes de atender Start, preservando o quadro de entrada de
  Gator, Stag e Ostrich. Para Snail, a prova da espera pela carga gráfica
  usa um relógio controlado. Os 936 testes de regressão passaram.
* **B405/B406.** A [pesquisa](b406-rematch-continuation.md) acompanhou as
  máscaras de tanques, quatro telas de senha e o retorno à seleção.
  O [teste de campanha](b406-return-engine.md) expôs nove falhas de
  inventário nos oito mapas e uma falha adicional após gravar e carregar.
  A coleta atualiza as posições da campanha e a senha usa as mesmas
  posições. A migração conserva os dados disponíveis de partidas antigas.
  A arte da tela de senha ainda exige comparação separada.
* **P04 · Sea Canthller.** A [CPU](p04-sea-linked-managed.md) e o
  [controle do motor](p04-sea-live-engine.md) confirmaram a velocidade
  retida pelos projéteis já reservados que aguardam a primeira atualização.
  Antes do ajuste, quatro testes falharam nos pares 703/704 e 802/803.
  Nos 588 quadros observados de t218 a t805 conferiram 449 visitas e
  477 registros dos projéteis, incluindo nove pendentes, 464 em voo e
  quatro em retirada. O ensaio usa a câmera e os movimentos medidos.
* **P01 · Begin with Neons.** As duas capturas de 918 quadros, em
  velocidade normal e com pausa entre avanços, coincidem em RGB24 e nos
  cinco domínios de memória. Para os dois modos de alocação, o XSharp
  conferiu os 499.392 bytes da OAM, inclusive as entradas ocultas. A
  [composição de software](../x2-moth-interrupt-boundary.md) reproduziu os
  918 quadros de 256 × 224 desde o estado embutido. O motor gera a VRAM
  e a CGRAM a partir do pacote da fase, da ROM e das atualizações da
  simulação. As capturas posteriores servem para conferir a saída.
  A comparação dos dez estados iniciais distinguiu a OAM visível da
  próxima transferência do CX4 em dois deles. Faltam a saída gráfica
  do jogo em execução e o áudio sincronizado.
  O ensaio de interrupções reproduziu os 70 horários de referência.
  O CSV da janela de 474 a 493 contém 2.631 registros. O teste opcional
  aceitou todas as coordenadas do feixe, mas falhou ao exigir o total
  histórico de 2.833. A diferença de cobertura segue em investigação.
  Os [ensaios de Burner](../x2-moth-interrupt-boundary.md) cobrem 797
  entradas, 609 chamadas e 3.535 registros na CPU. No motor controlado,
  a fronteira verificada é t400 e a diferença seguinte está em t401.
* **X2 · Partida com a arma CSG.** Nova execução do BK2 desde a ligação
  do console, sem estado inicial, com som silenciado e velocidade
  normal. Os 7.600 comandos produziram os 7.601 estados de RAM esperados,
  incluindo 43 quadros de atraso. As 121 verificações de partida passaram.
* **B195.** Os [mísseis](b195-kaiser-engine-missiles.md) de Kaiser
  passaram pela comparação de 105 quadros com 29.950 posições opacas.
  O [dano](b195-kaiser-engine-damage.md) usa as 38 colunas do receptor.
  A [mira e o contato](b195-kaiser-engine-aim.md) usam a posição anterior
  à correção de parede, que deslocava X em um pixel.

  A comparação da [derrota](b195-kaiser-engine-death.md) inclui três
  trajetórias e 513 visitas. A velocidade fica retida por 45 visitas
  depois do impacto letal do primeiro trajeto. O
  [recuo](b195-kaiser-engine-recoil.md) considera a posição inteira
  anterior à correção da parede.
  Nas [27 solturas](b195-kaiser-engine-wall.md), a CPU e o motor
  conferiram 980 retornos de colisão. A soltura em t183 também alcança
  o míssil em t184. Para [X durante o impacto](b195-kaiser-engine-player.md),
  conferimos a composição local de 31.840 pontos em 38 telas. A pose 34
  continua visível no impacto letal e a pose 51 começa na visita seguinte.
  Os dados gráficos opcionais são gerados localmente. Sem eles ainda
  há diferenças de um pixel no rosto e de 19 no clarão.
* **P02 · Frost Shield.** Entraram no cálculo as chamadas dos
  [marcadores de câmera](p02-x3-marker-clock.md), as
  [preparações de ataque](p02-x3-frost-windup.md) e as
  [atualizações de Crablaster](p02-x3-crablaster-clock.md). Até t733,
  442 das 721 passagens controladas coincidem no ciclo. Restam 963.894
  ciclos sem explicação. A primeira diferença da simulação independente
  continua em t734.
* **P04 · Tornado Fang.** [O ponto de saída e a colisão da broca](p04-x3-tornado-fang.md)
  agora usam a pose solicitada e a posição antes do empurrão da parede.
  Na reprodução independente com a fase empacotada, os 32 campos de
  jogador, câmera e RNG conferem nos 2.036 estados. A [pesquisa](../native-code/x3/x3-pool-f7a8-0e.md) distingue
  o número da linha gravado em `+$03` do deslocamento de cinco bytes por
  linha calculado em `$0000`. O [comparador](p04-x3-tornado-motion.md)
  deixou de apontar 814 diferenças falsas. Dos 1.152 registros, 1.143
  conferem e nove continuam indisponíveis. A inversão de ordem em t1508
  permanece visível.
  Na [recuperação aérea](p04-x3-frost-fall.md), 94 observações de Frost
  Shield distinguem a recuperação comum de um tiro ainda em curso.

## Lote de 17h15 UTC

* **B275.** A [entrada no poço](b275-sigma-shaft-video.md) seleciona
  a fase antes da leitura do descritor gráfico. As duas primeiras
  gravações, embora iguais entre si, ainda carregavam o cenário da
  abertura. Nas novas capturas, as duas execuções do BizHawk coincidem
  nos 1.016 quadros. Os 512 bytes iniciais e os 28.160 bytes de padrões
  conferem com a CPU. O [compositor](b275-sigma-shaft-engine.md) reproduz
  todos os 1.016 quadros RGB24 a partir das memórias observadas. O limite
  por linha agora distingue os 32 objetos das 34 colunas de tiles e testa
  a ordem entre objetos da mesma camada. Na saída da fase empacotada,
  acertamos as 984 imagens correspondentes às atualizações D0–983. O teste
  isolou a cor da bota, o relógio da caminhada e a imagem usada ao parar.
  A imagem de entrada e as 31 exibições extras da descompressão pertencem
  ao teste de memória. Falta medir a duração real da espera no motor.
  O Direct3D 9 e o SDL compilaram. O caminho SDL sem suporte à tabela de
  cores mantém a conversão anterior quando o brilho está no máximo.
* **B404.** A [entrada antecipada no Gator](b404-gator-entry.md) verificou
  os 12.288 bytes de padrões em três amostras do hub e da batalha. As
  gravações normal e pausada coincidem nos 845 quadros. A máscara do óleo
  muda em 4.748 pixels no total em relação à referência tardia. A ordem
  das 130 mudanças de cor e as 169 transferências continuam válidas. Essa
  medição usa a ROM. O teste empacotado cobre o argumento da paleta.
* **B195.** A [prioridade das camadas em Kaiser](b195-kaiser-engine-page.md)
  considera o objeto opaco que vence a disputa antes de aplicar BG2 alto.
  Foram conferidas 5.787 sobreposições de BG2 e 4.922 de BG1 em 44 visitas,
  nas escalas 1× e 4×. A vibração vertical também desloca o recorte do
  cenário. A observação de desempenho aqui é de CPU.
* **P01 · Begin with Neons e Begin with Burner.** A [comparação de
  interrupções](p01-neons-interrupts.md) repetiu os eventos nas janelas
  468–499 e 474–493. Na interseção houve 18 atualizações do jogador em
  Neons e 20 em Burner. Continua ausente o CSV histórico de 2.833 linhas.
  A [execução conectada de Burner](../x2-moth-interrupt-boundary.md) chegou
  a 606, com 418 visitas e 2.789 submissões desde 189, incluindo a troca
  para Crystal Hunter e o salto sobre o inimigo congelado. A continuação
  607–717 verificou outros 799 tempos, 15.528 bytes e 446 submissões.
  Passaram os recortes de 314 e 34 testes. Falta o trecho a partir de 718.
* **P02 · Frost Shield.** A [parte de destruição](p02-x3-fragment-launch.md)
  reduziu de 963.894 para 870.718 os ciclos de atores ainda sem explicação
  na medição de 721 atualizações. Ampliamos os testes de [reservas](p02-x3-live-pools.md),
  [terreno](p02-x3-live-terrain.md), [movimento](p02-x3-live-motion.md)
  e [contatos](p02-x3-live-receivers.md). O estágio reconstruiu 1.206
  pares, 361 buscas de alvos e 392 comparações internas. O primeiro avanço
  indevido da reprodução independente continua em t734.
* **P04 · Catfish e Tornado Fang.** A [plataforma](p04-x3-gravity-deck-order.md)
  pertence à fila 6 de inimigos, prioridade 2. Há 187 observações ao
  subir para a cápsula e 538 visitas de carga controlada. Os novos testes
  de [armadura](p04-x3-drill-armor.md) e [destroços](p04-x3-drill-debris.md)
  distinguem a ordem antes e depois da montagem da OAM. Uma medição
  tardia perdia pares e invertia a precedência de objetos.
* **B416 · Serges Tank.** Novo relato de pose de queda durante a entrada
  pela última plataforma de X2. O primeiro conjunto de cinco travessias
  chegou ao combate com e sem carga. A janela exata da queda ainda está
  em investigação.
* **B417 · Crystal Hunter.** Novo relato de um inimigo de esteiras que
  resiste ao congelamento. Tiranos é o evento 21 do estágio 11. Na CPU,
  um acerto com vida restante inicia a captura e a bala não testa armas.
  Falta corrigir e validar o pacote.
* **B418 · Agile Flyer.** Novo relato da fileira de espinhos sobre o chefe.
  Conferir os planos e a ordem do corpo, das plataformas e do clarão.

Na árvore integrada passaram três seleções Release de 696, 54 e 34
testes. Os conjuntos têm objetivos diferentes e podem se sobrepor.
A comparação de pixels usa a saída de software em 256×224. Estes
resultados não certificam uma gravação completa com áudio sincronizado.

## Lote de 18h15 UTC

As verificações da trilogia continuam separadas das provas de paridade
das 39 gravações. Os números de visitas são locais a cada percurso.

* **P02 e B195.** Frost Shield já calcula as [6.988 chamadas de
  apresentação](p02-x3-live-display.md) entre 13 e 733 a partir dos
  atores. A [troca da subida para a queda](p02-x3-live-pose.md)
  preserva o pedido mesmo quando a imagem se repete. O avanço extra
  da reprodução independente em 734 continua aberto. Na sala de
  Kaiser verificamos a [composição do jogador](b195-kaiser-engine-page.md)
  e as [partículas de carga](b195-kaiser-engine-particles.md).
* **B416 e B419.** A [entrada de Serges Tank e a descarga do Agile
  Flyer](b416-b419-x2-fortress-contact.md) têm testes de contato em
  X2. O pedido de espera de X agora considera a plataforma em movimento
  com e sem carga. A descarga lê o bit de visibilidade da visita
  anterior do atacante. Nos dois lados da sala o ensaio controlado
  desconta dois pontos em Y relativo −39 e preserva a vida em −40 e
  −48. Resta verificar a escalada contínua.
* **B417 e B418.** O [Tiranos](b417-tiranos-crystal.md) que sobrevive
  ao Crystal Hunter congela. O projétil pode atravessar o cristal e
  atingir X. Na [luta contra Agile Flyer](b418-agile-order.md) as
  plataformas ficam atrás do corpo, com testes específicos para a
  descarga e os satélites.
* **B420–B425.** Verificamos a [escotilha, a caminhada e os pedidos de
  música](b420-b425-sigma-entry.md) das duas formas de Sigma em X3.
  O [escudo](b424-cap-shield.md) muda de fila em relação ao corpo
  durante o tiro. Os testes incluem os dois lados e disparos no ar.
* **B426–B428 e B431.** A [montagem e o laser](b426-b431-kaiser-handoff-and-laser.md)
  reproduziram o deslocamento da cabeça após a primeira forma morrer
  virada à direita. Kaiser agora assume sua orientação própria. A cor
  do raio vem de `$7210`, e os pedidos `$73` e `$72` usam o banco de
  efeitos da fase. A direção é decidida no início da carga. Nos testes,
  Y relativo 95 aponta para cima e 96 para baixo. Os ensaios validam a
  seleção e a origem dos efeitos com a saída de som desligada.
* **B429 e B430.** O [histórico das falas de Bit, Byte e Vile](b430-boss-introductions.md)
  passa a respeitar três bits independentes. Nos [controles de
  reinício de Sigma](b429-sigma-retry-messages.md) a CPU ainda escreve
  as duas falas mesmo com uma vida de reserva. Mantemos B429 aberto
  para conferir uma morte e um retorno sem interromper a sessão.
* **B432 e B433.** A [superfície da lava](b432-b433-kaiser-rise.md)
  agora acompanha as três imagens da transferência de piso. Em cinco
  percursos do pacote, com e sem escalada e com e sem armadura, a câmera
  avançou até o limite superior. Ainda falta reproduzir a espera junto
  à parede relatada em B433. Passaram os 37 testes da seleção de fuga.
* **B434.** No [corredor final](b434-final-corridor.md), o evento
  assume o controle em X=2032. X caminha até 2779. O bit 6 de
  `$1FB2` escolhe a intervenção de Zero ou a de Doppler. A seleção é
  independente da posse do sabre. Testamos os dois caminhos até o
  sinal de conclusão. Na integração passaram 24 testes. Ainda há
  diferenças de duração no avanço manual do texto. O teste não
  cobre créditos ou áudio audível.
* **B435–B437.** A [carga do D-Rex](b435-b437-drex.md) fica encoberta
  tanto pela cabeça quanto pela base. A base respeita as duas paredes
  ao empurrar X. O clarão de derrota e a restauração das cores abrangem
  as duas metades. Na integração passaram 160 testes de X1.
* **B438.** Em [Eagle e Chameleon](b438-capsule-rise.md), a parte
  exposta da cápsula de X1 acompanha a casca durante as 48 visitas
  da subida. Verificamos a máscara ao longo dos 96 pixels de percurso,
  os dois modos de alocação, a disputa por slots e o retorno de RT-55J.
  Passaram 418 testes no ramo da correção e 85 controles de CPU.
* **B439.** Na [abertura de X3](b439-x3-intro-life.md), a barra de
  vida fica oculta durante o voo. A primeira exibição do medidor no
  percurso observado foi em 2945, após o pedido de entrada.

Continuam em andamento a armadura na introdução
(B440–B441), o transporte de X e as músicas (B442–B444), a revisão
de Zero e do menu (B445–B450), a sala de Mac (B361) e o encontro
com Maoh (B362, B451–B452). Três verificações de Parasitic Bomb
também falhavam na base `0e87e5948` e seguem em investigação.

## Lote de 19h15 UTC

* **B362, B451 e B452.** [A última porta](b451-maoh-approach.md)
  transfere o controle para a caminhada de X. A câmera chega à sala
  e o fundo sobe com [Maoh](b452-maoh-giant.md). Há um olho
  vulnerável, dois braços articulados, ataques, dano, quebra do piso,
  explosões e saída do parceiro com a janela de diálogo superior.
  O ensaio de aproximação começou no checkpoint e conferiu 1.032
  visitas com os dois modos de alocação. Na luta, as visitas 1035–2987
  coincidiram com o controle de CPU nos campos medidos de X, das nove
  partes, da câmera, do fundo, da vida, da semente e do temporizador.
  O teste verifica os 16 acertos no olho e os oito danos recebidos.
  X termina com oito pontos de vida. A integração mais recente passou
  em 130 testes e em 33 controles de CPU. O término do ensaio cobre
  a entrega ao estado de vitória.
* **B361.** A [sala do resgate](b361-mac-engine.md) conserva o banco
  intermediário de gráficos depois de o pedido de transferência
  terminar. Nos dois planos, o teste verifica os mapas da sala antes
  e depois da porta. Só no primeiro plano, 30.752 índices mudam.
  O teste cobre pacotes anteriores sem o banco e a reconstrução após
  perder o dispositivo gráfico. Passaram 177 verificações na integração.
* **B445, B446 e B448.** [Zero e a lâmina](b445-zero-cells.md) têm
  orientação consistente na entrada, no controle pelo jogador, no
  resgate e no corredor final. A análise cobre 126 imagens de corpo,
  14 da lâmina e 280 projeções nas duas direções. A lâmina usa a
  paleta verde e tem precedência própria sobre o corpo. Nos
  [136 seletores de animação](b446-zero-actions.md) conferimos 320
  visitas por seletor. O dano interrompe o tiro também nos perfis
  importados. Os três testes que expuseram a inversão no resgate e
  no corredor passaram na rodada ampliada de 278 testes.
* **B447 e B167.** Os [tiros do Zero](b447-zero-buster.md) usam as
  imagens dele. A verificação compara 240 posições da boca do canhão,
  20 trajetórias e 536 visitas do disparo. Os três testes de Parasitic
  Bomb que falhavam na base foram corrigidos na [admissão do Earth
  Commander](b167-x3-bomb-admission.md). A rodada local passou em 166 verificações.
* **B450.** O [menu e as trocas de arma](b450-zero-equipment.md)
  respeitam o personagem ativo. Zero mantém o buster e o sabre.
  O inventário de X permanece disponível no retorno do piloto.
  A integração passou em 420 testes e cinco controles de CPU.
* **B429.** A [campanha guarda as apresentações de Sigma e
  Kaiser](b429-sigma-retry-messages.md) separadamente até o Game Over.
  Gastar a última vida de reserva ainda dá direito a uma tentativa sem
  repetir o texto. Só uma morte sem reservas limpa o histórico. A fala
  da saída continua ativa. Uma reprodução importada do BizHawk
  mantém os pedidos de diálogo incondicionais observados no original.
  A integração passou nos 20 testes de campanha e de entrada de chefes.
* **B449.** [Escada, parede e transições do Zero](b449-zero-movement.md)
  têm 29 percursos com 2.906 visitas no teste de fase. O teste compara
  posição, imagem e orientação da chamada de desenho em cada percurso.
  Repetimos a coleta de 1.469 visitas da cápsula de Moth em X2 e
  obtivemos novamente a assinatura da referência de salto na parede.
  A rodada com a entrega de controle por Mac e as mudanças de Zero
  passou em 91 testes.
* **B442–B444.** A [captura de X](b442-b444-mac-handoff.md) inclui
  o efeito paralisante e o transportador. A barra desaparece quando
  o dispositivo se prende e retorna com a imagem do Zero. A saída de
  Mac pede a redução do volume da fase. O pedido do tema de Zero
  (`$31`) ocorre ao liberar o controle. Conferimos 2.651 quadros em
  duas execuções no emulador. Na fase empacotada, tanto com X de
  X3 quanto com um visitante de X1, a queda chegou ao piso na 42ª
  atualização e o controle foi liberado na 82ª. A verificação de áudio
  cobre a sequência de comandos e a curva de volume com saída muda.
* **P01.** Nos percursos [Neons e Burner](../x2-moth-interrupt-boundary.md)
  o teste compara a apresentação por software, as filas de vídeo
  e os registros dos atores até o fim dos trechos de 918 e 798
  quadros. Os testes locais passaram em 445 casos e 19 controles de
  CPU ou captura. O início de Slope Jumps cobre a retomada do leitor
  de estado salvo, a seleção de armas e a subida até a visita 38.

Continuam em análise a composição da armadura nas cenas do voo,
da captura e do resgate (B440–B441) e a subida da lava
com X parado (B433).
As comparações por trecho não certificam a paridade integral das
39 gravações ou a saída de som nos dispositivos do usuário.

## Lote de 19h45 UTC

Em 31/12 o intervalo de revisão, integração e envio do trabalho pendente
mudou para 15 minutos. A conferência remota após 19h45min12s encontrou
`d7a95239c` no XSharp e `7039b54` no HunterBaseStudio, em `master`
e `parity/trilogy-dec29-followup`. As branches de pesquisa estavam em
`48c3ccee3` e `d8e13b2`. Passaram 11 testes de sincronização e contato.
O espelho continha 4.969 arquivos. A [página de retomada](RETOMADA.md)
passou a concentrar a ordem do trabalho.

* **B440–B441.** `94def5bc3` mantém a [armadura](b440-b441-x3-intro-armor.md)
  no voo, no impacto de Mac e durante o resgate por Zero. Os três testes
  falhavam antes da correção. A verificação cobre 72 camadas, 144 vistas
  e 31.874 pixels opacos. A rodada do motor passou em 106 casos. A fase
  usa as imagens de X3 para as peças visitantes. Os equipamentos e as
  habilidades originais permanecem no inventário.
* **B432–B433.** `df235529d` preserva o limite horizontal durante a
  [subida automática](b432-b433-kaiser-rise.md). Em duas passagens
  no BSNES coincidiram 9.521 quadros e 2.121 amostras adicionais da WRAM.
  Com X parado, o cenário sobe até a morte. Na escalada no XSharp,
  a câmera chegou a (1903, 1569) na atualização 1240 nos dois modos.
  Há uma diferença anterior à primeira escada, de 6 para 5 HP conforme
  a alocação. Investigar a ordem dos contatos com Walk Blaster e
  Ganseki Carrier antes de atribuí-la à lava.
* **B452.** `35f75efe6` estende [o fim de Maoh](b362-maoh-floor.md)
  com 337 estados até a subida de X. O motor verifica também o início
  do escurecimento e a troca da fase, nos dois modos.
* **P01 e P02.** Em X2, `ff3571d62` preserva a perseguição de
  Garakuta e a reserva de paletas até 388. A seleção passou em 510
  testes do motor e 11 da CPU. Em X3, `a39779762` incorpora a
  [leitura de terreno, carga e poeira](p02-x3-live-player.md).
  A seleção passou em 178 testes do motor e 22 da CPU. A interrupção
  de 733 continua sendo uma referência de diagnóstico.

## Lote de 20h00 UTC

O [registro de 39 relatos recentes](field-reports-2026-12-31.md) cobre
B416 a B452 e as duas reaberturas B361 e B362. As árvores de pesquisa
também apontam para a entrega no motor. O gerador da nota de pesquisa
preserva os dois caminhos do Git. A verificação do espelho usa sempre
o conjunto de arquivos da branch de origem.

* **B429.** A segunda visita pelo seletor ainda exibia a fala de Sigma.
  Os dois modos de alocação falharam antes de `1491665e7`. A
  [política de retorno](b429-sigma-retry-messages.md) agora alcança as
  sessões do seletor e a campanha. Os 32 testes de sessão, carregamento
  e introdução passaram. Em cada rota há três entradas na luta. O golpe
  que leva à segunda forma continua dirigido nesse teste.
* **B361, B451 e B452.** A partir do voo, com alocação dinâmica, o
  plano do cenário na sala de Mac aparecia três pixels à direita por
  causa de um impacto já encerrado. `7d600900a` corrige a amostragem
  pendente. Os [quatro percursos da Intro](b361-b452-intro-course.md)
  passaram sem intervenção em posição, dano ou números aleatórios.
  O teste adicional cobre 12 atualizações nas duas formas de apresentar
  o quadro. Passaram as seleções de 60 e 21 testes. O controle opcional
  do decodificador ignorado na rodada de CPU foi executado em separado
  com .NET 9 e passou nas três seleções de banco.
* **P01.** `166e8cd53` chega à última das 568 entradas de
  [Slope Jumps](../x2-moth-interrupt-boundary.md#slope-jumps-through-the-last-input).
  A integração passou nos 599 testes Release e nos 13 controles
  selecionados de CPU. Ainda é preciso medir as 569 imagens. O ensaio
  anterior da equipe em 428 teve 25 casos opcionais ignorados.
* **P02.** `aed08832c` integra os [serviços de Frost Shield](p02-x3-live-actors.md)
  do Commander, rotores, explosões, escudo e itens. Passaram 52 controles
  de CPU e 297 testes Release. Uma conferência de 830 visitas atribui
  mais 7.174 ciclos a 733. O avanço indevido em 734 no percurso
  independente permanece aberto.
* **P04.** `6bee67060` corrige 3.178 inversões de
  [Tornado Fang](p04-x3-wall-order.md) entre 26.702 pares.
  `141fdb691` registra a primeira inversão de [Catfish em 319](p04-x3-catfish-buster-order.md).
  A entrada 538 ainda diverge na posição de X. Não há correção parcial
  do buster incluída nesse diagnóstico. Passaram 177 testes Release
  e 53 controles de CPU.

### Reprodução após juntar os três lotes

Em `5c0583c67`, o teste `PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState`
regravou três percursos do motor desde o estado inicial, sem ajustar
os relógios pela gravação. Os arquivos de trabalho ficaram fora do Git.

| Percurso | Resultado repetido e limite da comparação |
| --- | --- |
| Tornado Fang | Os cinco testes de ordem e efeitos passaram. Com as filas transitórias da CPU, 26.702 de 26.702 pares têm a ordem esperada. O diagnóstico sem essas filas não resolve 8.188 pares. |
| Catfish | Entre 247 e 537, as 2.031 entradas de fila não têm duplicatas. Em 10.701 pares, 10.159 conferem e 542 invertem, começando por `$1118` e `$10D8` em 319. A primeira diferença de posição permanece em 538. |
| Frost Shield | Em 734, lógica e tarefa marcam 235 e 82 no motor, 234 e 81 na referência. Também divergem posição, câmera, RNG e o temporizador da imagem. A primeira diferença de imagem do jogador aparece em 736 e a de vida em 765. |

Esses diagnósticos separam a ordem de desenho, o tempo e a posição.
Nenhum dos três comprova a igualdade da cena inteira.

### Conferência da retomada

Os três testes de `test_cloud_resume.py` conferem o caminho de entrada,
os 39 identificadores de relato e os destinos locais do guia, índice e
diário. Os dois testes do gerador de pesquisa passaram. Os 30 commits
citados no índice são ancestrais da integração. O comando Python do
[guia de retomada](RETOMADA.md) executou 25 testes de Sigma, dos demais
chefes, do retorno de X, de Mac e de Maoh. Sem `XSHARP_MAC_ROOM_DOTNET`
o decodificador foi ignorado. Com o caminho de .NET 9 indicado no guia,
os 25 passaram, incluindo os três bancos da sala de Mac.

A conferência final da integração `d6b2b3796` com o espelho `89504f6`
passou nos 481 testes Release selecionados, nos 20 testes Python de Zero
e nos 11 de sincronização e contato. Os 4.974 arquivos conferiram. Em
duas cópias locais temporárias, partindo das revisões de 29/12
`999a448e6` e `c3e18f6b9`, os comandos da retomada localizaram a nota e
permitiram atualizar as cópias por avanço rápido. Os dois projetos
apresentaram os mesmos 185 links válidos no diário, guia e índice.

Para repetir a seleção no XSharp, use os dados locais indicados nas notas,
som mudo e a configuração Release do guia.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~DopplerSigmaRetryTests|FullyQualifiedName~X3IntroCourseTests|FullyQualifiedName~X3MacRoomTests|FullyQualifiedName~X3MacStageTests|FullyQualifiedName~X3MaohDoorTests|FullyQualifiedName~MaohStageTests|FullyQualifiedName~X3IntroArmorStageTests|FullyQualifiedName~X3IntroLifeTests|FullyQualifiedName~X3Zero|FullyQualifiedName~X3Buster|FullyQualifiedName~X3BossIntroduction|FullyQualifiedName~DRex|FullyQualifiedName~DopplerSigmaLayerTests|FullyQualifiedName~X3SigmaHistoryTests|FullyQualifiedName~X3FrostSubmissionOrderTests|FullyQualifiedName~X2MothSlopeStartTests|FullyQualifiedName~X3WallEffectOrderTests'
(cd tools/parity && python -B -m unittest discover -v -s . -p 'test_x3_zero*.py')
```

## Lote de 20h15 UTC

Às 20h00, as pontas publicadas de XSharp e HunterBaseStudio eram
`b545a7666` e `8e2b2f843`. A conferência incluiu as duas branches de
entrega e a de pesquisa em cada repositório. Naquele lote, o intervalo
de publicação era de 15 minutos.

### P01 em X2

O commit `231d3f1d6` reúne a correção e as regressões.

* Duas execuções privadas em BSNESv115+ coincidiram nos **569 quadros**
  de Slope Jumps, do estado salvo até o último comando do controle. O
  [registro de vídeo](../x2-moth-interrupt-boundary.md#slope-jumps-display-and-stage-palette-split)
  inclui os avisos de carregamento, os comandos de reprodução e os limites.
* No quadro 52, a fila do teste antecipava a ponta comum da Strike Chain
  em relação ao escudo de Disk Boy. A CPU e o teste geram agora o mesmo
  resumo de 4.186 registros, incluindo as três peças de armadura e X.
* No quadro 359, a primeira diferença de cor estava no byte `$20` da
  CGRAM. O motor já contava os ciclos da troca de paleta. Agora copia as
  linhas descritas pela fase antes da transferência na interrupção
  vertical. Os testes cobrem os dois sentidos, igualdade, sobreposição,
  lista vazia e preservação das cores visíveis até a transferência.
* O limite de 34 colunas de sprites afeta 62 linhas em 16 quadros. A
  comparação dos 15.872 pixels dessas linhas detectaria 428 cores
  incorretas sem esse limite. O teste C# também compara todas as imagens,
  OAM, VRAM, CGRAM, brilho e rolagem nos três percursos.
* Passaram os seis testes do observador com Pillow e os três de CPU com
  Python 3.14, incluindo Begin with Neons e Burner. Em Release, 26 testes
  focados passaram. Na bateria ampliada, 673 passaram e duas teorias
  de CF-0 aguardavam capturas específicas de interrupções e portas.
  Foram iniciadas as coletas isoladas para executar os oito casos dessas
  teorias. Registrar o resultado no próximo lote.

O comparador de vídeo usa a composição por software. Ainda falta medir o
estado completo da partida independente. Nenhuma gravação foi certificada
por esses resultados.

### P02 em X3

O ponto de partida para a [retomada](RETOMADA.md) passou em 52 testes de
CPU e 142 de Release, inclusive a reprodução até a primeira interrupção
com os custos de referência. A próxima etapa é gerar os dados dos arcos e
dos demais atores no intervalo de 664 a 733 de Frost Shield e conferir
novamente a partida independente no quadro 734. Os [comandos e os limites
da comparação](p02-x3-live-actors.md) estão no mapa de rotinas.

## Lote de 20h30 UTC

Às 20h15 foram conferidas as seis referências. As duas de entrega em
cada repositório apontavam para `783218766` no XSharp e `6d2d5d617`
no HunterBaseStudio. A pesquisa continuou incorporada.

### P02 em X3

* `9bf7b696f` acrescentou ao teste auxiliar [950 chamadas de quatro
  grupos de atores](p02-x3-live-actors.md#final-sweeps-before-the-first-hold).
  Os testes detectaram a diferença entre o centro do escudo e o ponto
  refletido do impacto e a perda do limite de um fragmento no lançamento.
  Os dois casos passaram após ajustar a projeção. Os 70 últimos passos
  até 733 somam 12.342.858 ciclos nessa etapa, sem custo de ator em aberto.
  Para os passos anteriores, conferir os 278 registros que ainda dependem
  de medições auxiliares. Os testes focados de CPU passaram em 79 casos
  e a seleção Release de X3 em 744.
* Em uma nova execução independente de Frost Shield, os 5.516 estados
  ainda mostram o primeiro avanço extra em 734. Lógica e tarefa chegam
  a 235 e 82 em vez de 234 e 81. A semente fica em 42887 em vez de
  14304. O resultado confirma o limite da análise auxiliar.
  O teste pareado de origem precisa de duas capturas da CPU. A nova
  coleta está em curso e não integra a contagem acima.

### P01 e CF-0 em X2

* A partida independente de Begin with Neons tem 918 estados. Verificar
  `sameLayerOrder` em 264 (`$1858` e `$1838`) na fila, no comparador
  e nas chamadas reais. O primeiro desvio de posição em 484 coincide com
  lógica 183 em vez de 182 e semente 4870 em vez de 23539. Preserve a
  indisponibilidade de posição nos 189 registros iniciais.
* Para repetir os dois filmes, use o [procedimento de gravação
  independente](p02-x3-live-actors.md#p02-handoff), trocando o filme e
  a pasta de capturas pelo jogo correspondente e usando saídas novas.
* Em CF-0, as duas coletas de `linux_x2_mechaniloid_clock.py` cobriram
  6.920 quadros com 165 amostras e 6.870 com 66 em `--ports`.
  Incluídos os oito casos antes omitidos, a seleção específica passou
  em 113 casos. A seleção ampliada de X2 passou em 703. As seleções se
  sobrepõem. A comparação independente da cena completa permanece aberta.

## Lote de 20h45 UTC

Pontas das 20h30 confirmadas em `493fd3c7c` e `de7dfaa`. A pesquisa
seguia incorporada e o espelho conferia nas duas cópias.

### P01 em X2

* `98984f019` corrigiu a ordem dos efeitos do dash, da carga, do
  salto na parede e do impacto. Foram 2.305 chamadas e 2.101 pares
  conferidos por modo nas três gravações de Morph Moth. Passaram
  54 testes focados, 1.729 na seleção ampliada e 178 em Python.
* `9b17218c2` corrigiu a posição relativa do Reploid suspenso, do
  suporte e dos fragmentos, de Disk Boy e de seu escudo. A seleção
  focada passou nos 388 casos. Na bateria ampliada, 2.429 passaram
  e três teorias ficaram sem as referências de X1 abaixo. Os filtros
  dos dois commits têm interseção.
* O [registro dos três filmes](p01-x2-actor-draw-order.md) inclui os
  testes iniciais que falharam e os comandos de repetição. Em Neons
  as diferenças de ordem passaram de 1.170 para 318 com o mesmo número
  de pares indisponíveis. A comparação dos 918 estados do motor antes
  e depois isolou mudanças na ordem de desenho. O primeiro avanço
  extra de lógica ainda é em 484. Em Slope Jumps e Burner, posição
  e câmera coincidem onde foi possível comparar. Ainda há atores
  sem cobertura e nenhum filme recebeu certificação de cena inteira.

### P02 em X3

* Duas novas reproduções de Frost Shield em BSNESv115+ passaram na
  [comparação das duas execuções](p02-x3-live-actors.md#paired-cpu-replay-on-31-december)
  com 5.516 estados, 51 imagens selecionadas e 93.396 chamadas.
  Os 19 testes da CPU até a última entrada passaram, incluindo a
  verificação de origem antes omitida. Cada execução registrou um
  aviso de hash do Waterbox e dois BadMatch do X11. A divergência
  do motor em 734 continua em aberto.

### P03 em X1

Faltaram os arquivos históricos `scene.bin` com os hashes fixados
nos testes. `X1PenguinMainWorkTests.AlternateJammingerPasses` usa
Penguin Stage (non stop ostrich) e Kuwanger Stage (elevator).
`X1PenguinGraphicsFollowsTheOtherRoutes` usa Penguin Stage e Penguin
Stage (non stop ostrich). Essas pastas ficam sob
`XSHARP_TEST_X1_CAPTURES`. Para `IntroJammingerPassesStayWithinTheBudget`
são as pastas 3 (Jamminger area) e 4 (TAScar) sob
`XSHARP_TEST_X1_INTRO_CAPTURES`. Omitir a teoria por falta de captura
não cobre os exemplos associados. A revisão de X1 dos BK2 em BSNES
difere da ROM local. Preserve os [controles de identidade](engine-replies.md).
Use as referências antigas apenas para testes offline. Em uma
medição nova de X1, recrie o estado no Snes9x e identifique o núcleo.

## Fechamento para pausa em 01/01

Em 31/12 o usuário pediu a publicação imediata das pendências e a
pausa. Na reconexão em 01/01, as duas pontas de entrega ainda estavam
em `536b710be` e `4e6f567`. A pesquisa já era ancestral das duas
entregas. Ao retomar, leia [o ponto de controle](RETOMADA.md).
Na retomada de 01/01, a publicação de commits, merges e pushes passou
a ser horária durante o trabalho ativo. Consulte a [cadência atual](RETOMADA.md).

* **P01, X2.** `3a96a0c29` corrige o segundo tiro carregado e os rastros.
  A inclusão de X na camada expôs a falha. Depois passaram 397 testes
  focados e 3.196 no filtro amplo, com três omissões de X1.
  `3fe341091` acrescenta a [conferência de pares pela CPU](p01-x2-actor-draw-order.md#supplementary-cpu-comparisons).
  Passaram 260 testes Python de filmes, atores, Neons e vídeo.
* **P01, Slope Jumps.** `d3b7aff38` cobre o disco, o Garakuta Robot e
  a Strike Chain. Os testes iniciais reproduziram cinco falhas. A
  primeira correção eliminou 524 divergências de ordem no diagnóstico
  geral. A CPU isolou cinco inversões adicionais contra o escudo nas
  entradas 51–55. A regressão da passagem tardia falhou e passou após
  a correção. A gravação independente final confirmou 2.391 pares
  na comparação geral e mais 715 pela CPU, com três indeterminados.
  O filtro amplo antes do último ajuste passou em 3.231 testes, com
  três omissões. No código final passaram 641 testes focados e 256
  na reconferência após a reconexão. Os filtros têm interseção.
* **P01, controles.** Faltava a referência de *Reaching the Capsule*.
  No BSNESv115+ as duas execuções privadas, em velocidade normal e
  quadro a quadro, coincidiram nas 968 amostras da memória baixa e
  do traço. Cada execução registrou um aviso de hash Waterbox e dois
  de X11 BadMatch. A verificação de integridade passou. Com o controle
  restaurado passaram os 17 testes de CPU e de percurso, incluindo as
  569 amostras de Slope Jumps. Nenhum arquivo de captura integra a entrega.
* **P02 e P03.** Em Frost Shield continua aberto o avanço no quadro
  734. Em X1, dos 107 testes Python do recorte de Penguin, Jamminger
  e Ride Armor, passaram 97. Oito requerem X1 USA Rev 1 e dois dependem
  das capturas locais. Os três testes .NET omitidos são os do lote
  de 20h45. Nenhuma nova cena recebeu certificação integral.

## Evidência a coletar no Windows

B227 e B379 aguardam as medições Direct3D 9 no equipamento afetado.
Veja o [roteiro de coleta para os três casos](windows-evidence-2026-12-31.md). Ainda faltam o manifesto e a faixa do comando `$22` da instalação afetada. O extrator já inclui o banco `$51`. O coletor passou em três testes com arquivos artificiais e em 21 verificações vizinhas. Os três casos continuam abertos.
