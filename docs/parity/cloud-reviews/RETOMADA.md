# Retomada da meta Cloud de XSharp e HunterBaseStudio

**Leia primeiro ao reabrir a tarefa.** Ponto de controle de 31/12/2026, 19h45 UTC.
O trabalho continua em português do Brasil. O objetivo é corrigir os relatos de
jogo e medir a paridade de X1, X2 e X3 no motor. HunterBaseStudio guarda o
espelho da pesquisa. Esta página e as notas vinculadas substituem a necessidade
do ZIP de transferência e do histórico da conversa anterior.

## Primeiros minutos em uma tarefa Cloud já existente

1. Leia as instruções locais, confira `git status -sb`, `git worktree list`
   e `git log -1 --oneline` nos dois repositórios. A árvore reaberta pode ser
   anterior à entrega. Preserve trabalho local e compare as pontas antes de editar.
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
arquivo e os descendentes da revisão indicada.

| Repositório | Base publicada e conferida às 19h15 UTC | Pesquisa integrada |
| --- | --- | --- |
| sharivan/XSharp | `6bba5d1ac7e528487c4f53fdc3ece2e42e2dda36` | `48c3ccee3c9930a4e5516ff25517f872dda4bd28` |
| sharivan/HunterBaseStudio | `7d3f7c6164d289c76495e6cb639fa66ffaa6d7c7` | `d8e13b20c2e3b041c3c80d6d22fd4c2d2d2753d4` |

`master` e `parity/trilogy-dec29-followup` são as duas pontas de entrega.
`research/snes-trilogy-native-routines` é a pesquisa independente nos dois projetos.
Confira [pedidos](engine-feedback.md) e [respostas](engine-replies.md) ao
integrar pesquisa. A consulta ENG-20261231-01 já teve resposta.
A frequência solicitada para commits, merges e pushes pendentes passou a
**15 minutos** em 31/12 às 19h41 UTC. Nesta sessão os marcos são os minutos
00, 15, 30 e 45 no segundo 12. Respeite as autorizações da tarefa em curso.
Confira autores, testes, diferenças e os seis hashes remotos. Nunca force o envio.

## Primeira tarefa

Verifique primeiro se os dois trabalhos abaixo já passaram nos lotes posteriores
a `a39779762`. Nesta revisão os casos foram reproduzidos e os ajustes estavam
em validação. Os sinais de falha permitem retomar mesmo se a ocasião de envio
seguinte não tiver ocorrido.

* **B429, seletor de fases.** `XSharpDemo/Program.cs` usa `LevelTestGameManager`
  no sandbox. O histórico que funciona na campanha é ignorado ali. Em
  `DopplerSigmaRetryTests`, carregue `LoadX3(13, 0, levelTest: true)` nos
  dois modos de slots. A segunda entrada mostrou indevidamente a janela
  `$32`, mesmo com duas vidas. Compartilhe os dois indicadores por sessão
  em `GameManager.cs` e consulte-os na abertura de `DopplerSigma.cs`.
  O sandbox conserva as vidas e limpa o histórico após vitória ou troca de
  fase. A campanha limpa ao morrer sem reservas. Conserve os pedidos do BK2
  importado e a fala de saída. Consulte [o ensaio da CPU](b429-sigma-retry-messages.md).
* **B361, B451 e B452, travessia contínua da Intro de X3.** A partir do voo
  ou do checkpoint 1 use só comandos para enfrentar Mac, destruir o suporte
  (5 → 2 → 0), devolver X com 16 HP, atravessar a porta, esperar a caminhada
  e a subida de Maoh, vencê-lo e observar a próxima carga. Os pilotos
  experimentais atingiram a saída em quatro trajetos sem definir posição,
  vida, dano, câmera ou semente. O teste de câmera falhou na rota desde o
  voo com slots dinâmicos. O limite já era 6144 e a câmera lógica estava
  em 6144, mas `WorldCameraLeftTop.X` ficou em 6147 e Mac nasceu em 6323,
  em vez de 6320. Um impacto horizontal de três pixels já tinha acabado.
  Examine a amostragem pendente do quadro anterior em
  `BaseEngine.AdvanceEntityControllers` sem renderização. A referência
  [da sala](b361-mac-room.md) chega a 6144 na visita 176. Preserve o caso
  X1 e compare com desenho ligado. Use `X3IntroCourseTests` se já estiver
  integrado, além dos testes isolados das duas salas.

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
  `ff3571d62` incorpora Garakuta e as reservas de paleta até t388.
  A próxima verificação é o checkpoint e a Strike Chain, seguida da
  comparação de VRAM, CGRAM, OAM e vídeo em duas passagens.
* **P02, X3.** [Movimento e efeitos de Frost Shield](p02-x3-live-player.md)
  integrados até `a39779762`. A pausa da referência ocorre em 733.
  A execução independente ainda avança indevidamente em 734. Comece
  pelas rotinas e custos pendentes entre 664 e 733. Preserve a ordem,
  os efeitos e os comandos de paleta já verificados.
* **P03, X1.** O [replay de Penguin](x1-port-replay.md) e as transições
  286 e 527 são controles. Continuar com Ride Armor, projéteis, efeitos
  e entidades invisíveis no percurso maior.
* **P04, trilogia.** [Fila por gravação](movie-followup.md). Em X3,
  continuar a ordem de envio em Catfish e Tornado Fang. O diagnóstico
  de Catfish isola o primeiro empate em t319, antes da divergência de
  lógica em t538. Conferir o tiro médio, a segunda reserva e impactos.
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
`XSHARP_TEST_MOVIES` e as variáveis específicas de cada nota. Use os recursos
autorizados já presentes na conta de destino. O Git não transfere ROMs,
BK2, estados, capturas, instalações de emulador ou pacotes privados.
Registre qualquer teste ignorado e o insumo ausente.

```sh
# Na raiz do XSharp, depois de configurar as dependências e os dados locais
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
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
