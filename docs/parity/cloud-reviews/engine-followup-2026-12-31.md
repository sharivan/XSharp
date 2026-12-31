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

Os cinco patches do adendo passaram pela verificação individual de
aplicação. A integração incluiu testes e ajustes além dos rascunhos.
O gerador experimental de HUD ficou fora do projeto.

## Comportamento no motor

| ID | Verificação feita | Limite ou próximo passo |
|---|---|---|
| B195 | [Kaiser](b195-kaiser-engine.md) com a página do cenário, a paleta e a prioridade entre objetos. Foram comparadas 48 amostras da CPU com a sala e 20 leituras de vídeo com OAM, VRAM e CGRAM. | O teste indexado isola casco, peças e BG2. Os 4.089 buffers da subida no BizHawk coincidiram nas duas execuções. A saída segue em análise. |
| B220 | `43d64bcde` mantém a barra na entrada READY, com 18 e 32 HP nos dois modos de slots. O branco de X2 chega a 247 e o de X1 continua em 231. | Conferir a primeira bolha, o feixe e a associação entre simulação e vídeo. |
| B275 | [Descida para Sigma](b275-sigma-descent-engine.md) com as cinco etapas da paleta, comparação vertical, duas políticas de slots e falha de alocação. | Os dois pixels vieram das origens e entradas diferentes. A revisão de D319 detectou outra diferença de 12 visitas na aceleração vertical. Falta isolá-la e comparar os pixels. |
| B277/B278 | [Neo Sigma](b277-b278-engine.md) preserva a velocidade na saída do teto e a direção após a garra. A carga do feixe altera as cores OBJ. | Comparação de software. Falta o vídeo do dispositivo. |
| B403 | `f201cdd4f` mantém a visita de entrada da pausa após a lógica dos atores e usa a entrada real na pose parada do Ostrich. Passaram as oito admissões, os dois limites do enchimento e a retomada após Start. | As 19 ramificações de emulador cobrem Ostrich. A cobertura do motor para os outros sete inclui os testes de admissão. |
| B405/B406 | [Saída do hub](b405-rematch-engine.md) validada nos dois relógios e nas três formas de avançar a fala. Os cinco casos passaram e a regressão ampliada passou nos 317 testes. | A [CPU](b406-rematch-continuation.md) chega à fase 5, ponto 0, variante 4, após duas confirmações distintas. Ainda falta completar a passagem da campanha no motor. |
| B407/B408/B409/B410 | [Zero e o piso](b409-floor-engine.md). Os dois controles de CPU e os casos no pacote distinguem a fase de relógio que produz três explosões superiores daquela que produz quatro. Foram preservadas as três rotas normais, o comando e a ordem de Zero. | Na extensão com cinco esperas, o roteiro antigo de entradas chega a 54 HP no Virus em vez de 46. Falta o controle original correspondente para esse roteiro extra. |
| B411/B412 | [Bosspider](b411-b412-engine.md) mantém o corpo visível durante 24 visitas de invulnerabilidade. A linha 0 fica restrita ao impacto. As pontes usam a linha 5 no recolhimento. | Os testes cobrem paleta, dano e chamadas de desenho. |
| B413/B414 | [Rangda](b413-b414-engine.md) cobre as seis ordens de destruição e o retorno do nariz vivo nos dois modos. A ordem inclui os objetos do mesmo plano. | Quatro verificações históricas dependem da compilação antiga. |
| B415 | O catálogo corrigido em `bcd0343ec` já pertence à base. | Mantidos os seis pontos válidos da Sigma III de X1. |

## Capturas e gravações

Foram conferidos 39 BK2 e 82.987 entradas. As comparações de componentes
abaixo não habilitam nenhuma gravação em `verified-movies.json`.

* **B220.** As 421 imagens nativas a 256 × 224 coincidiram com a referência
  em velocidade normal e em avanço pausado com BSNESv115+. No recorte
  diagnóstico anterior, t61–420 contra t0–359, o resultado dos slots
  limitados passou de 143 para 262 imagens iguais em 360. Com slots livres,
  258 imagens iguais. As duas diferenças de 751 pixels da barra desapareceram
  em t207 e t272. Restaram 33 pixels na região da bolha em t350. Esse recorte
  inclui telas pretas e não constitui uma comparação desde a mesma origem.
* **P01 · Begin with Neons.** `e080e34cd` cobre o primeiro salto, o
  satélite invisível, a troca de apoio e a descida até o display 562.
  `7a008dbe8` estende o controle até 574, incluindo a carga e a retirada dos dois Reploids.
  `ec3218ece` separa a retirada de Disk Boy e do escudo. O trecho de 492 a 607
  abrange 928 tempos e 6.264 bytes. A coleta da vida em 613 continua em teste.
  A captura auxiliar da subida do Moth reproduziu 569 leituras com zero
  quadros de atraso do controle.
* **P02/P04 · Frost Shield.** [Reservas de efeitos](p02-x3-frost-effect-owners.md)
  cobrem a explosão após as quatro peças e a faísca de dano. As 5.503
  observações de fragmentos coincidem no ensaio de componentes, inclusive
  posições fracionárias e endereços. O relógio independente diverge em 734. Foi detectada uma diferença mais
  cedo no estado oculto que alimenta esses efeitos. A leitura em 115 e a
  cópia de `$7F:C840` após a pausa ainda estão sendo investigadas. O [controle de custo da recuperação](p02-x3-recovery-clock.md)
  atribui 30.886 ciclos na visita 763 e ainda importa 7.318 da medição.
  Uma execução independente precisa dispensar esses custos medidos.

A validação audiovisual final ainda requer a mesma origem, os quadros
consecutivos RGB24 e os blocos PCM16 sincronizados. O comparador é opcional.
Não há áudio real emparelhado neste lote.

## Evidência a coletar no Windows

B227 e B379 aguardam as medições Direct3D 9 no equipamento afetado.
Veja a [coleta de B397](windows-evidence-2026-12-31.md). Ainda faltam o manifesto e a faixa do comando `$22` da instalação afetada. O extrator já inclui o banco `$51`. O coletor passou em três testes com arquivos artificiais e em 21 verificações vizinhas. Os três casos continuam abertos.
