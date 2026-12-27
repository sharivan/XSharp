# XSharp e HunterBaseStudio em 27 de dezembro de 2026

Este balanço atualiza o [registro de 24/12](goal-status-2026-12-24.md)
e separa a engenharia reversa, o comportamento implementado e o que os
testes já demonstram. As mensagens dos commits e as revisões de cada
projeto estão no [histórico desta entrega](../parity/handoff-2026-12-27/history.csv).
O [guia de retomada no Cloud](cloud-resume.md) permite retomar sem o
arquivo local que continha a meta.

## Como retomar

1. Confira as duas revisões entregues e execute as verificações sem ROM do
   guia. Leia o [relatório das 39 gravações](../parity/handoff-2026-12-27/movies.md)
   antes de escolher um teste. A tabela indica onde cada primeira falha
   apareceu e onde falta observação.
2. Comece pelo custo da preparação dos sprites em Moth, depois pelo retorno
   da tarefa em Frost Shield. Há medições específicas e controles negativos
   abaixo. Uma correção deve resultar da rotina original e continuar válida
   fora da gravação usada para encontrá-la.
3. Retome os outros desvios por jogo, a comprovação dos atores e os itens
   de conteúdo abertos. Valide o comportamento próximo da falha, os demais
   perfis afetados e os casos que já têm regressão automatizada.
4. O XSharp mantém a engine e os testes. O HunterBaseStudio recebe cópias
   verificadas da documentação, dos relatórios textuais e de catálogos por
   jogo. Rode o sincronizador nas duas modalidades depois de revisar
   alterações rastreadas. O desenvolvimento da interface do Studio e a
   integração de ferramentas que só existem no XSharp exigem trabalho próprio.

## O que os números medem

| Área | Resultado | Limite |
| --- | --- | --- |
| Filmes | 38 inícios com estado salvo, 75.425 estados comparados de 83.026 possíveis | O filme de X2 iniciado ao ligar o console tem 7.600 entradas e exige 7.601 estados com o inicial. |
| X e câmera | 18 filmes com os seis campos iguais em toda a execução | Identidade da família de ação, imagem e tempo da imagem somam-se à posição, velocidade e câmera. Ainda faltam outras variáveis. |
| Mundo | 38 filmes, 571 séries de campos, 974.045 comparações exigidas | A seleção depende da gravação. Uma medição ausente invalida a série correspondente. |
| Certificação de cena | 0 de 39 no [registro de paridade](../parity/verified-movies.json) | Cada posição, estado, ator visível, oculto e lógico, câmera, animação e demais estados devem coincidir desde a amostra zero. |
| Armas de Mavericks selecionáveis | X1 4/8, X2 5/8, X3 8/8 | 17 armas registradas. A lista inclui implementação em progresso. |
| Chefes | 24 Mavericks e seis oponentes adicionais no balanço de encontros integrados | Formas, subchefes, revanches e controladores parciais merecem conferência individual. |
| Fases | 51 escolhas do Sandbox, 40 pacotes e 41 fluxos de eventos | Variantes usam os pacotes existentes e a progressão do jogador. |
| Eventos de tipo 2 | 43 de 60 IDs com rota direta, em 1.574 de 1.619 colocações | Os outros 17 IDs são 3 compartilhados, 2 parciais e 12 abertos. Uma rota pode ainda ter efeitos adicionais a revisar. |

A [pesquisa na branch compartilhada](../parity/cloud-reviews/research-handoff.md)
registra 1.766 fichas de rotinas nas revisões USA. A união das regiões
documentadas alcança 94,555% dos bytes de X1, 94,215% de X2 e 92,504% de X3.
A documentação cobre código, tabelas, ponteiros e dados ainda sem explicação
completa. O catálogo distingue observação, ensaio de CPU e interpretação.
A [auditoria das faixas](../reverse-engineering-coverage.md) registra
duplicações e lacunas. Usar esses percentuais como progresso da gameplay
ou somá-los aos testes de filmes distorceria o resultado.

## Funcionalidades da meta original que já têm suporte

