# Controles de depuracao de Mega Man X2 no BizHawk

## Execucao automatizada em segundo plano

As ferramentas de captura usam `background_process.py` para executar o BizHawk
em um desktop privado do Windows, sem alternar o desktop de entrada do usuario.
Isso impede que a inicializacao ou a ativacao posterior de um formulario do
emulador tome o foco. Apenas solicitar `SW_HIDE` na inicializacao nao garantia
esse comportamento. O som e os caminhos privados continuam definidos pelas
configuracoes de cada captura; a configuracao pessoal do BizHawk nao e alterada.

O helper preserva os pipes, os codigos de saida e os timeouts de `subprocess`.
Ele libera o desktop apos o processo terminar, inclusive quando a criacao falha
ou um timeout encerra a instancia. A selecao do desktop e passada ao
`CreateProcessW`: o wrapper `STARTUPINFO` do Python nao encaminha `lpDesktop`.
Somente a chamada de criacao desse processo e adaptada; nao ha substituicao
global de APIs nem alteracao de configuracoes de foco do Windows.

Use esse helper em novas ferramentas automatizadas. Aberturas manuais do
BizHawk continuam seguindo o comportamento normal. Os testes locais do launcher
podem ser executados com:

```text
python tools/bizhawk/tests/test_background_process.py
```

## Percursos usados nas investigacoes

Antes de investigar uma entidade, carregue o Stage Select, selecione a fase pelo
fluxo original e so entao recarregue seu checkpoint. Termine o teleporte nativo
antes de ativar o no clip. Use o no clip para percorrer os mesmos corredores,
escadas, portas e transicoes do caminho normal. Nao transporte X em linha reta
atraves das paredes: isso pode pular triggers de paletas, sprites, camera e outras
acoes do mapa e invalidar a cena de referencia.

Mantenha a camera e os carregadores nativos ativos. Quando um miniboss bloquear
o percurso, pode ser usado dano instantaneo ou uma rotina de derrota ja
investigada; deixe a sequencia original terminar e liberar a passagem. Registre
no relatorio qualquer dano forcado, protecao do jogador e uso de no clip. Uma
captura nessas condicoes e evidencia condicional da entidade, nao de um percurso
com comandos normais, da fisica de X ou da paridade completa da fase.

`MMX2_CannonDriver_Capture.lua` esta em desenvolvimento. A rota segue a escada
esquerda e o corredor inferior da fase do Morph Moth, respeitando a arena do
S-38 e os eventos intermediarios. Capturas sem o ator sao rejeitadas. Nao use a
tentativa anterior em diagonal como referencia de paridade.

O quinto argumento opcional `"light"` executa uma **sondagem controlada** do
Cannon Driver: apos a inicializacao, muda o seletor nativo 35 de 0 para 4 e
protege X durante a captura. A escrita e registrada em `probe.csv`; o valor de
invulnerabilidade anterior e restaurado ao terminar. Isso isola uma variante do
controlador e nao representa o comportamento padrao dos subtipos comuns. Os
retornos dos helpers e a posicao de X no instante da mira ficam em `services.csv`.

## Controles interativos

