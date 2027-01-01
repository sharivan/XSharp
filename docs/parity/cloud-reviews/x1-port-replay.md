# X1 em cinco percursos com os controles registrados na memória

O [relatório por campo](x1-port-replay.json) cobre 12.422 amostras de nove
capturas, incluindo o estado inicial de cada percurso. A comparação usa a
fase empacotada, a física estrita de X1 e os seis grupos de objetos. Os
[totais de 27 de dezembro](movie-followup.md) continuam separados deste
ensaio. Nenhum desses resultados certifica um filme inteiro.

| Percurso | Amostras | Campos do jogador e do cenário iguais / diferentes | Ocupações identificadas / observadas | Campos dos objetos iguais / diferentes |
| --- | ---: | ---: | ---: | ---: |
| Iceless, Heart Tank de Kuwanger | 419 | 17.011 / 0 | 1.404 / 1.404 | 8.089 / 0 |
| Paredes de Kuwanger, controle com três inimigos derrotados | 1.150 | 46.068 / 0 | 3.546 / 3.546 | 18.645 / 0 |
| Início de Penguin e caverna | 3.830 | 144.245 / 0 | 20.016 / 20.016 | 143.916 / 0 |
| Cápsula de Penguin, início independente | 1.610 | 58.769 / 0 | 9.916 / 9.916 | 65.336 / 0 |
| Saída da cápsula, Ride Armor, portas e luta | 5.413 | 204.387 / 0 | 36.217 / 36.217 | 317.717 / 0 |

Uma ocupação é um endereço ocupado durante uma amostra. O leitor exige um
único proprietário ativo no endereço e o mesmo seletor de rotina. As
comparações de campos dos objetos abrangem apenas os proprietários assim
identificados. O JSON separa ausências de leitura, endereços vazios com
proprietário, identificações ambíguas e divergências. A posição de um ator
pode coincidir sem que exista uma leitura da sua próxima animação.

## Prioridades gráficas

Das 46.693 comparações com dados disponíveis, 11.992 são de X e 34.701
dos outros sprites. Todas coincidiram. O campo `layers` separa essas
medições dos demais resultados e registra as 17.185 visitas sem comparação
possível. Entre elas há 128 amostras de preparação e 302 com X oculto.
A visita de um objeto corresponde a uma observação em um quadro.

| Percurso | Iguais | Diferentes | Indisponíveis |
| --- | ---: | ---: | ---: |
| Iceless | 678 | 0 | 848 |
| Paredes | 1.326 | 0 | 1.160 |
| Início | 15.119 | 0 | 4.057 |
| Cápsula | 6.884 | 0 | 1.323 |
| Ride Armor | 22.686 | 0 | 9.797 |

Antes das correções, 116 visitas de Tombot no percurso da Ride Armor
usavam OBJ2 em vez de OBJ3, a partir do quadro 830. As pequenas explosões
apareciam em OBJ3 em 308 visitas no início e 1.982 na Ride Armor, a partir
dos quadros 216 e 187. [As rotinas de X1](sprite-priority.md) confirmam
a seleção pelo subtipo e a herança da prioridade no nascimento da explosão.
Os registros de memória ainda deixam em aberto a prioridade por pixel dos
cenários e a ordem de sobreposição das peças de cada sprite.

## Ordem no mesmo plano

A [ordem de envio ao processador gráfico](object-order.md) tem uma
contagem própria em `order`. Cada par de atores visíveis no mesmo plano
original conta uma vez por estado, mesmo quando estão longe um do outro.
O primeiro endereço registrado em uma divergência está à frente do
segundo quando o campo vale 1. Listas sem contagem válida deixam a
ordem interna indeterminada.

| Percurso | Iguais | Diferentes | Indeterminados | Primeira diferença |
| --- | ---: | ---: | ---: | ---: |
| Sem gelo | 298 | 0 | 220 | — |
| Paredes | 176 | 0 | 88 | — |
| Início | 25.625 | 0 | 7.618 | — |
| Cápsula | 6.097 | 0 | 15.284 | — |
| Ride Armor | 42.090 | 0 | 23.338 | — |

