# Relatos de 02/01/2027 · X1, X2 e X3

Ordem de trabalho pedida em 02/01. Atender os relatos na sequência de envio,
salvo prioridade explícita. Registrar novos relatos na fila. Comparações de
demos ficam por último. Manter publicação de hora em hora e conferir os dois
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
  X1StaggerStageTests. A pose de recuo ainda reutiliza a animação de dano.
  Falta conferir cada quadro dos seletores $4A–$4C e a resposta em declives.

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
   afundar. Conferir na GPU o jato e a emenda com a superfície, além da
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

## Regressão do lote

Antes dos ajustes complementares de B50 e B61, a suíte Release de
XSharp.Tests executou três grupos sem sobreposição. Passaram 5.339 de
X1 e X3, 4.678 de X2 e 17.765 dos demais, totalizando 27.782 aprovações.
Nenhum teste falhou. Permanecem seis [capturas externas ausentes](prioridades-2027-01-01.md#capturas-recuperadas-e-dependências-externas).
Não somar as rodadas direcionadas a essa contagem. Para retomar, conferir
os casos abertos em ordem, registrar os bloqueios externos e manter as
análises de demos por último.
