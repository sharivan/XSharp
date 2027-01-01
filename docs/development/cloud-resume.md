# Retomar o desenvolvimento no Codex Cloud

**Comece pela [retomada atualizada da meta](../parity/cloud-reviews/RETOMADA.md).**
Use as seções datadas abaixo como histórico e guia do ambiente.

Este roteiro acompanha o [balanço de 27 de dezembro de 2026](goal-status-2026-12-27.md).
O Git leva o código e a documentação para a nuvem. A meta local,
as mensagens do chat, o emulador, a pasta de gravações e as variáveis desta
máquina exigem tratamento separado. O [balanço da pesquisa](../parity/cloud-reviews/research-handoff.md)
é o ponto de partida da engenharia reversa. A fila de **implementação da
engine** está no balanço de desenvolvimento.

Consulte também o [registro dos relatos e das verificações de 27/12](../parity/cloud-reviews/field-reports-2026-12-27.md).
Ele reúne os casos adicionais informados durante a implementação, as rotas
para reproduzi-los e as verificações que ainda dependem do Windows.

## Ponto de retomada de 29 de dezembro de 2026

A entrega de 27/12 é histórica. Na troca de conta ou de workspace, use as
pontas publicadas mais recentes de `master` dos **dois** projetos. Um ambiente
salvo pode abrir uma revisão anterior. Confira os dois hashes mínimos da
mensagem de entrega com os comandos da próxima seção. Preserve qualquer
trabalho local e os arquivos da pesquisa paralela.

A [fila de relatos](../parity/cloud-reviews/field-reports-2026-12-27.md)
contém os identificadores de cada pedido e o alcance dos testes. Um item
`Covered` pode precisar de conferência visual. Ao retomar, priorize os
pontos abaixo.

1. **X2, P01**. Leia o [retorno da interrupção de Morph Moth](../parity/x2-moth-interrupt-boundary.md).
   No ensaio, as 18 observações de X até 492 coincidem, mas o retorno ainda
   chega ao HUD entre 4.404 e 6.578 ciclos cedo demais. Investigue a fase
   do relógio e a continuação na coluna `$19`. Preserve os controles de 479,
   483, 484 e 490. A vida extra da coluna `$1A` aparece depois desse limite.
2. **X3, P02**. Consulte o [relatório de Frost Shield](../parity/x3-frost-shield-boundary.md).
   No 733 ainda sobram de 14.548 a 17.200 ciclos no ensaio. Confira a fase
   inicial, atores sem identificação, transferências e os retornos após 734.
3. **X1, P03 e trilogia, P04**. Mantenha a regressão do fim de Penguin,
   incluindo 286 e 527. O [percurso maior](../parity/cloud-reviews/x1-port-replay.md)
   ainda exige conferência da Ride Armor, projéteis e efeitos. Use a
   [fila de gravações](../parity/cloud-reviews/movie-followup.md) para as
   outras cenas. No levantamento inicial, 18 de 38 gravações iniciadas por
   estado salvo coincidiram nos seis campos. As 39 seguem sem certificação
   de cena completa, incluindo a que começa pelo reset.
4. **Relatos de campo**. Prossiga nos itens `Testing`, `Partial` e na
   validação contínua de B128. Em [CF-0](../parity/cloud-reviews/x2-mechaniloid.md)
   o ensaio de duas entradas cobre a ordem do braço, a queda das peças e a
   saída. Na segunda entrada a transferência levou uma visita a mais. Ainda
   faltam o diagnóstico dessa diferença e a confirmação do vídeo no Windows.
   Confira também Violen em Release, lava e pilares de Stag e as portas de X3.

Em qualquer análise no BizHawk use o [modo mais rápido que preserva as
medições](../parity/cloud-reviews/bizhawk-capture-speed.md). As verificações
visuais usam som desligado, 100% de velocidade, renderização ativa, sem
salto de quadros e imagem de 256 × 224. Compare plano gráfico e ordem no
mesmo plano, inclusive no caso de sobreposição parcial. Consulte
[regressões](regression-testing.md) para as variáveis de entrada privadas.
O firmware CX4, as ROMs, os BK2, os estados e os diretórios de capturas
ficam fora do Git. Verifique primeiro a instalação ativa e seus caminhos.
O CX4 esperado em X2 e X3 tem 3.072 bytes e SHA-1
`a002f4efba42775a31185d443f3ed1790b0e949a`.