| Frente | O que existe no código | Como verificar na retomada |
| --- | --- | --- |
| Armaduras | O perfil aceita peças de jogos diferentes, o estado `enhanced` de X3 e remoção por `none`. O pacote `x1-strict` requer as botas de X1. As cápsulas azuis e rosas concedem tipos diferentes de melhoria. | Compare uma partida limpa da demo, uma partida do Sandbox com peças misturadas e o mesmo jogador após F8, morte e restauração. Veja [comandos e variáveis](player-armors.md). |
| Inicialização | As configurações de jogador graváveis aceitam `XSHARP_CVAR_<NOME_EM_MAIÚSCULAS>`. Há atalhos como `XSHARP_ARMOR_LEGS`. A seleção de armas aceita `XSHARP_WEAPONS` e `XSHARP_WEAPON`. | Verifique o valor pelo console antes e depois de trocar de mapa. A disponibilidade do equipamento, o perfil e o estado de uma campanha são conceitos distintos. |
| Eventos por proximidade | O [CameraEventSpawner](../levels/entity-proximity-activation.md) considera a região que entrou na câmera. A saída de cena e o retorno após destruição são decisões independentes. | Compare a cápsula de Penguin, as restrições laterais de Gun Volt e a remoção de Aclanda por distância e por destruição. Confira a reserva no quadro anterior à criação. |
| Lógica e scripts | O [sistema de entradas e saídas](../entity-io-runtime.md) inclui temporização, seleção, conexões por nome, sinais de portas e diálogos. O [pacote de Penguin](../scripting.md) inclui o arquivo Lua, o alias e a entidade `logic_script`. | Verifique a ligação ao carregar, a execução pela entidade, a restauração do estado e o isolamento de conexões inválidas. Mantenha juntos o manifesto, as entidades e os arquivos referenciados. |
| Limites e alterações de mapa | Os [gatilhos espaciais](../levels/native-spatial-triggers.md) incluem limites de câmera e linhas que alteram propriedades dinâmicas. Os [tratadores nativos](../levels/native-event-handlers.md) registram efeitos específicos da fase. | Compare ambos os sentidos, entrada pelo checkpoint e percurso normal. Confira a ordem de criação e as vagas realmente disponíveis quando vários eventos entram no mesmo quadro. |
| Animação e efeitos | A paleta pode ser governada por `env_palette_animation`. Em Gator o importador configura uma entidade `env_background_scroll` para o deslocamento e outra `env_shake` para a vibração. | Confira o deslocamento do fundo e a câmera de forma independente. As 7.396 posições da câmera medidas no filme não atestam os pixels de cada camada. |
| Extração | O programa `tools/levels/regenerate_levels.py` possui saída binária, saída de edição `.xproject` e modo de conferência `--check`. | Execute o modo de conferência com os dados locais autorizados. Investigue a causa de divergências no importador e nos complementos da fase antes de substituir projetos editados. |
| Pacote de áudio | A [distribuição em MP3](../native-music-distribution.md) usa uma introdução e o ciclo declarado. A demo seleciona as quatro faixas de fase e encontro de Penguin, além do tema da cápsula e dos efeitos necessários. | Verifique os manifestos, os limites de repetição e a lista de publicação. O funcionamento da compilação com áudio mudo não avalia a transição audível no fim da música. |

O histórico preserva a integração de `feature/player-armors`. Na próxima
etapa, tome como base o `master` publicado, que contém as integrações mais
recentes. Abrir uma branch antiga diretamente pode deixar de fora as
correções posteriores. O histórico inclui alterações de vários autores.
A data de integração pode ser posterior à data original do commit.

## Entregas acumuladas desde o balanço anterior

### Veículos, comandos e equipamentos

- A [Rabbit de X2](../parity/x2-rabbit-ride-armor.md) passa por estado vazio,
  controle pelo Rideroid G, entrada e saída de X, marcha, salto, dash, socos,
  carga, dano e destruição. A ordem dos ocupantes decide as colisões do
  punho e da buster. A checagem de chão cobre o centro e os apoios. Há
  testes em dois pacotes de fase e contatos sintéticos. Continuam abertos
  os degraus em declive, disparos concorrentes e reações de alvos especiais.
- Em X3 o piloto e o chassi possuem poses e paletas próprias. Os testes
  incluem Chimera, Kangaroo, Hawk e Frog, espelhamento, peças misturadas,
  ataque e pisca. No salto para fora no ar, X e veículo seguem trajetórias
  independentes. Soltar o salto e manter uma direção pode afetar o primeiro
  passo. O veículo cai e reabre no contato com o piso. Conferir todas as
  poses, paredes, água, danos e condições de saída em reprodução contínua.
