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

O lote seguinte passou em 510 testes Release com recursos locais,
35 controles de CPU e 11 testes de integração do espelho e do estudo
de contato. Após a mudança da comporta e da ordem na entrada do Moth,
passaram as 426 verificações de integração específicas. Os resultados
não incluem uma sessão Direct3D 9.

Os cinco patches do adendo passaram pela verificação individual de
aplicação. A integração incluiu testes e ajustes além dos rascunhos.
O gerador experimental de HUD ficou fora do projeto.

## Comportamento no motor

| ID | Verificação feita | Limite ou próximo passo |
|---|---|---|
| B195 | [Kaiser](b195-kaiser-engine.md) com cenário, paleta e prioridade entre objetos. Foram comparadas 48 amostras da CPU com a sala e 20 leituras de vídeo com OAM, VRAM e CGRAM. As duas rotas de saída reproduziram 7.751 imagens cada no BizHawk normal e pausado. | A projeção cobre 589 telas com BG2 ativo e a ordem em 490 atualizações. Em 7332 some o plano e em 7333 saem as peças da OAM. Falta conferir o míssil junto com a explosão. |
| B220 | [Chegada no Crab](b220-crab-arrival.md) com 18 e 32 HP. O feixe, a posição da pose 63, a ativação de BG3 e o primeiro ciclo de respiração agora usam as visitas da CPU. | O [teste de apresentação](b220-crab-scanout.md) cobre os dois modos de slots e a ordem da comporta. |
| B275 | [A descida](b275-sigma-shaft-alignment.md) agora para nas 12 visitas a partir de D319 e retém as duas velocidades ao orientar X. A mesma entrada produz a mesma posição nos dois trajetos. | Seis amostras cobrem BG1 e BG2 com prioridade e cores. Falta a imagem composta com os objetos. |
| B277/B278 | [Neo Sigma](b277-b278-engine.md) preserva a velocidade na saída do teto e a direção após a garra. A carga do feixe altera as cores OBJ. | Comparação de software. Falta o vídeo do dispositivo. |
| B403 | `f201cdd4f` mantém a visita de entrada da pausa após a lógica dos atores e usa a entrada real na pose parada do Ostrich. Passaram as oito admissões, os dois limites do enchimento e a retomada após Start. | As 19 ramificações de emulador cobrem Ostrich. A cobertura do motor para os outros sete inclui os testes de admissão. |
| B405/B406 | [Saída do hub](b405-rematch-engine.md) nos dois relógios e nas três formas de avançar a fala. A [campanha](b406-return-engine.md) passa pela senha e pelo seletor após a oitava vitória. Chega à fase 5, variante 4, ponto 0 e preserva a sessão. | Testadas seis senhas e cinco restaurações de estado. Conferir a coleta dos tanques durante a sessão e os pixels dos menus. |
| B407/B408/B409/B410 | [Zero e o piso](b409-floor-engine.md). Os dois controles de CPU e os casos no pacote distinguem três explosões superiores de quatro. A ordem, o comando de Zero e as três rotas normais continuam cobertos. | O [relógio do ataque](b275-sigma-shaft-alignment.md) explica os 54 e 46 HP alternados. Os controles exercitam as duas fases do contato e a virada de 255 para 0. |
| B411/B412 | [Bosspider](b411-b412-engine.md) mantém o corpo visível durante 24 visitas de invulnerabilidade. A linha 0 fica restrita ao impacto. As pontes usam a linha 5 no recolhimento. | Os testes cobrem paleta, dano e chamadas de desenho. |
| B413/B414 | [Rangda](b413-b414-engine.md) cobre as seis ordens de destruição e o retorno do nariz vivo nos dois modos. A ordem inclui os objetos do mesmo plano. | Quatro verificações históricas dependem da compilação antiga. |
| B415 | O catálogo corrigido em `bcd0343ec` já pertence à base. | Mantidos os seis pontos válidos da Sigma III de X1. |

