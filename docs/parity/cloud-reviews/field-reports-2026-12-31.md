# Relatos de 31/12/2026 após a primeira transferência

A [retomada da meta](RETOMADA.md) indica a próxima ação prioritária.
Este índice preserva os sintomas, as correções e o que conferir no jogo
sem depender dos prints. Complementa os [relatos anteriores](field-reports-2026-12-27.md),
o [adendo da manhã](field-addendum-2026-12-31.md) e o
[diário de integração](engine-followup-2026-12-31.md).
Cada linha informa uma regra coberta por ensaios delimitados. Permanece
a conferência de apresentação no equipamento do jogador. Os números dos
quadros de cada estudo usam a origem declarada naquele estudo.

## X2 na fortaleza

| ID | Relato e correção no XSharp | Conferência que deve ser preservada |
| --- | --- | --- |
| B416 | X podia ficar na pose de queda na chegada de Serges Tank. `4460f2b77` usa a plataforma em movimento ao iniciar a espera. | [Repetir a entrada com e sem carga](b416-b419-x2-fortress-contact.md). |
| B417 | O inimigo de esteiras parecia imune ao Crystal Hunter. `e5661534c` congela Tiranos se sobreviver. Um tiro que ele já lançou ainda pode atingir X. | [Distinguir o alvo do projétil](b417-tiranos-crystal.md). |
| B418 | A fileira de espinhos de Agile Flyer cobria o chefe. `5ac80146d` ajusta a sobreposição ao casco. | [Comparar também os satélites e o disparo dividido](b418-agile-order.md). |
| B419 | A descarga podia ferir X na escalada lateral. `6adb8c68f` considera a submissão visível anterior. | [Conferir os dois cantos](b416-b419-x2-fortress-contact.md) em escalada contínua. No ensaio de contato o limite fica entre −39 e −40. |

## X3 na última fase

| ID | Relato e correção no XSharp | Conferência que deve ser preservada |
| --- | --- | --- |
| B420 e B421 | [Escotilha e caminhada](b420-b425-sigma-entry.md) em `ede35293e`. O pedido de espera preserva a pose de entrada e a resolução do piso antes da caminhada. | Chegar pela esquerda, com carga, e tentar inverter ou saltar sob controle da cena. |
| B422, B423 e B425 | [Trocas musicais](b420-b425-sigma-entry.md) em `ede35293e`. O encerramento da música passa da porta ao chefe e os combates pedem `$2D` e `$2E`. Após a derrota, `$1B` precede a mensagem. | O teste com saída muda confere comandos, volume e canal. A escuta no dispositivo continua separada. |
| B424 | `74450d73e` atualiza a prioridade do [escudo de Cap Sigma](b424-cap-shield.md) nos dois marcadores de tiro. | Conferir em salto, parado e nas duas direções. |
| B426 | A cabeça de Kaiser podia aparecer deslocada só na primeira tentativa. `f00b75960` troca a orientação na montagem da segunda forma. | [Derrotar Cap virado para cada lado](b426-b431-kaiser-handoff-and-laser.md). Validar rosto e dano no ponto fraco. |
| B427 | O feixe ficava preto. `49d476df1` usa a [cor de fundo](b426-b431-kaiser-handoff-and-laser.md) `$7210`, RGB (128, 128, 224). | Conferir os dois ângulos e os objetos que continuam visíveis. |
| B428 | A direção parecia variar mesmo com X no alto. A [altura é lida no início da carga](b426-b431-kaiser-handoff-and-laser.md). Y relativo 95 seleciona cima, 96 seleciona baixo. | Mudar de altura após a decisão. A posição na emissão visível não altera a escolha. |
| B429 | A abertura de Sigma se repetia ao morrer e voltar. Campanha e seletor guardam [as duas formas separadamente](b429-sigma-retry-messages.md) em `1c5364102` e `1491665e7`. | Morrer antes e depois da troca. A última reserva ainda permite retorno. Após Game Over as falas voltam. O sandbox reinicia o histórico após vitória ou troca de fase. BK2 importado segue os pedidos originais. |
| B430 | `033ee5991` separa a escolha de sala e as [apresentações de Bit, Byte e Vile](b430-boss-introductions.md). | Manter os bits nativos de cada chefe, a espera, o enchimento e a música. Evitar uma regra única para todo diálogo. |
| B431 | O laser estava silencioso. `49d476df1` seleciona o [banco de efeitos da fase](b426-b431-kaiser-handoff-and-laser.md) para `$73` e `$72`. | Conferir carregamento e emissão no dispositivo com o pacote local. |
| B432 | A superfície da lava ficava parada. `40eaec202` usa [três padrões de superfície](b432-b433-kaiser-rise.md). | Acompanhar a animação enquanto a altura muda. |
| B433 | A lava esperava X escalar. `df235529d` libera o [avanço vertical](b432-b433-kaiser-rise.md) durante a trava horizontal. | Testar parado até morrer e também durante a escalada até a saída. |
| B434 | Faltava a caminhada para a direita no alto. `400ee8f1f` assume o comando em X=2032 e segue até 2779. [Zero ou Doppler](b434-final-corridor.md) intervém conforme o bit 6 de `$1FB2`. | Com avanço mantido, os quatro diálogos fecham na atualização esperada nas oito combinações de rota, sabre e alocação. Conferir toques intermitentes. Créditos e áudio no dispositivo ficam fora deste ensaio. |