A primeira medição apontava 14.617 divergências na ordem de envio. Com as
filas e a ordem de processamento de X1, os 74.286 pares comparáveis
coincidiram. Outros 46.548 pares continuam sem ordem comprovada. Os totais
incluem os rastros de Batton Bone, a alavanca de Penguin e os efeitos de gelo e neve.
Essas medidas descrevem a ordem de desenho. A sobreposição de pixels
depende também da imagem, do recorte e da posição de cada peça.

### Reutilização das vagas de tiro

A varredura comum de X1 em $80:D23D percorre cada grupo do endereço
menor para o maior. Em Penguin, um tiro recém-criado podia ficar atrás
do que sobreviveu em $1268 mesmo depois de reservar $1228. A inclusão
na lista de desenho antecedia a reserva. Ao confirmar a vaga, o motor
agora revê a posição na lista. O [teste da CPU](../../../tools/parity/test_original_object_order.py)
lê a contagem em $E8 e as entradas em $0960 logo após $80:D3F3 com um
tiro comum, uma meia carga e uma carga completa na vaga sobrevivente.
O [teste do motor](../../../XSharp.Tests/X1ShotSubmissionTests.cs) cobre
a substituição antes e depois de concluir a remoção do tiro antigo.

O diagnóstico `sweepProjection` testa a ordem esperada pela varredura
comum nos pares em que a contagem já voltou a zero. Ele ignora ponteiros
antigos, listas inválidas e objetos sem posição conhecida. Identificou
18 inversões entre tiros comuns no início e nenhuma após a correção.
Todos os 46.548 pares são agora compatíveis com essa previsão. Continuam
indeterminados em `order`, pois a memória preservada não mostra o envio
efetivo de cada par.

### Rastro de Batton Bone

A fase de Penguin contém 3.918 observações do efeito $10/$0C e 18 da
faísca de salto na parede $10/$0E. Ambos usam o mesmo grupo de memória.
A primeira comparação confundia os dois no quadro 2.020. Agora a posição,
a visibilidade, o parâmetro, o índice da imagem, o contador, o endereço
e as marcas da animação coincidem nos registros identificados.
A recuperação do lado do contato e da marca de dano de Spiky resolveu
as cinco diferenças de campos do grupo de inimigos.

### READY

Na abertura, as 127 ocupações restantes pertencem à tarefa da fase em
$1CE8, tipo $0A. A [leitura da tarefa](../../../tools/parity/movie_scene_ready.py)
usa o estado do comando aceito, incluindo a amostra inicial. A última
célula está marcada em 126 e a reserva é liberada em 127. O piscar
mantém a tarefa ativa até nas células em branco. Por isso o teste
verifica a habilitação, o centro e a animação do aviso sem atribuir
uma camada de sprite ao controlador lógico.

### Fragmentos das bolas de neve e travessia da porta

