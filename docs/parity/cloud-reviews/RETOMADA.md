# Retomada da meta Cloud de XSharp e HunterBaseStudio

**Leia primeiro ao reabrir a tarefa.** Fechamento de 01/01/2027 UTC.
O usuário pediu o envio das pendências e a pausa da meta. Aguarde uma
retomada explícita antes de abrir outro lote ou reiniciar a cadência.
O trabalho continua em português do Brasil. O objetivo é corrigir os relatos de
jogo e medir a paridade de X1, X2 e X3 no motor. HunterBaseStudio guarda o
espelho da pesquisa. Esta página e as notas vinculadas substituem a necessidade
do ZIP de transferência e do histórico da conversa anterior.

## Primeiros minutos em uma tarefa Cloud já existente

1. Leia as instruções locais, confira `git status -sb`, `git worktree list`
   e `git log -1 --oneline` nos dois repositórios. A árvore reaberta pode ser
   anterior à entrega. Retomar a conversa não sincroniza a árvore com o
   Git. Preserve trabalho local e compare as pontas antes de editar.
2. Execute o bloco abaixo em **cada** clone. Leia a versão remota desta página
   mesmo se a cópia local ainda não a contiver. Se houver divergência, examine
   `git log --left-right --oneline HEAD...origin/master`. Use uma árvore à
   parte a partir de `origin/master` para evitar perder o trabalho local.
   Em uma `master` limpa e ancestral, use `git merge --ff-only origin/master`.
3. Confira a seção **Primeira tarefa** abaixo e os registros seguintes desta
   página. Preserve os IDs B e P. Reproduza o primeiro desvio com as fontes
   atuais antes de importar qualquer solução antiga.

```sh
git fetch --no-tags origin master:refs/remotes/origin/master \
  parity/trilogy-dec29-followup:refs/remotes/origin/parity/trilogy-dec29-followup \
  research/snes-trilogy-native-routines:refs/remotes/origin/research/snes-trilogy-native-routines
git for-each-ref --format='%(refname:short) %(objectname)' \
  refs/remotes/origin/master refs/remotes/origin/parity/trilogy-dec29-followup \
  refs/remotes/origin/research/snes-trilogy-native-routines
git diff --stat origin/master...origin/research/snes-trilogy-native-routines
```

No XSharp, `git show origin/master:docs/parity/cloud-reviews/RETOMADA.md`.
No HunterBaseStudio, `git show origin/master:docs/research/xsharp/parity/cloud-reviews/RETOMADA.md`.
A data na nota pode anteceder o último push. Consulte o histórico de cada
arquivo e os descendentes da revisão indicada. A tabela usa um marco
anterior verificável para a entrega. Leia as pontas atuais com o bloco
acima. Para conferir esta integração, execute
`git merge-base --is-ancestor d3b7aff38 origin/master` no XSharp.
Esse marco inclui `3a96a0c29` e `3fe341091`.
Na cópia do Studio a nota e os estudos correspondentes devem coincidir
com o XSharp ao rodar o verificador do espelho.

| Repositório | Base publicada em 31/12 às 20h45 UTC | Pesquisa incorporada ao lote de 20h00 |
| --- | --- | --- |
| sharivan/XSharp | `536b710bed15ec215aa417f8be14a85394ac15a4` | `712d852939af4091889c18139a03e0ed91fa5319` |
| sharivan/HunterBaseStudio | `6f8fed2725908a1b994033741c677616cee22c3a` | `921ad6ec84ed52c8d9de829da3f9841abb663bef` |

`master` e `parity/trilogy-dec29-followup` são as duas pontas de entrega.
`research/snes-trilogy-native-routines` é a pesquisa independente nos dois projetos.
Confira [pedidos](engine-feedback.md) e [respostas](engine-replies.md) ao
integrar pesquisa. A consulta ENG-20261231-01 já teve resposta.
A rotina de publicação ficou a cargo da sessão de trabalho. O Git
transfere notas e código, sem acionar outras sessões nem levar permissões.
A frequência solicitada para commits, merges e pushes pendentes passou a
**15 minutos** em 31/12 às 19h41 UTC. Nesta sessão os marcos são os minutos
00, 15, 30 e 45 no segundo 12. Enquanto a tarefa estiver ativa, confira
a cada intervalo se há trabalho validado para commit, merge e push nos dois
repositórios. Sem pendências, não crie commits vazios. Registre o que
ficou aguardando testes. Respeite as autorizações da tarefa em curso.
Confira autores, testes, diferenças e os seis hashes remotos. Nunca force o envio.

## Primeira tarefa