- O [Neon Release](../parity/x2-neon-dash-release.md) considera os dois
  toques no direcional, botão, controles remapeados e transições do dash.
  As janelas analisadas incluem Moth 428 e Catfish 380 e as emissões
  correspondentes em 436 e 388. Um dash posterior precisa ser independente.
  A correção de X3 separa o gesto do braço em queda da pose comum de tiro.
  Em Catfish, amostra 552, o teste exige a imagem 27 com três ciclos,
  sem reutilizar a 36. Verificar os casos de Press, dano, cancelamento por
  troca de arma e Saber Neon em cada sentido.
- Os perfis preservam combinações de armadura, cápsulas e chips,
  equipamentos, disparos armazenados e o estado da carga. A paleta
  apresentada e a próxima solicitação de cor são medidas separadamente.
  Conservar os perfis estritos de X1 na demo e nas configurações de
  inicialização correspondentes. Uma troca pelo F8 deve preservar o perfil
  escolhido. Ver [armaduras](player-armors.md), [cobertura](armor-parity-coverage.md)
  e [cápsulas e diálogos](configurable-capsules-and-dialogues.md).

### Editor, mapas e animações

- Ícones para entidades lógicas e pontuais, caixa de ferramentas por
  categoria e busca (Ctrl+Alt+X), estrutura do documento (Ctrl+Alt+T),
  navegação de parentesco e lista conjunta em **All Outputs**. A hierarquia
  indica pais inexistentes, ambíguos e ciclos. A navegação preserva
  conexões incompletas e distingue objetos ocultos.
- O filtro de seleção admite modo automático, só tiles e só entidades.
  Cliques repetidos percorrem a pilha sob o ponteiro. Grupos podem ser
  renomeados, movidos e desfeitos de uma vez. A cópia preserva os destinos
  internos tipados. A navegação recalcula o ponto sob o mouse depois do pan.
- O salvamento de vários arquivos detecta alterações concorrentes no
  manifesto e nos recursos. Há testes de interrupção, cópia, cancelamento,
  desfazer e reabertura. O [guia do editor](../levels/editor-guide.md)
  documenta prévia de câmera, pausa e avanço de animações.
- O [importador Tiled](../levels/tiled-map-import.md) abre mapas ortogonais
  TMX, TMJ e JSON, resolve referências relativas dentro da árvore permitida,
  reconhece coleções com IDs esparsos, propriedades, transformações e
  células animadas. Preserva o projeto convertido ao salvar e mover a pasta.
  A exportação de volta ao formato Tiled continua fora da conversão.
  Camadas, formas e deslocamentos incompatíveis exigem revisão dos avisos.
- O [importador Aseprite](aseprite-import.md) aceita ASE, ASEPRITE e
  JSON acompanhado de PNG. Há interface, linha de comando, tags, pivô,
  transparência, ordem e duração, prévia e inserção por `prop_sprite`.
  Camadas de tilemap exigem conversão prévia em camadas de imagem. Conferir
  desvios nas combinações de composição ainda ausentes da suíte.

### Aparência e efeitos nas fases

- Os recortes dos disparos de [Shotgun Ice](../parity/x1-shotgun-ice/) e
  [Chameleon Sting](../parity/x1-chameleon-sting/) passaram a usar as
  fontes identificadas. Os testes de Sting incluem os dois sentidos.
  O guia de revisão exige comparar as imagens da animação com a referência,
  inclusive nas poses de dano, dash, parede e tiro. Não desenhar gráficos
  substitutos nem preencher uma lacuna com o ícone da arma.
- [Hornet](../levels/x3-hornet-first-room.md) tem verificações desde o
  começo com entradas normais e pelo segundo ponto de início. Incluem o
  checkpoint, os blocos quebráveis, a alteração de cores, a câmera e o
  reinício. O teste que posiciona a câmera para medir uma cor é separado
  do teste de acesso com controles.
- A limpeza do quadro em Eagle evita reaproveitar a imagem anterior em
  áreas descobertas. A máscara do Hotarion em Mandrill escurece as camadas
  do mapa e preserva os sprites. Foram revisados os instantes da entrega
  da máscara e da remoção silenciosa do ator.
- A [composição de cores da água](../levels/water-color-math.md) e os
  [contatos](../levels/water-contacts.md) distinguem a superfície lógica,
  o nível mostrado e a posição do jogador. Há provas de recortes,
  transparência e pixels sem fundo. Manter abertas as prioridades de PPU,
  transições verticais, água nas revanches e comparações contínuas.