Abra `MMX2_Debug_BizHawk.lua` pelo **Tools > Lua Console** depois de carregar
Mega Man X2 USA. A versao **0.3** suporta **BizHawk 2.11**, com os cores
**BSNESv115+** e **Snes9x**. A ROM deve ter SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`.

Pare a versao anterior na Lua Console antes de carregar o arquivo atualizado.
Alterar o arquivo no disco nao substitui o codigo e os callbacks de um script
que continua executando.

| Controle | Acao |
| --- | --- |
| **M** | Alterna as travas internas da camera. O limite externo continua sendo o mapa da fase. |
| **N** | Alterna no clip; o direcional move X a 6 pixels por atualizacao. |
| **Dash, enquanto pressionado** | Aumenta o no clip para 15 pixels por atualizacao. A leitura usa o botao mapeado como Dash nas opcoes do jogo. |
| **Ctrl+N** | Recarrega o proximo checkpoint da fase. |
| **Ctrl+P** | Recarrega o checkpoint anterior. |
| **Botao de velocidade no formulario** | Fixa o boost de 15 pixels; outro clique retorna ao boost temporario por Dash. |

Os valores 6/15 e a atualizacao horizontal estacionaria ao inverter a direcao
reproduzem o no clip do XSharp em `Player.cs` e `Consts.cs`. O movimento diagonal
mantem a mesma velocidade em cada eixo. As fracoes de coordenadas sao preservadas.
Ao sair do no clip, X retoma o controlador de queda, evitando uma continuacao
antiga de escada ou wall jump na nova posicao.

O formulario mostra fase/checkpoint, modo global, posicao e velocidade de X,
estado/subestado, vida, camera/limites, seed do RNG e contador logico. Os labels
atualizam a 10 Hz. Os controles e o movimento acompanham as atualizacoes de quadro.
A pausa deliberada do emulador e preservada; o loop usa `emu.yield()` para
evitar solicitar passos de quadro enquanto o emulador esta pausado.

Os checkpoints sao lidos das tabelas da propria ROM. A navegacao circula entre
o primeiro e o ultimo indice, com numeracao iniciada em zero. A recarga usa o
fluxo original de preparacao da fase, incluindo objetos, tiles, paletas e camera.
O numero de vidas e preservado, inclusive quando comeca em zero. Algumas tabelas
originais incluem entradas especiais ou usadas por cenas; o script apresenta
essas entradas sem atribuir a elas uma nova funcao ou afirmar acesso a creditos.

Carregar um save state ou mudar de fase desativa os controles. Para states
gravados durante o no clip, ative e desative **N** para retomar o controlador
normal antes de jogar. Para iniciar uma medicao da fisica original, desligue
os controles de depuracao e grave o estado inicial depois dessa retomada.

## Desempenho e compatibilidade

A versao 0.3 usa apenas WRAM e eventos de inicio/fim de quadro. Ela dispensa
callbacks de execucao de CPU, alteracao de registradores e patches de ROM.
As alteracoes pertencem a sessao emulada; o arquivo da ROM e preservado.

O no clip usa o controlador nativo estacionario `$18` e a supressao da etapa
tardia de colisao pelo campo `$64`. As correcoes de posicao/vida da camera sao
isoladas nos quadros de depuracao. A recarga de checkpoint mantem a preparacao
original e protege temporariamente a vida usada pelo caminho de reinicio.
Essas intervencoes servem para explorar/preparar cenarios; nao sao uma auditoria
de equivalencia da fisica original.

O gargalo de log foi confirmado no codigo do BizHawk 2.11:
[`bit.band` e `bit.bor` escrevem um aviso em cada chamada](https://github.com/TASEmulators/BizHawk/blob/2.11/src/BizHawk.Client.Common/lua/LuaHelperLibs/BitLuaLibrary.cs).
O script usa os operadores nativos `&` e `|`. Tambem agrupa leituras/escritas
de pequenos blocos de WRAM, aplica apenas alteracoes e limita a atualizacao
do formulario. Os testes bloqueiam o uso acidental dessas APIs obsoletas e das
APIs de depuracao de CPU indisponiveis no Snes9x.

## Testes

Os testes de comportamento usam uma ROM sintetica e dublas das APIs, sem emular
o SNES. Eles verificam atalhos sem repeticao, prioridade de Ctrl+N, mapeamento de
Dash, velocidades, fracao/limites, restauracao de camera, vida zero, pausa,
save states, mudanca de fase e encerramento.

```powershell
python -m pip install lupa
python tools/bizhawk/tests/test_mmx2_debug.py -v
```

O teste nativo e separado. Ele cria configuracao, movie e caminhos privados;
mantem o arquivo original de movie e usa a ROM fornecida pelo operador.
O resultado inclui tres amostras de 600 quadros: jogo normal, formulario com
no clip/camera livre parados e movimento continuo com boost. Desempenho depende
da maquina, core e backend. O teste usa GDI e audio de saida desativado.

```powershell
python tools/bizhawk/tests/run_native_smoke.py `
  --emulator 'C:\path\BizHawk\EmuHawk.exe' `
  --rom 'C:\path\Megaman X2 (USA).sfc' `
  --config-template 'C:\path\isolated-config.json' `
  --core 'BSNESv115+' `
  --movie 'C:\path\Gap Jumps.bk2' `
  --output 'C:\path\new-test-directory'
