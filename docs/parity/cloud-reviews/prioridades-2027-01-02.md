# Relatos de 02/01/2027 · X1, X2 e X3

Ordem de trabalho pedida em 02/01. Atender os relatos na sequência de envio,
salvo prioridade explícita. Registrar novos relatos na fila. Comparações de
demos ficam por último. Manter publicação a cada 15 minutos e conferir os dois
repositórios. Este suplemento conserva os números do [índice de 484 casos](indice-2027-01-01.md).
Os casos sem número aparecem na ordem recebida. Os ensaios Cloud são sem
saída de áudio e sem a GPU do usuário.

## X1 · após os efeitos B62 e B205

A composição no viewport nativo está no [lote anterior](prioridades-2027-01-01.md).
Ainda medir no Windows os quatro efeitos na GTX 770M, D3D11 e VSync desligado,
mantendo a mesma cena e variando a ampliação da janela.

* Spark Mandrill. O soco consulta o contato horizontal que o jogador guardou
  antes de se mover. X larga a parede e sofre o impulso da ação $36. O teste
  usa a parede real e mantém o botão de salto pressionado. A rotina nativa
  aceita contato lateral de ambos os lados, sem comparar a direção do chefe.
* Flame Mammoth. O pouso consulta o apoio anterior. A partir da aceitação,
  o impulso de 864 subpixels para cima entra na visita 6, o movimento na 7,
  o ápice na 19 e a espera no chão na 32. Após mais 30 visitas X volta ao
  controle. O ajuste do piso preserva o deslocamento da esteira.
* D-Rex. A recuperação da base testa contato atual com parede sem chão,
  inclusive no último decremento. Ficar de pé no canto não dispara a reação.
* Evidência em test_x1_player_stagger.py, test_x1_mandrill_rush.py,
  test_x1_drex_motion.py, test_x1_drex_pin.py e test_native_mammoth_stun.py.
  Passaram 25 verificações. No motor usar X1MandrillStageTests e
  X1StaggerStageTests. O item 25 abaixo registra a separação das poses.
  Falta a comparação em declives.

## X3 · elevadores e fuga de Vile

* O aviso de VileShaftRock foi reproduzido pela ausência da autorização de
  spawn no pacote da fase 09. VileLift agora declara VileShaftRock e este
  declara VileRockFragment. O teste da fase falhava antes da mudança.
  A linha citada foi suficiente para o diagnóstico. O log completo de
  01/01 às 23h58 não estava montado para inspeção.
* B150, nova captura com o cronômetro em 40. Mantidas as filas 4, 6, 8 e 8
  da [análise anterior](object-order.md). Ao detectar o teto sólido, a broca
  ainda avança sete passos de dois pixels e vibra. O recorte usa a borda da
  célula atingida, sem deslocar as colisões. O teste usa um teto em Y 64–79.
  Conferir visualmente as três colunas em X 2928, 3184 e 3440. A comparação
  de pixels anterior avaliava a sobreposição entre peças em outro trecho.

## X3 · Press Disposer na Doppler I

Usar a variante BitAndByteDestroyed no ponto 3 da fase 10. O ensaio
PressDisposerStageTests entra pela porta. Conferir em ordem de relato.

1. O bloco sem canhão não causa dano. A rotina de contato permite apoiar X,
   transportar o passageiro com a esteira e saltar da borda. O inimigo
   armado continua hostil.
2. Uma gota em repouso acompanha a carga a 128 subpixels por visita.
3. O dispensador usa fila 2 e a carga usa 6, de acordo com $13:C776 e
   $08:CF17. A carga nasce atrás do dispensador nos dois modos de slots.
4. $13:CFAD reserva uma carga por vez. A nova carga deixava a anterior sem
   vínculo. O disparo verifica a posição de X ou a carga retida, respeita o
   recolhimento do braço e o aviso de 48 visitas. A descida dura 20 visitas.
   Os testes separam esmagamento de X e remoção da carga.
5. O jato em $13:CE2B seleciona o segundo banco, assim como a gota.
6. $13:CD51 inibe a nova entrega entre quebra e fim da inundação. O movimento
   e a contagem continuam. O líquido desliga a esteira e as cargas passam a
   afundar. Em `test_x3_banks13_3f.py`, as quatro combinações de $7F:CD96
   e $7F:CD97 passaram no alocador real. Somente (1,0) bloqueia o pedido.
   Na visita 163 do despejo, a segunda variável passa a 1. O pedido seguinte
   já pode alocar o inimigo $1B. O teste de fase encontra uma nova carga
   no teto com o chão inundado. Conferir na GPU o jato e a emenda com a superfície, além da
   temporização das bolhas e fragmentos, ainda sem comparação quadro a quadro.

## X3 · Doppler II

* B186, Volt Kurageil. $3C:B637 preserva as 128 cores de cenário.
  A sala escurece antes da caminhada e permanece escura na queda. O jogo
  restaura as cores na transição anterior à barra. VoltKurageilStageTests
  cobre os dois modos com a porta, a queda, a caminhada e a fase de cor.
  Ainda confrontar os pixels da água e a duração do escurecimento no Windows.
* Vile com Goliath. X3GoliathStageTests usa a variante VileAlive no ponto 2.
  Depois da investida para a esquerda, colocar X na posição local 160 e
  verificar o retorno do chefe de 44 a 468. A câmera de X3/11 vai de
  4864 a 5376. A linha Y 656 tem duas extremidades sólidas e 30 células
  vazias entre elas. O limite 212 interrompia a investida antes da metade.
  Verificar também o piloto, as bombas e o fogo após a metade da sala.
  Manter a largura 256 na fase 09.
* A primeira bomba saía com VX –5 quando o piloto já olhava à direita.
  Entity.Spawn restaurava a orientação padrão. Agora o disparo recebe a
  direção após essa chamada. $05:B65E verifica a distância ao dono, sem
  expiração em dez quadros. Cada parede se desfaz a menos de 40 pixels.

* Paralisia. $39:B28D soma 14 a X antes de mirar. O sinal invertido
  fazia o projétil nascer fora da janela ao disparar da esquerda. Os
  fragmentos agora consultam o alvo mesmo depois do pouso. A animação de
  agarrar mantém a captura até o primeiro golpe. A parede não solta X
  sozinha. Com X em 128 sem comandos, o teste acompanha a transferência
  para a mão. Com X em 194 e pulsos alternados, a fuga ocorre no fim da
  janela de 30 visitas. A verificação usa a segunda forma na fase 11.

## X3 · Doctor Doppler e saída da Doppler III

* B193, complemento. A fase 12, ponto 2, chama a mesma faixa local $22 de
  Godkarmachine e Vile na Doppler II ao entrar no combate. Cada incremento
  de HP emite $15 no canal 0. Os testes observam os pedidos ao motor,
  sem gravação da saída física. Manter B397 no roteiro de Windows.
* A derrota começa a retirar a música da luta. O fim do diálogo preserva
  a pose de Doppler, notifica a campanha uma vez e mantém a saída de X.
  O comando de vitória $24 fica desativado apenas para esse chefe. Testes
  com e sem os slots nativos em campanha e teste de fase conferem as
  32 emissões, a música e mais 90 visitas após o diálogo.

## Splash Jump por perfil

* A entrada de superfície estava ligada ao teste de apoio no chão. Sem
  mudanças no salto comum, a superfície só admite salto em X2 e X3.
  Reproduzido em X2 o erro de reduzir 885 subpixels para 376. O salto
  mantém a velocidade aérea anterior em X2, inclusive ao soltar o dash.
  Em X3 vale a velocidade de caminhada. X1 e X1 estrito continuam caindo.
  SplashJumpUsesTheSelectedPhysicsAndIncomingAirSpeed cobre os quatro
  perfis, incluindo a entrada sem dash. Os dois X1 e o X2 em dash
  falharam antes da mudança. Os seis casos passaram depois.

## X2 · lança-chamas no poço de Serges

* A fase 10 já continha os dois eventos de tipo 3 e ID $6A. Sem o registro
  do controlador, X2SergesVentTests encontrou zero dos dois nas duas
  configurações de slots. O teste abre o pacote da fase, coloca a câmera
  em (1880, 391) e ativa a coluna dos dois canos.
* A [rotina $02:CC28](../native-code/x2/x2-actor-gas-pipe.md) instala a
  chama diretamente. O cano em (1891, 471) mira à esquerda, o de (1867, 311)
  à direita. Ambos usam a animação 1, o contato de 40 × 16 e dano 4.
  O evento $30 mantém a espera por Morgun, o dano 2 e a duração de 90 visitas.
* Passaram os 57 testes selecionados de registro, câmera, configuração,
  diagnóstico e fase. O ensaio das duas chamas acompanha 256 atualizações
  de cada ator e verifica direção, visibilidade, animação, dano e colisão.
  No Sandbox, conferir a sobreposição dos bocais com a parede durante a
  subida completa da plataforma e repetir após sair e voltar ao poço.

## Pendências anteriores em ordem de envio

### B50 · carregamento do seletor

O [reaproveitamento de gráficos](sandbox-load-reuse.md) vale dentro de cada
pacote. No início do Sandbox, listar as fases ainda abria e validava todo
o pacote X2/12 para distinguir os pontos de retorno dos oito destinos
internos. Agora só a consulta de checkpoints dessa fase exige a leitura.
O seletor conserva o resultado bem-sucedido durante a vida do catálogo.
Uma falha desativa o carregamento da opção e aparece nos detalhes.
É possível reparar o pacote e selecionar a fase novamente.

| Construção do catálogo | Antes | Depois | Bytes alocados antes | Bytes alocados depois |
| --- | ---: | ---: | ---: | ---: |
| Primeira por processo, mediana de 3 | 141,04 ms | 18,92 ms | 36.061.104 | 138.368 |
| Demais, mediana de 24 | 77,525 ms | 0,415 ms | 22.591.696 | 43.544 |

Reprodução no Cloud com .NET 9 Release, versão anterior em `ad6437e2a`.
Alternar três processos por versão, cada um com nove construções de
SandboxLevelCatalog sobre Assets/Levels. Medir apenas o construtor com
Stopwatch.GetTimestamp e GC.GetAllocatedBytesForCurrentThread. Depois de cada
amostra consultar a lista e os checkpoints de X2/12. Em todas as 54 amostras
houve 52 opções e dois pontos de entrada nessa fase. A primeira seleção de
X2/12 ainda paga a leitura do pacote. Havia testes de outras fases em paralelo.
Não extrapolar o tempo do catálogo para o carregamento inteiro.

X2RematchSelectorTests cobre o erro de leitura, a recuperação e a reutilização
sem reabrir o arquivo. Com as referências de Windows Forms 9.0.23, o diálogo,
o designer e o catálogo compilaram juntos. No Windows, medir o tempo até o
primeiro quadro, incluindo criação do dispositivo, áudio e envio das texturas.
Verificar em F8 o erro de um pacote inválido, a seleção das outras fases e o
retorno à fase 12 depois do reparo.

### B52, B55 e B58 · validação no dispositivo

* B52. O [controle de cor das duas formas de Sigma](b52-sigma-colors.md) e o
  [controle de X2](b52-x2-flashes.md) complementam X3BossDefeatTests e
  DopplerSigmaDefeatPaletteTests. Falta validar a composição das explosões
  sobre os chefes no renderizador do Windows.
* B55. X2StagOpeningTests verifica os comandos de desenho do céu e das nuvens
  durante READY e no primeiro deslocamento. Comparar o quadro apresentado.
* B58. X2StagPillarTests cobre os recursos e a descida de 80 passos. Confirmar
  a sobreposição e ouvir os sons nos dois trajetos.

### B61 · cauda de Morgun e ignição do gás na fase de Flame Stag

Os [controles de CPU](../native-morgun/vents.md) isolam o marcador 76 e o
salto do marcador 71. A comparação anterior excluía o contato exato em uma
borda e descartava a área de altura zero. Os dois novos testes do motor
falharam nesses pontos. A posição inteira e os raios inclusivos agora
aceitam o limite em Y 308 e rejeitam 307, nas frações 0, 200 e 255. A pose
13 na visita 126 aceita a linha horizontal também na direção espelhada.

Com o ator e os dois canos em execução, a ignição começa nas visitas 37 e
43. O contato de fogo começa em 38 e 44. Outro teste reproduziu a ignição
indevida quando um inimigo de outro tipo já ocupava o primeiro endereço
com sobreposição. No modo de slots originais o gás agora usa a mesma busca
por endereço de Rightod, com a cauda publicada de Morgun. Um primeiro
inimigo invencível fica fora da busca. Sem slots nativos a consulta
continua buscando Morgun sem simular a ordem de memória do console.

Passaram 23 verificações nos módulos test_x2_morgun_vents, fire e contacts.
A última rodada do motor aprovou 166 testes, incluindo os três testes em
X2MorgunPathTests, os dois casos de ordem em X2GasPipeCameraTests, Rightod,
a abertura de Stag, os pilares, o catálogo e os dois canos de Serges.
Ainda cruzar o disparo letal, a publicação da cauda e a passagem de X na
mesma visita. Também falta comparar as camadas nas duas aproximações.

## B64 · cores dos Installers

A correção `9a4322dd2` seleciona a paleta 5 para o bloco destrutível
e a paleta 4 para o comum, inclusive na troca de ocupante do evento 34.
A conferência de `test_x2_centipede_palettes.py` com a arte habilitada
aprovou os sete testes. Os quatro índices diferentes mudam 1.088 pixels
na pose 0. O teste de fase `X2InstallerPlacementTests` verifica as
16 entradas do bloco instalado nos dois modos. Os Bleckers em X 6320
e 6382 usam a mesma paleta. A [análise](b64-centipede-palettes.md)
distingue esse par dos Installers em 6568 e 6616. B64 fica como entrega
com limites. Falta identificar o par mostrado e conferir a saída final
na tela durante o alarme.

## B66 e B233 · sala dos monitores

O ensaio começa no checkpoint 1 da fase 05 de X2 com a variante original.
Sincronizar o relógio de lógica dos atores e da poeira e a semente $634B
uma vez após READY. A partir daí o teste fornece somente os comandos.
O resumo anterior de 666 visitas permanece como controle. Sem a extensão
de dash mantido, conferem 1.619 visitas consecutivas de 36 a 1654. O
resumo cobre X, Y, câmera, vida, RNG, alarmes, contador de lógica, leituras
concluídas e a lista de posições dos blocos. Os subpixels dos dois eixos
e o contador de proteção são conferidos separadamente.

* No primeiro contato após a queda, $08:BB49 ainda lê a ação $08.
  O salto de 701 leva X a 4518 em 702 com velocidade 376/256.
  Esperar mais uma visita permite 885/256. O ensaio com a extensão
  habilitada preserva 4520 e 885/256 na mesma sequência.
* Em 1137 a nova linha sólida da coluna corrige a lateral de X para
  5273 + 246/256. O bloqueio zera a retomada rápida da caminhada.
  No empate de coordenadas inteiras em 1162 o bloco atinge X pela
  direita. A velocidade passa de 376/256 para −138/256 na visita
  seguinte. Em 1195 o primeiro passo vale 256/256.
* A primeira e a terceira mira terminam a leitura em 602 e 1555.
  A segunda perde X. O contador $0A43 fica em 14 de 512 a 619,
  chega a zero em 633 e os seis períodos de proteção conferem.
  A carga congela em 40 quando o disparo começa em 471. A paleta
  continua alternando. Soltar em 560 consome a carga sem tiro na
  retomada. Soltar em 625 gera o projétil 01. Pressionar em 540,
  dentro da captura, só inicia a carga na retomada se o botão
  continuar pressionado.

Repetir `python -B tools/parity/test_x2_scanner_blocks.py --replay`,
`X2CentipedeBlockStageTests` e `X2LandingPresentationTests`.
A etapa seguinte compara 1.298 registros das miras ativas na rotina 2.
As vagas são 0, 7 e 5. Conferem a estação, o nível de busca e a posição
de cada mira. Antes da inicialização a CPU pode manter coordenadas
antigas na vaga, sem desenhá-la. Esses bytes residuais ficam fora do teste.

A continuação até 3064 acrescenta 1.410 visitas e dois períodos de proteção.
São 3.029 visitas consecutivas no total, incluindo o segundo transporte
de câmera e a entrada de Raider Killer. A vida cai a seis em 2923 e a
dois em 3015. No fim X está em (5666,1471), a câmera em (5632,1296)
e o contador de leituras em dois. O motor aprovou 75 testes direcionados.
Os quatro de `test_x2_scanner_blocks.py --replay` e os seis de
`test_x2_scanner_route.py` passaram na CPU, inclusive as variações
de lotação e as duas ordens de alocação.

B66 passa a entrega com limites. B233 conserva essa categoria. A queda de
blocos e a perseguição estão presentes na fase. A medição integral usa uma
rota, um equipamento e a semente indicada. Não cobre todas as combinações de
armas, vagas ocupadas e gravação e restauração durante a liberação.

## B72 · porta de Crystal Snail

Na fase 06, ponto 2, a [regressão](../x2-snail-cliff-follow.md) compara
três sequências desde a colocação inicial. Foram 980 visitas com HP,
posição inteira e fracionária, rolagem exibida e oito limites de câmera.
As duas aproximações pela esquerda usam saltos nas visitas 313 ou 296.

* À direita, na visita 30, $08:CD3A leva X a 4986 e o piso em $08:D261
  corrige Y de 689 para 687 na mesma visita. Quando a porta abre em 155,
  os limites ativos passam a (4866,4866) e os pedidos a (5120,5120).
* Pela esquerda, na visita 266, completar o passo na rampa ainda deixa
  espaço para tentar o próximo. A colisão de 267 conserva 136/256.
  No salto de 296, Refleczer atinge X em 312 antes da correção do terreno.
  A vida cai de 16 para 14 e o recuo começa na visita seguinte.
* As diferenças horizontais de três pixels durante o tremor desaparecem ao
  comparar a rolagem com o efeito aplicado. O teste mantém a conferência
  vertical anterior e acrescenta a rolagem horizontal.

Passaram 37 testes de motor e 12 de CPU nos arquivos
`test_x2_snail_passage.py`, `test_x2_snail_cliff.py` e
`test_x2_snail_door.py`. Os três controles antigos de porta que exigem
a compilação 999a448e não entraram nessa conta. A porta atual é testada
nos dois modos por `X2SnailCliffTests`. B72 continua em teste no conjunto
dos três jogos. Permanecem os demais percursos e a conferência visual.

## Regressão do lote anterior