- A variante e as cores do Head Gunner são resolvidas na criação. A condição
  de Hornet limita-se aos mapas previstos. Para testes, consulte
  `sv_x3_head_gunner` e `XSHARP_X3_HEAD_GUNNER`. Os efeitos
  letais, paletas, pré-explosão e sequência de detonações dos chefes têm
  relógios distintos por perfil. Verificar todos os receptores e formas,
  inclusive as interrupções entre o último acerto e a saída da sala.

### HunterBaseStudio

No intervalo registrado em [history.csv](../parity/handoff-2026-12-27/history.csv),
a diferença entre as revisões do Studio abrange 2.653 arquivos, todos
em `docs`. O Studio recebeu a pesquisa de rotinas, tabelas, endereços,
revisões de entidades e evidências de testes. O processo mantém um
manifesto SHA-256 e verifica se o destino tem edições independentes antes
de substituí-lo. O índice local é `docs/XSHARP_NATIVE_RESEARCH.md`.

O Studio tem uma fila de desenvolvimento própria. O README dele ainda lista
como pendentes a expansão da gravação dos eventos de X1, a edição e escrita
de gráficos e layouts nativos, a importação de sprites e animações nativos,
a cobertura dos formatos de fase de X2 e X3 e a integração do conteúdo de
inimigos. Confira esses limites no código correspondente antes de atuar.
A importação Tiled e Aseprite descrita neste relatório pertence ao XSharp.
A presença do guia no Studio não instala essas ferramentas no aplicativo.

### O que mudou na rodada de encerramento

Desde a publicação de `e442b788` e `f090f4f`, o recorte de código abaixo
acrescentou 89 commits ao XSharp, incluindo oito merges, e três ao
HunterBaseStudio. A medição anterior à rodada usou `2340aa38`. O lote
final usa o executável e os observadores de `d3ac06b8`, integrados a
`master` em `71be14d9`. Os testes de integração rodaram na árvore combinada.
Os testes de gravação foram executados com o conteúdo local e o piloto
montado quando indicado pelo controlador efetivo. A variável bruta da
máquina de estados do jogador pode continuar apontando para uma pose
a pé. Esse campo segue separado em `rawStateFamily`.

- **X1.** O processamento considera o pulso de câmera anterior também
  quando a passagem de efeitos não foi desenhada. A roda e a carroceria do
  Road Attacker devem ficar ocultas juntas no quadro 1017 de TAScar.
  A reserva lógica de 930 ainda contém resíduos do ocupante anterior.
  Medir as coordenadas nesse instante atribuiria dados ao objeto errado.
  Os testes distinguem reserva, criação, invisibilidade e descarte.
- **X1.** Há ajustes na ordem dos contatos do Spiky e do Batton, no
  controle de impacto do disparo semicarregado, nas reservas de poeira,
  no início da passada, recuo, pouso com disparo, pose na parede e
  apresentação da vitória de Penguin. O teste da saída verifica 471
  visitas, de 2676 a 3146. Em 3147 a imagem retida no registro já pode
  estar fora da tela. A cena seguinte de demonstração de arma fica excluída.
- **X2.** A perda do suporte de um Hanged Reploid preserva o disparo
  carregado nas condições revistas. Foram corrigidas reservas de efeito e
  de rolagem, início de caminhada com buster, saída de apoio, direção e
  poses após contato. O relógio distingue interrupções na construção de
  colunas e no retorno ao escalonador. O diagnóstico de inicialização
  separa a entrada física das respostas externas do Cx4.
- **X3.** O comparador identifica a fase do dash, a coleta do coração e
  interrupções com contexto salvo. Os testes verificam descarte de fragmentos
  no limite da câmera, duração de Frost Shield e restauração das ações no ar.
  Um contexto identificado no relatório ainda precisa de uma previsão
  independente para governar a simulação.
- **Ferramentas.** Os validadores conferem filme, cena nativa, versão de
  lançamento e digest de execução. A opção `--with-timelines` reúne mundo
  e jogador numa releitura por filme. Os 60 pedidos de checagem usam 38
  leituras, mantendo separados os resultados dos dois domínios. Os grupos
  de atores têm verificações específicas de vínculos, classes e campos.

## Próximos defeitos reproduzíveis

### X2 em Moth e inicialização do console