## X1, D-Rex e cápsulas

| ID | Relato e correção no XSharp | Conferência que deve ser preservada |
| --- | --- | --- |
| B435 | `a9a0fe44c` deixa a [energia do D-Rex](b435-b437-drex.md) atrás das duas metades durante a carga. | Comparar carga, faíscas, lançamento e voo. |
| B436 | A base empurrava X para dentro da parede. O mesmo lote resolve o [contato contra o cenário](b435-b437-drex.md). | Receber o ataque nos dois extremos da sala. |
| B437 | A parte superior conservava as cores normais durante a explosão. O mesmo lote cobre [as duas metades](b435-b437-drex.md) no clarão e restauração. | Dar o golpe final durante a cintilação e observar a tela branca. |
| B438 | Os gráficos da cápsula passavam pelo piso nas fases de Eagle e Chameleon. `74ba26346` aplica a [máscara de subida](b438-capsule-rise.md). | Verificar as 48 visitas de subida, a disputa por slots e o retorno de RT-55J. |

## X3, abertura, Zero, Mac e Maoh

| ID | Relato e correção no XSharp | Conferência que deve ser preservada |
| --- | --- | --- |
| B439 | A [barra de X](b439-x3-intro-life.md) fica oculta durante o voo. `9d4dbbe86` espera a saída do parceiro e o pedido de READY. | A exibição na referência começa em 2945. Comparar a janela específica do voo. |
| B440 | X aparecia sem armadura no voo. `94def5bc3` aplica a [composição de cada peça](b440-b441-x3-intro-armor.md). | Testar peças isoladas, combinações e chip dourado com os bancos atualizados. |
| B441 | X perdia a armadura na captura e dava as costas a Mac. O lote preserva o equipamento e a [orientação da pose](b442-b444-mac-handoff.md) até o resgate. | Ver o impacto, a subida e o prisioneiro durante o controle de Zero. Os perfis mistos usam a peça correspondente de X3. |
| B442 | X subia sozinho. `76bd217a2` inclui o [dispositivo](b442-b444-mac-handoff.md), a aproximação e o vínculo 32 pixels acima de X. | Conferir a chegada antes da subida e o suporte na sala seguinte. |
| B443 e B444 | A música da fase continuava até a entrada de Zero. O mesmo lote [encerra a faixa e pede o tema de Zero](b442-b444-mac-handoff.md) ao devolver o controle. | Conferir a ordem de `$F6`, `$F1`, a entrada virada para a frente e `$31`. |
| B445 | Zero se movia de costas. `adf1b0b85` corrige [orientação e pivôs](b445-zero-cells.md), inclusive na chegada e no resgate. | Conferir corpo, cabelo e ponto de tiro nas duas direções. |
| B446 | Zero mantinha a pose de tiro ao receber dano. `88aac99b9` aplica o [relógio de recuo](b446-zero-actions.md). | Preservar a revisão dos 136 seletores e a interrupção do tiro nos perfis visitantes. |
| B447 | O tiro carregado usava imagens de X. `a65be1b08` usa [os disparos de Zero](b447-zero-buster.md). | Conferir os dois níveis de carga e o encadeamento com o sabre. |
| B448 | O sabre usava rosa e azul. `adf1b0b85` aplica [paleta verde e prioridade própria](b445-zero-cells.md). | Conferir 126 imagens de corpo e 14 da lâmina nas duas direções. |
| B449 | Na escada, Zero ficava na pose de disparo. `d4a108f2a` confere [escadas, paredes e transições](b449-zero-movement.md) em 29 percursos e 2.906 visitas. | Manter a posição, a célula e a orientação por chamada. |
| B450 | Zero conseguia usar as armas de X. `b2e8022bb` separa [menu, seleção e inventário](b450-zero-equipment.md). | Testar atalhos e menu, depois recuperar X com o arsenal intacto. |
| B361 | A sala de Mac tinha regiões corrompidas. `666ebfbcb` mantém o [banco de cenário](b361-mac-engine.md). A [rota contínua](b361-b452-intro-course.md) detectou ainda um tremor residual de três pixels, corrigido em `7d600900a`. | A câmera da luta fica em (6144, 512), Mac em (6320, 671). Só o suporte destruído após a morte de Mac libera a conversa. |
| B451 | A última porta liberava X sem a cena. `8985628c4` transfere o controle para a [caminhada automática](b451-maoh-approach.md). | Soltar o controle, observar o movimento até o centro e a subida antes da barra do chefe. |
| B362 e B452 | Maoh não lutava. `ee8d3d0d5`, `2aee378fa` e `35f75efe6` cobrem [olho, braços, chão, dano, derrota e saída](b362-maoh-floor.md). | Manter a comparação de CPU com origem controlada e os quatro percursos com entradas do jogador até a troca de fase. |

## Como reencontrar o código

No XSharp use `git show --stat HASH` para localizar arquivos de um lote e
`git log --oneline --ancestry-path HASH..origin/master` para conferir as
mudanças seguintes. Rode os filtros da nota correspondente antes da
suíte ampliada. As alterações de pesquisa são sincronizadas pelo
gerador do XSharp. Não edite manualmente o manifesto do espelho.