## Capturas e gravações

Foram conferidos 39 BK2 e 82.987 entradas. As comparações de componentes
abaixo não habilitam nenhuma gravação em `verified-movies.json`.

* **B220.** Foram reproduzidas as 421 imagens originais do diagnóstico em
  BSNESv115+ com 256 × 224 pixels. As duas passagens coincidem entre si e
  com os hashes anteriores. O ensaio carrega o estado de *Sea Canthller*
  e, após a amostra zero, grava 1 em `$1FB4`, 6 em `$D2` e 1 em `$D6`.
  O motor parte do checkpoint 1 da fase 3, sem comandos, com 18 HP e
  semente 45320. Para o estado na WRAM, a visita t do motor corresponde
  a t+61 na captura. Comparar o vídeo assim produz 262/360 coincidências
  nos dois modos de slots.
  A OAM, a CGRAM e a imagem da visita só chegam à tela seguinte.
  No recorte de apresentação t+62, o total com os limites ativos
  passou de 332 para 359 coincidências em 359 pares, incluindo 107
  telas pretas e 252 visíveis. Sem limites, a correção da inicialização
  do pai e das peças elevou o resultado de 354 para 359. As diferenças
  na comporta em t323, 327, 331, 335 e 339 desapareceram. O ensaio usa o
  compositor de software.
  Em separado, a CPU reproduziu as entradas 1 a 805 de *Sea Canthller*
  sem os três ajustes desse diagnóstico.
* **P01 · Begin with Neons.** O [ensaio de interrupções](../x2-moth-interrupt-boundary.md)
  chegou ao display 917. Inclui a vida extra, a descida até o coração,
  a retomada após a coleta, a carga ao pousar e a inversão do dash.
  No trecho de 492 a 917 foram conferidos 3.319 tempos e 23.004 bytes
  selecionados. O controle recebe dados do estado original e verifica
  componentes da fase. As 727 chamadas produziram 4.597 registros.
  Com o carregamento correto dos atributos, desapareceram 1.485 diferenças
  de prioridade e paleta e 14 de altura das faíscas. O endereço de origem
  confirmou a ordem dos oito pares empatados. Restam a coordenada X, a
  disposição na OAM final e a composição dos pixels.
* **P02/P04 · Frost Shield.** A [retomada da pausa](p02-x3-pause-effects.md)
  e as [marcas da câmera](p02-x3-camera-markers.md) preservam os efeitos
  e as paletas. A [ordem de envio](p02-x3-sprite-submission.md) coincide
  nos 12.927 pares comparados, inclusive 2.844 que antes se invertiam na mesma lista. As
  [transferências gráficas](p02-x3-object-uploads.md) totalizam 431 pacotes
  de 181.568 bytes nas 721 chamadas, com 181 solicitações de paleta
  completa e 26 parciais. A [leitura do estado inicial](p02-x3-starting-links.md)
  recupera os vínculos de 151 eventos. O relógio controlado detecta a espera em 733.
  A simulação independente diverge em 734. O [ensaio da recuperação](p02-x3-recovery-clock.md)
  ainda usa custos externos. As capturas de quatro trajetos do Catfish e
  de *Tornado Fang* permitiram testar câmera e componentes da armadura.

A validação audiovisual final ainda requer a mesma origem, os quadros
consecutivos RGB24 e os blocos PCM16 sincronizados. O comparador é opcional.
Não há áudio real emparelhado neste lote.

## Evidência a coletar no Windows

B227 e B379 aguardam as medições Direct3D 9 no equipamento afetado.
Veja o [roteiro de coleta para os três casos](windows-evidence-2026-12-31.md). Ainda faltam o manifesto e a faixa do comando `$22` da instalação afetada. O extrator já inclui o banco `$51`. O coletor passou em três testes com arquivos artificiais e em 21 verificações vizinhas. Os três casos continuam abertos.