1. No caminho com Neon, o trabalho anterior à primeira espera precisa ser
   medido sem ler o atraso da gravação como entrada. Nas amostras 479, 483
   e 490 há braços e pernas ativos, corpo inativo e o mesmo estado básico
   de vida e controle. Somente as duas últimas antecedem esperas. Isso
   fornece um controle negativo para hipóteses baseadas na máscara de armadura.
2. Conferir [a entrada da pausa](../parity/native-code/x2/x2-pause-open.md)
   em `$00:9F3E` e a [preparação](../parity/native-code/x2/x2-service-08b97c.md)
   em `$00:CF80` e `$01:82FA`. Medir o estado visível antes da cópia dos
   seguidores e depois da publicação. Preservar a ordem corpo, pernas e
   braços. Testar inicialização, bit de Start, registros ocultos e limite
   de 64 registros. A nona coluna também precisa do proprietário real em
   `$FA34`. Os totais manuais de 96, 158 e 286 ciclos para os caminhos da
   pausa são hipóteses antes de refresh, HDMA e interrupções.
3. Estender os testes `X2SpriteHudTests`, `X2SpriteTriggerTests`,
   `X2CameraColumnInterruptTests` e `X2TaskYieldInterruptTests`. Revisar
   `$DD18` e a continuação em `$817E`. Conferir também a entrada com Burner
   e os casos de Gator, Sponge e Stag sem introduzir atrasos específicos de
   um filme.
4. `Chop Register Floor Travel With CSG.bk2` começa ao ligar o console.
   A admissão no diagnóstico de `$CE5B` foi estudada até a entrada 21.
   Ainda faltam recursos iniciais, residência de páginas, dados retidos,
   respostas e latência do Cx4 e a sequência autônoma de reset, título e
   entrada em jogo. Um caminho assistido até o comando `$5C` não habilita
   a reprodução. Ver [controle](../parity/x2-bootstrap-control.md) e
   [relógio de partida](../parity/x2-bootstrap-clock.md).

### X3 em Frost Shield e Catfish

Na execução sem assistência de Frost Shield, a posição, a câmera e o
contador de imagem já diferem em 734. A célula muda em 736, a ação em
793 e a velocidade em 795. Investigue primeiro a fronteira entre 733 e
734 e confira também a lacuna do controlador a partir de 350. Os pontos
de retorno descritos a seguir são medições posteriores da referência.

1. A captura de Frost Shield registra a continuação `$00:817F` em 2911
   e 4012, depois de salvar a pilha `$0138`. O estado 827 não autoriza
   inferir o mesmo atraso. Os seis descritores posteriores estão inativos
   nos dois casos principais. Alguns ainda conservam contador residual.
   Testar o byte de estado antes de interpretar o contador.
2. Rastrear a [chamada em `$00:998C`](../parity/native-code/x3/x3-additional-checkpoints-00.md)
   e o [retorno da tarefa](../parity/native-code/x3/x3-boot-scheduler.md).
   Distinguir `$8162`, gravação em `$817D`, continuação `$817F` e limpeza
   em `$812E`. As estimativas manuais de 316 ciclos até a continuação e
   1.596 até a limpeza ainda exigem medição de barramento e interrupção.
3. Em Catfish, na subida para a armadura, o estado 154 antecede esse
   intervalo. O retorno da tarefa sozinho não explica a interrupção.
   Investigar o trabalho depois do Cx4, atualização do HUD, dano e ação do
   braço. Revalidar os quatro trechos de Catfish e os filmes de Tornado
   Fang e Frost Shield. Ver [observações dos filmes](../parity/x23-movies/README.md).

### X1 em Penguin, Kuwanger e Intro

- No final de Penguin, investigar a primeira espera em torno de 286.
  A captura deixa pendente uma peça de Snow Shooter. Os quatro impactos
  estudados cobrem 40 despachos. As imagens do impacto semicarregado
  usam quatro ou seis peças e solicitam 16 tiles com 10, 4 e 2 visitas
  restantes. Essa contagem isolada ainda não prevê a interrupção.
- Conferir as sete gravações de Penguin na ordem pedida, do início à
  caverna, cápsula, saída, Ride Armor, final e luta. Preservar os testes
  de câmera, dano, portas, drops, iglus, efeitos e vitória. Concluir a
  verificação por pixel e ator também nos casos com seis campos iguais.
- Revisar os primeiros desvios de Kuwanger e os sete trechos da Intro.
  Continuam abertos o comportamento completo do Road Attacker, a composição
  e as poses em encontros, o controlador de Vile e o papel de Zero como
  NPC. Conservar o histórico dos encontros já reproduzidos e as reservas
  invisíveis. A validação de um grupo de atores não fecha a fase.