Antes dos ajustes complementares de B50 e B61, a suíte Release de
XSharp.Tests executou três grupos sem sobreposição. Passaram 5.339 de
X1 e X3, 4.678 de X2 e 17.765 dos demais, totalizando 27.782 aprovações.
Nenhum teste falhou. Permanecem seis [capturas externas ausentes](prioridades-2027-01-01.md#capturas-recuperadas-e-dependências-externas).
Não somar as rodadas direcionadas a essa contagem. Para retomar, conferir
os casos abertos em ordem, registrar os bloqueios externos e manter as
análises de demos por último.

## Continuação dos relatos de 02/01

1. **Wire Sponge, chuva na borda.** Reproduzido o falso apoio nas duas
   ordens de atualização. O vento conserva a coluna anterior ao deslocar
   meio pixel e resolve a parede antes da queda. O teste de CPU em
   `test_x2_sponge_pipe.py` compara as bordas 3216, 4000 e 4384 em Y=400.
   Com deslocamento à esquerda corrige X e continua a cair. Sem o deslocamento
   registrado, Y volta a 399 com apoio falso. Passaram os dois casos do
   motor e os quatro de controle no cano. Falta repetir o dash no sandbox.
2. **Wire Sponge, eletrificação.** O clarão retirava a cor da carga e o corpo
   permanecia verde. Agora o corpo usa a mesma paleta energizada do gancho
   nas 600 atualizações seguintes à ativação, incluindo a última com contador
   zero. Teste na sala verifica também o retorno ao normal. Conferir a cor
   final na saída gráfica.
3. **Goliath, pilares.** A abertura termina na pose 21 do grupo $9D.
   A rotina $05:B65E não avança mais a animação. O teste em Doppler II
   verifica quadro e posição até a investida, inclusive a ordem das quebras.
   Passaram 45 testes de Goliath e Vile.
4. **Pulso da Goliath.** Os dois efeitos ligados ao projétil seguem
   $05:B76D e $01:FD2F. X3GoliathStageTests verifica o ciclo de 34 passos
   com quatro tamanhos nos dois sentidos. Comparar a composição na GPU.
5. **Ataques de Vile.** Os tiros de X não removem as armas do piloto nem
   da armadura. A coluna de fogo segue fora da câmera até o teto da sala
   ($39:AF5C e $39:B07B). O teste atravessa a parte invisível e retorna.
   Há exceções no original. A bala em $39:B0FE e a armadilha solta em
   $39:B20C conservam a margem da câmera de 32 pixels.
6. **Disparo aéreo de Vile.** $05:A6B9 pede $70 no banco Overlay-60.
   Seis pedidos confirmados no motor. Ouvir a sequência no Windows.
7. **Doctor Doppler.** $13:DA78 envia F6/01. O último golpe inicia o
   fade uma vez. O canal deixa de ser cortado no início do diálogo.
8. **Saída de X.** DoctorDopplerStageTests cobre campanha e sandbox.
   Após o diálogo X inicia o teleporte sem pose ou música de vitória.
   Doppler permanece na sala durante a saída.
9. **Dispositivo central do boss rush.** O teste anterior usava apenas
   o Buster do X3. Os perfis X1 e X2 não acionavam o objeto $65 no
   estágio $0C. X3DopplerTransferTests agora cobre os três perfis,
   dos dois lados, com e sem limite de slots.
10. **Kaiser Sigma.** As duas páginas do corpo ficam ocultas durante
    a espera da introdução. Os olhos já aparecem na sala escura.
    DopplerSigmaFacingTests cobre a sequência antes do combate.
    A observação anterior de que toda a apresentação ficava oculta
    se aplicava apenas ao corpo.
11. **Diálogos por passagem.** GameManager guarda no contexto de sessão
    os IDs de X3 $1A–1E, $31, $34, $3B, $3C e $4A–4C quando a impressão
    termina. A retomada na mesma fase preserva a marca, sair libera outra
    apresentação. Cápsulas, finais e rotas com flags próprias ficam fora.
    X3SigmaHistoryTests e X3FusionStageTests cobrem o histórico e a fusão.
    Ver a [volta pelo esconderijo](#item-11--volta-do-esconderijo-do-vile).
12. **Godkarmachine.** A base bloqueia e causa 8 de dano por contato.
    Ver a [verificação em movimento](#item-12--base-mira-e-disparos-de-godkarmachine).
13. **Barra do Press Disposer.** A inicialização tardia do HUD apagava
    sua visibilidade. Os testes da sala agora cobrem a barra com 32 HP.
14. **Ácido acumulado.** O jato tem folha própria. A faixa opaca no chão
    virou uma camada BG3 com soma pela metade na resolução da fase. O teste
    test_x3_banks13_3f confirma $C9=02, $CA=7F e as cores da paleta $54
    em $0C:DBBA. A inundação visual não altera a física da água. Verificar
    os pixels no Windows, em especial a borda sobre a esteira.
15. **Queda da carga.** $08:CF50 define dano 4. O bloco atinge a cabeça
    durante a queda. Ao pousar permite apoio, transporte e salto lateral.
    PressDisposerStageTests observa a origem do dano e o desvio a 32 pixels.
16. **Texto da engine.** O SDL restaurava a janela com a escala da fase.
    Os avisos de estado, coordenadas e diagnóstico do mapa agora usam
    pixels da saída, restaurando a escala depois do texto. Compilação SDL
    Release aprovada. Conferir salvar/carregar e depuração em 1×, 4× e
    janela não proporcional, com e sem filtro. HUD e diálogos ficam na fase.
17. **Último carrinho de Armadillo.** Em X=6976, atualização 363, faltava
    limpar +$2F em $88:99E9. A sonda curta perdia a rampa e o carrinho
    parava novamente. test_x1_mine_cart_rail reproduz os dois CSV pela
    CPU. MineCartRailTests compara os 411 e 547 passos incluindo piloto,
    contato, velocidade e pose. Passaram os 19 testes do carrinho.
18. **Fábrica de Flame Mammoth, desenho.** $86:B5E9 dá gráficos $45
    ao canhão e $47 à carga. O grupo $45 agora usa a segunda transferência.
    Recompilar os recursos do módulo X1 e comparar a imagem no sandbox.
19. **Duas variantes no gelo.** A fase alternativa troca a lava pelo piso
    $3B. $87:9E96 testa o bit 6 de $1F96. Ambas as cargas quebram ao
    atingir esse piso após a esteira. A fase quente conserva o afundamento.
20. **Laterais da prensa.** A haste e a base agora informam a direção
    de salto. Passaram 71 testes da fábrica, incluindo as duas variantes
    sobre o gelo e os quatro saltos nos dois lados e nas duas alturas.
21. **D-Rex.** $88:BBD0 pede F6/02 após a espera de 40 quadros.
    O controlador reconhece também Native/X1/Music/24. O teste da sala
    verifica volume intermediário, silêncio e parada antes de sair.
22. **Armadillo, B306.** X1ArmadilloStageTests carrega o Buster, aproxima X
    e solta o tiro diante da defesa. X2 não tinha coluna de dano de X1
    e voltava à espera. O golpe carregado agora provoca quatro pixels de
    recuo e a resposta com oito tiros. X3 também precisa reservar o rastro
    sem ocupar os endereços dos objetos de fase de X1.
23. **Mandrill, B323.** X2 e X3 mantinham o corpo na pose 3 durante as
    explosões. A sequência de derrota agora pertence ao chefe. Os testes
    conferem a animação até a remoção nos quatro perfis de X.
24. **Corredor de Sigma III.** Ray Trap reflete sem perder HP. O emissor
    e a linha do Ray Field ignoram as armas. X1RaySensorTests testa a mesma
    arma nos três alvos e mantém os dois cenários de disparo do sensor.
25. **Atordoamento.** $81:923F seleciona $4A, $4B e $4C. A leitura de
    +$17 no pouso de Mammoth confirma as imagens $33 por duas atualizações,
    $34 por três e $4B por 26. A espera começa com a primeira atualização
    já consumida no pouso. $4B e $4C alternam a altura em dois pixels.
    A sequência Stagger usa a pose caída em X1 e X1 estrito. X2 e X3
    mantêm a segunda pose limpa. A escolha depende do perfil do jogador.
    A ação não concede proteção, choque ou piscadas. Um ataque de verdade
    durante a espera reduz o HP e interrompe a pose. A proteção de dano
    recebido antes do atordoamento mantém o próprio temporizador.
    X1StaggerStageTests compara a saída da camada do jogador com os pixels
    da pose selecionada nas primeiras 35 atualizações dos quatro perfis.
    A referência de pose vem da CPU e os pixels vêm da folha do projeto.
    A [comparação de alinhamento](#item-25--atordoamento-de-x-nos-dois-sentidos) foi concluída em memória. Falta testar a GPU.

Na rodada seguinte, passaram 27.821 testes em Release. Seis requerem
capturas externas. Sete falhas apontaram uma reserva indevida do banco
de efeitos e a serialização do contato da prensa. O ajuste separa apenas o
rastro do Buster de X3 em fase de X1 e salva o lado da prensa. Passaram
160 testes dirigidos em uma compilação separada, incluindo os sete casos,
os quatro perfis de atordoamento e as três respostas de Armadillo.
Na seleção ampliada da cópia isolada, 305 passaram e a seleção de Frost
Shield após a transferência falhou. A suíte geral anterior e a repetição
do teste com a compilação padrão passaram. A repetição cobriu 137 casos,
inclusive os sete da rodada geral, a transferência e as poses do jogador.
A nova leitura das 26 áreas de contato de X1 preservou os resultados.
Passaram também 40 testes das rotinas originais em test_x1_player_stagger,
test_x1_factory_chute, test_x1_mine_cart_rail e test_x3_banks13_3f.

Na regressão anterior passaram 27.794 casos, seis foram ignorados e dois
roteiros exigiram recalibração após a mudança da retomada de caminhada.
Na subida de Doppler o perfil X2 cruza 1976 no pixel 1977. Na fábrica a
janela de áudio começa em 1922 e o impacto em 2070. Os 21 testes dirigidos
passaram depois dos ajustes, inclusive os dois roteiros. Repetir a suíte
completa após as próximas mudanças. B73 ganhou a verificação dos sete
primeiros quadros nas duas paredes e nos dois encontros. Os quatro casos
passaram. Falta a gravação completa da parede oposta.

## Mandrill e veículos em 02/01

A regressão de `5e70fd295` passou em 27.829 testes de Release, sem falhas.
Foram 5.365 no grupo X1 e X3, 4.685 no grupo X2 e 17.779 nos demais.
Seis dependem de arquivos externos e foram ignorados. A falha de seleção
de Frost Shield observada na cópia isolada não se repetiu na suíte geral.

Com os recortes de soco, a orientação dos fragmentos e o contato de
Aclanda, a regressão completa passou em 27.837 casos, sem falhas.
O grupo X2 chegou a 4.693. Os outros dois mantiveram 5.365 e 17.779.
As seis referências privadas ausentes são as mesmas do [balanço anterior](prioridades-2027-01-01.md).
O projeto XSharp.Render.Tests compilou em Release para Windows sem erros
nem avisos. As verificações gráficas em memória não exercitam o dispositivo.

### B321, B322 e B323 · Spark Mandrill

[X1MandrillStageTests](../../../XSharp.Tests/X1MandrillStageTests.cs)
compara a camada do ator em 256 × 224 com a folha indexada e as cores
de referência. A leitura direta do PNG dispensa a textura recortada pelo
motor. Um fundo de valor 1 distingue preto de transparência. As 14
verificações de fase e atlas passaram.

* **B321.** A entrada cobre t1 a t212 na fase 6 e na revanche da fase 11
  nos dois modos de alocação da revanche. Confere o primeiro desenho em
  t61 e a subtração por canal a partir de t180. A validação dos dois
  planos do cenário ainda usa amostras de cor.
* **B322.** As duas faíscas da fase 6 são verificadas por 120 atualizações.
  Na revanche a conferência abrange cada faísca ativa e visível no
  percurso de combate, inclusive o trecho vertical. A comparação usa
  a linha de cores 2 e inclui o espelhamento. Falta conferir a composição
  simultânea do corpo e dos dois arcos sobre o cenário no host.
* **B323.** A derrota cobre u0 a u375 nos quatro perfis na fase 6 e em
  duas rotas com tiro letal de Buster na fase 11. O corpo estabiliza na
  pose 5 em u16. O teste acompanha o escurecimento, o clareamento da
  silhueta no perfil estrito e o corte em u374. A referência de cores
  segue a transição de cada perfil. A camada de explosões fica separada.

### B240 e B68 · Rabbit

A [sonda do piloto](../../../tools/parity/test_x2_rabbit_cockpit.py)
executa o embarque e os comandos de soco e salto com o evento da fase 6.
O piloto passa da página $2C:B0A0 para $2C:B5A0. O CX4 determina, por
pixel, onde o piloto está sozinho, onde cobre a máquina e onde está ausente.
A sonda normaliza o espelhamento e registra apenas os resumos numéricos.

O recorte inteiro da folha compartilhada mostrava parte do ombro dentro
do casco. Com X sem peças, as imagens 9, 10 e 11 desenhavam 214, 224 e
224 pixels. As máscaras originais dão 206, 194 e 184. A preparação dos
quadros agora corta os ombros e ajusta o peito na imagem 16 e o topo da
cabeça na 18. Os trajes mistos e as outras máquinas mantêm seus recortes.

A [fase empacotada](../../../XSharp.Tests/X2CrystalBridgeTests.cs)
confere sete poses de ida e volta no chão e sete no ar, nos dois sentidos,
com todas as 16 combinações de peças de X2. As 448 máscaras coincidem e
o piloto fica à frente nos pontos de sobreposição. Após a saída apenas a
máquina desenha no passe do veículo. Passaram os quatro testes da sonda
e compilou o projeto de renderização para Windows. Faltam a leitura de
cores finais nos três drivers e a conferência do poço em jogo contínuo.

### B241 · ponte de Crystal Snail

A [rotina da ponte](../../../tools/parity/test_x2_snail_vehicle.py) grava
$30 em +$11 e $01:F068 conserva o grupo $8B sem espelhamento nas quatro
variantes $85 a $88. A direção inicial da entidade no XSharp invertia
os desenhos. A correção preserva as velocidades de lançamento. A fase
6 verifica os 13 fragmentos por quatro atualizações, incluindo a paridade
da chamada de desenho e os pixels visíveis em relação à câmera, nos dois
modos de alocação. O teste parte do embarque com a câmera liberada.
Falta o percurso completo com os limites normais.

### B243 · Aclanda e a Ride Chaser

Nos eventos 15 e 68 da fase 7, a [sonda de CPU](../../../tools/parity/test_x2_chaser_contact.py)
mantém cada tiro sobre o veículo enquanto a rotina $29:CA69 avança.
O [teste da fase](../../../XSharp.Tests/X2RideChaserStageTests.cs)
embarca no ponto 1, cria o atacante e usa o despachante de tiros. Antes,
a passagem genérica do casco aplicava dano já na primeira atualização.
Agora apenas a passagem do projétil depois de mover pode chamar o receptor.

| Tipo | Primeiro dano | Raios inclusivos X e Y | HP do casco |
|---|---:|---:|---:|
| Corpo estreito | 39 | 16 e 12 | 7 |
| Corpo largo | 35 | 29 e 27 | 7 |
| Cabeça | 2 | 14 e 12 | 8 |

A CPU testa os limites e um pixel além nos dois sentidos. O piloto mantém
16 HP. A rotina $08:D752 consulta o bit baixo de +$0E da submissão anterior.
O segundo percurso coloca o tiro 32 pixels acima da câmera na primeira
visita de contato. Ele continua vivo. Ao voltar sobre o veículo precisa
passar por $00:D859 antes de causar dano na atualização seguinte.
Os três tipos passaram nos dois percursos. Falta comparar uma partida
contínua com múltiplos inimigos ativos.

### Outras verificações

* **B238.** Repetida a sonda de deslocamento. Continua pendente a captura da chama
  no dispositivo durante o percurso com Speed Burner.
* **B239.** A [sonda com X montado](../../../tools/parity/test_mounted_weapon_selection.py)
  começa em t162 da fase 8 de X1 e em t65 da fase 6 de X2. Com as armas
  2, 4 e 16 habilitadas, a sequência de oito entradas produz seletores
  0, 2, 2, 2, 4, 0, 0 e 16. O segundo ombro pressionado junto ao primeiro
  retorna ao Buster. Em X1, após o processamento do jogador, a sonda
  chama $81:99C9 diretamente, omitindo a escrita de SRAM. Em X2 executa
  a passagem do piloto até $00:CEA8. As duas verificações de CPU conferem
  o estado de pilotagem, a cor 9 de OBJ 1, a cor 11 de OBJ 3 com arma
  especial e a barra em (24, 80) com os escritores $80:D90B e $00:D5D1.
  No X2 equipado com capacete a última opção passa de 16 para 20,
  Item Tracer. A primeira versão do teste esperava incorretamente 16.
  A sonda adicional confirmou a opção 20 e as cores $40C4 e $08F7.

  A [fase de X1](../../../XSharp.Tests/MountedWeaponStageTests.cs)
  revelou que o piloto sem peças visíveis mantinha a cor $40C4 ao
  selecionar Homing Torpedo. O jogador já usava $2168. A Ride Armor
  agora desenha pela paleta do jogador quando há arma especial.
  Na fase 8 de X1 e na fase 6 de X2 a sequência verifica X sem peças,
  com botas e com capacete. Compara cor do piloto, visibilidade e
  carga da barra, cor do indicador em X2 e arma e cor após desmontar.
  Após a regressão geral, passaram os 67 testes dirigidos com a
  correção de paleta, além de 51 testes de CPU e da repetição da sonda
  com Item Tracer. Repetir a suíte geral incluindo esses seis novos
  casos de fase. Falta conferir a cor do indicador de X1 e a composição
  no dispositivo.
* **B242.** Repetida a sonda do motor. A escuta com a música da fase e
  o transitório curto do embarque continuam pendentes.

O [roteiro de Windows para B227, B379 e B397](windows-evidence-2026-12-31.md)
continua aplicável. Este lote complementa o índice de 484 IDs. A comparação
das 39 gravações fica para a última etapa.

## Barras de armas, rampa e motor em 02/01

O lote das 04h UTC foi publicado em `aca95d0d7` e no espelho em `00a5aa5`.
Após a publicação, passaram 27.843 testes de Release, 4.693 do grupo X2,
5.365 do grupo X1 e X3 e 17.785 dos demais. Seis casos sem dados externos
ficaram de fora. Os 5.202 arquivos da pesquisa conferiam no espelho.

* **B238.** A [descida da rampa](../../../XSharp.Tests/X2SnailSlopeStageTests.cs)
  compara o desenho da aura em 256 × 224 com o atlas da arma. Da soltura
  até a segunda atualização após perder o chão, entram as imagens 1, 1,
  transparente, transparente, 0, 0 e três intervalos sem fogo. As nove
  comparações passaram nos dois modos de alocação. O controle por dash
  sem tiro também passou nos dois modos. Ainda falta captura do dispositivo.
* **B239.** A [sonda](../../../tools/parity/test_mounted_weapon_selection.py)
  seguiu as oito seleções com X dentro da Ride Armor em X1. O desenho
  dos segmentos usa o índice 11 de OBJ3 para as laterais da carga e 1
  para o centro. O motor mantinha a cor amarela da vida em X1 e X3.
  Cinco casos falharam antes da mudança, três deles dentro da armadura.
  Agora o indicador usa a cor da arma nativa selecionada, preservando
  o desenho genérico para armas de outro jogo. A sonda de X3 também
  verificou as nove seleções. Triad Thunder muda os dois cinzas, Tornado
  Fang muda o contorno e Hyper Charge usa OBJ2 com o amarelo comum.
  Os testes de [desenho](../../../XSharp.Tests/MountedWeaponStageTests.cs)
  verificam o ícone, a carga pela metade e os quatro elementos da barra.
  A [reinicialização](../../../XSharp.Tests/X2WeaponHudResetTests.cs)
  testa duas trocas de recursos em cada jogo. Validar o dispositivo real.
* **B242.** Nos eventos 15 e 68 de Ostrich, o [controle da CPU e do CX4](../../../tools/parity/test_x2_ride_chaser_gear.py)
  e o [motor](../../../XSharp.Tests/X2RideChaserMotionTests.cs) avançaram
  116 visitas por percurso, com dash de 35 a 73. Com o relógio começando
  em 0, 5, 12 e 250, o primeiro pulso entrou em 32, 27, 36 e 22.
  No evento 15 faltou o pulso de 59 com início em 5. No evento 68
  faltou o de 112 com início em 0. Os dois programas concordam sobre
  essas pausas, a troca entre $76 e $77 e as posições finais 1279 e 4001.
  A correção anterior do embarque foi mantida. O transitório de até
  11,24 ms e a escuta com a música continuam pendentes.

Passaram os quatro testes de CPU de seleção, cinco de contato e seis
de `test_x2_ride_chaser_gear.py --replay`. Esse modo exclui três testes
de comparação com uma revisão histórica. Os 95 testes dirigidos de
Release incluem a rampa, as barras e o movimento da Ride Chaser.

* **B321.** A [composição em memória](../../../XSharp.Tests/X1MandrillStageTests.cs)
  verifica 16 instantes da entrada na fase e em duas rotas da revanche.
  A projeção combina o cenário, X e o chefe. O trecho central escurece,
  X mantém os pixels da paleta e a camada de cima cobre parte das mãos
  na pose 13. A comparação inicial contava os pixels ocultos como erro.
* **B322.** Nos dois arcos de faíscas, em dez instantes por arco, a
  diferença entre a cena com e sem a faísca corresponde aos pixels
  da paleta OBJ 6. A leitura isolada continua cobrindo 120 visitas.
* **B323.** A mesma comparação mede o corpo na cena de derrota em
  13 instantes, nos quatro perfis da fase e em duas rotas da revanche.
  No golpe final durante o impacto, foi preciso projetar a posição
  com o deslocamento da câmera. Passaram os dez testes de Mandrill.
  Ainda faltam a captura no dispositivo e a execução dos shaders de
  Direct3D 9. A leitura em memória não substitui essas duas verificações.

## B73 e B76 · parede direita de Crystal Snail

**B73.** A [parede esquerda](x2-snail-west-wall-capture.md) já tinha
referência de vídeo. Na direita, a [nova sonda](../../../tools/parity/linux_x2_snail_east.py)
partiu duas vezes do início de X2 USA com CX4, BizHawk 2.11 e BSNESv115+.
O controle normal e o que pausa entre avanços usaram 100% da velocidade,
sem turbo, som, busca ou salto de quadros. Só o seletor de fase e de ponto
recebeu escrita, nos quadros 902 e 936. Foi uma reprodução controlada
da fase 06, ponto 3. Cada processo registrou dois avisos BadMatch do X11.
As 302 imagens e as 1.510 leituras de WRAM, OAM, VRAM, CGRAM e APURAM
de cada execução coincidiram de 3268 a 3569. Os arquivos ficam privados.

Para repetir fora da árvore Git, passar ao script os caminhos locais em
`--emulator`, `--rom` e `--cx4`, além de uma pasta nova em `--root`.
Definir `XSHARP_TEST_X2_SNAIL_EAST` com essa pasta e `XSHARP_TEST_ROM_X2`
com a imagem local. Em `tools/parity` usar Pillow e executar
`python3 -B -m unittest test_x2_snail_east_wall test_native_obj_order test_x2_snail_capture test_x2_snail_crossing test_x2_crystal_snail_display`.
Passaram 37 testes. A sonda inclui no CSV a leitura adicional de $09D6,
obtida em uma terceira execução até 3280.

* O tiro $1318 em (5605,680) alcança X em (5609,687) na visita 3271.
  O jogador permanece em $16 de 3272 a 3563. Perde quatro dos oito
  pontos de vida na última visita. O recuo começa na seguinte.
* O [teste de vídeo](../../../tools/parity/test_x2_snail_east_wall.py)
  projeta as peças da visita anterior e compara os pixels de X e da
  prisão com a tela, incluindo os demais objetos à frente. Nas 292
  imagens de 3273 a 3564, a câmera sobe na tela por três pixels
  em 14 delas. Na pose 10 sobram apenas (223,187) e (222,188).
* No [teste de fase](../../../XSharp.Tests/X2SnailWestWallStageTests.cs)
  sem sincronização, entrar 14 visitas mais tarde leva à mesma parede.
  O tiro vem de (5598,676). O golpe seguinte libera X na visita 265.
  Para comparar a mesma sequência de ataques do vídeo, o segundo ensaio
  iguala o gerador uma vez ao fim da barra, em 2535, solta esquerda
  uma visita antes e desconta duas repetições sem avanço de lógica,
  em 3020 e 3127. As 297 amostras de posição do chefe e do gerador
  entre 3268 e 3564 dão o mesmo resumo SHA-256 na fase e na CPU.
  Ainda faltam o relógio da barra, a trajetória do recuo antes da
  captura e o vídeo independente da revanche.
* A primeira comparação precisava soltar esquerda três visitas antes.
  O [teste do controle de X](../../../XSharp.Tests/X2IdleControlTests.cs)
  mostra a causa. Ao virar com dash, a parede do lado anterior já
  bloqueou o comando. A CPU executa duas visitas sem movimento,
  quatro a um pixel por visita, uma em repouso e então desloca 376/256.
  O motor entrava no fim do dash e pulava o início da caminhada.
  A correção mantém a saída normal em espaço livre. Com os mesmos
  botões, a posição da parada na fase passou de 5548 para 5553. Ainda
  falta explicar um pixel até os 5554 observados no original. O ensaio
  de composição para em 5555. Em 3015, X tem fração 41/256 no motor
  e 189/256 no original. Uma nova leitura confirmou que o primeiro
  impacto ocorre em 2592 com X em 5584 + 47/256 e o chefe em 5584.
  Em 2593 começa o impulso de –138/256. Conferir a igualdade de
  posições inteiras antes de alterar a correção da parede.

**B76.** Os outros dois tiros chegam à mesma parede. A rotina de
[envio das peças](../../../tools/parity/test_x2_snail_crossing.py) ainda
inclui o último quadro em $0401 tanto no piso quanto na parede e na
expiração em voo. O teste de [dano](../../../tools/parity/test_x2_snail_capture.py)
recebe o golpe a 21 pixels de cada lado. O quadro de impacto conserva
a pose 52 virada para a direita. A pose 51 vira na visita seguinte.
O primeiro confronto revelou duas diferenças de cobertura na fase.
Na visita 3298 apareciam 339 pixels em vez de 327. Em 3563, a mudança
antecipada de direção expunha 332 em vez de 287.

O motor agora desenha a última célula antes de remover o tiro e usa
a orientação da captura no quadro do impacto. A comparação da fase
com a entrada ajustada confere nos 292 totais de pixels visíveis de X,
incluindo 327 e 287 nos dois pontos acima. O teste ainda verifica
o cristal visível em 3565 e a remoção em 3566. Não se altera a direção
do impulso. A comparação de cor pixel a pixel das 292 imagens é entre
a projeção da memória nativa e o vídeo da CPU.

## Regressão anterior à publicação das 05h UTC

Passaram 27.857 testes em Release antes das últimas mudanças no giro
de X, no último quadro do projétil e na orientação da pose. Seis casos
ficaram sem as [referências externas](prioridades-2027-01-01.md#capturas-recuperadas-e-dependências-externas).
As três partes terminaram sem falhas. Com as últimas mudanças, passaram
249 testes dirigidos em Release. A seleção inclui as duas paredes,
a fase de Gator e as regressões de dash, de caminhada e de agarrões.
Repetir o conjunto completo depois da publicação.

## B73 e B76 · da porta até o segundo impacto

Depois da publicação das 05h UTC (`0b833d870` e `3b0245f`), passaram
27.861 testes em Release. Seis dependiam de material externo. Os 5.202
arquivos da pesquisa coincidiam nos dois repositórios.

* **B73.** O desvio de um pixel veio do primeiro golpe. O XSharp usava
  a fração de X para decidir o lado do recuo. A [sonda de contato](../../../tools/parity/test_x2_snail_capture.py)
  variou a distância inteira entre −1 e +1 e a fração entre 0, 47
  e 255. No empate a CPU aplica o golpe da direita. A saúde muda em
  2592, o impulso começa em 2593. Mantendo a esquerda de 3016 a 3058
  inclusive, X para em 5554 + 85/256. Foi retirado o ajuste do botão.
* **B76.** O golpe do próprio chefe sobre o cristal conserva a captura,
  a orientação e a velocidade nula em 3563. Em 3564 o motor solta X
  e aplica o recuo. Foi removido o ajuste local da pose. A comparação
  conjunta de X e Y e das duas velocidades de X em unidades de 1/256,
  das coordenadas inteiras do chefe, da vida de X e do gerador aleatório
  confere nas 1.032 visitas de 2535 a 3566, incluindo as duas colisões.
  Continuam a conferir as 292 contagens de pixels.

A [fase](../../../XSharp.Tests/X2SnailWestWallStageTests.cs) agora importa
o relógio e a semente uma única vez em 1420, antes de caminhar para a
porta. Na fase 6 o chefe pede o conjunto 8 e aguarda o fim da transferência
de gráficos. O teste informa ao motor quando a fila está ocupada e omite
as visitas sem avanço do relógio. Esses intervalos não são constantes
de tempo na lógica do chefe. Duas leituras [desde a partida](../../../tools/parity/linux_x2_snail_east.py)
conferem em modo contínuo e com pausa por quadro. De 1421 a 2534 o
[teste da CPU](../../../tools/parity/test_x2_snail_east_wall.py) compara
a posição de X, câmera horizontal, relógio e semente, incluindo também
as velocidades de X, posição e vida do chefe a partir de 1745. Antes
disso, entre 1664 e 1744, a CPU conserva 116/256 na velocidade horizontal
sem mover X e o motor grava zero. O teste não compara a velocidade na porta.
A liberação do controle ocorre em 2536. Passaram 53 testes de CPU e
vídeo e cinco testes da sala. Verificar ainda a fila no host real.

## B238, B240 e B241 · da largada ao fundo do poço

As comparações do lote das 05h foram publicadas em `0b833d870` e
`3b0245f`. A regressão de Release imediatamente anterior a este lote
passou em 27.861 casos, com seis omitidos.

### B238 · descida com gelo

O passo normal recebia mais 80/256 de pixel da regra de rampa seca em
1821. A [rotina de caminhada](../../../XSharp/Engine/Entities/Player.cs)
mantém 376/256 no gelo de X2. O deslizamento contribui separadamente.
A [sonda](../../../tools/parity/test_x2_snail_vehicle.py) confirmou
a soltura do Speed Burner em (184768, 170052) em unidades de 1/256 de
pixel. O primeiro passo sem apoio é o de índice 6, um depois do teste
anterior. Os sete avanços de 2157 são seguidos de 1008 e 2141.
A [fase](../../../XSharp.Tests/X2SnailSlopeStageTests.cs) compara agora
dez imagens da aura, além da descida por dash, nos dois alocadores.
Continua pendente a captura do dispositivo.

### B68, B240 e B241 · percurso contínuo

Com os limites de câmera da fase 6 e o ponto de retorno 0, as duas
execuções de [linux_x2_snail_east.py](../../../tools/parity/linux_x2_snail_east.py)
com `--shaft` começam ao ligar o console, sem filme. A única escolha de
fase e ponto ocorre em 901 e 935. Compare os dois arquivos privados
`normal/probe.csv` e `paused/probe.csv` com `test_x2_snail_vehicle.py`,
apontando `XSHARP_TEST_X2_RABBIT_SHAFT` para o diretório pai.

O [teste da fase](../../../XSharp.Tests/X2CrystalBridgeTests.cs) importa
relógio 221 e semente 62622 uma vez ao fim de READY em 1420. Segura
direita e aperta salto de 1612 a 1631. Compara em 1.010 quadros de 1421
a 2430 a posição e a velocidade de X, a posição da Rabbit em unidades de
1/256 de pixel, vida de X, semente e as duas coordenadas da câmera
publicadas para os eventos. A sonda isolada a partir de 1913 verifica
356 visitas do veículo e da ponte, com os limites e o contato fornecidos.

| Quadro | Verificação |
|---|---|
| 1664 | O segundo Batton atinge X em (494, 605). X fica com 15 HP. |
| 1880–1893 | O marcador solicita a Rabbit. A inicialização precede a queda e o contato com o chão. |
| 1913 | X embarca. A câmera recebe a posição do piloto antes do movimento da máquina. |
| 2198–2227 | A ponte entra no alcance, o corpo do Refleczer tira dois HP da máquina em 2204 e a ponte dá lugar a 13 fragmentos em 2227. |
| 2245–2249 | O feixe inicia voo, avança duas vezes e perde a janela de desenho. A rotina de retirada precede a liberação da vaga. |
| 2251–2253 | A Rabbit pousa em Y 1302. Após o pouso, o efeito central ocupa uma vaga, depois saem as nuvens em (1530, 1330) e (1509, 1330). |
| 2335–2430 | O feixe removido já não provoca o segundo impacto. O casco mantém 30 HP. |

O teste do pouso limita a folga de dois pixels à leitura dos espinhos
pela máquina. O tremor alimenta o deslocamento vertical da câmera.
A CPU e o motor verificam de zero a três vagas para efeitos. Cada
nuvem aceita consome uma chamada aleatória. O efeito central reserva
a vaga pelo tempo do script, mas falta a sequência visual independente
da folha $1E, imagens 36 a 40. A verificação do piloto nos três drivers
continua pendente.

A rotina de [Batton](../../../XSharp.Enemies.X2/Enemies/Functional/X2BattonBone.cs)
para o evento $50 usa o contato antes de recalcular o voo. O teste de
[Fishern](../../../XSharp.Tests/X2FishernStageTests.cs) esperava que X
saltasse em 148, durante o recuo agora iniciado em 127. Os saltos de
aproximação em 185 e 267 restabelecem o percurso nos dois alocadores.
Mantidas as condições para o retorno do peixe e a escalada da parede.

## B242 e B243 · primeira viagem em Ostrich

A nova opção `--chaser` da [captura](../../../tools/parity/linux_x2_snail_east.py)
seleciona a fase 7 em 901 e o ponto 1 em 945. As duas execuções de 2.430
quadros, uma contínua e outra com pausa entre quadros, geraram registros
iguais. Usar `XSHARP_TEST_X2_CHASER_RUN` para esses dois diretórios e
`XSHARP_TEST_CX4` para o firmware na [regressão](../../../tools/parity/test_x2_chaser_contact.py).
As execuções medem a lógica e a geometria. Falta ouvir o motor de B242
junto com a música no dispositivo.

| Quadro | Registro de B243 |
|---|---|
| 1420 | X em (576, 5471), relógio 200 e semente 14352. |
| 1569 | Embarque em (824, 5523) com 10 HP no casco. |
| 1726 | O primeiro Crash Roader reduz a vida do casco para 8. |
| 1911 | O segundo contato deixa o casco com 6 HP. X conserva 16 HP. |
| 2018 | A superfície do evento 55 corrige o casco de Y 5058 para 5049 e grava resposta 1. |
| 2019–2020 | O veículo entra no estado terminal em (2373, 5051) e X sai em (2377, 5032). |

Há cinco quadros sem avanço do relógio antes do impacto com a estrutura.
Descontando essas repetições, o XSharp manteve os dois eixos do veículo
em unidades de 1/256 de pixel de 1487 até 2017. O primeiro dano ocorreu
em 1727. A semente divergiu nesse instante. O segundo dano ocorreu em
1911. O veículo passou pelo evento 55 sem contato e só quebrou em X 2531.

**Diagnóstico antes da correção.** A [leitura da câmera](../native-code/x2/x2-proximity.md)
começa em Y + 16. O preenchimento inicial do motor começa em Y − 32 e
ativa o evento 4 em (596, 5342) acima do ponto inicial. Ele deixa frações
de posição para a vaga reutilizada pelo primeiro Crash Roader. Ao excluir
os três marcadores acima do ponto inicial na sonda local, a primeira batida passou para 1726. A segunda
foi para 1912 mesmo com os dois inimigos nas posições esperadas. A [rotina do inimigo](../native-code/x2/x2-actor-crash-roader.md) chama $08:D752 depois do movimento. O casco no motor consulta a caixa do inimigo antes desse avanço.

O [evento 55](../native-code/x2/x2-actor-48.md) precisa de controlador.
Em 1969, 2018 e 2024, a execução isolada da CPU com o CX4 reproduz os
13 pares de coordenadas dos segmentos. O teste verifica ainda as duas
bordas verticais e a mudança de resposta de 1 para 4 no ângulo $01C0.

A sonda da [fumaça de dano](../native-code/x2/x2-pool-f653-31.md) isolou
o primeiro par de chamadas aleatórias em 1727 e o segundo em 1728.
O emissor inicial usa a posição anterior ao deslocamento. As emissões
seguintes usam a posição após o deslocamento. Com todas as vagas ocupadas
a CPU salta as duas chamadas. O motor ainda precisa dessa emissão.

## Regressão anterior à publicação das 06h UTC

Passaram 27.866 testes de Release, distribuídos entre X2 (4.698), X1 e X3
(5.365) e demais casos (17.803). Seis testes opcionais foram omitidos.
A captura de Frost Shield permaneceu idêntica à referência local da
regressão anterior. Esta repetição não resolve a paridade das 39 demos.

A seleção final de 111 testes da CPU passou. A verificação das leituras
de fragmentos detectou seis arquivos de origem alterados. Reexecutadas
as sete rotas, o conteúdo das 229 leituras e dos 624 controles continuou
igual. Apenas as seis assinaturas de origem mudaram no [registro](../native-x2-fragment-reads/x2.json).
O inventário de 484 IDs e os índices das três CPUs continuam na auditoria.

## B243 · da primeira batida ao fim da rampa

A [regressão do motor](../../../XSharp.Tests/X2RideChaserStageTests.cs)
parte de READY com relógio e semente alinhados uma vez em 1420. Segura
direita até 2430. Nas duas execuções externas, os 1.010 quadros de vídeo
correspondem a 947 atualizações do relógio $09CC. A [regressão de CPU](../../../tools/parity/test_x2_chaser_contact.py)
e o motor agora produzem a mesma assinatura nos 947 passos. Ela cobre
os dois eixos da câmera e de X em pixels, HP do piloto e do casco, posição
do casco em 1/256 de pixel e estado do gerador aleatório.

* O preenchimento inicial de X2 em $00:8EB5 percorre oito linhas de dez
  colunas a partir de Y + 16. A restauração de vistas e as transferências
  curtas preservam a leitura completa. O evento 4 acima da câmera deixou
  de antecipar a ocupação de uma vaga no primeiro checkpoint.
* Os [Crash Roaders](../../../XSharp.Enemies.X2/Enemies/Functional/CrashRoader.cs)
  testam o casco depois de se mover. O dano ocorre em 1726 e 1911. A
  fumaça usa duas chamadas aleatórias por partícula admitida, primeiro
  antes do movimento e depois ao fim da atualização. O teste com o
  conjunto cheio verifica que as duas chamadas são puladas.
* O [controlador do evento 55](../../../XSharp.Enemies.X2/Enemies/Functional/OstrichSegmentedSlope.cs)
  ocupa até 13 vagas. Os testes cobrem as 35 inclinações, o limite
  horizontal, as duas bordas verticais e a mudança de resposta em $01C0.
  A correção de 2018 atinge só o casco. X sai em (2377, 5032) e
  acompanha a inclinação até deixar a superfície. A quebra inclui tremor,
  emissão a cada quatro pulsos do relógio e sorteio do som a cada 16.
  Na quebra, 2020 e 2021 compartilham o relógio. O teste usa a última
  leitura do passo, que inclui as chamadas dos 19 fragmentos.
* A rotação usa quatro faixas por transferência. A referência tem
  a inclinação inicial 416, um quadro misto com 416, 416, 418 e 420
  e a posição final 422. O teste compara os índices de cor de 32 × 32
  e a seleção do quadro em jogo. As duas execuções concordam nas
  36 amostras de VRAM e CGRAM. Falta conferir a composição na saída
  de vídeo e repetir a passagem em outras condições de tiro.
* O alcance de seis pixels em $08:CDE4 inclui o primeiro pixel sob
  os pés. Na parede, X passa por Y 5257 em 2231 e chega a 5263 em 2232.
  A prova isolada cobre as duas direções. Na [fábrica](../../../XSharp.Tests/X2FactoryPlaybackTests.cs),
  com as vagas originais, X estabiliza em 1932. O teste dispara em
  1954, mede 19 pulsos a partir de 1938 e verifica o recuo em 2085.
  Mantidos o modo com vagas livres e o controle de carga e explosões.

## B242 · duração dos pulsos do motor

A [sonda do driver](../../../AudioExtractor.Tests/RideChaserVoiceTests.cs)
aceita também o núcleo em memória bsnes-mercury para efeitos. A exportação
mantém a exigência de Snes9x. Para repetir no Cloud, indicar o núcleo
Accuracy em `XSHARP_TEST_AUDIO_CORE`, o firmware local ao lado do núcleo
e a entrada de X2 em `XSHARP_TEST_ROM_X2`. Rodar `dotnet test AudioExtractor.Tests -c Release --filter FullyQualifiedName~RideChaserVoiceTests`.

Passaram os 36 testes selecionados de efeitos. Nas 19 fases, o comando
$03 após $75 corta a virada no primeiro intervalo de vídeo. Em cinco
fases, a sonda também comparou os comandos $76 e $77 com e sem a virada,
30 visitas após o embarque e novamente 16 visitas depois. A diferença
máxima de duração audível foi de duas amostras estéreo a 32.040 Hz.
A comparação mede duração. As ondas diferem. Permanecem a diferença
do transiente inicial de até 11,24 ms e a escuta da mistura com música
em dispositivo.

## B241 · efeito no pouso sobre os espinhos

As duas novas execuções de `--shaft` conservaram o percurso anterior e
geraram 35 pares idênticos de WRAM, OAM, VRAM e CGRAM, em 2227–2232 e
2250–2278. A [sonda do pouso](../../../tools/parity/test_x2_snail_vehicle.py)
usa `XSHARP_TEST_X2_RABBIT_SHAFT` com os dois subdiretórios `normal` e
`paused` atualizados. O objeto $10/13 está em (1520, 1302), separado das
duas nuvens. A rotina $03:8C0D combina direção e atributo. A vaga $18B8
inicializa em 2253, entra na fila zero em 2254 e é liberada em 2274.
As poses 36 a 40 aparecem em OAM entre 2255 e 2274, com a câmera da visita
anterior. A última permanece durante o marcador de encerramento. As seis
peças de 8 × 8 usadas pela sequência vêm do recurso $25 a partir de $1300.
Ainda falta mostrar o efeito no motor e conferir a sua ordem com o piloto.

### B241 · vaga e iluminação da fase

A distribuição diverge antes da ponte. Em X2, o [ciclo de cor fixa](../native-code/x2/x2-pool-f653-27.md)
entra em $1838, entre os programas $33/13 e $33/12. O XSharp
atualmente coloca o segundo programa nessa vaga. No pouso, o efeito
central fica em $1878 em vez de $18B8 e as nuvens em $1A38 e $1A58
em vez de $1A58 e $1A78.

A captura de `--shaft` grava também `cycle.csv`. Os dois modos deram o
mesmo resultado na execução inicial e na repetição do comando atualizado.
A vaga é ocupada em 1023. A primeira visita em 1069 seleciona adição
no BG1. O relógio de X permanece em 33 enquanto o ciclo avança. Em 1420,
a componente azul atinge 5 com seis visitas de espera restantes.
A sonda isolada reproduz os registros e canais de 1023 a 2430, incluindo
dois ciclos de 498 atualizações, e testa a rejeição de outra instância.
Falta portar o controlador $27 com a ordem de entrada e a adição de cor
restrita ao BG1. Conferir o efeito de pouso e as vagas após essa mudança.

## Regressão anterior à publicação das 07h UTC

Em Release, passaram 4.703 testes de X2, 5.365 de X1 e X3 e 17.808
dos demais grupos, total de 27.876. Seis testes opcionais omitidos cobrem
duas rotas de Jamminger, gráficos de Penguin, cor da rodovia, coordenadas
de interrupções do CX4 e estados locais do Snes9x. A repetição de Frost
Shield permaneceu idêntica ao controle local. A seleção de CPU passou
nos 117 casos. O inventário de 484 IDs permanece em vigor, com a
validação em dispositivo e as comparações finais das demos em aberto.

## B240 e B241 · da colisão até o último fragmento

A [coleta de X2](../../../tools/parity/linux_x2_snail_east.py) com `--shaft`
registra as quatro memórias em 2204–2314. As execuções normal e pausada
coincidiram nos 111 quadros. As posições da câmera vêm dos registros
publicados pelo jogo, incluindo o tremor. A [sonda](../../../tools/parity/test_x2_snail_vehicle.py)
projeta os objetos na ordem da OAM, em 256 × 224, e considera o atraso de
um quadro. Para repetir, use `XSHARP_TEST_X2_RABBIT_SHAFT` com os diretórios
locais `normal` e `paused`. Os arquivos de captura ficam fora do Git.

* **Iluminação.** O controlador $27 ocupa $1838 entre os dois programas
  de paleta. O motor acompanha dois ciclos de 498 visitas durante READY e
  a descida, em ambos os modos de alocação. A entrada de outro marcador
  preserva a fase do ciclo. A soma de vermelho e azul se aplica às duas
  prioridades de BG1. A via de CPU e a seleção dos parâmetros do shader
  foram exercitadas em 1024 × 896.
* **Impacto.** Após o contato com Refleczer em 2204, o efeito $2C/13 segue a
  posição inteira da máquina e mantém a direção inicial. Ele usa OBJ 0
  e ocupa $1878 de 2205 a 2225, inclusive quando o casco pisca. A liberação
  em 2226 deixa a primeira vaga para a ponte. Em outro percurso, o impulso
  $2C/12 acompanha o salto e dez pulsos do voo, com duas visitas visíveis
  por emissão. Com o emissor nativo desabilitado, o impulso usa a imagem
  combinada da folha anterior.
* **Pouso.** A reserva central $10/13 em $18B8 agora desenha as poses
  36–40 da folha $1E com OBJ 5. As nuvens ficam em $1A58 e $1A78. O teste
  verifica separadamente os pixels das cinco poses de pouso e das cinco
  poses de impacto. A rejeição por falta de vagas preserva a semente.
* **Ponte.** As 924 observações de 13 fragmentos incluem a vaga, imagem,
  contador, posição em subpixels e visibilidade. O tremor tira uma peça da
  janela em 2260. A ordem de criação invertia a prioridade entre as peças em
  12 quadros. Na fila zero o menor endereço ganha as sobreposições.


A comparação na ordem de desenho do motor passou para impacto em 22
quadros (1.028 pixels opacos somados), pouso em 22 (1.110) e fragmentos
em 87 (41.983). As 924 visitas coincidiram. O impulso usa a pose 41.
Passaram os 117 controles de CPU e projeção de X2. Ainda cabe medir no
dispositivo o resultado dos shaders e o conjunto veículo e piloto com
todas as camadas. A compilação para Windows confere as interfaces.

## B206 · saída de dash durante a tempestade

O [controle de CPU](../../../tools/parity/test_x2_sponge_pipe.py)
compara as bordas X = 3.216, 4.000 e 4.384. São 21 percursos de 48
visitas na fase 02 com a rotina do vento, segurando direita e dash por
8 a 14 visitas. A [fase no motor](../../../XSharp.Tests/X2SpongeStormStageTests.cs)
carrega o pacote, liga a tempestade pelo controlador e aguarda o vento
ativo. Coloca X 19 pixels antes da borda, com os limites da câmera
desligados para permitir o início local. A verificação de posição e
velocidade em subpixels passou nos 12 cenários, inclusive três sem limite
de vagas. Não houve queda presa na parede.

* Com 9 e 10 visitas faltava meio pixel na primeira queda. Quando o
  vento antecipa o movimento, o motor agora aplica a gravidade pendente.
* Com 12 visitas X desce a seis pixels da borda até a rampa. Com 13,
  o motor mantinha Y = 417,5. A atualização de pouso volta a consultar
  o piso durante o deslocamento e chega a 416,5 como no original.
* Os oito testes do cano passaram. Para repetir a comparação histórica
  use `XSHARP_TEST_X2_PIPE_BUILD` e a revisão `ce0f310a6`. No Cloud o
  Roslyn do .NET 9 recompilou em separado o núcleo, as dependências
  de jogo e o conjunto de testes usado pela sonda. O controle verificou
  os pares DLL/PDB e os hashes das oito fontes. A versão de trabalho
  passou também nos 2.944 registros do cano. O percurso completo desde
  o início com a câmera livre para seguir X ainda precisa de conferência.

## Item 25 · atordoamento de X nos dois sentidos

A [sonda de X1](../../../tools/parity/linux_x1_boss_entry.py) usa BizHawk
2.11 com Snes9x e Pillow. Passe `--root` com uma pasta privada nova,
`--rom` com a imagem local e `--emulator` com o executável. Repita
em outra pasta com `--left`. Para reler, use `--verify` com a mesma
pasta e direção. A partir do início do jogo, a sonda escreve apenas a
fase 04 no quadro 708 e o ponto 2 no quadro 1.319. Em cada direção
as duas execuções, normal e com pausa, coincidiram em 2.525 leituras
de estado e 65 imagens de 2459 a 2523.

O [teste de fase](../../../XSharp.Tests/X1StaggerStageTests.cs) usa
o pouso real de Mammoth e posiciona X no início da ação $36. As 62
posições de X em subpixels coincidiram antes da mudança. O teste anterior
comparava a pose à própria folha e não detectava o erro de alinhamento.
A imagem do emulador mostra a visita anterior. Descontando a câmera
e o tremor, foi preciso subir as poses $33 e $34 em dois e um pixels e
deslocar $4B e $4C um pixel na direção de X. Na paleta normal de X1 o
cinza de índice 14 usa $4210. O cadastro preserva a cor de origem para
indexar a folha comum.

A comparação independente usa as 13 cores de X numa janela de 45 × 43
que o separa da esteira e do cenário. As 61 poses exibidas por orientação
e a posição na liberação coincidiram em X1 e X1 estrito. Passaram os
dez casos de fase e 22 controles de CPU. Ainda cabem o teste na GPU e
o controle de queda em declive. A captura usa o piso da sala de Mammoth.

## B321 a B323 · sala de Mandrill no Snes9x

Use a [sonda dos chefes de X1](../../../tools/parity/linux_x1_boss_entry.py)
com `--mandrill`. No quadro 708 selecionamos a fase 6. O ponto 2
precisa ser escolhido no quadro 1310, depois do reset e antes da leitura
das cores. A primeira tentativa em 1319 ainda levava X à porta, mas
conservava a paleta do início da fase. Essa coleta foi descartada como
referência da sala. A sonda exige objeto 6, paleta 3 e os valores $3AB3
e $1482 em $0352 e $03E8 no quadro 1420. Na execução normal e na pausada
coincidiram as 2.596 leituras de estado e as 355 imagens.

* **B321.** Nos primeiros 179 passos o jogo usa $AF em $2131. O bit 5
  inclui a cor de fundo na subtração. O motor deixava até 700 pixels
  acesos nas frestas do teto. Na passagem para $9F o fundo volta ao
  normal e o corpo entra na subtração. Em X1, as entradas 1 e 13 de
  OBJ 1 são ambas $739C. A diferença de três pixels no rosto de X
  ajudou a localizar a segunda entrada.
* **Espera de X.** Ao assumir o controle da porta, Mandrill pede uma
  nova espera. Os 80 passos de olhos abertos começam na próxima visita.
  Reiniciar toda espera interferia com a restauração de um estado com
  70 passos restantes. O reinício agora é explícito nessa passagem de
  controle. A restauração e a espera anterior continuam cobertas.
* **Medição.** [X1MandrillStageTests](../../../XSharp.Tests/X1MandrillStageTests.cs)
  compara a sequência RGB completa em memória com 1906–2117. Os 212
  quadros, com 256 × 224 pixels e cinco bits por canal, coincidiram
  inclusive nas piscadas de olhos. O teste da revanche mantém as 16
  amostras na fase 11. Esta referência de tela inteira vale para a fase 6.
* **B322.** A primeira descarga ocupa $1428 e $1468. A comparação
  entre a folha do projeto com OBJ 6 e a imagem do emulador, de 2473
  a 2592, encontrou 37.833 e 55.909 correspondências de pixel por arco.
  A máscara inteira coincidiu em 21 e 67 quadros respectivamente.
  Os demais têm sobreposições, inclusive da barra de HP e do mapa.
  Num controle adicional em memória, a camada superior do mapa da
  fase separou as sobreposições. Fora dos dois retângulos dos medidores
  (X de 8 a 23 e 232 a 247, Y de 12 a 96), as 1.266 diferenças ainda
  sem explicação no segundo arco coincidiram com o primeiro arco em
  16 quadros. Falta automatizar essa comparação na fase com os dois
  arcos, a camada superior e as máscaras reais dos medidores.
* **B323.** A regressão de derrota passou nos quatro perfis e nas duas
  rotas da revanche. Esta captura termina após a primeira descarga.
  A derrota ainda precisa de uma referência contínua com explosões.

Passaram 26 controles de CPU de Mandrill e 64 casos dirigidos do motor
com o ajuste da espera. A verificação em memória não cobre a GPU.

## Regressão anterior à publicação das 08h UTC

* A rodada geral de Release após a correção de atordoamento aprovou
  27.904 casos. São 4.729 no grupo X2, 5.367 em X1 e X3 e 17.808 nos
  demais. Os mesmos seis controles opcionais ficaram sem insumos.
  A saída de Frost Shield permaneceu idêntica byte a byte.
* A rodada seguinte com a entrada de Mandrill encontrou uma regressão
  na restauração do contador da espera. Após restringir o reinício ao
  pedido da porta, passaram todos os 4.951 casos do grupo de física
  e os 64 dirigidos, incluindo a restauração com 70 passos, as duas
  orientações do atordoamento e a comparação de tela inteira.
  Os oito controles de B206 foram repetidos com o núcleo recompilado.
* Os projetos XSharpDX9 e XSharp.Render.Tests compilaram em Release
  sem erros ou avisos. O roteiro de [B227, B379 e B397](windows-evidence-2026-12-31.md)
  permanece externo. A compilação cruzada não executa o driver.
* Passaram os três controles de retomada dos 484 IDs, os índices das
  rotinas, o catálogo e as 11 verificações de sincronização e contato.
  As referências visuais, a imagem de cada jogo e as gravações ficam
  fora dos repositórios. As análises das demos permanecem na etapa final.

## B322 e B323 · descarga e derrota na fase 6

O [roteiro de X1](../../../tools/parity/linux_x1_boss_entry.py)
aceita `--mandrill` e `--mandrill-defeat`. Em cada modo há duas
partidas do Snes9x no BizHawk 2.11, uma normal e outra com pausa
inicial. Usar uma pasta privada distinta por modo. O parâmetro
`--verify` confere as duas observações após a captura.

### B322 · ordem dos raios

* A [sonda da CPU](../../../tools/parity/test_x1_mandrill_planes.py)
  confirma a fila 4 no corpo e a conservação do byte $12 nos
  dois projéteis, inclusive com valores anteriores 6 e 2.
  Repetir na fase 6 e na revanche da fase 11. Com as duas vagas
  inicialmente limpas, $1428 e $1468 usam a fila 0. A primeira
  vence quando os dois arcos ocupam o mesmo pixel.
* A [regressão da fase](../../../XSharp.Tests/X1MandrillStageTests.cs)
  fixa a posição 7473 na preparação, a vida de X em 10 e a escolha
  de subir após a descarga. A comparação começa no disparo. Os
  dois alocadores reproduzem os 120 quadros dos dois arcos, incluindo
  o segundo tremor ao bater no teto. A assinatura usa posição, pose
  e a cor que ficou visível sobre cada pixel opaco dos arcos.
  São 147.748 posições distintas no conjunto dos quadros, 22.542
  dentro dos retângulos das barras. As 1.266 divergências nas
  interseções ficaram resolvidas. A barra do chefe de X1 passou a
  usar o emblema monocromático e as cores da borda de X1.
* O teste de imagem inclui as sobreposições do mapa, do outro raio
  e das barras. A aproximação anterior ao disparo e a composição
  integral da revanche permanecem fora desta medição.

### B323 · último tiro durante o salto

* A captura entra na fase 6 no quadro 708 e no ponto de retorno 2
  em 1310. Após a entrada do chefe, ajusta sua vida para 1 em 2336,
  aciona o tiro em 2340 e registra o acerto em 2363. Os 518 quadros
  de vídeo de 2362 a 2879 incluem a imagem anterior ao golpe e a
  imagem posterior à retirada. O relógio $0B9C separa 505 atualizações.
  O corpo permanece em (7623, 910), para de ser desenhado em 374
  e é removido em 504, contando o acerto como zero.
* O verificador compara 256 palavras de cor por atualização, 129.280
  ao todo. Em X1 estrito o vermelho recebe sete níveis antes da
  saturação. O mapa clareia enquanto o corpo escurece. A silhueta
  volta a clarear e o mapa recupera as cores por um piso decrescente.
  A [regressão de paleta](../../../XSharp.Tests/X1DefeatPaletteTests.cs)
  usa também as amostras de Penguin e mantém os outros perfis.
* O teste da fase usa o tiro comum de X, com a escolha do salto e a
  vida do chefe controladas. Confere os 835.922 pixels opacos do
  corpo nas 374 poses submetidas, usando a paleta de trabalho.
  A tela externa mostra diretamente 512.139 correspondências,
  incluindo 66 poses completas. Fumaça, explosões e sobreposições
  limitam a comparação direta. Permanecem a composição integral
  das explosões, a revanche e o teste dos shaders no dispositivo.

## B243 · duas passagens completas pela rampa

O [roteiro de X2](../../../tools/parity/linux_x2_snail_east.py)
parte do início do jogo no BSNESv115+ e seleciona a fase 7 e o
ponto de retorno 1. As duas rotas seguram direita. A segunda
aciona Y uma vez no quadro 1972. Para repetir o teste, passar
as pastas privadas de cada par normal e pausado nas variáveis
da tabela e executar [test_x2_chaser_contact.py](../../../tools/parity/test_x2_chaser_contact.py).

| Opção | Variável | Atualizações | Saída de X | Telas completas |
| --- | --- | ---: | --- | ---: |
| `--chaser` | `XSHARP_TEST_X2_CHASER_RUN` | 947 | (2377, 5032) | 52 |
| `--chaser-shot` | `XSHARP_TEST_X2_CHASER_SHOT` | 948 | (2377, 5039) | 27 |

* A [regressão em Release](../../../XSharp.Tests/X2RideChaserStageTests.cs)
  alinha relógio e semente antes do percurso. Compara a trajetória
  até 2430, a imagem RGB de 256 × 224 e as máscaras independentes
  da rampa e dos fragmentos. As 79 telas amostradas coincidem
  por inteiro. A contagem exclui os campos de vídeo repetidos.
* O pivô fixo aparece junto das treze peças móveis. As treze
  participam da colisão com o tiro. O último quarto da transferência
  de imagem já aparece na atualização em que é enviado.
* O evento $28 mantém uma vaga mesmo sem mostrar as faixas. A CPU
  habilita a transferência de 1584 a 5807 e retira o evento abaixo
  de Y 1152. Cada faixa recebe o tremor antes da divisão da rolagem.
* O rastro guarda a posição da moto na criação. A animação não
  consome outra atualização para inicializar. Corrigida a origem
  horizontal das três poses de chão. Na rota sem tiro, $1818 passa
  do rastro em 1998 para a areia em 1999. Em 2000 o contador da
  areia já vale 4. Essa ordem preserva a alternância de desenho dos
  19 destroços na fila 0. Continuam fora desta captura o impulso
  contínuo, outras armas e a mistura sonora de B242.

### B242 · comparação histórica da Ride Chaser

A [sonda de marcha](../../../tools/parity/test_x2_ride_chaser_gear.py)
voltou a executar os nove controles em modo `--managed`. Os seis de
`--replay` também passaram. Para os três adicionais foi necessário
recompilar as fontes da revisão `b278f85d` em pasta privada, com
símbolos portáteis, os dois recursos da moto e a fase 7 da mesma
revisão. A sonda verifica os documentos dos símbolos e os resumos
dos arquivos antes de comparar os resultados. Essa execução reproduz
as diferenças da compilação histórica. O percurso atual é coberto
separadamente pelo teste de B243.

Uma terceira passagem de investigação segurou o impulso de 1952
a 2050. As duas partidas externas concordaram. Em comparação com a
versão deste lote ficaram diferenças no rastro reforçado, nas duas
primeiras peças da quebra e na fumaça anterior ao impulso. Verificar
os pivôs e a ordem das duas emissões simultâneas, a palavra $0C
herdada pelos destroços após o rastro e a reaplicação da posição
original sobre a dispersão sorteada da fumaça ao completar a criação.
Essa passagem não faz parte das 79 telas aprovadas.

## Regressão anterior à publicação das 09h UTC

* Passaram 36 controles de Mandrill, incluindo os que consultam a
  compilação histórica `ce0f310a6`. Passaram também os quatro pares
  de capturas de X1, com as duas orientações de Mammoth, a entrada
  e os raios de Mandrill e a sequência contínua do golpe final.
* Os 16 testes de contato e imagem da moto, cinco de terreno e piloto
  e os nove de marcha passaram. A rodada dirigida de Release aprovou
  189 casos. Repetidas as duas viagens com a comparação estendida.
* XSharpDX9 e XSharp.Render.Tests compilaram sem erros nem avisos.
  A [execução em Windows para B227, B379 e B397](windows-evidence-2026-12-31.md)
  e a conferência do efeito de cor na GPU permanecem externas.
* A rodada geral de Release aprovou 27.909 casos, com 4.730 no
  grupo X2, 5.371 em X1 e X3 e 17.808 nos demais. Não houve falhas.
  Os seis opcionais sem insumos foram três de Penguin, um de cor
  da rodovia, um de posição do feixe no BSNES e um de memória baixa
  no Snes9x. A saída de controle de Frost Shield permaneceu idêntica
  byte a byte. A investigação das 39 gravações fica para a etapa final.
* A retomada dos 484 IDs passou nos três testes. Foram verificados
  os índices das rotinas e o catálogo. Passaram os 11 controles do
  espelho e de contato. A sincronização abrange 5.202 arquivos.

## B242 e B243 · impulso e segundo Crash Roader

A terceira opção do [roteiro de X2](../../../tools/parity/linux_x2_snail_east.py),
`--chaser-boost`, mantém direita e segura A de 1952 a 2050.
Passe a pasta com `normal` e `paused` em `XSHARP_TEST_X2_CHASER_BOOST`.
O [controle de CPU e vídeo](../../../tools/parity/test_x2_chaser_contact.py)
e o [percurso em Release](../../../XSharp.Tests/X2RideChaserStageTests.cs)
comparam as 917 atualizações até 2430, incluindo a semente, a vida,
a câmera e as coordenadas. A amostra em 576 mostra X fora da moto
em (2416, 4960). As 102 imagens completas cobrem o contato, o impulso,
a rampa e a quebra. Somadas às duas outras rotas, são 181 telas
de 256 × 224 iguais ao BSNESv115+, excluídos os campos repetidos.

* **B242.** A primeira nuvem do impacto usa os atributos sem espelhar.
  O jogo aplica a direção às seguintes após o movimento. As duas
  coordenadas sorteadas agora sobrevivem à inicialização do efeito.
  O rastro reforçado conserva o vínculo em $0C ao liberar a vaga.
  Quando um destroço reutiliza essa vaga, a reflexão no piso lê a
  palavra conservada. A mistura de som continua separada deste teste.
* **B243.** A sonda em $2A:DEE5 confirma as quatro posições do
  escapamento e do choque contra a parede. O efeito $10/$2B usa
  as imagens 27 a 30 da folha $17, já disponível no Cannon Driver.
  O Crash Roader aparece atrás da moto. Na passagem para a base da
  rampa, $08:D432 consulta a inclinação da célula acima. O erro
  vertical de até três pixels afetava também a origem da fumaça.
* Passaram os 18 controles de referência e os 53 testes direcionados
  da moto e dos inimigos. Continuam fora desta amostra a segunda
  moto em percurso contínuo e a combinação com outras armas.

## B323 · tela completa do golpe final na usina

O [roteiro do Snes9x](../../../tools/parity/linux_x1_boss_entry.py)
com `--mandrill-defeat` agora registra também a semente, a cópia
da tabela de objetos em $0700 e as 31 vagas pequenas. A tabela é
a de trabalho da CPU. O núcleo não expõe diretamente a OAM da PPU.
As 518 telas do par normal e pausado concordam entre si e com as
capturas anteriores.

* A [regressão de fase](../../../XSharp.Tests/X1MandrillStageTests.cs)
  ajusta $0B9C a 46 e $0BA6 a 59876 na atualização anterior ao
  acerto. Confere a sequência inteira de sorteios e os cinco bits
  significativos de cada canal nos 28.958.720 pixels das 505 telas,
  incluindo o desaparecimento e a remoção do chefe. Os treze campos
  adicionais incluem o início da amostra e as repetições de vídeo.
* O tiro aparece no acerto e some durante a espera de 60 atualizações.
  A cor de fundo da sala agora recebe a mesma soma de vermelho e a mesma
  recuperação de brilho dos mapas. O renderizador de teste aplica a
  cor global na apresentação e confere os três clarões de dois quadros.
* O módulo de X1 reutiliza a folha de explosão do Armor Soldier,
  com contorno cinza completo e pivôs individuais. A primeira explosão
  ocupa a vaga 2 de 61 a 82. Em 83 ela libera a vaga e ainda apresenta
  a última imagem.
* Em 115, 122, 123, 130 e 131, 28 linhas excedem o limite de
  34 colunas de oito pixels, com máximo de 39. O recorte usa
  as ocupações do corpo na pose 5, das explosões e da fumaça na
  ordem de envio. Corrigidos os 116 pixels restantes. Este teste
  cobre a composição dessa derrota em memória. A saturação genérica
  de 32 objetos por linha, outras poses e o dispositivo Windows
  precisam de controles próprios.

## B321 · revanche de Mandrill desde o segundo checkpoint

O novo percurso do [Snes9x](../../../tools/parity/linux_x1_boss_entry.py)
usa `--mandrill-rematch`. Escolhe a fase 11 em 708 e o checkpoint 2 em
730, antes de a câmera ler o par inicial. Segue para a direita de 1000 a
1042, para a esquerda de 1050 a 1125 e para a direita de 1139 a 1399.
As duas execuções de 2.230 quadros concordam na memória e nas 619 telas.
O [teste no pacote](../../../XSharp.Tests/X1MandrillStageTests.cs)
usa o perfil estrito e as vagas originais. Desde o checkpoint até a
apresentação não há reposicionamento, invencibilidade forçada nem ajuste
da semente. Os dois impactos deixam X com 11 HP.

* **Porta.** O [controle de CPU](../../../tools/parity/test_x1_door_player.py)
  varia um eixo por vez na chamada $81:E70C. Com X andando, a porta admite
  distâncias inteiras de −19 a 19 em X e de −25 a 27 em Y. A caixa anterior
  perdia um pixel de cada lado. A abertura agora começa em 1353 com
  X em 1253 + 124/256. As 255 posições de X e da câmera e o HP até
  1607 coincidem, incluindo o passo adicional no limite da câmera.
* **Sala.** Dig Labour não integra gravidade. A física genérica movia
  o primeiro mineiro de 604 para 606,5 e a vaga reutilizada por
  Mandrill preservava meio pixel na vertical. A comparação exata recusava
  a revanche e acionava D-Rex, movendo a câmera de 1280 para 4352.
  Agora os dois mineiros permanecem em (1194, 604) e (1232, 684).
  A seleção da sala lê a parte inteira e
  preserva a fração no ator. A [regressão das cinco salas](../../../XSharp.Tests/X1FortressDoorTests.cs)
  cobre também Armadillo, Octopus, Chameleon e Mammoth com frações nos
  dois eixos. Uma diferença de um pixel inteiro ainda impede a entrada.
  A travessia por controle até a luta foi medida aqui só para Mandrill.
* **Imagem.** A espera após a porta conserva o último quadro dos olhos
  de X até a próxima atualização do jogador. A diferença de quatro pixels
  na primeira tela desapareceu. As 212 imagens completas, de 1612 a
  1824 sem a repetição em 1620, coincidem nos cinco bits por canal.
  A imagem 14 aparece em três pulsos e a 15 não acrescenta pixels.

## B321 e B322 · do rugido ao teto da revanche

A entrada de Mandrill ocorre na atualização em que a última porta
fecha. As duas rotas de combate anteriormente iniciadas junto à porta
esperam um passo adicional antes da aproximação para preservar os golpes
finais no impacto e na subida. A nova rota desde o checkpoint 2 segue
as entradas do controle até o fim da apresentação. A regressão importa
a semente inicial de jogo 63635 em n953, antes de X aterrissar. Não
há outro ajuste. A semente chega a 62291 na visita 212. As 866 amostras
de relógio e semente incluem o avanço extra em n1405 e descontam
quatro campos de carregamento e a repetição em n1619. A seleção da
fase anterior a n953 permanece fora deste controle.

Ainda há dois contatos tardios na aproximação. A vida cai de 16 para
14 em n1178 e para 11 em n1284, dois passos depois do Snes9x nos
dois casos. A posição inteira de X volta a coincidir em n1215 e n1321,
respectivamente. A travessia da porta continua coberta desde n1353.

* **B321.** A atribuição de $1F0E em $88:9CFA mostra a barra vazia na
  visita 251. O primeiro ponto entra em 336 e o último em 398.
  O serviço $88:9D15 lê os bits do relógio de jogo de X1, inclusive
  quando o perfil é restaurado de um ponto de retomada.
* **B322.** A decisão em 428 seleciona a descarga. Em 439 a 442 a imagem
  20 usa as cores de OBJ 7, depois retorna a OBJ 4 mesmo mantendo a
  imagem 20. O marcador do roteiro controla a troca. OBJ 6 permanece
  nos dois arcos. O impacto na visita 477 reduz a vida de X de 11 a 7.
* Em 213 a 612 coincidiram 400 amostras de semente, relógio, coordenadas
  de X e vida de ambos. Das 612 telas desde o início da apresentação,
  581 coincidem integralmente na composição em memória. Nas 31 telas de
  478 a 508 restam 10.149 pixels diferentes, todos no recuo de X.
  O teste de fase compara o restante dessas telas fora de [0,48) ×
  [140,207). O verificador do Snes9x conserva também a assinatura de
  todas as 31 telas sem recorte. O próximo controle deve separar o
  pivô das imagens $33 a $35 da faísca sobreposta. A posição de X
  coincide em 1/256 de pixel durante todo o recuo.

## Controles de B321–B323 e B242–B243 às 10h UTC

* O Snes9x repetiu os cinco percursos com a pausa por quadro. A referência
  do checkpoint 2 cobre 1.266 amostras de semente e relógio, incluindo
  a inicial. Nos 14 cenários de contato de X1 as medições permaneceram
  iguais depois de acrescentar a aproximação a pé à prova da porta.
  Mudou apenas a assinatura do teste. Passaram os 40 controles de CPU
  de X1 e os 23 de X2. Os nove controles anteriores da moto que usam
  o executável gerenciado passaram na execução separada.
* Na primeira rodada de Release, três casos de Crash Roader precisaram
  carregar na arena a mesma folha de fumaça já disponível na fase.
  As duas arenas de áudio de X1 precisaram da coleção de entidades
  para a visita que oculta o tiro. O caso de Penguin passa a conferir
  a imagem enviada no último quadro com a vaga já livre e sua retirada
  no quadro seguinte. Passaram os 87 testes focais, incluindo a nova
  amostragem desde o checkpoint.
* Com a repetição integral do grupo afetado, passaram 27.912 testes
  em Release. São 4.731 do grupo X2, 5.373 de X1 e X3, 4.951 de escadas
  e 12.857 dos demais casos. Os seis opcionais sem insumos continuam
  sendo três de Penguin, um da rodovia, um do feixe do BSNES e um de
  memória baixa do Snes9x. O controle existente de Frost Shield manteve
  a saída idêntica byte a byte. As 39 análises de demos ficam para o fim.
* XSharpDX9 e XSharp.Render.Tests compilaram para Windows sem avisos
  nem erros. A execução no dispositivo segue pendente. A retomada
  verifica os 484 IDs. O catálogo e os três índices foram conferidos.
  Passaram os 11 testes do espelho e do acompanhamento de contatos.
  O espelho abrange 5.202 arquivos de pesquisa.

## B321 · os dois impactos antes da porta

A opção `--fortress-approach` do [observador de X1](../../../tools/parity/linux_x1_boss_entry.py)
parte do segundo checkpoint da fortaleza e termina em n1352. As duas
execuções do Snes9x, com e sem pausas entre quadros, coincidiram.
Os [controles de CPU](../../../tools/parity/test_x1_fortress_approach.py)
separam os descritores de contato dos usados pela arma.

* Em $84:9B03 e $88:8F91 importa a borda inclusiva no instante em que
  o ator consulta o jogador. O primeiro golpe baixa o HP de 16 para 14
  em n1176. O segundo baixa de 14 para 11 em n1282. O comparador que
  antes apontava 78 amostras divergentes de X e 230 do Rush Roader
  confere agora as 231 de ambos, em 1/256 de pixel, desde n1122.
* Dig Labour lança em n1115, 1183, 1237 e 1305. O cálculo de direção usa
  o centro de X na visita de lançamento. O primeiro movimento ocorre
  depois da inicialização. A segunda picareta atravessa o período de
  proteção de X sem ser consumida. As 245 posições ativas entre n1116
  e n1352 conferem incluindo endereço de vaga e frações reaproveitadas.
* O Rush Roader muda de estado em n1194, freia junto à parede em n1234,
  inverte a direção em n1248 e passa pelo limite de aceleração em
  n1278. A caixa que atinge X é distinta das duas que recebem tiros.
  O controle mede esse percurso, sem extrapolar a outras armas, rampas
  ou interrupções da risada dos mineiros.

## B322 · recuo completo na revanche

As picaretas deixam o seletor 2 em +$12 de $1428 e $1468. Os raios
reutilizam esses registros sem escrever o seletor. A faísca de dano em
$1928 usa a fila 0 e aparece à frente dos raios. Duas leituras de WRAM
e OAM confirmam a ordem durante a sobreposição. O corpo sem armadura e a
faísca agora usam recortes independentes da folha já presente, com pivôs
separados para $33, $34 e $35. A posição final de $33 sobrevive à troca
de estado. O atordoamento sem dano continua em seu próprio caminho.

A [regressão da revanche](../../../XSharp.Tests/X1MandrillStageTests.cs)
agora compara as 612 telas inteiras, sem a exclusão em 478 a 508. As
10.149 diferenças desapareceram nos cinco bits de cada canal. O teste
parte do checkpoint com o ajuste único da semente em n953 descrito acima.
Ainda falta medir a combinação dos recortes com cada peça de armadura.

## B323 · golpe final durante a descarga na fortaleza

Com `--rematch-defeat`, o mesmo percurso dispara o Buster na primeira
visita jogável, n2046. A única intervenção adicional é ajustar o HP
do chefe para 1 imediatamente antes do contato em n2069. O golpe,
as explosões e a saída do controlador seguem sem intervenção.

* As vagas dos dois raios ainda participam do desenho no impacto.
  O primeiro passo da espera as libera em n2070. As 528 amostras de
  relógio, semente e tela desde o disparo conferem, incluindo as 505
  do impacto até n2586. A imagem final é a de n2587, antes da retirada
  da barra vazia. Cada visita usa o próximo campo com imagem completa.
* Em n2230, a linha 153 tem 40 colunas de oito pixels. X contribui
  com uma coluna mesmo do outro lado da sala. O corte das 34 colunas
  alcança a primeira explosão depois de consumir a fumaça. Efeitos
  já retirados deixam de reduzir a largura disponível. A sequência
  da usina continua conferindo nas 505 telas.
* As duas capturas de cada rota são locais. A regressão guarda apenas
  assinaturas e parâmetros. Permanecem por verificar outros golpes
  finais, a saída da sala após a revanche, a saturação por contagem de
  objetos e a exibição em hardware Windows.

## B243 · troca de moto e máquina de areia

A opção `--chaser-transfer` da [captura em Ostrich](../../../tools/parity/linux_x2_snail_east.py)
parte do primeiro checkpoint. Manter direita, impulsionar a primeira
moto de n1952 até n2050, soltar e apertar dash e salto juntos em n2058.
Soltar o dash em n2100 e o salto em n2122. A referência é o último
campo de cada atualização completa, descartando repetições de $09CC.

As duas partidas independentes, normal e pausada, deram a mesma tabela.
A [sonda](../../../tools/parity/test_x2_chaser_contact.py) lê as pastas
`normal` e `paused` de `XSHARP_TEST_X2_CHASER_TRANSFER`.
O [teste da fase](../../../XSharp.Tests/X2RideChaserStageTests.cs) começa
com relógio 200, semente 14352 e dash por nova pressão. Depois disso
só injeta comandos. A assinatura confere 2.017 atualizações até n3509,
com as coordenadas de X e da moto em 1/256 de pixel, ambos os valores
de HP, a câmera dos eventos e a semente. A vaga ainda sem inicialização
não conta como moto ativa. Os índices abaixo começam em zero.

| Atualização | Resultado conferido |
| --- | --- |
| 576 | X já saiu da primeira moto e está em (2416, 4960). |
| 697, 960 e 1138 | Os contatos a pé deixam X com 14, 12 e 10 de vida. |
| 1274 | A segunda moto usa Y = 4944 + 22/256, com a fração deixada pela primeira. |
| 1353 | O golpe por trás deixa X com 8 de vida. |
| 1381 e 1382 | X monta ainda em recuo. Em X = 3544 o piloto passa de Y = 4944 para 4947. |
| 1544 e 1591 | A batida ejeta X. O Crash Roader já pode tirar dois pontos de vida 47 atualizações depois. |
| 1656 | O segundo golpe junto à máquina deixa X com 4 de vida. |
| 1703 a 1736 | A câmera fica em 4038 durante a recarga até 12 de vida. Ela avança para 4040 antes do primeiro passo de X. |
| 1911 e 1912 | Na subida após a máquina, o pé direito encontra a base. O centro passa de Y = 5007 para 5008 sem apagar a fração. |
| 2016 | Após mais dois golpes, X está em (4539, 4991) com 8 de vida. |

O Road Rider perde 32/256 de velocidade horizontal na visita do pouso,
inclusive ao avançar para a direita. A quebra consome o sorteio da linha
3 após escolher os subtipos e antes de lançar os destroços. O Crash
Roader usa o deslocamento de $06:DC13. Os dois verificam o contato após
se moverem. O recuo começa na próxima visita de X. No topo da rampa
móvel o piso pode corrigir o Y de X sem alterar o Y anterior salvo.

A [sonda de veículo e terreno](../../../tools/parity/test_x2_bank02_vehicle.py)
separa o alcance do pé e o reconhecimento do chão. A base lateral libera
o alcance central antes de zerar a velocidade vertical. A reutilização
de $0CC8 preserva as velocidades até $02:A145. A ejeção não inicia
invencibilidade. A destruição da máquina substitui o tremor da moto
em $1E89. A câmera respeita a pausa desde o contato com a recuperação.

**Limites de B242 e B243.** A assinatura não cobre os pixels deste
segundo percurso, a mistura sonora, a chegada por outras armas ou uma
rota de desvio dos pilotos. Os controles de tela da primeira rampa
e dos pulsos do motor permanecem independentes.

## Controles de B321–B323 e B242–B243 às 11h UTC

* **B321, B322 e B323.** Passaram 55 testes de CPU e de comparação,
  sete pares de execuções do Snes9x e 45 testes focais em Release.
  A revanche sem peças de armadura coincide nas 612 telas até o primeiro
  ataque e nas 528 da sequência letal, sem excluir a área de X. Nas
  sondas com armadura há diferenças no contato, no atordoamento após
  a investida e nas cores do recuo. Essas variações continuam abertas.
* **B242 e B243.** Passaram 68 testes de CPU e de comparação com
  quatro pares de percursos em Ostrich e 38 testes focais da moto e
  dos pilotos. Outros 17 controles cobrem o recuo e o movimento com
  veículos. Com a compilação local de referência, passaram também
  os nove testes das marchas, inclusive os três históricos.
* **Regressão geral.** Passaram 27.914 testes em Release, dos quais
  4.732 do grupo X2, 5.374 de X1 e X3, 4.951 de escadas e 12.857 dos
  demais grupos. Permaneceram sem insumos os seis opcionais de Penguin
  (três), da cor na rodovia, do feixe do BSNES e da memória baixa do
  Snes9x. O controle de Frost Shield foi idêntico byte a byte. As 39
  análises das demos permanecem na etapa final, começando por Frost
  Shield e Begin with Neons.
* **Entrega intermediária.** XSharpDX9 e XSharp.Render.Tests compilaram
  para Windows sem avisos nem erros. A execução no dispositivo continua
  pendente. A retomada verificou os 484 IDs, o catálogo e os três
  índices. Passaram 11 testes do espelho e do acompanhamento de contatos.
  O espelho contém 5.202 arquivos de pesquisa.

## B321–B323 · contato com a armadura de X1

**B321.** O comando `--rematch-armor` de
[linux_x1_boss_entry.py](../../../tools/parity/linux_x1_boss_entry.py)
seleciona as peças em $1F99 na atualização de vídeo 731. Usa o mesmo
segundo checkpoint e os comandos da aproximação sem armadura. O byte
da ROM usa 2 para braços e 4 para o tronco. O enum do motor inverte
esses dois valores. A captura parte do início do jogo. Para conferir
um par local, passe `--verify --root PASTA --rematch-armor 15`, substituindo
15 pelo valor da tabela. Em cada pasta ficam as execuções normal e pausada.
Os arquivos privados continuam fora do repositório.

O [teste da fase](../../../XSharp.Tests/X1MandrillStageTests.cs) usa os
comandos de direção e a semente inicial de 953. O teste desconta os
quadros de vídeo em que o jogo não atualizou o jogador. Na aproximação
isso ocorre em 1129 nos percursos 6, 10, 11, 12 e 13. Na rota 15 são
1129, 1133 e 1138. Na 14 são 1129, 1132, 1134, 1139 e 1143. A entrada
da sala na rota 14 ocorre em 1606, dois quadros depois das outras rotas
com o tronco. Sem o tronco a entrada ocorre em 1607. A sonda também
confere os quatro quadros repetidos na transferência.
A tabela conta visitas a partir da primeira de FadeIn. Cada comparação começa em n2050 e usa o vídeo
seguinte. As assinaturas incluem a semente, o relógio, a posição de X
em subpixels, a posição inteira do chefe, as duas vidas e as telas RGB
com cinco bits por canal.

| $1F99 | Equipamento | Visitas | Telas |
| --- | --- | --- | --- |
| 1 | Capacete | 433–532 | 100 |
| 2 | Braços | 434–533 | 100 |
| 3 | Capacete e braços | 434–533 | 100 |
| 4 | Tronco | 437–612 | 176 |
| 5 | Tronco e capacete | 437–612 | 176 |
| 6 | Tronco e braços | 437–612 | 176 |
| 7 | Capacete, braços e tronco | 437–612 | 176 |
| 8 | Botas | 434–533 | 100 |
| 9 | Capacete e botas | 434–533 | 100 |
| 10 | Braços e botas | 434–533 | 100 |
| 11 | Capacete, braços e botas | 434–533 | 100 |
| 12 | Tronco e botas | 436–611 | 176 |
| 13 | Capacete, tronco e botas | 436–611 | 176 |
| 14 | Braços, tronco e botas | 434–610 | 177 |
| 15 | Completa | 436–612 | 177 |

**B322.** A leitura de terreno em $84:91BE começa cinco bytes depois
do endereço temporário. O salto lê $86:CFBD, o avanço no teto começa
em $86:CFC2 e a investida usa $86:CFD6. Em $88:9FC7 o teste lateral
ocorre mesmo quando a passada do teto é zero. Na rota 4 o impacto ocorre
na visita 470 em X = 1344. Na 15 o salto alcança a borda de X em 1312
na visita 504. O contato inclui a igualdade nas extremidades.

* Na rota 4 o soco acerta X em n2078. Ele volta a ficar de pé em
  n2108 com os bits de contato 6. O bloqueio em +$8A permanece em 8
  até n2168 e zera em n2169. Oferecer o atordoamento enquanto o recuo
  ainda protegia X gerava um salto extra entre as visitas 502 e 525.
  A [sonda de atordoamento](../../../tools/parity/test_x1_player_stagger.py)
  confere o valor 8 nos emissores de Mandrill e D-Rex. O atordoamento
  por si só continua sem piscar, sem faíscas e sem conceder proteção.
* As poses $4D–4F usam a faixa do tronco de X1. As imagens da descarga
  branca usam a tinta 1 dos recortes brilhantes. No quarto passo as
  peças $0D e $0E sobem separadamente. O último passo não deixa tinta
  visível. A junção do braço e do tronco também muda quatro índices
  durante a espera de X. O teste inclui o abrir e fechar dos olhos.

**B323.** O teste de derrota conserva os comandos anteriores, que
agora atingem o chefe em DashRun e Recovery. Variações no instante do
disparo cobrem Impact e ClimbRise. Para verificar quais pixels foram
desenhados pelo chefe durante as explosões, a segunda renderização
oculta apenas a animação. Retirar o ator liberava espaço para outras
peças na mesma linha de vídeo e alterava o resultado da medição.

**Primeiro recorte.** Passaram os 185 testes focais e 70 verificações
de CPU e comparação. As primeiras oito rotas somaram 1.181 telas
completas e o mesmo número de registros de estado. O comando novo reproduziu o par com a
armadura completa desde a inicialização. Voltaram a passar os sete pares
anteriores da usina, da fortaleza e de Mammoth. O teste de movimento
parte da semente da fase e desconta as repetições de vídeo observadas.
**Ampliação em 02/01.** As 15 combinações com ao menos uma peça
equipada passaram em pares Snes9x com e sem pausa. As 2.110 telas
completas e os 2.110 registros de estado conferem no motor. As rotas
1, 10 e 11 têm o mesmo contador em n2050. O contador de entrada das
rotas 10 e 11 é um a menos que o da rota 1, portanto elas chegam à
visita 434, enquanto a rota 1 chega à 433. A bateria de Mandrill e
da porta da fortaleza passou nos 40 casos. A medição cobre o primeiro
contato e o recuo nessas combinações. A derrota nas 13 combinações
equipadas restantes, a duração física das transferências, a mistura de áudio
e a apresentação na GPU continuam fora deste recorte.

## B323 · da saída da revanche ao terceiro checkpoint

O portão abria cada fileira uma atualização tarde. A saída agora troca
o mapa nas visitas 60, 70 e 80 desde a primeira visita livre, contando
essa visita como 1. A última troca registra o checkpoint 3. As explosões
continuam uma visita depois de cada troca. A câmera é liberada com a
última explosão. A ordem vale para as colocações antigas e as atuais.

No BizHawk 2.11, executar `linux_x1_boss_entry.py` com `--rematch-exit`,
`--root` apontando para uma pasta privada nova, `--rom` e `--emulator`.
O roteiro segue o mesmo disparo de `--rematch-defeat` e a mesma alteração
de HP do chefe antes do impacto. Mantém direita a partir de 2587. Para
revisar um par existente, usar a mesma rota com `--root` e `--verify`.
O par Snes9x confere o registro de memória e cada tela de 2587 a 3150.

A regressão de fase avança do fim das explosões, sem reposicionar X.
O contador permanece em 85 até 2593. A atualização seguinte inicia
555 amostras de estado e tela, com outra repetição de vídeo em 2767.
A referência de estado inclui semente, contador lógico, dois eixos de X
em unidades de 1/256, dois eixos da câmera e vida. As visitas abaixo
usam a numeração da entrada de Mandrill.

| Visita | Verificação |
| --- | --- |
| 1016, 1026, 1036 | Trocas de mapa. Em 1036 o checkpoint já é 3. |
| 1037 e 1038 | Câmera em 1280 e depois em 1284. |
| 1233 | Ao pousar pressionando a parede, X pede repouso com a primeira imagem da caminhada, índice 3, e dois pulsos por consumir. O cursor observado é $A39E. |
| 1435 | A sucção termina. A bolha lê o estado atualizado do peixe no mesmo passo. |
| 1458–1461 | O segundo peixe perde apenas as peças cuja borda começa na última coluna. Em 1462 voltam a entrar pela coluna 254. |

A bolha usa a paleta comum 2, conforme o atributo $65, e o corpo usa 5,
conforme $6B. A preparação dos dois quadros de nado usa os limites de
cada peça para respeitar o teste de $80:D76A. O teste de fonte compara
os limites da montagem $2A. O roteiro de Penguin passou a entrar na coluna
do evento $07. O teste de fase de X1/10 também salva, restaura, derrota
Penguin e verifica a troca de checkpoint antes de liberar a câmera,
com e sem a limitação de vagas.

**Limite de cor.** A assinatura RGB de cinco bits do Snes9x começa por
`8539FE9E`. A assinatura do XSharp começa por `83190CA2` e coincide com a
de uma comparação adicional em BSNESv115+. A consulta adicional usou
um núcleo diferente da orientação de X1 em AGENTS.md. O roteiro mantido
no repositório usa Snes9x. Entre os dois núcleos, 16.463 pixels em
295 telas apresentam um nível de verde a mais no Snes9x, exclusivamente
em Y mundial 768 a 772. O XSharp mantém a média em cinco bits. As duas
assinaturas são independentes. A comparação dos canais entre núcleos foi
pontual e não integra a suíte. A assinatura de estado é igual nas três
execuções. Ainda falta comparar a saída em outras condições de combate.

## B243 · tempestade na segunda moto

A areia de Ostrich cobre o cenário, os atores e o medidor. A interface
da aplicação fica fora da mistura. A primeira linha visível usa o
deslocamento vertical mais um. Cada dimensão da página se repete a
cada 256 pixels. O índice zero conserva o fundo. Os índices 1 a 3 usam
as cores 5 a 7 da paleta da fase, com a meia soma de $2131 = $44.
Na composição SNES a divisão descarta o bit baixo de cada soma antes
da expansão para oito bits. A alternativa para hospedeiros sem esse
passe ainda usa transparência simples.

O par BSNESv115+ de `linux_x2_snail_east.py --chaser-transfer` passou
a guardar 108 telas adicionais. Recolher o par com o roteiro atualizado
e indicar a pasta por `XSHARP_TEST_X2_CHASER_TRANSFER` para executar
`test_x2_chaser_contact`. A assinatura `5384037B` cobre as visitas
1293–1353 a pé, 1388–1413 na moto e 1498–1518 antes da máquina.
O percurso mantém as 2.017 verificações de estado. Há testes específicos
para a passagem pelo limite da página e as escalas 1 e 3.

**Pendências.** O levantamento entre 1260 e 1606 ainda mostra diferenças
na borda esquerda, no recuo e no embarque entre 1354 e 1387, em partes
do trajeto entre 1414 e 1497 e na aproximação da máquina a partir de
1519. Esses intervalos precisam de investigação dos atores e da ordem
de desenho. Faltam ainda a medição de custo e a execução nas GPUs, a
mistura sonora de B242 e as variantes de comando do segundo percurso.

## Controles de 02/01 às 11h49 UTC

* **B321 a B323.** Além do grupo de 185 casos, passaram os 57 testes
  focais de fase, portão, checkpoint e inimigos e 78 verificações de
  CPU e capturas. Três casos opcionais desse grupo ficaram de fora.
  A nova coleta em Snes9x confirmou a assinatura `8539FE9E` na saída.
  A repetição de `native_contact_followup.py --game X1 --write`
  confirmou os mesmos 26 produtores e 26 retângulos. No registro de
  contatos mudou apenas a assinatura de `test_x1_player_stagger.py`.
* **B243.** Passaram 31 testes focais e 69 verificações de CPU e
  comparação. Os recortes de tela acima não cobrem toda a partida.
* **Cobertura compartilhada.** As quatro partes de XSharp.Tests em
  Release somaram 27.928 aprovações e seis casos opcionais sem as
  respectivas capturas. Os seis são dois de X1PenguinMainWork e um de
  cada grupo X1HighwayColor, CommonEnemyIntegration, BsnesCx4Clock e
  Snes9xMovieState. A saída comprimida do percurso sem assistência
  permaneceu idêntica à anterior. XSharpDX9 e XSharp.Render.Tests
  compilaram sem avisos ou erros no Linux. Não houve execução em GPU.
* **Documentação.** Passaram os três testes de retomada dos 484 IDs
  e os 11 testes de contato e sincronização. Os três índices nativos
  e o catálogo conferem. O espelho contém 5.202 arquivos de pesquisa.

## B243 · embarque e rampas consecutivas na segunda moto

No X2, o veículo em $0CC8 entra na fila 4 antes do Crash Roader.
A ordem é a dos controladores em $00:CE92 e $00:CEEE. Ela se mantém
mesmo quando o inimigo aparece antes da moto. No contato com a rampa
seguinte, $02:A305 escolhe o início da nova sequência. A animação
de volta ao plano tinha um único passo restante. O teste de fase
reproduziu o quadro 1 no lugar do 0 na visita 1462 antes da correção.
O teste de CPU da segunda posição verifica a duração anterior, a
leitura do novo roteiro e o quadro nas cinco mudanças de terreno.

A posição inteira dos 13 segmentos de $05:8AD4 muda sem apagar as
frações de X e Y dos objetos pequenos. A fumaça reutiliza essas frações.
Na captura, o objeto em $1878 conservou $80 em Y até a primeira nuvem
da batida na visita 1425. Isso explica o desvio de um pixel vertical
muito depois de a rampa sair da tela. A sonda de CPU atribui valores
distintos às duas frações de cada segmento e testa todos os ângulos.

Recolher o par de `--chaser-transfer` com a nova faixa 2783–3008.
As execuções normal e pausada em BSNESv115+ coincidiram nessas 226
telas. A comparação automatizada do XSharp com o par mantém a assinatura
anterior e acrescenta 135 telas em 1381–1486 e 1490–1518, com assinatura
`A08F9F4E`. Passaram os 189 casos focais e 70 testes de CPU e referência.

**Limite.** Na visita 1487, há 15 pixels diferentes na rampa e na
1489, seis pixels. A conferência pontual de OAM contou 35 e 36 colunas
de oito pixels nas linhas 120 e 121 do primeiro caso e 35 na linha 116
do segundo. O limite é 34. Falta implementar e testar esse corte durante
a composição dos objetos. Também seguem abertas as bordas da sala, o
recuo a pé e a área da máquina de areia.

## B243 · recuo a pé entre a queda e o embarque

Na visita 1353 X ainda desenha a caminhada. Nas 27 seguintes seleciona
as imagens de recuo $33–35. As duas primeiras ficam dois e um pixels
acima dos recortes comuns. A terceira mantém o contorno luminoso.
A quinta visita do recuo chega a $08:C232 sem a peça de corpo. Se
houver uma vaga em $1818–1D17, $01:EB0D prepara a descarga sem a
desenhar. A partir da visita seguinte ela segue os inteiros de X,
com o branco $7BDE em OBJ 1. A última imagem marca o fim e na visita
22 o controlador libera a vaga. O atordoamento não passa por esse
caminho. A composição separada foi conferida com X sem peças.

O par de `--chaser-transfer` de B243 agora inclui a assinatura
`A574D0C6` de 1354 a 1380. Antes da correção o jogo produziu
`2740D49B`. Os três conjuntos sobrepostos cobrem 223 das 226 telas
coletadas. As visitas 1487–1489 continuam fora da comparação com o
motor pelo limite de colunas. Passaram os 148 testes focais, inclusive
a ausência de descarga com a peça de corpo e com o conjunto de vagas
lotado, e as 79 verificações de CPU e referência, incluindo a
[sonda de descarga](../../../tools/parity/test_x2_recoil_spark.py).

## Controles de 02/01 após o recuo de B243

As quatro partes em Release somaram 27.931 aprovações. Os mesmos seis
casos opcionais ficaram sem capturas. O arquivo comprimido da execução
sem assistência permaneceu idêntico ao anterior. XSharpDX9 e
XSharp.Render.Tests compilaram sem erros nem avisos. A verificação foi
no Linux, sem execução em GPU. Os três testes de retomada conferiram
os 484 IDs e os 11 testes de sincronização e contato passaram.
O catálogo e os três índices nativos estão em dia. O espelho local
confere nos 5.202 arquivos de pesquisa.


## B243 · redemoinho e choque com a máquina de areia

O evento 72 da fase de Ostrich usa uma vaga de inimigo para o
controlador $02/06. A rotina $01:ACB9 prepara a página zero e espera
até a próxima visita para executar a transferência. A faixa horizontal
lida por $01:AD17 vai de 3872 inclusive até 4256 exclusive. A cada
três visitas muda a página, com a primeira troca após duas imagens
visíveis. Antes da transferência, seis caracteres vêm do fim do bloco
$1B e doze ficam vazios. A partir daí os três descritores de $05:85D1
escrevem 576 bytes em $4EE0. Os dez mapas atingidos mantêm os
quadrantes estáticos, inclusive nas bordas.

Em BSNESv115+, três execuções de `--chaser-transfer`, uma delas com
pausa entre quadros, coincidiram em 103 telas e nas leituras da VRAM,
CGRAM e dos 15 registros de inimigos. A comparação de tela com o
motor abrange as 26 visitas 1519 a 1544. Nesse trecho o campo 3034
repete o relógio lógico. Antes, a assinatura era `ED89D7CD`, com 96
pixels divergentes já na entrada. Após a correção, a assinatura
`C9044C0E` e os pixels das 26 telas conferem. Passaram os 22 testes
do percurso e dos dois controladores de cenário, incluindo os quatro
limites verificados com o código do jogo.


O teste de reuso agora segue a referência $0C do condutor e libera as
vagas da fumaça e do rastro antes da varredura de câmera. Em 1239, $18B8
guarda $0D98. Em 1438 e 1519 o próximo efeito usa $1818 e $1898,
respectivamente. Em 1544 os fragmentos reutilizam $18B8 e $1998 e
liberam as duas vagas na visita seguinte. A assinatura `47E55951`
cobre 2.064 registros de posição inteira e ocupação em 63 visitas
(1544 a 1606). As duas novas execuções passaram nos 121 controles.
Na comparação visual após o choque ainda há diferenças na mão de X
entre 1547 e 1551 e nos efeitos posteriores. O limite de colunas em
1487 e 1489 continua aberto.

## Itens 26 e 27 · impacto e altura do Speed Burner

A sequência de impacto do tiro comum usa as imagens 6, 12, 13, 13,
14, 14, 15, 15 e quatro vezes 16. A última usa o caractere $2B
escrito pela imagem 14. A extração usava os dados da imagem 6.
Ajustamos o extrator e a janela de 8 por 8 no atlas existente. Os 17
quadros conferem pixel a pixel com a nova extração local. O teste de
contato usa um receptor comum. Falta conferir o encontro com Ride Killer
em tela inteira.

No terreno da fase 5, com X parado em (5760,1471) e piso em 1488,
o centro do tiro fica em 1468. Mantivemos a altura da arma. A chama
secundária cai quatro pixels por visita até 1483 e passa a seguir o
piso a dois pixels por visita. $08:CD5E consulta a caixa de terreno
(0,−1,4,5), separada da caixa de dano. A chama aparecia dois pixels
acima do esperado. O teste em ambos os sentidos passou com a nova
caixa e a queda invisível. Ver [contato](../../../tools/parity/test_x2_burner_contact.py)
e [lançamento](../../../XSharp.Tests/X2WeaponLaunchTests.cs).

## Itens 28 a 31 · Ostrich

28. No checkpoint 2 de X2/07 a página (256,256) é inicial. A execução
de $00:E5E2 instala o modo 2. Em 17 visitas a $00:DEDC o fundo chega
a (2856,2318) e acompanha a câmera pela metade. No BSNESv115+ com
a câmera em (6035,4636) o fundo está em (3017,2318). A página
fixa vinha da dedução do exportador. O pacote antigo usa a mesma
correção sem reexportar. A entrada direta e a recarga passaram em
[X2CheckpointReadyTests](../../../XSharp.Tests/X2CheckpointReadyTests.cs).
O checkpoint 3 mantém o modo 12. A evidência limita a falha ao programa
de fundo dessa fase.
29. Na lâmina única, $08:FD3F testa o sinal do resultado de 16 bits
após incrementar a magnitude. Corrigimos o ramo invertido. A primeira
projeção usa 640, a segunda 1280 e a terceira 1281, em 1/256 de pixel.
Na [referência de CP3](../../../tools/parity/test_x2_ostrich_blades.py)
a câmera fica em (5880,792), por isso o deslocamento na tela e no
mundo é o mesmo. O teste em C# acompanha as 37 visitas, 30 projeções,
a curva e a saída. A salva de cinco lâminas tem movimento próprio.
30. No foguete a espera $1E escolhe o quadro de repouso na primeira
visita, mesmo com 12 no temporizador do tiro. O pouso controlado agora
encerra a pose. A arma permanece selecionada até o comando de lançamento.
O teste cobre os dois lados, Buster e Magnet Mine. As esperas de chefe
e os controles de cena que reiniciam o movimento já encerravam a pose.
31. Na revanche o original também escreve 2 em $CF. As projeções de
$0D58 e $0D98 usam OBJ0 entre BG2 e BG1. A ordem independe da presença
das faixas do deserto. Conferimos a transição para o corpo no motor e
os registros no BSNESv115+. Ainda há diferenças de pixels na poeira e
no salto. Os 109 testes focados passaram.

## Relatos seguintes de 02/01

32. [Penetração das armas em X2](#item-32--penetração-das-armas-em-x2).
33. [Velguarder, Jedi Sigma e Wolf Sigma](#item-33--sala-final-de-x1) em B353.
34. [Dano do buster duplo](#item-34--buster-duplo-de-x2).

## Item 32 · Penetração das armas em X2

Foram usadas as três gravações recebidas em 02/01. Cada filme entrou
pelo próprio estado salvo em BizHawk 2.11, BSNESv115+, X2 USA.
As duas passagens, contínua e com pausa antes da amostra, conferem
desde o estado inicial até a última entrada. Os hashes de WRAM, VRAM,
CGRAM, OAM e APURAM, os registros dos atores e os 20 contatos coincidem.
O [observador](../../../tools/parity/linux_x2_weapon_penetration.py)
grava o índice em $08:DAD4 e a resposta em $08:DB38. Os
[registros](x2-weapon-penetration.json) usam números decimais e quadros
a partir de zero. Os campos before e after representam +01, +02 e +30
da arma. Trata-se de uma comparação parcial de lógica. Os filmes não
entram na lista de paridade integral.

| Filme em ordem de envio | Entradas | Resultado observado |
|---|---:|---|
| Charged Spin Wheel and Speed Burner penetrations | 910 | No quadro 322 o guarda reflete o fragmento $1218. O $1258 aplica 50 à blindagem com 30 HP e prossegue. Em 669 o Speed Burner aplica 25 aos 36 HP do corpo exposto. Em 674 a chama $1158 encerra os 11 HP restantes. |
| Strike Chain penetration | 532 | Em 318 a corrente normal aplica 20 ao Pararoid R5. Em 353 e 355 o Hanged Reploid recebe 5 por contato. A corrente mantém a fase de extensão. |
| Strike Chain penetration[2] | 1005 | A aura tira 1 HP de Aclanda em nove visitas alternadas de 200 a 216. Em 428 e 513 a corrente normal vence os 7 HP do Crash Roader. Em 830 e 831 a carregada tira 5 por visita, passando por 2 HP antes da derrota. |

$08:DAB2 consulta $06:F3A4 pela resistência da parte atingida e
pela coluna da arma. A subtração compara o dano com os sete bits
baixos de HP. A reflexão seleciona 4. Na derrota, 6 preserva a fase
e deixa o disparo disponível para o próximo alvo. Quando o alvo
sobrevive, 8 bloqueia o contato. Cada controlador decide quando voltar
a se mover, reabrir a colisão ou liberar o objeto. A corrente carregada
pode retomar já na próxima visita. A aura alterna o contato. A chama de
chão tem vida própria mesmo enquanto o projétil principal está parado.

O XSharp usava valores genéricos em vários receptores. $2A:DD4B
inicializa o Crash Roader com 7 HP. O corpo e a cabeça de Aclanda usam
respectivamente as linhas 3 e 2. A linha 1 é compartilhada por Crash
Roader, Pararoid R5, Pararoid V1 e Scriver. A linha 2 se aplica ao
Hanged Reploid, ao corpo exposto de Pararoid S38, a Rightod e a
Sabottein. As regras exclusivas de outros jogos, disparos personalizados
e partes que refletem ou ignoram tiros continuam separadas.

O [teste da ROM](../../../tools/parity/test_x2_weapon_penetration.py)
confere as 114 entradas e as decisões gravadas. Os testes do motor
cobrem o [contato da corrente](../../../XSharp.Tests/X2StrikeChainReceiverTests.cs)
e os [tempos de vida independentes](../../../XSharp.Tests/X2WeaponRecontactTests.cs).

## Item 33 · Sala final de X1

O primeiro combate após a escotilha de Sigma IV agora é contra
Velguarder. A derrota transfere o controle para Jedi Sigma. A segunda
derrota inicia a conversão para Wolf Sigma. Somente a última forma
segue para a rotina de vitória. A regressão anterior entrava direto
em Jedi Sigma e encerrava a fase antes da conversão.

O [teste da sala](../../../XSharp.Tests/X1SigmaHatchTests.cs) percorre a
escotilha, a troca da barra de energia e os bloqueios de controle com
e sem os limites de objetos. Força zero de HP para testar cada mudança.
Também verifica o primeiro salto, a saída do golpe de espada, um
ataque da última forma e o Rolling Shield antes, durante e depois da
recuperação de 60 atualizações. Na última forma, $86:D79D recebe as
armas em (128,39) e $86:D793 testa o contato com X em (128,50).
A rotina $88:CBB7 instala 10 de dano de contato. $86:F199 dá 2
ao Rolling Shield, tanto normal quanto carregado.

As referências incluem a [entrada](b353-velguarder-opening.md), a
[saída de Velguarder](b353-velguarder-handoff.md), a
[guarda](b353-jedi-guard.md), o [sabre](b353-jedi-slash.md), os
[disparos](b353-jedi-volley.md), a [conversão](b353-jedi-conversion.md),
as [mãos](b353-wolf-hand.md), os [ataques da cabeça](b353-wolf-volleys.md)
e o [dano](b353-wolf-damage.md). As comparações com versões antigas
nesses documentos descrevem as revisões indicadas em cada estudo.

B353 continua parcial. Os controladores usam as folhas disponíveis no
projeto. Ainda faltam os diálogos da sequência e a comparação completa
de animações, trajetórias, escolhas de ataque, efeitos e tempos com o
original. A passagem automatizada verifica a lógica da sala e chega
ao início das explosões finais.

## Item 34 · Buster duplo de X2

Em X2 USA, o [controle de carga](../native-code/x2/x2-buster-storage.md)
prepara duas reservas. $06:AFF4 escolhe $01 ou $03 para o primeiro
disparo. $06:AFF7 escolhe $1D nos dois níveis para o segundo. O núcleo
e os dois satélites têm registros de arma independentes. A ordem de
alocação é núcleo, variante 2 e variante 1. Qualquer um pode chegar
primeiro. A trajetória, as vagas disponíveis e a posição do chefe
determinam quantos chegam ao alvo.

| Parte atingida | Primeiro tiro $01 | Primeiro tiro $03 | Cada parte $1D |
| --- | ---: | ---: | ---: |
| Corpo vulnerável dos sete Mavericks exceto Morph Moth | 1 | 2 | 2 |
| Morph Moth adulto, linha $16 | 1 | 2 | 1 |
| Recuperação, linha 5 | 0 | 0 | 1 |
| Guarda, linha 0 | reflete | reflete | reflete |

O [teste nativo](../../../tools/parity/test_x2_double_buster.py)
executa a rotina de cada chefe a partir da chamada de colisão, com o
corpo vulnerável e com a linha 5 selecionada explicitamente. A tabela
acima se limita a esses descritores. Escudos, partes separadas e estados
que suspendem a colisão têm regras próprias. O impacto aceito recarrega
o contador. Magna Centipede usa 90 e os demais usam 60. O valor ao
sair da rotina pode já ter caído uma unidade.

### Verificação com Wire Sponge

O teste executa $04:9CD1 até $04:9D39, incluindo a seleção da linha
pelo contador, a [busca de armas](../native-code/x2/x2-boss-damage.md)
em $08:D79A, a leitura em $08:DAD4 e o decremento em $04:A900.
No ensaio de voo, a emissão de $1D e as órbitas vêm da própria ROM.
O corpo fica parado em Y de tela 166. A visita zero é a inicialização do
tiro roxo. Os deslocamentos abaixo são a posição do corpo em relação ao
centro inicial do núcleo em pixels.

| Deslocamento | Contador inicial | Visitas de impacto | Dano |
| --- | ---: | --- | --- |
| (71, 0) | 0 ou 10 | 10, 11, 16 | 2 + 1 + 1 |
| (71, 0) | 11 | 10, 11, 16 | 1 + 1 + 1 |
| (71, −30) | 59 | 10, 11 | 1 + 1 |
| (71, 54) | 0 | 14 | 2 |
| (71, −55) | 0 | nenhuma, a órbita sai da câmera | 0 |
| (26, 0) | 0 | 0, 1, 3 | 2 + 1 + 1 |

Há outro ensaio com dois registros já sobrepostos. Se resta uma
atualização de recuperação, a primeira reserva tira zero e consome a
busca. Na visita seguinte o núcleo já tira 2. Antes do ajuste o motor
continuava a busca após o zero e cobrava 1 do núcleo no mesmo instante.
O [teste da sala](../../../XSharp.Tests/X2WireSpongeDefeatTests.cs)
reproduziu 31 em vez de 32 HP tanto com contador 1 quanto com 59.
Os corpos agora consultam o primeiro registro elegível na ordem
dos endereços. Sem limite de objetos, a ordem entre os registros
sem endereço é a ordem das entidades. O tratamento da linha 5 é
[compartilhado](../../../XSharp.Bosses.X2/Controllers/X2BossResistance.cs).

### Intervalo entre os dois impactos

Em outro ensaio, X e Wire Sponge ficam parados a 95 pixels de distância
horizontal. As duas solicitações passam por $08:B711. Medimos o tempo
entre o contato do primeiro tiro e o primeiro contato do segundo. A
diferença entre os tempos de voo impede usar diretamente o intervalo
entre as solicitações.

| Primeiro tiro | Intervalo entre solicitações | Intervalo entre impactos | Danos do segundo tiro | HP restante de 32 |
| --- | ---: | ---: | --- | ---: |
| $01 | 62 | 59 | 1 + 1 + 1 | 28 |
| $01 | 63 | 60 | 2 + 1 + 1 | 27 |
| $03 | 59 | 59 | 1 + 1 + 1 | 27 |
| $03 | 60 | 60 | 2 + 1 + 1 | 26 |

Com 59 atualizações o chefe ainda usa a linha 5. Na atualização
seguinte volta a valer a linha vulnerável. O total de 2 também ocorre
no ensaio de voo acima, com um contato pleno ou dois reduzidos.
Os testes fixam as solicitações de tiro e a postura do alvo. Não
medem o intervalo entre comandos do controle durante uma luta livre.

### Dois alvos no mesmo ciclo

As linhas 1, 2 e 3 atribuem 10 de dano à coluna $1D. O valor padrão
do segundo tiro no motor vinha do primeiro disparo forte, 8. No teste
com um receptor de 10 HP, sobravam 2. Mesmo ajustando o primeiro alvo
para 8 HP, a parte que o destruía ficava indisponível até o próximo ciclo.

A prova separa uma parte por vez após o lançamento real, preserva
o descritor do núcleo ou do satélite e executa duas chamadas a $08:D79A
sem intercalar o avanço da arma. Com 9 ou 10 HP no primeiro corpo, a
rotina 6 mantém +$30 em zero e o segundo cai de 48 para 38 HP. Com 11,
o primeiro fica com 1 e o segundo conserva 48. Nesse caso a rotina 8
grava 1 em +$30. O [teste no motor](../../../XSharp.Tests/X2ArmSlotTests.cs)
verifica o uso imediato da mesma área pelo próximo receptor após a
confirmação de HP zero. A continuação no mesmo ciclo segue o primeiro
tiro e requer o modo de alocação original de X2. O modo sem limite
continua aguardando a próxima atualização da arma.

Os ensaios isolam impacto, voo e temporização. As três gravações
do item 32 são de armas especiais e não foram usadas como prova do
buster duplo.

## B243 · parede depois da segunda queda

O novo par de `linux_x2_snail_east.py --chaser-transfer` confere
67 telas consecutivas de n3034 a n3100 em BSNESv115+ e os bytes
de WRAM, VRAM, OAM, CGRAM e APURAM. As execuções contínua e com
pausa coincidem e as telas conferem com a captura anterior. O
[teste de contato](../../../tools/parity/test_x2_chaser_contact.py)
usa os mesmos caminhos da comparação de moto. Regenerar o par
com os cinco domínios antes de executar o teste da parede.

* Em 1547 a mão usava a camada errada. Nos desenhos $27 e $2C de X
  sem armadura, nove e dez índices divergiam na camada base. A
  conferência do envio de $05:9609 e das peças de $0D:8210 agora
  cobre os seis desenhos de parede no [teste do atlas](../../../XSharp.Tests/X2MotionArmorTests.cs).
* O emissor de $08:C171 já gerava a poeira. O motor gerava outra
  nuvem por fora das vagas de efeito. A versão de X2 usa o emissor
  disponível e a lista 2 para a poeira estacionária. O teste de fase
  confere também a ordem em relação às explosões e a X.
* Na aterrissagem, $08:9706 testa a direção anterior em $08:D60C.
  Virando de frente para a parede, X pede o passo em 1572, tenta
  andar em 1573, consome o contato em $08:9784 em 1574 e zera a
  velocidade em 1575. A posição fica em 4121 + 6/256. Ao retomar
  a caminhada sem preparação, a velocidade de 376/256 conserva a
  fração depois do bloqueio. Há provas nos dois sentidos.
* Em 1595 o estado já mudou para a parede, mas o desenho $33 do
  recuo ainda deve ser mostrado na altura anterior. O ajuste de dois
  pixels vale por uma imagem e conserva o relógio de dano.

O ensaio de CPU repete a entrada em $00:CE73 em n3064–3067 e
n3085–3089. O [teste da fase](../../../XSharp.Tests/X2RideChaserStageTests.cs)
confere 47 telas RGB completas após o choque, sem excluir pixels.
Com as anteriores são 296 telas distintas no percurso de transferência.
Passaram 456 verificações de movimento e fase, 16 testes na revisão
final do recorte e 135 verificações das rotinas e da composição.

**Diferença em aberto.** Nas outras 15 das 62 telas de 1545 a 1606,
os 1.821 pixels divergentes ficam exatamente nas posições onde a
seleção de objetos do SNES altera a cor. A [sonda de OAM](../../../tools/parity/native_obj_order.py)
conta até 32 objetos em ordem de entrada e busca até 34 colunas de
oito pixels na ordem inversa, incluindo colunas transparentes. A
mistura da areia usa os deslocamentos $BD e $BF do quadro anterior.
A composição de sprites do jogo ainda precisa aplicar esses limites.
A comparação não dá essas telas como aprovadas.

## B239 · volta completa do seletor na Rabbit

Com as quatro peças de X2, os ombros percorrem as oito armas, Giga
Crush, Item Tracer e o Buster. No sentido contrário, Item Tracer vem
primeiro. Mesmo vazio, Giga Crush ocupa a sua posição. As duas ações
do equipamento mantêm a cor $40C4 no índice 9 do piloto. A carga
está vazia em uma e cheia na outra. As oito armas foram medidas com
14 segmentos de energia.

A [sonda das seleções](../../../tools/parity/test_mounted_weapon_selection.py)
confere as 22 visitas em cada sentido, incluindo as solturas dos botões.
Segue as chamadas a $08:BECC e $00:D5D1, compara a cor da barra
e os caracteres enviados à OAM. A [execução da fase](../../../XSharp.Tests/MountedWeaponStageTests.cs)
confere o piloto, a seleção, a paleta e a quantidade de segmentos.
Depois da volta completa o indicador desaparece e X continua montado.
Passaram as cinco verificações de CPU e os 53 testes de seleção,
veículos e lançamento de armas. Continua pendente a exibição no dispositivo.

## Regressão de 02/01 antes da nova prova de B323

Em Release passaram 27.992 casos em quatro grupos. Seis casos opcionais
continuaram sem as capturas. O vídeo sem assistência permaneceu idêntico
ao de referência. XSharpDX9 e XSharp.Render.Tests compilaram sem erros
nem avisos. Os três testes de retomada cobrem os 484 IDs. Os três
índices de rotinas, o catálogo e os 11 testes de sincronização e contato
passaram. O espelho confere em 5.203 arquivos, incluindo o relatório
de contatos das três gravações de armas.

## B323 · explosões com X equipado na revanche

Com $1F99 = 11, X usa capacete, braços e botas. O comando
`--rematch-equipped-defeat` de [linux_x1_boss_entry.py](../../../tools/parity/linux_x1_boss_entry.py)
repete o tiro em n2046 e muda a vida de Mandrill para 1 antes da
colisão em n2069. Nas duas capturas Snes9x, a última visita da
derrota é n2604. A última tela comparada é n2605. Houve 18
repetições de vídeo a mais do que no percurso sem equipamento.
Os 528 valores do gerador aleatório são idênticos entre os percursos.

O teste de tela completa falhou antes da correção. Em n2229,
n2230 e n2245 o motor mostrava 11, 13 e 9 pixels extras da explosão.
O [controle de colunas](../../../XSharp/Engine/Entities/Effects/X1BossSmoke.cs)
agora inclui as peças de X1 quando X está de pé. O capacete troca
os desenhos sem mudar as dimensões. Os braços acrescentam duas
peças de oito pixels, o tronco três e as botas seis. Cada uma
conta somente nas linhas que ocupa, mesmo que X esteja longe da
explosão. A verificação em n2053 mede as 40 linhas do piloto nas
15 combinações. A assinatura `EBEFC531` resume as 600 contagens.
Passaram os 82 testes de Mandrill, portas e efeitos de derrota,
incluindo as 528 telas completas da rota 11 e a rota sem peças.

## B323 · derrota no salto com a armadura completa

Com todas as peças de X1, Mandrill salta na abertura da revanche.
O tiro em n2043 o atinge em n2066 durante a subida, em (1479, 654).
Uma primeira passagem confirmou a queda de 32 para 31 HP. Para medir
a derrota, `--rematch-full-defeat` reduz a vida para 1 logo antes
do contato. O par Snes9x com e sem pausa registra a última visita
em n2601 e a apresentação em n2602.

Os 528 estados do gerador aleatório já conferiam. Uma das 528 telas
diferia em quatro pixels entre o braço e o tronco de X ao recuperar
o controle. A sequência de repouso usa quadros distintos para repetir
o mesmo desenho. A [composição da armadura](../../../XSharp/Engine/PlayerArmorGraphics.cs)
agora reconhece o recorte compartilhado em todos os ciclos. A assinatura
da sequência passou de `20496305` para `5FDD09D3`, a mesma das capturas.
Passaram os 32 testes focados de representação e equipamento, incluindo
as duas derrotas com peças, as 600 contagens de colunas e a seleção
de armas na Rabbit.

## B243 · colunas na rampa e depois do choque

A nova captura de `--chaser-transfer` inclui os cinco domínios de
n2976 a n2980. Os pares com e sem pausa conferem. O [teste de CPU](../../../tools/parity/test_x2_chaser_contact.py)
confirma que a rampa perde 15 pixels em n2977 e seis em n2979. Em
n2978 o piloto e a moto estão ocultos durante o piscar de dano e
liberam as colunas. A comparação de tela inteira falhava em 1487 e
1489 e nas 15 telas após a batida, somando 1.842 pixels.

O [desenho de X2](../../../XSharp/Engine/X2ObjectScanlines.cs)
seleciona os primeiros 32 objetos elegíveis por linha. Em seguida,
busca até 34 colunas na ordem inversa, da esquerda para a direita
dentro de cada objeto. A busca inclui as colunas transparentes. A
rampa exige ainda distinguir a peça que desenhou cada pixel. Apagar
o retângulo inteiro removia nove pixels na primeira tela e dois na
última. O motor faz o recorte antes de aplicar a mistura da areia.

O [teste de fase](../../../XSharp.Tests/X2RideChaserStageTests.cs)
agora compara 314 telas consecutivas, de 1293 a 1606, inclusive os
138 passos na aproximação, no segundo embarque e na rampa e os 62
depois do choque. O resultado confere com as capturas em RGB sem
excluir áreas ou telas. Passaram 135 verificações de CPU e de
composição e 71 testes focados no motor. Na regressão completa,
28.006 testes passaram e seis foram ignorados. A captura contínua
sem assistência permaneceu idêntica byte por byte.
O [teste de limite](../../../XSharp.Tests/X2ObjectScanlineTests.cs)
cobre 32 e 33 objetos, a fronteira da 34ª coluna nos dois sentidos,
a borda do visor e a coordenada especial −256.

O recorte cobre as montagens nativas carregadas pelo banco e as
geometrias revistas de X, Ride Chaser, rastro, Crash Roader, fumaça,
poeira, destroços e explosões. Outros desenhos sem dados de peças e
as camadas extras de armadura ainda podem alterar o total. A prova
usa a câmera de 256 × 224 no motor sem janela e comandos contínuos
para a direita. Permanecem em aberto variações de comando, outras
combinações de atores e a apresentação em GPU.

## B243 · inversão de direção depois do choque

O [roteiro de X2](../../../tools/parity/linux_x2_snail_east.py) aceita
`--chaser-reverse`. O comando muda no quadro 3064. A primeira visita
no chão após a mudança é a de índice 1572. Guarde as duas execuções em
`normal` e `paused` sob `XSHARP_TEST_X2_CHASER_REVERSE` para repetir
a [comparação](../../../tools/parity/test_x2_chaser_contact.py).
A sequência de entradas parte do início do jogo. As duas execuções
no BSNES produziram as mesmas 67 telas e os mesmos dados de memória.

A câmera, a posição com fração, os HP e o gerador de números
aleatórios já coincidiam nas 443 visitas depois da inversão. O novo
[teste de fase](../../../XSharp.Tests/X2RideChaserStageTests.cs)
falhou na comparação RGB. Das 33 telas amostradas após a inversão,
divergiam as de índice 1592, 1593, 1595, 1596, 1600 e 1601.
O dano reduz os HP de oito para seis, troca a imagem do corpo
e cria uma faísca com peças próprias. A ordem e as posições em OAM
confirmam a contribuição da faísca antes do corpo. O motor agora
conta essas peças e as imagens de recuo $34 e $35 no limite da linha.
As 33 telas passaram juntas, assim como os 136 testes de CPU e
composição de X2. A comparação visual termina no quadro 3100.
As visitas seguintes cobrem estado e movimento.

## Item 11 · volta do esconderijo do Vile

Se o primeiro diálogo acontecia no mapa 09, o histórico ficava
associado a esse mapa. Ao voltar para 02, 05 ou 06, a troca de
identificador apagava as mensagens. Uma mensagem anterior na fase
de origem já evitava a falha. Reproduzimos os dois percursos nas
três fases com o gerenciador de campanha.

Na [volta pelo transportador](../../../XSharp/Engine/VileStageTransfer.cs),
só depois da validação do destino, o motor transfere o histórico
do esconderijo para a fase de origem. Uma troca normal de fase
continua liberando as mensagens. O [teste de sala](../../../XSharp.Tests/X3VileArenaTests.cs)
passa pelo transporte real com o registro de conclusão de $1A
acionado pelo teste. Cobre a restauração da sessão, a recarga
no esconderijo, a volta e uma nova recarga na fase de origem.
Os dois casos com $1A como primeira mensagem falharam antes do ajuste.
O terceiro conserva também $31. A reprodução integral do caminho
até o teleporte e a impressão do texto são verificações distintas.

## Item 12 · base, mira e disparos de Godkarmachine

O [teste de movimento](../../../XSharp.Tests/X3FusionStageTests.cs)
acompanha 64 passos de X em queda sobre a base e em dash contra
as duas laterais. A base já sustentava e bloqueava X nos três casos.
Ao retirar a proteção no passo seguinte, X perdeu oito HP mesmo sem
sair da superfície. Essa proteção é configurada pelo teste para
isolar a colisão. Não mede a duração da invulnerabilidade natural.

O [controle de CPU](../../../tools/parity/test_x3_godkarmachine_attacks.py)
executa a seleção em $05:8FFC, o canhão em $05:9020 e o par de
esferas em $05:91C8. Na visita zero o chefe só escolhe o ataque.
O canhão sorteia a quantidade de disparos na visita um. A contagem
de 20 termina na visita 21 e a leitura da altura começa na 22.
As esferas iniciam a animação na visita um e saem na 31. A prova
intercepta os pedidos de animação, sorteio e alocação. O teste de
altura em $05:9090 executa também a comparação de $02:DAB8.

O [controle de combate](../../../XSharp.Bosses.X3/Controllers/GodkarmachineControl.cs)
antecipava o segundo sorteio e a mira. Também excluía a borda
superior. Com o corpo em Y 138 e X em Y 106, o canhão dispara
sem subir. A diferença de +32 ainda exige subir. A próxima salva
repete a leitura de altura sem repetir o sorteio ou o atraso.
Os [testes de controle](../../../XSharp.Tests/GodkarmachineTests.cs)
distinguem os dois limites, a segunda salva e o uso do byte baixo
no início da mira.

O teste estacionário do XSharp esperava a onda na atualização 36.
Para conferir o instante sem usar o valor do motor, o teste executa
a inicialização em $05:8E8E, a entrada na luta em $05:8F6F, a seleção
em $05:8F96 e o avanço da animação em $04:B94A. O bit $40 aparece no
fim da atualização 37. A primeira solicitação em $05:92BB ocorre na
38, contando a primeira atualização de combate como um.

### Acerto da arma e contato no mesmo passo

A verificação usa a rotina do chefe $5D e a do objeto $43 criado por
$05:92FC. Os HP iniciais de X são 16. Na prova de CPU, o tiro começa
sobre o tronco, na mesma visita que o contato. O teste de fase dispara
o buster normal com a origem já sobre o chefe e avança um passo.

| Resultado do disparo | HP do chefe | HP de X no tronco | HP de X na base |
|---|---:|---:|---:|
| Acerto comum | 32 → 31 | 16 | 8 |
| Chefe protegido | 32 → 32 | 8 | 8 |
| Acerto final | 1 → 0 | 16 | 16 |

Antes da correção X perdia oito HP nas seis combinações. O tronco
só chama $04:CB31 quando o tiro não tira HP do chefe. A base ainda
executa seu próprio contato e a colisão sólida em $32:F3FB, exceto
quando a derrota suspende esse objeto. Faltam combinações com outros
disparos, com captura de X e com a fila de esferas quase cheia.

A rodada conjunta do retorno no Ride Chaser, das falas de Vile e de
Godkarmachine passou em 28.025 testes gerenciados. Seis ficaram sem
execução. O vídeo automatizado de controle permaneceu idêntico e as
compilações de DX9 e Render.Tests terminaram sem erros.

### Verificação das capturas de 2 de janeiro, segundo lote

- **X1, sala final.** Dois ensaios controlados no BizHawk, com lutas
  abreviadas, colocaram X em 48, Sigma em 208 e Velguarder em 192 na
  horizontal da sala. X volta a 48 antes da segunda apresentação.
  X1SigmaHatchTests verifica a entrada e a passagem entre as formas.
  Ainda faltam comparações completas dos ataques, do fundo e das mãos.
- **X1, Mole Borer.** O teste de CPU test_x1_mole_borer afasta a câmera
  512 pixels depois da ativação. As duas máquinas continuam processando
  128 visitas. Os centros passam de 416 para 576 e de 2592 para 2744.
- **X2, Pararoid R5.** A coluna f33 da captura pararoid-r5-actors.csv
  permanece em um ao soltar X em 17118 e zera em 17202. O ponto de
  liberação é o fim da animação de pouso em $01:B84E. Uma tentativa
  rejeitada também limpa a proteção em $01:B8DF. PararoidR5MotionTests
  compara as 376 linhas, incluindo essa coluna.
- **X2, Morph Moth.** A troca de ator em $03:B2B7 encerra a queimadura
  do casulo. Se a fraqueza dispara a transformação, a forma adulta
  ainda seleciona a linha de recuperação 5 por 60 visitas. A marca
  antiga no XSharp ocultava a alternância de paleta. A regressão cobre
  a fase e a revanche.
- **X2, CF-0.** Duas execuções de 10350 quadros sem escrita de memória
  no BizHawk com BSNESv115+ coincidiram nos cinco domínios e em 1051
  imagens de 9300 a 10350. A vitória foi solicitada em 10102. Em 10104
  os limites efetivos de Y passaram de 768 e 1296 para 1087 e 1087.
  $08:B0C4 copia o scroll anterior para os dois limites pedidos.
  Em 9700 a região x=0..91 e y=130..176 estava branca. Em 9820 havia
  tons intermediários na volta. O pico observado foi 30. A duração
  da expansão depende da posição do chefe.
- **X3, dano letal.** test_x3_boss_defeat cobre oito chefes. O golpe
  não letal escreve 60. O golpe letal deixa o byte anterior (0 ou 19)
  sem renovar o contador. O estado de derrota já não usa o receptor
  ativo. No motor, limpar a proteção temporária impede que ela afete
  a animação de morte.
- **X3, corredor.** Em duas execuções com posição inicial e ator do
  corredor preparados, F6/01 ocorreu em 1761, a faixa $31 em 2595 e
  F6/01 novamente em 3551. Os mapas $11, $1D, $42 e $10 em x=2640
  e y=1544..1592 abrem o teto. O tremor alterna zero e três a partir
  de 3732. A janela termina em 4145 e o clareamento das 256 cores
  prossegue. A preparação não carrega toda a arte da batalha anterior.
  A comparação não certifica os pixels dos efeitos do vírus.

## Launch Octopus, recifes, explosões e colunas de água

- **B289, rampa entre os corais.** Duas passagens controladas no Snes9x
  em (2525,449) mostraram BG2 em (1262,753). Os desenhos dos dois planos
  conferiram com a VRAM. A cor 85 da paleta era $7AD6. No motor, ao passar
  de 2382 para 2385, o último dos cinco geradores de Sea Attacker trocava
  a paleta para 1. O tipo 1, efeito $17, usa o grupo de efeitos pequenos
  e cria uma bolha. O tipo 2, evento $17, muda a paleta em X=3712.
  X1OctopusRippleTests percorre os cinco geradores e X1OceanBackgroundTests
  verifica a troca no ponto correto.
- **Anglerge.** As duas salas pedem explosões a cada oito atualizações,
  de 104 a 216 no ensaio de test_x1_anglerge_drops. São 15 pedidos,
  sujeitos à disponibilidade de efeitos. As três leituras aleatórias
  por pedido precedem a geração dos itens. O teste de Utuboros verifica
  separadamente a cabeça e os segmentos.
- **Redemoinho.** No Snes9x com a fase e o checkpoint 1 preparados, a
  derrota do segundo Anglerge antecipada e X posicionado na coluna 4592,
  a primeira visita de contato ocorreu em 2575. Depois disso o controle
  de posição foi liberado. A queda em água soma 33/256 antes de a coluna
  levantar X um pixel e zerar a queda. A pressão em 2587 mudou a ação de
  8 para 6 com velocidade de subida 1363/256. De 2588 a 2596 a velocidade
  caiu de 1330 para 1066 em passos de 33. Y passou de 538+107/256 antes
  do toque a 486+77/256 após dez quadros. Em 2597 o botão solto devolveu
  X à queda. Duas execuções produziram os mesmos registros e imagens
  da janela. O teste do jogador separa a velocidade do salto do pixel
  de deslocamento da coluna. O teste de CPU em test_x1_bank81_successors
  verifica o contato e a tentativa fora da coluna.
- **Soltura do pulo.** Um segundo ensaio com o botão por um único quadro
  terminou em Y=536+171/256 na soltura. Com dez quadros terminou em
  485+141/256. Mesmo sem novo contato, $81:84F2 entra na queda por
  $81:9658 e $81:8542. A primeira atualização usa 64/256 e a próxima
  usa 33/256. A correção fica no perfil x1-strict. test_x1_launch_ocean
  separa as escritas do jogador e da coluna nas duas durações.
- **Conferência no pacote da fase.** No ensaio de dez quadros, os 24 pares
  de posição e velocidade verticais de X conferiram em 1/256 de pixel
  entre o motor e o Snes9x, desde onze quadros antes do salto
  até a terceira visita com o botão solto. X1WhirlpoolStageTests guarda
  os dois casos de duração. O recorte não mede a paridade da fase inteira.

## B239–B241 · seletor de X1 e queda da Rabbit

**B239.** Em X1, fase 8, ponto 1, o piloto percorreu o seletor completo
nos dois sentidos sem desmontar. Foram 36 atualizações entre apertos e
solturas dos dois botões de ombro. O Rolling Shield vazio manteve o medidor
sem barras, as demais armas mostraram 14 e a volta ao Buster ocultou o
medidor. O teste de CPU consulta a seleção em `$81:99C9` e o desenho em
`$80:D90B`. Passaram 15 testes de referência e 386 testes de integração
e regressão. Esse caso acrescentou cobertura sem alterar a jogabilidade.

**B240 e B241.** O percurso `linux_x2_snail_east.py --shaft` compara
as telas 2204 a 2314 de Crystal Snail. Em duas execuções do BizHawk 2.11
com BSNESv115+, uma com pausa, coincidiram os 111 quadros e os registros
de WRAM, VRAM, CGRAM e OAM. Nenhuma demo foi usada.

- **B240.** O piloto usava dois brancos do atlas nos reflexos. As peças
  de OAM 33 e 34 da tela 2204 usam a entrada `$9D`, cor `$7BDE`, nos
  13 pixels divergentes. A projeção da Rabbit preserva o marrom de
  `$91` e faz os dois brancos apontarem para a cor 13 durante o desenho.
- **B241.** Na aterrissagem, `$03:8569` pede o tremor em `$08:DFB2`.
  `$00:E135` desloca BG1 dois pixels nas visitas 1, 3, 5 e 7, contando
  a partir de zero. `$00:E085` divide o resultado por dois para BG2.
  O fundo avançava um pixel a mais. O ajuste mantém a colisão e a câmera
  lógica. Passaram 19 testes de referência e 27 testes gerenciados.

Na publicação das 16h30 UTC, o total de telas idênticas do XSharp passou
de 43 para 92 das 111. Restaram diferenças no relógio das paletas do
cenário e nos sprites dos Refleczers. A comparação usa o RGB completo
da visita anterior à apresentação. As capturas ficam fora do Git.

### B18, B240 e B241 · apresentação completa no poço

Em duas passagens por configuração, o BizHawk 2.11 com BSNESv115+
registrou os mesmos quadros com e sem pausa. O teste
`RabbitShaftKeepsThePilotHighlightsAcrossImpactAndLanding` compara a
imagem inteira em RGB de 256 por 224. O relógio em `$09CC` separa a
atualização simulada da repetição de tela sem nova visita de lógica.

| Opção de `linux_x2_snail_east.py --shaft` | Telas | Tela repetida | Imagens de lógica conferidas |
|---|---|---|---|
| Sem opção extra | 2204–2314 | nenhuma | 111 |
| `--shaft-armor arms` | 1964–2010 e 2204–2314 | 2248 | 47 e 110 |
| `--shaft-armor full` | 2204–2314 | 2236 | 110 |

Para repetir, aponte `XSHARP_TEST_X2_RABBIT_SHAFT`,
`XSHARP_TEST_X2_RABBIT_ARMS` e `XSHARP_TEST_X2_RABBIT_FULL` para
as respectivas pastas que contêm `normal` e `paused`. Em cada rota
equipada, a sonda altera apenas a seleção de fase, o checkpoint e
`$1FD0` na escolha do ponto. As duas repetições mantêm também OAM,
VRAM e CGRAM. O motor foi comparado por atualização lógica. A cadência
física da repetição no monitor fica fora da prova.

- **B18.** `$2F:F653` inicializa o Refleczer e retorna. Os oito tipos
  pediram os dois primeiros feixes nas visitas 50 e 158. A preparação
  começava uma visita antes no motor. A espera adicional indevida no
  feixe escondia a diferença. Agora `$2F:F7A4` mostra a carga na primeira
  visita do projétil. Continuam conferidos o voo, a retirada e os rastros.
- **B240.** O braço de X2 usa o azul de `$98` na borda inferior das
  três poses de caminhada. Faltava um pixel em 55 das 111 apresentações
  com as quatro peças. A execução só com os braços isolou a origem.
  As três configurações conferiram nas 378 atualizações da tabela.
- **B241.** O registro `actors.csv` mostra a alocação de READY em 1068,
  a primeira visita de iluminação em 1069 e os contadores de paleta 47
  e 79 em 1070. O ensaio começava uma atualização tarde e o motor já
  avançava a luz durante a alocação de READY. O teste parte agora de
  961 e conserva os dois ciclos de 498 visitas e a prova da ponte.

Passaram 119 testes de referência, 108 de integração antes do ajuste do
braço e 80 após esse ajuste. As compilações Release de XSharpDX9 e
XSharp.Render.Tests passaram sem avisos. Falta a execução gráfica no
Windows. Na caminhada com os braços ainda havia dez pixels de efeito
sem correspondência nas telas 1960 a 1963, anteriores à janela da tabela.

## X2 Crab no Visual Studio · três linhas vazias no menu

O perfil já pedia `XSHARP_WEAPONS=x2` e carregava `XSharp.Assets.X2.dll`.
O MSBuild de `XSharp.sln` informava `BuildProjectInSolution="False"` para
os três projetos de recursos de jogo, mesmo com LevelSandbox habilitado.
Isso permitia usar uma DLL anterior. O commit `d4a8bfc63` inclui os três
projetos nas oito configurações do sandbox. A configuração local do
perfil foi preservada.

- Sem os três programas binários na DLL de controle, os campos 3, 5 e 7
  tinham energia −1. Ao pressionar baixo três vezes a partir do Buster,
  o cursor parou em Spin Wheel. O pedido `all` também deixou as lacunas.
- Com os pacotes recompilados pela solução em Debug, as oito armas de fase
  tinham 28 pontos. A pausa de X2 produziu a mesma imagem nos dois modos
  e com os pacotes Release. Nas três linhas, o primeiro disparo gerou
  respectivamente X2SilkShotWeapon, X2SonicSlicerWeapon e X2MagnetMineWeapon.
  A energia interna passou de 7168 para 7040, 7104 e 7040 com o corpo equipado.
- O teste de configuração falhou para os três projetos e passou após a
  mudança. A consulta do MSBuild confirmou os 24 vínculos. Passaram os
  15 testes de validação e os 264 testes dirigidos de armas, pausa,
  montarias e efeitos. X2CrabSandboxWeaponTests cobre a seleção pelo
  cursor e o disparo nas seis combinações, sem desbloqueio manual.
  A verificação das DLLs reais foi separada, sem o áudio privado e com
  o renderizador de teste. O Cloud não inspecionou a instalação do usuário.
- No Windows, recarregar a solução atualizada, recompilar e executar
  XSharp.LevelSandbox com X2 Crab. Confirmar SILK.S, S.SLICER e MAGNET.M
  nas linhas 3, 5 e 7 após o Buster. Se voltarem a faltar, conferir no
  painel Módulos o caminho da DLL carregada e a saída da compilação.

### B240 · embarque da Rabbit

O efeito estacionário de embarque ocupa `$1878` na visita 1942. A imagem
aparece na visita seguinte e permanece até 1962. Diferentemente da queda,
o embarque termina em `$03:8BFF` antes de solicitar as duas nuvens laterais.
A comparação com o BSNES agora inclui 111 apresentações do embarque com
os braços de X2 e mais 331 da queda nos três conjuntos de equipamento.
Passaram os 119 testes de referência. A conferência da paleta do piloto
mantém os índices da textura separados e verifica a cor de `$9D` nas duas
entradas brancas desenhadas na cabine.

### Launch Octopus · visibilidade das explosões no motor

No checkpoint 1, a sonda de composição em memória desenhou a mesma
atualização duas vezes. A segunda passagem ocultou só as explosões.
A primeira imagem foi copiada antes de reutilizar o buffer. Houve
diferença de pixels nos dois modos de alocação de objetos.

| Encontro | Visitas após a derrota provocada | Pixels diferentes na primeira amostra |
| --- | --- | ---: |
| Anglerge da primeira sala | 11, 66, 116, 129 | 2036 |
| Anglerge da segunda sala | 11, 66, 116, 129 | 208 |
| Utuboros superior, cabeça | 5, 10, 16, 20 | 88 |
| Utuboros superior, cauda | 5, 10, 16, 20 | 416 |

A cena usa câmera posicionada e derrota por `Break()`. O teste cobre
a visibilidade no cenário composto. Faltam a morte por tiro em jogo
contínuo, a sala inferior do Utuboros e a verificação no backend gráfico
do Windows. A medição não estabelece equivalência da cena inteira com o
jogo original.

## Pausa e armas · relatos após o teste do perfil X2 Crab

* Som do cursor em X1, X2 e X3. A pausa congela o contador de jogo.
  Assim, o filtro de comandos repetidos tratava duas mudanças de foco
  como se fossem do mesmo quadro. Cada atualização da pausa renova o
  filtro e preserva o canal ativo. Em `PauseCursorPlaybackTests`, a segunda
  mudança falhava nos três jogos. Agora cinco mudanças iniciam cinco
  reproduções, mesmo alternando a direção a cada quadro. Segurar a tecla
  sem mudar o foco não reinicia o som. Os 1.542 testes do conjunto de
  menus e áudio passaram com canais sem saída física.
* Homing Torpedo em X1. As rotinas $83:8F58 e $83:9A10 limpam o bit
  de espelhamento do objeto. A imagem já leva a direção em conta.
  O teste de fase falhava só à direita. A composição agora confere
  pixel a pixel nos dois sentidos, tanto no disparo único quanto nos
  cinco mísseis carregados.
* Fire Wave em X1. O leitor ignorava o deslocamento de tiles de +$18
  e exibia partes do ícone. O original usa 2 na folha $46 e 8 na $8C.
  O teste `test_x1_weapon_images.py` executa a montagem OBJ na ROM USA
  e compara a assinatura de dimensões, pivôs e cores das 6 imagens
  normais e 20 carregadas com a referência de `NativeSpecialWeaponArtTests`.
  Sem os dois deslocamentos o resultado coincide com a assinatura antiga.
  Passaram 251 testes gerenciados do conjunto de armas e desenho, 30
  testes de CPU e mais 6 de contatos. Dois testes opcionais com builds
  fixos ficaram de fora. DX9 e os testes de renderização compilaram.
  Falta observar a saída de vídeo e de som no Windows.

## X3 · sons de disparo das oito armas especiais

A rotina [$04:B829](../native-code/x3/x3-service-04a32f.md) escolhe o
som do jogador em $06:B3C4 depois de aceitar o tiro. Uma entrada negativa
deixa o pedido para os projéteis. O motor só emitia os sons dos projéteis.
Antes da correção divergiam 11 de 16 casos na fase de teste.

| Arma | Normal | Carregada |
| --- | --- | --- |
| Acid Burst | $42 | $01 |
| Parasitic Bomb | $01 | $03 uma vez para o grupo de miras |
| Triad Thunder | $3C | $48 |
| Spinning Blade | $3F por lâmina | $4F do jogador e depois $3F do disco |
| Ray Splasher | $43 | $01 |
| Gravity Well | $01 | $47 |
| Frost Shield | $40 pela animação, na visita 15 do ensaio | $54 |
| Tornado Fang | $01 | $03 ao ativar e $44 ao criar a broca |

A tabela cobre o lançamento. Na soltura comum o motor já interrompe
a carga. A bomba e a broca carregadas entram por rotas de botão mantido.
O comando $03 encerra a carga, sem ocupar um canal de efeito. Foram
testadas a segunda tentativa de bomba com a primeira ativa e a soltura
da lâmina após 160 quadros de botão pressionado. O Buster comum,
semicarregado e carregado usa $01, $04 e $05. Os dois pedidos de tiro
do braço melhorado também usam $05.

* [CPU](../../../tools/parity/test_x3_weapon_sounds.py). ROM americana,
  fase 01 com posição inicial controlada, registros dos projéteis,
  endereços que chamam $01:802B e bytes escritos na fila. Os pedidos de
  tiro carregado convencionais foram fornecidos na entrada do jogador.
* [Driver original](../../../AudioExtractor.Tests/X3WeaponVoiceTests.cs).
  BSNES Mercury Accuracy v094, banco comum e saída PCM só em memória.
  O par $4F e $3F começa antes do disco isolado e termina depois do
  efeito de lançamento isolado. $03 sozinho resulta em silêncio e corta
  $02 quando aplicado durante a carga. O ensaio também verifica os sons
  do Buster e do sabre. Nove testes do conjunto de áudio passaram.
* [XSharp](../../../XSharp.Tests/X3WeaponPlaybackTests.cs). Os 17 testes
  conferem os pedidos e os reinícios nos canais com manifesto de teste
  e saída muda. Falta ouvir a mixagem com a trilha no Windows. Os ensaios
  não comparam o PCM da cena inteira nem a arbitragem de vozes da fase.

### Saída das lâminas normais

O som de retorno também faltava. Na rotina [$01:A13F](../native-code/x3/x3-shared-01a08f.md)
a lâmina consulta a visibilidade anterior depois de se mover. Ao tirar a
câmera da trajetória depois de cinco movimentos, o original ainda atualiza a
posição nas duas visitas seguintes. Na terceira, $01:A17C envia $39 por
lâmina. O XSharp removia ambas na primeira visita, antes de qualquer pedido.
O teste de [saída e contato](../../../XSharp.Tests/X3BladeReceiverOrderTests.cs)
agora confirma os dois movimentos, a ausência de som antecipado e os dois
pedidos na remoção. O disco carregado tem outra rotina. Os 75 testes de
CPU das armas, com e sem alvos, passaram. O ensaio com o driver confirmou
que $39 também produz áudio ao ser enviado depois de $3F.

## B243 · recuperação após a segunda colisão

Ampliei o par de execuções de `--chaser-reverse` até o quadro 3510
no BizHawk 2.11 com BSNESv115+. O [teste de CPU](../../../tools/parity/test_x2_chaser_contact.py)
compara as duas séries de imagens e a OAM das 443 visitas após a
inversão, incluindo a posição de X com frações, câmera, HP e RNG.
A captura completa de WRAM, VRAM, CGRAM, OAM e APURAM vai até 3176
neste trecho. Para repetir, gere um par novo com o roteiro acima.

* O despacho $00:CE73 sobre a WRAM de 3110 a 3170 confirmou que
  $08:95E7 usa a paridade anterior à subtração. A saída do recuo grava
  60 depois da leitura, preservando a imagem $33 visível por uma visita.
  O XSharp começava escondendo X. A visita seguinte recebe 60, esconde X
  e deixa 59. Com um restante, $08:95F7 limpa o bloqueio e X reaparece.
* O motor agora usa o pivô da última imagem de recuo também no chão.
  As dez imagens da caminhada e as 21 peças da imagem $03 do Crash Roader
  passaram a contar no limite por linha. Os testes conferem a ordem das
  peças antes e depois da troca para a imagem $00, mesmo quando X pisca.
* Passaram 68 testes de CPU e 106 gerenciados. O [teste de fase](../../../XSharp.Tests/X2RideChaserStageTests.cs)
  compara 105 imagens consecutivas até 3172 e o estado nas 443 visitas.
  Na comparação adicional das 443 telas, as divergências caíram de 79
  para 19. Restam 21 pixels perto do veículo em 3173, quando a OAM
  chega ao último espaço, e 18 telas a partir de 3359 na postura de
  poucos HP. A apresentação no Windows continua em aberto.

### B243 — limite de objetos e entrada na postura de cansaço

* A rotina $08:97F7 volta ao repouso com a imagem $03 na visita 1804.
  Só a visita seguinte escolhe a postura de poucos HP em $08:96C6.
  Antecipá-la em uma visita explicava as 18 telas divergentes.
* Em 3173, três itens fora da área visível consomem nove posições de
  OAM. Sobram 18 das 21 peças do veículo nas posições 110 a 127.
  O corte eliminou os últimos 21 pixels divergentes da roda.
* O teste de retorno na fase agora compara todas as 443 telas de 3068 a
  3510 e o estado correspondente. Passaram 79 testes de CPU e as seleções
  de 166 e 334 testes gerenciados. Ainda falta validar a apresentação no Windows.

### Quatro gravações de Centipede

A pedido do usuário, este grupo adicional de X2 tem prioridade própria.
O conjunto anterior de 39 demos permanece separado. As sete novas gravações
passaram pela leitura do arquivo. As três de Chop Register, Ride Killer e do
trecho anterior a Ride Killer ficaram fora da comparação solicitada.

| Gravação | Entradas | Telas distintas | Repetições consecutivas | Câmera inicial e final |
| --- | ---: | ---: | ---: | --- |
| begin | 887 | 765 | 109 | (0,280) → (1364,72) |
| blocks | 1002 | 890 | 99 | (1364,72) → (3154,60) |
| final session | 1055 | 985 | 58 | (5670,1296) → (7424,1296) |
| Fight (with Tail Spin Glitch) | 2700 | 2318 | 333 | (7424,1296) → (7424,1296) |

* No BizHawk, as duas execuções de cada filme coincidiram nas 5648 telas
  incluindo o quadro inicial de cada filme, no estado observado do jogador,
  nos 8 KiB iniciais de WRAM e nos resumos de WRAM, VRAM, CGRAM, OAM e
  APURAM. As imagens iniciais coincidiram com os BMP das gravações.
  Houve avisos do Waterbox sobre o hash do núcleo e BadMatch do X11.
  Esta verificação mede a reprodutibilidade da referência no Cloud.
* A última tela e os cinco domínios de begin coincidem com o início de
  blocks. O mesmo vale para final session e a luta. Preservar as repetições
  na análise, pois há mudança em memória em todas elas.
* Na luta, o lançamento ocorre em 472. A máscara $1F53 chega a $0F em
  509. Em 598, $1F54 chega a $02 e a cauda continua presa até a derrota.
  Na comparação isolada com o controlador do motor, a primeira diferença
  em 509 é de um pixel horizontal. A paridade no motor ainda está aberta.
