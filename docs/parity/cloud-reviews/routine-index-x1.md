# X1 · Rotinas, testes e limites

[Voltar ao balanço](research-handoff.md) · 550 fichas · 2.139 observações nas seções de questões abertas.

A primeira coluna liga o primeiro bloco listado ao assembly comentado.
O arquivo usa a ROM sem cabeçalho de copiador. O endereço de execução
pode apontar para WRAM quando a rotina é copiada no início do jogo.
O número de entradas inclui a fila original e as sondagens posteriores.
Uma rotina pode ser alcançada como dependência sem ter entrada própria.

As frações indicam inícios executados sobre inícios anotados e desvios
vistos nos dois sentidos sobre desvios condicionais. Um traço indica
ausência de execução atribuída na tabela. Cada link em Limites leva
às ressalvas da ficha, que podem incluir resultados negativos, condições
fornecidas ou hipóteses. Uma ressalva não equivale a um defeito.
Há blocos compartilhados, por isso somar as linhas duplicaria instruções.

Consulte também [despacho](../native-dispatch/x1.md), [eventos](../native-placements/x1.md),
[chamadas](../native-code/x1-calls.md) e [lacunas por banco](banks.md#x1).

## Banco 00

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`00:8000`](../native-code/x1/x1-boot-scheduler.md) | `000000` | Reset vector, register stream and first task | 4 | 110/114 | 5/5 | [3](../native-code/x1/x1-boot-scheduler.md#open-questions) |
| [`00:8003`](../native-code/x1/x1-shared-808b90.md) | `000003` | VRAM initialization at $80:8B90 and the two destination selectors | 0 | 363/510 | 19/26 | [4](../native-code/x1/x1-shared-808b90.md#open-questions) |

## Banco 80

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`80:801B`](../native-code/x1/x1-actor-08.md) | `00001B` | Launch Octopus homing missiles in the enemy pool | 0 | 302/479 | 23/41 | [6](../native-code/x1/x1-actor-08.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-12.md) | `00001B` | Road Attacker shell, reciprocal slot links, suspension and rider contact | 0 | 342/487 | 25/54 | [4](../native-code/x1/x1-actor-12.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-15.md) | `00001B` | Spiky shell, slope recovery and exposed-wheel countdown | 49 | 229/505 | 17/58 | [7](../native-code/x1/x1-actor-15.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-26.md) | `00001B` | Sigma summons enemy $26 before his first battle | 0 | 142/1.310 | 13/131 | [5](../native-code/x1/x1-actor-26.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-2e.md) | `00001B` | Metall C-15 chase gate and aimed shot | 0 | 156/427 | 11/46 | [5](../native-code/x1/x1-actor-2e.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-30.md) | `00001B` | Dig Labour pickaxe timing, owner feedback and exhausted shot slots | 4 | 482/678 | 27/60 | [5](../native-code/x1/x1-actor-30.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-36.md) | `00001B` | Jamminger pursuit, contact latch and escape | 0 | 62/306 | 7/38 | [5](../native-code/x1/x1-actor-36.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-3e.md) | `00001B` | Main $3E counts and releases Tombots | 0 | 195/494 | 17/41 | [4](../native-code/x1/x1-actor-3e.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-4b.md) | `00001B` | Six replenished actors with timed vertical motion | 0 | 453/467 | 32/41 | [2](../native-code/x1/x1-actor-4b.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-4e.md) | `00001B` | Capsule overlay $4E and the two award updates | 0 | 270/439 | 15/32 | [4](../native-code/x1/x1-actor-4e.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-5b.md) | `00001B` | Mega Tortoise side checks, launch markers and bomb lifecycle | 0 | 93/372 | 6/35 | [3](../native-code/x1/x1-actor-5b.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-66.md) | `00001B` | Stage 09 actor $66, encounter phases and the Arm Parts decision | 0 | 423/1.095 | 24/92 | [4](../native-code/x1/x1-actor-66.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-flamer.md) | `00001B` | Flamer from the stage 05 crossing to the fourth link | 9 | 729/744 | 61/75 | [5](../native-code/x1/x1-actor-flamer.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-ladder-yadder.md) | `00001B` | Ladder Yadder timing, mirrored offsets and contact queues | 0 | 216/409 | 12/29 | [4](../native-code/x1/x1-actor-ladder-yadder.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-actor-scrap-robo.md) | `00001B` | Passenger stun round and rescue actor allocation | 5 | 512/542 | 22/37 | [4](../native-code/x1/x1-actor-scrap-robo.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-camera-lock.md) | `00001B` | Camera lock rectangles and directional resource crossings | 107 | 217/224 | 19/19 | [3](../native-code/x1/x1-camera-lock.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-event-0d.md) | `00001B` | Power-plant background bands and two-page transition | 23 | 388/389 | 33/36 | [5](../native-code/x1/x1-event-0d.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-flame-mammoth.md) | `00001B` | Flame Mammoth phase transitions, attack selection and burst resumption | 2 | 453/782 | 26/81 | [3](../native-code/x1/x1-flame-mammoth.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f336-13.md) | `00001B` | Stage 09 moving platforms, partial groups and player contact | 5 | 363/366 | 41/45 | [4](../native-code/x1/x1-pool-f336-13.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f336-14.md) | `00001B` | Sigma stage 2 moving platforms and paired crossing gates | 3 | 357/360 | 41/45 | [5](../native-code/x1/x1-pool-f336-14.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f3cf-08.md) | `00001B` | Chill Penguin freeze timer and four-way ice fragments | 0 | 131/445 | 12/50 | [5](../native-code/x1/x1-pool-f3cf-08.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f3cf-0b.md) | `00001B` | Family 1 effect $0B, player-state filters and asymmetric tracking | 6 | 252/258 | 25/25 | [4](../native-code/x1/x1-pool-f3cf-0b.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f3cf-28.md) | `00001B` | Factory actor $2A particle batches in the type 1 pool | 0 | 287/423 | 31/52 | [4](../native-code/x1/x1-pool-f3cf-28.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f3cf-2d.md) | `00001B` | Intro carrier passenger clamp and armor timing | 0 | 694/829 | 59/77 | [4](../native-code/x1/x1-pool-f3cf-2d.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f3cf-3b.md) | `00001B` | Rangda Bangda nose attachment and slot lifetime | 0 | 432/681 | 32/61 | [4](../native-code/x1/x1-pool-f3cf-3b.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f3cf-3f.md) | `00001B` | Player lock via projectile $2F and family 1 overlay $3F | 0 | 304/474 | 30/47 | [4](../native-code/x1/x1-pool-f3cf-3f.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f6a5-00.md) | `00001B` | Normal buster admission, reflection and deferred impact | 2 | 732/774 | 70/96 | [6](../native-code/x1/x1-pool-f6a5-00.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f6a5-01.md) | `00001B` | X1 semi-charged Buster, muzzle attachment, flight and retirement | 0 | 472/643 | 45/80 | [3](../native-code/x1/x1-pool-f6a5-01.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f6a5-04.md) | `00001B` | Hadouken command, projectile and collision responses | 2 | 872/885 | 77/98 | [4](../native-code/x1/x1-pool-f6a5-04.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f6a5-08.md) | `00001B` | Normal Chameleon Sting launch, three-way split and projectile retirement | 0 | 606/757 | 57/93 | [3](../native-code/x1/x1-pool-f6a5-08.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f6a5-0a.md) | `00001B` | Fire Wave $0A, shot admission and the five-step travel window | 0 | 488/624 | 43/80 | [4](../native-code/x1/x1-pool-f6a5-0a.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f6a5-1b.md) | `00001B` | Mine cart attack, owner tracking and full weapon pool behavior | 0 | 694/1.046 | 70/110 | [2](../native-code/x1/x1-pool-f6a5-1b.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f6a5-1d.md) | `00001B` | Upgraded Buster muzzle, repeated contact and the separate $1D selectors | 0 | 787/888 | 74/106 | [6](../native-code/x1/x1-pool-f6a5-1d.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f793-00.md) | `00001B` | Hoganmer spike ball and five chain links, with projectile aliases $00 and $01 | 0 | 614/1.068 | 58/96 | [3](../native-code/x1/x1-pool-f793-00.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f793-0f.md) | `00001B` | Anglerge linked volley and hostile $0F trajectory controller | 0 | 462/941 | 36/89 | [3](../native-code/x1/x1-pool-f793-0f.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f793-19.md) | `00001B` | Thunder Slimer goo, four-shot launch, attachment and release | 0 | 702/724 | 68/86 | [4](../native-code/x1/x1-pool-f793-19.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f793-2a.md) | `00001B` | D-Rex projectile $2A, delayed second slot and leftward flight | 0 | 429/843 | 35/82 | [3](../native-code/x1/x1-pool-f793-2a.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f793-2d.md) | `00001B` | First-form Sigma firing sequence and parent-linked projectile | 0 | 370/681 | 31/74 | [2](../native-code/x1/x1-pool-f793-2d.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-pool-f793-2e.md) | `00001B` | Fortress actor $69, its falling $2E shots and the two-way split | 0 | 600/953 | 47/96 | [4](../native-code/x1/x1-pool-f793-2e.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-service-828011.md) | `00001B` | Palette program loader, destination displacement and status restoration | 1 | 89/109 | 4/5 | [3](../native-code/x1/x1-service-828011.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-shared-8087a2.md) | `00001B` | Long command requests, synchronous transfer control and the queued alternative | 0 | 233/671 | 8/60 | [4](../native-code/x1/x1-shared-8087a2.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-shared-80b301.md) | `00001B` | Stage transfer lists, worker completion and VRAM queue publication | 7 | 388/460 | 21/32 | [3](../native-code/x1/x1-shared-80b301.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-shared-819ffa.md) | `00001B` | Player shot command selection between weapon admission and slot activation | 0 | 488/560 | 49/91 | [3](../native-code/x1/x1-shared-819ffa.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-shared-84a097.md) | `00001B` | Thirty-two directions from explicit points or the player position | 0 | 533/766 | 40/78 | [3](../native-code/x1/x1-shared-84a097.md#open-questions) |
| [`80:801B`](../native-code/x1/x1-shared-84a2a7.md) | `00001B` | Selective weapon and charge-effect reset at $84:A2A7 | 0 | 361/608 | 28/61 | [3](../native-code/x1/x1-shared-84a2a7.md#open-questions) |
| [`80:8168`](../native-code/x1/x1-interrupts.md) | `000168` | Native NMI, IRQ acknowledgements and three frame counters | 2 | 209/313 | 8/23 | [4](../native-code/x1/x1-interrupts.md#open-questions) |
| [`80:81A1`](../native-code/x1/x1-shared-80ee49.md) | `0001A1` | Options repeat delay, opposing directions and paired row redraws | 1 | 152/159 | 16/20 | [4](../native-code/x1/x1-shared-80ee49.md#open-questions) |
| [`80:81BB`](../native-code/x1/x1-service-80e596.md) | `0001BB` | Six button masks, remapping conflicts and weapon-switch edges | 0 | 180/283 | 22/44 | [4](../native-code/x1/x1-service-80e596.md#open-questions) |
| [`80:82C8`](../native-code/x1/x1-service-8082c8.md) | `0002C8` | NMI display gates, VRAM clears and three DMA queues | 4 | 142/158 | 10/15 | [3](../native-code/x1/x1-service-8082c8.md#open-questions) |
| [`80:83C5`](../native-code/x1/x1-shared-8083c8.md) | `0003C5` | Four Mode 7 port writes after the inline queue jump | 4 | 8/8 | n/a | [3](../native-code/x1/x1-shared-8083c8.md#open-questions) |
| [`80:852C`](../native-code/x1/x1-shared-808556.md) | `00052C` | Startup status gates, retained settings and the skip branch with a saved index | 5 | 171/171 | 16/16 | [3](../native-code/x1/x1-shared-808556.md#open-questions) |
| [`80:88A2`](../native-code/x1/x1-shared-8088a2.md) | `0008A2` | X1 positional requests, signed offsets and the interrupt queue | 1 | 677/1.223 | 52/106 | [5](../native-code/x1/x1-shared-8088a2.md#open-questions) |
| [`80:891B`](../native-code/x1/x1-shared-80891b.md) | `00091B` | Transition display reset, direct-page aliases and deferred register writes | 4 | 520/669 | 23/34 | [3](../native-code/x1/x1-shared-80891b.md#open-questions) |
| [`80:8979`](../native-code/x1/x1-pause-open.md) | `000979` | Pause opening, cursor search and selection on close | 0 | 190/604 | 18/75 | [5](../native-code/x1/x1-pause-open.md#open-questions) |
| [`80:8A45`](../native-code/x1/x1-shared-808a45.md) | `000A45` | Transition reset, pending map clears and the task yield at $80:8A45 | 0 | 622/872 | 32/52 | [4](../native-code/x1/x1-shared-808a45.md#open-questions) |
| [`80:8A7B`](../native-code/x1/x1-shared-808aea.md) | `000A7B` | Seven-byte transfer parser and the exact bank-end exception | 2 | 128/128 | 7/8 | [5](../native-code/x1/x1-shared-808aea.md#open-questions) |
| [`80:8BCB`](../native-code/x1/x1-shared-808bcb.md) | `000BCB` | Seven-channel HDMA reset, pause backup and deferred reactivation | 0 | 449/695 | 17/30 | [4](../native-code/x1/x1-shared-808bcb.md#open-questions) |
| [`80:8C4E`](../native-code/x1/x1-shared-8092a2.md) | `000C4E` | Three-choice title menu, idle expiry and confirmation wait | 3 | 226/248 | 12/15 | [3](../native-code/x1/x1-shared-8092a2.md#open-questions) |
| [`80:8C64`](../native-code/x1/x1-shared-80a676.md) | `000C64` | Opening scene, two text workers and progress-gated camera changes | 3 | 338/359 | 13/22 | [3](../native-code/x1/x1-shared-80a676.md#open-questions) |
| [`80:8CB1`](../native-code/x1/x1-shared-809390.md) | `000CB1` | Staged map palette change and the two scrolling palette sequences | 1 | 325/328 | 20/24 | [3](../native-code/x1/x1-shared-809390.md#open-questions) |
| [`80:8CB1`](../native-code/x1/x1-shared-80e3df.md) | `000CB1` | Attract demonstration, input run lengths and restoration at end | 15 | 210/224 | 6/8 | [4](../native-code/x1/x1-shared-80e3df.md#open-questions) |
| [`80:8D23`](../native-code/x1/x1-shared-80935d.md) | `000D23` | Two palette programs, three transfer requests and the final task suspension | 1 | 80/80 | 3/3 | [3](../native-code/x1/x1-shared-80935d.md#open-questions) |
| [`80:90A7`](../native-code/x1/x1-shared-8090c3.md) | `0010A7` | Stage-entry vertical sweep through equality and one overshoot | 9 | 87/87 | 8/8 | [4](../native-code/x1/x1-shared-8090c3.md#open-questions) |
| [`80:90A7`](../native-code/x1/x1-shared-809126.md) | `0010A7` | Attract gameplay exit priority, post-restore random draw and short return | 9 | 60/60 | 6/6 | [5](../native-code/x1/x1-shared-809126.md#open-questions) |
| [`80:90B8`](../native-code/x1/x1-proximity.md) | `0010B8` | Event ownership, four slot pools and proximity retirement | 21 | 393/417 | 28/36 | [6](../native-code/x1/x1-proximity.md#open-questions) |
| [`80:9112`](../native-code/x1/x1-event-dispatch.md) | `001112` | Type 2 slot dispatch, retirement and camera admission | 14 | 407/408 | 30/33 | [10](../native-code/x1/x1-event-dispatch.md#open-questions) |
| [`80:925C`](../native-code/x1/x1-shared-8089e1.md) | `00125C` | Inline VRAM queue, selector flags and packet lengths | 1 | 101/101 | 10/10 | [5](../native-code/x1/x1-shared-8089e1.md#open-questions) |
| [`80:9341`](../native-code/x1/x1-shared-878000.md) | `001341` | Modal display, ascending digit slots and the editor cursor | 3 | 214/234 | 16/17 | [3](../native-code/x1/x1-shared-878000.md#open-questions) |
| [`80:934F`](../native-code/x1/x1-shared-80ecfb.md) | `00134F` | Options binding masks, six inline rows and two hexadecimal counters | 1 | 269/278 | 16/19 | [4](../native-code/x1/x1-shared-80ecfb.md#open-questions) |
| [`80:94D1`](../native-code/x1/x1-life-cycle.md) | `0014D1` | Heart capacity, death completion and spare lives | 6 | 469/548 | 33/45 | [5](../native-code/x1/x1-life-cycle.md#open-questions) |
| [`80:94D9`](../native-code/x1/x1-shared-809f01.md) | `0014D9` | Reset nine inventory words before enabling pause row nine | 1 | 60/67 | 5/7 | [3](../native-code/x1/x1-shared-809f01.md#open-questions) |
| [`80:953F`](../native-code/x1/x1-shared-818000.md) | `00153F` | Stage-select cursor positioning and confirmation hold | 0 | 176/632 | 14/74 | [3](../native-code/x1/x1-shared-818000.md#open-questions) |
| [`80:953F`](../native-code/x1/x1-stage-route.md) | `00153F` | Stage Select cursor, confirmation and stage handoff | 1 | 49/454 | 4/54 | [3](../native-code/x1/x1-stage-route.md#open-questions) |
| [`80:9579`](../native-code/x1/x1-shared-809604.md) | `001579` | First-visit stage introduction, counter-driven holds and converging cameras | 2 | 466/466 | 23/24 | [3](../native-code/x1/x1-shared-809604.md#open-questions) |
| [`80:95A6`](../native-code/x1/x1-shared-80abb0.md) | `0015A6` | Optional weapon demonstration, text waits and scripted player input | 1 | 547/559 | 30/32 | [3](../native-code/x1/x1-shared-80abb0.md#open-questions) |
| [`80:961E`](../native-code/x1/x1-shared-80bad7.md) | `00161E` | Second layout directory and the independent background map base | 1 | 86/86 | 1/1 | [3](../native-code/x1/x1-shared-80bad7.md#open-questions) |
| [`80:9952`](../native-code/x1/x1-shared-809f0f.md) | `001952` | Stage entry refills owned words, including the ninth record | 1 | 47/47 | 6/6 | [3](../native-code/x1/x1-shared-809f0f.md#open-questions) |
| [`80:9976`](../native-code/x1/x1-checkpoint-loader.md) | `001976` | Checkpoint directory, camera preload and player handoff | 7 | 323/340 | 17/22 | [4](../native-code/x1/x1-checkpoint-loader.md#open-questions) |
| [`80:9976`](../native-code/x1/x1-shared-809a07.md) | `001976` | Checkpoint handoff, READY lifetime and the separate victory transition | 4 | 156/156 | 15/15 | [3](../native-code/x1/x1-shared-809a07.md#open-questions) |
| [`80:9BFF`](../native-code/x1/x1-shared-87813b.md) | `001BFF` | Modal figure slots, cursor acquisition and the 39-visit idle animation | 1 | 170/187 | 11/13 | [3](../native-code/x1/x1-shared-87813b.md#open-questions) |
| [`80:9C13`](../native-code/x1/x1-shared-80a1ca.md) | `001C13` | First post-Sigma record, equipment transfer and the enclosing scene clock | 11 | 227/227 | 13/13 | [7](../native-code/x1/x1-shared-80a1ca.md#open-questions) |
| [`80:9DB4`](../native-code/x1/x1-shared-809e36.md) | `001DB4` | Checkpoint loader, paired task gates and stage resource publication | 3 | 126/126 | 6/6 | [3](../native-code/x1/x1-shared-809e36.md#open-questions) |
| [`80:9DD3`](../native-code/x1/x1-shared-80d902.md) | `001DD3` | Sixteen reserved OAM entries, player HP segments and the idle HUD phase | 3 | 164/164 | 8/8 | [4](../native-code/x1/x1-shared-80d902.md#open-questions) |
| [`80:9E7E`](../native-code/x1/x1-shared-809ec3.md) | `001E7E` | Pause snapshot of the six presentation queues and the weapon-change pass | 1 | 141/148 | 20/20 | [3](../native-code/x1/x1-shared-809ec3.md#open-questions) |
| [`80:A051`](../native-code/x1/x1-shared-80a258.md) | `002051` | Moving scene record and the four random draws after each successful allocation | 1 | 88/88 | 5/5 | [3](../native-code/x1/x1-shared-80a258.md#open-questions) |
| [`80:A054`](../native-code/x1/x1-shared-80a2cd.md) | `002054` | Dedicated 31-record pass and retirement on the first negative marker | 1 | 49/49 | 5/5 | [3](../native-code/x1/x1-shared-80a2cd.md#open-questions) |
| [`80:A054`](../native-code/x1/x1-shared-80a441.md) | `002054` | Fixed scene record and its position behind the small-record queue | 1 | 60/60 | 5/5 | [3](../native-code/x1/x1-shared-80a441.md#open-questions) |
| [`80:A057`](../native-code/x1/x1-shared-80a371.md) | `002057` | Delayed follower, five pose scripts and the post-submission X copy | 1 | 103/103 | 8/8 | [3](../native-code/x1/x1-shared-80a371.md#open-questions) |
| [`80:A8B7`](../native-code/x1/x1-shared-80e709.md) | `0028B7` | Text attributes and the optional next-cell write | 3 | 161/161 | 5/6 | [3](../native-code/x1/x1-shared-80e709.md#open-questions) |
| [`80:A91B`](../native-code/x1/x1-shared-808147.md) | `00291B` | Cancel a scheduled worker by slot or seven-bit mask | 3 | 82/90 | 6/9 | [3](../native-code/x1/x1-shared-808147.md#open-questions) |
| [`80:B584`](../native-code/x1/x1-service-80b58d.md) | `003584` | Foreground and background preload build sixteen rows of paired transfer records | 3 | 244/244 | 4/5 | [7](../native-code/x1/x1-service-80b58d.md#open-questions) |
| [`80:B5E6`](../native-code/x1/x1-service-80b5e6.md) | `0035E6` | Camera boundary checks and paired column transfers | 0 | 260/260 | 7/7 | [3](../native-code/x1/x1-service-80b5e6.md#open-questions) |
| [`80:BAD8`](../native-code/x1/x1-stage-variant.md) | `003AD8` | Progression gates and foreground scene substitutions | 2 | 202/212 | 13/15 | [3](../native-code/x1/x1-stage-variant.md#open-questions) |
| [`80:BCD1`](../native-code/x1/x1-shared-808be4.md) | `003CD1` | Stage Select rectangle rows appended to the VRAM queue | 1 | 128/160 | 9/12 | [3](../native-code/x1/x1-shared-808be4.md#open-questions) |
| [`80:BCD1`](../native-code/x1/x1-shared-80c262.md) | `003CD1` | Stage information panel, priority clear and delayed single-cell updates | 1 | 116/158 | 8/12 | [3](../native-code/x1/x1-shared-80c262.md#open-questions) |
| [`80:C18D`](../native-code/x1/x1-shared-80c18d.md) | `00418D` | X1 stage-select window HDMA by progress mask | 0 | 201/786 | 11/57 | [4](../native-code/x1/x1-shared-80c18d.md#open-questions) |
| [`80:C2FF`](../native-code/x1/x1-shared-80c2ff.md) | `0042FF` | Stage Select HDMA address updates and the four channel records | 2 | 201/823 | 8/44 | [5](../native-code/x1/x1-shared-80c2ff.md#open-questions) |
| [`80:C454`](../native-code/x1/x1-shared-80c590.md) | `004454` | Pause resource load and return, direct VRAM access and the parallel stage preload | 2 | 362/374 | 13/13 | [4](../native-code/x1/x1-shared-80c590.md#open-questions) |
| [`80:C482`](../native-code/x1/x1-shared-80c9ae.md) | `004482` | Pause display snapshot, window overrides and four actor view bytes | 1 | 98/104 | n/a | [3](../native-code/x1/x1-shared-80c9ae.md#open-questions) |
| [`80:C48A`](../native-code/x1/x1-shared-80da31.md) | `00448A` | Boss gauge reservation, dirty health and five display phases | 2 | 164/167 | 8/8 | [4](../native-code/x1/x1-shared-80da31.md#open-questions) |
| [`80:C601`](../native-code/x1/x1-shared-80cc56.md) | `004601` | Pause HP packet, short end cell and reserve redraw order | 1 | 185/192 | 12/16 | [3](../native-code/x1/x1-shared-80cc56.md#open-questions) |
| [`80:C8DB`](../native-code/x1/x1-shared-80c8db.md) | `0048DB` | Pause armor overlay selection and record lifetime | 2 | 216/412 | 10/18 | [3](../native-code/x1/x1-shared-80c8db.md#open-questions) |
| [`80:CEB0`](../native-code/x1/x1-shared-80ceb0.md) | `004EB0` | Scaled integer distance and the different timers derived from it | 1 | 290/668 | 23/56 | [6](../native-code/x1/x1-shared-80ceb0.md#open-questions) |
| [`80:CF50`](../native-code/x1/x1-shared-80cf65.md) | `004F50` | Tile index viewer, edge priority and four queue grants per grid | 25 | 288/288 | 18/18 | [4](../native-code/x1/x1-shared-80cf65.md#open-questions) |
| [`80:D203`](../native-code/x1/x1-service-80d2c1.md) | `005203` | Alternate vehicle and actor passes during selector changes | 7 | 323/340 | 35/44 | [4](../native-code/x1/x1-service-80d2c1.md#open-questions) |
| [`80:D209`](../native-code/x1/x1-water-surface.md) | `005209` | Player submersion, surface marker edges and bubble allocation | 4 | 366/369 | 32/40 | [3](../native-code/x1/x1-water-surface.md#open-questions) |
| [`80:D21A`](../native-code/x1/x1-actor-dodge-blaster.md) | `00521A` | Dodge Blaster firing signal, wall motion and projectile order | 0 | 125/389 | 12/49 | [3](../native-code/x1/x1-actor-dodge-blaster.md#open-questions) |
| [`80:D21A`](../native-code/x1/x1-ride-armor.md) | `00521A` | Ride Armor boarding, rider synchronization and ejection | 8 | 437/447 | 30/51 | [3](../native-code/x1/x1-ride-armor.md#open-questions) |
| [`80:D21C`](../native-code/x1/x1-buster-charge.md) | `00521C` | Buster countdown, release requests and weapon slot admission | 3 | 206/281 | 24/50 | [4](../native-code/x1/x1-buster-charge.md#open-questions) |
| [`80:D21C`](../native-code/x1/x1-pool-f6a5-14.md) | `00521C` | Charged Storm Tornado, player weapon $14 and its independently scheduled companion | 0 | 751/957 | 70/125 | [3](../native-code/x1/x1-pool-f6a5-14.md#open-questions) |
| [`80:D22C`](../native-code/x1/x1-wall-contact.md) | `00522C` | Wall slide admission, kick priority, descent and effect timing | 0 | 282/313 | 16/30 | [4](../native-code/x1/x1-wall-contact.md#open-questions) |
| [`80:D233`](../native-code/x1/x1-pool-f6a5-03.md) | `005233` | Ordinary full-charge buster, admission and contact responses | 0 | 486/672 | 43/76 | [3](../native-code/x1/x1-pool-f6a5-03.md#open-questions) |
| [`80:D233`](../native-code/x1/x1-pool-f6a5-06.md) | `005233` | Dash Buster admission, reflection and delayed slot release | 0 | 485/571 | 42/73 | [3](../native-code/x1/x1-pool-f6a5-06.md#open-questions) |
| [`80:D233`](../native-code/x1/x1-pool-f6a5-13.md) | `005233` | Charged Fire Wave, propagating source, flame children and receiver column | 0 | 417/671 | 37/86 | [3](../native-code/x1/x1-pool-f6a5-13.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-actor-19.md) | `00524D` | Bomb Been carrier decisions, salvo and bomb fuse | 53 | 392/414 | 29/42 | [4](../native-code/x1/x1-actor-19.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-actor-4c.md) | `00524D` | Dripping lava emitter and falling drop | 0 | 75/241 | 7/23 | [4](../native-code/x1/x1-actor-4c.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-actor-53.md) | `00524D` | Snow Shooter aim limits and deferred projectile dispatch | 0 | 132/348 | 8/25 | [4](../native-code/x1/x1-actor-53.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-actor-amenhopper.md) | `00524D` | Amenhopper movement, first-update order and two child pools | 0 | 478/689 | 35/63 | [3](../native-code/x1/x1-actor-amenhopper.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-actor-armor-soldier.md) | `00524D` | Armor Soldier boarding, pursuit and pilot fire | 1 | 379/901 | 29/110 | [5](../native-code/x1/x1-actor-armor-soldier.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-actor-death-rogumer-cannon.md) | `00524D` | Death Rogumer Cannon firing order, contact and debris | 0 | 335/678 | 33/67 | [4](../native-code/x1/x1-actor-death-rogumer-cannon.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-actor-ray-trap.md) | `00524D` | Ray Trap arming, failed shots and laser retirement | 0 | 94/369 | 9/32 | [4](../native-code/x1/x1-actor-ray-trap.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-pool-f793-0e.md) | `00524D` | Gun Volt missiles, sparks and smoke requests | 0 | 436/605 | 31/59 | [3](../native-code/x1/x1-pool-f793-0e.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-pool-f793-1f.md) | `00524D` | Dripping Lava emitter and falling projectile | 0 | 369/549 | 28/56 | [4](../native-code/x1/x1-pool-f793-1f.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-pool-f793-23.md) | `00524D` | Snow Shooter aim, slot allocation and hostile projectile $23 | 0 | 365/589 | 31/54 | [3](../native-code/x1/x1-pool-f793-23.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-pool-f793-26.md) | `00524D` | Rangda Bangda eye shots, heading selection and contact admission | 0 | 295/584 | 26/52 | [3](../native-code/x1/x1-pool-f793-26.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-pool-f793-30.md) | `00524D` | Stage $0C Sigma encounter and pool $F793 projectile $30 | 0 | 493/774 | 46/75 | [4](../native-code/x1/x1-pool-f793-30.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-pool-f793-32.md) | `00524D` | Sigma phase $10 feeds a 64-shot descending fan through projectile ID $32 | 0 | 812/1.061 | 80/118 | [3](../native-code/x1/x1-pool-f793-32.md#open-questions) |
| [`80:D24D`](../native-code/x1/x1-shared-81d09f.md) | `00524D` | Axe Max entry and first pile across all three Chameleon columns | 18 | 140/140 | 6/8 | [4](../native-code/x1/x1-shared-81d09f.md#open-questions) |
| [`80:D25A`](../native-code/x1/x1-event-1b.md) | `00525A` | Bee Blader's two-pass foreground edits | 3 | 373/393 | 27/32 | [4](../native-code/x1/x1-event-1b.md#open-questions) |
| [`80:D267`](../native-code/x1/x1-actor-creeper.md) | `005267` | Creeper held-state checks and retirement | 0 | 198/409 | 24/40 | [3](../native-code/x1/x1-actor-creeper.md#open-questions) |
| [`80:D267`](../native-code/x1/x1-actor-sky-claw.md) | `005267` | Sky Claw blast scheduling and the previous visibility flag | 0 | 347/357 | 33/43 | [4](../native-code/x1/x1-actor-sky-claw.md#open-questions) |
| [`80:D267`](../native-code/x1/x1-chill-penguin.md) | `005267` | Chill Penguin attack selection, recovery and hit overrides | 0 | 257/381 | 20/39 | [3](../native-code/x1/x1-chill-penguin.md#open-questions) |
| [`80:D267`](../native-code/x1/x1-event-07.md) | `005267` | Unplaced proximity trigger for actor $02 | 0 | 186/252 | 22/31 | [3](../native-code/x1/x1-event-07.md#open-questions) |
| [`80:D267`](../native-code/x1/x1-event-14.md) | `005267` | Two-stage activation of the segmented enemy and its camera bounds | 20 | 727/779 | 48/61 | [4](../native-code/x1/x1-event-14.md#open-questions) |
| [`80:D267`](../native-code/x1/x1-pool-f3cf-1f.md) | `005267` | Bee Blader rotor allocation, following and upward launch | 13 | 398/455 | 35/42 | [8](../native-code/x1/x1-pool-f3cf-1f.md#open-questions) |
| [`80:D271`](../native-code/x1/x1-event-0f.md) | `005271` | Sea Attacker groups and the rising preparation effect | 46 | 397/401 | 39/44 | [7](../native-code/x1/x1-event-0f.md#open-questions) |
| [`80:D274`](../native-code/x1/x1-shared-849495.md) | `005274` | Ceiling hit and miss, hazard damage on all three terrain axes | 5 | 152/160 | 16/21 | [5](../native-code/x1/x1-shared-849495.md#open-questions) |
| [`80:D285`](../native-code/x1/x1-event-10.md) | `005285` | Spark Mandrill BG3 vertical scroll clamp | 18 | 271/275 | 25/29 | [5](../native-code/x1/x1-event-10.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-event-09.md) | `005293` | Checkpoint-gated emitter and small effect lifetime | 0 | 237/238 | 22/23 | [4](../native-code/x1/x1-event-09.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-event-11.md) | `005293` | Intro highway lighting and the death fade | 0 | 125/243 | 13/30 | [5](../native-code/x1/x1-event-11.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-04.md) | `005293` | Three ballistic fragments from a linked component | 2 | 254/397 | 20/29 | [3](../native-code/x1/x1-pool-f3cf-04.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-05.md) | `005293` | Small $05 links in Hoganmer's five-record chain | 0 | 304/729 | 26/56 | [4](../native-code/x1/x1-pool-f3cf-05.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-13.md) | `005293` | Small object $13, parameter-selected ballistic step and sequence retirement | 0 | 255/283 | 20/22 | [2](../native-code/x1/x1-pool-f3cf-13.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-1a.md) | `005293` | Small $1A from enemy $23, temporary terrain probe and periodic $0C allocation | 0 | 572/701 | 40/57 | [3](../native-code/x1/x1-pool-f3cf-1a.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-21.md) | `005293` | Highway traffic admission, speed and exhaust order | 10 | 218/218 | 20/20 | [5](../native-code/x1/x1-pool-f3cf-21.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-23.md) | `005293` | Small-effect $23 debris from highway collapses and Mole Borer | 11 | 268/268 | 25/25 | [5](../native-code/x1/x1-pool-f3cf-23.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-25.md) | `005293` | Bee Blader wreck fragments and alternating display | 1 | 318/318 | 25/25 | [2](../native-code/x1/x1-pool-f3cf-25.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-2f.md) | `005293` | Stage 05 rotating background scroll and camera crossing | 1 | 355/355 | 35/35 | [3](../native-code/x1/x1-pool-f3cf-2f.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-39.md) | `005293` | Selector $39 motion, asymmetric retirement and the $38 emitter | 0 | 195/476 | 16/47 | [3](../native-code/x1/x1-pool-f3cf-39.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-3d.md) | `005293` | Scene $23 and its four-location progress sequence | 0 | 348/485 | 23/38 | [3](../native-code/x1/x1-pool-f3cf-3d.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-40.md) | `005293` | Eight-direction burst during player action $3E | 0 | 164/263 | 16/22 | [3](../native-code/x1/x1-pool-f3cf-40.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-43.md) | `005293` | Small $43 and the three acknowledgements in Sigma's phase change | 2 | 602/716 | 42/58 | [3](../native-code/x1/x1-pool-f3cf-43.md#open-questions) |
| [`80:D293`](../native-code/x1/x1-pool-f3cf-44.md) | `005293` | Stage-zero window controller and delayed completion signal | 0 | 200/519 | 18/43 | [3](../native-code/x1/x1-pool-f3cf-44.md#open-questions) |
| [`80:D2A0`](../native-code/x1/x1-event-0a.md) | `0052A0` | Unplaced camera lock and interrupted setup | 0 | 69/135 | 10/13 | [4](../native-code/x1/x1-event-0a.md#open-questions) |
| [`80:D2A0`](../native-code/x1/x1-event-0e.md) | `0052A0` | Intro carrier request, checkpoint and enemy reservation | 0 | 153/153 | 16/16 | [4](../native-code/x1/x1-event-0e.md#open-questions) |
| [`80:D2A0`](../native-code/x1/x1-event-1d.md) | `0052A0` | RT-55J room and deferred Body capsule | 0 | 475/477 | 37/40 | [4](../native-code/x1/x1-event-1d.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-boss-door.md) | `0052F4` | Vertical boss door from contact through scroll equality and release | 6 | 357/365 | 18/25 | [4](../native-code/x1/x1-boss-door.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-01.md) | `0052F4` | Ammo pickups, timed refill and spillover | 0 | 295/345 | 15/48 | [4](../native-code/x1/x1-pool-f336-01.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-09.md) | `0052F4` | Highway slab warning, support masks and release order | 0 | 406/598 | 35/66 | [4](../native-code/x1/x1-pool-f336-09.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-0a.md) | `0052F4` | Paired actor with parent-controlled contact and detached motion | 8 | 481/497 | 37/48 | [4](../native-code/x1/x1-pool-f336-0a.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-0c.md) | `0052F4` | Stage $01 horizontal region controller and linked actor | 0 | 325/351 | 18/26 | [6](../native-code/x1/x1-pool-f336-0c.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-10.md) | `0052F4` | Stage 05 delayed falling supports | 1 | 259/262 | 30/33 | [3](../native-code/x1/x1-pool-f336-10.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-12.md) | `0052F4` | Chill Penguin blizzard controller, delayed request and player push | 0 | 220/416 | 21/37 | [4](../native-code/x1/x1-pool-f336-12.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-15.md) | `0052F4` | Stage 09 auxiliary door and its separate opening signal | 0 | 263/311 | 10/17 | [3](../native-code/x1/x1-pool-f336-15.md#open-questions) |
| [`80:D2F4`](../native-code/x1/x1-pool-f336-16.md) | `0052F4` | Stage $05 type 0 ID $16 moves the player left through a three-row gate | 0 | 195/388 | 9/24 | [2](../native-code/x1/x1-pool-f336-16.md#open-questions) |
| [`80:D2F6`](../native-code/x1/x1-pool-f336-03.md) | `0052F6` | Hoganmer's breakable shield in the type 0 pool | 0 | 94/334 | 9/27 | [4](../native-code/x1/x1-pool-f336-03.md#open-questions) |
| [`80:D316`](../native-code/x1/x1-pool-f336-0d.md) | `005316` | Stage 02 camera-relative spawner and subtype-zero enemy admission | 12 | 294/298 | 26/37 | [3](../native-code/x1/x1-pool-f336-0d.md#open-questions) |
| [`80:D344`](../native-code/x1/x1-shared-84ab9f.md) | `005344` | Stage 05 rider carry with an inherited subpixel | 35 | 94/94 | 10/10 | [3](../native-code/x1/x1-shared-84ab9f.md#open-questions) |
| [`80:D354`](../native-code/x1/x1-pool-f336-0e.md) | `005354` | Stage 05 platform group and two closed movement paths | 5 | 387/387 | 40/41 | [4](../native-code/x1/x1-pool-f336-0e.md#open-questions) |
| [`80:D358`](../native-code/x1/x1-shared-81e4cd.md) | `005358` | Permanent sub-tank motion and the uncommitted contact visit | 1 | 105/135 | 7/19 | [3](../native-code/x1/x1-shared-81e4cd.md#open-questions) |
| [`80:D358`](../native-code/x1/x1-shared-81e998.md) | `005358` | Heart-tank admission, motion and same-visit acquisition | 2 | 82/107 | 5/10 | [4](../native-code/x1/x1-shared-81e998.md#open-questions) |
| [`80:D358`](../native-code/x1/x1-shared-81ec07.md) | `005358` | Stage 09 timed door command order and stack on closure | 2 | 17/18 | 2/2 | [3](../native-code/x1/x1-shared-81ec07.md#open-questions) |
| [`80:D358`](../native-code/x1/x1-shared-82e3ff.md) | `005358` | Placed and dropped health before recovery | 3 | 134/139 | 15/20 | [3](../native-code/x1/x1-shared-82e3ff.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-map-animation.md) | `00535B` | Type 1 effect $33 palette selection, clocks and shared color transfer | 0 | 213/222 | 17/23 | [3](../native-code/x1/x1-map-animation.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-06.md) | `00535B` | Spark Mandrill thaw fragments and overlapping velocity lookups | 2 | 272/272 | 24/25 | [3](../native-code/x1/x1-pool-f3cf-06.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-07.md) | `00535B` | Launch Octopus arm fragments, motion and alternating visibility | 2 | 219/221 | 22/23 | [3](../native-code/x1/x1-pool-f3cf-07.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-0a.md) | `00535B` | READY reservation, hold and release at the end of the short-slot pool | 0 | 272/272 | 28/29 | [3](../native-code/x1/x1-pool-f3cf-0a.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-0d.md) | `00535B` | RT-55J claw chain spacing, links and release | 0 | 366/377 | 26/32 | [3](../native-code/x1/x1-pool-f3cf-0d.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-0e.md) | `00535B` | Player death effect with two launch groups and progressively slower turns | 3 | 152/152 | 14/14 | [3](../native-code/x1/x1-pool-f3cf-0e.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-0f.md) | `00535B` | Road Attacker fragments, allocation and alternating retirement | 2 | 272/332 | 23/30 | [4](../native-code/x1/x1-pool-f3cf-0f.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-11.md) | `00535B` | Crusher chain links and staged release | 0 | 47/332 | 6/26 | [3](../native-code/x1/x1-pool-f3cf-11.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-12.md) | `00535B` | Crusher terrain impact and the small debris pool | 0 | 144/240 | 14/24 | [3](../native-code/x1/x1-pool-f3cf-12.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-16.md) | `00535B` | Stage $01 four-column contact and timed child requests | 0 | 319/319 | 26/31 | [4](../native-code/x1/x1-pool-f3cf-16.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-1b.md) | `00535B` | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation | 21 | 397/398 | 33/35 | [4](../native-code/x1/x1-pool-f3cf-1b.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-22.md) | `00535B` | X1 small effect $22 animates in place and retires on the next negative control byte | 0 | 325/345 | 25/28 | [4](../native-code/x1/x1-pool-f3cf-22.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-26.md) | `00535B` | Paired small objects linked to actor $28 | 0 | 195/207 | 9/15 | [3](../native-code/x1/x1-pool-f3cf-26.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-27.md) | `00535B` | Stage 01 alternating background scroll lists | 11 | 225/225 | 24/24 | [4](../native-code/x1/x1-pool-f3cf-27.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-32.md) | `00535B` | Thunder Slimer linked effect and defeat signals | 0 | 201/291 | 10/23 | [3](../native-code/x1/x1-pool-f3cf-32.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-37.md) | `00535B` | Armor capsule particle bursts, growth and deferred cleanup | 0 | 201/254 | 20/21 | [2](../native-code/x1/x1-pool-f3cf-37.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-3e.md) | `00535B` | Sigma-linked effect $3E follows the owner until a scripted release | 0 | 264/689 | 23/53 | [5](../native-code/x1/x1-pool-f3cf-3e.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-41.md) | `00535B` | Family 1 selector $41 in stage $09, player trigger and delayed actor creation | 0 | 229/403 | 15/30 | [5](../native-code/x1/x1-pool-f3cf-41.md#open-questions) |
| [`80:D35B`](../native-code/x1/x1-pool-f3cf-42.md) | `00535B` | Short object $42 waits for every active actor $66 to clear | 0 | 378/546 | 30/47 | [3](../native-code/x1/x1-pool-f3cf-42.md#open-questions) |
| [`80:D36B`](../native-code/x1/x1-pool-f3cf-18.md) | `00536B` | X1 type 1 ID $18 water-surface follower and periodic child | 0 | 95/183 | 9/23 | [2](../native-code/x1/x1-pool-f3cf-18.md#open-questions) |
| [`80:D36B`](../native-code/x1/x1-pool-f3cf-1c.md) | `00536B` | Anglerge linked small actor and release motion | 0 | 253/257 | 14/16 | [3](../native-code/x1/x1-pool-f3cf-1c.md#open-questions) |
| [`80:D36B`](../native-code/x1/x1-pool-f3cf-24.md) | `00536B` | X1 type 1 ID $24 nine-member fragment burst | 1 | 228/228 | 17/17 | [2](../native-code/x1/x1-pool-f3cf-24.md#open-questions) |
| [`80:D36B`](../native-code/x1/x1-shared-82edf9.md) | `00536B` | Stage portraits, equipment display and the sign that freezes a sequence | 2 | 41/41 | 3/3 | [4](../native-code/x1/x1-shared-82edf9.md#open-questions) |
| [`80:D36F`](../native-code/x1/x1-shared-81f01a.md) | `00536F` | Small effect nine, signed drift and one extra rightward visit | 2 | 39/39 | 6/6 | [3](../native-code/x1/x1-shared-81f01a.md#open-questions) |
| [`80:D3B1`](../native-code/x1/x1-event-03.md) | `0053B1` | Airport background crossings and two-page rise | 0 | 249/292 | 23/31 | [4](../native-code/x1/x1-event-03.md#open-questions) |
| [`80:D3B1`](../native-code/x1/x1-event-04.md) | `0053B1` | Player crossing actions and platform group allocation | 6 | 318/411 | 41/47 | [4](../native-code/x1/x1-event-04.md#open-questions) |
| [`80:D3B1`](../native-code/x1/x1-event-06.md) | `0053B1` | Unplaced proximity spawner for Launch Octopus | 0 | 166/270 | 12/26 | [3](../native-code/x1/x1-event-06.md#open-questions) |
| [`80:D3B1`](../native-code/x1/x1-event-20.md) | `0053B1` | Storm Eagle room crossing, camera lock and slot retries | 0 | 92/96 | 6/9 | [3](../native-code/x1/x1-event-20.md#open-questions) |
| [`80:D3B1`](../native-code/x1/x1-event-21.md) | `0053B1` | Power plant lighting across two corridors | 2 | 439/551 | 37/65 | [5](../native-code/x1/x1-event-21.md#open-questions) |
| [`80:D3B1`](../native-code/x1/x1-pool-f3cf-29.md) | `0053B1` | Storm Eagle wind puff, allocation clock and retirement | 0 | 459/555 | 34/50 | [4](../native-code/x1/x1-pool-f3cf-29.md#open-questions) |
| [`80:D3B1`](../native-code/x1/x1-pool-f793-24.md) | `0053B1` | Storm Eagle tornado $24 admission, expansion and player displacement | 0 | 342/513 | 30/55 | [4](../native-code/x1/x1-pool-f793-24.md#open-questions) |
| [`80:D3B7`](../native-code/x1/x1-event-0b.md) | `0053B7` | Respawn marker admission, side test and retirement | 10 | 96/98 | 7/9 | [6](../native-code/x1/x1-event-0b.md#open-questions) |
| [`80:D3B7`](../native-code/x1/x1-event-12.md) | `0053B7` | Actor $23 creates a timed type 2 emitter | 12 | 267/267 | 23/24 | [4](../native-code/x1/x1-event-12.md#open-questions) |
| [`80:D3B7`](../native-code/x1/x1-event-15.md) | `0053B7` | Dynamic resource line crossings and rearming | 0 | 207/215 | 12/14 | [4](../native-code/x1/x1-event-15.md#open-questions) |
| [`80:D3B9`](../native-code/x1/x1-event-05.md) | `0053B9` | Sine Faller spawn countdown and camera lifetime | 0 | 32/196 | 5/26 | [3](../native-code/x1/x1-event-05.md#open-questions) |
| [`80:D3BD`](../native-code/x1/x1-actor-11.md) | `0053BD` | Road Attacker slot relocation, shell ownership and damage phases | 67 | 979/1.425 | 83/158 | [18](../native-code/x1/x1-actor-11.md#open-questions) |
| [`80:D3BD`](../native-code/x1/x1-actor-1a.md) | `0053BD` | Intro carrier activation, vehicle drops and passenger return | 49 | 322/542 | 20/46 | [8](../native-code/x1/x1-actor-1a.md#open-questions) |
| [`80:D3BD`](../native-code/x1/x1-event-02.md) | `0053BD` | Fortress gate opening and checkpoint reentry | 0 | 241/341 | 4/11 | [4](../native-code/x1/x1-event-02.md#open-questions) |
| [`80:D3BD`](../native-code/x1/x1-event-1c.md) | `0053BD` | Factory spawner for regular actor $2A | 0 | 192/286 | 12/25 | [4](../native-code/x1/x1-event-1c.md#open-questions) |
| [`80:D3F3`](../native-code/x1/x1-pool-f6a5-02.md) | `0053F3` | X1 upgraded Arm Buster waves, slot order and history readers | 0 | 656/935 | 61/123 | [4](../native-code/x1/x1-pool-f6a5-02.md#open-questions) |
| [`80:D3F3`](../native-code/x1/x1-pool-f6a5-07.md) | `0053F3` | Homing Torpedo $07 admission, lock and signed steering | 0 | 473/916 | 42/113 | [4](../native-code/x1/x1-pool-f6a5-07.md#open-questions) |
| [`80:D3F3`](../native-code/x1/x1-pool-f6a5-0b.md) | `0053F3` | Ordinary Storm Tornado growth, travel and two additional weapon relays | 0 | 497/697 | 44/75 | [4](../native-code/x1/x1-pool-f6a5-0b.md#open-questions) |
| [`80:D3F3`](../native-code/x1/x1-pool-f6a5-0c.md) | `0053F3` | Ordinary Electric Spark and its two secondary shots | 0 | 189/390 | 13/48 | [3](../native-code/x1/x1-pool-f6a5-0c.md#open-questions) |
| [`80:D3F3`](../native-code/x1/x1-pool-f6a5-11.md) | `0053F3` | Charged Chameleon Sting admission, protection and delayed release | 0 | 274/422 | 26/66 | [4](../native-code/x1/x1-pool-f6a5-11.md#open-questions) |
| [`80:D3F3`](../native-code/x1/x1-rolling-shield.md) | `0053F3` | Rolling Shield terrain transitions and opposing projectile contacts | 1 | 207/259 | 15/27 | [3](../native-code/x1/x1-rolling-shield.md#open-questions) |
| [`80:D439`](../native-code/x1/x1-pool-f6a5-05.md) | `005439` | Player shot $05, eight-step velocity cycle and reversal | 0 | 462/656 | 45/90 | [4](../native-code/x1/x1-pool-f6a5-05.md#open-questions) |
| [`80:D439`](../native-code/x1/x1-pool-f6a5-10.md) | `005439` | Charged Homing Torpedo launch, target selection and steering | 0 | 434/981 | 30/108 | [3](../native-code/x1/x1-pool-f6a5-10.md#open-questions) |
| [`80:D439`](../native-code/x1/x1-pool-f6a5-15.md) | `005439` | Charged Electric Spark, opposite-direction split and saved weapon actions | 0 | 406/553 | 41/75 | [3](../native-code/x1/x1-pool-f6a5-15.md#open-questions) |
| [`80:D439`](../native-code/x1/x1-shared-80f722.md) | `005439` | Ordinary Cutter bridge, suspended flight and the pending refill byte | 1 | 31/31 | 3/3 | [3](../native-code/x1/x1-shared-80f722.md#open-questions) |
| [`80:D439`](../native-code/x1/x1-shared-83a2c6.md) | `005439` | Charged cutter history, sibling scan and retention | 2 | 71/71 | 4/7 | [4](../native-code/x1/x1-shared-83a2c6.md#open-questions) |
| [`80:D449`](../native-code/x1/x1-pool-f6a5-19.md) | `005449` | Ride Armor player fist allocation, contact windows and damage columns | 0 | 510/637 | 60/83 | [3](../native-code/x1/x1-pool-f6a5-19.md#open-questions) |
| [`80:D449`](../native-code/x1/x1-shared-81a60e.md) | `005449` | Ally weapon $1C, charge geometry, impact and owner acknowledgment | 1 | 110/112 | 6/6 | [3](../native-code/x1/x1-shared-81a60e.md#open-questions) |
| [`80:D44D`](../native-code/x1/x1-shared-83a232.md) | `00544D` | Charged Boomerang Cutter, setup and optional trail allocation | 3 | 63/63 | 1/1 | [3](../native-code/x1/x1-shared-83a232.md#open-questions) |
| [`80:D44D`](../native-code/x1/x1-shared-83a3c4.md) | `00544D` | Shotgun Ice sled, signed gun offsets and cap rearming | 2 | 41/41 | 2/2 | [4](../native-code/x1/x1-shared-83a3c4.md#open-questions) |
| [`80:D4A0`](../native-code/x1/x1-shared-8782cc.md) | `0054A0` | Charged cutter trail, owner history and marker timing | 2 | 40/40 | 2/2 | [3](../native-code/x1/x1-shared-8782cc.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-06.md) | `0054A3` | Chill Penguin ice volley, projectile $06 and fragment allocation | 0 | 464/704 | 42/71 | [3](../native-code/x1/x1-pool-f793-06.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-0d.md) | `0054A3` | Bee Blader burst rounds and turning missiles | 26 | 557/644 | 42/67 | [6](../native-code/x1/x1-pool-f793-0d.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-12.md) | `0054A3` | Hostile selector $12 links to its parent and gates updates by timer parity | 0 | 314/394 | 28/43 | [6](../native-code/x1/x1-pool-f793-12.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-1b.md) | `0054A3` | Boomer Kuwanger horn launch, steering and catch | 0 | 339/534 | 29/52 | [2](../native-code/x1/x1-pool-f793-1b.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-1d.md) | `0054A3` | Launch Octopus vortex, hostile selector $1D | 0 | 139/370 | 9/36 | [5](../native-code/x1/x1-pool-f793-1d.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-20.md) | `0054A3` | Flame Mammoth fire, slot admission and oil ignition | 0 | 357/690 | 29/70 | [3](../native-code/x1/x1-pool-f793-20.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-22.md) | `0054A3` | Ray Bit laser allocation, formation and flight | 0 | 326/664 | 35/76 | [4](../native-code/x1/x1-pool-f793-22.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-28.md) | `0054A3` | Spark Mandrill discharge pair turns by comparing terrain bytes at two fixed offsets | 0 | 581/771 | 50/74 | [2](../native-code/x1/x1-pool-f793-28.md#open-questions) |
| [`80:D4A3`](../native-code/x1/x1-pool-f793-2f.md) | `0054A3` | Type 3 actor $69, hostile projectile $2F and the player-following effect $3F | 0 | 259/487 | 22/52 | [4](../native-code/x1/x1-pool-f793-2f.md#open-questions) |
| [`80:D4E9`](../native-code/x1/x1-pool-f793-0a.md) | `0054E9` | Road Attacker shot, firing timer and contact order | 0 | 465/482 | 38/51 | [2](../native-code/x1/x1-pool-f793-0a.md#open-questions) |
| [`80:D4E9`](../native-code/x1/x1-pool-f793-2c.md) | `0054E9` | First-form Sigma slash projectile $2C with four contact rectangles and alternating submission | 0 | 316/524 | 35/64 | [3](../native-code/x1/x1-pool-f793-2c.md#open-questions) |
| [`80:D4E9`](../native-code/x1/x1-service-849b03.md) | `0054E9` | Body contact, Ride Armor routing and capture damage | 8 | 308/385 | 26/56 | [5](../native-code/x1/x1-service-849b03.md#open-questions) |
| [`80:D4F3`](../native-code/x1/x1-actor-51.md) | `0054F3` | Ray Bit patrol, jump selection and laser lifetime | 0 | 108/438 | 7/42 | [4](../native-code/x1/x1-actor-51.md#open-questions) |
| [`80:D4F9`](../native-code/x1/x1-actor-0b.md) | `0054F9` | Axe Max, linked logs and player contact | 0 | 482/525 | 39/55 | [3](../native-code/x1/x1-actor-0b.md#open-questions) |
| [`80:D4F9`](../native-code/x1/x1-actor-61.md) | `0054F9` | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A | 7 | 429/1.048 | 33/97 | [3](../native-code/x1/x1-actor-61.md#open-questions) |
| [`80:D4F9`](../native-code/x1/x1-pool-f793-08.md) | `0054F9` | X1 Axe Max base, rising logs, release and player displacement | 0 | 690/735 | 62/80 | [3](../native-code/x1/x1-pool-f793-08.md#open-questions) |
| [`80:D4F9`](../native-code/x1/x1-pool-f793-1e.md) | `0054F9` | Launch Octopus torpedoes, projectile ID $1E | 0 | 412/612 | 41/72 | [5](../native-code/x1/x1-pool-f793-1e.md#open-questions) |
| [`80:D4F9`](../native-code/x1/x1-pool-f793-29.md) | `0054F9` | Two projectile arcs from the stage $0C encounter | 0 | 249/792 | 22/81 | [3](../native-code/x1/x1-pool-f793-29.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-01.md) | `005500` | Hoganmer shield loss and five-link spike ball | 3 | 188/995 | 12/75 | [5](../native-code/x1/x1-actor-01.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-04.md) | `005500` | Flammingle head, flame feedback and crossed death offsets | 0 | 40/365 | 3/28 | [3](../native-code/x1/x1-actor-04.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-0e.md) | `005500` | Flame Mammoth trunk admission, attachment and release | 0 | 351/398 | 21/37 | [3](../native-code/x1/x1-actor-0e.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-1b.md) | `005500` | Road Attacker delivery clamp and its two parent links | 0 | 436/452 | 33/40 | [4](../native-code/x1/x1-actor-1b.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-28.md) | `005500` | Launch Octopus stage, dynamically created sinking platform $28 | 0 | 399/667 | 19/49 | [3](../native-code/x1/x1-actor-28.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-3a.md) | `005500` | Tombot takeoff, first aim and turning velocity | 0 | 124/573 | 6/49 | [4](../native-code/x1/x1-actor-3a.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-3c.md) | `005500` | Dialogue portrait allocation and cue-driven variants | 15 | 191/363 | 15/45 | [4](../native-code/x1/x1-actor-3c.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-55.md) | `005500` | Storm Eagle egg flight, slot pressure and ordered hatching | 0 | 138/288 | 11/25 | [3](../native-code/x1/x1-actor-55.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-57.md) | `005500` | Igloo spawner, resistance columns and deferred destruction | 0 | 194/465 | 19/40 | [5](../native-code/x1/x1-actor-57.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-65.md) | `005500` | Sigma encounter and handoffs in stage $0C | 13 | 576/1.434 | 46/127 | [4](../native-code/x1/x1-actor-65.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-6a.md) | `005500` | Actor $6A and the shared three-child limit of creator $68 | 0 | 26/270 | 2/24 | [3](../native-code/x1/x1-actor-6a.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-batton-bone.md) | `005500` | Batton Bone opening latch and shared effect countdown | 45 | 516/667 | 45/75 | [8](../native-code/x1/x1-actor-batton-bone.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-flame-pillar.md) | `005500` | Flame Pillar floor changes and warning slots | 0 | 60/443 | 6/42 | [4](../native-code/x1/x1-actor-flame-pillar.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-gulpfer.md) | `005500` | Gulpfer capture, escape and bubble ownership | 0 | 229/774 | 17/85 | [4](../native-code/x1/x1-actor-gulpfer.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-lift-cannon.md) | `005500` | Lift Cannon support, firing and linked slots | 0 | 281/1.006 | 27/96 | [6](../native-code/x1/x1-actor-lift-cannon.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-metal-wing.md) | `005500` | Metal Wing flight, cart admission and falling impact | 0 | 474/703 | 44/67 | [7](../native-code/x1/x1-actor-metal-wing.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-missile.md) | `005500` | Missile receiver hit ordering and strip destruction | 2 | 222/304 | 24/30 | [5](../native-code/x1/x1-actor-missile.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-ray-field.md) | `005500` | Ray Field parent, beam and contact routing | 0 | 188/431 | 21/45 | [5](../native-code/x1/x1-actor-ray-field.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-rolling-gabyoall.md) | `005500` | Rolling Gabyoall patrol and transformation timing | 0 | 167/455 | 15/43 | [4](../native-code/x1/x1-actor-rolling-gabyoall.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-actor-slide-cannon.md) | `005500` | Slide Cannon patrol, rider contact and laser retirement | 0 | 233/474 | 17/48 | [5](../native-code/x1/x1-actor-slide-cannon.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-armored-armadillo.md) | `005500` | Armored Armadillo dispatch, guard and reflected-hit routing | 0 | 400/441 | 47/59 | [3](../native-code/x1/x1-armored-armadillo.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-boomer-kuwanger.md) | `005500` | Boomer Kuwanger warp destinations, arrival and next action | 0 | 111/276 | 8/33 | [4](../native-code/x1/x1-boomer-kuwanger.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-shared-80fb33.md) | `005500` | Actor $48 short return after a long call in either accumulator width | 1 | 72/72 | 7/7 | [3](../native-code/x1/x1-shared-80fb33.md#open-questions) |
| [`80:D500`](../native-code/x1/x1-spark-mandrill.md) | `005500` | Spark Mandrill attack decisions and post-action interrupts | 16 | 217/273 | 18/32 | [3](../native-code/x1/x1-spark-mandrill.md#open-questions) |
| [`80:D506`](../native-code/x1/x1-actor-68.md) | `005506` | Stage 12 periodic source and falling patrol | 0 | 43/287 | 2/24 | [5](../native-code/x1/x1-actor-68.md#open-questions) |
| [`80:D506`](../native-code/x1/x1-launch-octopus.md) | `005506` | Launch Octopus attack selection and projectile allocation | 0 | 85/279 | 6/30 | [3](../native-code/x1/x1-launch-octopus.md#open-questions) |
| [`80:D523`](../native-code/x1/x1-rangda-bangda.md) | `005523` | Rangda Bangda wall travel, player bounds and contact flags | 4 | 282/329 | 27/33 | [3](../native-code/x1/x1-rangda-bangda.md#open-questions) |
| [`80:D546`](../native-code/x1/x1-actor-0f.md) | `005546` | Crusher patrol direction, drill probes and head linkage | 0 | 42/785 | 4/80 | [4](../native-code/x1/x1-actor-0f.md#open-questions) |
| [`80:D546`](../native-code/x1/x1-actor-62.md) | `005546` | D-Rex, the stage 0B controller and its linked enemy | 8 | 1.215/2.056 | 99/196 | [6](../native-code/x1/x1-actor-62.md#open-questions) |
| [`80:D546`](../native-code/x1/x1-actor-compressor.md) | `005546` | Compressor pressure, plate carry and impact support | 1 | 175/471 | 14/51 | [5](../native-code/x1/x1-actor-compressor.md#open-questions) |
| [`80:D546`](../native-code/x1/x1-actor-crag-man.md) | `005546` | Crag Man landing debris, rock handoff and fragment speeds | 0 | 522/655 | 34/58 | [3](../native-code/x1/x1-actor-crag-man.md#open-questions) |
| [`80:D546`](../native-code/x1/x1-actor-mole-borer.md) | `005546` | Mole Borer drill, terrain cache and vertical shake | 0 | 649/651 | 46/48 | [5](../native-code/x1/x1-actor-mole-borer.md#open-questions) |
| [`80:D546`](../native-code/x1/x1-shared-87c12e.md) | `005546` | The first rising deck step moves the player two pixels | 28 | 66/66 | 3/3 | [4](../native-code/x1/x1-shared-87c12e.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-03.md) | `005550` | Thunder Slimer admission, held background, motion and slime burst conditions | 45 | 449/904 | 27/92 | [7](../native-code/x1/x1-actor-03.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-0d.md) | `005550` | Rush Roader terrain response, turns and damage zones | 0 | 7/513 | 0/63 | [5](../native-code/x1/x1-actor-0d.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-18.md) | `005550` | Cave weapon scanner and falling rocks | 26 | 445/473 | 36/56 | [4](../native-code/x1/x1-actor-18.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-27.md) | `005550` | Ball de Voux placement, release limit and movement timing | 1 | 166/524 | 8/55 | [4](../native-code/x1/x1-actor-27.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-41.md) | `005550` | Airport collapse controller and Gun Volt link | 0 | 354/363 | 30/37 | [4](../native-code/x1/x1-actor-41.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-54.md) | `005550` | Snowball growth, terrain samples and delayed breakup | 0 | 158/378 | 16/38 | [4](../native-code/x1/x1-actor-54.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-5d.md) | `005550` | Rangda Bangda room dispatch, component synchronization and defeat | 12 | 416/539 | 20/38 | [10](../native-code/x1/x1-actor-5d.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-64.md) | `005550` | Stage 09 capsule trigger, fragment burst and map change | 174 | 402/408 | 26/30 | [9](../native-code/x1/x1-actor-64.md#open-questions) |
| [`80:D550`](../native-code/x1/x1-actor-mad-pecker.md) | `005550` | Mad Pecker population scan, attack and retained child | 0 | 103/299 | 8/27 | [4](../native-code/x1/x1-actor-mad-pecker.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-16.md) | `005556` | Hover Platform travel limits, rider contact and Turn Cannon linkage | 16 | 174/190 | 15/21 | [4](../native-code/x1/x1-actor-16.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-17.md) | `005556` | Turn Cannon mounting, volleys and projectile lifetimes | 26 | 469/486 | 43/52 | [5](../native-code/x1/x1-actor-17.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-21.md) | `005556` | Anglerge entrance, camera lock and attack selection | 80 | 1.351/1.374 | 109/143 | [6](../native-code/x1/x1-actor-21.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-56.md) | `005556` | Storm Eagle hatchling launch, single retarget and collision exits | 0 | 80/148 | 5/11 | [4](../native-code/x1/x1-actor-56.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-5c.md) | `005556` | Capsule hologram and portrait ownership | 0 | 30/329 | 0/31 | [3](../native-code/x1/x1-actor-5c.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-5e.md) | `005556` | Rangda Bangda eye commands and attack timing | 3 | 188/608 | 9/41 | [5](../native-code/x1/x1-actor-5e.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-5f.md) | `005556` | Rangda Bangda nose, room commands and linked follower | 3 | 206/405 | 11/32 | [2](../native-code/x1/x1-actor-5f.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-6b.md) | `005556` | Paired moving platforms in the stage 12 Sigma sequence | 3 | 287/546 | 24/44 | [3](../native-code/x1/x1-actor-6b.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-ground-sine-faller.md) | `005556` | Ground Sine Faller pursuit, contact priority and settling | 0 | 180/464 | 11/43 | [4](../native-code/x1/x1-actor-ground-sine-faller.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-actor-hotarion.md) | `005556` | Hotarion admission, light buffers and trail lifetime | 16 | 575/717 | 37/69 | [7](../native-code/x1/x1-actor-hotarion.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-bosspider.md) | `005556` | Bosspider launch order and Petitpider state dispatch | 5 | 527/562 | 40/50 | [6](../native-code/x1/x1-bosspider.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-shared-83e813.md) | `005556` | Stage 09 Vile armor, camera equality and independent window reservations | 4 | 120/120 | 9/9 | [3](../native-code/x1/x1-shared-83e813.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-shared-84b791.md) | `005556` | Thunder Slimer defeat cadence, competing effect requests and one-shot bounce | 0 | 272/499 | 17/37 | [4](../native-code/x1/x1-shared-84b791.md#open-questions) |
| [`80:D556`](../native-code/x1/x1-shared-88a708.md) | `005556` | Intro ally, impact acknowledgment, two distinct holds and exhaustion | 5 | 113/115 | 9/11 | [4](../native-code/x1/x1-shared-88a708.md#open-questions) |
| [`80:DB90`](../native-code/x1/x1-actor-3d.md) | `005B90` | Boomer Kuwanger elevator contact and ascent | 80 | 316/316 | 25/25 | [5](../native-code/x1/x1-actor-3d.md#open-questions) |
| [`80:DB90`](../native-code/x1/x1-event-13.md) | `005B90` | Airport camera hold after Storm Eagle is cleared | 0 | 176/204 | 15/21 | [3](../native-code/x1/x1-event-13.md#open-questions) |
| [`80:DB90`](../native-code/x1/x1-event-1e.md) | `005B90` | Slide Cannon owner and independent child allocation | 0 | 167/394 | 16/39 | [4](../native-code/x1/x1-event-1e.md#open-questions) |
| [`80:DB90`](../native-code/x1/x1-event-1f.md) | `005B90` | Power plant discharge source and delayed arc | 0 | 218/349 | 14/31 | [4](../native-code/x1/x1-event-1f.md#open-questions) |
| [`80:DB90`](../native-code/x1/x1-pool-f793-18.md) | `005B90` | Thunder Slimer bolt, hostile projectile $18 | 0 | 455/488 | 36/54 | [3](../native-code/x1/x1-pool-f793-18.md#open-questions) |
| [`80:DB92`](../native-code/x1/x1-actor-batton-m501.md) | `005B92` | Batton M-501 return gates and extra-life selection | 8 | 427/570 | 33/62 | [6](../native-code/x1/x1-actor-batton-m501.md#open-questions) |
| [`80:DB92`](../native-code/x1/x1-pool-f793-31.md) | `005B92` | Stage $0C actor $65 and its nine-direction projectile $31 | 0 | 562/772 | 50/83 | [3](../native-code/x1/x1-pool-f793-31.md#open-questions) |
| [`80:DB96`](../native-code/x1/x1-actor-40.md) | `005B96` | Coil contact and forced player ascent | 0 | 13/130 | 0/11 | [3](../native-code/x1/x1-actor-40.md#open-questions) |
| [`80:DC61`](../native-code/x1/x1-shared-81d2c8.md) | `005C61` | Axe Max retirement threshold and a second claim on the opening column | 16 | 102/102 | 10/11 | [4](../native-code/x1/x1-shared-81d2c8.md#open-questions) |
| [`80:DD73`](../native-code/x1/x1-shared-87eebb.md) | `005D73` | Stage 05 rows 94 through 96, rearming after rejection and after a fall | 21 | 65/65 | 3/3 | [3](../native-code/x1/x1-shared-87eebb.md#open-questions) |
| [`80:DF07`](../native-code/x1/x1-shared-80dfca.md) | `005F07` | Full-speed background tracking for the fortress blend | 1 | 5/5 | n/a | [3](../native-code/x1/x1-shared-80dfca.md#open-questions) |
| [`80:E02E`](../native-code/x1/x1-shared-80e01a.md) | `00602E` | Two page requests and the return to the shell slope | 29 | 136/136 | 12/13 | [4](../native-code/x1/x1-shared-80e01a.md#open-questions) |
| [`80:E2D2`](../native-code/x1/x1-shared-80e2f4.md) | `0062D2` | Candidate input recorder, absolute output bank and 63-visit split | 3 | 105/105 | 4/4 | [3](../native-code/x1/x1-shared-80e2f4.md#open-questions) |
| [`80:E585`](../native-code/x1/x1-shared-87c568.md) | `006585` | Sky Claw escape ends placement while the claim remains | 23 | 68/68 | 9/11 | [6](../native-code/x1/x1-shared-87c568.md#open-questions) |
| [`80:E7C3`](../native-code/x1/x1-shared-80e8b5.md) | `0067C3` | Dialogue scrolling, row clear requests and three scene-specific rates | 6 | 104/104 | 7/7 | [3](../native-code/x1/x1-shared-80e8b5.md#open-questions) |
| [`80:EA07`](../native-code/x1/x1-shared-80e9d8.md) | `006A07` | Text worker startup threshold, advance input and page marker | 5 | 116/116 | 11/12 | [3](../native-code/x1/x1-shared-80e9d8.md#open-questions) |
| [`80:EE9B`](../native-code/x1/x1-shared-80ef64.md) | `006E9B` | Password screen cursor, competing input edges and shared transfer order | 2 | 133/169 | 8/11 | [3](../native-code/x1/x1-shared-80ef64.md#open-questions) |
| [`80:F45C`](../native-code/x1/x1-pool-f3cf-01.md) | `00745C` | Planty debris $01, three launch vectors and a vertical-only tail | 0 | 217/230 | 20/23 | [3](../native-code/x1/x1-pool-f3cf-01.md#open-questions) |
| [`80:F4E1`](../native-code/x1/x1-pool-f3cf-1e.md) | `0074E1` | Anglerge linked small actor and delayed retirement | 0 | 256/260 | 19/21 | [3](../native-code/x1/x1-pool-f3cf-1e.md#open-questions) |
| [`80:F531`](../native-code/x1/x1-pool-f3cf-2e.md) | `007531` | Stage 05 two-channel window controller | 1 | 460/460 | 44/44 | [3](../native-code/x1/x1-pool-f3cf-2e.md#open-questions) |
| [`80:F54F`](../native-code/x1/x1-pool-f3cf-34.md) | `00754F` | Boomer Kuwanger dash effect $34, owner linkage and alternating offsets | 0 | 265/407 | 24/57 | [3](../native-code/x1/x1-pool-f3cf-34.md#open-questions) |
| [`80:F5A4`](../native-code/x1/x1-pool-f3cf-45.md) | `0075A4` | Text-counter display slots and camera tracking | 0 | 154/253 | 14/24 | [3](../native-code/x1/x1-pool-f3cf-45.md#open-questions) |
| [`80:F5F6`](../native-code/x1/x1-event-00.md) | `0075F6` | Camera lock placement aliases and edge requests | 0 | 269/269 | 36/36 | [3](../native-code/x1/x1-event-00.md#open-questions) |
| [`80:F5FB`](../native-code/x1/x1-event-01.md) | `0075FB` | Unplaced camera window event and its six-byte descriptor | 0 | — | — | [4](../native-code/x1/x1-event-01.md#open-questions) |
| [`80:F61E`](../native-code/x1/x1-event-08.md) | `00761E` | Camera-relative BG3 window with indirect HDMA | 35 | 281/286 | 25/26 | [6](../native-code/x1/x1-event-08.md#open-questions) |
| [`80:F632`](../native-code/x1/x1-event-0c.md) | `007632` | Fortress encounter request and right camera limit | 0 | 310/338 | 23/31 | [4](../native-code/x1/x1-event-0c.md#open-questions) |
| [`80:F6A0`](../native-code/x1/x1-event-22.md) | `0076A0` | Sigma Fortress II distance thresholds and palette requests | 0 | 56/94 | 2/7 | [3](../native-code/x1/x1-event-22.md#open-questions) |
| [`80:F727`](../native-code/x1/x1-pool-f6a5-0e.md) | `007727` | Shotgun Ice primary, reflected fan and separate trail | 0 | 805/858 | 69/105 | [6](../native-code/x1/x1-pool-f6a5-0e.md#open-questions) |
| [`80:F849`](../native-code/x1/x1-pool-f793-11.md) | `007849` | Sting Chameleon spike rain and aimed dart volley | 16 | 372/467 | 31/42 | [3](../native-code/x1/x1-pool-f793-11.md#open-questions) |
| [`80:F9E5`](../native-code/x1/x1-actor-planty.md) | `0079E5` | Planty state transitions, Iworm allocation and debris order | 0 | 267/281 | 23/28 | [4](../native-code/x1/x1-actor-planty.md#open-questions) |

## Banco 81

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`81:812E`](../native-code/x1/x1-shared-818167.md) | `00812E` | Player post-action sample, breath, image request and facing publication | 9 | 71/79 | 5/8 | [3](../native-code/x1/x1-shared-818167.md#open-questions) |
| [`81:812E`](../native-code/x1/x1-shared-819fd7.md) | `00812E` | Fire Wave hold timer, synthetic Shot presses and an aliased decrement | 5 | 102/106 | 12/20 | [7](../native-code/x1/x1-shared-819fd7.md#open-questions) |
| [`81:8130`](../native-code/x1/x1-airborne-movement.md) | `008130` | Air control, jump exits and the fall-speed limit | 10 | 291/312 | 25/35 | [4](../native-code/x1/x1-airborne-movement.md#open-questions) |
| [`81:8130`](../native-code/x1/x1-dash-command.md) | `008130` | Horizontal dash input, movement and recovery | 29 | 246/283 | 16/50 | [3](../native-code/x1/x1-dash-command.md#open-questions) |
| [`81:8130`](../native-code/x1/x1-player-states.md) | `008130` | Player phase dispatch, retained floor contact and landing priority | 43 | 235/247 | 28/36 | [3](../native-code/x1/x1-player-states.md#open-questions) |
| [`81:813C`](../native-code/x1/x1-service-8499af.md) | `00813C` | Facing-dependent obstruction before walking and dashing | 0 | 114/121 | 11/16 | [4](../native-code/x1/x1-service-8499af.md#open-questions) |
| [`81:813C`](../native-code/x1/x1-shared-8184c0.md) | `00813C` | Player actions under grounded goo and the later floor correction | 23 | 80/80 | 6/8 | [7](../native-code/x1/x1-shared-8184c0.md#open-questions) |
| [`81:8160`](../native-code/x1/x1-shared-8181d4.md) | `008160` | Player initialization, checkpoint reselection and initial request fields | 3 | 77/83 | 2/3 | [3](../native-code/x1/x1-shared-8181d4.md#open-questions) |
| [`81:81C3`](../native-code/x1/x1-service-819c0b.md) | `0081C3` | Dash dust admission, both player call sites and the $31 effect | 0 | 209/242 | 17/26 | [3](../native-code/x1/x1-service-819c0b.md#open-questions) |
| [`81:8208`](../native-code/x1/x1-camera-scroll.md) | `008208` | Foreground camera follow, player clipping and four delayed scroll limits | 157 | 365/369 | 49/53 | [3](../native-code/x1/x1-camera-scroll.md#open-questions) |
| [`81:8258`](../native-code/x1/x1-service-8196dc.md) | `008258` | Victory exit request, centering and departure timing | 1 | 253/257 | 20/32 | [4](../native-code/x1/x1-service-8196dc.md#open-questions) |
| [`81:8287`](../native-code/x1/x1-shared-81873c.md) | `008287` | Wall-kick preparation, ten-update Dash reservation and release | 2 | 166/185 | 13/28 | [3](../native-code/x1/x1-shared-81873c.md#open-questions) |
| [`81:8299`](../native-code/x1/x1-service-819e45.md) | `008299` | Stage 08 tired idle triggers small effect $31/07 | 0 | 214/244 | 13/21 | [4](../native-code/x1/x1-service-819e45.md#open-questions) |
| [`81:829C`](../native-code/x1/x1-shared-818651.md) | `00829C` | Recoil impulse, Body timing and cancellation of the small pulse | 3 | 97/97 | 8/8 | [3](../native-code/x1/x1-shared-818651.md#open-questions) |
| [`81:829C`](../native-code/x1/x1-shared-818d29.md) | `00829C` | Ladder mount, exit, descent and continuous movement | 6 | 160/160 | 20/20 | [5](../native-code/x1/x1-shared-818d29.md#open-questions) |
| [`81:829E`](../native-code/x1/x1-shared-8189f0.md) | `00829E` | Action $22 times the descending beam, terrain probe and landing | 35 | 36/36 | 3/3 | [5](../native-code/x1/x1-shared-8189f0.md#open-questions) |
| [`81:829E`](../native-code/x1/x1-shared-818b44.md) | `00829E` | Action $1C gates animation during boss-door travel | 4 | 5/5 | 1/1 | [3](../native-code/x1/x1-shared-818b44.md#open-questions) |
| [`81:829E`](../native-code/x1/x1-shared-818e75.md) | `00829E` | Action $2C replays the rider selector on a cleared step | 7 | 8/8 | 1/1 | [3](../native-code/x1/x1-shared-818e75.md#open-questions) |
| [`81:829E`](../native-code/x1/x1-shared-818f41.md) | `00829E` | Action $30 latches the held player between grip requests | 6 | 7/7 | 1/1 | [3](../native-code/x1/x1-shared-818f41.md#open-questions) |
| [`81:829E`](../native-code/x1/x1-shared-81917c.md) | `00829E` | Action $32 consumes post-actor cues on the following player pass | 36 | 37/37 | 4/4 | [3](../native-code/x1/x1-shared-81917c.md#open-questions) |
| [`81:829E`](../native-code/x1/x1-shared-81923f.md) | `00829E` | Action $36 waits for a rebound before consuming the boss stagger timer | 69 | 73/73 | 5/5 | [5](../native-code/x1/x1-shared-81923f.md#open-questions) |
| [`81:8398`](../native-code/x1/x1-shared-8183c4.md) | `008398` | Jump requests from pre-walk, full walk and a four-column contact | 5 | 142/151 | 16/23 | [3](../native-code/x1/x1-shared-8183c4.md#open-questions) |
| [`81:83AC`](../native-code/x1/x1-service-819536.md) | `0083AC` | Firing pose expiry and the two player script clocks | 15 | 155/159 | 7/10 | [4](../native-code/x1/x1-service-819536.md#open-questions) |
| [`81:84C7`](../native-code/x1/x1-service-84a333.md) | `0084C7` | Independent camera shake channels and pulse timing | 0 | 116/131 | 10/10 | [3](../native-code/x1/x1-service-84a333.md#open-questions) |
| [`81:8581`](../native-code/x1/x1-service-819e97.md) | `008581` | Helmet ceiling probes, foreground mutation and redraw queue | 0 | 264/335 | 8/17 | [3](../native-code/x1/x1-service-819e97.md#open-questions) |
| [`81:8894`](../native-code/x1/x1-service-8198f2.md) | `008894` | Boots wall break and shared fragment allocation | 0 | 66/166 | 4/13 | [5](../native-code/x1/x1-service-8198f2.md#open-questions) |
| [`81:8928`](../native-code/x1/x1-service-819e04.md) | `008928` | Dash exits, collision record timing and jump clearance | 0 | 110/127 | 7/16 | [3](../native-code/x1/x1-service-819e04.md#open-questions) |
| [`81:89CB`](../native-code/x1/x1-service-81942b.md) | `0089CB` | Dash recovery firing pose and special weapon energy admission | 0 | 105/117 | 5/16 | [5](../native-code/x1/x1-service-81942b.md#open-questions) |
| [`81:8A45`](../native-code/x1/x1-shared-819c85.md) | `008A45` | Death palette brightening, component saturation and publication order | 1 | 84/84 | 9/9 | [4](../native-code/x1/x1-shared-819c85.md#open-questions) |
| [`81:8A45`](../native-code/x1/x1-shared-819e0e.md) | `008A45` | Death setup, negative small-effect status and the subtype $11 lifetime | 1 | 120/120 | 7/7 | [4](../native-code/x1/x1-shared-819e0e.md#open-questions) |
| [`81:8A75`](../native-code/x1/x1-shared-80db65.md) | `008A75` | Death completion, bounded retry clear and cave marker reuse | 22 | 95/95 | 9/9 | [6](../native-code/x1/x1-shared-80db65.md#open-questions) |
| [`81:9588`](../native-code/x1/x1-service-819588.md) | `009588` | Helmet-dependent pose selectors and three armor records | 5 | 224/286 | 11/23 | [6](../native-code/x1/x1-service-819588.md#open-questions) |
| [`81:984F`](../native-code/x1/x1-service-819e34.md) | `00984F` | Charge particle allocation, dispatch and release | 0 | 92/147 | 10/19 | [3](../native-code/x1/x1-service-819e34.md#open-questions) |
| [`81:9A0A`](../native-code/x1/x1-shared-80d90b.md) | `009A0A` | Weapon HUD, packed energy writeback and the zero-selection guard | 1 | 150/170 | 8/8 | [4](../native-code/x1/x1-shared-80d90b.md#open-questions) |
| [`81:A058`](../native-code/x1/x1-shared-81a0d9.md) | `00A058` | Two controller commands against the moving RT-55J guard and body | 29 | 158/158 | 11/24 | [5](../native-code/x1/x1-shared-81a0d9.md#open-questions) |
| [`81:AC92`](../native-code/x1/x1-shared-84a413.md) | `00AC92` | Extra-life publication before the post-allocation bus read | 1 | 23/26 | 2/3 | [4](../native-code/x1/x1-shared-84a413.md#open-questions) |
| [`81:AE26`](../native-code/x1/x1-shared-81aee5.md) | `00AE26` | RT-55J alternate claw, wall impact and owner death | 3 | 67/73 | 3/4 | [3](../native-code/x1/x1-shared-81aee5.md#open-questions) |
| [`81:AE26`](../native-code/x1/x1-shared-81af5f.md) | `00AE26` | RT-55J claw return, captured handoff and body pull | 1 | 161/165 | 13/17 | [3](../native-code/x1/x1-shared-81af5f.md#open-questions) |
| [`81:B3F9`](../native-code/x1/x1-shared-81b3f9.md) | `00B3F9` | Intro passenger stun round aim, contact and attachment | 4 | 69/69 | 4/4 | [3](../native-code/x1/x1-shared-81b3f9.md#open-questions) |
| [`81:B50C`](../native-code/x1/x1-shared-81bb4d.md) | `00B50C` | Chill Penguin defeat return, pose clock and rematch exit | 1 | 18/18 | 3/3 | [4](../native-code/x1/x1-shared-81bb4d.md#open-questions) |
| [`81:B536`](../native-code/x1/x1-shared-81b536.md) | `00B536` | Chill Penguin admission, first descent and floor timing | 2 | 38/38 | 1/1 | [3](../native-code/x1/x1-shared-81b536.md#open-questions) |
| [`81:B61F`](../native-code/x1/x1-pool-f793-1a.md) | `00B61F` | Chill Penguin breath, sculptures, freeze requests and fragments | 0 | 474/930 | 48/104 | [3](../native-code/x1/x1-pool-f793-1a.md#open-questions) |
| [`81:B61F`](../native-code/x1/x1-shared-81b646.md) | `00B61F` | Chill Penguin five action rows, body contact map and four rectangles | 6 | 50/50 | n/a | [3](../native-code/x1/x1-shared-81b646.md#open-questions) |
| [`81:B78C`](../native-code/x1/x1-shared-81b79d.md) | `00B78C` | Chill Penguin lever aim at center, request and release | 11 | 109/109 | 10/10 | [3](../native-code/x1/x1-shared-81b79d.md#open-questions) |
| [`81:B884`](../native-code/x1/x1-shared-81b891.md) | `00B884` | Chill Penguin slide setup, collision switch and rebounds | 9 | 75/75 | 6/6 | [3](../native-code/x1/x1-shared-81b891.md#open-questions) |
| [`81:B931`](../native-code/x1/x1-shared-81b942.md) | `00B931` | Chill Penguin jump aim, apex and post-motion speed limit | 8 | 78/78 | 6/6 | [3](../native-code/x1/x1-shared-81b942.md#open-questions) |
| [`81:BF52`](../native-code/x1/x1-shared-81bf52.md) | `00BF52` | Chill Penguin paired sculpture requests and projectile slot contention | 0 | 155/420 | 11/40 | [4](../native-code/x1/x1-shared-81bf52.md#open-questions) |
| [`81:C395`](../native-code/x1/x1-actor-iworm.md) | `00C395` | Iworm emergence, terrain probes and life requests | 0 | 527/555 | 46/58 | [5](../native-code/x1/x1-actor-iworm.md#open-questions) |
| [`81:C429`](../native-code/x1/x1-shared-81c9c4.md) | `00C429` | Launch Octopus defeat return, pose clock and rematch exit | 1 | 21/21 | 4/4 | [4](../native-code/x1/x1-shared-81c9c4.md#open-questions) |
| [`81:C536`](../native-code/x1/x1-shared-81c54d.md) | `00C536` | Launch Octopus damage return, interruption and resume | 3 | 67/72 | 4/6 | [3](../native-code/x1/x1-shared-81c54d.md#open-questions) |
| [`81:C7CD`](../native-code/x1/x1-shared-81c7cd.md) | `00C7CD` | Launch Octopus escape, drain and captured player | 3 | 81/81 | 7/7 | [3](../native-code/x1/x1-shared-81c7cd.md#open-questions) |
| [`81:CC09`](../native-code/x1/x1-shared-81cc0c.md) | `00CC09` | RT-55J guard, body damage and defeat timing | 5 | 117/117 | 8/9 | [3](../native-code/x1/x1-shared-81cc0c.md#open-questions) |
| [`81:CCA9`](../native-code/x1/x1-shared-81cd5c.md) | `00CCA9` | RT-55J initial fall, jump and claw choice | 1 | 138/138 | 17/17 | [3](../native-code/x1/x1-shared-81cd5c.md#open-questions) |
| [`81:CDB4`](../native-code/x1/x1-shared-81ce8f.md) | `00CDB4` | RT-55J capture poses and the second claw allocation failure | 3 | 70/77 | 5/6 | [3](../native-code/x1/x1-shared-81ce8f.md#open-questions) |
| [`81:CDE4`](../native-code/x1/x1-shared-81f266.md) | `00CDE4` | RT-55J claw and ten live links before and during defeat | 28 | 118/118 | 5/11 | [5](../native-code/x1/x1-shared-81f266.md#open-questions) |
| [`81:CEC6`](../native-code/x1/x1-shared-87fc19.md) | `00CEC6` | Room observes retirement, then a deferred pre-owned Body capsule | 22 | 83/83 | 7/9 | [5](../native-code/x1/x1-shared-87fc19.md#open-questions) |
| [`81:D106`](../native-code/x1/x1-shared-81d19c.md) | `00D106` | Axe Max readiness, linked release and the promoted second log | 24 | 128/128 | 15/19 | [4](../native-code/x1/x1-shared-81d19c.md#open-questions) |
| [`81:E081`](../native-code/x1/x1-shared-849f97.md) | `00E081` | Player hold guard, retained action and release draw | 10 | 23/31 | 1/4 | [3](../native-code/x1/x1-shared-849f97.md#open-questions) |
| [`81:E4AB`](../native-code/x1/x1-sub-tanks.md) | `00E4AB` | Reserve ownership, recovery drops and pause transfer | 29 | 298/359 | 27/40 | [6](../native-code/x1/x1-sub-tanks.md#open-questions) |
| [`81:F483`](../native-code/x1/x1-shared-81f51f.md) | `00F483` | Three whirlpool activations under continuous control | 27 | 95/95 | 7/10 | [5](../native-code/x1/x1-shared-81f51f.md#open-questions) |
| [`81:F567`](../native-code/x1/x1-shared-81f5bd.md) | `00F567` | Ninety-five lift visits on the approach to the hull | 28 | 97/97 | 6/8 | [5](../native-code/x1/x1-shared-81f5bd.md#open-questions) |
| [`81:F69B`](../native-code/x1/x1-shared-81f708.md) | `00F69B` | Thunder Slimer approach through both camera rectangles and the ladder | 37 | 130/130 | 12/12 | [5](../native-code/x1/x1-shared-81f708.md#open-questions) |

## Banco 82

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`82:8174`](../native-code/x1/x1-shotgun-ice.md) | `010174` | Charged Shotgun Ice sled, movement limits and rider contact | 0 | 415/426 | 40/45 | [3](../native-code/x1/x1-shotgun-ice.md#open-questions) |
| [`82:820A`](../native-code/x1/x1-boomerang-cutter.md) | `01020A` | Boomerang Cutter flight phases and vector commits | 0 | 255/259 | 18/18 | [4](../native-code/x1/x1-boomerang-cutter.md#open-questions) |
| [`82:83B0`](../native-code/x1/x1-shared-828538.md) | `0103B0` | Boomerang Cutter item priority, delayed transport and shared release byte | 1 | 179/183 | 22/25 | [3](../native-code/x1/x1-shared-828538.md#open-questions) |
| [`82:88B0`](../native-code/x1/x1-shared-8288b0.md) | `0108B0` | Crusher drill displacement of the linked carrier | 0 | 232/677 | 19/51 | [3](../native-code/x1/x1-shared-8288b0.md#open-questions) |
| [`82:AE57`](../native-code/x1/x1-shared-82af0b.md) | `012E57` | Checkpoint one to the second Anglerge camera lock | 27 | 116/116 | 3/4 | [4](../native-code/x1/x1-shared-82af0b.md#open-questions) |
| [`82:AF91`](../native-code/x1/x1-shared-82afb1.md) | `012F91` | Forty-two live pellet contacts and three damage rows | 19 | 64/64 | 13/13 | [5](../native-code/x1/x1-shared-82afb1.md#open-questions) |
| [`82:AFFB`](../native-code/x1/x1-shared-82b046.md) | `012FFB` | Three repeated proposals during live Anglerge combat | 29 | 118/118 | 21/22 | [4](../native-code/x1/x1-shared-82b046.md#open-questions) |
| [`82:B13B`](../native-code/x1/x1-shared-82b1f2.md) | `01313B` | A scan starts between two consecutive pellet checks | 21 | 70/70 | 2/4 | [4](../native-code/x1/x1-shared-82b1f2.md#open-questions) |
| [`82:B342`](../native-code/x1/x1-shared-82b393.md) | `013342` | Anglerge map restoration, three independent requests and two items | 28 | 119/119 | 7/8 | [5](../native-code/x1/x1-shared-82b393.md#open-questions) |
| [`82:B800`](../native-code/x1/x1-shared-82b806.md) | `013800` | Anglerge expiry still spends all three draws when the object pool is full | 25 | 77/77 | 5/5 | [5](../native-code/x1/x1-shared-82b806.md#open-questions) |
| [`82:BAC3`](../native-code/x1/x1-shared-82bca9.md) | `013AC3` | Bee Blader wreck scatter, downward crush and landing order | 2 | 133/138 | 13/14 | [3](../native-code/x1/x1-shared-82bca9.md#open-questions) |
| [`82:BBD1`](../native-code/x1/x1-shared-82bbd1.md) | `013BD1` | Bee Blader hover reversal across four attack paths | 0 | 640/731 | 44/60 | [3](../native-code/x1/x1-shared-82bbd1.md#open-questions) |
| [`82:BE13`](../native-code/x1/x1-shared-82beed.md) | `013E13` | Stage 01 linked head, descent threshold and 200-visit oscillation | 2 | 43/43 | 4/4 | [3](../native-code/x1/x1-shared-82beed.md#open-questions) |
| [`82:BE13`](../native-code/x1/x1-shared-82bf32.md) | `013E13` | Linked head, discarded random side and material-gated rise | 2 | 65/65 | 5/5 | [3](../native-code/x1/x1-shared-82bf32.md#open-questions) |
| [`82:BE13`](../native-code/x1/x1-shared-82bfec.md) | `013E13` | Linked head, horizontal entrance and bounded pursuit | 3 | 155/155 | 25/25 | [3](../native-code/x1/x1-shared-82bfec.md#open-questions) |
| [`82:BE13`](../native-code/x1/x1-shared-82c125.md) | `013E13` | Linked head, four eight-tick turning arcs and a signed half-step | 2 | 110/110 | 15/16 | [3](../native-code/x1/x1-shared-82c125.md#open-questions) |
| [`82:C38C`](../native-code/x1/x1-shared-82c4e5.md) | `01438C` | Terminal segment defeat, two retirement routes and six moving drop attempts | 1 | 151/196 | 7/18 | [3](../native-code/x1/x1-shared-82c4e5.md#open-questions) |
| [`82:C3B7`](../native-code/x1/x1-shared-82c533.md) | `0143B7` | Segment contact before delayed motion, curved support and player displacement | 1 | 226/226 | 26/28 | [3](../native-code/x1/x1-shared-82c533.md#open-questions) |
| [`82:C3E0`](../native-code/x1/x1-shared-82c648.md) | `0143E0` | Stage 01 successive segment carries and an unlinked flat support test | 9 | 42/42 | 5/5 | [3](../native-code/x1/x1-shared-82c648.md#open-questions) |
| [`82:C78C`](../native-code/x1/x1-shared-82c7ce.md) | `01478C` | Segmented enemy hit precedence and the delayed terminal defeat | 44 | 65/65 | 3/3 | [5](../native-code/x1/x1-shared-82c7ce.md#open-questions) |
| [`82:D97A`](../native-code/x1/x1-shared-87c5b0.md) | `01597A` | Ship-launched Sky Claw, six rising steps or all 32 | 27 | 54/54 | 6/7 | [5](../native-code/x1/x1-shared-87c5b0.md#open-questions) |
| [`82:DB76`](../native-code/x1/x1-shared-82de86.md) | `015B76` | Bosspider preparation, script clock and unsnapped return | 2 | 202/207 | 17/19 | [4](../native-code/x1/x1-shared-82de86.md#open-questions) |
| [`82:DB76`](../native-code/x1/x1-shared-82dfc0.md) | `015B76` | Bosspider defeat submission, scattered effects and fixed-color transfer | 9 | 244/246 | 19/20 | [9](../native-code/x1/x1-shared-82dfc0.md#open-questions) |
| [`82:DBCB`](../native-code/x1/x1-service-82e0ef.md) | `015BCB` | Bosspider route probes, bridge rows and turn decisions | 6 | 342/347 | 27/29 | [6](../native-code/x1/x1-service-82e0ef.md#open-questions) |
| [`82:E9E6`](../native-code/x1/x1-shared-82e998.md) | `0169E6` | Single road slab, byte-indexed release and conditional BRK boundary | 1 | 40/41 | 6/7 | [3](../native-code/x1/x1-shared-82e998.md#open-questions) |
| [`82:EBCC`](../native-code/x1/x1-shared-82d9c3.md) | `016BCC` | From the ship placement to six live bomb slots | 29 | 107/107 | 4/6 | [4](../native-code/x1/x1-shared-82d9c3.md#open-questions) |
| [`82:EBF4`](../native-code/x1/x1-shared-82ec48.md) | `016BF4` | Ship entry with and without the last pre-hull jump | 27 | 115/115 | 7/8 | [5](../native-code/x1/x1-shared-82ec48.md#open-questions) |
| [`82:FBF6`](../native-code/x1/x1-actor-sea-attacker.md) | `017BF6` | Sea Attacker movement, hit response and queue selection | 47 | 492/524 | 43/57 | [7](../native-code/x1/x1-actor-sea-attacker.md#open-questions) |

## Banco 83

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`83:8000`](../native-code/x1/x1-shared-83875b.md) | `018000` | Ride Armor double tap and button arbitration | 2 | 106/106 | 14/14 | [3](../native-code/x1/x1-shared-83875b.md#open-questions) |
| [`83:8016`](../native-code/x1/x1-shared-8387bb.md) | `018016` | Ride Armor activation range and post-contact clamps | 2 | 131/131 | 12/13 | [3](../native-code/x1/x1-shared-8387bb.md#open-questions) |
| [`83:80E1`](../native-code/x1/x1-shared-8382ff.md) | `0180E1` | Ride Armor and two Vile landings, marker consumption and input priority | 3 | 70/70 | 11/12 | [3](../native-code/x1/x1-shared-8382ff.md#open-questions) |
| [`83:80E1`](../native-code/x1/x1-shared-83871d.md) | `0180E1` | Ride Armor air punch direction, walk and jump speeds | 1 | 213/283 | 25/54 | [3](../native-code/x1/x1-shared-83871d.md#open-questions) |
| [`83:80E1`](../native-code/x1/x1-shared-838969.md) | `0180E1` | Ride Armor dash continuation and punch movement | 1 | 92/149 | 12/28 | [3](../native-code/x1/x1-shared-838969.md#open-questions) |
| [`83:9387`](../native-code/x1/x1-shared-839387.md) | `019387` | Normal Rolling Shield startup before the first opposing-slot test | 1 | 13/13 | 2/2 | [3](../native-code/x1/x1-shared-839387.md#open-questions) |
| [`83:941C`](../native-code/x1/x1-service-84a4ab.md) | `01941C` | Small effect 02 from allocation through retirement | 1 | 145/157 | 10/13 | [4](../native-code/x1/x1-service-84a4ab.md#open-questions) |
| [`83:9C53`](../native-code/x1/x1-shared-839dc5.md) | `019C53` | Charged Rolling Shield position after contact, blink and release | 1 | 148/155 | 12/15 | [3](../native-code/x1/x1-shared-839dc5.md#open-questions) |
| [`83:A391`](../native-code/x1/x1-shared-83a55b.md) | `01A391` | Shotgun Ice sled breakup and deferred debris velocities | 1 | 123/126 | 11/11 | [3](../native-code/x1/x1-shared-83a55b.md#open-questions) |
| [`83:A432`](../native-code/x1/x1-service-8280b4.md) | `01A432` | Actor view flags, six pointer queues and output capacity | 4 | 374/396 | 30/40 | [5](../native-code/x1/x1-service-8280b4.md#open-questions) |
| [`83:A73E`](../native-code/x1/x1-shared-83a7dc.md) | `01A73E` | The falling rock posts a collision before its receiver advances | 13 | 50/50 | 3/7 | [5](../native-code/x1/x1-shared-83a7dc.md#open-questions) |
| [`83:A921`](../native-code/x1/x1-shared-83a94f.md) | `01A921` | Airborne goo claims the player while the room seal is still active | 39 | 102/102 | 13/16 | [6](../native-code/x1/x1-shared-83a94f.md#open-questions) |
| [`83:AA6A`](../native-code/x1/x1-shared-83aa94.md) | `01AA6A` | Thunder Slimer release by ordinary zero and by an edge after wrap | 27 | 55/55 | 6/8 | [7](../native-code/x1/x1-shared-83aa94.md#open-questions) |
| [`83:B144`](../native-code/x1/x1-shared-83b2a4.md) | `01B144` | Armored Armadillo, admission, map request and odd-tick HP fill | 2 | 97/99 | 6/7 | [3](../native-code/x1/x1-shared-83b2a4.md#open-questions) |
| [`83:B144`](../native-code/x1/x1-shared-83b3c7.md) | `01B144` | Armored Armadillo nonlethal body contact and player HP latch | 2 | 149/160 | 26/34 | [3](../native-code/x1/x1-shared-83b3c7.md#open-questions) |
| [`83:B2E8`](../native-code/x1/x1-shared-83b4cd.md) | `01B2E8` | Armored Armadillo, roll impact, decision order and rebound axes | 6 | 155/158 | 8/13 | [4](../native-code/x1/x1-shared-83b4cd.md#open-questions) |
| [`83:B2E8`](../native-code/x1/x1-shared-83b628.md) | `01B2E8` | Armored Armadillo, wait decisions, forced alternation and guard expiry | 2 | 64/64 | 10/10 | [3](../native-code/x1/x1-shared-83b628.md#open-questions) |
| [`83:B2E8`](../native-code/x1/x1-shared-83b6d2.md) | `01B2E8` | Armored Armadillo, volley admission, muzzle effect and failed shot cost | 1 | 64/64 | 6/6 | [3](../native-code/x1/x1-shared-83b6d2.md#open-questions) |
| [`83:B2E8`](../native-code/x1/x1-shared-83b7b0.md) | `01B2E8` | Armored Armadillo, counter requests, radial fan and recovery | 2 | 78/78 | 7/7 | [3](../native-code/x1/x1-shared-83b7b0.md#open-questions) |
| [`83:B826`](../native-code/x1/x1-shared-83baca.md) | `01B826` | Armored Armadillo shock slide and five mirrored armor fragments | 1 | 201/201 | 18/19 | [3](../native-code/x1/x1-shared-83baca.md#open-questions) |
| [`83:B9C8`](../native-code/x1/x1-service-83b9c8.md) | `01B9C8` | Armored Armadillo animation requests and marker timing | 12 | 311/352 | 17/26 | [4](../native-code/x1/x1-service-83b9c8.md#open-questions) |
| [`83:BC76`](../native-code/x1/x1-shared-83bce4.md) | `01BC76` | Two cave rocks settle at different floor heights in one approach | 24 | 67/67 | 4/10 | [5](../native-code/x1/x1-shared-83bce4.md#open-questions) |
| [`83:BD6A`](../native-code/x1/x1-shared-83be9d.md) | `01BD6A` | The live buster breaks only the second settled cave rock | 29 | 129/129 | 9/12 | [5](../native-code/x1/x1-shared-83be9d.md#open-questions) |
| [`83:BEC3`](../native-code/x1/x1-shared-83befe.md) | `01BEC3` | Live cave fragment row and the first independent movement | 14 | 63/63 | 4/4 | [5](../native-code/x1/x1-shared-83befe.md#open-questions) |
| [`83:BF44`](../native-code/x1/x1-shared-83bfba.md) | `01BF44` | Mole Borer, walking cue and the idle drill-only lethal transition | 2 | 62/62 | 6/6 | [4](../native-code/x1/x1-shared-83bfba.md#open-questions) |
| [`83:C667`](../native-code/x1/x1-shared-83cd41.md) | `01C667` | Stationary $10/$0B effect before landing dust or on a boarding marker | 1 | 188/212 | 18/21 | [3](../native-code/x1/x1-shared-83cd41.md#open-questions) |
| [`83:C670`](../native-code/x1/x1-shared-83cbb2.md) | `01C670` | Armor recoil after the action, with temporary motion and shared dust | 1 | 156/166 | 12/20 | [3](../native-code/x1/x1-shared-83cbb2.md#open-questions) |
| [`83:CAAB`](../native-code/x1/x1-shared-83cc52.md) | `01CAAB` | Mechanical breakup, ten fragments and the optional two halves | 1 | 109/109 | 5/7 | [3](../native-code/x1/x1-shared-83cc52.md#open-questions) |
| [`83:CABD`](../native-code/x1/x1-shared-83ccbd.md) | `01CABD` | Eight armor chips, descending subtypes and the retained bounce word | 1 | 91/91 | 6/6 | [3](../native-code/x1/x1-shared-83ccbd.md#open-questions) |
| [`83:CFB4`](../native-code/x1/x1-shared-83cfe1.md) | `01CFB4` | Intro rescue, first-hit latch and passenger handoff to the second shot | 1 | 101/101 | 5/6 | [3](../native-code/x1/x1-shared-83cfe1.md#open-questions) |
| [`83:CFB4`](../native-code/x1/x1-shared-83d0da.md) | `01CFB4` | Vile’s two Ride Armors, distance gates, random decisions and capture priority | 3 | 161/161 | 21/21 | [5](../native-code/x1/x1-shared-83d0da.md#open-questions) |
| [`83:CFB4`](../native-code/x1/x1-shared-83d159.md) | `01CFB4` | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall | 8 | 218/218 | 28/28 | [4](../native-code/x1/x1-shared-83d159.md#open-questions) |
| [`83:CFB4`](../native-code/x1/x1-shared-83d233.md) | `01CFB4` | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash | 8 | 264/264 | 36/36 | [4](../native-code/x1/x1-shared-83d233.md#open-questions) |
| [`83:CFB4`](../native-code/x1/x1-shared-83d68e.md) | `01CFB4` | Intro passenger, post-integration limit and release after the landing | 1 | 75/75 | 7/7 | [3](../native-code/x1/x1-shared-83d68e.md#open-questions) |
| [`83:D85C`](../native-code/x1/x1-shared-83d8fd.md) | `01D85C` | Crag Man camera claims and the strict approach on both sides | 10 | 46/46 | 2/4 | [4](../native-code/x1/x1-shared-83d8fd.md#open-questions) |
| [`83:D90E`](../native-code/x1/x1-shared-83d936.md) | `01D90E` | Crag Man first floor, quarter rebound and landing children | 20 | 120/120 | 4/8 | [4](../native-code/x1/x1-shared-83d936.md#open-questions) |
| [`83:D94F`](../native-code/x1/x1-shared-83d99c.md) | `01D94F` | The second floor, sequence completion and first reload | 22 | 86/86 | 7/9 | [5](../native-code/x1/x1-shared-83d99c.md#open-questions) |
| [`83:DA2E`](../native-code/x1/x1-shared-83da43.md) | `01DA2E` | Crag Man release clock, selector control and aimed flight | 21 | 83/83 | 6/13 | [6](../native-code/x1/x1-shared-83da43.md#open-questions) |
| [`83:E866`](../native-code/x1/x1-shared-83ec30.md) | `01E866` | Stage 09 Ride Armor retreat, firing pose and stun shot allocation | 2 | 60/60 | 6/6 | [4](../native-code/x1/x1-shared-83ec30.md#open-questions) |
| [`83:EF35`](../native-code/x1/x1-shared-83ef38.md) | `01EF35` | Return through the lower cave with a live release flag | 16 | 53/53 | 6/8 | [6](../native-code/x1/x1-shared-83ef38.md#open-questions) |
| [`83:EF49`](../native-code/x1/x1-shared-83efd6.md) | `01EF49` | From the first checkpoint to eight lower-cave rock attempts | 27 | 86/86 | 8/12 | [5](../native-code/x1/x1-shared-83efd6.md#open-questions) |
| [`83:F5FB`](../native-code/x1/x1-service-83f67e.md) | `01F5FB` | Capsule window scanline tables and HDMA channel setup | 1 | 180/190 | 9/15 | [3](../native-code/x1/x1-service-83f67e.md#open-questions) |
| [`83:F868`](../native-code/x1/x1-shared-80a520.md) | `01F868` | Stage-zero completion, two text requests and a terminal yielding loop | 1 | 158/158 | 8/8 | [3](../native-code/x1/x1-shared-80a520.md#open-questions) |
| [`83:FE0C`](../native-code/x1/x1-service-80b087.md) | `01FE0C` | Object group staging and queued transfers | 2 | 295/299 | 11/15 | [6](../native-code/x1/x1-service-80b087.md#open-questions) |
| [`83:FE1A`](../native-code/x1/x1-service-80b42c.md) | `01FE1A` | Background tile requests run in scheduler slot $20 | 1 | 175/202 | 9/15 | [4](../native-code/x1/x1-service-80b42c.md#open-questions) |
| [`83:FE2F`](../native-code/x1/x1-service-80b4f3.md) | `01FE2F` | Stage palette selection and restoration after capsule dialogue | 0 | 144/149 | 6/8 | [4](../native-code/x1/x1-service-80b4f3.md#open-questions) |

## Banco 84

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`84:833D`](../native-code/x1/x1-shared-848373.md) | `02033D` | Map inspection mode, entry, alternating display masks and label queue | 2 | 150/150 | 3/5 | [3](../native-code/x1/x1-shared-848373.md#open-questions) |
| [`84:8343`](../native-code/x1/x1-shared-848705.md) | `020343` | Foreground inspection mode, five numeric records and the following cursor update | 1 | 305/314 | 16/21 | [3](../native-code/x1/x1-shared-848705.md#open-questions) |
| [`84:839B`](../native-code/x1/x1-shared-8484cd.md) | `02039B` | Map inspection mode, signed viewport alignment and transition gates | 1 | 58/58 | 4/4 | [3](../native-code/x1/x1-shared-8484cd.md#open-questions) |
| [`84:839B`](../native-code/x1/x1-shared-84851b.md) | `02039B` | Map inspection mode, fifteen sampled words, fourteen formatted cells | 2 | 144/144 | 6/6 | [3](../native-code/x1/x1-shared-84851b.md#open-questions) |
| [`84:893D`](../native-code/x1/x1-shared-84893d.md) | `02093D` | Two 28-word transfers for a diagnostic row | 1 | 35/35 | n/a | [3](../native-code/x1/x1-shared-84893d.md#open-questions) |
| [`84:898A`](../native-code/x1/x1-shared-84898a.md) | `02098A` | RGB mode, navigation, window and palette selection | 8 | 234/234 | 28/29 | [3](../native-code/x1/x1-shared-84898a.md#open-questions) |
| [`84:8AF0`](../native-code/x1/x1-shared-848af0.md) | `020AF0` | RGB label runs, numeric rows, cursor and backdrop preview | 5 | 302/304 | 6/7 | [2](../native-code/x1/x1-shared-848af0.md#open-questions) |
| [`84:8D57`](../native-code/x1/x1-shared-848d57.md) | `020D57` | RGB component reader and writer vectors | 7 | 118/118 | 1/1 | [2](../native-code/x1/x1-shared-848d57.md#open-questions) |
| [`84:8FC8`](../native-code/x1/x1-service-848fca.md) | `020FC8` | Pose requests and the eight-byte OBJ transfer queue | 1 | 182/191 | 5/6 | [4](../native-code/x1/x1-service-848fca.md#open-questions) |
| [`84:90A0`](../native-code/x1/x1-service-8490a0.md) | `0210A0` | Actor material probes and Crusher floor replacement | 0 | 38/314 | 0/34 | [4](../native-code/x1/x1-service-8490a0.md#open-questions) |
| [`84:9156`](../native-code/x1/x1-shared-849156.md) | `021156` | Long foreground index entry, material callers and a fifteen-cell row | 1 | 195/195 | 5/5 | [3](../native-code/x1/x1-shared-849156.md#open-questions) |
| [`84:91CE`](../native-code/x1/x1-terrain-slopes.md) | `0211CE` | Floor sampling, slope resolution and center resampling | 3 | 386/388 | 29/33 | [6](../native-code/x1/x1-terrain-slopes.md#open-questions) |
| [`84:9600`](../native-code/x1/x1-shared-84992c.md) | `021600` | X1 class $11 floor sinking and fractional carry | 1 | 17/17 | n/a | [4](../native-code/x1/x1-shared-84992c.md#open-questions) |
| [`84:9816`](../native-code/x1/x1-terrain-motion.md) | `021816` | Conveyor floor correction and horizontal collision recheck | 6 | 204/216 | 13/18 | [5](../native-code/x1/x1-terrain-motion.md#open-questions) |
| [`84:9A24`](../native-code/x1/x1-service-849a24.md) | `021A24` | Wall kick side selection, break flags and effect offsets | 0 | 195/242 | 10/38 | [4](../native-code/x1/x1-service-849a24.md#open-questions) |
| [`84:9D7E`](../native-code/x1/x1-shared-838810.md) | `021D7E` | Ride Armor rider visibility, recoil movement and terminal countdown | 2 | 208/210 | 21/28 | [3](../native-code/x1/x1-shared-838810.md#open-questions) |
| [`84:A37F`](../native-code/x1/x1-drop-motion.md) | `02237F` | Extra life from drop selection to collection | 11 | 403/433 | 36/49 | [3](../native-code/x1/x1-drop-motion.md#open-questions) |
| [`84:A66D`](../native-code/x1/x1-boss-victory.md) | `02266D` | Boss victory flags and stage exit dispatch | 4 | 241/356 | 26/38 | [6](../native-code/x1/x1-boss-victory.md#open-questions) |
| [`84:A66D`](../native-code/x1/x1-shared-84a76d.md) | `02266D` | Shared boss defeat countdown, component changes and late smoke | 4 | 360/362 | 31/33 | [5](../native-code/x1/x1-shared-84a76d.md#open-questions) |
| [`84:ABB2`](../native-code/x1/x1-shared-849ce5.md) | `022BB2` | Exactly coincident centers select the top of the airport support | 25 | 65/65 | 11/11 | [3](../native-code/x1/x1-shared-849ce5.md#open-questions) |
| [`84:AEFA`](../native-code/x1/x1-shared-84b479.md) | `022EFA` | Thunder Slimer landing, alternating BG2 scroll buffers and the staged HDMA list | 2 | 179/185 | 16/17 | [3](../native-code/x1/x1-shared-84b479.md#open-questions) |
| [`84:B152`](../native-code/x1/x1-shared-81b500.md) | `023152` | Two grid bolts, two proximity bolts and live damage on the fourth | 37 | 113/113 | 9/15 | [7](../native-code/x1/x1-shared-81b500.md#open-questions) |
| [`84:B1EA`](../native-code/x1/x1-shared-84b64d.md) | `0231EA` | Thunder Slimer admits four shots during camera convergence at full HP | 46 | 149/149 | 8/11 | [5](../native-code/x1/x1-shared-84b64d.md#open-questions) |

## Banco 87

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`87:8A7E`](../native-code/x1/x1-shared-87907e.md) | `038A7E` | Boomer Kuwanger defeat return, pose clock and rematch exit | 1 | 21/21 | 4/4 | [4](../native-code/x1/x1-shared-87907e.md#open-questions) |
| [`87:9041`](../native-code/x1/x1-shared-879050.md) | `039041` | Boomer Kuwanger interrupted action and conditional pose restart | 3 | 18/18 | 2/2 | [3](../native-code/x1/x1-shared-879050.md#open-questions) |
| [`87:92A8`](../native-code/x1/x1-service-8088cd.md) | `0392A8` | Boss gauge updates and the interrupt-driven command queue | 0 | 64/94 | 4/9 | [3](../native-code/x1/x1-service-8088cd.md#open-questions) |
| [`87:932E`](../native-code/x1/x1-service-848000.md) | `03932E` | Stage command lookup, map writes and paired transfer records | 0 | 482/521 | 18/28 | [5](../native-code/x1/x1-service-848000.md#open-questions) |
| [`87:9471`](../native-code/x1/x1-service-879663.md) | `039471` | Flame Mammoth attack rerolls and the separate oil launch draw | 0 | 49/364 | 2/40 | [3](../native-code/x1/x1-service-879663.md#open-questions) |
| [`87:9B70`](../native-code/x1/x1-shared-879d6a.md) | `039B70` | Factory actor $2A, surface phases and integer player displacement | 1 | 244/307 | 20/43 | [3](../native-code/x1/x1-shared-879d6a.md#open-questions) |
| [`87:9B70`](../native-code/x1/x1-shared-879e3f.md) | `039B70` | Factory actor $2A, optional phase-six tick and horizontal projectile $13 | 2 | 142/144 | 15/18 | [3](../native-code/x1/x1-shared-879e3f.md#open-questions) |
| [`87:A1AD`](../native-code/x1/x1-shared-87a452.md) | `03A1AD` | M-501 wingbeat gate before pursuit and vertical return | 1 | 38/43 | 3/4 | [3](../native-code/x1/x1-shared-87a452.md#open-questions) |
| [`87:B560`](../native-code/x1/x1-shared-87b6f5.md) | `03B560` | Two clocks retire the airport panes before the last map change | 72 | 167/167 | 22/22 | [2](../native-code/x1/x1-shared-87b6f5.md#open-questions) |
| [`87:C07A`](../native-code/x1/x1-shared-87c242.md) | `03C07A` | Stage five actor $48, player attributes, lift path and group-seven handoff | 1 | 300/303 | 21/22 | [3](../native-code/x1/x1-shared-87c242.md#open-questions) |
| [`87:C0AE`](../native-code/x1/x1-shared-82d86c.md) | `03C0AE` | Eagle boarding contact limits and the second vertical correction | 30 | 76/76 | 9/9 | [3](../native-code/x1/x1-shared-82d86c.md#open-questions) |
| [`87:C0D6`](../native-code/x1/x1-shared-849ff2.md) | `03C0D6` | Stage 05 checkpoint actor and the distinct player wait action $46 | 1 | 89/91 | 6/7 | [3](../native-code/x1/x1-shared-849ff2.md#open-questions) |
| [`87:C11D`](../native-code/x1/x1-shared-80e115.md) | `03C11D` | Boarding the stage 05 deck, clipping on the moving right edge | 24 | 75/75 | 12/12 | [2](../native-code/x1/x1-shared-80e115.md#open-questions) |
| [`87:C1F7`](../native-code/x1/x1-shared-87de3f.md) | `03C1F7` | Storm Eagle $52, fresh pose markers before the damage scan | 1 | 207/208 | 19/20 | [3](../native-code/x1/x1-shared-87de3f.md#open-questions) |
| [`87:C387`](../native-code/x1/x1-shared-87c44a.md) | `03C387` | Sky Claw patrol bounds and a dive from marker nine | 21 | 88/88 | 6/8 | [4](../native-code/x1/x1-shared-87c44a.md#open-questions) |
| [`87:C387`](../native-code/x1/x1-shared-87c646.md) | `03C387` | Sky Claw destruction, fragment priority and per-slot admission | 1 | 140/141 | 15/16 | [3](../native-code/x1/x1-shared-87c646.md#open-questions) |
| [`87:C462`](../native-code/x1/x1-shared-87c62e.md) | `03C462` | Sky Claw mouth overlap and the first capture write | 24 | 80/80 | 9/15 | [4](../native-code/x1/x1-shared-87c62e.md#open-questions) |
| [`87:C4D1`](../native-code/x1/x1-shared-87c6d0.md) | `03C4D1` | Sky Claw places the player opposite the live shot direction | 31 | 119/119 | 5/10 | [5](../native-code/x1/x1-shared-87c6d0.md#open-questions) |
| [`87:C54D`](../native-code/x1/x1-shared-87c58e.md) | `03C54D` | Sky Claw timeout, blast admission and actual damage order | 27 | 100/100 | 10/15 | [6](../native-code/x1/x1-shared-87c58e.md#open-questions) |
| [`87:C6B1`](../native-code/x1/x1-shared-87c6b1.md) | `03C6B1` | Sky Claw player placement, facing and final release | 12 | 290/330 | 21/36 | [4](../native-code/x1/x1-shared-87c6b1.md#open-questions) |
| [`87:C78B`](../native-code/x1/x1-shared-87c95c.md) | `03C78B` | Two bomb trigger paths with the same player | 18 | 61/61 | 4/7 | [5](../native-code/x1/x1-shared-87c95c.md#open-questions) |
| [`87:CA7B`](../native-code/x1/x1-shared-87cf38.md) | `03CA7B` | Capsule emergence child, rising debris and the final material test | 1 | 198/232 | 16/23 | [3](../native-code/x1/x1-shared-87cf38.md#open-questions) |
| [`87:CCB2`](../native-code/x1/x1-shared-84a01d.md) | `03CCB2` | Capsule exit request and the one-visit crystal marker | 1 | 89/89 | 8/9 | [3](../native-code/x1/x1-shared-84a01d.md#open-questions) |
| [`87:CD24`](../native-code/x1/x1-shared-87cef3.md) | `03CD24` | Two capsule pulse directions and the delayed period change | 1 | 197/197 | 18/19 | [3](../native-code/x1/x1-shared-87cef3.md#open-questions) |
| [`87:D85C`](../native-code/x1/x1-shared-87d884.md) | `03D85C` | First boss dispatch and physical landing from the airport retry | 28 | 89/89 | 7/7 | [3](../native-code/x1/x1-shared-87d884.md#open-questions) |
| [`87:D85C`](../native-code/x1/x1-storm-eagle.md) | `03D85C` | Storm Eagle flight, repeat targeting and return | 0 | 76/233 | 4/19 | [3](../native-code/x1/x1-storm-eagle.md#open-questions) |
| [`87:D93D`](../native-code/x1/x1-shared-87d95c.md) | `03D93D` | Health fill, room expansion and first weapon pass | 25 | 61/61 | 5/7 | [4](../native-code/x1/x1-shared-87d95c.md#open-questions) |
| [`87:D9BB`](../native-code/x1/x1-shared-87dde0.md) | `03D9BB` | Storm Eagle defeat return, pose clock and rematch exit | 4 | 65/69 | 6/9 | [4](../native-code/x1/x1-shared-87dde0.md#open-questions) |
| [`87:FB40`](../native-code/x1/x1-shared-87fb91.md) | `03FB40` | Upper cave entry, camera convergence and six actual wall pieces | 28 | 107/107 | 8/9 | [4](../native-code/x1/x1-shared-87fb91.md#open-questions) |
| [`87:FC64`](../native-code/x1/x1-shared-87fcc8.md) | `03FC64` | Six exit rows and the actual per-life release point | 24 | 74/74 | 5/5 | [5](../native-code/x1/x1-shared-87fcc8.md#open-questions) |
| [`87:FD4F`](../native-code/x1/x1-shared-87fdaf.md) | `03FD4F` | Airport checkpoint two, strict crossing and 29 failed alignments | 23 | 46/46 | 2/5 | [4](../native-code/x1/x1-shared-87fdaf.md#open-questions) |

## Banco 88

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`88:853E`](../native-code/x1/x1-shared-888cf3.md) | `04053E` | Sting Chameleon defeat return, pose clock and rematch exit | 1 | 24/24 | 3/3 | [4](../native-code/x1/x1-shared-888cf3.md#open-questions) |
| [`88:853E`](../native-code/x1/x1-sting-chameleon.md) | `04053E` | Sting Chameleon cloak, reveal gates and scanline transfer | 25 | 507/589 | 45/61 | [5](../native-code/x1/x1-sting-chameleon.md#open-questions) |
| [`88:870E`](../native-code/x1/x1-shared-88877b.md) | `04070E` | Sting Chameleon hit, recoil selection and contact cadence | 2 | 92/112 | 11/16 | [3](../native-code/x1/x1-shared-88877b.md#open-questions) |
| [`88:870E`](../native-code/x1/x1-shared-888e4f.md) | `04070E` | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers | 11 | 173/232 | 15/23 | [3](../native-code/x1/x1-shared-888e4f.md#open-questions) |
| [`88:870E`](../native-code/x1/x1-shared-888ea4.md) | `04070E` | Sting Chameleon ground tongue gate and landing timeout | 1 | 148/159 | 9/12 | [3](../native-code/x1/x1-shared-888ea4.md#open-questions) |
| [`88:9558`](../native-code/x1/x1-actor-scrap.md) | `041558` | Scrap candidate resolves to a passenger and its attached flash | 0 | 190/252 | 15/23 | [3](../native-code/x1/x1-actor-scrap.md#open-questions) |
| [`88:97BA`](../native-code/x1/x1-shared-889b12.md) | `0417BA` | Mine cart wreck, previous marker and descending fragment packet | 1 | 135/135 | 11/11 | [3](../native-code/x1/x1-shared-889b12.md#open-questions) |
| [`88:9801`](../native-code/x1/x1-shared-889aad.md) | `041801` | Mine cart $3C contact, three unconditional map clears and camera-limited refresh | 1 | 101/118 | 5/5 | [3](../native-code/x1/x1-shared-889aad.md#open-questions) |
| [`88:9818`](../native-code/x1/x1-shared-889ae7.md) | `041818` | Mine cart floor response, landing effect and rebound threshold | 1 | 89/92 | 6/7 | [3](../native-code/x1/x1-shared-889ae7.md#open-questions) |
| [`88:9A67`](../native-code/x1/x1-shared-889b70.md) | `041A67` | Mine cart $34 side collision and eight independent dust searches | 1 | 81/81 | 11/11 | [3](../native-code/x1/x1-shared-889b70.md#open-questions) |
| [`88:9BE1`](../native-code/x1/x1-shared-88a334.md) | `041BE1` | Spark Mandrill defeat return, pose clock and rematch exit | 1 | 19/19 | 3/3 | [4](../native-code/x1/x1-shared-88a334.md#open-questions) |
| [`88:9BE3`](../native-code/x1/x1-shared-889bee.md) | `041BE3` | Spark Mandrill admission, fixed-color subtraction and descent to the meter | 8 | 109/109 | 11/11 | [3](../native-code/x1/x1-shared-889bee.md#open-questions) |
| [`88:9F26`](../native-code/x1/x1-shared-889f37.md) | `041F26` | Spark Mandrill ceiling grab, marker-indexed traverse and release | 22 | 124/124 | 9/10 | [4](../native-code/x1/x1-shared-889f37.md#open-questions) |
| [`88:A05B`](../native-code/x1/x1-shared-88a068.md) | `04205B` | Spark Mandrill running punch, stationary fallback and impact gates | 19 | 107/107 | 14/14 | [6](../native-code/x1/x1-shared-88a068.md#open-questions) |
| [`88:A170`](../native-code/x1/x1-shared-88a17d.md) | `042170` | Spark Mandrill leap, landing and the simultaneous attack decision | 10 | 56/56 | 3/3 | [3](../native-code/x1/x1-shared-88a17d.md#open-questions) |
| [`88:A268`](../native-code/x1/x1-shared-88a275.md) | `042268` | Spark Mandrill airborne freeze, grounded hold and thaw eligibility | 14 | 50/50 | 4/4 | [4](../native-code/x1/x1-shared-88a275.md#open-questions) |
| [`88:A3ED`](../native-code/x1/x1-shared-88a40b.md) | `0423ED` | Zero in stage 09, the two dialogue windows and opposite exits | 2 | 130/130 | 15/15 | [6](../native-code/x1/x1-shared-88a40b.md#open-questions) |
| [`88:A3ED`](../native-code/x1/x1-shared-88a626.md) | `0423ED` | Intro farewell, window signals and the last movement before handoff | 5 | 101/101 | 11/11 | [3](../native-code/x1/x1-shared-88a626.md#open-questions) |
| [`88:A7F8`](../native-code/x1/x1-capsule.md) | `0427F8` | Capsule hologram, small-pool admission and dialogue opening | 2 | 199/234 | 17/23 | [4](../native-code/x1/x1-capsule.md#open-questions) |
| [`88:C42C`](../native-code/x1/x1-shared-84a041.md) | `04442C` | Force player action $3A and approach camera X plus 48 | 1 | 124/124 | 11/11 | [3](../native-code/x1/x1-shared-84a041.md#open-questions) |
| [`88:CD30`](../native-code/x1/x1-shared-84a014.md) | `044D30` | Sigma terminal ramp, player action $34 and camera exit | 6 | 80/80 | 6/6 | [7](../native-code/x1/x1-shared-84a014.md#open-questions) |
| [`88:D672`](../native-code/x1/x1-shared-84a026.md) | `045672` | Two requests for player action $3C and actor $67's grip offsets | 3 | 262/268 | 18/23 | [3](../native-code/x1/x1-shared-84a026.md#open-questions) |
| [`88:D672`](../native-code/x1/x1-shared-84a038.md) | `045672` | Arm Parts award, forced input and delayed action $40 release | 1 | 96/103 | 6/8 | [3](../native-code/x1/x1-shared-84a038.md#open-questions) |
| [`88:D808`](../native-code/x1/x1-shared-88db7e.md) | `045808` | Stage nine actor $69, window attempts, re-entry and presentation | 1 | 258/260 | 20/22 | [3](../native-code/x1/x1-shared-88db7e.md#open-questions) |
| [`88:DAD3`](../native-code/x1/x1-shared-88dc97.md) | `045AD3` | Stage 09 actor $69, post-attack damage and release inside the level | 12 | 224/224 | 17/17 | [5](../native-code/x1/x1-shared-88dc97.md#open-questions) |
| [`88:DC8E`](../native-code/x1/x1-shared-88df83.md) | `045C8E` | Stage 09 actor $69, two dash thresholds and dust before the movement step | 5 | 111/111 | 9/9 | [6](../native-code/x1/x1-shared-88df83.md#open-questions) |