## Demais pendências da meta

| Frente | Trabalho a concluir |
| --- | --- |
| Armas | No X1 faltam Homing Torpedo, Electric Spark, Fire Wave e Storm Tornado. No X2 faltam Silk Shot, Magnet Mine e Sonic Slicer. Revalidar todas as armas de [seleção disponível](../player-weapon-testing.md), incluindo Bubble Splash e as oito de X3. Cobrir cadência, custo, munição, mudanças durante a carga, disparos simultâneos, colisão, reações, arte e áudio. |
| Armaduras e especiais | Conferir paletas, encaixes e poses de dano e air dash nas misturas de peças, demonstrações de cápsula e transições de portas. Revisar gasto por perfil, Hadouken, Shoryuken, Z-Saber e cancelamentos. Manter Giga Crush, Item Tracer e Hyper Charge como habilidades da armadura. |
| Inimigos e objetos | O [índice de 103 revisões](../enemies/native/review/index.md) e o [levantamento de 17 IDs](../objects/implementation-progress.json) têm escopos diferentes. Concluir controladores e projéteis pendentes, revisar entradas por lado, proximidade, vidas únicas, desaparecimento, retorno, danos e drops. Manter controladores genéricos em idle até a revisão específica. |
| Chefes | Seguir o [inventário](../bosses/README.md) e conferir as revanches e fortalezas, em especial Vile, primeira forma de Sigma, salas de X2 e fase 12 de X3. Validar entrada, câmera, padrões, colisões, reação ao dano, efeitos de morte e saída. |
| Fases e eventos | Fechar as rotas do [inventário de tipo 2](../levels/type2-runtime-coverage.md), ações extras de triggers, trocas dinâmicas, limites e splitters de câmera, [portas](../levels/native-boss-doors.md), breakables, [animações de tiles](../levels/native-level-animation.md) e condições das [variantes](../levels/native-stage-variants.md). A implementação precisa sobreviver à reextração do formato binário e do projeto editável. |
| Física | Repetir as provas de rampas, contato com parede, esteiras, piso deslizante, lodo, água, plataformas móveis e carrinhos de Armadillo com entradas contínuas. Confirmar danos frontais, queda, trilho, transição e posição das caixas de coleta. Preservar a regra comum de slopes. Restringir diferenças de perfil à evidência que as justificar. |
| Editor | Estender os testes de projetos grandes, aceleração e invalidação das superfícies, edição de limites, seleção em camadas, paletas, blocos e cenas. Cobrir as formas de importação ainda sem conversão, recuperação de versões antigas e descrições de propriedades via documentação da API. |
| Engine | Continuar o [sistema de I/O](../entity-io-runtime.md), resolução de nomes, permissões, persistência de convars, layouts, pausa, troca de controle, snapshots e demos. Validar perfis de vídeo e tempo em hardware real. Testar autorização de cheats e a recuperação de GodMode sem perder configuração. |
| Distribuição | Garantir que a demo de Penguin dependa só do conteúdo necessário. Conferir tamanho, repetição de regiões, pontos de loop e transições das [trilhas de distribuição](../native-music-distribution.md) com arquivos autorizados. A [reprodução de áudio nativo](../native-audio-runtime-roadmap.md) é trabalho futuro. |
| Pesquisa | Continuar a revisão semântica de rotinas, tabelas, estruturas, ponteiros e endereços ainda abertos. Registrar assembly comentado, larguras M/X, estados de entrada e saída e controles negativos. Verificar a aplicação na engine e atualizar o Studio. |
| Futuro | Restrições administrativas, política de campanhas e multiplayer para demos, linguagem de shaders e modos opcionais de glitches continuam separados das correções correntes. Ver [opções](optional-native-glitches.md) e [Neon Jump](../physics/neon-jump-options.md). Para os glitches ainda sem referência, pedir ao usuário uma gravação quando forem abordados. |

## Verificação desta entrega

O [histórico](../parity/handoff-2026-12-27/history.csv) cobre as mudanças
posteriores a `b7f59a31` no XSharp e a `6b99b23` no Studio. O recorte
termina na integração do código em `71be14d9` e no espelho em `98ce555`.
São 467 commits do XSharp, incluindo 27 merges, e 115 do Studio,
incluindo 12 merges. Nesse conjunto, 170 e 23, respectivamente, têm data
de commit a partir das 18h de 26/12 em Brasília. Os commits de encerramento
com as novas verificações e este próprio balanço vêm depois desse corte.