## 1. Escolha uma cópia atual

1. No [aplicativo ou na web](https://learn.chatgpt.com/docs/cloud), entre no
   workspace que tem acesso à organização ou conta GitHub `sharivan` e crie uma
   conversa. Em **Work in > Cloud**, selecione o ambiente publicado
   **XSharp - Reverse Engineering** se ele estiver disponível. Selecione
   `master` para os dois repositórios quando o seletor permitir. Na consulta
   de 27/12 o ambiente expunha as pastas irmãs `XSharp` e `HunterBaseStudio`.
   A configuração salva apontava para `62966228` e `e438a835`. Ambas antecedem
   as mudanças deste balanço.
2. Se o ambiente estiver em outro workspace, selecione esse workspace ou use
   um ambiente que tenha acesso aos dois repositórios. No ambiente padrão,
   se disponível, peça ao Codex que faça checkout de `sharivan/XSharp` e
   `sharivan/HunterBaseStudio` pela integração GitHub. O acesso a um projeto
   privado depende da permissão da conta e da integração. Preserve as
   configurações de rede existentes. Não cole tokens no prompt nem no Git.
3. Confira os **dois** hashes publicados junto com este balanço. Se o ambiente
   iniciar numa cópia antiga, peça ao agente que verifique o estado antes de
   tocar nos arquivos. O exemplo abaixo roda em Bash, no diretório pai das
   duas pastas. Preencha as duas variáveis com os hashes da mensagem de
   entrega. Ele aceita revisões posteriores que já contenham a entrega.

```bash
export XSHARP_BASE='<hash publicado do XSharp>'
export STUDIO_BASE='<hash publicado do HunterBaseStudio>'

check_base() (
  set -eu
  cd "$1"
  git status -sb
  test -z "$(git status --porcelain)"
  git fetch --no-tags origin refs/heads/master:refs/remotes/origin/master
  git merge-base --is-ancestor "$2" refs/remotes/origin/master
  git merge-base --is-ancestor HEAD refs/remotes/origin/master
  git log -1 --format='%h %s' refs/remotes/origin/master
)

check_base XSharp "$XSHARP_BASE" &&
check_base HunterBaseStudio "$STUDIO_BASE"
```

Se faltar histórico num clone raso, expanda o histórico da branch antes de
verificar a ancestralidade. Se não houver `origin` utilizável, solicite um
checkout novo no SHA publicado pelo seletor ou pela integração do ambiente.
Se houver trabalho local, commits divergentes ou falha de acesso, preserve
a cópia e esclareça a diferença antes de prosseguir. Uma falha na consulta
não autoriza descarte, reset, rebase ou push forçado.

Com as duas referências confirmadas e as pastas limpas, use uma branch nova
baseada no `master` remoto. O exemplo cria branches de trabalho locais. Se
já existirem, verifique a origem e o conteúdo antes de reutilizá-las.
Mantenha `research/snes-trilogy-native-routines` para as descobertas da
pesquisa paralela. Mantenha a implementação separada para evitar colisões.

```bash
git -C XSharp switch --no-track -c fix/x2-moth-interrupt-boundary origin/master
git -C HunterBaseStudio switch --no-track -c docs/x2-moth-interrupt-boundary origin/master
git -C XSharp merge-base --is-ancestor "$XSHARP_BASE" HEAD
git -C HunterBaseStudio merge-base --is-ancestor "$STUDIO_BASE" HEAD
git -C XSharp log -1 --format='%H %s'
git -C HunterBaseStudio log -1 --format='%H %s'
```

Se o provedor já criou uma branch nova no mesmo ponto, use-a. Se a origem
for um checkout exato sem remoto, crie a branch no `HEAD` conferido.
Leia `AGENTS.md` e os arquivos de instruções dos subdiretórios que alterar.

## 2. Confira as dependências e execute o primeiro teste

Confirme que `git --version` e `python3 --version` respondem no ambiente.
Entre na raiz de `XSharp`. Os comandos Python abaixo usam arquivos do
repositório. Podem rodar sem abrir o emulador e sem imagens de ROM.
A verificação do Studio espera o repositório irmão com `.git` e
`HunterBaseStudio.sln`. Ajuste o caminho se o ambiente montar as pastas em
outro local. No Windows, use `python` se o executável `python3` não existir.

```bash
cd XSharp
export XSHARP_MUTE_AUDIO=1
python3 --version
python3 -B tools/parity/native_research_handoff.py
python3 -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio
(
  cd tools/parity
  python3 -B -m unittest -v \
    test_compare_movie_scene test_movie_timelines test_check_x1_movie_progress \
    test_movie_actor_pools test_movie_timeline_actors test_run_movie_scene \
    test_summarize_movie_scene test_movie_scene_actors test_movie_scene_actors_x1 \
    test_movie_scene_actors_x2 test_movie_scene_actors_x3 test_movie_scene_armor_x2 \
    test_movie_scene_controller_x3 test_movie_scene_carrier_wait_x1 \
    test_movie_scene_actors_x1_snowball test_movie_world_state \
    test_movie_scene_pose_x1_victory test_x3_nmi_context
)
```

No Debian local com Python 3.13, os 18 módulos encontraram 211 testes.
Sem as variáveis de capturas privadas, 206 passaram e cinco foram ignorados.
O teste de lançamento usa respostas simuladas. O processo gráfico real
continua sendo verificado no Windows. Registre as contagens de aprovados,
falhos e ignorados em separado. A conferência de pesquisa reconstitui o
índice a partir das fichas presentes. Para validar novamente os bytes e
executar os testes de CPU, use as revisões privadas indicadas no balanço
da pesquisa.

Os projetos de teste da engine e de edição usam `net9.0`. Verifique um SDK
compatível com `global.json`, o runtime .NET 9, os pacotes restaurados e o
acesso aos recursos antes de interpretar falhas de compilação. A interface
WinForms, o programa `XSharp.LevelSmoke` para Windows, os backends de vídeo
e os testes de hardware têm pré-requisitos adicionais.

```bash
dotnet --list-sdks
dotnet --list-runtimes
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release \
  --filter 'FullyQualifiedName~X2CameraColumnInterruptTests|FullyQualifiedName~X2TaskYieldInterruptTests|FullyQualifiedName~X2SpriteHudTests|FullyQualifiedName~X2SpriteTriggerTests'
```

No Windows, esse filtro passou em 107 testes na entrega. Selecione a mesma
revisão ao conferir a contagem. Caso o ambiente só tenha Python, prossiga
com as verificações independentes e registre a compilação .NET pendente.
Revise as condições de cada teste. Uma dependência faltante deve constar no
relatório de execução. Mantenha a validação por capturas privadas separada
dos testes de dados sintéticos. Não produza ROMs, músicas, imagens ou
respostas de referência substitutas para fazer o teste passar.

## 3. Dê uma meta verificável à nova conversa

Se o comando [`/goal`](https://learn.chatgpt.com/docs/use-cases/follow-goals)
aparecer no seletor de comandos da nova conversa, use-o antes do objetivo
abaixo. Se estiver indisponível, envie o texto como tarefa normal e divida
as próximas etapas por resultado. O comando `/goal resume` diz respeito à
meta da própria conversa. Não use esse comando no chat local enquanto quiser
mantê-lo pausado.

```text
Continue a implementação do XSharp de onde parou o balanço de 27/12/2026.
Leia AGENTS.md, docs/development/goal-status-2026-12-27.md,
docs/development/cloud-resume.md e docs/parity/cloud-reviews/research-handoff.md.
Antes de alterar qualquer arquivo, confirme que HEAD em cada projeto contém
o respectivo commit de entrega. Registre as duas revisões.
Trabalhe em uma branch própria da engine, sem interferir na branch de pesquisa.

Na primeira entrega, investigue a divergência no quadro 484 de Moth com
Neon no X2. Compare também os quadros ao redor e o controle em 479. Verifique os caminhos de pausa, cópia das partes da
armadura, trabalho da câmera e retorno da tarefa. Reproduza uma falha com
um teste antes de mudar a lógica. Exija controles negativos e os limites
imediatamente vizinhos. Não use quadros, nomes das gravações, trajetórias
ou pausas gravadas para decidir o comportamento do jogo. Preserve o X1 e o X3.
Se faltarem os arquivos privados, verifique os testes sintéticos e o código
documentado, deixe explícita a prova que falta e não declare paridade.
Entregue o diagnóstico, as alterações sustentadas por evidência, os testes
e as pendências por jogo. Preserve a mídia existente e não publique ROMs,
filmes, capturas, dumps ou credenciais. Não faça push sem autorização nova.
```

A sequência sugerida depois dessa entrega é o retorno da tarefa do X3,
a temporização de Penguin e os demais desvios da tabela por gravação.
O usuário pode alterar essa ordem. Subagentes podem trabalhar em análises
independentes nos limites da sessão. Coordene a integração para evitar
edições simultâneas da mesma rotina ou mudanças no executável em medição.

## 4. Separe os dados privados e a prova local

- Consulte o [guia de regressões](regression-testing.md) e os
  [contratos dos dados de teste](runtime-fixture-contracts.md). Não há
  compartilhamento de caminhos Windows pelo Git. Não trate uma variável
  que aponta para uma pasta inexistente como evidência.
- Se os arquivos privados já estiverem disponíveis em ambiente autorizado,
  configure `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` e `XSHARP_TEST_ROM_X3`
  e confira as revisões. Para analisar as gravações, mantenha os BK2,
  os registros de WRAM, os pacotes de fase e o resultado bruto da execução
  juntos na máquina que fará a conferência. Nunca os adicione a um commit.
- Em Windows, mantenha `XSHARP_MUTE_AUDIO=1` durante todos os testes.
  Para análises novas, consulte os registros locais antes de abrir o
  BizHawk. Use o iniciador do repositório em segundo plano. Para imagem,
  mantenha 100% sem avanço rápido ou use avanço de quadro previamente
  validado para o núcleo. Preserve o núcleo gravado para reproduzir estados
  que não sejam intercambiáveis. Use Snes9x em medições novas de X1 e
  BSNES em X2/X3.
- O [relatório por gravação](../parity/handoff-2026-12-27/movies.md)
  descreve o procedimento de repetição, os primeiros desvios e os campos
  protegidos. Só inclua uma gravação em `docs/parity/verified-movies.json`
  se todos os estados forem comprovados em todos os quadros, inclusive
  atores ocultos, estados lógicos, câmera e apresentação.

## 5. Mantenha os projetos em sincronia

Faça commits locais apenas dos arquivos validados, com autoria e trailers
conforme `AGENTS.md`. O XSharp usa mensagens em inglês e o Studio, em
português. Antes de publicar uma descoberta no Studio, confira a lista
de alterações dos dois projetos. O script usa apenas caminhos rastreados
pelo Git. Prepare as novas fontes de pesquisa no XSharp antes de
sincronizar. O terceiro comando abaixo deve indicar zero atualizações.

```bash
git -C ../HunterBaseStudio status --short
python3 -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio --apply
python3 -B tools/parity/sync_studio_research.py --studio ../HunterBaseStudio
git diff --cached --check
git -C ../HunterBaseStudio diff --check
```

Não sobrescreva arquivos editados no Studio. Se o script detectar uma
diferença independente, compare e resolva o conflito antes de executar
`--apply` de novo. Depois de preparar os arquivos do Studio, rode também
`git -C ../HunterBaseStudio diff --cached --check`. O espelho é documental.
O aplicativo Studio precisa de validação própria quando seu código muda.

Se houver trabalho paralelo em `research/snes-trilogy-native-routines`,
compare o histórico remoto a cada 30 minutos enquanto estiver executando a
meta. Verifique a ancestralidade, as mudanças locais e os riscos de conflito
antes de integrar. Use os registros compartilhados em `docs/parity/cloud-reviews`.
Um commit na cópia em nuvem só fica disponível para os outros computadores
quando for entregue. Combine a publicação com o usuário antes de encerrar
ou descartar o ambiente.
