# Lista de verificações da engine

[Balanço da pesquisa](research-handoff.md) · 59 casos de [engine-findings.json](engine-findings.json)
na revisão `50d53ff6b73b8b4611e7d1a6542c8309c4d9ae0c`. O link de cada caso leva ao cenário
original, à primeira diferença observada e aos limites do teste.

A coluna Windows reflete somente a [tabela até o commit 21134b24](engine-feedback.md#local-results-through-research-commit-21134b24).
Dos 56 casos citados, 53 têm resultado informado,
2 estavam em verificação e 1 foi adiado. Há 3 sem menção nessa tabela.
Os seis casos abaixo merecem conferência de estado no checkout local.
Uma medição histórica pode estar superada. Ausência de resposta não
demonstra uma falha e um resultado comunicado não certifica a cena.
Consulte também as [respostas posteriores](engine-replies.md).

## Conferir a situação local

| Caso | Jogo | Windows | Verificação ao repetir | Evidência |
| --- | --- | --- | --- | --- |
| [`rescue-pool`](engine-findings.md#rescue-pool) | X1 | Adiado | Comprovar a reserva antes do primeiro impacto. No tiro seguinte observar o sinal que antecede a reserva. | [fonte](../native-code/x1/x1-shared-88a708.md) · [estudo](../native-event-gates/README.md) |
| [`sigma-virus-handoff`](engine-findings.md#sigma-virus-handoff) | X2 | Em verificação | Reter a escrita intermediária 3, verificar 4 na visita seguinte e testar separadamente a espera até 5. | [fonte](../native-code/x2/x2-shared-2ad674.md) |
| [`crab-line`](engine-findings.md#crab-line) | X2 | Em verificação | Registrar `$1F40` na alocação, após a inicialização e antes da primeira escrita. Preservar a fração de Y separadamente. | [fonte](../native-code/x2/x2-pool-f653-1c.md) · [estudo](../native-crab-waterline/README.md) |
| [`wire-links`](engine-findings.md#wire-links) | X2 | Sem menção | Registrar a ordem do gancho, do corpo e de cada elo. Medir a extensão antes do marcador e a cada liberação. | [fonte](../native-code/x2/x2-shared-049a56.md) · [estudo](../native-wire-handoff/README.md) |
| [`rideroid-edges`](engine-findings.md#rideroid-edges) | X2 | Sem menção | Registrar `$00:D919` antes de ajustar a posição. Testar igualdade em cada eixo e comparar o índice aleatório. | [fonte](../native-code/x2/x2-shared-039d5c.md) · [estudo](../native-rideroid-contact/README.md) |
| [`officer-exit`](engine-findings.md#officer-exit) | X3 | Sem menção | Amostrar o relógio no início da retirada e acompanhar a vaga e o temporizador por 32 visitas depois do limite superior. | [fonte](../native-code/x3/x3-shared-05a9cb.md) · [estudo](../native-officer-retreat/README.md) |

## Resultados informados pelo Windows

| Caso | Jogo | Windows | Verificação ao repetir | Evidência |
| --- | --- | --- | --- | --- |
| [`pursuit`](engine-findings.md#pursuit) | X1 | Informado | Observar as visitas 31 a 34 nas quatro direções, sem novo alvo e durante a sequência de disparos. | [fonte](../native-code/x1/x1-shared-888e4f.md) |
| [`reveal`](engine-findings.md#reveal) | X1 | Informado | No último passo oculto e na revelação, separar vida da arma, recuo, derrota e admissão do contato. | [fonte](../native-code/x1/x1-shared-88877b.md) |
| [`drops`](engine-findings.md#drops) | X2 | Informado | Conferir as quatro posições e doze sorteios com e sem vagas. Distinguir item solicitado do ganho efetivo. | [fonte](../native-code/x2/x2-shared-07dc0b.md) |
| [`giga`](engine-findings.md#giga) | X2 | Informado | Mover a câmera e restaurar a fase 10. Conferir o centro retido, os limites e a primeira liberação. | [fonte](../native-code/x2/x2-shared-089f23.md) |
| [`charge`](engine-findings.md#charge) | X2 | Informado | Comparar a paleta exibida com o índice da próxima solicitação, inclusive antes da primeira expiração. | [fonte](../native-code/x2/x2-shared-08be18.md) |
| [`chimera`](engine-findings.md#chimera) | X3 | Informado | Alinhar a primeira visita admitida, os avisos, a saída do piloto e o temporizador separado de destruição. | [fonte](../native-code/x3/x3-shared-03a4b7.md) |
| [`poses`](engine-findings.md#poses) | X1/X3 | Informado | Conferir ponteiros de poses que cruzam o fim do banco e verificar quais tabelas o editor consulta. | [fonte](../native-pose-programs/README.md) |
| [`limits`](engine-findings.md#limits) | X2/X3 | Informado | Comparar a extensão real de cada diretório de animação com o teto de seletores e as chamadas observadas. | [fonte](../native-animation-graph/README.md) |
| [`maps`](engine-findings.md#maps) | X1/X2 | Informado | Verificar se os identificadores grandes sobrevivem à exportação, edição, importação e primeira leitura. | [fonte](../native-layouts/README.md) |
| [`stage-length`](engine-findings.md#stage-length) | X2/X3 | Informado | Medir os comprimentos de expansão e transferência separadamente e rastrear as escritas anteriores no fim do bloco. | [fonte](../native-stage-jobs/README.md) |
| [`fang-capacity`](engine-findings.md#fang-capacity) | X3 | Informado | Registrar as nove vagas antes do disparo carregado e conferir energia, carga e deslocamento na atualização seguinte. | [fonte](../native-code/x3/x3-shared-04b7c5.md) |
| [`vile-wreck`](engine-findings.md#vile-wreck) | X3 | Informado | Conferir as duas paletas, os temporizadores, `$1F57` e a primeira visita a `$05:AF73` após o último ajuste de cor. | [fonte](../native-code/x3/x3-shared-05b050.md) |
| [`vile-passage`](engine-findings.md#vile-passage) | X3 | Informado | Comparar a ordem de escrita no mapa com uma única vaga de efeito e uma coluna fora da câmera. | [fonte](../native-code/x3/x3-shared-05aad1.md) |
| [`vile-digits`](engine-findings.md#vile-digits) | X3 | Informado | Anotar os dois endereços dos atores e a ordem dos envios quando restarem 541, 540 e 539 unidades. | [fonte](../native-code/x3/x3-shared-05c2a5.md) |
| [`wall-dash`](engine-findings.md#wall-dash) | X1 | Informado | Distinguir um novo toque durante a preparação de um botão mantido. Repetir sem o equipamento. | [fonte](../native-wall-dash/README.md) |
| [`octopus`](engine-findings.md#octopus) | X1 | Informado | Conferir as duas frações de posição na admissão, na soltura e no golpe letal. | [fonte](../native-code/x1/x1-shared-81c7cd.md) |
| [`intro-stun`](engine-findings.md#intro-stun) | X1 | Informado | Verificar cantos, bordas e pontos externos adjacentes. Isolar a postura e a visibilidade anterior. | [fonte](../native-code/x1/x1-shared-81b3f9.md) |
| [`boss-fade`](engine-findings.md#boss-fade) | X2 | Informado | Separar as duas faixas da paleta e a região preservada. Alinhar o primeiro incremento com a leitura de Flame Stag. | [fonte](../native-code/x2/x2-shared-0093a8.md) |
| [`hornet`](engine-findings.md#hornet) | X3 | Informado | Exercitar zero vagas, rastreador expirado e retorno da abelha. Registrar as vagas no início da espera. | [fonte](../native-code/x3/x3-shared-08a55f.md) |
| [`snow-rider`](engine-findings.md#snow-rider) | X3 | Informado | Testar cada direção com as duas células livres, ocupadas ou apenas uma ocupada. Preservar o sinal do atraso. | [fonte](../native-code/x3/x3-shared-08bdf5.md) |
| [`tank`](engine-findings.md#tank) | X1 | Informado | Separar toque e posse. Variar o inventário cheio, perda de vida, liberação de vaga e desbloqueio tardio. | [fonte](../native-code/x1/x1-shared-81e4cd.md) |
| [`hologram`](engine-findings.md#hologram) | X3 | Informado | Rever as fases 10 e 6 e uma sem espelhamento. Conferir a direção após reaplicar a colocação. | [fonte](../native-code/x3/x3-shared-13c591.md) |
| [`press`](engine-findings.md#press) | X3 | Informado | Testar os cortes X=207/208, Y=127/128 e carga X=191/192, depois a destruição do bocal e o contador. | [fonte](../native-code/x3/x3-shared-13d299.md) |
| [`road`](engine-findings.md#road) | X1 | Informado | Conferir o deslocamento do jogador, a última vaga de efeitos e as seções unidas com a memória da cena. | [fonte](../native-code/x1/x1-shared-82e998.md) |
| [`room`](engine-findings.md#room) | X3 | Informado | Medir a primeira mudança de `$0058` separada do clarão, da ocultação e da saída antecipada. | [fonte](../native-code/x3/x3-shared-3fe34a.md) |
| [`armor`](engine-findings.md#armor) | X1/X2/X3 | Informado | Verificar cada peça isolada e o conjunto após a conversão para o menu, incluindo a imagem selecionada. | [fonte](../native-pause-armor/README.md) |
| [`cutter-contact`](engine-findings.md#cutter-contact) | X1 | Informado | Comparar a possibilidade de recolher a arma no início do retorno e no primeiro movimento, com e sem carga. | [fonte](../native-code/x1/x1-shared-83a2c6.md) |
| [`cutter-trail`](engine-findings.md#cutter-trail) | X1 | Informado | Preservar a posição da imagem anterior e comparar a publicação do marcador com a criação dos demais efeitos. | [fonte](../native-code/x1/x1-shared-8782cc.md) |
| [`ice-sled`](engine-findings.md#ice-sled) | X1 | Informado | Testar a igualdade no limite de velocidade, a aceleração persistente e o primeiro movimento após pousar. | [fonte](../native-code/x1/x1-shared-83a3c4.md) |
| [`drill-links`](engine-findings.md#drill-links) | X3 | Informado | Separar a falha da arma da falha de um elo. Inspecionar o passo seguinte, a vibração e os dois sinais de volta. | [fonte](../native-code/x3/x3-shared-39b4d5.md) |
| [`semi-box`](engine-findings.md#semi-box) | X2 | Informado | Testar as duas direções no marcador e no primeiro movimento, com o receptor atualizado após o tiro. | [fonte](../native-code/x2/x2-shared-01865d.md) |
| [`charged-bounds`](engine-findings.md#charged-bounds) | X2 | Informado | Repetir os dois limites à esquerda e as outras três bordas. Manter a primeira visita sem movimento. | [fonte](../native-code/x2/x2-shared-018b09.md) |
| [`chain-reflect`](engine-findings.md#chain-reflect) | X2 | Informado | Conferir reflexo e morte como seletores distintos, o alcance carregado, a retomada e a ordem dos itens. | [fonte](../native-code/x2/x2-shared-01a874.md) · [estudo](../native-contact-revisions/README.md) |
| [`armadillo-impact`](engine-findings.md#armadillo-impact) | X1 | Informado | Comparar a ordem dos destroços e da decisão na primeira parede e no piso de ricochete, inclusive com poucas vagas. | [fonte](../native-code/x1/x1-shared-83b4cd.md) |
| [`kangaroo`](engine-findings.md#kangaroo) | X3 | Informado | Separar o marcador de animação e o contador de recuperação durante o recuo e repetir sem vaga de projétil. | [fonte](../native-code/x3/x3-shared-039f1d.md) |
| [`reploid-zones`](engine-findings.md#reploid-zones) | X2 | Informado | Testar a precedência em Y=859 e isolar os limites em 814, 862 e 873. | [fonte](../native-code/x2/x2-shared-01c192.md) |
| [`kangaroo-turn`](engine-findings.md#kangaroo-turn) | X3 | Informado | Conferir a flag Z após `$03:A389`, os botões e a ação inicial. Acompanhar a direção nas duas atualizações seguintes. | [fonte](../native-code/x3/x3-shared-039683.md) |
| [`spike-damage`](engine-findings.md#spike-damage) | X3 | Informado | Verificar dano solicitado antes da redução da armadura ao tocar a lateral e ao pousar. Manter os controles de imunidade. | [fonte](../native-code/x3/x3-shared-04c8e4.md) |
| [`rocket-white`](engine-findings.md#rocket-white) | X2 | Informado | Distinguir as duas entradas e comparar o comando, os sorteios, a semente e os destinos nas três fases do relógio. | [fonte](../native-code/x2/x2-shared-01cc61.md) |
| [`pararoid-last-draw`](engine-findings.md#pararoid-last-draw) | X2 | Informado | Rastrear o último efeito antes do item com e sem vaga. Conferir a restauração dos limites e a origem do item. | [fonte](../native-code/x2/x2-shared-01c9b1.md) |
| [`kangaroo-landing`](engine-findings.md#kangaroo-landing) | X3 | Informado | Separar os comandos aceitos durante o pouso da decisão em repouso, incluindo as duas combinações de botões. | [fonte](../native-code/x3/x3-shared-039a5e.md) |
| [`kangaroo-dash-jump`](engine-findings.md#kangaroo-dash-jump) | X3 | Informado | Verificar a ordem do passo horizontal e da integração ao sair do dash, com inversão e nas visitas 12 e 14. | [fonte](../native-code/x3/x3-shared-0399b0.md) |
| [`spike-x1`](engine-findings.md#spike-x1) | X1 | Informado | Medir o dano básico nas quatro direções antes da armadura de X1 e conservar os controles de X2 e X3. | [fonte](../native-code/x1/x1-shared-849495.md) |
| [`spike-x2`](engine-findings.md#spike-x2) | X2 | Informado | Conferir o contato de teto anterior e o sensor atual antes do dano. Isolar a redução pela armadura. | [fonte](../native-code/x2/x2-shared-08d509.md) |
| [`boss-scatter`](engine-findings.md#boss-scatter) | X1 | Informado | Observar a reserva antes dos dois sorteios de fumaça e os três de dispersão mesmo sem vaga. Variar a paridade do relógio. | [fonte](../native-code/x1/x1-shared-84a76d.md) |
| [`pararoid-surfaces`](engine-findings.md#pararoid-surfaces) | X2 | Informado | Repetir o fim da subida com o último par de sensores, usando as duas células juntas e cada uma separadamente. | [fonte](../native-code/x2/x2-shared-01c8b7.md) |
| [`frog-swim`](engine-findings.md#frog-swim) | X3 | Informado | Verificar o sinal da velocidade antes de renovar a braçada, o ápice e o primeiro passo fora da água. | [fonte](../native-code/x3/x3-shared-039815.md) |
| [`compact-giga`](engine-findings.md#compact-giga) | X2 | Informado | Amostrar a condição da sala a cada mudança de seletor, inclusive na liberação durante o ataque e nas duas fases largas. | [fonte](../native-code/x2/x2-shared-07c34d.md) |
| [`chimera-fragments`](engine-findings.md#chimera-fragments) | X3 | Informado | Preservar as frações de destino. Variar vagas alternadas, varreduras suspensas e a ordem de atualização dos filhos. | [fonte](../native-code/x3/x3-shared-03a4d0.md) |
| [`drill-projectile-full`](engine-findings.md#drill-projectile-full) | X3 | Informado | Liberar a vaga durante a própria solicitação e acompanhar braço, sinal do corpo e os dois elos separadamente. | [fonte](../native-code/x3/x3-shared-3ca8e1.md) |
| [`searchlight-bounds`](engine-findings.md#searchlight-bounds) | X2 | Informado | Conferir fase depois do desenho, direção, giro e comando do corpo. Testar o corredor estreito à parte. | [fonte](../native-code/x2/x2-shared-03924f.md) |
| [`ice-start`](engine-findings.md#ice-start) | X3 | Informado | Comparar posição e velocidade nas primeiras duas visitas e nas treze atualizações com amostra anterior. | [fonte](../native-code/x3/x3-shared-04c719.md) |
| [`ice-left`](engine-findings.md#ice-left) | X3 | Informado | Separar a passagem da rampa ao plano da flag de transporte na desaceleração. Espelhar com o material correto. | [fonte](../native-code/x3/x3-shared-04c7ff.md) |

## Quatro perguntas posteriores

1. A [drenagem de X3/04](linux-x3-drain.md) foi medida com variações
   de fase, carga dos atores e transferências. Manter os limites
   observados no modo de vídeo e no núcleo indicados no ensaio.
2. A [revanche de X2/12](linux-x2-rematch.md) registra a atribuição
   da sala, os dois transportadores e a primeira leitura da altura.
3. O [primeiro plano de X3/04](linux-x3-foreground.md) isola o evento
   da família 2, a prioridade dos objetos e a porta superior.
4. O [estudo de X1/02 e X1/11](linux-x1-pools.md) separa a superfície
   dos efeitos de objetos e da composição de camadas. Confira a
   [revisão dos recursos ativos](linux-x1-light.md#scope-correction).

Essas quatro perguntas receberam medições na pesquisa. A validação
na engine segue o escopo descrito em cada resposta.