### Resultados locais

| Verificação | Resultado | O que foi exercitado |
| --- | --- | --- |
| Engine em Release | 7.707 aprovados | Seleção de regressões na árvore integrada. O filtro específico de temporização de X2 passou em 107 testes e pode se sobrepor ao conjunto maior. |
| Edição de fases em Release | 559 aprovados | Modelo, persistência, importação, seleção e edições. As operações manuais de interface têm outra cobertura. |
| Pilotos em hardware | 6 aprovados | Composição visual nas duas versões, X2 e X3, em DX9, D3D11 e OpenGL. |
| Compilação | 4 compilações sem erros ou avisos | Demo e LevelSandbox em Debug e Release no Windows. |
| Python no Windows | 207 aprovados e 4 ignorados de 211 | Verificação dos observadores, dos contratos e de casos sintéticos. A execução dos filmes usa os dados privados em separado. |
| Python no Debian sob WSL | 206 aprovados e 5 ignorados de 211 | Os 18 módulos do roteiro do Cloud e a conferência independente dos índices de pesquisa. O ensaio local não reproduz a máquina do serviço em nuvem. |

Não some essas linhas. Algumas repetem o mesmo caso em outra plataforma
ou restringem um conjunto maior. As compilações não atestam taxa de
quadros em toda a fase, fidelidade visual ou volume sonoro.

### O que passa a ter proteção automática

- [Mundo](../parity/movie-world-state.json) e [séries temporais](../parity/movie-timeline-progress.json)
  foram relidos nos registros das próprias execuções. Os testes de mundo
  exigem as 974.045 comparações. As séries exigem 131.542 comparações
  em 31.592 estados de 22 gravações. Dezoito têm os seis campos completos.
  Nas quatro restantes, o teste exige a câmera do início ao fim, em Gator,
  na entrada de Moth com Burner, no começo de Penguin e no trecho da
  Intro até a primeira Bee Blader.
- O teste de [atores ligado às séries](../parity/movie-timeline-actors.json)
  cobre quatro gravações, 2.983 estados, 15.998 ocupações e 142.235
  propriedades. Inclui 10.446 verificações no trecho de Jamminger.
  O teste de [grupos independentes](../parity/movie-actor-pools.json)
  cobre seis gravações, 6.866 estados, 25.412 ocupações e 208.291
  propriedades. No trecho de TAScar, 43.250 verificações cobrem o grupo
  de inimigos. O único vínculo sem propriedade no quadro 930 é declarado.
- Como controle, os novos testes rejeitaram a execução anterior
  (`2340aa38`) no quadro 1017 de TAScar. Detectaram a primeira ausência
  da família de ação na entrada 478 antes de Vile, em 190 e 82 nos dois
  trechos de Catfish e a falta de duração da imagem em 1545 na cápsula de
  Penguin. O trecho de Jamminger continuou passando. Isso separa uma
  diferença de visibilidade de uma falta de observação.
- Um filme só entra na lista de [cenas verificadas](../parity/verified-movies.json)
  com comprovação de todos os elementos a cada quadro. As medições
  parciais ficam no [guia de regressões](regression-testing.md).

## Regras que acompanham a retomada

- Use os perfis da engine e as propriedades com significado no jogo.
  Traduza os bits de colocação na importação. Não exponha `subid` no
  controlador gerenciado. Preserve as camadas, definições de entidade e
  arquivos do usuário. Evite gerar outra cópia completa de uma fase para
  representar uma variante.
- Valide toda correção com uma regressão que falhe antes, uma prova positiva
  e controles negativos. Reaproveite a análise existente antes de emular.
  A lógica do jogo não deve consultar nomes de filmes, números de quadros
  específicos de gravações, posições esperadas ou atrasos observados.
- Mantenha os testes em silêncio e a janela de emulação em segundo plano.
  Para estudos visuais use velocidade normal e quadro a quadro validado.
  Para gráficos, confira o material original disponível e conserve a
  proveniência dos recortes.
- Publique apenas alterações validadas e autorizadas. O relatório não
  transfere autorização de push para a próxima tarefa. O [guia do Cloud](cloud-resume.md)
  inclui o preparo, o escopo de testes e a atualização segura do Studio.