Na amostra 1.763, a primeira divergência estava no endereço $1988. A rotina
$87:E213 reserva um registro de efeito antes de sortear a velocidade e
escreve apenas as partes inteiras de X e Y. As frações pertencem ao registro.
O [teste de percurso](../../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
examina as 1.491 ocupações de fragmentos $2B, inclusive as 1.251 ocultas,
e confere o dono, as coordenadas, as velocidades e o estado da animação.

A porta mantém o controle dos fragmentos suspenso em 1.016 dessas
ocupações. A câmera continua se movendo. Em 1.947, um fragmento fica 33
pixels à esquerda da câmera. A passagem por $80:D39B e $82:80B4 apaga a
marca de visibilidade sem consumir outro passo da animação. A volta da
câmera só pode tornar o efeito visível outra vez quando o controle voltar
a executar. O [teste da poeira](../../../XSharp.Tests/X1SnowballDustSlotTests.cs)
exercita o limite de 32 pixels e o retorno durante a suspensão.

Na entrada da luta, $81:B545 interrompe a visita antes da passagem dos
efeitos em $80:D380. A pilha de $0100 mantém o retorno até a amostra 2.515.
A visita da poeira de dash se completa em 2.516, com o mesmo contador de
lógica de 2.512. O teste confere as posições, velocidades e animações de
2.510 a 2.518. Foram eliminadas as 56 divergências desse intervalo.

### Gelo de Penguin e efeito de dano

Em 3.457, o primeiro fragmento de gelo usa o registro $1928. Quando sai
da câmera em 3.486 deixa as frações $DB e $0D. Sem esse passo, o primeiro
efeito que reutiliza a posição diverge em 3.501. O teste confere as 828
ocupações de fragmentos e as 120 do bloco que prende X. A alocação
precede os dois sorteios por fragmento e termina ao faltar um registro.
Em 4.150 uma vaga anterior ao bloco espera até a próxima passagem. Em
4.346 a derrota do dono já retira o último fragmento.

O bloco usa OBJ2 e a fila 2. A rotina de dano $0B/00 reaproveita a mesma
fila no endereço $1948 em 4.155. Os testes detectaram e corrigiram 120
divergências de camada e 124 inversões entre objetos do mesmo plano. A
[rotina $08](../native-code/x1/x1-pool-f3cf-08.md) separa os campos do
temporizador do bloco e os de velocidade dos fragmentos.

Com as frações preservadas, as 2.692 diferenças de posição desapareceram.

### Neve, esculturas e tiros de gelo

No quadro 3.262, o primeiro sopro usa o registro $1428. A
[rotina $1A](../native-code/x1/x1-pool-f793-1a.md) começa com a fila
do proprietário anterior. Por isso o mesmo endereço usa a fila 6
após Snow Shooter e a fila 2 após o tiro de gelo. Em 3.318 a nuvem
precede as duas esculturas. O teste de lotação repete essa ordem
com zero, uma, duas e três vagas. A primeira descida conserva a fração
vertical e a checagem de piso muda depois do contato. A rajada desloca
as esculturas em 3.607 e 4.122, antes da próxima visita do chefe.

O tiro ainda se desloca quatro pixels em 4.346. A passagem seguinte
observa a derrota e libera o registro em 4.347, mesmo com os sprites
congelados. As 2.369 novas ocupações incluem 1.230 da neve, 1.092 das
esculturas e 47 dos tiros. Todos os 2.394 registros de projéteis do
percurso têm um vínculo único, com 32.811 comparações de campos iguais.
As 228 ocupações restantes correspondem a 80 nuvens de partida e 28
fragmentos de Tombot, 50 nuvens de deslizamento na parede e 70 efeitos
da armadura. Dos últimos, 42 marcam pousos. Os seis efeitos de salto e
os 22 de impacto seguem o endereço $0E18. Só esses dois últimos grupos
substituem o vínculo em +$0C. As velocidades antigas do efeito parado
não entram na comparação.

Cada uma das 71.099 ocupações tem um proprietário e um seletor de rotina
compatíveis. Os 553.703 campos medidos para esses proprietários coincidem
sem lacunas. O resultado se limita aos campos publicados. As comparações
globais, de camadas e de ordem têm contagens próprias.

### A pilha de Axe Max e o impacto do disparo intermediário

Nas 285 visitas após a derrota do lenhador, a fase 6 preserva a ocupação
da pilha. [A rotina em $81:D046](../native-code/x1/x1-actor-0b.md)
restaura os inteiros da posição original logo após pedir a explosão.
As frações, os contadores e a vida continuam no registro. O teste de
abertura confere esses dados de 365 a 510 e de 704 a 842, até a saída
de cada pilha do alcance da câmera.

Os [dez passos do impacto](../x1-intro/semicharged.md) usam quatro
entradas de 2, 4, 2 e 2 visitas a partir de $AF:AB60. As duas últimas
exibem a mesma imagem. A posição no programa e o sinal de fim permitem
distingui-las mesmo quando uma espera repete a imagem. As 43 amostras
de impacto acrescentam 129 comparações de campos no último percurso.

## Reprodução

A partir da raiz do XSharp, com as dependências de teste instaladas e o
pacote de níveis disponível, use uma pasta temporária vazia. Os testes
recusam sobrescrever os arquivos de diagnóstico. O processo abaixo não
abre emulador nem requer o arquivo BK2.

```bash
export XSHARP_TEST_X1_PORT_DIR="$(mktemp -d)"
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X1KuwangerPortTests|FullyQualifiedName~X1PenguinEndingRouteTests'
python3 -B tools/parity/x1_port_replay.py "$XSHARP_TEST_X1_PORT_DIR"
unset XSHARP_TEST_X1_PORT_DIR
(cd tools/parity && python3 -B -m unittest test_x1_port_replay test_compare_movie_scene)
```

Sem essa variável, os mesmos testes de movimento são executados sem
gravar arquivos. O [leitor](../../../tools/parity/x1_port_replay.py) verifica
a soma SHA-256 de cada captura descompactada, os 8 KiB da amostra em comum
em cada junção, o histórico do controle e a sequência completa de saída.
Na exportação local, o campo `movieSha256` identifica as amostras de memória
usadas pelo teste. O núcleo consta como `unspecified`. Esses arquivos não
são entradas do verificador de filmes. Mantenha os arquivos temporários fora
do repositório. Use `--write` apenas depois de conferir as alterações.

## Repetição com os botões dos nove BK2

O [teste com os arquivos originais](../../../XSharp.Tests/X1PortMovieTests.cs)
é opcional. Aponte `XSHARP_TEST_X1_PORT_MOVIES` para a pasta privada dos
nove filmes. O comando pode ser executado sem o diretório de exportação.

```bash
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X1PortMovieTests'
```

Antes de juntar as entradas, o teste confere o SHA-256 e a duração de cada
filme, o SHA-256 de sua captura e os 8 KiB iniciais comuns aos dois arquivos.
Cada percurso parte só do primeiro estado. A junção mantém os comandos reais
sem recarregar os estados intermediários. O controle de movimento, câmera,
carga e contadores inclui a visita inicial e todas as entradas do trecho.
As últimas 15 entradas após a vitória pertencem à próxima cena.

Na cápsula, a rotina de $1F48 substitui o controle recebido. O BK2 mantém
direita nas 18 entradas de 946 a 963 e também Y de 949 a 958.
O teste confirma a diferença entre
esses comandos e a reconstrução das amostras de 947 a 964. Nos outros
quatro percursos os botões lidos no BK2 e os reconstruídos coincidem.
Esse ensaio usa as capturas históricas de X1 Rev 1 no núcleo BSNES.
A verificação das rotinas em CPU usa a imagem USA 1.0 em casos separados.
Nenhum estado de BSNES foi executado no Snes9x.

## O que o teste estabelece

O [reprodutor de teste](../../../XSharp.Tests/X1PortReplay.cs) fornece o estado
inicial e as teclas. Não corrige posições, contadores, pausas, velocidade ou
eventos nos quadros seguintes. Cada leitura de $A7 deve ser compatível com
$A9 e $AB. O [comparador](../../../tools/parity/compare_movie_scene.py)
compartilha com a análise de filmes as verificações de identidade, campos,
ordem, controles e extensão dos registros.

- Em Iceless, a campanha mantém seu próprio inventário. Esse modo deixava a
  Shotgun Ice ausente nas 419 leituras. A reprodução isolada importa a arma
  e as 28 unidades. O Heart Tank retém X de 229 a 317. A subida retorna em
  318, a queda começa em 319 e o pouso ocorre em 324. O [teste de
  Kuwanger](../../../XSharp.Tests/X1KuwangerPortTests.cs) verifica também
  os endereços vazios, a reserva do item, seu desaparecimento, os disparos
  do Turn Cannon e as imagens e tempos dos efeitos.
- O [teste de paredes](../x1-collision-regression/README.md) precisa dos
  registros de admissão acima de $7E:F800, fora dos 8 KiB capturados. Sem
  eles uma Mega Tortoise volta ao mapa e a vida cai de 13 para 9 na amostra
  2. Antes de iniciar o controle, o teste monta a tabela a partir do mapa
  com as entradas 22, 25 e 28 consumidas, verificadas anteriormente no
  estado salvo. A tabela reduzida não representa todos os bytes da original.
- Na [cápsula](../x1-penguin-end-boundary.md#the-occupied-capsule), o jogo
  sobrescreve o controle. Há 662 entradas controladas. A primeira conserva
  a direção anterior e as outras 661 são neutras. O jogo executa a caminhada.
  O estado próprio de X e a ação efetiva coincidem nas 1.610 amostras.
  A primeira leitura tinha 1.320 diferenças nesse estado e havia 901 no
  percurso pela caverna.
- No último percurso, o teste termina antes das 15 amostras da próxima
  cena. Posição, velocidade, câmera, vida e gerador aleatório coincidem em
  5.413 amostras. O desembarque em 873, a posse da arma em 4.850 e o
  brilho em 5.382 já coincidem. A análise do último trecho deve preservar
  as [transições já cobertas](../x1-penguin-end-boundary.md).

## Limites da câmera na cápsula

Em `fed77236`, a posição visível já coincidia. Na amostra 98 da cápsula, o
intervalo horizontal aplicado ao próximo movimento deveria ir de 2.362 a
2.480. A engine aplicava imediatamente o destino aos dois lados e conservava o
limite inferior antigo. Na rota da caverna, a primeira diferença aparecia em
2.839. Enquanto a cápsula controlava a câmera, a engine apagava os limites
intermediários ao deixar de seguir X.

A [rotina de câmera](../native-code/x1/x1-camera-scroll.md) mantém cada
borda que já chegou ao destino. As outras avançam a partir da posição
publicada. Ao devolver o controle, a borda considera o deslocamento inteiro
de X e o intervalo de −2 a 0 em torno do foco. O [teste da rotina
original](../../../tools/parity/test_x1_capsule_limits.py) usa a ROM local
para executar $80:E1CB em 1.828 atualizações, conservando as quatro saídas de
cada chamada para a seguinte. A posição de X e a rolagem são entradas desse
teste. O [teste da fase](../../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
calcula ambas a partir das teclas.

Os limites solicitados e efetivos coincidem em 1.610 amostras da cápsula e
3.702 do percurso iniciado em READY. Isso elimina 105 divergências e torna
observáveis outras 1.699 leituras. A câmera visível coincide nas 5.440
amostras, incluindo as 128 iniciais em que os limites ainda não estavam
ativos.

## Atores da cápsula

O comparador usa o endereço, o tipo efetivo e a rotina de cada objeto. Quando
duas entidades usam $5C, distingue o holograma no mundo do retrato na janela.
O primeiro preserva as frações de posição e o relógio do piscar. O segundo
escreve só as coordenadas inteiras. A janela $2A tem fase e dimensões, sem
posição comparável à de um sprite. O primeiro despacho do corpo $4D ainda
conserva bytes da animação do ocupante anterior. O [teste de
troca](../../../tools/parity/test_movie_scene_x1_capsule.py) confere essa
passagem nas amostras 2.719 e 2.720 da caverna.

A partir da animação e da entrada selecionadas pela engine, o [leitor de
scripts](../../../tools/parity/movie_scene_x1_capsule.py) determina o endereço,
a imagem e os atributos esperados. Também compara o tempo restante e, para
imagens exibidas, a célula do atlas. Uma imagem correta com um ponteiro de
script incorreto continua visível como erro.

Na rota isolada, todas as 9.916 ocupações têm um dono, sem diferenças nos
65.336 campos verificados. As 4.728 novas identificações incluem o holograma
(730), o retrato (473), a janela (655), a troca da armadura (83), as partículas
(2.778) e o cristal (9). A rota que parte de READY identifica mais 2.167
ocupações. No fim da luta, a mesma leitura do cristal identifica outras nove.
Na primeira medição, as nove frações de posição do cristal de vitória
divergiam. O teste isolado inicia a memória desocupada com os bytes da
captura. No percurso completo, os usuários anteriores da vaga agora
preservam as frações. O [relatório](x1-port-replay.json) confere a
posição das 10.273 ocupações de efeito da rota.

## Quando a cápsula já entregou as botas

No início do percurso seguinte, a cápsula ainda ocupa $0E68. O par $08/$10
indica que X saiu e que o corpo aberto continua animado. A regra que impede
o aparecimento de outra cápsula depois que X ganhou o dash descartava também
esse corpo. A importação agora exige o equipamento correspondente e confere
a posição no mapa, o estado, a linha da animação e o tempo restante. A cena
de aquisição não é reiniciada.

O [teste de percurso](../../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
segue o mesmo endereço nas 5.413 amostras, incluindo quando fica livre.

| Amostra | Uso de $0E68 | Frações X e Y na entrada |
| ---: | --- | --- |
| 0 | Cápsula aberta, até a amostra 34 | $82 e $7A |
| 122 | Jamminger | $82 e $7A |
| 244 | Flammingle | $30 e $62 |
| 2.395 | Penguin | $30 e $62 |

A correção elimina 4.197 diferenças de posição e 62 de velocidade no grupo de
inimigos. Os tiros de X também passam a encontrar o chefe em outra posição.
O total de divergências nos campos dos objetos deste percurso cai de 9.437
para 4.734.

Com a posição correta do chefe, ficou evidente o atraso de um quadro entre
o contato da neve e o controle do bloco de gelo. A [rotina
original](../native-code/x1/x1-pool-f793-1a.md) testa a neve depois de mover
o projétil. O bloco passa a controlar X na mesma atualização, preservando
a pose de saída do dash. A contagem em $1948 começa em 299 na amostra 4.030,
chega a 288 na seguinte e a 20 em 4.149, quando a escultura causa dano.
O bloco quebra em 4.150. O teste lê cada valor da contagem até a quebra.

## Entrada e saída da Ride Armor

Na amostra 589, o evento $2F/01 ocupa $0F28 por uma única atualização.
Na seguinte, o controlador libera esse endereço e instala a armadura no
endereço fixo $0E18. O teste confere a reserva entre 588 e 592 e compara
os 64 bytes deixados em $0F28 após a liberação. As frações $E4 e $36
permanecem ali. A armadura recebe as coordenadas inteiras.

A [rotina de criação](../native-code/x1/x1-actor-armor-soldier.md#83c5c7)
compara as posições inteiras em $83:C610. Quando X está à esquerda do
marcador, a armadura aparece 32 pixels à direita dele. Se X está alinhado
com o marcador ou à direita, o bit de transporte continua ativo na soma
em $83:C61D. O deslocamento é de 31 pixels para a esquerda. O [teste
da rotina](../../../tools/parity/test_x1_ride_boarding.py) verifica as três
posições de X a partir da mesma reserva no checkpoint 1.

Na [saída do veículo](../native-code/x1/x1-ride-armor.md), X recupera o
controle sem ganhar invencibilidade. O teste verifica $0C13 entre as
amostras 873 e 955. Das 5.413 amostras da rota, 3.689 permitem comparar
o temporizador e todas coincidem. As outras 1.724 continuam sem leitura
comparável. O teste separado de X2 e X3 preserva a proteção anterior nesses
jogos, cuja duração ainda precisa de confirmação independente.

Os 11.262 registros ocupados no grupo de inimigos têm identificação
única, com 106.210 campos iguais. O resultado se limita a esse grupo.
Os demais grupos têm contagens e lacunas próprias na tabela inicial.

## Eventos das portas

A [rotina de eventos](../native-code/x1/x1-event-00.md#80d29d) consulta
$1F18 antes de percorrer os registros de tipo 2. Quando uma porta está
em uso, só os registros com o bit alto ligado recebem a atualização.
A câmera continua reservando endereços para novas colunas. Uma região
positiva pode sair da tela e ainda assim manter seu endereço até a
[liberação da porta](../native-code/x1/x1-boss-door.md#81e801).

O [teste da travessia](../../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
acompanha $1D08, $1D18, $1D28 e $1D38 entre as amostras 1.843 e 2.513.
Antes da correção, a primeira região saía em 2.029 e a segunda em 2.045.
As duas permanecem junto com o ponto de retorno até 2.145. Assim, a troca
de gráficos que chega em 2.061 ocupa $1D38 e aguarda sem escolher um lado.
A leitura inicial ocorre em 2.146, quando a primeira porta devolve o
controle. O evento continua presente durante a segunda travessia.

Na rota de 5.413 amostras, os 6.569 registros de eventos ocupados têm
correspondência única e os 32.122 campos comparáveis coincidem. A contagem
inclui 3.859 leituras do lado da linha, sem atribuir um lado à reserva
antes da primeira atualização. Os objetos das portas usam outro grupo.

## Portas no grupo de itens

As [portas verticais](../native-code/x1/x1-boss-door.md#81e6b5) e os
itens usam os mesmos 16 endereços. Além da posição no mapa, o leitor
confere o vínculo com o evento, a posição anterior, a fase e a velocidade
que X tinha ao entrar. A [comparação](../../../XSharp.Tests/X1VerticalDoorTests.cs)
também cobre a entrada de uma nova coluna após falta de espaço e a leitura
de uma porta fechada ou aguardando a primeira atualização. Uma porta já
em movimento também requer o estado da câmera e de X. O importador
recusa restaurá-la isoladamente.

* O marcador $00 ocupa $1628 de 82 a 1.891. Em 955, o Heart Tank aparece
  em $1658 com a velocidade vertical de −702/256 do item anterior. O
  [controlador de queda](../native-code/x1/x1-shared-81e998.md#81e9e8)
  zera essa velocidade na amostra 957.
* A primeira porta ocupa $1688 em 1.845. Em 1.892, a [limpeza do grupo](../native-code/x1/x1-shared-84a2a7.md#84a26f)
  libera o marcador e conserva a porta na posição que ela já ocupava.
  O controlador muda para a travessia junto com a escrita da velocidade
  em 1.944 e desloca a porta em 16 pixels no fechamento.
* A segunda porta recebe $1628 em 2.045 e preserva a fração vertical de
  71/256. A primeira sai em 2.146. A segunda começa a funcionar em 2.147,
  muda para a travessia em 2.310 e sai em 2.512.

O grupo de itens tem 4.613 ocupações identificadas e 42.556 campos iguais.
A alavanca responde por 1.788 dessas ocupações. Em 2.651, $81:B5CC escreve
o seletor $12 e a referência do chefe no primeiro registro livre. A posição
e a fila ainda são as da porta anterior. $87:EF92 inicia o movimento e a
célula fixa na visita seguinte. O [teste da fase](../../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
acompanha o endereço, o vínculo ao chefe, as duas frações, a visibilidade,
a animação, o sentido e os contadores nas duas tempestades.

O primeiro ensaio antecipou a retirada no golpe final em 4.346.
O [teste de CPU](../../../tools/parity/test_x1_penguin_lever.py) confirmou
que $87:F0F5 lê a vida do dono depois de atualizar a tempestade. Como o
grupo de itens antecede o dos inimigos, a fase $08 começa em 4.347.
O deslocamento fica suspenso durante a derrota. A primeira subida ocorre
em 4.408 e o último deslocamento libera o endereço em 4.439.

## Vitória e escurecimento

O [controlador de vitória](../native-code/x1/x1-boss-victory.md#84a9e5)
ativa o bit 6 da arma da fase antes de testar se X sobreviveu. Na amostra
4.850, o registro de Shotgun Ice muda de $0000 para $4000. O teste confere
a propriedade da arma em todas as 5.413 amostras e a energia nas 563 em
que X já a possui. A rotina preserva a energia anterior nas revisitas e
mantém a seleção que estava em uso. Os [controles de
vitória](../../../XSharp.Tests/X1BossVictoryTests.cs) também verificam a
morte simultânea, os limites das oito fases e uma arma de outro jogo.

O [contador de saída](../native-code/x1/x1-boss-victory.md#809bc3) mantém
o brilho em 15 até a amostra 5.381. A amostra 5.382 traz o primeiro valor
14. A partir daí, $80:8995 diminui o brilho a cada duas atualizações até
zero e $80:89B6 escreve $80 na última amostra, 5.412. O renderizador e o
relatório usam a mesma intensidade. A transição mantém a duração anterior
e deixa de aplicar um segundo escurecimento linear. O teste compara a
intensidade lógica, sem certificar os pixels exibidos pelo Windows.

## Ações de X nas cenas e na Ride Armor

A ação própria de X era informada como espera nas 210 amostras de 663 a 872.
A [rotina da Ride Armor](../native-code/x1/x1-ride-armor.md) mantém $2C/01.
O piloto publica essa ação enquanto o veículo recebe os comandos. O teste
também confere o último passo a pé em 662 e a saída para o salto em 873.
A demonstração da arma ocorre em outra cena.

Na cápsula, o [teste da chamada original](../../../tools/parity/test_x1_bank03.py)
passa por $87:CCC9 e $84:9FE6. A solicitação muda a ação mesmo quando a
célula exibida ainda corresponde ao último movimento. O próximo despacho
de $81:8B4D escolhe a espera no ar ou no chão. Isso ocorre na amostra 98
do início independente e em 2.839 no percurso pela caverna. A centralização
solicita a espera de novo em 947. $84:A01D solicita a celebração em 1.410.
O retorno a $00 começa em 1.469. As leituras anteriores confundiam a ação
com a locomoção preservada para a animação.

A ação efetiva (`controllerFamily`) coincide nas 5.413 leituras.
O campo `rawStateFamily` ainda tem 1.738 amostras sem leitura na rota da
Ride Armor. São 236 em $1C, 940 em $1E, 470 em $1A e 92 durante a saída
com X oculto. As ações já observadas em testes isolados das portas não
autorizam classificar todas as demais ocorrências desses códigos.
