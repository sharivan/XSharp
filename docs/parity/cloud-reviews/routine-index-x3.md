# X3 · Rotinas, testes e limites

[Voltar ao balanço](research-handoff.md) · 593 fichas · 2.202 observações nas seções de questões abertas.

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

Consulte também [despacho](../native-dispatch/x3.md), [eventos](../native-placements/x3.md),
[chamadas](../native-code/x3-calls.md) e [lacunas por banco](banks.md#x3).

## Banco 00

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`00:8000`](../native-code/x3/x3-boot-scheduler.md) | `000000` | Reset, hardware setup stream and the first task switch | 10 | 278/281 | 17/18 | [3](../native-code/x3/x3-boot-scheduler.md#open-questions) |
| [`00:8036`](../native-code/x3/x3-actor-meta-capsule.md) | `000036` | Meta Capsule launch, owner loss and late floor detachment | 0 | 523/1.352 | 61/146 | [3](../native-code/x3/x3-actor-meta-capsule.md#open-questions) |
| [`00:8036`](../native-code/x3/x3-additional-checkpoints-14.md) | `000036` | Doppler II alternate checkpoint selection and reload | 0 | 386/483 | 19/40 | [4](../native-code/x3/x3-additional-checkpoints-14.md#open-questions) |
| [`00:8036`](../native-code/x3/x3-blast-hornet.md) | `000036` | Blast Hornet targeting, return and swarm selection | 12 | 573/741 | 41/64 | [4](../native-code/x3/x3-blast-hornet.md#open-questions) |
| [`00:8036`](../native-code/x3/x3-event-03.md) | `000036` | Blizzard Buffalo snowfall and turbine shutdown | 0 | 296/625 | 19/50 | [4](../native-code/x3/x3-event-03.md#open-questions) |
| [`00:8036`](../native-code/x3/x3-pool-f527-2f.md) | `000036` | Press Disposer water effects and the projectile owner link | 0 | 341/519 | 23/42 | [3](../native-code/x3/x3-pool-f527-2f.md#open-questions) |
| [`00:8036`](../native-code/x3/x3-service-00872f.md) | `000036` | X3 VRAM request queue and bank boundary handling | 1 | 98/115 | 7/9 | [3](../native-code/x3/x3-service-00872f.md#open-questions) |
| [`00:8036`](../native-code/x3/x3-shared-00a52b.md) | `000036` | Scene handoff, working memory reset and task suspension | 1 | 458/632 | 24/33 | [3](../native-code/x3/x3-shared-00a52b.md#open-questions) |
| [`00:8038`](../native-code/x3/x3-pool-f8d8-2b.md) | `000038` | Vile projectile $2B, four role tables and the five-way snare | 0 | 474/1.094 | 44/105 | [3](../native-code/x3/x3-pool-f8d8-2b.md#open-questions) |
| [`00:816E`](../native-code/x3/x3-shared-00816e.md) | `00016E` | Variable task delay for the X3 pause exit and opening sequence | 2 | 277/319 | 22/36 | [3](../native-code/x3/x3-shared-00816e.md#open-questions) |
| [`00:81C0`](../native-code/x3/x3-shared-0081c0.md) | `0001C0` | Seven-bit task cancellation at stage and menu transitions | 0 | 349/396 | 16/25 | [3](../native-code/x3/x3-shared-0081c0.md#open-questions) |
| [`00:81DA`](../native-code/x3/x3-shared-0081e2.md) | `0001DA` | Cold task continuation and the first stage-zero DMA source | 10 | 100/101 | 10/14 | [6](../native-code/x3/x3-shared-0081e2.md#open-questions) |
| [`00:820A`](../native-code/x3/x3-shared-00d8d2.md) | `00020A` | Startup probes the cartridge mapping before selecting the diagnostic | 4 | 32/56 | 2/9 | [2](../native-code/x3/x3-shared-00d8d2.md#open-questions) |
| [`00:8307`](../native-code/x3/x3-shared-008e5d.md) | `000307` | Title player preparation, menu cursor and acceptance shot | 8 | 93/93 | 2/3 | [4](../native-code/x3/x3-shared-008e5d.md#open-questions) |
| [`00:8327`](../native-code/x3/x3-shared-00832c.md) | `000327` | Opening palette sequence and the interrupted index push | 6 | 82/82 | 7/8 | [2](../native-code/x3/x3-shared-00832c.md#open-questions) |
| [`00:83B3`](../native-code/x3/x3-additional-checkpoints-00.md) | `0003B3` | Stage 00 scripted checkpoint selection | 0 | 369/668 | 18/45 | [5](../native-code/x3/x3-additional-checkpoints-00.md#open-questions) |
| [`00:84BC`](../native-code/x3/x3-shared-0084bc.md) | `0004BC` | Shared CPU command gate, implicit X fallback and deferred queue | 0 | 510/761 | 22/69 | [3](../native-code/x3/x3-shared-0084bc.md#open-questions) |
| [`00:84CA`](../native-code/x3/x3-shared-0084ca.md) | `0004CA` | Stage requests through $00:84CA and the direct-page wrapper | 1 | 254/583 | 9/49 | [3](../native-code/x3/x3-shared-0084ca.md#open-questions) |
| [`00:850F`](../native-code/x3/x3-shared-00850f.md) | `00050F` | Boss entrance requests through the synchronous $F9 service | 0 | 165/321 | 6/40 | [3](../native-code/x3/x3-shared-00850f.md#open-questions) |
| [`00:8555`](../native-code/x3/x3-shared-008555.md) | `000555` | Pause admission and the final parameterized CPU command | 1 | 100/100 | 12/12 | [2](../native-code/x3/x3-shared-008555.md#open-questions) |
| [`00:8561`](../native-code/x3/x3-shared-008561.md) | `000561` | Transition callers and the two-byte command queue | 0 | 195/353 | 10/22 | [3](../native-code/x3/x3-shared-008561.md#open-questions) |
| [`00:85C5`](../native-code/x3/x3-shared-0085c5.md) | `0005C5` | Transition display reset, caller ordering and buffered register updates | 0 | 491/596 | 12/21 | [3](../native-code/x3/x3-shared-0085c5.md#open-questions) |
| [`00:8641`](../native-code/x3/x3-shared-008641.md) | `000641` | Blocking display fade, task countdown and forced blank at $00:8641 | 7 | 433/586 | 27/47 | [4](../native-code/x3/x3-shared-008641.md#open-questions) |
| [`00:8669`](../native-code/x3/x3-shared-008669.md) | `000669` | Bank-zero transition installer, live task $40 and brightness consumers | 1 | 597/748 | 30/50 | [4](../native-code/x3/x3-shared-008669.md#open-questions) |
| [`00:86F5`](../native-code/x3/x3-shared-0086f5.md) | `0006F5` | Transition reset of object positions and one-count task yield | 0 | 371/423 | 20/27 | [4](../native-code/x3/x3-shared-0086f5.md#open-questions) |
| [`00:87D7`](../native-code/x3/x3-shared-0087d7.md) | `0007D7` | Shared VRAM initialization during checkpoint and task changes | 0 | 247/306 | 8/11 | [3](../native-code/x3/x3-shared-0087d7.md#open-questions) |
| [`00:8824`](../native-code/x3/x3-shared-008824.md) | `000824` | HDMA reset at transitions and pause restoration | 0 | 554/605 | 9/11 | [3](../native-code/x3/x3-shared-008824.md#open-questions) |
| [`00:8874`](../native-code/x3/x3-shared-008bb4.md) | `000874` | Six opening scroll words and the two request bytes consumed by the alternate IRQ | 7 | 105/105 | 1/2 | [3](../native-code/x3/x3-shared-008bb4.md#open-questions) |
| [`00:88A2`](../native-code/x3/x3-shared-0088a2.md) | `0008A2` | Opening IRQ restoration, timed handoff and task $40 | 1 | 197/199 | 11/14 | [3](../native-code/x3/x3-shared-0088a2.md#open-questions) |
| [`00:8913`](../native-code/x3/x3-shared-008913.md) | `000913` | Opening selector, stage $11 and return from the bank-seven task | 9 | 31/31 | 1/1 | [3](../native-code/x3/x3-shared-008913.md#open-questions) |
| [`00:8993`](../native-code/x3/x3-shared-078321.md) | `000993` | Opening VRAM writes and the recurring WRAM fill | 4 | 62/62 | 4/4 | [4](../native-code/x3/x3-shared-078321.md#open-questions) |
| [`00:89A8`](../native-code/x3/x3-shared-008a40.md) | `0009A8` | Two staggered opening records, four movements and one shared palette backup | 5 | 249/249 | 14/14 | [3](../native-code/x3/x3-shared-008a40.md#open-questions) |
| [`00:89F3`](../native-code/x3/x3-service-0089f3.md) | `0009F3` | Title selector, reader admission and last active visit | 14 | 94/96 | 12/13 | [3](../native-code/x3/x3-service-0089f3.md#open-questions) |
| [`00:8B78`](../native-code/x3/x3-shared-008b7c.md) | `000B78` | Opening scratch reset versus the menu’s full player-area clear | 3 | 63/93 | 3/4 | [2](../native-code/x3/x3-shared-008b7c.md#open-questions) |
| [`00:8C27`](../native-code/x3/x3-shared-008c65.md) | `000C27` | Attract checkpoint preparation, vertical preload and READY handoff | 28 | 91/91 | 8/8 | [4](../native-code/x3/x3-shared-008c65.md#open-questions) |
| [`00:8C68`](../native-code/x3/x3-proximity.md) | `000C68` | Camera event directory, slot allocation and three retirement paths | 0 | 388/394 | 28/32 | [4](../native-code/x3/x3-proximity.md#open-questions) |
| [`00:8D6C`](../native-code/x3/x3-event-dispatch.md) | `000D6C` | Type 2 scheduling, slot allocation and release | 4 | 207/211 | 14/15 | [4](../native-code/x3/x3-event-dispatch.md#open-questions) |
| [`00:8DDE`](../native-code/x3/x3-pause-open.md) | `000DDE` | Pause equipment opening, cursor and page dispatch | 0 | 373/600 | 22/67 | [4](../native-code/x3/x3-pause-open.md#open-questions) |
| [`00:9031`](../native-code/x3/x3-shared-00ea2f.md) | `001031` | Options navigation, held-repeat timing, mode selection and six binding labels | 5 | 311/325 | 25/27 | [4](../native-code/x3/x3-shared-00ea2f.md#open-questions) |
| [`00:9043`](../native-code/x3/x3-shared-009043.md) | `001043` | Opening map uploads, discarded queue entry and repeated palette setup | 2 | 197/197 | 6/6 | [3](../native-code/x3/x3-shared-009043.md#open-questions) |
| [`00:9115`](../native-code/x3/x3-shared-0091f2.md) | `001115` | Stage 00 script after checkpoint six, panel waits and effect slot pressure | 58 | 391/391 | 32/33 | [6](../native-code/x3/x3-shared-0091f2.md#open-questions) |
| [`00:9115`](../native-code/x3/x3-shared-009571.md) | `001115` | Stage-zero scripted display setup and paired HDMA seeds | 2 | 150/152 | 4/4 | [2](../native-code/x3/x3-shared-009571.md#open-questions) |
| [`00:95DC`](../native-code/x3/x3-shared-0095dc.md) | `0015DC` | Window edge normalization, HDMA run lengths and four-boundary completion | 3 | 340/340 | 19/20 | [3](../native-code/x3/x3-shared-0095dc.md#open-questions) |
| [`00:9619`](../native-code/x3/x3-shared-009619.md) | `001619` | Stage 00 checkpoint 5, two staged BG2 columns and a four-visit scroll clock | 1 | 249/268 | 5/8 | [2](../native-code/x3/x3-shared-009619.md#open-questions) |
| [`00:997F`](../native-code/x3/x3-life-cycle.md) | `00197F` | Heart Tank capacity, extra lives and death recovery | 0 | 425/568 | 31/63 | [5](../native-code/x3/x3-life-cycle.md#open-questions) |
| [`00:9B44`](../native-code/x3/x3-shared-009b44.md) | `001B44` | Stage 01 checkpoint one after both doors and on restart | 34 | 598/601 | 52/65 | [5](../native-code/x3/x3-shared-009b44.md#open-questions) |
| [`00:9BEA`](../native-code/x3/x3-camera-scroll.md) | `001BEA` | Primary scroll, follow caps and four requested limits | 19 | 394/400 | 47/55 | [3](../native-code/x3/x3-camera-scroll.md#open-questions) |
| [`00:9C51`](../native-code/x3/x3-shared-39b9fd.md) | `001C51` | Toxic Seahorse foreground overlap from marker admission to the upper door | 19 | 311/311 | 25/26 | [7](../native-code/x3/x3-shared-39b9fd.md#open-questions) |
| [`00:9E59`](../native-code/x3/x3-shared-009e59.md) | `001E59` | Unconfirmed completion setup and the separately indexed wait | 1 | 3/3 | n/a | [3](../native-code/x3/x3-shared-009e59.md#open-questions) |
| [`00:A1C9`](../native-code/x3/x3-checkpoint-loader.md) | `0021C9` | Checkpoint lookup, camera initialization and delayed top limit | 51 | 238/272 | 12/17 | [4](../native-code/x3/x3-checkpoint-loader.md#open-questions) |
| [`00:A21D`](../native-code/x3/x3-shared-00a21d.md) | `00221D` | Checkpoint buffer geometry and the two helmet resource gates | 6 | 56/56 | 9/9 | [4](../native-code/x3/x3-shared-00a21d.md#open-questions) |
| [`00:A282`](../native-code/x3/x3-shared-00b819.md) | `002282` | Foreground and background fills, row segmentation and large queue cursors | 4 | 221/221 | 4/5 | [3](../native-code/x3/x3-shared-00b819.md#open-questions) |
| [`00:A33D`](../native-code/x3/x3-shared-00a370.md) | `00233D` | Pause snapshot, two restore gates and stale list entries | 1 | 113/126 | 7/12 | [2](../native-code/x3/x3-shared-00a370.md#open-questions) |
| [`00:A3AE`](../native-code/x3/x3-shared-00a3ae.md) | `0023AE` | Fresh inventory, eleven descending clears and the final high-byte seed | 1 | 46/46 | 1/1 | [2](../native-code/x3/x3-shared-00a3ae.md#open-questions) |
| [`00:A3BC`](../native-code/x3/x3-shared-00a3bc.md) | `0023BC` | Stage-entry refill, Hyper Charge threshold and the player flag pair | 1 | 54/58 | 7/8 | [3](../native-code/x3/x3-shared-00a3bc.md#open-questions) |
| [`00:A646`](../native-code/x3/x3-shared-00a646.md) | `002646` | Acquisition setup, skip timing and two ignored armor checks | 10 | 164/164 | 5/5 | [4](../native-code/x3/x3-shared-00a646.md#open-questions) |
| [`00:ABDE`](../native-code/x3/x3-shared-00abde.md) | `002BDE` | Progress five, first checkpoint-four setup and the two task clocks | 8 | 76/76 | 8/8 | [4](../native-code/x3/x3-shared-00abde.md#open-questions) |
| [`00:AC55`](../native-code/x3/x3-shared-07fdd6.md) | `002C55` | Scene phase ten, conditional fixed-color setup and the 64-byte publication limit | 1 | 77/86 | 4/7 | [3](../native-code/x3/x3-shared-07fdd6.md#open-questions) |
| [`00:ADE2`](../native-code/x3/x3-shared-00ade2.md) | `002DE2` | Checkpoint-four reload, overwritten right limit and the first two scroll records | 10 | 128/128 | 5/5 | [4](../native-code/x3/x3-shared-00ade2.md#open-questions) |
| [`00:AEC1`](../native-code/x3/x3-shared-00af4a.md) | `002EC1` | Seventeen post-scroll requests, the two task gates and the final window crossing | 14 | 145/145 | 12/12 | [3](../native-code/x3/x3-shared-00af4a.md#open-questions) |
| [`00:B12E`](../native-code/x3/x3-shared-00b12e.md) | `00312E` | Actor 66 action 20, seventeen table positions and the shared release pointer | 9 | 72/72 | 8/8 | [3](../native-code/x3/x3-shared-00b12e.md#open-questions) |
| [`00:B297`](../native-code/x3/x3-shared-00b297.md) | `003297` | Resource-offset and actor-attribute reset before stage preparation | 3 | 141/141 | 4/4 | [2](../native-code/x3/x3-shared-00b297.md#open-questions) |
| [`00:B730`](../native-code/x3/x3-resource-worker.md) | `003730` | Staging worker, history copies and scheduling checkpoints | 7 | 120/124 | 10/14 | [4](../native-code/x3/x3-resource-worker.md#open-questions) |
| [`00:BE98`](../native-code/x3/x3-stage-variant.md) | `003E98` | Two-pass layout selection and scene expansion | 2 | 203/214 | 9/14 | [4](../native-code/x3/x3-stage-variant.md#open-questions) |
| [`00:BF32`](../native-code/x3/x3-shared-00bf32.md) | `003F32` | Optional stage entry, temporary object directory and return to play | 5 | 34/34 | 2/2 | [8](../native-code/x3/x3-shared-00bf32.md#open-questions) |
| [`00:C3B6`](../native-code/x3/x3-shared-0386e9.md) | `0043B6` | Stage Select shake effect requests and conditional draws | 1 | 71/71 | 4/4 | [3](../native-code/x3/x3-shared-0386e9.md#open-questions) |
| [`00:C446`](../native-code/x3/x3-shared-0384b1.md) | `004446` | Stage Select helmet panel, cursor lag and three ownership tests | 1 | 279/279 | 38/38 | [3](../native-code/x3/x3-shared-0384b1.md#open-questions) |
| [`00:C5CE`](../native-code/x3/x3-shared-00c8e9.md) | `0045CE` | Selected reserve slot, previous selection and pause transfer queue | 0 | 377/575 | 23/65 | [4](../native-code/x3/x3-shared-00c8e9.md#open-questions) |
| [`00:C64E`](../native-code/x3/x3-shared-00d6d6.md) | `00464E` | Pause weapon changes release linked targets before pool cleanup | 2 | 127/128 | 15/15 | [3](../native-code/x3/x3-shared-00d6d6.md#open-questions) |
| [`00:C80C`](../native-code/x3/x3-shared-00c80c.md) | `00480C` | Pause weapon row selection and four queued updates | 0 | 229/408 | 10/40 | [4](../native-code/x3/x3-shared-00c80c.md#open-questions) |
| [`00:C996`](../native-code/x3/x3-shared-00ca81.md) | `004996` | Pause slide edges dispatch through the current cursor twice | 2 | 119/119 | 8/8 | [3](../native-code/x3/x3-shared-00ca81.md#open-questions) |
| [`00:CB1D`](../native-code/x3/x3-shared-00cc88.md) | `004B1D` | Pause close, background DMA, worker waits and optional restore lists | 2 | 145/145 | 11/11 | [3](../native-code/x3/x3-shared-00cc88.md#open-questions) |
| [`00:CB7B`](../native-code/x3/x3-shared-00d113.md) | `004B7B` | Direct pause meters, ownership and saturation before label setup | 2 | 90/90 | 10/10 | [3](../native-code/x3/x3-shared-00d113.md#open-questions) |
| [`00:CB7B`](../native-code/x3/x3-shared-00d5b9.md) | `004B7B` | Pause tilemap capture and the matching reverse transfer request | 1 | 50/50 | n/a | [2](../native-code/x3/x3-shared-00d5b9.md#open-questions) |
| [`00:CB9A`](../native-code/x3/x3-shared-00cc03.md) | `004B9A` | Pause load groups, the stage $0E alias and the delayed restore source | 18 | 27/27 | 1/1 | [7](../native-code/x3/x3-shared-00cc03.md#open-questions) |
| [`00:CC5B`](../native-code/x3/x3-shared-00d1eb.md) | `004C5B` | Direct pause label streams, paired icon writes and the fixed exit row | 4 | 89/89 | 5/5 | [3](../native-code/x3/x3-shared-00d1eb.md#open-questions) |
| [`00:CC5E`](../native-code/x3/x3-shared-00d451.md) | `004C5E` | Pause life digit and the inherited carry from equipment icons | 1 | 38/38 | 1/1 | [2](../native-code/x3/x3-shared-00d451.md#open-questions) |
| [`00:CC64`](../native-code/x3/x3-shared-00d160.md) | `004C64` | Pause ride armor bits and independent two-row writes | 2 | 48/48 | 4/4 | [3](../native-code/x3/x3-shared-00d160.md#open-questions) |
| [`00:CD6E`](../native-code/x3/x3-shared-00cd6e.md) | `004D6E` | X3 pause slot refresh and character page handoff | 0 | 510/582 | 33/50 | [2](../native-code/x3/x3-shared-00cd6e.md#open-questions) |
| [`00:CF2E`](../native-code/x3/x3-shared-00cf2e.md) | `004F2E` | Pause window HDMA staging and the two widths of the page selector | 0 | 351/468 | 19/41 | [3](../native-code/x3/x3-shared-00cf2e.md#open-questions) |
| [`00:D415`](../native-code/x3/x3-shared-00d415.md) | `005415` | Reserve label queue and the four pause-menu callers | 1 | 502/709 | 24/63 | [3](../native-code/x3/x3-shared-00d415.md#open-questions) |
| [`00:D521`](../native-code/x3/x3-shared-00d521.md) | `005521` | Pause health bar, four-point segments and the short final cell | 1 | 130/133 | 8/11 | [3](../native-code/x3/x3-shared-00d521.md#open-questions) |
| [`00:D63E`](../native-code/x3/x3-shared-04dcc5.md) | `00563E` | Weapon transfer lists on menu return and the fortress pilot handoff | 4 | 85/85 | 12/13 | [3](../native-code/x3/x3-shared-04dcc5.md#open-questions) |
| [`00:D770`](../native-code/x3/x3-service-7e26a0.md) | `005770` | Cx4 command vectors, busy polling and interrupt control in WRAM | 7 | 145/150 | 3/15 | [4](../native-code/x3/x3-service-7e26a0.md#open-questions) |
| [`00:D943`](../native-code/x3/x3-shared-05f800.md) | `005943` | Ordinary CX4 startup diagnostics and their WRAM boundaries | 15 | 200/269 | 15/29 | [3](../native-code/x3/x3-shared-05f800.md#open-questions) |
| [`00:D96E`](../native-code/x3/x3-shared-039f1d.md) | `00596E` | Kangaroo can lose the drill request while the release animation advances through recoil | 8 | 158/163 | 19/26 | [3](../native-code/x3/x3-shared-039f1d.md#open-questions) |
| [`00:D986`](../native-code/x3/x3-boss-door.md) | `005986` | Boss and intermediate doors share a deferred player handoff | 43 | 472/489 | 42/63 | [5](../native-code/x3/x3-boss-door.md#open-questions) |
| [`00:D9B1`](../native-code/x3/x3-actor-hell-crusher.md) | `0059B1` | Hell Crusher arm links, drill extension and slot pressure | 0 | 738/758 | 50/65 | [5](../native-code/x3/x3-actor-hell-crusher.md#open-questions) |
| [`00:D9B1`](../native-code/x3/x3-actor-ice-de-voux.md) | `0059B1` | Ice De Voux shell release and shard timing | 0 | 147/556 | 14/54 | [5](../native-code/x3/x3-actor-ice-de-voux.md#open-questions) |
| [`00:D9BB`](../native-code/x3/x3-actor-notor-banger.md) | `0059BB` | Notor Banger volley interruption and launch offsets | 0 | 546/698 | 27/56 | [4](../native-code/x3/x3-actor-notor-banger.md#open-questions) |
| [`00:D9BE`](../native-code/x3/x3-actor-hangerter.md) | `0059BE` | Hangerter, the Intro scene owner and the suspended Chimera | 19 | 458/531 | 24/35 | [4](../native-code/x3/x3-actor-hangerter.md#open-questions) |
| [`00:D9BE`](../native-code/x3/x3-shared-01dae1.md) | `0059BE` | Sub Tank placement identities, first support and the restricted item pass | 5 | 205/242 | 17/33 | [3](../native-code/x3/x3-shared-01dae1.md#open-questions) |
| [`00:D9F7`](../native-code/x3/x3-shared-04c469.md) | `0059F7` | Upper and lower nonblocking materials write the player’s next fall parameters | 5 | 90/90 | 9/9 | [2](../native-code/x3/x3-shared-04c469.md#open-questions) |
| [`00:DA08`](../native-code/x3/x3-service-04d5a2.md) | `005A08` | Landing shake resets one camera axis and its phase clock | 0 | 133/183 | 11/20 | [4](../native-code/x3/x3-service-04d5a2.md#open-questions) |
| [`00:DA7F`](../native-code/x3/x3-shared-00da7f.md) | `005A7F` | Three fixed armor records, one-time assembly setup and live pose mirroring | 1 | 125/125 | 15/15 | [3](../native-code/x3/x3-shared-00da7f.md#open-questions) |
| [`00:DAF0`](../native-code/x3/x3-shared-01d6cc.md) | `005AF0` | Placed health recovery from launch through contact, belt release and slot reuse | 15 | 191/203 | 16/26 | [6](../native-code/x3/x3-shared-01d6cc.md#open-questions) |
| [`00:DAFA`](../native-code/x3/x3-shared-01d942.md) | `005AFA` | Placed extra lives use a negative parameter to remove launch speed and expiry | 5 | 122/171 | 6/27 | [2](../native-code/x3/x3-shared-01d942.md#open-questions) |
| [`00:DB00`](../native-code/x3/x3-additional-checkpoints-12.md) | `005B00` | Doppler III rematch pads and the separate checkpoint 7 route | 13 | 580/677 | 52/87 | [8](../native-code/x3/x3-additional-checkpoints-12.md#open-questions) |
| [`00:DB00`](../native-code/x3/x3-shared-00f4f0.md) | `005B00` | Intro signal, pulse timing and alternate contact states | 18 | 174/174 | 12/12 | [4](../native-code/x3/x3-shared-00f4f0.md#open-questions) |
| [`00:DB00`](../native-code/x3/x3-sub-tanks.md) | `005B00` | Sub-tank ownership, recovery drops and pause transfer | 34 | 290/413 | 26/55 | [4](../native-code/x3/x3-sub-tanks.md#open-questions) |
| [`00:DB07`](../native-code/x3/x3-map-animation.md) | `005B07` | Small effect $33 admission, palette clock and banked word copy | 0 | 195/208 | 19/26 | [4](../native-code/x3/x3-map-animation.md#open-questions) |
| [`00:DB5D`](../native-code/x3/x3-fortress-boss.md) | `005B5D` | Doppler I corridor patches and Doppler II stage selection | 0 | 252/292 | 14/26 | [3](../native-code/x3/x3-fortress-boss.md#open-questions) |
| [`00:DB63`](../native-code/x3/x3-shared-39b89f.md) | `005B63` | The stage 04 water window, shared BG3 loads and the 255-step door drain | 21 | 664/665 | 51/58 | [6](../native-code/x3/x3-shared-39b89f.md#open-questions) |
| [`00:DB9F`](../native-code/x3/x3-buster-hit.md) | `005B9F` | Normal buster slot dispatch, launch and receiver contact | 105 | 428/442 | 54/55 | [3](../native-code/x3/x3-buster-hit.md#open-questions) |
| [`00:DBF9`](../native-code/x3/x3-shared-00f826.md) | `005BF9` | Weapon scan bridges for Spinning Blade and charged Tornado Fang | 3 | 11/11 | n/a | [3](../native-code/x3/x3-shared-00f826.md#open-questions) |
| [`00:DC7B`](../native-code/x3/x3-actor-drill-waying.md) | `005C7B` | Drill Waying bit retention and hub return | 29 | 638/662 | 40/56 | [4](../native-code/x3/x3-actor-drill-waying.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-blady.md) | `005CC0` | Blady blade latch, dust ownership and bomb capture | 0 | 293/489 | 17/50 | [4](../native-code/x3/x3-actor-blady.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-carry-arm.md) | `005CC0` | Carry Arm arena and scripted player centering | 0 | 211/544 | 13/46 | [5](../native-code/x3/x3-actor-carry-arm.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-hotareeca.md) | `005CC0` | Hotareeca room gates, helper links and projectile receivers | 13 | 494/1.067 | 27/91 | [5](../native-code/x3/x3-actor-hotareeca.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-iwan-de-voux.md) | `005CC0` | Iwan de Voux placement, hanging pieces and first fall | 0 | 141/507 | 11/39 | [5](../native-code/x3/x3-actor-iwan-de-voux.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-mud-pourer.md) | `005CC0` | Mud Pourer ownership and vehicle contact | 0 | 271/606 | 32/58 | [5](../native-code/x3/x3-actor-mud-pourer.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-rolling-rock.md) | `005CC0` | Rolling rock motion, carrier links and delayed cleanup | 0 | 221/690 | 17/78 | [5](../native-code/x3/x3-actor-rolling-rock.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-snow-rider.md) | `005CC0` | Snow Rider terrain probes and pilot handoff | 0 | 516/835 | 27/63 | [3](../native-code/x3/x3-actor-snow-rider.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-actor-wind-turbine.md) | `005CC0` | Wind Turbine and width-dependent gust release | 0 | 383/588 | 31/45 | [3](../native-code/x3/x3-actor-wind-turbine.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-shared-05c2a5.md) | `005CC0` | Vile fortress deadline, digit scheduling and shared palette target | 53 | 283/296 | 18/19 | [3](../native-code/x3/x3-shared-05c2a5.md#open-questions) |
| [`00:DCC0`](../native-code/x3/x3-stage-route.md) | `005CC0` | Stage completion, Stage Select confirmation and the next stage | 35 | 653/1.047 | 36/94 | [10](../native-code/x3/x3-stage-route.md#open-questions) |
| [`00:DCC2`](../native-code/x3/x3-actor-walk-blaster.md) | `005CC2` | Walk Blaster attack and projectile submission | 0 | 287/757 | 21/75 | [4](../native-code/x3/x3-actor-walk-blaster.md#open-questions) |
| [`00:DCC6`](../native-code/x3/x3-actor-trapper.md) | `005CC6` | Trapper alarm geometry, linked lights and contact selection | 0 | 502/732 | 43/75 | [5](../native-code/x3/x3-actor-trapper.md#open-questions) |
| [`00:DCC6`](../native-code/x3/x3-capsule.md) | `005CC6` | Capsule admission, chip refusals and reward selection | 20 | 241/303 | 26/32 | [7](../native-code/x3/x3-capsule.md#open-questions) |
| [`00:DCC8`](../native-code/x3/x3-shared-00fca6.md) | `005CC8` | Doppler III boss admission, eight dispatch words and the first completed load | 6 | 33/33 | 2/2 | [7](../native-code/x3/x3-shared-00fca6.md#open-questions) |
| [`00:DD10`](../native-code/x3/x3-actor-caterkiller.md) | `005D10` | Caterkiller patrol, tread scheduling and bomb capture | 5 | 161/759 | 9/68 | [5](../native-code/x3/x3-actor-caterkiller.md#open-questions) |
| [`00:DD10`](../native-code/x3/x3-actor-mine-tortoise.md) | `005D10` | Mine Tortoise return width and failed effect requests | 0 | 150/676 | 13/70 | [3](../native-code/x3/x3-actor-mine-tortoise.md#open-questions) |
| [`00:DD10`](../native-code/x3/x3-actor-wild-tank.md) | `005D10` | Wild Tank charge delay, shell ownership and bomb capture | 0 | 179/784 | 13/78 | [3](../native-code/x3/x3-actor-wild-tank.md#open-questions) |
| [`00:DD10`](../native-code/x3/x3-shared-3ca8aa.md) | `005D10` | Integer movement selects Hell Crusher tread patches in both the body and the track slot | 13 | 211/211 | 17/17 | [3](../native-code/x3/x3-shared-3ca8aa.md#open-questions) |
| [`00:DD1A`](../native-code/x3/x3-actor-ganseki-carrier.md) | `005D1A` | Ganseki Carrier links, mine release and hidden replacement movement | 0 | 349/761 | 16/67 | [4](../native-code/x3/x3-actor-ganseki-carrier.md#open-questions) |
| [`00:DD20`](../native-code/x3/x3-actor-atareeter.md) | `005D20` | Atareeter state dispatch, linked weapon response and recovery | 0 | 521/765 | 53/91 | [5](../native-code/x3/x3-actor-atareeter.md#open-questions) |
| [`00:DD20`](../native-code/x3/x3-actor-crablaster.md) | `005D20` | Crablaster contact and discharge routing | 515 | 592/682 | 45/82 | [3](../native-code/x3/x3-actor-crablaster.md#open-questions) |
| [`00:DD20`](../native-code/x3/x3-actor-drimole-w.md) | `005D20` | Drimole-W patrol, independent lob effect and projectile retirement | 0 | 45/592 | 5/52 | [3](../native-code/x3/x3-actor-drimole-w.md#open-questions) |
| [`00:DD20`](../native-code/x3/x3-actor-head-gunner.md) | `005D20` | Head Gunner firing, receiver order and Parasitic Bomb links | 0 | 475/545 | 40/61 | [5](../native-code/x3/x3-actor-head-gunner.md#open-questions) |
| [`00:DD20`](../native-code/x3/x3-shared-00fcb5.md) | `005D20` | Neon Tiger actor bridge, entrance gates and handoff to combat | 13 | 122/122 | 10/10 | [4](../native-code/x3/x3-shared-00fcb5.md#open-questions) |
| [`00:DD55`](../native-code/x3/x3-shared-00dd55.md) | `005D55` | Opening actor $07, long render entry, queue order and optional transfer | 10 | 317/317 | 19/19 | [3](../native-code/x3/x3-shared-00dd55.md#open-questions) |
| [`00:DD75`](../native-code/x3/x3-event-21.md) | `005D75` | Doppler I corridor changes and queued map updates | 0 | 501/513 | 27/33 | [4](../native-code/x3/x3-event-21.md#open-questions) |
| [`00:DD7E`](../native-code/x3/x3-actor-victoroid.md) | `005D7E` | Victoroid subtype, evasion and horizontal shot records | 0 | 447/555 | 30/51 | [4](../native-code/x3/x3-actor-victoroid.md#open-questions) |
| [`00:DD80`](../native-code/x3/x3-actor-5a.md) | `005D80` | Press Disposer request arbitration, linked parts and flood completion | 0 | 529/1.418 | 24/114 | [5](../native-code/x3/x3-actor-5a.md#open-questions) |
| [`00:DD80`](../native-code/x3/x3-actor-head-gunner-customer.md) | `005D80` | Head Gunner Custom mortar timing, aim and slot reuse | 0 | 300/444 | 12/36 | [4](../native-code/x3/x3-actor-head-gunner-customer.md#open-questions) |
| [`00:DF1E`](../native-code/x3/x3-actor-helit.md) | `005F1E` | Helit flight, child dispatch and missile impact ordering | 3 | 243/819 | 16/77 | [6](../native-code/x3/x3-actor-helit.md#open-questions) |
| [`00:DFEA`](../native-code/x3/x3-shared-00b87b.md) | `005FEA` | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows | 7 | 225/225 | 15/15 | [3](../native-code/x3/x3-shared-00b87b.md#open-questions) |
| [`00:E0DA`](../native-code/x3/x3-shared-00e1a3.md) | `0060DA` | Secondary scroll modes, word wrap and rise completion | 13 | 78/78 | 4/4 | [4](../native-code/x3/x3-shared-00e1a3.md#open-questions) |
| [`00:E2FD`](../native-code/x3/x3-service-04d06f.md) | `0062FD` | Wall spike damage and deferred player actions | 0 | 141/223 | 3/44 | [6](../native-code/x3/x3-service-04d06f.md#open-questions) |
| [`00:E49E`](../native-code/x3/x3-shared-00e49e.md) | `00649E` | Controller bindings, mapped held controls and fresh presses | 0 | 371/441 | 43/63 | [3](../native-code/x3/x3-shared-00e49e.md#open-questions) |
| [`00:E981`](../native-code/x3/x3-shared-00e66f.md) | `006981` | Dialogue task, banked reader, thirteen control handlers and transfer timing | 5 | 375/375 | 24/24 | [6](../native-code/x3/x3-shared-00e66f.md#open-questions) |
| [`00:EDFE`](../native-code/x3/x3-shared-00f3e4.md) | `006DFE` | Dedicated pair of palette effects after the display grid | 2 | 91/102 | 7/7 | [4](../native-code/x3/x3-shared-00f3e4.md#open-questions) |
| [`00:EF03`](../native-code/x3/x3-shared-00f322.md) | `006F03` | Sixteen display cells, the shared override and the separate prompt | 3 | 123/128 | 8/8 | [3](../native-code/x3/x3-shared-00f322.md#open-questions) |
| [`00:EF27`](../native-code/x3/x3-shared-00efc9.md) | `006F27` | Stage-end display inputs, work clear and two sixteen-byte presentation lists | 1 | 209/214 | 20/21 | [3](../native-code/x3/x3-shared-00efc9.md#open-questions) |
| [`00:FBF2`](../native-code/x3/x3-ride-dock.md) | `007BF2` | Ride Armor station admission, selection and rearming | 0 | 454/469 | 29/50 | [4](../native-code/x3/x3-ride-dock.md#open-questions) |
| [`00:FCA1`](../native-code/x3/x3-boss-victory.md) | `007CA1` | Blizzard Buffalo, the stage $0D window and the two stage exit timers | 21 | 490/562 | 38/65 | [10](../native-code/x3/x3-boss-victory.md#open-questions) |

## Banco 01

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`01:8000`](../native-code/x3/x3-service-018000.md) | `008000` | Signed actor offset and request admission at weapon contact | 0 | 68/82 | 5/6 | [4](../native-code/x3/x3-service-018000.md#open-questions) |
| [`01:819A`](../native-code/x3/x3-shared-01819a.md) | `00819A` | Route countdown and the three fixed-color shadows | 1 | 76/206 | 4/13 | [2](../native-code/x3/x3-shared-01819a.md#open-questions) |
| [`01:81D3`](../native-code/x3/x3-shared-0181d3.md) | `0081D3` | Optional stage entry, two palette requests and the three command positions | 3 | 126/132 | 7/7 | [3](../native-code/x3/x3-shared-0181d3.md#open-questions) |
| [`01:8C7C`](../native-code/x3/x3-pool-f7a8-15.md) | `008C7C` | Charged Gravity Well weapon $15 in the $F7A8 pool | 0 | 225/465 | 28/63 | [6](../native-code/x3/x3-pool-f7a8-15.md#open-questions) |
| [`01:8CA4`](../native-code/x3/x3-pool-f7a8-22.md) | `008CA4` | Ride Armor weapon $22 pairs two timed routines around the $0CC8 record | 0 | 369/376 | 34/37 | [4](../native-code/x3/x3-pool-f7a8-22.md#open-questions) |
| [`01:8CA4`](../native-code/x3/x3-service-018ca4.md) | `008CA4` | Direction bits and signed word transforms for X3 weapons | 0 | 174/230 | 6/10 | [4](../native-code/x3/x3-service-018ca4.md#open-questions) |
| [`01:8CC2`](../native-code/x3/x3-pool-f7a8-02.md) | `008CC2` | Z-Saber blade slot, alternate owner and wave emission in the $F7A8 pool | 0 | 369/375 | 37/43 | [3](../native-code/x3/x3-pool-f7a8-02.md#open-questions) |
| [`01:9835`](../native-code/x3/x3-shared-019835.md) | `009835` | Parasitic Bomb carrier search, target order and steering | 11 | 149/149 | 18/18 | [4](../native-code/x3/x3-shared-019835.md#open-questions) |
| [`01:98FE`](../native-code/x3/x3-shared-0198fe.md) | `0098FE` | Parasitic Bomb rolling carrier gravity and collision precedence | 3 | 17/17 | 2/2 | [3](../native-code/x3/x3-shared-0198fe.md#open-questions) |
| [`01:9D4C`](../native-code/x3/x3-service-01802b.md) | `009D4C` | Two-byte command ring and interrupt handshake | 0 | 82/91 | 5/7 | [3](../native-code/x3/x3-service-01802b.md#open-questions) |
| [`01:A08F`](../native-code/x3/x3-shared-01a08f.md) | `00A08F` | Spinning Blade pair, reversal and final movement | 10 | 62/62 | 7/7 | [3](../native-code/x3/x3-shared-01a08f.md#open-questions) |
| [`01:A672`](../native-code/x3/x3-frost-shield.md) | `00A672` | Ordinary Frost Shield flight, rebound and grounded break | 27 | 197/346 | 14/34 | [4](../native-code/x3/x3-frost-shield.md#open-questions) |
| [`01:A683`](../native-code/x3/x3-shared-01a6c6.md) | `00A683` | Frost Shield muzzle material, windup and upload gate | 3 | 43/43 | 1/1 | [3](../native-code/x3/x3-shared-01a6c6.md#open-questions) |
| [`01:A7FF`](../native-code/x3/x3-service-04c0f7.md) | `00A7FF` | Terrain probes, position restoration and contact bits | 18 | 341/486 | 30/51 | [5](../native-code/x3/x3-service-04c0f7.md#open-questions) |
| [`01:BAC8`](../native-code/x3/x3-shared-01bad9.md) | `00BAC8` | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing | 84 | 241/241 | 17/19 | [4](../native-code/x3/x3-shared-01bad9.md#open-questions) |
| [`01:BBB5`](../native-code/x3/x3-shared-01bbb5.md) | `00BBB5` | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan | 12 | 84/84 | 7/7 | [4](../native-code/x3/x3-shared-01bbb5.md#open-questions) |
| [`01:BE58`](../native-code/x3/x3-tornado-fang.md) | `00BE58` | Charged Tornado Fang attachment, wall probe and collision records | 142 | 163/171 | 12/18 | [3](../native-code/x3/x3-tornado-fang.md#open-questions) |
| [`01:BEB4`](../native-code/x3/x3-shared-01af4a.md) | `00BEB4` | Charged drill admission, first-free debris and command order | 8 | 68/68 | 7/7 | [3](../native-code/x3/x3-shared-01af4a.md#open-questions) |
| [`01:BEFE`](../native-code/x3/x3-shared-01befe.md) | `00BEFE` | Charged Tornado Fang graphics clock, reflection and slot release | 22 | 41/41 | 3/3 | [3](../native-code/x3/x3-shared-01befe.md#open-questions) |
| [`01:CFB7`](../native-code/x3/x3-pool-f8d8-20.md) | `00CFB7` | Blizzard Buffalo projectile $20, ordinary ice and beam | 0 | 220/776 | 12/71 | [3](../native-code/x3/x3-pool-f8d8-20.md#open-questions) |
| [`01:D387`](../native-code/x3/x3-pool-f527-28.md) | `00D387` | Shared $F527 follower for IDs $28 and $29 | 0 | 240/242 | 13/17 | [3](../native-code/x3/x3-pool-f527-28.md#open-questions) |
| [`01:D854`](../native-code/x3/x3-shared-01d854.md) | `00D854` | Full HP pickup requests around the reserve writes | 3 | 6/6 | n/a | [3](../native-code/x3/x3-shared-01d854.md#open-questions) |
| [`01:D933`](../native-code/x3/x3-shared-01dabd.md) | `00D933` | Three pickup descriptor selectors and refresh timing | 3 | 55/55 | 3/3 | [3](../native-code/x3/x3-shared-01dabd.md#open-questions) |
| [`01:E08B`](../native-code/x3/x3-service-01e317.md) | `00E08B` | Door panels update the world before queuing visible tile rows | 0 | 379/382 | 3/8 | [4](../native-code/x3/x3-service-01e317.md#open-questions) |
| [`01:E125`](../native-code/x3/x3-service-04d4c9.md) | `00E125` | Selective slot cleanup at doors, Ride Armor stations and capsules | 0 | 163/163 | 13/13 | [4](../native-code/x3/x3-service-04d4c9.md#open-questions) |
| [`01:E3E5`](../native-code/x3/x3-shared-01e3e5.md) | `00E3E5` | Door fallthrough and its two descending Cx4 writes | 1 | 11/11 | 2/2 | [3](../native-code/x3/x3-shared-01e3e5.md#open-questions) |
| [`01:E8A7`](../native-code/x3/x3-shared-01e8ed.md) | `00E8A7` | Heart Tank motion before contact and the three miss exits | 6 | 43/43 | 5/5 | [4](../native-code/x3/x3-shared-01e8ed.md#open-questions) |
| [`01:ECCC`](../native-code/x3/x3-shared-01eccc.md) | `00ECCC` | Unused by the eight rematch pads, effect $10 action $1A | 3 | 43/43 | 4/4 | [4](../native-code/x3/x3-shared-01eccc.md#open-questions) |
| [`01:ECEC`](../native-code/x3/x3-doppler-route.md) | `00ECEC` | Vile fortress access, pilot outcomes and Doppler II selection | 0 | 220/274 | 22/36 | [4](../native-code/x3/x3-doppler-route.md#open-questions) |
| [`01:ED81`](../native-code/x3/x3-shared-01ed81.md) | `00ED81` | X2 scene handlers retained outside the ordinary X3 dispatch tables | 41 | 337/339 | 31/33 | [4](../native-code/x3/x3-shared-01ed81.md#open-questions) |
| [`01:FB83`](../native-code/x3/x3-shared-01fcb5.md) | `00FB83` | Trapper scanner script cache, turns and alarm heading | 1 | 103/103 | 13/13 | [3](../native-code/x3/x3-shared-01fcb5.md#open-questions) |

## Banco 02

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`02:C55A`](../native-code/x3/x3-shared-02c584.md) | `01455A` | Horizontal patch boundary, tail-first queue and row packing | 2 | 105/105 | 7/8 | [3](../native-code/x3/x3-shared-02c584.md#open-questions) |
| [`02:D58A`](../native-code/x3/x3-event-0b.md) | `01558A` | Checkpoint direction and one-time admission | 0 | 236/239 | 17/20 | [5](../native-code/x3/x3-event-0b.md#open-questions) |
| [`02:D5DA`](../native-code/x3/x3-shared-02d5da.md) | `0155DA` | Drill Waying range, shared draw queues and contact on a full queue | 1 | 141/141 | 12/12 | [2](../native-code/x3/x3-shared-02d5da.md#open-questions) |
| [`02:D636`](../native-code/x3/x3-pool-f8d8-1d.md) | `015636` | Godkarmachine projectile $1D, wall split, steering pair and attached cannon | 0 | 405/964 | 32/81 | [3](../native-code/x3/x3-pool-f8d8-1d.md#open-questions) |
| [`02:D6F8`](../native-code/x3/x3-air-dash.md) | `0156F8` | Forward air dash, recovery and ordinary jump release | 37 | 209/289 | 19/39 | [4](../native-code/x3/x3-air-dash.md#open-questions) |
| [`02:D6F8`](../native-code/x3/x3-pool-f8d8-1f.md) | `0156F8` | Byte magnet and player carriers in the X3 projectile pool | 0 | 440/817 | 39/88 | [5](../native-code/x3/x3-pool-f8d8-1f.md#open-questions) |
| [`02:D6F8`](../native-code/x3/x3-pool-f8d8-23.md) | `0156F8` | Toxic Seahorse acid orbs, droplet splits and paired rebounds | 0 | 162/816 | 10/66 | [4](../native-code/x3/x3-pool-f8d8-23.md#open-questions) |
| [`02:D76C`](../native-code/x3/x3-shared-02d76c.md) | `01576C` | Unsigned vertical acceleration and the shared two-axis position update | 0 | 265/909 | 20/77 | [4](../native-code/x3/x3-shared-02d76c.md#open-questions) |
| [`02:D859`](../native-code/x3/x3-pool-f527-38.md) | `015859` | Type 1 $38 follows a global mode and expires after 60 eligible ticks | 0 | 295/295 | 23/25 | [3](../native-code/x3/x3-pool-f527-38.md#open-questions) |
| [`02:D8F8`](../native-code/x3/x3-actor-0a.md) | `0158F8` | Carry Arm transport, attachment and projectile handoff in the $FA2F actor pool | 0 | 39/481 | 3/48 | [3](../native-code/x3/x3-actor-0a.md#open-questions) |
| [`02:DB50`](../native-code/x3/x3-shared-02db76.md) | `015B50` | Gravity Well pull, capture window and four signed speed bands | 3 | 134/134 | 14/14 | [4](../native-code/x3/x3-shared-02db76.md#open-questions) |
| [`02:DC4D`](../native-code/x3/x3-shared-02dc4d.md) | `015C4D` | Gravity Well fragment requests, RNG order and velocity assignment | 1 | 23/23 | 2/2 | [2](../native-code/x3/x3-shared-02dc4d.md#open-questions) |
| [`02:DDF6`](../native-code/x3/x3-shared-02ddfe.md) | `015DF6` | Shared boss and projectile reaction at $02:DDFE | 0 | 182/398 | 11/57 | [3](../native-code/x3/x3-shared-02ddfe.md#open-questions) |
| [`02:DF64`](../native-code/x3/x3-service-02df64.md) | `015F64` | When a flash counter changes damage, motion or capture | 0 | 265/442 | 20/55 | [5](../native-code/x3/x3-service-02df64.md#open-questions) |
| [`02:DFF7`](../native-code/x3/x3-shared-02dff7.md) | `015FF7` | Two palette snapshots and different refill bounds for Vile and Doppler | 1 | 88/88 | 6/6 | [2](../native-code/x3/x3-shared-02dff7.md#open-questions) |
| [`02:E3EB`](../native-code/x3/x3-shared-02e572.md) | `0163EB` | Rolling Rock stationary smoke, displacement pairs and reused priorities | 1 | 122/156 | 4/6 | [2](../native-code/x3/x3-shared-02e572.md#open-questions) |
| [`02:EB08`](../native-code/x3/x3-shared-03aef9.md) | `016B08` | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory | 23 | 231/231 | 26/28 | [6](../native-code/x3/x3-shared-03aef9.md#open-questions) |
| [`02:EC70`](../native-code/x3/x3-shared-02f02d.md) | `016C70` | Maoh impact allocates a prefix of four effects | 1 | 69/72 | 6/8 | [3](../native-code/x3/x3-shared-02f02d.md#open-questions) |
| [`02:ECD4`](../native-code/x3/x3-shared-02edbc.md) | `016CD4` | Maoh impact reads ten map cells and commits eleven | 1 | 180/188 | 31/32 | [3](../native-code/x3/x3-shared-02edbc.md#open-questions) |
| [`02:F263`](../native-code/x3/x3-shared-02f2fe.md) | `017263` | Current spray, first motion and pre-move lifetime | 7 | 28/28 | 4/4 | [5](../native-code/x3/x3-shared-02f2fe.md#open-questions) |
| [`02:F2A7`](../native-code/x3/x3-shared-02f2de.md) | `0172A7` | Nine additional small-effect actions and their release gates | 9 | 75/75 | 9/9 | [3](../native-code/x3/x3-shared-02f2de.md#open-questions) |
| [`02:F2A7`](../native-code/x3/x3-shared-02f36f.md) | `0172A7` | Detached Frost Shield trail, following the slot through the terminal marker | 2 | 14/14 | 1/1 | [3](../native-code/x3/x3-shared-02f36f.md#open-questions) |

## Banco 03

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`03:807D`](../native-code/x3/x3-shared-03807d.md) | `01807D` | Stage Select transfer requests from weapon ownership flags | 24 | 442/496 | 30/45 | [6](../native-code/x3/x3-shared-03807d.md#open-questions) |
| [`03:822D`](../native-code/x3/x3-shared-03822d.md) | `01822D` | Stage Select preview, cursor changes, arrival test and three-part transfer | 23 | 432/432 | 19/24 | [3](../native-code/x3/x3-shared-03822d.md#open-questions) |
| [`03:874C`](../native-code/x3/x3-shared-03874c.md) | `01874C` | Map inspection, optional setup, display bridge and label queue | 3 | 159/159 | 4/6 | [4](../native-code/x3/x3-shared-03874c.md#open-questions) |
| [`03:87B1`](../native-code/x3/x3-shared-0388c1.md) | `0187B1` | Map inspection, signed row alignment, map and material views | 5 | 260/260 | 10/10 | [4](../native-code/x3/x3-shared-0388c1.md#open-questions) |
| [`03:87B1`](../native-code/x3/x3-shared-038b1b.md) | `0187B1` | Map inspection, previous point, new cursor and shared map writes | 2 | 235/235 | 14/14 | [4](../native-code/x3/x3-shared-038b1b.md#open-questions) |
| [`03:8DA5`](../native-code/x3/x3-shared-039005.md) | `018DA5` | Gameplay meter dispatch, refresh bits and overlapping terminal records | 13 | 350/350 | 19/19 | [3](../native-code/x3/x3-shared-039005.md#open-questions) |
| [`03:8DA5`](../native-code/x3/x3-shared-0392bf.md) | `018DA5` | The boss meter keeps 24 reserved entries for its final hide and release pass | 7 | 176/176 | 8/8 | [3](../native-code/x3/x3-shared-0392bf.md#open-questions) |
| [`03:9403`](../native-code/x3/x3-shared-039683.md) | `019403` | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test | 8 | 195/201 | 23/29 | [2](../native-code/x3/x3-shared-039683.md#open-questions) |
| [`03:9403`](../native-code/x3/x3-shared-03a5ec.md) | `019403` | Ride Armor camera retention before the action pass | 1 | 22/22 | 2/2 | [3](../native-code/x3/x3-shared-03a5ec.md#open-questions) |
| [`03:947F`](../native-code/x3/x3-shared-03a4b7.md) | `01947F` | Ride Armor warning reloads the old interval and reaches destruction on visit 494 | 1 | 54/54 | 8/8 | [3](../native-code/x3/x3-shared-03a4b7.md#open-questions) |
| [`03:94A3`](../native-code/x3/x3-shared-03a554.md) | `0194A3` | Ride Armor recoil snapshots, integration and grounded effects | 2 | 93/93 | 8/8 | [3](../native-code/x3/x3-shared-03a554.md#open-questions) |
| [`03:94D3`](../native-code/x3/x3-shared-03a3b2.md) | `0194D3` | Ride Armor double tap, Dash button and drill arbitration | 5 | 159/161 | 33/37 | [3](../native-code/x3/x3-shared-03a3b2.md#open-questions) |
| [`03:94D3`](../native-code/x3/x3-shared-03a74d.md) | `0194D3` | Kangaroo charge advances before the water and action checks | 1 | 62/62 | 13/13 | [3](../native-code/x3/x3-shared-03a74d.md#open-questions) |
| [`03:94DC`](../native-code/x3/x3-shared-03a7bf.md) | `0194DC` | Ride Armor water sample, persistent flood timer and gravity byte | 3 | 70/70 | 8/9 | [3](../native-code/x3/x3-shared-03a7bf.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039546.md) | `0194E8` | Unproven vehicle action $2E cycles paired images and offsets the pilot | 8 | 55/55 | 8/8 | [3](../native-code/x3/x3-shared-039546.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-0395a6.md) | `0194E8` | Station replacement, mounting and model-specific initialization | 3 | 26/26 | 2/2 | [6](../native-code/x3/x3-shared-0395a6.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-03960e.md) | `0194E8` | Ride Armor boarding sensor, handoff and delayed script completion | 5 | 162/162 | 20/20 | [2](../native-code/x3/x3-shared-03960e.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039767.md) | `0194E8` | Frog ground steps and the two marker-gated leaps | 29 | 145/152 | 15/21 | [3](../native-code/x3/x3-shared-039767.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-0397f4.md) | `0194E8` | Ground ranged pose publishes the accumulator left by the water check | 3 | 57/57 | 6/7 | [2](../native-code/x3/x3-shared-0397f4.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039815.md) | `0194E8` | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals | 10 | 85/90 | 13/16 | [3](../native-code/x3/x3-shared-039815.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-0399b0.md) | `0194E8` | Ride Armor jump can integrate horizontal motion twice at takeoff | 7 | 88/88 | 13/14 | [3](../native-code/x3/x3-shared-0399b0.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039a5e.md) | `0194E8` | Occupied Ride Armor landing accepts attacks and steering while ignoring an isolated Jump | 4 | 82/84 | 9/12 | [3](../native-code/x3/x3-shared-039a5e.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039ada.md) | `0194E8` | Air punch preserves facing and can keep a live weapon on landing | 7 | 75/75 | 11/11 | [4](../native-code/x3/x3-shared-039ada.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039b56.md) | `0194E8` | Ride Armor dash exit, 65th movement and end-script controls | 4 | 109/113 | 15/22 | [2](../native-code/x3/x3-shared-039b56.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039c28.md) | `0194E8` | A dash strike consumes its remaining dash even at rest and keeps the step on exit | 8 | 117/117 | 18/23 | [4](../native-code/x3/x3-shared-039c28.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039d79.md) | `0194E8` | Ride Armor fall handoff, Hawk thrust, signed cap and two touchdown paths | 4 | 93/97 | 12/18 | [3](../native-code/x3/x3-shared-039d79.md#open-questions) |
| [`03:94E8`](../native-code/x3/x3-shared-039f6e.md) | `0194E8` | Ride Armor centering walks or leaps toward a whole-pixel goal | 22 | 269/270 | 25/29 | [5](../native-code/x3/x3-shared-039f6e.md#open-questions) |
| [`03:9510`](../native-code/x3/x3-shared-03a4d0.md) | `019510` | Ride Armor destruction phases, release routes and effect attempts | 9 | 162/162 | 7/7 | [8](../native-code/x3/x3-shared-03a4d0.md#open-questions) |
| [`03:A1B4`](../native-code/x3/x3-shared-03a39e.md) | `01A1B4` | Ride Armor pilot copy, blink and final boundary checks | 5 | 98/98 | 13/13 | [3](../native-code/x3/x3-shared-03a39e.md#open-questions) |
| [`03:A25C`](../native-code/x3/x3-shared-03a25c.md) | `01A25C` | Ride Armor dismount gate and same-visit Frog shot priority | 17 | 212/220 | 24/31 | [2](../native-code/x3/x3-shared-03a25c.md#open-questions) |
| [`03:A2C3`](../native-code/x3/x3-shared-039b4b.md) | `01A2C3` | Ride Armor launcher interlock samples the previous script flag | 1 | 34/45 | 4/9 | [3](../native-code/x3/x3-shared-039b4b.md#open-questions) |
| [`03:A5D4`](../native-code/x3/x3-shared-01c7a0.md) | `01A5D4` | Kangaroo drill follower allocation can wrap a retained subtype into a second head | 1 | 75/75 | 8/8 | [2](../native-code/x3/x3-shared-01c7a0.md#open-questions) |
| [`03:A822`](../native-code/x3/x3-shared-03afd5.md) | `01A822` | Checkpoint three and the two fixed actors paired with stage 00 event $19 | 19 | 99/99 | 8/8 | [7](../native-code/x3/x3-shared-03afd5.md#open-questions) |
| [`03:A822`](../native-code/x3/x3-shared-03b0dc.md) | `01A822` | REX-2000, the fixed actor timer and the two window attempts | 15 | 115/115 | 7/7 | [7](../native-code/x3/x3-shared-03b0dc.md#open-questions) |
| [`03:A822`](../native-code/x3/x3-shared-03ba33.md) | `01A822` | Checkpoint four and the first-update exception to the queued-work gate | 7 | 42/42 | 6/6 | [4](../native-code/x3/x3-shared-03ba33.md#open-questions) |
| [`03:A822`](../native-code/x3/x3-shared-048e49.md) | `01A822` | Scene character palette versus pause cursor preview | 4 | 69/69 | 5/5 | [2](../native-code/x3/x3-shared-048e49.md#open-questions) |
| [`03:A841`](../native-code/x3/x3-shared-03a85c.md) | `01A841` | Intro fixed actor, linked flight and release to the player | 9 | 100/100 | 5/5 | [4](../native-code/x3/x3-shared-03a85c.md#open-questions) |
| [`03:AA02`](../native-code/x3/x3-shared-03aae9.md) | `01AA02` | Intro actor $62, paired effects and release of the parent | 12 | 145/145 | 10/10 | [3](../native-code/x3/x3-shared-03aae9.md#open-questions) |
| [`03:AA02`](../native-code/x3/x3-shared-03ac7c.md) | `01AA02` | Intro handoff to Zero, ordered player requests and a deferred load | 5 | 60/60 | 2/2 | [5](../native-code/x3/x3-shared-03ac7c.md#open-questions) |
| [`03:AA94`](../native-code/x3/x3-shared-03bb75.md) | `01AA94` | Intro fixed scene assembly switch and first pending image | 1 | 62/63 | n/a | [2](../native-code/x3/x3-shared-03bb75.md#open-questions) |
| [`03:AD0F`](../native-code/x3/x3-shared-03ad9c.md) | `01AD0F` | Intro rescue, the two ground checks and the return from Zero to X | 11 | 122/122 | 9/9 | [4](../native-code/x3/x3-shared-03ad9c.md#open-questions) |
| [`03:AFBA`](../native-code/x3/x3-shared-03afba.md) | `01AFBA` | Actor $64 dialogue requests with a higher, wider window | 1 | 69/100 | 3/8 | [2](../native-code/x3/x3-shared-03afba.md#open-questions) |
| [`03:B373`](../native-code/x3/x3-shared-03b3ad.md) | `01B373` | Stage 0D first trigger, scripted crossing and release of both holds | 11 | 94/94 | 4/4 | [4](../native-code/x3/x3-shared-03b3ad.md#open-questions) |
| [`03:B38E`](../native-code/x3/x3-shared-03ba9d.md) | `01B38E` | Alternate saber owner palette pair before refresh key reset | 1 | 77/77 | 4/4 | [2](../native-code/x3/x3-shared-03ba9d.md#open-questions) |
| [`03:B53D`](../native-code/x3/x3-shared-03b6c8.md) | `01B53D` | Stage 0D actor $64, fixed mode $12 and the ordinary departure | 17 | 129/129 | 11/11 | [5](../native-code/x3/x3-shared-03b6c8.md#open-questions) |
| [`03:B53D`](../native-code/x3/x3-shared-03b80e.md) | `01B53D` | Actor $64 alternate contact, tracking and the clear-bit checkpoint route | 12 | 110/110 | 12/12 | [5](../native-code/x3/x3-shared-03b80e.md#open-questions) |
| [`03:B867`](../native-code/x3/x3-shared-03b89f.md) | `01B867` | Fixed-color window shadows between the partial save and initial bounds | 1 | 63/63 | n/a | [3](../native-code/x3/x3-shared-03b89f.md#open-questions) |
| [`03:B960`](../native-code/x3/x3-shared-04b4bc.md) | `01B960` | Whole-palette brightening from the scene countdown and lethal action | 2 | 75/76 | 8/10 | [3](../native-code/x3/x3-shared-04b4bc.md#open-questions) |
| [`03:BB11`](../native-code/x3/x3-shared-03bb11.md) | `01BB11` | Alternate saber owner, marker timing and the two-byte refresh test | 0 | 510/510 | 41/45 | [3](../native-code/x3/x3-shared-03bb11.md#open-questions) |
| [`03:C861`](../native-code/x3/x3-boss-damage.md) | `01C861` | Boss flash countdown, damage response and Blizzard Buffalo receiver changes | 0 | 106/178 | 8/19 | [4](../native-code/x3/x3-boss-damage.md#open-questions) |
| [`03:C8B8`](../native-code/x3/x3-shared-03c8b8.md) | `01C8B8` | Blizzard Buffalo, loading gate, approach and health clock | 10 | 82/82 | 6/6 | [2](../native-code/x3/x3-shared-03c8b8.md#open-questions) |
| [`03:C8D1`](../native-code/x3/x3-shared-03cfd9.md) | `01C8D1` | Blizzard Buffalo entry prepares two disabled window channels | 1 | 50/50 | 3/3 | [2](../native-code/x3/x3-shared-03cfd9.md#open-questions) |
| [`03:C975`](../native-code/x3/x3-service-03cde0.md) | `01C975` | Buffalo movement effects and the small-slot allocator | 0 | 159/159 | 12/13 | [3](../native-code/x3/x3-service-03cde0.md#open-questions) |
| [`03:CA08`](../native-code/x3/x3-blizzard-buffalo.md) | `01CA08` | Blizzard Buffalo grab, wall priority and contact damage after a slam | 2 | 235/256 | 26/36 | [3](../native-code/x3/x3-blizzard-buffalo.md#open-questions) |
| [`03:CAA7`](../native-code/x3/x3-shared-03caa7.md) | `01CAA7` | Blizzard Buffalo, decisions before the second charge or grab | 12 | 98/98 | 9/9 | [2](../native-code/x3/x3-shared-03caa7.md#open-questions) |
| [`03:CB2E`](../native-code/x3/x3-shared-03cb75.md) | `01CB2E` | Blizzard Buffalo, impact priority, charge recovery and later contact | 6 | 37/37 | 5/5 | [4](../native-code/x3/x3-shared-03cb75.md#open-questions) |
| [`03:CBBB`](../native-code/x3/x3-shared-03cbbb.md) | `01CBBB` | Blizzard Buffalo, three throw attempts and the final wait | 5 | 30/30 | 3/3 | [2](../native-code/x3/x3-shared-03cbbb.md#open-questions) |
| [`03:D0EB`](../native-code/x3/x3-crush-crawfish.md) | `01D0EB` | Crush Crawfish detached pincer and owner acknowledgment | 0 | 90/300 | 4/18 | [4](../native-code/x3/x3-crush-crawfish.md#open-questions) |
| [`03:D821`](../native-code/x3/x3-shared-03dae7.md) | `01D821` | Ride Armor selector register setup, active table and 52-visit reveal | 2 | 96/96 | 1/2 | [3](../native-code/x3/x3-shared-03dae7.md#open-questions) |
| [`03:DB75`](../native-code/x3/x3-shared-03db75.md) | `01DB75` | Ride Armor station beam, live green samples and deployment timing | 3 | 217/217 | 9/11 | [3](../native-code/x3/x3-shared-03db75.md#open-questions) |

## Banco 04

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`04:8000`](../native-code/x3/x3-player-states.md) | `020000` | Player dispatch, walk startup and direction-dependent ground speed | 138 | 416/448 | 48/68 | [5](../native-code/x3/x3-player-states.md#open-questions) |
| [`04:8000`](../native-code/x3/x3-service-04b497.md) | `020000` | Dash effect $0B allocation, scheduling and retirement | 12 | 185/186 | 18/18 | [5](../native-code/x3/x3-service-04b497.md#open-questions) |
| [`04:8002`](../native-code/x3/x3-hyper-charge.md) | `020002` | Hyper Charge selection, stock latches and conditional energy debit | 17 | 330/378 | 37/74 | [4](../native-code/x3/x3-hyper-charge.md#open-questions) |
| [`04:8002`](../native-code/x3/x3-service-04a89d.md) | `020002` | Ladder entry, signed climbing motion and the lethal-contact action | 0 | 121/332 | 8/41 | [3](../native-code/x3/x3-service-04a89d.md#open-questions) |
| [`04:8002`](../native-code/x3/x3-service-04b871.md) | `020002` | Wall slide hold and shared 24-bit velocity integration | 0 | 187/200 | 12/13 | [4](../native-code/x3/x3-service-04b871.md#open-questions) |
| [`04:8002`](../native-code/x3/x3-terrain-motion.md) | `020002` | Player ice carry and half-pixel floor conveyors | 4 | 181/186 | 17/28 | [3](../native-code/x3/x3-terrain-motion.md#open-questions) |
| [`04:801B`](../native-code/x3/x3-shared-04b162.md) | `02001B` | Player gravity latch and post-movement wall dust use the same water comparison | 5 | 89/89 | 13/13 | [4](../native-code/x3/x3-shared-04b162.md#open-questions) |
| [`04:801D`](../native-code/x3/x3-shared-04b209.md) | `02001D` | Player terrain $30 entry and $31 edges share the small effect pool | 2 | 125/126 | 12/14 | [3](../native-code/x3/x3-shared-04b209.md#open-questions) |
| [`04:8049`](../native-code/x3/x3-shared-04afbf.md) | `020049` | Shoulder eligibility, post-selection updates and the pause cleanup bridge | 33 | 112/112 | 18/19 | [3](../native-code/x3/x3-shared-04afbf.md#open-questions) |
| [`04:804E`](../native-code/x3/x3-shared-04b7c5.md) | `02004E` | Charged Tornado Fang admission, failed reservation and pose recovery | 43 | 73/73 | 18/18 | [3](../native-code/x3/x3-shared-04b7c5.md#open-questions) |
| [`04:8054`](../native-code/x3/x3-service-04b645.md) | `020054` | Player entry, stage coordinates and contact descriptor pairs | 18 | 253/289 | 13/21 | [4](../native-code/x3/x3-service-04b645.md#open-questions) |
| [`04:8088`](../native-code/x3/x3-service-04a63c.md) | `020088` | Ordinary player animation family and transfer selection | 0 | 157/165 | 16/20 | [4](../native-code/x3/x3-service-04a63c.md#open-questions) |
| [`04:820A`](../native-code/x3/x3-shared-04a93f.md) | `02020A` | On-foot ground dash eligibility, wall buffer and competing inputs | 2 | 71/71 | 15/21 | [3](../native-code/x3/x3-shared-04a93f.md#open-questions) |
| [`04:820A`](../native-code/x3/x3-shared-04b104.md) | `02020A` | Quarter-health selector bias and the idle recovery latch | 1 | 24/24 | 5/5 | [2](../native-code/x3/x3-shared-04b104.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-04823f.md) | `02023F` | Player action directory, capture, alignment and checkpoint-four poses | 37 | 138/138 | 9/9 | [3](../native-code/x3/x3-shared-04823f.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-0486f8.md) | `02023F` | Conditional player action $74, horizontal input latch and two release paths | 12 | 120/123 | 14/16 | [4](../native-code/x3/x3-shared-0486f8.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-048d6d.md) | `02023F` | Pause request $76, exchanging X and Zero during the two animations | 13 | 95/95 | 6/6 | [3](../native-code/x3/x3-shared-048d6d.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-048e9f.md) | `02023F` | Helmet map action $78, nineteen phase offsets and palette timing | 4 | 243/253 | 11/15 | [3](../native-code/x3/x3-shared-048e9f.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-04a009.md) | `02023F` | Ride armor pilot animation follows the vehicle visit | 2 | 16/16 | 2/2 | [3](../native-code/x3/x3-shared-04a009.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-04a09e.md) | `02023F` | Dialogue departure, upward integration and the transition byte | 4 | 41/41 | 3/3 | [4](../native-code/x3/x3-shared-04a09e.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-04a106.md) | `02023F` | Capsule pose request, marker order and crystal capacity | 6 | 31/31 | 3/4 | [3](../native-code/x3/x3-shared-04a106.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-shared-04a6bf.md) | `02023F` | Player action $72, charged Triad markers and the shared equipment triplet | 8 | 48/48 | 5/5 | [5](../native-code/x3/x3-shared-04a6bf.md#open-questions) |
| [`04:823F`](../native-code/x3/x3-vertical-dash.md) | `02023F` | Vertical dash input, movement and stop timing | 0 | 89/215 | 9/37 | [4](../native-code/x3/x3-vertical-dash.md#open-questions) |
| [`04:830B`](../native-code/x3/x3-service-04a407.md) | `02030B` | Fixed firing poses, shot limits and deferred actions | 31 | 138/178 | 12/27 | [4](../native-code/x3/x3-service-04a407.md#open-questions) |
| [`04:8401`](../native-code/x3/x3-service-04a32f.md) | `020401` | Walking shot admission and phase-preserving launch | 0 | 125/136 | 19/28 | [3](../native-code/x3/x3-service-04a32f.md#open-questions) |
| [`04:84B6`](../native-code/x3/x3-service-04b723.md) | `0204B6` | Ladder-body mount probes and signed horizontal alignment | 0 | 35/88 | 1/14 | [3](../native-code/x3/x3-service-04b723.md#open-questions) |
| [`04:8529`](../native-code/x3/x3-service-04c988.md) | `020529` | Ordered headroom probes and jump priority across airborne actions | 0 | 131/330 | 8/72 | [4](../native-code/x3/x3-service-04c988.md#open-questions) |
| [`04:8564`](../native-code/x3/x3-shared-0493d9.md) | `020564` | Surface jump from fall, delayed launch and the first vertical step | 5 | 28/28 | 4/4 | [3](../native-code/x3/x3-shared-0493d9.md#open-questions) |
| [`04:8573`](../native-code/x3/x3-wall-contact.md) | `020573` | Wall slide, kick preparation and airborne pose handoff | 21 | 300/333 | 19/42 | [3](../native-code/x3/x3-wall-contact.md#open-questions) |
| [`04:85B8`](../native-code/x3/x3-service-04a6fe.md) | `0205B8` | Ground jump speed selection and recovery input windows | 16 | 130/148 | 8/20 | [4](../native-code/x3/x3-service-04a6fe.md#open-questions) |
| [`04:8620`](../native-code/x3/x3-shared-04862b.md) | `020620` | Hurt entry selects stock by weapon and exits into fall without a floor | 6 | 29/29 | 5/5 | [3](../native-code/x3/x3-shared-04862b.md#open-questions) |
| [`04:8C7F`](../native-code/x3/x3-shared-048cd4.md) | `020C7F` | Window state restoration, the skipped mask save and both station exits | 1 | 154/154 | 4/4 | [2](../native-code/x3/x3-shared-048cd4.md#open-questions) |
| [`04:8FA3`](../native-code/x3/x3-shared-049036.md) | `020FA3` | Helmet map marker coordinates, ownership masks and linked effects | 3 | 146/148 | 7/11 | [3](../native-code/x3/x3-shared-049036.md#open-questions) |
| [`04:9230`](../native-code/x3/x3-shared-04a81c.md) | `021230` | Helmet map admission from checkpoint recovery and the stage-seven callback | 8 | 106/106 | 12/12 | [3](../native-code/x3/x3-shared-04a81c.md#open-questions) |
| [`04:9481`](../native-code/x3/x3-shared-0494a9.md) | `021481` | Second ground arm shot, Jump priority and support-loss handoff | 2 | 14/14 | 2/2 | [3](../native-code/x3/x3-shared-0494a9.md#open-questions) |
| [`04:956B`](../native-code/x3/x3-actor-17.md) | `02156B` | Player action $5A, a moving actor and a detaching effect | 0 | 321/321 | 17/21 | [3](../native-code/x3/x3-actor-17.md#open-questions) |
| [`04:956D`](../native-code/x3/x3-shared-049672.md) | `02156D` | Opening flight, the two camera thresholds and a word-sized pose | 3 | 46/46 | 5/5 | [5](../native-code/x3/x3-shared-049672.md#open-questions) |
| [`04:97C6`](../native-code/x3/x3-shared-07fd20.md) | `0217C6` | Diagonal scene particles consume a second draw only on allocation | 2 | 123/123 | 9/9 | [3](../native-code/x3/x3-shared-07fd20.md#open-questions) |
| [`04:9B0B`](../native-code/x3/x3-shared-049b0b.md) | `021B0B` | Airborne second arm shot after the emission check | 4 | 17/17 | 2/2 | [4](../native-code/x3/x3-shared-049b0b.md#open-questions) |
| [`04:9C31`](../native-code/x3/x3-shared-049c31.md) | `021C31` | Interrupted first airborne arm shot and pending request ownership | 0 | 331/556 | 28/87 | [3](../native-code/x3/x3-shared-049c31.md#open-questions) |
| [`04:A873`](../native-code/x3/x3-shared-04a873.md) | `022873` | Grounded first arm action $4A across stock release, Hyper Charge and landing | 41 | 483/644 | 49/114 | [4](../native-code/x3/x3-shared-04a873.md#open-questions) |
| [`04:AA85`](../native-code/x3/x3-service-04b6d6.md) | `022A85` | Player palette selection, blink timing and descriptor writes | 0 | 140/152 | 12/15 | [4](../native-code/x3/x3-service-04b6d6.md#open-questions) |
| [`04:AB15`](../native-code/x3/x3-shared-04ae9b.md) | `022B15` | Wall Hyper Charge restores the limit even after a failed launch | 7 | 50/50 | 3/3 | [3](../native-code/x3/x3-shared-04ae9b.md#open-questions) |
| [`04:ABA0`](../native-code/x3/x3-service-04ad76.md) | `022BA0` | Charge release and stored-shot blink preservation | 0 | 229/298 | 20/50 | [4](../native-code/x3/x3-service-04ad76.md#open-questions) |
| [`04:AC46`](../native-code/x3/x3-z-saber.md) | `022C46` | Z-Saber stock, action dispatch and marker timing | 0 | 370/421 | 32/72 | [4](../native-code/x3/x3-z-saber.md#open-questions) |
| [`04:AF42`](../native-code/x3/x3-shared-049c1e.md) | `022F42` | Z-Saber action clocks, falling speed and weapon scan order | 36 | 156/162 | 20/21 | [6](../native-code/x3/x3-shared-049c1e.md#open-questions) |
| [`04:B58A`](../native-code/x3/x3-shared-04c8e4.md) | `02358A` | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces | 8 | 143/143 | 13/17 | [4](../native-code/x3/x3-shared-04c8e4.md#open-questions) |
| [`04:B668`](../native-code/x3/x3-shared-04b66b.md) | `023668` | Isolated effect $10/$11 constructor and eight-dispatch lifetime | 1 | 85/85 | 9/9 | [3](../native-code/x3/x3-shared-04b66b.md#open-questions) |
| [`04:B6D0`](../native-code/x3/x3-service-04b6d0.md) | `0236D0` | Player palette wrapper, effect reset and restored object lists | 0 | 196/230 | 13/30 | [4](../native-code/x3/x3-service-04b6d0.md#open-questions) |
| [`04:B9AF`](../native-code/x3/x3-service-04b9b2.md) | `0239AF` | Family zero linked-record setup and relative group loops | 6 | 106/106 | 5/5 | [3](../native-code/x3/x3-service-04b9b2.md#open-questions) |
| [`04:BE4F`](../native-code/x3/x3-service-04be4f.md) | `023E4F` | Signed material probes and mutable scene maps | 0 | 299/300 | 13/14 | [3](../native-code/x3/x3-service-04be4f.md#open-questions) |
| [`04:C535`](../native-code/x3/x3-shared-04c627.md) | `024535` | Four half slopes, strict depth and separate horizontal effects | 8 | 123/123 | 17/17 | [3](../native-code/x3/x3-shared-04c627.md#open-questions) |
| [`04:C535`](../native-code/x3/x3-shared-04c719.md) | `024535` | Eight quarter slopes and live transfer of downhill drift onto level ice | 10 | 118/118 | 13/13 | [5](../native-code/x3/x3-shared-04c719.md#open-questions) |
| [`04:C535`](../native-code/x3/x3-shared-04c7ff.md) | `024535` | Slope bases resample an upper cell and can recurse through several rows | 7 | 113/116 | 8/10 | [5](../native-code/x3/x3-shared-04c7ff.md#open-questions) |
| [`04:CA52`](../native-code/x3/x3-service-04ca52.md) | `024A52` | Wall probe priority and kick effect height | 4 | 114/116 | 12/18 | [5](../native-code/x3/x3-service-04ca52.md#open-questions) |
| [`04:CBC4`](../native-code/x3/x3-shared-04cbc4.md) | `024BC4` | Actor overlap search with an explicit self exclusion | 4 | 34/34 | 8/8 | [3](../native-code/x3/x3-shared-04cbc4.md#open-questions) |
| [`04:CC0E`](../native-code/x3/x3-shared-04cc0e.md) | `024C0E` | Charged Frost Shield projectile scan, response codes and reused rotor slot | 8 | 36/36 | 8/8 | [5](../native-code/x3/x3-shared-04cc0e.md#open-questions) |
| [`04:CD65`](../native-code/x3/x3-armor-shield.md) | `024D65` | Body armor damage, chip requests and the barrier effect | 46 | 348/390 | 38/57 | [7](../native-code/x3/x3-armor-shield.md#open-questions) |
| [`04:CFC7`](../native-code/x3/x3-service-04d757.md) | `024FC7` | Saved-contact reconstruction and stationary impact allocation | 5 | 332/339 | 32/33 | [3](../native-code/x3/x3-service-04d757.md#open-questions) |
| [`04:D2E1`](../native-code/x3/x3-shared-04d2e1.md) | `0252E1` | Three pending commands and the scripted Buster initialization | 4 | 48/48 | n/a | [5](../native-code/x3/x3-shared-04d2e1.md#open-questions) |
| [`04:D5F0`](../native-code/x3/x3-shared-04d66f.md) | `0255F0` | Reward result six, the reachable weights and the unused zero mask | 2 | 22/22 | 2/2 | [3](../native-code/x3/x3-shared-04d66f.md#open-questions) |
| [`04:D8CF`](../native-code/x3/x3-service-04d8cf.md) | `0258CF` | Stage $0C boss selection and the zero-HP weapon gate | 0 | 322/357 | 43/60 | [3](../native-code/x3/x3-service-04d8cf.md#open-questions) |
| [`04:DD69`](../native-code/x3/x3-shared-04dd88.md) | `025D69` | Moving wall correction, side masks and the pressure latch | 7 | 70/70 | 8/8 | [5](../native-code/x3/x3-shared-04dd88.md#open-questions) |
| [`04:DE22`](../native-code/x3/x3-shared-04de22.md) | `025E22` | Discrete launch velocity, coefficient selection and three-title execution controls | 18 | 185/185 | 16/16 | [4](../native-code/x3/x3-shared-04de22.md#open-questions) |
| [`04:F62D`](../native-code/x3/x3-shared-04f66f.md) | `02762D` | Head Gunner horizontal speed, steering and rising trail | 13 | 114/114 | 14/14 | [4](../native-code/x3/x3-shared-04f66f.md#open-questions) |
| [`04:FC91`](../native-code/x3/x3-shared-04fc91.md) | `027C91` | Victoroid horizontal shot, previous display flag and lifetime | 5 | 28/28 | 6/7 | [5](../native-code/x3/x3-shared-04fc91.md#open-questions) |
| [`04:FF29`](../native-code/x3/x3-shared-04ff43.md) | `027F29` | A bank-04 corridor lookalike consumes its own return byte | 8 | 51/51 | 3/3 | [5](../native-code/x3/x3-shared-04ff43.md#open-questions) |

## Banco 05

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`05:88B2`](../native-code/x3/x3-service-0588b2.md) | `0288B2` | Attract input state machine, progress restore and packed button transitions | 8 | 134/134 | 4/4 | [3](../native-code/x3/x3-service-0588b2.md#open-questions) |
| [`05:8F9B`](../native-code/x3/x3-shared-05925b.md) | `028F9B` | Background bosses, Maoh and Hotareeca at the defeat handoff | 25 | 296/315 | 17/30 | [8](../native-code/x3/x3-shared-05925b.md#open-questions) |
| [`05:93D1`](../native-code/x3/x3-shared-0593d1.md) | `0293D1` | Cap Sigma entrance, window admission, HP count and first jump | 18 | 132/132 | 7/7 | [4](../native-code/x3/x3-shared-0593d1.md#open-questions) |
| [`05:9518`](../native-code/x3/x3-shared-05979c.md) | `029518` | Sigma phase changes, the odd palette boundary and the virus handoff | 60 | 378/379 | 32/36 | [4](../native-code/x3/x3-shared-05979c.md#open-questions) |
| [`05:9520`](../native-code/x3/x3-shared-0595ec.md) | `029520` | Cap Sigma ground volley and projectile capacity | 5 | 65/69 | 6/7 | [7](../native-code/x3/x3-shared-0595ec.md#open-questions) |
| [`05:9525`](../native-code/x3/x3-shared-05953b.md) | `029525` | Cap and Kaiser Sigma damage rows and scan rearming | 4 | 135/135 | 17/19 | [9](../native-code/x3/x3-shared-05953b.md#open-questions) |
| [`05:9665`](../native-code/x3/x3-shared-059677.md) | `029665` | Cap Sigma jump windows, landing and airborne launch latch | 4 | 119/119 | 14/16 | [4](../native-code/x3/x3-shared-059677.md#open-questions) |
| [`05:96FF`](../native-code/x3/x3-shared-04e5c6.md) | `0296FF` | Cap Sigma shield interception and both throw paths | 2 | 135/135 | 10/10 | [5](../native-code/x3/x3-shared-04e5c6.md#open-questions) |
| [`05:97EF`](../native-code/x3/x3-pool-f8d8-2d.md) | `0297EF` | Stage 13 actor $5F and projectile $2D window hazard | 24 | 485/517 | 34/42 | [4](../native-code/x3/x3-pool-f8d8-2d.md#open-questions) |
| [`05:9948`](../native-code/x3/x3-shared-059948.md) | `029948` | Kaiser Sigma resource grants, BG2 selection and combat gate | 8 | 67/67 | 4/4 | [4](../native-code/x3/x3-shared-059948.md#open-questions) |
| [`05:9B55`](../native-code/x3/x3-shared-059c9d.md) | `029B55` | Kaiser Sigma traversal, landing and response from the linked part | 12 | 135/135 | 13/13 | [4](../native-code/x3/x3-shared-059c9d.md#open-questions) |
| [`05:9CF7`](../native-code/x3/x3-shared-059d04.md) | `029CF7` | Kaiser Sigma burst selection, projectile contention and window wait | 11 | 114/114 | 11/11 | [4](../native-code/x3/x3-shared-059d04.md#open-questions) |
| [`05:A00B`](../native-code/x3/x3-shared-05a00b.md) | `02A00B` | Virus entrance transfer order and repeated palette word | 5 | 27/27 | n/a | [3](../native-code/x3/x3-shared-05a00b.md#open-questions) |
| [`05:A216`](../native-code/x3/x3-shared-05a216.md) | `02A216` | Actor $60, paired CX4 records and the dynamic event $20 retry | 6 | 147/160 | 3/9 | [5](../native-code/x3/x3-shared-05a216.md#open-questions) |
| [`05:A6A7`](../native-code/x3/x3-shared-05aa37.md) | `02A6A7` | Vile pilot bullet companion and pre-movement rush trail | 2 | 38/46 | 2/5 | [3](../native-code/x3/x3-shared-05aa37.md#open-questions) |
| [`05:AA06`](../native-code/x3/x3-shared-05aad1.md) | `02AA06` | Vile exit passage orders three bursts and six foreground writes | 1 | 46/46 | 1/1 | [3](../native-code/x3/x3-shared-05aad1.md#open-questions) |
| [`05:AF16`](../native-code/x3/x3-shared-05b050.md) | `02AF16` | Vile Mk-II wreck bursts, palette-dependent exit and shield clock | 2 | 81/92 | 6/6 | [3](../native-code/x3/x3-shared-05b050.md#open-questions) |
| [`05:B02B`](../native-code/x3/x3-shared-05b02b.md) | `02B02B` | Vile Mk-II ram trail, global phase and movement veto | 1 | 72/106 | 3/8 | [2](../native-code/x3/x3-shared-05b02b.md#open-questions) |
| [`05:C837`](../native-code/x3/x3-capsule-restore.md) | `02C837` | Actor $5C waits for dialogue, restores four camera requests and retires on the next visit | 18 | 148/148 | 17/17 | [3](../native-code/x3/x3-capsule-restore.md#open-questions) |

## Banco 07

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`07:800E`](../native-code/x3/x3-shared-07829b.md) | `03800E` | CX4 opening request carries 36 triplets and 54 endpoint pairs | 2 | 74/74 | 2/2 | [3](../native-code/x3/x3-shared-07829b.md#open-questions) |
| [`07:809D`](../native-code/x3/x3-shared-07839e.md) | `03809D` | CPU opening line consumer, coordinate steps and the zero-key cache | 2 | 169/169 | 6/6 | [3](../native-code/x3/x3-shared-07839e.md#open-questions) |
| [`07:9089`](../native-code/x3/x3-shared-05a9cb.md) | `039089` | Bit and Byte from weapon overlap through dialogue, destruction or retreat | 38 | 381/385 | 28/36 | [9](../native-code/x3/x3-shared-05a9cb.md#open-questions) |
| [`07:9514`](../native-code/x3/x3-shared-05a398.md) | `039514` | Vile's two armor handoffs, finishing hit and three pilot outcomes | 59 | 532/547 | 43/52 | [9](../native-code/x3/x3-shared-05a398.md#open-questions) |
| [`07:A288`](../native-code/x3/x3-shared-07a22d.md) | `03A288` | Carry Arm carrier and attachment retire with different effect orders | 3 | 65/65 | 3/3 | [3](../native-code/x3/x3-shared-07a22d.md#open-questions) |
| [`07:ACC1`](../native-code/x3/x3-shared-02dc83.md) | `03ACC1` | Gravity Well shake, charged lift and Wall Cancer handoff | 4 | 74/74 | 9/10 | [4](../native-code/x3/x3-shared-02dc83.md#open-questions) |
| [`07:AD6F`](../native-code/x3/x3-shared-07afba.md) | `03AD6F` | Wall Cancer drop roll, centered effect and four orientation draws | 2 | 73/73 | 3/3 | [3](../native-code/x3/x3-shared-07afba.md#open-questions) |
| [`07:B057`](../native-code/x3/x3-shared-07b2ee.md) | `03B057` | Carry Arm dual HDMA setup, two vertical references and a moving window | 2 | 66/71 | 2/2 | [3](../native-code/x3/x3-shared-07b2ee.md#open-questions) |
| [`07:B9C5`](../native-code/x3/x3-shared-07baaa.md) | `03B9C5` | Terrain receivers, effect lists and the delayed cross-slot fragment test | 2 | 148/148 | 8/8 | [3](../native-code/x3/x3-shared-07baaa.md#open-questions) |
| [`07:CAAC`](../native-code/x3/x3-shared-07caac.md) | `03CAAC` | Ganseki Mine landing fragments, fixed selectors and partial allocation | 1 | 173/183 | 8/11 | [2](../native-code/x3/x3-shared-07caac.md#open-questions) |
| [`07:CB3F`](../native-code/x3/x3-shared-07cb3f.md) | `03CB3F` | Ganseki Mine destruction, four orientation draws and the fifth slot | 1 | 155/158 | 5/7 | [2](../native-code/x3/x3-shared-07cb3f.md#open-questions) |
| [`07:D164`](../native-code/x3/x3-shared-07d312.md) | `03D164` | Wild Tank emergence groups and trailing dust share one effect factory | 2 | 90/94 | 8/10 | [3](../native-code/x3/x3-shared-07d312.md#open-questions) |
| [`07:D41D`](../native-code/x3/x3-actor-victoroid-customer.md) | `03D41D` | Victoroid Customer armor link and grenade cycle | 0 | 245/534 | 15/49 | [6](../native-code/x3/x3-actor-victoroid-customer.md#open-questions) |
| [`07:D508`](../native-code/x3/x3-shared-07d508.md) | `03D508` | Victoroid destruction, late weapon-column choice and same-visit release | 7 | 45/45 | 8/8 | [4](../native-code/x3/x3-shared-07d508.md#open-questions) |
| [`07:D82C`](../native-code/x3/x3-actor-tombort.md) | `03D82C` | Tombort flight, wing slots and volley release | 0 | 139/753 | 10/64 | [4](../native-code/x3/x3-actor-tombort.md#open-questions) |
| [`07:DE18`](../native-code/x3/x3-shared-07de18.md) | `03DE18` | Atareeter paired trails, pass gate and partial pool admission | 1 | 65/75 | 4/7 | [2](../native-code/x3/x3-shared-07de18.md#open-questions) |
| [`07:EE2E`](../native-code/x3/x3-shared-07ee2e.md) | `03EE2E` | De Voux impact pieces, signed launch draws and rejected allocations | 1 | 149/149 | 8/8 | [2](../native-code/x3/x3-shared-07ee2e.md#open-questions) |

## Banco 08

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`08:8000`](../native-code/x3/x3-interrupts.md) | `040000` | Relocated NMI and IRQ dispatch, frame gates and controller sampling | 0 | 127/164 | 4/9 | [3](../native-code/x3/x3-interrupts.md#open-questions) |
| [`08:82CC`](../native-code/x3/x3-shared-0882cf.md) | `0402CC` | Four Mode 7 port writes after the inline queue jump | 4 | 8/8 | n/a | [3](../native-code/x3/x3-shared-0882cf.md#open-questions) |
| [`08:8303`](../native-code/x3/x3-service-7e219d.md) | `040303` | NMI channel 0 VRAM fills and three transfer queues | 2 | 180/180 | 10/18 | [3](../native-code/x3/x3-service-7e219d.md#open-questions) |
| [`08:830B`](../native-code/x3/x3-service-7e2043.md) | `04030B` | OAM source selection, palette requests and HDMA mask | 0 | 146/153 | 6/7 | [3](../native-code/x3/x3-service-7e2043.md#open-questions) |
| [`08:8311`](../native-code/x3/x3-service-7e2388.md) | `040311` | One-shot VRAM transfer following the paired Cx4 record consumer | 1 | 23/23 | 1/1 | [3](../native-code/x3/x3-service-7e2388.md#open-questions) |
| [`08:84C0`](../native-code/x3/x3-shared-0884e4.md) | `0404C0` | Odd opening IRQ, two channel-zero requests and scroll publication | 4 | 110/111 | 4/6 | [3](../native-code/x3/x3-shared-0884e4.md#open-questions) |
| [`08:9303`](../native-code/x3/x3-shared-03b23b.md) | `041303` | Stage $0B room $5B, Zero's intervention and the saber grant | 35 | 393/402 | 30/39 | [7](../native-code/x3/x3-shared-03b23b.md#open-questions) |
| [`08:A0D7`](../native-code/x3/x3-shared-08a55f.md) | `0420D7` | Blast Hornet bee orbit, marker-gated release and missing tracker handoff | 7 | 182/188 | 12/15 | [3](../native-code/x3/x3-shared-08a55f.md#open-questions) |
| [`08:A112`](../native-code/x3/x3-shared-08a2fa.md) | `042112` | Blast Hornet tracker display clock, target lock and expiry | 14 | 132/132 | 9/9 | [6](../native-code/x3/x3-shared-08a2fa.md#open-questions) |
| [`08:A71F`](../native-code/x3/x3-shared-04dbc6.md) | `04271F` | Anchored Gravity Beetle field and the player Y displacement | 2 | 64/66 | 11/11 | [2](../native-code/x3/x3-shared-04dbc6.md#open-questions) |
| [`08:B7B1`](../native-code/x3/x3-shared-08bc25.md) | `0437B1` | Mac attack choices and the last shot that extends his defeat | 10 | 77/77 | 7/7 | [4](../native-code/x3/x3-shared-08bc25.md#open-questions) |
| [`08:BD13`](../native-code/x3/x3-shared-08bdf5.md) | `043D13` | Snow Rider ice holds its terminal pose while escape and attachment continue | 5 | 132/132 | 13/13 | [4](../native-code/x3/x3-shared-08bdf5.md#open-questions) |
| [`08:C375`](../native-code/x3/x3-shared-08c461.md) | `044375` | Drill Waying bit retention after two ordered weapon hits | 11 | 113/113 | 12/12 | [4](../native-code/x3/x3-shared-08c461.md#open-questions) |
| [`08:C4A7`](../native-code/x3/x3-shared-08c69c.md) | `0444A7` | Drill Waying ceiling contact, fixed pose and the base release signal | 4 | 92/92 | 7/7 | [3](../native-code/x3/x3-shared-08c69c.md#open-questions) |
| [`08:C526`](../native-code/x3/x3-shared-08c582.md) | `044526` | Drill Waying shaft extension and the last usable descriptor | 9 | 79/79 | 7/7 | [3](../native-code/x3/x3-shared-08c582.md#open-questions) |
| [`08:D53F`](../native-code/x3/x3-shared-08d53f.md) | `04553F` | Stage 00 checkpoint 5, paired window channels and a moving argument origin | 4 | 203/204 | 11/13 | [3](../native-code/x3/x3-shared-08d53f.md#open-questions) |

## Banco 13

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`13:C000`](../native-code/x3/x3-shared-13c0b2.md) | `09C000` | The capsule resolves each solid before checking that piece’s expanded side box | 5 | 112/119 | 12/14 | [3](../native-code/x3/x3-shared-13c0b2.md#open-questions) |
| [`13:C0F9`](../native-code/x3/x3-shared-13c591.md) | `09C0F9` | The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A | 5 | 104/104 | 9/9 | [3](../native-code/x3/x3-shared-13c591.md#open-questions) |
| [`13:C261`](../native-code/x3/x3-shared-13c3fb.md) | `09C261` | Nine capsule walkouts, controller restoration and the two barrier requests | 7 | 78/78 | 6/6 | [4](../native-code/x3/x3-shared-13c3fb.md#open-questions) |
| [`13:C520`](../native-code/x3/x3-shared-13c520.md) | `09C520` | Capsule beam palette clock, stage classification and paired destinations | 1 | 119/129 | 9/12 | [3](../native-code/x3/x3-shared-13c520.md#open-questions) |
| [`13:C5FD`](../native-code/x3/x3-shared-13d1ed.md) | `09C5FD` | Press Disposer queues two tasks and prepares the flood window before enabling it | 5 | 122/122 | 3/3 | [3](../native-code/x3/x3-shared-13d1ed.md#open-questions) |
| [`13:C7D5`](../native-code/x3/x3-shared-13d299.md) | `09C7D5` | Press Disposer changes the main screen after the flash countdown and before checking cargo | 9 | 207/221 | 22/32 | [4](../native-code/x3/x3-shared-13d299.md#open-questions) |
| [`13:CA89`](../native-code/x3/x3-shared-13d17e.md) | `09CA89` | Press Disposer nozzle expiry patches eight live cells before four independent debris requests | 3 | 105/117 | 2/3 | [2](../native-code/x3/x3-shared-13d17e.md#open-questions) |
| [`13:CFE6`](../native-code/x3/x3-shared-13cfe6.md) | `09CFE6` | Press Disposer tether map calls and return timing | 0 | 383/776 | 17/51 | [4](../native-code/x3/x3-shared-13cfe6.md#open-questions) |
| [`13:D634`](../native-code/x3/x3-shared-13da22.md) | `09D634` | Dr. Doppler from a lethal hit through two local fades and player victory | 48 | 338/338 | 30/34 | [4](../native-code/x3/x3-shared-13da22.md#open-questions) |
| [`13:DA4C`](../native-code/x3/x3-shared-08972a.md) | `09DA4C` | Dr. Doppler defeat uses a retained two-bit trail phase before the completion test | 3 | 81/81 | 6/6 | [3](../native-code/x3/x3-shared-08972a.md#open-questions) |
| [`13:DCA0`](../native-code/x3/x3-neon-tiger.md) | `09DCA0` | Neon Tiger charge jump, aerial claw and landing | 0 | 108/205 | 4/15 | [3](../native-code/x3/x3-neon-tiger.md#open-questions) |
| [`13:DCA0`](../native-code/x3/x3-shared-13e398.md) | `09DCA0` | The eight Mavericks from a lethal pellet through the first victory dispatch | 21 | 172/174 | 18/20 | [8](../native-code/x3/x3-shared-13e398.md#open-questions) |
| [`13:DE48`](../native-code/x3/x3-shared-13df4b.md) | `09DE48` | Neon Tiger traverse, wall choices and diving claw | 26 | 188/188 | 17/17 | [4](../native-code/x3/x3-shared-13df4b.md#open-questions) |
| [`13:DE4A`](../native-code/x3/x3-shared-13ded0.md) | `09DE4A` | Neon Tiger can guard on the release visit, until the decision timer expires | 53 | 54/54 | 6/6 | [5](../native-code/x3/x3-shared-13ded0.md#open-questions) |
| [`13:E3BF`](../native-code/x3/x3-shared-13e3bf.md) | `09E3BF` | Neon Tiger charge and recoil update two palette ranges | 0 | 151/320 | 8/27 | [2](../native-code/x3/x3-shared-13e3bf.md#open-questions) |
| [`13:E493`](../native-code/x3/x3-toxic-seahorse.md) | `09E493` | Toxic Seahorse body dispatch and transitions | 0 | 96/615 | 5/65 | [3](../native-code/x3/x3-toxic-seahorse.md#open-questions) |
| [`13:E512`](../native-code/x3/x3-service-00b1dc.md) | `09E512` | Deferred object loads and scatter transfers at boss transitions | 8 | 296/303 | 7/12 | [10](../native-code/x3/x3-service-00b1dc.md#open-questions) |
| [`13:E56B`](../native-code/x3/x3-service-04bca2.md) | `09E56B` | Pose changes queue VRAM transfers for bosses and claws | 2 | 136/142 | 4/4 | [5](../native-code/x3/x3-service-04bca2.md#open-questions) |
| [`13:E7C5`](../native-code/x3/x3-service-02e016.md) | `09E7C5` | Palette convergence and delayed completion in X3 boss polling | 0 | 102/138 | 13/18 | [3](../native-code/x3/x3-service-02e016.md#open-questions) |
| [`13:EA67`](../native-code/x3/x3-actor-58.md) | `09EA67` | Volt Catfish room gates, attack handshakes and defeat | 0 | 171/1.013 | 11/108 | [5](../native-code/x3/x3-actor-58.md#open-questions) |
| [`13:EBF4`](../native-code/x3/x3-volt-catfish.md) | `09EBF4` | Volt Catfish charge, pulse groups and wall recovery | 0 | 32/319 | 3/25 | [3](../native-code/x3/x3-volt-catfish.md#open-questions) |
| [`13:F7D6`](../native-code/x3/x3-shared-13f7d6.md) | `09F7D6` | Shared 15-word rotation and the separate completion poll | 0 | 111/373 | 12/37 | [3](../native-code/x3/x3-shared-13f7d6.md#open-questions) |
| [`13:F8A9`](../native-code/x3/x3-gravity-beetle.md) | `09F8A9` | Gravity Beetle orb launch, slot reuse and reflection | 0 | 145/319 | 9/25 | [3](../native-code/x3/x3-gravity-beetle.md#open-questions) |

## Banco 39

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`39:9259`](../native-code/x3/x3-shared-39954c.md) | `1C9259` | Worm Seeker-R chain retirement, effect gates and item outcome | 23 | 269/269 | 22/22 | [5](../native-code/x3/x3-shared-39954c.md#open-questions) |
| [`39:9C74`](../native-code/x3/x3-shared-399c96.md) | `1C9C74` | Blast Hornet admission, wing allocation and the final refill interval | 20 | 179/179 | 16/16 | [4](../native-code/x3/x3-shared-399c96.md#open-questions) |
| [`39:9CD5`](../native-code/x3/x3-shared-399e0f.md) | `1C9CD5` | Blast Hornet tests the previous weapon box, then the lower and upper player boxes | 3 | 123/123 | 14/19 | [3](../native-code/x3/x3-shared-399e0f.md#open-questions) |
| [`39:B381`](../native-code/x3/x3-shared-39b4d5.md) | `1CB381` | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling | 7 | 136/136 | 8/8 | [3](../native-code/x3/x3-shared-39b4d5.md#open-questions) |
| [`39:B861`](../native-code/x3/x3-shared-39b876.md) | `1CB861` | Stage 04 drain release between two NMI publications | 15 | 198/200 | 15/18 | [7](../native-code/x3/x3-shared-39b876.md#open-questions) |
| [`39:BFF6`](../native-code/x3/x3-shared-00b67a.md) | `1CBFF6` | Stage palette lists, side selection and the two-byte update request | 2 | 107/122 | 4/9 | [3](../native-code/x3/x3-shared-00b67a.md#open-questions) |

## Banco 3C

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`3C:A014`](../native-code/x3/x3-shared-3ca73b.md) | `1E2014` | Hell Crusher breaches the Tunnel Rhino wall from a descending impact counter | 2 | 86/86 | 1/1 | [3](../native-code/x3/x3-shared-3ca73b.md#open-questions) |
| [`3C:A1FF`](../native-code/x3/x3-shared-3ca2da.md) | `1E21FF` | Hell Crusher waits on shared drill signals across a seven-step vertical attack | 13 | 165/179 | 13/14 | [3](../native-code/x3/x3-shared-3ca2da.md#open-questions) |
| [`3C:A204`](../native-code/x3/x3-shared-3ca9db.md) | `1E2204` | Hell Crusher copies just three attribute bits to each nonzero drill pointer | 1 | 54/62 | 3/5 | [3](../native-code/x3/x3-shared-3ca9db.md#open-questions) |
| [`3C:A217`](../native-code/x3/x3-shared-3ca9ca.md) | `1E2217` | Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte | 6 | 98/99 | 5/6 | [3](../native-code/x3/x3-shared-3ca9ca.md#open-questions) |
| [`3C:A805`](../native-code/x3/x3-shared-3ca805.md) | `1E2805` | Hell Crusher body link, attached X follow and signal ordering | 1 | 121/128 | 7/12 | [2](../native-code/x3/x3-shared-3ca805.md#open-questions) |
| [`3C:A8E1`](../native-code/x3/x3-shared-3ca8e1.md) | `1E28E1` | Hell Crusher consumes the launch marker even when all eight projectile records are occupied | 9 | 210/210 | 17/18 | [6](../native-code/x3/x3-shared-3ca8e1.md#open-questions) |
| [`3C:ACCB`](../native-code/x3/x3-shared-3caccb.md) | `1E2CCB` | Ganseki Carrier destruction before the fifth reward draw | 4 | 24/24 | 2/2 | [2](../native-code/x3/x3-shared-3caccb.md#open-questions) |
| [`3C:B069`](../native-code/x3/x3-shared-3cb069.md) | `1E3069` | Ganseki Carrier forward material probe and branch priority | 2 | 97/98 | 9/14 | [2](../native-code/x3/x3-shared-3cb069.md#open-questions) |
| [`3C:B082`](../native-code/x3/x3-shared-3cb082.md) | `1E3082` | Ganseki Carrier patrol velocity, deployment failures and the separate dive copy | 1 | 102/102 | 5/6 | [2](../native-code/x3/x3-shared-3cb082.md#open-questions) |
| [`3C:B0AC`](../native-code/x3/x3-shared-3cb0ac.md) | `1E30AC` | Ganseki Carrier turn, patrol bounds and preserved empty countdown | 1 | 54/57 | 6/11 | [2](../native-code/x3/x3-shared-3cb0ac.md#open-questions) |
| [`3C:B0F6`](../native-code/x3/x3-shared-3cb0f6.md) | `1E30F6` | Ganseki Carrier recoil, release and patrol script selectors | 3 | 219/220 | 20/25 | [3](../native-code/x3/x3-shared-3cb0f6.md#open-questions) |
| [`3C:BE48`](../native-code/x3/x3-shared-3cbe48.md) | `1E3E48` | Volt Kurageil port transfer queue and its interrupt reader | 84 | 324/324 | 26/29 | [5](../native-code/x3/x3-shared-3cbe48.md#open-questions) |

## Banco 3F

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`3F:E1C9`](../native-code/x3/x3-shared-3fe2d3.md) | `1FE1C9` | Room defeat restores the owner and submits the palette request before testing player health | 26 | 95/95 | 11/11 | [3](../native-code/x3/x3-shared-3fe2d3.md#open-questions) |
| [`3F:E209`](../native-code/x3/x3-shared-3fe34a.md) | `1FE209` | Periodic defeat requests change radius before the flashes finish | 4 | 110/112 | 9/10 | [3](../native-code/x3/x3-shared-3fe34a.md#open-questions) |
| [`3F:E214`](../native-code/x3/x3-shared-0096f6.md) | `1FE214` | The posted defeat palette task advances $0058 before both three-flash groups | 10 | 281/281 | 14/14 | [2](../native-code/x3/x3-shared-0096f6.md#open-questions) |
| [`3F:E22A`](../native-code/x3/x3-shared-3fe2fc.md) | `1FE22A` | One free slot lets the moving defeat effect consume two draws before the periodic burst | 1 | 103/103 | 13/13 | [3](../native-code/x3/x3-shared-3fe2fc.md#open-questions) |
| [`3F:E393`](../native-code/x3/x3-shared-00dd27.md) | `1FE393` | One pending background anchor between primary and secondary scroll | 3 | 58/58 | 7/7 | [3](../native-code/x3/x3-shared-00dd27.md#open-questions) |
| [`3F:E793`](../native-code/x3/x3-service-3feb94.md) | `1FE793` | Tunnel Rhino recovery gate and drill reservation checks | 0 | 55/227 | 1/35 | [4](../native-code/x3/x3-service-3feb94.md#open-questions) |
| [`3F:E85D`](../native-code/x3/x3-tunnel-rhino.md) | `1FE85D` | Tunnel Rhino charge, drill allocation and impact velocity | 0 | 45/548 | 3/57 | [3](../native-code/x3/x3-tunnel-rhino.md#open-questions) |

## Banco 80

| Primeiro bloco | Arquivo | Estudo | Entradas | Inícios | Desvios | Limites |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| [`80:8036`](../native-code/x3/x3-actor-69.md) | `000036` | Three timed groups in the optional stage entry | 0 | 280/312 | 21/26 | [4](../native-code/x3/x3-actor-69.md#open-questions) |
| [`80:8036`](../native-code/x3/x3-pool-f7a8-10.md) | `000036` | Charged Acid Burst arcs, splashes and submerged countdown | 0 | 511/893 | 51/102 | [3](../native-code/x3/x3-pool-f7a8-10.md#open-questions) |
| [`80:8038`](../native-code/x3/x3-pool-f8d8-2e.md) | `000038` | Vile Mk-II armor bombs, ram contact and pulse companions | 0 | 317/846 | 25/74 | [2](../native-code/x3/x3-pool-f8d8-2e.md#open-questions) |
| [`80:AA6B`](../native-code/x3/x3-shared-80aa6b.md) | `002A6B` | Direct-page preserving yield during the optional stage weapon sequence | 0 | 294/605 | 21/42 | [3](../native-code/x3/x3-shared-80aa6b.md#open-questions) |
| [`80:BFBA`](../native-code/x3/x3-shared-0180b8.md) | `003FBA` | Symmetric main-screen mask runs during optional entry | 1 | 87/90 | 4/4 | [3](../native-code/x3/x3-shared-0180b8.md#open-questions) |
| [`80:C203`](../native-code/x3/x3-pool-f527-25.md) | `004203` | Family 1 $25 cursor matching and ownership filter | 0 | 138/202 | 12/21 | [4](../native-code/x3/x3-pool-f527-25.md#open-questions) |
| [`80:D9B1`](../native-code/x3/x3-actor-25.md) | `0059B1` | Six falling sections triggered in sequence | 0 | 151/363 | 11/27 | [4](../native-code/x3/x3-actor-25.md#open-questions) |
| [`80:D9B1`](../native-code/x3/x3-actor-31.md) | `0059B1` | Vile lift boarding edges and falling projectiles | 0 | 126/511 | 13/48 | [5](../native-code/x3/x3-actor-31.md#open-questions) |
| [`80:D9B1`](../native-code/x3/x3-pool-f8d8-16.md) | `0059B1` | Vile lift falling projectiles and the linked generator at $3FEFBB | 0 | 535/925 | 60/101 | [4](../native-code/x3/x3-pool-f8d8-16.md#open-questions) |
| [`80:D9B1`](../native-code/x3/x3-pool-f8d8-19.md) | `0059B1` | Vile transporter solid and its link to the stage event | 0 | 307/418 | 33/51 | [3](../native-code/x3/x3-pool-f8d8-19.md#open-questions) |
| [`80:DA08`](../native-code/x3/x3-event-04.md) | `005A08` | Player crossings change the background offsets after the follow pass | 0 | 167/519 | 12/13 | [5](../native-code/x3/x3-event-04.md#open-questions) |
| [`80:DA16`](../native-code/x3/x3-pool-f527-0a.md) | `005A16` | Delayed camera-center effect from player action $5A | 0 | 180/181 | 18/20 | [2](../native-code/x3/x3-pool-f527-0a.md#open-questions) |
| [`80:DA16`](../native-code/x3/x3-pool-f527-11.md) | `005A16` | Ride Armor station model icons and selection cursor | 0 | 263/266 | 15/21 | [3](../native-code/x3/x3-pool-f527-11.md#open-questions) |
| [`80:DA16`](../native-code/x3/x3-pool-f527-12.md) | `005A16` | Stage 00 opening camera effect and asynchronous setup | 0 | 220/220 | 15/15 | [3](../native-code/x3/x3-pool-f527-12.md#open-questions) |
| [`80:DA16`](../native-code/x3/x3-pool-f527-1a.md) | `005A16` | Godkarmachine ascent effects and release conditions | 0 | 119/315 | 10/32 | [3](../native-code/x3/x3-pool-f527-1a.md#open-questions) |
| [`80:DA23`](../native-code/x3/x3-event-00.md) | `005A23` | Camera lock rectangles, edge commands and release order | 13 | 235/235 | 23/23 | [4](../native-code/x3/x3-event-00.md#open-questions) |
| [`80:DAA0`](../native-code/x3/x3-pool-f49b-0a.md) | `005AA0` | Door-side player and pause flags | 1 | 187/191 | 30/33 | [3](../native-code/x3/x3-pool-f49b-0a.md#open-questions) |
| [`80:DAA0`](../native-code/x3/x3-pool-f49b-0e.md) | `005AA0` | Two player contacts drive opposite three-step patch passes | 0 | 151/255 | 15/25 | [3](../native-code/x3/x3-pool-f49b-0e.md#open-questions) |
| [`80:DAA0`](../native-code/x3/x3-pool-f49b-17.md) | `005AA0` | Ride Armor field modules and collection scheduling | 0 | 121/306 | 13/30 | [4](../native-code/x3/x3-pool-f49b-17.md#open-questions) |
| [`80:DAF0`](../native-code/x3/x3-pool-f49b-06.md) | `005AF0` | Horizontal hatch, vertical travel and stage-dependent release | 0 | 324/689 | 29/45 | [4](../native-code/x3/x3-pool-f49b-06.md#open-questions) |
| [`80:DAF0`](../native-code/x3/x3-pool-f49b-12.md) | `005AF0` | Stage $0C sequence and mirrored movement | 0 | 174/532 | 18/46 | [2](../native-code/x3/x3-pool-f49b-12.md#open-questions) |
| [`80:DB00`](../native-code/x3/x3-pool-f49b-01.md) | `005B00` | Weapon energy pickup and fallback distribution | 0 | 275/358 | 19/51 | [3](../native-code/x3/x3-pool-f49b-01.md#open-questions) |
| [`80:DB00`](../native-code/x3/x3-pool-f49b-09.md) | `005B00` | Intro dual-window controller in the type 0 pool | 12 | 263/290 | 17/22 | [4](../native-code/x3/x3-pool-f49b-09.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-02.md) | `005B07` | Small effect $02 setup, lifetime and release | 15 | 221/222 | 19/19 | [2](../native-code/x3/x3-pool-f527-02.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-03.md) | `005B07` | Alternating camera-scroll tables for HDMA channel five | 0 | 130/258 | 13/26 | [3](../native-code/x3/x3-pool-f527-03.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-04.md) | `005B07` | Type 1 $04 follower linked to Carry Arm in the $1818 pool | 0 | 102/247 | 14/19 | [4](../native-code/x3/x3-pool-f527-04.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-07.md) | `005B07` | Gravity Well conversion and tracking of family 1 objects, ID $07 | 0 | 94/250 | 8/31 | [4](../native-code/x3/x3-pool-f527-07.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-0c.md) | `005B07` | Water effects, launch flags and surface checks | 0 | 261/376 | 22/49 | [3](../native-code/x3/x3-pool-f527-0c.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-0d.md) | `005B07` | Volt Catfish charge effect in the scene pool | 0 | 67/166 | 8/14 | [3](../native-code/x3/x3-pool-f527-0d.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-0e.md) | `005B07` | Player action $0C turning burst effects | 0 | 141/237 | 17/24 | [3](../native-code/x3/x3-pool-f527-0e.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-13.md) | `005B07` | Owner-linked ascent and deferred slot release | 0 | 363/363 | 23/28 | [2](../native-code/x3/x3-pool-f527-13.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-17.md) | `005B07` | Linked and water-tested paths for small effect $17 | 0 | 200/269 | 16/21 | [3](../native-code/x3/x3-pool-f527-17.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-18.md) | `005B07` | Player-aligned effect at the water surface | 0 | 194/348 | 12/35 | [4](../native-code/x3/x3-pool-f527-18.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-19.md) | `005B07` | Stage 00 dialogue sequencing and linked window requests | 13 | 327/328 | 31/34 | [6](../native-code/x3/x3-pool-f527-19.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-20.md) | `005B07` | Alternating draw and delayed release for the shared debris chip | 0 | 292/386 | 23/30 | [3](../native-code/x3/x3-pool-f527-20.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-21.md) | `005B07` | Ganseki mine and Drill Waying share effect $21 | 0 | 245/315 | 18/24 | [3](../native-code/x3/x3-pool-f527-21.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-22.md) | `005B07` | Type 1 $22 follows the Vile Mk II slot and switches its submission queue | 0 | 438/534 | 29/42 | [2](../native-code/x3/x3-pool-f527-22.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-23.md) | `005B07` | Gravity Beetle window, dash trail and short-lived particles in the $23 effect slots | 0 | 69/406 | 8/37 | [4](../native-code/x3/x3-pool-f527-23.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-24.md) | `005B07` | Hamma Hamma mace links and their shared owner word | 0 | 163/449 | 16/52 | [3](../native-code/x3/x3-pool-f527-24.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-26.md) | `005B07` | Mosquitus and the linked $26 effect | 0 | 340/358 | 30/37 | [3](../native-code/x3/x3-pool-f527-26.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-2a.md) | `005B07` | Dialogue window allocation, extent counters and scene locks | 0 | 439/475 | 28/40 | [4](../native-code/x3/x3-pool-f527-2a.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-2e.md) | `005B07` | Vile Mk-II pulse and its two linked effects | 0 | 112/385 | 11/29 | [3](../native-code/x3/x3-pool-f527-2e.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-30.md) | `005B07` | Stage $0D position triggers for scripted movement and actor allocation | 0 | 220/220 | 18/19 | [4](../native-code/x3/x3-pool-f527-30.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-31.md) | `005B07` | Grounded dash dust requests and delayed marker retirement | 9 | 390/396 | 33/42 | [4](../native-code/x3/x3-pool-f527-31.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-32.md) | `005B07` | Arm orb effect $32 reads shot $1D position history | 0 | 445/509 | 26/41 | [4](../native-code/x3/x3-pool-f527-32.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-34.md) | `005B07` | Charged and combined buster trail slot lifecycle | 0 | 142/179 | 12/19 | [3](../native-code/x3/x3-pool-f527-34.md#open-questions) |
| [`80:DB07`](../native-code/x3/x3-pool-f527-36.md) | `005B07` | Effect aliases $36 and $37 with optional seeded motion | 0 | 318/323 | 30/32 | [3](../native-code/x3/x3-pool-f527-36.md#open-questions) |
| [`80:DB17`](../native-code/x3/x3-pool-f527-06.md) | `005B17` | Three Dr. Doppler helper variants and their shared owner word | 0 | 174/381 | 14/37 | [3](../native-code/x3/x3-pool-f527-06.md#open-questions) |
| [`80:DB17`](../native-code/x3/x3-pool-f527-08.md) | `005B17` | Type 1 ID $08, parent tracking and delayed launch | 0 | 140/242 | 13/19 | [3](../native-code/x3/x3-pool-f527-08.md#open-questions) |
| [`80:DB17`](../native-code/x3/x3-pool-f527-1d.md) | `005B17` | Blast Hornet's linked wing effect in the $F527 pool | 0 | 304/387 | 23/29 | [6](../native-code/x3/x3-pool-f527-1d.md#open-questions) |
| [`80:DB17`](../native-code/x3/x3-pool-f527-2c.md) | `005B17` | Vehicle-linked effect with delayed coordinate tracking | 0 | 130/159 | 13/19 | [3](../native-code/x3/x3-pool-f527-2c.md#open-questions) |
| [`80:DB17`](../native-code/x3/x3-pool-f527-3a.md) | `005B17` | Doppler III rematch hub, completed pad map updates | 0 | 244/273 | 20/25 | [3](../native-code/x3/x3-pool-f527-3a.md#open-questions) |
| [`80:DB5D`](../native-code/x3/x3-event-07.md) | `005B5D` | Camera-clipped windows and the Toxic Seahorse door hold | 0 | 521/535 | 40/52 | [5](../native-code/x3/x3-event-07.md#open-questions) |
| [`80:DB5D`](../native-code/x3/x3-event-20.md) | `005B5D` | Dynamic background rise and camera ascent | 0 | 619/941 | 40/60 | [4](../native-code/x3/x3-event-20.md#open-questions) |
| [`80:DB63`](../native-code/x3/x3-event-09.md) | `005B63` | Buffalo BG3 transfer and re-entry timing | 1 | 158/379 | 11/29 | [3](../native-code/x3/x3-event-09.md#open-questions) |
| [`80:DB63`](../native-code/x3/x3-event-1b.md) | `005B63` | One-shot map patch with a selectable origin | 0 | 331/366 | 17/21 | [5](../native-code/x3/x3-event-1b.md#open-questions) |
| [`80:DB65`](../native-code/x3/x3-event-0d.md) | `005B65` | Intro fixed-color pulse and camera signal | 9 | 100/100 | 11/11 | [3](../native-code/x3/x3-event-0d.md#open-questions) |
| [`80:DB65`](../native-code/x3/x3-event-14.md) | `005B65` | Side changes select resources before camera retirement | 2 | 76/112 | 4/5 | [5](../native-code/x3/x3-event-14.md#open-questions) |
| [`80:DB65`](../native-code/x3/x3-event-1e.md) | `005B65` | Stage 03 scrolling BG3 overlay | 0 | 106/296 | 8/27 | [4](../native-code/x3/x3-event-1e.md#open-questions) |
| [`80:DB65`](../native-code/x3/x3-event-1f.md) | `005B65` | BG2 half-speed reset at the camera boundary | 0 | 95/146 | 12/14 | [3](../native-code/x3/x3-event-1f.md#open-questions) |
| [`80:DB69`](../native-code/x3/x3-event-0e.md) | `005B69` | Giant Dam current, motor cutoffs and spray allocation | 24 | 192/192 | 23/24 | [9](../native-code/x3/x3-event-0e.md#open-questions) |
| [`80:DB69`](../native-code/x3/x3-event-11.md) | `005B69` | Two player-X thresholds schedule one transfer | 1 | 109/143 | 3/7 | [3](../native-code/x3/x3-event-11.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-03.md) | `005B9F` | Fully charged buster in the nine-slot weapon pool | 0 | 575/626 | 47/69 | [3](../native-code/x3/x3-pool-f7a8-03.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-04.md) | `005B9F` | Saber wave $04 and linked follow-up $05 | 0 | 510/536 | 50/69 | [3](../native-code/x3/x3-pool-f7a8-04.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-06.md) | `005B9F` | Dash buster in player weapon slot $06, including reflection and impact | 0 | 347/421 | 35/56 | [4](../native-code/x3/x3-pool-f7a8-06.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-09.md) | `005B9F` | Triad Thunder nodes, linked discharge and scatter | 0 | 390/512 | 23/51 | [2](../native-code/x3/x3-pool-f7a8-09.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-0b.md) | `005B9F` | Ray Splasher arm emitter, independent rays and delayed trail release | 19 | 174/516 | 21/46 | [3](../native-code/x3/x3-pool-f7a8-0b.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-0c.md) | `005B9F` | Gravity Well, ordinary shot and field receivers | 52 | 486/712 | 45/82 | [4](../native-code/x3/x3-pool-f7a8-0c.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-0e.md) | `005B9F` | Ordinary Tornado Fang allocation, movement and contact | 227 | 444/479 | 37/55 | [3](../native-code/x3/x3-pool-f7a8-0e.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-13.md) | `005B9F` | Charged Spinning Blade, link states and release acceleration | 0 | 324/727 | 34/87 | [3](../native-code/x3/x3-pool-f7a8-13.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-18.md) | `005B9F` | Acid Burst impact droplets, allocation and delayed contact | 0 | 189/517 | 13/42 | [3](../native-code/x3/x3-pool-f7a8-18.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-pool-f7a8-1c.md) | `005B9F` | Ray Splasher projectile $1C, emitters and trailing samples | 0 | 235/676 | 26/53 | [5](../native-code/x3/x3-pool-f7a8-1c.md#open-questions) |
| [`80:DB9F`](../native-code/x3/x3-triad-thunder.md) | `005B9F` | Triad Thunder arc dispatch, link loss and launch | 0 | 161/314 | 4/25 | [3](../native-code/x3/x3-triad-thunder.md#open-questions) |
| [`80:DBEF`](../native-code/x3/x3-pool-f7a8-07.md) | `005BEF` | Ordinary Acid Burst $07 launch branches, impact and linked droplets | 0 | 150/575 | 20/67 | [4](../native-code/x3/x3-pool-f7a8-07.md#open-questions) |
| [`80:DBEF`](../native-code/x3/x3-pool-f7a8-1f.md) | `005BEF` | Arm-buster cross shot, five-slot emission and trail lifetime | 0 | 271/661 | 26/61 | [4](../native-code/x3/x3-pool-f7a8-1f.md#open-questions) |
| [`80:DBEF`](../native-code/x3/x3-pool-f7a8-24.md) | `005BEF` | Frog Ride Armor volley, steering and target acquisition | 4 | 419/521 | 41/57 | [7](../native-code/x3/x3-pool-f7a8-24.md#open-questions) |
| [`80:DBFF`](../native-code/x3/x3-pool-f7a8-12.md) | `005BFF` | Charged Triad Thunder field and ground arcs | 0 | 508/601 | 39/69 | [4](../native-code/x3/x3-pool-f7a8-12.md#open-questions) |
| [`80:DBFF`](../native-code/x3/x3-pool-f7a8-14.md) | `005BFF` | Ray Splasher charged emitter and child ray allocation | 0 | 394/798 | 43/87 | [5](../native-code/x3/x3-pool-f7a8-14.md#open-questions) |
| [`80:DBFF`](../native-code/x3/x3-pool-f7a8-19.md) | `005BFF` | Ride Armor weapon attachment and promotion from $19 to $1A | 2 | 409/415 | 48/51 | [3](../native-code/x3/x3-pool-f7a8-19.md#open-questions) |
| [`80:DBFF`](../native-code/x3/x3-pool-f7a8-1d.md) | `005BFF` | Upgraded arm core, orbiters, fusion and delayed history readers | 67 | 634/771 | 37/70 | [4](../native-code/x3/x3-pool-f7a8-1d.md#open-questions) |
| [`80:DC06`](../native-code/x3/x3-pool-f8a4-00.md) | `005C06` | Auxiliary ID $00, attached quadrants and upward motion | 0 | 363/481 | 36/46 | [3](../native-code/x3/x3-pool-f8a4-00.md#open-questions) |
| [`80:DC06`](../native-code/x3/x3-pool-f8a4-01.md) | `005C06` | Player charge effect in small slot type $01 | 0 | 365/442 | 37/81 | [3](../native-code/x3/x3-pool-f8a4-01.md#open-questions) |
| [`80:DC06`](../native-code/x3/x3-pool-f8a4-02.md) | `005C06` | Auxiliary IDs $02 and $03 and the Parasitic Bomb attachment | 0 | 183/239 | 16/25 | [4](../native-code/x3/x3-pool-f8a4-02.md#open-questions) |
| [`80:DC06`](../native-code/x3/x3-pool-f8a4-05.md) | `005C06` | Player effects with a Hyper Charge latch or helmet recovery marker | 0 | 138/251 | 17/39 | [3](../native-code/x3/x3-pool-f8a4-05.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-03.md) | `005C59` | Earth Commander rotor, prior submission and linked attack modes | 4 | 632/695 | 51/75 | [3](../native-code/x3/x3-pool-f8d8-03.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-18.md) | `005C59` | Ganseki Carrier projectile $18 and linked attachment | 0 | 548/838 | 45/87 | [3](../native-code/x3/x3-pool-f8d8-18.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-1b.md) | `005C59` | Press Disposer projectile $1B and its four variants | 0 | 431/1.063 | 20/94 | [3](../native-code/x3/x3-pool-f8d8-1b.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-1c.md) | `005C59` | Intro actor $62 and its $1C projectiles in the $F8D8 pool | 0 | 517/716 | 39/62 | [4](../native-code/x3/x3-pool-f8d8-1c.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-25.md) | `005C59` | Neon Tiger ray and claw lifecycle in projectile slot $25 | 0 | 213/414 | 16/33 | [4](../native-code/x3/x3-pool-f8d8-25.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-28.md) | `005C59` | Pool $F8D8 ID $28 return, timed hazards and restraint | 0 | 237/948 | 22/102 | [4](../native-code/x3/x3-pool-f8d8-28.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-29.md) | `005C59` | Straight and steering projectiles from family three ID $51 | 0 | 503/830 | 49/93 | [3](../native-code/x3/x3-pool-f8d8-29.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-2a.md) | `005C59` | Bit projectile $2A in the $1318 pool | 0 | 185/619 | 14/62 | [4](../native-code/x3/x3-pool-f8d8-2a.md#open-questions) |
| [`80:DC59`](../native-code/x3/x3-pool-f8d8-2c.md) | `005C59` | Sigma projectile subtypes, splitting and steering | 0 | 837/985 | 50/83 | [3](../native-code/x3/x3-pool-f8d8-2c.md#open-questions) |
| [`80:DCA9`](../native-code/x3/x3-pool-f8d8-04.md) | `005CA9` | Earth Commander paired arcs and parent-relative motion | 186 | 436/458 | 35/48 | [2](../native-code/x3/x3-pool-f8d8-04.md#open-questions) |
| [`80:DCA9`](../native-code/x3/x3-pool-f8d8-11.md) | `005CA9` | Worm Seeker-R projectile $11, paired allocation and eight collision responses | 0 | 175/428 | 13/49 | [3](../native-code/x3/x3-pool-f8d8-11.md#open-questions) |
| [`80:DCA9`](../native-code/x3/x3-pool-f8d8-1a.md) | `005CA9` | Volt Kurageil missiles, spiral volleys and lower-port return | 0 | 280/669 | 16/47 | [3](../native-code/x3/x3-pool-f8d8-1a.md#open-questions) |
| [`80:DCA9`](../native-code/x3/x3-pool-f8d8-27.md) | `005CA9` | Volt Catfish projectile variants and owner links | 0 | 149/669 | 12/68 | [4](../native-code/x3/x3-pool-f8d8-27.md#open-questions) |
| [`80:DCB3`](../native-code/x3/x3-actor-4a.md) | `005CB3` | Volt Kurageil port selection and return flight | 3 | 633/1.089 | 40/77 | [6](../native-code/x3/x3-actor-4a.md#open-questions) |
| [`80:DCB9`](../native-code/x3/x3-pool-f8d8-0c.md) | `005CB9` | X3 Carry Arm payload, projectile $0C and linked release | 0 | 227/546 | 22/46 | [3](../native-code/x3/x3-pool-f8d8-0c.md#open-questions) |
| [`80:DCB9`](../native-code/x3/x3-pool-f8d8-10.md) | `005CB9` | Gravity Beetle stage falling platform segments | 0 | 361/600 | 28/50 | [3](../native-code/x3/x3-pool-f8d8-10.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-01.md) | `005CC0` | Type 3 ID $01 waits on the object-load scheduler | 0 | 227/234 | 20/21 | [3](../native-code/x3/x3-actor-01.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-07.md) | `005CC0` | Type 3 $07 opening sequence and menu object in the first actor slot | 0 | 349/370 | 26/29 | [4](../native-code/x3/x3-actor-07.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-2c.md) | `005CC0` | Stage 01 carrier and its timed actor $4F release | 2 | 396/402 | 24/30 | [3](../native-code/x3/x3-actor-2c.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-38.md) | `005CC0` | Alternating moving walls and vertical terrain updates | 0 | 382/391 | 35/40 | [4](../native-code/x3/x3-actor-38.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-39.md) | `005CC0` | Vile escape floor release chain and fall speed | 0 | 394/572 | 32/41 | [4](../native-code/x3/x3-actor-39.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-3b.md) | `005CC0` | Crush Crawfish floor gate for the Vile route | 0 | 191/255 | 9/23 | [5](../native-code/x3/x3-actor-3b.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-64.md) | `005CC0` | Two actor roles and a paired 32-step path | 0 | 195/433 | 15/40 | [3](../native-code/x3/x3-actor-64.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-68.md) | `005CC0` | Press Disposer pipe links and nozzle recoil | 0 | 142/407 | 8/27 | [3](../native-code/x3/x3-actor-68.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-escanail.md) | `005CC0` | Escanail patrol, shell transitions and platform contacts | 0 | 327/594 | 32/74 | [4](../native-code/x3/x3-actor-escanail.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-hamma-hamma.md) | `005CC0` | Hamma Hamma defeat and entrance effects | 0 | 1.232/1.930 | 117/194 | [12](../native-code/x3/x3-actor-hamma-hamma.md#open-questions) |
| [`80:DCC0`](../native-code/x3/x3-actor-wall-cancer.md) | `005CC0` | Wall Cancer firing gates, linked hits and orb collisions | 0 | 352/1.053 | 28/107 | [6](../native-code/x3/x3-actor-wall-cancer.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-02.md) | `005D10` | ID 02 camera windows, duplicate suppression and transfer deferral | 0 | 176/185 | 9/14 | [6](../native-code/x3/x3-actor-02.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-05.md) | `005D10` | Contact-triggered ascent, shake and return | 0 | 97/279 | 10/30 | [3](../native-code/x3/x3-actor-05.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-26.md) | `005D10` | Type 3 $26 vertical lift and its linked $1E motor | 0 | 37/410 | 1/37 | [5](../native-code/x3/x3-actor-26.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-27.md) | `005D10` | Worm Seeker-R head, trail and paired shots | 0 | 466/796 | 26/83 | [4](../native-code/x3/x3-actor-27.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-2a.md) | `005D10` | Stage $06 breakable receiver and forced horizontal transfer (type 3 ID $2A) | 0 | 12/213 | 0/11 | [4](../native-code/x3/x3-actor-2a.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-37.md) | `005D10` | Charged Gravity Well platform in Catfish | 11 | 249/333 | 18/31 | [4](../native-code/x3/x3-actor-37.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-3c.md) | `005D10` | Stage 06 delayed terrain clear after a Triad Thunder field hit | 0 | 357/431 | 27/32 | [3](../native-code/x3/x3-actor-3c.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-41.md) | `005D10` | Actor $41 patches five vertical bands in Doppler I | 0 | 110/213 | 7/14 | [4](../native-code/x3/x3-actor-41.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-45.md) | `005D10` | Godkarmachine arrival and handoff | 0 | 411/910 | 24/77 | [4](../native-code/x3/x3-actor-45.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-48.md) | `005D10` | Dr. Doppler staging, combat, linked actors and defeat | 0 | 683/1.347 | 47/127 | [5](../native-code/x3/x3-actor-48.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-49.md) | `005D10` | Vile's fortress armor, punch and rider handoff | 0 | 492/709 | 25/56 | [7](../native-code/x3/x3-actor-49.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-4f.md) | `005D10` | Actor $4F spawned by the stage 01 room controller | 2 | 515/802 | 25/69 | [3](../native-code/x3/x3-actor-4f.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-50.md) | `005D10` | Maoh the Giant, type 3 actor $50 and its linked parts | 0 | 297/775 | 9/56 | [4](../native-code/x3/x3-actor-50.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-55.md) | `005D10` | Tunnel Rhino entrance, rematch and combat controller | 0 | 208/845 | 13/103 | [4](../native-code/x3/x3-actor-55.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-59.md) | `005D10` | Gravity Beetle admission, combat and rematch exit | 0 | 152/864 | 6/84 | [3](../native-code/x3/x3-actor-59.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-65.md) | `005D10` | Stage 0C weapon-triggered pickup dispenser | 0 | 208/517 | 11/53 | [4](../native-code/x3/x3-actor-65.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-6b.md) | `005D10` | Seven-step transfer with a separate task caller | 16 | 118/118 | 7/7 | [4](../native-code/x3/x3-actor-6b.md#open-questions) |
| [`80:DD10`](../native-code/x3/x3-actor-earth-commander.md) | `005D10` | Earth Commander rotor loss, landing probes and wall reversal | 10 | 455/707 | 36/74 | [4](../native-code/x3/x3-actor-earth-commander.md#open-questions) |
| [`80:DD1A`](../native-code/x3/x3-actor-14.md) | `005D1A` | Camera-relative scripted actors and their two spawn paths | 0 | 293/293 | 18/19 | [3](../native-code/x3/x3-actor-14.md#open-questions) |
| [`80:DD1A`](../native-code/x3/x3-actor-15.md) | `005D1A` | Type 3 $15 entrance, contact ordering and two exit paths | 0 | 7/424 | 0/38 | [4](../native-code/x3/x3-actor-15.md#open-questions) |
| [`80:DD1A`](../native-code/x3/x3-actor-20.md) | `005D1A` | Falling ceiling section and scripted lead-in | 0 | 54/308 | 3/18 | [3](../native-code/x3/x3-actor-20.md#open-questions) |
| [`80:DD1A`](../native-code/x3/x3-actor-36.md) | `005D1A` | Doppler I descending spike strips | 0 | 94/216 | 3/10 | [4](../native-code/x3/x3-actor-36.md#open-questions) |
| [`80:DD1A`](../native-code/x3/x3-actor-3a.md) | `005D1A` | Ride Armor contact clears four foreground columns | 0 | 169/264 | 15/22 | [3](../native-code/x3/x3-actor-3a.md#open-questions) |
| [`80:DD1A`](../native-code/x3/x3-actor-46.md) | `005D1A` | Bit admission, projectile phases and officer outcomes | 0 | 472/714 | 31/68 | [4](../native-code/x3/x3-actor-46.md#open-questions) |
| [`80:DD1A`](../native-code/x3/x3-actor-54.md) | `005D1A` | Crush Crawfish room selection, capture and claw return | 8 | 455/1.139 | 22/115 | [3](../native-code/x3/x3-actor-54.md#open-questions) |
| [`80:DD1C`](../native-code/x3/x3-actor-hanging-rock.md) | `005D1C` | Hanging rock release, terrain replacement and impact queue | 0 | 539/728 | 27/37 | [4](../native-code/x3/x3-actor-hanging-rock.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-10.md) | `005D20` | Fixed screen and palette controller at $0D58 | 3 | 110/403 | 3/25 | [3](../native-code/x3/x3-actor-10.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-21.md) | `005D20` | Mine impact signal triggers delayed foreground patches | 0 | 51/144 | 2/9 | [2](../native-code/x3/x3-actor-21.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-3e.md) | `005D20` | REX-2000 creates a parent and three timed terrain writers | 11 | 402/448 | 19/29 | [5](../native-code/x3/x3-actor-3e.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-43.md) | `005D20` | Godkarmachine hands, capture and return signals | 0 | 6/574 | 0/45 | [4](../native-code/x3/x3-actor-43.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-44.md) | `005D20` | Three linked actors follow commands from actor $5F | 0 | 241/253 | 13/16 | [1](../native-code/x3/x3-actor-44.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-47.md) | `005D20` | Byte encounter, magnet and two carrier attacks | 0 | 359/865 | 22/90 | [7](../native-code/x3/x3-actor-47.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-4b.md) | `005D20` | A linked column becomes a repeating falling obstacle | 22 | 242/258 | 17/23 | [3](../native-code/x3/x3-actor-4b.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-4e.md) | `005D20` | Capsule reward overlay and four-part Hyper Chip sequence | 0 | 31/223 | 2/15 | [3](../native-code/x3/x3-actor-4e.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-51.md) | `005D20` | Event $51 patrol, attack branches and timed room companion | 18 | 453/821 | 18/70 | [10](../native-code/x3/x3-actor-51.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-5b.md) | `005D20` | Actor $5B in Doppler II, capture and paired floor hazards | 0 | 400/1.426 | 24/146 | [5](../native-code/x3/x3-actor-5b.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-5d.md) | `005D20` | Godkarmachine replacement slot, attack timing and child completion | 0 | 185/854 | 9/75 | [4](../native-code/x3/x3-actor-5d.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-61.md) | `005D20` | Vile rider creation and pilot handoff | 0 | 452/758 | 25/67 | [3](../native-code/x3/x3-actor-61.md#open-questions) |
| [`80:DD20`](../native-code/x3/x3-actor-67.md) | `005D20` | Press Disposer tether links and reversal timing | 0 | 41/334 | 1/25 | [4](../native-code/x3/x3-actor-67.md#open-questions) |
| [`80:DD75`](../native-code/x3/x3-actor-63.md) | `005D75` | Vile Mk-II armor, attack allocation and pilot handoff | 0 | 484/906 | 27/76 | [3](../native-code/x3/x3-actor-63.md#open-questions) |
| [`80:DD7E`](../native-code/x3/x3-actor-wall-shock.md) | `005D7E` | Wall Shock placement, patrol reversals and retirement | 0 | 336/437 | 26/36 | [4](../native-code/x3/x3-actor-wall-shock.md#open-questions) |
| [`80:F5FA`](../native-code/x3/x3-pool-f527-0f.md) | `0075FA` | ID 0F trail history, allocation order and termination | 0 | 68/485 | 8/36 | [4](../native-code/x3/x3-pool-f527-0f.md#open-questions) |
| [`80:F636`](../native-code/x3/x3-pool-f527-1b.md) | `007636` | Two effect IDs share three part handlers | 0 | 76/345 | 6/31 | [2](../native-code/x3/x3-pool-f527-1b.md#open-questions) |
| [`80:F6BD`](../native-code/x3/x3-pool-f527-39.md) | `0076BD` | Capsule particle bursts and effect $39 descent | 0 | 189/308 | 15/25 | [4](../native-code/x3/x3-pool-f527-39.md#open-questions) |
| [`80:F71A`](../native-code/x3/x3-event-01.md) | `00771A` | Camera window table and channel alignment | 0 | 34/152 | 2/12 | [3](../native-code/x3/x3-event-01.md#open-questions) |
| [`80:F71F`](../native-code/x3/x3-event-02.md) | `00771F` | Unplaced three-cell gate and checkpoint changes | 0 | — | — | [4](../native-code/x3/x3-event-02.md#open-questions) |
| [`80:F72E`](../native-code/x3/x3-event-05.md) | `00772E` | Gravity Beetle BG2 transfers and alternating scroll | 0 | 102/188 | 5/11 | [4](../native-code/x3/x3-event-05.md#open-questions) |
| [`80:F733`](../native-code/x3/x3-event-06.md) | `007733` | Unplaced BG3 scroll bands | 0 | — | — | [5](../native-code/x3/x3-event-06.md#open-questions) |
| [`80:F748`](../native-code/x3/x3-event-0c.md) | `007748` | Terrain group admission, receiver rows and delayed retirement | 17 | 251/256 | 15/25 | [8](../native-code/x3/x3-event-0c.md#open-questions) |
| [`80:F757`](../native-code/x3/x3-event-0f.md) | `007757` | Intro fade, transfer waits and background tracking | 0 | — | — | [4](../native-code/x3/x3-event-0f.md#open-questions) |
| [`80:F761`](../native-code/x3/x3-event-13.md) | `007761` | Neon Tiger flag and one-shot camera limit request | 0 | 19/46 | 3/7 | [3](../native-code/x3/x3-event-13.md#open-questions) |
| [`80:F7F9`](../native-code/x3/x3-pool-f7a8-01.md) | `0077F9` | Semi-charged shot anchor, flight and two response paths | 0 | 359/391 | 22/34 | [2](../native-code/x3/x3-pool-f7a8-01.md#open-questions) |
| [`80:F83F`](../native-code/x3/x3-pool-f7a8-0f.md) | `00783F` | Charged Triad Thunder ground discharge pair | 0 | 370/446 | 22/36 | [4](../native-code/x3/x3-pool-f7a8-0f.md#open-questions) |
| [`80:F849`](../native-code/x3/x3-pool-f7a8-11.md) | `007849` | Charged Parasitic Bomb target selection, reticles and child links | 41 | 346/812 | 35/106 | [3](../native-code/x3/x3-pool-f7a8-11.md#open-questions) |
| [`80:F899`](../native-code/x3/x3-pool-f7a8-23.md) | `007899` | Hawk Ride Armor missile pair and termination effects | 0 | 288/371 | 27/35 | [4](../native-code/x3/x3-pool-f7a8-23.md#open-questions) |
| [`80:F9CF`](../native-code/x3/x3-pool-f8d8-1e.md) | `0079CF` | Dr. Doppler projectile $1E uses separate aimed and linked updates | 0 | 417/591 | 41/64 | [3](../native-code/x3/x3-pool-f8d8-1e.md#open-questions) |