```

Para Snes9x, use `--core Snes9x` e omita o movie de outro core. O teste faz boot
normal e prepara Sponge pela recarga nativa. Um save state do mesmo core pode
ser fornecido com `--state` para repetir o teste mais rapidamente. States e movies
de cores diferentes mantem seus formatos proprios.

`native-report.json` registra os resultados e o hash do script. O teste nativo
confere tambem os 13 conjuntos de checkpoints, movimento 6/15, inversao,
travessia do piso/abismo, camera e recargas seguinte/anterior com zero vidas.

### Resultado local da versao 0.3

As duas execucoes passaram nos testes funcionais. Cada coluna de desempenho
usa 600 quadros; o formulario permaneceu aberto nos cenarios ativos.

| Core | Jogo sem o script | No clip + camera livre | Movimento com boost |
| --- | ---: | ---: | ---: |
| Snes9x | 79,9 fps | 74,4 fps | 77,2 fps |
| BSNESv115+ | 57,1 fps | 55,8 fps | 56,4 fps |

Os arquivos em `tests/results` preservam o hash do script, ROM, contagem de
amostras e escopo. O baseline do BSNESv115+ ficou abaixo de 60 fps nessa
configuracao GDI privada mesmo sem o script. Esses valores demonstram a remocao
do gargalo do Lua e a compatibilidade funcional; nao garantem uma taxa absoluta
em todos os computadores, fases ou backends.

## Captura do Slidame

`MMX2_Slidame_Capture.lua` captura o encontro da fase introdutória no BizHawk
2.11 com BSNESv115+ e a ROM X2 USA indicada acima. Use uma configuração
privada e diretórios próprios para gravação, conforme o
[procedimento de captura](../../docs/physics-movies.md). Inicie a ROM do
zero e passe por `--lua` um script que chama a captura com um diretório de
saída já existente.

```lua
assert(loadfile([[C:/path/to/tools/bizhawk/MMX2_Slidame_Capture.lua]]))([[C:/private/slidame-capture]])
```

O script recarrega o checkpoint 1 e posiciona X perto do encontro. Os
arquivos `frames.csv`, `queues.csv` e `maps.csv` registram o estado dos
atores, as chamadas de áudio e as escritas de mapa. Ao final, `boot.txt`
registra `Complete`. O
[registro da investigação](../../docs/enemies/native/slidame-encounter-source.json)
contém os hashes e as contagens de atualizações observadas. A captura usa
som silenciado.

Passe `"contact"` como segundo argumento para reproduzir as 32 sondagens
das paredes centrais em `contact.csv`. Passe `"crush"` para posicionar X
entre as duas paredes e registrar o dano em `boot.txt`. Esses modos
alteram a posição de X no momento da colisão e servem para medir a rotina
original em condições controladas.

Use `"damage-rising"` ou `"damage-fields"` como segundo argumento
para medir a destruição durante a subida ou com as paredes móveis ativas.
O script injeta um projétil sobre o corpo imediatamente antes da rotina
nativa de colisão. `boot.txt` registra o impacto, as velocidades e as
seeds dos fragmentos. `queues.csv` registra as chamadas de explosão do
corpo, dos rastros e dos dispositivos laterais.

Use `"damage-near-target"` para atingir o corpo quando os campos internos
já estiverem perto da linha de parada. Os dois modos com campos ativos
também gravam `damaged-fields.csv`, com posição, alvo, flags, contador de
destruição e geração antes e depois da rotina de campo.

Os modos `"exit"` e `"exit-after-damage"` afastam X do encontro e
registram a sequência de restauração do mapa, após o fechamento natural
ou a destruição do corpo. `exit.csv` contém a entrada na rotina, cada
chamada de receita e a remoção do corpo. `maps.csv` contém as escritas
produzidas pela rotina original.

`"stage09-exit"` carrega o checkpoint inicial da fase 09 e relaxa os
limites de câmera para alcançar a colocação do subtipo 2. Após o
recolhimento dos dispositivos, a sondagem afasta X e registra as 40
operações de restauração, além das chamadas de áudio da fase.

`"exit-active-fields"` e `"exit-near-target"` antecipam a saída do
Intro. As capturas mostram a remoção dos campos no primeiro grupo de
escritas e a desmontagem que cada dispositivo conclui após essa remoção.

## Captura do Sea Canthller

Use a mesma ROM X2 USA, um ambiente privado do BizHawk 2.11 com BSNESv115+
e um diretório de saída já existente. Passe por `--lua` um arquivo que
invoque a captura a partir do power-on.

```lua
assert(loadfile([[C:/path/to/tools/bizhawk/MMX2_SeaCanthller_Capture.lua]]))([[C:/private/sea-canthller-capture]], 2400)
```

O script usa a recarga nativa do checkpoint 1 da fase 03 e aproxima X da
colocação durante os primeiros 48 quadros. `actors.csv` acompanha posições,
velocidades e fases do corpo e dos oito filhos. `dispatch.csv` registra as
entradas de controlador e as chamadas de áudio com o contador lógico.
`body-input.csv` registra X, contador e comandos dos segmentos antes da
atualização do corpo. `maps.csv` registra as escritas da comporta.
`boot.txt` termina com `Complete` quando a captura encontra corpo e filhos.
O [registro de origem](../../docs/enemies/native/sea-canthller-source.json)
documenta os resultados, hashes e limites das capturas. Para regenerar a
fixture do corpo a partir da captura passiva, execute na raiz do repositório

```powershell
python tools/parity/package_sea_canthller_capture.py C:/private/sea-canthller-capture XSharp.Tests/Fixtures/Enemies/sea-canthller-body.csv
```

Para isolar a aritmética do Cx4, passe `true` como terceiro argumento ao
script. Esse modo altera o mailbox com vetores controlados a partir do
quadro 750 e gera `angle.csv` e `polar.csv` nos pontos de acesso aos
registradores do Cx4. Use a captura passiva para regenerar a fixture.

Para registrar os projéteis, passe `false` como terceiro argumento e
`"volley"`, `"bubble"` ou `"volley-flight"` como quarto argumento.
Cada execução injeta um comando do corpo após a primeira comporta e
grava `projectiles.csv`. Use 1.500 quadros em `volley` e `bubble` e
920 em `volley-flight`. O último também libera os testes de borda e
terreno do projétil 13 para capturar a fase de perseguição.

```powershell
python tools/parity/package_sea_canthller_capture.py C:/private/volley XSharp.Tests/Fixtures/Enemies/sea-canthller-projectiles.csv --projectiles C:/private/bubble C:/private/volley-flight
```

Use `"beam"` como quarto argumento para registrar a busca, a captura, o
dano e a liberação no arquivo `searchlight.csv`. Com 2.400 quadros, esse
modo reproduziu os quatro arquivos da captura passiva com os mesmos hashes.
Ele acrescenta apenas observação nas rotinas de busca e captura.

Os modos `"beam-visual"` e `"beam-motion"` também gravam as entradas do
controlador. O primeiro registra as janelas do Cx4 e quatro imagens de
referência. O segundo pressiona Esquerda pelos 64 quadros posteriores à
captura. Grave 540 quadros por modo para regenerar a fixture do holofote.

```powershell
python tools/parity/package_sea_canthller_capture.py C:/private/beam-visual XSharp.Tests/Fixtures/Enemies/sea-canthller-searchlight.csv --searchlight C:/private/beam-motion
```

### Movie capture with the native scene transition

Load the original X2 USA movie in BizHawk before starting
`MMX2_SeaCanthller_MovieAudit.lua`. Use a private output directory and
pass the exact number of input rows. For the recorded 6,086-input movie
the wrapper looks like this:

```lua
assert(loadfile("C:/XSharp/tools/bizhawk/MMX2_SeaCanthller_MovieAudit.lua"))("C:/private/sea-canthller-movie", 6086)
```

The script reads the recorded timeline and saves `scene.csv`, `calls.csv`
and `snapshots.csv` with selected screenshots. Frame 0 is the movie's
initial save and frame N follows input N-1. Keep the movie, screenshots
and emulator state in the private workspace. The original checkpoint
bootstrap above is suitable for controlled logic calls. The movie supplies
the visual reference because it preserves the streamed tiles and palettes.

```powershell
python tools/parity/package_sea_canthller_capture.py C:/private/sea-canthller-movie XSharp.Tests/Fixtures/Enemies/sea-canthller-exit.csv --exit
```

For controlled early or terminal destruction, pass `"exit-early"` or
`"exit-late"` as the fourth argument to the checkpoint script. The probe
clears the body health at cursor 0D or at the final park and records
`lifecycle.csv` plus the map writes.

### Pararoid S-38 detachment capture

Use an X2 USA save taken on the initialized native Stage Select screen.
Supply the directional inputs from that save's menu cursor to Morph Moth.
For the Bubble Crab Continue save used in this investigation, the input is Up.

```lua
assert(loadfile("C:/XSharp/tools/bizhawk/MMX2_PararoidS38_Capture.lua"))(
  "C:/private/pararoid-detach", 3, "detach", "C:/private/stage-select.State", {"Up"})
```

The script selects the stage, reloads checkpoint 3, and reaches the room
through the left ladder using controller inputs. At sample 420 of the
encounter, it sets the linked chassis destruction flag to isolate the
parent handshake. It records 2,000 body samples in `frames.csv`, execution
observations in `trace.csv`, and the final `DetachedBody.png` screenshot.
`draws.csv` records the full RNG result at each detached-body consumption
site, including both calls for each exit-debris allocation.
The natural weapon damage path is exercised by the XSharp LevelSmoke test.
