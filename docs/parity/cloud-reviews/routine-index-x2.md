# X2 · Rotinas, testes e limites

[Voltar ao balanço](research-handoff.md) · 730 fichas · 2.715 observações nas seções de questões abertas.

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

Consulte também [despacho](../native-dispatch/x2.md), [eventos](../native-placements/x2.md),
[chamadas](../native-code/x2-calls.md) e [lacunas por banco](banks.md#x2).

## Banco 00

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`00:8000`](../native-code/x2/x2-boot-scheduler.md) | `000000` | Reset, interrupt relocation and task startup | 17 | 265/270 | 16/18 | [4](../native-code/x2/x2-boot-scheduler.md#open-questions) |
| [`00:801A`](../native-code/x2/x2-service-07d081.md) | `00001A` | Bubble Crab body palette staging and full CGRAM transfer | 0 | 93/176 | 6/9 | [6](../native-code/x2/x2-service-07d081.md#open-questions) |
| [`00:801A`](../native-code/x2/x2-service-7e219d.md) | `00001A` | NMI fixed fills and three VRAM transfer queues | 3 | 229/250 | 14/22 | [4](../native-code/x2/x2-service-7e219d.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-actor-61.md) | `000036` | Serges Tank body, four guns and linked parts | 0 | 285/594 | 8/32 | [2](../native-code/x2/x2-actor-61.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-actor-blecker-spotlight.md) | `000036` | Blecker spotlight sweep, alarm retention and slot order | 1 | 312/332 | 21/32 | [3](../native-code/x2/x2-actor-blecker-spotlight.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-actor-crash-roader.md) | `000036` | Crash Roader wall kicks, dust and fragment attempts | 0 | 255/480 | 24/47 | [4](../native-code/x2/x2-actor-crash-roader.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-actor-sabottein.md) | `000036` | Sabottein growth, collision and delayed population release | 0 | 256/474 | 23/51 | [3](../native-code/x2/x2-actor-sabottein.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-actor-scrambler.md) | `000036` | Scrambler admission, rotor release and Crystal Hunter reflection | 4 | 672/839 | 40/79 | [6](../native-code/x2/x2-actor-scrambler.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-dynamic-trigger.md) | `000036` | Palette crossings and ordered partial row updates | 0 | 170/170 | 9/9 | [3](../native-code/x2/x2-dynamic-trigger.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-event-11.md) | `000036` | Crystal Snail ice block initialization and shared state | 0 | 258/401 | 19/37 | [3](../native-code/x2/x2-event-11.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-magna-centipede.md) | `000036` | Magna Centipede event routing and attack selection | 1 | 346/413 | 29/52 | [4](../native-code/x2/x2-magna-centipede.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-player-states.md) | `000036` | Player dispatch, walk startup and ground speed selection | 24 | 359/373 | 44/55 | [3](../native-code/x2/x2-player-states.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-pool-f90d-14.md) | `000036` | Charged selection $0A and the five-way shot in pool $F90D | 0 | 500/617 | 48/78 | [3](../native-code/x2/x2-pool-f90d-14.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-pool-fa37-16.md) | `000036` | Magna Centipede tail volley, approach coordinates and return masks | 0 | 161/828 | 12/67 | [3](../native-code/x2/x2-pool-fa37-16.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-service-00da22.md) | `000036` | Type 3 defaults, resource lookup and slot reuse | 4 | 385/391 | 14/16 | [4](../native-code/x2/x2-service-00da22.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-service-018011.md) | `000036` | Palette descriptor copying and caller status | 1 | 72/257 | 2/18 | [3](../native-code/x2/x2-service-018011.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-service-01892b.md) | `000036` | Saved firing pose, initial muzzle position and X-only buster tracking | 0 | 217/217 | 15/15 | [4](../native-code/x2/x2-service-01892b.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-service-08b9c8.md) | `000036` | Jump admission, walking impulses and first displacement | 0 | 278/323 | 24/44 | [6](../native-code/x2/x2-service-08b9c8.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-service-08ba64.md) | `000036` | Ground dash entry, movement budget and auxiliary slot gates | 0 | 248/265 | 19/40 | [3](../native-code/x2/x2-service-08ba64.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-shared-0481c1.md) | `000036` | Discrete launch solver at $04:81C1 and three velocity consumers | 7 | 466/595 | 23/42 | [3](../native-code/x2/x2-shared-0481c1.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-stage-select.md) | `000036` | Stage Select cursor, map movement and stage handoff | 0 | 258/406 | 17/47 | [3](../native-code/x2/x2-stage-select.md#open-questions) |
| [`00:8036`](../native-code/x2/x2-wheel-gator.md) | `000036` | Wheel Gator arena, player switch latch and wave timing | 12 | 337/346 | 35/39 | [4](../native-code/x2/x2-wheel-gator.md#open-questions) |
| [`00:8038`](../native-code/x2/x2-actor-road-rider.md) | `000038` | Road Rider attachment and bouncing projectile | 0 | 186/569 | 18/65 | [4](../native-code/x2/x2-actor-road-rider.md#open-questions) |
| [`00:8038`](../native-code/x2/x2-hunter-rotation.md) | `000038` | Stage selection, X-Hunter rotation and room admission | 6 | 273/275 | 36/47 | [6](../native-code/x2/x2-hunter-rotation.md#open-questions) |
| [`00:8038`](../native-code/x2/x2-pool-fa37-0a.md) | `000038` | X2 $FA37 selector $0A, reversible vertical motion under stage 01 weather | 0 | 496/687 | 49/77 | [3](../native-code/x2/x2-pool-fa37-0a.md#open-questions) |
| [`00:8038`](../native-code/x2/x2-pool-fa37-15.md) | `000038` | Raider Killer projectiles, their four variants and the scanner counter | 22 | 779/789 | 71/79 | [6](../native-code/x2/x2-pool-fa37-15.md#open-questions) |
| [`00:8038`](../native-code/x2/x2-service-01de92.md) | `000038` | Intro hatch map writes and clipped tile updates | 0 | 186/322 | 3/4 | [3](../native-code/x2/x2-service-01de92.md#open-questions) |
| [`00:81A0`](../native-code/x2/x2-boss-damage.md) | `0001A0` | Weapon collision, resistance lookup and Wire Sponge defeat | 7 | 580/605 | 50/63 | [4](../native-code/x2/x2-boss-damage.md#open-questions) |
| [`00:81BD`](../native-code/x2/x2-shared-0081bd.md) | `0001BD` | Cancel selected task headers with a seven-bit mask | 4 | 437/487 | 26/33 | [4](../native-code/x2/x2-shared-0081bd.md#open-questions) |
| [`00:81DF`](../native-code/x2/x2-shared-0081df.md) | `0001DF` | Startup region test and the two reads of the cold-start marker | 4 | 30/30 | 3/3 | [3](../native-code/x2/x2-shared-0081df.md#open-questions) |
| [`00:82B4`](../native-code/x2/x2-shared-0082b4.md) | `0002B4` | Header-dependent delay and three holds around the startup input polls | 5 | 18/18 | n/a | [3](../native-code/x2/x2-shared-0082b4.md#open-questions) |
| [`00:8348`](../native-code/x2/x2-additional-checkpoints-00.md) | `000348` | Opening sequence checkpoint selection and event handoff | 0 | 544/787 | 32/52 | [3](../native-code/x2/x2-additional-checkpoints-00.md#open-questions) |
| [`00:837B`](../native-code/x2/x2-service-008457.md) | `00037B` | Request selection, transfer cursor and port acknowledgement | 0 | 13/156 | 0/20 | [3](../native-code/x2/x2-service-008457.md#open-questions) |
| [`00:84E3`](../native-code/x2/x2-shared-0084e3.md) | `0004E3` | Pause request pair, preserving close call and interrupt gates | 2 | 57/57 | 1/1 | [4](../native-code/x2/x2-shared-0084e3.md#open-questions) |
| [`00:84EF`](../native-code/x2/x2-shared-0084ef.md) | `0004EF` | Transition requests at $00:84EF and their caller arguments | 0 | 122/337 | 11/28 | [2](../native-code/x2/x2-shared-0084ef.md#open-questions) |
| [`00:84F5`](../native-code/x2/x2-shared-0084f5.md) | `0004F5` | Five $F0 call sites and their inherited argument bytes | 1 | 138/138 | 14/14 | [3](../native-code/x2/x2-shared-0084f5.md#open-questions) |
| [`00:859D`](../native-code/x2/x2-shared-00859d.md) | `00059D` | Transition register reset, shadow state and the shorter death path | 1 | 348/623 | 6/9 | [3](../native-code/x2/x2-shared-00859d.md#open-questions) |
| [`00:85F7`](../native-code/x2/x2-shared-0085f7.md) | `0005F7` | Master brightness rise and the scheduler wait at $00:85F7 | 0 | 240/409 | 14/27 | [2](../native-code/x2/x2-shared-0085f7.md#open-questions) |
| [`00:8619`](../native-code/x2/x2-shared-008619.md) | `000619` | Brightness descent, forced blank and task resumption | 0 | 205/368 | 13/26 | [3](../native-code/x2/x2-shared-008619.md#open-questions) |
| [`00:8641`](../native-code/x2/x2-shared-008641.md) | `000641` | Slot $40 brightness request, two-visit ramp and completion polls | 0 | 307/375 | 20/27 | [3](../native-code/x2/x2-shared-008641.md#open-questions) |
| [`00:8707`](../native-code/x2/x2-shared-008707.md) | `000707` | X2 shared transfer requests, seven-byte source lists and the $0500 queue | 1 | 293/413 | 12/19 | [4](../native-code/x2/x2-shared-008707.md#open-questions) |
| [`00:87AF`](../native-code/x2/x2-shared-0087af.md) | `0007AF` | Two setup destinations and the delayed display-control write | 1 | 187/242 | 9/9 | [3](../native-code/x2/x2-shared-0087af.md#open-questions) |
| [`00:87FC`](../native-code/x2/x2-shared-0087fc.md) | `0007FC` | Scene transition HDMA reset and mask publication order | 0 | 326/532 | 9/15 | [3](../native-code/x2/x2-shared-0087fc.md#open-questions) |
| [`00:881D`](../native-code/x2/x2-actor-6c.md) | `00081D` | Opening actor $6C and its completion signal | 0 | 316/379 | 16/23 | [3](../native-code/x2/x2-actor-6c.md#open-questions) |
| [`00:882D`](../native-code/x2/x2-shared-078000.md) | `00082D` | Opening transform preparation, interrupt handoff and actor release | 4 | 180/180 | 5/6 | [3](../native-code/x2/x2-shared-078000.md#open-questions) |
| [`00:885B`](../native-code/x2/x2-shared-00885b.md) | `00085B` | Restoring the default IRQ target after two opening phases or a skip | 1 | 143/143 | 9/9 | [3](../native-code/x2/x2-shared-00885b.md#open-questions) |
| [`00:88C4`](../native-code/x2/x2-additional-checkpoints-05.md) | `0008C4` | Stage 05 scripted checkpoint selection | 0 | 498/595 | 23/40 | [5](../native-code/x2/x2-additional-checkpoints-05.md#open-questions) |
| [`00:88C4`](../native-code/x2/x2-shared-008a5d.md) | `0008C4` | Opening point five clears 32 VRAM words and defers display release | 1 | 35/35 | 1/1 | [3](../native-code/x2/x2-shared-008a5d.md#open-questions) |
| [`00:8A33`](../native-code/x2/x2-shared-008a8d.md) | `000A33` | Three direct HDMA tables for the point-five opening scene | 1 | 77/77 | 1/1 | [3](../native-code/x2/x2-shared-008a8d.md#open-questions) |
| [`00:8A33`](../native-code/x2/x2-shared-00a151.md) | `000A33` | Reverse word fill and a twelve-by-twelve numbered region in WRAM | 2 | 38/38 | 4/4 | [3](../native-code/x2/x2-shared-00a151.md#open-questions) |
| [`00:8B4D`](../native-code/x2/x2-shared-008bb0.md) | `000B4D` | First opening screen, Start gate and register handoff | 3 | 36/36 | n/a | [3](../native-code/x2/x2-shared-008bb0.md#open-questions) |
| [`00:8B92`](../native-code/x2/x2-shared-008c80.md) | `000B92` | Opening scroll pair, staggered starts and four palette passes | 1 | 277/277 | 14/14 | [3](../native-code/x2/x2-shared-008c80.md#open-questions) |
| [`00:8BE5`](../native-code/x2/x2-shared-008df8.md) | `000BE5` | Opening scroll shadows and their six ordered register pairs | 2 | 19/19 | n/a | [3](../native-code/x2/x2-shared-008df8.md#open-questions) |
| [`00:8E57`](../native-code/x2/x2-proximity.md) | `000E57` | Camera admission, event indexing and retirement | 10 | 474/498 | 38/42 | [3](../native-code/x2/x2-proximity.md#open-questions) |
| [`00:8E57`](../native-code/x2/x2-shared-008ef9.md) | `000E57` | Playback READY slot, suppression and phase release on visit 164 | 2 | 55/55 | 4/4 | [3](../native-code/x2/x2-shared-008ef9.md#open-questions) |
| [`00:8E57`](../native-code/x2/x2-shared-008fdb.md) | `000E57` | Playback admission, packed controller words and the shared return | 9 | 129/129 | 12/12 | [3](../native-code/x2/x2-shared-008fdb.md#open-questions) |
| [`00:8E68`](../native-code/x2/x2-shared-008e68.md) | `000E68` | Demo load order, initial seed and ninth camera sample | 4 | 25/25 | n/a | [7](../native-code/x2/x2-shared-008e68.md#open-questions) |
| [`00:8F7A`](../native-code/x2/x2-pool-f90d-10.md) | `000F7A` | Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries | 6 | 482/508 | 43/67 | [6](../native-code/x2/x2-pool-f90d-10.md#open-questions) |
| [`00:8F9A`](../native-code/x2/x2-shared-008fee.md) | `000F9A` | Playback pause sign branch and post-restoration ramp | 3 | 10/10 | 2/2 | [3](../native-code/x2/x2-shared-008fee.md#open-questions) |
| [`00:9080`](../native-code/x2/x2-shared-009080.md) | `001080` | Menu player initialization, forced second pass and cursor position | 1 | 58/58 | n/a | [3](../native-code/x2/x2-shared-009080.md#open-questions) |
| [`00:9080`](../native-code/x2/x2-shared-0092f2.md) | `001080` | Three menu clear ranges and the forced return data bank | 3 | 35/35 | 3/3 | [3](../native-code/x2/x2-shared-0092f2.md#open-questions) |
| [`00:9248`](../native-code/x2/x2-shared-009248.md) | `001248` | Opening palette sequence, queue rewind and paired VRAM writes | 7 | 59/59 | 2/2 | [3](../native-code/x2/x2-shared-009248.md#open-questions) |
| [`00:93A8`](../native-code/x2/x2-shared-0093a8.md) | `0013A8` | Boss defeat palette task, six flashes and the alternate status-four exit | 2 | 118/118 | 9/9 | [4](../native-code/x2/x2-shared-0093a8.md#open-questions) |
| [`00:94E1`](../native-code/x2/x2-shared-0095fa.md) | `0014E1` | Three palette pulses and the two distinct WRAM snapshots | 4 | 60/60 | 1/1 | [3](../native-code/x2/x2-shared-0095fa.md#open-questions) |
| [`00:9541`](../native-code/x2/x2-shared-009545.md) | `001541` | Saturating per-channel palette addition and subtraction | 6 | 77/77 | 4/4 | [3](../native-code/x2/x2-shared-009545.md#open-questions) |
| [`00:9631`](../native-code/x2/x2-life-cycle.md) | `001631` | Spare lives, heart grants and death recovery | 0 | 215/538 | 22/50 | [4](../native-code/x2/x2-life-cycle.md#open-questions) |
| [`00:9639`](../native-code/x2/x2-additional-checkpoints-03.md) | `001639` | Stage 03 scene loads for checkpoint records 4 and 5 | 15 | 367/487 | 22/38 | [3](../native-code/x2/x2-additional-checkpoints-03.md#open-questions) |
| [`00:9639`](../native-code/x2/x2-additional-checkpoints-07.md) | `001639` | Overdrive Ostrich and the two extra stage 07 checkpoint selectors | 1 | 386/471 | 20/35 | [5](../native-code/x2/x2-additional-checkpoints-07.md#open-questions) |
| [`00:96AE`](../native-code/x2/x2-boss-victory.md) | `0016AE` | Victory admission, player departure and stage routing | 2 | 510/747 | 29/74 | [4](../native-code/x2/x2-boss-victory.md#open-questions) |
| [`00:9761`](../native-code/x2/x2-additional-checkpoints-06.md) | `001761` | Crystal Snail checkpoint 4 and player state $18 | 2 | 336/361 | 11/13 | [5](../native-code/x2/x2-additional-checkpoints-06.md#open-questions) |
| [`00:976C`](../native-code/x2/x2-shared-08954c.md) | `00176C` | B107. Stage-zero arrival, retry and the partner crossing | 17 | 278/279 | 23/24 | [4](../native-code/x2/x2-shared-08954c.md#open-questions) |
| [`00:9785`](../native-code/x2/x2-pause-return.md) | `001785` | Pause close dispatch and the two mapped input samples | 0 | 117/258 | 8/22 | [3](../native-code/x2/x2-pause-return.md#open-questions) |
| [`00:9823`](../native-code/x2/x2-shared-009823.md) | `001823` | Checkpoint handoff and the stage-five request override | 2 | 19/19 | 2/2 | [3](../native-code/x2/x2-shared-009823.md#open-questions) |
| [`00:984F`](../native-code/x2/x2-shared-0098b7.md) | `00184F` | Ordinary READY updates, release and the isolated seed write | 2 | 21/21 | 2/2 | [3](../native-code/x2/x2-shared-0098b7.md#open-questions) |
| [`00:98EE`](../native-code/x2/x2-actor-pararoid-r5.md) | `0018EE` | Pararoid R-5 capture, input edges and detached wall recovery | 0 | 128/622 | 8/72 | [4](../native-code/x2/x2-actor-pararoid-r5.md#open-questions) |
| [`00:98EE`](../native-code/x2/x2-shared-00e56b.md) | `0018EE` | Configurable controller masks, conflict swaps and rising edges | 5 | 173/173 | 21/21 | [3](../native-code/x2/x2-shared-00e56b.md#open-questions) |
| [`00:9D67`](../native-code/x2/x2-checkpoint-loader.md) | `001D67` | Checkpoint lookup, camera limits and teleport handoff | 0 | 205/209 | 7/10 | [2](../native-code/x2/x2-checkpoint-loader.md#open-questions) |
| [`00:9D98`](../native-code/x2/x2-shared-009d98.md) | `001D98` | Stage-dependent setup lists and the unconditional final yield | 2 | 31/31 | 2/2 | [3](../native-code/x2/x2-shared-009d98.md#open-questions) |
| [`00:9E85`](../native-code/x2/x2-shared-00b347.md) | `001E85` | Foreground fill, shared row pairs and the first combined background batch | 3 | 36/36 | 1/2 | [3](../native-code/x2/x2-shared-00b347.md#open-questions) |
| [`00:9EEE`](../native-code/x2/x2-shared-009eee.md) | `001EEE` | Common palette calls and two serialized resource tasks | 2 | 22/22 | 2/2 | [3](../native-code/x2/x2-shared-009eee.md#open-questions) |
| [`00:9F33`](../native-code/x2/x2-event-dispatch.md) | `001F33` | Type 2 camera admission, slot dispatch and retirement | 1 | 364/377 | 24/27 | [3](../native-code/x2/x2-event-dispatch.md#open-questions) |
| [`00:9F3E`](../native-code/x2/x2-pause-open.md) | `001F3E` | Pause opening, cursor routing and deferred equipment changes | 0 | 51/565 | 5/59 | [4](../native-code/x2/x2-pause-open.md#open-questions) |
| [`00:A250`](../native-code/x2/x2-shared-00a702.md) | `002250` | An expanding and contracting pair of indirect window pages | 4 | 128/128 | 8/8 | [3](../native-code/x2/x2-shared-00a702.md#open-questions) |
| [`00:A266`](../native-code/x2/x2-shared-00a6ed.md) | `002266` | Preparing two indirect HDMA pages and waiting for role zero | 5 | 108/108 | 7/7 | [3](../native-code/x2/x2-shared-00a6ed.md#open-questions) |
| [`00:A2DC`](../native-code/x2/x2-shared-2ff991.md) | `0022DC` | Stage 05/7 role two uses three position requests before one spatial request | 2 | 66/66 | 4/4 | [3](../native-code/x2/x2-shared-2ff991.md#open-questions) |
| [`00:A3A1`](../native-code/x2/x2-shared-15f95a.md) | `0023A1` | Stage 03/5 HDMA producers and the nine-byte overlap with the command ring | 4 | 63/63 | 2/2 | [3](../native-code/x2/x2-shared-15f95a.md#open-questions) |
| [`00:A3BD`](../native-code/x2/x2-shared-00a409.md) | `0023BD` | Stage 03/5 fixed-color sweep and paired actor requests | 1 | 103/103 | 15/15 | [3](../native-code/x2/x2-shared-00a409.md#open-questions) |
| [`00:A556`](../native-code/x2/x2-shared-00a58e.md) | `002556` | Stage seven point four resumes into a second display setup | 5 | 77/77 | 3/3 | [3](../native-code/x2/x2-shared-00a58e.md#open-questions) |
| [`00:A652`](../native-code/x2/x2-shared-00a652.md) | `002652` | A scene checks three launch counts before it visits six fixed records | 7 | 79/79 | 9/9 | [3](../native-code/x2/x2-shared-00a652.md#open-questions) |
| [`00:A7C6`](../native-code/x2/x2-shared-00a8e8.md) | `0027C6` | Sixteen brightness writes precede a fixed color from the saved stage | 2 | 61/61 | 1/1 | [3](../native-code/x2/x2-shared-00a8e8.md#open-questions) |
| [`00:A7CF`](../native-code/x2/x2-shared-00abcc.md) | `0027CF` | One scheduler suspension inside the optional intermediate sequence | 1 | 44/44 | 1/1 | [3](../native-code/x2/x2-shared-00abcc.md#open-questions) |
| [`00:A825`](../native-code/x2/x2-shared-00a825.md) | `002825` | Optional weapon sequence waits for the last stage table and uses resource A1 | 2 | 42/42 | 1/1 | [3](../native-code/x2/x2-shared-00a825.md#open-questions) |
| [`00:A854`](../native-code/x2/x2-shared-00acff.md) | `002854` | Optional weapon sequence, stage substitution and two attempts | 3 | 215/215 | 13/13 | [3](../native-code/x2/x2-shared-00acff.md#open-questions) |
| [`00:A896`](../native-code/x2/x2-shared-00a896.md) | `002896` | The optional weapon scene emits armor records in native bit order | 2 | 64/64 | 2/2 | [3](../native-code/x2/x2-shared-00a896.md#open-questions) |
| [`00:A963`](../native-code/x2/x2-shared-00a985.md) | `002963` | Last inward window step, two palette rows and fixed-color descent | 1 | 71/71 | 4/4 | [3](../native-code/x2/x2-shared-00a985.md#open-questions) |
| [`00:AA0D`](../native-code/x2/x2-shared-00aa16.md) | `002A0D` | Two short-lived effects and a thirty-visit wait before the weapon demonstration | 5 | 56/56 | 2/2 | [3](../native-code/x2/x2-shared-00aa16.md#open-questions) |
| [`00:AD38`](../native-code/x2/x2-shared-03eb98.md) | `002D38` | B91. Sole Solar stem and charge through one full height cycle | 61 | 379/379 | 23/23 | [5](../native-code/x2/x2-shared-03eb98.md#open-questions) |
| [`00:AFDE`](../native-code/x2/x2-service-00afde.md) | `002FDE` | Immediate staging list continuation and repeated source offsets | 1 | 49/49 | 1/1 | [2](../native-code/x2/x2-service-00afde.md#open-questions) |
| [`00:B03B`](../native-code/x2/x2-service-00b058.md) | `00303B` | Deferred staging wrapper, selector lifetime and accumulated transfer offset | 3 | 86/86 | 3/3 | [3](../native-code/x2/x2-service-00b058.md#open-questions) |
| [`00:B110`](../native-code/x2/x2-service-00b110.md) | `003110` | Dynamic tile queue, budget stalls and the post-transfer palette call | 2 | 70/70 | 5/5 | [3](../native-code/x2/x2-service-00b110.md#open-questions) |
| [`00:B25E`](../native-code/x2/x2-resource-worker.md) | `00325E` | Staging worker, history copies and scheduling checkpoints | 5 | 118/124 | 9/14 | [4](../native-code/x2/x2-resource-worker.md#open-questions) |
| [`00:BA87`](../native-code/x2/x2-shared-018115.md) | `003A87` | Presentation palette clear and the later replacement transfer | 1 | 22/22 | 1/2 | [2](../native-code/x2/x2-shared-018115.md#open-questions) |
| [`00:BC69`](../native-code/x2/x2-pool-f653-25.md) | `003C69` | Stage Select, eight dynamic type 1 ID $25 markers | 0 | 219/266 | 19/27 | [3](../native-code/x2/x2-pool-f653-25.md#open-questions) |
| [`00:BC69`](../native-code/x2/x2-shared-00bc9c.md) | `003C69` | Stage Select prepares eight lists and initializes three Hunter records | 1 | 83/83 | 2/2 | [2](../native-code/x2/x2-shared-00bc9c.md#open-questions) |
| [`00:BD62`](../native-code/x2/x2-shared-00bd62.md) | `003D62` | Stage Select conditionally appends two base and three independent template groups | 7 | 52/52 | 7/7 | [3](../native-code/x2/x2-shared-00bd62.md#open-questions) |
| [`00:BDDE`](../native-code/x2/x2-shared-00bdfd.md) | `003DDE` | Stage Select raises brightness after the marker call and resets a separate page | 3 | 35/35 | 2/2 | [2](../native-code/x2/x2-shared-00bdfd.md#open-questions) |
| [`00:BF11`](../native-code/x2/x2-shared-2aaf38.md) | `003F11` | Stage Select preview motion, cursor changes and three-part projection | 1 | 309/320 | 18/20 | [4](../native-code/x2/x2-shared-2aaf38.md#open-questions) |
| [`00:C373`](../native-code/x2/x2-service-00d25a.md) | `004373` | Ordered sprite packing, C4 submission and conditional OAM staging | 64 | 321/332 | 18/18 | [6](../native-code/x2/x2-service-00d25a.md#open-questions) |
| [`00:C38F`](../native-code/x2/x2-shared-00c46e.md) | `00438F` | Pause close restores the window, reloads the foreground and waits on three bytes | 1 | 91/91 | 3/3 | [3](../native-code/x2/x2-shared-00c46e.md#open-questions) |
| [`00:C3D2`](../native-code/x2/x2-shared-00cb05.md) | `0043D2` | Saving and restoring a VRAM window through DMA channel zero | 1 | 55/55 | n/a | [3](../native-code/x2/x2-shared-00cb05.md#open-questions) |
| [`00:C446`](../native-code/x2/x2-shared-00c838.md) | `004446` | Direct pause bars, ownership and quarter-cell energy | 1 | 67/67 | 9/9 | [3](../native-code/x2/x2-shared-00c838.md#open-questions) |
| [`00:C449`](../native-code/x2/x2-shared-00c8c8.md) | `004449` | Dynamic weapon labels, icon strides and the separate Exit block | 2 | 76/76 | 3/3 | [3](../native-code/x2/x2-shared-00c8c8.md#open-questions) |
| [`00:C44C`](../native-code/x2/x2-shared-00c9c0.md) | `00444C` | Lives words and the carry inherited from the icon writer | 1 | 32/32 | n/a | [3](../native-code/x2/x2-shared-00c9c0.md#open-questions) |
| [`00:C4EC`](../native-code/x2/x2-shared-00c4ec.md) | `0044EC` | Pause workspace, recovered parts and armor mask order | 0 | 153/432 | 9/29 | [4](../native-code/x2/x2-shared-00c4ec.md#open-questions) |
| [`00:C96C`](../native-code/x2/x2-shared-00c96c.md) | `00496C` | Pause reserve label queue and cursor transitions | 0 | 130/707 | 10/61 | [6](../native-code/x2/x2-shared-00c96c.md#open-questions) |
| [`00:CA79`](../native-code/x2/x2-shared-00ca79.md) | `004A79` | Pause health updates and the shared transfer queue | 0 | 57/337 | 3/31 | [3](../native-code/x2/x2-shared-00ca79.md#open-questions) |
| [`00:CCF8`](../native-code/x2/x2-service-7e2686.md) | `004CF8` | Cx4 command vectors, busy polling and interrupt control in WRAM | 5 | 98/103 | 0/10 | [4](../native-code/x2/x2-service-7e2686.md#open-questions) |
| [`00:CE5B`](../native-code/x2/x2-shared-13f800.md) | `004E5B` | Boot Cx4 diagnostic, second-controller selector and completion gate | 6 | 70/70 | 8/8 | [3](../native-code/x2/x2-shared-13f800.md#open-questions) |
| [`00:CE73`](../native-code/x2/x2-shared-07b3ae.md) | `004E73` | B92. Sole Solar landing, carriage, side slide and underside guard | 61 | 396/396 | 42/42 | [5](../native-code/x2/x2-shared-07b3ae.md#open-questions) |
| [`00:CE8A`](../native-code/x2/x2-actor-tiranos.md) | `004E8A` | Tiranos patrol, timed spawns and projectile ownership | 1 | 700/1.058 | 60/107 | [4](../native-code/x2/x2-actor-tiranos.md#open-questions) |
| [`00:CE9F`](../native-code/x2/x2-actor-blecker.md) | `004E9F` | Blecker side contact and delayed projectile targeting | 1 | 174/396 | 20/42 | [5](../native-code/x2/x2-actor-blecker.md#open-questions) |
| [`00:CEB0`](../native-code/x2/x2-spin-wheel.md) | `004EB0` | Spin Wheel ground probes and the reference height at a ledge | 0 | 384/408 | 39/42 | [4](../native-code/x2/x2-spin-wheel.md#open-questions) |
| [`00:CECA`](../native-code/x2/x2-actor-barite-laser.md) | `004ECA` | Barite Laser mounts, firing delays and beam release | 6 | 604/636 | 43/63 | [10](../native-code/x2/x2-actor-barite-laser.md#open-questions) |
| [`00:CECA`](../native-code/x2/x2-actor-disk-boy08.md) | `004ECA` | Disk Boy 08, shield handoff and the remaining flight budget | 1 | 728/1.287 | 67/118 | [5](../native-code/x2/x2-actor-disk-boy08.md#open-questions) |
| [`00:CECA`](../native-code/x2/x2-actor-pararoid-s38.md) | `004ECA` | Pararoid S-38 magnetic field, chassis jumps and scrap launch | 20 | 749/897 | 52/71 | [4](../native-code/x2/x2-actor-pararoid-s38.md#open-questions) |
| [`00:CECA`](../native-code/x2/x2-pool-fa37-22.md) | `004ECA` | Morph Moth cocoon scrap projectiles, loose launch and returning spin | 0 | 672/908 | 81/106 | [5](../native-code/x2/x2-pool-fa37-22.md#open-questions) |
| [`00:CEE4`](../native-code/x2/x2-actor-jelly-seeker.md) | `004EE4` | Jelly Seeker companion, alternating visibility and death sequence | 0 | 192/537 | 18/46 | [3](../native-code/x2/x2-actor-jelly-seeker.md#open-questions) |
| [`00:CEE4`](../native-code/x2/x2-pool-f653-3c.md) | `004EE4` | Stage 05 floor-block bursts and missed allocations | 0 | 126/201 | 13/19 | [3](../native-code/x2/x2-pool-f653-3c.md#open-questions) |
| [`00:CF2F`](../native-code/x2/x2-service-04b2eb.md) | `004F2F` | Magna Centipede hit response and tail fragment slots | 0 | 247/289 | 21/35 | [4](../native-code/x2/x2-service-04b2eb.md#open-questions) |
| [`00:CF3C`](../native-code/x2/x2-event-04.md) | `004F3C` | Unplaced crossing controller and directional actions | 0 | 82/416 | 8/48 | [4](../native-code/x2/x2-event-04.md#open-questions) |
| [`00:CF3C`](../native-code/x2/x2-event-07.md) | `004F3C` | Opening marker admission and deferred controller allocation | 0 | 231/243 | 12/18 | [3](../native-code/x2/x2-event-07.md#open-questions) |
| [`00:CF3C`](../native-code/x2/x2-event-14.md) | `004F3C` | Unplaced Wire Sponge constructor and enemy pool reset | 0 | 243/282 | 25/30 | [4](../native-code/x2/x2-event-14.md#open-questions) |
| [`00:CFA1`](../native-code/x2/x2-gator-scroll.md) | `004FA1` | Wheel Gator scenery object and horizontal camera shake | 0 | 187/191 | 13/16 | [3](../native-code/x2/x2-gator-scroll.md#open-questions) |
| [`00:CFA1`](../native-code/x2/x2-intro-door.md) | `004FA1` | Intro horizontal hatch, item scheduling and player action handoff | 14 | 181/322 | 22/30 | [3](../native-code/x2/x2-intro-door.md#open-questions) |
| [`00:CFC3`](../native-code/x2/x2-service-00d834.md) | `004FC3` | Camera admission, six slot queues and restored-list displacement | 0 | 183/296 | 18/42 | [3](../native-code/x2/x2-service-00d834.md#open-questions) |
| [`00:CFFD`](../native-code/x2/x2-shared-01d784.md) | `004FFD` | Slidame prior field range changes the lethal ladder visit | 9 | 45/45 | 3/3 | [5](../native-code/x2/x2-shared-01d784.md#open-questions) |
| [`00:D008`](../native-code/x2/x2-actor-rightod.md) | `005008` | Rightod attachment and lightning selection | 0 | 258/623 | 17/78 | [4](../native-code/x2/x2-actor-rightod.md#open-questions) |
| [`00:D018`](../native-code/x2/x2-actor-refleczer.md) | `005018` | Refleczer beam allocation, reflection and trail ownership | 0 | 168/338 | 7/21 | [4](../native-code/x2/x2-actor-refleczer.md#open-questions) |
| [`00:D064`](../native-code/x2/x2-event-05.md) | `005064` | Opening-stage controller batch and slot retry | 0 | 66/114 | 7/11 | [4](../native-code/x2/x2-event-05.md#open-questions) |
| [`00:D0A0`](../native-code/x2/x2-item-tracer.md) | `0050A0` | Item Tracer target scan, camera gate and release | 0 | 164/295 | 18/28 | [4](../native-code/x2/x2-item-tracer.md#open-questions) |
| [`00:D0A5`](../native-code/x2/x2-strike-chain.md) | `0050A5` | Strike Chain extension, pickups and return crossing | 0 | 337/392 | 30/48 | [4](../native-code/x2/x2-strike-chain.md#open-questions) |
| [`00:D104`](../native-code/x2/x2-shared-018623.md) | `005104` | Ordinary Buster separates visibility retirement from two contact exits | 5 | 30/30 | 1/1 | [4](../native-code/x2/x2-shared-018623.md#open-questions) |
| [`00:D1AA`](../native-code/x2/x2-shared-15fa1f.md) | `0051AA` | B61. Morgun projectile position, contact eligibility and final movement | 26 | 169/169 | 19/19 | [4](../native-code/x2/x2-shared-15fa1f.md#open-questions) |
| [`00:D1BA`](../native-code/x2/x2-actor-33.md) | `0051BA` | Raider Killer room lock and scanner-dependent attacks | 17 | 957/1.044 | 74/93 | [9](../native-code/x2/x2-actor-33.md#open-questions) |
| [`00:D1BA`](../native-code/x2/x2-actor-sole-solar.md) | `0051BA` | Sole Solar rider motion, linked slots and attack phases | 126 | 1.002/1.002 | 96/96 | [21](../native-code/x2/x2-actor-sole-solar.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-actor-bar-waying.md) | `0051C1` | Bar Waying linkage, contact and destruction | 0 | 275/701 | 31/68 | [6](../native-code/x2/x2-actor-bar-waying.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-actor-barrier-attacker.md) | `0051C1` | Barrier Attacker patrol, field lock and death requests | 0 | 483/804 | 45/78 | [5](../native-code/x2/x2-actor-barrier-attacker.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-actor-chop-register.md) | `0051C1` | Chop Register state, room limits and projected contacts | 1 | 379/1.071 | 20/72 | [6](../native-code/x2/x2-actor-chop-register.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-actor-croaker-hopper.md) | `0051C1` | Croaker Hopper body, companion handoff and volley slots | 131 | 1.118/1.164 | 102/117 | [22](../native-code/x2/x2-actor-croaker-hopper.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-actor-gas-pipe.md) | `0051C1` | Gas Pipe ignition and first-overlap priority | 1 | 512/534 | 48/51 | [4](../native-code/x2/x2-actor-gas-pipe.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-actor-tubamail-s.md) | `0051C1` | Tubamail S release, slot accounting and child retirement | 0 | 238/614 | 11/54 | [5](../native-code/x2/x2-actor-tubamail-s.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-actor-weather-seed.md) | `0051C1` | WeatherSeed release, failed hatches and debris allocation | 0 | 332/362 | 16/31 | [4](../native-code/x2/x2-actor-weather-seed.md#open-questions) |
| [`00:D1C1`](../native-code/x2/x2-crystal-snail.md) | `0051C1` | Crystal Snail shell recovery, kick dispatch and time gates | 1 | 492/504 | 44/52 | [4](../native-code/x2/x2-crystal-snail.md#open-questions) |
| [`00:D1C7`](../native-code/x2/x2-actor-pararoid-v1.md) | `0051C7` | Pararoid V-1 flight carry and lethal drop selection | 0 | 102/340 | 7/28 | [4](../native-code/x2/x2-actor-pararoid-v1.md#open-questions) |
| [`00:D1C7`](../native-code/x2/x2-fortress-boss.md) | `0051C7` | Roaming X-Hunter selection, child allocation and shared room setup | 1 | 268/280 | 14/15 | [3](../native-code/x2/x2-fortress-boss.md#open-questions) |
| [`00:D1C9`](../native-code/x2/x2-wire-sponge.md) | `0051C9` | Wire Sponge attack choices and storm timing | 1 | 126/367 | 5/33 | [4](../native-code/x2/x2-wire-sponge.md#open-questions) |
| [`00:D211`](../native-code/x2/x2-actor-fishern.md) | `005211` | Fishern tracking overlap and timed child spawning | 0 | 417/797 | 33/76 | [3](../native-code/x2/x2-actor-fishern.md#open-questions) |
| [`00:D211`](../native-code/x2/x2-actor-rideroid-g.md) | `005211` | Rideroid G armor arbitration and mounted recoil | 0 | 326/450 | 28/52 | [3](../native-code/x2/x2-actor-rideroid-g.md#open-questions) |
| [`00:D211`](../native-code/x2/x2-shared-02b982.md) | `005211` | B61. Morgun at six stage 04 markers and the two vents | 44 | 320/320 | 27/28 | [4](../native-code/x2/x2-shared-02b982.md#open-questions) |
| [`00:D21B`](../native-code/x2/x2-actor-installer.md) | `00521B` | Installer terrain patches, breakable receivers and destruction slots | 0 | 164/454 | 13/44 | [3](../native-code/x2/x2-actor-installer.md#open-questions) |
| [`00:D21B`](../native-code/x2/x2-actor-mecha-arm.md) | `00521B` | Mecha Arm chain construction, target priority and reverse teardown | 0 | 568/657 | 45/69 | [3](../native-code/x2/x2-actor-mecha-arm.md#open-questions) |
| [`00:D21B`](../native-code/x2/x2-actor-morgun.md) | `00521B` | Morgun movement, shot slots and flame contact | 0 | 581/581 | 60/61 | [4](../native-code/x2/x2-actor-morgun.md#open-questions) |
| [`00:D221`](../native-code/x2/x2-actor-3d.md) | `005221` | Stage 05 scanner chain and capture count | 5 | 601/601 | 55/61 | [6](../native-code/x2/x2-actor-3d.md#open-questions) |
| [`00:D221`](../native-code/x2/x2-actor-53.md) | `005221` | Magna Quartz admission, damage and linked actor | 0 | 94/647 | 4/45 | [4](../native-code/x2/x2-actor-53.md#open-questions) |
| [`00:D221`](../native-code/x2/x2-actor-garakuta-robot.md) | `005221` | Garakuta Robot repair links and terminal weapon-energy drops | 0 | 124/586 | 10/51 | [4](../native-code/x2/x2-actor-garakuta-robot.md#open-questions) |
| [`00:D221`](../native-code/x2/x2-actor-hanged-reploid.md) | `005221` | Hanged Reploid defeat, drops and fragment scheduling | 1 | 382/457 | 24/34 | [3](../native-code/x2/x2-actor-hanged-reploid.md#open-questions) |
| [`00:D221`](../native-code/x2/x2-actor-sky-farmer.md) | `005221` | Sky Farmer rotor damage and falling body | 0 | 322/404 | 12/40 | [4](../native-code/x2/x2-actor-sky-farmer.md#open-questions) |
| [`00:D225`](../native-code/x2/x2-shared-01cb41.md) | `005225` | Overdrive Rocket activation, boarding, flight and current-contact carry | 12 | 161/161 | 15/15 | [7](../native-code/x2/x2-shared-01cb41.md#open-questions) |
| [`00:D4A7`](../native-code/x2/x2-shared-00d4bb.md) | `0054A7` | Player health records, capacity clamp and shared reservation | 8 | 144/144 | 7/7 | [3](../native-code/x2/x2-shared-00d4bb.md#open-questions) |
| [`00:D5D1`](../native-code/x2/x2-shared-00d5e3.md) | `0055D1` | Packed weapon meter, icon sharing and zero-selection behavior | 5 | 137/137 | 8/8 | [3](../native-code/x2/x2-shared-00d5e3.md#open-questions) |
| [`00:D6E4`](../native-code/x2/x2-shared-00d7e6.md) | `0056E4` | Tracked health updates, partial segments and the common return | 2 | 147/147 | 8/8 | [3](../native-code/x2/x2-shared-00d7e6.md#open-questions) |
| [`00:D813`](../native-code/x2/x2-event-13.md) | `005813` | One-time eligibility check and camera lock past the event X | 0 | 62/93 | 5/10 | [3](../native-code/x2/x2-event-13.md#open-questions) |
| [`00:D813`](../native-code/x2/x2-pool-fa37-2e.md) | `005813` | Projectile $2E, five selector paths and the type 3 $68 replacement | 0 | 673/807 | 38/54 | [3](../native-code/x2/x2-pool-fa37-2e.md#open-questions) |
| [`00:D859`](../native-code/x2/x2-pool-f653-0d.md) | `005859` | Cannon Driver heavy firing smoke in the $1818 pool | 0 | 343/346 | 25/29 | [4](../native-code/x2/x2-pool-f653-0d.md#open-questions) |
| [`00:D859`](../native-code/x2/x2-pool-f90d-04.md) | `005859` | Shoryuken weapon $04 and independently scheduled trail $09 | 0 | 551/694 | 58/79 | [5](../native-code/x2/x2-pool-f90d-04.md#open-questions) |
| [`00:D859`](../native-code/x2/x2-pool-fa37-25.md) | `005859` | Serges floor hazard and five-position reservation mask | 0 | 669/855 | 58/78 | [5](../native-code/x2/x2-pool-fa37-25.md#open-questions) |
| [`00:D919`](../native-code/x2/x2-service-00d98d.md) | `005919` | Six acceleration variants share signed two-axis displacement | 1 | 174/250 | 9/18 | [3](../native-code/x2/x2-service-00d98d.md#open-questions) |
| [`00:DA22`](../native-code/x2/x2-actor-52.md) | `005A22` | Ostrich wall conversion, map changes and ramp contact | 0 | 225/398 | 16/33 | [4](../native-code/x2/x2-actor-52.md#open-questions) |
| [`00:DA97`](../native-code/x2/x2-actor-5d.md) | `005A97` | Agile Flyer attack launch and companion synchronization | 0 | 122/589 | 13/53 | [4](../native-code/x2/x2-actor-5d.md#open-questions) |
| [`00:DACB`](../native-code/x2/x2-event-1b.md) | `005ACB` | One-shot map commands and display boundaries | 0 | 488/570 | 19/29 | [6](../native-code/x2/x2-event-1b.md#open-questions) |
| [`00:DAFF`](../native-code/x2/x2-buster-storage.md) | `005AFF` | Arm upgrade, independent Buster stocks and release routing | 7 | 386/410 | 46/74 | [6](../native-code/x2/x2-buster-storage.md#open-questions) |
| [`00:DB8B`](../native-code/x2/x2-event-0c.md) | `005B8B` | Wire Sponge background transitions and re-entry | 0 | 411/433 | 35/44 | [5](../native-code/x2/x2-event-0c.md#open-questions) |
| [`00:DB94`](../native-code/x2/x2-actor-59.md) | `005B94` | Agile Flyer and its two linked side actors | 4 | 438/1.214 | 19/105 | [7](../native-code/x2/x2-actor-59.md#open-questions) |
| [`00:DB94`](../native-code/x2/x2-additional-checkpoints-12.md) | `005B94` | Stage 12 transport pads and rematch checkpoints | 5 | 561/574 | 42/46 | [3](../native-code/x2/x2-additional-checkpoints-12.md#open-questions) |
| [`00:DD41`](../native-code/x2/x2-event-00.md) | `005D41` | Camera region selection, ordered limit writes and retirement | 0 | 208/215 | 16/20 | [3](../native-code/x2/x2-event-00.md#open-questions) |
| [`00:DDE0`](../native-code/x2/x2-camera-scroll.md) | `005DE0` | Camera follow, edge clamps and delayed lock changes | 1 | 294/301 | 39/45 | [3](../native-code/x2/x2-camera-scroll.md#open-questions) |
| [`00:DE00`](../native-code/x2/x2-shared-00b3a9.md) | `005E00` | Eight-pixel refresh gates and wrapped strip selection for both layers | 3 | 98/98 | 6/6 | [3](../native-code/x2/x2-shared-00b3a9.md#open-questions) |
| [`00:DEF0`](../native-code/x2/x2-shared-00df1b.md) | `005EF0` | First background dispatch defers half tracking | 1 | 7/7 | n/a | [2](../native-code/x2/x2-shared-00df1b.md#open-questions) |
| [`00:DEF0`](../native-code/x2/x2-shared-00e05f.md) | `005EF0` | Secondary mode eight uploads sixteen saved rows while maintaining a live camera | 7 | 49/49 | 1/1 | [3](../native-code/x2/x2-shared-00e05f.md#open-questions) |
| [`00:E04F`](../native-code/x2/x2-shared-00b441.md) | `00604F` | Building row and column transfers for the large inline queue | 6 | 349/349 | 5/5 | [3](../native-code/x2/x2-shared-00b441.md#open-questions) |
| [`00:E0CF`](../native-code/x2/x2-shared-08dbdf.md) | `0060CF` | Camera lower-bound damage and the shared hurt entry | 1 | 28/28 | 3/3 | [3](../native-code/x2/x2-shared-08dbdf.md#open-questions) |
| [`00:E389`](../native-code/x2/x2-shared-00e4d5.md) | `006389` | Playback equipment header and two bank-relative clears | 1 | 68/68 | 1/1 | [3](../native-code/x2/x2-shared-00e4d5.md#open-questions) |
| [`00:E550`](../native-code/x2/x2-shared-01adea.md) | `006550` | Slidame pinch after a fresh ground Jump | 13 | 111/111 | 13/15 | [4](../native-code/x2/x2-shared-01adea.md#open-questions) |
| [`00:EA07`](../native-code/x2/x2-shared-00ea07.md) | `006A07` | Dialogue task registration, ten request sites and thirteen command handlers | 0 | 538/763 | 33/60 | [3](../native-code/x2/x2-shared-00ea07.md#open-questions) |
| [`00:EA46`](../native-code/x2/x2-shared-00ea50.md) | `006A46` | Options initialization separates title templates, assignments and the last setting | 1 | 42/42 | 2/2 | [2](../native-code/x2/x2-shared-00ea50.md#open-questions) |
| [`00:EAB8`](../native-code/x2/x2-shared-00eac0.md) | `006AB8` | Options moves the cursor before consuming a row action | 1 | 60/60 | 10/10 | [3](../native-code/x2/x2-shared-00eac0.md#open-questions) |
| [`00:EB54`](../native-code/x2/x2-shared-00ebf7.md) | `006B54` | Unchanged cursor redraws assigned controls but the final row can simply wait | 2 | 15/15 | 2/2 | [2](../native-code/x2/x2-shared-00ebf7.md#open-questions) |
| [`00:EC69`](../native-code/x2/x2-shared-00ec69.md) | `006C69` | Options binding labels select the highest set bit or a ninth fallback | 2 | 83/83 | 2/2 | [3](../native-code/x2/x2-shared-00ec69.md#open-questions) |
| [`00:ED33`](../native-code/x2/x2-shared-00ed33.md) | `006D33` | Options repeat requires shared direction bits and reverses tie priority | 1 | 33/33 | 4/4 | [3](../native-code/x2/x2-shared-00ed33.md#open-questions) |
| [`00:ED85`](../native-code/x2/x2-shared-00ed85.md) | `006D85` | Four cursor positions insert six scheduler waits before label publication | 1 | 34/34 | 5/5 | [2](../native-code/x2/x2-shared-00ed85.md#open-questions) |
| [`00:EDCB`](../native-code/x2/x2-shared-00edd8.md) | `006DCB` | Title grid dispatch separates active presentation from the last yield | 3 | 66/66 | 2/2 | [3](../native-code/x2/x2-shared-00edd8.md#open-questions) |
| [`00:EE81`](../native-code/x2/x2-shared-00ee81.md) | `006E81` | Grid navigation tests the unwrapped row before allowing a horizontal step | 6 | 55/55 | 9/9 | [3](../native-code/x2/x2-shared-00ee81.md#open-questions) |
| [`00:F013`](../native-code/x2/x2-shared-00f013.md) | `007013` | Stage-end display inputs and sixteen presentation cells | 1 | 240/240 | 30/30 | [3](../native-code/x2/x2-shared-00f013.md#open-questions) |
| [`00:F418`](../native-code/x2/x2-shared-00f418.md) | `007418` | Sixteen stage-end display slots and the shared selector override | 1 | 74/74 | 4/4 | [3](../native-code/x2/x2-shared-00f418.md#open-questions) |
| [`00:F4A4`](../native-code/x2/x2-shared-00f4a4.md) | `0074A4` | Fixed stage-end palette controls outside the placement set | 2 | 71/71 | 5/5 | [3](../native-code/x2/x2-shared-00f4a4.md#open-questions) |
| [`00:F4F5`](../native-code/x2/x2-shared-00f4f5.md) | `0074F5` | The title-grid feedback record changes pose and position | 1 | 38/38 | 3/3 | [3](../native-code/x2/x2-shared-00f4f5.md#open-questions) |
| [`00:FD08`](../native-code/x2/x2-actor-beetron.md) | `007D08` | Beetron linked encounter and terrain exits | 11 | 1.026/1.037 | 76/89 | [7](../native-code/x2/x2-actor-beetron.md#open-questions) |
| [`00:FD72`](../native-code/x2/x2-flame-stag.md) | `007D72` | Flame Stag combat dispatch, forced choices and recoil | 1 | 213/299 | 17/30 | [4](../native-code/x2/x2-flame-stag.md#open-questions) |

## Banco 01

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`01:8139`](../native-code/x2/x2-shared-018139.md) | `008139` | Stage presentation countdown and three fixed-color shadow writes | 0 | 233/659 | 16/41 | [4](../native-code/x2/x2-shared-018139.md#open-questions) |
| [`01:8256`](../native-code/x2/x2-shared-018256.md) | `008256` | The title-grid cursor advances even when feedback hides its submission | 1 | 83/83 | 7/7 | [3](../native-code/x2/x2-shared-018256.md#open-questions) |
| [`01:8658`](../native-code/x2/x2-shared-01865d.md) | `008658` | Semi-charged Buster retains its preparation hitbox for the transition update | 6 | 112/112 | 6/6 | [4](../native-code/x2/x2-shared-01865d.md#open-questions) |
| [`01:8AC7`](../native-code/x2/x2-shared-018b09.md) | `008AC7` | Full-charge launch still runs the camera test before the first movement | 5 | 98/98 | 5/5 | [3](../native-code/x2/x2-shared-018b09.md#open-questions) |
| [`01:8D1C`](../native-code/x2/x2-shared-018dbc.md) | `008D1C` | Crystal Hunter applies gravity before limiting only the velocity high byte | 1 | 60/60 | 5/5 | [3](../native-code/x2/x2-shared-018dbc.md#open-questions) |
| [`01:8ED2`](../native-code/x2/x2-service-08d865.md) | `008ED2` | Inclusive receiver and candidate hitbox overlap | 5 | 149/160 | 19/22 | [4](../native-code/x2/x2-service-08d865.md#open-questions) |
| [`01:9816`](../native-code/x2/x2-service-019bcf.md) | `009816` | Strike Chain facing, gun alignment and release | 0 | 213/242 | 7/38 | [5](../native-code/x2/x2-service-019bcf.md#open-questions) |
| [`01:9816`](../native-code/x2/x2-shared-019858.md) | `009816` | Ordinary Strike Chain creates a five-pixel hook and changes the scheduler gate | 3 | 42/42 | 1/1 | [3](../native-code/x2/x2-shared-019858.md#open-questions) |
| [`01:9897`](../native-code/x2/x2-service-019abf.md) | `009897` | Strike Chain rope coordinates and link lifetime | 0 | 192/195 | 12/15 | [4](../native-code/x2/x2-service-019abf.md#open-questions) |
| [`01:A01A`](../native-code/x2/x2-bubble-splash-orbit.md) | `00A01A` | Bubble Splash orbit, visibility and receiver contacts | 0 | 88/120 | 9/13 | [2](../native-code/x2/x2-bubble-splash-orbit.md#open-questions) |
| [`01:A6A4`](../native-code/x2/x2-shared-01a6de.md) | `00A6A4` | Charged Strike Chain initializes an eight-pixel hook and a distinct refund path | 3 | 39/39 | 1/1 | [3](../native-code/x2/x2-shared-01a6de.md#open-questions) |
| [`01:A73F`](../native-code/x2/x2-shared-01a874.md) | `00A73F` | Strike Chain restores the phase after dispatch and only offset six requests a drop | 6 | 43/43 | 2/2 | [5](../native-code/x2/x2-shared-01a874.md#open-questions) |
| [`01:AD40`](../native-code/x2/x2-actor-slidame.md) | `00AD40` | Slidame body ownership and the two attachment paths | 52 | 1.182/1.191 | 101/113 | [16](../native-code/x2/x2-actor-slidame.md#open-questions) |
| [`01:B85E`](../native-code/x2/x2-shared-08cd4d.md) | `00B85E` | Pararoid R5 contact-only terrain entry and stationary bypass | 1 | 33/33 | 3/3 | [3](../native-code/x2/x2-shared-08cd4d.md#open-questions) |
| [`01:B8E2`](../native-code/x2/x2-shared-01c745.md) | `00B8E2` | Pararoid marker-gated ascent, landing direction and animation clocks | 7 | 107/107 | 14/14 | [4](../native-code/x2/x2-shared-01c745.md#open-questions) |
| [`01:BE21`](../native-code/x2/x2-shared-01c2f6.md) | `00BE21` | Hanged Reploid gravity uses the raw field parameter | 1 | 46/46 | 3/3 | [3](../native-code/x2/x2-shared-01c2f6.md#open-questions) |
| [`01:BF3C`](../native-code/x2/x2-shared-01bf9b.md) | `00BF3C` | Hanged Reploid release, three-hop sequence and marker-gated dwell | 6 | 122/122 | 10/10 | [3](../native-code/x2/x2-shared-01bf9b.md#open-questions) |
| [`01:C0EE`](../native-code/x2/x2-shared-01c192.md) | `00C0EE` | Hanged Reploid surviving head, weapon priority, body burst and fall | 5 | 71/71 | 6/6 | [4](../native-code/x2/x2-shared-01c192.md#open-questions) |
| [`01:C31A`](../native-code/x2/x2-shared-01c350.md) | `00C31A` | Pararoid S-38 defeat pose, clock parity and terminal queue exclusion | 15 | 76/76 | 9/9 | [5](../native-code/x2/x2-shared-01c350.md#open-questions) |
| [`01:C475`](../native-code/x2/x2-shared-01c7ef.md) | `00C475` | Pararoid S-38 airborne body kill and final queue lifetime | 16 | 113/113 | 11/11 | [6](../native-code/x2/x2-shared-01c7ef.md#open-questions) |
| [`01:C475`](../native-code/x2/x2-shared-01c918.md) | `00C475` | Pararoid body reacquires its own hitbox and saved HP on action $0E | 2 | 24/24 | n/a | [3](../native-code/x2/x2-shared-01c918.md#open-questions) |
| [`01:C48F`](../native-code/x2/x2-shared-01c48f.md) | `00C48F` | Detached Pararoid script selection, jump launch and wait | 10 | 108/108 | 5/5 | [4](../native-code/x2/x2-shared-01c48f.md#open-questions) |
| [`01:C55B`](../native-code/x2/x2-shared-01c55b.md) | `00C55B` | Pararoid exit flight, two range checks and retry timing | 6 | 90/90 | 7/7 | [3](../native-code/x2/x2-shared-01c55b.md#open-questions) |
| [`01:C5F2`](../native-code/x2/x2-shared-01c9d9.md) | `00C5F2` | Pararoid S-38 exit debris and the descent delay draw | 7 | 66/66 | 2/2 | [2](../native-code/x2/x2-shared-01c9d9.md#open-questions) |
| [`01:C666`](../native-code/x2/x2-shared-01c666.md) | `00C666` | Pararoid S-38 chassis attachment and delayed pose selection | 10 | 79/79 | 3/3 | [3](../native-code/x2/x2-shared-01c666.md#open-questions) |
| [`01:C666`](../native-code/x2/x2-shared-01c6d9.md) | `00C666` | Pararoid S-38 one-update reflection during dismantling and the free-body hit | 14 | 86/86 | 6/6 | [5](../native-code/x2/x2-shared-01c6d9.md#open-questions) |
| [`01:C823`](../native-code/x2/x2-shared-01c8b7.md) | `00C823` | Pararoid S-38 pulse gates, transformation, flight and off-center landing | 7 | 94/94 | 6/6 | [4](../native-code/x2/x2-shared-01c8b7.md#open-questions) |
| [`01:C86A`](../native-code/x2/x2-shared-01c87a.md) | `00C86A` | Pararoid S-38 central tube change before the first flight | 16 | 140/140 | 8/9 | [6](../native-code/x2/x2-shared-01c87a.md#open-questions) |
| [`01:C8B1`](../native-code/x2/x2-shared-01ca3a.md) | `00C8B1` | Pararoid S-38 component cleanup and 16-word staging call | 2 | 46/46 | 5/5 | [2](../native-code/x2/x2-shared-01ca3a.md#open-questions) |
| [`01:C981`](../native-code/x2/x2-shared-01c9b1.md) | `00C981` | Pararoid S-38 final item, bounds release and 180-visit defeat clock | 4 | 22/22 | 1/1 | [3](../native-code/x2/x2-shared-01c9b1.md#open-questions) |
| [`01:CC30`](../native-code/x2/x2-shared-01cc61.md) | `00CC30` | Overdrive Rocket white transition, masked explosions and arena transfer | 8 | 99/99 | 4/4 | [3](../native-code/x2/x2-shared-01cc61.md#open-questions) |
| [`01:CC61`](../native-code/x2/x2-shared-01cc88.md) | `00CC61` | Ostrich transfer and restart load the same base before selector two | 79 | 177/177 | 6/6 | [2](../native-code/x2/x2-shared-01cc88.md#open-questions) |
| [`01:D1AC`](../native-code/x2/x2-shared-01d205.md) | `00D1AC` | Two recovery items, launch, post-motion clamp and animation on a miss | 10 | 98/98 | 14/14 | [4](../native-code/x2/x2-shared-01d205.md#open-questions) |
| [`01:D3ED`](../native-code/x2/x2-shared-01d3ed.md) | `00D3ED` | Pickup contact boxes before and after Strike Chain attachment | 0 | 513/568 | 59/75 | [3](../native-code/x2/x2-shared-01d3ed.md#open-questions) |
| [`01:DA9E`](../native-code/x2/x2-shared-01dc7e.md) | `00DA9E` | Sub-tank descriptor selected after every outer phase | 1 | 51/51 | 3/3 | [3](../native-code/x2/x2-shared-01dc7e.md#open-questions) |
| [`01:DA9E`](../native-code/x2/x2-sub-tanks.md) | `00DA9E` | Sub-tank ownership, full-HP drops and pause transfer | 13 | 142/410 | 12/52 | [4](../native-code/x2/x2-sub-tanks.md#open-questions) |
| [`01:E0A6`](../native-code/x2/x2-shared-08dcb1.md) | `00E0A6` | Door action override, save slot and competing release requests | 3 | 29/29 | 2/2 | [3](../native-code/x2/x2-shared-08dcb1.md#open-questions) |
| [`01:E32F`](../native-code/x2/x2-shared-01e32f.md) | `00E32F` | Wheel Gator room initialization between Cx4 clearing and command publication | 1 | 5/5 | 1/1 | [3](../native-code/x2/x2-shared-01e32f.md#open-questions) |

## Banco 02

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`02:A0A0`](../native-code/x2/x2-shared-02a305.md) | `0120A0` | Vehicle grade changes adjust the pose base before release | 1 | 36/36 | 4/4 | [3](../native-code/x2/x2-shared-02a305.md#open-questions) |
| [`02:A0B1`](../native-code/x2/x2-shared-02a0b1.md) | `0120B1` | Ride Chaser post-action terrain pass, rider synchronization and blink gates | 10 | 84/84 | 10/10 | [3](../native-code/x2/x2-shared-02a0b1.md#open-questions) |
| [`02:A13F`](../native-code/x2/x2-shared-02a4ca.md) | `01213F` | Five drive classes and the asymmetric speed limit on descents | 1 | 172/181 | 21/23 | [3](../native-code/x2/x2-shared-02a4ca.md#open-questions) |
| [`02:A16B`](../native-code/x2/x2-shared-02a82b.md) | `01216B` | Vehicle and Road Rider phase-gated effects follow the owner’s integer displacement | 1 | 57/65 | 2/5 | [3](../native-code/x2/x2-shared-02a82b.md#open-questions) |
| [`02:A179`](../native-code/x2/x2-shared-02a5e3.md) | `012179` | Vehicle reverse input, turn admission and same-call overrides | 1 | 88/88 | 9/9 | [3](../native-code/x2/x2-shared-02a5e3.md#open-questions) |
| [`02:A1A4`](../native-code/x2/x2-shared-02a1a4.md) | `0121A4` | Ride Chaser ascent, landing lag and direction-sensitive turn braking | 4 | 36/36 | 6/6 | [4](../native-code/x2/x2-shared-02a1a4.md#open-questions) |
| [`02:A26A`](../native-code/x2/x2-shared-02a6b2.md) | `01226A` | Vehicle and Road Rider debris batches, slot exhaustion and random consumption | 1 | 87/106 | 7/11 | [4](../native-code/x2/x2-shared-02a6b2.md#open-questions) |
| [`02:A986`](../native-code/x2/x2-shared-02aa45.md) | `012986` | Road Rider correction when the player is on the opposite side | 1 | 23/23 | 4/4 | [2](../native-code/x2/x2-shared-02aa45.md#open-questions) |
| [`02:A989`](../native-code/x2/x2-shared-02aa17.md) | `012989` | Road Rider grade changes reload a fixed body selector | 1 | 12/12 | 2/2 | [2](../native-code/x2/x2-shared-02aa17.md#open-questions) |
| [`02:A98C`](../native-code/x2/x2-shared-02a381.md) | `01298C` | Road Rider and vehicle crest launch before ground integration | 1 | 69/72 | 7/7 | [3](../native-code/x2/x2-shared-02a381.md#open-questions) |
| [`02:B5F7`](../native-code/x2/x2-shared-02b5f7.md) | `0135F7` | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target | 7 | 175/175 | 17/17 | [4](../native-code/x2/x2-shared-02b5f7.md#open-questions) |
| [`02:B793`](../native-code/x2/x2-shared-02b7a4.md) | `013793` | Opening actor $13 terrain impact, ten fragment reservations and retirement | 5 | 60/60 | 5/5 | [3](../native-code/x2/x2-shared-02b7a4.md#open-questions) |
| [`02:B982`](../native-code/x2/x2-shared-02b98e.md) | `013982` | B61. Morgun body and weapon edges before tail publication | 25 | 201/201 | 27/28 | [4](../native-code/x2/x2-shared-02b98e.md#open-questions) |
| [`02:B9FC`](../native-code/x2/x2-shared-02bb7d.md) | `0139FC` | B61. Morgun firing path, two near releases and the third slot | 44 | 215/215 | 23/23 | [4](../native-code/x2/x2-shared-02bb7d.md#open-questions) |
| [`02:BC85`](../native-code/x2/x2-shared-02cb81.md) | `013C85` | B61. Two gas pipes, the published tail and the first overlapping actor | 37 | 228/228 | 25/27 | [4](../native-code/x2/x2-shared-02cb81.md#open-questions) |
| [`02:C1F6`](../native-code/x2/x2-shared-02c289.md) | `0141F6` | Rightod hunting timer, direction words and weather transitions | 8 | 173/173 | 14/14 | [4](../native-code/x2/x2-shared-02c289.md#open-questions) |
| [`02:D4B4`](../native-code/x2/x2-shared-04cb8e.md) | `0154B4` | Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000 | 27 | 280/293 | 12/12 | [5](../native-code/x2/x2-shared-04cb8e.md#open-questions) |
| [`02:DC17`](../native-code/x2/x2-shared-02dcde.md) | `015C17` | B74. Detached-shell fractions, facing, ground contacts and final submission | 67 | 261/261 | 19/23 | [4](../native-code/x2/x2-shared-02dcde.md#open-questions) |
| [`02:E7B4`](../native-code/x2/x2-shared-02e7b4.md) | `0167B4` | Dialogue request $02:E7B4, small actor $2A and caller completion signals | 6 | 850/913 | 53/67 | [4](../native-code/x2/x2-shared-02e7b4.md#open-questions) |

## Banco 03

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`03:8070`](../native-code/x2/x2-shared-038ab1.md) | `018070` | Rabbit Ride Armor source retention rectangle | 1 | 20/20 | 2/2 | [2](../native-code/x2/x2-shared-038ab1.md#open-questions) |
| [`03:807A`](../native-code/x2/x2-shared-03807a.md) | `01807A` | Rabbit Ride Armor active loop, hit response and delayed bounds | 4 | 165/165 | 20/20 | [3](../native-code/x2/x2-shared-03807a.md#open-questions) |
| [`03:8128`](../native-code/x2/x2-shared-038128.md) | `018128` | Rabbit Ride Armor boarding, exit, free fall and finite hover | 7 | 321/321 | 43/43 | [3](../native-code/x2/x2-shared-038128.md#open-questions) |
| [`03:818F`](../native-code/x2/x2-shared-03818f.md) | `01818F` | Rabbit Ride Armor walking, jump priority and ordinary armor strikes | 4 | 248/248 | 43/43 | [3](../native-code/x2/x2-shared-03818f.md#open-questions) |
| [`03:88A2`](../native-code/x2/x2-shared-0383c9.md) | `0188A2` | Rabbit Ride Armor dash arbitration, continuation and dash punch | 5 | 219/219 | 47/47 | [3](../native-code/x2/x2-shared-0383c9.md#open-questions) |
| [`03:899A`](../native-code/x2/x2-shared-03899a.md) | `01899A` | Rabbit Ride Armor terminal flashes, forced ejection and retirement | 4 | 59/59 | 7/7 | [3](../native-code/x2/x2-shared-03899a.md#open-questions) |
| [`03:89E1`](../native-code/x2/x2-shared-038b7c.md) | `0189E1` | Alternating eight-effect tail and preserved slot links | 1 | 40/40 | 2/2 | [3](../native-code/x2/x2-shared-038b7c.md#open-questions) |
| [`03:8C98`](../native-code/x2/x2-shared-038634.md) | `018C98` | Rabbit Ride Armor charge latch and the two charged release routes | 4 | 134/134 | 22/22 | [3](../native-code/x2/x2-shared-038634.md#open-questions) |
| [`03:909E`](../native-code/x2/x2-shared-03909e.md) | `01909E` | Cannon Driver opening smoke, allocation order and retained fractions | 4 | 543/547 | 29/33 | [3](../native-code/x2/x2-shared-03909e.md#open-questions) |
| [`03:9119`](../native-code/x2/x2-shared-039671.md) | `019119` | Searchlight C4 edge requests and alternating HDMA buffers | 11 | 174/174 | 7/7 | [3](../native-code/x2/x2-shared-039671.md#open-questions) |
| [`03:913D`](../native-code/x2/x2-shared-03963f.md) | `01913D` | Searchlight shutdown, mask restoration and inactive refresh | 1 | 47/47 | n/a | [3](../native-code/x2/x2-shared-03963f.md#open-questions) |
| [`03:9169`](../native-code/x2/x2-shared-0391b2.md) | `019169` | Sea Canthller searchlight dispatch, exclusion boxes and rearming | 7 | 106/106 | 21/21 | [3](../native-code/x2/x2-shared-0391b2.md#open-questions) |
| [`03:924F`](../native-code/x2/x2-shared-03924f.md) | `01924F` | Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs | 5 | 103/103 | 11/11 | [3](../native-code/x2/x2-shared-03924f.md#open-questions) |
| [`03:9331`](../native-code/x2/x2-shared-039331.md) | `019331` | Sea Canthller narrow hit, second reversal and body release | 3 | 49/49 | 7/7 | [3](../native-code/x2/x2-shared-039331.md#open-questions) |
| [`03:984B`](../native-code/x2/x2-shared-0398e9.md) | `01984B` | Rideroid G approach, competing claims and the last boarding step | 6 | 69/69 | 9/9 | [3](../native-code/x2/x2-shared-0398e9.md#open-questions) |
| [`03:984B`](../native-code/x2/x2-shared-039a1c.md) | `01984B` | Rideroid G walk priorities and simultaneous shot and wall | 4 | 89/89 | 13/13 | [3](../native-code/x2/x2-shared-039a1c.md#open-questions) |
| [`03:984B`](../native-code/x2/x2-shared-039ac1.md) | `01984B` | Rideroid G jump, air punch continuation and landing requests | 6 | 113/113 | 16/16 | [3](../native-code/x2/x2-shared-039ac1.md#open-questions) |
| [`03:984B`](../native-code/x2/x2-shared-039b20.md) | `01984B` | Rideroid G dash, shared punch deadline and braking | 3 | 80/80 | 12/12 | [3](../native-code/x2/x2-shared-039b20.md#open-questions) |
| [`03:984B`](../native-code/x2/x2-shared-039d5c.md) | `01984B` | Rideroid G fist contact descriptors, equality edges and body restoration | 2 | 39/39 | 4/4 | [3](../native-code/x2/x2-shared-039d5c.md#open-questions) |
| [`03:9C9B`](../native-code/x2/x2-shared-038b11.md) | `019C9B` | Mounted destruction begins with nine effects and a two-effect continuation | 2 | 61/61 | 3/4 | [3](../native-code/x2/x2-shared-038b11.md#open-questions) |
| [`03:AA8D`](../native-code/x2/x2-morph-moth.md) | `01AA8D` | Morph Moth transformation and actor slot handoff | 0 | 169/265 | 11/22 | [3](../native-code/x2/x2-morph-moth.md#open-questions) |
| [`03:AA8D`](../native-code/x2/x2-shared-03b364.md) | `01AA8D` | Morph Moth snapshots angle once and queues six strips together | 1 | 165/213 | 5/7 | [3](../native-code/x2/x2-shared-03b364.md#open-questions) |
| [`03:AC17`](../native-code/x2/x2-shared-03b06f.md) | `01AC17` | Morph Moth release vectors on the ordinary drop and transformation | 7 | 102/102 | 6/6 | [3](../native-code/x2/x2-shared-03b06f.md#open-questions) |
| [`03:AC17`](../native-code/x2/x2-shared-03b4ac.md) | `01AC17` | Morph Moth cocoon angle step and sign-crossing clock | 2 | 89/89 | 6/6 | [3](../native-code/x2/x2-shared-03b4ac.md#open-questions) |
| [`03:ACF6`](../native-code/x2/x2-shared-03adcf.md) | `01ACF6` | Morph Moth rolling alignment, wall reversal and asymmetric braking | 8 | 129/129 | 16/16 | [3](../native-code/x2/x2-shared-03adcf.md#open-questions) |
| [`03:AE1C`](../native-code/x2/x2-shared-03ae80.md) | `01AE1C` | Morph Moth catch flag and the first pull visit | 3 | 20/20 | 2/2 | [3](../native-code/x2/x2-shared-03ae80.md#open-questions) |
| [`03:B16C`](../native-code/x2/x2-shared-03b175.md) | `01B16C` | Morph Moth roof pairs, shared explosion slots and adult scheduling | 2 | 84/84 | 4/4 | [5](../native-code/x2/x2-shared-03b175.md#open-questions) |
| [`03:B650`](../native-code/x2/x2-shared-03b650.md) | `01B650` | Morph Moth saves the base script even while the burn selector is locked | 1 | 151/170 | 10/16 | [3](../native-code/x2/x2-shared-03b650.md#open-questions) |
| [`03:B65D`](../native-code/x2/x2-actor-3c.md) | `01B65D` | Wheel Gator admission, combat and rematch routing | 39 | 635/1.224 | 34/111 | [8](../native-code/x2/x2-actor-3c.md#open-questions) |
| [`03:C7C3`](../native-code/x2/x2-shared-08db02.md) | `01C7C3` | Strike Chain damage rows, repeated contact and a surviving target | 25 | 164/164 | 19/19 | [6](../native-code/x2/x2-shared-08db02.md#open-questions) |
| [`03:D3D8`](../native-code/x2/x2-body-giga-crush.md) | `01D3D8` | Player contact damage, body armor and Giga Crush charge | 0 | 77/103 | 14/19 | [3](../native-code/x2/x2-body-giga-crush.md#open-questions) |
| [`03:EAC9`](../native-code/x2/x2-shared-03ec25.md) | `01EAC9` | Type $10 offset $16 follows a record through a stored low-memory pointer | 2 | 27/27 | 1/1 | [3](../native-code/x2/x2-shared-03ec25.md#open-questions) |
| [`03:EAC9`](../native-code/x2/x2-shared-03ec5e.md) | `01EAC9` | Rematch pad overlay follows current integer player position until the negative marker | 1 | 26/26 | 1/1 | [3](../native-code/x2/x2-shared-03ec5e.md#open-questions) |
| [`03:EACD`](../native-code/x2/x2-shared-03ebb3.md) | `01EACD` | Crystal Snail ejection expiry, trail reuse and small-slot display visits | 2 | 15/15 | 1/1 | [4](../native-code/x2/x2-shared-03ebb3.md#open-questions) |
| [`03:EB03`](../native-code/x2/x2-shared-03ec7c.md) | `01EB03` | Type $10 action $1C checks lifetime before moving and display afterwards | 1 | 8/8 | 1/1 | [3](../native-code/x2/x2-shared-03ec7c.md#open-questions) |
| [`03:ECBE`](../native-code/x2/x2-shared-03ee4f.md) | `01ECBE` | Wire Sponge guard links return directly after reversal | 8 | 60/60 | 6/6 | [5](../native-code/x2/x2-shared-03ee4f.md#open-questions) |

## Banco 04

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`04:83A0`](../native-code/x2/x2-shared-0484a8.md) | `0203A0` | Pararoid S-38 lower receiver and ordered component allocation | 16 | 202/202 | 3/12 | [4](../native-code/x2/x2-shared-0484a8.md#open-questions) |
| [`04:84EA`](../native-code/x2/x2-shared-048516.md) | `0204EA` | Pararoid S-38 chassis activation and emergence in both rooms | 7 | 83/83 | 7/7 | [3](../native-code/x2/x2-shared-048516.md#open-questions) |
| [`04:85C9`](../native-code/x2/x2-shared-048607.md) | `0205C9` | Pararoid S-38 action bands, jump preparation and field timing | 14 | 169/169 | 10/10 | [4](../native-code/x2/x2-shared-048607.md#open-questions) |
| [`04:8607`](../native-code/x2/x2-shared-048e02.md) | `020607` | Pararoid S-38 delayed contact pieces, facing and range checks | 19 | 218/218 | 12/12 | [5](../native-code/x2/x2-shared-048e02.md#open-questions) |
| [`04:869D`](../native-code/x2/x2-shared-0487f8.md) | `02069D` | Pararoid S-38 landing priority and long-jump limb release | 9 | 62/62 | 10/10 | [4](../native-code/x2/x2-shared-0487f8.md#open-questions) |
| [`04:8994`](../native-code/x2/x2-shared-048994.md) | `020994` | Pararoid chassis fall posts the body request before 128 more motion updates | 4 | 33/33 | 2/2 | [4](../native-code/x2/x2-shared-048994.md#open-questions) |
| [`04:89E9`](../native-code/x2/x2-shared-0489e9.md) | `0209E9` | Pararoid center armor, lethal signal and one-visit pose delay | 3 | 94/94 | 4/4 | [4](../native-code/x2/x2-shared-0489e9.md#open-questions) |
| [`04:89FD`](../native-code/x2/x2-shared-048a58.md) | `0209FD` | Pararoid S-38 ordinary Buster center and competing reflectors | 15 | 136/136 | 16/16 | [5](../native-code/x2/x2-shared-048a58.md#open-questions) |
| [`04:8A5E`](../native-code/x2/x2-shared-0485de.md) | `020A5E` | Pararoid S-38 live gate and ordered detachment requests | 16 | 137/137 | 10/10 | [5](../native-code/x2/x2-shared-0485de.md#open-questions) |
| [`04:8AD7`](../native-code/x2/x2-shared-048ad7.md) | `020AD7` | Pararoid subtype six follows the chassis then plays a separate one-shot animation | 3 | 42/42 | 3/3 | [3](../native-code/x2/x2-shared-048ad7.md#open-questions) |
| [`04:8B5F`](../native-code/x2/x2-shared-048f7b.md) | `020B5F` | Pararoid S-38 falling pieces and the last center submissions | 30 | 132/132 | 11/11 | [5](../native-code/x2/x2-shared-048f7b.md#open-questions) |
| [`04:98C5`](../native-code/x2/x2-shared-0498c5.md) | `0218C5` | B90. Weather orb camera admission, weapon feedback and placement reuse | 48 | 301/307 | 16/20 | [5](../native-code/x2/x2-shared-0498c5.md#open-questions) |
| [`04:992C`](../native-code/x2/x2-service-07fe93.md) | `02192C` | Alternating weather rows, attenuation, weapon input and HDMA publication | 1 | 133/133 | 8/8 | [4](../native-code/x2/x2-service-07fe93.md#open-questions) |
| [`04:9A35`](../native-code/x2/x2-shared-049a56.md) | `021A35` | Wire Sponge entry, hook acknowledgement and health release | 19 | 202/202 | 20/20 | [6](../native-code/x2/x2-shared-049a56.md#open-questions) |
| [`04:A13F`](../native-code/x2/x2-shared-04a1be.md) | `02213F` | Wire Sponge spin gate, facing and guard counter | 8 | 65/65 | 7/7 | [5](../native-code/x2/x2-shared-04a1be.md#open-questions) |
| [`04:A2B1`](../native-code/x2/x2-shared-04a371.md) | `0222B1` | Wire Sponge ceiling hook allocation and early recovery | 1 | 83/83 | 6/6 | [3](../native-code/x2/x2-shared-04a371.md#open-questions) |
| [`04:AB95`](../native-code/x2/x2-shared-04ac3e.md) | `022B95` | Magna Centipede arrival, tail slot order and gauge handoff | 9 | 63/63 | 5/5 | [4](../native-code/x2/x2-shared-04ac3e.md#open-questions) |
| [`04:AD56`](../native-code/x2/x2-shared-04b6a2.md) | `022D56` | Magna Centipede four cumulative drain levels | 1 | 45/45 | 5/5 | [3](../native-code/x2/x2-shared-04b6a2.md#open-questions) |
| [`04:AD59`](../native-code/x2/x2-shared-04b2e4.md) | `022D59` | Magna Centipede final body orientation merge | 1 | 6/6 | n/a | [2](../native-code/x2/x2-shared-04b2e4.md#open-questions) |
| [`04:AE12`](../native-code/x2/x2-service-04b394.md) | `022E12` | Magna Centipede facing, launch signs and tail animation requests | 0 | 117/119 | 11/15 | [3](../native-code/x2/x2-service-04b394.md#open-questions) |
| [`04:AE51`](../native-code/x2/x2-shared-04ae6f.md) | `022E51` | Magna Centipede floor and ceiling landing command on original terrain | 7 | 23/23 | 2/2 | [3](../native-code/x2/x2-shared-04ae6f.md#open-questions) |
| [`04:AFD4`](../native-code/x2/x2-shared-04afe9.md) | `022FD4` | Magna Centipede grab handshake, struggle deadline and grip pulse | 13 | 180/180 | 21/21 | [4](../native-code/x2/x2-shared-04afe9.md#open-questions) |
| [`04:B0BB`](../native-code/x2/x2-shared-04b299.md) | `0230BB` | Magna Centipede throw allocation and first displacement within the actor pass | 4 | 41/41 | 5/5 | [4](../native-code/x2/x2-shared-04b299.md#open-questions) |
| [`04:B251`](../native-code/x2/x2-shared-04b538.md) | `023251` | Magna Centipede pull and throw publish integer coordinates | 1 | 25/25 | 2/2 | [3](../native-code/x2/x2-shared-04b538.md#open-questions) |
| [`04:B317`](../native-code/x2/x2-shared-04b254.md) | `023317` | Magna Centipede pull helper, resistance and two post-publication checks | 13 | 181/181 | 15/15 | [4](../native-code/x2/x2-shared-04b254.md#open-questions) |
| [`04:B740`](../native-code/x2/x2-shared-04b740.md) | `023740` | Magna Centipede transform sampling, Cx4 command and seven transfer records | 1 | 267/267 | 10/10 | [3](../native-code/x2/x2-shared-04b740.md#open-questions) |
| [`04:B793`](../native-code/x2/x2-shared-04bbe8.md) | `023793` | Agile delayed copies, two lag offsets and final queue post | 2 | 39/39 | 3/3 | [3](../native-code/x2/x2-shared-04bbe8.md#open-questions) |
| [`04:B79A`](../native-code/x2/x2-shared-04b91b.md) | `02379A` | Roaming Agile damage, award write and two routes to the farewell | 2 | 82/82 | 7/7 | [4](../native-code/x2/x2-shared-04b91b.md#open-questions) |
| [`04:B7A9`](../native-code/x2/x2-shared-04b8a8.md) | `0237A9` | Roaming Agile arrival, the seen bit and the thirty-third HP check | 1 | 52/52 | 6/6 | [4](../native-code/x2/x2-shared-04b8a8.md#open-questions) |
| [`04:B850`](../native-code/x2/x2-shared-04bc3c.md) | `023850` | Agile reserves two child slots in descending role order | 1 | 23/23 | 2/2 | [3](../native-code/x2/x2-shared-04bc3c.md#open-questions) |
| [`04:B853`](../native-code/x2/x2-shared-04bc6b.md) | `023853` | Agile Y history fill, rolling writes and sentinel clock | 4 | 61/61 | 5/5 | [3](../native-code/x2/x2-shared-04bc6b.md#open-questions) |
| [`04:B906`](../native-code/x2/x2-shared-04b968.md) | `023906` | Roaming Agile decision bands, turn and wait actions | 2 | 90/90 | 12/12 | [3](../native-code/x2/x2-shared-04b968.md#open-questions) |
| [`04:B915`](../native-code/x2/x2-shared-04bcd1.md) | `023915` | Three X-Hunter attribute clocks and expiry values | 1 | 30/30 | 4/4 | [3](../native-code/x2/x2-shared-04bcd1.md#open-questions) |
| [`04:B996`](../native-code/x2/x2-shared-04b996.md) | `023996` | Roaming Agile dash, two contact origins and the temporary row-zero receiver | 2 | 47/47 | 4/4 | [4](../native-code/x2/x2-shared-04b996.md#open-questions) |
| [`04:B9D8`](../native-code/x2/x2-shared-04ba0b.md) | `0239D8` | Roaming Agile rise, landing latency and projectile timing in scheduler order | 1 | 29/29 | 3/3 | [4](../native-code/x2/x2-shared-04ba0b.md#open-questions) |
| [`04:BB64`](../native-code/x2/x2-shared-04bb64.md) | `023B64` | X-Hunter departure, reward message, room unlock and exit map writes | 1 | 44/44 | 2/2 | [4](../native-code/x2/x2-shared-04bb64.md#open-questions) |
| [`04:BE9E`](../native-code/x2/x2-shared-04c250.md) | `023E9E` | Flame Stag airborne defeat and the two landing gates | 3 | 71/71 | 8/8 | [4](../native-code/x2/x2-shared-04c250.md#open-questions) |
| [`04:BEB4`](../native-code/x2/x2-shared-04bf3e.md) | `023EB4` | Flame Stag room admission, the unchecked head slot and entrance rebound | 8 | 133/133 | 12/12 | [5](../native-code/x2/x2-shared-04bf3e.md#open-questions) |
| [`04:C187`](../native-code/x2/x2-shared-04c357.md) | `024187` | Flame Stag wall jumps, corrected heights and the first ordinary decision | 6 | 112/112 | 10/10 | [4](../native-code/x2/x2-shared-04c357.md#open-questions) |
| [`04:C454`](../native-code/x2/x2-shared-04c48b.md) | `024454` | Flame Stag dash counts its opening visit and skips the terminal move | 3 | 46/46 | 4/4 | [4](../native-code/x2/x2-shared-04c48b.md#open-questions) |
| [`04:C51B`](../native-code/x2/x2-shared-04c5a1.md) | `02451B` | Flame Stag wall rise and the width of the receiver check on allocation failure | 8 | 82/82 | 7/7 | [4](../native-code/x2/x2-shared-04c5a1.md#open-questions) |
| [`04:C5FC`](../native-code/x2/x2-shared-04c6b9.md) | `0245FC` | Flame Stag paired shots, second marker and rest | 3 | 27/27 | 3/3 | [4](../native-code/x2/x2-shared-04c6b9.md#open-questions) |
| [`04:C6D3`](../native-code/x2/x2-shared-04c722.md) | `0246D3` | Flame Stag grab charge, asymmetric catch boundary and wall exit | 4 | 52/52 | 5/5 | [4](../native-code/x2/x2-shared-04c722.md#open-questions) |
| [`04:C7CE`](../native-code/x2/x2-shared-04c7ce.md) | `0247CE` | Flame Stag in checkpoint five, the two captures and the rebound | 6 | 95/95 | 9/9 | [6](../native-code/x2/x2-shared-04c7ce.md#open-questions) |
| [`04:C923`](../native-code/x2/x2-shared-04c98c.md) | `024923` | Flame Stag head flame uses horizontal carry in its vertical anchor | 7 | 97/97 | 9/9 | [5](../native-code/x2/x2-shared-04c98c.md#open-questions) |
| [`04:D70D`](../native-code/x2/x2-shared-04d7c4.md) | `02570D` | Opening actor $12 builds and retires channel-five horizontal scroll | 2 | 127/127 | 13/13 | [3](../native-code/x2/x2-shared-04d7c4.md#open-questions) |

## Banco 06

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`06:8079`](../native-code/x2/x2-service-7e23c0.md) | `030079` | Default IRQ target, its self-loop and the alternate trampoline | 2 | 9/10 | n/a | [3](../native-code/x2/x2-service-7e23c0.md#open-questions) |

## Banco 07

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`07:80E5`](../native-code/x2/x2-shared-078340.md) | `0380E5` | Opening CPU consumer for synthetic Cx4 result records | 2 | 159/159 | 5/5 | [3](../native-code/x2/x2-shared-078340.md#open-questions) |
| [`07:821C`](../native-code/x2/x2-shared-00931a.md) | `03821C` | Opening task at slot one, fixed-color rise, hold and descent | 1 | 37/37 | 2/2 | [3](../native-code/x2/x2-shared-00931a.md#open-questions) |
| [`07:82C3`](../native-code/x2/x2-shared-0782c3.md) | `0382C3` | Patterned VRAM rows and the 2848-word zero tail | 3 | 33/33 | 4/4 | [3](../native-code/x2/x2-shared-0782c3.md#open-questions) |
| [`07:859C`](../native-code/x2/x2-terrain-slopes.md) | `03859C` | X2 floor sampling, twelve ramp profiles and material-driven horizontal motion | 1 | 528/535 | 51/56 | [4](../native-code/x2/x2-terrain-slopes.md#open-questions) |
| [`07:8CF9`](../native-code/x2/x2-shared-078cf9.md) | `038CF9` | Mecha Arm claw weapon results, reflection and published X | 2 | 11/11 | 1/1 | [5](../native-code/x2/x2-shared-078cf9.md#open-questions) |
| [`07:8E68`](../native-code/x2/x2-shared-078e68.md) | `038E68` | Mecha Arm claw steering, shared angular commands and pose timing | 16 | 634/671 | 44/64 | [6](../native-code/x2/x2-shared-078e68.md#open-questions) |
| [`07:935D`](../native-code/x2/x2-shared-07a3c4.md) | `03935D` | CF-0 defeat pulses override one row of the palette mirror | 1 | 77/77 | 6/6 | [3](../native-code/x2/x2-shared-07a3c4.md#open-questions) |
| [`07:93EA`](../native-code/x2/x2-shared-08c7b1.md) | `0393EA` | B109. CF-0 role assembly under actor and small-slot pressure | 44 | 286/286 | 12/13 | [4](../native-code/x2/x2-shared-08c7b1.md#open-questions) |
| [`07:989D`](../native-code/x2/x2-stage-route.md) | `03989D` | Stage Select return, confirmation and replay routing | 0 | 113/448 | 10/26 | [4](../native-code/x2/x2-stage-route.md#open-questions) |
| [`07:A47E`](../native-code/x2/x2-shared-07a60e.md) | `03A47E` | Garakuta Robot two ordered debris attempts after a nonterminal break | 1 | 38/38 | 3/3 | [3](../native-code/x2/x2-shared-07a60e.md#open-questions) |
| [`07:B3D3`](../native-code/x2/x2-shared-07bd4a.md) | `03B3D3` | Crystal Snail defeat, task publication and the eight stage clocks | 1 | 16/16 | 2/2 | [7](../native-code/x2/x2-shared-07bd4a.md#open-questions) |
| [`07:B3D5`](../native-code/x2/x2-shared-07b455.md) | `03B3D5` | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release | 17 | 206/206 | 20/20 | [5](../native-code/x2/x2-shared-07b455.md#open-questions) |
| [`07:B43B`](../native-code/x2/x2-service-07bdc6.md) | `03B43B` | Crystal Snail shell rotation and six-record transfer queue | 0 | 308/321 | 10/12 | [3](../native-code/x2/x2-service-07bdc6.md#open-questions) |
| [`07:B464`](../native-code/x2/x2-shared-07b592.md) | `03B464` | B74. Crystal Snail landing requests, stored angle and display origin | 91 | 301/301 | 16/16 | [4](../native-code/x2/x2-shared-07b592.md#open-questions) |
| [`07:B555`](../native-code/x2/x2-shared-07be83.md) | `03B555` | Crystal Snail restores the exposed body before the optional second animation | 1 | 36/36 | 1/1 | [2](../native-code/x2/x2-shared-07be83.md#open-questions) |
| [`07:B5E5`](../native-code/x2/x2-shared-07b5e8.md) | `03B5E5` | Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss | 6 | 78/78 | 15/15 | [5](../native-code/x2/x2-shared-07b5e8.md#open-questions) |
| [`07:B5E5`](../native-code/x2/x2-shared-07b720.md) | `03B5E5` | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection | 11 | 90/90 | 8/8 | [4](../native-code/x2/x2-shared-07b720.md#open-questions) |
| [`07:B5E5`](../native-code/x2/x2-shared-07b89d.md) | `03B5E5` | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors | 7 | 68/68 | 3/3 | [3](../native-code/x2/x2-shared-07b89d.md#open-questions) |
| [`07:B5E5`](../native-code/x2/x2-shared-07b990.md) | `03B5E5` | Crystal Snail last dive movement, retry masks and opening alignment | 7 | 54/54 | 6/6 | [3](../native-code/x2/x2-shared-07b990.md#open-questions) |
| [`07:B5E5`](../native-code/x2/x2-shared-07ba2d.md) | `03B5E5` | Crystal Snail attached and detached falls, floor-latched landing and idle return | 5 | 35/35 | 4/4 | [2](../native-code/x2/x2-shared-07ba2d.md#open-questions) |
| [`07:B5E5`](../native-code/x2/x2-shared-07ba80.md) | `03B5E5` | Crystal Snail volley windup, marker timing and allocation pressure | 1 | 13/13 | 2/2 | [3](../native-code/x2/x2-shared-07ba80.md#open-questions) |
| [`07:B606`](../native-code/x2/x2-shared-07bd97.md) | `03B606` | Crystal Snail five-step armor push before the flash update | 1 | 20/20 | 4/4 | [2](../native-code/x2/x2-shared-07bd97.md#open-questions) |
| [`07:B666`](../native-code/x2/x2-shared-07bd72.md) | `03B666` | Crystal Snail flash reload, frame mask and expiry | 1 | 34/34 | 6/6 | [2](../native-code/x2/x2-shared-07bd72.md#open-questions) |
| [`07:B7CD`](../native-code/x2/x2-shared-07be9b.md) | `03B7CD` | Crystal Snail ground decision shared by recoil, opening and time release | 1 | 14/14 | 2/2 | [2](../native-code/x2/x2-shared-07be9b.md#open-questions) |
| [`07:B81D`](../native-code/x2/x2-shared-07b9d0.md) | `03B81D` | B75. Crystal Snail trail origin and the three shell rotation requests | 105 | 575/575 | 32/34 | [4](../native-code/x2/x2-shared-07b9d0.md#open-questions) |
| [`07:B873`](../native-code/x2/x2-service-08c9b8.md) | `03B873` | Pose upload requests and the eight-byte VRAM queue | 1 | 86/99 | 3/3 | [4](../native-code/x2/x2-service-08c9b8.md#open-questions) |
| [`07:B87B`](../native-code/x2/x2-shared-07c021.md) | `03B87B` | Crystal Snail trail request cadence and 32 velocity pairs | 1 | 54/54 | 4/4 | [2](../native-code/x2/x2-shared-07c021.md#open-questions) |
| [`07:B96B`](../native-code/x2/x2-shared-00cc51.md) | `03B96B` | Crystal Snail dive distance, scaled squares and strict trial bound | 3 | 94/94 | 9/9 | [5](../native-code/x2/x2-shared-00cc51.md#open-questions) |
| [`07:BA22`](../native-code/x2/x2-shared-07bdb4.md) | `03BA22` | Crystal Snail facing at the end of the opening animation | 1 | 11/11 | 1/1 | [2](../native-code/x2/x2-shared-07bdb4.md#open-questions) |
| [`07:BB3E`](../native-code/x2/x2-service-008549.md) | `03BB3E` | Two-byte command ring and NMI acknowledgement gate | 0 | 76/85 | 5/5 | [4](../native-code/x2/x2-service-008549.md#open-questions) |
| [`07:BB4F`](../native-code/x2/x2-shared-07bba2.md) | `03BB4F` | Crystal Snail ejection hold, effect allocation and alternate landing paths | 6 | 61/61 | 5/5 | [3](../native-code/x2/x2-shared-07bba2.md#open-questions) |
| [`07:BCC6`](../native-code/x2/x2-shared-07bd21.md) | `03BCC6` | Crystal Snail run toward a kicked shell and wall restart | 3 | 23/23 | 2/2 | [5](../native-code/x2/x2-shared-07bd21.md#open-questions) |
| [`07:BEAA`](../native-code/x2/x2-shared-07bcbf.md) | `03BEAA` | Crystal Snail jumping pursuit from ground selection to the landing marker | 6 | 83/83 | 7/7 | [3](../native-code/x2/x2-shared-07bcbf.md#open-questions) |
| [`07:BEC7`](../native-code/x2/x2-shared-02da5d.md) | `03BEC7` | B76. Crystal Snail crossing shots, wall direction and independent retirement | 90 | 451/451 | 44/45 | [4](../native-code/x2/x2-shared-02da5d.md#open-questions) |
| [`07:C09D`](../native-code/x2/x2-bubble-crab.md) | `03C09D` | Bubble Crab attack selection and linked barrier | 0 | 97/252 | 8/21 | [3](../native-code/x2/x2-bubble-crab.md#open-questions) |
| [`07:C0A9`](../native-code/x2/x2-shared-07ca3d.md) | `03C0A9` | Bubble Crab simultaneous contact, death pose and water shutdown | 4 | 40/40 | 7/7 | [3](../native-code/x2/x2-shared-07ca3d.md#open-questions) |
| [`07:C0B4`](../native-code/x2/x2-shared-07c0bf.md) | `03C0B4` | Bubble Crab through the hub pads, shared water and player handoff | 9 | 138/138 | 13/13 | [9](../native-code/x2/x2-shared-07c0bf.md#open-questions) |
| [`07:C2A3`](../native-code/x2/x2-shared-07c38d.md) | `03C2A3` | Bubble Crab action draw and the right edge carry | 1 | 23/23 | 2/2 | [3](../native-code/x2/x2-shared-07c38d.md#open-questions) |
| [`07:C2A3`](../native-code/x2/x2-shared-07c6ea.md) | `03C2A3` | Bubble Crab Spin Wheel recoil, floor precedence and counterattack | 4 | 57/57 | 6/6 | [4](../native-code/x2/x2-shared-07c6ea.md#open-questions) |
| [`07:C310`](../native-code/x2/x2-shared-07c34d.md) | `03C310` | Compact Giga Crush windows from live room writers and Bubble Crab shield release | 7 | 64/64 | 10/10 | [6](../native-code/x2/x2-shared-07c34d.md#open-questions) |
| [`07:C338`](../native-code/x2/x2-shared-07ca70.md) | `03C338` | Bubble Crab hit flash and last-frame restoration | 1 | 20/20 | 3/3 | [3](../native-code/x2/x2-shared-07ca70.md#open-questions) |
| [`07:C82A`](../native-code/x2/x2-shared-07c846.md) | `03C82A` | Bubble Crab shared dash, timer edge and Guard interruption | 3 | 41/41 | 4/4 | [3](../native-code/x2/x2-shared-07c846.md#open-questions) |
| [`07:CAF8`](../native-code/x2/x2-service-07cff4.md) | `03CAF8` | Bubble Crab shield edge runs and BG2 transfer | 0 | 89/234 | 4/8 | [3](../native-code/x2/x2-service-07cff4.md#open-questions) |
| [`07:CB50`](../native-code/x2/x2-shared-07cf2c.md) | `03CB50` | Bubble Crab channel-four indirect runs and zero padding | 2 | 80/80 | 5/5 | [3](../native-code/x2/x2-shared-07cf2c.md#open-questions) |
| [`07:CB82`](../native-code/x2/x2-shared-07ce77.md) | `03CB82` | Bubble Crab 112-line horizontal wave and final discarded read | 1 | 65/65 | 8/8 | [3](../native-code/x2/x2-shared-07ce77.md#open-questions) |
| [`07:D112`](../native-code/x2/x2-shared-07d47b.md) | `03D112` | B57. Beetron charge, upper and lower wall changes and slot pressure | 26 | 304/305 | 23/24 | [4](../native-code/x2/x2-shared-07d47b.md#open-questions) |
| [`07:D1C8`](../native-code/x2/x2-shared-07d6b6.md) | `03D1C8` | B59. Beetron deck, weapon priorities, player hurt and recoil | 25 | 298/301 | 35/39 | [4](../native-code/x2/x2-shared-07d6b6.md#open-questions) |
| [`07:D1D7`](../native-code/x2/x2-shared-07d558.md) | `03D1D7` | B60. Beetron death, interrupted wall edits and timed effects | 34 | 266/276 | 27/31 | [4](../native-code/x2/x2-shared-07d558.md#open-questions) |
| [`07:D762`](../native-code/x2/x2-sea-canthller.md) | `03D762` | Sea Canthller gate timing and stage 03 foreground writes | 0 | 147/266 | 7/17 | [3](../native-code/x2/x2-sea-canthller.md#open-questions) |
| [`07:D81C`](../native-code/x2/x2-shared-07db87.md) | `03D81C` | Sea Canthller next magnitude before the current motion step | 1 | 40/40 | 8/8 | [3](../native-code/x2/x2-shared-07db87.md#open-questions) |
| [`07:DAA2`](../native-code/x2/x2-shared-07dc0b.md) | `03DAA2` | Sea Canthller exit selects four weapon-energy drops before the final signal | 3 | 96/96 | 6/6 | [3](../native-code/x2/x2-shared-07dc0b.md#open-questions) |
| [`07:DC95`](../native-code/x2/x2-shared-07dc95.md) | `03DC95` | Barite Laser carriers in the approach to the stage 09 wall | 43 | 171/171 | 17/18 | [8](../native-code/x2/x2-shared-07dc95.md#open-questions) |
| [`07:F283`](../native-code/x2/x2-shared-07f50f.md) | `03F283` | Opening group member two tests player overlap and latches contact | 1 | 31/31 | 5/5 | [3](../native-code/x2/x2-shared-07f50f.md#open-questions) |
| [`07:F387`](../native-code/x2/x2-shared-07f387.md) | `03F387` | Opening group palette children, launch interval and two restore paths | 6 | 64/64 | 10/10 | [5](../native-code/x2/x2-shared-07f387.md#open-questions) |
| [`07:F423`](../native-code/x2/x2-shared-07f4f9.md) | `03F423` | Opening group four horizontal thresholds and the fall decision | 4 | 82/82 | 10/10 | [3](../native-code/x2/x2-shared-07f4f9.md#open-questions) |
| [`07:F4B4`](../native-code/x2/x2-shared-07f4b4.md) | `03F4B4` | Opening group members finish falling before the item slot is freed | 2 | 18/18 | 2/2 | [3](../native-code/x2/x2-shared-07f4b4.md#open-questions) |
| [`07:F6C9`](../native-code/x2/x2-shared-07fda2.md) | `03F6C9` | Four-word component packing before the $19 controller updates its working bytes | 2 | 641/671 | 53/59 | [5](../native-code/x2/x2-shared-07fda2.md#open-questions) |
| [`07:FD27`](../native-code/x2/x2-shared-07fd27.md) | `03FD27` | B90. Weather commands, competing region changes and the linked movement pass | 71 | 485/485 | 48/52 | [5](../native-code/x2/x2-shared-07fd27.md#open-questions) |

## Banco 08

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`08:8000`](../native-code/x2/x2-interrupts.md) | `040000` | NMI frame handshake and two-port joypad latches | 0 | 69/207 | 3/12 | [5](../native-code/x2/x2-interrupts.md#open-questions) |
| [`08:82CC`](../native-code/x2/x2-shared-0882cf.md) | `0402CC` | Four Mode 7 port writes after the inline queue jump | 4 | 8/8 | n/a | [3](../native-code/x2/x2-shared-0882cf.md#open-questions) |
| [`08:8303`](../native-code/x2/x2-service-7e2043.md) | `040303` | NMI object and palette DMA with seven HDMA descriptors | 5 | 152/195 | 7/8 | [3](../native-code/x2/x2-service-7e2043.md#open-questions) |
| [`08:9436`](../native-code/x2/x2-wall-contact.md) | `041436` | Wall slide admission, kick priority and jump release | 0 | 403/435 | 37/53 | [3](../native-code/x2/x2-wall-contact.md#open-questions) |
| [`08:9445`](../native-code/x2/x2-shared-08c00b.md) | `041445` | Moving-water gravity selector and equality retention | 1 | 16/16 | 3/3 | [2](../native-code/x2/x2-shared-08c00b.md#open-questions) |
| [`08:9470`](../native-code/x2/x2-shared-08c43e.md) | `041470` | Strike Chain pressed-bit injection before command processing | 1 | 11/11 | 3/3 | [3](../native-code/x2/x2-shared-08c43e.md#open-questions) |
| [`08:9481`](../native-code/x2/x2-shared-089481.md) | `041481` | Player slope drift, lock and fractional carry | 6 | 42/42 | 6/6 | [4](../native-code/x2/x2-shared-089481.md#open-questions) |
| [`08:949C`](../native-code/x2/x2-shared-08949c.md) | `04149C` | Player pose cache and conditional queue call | 1 | 10/10 | 2/2 | [3](../native-code/x2/x2-shared-08949c.md#open-questions) |
| [`08:9573`](../native-code/x2/x2-shared-02db1e.md) | `041573` | B73. Captured player records, trap growth, vertical shake and release | 89 | 439/439 | 39/41 | [5](../native-code/x2/x2-shared-02db1e.md#open-questions) |
| [`08:95FF`](../native-code/x2/x2-shared-08c52e.md) | `0415FF` | Shoryuken directional prefix, expiry and action acceptance | 1 | 65/65 | 11/11 | [3](../native-code/x2/x2-shared-08c52e.md#open-questions) |
| [`08:9602`](../native-code/x2/x2-air-dash.md) | `041602` | Air dash admission, release and the grounded recovery fork | 9 | 304/457 | 26/69 | [6](../native-code/x2/x2-air-dash.md#open-questions) |
| [`08:9602`](../native-code/x2/x2-weapon-slots.md) | `041602` | Player shot admission, special-weapon charge release and energy debit | 1 | 352/375 | 44/78 | [7](../native-code/x2/x2-weapon-slots.md#open-questions) |
| [`08:960E`](../native-code/x2/x2-shared-08bfad.md) | `04160E` | Quarter-health pose offset and recovery edge | 9 | 20/20 | 5/5 | [2](../native-code/x2/x2-shared-08bfad.md#open-questions) |
| [`08:962F`](../native-code/x2/x2-speed-burner.md) | `04162F` | Speed Burner charged displacement and preemption | 0 | 108/228 | 6/27 | [4](../native-code/x2/x2-speed-burner.md#open-questions) |
| [`08:96DA`](../native-code/x2/x2-service-08b79a.md) | `0416DA` | Shot admission and fixed firing poses by player state | 0 | 211/239 | 18/36 | [5](../native-code/x2/x2-service-08b79a.md#open-questions) |
| [`08:972D`](../native-code/x2/x2-shared-08bacb.md) | `04172D` | Ladder action selectors and the same-update descent handoff | 3 | 21/21 | n/a | [2](../native-code/x2/x2-shared-08bacb.md#open-questions) |
| [`08:98CD`](../native-code/x2/x2-shared-07df4f.md) | `0418CD` | Strike Chain on the Counter Hunter I wall and both carrier mounts | 19 | 155/155 | 13/23 | [6](../native-code/x2/x2-shared-07df4f.md#open-questions) |
| [`08:98CD`](../native-code/x2/x2-shared-0898cd.md) | `0418CD` | Fall into Land, ladder sampling and first-shot priority | 7 | 59/59 | 9/9 | [5](../native-code/x2/x2-shared-0898cd.md#open-questions) |
| [`08:9A1A`](../native-code/x2/x2-shared-089a1a.md) | `041A1A` | Hurt recovery tests the old completion flag but current directional contact | 3 | 43/43 | 6/6 | [5](../native-code/x2/x2-shared-089a1a.md#open-questions) |
| [`08:9AA7`](../native-code/x2/x2-shared-08c375.md) | `041AA7` | Wall kick and death requests for type-one effect $10 | 2 | 62/62 | 5/5 | [3](../native-code/x2/x2-shared-08c375.md#open-questions) |
| [`08:9C41`](../native-code/x2/x2-shared-08c2a6.md) | `041C41` | Wall-slide point geometry and exact terrain codes | 1 | 27/27 | 3/3 | [3](../native-code/x2/x2-shared-08c2a6.md#open-questions) |
| [`08:9E21`](../native-code/x2/x2-shared-089f23.md) | `041E21` | Giga Crush phase clocks, line expansion and channel setup | 8 | 184/184 | 13/13 | [3](../native-code/x2/x2-shared-089f23.md#open-questions) |
| [`08:9ED8`](../native-code/x2/x2-shared-08a59f.md) | `041ED8` | Giga Crush seven suspension bits and increment-based restore | 2 | 33/33 | 4/4 | [3](../native-code/x2/x2-shared-08a59f.md#open-questions) |
| [`08:9F10`](../native-code/x2/x2-shared-08a236.md) | `041F10` | Giga Crush paired outer and inner interval initialization | 2 | 36/36 | 4/4 | [2](../native-code/x2/x2-shared-08a236.md#open-questions) |
| [`08:A074`](../native-code/x2/x2-shared-08a20e.md) | `042074` | Giga Crush outer and inner extent reset | 2 | 24/24 | 2/2 | [2](../native-code/x2/x2-shared-08a20e.md#open-questions) |
| [`08:A07A`](../native-code/x2/x2-shared-08a276.md) | `04207A` | Giga Crush midpoint extents and the zero-radius tail calls | 2 | 120/120 | 6/6 | [3](../native-code/x2/x2-shared-08a276.md#open-questions) |
| [`08:A38E`](../native-code/x2/x2-shared-08a38e.md) | `04238E` | Giga Crush scanline plotters, shared cursor and WRAM aliases | 3 | 165/165 | 16/16 | [3](../native-code/x2/x2-shared-08a38e.md#open-questions) |
| [`08:A6F7`](../native-code/x2/x2-shared-08c253.md) | `0426F7` | Death palette clock and independent five-bit saturation | 1 | 37/37 | 5/5 | [3](../native-code/x2/x2-shared-08c253.md#open-questions) |
| [`08:A726`](../native-code/x2/x2-shared-08a726.md) | `042726` | Player action $16 selects a capture pose while retaining both velocity words | 2 | 6/6 | 1/1 | [5](../native-code/x2/x2-shared-08a726.md#open-questions) |
| [`08:A76E`](../native-code/x2/x2-shared-08a76e.md) | `04276E` | Player wait integrates before the terminal clamp and defers loss of support | 2 | 24/24 | 4/4 | [3](../native-code/x2/x2-shared-08a76e.md#open-questions) |
| [`08:A7C6`](../native-code/x2/x2-shared-08a7cf.md) | `0427C6` | Turn on the grounded stored-shot handoff and preserve phase on interruption | 8 | 82/82 | 9/9 | [5](../native-code/x2/x2-shared-08a7cf.md#open-questions) |
| [`08:AA1E`](../native-code/x2/x2-shared-03eb84.md) | `042A1E` | Opening trail, linked bike effects and release to Cannon Driver | 6 | 86/86 | 7/7 | [3](../native-code/x2/x2-shared-03eb84.md#open-questions) |
| [`08:AAB3`](../native-code/x2/x2-shared-08ab24.md) | `042AB3` | Stage 07 checkpoint 4 • action $64 window, message gates and exit | 7 | 82/82 | 7/7 | [6](../native-code/x2/x2-shared-08ab24.md#open-questions) |
| [`08:AE2B`](../native-code/x2/x2-shared-08ae2b.md) | `042E2B` | Interrupt either airborne arm shot with Jump and test the queued wall shot | 14 | 78/78 | 20/20 | [8](../native-code/x2/x2-shared-08ae2b.md#open-questions) |
| [`08:B3A4`](../native-code/x2/x2-shared-08b3a4.md) | `0433A4` | The Rabbit rider initializes the selected pose and advances it on the same pass | 6 | 11/11 | 1/1 | [4](../native-code/x2/x2-shared-08b3a4.md#open-questions) |
| [`08:B522`](../native-code/x2/x2-shared-08b522.md) | `043522` | Stage five checkpoint seven replaces the running action before its local stop | 6 | 56/56 | 3/3 | [5](../native-code/x2/x2-shared-08b522.md#open-questions) |
| [`08:B634`](../native-code/x2/x2-shared-08b634.md) | `043634` | Zero scene, player movement command and the same-visit release test | 2 | 65/65 | 6/6 | [3](../native-code/x2/x2-shared-08b634.md#open-questions) |
| [`08:B711`](../native-code/x2/x2-pool-f90d-13.md) | `043711` | Charged Spin Wheel root, burst allocation and fragment retirement | 0 | 390/483 | 34/59 | [3](../native-code/x2/x2-pool-f90d-13.md#open-questions) |
| [`08:B79A`](../native-code/x2/x2-shared-08b7a1.md) | `04379A` | Pararoid S-38 center from thirty HP through Buster slot reuse | 15 | 62/62 | 8/12 | [5](../native-code/x2/x2-shared-08b7a1.md#open-questions) |
| [`08:B8C9`](../native-code/x2/x2-pool-f90d-0b.md) | `0438C9` | Paired bouncing shots and delayed position readers | 0 | 195/395 | 5/30 | [3](../native-code/x2/x2-pool-f90d-0b.md#open-questions) |
| [`08:B930`](../native-code/x2/x2-service-08b957.md) | `043930` | Shot-pose expiry, animation phase and ladder movement | 2 | 213/224 | 24/32 | [4](../native-code/x2/x2-service-08b957.md#open-questions) |
| [`08:B97C`](../native-code/x2/x2-service-08b97c.md) | `04397C` | Helmet sheet selection and the three fixed armor slots | 0 | 126/222 | 7/19 | [3](../native-code/x2/x2-service-08b97c.md#open-questions) |
| [`08:BBD4`](../native-code/x2/x2-shared-08be18.md) | `043BD4` | Charge palette requests, next selector and stored-shot event | 3 | 41/41 | 7/7 | [3](../native-code/x2/x2-shared-08be18.md#open-questions) |
| [`08:BC8C`](../native-code/x2/x2-shared-08bc92.md) | `043C8C` | Pararoid S-38 release shot from a continuous charge | 24 | 167/167 | 20/25 | [5](../native-code/x2/x2-shared-08bc92.md#open-questions) |
| [`08:BEB3`](../native-code/x2/x2-service-08beb3.md) | `043EB3` | Held direction and horizontal speed in jumps, falls and airborne arm shots | 0 | 226/290 | 17/41 | [4](../native-code/x2/x2-service-08beb3.md#open-questions) |
| [`08:BF56`](../native-code/x2/x2-shared-08bf56.md) | `043F56` | Shoulder selection • conditional charge reset and shared palette copies | 2 | 25/25 | 1/1 | [5](../native-code/x2/x2-shared-08bf56.md#open-questions) |
| [`08:C182`](../native-code/x2/x2-shared-08c182.md) | `044182` | Wall-slide dust • independent water gates, pool timing and particle origin | 2 | 32/32 | 4/4 | [5](../native-code/x2/x2-shared-08c182.md#open-questions) |
| [`08:C4F0`](../native-code/x2/x2-shared-08c4f0.md) | `0444F0` | Buster request overrides before shot activation | 1 | 12/12 | 3/3 | [3](../native-code/x2/x2-shared-08c4f0.md#open-questions) |
| [`08:C615`](../native-code/x2/x2-shared-08c615.md) | `044615` | Player vertical integration, two ladder gates and the $41 exit request | 7 | 129/129 | 13/13 | [3](../native-code/x2/x2-shared-08c615.md#open-questions) |
| [`08:C65A`](../native-code/x2/x2-service-08c690.md) | `04465A` | Animation selection, countdown and relative loops | 2 | 99/130 | 3/7 | [6](../native-code/x2/x2-service-08c690.md#open-questions) |
| [`08:C6DB`](../native-code/x2/x2-shared-08c6db.md) | `0446DB` | Gigantic Mechaniloid CF-0 linked countdowns and completion signals | 1 | 439/439 | 26/26 | [3](../native-code/x2/x2-shared-08c6db.md#open-questions) |
| [`08:C705`](../native-code/x2/x2-shared-08c705.md) | `044705` | CF-0 linked-part commands and completion timing | 16 | 828/854 | 40/41 | [3](../native-code/x2/x2-shared-08c705.md#open-questions) |
| [`08:C861`](../native-code/x2/x2-shared-08c861.md) | `044861` | Gigantic Mechaniloid CF-0 refreshes existing child records | 1 | 702/702 | 29/29 | [3](../native-code/x2/x2-shared-08c861.md#open-questions) |
| [`08:CA5C`](../native-code/x2/x2-shared-08ca5c.md) | `044A5C` | Direct Cx4 upload lists for seven caller sites | 1 | 115/133 | 3/3 | [4](../native-code/x2/x2-shared-08ca5c.md#open-questions) |
| [`08:CC7F`](../native-code/x2/x2-service-08cc7f.md) | `044C7F` | Solid actor push, floor squeeze and platform carry | 0 | 140/140 | 18/18 | [3](../native-code/x2/x2-service-08cc7f.md#open-questions) |
| [`08:CEB5`](../native-code/x2/x2-service-08ceb5.md) | `044EB5` | Side material dispatch and the nonblocking stop result | 0 | 77/107 | 7/12 | [3](../native-code/x2/x2-service-08ceb5.md#open-questions) |
| [`08:D023`](../native-code/x2/x2-shared-08d509.md) | `045023` | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor | 7 | 66/66 | 9/9 | [4](../native-code/x2/x2-shared-08d509.md#open-questions) |
| [`08:D02B`](../native-code/x2/x2-shared-08d0f1.md) | `04502B` | Vertical probes • static water on the upper and lower faces | 3 | 36/36 | 3/3 | [5](../native-code/x2/x2-shared-08d0f1.md#open-questions) |
| [`08:D18C`](../native-code/x2/x2-shared-08d432.md) | `04518C` | Slope bases, nested floor sampling and half-pixel motion | 4 | 98/98 | 8/9 | [4](../native-code/x2/x2-shared-08d432.md#open-questions) |
| [`08:D18E`](../native-code/x2/x2-shared-08d589.md) | `04518E` | X2 class $11 floor sinking and fractional carry | 1 | 17/17 | n/a | [3](../native-code/x2/x2-shared-08d589.md#open-questions) |
| [`08:D62B`](../native-code/x2/x2-service-08cb60.md) | `04562B` | Terrain material probes and the two-pass scene loader | 3 | 199/272 | 13/14 | [3](../native-code/x2/x2-service-08cb60.md#open-questions) |
| [`08:D651`](../native-code/x2/x2-service-08d651.md) | `045651` | Actor overlap supplies a wall-kick side to the player | 10 | 77/121 | 6/19 | [6](../native-code/x2/x2-service-08d651.md#open-questions) |
| [`08:D79A`](../native-code/x2/x2-crystal-hunter.md) | `04579A` | Crystal Hunter hit admission, retained enemy and frozen platform | 0 | 251/360 | 23/42 | [4](../native-code/x2/x2-crystal-hunter.md#open-questions) |
| [`08:DAEC`](../native-code/x2/x2-service-00851e.md) | `045AEC` | Spatial request entry and signed horizontal displacement | 0 | 49/49 | 8/8 | [3](../native-code/x2/x2-service-00851e.md#open-questions) |
| [`08:DB54`](../native-code/x2/x2-shared-08e191.md) | `045B54` | Weapon contact point, independent overlap fallbacks and signed offsets | 1 | 130/130 | 10/10 | [3](../native-code/x2/x2-shared-08e191.md#open-questions) |
| [`08:DC3C`](../native-code/x2/x2-service-08dc3c.md) | `045C3C` | Player release requests and Flame Stag impact ordering | 11 | 343/385 | 34/40 | [3](../native-code/x2/x2-service-08dc3c.md#open-questions) |
| [`08:DD6A`](../native-code/x2/x2-shared-08dd85.md) | `045D6A` | Two entry points for 32-way aim and three uses of a supplied target | 0 | 269/346 | 21/29 | [3](../native-code/x2/x2-shared-08dd85.md#open-questions) |
| [`08:DF21`](../native-code/x2/x2-shared-08df21.md) | `045F21` | Weapon and effect reset with an ID $01 exception | 0 | 383/595 | 36/73 | [5](../native-code/x2/x2-shared-08df21.md#open-questions) |
| [`08:DF87`](../native-code/x2/x2-shared-08df87.md) | `045F87` | Horizontal camera shake requests and expiration | 0 | 226/484 | 19/42 | [5](../native-code/x2/x2-shared-08df87.md#open-questions) |
| [`08:DFF5`](../native-code/x2/x2-shared-08e07f.md) | `045FF5` | Sub-tank constructor at drop index six with zero weight | 2 | 30/30 | 2/2 | [3](../native-code/x2/x2-shared-08e07f.md#open-questions) |
| [`08:E10B`](../native-code/x2/x2-shared-08e0c9.md) | `04610B` | Pararoid S-38 last body blast and independent effect lifetime | 14 | 91/91 | 8/8 | [5](../native-code/x2/x2-shared-08e0c9.md#open-questions) |
| [`08:E708`](../native-code/x2/x2-shared-08e9e9.md) | `046708` | Overdrive Ostrich damage, recoil and first defeat submission | 3 | 56/56 | 6/6 | [3](../native-code/x2/x2-shared-08e9e9.md#open-questions) |
| [`08:E78B`](../native-code/x2/x2-shared-08e78b.md) | `04678B` | Overdrive Ostrich opening request and body readback | 5 | 55/55 | 2/2 | [3](../native-code/x2/x2-shared-08e78b.md#open-questions) |
| [`08:E79D`](../native-code/x2/x2-shared-08f477.md) | `04679D` | Overdrive Ostrich palette save, combat prepass and recoil exception | 3 | 72/72 | 4/4 | [3](../native-code/x2/x2-shared-08f477.md#open-questions) |
| [`08:E7FE`](../native-code/x2/x2-shared-08e887.md) | `0467FE` | Overdrive Ostrich landing, turn, call and hold | 5 | 54/54 | 6/6 | [4](../native-code/x2/x2-shared-08e887.md#open-questions) |
| [`08:E7FE`](../native-code/x2/x2-shared-08e8fe.md) | `0467FE` | Overdrive Ostrich HP fill, both arena requests and player release | 2 | 52/52 | 4/4 | [5](../native-code/x2/x2-shared-08e8fe.md#open-questions) |
| [`08:E989`](../native-code/x2/x2-overdrive-ostrich.md) | `046989` | Overdrive Ostrich blade release, aiming and slot allocation | 0 | 190/190 | 16/17 | [3](../native-code/x2/x2-overdrive-ostrich.md#open-questions) |
| [`08:E989`](../native-code/x2/x2-shared-08ea62.md) | `046989` | Overdrive Ostrich decision rows, forced volleys and retry limits | 3 | 80/80 | 12/12 | [4](../native-code/x2/x2-shared-08ea62.md#open-questions) |
| [`08:E98B`](../native-code/x2/x2-shared-08f644.md) | `04698B` | Overdrive Ostrich launch width, interrupted hop and first buster response | 7 | 102/102 | 7/7 | [6](../native-code/x2/x2-shared-08f644.md#open-questions) |
| [`08:E98E`](../native-code/x2/x2-shared-08f66d.md) | `04698E` | Overdrive Ostrich run and hop contact, player carry and simultaneous shot | 3 | 55/55 | 10/10 | [4](../native-code/x2/x2-shared-08f66d.md#open-questions) |
| [`08:EAFC`](../native-code/x2/x2-shared-08eb87.md) | `046AFC` | Overdrive Ostrich acceleration clocks shared by Run and Hop | 4 | 60/60 | 10/10 | [3](../native-code/x2/x2-shared-08eb87.md#open-questions) |
| [`08:EBFD`](../native-code/x2/x2-shared-08ebfd.md) | `046BFD` | Overdrive Ostrich running threshold and shared braking steps | 3 | 71/71 | 10/10 | [4](../native-code/x2/x2-shared-08ebfd.md#open-questions) |
| [`08:ECD7`](../native-code/x2/x2-shared-08ecd7.md) | `046CD7` | Overdrive Ostrich alternating hop and landing-before-brake order | 6 | 102/102 | 10/10 | [4](../native-code/x2/x2-shared-08ecd7.md#open-questions) |
| [`08:EDDE`](../native-code/x2/x2-shared-08edde.md) | `046DDE` | Overdrive Ostrich single blade turn, release preparation and recovery | 5 | 60/60 | 5/5 | [3](../native-code/x2/x2-shared-08edde.md#open-questions) |
| [`08:EEBD`](../native-code/x2/x2-shared-08eebd.md) | `046EBD` | Overdrive Ostrich checks facing once, aims later and advances the landing pose immediately | 3 | 45/45 | 3/3 | [3](../native-code/x2/x2-shared-08eebd.md#open-questions) |
| [`08:F01F`](../native-code/x2/x2-shared-08f01f.md) | `04701F` | Overdrive Ostrich recoil terrain gate, landing and volley transition | 2 | 46/46 | 3/3 | [4](../native-code/x2/x2-shared-08f01f.md#open-questions) |
| [`08:F0B8`](../native-code/x2/x2-shared-08f0c3.md) | `0470B8` | Overdrive Ostrich return runner and delayed player alignment | 3 | 62/62 | 2/2 | [3](../native-code/x2/x2-shared-08f0c3.md#open-questions) |
| [`08:F152`](../native-code/x2/x2-shared-08f152.md) | `047152` | Overdrive Ostrich runner projection, crossing and three submissions | 5 | 147/147 | 9/9 | [3](../native-code/x2/x2-shared-08f152.md#open-questions) |
| [`08:F2C9`](../native-code/x2/x2-shared-08f2c9.md) | `0472C9` | Overdrive Ostrich jump, screen exit and deferred signal | 8 | 112/112 | 5/5 | [3](../native-code/x2/x2-shared-08f2c9.md#open-questions) |
| [`08:F3EF`](../native-code/x2/x2-shared-08f3ef.md) | `0473EF` | Overdrive Ostrich scale parameters and three-part Cx4 publication | 1 | 53/53 | 1/1 | [2](../native-code/x2/x2-shared-08f3ef.md#open-questions) |
| [`08:F691`](../native-code/x2/x2-shared-08f691.md) | `047691` | Overdrive Ostrich shard allocation and later action choice | 1 | 20/20 | 1/1 | [5](../native-code/x2/x2-shared-08f691.md#open-questions) |
| [`08:FB12`](../native-code/x2/x2-shared-08fb12.md) | `047B12` | Overdrive Ostrich single blade steering, signed projection and retirement | 10 | 147/147 | 11/11 | [4](../native-code/x2/x2-shared-08fb12.md#open-questions) |
| [`08:FC4B`](../native-code/x2/x2-shared-08fc4b.md) | `047C4B` | Overdrive Ostrich five-blade rise, column assignment, impact and reuse | 5 | 86/86 | 7/7 | [5](../native-code/x2/x2-shared-08fc4b.md#open-questions) |

## Banco 13

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`13:F8B7`](../native-code/x2/x2-shared-13f8b7.md) | `09F8B7` | Cx4 register readback, triplet pattern and descending RAM checks | 3 | 81/81 | 10/10 | [3](../native-code/x2/x2-shared-13f8b7.md#open-questions) |
| [`13:F96E`](../native-code/x2/x2-shared-13f96e.md) | `09F96E` | Detailed check three and the mirrored internal ROM sum | 3 | 80/80 | 5/5 | [3](../native-code/x2/x2-shared-13f96e.md#open-questions) |
| [`13:F985`](../native-code/x2/x2-shared-13f985.md) | `09F985` | Detailed checks four and five, command stepping and signed squares | 3 | 71/71 | 5/5 | [3](../native-code/x2/x2-shared-13f985.md#open-questions) |
| [`13:F9EF`](../native-code/x2/x2-shared-13f9ef.md) | `09F9EF` | Shared Cx4 checks six and seven, full-span comparison and signature | 2 | 43/43 | 5/5 | [3](../native-code/x2/x2-shared-13f9ef.md#open-questions) |
| [`13:FA57`](../native-code/x2/x2-shared-13fa57.md) | `09FA57` | Cx4 check labels, status records and NMI gates | 5 | 70/70 | 5/5 | [3](../native-code/x2/x2-shared-13fa57.md#open-questions) |

## Banco 29

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`29:8083`](../native-code/x2/x2-shared-298083.md) | `148083` | Chop Register, three room colors and the first palette transfer | 1 | 8/8 | n/a | [4](../native-code/x2/x2-shared-298083.md#open-questions) |
| [`29:93C9`](../native-code/x2/x2-capsule.md) | `1493C9` | Capsule acquisition, overlay allocation and part-specific reward writes | 0 | 23/350 | 3/24 | [3](../native-code/x2/x2-capsule.md#open-questions) |
| [`29:9623`](../native-code/x2/x2-shared-08dd15.md) | `149623` | Capsule celebration request, action $38 and crystal allocation | 3 | 52/52 | 5/5 | [3](../native-code/x2/x2-shared-08dd15.md#open-questions) |
| [`29:9C62`](../native-code/x2/x2-shared-299c62.md) | `149C62` | Serges, entering combat and the mapped input wait | 2 | 18/18 | 3/3 | [3](../native-code/x2/x2-shared-299c62.md#open-questions) |
| [`29:9E4D`](../native-code/x2/x2-shared-299ee7.md) | `149E4D` | Serges platform, paired end contacts and rider correction | 3 | 78/78 | 6/6 | [3](../native-code/x2/x2-shared-299ee7.md#open-questions) |
| [`29:9F81`](../native-code/x2/x2-shared-299f81.md) | `149F81` | Serges role four, two owners and a timed receiver | 1 | 50/50 | 7/7 | [3](../native-code/x2/x2-shared-299f81.md#open-questions) |
| [`29:A0E3`](../native-code/x2/x2-shared-29a0e3.md) | `14A0E3` | Serges, three projection phases before a projectile attempt | 1 | 41/41 | n/a | [5](../native-code/x2/x2-shared-29a0e3.md#open-questions) |
| [`29:A2D8`](../native-code/x2/x2-shared-29ae6d.md) | `14A2D8` | Violen receiver row and the rotating stage-nine recipe sequence | 2 | 106/106 | 11/11 | [3](../native-code/x2/x2-shared-29ae6d.md#open-questions) |
| [`29:A316`](../native-code/x2/x2-shared-29a316.md) | `14A316` | Violen, delayed floor test and stage-dependent opening | 5 | 56/56 | 9/9 | [3](../native-code/x2/x2-shared-29a316.md#open-questions) |
| [`29:A3BE`](../native-code/x2/x2-shared-29a3be.md) | `14A3BE` | Violen, contact order and the first accepted buster hit | 3 | 30/30 | 3/3 | [3](../native-code/x2/x2-shared-29a3be.md#open-questions) |
| [`29:A4AC`](../native-code/x2/x2-shared-29a4ac.md) | `14A4AC` | Violen, drop after a jump and the delayed landing cue | 5 | 28/28 | 3/3 | [2](../native-code/x2/x2-shared-29a4ac.md#open-questions) |
| [`29:A54D`](../native-code/x2/x2-shared-29ae23.md) | `14A54D` | Violen pre-volley effect in the forty-slot pool | 1 | 19/19 | 3/3 | [3](../native-code/x2/x2-shared-29ae23.md#open-questions) |
| [`29:A587`](../native-code/x2/x2-shared-29a587.md) | `14A587` | Violen, three round trips before calling the weapon back | 12 | 116/116 | 8/8 | [3](../native-code/x2/x2-shared-29a587.md#open-questions) |
| [`29:A75A`](../native-code/x2/x2-shared-29a75a.md) | `14A75A` | Violen, sixty-visit freeze and roaming Hunter retirement | 6 | 81/81 | 7/7 | [3](../native-code/x2/x2-shared-29a75a.md#open-questions) |
| [`29:A86F`](../native-code/x2/x2-shared-29a86f.md) | `14A86F` | Violen, player ground gate and fortress clear after common victory | 2 | 10/10 | 2/2 | [3](../native-code/x2/x2-shared-29a86f.md#open-questions) |
| [`29:A8D5`](../native-code/x2/x2-shared-29ae4b.md) | `14A8D5` | Violen weapon attachment refresh from the linked body | 1 | 18/18 | n/a | [2](../native-code/x2/x2-shared-29ae4b.md#open-questions) |
| [`29:A904`](../native-code/x2/x2-shared-29a923.md) | `14A904` | Violen, linear throw velocity, floor reflection and side impact | 7 | 71/71 | 7/7 | [3](../native-code/x2/x2-shared-29a923.md#open-questions) |
| [`29:A9A0`](../native-code/x2/x2-shared-29a9a0.md) | `14A9A0` | Violen, one velocity solve and a distance check before each return step | 4 | 48/48 | 2/2 | [3](../native-code/x2/x2-shared-29a9a0.md#open-questions) |
| [`29:A9BE`](../native-code/x2/x2-shared-29a9dd.md) | `14A9BE` | Violen, arc sectors, reverse rate and contact priority | 9 | 91/91 | 8/8 | [3](../native-code/x2/x2-shared-29a9dd.md#open-questions) |
| [`29:AA97`](../native-code/x2/x2-shared-29aa97.md) | `14AA97` | Violen, detached victory weapon on alternating display visits | 1 | 6/6 | 1/1 | [2](../native-code/x2/x2-shared-29aa97.md#open-questions) |
| [`29:AD11`](../native-code/x2/x2-shared-29ad11.md) | `14AD11` | Violen, five impact particles and the deferred random draws | 1 | 45/45 | 6/6 | [3](../native-code/x2/x2-shared-29ad11.md#open-questions) |
| [`29:B41F`](../native-code/x2/x2-shared-29b41f.md) | `14B41F` | Capsule hologram, three visible visits and one hidden transfer path | 4 | 26/26 | 4/4 | [3](../native-code/x2/x2-shared-29b41f.md#open-questions) |
| [`29:B48A`](../native-code/x2/x2-shared-29b571.md) | `14B48A` | Capsule portrait allocation, slot order and mouth changes | 1 | 71/71 | 9/9 | [3](../native-code/x2/x2-shared-29b571.md#open-questions) |
| [`29:B4BE`](../native-code/x2/x2-shared-29b4be.md) | `14B4BE` | Capsule hologram, mouth transition and idle text-slot latch | 4 | 13/13 | 2/2 | [3](../native-code/x2/x2-shared-29b4be.md#open-questions) |
| [`29:BAD6`](../native-code/x2/x2-shared-29bad6.md) | `14BAD6` | Zero replacement, exact camera gate and 32-step boss meter | 4 | 66/66 | 9/9 | [3](../native-code/x2/x2-shared-29bad6.md#open-questions) |
| [`29:BCF7`](../native-code/x2/x2-shared-29bcf7.md) | `14BCF7` | Zero combat, reflection priority and one-HP exit | 5 | 61/61 | 9/9 | [3](../native-code/x2/x2-shared-29bcf7.md#open-questions) |
| [`29:BD94`](../native-code/x2/x2-shared-29bd94.md) | `14BD94` | Zero idle decision, global alignment and byte-sized horizontal thresholds | 3 | 67/67 | 10/10 | [3](../native-code/x2/x2-shared-29bd94.md#open-questions) |
| [`29:BEF6`](../native-code/x2/x2-shared-29bef6.md) | `14BEF6` | Zero dash, temporary grab profile and attachment before wall correction | 3 | 75/75 | 9/9 | [3](../native-code/x2/x2-shared-29bef6.md#open-questions) |
| [`29:BFB9`](../native-code/x2/x2-shared-29bfb9.md) | `14BFB9` | Zero high-target approach and one-time fortress map change | 2 | 26/26 | 4/4 | [2](../native-code/x2/x2-shared-29bfb9.md#open-questions) |
| [`29:C10B`](../native-code/x2/x2-shared-29c10b.md) | `14C10B` | Complete parts, three scene effects and a bounded eight-fragment burst | 7 | 96/96 | 5/5 | [3](../native-code/x2/x2-shared-29c10b.md#open-questions) |
| [`29:C224`](../native-code/x2/x2-shared-29c224.md) | `14C224` | Zero reunion, two windows and entry to the shared exit | 3 | 28/28 | 2/2 | [2](../native-code/x2/x2-shared-29c224.md#open-questions) |
| [`29:C2E4`](../native-code/x2/x2-shared-29c2e4.md) | `14C2E4` | Zero, six shared actions from approach through release | 7 | 87/87 | 5/5 | [3](../native-code/x2/x2-shared-29c2e4.md#open-questions) |
| [`29:C3F1`](../native-code/x2/x2-shared-29c740.md) | `14C3F1` | Zero scene post-action trail and its 24 upward steps | 1 | 49/49 | 4/4 | [3](../native-code/x2/x2-shared-29c740.md#open-questions) |
| [`29:C447`](../native-code/x2/x2-shared-29c447.md) | `14C447` | Zero, post-combat player rendezvous and approach reversal | 4 | 67/67 | 4/4 | [3](../native-code/x2/x2-shared-29c447.md#open-questions) |
| [`29:C7A7`](../native-code/x2/x2-shared-29c7a7.md) | `14C7A7` | Zero encounter and alternate scene use different animation and projectile clocks | 1 | 521/560 | 42/52 | [4](../native-code/x2/x2-shared-29c7a7.md#open-questions) |
| [`29:CF25`](../native-code/x2/x2-shared-2ad9df.md) | `14CF25` | Long movement bridge for projectile $2C and conversion timing | 1 | 19/19 | 2/2 | [3](../native-code/x2/x2-shared-2ad9df.md#open-questions) |
| [`29:CFF2`](../native-code/x2/x2-shared-29d2f1.md) | `14CFF2` | Magnetic field links, ordered release and a width-dependent timer after exhaustion | 1 | 101/101 | 9/9 | [3](../native-code/x2/x2-shared-29d2f1.md#open-questions) |
| [`29:D020`](../native-code/x2/x2-shared-29d2da.md) | `14D020` | Magnetic field restoration copies three neutral colors on both release paths | 1 | 47/47 | 2/2 | [3](../native-code/x2/x2-shared-29d2da.md#open-questions) |

## Banco 2A

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`2A:A8BE`](../native-code/x2/x2-shared-08b334.md) | `1528BE` | Slidame ladder approaches before and after the foreground closes | 13 | 89/89 | 16/18 | [6](../native-code/x2/x2-shared-08b334.md#open-questions) |
| [`2A:A8EF`](../native-code/x2/x2-shared-2aa8f2.md) | `1528EF` | Pararoid S-38 tube queue and scroll limits | 13 | 155/155 | 8/11 | [6](../native-code/x2/x2-shared-2aa8f2.md#open-questions) |
| [`2A:AD17`](../native-code/x2/x2-shared-2aad17.md) | `152D17` | Stage Select short transfers copy literal bytes using a masked selector | 1 | 41/41 | 2/2 | [2](../native-code/x2/x2-shared-2aad17.md#open-questions) |
| [`2A:AEFA`](../native-code/x2/x2-shared-2aaefa.md) | `152EFA` | Stage Select map, five palette bands and repeated endpoint transfers | 3 | 28/28 | 1/1 | [3](../native-code/x2/x2-shared-2aaefa.md#open-questions) |
| [`2A:C082`](../native-code/x2/x2-shared-2ac082.md) | `154082` | Defeat setup, actor scheduling and player requests | 0 | 649/659 | 72/79 | [2](../native-code/x2/x2-shared-2ac082.md#open-questions) |
| [`2A:C12A`](../native-code/x2/x2-shared-15f9d3.md) | `15412A` | Request and position draws for the auxiliary boss effect | 2 | 49/49 | 2/2 | [3](../native-code/x2/x2-shared-15f9d3.md#open-questions) |
| [`2A:CAEF`](../native-code/x2/x2-shared-2acaef.md) | `154AEF` | Installer selector calls, lock countdown and the bank-$2A return paths | 0 | 148/483 | 9/45 | [4](../native-code/x2/x2-shared-2acaef.md#open-questions) |
| [`2A:D101`](../native-code/x2/x2-shared-2ad101.md) | `155101` | Sigma Virus admission, forced player walk and delayed gate | 4 | 19/19 | 1/1 | [3](../native-code/x2/x2-shared-2ad101.md#open-questions) |
| [`2A:D127`](../native-code/x2/x2-shared-2adcb8.md) | `155127` | Sigma Virus hit response, temporary damage row and mosaic clock | 3 | 110/110 | 13/13 | [3](../native-code/x2/x2-shared-2adcb8.md#open-questions) |
| [`2A:D1ED`](../native-code/x2/x2-shared-2ad1ed.md) | `1551ED` | Sigma Virus activation ramp, receiver release and first action | 5 | 53/53 | 4/4 | [3](../native-code/x2/x2-shared-2ad1ed.md#open-questions) |
| [`2A:D674`](../native-code/x2/x2-shared-2ad674.md) | `155674` | Sigma Virus defeat, nonzero palette gate and final progression handoff | 12 | 168/168 | 17/17 | [7](../native-code/x2/x2-shared-2ad674.md#open-questions) |
| [`2A:D679`](../native-code/x2/x2-shared-2ad8eb.md) | `155679` | Two alternating effect regions at Sigma Virus defeat | 1 | 54/54 | 4/4 | [3](../native-code/x2/x2-shared-2ad8eb.md#open-questions) |
| [`2A:DA71`](../native-code/x2/x2-shared-2ada71.md) | `155A71` | Sigma Virus three-channel return to phase zero | 30 | 375/612 | 17/38 | [3](../native-code/x2/x2-shared-2ada71.md#open-questions) |
| [`2A:DA86`](../native-code/x2/x2-shared-2ada86.md) | `155A86` | Sigma Virus color shadows, HDMA preparation and alternate windows | 2 | 66/66 | n/a | [3](../native-code/x2/x2-shared-2ada86.md#open-questions) |
| [`2A:DBD3`](../native-code/x2/x2-shared-2adbd3.md) | `155BD3` | Sigma Virus post-command coordinate additions and paired launch | 1 | 11/11 | n/a | [3](../native-code/x2/x2-shared-2adbd3.md#open-questions) |
| [`2A:DF85`](../native-code/x2/x2-shared-2adf85.md) | `155F85` | Neo Sigma entry effect, room setup and player positioning | 7 | 81/81 | 8/8 | [3](../native-code/x2/x2-shared-2adf85.md#open-questions) |
| [`2A:E053`](../native-code/x2/x2-shared-2ae053.md) | `156053` | Neo Sigma emergence, color controls and paired projectile barrier | 1 | 15/15 | 1/1 | [3](../native-code/x2/x2-shared-2ae053.md#open-questions) |
| [`2A:E0DE`](../native-code/x2/x2-shared-2ae0de.md) | `1560DE` | Neo Sigma window return, health publication and exact fill condition | 4 | 21/21 | 1/1 | [3](../native-code/x2/x2-shared-2ae0de.md#open-questions) |
| [`2A:E27F`](../native-code/x2/x2-shared-2ae5e4.md) | `15627F` | Neo Sigma approach limits the stored rightward speed after moving | 1 | 41/41 | 4/4 | [3](../native-code/x2/x2-shared-2ae5e4.md#open-questions) |
| [`2A:E3D7`](../native-code/x2/x2-shared-2ae3d7.md) | `1563D7` | Neo Sigma wall contact, reversal and landing redispatch | 3 | 33/33 | 3/3 | [4](../native-code/x2/x2-shared-2ae3d7.md#open-questions) |
| [`2A:E589`](../native-code/x2/x2-shared-2add04.md) | `156589` | Sigma Virus BG3 mask, scroll window and hidden intervals | 8 | 178/188 | 14/15 | [4](../native-code/x2/x2-shared-2add04.md#open-questions) |
| [`2A:E6BA`](../native-code/x2/x2-shared-2ae6ba.md) | `1566BA` | Neo Sigma switches five contact and terrain descriptor pairs | 4 | 276/283 | 22/24 | [5](../native-code/x2/x2-shared-2ae6ba.md#open-questions) |
| [`2A:E6C8`](../native-code/x2/x2-shared-2ae6c8.md) | `1566C8` | Neo Sigma paired palette copies with two offset sources | 3 | 38/38 | 1/1 | [2](../native-code/x2/x2-shared-2ae6c8.md#open-questions) |
| [`2A:F1C4`](../native-code/x2/x2-shared-2af1cf.md) | `1571C4` | Stage 03 checkpoint 4 from actor admission to the player completion signal | 8 | 37/37 | 4/4 | [4](../native-code/x2/x2-shared-2af1cf.md#open-questions) |
| [`2A:F334`](../native-code/x2/x2-shared-2af4f3.md) | `157334` | Opening actor $43 periodic children and the linked phase-six request | 2 | 117/117 | 12/12 | [3](../native-code/x2/x2-shared-2af4f3.md#open-questions) |

## Banco 2F

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`2F:F6C1`](../native-code/x2/x2-shared-02c11b.md) | `17F6C1` | Refleczer destruction selects type-one ID $37 before the shared allocator | 1 | 31/31 | 2/2 | [3](../native-code/x2/x2-shared-02c11b.md#open-questions) |
| [`2F:F887`](../native-code/x2/x2-shared-2ffb34.md) | `17F887` | Type $6B role $0C, paired red additions and release | 3 | 42/42 | 2/2 | [3](../native-code/x2/x2-shared-2ffb34.md#open-questions) |
| [`2F:F91B`](../native-code/x2/x2-shared-2ff91b.md) | `17F91B` | Stage 05/7 role zero, three flashes per exit poll | 7 | 52/52 | 5/5 | [3](../native-code/x2/x2-shared-2ff91b.md#open-questions) |
| [`2F:FA40`](../native-code/x2/x2-shared-2ffa40.md) | `17FA40` | Stage 05/7 role six, 61-visit shake cadence | 2 | 29/29 | 4/4 | [2](../native-code/x2/x2-shared-2ffa40.md#open-questions) |
| [`2F:FA80`](../native-code/x2/x2-shared-2ffa80.md) | `17FA80` | Stage 03/5 role eight, timer groups and a repeating palette sweep | 5 | 53/53 | 8/8 | [2](../native-code/x2/x2-shared-2ffa80.md#open-questions) |
| [`2F:FAF6`](../native-code/x2/x2-shared-2ffaf6.md) | `17FAF6` | Stage 03/5 role ten, eight short palette updates independent of the exit signal | 3 | 28/28 | 2/2 | [2](../native-code/x2/x2-shared-2ffaf6.md#open-questions) |
| [`2F:FB93`](../native-code/x2/x2-shared-2ffb93.md) | `17FB93` | Zero part flags, approach and three launch markers in the fixed scene | 6 | 87/87 | 7/7 | [3](../native-code/x2/x2-shared-2ffb93.md#open-questions) |
| [`2F:FC72`](../native-code/x2/x2-shared-2ffc72.md) | `17FC72` | Two followers track the same actor but draw on different visits | 3 | 39/39 | 3/3 | [2](../native-code/x2/x2-shared-2ffc72.md#open-questions) |
| [`2F:FCB8`](../native-code/x2/x2-shared-2ffcb8.md) | `17FCB8` | Three fixed launch slots use a pre-motion removal test | 1 | 45/45 | 4/4 | [3](../native-code/x2/x2-shared-2ffcb8.md#open-questions) |
| [`2F:FD1D`](../native-code/x2/x2-shared-2ffd1d.md) | `17FD1D` | The seven-step scene palette signals completion only on the seventh copy | 1 | 35/35 | 4/4 | [3](../native-code/x2/x2-shared-2ffd1d.md#open-questions) |
| [`2F:FD7A`](../native-code/x2/x2-shared-2ffd7a.md) | `17FD7A` | Type $6B palette lookup and shared descending word copy | 4 | 45/45 | 1/1 | [2](../native-code/x2/x2-shared-2ffd7a.md#open-questions) |

## Banco 80

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`80:CEAB`](../native-code/x2/x2-pool-f90d-11.md) | `004EAB` | Charged Bubble Splash emitter, child reservation and final orbit step | 0 | 288/373 | 20/40 | [3](../native-code/x2/x2-pool-f90d-11.md#open-questions) |
| [`80:CEAB`](../native-code/x2/x2-pool-f90d-16.md) | `004EAB` | Charged Magnet Mine, projectile attraction and Giga Crush meter conversion | 1 | 725/909 | 80/143 | [4](../native-code/x2/x2-pool-f90d-16.md#open-questions) |
| [`80:CEAB`](../native-code/x2/x2-pool-f9ea-00.md) | `004EAB` | Giga Crush pool $F9EA ID zero, corner followers and rising slots | 0 | 449/609 | 40/55 | [5](../native-code/x2/x2-pool-f9ea-00.md#open-questions) |
| [`80:CEB0`](../native-code/x2/x2-pool-f90d-25.md) | `004EB0` | Vehicle release creates weapon $25 | 0 | 361/445 | 37/54 | [3](../native-code/x2/x2-pool-f90d-25.md#open-questions) |
| [`80:CEBD`](../native-code/x2/x2-pool-f9ea-09.md) | `004EBD` | Auxiliary pool $09 Shoryuken trail emission and retirement | 0 | 321/404 | 23/35 | [4](../native-code/x2/x2-pool-f9ea-09.md#open-questions) |
| [`80:CECA`](../native-code/x2/x2-actor-cannon-driver.md) | `004ECA` | Cannon Driver firing order and projectile slot reuse | 8 | 509/756 | 27/55 | [5](../native-code/x2/x2-actor-cannon-driver.md#open-questions) |
| [`80:CECA`](../native-code/x2/x2-pool-fa37-03.md) | `004ECA` | Hanged Reploid surviving-head projectile, hostile ID $03 | 0 | 386/407 | 35/45 | [3](../native-code/x2/x2-pool-fa37-03.md#open-questions) |
| [`80:CECA`](../native-code/x2/x2-pool-fa37-21.md) | `004ECA` | Rideroid G pilot projectile $21, release, visibility and player contact | 0 | 313/383 | 39/54 | [4](../native-code/x2/x2-pool-fa37-21.md#open-questions) |
| [`80:CECA`](../native-code/x2/x2-pool-fa37-23.md) | `004ECA` | Morph Moth scatter $23, pre-move dust, collision and the two camera windows | 0 | 626/778 | 73/91 | [4](../native-code/x2/x2-pool-fa37-23.md#open-questions) |
| [`80:CECA`](../native-code/x2/x2-pool-fa37-24.md) | `004ECA` | Magna Quartz projectile timing, terrain rebounds and short-lived trail | 2 | 834/1.130 | 80/108 | [8](../native-code/x2/x2-pool-fa37-24.md#open-questions) |
| [`80:CECA`](../native-code/x2/x2-pool-fa37-26.md) | `004ECA` | Serges projectile $26 in the $1318 pool, shot cadence and camera retirement | 3 | 578/633 | 53/71 | [4](../native-code/x2/x2-pool-fa37-26.md#open-questions) |
| [`80:CECA`](../native-code/x2/x2-pool-fa37-2f.md) | `004ECA` | Projectile $2F from stage 05 actor $67, paired spawners and completion signals | 2 | 515/539 | 42/48 | [5](../native-code/x2/x2-pool-fa37-2f.md#open-questions) |
| [`80:CED4`](../native-code/x2/x2-pool-fa37-1a.md) | `004ED4` | Flame Stag followers and the two projectile trajectories | 0 | 535/855 | 40/72 | [3](../native-code/x2/x2-pool-fa37-1a.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-01.md) | `004F2F` | CF-0 linked type 1 $01 records, defeat pulses and release order | 0 | 675/709 | 40/48 | [4](../native-code/x2/x2-pool-f653-01.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-06.md) | `004F2F` | Type 1 ID $06 returns immediately in both object passes | 0 | 321/344 | 25/31 | [4](../native-code/x2/x2-pool-f653-06.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-0e.md) | `004F2F` | Player-state bursts into type 1 $0E with increasing turn intervals | 0 | 253/356 | 21/29 | [4](../native-code/x2/x2-pool-f653-0e.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-18.md) | `004F2F` | Type 1 selector $18 watches the player and samples collision code $0E | 0 | 206/423 | 17/47 | [3](../native-code/x2/x2-pool-f653-18.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-27.md) | `004F2F` | Stage 06 fixed-color cycle and duplicate suppression | 0 | 93/189 | 11/21 | [3](../native-code/x2/x2-pool-f653-27.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-29.md) | `004F2F` | Type 1 ID $29 randomized horizontal offset and marker-limited drift | 0 | 177/231 | 11/14 | [2](../native-code/x2/x2-pool-f653-29.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-33.md) | `004F2F` | Type 1 $33 activation windows, duplicate suppression and program clocks | 0 | 263/263 | 28/28 | [3](../native-code/x2/x2-pool-f653-33.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-3d.md) | `004F2F` | Family 1 ID $3D and the three Hunter position flags | 0 | 421/444 | 27/38 | [2](../native-code/x2/x2-pool-f653-3d.md#open-questions) |
| [`80:CF2F`](../native-code/x2/x2-pool-f653-3e.md) | `004F2F` | Family 1 ID $3E controls half-speed BG3 scrolling | 0 | 167/186 | 16/19 | [2](../native-code/x2/x2-pool-f653-3e.md#open-questions) |
| [`80:CFA1`](../native-code/x2/x2-pool-f59a-03.md) | `004FA1` | Slidame moving field contacts and side handshakes | 20 | 398/401 | 37/43 | [9](../native-code/x2/x2-pool-f59a-03.md#open-questions) |
| [`80:CFA1`](../native-code/x2/x2-pool-f59a-0a.md) | `004FA1` | Type 0 ID $0A and the stage 02 lightning chain | 0 | 122/324 | 10/35 | [3](../native-code/x2/x2-pool-f59a-0a.md#open-questions) |
| [`80:CFA1`](../native-code/x2/x2-pool-f59a-0c.md) | `004FA1` | Family 0 $0C falling record, grip gate and ten-fragment retirement | 0 | 278/377 | 23/30 | [3](../native-code/x2/x2-pool-f59a-0c.md#open-questions) |
| [`80:CFA1`](../native-code/x2/x2-pool-f59a-0f.md) | `004FA1` | Stage 03 paired overlap gates and three-step map changes | 0 | 166/271 | 14/25 | [3](../native-code/x2/x2-pool-f59a-0f.md#open-questions) |
| [`80:CFA1`](../native-code/x2/x2-pool-f59a-12.md) | `004FA1` | Stage 04 type 0 selector $12 platform, rider transfer and timed descent | 0 | 103/261 | 12/25 | [3](../native-code/x2/x2-pool-f59a-12.md#open-questions) |
| [`80:CFA1`](../native-code/x2/x2-pool-f59a-13.md) | `004FA1` | Morph Moth thread head and strand allocation | 0 | 257/300 | 19/23 | [4](../native-code/x2/x2-pool-f59a-13.md#open-questions) |
| [`80:CFA1`](../native-code/x2/x2-pool-f59a-15.md) | `004FA1` | Type 0 $15 and the stage $05 falling column controller | 0 | 369/374 | 25/34 | [2](../native-code/x2/x2-pool-f59a-15.md#open-questions) |
| [`80:CFA7`](../native-code/x2/x2-pool-f59a-04.md) | `004FA7` | Placed and dropped extra lives | 0 | 53/226 | 7/33 | [3](../native-code/x2/x2-pool-f59a-04.md#open-questions) |
| [`80:D001`](../native-code/x2/x2-pool-f59a-17.md) | `005001` | Four moving supports summoned by the stage $0A controller | 0 | 266/474 | 17/34 | [3](../native-code/x2/x2-pool-f59a-17.md#open-questions) |
| [`80:D001`](../native-code/x2/x2-pool-f59a-18.md) | `005001` | Stage 05 completion count and ordered slot requests | 0 | 185/250 | 16/28 | [3](../native-code/x2/x2-pool-f59a-18.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-02.md) | `005008` | Type 1 ID $02, shared short-lived effects and the body explosion | 0 | 266/280 | 22/22 | [4](../native-code/x2/x2-pool-f653-02.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-09.md) | `005008` | Type 1 ID $09 stationary and decelerating effects | 0 | 214/237 | 23/29 | [5](../native-code/x2/x2-pool-f653-09.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-0a.md) | `005008` | Stage 00 player landing and delayed stage-effect release | 11 | 423/423 | 33/34 | [4](../native-code/x2/x2-pool-f653-0a.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-0b.md) | `005008` | Player-linked effect $0B, ground and air dash sparks in the small-slot pool | 0 | 234/250 | 22/26 | [4](../native-code/x2/x2-pool-f653-0b.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-0c.md) | `005008` | Small $0C water splashes, rising bubbles and allocation cadence | 0 | 286/593 | 20/63 | [4](../native-code/x2/x2-pool-f653-0c.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-0f.md) | `005008` | Hanged Reploid support and eight-update motion cycle | 0 | 308/360 | 19/29 | [5](../native-code/x2/x2-pool-f653-0f.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-14.md) | `005008` | Six-way type 1 controller with paired crossing and delayed bursts | 21 | 617/649 | 38/46 | [2](../native-code/x2/x2-pool-f653-14.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-15.md) | `005008` | Scene follower linked 28 pixels above its parent | 0 | 288/293 | 21/25 | [3](../native-code/x2/x2-pool-f653-15.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-16.md) | `005008` | Pararoid S-38 paired emitters and transient type $16 | 7 | 353/353 | 23/25 | [4](../native-code/x2/x2-pool-f653-16.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-19.md) | `005008` | Stage 02 weather queue, duplicate control and player displacement | 6 | 913/958 | 75/90 | [3](../native-code/x2/x2-pool-f653-19.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-1a.md) | `005008` | Type 1 ID $1A movement under the stage 01 magnetic field | 0 | 309/495 | 23/50 | [3](../native-code/x2/x2-pool-f653-1a.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-1c.md) | `005008` | Bubble Crab creates small-slot ID $1C for a moving level and two transient variants | 1 | 255/296 | 17/22 | [5](../native-code/x2/x2-pool-f653-1c.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-1f.md) | `005008` | X2 family 1 ID $1F linked actors, eight selectors and inherited state | 1 | 352/919 | 30/73 | [4](../native-code/x2/x2-pool-f653-1f.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-20.md) | `005008` | BG3 waterline bands and duplicate suppression | 1 | 180/180 | 22/22 | [9](../native-code/x2/x2-pool-f653-20.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-24.md) | `005008` | Overdrive Ostrich type 1 children, two rise rates and a timed follower | 0 | 313/313 | 20/23 | [3](../native-code/x2/x2-pool-f653-24.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-26.md) | `005008` | Flame Stag trail companion and shared volley gate | 0 | 262/262 | 20/23 | [2](../native-code/x2/x2-pool-f653-26.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-28.md) | `005008` | Stage 07 alternating scroll bands | 0 | 193/196 | 17/21 | [2](../native-code/x2/x2-pool-f653-28.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-2c.md) | `005008` | Linked Rideroid effects and terminal marker timing | 0 | 181/217 | 14/19 | [3](../native-code/x2/x2-pool-f653-2c.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-2e.md) | `005008` | Morph Moth thread extension and the terminal return at $03:E8B9 | 0 | 273/336 | 16/24 | [3](../native-code/x2/x2-pool-f653-2e.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-2f.md) | `005008` | Stage 07 scene scroll bands and duplicate admission | 0 | 165/167 | 13/14 | [2](../native-code/x2/x2-pool-f653-2f.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-31.md) | `005008` | Rising effect shared by dash and actor emitters | 0 | 280/332 | 18/32 | [3](../native-code/x2/x2-pool-f653-31.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-32.md) | `005008` | Stage 07 overlay admission, scroll and retirement | 0 | 136/197 | 15/23 | [3](../native-code/x2/x2-pool-f653-32.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-34.md) | `005008` | Violen family 1 ID $34 and the seven links between body and weapon | 0 | 392/400 | 18/21 | [4](../native-code/x2/x2-pool-f653-34.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-36.md) | `005008` | Stage $03 camera convergence and ID $36 handoff | 2 | 270/300 | 25/35 | [3](../native-code/x2/x2-pool-f653-36.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-38.md) | `005008` | Family 1 record $38 and its dynamic creation path | 0 | 139/367 | 16/30 | [3](../native-code/x2/x2-pool-f653-38.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-39.md) | `005008` | Capsule bursts, random velocity and delayed small-slot release | 0 | 148/302 | 12/23 | [2](../native-code/x2/x2-pool-f653-39.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-3a.md) | `005008` | Type one $3A effects produced by body $4C and its projectile $24 | 0 | 172/633 | 17/41 | [3](../native-code/x2/x2-pool-f653-3a.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-3b.md) | `005008` | Item Tracer target activation and camera release | 0 | 415/443 | 33/37 | [5](../native-code/x2/x2-pool-f653-3b.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-3f.md) | `005008` | Type 1 $3F and its seven dynamic subtypes | 0 | 385/385 | 22/24 | [3](../native-code/x2/x2-pool-f653-3f.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-42.md) | `005008` | X2 $F653 selector $42, upward drift and a fixed parent orbit | 0 | 349/357 | 19/28 | [3](../native-code/x2/x2-pool-f653-42.md#open-questions) |
| [`80:D008`](../native-code/x2/x2-pool-f653-44.md) | `005008` | Selector $44 in the $F653 directory, player action $64 and the linked follower | 0 | 224/233 | 18/22 | [4](../native-code/x2/x2-pool-f653-44.md#open-questions) |
| [`80:D00E`](../native-code/x2/x2-pool-f653-17.md) | `00500E` | Linked lifetime and a rising water probe | 0 | 40/109 | 6/11 | [3](../native-code/x2/x2-pool-f653-17.md#open-questions) |
| [`80:D00E`](../native-code/x2/x2-pool-f653-1d.md) | `00500E` | Type 1 $1D and the CF-0 completion signal | 0 | 266/268 | 15/18 | [2](../native-code/x2/x2-pool-f653-1d.md#open-questions) |
| [`80:D00E`](../native-code/x2/x2-pool-f653-2d.md) | `00500E` | Morph Moth thread link projection | 0 | 319/378 | 14/23 | [4](../native-code/x2/x2-pool-f653-2d.md#open-questions) |
| [`80:D00E`](../native-code/x2/x2-pool-f653-35.md) | `00500E` | Stage 07 vehicle placement and boarding | 0 | 230/237 | 11/21 | [3](../native-code/x2/x2-pool-f653-35.md#open-questions) |
| [`80:D05E`](../native-code/x2/x2-event-06.md) | `00505E` | Intro five-item batches and delayed group activation | 0 | 319/355 | 17/28 | [3](../native-code/x2/x2-event-06.md#open-questions) |
| [`80:D05E`](../native-code/x2/x2-event-09.md) | `00505E` | Checkpoint-zero burst and child attachment checks | 0 | 130/198 | 11/21 | [3](../native-code/x2/x2-event-09.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-05.md) | `0050A0` | Weapon slot $05, eight-step flight and reflected return | 0 | 428/537 | 47/61 | [4](../native-code/x2/x2-pool-f90d-05.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-06.md) | `0050A0` | Dash Buster admission, reflected motion and two impact states | 0 | 641/727 | 73/100 | [5](../native-code/x2/x2-pool-f90d-06.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-08.md) | `0050A0` | Normal Bubble Splash shot lifecycle and slot mask | 0 | 756/833 | 67/100 | [5](../native-code/x2/x2-pool-f90d-08.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-0a.md) | `0050A0` | Spin Wheel $0A saves its movement state across impacts and links to a dust slot | 0 | 365/766 | 22/69 | [3](../native-code/x2/x2-pool-f90d-0a.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-0d.md) | `0050A0` | Magnet Mine steering, attachment and chain reaction | 0 | 417/540 | 44/81 | [3](../native-code/x2/x2-pool-f90d-0d.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-0e.md) | `0050A0` | Speed Burner shot $0E, ground child and underwater alias $23 | 0 | 306/594 | 30/76 | [3](../native-code/x2/x2-pool-f90d-0e.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-0f.md) | `0050A0` | Giga Crush admission, deferred weapon $0F and receiver responses | 0 | 464/517 | 53/77 | [2](../native-code/x2/x2-pool-f90d-0f.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-12.md) | `0050A0` | Charged Silk Shot allocation, release and material branches | 0 | 629/940 | 51/130 | [3](../native-code/x2/x2-pool-f90d-12.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-17.md) | `0050A0` | X2 weapon $17 follows the two charged Speed Burner actions | 0 | 580/746 | 53/105 | [3](../native-code/x2/x2-pool-f90d-17.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-19.md) | `0050A0` | Rabbit Ride Armor attack collision and the $19 to $1A weapon change | 0 | 435/479 | 44/51 | [3](../native-code/x2/x2-pool-f90d-19.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-1d.md) | `0050A0` | X2 purple arm shot $1D with two satellites and six possible trail records | 0 | 565/665 | 43/68 | [4](../native-code/x2/x2-pool-f90d-1d.md#open-questions) |
| [`80:D0A0`](../native-code/x2/x2-pool-f90d-24.md) | `0050A0` | Vehicle shot that inherits its launch frame motion | 0 | 419/495 | 29/45 | [3](../native-code/x2/x2-pool-f90d-24.md#open-questions) |
| [`80:D107`](../native-code/x2/x2-pool-f9ea-05.md) | `005107` | Purple Buster satellite history, pooled readers and delayed retirement | 80 | 413/500 | 25/43 | [6](../native-code/x2/x2-pool-f9ea-05.md#open-questions) |
| [`80:D107`](../native-code/x2/x2-pool-f9ea-07.md) | `005107` | Spin Wheel dust allocation, commands and release | 1 | 260/661 | 15/61 | [5](../native-code/x2/x2-pool-f9ea-07.md#open-questions) |
| [`80:D14D`](../native-code/x2/x2-pool-f9ea-02.md) | `00514D` | Ordinary Sonic Slicer history followers, pool $0B48 ID $02 | 0 | 272/475 | 17/43 | [3](../native-code/x2/x2-pool-f9ea-02.md#open-questions) |
| [`80:D14D`](../native-code/x2/x2-pool-f9ea-06.md) | `00514D` | Pool $F9EA ID $06, free motion and paired followers of weapon $0E | 0 | 115/355 | 9/32 | [4](../native-code/x2/x2-pool-f9ea-06.md#open-questions) |
| [`80:D153`](../native-code/x2/x2-pool-f9ea-01.md) | `005153` | Charge particle allocation, phase gates and exact counter transitions | 1 | 441/462 | 52/70 | [5](../native-code/x2/x2-pool-f9ea-01.md#open-questions) |
| [`80:D153`](../native-code/x2/x2-pool-f9ea-04.md) | `005153` | Player effect $04 from the action-four weapon branch | 0 | 291/430 | 22/43 | [4](../native-code/x2/x2-pool-f9ea-04.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-09.md) | `00515A` | Bubble Crab projectile $09 links, spread and summon shields | 0 | 128/637 | 16/52 | [5](../native-code/x2/x2-pool-fa37-09.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-0b.md) | `00515A` | Crystal Snail burst, capture latch and escape timing | 0 | 532/533 | 51/57 | [4](../native-code/x2/x2-pool-fa37-0b.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-0c.md) | `00515A` | Crystal Snail shot $0C, active counts and the final buffer byte | 0 | 116/314 | 14/33 | [3](../native-code/x2/x2-pool-fa37-0c.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-0f.md) | `00515A` | Projectile $0F from the stage 04 paired actor chain | 0 | 328/592 | 32/59 | [2](../native-code/x2/x2-pool-fa37-0f.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-10.md) | `00515A` | Projectile pool ID $10 and its eight subtype offsets | 7 | 532/1.165 | 27/81 | [3](../native-code/x2/x2-pool-fa37-10.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-12.md) | `00515A` | Sea Canthller bubble launch, velocity capture and expanded contact | 0 | 484/699 | 49/78 | [3](../native-code/x2/x2-pool-fa37-12.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-13.md) | `00515A` | Sea Canthller projectile $13 initial turn, periodic steering and deferred removal | 0 | 158/469 | 10/45 | [4](../native-code/x2/x2-pool-fa37-13.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-19.md) | `00515A` | Stage $02 weather mode eight, linked movement helper and horizontal player displacement | 0 | 550/550 | 60/64 | [6](../native-code/x2/x2-pool-fa37-19.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-1f.md) | `00515A` | Wheel Gator projectile modes, ricochet and surface tracking | 17 | 511/770 | 33/61 | [4](../native-code/x2/x2-pool-fa37-1f.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-27.md) | `00515A` | Serges introduction projectile, camera checks and meter charge | 0 | 802/868 | 78/94 | [5](../native-code/x2/x2-pool-fa37-27.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-29.md) | `00515A` | Aclanda body volleys and head shots in the $FA37 pool | 0 | 129/714 | 12/66 | [3](../native-code/x2/x2-pool-fa37-29.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-2a.md) | `00515A` | Agile Flyer projectile $2A, paired split and tracked horizontal routes | 0 | 175/608 | 13/55 | [2](../native-code/x2/x2-pool-fa37-2a.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-2d.md) | `00515A` | Sigma Virus owns projectile ID $2D as a moving contact column | 0 | 510/690 | 50/72 | [3](../native-code/x2/x2-pool-fa37-2d.md#open-questions) |
| [`80:D15A`](../native-code/x2/x2-pool-fa37-30.md) | `00515A` | Neo Sigma projectile $30 contact, horizontal shot and ordered fan | 3 | 561/867 | 41/72 | [4](../native-code/x2/x2-pool-fa37-30.md#open-questions) |
| [`80:D1AA`](../native-code/x2/x2-pool-fa37-14.md) | `0051AA` | Magna Centipede projectile $14 with mirrored launch offsets and a timed steering window | 0 | 245/421 | 29/50 | [3](../native-code/x2/x2-pool-fa37-14.md#open-questions) |
| [`80:D1BA`](../native-code/x2/x2-pool-fa37-18.md) | `0051BA` | Agile projectile launch heights and marker-controlled flight | 0 | 425/427 | 44/48 | [3](../native-code/x2/x2-pool-fa37-18.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-02.md) | `0051C1` | Camera-gated transfer controller with paired subtypes | 0 | 168/174 | 9/12 | [4](../native-code/x2/x2-actor-02.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-09.md) | `0051C1` | Scriver type 3 ID $09, variant dispatch, drill and hop lifecycle | 0 | 107/490 | 8/51 | [5](../native-code/x2/x2-actor-09.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-0f.md) | `0051C1` | Type 3 actor $0F player displacement, channel response and two launch profiles | 0 | 310/401 | 23/44 | [4](../native-code/x2/x2-actor-0f.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-31.md) | `0051C1` | Stage 04 moving hazard and paired command receiver | 0 | 88/424 | 4/35 | [4](../native-code/x2/x2-actor-31.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-41.md) | `0051C1` | Stage $05 falling map blocks, type 3 ID $41 and type 0 owner $15 | 0 | 408/413 | 30/39 | [4](../native-code/x2/x2-actor-41.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-42.md) | `0051C1` | Wheel Gator stage barrier and four-column demolition | 0 | 302/453 | 28/38 | [3](../native-code/x2/x2-actor-42.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-46.md) | `0051C1` | Actor $46 and the stage 07 foreground changes | 0 | 237/320 | 23/29 | [2](../native-code/x2/x2-actor-46.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-48.md) | `0051C1` | Stage 07 segmented surface and contact checks | 0 | 33/475 | 2/28 | [3](../native-code/x2/x2-actor-48.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-4c.md) | `0051C1` | Magna Quartz mobile actor, two-stage shutdown and projectile handoff | 1 | 287/853 | 22/53 | [4](../native-code/x2/x2-actor-4c.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-4d.md) | `0051C1` | Capsule admission, stage 7 state and Shoryuken routing | 0 | 147/654 | 15/60 | [6](../native-code/x2/x2-actor-4d.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-50.md) | `0051C1` | Batton Bone wake range, pursuit and ceiling return | 0 | 268/494 | 28/50 | [7](../native-code/x2/x2-actor-50.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-63.md) | `0051C1` | Actor $63 in the Serges Tank encounter | 4 | 489/809 | 19/58 | [9](../native-code/x2/x2-actor-63.md#open-questions) |
| [`80:D1C1`](../native-code/x2/x2-actor-sea-canthller.md) | `0051C1` | Sea Canthller part allocation, breakage and drifting debris | 0 | 300/505 | 21/41 | [3](../native-code/x2/x2-actor-sea-canthller.md#open-questions) |
| [`80:D1C3`](../native-code/x2/x2-actor-01.md) | `0051C3` | Type 3 actor $01 and its linked segments | 0 | 43/357 | 4/31 | [5](../native-code/x2/x2-actor-01.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-0e.md) | `005211` | Gigantic Mechaniloid CF-0, six linked roles and defeat gates | 4 | 1.645/2.126 | 94/151 | [5](../native-code/x2/x2-actor-0e.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-1c.md) | `005211` | Greenhouse platform group, rider motion and BG2 scroll | 0 | 172/301 | 17/36 | [3](../native-code/x2/x2-actor-1c.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-20.md) | `005211` | Weapon hits that request weather changes | 2 | 453/453 | 42/47 | [5](../native-code/x2/x2-actor-20.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-25.md) | `005211` | Bubble Crab summons, individual shields and the transition from ascent to pursuit | 0 | 58/384 | 3/23 | [5](../native-code/x2/x2-actor-25.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-2e.md) | `005211` | Stage 04 rising hazard, camera control and linked children | 0 | 365/673 | 16/52 | [3](../native-code/x2/x2-actor-2e.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-43.md) | `005211` | Raider Killer introduction and scanner fragment handshake | 2 | 590/590 | 52/54 | [6](../native-code/x2/x2-actor-43.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-51.md) | `005211` | Crystal Block $51, four moving solids and stage $06 terrain changes | 0 | 365/674 | 21/49 | [5](../native-code/x2/x2-actor-51.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-54.md) | `005211` | Alarm and proximity paths for falling floor blocks | 0 | 120/277 | 5/19 | [3](../native-code/x2/x2-actor-54.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-62.md) | `005211` | Lift Platform boarding, route changes and helper lifetime | 0 | 132/409 | 15/40 | [7](../native-code/x2/x2-actor-62.md#open-questions) |
| [`80:D211`](../native-code/x2/x2-actor-66.md) | `005211` | Stage $07 large drillable receiver, ID $66, and its type 1 children | 0 | 273/349 | 20/31 | [7](../native-code/x2/x2-actor-66.md#open-questions) |
| [`80:D21B`](../native-code/x2/x2-actor-4b.md) | `00521B` | Morph Moth adult handoff, wing link, scatter, beam and defeat | 1 | 441/1.126 | 28/91 | [4](../native-code/x2/x2-actor-4b.md#open-questions) |
| [`80:D21B`](../native-code/x2/x2-actor-5b.md) | `00521B` | Aclanda body, linked head and allocation failures | 0 | 85/604 | 3/44 | [4](../native-code/x2/x2-actor-5b.md#open-questions) |
| [`80:D21B`](../native-code/x2/x2-actor-64.md) | `00521B` | Single-cell breakable and its four debris requests | 0 | 385/451 | 32/42 | [4](../native-code/x2/x2-actor-64.md#open-questions) |
| [`80:D21B`](../native-code/x2/x2-shared-03cd05.md) | `00521B` | Ice block map updates at the current integer position | 0 | 483/813 | 36/75 | [2](../native-code/x2/x2-shared-03cd05.md#open-questions) |
| [`80:D221`](../native-code/x2/x2-actor-15.md) | `005221` | Pararoid S-38 chassis components, delayed poses and staged detachment | 0 | 982/982 | 47/59 | [4](../native-code/x2/x2-actor-15.md#open-questions) |
| [`80:D221`](../native-code/x2/x2-actor-4f.md) | `005221` | Vehicle contact clears an eight-cell strip | 2 | 142/197 | 7/13 | [3](../native-code/x2/x2-actor-4f.md#open-questions) |
| [`80:D221`](../native-code/x2/x2-actor-69.md) | `005221` | Four synchronized stage presentation actors | 0 | 86/320 | 6/20 | [4](../native-code/x2/x2-actor-69.md#open-questions) |
| [`80:DB94`](../native-code/x2/x2-pool-f59a-10.md) | `005B94` | Stage 03 waterline descent and camera hold | 1 | 230/240 | 20/23 | [3](../native-code/x2/x2-pool-f59a-10.md#open-questions) |
| [`80:DB94`](../native-code/x2/x2-pool-f59a-19.md) | `005B94` | Type 0 ID $19, one-pixel vertical camera step | 0 | 147/172 | 14/17 | [2](../native-code/x2/x2-pool-f59a-19.md#open-questions) |
| [`80:F5EF`](../native-code/x2/x2-pool-f59a-07.md) | `0075EF` | Vertical doors, hunter admission and the Wheel Gator handoff | 6 | 481/522 | 25/52 | [6](../native-code/x2/x2-pool-f59a-07.md#open-questions) |
| [`80:F630`](../native-code/x2/x2-pool-f59a-14.md) | `007630` | Targeting Scanner assembly and dispersal through type 0 ID $14 | 3 | 736/763 | 70/81 | [6](../native-code/x2/x2-pool-f59a-14.md#open-questions) |
| [`80:F730`](../native-code/x2/x2-pool-f653-11.md) | `007730` | Type 1 ID $11, three random draws and two camera windows | 0 | 193/233 | 15/17 | [4](../native-code/x2/x2-pool-f653-11.md#open-questions) |
| [`80:F883`](../native-code/x2/x2-event-01.md) | `007883` | Camera window table and six-byte descriptor | 0 | — | — | [4](../native-code/x2/x2-event-01.md#open-questions) |
| [`80:F888`](../native-code/x2/x2-event-02.md) | `007888` | Enemy-clear gate and timed map replacement | 0 | 30/145 | 1/8 | [5](../native-code/x2/x2-event-02.md#open-questions) |
| [`80:F88D`](../native-code/x2/x2-event-03.md) | `00788D` | Opening-stage repeat spawner and linked moving actor | 0 | 115/320 | 8/22 | [3](../native-code/x2/x2-event-03.md#open-questions) |
| [`80:F8AC`](../native-code/x2/x2-event-0a.md) | `0078AC` | Unplaced camera lock with overlapping call targets | 0 | — | — | [4](../native-code/x2/x2-event-0a.md#open-questions) |
| [`80:F8B1`](../native-code/x2/x2-event-0b.md) | `0078B1` | Checkpoint marker admission, axis tests and retirement | 5 | 217/227 | 15/19 | [5](../native-code/x2/x2-event-0b.md#open-questions) |
| [`80:F8BB`](../native-code/x2/x2-event-0d.md) | `0078BB` | Unplaced BG2 controller with two rising pages | 0 | 215/307 | 18/29 | [5](../native-code/x2/x2-event-0d.md#open-questions) |
| [`80:F8C0`](../native-code/x2/x2-event-0e.md) | `0078C0` | Overdrive Ostrich lower-route background switch | 0 | 273/305 | 19/28 | [5](../native-code/x2/x2-event-0e.md#open-questions) |
| [`80:F8C5`](../native-code/x2/x2-event-0f.md) | `0078C5` | Stage 07 vertical BG2 switch and two-page rise | 0 | 188/219 | 16/23 | [4](../native-code/x2/x2-event-0f.md#open-questions) |
| [`80:F8D0`](../native-code/x2/x2-event-12.md) | `0078D0` | Wheel Gator sunset timer and duplicate retirement | 51 | 439/449 | 33/38 | [6](../native-code/x2/x2-event-12.md#open-questions) |
| [`80:F8DF`](../native-code/x2/x2-event-15.md) | `0078DF` | Crossing direction and resource selection | 19 | 236/261 | 8/8 | [6](../native-code/x2/x2-event-15.md#open-questions) |
| [`80:F986`](../native-code/x2/x2-pool-f90d-09.md) | `007986` | Ordinary Silk Shot, material-dependent dispatch and fragment lifetimes | 0 | 281/630 | 14/57 | [5](../native-code/x2/x2-pool-f90d-09.md#open-questions) |
| [`80:FB60`](../native-code/x2/x2-pool-fa37-28.md) | `007B60` | Violen projectile volleys and the eight-slot allocation limit | 0 | 366/546 | 35/58 | [3](../native-code/x2/x2-pool-fa37-28.md#open-questions) |
| [`80:FB6F`](../native-code/x2/x2-pool-fa37-2b.md) | `007B6F` | Six shared projectile forms and the alternating four-way split | 0 | 290/829 | 28/59 | [5](../native-code/x2/x2-pool-fa37-2b.md#open-questions) |