**Ao retomar, comece por P01, Begin with Neons em X2.** O
[comparador de chamadas da CPU](p01-x2-actor-draw-order.md#supplementary-cpu-comparisons)
encontrou em 443 a explosão em `$1838` à frente do escudo e do tiro
armazenado. Confira `X2EnemyExplosion`, a reserva do slot e a ordem
de desenho. Em Burner examine o Heart Tank em `$1518` e a fumaça no
quadro 566. Preserve o diagnóstico independente do avanço de lógica
em 484 e da ausência de nova chamada em 491. Em P02 compare o avanço
extra no quadro 734 com a [referência pareada de Frost Shield](p02-x3-live-actors.md#paired-cpu-replay-on-31-december).

1. Rode `python -B tools/parity/test_cloud_resume.py` e
   `python -B tools/parity/native_research_handoff.py` na raiz do XSharp.
   Ambos funcionam sem ROM. Verifique o espelho no comando da última seção.
   O [índice de 39 IDs](field-reports-2026-12-31.md) liga cada relato
   recente à implementação e ao próximo teste de jogo.
2. Leia o [mapa das rotinas de Frost Shield](p02-x3-live-actors.md#final-sweeps-before-the-first-hold)
   e o [limite do quadro 734](p02-x3-phase-margin.md). Com o filme,
   o pacote de fase e a captura privada, rode `X3FrostSubmissionOrderTests`
   e `X3TaskClockCaptureTests`. A partir de 664 todos os serviços do
   recorte estão cobertos no teste auxiliar. Investigue as lacunas até
   663 e repita o teste independente indicado no mapa após cada mudança.
3. Em P01, use a [comparação de vídeo de Slope Jumps](../x2-moth-interrupt-boundary.md#slope-jumps-display-and-stage-palette-split)
   para repetir o caso com a referência local ou reconstituí-la.
   P04 também tem um [diagnóstico reproduzível de
   Catfish](p04-x3-catfish-buster-order.md) com a primeira inversão
   antes da interrupção. Os arquivos, entradas e limites de cada
   investigação estão na seção de gravações.
4. Para os relatos visuais, repita as rotas do índice na máquina de teste.
   Use o [roteiro de evidência](windows-evidence-2026-12-31.md) para os
   três casos bloqueados pelo ambiente. Preserve as falhas e os dados
   locais ao atualizar a cópia da conta anterior.

### Dois desvios corrigidos no fechamento de 20h00

* **B429, seletor de fases.** O caminho de `LevelTestGameManager` falhava
  nas duas configurações. `1491665e7` mantém a história da primeira forma e
  de Kaiser separadamente em cada sessão. `DopplerSigmaRetryTests` cobre
  três tentativas na campanha e no sandbox. O sandbox retém as vidas,
  limpa o histórico na troca de fase ou após vitória e recarregamento.
  A campanha limpa ao morrer sem reservas. É uma regra solicitada para
  o jogo. No ensaio isolado da CPU de X3 USA as duas falas se repetiram.
  O BK2 importado conserva esse comportamento de referência.
  Veja [as condições do ensaio](b429-sigma-retry-messages.md).
* **B361, B451 e B452.** `7d600900a` corrige o tremor horizontal residual.
  A câmera da sala de Mac estava em 6144 e o plano visível ficava em 6147
  mesmo após a retirada da fonte. O [teste contínuo](b361-b452-intro-course.md)
  agora exige câmera em (6144, 512) e Mac em (6320, 671). A partir do
  voo e do checkpoint 1, nos dois modos de alocação, só o controle conduz
  a captura, a luta, os dois golpes no suporte, a troca de piloto, a porta,
  a caminhada, a subida e a derrota de Maoh, o teletransporte e a troca de
  fase. O teste pareado isola o efeito de desenhar ou omitir quadros.

## O que entrou desde a base anterior

O [diário do motor](engine-followup-2026-12-31.md) documenta os lotes,
os relatórios individuais e os ensaios até B452. Use como índice histórico
o [balanço de 31/12](status-2026-12-31.md), os registros de
[27/12](field-reports-2026-12-27.md) e [29/12](field-reports-2026-12-29.md),
o [levantamento dos 430 casos](field-progress.md) e o
[adendo](field-addendum-2026-12-31.md).
O estudo de contato foi regenerado em `b364da356`. Os cinco rascunhos do ZIP
foram revistos. Não reaplique os patches sobre os descendentes.

| IDs | Resultado já verificável e alcance |
| --- | --- |
| B195, B220, B275, B277–B278, B400–B415 | Consulte os ensaios do diário. Conserve as duas rotas da fortaleza de X2, as oito salas e a passagem de fase. Ainda faltam comparações de imagem composta em trechos indicados. |
| B416–B419 | [Serges e Agile](b416-b419-x2-fortress-contact.md), [Tiranos](b417-tiranos-crystal.md) e [prioridade](b418-agile-order.md). Repetir a escalada contínua no ataque elétrico. |
| B420–B431 | [Porta e comandos de áudio](b420-b425-sigma-entry.md), [cabeça, cor e mira](b426-b431-kaiser-handoff-and-laser.md), [Bit, Byte e Vile](b430-boss-introductions.md). O laser lê a altura no começo da carga. Conferir a reprodução do som no dispositivo. |
| B432–B434 | [Lava e câmera](b432-b433-kaiser-rise.md) com X parado e escalando, [duas saídas](b434-final-corridor.md) conforme a disponibilidade de Zero. `df235529d` mantém o avanço vertical sem perder o limite horizontal. |
| B435–B439 | [D-Rex](b435-b437-drex.md), [cápsulas](b438-capsule-rise.md) e [HUD](b439-x3-intro-life.md). A barra de X fica oculta no voo. |
| B440–B444 | [Armadura nas cenas](b440-b441-x3-intro-armor.md) em `94def5bc3` e [captura, suporte, entrada e música](b442-b444-mac-handoff.md). Há 144 projeções conferidas. As peças mistas usam o desenho equivalente de X3. Pacotes antigos sem o banco mantêm o visual base. |
| B445–B450 | [Corpo e sabre](b445-zero-cells.md), [seletores](b446-zero-actions.md), [tiros](b447-zero-buster.md), [escadas, paredes e dano](b449-zero-movement.md) e [inventário](b450-zero-equipment.md). O teste com 136 seletores é separado das 29 rotas de controle. |
| B361–B362, B451–B452 | [Cenário de Mac](b361-mac-engine.md), [aproximação](b451-maoh-approach.md) e [Maoh e a saída](b362-maoh-floor.md). `35f75efe6` cobre 337 estados finais e o retorno de fase. A comparação isolada do chefe fixa a semente na entrada em combate. |

## Gravações e frentes ainda abertas

As **39 gravações**, com 82.987 entradas, continuam sem certificação de cena
inteira. Ações da CPU, reprodução parcial, controles externos e composição
por software têm escopos diferentes. Preserve as comparações existentes.
Só registre uma gravação em `docs/parity/verified-movies.json` ao coincidir
o estado integral desde o quadro zero, sem saltos nem correções externas.

* **P01, X2.** O [diário de Morph Moth](../x2-moth-interrupt-boundary.md)
  cobre Neons e Burner até os recortes 918 e 798. Em Slope Jumps,
  `ff3571d62` e `166e8cd53` cobrem a última entrada. Conferidos
  43.168 bytes de jogador e mundo, 3.976 tempos, 8.212 bytes em três
  trajetórias da Strike Chain e 568 valores do checkpoint. Em `231d3f1d6` os 569
  quadros coincidem em OAM, VRAM, CGRAM, rolagem, brilho e RGB24. A CPU e
  o teste em C# concordam na ordem de 4.186 registros. O resultado usa
  as rotinas projetadas. No motor independente, os dois diagnósticos
  de ordem juntos dão 3.106 pares iguais, zero divergentes e três
  indeterminados em Slope Jumps. Em Neons há 59 diferenças na
  comparação geral e mais 43 entre os pares esclarecidos pela CPU.
  Em Burner são zero e 72, respectivamente. Veja o
  [fechamento](engine-followup-2026-12-31.md#fechamento-para-pausa-em-0101).
* **X2, CF-0.** A pendência de uma visita citada no roteiro de 29/12
  agora tem [medição das duas entradas](x2-mechaniloid.md#the-transfer-boundary).
  O segundo recurso termina uma visita depois no retorno, com admissão
  em +47 em vez de +46. O [relógio do carregamento](x2-mechaniloid-clock.md)
  e a [espera da porta de controle](x2-mechaniloid-ports.md) em `704382e5e`
  cobrem o trecho isolado. Faltam a trajetória anterior a `$07:934F`, as
  respostas do receptor a partir da temporização, a integração na partida
  comum e a confirmação visual. Preserve a saída e o teleporte já cobertos.
* **P02, X3.** [Movimento e efeitos de Frost Shield](p02-x3-live-player.md)
  em `a39779762`. Os [serviços adicionais](p02-x3-live-actors.md)
  em `26dc635fc` cobrem 830 visitas e 1.094.640 ciclos. O trecho em
  733 acrescenta 7.174 ciclos. A reprodução independente ainda avança
  em 734 e produz 235/82 em vez de 234/81 para lógica e tarefa.
  X adianta 376/256 pixel e a câmera dois pixels. Em `9bf7b696f` mais
  950 chamadas cobrem 1.037.176 ciclos nos arcos, nos marcadores, no
  Crablaster e na criação dos fragmentos. O teste auxiliar ainda usa
  entradas de espera, preparação e recuperação. Verifique os 870.718
  ciclos restantes até 663 e o ponto de interrupção, sem atraso fixo.
  As 5.515 entradas de Frost Shield foram repetidas nos dois modos
  do emulador e os 19 testes de origem, retomada e fim passaram.
* **P03, X1.** O [replay de Penguin](x1-port-replay.md) e as transições
  286 e 527 são controles. Continuar com Ride Armor, projéteis, efeitos
  e entidades invisíveis no percurso maior. As três teorias de X1 sem
  dados estão listadas no [lote das 20h45](engine-followup-2026-12-31.md#lote-de-20h45-utc).
* **P04, trilogia.** [Fila por gravação](movie-followup.md). Em X3,
  `6bee67060` corrige a [ordem de Tornado Fang](p04-x3-wall-order.md).
  Em [Catfish](p04-x3-catfish-buster-order.md), `141fdb691` registra
  542 inversões entre 10.701 pares. A primeira em t319 envolve
  `$10D8` e `$1118`. A divergência de lógica continua em t538.
  Verifique `NativeX3Buster.cs`, `PlayerArmBuster.cs`,
  `X3WeaponImpact.cs` e `movie_scene_actors_x3.py`. Preserve o nome
  serializado do indicador `ZeroFollowup` e cubra o tiro médio de X,
  a segunda reserva, os impactos e B447. Use t833 como controle.
* **B227, B379 e B397.** [Roteiro do Windows](windows-evidence-2026-12-31.md).
  Faltam as medições Direct3D 9 na máquina afetada e o manifesto e a
  faixa do comando `$22` nessa instalação. Em áudio, resultados com
  saída muda validam pedidos, bancos e sincronização lógica. A comparação
  opcional de RGB24 e PCM16 continua sem um par real completo.

## Ambiente, execução e entrega

Leia o [guia de ambiente](../../development/cloud-resume.md) para localizar
os dados e o [guia de testes](../../development/regression-testing.md).
Confirme .NET 9, Python, PowerShell e os bancos locais. O ensaio desta tarefa
usou SDK 9.0.321 e Python 3.14 para `compression.zstd`. Confirme as variáveis
`XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2`, `XSHARP_TEST_ROM_X3`,
`XSHARP_TEST_MOVIES` e as variáveis específicas de cada nota. Para P01
confira `EMUHAWK`, `XSHARP_TEST_CX4` e o diretório privado de saída
`XSHARP_TEST_X2_SLOPE_VIDEO`. Para P02 confira `XSHARP_TEST_X3_CAPTURES`
e `XSHARP_TEST_X3_CLOCK`. P04 reutiliza as capturas de X3. Use os recursos
autorizados já presentes na conta de destino. O Git não transfere ROMs,
BK2, estados, capturas, instalações de emulador ou pacotes privados.
Registre qualquer teste ignorado e o insumo ausente.

```sh
# Na raiz do XSharp, depois de configurar as dependências e os dados locais
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
export XSHARP_MAC_ROOM_DOTNET="$(command -v dotnet)"
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~DopplerSigmaRetryTests|FullyQualifiedName~SigmaHistory|FullyQualifiedName~X3MacRoomTests|FullyQualifiedName~X3IntroCourseTests|FullyQualifiedName~MaohStageTests'
(cd tools/parity && python -B -m unittest -v test_x3_sigma_retry_messages test_x3_boss_introductions test_x3_intro_return test_x3_mac_room test_x3_maoh_floor)
python -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio
```

Use `tools/bizhawk/background_process.py` em ambiente isolado para novas
medições necessárias. X1 usa Snes9x, X2 e X3 usam BSNES. Para vídeo, mantenha
100%, som mudo, sem avanço rápido nem descarte de quadros. Compare quadro
a quadro a sequência normal e a pausada com os domínios de memória disponíveis.
Antes de publicar, rode os testes focais e vizinhos e confira
`git diff --cached --check`. Para sincronizar, rode o comando do espelho com
`--apply` em uma árvore limpa após o commit do XSharp, revise o diff e repita
sem a opção. O espelho vive em `docs/research/xsharp` no HunterBaseStudio.
