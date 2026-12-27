# Additional routine probes

After the [41 original assignments](status.md), 2794 additional test methods exercise the 5793 entries listed here. Multiple entries may share a review, and an existing listing can gain an execution check. A probe uses the pinned ROM revision and private memory. Status reads, command results and unrelated services can be controlled by the fixture. These tests establish no elapsed console time or whole-scene parity.

Follow the entry link for the contract, dependencies, known engine differences and unanswered questions. The [JSON inventory](frontier.json) records every qualifying test name and local control-flow boundary. A local gap is a missing instruction before an exit or a jump to another contract. Open direct destinations remain in the [live queue](frontier.md).

## Interrupts and copied cartridge services

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`7E:23C0`](../native-code/x2/x2-service-7e23c0.md) | `08:83C0` | `0403C0` | 8/8 | 1 | — | Default IRQ target, its self-loop and the alternate trampoline |
| X3 | [`7E:2388`](../native-code/x3/x3-service-7e2388.md) | `08:8388` | `040388` | 8/8 | 2 | — | One-shot VRAM transfer following the paired Cx4 record consumer |
| X2 | [`7E:2680`](../native-code/x2/x2-service-00d25a.md) | `00:CCF2` | `004CF2` | 8/8 | 3 | — | Ordered sprite packing, C4 submission and conditional OAM staging |
| X2 | [`7E:2683`](../native-code/x2/x2-actor-4c.md) | `00:CCF5` | `004CF5` | 8/8 | 1 | — | Magna Quartz mobile actor, two-stage shutdown and projectile handoff |
| X2 | [`7E:2686`](../native-code/x2/x2-service-7e2686.md) | `00:CCF8` | `004CF8` | 8/8 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X2 | [`7E:2689`](../native-code/x2/x2-service-7e2686.md) | `00:CCFB` | `004CFB` | 8/16 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X2 | [`7E:268C`](../native-code/x2/x2-service-7e2686.md) | `00:CCFE` | `004CFE` | 8/8 | 1 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X2 | [`7E:268F`](../native-code/x2/x2-service-7e2686.md) | `00:CD01` | `004D01` | 8/8 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X2 | [`7E:2692`](../native-code/x2/x2-service-7e2686.md) | `00:CD04` | `004D04` | 8/8 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X3 | [`7E:26A0`](../native-code/x3/x3-service-7e26a0.md) | `00:D770` | `005770` | 8/8 | 3 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X3 | [`7E:26A3`](../native-code/x3/x3-service-7e26a0.md) | `00:D773` | `005773` | 8/8 | 1 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X3 | [`7E:26A6`](../native-code/x3/x3-service-7e26a0.md) | `00:D776` | `005776` | 8/8 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X3 | [`7E:26A9`](../native-code/x3/x3-service-7e26a0.md) | `00:D779` | `005779` | 8/16 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X3 | [`7E:26AC`](../native-code/x3/x3-service-7e26a0.md) | `00:D77C` | `00577C` | 8/8 | 1 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X3 | [`7E:26AF`](../native-code/x3/x3-service-7e26a0.md) | `00:D77F` | `00577F` | 8/8 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |
| X3 | [`7E:26B2`](../native-code/x3/x3-service-7e26a0.md) | `00:D782` | `005782` | 8/8 | 2 | — | Cx4 command vectors, busy polling and interrupt control in WRAM |

## Weather control and row publication

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:FE93`](../native-code/x2/x2-service-07fe93.md) | `07:FE93` | `03FE93` | 16/16 | 5 | — | Alternating weather rows, attenuation, weapon input and HDMA publication |

## X1 scene buffers, layout and inventory

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:8BE4`](../native-code/x1/x1-shared-808be4.md) | `80:8BE4` | `000BE4` | 8/8 | 5 | — | Stage Select rectangle rows appended to the VRAM queue |
| X1 | [`80:935D`](../native-code/x1/x1-shared-80935d.md) | `80:935D` | `00135D` | 8/8 | 2 | — | Two palette programs, three transfer requests and the final task suspension |
| X1 | [`80:9390`](../native-code/x1/x1-shared-809390.md) | `80:9390` | `001390` | 8/8 | 3 | — | Staged map palette change and the two scrolling palette sequences |
| X1 | [`80:9EC3`](../native-code/x1/x1-shared-809ec3.md) | `80:9EC3` | `001EC3` | 8/8 | 2 | — | Pause snapshot of the six presentation queues and the weapon-change pass |
| X1 | [`80:9F01`](../native-code/x1/x1-shared-809f01.md) | `80:9F01` | `001F01` | 8/8 | 2 | — | Reset nine inventory words before enabling pause row nine |
| X1 | [`80:9F0F`](../native-code/x1/x1-shared-809f0f.md) | `80:9F0F` | `001F0F` | 8/8 | 3 | — | Stage entry refills owned words, including the ninth record |
| X1 | [`80:BAD7`](../native-code/x1/x1-shared-80bad7.md) | `80:BAD7` | `003AD7` | 8/8 | 2 | — | Second layout directory and the independent background map base |

## X2 boss, menu and movement services

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:B650`](../native-code/x2/x2-shared-03b650.md) | `03:B650` | `01B650` | 8/8 | 3 | — | Morph Moth saves the base script even while the burn selector is locked |
| X2 | [`29:C7A7`](../native-code/x2/x2-shared-29c7a7.md) | `29:C7A7` | `14C7A7` | 8/8 | 4 | — | Zero encounter and alternate scene use different animation and projectile clocks |
| X2 | [`29:D2DA`](../native-code/x2/x2-shared-29d2da.md) | `29:D2DA` | `14D2DA` | 8/8 | 3 | — | Magnetic field restoration copies three neutral colors on both release paths |
| X2 | [`29:D2F1`](../native-code/x2/x2-shared-29d2f1.md) | `29:D2F1` | `14D2F1` | 8/8 | 3 | — | Magnetic field links, ordered release and a width-dependent timer after exhaustion |
| X2 | [`2A:AF38`](../native-code/x2/x2-shared-2aaf38.md) | `2A:AF38` | `152F38` | 8/8 | 5 | — | Stage Select preview motion, cursor changes and three-part projection |
| X2 | [`2A:DD04`](../native-code/x2/x2-shared-2add04.md) | `2A:DD04` | `155D04` | 8/8 | 2 | — | Sigma Virus BG3 mask, scroll window and hidden intervals |
| X2 | [`2A:E6BA`](../native-code/x2/x2-shared-2ae6ba.md) | `2A:E6BA` | `1566BA` | 8/8 | 5 | — | Neo Sigma switches five contact and terrain descriptor pairs |

## X3 carriers, effects and display services

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`07:DE18`](../native-code/x3/x3-shared-07de18.md) | `07:DE18` | `03DE18` | 8/8 | 2 | — | Atareeter paired trails, pass gate and partial pool admission |
| X3 | [`07:EE2E`](../native-code/x3/x3-shared-07ee2e.md) | `07:EE2E` | `03EE2E` | 8/8 | 3 | — | De Voux impact pieces, signed launch draws and rejected allocations |
| X3 | [`08:D53F`](../native-code/x3/x3-shared-08d53f.md) | `08:D53F` | `04553F` | 8/8 | 3 | — | Stage 00 checkpoint 5, paired window channels and a moving argument origin |
| X3 | [`13:C520`](../native-code/x3/x3-shared-13c520.md) | `13:C520` | `09C520` | 8/8 | 4 | — | Capsule beam palette clock, stage classification and paired destinations |
| X3 | [`3C:A805`](../native-code/x3/x3-shared-3ca805.md) | `3C:A805` | `1E2805` | 8/8 | 2 | — | Hell Crusher body link, attached X follow and signal ordering |
| X3 | [`3C:B069`](../native-code/x3/x3-shared-3cb069.md) | `3C:B069` | `1E3069` | 8/8 | 3 | — | Ganseki Carrier forward material probe and branch priority |
| X3 | [`3C:B082`](../native-code/x3/x3-shared-3cb082.md) | `3C:B082` | `1E3082` | 8/8 | 2 | — | Ganseki Carrier patrol velocity, deployment failures and the separate dive copy |
| X3 | [`3C:B0AC`](../native-code/x3/x3-shared-3cb0ac.md) | `3C:B0AC` | `1E30AC` | 8/8 | 3 | — | Ganseki Carrier turn, patrol bounds and preserved empty countdown |

## Reset and interrupt stubs before task dispatch

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`00:8003`](../native-code/x1/x1-boot-scheduler.md) | `00:8003` | `000003` | 8/8 | 3 | — | Reset vector, register stream and first task |
| X1 | [`00:FFA4`](../native-code/x1/x1-boot-scheduler.md) | `00:FFA4` | `007FA4` | 8/8 | 1 | — | Reset vector, register stream and first task |
| X1 | [`00:FFA8`](../native-code/x1/x1-boot-scheduler.md) | `00:FFA8` | `007FA8` | 8/8 | 1 | — | Reset vector, register stream and first task |
| X1 | [`00:FFAC`](../native-code/x1/x1-boot-scheduler.md) | `00:FFAC` | `007FAC` | 8/8 | 1 | — | Reset vector, register stream and first task |
| X2 | [`00:8003`](../native-code/x2/x2-boot-scheduler.md) | `00:8003` | `000003` | 8/8 | 3 | — | Reset, interrupt relocation and task startup |
| X2 | [`00:1FEF`](../native-code/x2/x2-boot-scheduler.md) | `06:8075` | `030075` | 8/8 | 1 | — | Reset, interrupt relocation and task startup |
| X2 | [`00:1FF3`](../native-code/x2/x2-service-7e23c0.md) | `06:8079` | `030079` | 8/8 | 1 | — | Default IRQ target, its self-loop and the alternate trampoline |
| X2 | [`00:1FF7`](../native-code/x2/x2-boot-scheduler.md) | `06:807D` | `03007D` | 8/8 | 1 | — | Reset, interrupt relocation and task startup |
| X3 | [`00:8003`](../native-code/x3/x3-boot-scheduler.md) | `00:8003` | `000003` | 8/8 | 3 | — | Reset, hardware setup stream and the first task switch |
| X3 | [`00:1FF3`](../native-code/x3/x3-boot-scheduler.md) | `06:8075` | `030075` | 8/8 | 1 | — | Reset, hardware setup stream and the first task switch |
| X3 | [`00:1FF7`](../native-code/x3/x3-boot-scheduler.md) | `06:8079` | `030079` | 8/8 | 1 | — | Reset, hardware setup stream and the first task switch |
| X3 | [`00:1FFB`](../native-code/x3/x3-boot-scheduler.md) | `06:807D` | `03007D` | 8/8 | 1 | — | Reset, hardware setup stream and the first task switch |

## X1 scene transitions and demonstration inputs

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:A1CA`](../native-code/x1/x1-shared-80a1ca.md) | `80:A1CA` | `0021CA` | 8/8 | 4 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:A258`](../native-code/x1/x1-shared-80a258.md) | `80:A258` | `002258` | 8/8 | 4 | — | Moving scene record and the four random draws after each successful allocation |
| X1 | [`80:A2CD`](../native-code/x1/x1-shared-80a2cd.md) | `80:A2CD` | `0022CD` | 8/8 | 6 | — | Dedicated 31-record pass and retirement on the first negative marker |
| X1 | [`80:A371`](../native-code/x1/x1-shared-80a371.md) | `80:A371` | `002371` | 8/8 | 5 | — | Delayed follower, five pose scripts and the post-submission X copy |
| X1 | [`80:A441`](../native-code/x1/x1-shared-80a441.md) | `80:A441` | `002441` | 8/8 | 4 | — | Fixed scene record and its position behind the small-record queue |
| X1 | [`80:A520`](../native-code/x1/x1-shared-80a520.md) | `80:A520` | `002520` | 8/8 | 2 | — | Stage-zero completion, two text requests and a terminal yielding loop |
| X1 | [`80:ABB0`](../native-code/x1/x1-shared-80abb0.md) | `80:ABB0` | `002BB0` | 8/8 | 2 | — | Optional weapon demonstration, text waits and scripted player input |

## X2 command ring, scene setup and transfer loops

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:84E3`](../native-code/x2/x2-shared-0084e3.md) | `00:84E3` | `0004E3` | 8/8 | 4 | — | Pause request pair, preserving close call and interrupt gates |
| X2 | [`00:84E9`](../native-code/x2/x2-shared-0084e3.md) | `00:84E9` | `0004E9` | 8/8 | 4 | — | Pause request pair, preserving close call and interrupt gates |
| X2 | [`00:84F5`](../native-code/x2/x2-shared-0084f5.md) | `00:84F5` | `0004F5` | 8/8 | 6 | — | Five $F0 call sites and their inherited argument bytes |
| X2 | [`00:885B`](../native-code/x2/x2-shared-00885b.md) | `00:885B` | `00085B` | 8/8 | 4 | — | Restoring the default IRQ target after two opening phases or a skip |
| X2 | [`00:8A5D`](../native-code/x2/x2-shared-008a5d.md) | `00:8A5D` | `000A5D` | 8/8 | 4 | — | Opening point five clears 32 VRAM words and defers display release |
| X2 | [`00:8A8D`](../native-code/x2/x2-shared-008a8d.md) | `00:8A8D` | `000A8D` | 8/8 | 3 | — | Three direct HDMA tables for the point-five opening scene |
| X2 | [`00:8C80`](../native-code/x2/x2-shared-008c80.md) | `00:8C80` | `000C80` | 8/8 | 3 | — | Opening scroll pair, staggered starts and four palette passes |
| X2 | [`04:B740`](../native-code/x2/x2-shared-04b740.md) | `04:B740` | `023740` | 8/8 | 2 | — | Magna Centipede transform sampling, Cx4 command and seven transfer records |

## X3 inventory, transfers and actor scheduling

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:9043`](../native-code/x3/x3-shared-009043.md) | `00:9043` | `001043` | 8/8 | 1 | — | Opening map uploads, discarded queue entry and repeated palette setup |
| X3 | [`00:9050`](../native-code/x3/x3-shared-009043.md) | `00:9050` | `001050` | 8/8 | 2 | — | Opening map uploads, discarded queue entry and repeated palette setup |
| X3 | [`00:A3AE`](../native-code/x3/x3-shared-00a3ae.md) | `00:A3AE` | `0023AE` | 8/8 | 2 | — | Fresh inventory, eleven descending clears and the final high-byte seed |
| X3 | [`00:A3BC`](../native-code/x3/x3-shared-00a3bc.md) | `00:A3BC` | `0023BC` | 8/8 | 3 | — | Stage-entry refill, Hyper Charge threshold and the player flag pair |
| X3 | [`00:D521`](../native-code/x3/x3-shared-00d521.md) | `00:D521` | `005521` | 8/8 | 3 | — | Pause health bar, four-point segments and the short final cell |
| X3 | [`00:DA7F`](../native-code/x3/x3-shared-00da7f.md) | `00:DA7F` | `005A7F` | 8/8 | 4 | — | Three fixed armor records, one-time assembly setup and live pose mirroring |
| X3 | [`01:81D3`](../native-code/x3/x3-shared-0181d3.md) | `01:81D3` | `0081D3` | 8/8 | 2 | — | Optional stage entry, two palette requests and the three command positions |
| X3 | [`01:81A6`](../native-code/x3/x3-shared-0181d3.md) | `01:81A6` | `0081A6` | 8/8 | 2 | — | Optional stage entry, two palette requests and the three command positions |
| X3 | [`01:81BC`](../native-code/x3/x3-shared-0181d3.md) | `01:81BC` | `0081BC` | 8/8 | 2 | — | Optional stage entry, two palette requests and the three command positions |
| X3 | [`03:DB75`](../native-code/x3/x3-shared-03db75.md) | `03:DB75` | `01DB75` | 8/8 | 2 | — | Ride Armor station beam, live green samples and deployment timing |
| X3 | [`03:DB11`](../native-code/x3/x3-shared-03db75.md) | `03:DB11` | `01DB11` | 8/8 | 1 | — | Ride Armor station beam, live green samples and deployment timing |
| X3 | [`03:DB86`](../native-code/x3/x3-shared-03db75.md) | `03:DB86` | `01DB86` | 8/8 | 2 | — | Ride Armor station beam, live green samples and deployment timing |

## Layout expansion and scene definitions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:BB6A`](../native-code/x1/x1-stage-variant.md) | `80:BB6A` | `003B6A` | 8/8 | 1 | — | Progression gates and foreground scene substitutions |
| X1 | [`80:BC15`](../native-code/x1/x1-stage-variant.md) | `80:BC15` | `003C15` | 8/16 | 1 | — | Progression gates and foreground scene substitutions |
| X2 | [`00:B8CD`](../native-code/x2/x2-service-08cb60.md) | `00:B8CD` | `0038CD` | 8/8 | 1 | — | Terrain material probes and the two-pass scene loader |
| X2 | [`00:B978`](../native-code/x2/x2-service-08cb60.md) | `00:B978` | `003978` | 8/16 | 1 | — | Terrain material probes and the two-pass scene loader |
| X3 | [`00:BD90`](../native-code/x3/x3-stage-variant.md) | `00:BD90` | `003D90` | 8/8 | 1 | — | Two-pass layout selection and scene expansion |
| X3 | [`00:BE3B`](../native-code/x3/x3-stage-variant.md) | `00:BE3B` | `003E3B` | 8/16 | 1 | — | Two-pass layout selection and scene expansion |

## X1 task transitions, pause transfers and HUD

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:89E1`](../native-code/x1/x1-shared-8089e1.md) | `80:89E1` | `0009E1` | 8/8 | 6 | — | Inline VRAM queue, selector flags and packet lengths |
| X1 | [`80:8AEA`](../native-code/x1/x1-shared-808aea.md) | `80:8AEA` | `000AEA` | 16/8 | 7 | — | Seven-byte transfer parser and the exact bank-end exception |
| X1 | [`80:C262`](../native-code/x1/x1-shared-80c262.md) | `80:C262` | `004262` | 8/8 | 3 | — | Stage information panel, priority clear and delayed single-cell updates |
| X1 | [`80:C590`](../native-code/x1/x1-shared-80c590.md) | `80:C590` | `004590` | 8/8 | 2 | — | Pause resource load and return, direct VRAM access and the parallel stage preload |
| X1 | [`80:C617`](../native-code/x1/x1-shared-80c590.md) | `80:C617` | `004617` | 8/8 | 2 | — | Pause resource load and return, direct VRAM access and the parallel stage preload |
| X1 | [`80:C9AE`](../native-code/x1/x1-shared-80c9ae.md) | `80:C9AE` | `0049AE` | 8/8 | 2 | — | Pause display snapshot, window overrides and four actor view bytes |
| X1 | [`80:CC56`](../native-code/x1/x1-shared-80cc56.md) | `80:CC56` | `004C56` | 8/8 | 5 | — | Pause HP packet, short end cell and reserve redraw order |
| X1 | [`80:D902`](../native-code/x1/x1-shared-80d902.md) | `80:D902` | `005902` | 8/16 | 3 | — | Sixteen reserved OAM entries, player HP segments and the idle HUD phase |
| X1 | [`80:D90B`](../native-code/x1/x1-shared-80d90b.md) | `80:D90B` | `00590B` | 8/16 | 4 | — | Weapon HUD, packed energy writeback and the zero-selection guard |

## X3 carriers, pause and window tables

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`3C:B0F6`](../native-code/x3/x3-shared-3cb0f6.md) | `3C:B0F6` | `1E30F6` | 8/8 | 2 | — | Ganseki Carrier recoil, release and patrol script selectors |
| X3 | [`3C:B136`](../native-code/x3/x3-shared-3cb0f6.md) | `3C:B136` | `1E3136` | 8/8 | 2 | — | Ganseki Carrier recoil, release and patrol script selectors |
| X3 | [`3C:B149`](../native-code/x3/x3-shared-3cb0f6.md) | `3C:B149` | `1E3149` | 8/8 | 2 | — | Ganseki Carrier recoil, release and patrol script selectors |
| X3 | [`00:8555`](../native-code/x3/x3-shared-008555.md) | `00:8555` | `000555` | 8/8 | 2 | — | Pause admission and the final parameterized CPU command |
| X3 | [`00:88A2`](../native-code/x3/x3-shared-0088a2.md) | `00:88A2` | `0008A2` | 8/8 | 3 | — | Opening IRQ restoration, timed handoff and task $40 |
| X3 | [`00:8B7C`](../native-code/x3/x3-shared-008b7c.md) | `00:8B7C` | `000B7C` | 8/8 | 3 | — | Opening scratch reset versus the menu’s full player-area clear |
| X3 | [`00:8B78`](../native-code/x3/x3-shared-008b7c.md) | `00:8B78` | `000B78` | 8/8 | 2 | — | Opening scratch reset versus the menu’s full player-area clear |
| X3 | [`00:90DE`](../native-code/x3/x3-shared-008b7c.md) | `00:90DE` | `0010DE` | 8/8 | 2 | — | Opening scratch reset versus the menu’s full player-area clear |
| X3 | [`00:9571`](../native-code/x3/x3-shared-009571.md) | `00:9571` | `001571` | 8/8 | 2 | — | Stage-zero scripted display setup and paired HDMA seeds |
| X3 | [`00:95BD`](../native-code/x3/x3-shared-009571.md) | `00:95BD` | `0015BD` | 8/8 | 2 | — | Stage-zero scripted display setup and paired HDMA seeds |
| X3 | [`00:95DC`](../native-code/x3/x3-shared-0095dc.md) | `00:95DC` | `0015DC` | 16/8 | 2 | — | Window edge normalization, HDMA run lengths and four-boundary completion |
| X3 | [`03:B97C`](../native-code/x3/x3-shared-0095dc.md) | `03:B97C` | `01B97C` | 16/8 | 3 | — | Window edge normalization, HDMA run lengths and four-boundary completion |
| X3 | [`03:B984`](../native-code/x3/x3-shared-0095dc.md) | `03:B984` | `01B984` | 16/8 | 6 | — | Window edge normalization, HDMA run lengths and four-boundary completion |
| X3 | [`00:A370`](../native-code/x3/x3-shared-00a370.md) | `00:A370` | `002370` | 8/8 | 4 | — | Pause snapshot, two restore gates and stale list entries |

## Materials, spotlight and floor handler selection

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:90B3`](../native-code/x1/x1-terrain-slopes.md) | `84:90B3` | `0210B3` | 8/16 | 1 | — | Floor sampling, slope resolution and center resampling |
| X1 | [`84:95D3`](../native-code/x1/x1-terrain-slopes.md) | `84:95D3` | `0215D3` | 8/16 | 1 | — | Floor sampling, slope resolution and center resampling |
| X2 | [`08:CB60`](../native-code/x2/x2-service-08cb60.md) | `08:CB60` | `044B60` | 8/16 | 2 | — | Terrain material probes and the two-pass scene loader |
| X2 | [`08:D15D`](../native-code/x2/x2-terrain-slopes.md) | `08:D15D` | `04515D` | 8/16 | 2 | — | X2 floor sampling, twelve ramp profiles and material-driven horizontal motion |
| X3 | [`04:BE53`](../native-code/x3/x3-shared-3cb069.md) | `04:BE53` | `023E53` | 8/8 | 1 | — | Ganseki Carrier forward material probe and branch priority |
| X3 | [`04:C506`](../native-code/x3/x3-terrain-motion.md) | `04:C506` | `024506` | 8/16 | 2 | — | Player ice carry and half-pixel floor conveyors |
| X2 | [`29:99CB`](../native-code/x2/x2-actor-blecker-spotlight.md) | `29:99CB` | `1499CB` | 8/8 | 1 | — | Blecker spotlight sweep, alarm retention and slot order |
| X2 | [`08:D22A`](../native-code/x2/x2-actor-disk-boy08.md) | `08:D22A` | `04522A` | 8/16 | 1 | — | Disk Boy 08, shield handoff and the remaining flight budget |
| X3 | [`04:C716`](../native-code/x3/x3-service-04c0f7.md) | `04:C716` | `024716` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |

## X2 scene and bank-zero services

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:8DF4`](../native-code/x2/x2-shared-008df8.md) | `00:8DF4` | `000DF4` | 8/8 | 2 | — | Opening scroll shadows and their six ordered register pairs |
| X2 | [`00:8DF8`](../native-code/x2/x2-shared-008df8.md) | `00:8DF8` | `000DF8` | 8/8 | 2 | — | Opening scroll shadows and their six ordered register pairs |
| X2 | [`00:8F75`](../native-code/x2/x2-shared-008fdb.md) | `00:8F75` | `000F75` | 8/8 | 5 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:8FDB`](../native-code/x2/x2-shared-008fdb.md) | `00:8FDB` | `000FDB` | 8/8 | 4 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:9015`](../native-code/x2/x2-shared-008fdb.md) | `00:9015` | `001015` | 8/8 | 2 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:E28B`](../native-code/x2/x2-shared-008fdb.md) | `00:E28B` | `00628B` | 8/8 | 3 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:E370`](../native-code/x2/x2-shared-008fdb.md) | `00:E370` | `006370` | 8/8 | 3 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:E3F9`](../native-code/x2/x2-shared-008fdb.md) | `00:E3F9` | `0063F9` | 8/8 | 3 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:E470`](../native-code/x2/x2-shared-008fdb.md) | `00:E470` | `006470` | 8/8 | 1 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:A151`](../native-code/x2/x2-shared-00a151.md) | `00:A151` | `002151` | 8/8 | 3 | — | Reverse word fill and a twelve-by-twelve numbered region in WRAM |
| X2 | [`00:A155`](../native-code/x2/x2-shared-00a151.md) | `00:A155` | `002155` | 8/8 | 3 | — | Reverse word fill and a twelve-by-twelve numbered region in WRAM |
| X2 | [`00:A6ED`](../native-code/x2/x2-shared-00a6ed.md) | `00:A6ED` | `0026ED` | 8/8 | 4 | — | Preparing two indirect HDMA pages and waiting for role zero |
| X2 | [`15:F92C`](../native-code/x2/x2-shared-00a6ed.md) | `15:F92C` | `0AF92C` | 8/8 | 3 | — | Preparing two indirect HDMA pages and waiting for role zero |
| X2 | [`2F:F887`](../native-code/x2/x2-shared-00a6ed.md) | `2F:F887` | `17F887` | 8/8 | 1 | — | Preparing two indirect HDMA pages and waiting for role zero |
| X2 | [`2F:F89A`](../native-code/x2/x2-shared-00a6ed.md) | `2F:F89A` | `17F89A` | 8/8 | 1 | — | Preparing two indirect HDMA pages and waiting for role zero |
| X2 | [`2F:F907`](../native-code/x2/x2-shared-00a6ed.md) | `2F:F907` | `17F907` | 8/8 | 1 | — | Preparing two indirect HDMA pages and waiting for role zero |
| X2 | [`00:A250`](../native-code/x2/x2-shared-00a702.md) | `00:A250` | `002250` | 8/8 | 5 | — | An expanding and contracting pair of indirect window pages |
| X2 | [`00:A2A7`](../native-code/x2/x2-shared-00a702.md) | `00:A2A7` | `0022A7` | 8/8 | 4 | — | An expanding and contracting pair of indirect window pages |
| X2 | [`00:A702`](../native-code/x2/x2-shared-00a702.md) | `00:A702` | `002702` | 8/8 | 2 | — | An expanding and contracting pair of indirect window pages |
| X2 | [`00:A74A`](../native-code/x2/x2-shared-00a702.md) | `00:A74A` | `00274A` | 8/8 | 2 | — | An expanding and contracting pair of indirect window pages |
| X2 | [`00:ABCC`](../native-code/x2/x2-shared-00abcc.md) | `00:ABCC` | `002BCC` | 8/8 | 2 | — | One scheduler suspension inside the optional intermediate sequence |
| X2 | [`00:AA8C`](../native-code/x2/x2-shared-00acff.md) | `00:AA8C` | `002A8C` | 8/8 | 5 | — | Optional weapon sequence, stage substitution and two attempts |
| X2 | [`00:AC63`](../native-code/x2/x2-shared-00acff.md) | `00:AC63` | `002C63` | 8/8 | 5 | — | Optional weapon sequence, stage substitution and two attempts |
| X2 | [`00:ACFF`](../native-code/x2/x2-shared-00acff.md) | `00:ACFF` | `002CFF` | 8/8 | 5 | — | Optional weapon sequence, stage substitution and two attempts |
| X2 | [`00:B347`](../native-code/x2/x2-shared-00b347.md) | `00:B347` | `003347` | 8/8 | 2 | — | Foreground fill, shared row pairs and the first combined background batch |
| X2 | [`00:B350`](../native-code/x2/x2-shared-00b347.md) | `00:B350` | `003350` | 8/8 | 2 | — | Foreground fill, shared row pairs and the first combined background batch |
| X2 | [`00:B36E`](../native-code/x2/x2-shared-00b347.md) | `00:B36E` | `00336E` | 16/16 | 2 | — | Foreground fill, shared row pairs and the first combined background batch |
| X2 | [`00:B3A9`](../native-code/x2/x2-shared-00b3a9.md) | `00:B3A9` | `0033A9` | 16/8 | 3 | — | Eight-pixel refresh gates and wrapped strip selection for both layers |
| X2 | [`00:B3B7`](../native-code/x2/x2-shared-00b3a9.md) | `00:B3B7` | `0033B7` | 16/8 | 2 | — | Eight-pixel refresh gates and wrapped strip selection for both layers |
| X2 | [`00:B803`](../native-code/x2/x2-shared-00b3a9.md) | `00:B803` | `003803` | 16/16 | 6 | — | Eight-pixel refresh gates and wrapped strip selection for both layers |
| X2 | [`00:B383`](../native-code/x2/x2-shared-00b441.md) | `00:B383` | `003383` | 16/8 | 2 | — | Building row and column transfers for the large inline queue |
| X2 | [`00:B396`](../native-code/x2/x2-shared-00b441.md) | `00:B396` | `003396` | 16/8 | 1 | — | Building row and column transfers for the large inline queue |
| X2 | [`00:B439`](../native-code/x2/x2-shared-00b441.md) | `00:B439` | `003439` | 16/16 | 5 | — | Building row and column transfers for the large inline queue |
| X2 | [`00:B441`](../native-code/x2/x2-shared-00b441.md) | `00:B441` | `003441` | 16/16 | 8 | — | Building row and column transfers for the large inline queue |
| X2 | [`00:B449`](../native-code/x2/x2-shared-00b441.md) | `00:B449` | `003449` | 16/16 | 5 | — | Building row and column transfers for the large inline queue |
| X2 | [`00:B560`](../native-code/x2/x2-shared-00b441.md) | `00:B560` | `003560` | 16/16 | 8 | — | Building row and column transfers for the large inline queue |

## Staging workers, copy grammar and scheduling polls

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:B271`](../native-code/x1/x1-shared-80b301.md) | `80:B271` | `003271` | 8/8 | 2 | — | Stage transfer lists, worker completion and VRAM queue publication |
| X1 | [`80:8121`](../native-code/x1/x1-shared-80b301.md) | `80:8121` | `000121` | 8/16 | 2 | — | Stage transfer lists, worker completion and VRAM queue publication |
| X1 | [`80:8127`](../native-code/x1/x1-shared-80b301.md) | `80:8127` | `000127` | 8/16 | 1 | — | Stage transfer lists, worker completion and VRAM queue publication |
| X2 | [`00:B25E`](../native-code/x2/x2-resource-worker.md) | `00:B25E` | `00325E` | 8/8 | 5 | — | Staging worker, history copies and scheduling checkpoints |
| X2 | [`00:B28B`](../native-code/x2/x2-resource-worker.md) | `00:B28B` | `00328B` | 16/16 | 5 | — | Staging worker, history copies and scheduling checkpoints |
| X2 | [`00:B2AB`](../native-code/x2/x2-resource-worker.md) | `00:B2AB` | `0032AB` | 8/16 | 4 | — | Staging worker, history copies and scheduling checkpoints |
| X2 | [`00:B317`](../native-code/x2/x2-resource-worker.md) | `00:B317` | `003317` | 8/16 | 4 | — | Staging worker, history copies and scheduling checkpoints |
| X2 | [`00:B33A`](../native-code/x2/x2-resource-worker.md) | `00:B33A` | `00333A` | 8/16 | 4 | — | Staging worker, history copies and scheduling checkpoints |
| X2 | [`00:8184`](../native-code/x2/x2-shared-0081bd.md) | `00:8184` | `000184` | 8/8 | 5 | — | Cancel selected task headers with a seven-bit mask |
| X2 | [`00:818C`](../native-code/x2/x2-shared-0081bd.md) | `00:818C` | `00018C` | 8/8 | 1 | — | Cancel selected task headers with a seven-bit mask |
| X3 | [`00:B730`](../native-code/x3/x3-resource-worker.md) | `00:B730` | `003730` | 8/8 | 6 | — | Staging worker, history copies and scheduling checkpoints |
| X3 | [`00:B75D`](../native-code/x3/x3-resource-worker.md) | `00:B75D` | `00375D` | 16/16 | 6 | — | Staging worker, history copies and scheduling checkpoints |
| X3 | [`00:B77D`](../native-code/x3/x3-resource-worker.md) | `00:B77D` | `00377D` | 8/16 | 4 | — | Staging worker, history copies and scheduling checkpoints |
| X3 | [`00:B7E9`](../native-code/x3/x3-resource-worker.md) | `00:B7E9` | `0037E9` | 8/16 | 5 | — | Staging worker, history copies and scheduling checkpoints |
| X3 | [`00:B80C`](../native-code/x3/x3-resource-worker.md) | `00:B80C` | `00380C` | 8/16 | 5 | — | Staging worker, history copies and scheduling checkpoints |
| X3 | [`00:8187`](../native-code/x3/x3-shared-00816e.md) | `00:8187` | `000187` | 8/8 | 6 | — | Variable task delay for the X3 pause exit and opening sequence |
| X3 | [`00:818F`](../native-code/x3/x3-shared-00816e.md) | `00:818F` | `00018F` | 8/8 | 1 | — | Variable task delay for the X3 pause exit and opening sequence |

## X3 palette, HUD, camera and transfer services

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:B297`](../native-code/x3/x3-shared-00b297.md) | `00:B297` | `003297` | 8/8 | 3 | — | Resource-offset and actor-attribute reset before stage preparation |
| X3 | [`00:9101`](../native-code/x3/x3-shared-00b297.md) | `00:9101` | `001101` | 8/8 | 1 | — | Resource-offset and actor-attribute reset before stage preparation |
| X3 | [`00:90ED`](../native-code/x3/x3-shared-00b297.md) | `00:90ED` | `0010ED` | 8/8 | 1 | — | Resource-offset and actor-attribute reset before stage preparation |
| X3 | [`00:B67A`](../native-code/x3/x3-shared-00b67a.md) | `00:B67A` | `00367A` | 8/8 | 2 | — | Stage palette lists, side selection and the two-byte update request |
| X3 | [`00:B684`](../native-code/x3/x3-shared-00b67a.md) | `00:B684` | `003684` | 8/8 | 3 | — | Stage palette lists, side selection and the two-byte update request |
| X3 | [`00:B819`](../native-code/x3/x3-shared-00b819.md) | `00:B819` | `003819` | 8/8 | 3 | — | Foreground and background fills, row segmentation and large queue cursors |
| X3 | [`00:B822`](../native-code/x3/x3-shared-00b819.md) | `00:B822` | `003822` | 8/8 | 1 | — | Foreground and background fills, row segmentation and large queue cursors |
| X3 | [`00:B913`](../native-code/x3/x3-shared-00b819.md) | `00:B913` | `003913` | 16/16 | 8 | — | Foreground and background fills, row segmentation and large queue cursors |
| X3 | [`00:BA32`](../native-code/x3/x3-shared-00b819.md) | `00:BA32` | `003A32` | 16/16 | 8 | — | Foreground and background fills, row segmentation and large queue cursors |
| X3 | [`00:B87B`](../native-code/x3/x3-shared-00b87b.md) | `00:B87B` | `00387B` | 16/8 | 2 | — | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows |
| X3 | [`00:B889`](../native-code/x3/x3-shared-00b87b.md) | `00:B889` | `003889` | 16/8 | 1 | — | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows |
| X3 | [`00:B855`](../native-code/x3/x3-shared-00b87b.md) | `00:B855` | `003855` | 16/8 | 2 | — | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows |
| X3 | [`00:D768`](../native-code/x3/x3-shared-00b87b.md) | `00:D768` | `005768` | 16/8 | 1 | — | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows |
| X3 | [`00:D76C`](../native-code/x3/x3-shared-00b87b.md) | `00:D76C` | `00576C` | 16/8 | 1 | — | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows |
| X3 | [`00:E24A`](../native-code/x3/x3-shared-00b87b.md) | `00:E24A` | `00624A` | 16/8 | 1 | — | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows |
| X3 | [`03:8874`](../native-code/x3/x3-shared-00b87b.md) | `03:8874` | `018874` | 8/8 | 1 | — | Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows |
| X3 | [`00:CA81`](../native-code/x3/x3-shared-00ca81.md) | `00:CA81` | `004A81` | 8/8 | 4 | — | Pause slide edges dispatch through the current cursor twice |
| X3 | [`00:CAA9`](../native-code/x3/x3-shared-00ca81.md) | `00:CAA9` | `004AA9` | 8/8 | 3 | — | Pause slide edges dispatch through the current cursor twice |
| X3 | [`00:CC88`](../native-code/x3/x3-shared-00cc88.md) | `00:CC88` | `004C88` | 8/8 | 1 | — | Pause close, background DMA, worker waits and optional restore lists |
| X3 | [`00:D5F7`](../native-code/x3/x3-shared-00cc88.md) | `00:D5F7` | `0055F7` | 8/8 | 1 | — | Pause close, background DMA, worker waits and optional restore lists |
| X3 | [`00:D113`](../native-code/x3/x3-shared-00d113.md) | `00:D113` | `005113` | 8/8 | 2 | — | Direct pause meters, ownership and saturation before label setup |
| X3 | [`00:D191`](../native-code/x3/x3-shared-00d113.md) | `00:D191` | `005191` | 8/8 | 2 | — | Direct pause meters, ownership and saturation before label setup |
| X3 | [`00:D160`](../native-code/x3/x3-shared-00d160.md) | `00:D160` | `005160` | 8/8 | 1 | — | Pause ride armor bits and independent two-row writes |
| X3 | [`00:D2AD`](../native-code/x3/x3-shared-00d160.md) | `00:D2AD` | `0052AD` | 8/8 | 1 | — | Pause ride armor bits and independent two-row writes |
| X3 | [`00:D1EB`](../native-code/x3/x3-shared-00d1eb.md) | `00:D1EB` | `0051EB` | 8/8 | 2 | — | Direct pause label streams, paired icon writes and the fixed exit row |
| X3 | [`00:D23C`](../native-code/x3/x3-shared-00d1eb.md) | `00:D23C` | `00523C` | 8/8 | 1 | — | Direct pause label streams, paired icon writes and the fixed exit row |
| X3 | [`00:D250`](../native-code/x3/x3-shared-00d1eb.md) | `00:D250` | `005250` | 8/8 | 2 | — | Direct pause label streams, paired icon writes and the fixed exit row |
| X3 | [`00:D275`](../native-code/x3/x3-shared-00d1eb.md) | `00:D275` | `005275` | 8/8 | 2 | — | Direct pause label streams, paired icon writes and the fixed exit row |
| X3 | [`03:8FED`](../native-code/x3/x3-shared-039005.md) | `03:8FED` | `018FED` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:9005`](../native-code/x3/x3-shared-039005.md) | `03:9005` | `019005` | 8/16 | 1 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:907C`](../native-code/x3/x3-shared-039005.md) | `03:907C` | `01907C` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:90BB`](../native-code/x3/x3-shared-039005.md) | `03:90BB` | `0190BB` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:90E6`](../native-code/x3/x3-shared-039005.md) | `03:90E6` | `0190E6` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:919F`](../native-code/x3/x3-shared-039005.md) | `03:919F` | `01919F` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:91B1`](../native-code/x3/x3-shared-039005.md) | `03:91B1` | `0191B1` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:91B7`](../native-code/x3/x3-shared-039005.md) | `03:91B7` | `0191B7` | 8/16 | 1 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:91BD`](../native-code/x3/x3-shared-039005.md) | `03:91BD` | `0191BD` | 8/16 | 1 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:91C7`](../native-code/x3/x3-shared-039005.md) | `03:91C7` | `0191C7` | 8/16 | 1 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:9207`](../native-code/x3/x3-shared-039005.md) | `03:9207` | `019207` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:9288`](../native-code/x3/x3-shared-039005.md) | `03:9288` | `019288` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |
| X3 | [`03:92AA`](../native-code/x3/x3-shared-039005.md) | `03:92AA` | `0192AA` | 8/16 | 2 | — | Gameplay meter dispatch, refresh bits and overlapping terminal records |

## X2 menu and HUD, player state and display actors

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:C46E`](../native-code/x2/x2-shared-00c46e.md) | `00:C46E` | `00446E` | 8/8 | 2 | — | Pause close restores the window, reloads the foreground and waits on three bytes |
| X2 | [`00:C838`](../native-code/x2/x2-shared-00c838.md) | `00:C838` | `004838` | 8/8 | 3 | — | Direct pause bars, ownership and quarter-cell energy |
| X2 | [`00:C8C8`](../native-code/x2/x2-shared-00c8c8.md) | `00:C8C8` | `0048C8` | 8/8 | 2 | — | Dynamic weapon labels, icon strides and the separate Exit block |
| X2 | [`00:C8E7`](../native-code/x2/x2-shared-00c8c8.md) | `00:C8E7` | `0048E7` | 8/8 | 2 | — | Dynamic weapon labels, icon strides and the separate Exit block |
| X2 | [`00:C9C0`](../native-code/x2/x2-shared-00c9c0.md) | `00:C9C0` | `0049C0` | 8/8 | 2 | — | Lives words and the carry inherited from the icon writer |
| X2 | [`00:CB05`](../native-code/x2/x2-shared-00cb05.md) | `00:CB05` | `004B05` | 8/8 | 1 | — | Saving and restoring a VRAM window through DMA channel zero |
| X2 | [`00:D7E6`](../native-code/x2/x2-shared-00d7e6.md) | `00:D7E6` | `0057E6` | 8/16 | 3 | — | Tracked health updates, partial segments and the common return |
| X2 | [`00:E4D5`](../native-code/x2/x2-shared-00e4d5.md) | `00:E4D5` | `0064D5` | 8/8 | 2 | — | Playback equipment header and two bank-relative clears |
| X2 | [`00:E56B`](../native-code/x2/x2-shared-00e56b.md) | `00:E56B` | `00656B` | 8/8 | 4 | — | Configurable controller masks, conflict swaps and rising edges |
| X2 | [`00:F013`](../native-code/x2/x2-shared-00f013.md) | `00:F013` | `007013` | 8/8 | 1 | — | Stage-end display inputs and sixteen presentation cells |
| X2 | [`00:F418`](../native-code/x2/x2-shared-00f418.md) | `00:F418` | `007418` | 8/8 | 3 | — | Sixteen stage-end display slots and the shared selector override |
| X2 | [`00:F4A4`](../native-code/x2/x2-shared-00f4a4.md) | `00:F4A4` | `0074A4` | 8/8 | 3 | — | Fixed stage-end palette controls outside the placement set |
| X2 | [`00:F4DA`](../native-code/x2/x2-shared-00f4a4.md) | `00:F4DA` | `0074DA` | 8/8 | 3 | — | Fixed stage-end palette controls outside the placement set |
| X2 | [`2A:D883`](../native-code/x2/x2-shared-2add04.md) | `2A:D883` | `155883` | 8/8 | 1 | — | Sigma Virus BG3 mask, scroll window and hidden intervals |
| X2 | [`2A:D899`](../native-code/x2/x2-shared-2add04.md) | `2A:D899` | `155899` | 8/8 | 1 | — | Sigma Virus BG3 mask, scroll window and hidden intervals |
| X2 | [`2A:E666`](../native-code/x2/x2-shared-2ae6ba.md) | `2A:E666` | `156666` | 8/8 | 2 | — | Neo Sigma switches five contact and terrain descriptor pairs |
| X2 | [`2A:E671`](../native-code/x2/x2-shared-2ae6ba.md) | `2A:E671` | `156671` | 8/8 | 2 | — | Neo Sigma switches five contact and terrain descriptor pairs |
| X2 | [`2A:E675`](../native-code/x2/x2-shared-2ae6ba.md) | `2A:E675` | `156675` | 8/8 | 1 | — | Neo Sigma switches five contact and terrain descriptor pairs |

## Assembly selectors and processor-side sprite output

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:D6BD`](../native-code/x1/x1-service-8280b4.md) | `80:D6BD` | `0056BD` | 8/16 | 4 | — | Actor view flags, six pointer queues and output capacity |
| X1 | [`80:D71A`](../native-code/x1/x1-service-8280b4.md) | `80:D71A` | `00571A` | 16/16 | 4 | — | Actor view flags, six pointer queues and output capacity |
| X1 | [`80:D77B`](../native-code/x1/x1-service-8280b4.md) | `80:D77B` | `00577B` | 8/16 | 1 | — | Actor view flags, six pointer queues and output capacity |
| X1 | [`80:D780`](../native-code/x1/x1-service-8280b4.md) | `80:D780` | `005780` | 8/16 | 4 | — | Actor view flags, six pointer queues and output capacity |
| X1 | [`80:D6F8`](../native-code/x1/x1-service-819588.md) | `80:D6F8` | `0056F8` | 16/16 | 4 | — | Helmet-dependent pose selectors and three armor records |
| X2 | [`00:D42A`](../native-code/x2/x2-service-00d25a.md) | `00:D42A` | `00542A` | 8/16 | 3 | — | Ordered sprite packing, C4 submission and conditional OAM staging |
| X2 | [`00:D46B`](../native-code/x2/x2-service-00d25a.md) | `00:D46B` | `00546B` | 16/16 | 3 | — | Ordered sprite packing, C4 submission and conditional OAM staging |
| X3 | [`03:8F70`](../native-code/x3/x3-shared-00dd55.md) | `03:8F70` | `018F70` | 8/16 | 3 | — | Opening actor $07, long render entry, queue order and optional transfer |
| X3 | [`03:8FB1`](../native-code/x3/x3-shared-00dd55.md) | `03:8FB1` | `018FB1` | 16/16 | 3 | — | Opening actor $07, long render entry, queue order and optional transfer |

## X1 effects, pickups and boss control

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:E9D8`](../native-code/x1/x1-shared-80e9d8.md) | `80:E9D8` | `0069D8` | 8/8 | 2 | — | Text worker startup threshold, advance input and page marker |
| X1 | [`80:ECFB`](../native-code/x1/x1-shared-80ecfb.md) | `80:ECFB` | `006CFB` | 8/8 | 2 | — | Options binding masks, six inline rows and two hexadecimal counters |
| X1 | [`80:EE49`](../native-code/x1/x1-shared-80ee49.md) | `80:EE49` | `006E49` | 8/8 | 2 | — | Options repeat delay, opposing directions and paired row redraws |
| X1 | [`81:9C85`](../native-code/x1/x1-shared-819c85.md) | `81:9C85` | `009C85` | 8/8 | 3 | — | Death palette brightening, component saturation and publication order |
| X1 | [`81:9E0E`](../native-code/x1/x1-shared-819e0e.md) | `81:9E0E` | `009E0E` | 8/8 | 2 | — | Death setup, negative small-effect status and the subtype $11 lifetime |
| X1 | [`81:9FD7`](../native-code/x1/x1-shared-819fd7.md) | `81:9FD7` | `009FD7` | 8/8 | 3 | — | Fire Wave hold timer, synthetic Shot presses and an aliased decrement |
| X1 | [`82:8538`](../native-code/x1/x1-shared-828538.md) | `82:8538` | `010538` | 8/8 | 4 | — | Boomerang Cutter item priority, delayed transport and shared release byte |
| X1 | [`82:BCA9`](../native-code/x1/x1-shared-82bca9.md) | `82:BCA9` | `013CA9` | 8/8 | 2 | — | Bee Blader wreck scatter, downward crush and landing order |
| X1 | [`82:BCCD`](../native-code/x1/x1-shared-82bca9.md) | `82:BCCD` | `013CCD` | 8/8 | 3 | — | Bee Blader wreck scatter, downward crush and landing order |
| X1 | [`82:C4E5`](../native-code/x1/x1-shared-82c4e5.md) | `82:C4E5` | `0144E5` | 8/8 | 3 | — | Terminal segment defeat, two retirement routes and six moving drop attempts |
| X1 | [`82:C533`](../native-code/x1/x1-shared-82c533.md) | `82:C533` | `014533` | 8/8 | 3 | — | Segment contact before delayed motion, curved support and player displacement |
| X1 | [`82:DE86`](../native-code/x1/x1-shared-82de86.md) | `82:DE86` | `015E86` | 8/8 | 3 | — | Bosspider preparation, script clock and unsnapped return |
| X1 | [`82:DFC0`](../native-code/x1/x1-shared-82dfc0.md) | `82:DFC0` | `015FC0` | 8/8 | 3 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |

## Object loading, scatter batches and palette programming

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:B0A7`](../native-code/x1/x1-service-80b087.md) | `80:B0A7` | `0030A7` | 8/8 | 3 | — | Object group staging and queued transfers |
| X1 | [`80:B171`](../native-code/x1/x1-service-80b087.md) | `80:B171` | `003171` | 8/16 | 5 | — | Object group staging and queued transfers |
| X2 | [`00:AD38`](../native-code/x2/x2-service-00da22.md) | `00:AD38` | `002D38` | 8/8 | 4 | — | Type 3 defaults, resource lookup and slot reuse |
| X2 | [`00:AE17`](../native-code/x2/x2-service-00da22.md) | `00:AE17` | `002E17` | 8/16 | 4 | — | Type 3 defaults, resource lookup and slot reuse |
| X3 | [`00:B1FC`](../native-code/x3/x3-service-00b1dc.md) | `00:B1FC` | `0031FC` | 8/8 | 4 | — | Deferred object loads and scatter transfers at boss transitions |
| X3 | [`00:B2DB`](../native-code/x3/x3-service-00b1dc.md) | `00:B2DB` | `0032DB` | 8/16 | 4 | — | Deferred object loads and scatter transfers at boss transitions |
| X1 | [`82:8000`](../native-code/x1/x1-service-828011.md) | `82:8000` | `010000` | 8/8 | 3 | — | Palette program loader, destination displacement and status restoration |
| X2 | [`01:8000`](../native-code/x2/x2-service-018011.md) | `01:8000` | `008000` | 8/8 | 4 | — | Palette descriptor copying and caller status |
| X3 | [`01:804A`](../native-code/x3/x3-service-00b1dc.md) | `01:804A` | `00804A` | 8/16 | 4 | — | Deferred object loads and scatter transfers at boss transitions |

## X2 HUD, patrol and encounter transitions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:D4BB`](../native-code/x2/x2-shared-00d4bb.md) | `00:D4BB` | `0054BB` | 8/16 | 1 | — | Player health records, capacity clamp and shared reservation |
| X2 | [`00:D5E3`](../native-code/x2/x2-shared-00d5e3.md) | `00:D5E3` | `0055E3` | 8/16 | 2 | — | Packed weapon meter, icon sharing and zero-selection behavior |
| X2 | [`01:8115`](../native-code/x2/x2-shared-018115.md) | `01:8115` | `008115` | 8/8 | 2 | — | Presentation palette clear and the later replacement transfer |
| X2 | [`01:C2F6`](../native-code/x2/x2-shared-01c2f6.md) | `01:C2F6` | `00C2F6` | 8/8 | 3 | — | Hanged Reploid gravity uses the raw field parameter |
| X2 | [`01:DC7E`](../native-code/x2/x2-shared-01dc7e.md) | `01:DC7E` | `00DC7E` | 8/8 | 3 | — | Sub-tank descriptor selected after every outer phase |
| X2 | [`02:A305`](../native-code/x2/x2-shared-02a305.md) | `02:A305` | `012305` | 8/8 | 3 | — | Vehicle grade changes adjust the pose base before release |
| X2 | [`02:A5E3`](../native-code/x2/x2-shared-02a5e3.md) | `02:A5E3` | `0125E3` | 8/8 | 3 | — | Vehicle reverse input, turn admission and same-call overrides |
| X2 | [`02:AA17`](../native-code/x2/x2-shared-02aa17.md) | `02:AA17` | `012A17` | 8/8 | 1 | — | Road Rider grade changes reload a fixed body selector |
| X2 | [`02:AA45`](../native-code/x2/x2-shared-02aa45.md) | `02:AA45` | `012A45` | 8/8 | 2 | — | Road Rider correction when the player is on the opposite side |
| X2 | [`02:C11B`](../native-code/x2/x2-shared-02c11b.md) | `02:C11B` | `01411B` | 8/8 | 2 | — | Refleczer destruction selects type-one ID $37 before the shared allocator |
| X2 | [`03:8AB1`](../native-code/x2/x2-shared-038ab1.md) | `03:8AB1` | `018AB1` | 8/8 | 2 | — | Rabbit Ride Armor source retention rectangle |
| X2 | [`03:8B11`](../native-code/x2/x2-shared-038b11.md) | `03:8B11` | `018B11` | 8/8 | 3 | — | Mounted destruction begins with nine effects and a two-effect continuation |
| X2 | [`03:8B7C`](../native-code/x2/x2-shared-038b7c.md) | `03:8B7C` | `018B7C` | 8/8 | 3 | — | Alternating eight-effect tail and preserved slot links |
| X2 | [`03:963F`](../native-code/x2/x2-shared-03963f.md) | `03:963F` | `01963F` | 8/8 | 1 | — | Searchlight shutdown, mask restoration and inactive refresh |
| X2 | [`03:9671`](../native-code/x2/x2-shared-039671.md) | `03:9671` | `019671` | 8/8 | 3 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:B4AC`](../native-code/x2/x2-shared-03b4ac.md) | `03:B4AC` | `01B4AC` | 8/8 | 3 | — | Morph Moth cocoon angle step and sign-crossing clock |
| X2 | [`00:D525`](../native-code/x2/x2-shared-00d4bb.md) | `00:D525` | `005525` | 8/16 | 2 | — | Player health records, capacity clamp and shared reservation |
| X2 | [`00:D56C`](../native-code/x2/x2-shared-00d4bb.md) | `00:D56C` | `00556C` | 8/16 | 2 | — | Player health records, capacity clamp and shared reservation |
| X2 | [`00:D590`](../native-code/x2/x2-shared-00d4bb.md) | `00:D590` | `005590` | 8/16 | 2 | — | Player health records, capacity clamp and shared reservation |
| X2 | [`00:D5E8`](../native-code/x2/x2-shared-00d5e3.md) | `00:D5E8` | `0055E8` | 8/16 | 1 | — | Packed weapon meter, icon sharing and zero-selection behavior |
| X2 | [`00:D5EE`](../native-code/x2/x2-shared-00d5e3.md) | `00:D5EE` | `0055EE` | 8/16 | 1 | — | Packed weapon meter, icon sharing and zero-selection behavior |
| X2 | [`00:D62D`](../native-code/x2/x2-shared-00d5e3.md) | `00:D62D` | `00562D` | 8/16 | 3 | — | Packed weapon meter, icon sharing and zero-selection behavior |
| X2 | [`00:D6AE`](../native-code/x2/x2-shared-00d5e3.md) | `00:D6AE` | `0056AE` | 8/16 | 3 | — | Packed weapon meter, icon sharing and zero-selection behavior |
| X2 | [`03:8B02`](../native-code/x2/x2-shared-038b11.md) | `03:8B02` | `018B02` | 8/8 | 2 | — | Mounted destruction begins with nine effects and a two-effect continuation |
| X2 | [`03:9498`](../native-code/x2/x2-shared-039671.md) | `03:9498` | `019498` | 8/8 | 2 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:95C5`](../native-code/x2/x2-shared-039671.md) | `03:95C5` | `0195C5` | 8/8 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:95E9`](../native-code/x2/x2-shared-039671.md) | `03:95E9` | `0195E9` | 8/8 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:9608`](../native-code/x2/x2-shared-039671.md) | `03:9608` | `019608` | 16/8 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:96CC`](../native-code/x2/x2-shared-039671.md) | `03:96CC` | `0196CC` | 8/8 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:B4D7`](../native-code/x2/x2-shared-03b4ac.md) | `03:B4D7` | `01B4D7` | 8/8 | 2 | — | Morph Moth cocoon angle step and sign-crossing clock |

## X3 options, palette pairs and copied interrupt code

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:8A40`](../native-code/x3/x3-shared-008a40.md) | `00:8A40` | `000A40` | 8/8 | 2 | — | Two staggered opening records, four movements and one shared palette backup |
| X3 | [`04:D9A7`](../native-code/x3/x3-shared-008a40.md) | `04:D9A7` | `0259A7` | 8/8 | 2 | — | Two staggered opening records, four movements and one shared palette backup |
| X3 | [`04:D9CE`](../native-code/x3/x3-shared-008a40.md) | `04:D9CE` | `0259CE` | 8/8 | 2 | — | Two staggered opening records, four movements and one shared palette backup |
| X3 | [`04:D9F8`](../native-code/x3/x3-shared-008a40.md) | `04:D9F8` | `0259F8` | 16/16 | 2 | — | Two staggered opening records, four movements and one shared palette backup |
| X3 | [`04:DA41`](../native-code/x3/x3-shared-008a40.md) | `04:DA41` | `025A41` | 16/16 | 2 | — | Two staggered opening records, four movements and one shared palette backup |
| X3 | [`00:8BB4`](../native-code/x3/x3-shared-008bb4.md) | `00:8BB4` | `000BB4` | 8/8 | 2 | — | Six opening scroll words and the two request bytes consumed by the alternate IRQ |
| X3 | [`00:8BB8`](../native-code/x3/x3-shared-008bb4.md) | `00:8BB8` | `000BB8` | 8/8 | 3 | — | Six opening scroll words and the two request bytes consumed by the alternate IRQ |
| X3 | [`07:8026`](../native-code/x3/x3-shared-008bb4.md) | `07:8026` | `038026` | 8/8 | 1 | — | Six opening scroll words and the two request bytes consumed by the alternate IRQ |
| X3 | [`07:805A`](../native-code/x3/x3-shared-008bb4.md) | `07:805A` | `03805A` | 8/8 | 1 | — | Six opening scroll words and the two request bytes consumed by the alternate IRQ |
| X3 | [`07:8089`](../native-code/x3/x3-shared-008bb4.md) | `07:8089` | `038089` | 16/8 | 1 | — | Six opening scroll words and the two request bytes consumed by the alternate IRQ |
| X3 | [`07:809A`](../native-code/x3/x3-shared-008bb4.md) | `07:809A` | `03809A` | 8/8 | 1 | — | Six opening scroll words and the two request bytes consumed by the alternate IRQ |
| X3 | [`07:80BF`](../native-code/x3/x3-shared-008bb4.md) | `07:80BF` | `0380BF` | 8/8 | 1 | — | Six opening scroll words and the two request bytes consumed by the alternate IRQ |
| X3 | [`00:D451`](../native-code/x3/x3-shared-00d451.md) | `00:D451` | `005451` | 8/8 | 2 | — | Pause life digit and the inherited carry from equipment icons |
| X3 | [`00:D5B9`](../native-code/x3/x3-shared-00d5b9.md) | `00:D5B9` | `0055B9` | 8/8 | 1 | — | Pause tilemap capture and the matching reverse transfer request |
| X3 | [`00:D6D6`](../native-code/x3/x3-shared-00d6d6.md) | `00:D6D6` | `0056D6` | 8/8 | 3 | — | Pause weapon changes release linked targets before pool cleanup |
| X3 | [`00:D712`](../native-code/x3/x3-shared-00d6d6.md) | `00:D712` | `005712` | 8/8 | 3 | — | Pause weapon changes release linked targets before pool cleanup |
| X3 | [`00:DD27`](../native-code/x3/x3-shared-00dd27.md) | `00:DD27` | `005D27` | 8/8 | 1 | — | One pending background anchor between primary and secondary scroll |
| X3 | [`00:E480`](../native-code/x3/x3-shared-00dd27.md) | `00:E480` | `006480` | 8/8 | 2 | — | One pending background anchor between primary and secondary scroll |
| X3 | [`00:E66F`](../native-code/x3/x3-shared-00e66f.md) | `00:E66F` | `00666F` | 8/8 | 7 | — | Dialogue task, banked reader, thirteen control handlers and transfer timing |
| X3 | [`00:E624`](../native-code/x3/x3-shared-00e66f.md) | `00:E624` | `006624` | 8/8 | 2 | — | Dialogue task, banked reader, thirteen control handlers and transfer timing |
| X3 | [`00:E921`](../native-code/x3/x3-shared-00e66f.md) | `00:E921` | `006921` | 8/8 | 8 | — | Dialogue task, banked reader, thirteen control handlers and transfer timing |
| X3 | [`00:E965`](../native-code/x3/x3-shared-00e66f.md) | `00:E965` | `006965` | 8/8 | 2 | — | Dialogue task, banked reader, thirteen control handlers and transfer timing |
| X3 | [`00:E972`](../native-code/x3/x3-shared-00e66f.md) | `00:E972` | `006972` | 8/8 | 5 | — | Dialogue task, banked reader, thirteen control handlers and transfer timing |
| X3 | [`00:EA2F`](../native-code/x3/x3-shared-00ea2f.md) | `00:EA2F` | `006A2F` | 8/8 | 4 | — | Options navigation, held-repeat timing, mode selection and six binding labels |
| X3 | [`00:EBE0`](../native-code/x3/x3-shared-00ea2f.md) | `00:EBE0` | `006BE0` | 8/8 | 2 | — | Options navigation, held-repeat timing, mode selection and six binding labels |
| X3 | [`00:EC41`](../native-code/x3/x3-shared-00ea2f.md) | `00:EC41` | `006C41` | 8/8 | 3 | — | Options navigation, held-repeat timing, mode selection and six binding labels |
| X3 | [`00:ECAA`](../native-code/x3/x3-shared-00ea2f.md) | `00:ECAA` | `006CAA` | 8/8 | 4 | — | Options navigation, held-repeat timing, mode selection and six binding labels |
| X3 | [`00:ECFC`](../native-code/x3/x3-shared-00ea2f.md) | `00:ECFC` | `006CFC` | 8/8 | 2 | — | Options navigation, held-repeat timing, mode selection and six binding labels |
| X3 | [`00:EFC9`](../native-code/x3/x3-shared-00efc9.md) | `00:EFC9` | `006FC9` | 8/8 | 1 | — | Stage-end display inputs, work clear and two sixteen-byte presentation lists |
| X3 | [`00:F322`](../native-code/x3/x3-shared-00f322.md) | `00:F322` | `007322` | 8/8 | 4 | — | Sixteen display cells, the shared override and the separate prompt |
| X3 | [`00:F33E`](../native-code/x3/x3-shared-00f322.md) | `00:F33E` | `00733E` | 8/8 | 4 | — | Sixteen display cells, the shared override and the separate prompt |
| X3 | [`00:F3FF`](../native-code/x3/x3-shared-00f322.md) | `00:F3FF` | `0073FF` | 8/8 | 1 | — | Sixteen display cells, the shared override and the separate prompt |
| X3 | [`00:F3E4`](../native-code/x3/x3-shared-00f3e4.md) | `00:F3E4` | `0073E4` | 8/8 | 3 | — | Dedicated pair of palette effects after the display grid |
| X3 | [`00:F3AE`](../native-code/x3/x3-shared-00f3e4.md) | `00:F3AE` | `0073AE` | 8/8 | 3 | — | Dedicated pair of palette effects after the display grid |
| X3 | [`03:B89F`](../native-code/x3/x3-shared-03b89f.md) | `03:B89F` | `01B89F` | 8/16 | 1 | — | Fixed-color window shadows between the partial save and initial bounds |
| X3 | [`7E:24E4`](../native-code/x3/x3-shared-0884e4.md) | `08:84E4` | `0404E4` | 8/8 | 1 | — | Odd opening IRQ, two channel-zero requests and scroll publication |
| X3 | [`7E:253A`](../native-code/x3/x3-shared-0884e4.md) | `08:853A` | `04053A` | 8/8 | 2 | — | Odd opening IRQ, two channel-zero requests and scroll publication |
| X3 | [`7E:2564`](../native-code/x3/x3-shared-0884e4.md) | `08:8564` | `040564` | 8/8 | 2 | — | Odd opening IRQ, two channel-zero requests and scroll publication |
| X3 | [`7E:25A1`](../native-code/x3/x3-shared-0884e4.md) | `08:85A1` | `0405A1` | 8/8 | 2 | — | Odd opening IRQ, two channel-zero requests and scroll publication |

## X1 ride armor, weapons and player motion scripts

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:871D`](../native-code/x1/x1-shared-83871d.md) | `83:871D` | `01871D` | 8/8 | 2 | — | Ride Armor air punch direction, walk and jump speeds |
| X1 | [`83:875B`](../native-code/x1/x1-shared-83875b.md) | `83:875B` | `01875B` | 8/8 | 7 | — | Ride Armor double tap and button arbitration |
| X1 | [`83:879E`](../native-code/x1/x1-shared-83875b.md) | `83:879E` | `01879E` | 8/8 | 6 | — | Ride Armor double tap and button arbitration |
| X1 | [`83:87BB`](../native-code/x1/x1-shared-8387bb.md) | `83:87BB` | `0187BB` | 8/8 | 4 | — | Ride Armor activation range and post-contact clamps |
| X1 | [`83:8810`](../native-code/x1/x1-shared-838810.md) | `83:8810` | `018810` | 8/8 | 5 | — | Ride Armor rider visibility, recoil movement and terminal countdown |
| X1 | [`83:88C4`](../native-code/x1/x1-shared-838810.md) | `83:88C4` | `0188C4` | 8/8 | 4 | — | Ride Armor rider visibility, recoil movement and terminal countdown |
| X1 | [`83:8948`](../native-code/x1/x1-shared-8387bb.md) | `83:8948` | `018948` | 8/8 | 5 | — | Ride Armor activation range and post-contact clamps |
| X1 | [`83:8969`](../native-code/x1/x1-shared-838969.md) | `83:8969` | `018969` | 8/8 | 3 | — | Ride Armor dash continuation and punch movement |
| X1 | [`83:9DC5`](../native-code/x1/x1-shared-839dc5.md) | `83:9DC5` | `019DC5` | 8/8 | 3 | — | Charged Rolling Shield position after contact, blink and release |
| X1 | [`83:A55B`](../native-code/x1/x1-shared-83a55b.md) | `83:A55B` | `01A55B` | 8/8 | 3 | — | Shotgun Ice sled breakup and deferred debris velocities |
| X1 | [`83:B3C7`](../native-code/x1/x1-shared-83b3c7.md) | `83:B3C7` | `01B3C7` | 8/8 | 4 | — | Armored Armadillo nonlethal body contact and player HP latch |
| X1 | [`83:BACA`](../native-code/x1/x1-shared-83baca.md) | `83:BACA` | `01BACA` | 8/8 | 2 | — | Armored Armadillo shock slide and five mirrored armor fragments |
| X1 | [`84:8705`](../native-code/x1/x1-shared-848705.md) | `84:8705` | `020705` | 8/8 | 2 | — | Foreground inspection mode, five numeric records and the following cursor update |
| X1 | [`84:9FF2`](../native-code/x1/x1-shared-849ff2.md) | `84:9FF2` | `021FF2` | 8/8 | 3 | — | Stage 05 checkpoint actor and the distinct player wait action $46 |
| X1 | [`84:A014`](../native-code/x1/x1-shared-84a014.md) | `84:A014` | `022014` | 8/8 | 3 | — | Sigma terminal ramp, player action $34 and camera exit |
| X1 | [`84:A01D`](../native-code/x1/x1-shared-84a01d.md) | `84:A01D` | `02201D` | 8/8 | 3 | — | Capsule exit request and the one-visit crystal marker |
| X1 | [`84:A026`](../native-code/x1/x1-shared-84a026.md) | `84:A026` | `022026` | 8/8 | 4 | — | Two requests for player action $3C and actor $67's grip offsets |
| X1 | [`84:A038`](../native-code/x1/x1-shared-84a038.md) | `84:A038` | `022038` | 8/8 | 3 | — | Arm Parts award, forced input and delayed action $40 release |
| X1 | [`84:B479`](../native-code/x1/x1-shared-84b479.md) | `84:B479` | `023479` | 8/8 | 2 | — | Thunder Slimer landing, alternating BG2 scroll buffers and the staged HDMA list |
| X1 | [`84:B514`](../native-code/x1/x1-shared-84b479.md) | `84:B514` | `023514` | 16/16 | 2 | — | Thunder Slimer landing, alternating BG2 scroll buffers and the staged HDMA list |

## Pose cache and transfer queues

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:949C`](../native-code/x2/x2-shared-08949c.md) | `08:949C` | `04149C` | 8/8 | 3 | — | Player pose cache and conditional queue call |
| X1 | [`84:8FCA`](../native-code/x1/x1-service-848fca.md) | `84:8FCA` | `020FCA` | 8/8 | 2 | — | Pose requests and the eight-byte OBJ transfer queue |
| X2 | [`08:C9B8`](../native-code/x2/x2-service-08c9b8.md) | `08:C9B8` | `0449B8` | 8/8 | 5 | — | Pose upload requests and the eight-byte VRAM queue |
| X3 | [`04:BCA2`](../native-code/x3/x3-service-04bca2.md) | `04:BCA2` | `023CA2` | 8/8 | 2 | — | Pose changes queue VRAM transfers for bosses and claws |
| X3 | [`04:BC95`](../native-code/x3/x3-service-04bca2.md) | `04:BC95` | `023C95` | 8/8 | 1 | — | Pose changes queue VRAM transfers for bosses and claws |

## X2 grabs, channel transfers and item selection

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:A371`](../native-code/x2/x2-shared-04a371.md) | `04:A371` | `022371` | 8/16 | 1 | — | Wire Sponge ceiling hook allocation and early recovery |
| X2 | [`04:B2E4`](../native-code/x2/x2-shared-04b2e4.md) | `04:B2E4` | `0232E4` | 8/8 | 3 | — | Magna Centipede final body orientation merge |
| X2 | [`04:B538`](../native-code/x2/x2-shared-04b538.md) | `04:B538` | `023538` | 8/8 | 2 | — | Magna Centipede pull and throw publish integer coordinates |
| X2 | [`04:B6A2`](../native-code/x2/x2-shared-04b6a2.md) | `04:B6A2` | `0236A2` | 8/8 | 3 | — | Magna Centipede four cumulative drain levels |
| X2 | [`04:BBE8`](../native-code/x2/x2-shared-04bbe8.md) | `04:BBE8` | `023BE8` | 8/8 | 1 | — | Agile delayed copies, two lag offsets and final queue post |
| X2 | [`04:BC3C`](../native-code/x2/x2-shared-04bc3c.md) | `04:BC3C` | `023C3C` | 8/8 | 3 | — | Agile reserves two child slots in descending role order |
| X2 | [`04:BC6B`](../native-code/x2/x2-shared-04bc6b.md) | `04:BC6B` | `023C6B` | 8/8 | 2 | — | Agile Y history fill, rolling writes and sentinel clock |
| X2 | [`04:BCD1`](../native-code/x2/x2-shared-04bcd1.md) | `04:BCD1` | `023CD1` | 8/8 | 1 | — | Three X-Hunter attribute clocks and expiry values |
| X2 | [`04:D7C4`](../native-code/x2/x2-shared-04d7c4.md) | `04:D7C4` | `0257C4` | 8/8 | 3 | — | Opening actor $12 builds and retires channel-five horizontal scroll |
| X2 | [`07:A60E`](../native-code/x2/x2-shared-07a60e.md) | `07:A60E` | `03A60E` | 8/8 | 2 | — | Garakuta Robot two ordered debris attempts after a nonterminal break |
| X2 | [`07:DB87`](../native-code/x2/x2-shared-07db87.md) | `07:DB87` | `03DB87` | 8/8 | 1 | — | Sea Canthller next magnitude before the current motion step |
| X2 | [`07:DC0B`](../native-code/x2/x2-shared-07dc0b.md) | `07:DC0B` | `03DC0B` | 8/8 | 4 | — | Sea Canthller exit selects four weapon-energy drops before the final signal |
| X2 | [`07:F4F9`](../native-code/x2/x2-shared-07f4f9.md) | `07:F4F9` | `03F4F9` | 8/8 | 1 | — | Opening group four horizontal thresholds and the fall decision |
| X2 | [`07:F50F`](../native-code/x2/x2-shared-07f50f.md) | `07:F50F` | `03F50F` | 8/16 | 3 | — | Opening group member two tests player overlap and latches contact |
| X2 | [`04:BC92`](../native-code/x2/x2-shared-04bbe8.md) | `04:BC92` | `023C92` | 8/8 | 2 | — | Agile delayed copies, two lag offsets and final queue post |
| X2 | [`04:BC81`](../native-code/x2/x2-shared-04bc6b.md) | `04:BC81` | `023C81` | 8/8 | 1 | — | Agile Y history fill, rolling writes and sentinel clock |
| X2 | [`04:B8A4`](../native-code/x2/x2-shared-04bc6b.md) | `04:B8A4` | `0238A4` | 8/8 | 1 | — | Agile Y history fill, rolling writes and sentinel clock |
| X2 | [`04:BB60`](../native-code/x2/x2-shared-04bc6b.md) | `04:BB60` | `023B60` | 8/8 | 1 | — | Agile Y history fill, rolling writes and sentinel clock |
| X2 | [`04:D70D`](../native-code/x2/x2-shared-04d7c4.md) | `04:D70D` | `02570D` | 8/8 | 2 | — | Opening actor $12 builds and retires channel-five horizontal scroll |
| X2 | [`07:DAA2`](../native-code/x2/x2-shared-07dc0b.md) | `07:DAA2` | `03DAA2` | 8/8 | 2 | — | Sea Canthller exit selects four weapon-energy drops before the final signal |
| X2 | [`01:D2B7`](../native-code/x2/x2-shared-07dc0b.md) | `01:D2B7` | `00D2B7` | 8/8 | 1 | — | Sea Canthller exit selects four weapon-energy drops before the final signal |
| X2 | [`07:F423`](../native-code/x2/x2-shared-07f4f9.md) | `07:F423` | `03F423` | 8/8 | 1 | — | Opening group four horizontal thresholds and the fall decision |
| X2 | [`07:F477`](../native-code/x2/x2-shared-07f4f9.md) | `07:F477` | `03F477` | 8/8 | 1 | — | Opening group four horizontal thresholds and the fall decision |
| X2 | [`07:F498`](../native-code/x2/x2-shared-07f4f9.md) | `07:F498` | `03F498` | 8/8 | 1 | — | Opening group four horizontal thresholds and the fall decision |

## Screen list and inline queue boundaries

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:8A7B`](../native-code/x1/x1-shared-808aea.md) | `80:8A7B` | `000A7B` | 8/8 | 1 | — | Seven-byte transfer parser and the exact bank-end exception |
| X2 | [`00:8707`](../native-code/x2/x2-shared-008707.md) | `00:8707` | `000707` | 8/8 | 1 | — | X2 shared transfer requests, seven-byte source lists and the $0500 queue |
| X3 | [`00:872F`](../native-code/x3/x3-service-00872f.md) | `00:872F` | `00072F` | 8/8 | 1 | — | X3 VRAM request queue and bank boundary handling |
| X2 | [`00:8669`](../native-code/x2/x2-service-7e219d.md) | `00:8669` | `000669` | 8/8 | 1 | — | NMI fixed fills and three VRAM transfer queues |
| X3 | [`00:8691`](../native-code/x3/x3-shared-03807d.md) | `00:8691` | `000691` | 8/8 | 1 | — | Stage Select transfer requests from weapon ownership flags |

## X2 opening and boss phase services

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:8000`](../native-code/x2/x2-shared-078000.md) | `07:8000` | `038000` | 8/8 | 3 | — | Opening transform preparation, interrupt handoff and actor release |
| X2 | [`07:8340`](../native-code/x2/x2-shared-078340.md) | `07:8340` | `038340` | 8/8 | 2 | — | Opening CPU consumer for synthetic Cx4 result records |
| X2 | [`07:BD72`](../native-code/x2/x2-shared-07bd72.md) | `07:BD72` | `03BD72` | 8/8 | 4 | — | Crystal Snail flash reload, frame mask and expiry |
| X2 | [`07:BD97`](../native-code/x2/x2-shared-07bd97.md) | `07:BD97` | `03BD97` | 8/8 | 4 | — | Crystal Snail five-step armor push before the flash update |
| X2 | [`07:BE83`](../native-code/x2/x2-shared-07be83.md) | `07:BE83` | `03BE83` | 8/8 | 1 | — | Crystal Snail restores the exposed body before the optional second animation |
| X2 | [`07:BE9B`](../native-code/x2/x2-shared-07be9b.md) | `07:BE9B` | `03BE9B` | 8/8 | 1 | — | Crystal Snail ground decision shared by recoil, opening and time release |
| X2 | [`07:C021`](../native-code/x2/x2-shared-07c021.md) | `07:C021` | `03C021` | 8/8 | 2 | — | Crystal Snail trail request cadence and 32 velocity pairs |
| X2 | [`07:CE77`](../native-code/x2/x2-shared-07ce77.md) | `07:CE77` | `03CE77` | 8/8 | 2 | — | Bubble Crab 112-line horizontal wave and final discarded read |
| X2 | [`07:CF2C`](../native-code/x2/x2-shared-07cf2c.md) | `07:CF2C` | `03CF2C` | 16/16 | 2 | — | Bubble Crab channel-four indirect runs and zero padding |
| X2 | [`07:823D`](../native-code/x2/x2-shared-078000.md) | `07:823D` | `03823D` | 8/8 | 2 | — | Opening transform preparation, interrupt handoff and actor release |
| X2 | [`07:827C`](../native-code/x2/x2-shared-078000.md) | `07:827C` | `03827C` | 8/8 | 2 | — | Opening transform preparation, interrupt handoff and actor release |
| X2 | [`07:8309`](../native-code/x2/x2-shared-078000.md) | `07:8309` | `038309` | 8/8 | 2 | — | Opening transform preparation, interrupt handoff and actor release |
| X2 | [`07:840E`](../native-code/x2/x2-shared-078340.md) | `07:840E` | `03840E` | 8/8 | 1 | — | Opening CPU consumer for synthetic Cx4 result records |
| X2 | [`07:CFBD`](../native-code/x2/x2-shared-07cf2c.md) | `07:CFBD` | `03CFBD` | 16/16 | 3 | — | Bubble Crab channel-four indirect runs and zero padding |

## Level services, actor state machines and Ride Armor heat

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:80B8`](../native-code/x3/x3-shared-0180b8.md) | `01:80B8` | `0080B8` | 8/8 | 2 | — | Symmetric main-screen mask runs during optional entry |
| X3 | [`01:AF4A`](../native-code/x3/x3-shared-01af4a.md) | `01:AF4A` | `00AF4A` | 8/8 | 2 | — | Charged drill admission, first-free debris and command order |
| X3 | [`01:C046`](../native-code/x3/x3-shared-01af4a.md) | `01:C046` | `00C046` | 8/8 | 1 | — | Charged drill admission, first-free debris and command order |
| X3 | [`01:DABD`](../native-code/x3/x3-shared-01dabd.md) | `01:DABD` | `00DABD` | 8/8 | 2 | — | Three pickup descriptor selectors and refresh timing |
| X3 | [`01:DCB2`](../native-code/x3/x3-shared-01dabd.md) | `01:DCB2` | `00DCB2` | 8/8 | 2 | — | Three pickup descriptor selectors and refresh timing |
| X3 | [`01:EA43`](../native-code/x3/x3-shared-01dabd.md) | `01:EA43` | `00EA43` | 8/8 | 2 | — | Three pickup descriptor selectors and refresh timing |
| X3 | [`01:FCB5`](../native-code/x3/x3-shared-01fcb5.md) | `01:FCB5` | `00FCB5` | 8/8 | 3 | — | Trapper scanner script cache, turns and alarm heading |
| X3 | [`02:C584`](../native-code/x3/x3-shared-02c584.md) | `02:C584` | `014584` | 16/16 | 2 | — | Horizontal patch boundary, tail-first queue and row packing |
| X3 | [`02:C6CB`](../native-code/x3/x3-shared-02c584.md) | `02:C6CB` | `0146CB` | 16/16 | 1 | — | Horizontal patch boundary, tail-first queue and row packing |
| X3 | [`02:EDBC`](../native-code/x3/x3-shared-02edbc.md) | `02:EDBC` | `016DBC` | 8/8 | 1 | — | Maoh impact reads ten map cells and commits eleven |
| X3 | [`02:F02D`](../native-code/x3/x3-shared-02f02d.md) | `02:F02D` | `01702D` | 8/8 | 2 | — | Maoh impact allocates a prefix of four effects |
| X3 | [`03:84B1`](../native-code/x3/x3-shared-0384b1.md) | `03:84B1` | `0184B1` | 8/8 | 3 | — | Stage Select helmet panel, cursor lag and three ownership tests |
| X3 | [`03:86E9`](../native-code/x3/x3-shared-0386e9.md) | `03:86E9` | `0186E9` | 8/8 | 1 | — | Stage Select shake effect requests and conditional draws |
| X3 | [`03:9B4B`](../native-code/x3/x3-shared-039b4b.md) | `03:9B4B` | `019B4B` | 8/8 | 2 | — | Ride Armor launcher interlock samples the previous script flag |
| X3 | [`03:A39E`](../native-code/x3/x3-shared-03a39e.md) | `03:A39E` | `01A39E` | 8/8 | 3 | — | Ride Armor pilot copy, blink and final boundary checks |
| X3 | [`03:A3B2`](../native-code/x3/x3-shared-03a3b2.md) | `03:A3B2` | `01A3B2` | 8/8 | 4 | — | Ride Armor double tap, Dash button and drill arbitration |
| X3 | [`03:A419`](../native-code/x3/x3-shared-03a3b2.md) | `03:A419` | `01A419` | 8/8 | 4 | — | Ride Armor double tap, Dash button and drill arbitration |
| X3 | [`03:A44E`](../native-code/x3/x3-shared-03a39e.md) | `03:A44E` | `01A44E` | 8/8 | 3 | — | Ride Armor pilot copy, blink and final boundary checks |
| X3 | [`03:A4A3`](../native-code/x3/x3-shared-03a39e.md) | `03:A4A3` | `01A4A3` | 8/8 | 3 | — | Ride Armor pilot copy, blink and final boundary checks |
| X3 | [`03:A4B7`](../native-code/x3/x3-shared-03a4b7.md) | `03:A4B7` | `01A4B7` | 8/8 | 3 | — | Ride Armor warning reloads the old interval and reaches destruction on visit 494 |
| X3 | [`03:A4D0`](../native-code/x3/x3-shared-03a4d0.md) | `03:A4D0` | `01A4D0` | 8/8 | 5 | — | Ride Armor destruction phases, release routes and effect attempts |
| X3 | [`03:A389`](../native-code/x3/x3-shared-03a3b2.md) | `03:A389` | `01A389` | 8/8 | 1 | — | Ride Armor double tap, Dash button and drill arbitration |
| X3 | [`03:A401`](../native-code/x3/x3-shared-03a3b2.md) | `03:A401` | `01A401` | 8/8 | 4 | — | Ride Armor double tap, Dash button and drill arbitration |
| X3 | [`03:A60D`](../native-code/x3/x3-shared-03a3b2.md) | `03:A60D` | `01A60D` | 8/8 | 2 | — | Ride Armor double tap, Dash button and drill arbitration |
| X3 | [`03:A1CA`](../native-code/x3/x3-shared-03a4d0.md) | `03:A1CA` | `01A1CA` | 8/8 | 2 | — | Ride Armor destruction phases, release routes and effect attempts |
| X3 | [`03:A63D`](../native-code/x3/x3-shared-03a4d0.md) | `03:A63D` | `01A63D` | 8/8 | 4 | — | Ride Armor destruction phases, release routes and effect attempts |
| X3 | [`04:D23A`](../native-code/x3/x3-shared-03a4d0.md) | `04:D23A` | `02523A` | 16/8 | 2 | — | Ride Armor destruction phases, release routes and effect attempts |

## Script selectors and countdowns

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:8F07`](../native-code/x1/x1-pool-f6a5-04.md) | `84:8F07` | `020F07` | 8/8 | 1 | — | Hadouken command, projectile and collision responses |
| X1 | [`84:8EEA`](../native-code/x1/x1-pool-f6a5-04.md) | `84:8EEA` | `020EEA` | 8/8 | 2 | — | Hadouken command, projectile and collision responses |
| X2 | [`08:C690`](../native-code/x2/x2-service-08c690.md) | `08:C690` | `044690` | 8/8 | 1 | — | Animation selection, countdown and relative loops |
| X2 | [`08:C673`](../native-code/x2/x2-service-08c690.md) | `08:C673` | `044673` | 8/8 | 3 | — | Animation selection, countdown and relative loops |
| X3 | [`04:B967`](../native-code/x3/x3-service-04b497.md) | `04:B967` | `023967` | 8/8 | 1 | — | Dash effect $0B allocation, scheduling and retirement |
| X3 | [`04:B94A`](../native-code/x3/x3-service-04b497.md) | `04:B94A` | `02394A` | 8/8 | 2 | — | Dash effect $0B allocation, scheduling and retirement |

## X2 Giga Crush phases, window geometry and suspension flags

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:9F23`](../native-code/x2/x2-shared-089f23.md) | `08:9F23` | `041F23` | 8/8 | 2 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:9EF8`](../native-code/x2/x2-shared-089f23.md) | `08:9EF8` | `041EF8` | 16/16 | 2 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:9F5A`](../native-code/x2/x2-shared-089f23.md) | `08:9F5A` | `041F5A` | 8/8 | 3 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:9FC3`](../native-code/x2/x2-shared-089f23.md) | `08:9FC3` | `041FC3` | 8/8 | 1 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:9FD2`](../native-code/x2/x2-shared-089f23.md) | `08:9FD2` | `041FD2` | 8/8 | 2 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:A0E0`](../native-code/x2/x2-shared-089f23.md) | `08:A0E0` | `0420E0` | 8/8 | 3 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:A191`](../native-code/x2/x2-shared-089f23.md) | `08:A191` | `042191` | 8/8 | 1 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:A1AA`](../native-code/x2/x2-shared-089f23.md) | `08:A1AA` | `0421AA` | 8/8 | 1 | — | Giga Crush phase clocks, line expansion and channel setup |
| X2 | [`08:A20E`](../native-code/x2/x2-shared-08a20e.md) | `08:A20E` | `04220E` | 8/8 | 5 | — | Giga Crush outer and inner extent reset |
| X2 | [`08:A222`](../native-code/x2/x2-shared-08a20e.md) | `08:A222` | `042222` | 8/8 | 3 | — | Giga Crush outer and inner extent reset |
| X2 | [`08:A236`](../native-code/x2/x2-shared-08a236.md) | `08:A236` | `042236` | 16/16 | 3 | — | Giga Crush paired outer and inner interval initialization |
| X2 | [`08:A256`](../native-code/x2/x2-shared-08a236.md) | `08:A256` | `042256` | 16/16 | 3 | — | Giga Crush paired outer and inner interval initialization |
| X2 | [`08:A276`](../native-code/x2/x2-shared-08a276.md) | `08:A276` | `042276` | 8/8 | 5 | — | Giga Crush midpoint extents and the zero-radius tail calls |
| X2 | [`08:A302`](../native-code/x2/x2-shared-08a276.md) | `08:A302` | `042302` | 8/8 | 3 | — | Giga Crush midpoint extents and the zero-radius tail calls |
| X2 | [`08:A38E`](../native-code/x2/x2-shared-08a38e.md) | `08:A38E` | `04238E` | 8/8 | 7 | — | Giga Crush scanline plotters, shared cursor and WRAM aliases |
| X2 | [`08:A430`](../native-code/x2/x2-shared-08a38e.md) | `08:A430` | `042430` | 8/8 | 4 | — | Giga Crush scanline plotters, shared cursor and WRAM aliases |
| X2 | [`08:A588`](../native-code/x2/x2-shared-08a38e.md) | `08:A588` | `042588` | 16/16 | 8 | — | Giga Crush scanline plotters, shared cursor and WRAM aliases |
| X2 | [`08:A59F`](../native-code/x2/x2-shared-08a59f.md) | `08:A59F` | `04259F` | 8/8 | 3 | — | Giga Crush seven suspension bits and increment-based restore |
| X2 | [`08:A5C3`](../native-code/x2/x2-shared-08a59f.md) | `08:A5C3` | `0425C3` | 8/8 | 3 | — | Giga Crush seven suspension bits and increment-based restore |

## X1 mine carts, arena handlers and Sting Chameleon attacks

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`87:8000`](../native-code/x1/x1-shared-878000.md) | `87:8000` | `038000` | 8/8 | 2 | — | Modal display, ascending digit slots and the editor cursor |
| X1 | [`87:807E`](../native-code/x1/x1-shared-878000.md) | `87:807E` | `03807E` | 8/8 | 2 | — | Modal display, ascending digit slots and the editor cursor |
| X1 | [`87:8118`](../native-code/x1/x1-shared-878000.md) | `87:8118` | `038118` | 8/8 | 1 | — | Modal display, ascending digit slots and the editor cursor |
| X1 | [`87:813B`](../native-code/x1/x1-shared-87813b.md) | `87:813B` | `03813B` | 8/8 | 2 | — | Modal figure slots, cursor acquisition and the 39-visit idle animation |
| X1 | [`87:9D6A`](../native-code/x1/x1-shared-879d6a.md) | `87:9D6A` | `039D6A` | 8/8 | 4 | — | Factory actor $2A, surface phases and integer player displacement |
| X1 | [`87:9E3F`](../native-code/x1/x1-shared-879e3f.md) | `87:9E3F` | `039E3F` | 8/8 | 4 | — | Factory actor $2A, optional phase-six tick and horizontal projectile $13 |
| X1 | [`87:9E43`](../native-code/x1/x1-shared-879e3f.md) | `87:9E43` | `039E43` | 8/8 | 4 | — | Factory actor $2A, optional phase-six tick and horizontal projectile $13 |
| X1 | [`87:C242`](../native-code/x1/x1-shared-87c242.md) | `87:C242` | `03C242` | 8/8 | 2 | — | Stage five actor $48, player attributes, lift path and group-seven handoff |
| X1 | [`87:C646`](../native-code/x1/x1-shared-87c646.md) | `87:C646` | `03C646` | 8/8 | 3 | — | Sky Claw destruction, fragment priority and per-slot admission |
| X1 | [`87:CF38`](../native-code/x1/x1-shared-87cf38.md) | `87:CF38` | `03CF38` | 8/8 | 4 | — | Capsule emergence child, rising debris and the final material test |
| X1 | [`87:DE3F`](../native-code/x1/x1-shared-87de3f.md) | `87:DE3F` | `03DE3F` | 8/8 | 4 | — | Storm Eagle $52, fresh pose markers before the damage scan |
| X1 | [`88:8A77`](../native-code/x1/x1-shared-888e4f.md) | `88:8A77` | `040A77` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8AAF`](../native-code/x1/x1-shared-888e4f.md) | `88:8AAF` | `040AAF` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8AC0`](../native-code/x1/x1-shared-888e4f.md) | `88:8AC0` | `040AC0` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8E4F`](../native-code/x1/x1-shared-888e4f.md) | `88:8E4F` | `040E4F` | 8/8 | 4 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8EA4`](../native-code/x1/x1-shared-888ea4.md) | `88:8EA4` | `040EA4` | 8/8 | 3 | — | Sting Chameleon ground tongue gate and landing timeout |
| X1 | [`88:9AAD`](../native-code/x1/x1-shared-889aad.md) | `88:9AAD` | `041AAD` | 8/8 | 2 | — | Mine cart $3C contact, three unconditional map clears and camera-limited refresh |
| X1 | [`88:9AE7`](../native-code/x1/x1-shared-889ae7.md) | `88:9AE7` | `041AE7` | 8/8 | 2 | — | Mine cart floor response, landing effect and rebound threshold |
| X1 | [`88:9B12`](../native-code/x1/x1-shared-889b12.md) | `88:9B12` | `041B12` | 8/8 | 2 | — | Mine cart wreck, previous marker and descending fragment packet |
| X1 | [`88:9B70`](../native-code/x1/x1-shared-889b70.md) | `88:9B70` | `041B70` | 8/8 | 3 | — | Mine cart $34 side collision and eight independent dust searches |
| X1 | [`88:DB7E`](../native-code/x1/x1-shared-88db7e.md) | `88:DB7E` | `045B7E` | 8/8 | 4 | — | Stage nine actor $69, window attempts, re-entry and presentation |

## X2 charge display, wall kick and death controls

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:BACB`](../native-code/x2/x2-shared-08bacb.md) | `08:BACB` | `043ACB` | 8/8 | 2 | — | Ladder action selectors and the same-update descent handoff |
| X2 | [`08:BAD2`](../native-code/x2/x2-shared-08bacb.md) | `08:BAD2` | `043AD2` | 8/8 | 2 | — | Ladder action selectors and the same-update descent handoff |
| X2 | [`08:BAD9`](../native-code/x2/x2-shared-08bacb.md) | `08:BAD9` | `043AD9` | 8/8 | 2 | — | Ladder action selectors and the same-update descent handoff |
| X2 | [`08:BE18`](../native-code/x2/x2-shared-08be18.md) | `08:BE18` | `043E18` | 8/8 | 3 | — | Charge palette requests, next selector and stored-shot event |
| X2 | [`08:BFAD`](../native-code/x2/x2-shared-08bfad.md) | `08:BFAD` | `043FAD` | 8/8 | 1 | — | Quarter-health pose offset and recovery edge |
| X2 | [`08:C00B`](../native-code/x2/x2-shared-08c00b.md) | `08:C00B` | `04400B` | 8/8 | 1 | — | Moving-water gravity selector and equality retention |
| X2 | [`08:C253`](../native-code/x2/x2-shared-08c253.md) | `08:C253` | `044253` | 8/8 | 2 | — | Death palette clock and independent five-bit saturation |
| X2 | [`08:C2A6`](../native-code/x2/x2-shared-08c2a6.md) | `08:C2A6` | `0442A6` | 8/8 | 1 | — | Wall-slide point geometry and exact terrain codes |
| X2 | [`08:C375`](../native-code/x2/x2-shared-08c375.md) | `08:C375` | `044375` | 8/8 | 3 | — | Wall kick and death requests for type-one effect $10 |
| X2 | [`08:C3C9`](../native-code/x2/x2-shared-08c375.md) | `08:C3C9` | `0443C9` | 8/8 | 1 | — | Wall kick and death requests for type-one effect $10 |
| X2 | [`08:C43E`](../native-code/x2/x2-shared-08c43e.md) | `08:C43E` | `04443E` | 8/8 | 1 | — | Strike Chain pressed-bit injection before command processing |
| X2 | [`08:C52E`](../native-code/x2/x2-shared-08c52e.md) | `08:C52E` | `04452E` | 8/8 | 3 | — | Shoryuken directional prefix, expiry and action acceptance |

## Dynamic tile transfers, suspension and palette requests

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:B44C`](../native-code/x1/x1-service-80b42c.md) | `80:B44C` | `00344C` | 8/8 | 1 | — | Background tile requests run in scheduler slot $20 |
| X2 | [`00:B101`](../native-code/x2/x2-event-15.md) | `00:B101` | `003101` | 8/8 | 2 | — | Crossing direction and resource selection |
| X2 | [`00:B110`](../native-code/x2/x2-service-00b110.md) | `00:B110` | `003110` | 16/16 | 2 | — | Dynamic tile queue, budget stalls and the post-transfer palette call |
| X2 | [`00:B123`](../native-code/x2/x2-service-00b110.md) | `00:B123` | `003123` | 16/16 | 3 | — | Dynamic tile queue, budget stalls and the post-transfer palette call |
| X3 | [`00:B5CC`](../native-code/x3/x3-event-09.md) | `00:B5CC` | `0035CC` | 8/8 | 2 | — | Buffalo BG3 transfer and re-entry timing |

## X2 reward selection, capsule effect and projectile impact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:BDB4`](../native-code/x2/x2-shared-07bdb4.md) | `07:BDB4` | `03BDB4` | 8/8 | 1 | — | Crystal Snail facing at the end of the opening animation |
| X2 | [`08:CD4D`](../native-code/x2/x2-shared-08cd4d.md) | `08:CD4D` | `044D4D` | 8/8 | 2 | — | Pararoid R5 contact-only terrain entry and stationary bypass |
| X2 | [`08:DBDF`](../native-code/x2/x2-shared-08dbdf.md) | `08:DBDF` | `045BDF` | 16/8 | 2 | — | Camera lower-bound damage and the shared hurt entry |
| X2 | [`08:DCB1`](../native-code/x2/x2-shared-08dcb1.md) | `08:DCB1` | `045CB1` | 8/8 | 1 | — | Door action override, save slot and competing release requests |
| X2 | [`08:DCCC`](../native-code/x2/x2-shared-08dcb1.md) | `08:DCCC` | `045CCC` | 8/8 | 2 | — | Door action override, save slot and competing release requests |
| X2 | [`08:A735`](../native-code/x2/x2-shared-08dcb1.md) | `08:A735` | `042735` | 8/8 | 1 | — | Door action override, save slot and competing release requests |
| X2 | [`08:DD15`](../native-code/x2/x2-shared-08dd15.md) | `08:DD15` | `045D15` | 8/8 | 1 | — | Capsule celebration request, action $38 and crystal allocation |
| X2 | [`08:B613`](../native-code/x2/x2-shared-08dd15.md) | `08:B613` | `043613` | 8/8 | 3 | — | Capsule celebration request, action $38 and crystal allocation |
| X2 | [`08:BFD0`](../native-code/x2/x2-shared-08dd15.md) | `08:BFD0` | `043FD0` | 8/8 | 2 | — | Capsule celebration request, action $38 and crystal allocation |
| X2 | [`08:E07F`](../native-code/x2/x2-shared-08e07f.md) | `08:E07F` | `04607F` | 8/8 | 1 | — | Sub-tank constructor at drop index six with zero weight |
| X2 | [`08:E191`](../native-code/x2/x2-shared-08e191.md) | `08:E191` | `046191` | 8/16 | 3 | — | Weapon contact point, independent overlap fallbacks and signed offsets |

## X1 initial camera scan, menu input and reveal hit processing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:90C3`](../native-code/x1/x1-shared-8090c3.md) | `80:90C3` | `0010C3` | 8/8 | 2 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:90DB`](../native-code/x1/x1-shared-8090c3.md) | `80:90DB` | `0010DB` | 8/8 | 1 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:91DC`](../native-code/x1/x1-shared-8092a2.md) | `80:91DC` | `0011DC` | 8/8 | 1 | — | Three-choice title menu, idle expiry and confirmation wait |
| X1 | [`80:92A2`](../native-code/x1/x1-shared-8092a2.md) | `80:92A2` | `0012A2` | 8/8 | 3 | — | Three-choice title menu, idle expiry and confirmation wait |
| X1 | [`80:9344`](../native-code/x1/x1-shared-8092a2.md) | `80:9344` | `001344` | 8/8 | 1 | — | Three-choice title menu, idle expiry and confirmation wait |
| X1 | [`80:9DE6`](../native-code/x1/x1-shared-809e36.md) | `80:9DE6` | `001DE6` | 8/8 | 1 | — | Checkpoint loader, paired task gates and stage resource publication |
| X1 | [`80:9E36`](../native-code/x1/x1-shared-809e36.md) | `80:9E36` | `001E36` | 8/8 | 2 | — | Checkpoint loader, paired task gates and stage resource publication |
| X1 | [`80:9E62`](../native-code/x1/x1-shared-809e36.md) | `80:9E62` | `001E62` | 8/8 | 2 | — | Checkpoint loader, paired task gates and stage resource publication |
| X1 | [`80:EF64`](../native-code/x1/x1-shared-80ef64.md) | `80:EF64` | `006F64` | 8/8 | 1 | — | Password screen cursor, competing input edges and shared transfer order |
| X1 | [`80:F025`](../native-code/x1/x1-shared-80ef64.md) | `80:F025` | `007025` | 8/8 | 1 | — | Password screen cursor, competing input edges and shared transfer order |
| X1 | [`88:870E`](../native-code/x1/x1-shared-88877b.md) | `88:870E` | `04070E` | 8/8 | 3 | — | Sting Chameleon hit, recoil selection and contact cadence |
| X1 | [`88:877B`](../native-code/x1/x1-shared-88877b.md) | `88:877B` | `04077B` | 8/8 | 3 | — | Sting Chameleon hit, recoil selection and contact cadence |

## Background staging list readers and branch-dependent DMA sources

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:B301`](../native-code/x1/x1-shared-80b301.md) | `80:B301` | `003301` | 8/8 | 2 | — | Stage transfer lists, worker completion and VRAM queue publication |
| X1 | [`80:B3A3`](../native-code/x1/x1-shared-80b301.md) | `80:B3A3` | `0033A3` | 8/8 | 2 | — | Stage transfer lists, worker completion and VRAM queue publication |
| X2 | [`00:AFB6`](../native-code/x2/x2-boot-scheduler.md) | `00:AFB6` | `002FB6` | 8/8 | 3 | — | Reset, interrupt relocation and task startup |
| X2 | [`00:B058`](../native-code/x2/x2-service-00b058.md) | `00:B058` | `003058` | 8/8 | 3 | — | Deferred staging wrapper, selector lifetime and accumulated transfer offset |
| X3 | [`00:B47A`](../native-code/x3/x3-shared-00a52b.md) | `00:B47A` | `00347A` | 8/8 | 2 | — | Scene handoff, working memory reset and task suspension |
| X3 | [`00:B51C`](../native-code/x3/x3-event-11.md) | `00:B51C` | `00351C` | 8/8 | 3 | — | Two player-X thresholds schedule one transfer |
| X2 | [`00:AFDE`](../native-code/x2/x2-service-00afde.md) | `00:AFDE` | `002FDE` | 16/8 | 2 | — | Immediate staging list continuation and repeated source offsets |
| X2 | [`00:B03B`](../native-code/x2/x2-service-00b058.md) | `00:B03B` | `00303B` | 8/8 | 1 | — | Deferred staging wrapper, selector lifetime and accumulated transfer offset |
| X2 | [`00:B03F`](../native-code/x2/x2-service-00b058.md) | `00:B03F` | `00303F` | 8/8 | 1 | — | Deferred staging wrapper, selector lifetime and accumulated transfer offset |

## X1 bank 80 returns, cutscene skip and demo playback

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:8556`](../native-code/x1/x1-shared-808556.md) | `80:8556` | `000556` | 8/8 | 3 | — | Startup status gates, retained settings and the skip branch with a saved index |
| X1 | [`80:85D7`](../native-code/x1/x1-shared-808556.md) | `80:85D7` | `0005D7` | 8/8 | 3 | — | Startup status gates, retained settings and the skip branch with a saved index |
| X1 | [`80:8602`](../native-code/x1/x1-shared-808556.md) | `80:8602` | `000602` | 8/8 | 1 | — | Startup status gates, retained settings and the skip branch with a saved index |
| X1 | [`80:8607`](../native-code/x1/x1-shared-808556.md) | `80:8607` | `000607` | 8/8 | 3 | — | Startup status gates, retained settings and the skip branch with a saved index |
| X1 | [`80:861B`](../native-code/x1/x1-shared-808556.md) | `80:861B` | `00061B` | 8/8 | 3 | — | Startup status gates, retained settings and the skip branch with a saved index |
| X1 | [`80:9126`](../native-code/x1/x1-shared-809126.md) | `80:9126` | `001126` | 8/8 | 3 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:9148`](../native-code/x1/x1-shared-809126.md) | `80:9148` | `001148` | 8/8 | 3 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:DA31`](../native-code/x1/x1-shared-80da31.md) | `80:DA31` | `005A31` | 8/16 | 3 | — | Boss gauge reservation, dirty health and five display phases |
| X1 | [`80:E2F4`](../native-code/x1/x1-shared-80e2f4.md) | `80:E2F4` | `0062F4` | 8/8 | 1 | — | Candidate input recorder, absolute output bank and 63-visit split |
| X1 | [`80:E3DF`](../native-code/x1/x1-shared-80e3df.md) | `80:E3DF` | `0063DF` | 8/8 | 2 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E709`](../native-code/x1/x1-shared-80e709.md) | `80:E709` | `006709` | 8/8 | 4 | — | Text attributes and the optional next-cell write |
| X1 | [`80:E7E4`](../native-code/x1/x1-shared-80e709.md) | `80:E7E4` | `0067E4` | 8/8 | 2 | — | Text attributes and the optional next-cell write |
| X1 | [`80:FB33`](../native-code/x1/x1-shared-80fb33.md) | `80:FB33` | `007B33` | 8/8 | 2 | — | Actor $48 short return after a long call in either accumulator width |
| X1 | [`80:9004`](../native-code/x1/x1-shared-80e3df.md) | `80:9004` | `001004` | 8/8 | 2 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:9074`](../native-code/x1/x1-shared-80e3df.md) | `80:9074` | `001074` | 8/8 | 5 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E2D2`](../native-code/x1/x1-shared-80e3df.md) | `80:E2D2` | `0062D2` | 8/8 | 6 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E3BE`](../native-code/x1/x1-shared-80e3df.md) | `80:E3BE` | `0063BE` | 8/8 | 6 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E3D7`](../native-code/x1/x1-shared-80e3df.md) | `80:E3D7` | `0063D7` | 8/8 | 2 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E44E`](../native-code/x1/x1-shared-80e3df.md) | `80:E44E` | `00644E` | 8/8 | 6 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E4C5`](../native-code/x1/x1-shared-80e3df.md) | `80:E4C5` | `0064C5` | 8/8 | 3 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E515`](../native-code/x1/x1-shared-80e3df.md) | `80:E515` | `006515` | 8/8 | 2 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E34D`](../native-code/x1/x1-shared-80e2f4.md) | `80:E34D` | `00634D` | 8/8 | 1 | — | Candidate input recorder, absolute output bank and 63-visit split |
| X1 | [`80:E4D7`](../native-code/x1/x1-shared-80e2f4.md) | `80:E4D7` | `0064D7` | 8/8 | 1 | — | Candidate input recorder, absolute output bank and 63-visit split |
| X1 | [`80:A8B7`](../native-code/x1/x1-shared-80e709.md) | `80:A8B7` | `0028B7` | 8/8 | 1 | — | Text attributes and the optional next-cell write |
| X1 | [`80:DA24`](../native-code/x1/x1-shared-80da31.md) | `80:DA24` | `005A24` | 8/16 | 6 | — | Boss gauge reservation, dirty health and five display phases |

## X3 HUD map, collision returns and special weapon dispatch

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:A554`](../native-code/x3/x3-shared-03a554.md) | `03:A554` | `01A554` | 8/8 | 3 | — | Ride Armor recoil snapshots, integration and grounded effects |
| X3 | [`03:A71B`](../native-code/x3/x3-shared-03a554.md) | `03:A71B` | `01A71B` | 8/8 | 2 | — | Ride Armor recoil snapshots, integration and grounded effects |
| X3 | [`03:A5EC`](../native-code/x3/x3-shared-03a5ec.md) | `03:A5EC` | `01A5EC` | 8/8 | 3 | — | Ride Armor camera retention before the action pass |
| X3 | [`03:A74D`](../native-code/x3/x3-shared-03a74d.md) | `03:A74D` | `01A74D` | 8/8 | 3 | — | Kangaroo charge advances before the water and action checks |
| X3 | [`03:A7B2`](../native-code/x3/x3-shared-03a7bf.md) | `03:A7B2` | `01A7B2` | 8/8 | 2 | — | Ride Armor water sample, persistent flood timer and gravity byte |
| X3 | [`03:A7BF`](../native-code/x3/x3-shared-03a7bf.md) | `03:A7BF` | `01A7BF` | 8/8 | 4 | — | Ride Armor water sample, persistent flood timer and gravity byte |
| X3 | [`03:A7D9`](../native-code/x3/x3-shared-03a7bf.md) | `03:A7D9` | `01A7D9` | 8/8 | 2 | — | Ride Armor water sample, persistent flood timer and gravity byte |
| X3 | [`03:BA9D`](../native-code/x3/x3-shared-03ba9d.md) | `03:BA9D` | `01BA9D` | 8/8 | 1 | — | Alternate saber owner palette pair before refresh key reset |
| X3 | [`03:BB75`](../native-code/x3/x3-shared-03bb75.md) | `03:BB75` | `01BB75` | 8/8 | 1 | — | Intro fixed scene assembly switch and first pending image |
| X3 | [`03:BB84`](../native-code/x3/x3-shared-04dcc5.md) | `03:BB84` | `01BB84` | 8/8 | 2 | — | Weapon transfer lists on menu return and the fortress pilot handoff |
| X3 | [`03:CFD9`](../native-code/x3/x3-shared-03cfd9.md) | `03:CFD9` | `01CFD9` | 8/8 | 1 | — | Blizzard Buffalo entry prepares two disabled window channels |
| X3 | [`03:DAE7`](../native-code/x3/x3-shared-03dae7.md) | `03:DAE7` | `01DAE7` | 8/8 | 1 | — | Ride Armor selector register setup, active table and 52-visit reveal |
| X3 | [`03:DB3D`](../native-code/x3/x3-shared-03dae7.md) | `03:DB3D` | `01DB3D` | 8/8 | 1 | — | Ride Armor selector register setup, active table and 52-visit reveal |
| X3 | [`04:8E49`](../native-code/x3/x3-shared-048e49.md) | `04:8E49` | `020E49` | 8/8 | 1 | — | Scene character palette versus pause cursor preview |
| X3 | [`04:8E9F`](../native-code/x3/x3-shared-048e9f.md) | `04:8E9F` | `020E9F` | 8/8 | 3 | — | Helmet map action $78, nineteen phase offsets and palette timing |
| X3 | [`04:9036`](../native-code/x3/x3-shared-049036.md) | `04:9036` | `021036` | 8/8 | 4 | — | Helmet map marker coordinates, ownership masks and linked effects |
| X3 | [`04:909A`](../native-code/x3/x3-shared-049036.md) | `04:909A` | `02109A` | 8/16 | 3 | — | Helmet map marker coordinates, ownership masks and linked effects |
| X3 | [`04:90E5`](../native-code/x3/x3-shared-049036.md) | `04:90E5` | `0210E5` | 8/16 | 4 | — | Helmet map marker coordinates, ownership masks and linked effects |
| X3 | [`04:9133`](../native-code/x3/x3-shared-048e9f.md) | `04:9133` | `021133` | 8/8 | 2 | — | Helmet map action $78, nineteen phase offsets and palette timing |
| X3 | [`04:919B`](../native-code/x3/x3-shared-048e9f.md) | `04:919B` | `02119B` | 8/8 | 1 | — | Helmet map action $78, nineteen phase offsets and palette timing |
| X3 | [`04:A79A`](../native-code/x3/x3-shared-04a93f.md) | `04:A79A` | `02279A` | 8/8 | 1 | — | On-foot ground dash eligibility, wall buffer and competing inputs |
| X3 | [`04:A7D0`](../native-code/x3/x3-shared-04b7c5.md) | `04:A7D0` | `0227D0` | 8/8 | 4 | — | Charged Tornado Fang admission, failed reservation and pose recovery |
| X3 | [`04:A805`](../native-code/x3/x3-shared-04a81c.md) | `04:A805` | `022805` | 8/8 | 1 | — | Helmet map admission from checkpoint recovery and the stage-seven callback |
| X3 | [`04:A81C`](../native-code/x3/x3-shared-04a81c.md) | `04:A81C` | `02281C` | 8/8 | 3 | — | Helmet map admission from checkpoint recovery and the stage-seven callback |
| X3 | [`04:A93F`](../native-code/x3/x3-shared-04a93f.md) | `04:A93F` | `02293F` | 8/8 | 2 | — | On-foot ground dash eligibility, wall buffer and competing inputs |
| X3 | [`04:AFBF`](../native-code/x3/x3-shared-04afbf.md) | `04:AFBF` | `022FBF` | 8/8 | 4 | — | Shoulder eligibility, post-selection updates and the pause cleanup bridge |
| X3 | [`04:B097`](../native-code/x3/x3-shared-04afbf.md) | `04:B097` | `023097` | 8/8 | 1 | — | Shoulder eligibility, post-selection updates and the pause cleanup bridge |
| X3 | [`04:B104`](../native-code/x3/x3-shared-04b104.md) | `04:B104` | `023104` | 8/8 | 1 | — | Quarter-health selector bias and the idle recovery latch |
| X3 | [`04:B162`](../native-code/x3/x3-shared-04b162.md) | `04:B162` | `023162` | 8/8 | 2 | — | Player gravity latch and post-movement wall dust use the same water comparison |
| X3 | [`04:B209`](../native-code/x3/x3-shared-04b209.md) | `04:B209` | `023209` | 8/8 | 1 | — | Player terrain $30 entry and $31 edges share the small effect pool |
| X3 | [`04:B264`](../native-code/x3/x3-shared-04b209.md) | `04:B264` | `023264` | 8/8 | 3 | — | Player terrain $30 entry and $31 edges share the small effect pool |
| X3 | [`04:B3C4`](../native-code/x3/x3-shared-04b162.md) | `04:B3C4` | `0233C4` | 8/8 | 2 | — | Player gravity latch and post-movement wall dust use the same water comparison |
| X3 | [`04:B4BC`](../native-code/x3/x3-shared-04b4bc.md) | `04:B4BC` | `0234BC` | 8/8 | 1 | — | Whole-palette brightening from the scene countdown and lethal action |
| X3 | [`04:B4C0`](../native-code/x3/x3-shared-04b4bc.md) | `04:B4C0` | `0234C0` | 8/8 | 2 | — | Whole-palette brightening from the scene countdown and lethal action |
| X3 | [`04:B66B`](../native-code/x3/x3-shared-04b66b.md) | `04:B66B` | `02366B` | 8/8 | 2 | — | Isolated effect $10/$11 constructor and eight-dispatch lifetime |
| X3 | [`04:B6C3`](../native-code/x3/x3-shared-048e49.md) | `04:B6C3` | `0236C3` | 8/8 | 1 | — | Scene character palette versus pause cursor preview |
| X3 | [`04:B7C5`](../native-code/x3/x3-shared-04b7c5.md) | `04:B7C5` | `0237C5` | 8/8 | 5 | — | Charged Tornado Fang admission, failed reservation and pose recovery |
| X3 | [`04:DBC6`](../native-code/x3/x3-shared-04dbc6.md) | `04:DBC6` | `025BC6` | 8/8 | 2 | — | Anchored Gravity Beetle field and the player Y displacement |
| X3 | [`04:DBD9`](../native-code/x3/x3-shared-04dbc6.md) | `04:DBD9` | `025BD9` | 8/8 | 1 | — | Anchored Gravity Beetle field and the player Y displacement |
| X3 | [`04:DC40`](../native-code/x3/x3-shared-04a81c.md) | `04:DC40` | `025C40` | 8/8 | 4 | — | Helmet map admission from checkpoint recovery and the stage-seven callback |
| X3 | [`04:DCAB`](../native-code/x3/x3-shared-048e9f.md) | `04:DCAB` | `025CAB` | 8/8 | 1 | — | Helmet map action $78, nineteen phase offsets and palette timing |
| X3 | [`04:DCC5`](../native-code/x3/x3-shared-04dcc5.md) | `04:DCC5` | `025CC5` | 8/8 | 1 | — | Weapon transfer lists on menu return and the fortress pilot handoff |
| X3 | [`04:DCD4`](../native-code/x3/x3-shared-04dcc5.md) | `04:DCD4` | `025CD4` | 8/8 | 2 | — | Weapon transfer lists on menu return and the fortress pilot handoff |
| X3 | [`04:DCE1`](../native-code/x3/x3-shared-04dcc5.md) | `04:DCE1` | `025CE1` | 8/8 | 2 | — | Weapon transfer lists on menu return and the fortress pilot handoff |
| X3 | [`13:C5BD`](../native-code/x3/x3-shared-04a81c.md) | `13:C5BD` | `09C5BD` | 8/8 | 1 | — | Helmet map admission from checkpoint recovery and the stage-seven callback |
| X3 | [`13:C5DB`](../native-code/x3/x3-shared-04a81c.md) | `13:C5DB` | `09C5DB` | 8/8 | 1 | — | Helmet map admission from checkpoint recovery and the stage-seven callback |

## X2 late bank tails, lookups and object state returns

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:A409`](../native-code/x2/x2-shared-00a409.md) | `00:A409` | `002409` | 8/8 | 1 | — | Stage 03/5 fixed-color sweep and paired actor requests |
| X2 | [`15:F95A`](../native-code/x2/x2-shared-15f95a.md) | `15:F95A` | `0AF95A` | 8/8 | 4 | — | Stage 03/5 HDMA producers and the nine-byte overlap with the command ring |
| X2 | [`15:F979`](../native-code/x2/x2-shared-15f95a.md) | `15:F979` | `0AF979` | 8/8 | 2 | — | Stage 03/5 HDMA producers and the nine-byte overlap with the command ring |
| X2 | [`15:F9A0`](../native-code/x2/x2-shared-15f95a.md) | `15:F9A0` | `0AF9A0` | 8/8 | 4 | — | Stage 03/5 HDMA producers and the nine-byte overlap with the command ring |
| X2 | [`15:F9C7`](../native-code/x2/x2-shared-15f95a.md) | `15:F9C7` | `0AF9C7` | 8/8 | 4 | — | Stage 03/5 HDMA producers and the nine-byte overlap with the command ring |
| X2 | [`15:F9D3`](../native-code/x2/x2-shared-15f9d3.md) | `15:F9D3` | `0AF9D3` | 8/8 | 4 | — | Request and position draws for the auxiliary boss effect |
| X2 | [`15:F9E3`](../native-code/x2/x2-shared-15f9d3.md) | `15:F9E3` | `0AF9E3` | 8/8 | 4 | — | Request and position draws for the auxiliary boss effect |
| X2 | [`2F:F991`](../native-code/x2/x2-shared-2ff991.md) | `2F:F991` | `17F991` | 8/8 | 2 | — | Stage 05/7 role two uses three position requests before one spatial request |
| X2 | [`2F:FDCA`](../native-code/x2/x2-shared-2ff991.md) | `2F:FDCA` | `17FDCA` | 8/8 | 2 | — | Stage 05/7 role two uses three position requests before one spatial request |
| X2 | [`29:AE23`](../native-code/x2/x2-shared-29ae23.md) | `29:AE23` | `14AE23` | 8/8 | 3 | — | Violen pre-volley effect in the forty-slot pool |
| X2 | [`29:AE4B`](../native-code/x2/x2-shared-29ae4b.md) | `29:AE4B` | `14AE4B` | 8/8 | 1 | — | Violen weapon attachment refresh from the linked body |
| X2 | [`29:AE5F`](../native-code/x2/x2-shared-29ae6d.md) | `29:AE5F` | `14AE5F` | 8/8 | 2 | — | Violen receiver row and the rotating stage-nine recipe sequence |
| X2 | [`29:AE6D`](../native-code/x2/x2-shared-29ae6d.md) | `29:AE6D` | `14AE6D` | 8/8 | 3 | — | Violen receiver row and the rotating stage-nine recipe sequence |
| X2 | [`29:B571`](../native-code/x2/x2-shared-29b571.md) | `29:B571` | `14B571` | 8/8 | 3 | — | Capsule portrait allocation, slot order and mouth changes |
| X2 | [`29:C740`](../native-code/x2/x2-shared-29c740.md) | `29:C740` | `14C740` | 8/8 | 4 | — | Zero scene post-action trail and its 24 upward steps |

## X3 title loader, input counts and scene admission

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:89F3`](../native-code/x3/x3-service-0089f3.md) | `00:89F3` | `0009F3` | 16/16 | 2 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8A05`](../native-code/x3/x3-service-0089f3.md) | `00:8A05` | `000A05` | 16/16 | 2 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8A2E`](../native-code/x3/x3-service-0089f3.md) | `00:8A2E` | `000A2E` | 8/8 | 2 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8C1A`](../native-code/x3/x3-service-0089f3.md) | `00:8C1A` | `000C1A` | 8/8 | 1 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8C5B`](../native-code/x3/x3-service-0089f3.md) | `00:8C5B` | `000C5B` | 16/8 | 1 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8D3D`](../native-code/x3/x3-service-0089f3.md) | `00:8D3D` | `000D3D` | 8/8 | 2 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8D5A`](../native-code/x3/x3-service-0089f3.md) | `00:8D5A` | `000D5A` | 8/8 | 2 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8D7C`](../native-code/x3/x3-service-0089f3.md) | `00:8D7C` | `000D7C` | 8/8 | 2 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8D8F`](../native-code/x3/x3-service-0089f3.md) | `00:8D8F` | `000D8F` | 8/8 | 1 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8D97`](../native-code/x3/x3-service-0089f3.md) | `00:8D97` | `000D97` | 8/8 | 2 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8DB7`](../native-code/x3/x3-service-0089f3.md) | `00:8DB7` | `000DB7` | 8/8 | 1 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8DE1`](../native-code/x3/x3-service-0089f3.md) | `00:8DE1` | `000DE1` | 8/8 | 1 | — | Title selector, reader admission and last active visit |
| X3 | [`05:88B2`](../native-code/x3/x3-service-0588b2.md) | `05:88B2` | `0288B2` | 8/8 | 4 | — | Attract input state machine, progress restore and packed button transitions |
| X3 | [`05:8997`](../native-code/x3/x3-service-0588b2.md) | `05:8997` | `028997` | 8/8 | 4 | — | Attract input state machine, progress restore and packed button transitions |
| X3 | [`05:89B0`](../native-code/x3/x3-service-0588b2.md) | `05:89B0` | `0289B0` | 8/8 | 2 | — | Attract input state machine, progress restore and packed button transitions |
| X3 | [`05:8A20`](../native-code/x3/x3-service-0588b2.md) | `05:8A20` | `028A20` | 8/8 | 3 | — | Attract input state machine, progress restore and packed button transitions |
| X3 | [`05:8A2D`](../native-code/x3/x3-service-0588b2.md) | `05:8A2D` | `028A2D` | 8/16 | 3 | — | Attract input state machine, progress restore and packed button transitions |
| X3 | [`05:8A5C`](../native-code/x3/x3-service-0588b2.md) | `05:8A5C` | `028A5C` | 8/16 | 2 | — | Attract input state machine, progress restore and packed button transitions |
| X3 | [`05:8A97`](../native-code/x3/x3-service-0588b2.md) | `05:8A97` | `028A97` | 8/8 | 3 | — | Attract input state machine, progress restore and packed button transitions |
| X3 | [`05:8AE7`](../native-code/x3/x3-service-0588b2.md) | `05:8AE7` | `028AE7` | 8/8 | 2 | — | Attract input state machine, progress restore and packed button transitions |

## X1 READY clock, stage intro and text wait gates

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:9604`](../native-code/x1/x1-shared-809604.md) | `80:9604` | `001604` | 8/8 | 2 | — | First-visit stage introduction, counter-driven holds and converging cameras |
| X1 | [`80:9633`](../native-code/x1/x1-shared-809604.md) | `80:9633` | `001633` | 8/8 | 2 | — | First-visit stage introduction, counter-driven holds and converging cameras |
| X1 | [`80:9A07`](../native-code/x1/x1-shared-809a07.md) | `80:9A07` | `001A07` | 8/8 | 3 | — | Checkpoint handoff, READY lifetime and the separate victory transition |
| X1 | [`80:9D0E`](../native-code/x1/x1-shared-809a07.md) | `80:9D0E` | `001D0E` | 8/8 | 1 | — | Checkpoint handoff, READY lifetime and the separate victory transition |
| X1 | [`80:A676`](../native-code/x1/x1-shared-80a676.md) | `80:A676` | `002676` | 8/8 | 1 | — | Opening scene, two text workers and progress-gated camera changes |
| X1 | [`80:A6BF`](../native-code/x1/x1-shared-80a676.md) | `80:A6BF` | `0026BF` | 8/8 | 1 | — | Opening scene, two text workers and progress-gated camera changes |
| X1 | [`80:A89D`](../native-code/x1/x1-shared-80a676.md) | `80:A89D` | `00289D` | 8/8 | 1 | — | Opening scene, two text workers and progress-gated camera changes |

## X3 Vile countdown, debris fade and escape effects

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:AA37`](../native-code/x3/x3-shared-05aa37.md) | `05:AA37` | `02AA37` | 8/8 | 2 | — | Vile pilot bullet companion and pre-movement rush trail |
| X3 | [`05:AA52`](../native-code/x3/x3-shared-05aa37.md) | `05:AA52` | `02AA52` | 8/8 | 2 | — | Vile pilot bullet companion and pre-movement rush trail |
| X3 | [`05:AAD1`](../native-code/x3/x3-shared-05aad1.md) | `05:AAD1` | `02AAD1` | 8/8 | 1 | — | Vile exit passage orders three bursts and six foreground writes |
| X3 | [`05:B050`](../native-code/x3/x3-shared-05b050.md) | `05:B050` | `02B050` | 8/8 | 2 | — | Vile Mk-II wreck bursts, palette-dependent exit and shield clock |
| X3 | [`05:B075`](../native-code/x3/x3-shared-05b050.md) | `05:B075` | `02B075` | 8/8 | 1 | — | Vile Mk-II wreck bursts, palette-dependent exit and shield clock |
| X3 | [`05:C2A5`](../native-code/x3/x3-shared-05c2a5.md) | `05:C2A5` | `02C2A5` | 8/8 | 4 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C109`](../native-code/x3/x3-shared-05c2a5.md) | `05:C109` | `02C109` | 8/8 | 4 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C138`](../native-code/x3/x3-shared-05c2a5.md) | `05:C138` | `02C138` | 8/8 | 4 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C155`](../native-code/x3/x3-shared-05c2a5.md) | `05:C155` | `02C155` | 8/8 | 3 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C17F`](../native-code/x3/x3-shared-05c2a5.md) | `05:C17F` | `02C17F` | 8/8 | 3 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C199`](../native-code/x3/x3-shared-05c2a5.md) | `05:C199` | `02C199` | 8/8 | 3 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C1F2`](../native-code/x3/x3-shared-05c2a5.md) | `05:C1F2` | `02C1F2` | 8/8 | 2 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C21F`](../native-code/x3/x3-shared-05c2a5.md) | `05:C21F` | `02C21F` | 8/8 | 4 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C247`](../native-code/x3/x3-shared-05c2a5.md) | `05:C247` | `02C247` | 8/8 | 3 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C2B8`](../native-code/x3/x3-shared-05c2a5.md) | `05:C2B8` | `02C2B8` | 8/8 | 2 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C2E8`](../native-code/x3/x3-shared-05c2a5.md) | `05:C2E8` | `02C2E8` | 8/8 | 4 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C30D`](../native-code/x3/x3-shared-05c2a5.md) | `05:C30D` | `02C30D` | 8/8 | 3 | — | Vile fortress deadline, digit scheduling and shared palette target |
| X3 | [`05:C32D`](../native-code/x3/x3-shared-05c2a5.md) | `05:C32D` | `02C32D` | 8/8 | 4 | — | Vile fortress deadline, digit scheduling and shared palette target |

## X2 Sigma Virus damage and late boss velocities

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:D8EB`](../native-code/x2/x2-shared-2ad8eb.md) | `2A:D8EB` | `1558EB` | 8/8 | 2 | — | Two alternating effect regions at Sigma Virus defeat |
| X2 | [`2A:D9DF`](../native-code/x2/x2-shared-2ad9df.md) | `2A:D9DF` | `1559DF` | 8/8 | 4 | — | Long movement bridge for projectile $2C and conversion timing |
| X2 | [`2A:DCB8`](../native-code/x2/x2-shared-2adcb8.md) | `2A:DCB8` | `155CB8` | 8/8 | 3 | — | Sigma Virus hit response, temporary damage row and mosaic clock |
| X2 | [`2A:DCC7`](../native-code/x2/x2-shared-2adcb8.md) | `2A:DCC7` | `155CC7` | 8/8 | 2 | — | Sigma Virus hit response, temporary damage row and mosaic clock |
| X2 | [`2A:DD14`](../native-code/x2/x2-shared-2adcb8.md) | `2A:DD14` | `155D14` | 8/8 | 5 | — | Sigma Virus hit response, temporary damage row and mosaic clock |
| X2 | [`2A:E5E4`](../native-code/x2/x2-shared-2ae5e4.md) | `2A:E5E4` | `1565E4` | 16/8 | 3 | — | Neo Sigma approach limits the stored rightward speed after moving |
| X2 | [`2A:F4F3`](../native-code/x2/x2-shared-2af4f3.md) | `2A:F4F3` | `1574F3` | 8/8 | 5 | — | Opening actor $43 periodic children and the linked phase-six request |
| X2 | [`2A:F514`](../native-code/x2/x2-shared-2af4f3.md) | `2A:F514` | `157514` | 8/8 | 5 | — | Opening actor $43 periodic children and the linked phase-six request |

## X1 player exits and strict wall dash reservation

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:8167`](../native-code/x1/x1-shared-818167.md) | `81:8167` | `008167` | 8/8 | 1 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`81:8185`](../native-code/x1/x1-shared-818167.md) | `81:8185` | `008185` | 8/8 | 2 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`81:81D4`](../native-code/x1/x1-shared-8181d4.md) | `81:81D4` | `0081D4` | 8/8 | 1 | — | Player initialization, checkpoint reselection and initial request fields |
| X1 | [`81:8220`](../native-code/x1/x1-shared-8181d4.md) | `81:8220` | `008220` | 16/8 | 1 | — | Player initialization, checkpoint reselection and initial request fields |
| X1 | [`81:8239`](../native-code/x1/x1-shared-8181d4.md) | `81:8239` | `008239` | 8/8 | 1 | — | Player initialization, checkpoint reselection and initial request fields |
| X1 | [`81:83C4`](../native-code/x1/x1-shared-8183c4.md) | `81:83C4` | `0083C4` | 8/8 | 2 | — | Jump requests from pre-walk, full walk and a four-column contact |
| X1 | [`81:8438`](../native-code/x1/x1-shared-8183c4.md) | `81:8438` | `008438` | 8/8 | 2 | — | Jump requests from pre-walk, full walk and a four-column contact |
| X1 | [`81:85AD`](../native-code/x1/x1-shared-8183c4.md) | `81:85AD` | `0085AD` | 8/8 | 1 | — | Jump requests from pre-walk, full walk and a four-column contact |
| X1 | [`81:9602`](../native-code/x1/x1-shared-8183c4.md) | `81:9602` | `009602` | 16/8 | 2 | — | Jump requests from pre-walk, full walk and a four-column contact |
| X1 | [`81:873C`](../native-code/x1/x1-shared-81873c.md) | `81:873C` | `00873C` | 8/8 | 7 | — | Wall-kick preparation, ten-update Dash reservation and release |
| X1 | [`81:87FC`](../native-code/x1/x1-shared-81873c.md) | `81:87FC` | `0087FC` | 8/8 | 7 | — | Wall-kick preparation, ten-update Dash reservation and release |

## X2 startup returns, diagnostic dispatch and cartridge accounting

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:81DF`](../native-code/x2/x2-shared-0081df.md) | `00:81DF` | `0001DF` | 8/8 | 1 | — | Startup region test and the two reads of the cold-start marker |
| X2 | [`00:81FE`](../native-code/x2/x2-shared-0081df.md) | `00:81FE` | `0001FE` | 8/8 | 2 | — | Startup region test and the two reads of the cold-start marker |
| X2 | [`00:8224`](../native-code/x2/x2-shared-0081df.md) | `00:8224` | `000224` | 8/8 | 2 | — | Startup region test and the two reads of the cold-start marker |
| X2 | [`00:8246`](../native-code/x2/x2-shared-0081df.md) | `00:8246` | `000246` | 8/8 | 2 | — | Startup region test and the two reads of the cold-start marker |
| X2 | [`00:82B4`](../native-code/x2/x2-shared-0082b4.md) | `00:82B4` | `0002B4` | 8/8 | 1 | — | Header-dependent delay and three holds around the startup input polls |
| X2 | [`00:82B9`](../native-code/x2/x2-shared-0082b4.md) | `00:82B9` | `0002B9` | 8/8 | 1 | — | Header-dependent delay and three holds around the startup input polls |
| X2 | [`00:82CD`](../native-code/x2/x2-shared-0082b4.md) | `00:82CD` | `0002CD` | 8/8 | 2 | — | Header-dependent delay and three holds around the startup input polls |
| X2 | [`00:82F4`](../native-code/x2/x2-shared-0082b4.md) | `00:82F4` | `0002F4` | 8/8 | 1 | — | Header-dependent delay and three holds around the startup input polls |
| X2 | [`00:8326`](../native-code/x2/x2-shared-0082b4.md) | `00:8326` | `000326` | 8/8 | 1 | — | Header-dependent delay and three holds around the startup input polls |
| X2 | [`00:CE5B`](../native-code/x2/x2-shared-13f800.md) | `00:CE5B` | `004E5B` | 8/8 | 2 | — | Boot Cx4 diagnostic, second-controller selector and completion gate |
| X2 | [`13:F800`](../native-code/x2/x2-shared-13f800.md) | `13:F800` | `09F800` | 8/8 | 2 | — | Boot Cx4 diagnostic, second-controller selector and completion gate |
| X2 | [`13:F84E`](../native-code/x2/x2-shared-13f800.md) | `13:F84E` | `09F84E` | 8/8 | 2 | — | Boot Cx4 diagnostic, second-controller selector and completion gate |
| X2 | [`13:F86E`](../native-code/x2/x2-shared-13f800.md) | `13:F86E` | `09F86E` | 8/8 | 3 | — | Boot Cx4 diagnostic, second-controller selector and completion gate |
| X2 | [`13:F887`](../native-code/x2/x2-shared-13f800.md) | `13:F887` | `09F887` | 8/8 | 4 | — | Boot Cx4 diagnostic, second-controller selector and completion gate |
| X2 | [`13:F89B`](../native-code/x2/x2-shared-13f800.md) | `13:F89B` | `09F89B` | 8/8 | 2 | — | Boot Cx4 diagnostic, second-controller selector and completion gate |
| X2 | [`13:F8B7`](../native-code/x2/x2-shared-13f8b7.md) | `13:F8B7` | `09F8B7` | 8/8 | 1 | — | Cx4 register readback, triplet pattern and descending RAM checks |
| X2 | [`13:F8E9`](../native-code/x2/x2-shared-13f8b7.md) | `13:F8E9` | `09F8E9` | 8/8 | 1 | — | Cx4 register readback, triplet pattern and descending RAM checks |
| X2 | [`13:F92F`](../native-code/x2/x2-shared-13f8b7.md) | `13:F92F` | `09F92F` | 8/8 | 1 | — | Cx4 register readback, triplet pattern and descending RAM checks |
| X2 | [`13:F96E`](../native-code/x2/x2-shared-13f96e.md) | `13:F96E` | `09F96E` | 8/8 | 1 | — | Detailed check three and the mirrored internal ROM sum |
| X2 | [`13:FAE0`](../native-code/x2/x2-shared-13f96e.md) | `13:FAE0` | `09FAE0` | 8/8 | 1 | — | Detailed check three and the mirrored internal ROM sum |
| X2 | [`13:FBAD`](../native-code/x2/x2-shared-13f96e.md) | `13:FBAD` | `09FBAD` | 8/8 | 1 | — | Detailed check three and the mirrored internal ROM sum |
| X2 | [`13:F985`](../native-code/x2/x2-shared-13f985.md) | `13:F985` | `09F985` | 8/8 | 1 | — | Detailed checks four and five, command stepping and signed squares |
| X2 | [`13:FB6D`](../native-code/x2/x2-shared-13f985.md) | `13:FB6D` | `09FB6D` | 8/8 | 1 | — | Detailed checks four and five, command stepping and signed squares |
| X2 | [`13:F99C`](../native-code/x2/x2-shared-13f985.md) | `13:F99C` | `09F99C` | 8/8 | 1 | — | Detailed checks four and five, command stepping and signed squares |
| X2 | [`13:F9EF`](../native-code/x2/x2-shared-13f9ef.md) | `13:F9EF` | `09F9EF` | 8/8 | 1 | — | Shared Cx4 checks six and seven, full-span comparison and signature |
| X2 | [`13:FA1F`](../native-code/x2/x2-shared-13f9ef.md) | `13:FA1F` | `09FA1F` | 8/8 | 1 | — | Shared Cx4 checks six and seven, full-span comparison and signature |
| X2 | [`13:FA57`](../native-code/x2/x2-shared-13fa57.md) | `13:FA57` | `09FA57` | 8/8 | 8 | — | Cx4 check labels, status records and NMI gates |
| X2 | [`13:FA6F`](../native-code/x2/x2-shared-13fa57.md) | `13:FA6F` | `09FA6F` | 8/8 | 8 | — | Cx4 check labels, status records and NMI gates |
| X2 | [`13:FA8F`](../native-code/x2/x2-shared-13fa57.md) | `13:FA8F` | `09FA8F` | 8/8 | 7 | — | Cx4 check labels, status records and NMI gates |
| X2 | [`13:FACE`](../native-code/x2/x2-shared-13fa57.md) | `13:FACE` | `09FACE` | 8/8 | 8 | — | Cx4 check labels, status records and NMI gates |
| X2 | [`13:FAD7`](../native-code/x2/x2-shared-13fa57.md) | `13:FAD7` | `09FAD7` | 8/8 | 8 | — | Cx4 check labels, status records and NMI gates |

## X2 title returns, READY and prologue transfer counts

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:8B58`](../native-code/x2/x2-shared-008bb0.md) | `00:8B58` | `000B58` | 8/8 | 1 | — | First opening screen, Start gate and register handoff |
| X2 | [`00:8BB0`](../native-code/x2/x2-shared-008bb0.md) | `00:8BB0` | `000BB0` | 8/8 | 1 | — | First opening screen, Start gate and register handoff |
| X2 | [`08:E475`](../native-code/x2/x2-shared-008bb0.md) | `08:E475` | `046475` | 8/8 | 1 | — | First opening screen, Start gate and register handoff |
| X2 | [`07:82C3`](../native-code/x2/x2-shared-0782c3.md) | `07:82C3` | `0382C3` | 8/8 | 2 | — | Patterned VRAM rows and the 2848-word zero tail |
| X2 | [`07:82C7`](../native-code/x2/x2-shared-0782c3.md) | `07:82C7` | `0382C7` | 8/8 | 2 | — | Patterned VRAM rows and the 2848-word zero tail |
| X2 | [`07:8305`](../native-code/x2/x2-shared-0782c3.md) | `07:8305` | `038305` | 8/8 | 1 | — | Patterned VRAM rows and the 2848-word zero tail |
| X2 | [`00:9248`](../native-code/x2/x2-shared-009248.md) | `00:9248` | `001248` | 8/8 | 1 | — | Opening palette sequence, queue rewind and paired VRAM writes |
| X2 | [`00:9251`](../native-code/x2/x2-shared-009248.md) | `00:9251` | `001251` | 8/8 | 1 | — | Opening palette sequence, queue rewind and paired VRAM writes |
| X2 | [`00:9255`](../native-code/x2/x2-shared-009248.md) | `00:9255` | `001255` | 8/8 | 1 | — | Opening palette sequence, queue rewind and paired VRAM writes |
| X2 | [`00:9266`](../native-code/x2/x2-shared-009248.md) | `00:9266` | `001266` | 8/8 | 2 | — | Opening palette sequence, queue rewind and paired VRAM writes |
| X2 | [`00:9274`](../native-code/x2/x2-shared-009248.md) | `00:9274` | `001274` | 8/8 | 2 | — | Opening palette sequence, queue rewind and paired VRAM writes |
| X2 | [`00:9275`](../native-code/x2/x2-shared-009248.md) | `00:9275` | `001275` | 8/8 | 2 | — | Opening palette sequence, queue rewind and paired VRAM writes |
| X2 | [`00:92BB`](../native-code/x2/x2-shared-009248.md) | `00:92BB` | `0012BB` | 8/16 | 2 | — | Opening palette sequence, queue rewind and paired VRAM writes |
| X2 | [`00:8E68`](../native-code/x2/x2-shared-008e68.md) | `00:8E68` | `000E68` | 8/8 | 2 | — | Demo load order, initial seed and ninth camera sample |
| X2 | [`00:8E86`](../native-code/x2/x2-shared-008e68.md) | `00:8E86` | `000E86` | 8/8 | 2 | — | Demo load order, initial seed and ninth camera sample |
| X2 | [`00:8EE8`](../native-code/x2/x2-shared-008e68.md) | `00:8EE8` | `000EE8` | 8/8 | 2 | — | Demo load order, initial seed and ninth camera sample |
| X2 | [`00:8EF9`](../native-code/x2/x2-shared-008ef9.md) | `00:8EF9` | `000EF9` | 8/8 | 3 | — | Playback READY slot, suppression and phase release on visit 164 |
| X2 | [`00:8F56`](../native-code/x2/x2-shared-008ef9.md) | `00:8F56` | `000F56` | 8/8 | 3 | — | Playback READY slot, suppression and phase release on visit 164 |
| X2 | [`00:8FEE`](../native-code/x2/x2-shared-008fee.md) | `00:8FEE` | `000FEE` | 8/8 | 2 | — | Playback pause sign branch and post-restoration ramp |
| X2 | [`00:9003`](../native-code/x2/x2-shared-008fee.md) | `00:9003` | `001003` | 8/8 | 1 | — | Playback pause sign branch and post-restoration ramp |
| X2 | [`00:9012`](../native-code/x2/x2-shared-008fee.md) | `00:9012` | `001012` | 8/8 | 1 | — | Playback pause sign branch and post-restoration ramp |

## X3 prologue transfer, object draw and channel return widths

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`07:829B`](../native-code/x3/x3-shared-07829b.md) | `07:829B` | `03829B` | 8/8 | 2 | — | CX4 opening request carries 36 triplets and 54 endpoint pairs |
| X3 | [`07:82DA`](../native-code/x3/x3-shared-07829b.md) | `07:82DA` | `0382DA` | 8/8 | 2 | — | CX4 opening request carries 36 triplets and 54 endpoint pairs |
| X3 | [`07:8321`](../native-code/x3/x3-shared-078321.md) | `07:8321` | `038321` | 8/8 | 1 | — | Opening VRAM writes and the recurring WRAM fill |
| X3 | [`07:8325`](../native-code/x3/x3-shared-078321.md) | `07:8325` | `038325` | 8/8 | 2 | — | Opening VRAM writes and the recurring WRAM fill |
| X3 | [`07:8363`](../native-code/x3/x3-shared-078321.md) | `07:8363` | `038363` | 8/8 | 1 | — | Opening VRAM writes and the recurring WRAM fill |
| X3 | [`07:8367`](../native-code/x3/x3-shared-078321.md) | `07:8367` | `038367` | 8/8 | 3 | — | Opening VRAM writes and the recurring WRAM fill |
| X3 | [`07:839E`](../native-code/x3/x3-shared-07839e.md) | `07:839E` | `03839E` | 8/8 | 2 | — | CPU opening line consumer, coordinate steps and the zero-key cache |
| X3 | [`07:846C`](../native-code/x3/x3-shared-07839e.md) | `07:846C` | `03846C` | 8/8 | 2 | — | CPU opening line consumer, coordinate steps and the zero-key cache |
| X3 | [`07:A22D`](../native-code/x3/x3-shared-07a22d.md) | `07:A22D` | `03A22D` | 8/8 | 2 | — | Carry Arm carrier and attachment retire with different effect orders |
| X3 | [`07:A254`](../native-code/x3/x3-shared-07a22d.md) | `07:A254` | `03A254` | 8/16 | 2 | — | Carry Arm carrier and attachment retire with different effect orders |
| X3 | [`07:A275`](../native-code/x3/x3-shared-07a22d.md) | `07:A275` | `03A275` | 8/8 | 2 | — | Carry Arm carrier and attachment retire with different effect orders |
| X3 | [`07:AFBA`](../native-code/x3/x3-shared-07afba.md) | `07:AFBA` | `03AFBA` | 8/8 | 2 | — | Wall Cancer drop roll, centered effect and four orientation draws |
| X3 | [`07:AFE1`](../native-code/x3/x3-shared-07afba.md) | `07:AFE1` | `03AFE1` | 8/8 | 2 | — | Wall Cancer drop roll, centered effect and four orientation draws |
| X3 | [`07:B2EE`](../native-code/x3/x3-shared-07b2ee.md) | `07:B2EE` | `03B2EE` | 8/8 | 1 | — | Carry Arm dual HDMA setup, two vertical references and a moving window |
| X3 | [`07:B325`](../native-code/x3/x3-shared-07b2ee.md) | `07:B325` | `03B325` | 16/8 | 2 | — | Carry Arm dual HDMA setup, two vertical references and a moving window |
| X3 | [`07:BAAA`](../native-code/x3/x3-shared-07baaa.md) | `07:BAAA` | `03BAAA` | 8/8 | 1 | — | Terrain receivers, effect lists and the delayed cross-slot fragment test |
| X3 | [`07:BAF7`](../native-code/x3/x3-shared-07baaa.md) | `07:BAF7` | `03BAF7` | 8/16 | 3 | — | Terrain receivers, effect lists and the delayed cross-slot fragment test |
| X3 | [`07:D312`](../native-code/x3/x3-shared-07d312.md) | `07:D312` | `03D312` | 8/8 | 3 | — | Wild Tank emergence groups and trailing dust share one effect factory |
| X3 | [`07:D3E8`](../native-code/x3/x3-shared-07d312.md) | `07:D3E8` | `03D3E8` | 8/8 | 1 | — | Wild Tank emergence groups and trailing dust share one effect factory |
| X3 | [`07:FD20`](../native-code/x3/x3-shared-07fd20.md) | `07:FD20` | `03FD20` | 8/8 | 4 | — | Diagonal scene particles consume a second draw only on allocation |
| X3 | [`07:FD61`](../native-code/x3/x3-shared-07fd20.md) | `07:FD61` | `03FD61` | 8/8 | 4 | — | Diagonal scene particles consume a second draw only on allocation |
| X3 | [`07:FDD6`](../native-code/x3/x3-shared-07fdd6.md) | `07:FDD6` | `03FDD6` | 8/8 | 3 | — | Scene phase ten, conditional fixed-color setup and the 64-byte publication limit |

## CF-0 command completion and matching X3 linked reader

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:970B`](../native-code/x2/x2-shared-08c705.md) | `07:970B` | `03970B` | 8/8 | 1 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:971D`](../native-code/x2/x2-shared-08c705.md) | `07:971D` | `03971D` | 8/8 | 1 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9A68`](../native-code/x2/x2-shared-08c705.md) | `07:9A68` | `039A68` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9B8D`](../native-code/x2/x2-shared-08c705.md) | `07:9B8D` | `039B8D` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9CB5`](../native-code/x2/x2-shared-08c705.md) | `07:9CB5` | `039CB5` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9E01`](../native-code/x2/x2-shared-08c705.md) | `07:9E01` | `039E01` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:A20E`](../native-code/x2/x2-shared-08c705.md) | `07:A20E` | `03A20E` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9ADD`](../native-code/x2/x2-shared-08c705.md) | `07:9ADD` | `039ADD` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9C04`](../native-code/x2/x2-shared-08c705.md) | `07:9C04` | `039C04` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9D23`](../native-code/x2/x2-shared-08c705.md) | `07:9D23` | `039D23` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9E71`](../native-code/x2/x2-shared-08c705.md) | `07:9E71` | `039E71` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:9ED7`](../native-code/x2/x2-shared-08c705.md) | `07:9ED7` | `039ED7` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:A285`](../native-code/x2/x2-shared-08c705.md) | `07:A285` | `03A285` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:A2D3`](../native-code/x2/x2-shared-08c705.md) | `07:A2D3` | `03A2D3` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`07:A2D8`](../native-code/x2/x2-shared-08c705.md) | `07:A2D8` | `03A2D8` | 8/8 | 2 | — | CF-0 linked-part commands and completion timing |
| X2 | [`08:C705`](../native-code/x2/x2-shared-08c705.md) | `08:C705` | `044705` | 8/8 | 3 | — | CF-0 linked-part commands and completion timing |
| X2 | [`08:C6DB`](../native-code/x2/x2-shared-08c6db.md) | `08:C6DB` | `0446DB` | 8/8 | 3 | — | Gigantic Mechaniloid CF-0 linked countdowns and completion signals |
| X2 | [`08:C861`](../native-code/x2/x2-shared-08c861.md) | `08:C861` | `044861` | 8/8 | 2 | — | Gigantic Mechaniloid CF-0 refreshes existing child records |
| X3 | [`04:B9B2`](../native-code/x3/x3-service-04b9b2.md) | `04:B9B2` | `0239B2` | 8/8 | 2 | — | Family zero linked-record setup and relative group loops |
| X3 | [`04:B9BC`](../native-code/x3/x3-service-04b9b2.md) | `04:B9BC` | `0239BC` | 8/16 | 2 | — | Family zero linked-record setup and relative group loops |
| X3 | [`04:B9CC`](../native-code/x3/x3-service-04b9b2.md) | `04:B9CC` | `0239CC` | 8/16 | 2 | — | Family zero linked-record setup and relative group loops |
| X3 | [`04:B9DC`](../native-code/x3/x3-service-04b9b2.md) | `04:B9DC` | `0239DC` | 8/8 | 2 | — | Family zero linked-record setup and relative group loops |
| X3 | [`04:BA11`](../native-code/x3/x3-service-04b9b2.md) | `04:BA11` | `023A11` | 16/16 | 2 | — | Family zero linked-record setup and relative group loops |
| X3 | [`04:BA2F`](../native-code/x3/x3-service-04b9b2.md) | `04:BA2F` | `023A2F` | 16/16 | 2 | — | Family zero linked-record setup and relative group loops |

## X1 Octopus capture, intro stun and damage handlers

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:B3F9`](../native-code/x1/x1-shared-81b3f9.md) | `81:B3F9` | `00B3F9` | 8/8 | 4 | — | Intro passenger stun round aim, contact and attachment |
| X1 | [`81:B45B`](../native-code/x1/x1-shared-81b3f9.md) | `81:B45B` | `00B45B` | 8/8 | 2 | — | Intro passenger stun round aim, contact and attachment |
| X1 | [`81:B47E`](../native-code/x1/x1-shared-81b3f9.md) | `81:B47E` | `00B47E` | 8/8 | 1 | — | Intro passenger stun round aim, contact and attachment |
| X1 | [`84:A04D`](../native-code/x1/x1-shared-81b3f9.md) | `84:A04D` | `02204D` | 8/8 | 1 | — | Intro passenger stun round aim, contact and attachment |
| X1 | [`81:B536`](../native-code/x1/x1-shared-81b536.md) | `81:B536` | `00B536` | 8/8 | 1 | — | Chill Penguin admission, first descent and floor timing |
| X1 | [`81:B545`](../native-code/x1/x1-shared-81b536.md) | `81:B545` | `00B545` | 8/8 | 2 | — | Chill Penguin admission, first descent and floor timing |
| X1 | [`81:C54D`](../native-code/x1/x1-shared-81c54d.md) | `81:C54D` | `00C54D` | 8/8 | 5 | — | Launch Octopus damage return, interruption and resume |
| X1 | [`81:C976`](../native-code/x1/x1-shared-81c54d.md) | `81:C976` | `00C976` | 8/8 | 1 | — | Launch Octopus damage return, interruption and resume |
| X1 | [`81:C997`](../native-code/x1/x1-shared-81c54d.md) | `81:C997` | `00C997` | 8/8 | 1 | — | Launch Octopus damage return, interruption and resume |
| X1 | [`81:C7CD`](../native-code/x1/x1-shared-81c7cd.md) | `81:C7CD` | `00C7CD` | 16/8 | 1 | — | Launch Octopus escape, drain and captured player |
| X1 | [`81:C7DA`](../native-code/x1/x1-shared-81c7cd.md) | `81:C7DA` | `00C7DA` | 16/8 | 3 | — | Launch Octopus escape, drain and captured player |
| X1 | [`81:8B31`](../native-code/x1/x1-shared-81c7cd.md) | `81:8B31` | `008B31` | 8/8 | 3 | — | Launch Octopus escape, drain and captured player |

## X2 title motion, countdown and background state changes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:9080`](../native-code/x2/x2-shared-009080.md) | `00:9080` | `001080` | 8/8 | 1 | — | Menu player initialization, forced second pass and cursor position |
| X2 | [`00:92F2`](../native-code/x2/x2-shared-0092f2.md) | `00:92F2` | `0012F2` | 8/8 | 2 | — | Three menu clear ranges and the forced return data bank |
| X2 | [`00:9306`](../native-code/x2/x2-shared-0092f2.md) | `00:9306` | `001306` | 8/8 | 2 | — | Three menu clear ranges and the forced return data bank |
| X2 | [`00:ADD3`](../native-code/x2/x2-shared-0092f2.md) | `00:ADD3` | `002DD3` | 8/8 | 2 | — | Three menu clear ranges and the forced return data bank |
| X2 | [`00:931A`](../native-code/x2/x2-shared-00931a.md) | `00:931A` | `00131A` | 8/8 | 1 | — | Opening task at slot one, fixed-color rise, hold and descent |

## X1 RT-55J arm allocation, offsets and delayed capsule

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:AEE5`](../native-code/x1/x1-shared-81aee5.md) | `81:AEE5` | `00AEE5` | 8/8 | 3 | — | RT-55J alternate claw, wall impact and owner death |
| X1 | [`81:AF5F`](../native-code/x1/x1-shared-81af5f.md) | `81:AF5F` | `00AF5F` | 8/8 | 1 | — | RT-55J claw return, captured handoff and body pull |
| X1 | [`81:B07E`](../native-code/x1/x1-shared-81aee5.md) | `81:B07E` | `00B07E` | 8/8 | 3 | — | RT-55J alternate claw, wall impact and owner death |
| X1 | [`81:B0B9`](../native-code/x1/x1-shared-81aee5.md) | `81:B0B9` | `00B0B9` | 8/8 | 1 | — | RT-55J alternate claw, wall impact and owner death |
| X1 | [`81:CC0C`](../native-code/x1/x1-shared-81cc0c.md) | `81:CC0C` | `00CC0C` | 8/8 | 9 | — | RT-55J guard, body damage and defeat timing |
| X1 | [`81:CC4C`](../native-code/x1/x1-shared-81cc0c.md) | `81:CC4C` | `00CC4C` | 8/8 | 2 | — | RT-55J guard, body damage and defeat timing |
| X1 | [`81:CC54`](../native-code/x1/x1-shared-81cc0c.md) | `81:CC54` | `00CC54` | 8/8 | 3 | — | RT-55J guard, body damage and defeat timing |
| X1 | [`81:CC60`](../native-code/x1/x1-shared-81cc0c.md) | `81:CC60` | `00CC60` | 8/8 | 9 | — | RT-55J guard, body damage and defeat timing |
| X1 | [`81:CF9B`](../native-code/x1/x1-shared-81cc0c.md) | `81:CF9B` | `00CF9B` | 8/8 | 9 | — | RT-55J guard, body damage and defeat timing |
| X1 | [`81:CD5C`](../native-code/x1/x1-shared-81cd5c.md) | `81:CD5C` | `00CD5C` | 8/8 | 4 | — | RT-55J initial fall, jump and claw choice |
| X1 | [`81:CE8F`](../native-code/x1/x1-shared-81ce8f.md) | `81:CE8F` | `00CE8F` | 8/8 | 1 | — | RT-55J capture poses and the second claw allocation failure |
| X1 | [`81:CE98`](../native-code/x1/x1-shared-81ce8f.md) | `81:CE98` | `00CE98` | 8/8 | 2 | — | RT-55J capture poses and the second claw allocation failure |
| X1 | [`81:CF74`](../native-code/x1/x1-shared-81ce8f.md) | `81:CF74` | `00CF74` | 8/8 | 2 | — | RT-55J capture poses and the second claw allocation failure |

## X2 defeat palette sweeps, component arithmetic and return tasks

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:93A8`](../native-code/x2/x2-shared-0093a8.md) | `00:93A8` | `0013A8` | 8/8 | 3 | — | Boss defeat palette task, six flashes and the alternate status-four exit |
| X2 | [`00:93AB`](../native-code/x2/x2-shared-0093a8.md) | `00:93AB` | `0013AB` | 8/8 | 3 | — | Boss defeat palette task, six flashes and the alternate status-four exit |
| X2 | [`00:94E1`](../native-code/x2/x2-shared-0095fa.md) | `00:94E1` | `0014E1` | 8/8 | 5 | — | Three palette pulses and the two distinct WRAM snapshots |
| X2 | [`00:9500`](../native-code/x2/x2-shared-0095fa.md) | `00:9500` | `001500` | 8/8 | 5 | — | Three palette pulses and the two distinct WRAM snapshots |
| X2 | [`00:951D`](../native-code/x2/x2-shared-0095fa.md) | `00:951D` | `00151D` | 8/8 | 1 | — | Three palette pulses and the two distinct WRAM snapshots |
| X2 | [`00:9541`](../native-code/x2/x2-shared-009545.md) | `00:9541` | `001541` | 8/16 | 2 | — | Saturating per-channel palette addition and subtraction |
| X2 | [`00:9545`](../native-code/x2/x2-shared-009545.md) | `00:9545` | `001545` | 8/16 | 7 | — | Saturating per-channel palette addition and subtraction |
| X2 | [`00:957A`](../native-code/x2/x2-shared-009545.md) | `00:957A` | `00157A` | 16/16 | 7 | — | Saturating per-channel palette addition and subtraction |
| X2 | [`00:959F`](../native-code/x2/x2-shared-009545.md) | `00:959F` | `00159F` | 8/16 | 1 | — | Saturating per-channel palette addition and subtraction |
| X2 | [`00:95A3`](../native-code/x2/x2-shared-009545.md) | `00:95A3` | `0015A3` | 8/16 | 4 | — | Saturating per-channel palette addition and subtraction |
| X2 | [`00:95D8`](../native-code/x2/x2-shared-009545.md) | `00:95D8` | `0015D8` | 16/16 | 4 | — | Saturating per-channel palette addition and subtraction |
| X2 | [`00:95FA`](../native-code/x2/x2-shared-0095fa.md) | `00:95FA` | `0015FA` | 8/8 | 4 | — | Three palette pulses and the two distinct WRAM snapshots |
| X2 | [`2F:FB34`](../native-code/x2/x2-shared-2ffb34.md) | `2F:FB34` | `17FB34` | 8/8 | 1 | — | Type $6B role $0C, paired red additions and release |
| X2 | [`2F:FB3F`](../native-code/x2/x2-shared-2ffb34.md) | `2F:FB3F` | `17FB3F` | 8/8 | 1 | — | Type $6B role $0C, paired red additions and release |
| X2 | [`2F:FB50`](../native-code/x2/x2-shared-2ffb34.md) | `2F:FB50` | `17FB50` | 8/8 | 1 | — | Type $6B role $0C, paired red additions and release |

## X2 checkpoint selection and stage seed transfers

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:9823`](../native-code/x2/x2-shared-009823.md) | `00:9823` | `001823` | 8/8 | 1 | — | Checkpoint handoff and the stage-five request override |
| X2 | [`00:9846`](../native-code/x2/x2-shared-009823.md) | `00:9846` | `001846` | 8/8 | 1 | — | Checkpoint handoff and the stage-five request override |
| X2 | [`00:98B7`](../native-code/x2/x2-shared-0098b7.md) | `00:98B7` | `0018B7` | 8/8 | 2 | — | Ordinary READY updates, release and the isolated seed write |
| X2 | [`00:98C4`](../native-code/x2/x2-shared-0098b7.md) | `00:98C4` | `0018C4` | 8/8 | 2 | — | Ordinary READY updates, release and the isolated seed write |
| X2 | [`00:9D98`](../native-code/x2/x2-shared-009d98.md) | `00:9D98` | `001D98` | 8/8 | 1 | — | Stage-dependent setup lists and the unconditional final yield |
| X2 | [`00:9DF6`](../native-code/x2/x2-shared-009d98.md) | `00:9DF6` | `001DF6` | 8/8 | 1 | — | Stage-dependent setup lists and the unconditional final yield |
| X2 | [`00:9EEE`](../native-code/x2/x2-shared-009eee.md) | `00:9EEE` | `001EEE` | 8/8 | 1 | — | Common palette calls and two serialized resource tasks |
| X2 | [`00:9F14`](../native-code/x2/x2-shared-009eee.md) | `00:9F14` | `001F14` | 8/8 | 1 | — | Common palette calls and two serialized resource tasks |

## X3 Blast Hornet, Snow Rider and late bank dependencies

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`08:972A`](../native-code/x3/x3-shared-08972a.md) | `08:972A` | `04172A` | 8/8 | 2 | — | Dr. Doppler defeat uses a retained two-bit trail phase before the completion test |
| X3 | [`08:972E`](../native-code/x3/x3-shared-08972a.md) | `08:972E` | `04172E` | 8/8 | 2 | — | Dr. Doppler defeat uses a retained two-bit trail phase before the completion test |
| X3 | [`13:DAA6`](../native-code/x3/x3-shared-08972a.md) | `13:DAA6` | `09DAA6` | 8/8 | 1 | — | Dr. Doppler defeat uses a retained two-bit trail phase before the completion test |
| X3 | [`08:A55F`](../native-code/x3/x3-shared-08a55f.md) | `08:A55F` | `04255F` | 8/8 | 4 | — | Blast Hornet bee orbit, marker-gated release and missing tracker handoff |
| X3 | [`08:A15C`](../native-code/x3/x3-shared-08a55f.md) | `08:A15C` | `04215C` | 8/8 | 3 | — | Blast Hornet bee orbit, marker-gated release and missing tracker handoff |
| X3 | [`08:A3D7`](../native-code/x3/x3-shared-08a55f.md) | `08:A3D7` | `0423D7` | 8/8 | 3 | — | Blast Hornet bee orbit, marker-gated release and missing tracker handoff |
| X3 | [`08:A3EA`](../native-code/x3/x3-shared-08a55f.md) | `08:A3EA` | `0423EA` | 8/8 | 4 | — | Blast Hornet bee orbit, marker-gated release and missing tracker handoff |
| X3 | [`08:A426`](../native-code/x3/x3-shared-08a55f.md) | `08:A426` | `042426` | 8/8 | 1 | — | Blast Hornet bee orbit, marker-gated release and missing tracker handoff |
| X3 | [`39:A091`](../native-code/x3/x3-shared-08a55f.md) | `39:A091` | `1CA091` | 8/8 | 1 | — | Blast Hornet bee orbit, marker-gated release and missing tracker handoff |
| X3 | [`39:A09F`](../native-code/x3/x3-shared-08a55f.md) | `39:A09F` | `1CA09F` | 8/8 | 1 | — | Blast Hornet bee orbit, marker-gated release and missing tracker handoff |
| X3 | [`08:BDF5`](../native-code/x3/x3-shared-08bdf5.md) | `08:BDF5` | `043DF5` | 8/8 | 1 | — | Snow Rider ice holds its terminal pose while escape and attachment continue |
| X3 | [`08:BD75`](../native-code/x3/x3-shared-08bdf5.md) | `08:BD75` | `043D75` | 8/8 | 2 | — | Snow Rider ice holds its terminal pose while escape and attachment continue |
| X3 | [`08:BE57`](../native-code/x3/x3-shared-08bdf5.md) | `08:BE57` | `043E57` | 8/8 | 1 | — | Snow Rider ice holds its terminal pose while escape and attachment continue |
| X3 | [`07:DFD4`](../native-code/x3/x3-shared-08bdf5.md) | `07:DFD4` | `03DFD4` | 8/8 | 2 | — | Snow Rider ice holds its terminal pose while escape and attachment continue |
| X3 | [`07:DFF5`](../native-code/x3/x3-shared-08bdf5.md) | `07:DFF5` | `03DFF5` | 8/8 | 1 | — | Snow Rider ice holds its terminal pose while escape and attachment continue |
| X3 | [`08:C69C`](../native-code/x3/x3-shared-08c69c.md) | `08:C69C` | `04469C` | 8/8 | 3 | — | Drill Waying ceiling contact, fixed pose and the base release signal |
| X3 | [`08:C4A7`](../native-code/x3/x3-shared-08c69c.md) | `08:C4A7` | `0444A7` | 8/8 | 3 | — | Drill Waying ceiling contact, fixed pose and the base release signal |
| X3 | [`02:F717`](../native-code/x3/x3-shared-08c69c.md) | `02:F717` | `017717` | 8/8 | 1 | — | Drill Waying ceiling contact, fixed pose and the base release signal |
| X3 | [`07:F0E3`](../native-code/x3/x3-shared-08c69c.md) | `07:F0E3` | `03F0E3` | 8/8 | 1 | — | Drill Waying ceiling contact, fixed pose and the base release signal |

## X2 and X3 CX4 input counts, producers and command writes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`29:8534`](../native-code/x2/x2-actor-chop-register.md) | `29:8534` | `148534` | 8/8 | 2 | — | Chop Register state, room limits and projected contacts |
| X2 | [`29:8568`](../native-code/x2/x2-shared-04cb8e.md) | `29:8568` | `148568` | 8/8 | 2 | — | Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000 |
| X2 | [`2A:D162`](../native-code/x2/x2-shared-04cb8e.md) | `2A:D162` | `155162` | 8/8 | 2 | — | Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000 |
| X2 | [`2A:D16C`](../native-code/x2/x2-shared-04cb8e.md) | `2A:D16C` | `15516C` | 8/8 | 2 | — | Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000 |
| X2 | [`04:CB8E`](../native-code/x2/x2-shared-04cb8e.md) | `04:CB8E` | `024B8E` | 8/8 | 2 | — | Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000 |
| X2 | [`08:E48E`](../native-code/x2/x2-shared-04cb8e.md) | `08:E48E` | `04648E` | 8/8 | 2 | — | Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000 |
| X2 | [`08:E49D`](../native-code/x2/x2-shared-04cb8e.md) | `08:E49D` | `04649D` | 16/8 | 2 | — | Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000 |
| X2 | [`2A:D939`](../native-code/x2/x2-shared-2ada71.md) | `2A:D939` | `155939` | 8/8 | 2 | — | Sigma Virus three-channel return to phase zero |
| X3 | [`05:A018`](../native-code/x3/x3-shared-05a216.md) | `05:A018` | `02A018` | 8/8 | 2 | — | Actor $60, paired CX4 records and the dynamic event $20 retry |
| X3 | [`05:A022`](../native-code/x3/x3-shared-05a216.md) | `05:A022` | `02A022` | 8/8 | 2 | — | Actor $60, paired CX4 records and the dynamic event $20 retry |
| X3 | [`05:A216`](../native-code/x3/x3-shared-05a216.md) | `05:A216` | `02A216` | 8/8 | 2 | — | Actor $60, paired CX4 records and the dynamic event $20 retry |
| X3 | [`04:DA7E`](../native-code/x3/x3-shared-05a216.md) | `04:DA7E` | `025A7E` | 8/8 | 2 | — | Actor $60, paired CX4 records and the dynamic event $20 retry |
| X3 | [`04:DA8D`](../native-code/x3/x3-shared-05a216.md) | `04:DA8D` | `025A8D` | 16/8 | 2 | — | Actor $60, paired CX4 records and the dynamic event $20 retry |
| X3 | [`07:B4CC`](../native-code/x3/x3-actor-10.md) | `07:B4CC` | `03B4CC` | 8/8 | 2 | — | Fixed screen and palette controller at $0D58 |
| X3 | [`07:B4D3`](../native-code/x3/x3-actor-10.md) | `07:B4D3` | `03B4D3` | 8/8 | 2 | — | Fixed screen and palette controller at $0D58 |
| X3 | [`07:B641`](../native-code/x3/x3-actor-10.md) | `07:B641` | `03B641` | 8/8 | 2 | — | Fixed screen and palette controller at $0D58 |
| X3 | [`3C:BF7C`](../native-code/x3/x3-actor-4f.md) | `3C:BF7C` | `1E3F7C` | 8/8 | 2 | — | Actor $4F spawned by the stage 01 room controller |
| X3 | [`3C:C3C9`](../native-code/x3/x3-actor-4f.md) | `3C:C3C9` | `1E43C9` | 8/8 | 2 | — | Actor $4F spawned by the stage 01 room controller |

## X2 stage seven sequence and NMI request timing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:A58E`](../native-code/x2/x2-shared-00a58e.md) | `00:A58E` | `00258E` | 8/8 | 1 | — | Stage seven point four resumes into a second display setup |
| X2 | [`00:A59D`](../native-code/x2/x2-shared-00a58e.md) | `00:A59D` | `00259D` | 8/8 | 1 | — | Stage seven point four resumes into a second display setup |
| X2 | [`00:A5B4`](../native-code/x2/x2-shared-00a58e.md) | `00:A5B4` | `0025B4` | 8/8 | 2 | — | Stage seven point four resumes into a second display setup |
| X2 | [`00:A5BF`](../native-code/x2/x2-shared-00a58e.md) | `00:A5BF` | `0025BF` | 8/8 | 1 | — | Stage seven point four resumes into a second display setup |
| X2 | [`00:A651`](../native-code/x2/x2-shared-00a58e.md) | `00:A651` | `002651` | 8/8 | 1 | — | Stage seven point four resumes into a second display setup |
| X2 | [`00:A652`](../native-code/x2/x2-shared-00a652.md) | `00:A652` | `002652` | 8/8 | 2 | — | A scene checks three launch counts before it visits six fixed records |
| X2 | [`00:A66F`](../native-code/x2/x2-shared-00a652.md) | `00:A66F` | `00266F` | 8/8 | 2 | — | A scene checks three launch counts before it visits six fixed records |
| X2 | [`00:A680`](../native-code/x2/x2-shared-00a652.md) | `00:A680` | `002680` | 8/8 | 2 | — | A scene checks three launch counts before it visits six fixed records |
| X2 | [`00:A691`](../native-code/x2/x2-shared-00a652.md) | `00:A691` | `002691` | 8/8 | 2 | — | A scene checks three launch counts before it visits six fixed records |
| X2 | [`00:A6AA`](../native-code/x2/x2-shared-00a652.md) | `00:A6AA` | `0026AA` | 8/8 | 2 | — | A scene checks three launch counts before it visits six fixed records |
| X2 | [`00:A6B4`](../native-code/x2/x2-shared-00a652.md) | `00:A6B4` | `0026B4` | 8/8 | 2 | — | A scene checks three launch counts before it visits six fixed records |
| X2 | [`00:A765`](../native-code/x2/x2-shared-00a652.md) | `00:A765` | `002765` | 8/8 | 2 | — | A scene checks three launch counts before it visits six fixed records |
| X2 | [`2F:FB93`](../native-code/x2/x2-shared-2ffb93.md) | `2F:FB93` | `17FB93` | 8/8 | 2 | — | Zero part flags, approach and three launch markers in the fixed scene |
| X2 | [`2F:FBE2`](../native-code/x2/x2-shared-2ffb93.md) | `2F:FBE2` | `17FBE2` | 8/8 | 1 | — | Zero part flags, approach and three launch markers in the fixed scene |
| X2 | [`2F:FC0A`](../native-code/x2/x2-shared-2ffb93.md) | `2F:FC0A` | `17FC0A` | 8/8 | 2 | — | Zero part flags, approach and three launch markers in the fixed scene |
| X2 | [`2F:FC26`](../native-code/x2/x2-shared-2ffb93.md) | `2F:FC26` | `17FC26` | 8/8 | 2 | — | Zero part flags, approach and three launch markers in the fixed scene |
| X2 | [`2F:FC44`](../native-code/x2/x2-shared-2ffb93.md) | `2F:FC44` | `17FC44` | 8/8 | 2 | — | Zero part flags, approach and three launch markers in the fixed scene |
| X2 | [`2F:FC6D`](../native-code/x2/x2-shared-2ffb93.md) | `2F:FC6D` | `17FC6D` | 8/8 | 1 | — | Zero part flags, approach and three launch markers in the fixed scene |
| X2 | [`2F:FC72`](../native-code/x2/x2-shared-2ffc72.md) | `2F:FC72` | `17FC72` | 8/8 | 2 | — | Two followers track the same actor but draw on different visits |
| X2 | [`2F:FC94`](../native-code/x2/x2-shared-2ffc72.md) | `2F:FC94` | `17FC94` | 8/8 | 2 | — | Two followers track the same actor but draw on different visits |
| X2 | [`2F:FD67`](../native-code/x2/x2-shared-2ffc72.md) | `2F:FD67` | `17FD67` | 8/8 | 1 | — | Two followers track the same actor but draw on different visits |
| X2 | [`2F:FCB8`](../native-code/x2/x2-shared-2ffcb8.md) | `2F:FCB8` | `17FCB8` | 8/8 | 2 | — | Three fixed launch slots use a pre-motion removal test |
| X2 | [`2F:FD1D`](../native-code/x2/x2-shared-2ffd1d.md) | `2F:FD1D` | `17FD1D` | 8/8 | 2 | — | The seven-step scene palette signals completion only on the seventh copy |

## X1 permanent items, heart timing and health pickups

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:E4CD`](../native-code/x1/x1-shared-81e4cd.md) | `81:E4CD` | `00E4CD` | 8/8 | 6 | — | Permanent sub-tank motion and the uncommitted contact visit |
| X1 | [`81:E998`](../native-code/x1/x1-shared-81e998.md) | `81:E998` | `00E998` | 8/8 | 5 | — | Heart-tank admission, motion and same-visit acquisition |
| X1 | [`81:EAC1`](../native-code/x1/x1-shared-81e998.md) | `81:EAC1` | `00EAC1` | 8/8 | 2 | — | Heart-tank admission, motion and same-visit acquisition |
| X1 | [`81:EC07`](../native-code/x1/x1-shared-81ec07.md) | `81:EC07` | `00EC07` | 8/8 | 1 | — | Stage 09 timed door command order and stack on closure |
| X1 | [`81:EC1F`](../native-code/x1/x1-shared-81ec07.md) | `81:EC1F` | `00EC1F` | 8/8 | 1 | — | Stage 09 timed door command order and stack on closure |
| X1 | [`81:F01A`](../native-code/x1/x1-shared-81f01a.md) | `81:F01A` | `00F01A` | 8/8 | 1 | — | Small effect nine, signed drift and one extra rightward visit |
| X1 | [`81:F05B`](../native-code/x1/x1-shared-81f01a.md) | `81:F05B` | `00F05B` | 8/8 | 1 | — | Small effect nine, signed drift and one extra rightward visit |
| X1 | [`82:E3FF`](../native-code/x1/x1-shared-82e3ff.md) | `82:E3FF` | `0163FF` | 8/8 | 3 | — | Placed and dropped health before recovery |
| X1 | [`82:E466`](../native-code/x1/x1-shared-82e3ff.md) | `82:E466` | `016466` | 8/8 | 5 | — | Placed and dropped health before recovery |
| X1 | [`82:E4C9`](../native-code/x1/x1-shared-82e3ff.md) | `82:E4C9` | `0164C9` | 8/8 | 3 | — | Placed and dropped health before recovery |

## X3 capsule facing, Press Disposer admission and flood timing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`13:C591`](../native-code/x3/x3-shared-13c591.md) | `13:C591` | `09C591` | 8/8 | 3 | — | The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A |
| X3 | [`13:C1B9`](../native-code/x3/x3-shared-13c591.md) | `13:C1B9` | `09C1B9` | 8/8 | 2 | — | The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A |
| X3 | [`13:C1FE`](../native-code/x3/x3-shared-13c591.md) | `13:C1FE` | `09C1FE` | 8/8 | 3 | — | The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A |
| X3 | [`05:C837`](../native-code/x3/x3-shared-13c591.md) | `05:C837` | `02C837` | 8/8 | 2 | — | The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A |
| X3 | [`05:C842`](../native-code/x3/x3-shared-13c591.md) | `05:C842` | `02C842` | 8/8 | 1 | — | The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A |
| X3 | [`13:D17E`](../native-code/x3/x3-shared-13d17e.md) | `13:D17E` | `09D17E` | 8/8 | 2 | — | Press Disposer nozzle expiry patches eight live cells before four independent debris requests |
| X3 | [`13:CA89`](../native-code/x3/x3-shared-13d17e.md) | `13:CA89` | `09CA89` | 8/8 | 2 | — | Press Disposer nozzle expiry patches eight live cells before four independent debris requests |
| X3 | [`13:D002`](../native-code/x3/x3-shared-13d17e.md) | `13:D002` | `09D002` | 8/8 | 2 | — | Press Disposer nozzle expiry patches eight live cells before four independent debris requests |
| X3 | [`13:D1ED`](../native-code/x3/x3-shared-13d1ed.md) | `13:D1ED` | `09D1ED` | 8/8 | 6 | — | Press Disposer queues two tasks and prepares the flood window before enabling it |
| X3 | [`13:C623`](../native-code/x3/x3-shared-13d1ed.md) | `13:C623` | `09C623` | 8/8 | 5 | — | Press Disposer queues two tasks and prepares the flood window before enabling it |
| X3 | [`13:C646`](../native-code/x3/x3-shared-13d1ed.md) | `13:C646` | `09C646` | 8/8 | 6 | — | Press Disposer queues two tasks and prepares the flood window before enabling it |
| X3 | [`13:CD2D`](../native-code/x3/x3-shared-13d1ed.md) | `13:CD2D` | `09CD2D` | 8/8 | 6 | — | Press Disposer queues two tasks and prepares the flood window before enabling it |
| X3 | [`08:D1D6`](../native-code/x3/x3-shared-13d1ed.md) | `08:D1D6` | `0451D6` | 8/8 | 2 | — | Press Disposer queues two tasks and prepares the flood window before enabling it |
| X3 | [`13:D299`](../native-code/x3/x3-shared-13d299.md) | `13:D299` | `09D299` | 8/8 | 6 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`13:C84B`](../native-code/x3/x3-shared-13d299.md) | `13:C84B` | `09C84B` | 8/8 | 1 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`13:C86F`](../native-code/x3/x3-shared-13d299.md) | `13:C86F` | `09C86F` | 8/8 | 3 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`13:CEC4`](../native-code/x3/x3-shared-13d299.md) | `13:CEC4` | `09CEC4` | 8/8 | 3 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`13:CE11`](../native-code/x3/x3-shared-13d299.md) | `13:CE11` | `09CE11` | 8/8 | 2 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`13:C967`](../native-code/x3/x3-shared-13d299.md) | `13:C967` | `09C967` | 8/8 | 2 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`08:D1FD`](../native-code/x3/x3-shared-13d299.md) | `08:D1FD` | `0451FD` | 8/8 | 1 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`08:D215`](../native-code/x3/x3-shared-13d299.md) | `08:D215` | `045215` | 8/8 | 1 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |
| X3 | [`08:D42C`](../native-code/x3/x3-shared-13d299.md) | `08:D42C` | `04542C` | 8/8 | 1 | — | Press Disposer changes the main screen after the flash countdown and before checking cargo |

## Highway slab release and event 14 arcs

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`82:BEED`](../native-code/x1/x1-shared-82beed.md) | `82:BEED` | `013EED` | 8/8 | 2 | — | Stage 01 linked head, descent threshold and 200-visit oscillation |
| X1 | [`82:BF02`](../native-code/x1/x1-shared-82beed.md) | `82:BF02` | `013F02` | 8/8 | 2 | — | Stage 01 linked head, descent threshold and 200-visit oscillation |
| X1 | [`82:BF32`](../native-code/x1/x1-shared-82bf32.md) | `82:BF32` | `013F32` | 16/16 | 2 | — | Linked head, discarded random side and material-gated rise |
| X1 | [`82:BFA6`](../native-code/x1/x1-shared-82bf32.md) | `82:BFA6` | `013FA6` | 8/8 | 2 | — | Linked head, discarded random side and material-gated rise |
| X1 | [`82:BFEC`](../native-code/x1/x1-shared-82bfec.md) | `82:BFEC` | `013FEC` | 8/8 | 1 | — | Linked head, horizontal entrance and bounded pursuit |
| X1 | [`82:C004`](../native-code/x1/x1-shared-82bfec.md) | `82:C004` | `014004` | 8/8 | 4 | — | Linked head, horizontal entrance and bounded pursuit |
| X1 | [`82:C092`](../native-code/x1/x1-shared-82bfec.md) | `82:C092` | `014092` | 8/8 | 2 | — | Linked head, horizontal entrance and bounded pursuit |
| X1 | [`82:C125`](../native-code/x1/x1-shared-82c125.md) | `82:C125` | `014125` | 8/8 | 4 | — | Linked head, four eight-tick turning arcs and a signed half-step |
| X1 | [`82:C255`](../native-code/x1/x1-shared-82c125.md) | `82:C255` | `014255` | 16/8 | 4 | — | Linked head, four eight-tick turning arcs and a signed half-step |
| X1 | [`82:E998`](../native-code/x1/x1-shared-82e998.md) | `82:E998` | `016998` | 8/8 | 1 | — | Single road slab, byte-indexed release and conditional BRK boundary |

## Award flow and inventory masks

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:A825`](../native-code/x2/x2-shared-00a825.md) | `00:A825` | `002825` | 8/8 | 2 | — | Optional weapon sequence waits for the last stage table and uses resource A1 |
| X2 | [`00:A85F`](../native-code/x2/x2-shared-00a825.md) | `00:A85F` | `00285F` | 8/8 | 2 | — | Optional weapon sequence waits for the last stage table and uses resource A1 |
| X2 | [`00:A896`](../native-code/x2/x2-shared-00a896.md) | `00:A896` | `002896` | 8/8 | 3 | — | The optional weapon scene emits armor records in native bit order |
| X2 | [`00:ABD6`](../native-code/x2/x2-shared-00a896.md) | `00:ABD6` | `002BD6` | 8/8 | 4 | — | The optional weapon scene emits armor records in native bit order |
| X2 | [`00:A8E8`](../native-code/x2/x2-shared-00a8e8.md) | `00:A8E8` | `0028E8` | 8/8 | 2 | — | Sixteen brightness writes precede a fixed color from the saved stage |
| X2 | [`00:A8F6`](../native-code/x2/x2-shared-00a8e8.md) | `00:A8F6` | `0028F6` | 8/8 | 2 | — | Sixteen brightness writes precede a fixed color from the saved stage |
| X2 | [`00:A985`](../native-code/x2/x2-shared-00a985.md) | `00:A985` | `002985` | 8/8 | 3 | — | Last inward window step, two palette rows and fixed-color descent |
| X2 | [`00:AA16`](../native-code/x2/x2-shared-00aa16.md) | `00:AA16` | `002A16` | 8/8 | 2 | — | Two short-lived effects and a thirty-visit wait before the weapon demonstration |
| X2 | [`00:AA1D`](../native-code/x2/x2-shared-00aa16.md) | `00:AA1D` | `002A1D` | 8/8 | 2 | — | Two short-lived effects and a thirty-visit wait before the weapon demonstration |
| X2 | [`00:AA28`](../native-code/x2/x2-shared-00aa16.md) | `00:AA28` | `002A28` | 8/8 | 2 | — | Two short-lived effects and a thirty-visit wait before the weapon demonstration |
| X2 | [`00:AA3D`](../native-code/x2/x2-shared-00aa16.md) | `00:AA3D` | `002A3D` | 8/8 | 2 | — | Two short-lived effects and a thirty-visit wait before the weapon demonstration |
| X2 | [`00:AA5C`](../native-code/x2/x2-shared-00aa16.md) | `00:AA5C` | `002A5C` | 8/8 | 3 | — | Two short-lived effects and a thirty-visit wait before the weapon demonstration |
| X2 | [`03:EC25`](../native-code/x2/x2-shared-03ec25.md) | `03:EC25` | `01EC25` | 8/8 | 2 | — | Type $10 offset $16 follows a record through a stored low-memory pointer |
| X2 | [`03:EC41`](../native-code/x2/x2-shared-03ec25.md) | `03:EC41` | `01EC41` | 8/8 | 1 | — | Type $10 offset $16 follows a record through a stored low-memory pointer |

## Room defeat worker and periodic burst timing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:96F6`](../native-code/x3/x3-shared-0096f6.md) | `00:96F6` | `0016F6` | 8/8 | 2 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`3F:E214`](../native-code/x3/x3-shared-0096f6.md) | `3F:E214` | `1FE214` | 8/8 | 2 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:982F`](../native-code/x3/x3-shared-0096f6.md) | `00:982F` | `00182F` | 8/8 | 2 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:984E`](../native-code/x3/x3-shared-0096f6.md) | `00:984E` | `00184E` | 8/8 | 2 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:986B`](../native-code/x3/x3-shared-0096f6.md) | `00:986B` | `00186B` | 8/8 | 1 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:9893`](../native-code/x3/x3-shared-0096f6.md) | `00:9893` | `001893` | 8/16 | 2 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:98C8`](../native-code/x3/x3-shared-0096f6.md) | `00:98C8` | `0018C8` | 16/16 | 2 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:98F1`](../native-code/x3/x3-shared-0096f6.md) | `00:98F1` | `0018F1` | 8/16 | 1 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:9926`](../native-code/x3/x3-shared-0096f6.md) | `00:9926` | `001926` | 16/16 | 1 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`00:9948`](../native-code/x3/x3-shared-0096f6.md) | `00:9948` | `001948` | 8/8 | 2 | — | The posted defeat palette task advances $0058 before both three-flash groups |
| X3 | [`3F:E2FC`](../native-code/x3/x3-shared-3fe2fc.md) | `3F:E2FC` | `1FE2FC` | 8/8 | 4 | — | One free slot lets the moving defeat effect consume two draws before the periodic burst |
| X3 | [`3F:E34A`](../native-code/x3/x3-shared-3fe34a.md) | `3F:E34A` | `1FE34A` | 8/8 | 4 | — | Periodic defeat requests change radius before the flashes finish |
| X3 | [`3F:E22A`](../native-code/x3/x3-shared-3fe34a.md) | `3F:E22A` | `1FE22A` | 8/8 | 3 | — | Periodic defeat requests change radius before the flashes finish |
| X3 | [`07:FE09`](../native-code/x3/x3-shared-3fe34a.md) | `07:FE09` | `03FE09` | 8/8 | 4 | — | Periodic defeat requests change radius before the flashes finish |
| X3 | [`07:FE19`](../native-code/x3/x3-shared-3fe34a.md) | `07:FE19` | `03FE19` | 8/8 | 4 | — | Periodic defeat requests change radius before the flashes finish |
| X3 | [`3C:A217`](../native-code/x3/x3-shared-3ca9ca.md) | `3C:A217` | `1E2217` | 8/8 | 1 | — | Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte |
| X3 | [`3C:A5D4`](../native-code/x3/x3-shared-3ca9ca.md) | `3C:A5D4` | `1E25D4` | 8/8 | 1 | — | Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte |

## Selection gates, bounded directory and saved camera coordinates

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:BC9C`](../native-code/x2/x2-shared-00bc9c.md) | `00:BC9C` | `003C9C` | 8/8 | 1 | — | Stage Select prepares eight lists and initializes three Hunter records |
| X2 | [`00:BD62`](../native-code/x2/x2-shared-00bd62.md) | `00:BD62` | `003D62` | 8/8 | 3 | — | Stage Select conditionally appends two base and three independent template groups |
| X2 | [`00:BD71`](../native-code/x2/x2-shared-00bd62.md) | `00:BD71` | `003D71` | 8/8 | 2 | — | Stage Select conditionally appends two base and three independent template groups |
| X2 | [`00:BD88`](../native-code/x2/x2-shared-00bd62.md) | `00:BD88` | `003D88` | 8/8 | 2 | — | Stage Select conditionally appends two base and three independent template groups |
| X2 | [`00:BD98`](../native-code/x2/x2-shared-00bd62.md) | `00:BD98` | `003D98` | 8/8 | 2 | — | Stage Select conditionally appends two base and three independent template groups |
| X2 | [`00:BDA8`](../native-code/x2/x2-shared-00bd62.md) | `00:BDA8` | `003DA8` | 8/8 | 2 | — | Stage Select conditionally appends two base and three independent template groups |
| X2 | [`00:BDBA`](../native-code/x2/x2-shared-00bd62.md) | `00:BDBA` | `003DBA` | 8/8 | 3 | — | Stage Select conditionally appends two base and three independent template groups |
| X2 | [`00:BDD5`](../native-code/x2/x2-shared-00bd62.md) | `00:BDD5` | `003DD5` | 8/8 | 3 | — | Stage Select conditionally appends two base and three independent template groups |
| X2 | [`00:BDE7`](../native-code/x2/x2-shared-00bdfd.md) | `00:BDE7` | `003DE7` | 8/8 | 1 | — | Stage Select raises brightness after the marker call and resets a separate page |
| X2 | [`00:BDFD`](../native-code/x2/x2-shared-00bdfd.md) | `00:BDFD` | `003DFD` | 8/8 | 2 | — | Stage Select raises brightness after the marker call and resets a separate page |
| X2 | [`00:BE0E`](../native-code/x2/x2-shared-00bdfd.md) | `00:BE0E` | `003E0E` | 8/8 | 1 | — | Stage Select raises brightness after the marker call and resets a separate page |
| X2 | [`2A:AD17`](../native-code/x2/x2-shared-2aad17.md) | `2A:AD17` | `152D17` | 8/8 | 3 | — | Stage Select short transfers copy literal bytes using a masked selector |
| X2 | [`00:DFB5`](../native-code/x2/x2-shared-00e05f.md) | `00:DFB5` | `005FB5` | 16/8 | 1 | — | Secondary mode eight uploads sixteen saved rows while maintaining a live camera |
| X2 | [`00:DFC8`](../native-code/x2/x2-shared-00e05f.md) | `00:DFC8` | `005FC8` | 16/8 | 1 | — | Secondary mode eight uploads sixteen saved rows while maintaining a live camera |
| X2 | [`00:DFCD`](../native-code/x2/x2-shared-00e05f.md) | `00:DFCD` | `005FCD` | 16/8 | 1 | — | Secondary mode eight uploads sixteen saved rows while maintaining a live camera |
| X2 | [`00:E037`](../native-code/x2/x2-shared-00e05f.md) | `00:E037` | `006037` | 16/8 | 1 | — | Secondary mode eight uploads sixteen saved rows while maintaining a live camera |
| X2 | [`00:E040`](../native-code/x2/x2-shared-00e05f.md) | `00:E040` | `006040` | 16/8 | 1 | — | Secondary mode eight uploads sixteen saved rows while maintaining a live camera |
| X2 | [`00:E05F`](../native-code/x2/x2-shared-00e05f.md) | `00:E05F` | `00605F` | 16/8 | 1 | — | Secondary mode eight uploads sixteen saved rows while maintaining a live camera |
| X2 | [`00:E078`](../native-code/x2/x2-shared-00e05f.md) | `00:E078` | `006078` | 16/8 | 1 | — | Secondary mode eight uploads sixteen saved rows while maintaining a live camera |

## Options cursor waits and input repetition

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:EA50`](../native-code/x2/x2-shared-00ea50.md) | `00:EA50` | `006A50` | 8/8 | 2 | — | Options initialization separates title templates, assignments and the last setting |
| X2 | [`00:EAC0`](../native-code/x2/x2-shared-00eac0.md) | `00:EAC0` | `006AC0` | 8/8 | 5 | — | Options moves the cursor before consuming a row action |
| X2 | [`00:EBF7`](../native-code/x2/x2-shared-00ebf7.md) | `00:EBF7` | `006BF7` | 8/8 | 3 | — | Unchanged cursor redraws assigned controls but the final row can simply wait |
| X2 | [`00:EC63`](../native-code/x2/x2-shared-00ebf7.md) | `00:EC63` | `006C63` | 8/8 | 1 | — | Unchanged cursor redraws assigned controls but the final row can simply wait |
| X2 | [`00:EC69`](../native-code/x2/x2-shared-00ec69.md) | `00:EC69` | `006C69` | 8/8 | 6 | — | Options binding labels select the highest set bit or a ninth fallback |
| X2 | [`00:ECCA`](../native-code/x2/x2-shared-00ec69.md) | `00:ECCA` | `006CCA` | 8/8 | 7 | — | Options binding labels select the highest set bit or a ninth fallback |
| X2 | [`00:ED33`](../native-code/x2/x2-shared-00ed33.md) | `00:ED33` | `006D33` | 8/8 | 4 | — | Options repeat requires shared direction bits and reverses tie priority |
| X2 | [`00:ED85`](../native-code/x2/x2-shared-00ed85.md) | `00:ED85` | `006D85` | 8/8 | 5 | — | Four cursor positions insert six scheduler waits before label publication |

## Cutter sibling dispatch, trail history and sled acceleration

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:A232`](../native-code/x1/x1-shared-83a232.md) | `83:A232` | `01A232` | 16/8 | 8 | — | Charged Boomerang Cutter, setup and optional trail allocation |
| X1 | [`83:A25E`](../native-code/x1/x1-shared-83a232.md) | `83:A25E` | `01A25E` | 8/8 | 8 | — | Charged Boomerang Cutter, setup and optional trail allocation |
| X1 | [`83:A29C`](../native-code/x1/x1-shared-83a232.md) | `83:A29C` | `01A29C` | 8/8 | 8 | — | Charged Boomerang Cutter, setup and optional trail allocation |
| X1 | [`83:A2C6`](../native-code/x1/x1-shared-83a2c6.md) | `83:A2C6` | `01A2C6` | 8/8 | 6 | — | Charged cutter history, sibling scan and retention |
| X1 | [`83:A387`](../native-code/x1/x1-shared-83a2c6.md) | `83:A387` | `01A387` | 8/8 | 1 | — | Charged cutter history, sibling scan and retention |
| X1 | [`83:A3C4`](../native-code/x1/x1-shared-83a3c4.md) | `83:A3C4` | `01A3C4` | 8/8 | 3 | — | Shotgun Ice sled, signed gun offsets and cap rearming |
| X1 | [`83:A423`](../native-code/x1/x1-shared-83a3c4.md) | `83:A423` | `01A423` | 8/8 | 1 | — | Shotgun Ice sled, signed gun offsets and cap rearming |
| X1 | [`87:82CC`](../native-code/x1/x1-shared-8782cc.md) | `87:82CC` | `0382CC` | 8/8 | 3 | — | Charged cutter trail, owner history and marker timing |
| X1 | [`87:82F3`](../native-code/x1/x1-shared-8782cc.md) | `87:82F3` | `0382F3` | 8/8 | 2 | — | Charged cutter trail, owner history and marker timing |

## UI routing and marker admission at capacity

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:EDD8`](../native-code/x2/x2-shared-00edd8.md) | `00:EDD8` | `006DD8` | 8/8 | 1 | — | Title grid dispatch separates active presentation from the last yield |
| X2 | [`00:EDDB`](../native-code/x2/x2-shared-00edd8.md) | `00:EDDB` | `006DDB` | 8/8 | 4 | — | Title grid dispatch separates active presentation from the last yield |
| X2 | [`00:EE13`](../native-code/x2/x2-shared-00edd8.md) | `00:EE13` | `006E13` | 8/8 | 1 | — | Title grid dispatch separates active presentation from the last yield |
| X2 | [`00:EE81`](../native-code/x2/x2-shared-00ee81.md) | `00:EE81` | `006E81` | 8/8 | 1 | 00:EE9A | Grid navigation tests the unwrapped row before allowing a horizontal step |
| X2 | [`00:EEE7`](../native-code/x2/x2-shared-00ee81.md) | `00:EEE7` | `006EE7` | 8/8 | 1 | — | Grid navigation tests the unwrapped row before allowing a horizontal step |
| X2 | [`00:EF05`](../native-code/x2/x2-shared-00ee81.md) | `00:EF05` | `006F05` | 8/8 | 1 | — | Grid navigation tests the unwrapped row before allowing a horizontal step |
| X2 | [`00:EF11`](../native-code/x2/x2-shared-00ee81.md) | `00:EF11` | `006F11` | 8/8 | 1 | — | Grid navigation tests the unwrapped row before allowing a horizontal step |
| X2 | [`00:EF38`](../native-code/x2/x2-shared-00ee81.md) | `00:EF38` | `006F38` | 8/8 | 1 | — | Grid navigation tests the unwrapped row before allowing a horizontal step |
| X2 | [`00:F542`](../native-code/x2/x2-shared-00ee81.md) | `00:F542` | `007542` | 8/8 | 1 | — | Grid navigation tests the unwrapped row before allowing a horizontal step |
| X2 | [`00:F4F5`](../native-code/x2/x2-shared-00f4f5.md) | `00:F4F5` | `0074F5` | 8/8 | 4 | — | The title-grid feedback record changes pose and position |
| X2 | [`01:8256`](../native-code/x2/x2-shared-018256.md) | `01:8256` | `008256` | 8/8 | 4 | — | The title-grid cursor advances even when feedback hides its submission |

## Hell Crusher room admission, links and attack phases

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`3C:A73B`](../native-code/x3/x3-shared-3ca73b.md) | `3C:A73B` | `1E273B` | 8/8 | 2 | — | Hell Crusher breaches the Tunnel Rhino wall from a descending impact counter |
| X3 | [`3C:A0D9`](../native-code/x3/x3-shared-3ca73b.md) | `3C:A0D9` | `1E20D9` | 8/8 | 2 | — | Hell Crusher breaches the Tunnel Rhino wall from a descending impact counter |
| X3 | [`3C:A8AA`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A8AA` | `1E28AA` | 8/8 | 3 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A100`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A100` | `1E2100` | 8/8 | 2 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A16D`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A16D` | `1E216D` | 8/8 | 2 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A550`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A550` | `1E2550` | 8/8 | 1 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A562`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A562` | `1E2562` | 8/8 | 1 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A57F`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A57F` | `1E257F` | 8/8 | 1 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A594`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A594` | `1E2594` | 8/8 | 1 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A5AB`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A5AB` | `1E25AB` | 8/8 | 1 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A6E4`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A6E4` | `1E26E4` | 8/8 | 2 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A70E`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A70E` | `1E270E` | 8/8 | 1 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A721`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A721` | `1E2721` | 8/8 | 1 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A763`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A763` | `1E2763` | 8/8 | 3 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A86D`](../native-code/x3/x3-shared-3ca8aa.md) | `3C:A86D` | `1E286D` | 8/8 | 2 | — | Integer movement selects Hell Crusher tread patches in both the body and the track slot |
| X3 | [`3C:A9DB`](../native-code/x3/x3-shared-3ca9db.md) | `3C:A9DB` | `1E29DB` | 8/8 | 4 | — | Hell Crusher copies just three attribute bits to each nonzero drill pointer |
| X3 | [`3C:A9CA`](../native-code/x3/x3-shared-3ca9ca.md) | `3C:A9CA` | `1E29CA` | 8/8 | 1 | — | Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte |
| X3 | [`3C:A5BD`](../native-code/x3/x3-shared-3ca9ca.md) | `3C:A5BD` | `1E25BD` | 8/8 | 1 | — | Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte |
| X3 | [`3C:A5FF`](../native-code/x3/x3-shared-3ca9ca.md) | `3C:A5FF` | `1E25FF` | 8/8 | 1 | — | Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte |
| X3 | [`3C:A629`](../native-code/x3/x3-shared-3ca9ca.md) | `3C:A629` | `1E2629` | 8/8 | 1 | — | Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte |
| X3 | [`3C:A2DA`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A2DA` | `1E22DA` | 8/8 | 2 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A2EE`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A2EE` | `1E22EE` | 8/8 | 2 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A312`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A312` | `1E2312` | 8/8 | 2 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A328`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A328` | `1E2328` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A355`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A355` | `1E2355` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A36E`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A36E` | `1E236E` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A39B`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A39B` | `1E239B` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A3B4`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A3B4` | `1E23B4` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A7B4`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A7B4` | `1E27B4` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A7CA`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A7CA` | `1E27CA` | 8/8 | 2 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A7E3`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A7E3` | `1E27E3` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A93A`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A93A` | `1E293A` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`3C:A952`](../native-code/x3/x3-shared-3ca2da.md) | `3C:A952` | `1E2952` | 8/8 | 1 | — | Hell Crusher waits on shared drill signals across a seven-step vertical attack |
| X3 | [`39:B4D5`](../native-code/x3/x3-shared-39b4d5.md) | `39:B4D5` | `1CB4D5` | 8/8 | 1 | — | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling |
| X3 | [`39:B3CC`](../native-code/x3/x3-shared-39b4d5.md) | `39:B3CC` | `1CB3CC` | 8/8 | 1 | — | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling |
| X3 | [`39:B4C5`](../native-code/x3/x3-shared-39b4d5.md) | `39:B4C5` | `1CB4C5` | 8/8 | 1 | — | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling |
| X3 | [`39:B50B`](../native-code/x3/x3-shared-39b4d5.md) | `39:B50B` | `1CB50B` | 8/8 | 1 | — | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling |
| X3 | [`39:B524`](../native-code/x3/x3-shared-39b4d5.md) | `39:B524` | `1CB524` | 8/8 | 1 | — | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling |
| X3 | [`39:B53F`](../native-code/x3/x3-shared-39b4d5.md) | `39:B53F` | `1CB53F` | 8/8 | 1 | — | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling |
| X3 | [`39:B59D`](../native-code/x3/x3-shared-39b4d5.md) | `39:B59D` | `1CB59D` | 8/8 | 1 | — | Vertical drill links can abort the lift before Hell Crusher reaches the ceiling |

## Armadillo entry, volleys and roll decisions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:B151`](../native-code/x1/x1-shared-83b2a4.md) | `83:B151` | `01B151` | 8/8 | 3 | — | Armored Armadillo, admission, map request and odd-tick HP fill |
| X1 | [`83:B2A4`](../native-code/x1/x1-shared-83b2a4.md) | `83:B2A4` | `01B2A4` | 8/8 | 2 | — | Armored Armadillo, admission, map request and odd-tick HP fill |
| X1 | [`83:B441`](../native-code/x1/x1-shared-83b4cd.md) | `83:B441` | `01B441` | 8/8 | 1 | — | Armored Armadillo, roll impact, decision order and rebound axes |
| X1 | [`83:B468`](../native-code/x1/x1-shared-83b4cd.md) | `83:B468` | `01B468` | 8/8 | 1 | — | Armored Armadillo, roll impact, decision order and rebound axes |
| X1 | [`83:B493`](../native-code/x1/x1-shared-83b4cd.md) | `83:B493` | `01B493` | 8/8 | 3 | — | Armored Armadillo, roll impact, decision order and rebound axes |
| X1 | [`83:B4CD`](../native-code/x1/x1-shared-83b4cd.md) | `83:B4CD` | `01B4CD` | 8/8 | 3 | — | Armored Armadillo, roll impact, decision order and rebound axes |
| X1 | [`83:B4FE`](../native-code/x1/x1-shared-83b4cd.md) | `83:B4FE` | `01B4FE` | 8/8 | 1 | — | Armored Armadillo, roll impact, decision order and rebound axes |
| X1 | [`83:B5BE`](../native-code/x1/x1-shared-83b4cd.md) | `83:B5BE` | `01B5BE` | 8/8 | 2 | — | Armored Armadillo, roll impact, decision order and rebound axes |
| X1 | [`83:B628`](../native-code/x1/x1-shared-83b628.md) | `83:B628` | `01B628` | 8/8 | 4 | — | Armored Armadillo, wait decisions, forced alternation and guard expiry |
| X1 | [`83:B69C`](../native-code/x1/x1-shared-83b628.md) | `83:B69C` | `01B69C` | 8/8 | 1 | — | Armored Armadillo, wait decisions, forced alternation and guard expiry |
| X1 | [`83:B6D2`](../native-code/x1/x1-shared-83b6d2.md) | `83:B6D2` | `01B6D2` | 8/8 | 4 | — | Armored Armadillo, volley admission, muzzle effect and failed shot cost |
| X1 | [`83:B7B0`](../native-code/x1/x1-shared-83b7b0.md) | `83:B7B0` | `01B7B0` | 8/8 | 2 | — | Armored Armadillo, counter requests, radial fan and recovery |
| X1 | [`83:B816`](../native-code/x1/x1-shared-83b7b0.md) | `83:B816` | `01B816` | 8/8 | 1 | — | Armored Armadillo, counter requests, radial fan and recovery |

## Mole Borer movement and contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:BFBA`](../native-code/x1/x1-shared-83bfba.md) | `83:BFBA` | `01BFBA` | 8/8 | 3 | — | Mole Borer, walking cue and the idle drill-only lethal transition |
| X1 | [`83:C047`](../native-code/x1/x1-shared-83bfba.md) | `83:C047` | `01C047` | 8/8 | 2 | — | Mole Borer, walking cue and the idle drill-only lethal transition |

## Buster markers, impact and camera retirement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:8623`](../native-code/x2/x2-shared-018623.md) | `01:8623` | `008623` | 8/8 | 2 | — | Ordinary Buster separates visibility retirement from two contact exits |
| X2 | [`01:862C`](../native-code/x2/x2-shared-018623.md) | `01:862C` | `00862C` | 8/8 | 1 | — | Ordinary Buster separates visibility retirement from two contact exits |
| X2 | [`01:864A`](../native-code/x2/x2-shared-018623.md) | `01:864A` | `00864A` | 8/8 | 1 | — | Ordinary Buster separates visibility retirement from two contact exits |
| X2 | [`01:865D`](../native-code/x2/x2-shared-01865d.md) | `01:865D` | `00865D` | 8/8 | 6 | — | Semi-charged Buster retains its preparation hitbox for the transition update |
| X2 | [`01:8698`](../native-code/x2/x2-shared-01865d.md) | `01:8698` | `008698` | 16/8 | 6 | — | Semi-charged Buster retains its preparation hitbox for the transition update |
| X2 | [`01:86B2`](../native-code/x2/x2-shared-01865d.md) | `01:86B2` | `0086B2` | 8/8 | 6 | — | Semi-charged Buster retains its preparation hitbox for the transition update |
| X2 | [`01:86F6`](../native-code/x2/x2-shared-01865d.md) | `01:86F6` | `0086F6` | 8/8 | 2 | — | Semi-charged Buster retains its preparation hitbox for the transition update |
| X2 | [`01:8714`](../native-code/x2/x2-shared-01865d.md) | `01:8714` | `008714` | 8/8 | 1 | — | Semi-charged Buster retains its preparation hitbox for the transition update |
| X2 | [`01:874D`](../native-code/x2/x2-shared-01865d.md) | `01:874D` | `00874D` | 8/8 | 3 | — | Semi-charged Buster retains its preparation hitbox for the transition update |
| X2 | [`01:8B09`](../native-code/x2/x2-shared-018b09.md) | `01:8B09` | `008B09` | 16/8 | 5 | — | Full-charge launch still runs the camera test before the first movement |
| X2 | [`01:8B45`](../native-code/x2/x2-shared-018b09.md) | `01:8B45` | `008B45` | 8/8 | 2 | — | Full-charge launch still runs the camera test before the first movement |
| X2 | [`01:8B6D`](../native-code/x2/x2-shared-018b09.md) | `01:8B6D` | `008B6D` | 8/8 | 4 | — | Full-charge launch still runs the camera test before the first movement |
| X2 | [`01:8BB9`](../native-code/x2/x2-shared-018b09.md) | `01:8BB9` | `008BB9` | 8/8 | 1 | — | Full-charge launch still runs the camera test before the first movement |
| X2 | [`01:8BF6`](../native-code/x2/x2-shared-018b09.md) | `01:8BF6` | `008BF6` | 8/8 | 5 | — | Full-charge launch still runs the camera test before the first movement |

## Strike Chain launch, reflection and lethal contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:8DBC`](../native-code/x2/x2-shared-018dbc.md) | `01:8DBC` | `008DBC` | 8/8 | 2 | — | Crystal Hunter applies gravity before limiting only the velocity high byte |
| X2 | [`01:9858`](../native-code/x2/x2-shared-019858.md) | `01:9858` | `009858` | 8/8 | 4 | — | Ordinary Strike Chain creates a five-pixel hook and changes the scheduler gate |
| X2 | [`01:988D`](../native-code/x2/x2-shared-019858.md) | `01:988D` | `00988D` | 16/8 | 4 | — | Ordinary Strike Chain creates a five-pixel hook and changes the scheduler gate |
| X2 | [`01:98A9`](../native-code/x2/x2-shared-019858.md) | `01:98A9` | `0098A9` | 8/8 | 4 | — | Ordinary Strike Chain creates a five-pixel hook and changes the scheduler gate |
| X2 | [`01:A6DE`](../native-code/x2/x2-shared-01a6de.md) | `01:A6DE` | `00A6DE` | 8/8 | 5 | — | Charged Strike Chain initializes an eight-pixel hook and a distinct refund path |
| X2 | [`01:A70F`](../native-code/x2/x2-shared-01a6de.md) | `01:A70F` | `00A70F` | 16/8 | 5 | — | Charged Strike Chain initializes an eight-pixel hook and a distinct refund path |
| X2 | [`01:A721`](../native-code/x2/x2-shared-01a6de.md) | `01:A721` | `00A721` | 8/8 | 5 | — | Charged Strike Chain initializes an eight-pixel hook and a distinct refund path |
| X2 | [`01:A874`](../native-code/x2/x2-shared-01a874.md) | `01:A874` | `00A874` | 8/8 | 3 | — | Strike Chain restores the phase after dispatch and only offset six requests a drop |

## Kangaroo timing, ride armor display and energy counters

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:92BF`](../native-code/x3/x3-shared-0392bf.md) | `03:92BF` | `0192BF` | 8/16 | 2 | — | The boss meter keeps 24 reserved entries for its final hide and release pass |
| X3 | [`03:92E2`](../native-code/x3/x3-shared-0392bf.md) | `03:92E2` | `0192E2` | 8/16 | 1 | — | The boss meter keeps 24 reserved entries for its final hide and release pass |
| X3 | [`03:9322`](../native-code/x3/x3-shared-0392bf.md) | `03:9322` | `019322` | 8/16 | 1 | — | The boss meter keeps 24 reserved entries for its final hide and release pass |
| X3 | [`03:932D`](../native-code/x3/x3-shared-0392bf.md) | `03:932D` | `01932D` | 8/16 | 1 | — | The boss meter keeps 24 reserved entries for its final hide and release pass |
| X3 | [`03:939E`](../native-code/x3/x3-shared-0392bf.md) | `03:939E` | `01939E` | 8/16 | 1 | — | The boss meter keeps 24 reserved entries for its final hide and release pass |
| X3 | [`03:93C1`](../native-code/x3/x3-shared-0392bf.md) | `03:93C1` | `0193C1` | 8/16 | 1 | — | The boss meter keeps 24 reserved entries for its final hide and release pass |
| X3 | [`03:93D9`](../native-code/x3/x3-shared-0392bf.md) | `03:93D9` | `0193D9` | 8/16 | 1 | — | The boss meter keeps 24 reserved entries for its final hide and release pass |
| X3 | [`03:9F1D`](../native-code/x3/x3-shared-039f1d.md) | `03:9F1D` | `019F1D` | 8/8 | 1 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:9479`](../native-code/x3/x3-shared-039f1d.md) | `03:9479` | `019479` | 8/8 | 2 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:9E86`](../native-code/x3/x3-shared-039f1d.md) | `03:9E86` | `019E86` | 8/8 | 1 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:9EDD`](../native-code/x3/x3-shared-039f1d.md) | `03:9EDD` | `019EDD` | 8/8 | 1 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:9F02`](../native-code/x3/x3-shared-039f1d.md) | `03:9F02` | `019F02` | 8/8 | 1 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:9F47`](../native-code/x3/x3-shared-039f1d.md) | `03:9F47` | `019F47` | 8/8 | 1 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:A78E`](../native-code/x3/x3-shared-039f1d.md) | `03:A78E` | `01A78E` | 8/8 | 2 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:A7AB`](../native-code/x3/x3-shared-039f1d.md) | `03:A7AB` | `01A7AB` | 8/8 | 2 | — | Kangaroo can lose the drill request while the release animation advances through recoil |
| X3 | [`03:9683`](../native-code/x3/x3-shared-039683.md) | `03:9683` | `019683` | 8/8 | 3 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`03:941B`](../native-code/x3/x3-shared-039683.md) | `03:941B` | `01941B` | 8/8 | 2 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`03:96E9`](../native-code/x3/x3-shared-039683.md) | `03:96E9` | `0196E9` | 8/8 | 2 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`03:A134`](../native-code/x3/x3-shared-039683.md) | `03:A134` | `01A134` | 8/8 | 1 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`03:A143`](../native-code/x3/x3-shared-039683.md) | `03:A143` | `01A143` | 8/8 | 1 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`03:A277`](../native-code/x3/x3-shared-039683.md) | `03:A277` | `01A277` | 8/8 | 1 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`03:A289`](../native-code/x3/x3-shared-039683.md) | `03:A289` | `01A289` | 8/8 | 1 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`03:A338`](../native-code/x3/x3-shared-039683.md) | `03:A338` | `01A338` | 8/8 | 1 | — | Idle, walking and stationary Ride Armor actions retain an asymmetric turn test |
| X3 | [`01:C7A0`](../native-code/x3/x3-shared-01c7a0.md) | `01:C7A0` | `00C7A0` | 8/16 | 3 | — | Kangaroo drill follower allocation can wrap a retained subtype into a second head |
| X3 | [`01:D942`](../native-code/x3/x3-shared-01d942.md) | `01:D942` | `00D942` | 8/8 | 2 | — | Placed extra lives use a negative parameter to remove launch speed and expiry |
| X3 | [`01:D94C`](../native-code/x3/x3-shared-01d942.md) | `01:D94C` | `00D94C` | 8/8 | 2 | — | Placed extra lives use a negative parameter to remove launch speed and expiry |
| X3 | [`01:D989`](../native-code/x3/x3-shared-01d942.md) | `01:D989` | `00D989` | 8/8 | 2 | — | Placed extra lives use a negative parameter to remove launch speed and expiry |
| X3 | [`01:D9E7`](../native-code/x3/x3-shared-01d942.md) | `01:D9E7` | `00D9E7` | 8/8 | 1 | — | Placed extra lives use a negative parameter to remove launch speed and expiry |
| X3 | [`01:DA46`](../native-code/x3/x3-shared-01d942.md) | `01:DA46` | `00DA46` | 8/8 | 2 | — | Placed extra lives use a negative parameter to remove launch speed and expiry |
| X3 | [`01:DAE1`](../native-code/x3/x3-shared-01dae1.md) | `01:DAE1` | `00DAE1` | 8/8 | 2 | — | Sub Tank placement identities, first support and the restricted item pass |
| X3 | [`01:DAFD`](../native-code/x3/x3-shared-01dae1.md) | `01:DAFD` | `00DAFD` | 8/8 | 2 | — | Sub Tank placement identities, first support and the restricted item pass |
| X3 | [`01:DB3B`](../native-code/x3/x3-shared-01dae1.md) | `01:DB3B` | `00DB3B` | 8/8 | 2 | — | Sub Tank placement identities, first support and the restricted item pass |
| X3 | [`01:DB83`](../native-code/x3/x3-shared-01dae1.md) | `01:DB83` | `00DB83` | 8/8 | 1 | — | Sub Tank placement identities, first support and the restricted item pass |
| X3 | [`01:DBD5`](../native-code/x3/x3-shared-01dae1.md) | `01:DBD5` | `00DBD5` | 8/8 | 2 | — | Sub Tank placement identities, first support and the restricted item pass |

## Intro passenger, capture and rescue handshakes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:A60E`](../native-code/x1/x1-shared-81a60e.md) | `81:A60E` | `00A60E` | 8/8 | 1 | — | Ally weapon $1C, charge geometry, impact and owner acknowledgment |
| X1 | [`83:82FF`](../native-code/x1/x1-shared-8382ff.md) | `83:82FF` | `0182FF` | 8/8 | 2 | — | Ride Armor and two Vile landings, marker consumption and input priority |
| X1 | [`83:CFE1`](../native-code/x1/x1-shared-83cfe1.md) | `83:CFE1` | `01CFE1` | 8/8 | 3 | — | Intro rescue, first-hit latch and passenger handoff to the second shot |
| X1 | [`83:D3B7`](../native-code/x1/x1-shared-8382ff.md) | `83:D3B7` | `01D3B7` | 8/8 | 3 | — | Ride Armor and two Vile landings, marker consumption and input priority |
| X1 | [`83:D68E`](../native-code/x1/x1-shared-83d68e.md) | `83:D68E` | `01D68E` | 8/8 | 1 | — | Intro passenger, post-integration limit and release after the landing |
| X1 | [`83:E813`](../native-code/x1/x1-shared-83e813.md) | `83:E813` | `01E813` | 8/8 | 4 | — | Stage 09 Vile armor, camera equality and independent window reservations |
| X1 | [`83:E8B8`](../native-code/x1/x1-shared-83e813.md) | `83:E8B8` | `01E8B8` | 8/8 | 4 | — | Stage 09 Vile armor, camera equality and independent window reservations |
| X1 | [`83:E925`](../native-code/x1/x1-shared-83e813.md) | `83:E925` | `01E925` | 8/8 | 2 | — | Stage 09 Vile armor, camera equality and independent window reservations |
| X1 | [`83:E939`](../native-code/x1/x1-shared-83e813.md) | `83:E939` | `01E939` | 8/8 | 3 | — | Stage 09 Vile armor, camera equality and independent window reservations |
| X1 | [`83:EC22`](../native-code/x1/x1-shared-8382ff.md) | `83:EC22` | `01EC22` | 8/8 | 1 | — | Ride Armor and two Vile landings, marker consumption and input priority |
| X1 | [`88:A708`](../native-code/x1/x1-shared-88a708.md) | `88:A708` | `042708` | 8/8 | 3 | — | Intro ally, impact acknowledgment, two distinct holds and exhaustion |

## Hanged Reploid movement and damage order

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:BF9B`](../native-code/x2/x2-shared-01bf9b.md) | `01:BF9B` | `00BF9B` | 8/8 | 1 | — | Hanged Reploid release, three-hop sequence and marker-gated dwell |
| X2 | [`01:BFAE`](../native-code/x2/x2-shared-01bf9b.md) | `01:BFAE` | `00BFAE` | 8/8 | 1 | — | Hanged Reploid release, three-hop sequence and marker-gated dwell |
| X2 | [`01:BFB8`](../native-code/x2/x2-shared-01bf9b.md) | `01:BFB8` | `00BFB8` | 8/8 | 2 | — | Hanged Reploid release, three-hop sequence and marker-gated dwell |
| X2 | [`01:BFFC`](../native-code/x2/x2-shared-01bf9b.md) | `01:BFFC` | `00BFFC` | 8/8 | 1 | — | Hanged Reploid release, three-hop sequence and marker-gated dwell |
| X2 | [`01:C00C`](../native-code/x2/x2-shared-01bf9b.md) | `01:C00C` | `00C00C` | 8/8 | 2 | — | Hanged Reploid release, three-hop sequence and marker-gated dwell |
| X2 | [`01:C043`](../native-code/x2/x2-shared-01bf9b.md) | `01:C043` | `00C043` | 8/8 | 2 | — | Hanged Reploid release, three-hop sequence and marker-gated dwell |
| X2 | [`01:C13C`](../native-code/x2/x2-shared-01c192.md) | `01:C13C` | `00C13C` | 8/8 | 3 | — | Hanged Reploid surviving head, weapon priority, body burst and fall |
| X2 | [`01:C164`](../native-code/x2/x2-shared-01c192.md) | `01:C164` | `00C164` | 8/8 | 3 | — | Hanged Reploid surviving head, weapon priority, body burst and fall |
| X2 | [`01:C176`](../native-code/x2/x2-shared-01c192.md) | `01:C176` | `00C176` | 8/8 | 2 | — | Hanged Reploid surviving head, weapon priority, body burst and fall |
| X2 | [`01:C192`](../native-code/x2/x2-shared-01c192.md) | `01:C192` | `00C192` | 8/8 | 1 | — | Hanged Reploid surviving head, weapon priority, body burst and fall |
| X2 | [`01:C242`](../native-code/x2/x2-shared-01c192.md) | `01:C242` | `00C242` | 8/8 | 1 | — | Hanged Reploid surviving head, weapon priority, body burst and fall |

## Pararoid arena, defeat and item requests

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:C981`](../native-code/x2/x2-shared-01c9b1.md) | `01:C981` | `00C981` | 8/8 | 1 | — | Pararoid S-38 final item, bounds release and 180-visit defeat clock |
| X2 | [`01:C98A`](../native-code/x2/x2-shared-01c9b1.md) | `01:C98A` | `00C98A` | 8/8 | 1 | — | Pararoid S-38 final item, bounds release and 180-visit defeat clock |
| X2 | [`01:C992`](../native-code/x2/x2-shared-01c9b1.md) | `01:C992` | `00C992` | 8/8 | 1 | — | Pararoid S-38 final item, bounds release and 180-visit defeat clock |
| X2 | [`01:C9B1`](../native-code/x2/x2-shared-01c9b1.md) | `01:C9B1` | `00C9B1` | 8/8 | 2 | — | Pararoid S-38 final item, bounds release and 180-visit defeat clock |
| X2 | [`01:C5FF`](../native-code/x2/x2-shared-01c9d9.md) | `01:C5FF` | `00C5FF` | 8/8 | 1 | — | Pararoid S-38 exit debris and the descent delay draw |
| X2 | [`01:C610`](../native-code/x2/x2-shared-01c9d9.md) | `01:C610` | `00C610` | 8/8 | 1 | — | Pararoid S-38 exit debris and the descent delay draw |
| X2 | [`01:C9D9`](../native-code/x2/x2-shared-01c9d9.md) | `01:C9D9` | `00C9D9` | 8/8 | 1 | — | Pararoid S-38 exit debris and the descent delay draw |
| X2 | [`01:CA3A`](../native-code/x2/x2-shared-01ca3a.md) | `01:CA3A` | `00CA3A` | 8/8 | 1 | — | Pararoid S-38 component cleanup and 16-word staging call |
| X2 | [`01:CA6B`](../native-code/x2/x2-shared-01ca3a.md) | `01:CA6B` | `00CA6B` | 8/8 | 1 | — | Pararoid S-38 component cleanup and 16-word staging call |

## Map inspector, scene columns and row formatting

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:8373`](../native-code/x1/x1-shared-848373.md) | `84:8373` | `020373` | 8/8 | 3 | — | Map inspection mode, entry, alternating display masks and label queue |
| X1 | [`84:83A0`](../native-code/x1/x1-shared-848373.md) | `84:83A0` | `0203A0` | 8/8 | 6 | — | Map inspection mode, entry, alternating display masks and label queue |
| X1 | [`84:84CD`](../native-code/x1/x1-shared-8484cd.md) | `84:84CD` | `0204CD` | 16/8 | 2 | — | Map inspection mode, signed viewport alignment and transition gates |
| X1 | [`84:851B`](../native-code/x1/x1-shared-84851b.md) | `84:851B` | `02051B` | 16/16 | 3 | — | Map inspection mode, fifteen sampled words, fourteen formatted cells |
| X1 | [`84:85C7`](../native-code/x1/x1-shared-84851b.md) | `84:85C7` | `0205C7` | 16/16 | 3 | — | Map inspection mode, fifteen sampled words, fourteen formatted cells |

## Dynamic terrain, spike damage and contact recovery

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:C469`](../native-code/x3/x3-shared-04c469.md) | `04:C469` | `024469` | 8/16 | 1 | — | Upper and lower nonblocking materials write the player’s next fall parameters |
| X3 | [`04:C47E`](../native-code/x3/x3-shared-04c469.md) | `04:C47E` | `02447E` | 8/16 | 1 | — | Upper and lower nonblocking materials write the player’s next fall parameters |
| X3 | [`04:C496`](../native-code/x3/x3-shared-04c469.md) | `04:C496` | `024496` | 8/16 | 1 | — | Upper and lower nonblocking materials write the player’s next fall parameters |
| X3 | [`04:C5D3`](../native-code/x3/x3-shared-04c469.md) | `04:C5D3` | `0245D3` | 8/16 | 2 | — | Upper and lower nonblocking materials write the player’s next fall parameters |
| X3 | [`04:C8BA`](../native-code/x3/x3-shared-04c469.md) | `04:C8BA` | `0248BA` | 8/16 | 3 | — | Upper and lower nonblocking materials write the player’s next fall parameters |
| X3 | [`04:C8E4`](../native-code/x3/x3-shared-04c8e4.md) | `04:C8E4` | `0248E4` | 8/16 | 2 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`04:C377`](../native-code/x3/x3-shared-04c8e4.md) | `04:C377` | `024377` | 8/16 | 2 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`04:C383`](../native-code/x3/x3-shared-04c8e4.md) | `04:C383` | `024383` | 8/16 | 1 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`04:C4BB`](../native-code/x3/x3-shared-04c8e4.md) | `04:C4BB` | `0244BB` | 8/16 | 1 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`04:C4C7`](../native-code/x3/x3-shared-04c8e4.md) | `04:C4C7` | `0244C7` | 8/16 | 1 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`04:C8D8`](../native-code/x3/x3-shared-04c8e4.md) | `04:C8D8` | `0248D8` | 8/16 | 3 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`04:C904`](../native-code/x3/x3-shared-04c8e4.md) | `04:C904` | `024904` | 8/16 | 3 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`04:C927`](../native-code/x3/x3-shared-04c8e4.md) | `04:C927` | `024927` | 8/16 | 3 | — | Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces |
| X3 | [`13:C0B2`](../native-code/x3/x3-shared-13c0b2.md) | `13:C0B2` | `09C0B2` | 8/8 | 3 | — | The capsule resolves each solid before checking that piece’s expanded side box |
| X3 | [`13:C0BC`](../native-code/x3/x3-shared-13c0b2.md) | `13:C0BC` | `09C0BC` | 8/8 | 2 | — | The capsule resolves each solid before checking that piece’s expanded side box |
| X3 | [`13:C0C2`](../native-code/x3/x3-shared-13c0b2.md) | `13:C0C2` | `09C0C2` | 16/8 | 2 | — | The capsule resolves each solid before checking that piece’s expanded side box |
| X3 | [`13:C0E3`](../native-code/x3/x3-shared-13c0b2.md) | `13:C0E3` | `09C0E3` | 16/8 | 2 | — | The capsule resolves each solid before checking that piece’s expanded side box |
| X3 | [`13:C588`](../native-code/x3/x3-shared-13c0b2.md) | `13:C588` | `09C588` | 16/8 | 2 | — | The capsule resolves each solid before checking that piece’s expanded side box |
| X3 | [`39:9E0F`](../native-code/x3/x3-shared-399e0f.md) | `39:9E0F` | `1C9E0F` | 8/8 | 3 | — | Blast Hornet tests the previous weapon box, then the lower and upper player boxes |
| X3 | [`39:9E2B`](../native-code/x3/x3-shared-399e0f.md) | `39:9E2B` | `1C9E2B` | 8/8 | 1 | — | Blast Hornet tests the previous weapon box, then the lower and upper player boxes |
| X3 | [`39:9E33`](../native-code/x3/x3-shared-399e0f.md) | `39:9E33` | `1C9E33` | 8/8 | 3 | — | Blast Hornet tests the previous weapon box, then the lower and upper player boxes |
| X3 | [`3F:E2D3`](../native-code/x3/x3-shared-3fe2d3.md) | `3F:E2D3` | `1FE2D3` | 8/8 | 1 | — | Room defeat restores the owner and submits the palette request before testing player health |
| X3 | [`3F:E2BA`](../native-code/x3/x3-shared-3fe2d3.md) | `3F:E2BA` | `1FE2BA` | 8/8 | 1 | — | Room defeat restores the owner and submits the palette request before testing player health |
| X3 | [`3F:E2E4`](../native-code/x3/x3-shared-3fe2d3.md) | `3F:E2E4` | `1FE2E4` | 8/8 | 1 | — | Room defeat restores the owner and submits the palette request before testing player health |

## Paired DMA, RGB selection, rows and channel arithmetic

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:893D`](../native-code/x1/x1-shared-84893d.md) | `84:893D` | `02093D` | 8/8 | 2 | — | Two 28-word transfers for a diagnostic row |
| X1 | [`84:898A`](../native-code/x1/x1-shared-84898a.md) | `84:898A` | `02098A` | 16/16 | 1 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8A51`](../native-code/x1/x1-shared-84898a.md) | `84:8A51` | `020A51` | 8/8 | 2 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8A6D`](../native-code/x1/x1-shared-84898a.md) | `84:8A6D` | `020A6D` | 8/8 | 2 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8A93`](../native-code/x1/x1-shared-84898a.md) | `84:8A93` | `020A93` | 8/8 | 2 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8D28`](../native-code/x1/x1-shared-84898a.md) | `84:8D28` | `020D28` | 8/8 | 2 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8E4D`](../native-code/x1/x1-shared-84898a.md) | `84:8E4D` | `020E4D` | 8/8 | 1 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8E64`](../native-code/x1/x1-shared-84898a.md) | `84:8E64` | `020E64` | 8/8 | 1 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8E77`](../native-code/x1/x1-shared-84898a.md) | `84:8E77` | `020E77` | 8/8 | 2 | — | RGB mode, navigation, window and palette selection |
| X1 | [`84:8AF0`](../native-code/x1/x1-shared-848af0.md) | `84:8AF0` | `020AF0` | 8/8 | 1 | — | RGB label runs, numeric rows, cursor and backdrop preview |
| X1 | [`84:8B18`](../native-code/x1/x1-shared-848af0.md) | `84:8B18` | `020B18` | 8/8 | 3 | — | RGB label runs, numeric rows, cursor and backdrop preview |
| X1 | [`84:8BA0`](../native-code/x1/x1-shared-848af0.md) | `84:8BA0` | `020BA0` | 8/8 | 3 | — | RGB label runs, numeric rows, cursor and backdrop preview |
| X1 | [`84:8C5E`](../native-code/x1/x1-shared-848af0.md) | `84:8C5E` | `020C5E` | 8/8 | 1 | — | RGB label runs, numeric rows, cursor and backdrop preview |
| X1 | [`84:8EBC`](../native-code/x1/x1-shared-848af0.md) | `84:8EBC` | `020EBC` | 8/8 | 3 | — | RGB label runs, numeric rows, cursor and backdrop preview |
| X1 | [`84:8D57`](../native-code/x1/x1-shared-848d57.md) | `84:8D57` | `020D57` | 8/8 | 2 | — | RGB component reader and writer vectors |
| X1 | [`84:8DAF`](../native-code/x1/x1-shared-848d57.md) | `84:8DAF` | `020DAF` | 8/8 | 1 | — | RGB component reader and writer vectors |
| X1 | [`84:8DC0`](../native-code/x1/x1-shared-848d57.md) | `84:8DC0` | `020DC0` | 8/8 | 2 | — | RGB component reader and writer vectors |
| X1 | [`84:8DD6`](../native-code/x1/x1-shared-848d57.md) | `84:8DD6` | `020DD6` | 8/8 | 1 | — | RGB component reader and writer vectors |
| X1 | [`84:8DEA`](../native-code/x1/x1-shared-848d57.md) | `84:8DEA` | `020DEA` | 8/8 | 1 | — | RGB component reader and writer vectors |
| X1 | [`84:8E07`](../native-code/x1/x1-shared-848d57.md) | `84:8E07` | `020E07` | 8/8 | 2 | — | RGB component reader and writer vectors |
| X1 | [`84:8E29`](../native-code/x1/x1-shared-848d57.md) | `84:8E29` | `020E29` | 8/8 | 1 | — | RGB component reader and writer vectors |

## Spike contact, defeat and shared handlers

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:9495`](../native-code/x1/x1-shared-849495.md) | `84:9495` | `021495` | 8/16 | 6 | — | Ceiling hit and miss, hazard damage on all three terrain axes |
| X1 | [`84:94A3`](../native-code/x1/x1-shared-849495.md) | `84:94A3` | `0214A3` | 8/16 | 3 | — | Ceiling hit and miss, hazard damage on all three terrain axes |
| X1 | [`84:9F97`](../native-code/x1/x1-shared-849f97.md) | `84:9F97` | `021F97` | 8/8 | 2 | — | Player hold guard, retained action and release draw |
| X1 | [`84:9FBA`](../native-code/x1/x1-shared-849f97.md) | `84:9FBA` | `021FBA` | 8/8 | 2 | — | Player hold guard, retained action and release draw |
| X1 | [`84:A413`](../native-code/x1/x1-shared-84a413.md) | `84:A413` | `022413` | 8/16 | 2 | — | Extra-life publication before the post-allocation bus read |
| X1 | [`84:A76D`](../native-code/x1/x1-shared-84a76d.md) | `84:A76D` | `02276D` | 8/8 | 1 | — | Shared boss defeat countdown, component changes and late smoke |
| X1 | [`84:943F`](../native-code/x1/x1-shared-849495.md) | `84:943F` | `02143F` | 8/16 | 3 | — | Ceiling hit and miss, hazard damage on all three terrain axes |
| X1 | [`84:9590`](../native-code/x1/x1-shared-849495.md) | `84:9590` | `021590` | 8/16 | 4 | — | Ceiling hit and miss, hazard damage on all three terrain axes |
| X1 | [`84:98B0`](../native-code/x1/x1-shared-849495.md) | `84:98B0` | `0218B0` | 8/16 | 4 | — | Ceiling hit and miss, hazard damage on all three terrain axes |
| X1 | [`84:A6CB`](../native-code/x1/x1-shared-84a76d.md) | `84:A6CB` | `0226CB` | 8/8 | 2 | — | Shared boss defeat countdown, component changes and late smoke |
| X1 | [`84:A829`](../native-code/x1/x1-shared-84a76d.md) | `84:A829` | `022829` | 8/8 | 3 | — | Shared boss defeat countdown, component changes and late smoke |
| X1 | [`84:AA85`](../native-code/x1/x1-shared-84a76d.md) | `84:AA85` | `022A85` | 8/8 | 3 | — | Shared boss defeat countdown, component changes and late smoke |

## Mounted jump, dash and landing controls

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:960E`](../native-code/x3/x3-shared-03960e.md) | `03:960E` | `01960E` | 8/8 | 5 | — | Ride Armor boarding sensor, handoff and delayed script completion |
| X3 | [`03:9624`](../native-code/x3/x3-shared-03960e.md) | `03:9624` | `019624` | 8/8 | 5 | — | Ride Armor boarding sensor, handoff and delayed script completion |
| X3 | [`03:9CD8`](../native-code/x3/x3-shared-03960e.md) | `03:9CD8` | `019CD8` | 8/8 | 4 | — | Ride Armor boarding sensor, handoff and delayed script completion |
| X3 | [`03:A149`](../native-code/x3/x3-shared-03960e.md) | `03:A149` | `01A149` | 8/8 | 5 | — | Ride Armor boarding sensor, handoff and delayed script completion |
| X3 | [`03:A6B3`](../native-code/x3/x3-shared-03960e.md) | `03:A6B3` | `01A6B3` | 8/8 | 4 | — | Ride Armor boarding sensor, handoff and delayed script completion |
| X3 | [`03:99B0`](../native-code/x3/x3-shared-0399b0.md) | `03:99B0` | `0199B0` | 8/8 | 4 | — | Ride Armor jump can integrate horizontal motion twice at takeoff |
| X3 | [`03:99BB`](../native-code/x3/x3-shared-0399b0.md) | `03:99BB` | `0199BB` | 8/8 | 3 | — | Ride Armor jump can integrate horizontal motion twice at takeoff |
| X3 | [`03:99C6`](../native-code/x3/x3-shared-0399b0.md) | `03:99C6` | `0199C6` | 16/8 | 3 | — | Ride Armor jump can integrate horizontal motion twice at takeoff |
| X3 | [`03:99DA`](../native-code/x3/x3-shared-0399b0.md) | `03:99DA` | `0199DA` | 8/8 | 3 | — | Ride Armor jump can integrate horizontal motion twice at takeoff |
| X3 | [`03:99EC`](../native-code/x3/x3-shared-0399b0.md) | `03:99EC` | `0199EC` | 8/8 | 3 | — | Ride Armor jump can integrate horizontal motion twice at takeoff |
| X3 | [`03:99FF`](../native-code/x3/x3-shared-0399b0.md) | `03:99FF` | `0199FF` | 8/8 | 4 | — | Ride Armor jump can integrate horizontal motion twice at takeoff |
| X3 | [`03:A35B`](../native-code/x3/x3-shared-0399b0.md) | `03:A35B` | `01A35B` | 8/8 | 5 | — | Ride Armor jump can integrate horizontal motion twice at takeoff |
| X3 | [`03:9A5E`](../native-code/x3/x3-shared-039a5e.md) | `03:9A5E` | `019A5E` | 8/8 | 2 | — | Occupied Ride Armor landing accepts attacks and steering while ignoring an isolated Jump |
| X3 | [`03:9A94`](../native-code/x3/x3-shared-039a5e.md) | `03:9A94` | `019A94` | 8/8 | 2 | — | Occupied Ride Armor landing accepts attacks and steering while ignoring an isolated Jump |
| X3 | [`03:9AC9`](../native-code/x3/x3-shared-039a5e.md) | `03:9AC9` | `019AC9` | 8/8 | 1 | — | Occupied Ride Armor landing accepts attacks and steering while ignoring an isolated Jump |
| X3 | [`03:A6D9`](../native-code/x3/x3-shared-039a5e.md) | `03:A6D9` | `01A6D9` | 8/8 | 2 | — | Occupied Ride Armor landing accepts attacks and steering while ignoring an isolated Jump |
| X3 | [`03:9B56`](../native-code/x3/x3-shared-039b56.md) | `03:9B56` | `019B56` | 8/8 | 4 | — | Ride Armor dash exit, 65th movement and end-script controls |
| X3 | [`03:9B80`](../native-code/x3/x3-shared-039b56.md) | `03:9B80` | `019B80` | 8/8 | 4 | — | Ride Armor dash exit, 65th movement and end-script controls |
| X3 | [`03:9BC7`](../native-code/x3/x3-shared-039b56.md) | `03:9BC7` | `019BC7` | 8/8 | 3 | — | Ride Armor dash exit, 65th movement and end-script controls |
| X3 | [`03:9BD4`](../native-code/x3/x3-shared-039b56.md) | `03:9BD4` | `019BD4` | 8/8 | 2 | — | Ride Armor dash exit, 65th movement and end-script controls |
| X3 | [`03:9D79`](../native-code/x3/x3-shared-039d79.md) | `03:9D79` | `019D79` | 8/8 | 4 | — | Ride Armor fall handoff, Hawk thrust, signed cap and two touchdown paths |
| X3 | [`03:9DB5`](../native-code/x3/x3-shared-039d79.md) | `03:9DB5` | `019DB5` | 8/8 | 4 | — | Ride Armor fall handoff, Hawk thrust, signed cap and two touchdown paths |
| X3 | [`03:9DE5`](../native-code/x3/x3-shared-039d79.md) | `03:9DE5` | `019DE5` | 8/8 | 3 | — | Ride Armor fall handoff, Hawk thrust, signed cap and two touchdown paths |
| X3 | [`03:9E36`](../native-code/x3/x3-shared-039d79.md) | `03:9E36` | `019E36` | 8/8 | 3 | — | Ride Armor fall handoff, Hawk thrust, signed cap and two touchdown paths |

## Rocket acceleration and transfer

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:CAA5`](../native-code/x2/x2-shared-01cb41.md) | `01:CAA5` | `00CAA5` | 8/8 | 5 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CAAE`](../native-code/x2/x2-shared-01cb41.md) | `01:CAAE` | `00CAAE` | 8/8 | 5 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CB01`](../native-code/x2/x2-shared-01cb41.md) | `01:CB01` | `00CB01` | 8/8 | 5 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CB41`](../native-code/x2/x2-shared-01cb41.md) | `01:CB41` | `00CB41` | 8/8 | 6 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CB6C`](../native-code/x2/x2-shared-01cb41.md) | `01:CB6C` | `00CB6C` | 8/8 | 5 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CBAD`](../native-code/x2/x2-shared-01cb41.md) | `01:CBAD` | `00CBAD` | 8/8 | 4 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CBDA`](../native-code/x2/x2-shared-01cb41.md) | `01:CBDA` | `00CBDA` | 8/8 | 3 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CBFF`](../native-code/x2/x2-shared-01cb41.md) | `01:CBFF` | `00CBFF` | 8/8 | 2 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CC30`](../native-code/x2/x2-shared-01cc61.md) | `01:CC30` | `00CC30` | 8/8 | 2 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CC42`](../native-code/x2/x2-shared-01cc61.md) | `01:CC42` | `00CC42` | 8/8 | 2 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CC5C`](../native-code/x2/x2-shared-01cc61.md) | `01:CC5C` | `00CC5C` | 8/8 | 2 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CC61`](../native-code/x2/x2-shared-01cc61.md) | `01:CC61` | `00CC61` | 8/8 | 2 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CCDB`](../native-code/x2/x2-shared-01cc61.md) | `01:CCDB` | `00CCDB` | 8/8 | 1 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CCF1`](../native-code/x2/x2-shared-01cc61.md) | `01:CCF1` | `00CCF1` | 8/8 | 1 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CD0C`](../native-code/x2/x2-shared-01cc61.md) | `01:CD0C` | `00CD0C` | 8/8 | 1 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CD10`](../native-code/x2/x2-shared-01cc61.md) | `01:CD10` | `00CD10` | 8/8 | 3 | — | Overdrive Rocket white transition, masked explosions and arena transfer |
| X2 | [`01:CD37`](../native-code/x2/x2-shared-01cb41.md) | `01:CD37` | `00CD37` | 8/8 | 4 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`08:DD43`](../native-code/x2/x2-shared-01cb41.md) | `08:DD43` | `045D43` | 8/8 | 4 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |

## Recovery collection and state changes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:D1B9`](../native-code/x2/x2-shared-01d205.md) | `01:D1B9` | `00D1B9` | 8/8 | 6 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D205`](../native-code/x2/x2-shared-01d205.md) | `01:D205` | `00D205` | 8/8 | 3 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D220`](../native-code/x2/x2-shared-01d205.md) | `01:D220` | `00D220` | 8/8 | 6 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D257`](../native-code/x2/x2-shared-01d205.md) | `01:D257` | `00D257` | 8/8 | 6 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D2A0`](../native-code/x2/x2-shared-01d205.md) | `01:D2A0` | `00D2A0` | 8/8 | 4 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D497`](../native-code/x2/x2-shared-01d205.md) | `01:D497` | `00D497` | 8/8 | 6 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D4E3`](../native-code/x2/x2-shared-01d205.md) | `01:D4E3` | `00D4E3` | 8/8 | 3 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D4FC`](../native-code/x2/x2-shared-01d205.md) | `01:D4FC` | `00D4FC` | 8/8 | 6 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D533`](../native-code/x2/x2-shared-01d205.md) | `01:D533` | `00D533` | 8/8 | 6 | — | Two recovery items, launch, post-motion clamp and animation on a miss |
| X2 | [`01:D588`](../native-code/x2/x2-shared-01d205.md) | `01:D588` | `00D588` | 8/8 | 4 | — | Two recovery items, launch, post-motion clamp and animation on a miss |

## Spike contact and immunity

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:D116`](../native-code/x2/x2-shared-08d509.md) | `08:D116` | `045116` | 8/16 | 3 | — | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor |
| X2 | [`08:D122`](../native-code/x2/x2-shared-08d509.md) | `08:D122` | `045122` | 8/16 | 1 | — | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor |
| X2 | [`08:D12C`](../native-code/x2/x2-shared-08d509.md) | `08:D12C` | `04512C` | 8/16 | 3 | — | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor |
| X2 | [`08:D509`](../native-code/x2/x2-shared-08d509.md) | `08:D509` | `045509` | 8/16 | 4 | — | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor |
| X2 | [`08:D515`](../native-code/x2/x2-shared-08d509.md) | `08:D515` | `045515` | 8/16 | 1 | — | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor |
| X2 | [`08:D51F`](../native-code/x2/x2-shared-08d509.md) | `08:D51F` | `04551F` | 8/16 | 4 | — | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor |
| X2 | [`08:D531`](../native-code/x2/x2-shared-08d509.md) | `08:D531` | `045531` | 8/16 | 4 | — | Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor |

## Paired recoveries and conveyor displacement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:D6CC`](../native-code/x3/x3-shared-01d6cc.md) | `01:D6CC` | `00D6CC` | 8/8 | 4 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D6BD`](../native-code/x3/x3-shared-01d6cc.md) | `01:D6BD` | `00D6BD` | 8/8 | 4 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D709`](../native-code/x3/x3-shared-01d6cc.md) | `01:D709` | `00D709` | 8/8 | 4 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D72A`](../native-code/x3/x3-shared-01d6cc.md) | `01:D72A` | `00D72A` | 8/8 | 4 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D748`](../native-code/x3/x3-shared-01d6cc.md) | `01:D748` | `00D748` | 8/8 | 4 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D763`](../native-code/x3/x3-shared-01d6cc.md) | `01:D763` | `00D763` | 8/8 | 1 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D777`](../native-code/x3/x3-shared-01d6cc.md) | `01:D777` | `00D777` | 8/8 | 4 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D7C7`](../native-code/x3/x3-shared-01d6cc.md) | `01:D7C7` | `00D7C7` | 8/8 | 3 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D7EA`](../native-code/x3/x3-shared-01d6cc.md) | `01:D7EA` | `00D7EA` | 8/8 | 3 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D81B`](../native-code/x3/x3-shared-01d6cc.md) | `01:D81B` | `00D81B` | 8/8 | 3 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D92E`](../native-code/x3/x3-shared-01d6cc.md) | `01:D92E` | `00D92E` | 8/8 | 1 | — | Placed health recovery from launch through contact, belt release and slot reuse |

## Frog swim and surface transitions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:9767`](../native-code/x3/x3-shared-039767.md) | `03:9767` | `019767` | 8/8 | 2 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:9782`](../native-code/x3/x3-shared-039767.md) | `03:9782` | `019782` | 8/8 | 2 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:98CF`](../native-code/x3/x3-shared-039767.md) | `03:98CF` | `0198CF` | 8/8 | 3 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:98DA`](../native-code/x3/x3-shared-039767.md) | `03:98DA` | `0198DA` | 8/8 | 2 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:9908`](../native-code/x3/x3-shared-039767.md) | `03:9908` | `019908` | 8/8 | 3 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:9913`](../native-code/x3/x3-shared-039767.md) | `03:9913` | `019913` | 8/8 | 2 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:9941`](../native-code/x3/x3-shared-039767.md) | `03:9941` | `019941` | 8/8 | 2 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:9956`](../native-code/x3/x3-shared-039767.md) | `03:9956` | `019956` | 8/8 | 3 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:999E`](../native-code/x3/x3-shared-039767.md) | `03:999E` | `01999E` | 8/8 | 3 | — | Frog ground steps and the two marker-gated leaps |
| X3 | [`03:97F4`](../native-code/x3/x3-shared-0397f4.md) | `03:97F4` | `0197F4` | 8/8 | 1 | — | Ground ranged pose publishes the accumulator left by the water check |
| X3 | [`03:9807`](../native-code/x3/x3-shared-0397f4.md) | `03:9807` | `019807` | 8/8 | 1 | — | Ground ranged pose publishes the accumulator left by the water check |
| X3 | [`03:9810`](../native-code/x3/x3-shared-0397f4.md) | `03:9810` | `019810` | 8/8 | 1 | — | Ground ranged pose publishes the accumulator left by the water check |
| X3 | [`03:9815`](../native-code/x3/x3-shared-039815.md) | `03:9815` | `019815` | 8/8 | 4 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:981E`](../native-code/x3/x3-shared-039815.md) | `03:981E` | `01981E` | 8/8 | 4 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:982B`](../native-code/x3/x3-shared-039815.md) | `03:982B` | `01982B` | 8/8 | 3 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:9840`](../native-code/x3/x3-shared-039815.md) | `03:9840` | `019840` | 8/8 | 3 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:9860`](../native-code/x3/x3-shared-039815.md) | `03:9860` | `019860` | 8/8 | 3 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:9885`](../native-code/x3/x3-shared-039815.md) | `03:9885` | `019885` | 8/8 | 3 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:989C`](../native-code/x3/x3-shared-039815.md) | `03:989C` | `01989C` | 8/8 | 2 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:98A1`](../native-code/x3/x3-shared-039815.md) | `03:98A1` | `0198A1` | 8/8 | 1 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:98A5`](../native-code/x3/x3-shared-039815.md) | `03:98A5` | `0198A5` | 8/8 | 3 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |
| X3 | [`03:98C4`](../native-code/x3/x3-shared-039815.md) | `03:98C4` | `0198C4` | 8/8 | 1 | — | Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals |

## Hell Crusher projectile capacity and failed launch

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`3C:A8E1`](../native-code/x3/x3-shared-3ca8e1.md) | `3C:A8E1` | `1E28E1` | 8/8 | 2 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`3C:A8E7`](../native-code/x3/x3-shared-3ca8e1.md) | `3C:A8E7` | `1E28E7` | 8/16 | 2 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`3C:A937`](../native-code/x3/x3-shared-3ca8e1.md) | `3C:A937` | `1E2937` | 8/16 | 2 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`3C:A45D`](../native-code/x3/x3-shared-3ca8e1.md) | `3C:A45D` | `1E245D` | 8/8 | 1 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`3C:A47A`](../native-code/x3/x3-shared-3ca8e1.md) | `3C:A47A` | `1E247A` | 8/8 | 1 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`3C:A2CD`](../native-code/x3/x3-shared-3ca8e1.md) | `3C:A2CD` | `1E22CD` | 8/8 | 1 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`02:D8DE`](../native-code/x3/x3-shared-3ca8e1.md) | `02:D8DE` | `0158DE` | 8/16 | 2 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`02:D8F3`](../native-code/x3/x3-shared-3ca8e1.md) | `02:D8F3` | `0158F3` | 16/16 | 2 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |
| X3 | [`02:D8F8`](../native-code/x3/x3-shared-3ca8e1.md) | `02:D8F8` | `0158F8` | 16/16 | 1 | — | Hell Crusher consumes the launch marker even when all eight projectile records are occupied |

## Pararoid assembly, terrain queries and handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:C823`](../native-code/x2/x2-shared-01c8b7.md) | `01:C823` | `00C823` | 8/8 | 2 | — | Pararoid S-38 pulse gates, transformation, flight and off-center landing |
| X2 | [`01:C834`](../native-code/x2/x2-shared-01c8b7.md) | `01:C834` | `00C834` | 8/8 | 2 | — | Pararoid S-38 pulse gates, transformation, flight and off-center landing |
| X2 | [`01:C86A`](../native-code/x2/x2-shared-01c8b7.md) | `01:C86A` | `00C86A` | 8/8 | 2 | — | Pararoid S-38 pulse gates, transformation, flight and off-center landing |
| X2 | [`01:C8B7`](../native-code/x2/x2-shared-01c8b7.md) | `01:C8B7` | `00C8B7` | 8/8 | 1 | — | Pararoid S-38 pulse gates, transformation, flight and off-center landing |
| X2 | [`01:C8CE`](../native-code/x2/x2-shared-01c8b7.md) | `01:C8CE` | `00C8CE` | 8/8 | 1 | — | Pararoid S-38 pulse gates, transformation, flight and off-center landing |
| X2 | [`01:C8ED`](../native-code/x2/x2-shared-01c8b7.md) | `01:C8ED` | `00C8ED` | 8/8 | 1 | — | Pararoid S-38 pulse gates, transformation, flight and off-center landing |
| X2 | [`01:C906`](../native-code/x2/x2-shared-01c8b7.md) | `01:C906` | `00C906` | 8/8 | 1 | — | Pararoid S-38 pulse gates, transformation, flight and off-center landing |
| X2 | [`01:C666`](../native-code/x2/x2-shared-01c666.md) | `01:C666` | `00C666` | 8/8 | 2 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C682`](../native-code/x2/x2-shared-01c666.md) | `01:C682` | `00C682` | 8/8 | 1 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C69B`](../native-code/x2/x2-shared-01c666.md) | `01:C69B` | `00C69B` | 8/8 | 1 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C6C3`](../native-code/x2/x2-shared-01c666.md) | `01:C6C3` | `00C6C3` | 8/8 | 2 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C6EE`](../native-code/x2/x2-shared-01c666.md) | `01:C6EE` | `00C6EE` | 8/8 | 2 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C6FF`](../native-code/x2/x2-shared-01c666.md) | `01:C6FF` | `00C6FF` | 8/8 | 1 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C708`](../native-code/x2/x2-shared-01c666.md) | `01:C708` | `00C708` | 8/8 | 1 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C711`](../native-code/x2/x2-shared-01c666.md) | `01:C711` | `00C711` | 8/8 | 1 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C71A`](../native-code/x2/x2-shared-01c666.md) | `01:C71A` | `00C71A` | 8/8 | 1 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:C71D`](../native-code/x2/x2-shared-01c666.md) | `01:C71D` | `00C71D` | 8/8 | 1 | — | Pararoid S-38 chassis attachment and delayed pose selection |
| X2 | [`01:E32F`](../native-code/x2/x2-shared-01e32f.md) | `01:E32F` | `00E32F` | 8/8 | 2 | — | Wheel Gator room initialization between Cx4 clearing and command publication |

## Sigma Virus defeat clock and handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:D674`](../native-code/x2/x2-shared-2ad674.md) | `2A:D674` | `155674` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D766`](../native-code/x2/x2-shared-2ad674.md) | `2A:D766` | `155766` | 8/8 | 2 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D7E3`](../native-code/x2/x2-shared-2ad674.md) | `2A:D7E3` | `1557E3` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D806`](../native-code/x2/x2-shared-2ad674.md) | `2A:D806` | `155806` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D82D`](../native-code/x2/x2-shared-2ad674.md) | `2A:D82D` | `15582D` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D844`](../native-code/x2/x2-shared-2ad674.md) | `2A:D844` | `155844` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D853`](../native-code/x2/x2-shared-2ad674.md) | `2A:D853` | `155853` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D869`](../native-code/x2/x2-shared-2ad674.md) | `2A:D869` | `155869` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D25E`](../native-code/x2/x2-shared-2ad674.md) | `2A:D25E` | `15525E` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D297`](../native-code/x2/x2-shared-2ad674.md) | `2A:D297` | `155297` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:D2E0`](../native-code/x2/x2-shared-2ad674.md) | `2A:D2E0` | `1552E0` | 8/8 | 1 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |
| X2 | [`2A:DC1E`](../native-code/x2/x2-shared-2ad674.md) | `2A:DC1E` | `155C1E` | 8/8 | 4 | — | Sigma Virus defeat, nonzero palette gate and final progression handoff |

## Runtime map inspection, materials and upload

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:874C`](../native-code/x3/x3-shared-03874c.md) | `03:874C` | `01874C` | 8/8 | 5 | — | Map inspection, optional setup, display bridge and label queue |
| X3 | [`03:88C1`](../native-code/x3/x3-shared-0388c1.md) | `03:88C1` | `0188C1` | 8/8 | 3 | — | Map inspection, signed row alignment, map and material views |
| X3 | [`03:8B1B`](../native-code/x3/x3-shared-038b1b.md) | `03:8B1B` | `018B1B` | 8/8 | 6 | — | Map inspection, previous point, new cursor and shared map writes |
| X3 | [`00:D75E`](../native-code/x3/x3-shared-03874c.md) | `00:D75E` | `00575E` | 8/8 | 5 | — | Map inspection, optional setup, display bridge and label queue |
| X3 | [`03:87B6`](../native-code/x3/x3-shared-03874c.md) | `03:87B6` | `0187B6` | 8/8 | 6 | — | Map inspection, optional setup, display bridge and label queue |
| X3 | [`03:8C38`](../native-code/x3/x3-shared-038b1b.md) | `03:8C38` | `018C38` | 8/8 | 8 | — | Map inspection, previous point, new cursor and shared map writes |
| X3 | [`03:892C`](../native-code/x3/x3-shared-0388c1.md) | `03:892C` | `01892C` | 8/8 | 2 | — | Map inspection, signed row alignment, map and material views |
| X3 | [`03:89D8`](../native-code/x3/x3-shared-0388c1.md) | `03:89D8` | `0189D8` | 8/8 | 1 | — | Map inspection, signed row alignment, map and material views |
| X3 | [`03:8D0F`](../native-code/x3/x3-shared-0388c1.md) | `03:8D0F` | `018D0F` | 16/16 | 2 | — | Map inspection, signed row alignment, map and material views |
| X3 | [`03:8D53`](../native-code/x3/x3-shared-0388c1.md) | `03:8D53` | `018D53` | 8/8 | 3 | — | Map inspection, signed row alignment, map and material views |

## Chimera ejection and seven fragment requests

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`02:D9F4`](../native-code/x3/x3-shared-03a4d0.md) | `02:D9F4` | `0159F4` | 8/16 | 10 | — | Ride Armor destruction phases, release routes and effect attempts |
| X3 | [`00:DB17`](../native-code/x3/x3-shared-03a4d0.md) | `00:DB17` | `005B17` | 8/8 | 10 | — | Ride Armor destruction phases, release routes and effect attempts |
| X3 | [`00:F67C`](../native-code/x3/x3-shared-03a4d0.md) | `00:F67C` | `00767C` | 8/8 | 10 | — | Ride Armor destruction phases, release routes and effect attempts |
| X3 | [`02:FD5D`](../native-code/x3/x3-shared-03a4d0.md) | `02:FD5D` | `017D5D` | 8/16 | 10 | — | Ride Armor destruction phases, release routes and effect attempts |
| X3 | [`04:B97C`](../native-code/x3/x3-shared-03a4d0.md) | `04:B97C` | `02397C` | 16/16 | 10 | — | Ride Armor destruction phases, release routes and effect attempts |

## Giga Crush compact window producers and hardware writes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:C310`](../native-code/x2/x2-shared-07c34d.md) | `07:C310` | `03C310` | 8/8 | 1 | — | Compact Giga Crush windows from live room writers and Bubble Crab shield release |
| X2 | [`07:C33F`](../native-code/x2/x2-shared-07c34d.md) | `07:C33F` | `03C33F` | 8/8 | 1 | — | Compact Giga Crush windows from live room writers and Bubble Crab shield release |
| X2 | [`07:C34D`](../native-code/x2/x2-shared-07c34d.md) | `07:C34D` | `03C34D` | 8/8 | 1 | — | Compact Giga Crush windows from live room writers and Bubble Crab shield release |
| X2 | [`08:9E96`](../native-code/x2/x2-shared-07c34d.md) | `08:9E96` | `041E96` | 8/8 | 4 | — | Compact Giga Crush windows from live room writers and Bubble Crab shield release |
| X2 | [`08:A012`](../native-code/x2/x2-shared-07c34d.md) | `08:A012` | `042012` | 8/8 | 4 | — | Compact Giga Crush windows from live room writers and Bubble Crab shield release |
| X2 | [`08:A0BD`](../native-code/x2/x2-shared-07c34d.md) | `08:A0BD` | `0420BD` | 8/8 | 4 | — | Compact Giga Crush windows from live room writers and Bubble Crab shield release |
| X2 | [`7E:2109`](../native-code/x2/x2-shared-07c34d.md) | `08:8109` | `040109` | 8/16 | 4 | — | Compact Giga Crush windows from live room writers and Bubble Crab shield release |

## Ride Chaser boarding, jump and drop timing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`02:A0B1`](../native-code/x2/x2-shared-02a0b1.md) | `02:A0B1` | `0120B1` | 8/8 | 5 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A0D3`](../native-code/x2/x2-shared-02a0b1.md) | `02:A0D3` | `0120D3` | 8/8 | 6 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A0DC`](../native-code/x2/x2-shared-02a0b1.md) | `02:A0DC` | `0120DC` | 8/8 | 6 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A13E`](../native-code/x2/x2-shared-02a0b1.md) | `02:A13E` | `01213E` | 8/8 | 4 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A48D`](../native-code/x2/x2-shared-02a0b1.md) | `02:A48D` | `01248D` | 8/8 | 5 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A49F`](../native-code/x2/x2-shared-02a0b1.md) | `02:A49F` | `01249F` | 8/8 | 5 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A4A8`](../native-code/x2/x2-shared-02a0b1.md) | `02:A4A8` | `0124A8` | 8/8 | 5 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A643`](../native-code/x2/x2-shared-02a0b1.md) | `02:A643` | `012643` | 8/8 | 6 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A796`](../native-code/x2/x2-shared-02a0b1.md) | `02:A796` | `012796` | 8/8 | 6 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A7AD`](../native-code/x2/x2-shared-02a0b1.md) | `02:A7AD` | `0127AD` | 8/8 | 6 | — | Ride Chaser post-action terrain pass, rider synchronization and blink gates |
| X2 | [`02:A1A4`](../native-code/x2/x2-shared-02a1a4.md) | `02:A1A4` | `0121A4` | 8/8 | 3 | — | Ride Chaser ascent, landing lag and direction-sensitive turn braking |
| X2 | [`02:A1F0`](../native-code/x2/x2-shared-02a1a4.md) | `02:A1F0` | `0121F0` | 8/8 | 1 | — | Ride Chaser ascent, landing lag and direction-sensitive turn braking |
| X2 | [`02:A258`](../native-code/x2/x2-shared-02a1a4.md) | `02:A258` | `012258` | 8/8 | 1 | — | Ride Chaser ascent, landing lag and direction-sensitive turn braking |
| X2 | [`02:A61E`](../native-code/x2/x2-shared-02a1a4.md) | `02:A61E` | `01261E` | 8/8 | 2 | — | Ride Chaser ascent, landing lag and direction-sensitive turn braking |

## Intro actor 13, Mecha Arm, Scrambler and Rightod

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`02:B5F7`](../native-code/x2/x2-shared-02b5f7.md) | `02:B5F7` | `0135F7` | 8/8 | 1 | — | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target |
| X2 | [`02:B612`](../native-code/x2/x2-shared-02b5f7.md) | `02:B612` | `013612` | 8/8 | 1 | — | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target |
| X2 | [`02:B65A`](../native-code/x2/x2-shared-02b5f7.md) | `02:B65A` | `01365A` | 8/8 | 2 | — | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target |
| X2 | [`02:B68F`](../native-code/x2/x2-shared-02b5f7.md) | `02:B68F` | `01368F` | 8/8 | 2 | — | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target |
| X2 | [`02:B71E`](../native-code/x2/x2-shared-02b5f7.md) | `02:B71E` | `01371E` | 8/8 | 1 | — | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target |
| X2 | [`02:B73D`](../native-code/x2/x2-shared-02b5f7.md) | `02:B73D` | `01373D` | 8/8 | 1 | — | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target |
| X2 | [`02:B76E`](../native-code/x2/x2-shared-02b5f7.md) | `02:B76E` | `01376E` | 8/8 | 1 | — | Opening actor $13, Scrambler conversion and the alternative Mecha Arm target |
| X2 | [`02:B7A4`](../native-code/x2/x2-shared-02b7a4.md) | `02:B7A4` | `0137A4` | 8/8 | 2 | — | Opening actor $13 terrain impact, ten fragment reservations and retirement |
| X2 | [`02:B793`](../native-code/x2/x2-shared-02b7a4.md) | `02:B793` | `013793` | 8/8 | 1 | — | Opening actor $13 terrain impact, ten fragment reservations and retirement |
| X2 | [`02:B7AF`](../native-code/x2/x2-shared-02b7a4.md) | `02:B7AF` | `0137AF` | 8/8 | 3 | — | Opening actor $13 terrain impact, ten fragment reservations and retirement |
| X2 | [`02:B7B3`](../native-code/x2/x2-shared-02b7a4.md) | `02:B7B3` | `0137B3` | 8/8 | 3 | — | Opening actor $13 terrain impact, ten fragment reservations and retirement |
| X2 | [`02:B809`](../native-code/x2/x2-shared-02b7a4.md) | `02:B809` | `013809` | 8/8 | 2 | — | Opening actor $13 terrain impact, ten fragment reservations and retirement |
| X2 | [`02:C289`](../native-code/x2/x2-shared-02c289.md) | `02:C289` | `014289` | 8/8 | 3 | — | Rightod hunting timer, direction words and weather transitions |
| X2 | [`02:C203`](../native-code/x2/x2-shared-02c289.md) | `02:C203` | `014203` | 8/8 | 2 | — | Rightod hunting timer, direction words and weather transitions |
| X2 | [`02:C227`](../native-code/x2/x2-shared-02c289.md) | `02:C227` | `014227` | 8/8 | 2 | — | Rightod hunting timer, direction words and weather transitions |
| X2 | [`02:C25C`](../native-code/x2/x2-shared-02c289.md) | `02:C25C` | `01425C` | 8/8 | 2 | — | Rightod hunting timer, direction words and weather transitions |
| X2 | [`02:C2BB`](../native-code/x2/x2-shared-02c289.md) | `02:C2BB` | `0142BB` | 8/8 | 2 | — | Rightod hunting timer, direction words and weather transitions |
| X2 | [`02:C317`](../native-code/x2/x2-shared-02c289.md) | `02:C317` | `014317` | 8/8 | 1 | — | Rightod hunting timer, direction words and weather transitions |
| X2 | [`02:C352`](../native-code/x2/x2-shared-02c289.md) | `02:C352` | `014352` | 8/8 | 1 | — | Rightod hunting timer, direction words and weather transitions |
| X2 | [`02:C59A`](../native-code/x2/x2-shared-02c289.md) | `02:C59A` | `01459A` | 16/8 | 3 | — | Rightod hunting timer, direction words and weather transitions |

## Ride armor return to station and centering

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:9F6E`](../native-code/x3/x3-shared-039f6e.md) | `03:9F6E` | `019F6E` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:9F87`](../native-code/x3/x3-shared-039f6e.md) | `03:9F87` | `019F87` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:9FB0`](../native-code/x3/x3-shared-039f6e.md) | `03:9FB0` | `019FB0` | 8/8 | 1 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:9FBE`](../native-code/x3/x3-shared-039f6e.md) | `03:9FBE` | `019FBE` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:9FD7`](../native-code/x3/x3-shared-039f6e.md) | `03:9FD7` | `019FD7` | 8/8 | 1 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:9FF3`](../native-code/x3/x3-shared-039f6e.md) | `03:9FF3` | `019FF3` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A00E`](../native-code/x3/x3-shared-039f6e.md) | `03:A00E` | `01A00E` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A01B`](../native-code/x3/x3-shared-039f6e.md) | `03:A01B` | `01A01B` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A02D`](../native-code/x3/x3-shared-039f6e.md) | `03:A02D` | `01A02D` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A038`](../native-code/x3/x3-shared-039f6e.md) | `03:A038` | `01A038` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A064`](../native-code/x3/x3-shared-039f6e.md) | `03:A064` | `01A064` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A080`](../native-code/x3/x3-shared-039f6e.md) | `03:A080` | `01A080` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A0A3`](../native-code/x3/x3-shared-039f6e.md) | `03:A0A3` | `01A0A3` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A0AD`](../native-code/x3/x3-shared-039f6e.md) | `03:A0AD` | `01A0AD` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A0C6`](../native-code/x3/x3-shared-039f6e.md) | `03:A0C6` | `01A0C6` | 8/8 | 2 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A0F5`](../native-code/x3/x3-shared-039f6e.md) | `03:A0F5` | `01A0F5` | 8/8 | 1 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A10C`](../native-code/x3/x3-shared-039f6e.md) | `03:A10C` | `01A10C` | 8/8 | 3 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:A121`](../native-code/x3/x3-shared-039f6e.md) | `03:A121` | `01A121` | 8/8 | 3 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:D7CE`](../native-code/x3/x3-shared-039f6e.md) | `03:D7CE` | `01D7CE` | 8/8 | 1 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`03:D804`](../native-code/x3/x3-shared-039f6e.md) | `03:D804` | `01D804` | 8/8 | 1 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`04:D24B`](../native-code/x3/x3-shared-039f6e.md) | `04:D24B` | `02524B` | 16/8 | 3 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |
| X3 | [`04:D289`](../native-code/x3/x3-shared-039f6e.md) | `04:D289` | `025289` | 8/8 | 3 | — | Ride Armor centering walks or leaps toward a whole-pixel goal |

## Chimera airborne and dashing punches

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:9ADA`](../native-code/x3/x3-shared-039ada.md) | `03:9ADA` | `019ADA` | 8/8 | 4 | — | Air punch preserves facing and can keep a live weapon on landing |
| X3 | [`03:9AF2`](../native-code/x3/x3-shared-039ada.md) | `03:9AF2` | `019AF2` | 8/8 | 4 | — | Air punch preserves facing and can keep a live weapon on landing |
| X3 | [`03:9AFF`](../native-code/x3/x3-shared-039ada.md) | `03:9AFF` | `019AFF` | 8/8 | 4 | — | Air punch preserves facing and can keep a live weapon on landing |
| X3 | [`03:9B0B`](../native-code/x3/x3-shared-039ada.md) | `03:9B0B` | `019B0B` | 8/8 | 4 | — | Air punch preserves facing and can keep a live weapon on landing |
| X3 | [`03:9B24`](../native-code/x3/x3-shared-039ada.md) | `03:9B24` | `019B24` | 8/8 | 4 | — | Air punch preserves facing and can keep a live weapon on landing |
| X3 | [`03:9B35`](../native-code/x3/x3-shared-039ada.md) | `03:9B35` | `019B35` | 8/8 | 4 | — | Air punch preserves facing and can keep a live weapon on landing |
| X3 | [`03:A371`](../native-code/x3/x3-shared-039ada.md) | `03:A371` | `01A371` | 8/8 | 4 | — | Air punch preserves facing and can keep a live weapon on landing |
| X3 | [`03:9C28`](../native-code/x3/x3-shared-039c28.md) | `03:9C28` | `019C28` | 8/8 | 4 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |
| X3 | [`03:9C4F`](../native-code/x3/x3-shared-039c28.md) | `03:9C4F` | `019C4F` | 8/8 | 4 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |
| X3 | [`03:9C67`](../native-code/x3/x3-shared-039c28.md) | `03:9C67` | `019C67` | 8/8 | 3 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |
| X3 | [`03:9C72`](../native-code/x3/x3-shared-039c28.md) | `03:9C72` | `019C72` | 8/8 | 4 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |
| X3 | [`03:9C80`](../native-code/x3/x3-shared-039c28.md) | `03:9C80` | `019C80` | 8/8 | 1 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |
| X3 | [`03:9CA7`](../native-code/x3/x3-shared-039c28.md) | `03:9CA7` | `019CA7` | 8/8 | 1 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |
| X3 | [`03:9CBF`](../native-code/x3/x3-shared-039c28.md) | `03:9CBF` | `019CBF` | 8/8 | 1 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |
| X3 | [`03:9CCA`](../native-code/x3/x3-shared-039c28.md) | `03:9CCA` | `019CCA` | 8/8 | 1 | — | A dash strike consumes its remaining dash even at rest and keeps the step on exit |

## Health refill command order across games

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:D8E8`](../native-code/x3/x3-shared-01d6cc.md) | `01:D8E8` | `00D8E8` | 8/8 | 2 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D8ED`](../native-code/x3/x3-shared-01d6cc.md) | `01:D8ED` | `00D8ED` | 8/8 | 2 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D8EF`](../native-code/x3/x3-shared-01d6cc.md) | `01:D8EF` | `00D8EF` | 8/8 | 2 | — | Placed health recovery from launch through contact, belt release and slot reuse |
| X3 | [`01:D8F3`](../native-code/x3/x3-shared-01d6cc.md) | `01:D8F3` | `00D8F3` | 8/8 | 2 | — | Placed health recovery from launch through contact, belt release and slot reuse |

## Cold boot jobs and the first intro DMA request

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:81E2`](../native-code/x3/x3-shared-0081e2.md) | `00:81E2` | `0001E2` | 8/8 | 2 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:8204`](../native-code/x3/x3-shared-0081e2.md) | `00:8204` | `000204` | 8/8 | 2 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:8281`](../native-code/x3/x3-shared-0081e2.md) | `00:8281` | `000281` | 8/8 | 3 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:829A`](../native-code/x3/x3-shared-0081e2.md) | `00:829A` | `00029A` | 8/8 | 1 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:88C4`](../native-code/x3/x3-shared-0081e2.md) | `00:88C4` | `0008C4` | 8/8 | 2 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:9149`](../native-code/x3/x3-shared-0081e2.md) | `00:9149` | `001149` | 8/8 | 1 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:9ACA`](../native-code/x3/x3-shared-0081e2.md) | `00:9ACA` | `001ACA` | 8/8 | 1 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:A295`](../native-code/x3/x3-shared-0081e2.md) | `00:A295` | `002295` | 8/8 | 1 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:B4B2`](../native-code/x3/x3-shared-0081e2.md) | `00:B4B2` | `0034B2` | 16/16 | 2 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:B812`](../native-code/x3/x3-shared-0081e2.md) | `00:B812` | `003812` | 8/16 | 2 | — | Cold task continuation and the first stage-zero DMA source |
| X3 | [`00:832C`](../native-code/x3/x3-shared-00832c.md) | `00:832C` | `00032C` | 8/8 | 3 | — | Opening palette sequence and the interrupted index push |
| X3 | [`00:834E`](../native-code/x3/x3-shared-00832c.md) | `00:834E` | `00034E` | 8/8 | 3 | — | Opening palette sequence and the interrupted index push |
| X3 | [`00:8357`](../native-code/x3/x3-shared-00832c.md) | `00:8357` | `000357` | 8/8 | 3 | — | Opening palette sequence and the interrupted index push |
| X3 | [`00:8385`](../native-code/x3/x3-shared-00832c.md) | `00:8385` | `000385` | 8/8 | 3 | — | Opening palette sequence and the interrupted index push |
| X3 | [`00:83A2`](../native-code/x3/x3-shared-00832c.md) | `00:83A2` | `0003A2` | 8/8 | 3 | — | Opening palette sequence and the interrupted index push |
| X3 | [`00:83BD`](../native-code/x3/x3-shared-00832c.md) | `00:83BD` | `0003BD` | 8/8 | 3 | — | Opening palette sequence and the interrupted index push |
| X3 | [`00:D8D2`](../native-code/x3/x3-shared-00d8d2.md) | `00:D8D2` | `0058D2` | 8/8 | 2 | — | Startup probes the cartridge mapping before selecting the diagnostic |
| X3 | [`00:D8E7`](../native-code/x3/x3-shared-00d8d2.md) | `00:D8E7` | `0058E7` | 8/8 | 2 | — | Startup probes the cartridge mapping before selecting the diagnostic |
| X3 | [`00:D8FA`](../native-code/x3/x3-shared-00d8d2.md) | `00:D8FA` | `0058FA` | 8/8 | 2 | — | Startup probes the cartridge mapping before selecting the diagnostic |
| X3 | [`00:D943`](../native-code/x3/x3-shared-00d8d2.md) | `00:D943` | `005943` | 8/8 | 2 | — | Startup probes the cartridge mapping before selecting the diagnostic |
| X3 | [`05:F800`](../native-code/x3/x3-shared-05f800.md) | `05:F800` | `02F800` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F835`](../native-code/x3/x3-shared-05f800.md) | `05:F835` | `02F835` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F84E`](../native-code/x3/x3-shared-05f800.md) | `05:F84E` | `02F84E` | 8/8 | 3 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F869`](../native-code/x3/x3-shared-05f800.md) | `05:F869` | `02F869` | 8/8 | 3 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F887`](../native-code/x3/x3-shared-05f800.md) | `05:F887` | `02F887` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F89B`](../native-code/x3/x3-shared-05f800.md) | `05:F89B` | `02F89B` | 8/8 | 3 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F8B7`](../native-code/x3/x3-shared-05f800.md) | `05:F8B7` | `02F8B7` | 8/8 | 3 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F8F4`](../native-code/x3/x3-shared-05f800.md) | `05:F8F4` | `02F8F4` | 8/8 | 3 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F93A`](../native-code/x3/x3-shared-05f800.md) | `05:F93A` | `02F93A` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:F9FA`](../native-code/x3/x3-shared-05f800.md) | `05:F9FA` | `02F9FA` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:FA2A`](../native-code/x3/x3-shared-05f800.md) | `05:FA2A` | `02FA2A` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:FA62`](../native-code/x3/x3-shared-05f800.md) | `05:FA62` | `02FA62` | 8/8 | 3 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:FA7A`](../native-code/x3/x3-shared-05f800.md) | `05:FA7A` | `02FA7A` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:FAD9`](../native-code/x3/x3-shared-05f800.md) | `05:FAD9` | `02FAD9` | 8/8 | 2 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |
| X3 | [`05:FAE2`](../native-code/x3/x3-shared-05f800.md) | `05:FAE2` | `02FAE2` | 8/8 | 3 | — | Ordinary CX4 startup diagnostics and their WRAM boundaries |

## Rabbit Ride Armor boarding, damage, hover and automatic ejection

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:807A`](../native-code/x2/x2-shared-03807a.md) | `03:807A` | `01807A` | 8/8 | 7 | — | Rabbit Ride Armor active loop, hit response and delayed bounds |
| X2 | [`03:80E3`](../native-code/x2/x2-shared-03807a.md) | `03:80E3` | `0180E3` | 8/8 | 6 | — | Rabbit Ride Armor active loop, hit response and delayed bounds |
| X2 | [`03:8106`](../native-code/x2/x2-shared-03807a.md) | `03:8106` | `018106` | 8/8 | 7 | — | Rabbit Ride Armor active loop, hit response and delayed bounds |
| X2 | [`03:8128`](../native-code/x2/x2-shared-038128.md) | `03:8128` | `018128` | 8/8 | 6 | — | Rabbit Ride Armor boarding, exit, free fall and finite hover |
| X2 | [`03:84CC`](../native-code/x2/x2-shared-038128.md) | `03:84CC` | `0184CC` | 8/8 | 5 | — | Rabbit Ride Armor boarding, exit, free fall and finite hover |
| X2 | [`03:84F7`](../native-code/x2/x2-shared-038128.md) | `03:84F7` | `0184F7` | 8/8 | 6 | — | Rabbit Ride Armor boarding, exit, free fall and finite hover |
| X2 | [`03:8569`](../native-code/x2/x2-shared-038128.md) | `03:8569` | `018569` | 8/8 | 6 | — | Rabbit Ride Armor boarding, exit, free fall and finite hover |
| X2 | [`03:8739`](../native-code/x2/x2-shared-038128.md) | `03:8739` | `018739` | 8/8 | 6 | — | Rabbit Ride Armor boarding, exit, free fall and finite hover |
| X2 | [`03:87B4`](../native-code/x2/x2-shared-038128.md) | `03:87B4` | `0187B4` | 8/8 | 2 | — | Rabbit Ride Armor boarding, exit, free fall and finite hover |
| X2 | [`03:899A`](../native-code/x2/x2-shared-03899a.md) | `03:899A` | `01899A` | 8/8 | 7 | — | Rabbit Ride Armor terminal flashes, forced ejection and retirement |
| X2 | [`03:89B3`](../native-code/x2/x2-shared-03899a.md) | `03:89B3` | `0189B3` | 8/8 | 8 | — | Rabbit Ride Armor terminal flashes, forced ejection and retirement |
| X2 | [`03:89BE`](../native-code/x2/x2-shared-03899a.md) | `03:89BE` | `0189BE` | 8/8 | 2 | — | Rabbit Ride Armor terminal flashes, forced ejection and retirement |
| X2 | [`03:89EC`](../native-code/x2/x2-shared-03899a.md) | `03:89EC` | `0189EC` | 8/8 | 2 | — | Rabbit Ride Armor terminal flashes, forced ejection and retirement |
| X2 | [`03:8A2D`](../native-code/x2/x2-shared-03807a.md) | `03:8A2D` | `018A2D` | 8/8 | 7 | — | Rabbit Ride Armor active loop, hit response and delayed bounds |
| X2 | [`03:8BFF`](../native-code/x2/x2-shared-038128.md) | `03:8BFF` | `018BFF` | 8/8 | 5 | — | Rabbit Ride Armor boarding, exit, free fall and finite hover |

## Rabbit Ride Armor movement, dashes, strikes and charge

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:818F`](../native-code/x2/x2-shared-03818f.md) | `03:818F` | `01818F` | 8/8 | 4 | — | Rabbit Ride Armor walking, jump priority and ordinary armor strikes |
| X2 | [`03:8277`](../native-code/x2/x2-shared-03818f.md) | `03:8277` | `018277` | 8/8 | 2 | — | Rabbit Ride Armor walking, jump priority and ordinary armor strikes |
| X2 | [`03:830D`](../native-code/x2/x2-shared-03818f.md) | `03:830D` | `01830D` | 8/8 | 1 | — | Rabbit Ride Armor walking, jump priority and ordinary armor strikes |
| X2 | [`03:8378`](../native-code/x2/x2-shared-03818f.md) | `03:8378` | `018378` | 8/8 | 3 | — | Rabbit Ride Armor walking, jump priority and ordinary armor strikes |
| X2 | [`03:83C9`](../native-code/x2/x2-shared-0383c9.md) | `03:83C9` | `0183C9` | 8/8 | 4 | — | Rabbit Ride Armor dash arbitration, continuation and dash punch |
| X2 | [`03:8496`](../native-code/x2/x2-shared-0383c9.md) | `03:8496` | `018496` | 8/8 | 3 | — | Rabbit Ride Armor dash arbitration, continuation and dash punch |
| X2 | [`03:8634`](../native-code/x2/x2-shared-038634.md) | `03:8634` | `018634` | 8/8 | 3 | — | Rabbit Ride Armor charge latch and the two charged release routes |
| X2 | [`03:8691`](../native-code/x2/x2-shared-038634.md) | `03:8691` | `018691` | 8/8 | 2 | — | Rabbit Ride Armor charge latch and the two charged release routes |
| X2 | [`03:86DC`](../native-code/x2/x2-shared-038634.md) | `03:86DC` | `0186DC` | 8/8 | 2 | — | Rabbit Ride Armor charge latch and the two charged release routes |
| X2 | [`03:88A2`](../native-code/x2/x2-shared-0383c9.md) | `03:88A2` | `0188A2` | 8/8 | 5 | — | Rabbit Ride Armor dash arbitration, continuation and dash punch |
| X2 | [`03:8902`](../native-code/x2/x2-shared-0383c9.md) | `03:8902` | `018902` | 8/8 | 5 | — | Rabbit Ride Armor dash arbitration, continuation and dash punch |
| X2 | [`03:8C98`](../native-code/x2/x2-shared-038634.md) | `03:8C98` | `018C98` | 8/8 | 5 | — | Rabbit Ride Armor charge latch and the two charged release routes |
| X2 | [`03:8CD3`](../native-code/x2/x2-shared-0383c9.md) | `03:8CD3` | `018CD3` | 8/8 | 6 | — | Rabbit Ride Armor dash arbitration, continuation and dash punch |

## Sea Canthller searchlight camera, acquisition and release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:91B2`](../native-code/x2/x2-shared-0391b2.md) | `03:91B2` | `0191B2` | 8/8 | 8 | — | Sea Canthller searchlight dispatch, exclusion boxes and rearming |
| X2 | [`03:91BF`](../native-code/x2/x2-shared-0391b2.md) | `03:91BF` | `0191BF` | 8/8 | 6 | — | Sea Canthller searchlight dispatch, exclusion boxes and rearming |
| X2 | [`03:91F9`](../native-code/x2/x2-shared-0391b2.md) | `03:91F9` | `0191F9` | 8/8 | 5 | — | Sea Canthller searchlight dispatch, exclusion boxes and rearming |
| X2 | [`03:92B1`](../native-code/x2/x2-shared-0391b2.md) | `03:92B1` | `0192B1` | 8/8 | 4 | — | Sea Canthller searchlight dispatch, exclusion boxes and rearming |
| X2 | [`03:9375`](../native-code/x2/x2-shared-0391b2.md) | `03:9375` | `019375` | 8/8 | 1 | — | Sea Canthller searchlight dispatch, exclusion boxes and rearming |
| X2 | [`03:94BD`](../native-code/x2/x2-shared-0391b2.md) | `03:94BD` | `0194BD` | 8/8 | 5 | — | Sea Canthller searchlight dispatch, exclusion boxes and rearming |
| X2 | [`03:9561`](../native-code/x2/x2-shared-0391b2.md) | `03:9561` | `019561` | 8/8 | 7 | — | Sea Canthller searchlight dispatch, exclusion boxes and rearming |
| X2 | [`03:924F`](../native-code/x2/x2-shared-03924f.md) | `03:924F` | `01924F` | 8/8 | 4 | — | Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs |
| X2 | [`03:9267`](../native-code/x2/x2-shared-03924f.md) | `03:9267` | `019267` | 8/8 | 4 | — | Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs |
| X2 | [`03:94E6`](../native-code/x2/x2-shared-03924f.md) | `03:94E6` | `0194E6` | 8/8 | 4 | — | Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs |
| X2 | [`03:9508`](../native-code/x2/x2-shared-03924f.md) | `03:9508` | `019508` | 8/8 | 5 | — | Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs |
| X2 | [`03:9596`](../native-code/x2/x2-shared-03924f.md) | `03:9596` | `019596` | 8/8 | 6 | — | Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs |
| X2 | [`03:9331`](../native-code/x2/x2-shared-039331.md) | `03:9331` | `019331` | 8/8 | 4 | — | Sea Canthller narrow hit, second reversal and body release |
| X2 | [`03:934B`](../native-code/x2/x2-shared-039331.md) | `03:934B` | `01934B` | 8/8 | 3 | — | Sea Canthller narrow hit, second reversal and body release |
| X2 | [`03:952F`](../native-code/x2/x2-shared-039331.md) | `03:952F` | `01952F` | 8/8 | 4 | — | Sea Canthller narrow hit, second reversal and body release |

## Ride Armor station handoff and player action 2E

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:95A6`](../native-code/x3/x3-shared-0395a6.md) | `03:95A6` | `0195A6` | 8/8 | 3 | — | Station replacement, mounting and model-specific initialization |
| X3 | [`03:95C9`](../native-code/x3/x3-shared-0395a6.md) | `03:95C9` | `0195C9` | 8/8 | 3 | — | Station replacement, mounting and model-specific initialization |
| X3 | [`03:95CE`](../native-code/x3/x3-shared-0395a6.md) | `03:95CE` | `0195CE` | 8/8 | 3 | — | Station replacement, mounting and model-specific initialization |
| X3 | [`03:9546`](../native-code/x3/x3-shared-039546.md) | `03:9546` | `019546` | 8/8 | 2 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |
| X3 | [`03:9561`](../native-code/x3/x3-shared-039546.md) | `03:9561` | `019561` | 8/8 | 1 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |
| X3 | [`03:9569`](../native-code/x3/x3-shared-039546.md) | `03:9569` | `019569` | 8/8 | 1 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |
| X3 | [`03:9571`](../native-code/x3/x3-shared-039546.md) | `03:9571` | `019571` | 8/8 | 1 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |
| X3 | [`03:9579`](../native-code/x3/x3-shared-039546.md) | `03:9579` | `019579` | 8/8 | 1 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |
| X3 | [`03:9581`](../native-code/x3/x3-shared-039546.md) | `03:9581` | `019581` | 8/8 | 2 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |
| X3 | [`03:958D`](../native-code/x3/x3-shared-039546.md) | `03:958D` | `01958D` | 8/8 | 2 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |
| X3 | [`03:95A0`](../native-code/x3/x3-shared-039546.md) | `03:95A0` | `0195A0` | 8/8 | 2 | — | Unproven vehicle action $2E cycles paired images and offsets the pilot |

## Ride Armor slope sampling, ice retention and horizontal motion

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:C627`](../native-code/x3/x3-shared-04c627.md) | `04:C627` | `024627` | 8/16 | 5 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C63F`](../native-code/x3/x3-shared-04c627.md) | `04:C63F` | `02463F` | 8/16 | 3 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C65A`](../native-code/x3/x3-shared-04c627.md) | `04:C65A` | `02465A` | 8/16 | 5 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C68B`](../native-code/x3/x3-shared-04c627.md) | `04:C68B` | `02468B` | 16/16 | 5 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C6AB`](../native-code/x3/x3-shared-04c627.md) | `04:C6AB` | `0246AB` | 8/16 | 4 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C6BD`](../native-code/x3/x3-shared-04c627.md) | `04:C6BD` | `0246BD` | 8/16 | 3 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C6CA`](../native-code/x3/x3-shared-04c627.md) | `04:C6CA` | `0246CA` | 8/16 | 4 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C6F6`](../native-code/x3/x3-shared-04c627.md) | `04:C6F6` | `0246F6` | 16/16 | 4 | — | Four half slopes, strict depth and separate horizontal effects |
| X3 | [`04:C719`](../native-code/x3/x3-shared-04c719.md) | `04:C719` | `024719` | 8/16 | 6 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C71D`](../native-code/x3/x3-shared-04c719.md) | `04:C71D` | `02471D` | 8/16 | 5 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C721`](../native-code/x3/x3-shared-04c719.md) | `04:C721` | `024721` | 8/16 | 3 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C725`](../native-code/x3/x3-shared-04c719.md) | `04:C725` | `024725` | 8/16 | 3 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C727`](../native-code/x3/x3-shared-04c719.md) | `04:C727` | `024727` | 8/16 | 6 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C78D`](../native-code/x3/x3-shared-04c719.md) | `04:C78D` | `02478D` | 8/16 | 5 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C791`](../native-code/x3/x3-shared-04c719.md) | `04:C791` | `024791` | 8/16 | 4 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C795`](../native-code/x3/x3-shared-04c719.md) | `04:C795` | `024795` | 8/16 | 3 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C799`](../native-code/x3/x3-shared-04c719.md) | `04:C799` | `024799` | 8/16 | 3 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C79B`](../native-code/x3/x3-shared-04c719.md) | `04:C79B` | `02479B` | 8/16 | 5 | — | Eight quarter slopes and live transfer of downhill drift onto level ice |
| X3 | [`04:C7FF`](../native-code/x3/x3-shared-04c7ff.md) | `04:C7FF` | `0247FF` | 8/16 | 3 | — | Slope bases resample an upper cell and can recurse through several rows |
| X3 | [`04:C846`](../native-code/x3/x3-shared-04c7ff.md) | `04:C846` | `024846` | 16/16 | 2 | — | Slope bases resample an upper cell and can recurse through several rows |
| X3 | [`04:C86A`](../native-code/x3/x3-shared-04c7ff.md) | `04:C86A` | `02486A` | 16/16 | 2 | — | Slope bases resample an upper cell and can recurse through several rows |
| X3 | [`04:C87D`](../native-code/x3/x3-shared-04c7ff.md) | `04:C87D` | `02487D` | 8/16 | 2 | — | Slope bases resample an upper cell and can recurse through several rows |
| X3 | [`04:C88C`](../native-code/x3/x3-shared-04c7ff.md) | `04:C88C` | `02488C` | 8/16 | 1 | — | Slope bases resample an upper cell and can recurse through several rows |
| X3 | [`04:C892`](../native-code/x3/x3-shared-04c7ff.md) | `04:C892` | `024892` | 8/16 | 3 | — | Slope bases resample an upper cell and can recurse through several rows |
| X3 | [`04:C89C`](../native-code/x3/x3-shared-04c7ff.md) | `04:C89C` | `02489C` | 8/16 | 2 | — | Slope bases resample an upper cell and can recurse through several rows |

## Stage 03 water selection, BG3 placement and moving heights

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`02:E389`](../native-code/x2/x2-pool-f653-20.md) | `02:E389` | `016389` | 8/8 | 7 | — | BG3 waterline bands and duplicate suppression |
| X2 | [`04:D924`](../native-code/x2/x2-pool-f653-1c.md) | `04:D924` | `025924` | 8/8 | 4 | — | Bubble Crab creates small-slot ID $1C for a moving level and two transient variants |
| X2 | [`2A:F533`](../native-code/x2/x2-pool-f59a-10.md) | `2A:F533` | `157533` | 8/8 | 1 | — | Stage 03 waterline descent and camera hold |
| X2 | [`29:D30E`](../native-code/x2/x2-pool-f653-36.md) | `29:D30E` | `14D30E` | 8/8 | 1 | — | Stage $03 camera convergence and ID $36 handoff |

## Boss damage, alternate defeat paths and the victory handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:C250`](../native-code/x2/x2-shared-04c250.md) | `04:C250` | `024250` | 8/8 | 5 | — | Flame Stag airborne defeat and the two landing gates |
| X2 | [`04:C259`](../native-code/x2/x2-shared-04c250.md) | `04:C259` | `024259` | 8/8 | 4 | — | Flame Stag airborne defeat and the two landing gates |
| X2 | [`04:C294`](../native-code/x2/x2-shared-04c250.md) | `04:C294` | `024294` | 8/8 | 5 | — | Flame Stag airborne defeat and the two landing gates |
| X2 | [`07:BD4A`](../native-code/x2/x2-shared-07bd4a.md) | `07:BD4A` | `03BD4A` | 8/8 | 5 | — | Crystal Snail defeat, task publication and the eight stage clocks |
| X2 | [`07:C2EF`](../native-code/x2/x2-shared-07ca3d.md) | `07:C2EF` | `03C2EF` | 8/8 | 2 | — | Bubble Crab simultaneous contact, death pose and water shutdown |
| X2 | [`07:C30A`](../native-code/x2/x2-shared-07ca3d.md) | `07:C30A` | `03C30A` | 8/8 | 6 | — | Bubble Crab simultaneous contact, death pose and water shutdown |
| X2 | [`07:C360`](../native-code/x2/x2-shared-07ca3d.md) | `07:C360` | `03C360` | 8/8 | 6 | — | Bubble Crab simultaneous contact, death pose and water shutdown |
| X2 | [`07:CA3D`](../native-code/x2/x2-shared-07ca3d.md) | `07:CA3D` | `03CA3D` | 8/8 | 4 | — | Bubble Crab simultaneous contact, death pose and water shutdown |
| X2 | [`08:E9DD`](../native-code/x2/x2-shared-08e9e9.md) | `08:E9DD` | `0469DD` | 8/8 | 1 | — | Overdrive Ostrich damage, recoil and first defeat submission |
| X2 | [`08:E9E9`](../native-code/x2/x2-shared-08e9e9.md) | `08:E9E9` | `0469E9` | 8/8 | 5 | — | Overdrive Ostrich damage, recoil and first defeat submission |
| X2 | [`08:F089`](../native-code/x2/x2-shared-08e9e9.md) | `08:F089` | `047089` | 8/8 | 3 | — | Overdrive Ostrich damage, recoil and first defeat submission |
| X2 | [`29:890B`](../native-code/x2/x2-actor-4b.md) | `29:890B` | `14890B` | 8/16 | 4 | — | Morph Moth adult handoff, wing link, scatter, beam and defeat |
| X2 | [`04:9CE7`](../native-code/x2/x2-wire-sponge.md) | `04:9CE7` | `021CE7` | 8/8 | 4 | — | Wire Sponge attack choices and storm timing |
| X2 | [`04:C0C6`](../native-code/x2/x2-flame-stag.md) | `04:C0C6` | `0240C6` | 8/8 | 6 | — | Flame Stag combat dispatch, forced choices and recoil |
| X2 | [`04:ACB5`](../native-code/x2/x2-magna-centipede.md) | `04:ACB5` | `022CB5` | 8/8 | 4 | — | Magna Centipede event routing and attack selection |
| X2 | [`07:B630`](../native-code/x2/x2-crystal-snail.md) | `07:B630` | `03B630` | 8/8 | 6 | — | Crystal Snail shell recovery, kick dispatch and time gates |
| X2 | [`03:B806`](../native-code/x2/x2-actor-3c.md) | `03:B806` | `01B806` | 8/8 | 4 | — | Wheel Gator admission, combat and rematch routing |

## Stage 01 traversal, restart, door closure and palette programs

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:9B44`](../native-code/x3/x3-shared-009b44.md) | `00:9B44` | `001B44` | 8/8 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:9B5C`](../native-code/x3/x3-shared-009b44.md) | `00:9B5C` | `001B5C` | 8/8 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:9B72`](../native-code/x3/x3-shared-009b44.md) | `00:9B72` | `001B72` | 16/8 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:9C09`](../native-code/x3/x3-shared-009b44.md) | `00:9C09` | `001C09` | 8/8 | 2 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:9C40`](../native-code/x3/x3-shared-009b44.md) | `00:9C40` | `001C40` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:DE3A`](../native-code/x3/x3-shared-009b44.md) | `00:DE3A` | `005E3A` | 8/8 | 4 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:DED3`](../native-code/x3/x3-shared-009b44.md) | `00:DED3` | `005ED3` | 16/16 | 4 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:DF75`](../native-code/x3/x3-shared-009b44.md) | `00:DF75` | `005F75` | 8/16 | 4 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`02:FE6C`](../native-code/x3/x3-shared-009b44.md) | `02:FE6C` | `017E6C` | 8/8 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`02:FED1`](../native-code/x3/x3-shared-009b44.md) | `02:FED1` | `017ED1` | 8/8 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`02:FEE1`](../native-code/x3/x3-shared-009b44.md) | `02:FEE1` | `017EE1` | 8/8 | 2 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`02:FEEF`](../native-code/x3/x3-shared-009b44.md) | `02:FEEF` | `017EEF` | 8/8 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`04:BC2D`](../native-code/x3/x3-shared-009b44.md) | `04:BC2D` | `023C2D` | 8/8 | 2 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`04:BC80`](../native-code/x3/x3-shared-009b44.md) | `04:BC80` | `023C80` | 16/8 | 2 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`01:E0F1`](../native-code/x3/x3-shared-009b44.md) | `01:E0F1` | `00E0F1` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`01:E182`](../native-code/x3/x3-shared-009b44.md) | `01:E182` | `00E182` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`01:E1D2`](../native-code/x3/x3-shared-009b44.md) | `01:E1D2` | `00E1D2` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`01:E217`](../native-code/x3/x3-shared-009b44.md) | `01:E217` | `00E217` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`01:E269`](../native-code/x3/x3-shared-009b44.md) | `01:E269` | `00E269` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`01:E053`](../native-code/x3/x3-shared-009b44.md) | `01:E053` | `00E053` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`39:C030`](../native-code/x3/x3-shared-009b44.md) | `39:C030` | `1CC030` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`39:C05A`](../native-code/x3/x3-shared-009b44.md) | `39:C05A` | `1CC05A` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`3D:FF1D`](../native-code/x3/x3-shared-009b44.md) | `3D:FF1D` | `1EFF1D` | 8/8 | 2 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`3D:FF59`](../native-code/x3/x3-shared-009b44.md) | `3D:FF59` | `1EFF59` | 8/8 | 2 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`00:A25B`](../native-code/x3/x3-shared-009b44.md) | `00:A25B` | `00225B` | 8/8 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`01:806B`](../native-code/x3/x3-shared-009b44.md) | `01:806B` | `00806B` | 8/16 | 3 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`03:F6AD`](../native-code/x3/x3-shared-009b44.md) | `03:F6AD` | `01F6AD` | 16/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`04:861C`](../native-code/x3/x3-shared-009b44.md) | `04:861C` | `02061C` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`04:8637`](../native-code/x3/x3-shared-009b44.md) | `04:8637` | `020637` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`04:8680`](../native-code/x3/x3-shared-009b44.md) | `04:8680` | `020680` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`04:86CD`](../native-code/x3/x3-shared-009b44.md) | `04:86CD` | `0206CD` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |
| X3 | [`04:AF67`](../native-code/x3/x3-shared-009b44.md) | `04:AF67` | `022F67` | 8/8 | 1 | — | Stage 01 checkpoint one after both doors and on restart |

## Water window and drain

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`39:B89F`](../native-code/x3/x3-shared-39b89f.md) | `39:B89F` | `1CB89F` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B6C4`](../native-code/x3/x3-shared-39b89f.md) | `39:B6C4` | `1CB6C4` | 8/8 | 9 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B6EB`](../native-code/x3/x3-shared-39b89f.md) | `39:B6EB` | `1CB6EB` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B78B`](../native-code/x3/x3-shared-39b89f.md) | `39:B78B` | `1CB78B` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B79A`](../native-code/x3/x3-shared-39b89f.md) | `39:B79A` | `1CB79A` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B7B2`](../native-code/x3/x3-shared-39b89f.md) | `39:B7B2` | `1CB7B2` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B7CC`](../native-code/x3/x3-shared-39b89f.md) | `39:B7CC` | `1CB7CC` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B7F3`](../native-code/x3/x3-shared-39b89f.md) | `39:B7F3` | `1CB7F3` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B81C`](../native-code/x3/x3-shared-39b89f.md) | `39:B81C` | `1CB81C` | 8/8 | 1 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B84F`](../native-code/x3/x3-shared-39b89f.md) | `39:B84F` | `1CB84F` | 8/8 | 2 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B861`](../native-code/x3/x3-shared-39b89f.md) | `39:B861` | `1CB861` | 8/8 | 1 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B876`](../native-code/x3/x3-shared-39b89f.md) | `39:B876` | `1CB876` | 8/8 | 1 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B885`](../native-code/x3/x3-shared-39b89f.md) | `39:B885` | `1CB885` | 8/8 | 4 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:B9DF`](../native-code/x3/x3-shared-39b89f.md) | `39:B9DF` | `1CB9DF` | 8/8 | 1 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:BA03`](../native-code/x3/x3-shared-39b89f.md) | `39:BA03` | `1CBA03` | 8/8 | 1 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:BA4D`](../native-code/x3/x3-shared-39b89f.md) | `39:BA4D` | `1CBA4D` | 8/8 | 1 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:BA6D`](../native-code/x3/x3-shared-39b89f.md) | `39:BA6D` | `1CBA6D` | 8/8 | 1 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:BA84`](../native-code/x3/x3-shared-39b89f.md) | `39:BA84` | `1CBA84` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`39:BAB5`](../native-code/x3/x3-shared-39b89f.md) | `39:BAB5` | `1CBAB5` | 8/8 | 8 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`02:DF16`](../native-code/x3/x3-shared-39b89f.md) | `02:DF16` | `015F16` | 16/8 | 2 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |
| X3 | [`03:8FE2`](../native-code/x3/x3-shared-39b89f.md) | `03:8FE2` | `018FE2` | 8/16 | 2 | — | The stage 04 water window, shared BG3 loads and the 255-step door drain |

## Eight stage bosses from lethal impact to the palette task and room signal

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:BB4D`](../native-code/x1/x1-shared-81bb4d.md) | `81:BB4D` | `00BB4D` | 8/8 | 7 | — | Chill Penguin defeat return, pose clock and rematch exit |
| X1 | [`81:C9C4`](../native-code/x1/x1-shared-81c9c4.md) | `81:C9C4` | `00C9C4` | 8/8 | 4 | — | Launch Octopus defeat return, pose clock and rematch exit |
| X1 | [`87:9050`](../native-code/x1/x1-shared-879050.md) | `87:9050` | `039050` | 8/8 | 1 | — | Boomer Kuwanger interrupted action and conditional pose restart |
| X1 | [`87:9059`](../native-code/x1/x1-shared-879050.md) | `87:9059` | `039059` | 8/8 | 1 | — | Boomer Kuwanger interrupted action and conditional pose restart |
| X1 | [`87:9077`](../native-code/x1/x1-shared-879050.md) | `87:9077` | `039077` | 8/8 | 2 | — | Boomer Kuwanger interrupted action and conditional pose restart |
| X1 | [`87:907E`](../native-code/x1/x1-shared-87907e.md) | `87:907E` | `03907E` | 8/8 | 4 | — | Boomer Kuwanger defeat return, pose clock and rematch exit |
| X1 | [`87:D9BB`](../native-code/x1/x1-shared-87dde0.md) | `87:D9BB` | `03D9BB` | 8/8 | 5 | — | Storm Eagle defeat return, pose clock and rematch exit |
| X1 | [`87:D9F2`](../native-code/x1/x1-shared-87dde0.md) | `87:D9F2` | `03D9F2` | 8/8 | 1 | — | Storm Eagle defeat return, pose clock and rematch exit |
| X1 | [`87:DA00`](../native-code/x1/x1-shared-87dde0.md) | `87:DA00` | `03DA00` | 8/8 | 1 | — | Storm Eagle defeat return, pose clock and rematch exit |
| X1 | [`87:DDE0`](../native-code/x1/x1-shared-87dde0.md) | `87:DDE0` | `03DDE0` | 8/8 | 4 | — | Storm Eagle defeat return, pose clock and rematch exit |
| X1 | [`88:8CF3`](../native-code/x1/x1-shared-888cf3.md) | `88:8CF3` | `040CF3` | 8/8 | 4 | — | Sting Chameleon defeat return, pose clock and rematch exit |
| X1 | [`88:A334`](../native-code/x1/x1-shared-88a334.md) | `88:A334` | `042334` | 8/8 | 4 | — | Spark Mandrill defeat return, pose clock and rematch exit |
| X1 | [`83:B908`](../native-code/x1/x1-shared-83b3c7.md) | `83:B908` | `01B908` | 8/8 | 4 | — | Armored Armadillo nonlethal body contact and player HP latch |
| X1 | [`87:9639`](../native-code/x1/x1-flame-mammoth.md) | `87:9639` | `039639` | 8/8 | 4 | — | Flame Mammoth phase transitions, attack selection and burst resumption |

## Final Sigma handoff, hand order and terminal fall

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:C3B2`](../native-code/x1/x1-actor-65.md) | `88:C3B2` | `0443B2` | 8/8 | 13 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:C419`](../native-code/x1/x1-actor-65.md) | `88:C419` | `044419` | 8/8 | 1 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:C42C`](../native-code/x1/x1-actor-65.md) | `88:C42C` | `04442C` | 8/8 | 1 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CA36`](../native-code/x1/x1-actor-65.md) | `88:CA36` | `044A36` | 8/8 | 5 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CBD1`](../native-code/x1/x1-actor-65.md) | `88:CBD1` | `044BD1` | 8/8 | 5 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CC8C`](../native-code/x1/x1-actor-65.md) | `88:CC8C` | `044C8C` | 8/8 | 4 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CD30`](../native-code/x1/x1-actor-65.md) | `88:CD30` | `044D30` | 8/8 | 4 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CDDA`](../native-code/x1/x1-actor-65.md) | `88:CDDA` | `044DDA` | 8/8 | 2 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CE37`](../native-code/x1/x1-actor-65.md) | `88:CE37` | `044E37` | 8/8 | 2 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CE62`](../native-code/x1/x1-actor-65.md) | `88:CE62` | `044E62` | 8/8 | 2 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CF4A`](../native-code/x1/x1-pool-f3cf-43.md) | `88:CF4A` | `044F4A` | 8/8 | 9 | — | Small $43 and the three acknowledgements in Sigma's phase change |
| X1 | [`88:D01E`](../native-code/x1/x1-pool-f3cf-43.md) | `88:D01E` | `04501E` | 8/8 | 1 | — | Small $43 and the three acknowledgements in Sigma's phase change |
| X1 | [`88:E53F`](../native-code/x1/x1-actor-6b.md) | `88:E53F` | `04653F` | 8/8 | 9 | — | Paired moving platforms in the stage 12 Sigma sequence |
| X1 | [`88:E6F2`](../native-code/x1/x1-actor-6b.md) | `88:E6F2` | `0466F2` | 8/8 | 1 | — | Paired moving platforms in the stage 12 Sigma sequence |
| X1 | [`88:E710`](../native-code/x1/x1-actor-6b.md) | `88:E710` | `046710` | 8/8 | 1 | — | Paired moving platforms in the stage 12 Sigma sequence |

## Boss exceptions in the CF-0, Agile Flyer and Serges Tank encounters

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:9FB7`](../native-code/x2/x2-actor-0e.md) | `07:9FB7` | `039FB7` | 8/8 | 3 | — | Gigantic Mechaniloid CF-0, six linked roles and defeat gates |
| X2 | [`07:989D`](../native-code/x2/x2-actor-0e.md) | `07:989D` | `03989D` | 8/8 | 2 | — | Gigantic Mechaniloid CF-0, six linked roles and defeat gates |
| X2 | [`07:A12C`](../native-code/x2/x2-actor-0e.md) | `07:A12C` | `03A12C` | 8/8 | 3 | — | Gigantic Mechaniloid CF-0, six linked roles and defeat gates |
| X2 | [`01:E5AD`](../native-code/x2/x2-actor-0e.md) | `01:E5AD` | `00E5AD` | 8/8 | 3 | — | Gigantic Mechaniloid CF-0, six linked roles and defeat gates |
| X2 | [`15:F58C`](../native-code/x2/x2-actor-59.md) | `15:F58C` | `0AF58C` | 8/8 | 5 | — | Agile Flyer and its two linked side actors |
| X2 | [`15:F4AF`](../native-code/x2/x2-actor-59.md) | `15:F4AF` | `0AF4AF` | 8/8 | 4 | — | Agile Flyer and its two linked side actors |
| X2 | [`15:F7B0`](../native-code/x2/x2-actor-59.md) | `15:F7B0` | `0AF7B0` | 8/8 | 3 | — | Agile Flyer and its two linked side actors |
| X2 | [`15:F8F2`](../native-code/x2/x2-actor-59.md) | `15:F8F2` | `0AF8F2` | 8/8 | 3 | — | Agile Flyer and its two linked side actors |
| X2 | [`02:CF35`](../native-code/x2/x2-actor-63.md) | `02:CF35` | `014F35` | 8/8 | 4 | — | Actor $63 in the Serges Tank encounter |
| X2 | [`02:D045`](../native-code/x2/x2-actor-63.md) | `02:D045` | `015045` | 8/8 | 3 | — | Actor $63 in the Serges Tank encounter |
| X2 | [`02:D090`](../native-code/x2/x2-actor-63.md) | `02:D090` | `015090` | 8/8 | 2 | — | Actor $63 in the Serges Tank encounter |
| X2 | [`02:D10E`](../native-code/x2/x2-actor-63.md) | `02:D10E` | `01510E` | 8/8 | 1 | — | Actor $63 in the Serges Tank encounter |

## Rideroid G boarding, shot priority, fists and aerial movement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:98E9`](../native-code/x2/x2-shared-0398e9.md) | `03:98E9` | `0198E9` | 8/8 | 3 | — | Rideroid G approach, competing claims and the last boarding step |
| X2 | [`03:98F3`](../native-code/x2/x2-shared-0398e9.md) | `03:98F3` | `0198F3` | 8/8 | 3 | — | Rideroid G approach, competing claims and the last boarding step |
| X2 | [`03:9916`](../native-code/x2/x2-shared-0398e9.md) | `03:9916` | `019916` | 8/8 | 3 | — | Rideroid G approach, competing claims and the last boarding step |
| X2 | [`03:9927`](../native-code/x2/x2-shared-0398e9.md) | `03:9927` | `019927` | 8/8 | 3 | — | Rideroid G approach, competing claims and the last boarding step |
| X2 | [`03:999A`](../native-code/x2/x2-shared-0398e9.md) | `03:999A` | `01999A` | 8/8 | 1 | — | Rideroid G approach, competing claims and the last boarding step |
| X2 | [`03:999F`](../native-code/x2/x2-shared-0398e9.md) | `03:999F` | `01999F` | 8/8 | 1 | — | Rideroid G approach, competing claims and the last boarding step |
| X2 | [`03:9A1C`](../native-code/x2/x2-shared-039a1c.md) | `03:9A1C` | `019A1C` | 8/8 | 3 | — | Rideroid G walk priorities and simultaneous shot and wall |
| X2 | [`03:9D07`](../native-code/x2/x2-shared-039a1c.md) | `03:9D07` | `019D07` | 8/8 | 3 | — | Rideroid G walk priorities and simultaneous shot and wall |
| X2 | [`03:9D1B`](../native-code/x2/x2-shared-039a1c.md) | `03:9D1B` | `019D1B` | 8/8 | 6 | — | Rideroid G walk priorities and simultaneous shot and wall |
| X2 | [`03:9D32`](../native-code/x2/x2-shared-039a1c.md) | `03:9D32` | `019D32` | 8/8 | 3 | — | Rideroid G walk priorities and simultaneous shot and wall |
| X2 | [`03:9A82`](../native-code/x2/x2-shared-039ac1.md) | `03:9A82` | `019A82` | 8/8 | 2 | — | Rideroid G jump, air punch continuation and landing requests |
| X2 | [`03:9AC1`](../native-code/x2/x2-shared-039ac1.md) | `03:9AC1` | `019AC1` | 8/8 | 2 | — | Rideroid G jump, air punch continuation and landing requests |
| X2 | [`03:9AE4`](../native-code/x2/x2-shared-039ac1.md) | `03:9AE4` | `019AE4` | 8/8 | 1 | — | Rideroid G jump, air punch continuation and landing requests |
| X2 | [`03:9C3C`](../native-code/x2/x2-shared-039ac1.md) | `03:9C3C` | `019C3C` | 8/8 | 2 | — | Rideroid G jump, air punch continuation and landing requests |
| X2 | [`03:9C69`](../native-code/x2/x2-shared-039ac1.md) | `03:9C69` | `019C69` | 8/8 | 1 | — | Rideroid G jump, air punch continuation and landing requests |
| X2 | [`03:9C87`](../native-code/x2/x2-shared-039ac1.md) | `03:9C87` | `019C87` | 8/8 | 1 | — | Rideroid G jump, air punch continuation and landing requests |
| X2 | [`03:9B20`](../native-code/x2/x2-shared-039b20.md) | `03:9B20` | `019B20` | 8/8 | 3 | — | Rideroid G dash, shared punch deadline and braking |
| X2 | [`03:9B88`](../native-code/x2/x2-shared-039b20.md) | `03:9B88` | `019B88` | 8/8 | 2 | — | Rideroid G dash, shared punch deadline and braking |
| X2 | [`03:9BBC`](../native-code/x2/x2-shared-039b20.md) | `03:9BBC` | `019BBC` | 8/8 | 1 | — | Rideroid G dash, shared punch deadline and braking |
| X2 | [`03:99FF`](../native-code/x2/x2-shared-039d5c.md) | `03:99FF` | `0199FF` | 8/8 | 1 | — | Rideroid G fist contact descriptors, equality edges and body restoration |
| X2 | [`03:9D5C`](../native-code/x2/x2-shared-039d5c.md) | `03:9D5C` | `019D5C` | 8/8 | 6 | — | Rideroid G fist contact descriptors, equality edges and body restoration |

## Morph Moth ascent, attached debris and shell release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:ACF6`](../native-code/x2/x2-shared-03adcf.md) | `03:ACF6` | `01ACF6` | 8/8 | 2 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:AD03`](../native-code/x2/x2-shared-03adcf.md) | `03:AD03` | `01AD03` | 8/8 | 2 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:AD32`](../native-code/x2/x2-shared-03adcf.md) | `03:AD32` | `01AD32` | 8/8 | 2 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:AD7B`](../native-code/x2/x2-shared-03adcf.md) | `03:AD7B` | `01AD7B` | 8/8 | 1 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:ADCF`](../native-code/x2/x2-shared-03adcf.md) | `03:ADCF` | `01ADCF` | 8/8 | 1 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:ADE8`](../native-code/x2/x2-shared-03adcf.md) | `03:ADE8` | `01ADE8` | 8/8 | 1 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:ADED`](../native-code/x2/x2-shared-03adcf.md) | `03:ADED` | `01ADED` | 8/8 | 2 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:AE15`](../native-code/x2/x2-shared-03adcf.md) | `03:AE15` | `01AE15` | 8/8 | 2 | — | Morph Moth rolling alignment, wall reversal and asymmetric braking |
| X2 | [`03:AE1C`](../native-code/x2/x2-shared-03ae80.md) | `03:AE1C` | `01AE1C` | 8/8 | 2 | — | Morph Moth catch flag and the first pull visit |
| X2 | [`03:AE71`](../native-code/x2/x2-shared-03ae80.md) | `03:AE71` | `01AE71` | 8/8 | 2 | — | Morph Moth catch flag and the first pull visit |
| X2 | [`03:AE80`](../native-code/x2/x2-shared-03ae80.md) | `03:AE80` | `01AE80` | 8/8 | 2 | — | Morph Moth catch flag and the first pull visit |
| X2 | [`03:AC95`](../native-code/x2/x2-shared-03b06f.md) | `03:AC95` | `01AC95` | 8/8 | 2 | — | Morph Moth release vectors on the ordinary drop and transformation |
| X2 | [`03:ACA9`](../native-code/x2/x2-shared-03b06f.md) | `03:ACA9` | `01ACA9` | 8/8 | 2 | — | Morph Moth release vectors on the ordinary drop and transformation |
| X2 | [`03:ACBE`](../native-code/x2/x2-shared-03b06f.md) | `03:ACBE` | `01ACBE` | 8/8 | 2 | — | Morph Moth release vectors on the ordinary drop and transformation |
| X2 | [`03:ACE3`](../native-code/x2/x2-shared-03b06f.md) | `03:ACE3` | `01ACE3` | 8/8 | 2 | — | Morph Moth release vectors on the ordinary drop and transformation |
| X2 | [`03:B05D`](../native-code/x2/x2-shared-03b06f.md) | `03:B05D` | `01B05D` | 8/8 | 1 | — | Morph Moth release vectors on the ordinary drop and transformation |
| X2 | [`03:B06F`](../native-code/x2/x2-shared-03b06f.md) | `03:B06F` | `01B06F` | 8/8 | 1 | — | Morph Moth release vectors on the ordinary drop and transformation |
| X2 | [`03:B432`](../native-code/x2/x2-shared-03b06f.md) | `03:B432` | `01B432` | 8/8 | 2 | — | Morph Moth release vectors on the ordinary drop and transformation |
| X2 | [`03:B16C`](../native-code/x2/x2-shared-03b175.md) | `03:B16C` | `01B16C` | 8/8 | 2 | — | Morph Moth roof pairs, shared explosion slots and adult scheduling |
| X2 | [`03:B175`](../native-code/x2/x2-shared-03b175.md) | `03:B175` | `01B175` | 8/8 | 2 | — | Morph Moth roof pairs, shared explosion slots and adult scheduling |

## Lethal contacts, airborne defeat and victory in eight stage encounters

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`13:E398`](../native-code/x3/x3-shared-13e398.md) | `13:E398` | `09E398` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:E38D`](../native-code/x3/x3-shared-13e398.md) | `13:E38D` | `09E38D` | 8/8 | 3 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:E39E`](../native-code/x3/x3-shared-13e398.md) | `13:E39E` | `09E39E` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:E3A2`](../native-code/x3/x3-shared-13e398.md) | `13:E3A2` | `09E3A2` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:E3B2`](../native-code/x3/x3-shared-13e398.md) | `13:E3B2` | `09E3B2` | 8/8 | 1 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:DE4D`](../native-code/x3/x3-shared-13e398.md) | `13:DE4D` | `09DE4D` | 8/8 | 4 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:DE95`](../native-code/x3/x3-shared-13e398.md) | `13:DE95` | `09DE95` | 8/8 | 4 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:DEB4`](../native-code/x3/x3-shared-13e398.md) | `13:DEB4` | `09DEB4` | 8/8 | 4 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`03:D24E`](../native-code/x3/x3-shared-13e398.md) | `03:D24E` | `01D24E` | 8/8 | 4 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`03:D256`](../native-code/x3/x3-shared-13e398.md) | `03:D256` | `01D256` | 8/8 | 1 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`03:CD85`](../native-code/x3/x3-shared-13e398.md) | `03:CD85` | `01CD85` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`13:F7A6`](../native-code/x3/x3-shared-13e398.md) | `13:F7A6` | `09F7A6` | 8/8 | 1 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`39:A0E2`](../native-code/x3/x3-shared-13e398.md) | `39:A0E2` | `1CA0E2` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`39:A110`](../native-code/x3/x3-shared-13e398.md) | `39:A110` | `1CA110` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`39:A132`](../native-code/x3/x3-shared-13e398.md) | `39:A132` | `1CA132` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`39:A13F`](../native-code/x3/x3-shared-13e398.md) | `39:A13F` | `1CA13F` | 8/8 | 1 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`02:E0BA`](../native-code/x3/x3-shared-13e398.md) | `02:E0BA` | `0160BA` | 8/8 | 3 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`02:E0E6`](../native-code/x3/x3-shared-13e398.md) | `02:E0E6` | `0160E6` | 8/8 | 3 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`02:E0EE`](../native-code/x3/x3-shared-13e398.md) | `02:E0EE` | `0160EE` | 8/8 | 3 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`3F:E258`](../native-code/x3/x3-shared-13e398.md) | `3F:E258` | `1FE258` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |
| X3 | [`3F:E268`](../native-code/x3/x3-shared-13e398.md) | `3F:E268` | `1FE268` | 8/8 | 2 | — | The eight Mavericks from a lethal pellet through the first victory dispatch |

## Background bosses, Maoh and Hotareeca at the defeat handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:925B`](../native-code/x3/x3-shared-05925b.md) | `05:925B` | `02925B` | 8/8 | 2 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`05:9209`](../native-code/x3/x3-shared-05925b.md) | `05:9209` | `029209` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`05:921A`](../native-code/x3/x3-shared-05925b.md) | `05:921A` | `02921A` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`05:9236`](../native-code/x3/x3-shared-05925b.md) | `05:9236` | `029236` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`05:9257`](../native-code/x3/x3-shared-05925b.md) | `05:9257` | `029257` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`05:926F`](../native-code/x3/x3-shared-05925b.md) | `05:926F` | `02926F` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`13:C81A`](../native-code/x3/x3-shared-05925b.md) | `13:C81A` | `09C81A` | 8/8 | 2 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`13:CCC5`](../native-code/x3/x3-shared-05925b.md) | `13:CCC5` | `09CCC5` | 8/8 | 2 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`13:CCE3`](../native-code/x3/x3-shared-05925b.md) | `13:CCE3` | `09CCE3` | 8/8 | 2 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`13:CD00`](../native-code/x3/x3-shared-05925b.md) | `13:CD00` | `09CD00` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`13:CD15`](../native-code/x3/x3-shared-05925b.md) | `13:CD15` | `09CD15` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`13:CD1C`](../native-code/x3/x3-shared-05925b.md) | `13:CD1C` | `09CD1C` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3C:B967`](../native-code/x3/x3-shared-05925b.md) | `3C:B967` | `1E3967` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3C:BBE7`](../native-code/x3/x3-shared-05925b.md) | `3C:BBE7` | `1E3BE7` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3C:BC04`](../native-code/x3/x3-shared-05925b.md) | `3C:BC04` | `1E3C04` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3C:BC20`](../native-code/x3/x3-shared-05925b.md) | `3C:BC20` | `1E3C20` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`02:D68E`](../native-code/x3/x3-shared-05925b.md) | `02:D68E` | `01568E` | 8/8 | 2 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`02:EAF5`](../native-code/x3/x3-shared-05925b.md) | `02:EAF5` | `016AF5` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`02:EAFF`](../native-code/x3/x3-shared-05925b.md) | `02:EAFF` | `016AFF` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`02:EB08`](../native-code/x3/x3-shared-05925b.md) | `02:EB08` | `016B08` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3D:F9E4`](../native-code/x3/x3-shared-05925b.md) | `3D:F9E4` | `1EF9E4` | 8/8 | 2 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3D:FBAC`](../native-code/x3/x3-shared-05925b.md) | `3D:FBAC` | `1EFBAC` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3D:FBC1`](../native-code/x3/x3-shared-05925b.md) | `3D:FBC1` | `1EFBC1` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3D:FC28`](../native-code/x3/x3-shared-05925b.md) | `3D:FC28` | `1EFC28` | 8/8 | 1 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |
| X3 | [`3D:FC2C`](../native-code/x3/x3-shared-05925b.md) | `3D:FC2C` | `1EFC2C` | 8/8 | 2 | — | Background bosses, Maoh and Hotareeca at the defeat handoff |

## Maoh handoff to fixed slot 0CC8, dialogue and same-visit victory

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:AEF9`](../native-code/x3/x3-shared-03aef9.md) | `03:AEF9` | `01AEF9` | 8/8 | 5 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AF0E`](../native-code/x3/x3-shared-03aef9.md) | `03:AF0E` | `01AF0E` | 8/8 | 5 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AF35`](../native-code/x3/x3-shared-03aef9.md) | `03:AF35` | `01AF35` | 16/8 | 5 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AF51`](../native-code/x3/x3-shared-03aef9.md) | `03:AF51` | `01AF51` | 16/8 | 5 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AF67`](../native-code/x3/x3-shared-03aef9.md) | `03:AF67` | `01AF67` | 8/8 | 4 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AF73`](../native-code/x3/x3-shared-03aef9.md) | `03:AF73` | `01AF73` | 8/8 | 4 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AF89`](../native-code/x3/x3-shared-03aef9.md) | `03:AF89` | `01AF89` | 8/8 | 4 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AF90`](../native-code/x3/x3-shared-03aef9.md) | `03:AF90` | `01AF90` | 8/8 | 4 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AFA8`](../native-code/x3/x3-shared-03aef9.md) | `03:AFA8` | `01AFA8` | 8/8 | 4 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:BAD1`](../native-code/x3/x3-shared-03aef9.md) | `03:BAD1` | `01BAD1` | 8/8 | 3 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:BAEA`](../native-code/x3/x3-shared-03aef9.md) | `03:BAEA` | `01BAEA` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:BAEE`](../native-code/x3/x3-shared-03aef9.md) | `03:BAEE` | `01BAEE` | 8/8 | 3 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:A9B4`](../native-code/x3/x3-shared-03aef9.md) | `03:A9B4` | `01A9B4` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:A9C0`](../native-code/x3/x3-shared-03aef9.md) | `03:A9C0` | `01A9C0` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:A9CF`](../native-code/x3/x3-shared-03aef9.md) | `03:A9CF` | `01A9CF` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:A9D6`](../native-code/x3/x3-shared-03aef9.md) | `03:A9D6` | `01A9D6` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:A9EE`](../native-code/x3/x3-shared-03aef9.md) | `03:A9EE` | `01A9EE` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:A9FA`](../native-code/x3/x3-shared-03aef9.md) | `03:A9FA` | `01A9FA` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`03:AFB3`](../native-code/x3/x3-shared-03aef9.md) | `03:AFB3` | `01AFB3` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`04:81E1`](../native-code/x3/x3-shared-03aef9.md) | `04:81E1` | `0201E1` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`02:FB92`](../native-code/x3/x3-shared-03aef9.md) | `02:FB92` | `017B92` | 8/8 | 1 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`00:E78C`](../native-code/x3/x3-shared-03aef9.md) | `00:E78C` | `00678C` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |
| X3 | [`00:E7B4`](../native-code/x3/x3-shared-03aef9.md) | `00:E7B4` | `0067B4` | 8/8 | 2 | — | Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory |

## Wire Sponge hook, guard links and the timer at landing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:ECBE`](../native-code/x2/x2-shared-03ee4f.md) | `03:ECBE` | `01ECBE` | 8/8 | 3 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`03:EDA0`](../native-code/x2/x2-shared-03ee4f.md) | `03:EDA0` | `01EDA0` | 8/8 | 3 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`03:EE02`](../native-code/x2/x2-shared-03ee4f.md) | `03:EE02` | `01EE02` | 8/8 | 3 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`03:EE19`](../native-code/x2/x2-shared-03ee4f.md) | `03:EE19` | `01EE19` | 8/8 | 3 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`03:EE60`](../native-code/x2/x2-shared-03ee4f.md) | `03:EE60` | `01EE60` | 8/8 | 3 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`03:EE83`](../native-code/x2/x2-shared-03ee4f.md) | `03:EE83` | `01EE83` | 8/8 | 3 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`03:EE3D`](../native-code/x2/x2-shared-03ee4f.md) | `03:EE3D` | `01EE3D` | 8/8 | 1 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`03:EE4F`](../native-code/x2/x2-shared-03ee4f.md) | `03:EE4F` | `01EE4F` | 8/8 | 1 | — | Wire Sponge guard links return directly after reversal |
| X2 | [`04:9A35`](../native-code/x2/x2-shared-049a56.md) | `04:9A35` | `021A35` | 8/8 | 6 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9A40`](../native-code/x2/x2-shared-049a56.md) | `04:9A40` | `021A40` | 8/8 | 2 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9A56`](../native-code/x2/x2-shared-049a56.md) | `04:9A56` | `021A56` | 8/8 | 2 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9A78`](../native-code/x2/x2-shared-049a56.md) | `04:9A78` | `021A78` | 8/8 | 5 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9A89`](../native-code/x2/x2-shared-049a56.md) | `04:9A89` | `021A89` | 8/8 | 5 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9AE7`](../native-code/x2/x2-shared-049a56.md) | `04:9AE7` | `021AE7` | 16/8 | 5 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9B00`](../native-code/x2/x2-shared-049a56.md) | `04:9B00` | `021B00` | 8/8 | 6 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9B1A`](../native-code/x2/x2-shared-049a56.md) | `04:9B1A` | `021B1A` | 8/8 | 5 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9BB0`](../native-code/x2/x2-shared-049a56.md) | `04:9BB0` | `021BB0` | 8/8 | 3 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9BF4`](../native-code/x2/x2-shared-049a56.md) | `04:9BF4` | `021BF4` | 8/8 | 3 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9C01`](../native-code/x2/x2-shared-049a56.md) | `04:9C01` | `021C01` | 8/8 | 3 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9C14`](../native-code/x2/x2-shared-049a56.md) | `04:9C14` | `021C14` | 8/8 | 1 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9C27`](../native-code/x2/x2-shared-049a56.md) | `04:9C27` | `021C27` | 8/8 | 1 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9C36`](../native-code/x2/x2-shared-049a56.md) | `04:9C36` | `021C36` | 8/8 | 1 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9C47`](../native-code/x2/x2-shared-049a56.md) | `04:9C47` | `021C47` | 8/8 | 2 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:9C63`](../native-code/x2/x2-shared-049a56.md) | `04:9C63` | `021C63` | 8/8 | 2 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`03:D9DA`](../native-code/x2/x2-shared-049a56.md) | `03:D9DA` | `01D9DA` | 8/8 | 2 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`03:DA01`](../native-code/x2/x2-shared-049a56.md) | `03:DA01` | `01DA01` | 8/8 | 2 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`03:DA02`](../native-code/x2/x2-shared-049a56.md) | `03:DA02` | `01DA02` | 8/8 | 2 | — | Wire Sponge entry, hook acknowledgement and health release |
| X2 | [`04:A13F`](../native-code/x2/x2-shared-04a1be.md) | `04:A13F` | `02213F` | 8/8 | 5 | — | Wire Sponge spin gate, facing and guard counter |
| X2 | [`04:A14C`](../native-code/x2/x2-shared-04a1be.md) | `04:A14C` | `02214C` | 8/8 | 3 | — | Wire Sponge spin gate, facing and guard counter |
| X2 | [`04:A1AF`](../native-code/x2/x2-shared-04a1be.md) | `04:A1AF` | `0221AF` | 8/8 | 4 | — | Wire Sponge spin gate, facing and guard counter |
| X2 | [`04:A1BD`](../native-code/x2/x2-shared-04a1be.md) | `04:A1BD` | `0221BD` | 8/8 | 1 | — | Wire Sponge spin gate, facing and guard counter |
| X2 | [`04:A1BE`](../native-code/x2/x2-shared-04a1be.md) | `04:A1BE` | `0221BE` | 8/8 | 4 | — | Wire Sponge spin gate, facing and guard counter |
| X2 | [`04:A1D8`](../native-code/x2/x2-shared-04a1be.md) | `04:A1D8` | `0221D8` | 16/8 | 4 | — | Wire Sponge spin gate, facing and guard counter |
| X2 | [`04:A250`](../native-code/x2/x2-shared-04a1be.md) | `04:A250` | `022250` | 8/8 | 2 | — | Wire Sponge spin gate, facing and guard counter |

## Bit and Byte damage gates, dialogue and timed retreats

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:A9CB`](../native-code/x3/x3-shared-05a9cb.md) | `05:A9CB` | `02A9CB` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`05:A9B2`](../native-code/x3/x3-shared-05a9cb.md) | `05:A9B2` | `02A9B2` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`05:A9EA`](../native-code/x3/x3-shared-05a9cb.md) | `05:A9EA` | `02A9EA` | 16/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`05:A9FA`](../native-code/x3/x3-shared-05a9cb.md) | `05:A9FA` | `02A9FA` | 16/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:9099`](../native-code/x3/x3-shared-05a9cb.md) | `07:9099` | `039099` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:90B4`](../native-code/x3/x3-shared-05a9cb.md) | `07:90B4` | `0390B4` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:9123`](../native-code/x3/x3-shared-05a9cb.md) | `07:9123` | `039123` | 8/8 | 6 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:914D`](../native-code/x3/x3-shared-05a9cb.md) | `07:914D` | `03914D` | 8/8 | 6 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:92D0`](../native-code/x3/x3-shared-05a9cb.md) | `07:92D0` | `0392D0` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:92FF`](../native-code/x3/x3-shared-05a9cb.md) | `07:92FF` | `0392FF` | 8/8 | 5 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:9325`](../native-code/x3/x3-shared-05a9cb.md) | `07:9325` | `039325` | 8/8 | 5 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:9334`](../native-code/x3/x3-shared-05a9cb.md) | `07:9334` | `039334` | 8/8 | 5 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:935F`](../native-code/x3/x3-shared-05a9cb.md) | `07:935F` | `03935F` | 8/8 | 5 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:9372`](../native-code/x3/x3-shared-05a9cb.md) | `07:9372` | `039372` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:9385`](../native-code/x3/x3-shared-05a9cb.md) | `07:9385` | `039385` | 8/8 | 4 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:9390`](../native-code/x3/x3-shared-05a9cb.md) | `07:9390` | `039390` | 8/8 | 3 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:93B0`](../native-code/x3/x3-shared-05a9cb.md) | `07:93B0` | `0393B0` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:93B9`](../native-code/x3/x3-shared-05a9cb.md) | `07:93B9` | `0393B9` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:93C2`](../native-code/x3/x3-shared-05a9cb.md) | `07:93C2` | `0393C2` | 8/8 | 3 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:93F0`](../native-code/x3/x3-shared-05a9cb.md) | `07:93F0` | `0393F0` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`07:93F9`](../native-code/x3/x3-shared-05a9cb.md) | `07:93F9` | `0393F9` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C594`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C594` | `1E4594` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C643`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C643` | `1E4643` | 8/8 | 5 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C66F`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C66F` | `1E466F` | 8/8 | 5 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C86E`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C86E` | `1E486E` | 8/8 | 4 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C894`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C894` | `1E4894` | 8/8 | 4 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C8BD`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C8BD` | `1E48BD` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C8D3`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C8D3` | `1E48D3` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C8EB`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C8EB` | `1E48EB` | 8/8 | 3 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C8F6`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C8F6` | `1E48F6` | 8/8 | 3 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C913`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C913` | `1E4913` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C933`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C933` | `1E4933` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C944`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C944` | `1E4944` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C972`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C972` | `1E4972` | 8/8 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`3C:C97B`](../native-code/x3/x3-shared-05a9cb.md) | `3C:C97B` | `1E497B` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`04:CB9C`](../native-code/x3/x3-shared-05a9cb.md) | `04:CB9C` | `024B9C` | 8/16 | 2 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`04:CF03`](../native-code/x3/x3-shared-05a9cb.md) | `04:CF03` | `024F03` | 8/16 | 6 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |
| X3 | [`02:E152`](../native-code/x3/x3-shared-05a9cb.md) | `02:E152` | `016152` | 8/8 | 1 | — | Bit and Byte from weapon overlap through dialogue, destruction or retreat |

## Rangda Bangda walls, D-Rex parts and the first victory update

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:A985`](../native-code/x1/x1-actor-5d.md) | `88:A985` | `042985` | 8/8 | 11 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:A9E0`](../native-code/x1/x1-actor-5d.md) | `88:A9E0` | `0429E0` | 8/8 | 2 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AA57`](../native-code/x1/x1-actor-5d.md) | `88:AA57` | `042A57` | 8/8 | 7 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AADD`](../native-code/x1/x1-actor-5d.md) | `88:AADD` | `042ADD` | 8/8 | 1 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AB25`](../native-code/x1/x1-actor-5d.md) | `88:AB25` | `042B25` | 8/8 | 1 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:ABE0`](../native-code/x1/x1-actor-5d.md) | `88:ABE0` | `042BE0` | 8/8 | 3 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AC0E`](../native-code/x1/x1-actor-5d.md) | `88:AC0E` | `042C0E` | 8/8 | 1 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AE0B`](../native-code/x1/x1-actor-5e.md) | `88:AE0B` | `042E0B` | 8/8 | 4 | — | Rangda Bangda eye commands and attack timing |
| X1 | [`88:AE50`](../native-code/x1/x1-actor-5e.md) | `88:AE50` | `042E50` | 8/8 | 2 | — | Rangda Bangda eye commands and attack timing |
| X1 | [`88:B133`](../native-code/x1/x1-actor-5e.md) | `88:B133` | `043133` | 8/8 | 1 | — | Rangda Bangda eye commands and attack timing |
| X1 | [`88:B216`](../native-code/x1/x1-actor-5f.md) | `88:B216` | `043216` | 8/8 | 6 | — | Rangda Bangda nose, room commands and linked follower |
| X1 | [`88:B257`](../native-code/x1/x1-actor-5f.md) | `88:B257` | `043257` | 8/8 | 2 | — | Rangda Bangda nose, room commands and linked follower |
| X1 | [`88:B3DA`](../native-code/x1/x1-actor-5f.md) | `88:B3DA` | `0433DA` | 8/8 | 1 | — | Rangda Bangda nose, room commands and linked follower |
| X1 | [`88:B452`](../native-code/x1/x1-rangda-bangda.md) | `88:B452` | `043452` | 8/8 | 2 | — | Rangda Bangda wall travel, player bounds and contact flags |
| X1 | [`88:B487`](../native-code/x1/x1-rangda-bangda.md) | `88:B487` | `043487` | 8/8 | 2 | — | Rangda Bangda wall travel, player bounds and contact flags |
| X1 | [`88:B610`](../native-code/x1/x1-rangda-bangda.md) | `88:B610` | `043610` | 8/8 | 2 | — | Rangda Bangda wall travel, player bounds and contact flags |
| X1 | [`88:B5A9`](../native-code/x1/x1-rangda-bangda.md) | `88:B5A9` | `0435A9` | 8/8 | 2 | — | Rangda Bangda wall travel, player bounds and contact flags |
| X1 | [`88:BF48`](../native-code/x1/x1-actor-62.md) | `88:BF48` | `043F48` | 8/8 | 7 | — | D-Rex, the stage 0B controller and its linked enemy |
| X1 | [`88:BFB4`](../native-code/x1/x1-actor-62.md) | `88:BFB4` | `043FB4` | 8/8 | 1 | — | D-Rex, the stage 0B controller and its linked enemy |
| X1 | [`88:BFCC`](../native-code/x1/x1-actor-62.md) | `88:BFCC` | `043FCC` | 8/8 | 2 | — | D-Rex, the stage 0B controller and its linked enemy |
| X1 | [`88:C310`](../native-code/x1/x1-actor-62.md) | `88:C310` | `044310` | 8/8 | 2 | — | D-Rex, the stage 0B controller and its linked enemy |
| X1 | [`88:C3A6`](../native-code/x1/x1-actor-62.md) | `88:C3A6` | `0443A6` | 8/8 | 5 | — | D-Rex, the stage 0B controller and its linked enemy |
| X1 | [`88:C28F`](../native-code/x1/x1-actor-62.md) | `88:C28F` | `04428F` | 8/8 | 3 | — | D-Rex, the stage 0B controller and its linked enemy |
| X1 | [`88:B689`](../native-code/x1/x1-actor-61.md) | `88:B689` | `043689` | 8/8 | 7 | — | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A |
| X1 | [`88:B6ED`](../native-code/x1/x1-actor-61.md) | `88:B6ED` | `0436ED` | 8/8 | 4 | — | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A |
| X1 | [`88:B72C`](../native-code/x1/x1-actor-61.md) | `88:B72C` | `04372C` | 8/8 | 1 | — | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A |
| X1 | [`88:BBBB`](../native-code/x1/x1-actor-61.md) | `88:BBBB` | `043BBB` | 8/8 | 4 | — | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A |
| X1 | [`88:BC6C`](../native-code/x1/x1-actor-61.md) | `88:BC6C` | `043C6C` | 8/8 | 1 | — | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A |
| X1 | [`88:BCB5`](../native-code/x1/x1-actor-61.md) | `88:BCB5` | `043CB5` | 8/8 | 1 | — | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A |

## Camera preload selection and event replay

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:DB70`](../native-code/x1/x1-event-dispatch.md) | `80:DB70` | `005B70` | 8/8 | 2 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:DB87`](../native-code/x1/x1-event-dispatch.md) | `80:DB87` | `005B87` | 8/8 | 2 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:DC4C`](../native-code/x1/x1-event-dispatch.md) | `80:DC4C` | `005C4C` | 8/8 | 2 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:DCF1`](../native-code/x1/x1-event-dispatch.md) | `80:DCF1` | `005CF1` | 16/16 | 2 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:E60D`](../native-code/x1/x1-checkpoint-loader.md) | `80:E60D` | `00660D` | 8/8 | 2 | — | Checkpoint directory, camera preload and player handoff |
| X1 | [`80:99BA`](../native-code/x1/x1-checkpoint-loader.md) | `80:99BA` | `0019BA` | 8/8 | 2 | — | Checkpoint directory, camera preload and player handoff |
| X1 | [`80:99D7`](../native-code/x1/x1-checkpoint-loader.md) | `80:99D7` | `0019D7` | 8/8 | 2 | — | Checkpoint directory, camera preload and player handoff |
| X1 | [`83:FD7B`](../native-code/x1/x1-camera-lock.md) | `83:FD7B` | `01FD7B` | 8/8 | 2 | — | Camera lock rectangles and directional resource crossings |

## Camera admission, water, ladders and the first Hotarion window

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:8D29`](../native-code/x1/x1-shared-818d29.md) | `81:8D29` | `008D29` | 8/8 | 2 | — | Ladder mount, exit, descent and continuous movement |
| X1 | [`81:8D69`](../native-code/x1/x1-shared-818d29.md) | `81:8D69` | `008D69` | 8/8 | 1 | — | Ladder mount, exit, descent and continuous movement |
| X1 | [`81:8DAB`](../native-code/x1/x1-shared-818d29.md) | `81:8DAB` | `008DAB` | 8/8 | 1 | — | Ladder mount, exit, descent and continuous movement |
| X1 | [`81:8DE1`](../native-code/x1/x1-shared-818d29.md) | `81:8DE1` | `008DE1` | 8/8 | 6 | — | Ladder mount, exit, descent and continuous movement |
| X1 | [`81:96EE`](../native-code/x1/x1-shared-818d29.md) | `81:96EE` | `0096EE` | 8/8 | 3 | — | Ladder mount, exit, descent and continuous movement |
| X1 | [`81:9700`](../native-code/x1/x1-shared-818d29.md) | `81:9700` | `009700` | 8/8 | 2 | — | Ladder mount, exit, descent and continuous movement |
| X1 | [`80:9976`](../native-code/x1/x1-shared-809a07.md) | `80:9976` | `001976` | 8/8 | 4 | — | Checkpoint handoff, READY lifetime and the separate victory transition |
| X1 | [`80:9A53`](../native-code/x1/x1-shared-809a07.md) | `80:9A53` | `001A53` | 8/8 | 4 | — | Checkpoint handoff, READY lifetime and the separate victory transition |
| X1 | [`80:D3B1`](../native-code/x1/x1-event-dispatch.md) | `80:D3B1` | `0053B1` | 8/8 | 4 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`82:F033`](../native-code/x1/x1-event-10.md) | `82:F033` | `017033` | 8/8 | 2 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCA9`](../native-code/x1/x1-event-10.md) | `82:FCA9` | `017CA9` | 8/8 | 2 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`87:FDC7`](../native-code/x1/x1-event-21.md) | `87:FDC7` | `03FDC7` | 8/8 | 2 | — | Power plant lighting across two corridors |
| X1 | [`87:F5FF`](../native-code/x1/x1-event-21.md) | `87:F5FF` | `03F5FF` | 8/8 | 1 | — | Power plant lighting across two corridors |
| X1 | [`87:A45F`](../native-code/x1/x1-actor-hotarion.md) | `87:A45F` | `03A45F` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A6A1`](../native-code/x1/x1-actor-hotarion.md) | `87:A6A1` | `03A6A1` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A740`](../native-code/x1/x1-actor-hotarion.md) | `87:A740` | `03A740` | 8/8 | 1 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A74D`](../native-code/x1/x1-actor-hotarion.md) | `87:A74D` | `03A74D` | 8/8 | 1 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`80:D585`](../native-code/x1/x1-life-cycle.md) | `80:D585` | `005585` | 8/8 | 4 | — | Heart capacity, death completion and spare lives |
| X1 | [`80:83D9`](../native-code/x1/x1-interrupts.md) | `80:83D9` | `0003D9` | 8/8 | 2 | — | Native NMI, IRQ acknowledgements and three frame counters |

## Bosspider vulnerable interval, hit geometry, route and map slots

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:FBB6`](../native-code/x1/x1-bosspider.md) | `80:FBB6` | `007BB6` | 8/8 | 12 | — | Bosspider launch order and Petitpider state dispatch |
| X1 | [`82:DB76`](../native-code/x1/x1-bosspider.md) | `82:DB76` | `015B76` | 8/8 | 12 | — | Bosspider launch order and Petitpider state dispatch |
| X1 | [`82:DE8D`](../native-code/x1/x1-bosspider.md) | `82:DE8D` | `015E8D` | 8/8 | 3 | — | Bosspider launch order and Petitpider state dispatch |
| X1 | [`88:8162`](../native-code/x1/x1-bosspider.md) | `88:8162` | `040162` | 8/8 | 3 | — | Bosspider launch order and Petitpider state dispatch |
| X1 | [`88:8182`](../native-code/x1/x1-bosspider.md) | `88:8182` | `040182` | 8/8 | 1 | — | Bosspider launch order and Petitpider state dispatch |
| X1 | [`82:DCEA`](../native-code/x1/x1-service-82e0ef.md) | `82:DCEA` | `015CEA` | 8/8 | 2 | — | Bosspider route probes, bridge rows and turn decisions |
| X1 | [`82:E0EF`](../native-code/x1/x1-service-82e0ef.md) | `82:E0EF` | `0160EF` | 8/8 | 5 | — | Bosspider route probes, bridge rows and turn decisions |
| X1 | [`82:E1B2`](../native-code/x1/x1-service-82e0ef.md) | `82:E1B2` | `0161B2` | 8/8 | 3 | — | Bosspider route probes, bridge rows and turn decisions |
| X1 | [`82:E28B`](../native-code/x1/x1-service-82e0ef.md) | `82:E28B` | `01628B` | 8/8 | 11 | — | Bosspider route probes, bridge rows and turn decisions |
| X1 | [`82:E2E4`](../native-code/x1/x1-service-82e0ef.md) | `82:E2E4` | `0162E4` | 8/8 | 2 | — | Bosspider route probes, bridge rows and turn decisions |
| X1 | [`82:E31C`](../native-code/x1/x1-service-82e0ef.md) | `82:E31C` | `01631C` | 8/8 | 2 | — | Bosspider route probes, bridge rows and turn decisions |
| X1 | [`82:DF4F`](../native-code/x1/x1-shared-82de86.md) | `82:DF4F` | `015F4F` | 8/8 | 7 | — | Bosspider preparation, script clock and unsnapped return |
| X1 | [`82:DC78`](../native-code/x1/x1-shared-82dfc0.md) | `82:DC78` | `015C78` | 8/8 | 12 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`82:DF7F`](../native-code/x1/x1-shared-82dfc0.md) | `82:DF7F` | `015F7F` | 8/8 | 4 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`82:DFFC`](../native-code/x1/x1-shared-82dfc0.md) | `82:DFFC` | `015FFC` | 8/8 | 1 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`82:E038`](../native-code/x1/x1-shared-82dfc0.md) | `82:E038` | `016038` | 8/8 | 1 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`82:E07E`](../native-code/x1/x1-shared-82dfc0.md) | `82:E07E` | `01607E` | 8/8 | 1 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`82:E09A`](../native-code/x1/x1-shared-82dfc0.md) | `82:E09A` | `01609A` | 8/8 | 1 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`82:E212`](../native-code/x1/x1-shared-82dfc0.md) | `82:E212` | `016212` | 8/8 | 1 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`82:E239`](../native-code/x1/x1-shared-82dfc0.md) | `82:E239` | `016239` | 8/8 | 1 | — | Bosspider defeat submission, scattered effects and fixed-color transfer |
| X1 | [`80:BA09`](../native-code/x1/x1-service-8082c8.md) | `80:BA09` | `003A09` | 8/8 | 2 | — | NMI display gates, VRAM clears and three DMA queues |
| X1 | [`81:8258`](../native-code/x1/x1-service-80d2c1.md) | `81:8258` | `008258` | 8/8 | 1 | — | Alternate vehicle and actor passes during selector changes |

## Introduction owner branches and release gates

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:E8B5`](../native-code/x1/x1-shared-80e8b5.md) | `80:E8B5` | `0068B5` | 8/8 | 6 | — | Dialogue scrolling, row clear requests and three scene-specific rates |
| X1 | [`80:E8BE`](../native-code/x1/x1-shared-80e8b5.md) | `80:E8BE` | `0068BE` | 8/8 | 6 | — | Dialogue scrolling, row clear requests and three scene-specific rates |
| X1 | [`80:E8CD`](../native-code/x1/x1-shared-80e8b5.md) | `80:E8CD` | `0068CD` | 16/8 | 6 | — | Dialogue scrolling, row clear requests and three scene-specific rates |
| X1 | [`80:E906`](../native-code/x1/x1-shared-80e8b5.md) | `80:E906` | `006906` | 8/8 | 6 | — | Dialogue scrolling, row clear requests and three scene-specific rates |
| X1 | [`80:E913`](../native-code/x1/x1-shared-80e8b5.md) | `80:E913` | `006913` | 16/8 | 6 | — | Dialogue scrolling, row clear requests and three scene-specific rates |
| X1 | [`80:E926`](../native-code/x1/x1-shared-80e8b5.md) | `80:E926` | `006926` | 8/8 | 6 | — | Dialogue scrolling, row clear requests and three scene-specific rates |
| X1 | [`88:A626`](../native-code/x1/x1-shared-88a626.md) | `88:A626` | `042626` | 8/8 | 3 | — | Intro farewell, window signals and the last movement before handoff |
| X1 | [`88:A639`](../native-code/x1/x1-shared-88a626.md) | `88:A639` | `042639` | 8/8 | 1 | — | Intro farewell, window signals and the last movement before handoff |
| X1 | [`88:A65C`](../native-code/x1/x1-shared-88a626.md) | `88:A65C` | `04265C` | 8/8 | 1 | — | Intro farewell, window signals and the last movement before handoff |
| X1 | [`88:A619`](../native-code/x1/x1-shared-88a626.md) | `88:A619` | `042619` | 8/8 | 1 | — | Intro farewell, window signals and the last movement before handoff |
| X1 | [`88:A6C5`](../native-code/x1/x1-shared-88a626.md) | `88:A6C5` | `0426C5` | 8/8 | 3 | — | Intro farewell, window signals and the last movement before handoff |

## Scene bridge calls and actor dispatch

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:F722`](../native-code/x1/x1-shared-80f722.md) | `80:F722` | `007722` | 8/8 | 2 | — | Ordinary Cutter bridge, suspended flight and the pending refill byte |
| X1 | [`82:EDF9`](../native-code/x1/x1-shared-82edf9.md) | `82:EDF9` | `016DF9` | 8/8 | 4 | — | Stage portraits, equipment display and the sign that freezes a sequence |
| X1 | [`82:EE0D`](../native-code/x1/x1-shared-82edf9.md) | `82:EE0D` | `016E0D` | 8/8 | 1 | — | Stage portraits, equipment display and the sign that freezes a sequence |

## Wire Sponge guard and entry with the complete projectile-first scan

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:CED4`](../native-code/x2/x2-actor-barite-laser.md) | `00:CED4` | `004ED4` | 8/8 | 2 | — | Barite Laser mounts, firing delays and beam release |
| X2 | [`00:CEEE`](../native-code/x2/x2-actor-barite-laser.md) | `00:CEEE` | `004EEE` | 8/8 | 2 | — | Barite Laser mounts, firing delays and beam release |
| X2 | [`00:CF39`](../native-code/x2/x2-event-dispatch.md) | `00:CF39` | `004F39` | 8/8 | 2 | — | Type 2 camera admission, slot dispatch and retirement |
| X2 | [`03:D70E`](../native-code/x2/x2-pool-fa37-10.md) | `03:D70E` | `01D70E` | 8/8 | 2 | — | Projectile pool ID $10 and its eight subtype offsets |
| X2 | [`03:D7FD`](../native-code/x2/x2-pool-fa37-10.md) | `03:D7FD` | `01D7FD` | 8/8 | 2 | — | Projectile pool ID $10 and its eight subtype offsets |
| X2 | [`03:D85A`](../native-code/x2/x2-pool-fa37-10.md) | `03:D85A` | `01D85A` | 8/8 | 2 | — | Projectile pool ID $10 and its eight subtype offsets |
| X2 | [`03:D9D5`](../native-code/x2/x2-pool-fa37-10.md) | `03:D9D5` | `01D9D5` | 8/16 | 1 | — | Projectile pool ID $10 and its eight subtype offsets |
| X2 | [`03:EDB2`](../native-code/x2/x2-pool-f653-1f.md) | `03:EDB2` | `01EDB2` | 8/8 | 2 | — | X2 family 1 ID $1F linked actors, eight selectors and inherited state |
| X2 | [`04:A258`](../native-code/x2/x2-shared-04a1be.md) | `04:A258` | `022258` | 8/8 | 2 | — | Wire Sponge spin gate, facing and guard counter |

## Pararoid S-38 chassis, limb releases and short jump gravity

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:8516`](../native-code/x2/x2-shared-048516.md) | `04:8516` | `020516` | 8/8 | 5 | — | Pararoid S-38 chassis activation and emergence in both rooms |
| X2 | [`04:8533`](../native-code/x2/x2-shared-048516.md) | `04:8533` | `020533` | 8/8 | 2 | — | Pararoid S-38 chassis activation and emergence in both rooms |
| X2 | [`04:853C`](../native-code/x2/x2-shared-048516.md) | `04:853C` | `02053C` | 8/8 | 2 | — | Pararoid S-38 chassis activation and emergence in both rooms |
| X2 | [`04:8563`](../native-code/x2/x2-shared-048516.md) | `04:8563` | `020563` | 8/8 | 2 | — | Pararoid S-38 chassis activation and emergence in both rooms |
| X2 | [`04:857B`](../native-code/x2/x2-shared-048516.md) | `04:857B` | `02057B` | 8/8 | 2 | — | Pararoid S-38 chassis activation and emergence in both rooms |
| X2 | [`04:8584`](../native-code/x2/x2-shared-048516.md) | `04:8584` | `020584` | 8/8 | 2 | — | Pararoid S-38 chassis activation and emergence in both rooms |
| X2 | [`04:85A0`](../native-code/x2/x2-shared-048516.md) | `04:85A0` | `0205A0` | 8/8 | 2 | — | Pararoid S-38 chassis activation and emergence in both rooms |
| X2 | [`04:8607`](../native-code/x2/x2-shared-048607.md) | `04:8607` | `020607` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:85C9`](../native-code/x2/x2-shared-048607.md) | `04:85C9` | `0205C9` | 8/8 | 7 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:860F`](../native-code/x2/x2-shared-048607.md) | `04:860F` | `02060F` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8663`](../native-code/x2/x2-shared-048607.md) | `04:8663` | `020663` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8674`](../native-code/x2/x2-shared-048607.md) | `04:8674` | `020674` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:86D6`](../native-code/x2/x2-shared-048607.md) | `04:86D6` | `0206D6` | 8/8 | 2 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:86E7`](../native-code/x2/x2-shared-048607.md) | `04:86E7` | `0206E7` | 8/8 | 2 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8714`](../native-code/x2/x2-shared-048607.md) | `04:8714` | `020714` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8725`](../native-code/x2/x2-shared-048607.md) | `04:8725` | `020725` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8749`](../native-code/x2/x2-shared-048607.md) | `04:8749` | `020749` | 8/8 | 2 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8923`](../native-code/x2/x2-shared-048607.md) | `04:8923` | `020923` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8932`](../native-code/x2/x2-shared-048607.md) | `04:8932` | `020932` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:893A`](../native-code/x2/x2-shared-048607.md) | `04:893A` | `02093A` | 8/8 | 3 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:8948`](../native-code/x2/x2-shared-048607.md) | `04:8948` | `020948` | 8/8 | 4 | — | Pararoid S-38 action bands, jump preparation and field timing |
| X2 | [`04:87F8`](../native-code/x2/x2-shared-0487f8.md) | `04:87F8` | `0207F8` | 8/8 | 4 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:869D`](../native-code/x2/x2-shared-0487f8.md) | `04:869D` | `02069D` | 8/8 | 4 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:87CB`](../native-code/x2/x2-shared-0487f8.md) | `04:87CB` | `0207CB` | 8/8 | 5 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:8810`](../native-code/x2/x2-shared-0487f8.md) | `04:8810` | `020810` | 8/8 | 5 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:8811`](../native-code/x2/x2-shared-0487f8.md) | `04:8811` | `020811` | 8/8 | 3 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:8821`](../native-code/x2/x2-shared-0487f8.md) | `04:8821` | `020821` | 8/8 | 4 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:8830`](../native-code/x2/x2-shared-0487f8.md) | `04:8830` | `020830` | 8/8 | 3 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:883E`](../native-code/x2/x2-shared-0487f8.md) | `04:883E` | `02083E` | 8/8 | 3 | — | Pararoid S-38 landing priority and long-jump limb release |
| X2 | [`04:884C`](../native-code/x2/x2-shared-0487f8.md) | `04:884C` | `02084C` | 8/8 | 1 | — | Pararoid S-38 landing priority and long-jump limb release |

## Magna Centipede jumps and reversal across two arenas

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:AC3E`](../native-code/x2/x2-shared-04ac3e.md) | `04:AC3E` | `022C3E` | 8/8 | 3 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:AC46`](../native-code/x2/x2-shared-04ac3e.md) | `04:AC46` | `022C46` | 8/8 | 3 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:AC54`](../native-code/x2/x2-shared-04ac3e.md) | `04:AC54` | `022C54` | 8/8 | 2 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:AC65`](../native-code/x2/x2-shared-04ac3e.md) | `04:AC65` | `022C65` | 8/8 | 2 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:B1FA`](../native-code/x2/x2-shared-04ac3e.md) | `04:B1FA` | `0231FA` | 8/8 | 4 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:B205`](../native-code/x2/x2-shared-04ac3e.md) | `04:B205` | `023205` | 8/8 | 2 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:B213`](../native-code/x2/x2-shared-04ac3e.md) | `04:B213` | `023213` | 8/8 | 4 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:B2F2`](../native-code/x2/x2-shared-04ac3e.md) | `04:B2F2` | `0232F2` | 8/8 | 3 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:B352`](../native-code/x2/x2-shared-04ac3e.md) | `04:B352` | `023352` | 8/8 | 5 | — | Magna Centipede arrival, tail slot order and gauge handoff |
| X2 | [`04:AE6F`](../native-code/x2/x2-shared-04ae6f.md) | `04:AE6F` | `022E6F` | 8/8 | 1 | — | Magna Centipede floor and ceiling landing command on original terrain |
| X2 | [`04:AE51`](../native-code/x2/x2-shared-04ae6f.md) | `04:AE51` | `022E51` | 8/8 | 1 | — | Magna Centipede floor and ceiling landing command on original terrain |
| X2 | [`04:AE5C`](../native-code/x2/x2-shared-04ae6f.md) | `04:AE5C` | `022E5C` | 8/8 | 1 | — | Magna Centipede floor and ceiling landing command on original terrain |
| X2 | [`04:AE65`](../native-code/x2/x2-shared-04ae6f.md) | `04:AE65` | `022E65` | 8/8 | 1 | — | Magna Centipede floor and ceiling landing command on original terrain |
| X2 | [`04:AE7A`](../native-code/x2/x2-shared-04ae6f.md) | `04:AE7A` | `022E7A` | 8/8 | 1 | — | Magna Centipede floor and ceiling landing command on original terrain |
| X2 | [`04:AE80`](../native-code/x2/x2-shared-04ae6f.md) | `04:AE80` | `022E80` | 8/8 | 1 | — | Magna Centipede floor and ceiling landing command on original terrain |
| X2 | [`04:AE8C`](../native-code/x2/x2-shared-04ae6f.md) | `04:AE8C` | `022E8C` | 8/8 | 1 | — | Magna Centipede floor and ceiling landing command on original terrain |

## Magna Centipede attraction, release and follow-up selectors

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:B254`](../native-code/x2/x2-shared-04b254.md) | `04:B254` | `023254` | 8/8 | 3 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B224`](../native-code/x2/x2-shared-04b254.md) | `04:B224` | `023224` | 8/8 | 5 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B22F`](../native-code/x2/x2-shared-04b254.md) | `04:B22F` | `02322F` | 8/8 | 3 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B247`](../native-code/x2/x2-shared-04b254.md) | `04:B247` | `023247` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B276`](../native-code/x2/x2-shared-04b254.md) | `04:B276` | `023276` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B289`](../native-code/x2/x2-shared-04b254.md) | `04:B289` | `023289` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B28D`](../native-code/x2/x2-shared-04b254.md) | `04:B28D` | `02328D` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B317`](../native-code/x2/x2-shared-04b254.md) | `04:B317` | `023317` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B4EE`](../native-code/x2/x2-shared-04b254.md) | `04:B4EE` | `0234EE` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B547`](../native-code/x2/x2-shared-04b254.md) | `04:B547` | `023547` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B580`](../native-code/x2/x2-shared-04b254.md) | `04:B580` | `023580` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B5B9`](../native-code/x2/x2-shared-04b254.md) | `04:B5B9` | `0235B9` | 8/8 | 4 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:B735`](../native-code/x2/x2-shared-04b254.md) | `04:B735` | `023735` | 16/8 | 3 | — | Magna Centipede pull helper, resistance and two post-publication checks |
| X2 | [`04:AFE9`](../native-code/x2/x2-shared-04afe9.md) | `04:AFE9` | `022FE9` | 8/8 | 2 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:AFD4`](../native-code/x2/x2-shared-04afe9.md) | `04:AFD4` | `022FD4` | 8/8 | 3 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:AFF6`](../native-code/x2/x2-shared-04afe9.md) | `04:AFF6` | `022FF6` | 8/8 | 2 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B00C`](../native-code/x2/x2-shared-04afe9.md) | `04:B00C` | `02300C` | 8/8 | 4 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B039`](../native-code/x2/x2-shared-04afe9.md) | `04:B039` | `023039` | 8/8 | 3 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B072`](../native-code/x2/x2-shared-04afe9.md) | `04:B072` | `023072` | 8/8 | 2 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B08B`](../native-code/x2/x2-shared-04afe9.md) | `04:B08B` | `02308B` | 8/8 | 2 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B097`](../native-code/x2/x2-shared-04afe9.md) | `04:B097` | `023097` | 8/8 | 3 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B0AE`](../native-code/x2/x2-shared-04afe9.md) | `04:B0AE` | `0230AE` | 8/8 | 3 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B5F4`](../native-code/x2/x2-shared-04afe9.md) | `04:B5F4` | `0235F4` | 8/8 | 4 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B620`](../native-code/x2/x2-shared-04afe9.md) | `04:B620` | `023620` | 8/8 | 5 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B668`](../native-code/x2/x2-shared-04afe9.md) | `04:B668` | `023668` | 8/8 | 3 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B67F`](../native-code/x2/x2-shared-04afe9.md) | `04:B67F` | `02367F` | 8/8 | 2 | — | Magna Centipede grab handshake, struggle deadline and grip pulse |
| X2 | [`04:B299`](../native-code/x2/x2-shared-04b299.md) | `04:B299` | `023299` | 8/8 | 3 | — | Magna Centipede throw allocation and first displacement within the actor pass |
| X2 | [`04:B28E`](../native-code/x2/x2-shared-04b299.md) | `04:B28E` | `02328E` | 8/8 | 3 | — | Magna Centipede throw allocation and first displacement within the actor pass |
| X2 | [`04:B2BB`](../native-code/x2/x2-shared-04b299.md) | `04:B2BB` | `0232BB` | 8/8 | 3 | — | Magna Centipede throw allocation and first displacement within the actor pass |
| X2 | [`04:B714`](../native-code/x2/x2-shared-04b299.md) | `04:B714` | `023714` | 8/8 | 4 | — | Magna Centipede throw allocation and first displacement within the actor pass |

## X-Hunter encounters in seven stages, entrance, dialogue, map repair and return

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:B8A8`](../native-code/x2/x2-shared-04b8a8.md) | `04:B8A8` | `0238A8` | 8/8 | 4 | — | Roaming Agile arrival, the seen bit and the thirty-third HP check |
| X2 | [`04:B91B`](../native-code/x2/x2-shared-04b91b.md) | `04:B91B` | `02391B` | 8/8 | 2 | — | Roaming Agile damage, award write and two routes to the farewell |
| X2 | [`04:BB34`](../native-code/x2/x2-shared-04b91b.md) | `04:BB34` | `023B34` | 8/8 | 1 | — | Roaming Agile damage, award write and two routes to the farewell |
| X2 | [`04:BB64`](../native-code/x2/x2-shared-04bb64.md) | `04:BB64` | `023B64` | 8/8 | 2 | — | X-Hunter departure, reward message, room unlock and exit map writes |

## Agile combat checks, ground approach and projectile release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:B968`](../native-code/x2/x2-shared-04b968.md) | `04:B968` | `023968` | 8/8 | 7 | — | Roaming Agile decision bands, turn and wait actions |
| X2 | [`04:BD6F`](../native-code/x2/x2-shared-04b968.md) | `04:BD6F` | `023D6F` | 8/8 | 7 | — | Roaming Agile decision bands, turn and wait actions |
| X2 | [`04:B996`](../native-code/x2/x2-shared-04b996.md) | `04:B996` | `023996` | 8/8 | 4 | — | Roaming Agile dash, two contact origins and the temporary row-zero receiver |
| X2 | [`04:BD05`](../native-code/x2/x2-shared-04b996.md) | `04:BD05` | `023D05` | 8/8 | 4 | — | Roaming Agile dash, two contact origins and the temporary row-zero receiver |
| X2 | [`04:BA0B`](../native-code/x2/x2-shared-04ba0b.md) | `04:BA0B` | `023A0B` | 8/8 | 2 | — | Roaming Agile rise, landing latency and projectile timing in scheduler order |

## Flame Stag entrance, contact with the arena and head anchor carry

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:BF3E`](../native-code/x2/x2-shared-04bf3e.md) | `04:BF3E` | `023F3E` | 8/8 | 4 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:BEB4`](../native-code/x2/x2-shared-04bf3e.md) | `04:BEB4` | `023EB4` | 8/8 | 5 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:BF68`](../native-code/x2/x2-shared-04bf3e.md) | `04:BF68` | `023F68` | 8/16 | 4 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:BF93`](../native-code/x2/x2-shared-04bf3e.md) | `04:BF93` | `023F93` | 8/8 | 4 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:BFBF`](../native-code/x2/x2-shared-04bf3e.md) | `04:BFBF` | `023FBF` | 8/8 | 2 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:BFFB`](../native-code/x2/x2-shared-04bf3e.md) | `04:BFFB` | `023FFB` | 8/8 | 1 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:C01F`](../native-code/x2/x2-shared-04bf3e.md) | `04:C01F` | `02401F` | 8/8 | 1 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:C032`](../native-code/x2/x2-shared-04bf3e.md) | `04:C032` | `024032` | 8/8 | 1 | — | Flame Stag room admission, the unchecked head slot and entrance rebound |
| X2 | [`04:C98C`](../native-code/x2/x2-shared-04c98c.md) | `04:C98C` | `02498C` | 8/16 | 6 | — | Flame Stag head flame uses horizontal carry in its vertical anchor |
| X2 | [`04:C923`](../native-code/x2/x2-shared-04c98c.md) | `04:C923` | `024923` | 8/8 | 5 | — | Flame Stag head flame uses horizontal carry in its vertical anchor |
| X2 | [`04:C92C`](../native-code/x2/x2-shared-04c98c.md) | `04:C92C` | `02492C` | 8/8 | 5 | — | Flame Stag head flame uses horizontal carry in its vertical anchor |
| X2 | [`04:C962`](../native-code/x2/x2-shared-04c98c.md) | `04:C962` | `024962` | 8/8 | 5 | — | Flame Stag head flame uses horizontal carry in its vertical anchor |
| X2 | [`04:C9B1`](../native-code/x2/x2-shared-04c98c.md) | `04:C9B1` | `0249B1` | 16/16 | 6 | — | Flame Stag head flame uses horizontal carry in its vertical anchor |
| X2 | [`04:C9C7`](../native-code/x2/x2-shared-04c98c.md) | `04:C9C7` | `0249C7` | 16/16 | 6 | — | Flame Stag head flame uses horizontal carry in its vertical anchor |
| X2 | [`04:CA07`](../native-code/x2/x2-shared-04c98c.md) | `04:CA07` | `024A07` | 8/8 | 1 | — | Flame Stag head flame uses horizontal carry in its vertical anchor |

## Flame Stag jump paths and landing in both arenas

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:C357`](../native-code/x2/x2-shared-04c357.md) | `04:C357` | `024357` | 8/8 | 2 | — | Flame Stag wall jumps, corrected heights and the first ordinary decision |
| X2 | [`04:C373`](../native-code/x2/x2-shared-04c357.md) | `04:C373` | `024373` | 8/8 | 2 | — | Flame Stag wall jumps, corrected heights and the first ordinary decision |
| X2 | [`04:C3B6`](../native-code/x2/x2-shared-04c357.md) | `04:C3B6` | `0243B6` | 8/8 | 1 | — | Flame Stag wall jumps, corrected heights and the first ordinary decision |
| X2 | [`04:C3E2`](../native-code/x2/x2-shared-04c357.md) | `04:C3E2` | `0243E2` | 8/8 | 2 | — | Flame Stag wall jumps, corrected heights and the first ordinary decision |
| X2 | [`04:C41E`](../native-code/x2/x2-shared-04c357.md) | `04:C41E` | `02441E` | 8/8 | 1 | — | Flame Stag wall jumps, corrected heights and the first ordinary decision |
| X2 | [`04:C447`](../native-code/x2/x2-shared-04c357.md) | `04:C447` | `024447` | 8/8 | 1 | — | Flame Stag wall jumps, corrected heights and the first ordinary decision |

## Flame Stag dash and grab charge, release and first contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:C48B`](../native-code/x2/x2-shared-04c48b.md) | `04:C48B` | `02448B` | 8/8 | 4 | — | Flame Stag dash counts its opening visit and skips the terminal move |
| X2 | [`04:C454`](../native-code/x2/x2-shared-04c48b.md) | `04:C454` | `024454` | 8/8 | 4 | — | Flame Stag dash counts its opening visit and skips the terminal move |
| X2 | [`04:C4FA`](../native-code/x2/x2-shared-04c48b.md) | `04:C4FA` | `0244FA` | 8/8 | 3 | — | Flame Stag dash counts its opening visit and skips the terminal move |
| X2 | [`04:C722`](../native-code/x2/x2-shared-04c722.md) | `04:C722` | `024722` | 8/8 | 4 | — | Flame Stag grab charge, asymmetric catch boundary and wall exit |
| X2 | [`04:C6D3`](../native-code/x2/x2-shared-04c722.md) | `04:C6D3` | `0246D3` | 8/8 | 4 | — | Flame Stag grab charge, asymmetric catch boundary and wall exit |
| X2 | [`04:C6EE`](../native-code/x2/x2-shared-04c722.md) | `04:C6EE` | `0246EE` | 8/8 | 4 | — | Flame Stag grab charge, asymmetric catch boundary and wall exit |
| X2 | [`04:C785`](../native-code/x2/x2-shared-04c722.md) | `04:C785` | `024785` | 8/8 | 3 | — | Flame Stag grab charge, asymmetric catch boundary and wall exit |

## Flame Stag air ascent and volley contact windows

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:C5A1`](../native-code/x2/x2-shared-04c5a1.md) | `04:C5A1` | `0245A1` | 8/8 | 4 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C51B`](../native-code/x2/x2-shared-04c5a1.md) | `04:C51B` | `02451B` | 8/8 | 4 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C52E`](../native-code/x2/x2-shared-04c5a1.md) | `04:C52E` | `02452E` | 8/8 | 4 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C560`](../native-code/x2/x2-shared-04c5a1.md) | `04:C560` | `024560` | 8/8 | 4 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C57C`](../native-code/x2/x2-shared-04c5a1.md) | `04:C57C` | `02457C` | 8/8 | 4 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C5A6`](../native-code/x2/x2-shared-04c5a1.md) | `04:C5A6` | `0245A6` | 8/8 | 3 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C5D1`](../native-code/x2/x2-shared-04c5a1.md) | `04:C5D1` | `0245D1` | 8/8 | 3 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C5F3`](../native-code/x2/x2-shared-04c5a1.md) | `04:C5F3` | `0245F3` | 8/8 | 3 | — | Flame Stag wall rise and the width of the receiver check on allocation failure |
| X2 | [`04:C6B9`](../native-code/x2/x2-shared-04c6b9.md) | `04:C6B9` | `0246B9` | 8/8 | 2 | — | Flame Stag paired shots, second marker and rest |
| X2 | [`04:C610`](../native-code/x2/x2-shared-04c6b9.md) | `04:C610` | `024610` | 8/8 | 3 | — | Flame Stag paired shots, second marker and rest |
| X2 | [`04:C6CA`](../native-code/x2/x2-shared-04c6b9.md) | `04:C6CA` | `0246CA` | 8/8 | 2 | — | Flame Stag paired shots, second marker and rest |

## Sigma palette target, transformation and escape after the second body

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:979C`](../native-code/x3/x3-shared-05979c.md) | `05:979C` | `02979C` | 8/8 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9518`](../native-code/x3/x3-shared-05979c.md) | `05:9518` | `029518` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9525`](../native-code/x3/x3-shared-05979c.md) | `05:9525` | `029525` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9529`](../native-code/x3/x3-shared-05979c.md) | `05:9529` | `029529` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:954F`](../native-code/x3/x3-shared-05979c.md) | `05:954F` | `02954F` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9575`](../native-code/x3/x3-shared-05979c.md) | `05:9575` | `029575` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9594`](../native-code/x3/x3-shared-05979c.md) | `05:9594` | `029594` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:962A`](../native-code/x3/x3-shared-05979c.md) | `05:962A` | `02962A` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9665`](../native-code/x3/x3-shared-05979c.md) | `05:9665` | `029665` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9726`](../native-code/x3/x3-shared-05979c.md) | `05:9726` | `029726` | 8/8 | 4 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:973B`](../native-code/x3/x3-shared-05979c.md) | `05:973B` | `02973B` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9743`](../native-code/x3/x3-shared-05979c.md) | `05:9743` | `029743` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9750`](../native-code/x3/x3-shared-05979c.md) | `05:9750` | `029750` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9752`](../native-code/x3/x3-shared-05979c.md) | `05:9752` | `029752` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:976A`](../native-code/x3/x3-shared-05979c.md) | `05:976A` | `02976A` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9770`](../native-code/x3/x3-shared-05979c.md) | `05:9770` | `029770` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9783`](../native-code/x3/x3-shared-05979c.md) | `05:9783` | `029783` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:978B`](../native-code/x3/x3-shared-05979c.md) | `05:978B` | `02978B` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9791`](../native-code/x3/x3-shared-05979c.md) | `05:9791` | `029791` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:97A8`](../native-code/x3/x3-shared-05979c.md) | `05:97A8` | `0297A8` | 16/16 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:97B2`](../native-code/x3/x3-shared-05979c.md) | `05:97B2` | `0297B2` | 16/16 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:97C9`](../native-code/x3/x3-shared-05979c.md) | `05:97C9` | `0297C9` | 8/8 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:97D4`](../native-code/x3/x3-shared-05979c.md) | `05:97D4` | `0297D4` | 16/16 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:97E4`](../native-code/x3/x3-shared-05979c.md) | `05:97E4` | `0297E4` | 8/16 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:97EF`](../native-code/x3/x3-shared-05979c.md) | `05:97EF` | `0297EF` | 8/8 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9986`](../native-code/x3/x3-shared-05979c.md) | `05:9986` | `029986` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:999D`](../native-code/x3/x3-shared-05979c.md) | `05:999D` | `02999D` | 16/16 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9ADA`](../native-code/x3/x3-shared-05979c.md) | `05:9ADA` | `029ADA` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9B4D`](../native-code/x3/x3-shared-05979c.md) | `05:9B4D` | `029B4D` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9B5D`](../native-code/x3/x3-shared-05979c.md) | `05:9B5D` | `029B5D` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9B83`](../native-code/x3/x3-shared-05979c.md) | `05:9B83` | `029B83` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9B9F`](../native-code/x3/x3-shared-05979c.md) | `05:9B9F` | `029B9F` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9BCF`](../native-code/x3/x3-shared-05979c.md) | `05:9BCF` | `029BCF` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`07:8F19`](../native-code/x3/x3-shared-05979c.md) | `07:8F19` | `038F19` | 8/16 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`07:8F2D`](../native-code/x3/x3-shared-05979c.md) | `07:8F2D` | `038F2D` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`07:8F3B`](../native-code/x3/x3-shared-05979c.md) | `07:8F3B` | `038F3B` | 8/16 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9DAD`](../native-code/x3/x3-shared-05979c.md) | `05:9DAD` | `029DAD` | 8/8 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9DC0`](../native-code/x3/x3-shared-05979c.md) | `05:9DC0` | `029DC0` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9DDA`](../native-code/x3/x3-shared-05979c.md) | `05:9DDA` | `029DDA` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9DF2`](../native-code/x3/x3-shared-05979c.md) | `05:9DF2` | `029DF2` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9DFA`](../native-code/x3/x3-shared-05979c.md) | `05:9DFA` | `029DFA` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E00`](../native-code/x3/x3-shared-05979c.md) | `05:9E00` | `029E00` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E10`](../native-code/x3/x3-shared-05979c.md) | `05:9E10` | `029E10` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E14`](../native-code/x3/x3-shared-05979c.md) | `05:9E14` | `029E14` | 8/8 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E2A`](../native-code/x3/x3-shared-05979c.md) | `05:9E2A` | `029E2A` | 8/16 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E43`](../native-code/x3/x3-shared-05979c.md) | `05:9E43` | `029E43` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E51`](../native-code/x3/x3-shared-05979c.md) | `05:9E51` | `029E51` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E5A`](../native-code/x3/x3-shared-05979c.md) | `05:9E5A` | `029E5A` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E5F`](../native-code/x3/x3-shared-05979c.md) | `05:9E5F` | `029E5F` | 8/8 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E67`](../native-code/x3/x3-shared-05979c.md) | `05:9E67` | `029E67` | 8/16 | 3 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9E75`](../native-code/x3/x3-shared-05979c.md) | `05:9E75` | `029E75` | 8/16 | 1 | — | Sigma phase changes, the odd palette boundary and the virus handoff |
| X3 | [`05:9FAE`](../native-code/x3/x3-shared-05979c.md) | `05:9FAE` | `029FAE` | 8/8 | 2 | — | Sigma phase changes, the odd palette boundary and the virus handoff |

## Dr. Doppler two palette ramps, resource change and release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`13:DA22`](../native-code/x3/x3-shared-13da22.md) | `13:DA22` | `09DA22` | 8/8 | 5 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D634`](../native-code/x3/x3-shared-13da22.md) | `13:D634` | `09D634` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D746`](../native-code/x3/x3-shared-13da22.md) | `13:D746` | `09D746` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D762`](../native-code/x3/x3-shared-13da22.md) | `13:D762` | `09D762` | 8/8 | 5 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D76F`](../native-code/x3/x3-shared-13da22.md) | `13:D76F` | `09D76F` | 8/8 | 5 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D773`](../native-code/x3/x3-shared-13da22.md) | `13:D773` | `09D773` | 8/8 | 5 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D785`](../native-code/x3/x3-shared-13da22.md) | `13:D785` | `09D785` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D799`](../native-code/x3/x3-shared-13da22.md) | `13:D799` | `09D799` | 8/8 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D7B5`](../native-code/x3/x3-shared-13da22.md) | `13:D7B5` | `09D7B5` | 8/8 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D7E5`](../native-code/x3/x3-shared-13da22.md) | `13:D7E5` | `09D7E5` | 8/8 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D937`](../native-code/x3/x3-shared-13da22.md) | `13:D937` | `09D937` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:D940`](../native-code/x3/x3-shared-13da22.md) | `13:D940` | `09D940` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DA35`](../native-code/x3/x3-shared-13da22.md) | `13:DA35` | `09DA35` | 8/8 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DA39`](../native-code/x3/x3-shared-13da22.md) | `13:DA39` | `09DA39` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DA4A`](../native-code/x3/x3-shared-13da22.md) | `13:DA4A` | `09DA4A` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DA4C`](../native-code/x3/x3-shared-13da22.md) | `13:DA4C` | `09DA4C` | 8/8 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DA80`](../native-code/x3/x3-shared-13da22.md) | `13:DA80` | `09DA80` | 8/8 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DA8C`](../native-code/x3/x3-shared-13da22.md) | `13:DA8C` | `09DA8C` | 16/16 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DA97`](../native-code/x3/x3-shared-13da22.md) | `13:DA97` | `09DA97` | 16/16 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DAB2`](../native-code/x3/x3-shared-13da22.md) | `13:DAB2` | `09DAB2` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DAC4`](../native-code/x3/x3-shared-13da22.md) | `13:DAC4` | `09DAC4` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DAC8`](../native-code/x3/x3-shared-13da22.md) | `13:DAC8` | `09DAC8` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DAD8`](../native-code/x3/x3-shared-13da22.md) | `13:DAD8` | `09DAD8` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DADD`](../native-code/x3/x3-shared-13da22.md) | `13:DADD` | `09DADD` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DAF3`](../native-code/x3/x3-shared-13da22.md) | `13:DAF3` | `09DAF3` | 16/16 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DAFF`](../native-code/x3/x3-shared-13da22.md) | `13:DAFF` | `09DAFF` | 16/16 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB0A`](../native-code/x3/x3-shared-13da22.md) | `13:DB0A` | `09DB0A` | 16/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB20`](../native-code/x3/x3-shared-13da22.md) | `13:DB20` | `09DB20` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB35`](../native-code/x3/x3-shared-13da22.md) | `13:DB35` | `09DB35` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB3D`](../native-code/x3/x3-shared-13da22.md) | `13:DB3D` | `09DB3D` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB4D`](../native-code/x3/x3-shared-13da22.md) | `13:DB4D` | `09DB4D` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB53`](../native-code/x3/x3-shared-13da22.md) | `13:DB53` | `09DB53` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB58`](../native-code/x3/x3-shared-13da22.md) | `13:DB58` | `09DB58` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB6F`](../native-code/x3/x3-shared-13da22.md) | `13:DB6F` | `09DB6F` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB80`](../native-code/x3/x3-shared-13da22.md) | `13:DB80` | `09DB80` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB86`](../native-code/x3/x3-shared-13da22.md) | `13:DB86` | `09DB86` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB8C`](../native-code/x3/x3-shared-13da22.md) | `13:DB8C` | `09DB8C` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB8F`](../native-code/x3/x3-shared-13da22.md) | `13:DB8F` | `09DB8F` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`13:DB92`](../native-code/x3/x3-shared-13da22.md) | `13:DB92` | `09DB92` | 8/8 | 3 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:E1FD`](../native-code/x3/x3-shared-13da22.md) | `02:E1FD` | `0161FD` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:E224`](../native-code/x3/x3-shared-13da22.md) | `02:E224` | `016224` | 16/16 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:E23D`](../native-code/x3/x3-shared-13da22.md) | `02:E23D` | `01623D` | 16/16 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:E24B`](../native-code/x3/x3-shared-13da22.md) | `02:E24B` | `01624B` | 8/8 | 1 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:DF92`](../native-code/x3/x3-shared-13da22.md) | `02:DF92` | `015F92` | 8/16 | 4 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:F35B`](../native-code/x3/x3-shared-13da22.md) | `02:F35B` | `01735B` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:F35F`](../native-code/x3/x3-shared-13da22.md) | `02:F35F` | `01735F` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:F367`](../native-code/x3/x3-shared-13da22.md) | `02:F367` | `017367` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |
| X3 | [`02:F36B`](../native-code/x3/x3-shared-13da22.md) | `02:F36B` | `01736B` | 8/8 | 2 | — | Dr. Doppler from a lethal hit through two local fades and player victory |

## Vile armor destruction, pilot availability, retreat and victory

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:A398`](../native-code/x3/x3-shared-05a398.md) | `05:A398` | `02A398` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`07:9514`](../native-code/x3/x3-shared-05a398.md) | `07:9514` | `039514` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`07:975C`](../native-code/x3/x3-shared-05a398.md) | `07:975C` | `03975C` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`07:95EA`](../native-code/x3/x3-shared-05a398.md) | `07:95EA` | `0395EA` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`07:96D2`](../native-code/x3/x3-shared-05a398.md) | `07:96D2` | `0396D2` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`07:970C`](../native-code/x3/x3-shared-05a398.md) | `07:970C` | `03970C` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A336`](../native-code/x3/x3-shared-05a398.md) | `05:A336` | `02A336` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A35A`](../native-code/x3/x3-shared-05a398.md) | `05:A35A` | `02A35A` | 8/16 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A387`](../native-code/x3/x3-shared-05a398.md) | `05:A387` | `02A387` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A3A6`](../native-code/x3/x3-shared-05a398.md) | `05:A3A6` | `02A3A6` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A3C3`](../native-code/x3/x3-shared-05a398.md) | `05:A3C3` | `02A3C3` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A3D3`](../native-code/x3/x3-shared-05a398.md) | `05:A3D3` | `02A3D3` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A3DE`](../native-code/x3/x3-shared-05a398.md) | `05:A3DE` | `02A3DE` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A3F2`](../native-code/x3/x3-shared-05a398.md) | `05:A3F2` | `02A3F2` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A426`](../native-code/x3/x3-shared-05a398.md) | `05:A426` | `02A426` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A433`](../native-code/x3/x3-shared-05a398.md) | `05:A433` | `02A433` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A43B`](../native-code/x3/x3-shared-05a398.md) | `05:A43B` | `02A43B` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A440`](../native-code/x3/x3-shared-05a398.md) | `05:A440` | `02A440` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AC73`](../native-code/x3/x3-shared-05a398.md) | `05:AC73` | `02AC73` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AC9D`](../native-code/x3/x3-shared-05a398.md) | `05:AC9D` | `02AC9D` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AEF0`](../native-code/x3/x3-shared-05a398.md) | `05:AEF0` | `02AEF0` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AEFF`](../native-code/x3/x3-shared-05a398.md) | `05:AEFF` | `02AEFF` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AF16`](../native-code/x3/x3-shared-05a398.md) | `05:AF16` | `02AF16` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AF56`](../native-code/x3/x3-shared-05a398.md) | `05:AF56` | `02AF56` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AF61`](../native-code/x3/x3-shared-05a398.md) | `05:AF61` | `02AF61` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AF73`](../native-code/x3/x3-shared-05a398.md) | `05:AF73` | `02AF73` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AF77`](../native-code/x3/x3-shared-05a398.md) | `05:AF77` | `02AF77` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AF87`](../native-code/x3/x3-shared-05a398.md) | `05:AF87` | `02AF87` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AFC2`](../native-code/x3/x3-shared-05a398.md) | `05:AFC2` | `02AFC2` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AFD9`](../native-code/x3/x3-shared-05a398.md) | `05:AFD9` | `02AFD9` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AFEE`](../native-code/x3/x3-shared-05a398.md) | `05:AFEE` | `02AFEE` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AFF6`](../native-code/x3/x3-shared-05a398.md) | `05:AFF6` | `02AFF6` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:B010`](../native-code/x3/x3-shared-05a398.md) | `05:B010` | `02B010` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A47D`](../native-code/x3/x3-shared-05a398.md) | `05:A47D` | `02A47D` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A48A`](../native-code/x3/x3-shared-05a398.md) | `05:A48A` | `02A48A` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A494`](../native-code/x3/x3-shared-05a398.md) | `05:A494` | `02A494` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A4DD`](../native-code/x3/x3-shared-05a398.md) | `05:A4DD` | `02A4DD` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A4FA`](../native-code/x3/x3-shared-05a398.md) | `05:A4FA` | `02A4FA` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A52D`](../native-code/x3/x3-shared-05a398.md) | `05:A52D` | `02A52D` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A553`](../native-code/x3/x3-shared-05a398.md) | `05:A553` | `02A553` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A56E`](../native-code/x3/x3-shared-05a398.md) | `05:A56E` | `02A56E` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A590`](../native-code/x3/x3-shared-05a398.md) | `05:A590` | `02A590` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A895`](../native-code/x3/x3-shared-05a398.md) | `05:A895` | `02A895` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A8A5`](../native-code/x3/x3-shared-05a398.md) | `05:A8A5` | `02A8A5` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A8C6`](../native-code/x3/x3-shared-05a398.md) | `05:A8C6` | `02A8C6` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A8DB`](../native-code/x3/x3-shared-05a398.md) | `05:A8DB` | `02A8DB` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A90C`](../native-code/x3/x3-shared-05a398.md) | `05:A90C` | `02A90C` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A918`](../native-code/x3/x3-shared-05a398.md) | `05:A918` | `02A918` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A922`](../native-code/x3/x3-shared-05a398.md) | `05:A922` | `02A922` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A938`](../native-code/x3/x3-shared-05a398.md) | `05:A938` | `02A938` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A953`](../native-code/x3/x3-shared-05a398.md) | `05:A953` | `02A953` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A970`](../native-code/x3/x3-shared-05a398.md) | `05:A970` | `02A970` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A978`](../native-code/x3/x3-shared-05a398.md) | `05:A978` | `02A978` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A981`](../native-code/x3/x3-shared-05a398.md) | `05:A981` | `02A981` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A98A`](../native-code/x3/x3-shared-05a398.md) | `05:A98A` | `02A98A` | 8/8 | 2 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:A9A1`](../native-code/x3/x3-shared-05a398.md) | `05:A9A1` | `02A9A1` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AA06`](../native-code/x3/x3-shared-05a398.md) | `05:AA06` | `02AA06` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AA23`](../native-code/x3/x3-shared-05a398.md) | `05:AA23` | `02AA23` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |
| X3 | [`05:AA29`](../native-code/x3/x3-shared-05a398.md) | `05:AA29` | `02AA29` | 8/8 | 1 | — | Vile's two armor handoffs, finishing hit and three pilot outcomes |

## Worm Seeker-R segment retirement and the Mosquitus handoff from Zero to X

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:B23B`](../native-code/x3/x3-shared-03b23b.md) | `03:B23B` | `01B23B` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`00:DA40`](../native-code/x3/x3-shared-03b23b.md) | `00:DA40` | `005A40` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`00:DA7A`](../native-code/x3/x3-shared-03b23b.md) | `00:DA7A` | `005A7A` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`01:FAC4`](../native-code/x3/x3-shared-03b23b.md) | `01:FAC4` | `00FAC4` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`01:FAEC`](../native-code/x3/x3-shared-03b23b.md) | `01:FAEC` | `00FAEC` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`01:FB11`](../native-code/x3/x3-shared-03b23b.md) | `01:FB11` | `00FB11` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`01:FB20`](../native-code/x3/x3-shared-03b23b.md) | `01:FB20` | `00FB20` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:A822`](../native-code/x3/x3-shared-03b23b.md) | `03:A822` | `01A822` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B1FD`](../native-code/x3/x3-shared-03b23b.md) | `03:B1FD` | `01B1FD` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B21C`](../native-code/x3/x3-shared-03b23b.md) | `03:B21C` | `01B21C` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B297`](../native-code/x3/x3-shared-03b23b.md) | `03:B297` | `01B297` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B29E`](../native-code/x3/x3-shared-03b23b.md) | `03:B29E` | `01B29E` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B2A7`](../native-code/x3/x3-shared-03b23b.md) | `03:B2A7` | `01B2A7` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B2B9`](../native-code/x3/x3-shared-03b23b.md) | `03:B2B9` | `01B2B9` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B2DC`](../native-code/x3/x3-shared-03b23b.md) | `03:B2DC` | `01B2DC` | 16/16 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B318`](../native-code/x3/x3-shared-03b23b.md) | `03:B318` | `01B318` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`03:B33D`](../native-code/x3/x3-shared-03b23b.md) | `03:B33D` | `01B33D` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`04:ACF8`](../native-code/x3/x3-shared-03b23b.md) | `04:ACF8` | `022CF8` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`04:AD23`](../native-code/x3/x3-shared-03b23b.md) | `04:AD23` | `022D23` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`04:D3B3`](../native-code/x3/x3-shared-03b23b.md) | `04:D3B3` | `0253B3` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`04:DC97`](../native-code/x3/x3-shared-03b23b.md) | `04:DC97` | `025C97` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:9303`](../native-code/x3/x3-shared-03b23b.md) | `08:9303` | `041303` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:9329`](../native-code/x3/x3-shared-03b23b.md) | `08:9329` | `041329` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:95E6`](../native-code/x3/x3-shared-03b23b.md) | `08:95E6` | `0415E6` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:95F7`](../native-code/x3/x3-shared-03b23b.md) | `08:95F7` | `0415F7` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:9608`](../native-code/x3/x3-shared-03b23b.md) | `08:9608` | `041608` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:9623`](../native-code/x3/x3-shared-03b23b.md) | `08:9623` | `041623` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:962B`](../native-code/x3/x3-shared-03b23b.md) | `08:962B` | `04162B` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:9634`](../native-code/x3/x3-shared-03b23b.md) | `08:9634` | `041634` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:963D`](../native-code/x3/x3-shared-03b23b.md) | `08:963D` | `04163D` | 8/8 | 2 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:9662`](../native-code/x3/x3-shared-03b23b.md) | `08:9662` | `041662` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:9675`](../native-code/x3/x3-shared-03b23b.md) | `08:9675` | `041675` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:96A3`](../native-code/x3/x3-shared-03b23b.md) | `08:96A3` | `0416A3` | 16/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:96B8`](../native-code/x3/x3-shared-03b23b.md) | `08:96B8` | `0416B8` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`08:96DC`](../native-code/x3/x3-shared-03b23b.md) | `08:96DC` | `0416DC` | 8/8 | 1 | — | Stage $0B room $5B, Zero's intervention and the saber grant |
| X3 | [`39:954C`](../native-code/x3/x3-shared-39954c.md) | `39:954C` | `1C954C` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`04:D5E5`](../native-code/x3/x3-shared-39954c.md) | `04:D5E5` | `0255E5` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`04:D61A`](../native-code/x3/x3-shared-39954c.md) | `04:D61A` | `02561A` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`04:D626`](../native-code/x3/x3-shared-39954c.md) | `04:D626` | `025626` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`04:D6AE`](../native-code/x3/x3-shared-39954c.md) | `04:D6AE` | `0256AE` | 8/8 | 3 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`04:D6FB`](../native-code/x3/x3-shared-39954c.md) | `04:D6FB` | `0256FB` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:9259`](../native-code/x3/x3-shared-39954c.md) | `39:9259` | `1C9259` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:926B`](../native-code/x3/x3-shared-39954c.md) | `39:926B` | `1C926B` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:9362`](../native-code/x3/x3-shared-39954c.md) | `39:9362` | `1C9362` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:9381`](../native-code/x3/x3-shared-39954c.md) | `39:9381` | `1C9381` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:9390`](../native-code/x3/x3-shared-39954c.md) | `39:9390` | `1C9390` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:94C1`](../native-code/x3/x3-shared-39954c.md) | `39:94C1` | `1C94C1` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:94CD`](../native-code/x3/x3-shared-39954c.md) | `39:94CD` | `1C94CD` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:94EB`](../native-code/x3/x3-shared-39954c.md) | `39:94EB` | `1C94EB` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:94F3`](../native-code/x3/x3-shared-39954c.md) | `39:94F3` | `1C94F3` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:94FC`](../native-code/x3/x3-shared-39954c.md) | `39:94FC` | `1C94FC` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:952D`](../native-code/x3/x3-shared-39954c.md) | `39:952D` | `1C952D` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:9541`](../native-code/x3/x3-shared-39954c.md) | `39:9541` | `1C9541` | 8/8 | 1 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:9654`](../native-code/x3/x3-shared-39954c.md) | `39:9654` | `1C9654` | 8/8 | 2 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:96B7`](../native-code/x3/x3-shared-39954c.md) | `39:96B7` | `1C96B7` | 8/8 | 2 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:96C7`](../native-code/x3/x3-shared-39954c.md) | `39:96C7` | `1C96C7` | 8/8 | 2 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:96CC`](../native-code/x3/x3-shared-39954c.md) | `39:96CC` | `1C96CC` | 16/8 | 2 | — | Worm Seeker-R chain retirement, effect gates and item outcome |
| X3 | [`39:96D2`](../native-code/x3/x3-shared-39954c.md) | `39:96D2` | `1C96D2` | 8/16 | 2 | — | Worm Seeker-R chain retirement, effect gates and item outcome |

## Saber motion on the ground and in the air

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:9C1E`](../native-code/x3/x3-shared-049c1e.md) | `04:9C1E` | `021C1E` | 8/8 | 7 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8D54`](../native-code/x3/x3-shared-049c1e.md) | `01:8D54` | `008D54` | 8/8 | 3 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8D6C`](../native-code/x3/x3-shared-049c1e.md) | `01:8D6C` | `008D6C` | 8/8 | 3 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8D8F`](../native-code/x3/x3-shared-049c1e.md) | `01:8D8F` | `008D8F` | 8/8 | 3 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8D9D`](../native-code/x3/x3-shared-049c1e.md) | `01:8D9D` | `008D9D` | 16/16 | 3 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8DEE`](../native-code/x3/x3-shared-049c1e.md) | `01:8DEE` | `008DEE` | 16/8 | 3 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8DF8`](../native-code/x3/x3-shared-049c1e.md) | `01:8DF8` | `008DF8` | 16/8 | 2 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8DFD`](../native-code/x3/x3-shared-049c1e.md) | `01:8DFD` | `008DFD` | 16/8 | 3 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8E07`](../native-code/x3/x3-shared-049c1e.md) | `01:8E07` | `008E07` | 8/8 | 2 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8E0B`](../native-code/x3/x3-shared-049c1e.md) | `01:8E0B` | `008E0B` | 8/16 | 2 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8E21`](../native-code/x3/x3-shared-049c1e.md) | `01:8E21` | `008E21` | 16/16 | 2 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8E4B`](../native-code/x3/x3-shared-049c1e.md) | `01:8E4B` | `008E4B` | 8/8 | 2 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8E9B`](../native-code/x3/x3-shared-049c1e.md) | `01:8E9B` | `008E9B` | 8/8 | 2 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`01:8EA6`](../native-code/x3/x3-shared-049c1e.md) | `01:8EA6` | `008EA6` | 8/8 | 2 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:807A`](../native-code/x3/x3-shared-049c1e.md) | `04:807A` | `02007A` | 8/16 | 8 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:80AC`](../native-code/x3/x3-shared-049c1e.md) | `04:80AC` | `0200AC` | 8/8 | 8 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:80BD`](../native-code/x3/x3-shared-049c1e.md) | `04:80BD` | `0200BD` | 8/8 | 8 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:80BE`](../native-code/x3/x3-shared-049c1e.md) | `04:80BE` | `0200BE` | 8/8 | 8 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:823F`](../native-code/x3/x3-shared-049c1e.md) | `04:823F` | `02023F` | 8/8 | 8 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:8244`](../native-code/x3/x3-shared-049c1e.md) | `04:8244` | `020244` | 8/16 | 8 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:9550`](../native-code/x3/x3-shared-049c1e.md) | `04:9550` | `021550` | 8/8 | 7 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:9558`](../native-code/x3/x3-shared-049c1e.md) | `04:9558` | `021558` | 8/16 | 7 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:9567`](../native-code/x3/x3-shared-049c1e.md) | `04:9567` | `021567` | 8/16 | 7 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:9BF9`](../native-code/x3/x3-shared-049c1e.md) | `04:9BF9` | `021BF9` | 8/8 | 6 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:9C01`](../native-code/x3/x3-shared-049c1e.md) | `04:9C01` | `021C01` | 8/16 | 6 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:9C10`](../native-code/x3/x3-shared-049c1e.md) | `04:9C10` | `021C10` | 8/8 | 6 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:9C1B`](../native-code/x3/x3-shared-049c1e.md) | `04:9C1B` | `021C1B` | 8/8 | 6 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:AF42`](../native-code/x3/x3-shared-049c1e.md) | `04:AF42` | `022F42` | 8/8 | 9 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:B3C1`](../native-code/x3/x3-shared-049c1e.md) | `04:B3C1` | `0233C1` | 8/16 | 8 | — | Z-Saber action clocks, falling speed and weapon scan order |
| X3 | [`04:B86C`](../native-code/x3/x3-shared-049c1e.md) | `04:B86C` | `02386C` | 8/8 | 7 | — | Z-Saber action clocks, falling speed and weapon scan order |

## Sting Chameleon flood condition and surface tiles

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:DFCA`](../native-code/x1/x1-shared-80dfca.md) | `80:DFCA` | `005FCA` | 16/8 | 3 | — | Full-speed background tracking for the fortress blend |

## Mud test and contact with the floor

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:992C`](../native-code/x1/x1-shared-84992c.md) | `84:992C` | `02192C` | 8/16 | 5 | — | X1 class $11 floor sinking and fractional carry |

## Floor material and mud classifier

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:D589`](../native-code/x2/x2-shared-08d589.md) | `08:D589` | `045589` | 8/16 | 1 | — | X2 class $11 floor sinking and fractional carry |

## Rolling Shield startup and facing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:9387`](../native-code/x1/x1-shared-839387.md) | `83:9387` | `019387` | 8/8 | 3 | — | Normal Rolling Shield startup before the first opposing-slot test |

## Spark Mandrill dash, wall contact and recovery

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:A068`](../native-code/x1/x1-shared-88a068.md) | `88:A068` | `042068` | 8/8 | 3 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0B2`](../native-code/x1/x1-shared-88a068.md) | `88:A0B2` | `0420B2` | 16/8 | 2 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0BE`](../native-code/x1/x1-shared-88a068.md) | `88:A0BE` | `0420BE` | 8/8 | 2 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0C3`](../native-code/x1/x1-shared-88a068.md) | `88:A0C3` | `0420C3` | 8/8 | 3 | — | Spark Mandrill running punch, stationary fallback and impact gates |

## Spark Mandrill admission and fixed color timing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:9BEE`](../native-code/x1/x1-shared-889bee.md) | `88:9BEE` | `041BEE` | 8/8 | 4 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |
| X1 | [`88:9C22`](../native-code/x1/x1-shared-889bee.md) | `88:9C22` | `041C22` | 8/8 | 4 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |
| X1 | [`88:9C38`](../native-code/x1/x1-shared-889bee.md) | `88:9C38` | `041C38` | 8/8 | 4 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |
| X1 | [`88:9C6F`](../native-code/x1/x1-shared-889bee.md) | `88:9C6F` | `041C6F` | 8/8 | 4 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |
| X1 | [`88:9C84`](../native-code/x1/x1-shared-889bee.md) | `88:9C84` | `041C84` | 8/8 | 4 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |
| X1 | [`88:9CB7`](../native-code/x1/x1-shared-889bee.md) | `88:9CB7` | `041CB7` | 8/8 | 3 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |
| X1 | [`88:9CE5`](../native-code/x1/x1-shared-889bee.md) | `88:9CE5` | `041CE5` | 8/8 | 3 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |
| X1 | [`88:9D05`](../native-code/x1/x1-shared-889bee.md) | `88:9D05` | `041D05` | 8/8 | 3 | — | Spark Mandrill admission, fixed-color subtraction and descent to the meter |

## Flooded pools through the live map upload queues

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:B584`](../native-code/x1/x1-service-80b58d.md) | `80:B584` | `003584` | 8/8 | 3 | — | Foreground and background preload build sixteen rows of paired transfer records |
| X1 | [`80:B58D`](../native-code/x1/x1-service-80b58d.md) | `80:B58D` | `00358D` | 8/8 | 3 | — | Foreground and background preload build sixteen rows of paired transfer records |
| X1 | [`80:B88A`](../native-code/x1/x1-service-80b58d.md) | `80:B88A` | `00388A` | 16/8 | 1 | — | Foreground and background preload build sixteen rows of paired transfer records |

## Missile and boss color windows through active channel updates

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`87:BD37`](../native-code/x1/x1-actor-missile.md) | `87:BD37` | `03BD37` | 16/8 | 2 | — | Missile receiver hit ordering and strip destruction |
| X1 | [`87:BD5F`](../native-code/x1/x1-actor-missile.md) | `87:BD5F` | `03BD5F` | 16/8 | 2 | — | Missile receiver hit ordering and strip destruction |
| X1 | [`88:ABF9`](../native-code/x1/x1-actor-5d.md) | `88:ABF9` | `042BF9` | 8/8 | 1 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AC90`](../native-code/x1/x1-actor-5d.md) | `88:AC90` | `042C90` | 8/8 | 2 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AC42`](../native-code/x1/x1-actor-5d.md) | `88:AC42` | `042C42` | 8/8 | 1 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:AD92`](../native-code/x1/x1-actor-5d.md) | `88:AD92` | `042D92` | 8/8 | 2 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:ADB9`](../native-code/x1/x1-actor-5d.md) | `88:ADB9` | `042DB9` | 8/8 | 2 | — | Rangda Bangda room dispatch, component synchronization and defeat |
| X1 | [`88:BC30`](../native-code/x1/x1-actor-61.md) | `88:BC30` | `043C30` | 8/8 | 1 | — | D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A |

## Sigma stage pad route and Bubble Crab rematch handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:C0BF`](../native-code/x2/x2-shared-07c0bf.md) | `07:C0BF` | `03C0BF` | 8/8 | 2 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C10D`](../native-code/x2/x2-shared-07c0bf.md) | `07:C10D` | `03C10D` | 8/8 | 2 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C13F`](../native-code/x2/x2-shared-07c0bf.md) | `07:C13F` | `03C13F` | 8/8 | 2 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C1C9`](../native-code/x2/x2-shared-07c0bf.md) | `07:C1C9` | `03C1C9` | 8/8 | 2 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C1CE`](../native-code/x2/x2-shared-07c0bf.md) | `07:C1CE` | `03C1CE` | 8/8 | 2 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C1FD`](../native-code/x2/x2-shared-07c0bf.md) | `07:C1FD` | `03C1FD` | 8/8 | 1 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C249`](../native-code/x2/x2-shared-07c0bf.md) | `07:C249` | `03C249` | 8/8 | 1 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C25A`](../native-code/x2/x2-shared-07c0bf.md) | `07:C25A` | `03C25A` | 8/8 | 2 | — | Bubble Crab through the hub pads, shared water and player handoff |
| X2 | [`07:C276`](../native-code/x2/x2-shared-07c0bf.md) | `07:C276` | `03C276` | 8/8 | 2 | — | Bubble Crab through the hub pads, shared water and player handoff |

## Flame Stag throw and lethal grab contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`04:C7CE`](../native-code/x2/x2-shared-04c7ce.md) | `04:C7CE` | `0247CE` | 8/8 | 2 | — | Flame Stag in checkpoint five, the two captures and the rebound |
| X2 | [`04:C804`](../native-code/x2/x2-shared-04c7ce.md) | `04:C804` | `024804` | 8/8 | 2 | — | Flame Stag in checkpoint five, the two captures and the rebound |
| X2 | [`04:C838`](../native-code/x2/x2-shared-04c7ce.md) | `04:C838` | `024838` | 8/8 | 1 | — | Flame Stag in checkpoint five, the two captures and the rebound |
| X2 | [`04:C8B7`](../native-code/x2/x2-shared-04c7ce.md) | `04:C8B7` | `0248B7` | 8/8 | 2 | — | Flame Stag in checkpoint five, the two captures and the rebound |
| X2 | [`04:C8E3`](../native-code/x2/x2-shared-04c7ce.md) | `04:C8E3` | `0248E3` | 8/8 | 2 | — | Flame Stag in checkpoint five, the two captures and the rebound |
| X2 | [`04:C90C`](../native-code/x2/x2-shared-04c7ce.md) | `04:C90C` | `02490C` | 8/8 | 1 | — | Flame Stag in checkpoint five, the two captures and the rebound |
| X2 | [`08:A726`](../native-code/x2/x2-shared-08a726.md) | `08:A726` | `042726` | 8/8 | 1 | — | Player action $16 selects a capture pose while retaining both velocity words |
| X2 | [`08:A731`](../native-code/x2/x2-shared-08a726.md) | `08:A731` | `042731` | 8/8 | 1 | — | Player action $16 selects a capture pose while retaining both velocity words |

## Mecha Arm claw weapon results, reflection and published X

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:8CF9`](../native-code/x2/x2-shared-078cf9.md) | `07:8CF9` | `038CF9` | 8/8 | 1 | — | Mecha Arm claw weapon results, reflection and published X |
| X2 | [`07:8D07`](../native-code/x2/x2-shared-078cf9.md) | `07:8D07` | `038D07` | 8/8 | 2 | — | Mecha Arm claw weapon results, reflection and published X |

## Crystal Snail room loader, rebounds and release from pad seven

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:B455`](../native-code/x2/x2-shared-07b455.md) | `07:B455` | `03B455` | 16/8 | 4 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B3DE`](../native-code/x2/x2-shared-07b455.md) | `07:B3DE` | `03B3DE` | 8/8 | 5 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B3E9`](../native-code/x2/x2-shared-07b455.md) | `07:B3E9` | `03B3E9` | 8/8 | 5 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B41E`](../native-code/x2/x2-shared-07b455.md) | `07:B41E` | `03B41E` | 8/8 | 5 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B464`](../native-code/x2/x2-shared-07b455.md) | `07:B464` | `03B464` | 8/8 | 3 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B489`](../native-code/x2/x2-shared-07b455.md) | `07:B489` | `03B489` | 8/8 | 3 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B4CC`](../native-code/x2/x2-shared-07b455.md) | `07:B4CC` | `03B4CC` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B4E6`](../native-code/x2/x2-shared-07b455.md) | `07:B4E6` | `03B4E6` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B4F9`](../native-code/x2/x2-shared-07b455.md) | `07:B4F9` | `03B4F9` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B514`](../native-code/x2/x2-shared-07b455.md) | `07:B514` | `03B514` | 8/8 | 3 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B54D`](../native-code/x2/x2-shared-07b455.md) | `07:B54D` | `03B54D` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B559`](../native-code/x2/x2-shared-07b455.md) | `07:B559` | `03B559` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B57A`](../native-code/x2/x2-shared-07b455.md) | `07:B57A` | `03B57A` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B5A1`](../native-code/x2/x2-shared-07b455.md) | `07:B5A1` | `03B5A1` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:B5AE`](../native-code/x2/x2-shared-07b455.md) | `07:B5AE` | `03B5AE` | 8/8 | 3 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:BD8E`](../native-code/x2/x2-shared-07b455.md) | `07:BD8E` | `03BD8E` | 8/8 | 2 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |
| X2 | [`07:BE6F`](../native-code/x2/x2-shared-07b455.md) | `07:BE6F` | `03BE6F` | 8/8 | 4 | — | Crystal Snail from ordinary and pad seven admission through five rebounds and HP release |

## Foreground event admission and travel across the door

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`39:B9FD`](../native-code/x3/x3-shared-39b9fd.md) | `39:B9FD` | `1CB9FD` | 8/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:9C51`](../native-code/x3/x3-shared-39b9fd.md) | `00:9C51` | `001C51` | 8/8 | 2 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DA23`](../native-code/x3/x3-shared-39b9fd.md) | `00:DA23` | `005A23` | 8/8 | 2 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DA2D`](../native-code/x3/x3-shared-39b9fd.md) | `00:DA2D` | `005A2D` | 8/8 | 2 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DB62`](../native-code/x3/x3-shared-39b9fd.md) | `00:DB62` | `005B62` | 16/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DB83`](../native-code/x3/x3-shared-39b9fd.md) | `00:DB83` | `005B83` | 16/8 | 1 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DE61`](../native-code/x3/x3-shared-39b9fd.md) | `00:DE61` | `005E61` | 16/16 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DF0B`](../native-code/x3/x3-shared-39b9fd.md) | `00:DF0B` | `005F0B` | 16/16 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DF1E`](../native-code/x3/x3-shared-39b9fd.md) | `00:DF1E` | `005F1E` | 16/16 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:DF3F`](../native-code/x3/x3-shared-39b9fd.md) | `00:DF3F` | `005F3F` | 8/16 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`00:F738`](../native-code/x3/x3-shared-39b9fd.md) | `00:F738` | `007738` | 8/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`01:E109`](../native-code/x3/x3-shared-39b9fd.md) | `01:E109` | `00E109` | 8/8 | 1 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`02:D917`](../native-code/x3/x3-shared-39b9fd.md) | `02:D917` | `015917` | 8/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`02:FEF1`](../native-code/x3/x3-shared-39b9fd.md) | `02:FEF1` | `017EF1` | 8/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`03:8F85`](../native-code/x3/x3-shared-39b9fd.md) | `03:8F85` | `018F85` | 8/16 | 1 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`04:BC02`](../native-code/x3/x3-shared-39b9fd.md) | `04:BC02` | `023C02` | 8/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`04:BC58`](../native-code/x3/x3-shared-39b9fd.md) | `04:BC58` | `023C58` | 16/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`39:B9D4`](../native-code/x3/x3-shared-39b9fd.md) | `39:B9D4` | `1CB9D4` | 8/8 | 3 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |
| X3 | [`39:BA80`](../native-code/x3/x3-shared-39b9fd.md) | `39:BA80` | `1CBA80` | 16/8 | 2 | — | Toxic Seahorse foreground overlap from marker admission to the upper door |

## Drain release during NMI and DMA scheduling

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:D1EF`](../native-code/x3/x3-shared-39b876.md) | `04:D1EF` | `0251EF` | 8/8 | 3 | — | Stage 04 drain release between two NMI publications |
| X3 | [`04:D1F7`](../native-code/x3/x3-shared-39b876.md) | `04:D1F7` | `0251F7` | 8/8 | 3 | — | Stage 04 drain release between two NMI publications |
| X3 | [`04:D211`](../native-code/x3/x3-shared-39b876.md) | `04:D211` | `025211` | 8/8 | 1 | — | Stage 04 drain release between two NMI publications |
| X3 | [`00:DC7B`](../native-code/x3/x3-shared-39b876.md) | `00:DC7B` | `005C7B` | 8/8 | 1 | — | Stage 04 drain release between two NMI publications |
| X3 | [`00:DC8E`](../native-code/x3/x3-shared-39b876.md) | `00:DC8E` | `005C8E` | 8/8 | 1 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:2014`](../native-code/x3/x3-shared-39b876.md) | `08:8014` | `040014` | 8/8 | 6 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:2056`](../native-code/x3/x3-shared-39b876.md) | `08:8056` | `040056` | 8/16 | 6 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:2156`](../native-code/x3/x3-shared-39b876.md) | `08:8156` | `040156` | 8/16 | 6 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:218A`](../native-code/x3/x3-shared-39b876.md) | `08:818A` | `04018A` | 8/8 | 6 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:22E0`](../native-code/x3/x3-shared-39b876.md) | `08:82E0` | `0402E0` | 8/8 | 6 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:22F8`](../native-code/x3/x3-shared-39b876.md) | `08:82F8` | `0402F8` | 8/8 | 6 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:2332`](../native-code/x3/x3-shared-39b876.md) | `08:8332` | `040332` | 8/8 | 1 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:2334`](../native-code/x3/x3-shared-39b876.md) | `08:8334` | `040334` | 8/8 | 6 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:233F`](../native-code/x3/x3-shared-39b876.md) | `08:833F` | `04033F` | 8/8 | 1 | — | Stage 04 drain release between two NMI publications |
| X3 | [`7E:2409`](../native-code/x3/x3-shared-39b876.md) | `08:8409` | `040409` | 8/8 | 6 | — | Stage 04 drain release between two NMI publications |

## Victoroid shot contact after submission

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:FC91`](../native-code/x3/x3-shared-04fc91.md) | `04:FC91` | `027C91` | 8/8 | 4 | — | Victoroid horizontal shot, previous display flag and lifetime |
| X3 | [`04:FD2F`](../native-code/x3/x3-shared-04fc91.md) | `04:FD2F` | `027D2F` | 8/8 | 4 | — | Victoroid horizontal shot, previous display flag and lifetime |
| X3 | [`04:FD47`](../native-code/x3/x3-shared-04fc91.md) | `04:FD47` | `027D47` | 8/8 | 2 | — | Victoroid horizontal shot, previous display flag and lifetime |
| X3 | [`04:FD4D`](../native-code/x3/x3-shared-04fc91.md) | `04:FD4D` | `027D4D` | 8/8 | 2 | — | Victoroid horizontal shot, previous display flag and lifetime |
| X3 | [`04:FD54`](../native-code/x3/x3-shared-04fc91.md) | `04:FD54` | `027D54` | 8/8 | 1 | — | Victoroid horizontal shot, previous display flag and lifetime |
| X3 | [`04:AFA6`](../native-code/x3/x3-air-dash.md) | `04:AFA6` | `022FA6` | 8/8 | 1 | — | Forward air dash, recovery and ordinary jump release |
| X3 | [`04:AFBD`](../native-code/x3/x3-air-dash.md) | `04:AFBD` | `022FBD` | 8/8 | 1 | — | Forward air dash, recovery and ordinary jump release |

## Foreground cleanup and boss door collision at the upper boundary

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:D986`](../native-code/x3/x3-boss-door.md) | `00:D986` | `005986` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`00:D9BE`](../native-code/x3/x3-boss-door.md) | `00:D9BE` | `0059BE` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`00:D9C8`](../native-code/x3/x3-boss-door.md) | `00:D9C8` | `0059C8` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`00:DAA0`](../native-code/x3/x3-boss-door.md) | `00:DAA0` | `005AA0` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`00:DAF0`](../native-code/x3/x3-boss-door.md) | `00:DAF0` | `005AF0` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`00:DB00`](../native-code/x3/x3-boss-door.md) | `00:DB00` | `005B00` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`00:F50E`](../native-code/x3/x3-boss-door.md) | `00:F50E` | `00750E` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`01:E037`](../native-code/x3/x3-boss-door.md) | `01:E037` | `00E037` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`01:E052`](../native-code/x3/x3-boss-door.md) | `01:E052` | `00E052` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`01:E065`](../native-code/x3/x3-boss-door.md) | `01:E065` | `00E065` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`01:E0A0`](../native-code/x3/x3-boss-door.md) | `01:E0A0` | `00E0A0` | 16/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`01:E0AE`](../native-code/x3/x3-boss-door.md) | `01:E0AE` | `00E0AE` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`01:E0E1`](../native-code/x3/x3-boss-door.md) | `01:E0E1` | `00E0E1` | 16/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`01:E3DD`](../native-code/x3/x3-boss-door.md) | `01:E3DD` | `00E3DD` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`02:D58A`](../native-code/x3/x3-boss-door.md) | `02:D58A` | `01558A` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`02:D928`](../native-code/x3/x3-boss-door.md) | `02:D928` | `015928` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`04:D0E8`](../native-code/x3/x3-boss-door.md) | `04:D0E8` | `0250E8` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`04:D102`](../native-code/x3/x3-boss-door.md) | `04:D102` | `025102` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`04:D10F`](../native-code/x3/x3-boss-door.md) | `04:D10F` | `02510F` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |
| X3 | [`04:D128`](../native-code/x3/x3-boss-door.md) | `04:D128` | `025128` | 8/8 | 2 | — | Boss and intermediate doors share a deferred player handoff |

## Crystal Snail wall contact, ejection and waiting

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:B5E8`](../native-code/x2/x2-shared-07b5e8.md) | `07:B5E8` | `03B5E8` | 8/8 | 6 | — | Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss |
| X2 | [`07:B610`](../native-code/x2/x2-shared-07b5e8.md) | `07:B610` | `03B610` | 8/8 | 6 | — | Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss |
| X2 | [`07:B6C0`](../native-code/x2/x2-shared-07b5e8.md) | `07:B6C0` | `03B6C0` | 8/8 | 4 | — | Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss |
| X2 | [`07:B7A2`](../native-code/x2/x2-shared-07b5e8.md) | `07:B7A2` | `03B7A2` | 8/8 | 1 | — | Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss |
| X2 | [`07:B7D4`](../native-code/x2/x2-shared-07b5e8.md) | `07:B7D4` | `03B7D4` | 8/8 | 1 | — | Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss |
| X2 | [`07:C007`](../native-code/x2/x2-shared-07b5e8.md) | `07:C007` | `03C007` | 8/8 | 7 | — | Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss |
| X2 | [`07:BBA2`](../native-code/x2/x2-shared-07bba2.md) | `07:BBA2` | `03BBA2` | 8/8 | 1 | — | Crystal Snail ejection hold, effect allocation and alternate landing paths |
| X2 | [`07:BB5E`](../native-code/x2/x2-shared-07bba2.md) | `07:BB5E` | `03BB5E` | 8/8 | 2 | — | Crystal Snail ejection hold, effect allocation and alternate landing paths |
| X2 | [`07:BB6D`](../native-code/x2/x2-shared-07bba2.md) | `07:BB6D` | `03BB6D` | 8/8 | 2 | — | Crystal Snail ejection hold, effect allocation and alternate landing paths |
| X2 | [`07:BBDD`](../native-code/x2/x2-shared-07bba2.md) | `07:BBDD` | `03BBDD` | 8/8 | 1 | — | Crystal Snail ejection hold, effect allocation and alternate landing paths |
| X2 | [`07:BBFA`](../native-code/x2/x2-shared-07bba2.md) | `07:BBFA` | `03BBFA` | 8/8 | 1 | — | Crystal Snail ejection hold, effect allocation and alternate landing paths |
| X2 | [`07:BF68`](../native-code/x2/x2-shared-07bba2.md) | `07:BF68` | `03BF68` | 8/8 | 1 | — | Crystal Snail ejection hold, effect allocation and alternate landing paths |

## Crystal Snail recovery after ejection, kicks and a wall

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:BCBF`](../native-code/x2/x2-shared-07bcbf.md) | `07:BCBF` | `03BCBF` | 8/8 | 1 | — | Crystal Snail jumping pursuit from ground selection to the landing marker |
| X2 | [`07:BC13`](../native-code/x2/x2-shared-07bcbf.md) | `07:BC13` | `03BC13` | 8/8 | 2 | — | Crystal Snail jumping pursuit from ground selection to the landing marker |
| X2 | [`07:BC5B`](../native-code/x2/x2-shared-07bcbf.md) | `07:BC5B` | `03BC5B` | 8/8 | 1 | — | Crystal Snail jumping pursuit from ground selection to the landing marker |
| X2 | [`07:BC6E`](../native-code/x2/x2-shared-07bcbf.md) | `07:BC6E` | `03BC6E` | 8/8 | 2 | — | Crystal Snail jumping pursuit from ground selection to the landing marker |
| X2 | [`07:BEAA`](../native-code/x2/x2-shared-07bcbf.md) | `07:BEAA` | `03BEAA` | 8/8 | 4 | — | Crystal Snail jumping pursuit from ground selection to the landing marker |
| X2 | [`07:BFCD`](../native-code/x2/x2-shared-07bcbf.md) | `07:BFCD` | `03BFCD` | 8/8 | 3 | — | Crystal Snail jumping pursuit from ground selection to the landing marker |
| X2 | [`07:BD21`](../native-code/x2/x2-shared-07bd21.md) | `07:BD21` | `03BD21` | 8/8 | 2 | — | Crystal Snail run toward a kicked shell and wall restart |
| X2 | [`07:BCCF`](../native-code/x2/x2-shared-07bd21.md) | `07:BCCF` | `03BCCF` | 8/8 | 1 | — | Crystal Snail run toward a kicked shell and wall restart |
| X2 | [`07:BCDC`](../native-code/x2/x2-shared-07bd21.md) | `07:BCDC` | `03BCDC` | 8/8 | 1 | — | Crystal Snail run toward a kicked shell and wall restart |

## Armor and barrier requests, capsule exits and retention

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:A267`](../native-code/x3/x3-shared-04a009.md) | `03:A267` | `01A267` | 8/8 | 1 | — | Ride armor pilot animation follows the vehicle visit |
| X3 | [`04:A009`](../native-code/x3/x3-shared-04a009.md) | `04:A009` | `022009` | 8/8 | 1 | — | Ride armor pilot animation follows the vehicle visit |
| X3 | [`04:A09E`](../native-code/x3/x3-shared-04a09e.md) | `04:A09E` | `02209E` | 8/8 | 2 | — | Dialogue departure, upward integration and the transition byte |
| X3 | [`04:A0A9`](../native-code/x3/x3-shared-04a09e.md) | `04:A0A9` | `0220A9` | 8/8 | 1 | — | Dialogue departure, upward integration and the transition byte |
| X3 | [`04:A0B5`](../native-code/x3/x3-shared-04a09e.md) | `04:A0B5` | `0220B5` | 8/8 | 1 | — | Dialogue departure, upward integration and the transition byte |
| X3 | [`04:A0ED`](../native-code/x3/x3-shared-04a09e.md) | `04:A0ED` | `0220ED` | 8/8 | 2 | — | Dialogue departure, upward integration and the transition byte |
| X3 | [`04:A106`](../native-code/x3/x3-shared-04a106.md) | `04:A106` | `022106` | 8/8 | 2 | — | Capsule pose request, marker order and crystal capacity |
| X3 | [`04:A111`](../native-code/x3/x3-shared-04a106.md) | `04:A111` | `022111` | 8/8 | 2 | — | Capsule pose request, marker order and crystal capacity |
| X3 | [`04:A118`](../native-code/x3/x3-shared-04a106.md) | `04:A118` | `022118` | 8/8 | 2 | — | Capsule pose request, marker order and crystal capacity |
| X3 | [`04:D217`](../native-code/x3/x3-shared-04a106.md) | `04:D217` | `025217` | 8/8 | 3 | — | Capsule pose request, marker order and crystal capacity |
| X3 | [`13:C261`](../native-code/x3/x3-shared-04a106.md) | `13:C261` | `09C261` | 8/8 | 3 | — | Capsule pose request, marker order and crystal capacity |
| X3 | [`13:C3BE`](../native-code/x3/x3-shared-04a106.md) | `13:C3BE` | `09C3BE` | 8/8 | 2 | — | Capsule pose request, marker order and crystal capacity |
| X3 | [`04:87F6`](../native-code/x3/x3-shared-13c3fb.md) | `04:87F6` | `0207F6` | 8/8 | 3 | — | Nine capsule walkouts, controller restoration and the two barrier requests |
| X3 | [`13:C3CF`](../native-code/x3/x3-shared-13c3fb.md) | `13:C3CF` | `09C3CF` | 8/8 | 3 | — | Nine capsule walkouts, controller restoration and the two barrier requests |
| X3 | [`13:C3FB`](../native-code/x3/x3-shared-13c3fb.md) | `13:C3FB` | `09C3FB` | 8/8 | 2 | — | Nine capsule walkouts, controller restoration and the two barrier requests |
| X3 | [`13:C431`](../native-code/x3/x3-shared-13c3fb.md) | `13:C431` | `09C431` | 8/8 | 2 | — | Nine capsule walkouts, controller restoration and the two barrier requests |
| X3 | [`13:C5DA`](../native-code/x3/x3-shared-13c3fb.md) | `13:C5DA` | `09C5DA` | 8/8 | 1 | — | Nine capsule walkouts, controller restoration and the two barrier requests |
| X3 | [`13:C5E9`](../native-code/x3/x3-shared-13c3fb.md) | `13:C5E9` | `09C5E9` | 8/8 | 2 | — | Nine capsule walkouts, controller restoration and the two barrier requests |
| X3 | [`13:C5F3`](../native-code/x3/x3-shared-13c3fb.md) | `13:C5F3` | `09C5F3` | 8/8 | 3 | — | Nine capsule walkouts, controller restoration and the two barrier requests |

## Fortress 69 terminal hit, scatter and camera release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:DC97`](../native-code/x1/x1-shared-88dc97.md) | `88:DC97` | `045C97` | 8/8 | 6 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E0F3`](../native-code/x1/x1-shared-88dc97.md) | `88:E0F3` | `0460F3` | 8/8 | 3 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E106`](../native-code/x1/x1-shared-88dc97.md) | `88:E106` | `046106` | 8/8 | 3 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E140`](../native-code/x1/x1-shared-88dc97.md) | `88:E140` | `046140` | 8/8 | 3 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E159`](../native-code/x1/x1-shared-88dc97.md) | `88:E159` | `046159` | 8/8 | 3 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E195`](../native-code/x1/x1-shared-88dc97.md) | `88:E195` | `046195` | 8/8 | 2 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E1D1`](../native-code/x1/x1-shared-88dc97.md) | `88:E1D1` | `0461D1` | 8/8 | 2 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E217`](../native-code/x1/x1-shared-88dc97.md) | `88:E217` | `046217` | 8/8 | 2 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E22E`](../native-code/x1/x1-shared-88dc97.md) | `88:E22E` | `04622E` | 8/8 | 2 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E24B`](../native-code/x1/x1-shared-88dc97.md) | `88:E24B` | `04624B` | 8/8 | 2 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E272`](../native-code/x1/x1-shared-88dc97.md) | `88:E272` | `046272` | 8/8 | 2 | — | Stage 09 actor $69, post-attack damage and release inside the level |
| X1 | [`88:E2B5`](../native-code/x1/x1-shared-88dc97.md) | `88:E2B5` | `0462B5` | 16/16 | 2 | — | Stage 09 actor $69, post-attack damage and release inside the level |

## Fortress 69 dash, forward contact and dust

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:DF83`](../native-code/x1/x1-shared-88df83.md) | `88:DF83` | `045F83` | 8/8 | 4 | — | Stage 09 actor $69, two dash thresholds and dust before the movement step |
| X1 | [`88:DF8F`](../native-code/x1/x1-shared-88df83.md) | `88:DF8F` | `045F8F` | 8/8 | 4 | — | Stage 09 actor $69, two dash thresholds and dust before the movement step |
| X1 | [`88:DFD0`](../native-code/x1/x1-shared-88df83.md) | `88:DFD0` | `045FD0` | 8/8 | 4 | — | Stage 09 actor $69, two dash thresholds and dust before the movement step |
| X1 | [`88:E019`](../native-code/x1/x1-shared-88df83.md) | `88:E019` | `046019` | 8/8 | 3 | — | Stage 09 actor $69, two dash thresholds and dust before the movement step |
| X1 | [`88:E337`](../native-code/x1/x1-shared-88df83.md) | `88:E337` | `046337` | 8/8 | 3 | — | Stage 09 actor $69, two dash thresholds and dust before the movement step |

## Crystal Snail target, dive and hold

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:CC51`](../native-code/x2/x2-shared-00cc51.md) | `00:CC51` | `004C51` | 16/8 | 4 | — | Crystal Snail dive distance, scaled squares and strict trial bound |
| X2 | [`07:B96B`](../native-code/x2/x2-shared-00cc51.md) | `07:B96B` | `03B96B` | 16/8 | 3 | — | Crystal Snail dive distance, scaled squares and strict trial bound |
| X2 | [`07:B89D`](../native-code/x2/x2-shared-07b89d.md) | `07:B89D` | `03B89D` | 8/8 | 2 | — | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors |
| X2 | [`07:B87E`](../native-code/x2/x2-shared-07b89d.md) | `07:B87E` | `03B87E` | 8/8 | 2 | — | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors |
| X2 | [`07:B899`](../native-code/x2/x2-shared-07b89d.md) | `07:B899` | `03B899` | 8/8 | 2 | — | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors |
| X2 | [`07:B8C2`](../native-code/x2/x2-shared-07b89d.md) | `07:B8C2` | `03B8C2` | 8/8 | 2 | — | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors |
| X2 | [`07:B90B`](../native-code/x2/x2-shared-07b89d.md) | `07:B90B` | `03B90B` | 8/8 | 3 | — | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors |
| X2 | [`07:B94D`](../native-code/x2/x2-shared-07b89d.md) | `07:B94D` | `03B94D` | 8/8 | 3 | — | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors |
| X2 | [`07:B977`](../native-code/x2/x2-shared-07b89d.md) | `07:B977` | `03B977` | 16/8 | 3 | — | Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors |
| X2 | [`07:B990`](../native-code/x2/x2-shared-07b990.md) | `07:B990` | `03B990` | 8/8 | 3 | — | Crystal Snail last dive movement, retry masks and opening alignment |
| X2 | [`07:B9D7`](../native-code/x2/x2-shared-07b990.md) | `07:B9D7` | `03B9D7` | 8/8 | 3 | — | Crystal Snail last dive movement, retry masks and opening alignment |
| X2 | [`07:B9E2`](../native-code/x2/x2-shared-07b990.md) | `07:B9E2` | `03B9E2` | 8/8 | 2 | — | Crystal Snail last dive movement, retry masks and opening alignment |
| X2 | [`07:B9F2`](../native-code/x2/x2-shared-07b990.md) | `07:B9F2` | `03B9F2` | 8/8 | 3 | — | Crystal Snail last dive movement, retry masks and opening alignment |
| X2 | [`07:BA1B`](../native-code/x2/x2-shared-07b990.md) | `07:BA1B` | `03BA1B` | 8/8 | 2 | — | Crystal Snail last dive movement, retry masks and opening alignment |
| X2 | [`07:BA1E`](../native-code/x2/x2-shared-07b990.md) | `07:BA1E` | `03BA1E` | 8/8 | 2 | — | Crystal Snail last dive movement, retry masks and opening alignment |
| X2 | [`07:BA28`](../native-code/x2/x2-shared-07b990.md) | `07:BA28` | `03BA28` | 8/8 | 2 | — | Crystal Snail last dive movement, retry masks and opening alignment |

## Crystal Snail ejection and trail reuse

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:EBB3`](../native-code/x2/x2-shared-03ebb3.md) | `03:EBB3` | `01EBB3` | 8/8 | 2 | — | Crystal Snail ejection expiry, trail reuse and small-slot display visits |
| X2 | [`03:EBBB`](../native-code/x2/x2-shared-03ebb3.md) | `03:EBBB` | `01EBBB` | 8/8 | 2 | — | Crystal Snail ejection expiry, trail reuse and small-slot display visits |

## Sigma bodies, deferred resource grants and the opening color request

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:93D1`](../native-code/x3/x3-shared-0593d1.md) | `05:93D1` | `0293D1` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:93DC`](../native-code/x3/x3-shared-0593d1.md) | `05:93DC` | `0293DC` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9403`](../native-code/x3/x3-shared-0593d1.md) | `05:9403` | `029403` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9409`](../native-code/x3/x3-shared-0593d1.md) | `05:9409` | `029409` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9419`](../native-code/x3/x3-shared-0593d1.md) | `05:9419` | `029419` | 16/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:943D`](../native-code/x3/x3-shared-0593d1.md) | `05:943D` | `02943D` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:944C`](../native-code/x3/x3-shared-0593d1.md) | `05:944C` | `02944C` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9465`](../native-code/x3/x3-shared-0593d1.md) | `05:9465` | `029465` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:947C`](../native-code/x3/x3-shared-0593d1.md) | `05:947C` | `02947C` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9498`](../native-code/x3/x3-shared-0593d1.md) | `05:9498` | `029498` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:94A7`](../native-code/x3/x3-shared-0593d1.md) | `05:94A7` | `0294A7` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:94AE`](../native-code/x3/x3-shared-0593d1.md) | `05:94AE` | `0294AE` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:94C5`](../native-code/x3/x3-shared-0593d1.md) | `05:94C5` | `0294C5` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:94D3`](../native-code/x3/x3-shared-0593d1.md) | `05:94D3` | `0294D3` | 8/8 | 1 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:94E5`](../native-code/x3/x3-shared-0593d1.md) | `05:94E5` | `0294E5` | 8/8 | 2 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9501`](../native-code/x3/x3-shared-0593d1.md) | `05:9501` | `029501` | 8/8 | 1 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9619`](../native-code/x3/x3-shared-0593d1.md) | `05:9619` | `029619` | 8/8 | 1 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9682`](../native-code/x3/x3-shared-0593d1.md) | `05:9682` | `029682` | 8/8 | 1 | — | Cap Sigma entrance, window admission, HP count and first jump |
| X3 | [`05:9948`](../native-code/x3/x3-shared-059948.md) | `05:9948` | `029948` | 8/8 | 1 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:996B`](../native-code/x3/x3-shared-059948.md) | `05:996B` | `02996B` | 8/8 | 1 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:996C`](../native-code/x3/x3-shared-059948.md) | `05:996C` | `02996C` | 8/8 | 1 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:9973`](../native-code/x3/x3-shared-059948.md) | `05:9973` | `029973` | 8/8 | 1 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:9A6C`](../native-code/x3/x3-shared-059948.md) | `05:9A6C` | `029A6C` | 8/8 | 2 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:9AC2`](../native-code/x3/x3-shared-059948.md) | `05:9AC2` | `029AC2` | 8/8 | 1 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:9B12`](../native-code/x3/x3-shared-059948.md) | `05:9B12` | `029B12` | 8/8 | 2 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:9B2E`](../native-code/x3/x3-shared-059948.md) | `05:9B2E` | `029B2E` | 8/8 | 1 | — | Kaiser Sigma resource grants, BG2 selection and combat gate |
| X3 | [`05:A00B`](../native-code/x3/x3-shared-05a00b.md) | `05:A00B` | `02A00B` | 8/8 | 1 | — | Virus entrance transfer order and repeated palette word |
| X3 | [`05:A02C`](../native-code/x3/x3-shared-05a00b.md) | `05:A02C` | `02A02C` | 8/8 | 1 | — | Virus entrance transfer order and repeated palette word |
| X3 | [`05:A28B`](../native-code/x3/x3-shared-05a00b.md) | `05:A28B` | `02A28B` | 8/8 | 2 | — | Virus entrance transfer order and repeated palette word |
| X3 | [`05:A291`](../native-code/x3/x3-shared-05a00b.md) | `05:A291` | `02A291` | 16/8 | 2 | — | Virus entrance transfer order and repeated palette word |
| X3 | [`05:A2A5`](../native-code/x3/x3-shared-05a00b.md) | `05:A2A5` | `02A2A5` | 8/8 | 2 | — | Virus entrance transfer order and repeated palette word |

## Crystal Snail action selection, rising and falling branches

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:B720`](../native-code/x2/x2-shared-07b720.md) | `07:B720` | `03B720` | 8/8 | 2 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B72F`](../native-code/x2/x2-shared-07b720.md) | `07:B72F` | `03B72F` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B73C`](../native-code/x2/x2-shared-07b720.md) | `07:B73C` | `03B73C` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B760`](../native-code/x2/x2-shared-07b720.md) | `07:B760` | `03B760` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B771`](../native-code/x2/x2-shared-07b720.md) | `07:B771` | `03B771` | 8/8 | 2 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B780`](../native-code/x2/x2-shared-07b720.md) | `07:B780` | `03B780` | 8/8 | 2 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B795`](../native-code/x2/x2-shared-07b720.md) | `07:B795` | `03B795` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B7EC`](../native-code/x2/x2-shared-07b720.md) | `07:B7EC` | `03B7EC` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B7F9`](../native-code/x2/x2-shared-07b720.md) | `07:B7F9` | `03B7F9` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B81D`](../native-code/x2/x2-shared-07b720.md) | `07:B81D` | `03B81D` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:B846`](../native-code/x2/x2-shared-07b720.md) | `07:B846` | `03B846` | 8/8 | 1 | — | Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection |
| X2 | [`07:BA2D`](../native-code/x2/x2-shared-07ba2d.md) | `07:BA2D` | `03BA2D` | 8/8 | 2 | — | Crystal Snail attached and detached falls, floor-latched landing and idle return |
| X2 | [`07:BA38`](../native-code/x2/x2-shared-07ba2d.md) | `07:BA38` | `03BA38` | 8/8 | 2 | — | Crystal Snail attached and detached falls, floor-latched landing and idle return |
| X2 | [`07:BA4F`](../native-code/x2/x2-shared-07ba2d.md) | `07:BA4F` | `03BA4F` | 8/8 | 2 | — | Crystal Snail attached and detached falls, floor-latched landing and idle return |
| X2 | [`07:BA6C`](../native-code/x2/x2-shared-07ba2d.md) | `07:BA6C` | `03BA6C` | 8/8 | 2 | — | Crystal Snail attached and detached falls, floor-latched landing and idle return |
| X2 | [`07:BA73`](../native-code/x2/x2-shared-07ba2d.md) | `07:BA73` | `03BA73` | 8/8 | 1 | — | Crystal Snail attached and detached falls, floor-latched landing and idle return |
| X2 | [`07:BA80`](../native-code/x2/x2-shared-07ba80.md) | `07:BA80` | `03BA80` | 8/8 | 1 | — | Crystal Snail volley windup, marker timing and allocation pressure |

## Title cursor and helmet paths through stage preparation

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:8E5D`](../native-code/x3/x3-shared-008e5d.md) | `00:8E5D` | `000E5D` | 8/8 | 1 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:8307`](../native-code/x3/x3-shared-008e5d.md) | `00:8307` | `000307` | 8/8 | 1 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:8EC6`](../native-code/x3/x3-shared-008e5d.md) | `00:8EC6` | `000EC6` | 16/8 | 1 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:8EE0`](../native-code/x3/x3-shared-008e5d.md) | `00:8EE0` | `000EE0` | 8/8 | 1 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:8F52`](../native-code/x3/x3-shared-008e5d.md) | `00:8F52` | `000F52` | 8/8 | 2 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:8FA4`](../native-code/x3/x3-shared-008e5d.md) | `00:8FA4` | `000FA4` | 8/8 | 1 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:8FBA`](../native-code/x3/x3-shared-008e5d.md) | `00:8FBA` | `000FBA` | 8/8 | 1 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:8FCC`](../native-code/x3/x3-shared-008e5d.md) | `00:8FCC` | `000FCC` | 8/8 | 1 | — | Title player preparation, menu cursor and acceptance shot |
| X3 | [`00:A21D`](../native-code/x3/x3-shared-00a21d.md) | `00:A21D` | `00221D` | 8/8 | 1 | — | Checkpoint buffer geometry and the two helmet resource gates |
| X3 | [`00:A24F`](../native-code/x3/x3-shared-00a21d.md) | `00:A24F` | `00224F` | 8/8 | 2 | — | Checkpoint buffer geometry and the two helmet resource gates |
| X3 | [`00:A4B9`](../native-code/x3/x3-shared-00a21d.md) | `00:A4B9` | `0024B9` | 8/8 | 1 | — | Checkpoint buffer geometry and the two helmet resource gates |
| X3 | [`00:A4BD`](../native-code/x3/x3-shared-00a21d.md) | `00:A4BD` | `0024BD` | 8/8 | 2 | — | Checkpoint buffer geometry and the two helmet resource gates |
| X3 | [`00:A4BF`](../native-code/x3/x3-shared-00a21d.md) | `00:A4BF` | `0024BF` | 16/16 | 2 | — | Checkpoint buffer geometry and the two helmet resource gates |
| X3 | [`00:A4FC`](../native-code/x3/x3-shared-00a21d.md) | `00:A4FC` | `0024FC` | 8/8 | 2 | — | Checkpoint buffer geometry and the two helmet resource gates |

## Bubble Crab palette and Overdrive Ostrich simultaneous contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:CA70`](../native-code/x2/x2-shared-07ca70.md) | `07:CA70` | `03CA70` | 8/8 | 2 | — | Bubble Crab hit flash and last-frame restoration |
| X2 | [`08:F477`](../native-code/x2/x2-shared-08f477.md) | `08:F477` | `047477` | 8/8 | 4 | — | Overdrive Ostrich palette save, combat prepass and recoil exception |
| X2 | [`08:E79D`](../native-code/x2/x2-shared-08f477.md) | `08:E79D` | `04679D` | 8/8 | 1 | — | Overdrive Ostrich palette save, combat prepass and recoil exception |
| X2 | [`08:E97D`](../native-code/x2/x2-shared-08f477.md) | `08:E97D` | `04697D` | 8/8 | 1 | — | Overdrive Ostrich palette save, combat prepass and recoil exception |
| X2 | [`08:F66D`](../native-code/x2/x2-shared-08f66d.md) | `08:F66D` | `04766D` | 8/8 | 4 | — | Overdrive Ostrich run and hop contact, player carry and simultaneous shot |
| X2 | [`08:E98E`](../native-code/x2/x2-shared-08f66d.md) | `08:E98E` | `04698E` | 8/8 | 2 | — | Overdrive Ostrich run and hop contact, player carry and simultaneous shot |
| X2 | [`08:E9BC`](../native-code/x2/x2-shared-08f66d.md) | `08:E9BC` | `0469BC` | 8/8 | 2 | — | Overdrive Ostrich run and hop contact, player carry and simultaneous shot |

## Overdrive Ostrich launch width, interrupted hop, recoil and shard choice

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:F644`](../native-code/x2/x2-shared-08f644.md) | `08:F644` | `047644` | 8/8 | 3 | — | Overdrive Ostrich launch width, interrupted hop and first buster response |
| X2 | [`08:EB15`](../native-code/x2/x2-shared-08f644.md) | `08:EB15` | `046B15` | 8/8 | 3 | — | Overdrive Ostrich launch width, interrupted hop and first buster response |
| X2 | [`08:EB42`](../native-code/x2/x2-shared-08f644.md) | `08:EB42` | `046B42` | 8/8 | 2 | — | Overdrive Ostrich launch width, interrupted hop and first buster response |
| X2 | [`08:EB5A`](../native-code/x2/x2-shared-08f644.md) | `08:EB5A` | `046B5A` | 8/8 | 3 | — | Overdrive Ostrich launch width, interrupted hop and first buster response |
| X2 | [`08:ECBD`](../native-code/x2/x2-shared-08f644.md) | `08:ECBD` | `046CBD` | 8/8 | 3 | — | Overdrive Ostrich launch width, interrupted hop and first buster response |
| X2 | [`08:E990`](../native-code/x2/x2-shared-08f644.md) | `08:E990` | `046990` | 8/16 | 3 | — | Overdrive Ostrich launch width, interrupted hop and first buster response |
| X2 | [`08:F6BE`](../native-code/x2/x2-shared-08f644.md) | `08:F6BE` | `0476BE` | 8/8 | 3 | — | Overdrive Ostrich launch width, interrupted hop and first buster response |
| X2 | [`08:F01F`](../native-code/x2/x2-shared-08f01f.md) | `08:F01F` | `04701F` | 8/8 | 3 | — | Overdrive Ostrich recoil terrain gate, landing and volley transition |
| X2 | [`08:F051`](../native-code/x2/x2-shared-08f01f.md) | `08:F051` | `047051` | 8/8 | 3 | — | Overdrive Ostrich recoil terrain gate, landing and volley transition |
| X2 | [`08:F691`](../native-code/x2/x2-shared-08f691.md) | `08:F691` | `047691` | 8/8 | 3 | — | Overdrive Ostrich shard allocation and later action choice |

## Background dispatch, Press Disposer and charged Triad Thunder timing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:E1A3`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1A3` | `0061A3` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E1AB`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1AB` | `0061AB` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E1B6`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1B6` | `0061B6` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E1BB`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1BB` | `0061BB` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E1C9`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1C9` | `0061C9` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E1E2`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1E2` | `0061E2` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E1EE`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1EE` | `0061EE` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E1F7`](../native-code/x3/x3-shared-00e1a3.md) | `00:E1F7` | `0061F7` | 16/8 | 2 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E206`](../native-code/x3/x3-shared-00e1a3.md) | `00:E206` | `006206` | 16/8 | 2 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E21C`](../native-code/x3/x3-shared-00e1a3.md) | `00:E21C` | `00621C` | 8/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E22C`](../native-code/x3/x3-shared-00e1a3.md) | `00:E22C` | `00622C` | 8/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E230`](../native-code/x3/x3-shared-00e1a3.md) | `00:E230` | `006230` | 8/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:E28B`](../native-code/x3/x3-shared-00e1a3.md) | `00:E28B` | `00628B` | 16/8 | 1 | — | Secondary scroll modes, word wrap and rise completion |
| X3 | [`00:FCB5`](../native-code/x3/x3-shared-00fcb5.md) | `00:FCB5` | `007CB5` | 8/8 | 3 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DCB3`](../native-code/x3/x3-shared-00fcb5.md) | `13:DCB3` | `09DCB3` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DCBF`](../native-code/x3/x3-shared-00fcb5.md) | `13:DCBF` | `09DCBF` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DD02`](../native-code/x3/x3-shared-00fcb5.md) | `13:DD02` | `09DD02` | 8/8 | 2 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DD31`](../native-code/x3/x3-shared-00fcb5.md) | `13:DD31` | `09DD31` | 8/8 | 2 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DD5C`](../native-code/x3/x3-shared-00fcb5.md) | `13:DD5C` | `09DD5C` | 8/8 | 2 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DD93`](../native-code/x3/x3-shared-00fcb5.md) | `13:DD93` | `09DD93` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DDAE`](../native-code/x3/x3-shared-00fcb5.md) | `13:DDAE` | `09DDAE` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DDB9`](../native-code/x3/x3-shared-00fcb5.md) | `13:DDB9` | `09DDB9` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DDE8`](../native-code/x3/x3-shared-00fcb5.md) | `13:DDE8` | `09DDE8` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DDF7`](../native-code/x3/x3-shared-00fcb5.md) | `13:DDF7` | `09DDF7` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DE04`](../native-code/x3/x3-shared-00fcb5.md) | `13:DE04` | `09DE04` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`13:DE20`](../native-code/x3/x3-shared-00fcb5.md) | `13:DE20` | `09DE20` | 8/8 | 1 | — | Neon Tiger actor bridge, entrance gates and handoff to combat |
| X3 | [`04:A6BF`](../native-code/x3/x3-shared-04a6bf.md) | `04:A6BF` | `0226BF` | 8/8 | 3 | — | Player action $72, charged Triad markers and the shared equipment triplet |
| X3 | [`04:A2B3`](../native-code/x3/x3-shared-04a6bf.md) | `04:A2B3` | `0222B3` | 8/8 | 2 | — | Player action $72, charged Triad markers and the shared equipment triplet |
| X3 | [`04:A2BE`](../native-code/x3/x3-shared-04a6bf.md) | `04:A2BE` | `0222BE` | 8/8 | 2 | — | Player action $72, charged Triad markers and the shared equipment triplet |
| X3 | [`04:A2D4`](../native-code/x3/x3-shared-04a6bf.md) | `04:A2D4` | `0222D4` | 8/8 | 2 | — | Player action $72, charged Triad markers and the shared equipment triplet |
| X3 | [`04:A2DA`](../native-code/x3/x3-shared-04a6bf.md) | `04:A2DA` | `0222DA` | 8/8 | 2 | — | Player action $72, charged Triad markers and the shared equipment triplet |
| X3 | [`04:A2E1`](../native-code/x3/x3-shared-04a6bf.md) | `04:A2E1` | `0222E1` | 8/8 | 1 | — | Player action $72, charged Triad markers and the shared equipment triplet |
| X3 | [`04:A2ED`](../native-code/x3/x3-shared-04a6bf.md) | `04:A2ED` | `0222ED` | 8/8 | 1 | — | Player action $72, charged Triad markers and the shared equipment triplet |
| X3 | [`04:A2FD`](../native-code/x3/x3-shared-04a6bf.md) | `04:A2FD` | `0222FD` | 8/8 | 2 | — | Player action $72, charged Triad markers and the shared equipment triplet |

## Intro Vile chooses a jump after the punch

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:D0DA`](../native-code/x1/x1-shared-83d0da.md) | `83:D0DA` | `01D0DA` | 8/8 | 4 | — | Vile’s two Ride Armors, distance gates, random decisions and capture priority |
| X1 | [`83:E94B`](../native-code/x1/x1-shared-83d0da.md) | `83:E94B` | `01E94B` | 8/8 | 4 | — | Vile’s two Ride Armors, distance gates, random decisions and capture priority |

## Intro Vile velocity, facing and post-punch movement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:D159`](../native-code/x1/x1-shared-83d159.md) | `83:D159` | `01D159` | 8/8 | 2 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |
| X1 | [`83:D1AD`](../native-code/x1/x1-shared-83d159.md) | `83:D1AD` | `01D1AD` | 8/8 | 1 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |
| X1 | [`83:D1EF`](../native-code/x1/x1-shared-83d159.md) | `83:D1EF` | `01D1EF` | 8/8 | 2 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |
| X1 | [`83:D36C`](../native-code/x1/x1-shared-83d159.md) | `83:D36C` | `01D36C` | 8/8 | 2 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |
| X1 | [`83:E9C4`](../native-code/x1/x1-shared-83d159.md) | `83:E9C4` | `01E9C4` | 8/8 | 2 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |
| X1 | [`83:EA18`](../native-code/x1/x1-shared-83d159.md) | `83:EA18` | `01EA18` | 8/8 | 1 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |
| X1 | [`83:EA5A`](../native-code/x1/x1-shared-83d159.md) | `83:EA5A` | `01EA5A` | 8/8 | 2 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |
| X1 | [`83:EBD7`](../native-code/x1/x1-shared-83d159.md) | `83:EBD7` | `01EBD7` | 8/8 | 2 | — | Vile’s two Ride Armors, pursuit, punch, jump reversal and fall |

## Intro Vile dash, collision and first shot

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:D233`](../native-code/x1/x1-shared-83d233.md) | `83:D233` | `01D233` | 8/8 | 3 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:D2A6`](../native-code/x1/x1-shared-83d233.md) | `83:D2A6` | `01D2A6` | 8/8 | 1 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:D2C0`](../native-code/x1/x1-shared-83d233.md) | `83:D2C0` | `01D2C0` | 8/8 | 2 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:D2F6`](../native-code/x1/x1-shared-83d233.md) | `83:D2F6` | `01D2F6` | 8/8 | 2 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:EA9E`](../native-code/x1/x1-shared-83d233.md) | `83:EA9E` | `01EA9E` | 8/8 | 3 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:EB11`](../native-code/x1/x1-shared-83d233.md) | `83:EB11` | `01EB11` | 8/8 | 1 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:EB2B`](../native-code/x1/x1-shared-83d233.md) | `83:EB2B` | `01EB2B` | 8/8 | 2 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:EB61`](../native-code/x1/x1-shared-83d233.md) | `83:EB61` | `01EB61` | 8/8 | 2 | — | Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash |
| X1 | [`83:EC30`](../native-code/x1/x1-shared-83ec30.md) | `83:EC30` | `01EC30` | 8/8 | 2 | — | Stage 09 Ride Armor retreat, firing pose and stun shot allocation |
| X1 | [`83:EE93`](../native-code/x1/x1-shared-83ec30.md) | `83:EE93` | `01EE93` | 8/8 | 1 | — | Stage 09 Ride Armor retreat, firing pose and stun shot allocation |

## Intro Vile landing, capture and stun priority

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:D415`](../native-code/x1/x1-actor-scrap-robo.md) | `83:D415` | `01D415` | 8/8 | 2 | — | Passenger stun round and rescue actor allocation |
| X1 | [`83:D755`](../native-code/x1/x1-shared-83d0da.md) | `83:D755` | `01D755` | 8/8 | 3 | — | Vile’s two Ride Armors, distance gates, random decisions and capture priority |
| X1 | [`81:8ED9`](../native-code/x1/x1-service-819588.md) | `81:8ED9` | `008ED9` | 8/8 | 2 | — | Helmet-dependent pose selectors and three armor records |

## Overdrive Ostrich opening, runner transfer and signal order

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:E78B`](../native-code/x2/x2-shared-08e78b.md) | `08:E78B` | `04678B` | 8/8 | 3 | — | Overdrive Ostrich opening request and body readback |
| X2 | [`08:E7FE`](../native-code/x2/x2-shared-08e78b.md) | `08:E7FE` | `0467FE` | 8/8 | 3 | — | Overdrive Ostrich opening request and body readback |
| X2 | [`08:E818`](../native-code/x2/x2-shared-08e78b.md) | `08:E818` | `046818` | 8/8 | 3 | — | Overdrive Ostrich opening request and body readback |
| X2 | [`08:E84B`](../native-code/x2/x2-shared-08e78b.md) | `08:E84B` | `04684B` | 8/8 | 3 | — | Overdrive Ostrich opening request and body readback |
| X2 | [`08:F0C3`](../native-code/x2/x2-shared-08f0c3.md) | `08:F0C3` | `0470C3` | 8/8 | 1 | — | Overdrive Ostrich return runner and delayed player alignment |
| X2 | [`08:F108`](../native-code/x2/x2-shared-08f0c3.md) | `08:F108` | `047108` | 8/8 | 1 | — | Overdrive Ostrich return runner and delayed player alignment |
| X2 | [`08:F113`](../native-code/x2/x2-shared-08f0c3.md) | `08:F113` | `047113` | 8/8 | 1 | — | Overdrive Ostrich return runner and delayed player alignment |
| X2 | [`08:F152`](../native-code/x2/x2-shared-08f152.md) | `08:F152` | `047152` | 8/8 | 4 | — | Overdrive Ostrich runner projection, crossing and three submissions |
| X2 | [`08:F160`](../native-code/x2/x2-shared-08f152.md) | `08:F160` | `047160` | 8/8 | 4 | — | Overdrive Ostrich runner projection, crossing and three submissions |
| X2 | [`08:F1F9`](../native-code/x2/x2-shared-08f152.md) | `08:F1F9` | `0471F9` | 8/8 | 4 | — | Overdrive Ostrich runner projection, crossing and three submissions |
| X2 | [`08:F271`](../native-code/x2/x2-shared-08f152.md) | `08:F271` | `047271` | 8/8 | 4 | — | Overdrive Ostrich runner projection, crossing and three submissions |
| X2 | [`08:F2AE`](../native-code/x2/x2-shared-08f152.md) | `08:F2AE` | `0472AE` | 8/8 | 4 | — | Overdrive Ostrich runner projection, crossing and three submissions |
| X2 | [`08:F2C9`](../native-code/x2/x2-shared-08f2c9.md) | `08:F2C9` | `0472C9` | 8/8 | 4 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:F31A`](../native-code/x2/x2-shared-08f2c9.md) | `08:F31A` | `04731A` | 8/8 | 4 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:F321`](../native-code/x2/x2-shared-08f2c9.md) | `08:F321` | `047321` | 8/8 | 4 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:F363`](../native-code/x2/x2-shared-08f2c9.md) | `08:F363` | `047363` | 8/8 | 4 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:F36E`](../native-code/x2/x2-shared-08f2c9.md) | `08:F36E` | `04736E` | 8/8 | 3 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:F3D7`](../native-code/x2/x2-shared-08f2c9.md) | `08:F3D7` | `0473D7` | 8/8 | 3 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:F3DC`](../native-code/x2/x2-shared-08f2c9.md) | `08:F3DC` | `0473DC` | 8/8 | 3 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:F3EF`](../native-code/x2/x2-shared-08f3ef.md) | `08:F3EF` | `0473EF` | 8/8 | 5 | — | Overdrive Ostrich scale parameters and three-part Cx4 publication |

## Player escape request and the independent Blizzard Buffalo ice latch

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:86F8`](../native-code/x3/x3-shared-0486f8.md) | `04:86F8` | `0206F8` | 8/8 | 2 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:8703`](../native-code/x3/x3-shared-0486f8.md) | `04:8703` | `020703` | 8/8 | 2 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:874E`](../native-code/x3/x3-shared-0486f8.md) | `04:874E` | `02074E` | 8/8 | 2 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:8754`](../native-code/x3/x3-shared-0486f8.md) | `04:8754` | `020754` | 8/8 | 2 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:8783`](../native-code/x3/x3-shared-0486f8.md) | `04:8783` | `020783` | 8/8 | 2 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:878F`](../native-code/x3/x3-shared-0486f8.md) | `04:878F` | `02078F` | 8/8 | 2 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:8799`](../native-code/x3/x3-shared-0486f8.md) | `04:8799` | `020799` | 8/8 | 3 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:87AF`](../native-code/x3/x3-shared-0486f8.md) | `04:87AF` | `0207AF` | 8/8 | 3 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:87B8`](../native-code/x3/x3-shared-0486f8.md) | `04:87B8` | `0207B8` | 8/8 | 2 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:87C3`](../native-code/x3/x3-shared-0486f8.md) | `04:87C3` | `0207C3` | 8/8 | 4 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:87E4`](../native-code/x3/x3-shared-0486f8.md) | `04:87E4` | `0207E4` | 8/8 | 3 | — | Conditional player action $74, horizontal input latch and two release paths |
| X3 | [`04:87F2`](../native-code/x3/x3-shared-0486f8.md) | `04:87F2` | `0207F2` | 8/8 | 4 | — | Conditional player action $74, horizontal input latch and two release paths |

## Overdrive Ostrich decisions and capacity

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:EA62`](../native-code/x2/x2-shared-08ea62.md) | `08:EA62` | `046A62` | 8/8 | 5 | — | Overdrive Ostrich decision rows, forced volleys and retry limits |
| X2 | [`08:EA6D`](../native-code/x2/x2-shared-08ea62.md) | `08:EA6D` | `046A6D` | 8/8 | 5 | — | Overdrive Ostrich decision rows, forced volleys and retry limits |
| X2 | [`08:EAAD`](../native-code/x2/x2-shared-08ea62.md) | `08:EAAD` | `046AAD` | 8/8 | 5 | — | Overdrive Ostrich decision rows, forced volleys and retry limits |

## Overdrive Ostrich run, hop, landing and brake

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:EB87`](../native-code/x2/x2-shared-08eb87.md) | `08:EB87` | `046B87` | 8/8 | 4 | — | Overdrive Ostrich acceleration clocks shared by Run and Hop |
| X2 | [`08:EBA0`](../native-code/x2/x2-shared-08eb87.md) | `08:EBA0` | `046BA0` | 8/8 | 3 | — | Overdrive Ostrich acceleration clocks shared by Run and Hop |
| X2 | [`08:EBB7`](../native-code/x2/x2-shared-08eb87.md) | `08:EBB7` | `046BB7` | 8/8 | 1 | — | Overdrive Ostrich acceleration clocks shared by Run and Hop |
| X2 | [`08:EBCC`](../native-code/x2/x2-shared-08eb87.md) | `08:EBCC` | `046BCC` | 8/8 | 1 | — | Overdrive Ostrich acceleration clocks shared by Run and Hop |
| X2 | [`08:EBFD`](../native-code/x2/x2-shared-08ebfd.md) | `08:EBFD` | `046BFD` | 8/8 | 3 | — | Overdrive Ostrich running threshold and shared braking steps |
| X2 | [`08:EC5D`](../native-code/x2/x2-shared-08ebfd.md) | `08:EC5D` | `046C5D` | 8/8 | 2 | — | Overdrive Ostrich running threshold and shared braking steps |
| X2 | [`08:EC92`](../native-code/x2/x2-shared-08ebfd.md) | `08:EC92` | `046C92` | 8/8 | 1 | — | Overdrive Ostrich running threshold and shared braking steps |
| X2 | [`08:ECD7`](../native-code/x2/x2-shared-08ecd7.md) | `08:ECD7` | `046CD7` | 8/8 | 3 | — | Overdrive Ostrich alternating hop and landing-before-brake order |
| X2 | [`08:ECDC`](../native-code/x2/x2-shared-08ecd7.md) | `08:ECDC` | `046CDC` | 8/8 | 3 | — | Overdrive Ostrich alternating hop and landing-before-brake order |
| X2 | [`08:ED3F`](../native-code/x2/x2-shared-08ecd7.md) | `08:ED3F` | `046D3F` | 8/8 | 3 | — | Overdrive Ostrich alternating hop and landing-before-brake order |
| X2 | [`08:ED66`](../native-code/x2/x2-shared-08ecd7.md) | `08:ED66` | `046D66` | 8/8 | 3 | — | Overdrive Ostrich alternating hop and landing-before-brake order |
| X2 | [`08:ED98`](../native-code/x2/x2-shared-08ecd7.md) | `08:ED98` | `046D98` | 8/8 | 3 | — | Overdrive Ostrich alternating hop and landing-before-brake order |
| X2 | [`08:EDAB`](../native-code/x2/x2-shared-08ecd7.md) | `08:EDAB` | `046DAB` | 8/8 | 3 | — | Overdrive Ostrich alternating hop and landing-before-brake order |

## X and Zero character switch and pause handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:8D6D`](../native-code/x3/x3-shared-048d6d.md) | `04:8D6D` | `020D6D` | 8/8 | 4 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8D7A`](../native-code/x3/x3-shared-048d6d.md) | `04:8D7A` | `020D7A` | 8/8 | 4 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8DAA`](../native-code/x3/x3-shared-048d6d.md) | `04:8DAA` | `020DAA` | 8/8 | 4 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8DB2`](../native-code/x3/x3-shared-048d6d.md) | `04:8DB2` | `020DB2` | 8/8 | 4 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8DE8`](../native-code/x3/x3-shared-048d6d.md) | `04:8DE8` | `020DE8` | 8/8 | 4 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8DF9`](../native-code/x3/x3-shared-048d6d.md) | `04:8DF9` | `020DF9` | 8/8 | 3 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8DFE`](../native-code/x3/x3-shared-048d6d.md) | `04:8DFE` | `020DFE` | 8/8 | 3 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8E22`](../native-code/x3/x3-shared-048d6d.md) | `04:8E22` | `020E22` | 16/8 | 3 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8E25`](../native-code/x3/x3-shared-048d6d.md) | `04:8E25` | `020E25` | 16/8 | 3 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8E4D`](../native-code/x3/x3-shared-048d6d.md) | `04:8E4D` | `020E4D` | 8/8 | 3 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8E55`](../native-code/x3/x3-shared-048d6d.md) | `04:8E55` | `020E55` | 8/8 | 3 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8E71`](../native-code/x3/x3-shared-048d6d.md) | `04:8E71` | `020E71` | 8/8 | 3 | — | Pause request $76, exchanging X and Zero during the two animations |
| X3 | [`04:8E7E`](../native-code/x3/x3-shared-048d6d.md) | `04:8E7E` | `020E7E` | 8/8 | 1 | — | Pause request $76, exchanging X and Zero during the two animations |

## Player dispatch, pending action gates and surface jump

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:8C73`](../native-code/x3/x3-shared-04823f.md) | `04:8C73` | `020C73` | 8/8 | 2 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9353`](../native-code/x3/x3-shared-04823f.md) | `04:9353` | `021353` | 8/8 | 2 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9361`](../native-code/x3/x3-shared-04823f.md) | `04:9361` | `021361` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9827`](../native-code/x3/x3-shared-04823f.md) | `04:9827` | `021827` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:983A`](../native-code/x3/x3-shared-04823f.md) | `04:983A` | `02183A` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9849`](../native-code/x3/x3-shared-04823f.md) | `04:9849` | `021849` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:984C`](../native-code/x3/x3-shared-04823f.md) | `04:984C` | `02184C` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:984F`](../native-code/x3/x3-shared-04823f.md) | `04:984F` | `02184F` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9852`](../native-code/x3/x3-shared-04823f.md) | `04:9852` | `021852` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9855`](../native-code/x3/x3-shared-04823f.md) | `04:9855` | `021855` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9858`](../native-code/x3/x3-shared-04823f.md) | `04:9858` | `021858` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9859`](../native-code/x3/x3-shared-04823f.md) | `04:9859` | `021859` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9868`](../native-code/x3/x3-shared-04823f.md) | `04:9868` | `021868` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:986A`](../native-code/x3/x3-shared-04823f.md) | `04:986A` | `02186A` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:9CFC`](../native-code/x3/x3-shared-04823f.md) | `04:9CFC` | `021CFC` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A01D`](../native-code/x3/x3-shared-04823f.md) | `04:A01D` | `02201D` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A01E`](../native-code/x3/x3-shared-04823f.md) | `04:A01E` | `02201E` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A01F`](../native-code/x3/x3-shared-04823f.md) | `04:A01F` | `02201F` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A020`](../native-code/x3/x3-shared-04823f.md) | `04:A020` | `022020` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A09A`](../native-code/x3/x3-shared-04823f.md) | `04:A09A` | `02209A` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A09B`](../native-code/x3/x3-shared-04823f.md) | `04:A09B` | `02209B` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A09D`](../native-code/x3/x3-shared-04823f.md) | `04:A09D` | `02209D` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A105`](../native-code/x3/x3-shared-04823f.md) | `04:A105` | `022105` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A127`](../native-code/x3/x3-shared-04823f.md) | `04:A127` | `022127` | 8/8 | 2 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A136`](../native-code/x3/x3-shared-04823f.md) | `04:A136` | `022136` | 8/8 | 2 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A14C`](../native-code/x3/x3-shared-04823f.md) | `04:A14C` | `02214C` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A151`](../native-code/x3/x3-shared-04823f.md) | `04:A151` | `022151` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A15C`](../native-code/x3/x3-shared-04823f.md) | `04:A15C` | `02215C` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A15F`](../native-code/x3/x3-shared-04823f.md) | `04:A15F` | `02215F` | 8/8 | 2 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A18C`](../native-code/x3/x3-shared-04823f.md) | `04:A18C` | `02218C` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A1B3`](../native-code/x3/x3-shared-04823f.md) | `04:A1B3` | `0221B3` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A1B9`](../native-code/x3/x3-shared-04823f.md) | `04:A1B9` | `0221B9` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A600`](../native-code/x3/x3-shared-04823f.md) | `04:A600` | `022600` | 8/8 | 9 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:A605`](../native-code/x3/x3-shared-04823f.md) | `04:A605` | `022605` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:D04E`](../native-code/x3/x3-shared-04823f.md) | `04:D04E` | `02504E` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:D061`](../native-code/x3/x3-shared-04823f.md) | `04:D061` | `025061` | 8/8 | 1 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:D222`](../native-code/x3/x3-shared-04823f.md) | `04:D222` | `025222` | 8/8 | 2 | — | Player action directory, capture, alignment and checkpoint-four poses |
| X3 | [`04:93D9`](../native-code/x3/x3-shared-0493d9.md) | `04:93D9` | `0213D9` | 8/8 | 2 | — | Surface jump from fall, delayed launch and the first vertical step |
| X3 | [`04:8564`](../native-code/x3/x3-shared-0493d9.md) | `04:8564` | `020564` | 8/8 | 3 | — | Surface jump from fall, delayed launch and the first vertical step |
| X3 | [`04:856B`](../native-code/x3/x3-shared-0493d9.md) | `04:856B` | `02056B` | 8/8 | 2 | — | Surface jump from fall, delayed launch and the first vertical step |
| X3 | [`04:93FB`](../native-code/x3/x3-shared-0493d9.md) | `04:93FB` | `0213FB` | 8/8 | 2 | — | Surface jump from fall, delayed launch and the first vertical step |
| X3 | [`04:A8C1`](../native-code/x3/x3-shared-0493d9.md) | `04:A8C1` | `0228C1` | 8/8 | 2 | — | Surface jump from fall, delayed launch and the first vertical step |

## Overdrive Ostrich reveal, HUD and battle request

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:E887`](../native-code/x2/x2-shared-08e887.md) | `08:E887` | `046887` | 8/8 | 1 | — | Overdrive Ostrich landing, turn, call and hold |
| X2 | [`08:E8A3`](../native-code/x2/x2-shared-08e887.md) | `08:E8A3` | `0468A3` | 8/8 | 1 | — | Overdrive Ostrich landing, turn, call and hold |
| X2 | [`08:E8C2`](../native-code/x2/x2-shared-08e887.md) | `08:E8C2` | `0468C2` | 8/8 | 1 | — | Overdrive Ostrich landing, turn, call and hold |
| X2 | [`08:E8DA`](../native-code/x2/x2-shared-08e887.md) | `08:E8DA` | `0468DA` | 8/8 | 1 | — | Overdrive Ostrich landing, turn, call and hold |
| X2 | [`08:E8ED`](../native-code/x2/x2-shared-08e887.md) | `08:E8ED` | `0468ED` | 8/8 | 1 | — | Overdrive Ostrich landing, turn, call and hold |
| X2 | [`08:E8FE`](../native-code/x2/x2-shared-08e8fe.md) | `08:E8FE` | `0468FE` | 8/8 | 3 | — | Overdrive Ostrich HP fill, both arena requests and player release |
| X2 | [`08:E91A`](../native-code/x2/x2-shared-08e8fe.md) | `08:E91A` | `04691A` | 8/8 | 3 | — | Overdrive Ostrich HP fill, both arena requests and player release |

## Overdrive Ostrich rematch by pad 8

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:F185`](../native-code/x2/x2-additional-checkpoints-12.md) | `2A:F185` | `157185` | 8/8 | 1 | — | Stage 12 transport pads and rematch checkpoints |
| X2 | [`2A:F1AB`](../native-code/x2/x2-additional-checkpoints-12.md) | `2A:F1AB` | `1571AB` | 8/16 | 1 | — | Stage 12 transport pads and rematch checkpoints |
| X2 | [`2A:F06E`](../native-code/x2/x2-additional-checkpoints-12.md) | `2A:F06E` | `15706E` | 16/8 | 1 | — | Stage 12 transport pads and rematch checkpoints |
| X2 | [`2A:F0DB`](../native-code/x2/x2-additional-checkpoints-12.md) | `2A:F0DB` | `1570DB` | 8/8 | 1 | — | Stage 12 transport pads and rematch checkpoints |
| X2 | [`08:E722`](../native-code/x2/x2-additional-checkpoints-07.md) | `08:E722` | `046722` | 8/8 | 1 | — | Overdrive Ostrich and the two extra stage 07 checkpoint selectors |
| X2 | [`08:F3E2`](../native-code/x2/x2-shared-08f2c9.md) | `08:F3E2` | `0473E2` | 8/8 | 1 | — | Overdrive Ostrich jump, screen exit and deferred signal |
| X2 | [`08:E851`](../native-code/x2/x2-shared-08e78b.md) | `08:E851` | `046851` | 8/8 | 1 | — | Overdrive Ostrich opening request and body readback |
| X2 | [`08:DD02`](../native-code/x2/x2-pool-f653-36.md) | `08:DD02` | `045D02` | 8/8 | 1 | — | Stage $03 camera convergence and ID $36 handoff |
| X2 | [`00:E166`](../native-code/x2/x2-camera-scroll.md) | `00:E166` | `006166` | 16/8 | 1 | — | Camera follow, edge clamps and delayed lock changes |
| X2 | [`00:D708`](../native-code/x2/x2-shared-00d7e6.md) | `00:D708` | `005708` | 8/16 | 1 | — | Tracked health updates, partial segments and the common return |

## Stage latch and the first character transfer

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:953F`](../native-code/x1/x1-stage-route.md) | `80:953F` | `00153F` | 8/8 | 4 | — | Stage Select cursor, confirmation and stage handoff |
| X1 | [`80:9952`](../native-code/x1/x1-checkpoint-loader.md) | `80:9952` | `001952` | 8/8 | 3 | — | Checkpoint directory, camera preload and player handoff |
| X1 | [`80:8332`](../native-code/x1/x1-service-8082c8.md) | `80:8332` | `000332` | 8/8 | 3 | — | NMI display gates, VRAM clears and three DMA queues |

## Repeated platform crossings, route indices and fractional reuse

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:F91A`](../native-code/x1/x1-pool-f336-13.md) | `81:F91A` | `00F91A` | 8/8 | 5 | — | Stage 09 moving platforms, partial groups and player contact |
| X1 | [`80:D2F4`](../native-code/x1/x1-pool-f336-0e.md) | `80:D2F4` | `0052F4` | 8/8 | 3 | — | Stage 05 platform group and two closed movement paths |
| X1 | [`82:82B9`](../native-code/x1/x1-pool-f336-0e.md) | `82:82B9` | `0102B9` | 8/8 | 5 | — | Stage 05 platform group and two closed movement paths |
| X1 | [`81:FAB5`](../native-code/x1/x1-pool-f336-0e.md) | `81:FAB5` | `00FAB5` | 8/8 | 4 | — | Stage 05 platform group and two closed movement paths |
| X1 | [`83:EFFE`](../native-code/x1/x1-pool-f336-0e.md) | `83:EFFE` | `01EFFE` | 8/8 | 2 | — | Stage 05 platform group and two closed movement paths |
| X1 | [`81:FAF7`](../native-code/x1/x1-actor-flamer.md) | `81:FAF7` | `00FAF7` | 16/8 | 4 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`83:F137`](../native-code/x1/x1-actor-flamer.md) | `83:F137` | `01F137` | 8/8 | 2 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`81:FB5A`](../native-code/x1/x1-pool-f336-13.md) | `81:FB5A` | `00FB5A` | 16/8 | 5 | — | Stage 09 moving platforms, partial groups and player contact |
| X1 | [`83:F27D`](../native-code/x1/x1-pool-f336-13.md) | `83:F27D` | `01F27D` | 8/8 | 3 | — | Stage 09 moving platforms, partial groups and player contact |
| X1 | [`81:FBBF`](../native-code/x1/x1-pool-f336-14.md) | `81:FBBF` | `00FBBF` | 16/8 | 4 | — | Sigma stage 2 moving platforms and paired crossing gates |
| X1 | [`83:F360`](../native-code/x1/x1-pool-f336-14.md) | `83:F360` | `01F360` | 8/8 | 2 | — | Sigma stage 2 moving platforms and paired crossing gates |

## Flamer platform selection, body and trail

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:D25A`](../native-code/x1/x1-actor-flamer.md) | `80:D25A` | `00525A` | 8/8 | 6 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`80:D500`](../native-code/x1/x1-actor-flamer.md) | `80:D500` | `005500` | 8/8 | 6 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`83:DF7F`](../native-code/x1/x1-actor-flamer.md) | `83:DF7F` | `01DF7F` | 8/8 | 5 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`83:E0EA`](../native-code/x1/x1-actor-flamer.md) | `83:E0EA` | `01E0EA` | 8/8 | 3 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`83:E13B`](../native-code/x1/x1-actor-flamer.md) | `83:E13B` | `01E13B` | 8/8 | 3 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`84:A1D0`](../native-code/x1/x1-actor-flamer.md) | `84:A1D0` | `0221D0` | 8/8 | 6 | — | Flamer from the stage 05 crossing to the fourth link |

## Stage 01 indirect scroll, double buffering and duplicate admission

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:F50E`](../native-code/x1/x1-pool-f3cf-27.md) | `80:F50E` | `00750E` | 8/8 | 5 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F7C1`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F7C1` | `0177C1` | 8/8 | 5 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F7CC`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F7CC` | `0177CC` | 8/8 | 1 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F7D0`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F7D0` | `0177D0` | 8/8 | 4 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F7EB`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F7EB` | `0177EB` | 16/16 | 4 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F7FD`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F7FD` | `0177FD` | 16/16 | 4 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F84F`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F84F` | `01784F` | 16/16 | 4 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F882`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F882` | `017882` | 16/16 | 4 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F8AC`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F8AC` | `0178AC` | 16/16 | 4 | — | Stage 01 alternating background scroll lists |
| X1 | [`82:F8FB`](../native-code/x1/x1-pool-f3cf-27.md) | `82:F8FB` | `0178FB` | 16/16 | 1 | — | Stage 01 alternating background scroll lists |
| X1 | [`84:A23A`](../native-code/x1/x1-pool-f3cf-27.md) | `84:A23A` | `02223A` | 8/8 | 5 | — | Stage 01 alternating background scroll lists |

## Crystal Snail ice transitions and transfer of sliding speed

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:9481`](../native-code/x2/x2-shared-089481.md) | `08:9481` | `041481` | 8/8 | 2 | — | Player slope drift, lock and fractional carry |
| X2 | [`08:9493`](../native-code/x2/x2-shared-089481.md) | `08:9493` | `041493` | 8/8 | 2 | — | Player slope drift, lock and fractional carry |
| X2 | [`08:94B3`](../native-code/x2/x2-shared-089481.md) | `08:94B3` | `0414B3` | 8/8 | 2 | — | Player slope drift, lock and fractional carry |
| X2 | [`08:959F`](../native-code/x2/x2-shared-089481.md) | `08:959F` | `04159F` | 16/8 | 1 | — | Player slope drift, lock and fractional carry |
| X2 | [`08:C624`](../native-code/x2/x2-shared-089481.md) | `08:C624` | `044624` | 8/8 | 3 | — | Player slope drift, lock and fractional carry |
| X2 | [`08:C640`](../native-code/x2/x2-shared-089481.md) | `08:C640` | `044640` | 8/8 | 3 | — | Player slope drift, lock and fractional carry |
| X2 | [`08:D432`](../native-code/x2/x2-shared-08d432.md) | `08:D432` | `045432` | 8/16 | 3 | — | Slope bases, nested floor sampling and half-pixel motion |
| X2 | [`08:D4C3`](../native-code/x2/x2-shared-08d432.md) | `08:D4C3` | `0454C3` | 8/16 | 2 | — | Slope bases, nested floor sampling and half-pixel motion |
| X2 | [`08:D4CD`](../native-code/x2/x2-shared-08d432.md) | `08:D4CD` | `0454CD` | 8/16 | 2 | — | Slope bases, nested floor sampling and half-pixel motion |
| X2 | [`08:D557`](../native-code/x2/x2-shared-08d432.md) | `08:D557` | `045557` | 8/16 | 2 | — | Slope bases, nested floor sampling and half-pixel motion |

## Hotarion exit and two light publications in a single visit

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`87:A4A7`](../native-code/x1/x1-actor-hotarion.md) | `87:A4A7` | `03A4A7` | 8/8 | 3 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A4AF`](../native-code/x1/x1-actor-hotarion.md) | `87:A4AF` | `03A4AF` | 8/8 | 3 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A4B3`](../native-code/x1/x1-actor-hotarion.md) | `87:A4B3` | `03A4B3` | 8/8 | 3 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A4B7`](../native-code/x1/x1-actor-hotarion.md) | `87:A4B7` | `03A4B7` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A4B9`](../native-code/x1/x1-actor-hotarion.md) | `87:A4B9` | `03A4B9` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A4BC`](../native-code/x1/x1-actor-hotarion.md) | `87:A4BC` | `03A4BC` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A5AE`](../native-code/x1/x1-actor-hotarion.md) | `87:A5AE` | `03A5AE` | 8/8 | 3 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A69D`](../native-code/x1/x1-actor-hotarion.md) | `87:A69D` | `03A69D` | 8/8 | 3 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A8DA`](../native-code/x1/x1-actor-hotarion.md) | `87:A8DA` | `03A8DA` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A48C`](../native-code/x1/x1-actor-hotarion.md) | `87:A48C` | `03A48C` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A496`](../native-code/x1/x1-actor-hotarion.md) | `87:A496` | `03A496` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |
| X1 | [`87:A499`](../native-code/x1/x1-actor-hotarion.md) | `87:A499` | `03A499` | 8/8 | 2 | — | Hotarion admission, light buffers and trail lifetime |

## Crush Crawfish pending capture versus simultaneous weakness

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:D0D4`](../native-code/x3/x3-actor-54.md) | `03:D0D4` | `01D0D4` | 8/8 | 5 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`03:D1C1`](../native-code/x3/x3-actor-54.md) | `03:D1C1` | `01D1C1` | 8/8 | 5 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`03:D1E2`](../native-code/x3/x3-actor-54.md) | `03:D1E2` | `01D1E2` | 8/8 | 5 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`03:D211`](../native-code/x3/x3-actor-54.md) | `03:D211` | `01D211` | 8/8 | 3 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`03:D244`](../native-code/x3/x3-actor-54.md) | `03:D244` | `01D244` | 8/8 | 1 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`03:D277`](../native-code/x3/x3-actor-54.md) | `03:D277` | `01D277` | 8/8 | 3 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`03:D28C`](../native-code/x3/x3-actor-54.md) | `03:D28C` | `01D28C` | 8/8 | 3 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`03:D352`](../native-code/x3/x3-actor-54.md) | `03:D352` | `01D352` | 8/8 | 2 | — | Crush Crawfish room selection, capture and claw return |
| X3 | [`04:D034`](../native-code/x3/x3-blizzard-buffalo.md) | `04:D034` | `025034` | 8/8 | 5 | — | Blizzard Buffalo grab, wall priority and contact damage after a slam |
| X3 | [`04:D0C0`](../native-code/x3/x3-blizzard-buffalo.md) | `04:D0C0` | `0250C0` | 8/8 | 1 | — | Blizzard Buffalo grab, wall priority and contact damage after a slam |

## Bubble Crab rush boundaries and orientation before Spin Wheel contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:C38D`](../native-code/x2/x2-shared-07c38d.md) | `07:C38D` | `03C38D` | 8/8 | 2 | — | Bubble Crab action draw and the right edge carry |
| X2 | [`07:C6EA`](../native-code/x2/x2-shared-07c6ea.md) | `07:C6EA` | `03C6EA` | 8/8 | 2 | — | Bubble Crab Spin Wheel recoil, floor precedence and counterattack |
| X2 | [`07:C6F5`](../native-code/x2/x2-shared-07c6ea.md) | `07:C6F5` | `03C6F5` | 8/8 | 2 | — | Bubble Crab Spin Wheel recoil, floor precedence and counterattack |
| X2 | [`07:C720`](../native-code/x2/x2-shared-07c6ea.md) | `07:C720` | `03C720` | 8/8 | 2 | — | Bubble Crab Spin Wheel recoil, floor precedence and counterattack |
| X2 | [`07:C74B`](../native-code/x2/x2-shared-07c6ea.md) | `07:C74B` | `03C74B` | 8/8 | 1 | — | Bubble Crab Spin Wheel recoil, floor precedence and counterattack |
| X2 | [`07:C846`](../native-code/x2/x2-shared-07c846.md) | `07:C846` | `03C846` | 8/8 | 4 | — | Bubble Crab shared dash, timer edge and Guard interruption |
| X2 | [`07:C880`](../native-code/x2/x2-shared-07c846.md) | `07:C880` | `03C880` | 8/8 | 5 | — | Bubble Crab shared dash, timer edge and Guard interruption |
| X2 | [`07:C892`](../native-code/x2/x2-shared-07c846.md) | `07:C892` | `03C892` | 8/8 | 4 | — | Bubble Crab shared dash, timer edge and Guard interruption |

## Actor and child effect selectors at allocation boundaries

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:A96F`](../native-code/x1/x1-actor-01.md) | `81:A96F` | `00A96F` | 8/8 | 1 | — | Hoganmer shield loss and five-link spike ball |
| X1 | [`81:A8F6`](../native-code/x1/x1-actor-01.md) | `81:A8F6` | `00A8F6` | 8/8 | 1 | — | Hoganmer shield loss and five-link spike ball |
| X1 | [`81:EF6B`](../native-code/x1/x1-actor-01.md) | `81:EF6B` | `00EF6B` | 8/8 | 1 | — | Hoganmer shield loss and five-link spike ball |
| X1 | [`81:E2E0`](../native-code/x1/x1-pool-f3cf-04.md) | `81:E2E0` | `00E2E0` | 8/8 | 2 | — | Three ballistic fragments from a linked component |
| X1 | [`81:EF0A`](../native-code/x1/x1-pool-f3cf-04.md) | `81:EF0A` | `00EF0A` | 8/8 | 1 | — | Three ballistic fragments from a linked component |
| X1 | [`88:A2E7`](../native-code/x1/x1-pool-f3cf-06.md) | `88:A2E7` | `0422E7` | 8/8 | 3 | — | Spark Mandrill thaw fragments and overlapping velocity lookups |
| X1 | [`88:E939`](../native-code/x1/x1-pool-f3cf-06.md) | `88:E939` | `046939` | 8/8 | 2 | — | Spark Mandrill thaw fragments and overlapping velocity lookups |
| X1 | [`81:CAD0`](../native-code/x1/x1-pool-f3cf-07.md) | `81:CAD0` | `00CAD0` | 8/8 | 2 | — | Launch Octopus arm fragments, motion and alternating visibility |
| X1 | [`88:E9BA`](../native-code/x1/x1-pool-f3cf-07.md) | `88:E9BA` | `0469BA` | 8/8 | 1 | — | Launch Octopus arm fragments, motion and alternating visibility |
| X1 | [`81:8703`](../native-code/x1/x1-pool-f3cf-0b.md) | `81:8703` | `008703` | 8/8 | 2 | — | Family 1 effect $0B, player-state filters and asymmetric tracking |
| X1 | [`81:8F1E`](../native-code/x1/x1-pool-f3cf-0b.md) | `81:8F1E` | `008F1E` | 8/8 | 2 | — | Family 1 effect $0B, player-state filters and asymmetric tracking |
| X1 | [`81:8992`](../native-code/x1/x1-pool-f3cf-0b.md) | `81:8992` | `008992` | 8/8 | 2 | — | Family 1 effect $0B, player-state filters and asymmetric tracking |
| X1 | [`81:911D`](../native-code/x1/x1-pool-f3cf-0b.md) | `81:911D` | `00911D` | 8/8 | 2 | — | Family 1 effect $0B, player-state filters and asymmetric tracking |
| X1 | [`81:9C66`](../native-code/x1/x1-pool-f3cf-0b.md) | `81:9C66` | `009C66` | 8/8 | 2 | — | Family 1 effect $0B, player-state filters and asymmetric tracking |
| X1 | [`81:F0C7`](../native-code/x1/x1-pool-f3cf-0b.md) | `81:F0C7` | `00F0C7` | 8/8 | 1 | — | Family 1 effect $0B, player-state filters and asymmetric tracking |
| X1 | [`81:8AD0`](../native-code/x1/x1-pool-f3cf-0e.md) | `81:8AD0` | `008AD0` | 8/8 | 3 | — | Player death effect with two launch groups and progressively slower turns |
| X1 | [`81:8B0D`](../native-code/x1/x1-pool-f3cf-0e.md) | `81:8B0D` | `008B0D` | 8/8 | 3 | — | Player death effect with two launch groups and progressively slower turns |
| X1 | [`81:F2C6`](../native-code/x1/x1-pool-f3cf-0e.md) | `81:F2C6` | `00F2C6` | 8/8 | 2 | — | Player death effect with two launch groups and progressively slower turns |
| X1 | [`81:DB56`](../native-code/x1/x1-pool-f3cf-0f.md) | `81:DB56` | `00DB56` | 8/8 | 1 | — | Road Attacker fragments, allocation and alternating retirement |
| X1 | [`81:F35E`](../native-code/x1/x1-pool-f3cf-0f.md) | `81:F35E` | `00F35E` | 8/8 | 1 | — | Road Attacker fragments, allocation and alternating retirement |

## Gunner launch, aim and reinforced contact after placement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:F62D`](../native-code/x3/x3-shared-04f66f.md) | `04:F62D` | `02762D` | 8/8 | 3 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F66F`](../native-code/x3/x3-shared-04f66f.md) | `04:F66F` | `02766F` | 8/8 | 3 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F68D`](../native-code/x3/x3-shared-04f66f.md) | `04:F68D` | `02768D` | 16/8 | 3 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F6BD`](../native-code/x3/x3-shared-04f66f.md) | `04:F6BD` | `0276BD` | 8/8 | 1 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F6CA`](../native-code/x3/x3-shared-04f66f.md) | `04:F6CA` | `0276CA` | 8/8 | 1 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F6D0`](../native-code/x3/x3-shared-04f66f.md) | `04:F6D0` | `0276D0` | 8/8 | 1 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F6EF`](../native-code/x3/x3-shared-04f66f.md) | `04:F6EF` | `0276EF` | 8/8 | 3 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F72C`](../native-code/x3/x3-shared-04f66f.md) | `04:F72C` | `02772C` | 16/8 | 4 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F768`](../native-code/x3/x3-shared-04f66f.md) | `04:F768` | `027768` | 8/8 | 3 | — | Head Gunner horizontal speed, steering and rising trail |
| X3 | [`04:F7C9`](../native-code/x3/x3-shared-04f66f.md) | `04:F7C9` | `0277C9` | 8/8 | 3 | — | Head Gunner horizontal speed, steering and rising trail |

## Opening item followers, palette teardown and dynamic selectors

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:F387`](../native-code/x2/x2-shared-07f387.md) | `07:F387` | `03F387` | 8/8 | 4 | — | Opening group palette children, launch interval and two restore paths |
| X2 | [`07:F3AA`](../native-code/x2/x2-shared-07f387.md) | `07:F3AA` | `03F3AA` | 8/16 | 4 | — | Opening group palette children, launch interval and two restore paths |
| X2 | [`07:F3D9`](../native-code/x2/x2-shared-07f387.md) | `07:F3D9` | `03F3D9` | 8/8 | 4 | — | Opening group palette children, launch interval and two restore paths |
| X2 | [`07:F3DE`](../native-code/x2/x2-shared-07f387.md) | `07:F3DE` | `03F3DE` | 8/8 | 4 | — | Opening group palette children, launch interval and two restore paths |
| X2 | [`07:F403`](../native-code/x2/x2-shared-07f387.md) | `07:F403` | `03F403` | 8/8 | 3 | — | Opening group palette children, launch interval and two restore paths |
| X2 | [`07:F419`](../native-code/x2/x2-shared-07f387.md) | `07:F419` | `03F419` | 16/16 | 2 | — | Opening group palette children, launch interval and two restore paths |

## Player recoil with and without the Body upgrade

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:8651`](../native-code/x1/x1-shared-818651.md) | `81:8651` | `008651` | 8/8 | 4 | — | Recoil impulse, Body timing and cancellation of the small pulse |
| X1 | [`81:865A`](../native-code/x1/x1-shared-818651.md) | `81:865A` | `00865A` | 8/8 | 4 | — | Recoil impulse, Body timing and cancellation of the small pulse |
| X1 | [`81:8699`](../native-code/x1/x1-shared-818651.md) | `81:8699` | `008699` | 8/8 | 4 | — | Recoil impulse, Body timing and cancellation of the small pulse |

## Buster firing pose and facing on landing in the fortress

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:98CD`](../native-code/x2/x2-shared-0898cd.md) | `08:98CD` | `0418CD` | 8/8 | 4 | — | Fall into Land, ladder sampling and first-shot priority |
| X2 | [`08:9962`](../native-code/x2/x2-shared-0898cd.md) | `08:9962` | `041962` | 8/8 | 3 | — | Fall into Land, ladder sampling and first-shot priority |
| X2 | [`08:9979`](../native-code/x2/x2-shared-0898cd.md) | `08:9979` | `041979` | 8/8 | 2 | — | Fall into Land, ladder sampling and first-shot priority |
| X2 | [`08:9982`](../native-code/x2/x2-shared-0898cd.md) | `08:9982` | `041982` | 8/8 | 2 | — | Fall into Land, ladder sampling and first-shot priority |
| X2 | [`08:999B`](../native-code/x2/x2-shared-0898cd.md) | `08:999B` | `04199B` | 8/8 | 2 | — | Fall into Land, ladder sampling and first-shot priority |
| X2 | [`08:99BC`](../native-code/x2/x2-shared-0898cd.md) | `08:99BC` | `0419BC` | 8/8 | 2 | — | Fall into Land, ladder sampling and first-shot priority |
| X2 | [`08:BA31`](../native-code/x2/x2-shared-0898cd.md) | `08:BA31` | `043A31` | 8/8 | 2 | — | Fall into Land, ladder sampling and first-shot priority |

## Moving wall successors, grip release and contact correction

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:DD69`](../native-code/x3/x3-shared-04dd88.md) | `04:DD69` | `025D69` | 8/16 | 5 | — | Moving wall correction, side masks and the pressure latch |
| X3 | [`04:DD88`](../native-code/x3/x3-shared-04dd88.md) | `04:DD88` | `025D88` | 16/16 | 3 | — | Moving wall correction, side masks and the pressure latch |
| X3 | [`04:DD9D`](../native-code/x3/x3-shared-04dd88.md) | `04:DD9D` | `025D9D` | 16/16 | 2 | — | Moving wall correction, side masks and the pressure latch |
| X3 | [`04:DDB5`](../native-code/x3/x3-shared-04dd88.md) | `04:DDB5` | `025DB5` | 16/16 | 5 | — | Moving wall correction, side masks and the pressure latch |
| X3 | [`04:DDEE`](../native-code/x3/x3-shared-04dd88.md) | `04:DDEE` | `025DEE` | 8/16 | 5 | — | Moving wall correction, side masks and the pressure latch |
| X3 | [`04:DE1E`](../native-code/x3/x3-shared-04dd88.md) | `04:DE1E` | `025E1E` | 16/16 | 5 | — | Moving wall correction, side masks and the pressure latch |
| X3 | [`04:DE21`](../native-code/x3/x3-shared-04dd88.md) | `04:DE21` | `025E21` | 8/8 | 5 | — | Moving wall correction, side masks and the pressure latch |

## Shared launch solver with the original arithmetic ports

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:DE22`](../native-code/x3/x3-shared-04de22.md) | `04:DE22` | `025E22` | 16/16 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DE40`](../native-code/x3/x3-shared-04de22.md) | `04:DE40` | `025E40` | 16/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DE68`](../native-code/x3/x3-shared-04de22.md) | `04:DE68` | `025E68` | 16/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DE79`](../native-code/x3/x3-shared-04de22.md) | `04:DE79` | `025E79` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DE97`](../native-code/x3/x3-shared-04de22.md) | `04:DE97` | `025E97` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DEA7`](../native-code/x3/x3-shared-04de22.md) | `04:DEA7` | `025EA7` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DEB5`](../native-code/x3/x3-shared-04de22.md) | `04:DEB5` | `025EB5` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DEB7`](../native-code/x3/x3-shared-04de22.md) | `04:DEB7` | `025EB7` | 16/16 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DEB8`](../native-code/x3/x3-shared-04de22.md) | `04:DEB8` | `025EB8` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DED9`](../native-code/x3/x3-shared-04de22.md) | `04:DED9` | `025ED9` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF09`](../native-code/x3/x3-shared-04de22.md) | `04:DF09` | `025F09` | 16/8 | 2 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF16`](../native-code/x3/x3-shared-04de22.md) | `04:DF16` | `025F16` | 16/8 | 2 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF19`](../native-code/x3/x3-shared-04de22.md) | `04:DF19` | `025F19` | 16/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF39`](../native-code/x3/x3-shared-04de22.md) | `04:DF39` | `025F39` | 8/8 | 3 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF3A`](../native-code/x3/x3-shared-04de22.md) | `04:DF3A` | `025F3A` | 16/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF40`](../native-code/x3/x3-shared-04de22.md) | `04:DF40` | `025F40` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF41`](../native-code/x3/x3-shared-04de22.md) | `04:DF41` | `025F41` | 8/8 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X3 | [`04:DF6F`](../native-code/x3/x3-shared-04de22.md) | `04:DF6F` | `025F6F` | 8/16 | 6 | — | Discrete launch velocity, coefficient selection and three-title execution controls |
| X1 | [`83:CEE4`](../native-code/x1/x1-actor-30.md) | `83:CEE4` | `01CEE4` | 8/8 | 1 | — | Dig Labour pickaxe timing, owner feedback and exhausted shot slots |
| X1 | [`83:CF55`](../native-code/x1/x1-actor-30.md) | `83:CF55` | `01CF55` | 8/8 | 1 | — | Dig Labour pickaxe timing, owner feedback and exhausted shot slots |
| X1 | [`84:ACB4`](../native-code/x1/x1-actor-30.md) | `84:ACB4` | `022CB4` | 8/8 | 1 | — | Dig Labour pickaxe timing, owner feedback and exhausted shot slots |
| X1 | [`84:ADEB`](../native-code/x1/x1-actor-30.md) | `84:ADEB` | `022DEB` | 8/8 | 1 | — | Dig Labour pickaxe timing, owner feedback and exhausted shot slots |
| X2 | [`02:B2FC`](../native-code/x2/x2-shared-0481c1.md) | `02:B2FC` | `0132FC` | 8/8 | 1 | — | Discrete launch solver at $04:81C1 and three velocity consumers |
| X2 | [`02:B33E`](../native-code/x2/x2-shared-0481c1.md) | `02:B33E` | `01333E` | 8/8 | 1 | — | Discrete launch solver at $04:81C1 and three velocity consumers |
| X2 | [`03:DA5F`](../native-code/x2/x2-shared-0481c1.md) | `03:DA5F` | `01DA5F` | 8/8 | 1 | — | Discrete launch solver at $04:81C1 and three velocity consumers |
| X2 | [`03:DAA6`](../native-code/x2/x2-shared-0481c1.md) | `03:DAA6` | `01DAA6` | 8/8 | 1 | — | Discrete launch solver at $04:81C1 and three velocity consumers |
| X2 | [`29:B29D`](../native-code/x2/x2-shared-0481c1.md) | `29:B29D` | `14B29D` | 8/8 | 1 | — | Discrete launch solver at $04:81C1 and three velocity consumers |
| X2 | [`04:81C1`](../native-code/x2/x2-shared-0481c1.md) | `04:81C1` | `0201C1` | 16/8 | 3 | — | Discrete launch solver at $04:81C1 and three velocity consumers |
| X2 | [`04:82E0`](../native-code/x2/x2-shared-0481c1.md) | `04:82E0` | `0202E0` | 8/8 | 3 | — | Discrete launch solver at $04:81C1 and three velocity consumers |

## Contact rectangles of moving platforms and mounted Flamer

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:F11B`](../native-code/x1/x1-pool-f336-0e.md) | `83:F11B` | `01F11B` | 16/8 | 4 | — | Stage 05 platform group and two closed movement paths |
| X1 | [`83:F186`](../native-code/x1/x1-actor-flamer.md) | `83:F186` | `01F186` | 16/8 | 4 | — | Flamer from the stage 05 crossing to the fourth link |
| X1 | [`83:F2D3`](../native-code/x1/x1-pool-f336-13.md) | `83:F2D3` | `01F2D3` | 16/8 | 4 | — | Stage 09 moving platforms, partial groups and player contact |
| X1 | [`83:F33E`](../native-code/x1/x1-pool-f336-13.md) | `83:F33E` | `01F33E` | 16/8 | 3 | — | Stage 09 moving platforms, partial groups and player contact |
| X1 | [`83:F3F7`](../native-code/x1/x1-pool-f336-14.md) | `83:F3F7` | `01F3F7` | 16/8 | 4 | — | Sigma stage 2 moving platforms and paired crossing gates |

## Extra lives, original map and pickup contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:A37F`](../native-code/x1/x1-drop-motion.md) | `84:A37F` | `02237F` | 8/8 | 1 | — | Extra life from drop selection to collection |
| X1 | [`81:E32A`](../native-code/x1/x1-drop-motion.md) | `81:E32A` | `00E32A` | 8/8 | 4 | — | Extra life from drop selection to collection |
| X1 | [`81:E3A4`](../native-code/x1/x1-drop-motion.md) | `81:E3A4` | `00E3A4` | 8/8 | 2 | — | Extra life from drop selection to collection |
| X1 | [`81:E3DF`](../native-code/x1/x1-drop-motion.md) | `81:E3DF` | `00E3DF` | 8/8 | 2 | — | Extra life from drop selection to collection |
| X1 | [`81:E439`](../native-code/x1/x1-drop-motion.md) | `81:E439` | `00E439` | 8/8 | 2 | — | Extra life from drop selection to collection |
| X1 | [`81:E44C`](../native-code/x1/x1-drop-motion.md) | `81:E44C` | `00E44C` | 8/8 | 2 | — | Extra life from drop selection to collection |
| X1 | [`81:E46F`](../native-code/x1/x1-drop-motion.md) | `81:E46F` | `00E46F` | 8/8 | 3 | — | Extra life from drop selection to collection |

## Contact comparator and vertical flip across revisions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:9C0E`](../native-code/x1/x1-drop-motion.md) | `84:9C0E` | `021C0E` | 8/16 | 3 | — | Extra life from drop selection to collection |
| X2 | [`08:D865`](../native-code/x2/x2-actor-tiranos.md) | `08:D865` | `045865` | 8/16 | 3 | — | Tiranos patrol, timed spawns and projectile ownership |
| X3 | [`04:CC5C`](../native-code/x3/x3-pool-f49b-0a.md) | `04:CC5C` | `024C5C` | 8/16 | 3 | — | Door-side player and pause flags |

## Stored shot turn on the ground

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:A7CF`](../native-code/x2/x2-shared-08a7cf.md) | `08:A7CF` | `0427CF` | 8/8 | 4 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |
| X2 | [`08:A7E1`](../native-code/x2/x2-shared-08a7cf.md) | `08:A7E1` | `0427E1` | 8/8 | 4 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |
| X2 | [`08:A814`](../native-code/x2/x2-shared-08a7cf.md) | `08:A814` | `042814` | 8/8 | 4 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |
| X2 | [`08:A826`](../native-code/x2/x2-shared-08a7cf.md) | `08:A826` | `042826` | 8/8 | 4 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |
| X2 | [`08:A83F`](../native-code/x2/x2-shared-08a7cf.md) | `08:A83F` | `04283F` | 8/8 | 4 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |
| X2 | [`08:A85C`](../native-code/x2/x2-shared-08a7cf.md) | `08:A85C` | `04285C` | 8/8 | 4 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |
| X2 | [`08:A88F`](../native-code/x2/x2-shared-08a7cf.md) | `08:A88F` | `04288F` | 8/8 | 4 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |
| X2 | [`08:AD75`](../native-code/x2/x2-shared-08a7cf.md) | `08:AD75` | `042D75` | 8/8 | 1 | — | Turn on the grounded stored-shot handoff and preserve phase on interruption |

## Scrambler and Wire Sponge first projectile visits

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:D1C1`](../native-code/x2/x2-actor-scrambler.md) | `00:D1C1` | `0051C1` | 8/8 | 1 | — | Scrambler admission, rotor release and Crystal Hunter reflection |
| X2 | [`02:B19F`](../native-code/x2/x2-actor-scrambler.md) | `02:B19F` | `01319F` | 8/8 | 1 | — | Scrambler admission, rotor release and Crystal Hunter reflection |
| X2 | [`02:B1E8`](../native-code/x2/x2-actor-scrambler.md) | `02:B1E8` | `0131E8` | 8/8 | 1 | — | Scrambler admission, rotor release and Crystal Hunter reflection |
| X2 | [`02:B2F4`](../native-code/x2/x2-actor-scrambler.md) | `02:B2F4` | `0132F4` | 8/8 | 1 | — | Scrambler admission, rotor release and Crystal Hunter reflection |
| X2 | [`03:D5C9`](../native-code/x2/x2-pool-fa37-10.md) | `03:D5C9` | `01D5C9` | 8/8 | 1 | — | Projectile pool ID $10 and its eight subtype offsets |
| X2 | [`03:DA27`](../native-code/x2/x2-pool-fa37-10.md) | `03:DA27` | `01DA27` | 8/8 | 1 | — | Projectile pool ID $10 and its eight subtype offsets |
| X2 | [`03:DA3B`](../native-code/x2/x2-pool-fa37-10.md) | `03:DA3B` | `01DA3B` | 8/8 | 1 | — | Projectile pool ID $10 and its eight subtype offsets |

## Charged Frost Shield first scan, rotor and reused projectile slot

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:BAC8`](../native-code/x3/x3-shared-01bad9.md) | `01:BAC8` | `00BAC8` | 8/8 | 7 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BAD9`](../native-code/x3/x3-shared-01bad9.md) | `01:BAD9` | `00BAD9` | 8/8 | 4 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BB0C`](../native-code/x3/x3-shared-01bad9.md) | `01:BB0C` | `00BB0C` | 8/8 | 2 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BB25`](../native-code/x3/x3-shared-01bad9.md) | `01:BB25` | `00BB25` | 8/8 | 4 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BB5B`](../native-code/x3/x3-shared-01bad9.md) | `01:BB5B` | `00BB5B` | 8/8 | 7 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BB6E`](../native-code/x3/x3-shared-01bad9.md) | `01:BB6E` | `00BB6E` | 8/8 | 2 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BB7A`](../native-code/x3/x3-shared-01bad9.md) | `01:BB7A` | `00BB7A` | 8/8 | 2 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BB9B`](../native-code/x3/x3-shared-01bad9.md) | `01:BB9B` | `00BB9B` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BBDB`](../native-code/x3/x3-shared-01bad9.md) | `01:BBDB` | `00BBDB` | 8/8 | 2 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BBDF`](../native-code/x3/x3-shared-01bad9.md) | `01:BBDF` | `00BBDF` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BBED`](../native-code/x3/x3-shared-01bad9.md) | `01:BBED` | `00BBED` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BBFD`](../native-code/x3/x3-shared-01bad9.md) | `01:BBFD` | `00BBFD` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BC07`](../native-code/x3/x3-shared-01bad9.md) | `01:BC07` | `00BC07` | 8/8 | 7 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BC24`](../native-code/x3/x3-shared-01bad9.md) | `01:BC24` | `00BC24` | 8/16 | 4 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BC25`](../native-code/x3/x3-shared-01bad9.md) | `01:BC25` | `00BC25` | 16/8 | 5 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BC9B`](../native-code/x3/x3-shared-01bad9.md) | `01:BC9B` | `00BC9B` | 8/8 | 3 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BCBE`](../native-code/x3/x3-shared-01bad9.md) | `01:BCBE` | `00BCBE` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BCCE`](../native-code/x3/x3-shared-01bad9.md) | `01:BCCE` | `00BCCE` | 8/16 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BCDD`](../native-code/x3/x3-shared-01bad9.md) | `01:BCDD` | `00BCDD` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BCE9`](../native-code/x3/x3-shared-01bad9.md) | `01:BCE9` | `00BCE9` | 8/8 | 2 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BCFE`](../native-code/x3/x3-shared-01bad9.md) | `01:BCFE` | `00BCFE` | 8/8 | 3 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD14`](../native-code/x3/x3-shared-01bad9.md) | `01:BD14` | `00BD14` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD2A`](../native-code/x3/x3-shared-01bad9.md) | `01:BD2A` | `00BD2A` | 8/8 | 3 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD36`](../native-code/x3/x3-shared-01bad9.md) | `01:BD36` | `00BD36` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD43`](../native-code/x3/x3-shared-01bad9.md) | `01:BD43` | `00BD43` | 8/8 | 4 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD47`](../native-code/x3/x3-shared-01bad9.md) | `01:BD47` | `00BD47` | 8/16 | 4 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD65`](../native-code/x3/x3-shared-01bad9.md) | `01:BD65` | `00BD65` | 8/8 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD6C`](../native-code/x3/x3-shared-01bad9.md) | `01:BD6C` | `00BD6C` | 8/16 | 1 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BD9E`](../native-code/x3/x3-shared-01bad9.md) | `01:BD9E` | `00BD9E` | 8/8 | 4 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`01:BDC7`](../native-code/x3/x3-shared-01bad9.md) | `01:BDC7` | `00BDC7` | 8/8 | 4 | — | Held Frost Shield, first scan, dry expiry and slot-sensitive child timing |
| X3 | [`04:CBC4`](../native-code/x3/x3-shared-04cbc4.md) | `04:CBC4` | `024BC4` | 8/8 | 3 | — | Actor overlap search with an explicit self exclusion |
| X3 | [`04:CBD9`](../native-code/x3/x3-shared-04cbc4.md) | `04:CBD9` | `024BD9` | 8/16 | 2 | — | Actor overlap search with an explicit self exclusion |
| X3 | [`04:CBFF`](../native-code/x3/x3-shared-04cbc4.md) | `04:CBFF` | `024BFF` | 8/16 | 2 | — | Actor overlap search with an explicit self exclusion |
| X3 | [`04:CC0B`](../native-code/x3/x3-shared-04cbc4.md) | `04:CC0B` | `024C0B` | 16/16 | 2 | — | Actor overlap search with an explicit self exclusion |
| X3 | [`04:CC0E`](../native-code/x3/x3-shared-04cc0e.md) | `04:CC0E` | `024C0E` | 8/8 | 10 | — | Charged Frost Shield projectile scan, response codes and reused rotor slot |
| X3 | [`04:CC1B`](../native-code/x3/x3-shared-04cc0e.md) | `04:CC1B` | `024C1B` | 8/16 | 10 | — | Charged Frost Shield projectile scan, response codes and reused rotor slot |
| X3 | [`04:CC33`](../native-code/x3/x3-shared-04cc0e.md) | `04:CC33` | `024C33` | 8/16 | 9 | — | Charged Frost Shield projectile scan, response codes and reused rotor slot |
| X3 | [`04:CC46`](../native-code/x3/x3-shared-04cc0e.md) | `04:CC46` | `024C46` | 8/16 | 2 | — | Charged Frost Shield projectile scan, response codes and reused rotor slot |
| X3 | [`04:CC49`](../native-code/x3/x3-shared-04cc0e.md) | `04:CC49` | `024C49` | 8/16 | 7 | — | Charged Frost Shield projectile scan, response codes and reused rotor slot |
| X3 | [`04:CC57`](../native-code/x3/x3-shared-04cc0e.md) | `04:CC57` | `024C57` | 8/16 | 7 | — | Charged Frost Shield projectile scan, response codes and reused rotor slot |
| X1 | [`84:9B7E`](../native-code/x1/x1-actor-compressor.md) | `84:9B7E` | `021B7E` | 8/8 | 1 | — | Compressor pressure, plate carry and impact support |
| X1 | [`84:9BC8`](../native-code/x1/x1-rolling-shield.md) | `84:9BC8` | `021BC8` | 8/8 | 1 | — | Rolling Shield terrain transitions and opposing projectile contacts |
| X2 | [`08:D7D5`](../native-code/x2/x2-actor-gas-pipe.md) | `08:D7D5` | `0457D5` | 8/8 | 1 | — | Gas Pipe ignition and first-overlap priority |
| X2 | [`08:D81F`](../native-code/x2/x2-pool-f90d-16.md) | `08:D81F` | `04581F` | 8/8 | 1 | — | Charged Magnet Mine, projectile attraction and Giga Crush meter conversion |

## Observed rectangle stores and reads before the contact comparison

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:A241`](../native-code/x1/x1-pool-f6a5-00.md) | `81:A241` | `00A241` | 16/8 | 2 | — | Normal buster admission, reflection and deferred impact |

## Aerial arm release and wall kick arbitration

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:AE2B`](../native-code/x2/x2-shared-08ae2b.md) | `08:AE2B` | `042E2B` | 8/8 | 7 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AE3F`](../native-code/x2/x2-shared-08ae2b.md) | `08:AE3F` | `042E3F` | 8/8 | 6 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AE5E`](../native-code/x2/x2-shared-08ae2b.md) | `08:AE5E` | `042E5E` | 8/8 | 1 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AE6D`](../native-code/x2/x2-shared-08ae2b.md) | `08:AE6D` | `042E6D` | 8/8 | 1 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AE77`](../native-code/x2/x2-shared-08ae2b.md) | `08:AE77` | `042E77` | 8/8 | 4 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AE81`](../native-code/x2/x2-shared-08ae2b.md) | `08:AE81` | `042E81` | 8/8 | 4 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AF7D`](../native-code/x2/x2-shared-08ae2b.md) | `08:AF7D` | `042F7D` | 8/8 | 7 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AF91`](../native-code/x2/x2-shared-08ae2b.md) | `08:AF91` | `042F91` | 8/8 | 6 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AFB0`](../native-code/x2/x2-shared-08ae2b.md) | `08:AFB0` | `042FB0` | 8/8 | 1 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AFBF`](../native-code/x2/x2-shared-08ae2b.md) | `08:AFBF` | `042FBF` | 8/8 | 1 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AFC9`](../native-code/x2/x2-shared-08ae2b.md) | `08:AFC9` | `042FC9` | 8/8 | 4 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AFD3`](../native-code/x2/x2-shared-08ae2b.md) | `08:AFD3` | `042FD3` | 8/8 | 4 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |

## Stored arm release in the fortress shaft with real pad input

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:AE55`](../native-code/x2/x2-shared-08ae2b.md) | `08:AE55` | `042E55` | 8/8 | 1 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AFA7`](../native-code/x2/x2-shared-08ae2b.md) | `08:AFA7` | `042FA7` | 8/8 | 1 | — | Interrupt either airborne arm shot with Jump and test the queued wall shot |
| X2 | [`08:AE9A`](../native-code/x2/x2-buster-storage.md) | `08:AE9A` | `042E9A` | 8/8 | 1 | — | Arm upgrade, independent Buster stocks and release routing |
| X2 | [`08:AFEC`](../native-code/x2/x2-buster-storage.md) | `08:AFEC` | `042FEC` | 8/8 | 1 | — | Arm upgrade, independent Buster stocks and release routing |

## Observed terrain probes before and after the X1 rescue target

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:92AC`](../native-code/x1/x1-terrain-motion.md) | `84:92AC` | `0212AC` | 8/16 | 4 | — | Conveyor floor correction and horizontal collision recheck |
| X1 | [`84:9242`](../native-code/x1/x1-terrain-slopes.md) | `84:9242` | `021242` | 16/16 | 4 | — | Floor sampling, slope resolution and center resampling |
| X1 | [`88:A5AC`](../native-code/x1/x1-shared-88a708.md) | `88:A5AC` | `0425AC` | 8/8 | 2 | — | Intro ally, impact acknowledgment, two distinct holds and exhaustion |

## Stage 09 Zero entry and reserved actors

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:A40B`](../native-code/x1/x1-shared-88a40b.md) | `88:A40B` | `04240B` | 8/8 | 4 | — | Zero in stage 09, the two dialogue windows and opposite exits |
| X1 | [`88:A543`](../native-code/x1/x1-shared-88a40b.md) | `88:A543` | `042543` | 8/8 | 4 | — | Zero in stage 09, the two dialogue windows and opposite exits |

## Factory and explicit slots for Zero

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:A382`](../native-code/x1/x1-actor-scrap-robo.md) | `88:A382` | `042382` | 8/8 | 3 | — | Passenger stun round and rescue actor allocation |
| X1 | [`82:D1DE`](../native-code/x1/x1-actor-27.md) | `82:D1DE` | `0151DE` | 8/8 | 3 | — | Ball de Voux placement, release limit and movement timing |

## Stage 07 checkpoint 4, action 64 window, message gates and exit

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:AB24`](../native-code/x2/x2-shared-08ab24.md) | `08:AB24` | `042B24` | 16/16 | 5 | — | Stage 07 checkpoint 4 • action $64 window, message gates and exit |
| X2 | [`08:AB68`](../native-code/x2/x2-shared-08ab24.md) | `08:AB68` | `042B68` | 8/8 | 3 | — | Stage 07 checkpoint 4 • action $64 window, message gates and exit |
| X2 | [`08:AB8F`](../native-code/x2/x2-shared-08ab24.md) | `08:AB8F` | `042B8F` | 8/8 | 2 | — | Stage 07 checkpoint 4 • action $64 window, message gates and exit |
| X2 | [`08:ABA5`](../native-code/x2/x2-shared-08ab24.md) | `08:ABA5` | `042BA5` | 8/8 | 3 | — | Stage 07 checkpoint 4 • action $64 window, message gates and exit |
| X2 | [`08:ABBE`](../native-code/x2/x2-shared-08ab24.md) | `08:ABBE` | `042BBE` | 8/8 | 2 | — | Stage 07 checkpoint 4 • action $64 window, message gates and exit |
| X2 | [`08:ABCA`](../native-code/x2/x2-shared-08ab24.md) | `08:ABCA` | `042BCA` | 8/8 | 2 | — | Stage 07 checkpoint 4 • action $64 window, message gates and exit |
| X2 | [`08:ABEA`](../native-code/x2/x2-shared-08ab24.md) | `08:ABEA` | `042BEA` | 8/8 | 1 | — | Stage 07 checkpoint 4 • action $64 window, message gates and exit |

## Wall slide effects and retained water speed

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:C182`](../native-code/x2/x2-shared-08c182.md) | `08:C182` | `044182` | 8/8 | 3 | — | Wall-slide dust • independent water gates, pool timing and particle origin |
| X2 | [`08:C1CD`](../native-code/x2/x2-shared-08c182.md) | `08:C1CD` | `0441CD` | 16/16 | 3 | — | Wall-slide dust • independent water gates, pool timing and particle origin |
| X2 | [`08:D0C4`](../native-code/x2/x2-shared-08d0f1.md) | `08:D0C4` | `0450C4` | 8/16 | 2 | — | Vertical probes • static water on the upper and lower faces |
| X2 | [`08:D0F1`](../native-code/x2/x2-shared-08d0f1.md) | `08:D0F1` | `0450F1` | 8/16 | 2 | — | Vertical probes • static water on the upper and lower faces |
| X2 | [`08:D4EB`](../native-code/x2/x2-shared-08d0f1.md) | `08:D4EB` | `0454EB` | 8/16 | 4 | — | Vertical probes • static water on the upper and lower faces |

## Frost Shield submerged damage gate, rise and float

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:BBB5`](../native-code/x3/x3-shared-01bbb5.md) | `01:BBB5` | `00BBB5` | 8/8 | 6 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BC2F`](../native-code/x3/x3-shared-01bbb5.md) | `01:BC2F` | `00BC2F` | 8/8 | 6 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BC45`](../native-code/x3/x3-shared-01bbb5.md) | `01:BC45` | `00BC45` | 8/8 | 6 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BC5F`](../native-code/x3/x3-shared-01bbb5.md) | `01:BC5F` | `00BC5F` | 8/8 | 4 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BC63`](../native-code/x3/x3-shared-01bbb5.md) | `01:BC63` | `00BC63` | 8/8 | 2 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BC6D`](../native-code/x3/x3-shared-01bbb5.md) | `01:BC6D` | `00BC6D` | 8/8 | 4 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BE34`](../native-code/x3/x3-shared-01bbb5.md) | `01:BE34` | `00BE34` | 8/8 | 7 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BE4C`](../native-code/x3/x3-shared-01bbb5.md) | `01:BE4C` | `00BE4C` | 8/8 | 5 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BE50`](../native-code/x3/x3-shared-01bbb5.md) | `01:BE50` | `00BE50` | 8/8 | 7 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BE51`](../native-code/x3/x3-shared-01bbb5.md) | `01:BE51` | `00BE51` | 8/8 | 7 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BE54`](../native-code/x3/x3-shared-01bbb5.md) | `01:BE54` | `00BE54` | 8/8 | 2 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |
| X3 | [`01:BE55`](../native-code/x3/x3-shared-01bbb5.md) | `01:BE55` | `00BE55` | 8/8 | 2 | — | Charged Frost Shield in water, rise, surface timer and inhibited weapon scan |

## Second airborne shot, blocked allocations and later rearming

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:9B0B`](../native-code/x3/x3-shared-049b0b.md) | `04:9B0B` | `021B0B` | 8/8 | 2 | — | Airborne second arm shot after the emission check |
| X3 | [`04:9B19`](../native-code/x3/x3-shared-049b0b.md) | `04:9B19` | `021B19` | 8/8 | 2 | — | Airborne second arm shot after the emission check |
| X3 | [`04:9B2E`](../native-code/x3/x3-shared-049b0b.md) | `04:9B2E` | `021B2E` | 8/8 | 1 | — | Airborne second arm shot after the emission check |
| X3 | [`04:99F6`](../native-code/x3/x3-shared-049b0b.md) | `04:99F6` | `0219F6` | 8/8 | 2 | — | Airborne second arm shot after the emission check |

## Stage Select preview normalization and retained cursor fractions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:827C`](../native-code/x3/x3-shared-03822d.md) | `03:827C` | `01827C` | 8/8 | 3 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:8291`](../native-code/x3/x3-shared-03822d.md) | `03:8291` | `018291` | 8/8 | 3 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:829D`](../native-code/x3/x3-shared-03822d.md) | `03:829D` | `01829D` | 8/8 | 3 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:8315`](../native-code/x3/x3-shared-03822d.md) | `03:8315` | `018315` | 8/8 | 3 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:834B`](../native-code/x3/x3-shared-03822d.md) | `03:834B` | `01834B` | 8/8 | 3 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:837E`](../native-code/x3/x3-shared-03822d.md) | `03:837E` | `01837E` | 8/8 | 2 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:8387`](../native-code/x3/x3-shared-03822d.md) | `03:8387` | `018387` | 8/8 | 2 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:83A4`](../native-code/x3/x3-shared-03822d.md) | `03:83A4` | `0183A4` | 8/8 | 2 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:840F`](../native-code/x3/x3-shared-03822d.md) | `03:840F` | `01840F` | 8/8 | 2 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:8420`](../native-code/x3/x3-shared-03822d.md) | `03:8420` | `018420` | 16/8 | 2 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:83D1`](../native-code/x3/x3-shared-03822d.md) | `03:83D1` | `0183D1` | 8/8 | 2 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:83EB`](../native-code/x3/x3-shared-03822d.md) | `03:83EB` | `0183EB` | 8/8 | 1 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:83F8`](../native-code/x3/x3-shared-03822d.md) | `03:83F8` | `0183F8` | 8/8 | 1 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:843A`](../native-code/x3/x3-shared-03822d.md) | `03:843A` | `01843A` | 8/8 | 1 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |
| X3 | [`03:84AE`](../native-code/x3/x3-shared-03822d.md) | `03:84AE` | `0184AE` | 8/8 | 1 | — | Stage Select preview, cursor changes, arrival test and three-part transfer |

## Storm Eagle scrolling bands and support trigger

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:FACF`](../native-code/x1/x1-pool-f3cf-2f.md) | `83:FACF` | `01FACF` | 8/8 | 7 | — | Stage 05 rotating background scroll and camera crossing |
| X1 | [`87:EE82`](../native-code/x1/x1-pool-f336-10.md) | `87:EE82` | `03EE82` | 8/8 | 1 | — | Stage 05 delayed falling supports |

## Storm Eagle window bounds and descriptor lengths

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`87:F110`](../native-code/x1/x1-pool-f3cf-2e.md) | `87:F110` | `03F110` | 8/8 | 8 | — | Stage 05 two-channel window controller |

## Held charge and weapon switches on both sides of a threshold

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:BF56`](../native-code/x2/x2-shared-08bf56.md) | `08:BF56` | `043F56` | 8/8 | 3 | — | Shoulder selection • conditional charge reset and shared palette copies |
| X2 | [`08:BF86`](../native-code/x2/x2-shared-08bf56.md) | `08:BF86` | `043F86` | 8/8 | 4 | — | Shoulder selection • conditional charge reset and shared palette copies |
| X2 | [`08:C4F0`](../native-code/x2/x2-shared-08c4f0.md) | `08:C4F0` | `0444F0` | 8/8 | 2 | — | Buster request overrides before shot activation |

## Chop Register activation and release of camera limits

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`29:8083`](../native-code/x2/x2-shared-298083.md) | `29:8083` | `148083` | 8/8 | 6 | — | Chop Register, three room colors and the first palette transfer |

## Opening flight, projectile relay, dialogue and player release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:9672`](../native-code/x3/x3-shared-049672.md) | `04:9672` | `021672` | 8/8 | 2 | — | Opening flight, the two camera thresholds and a word-sized pose |
| X3 | [`04:96DC`](../native-code/x3/x3-shared-049672.md) | `04:96DC` | `0216DC` | 8/8 | 2 | — | Opening flight, the two camera thresholds and a word-sized pose |
| X3 | [`04:96FB`](../native-code/x3/x3-shared-049672.md) | `04:96FB` | `0216FB` | 16/16 | 2 | — | Opening flight, the two camera thresholds and a word-sized pose |
| X3 | [`03:A85C`](../native-code/x3/x3-shared-03a85c.md) | `03:A85C` | `01A85C` | 8/8 | 1 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A8B1`](../native-code/x3/x3-shared-03a85c.md) | `03:A8B1` | `01A8B1` | 8/8 | 2 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A8D6`](../native-code/x3/x3-shared-03a85c.md) | `03:A8D6` | `01A8D6` | 8/8 | 2 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A8F6`](../native-code/x3/x3-shared-03a85c.md) | `03:A8F6` | `01A8F6` | 16/16 | 2 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A970`](../native-code/x3/x3-shared-03a85c.md) | `03:A970` | `01A970` | 8/8 | 1 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A984`](../native-code/x3/x3-shared-03a85c.md) | `03:A984` | `01A984` | 8/8 | 1 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A991`](../native-code/x3/x3-shared-03a85c.md) | `03:A991` | `01A991` | 8/8 | 1 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A99D`](../native-code/x3/x3-shared-03a85c.md) | `03:A99D` | `01A99D` | 8/8 | 1 | — | Intro fixed actor, linked flight and release to the player |
| X3 | [`03:A9FF`](../native-code/x3/x3-shared-03a85c.md) | `03:A9FF` | `01A9FF` | 8/8 | 1 | — | Intro fixed actor, linked flight and release to the player |

## Injected burst and Sabre control requests

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:D2E1`](../native-code/x3/x3-shared-04d2e1.md) | `04:D2E1` | `0252E1` | 8/8 | 4 | — | Three pending commands and the scripted Buster initialization |
| X3 | [`04:D2EC`](../native-code/x3/x3-shared-04d2e1.md) | `04:D2EC` | `0252EC` | 8/8 | 3 | — | Three pending commands and the scripted Buster initialization |
| X3 | [`04:D2FA`](../native-code/x3/x3-shared-04d2e1.md) | `04:D2FA` | `0252FA` | 8/8 | 3 | — | Three pending commands and the scripted Buster initialization |
| X3 | [`04:A02C`](../native-code/x3/x3-shared-04d2e1.md) | `04:A02C` | `02202C` | 8/8 | 3 | — | Three pending commands and the scripted Buster initialization |

## Serges defence, delayed projectile selection and the reused vertical fraction

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`29:9C62`](../native-code/x2/x2-shared-299c62.md) | `29:9C62` | `149C62` | 8/8 | 4 | — | Serges, entering combat and the mapped input wait |
| X2 | [`29:9D07`](../native-code/x2/x2-shared-299c62.md) | `29:9D07` | `149D07` | 8/8 | 2 | — | Serges, entering combat and the mapped input wait |
| X2 | [`29:9EE7`](../native-code/x2/x2-shared-299ee7.md) | `29:9EE7` | `149EE7` | 8/8 | 6 | — | Serges platform, paired end contacts and rider correction |
| X2 | [`29:9E4D`](../native-code/x2/x2-shared-299ee7.md) | `29:9E4D` | `149E4D` | 8/8 | 3 | — | Serges platform, paired end contacts and rider correction |
| X2 | [`29:A0BF`](../native-code/x2/x2-shared-299ee7.md) | `29:A0BF` | `14A0BF` | 8/8 | 5 | — | Serges platform, paired end contacts and rider correction |
| X2 | [`29:9F81`](../native-code/x2/x2-shared-299f81.md) | `29:9F81` | `149F81` | 8/8 | 4 | — | Serges role four, two owners and a timed receiver |
| X2 | [`29:A0E3`](../native-code/x2/x2-shared-29a0e3.md) | `29:A0E3` | `14A0E3` | 8/8 | 4 | — | Serges, three projection phases before a projectile attempt |
| X2 | [`29:9D25`](../native-code/x2/x2-pool-fa37-26.md) | `29:9D25` | `149D25` | 8/8 | 3 | — | Serges projectile $26 in the $1318 pool, shot cadence and camera retirement |
| X2 | [`29:A178`](../native-code/x2/x2-pool-fa37-26.md) | `29:A178` | `14A178` | 8/8 | 4 | — | Serges projectile $26 in the $1318 pool, shot cadence and camera retirement |
| X2 | [`29:A1BC`](../native-code/x2/x2-pool-fa37-26.md) | `29:A1BC` | `14A1BC` | 8/8 | 3 | — | Serges projectile $26 in the $1318 pool, shot cadence and camera retirement |
| X2 | [`29:9B04`](../native-code/x2/x2-fortress-boss.md) | `29:9B04` | `149B04` | 8/8 | 4 | — | Roaming X-Hunter selection, child allocation and shared room setup |

## Sea Canthller CX4 boundary requests and alternating WRAM pairs

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:963A`](../native-code/x2/x2-shared-039671.md) | `03:963A` | `01963A` | 8/8 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:9686`](../native-code/x2/x2-shared-039671.md) | `03:9686` | `019686` | 16/16 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:9692`](../native-code/x2/x2-shared-039671.md) | `03:9692` | `019692` | 16/16 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:96AC`](../native-code/x2/x2-shared-039671.md) | `03:96AC` | `0196AC` | 16/16 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |
| X2 | [`03:96B8`](../native-code/x2/x2-shared-039671.md) | `03:96B8` | `0196B8` | 16/16 | 1 | — | Searchlight C4 edge requests and alternating HDMA buffers |

## CX4 opening and checkpoint windows and the stage 13 damage interval

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:E5D5`](../native-code/x3/x3-pool-f49b-09.md) | `01:E5D5` | `00E5D5` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E5E0`](../native-code/x3/x3-pool-f49b-09.md) | `01:E5E0` | `00E5E0` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E647`](../native-code/x3/x3-pool-f49b-09.md) | `01:E647` | `00E647` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E668`](../native-code/x3/x3-pool-f49b-09.md) | `01:E668` | `00E668` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E69D`](../native-code/x3/x3-pool-f49b-09.md) | `01:E69D` | `00E69D` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E6C9`](../native-code/x3/x3-pool-f49b-09.md) | `01:E6C9` | `00E6C9` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E6F0`](../native-code/x3/x3-pool-f49b-09.md) | `01:E6F0` | `00E6F0` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E710`](../native-code/x3/x3-pool-f49b-09.md) | `01:E710` | `00E710` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E73A`](../native-code/x3/x3-pool-f49b-09.md) | `01:E73A` | `00E73A` | 8/8 | 1 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E7D8`](../native-code/x3/x3-pool-f49b-09.md) | `01:E7D8` | `00E7D8` | 8/8 | 3 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E81B`](../native-code/x3/x3-pool-f49b-09.md) | `01:E81B` | `00E81B` | 16/16 | 2 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`01:E7EF`](../native-code/x3/x3-pool-f49b-09.md) | `01:E7EF` | `00E7EF` | 16/16 | 3 | — | Intro dual-window controller in the type 0 pool |
| X3 | [`05:9D4C`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:9D4C` | `029D4C` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:9D57`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:9D57` | `029D57` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:9D79`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:9D79` | `029D79` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:9D9F`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:9D9F` | `029D9F` | 8/8 | 1 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8B2E`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8B2E` | `028B2E` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8B46`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8B46` | `028B46` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8B84`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8B84` | `028B84` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8BAF`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8BAF` | `028BAF` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8BCF`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8BCF` | `028BCF` | 8/8 | 3 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8BDB`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8BDB` | `028BDB` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8BE7`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8BE7` | `028BE7` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8C0A`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8C0A` | `028C0A` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8C32`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8C32` | `028C32` | 8/8 | 1 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8C51`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8C51` | `028C51` | 8/8 | 1 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8C5F`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8C5F` | `028C5F` | 8/8 | 1 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8C71`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8C71` | `028C71` | 8/8 | 1 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8CBF`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8CBF` | `028CBF` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8CF5`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8CF5` | `028CF5` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8D1A`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8D1A` | `028D1A` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8D41`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8D41` | `028D41` | 16/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8D6E`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8D6E` | `028D6E` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8D85`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8D85` | `028D85` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`05:8DAE`](../native-code/x3/x3-pool-f8d8-2d.md) | `05:8DAE` | `028DAE` | 8/8 | 1 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`01:E775`](../native-code/x3/x3-pool-f8d8-2d.md) | `01:E775` | `00E775` | 8/8 | 2 | — | Stage 13 actor $5F and projectile $2D window hazard |
| X3 | [`08:D613`](../native-code/x3/x3-shared-08d53f.md) | `08:D613` | `045613` | 8/8 | 1 | — | Stage 00 checkpoint 5, paired window channels and a moving argument origin |
| X3 | [`08:D688`](../native-code/x3/x3-shared-08d53f.md) | `08:D688` | `045688` | 8/8 | 1 | — | Stage 00 checkpoint 5, paired window channels and a moving argument origin |
| X3 | [`08:D68D`](../native-code/x3/x3-shared-08d53f.md) | `08:D68D` | `04568D` | 8/8 | 1 | — | Stage 00 checkpoint 5, paired window channels and a moving argument origin |

## Bee Blader deck death with full object or event pools

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`83:FE44`](../native-code/x1/x1-event-1b.md) | `83:FE44` | `01FE44` | 8/8 | 3 | — | Bee Blader's two-pass foreground edits |
| X1 | [`83:FE75`](../native-code/x1/x1-event-1b.md) | `83:FE75` | `01FE75` | 8/8 | 3 | — | Bee Blader's two-pass foreground edits |
| X1 | [`82:E5CF`](../native-code/x1/x1-event-1b.md) | `82:E5CF` | `0165CF` | 8/8 | 3 | — | Bee Blader's two-pass foreground edits |
| X1 | [`82:F689`](../native-code/x1/x1-pool-f3cf-24.md) | `82:F689` | `017689` | 8/8 | 3 | — | X1 type 1 ID $24 nine-member fragment burst |
| X1 | [`82:F6EF`](../native-code/x1/x1-pool-f3cf-25.md) | `82:F6EF` | `0176EF` | 8/8 | 3 | — | Bee Blader wreck fragments and alternating display |

## Ganseki Carrier, reachable drop weights and injected result six

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:D622`](../native-code/x3/x3-shared-04d66f.md) | `04:D622` | `025622` | 8/8 | 1 | — | Reward result six, the reachable weights and the unused zero mask |
| X3 | [`04:D66F`](../native-code/x3/x3-shared-04d66f.md) | `04:D66F` | `02566F` | 8/8 | 1 | — | Reward result six, the reachable weights and the unused zero mask |
| X3 | [`3C:ACCB`](../native-code/x3/x3-shared-3caccb.md) | `3C:ACCB` | `1E2CCB` | 8/8 | 1 | — | Ganseki Carrier destruction before the fifth reward draw |
| X3 | [`3C:AD00`](../native-code/x3/x3-shared-3caccb.md) | `3C:AD00` | `1E2D00` | 8/8 | 2 | — | Ganseki Carrier destruction before the fifth reward draw |
| X3 | [`3C:AD04`](../native-code/x3/x3-shared-3caccb.md) | `3C:AD04` | `1E2D04` | 8/8 | 2 | — | Ganseki Carrier destruction before the fifth reward draw |
| X3 | [`3C:AD06`](../native-code/x3/x3-shared-3caccb.md) | `3C:AD06` | `1E2D06` | 8/8 | 2 | — | Ganseki Carrier destruction before the fifth reward draw |

## Victoroid delayed item draw and the last attacking weapon

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`07:D508`](../native-code/x3/x3-shared-07d508.md) | `07:D508` | `03D508` | 8/8 | 4 | — | Victoroid destruction, late weapon-column choice and same-visit release |
| X3 | [`07:D53D`](../native-code/x3/x3-shared-07d508.md) | `07:D53D` | `03D53D` | 8/8 | 4 | — | Victoroid destruction, late weapon-column choice and same-visit release |
| X3 | [`07:D543`](../native-code/x3/x3-shared-07d508.md) | `07:D543` | `03D543` | 8/8 | 4 | — | Victoroid destruction, late weapon-column choice and same-visit release |
| X3 | [`07:D54D`](../native-code/x3/x3-shared-07d508.md) | `07:D54D` | `03D54D` | 8/8 | 4 | — | Victoroid destruction, late weapon-column choice and same-visit release |
| X3 | [`07:D562`](../native-code/x3/x3-shared-07d508.md) | `07:D562` | `03D562` | 8/8 | 1 | — | Victoroid destruction, late weapon-column choice and same-visit release |
| X3 | [`07:D566`](../native-code/x3/x3-shared-07d508.md) | `07:D566` | `03D566` | 8/8 | 3 | — | Victoroid destruction, late weapon-column choice and same-visit release |
| X3 | [`07:D56E`](../native-code/x3/x3-shared-07d508.md) | `07:D56E` | `03D56E` | 8/8 | 4 | — | Victoroid destruction, late weapon-column choice and same-visit release |

## Bee Blader reservation, position and first rotor attempt

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:D546`](../native-code/x1/x1-pool-f3cf-1f.md) | `80:D546` | `005546` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`80:F4E6`](../native-code/x1/x1-pool-f3cf-1f.md) | `80:F4E6` | `0074E6` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`80:FA71`](../native-code/x1/x1-pool-f3cf-1f.md) | `80:FA71` | `007A71` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:82D3`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:82D3` | `0102D3` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:B88F`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:B88F` | `01388F` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:B8DC`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:B8DC` | `0138DC` | 8/16 | 3 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:B8DF`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:B8DF` | `0138DF` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:B8F4`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:B8F4` | `0138F4` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:B95D`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:B95D` | `01395D` | 8/8 | 5 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:B972`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:B972` | `013972` | 8/8 | 2 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:F45E`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:F45E` | `01745E` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:F47F`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:F47F` | `01747F` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |
| X1 | [`82:F499`](../native-code/x1/x1-pool-f3cf-1f.md) | `82:F499` | `017499` | 8/8 | 6 | — | Bee Blader rotor allocation, following and upward launch |

## Violen defeat in the fortress and the roaming encounter

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`29:A316`](../native-code/x2/x2-shared-29a316.md) | `29:A316` | `14A316` | 8/8 | 3 | — | Violen, delayed floor test and stage-dependent opening |
| X2 | [`29:A33F`](../native-code/x2/x2-shared-29a316.md) | `29:A33F` | `14A33F` | 8/8 | 3 | — | Violen, delayed floor test and stage-dependent opening |
| X2 | [`29:A370`](../native-code/x2/x2-shared-29a316.md) | `29:A370` | `14A370` | 8/8 | 1 | — | Violen, delayed floor test and stage-dependent opening |
| X2 | [`29:A382`](../native-code/x2/x2-shared-29a316.md) | `29:A382` | `14A382` | 8/8 | 3 | — | Violen, delayed floor test and stage-dependent opening |
| X2 | [`29:A395`](../native-code/x2/x2-shared-29a316.md) | `29:A395` | `14A395` | 8/8 | 2 | — | Violen, delayed floor test and stage-dependent opening |
| X2 | [`29:A3BE`](../native-code/x2/x2-shared-29a3be.md) | `29:A3BE` | `14A3BE` | 8/8 | 4 | — | Violen, contact order and the first accepted buster hit |
| X2 | [`29:A3C8`](../native-code/x2/x2-shared-29a3be.md) | `29:A3C8` | `14A3C8` | 8/8 | 4 | — | Violen, contact order and the first accepted buster hit |
| X2 | [`29:A66B`](../native-code/x2/x2-shared-29a3be.md) | `29:A66B` | `14A66B` | 8/8 | 1 | — | Violen, contact order and the first accepted buster hit |
| X2 | [`29:A75A`](../native-code/x2/x2-shared-29a75a.md) | `29:A75A` | `14A75A` | 8/8 | 2 | — | Violen, sixty-visit freeze and roaming Hunter retirement |
| X2 | [`29:A77F`](../native-code/x2/x2-shared-29a75a.md) | `29:A77F` | `14A77F` | 8/8 | 2 | — | Violen, sixty-visit freeze and roaming Hunter retirement |
| X2 | [`29:A7E7`](../native-code/x2/x2-shared-29a75a.md) | `29:A7E7` | `14A7E7` | 8/8 | 1 | — | Violen, sixty-visit freeze and roaming Hunter retirement |
| X2 | [`29:A7F9`](../native-code/x2/x2-shared-29a75a.md) | `29:A7F9` | `14A7F9` | 8/8 | 1 | — | Violen, sixty-visit freeze and roaming Hunter retirement |
| X2 | [`29:A801`](../native-code/x2/x2-shared-29a75a.md) | `29:A801` | `14A801` | 8/8 | 1 | — | Violen, sixty-visit freeze and roaming Hunter retirement |
| X2 | [`29:AE0A`](../native-code/x2/x2-shared-29a75a.md) | `29:AE0A` | `14AE0A` | 8/8 | 2 | — | Violen, sixty-visit freeze and roaming Hunter retirement |
| X2 | [`29:A86F`](../native-code/x2/x2-shared-29a86f.md) | `29:A86F` | `14A86F` | 8/8 | 1 | — | Violen, player ground gate and fortress clear after common victory |
| X2 | [`29:A83E`](../native-code/x2/x2-shared-29a86f.md) | `29:A83E` | `14A83E` | 8/8 | 1 | — | Violen, player ground gate and fortress clear after common victory |

## Frost effect and the jump edge during a second ground shot

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`02:F36F`](../native-code/x3/x3-shared-02f36f.md) | `02:F36F` | `01736F` | 8/8 | 2 | — | Detached Frost Shield trail, following the slot through the terminal marker |
| X3 | [`02:F387`](../native-code/x3/x3-shared-02f36f.md) | `02:F387` | `017387` | 8/8 | 2 | — | Detached Frost Shield trail, following the slot through the terminal marker |
| X3 | [`04:94A9`](../native-code/x3/x3-shared-0494a9.md) | `04:94A9` | `0214A9` | 8/8 | 2 | — | Second ground arm shot, Jump priority and support-loss handoff |
| X3 | [`04:94B5`](../native-code/x3/x3-shared-0494a9.md) | `04:94B5` | `0214B5` | 8/8 | 1 | — | Second ground arm shot, Jump priority and support-loss handoff |

## Violen weapon launch, chain, floor and wall transitions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`29:A4AC`](../native-code/x2/x2-shared-29a4ac.md) | `29:A4AC` | `14A4AC` | 8/8 | 1 | — | Violen, drop after a jump and the delayed landing cue |
| X2 | [`29:A4B7`](../native-code/x2/x2-shared-29a4ac.md) | `29:A4B7` | `14A4B7` | 8/8 | 1 | — | Violen, drop after a jump and the delayed landing cue |
| X2 | [`29:A4BF`](../native-code/x2/x2-shared-29a4ac.md) | `29:A4BF` | `14A4BF` | 8/8 | 1 | — | Violen, drop after a jump and the delayed landing cue |
| X2 | [`29:A4D4`](../native-code/x2/x2-shared-29a4ac.md) | `29:A4D4` | `14A4D4` | 8/8 | 1 | — | Violen, drop after a jump and the delayed landing cue |
| X2 | [`29:A4E6`](../native-code/x2/x2-shared-29a4ac.md) | `29:A4E6` | `14A4E6` | 8/8 | 1 | — | Violen, drop after a jump and the delayed landing cue |
| X2 | [`29:A587`](../native-code/x2/x2-shared-29a587.md) | `29:A587` | `14A587` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A594`](../native-code/x2/x2-shared-29a587.md) | `29:A594` | `14A594` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A5AB`](../native-code/x2/x2-shared-29a587.md) | `29:A5AB` | `14A5AB` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A5C1`](../native-code/x2/x2-shared-29a587.md) | `29:A5C1` | `14A5C1` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A5EA`](../native-code/x2/x2-shared-29a587.md) | `29:A5EA` | `14A5EA` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A5F7`](../native-code/x2/x2-shared-29a587.md) | `29:A5F7` | `14A5F7` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A604`](../native-code/x2/x2-shared-29a587.md) | `29:A604` | `14A604` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A61F`](../native-code/x2/x2-shared-29a587.md) | `29:A61F` | `14A61F` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A635`](../native-code/x2/x2-shared-29a587.md) | `29:A635` | `14A635` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A65E`](../native-code/x2/x2-shared-29a587.md) | `29:A65E` | `14A65E` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:AC2C`](../native-code/x2/x2-shared-29a587.md) | `29:AC2C` | `14AC2C` | 8/8 | 1 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:ACF4`](../native-code/x2/x2-shared-29a587.md) | `29:ACF4` | `14ACF4` | 8/8 | 3 | — | Violen, three round trips before calling the weapon back |
| X2 | [`29:A923`](../native-code/x2/x2-shared-29a923.md) | `29:A923` | `14A923` | 8/8 | 2 | — | Violen, linear throw velocity, floor reflection and side impact |
| X2 | [`29:A904`](../native-code/x2/x2-shared-29a923.md) | `29:A904` | `14A904` | 8/8 | 2 | — | Violen, linear throw velocity, floor reflection and side impact |
| X2 | [`29:A90F`](../native-code/x2/x2-shared-29a923.md) | `29:A90F` | `14A90F` | 8/8 | 2 | — | Violen, linear throw velocity, floor reflection and side impact |
| X2 | [`29:A93F`](../native-code/x2/x2-shared-29a923.md) | `29:A93F` | `14A93F` | 8/8 | 2 | — | Violen, linear throw velocity, floor reflection and side impact |
| X2 | [`29:A948`](../native-code/x2/x2-shared-29a923.md) | `29:A948` | `14A948` | 8/8 | 1 | — | Violen, linear throw velocity, floor reflection and side impact |
| X2 | [`29:A986`](../native-code/x2/x2-shared-29a923.md) | `29:A986` | `14A986` | 8/8 | 2 | — | Violen, linear throw velocity, floor reflection and side impact |
| X2 | [`29:ADCA`](../native-code/x2/x2-shared-29a923.md) | `29:ADCA` | `14ADCA` | 16/8 | 2 | — | Violen, linear throw velocity, floor reflection and side impact |
| X2 | [`29:A9DD`](../native-code/x2/x2-shared-29a9dd.md) | `29:A9DD` | `14A9DD` | 8/8 | 2 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:A9BE`](../native-code/x2/x2-shared-29a9dd.md) | `29:A9BE` | `14A9BE` | 8/8 | 1 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:A9C9`](../native-code/x2/x2-shared-29a9dd.md) | `29:A9C9` | `14A9C9` | 8/8 | 1 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:A9DF`](../native-code/x2/x2-shared-29a9dd.md) | `29:A9DF` | `14A9DF` | 8/8 | 2 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:A9F5`](../native-code/x2/x2-shared-29a9dd.md) | `29:A9F5` | `14A9F5` | 8/8 | 1 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:AA04`](../native-code/x2/x2-shared-29a9dd.md) | `29:AA04` | `14AA04` | 8/8 | 2 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:AA56`](../native-code/x2/x2-shared-29a9dd.md) | `29:AA56` | `14AA56` | 8/8 | 2 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:ADE5`](../native-code/x2/x2-shared-29a9dd.md) | `29:ADE5` | `14ADE5` | 8/8 | 2 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:AE00`](../native-code/x2/x2-shared-29a9dd.md) | `29:AE00` | `14AE00` | 8/8 | 2 | — | Violen, arc sectors, reverse rate and contact priority |
| X2 | [`29:A9A0`](../native-code/x2/x2-shared-29a9a0.md) | `29:A9A0` | `14A9A0` | 8/8 | 2 | — | Violen, one velocity solve and a distance check before each return step |
| X2 | [`29:AD74`](../native-code/x2/x2-shared-29a9a0.md) | `29:AD74` | `14AD74` | 8/8 | 2 | — | Violen, one velocity solve and a distance check before each return step |
| X2 | [`29:AD92`](../native-code/x2/x2-shared-29a9a0.md) | `29:AD92` | `14AD92` | 8/8 | 2 | — | Violen, one velocity solve and a distance check before each return step |
| X2 | [`29:ADA8`](../native-code/x2/x2-shared-29a9a0.md) | `29:ADA8` | `14ADA8` | 8/8 | 2 | — | Violen, one velocity solve and a distance check before each return step |
| X2 | [`29:AD11`](../native-code/x2/x2-shared-29ad11.md) | `29:AD11` | `14AD11` | 8/8 | 4 | — | Violen, five impact particles and the deferred random draws |
| X2 | [`29:AA97`](../native-code/x2/x2-shared-29aa97.md) | `29:AA97` | `14AA97` | 8/8 | 1 | — | Violen, detached victory weapon on alternating display visits |

## Gravity Well attachment and enemy response tables

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`02:DB76`](../native-code/x3/x3-shared-02db76.md) | `02:DB76` | `015B76` | 8/8 | 7 | — | Gravity Well pull, capture window and four signed speed bands |
| X3 | [`02:DC4D`](../native-code/x3/x3-shared-02dc4d.md) | `02:DC4D` | `015C4D` | 8/8 | 3 | — | Gravity Well fragment requests, RNG order and velocity assignment |
| X3 | [`02:DC83`](../native-code/x3/x3-shared-02dc83.md) | `02:DC83` | `015C83` | 8/8 | 4 | — | Gravity Well shake, charged lift and Wall Cancer handoff |
| X3 | [`02:DD20`](../native-code/x3/x3-shared-02dc83.md) | `02:DD20` | `015D20` | 8/8 | 4 | — | Gravity Well shake, charged lift and Wall Cancer handoff |
| X3 | [`07:AD11`](../native-code/x3/x3-shared-02dc83.md) | `07:AD11` | `03AD11` | 8/8 | 3 | — | Gravity Well shake, charged lift and Wall Cancer handoff |
| X3 | [`02:DD5C`](../native-code/x3/x3-shared-02db76.md) | `02:DD5C` | `015D5C` | 16/16 | 5 | — | Gravity Well pull, capture window and four signed speed bands |
| X3 | [`02:DD7D`](../native-code/x3/x3-shared-02db76.md) | `02:DD7D` | `015D7D` | 16/16 | 5 | — | Gravity Well pull, capture window and four signed speed bands |
| X3 | [`07:AD28`](../native-code/x3/x3-shared-02dc83.md) | `07:AD28` | `03AD28` | 8/8 | 1 | — | Gravity Well shake, charged lift and Wall Cancer handoff |

## Highway traffic reservation and debris on a second camera crossing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:D293`](../native-code/x1/x1-pool-f3cf-21.md) | `80:D293` | `005293` | 8/8 | 1 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`80:D35B`](../native-code/x1/x1-pool-f3cf-21.md) | `80:D35B` | `00535B` | 8/8 | 1 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`80:D380`](../native-code/x1/x1-pool-f3cf-21.md) | `80:D380` | `005380` | 8/8 | 1 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`80:F4F0`](../native-code/x1/x1-pool-f3cf-21.md) | `80:F4F0` | `0074F0` | 8/8 | 5 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`82:F54D`](../native-code/x1/x1-pool-f3cf-21.md) | `82:F54D` | `01754D` | 8/8 | 5 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`82:F560`](../native-code/x1/x1-pool-f3cf-21.md) | `82:F560` | `017560` | 8/8 | 4 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`82:F5A2`](../native-code/x1/x1-pool-f3cf-21.md) | `82:F5A2` | `0175A2` | 8/8 | 4 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`82:F5C1`](../native-code/x1/x1-pool-f3cf-21.md) | `82:F5C1` | `0175C1` | 8/8 | 3 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`80:F484`](../native-code/x1/x1-pool-f3cf-21.md) | `80:F484` | `007484` | 8/8 | 1 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`81:EFF1`](../native-code/x1/x1-pool-f3cf-21.md) | `81:EFF1` | `00EFF1` | 8/8 | 1 | — | Highway traffic admission, speed and exhaust order |
| X1 | [`80:F4FA`](../native-code/x1/x1-pool-f3cf-23.md) | `80:F4FA` | `0074FA` | 8/8 | 2 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`82:F637`](../native-code/x1/x1-pool-f3cf-23.md) | `82:F637` | `017637` | 8/8 | 2 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`82:F66C`](../native-code/x1/x1-pool-f3cf-23.md) | `82:F66C` | `01766C` | 8/8 | 2 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`82:F685`](../native-code/x1/x1-pool-f3cf-23.md) | `82:F685` | `017685` | 8/8 | 2 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`82:E783`](../native-code/x1/x1-pool-f3cf-23.md) | `82:E783` | `016783` | 8/8 | 1 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`82:EA55`](../native-code/x1/x1-pool-f3cf-23.md) | `82:EA55` | `016A55` | 8/8 | 3 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`82:EA82`](../native-code/x1/x1-pool-f3cf-23.md) | `82:EA82` | `016A82` | 8/16 | 3 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`82:EA9B`](../native-code/x1/x1-pool-f3cf-23.md) | `82:EA9B` | `016A9B` | 8/16 | 3 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`83:C1C9`](../native-code/x1/x1-pool-f3cf-23.md) | `83:C1C9` | `01C1C9` | 8/8 | 3 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`83:C316`](../native-code/x1/x1-pool-f3cf-23.md) | `83:C316` | `01C316` | 8/8 | 4 | — | Small-effect $23 debris from highway collapses and Mole Borer |
| X1 | [`83:C326`](../native-code/x1/x1-pool-f3cf-23.md) | `83:C326` | `01C326` | 8/16 | 4 | — | Small-effect $23 debris from highway collapses and Mole Borer |

## Attract checkpoint preparation and the first input after READY

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:8C65`](../native-code/x3/x3-shared-008c65.md) | `00:8C65` | `000C65` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C27`](../native-code/x3/x3-shared-008c65.md) | `00:8C27` | `000C27` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C2F`](../native-code/x3/x3-shared-008c65.md) | `00:8C2F` | `000C2F` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C35`](../native-code/x3/x3-shared-008c65.md) | `00:8C35` | `000C35` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C70`](../native-code/x3/x3-shared-008c65.md) | `00:8C70` | `000C70` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C73`](../native-code/x3/x3-shared-008c65.md) | `00:8C73` | `000C73` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C8B`](../native-code/x3/x3-shared-008c65.md) | `00:8C8B` | `000C8B` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C98`](../native-code/x3/x3-shared-008c65.md) | `00:8C98` | `000C98` | 16/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C9A`](../native-code/x3/x3-shared-008c65.md) | `00:8C9A` | `000C9A` | 16/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8C9E`](../native-code/x3/x3-shared-008c65.md) | `00:8C9E` | `000C9E` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CA1`](../native-code/x3/x3-shared-008c65.md) | `00:8CA1` | `000CA1` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CB0`](../native-code/x3/x3-shared-008c65.md) | `00:8CB0` | `000CB0` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CBC`](../native-code/x3/x3-shared-008c65.md) | `00:8CBC` | `000CBC` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CC7`](../native-code/x3/x3-shared-008c65.md) | `00:8CC7` | `000CC7` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CCF`](../native-code/x3/x3-shared-008c65.md) | `00:8CCF` | `000CCF` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CDC`](../native-code/x3/x3-shared-008c65.md) | `00:8CDC` | `000CDC` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CE1`](../native-code/x3/x3-shared-008c65.md) | `00:8CE1` | `000CE1` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CF2`](../native-code/x3/x3-shared-008c65.md) | `00:8CF2` | `000CF2` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8CF7`](../native-code/x3/x3-shared-008c65.md) | `00:8CF7` | `000CF7` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8D1E`](../native-code/x3/x3-shared-008c65.md) | `00:8D1E` | `000D1E` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8D2B`](../native-code/x3/x3-shared-008c65.md) | `00:8D2B` | `000D2B` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8D31`](../native-code/x3/x3-shared-008c65.md) | `00:8D31` | `000D31` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8D33`](../native-code/x3/x3-shared-008c65.md) | `00:8D33` | `000D33` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:8D39`](../native-code/x3/x3-shared-008c65.md) | `00:8D39` | `000D39` | 8/8 | 1 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:A2CD`](../native-code/x3/x3-shared-008c65.md) | `00:A2CD` | `0022CD` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:A2D3`](../native-code/x3/x3-shared-008c65.md) | `00:A2D3` | `0022D3` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:A2D9`](../native-code/x3/x3-shared-008c65.md) | `00:A2D9` | `0022D9` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |
| X3 | [`00:A2DB`](../native-code/x3/x3-shared-008c65.md) | `00:A2DB` | `0022DB` | 8/8 | 2 | — | Attract checkpoint preparation, vertical preload and READY handoff |

## Capsule requests, portrait handoff and the wait for the font transfer

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`29:B41F`](../native-code/x2/x2-shared-29b41f.md) | `29:B41F` | `14B41F` | 8/8 | 4 | — | Capsule hologram, three visible visits and one hidden transfer path |
| X2 | [`29:B427`](../native-code/x2/x2-shared-29b41f.md) | `29:B427` | `14B427` | 8/8 | 4 | — | Capsule hologram, three visible visits and one hidden transfer path |
| X2 | [`29:B447`](../native-code/x2/x2-shared-29b41f.md) | `29:B447` | `14B447` | 8/8 | 4 | — | Capsule hologram, three visible visits and one hidden transfer path |
| X2 | [`29:B454`](../native-code/x2/x2-shared-29b41f.md) | `29:B454` | `14B454` | 8/8 | 4 | — | Capsule hologram, three visible visits and one hidden transfer path |
| X2 | [`29:B4BE`](../native-code/x2/x2-shared-29b4be.md) | `29:B4BE` | `14B4BE` | 8/8 | 3 | — | Capsule hologram, mouth transition and idle text-slot latch |
| X2 | [`29:B4CE`](../native-code/x2/x2-shared-29b4be.md) | `29:B4CE` | `14B4CE` | 8/8 | 3 | — | Capsule hologram, mouth transition and idle text-slot latch |
| X2 | [`29:B4D4`](../native-code/x2/x2-shared-29b4be.md) | `29:B4D4` | `14B4D4` | 8/8 | 3 | — | Capsule hologram, mouth transition and idle text-slot latch |
| X2 | [`29:B4D8`](../native-code/x2/x2-shared-29b4be.md) | `29:B4D8` | `14B4D8` | 8/8 | 4 | — | Capsule hologram, mouth transition and idle text-slot latch |

## Parasitic Bomb search, anchor lifetime and two-surface weapon priority

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:9835`](../native-code/x3/x3-shared-019835.md) | `01:9835` | `009835` | 8/8 | 4 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:9846`](../native-code/x3/x3-shared-019835.md) | `01:9846` | `009846` | 16/16 | 3 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:9875`](../native-code/x3/x3-shared-019835.md) | `01:9875` | `009875` | 16/16 | 2 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:987D`](../native-code/x3/x3-shared-019835.md) | `01:987D` | `00987D` | 8/8 | 3 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:9883`](../native-code/x3/x3-shared-019835.md) | `01:9883` | `009883` | 8/8 | 3 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:98B5`](../native-code/x3/x3-shared-019835.md) | `01:98B5` | `0098B5` | 8/8 | 4 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:9927`](../native-code/x3/x3-shared-019835.md) | `01:9927` | `009927` | 16/16 | 6 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:993D`](../native-code/x3/x3-shared-019835.md) | `01:993D` | `00993D` | 16/16 | 6 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:9977`](../native-code/x3/x3-shared-019835.md) | `01:9977` | `009977` | 8/16 | 6 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:9986`](../native-code/x3/x3-shared-019835.md) | `01:9986` | `009986` | 16/16 | 6 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:998C`](../native-code/x3/x3-shared-019835.md) | `01:998C` | `00998C` | 16/16 | 4 | — | Parasitic Bomb carrier search, target order and steering |
| X3 | [`01:98FE`](../native-code/x3/x3-shared-0198fe.md) | `01:98FE` | `0098FE` | 8/16 | 2 | — | Parasitic Bomb rolling carrier gravity and collision precedence |
| X3 | [`01:9910`](../native-code/x3/x3-shared-0198fe.md) | `01:9910` | `009910` | 8/16 | 2 | — | Parasitic Bomb rolling carrier gravity and collision precedence |
| X3 | [`01:9918`](../native-code/x3/x3-shared-0198fe.md) | `01:9918` | `009918` | 8/16 | 2 | — | Parasitic Bomb rolling carrier gravity and collision precedence |

## Fortress encounter admission, grabs and defeat threshold

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`29:BAD6`](../native-code/x2/x2-shared-29bad6.md) | `29:BAD6` | `14BAD6` | 8/8 | 4 | — | Zero replacement, exact camera gate and 32-step boss meter |
| X2 | [`29:BB08`](../native-code/x2/x2-shared-29bad6.md) | `29:BB08` | `14BB08` | 8/8 | 4 | — | Zero replacement, exact camera gate and 32-step boss meter |
| X2 | [`29:BC7C`](../native-code/x2/x2-shared-29bad6.md) | `29:BC7C` | `14BC7C` | 8/8 | 2 | — | Zero replacement, exact camera gate and 32-step boss meter |
| X2 | [`29:BCB2`](../native-code/x2/x2-shared-29bad6.md) | `29:BCB2` | `14BCB2` | 8/8 | 1 | — | Zero replacement, exact camera gate and 32-step boss meter |
| X2 | [`29:BCF7`](../native-code/x2/x2-shared-29bcf7.md) | `29:BCF7` | `14BCF7` | 8/8 | 2 | — | Zero combat, reflection priority and one-HP exit |
| X2 | [`29:BD46`](../native-code/x2/x2-shared-29bcf7.md) | `29:BD46` | `14BD46` | 8/8 | 1 | — | Zero combat, reflection priority and one-HP exit |
| X2 | [`29:BD4A`](../native-code/x2/x2-shared-29bcf7.md) | `29:BD4A` | `14BD4A` | 8/8 | 2 | — | Zero combat, reflection priority and one-HP exit |
| X2 | [`29:BD52`](../native-code/x2/x2-shared-29bcf7.md) | `29:BD52` | `14BD52` | 8/8 | 1 | — | Zero combat, reflection priority and one-HP exit |
| X2 | [`29:C59F`](../native-code/x2/x2-shared-29bcf7.md) | `29:C59F` | `14C59F` | 8/8 | 3 | — | Zero combat, reflection priority and one-HP exit |
| X2 | [`29:BD94`](../native-code/x2/x2-shared-29bd94.md) | `29:BD94` | `14BD94` | 8/8 | 2 | — | Zero idle decision, global alignment and byte-sized horizontal thresholds |
| X2 | [`29:BDA8`](../native-code/x2/x2-shared-29bd94.md) | `29:BDA8` | `14BDA8` | 8/8 | 2 | — | Zero idle decision, global alignment and byte-sized horizontal thresholds |
| X2 | [`29:C620`](../native-code/x2/x2-shared-29bd94.md) | `29:C620` | `14C620` | 8/8 | 3 | — | Zero idle decision, global alignment and byte-sized horizontal thresholds |
| X2 | [`29:BEF6`](../native-code/x2/x2-shared-29bef6.md) | `29:BEF6` | `14BEF6` | 8/8 | 2 | — | Zero dash, temporary grab profile and attachment before wall correction |
| X2 | [`29:BF3E`](../native-code/x2/x2-shared-29bef6.md) | `29:BF3E` | `14BF3E` | 8/8 | 2 | — | Zero dash, temporary grab profile and attachment before wall correction |
| X2 | [`29:C571`](../native-code/x2/x2-shared-29bef6.md) | `29:C571` | `14C571` | 8/8 | 1 | — | Zero dash, temporary grab profile and attachment before wall correction |
| X2 | [`29:BFB9`](../native-code/x2/x2-shared-29bfb9.md) | `29:BFB9` | `14BFB9` | 8/8 | 1 | — | Zero high-target approach and one-time fortress map change |
| X2 | [`29:C00A`](../native-code/x2/x2-shared-29bfb9.md) | `29:C00A` | `14C00A` | 8/8 | 1 | — | Zero high-target approach and one-time fortress map change |

## Tornado Fang attachment, release and adjacent weapon states

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:A08F`](../native-code/x3/x3-shared-01a08f.md) | `01:A08F` | `00A08F` | 8/8 | 3 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A0A9`](../native-code/x3/x3-shared-01a08f.md) | `01:A0A9` | `00A0A9` | 16/8 | 3 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A100`](../native-code/x3/x3-shared-01a08f.md) | `01:A100` | `00A100` | 8/8 | 2 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A109`](../native-code/x3/x3-shared-01a08f.md) | `01:A109` | `00A109` | 8/8 | 2 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A11E`](../native-code/x3/x3-shared-01a08f.md) | `01:A11E` | `00A11E` | 16/8 | 2 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A127`](../native-code/x3/x3-shared-01a08f.md) | `01:A127` | `00A127` | 16/8 | 2 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A13D`](../native-code/x3/x3-shared-01a08f.md) | `01:A13D` | `00A13D` | 16/8 | 2 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A148`](../native-code/x3/x3-shared-01a08f.md) | `01:A148` | `00A148` | 8/8 | 2 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A150`](../native-code/x3/x3-shared-01a08f.md) | `01:A150` | `00A150` | 8/8 | 1 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A17C`](../native-code/x3/x3-shared-01a08f.md) | `01:A17C` | `00A17C` | 8/8 | 1 | — | Spinning Blade pair, reversal and final movement |
| X3 | [`01:A683`](../native-code/x3/x3-shared-01a6c6.md) | `01:A683` | `00A683` | 8/8 | 2 | — | Frost Shield muzzle material, windup and upload gate |
| X3 | [`01:A6C6`](../native-code/x3/x3-shared-01a6c6.md) | `01:A6C6` | `00A6C6` | 8/8 | 2 | — | Frost Shield muzzle material, windup and upload gate |
| X3 | [`01:A6F2`](../native-code/x3/x3-shared-01a6c6.md) | `01:A6F2` | `00A6F2` | 8/8 | 2 | — | Frost Shield muzzle material, windup and upload gate |
| X3 | [`01:BEFE`](../native-code/x3/x3-shared-01befe.md) | `01:BEFE` | `00BEFE` | 8/8 | 4 | — | Charged Tornado Fang graphics clock, reflection and slot release |
| X3 | [`01:BF1B`](../native-code/x3/x3-shared-01befe.md) | `01:BF1B` | `00BF1B` | 8/8 | 3 | — | Charged Tornado Fang graphics clock, reflection and slot release |
| X3 | [`01:BF3B`](../native-code/x3/x3-shared-01befe.md) | `01:BF3B` | `00BF3B` | 8/8 | 3 | — | Charged Tornado Fang graphics clock, reflection and slot release |
| X3 | [`01:BF46`](../native-code/x3/x3-shared-01befe.md) | `01:BF46` | `00BF46` | 8/8 | 3 | — | Charged Tornado Fang graphics clock, reflection and slot release |
| X3 | [`01:BF52`](../native-code/x3/x3-shared-01befe.md) | `01:BF52` | `00BF52` | 8/8 | 2 | — | Charged Tornado Fang graphics clock, reflection and slot release |

## Zero reunion, item fork, fatal hit and the player receiver

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:B634`](../native-code/x2/x2-shared-08b634.md) | `08:B634` | `043634` | 8/8 | 4 | — | Zero scene, player movement command and the same-visit release test |
| X2 | [`08:B699`](../native-code/x2/x2-shared-08b634.md) | `08:B699` | `043699` | 8/8 | 3 | — | Zero scene, player movement command and the same-visit release test |
| X2 | [`29:C10B`](../native-code/x2/x2-shared-29c10b.md) | `29:C10B` | `14C10B` | 8/8 | 2 | — | Complete parts, three scene effects and a bounded eight-fragment burst |
| X2 | [`29:C12D`](../native-code/x2/x2-shared-29c10b.md) | `29:C12D` | `14C12D` | 8/8 | 2 | — | Complete parts, three scene effects and a bounded eight-fragment burst |
| X2 | [`29:C14B`](../native-code/x2/x2-shared-29c10b.md) | `29:C14B` | `14C14B` | 8/8 | 2 | — | Complete parts, three scene effects and a bounded eight-fragment burst |
| X2 | [`29:C174`](../native-code/x2/x2-shared-29c10b.md) | `29:C174` | `14C174` | 8/8 | 2 | — | Complete parts, three scene effects and a bounded eight-fragment burst |
| X2 | [`29:C19D`](../native-code/x2/x2-shared-29c10b.md) | `29:C19D` | `14C19D` | 8/8 | 2 | — | Complete parts, three scene effects and a bounded eight-fragment burst |
| X2 | [`29:C1F6`](../native-code/x2/x2-shared-29c10b.md) | `29:C1F6` | `14C1F6` | 8/8 | 2 | — | Complete parts, three scene effects and a bounded eight-fragment burst |
| X2 | [`29:C217`](../native-code/x2/x2-shared-29c10b.md) | `29:C217` | `14C217` | 8/8 | 2 | — | Complete parts, three scene effects and a bounded eight-fragment burst |
| X2 | [`29:C224`](../native-code/x2/x2-shared-29c224.md) | `29:C224` | `14C224` | 8/8 | 1 | — | Zero reunion, two windows and entry to the shared exit |
| X2 | [`29:C248`](../native-code/x2/x2-shared-29c224.md) | `29:C248` | `14C248` | 8/8 | 1 | — | Zero reunion, two windows and entry to the shared exit |
| X2 | [`29:C2C0`](../native-code/x2/x2-shared-29c224.md) | `29:C2C0` | `14C2C0` | 8/8 | 1 | — | Zero reunion, two windows and entry to the shared exit |
| X2 | [`29:C2E4`](../native-code/x2/x2-shared-29c2e4.md) | `29:C2E4` | `14C2E4` | 8/8 | 2 | — | Zero, six shared actions from approach through release |
| X2 | [`29:C30C`](../native-code/x2/x2-shared-29c2e4.md) | `29:C30C` | `14C30C` | 8/8 | 2 | — | Zero, six shared actions from approach through release |
| X2 | [`29:C325`](../native-code/x2/x2-shared-29c2e4.md) | `29:C325` | `14C325` | 8/8 | 3 | — | Zero, six shared actions from approach through release |
| X2 | [`29:C35C`](../native-code/x2/x2-shared-29c2e4.md) | `29:C35C` | `14C35C` | 8/8 | 3 | — | Zero, six shared actions from approach through release |
| X2 | [`29:C37B`](../native-code/x2/x2-shared-29c2e4.md) | `29:C37B` | `14C37B` | 8/8 | 3 | — | Zero, six shared actions from approach through release |
| X2 | [`29:C3A4`](../native-code/x2/x2-shared-29c2e4.md) | `29:C3A4` | `14C3A4` | 8/8 | 2 | — | Zero, six shared actions from approach through release |
| X2 | [`29:C3C8`](../native-code/x2/x2-shared-29c2e4.md) | `29:C3C8` | `14C3C8` | 8/8 | 2 | — | Zero, six shared actions from approach through release |
| X2 | [`29:C447`](../native-code/x2/x2-shared-29c447.md) | `29:C447` | `14C447` | 8/8 | 2 | — | Zero, post-combat player rendezvous and approach reversal |
| X2 | [`29:C48E`](../native-code/x2/x2-shared-29c447.md) | `29:C48E` | `14C48E` | 8/8 | 1 | — | Zero, post-combat player rendezvous and approach reversal |
| X2 | [`29:C4F5`](../native-code/x2/x2-shared-29c447.md) | `29:C4F5` | `14C4F5` | 8/8 | 1 | — | Zero, post-combat player rendezvous and approach reversal |
| X2 | [`29:C546`](../native-code/x2/x2-shared-29c447.md) | `29:C546` | `14C546` | 8/8 | 1 | — | Zero, post-combat player rendezvous and approach reversal |

## Opening selector, worker wait, IRQ consumption and return to attract playback

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:8913`](../native-code/x3/x3-shared-008913.md) | `00:8913` | `000913` | 8/8 | 2 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:8915`](../native-code/x3/x3-shared-008913.md) | `00:8915` | `000915` | 8/8 | 2 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:891E`](../native-code/x3/x3-shared-008913.md) | `00:891E` | `00091E` | 8/8 | 2 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:8928`](../native-code/x3/x3-shared-008913.md) | `00:8928` | `000928` | 8/8 | 2 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:8935`](../native-code/x3/x3-shared-008913.md) | `00:8935` | `000935` | 8/8 | 2 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:893F`](../native-code/x3/x3-shared-008913.md) | `00:893F` | `00093F` | 8/8 | 1 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:8944`](../native-code/x3/x3-shared-008913.md) | `00:8944` | `000944` | 8/8 | 1 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:894B`](../native-code/x3/x3-shared-008913.md) | `00:894B` | `00094B` | 8/8 | 1 | — | Opening selector, stage $11 and return from the bank-seven task |
| X3 | [`00:8961`](../native-code/x3/x3-shared-008913.md) | `00:8961` | `000961` | 8/8 | 1 | — | Opening selector, stage $11 and return from the bank-seven task |

## Anglerge's four-visit effect requests and three motion routes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`82:B630`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:B630` | `013630` | 8/8 | 4 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:B63B`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:B63B` | `01363B` | 8/16 | 4 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F18B`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F18B` | `01718B` | 8/8 | 4 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F196`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F196` | `017196` | 8/8 | 4 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F1C6`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F1C6` | `0171C6` | 8/8 | 4 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F1D0`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F1D0` | `0171D0` | 8/8 | 4 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F1DB`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F1DB` | `0171DB` | 8/8 | 2 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F1E6`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F1E6` | `0171E6` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F1F9`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F1F9` | `0171F9` | 8/16 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F213`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F213` | `017213` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F236`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F236` | `017236` | 8/8 | 4 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F246`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F246` | `017246` | 8/8 | 2 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F272`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F272` | `017272` | 8/8 | 2 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F28F`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F28F` | `01728F` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F2BD`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F2BD` | `0172BD` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F2D8`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F2D8` | `0172D8` | 8/8 | 3 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F2DC`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F2DC` | `0172DC` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F30E`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F30E` | `01730E` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F340`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F340` | `017340` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |

## Anglerge body decisions, two-channel window and same-pass pellet hits

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`82:AE11`](../native-code/x1/x1-actor-21.md) | `82:AE11` | `012E11` | 8/8 | 11 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AE1C`](../native-code/x1/x1-actor-21.md) | `82:AE1C` | `012E1C` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AE29`](../native-code/x1/x1-actor-21.md) | `82:AE29` | `012E29` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AE7A`](../native-code/x1/x1-actor-21.md) | `82:AE7A` | `012E7A` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AEC4`](../native-code/x1/x1-actor-21.md) | `82:AEC4` | `012EC4` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AEDE`](../native-code/x1/x1-actor-21.md) | `82:AEDE` | `012EDE` | 16/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AF3B`](../native-code/x1/x1-actor-21.md) | `82:AF3B` | `012F3B` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AF54`](../native-code/x1/x1-actor-21.md) | `82:AF54` | `012F54` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AF8B`](../native-code/x1/x1-actor-21.md) | `82:AF8B` | `012F8B` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AF91`](../native-code/x1/x1-actor-21.md) | `82:AF91` | `012F91` | 8/8 | 11 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AFBC`](../native-code/x1/x1-actor-21.md) | `82:AFBC` | `012FBC` | 8/8 | 3 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AFDE`](../native-code/x1/x1-actor-21.md) | `82:AFDE` | `012FDE` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AFE7`](../native-code/x1/x1-actor-21.md) | `82:AFE7` | `012FE7` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AFFB`](../native-code/x1/x1-actor-21.md) | `82:AFFB` | `012FFB` | 8/8 | 11 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B006`](../native-code/x1/x1-actor-21.md) | `82:B006` | `013006` | 8/8 | 11 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B00D`](../native-code/x1/x1-actor-21.md) | `82:B00D` | `01300D` | 8/8 | 11 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B061`](../native-code/x1/x1-actor-21.md) | `82:B061` | `013061` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B071`](../native-code/x1/x1-actor-21.md) | `82:B071` | `013071` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B07B`](../native-code/x1/x1-actor-21.md) | `82:B07B` | `01307B` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B0B5`](../native-code/x1/x1-actor-21.md) | `82:B0B5` | `0130B5` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B0E3`](../native-code/x1/x1-actor-21.md) | `82:B0E3` | `0130E3` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B101`](../native-code/x1/x1-actor-21.md) | `82:B101` | `013101` | 8/16 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B13B`](../native-code/x1/x1-actor-21.md) | `82:B13B` | `01313B` | 8/8 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B146`](../native-code/x1/x1-actor-21.md) | `82:B146` | `013146` | 8/8 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B178`](../native-code/x1/x1-actor-21.md) | `82:B178` | `013178` | 16/16 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B1B4`](../native-code/x1/x1-actor-21.md) | `82:B1B4` | `0131B4` | 8/8 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B1F5`](../native-code/x1/x1-actor-21.md) | `82:B1F5` | `0131F5` | 8/8 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B224`](../native-code/x1/x1-actor-21.md) | `82:B224` | `013224` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B239`](../native-code/x1/x1-actor-21.md) | `82:B239` | `013239` | 16/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B254`](../native-code/x1/x1-actor-21.md) | `82:B254` | `013254` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B28C`](../native-code/x1/x1-actor-21.md) | `82:B28C` | `01328C` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B2A9`](../native-code/x1/x1-actor-21.md) | `82:B2A9` | `0132A9` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B2C0`](../native-code/x1/x1-actor-21.md) | `82:B2C0` | `0132C0` | 16/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B2D4`](../native-code/x1/x1-actor-21.md) | `82:B2D4` | `0132D4` | 16/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B2EF`](../native-code/x1/x1-actor-21.md) | `82:B2EF` | `0132EF` | 16/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B307`](../native-code/x1/x1-actor-21.md) | `82:B307` | `013307` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B310`](../native-code/x1/x1-actor-21.md) | `82:B310` | `013310` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B31A`](../native-code/x1/x1-actor-21.md) | `82:B31A` | `01331A` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B338`](../native-code/x1/x1-actor-21.md) | `82:B338` | `013338` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B342`](../native-code/x1/x1-actor-21.md) | `82:B342` | `013342` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B35C`](../native-code/x1/x1-actor-21.md) | `82:B35C` | `01335C` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B39A`](../native-code/x1/x1-actor-21.md) | `82:B39A` | `01339A` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B3E3`](../native-code/x1/x1-actor-21.md) | `82:B3E3` | `0133E3` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B40D`](../native-code/x1/x1-actor-21.md) | `82:B40D` | `01340D` | 16/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B419`](../native-code/x1/x1-actor-21.md) | `82:B419` | `013419` | 8/8 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B49B`](../native-code/x1/x1-actor-21.md) | `82:B49B` | `01349B` | 16/16 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B4F6`](../native-code/x1/x1-actor-21.md) | `82:B4F6` | `0134F6` | 16/16 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B51B`](../native-code/x1/x1-actor-21.md) | `82:B51B` | `01351B` | 8/8 | 6 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B51C`](../native-code/x1/x1-actor-21.md) | `82:B51C` | `01351C` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B588`](../native-code/x1/x1-actor-21.md) | `82:B588` | `013588` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B58B`](../native-code/x1/x1-actor-21.md) | `82:B58B` | `01358B` | 16/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B5B6`](../native-code/x1/x1-actor-21.md) | `82:B5B6` | `0135B6` | 16/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B5E1`](../native-code/x1/x1-actor-21.md) | `82:B5E1` | `0135E1` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B626`](../native-code/x1/x1-actor-21.md) | `82:B626` | `013626` | 16/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B62B`](../native-code/x1/x1-actor-21.md) | `82:B62B` | `01362B` | 16/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B67C`](../native-code/x1/x1-actor-21.md) | `82:B67C` | `01367C` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B67D`](../native-code/x1/x1-actor-21.md) | `82:B67D` | `01367D` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B681`](../native-code/x1/x1-actor-21.md) | `82:B681` | `013681` | 8/16 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B6A5`](../native-code/x1/x1-actor-21.md) | `82:B6A5` | `0136A5` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B6BB`](../native-code/x1/x1-actor-21.md) | `82:B6BB` | `0136BB` | 8/16 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B706`](../native-code/x1/x1-actor-21.md) | `82:B706` | `013706` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B70A`](../native-code/x1/x1-actor-21.md) | `82:B70A` | `01370A` | 8/16 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B731`](../native-code/x1/x1-actor-21.md) | `82:B731` | `013731` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B735`](../native-code/x1/x1-actor-21.md) | `82:B735` | `013735` | 8/16 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B759`](../native-code/x1/x1-actor-21.md) | `82:B759` | `013759` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B771`](../native-code/x1/x1-actor-21.md) | `82:B771` | `013771` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B789`](../native-code/x1/x1-actor-21.md) | `82:B789` | `013789` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B7A1`](../native-code/x1/x1-actor-21.md) | `82:B7A1` | `0137A1` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B7A2`](../native-code/x1/x1-actor-21.md) | `82:B7A2` | `0137A2` | 8/8 | 2 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B7DB`](../native-code/x1/x1-actor-21.md) | `82:B7DB` | `0137DB` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B7F2`](../native-code/x1/x1-actor-21.md) | `82:B7F2` | `0137F2` | 8/8 | 5 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B800`](../native-code/x1/x1-actor-21.md) | `82:B800` | `013800` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B82F`](../native-code/x1/x1-actor-21.md) | `82:B82F` | `01382F` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B83A`](../native-code/x1/x1-actor-21.md) | `82:B83A` | `01383A` | 8/16 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B85F`](../native-code/x1/x1-actor-21.md) | `82:B85F` | `01385F` | 8/8 | 4 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:EABD`](../native-code/x1/x1-pool-f336-0a.md) | `82:EABD` | `016ABD` | 8/8 | 2 | — | Paired actor with parent-controlled contact and detached motion |
| X1 | [`82:EAC8`](../native-code/x1/x1-pool-f336-0a.md) | `82:EAC8` | `016AC8` | 8/8 | 2 | — | Paired actor with parent-controlled contact and detached motion |
| X1 | [`82:EAF7`](../native-code/x1/x1-pool-f336-0a.md) | `82:EAF7` | `016AF7` | 8/8 | 2 | — | Paired actor with parent-controlled contact and detached motion |
| X1 | [`82:EB10`](../native-code/x1/x1-pool-f336-0a.md) | `82:EB10` | `016B10` | 8/16 | 2 | — | Paired actor with parent-controlled contact and detached motion |
| X1 | [`82:EB35`](../native-code/x1/x1-pool-f336-0a.md) | `82:EB35` | `016B35` | 8/16 | 1 | — | Paired actor with parent-controlled contact and detached motion |
| X1 | [`82:EB41`](../native-code/x1/x1-pool-f336-0a.md) | `82:EB41` | `016B41` | 8/16 | 2 | — | Paired actor with parent-controlled contact and detached motion |
| X1 | [`82:EB66`](../native-code/x1/x1-pool-f336-0a.md) | `82:EB66` | `016B66` | 8/8 | 1 | — | Paired actor with parent-controlled contact and detached motion |
| X1 | [`82:EB73`](../native-code/x1/x1-pool-f336-0a.md) | `82:EB73` | `016B73` | 8/8 | 2 | — | Paired actor with parent-controlled contact and detached motion |

## Stage 01 parameter-zero head, timed emitters and fractional slot reuse

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`82:BEB4`](../native-code/x1/x1-event-12.md) | `82:BEB4` | `013EB4` | 8/8 | 3 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:BF85`](../native-code/x1/x1-event-12.md) | `82:BF85` | `013F85` | 8/8 | 1 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:C35C`](../native-code/x1/x1-event-12.md) | `82:C35C` | `01435C` | 8/8 | 3 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:C360`](../native-code/x1/x1-event-12.md) | `82:C360` | `014360` | 8/16 | 3 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:F4E0`](../native-code/x1/x1-event-12.md) | `82:F4E0` | `0174E0` | 8/8 | 2 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:F4EB`](../native-code/x1/x1-event-12.md) | `82:F4EB` | `0174EB` | 8/8 | 2 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:F549`](../native-code/x1/x1-event-12.md) | `82:F549` | `017549` | 8/8 | 2 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:FDC6`](../native-code/x1/x1-event-12.md) | `82:FDC6` | `017DC6` | 8/8 | 5 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:FDD1`](../native-code/x1/x1-event-12.md) | `82:FDD1` | `017DD1` | 8/8 | 5 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:FDD9`](../native-code/x1/x1-event-12.md) | `82:FDD9` | `017DD9` | 8/8 | 5 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:FDE4`](../native-code/x1/x1-event-12.md) | `82:FDE4` | `017DE4` | 8/16 | 5 | — | Actor $23 creates a timed type 2 emitter |
| X1 | [`82:FE04`](../native-code/x1/x1-event-12.md) | `82:FE04` | `017E04` | 8/16 | 5 | — | Actor $23 creates a timed type 2 emitter |

## Anglerge reversal, camera limits and retained window edges

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`82:F2F7`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F2F7` | `0172F7` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:F329`](../native-code/x1/x1-pool-f3cf-1b.md) | `82:F329` | `017329` | 8/8 | 1 | — | Pool $F3CF ID $1B, parameter-selected travel and linked oscillation |
| X1 | [`82:AF3C`](../native-code/x1/x1-actor-21.md) | `82:AF3C` | `012F3C` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:AFF2`](../native-code/x1/x1-actor-21.md) | `82:AFF2` | `012FF2` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B417`](../native-code/x1/x1-actor-21.md) | `82:B417` | `013417` | 16/16 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B418`](../native-code/x1/x1-actor-21.md) | `82:B418` | `013418` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |
| X1 | [`82:B7C1`](../native-code/x1/x1-actor-21.md) | `82:B7C1` | `0137C1` | 8/8 | 1 | — | Anglerge entrance, camera lock and attack selection |

## Hunter rotation with one scan per tick and map palette intervals

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:AC7E`](../native-code/x2/x2-hunter-rotation.md) | `2A:AC7E` | `152C7E` | 8/8 | 2 | — | Stage selection, X-Hunter rotation and room admission |
| X2 | [`2A:ABA2`](../native-code/x2/x2-hunter-rotation.md) | `2A:ABA2` | `152BA2` | 8/8 | 2 | — | Stage selection, X-Hunter rotation and room admission |
| X2 | [`2A:ABB7`](../native-code/x2/x2-hunter-rotation.md) | `2A:ABB7` | `152BB7` | 8/8 | 3 | — | Stage selection, X-Hunter rotation and room admission |
| X2 | [`2A:ABEB`](../native-code/x2/x2-hunter-rotation.md) | `2A:ABEB` | `152BEB` | 8/8 | 2 | — | Stage selection, X-Hunter rotation and room admission |
| X2 | [`2A:AC4C`](../native-code/x2/x2-hunter-rotation.md) | `2A:AC4C` | `152C4C` | 8/8 | 2 | — | Stage selection, X-Hunter rotation and room admission |
| X2 | [`00:BE54`](../native-code/x2/x2-hunter-rotation.md) | `00:BE54` | `003E54` | 8/8 | 2 | — | Stage selection, X-Hunter rotation and room admission |
| X2 | [`2A:AEFA`](../native-code/x2/x2-shared-2aaefa.md) | `2A:AEFA` | `152EFA` | 8/8 | 3 | — | Stage Select map, five palette bands and repeated endpoint transfers |
| X2 | [`2A:AF18`](../native-code/x2/x2-shared-2aaefa.md) | `2A:AF18` | `152F18` | 16/16 | 3 | — | Stage Select map, five palette bands and repeated endpoint transfers |
| X2 | [`2A:AF2E`](../native-code/x2/x2-shared-2aaefa.md) | `2A:AF2E` | `152F2E` | 16/16 | 3 | — | Stage Select map, five palette bands and repeated endpoint transfers |

## Heart upgrades, spare pickups and the bypassed CX4 producer

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`01:D854`](../native-code/x3/x3-shared-01d854.md) | `01:D854` | `00D854` | 8/8 | 3 | — | Full HP pickup requests around the reserve writes |
| X3 | [`01:D883`](../native-code/x3/x3-shared-01d854.md) | `01:D883` | `00D883` | 8/8 | 2 | — | Full HP pickup requests around the reserve writes |
| X3 | [`01:D925`](../native-code/x3/x3-shared-01d854.md) | `01:D925` | `00D925` | 8/8 | 1 | — | Full HP pickup requests around the reserve writes |
| X3 | [`01:E3E5`](../native-code/x3/x3-shared-01e3e5.md) | `01:E3E5` | `00E3E5` | 8/8 | 1 | — | Door fallthrough and its two descending Cx4 writes |
| X3 | [`01:E8A7`](../native-code/x3/x3-shared-01e8ed.md) | `01:E8A7` | `00E8A7` | 8/8 | 5 | — | Heart Tank motion before contact and the three miss exits |
| X3 | [`01:E8BC`](../native-code/x3/x3-shared-01e8ed.md) | `01:E8BC` | `00E8BC` | 8/8 | 5 | — | Heart Tank motion before contact and the three miss exits |
| X3 | [`01:E8ED`](../native-code/x3/x3-shared-01e8ed.md) | `01:E8ED` | `00E8ED` | 8/8 | 1 | — | Heart Tank motion before contact and the three miss exits |
| X3 | [`01:E8EE`](../native-code/x3/x3-shared-01e8ed.md) | `01:E8EE` | `00E8EE` | 8/8 | 5 | — | Heart Tank motion before contact and the three miss exits |
| X3 | [`01:E928`](../native-code/x3/x3-shared-01e8ed.md) | `01:E928` | `00E928` | 8/8 | 4 | — | Heart Tank motion before contact and the three miss exits |
| X3 | [`01:E956`](../native-code/x3/x3-shared-01e8ed.md) | `01:E956` | `00E956` | 8/8 | 4 | — | Heart Tank motion before contact and the three miss exits |

## Final attract dispatch, two clock increments and the fade after task cancellation

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:8DE4`](../native-code/x3/x3-service-0089f3.md) | `00:8DE4` | `000DE4` | 8/8 | 3 | — | Title selector, reader admission and last active visit |
| X3 | [`00:D970`](../native-code/x3/x3-event-dispatch.md) | `00:D970` | `005970` | 8/8 | 3 | — | Type 2 scheduling, slot allocation and release |
| X3 | [`00:8DF5`](../native-code/x3/x3-service-0089f3.md) | `00:8DF5` | `000DF5` | 8/8 | 1 | — | Title selector, reader admission and last active visit |
| X3 | [`00:8DFA`](../native-code/x3/x3-shared-0084ca.md) | `00:8DFA` | `000DFA` | 8/8 | 3 | — | Stage requests through $00:84CA and the direct-page wrapper |
| X3 | [`00:8E09`](../native-code/x3/x3-shared-008641.md) | `00:8E09` | `000E09` | 8/8 | 3 | — | Blocking display fade, task countdown and forced blank at $00:8641 |
| X3 | [`00:8E11`](../native-code/x3/x3-shared-008641.md) | `00:8E11` | `000E11` | 8/8 | 3 | — | Blocking display fade, task countdown and forced blank at $00:8641 |
| X3 | [`00:81B9`](../native-code/x3/x3-shared-008641.md) | `00:81B9` | `0001B9` | 8/8 | 3 | — | Blocking display fade, task countdown and forced blank at $00:8641 |
| X3 | [`00:8641`](../native-code/x3/x3-shared-008641.md) | `00:8641` | `000641` | 8/8 | 3 | — | Blocking display fade, task countdown and forced blank at $00:8641 |
| X3 | [`00:8649`](../native-code/x3/x3-shared-008641.md) | `00:8649` | `000649` | 8/8 | 3 | — | Blocking display fade, task countdown and forced blank at $00:8641 |
| X3 | [`00:865A`](../native-code/x3/x3-shared-008641.md) | `00:865A` | `00065A` | 8/8 | 3 | — | Blocking display fade, task countdown and forced blank at $00:8641 |
| X3 | [`00:8662`](../native-code/x3/x3-shared-008641.md) | `00:8662` | `000662` | 8/8 | 3 | — | Blocking display fade, task countdown and forced blank at $00:8641 |

## Sigma Virus admission, player handoff, CX4 returns and HDMA retirement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:D101`](../native-code/x2/x2-shared-2ad101.md) | `2A:D101` | `155101` | 8/8 | 2 | — | Sigma Virus admission, forced player walk and delayed gate |
| X2 | [`2A:D109`](../native-code/x2/x2-shared-2ad101.md) | `2A:D109` | `155109` | 8/8 | 2 | — | Sigma Virus admission, forced player walk and delayed gate |
| X2 | [`2A:D10A`](../native-code/x2/x2-shared-2ad101.md) | `2A:D10A` | `15510A` | 8/8 | 2 | — | Sigma Virus admission, forced player walk and delayed gate |
| X2 | [`2A:D197`](../native-code/x2/x2-shared-2ad101.md) | `2A:D197` | `155197` | 8/8 | 1 | — | Sigma Virus admission, forced player walk and delayed gate |
| X2 | [`2A:D1ED`](../native-code/x2/x2-shared-2ad1ed.md) | `2A:D1ED` | `1551ED` | 8/8 | 1 | — | Sigma Virus activation ramp, receiver release and first action |
| X2 | [`2A:D1F8`](../native-code/x2/x2-shared-2ad1ed.md) | `2A:D1F8` | `1551F8` | 8/8 | 1 | — | Sigma Virus activation ramp, receiver release and first action |
| X2 | [`2A:D215`](../native-code/x2/x2-shared-2ad1ed.md) | `2A:D215` | `155215` | 8/8 | 1 | — | Sigma Virus activation ramp, receiver release and first action |
| X2 | [`2A:D230`](../native-code/x2/x2-shared-2ad1ed.md) | `2A:D230` | `155230` | 8/8 | 1 | — | Sigma Virus activation ramp, receiver release and first action |
| X2 | [`2A:D242`](../native-code/x2/x2-shared-2ad1ed.md) | `2A:D242` | `155242` | 8/8 | 2 | — | Sigma Virus activation ramp, receiver release and first action |
| X2 | [`2A:DA86`](../native-code/x2/x2-shared-2ada86.md) | `2A:DA86` | `155A86` | 8/8 | 2 | — | Sigma Virus color shadows, HDMA preparation and alternate windows |
| X2 | [`2A:DA9D`](../native-code/x2/x2-shared-2ada86.md) | `2A:DA9D` | `155A9D` | 8/8 | 2 | — | Sigma Virus color shadows, HDMA preparation and alternate windows |
| X2 | [`2A:DBD3`](../native-code/x2/x2-shared-2adbd3.md) | `2A:DBD3` | `155BD3` | 8/8 | 2 | — | Sigma Virus post-command coordinate additions and paired launch |

## Sting Chameleon entry, body and tongue readers, scroll requests and projectile pressure

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:853E`](../native-code/x1/x1-sting-chameleon.md) | `88:853E` | `04053E` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:854B`](../native-code/x1/x1-sting-chameleon.md) | `88:854B` | `04054B` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8559`](../native-code/x1/x1-sting-chameleon.md) | `88:8559` | `040559` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:85A1`](../native-code/x1/x1-sting-chameleon.md) | `88:85A1` | `0405A1` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:85B5`](../native-code/x1/x1-sting-chameleon.md) | `88:85B5` | `0405B5` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:85F0`](../native-code/x1/x1-sting-chameleon.md) | `88:85F0` | `0405F0` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:860C`](../native-code/x1/x1-sting-chameleon.md) | `88:860C` | `04060C` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8622`](../native-code/x1/x1-sting-chameleon.md) | `88:8622` | `040622` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:863D`](../native-code/x1/x1-sting-chameleon.md) | `88:863D` | `04063D` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8669`](../native-code/x1/x1-sting-chameleon.md) | `88:8669` | `040669` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8694`](../native-code/x1/x1-sting-chameleon.md) | `88:8694` | `040694` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:86A7`](../native-code/x1/x1-sting-chameleon.md) | `88:86A7` | `0406A7` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:86B4`](../native-code/x1/x1-sting-chameleon.md) | `88:86B4` | `0406B4` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:86D5`](../native-code/x1/x1-sting-chameleon.md) | `88:86D5` | `0406D5` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:86F1`](../native-code/x1/x1-sting-chameleon.md) | `88:86F1` | `0406F1` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:870A`](../native-code/x1/x1-sting-chameleon.md) | `88:870A` | `04070A` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:871A`](../native-code/x1/x1-sting-chameleon.md) | `88:871A` | `04071A` | 8/8 | 4 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:879A`](../native-code/x1/x1-sting-chameleon.md) | `88:879A` | `04079A` | 8/8 | 5 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8959`](../native-code/x1/x1-sting-chameleon.md) | `88:8959` | `040959` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8A18`](../native-code/x1/x1-sting-chameleon.md) | `88:8A18` | `040A18` | 8/8 | 1 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8D2F`](../native-code/x1/x1-sting-chameleon.md) | `88:8D2F` | `040D2F` | 8/8 | 3 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8D79`](../native-code/x1/x1-sting-chameleon.md) | `88:8D79` | `040D79` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8D87`](../native-code/x1/x1-sting-chameleon.md) | `88:8D87` | `040D87` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8DAB`](../native-code/x1/x1-sting-chameleon.md) | `88:8DAB` | `040DAB` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8E0E`](../native-code/x1/x1-sting-chameleon.md) | `88:8E0E` | `040E0E` | 8/8 | 2 | — | Sting Chameleon cloak, reveal gates and scanline transfer |
| X1 | [`88:8AE7`](../native-code/x1/x1-pool-f793-11.md) | `88:8AE7` | `040AE7` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8AF4`](../native-code/x1/x1-pool-f793-11.md) | `88:8AF4` | `040AF4` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B03`](../native-code/x1/x1-pool-f793-11.md) | `88:8B03` | `040B03` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B17`](../native-code/x1/x1-pool-f793-11.md) | `88:8B17` | `040B17` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B30`](../native-code/x1/x1-pool-f793-11.md) | `88:8B30` | `040B30` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B3E`](../native-code/x1/x1-pool-f793-11.md) | `88:8B3E` | `040B3E` | 8/16 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B54`](../native-code/x1/x1-pool-f793-11.md) | `88:8B54` | `040B54` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B5F`](../native-code/x1/x1-pool-f793-11.md) | `88:8B5F` | `040B5F` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B6A`](../native-code/x1/x1-pool-f793-11.md) | `88:8B6A` | `040B6A` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B7B`](../native-code/x1/x1-pool-f793-11.md) | `88:8B7B` | `040B7B` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B8E`](../native-code/x1/x1-pool-f793-11.md) | `88:8B8E` | `040B8E` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B99`](../native-code/x1/x1-pool-f793-11.md) | `88:8B99` | `040B99` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8B9A`](../native-code/x1/x1-pool-f793-11.md) | `88:8B9A` | `040B9A` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8BBC`](../native-code/x1/x1-pool-f793-11.md) | `88:8BBC` | `040BBC` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8EB9`](../native-code/x1/x1-pool-f793-11.md) | `88:8EB9` | `040EB9` | 8/8 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8EF6`](../native-code/x1/x1-pool-f793-11.md) | `88:8EF6` | `040EF6` | 8/16 | 1 | — | Sting Chameleon spike rain and aimed dart volley |
| X1 | [`88:8BCF`](../native-code/x1/x1-shared-888e4f.md) | `88:8BCF` | `040BCF` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8BDA`](../native-code/x1/x1-shared-888e4f.md) | `88:8BDA` | `040BDA` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8BF5`](../native-code/x1/x1-shared-888e4f.md) | `88:8BF5` | `040BF5` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8C09`](../native-code/x1/x1-shared-888e4f.md) | `88:8C09` | `040C09` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8C43`](../native-code/x1/x1-shared-888e4f.md) | `88:8C43` | `040C43` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8C57`](../native-code/x1/x1-shared-888e4f.md) | `88:8C57` | `040C57` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |
| X1 | [`88:8C81`](../native-code/x1/x1-shared-888e4f.md) | `88:8C81` | `040C81` | 8/8 | 1 | — | Sting Chameleon aerial tongue aim, 32-visit retest and attack markers |

## Hover Platform and Turn Cannon dispatch, motion, allocation order and projectile bounds

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:FA35`](../native-code/x1/x1-actor-16.md) | `80:FA35` | `007A35` | 8/8 | 6 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:9794`](../native-code/x1/x1-actor-16.md) | `87:9794` | `039794` | 8/8 | 6 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:97A6`](../native-code/x1/x1-actor-16.md) | `87:97A6` | `0397A6` | 8/8 | 6 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:97B0`](../native-code/x1/x1-actor-16.md) | `87:97B0` | `0397B0` | 8/8 | 6 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:97D3`](../native-code/x1/x1-actor-16.md) | `87:97D3` | `0397D3` | 16/8 | 6 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:97DC`](../native-code/x1/x1-actor-16.md) | `87:97DC` | `0397DC` | 16/8 | 6 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:97F7`](../native-code/x1/x1-actor-16.md) | `87:97F7` | `0397F7` | 8/8 | 5 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:982D`](../native-code/x1/x1-actor-16.md) | `87:982D` | `03982D` | 8/16 | 1 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:983E`](../native-code/x1/x1-actor-16.md) | `87:983E` | `03983E` | 8/16 | 3 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:9847`](../native-code/x1/x1-actor-16.md) | `87:9847` | `039847` | 8/16 | 5 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:9873`](../native-code/x1/x1-actor-16.md) | `87:9873` | `039873` | 8/16 | 1 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:9884`](../native-code/x1/x1-actor-16.md) | `87:9884` | `039884` | 8/16 | 5 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:98AC`](../native-code/x1/x1-actor-16.md) | `87:98AC` | `0398AC` | 8/16 | 3 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:98BB`](../native-code/x1/x1-actor-16.md) | `87:98BB` | `0398BB` | 8/16 | 5 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:98BE`](../native-code/x1/x1-actor-16.md) | `87:98BE` | `0398BE` | 8/8 | 1 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`87:98E5`](../native-code/x1/x1-actor-16.md) | `87:98E5` | `0398E5` | 8/8 | 6 | — | Hover Platform travel limits, rider contact and Turn Cannon linkage |
| X1 | [`80:FA3A`](../native-code/x1/x1-actor-17.md) | `80:FA3A` | `007A3A` | 8/8 | 6 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:A652`](../native-code/x1/x1-actor-17.md) | `83:A652` | `01A652` | 8/8 | 3 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:A65C`](../native-code/x1/x1-actor-17.md) | `83:A65C` | `01A65C` | 8/8 | 3 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:A67D`](../native-code/x1/x1-actor-17.md) | `83:A67D` | `01A67D` | 8/8 | 3 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:A684`](../native-code/x1/x1-actor-17.md) | `83:A684` | `01A684` | 8/8 | 3 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:A6A5`](../native-code/x1/x1-actor-17.md) | `83:A6A5` | `01A6A5` | 8/8 | 1 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:AE3F`](../native-code/x1/x1-actor-17.md) | `83:AE3F` | `01AE3F` | 8/8 | 3 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:AE48`](../native-code/x1/x1-actor-17.md) | `83:AE48` | `01AE48` | 8/8 | 3 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:AE65`](../native-code/x1/x1-actor-17.md) | `83:AE65` | `01AE65` | 8/8 | 3 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`83:AE7D`](../native-code/x1/x1-actor-17.md) | `83:AE7D` | `01AE7D` | 8/8 | 2 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9944`](../native-code/x1/x1-actor-17.md) | `87:9944` | `039944` | 8/8 | 6 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9987`](../native-code/x1/x1-actor-17.md) | `87:9987` | `039987` | 8/8 | 4 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:99AA`](../native-code/x1/x1-actor-17.md) | `87:99AA` | `0399AA` | 8/8 | 6 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:99B7`](../native-code/x1/x1-actor-17.md) | `87:99B7` | `0399B7` | 8/8 | 1 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:99C8`](../native-code/x1/x1-actor-17.md) | `87:99C8` | `0399C8` | 8/8 | 2 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:99E5`](../native-code/x1/x1-actor-17.md) | `87:99E5` | `0399E5` | 8/8 | 1 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:99F4`](../native-code/x1/x1-actor-17.md) | `87:99F4` | `0399F4` | 8/8 | 2 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:99F9`](../native-code/x1/x1-actor-17.md) | `87:99F9` | `0399F9` | 8/8 | 2 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9A26`](../native-code/x1/x1-actor-17.md) | `87:9A26` | `039A26` | 8/8 | 4 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9A5B`](../native-code/x1/x1-actor-17.md) | `87:9A5B` | `039A5B` | 8/8 | 5 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9A90`](../native-code/x1/x1-actor-17.md) | `87:9A90` | `039A90` | 8/16 | 4 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9AB8`](../native-code/x1/x1-actor-17.md) | `87:9AB8` | `039AB8` | 16/16 | 4 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9ADB`](../native-code/x1/x1-actor-17.md) | `87:9ADB` | `039ADB` | 8/16 | 5 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9B01`](../native-code/x1/x1-actor-17.md) | `87:9B01` | `039B01` | 16/16 | 5 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9B11`](../native-code/x1/x1-actor-17.md) | `87:9B11` | `039B11` | 16/16 | 1 | — | Turn Cannon mounting, volleys and projectile lifetimes |
| X1 | [`87:9B3A`](../native-code/x1/x1-actor-17.md) | `87:9B3A` | `039B3A` | 8/16 | 5 | — | Turn Cannon mounting, volleys and projectile lifetimes |

## Neo Sigma's defeat, palette countdown and successor initialization

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:DF85`](../native-code/x2/x2-shared-2adf85.md) | `2A:DF85` | `155F85` | 8/8 | 3 | — | Neo Sigma entry effect, room setup and player positioning |
| X2 | [`2A:DF96`](../native-code/x2/x2-shared-2adf85.md) | `2A:DF96` | `155F96` | 8/8 | 2 | — | Neo Sigma entry effect, room setup and player positioning |
| X2 | [`2A:DFC1`](../native-code/x2/x2-shared-2adf85.md) | `2A:DFC1` | `155FC1` | 8/8 | 2 | — | Neo Sigma entry effect, room setup and player positioning |
| X2 | [`2A:DFEE`](../native-code/x2/x2-shared-2adf85.md) | `2A:DFEE` | `155FEE` | 8/8 | 2 | — | Neo Sigma entry effect, room setup and player positioning |
| X2 | [`2A:E006`](../native-code/x2/x2-shared-2adf85.md) | `2A:E006` | `156006` | 8/8 | 1 | — | Neo Sigma entry effect, room setup and player positioning |
| X2 | [`2A:E016`](../native-code/x2/x2-shared-2adf85.md) | `2A:E016` | `156016` | 8/8 | 1 | — | Neo Sigma entry effect, room setup and player positioning |
| X2 | [`2A:E025`](../native-code/x2/x2-shared-2adf85.md) | `2A:E025` | `156025` | 8/8 | 1 | — | Neo Sigma entry effect, room setup and player positioning |
| X2 | [`2A:E053`](../native-code/x2/x2-shared-2ae053.md) | `2A:E053` | `156053` | 8/8 | 2 | — | Neo Sigma emergence, color controls and paired projectile barrier |
| X2 | [`2A:E0DE`](../native-code/x2/x2-shared-2ae0de.md) | `2A:E0DE` | `1560DE` | 8/8 | 1 | — | Neo Sigma window return, health publication and exact fill condition |
| X2 | [`2A:E0ED`](../native-code/x2/x2-shared-2ae0de.md) | `2A:E0ED` | `1560ED` | 8/8 | 1 | — | Neo Sigma window return, health publication and exact fill condition |
| X2 | [`2A:E122`](../native-code/x2/x2-shared-2ae0de.md) | `2A:E122` | `156122` | 8/8 | 1 | — | Neo Sigma window return, health publication and exact fill condition |
| X2 | [`2A:E14A`](../native-code/x2/x2-shared-2ae0de.md) | `2A:E14A` | `15614A` | 8/8 | 1 | — | Neo Sigma window return, health publication and exact fill condition |
| X2 | [`2A:E6C8`](../native-code/x2/x2-shared-2ae6c8.md) | `2A:E6C8` | `1566C8` | 8/8 | 2 | — | Neo Sigma paired palette copies with two offset sources |
| X2 | [`2A:E6D8`](../native-code/x2/x2-shared-2ae6c8.md) | `2A:E6D8` | `1566D8` | 8/8 | 2 | — | Neo Sigma paired palette copies with two offset sources |
| X2 | [`2A:E6DC`](../native-code/x2/x2-shared-2ae6c8.md) | `2A:E6DC` | `1566DC` | 8/8 | 1 | — | Neo Sigma paired palette copies with two offset sources |

## Neo Sigma combat timing and attack tables in the return to the virus

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:E3D7`](../native-code/x2/x2-shared-2ae3d7.md) | `2A:E3D7` | `1563D7` | 8/8 | 1 | — | Neo Sigma wall contact, reversal and landing redispatch |
| X2 | [`2A:E3FA`](../native-code/x2/x2-shared-2ae3d7.md) | `2A:E3FA` | `1563FA` | 8/8 | 1 | — | Neo Sigma wall contact, reversal and landing redispatch |
| X2 | [`2A:E4DD`](../native-code/x2/x2-shared-2ae3d7.md) | `2A:E4DD` | `1564DD` | 8/8 | 1 | — | Neo Sigma wall contact, reversal and landing redispatch |
| X2 | [`2A:E446`](../native-code/x2/x2-pool-fa37-2f.md) | `2A:E446` | `156446` | 8/8 | 2 | — | Projectile $2F from stage 05 actor $67, paired spawners and completion signals |
| X2 | [`2A:EC05`](../native-code/x2/x2-pool-fa37-2f.md) | `2A:EC05` | `156C05` | 16/16 | 1 | — | Projectile $2F from stage 05 actor $67, paired spawners and completion signals |
| X2 | [`2A:E1DF`](../native-code/x2/x2-pool-fa37-30.md) | `2A:E1DF` | `1561DF` | 8/8 | 4 | — | Neo Sigma projectile $30 contact, horizontal shot and ordered fan |
| X2 | [`2A:E1ED`](../native-code/x2/x2-pool-fa37-30.md) | `2A:E1ED` | `1561ED` | 8/8 | 2 | — | Neo Sigma projectile $30 contact, horizontal shot and ordered fan |
| X2 | [`2A:E206`](../native-code/x2/x2-pool-fa37-30.md) | `2A:E206` | `156206` | 8/8 | 3 | — | Neo Sigma projectile $30 contact, horizontal shot and ordered fan |

## Late branch targets, successor scans and optional returns in banks 2A and 2F

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`2A:CFDA`](../native-code/x2/x2-pool-fa37-24.md) | `2A:CFDA` | `154FDA` | 8/8 | 1 | — | Magna Quartz projectile timing, terrain rebounds and short-lived trail |
| X2 | [`2A:D000`](../native-code/x2/x2-pool-fa37-24.md) | `2A:D000` | `155000` | 8/8 | 1 | — | Magna Quartz projectile timing, terrain rebounds and short-lived trail |
| X2 | [`2F:F91B`](../native-code/x2/x2-shared-2ff91b.md) | `2F:F91B` | `17F91B` | 8/8 | 1 | — | Stage 05/7 role zero, three flashes per exit poll |
| X2 | [`2F:F925`](../native-code/x2/x2-shared-2ff91b.md) | `2F:F925` | `17F925` | 8/8 | 1 | — | Stage 05/7 role zero, three flashes per exit poll |
| X2 | [`2F:F926`](../native-code/x2/x2-shared-2ff91b.md) | `2F:F926` | `17F926` | 8/8 | 1 | — | Stage 05/7 role zero, three flashes per exit poll |
| X2 | [`2F:F933`](../native-code/x2/x2-shared-2ff91b.md) | `2F:F933` | `17F933` | 8/8 | 1 | — | Stage 05/7 role zero, three flashes per exit poll |
| X2 | [`2F:F94C`](../native-code/x2/x2-shared-2ff91b.md) | `2F:F94C` | `17F94C` | 8/8 | 1 | — | Stage 05/7 role zero, three flashes per exit poll |
| X2 | [`2F:F95E`](../native-code/x2/x2-shared-2ff91b.md) | `2F:F95E` | `17F95E` | 8/8 | 1 | — | Stage 05/7 role zero, three flashes per exit poll |
| X2 | [`2F:F97B`](../native-code/x2/x2-shared-2ff91b.md) | `2F:F97B` | `17F97B` | 8/8 | 1 | — | Stage 05/7 role zero, three flashes per exit poll |
| X2 | [`2F:FA40`](../native-code/x2/x2-shared-2ffa40.md) | `2F:FA40` | `17FA40` | 8/8 | 2 | — | Stage 05/7 role six, 61-visit shake cadence |
| X2 | [`2F:FA54`](../native-code/x2/x2-shared-2ffa40.md) | `2F:FA54` | `17FA54` | 8/8 | 2 | — | Stage 05/7 role six, 61-visit shake cadence |
| X2 | [`2F:FA80`](../native-code/x2/x2-shared-2ffa80.md) | `2F:FA80` | `17FA80` | 8/8 | 2 | — | Stage 03/5 role eight, timer groups and a repeating palette sweep |
| X2 | [`2F:FA9A`](../native-code/x2/x2-shared-2ffa80.md) | `2F:FA9A` | `17FA9A` | 8/8 | 2 | — | Stage 03/5 role eight, timer groups and a repeating palette sweep |
| X2 | [`2F:FAAF`](../native-code/x2/x2-shared-2ffa80.md) | `2F:FAAF` | `17FAAF` | 8/8 | 1 | — | Stage 03/5 role eight, timer groups and a repeating palette sweep |
| X2 | [`2F:FACC`](../native-code/x2/x2-shared-2ffa80.md) | `2F:FACC` | `17FACC` | 8/8 | 1 | — | Stage 03/5 role eight, timer groups and a repeating palette sweep |
| X2 | [`2F:FAE4`](../native-code/x2/x2-shared-2ffa80.md) | `2F:FAE4` | `17FAE4` | 8/8 | 1 | — | Stage 03/5 role eight, timer groups and a repeating palette sweep |
| X2 | [`2F:FAF6`](../native-code/x2/x2-shared-2ffaf6.md) | `2F:FAF6` | `17FAF6` | 8/8 | 1 | — | Stage 03/5 role ten, eight short palette updates independent of the exit signal |
| X2 | [`2F:FB01`](../native-code/x2/x2-shared-2ffaf6.md) | `2F:FB01` | `17FB01` | 8/8 | 1 | — | Stage 03/5 role ten, eight short palette updates independent of the exit signal |
| X2 | [`2F:FD7A`](../native-code/x2/x2-shared-2ffd7a.md) | `2F:FD7A` | `17FD7A` | 8/8 | 1 | — | Type $6B palette lookup and shared descending word copy |
| X2 | [`2F:FDB1`](../native-code/x2/x2-shared-2ffd7a.md) | `2F:FDB1` | `17FDB1` | 16/8 | 2 | — | Type $6B palette lookup and shared descending word copy |

## Bank 03 successors and their actor handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:B3AD`](../native-code/x3/x3-shared-03b3ad.md) | `03:B3AD` | `01B3AD` | 8/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B3D0`](../native-code/x3/x3-shared-03b3ad.md) | `03:B3D0` | `01B3D0` | 8/8 | 2 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B3E5`](../native-code/x3/x3-shared-03b3ad.md) | `03:B3E5` | `01B3E5` | 16/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B3F8`](../native-code/x3/x3-shared-03b3ad.md) | `03:B3F8` | `01B3F8` | 8/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B405`](../native-code/x3/x3-shared-03b3ad.md) | `03:B405` | `01B405` | 8/8 | 2 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B41D`](../native-code/x3/x3-shared-03b3ad.md) | `03:B41D` | `01B41D` | 8/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B4B7`](../native-code/x3/x3-shared-03b3ad.md) | `03:B4B7` | `01B4B7` | 8/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B4C2`](../native-code/x3/x3-shared-03b3ad.md) | `03:B4C2` | `01B4C2` | 8/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B4CA`](../native-code/x3/x3-shared-03b3ad.md) | `03:B4CA` | `01B4CA` | 8/8 | 2 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B4E0`](../native-code/x3/x3-shared-03b3ad.md) | `03:B4E0` | `01B4E0` | 8/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |
| X3 | [`03:B4F4`](../native-code/x3/x3-shared-03b3ad.md) | `03:B4F4` | `01B4F4` | 8/8 | 1 | — | Stage 0D first trigger, scripted crossing and release of both holds |

## Opening actor handoff, Zero's coordinates and the suspended resource reader

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:AAE9`](../native-code/x3/x3-shared-03aae9.md) | `03:AAE9` | `01AAE9` | 8/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:AAFD`](../native-code/x3/x3-shared-03aae9.md) | `03:AAFD` | `01AAFD` | 8/8 | 2 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:AB0D`](../native-code/x3/x3-shared-03aae9.md) | `03:AB0D` | `01AB0D` | 8/16 | 2 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:AB59`](../native-code/x3/x3-shared-03aae9.md) | `03:AB59` | `01AB59` | 8/8 | 2 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:AB7A`](../native-code/x3/x3-shared-03aae9.md) | `03:AB7A` | `01AB7A` | 16/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:AB8D`](../native-code/x3/x3-shared-03aae9.md) | `03:AB8D` | `01AB8D` | 8/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:ABBB`](../native-code/x3/x3-shared-03aae9.md) | `03:ABBB` | `01ABBB` | 8/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:ABC5`](../native-code/x3/x3-shared-03aae9.md) | `03:ABC5` | `01ABC5` | 8/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:ABDA`](../native-code/x3/x3-shared-03aae9.md) | `03:ABDA` | `01ABDA` | 8/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:ABF2`](../native-code/x3/x3-shared-03aae9.md) | `03:ABF2` | `01ABF2` | 8/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:AC14`](../native-code/x3/x3-shared-03aae9.md) | `03:AC14` | `01AC14` | 8/8 | 1 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:ACF8`](../native-code/x3/x3-shared-03aae9.md) | `03:ACF8` | `01ACF8` | 8/8 | 2 | — | Intro actor $62, paired effects and release of the parent |
| X3 | [`03:AC57`](../native-code/x3/x3-shared-03ac7c.md) | `03:AC57` | `01AC57` | 8/8 | 3 | — | Intro handoff to Zero, ordered player requests and a deferred load |
| X3 | [`03:AC7C`](../native-code/x3/x3-shared-03ac7c.md) | `03:AC7C` | `01AC7C` | 8/8 | 3 | — | Intro handoff to Zero, ordered player requests and a deferred load |
| X3 | [`03:ACB6`](../native-code/x3/x3-shared-03ac7c.md) | `03:ACB6` | `01ACB6` | 8/8 | 4 | — | Intro handoff to Zero, ordered player requests and a deferred load |
| X3 | [`03:ACC9`](../native-code/x3/x3-shared-03ac7c.md) | `03:ACC9` | `01ACC9` | 8/8 | 2 | — | Intro handoff to Zero, ordered player requests and a deferred load |
| X3 | [`03:ACDC`](../native-code/x3/x3-shared-03ac7c.md) | `03:ACDC` | `01ACDC` | 8/8 | 2 | — | Intro handoff to Zero, ordered player requests and a deferred load |

## First demonstration from the title task through the reader and the scroll accumulator

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:8C2C`](../native-code/x2/x2-additional-checkpoints-06.md) | `00:8C2C` | `000C2C` | 8/8 | 2 | — | Crystal Snail checkpoint 4 and player state $18 |
| X2 | [`00:8E21`](../native-code/x2/x2-additional-checkpoints-06.md) | `00:8E21` | `000E21` | 8/8 | 2 | — | Crystal Snail checkpoint 4 and player state $18 |
| X2 | [`00:8E98`](../native-code/x2/x2-shared-008e68.md) | `00:8E98` | `000E98` | 16/8 | 1 | — | Demo load order, initial seed and ninth camera sample |
| X2 | [`00:8EA8`](../native-code/x2/x2-proximity.md) | `00:8EA8` | `000EA8` | 8/8 | 2 | — | Camera admission, event indexing and retirement |
| X2 | [`00:8EAA`](../native-code/x2/x2-proximity.md) | `00:8EAA` | `000EAA` | 8/8 | 2 | — | Camera admission, event indexing and retirement |
| X2 | [`00:DB74`](../native-code/x2/x2-proximity.md) | `00:DB74` | `005B74` | 8/8 | 2 | — | Camera admission, event indexing and retirement |
| X2 | [`00:DF1B`](../native-code/x2/x2-shared-00df1b.md) | `00:DF1B` | `005F1B` | 16/8 | 3 | — | First background dispatch defers half tracking |
| X2 | [`00:8FCE`](../native-code/x2/x2-shared-008fdb.md) | `00:8FCE` | `000FCE` | 8/8 | 1 | — | Playback admission, packed controller words and the shared return |
| X2 | [`00:902E`](../native-code/x2/x2-shared-008fdb.md) | `00:902E` | `00102E` | 8/8 | 1 | — | Playback admission, packed controller words and the shared return |

## X1 cave generator, falling rocks and same-pellet changes in adjacent map cells

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:FA3F`](../native-code/x1/x1-actor-18.md) | `80:FA3F` | `007A3F` | 8/8 | 7 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BBD2`](../native-code/x1/x1-actor-18.md) | `83:BBD2` | `01BBD2` | 8/8 | 7 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BBDF`](../native-code/x1/x1-actor-18.md) | `83:BBDF` | `01BBDF` | 8/8 | 3 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BC0E`](../native-code/x1/x1-actor-18.md) | `83:BC0E` | `01BC0E` | 8/16 | 3 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BC26`](../native-code/x1/x1-actor-18.md) | `83:BC26` | `01BC26` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BC4D`](../native-code/x1/x1-actor-18.md) | `83:BC4D` | `01BC4D` | 16/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BC92`](../native-code/x1/x1-actor-18.md) | `83:BC92` | `01BC92` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BC9A`](../native-code/x1/x1-actor-18.md) | `83:BC9A` | `01BC9A` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BCA6`](../native-code/x1/x1-actor-18.md) | `83:BCA6` | `01BCA6` | 8/8 | 1 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BCBF`](../native-code/x1/x1-actor-18.md) | `83:BCBF` | `01BCBF` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BCEC`](../native-code/x1/x1-actor-18.md) | `83:BCEC` | `01BCEC` | 16/8 | 1 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BD0C`](../native-code/x1/x1-actor-18.md) | `83:BD0C` | `01BD0C` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BD3E`](../native-code/x1/x1-actor-18.md) | `83:BD3E` | `01BD3E` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BD6A`](../native-code/x1/x1-actor-18.md) | `83:BD6A` | `01BD6A` | 8/8 | 7 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BD81`](../native-code/x1/x1-actor-18.md) | `83:BD81` | `01BD81` | 8/16 | 5 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BDCA`](../native-code/x1/x1-actor-18.md) | `83:BDCA` | `01BDCA` | 16/16 | 5 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BE25`](../native-code/x1/x1-actor-18.md) | `83:BE25` | `01BE25` | 16/16 | 7 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BE37`](../native-code/x1/x1-actor-18.md) | `83:BE37` | `01BE37` | 8/16 | 7 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BE47`](../native-code/x1/x1-actor-18.md) | `83:BE47` | `01BE47` | 16/16 | 1 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BE4B`](../native-code/x1/x1-actor-18.md) | `83:BE4B` | `01BE4B` | 16/16 | 5 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BEC0`](../native-code/x1/x1-actor-18.md) | `83:BEC0` | `01BEC0` | 16/16 | 5 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BEC3`](../native-code/x1/x1-actor-18.md) | `83:BEC3` | `01BEC3` | 16/16 | 4 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BED6`](../native-code/x1/x1-actor-18.md) | `83:BED6` | `01BED6` | 8/16 | 4 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BF20`](../native-code/x1/x1-actor-18.md) | `83:BF20` | `01BF20` | 16/16 | 4 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BF21`](../native-code/x1/x1-actor-18.md) | `83:BF21` | `01BF21` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`83:BF41`](../native-code/x1/x1-actor-18.md) | `83:BF41` | `01BF41` | 8/8 | 2 | — | Cave weapon scanner and falling rocks |
| X1 | [`80:D2F9`](../native-code/x1/x1-pool-f336-0d.md) | `80:D2F9` | `0052F9` | 16/8 | 4 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`80:D308`](../native-code/x1/x1-pool-f336-0d.md) | `80:D308` | `005308` | 8/8 | 4 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`80:D344`](../native-code/x1/x1-pool-f336-0d.md) | `80:D344` | `005344` | 8/8 | 4 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`80:D34E`](../native-code/x1/x1-pool-f336-0d.md) | `80:D34E` | `00534E` | 8/8 | 4 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`80:F39D`](../native-code/x1/x1-pool-f336-0d.md) | `80:F39D` | `00739D` | 8/8 | 4 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`83:EF35`](../native-code/x1/x1-pool-f336-0d.md) | `83:EF35` | `01EF35` | 8/8 | 4 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`83:EF61`](../native-code/x1/x1-pool-f336-0d.md) | `83:EF61` | `01EF61` | 16/8 | 1 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`83:EF65`](../native-code/x1/x1-pool-f336-0d.md) | `83:EF65` | `01EF65` | 8/8 | 1 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`83:EF6D`](../native-code/x1/x1-pool-f336-0d.md) | `83:EF6D` | `01EF6D` | 8/8 | 3 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`83:EF9D`](../native-code/x1/x1-pool-f336-0d.md) | `83:EF9D` | `01EF9D` | 8/16 | 3 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`83:EFAE`](../native-code/x1/x1-pool-f336-0d.md) | `83:EFAE` | `01EFAE` | 8/8 | 4 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |
| X1 | [`83:EFD4`](../native-code/x1/x1-pool-f336-0d.md) | `83:EFD4` | `01EFD4` | 8/16 | 2 | — | Stage 02 camera-relative spawner and subtype-zero enemy admission |

## Final pad effect, charged callbacks and unobserved producer of the conditional target

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:F959`](../native-code/x2/x2-shared-018623.md) | `00:F959` | `007959` | 8/8 | 1 | — | Ordinary Buster separates visibility retirement from two contact exits |
| X2 | [`01:85B6`](../native-code/x2/x2-shared-018623.md) | `01:85B6` | `0085B6` | 8/8 | 1 | — | Ordinary Buster separates visibility retirement from two contact exits |
| X2 | [`00:FD90`](../native-code/x2/x2-shared-01cb41.md) | `00:FD90` | `007D90` | 8/8 | 1 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`01:CA9A`](../native-code/x2/x2-shared-01cb41.md) | `01:CA9A` | `00CA9A` | 8/8 | 1 | — | Overdrive Rocket activation, boarding, flight and current-contact carry |
| X2 | [`2A:F0E4`](../native-code/x2/x2-additional-checkpoints-12.md) | `2A:F0E4` | `1570E4` | 8/8 | 2 | — | Stage 12 transport pads and rematch checkpoints |
| X2 | [`03:EC5E`](../native-code/x2/x2-shared-03ec5e.md) | `03:EC5E` | `01EC5E` | 8/8 | 1 | — | Rematch pad overlay follows current integer player position until the negative marker |
| X2 | [`03:EC7C`](../native-code/x2/x2-shared-03ec7c.md) | `03:EC7C` | `01EC7C` | 8/8 | 1 | — | Type $10 action $1C checks lifetime before moving and display afterwards |

## Final intervention, shared decision and the two player routes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:B570`](../native-code/x3/x3-shared-03b6c8.md) | `03:B570` | `01B570` | 8/8 | 3 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B590`](../native-code/x3/x3-shared-03b6c8.md) | `03:B590` | `01B590` | 8/8 | 2 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B595`](../native-code/x3/x3-shared-03b6c8.md) | `03:B595` | `01B595` | 8/8 | 2 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B5B9`](../native-code/x3/x3-shared-03b6c8.md) | `03:B5B9` | `01B5B9` | 16/8 | 2 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B5DB`](../native-code/x3/x3-shared-03b6c8.md) | `03:B5DB` | `01B5DB` | 8/8 | 2 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B6A5`](../native-code/x3/x3-shared-03b6c8.md) | `03:B6A5` | `01B6A5` | 8/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B6B9`](../native-code/x3/x3-shared-03b6c8.md) | `03:B6B9` | `01B6B9` | 8/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B6C8`](../native-code/x3/x3-shared-03b6c8.md) | `03:B6C8` | `01B6C8` | 8/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B6D1`](../native-code/x3/x3-shared-03b6c8.md) | `03:B6D1` | `01B6D1` | 8/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B6EC`](../native-code/x3/x3-shared-03b6c8.md) | `03:B6EC` | `01B6EC` | 8/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B6F3`](../native-code/x3/x3-shared-03b6c8.md) | `03:B6F3` | `01B6F3` | 8/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B700`](../native-code/x3/x3-shared-03b6c8.md) | `03:B700` | `01B700` | 8/8 | 2 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B729`](../native-code/x3/x3-shared-03b6c8.md) | `03:B729` | `01B729` | 16/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B741`](../native-code/x3/x3-shared-03b6c8.md) | `03:B741` | `01B741` | 8/8 | 1 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B747`](../native-code/x3/x3-shared-03b6c8.md) | `03:B747` | `01B747` | 8/8 | 2 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B74D`](../native-code/x3/x3-shared-03b6c8.md) | `03:B74D` | `01B74D` | 8/8 | 2 | — | Stage 0D actor $64, fixed mode $12 and the ordinary departure |
| X3 | [`03:B5F9`](../native-code/x3/x3-shared-03b80e.md) | `03:B5F9` | `01B5F9` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B76D`](../native-code/x3/x3-shared-03b80e.md) | `03:B76D` | `01B76D` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B786`](../native-code/x3/x3-shared-03b80e.md) | `03:B786` | `01B786` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B7AA`](../native-code/x3/x3-shared-03b80e.md) | `03:B7AA` | `01B7AA` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B7BA`](../native-code/x3/x3-shared-03b80e.md) | `03:B7BA` | `01B7BA` | 8/8 | 2 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B7E5`](../native-code/x3/x3-shared-03b80e.md) | `03:B7E5` | `01B7E5` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B7FB`](../native-code/x3/x3-shared-03b80e.md) | `03:B7FB` | `01B7FB` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B80E`](../native-code/x3/x3-shared-03b80e.md) | `03:B80E` | `01B80E` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B816`](../native-code/x3/x3-shared-03b80e.md) | `03:B816` | `01B816` | 8/8 | 2 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B833`](../native-code/x3/x3-shared-03b80e.md) | `03:B833` | `01B833` | 8/8 | 2 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B83B`](../native-code/x3/x3-shared-03b80e.md) | `03:B83B` | `01B83B` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |
| X3 | [`03:B84E`](../native-code/x3/x3-shared-03b80e.md) | `03:B84E` | `01B84E` | 8/8 | 1 | — | Actor $64 alternate contact, tracking and the clear-bit checkpoint route |

## Pararoid S-38, contact, delayed armor release and body handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:C918`](../native-code/x2/x2-shared-01c918.md) | `01:C918` | `00C918` | 8/8 | 1 | — | Pararoid body reacquires its own hitbox and saved HP on action $0E |
| X2 | [`04:8994`](../native-code/x2/x2-shared-048994.md) | `04:8994` | `020994` | 8/8 | 1 | — | Pararoid chassis fall posts the body request before 128 more motion updates |
| X2 | [`04:899F`](../native-code/x2/x2-shared-048994.md) | `04:899F` | `02099F` | 8/8 | 1 | — | Pararoid chassis fall posts the body request before 128 more motion updates |
| X2 | [`04:89BC`](../native-code/x2/x2-shared-048994.md) | `04:89BC` | `0209BC` | 8/16 | 1 | — | Pararoid chassis fall posts the body request before 128 more motion updates |
| X2 | [`04:89D8`](../native-code/x2/x2-shared-048994.md) | `04:89D8` | `0209D8` | 8/8 | 1 | — | Pararoid chassis fall posts the body request before 128 more motion updates |
| X2 | [`04:89E9`](../native-code/x2/x2-shared-0489e9.md) | `04:89E9` | `0209E9` | 8/8 | 2 | — | Pararoid center armor, lethal signal and one-visit pose delay |
| X2 | [`04:8A68`](../native-code/x2/x2-shared-0489e9.md) | `04:8A68` | `020A68` | 8/8 | 1 | — | Pararoid center armor, lethal signal and one-visit pose delay |
| X2 | [`04:8A7B`](../native-code/x2/x2-shared-0489e9.md) | `04:8A7B` | `020A7B` | 8/16 | 1 | — | Pararoid center armor, lethal signal and one-visit pose delay |
| X2 | [`04:8AD7`](../native-code/x2/x2-shared-048ad7.md) | `04:8AD7` | `020AD7` | 8/8 | 3 | — | Pararoid subtype six follows the chassis then plays a separate one-shot animation |
| X2 | [`04:8B17`](../native-code/x2/x2-shared-048ad7.md) | `04:8B17` | `020B17` | 8/8 | 3 | — | Pararoid subtype six follows the chassis then plays a separate one-shot animation |
| X2 | [`04:8B30`](../native-code/x2/x2-shared-048ad7.md) | `04:8B30` | `020B30` | 8/8 | 1 | — | Pararoid subtype six follows the chassis then plays a separate one-shot animation |

## X1 first demonstration, Fire Wave repeat during recovery, checkpoint rearm and terminal fade

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:8CB1`](../native-code/x1/x1-shared-80e3df.md) | `80:8CB1` | `000CB1` | 8/8 | 1 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:901C`](../native-code/x1/x1-shared-80e3df.md) | `80:901C` | `00101C` | 8/8 | 6 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:9038`](../native-code/x1/x1-shared-80e3df.md) | `80:9038` | `001038` | 16/16 | 6 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:9086`](../native-code/x1/x1-shared-80e3df.md) | `80:9086` | `001086` | 8/8 | 1 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E428`](../native-code/x1/x1-shared-80e3df.md) | `80:E428` | `006428` | 8/8 | 6 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:E484`](../native-code/x1/x1-shared-80e3df.md) | `80:E484` | `006484` | 8/16 | 3 | — | Attract demonstration, input run lengths and restoration at end |
| X1 | [`80:90A7`](../native-code/x1/x1-shared-8090c3.md) | `80:90A7` | `0010A7` | 8/8 | 6 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:90B2`](../native-code/x1/x1-shared-8090c3.md) | `80:90B2` | `0010B2` | 8/8 | 1 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:90C8`](../native-code/x1/x1-shared-8090c3.md) | `80:90C8` | `0010C8` | 16/8 | 1 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:90E6`](../native-code/x1/x1-shared-8090c3.md) | `80:90E6` | `0010E6` | 16/8 | 1 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:90EC`](../native-code/x1/x1-shared-8090c3.md) | `80:90EC` | `0010EC` | 16/8 | 1 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:90F1`](../native-code/x1/x1-shared-8090c3.md) | `80:90F1` | `0010F1` | 16/8 | 1 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:89BD`](../native-code/x1/x1-shared-8090c3.md) | `80:89BD` | `0009BD` | 8/8 | 1 | — | Stage-entry vertical sweep through equality and one overshoot |
| X1 | [`80:9104`](../native-code/x1/x1-shared-809126.md) | `80:9104` | `001104` | 8/8 | 6 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:9107`](../native-code/x1/x1-shared-809126.md) | `80:9107` | `001107` | 8/8 | 6 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:9112`](../native-code/x1/x1-shared-809126.md) | `80:9112` | `001112` | 8/8 | 4 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:913B`](../native-code/x1/x1-shared-809126.md) | `80:913B` | `00113B` | 8/8 | 4 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:917C`](../native-code/x1/x1-shared-809126.md) | `80:917C` | `00117C` | 8/8 | 3 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:9195`](../native-code/x1/x1-shared-809126.md) | `80:9195` | `001195` | 8/8 | 3 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`80:91A7`](../native-code/x1/x1-shared-809126.md) | `80:91A7` | `0011A7` | 8/8 | 3 | — | Attract gameplay exit priority, post-restore random draw and short return |
| X1 | [`81:8151`](../native-code/x1/x1-shared-819fd7.md) | `81:8151` | `008151` | 8/8 | 3 | — | Fire Wave hold timer, synthetic Shot presses and an aliased decrement |
| X1 | [`81:81B9`](../native-code/x1/x1-shared-819fd7.md) | `81:81B9` | `0081B9` | 8/8 | 3 | — | Fire Wave hold timer, synthetic Shot presses and an aliased decrement |
| X1 | [`81:9FED`](../native-code/x1/x1-shared-819fd7.md) | `81:9FED` | `009FED` | 8/8 | 2 | — | Fire Wave hold timer, synthetic Shot presses and an aliased decrement |
| X1 | [`81:9FF7`](../native-code/x1/x1-shared-819fd7.md) | `81:9FF7` | `009FF7` | 8/8 | 2 | — | Fire Wave hold timer, synthetic Shot presses and an aliased decrement |
| X1 | [`80:DD78`](../native-code/x1/x1-event-0b.md) | `80:DD78` | `005D78` | 8/16 | 3 | — | Respawn marker admission, side test and retirement |
| X1 | [`80:F62D`](../native-code/x1/x1-event-0b.md) | `80:F62D` | `00762D` | 8/8 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`81:FF12`](../native-code/x1/x1-event-0b.md) | `81:FF12` | `00FF12` | 8/8 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`81:FF1C`](../native-code/x1/x1-event-0b.md) | `81:FF1C` | `00FF1C` | 8/8 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`81:FF35`](../native-code/x1/x1-event-0b.md) | `81:FF35` | `00FF35` | 16/8 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`81:FF4E`](../native-code/x1/x1-event-0b.md) | `81:FF4E` | `00FF4E` | 8/8 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`81:FF55`](../native-code/x1/x1-event-0b.md) | `81:FF55` | `00FF55` | 8/8 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`81:FF5B`](../native-code/x1/x1-event-0b.md) | `81:FF5B` | `00FF5B` | 8/8 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`82:807A`](../native-code/x1/x1-event-0b.md) | `82:807A` | `01007A` | 16/8 | 4 | — | Respawn marker admission, side test and retirement |
| X1 | [`82:8394`](../native-code/x1/x1-event-0b.md) | `82:8394` | `010394` | 8/16 | 2 | — | Respawn marker admission, side test and retirement |
| X1 | [`80:80AB`](../native-code/x1/x1-shared-808147.md) | `80:80AB` | `0000AB` | 8/8 | 2 | — | Cancel a scheduled worker by slot or seven-bit mask |
| X1 | [`80:80B5`](../native-code/x1/x1-shared-808147.md) | `80:80B5` | `0000B5` | 8/8 | 2 | — | Cancel a scheduled worker by slot or seven-bit mask |
| X1 | [`80:80DA`](../native-code/x1/x1-shared-80b301.md) | `80:80DA` | `0000DA` | 8/8 | 1 | — | Stage transfer lists, worker completion and VRAM queue publication |
| X1 | [`80:80E6`](../native-code/x1/x1-shared-80b301.md) | `80:80E6` | `0000E6` | 8/8 | 1 | — | Stage transfer lists, worker completion and VRAM queue publication |
| X1 | [`80:89C9`](../native-code/x1/x1-shared-80891b.md) | `80:89C9` | `0009C9` | 8/8 | 1 | — | Transition display reset, direct-page aliases and deferred register writes |
| X1 | [`80:8973`](../native-code/x1/x1-shared-80891b.md) | `80:8973` | `000973` | 8/8 | 1 | — | Transition display reset, direct-page aliases and deferred register writes |
| X1 | [`80:8982`](../native-code/x1/x1-shared-80c8db.md) | `80:8982` | `000982` | 8/8 | 1 | — | Pause armor overlay selection and record lifetime |
| X1 | [`80:898C`](../native-code/x1/x1-shared-80c8db.md) | `80:898C` | `00098C` | 8/8 | 1 | — | Pause armor overlay selection and record lifetime |
| X1 | [`80:8168`](../native-code/x1/x1-shared-80c2ff.md) | `80:8168` | `000168` | 8/8 | 3 | — | Stage Select HDMA address updates and the four channel records |
| X1 | [`80:8177`](../native-code/x1/x1-shared-80c2ff.md) | `80:8177` | `000177` | 8/8 | 3 | — | Stage Select HDMA address updates and the four channel records |
| X1 | [`81:818F`](../native-code/x1/x1-shared-818167.md) | `81:818F` | `00818F` | 8/8 | 2 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`81:8195`](../native-code/x1/x1-shared-818167.md) | `81:8195` | `008195` | 8/8 | 2 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`80:D85C`](../native-code/x1/x1-shared-80d902.md) | `80:D85C` | `00585C` | 8/16 | 2 | — | Sixteen reserved OAM entries, player HP segments and the idle HUD phase |
| X1 | [`80:D8A2`](../native-code/x1/x1-shared-80d902.md) | `80:D8A2` | `0058A2` | 8/16 | 2 | — | Sixteen reserved OAM entries, player HP segments and the idle HUD phase |
| X1 | [`82:E33B`](../native-code/x1/x1-sub-tanks.md) | `82:E33B` | `01633B` | 8/8 | 2 | — | Reserve ownership, recovery drops and pause transfer |
| X1 | [`82:E4CE`](../native-code/x1/x1-sub-tanks.md) | `82:E4CE` | `0164CE` | 8/8 | 2 | — | Reserve ownership, recovery drops and pause transfer |
| X1 | [`82:E561`](../native-code/x1/x1-sub-tanks.md) | `82:E561` | `016561` | 8/8 | 2 | — | Reserve ownership, recovery drops and pause transfer |
| X1 | [`82:E589`](../native-code/x1/x1-sub-tanks.md) | `82:E589` | `016589` | 8/8 | 2 | — | Reserve ownership, recovery drops and pause transfer |
| X1 | [`82:E5B8`](../native-code/x1/x1-sub-tanks.md) | `82:E5B8` | `0165B8` | 8/8 | 2 | — | Reserve ownership, recovery drops and pause transfer |
| X1 | [`81:9831`](../native-code/x1/x1-buster-charge.md) | `81:9831` | `009831` | 8/8 | 2 | — | Buster countdown, release requests and weapon slot admission |
| X1 | [`81:984C`](../native-code/x1/x1-buster-charge.md) | `81:984C` | `00984C` | 8/8 | 2 | — | Buster countdown, release requests and weapon slot admission |
| X1 | [`81:98CE`](../native-code/x1/x1-buster-charge.md) | `81:98CE` | `0098CE` | 8/8 | 2 | — | Buster countdown, release requests and weapon slot admission |

## Blizzard Buffalo wall impact and damage during the last hold

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:C8B8`](../native-code/x3/x3-shared-03c8b8.md) | `03:C8B8` | `01C8B8` | 8/8 | 8 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C8F0`](../native-code/x3/x3-shared-03c8b8.md) | `03:C8F0` | `01C8F0` | 8/8 | 8 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C910`](../native-code/x3/x3-shared-03c8b8.md) | `03:C910` | `01C910` | 8/8 | 8 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C921`](../native-code/x3/x3-shared-03c8b8.md) | `03:C921` | `01C921` | 8/8 | 2 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C995`](../native-code/x3/x3-shared-03c8b8.md) | `03:C995` | `01C995` | 8/8 | 2 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C9A1`](../native-code/x3/x3-shared-03c8b8.md) | `03:C9A1` | `01C9A1` | 8/8 | 2 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C9A2`](../native-code/x3/x3-shared-03c8b8.md) | `03:C9A2` | `01C9A2` | 8/8 | 2 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C9B1`](../native-code/x3/x3-shared-03c8b8.md) | `03:C9B1` | `01C9B1` | 8/8 | 2 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C9BE`](../native-code/x3/x3-shared-03c8b8.md) | `03:C9BE` | `01C9BE` | 8/8 | 3 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:C9DA`](../native-code/x3/x3-shared-03c8b8.md) | `03:C9DA` | `01C9DA` | 8/8 | 3 | — | Blizzard Buffalo, loading gate, approach and health clock |
| X3 | [`03:CAA7`](../native-code/x3/x3-shared-03caa7.md) | `03:CAA7` | `01CAA7` | 8/8 | 4 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CAB1`](../native-code/x3/x3-shared-03caa7.md) | `03:CAB1` | `01CAB1` | 8/8 | 4 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CAC2`](../native-code/x3/x3-shared-03caa7.md) | `03:CAC2` | `01CAC2` | 8/8 | 4 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CAD7`](../native-code/x3/x3-shared-03caa7.md) | `03:CAD7` | `01CAD7` | 8/8 | 1 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CADB`](../native-code/x3/x3-shared-03caa7.md) | `03:CADB` | `01CADB` | 8/8 | 2 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CADF`](../native-code/x3/x3-shared-03caa7.md) | `03:CADF` | `01CADF` | 8/8 | 3 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CEA2`](../native-code/x3/x3-shared-03caa7.md) | `03:CEA2` | `01CEA2` | 8/8 | 2 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CEE0`](../native-code/x3/x3-shared-03caa7.md) | `03:CEE0` | `01CEE0` | 8/8 | 1 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CEEC`](../native-code/x3/x3-shared-03caa7.md) | `03:CEEC` | `01CEEC` | 8/8 | 2 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CEF9`](../native-code/x3/x3-shared-03caa7.md) | `03:CEF9` | `01CEF9` | 8/8 | 2 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CF1C`](../native-code/x3/x3-shared-03caa7.md) | `03:CF1C` | `01CF1C` | 8/8 | 1 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CF46`](../native-code/x3/x3-shared-03caa7.md) | `03:CF46` | `01CF46` | 8/8 | 2 | — | Blizzard Buffalo, decisions before the second charge or grab |
| X3 | [`03:CB2E`](../native-code/x3/x3-shared-03cb75.md) | `03:CB2E` | `01CB2E` | 8/8 | 3 | — | Blizzard Buffalo, impact priority, charge recovery and later contact |
| X3 | [`03:CB3B`](../native-code/x3/x3-shared-03cb75.md) | `03:CB3B` | `01CB3B` | 8/8 | 2 | — | Blizzard Buffalo, impact priority, charge recovery and later contact |
| X3 | [`03:CB75`](../native-code/x3/x3-shared-03cb75.md) | `03:CB75` | `01CB75` | 8/8 | 3 | — | Blizzard Buffalo, impact priority, charge recovery and later contact |
| X3 | [`03:CB7C`](../native-code/x3/x3-shared-03cb75.md) | `03:CB7C` | `01CB7C` | 8/8 | 3 | — | Blizzard Buffalo, impact priority, charge recovery and later contact |
| X3 | [`03:CB8F`](../native-code/x3/x3-shared-03cb75.md) | `03:CB8F` | `01CB8F` | 8/8 | 2 | — | Blizzard Buffalo, impact priority, charge recovery and later contact |
| X3 | [`03:CBA2`](../native-code/x3/x3-shared-03cb75.md) | `03:CBA2` | `01CBA2` | 8/8 | 1 | — | Blizzard Buffalo, impact priority, charge recovery and later contact |
| X3 | [`03:CBBB`](../native-code/x3/x3-shared-03cbbb.md) | `03:CBBB` | `01CBBB` | 8/8 | 1 | — | Blizzard Buffalo, three throw attempts and the final wait |
| X3 | [`03:CBCA`](../native-code/x3/x3-shared-03cbbb.md) | `03:CBCA` | `01CBCA` | 8/8 | 1 | — | Blizzard Buffalo, three throw attempts and the final wait |
| X3 | [`03:CBF5`](../native-code/x3/x3-shared-03cbbb.md) | `03:CBF5` | `01CBF5` | 8/8 | 1 | — | Blizzard Buffalo, three throw attempts and the final wait |
| X3 | [`03:CC04`](../native-code/x3/x3-shared-03cbbb.md) | `03:CC04` | `01CC04` | 8/8 | 1 | — | Blizzard Buffalo, three throw attempts and the final wait |
| X3 | [`03:CC1B`](../native-code/x3/x3-shared-03cbbb.md) | `03:CC1B` | `01CC1B` | 8/8 | 1 | — | Blizzard Buffalo, three throw attempts and the final wait |

## Player recoil and contact recovery at a wall

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:F4B4`](../native-code/x2/x2-shared-07f4b4.md) | `07:F4B4` | `03F4B4` | 8/8 | 2 | — | Opening group members finish falling before the item slot is freed |
| X2 | [`07:F4D5`](../native-code/x2/x2-shared-07f4b4.md) | `07:F4D5` | `03F4D5` | 8/8 | 1 | — | Opening group members finish falling before the item slot is freed |
| X2 | [`08:9A1A`](../native-code/x2/x2-shared-089a1a.md) | `08:9A1A` | `041A1A` | 8/8 | 4 | — | Hurt recovery tests the old completion flag but current directional contact |
| X2 | [`08:9A4A`](../native-code/x2/x2-shared-089a1a.md) | `08:9A4A` | `041A4A` | 8/8 | 3 | — | Hurt recovery tests the old completion flag but current directional contact |
| X2 | [`08:9A61`](../native-code/x2/x2-shared-089a1a.md) | `08:9A61` | `041A61` | 8/8 | 3 | — | Hurt recovery tests the old completion flag but current directional contact |
| X2 | [`08:A76E`](../native-code/x2/x2-shared-08a76e.md) | `08:A76E` | `04276E` | 8/8 | 2 | — | Player wait integrates before the terminal clamp and defers loss of support |
| X2 | [`08:A78F`](../native-code/x2/x2-shared-08a76e.md) | `08:A78F` | `04278F` | 8/8 | 2 | — | Player wait integrates before the terminal clamp and defers loss of support |

## Hurt-state continuations and a bank 04 lookalike of the corridor event

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:8620`](../native-code/x3/x3-shared-04862b.md) | `04:8620` | `020620` | 8/8 | 2 | — | Hurt entry selects stock by weapon and exits into fall without a floor |
| X3 | [`04:862B`](../native-code/x3/x3-shared-04862b.md) | `04:862B` | `02062B` | 8/8 | 1 | — | Hurt entry selects stock by weapon and exits into fall without a floor |
| X3 | [`04:862F`](../native-code/x3/x3-shared-04862b.md) | `04:862F` | `02062F` | 8/8 | 2 | — | Hurt entry selects stock by weapon and exits into fall without a floor |
| X3 | [`04:868D`](../native-code/x3/x3-shared-04862b.md) | `04:868D` | `02068D` | 8/8 | 1 | — | Hurt entry selects stock by weapon and exits into fall without a floor |
| X3 | [`04:86A7`](../native-code/x3/x3-shared-04862b.md) | `04:86A7` | `0206A7` | 8/8 | 1 | — | Hurt entry selects stock by weapon and exits into fall without a floor |
| X3 | [`04:9CF7`](../native-code/x3/x3-shared-04862b.md) | `04:9CF7` | `021CF7` | 8/8 | 2 | — | Hurt entry selects stock by weapon and exits into fall without a floor |
| X3 | [`04:FF29`](../native-code/x3/x3-shared-04ff43.md) | `04:FF29` | `027F29` | 8/8 | 2 | — | A bank-04 corridor lookalike consumes its own return byte |
| X3 | [`04:FF43`](../native-code/x3/x3-shared-04ff43.md) | `04:FF43` | `027F43` | 8/8 | 1 | — | A bank-04 corridor lookalike consumes its own return byte |
| X3 | [`04:FF47`](../native-code/x3/x3-shared-04ff43.md) | `04:FF47` | `027F47` | 8/8 | 1 | — | A bank-04 corridor lookalike consumes its own return byte |
| X3 | [`04:FF59`](../native-code/x3/x3-shared-04ff43.md) | `04:FF59` | `027F59` | 8/8 | 1 | — | A bank-04 corridor lookalike consumes its own return byte |
| X3 | [`04:FF5D`](../native-code/x3/x3-shared-04ff43.md) | `04:FF5D` | `027F5D` | 8/8 | 1 | — | A bank-04 corridor lookalike consumes its own return byte |
| X3 | [`04:FF6E`](../native-code/x3/x3-shared-04ff43.md) | `04:FF6E` | `027F6E` | 16/8 | 1 | — | A bank-04 corridor lookalike consumes its own return byte |
| X3 | [`04:FF75`](../native-code/x3/x3-shared-04ff43.md) | `04:FF75` | `027F75` | 8/8 | 1 | — | A bank-04 corridor lookalike consumes its own return byte |
| X3 | [`04:FF9E`](../native-code/x3/x3-shared-04ff43.md) | `04:FF9E` | `027F9E` | 8/8 | 1 | — | A bank-04 corridor lookalike consumes its own return byte |

## Checkpoint seven and Rabbit Armor requests in scripted player actions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:B3A4`](../native-code/x2/x2-shared-08b3a4.md) | `08:B3A4` | `0433A4` | 8/8 | 1 | — | The Rabbit rider initializes the selected pose and advances it on the same pass |
| X2 | [`08:B3B2`](../native-code/x2/x2-shared-08b3a4.md) | `08:B3B2` | `0433B2` | 8/8 | 1 | — | The Rabbit rider initializes the selected pose and advances it on the same pass |
| X2 | [`08:B3B3`](../native-code/x2/x2-shared-08b3a4.md) | `08:B3B3` | `0433B3` | 8/8 | 1 | — | The Rabbit rider initializes the selected pose and advances it on the same pass |
| X2 | [`08:B3B4`](../native-code/x2/x2-shared-08b3a4.md) | `08:B3B4` | `0433B4` | 8/8 | 1 | — | The Rabbit rider initializes the selected pose and advances it on the same pass |
| X2 | [`08:B3B5`](../native-code/x2/x2-shared-08b3a4.md) | `08:B3B5` | `0433B5` | 8/8 | 1 | — | The Rabbit rider initializes the selected pose and advances it on the same pass |
| X2 | [`08:B5B4`](../native-code/x2/x2-shared-08b3a4.md) | `08:B5B4` | `0435B4` | 8/8 | 1 | — | The Rabbit rider initializes the selected pose and advances it on the same pass |
| X2 | [`08:B522`](../native-code/x2/x2-shared-08b522.md) | `08:B522` | `043522` | 8/8 | 2 | — | Stage five checkpoint seven replaces the running action before its local stop |
| X2 | [`08:B531`](../native-code/x2/x2-shared-08b522.md) | `08:B531` | `043531` | 8/8 | 1 | — | Stage five checkpoint seven replaces the running action before its local stop |
| X2 | [`08:B56F`](../native-code/x2/x2-shared-08b522.md) | `08:B56F` | `04356F` | 8/8 | 1 | — | Stage five checkpoint seven replaces the running action before its local stop |
| X2 | [`08:B57B`](../native-code/x2/x2-shared-08b522.md) | `08:B57B` | `04357B` | 8/8 | 1 | — | Stage five checkpoint seven replaces the running action before its local stop |
| X2 | [`08:B597`](../native-code/x2/x2-shared-08b522.md) | `08:B597` | `043597` | 8/8 | 2 | — | Stage five checkpoint seven replaces the running action before its local stop |
| X2 | [`08:B5B3`](../native-code/x2/x2-shared-08b522.md) | `08:B5B3` | `0435B3` | 8/8 | 2 | — | Stage five checkpoint seven replaces the running action before its local stop |

## Hyper Charge on the wall with a contested shot pool

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`04:AB15`](../native-code/x3/x3-shared-04ae9b.md) | `04:AB15` | `022B15` | 8/8 | 2 | — | Wall Hyper Charge restores the limit even after a failed launch |
| X3 | [`04:AD88`](../native-code/x3/x3-shared-04ae9b.md) | `04:AD88` | `022D88` | 8/8 | 4 | — | Wall Hyper Charge restores the limit even after a failed launch |
| X3 | [`04:AD9A`](../native-code/x3/x3-shared-04ae9b.md) | `04:AD9A` | `022D9A` | 8/8 | 4 | — | Wall Hyper Charge restores the limit even after a failed launch |
| X3 | [`04:AE6A`](../native-code/x3/x3-shared-04ae9b.md) | `04:AE6A` | `022E6A` | 8/8 | 5 | — | Wall Hyper Charge restores the limit even after a failed launch |
| X3 | [`04:AE73`](../native-code/x3/x3-shared-04ae9b.md) | `04:AE73` | `022E73` | 8/8 | 5 | — | Wall Hyper Charge restores the limit even after a failed launch |
| X3 | [`04:AE8E`](../native-code/x3/x3-shared-04ae9b.md) | `04:AE8E` | `022E8E` | 8/8 | 5 | — | Wall Hyper Charge restores the limit even after a failed launch |
| X3 | [`04:AE9B`](../native-code/x3/x3-shared-04ae9b.md) | `04:AE9B` | `022E9B` | 8/8 | 5 | — | Wall Hyper Charge restores the limit even after a failed launch |

## X1 Bomb Been right-edge admissions, projectile-before-carrier reuse and terrain probes

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:D24D`](../native-code/x1/x1-actor-19.md) | `80:D24D` | `00524D` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`80:D257`](../native-code/x1/x1-actor-19.md) | `80:D257` | `005257` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`80:D271`](../native-code/x1/x1-actor-19.md) | `80:D271` | `005271` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`80:D556`](../native-code/x1/x1-actor-19.md) | `80:D556` | `005556` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`80:FA44`](../native-code/x1/x1-actor-19.md) | `80:FA44` | `007A44` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9F4B`](../native-code/x1/x1-actor-19.md) | `82:9F4B` | `011F4B` | 8/8 | 5 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9F50`](../native-code/x1/x1-actor-19.md) | `82:9F50` | `011F50` | 8/8 | 5 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9F86`](../native-code/x1/x1-actor-19.md) | `82:9F86` | `011F86` | 8/8 | 5 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9FA7`](../native-code/x1/x1-actor-19.md) | `82:9FA7` | `011FA7` | 16/8 | 5 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9FBE`](../native-code/x1/x1-actor-19.md) | `82:9FBE` | `011FBE` | 16/8 | 5 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9FC9`](../native-code/x1/x1-actor-19.md) | `82:9FC9` | `011FC9` | 8/8 | 5 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9FDD`](../native-code/x1/x1-actor-19.md) | `82:9FDD` | `011FDD` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:9FFC`](../native-code/x1/x1-actor-19.md) | `82:9FFC` | `011FFC` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A0B5`](../native-code/x1/x1-actor-19.md) | `82:A0B5` | `0120B5` | 8/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A0B9`](../native-code/x1/x1-actor-19.md) | `82:A0B9` | `0120B9` | 16/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A0C0`](../native-code/x1/x1-actor-19.md) | `82:A0C0` | `0120C0` | 16/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A0CA`](../native-code/x1/x1-actor-19.md) | `82:A0CA` | `0120CA` | 16/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A0AC`](../native-code/x1/x1-actor-19.md) | `82:A0AC` | `0120AC` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A007`](../native-code/x1/x1-actor-19.md) | `82:A007` | `012007` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A02D`](../native-code/x1/x1-actor-19.md) | `82:A02D` | `01202D` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A039`](../native-code/x1/x1-actor-19.md) | `82:A039` | `012039` | 8/8 | 4 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A041`](../native-code/x1/x1-actor-19.md) | `82:A041` | `012041` | 8/16 | 4 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A043`](../native-code/x1/x1-actor-19.md) | `82:A043` | `012043` | 8/16 | 4 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A056`](../native-code/x1/x1-actor-19.md) | `82:A056` | `012056` | 16/16 | 4 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A05F`](../native-code/x1/x1-actor-19.md) | `82:A05F` | `01205F` | 16/16 | 4 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A071`](../native-code/x1/x1-actor-19.md) | `82:A071` | `012071` | 8/8 | 4 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A075`](../native-code/x1/x1-actor-19.md) | `82:A075` | `012075` | 8/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A07D`](../native-code/x1/x1-actor-19.md) | `82:A07D` | `01207D` | 8/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:A08A`](../native-code/x1/x1-actor-19.md) | `82:A08A` | `01208A` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`80:D4A3`](../native-code/x1/x1-actor-19.md) | `80:D4A3` | `0054A3` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`80:D4F9`](../native-code/x1/x1-actor-19.md) | `80:D4F9` | `0054F9` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`80:F82B`](../native-code/x1/x1-actor-19.md) | `80:F82B` | `00782B` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8C4C`](../native-code/x1/x1-actor-19.md) | `82:8C4C` | `010C4C` | 8/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8C5B`](../native-code/x1/x1-actor-19.md) | `82:8C5B` | `010C5B` | 8/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8C7D`](../native-code/x1/x1-actor-19.md) | `82:8C7D` | `010C7D` | 16/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8C8D`](../native-code/x1/x1-actor-19.md) | `82:8C8D` | `010C8D` | 16/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8C9B`](../native-code/x1/x1-actor-19.md) | `82:8C9B` | `010C9B` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8CA5`](../native-code/x1/x1-actor-19.md) | `82:8CA5` | `010CA5` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8CA9`](../native-code/x1/x1-actor-19.md) | `82:8CA9` | `010CA9` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8CCB`](../native-code/x1/x1-actor-19.md) | `82:8CCB` | `010CCB` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8CE1`](../native-code/x1/x1-actor-19.md) | `82:8CE1` | `010CE1` | 8/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D02`](../native-code/x1/x1-actor-19.md) | `82:8D02` | `010D02` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D0B`](../native-code/x1/x1-actor-19.md) | `82:8D0B` | `010D0B` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D18`](../native-code/x1/x1-actor-19.md) | `82:8D18` | `010D18` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D41`](../native-code/x1/x1-actor-19.md) | `82:8D41` | `010D41` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D4A`](../native-code/x1/x1-actor-19.md) | `82:8D4A` | `010D4A` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D57`](../native-code/x1/x1-actor-19.md) | `82:8D57` | `010D57` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D67`](../native-code/x1/x1-actor-19.md) | `82:8D67` | `010D67` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D6B`](../native-code/x1/x1-actor-19.md) | `82:8D6B` | `010D6B` | 8/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:8D8A`](../native-code/x1/x1-actor-19.md) | `82:8D8A` | `010D8A` | 16/8 | 3 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:83A3`](../native-code/x1/x1-actor-19.md) | `82:83A3` | `0103A3` | 8/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`84:92BB`](../native-code/x1/x1-terrain-motion.md) | `84:92BB` | `0212BB` | 8/16 | 2 | — | Conveyor floor correction and horizontal collision recheck |
| X1 | [`84:92CA`](../native-code/x1/x1-terrain-motion.md) | `84:92CA` | `0212CA` | 8/16 | 2 | — | Conveyor floor correction and horizontal collision recheck |
| X1 | [`84:92D5`](../native-code/x1/x1-terrain-motion.md) | `84:92D5` | `0212D5` | 8/16 | 2 | — | Conveyor floor correction and horizontal collision recheck |
| X1 | [`84:92E5`](../native-code/x1/x1-terrain-motion.md) | `84:92E5` | `0212E5` | 8/16 | 2 | — | Conveyor floor correction and horizontal collision recheck |
| X1 | [`84:92E9`](../native-code/x1/x1-terrain-motion.md) | `84:92E9` | `0212E9` | 8/16 | 2 | — | Conveyor floor correction and horizontal collision recheck |

## Overdrive Ostrich volley, turn around and first landing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:EEBD`](../native-code/x2/x2-shared-08eebd.md) | `08:EEBD` | `046EBD` | 8/8 | 2 | — | Overdrive Ostrich checks facing once, aims later and advances the landing pose immediately |
| X2 | [`08:EEEE`](../native-code/x2/x2-shared-08eebd.md) | `08:EEEE` | `046EEE` | 8/8 | 1 | — | Overdrive Ostrich checks facing once, aims later and advances the landing pose immediately |
| X2 | [`08:EF8C`](../native-code/x2/x2-shared-08eebd.md) | `08:EF8C` | `046F8C` | 8/8 | 1 | — | Overdrive Ostrich checks facing once, aims later and advances the landing pose immediately |

## Earth Commander rotor loss, projectile allocation and mirrored contact offsets

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`07:9C54`](../native-code/x3/x3-actor-earth-commander.md) | `07:9C54` | `039C54` | 8/16 | 4 | — | Earth Commander rotor loss, landing probes and wall reversal |
| X3 | [`07:9C56`](../native-code/x3/x3-actor-earth-commander.md) | `07:9C56` | `039C56` | 8/16 | 4 | — | Earth Commander rotor loss, landing probes and wall reversal |
| X3 | [`07:9D04`](../native-code/x3/x3-actor-earth-commander.md) | `07:9D04` | `039D04` | 8/16 | 4 | — | Earth Commander rotor loss, landing probes and wall reversal |
| X3 | [`07:9D19`](../native-code/x3/x3-actor-earth-commander.md) | `07:9D19` | `039D19` | 8/8 | 4 | — | Earth Commander rotor loss, landing probes and wall reversal |
| X3 | [`07:9D1D`](../native-code/x3/x3-actor-earth-commander.md) | `07:9D1D` | `039D1D` | 8/16 | 4 | — | Earth Commander rotor loss, landing probes and wall reversal |
| X3 | [`07:9D62`](../native-code/x3/x3-actor-earth-commander.md) | `07:9D62` | `039D62` | 8/16 | 4 | — | Earth Commander rotor loss, landing probes and wall reversal |
| X3 | [`04:EC1E`](../native-code/x3/x3-pool-f8d8-04.md) | `04:EC1E` | `026C1E` | 8/8 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:EC5D`](../native-code/x3/x3-pool-f8d8-04.md) | `04:EC5D` | `026C5D` | 8/8 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:EC79`](../native-code/x3/x3-pool-f8d8-04.md) | `04:EC79` | `026C79` | 8/8 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:ECBC`](../native-code/x3/x3-pool-f8d8-04.md) | `04:ECBC` | `026CBC` | 8/8 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:ECDA`](../native-code/x3/x3-pool-f8d8-04.md) | `04:ECDA` | `026CDA` | 8/8 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:ED17`](../native-code/x3/x3-pool-f8d8-04.md) | `04:ED17` | `026D17` | 8/8 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:ED33`](../native-code/x3/x3-pool-f8d8-04.md) | `04:ED33` | `026D33` | 8/8 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:ED4F`](../native-code/x3/x3-pool-f8d8-04.md) | `04:ED4F` | `026D4F` | 8/16 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:CB31`](../native-code/x3/x3-pool-f8d8-04.md) | `04:CB31` | `024B31` | 8/16 | 2 | — | Earth Commander paired arcs and parent-relative motion |
| X3 | [`04:CB3A`](../native-code/x3/x3-pool-f8d8-04.md) | `04:CB3A` | `024B3A` | 8/16 | 2 | — | Earth Commander paired arcs and parent-relative motion |

## Overdrive Ostrich blade lifetimes and slot residue through the next volley

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`08:EDDE`](../native-code/x2/x2-shared-08edde.md) | `08:EDDE` | `046DDE` | 8/8 | 2 | — | Overdrive Ostrich single blade turn, release preparation and recovery |
| X2 | [`08:EE0F`](../native-code/x2/x2-shared-08edde.md) | `08:EE0F` | `046E0F` | 8/8 | 2 | — | Overdrive Ostrich single blade turn, release preparation and recovery |
| X2 | [`08:EE27`](../native-code/x2/x2-shared-08edde.md) | `08:EE27` | `046E27` | 8/8 | 2 | — | Overdrive Ostrich single blade turn, release preparation and recovery |
| X2 | [`08:EE79`](../native-code/x2/x2-shared-08edde.md) | `08:EE79` | `046E79` | 8/8 | 2 | — | Overdrive Ostrich single blade turn, release preparation and recovery |
| X2 | [`08:EE9B`](../native-code/x2/x2-shared-08edde.md) | `08:EE9B` | `046E9B` | 8/8 | 2 | — | Overdrive Ostrich single blade turn, release preparation and recovery |
| X2 | [`08:FB12`](../native-code/x2/x2-shared-08fb12.md) | `08:FB12` | `047B12` | 8/8 | 2 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FB26`](../native-code/x2/x2-shared-08fb12.md) | `08:FB26` | `047B26` | 8/8 | 2 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FB82`](../native-code/x2/x2-shared-08fb12.md) | `08:FB82` | `047B82` | 8/8 | 2 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FB95`](../native-code/x2/x2-shared-08fb12.md) | `08:FB95` | `047B95` | 8/8 | 2 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FBBF`](../native-code/x2/x2-shared-08fb12.md) | `08:FBBF` | `047BBF` | 8/8 | 3 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FBCF`](../native-code/x2/x2-shared-08fb12.md) | `08:FBCF` | `047BCF` | 8/8 | 2 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FBF2`](../native-code/x2/x2-shared-08fb12.md) | `08:FBF2` | `047BF2` | 8/8 | 2 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FC0C`](../native-code/x2/x2-shared-08fb12.md) | `08:FC0C` | `047C0C` | 8/8 | 1 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FC2E`](../native-code/x2/x2-shared-08fb12.md) | `08:FC2E` | `047C2E` | 8/8 | 1 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FD0D`](../native-code/x2/x2-shared-08fb12.md) | `08:FD0D` | `047D0D` | 8/8 | 3 | — | Overdrive Ostrich single blade steering, signed projection and retirement |
| X2 | [`08:FC4B`](../native-code/x2/x2-shared-08fc4b.md) | `08:FC4B` | `047C4B` | 8/8 | 3 | — | Overdrive Ostrich five-blade rise, column assignment, impact and reuse |
| X2 | [`08:FC94`](../native-code/x2/x2-shared-08fc4b.md) | `08:FC94` | `047C94` | 8/8 | 3 | — | Overdrive Ostrich five-blade rise, column assignment, impact and reuse |
| X2 | [`08:FCD5`](../native-code/x2/x2-shared-08fc4b.md) | `08:FCD5` | `047CD5` | 8/8 | 2 | — | Overdrive Ostrich five-blade rise, column assignment, impact and reuse |
| X2 | [`08:FCFA`](../native-code/x2/x2-shared-08fc4b.md) | `08:FCFA` | `047CFA` | 8/8 | 2 | — | Overdrive Ostrich five-blade rise, column assignment, impact and reuse |
| X2 | [`08:FD04`](../native-code/x2/x2-shared-08fc4b.md) | `08:FD04` | `047D04` | 8/8 | 2 | — | Overdrive Ostrich five-blade rise, column assignment, impact and reuse |

## Cap and Kaiser Sigma damage windows, Saber pulses and buster re-entry

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:953B`](../native-code/x3/x3-shared-05953b.md) | `05:953B` | `02953B` | 8/8 | 5 | — | Cap and Kaiser Sigma damage rows and scan rearming |
| X3 | [`05:9B6F`](../native-code/x3/x3-shared-05953b.md) | `05:9B6F` | `029B6F` | 8/8 | 4 | — | Cap and Kaiser Sigma damage rows and scan rearming |
| X3 | [`05:9579`](../native-code/x3/x3-shared-05953b.md) | `05:9579` | `029579` | 8/8 | 5 | — | Cap and Kaiser Sigma damage rows and scan rearming |
| X3 | [`04:CFEC`](../native-code/x3/x3-shared-05953b.md) | `04:CFEC` | `024FEC` | 8/16 | 2 | — | Cap and Kaiser Sigma damage rows and scan rearming |

## X1 highway camera admission ordering and simultaneous Bomb Been projectile reuse

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:DBB0`](../native-code/x1/x1-proximity.md) | `80:DBB0` | `005BB0` | 16/8 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DBDF`](../native-code/x1/x1-proximity.md) | `80:DBDF` | `005BDF` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DC2D`](../native-code/x1/x1-proximity.md) | `80:DC2D` | `005C2D` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DC49`](../native-code/x1/x1-proximity.md) | `80:DC49` | `005C49` | 8/8 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DCA5`](../native-code/x1/x1-proximity.md) | `80:DCA5` | `005CA5` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DD07`](../native-code/x1/x1-proximity.md) | `80:DD07` | `005D07` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DD29`](../native-code/x1/x1-proximity.md) | `80:DD29` | `005D29` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DD3C`](../native-code/x1/x1-proximity.md) | `80:DD3C` | `005D3C` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DD6A`](../native-code/x1/x1-proximity.md) | `80:DD6A` | `005D6A` | 8/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DDAA`](../native-code/x1/x1-proximity.md) | `80:DDAA` | `005DAA` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DDAD`](../native-code/x1/x1-proximity.md) | `80:DDAD` | `005DAD` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:DDC8`](../native-code/x1/x1-proximity.md) | `80:DDC8` | `005DC8` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:82AC`](../native-code/x1/x1-proximity.md) | `82:82AC` | `0102AC` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:8321`](../native-code/x1/x1-proximity.md) | `82:8321` | `010321` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:833B`](../native-code/x1/x1-proximity.md) | `82:833B` | `01033B` | 16/16 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:806E`](../native-code/x1/x1-proximity.md) | `82:806E` | `01006E` | 8/8 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:8082`](../native-code/x1/x1-proximity.md) | `82:8082` | `010082` | 16/8 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:8089`](../native-code/x1/x1-proximity.md) | `82:8089` | `010089` | 16/8 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:808C`](../native-code/x1/x1-proximity.md) | `82:808C` | `01008C` | 16/8 | 4 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:8387`](../native-code/x1/x1-proximity.md) | `82:8387` | `010387` | 8/8 | 1 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`82:8398`](../native-code/x1/x1-proximity.md) | `82:8398` | `010398` | 8/16 | 1 | — | Event ownership, four slot pools and proximity retirement |
| X1 | [`80:D203`](../native-code/x1/x1-event-dispatch.md) | `80:D203` | `005203` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D285`](../native-code/x1/x1-event-dispatch.md) | `80:D285` | `005285` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D28A`](../native-code/x1/x1-event-dispatch.md) | `80:D28A` | `00528A` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D28D`](../native-code/x1/x1-event-dispatch.md) | `80:D28D` | `00528D` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D290`](../native-code/x1/x1-event-dispatch.md) | `80:D290` | `005290` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D29D`](../native-code/x1/x1-event-dispatch.md) | `80:D29D` | `00529D` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D2AA`](../native-code/x1/x1-event-dispatch.md) | `80:D2AA` | `0052AA` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D2B2`](../native-code/x1/x1-event-dispatch.md) | `80:D2B2` | `0052B2` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:D3C4`](../native-code/x1/x1-event-dispatch.md) | `80:D3C4` | `0053C4` | 8/8 | 3 | — | Type 2 slot dispatch, retirement and camera admission |
| X1 | [`80:9A96`](../native-code/x1/x1-life-cycle.md) | `80:9A96` | `001A96` | 8/8 | 3 | — | Heart capacity, death completion and spare lives |
| X1 | [`80:9A9A`](../native-code/x1/x1-life-cycle.md) | `80:9A9A` | `001A9A` | 8/8 | 3 | — | Heart capacity, death completion and spare lives |
| X1 | [`80:9A9D`](../native-code/x1/x1-life-cycle.md) | `80:9A9D` | `001A9D` | 8/8 | 3 | — | Heart capacity, death completion and spare lives |
| X1 | [`81:8208`](../native-code/x1/x1-camera-scroll.md) | `81:8208` | `008208` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`81:820B`](../native-code/x1/x1-camera-scroll.md) | `81:820B` | `00820B` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`81:8211`](../native-code/x1/x1-camera-scroll.md) | `81:8211` | `008211` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`81:8217`](../native-code/x1/x1-camera-scroll.md) | `81:8217` | `008217` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`81:821D`](../native-code/x1/x1-camera-scroll.md) | `81:821D` | `00821D` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DDF1`](../native-code/x1/x1-camera-scroll.md) | `80:DDF1` | `005DF1` | 8/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DDFB`](../native-code/x1/x1-camera-scroll.md) | `80:DDFB` | `005DFB` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE12`](../native-code/x1/x1-camera-scroll.md) | `80:DE12` | `005E12` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE15`](../native-code/x1/x1-camera-scroll.md) | `80:DE15` | `005E15` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE1C`](../native-code/x1/x1-camera-scroll.md) | `80:DE1C` | `005E1C` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE1E`](../native-code/x1/x1-camera-scroll.md) | `80:DE1E` | `005E1E` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE2F`](../native-code/x1/x1-camera-scroll.md) | `80:DE2F` | `005E2F` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE4A`](../native-code/x1/x1-camera-scroll.md) | `80:DE4A` | `005E4A` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE53`](../native-code/x1/x1-camera-scroll.md) | `80:DE53` | `005E53` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE56`](../native-code/x1/x1-camera-scroll.md) | `80:DE56` | `005E56` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE66`](../native-code/x1/x1-camera-scroll.md) | `80:DE66` | `005E66` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE69`](../native-code/x1/x1-camera-scroll.md) | `80:DE69` | `005E69` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE6C`](../native-code/x1/x1-camera-scroll.md) | `80:DE6C` | `005E6C` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE6F`](../native-code/x1/x1-camera-scroll.md) | `80:DE6F` | `005E6F` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE72`](../native-code/x1/x1-camera-scroll.md) | `80:DE72` | `005E72` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE75`](../native-code/x1/x1-camera-scroll.md) | `80:DE75` | `005E75` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DE94`](../native-code/x1/x1-camera-scroll.md) | `80:DE94` | `005E94` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DEB3`](../native-code/x1/x1-camera-scroll.md) | `80:DEB3` | `005EB3` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DEBA`](../native-code/x1/x1-camera-scroll.md) | `80:DEBA` | `005EBA` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DEC5`](../native-code/x1/x1-camera-scroll.md) | `80:DEC5` | `005EC5` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:DED2`](../native-code/x1/x1-camera-scroll.md) | `80:DED2` | `005ED2` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:E0F4`](../native-code/x1/x1-camera-scroll.md) | `80:E0F4` | `0060F4` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:E118`](../native-code/x1/x1-camera-scroll.md) | `80:E118` | `006118` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:E134`](../native-code/x1/x1-camera-scroll.md) | `80:E134` | `006134` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:E160`](../native-code/x1/x1-camera-scroll.md) | `80:E160` | `006160` | 16/8 | 3 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`80:E1CB`](../native-code/x1/x1-camera-scroll.md) | `80:E1CB` | `0061CB` | 16/8 | 4 | — | Foreground camera follow, player clipping and four delayed scroll limits |
| X1 | [`82:83A5`](../native-code/x1/x1-actor-19.md) | `82:83A5` | `0103A5` | 16/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`82:83AB`](../native-code/x1/x1-actor-19.md) | `82:83AB` | `0103AB` | 16/8 | 2 | — | Bomb Been carrier decisions, salvo and bomb fuse |
| X1 | [`81:813C`](../native-code/x1/x1-shared-818167.md) | `81:813C` | `00813C` | 8/8 | 3 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`81:813E`](../native-code/x1/x1-shared-818167.md) | `81:813E` | `00813E` | 8/8 | 3 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`81:8140`](../native-code/x1/x1-shared-818167.md) | `81:8140` | `008140` | 8/8 | 3 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`81:8191`](../native-code/x1/x1-shared-818167.md) | `81:8191` | `008191` | 8/8 | 3 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`81:8193`](../native-code/x1/x1-shared-818167.md) | `81:8193` | `008193` | 8/8 | 3 | — | Player post-action sample, breath, image request and facing publication |
| X1 | [`80:D27E`](../native-code/x1/x1-water-surface.md) | `80:D27E` | `00527E` | 8/8 | 3 | — | Player submersion, surface marker edges and bubble allocation |
| X1 | [`81:9D5D`](../native-code/x1/x1-water-surface.md) | `81:9D5D` | `009D5D` | 8/8 | 3 | — | Player submersion, surface marker edges and bubble allocation |
| X1 | [`81:9D6A`](../native-code/x1/x1-water-surface.md) | `81:9D6A` | `009D6A` | 8/8 | 3 | — | Player submersion, surface marker edges and bubble allocation |
| X1 | [`81:9D6F`](../native-code/x1/x1-water-surface.md) | `81:9D6F` | `009D6F` | 8/8 | 3 | — | Player submersion, surface marker edges and bubble allocation |
| X1 | [`80:E559`](../native-code/x1/x1-interrupts.md) | `80:E559` | `006559` | 8/8 | 3 | — | Native NMI, IRQ acknowledgements and three frame counters |
| X1 | [`81:829C`](../native-code/x1/x1-player-states.md) | `81:829C` | `00829C` | 8/8 | 3 | — | Player phase dispatch, retained floor contact and landing priority |
| X1 | [`81:829E`](../native-code/x1/x1-player-states.md) | `81:829E` | `00829E` | 8/8 | 3 | — | Player phase dispatch, retained floor contact and landing priority |
| X1 | [`81:8403`](../native-code/x1/x1-player-states.md) | `81:8403` | `008403` | 8/8 | 3 | — | Player phase dispatch, retained floor contact and landing priority |
| X1 | [`81:840C`](../native-code/x1/x1-player-states.md) | `81:840C` | `00840C` | 8/8 | 3 | — | Player phase dispatch, retained floor contact and landing priority |
| X1 | [`81:8446`](../native-code/x1/x1-player-states.md) | `81:8446` | `008446` | 8/8 | 3 | — | Player phase dispatch, retained floor contact and landing priority |

## Cap Sigma shield interception, jump timing and return to the low-health attack

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:95EC`](../native-code/x3/x3-shared-0595ec.md) | `05:95EC` | `0295EC` | 8/8 | 3 | — | Cap Sigma ground volley and projectile capacity |
| X3 | [`05:95C2`](../native-code/x3/x3-shared-0595ec.md) | `05:95C2` | `0295C2` | 8/8 | 4 | — | Cap Sigma ground volley and projectile capacity |
| X3 | [`05:983A`](../native-code/x3/x3-shared-0595ec.md) | `05:983A` | `02983A` | 8/8 | 4 | — | Cap Sigma ground volley and projectile capacity |
| X3 | [`05:9677`](../native-code/x3/x3-shared-059677.md) | `05:9677` | `029677` | 8/8 | 3 | — | Cap Sigma jump windows, landing and airborne launch latch |
| X3 | [`05:9679`](../native-code/x3/x3-shared-059677.md) | `05:9679` | `029679` | 8/8 | 3 | — | Cap Sigma jump windows, landing and airborne launch latch |
| X3 | [`05:967E`](../native-code/x3/x3-shared-059677.md) | `05:967E` | `02967E` | 8/8 | 2 | — | Cap Sigma jump windows, landing and airborne launch latch |
| X3 | [`05:97FC`](../native-code/x3/x3-shared-059677.md) | `05:97FC` | `0297FC` | 8/8 | 3 | — | Cap Sigma jump windows, landing and airborne launch latch |
| X3 | [`04:E5C6`](../native-code/x3/x3-shared-04e5c6.md) | `04:E5C6` | `0265C6` | 8/16 | 2 | — | Cap Sigma shield interception and both throw paths |
| X3 | [`05:96FF`](../native-code/x3/x3-shared-04e5c6.md) | `05:96FF` | `0296FF` | 8/8 | 2 | — | Cap Sigma shield interception and both throw paths |

## Charged Crystal Hunter release, slowdown and scanline buffers

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`00:98D6`](../native-code/x2/x2-pool-f90d-10.md) | `00:98D6` | `0018D6` | 8/8 | 1 | — | Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries |
| X2 | [`01:9CEE`](../native-code/x2/x2-pool-f90d-10.md) | `01:9CEE` | `009CEE` | 8/8 | 4 | — | Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries |
| X2 | [`01:9D20`](../native-code/x2/x2-pool-f90d-10.md) | `01:9D20` | `009D20` | 16/16 | 4 | — | Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries |
| X2 | [`01:9D84`](../native-code/x2/x2-pool-f90d-10.md) | `01:9D84` | `009D84` | 16/16 | 4 | — | Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries |
| X2 | [`01:9DD0`](../native-code/x2/x2-pool-f90d-10.md) | `01:9DD0` | `009DD0` | 16/16 | 4 | — | Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries |
| X2 | [`01:9EC2`](../native-code/x2/x2-pool-f90d-10.md) | `01:9EC2` | `009EC2` | 16/8 | 4 | — | Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries |
| X2 | [`00:CF03`](../native-code/x2/x2-pool-f9ea-07.md) | `00:CF03` | `004F03` | 8/8 | 1 | — | Spin Wheel dust allocation, commands and release |
| X2 | [`2A:C193`](../native-code/x2/x2-pool-f9ea-01.md) | `2A:C193` | `154193` | 8/8 | 2 | — | Charge particle allocation, phase gates and exact counter transitions |

## X1 highway carrier bounds, linked delivery capacity and paired portrait reads

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:96FF`](../native-code/x1/x1-actor-3c.md) | `88:96FF` | `0416FF` | 8/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`88:979B`](../native-code/x1/x1-actor-3c.md) | `88:979B` | `04179B` | 8/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`83:EF00`](../native-code/x1/x1-actor-3c.md) | `83:EF00` | `01EF00` | 8/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`87:ABA3`](../native-code/x1/x1-actor-3c.md) | `87:ABA3` | `03ABA3` | 8/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`87:ABAE`](../native-code/x1/x1-actor-3c.md) | `87:ABAE` | `03ABAE` | 8/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`88:97A0`](../native-code/x1/x1-actor-3c.md) | `88:97A0` | `0417A0` | 8/16 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`88:97AE`](../native-code/x1/x1-actor-3c.md) | `88:97AE` | `0417AE` | 8/16 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`88:97B7`](../native-code/x1/x1-actor-3c.md) | `88:97B7` | `0417B7` | 8/16 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`83:EF05`](../native-code/x1/x1-actor-3c.md) | `83:EF05` | `01EF05` | 8/16 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`83:EF13`](../native-code/x1/x1-actor-3c.md) | `83:EF13` | `01EF13` | 8/16 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`83:EF1C`](../native-code/x1/x1-actor-3c.md) | `83:EF1C` | `01EF1C` | 8/16 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`87:ABC3`](../native-code/x1/x1-actor-3c.md) | `87:ABC3` | `03ABC3` | 16/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`87:ABCF`](../native-code/x1/x1-actor-3c.md) | `87:ABCF` | `03ABCF` | 16/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`87:ABE4`](../native-code/x1/x1-actor-3c.md) | `87:ABE4` | `03ABE4` | 8/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`87:ABEE`](../native-code/x1/x1-actor-3c.md) | `87:ABEE` | `03ABEE` | 8/8 | 1 | — | Dialogue portrait allocation and cue-driven variants |
| X1 | [`80:F63C`](../native-code/x1/x1-actor-1a.md) | `80:F63C` | `00763C` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB2F`](../native-code/x1/x1-actor-1a.md) | `82:FB2F` | `017B2F` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB51`](../native-code/x1/x1-actor-1a.md) | `82:FB51` | `017B51` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`80:FA49`](../native-code/x1/x1-actor-1a.md) | `80:FA49` | `007A49` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:93A4`](../native-code/x1/x1-actor-1a.md) | `88:93A4` | `0413A4` | 8/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:93AF`](../native-code/x1/x1-actor-1a.md) | `88:93AF` | `0413AF` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:93BA`](../native-code/x1/x1-actor-1a.md) | `88:93BA` | `0413BA` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:93FC`](../native-code/x1/x1-actor-1a.md) | `88:93FC` | `0413FC` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9402`](../native-code/x1/x1-actor-1a.md) | `88:9402` | `041402` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9415`](../native-code/x1/x1-actor-1a.md) | `88:9415` | `041415` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:941B`](../native-code/x1/x1-actor-1a.md) | `88:941B` | `04141B` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9439`](../native-code/x1/x1-actor-1a.md) | `88:9439` | `041439` | 8/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:94A5`](../native-code/x1/x1-actor-1a.md) | `88:94A5` | `0414A5` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:94B3`](../native-code/x1/x1-actor-1a.md) | `88:94B3` | `0414B3` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:94CC`](../native-code/x1/x1-actor-1a.md) | `88:94CC` | `0414CC` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:94F8`](../native-code/x1/x1-actor-1a.md) | `88:94F8` | `0414F8` | 8/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9503`](../native-code/x1/x1-actor-1a.md) | `88:9503` | `041503` | 16/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:950C`](../native-code/x1/x1-actor-1a.md) | `88:950C` | `04150C` | 16/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9511`](../native-code/x1/x1-actor-1a.md) | `88:9511` | `041511` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9524`](../native-code/x1/x1-actor-1a.md) | `88:9524` | `041524` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9528`](../native-code/x1/x1-actor-1a.md) | `88:9528` | `041528` | 8/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:954D`](../native-code/x1/x1-actor-1a.md) | `88:954D` | `04154D` | 8/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:96E3`](../native-code/x1/x1-actor-1a.md) | `88:96E3` | `0416E3` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:970E`](../native-code/x1/x1-actor-1a.md) | `88:970E` | `04170E` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9719`](../native-code/x1/x1-actor-1a.md) | `88:9719` | `041719` | 16/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:973D`](../native-code/x1/x1-actor-1a.md) | `88:973D` | `04173D` | 16/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`80:D55D`](../native-code/x1/x1-actor-1a.md) | `80:D55D` | `00555D` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB40`](../native-code/x1/x1-actor-1a.md) | `82:FB40` | `017B40` | 16/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB46`](../native-code/x1/x1-actor-1a.md) | `82:FB46` | `017B46` | 16/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB4B`](../native-code/x1/x1-actor-1a.md) | `82:FB4B` | `017B4B` | 16/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB50`](../native-code/x1/x1-actor-1a.md) | `82:FB50` | `017B50` | 16/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB59`](../native-code/x1/x1-actor-1a.md) | `82:FB59` | `017B59` | 8/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB5B`](../native-code/x1/x1-actor-1a.md) | `82:FB5B` | `017B5B` | 8/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB5F`](../native-code/x1/x1-actor-1a.md) | `82:FB5F` | `017B5F` | 8/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`82:FB69`](../native-code/x1/x1-actor-1a.md) | `82:FB69` | `017B69` | 8/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:944E`](../native-code/x1/x1-actor-1a.md) | `88:944E` | `04144E` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:94D6`](../native-code/x1/x1-actor-1a.md) | `88:94D6` | `0414D6` | 16/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:94E8`](../native-code/x1/x1-actor-1a.md) | `88:94E8` | `0414E8` | 16/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:94EB`](../native-code/x1/x1-actor-1a.md) | `88:94EB` | `0414EB` | 16/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:951D`](../native-code/x1/x1-actor-1a.md) | `88:951D` | `04151D` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:952A`](../native-code/x1/x1-actor-1a.md) | `88:952A` | `04152A` | 8/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:953F`](../native-code/x1/x1-actor-1a.md) | `88:953F` | `04153F` | 16/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9548`](../native-code/x1/x1-actor-1a.md) | `88:9548` | `041548` | 16/16 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9702`](../native-code/x1/x1-actor-1a.md) | `88:9702` | `041702` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9706`](../native-code/x1/x1-actor-1a.md) | `88:9706` | `041706` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9713`](../native-code/x1/x1-actor-1a.md) | `88:9713` | `041713` | 8/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:972D`](../native-code/x1/x1-actor-1a.md) | `88:972D` | `04172D` | 16/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:9738`](../native-code/x1/x1-actor-1a.md) | `88:9738` | `041738` | 16/8 | 2 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`88:974B`](../native-code/x1/x1-actor-1a.md) | `88:974B` | `04174B` | 16/8 | 1 | — | Intro carrier activation, vehicle drops and passenger return |
| X1 | [`80:FA1C`](../native-code/x1/x1-actor-11.md) | `80:FA1C` | `007A1C` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`80:FA21`](../native-code/x1/x1-actor-11.md) | `80:FA21` | `007A21` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`80:FA4E`](../native-code/x1/x1-actor-11.md) | `80:FA4E` | `007A4E` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D541`](../native-code/x1/x1-actor-11.md) | `81:D541` | `00D541` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D54F`](../native-code/x1/x1-actor-11.md) | `81:D54F` | `00D54F` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D5B8`](../native-code/x1/x1-actor-11.md) | `81:D5B8` | `00D5B8` | 16/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D5BC`](../native-code/x1/x1-actor-11.md) | `81:D5BC` | `00D5BC` | 16/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D5D1`](../native-code/x1/x1-actor-11.md) | `81:D5D1` | `00D5D1` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D60F`](../native-code/x1/x1-actor-11.md) | `81:D60F` | `00D60F` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D613`](../native-code/x1/x1-actor-11.md) | `81:D613` | `00D613` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D61C`](../native-code/x1/x1-actor-11.md) | `81:D61C` | `00D61C` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D621`](../native-code/x1/x1-actor-11.md) | `81:D621` | `00D621` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D655`](../native-code/x1/x1-actor-11.md) | `81:D655` | `00D655` | 8/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D660`](../native-code/x1/x1-actor-11.md) | `81:D660` | `00D660` | 8/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D665`](../native-code/x1/x1-actor-11.md) | `81:D665` | `00D665` | 8/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D688`](../native-code/x1/x1-actor-11.md) | `81:D688` | `00D688` | 16/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D6AE`](../native-code/x1/x1-actor-11.md) | `81:D6AE` | `00D6AE` | 8/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D6BE`](../native-code/x1/x1-actor-11.md) | `81:D6BE` | `00D6BE` | 8/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D6C1`](../native-code/x1/x1-actor-11.md) | `81:D6C1` | `00D6C1` | 8/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D6E1`](../native-code/x1/x1-actor-11.md) | `81:D6E1` | `00D6E1` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D6F3`](../native-code/x1/x1-actor-11.md) | `81:D6F3` | `00D6F3` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D73C`](../native-code/x1/x1-actor-11.md) | `81:D73C` | `00D73C` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D78F`](../native-code/x1/x1-actor-11.md) | `81:D78F` | `00D78F` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D7CA`](../native-code/x1/x1-actor-11.md) | `81:D7CA` | `00D7CA` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D7EA`](../native-code/x1/x1-actor-11.md) | `81:D7EA` | `00D7EA` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DA86`](../native-code/x1/x1-actor-11.md) | `81:DA86` | `00DA86` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DAB8`](../native-code/x1/x1-actor-11.md) | `81:DAB8` | `00DAB8` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DAF2`](../native-code/x1/x1-actor-11.md) | `81:DAF2` | `00DAF2` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DB05`](../native-code/x1/x1-actor-11.md) | `81:DB05` | `00DB05` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DB23`](../native-code/x1/x1-actor-11.md) | `81:DB23` | `00DB23` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DB3A`](../native-code/x1/x1-actor-11.md) | `81:DB3A` | `00DB3A` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DBF5`](../native-code/x1/x1-actor-11.md) | `81:DBF5` | `00DBF5` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DBFF`](../native-code/x1/x1-actor-11.md) | `81:DBFF` | `00DBFF` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DC32`](../native-code/x1/x1-actor-11.md) | `81:DC32` | `00DC32` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DC3C`](../native-code/x1/x1-actor-11.md) | `81:DC3C` | `00DC3C` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DC6E`](../native-code/x1/x1-actor-11.md) | `81:DC6E` | `00DC6E` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DC76`](../native-code/x1/x1-actor-11.md) | `81:DC76` | `00DC76` | 8/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DCC0`](../native-code/x1/x1-actor-11.md) | `81:DCC0` | `00DCC0` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DD1D`](../native-code/x1/x1-actor-11.md) | `81:DD1D` | `00DD1D` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DD3B`](../native-code/x1/x1-actor-11.md) | `81:DD3B` | `00DD3B` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DD48`](../native-code/x1/x1-actor-11.md) | `81:DD48` | `00DD48` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DD57`](../native-code/x1/x1-actor-11.md) | `81:DD57` | `00DD57` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DD72`](../native-code/x1/x1-actor-11.md) | `81:DD72` | `00DD72` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DD81`](../native-code/x1/x1-actor-11.md) | `81:DD81` | `00DD81` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DDCB`](../native-code/x1/x1-actor-11.md) | `81:DDCB` | `00DDCB` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DDD0`](../native-code/x1/x1-actor-11.md) | `81:DDD0` | `00DDD0` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DDDB`](../native-code/x1/x1-actor-11.md) | `81:DDDB` | `00DDDB` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DDF5`](../native-code/x1/x1-actor-11.md) | `81:DDF5` | `00DDF5` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:DE0C`](../native-code/x1/x1-actor-11.md) | `81:DE0C` | `00DE0C` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D5FB`](../native-code/x1/x1-actor-11.md) | `81:D5FB` | `00D5FB` | 8/8 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |
| X1 | [`81:D6B4`](../native-code/x1/x1-actor-11.md) | `81:D6B4` | `00D6B4` | 16/16 | 1 | — | Road Attacker slot relocation, shell ownership and damage phases |

## Tile index viewer, redraw grants, button priority and the adjacent arithmetic helpers

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:CF3E`](../native-code/x1/x1-shared-80ceb0.md) | `80:CF3E` | `004F3E` | 8/8 | 1 | — | Scaled integer distance and the different timers derived from it |
| X1 | [`80:CF50`](../native-code/x1/x1-shared-80cf65.md) | `80:CF50` | `004F50` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:CF65`](../native-code/x1/x1-shared-80cf65.md) | `80:CF65` | `004F65` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:CFC5`](../native-code/x1/x1-shared-80cf65.md) | `80:CFC5` | `004FC5` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:CFE4`](../native-code/x1/x1-shared-80cf65.md) | `80:CFE4` | `004FE4` | 16/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:CFEB`](../native-code/x1/x1-shared-80cf65.md) | `80:CFEB` | `004FEB` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D004`](../native-code/x1/x1-shared-80cf65.md) | `80:D004` | `005004` | 8/8 | 1 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D005`](../native-code/x1/x1-shared-80cf65.md) | `80:D005` | `005005` | 8/8 | 2 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D013`](../native-code/x1/x1-shared-80cf65.md) | `80:D013` | `005013` | 16/8 | 2 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D018`](../native-code/x1/x1-shared-80cf65.md) | `80:D018` | `005018` | 16/8 | 2 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D035`](../native-code/x1/x1-shared-80cf65.md) | `80:D035` | `005035` | 8/8 | 2 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D043`](../native-code/x1/x1-shared-80cf65.md) | `80:D043` | `005043` | 16/8 | 2 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D04A`](../native-code/x1/x1-shared-80cf65.md) | `80:D04A` | `00504A` | 8/8 | 1 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D052`](../native-code/x1/x1-shared-80cf65.md) | `80:D052` | `005052` | 8/8 | 1 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D058`](../native-code/x1/x1-shared-80cf65.md) | `80:D058` | `005058` | 8/8 | 1 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D060`](../native-code/x1/x1-shared-80cf65.md) | `80:D060` | `005060` | 8/8 | 1 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D06C`](../native-code/x1/x1-shared-80cf65.md) | `80:D06C` | `00506C` | 8/8 | 1 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D0A1`](../native-code/x1/x1-shared-80cf65.md) | `80:D0A1` | `0050A1` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D0D3`](../native-code/x1/x1-shared-80cf65.md) | `80:D0D3` | `0050D3` | 8/8 | 1 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D0E9`](../native-code/x1/x1-shared-80cf65.md) | `80:D0E9` | `0050E9` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D16D`](../native-code/x1/x1-shared-80cf65.md) | `80:D16D` | `00516D` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D190`](../native-code/x1/x1-shared-80cf65.md) | `80:D190` | `005190` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D1B9`](../native-code/x1/x1-shared-80cf65.md) | `80:D1B9` | `0051B9` | 16/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D1D6`](../native-code/x1/x1-shared-80cf65.md) | `80:D1D6` | `0051D6` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D1DE`](../native-code/x1/x1-shared-80cf65.md) | `80:D1DE` | `0051DE` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X1 | [`80:D1E6`](../native-code/x1/x1-shared-80cf65.md) | `80:D1E6` | `0051E6` | 8/8 | 4 | — | Tile index viewer, edge priority and four queue grants per grid |
| X2 | [`00:CCDF`](../native-code/x2/x2-shared-00cc51.md) | `00:CCDF` | `004CDF` | 16/16 | 1 | — | Crystal Snail dive distance, scaled squares and strict trial bound |

## Kaiser Sigma traversal, attack countdown and projectile acknowledgement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:9C9D`](../native-code/x3/x3-shared-059c9d.md) | `05:9C9D` | `029C9D` | 8/8 | 1 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9B55`](../native-code/x3/x3-shared-059c9d.md) | `05:9B55` | `029B55` | 8/8 | 9 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9BBC`](../native-code/x3/x3-shared-059c9d.md) | `05:9BBC` | `029BBC` | 8/8 | 4 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9C08`](../native-code/x3/x3-shared-059c9d.md) | `05:9C08` | `029C08` | 8/8 | 2 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9C20`](../native-code/x3/x3-shared-059c9d.md) | `05:9C20` | `029C20` | 8/8 | 1 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9C38`](../native-code/x3/x3-shared-059c9d.md) | `05:9C38` | `029C38` | 8/8 | 1 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9C4C`](../native-code/x3/x3-shared-059c9d.md) | `05:9C4C` | `029C4C` | 8/8 | 1 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9C70`](../native-code/x3/x3-shared-059c9d.md) | `05:9C70` | `029C70` | 8/8 | 1 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9CBF`](../native-code/x3/x3-shared-059c9d.md) | `05:9CBF` | `029CBF` | 8/8 | 2 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9CF2`](../native-code/x3/x3-shared-059c9d.md) | `05:9CF2` | `029CF2` | 8/8 | 2 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`07:8ED2`](../native-code/x3/x3-shared-059c9d.md) | `07:8ED2` | `038ED2` | 8/8 | 9 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`07:8EFC`](../native-code/x3/x3-shared-059c9d.md) | `07:8EFC` | `038EFC` | 8/8 | 9 | — | Kaiser Sigma traversal, landing and response from the linked part |
| X3 | [`05:9CF7`](../native-code/x3/x3-shared-059d04.md) | `05:9CF7` | `029CF7` | 8/8 | 4 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9D04`](../native-code/x3/x3-shared-059d04.md) | `05:9D04` | `029D04` | 8/8 | 2 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9D13`](../native-code/x3/x3-shared-059d04.md) | `05:9D13` | `029D13` | 8/8 | 2 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9D2C`](../native-code/x3/x3-shared-059d04.md) | `05:9D2C` | `029D2C` | 8/8 | 2 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9D33`](../native-code/x3/x3-shared-059d04.md) | `05:9D33` | `029D33` | 8/8 | 2 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9D43`](../native-code/x3/x3-shared-059d04.md) | `05:9D43` | `029D43` | 8/8 | 3 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9D62`](../native-code/x3/x3-shared-059d04.md) | `05:9D62` | `029D62` | 8/8 | 1 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9D87`](../native-code/x3/x3-shared-059d04.md) | `05:9D87` | `029D87` | 8/8 | 1 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9EF9`](../native-code/x3/x3-shared-059d04.md) | `05:9EF9` | `029EF9` | 8/8 | 3 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9F10`](../native-code/x3/x3-shared-059d04.md) | `05:9F10` | `029F10` | 8/8 | 9 | — | Kaiser Sigma burst selection, projectile contention and window wait |
| X3 | [`05:9F62`](../native-code/x3/x3-shared-059d04.md) | `05:9F62` | `029F62` | 8/8 | 4 | — | Kaiser Sigma burst selection, projectile contention and window wait |

## Drill Waying shaft limits, impact and delayed removal

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`08:C461`](../native-code/x3/x3-shared-08c461.md) | `08:C461` | `044461` | 8/8 | 1 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`07:F0F8`](../native-code/x3/x3-shared-08c461.md) | `07:F0F8` | `03F0F8` | 8/8 | 4 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C349`](../native-code/x3/x3-shared-08c461.md) | `08:C349` | `044349` | 8/8 | 2 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C375`](../native-code/x3/x3-shared-08c461.md) | `08:C375` | `044375` | 8/8 | 4 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C392`](../native-code/x3/x3-shared-08c461.md) | `08:C392` | `044392` | 8/8 | 1 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C443`](../native-code/x3/x3-shared-08c461.md) | `08:C443` | `044443` | 8/8 | 4 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C45B`](../native-code/x3/x3-shared-08c461.md) | `08:C45B` | `04445B` | 8/16 | 1 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C46E`](../native-code/x3/x3-shared-08c461.md) | `08:C46E` | `04446E` | 8/8 | 4 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C51F`](../native-code/x3/x3-shared-08c461.md) | `08:C51F` | `04451F` | 8/8 | 1 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C607`](../native-code/x3/x3-shared-08c461.md) | `08:C607` | `044607` | 8/8 | 1 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C72E`](../native-code/x3/x3-shared-08c461.md) | `08:C72E` | `04472E` | 8/8 | 4 | — | Drill Waying bit retention after two ordered weapon hits |
| X3 | [`08:C582`](../native-code/x3/x3-shared-08c582.md) | `08:C582` | `044582` | 16/16 | 3 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C526`](../native-code/x3/x3-shared-08c582.md) | `08:C526` | `044526` | 8/8 | 4 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C541`](../native-code/x3/x3-shared-08c582.md) | `08:C541` | `044541` | 8/8 | 4 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C56A`](../native-code/x3/x3-shared-08c582.md) | `08:C56A` | `04456A` | 8/8 | 4 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C592`](../native-code/x3/x3-shared-08c582.md) | `08:C592` | `044592` | 16/16 | 4 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C595`](../native-code/x3/x3-shared-08c582.md) | `08:C595` | `044595` | 8/8 | 2 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C59F`](../native-code/x3/x3-shared-08c582.md) | `08:C59F` | `04459F` | 8/8 | 3 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C5B0`](../native-code/x3/x3-shared-08c582.md) | `08:C5B0` | `0445B0` | 8/8 | 3 | — | Drill Waying shaft extension and the last usable descriptor |
| X3 | [`08:C5C5`](../native-code/x3/x3-shared-08c582.md) | `08:C5C5` | `0445C5` | 16/8 | 3 | — | Drill Waying shaft extension and the last usable descriptor |

## Stage 05 scanner captures, Raider Killer and actor order

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:C1F7`](../native-code/x2/x2-actor-3d.md) | `03:C1F7` | `01C1F7` | 8/8 | 3 | — | Stage 05 scanner chain and capture count |
| X2 | [`03:C223`](../native-code/x2/x2-actor-3d.md) | `03:C223` | `01C223` | 8/8 | 2 | — | Stage 05 scanner chain and capture count |
| X2 | [`03:C3CB`](../native-code/x2/x2-actor-3d.md) | `03:C3CB` | `01C3CB` | 8/8 | 1 | — | Stage 05 scanner chain and capture count |
| X2 | [`03:C41E`](../native-code/x2/x2-actor-3d.md) | `03:C41E` | `01C41E` | 8/16 | 1 | — | Stage 05 scanner chain and capture count |
| X2 | [`03:C52B`](../native-code/x2/x2-actor-3d.md) | `03:C52B` | `01C52B` | 8/8 | 3 | — | Stage 05 scanner chain and capture count |
| X2 | [`03:C614`](../native-code/x2/x2-pool-f59a-14.md) | `03:C614` | `01C614` | 8/8 | 4 | — | Targeting Scanner assembly and dispersal through type 0 ID $14 |
| X2 | [`03:C694`](../native-code/x2/x2-pool-f59a-14.md) | `03:C694` | `01C694` | 16/8 | 4 | — | Targeting Scanner assembly and dispersal through type 0 ID $14 |
| X2 | [`03:C6C0`](../native-code/x2/x2-pool-f59a-14.md) | `03:C6C0` | `01C6C0` | 8/16 | 2 | — | Targeting Scanner assembly and dispersal through type 0 ID $14 |
| X2 | [`03:C72A`](../native-code/x2/x2-actor-43.md) | `03:C72A` | `01C72A` | 8/8 | 2 | — | Raider Killer introduction and scanner fragment handshake |
| X2 | [`03:C776`](../native-code/x2/x2-actor-43.md) | `03:C776` | `01C776` | 8/8 | 2 | — | Raider Killer introduction and scanner fragment handshake |
| X2 | [`03:9EA7`](../native-code/x2/x2-actor-33.md) | `03:9EA7` | `019EA7` | 8/8 | 1 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:9FF7`](../native-code/x2/x2-actor-33.md) | `03:9FF7` | `019FF7` | 8/16 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A152`](../native-code/x2/x2-actor-33.md) | `03:A152` | `01A152` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A18B`](../native-code/x2/x2-actor-33.md) | `03:A18B` | `01A18B` | 8/8 | 1 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A1D8`](../native-code/x2/x2-actor-33.md) | `03:A1D8` | `01A1D8` | 8/8 | 1 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A519`](../native-code/x2/x2-actor-33.md) | `03:A519` | `01A519` | 8/8 | 1 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:DF4E`](../native-code/x2/x2-pool-fa37-15.md) | `03:DF4E` | `01DF4E` | 8/8 | 1 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:DFAF`](../native-code/x2/x2-pool-fa37-15.md) | `03:DFAF` | `01DFAF` | 8/8 | 1 | — | Raider Killer projectiles, their four variants and the scanner counter |

## X1 Sea Attacker group timing, surface effect, body forms and player contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:F641`](../native-code/x1/x1-event-0f.md) | `80:F641` | `007641` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FB6D`](../native-code/x1/x1-event-0f.md) | `82:FB6D` | `017B6D` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FB85`](../native-code/x1/x1-event-0f.md) | `82:FB85` | `017B85` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FB97`](../native-code/x1/x1-event-0f.md) | `82:FB97` | `017B97` | 8/8 | 3 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBA0`](../native-code/x1/x1-event-0f.md) | `82:FBA0` | `017BA0` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBAD`](../native-code/x1/x1-event-0f.md) | `82:FBAD` | `017BAD` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBBD`](../native-code/x1/x1-event-0f.md) | `82:FBBD` | `017BBD` | 8/8 | 3 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBC3`](../native-code/x1/x1-event-0f.md) | `82:FBC3` | `017BC3` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBDD`](../native-code/x1/x1-event-0f.md) | `82:FBDD` | `017BDD` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBEC`](../native-code/x1/x1-event-0f.md) | `82:FBEC` | `017BEC` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBED`](../native-code/x1/x1-event-0f.md) | `82:FBED` | `017BED` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBF6`](../native-code/x1/x1-event-0f.md) | `82:FBF6` | `017BF6` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBFA`](../native-code/x1/x1-event-0f.md) | `82:FBFA` | `017BFA` | 8/16 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC28`](../native-code/x1/x1-event-0f.md) | `82:FC28` | `017C28` | 8/16 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC38`](../native-code/x1/x1-event-0f.md) | `82:FC38` | `017C38` | 8/8 | 3 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC41`](../native-code/x1/x1-event-0f.md) | `82:FC41` | `017C41` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC69`](../native-code/x1/x1-event-0f.md) | `82:FC69` | `017C69` | 16/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC6E`](../native-code/x1/x1-event-0f.md) | `82:FC6E` | `017C6E` | 16/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC73`](../native-code/x1/x1-event-0f.md) | `82:FC73` | `017C73` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC7D`](../native-code/x1/x1-event-0f.md) | `82:FC7D` | `017C7D` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC7E`](../native-code/x1/x1-event-0f.md) | `82:FC7E` | `017C7E` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`80:F4C2`](../native-code/x1/x1-event-0f.md) | `80:F4C2` | `0074C2` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EE62`](../native-code/x1/x1-event-0f.md) | `82:EE62` | `016E62` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EE6D`](../native-code/x1/x1-event-0f.md) | `82:EE6D` | `016E6D` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EE91`](../native-code/x1/x1-event-0f.md) | `82:EE91` | `016E91` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EEB9`](../native-code/x1/x1-event-0f.md) | `82:EEB9` | `016EB9` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EED5`](../native-code/x1/x1-event-0f.md) | `82:EED5` | `016ED5` | 8/8 | 1 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EED9`](../native-code/x1/x1-event-0f.md) | `82:EED9` | `016ED9` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBCB`](../native-code/x1/x1-event-0f.md) | `82:FBCB` | `017BCB` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBD1`](../native-code/x1/x1-event-0f.md) | `82:FBD1` | `017BD1` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBD5`](../native-code/x1/x1-event-0f.md) | `82:FBD5` | `017BD5` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBD9`](../native-code/x1/x1-event-0f.md) | `82:FBD9` | `017BD9` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBE1`](../native-code/x1/x1-event-0f.md) | `82:FBE1` | `017BE1` | 8/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FBF1`](../native-code/x1/x1-event-0f.md) | `82:FBF1` | `017BF1` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC02`](../native-code/x1/x1-event-0f.md) | `82:FC02` | `017C02` | 8/16 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC08`](../native-code/x1/x1-event-0f.md) | `82:FC08` | `017C08` | 16/16 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC19`](../native-code/x1/x1-event-0f.md) | `82:FC19` | `017C19` | 8/16 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC21`](../native-code/x1/x1-event-0f.md) | `82:FC21` | `017C21` | 8/16 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC4F`](../native-code/x1/x1-event-0f.md) | `82:FC4F` | `017C4F` | 16/8 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC84`](../native-code/x1/x1-event-0f.md) | `82:FC84` | `017C84` | 8/16 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:FC93`](../native-code/x1/x1-event-0f.md) | `82:FC93` | `017C93` | 8/16 | 5 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EEBD`](../native-code/x1/x1-event-0f.md) | `82:EEBD` | `016EBD` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EEC0`](../native-code/x1/x1-event-0f.md) | `82:EEC0` | `016EC0` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EECC`](../native-code/x1/x1-event-0f.md) | `82:EECC` | `016ECC` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EED2`](../native-code/x1/x1-event-0f.md) | `82:EED2` | `016ED2` | 8/8 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`82:EF04`](../native-code/x1/x1-event-0f.md) | `82:EF04` | `016F04` | 16/16 | 4 | — | Sea Attacker groups and the rising preparation effect |
| X1 | [`80:FA53`](../native-code/x1/x1-actor-sea-attacker.md) | `80:FA53` | `007A53` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A189`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A189` | `012189` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A1B2`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A1B2` | `0121B2` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A1D5`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A1D5` | `0121D5` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A206`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A206` | `012206` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A210`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A210` | `012210` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A221`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A221` | `012221` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A232`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A232` | `012232` | 8/8 | 3 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A254`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A254` | `012254` | 8/8 | 3 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A260`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A260` | `012260` | 8/8 | 3 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A282`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A282` | `012282` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A2A7`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A2A7` | `0122A7` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A2BE`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A2BE` | `0122BE` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A2E0`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A2E0` | `0122E0` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A2FF`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A2FF` | `0122FF` | 16/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A30B`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A30B` | `01230B` | 16/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A31A`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A31A` | `01231A` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A324`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A324` | `012324` | 8/8 | 1 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`87:A3EC`](../native-code/x1/x1-actor-sea-attacker.md) | `87:A3EC` | `03A3EC` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`87:A3FE`](../native-code/x1/x1-actor-sea-attacker.md) | `87:A3FE` | `03A3FE` | 16/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`87:A42E`](../native-code/x1/x1-actor-sea-attacker.md) | `87:A42E` | `03A42E` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`87:A433`](../native-code/x1/x1-actor-sea-attacker.md) | `87:A433` | `03A433` | 16/8 | 1 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:80B4`](../native-code/x1/x1-actor-sea-attacker.md) | `82:80B4` | `0100B4` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:80D9`](../native-code/x1/x1-actor-sea-attacker.md) | `82:80D9` | `0100D9` | 16/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:810B`](../native-code/x1/x1-actor-sea-attacker.md) | `82:810B` | `01010B` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:8135`](../native-code/x1/x1-actor-sea-attacker.md) | `82:8135` | `010135` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`84:9B43`](../native-code/x1/x1-actor-sea-attacker.md) | `84:9B43` | `021B43` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`84:9B6D`](../native-code/x1/x1-actor-sea-attacker.md) | `84:9B6D` | `021B6D` | 8/16 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`84:9B03`](../native-code/x1/x1-actor-sea-attacker.md) | `84:9B03` | `021B03` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`84:9B3E`](../native-code/x1/x1-actor-sea-attacker.md) | `84:9B3E` | `021B3E` | 8/16 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:827D`](../native-code/x1/x1-actor-sea-attacker.md) | `82:827D` | `01027D` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A18E`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A18E` | `01218E` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A1B8`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A1B8` | `0121B8` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A1BE`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A1BE` | `0121BE` | 8/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A1F7`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A1F7` | `0121F7` | 16/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A21C`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A21C` | `01221C` | 16/8 | 3 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A223`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A223` | `012223` | 16/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A229`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A229` | `012229` | 16/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A241`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A241` | `012241` | 16/8 | 3 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A27D`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A27D` | `01227D` | 16/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A291`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A291` | `012291` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A2AB`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A2AB` | `0122AB` | 8/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A315`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A315` | `012315` | 16/8 | 3 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:A31C`](../native-code/x1/x1-actor-sea-attacker.md) | `82:A31C` | `01231C` | 16/8 | 2 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`82:8141`](../native-code/x1/x1-actor-sea-attacker.md) | `82:8141` | `010141` | 16/8 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`84:9B1F`](../native-code/x1/x1-actor-sea-attacker.md) | `84:9B1F` | `021B1F` | 8/16 | 4 | — | Sea Attacker movement, hit response and queue selection |
| X1 | [`84:9B25`](../native-code/x1/x1-actor-sea-attacker.md) | `84:9B25` | `021B25` | 8/16 | 1 | — | Sea Attacker movement, hit response and queue selection |

## Raider Killer charge gates, linked shot and split emitter

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:A0FB`](../native-code/x2/x2-actor-33.md) | `03:A0FB` | `01A0FB` | 8/8 | 1 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A219`](../native-code/x2/x2-actor-33.md) | `03:A219` | `01A219` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A23A`](../native-code/x2/x2-actor-33.md) | `03:A23A` | `01A23A` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A241`](../native-code/x2/x2-actor-33.md) | `03:A241` | `01A241` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A308`](../native-code/x2/x2-actor-33.md) | `03:A308` | `01A308` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A321`](../native-code/x2/x2-actor-33.md) | `03:A321` | `01A321` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A326`](../native-code/x2/x2-actor-33.md) | `03:A326` | `01A326` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A3D1`](../native-code/x2/x2-actor-33.md) | `03:A3D1` | `01A3D1` | 8/8 | 2 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A3FA`](../native-code/x2/x2-actor-33.md) | `03:A3FA` | `01A3FA` | 8/8 | 1 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A410`](../native-code/x2/x2-actor-33.md) | `03:A410` | `01A410` | 8/8 | 3 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:A41E`](../native-code/x2/x2-actor-33.md) | `03:A41E` | `01A41E` | 8/16 | 3 | — | Raider Killer room lock and scanner-dependent attacks |
| X2 | [`03:DFCA`](../native-code/x2/x2-pool-fa37-15.md) | `03:DFCA` | `01DFCA` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:DFD9`](../native-code/x2/x2-pool-fa37-15.md) | `03:DFD9` | `01DFD9` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:DFFA`](../native-code/x2/x2-pool-fa37-15.md) | `03:DFFA` | `01DFFA` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E024`](../native-code/x2/x2-pool-fa37-15.md) | `03:E024` | `01E024` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E048`](../native-code/x2/x2-pool-fa37-15.md) | `03:E048` | `01E048` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E058`](../native-code/x2/x2-pool-fa37-15.md) | `03:E058` | `01E058` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E062`](../native-code/x2/x2-pool-fa37-15.md) | `03:E062` | `01E062` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E08D`](../native-code/x2/x2-pool-fa37-15.md) | `03:E08D` | `01E08D` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E0A3`](../native-code/x2/x2-pool-fa37-15.md) | `03:E0A3` | `01E0A3` | 8/8 | 1 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E0A8`](../native-code/x2/x2-pool-fa37-15.md) | `03:E0A8` | `01E0A8` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E0BE`](../native-code/x2/x2-pool-fa37-15.md) | `03:E0BE` | `01E0BE` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E110`](../native-code/x2/x2-pool-fa37-15.md) | `03:E110` | `01E110` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E133`](../native-code/x2/x2-pool-fa37-15.md) | `03:E133` | `01E133` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E145`](../native-code/x2/x2-pool-fa37-15.md) | `03:E145` | `01E145` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E151`](../native-code/x2/x2-pool-fa37-15.md) | `03:E151` | `01E151` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E196`](../native-code/x2/x2-pool-fa37-15.md) | `03:E196` | `01E196` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E1A5`](../native-code/x2/x2-pool-fa37-15.md) | `03:E1A5` | `01E1A5` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E1B1`](../native-code/x2/x2-pool-fa37-15.md) | `03:E1B1` | `01E1B1` | 8/16 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E1BA`](../native-code/x2/x2-pool-fa37-15.md) | `03:E1BA` | `01E1BA` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |
| X2 | [`03:E1F0`](../native-code/x2/x2-pool-fa37-15.md) | `03:E1F0` | `01E1F0` | 8/8 | 2 | — | Raider Killer projectiles, their four variants and the scanner counter |

## Blast Hornet launch, wing allocation and tracker lock

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`08:A2FA`](../native-code/x3/x3-shared-08a2fa.md) | `08:A2FA` | `0422FA` | 8/8 | 4 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A112`](../native-code/x3/x3-shared-08a2fa.md) | `08:A112` | `042112` | 8/8 | 5 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A125`](../native-code/x3/x3-shared-08a2fa.md) | `08:A125` | `042125` | 8/8 | 5 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A1DA`](../native-code/x3/x3-shared-08a2fa.md) | `08:A1DA` | `0421DA` | 8/8 | 5 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A1EA`](../native-code/x3/x3-shared-08a2fa.md) | `08:A1EA` | `0421EA` | 8/8 | 5 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A2EB`](../native-code/x3/x3-shared-08a2fa.md) | `08:A2EB` | `0422EB` | 8/8 | 5 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A312`](../native-code/x3/x3-shared-08a2fa.md) | `08:A312` | `042312` | 8/8 | 5 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A343`](../native-code/x3/x3-shared-08a2fa.md) | `08:A343` | `042343` | 16/8 | 1 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A354`](../native-code/x3/x3-shared-08a2fa.md) | `08:A354` | `042354` | 8/8 | 2 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A385`](../native-code/x3/x3-shared-08a2fa.md) | `08:A385` | `042385` | 8/8 | 5 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A39A`](../native-code/x3/x3-shared-08a2fa.md) | `08:A39A` | `04239A` | 8/8 | 2 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A4F1`](../native-code/x3/x3-shared-08a2fa.md) | `08:A4F1` | `0424F1` | 8/8 | 3 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`08:A527`](../native-code/x3/x3-shared-08a2fa.md) | `08:A527` | `042527` | 8/8 | 3 | — | Blast Hornet tracker display clock, target lock and expiry |
| X3 | [`39:9C96`](../native-code/x3/x3-shared-399c96.md) | `39:9C96` | `1C9C96` | 8/8 | 3 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9CE1`](../native-code/x3/x3-shared-399c96.md) | `39:9CE1` | `1C9CE1` | 8/8 | 2 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9C74`](../native-code/x3/x3-shared-399c96.md) | `39:9C74` | `1C9C74` | 8/8 | 3 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9C7F`](../native-code/x3/x3-shared-399c96.md) | `39:9C7F` | `1C9C7F` | 8/8 | 3 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9C8D`](../native-code/x3/x3-shared-399c96.md) | `39:9C8D` | `1C9C8D` | 8/8 | 2 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9CC7`](../native-code/x3/x3-shared-399c96.md) | `39:9CC7` | `1C9CC7` | 8/8 | 2 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9CF4`](../native-code/x3/x3-shared-399c96.md) | `39:9CF4` | `1C9CF4` | 8/16 | 2 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D30`](../native-code/x3/x3-shared-399c96.md) | `39:9D30` | `1C9D30` | 8/8 | 2 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D49`](../native-code/x3/x3-shared-399c96.md) | `39:9D49` | `1C9D49` | 8/8 | 2 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D5E`](../native-code/x3/x3-shared-399c96.md) | `39:9D5E` | `1C9D5E` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D69`](../native-code/x3/x3-shared-399c96.md) | `39:9D69` | `1C9D69` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D72`](../native-code/x3/x3-shared-399c96.md) | `39:9D72` | `1C9D72` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D7B`](../native-code/x3/x3-shared-399c96.md) | `39:9D7B` | `1C9D7B` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D82`](../native-code/x3/x3-shared-399c96.md) | `39:9D82` | `1C9D82` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9D8F`](../native-code/x3/x3-shared-399c96.md) | `39:9D8F` | `1C9D8F` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9DA0`](../native-code/x3/x3-shared-399c96.md) | `39:9DA0` | `1C9DA0` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9DB5`](../native-code/x3/x3-shared-399c96.md) | `39:9DB5` | `1C9DB5` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:9DD1`](../native-code/x3/x3-shared-399c96.md) | `39:9DD1` | `1C9DD1` | 8/8 | 1 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:A242`](../native-code/x3/x3-shared-399c96.md) | `39:A242` | `1CA242` | 8/16 | 6 | — | Blast Hornet admission, wing allocation and the final refill interval |
| X3 | [`39:A245`](../native-code/x3/x3-shared-399c96.md) | `39:A245` | `1CA245` | 8/8 | 2 | — | Blast Hornet admission, wing allocation and the final refill interval |

## X1 Batton threshold words, body descriptors, cave opening and effect slots

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`87:A136`](../native-code/x1/x1-actor-batton-m501.md) | `87:A136` | `03A136` | 8/8 | 2 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`87:A173`](../native-code/x1/x1-actor-batton-m501.md) | `87:A173` | `03A173` | 16/8 | 1 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`87:A176`](../native-code/x1/x1-actor-batton-m501.md) | `87:A176` | `03A176` | 16/8 | 1 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`87:A19F`](../native-code/x1/x1-actor-batton-m501.md) | `87:A19F` | `03A19F` | 8/8 | 1 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`87:A1A1`](../native-code/x1/x1-actor-batton-m501.md) | `87:A1A1` | `03A1A1` | 8/8 | 1 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`87:A1E6`](../native-code/x1/x1-actor-batton-m501.md) | `87:A1E6` | `03A1E6` | 16/8 | 1 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`87:A1E9`](../native-code/x1/x1-actor-batton-m501.md) | `87:A1E9` | `03A1E9` | 16/8 | 1 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`87:A20D`](../native-code/x1/x1-actor-batton-m501.md) | `87:A20D` | `03A20D` | 8/8 | 1 | — | Batton M-501 return gates and extra-life selection |
| X1 | [`80:FAA8`](../native-code/x1/x1-actor-batton-bone.md) | `80:FAA8` | `007AA8` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A07F`](../native-code/x1/x1-actor-batton-bone.md) | `87:A07F` | `03A07F` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A0B7`](../native-code/x1/x1-actor-batton-bone.md) | `87:A0B7` | `03A0B7` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A0F6`](../native-code/x1/x1-actor-batton-bone.md) | `87:A0F6` | `03A0F6` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A104`](../native-code/x1/x1-actor-batton-bone.md) | `87:A104` | `03A104` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A10D`](../native-code/x1/x1-actor-batton-bone.md) | `87:A10D` | `03A10D` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A11C`](../native-code/x1/x1-actor-batton-bone.md) | `87:A11C` | `03A11C` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A15D`](../native-code/x1/x1-actor-batton-bone.md) | `87:A15D` | `03A15D` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A17B`](../native-code/x1/x1-actor-batton-bone.md) | `87:A17B` | `03A17B` | 16/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A189`](../native-code/x1/x1-actor-batton-bone.md) | `87:A189` | `03A189` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A1A8`](../native-code/x1/x1-actor-batton-bone.md) | `87:A1A8` | `03A1A8` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A1AD`](../native-code/x1/x1-actor-batton-bone.md) | `87:A1AD` | `03A1AD` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A1B7`](../native-code/x1/x1-actor-batton-bone.md) | `87:A1B7` | `03A1B7` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A1D0`](../native-code/x1/x1-actor-batton-bone.md) | `87:A1D0` | `03A1D0` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A1EE`](../native-code/x1/x1-actor-batton-bone.md) | `87:A1EE` | `03A1EE` | 16/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A202`](../native-code/x1/x1-actor-batton-bone.md) | `87:A202` | `03A202` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A207`](../native-code/x1/x1-actor-batton-bone.md) | `87:A207` | `03A207` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A238`](../native-code/x1/x1-actor-batton-bone.md) | `87:A238` | `03A238` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A289`](../native-code/x1/x1-actor-batton-bone.md) | `87:A289` | `03A289` | 16/8 | 1 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A2AA`](../native-code/x1/x1-actor-batton-bone.md) | `87:A2AA` | `03A2AA` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3AE`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3AE` | `03A3AE` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3C8`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3C8` | `03A3C8` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3E9`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3E9` | `03A3E9` | 16/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A423`](../native-code/x1/x1-actor-batton-bone.md) | `87:A423` | `03A423` | 16/8 | 1 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A438`](../native-code/x1/x1-actor-batton-bone.md) | `87:A438` | `03A438` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`80:F4A7`](../native-code/x1/x1-actor-batton-bone.md) | `80:F4A7` | `0074A7` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:ED9E`](../native-code/x1/x1-actor-batton-bone.md) | `82:ED9E` | `016D9E` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:EDD2`](../native-code/x1/x1-actor-batton-bone.md) | `82:EDD2` | `016DD2` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:EDDF`](../native-code/x1/x1-actor-batton-bone.md) | `82:EDDF` | `016DDF` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:EDE7`](../native-code/x1/x1-actor-batton-bone.md) | `82:EDE7` | `016DE7` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A17E`](../native-code/x1/x1-actor-batton-bone.md) | `87:A17E` | `03A17E` | 16/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A18D`](../native-code/x1/x1-actor-batton-bone.md) | `87:A18D` | `03A18D` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A1F1`](../native-code/x1/x1-actor-batton-bone.md) | `87:A1F1` | `03A1F1` | 16/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3CA`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3CA` | `03A3CA` | 8/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3CE`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3CE` | `03A3CE` | 8/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3D0`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3D0` | `03A3D0` | 8/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3E1`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3E1` | `03A3E1` | 16/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`87:A3E6`](../native-code/x1/x1-actor-batton-bone.md) | `87:A3E6` | `03A3E6` | 16/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:82D8`](../native-code/x1/x1-actor-batton-bone.md) | `82:82D8` | `0102D8` | 16/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:82E6`](../native-code/x1/x1-actor-batton-bone.md) | `82:82E6` | `0102E6` | 16/16 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:82EA`](../native-code/x1/x1-actor-batton-bone.md) | `82:82EA` | `0102EA` | 8/16 | 1 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:EDA9`](../native-code/x1/x1-actor-batton-bone.md) | `82:EDA9` | `016DA9` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:EDC1`](../native-code/x1/x1-actor-batton-bone.md) | `82:EDC1` | `016DC1` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:EDC6`](../native-code/x1/x1-actor-batton-bone.md) | `82:EDC6` | `016DC6` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |
| X1 | [`82:EDCB`](../native-code/x1/x1-actor-batton-bone.md) | `82:EDCB` | `016DCB` | 8/8 | 2 | — | Batton Bone opening latch and shared effect countdown |

## X2 and X3 rectangle pointer stores and reads in the same slot

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:85D9`](../native-code/x2/x2-service-00d98d.md) | `01:85D9` | `0085D9` | 16/8 | 2 | — | Six acceleration variants share signed two-axis displacement |
| X2 | [`08:D89B`](../native-code/x2/x2-service-08d865.md) | `08:D89B` | `04589B` | 8/16 | 3 | — | Inclusive receiver and candidate hitbox overlap |
| X2 | [`08:D89E`](../native-code/x2/x2-service-08d865.md) | `08:D89E` | `04589E` | 8/16 | 3 | — | Inclusive receiver and candidate hitbox overlap |
| X3 | [`01:88F5`](../native-code/x3/x3-buster-hit.md) | `01:88F5` | `0088F5` | 16/8 | 2 | — | Normal buster slot dispatch, launch and receiver contact |
| X3 | [`04:CC92`](../native-code/x3/x3-buster-hit.md) | `04:CC92` | `024C92` | 8/16 | 3 | — | Normal buster slot dispatch, launch and receiver contact |
| X3 | [`04:CC95`](../native-code/x3/x3-buster-hit.md) | `04:CC95` | `024C95` | 8/16 | 3 | — | Normal buster slot dispatch, launch and receiver contact |

## Contact at each edge and corner against a standing player in the three games

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:9C4E`](../native-code/x1/x1-drop-motion.md) | `84:9C4E` | `021C4E` | 8/16 | 1 | — | Extra life from drop selection to collection |
| X1 | [`84:9C80`](../native-code/x1/x1-drop-motion.md) | `84:9C80` | `021C80` | 16/16 | 1 | — | Extra life from drop selection to collection |
| X1 | [`84:9CCE`](../native-code/x1/x1-drop-motion.md) | `84:9CCE` | `021CCE` | 16/16 | 1 | — | Extra life from drop selection to collection |
| X2 | [`08:D8A5`](../native-code/x2/x2-service-08d865.md) | `08:D8A5` | `0458A5` | 8/16 | 1 | — | Inclusive receiver and candidate hitbox overlap |
| X2 | [`08:D8D7`](../native-code/x2/x2-service-08d865.md) | `08:D8D7` | `0458D7` | 16/16 | 1 | — | Inclusive receiver and candidate hitbox overlap |
| X2 | [`08:D925`](../native-code/x2/x2-service-08d865.md) | `08:D925` | `045925` | 16/16 | 1 | — | Inclusive receiver and candidate hitbox overlap |
| X3 | [`04:CC9C`](../native-code/x3/x3-buster-hit.md) | `04:CC9C` | `024C9C` | 8/16 | 1 | — | Normal buster slot dispatch, launch and receiver contact |
| X3 | [`04:CCCE`](../native-code/x3/x3-buster-hit.md) | `04:CCCE` | `024CCE` | 16/16 | 1 | — | Normal buster slot dispatch, launch and receiver contact |
| X3 | [`04:CD24`](../native-code/x3/x3-buster-hit.md) | `04:CD24` | `024D24` | 16/16 | 1 | — | Normal buster slot dispatch, launch and receiver contact |

## X2 Wheel Gator door, room admission and arena wave

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:E01D`](../native-code/x2/x2-pool-f59a-07.md) | `01:E01D` | `00E01D` | 8/8 | 1 | — | Vertical doors, hunter admission and the Wheel Gator handoff |
| X2 | [`01:E0BD`](../native-code/x2/x2-pool-f59a-07.md) | `01:E0BD` | `00E0BD` | 16/8 | 1 | — | Vertical doors, hunter admission and the Wheel Gator handoff |
| X2 | [`01:E0EF`](../native-code/x2/x2-pool-f59a-07.md) | `01:E0EF` | `00E0EF` | 16/8 | 1 | — | Vertical doors, hunter admission and the Wheel Gator handoff |
| X2 | [`01:E118`](../native-code/x2/x2-pool-f59a-07.md) | `01:E118` | `00E118` | 8/8 | 1 | — | Vertical doors, hunter admission and the Wheel Gator handoff |
| X2 | [`01:E133`](../native-code/x2/x2-pool-f59a-07.md) | `01:E133` | `00E133` | 8/8 | 1 | — | Vertical doors, hunter admission and the Wheel Gator handoff |
| X2 | [`01:E187`](../native-code/x2/x2-pool-f59a-07.md) | `01:E187` | `00E187` | 8/8 | 1 | — | Vertical doors, hunter admission and the Wheel Gator handoff |
| X2 | [`00:9371`](../native-code/x2/x2-shared-0081bd.md) | `00:9371` | `001371` | 8/8 | 1 | — | Cancel selected task headers with a seven-bit mask |
| X2 | [`00:93A5`](../native-code/x2/x2-shared-0081bd.md) | `00:93A5` | `0013A5` | 8/8 | 1 | — | Cancel selected task headers with a seven-bit mask |
| X2 | [`05:8639`](../native-code/x2/x2-wheel-gator.md) | `05:8639` | `028639` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:8655`](../native-code/x2/x2-wheel-gator.md) | `05:8655` | `028655` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:8672`](../native-code/x2/x2-wheel-gator.md) | `05:8672` | `028672` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:8680`](../native-code/x2/x2-wheel-gator.md) | `05:8680` | `028680` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:86A3`](../native-code/x2/x2-wheel-gator.md) | `05:86A3` | `0286A3` | 8/8 | 1 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:86AA`](../native-code/x2/x2-wheel-gator.md) | `05:86AA` | `0286AA` | 8/8 | 1 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:86E4`](../native-code/x2/x2-wheel-gator.md) | `05:86E4` | `0286E4` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:8732`](../native-code/x2/x2-wheel-gator.md) | `05:8732` | `028732` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:87AF`](../native-code/x2/x2-wheel-gator.md) | `05:87AF` | `0287AF` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`05:87C3`](../native-code/x2/x2-wheel-gator.md) | `05:87C3` | `0287C3` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`08:BECC`](../native-code/x2/x2-wheel-gator.md) | `08:BECC` | `043ECC` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`08:BED0`](../native-code/x2/x2-wheel-gator.md) | `08:BED0` | `043ED0` | 8/8 | 2 | — | Wheel Gator arena, player switch latch and wave timing |
| X2 | [`03:B65D`](../native-code/x2/x2-actor-3c.md) | `03:B65D` | `01B65D` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B67E`](../native-code/x2/x2-actor-3c.md) | `03:B67E` | `01B67E` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B691`](../native-code/x2/x2-actor-3c.md) | `03:B691` | `01B691` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B6BB`](../native-code/x2/x2-actor-3c.md) | `03:B6BB` | `01B6BB` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B6F4`](../native-code/x2/x2-actor-3c.md) | `03:B6F4` | `01B6F4` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B733`](../native-code/x2/x2-actor-3c.md) | `03:B733` | `01B733` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B74C`](../native-code/x2/x2-actor-3c.md) | `03:B74C` | `01B74C` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B769`](../native-code/x2/x2-actor-3c.md) | `03:B769` | `01B769` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B7A3`](../native-code/x2/x2-actor-3c.md) | `03:B7A3` | `01B7A3` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B7BF`](../native-code/x2/x2-actor-3c.md) | `03:B7BF` | `01B7BF` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B7DD`](../native-code/x2/x2-actor-3c.md) | `03:B7DD` | `01B7DD` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B98E`](../native-code/x2/x2-actor-3c.md) | `03:B98E` | `01B98E` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:C008`](../native-code/x2/x2-actor-3c.md) | `03:C008` | `01C008` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |

## Eight rematch pads, checkpoint selection and inventory restoration

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:F504`](../native-code/x3/x3-additional-checkpoints-12.md) | `00:F504` | `007504` | 8/8 | 3 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EBB8`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EBB8` | `00EBB8` | 8/8 | 3 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EBE6`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EBE6` | `00EBE6` | 8/8 | 1 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EBF3`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EBF3` | `00EBF3` | 8/8 | 3 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EBFE`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EBFE` | `00EBFE` | 8/8 | 3 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EC0B`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EC0B` | `00EC0B` | 8/8 | 3 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EC4C`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EC4C` | `00EC4C` | 8/8 | 2 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EC72`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EC72` | `00EC72` | 8/8 | 2 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:EC8D`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:EC8D` | `00EC8D` | 8/8 | 2 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`01:ECB3`](../native-code/x3/x3-additional-checkpoints-12.md) | `01:ECB3` | `00ECB3` | 8/8 | 1 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`00:9C7B`](../native-code/x3/x3-additional-checkpoints-12.md) | `00:9C7B` | `001C7B` | 8/8 | 2 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`00:9C8A`](../native-code/x3/x3-additional-checkpoints-12.md) | `00:9C8A` | `001C8A` | 8/8 | 1 | — | Doppler III rematch pads and the separate checkpoint 7 route |
| X3 | [`00:9FCB`](../native-code/x3/x3-additional-checkpoints-12.md) | `00:9FCB` | `001FCB` | 8/8 | 1 | — | Doppler III rematch pads and the separate checkpoint 7 route |

## Sea Attacker first overlap, HP adjustment and active contact callbacks

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`84:9D23`](../native-code/x1/x1-service-849b03.md) | `84:9D23` | `021D23` | 8/16 | 1 | — | Body contact, Ride Armor routing and capture damage |
| X1 | [`84:9D29`](../native-code/x1/x1-service-849b03.md) | `84:9D29` | `021D29` | 8/16 | 1 | — | Body contact, Ride Armor routing and capture damage |
| X1 | [`84:9D31`](../native-code/x1/x1-service-849b03.md) | `84:9D31` | `021D31` | 8/16 | 1 | — | Body contact, Ride Armor routing and capture damage |
| X1 | [`84:9D43`](../native-code/x1/x1-service-849b03.md) | `84:9D43` | `021D43` | 8/16 | 1 | — | Body contact, Ride Armor routing and capture damage |
| X1 | [`84:9D54`](../native-code/x1/x1-service-849b03.md) | `84:9D54` | `021D54` | 8/16 | 1 | — | Body contact, Ride Armor routing and capture damage |
| X1 | [`84:9D68`](../native-code/x1/x1-service-849b03.md) | `84:9D68` | `021D68` | 8/16 | 1 | — | Body contact, Ride Armor routing and capture damage |
| X1 | [`84:9D76`](../native-code/x1/x1-service-849b03.md) | `84:9D76` | `021D76` | 8/16 | 1 | — | Body contact, Ride Armor routing and capture damage |
| X1 | [`84:9D7D`](../native-code/x1/x1-service-849b03.md) | `84:9D7D` | `021D7D` | 8/8 | 1 | — | Body contact, Ride Armor routing and capture damage |

## X3 rematch room candidates, admission and boss dispatch bridges

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:FCA6`](../native-code/x3/x3-shared-00fca6.md) | `00:FCA6` | `007CA6` | 8/8 | 2 | — | Doppler III boss admission, eight dispatch words and the first completed load |
| X3 | [`00:FCAB`](../native-code/x3/x3-shared-00fca6.md) | `00:FCAB` | `007CAB` | 8/8 | 3 | — | Doppler III boss admission, eight dispatch words and the first completed load |
| X3 | [`00:FCB0`](../native-code/x3/x3-shared-00fca6.md) | `00:FCB0` | `007CB0` | 8/8 | 2 | — | Doppler III boss admission, eight dispatch words and the first completed load |
| X3 | [`00:FCBA`](../native-code/x3/x3-shared-00fca6.md) | `00:FCBA` | `007CBA` | 8/8 | 3 | — | Doppler III boss admission, eight dispatch words and the first completed load |
| X3 | [`00:FCBF`](../native-code/x3/x3-shared-00fca6.md) | `00:FCBF` | `007CBF` | 8/8 | 2 | — | Doppler III boss admission, eight dispatch words and the first completed load |
| X3 | [`00:FCC4`](../native-code/x3/x3-shared-00fca6.md) | `00:FCC4` | `007CC4` | 8/8 | 3 | — | Doppler III boss admission, eight dispatch words and the first completed load |

## Wheel Gator sunset and two late palette writers through the relocated DMA service

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`80:F8D0`](../native-code/x2/x2-event-12.md) | `80:F8D0` | `0078D0` | 8/8 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DDB0`](../native-code/x2/x2-event-12.md) | `04:DDB0` | `025DB0` | 8/8 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DDC0`](../native-code/x2/x2-event-12.md) | `04:DDC0` | `025DC0` | 8/8 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DDD0`](../native-code/x2/x2-event-12.md) | `04:DDD0` | `025DD0` | 8/8 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DDE4`](../native-code/x2/x2-event-12.md) | `04:DDE4` | `025DE4` | 16/8 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DDED`](../native-code/x2/x2-event-12.md) | `04:DDED` | `025DED` | 16/8 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DE01`](../native-code/x2/x2-event-12.md) | `04:DE01` | `025E01` | 16/16 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DE08`](../native-code/x2/x2-event-12.md) | `04:DE08` | `025E08` | 16/16 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`04:DE1A`](../native-code/x2/x2-event-12.md) | `04:DE1A` | `025E1A` | 8/8 | 3 | — | Wheel Gator sunset timer and duplicate retirement |
| X2 | [`2F:FDB6`](../native-code/x2/x2-shared-2ffd7a.md) | `2F:FDB6` | `17FDB6` | 16/8 | 1 | — | Type $6B palette lookup and shared descending word copy |
| X2 | [`2F:FDC6`](../native-code/x2/x2-shared-2ffd7a.md) | `2F:FDC6` | `17FDC6` | 8/8 | 1 | — | Type $6B palette lookup and shared descending word copy |
| X2 | [`2F:FB24`](../native-code/x2/x2-shared-2ffaf6.md) | `2F:FB24` | `17FB24` | 16/8 | 1 | — | Stage 03/5 role ten, eight short palette updates independent of the exit signal |
| X2 | [`7E:2079`](../native-code/x2/x2-service-7e2043.md) | `08:8079` | `040079` | 8/16 | 2 | — | NMI object and palette DMA with seven HDMA descriptors |
| X2 | [`7E:2093`](../native-code/x2/x2-service-7e2043.md) | `08:8093` | `040093` | 8/16 | 2 | — | NMI object and palette DMA with seven HDMA descriptors |
| X2 | [`7E:2096`](../native-code/x2/x2-service-7e2043.md) | `08:8096` | `040096` | 8/16 | 2 | — | NMI object and palette DMA with seven HDMA descriptors |
| X2 | [`7E:20A0`](../native-code/x2/x2-service-7e2043.md) | `08:80A0` | `0400A0` | 8/16 | 2 | — | NMI object and palette DMA with seven HDMA descriptors |
| X2 | [`7E:20B6`](../native-code/x2/x2-service-7e2043.md) | `08:80B6` | `0400B6` | 8/16 | 2 | — | NMI object and palette DMA with seven HDMA descriptors |

## X1 Spark Mandrill background page timing, dual BG3 markers and isolated counter control

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:F637`](../native-code/x1/x1-event-0d.md) | `80:F637` | `007637` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EBE7`](../native-code/x1/x1-event-0d.md) | `88:EBE7` | `046BE7` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EBFF`](../native-code/x1/x1-event-0d.md) | `88:EBFF` | `046BFF` | 16/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC03`](../native-code/x1/x1-event-0d.md) | `88:EC03` | `046C03` | 16/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC08`](../native-code/x1/x1-event-0d.md) | `88:EC08` | `046C08` | 16/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC0C`](../native-code/x1/x1-event-0d.md) | `88:EC0C` | `046C0C` | 16/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC12`](../native-code/x1/x1-event-0d.md) | `88:EC12` | `046C12` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC17`](../native-code/x1/x1-event-0d.md) | `88:EC17` | `046C17` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC21`](../native-code/x1/x1-event-0d.md) | `88:EC21` | `046C21` | 8/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC31`](../native-code/x1/x1-event-0d.md) | `88:EC31` | `046C31` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC3C`](../native-code/x1/x1-event-0d.md) | `88:EC3C` | `046C3C` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC55`](../native-code/x1/x1-event-0d.md) | `88:EC55` | `046C55` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC5A`](../native-code/x1/x1-event-0d.md) | `88:EC5A` | `046C5A` | 8/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC6D`](../native-code/x1/x1-event-0d.md) | `88:EC6D` | `046C6D` | 8/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC72`](../native-code/x1/x1-event-0d.md) | `88:EC72` | `046C72` | 8/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC80`](../native-code/x1/x1-event-0d.md) | `88:EC80` | `046C80` | 8/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC85`](../native-code/x1/x1-event-0d.md) | `88:EC85` | `046C85` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC8C`](../native-code/x1/x1-event-0d.md) | `88:EC8C` | `046C8C` | 16/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`88:EC95`](../native-code/x1/x1-event-0d.md) | `88:EC95` | `046C95` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`80:DF39`](../native-code/x1/x1-event-0d.md) | `80:DF39` | `005F39` | 16/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`80:E01E`](../native-code/x1/x1-event-0d.md) | `80:E01E` | `00601E` | 8/8 | 1 | — | Power-plant background bands and two-page transition |
| X1 | [`80:E02E`](../native-code/x1/x1-event-0d.md) | `80:E02E` | `00602E` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`80:E047`](../native-code/x1/x1-event-0d.md) | `80:E047` | `006047` | 8/8 | 2 | — | Power-plant background bands and two-page transition |
| X1 | [`80:F646`](../native-code/x1/x1-event-10.md) | `80:F646` | `007646` | 8/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCB3`](../native-code/x1/x1-event-10.md) | `82:FCB3` | `017CB3` | 8/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCB9`](../native-code/x1/x1-event-10.md) | `82:FCB9` | `017CB9` | 8/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCBE`](../native-code/x1/x1-event-10.md) | `82:FCBE` | `017CBE` | 8/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCC4`](../native-code/x1/x1-event-10.md) | `82:FCC4` | `017CC4` | 16/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCDB`](../native-code/x1/x1-event-10.md) | `82:FCDB` | `017CDB` | 16/8 | 1 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCDD`](../native-code/x1/x1-event-10.md) | `82:FCDD` | `017CDD` | 16/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCDF`](../native-code/x1/x1-event-10.md) | `82:FCDF` | `017CDF` | 16/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCE4`](../native-code/x1/x1-event-10.md) | `82:FCE4` | `017CE4` | 8/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCE6`](../native-code/x1/x1-event-10.md) | `82:FCE6` | `017CE6` | 8/8 | 1 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCEE`](../native-code/x1/x1-event-10.md) | `82:FCEE` | `017CEE` | 8/8 | 1 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCF5`](../native-code/x1/x1-event-10.md) | `82:FCF5` | `017CF5` | 8/8 | 1 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FCFB`](../native-code/x1/x1-event-10.md) | `82:FCFB` | `017CFB` | 8/8 | 1 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`82:FD02`](../native-code/x1/x1-event-10.md) | `82:FD02` | `017D02` | 8/8 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`80:D55F`](../native-code/x1/x1-event-10.md) | `80:D55F` | `00555F` | 16/16 | 3 | — | Spark Mandrill BG3 vertical scroll clamp |
| X1 | [`80:D57F`](../native-code/x1/x1-event-10.md) | `80:D57F` | `00557F` | 16/16 | 1 | — | Spark Mandrill BG3 vertical scroll clamp |

## X1 unplaced event 08, controlled window projection and HDMA publication

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:F61E`](../native-code/x1/x1-event-08.md) | `80:F61E` | `00761E` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8A0`](../native-code/x1/x1-event-08.md) | `87:F8A0` | `03F8A0` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8A9`](../native-code/x1/x1-event-08.md) | `87:F8A9` | `03F8A9` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8B1`](../native-code/x1/x1-event-08.md) | `87:F8B1` | `03F8B1` | 8/8 | 1 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8B7`](../native-code/x1/x1-event-08.md) | `87:F8B7` | `03F8B7` | 8/8 | 1 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8E4`](../native-code/x1/x1-event-08.md) | `87:F8E4` | `03F8E4` | 8/8 | 1 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8EB`](../native-code/x1/x1-event-08.md) | `87:F8EB` | `03F8EB` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8EC`](../native-code/x1/x1-event-08.md) | `87:F8EC` | `03F8EC` | 8/8 | 1 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F8F4`](../native-code/x1/x1-event-08.md) | `87:F8F4` | `03F8F4` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F952`](../native-code/x1/x1-event-08.md) | `87:F952` | `03F952` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F977`](../native-code/x1/x1-event-08.md) | `87:F977` | `03F977` | 16/8 | 2 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F991`](../native-code/x1/x1-event-08.md) | `87:F991` | `03F991` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F993`](../native-code/x1/x1-event-08.md) | `87:F993` | `03F993` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F9B1`](../native-code/x1/x1-event-08.md) | `87:F9B1` | `03F9B1` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F9C2`](../native-code/x1/x1-event-08.md) | `87:F9C2` | `03F9C2` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F9CF`](../native-code/x1/x1-event-08.md) | `87:F9CF` | `03F9CF` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F9DF`](../native-code/x1/x1-event-08.md) | `87:F9DF` | `03F9DF` | 16/8 | 2 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F9E8`](../native-code/x1/x1-event-08.md) | `87:F9E8` | `03F9E8` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:F9F2`](../native-code/x1/x1-event-08.md) | `87:F9F2` | `03F9F2` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA02`](../native-code/x1/x1-event-08.md) | `87:FA02` | `03FA02` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA16`](../native-code/x1/x1-event-08.md) | `87:FA16` | `03FA16` | 16/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA32`](../native-code/x1/x1-event-08.md) | `87:FA32` | `03FA32` | 8/8 | 1 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA48`](../native-code/x1/x1-event-08.md) | `87:FA48` | `03FA48` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA58`](../native-code/x1/x1-event-08.md) | `87:FA58` | `03FA58` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA75`](../native-code/x1/x1-event-08.md) | `87:FA75` | `03FA75` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA96`](../native-code/x1/x1-event-08.md) | `87:FA96` | `03FA96` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FA9A`](../native-code/x1/x1-event-08.md) | `87:FA9A` | `03FA9A` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FAA4`](../native-code/x1/x1-event-08.md) | `87:FAA4` | `03FAA4` | 16/16 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FAA9`](../native-code/x1/x1-event-08.md) | `87:FAA9` | `03FAA9` | 16/16 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FABE`](../native-code/x1/x1-event-08.md) | `87:FABE` | `03FABE` | 16/16 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FAC3`](../native-code/x1/x1-event-08.md) | `87:FAC3` | `03FAC3` | 16/16 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FAD3`](../native-code/x1/x1-event-08.md) | `87:FAD3` | `03FAD3` | 16/16 | 1 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FAD6`](../native-code/x1/x1-event-08.md) | `87:FAD6` | `03FAD6` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FB15`](../native-code/x1/x1-event-08.md) | `87:FB15` | `03FB15` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |
| X1 | [`87:FB3C`](../native-code/x1/x1-event-08.md) | `87:FB3C` | `03FB3C` | 8/8 | 3 | — | Camera-relative BG3 window with indirect HDMA |

## Wheel Gator projectile height, wall contact and ceiling timing

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:E2C2`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E2C2` | `01E2C2` | 8/8 | 4 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E332`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E332` | `01E332` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E357`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E357` | `01E357` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E364`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E364` | `01E364` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E3AF`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E3AF` | `01E3AF` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E3F7`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E3F7` | `01E3F7` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E40E`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E40E` | `01E40E` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E42B`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E42B` | `01E42B` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E640`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E640` | `01E640` | 8/8 | 3 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E665`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E665` | `01E665` | 8/8 | 3 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E698`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E698` | `01E698` | 8/8 | 3 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E6D0`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E6D0` | `01E6D0` | 8/8 | 3 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E6EF`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E6EF` | `01E6EF` | 8/8 | 3 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E725`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E725` | `01E725` | 8/8 | 3 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:E742`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E742` | `01E742` | 8/8 | 4 | — | Wheel Gator projectile modes, ricochet and surface tracking |
| X2 | [`03:C0D0`](../native-code/x2/x2-pool-fa37-1f.md) | `03:C0D0` | `01C0D0` | 8/8 | 3 | — | Wheel Gator projectile modes, ricochet and surface tracking |

## Wheel Gator capture, bite timing and first lure publication

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`03:B9B4`](../native-code/x2/x2-actor-3c.md) | `03:B9B4` | `01B9B4` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B9C0`](../native-code/x2/x2-actor-3c.md) | `03:B9C0` | `01B9C0` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B9DE`](../native-code/x2/x2-actor-3c.md) | `03:B9DE` | `01B9DE` | 8/8 | 2 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:B9F9`](../native-code/x2/x2-actor-3c.md) | `03:B9F9` | `01B9F9` | 16/8 | 2 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BA03`](../native-code/x2/x2-actor-3c.md) | `03:BA03` | `01BA03` | 16/8 | 2 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BA0C`](../native-code/x2/x2-actor-3c.md) | `03:BA0C` | `01BA0C` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BA1F`](../native-code/x2/x2-actor-3c.md) | `03:BA1F` | `01BA1F` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BA4B`](../native-code/x2/x2-actor-3c.md) | `03:BA4B` | `01BA4B` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BA67`](../native-code/x2/x2-actor-3c.md) | `03:BA67` | `01BA67` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BA81`](../native-code/x2/x2-actor-3c.md) | `03:BA81` | `01BA81` | 8/16 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BA92`](../native-code/x2/x2-actor-3c.md) | `03:BA92` | `01BA92` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BAB6`](../native-code/x2/x2-actor-3c.md) | `03:BAB6` | `01BAB6` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BAC3`](../native-code/x2/x2-actor-3c.md) | `03:BAC3` | `01BAC3` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BB43`](../native-code/x2/x2-actor-3c.md) | `03:BB43` | `01BB43` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BB67`](../native-code/x2/x2-actor-3c.md) | `03:BB67` | `01BB67` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BB91`](../native-code/x2/x2-actor-3c.md) | `03:BB91` | `01BB91` | 8/8 | 2 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BBAC`](../native-code/x2/x2-actor-3c.md) | `03:BBAC` | `01BBAC` | 16/8 | 2 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BBB6`](../native-code/x2/x2-actor-3c.md) | `03:BBB6` | `01BBB6` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BBC5`](../native-code/x2/x2-actor-3c.md) | `03:BBC5` | `01BBC5` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BBEB`](../native-code/x2/x2-actor-3c.md) | `03:BBEB` | `01BBEB` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BC2A`](../native-code/x2/x2-actor-3c.md) | `03:BC2A` | `01BC2A` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BC33`](../native-code/x2/x2-actor-3c.md) | `03:BC33` | `01BC33` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:BC4E`](../native-code/x2/x2-actor-3c.md) | `03:BC4E` | `01BC4E` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:C0A5`](../native-code/x2/x2-actor-3c.md) | `03:C0A5` | `01C0A5` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:C1CC`](../native-code/x2/x2-actor-3c.md) | `03:C1CC` | `01C1CC` | 8/8 | 1 | — | Wheel Gator admission, combat and rematch routing |
| X2 | [`03:E341`](../native-code/x2/x2-pool-fa37-1f.md) | `03:E341` | `01E341` | 8/8 | 1 | — | Wheel Gator projectile modes, ricochet and surface tracking |

## X1 Thunder Slimer admission, player contact and the held background after camera motion

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:F9D6`](../native-code/x1/x1-actor-03.md) | `80:F9D6` | `0079D6` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AE3D`](../native-code/x1/x1-actor-03.md) | `84:AE3D` | `022E3D` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AE48`](../native-code/x1/x1-actor-03.md) | `84:AE48` | `022E48` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AE53`](../native-code/x1/x1-actor-03.md) | `84:AE53` | `022E53` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AE65`](../native-code/x1/x1-actor-03.md) | `84:AE65` | `022E65` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AE7F`](../native-code/x1/x1-actor-03.md) | `84:AE7F` | `022E7F` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AE84`](../native-code/x1/x1-actor-03.md) | `84:AE84` | `022E84` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AF12`](../native-code/x1/x1-actor-03.md) | `84:AF12` | `022F12` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B1EA`](../native-code/x1/x1-actor-03.md) | `84:B1EA` | `0231EA` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B1F5`](../native-code/x1/x1-actor-03.md) | `84:B1F5` | `0231F5` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B21E`](../native-code/x1/x1-actor-03.md) | `84:B21E` | `02321E` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B23B`](../native-code/x1/x1-actor-03.md) | `84:B23B` | `02323B` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B25C`](../native-code/x1/x1-actor-03.md) | `84:B25C` | `02325C` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B07F`](../native-code/x1/x1-actor-03.md) | `84:B07F` | `02307F` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B094`](../native-code/x1/x1-actor-03.md) | `84:B094` | `023094` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B0AB`](../native-code/x1/x1-actor-03.md) | `84:B0AB` | `0230AB` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B0C3`](../native-code/x1/x1-actor-03.md) | `84:B0C3` | `0230C3` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B0DA`](../native-code/x1/x1-actor-03.md) | `84:B0DA` | `0230DA` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B110`](../native-code/x1/x1-actor-03.md) | `84:B110` | `023110` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B127`](../native-code/x1/x1-actor-03.md) | `84:B127` | `023127` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B128`](../native-code/x1/x1-actor-03.md) | `84:B128` | `023128` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B135`](../native-code/x1/x1-actor-03.md) | `84:B135` | `023135` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B136`](../native-code/x1/x1-actor-03.md) | `84:B136` | `023136` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B152`](../native-code/x1/x1-actor-03.md) | `84:B152` | `023152` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B772`](../native-code/x1/x1-actor-03.md) | `84:B772` | `023772` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B3F3`](../native-code/x1/x1-actor-03.md) | `84:B3F3` | `0233F3` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B414`](../native-code/x1/x1-actor-03.md) | `84:B414` | `023414` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B418`](../native-code/x1/x1-actor-03.md) | `84:B418` | `023418` | 8/16 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B43C`](../native-code/x1/x1-actor-03.md) | `84:B43C` | `02343C` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B5D0`](../native-code/x1/x1-actor-03.md) | `84:B5D0` | `0235D0` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B5D7`](../native-code/x1/x1-actor-03.md) | `84:B5D7` | `0235D7` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B629`](../native-code/x1/x1-actor-03.md) | `84:B629` | `023629` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B89B`](../native-code/x1/x1-actor-03.md) | `84:B89B` | `02389B` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AE77`](../native-code/x1/x1-actor-03.md) | `84:AE77` | `022E77` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AEF3`](../native-code/x1/x1-actor-03.md) | `84:AEF3` | `022EF3` | 16/16 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AF04`](../native-code/x1/x1-actor-03.md) | `84:AF04` | `022F04` | 16/16 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AF1A`](../native-code/x1/x1-actor-03.md) | `84:AF1A` | `022F1A` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:AF51`](../native-code/x1/x1-actor-03.md) | `84:AF51` | `022F51` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B217`](../native-code/x1/x1-actor-03.md) | `84:B217` | `023217` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B223`](../native-code/x1/x1-actor-03.md) | `84:B223` | `023223` | 16/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B24B`](../native-code/x1/x1-actor-03.md) | `84:B24B` | `02324B` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B253`](../native-code/x1/x1-actor-03.md) | `84:B253` | `023253` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B3F6`](../native-code/x1/x1-actor-03.md) | `84:B3F6` | `0233F6` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B3FD`](../native-code/x1/x1-actor-03.md) | `84:B3FD` | `0233FD` | 8/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |
| X1 | [`84:B40E`](../native-code/x1/x1-actor-03.md) | `84:B40E` | `02340E` | 16/8 | 1 | — | Thunder Slimer admission, held background, motion and slime burst conditions |

## Pararoid local choices, component state and missing external draws

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:C48F`](../native-code/x2/x2-shared-01c48f.md) | `01:C48F` | `00C48F` | 8/8 | 3 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C4B8`](../native-code/x2/x2-shared-01c48f.md) | `01:C4B8` | `00C4B8` | 8/8 | 2 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C4C5`](../native-code/x2/x2-shared-01c48f.md) | `01:C4C5` | `00C4C5` | 8/8 | 2 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C4EF`](../native-code/x2/x2-shared-01c48f.md) | `01:C4EF` | `00C4EF` | 8/8 | 4 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C4FC`](../native-code/x2/x2-shared-01c48f.md) | `01:C4FC` | `00C4FC` | 8/8 | 2 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C526`](../native-code/x2/x2-shared-01c48f.md) | `01:C526` | `00C526` | 8/8 | 3 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C531`](../native-code/x2/x2-shared-01c48f.md) | `01:C531` | `00C531` | 8/8 | 2 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C726`](../native-code/x2/x2-shared-01c48f.md) | `01:C726` | `00C726` | 8/8 | 1 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C72F`](../native-code/x2/x2-shared-01c48f.md) | `01:C72F` | `00C72F` | 8/8 | 1 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:C96F`](../native-code/x2/x2-shared-01c48f.md) | `01:C96F` | `00C96F` | 8/8 | 4 | — | Detached Pararoid script selection, jump launch and wait |
| X2 | [`01:B8E2`](../native-code/x2/x2-shared-01c745.md) | `01:B8E2` | `00B8E2` | 8/8 | 3 | — | Pararoid marker-gated ascent, landing direction and animation clocks |
| X2 | [`01:C745`](../native-code/x2/x2-shared-01c745.md) | `01:C745` | `00C745` | 8/8 | 3 | — | Pararoid marker-gated ascent, landing direction and animation clocks |
| X2 | [`01:C789`](../native-code/x2/x2-shared-01c745.md) | `01:C789` | `00C789` | 8/8 | 2 | — | Pararoid marker-gated ascent, landing direction and animation clocks |
| X2 | [`01:C7B5`](../native-code/x2/x2-shared-01c745.md) | `01:C7B5` | `00C7B5` | 8/8 | 3 | — | Pararoid marker-gated ascent, landing direction and animation clocks |
| X2 | [`01:C7C0`](../native-code/x2/x2-shared-01c745.md) | `01:C7C0` | `00C7C0` | 8/8 | 3 | — | Pararoid marker-gated ascent, landing direction and animation clocks |
| X2 | [`01:C7E0`](../native-code/x2/x2-shared-01c745.md) | `01:C7E0` | `00C7E0` | 8/8 | 3 | — | Pararoid marker-gated ascent, landing direction and animation clocks |
| X2 | [`01:C7F8`](../native-code/x2/x2-shared-01c745.md) | `01:C7F8` | `00C7F8` | 8/8 | 2 | — | Pararoid marker-gated ascent, landing direction and animation clocks |
| X2 | [`01:C55B`](../native-code/x2/x2-shared-01c55b.md) | `01:C55B` | `00C55B` | 8/8 | 3 | — | Pararoid exit flight, two range checks and retry timing |
| X2 | [`01:C566`](../native-code/x2/x2-shared-01c55b.md) | `01:C566` | `00C566` | 8/8 | 2 | — | Pararoid exit flight, two range checks and retry timing |
| X2 | [`01:C57D`](../native-code/x2/x2-shared-01c55b.md) | `01:C57D` | `00C57D` | 8/8 | 3 | — | Pararoid exit flight, two range checks and retry timing |
| X2 | [`01:C5DB`](../native-code/x2/x2-shared-01c55b.md) | `01:C5DB` | `00C5DB` | 8/8 | 2 | — | Pararoid exit flight, two range checks and retry timing |
| X2 | [`01:C944`](../native-code/x2/x2-shared-01c55b.md) | `01:C944` | `00C944` | 8/8 | 4 | — | Pararoid exit flight, two range checks and retry timing |
| X2 | [`01:C95C`](../native-code/x2/x2-shared-01c55b.md) | `01:C95C` | `00C95C` | 16/16 | 4 | — | Pararoid exit flight, two range checks and retry timing |
| X2 | [`01:C475`](../native-code/x2/x2-shared-01c918.md) | `01:C475` | `00C475` | 8/8 | 7 | — | Pararoid body reacquires its own hitbox and saved HP on action $0E |
| X2 | [`04:9072`](../native-code/x2/x2-pool-f653-16.md) | `04:9072` | `021072` | 8/8 | 2 | — | Pararoid S-38 paired emitters and transient type $16 |
| X2 | [`04:9091`](../native-code/x2/x2-pool-f653-16.md) | `04:9091` | `021091` | 8/8 | 2 | — | Pararoid S-38 paired emitters and transient type $16 |
| X2 | [`04:9096`](../native-code/x2/x2-pool-f653-16.md) | `04:9096` | `021096` | 8/8 | 2 | — | Pararoid S-38 paired emitters and transient type $16 |
| X2 | [`04:90B0`](../native-code/x2/x2-pool-f653-16.md) | `04:90B0` | `0210B0` | 8/16 | 2 | — | Pararoid S-38 paired emitters and transient type $16 |
| X2 | [`04:D829`](../native-code/x2/x2-pool-f653-16.md) | `04:D829` | `025829` | 8/8 | 1 | — | Pararoid S-38 paired emitters and transient type $16 |
| X2 | [`04:D840`](../native-code/x2/x2-pool-f653-16.md) | `04:D840` | `025840` | 8/8 | 1 | — | Pararoid S-38 paired emitters and transient type $16 |
| X2 | [`04:D848`](../native-code/x2/x2-pool-f653-16.md) | `04:D848` | `025848` | 8/8 | 1 | — | Pararoid S-38 paired emitters and transient type $16 |

## X3 armor barrier across early and late weapon scans

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:D9A4`](../native-code/x3/x3-armor-shield.md) | `00:D9A4` | `0059A4` | 8/8 | 4 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`00:D9D8`](../native-code/x3/x3-armor-shield.md) | `00:D9D8` | `0059D8` | 8/8 | 4 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`00:D9EA`](../native-code/x3/x3-armor-shield.md) | `00:D9EA` | `0059EA` | 8/8 | 4 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`00:DC06`](../native-code/x3/x3-armor-shield.md) | `00:DC06` | `005C06` | 8/8 | 4 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`00:DC23`](../native-code/x3/x3-armor-shield.md) | `00:DC23` | `005C23` | 8/8 | 2 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`00:DC4C`](../native-code/x3/x3-armor-shield.md) | `00:DC4C` | `005C4C` | 8/8 | 6 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`00:F8C9`](../native-code/x3/x3-armor-shield.md) | `00:F8C9` | `0078C9` | 8/8 | 6 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`01:8671`](../native-code/x3/x3-armor-shield.md) | `01:8671` | `008671` | 8/8 | 5 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`01:BAEA`](../native-code/x3/x3-armor-shield.md) | `01:BAEA` | `00BAEA` | 8/8 | 2 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`01:BD3C`](../native-code/x3/x3-armor-shield.md) | `01:BD3C` | `00BD3C` | 8/8 | 1 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`04:868B`](../native-code/x3/x3-armor-shield.md) | `04:868B` | `02068B` | 16/8 | 2 | — | Body armor damage, chip requests and the barrier effect |
| X3 | [`04:CE3C`](../native-code/x3/x3-armor-shield.md) | `04:CE3C` | `024E3C` | 8/16 | 2 | — | Body armor damage, chip requests and the barrier effect |

## X3 checkpoint-six script, window waits and capacity-dependent draws

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:9115`](../native-code/x3/x3-shared-0091f2.md) | `00:9115` | `001115` | 8/8 | 7 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:91D2`](../native-code/x3/x3-shared-0091f2.md) | `00:91D2` | `0011D2` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:91F2`](../native-code/x3/x3-shared-0091f2.md) | `00:91F2` | `0011F2` | 8/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9205`](../native-code/x3/x3-shared-0091f2.md) | `00:9205` | `001205` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:926B`](../native-code/x3/x3-shared-0091f2.md) | `00:926B` | `00126B` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:928C`](../native-code/x3/x3-shared-0091f2.md) | `00:928C` | `00128C` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:92C1`](../native-code/x3/x3-shared-0091f2.md) | `00:92C1` | `0012C1` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:92D5`](../native-code/x3/x3-shared-0091f2.md) | `00:92D5` | `0012D5` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:92DC`](../native-code/x3/x3-shared-0091f2.md) | `00:92DC` | `0012DC` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:92E6`](../native-code/x3/x3-shared-0091f2.md) | `00:92E6` | `0012E6` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:92F3`](../native-code/x3/x3-shared-0091f2.md) | `00:92F3` | `0012F3` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9302`](../native-code/x3/x3-shared-0091f2.md) | `00:9302` | `001302` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:931A`](../native-code/x3/x3-shared-0091f2.md) | `00:931A` | `00131A` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:935B`](../native-code/x3/x3-shared-0091f2.md) | `00:935B` | `00135B` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9374`](../native-code/x3/x3-shared-0091f2.md) | `00:9374` | `001374` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9383`](../native-code/x3/x3-shared-0091f2.md) | `00:9383` | `001383` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9391`](../native-code/x3/x3-shared-0091f2.md) | `00:9391` | `001391` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:939E`](../native-code/x3/x3-shared-0091f2.md) | `00:939E` | `00139E` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:93A8`](../native-code/x3/x3-shared-0091f2.md) | `00:93A8` | `0013A8` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:93BD`](../native-code/x3/x3-shared-0091f2.md) | `00:93BD` | `0013BD` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:93EA`](../native-code/x3/x3-shared-0091f2.md) | `00:93EA` | `0013EA` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9400`](../native-code/x3/x3-shared-0091f2.md) | `00:9400` | `001400` | 8/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9427`](../native-code/x3/x3-shared-0091f2.md) | `00:9427` | `001427` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9477`](../native-code/x3/x3-shared-0091f2.md) | `00:9477` | `001477` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94A6`](../native-code/x3/x3-shared-0091f2.md) | `00:94A6` | `0014A6` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94B5`](../native-code/x3/x3-shared-0091f2.md) | `00:94B5` | `0014B5` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94C2`](../native-code/x3/x3-shared-0091f2.md) | `00:94C2` | `0014C2` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94D5`](../native-code/x3/x3-shared-0091f2.md) | `00:94D5` | `0014D5` | 16/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94DE`](../native-code/x3/x3-shared-0091f2.md) | `00:94DE` | `0014DE` | 16/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94E0`](../native-code/x3/x3-shared-0091f2.md) | `00:94E0` | `0014E0` | 16/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94E6`](../native-code/x3/x3-shared-0091f2.md) | `00:94E6` | `0014E6` | 8/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:94EE`](../native-code/x3/x3-shared-0091f2.md) | `00:94EE` | `0014EE` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9517`](../native-code/x3/x3-shared-0091f2.md) | `00:9517` | `001517` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9522`](../native-code/x3/x3-shared-0091f2.md) | `00:9522` | `001522` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9532`](../native-code/x3/x3-shared-0091f2.md) | `00:9532` | `001532` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:954C`](../native-code/x3/x3-shared-0091f2.md) | `00:954C` | `00154C` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9564`](../native-code/x3/x3-shared-0091f2.md) | `00:9564` | `001564` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:95ED`](../native-code/x3/x3-shared-0091f2.md) | `00:95ED` | `0015ED` | 8/8 | 5 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:95F3`](../native-code/x3/x3-shared-0091f2.md) | `00:95F3` | `0015F3` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:95FC`](../native-code/x3/x3-shared-0091f2.md) | `00:95FC` | `0015FC` | 8/8 | 5 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9606`](../native-code/x3/x3-shared-0091f2.md) | `00:9606` | `001606` | 8/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:960A`](../native-code/x3/x3-shared-0091f2.md) | `00:960A` | `00160A` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9610`](../native-code/x3/x3-shared-0091f2.md) | `00:9610` | `001610` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:9668`](../native-code/x3/x3-shared-0091f2.md) | `00:9668` | `001668` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:96AB`](../native-code/x3/x3-shared-0091f2.md) | `00:96AB` | `0016AB` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:96D1`](../native-code/x3/x3-shared-0091f2.md) | `00:96D1` | `0016D1` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`00:96DE`](../native-code/x3/x3-shared-0091f2.md) | `00:96DE` | `0016DE` | 8/8 | 1 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FC50`](../native-code/x3/x3-shared-0091f2.md) | `07:FC50` | `03FC50` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FC64`](../native-code/x3/x3-shared-0091f2.md) | `07:FC64` | `03FC64` | 8/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FC65`](../native-code/x3/x3-shared-0091f2.md) | `07:FC65` | `03FC65` | 8/16 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FC73`](../native-code/x3/x3-shared-0091f2.md) | `07:FC73` | `03FC73` | 8/16 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FC88`](../native-code/x3/x3-shared-0091f2.md) | `07:FC88` | `03FC88` | 16/16 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FCAB`](../native-code/x3/x3-shared-0091f2.md) | `07:FCAB` | `03FCAB` | 8/8 | 3 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FCCF`](../native-code/x3/x3-shared-0091f2.md) | `07:FCCF` | `03FCCF` | 8/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FCF1`](../native-code/x3/x3-shared-0091f2.md) | `07:FCF1` | `03FCF1` | 16/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FCF9`](../native-code/x3/x3-shared-0091f2.md) | `07:FCF9` | `03FCF9` | 16/8 | 2 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FCFA`](../native-code/x3/x3-shared-0091f2.md) | `07:FCFA` | `03FCFA` | 16/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |
| X3 | [`07:FD0D`](../native-code/x3/x3-shared-0091f2.md) | `07:FD0D` | `03FD0D` | 8/8 | 4 | — | Stage 00 script after checkpoint six, panel waits and effect slot pressure |

## X1 Bee Blader first burst, contact before terrain and missile control

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:F835`](../native-code/x1/x1-pool-f793-0d.md) | `80:F835` | `007835` | 8/8 | 3 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:B9A5`](../native-code/x1/x1-pool-f793-0d.md) | `82:B9A5` | `0139A5` | 8/8 | 3 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:B9C1`](../native-code/x1/x1-pool-f793-0d.md) | `82:B9C1` | `0139C1` | 8/8 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:B9DD`](../native-code/x1/x1-pool-f793-0d.md) | `82:B9DD` | `0139DD` | 8/16 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:BA00`](../native-code/x1/x1-pool-f793-0d.md) | `82:BA00` | `013A00` | 8/8 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:BA16`](../native-code/x1/x1-pool-f793-0d.md) | `82:BA16` | `013A16` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8E72`](../native-code/x1/x1-pool-f793-0d.md) | `82:8E72` | `010E72` | 8/8 | 3 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8E85`](../native-code/x1/x1-pool-f793-0d.md) | `82:8E85` | `010E85` | 8/8 | 3 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8E9D`](../native-code/x1/x1-pool-f793-0d.md) | `82:8E9D` | `010E9D` | 8/8 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8EC8`](../native-code/x1/x1-pool-f793-0d.md) | `82:8EC8` | `010EC8` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8EFA`](../native-code/x1/x1-pool-f793-0d.md) | `82:8EFA` | `010EFA` | 8/8 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8F16`](../native-code/x1/x1-pool-f793-0d.md) | `82:8F16` | `010F16` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8F22`](../native-code/x1/x1-pool-f793-0d.md) | `82:8F22` | `010F22` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8F26`](../native-code/x1/x1-pool-f793-0d.md) | `82:8F26` | `010F26` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8F4B`](../native-code/x1/x1-pool-f793-0d.md) | `82:8F4B` | `010F4B` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8FDC`](../native-code/x1/x1-pool-f793-0d.md) | `82:8FDC` | `010FDC` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:9002`](../native-code/x1/x1-pool-f793-0d.md) | `82:9002` | `011002` | 8/16 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:901F`](../native-code/x1/x1-pool-f793-0d.md) | `82:901F` | `01101F` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8EAA`](../native-code/x1/x1-pool-f793-0d.md) | `82:8EAA` | `010EAA` | 16/8 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8ED7`](../native-code/x1/x1-pool-f793-0d.md) | `82:8ED7` | `010ED7` | 16/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8EFE`](../native-code/x1/x1-pool-f793-0d.md) | `82:8EFE` | `010EFE` | 8/8 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8F02`](../native-code/x1/x1-pool-f793-0d.md) | `82:8F02` | `010F02` | 8/8 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:8F4F`](../native-code/x1/x1-pool-f793-0d.md) | `82:8F4F` | `010F4F` | 8/8 | 1 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:B9E4`](../native-code/x1/x1-pool-f793-0d.md) | `82:B9E4` | `0139E4` | 8/16 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:B9F2`](../native-code/x1/x1-pool-f793-0d.md) | `82:B9F2` | `0139F2` | 16/16 | 2 | — | Bee Blader burst rounds and turning missiles |
| X1 | [`82:B9B0`](../native-code/x1/x1-pool-f793-0d.md) | `82:B9B0` | `0139B0` | 8/8 | 3 | — | Bee Blader burst rounds and turning missiles |

## X1 Mandrill dash, terrain geometry and wall correction across both directions

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:A05B`](../native-code/x1/x1-shared-88a068.md) | `88:A05B` | `04205B` | 8/8 | 2 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0A6`](../native-code/x1/x1-shared-88a068.md) | `88:A0A6` | `0420A6` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0CE`](../native-code/x1/x1-shared-88a068.md) | `88:A0CE` | `0420CE` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0FF`](../native-code/x1/x1-shared-88a068.md) | `88:A0FF` | `0420FF` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A10D`](../native-code/x1/x1-shared-88a068.md) | `88:A10D` | `04210D` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A122`](../native-code/x1/x1-shared-88a068.md) | `88:A122` | `042122` | 8/8 | 2 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A146`](../native-code/x1/x1-shared-88a068.md) | `88:A146` | `042146` | 8/8 | 2 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0D6`](../native-code/x1/x1-shared-88a068.md) | `88:A0D6` | `0420D6` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0DF`](../native-code/x1/x1-shared-88a068.md) | `88:A0DF` | `0420DF` | 16/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0E3`](../native-code/x1/x1-shared-88a068.md) | `88:A0E3` | `0420E3` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0E9`](../native-code/x1/x1-shared-88a068.md) | `88:A0E9` | `0420E9` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A0FB`](../native-code/x1/x1-shared-88a068.md) | `88:A0FB` | `0420FB` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A104`](../native-code/x1/x1-shared-88a068.md) | `88:A104` | `042104` | 16/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:A108`](../native-code/x1/x1-shared-88a068.md) | `88:A108` | `042108` | 8/8 | 1 | — | Spark Mandrill running punch, stationary fallback and impact gates |

## Slidame attachment rollback, trail pressure and field list admission

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:AD40`](../native-code/x2/x2-actor-slidame.md) | `01:AD40` | `00AD40` | 8/8 | 4 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AE26`](../native-code/x2/x2-actor-slidame.md) | `01:AE26` | `00AE26` | 8/8 | 4 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AEEA`](../native-code/x2/x2-actor-slidame.md) | `01:AEEA` | `00AEEA` | 8/16 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AEFA`](../native-code/x2/x2-actor-slidame.md) | `01:AEFA` | `00AEFA` | 8/8 | 4 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AF5B`](../native-code/x2/x2-actor-slidame.md) | `01:AF5B` | `00AF5B` | 8/8 | 3 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AF86`](../native-code/x2/x2-actor-slidame.md) | `01:AF86` | `00AF86` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B0D5`](../native-code/x2/x2-actor-slidame.md) | `01:B0D5` | `00B0D5` | 8/8 | 3 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B0F8`](../native-code/x2/x2-actor-slidame.md) | `01:B0F8` | `00B0F8` | 8/8 | 5 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B158`](../native-code/x2/x2-actor-slidame.md) | `01:B158` | `00B158` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B248`](../native-code/x2/x2-actor-slidame.md) | `01:B248` | `00B248` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B252`](../native-code/x2/x2-actor-slidame.md) | `01:B252` | `00B252` | 8/16 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B2D0`](../native-code/x2/x2-actor-slidame.md) | `01:B2D0` | `00B2D0` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B39B`](../native-code/x2/x2-actor-slidame.md) | `01:B39B` | `00B39B` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B41D`](../native-code/x2/x2-actor-slidame.md) | `01:B41D` | `00B41D` | 16/16 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:E812`](../native-code/x2/x2-actor-slidame.md) | `01:E812` | `00E812` | 8/8 | 3 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:E8D7`](../native-code/x2/x2-actor-slidame.md) | `01:E8D7` | `00E8D7` | 8/8 | 3 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:E90A`](../native-code/x2/x2-actor-slidame.md) | `01:E90A` | `00E90A` | 8/16 | 3 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:E955`](../native-code/x2/x2-actor-slidame.md) | `01:E955` | `00E955` | 8/16 | 2 | — | Slidame body ownership and the two attachment paths |

## X3 rematch scheduler, retained source intervals and staged transfers

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:B1DC`](../native-code/x3/x3-service-00b1dc.md) | `00:B1DC` | `0031DC` | 8/8 | 1 | — | Deferred object loads and scatter transfers at boss transitions |
| X3 | [`00:B231`](../native-code/x3/x3-service-00b1dc.md) | `00:B231` | `003231` | 8/16 | 1 | — | Deferred object loads and scatter transfers at boss transitions |
| X3 | [`00:B27B`](../native-code/x3/x3-service-00b1dc.md) | `00:B27B` | `00327B` | 8/16 | 1 | — | Deferred object loads and scatter transfers at boss transitions |
| X3 | [`00:B280`](../native-code/x3/x3-service-00b1dc.md) | `00:B280` | `003280` | 8/16 | 1 | — | Deferred object loads and scatter transfers at boss transitions |
| X3 | [`00:B365`](../native-code/x3/x3-service-00b1dc.md) | `00:B365` | `003365` | 16/16 | 1 | — | Deferred object loads and scatter transfers at boss transitions |
| X3 | [`00:B7AC`](../native-code/x3/x3-resource-worker.md) | `00:B7AC` | `0037AC` | 8/16 | 1 | — | Staging worker, history copies and scheduling checkpoints |
| X3 | [`00:B7EB`](../native-code/x3/x3-resource-worker.md) | `00:B7EB` | `0037EB` | 8/16 | 1 | — | Staging worker, history copies and scheduling checkpoints |

## X1 Mandrill ceiling stride, biased wall checks and vertical drop

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:9F37`](../native-code/x1/x1-shared-889f37.md) | `88:9F37` | `041F37` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9F59`](../native-code/x1/x1-shared-889f37.md) | `88:9F59` | `041F59` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9F7A`](../native-code/x1/x1-shared-889f37.md) | `88:9F7A` | `041F7A` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9F8D`](../native-code/x1/x1-shared-889f37.md) | `88:9F8D` | `041F8D` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FA6`](../native-code/x1/x1-shared-889f37.md) | `88:9FA6` | `041FA6` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FCB`](../native-code/x1/x1-shared-889f37.md) | `88:9FCB` | `041FCB` | 16/8 | 2 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FCD`](../native-code/x1/x1-shared-889f37.md) | `88:9FCD` | `041FCD` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FEB`](../native-code/x1/x1-shared-889f37.md) | `88:9FEB` | `041FEB` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:A002`](../native-code/x1/x1-shared-889f37.md) | `88:A002` | `042002` | 8/8 | 2 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:A032`](../native-code/x1/x1-shared-889f37.md) | `88:A032` | `042032` | 8/8 | 2 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9F61`](../native-code/x1/x1-shared-889f37.md) | `88:9F61` | `041F61` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9F6B`](../native-code/x1/x1-shared-889f37.md) | `88:9F6B` | `041F6B` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FA2`](../native-code/x1/x1-shared-889f37.md) | `88:9FA2` | `041FA2` | 16/8 | 1 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FBF`](../native-code/x1/x1-shared-889f37.md) | `88:9FBF` | `041FBF` | 16/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FC7`](../native-code/x1/x1-shared-889f37.md) | `88:9FC7` | `041FC7` | 16/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FCF`](../native-code/x1/x1-shared-889f37.md) | `88:9FCF` | `041FCF` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FDF`](../native-code/x1/x1-shared-889f37.md) | `88:9FDF` | `041FDF` | 16/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:9FE9`](../native-code/x1/x1-shared-889f37.md) | `88:9FE9` | `041FE9` | 8/8 | 3 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:A00B`](../native-code/x1/x1-shared-889f37.md) | `88:A00B` | `04200B` | 16/8 | 2 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:A01B`](../native-code/x1/x1-shared-889f37.md) | `88:A01B` | `04201B` | 8/8 | 2 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:A02D`](../native-code/x1/x1-shared-889f37.md) | `88:A02D` | `04202D` | 8/8 | 2 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |
| X1 | [`88:A046`](../native-code/x1/x1-shared-889f37.md) | `88:A046` | `042046` | 8/8 | 2 | — | Spark Mandrill ceiling grab, marker-indexed traverse and release |

## Slidame field closure and ordered terrain restoration

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:AF8E`](../native-code/x2/x2-actor-slidame.md) | `01:AF8E` | `00AF8E` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AFE0`](../native-code/x2/x2-actor-slidame.md) | `01:AFE0` | `00AFE0` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B002`](../native-code/x2/x2-actor-slidame.md) | `01:B002` | `00B002` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B013`](../native-code/x2/x2-actor-slidame.md) | `01:B013` | `00B013` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B020`](../native-code/x2/x2-actor-slidame.md) | `01:B020` | `00B020` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B035`](../native-code/x2/x2-actor-slidame.md) | `01:B035` | `00B035` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B051`](../native-code/x2/x2-actor-slidame.md) | `01:B051` | `00B051` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B082`](../native-code/x2/x2-actor-slidame.md) | `01:B082` | `00B082` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B099`](../native-code/x2/x2-actor-slidame.md) | `01:B099` | `00B099` | 8/16 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B09E`](../native-code/x2/x2-actor-slidame.md) | `01:B09E` | `00B09E` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B0AD`](../native-code/x2/x2-actor-slidame.md) | `01:B0AD` | `00B0AD` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B194`](../native-code/x2/x2-actor-slidame.md) | `01:B194` | `00B194` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B1AA`](../native-code/x2/x2-actor-slidame.md) | `01:B1AA` | `00B1AA` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B31A`](../native-code/x2/x2-actor-slidame.md) | `01:B31A` | `00B31A` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B322`](../native-code/x2/x2-actor-slidame.md) | `01:B322` | `00B322` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B370`](../native-code/x2/x2-actor-slidame.md) | `01:B370` | `00B370` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:E95D`](../native-code/x2/x2-actor-slidame.md) | `01:E95D` | `00E95D` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:D696`](../native-code/x2/x2-pool-f59a-03.md) | `01:D696` | `00D696` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D6A4`](../native-code/x2/x2-pool-f59a-03.md) | `01:D6A4` | `00D6A4` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D6AC`](../native-code/x2/x2-pool-f59a-03.md) | `01:D6AC` | `00D6AC` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D718`](../native-code/x2/x2-pool-f59a-03.md) | `01:D718` | `00D718` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D772`](../native-code/x2/x2-pool-f59a-03.md) | `01:D772` | `00D772` | 8/16 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D7D8`](../native-code/x2/x2-pool-f59a-03.md) | `01:D7D8` | `00D7D8` | 16/16 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D7EC`](../native-code/x2/x2-pool-f59a-03.md) | `01:D7EC` | `00D7EC` | 8/16 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D7FA`](../native-code/x2/x2-pool-f59a-03.md) | `01:D7FA` | `00D7FA` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D8EA`](../native-code/x2/x2-pool-f59a-03.md) | `01:D8EA` | `00D8EA` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |

## X3 stage selection, eight preview scripts and return grants

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:BF32`](../native-code/x3/x3-shared-00bf32.md) | `00:BF32` | `003F32` | 8/8 | 1 | — | Optional stage entry, temporary object directory and return to play |
| X3 | [`00:BF6D`](../native-code/x3/x3-shared-00bf32.md) | `00:BF6D` | `003F6D` | 8/8 | 1 | — | Optional stage entry, temporary object directory and return to play |
| X3 | [`00:BF78`](../native-code/x3/x3-shared-00bf32.md) | `00:BF78` | `003F78` | 8/8 | 1 | — | Optional stage entry, temporary object directory and return to play |
| X3 | [`00:BF96`](../native-code/x3/x3-shared-00bf32.md) | `00:BF96` | `003F96` | 8/8 | 1 | — | Optional stage entry, temporary object directory and return to play |
| X3 | [`00:BF9A`](../native-code/x3/x3-shared-00bf32.md) | `00:BF9A` | `003F9A` | 8/8 | 1 | — | Optional stage entry, temporary object directory and return to play |

## X3 stage selection with all weapons and the retained page latch

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:C236`](../native-code/x3/x3-stage-route.md) | `00:C236` | `004236` | 8/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C244`](../native-code/x3/x3-stage-route.md) | `00:C244` | `004244` | 8/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C258`](../native-code/x3/x3-stage-route.md) | `00:C258` | `004258` | 8/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C266`](../native-code/x3/x3-stage-route.md) | `00:C266` | `004266` | 8/8 | 2 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C268`](../native-code/x3/x3-stage-route.md) | `00:C268` | `004268` | 8/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C289`](../native-code/x3/x3-stage-route.md) | `00:C289` | `004289` | 8/16 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C2AA`](../native-code/x3/x3-stage-route.md) | `00:C2AA` | `0042AA` | 8/16 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C44A`](../native-code/x3/x3-stage-route.md) | `00:C44A` | `00444A` | 8/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C4AF`](../native-code/x3/x3-stage-route.md) | `00:C4AF` | `0044AF` | 8/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`00:C522`](../native-code/x3/x3-stage-route.md) | `00:C522` | `004522` | 8/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |
| X3 | [`03:80F6`](../native-code/x3/x3-stage-route.md) | `03:80F6` | `0180F6` | 16/8 | 1 | — | Stage completion, Stage Select confirmation and the next stage |

## X1 Mandrill leap, Shotgun Ice interruption and re-entry on the choice visit

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:A17D`](../native-code/x1/x1-shared-88a17d.md) | `88:A17D` | `04217D` | 8/8 | 3 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A195`](../native-code/x1/x1-shared-88a17d.md) | `88:A195` | `042195` | 16/8 | 3 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1A3`](../native-code/x1/x1-shared-88a17d.md) | `88:A1A3` | `0421A3` | 8/8 | 3 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1AD`](../native-code/x1/x1-shared-88a17d.md) | `88:A1AD` | `0421AD` | 8/8 | 3 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1B4`](../native-code/x1/x1-shared-88a17d.md) | `88:A1B4` | `0421B4` | 8/8 | 3 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1BD`](../native-code/x1/x1-shared-88a17d.md) | `88:A1BD` | `0421BD` | 16/8 | 3 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1C1`](../native-code/x1/x1-shared-88a17d.md) | `88:A1C1` | `0421C1` | 8/8 | 3 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1D1`](../native-code/x1/x1-shared-88a17d.md) | `88:A1D1` | `0421D1` | 8/8 | 2 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1E4`](../native-code/x1/x1-shared-88a17d.md) | `88:A1E4` | `0421E4` | 8/8 | 2 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A1F8`](../native-code/x1/x1-shared-88a17d.md) | `88:A1F8` | `0421F8` | 8/8 | 2 | — | Spark Mandrill leap, landing and the simultaneous attack decision |
| X1 | [`88:A275`](../native-code/x1/x1-shared-88a275.md) | `88:A275` | `042275` | 8/8 | 3 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A277`](../native-code/x1/x1-shared-88a275.md) | `88:A277` | `042277` | 8/8 | 3 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A283`](../native-code/x1/x1-shared-88a275.md) | `88:A283` | `042283` | 16/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A295`](../native-code/x1/x1-shared-88a275.md) | `88:A295` | `042295` | 8/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A298`](../native-code/x1/x1-shared-88a275.md) | `88:A298` | `042298` | 8/8 | 2 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A29D`](../native-code/x1/x1-shared-88a275.md) | `88:A29D` | `04229D` | 8/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2A6`](../native-code/x1/x1-shared-88a275.md) | `88:A2A6` | `0422A6` | 16/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2AA`](../native-code/x1/x1-shared-88a275.md) | `88:A2AA` | `0422AA` | 8/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2B6`](../native-code/x1/x1-shared-88a275.md) | `88:A2B6` | `0422B6` | 8/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2C6`](../native-code/x1/x1-shared-88a275.md) | `88:A2C6` | `0422C6` | 8/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2CA`](../native-code/x1/x1-shared-88a275.md) | `88:A2CA` | `0422CA` | 8/8 | 1 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2CD`](../native-code/x1/x1-shared-88a275.md) | `88:A2CD` | `0422CD` | 8/8 | 3 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2D7`](../native-code/x1/x1-shared-88a275.md) | `88:A2D7` | `0422D7` | 8/8 | 3 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:A2DC`](../native-code/x1/x1-shared-88a275.md) | `88:A2DC` | `0422DC` | 8/8 | 3 | — | Spark Mandrill airborne freeze, grounded hold and thaw eligibility |
| X1 | [`88:9D51`](../native-code/x1/x1-spark-mandrill.md) | `88:9D51` | `041D51` | 8/8 | 1 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9D78`](../native-code/x1/x1-spark-mandrill.md) | `88:9D78` | `041D78` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9DA1`](../native-code/x1/x1-spark-mandrill.md) | `88:9DA1` | `041DA1` | 16/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9DA5`](../native-code/x1/x1-spark-mandrill.md) | `88:9DA5` | `041DA5` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9DCF`](../native-code/x1/x1-spark-mandrill.md) | `88:9DCF` | `041DCF` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9DFA`](../native-code/x1/x1-spark-mandrill.md) | `88:9DFA` | `041DFA` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9E03`](../native-code/x1/x1-spark-mandrill.md) | `88:9E03` | `041E03` | 8/8 | 2 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9E09`](../native-code/x1/x1-spark-mandrill.md) | `88:9E09` | `041E09` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9E0D`](../native-code/x1/x1-spark-mandrill.md) | `88:9E0D` | `041E0D` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:9E16`](../native-code/x1/x1-spark-mandrill.md) | `88:9E16` | `041E16` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:A1FB`](../native-code/x1/x1-spark-mandrill.md) | `88:A1FB` | `0421FB` | 8/8 | 2 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:A32E`](../native-code/x1/x1-spark-mandrill.md) | `88:A32E` | `04232E` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:A330`](../native-code/x1/x1-spark-mandrill.md) | `88:A330` | `042330` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:A36B`](../native-code/x1/x1-spark-mandrill.md) | `88:A36B` | `04236B` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:A37D`](../native-code/x1/x1-spark-mandrill.md) | `88:A37D` | `04237D` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |
| X1 | [`88:A37F`](../native-code/x1/x1-spark-mandrill.md) | `88:A37F` | `04237F` | 8/8 | 3 | — | Spark Mandrill attack decisions and post-action interrupts |

## Slidame lethal hit, pickup draw and late fragment release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:AD4E`](../native-code/x2/x2-actor-slidame.md) | `01:AD4E` | `00AD4E` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AD5E`](../native-code/x2/x2-actor-slidame.md) | `01:AD5E` | `00AD5E` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AD64`](../native-code/x2/x2-actor-slidame.md) | `01:AD64` | `00AD64` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AD78`](../native-code/x2/x2-actor-slidame.md) | `01:AD78` | `00AD78` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AD88`](../native-code/x2/x2-actor-slidame.md) | `01:AD88` | `00AD88` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AD8E`](../native-code/x2/x2-actor-slidame.md) | `01:AD8E` | `00AD8E` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B12B`](../native-code/x2/x2-actor-slidame.md) | `01:B12B` | `00B12B` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B132`](../native-code/x2/x2-actor-slidame.md) | `01:B132` | `00B132` | 8/16 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:B156`](../native-code/x2/x2-actor-slidame.md) | `01:B156` | `00B156` | 16/16 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:D741`](../native-code/x2/x2-pool-f59a-03.md) | `01:D741` | `00D741` | 8/16 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`08:DFF5`](../native-code/x2/x2-shared-08e07f.md) | `08:DFF5` | `045FF5` | 8/8 | 2 | — | Sub-tank constructor at drop index six with zero weight |
| X2 | [`08:E03B`](../native-code/x2/x2-actor-hanged-reploid.md) | `08:E03B` | `04603B` | 8/16 | 1 | — | Hanged Reploid defeat, drops and fragment scheduling |
| X2 | [`01:F0C5`](../native-code/x2/x2-actor-4f.md) | `01:F0C5` | `00F0C5` | 16/16 | 2 | — | Vehicle contact clears an eight-cell strip |
| X2 | [`01:F0D2`](../native-code/x2/x2-actor-4f.md) | `01:F0D2` | `00F0D2` | 16/16 | 2 | — | Vehicle contact clears an eight-cell strip |

## Capsule markers, body admission and the first retained contact

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`13:C000`](../native-code/x3/x3-capsule.md) | `13:C000` | `09C000` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C00B`](../native-code/x3/x3-capsule.md) | `13:C00B` | `09C00B` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C031`](../native-code/x3/x3-capsule.md) | `13:C031` | `09C031` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C045`](../native-code/x3/x3-capsule.md) | `13:C045` | `09C045` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C065`](../native-code/x3/x3-capsule.md) | `13:C065` | `09C065` | 8/8 | 2 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C06D`](../native-code/x3/x3-capsule.md) | `13:C06D` | `09C06D` | 8/8 | 1 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C071`](../native-code/x3/x3-capsule.md) | `13:C071` | `09C071` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C075`](../native-code/x3/x3-capsule.md) | `13:C075` | `09C075` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C093`](../native-code/x3/x3-capsule.md) | `13:C093` | `09C093` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C145`](../native-code/x3/x3-capsule.md) | `13:C145` | `09C145` | 8/8 | 5 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C1C4`](../native-code/x3/x3-capsule.md) | `13:C1C4` | `09C1C4` | 8/8 | 2 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C1E7`](../native-code/x3/x3-capsule.md) | `13:C1E7` | `09C1E7` | 16/8 | 2 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C1EE`](../native-code/x3/x3-capsule.md) | `13:C1EE` | `09C1EE` | 8/8 | 1 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C20F`](../native-code/x3/x3-capsule.md) | `13:C20F` | `09C20F` | 8/8 | 1 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C214`](../native-code/x3/x3-capsule.md) | `13:C214` | `09C214` | 8/8 | 1 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C22F`](../native-code/x3/x3-capsule.md) | `13:C22F` | `09C22F` | 8/8 | 1 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C237`](../native-code/x3/x3-capsule.md) | `13:C237` | `09C237` | 8/8 | 1 | — | Capsule admission, chip refusals and reward selection |
| X3 | [`13:C45C`](../native-code/x3/x3-capsule.md) | `13:C45C` | `09C45C` | 8/8 | 1 | — | Capsule admission, chip refusals and reward selection |

## X3 pause groups, stage remap and deferred restore source

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:CB9A`](../native-code/x3/x3-shared-00cc03.md) | `00:CB9A` | `004B9A` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CB9C`](../native-code/x3/x3-shared-00cc03.md) | `00:CB9C` | `004B9C` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CBA2`](../native-code/x3/x3-shared-00cc03.md) | `00:CBA2` | `004BA2` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CBA4`](../native-code/x3/x3-shared-00cc03.md) | `00:CBA4` | `004BA4` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CBAA`](../native-code/x3/x3-shared-00cc03.md) | `00:CBAA` | `004BAA` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CBAC`](../native-code/x3/x3-shared-00cc03.md) | `00:CBAC` | `004BAC` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC00`](../native-code/x3/x3-shared-00cc03.md) | `00:CC00` | `004C00` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC03`](../native-code/x3/x3-shared-00cc03.md) | `00:CC03` | `004C03` | 8/8 | 3 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC0E`](../native-code/x3/x3-shared-00cc03.md) | `00:CC0E` | `004C0E` | 16/8 | 3 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC10`](../native-code/x3/x3-shared-00cc03.md) | `00:CC10` | `004C10` | 16/8 | 3 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC13`](../native-code/x3/x3-shared-00cc03.md) | `00:CC13` | `004C13` | 16/8 | 3 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC17`](../native-code/x3/x3-shared-00cc03.md) | `00:CC17` | `004C17` | 16/8 | 3 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC18`](../native-code/x3/x3-shared-00cc03.md) | `00:CC18` | `004C18` | 16/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC1D`](../native-code/x3/x3-shared-00cc03.md) | `00:CC1D` | `004C1D` | 16/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC1F`](../native-code/x3/x3-shared-00cc03.md) | `00:CC1F` | `004C1F` | 16/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC21`](../native-code/x3/x3-shared-00cc03.md) | `00:CC21` | `004C21` | 8/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC25`](../native-code/x3/x3-shared-00cc03.md) | `00:CC25` | `004C25` | 16/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |
| X3 | [`00:CC27`](../native-code/x3/x3-shared-00cc03.md) | `00:CC27` | `004C27` | 16/8 | 2 | — | Pause load groups, the stage $0E alias and the delayed restore source |

## X3 REX-2000 event admission, attack timers and solid movement

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`3C:CA25`](../native-code/x3/x3-actor-51.md) | `3C:CA25` | `1E4A25` | 8/8 | 2 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CA41`](../native-code/x3/x3-actor-51.md) | `3C:CA41` | `1E4A41` | 8/8 | 2 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CAAF`](../native-code/x3/x3-actor-51.md) | `3C:CAAF` | `1E4AAF` | 8/8 | 2 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CAD8`](../native-code/x3/x3-actor-51.md) | `3C:CAD8` | `1E4AD8` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CAEF`](../native-code/x3/x3-actor-51.md) | `3C:CAEF` | `1E4AEF` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CB21`](../native-code/x3/x3-actor-51.md) | `3C:CB21` | `1E4B21` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CB74`](../native-code/x3/x3-actor-51.md) | `3C:CB74` | `1E4B74` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CBA0`](../native-code/x3/x3-actor-51.md) | `3C:CBA0` | `1E4BA0` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CC19`](../native-code/x3/x3-actor-51.md) | `3C:CC19` | `1E4C19` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CC25`](../native-code/x3/x3-actor-51.md) | `3C:CC25` | `1E4C25` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CC48`](../native-code/x3/x3-actor-51.md) | `3C:CC48` | `1E4C48` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CD75`](../native-code/x3/x3-actor-51.md) | `3C:CD75` | `1E4D75` | 8/8 | 3 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CD85`](../native-code/x3/x3-actor-51.md) | `3C:CD85` | `1E4D85` | 8/8 | 2 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CD89`](../native-code/x3/x3-actor-51.md) | `3C:CD89` | `1E4D89` | 8/8 | 2 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CD8B`](../native-code/x3/x3-actor-51.md) | `3C:CD8B` | `1E4D8B` | 8/8 | 2 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CE01`](../native-code/x3/x3-actor-51.md) | `3C:CE01` | `1E4E01` | 8/8 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CE13`](../native-code/x3/x3-actor-51.md) | `3C:CE13` | `1E4E13` | 8/16 | 1 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:CE35`](../native-code/x3/x3-actor-51.md) | `3C:CE35` | `1E4E35` | 8/8 | 2 | — | Event $51 patrol, attack branches and timed room companion |
| X3 | [`3C:B357`](../native-code/x3/x3-actor-3e.md) | `3C:B357` | `1E3357` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B369`](../native-code/x3/x3-actor-3e.md) | `3C:B369` | `1E3369` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B387`](../native-code/x3/x3-actor-3e.md) | `3C:B387` | `1E3387` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B3C5`](../native-code/x3/x3-actor-3e.md) | `3C:B3C5` | `1E33C5` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B406`](../native-code/x3/x3-actor-3e.md) | `3C:B406` | `1E3406` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B468`](../native-code/x3/x3-actor-3e.md) | `3C:B468` | `1E3468` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B482`](../native-code/x3/x3-actor-3e.md) | `3C:B482` | `1E3482` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B4D2`](../native-code/x3/x3-actor-3e.md) | `3C:B4D2` | `1E34D2` | 8/8 | 2 | — | REX-2000 creates a parent and three timed terrain writers |
| X3 | [`3C:B4F1`](../native-code/x3/x3-actor-3e.md) | `3C:B4F1` | `1E34F1` | 8/8 | 1 | — | REX-2000 creates a parent and three timed terrain writers |

## Slidame field penetration, paired crush and player handoff

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:D822`](../native-code/x2/x2-pool-f59a-03.md) | `01:D822` | `00D822` | 8/8 | 2 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D839`](../native-code/x2/x2-pool-f59a-03.md) | `01:D839` | `00D839` | 8/16 | 2 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D850`](../native-code/x2/x2-pool-f59a-03.md) | `01:D850` | `00D850` | 16/16 | 2 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D865`](../native-code/x2/x2-pool-f59a-03.md) | `01:D865` | `00D865` | 16/16 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D87A`](../native-code/x2/x2-pool-f59a-03.md) | `01:D87A` | `00D87A` | 16/16 | 2 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D8B2`](../native-code/x2/x2-pool-f59a-03.md) | `01:D8B2` | `00D8B2` | 8/16 | 2 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D8E3`](../native-code/x2/x2-pool-f59a-03.md) | `01:D8E3` | `00D8E3` | 16/16 | 2 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D792`](../native-code/x2/x2-pool-f59a-03.md) | `01:D792` | `00D792` | 8/8 | 2 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:AD90`](../native-code/x2/x2-actor-slidame.md) | `01:AD90` | `00AD90` | 8/8 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:AD9C`](../native-code/x2/x2-actor-slidame.md) | `01:AD9C` | `00AD9C` | 8/16 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:ADB0`](../native-code/x2/x2-actor-slidame.md) | `01:ADB0` | `00ADB0` | 8/16 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:ADCB`](../native-code/x2/x2-actor-slidame.md) | `01:ADCB` | `00ADCB` | 8/16 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:ADD4`](../native-code/x2/x2-actor-slidame.md) | `01:ADD4` | `00ADD4` | 8/16 | 2 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:ADE8`](../native-code/x2/x2-actor-slidame.md) | `01:ADE8` | `00ADE8` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:ADEF`](../native-code/x2/x2-actor-slidame.md) | `01:ADEF` | `00ADEF` | 8/8 | 1 | — | Slidame body ownership and the two attachment paths |
| X2 | [`01:ADF3`](../native-code/x2/x2-actor-slidame.md) | `01:ADF3` | `00ADF3` | 8/16 | 2 | — | Slidame body ownership and the two attachment paths |

## Slidame field contact and the next wall kick

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`01:D786`](../native-code/x2/x2-pool-f59a-03.md) | `01:D786` | `00D786` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`01:D78A`](../native-code/x2/x2-pool-f59a-03.md) | `01:D78A` | `00D78A` | 8/8 | 1 | — | Slidame moving field contacts and side handshakes |
| X2 | [`08:D651`](../native-code/x2/x2-service-08d651.md) | `08:D651` | `045651` | 8/8 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:D65F`](../native-code/x2/x2-service-08d651.md) | `08:D65F` | `04565F` | 8/16 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:D664`](../native-code/x2/x2-service-08d651.md) | `08:D664` | `045664` | 8/16 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:D66E`](../native-code/x2/x2-service-08d651.md) | `08:D66E` | `04566E` | 8/16 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:98E8`](../native-code/x2/x2-service-08d651.md) | `08:98E8` | `0418E8` | 8/8 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:98EE`](../native-code/x2/x2-service-08d651.md) | `08:98EE` | `0418EE` | 8/8 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:98F9`](../native-code/x2/x2-service-08d651.md) | `08:98F9` | `0418F9` | 8/8 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:98FC`](../native-code/x2/x2-service-08d651.md) | `08:98FC` | `0418FC` | 8/8 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:BA47`](../native-code/x2/x2-service-08d651.md) | `08:BA47` | `043A47` | 8/8 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:BA50`](../native-code/x2/x2-service-08d651.md) | `08:BA50` | `043A50` | 8/8 | 1 | — | Actor overlap supplies a wall-kick side to the player |
| X2 | [`08:9438`](../native-code/x2/x2-player-states.md) | `08:9438` | `041438` | 8/8 | 1 | — | Player dispatch, walk startup and ground speed selection |
| X2 | [`00:CEA8`](../native-code/x2/x2-actor-blecker.md) | `00:CEA8` | `004EA8` | 8/8 | 1 | — | Blecker side contact and delayed projectile targeting |

## X3 capsule auxiliary step, signed increment and the zero-only arm

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:95DC`](../native-code/x3/x3-shared-0595ec.md) | `05:95DC` | `0295DC` | 8/8 | 1 | — | Cap Sigma ground volley and projectile capacity |
| X3 | [`05:985C`](../native-code/x3/x3-shared-0595ec.md) | `05:985C` | `02985C` | 8/8 | 1 | — | Cap Sigma ground volley and projectile capacity |

## X3 weapon dispatch and Hornet projectile cleanup with full and partial effect pools

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:DBF9`](../native-code/x3/x3-shared-00f826.md) | `00:DBF9` | `005BF9` | 16/8 | 2 | — | Weapon scan bridges for Spinning Blade and charged Tornado Fang |
| X3 | [`00:F826`](../native-code/x3/x3-shared-00f826.md) | `00:F826` | `007826` | 8/8 | 2 | — | Weapon scan bridges for Spinning Blade and charged Tornado Fang |
| X3 | [`00:F867`](../native-code/x3/x3-shared-00f826.md) | `00:F867` | `007867` | 8/8 | 1 | — | Weapon scan bridges for Spinning Blade and charged Tornado Fang |
| X3 | [`08:A506`](../native-code/x3/x3-shared-08a2fa.md) | `08:A506` | `042506` | 8/8 | 2 | — | Blast Hornet tracker display clock, target lock and expiry |

## X3 Neon Tiger guard, charged-shot lifetime and same-visit timeout

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`13:DED0`](../native-code/x3/x3-shared-13ded0.md) | `13:DED0` | `09DED0` | 8/8 | 5 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DED2`](../native-code/x3/x3-shared-13ded0.md) | `13:DED2` | `09DED2` | 8/8 | 5 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEDB`](../native-code/x3/x3-shared-13ded0.md) | `13:DEDB` | `09DEDB` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEDD`](../native-code/x3/x3-shared-13ded0.md) | `13:DEDD` | `09DEDD` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEDF`](../native-code/x3/x3-shared-13ded0.md) | `13:DEDF` | `09DEDF` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEE1`](../native-code/x3/x3-shared-13ded0.md) | `13:DEE1` | `09DEE1` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEE3`](../native-code/x3/x3-shared-13ded0.md) | `13:DEE3` | `09DEE3` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEE5`](../native-code/x3/x3-shared-13ded0.md) | `13:DEE5` | `09DEE5` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEE9`](../native-code/x3/x3-shared-13ded0.md) | `13:DEE9` | `09DEE9` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEEA`](../native-code/x3/x3-shared-13ded0.md) | `13:DEEA` | `09DEEA` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEEE`](../native-code/x3/x3-shared-13ded0.md) | `13:DEEE` | `09DEEE` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEF0`](../native-code/x3/x3-shared-13ded0.md) | `13:DEF0` | `09DEF0` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEF2`](../native-code/x3/x3-shared-13ded0.md) | `13:DEF2` | `09DEF2` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEF5`](../native-code/x3/x3-shared-13ded0.md) | `13:DEF5` | `09DEF5` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEF7`](../native-code/x3/x3-shared-13ded0.md) | `13:DEF7` | `09DEF7` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEFA`](../native-code/x3/x3-shared-13ded0.md) | `13:DEFA` | `09DEFA` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEFC`](../native-code/x3/x3-shared-13ded0.md) | `13:DEFC` | `09DEFC` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DEFE`](../native-code/x3/x3-shared-13ded0.md) | `13:DEFE` | `09DEFE` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF00`](../native-code/x3/x3-shared-13ded0.md) | `13:DF00` | `09DF00` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF02`](../native-code/x3/x3-shared-13ded0.md) | `13:DF02` | `09DF02` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF04`](../native-code/x3/x3-shared-13ded0.md) | `13:DF04` | `09DF04` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF07`](../native-code/x3/x3-shared-13ded0.md) | `13:DF07` | `09DF07` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF09`](../native-code/x3/x3-shared-13ded0.md) | `13:DF09` | `09DF09` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF0B`](../native-code/x3/x3-shared-13ded0.md) | `13:DF0B` | `09DF0B` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF0D`](../native-code/x3/x3-shared-13ded0.md) | `13:DF0D` | `09DF0D` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF11`](../native-code/x3/x3-shared-13ded0.md) | `13:DF11` | `09DF11` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF12`](../native-code/x3/x3-shared-13ded0.md) | `13:DF12` | `09DF12` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF15`](../native-code/x3/x3-shared-13ded0.md) | `13:DF15` | `09DF15` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF17`](../native-code/x3/x3-shared-13ded0.md) | `13:DF17` | `09DF17` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF19`](../native-code/x3/x3-shared-13ded0.md) | `13:DF19` | `09DF19` | 8/8 | 1 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF1B`](../native-code/x3/x3-shared-13ded0.md) | `13:DF1B` | `09DF1B` | 8/8 | 1 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF1D`](../native-code/x3/x3-shared-13ded0.md) | `13:DF1D` | `09DF1D` | 8/8 | 1 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF1E`](../native-code/x3/x3-shared-13ded0.md) | `13:DF1E` | `09DF1E` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF20`](../native-code/x3/x3-shared-13ded0.md) | `13:DF20` | `09DF20` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF24`](../native-code/x3/x3-shared-13ded0.md) | `13:DF24` | `09DF24` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF26`](../native-code/x3/x3-shared-13ded0.md) | `13:DF26` | `09DF26` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF27`](../native-code/x3/x3-shared-13ded0.md) | `13:DF27` | `09DF27` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF29`](../native-code/x3/x3-shared-13ded0.md) | `13:DF29` | `09DF29` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF2B`](../native-code/x3/x3-shared-13ded0.md) | `13:DF2B` | `09DF2B` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF2D`](../native-code/x3/x3-shared-13ded0.md) | `13:DF2D` | `09DF2D` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF2F`](../native-code/x3/x3-shared-13ded0.md) | `13:DF2F` | `09DF2F` | 8/8 | 1 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF32`](../native-code/x3/x3-shared-13ded0.md) | `13:DF32` | `09DF32` | 8/8 | 1 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF34`](../native-code/x3/x3-shared-13ded0.md) | `13:DF34` | `09DF34` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF37`](../native-code/x3/x3-shared-13ded0.md) | `13:DF37` | `09DF37` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF39`](../native-code/x3/x3-shared-13ded0.md) | `13:DF39` | `09DF39` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF3B`](../native-code/x3/x3-shared-13ded0.md) | `13:DF3B` | `09DF3B` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF3D`](../native-code/x3/x3-shared-13ded0.md) | `13:DF3D` | `09DF3D` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF3F`](../native-code/x3/x3-shared-13ded0.md) | `13:DF3F` | `09DF3F` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF41`](../native-code/x3/x3-shared-13ded0.md) | `13:DF41` | `09DF41` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF44`](../native-code/x3/x3-shared-13ded0.md) | `13:DF44` | `09DF44` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF45`](../native-code/x3/x3-shared-13ded0.md) | `13:DF45` | `09DF45` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF47`](../native-code/x3/x3-shared-13ded0.md) | `13:DF47` | `09DF47` | 8/8 | 4 | — | Neon Tiger can guard on the release visit, until the decision timer expires |
| X3 | [`13:DF49`](../native-code/x3/x3-shared-13ded0.md) | `13:DF49` | `09DF49` | 8/8 | 3 | — | Neon Tiger can guard on the release visit, until the decision timer expires |

## Croaker Hopper admission against the stage 02 weather queue

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:A653`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A653` | `03A653` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A65E`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A65E` | `03A65E` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A665`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A665` | `03A665` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A669`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A669` | `03A669` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A673`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A673` | `03A673` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A6A7`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A6A7` | `03A6A7` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A709`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A709` | `03A709` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A715`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A715` | `03A715` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A716`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A716` | `03A716` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A725`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A725` | `03A725` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A73B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A73B` | `03A73B` | 16/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A745`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A745` | `03A745` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A74B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A74B` | `03A74B` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A756`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A756` | `03A756` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A75C`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A75C` | `03A75C` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A762`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A762` | `03A762` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A79F`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A79F` | `03A79F` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7C4`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7C4` | `03A7C4` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:ABE3`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:ABE3` | `03ABE3` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC1B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC1B` | `03AC1B` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC25`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC25` | `03AC25` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`04:9928`](../native-code/x2/x2-actor-20.md) | `04:9928` | `021928` | 8/8 | 1 | — | Weapon hits that request weather changes |
| X2 | [`04:992C`](../native-code/x2/x2-actor-20.md) | `04:992C` | `02192C` | 8/8 | 1 | — | Weapon hits that request weather changes |
| X2 | [`07:F71E`](../native-code/x2/x2-pool-f653-19.md) | `07:F71E` | `03F71E` | 8/8 | 1 | — | Stage 02 weather queue, duplicate control and player displacement |
| X2 | [`07:F87E`](../native-code/x2/x2-pool-f653-19.md) | `07:F87E` | `03F87E` | 8/8 | 1 | — | Stage 02 weather queue, duplicate control and player displacement |
| X2 | [`07:F991`](../native-code/x2/x2-pool-f653-19.md) | `07:F991` | `03F991` | 8/8 | 1 | — | Stage 02 weather queue, duplicate control and player displacement |
| X2 | [`07:FA83`](../native-code/x2/x2-pool-f653-19.md) | `07:FA83` | `03FA83` | 8/8 | 1 | — | Stage 02 weather queue, duplicate control and player displacement |
| X2 | [`07:FC1E`](../native-code/x2/x2-pool-f653-19.md) | `07:FC1E` | `03FC1E` | 8/8 | 1 | — | Stage 02 weather queue, duplicate control and player displacement |
| X2 | [`07:FF37`](../native-code/x2/x2-pool-f653-19.md) | `07:FF37` | `03FF37` | 8/8 | 1 | — | Stage 02 weather queue, duplicate control and player displacement |

## Croaker Hopper pose gates and paired jump clocks

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:A799`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A799` | `03A799` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7A5`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7A5` | `03A7A5` | 16/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7A7`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7A7` | `03A7A7` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7B2`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7B2` | `03A7B2` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7BE`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7BE` | `03A7BE` | 8/16 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7C0`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7C0` | `03A7C0` | 8/16 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7CC`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7CC` | `03A7CC` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7E6`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7E6` | `03A7E6` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A7FD`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A7FD` | `03A7FD` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A80D`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A80D` | `03A80D` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A8A0`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A8A0` | `03A8A0` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A8AD`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A8AD` | `03A8AD` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A8D3`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A8D3` | `03A8D3` | 16/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A8DD`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A8DD` | `03A8DD` | 16/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A8E5`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A8E5` | `03A8E5` | 16/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A911`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A911` | `03A911` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A923`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A923` | `03A923` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A92D`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A92D` | `03A92D` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A936`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A936` | `03A936` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A93B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A93B` | `03A93B` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA12`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA12` | `03AA12` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA23`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA23` | `03AA23` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA50`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA50` | `03AA50` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA57`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA57` | `03AA57` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA6B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA6B` | `03AA6B` | 16/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA86`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA86` | `03AA86` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA94`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA94` | `03AA94` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA9D`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA9D` | `03AA9D` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AAA8`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAA8` | `03AAA8` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AAAD`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAAD` | `03AAAD` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AAC2`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAC2` | `03AAC2` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AAC5`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAC5` | `03AAC5` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AACA`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AACA` | `03AACA` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AADE`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AADE` | `03AADE` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AAE6`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAE6` | `03AAE6` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AAF4`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAF4` | `03AAF4` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AAFA`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAFA` | `03AAFA` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB5D`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB5D` | `03AB5D` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:ACFB`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:ACFB` | `03ACFB` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD04`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD04` | `03AD04` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD1B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD1B` | `03AD1B` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD23`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD23` | `03AD23` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD2B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD2B` | `03AD2B` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD38`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD38` | `03AD38` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD63`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD63` | `03AD63` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:ADFF`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:ADFF` | `03ADFF` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |

## Stage resumption, pickup return and checkpoint grants

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:A646`](../native-code/x3/x3-shared-00a646.md) | `00:A646` | `002646` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A6B8`](../native-code/x3/x3-shared-00a646.md) | `00:A6B8` | `0026B8` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A6EA`](../native-code/x3/x3-shared-00a646.md) | `00:A6EA` | `0026EA` | 8/8 | 2 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A735`](../native-code/x3/x3-shared-00a646.md) | `00:A735` | `002735` | 8/8 | 2 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A743`](../native-code/x3/x3-shared-00a646.md) | `00:A743` | `002743` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A7AE`](../native-code/x3/x3-shared-00a646.md) | `00:A7AE` | `0027AE` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A84A`](../native-code/x3/x3-shared-00a646.md) | `00:A84A` | `00284A` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A85C`](../native-code/x3/x3-shared-00a646.md) | `00:A85C` | `00285C` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A877`](../native-code/x3/x3-shared-00a646.md) | `00:A877` | `002877` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |
| X3 | [`00:A882`](../native-code/x3/x3-shared-00a646.md) | `00:A882` | `002882` | 8/8 | 1 | — | Acquisition setup, skip timing and two ignored armor checks |

## Stage completion signal and delay

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:9E59`](../native-code/x3/x3-shared-009e59.md) | `00:9E59` | `001E59` | 8/8 | 1 | — | Unconfirmed completion setup and the separately indexed wait |

## Final checkpoint and transition after the stage task

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:ABDE`](../native-code/x3/x3-shared-00abde.md) | `00:ABDE` | `002BDE` | 8/8 | 2 | — | Progress five, first checkpoint-four setup and the two task clocks |
| X3 | [`00:ABEE`](../native-code/x3/x3-shared-00abde.md) | `00:ABEE` | `002BEE` | 16/16 | 2 | — | Progress five, first checkpoint-four setup and the two task clocks |
| X3 | [`00:AC20`](../native-code/x3/x3-shared-00abde.md) | `00:AC20` | `002C20` | 16/16 | 2 | — | Progress five, first checkpoint-four setup and the two task clocks |
| X3 | [`00:AC70`](../native-code/x3/x3-shared-00abde.md) | `00:AC70` | `002C70` | 8/8 | 1 | — | Progress five, first checkpoint-four setup and the two task clocks |
| X3 | [`00:AC79`](../native-code/x3/x3-shared-00abde.md) | `00:AC79` | `002C79` | 8/8 | 1 | — | Progress five, first checkpoint-four setup and the two task clocks |
| X3 | [`00:AC9F`](../native-code/x3/x3-shared-00abde.md) | `00:AC9F` | `002C9F` | 8/8 | 1 | — | Progress five, first checkpoint-four setup and the two task clocks |
| X3 | [`00:ACB8`](../native-code/x3/x3-shared-00abde.md) | `00:ACB8` | `002CB8` | 8/8 | 1 | — | Progress five, first checkpoint-four setup and the two task clocks |
| X3 | [`00:AD57`](../native-code/x3/x3-shared-00abde.md) | `00:AD57` | `002D57` | 8/8 | 1 | — | Progress five, first checkpoint-four setup and the two task clocks |

## X1 player action $36, Flame Mammoth landing and two wall requests

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:923F`](../native-code/x1/x1-shared-81923f.md) | `81:923F` | `00923F` | 8/8 | 7 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9241`](../native-code/x1/x1-shared-81923f.md) | `81:9241` | `009241` | 8/8 | 7 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:924E`](../native-code/x1/x1-shared-81923f.md) | `81:924E` | `00924E` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9250`](../native-code/x1/x1-shared-81923f.md) | `81:9250` | `009250` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9254`](../native-code/x1/x1-shared-81923f.md) | `81:9254` | `009254` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9256`](../native-code/x1/x1-shared-81923f.md) | `81:9256` | `009256` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:925A`](../native-code/x1/x1-shared-81923f.md) | `81:925A` | `00925A` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:925C`](../native-code/x1/x1-shared-81923f.md) | `81:925C` | `00925C` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:925E`](../native-code/x1/x1-shared-81923f.md) | `81:925E` | `00925E` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9261`](../native-code/x1/x1-shared-81923f.md) | `81:9261` | `009261` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9263`](../native-code/x1/x1-shared-81923f.md) | `81:9263` | `009263` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9265`](../native-code/x1/x1-shared-81923f.md) | `81:9265` | `009265` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9267`](../native-code/x1/x1-shared-81923f.md) | `81:9267` | `009267` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9269`](../native-code/x1/x1-shared-81923f.md) | `81:9269` | `009269` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:926B`](../native-code/x1/x1-shared-81923f.md) | `81:926B` | `00926B` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:926C`](../native-code/x1/x1-shared-81923f.md) | `81:926C` | `00926C` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:926E`](../native-code/x1/x1-shared-81923f.md) | `81:926E` | `00926E` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9270`](../native-code/x1/x1-shared-81923f.md) | `81:9270` | `009270` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9271`](../native-code/x1/x1-shared-81923f.md) | `81:9271` | `009271` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9273`](../native-code/x1/x1-shared-81923f.md) | `81:9273` | `009273` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9275`](../native-code/x1/x1-shared-81923f.md) | `81:9275` | `009275` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9277`](../native-code/x1/x1-shared-81923f.md) | `81:9277` | `009277` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9279`](../native-code/x1/x1-shared-81923f.md) | `81:9279` | `009279` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:927B`](../native-code/x1/x1-shared-81923f.md) | `81:927B` | `00927B` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:927D`](../native-code/x1/x1-shared-81923f.md) | `81:927D` | `00927D` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9281`](../native-code/x1/x1-shared-81923f.md) | `81:9281` | `009281` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9283`](../native-code/x1/x1-shared-81923f.md) | `81:9283` | `009283` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9287`](../native-code/x1/x1-shared-81923f.md) | `81:9287` | `009287` | 8/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9289`](../native-code/x1/x1-shared-81923f.md) | `81:9289` | `009289` | 16/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:928B`](../native-code/x1/x1-shared-81923f.md) | `81:928B` | `00928B` | 16/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:928E`](../native-code/x1/x1-shared-81923f.md) | `81:928E` | `00928E` | 16/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:928F`](../native-code/x1/x1-shared-81923f.md) | `81:928F` | `00928F` | 16/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9290`](../native-code/x1/x1-shared-81923f.md) | `81:9290` | `009290` | 16/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9292`](../native-code/x1/x1-shared-81923f.md) | `81:9292` | `009292` | 16/8 | 3 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9294`](../native-code/x1/x1-shared-81923f.md) | `81:9294` | `009294` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:9298`](../native-code/x1/x1-shared-81923f.md) | `81:9298` | `009298` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:929C`](../native-code/x1/x1-shared-81923f.md) | `81:929C` | `00929C` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:929D`](../native-code/x1/x1-shared-81923f.md) | `81:929D` | `00929D` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:929F`](../native-code/x1/x1-shared-81923f.md) | `81:929F` | `00929F` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92A1`](../native-code/x1/x1-shared-81923f.md) | `81:92A1` | `0092A1` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92A3`](../native-code/x1/x1-shared-81923f.md) | `81:92A3` | `0092A3` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92A5`](../native-code/x1/x1-shared-81923f.md) | `81:92A5` | `0092A5` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92A7`](../native-code/x1/x1-shared-81923f.md) | `81:92A7` | `0092A7` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92A9`](../native-code/x1/x1-shared-81923f.md) | `81:92A9` | `0092A9` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92AD`](../native-code/x1/x1-shared-81923f.md) | `81:92AD` | `0092AD` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92AF`](../native-code/x1/x1-shared-81923f.md) | `81:92AF` | `0092AF` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92B1`](../native-code/x1/x1-shared-81923f.md) | `81:92B1` | `0092B1` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92B5`](../native-code/x1/x1-shared-81923f.md) | `81:92B5` | `0092B5` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92B9`](../native-code/x1/x1-shared-81923f.md) | `81:92B9` | `0092B9` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92BD`](../native-code/x1/x1-shared-81923f.md) | `81:92BD` | `0092BD` | 8/8 | 4 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92BE`](../native-code/x1/x1-shared-81923f.md) | `81:92BE` | `0092BE` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92C0`](../native-code/x1/x1-shared-81923f.md) | `81:92C0` | `0092C0` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92C2`](../native-code/x1/x1-shared-81923f.md) | `81:92C2` | `0092C2` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92C4`](../native-code/x1/x1-shared-81923f.md) | `81:92C4` | `0092C4` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92C6`](../native-code/x1/x1-shared-81923f.md) | `81:92C6` | `0092C6` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92C9`](../native-code/x1/x1-shared-81923f.md) | `81:92C9` | `0092C9` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92CD`](../native-code/x1/x1-shared-81923f.md) | `81:92CD` | `0092CD` | 8/8 | 5 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92CE`](../native-code/x1/x1-shared-81923f.md) | `81:92CE` | `0092CE` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92D0`](../native-code/x1/x1-shared-81923f.md) | `81:92D0` | `0092D0` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92D2`](../native-code/x1/x1-shared-81923f.md) | `81:92D2` | `0092D2` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92D4`](../native-code/x1/x1-shared-81923f.md) | `81:92D4` | `0092D4` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92D6`](../native-code/x1/x1-shared-81923f.md) | `81:92D6` | `0092D6` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92D8`](../native-code/x1/x1-shared-81923f.md) | `81:92D8` | `0092D8` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92DC`](../native-code/x1/x1-shared-81923f.md) | `81:92DC` | `0092DC` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92DE`](../native-code/x1/x1-shared-81923f.md) | `81:92DE` | `0092DE` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92E0`](../native-code/x1/x1-shared-81923f.md) | `81:92E0` | `0092E0` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92E2`](../native-code/x1/x1-shared-81923f.md) | `81:92E2` | `0092E2` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92E4`](../native-code/x1/x1-shared-81923f.md) | `81:92E4` | `0092E4` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`81:92E8`](../native-code/x1/x1-shared-81923f.md) | `81:92E8` | `0092E8` | 8/8 | 2 | — | Action $36 waits for a rebound before consuming the boss stagger timer |
| X1 | [`87:9732`](../native-code/x1/x1-flame-mammoth.md) | `87:9732` | `039732` | 8/8 | 3 | — | Flame Mammoth phase transitions, attack selection and burst resumption |
| X1 | [`88:A159`](../native-code/x1/x1-shared-88a068.md) | `88:A159` | `042159` | 8/8 | 2 | — | Spark Mandrill running punch, stationary fallback and impact gates |
| X1 | [`88:C1C9`](../native-code/x1/x1-actor-62.md) | `88:C1C9` | `0441C9` | 8/8 | 2 | — | D-Rex, the stage 0B controller and its linked enemy |
| X1 | [`84:A008`](../native-code/x1/x1-actor-62.md) | `84:A008` | `022008` | 8/8 | 5 | — | D-Rex, the stage 0B controller and its linked enemy |

## Two Croaker Hopper tosses and the inclusive return edge

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:A81A`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A81A` | `03A81A` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A827`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A827` | `03A827` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A844`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A844` | `03A844` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A855`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A855` | `03A855` | 8/16 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A856`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A856` | `03A856` | 8/16 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A861`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A861` | `03A861` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A86A`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A86A` | `03A86A` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A87C`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A87C` | `03A87C` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A885`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A885` | `03A885` | 8/16 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A88E`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A88E` | `03A88E` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A893`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A893` | `03A893` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC43`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC43` | `03AC43` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC55`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC55` | `03AC55` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC6D`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC6D` | `03AC6D` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC79`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC79` | `03AC79` | 16/16 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC85`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC85` | `03AC85` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC9F`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC9F` | `03AC9F` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:ACEC`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:ACEC` | `03ACEC` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD49`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD49` | `03AD49` | 16/16 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD54`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD54` | `03AD54` | 8/16 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD5C`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD5C` | `03AD5C` | 8/16 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD5F`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD5F` | `03AD5F` | 8/16 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:ADF9`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:ADF9` | `03ADF9` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AE08`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AE08` | `03AE08` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AE0C`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AE0C` | `03AE0C` | 8/8 | 5 | — | Croaker Hopper body, companion handoff and volley slots |

## Camera restoration during the final return to stage zero

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:ADE2`](../native-code/x3/x3-shared-00ade2.md) | `00:ADE2` | `002DE2` | 8/8 | 2 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:ADF8`](../native-code/x3/x3-shared-00ade2.md) | `00:ADF8` | `002DF8` | 16/8 | 1 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AE31`](../native-code/x3/x3-shared-00ade2.md) | `00:AE31` | `002E31` | 8/8 | 1 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AE59`](../native-code/x3/x3-shared-00ade2.md) | `00:AE59` | `002E59` | 8/8 | 1 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AE9E`](../native-code/x3/x3-shared-00ade2.md) | `00:AE9E` | `002E9E` | 8/8 | 2 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AEC7`](../native-code/x3/x3-shared-00ade2.md) | `00:AEC7` | `002EC7` | 8/8 | 2 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AED8`](../native-code/x3/x3-shared-00ade2.md) | `00:AED8` | `002ED8` | 8/8 | 1 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AEF4`](../native-code/x3/x3-shared-00ade2.md) | `00:AEF4` | `002EF4` | 8/8 | 1 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AF2A`](../native-code/x3/x3-shared-00ade2.md) | `00:AF2A` | `002F2A` | 8/8 | 1 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |
| X3 | [`00:AF38`](../native-code/x3/x3-shared-00ade2.md) | `00:AF38` | `002F38` | 8/8 | 1 | — | Checkpoint-four reload, overwritten right limit and the first two scroll records |

## Volt Kurageil port cleanup, indirect records and the interrupt consumer

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`3C:B949`](../native-code/x3/x3-actor-4a.md) | `3C:B949` | `1E3949` | 8/8 | 3 | — | Volt Kurageil port selection and return flight |
| X3 | [`3C:B971`](../native-code/x3/x3-actor-4a.md) | `3C:B971` | `1E3971` | 8/8 | 2 | — | Volt Kurageil port selection and return flight |
| X3 | [`3C:B99D`](../native-code/x3/x3-actor-4a.md) | `3C:B99D` | `1E399D` | 8/8 | 3 | — | Volt Kurageil port selection and return flight |
| X3 | [`3C:BE48`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE48` | `1E3E48` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE49`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE49` | `1E3E49` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE4C`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE4C` | `1E3E4C` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE4D`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE4D` | `1E3E4D` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE4E`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE4E` | `1E3E4E` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE51`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE51` | `1E3E51` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE52`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE52` | `1E3E52` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE54`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE54` | `1E3E54` | 16/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE57`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE57` | `1E3E57` | 16/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE5A`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE5A` | `1E3E5A` | 16/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE5C`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE5C` | `1E3E5C` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE5E`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE5E` | `1E3E5E` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE60`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE60` | `1E3E60` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE62`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE62` | `1E3E62` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE64`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE64` | `1E3E64` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE66`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE66` | `1E3E66` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE69`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE69` | `1E3E69` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE6A`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE6A` | `1E3E6A` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE6C`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE6C` | `1E3E6C` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE6F`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE6F` | `1E3E6F` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE70`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE70` | `1E3E70` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE72`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE72` | `1E3E72` | 16/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE74`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE74` | `1E3E74` | 16/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE77`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE77` | `1E3E77` | 16/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE79`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE79` | `1E3E79` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE7A`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE7A` | `1E3E7A` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE7B`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE7B` | `1E3E7B` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE7C`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE7C` | `1E3E7C` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE7D`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE7D` | `1E3E7D` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE7E`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE7E` | `1E3E7E` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE80`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE80` | `1E3E80` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE83`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE83` | `1E3E83` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE84`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE84` | `1E3E84` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE85`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE85` | `1E3E85` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE87`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE87` | `1E3E87` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE89`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE89` | `1E3E89` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE8B`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE8B` | `1E3E8B` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE8D`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE8D` | `1E3E8D` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BE8E`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BE8E` | `1E3E8E` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BEA7`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BEA7` | `1E3EA7` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BEA9`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BEA9` | `1E3EA9` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BEAC`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BEAC` | `1E3EAC` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BEAF`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BEAF` | `1E3EAF` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:227F`](../native-code/x3/x3-shared-3cbe48.md) | `08:827F` | `04027F` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2281`](../native-code/x3/x3-shared-3cbe48.md) | `08:8281` | `040281` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2283`](../native-code/x3/x3-shared-3cbe48.md) | `08:8283` | `040283` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2285`](../native-code/x3/x3-shared-3cbe48.md) | `08:8285` | `040285` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2288`](../native-code/x3/x3-shared-3cbe48.md) | `08:8288` | `040288` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:228A`](../native-code/x3/x3-shared-3cbe48.md) | `08:828A` | `04028A` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:228D`](../native-code/x3/x3-shared-3cbe48.md) | `08:828D` | `04028D` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:228E`](../native-code/x3/x3-shared-3cbe48.md) | `08:828E` | `04028E` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2290`](../native-code/x3/x3-shared-3cbe48.md) | `08:8290` | `040290` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2293`](../native-code/x3/x3-shared-3cbe48.md) | `08:8293` | `040293` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2296`](../native-code/x3/x3-shared-3cbe48.md) | `08:8296` | `040296` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:2299`](../native-code/x3/x3-shared-3cbe48.md) | `08:8299` | `040299` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:229C`](../native-code/x3/x3-shared-3cbe48.md) | `08:829C` | `04029C` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:229F`](../native-code/x3/x3-shared-3cbe48.md) | `08:829F` | `04029F` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22A2`](../native-code/x3/x3-shared-3cbe48.md) | `08:82A2` | `0402A2` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22A5`](../native-code/x3/x3-shared-3cbe48.md) | `08:82A5` | `0402A5` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22A8`](../native-code/x3/x3-shared-3cbe48.md) | `08:82A8` | `0402A8` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22AB`](../native-code/x3/x3-shared-3cbe48.md) | `08:82AB` | `0402AB` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22AC`](../native-code/x3/x3-shared-3cbe48.md) | `08:82AC` | `0402AC` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22AD`](../native-code/x3/x3-shared-3cbe48.md) | `08:82AD` | `0402AD` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22AE`](../native-code/x3/x3-shared-3cbe48.md) | `08:82AE` | `0402AE` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22AF`](../native-code/x3/x3-shared-3cbe48.md) | `08:82AF` | `0402AF` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22B2`](../native-code/x3/x3-shared-3cbe48.md) | `08:82B2` | `0402B2` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22B4`](../native-code/x3/x3-shared-3cbe48.md) | `08:82B4` | `0402B4` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22B7`](../native-code/x3/x3-shared-3cbe48.md) | `08:82B7` | `0402B7` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22BA`](../native-code/x3/x3-shared-3cbe48.md) | `08:82BA` | `0402BA` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22BC`](../native-code/x3/x3-shared-3cbe48.md) | `08:82BC` | `0402BC` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22BF`](../native-code/x3/x3-shared-3cbe48.md) | `08:82BF` | `0402BF` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22C0`](../native-code/x3/x3-shared-3cbe48.md) | `08:82C0` | `0402C0` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22C3`](../native-code/x3/x3-shared-3cbe48.md) | `08:82C3` | `0402C3` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22C5`](../native-code/x3/x3-shared-3cbe48.md) | `08:82C5` | `0402C5` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22C6`](../native-code/x3/x3-shared-3cbe48.md) | `08:82C6` | `0402C6` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22C8`](../native-code/x3/x3-shared-3cbe48.md) | `08:82C8` | `0402C8` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`7E:22CA`](../native-code/x3/x3-shared-3cbe48.md) | `08:82CA` | `0402CA` | 8/8 | 3 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:B913`](../native-code/x3/x3-shared-3cbe48.md) | `3C:B913` | `1E3913` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BA04`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BA04` | `1E3A04` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BA6D`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BA6D` | `1E3A6D` | 8/8 | 1 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BAA9`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BAA9` | `1E3AA9` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BB25`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BB25` | `1E3B25` | 8/8 | 1 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BB67`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BB67` | `1E3B67` | 8/8 | 2 | — | Volt Kurageil port transfer queue and its interrupt reader |
| X3 | [`3C:BBA2`](../native-code/x3/x3-shared-3cbe48.md) | `3C:BBA2` | `1E3BA2` | 8/8 | 1 | — | Volt Kurageil port transfer queue and its interrupt reader |

## X1 Sigma final prompts, worker completion, ramp and departure poll

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`88:CE54`](../native-code/x1/x1-actor-65.md) | `88:CE54` | `044E54` | 8/8 | 2 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CE6D`](../native-code/x1/x1-actor-65.md) | `88:CE6D` | `044E6D` | 8/8 | 1 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`88:CEDC`](../native-code/x1/x1-actor-65.md) | `88:CEDC` | `044EDC` | 8/8 | 2 | — | Sigma encounter and handoffs in stage $0C |
| X1 | [`83:F5E5`](../native-code/x1/x1-capsule.md) | `83:F5E5` | `01F5E5` | 8/8 | 2 | — | Capsule hologram, small-pool admission and dialogue opening |
| X1 | [`83:F5F1`](../native-code/x1/x1-capsule.md) | `83:F5F1` | `01F5F1` | 8/8 | 2 | — | Capsule hologram, small-pool admission and dialogue opening |
| X1 | [`83:F607`](../native-code/x1/x1-service-83f67e.md) | `83:F607` | `01F607` | 8/8 | 1 | — | Capsule window scanline tables and HDMA channel setup |
| X1 | [`80:E814`](../native-code/x1/x1-shared-80e9d8.md) | `80:E814` | `006814` | 8/8 | 2 | — | Text worker startup threshold, advance input and page marker |
| X1 | [`80:E81A`](../native-code/x1/x1-shared-80e9d8.md) | `80:E81A` | `00681A` | 8/8 | 2 | — | Text worker startup threshold, advance input and page marker |
| X1 | [`80:E82E`](../native-code/x1/x1-shared-80e9d8.md) | `80:E82E` | `00682E` | 8/8 | 1 | — | Text worker startup threshold, advance input and page marker |
| X1 | [`80:E833`](../native-code/x1/x1-shared-80e9d8.md) | `80:E833` | `006833` | 8/8 | 2 | — | Text worker startup threshold, advance input and page marker |
| X1 | [`84:A46D`](../native-code/x1/x1-service-84a4ab.md) | `84:A46D` | `02246D` | 8/16 | 1 | — | Small effect 02 from allocation through retirement |
| X1 | [`88:CEA6`](../native-code/x1/x1-shared-84a014.md) | `88:CEA6` | `044EA6` | 8/8 | 1 | — | Sigma terminal ramp, player action $34 and camera exit |
| X1 | [`81:91DD`](../native-code/x1/x1-shared-84a014.md) | `81:91DD` | `0091DD` | 8/8 | 1 | — | Sigma terminal ramp, player action $34 and camera exit |
| X1 | [`81:91FB`](../native-code/x1/x1-shared-84a014.md) | `81:91FB` | `0091FB` | 8/8 | 1 | — | Sigma terminal ramp, player action $34 and camera exit |
| X1 | [`81:922D`](../native-code/x1/x1-shared-84a014.md) | `81:922D` | `00922D` | 8/8 | 1 | — | Sigma terminal ramp, player action $34 and camera exit |
| X1 | [`81:9239`](../native-code/x1/x1-shared-84a014.md) | `81:9239` | `009239` | 8/8 | 1 | — | Sigma terminal ramp, player action $34 and camera exit |
| X1 | [`80:9AEE`](../native-code/x1/x1-boss-victory.md) | `80:9AEE` | `001AEE` | 8/8 | 2 | — | Boss victory flags and stage exit dispatch |
| X1 | [`80:9AF5`](../native-code/x1/x1-boss-victory.md) | `80:9AF5` | `001AF5` | 8/8 | 1 | — | Boss victory flags and stage exit dispatch |

## X1 post-exit scheduler, final scene and stage-zero checkpoint 3

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`80:9C09`](../native-code/x1/x1-boss-victory.md) | `80:9C09` | `001C09` | 8/8 | 2 | — | Boss victory flags and stage exit dispatch |
| X1 | [`80:A001`](../native-code/x1/x1-boss-victory.md) | `80:A001` | `002001` | 8/8 | 2 | — | Boss victory flags and stage exit dispatch |
| X1 | [`80:A03E`](../native-code/x1/x1-shared-80891b.md) | `80:A03E` | `00203E` | 8/8 | 1 | — | Transition display reset, direct-page aliases and deferred register writes |
| X1 | [`80:9C8F`](../native-code/x1/x1-shared-80a1ca.md) | `80:9C8F` | `001C8F` | 8/8 | 1 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:A045`](../native-code/x1/x1-shared-80a1ca.md) | `80:A045` | `002045` | 8/8 | 1 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:A165`](../native-code/x1/x1-shared-80a1ca.md) | `80:A165` | `002165` | 8/8 | 1 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:A18D`](../native-code/x1/x1-shared-80a1ca.md) | `80:A18D` | `00218D` | 8/8 | 1 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:A1A0`](../native-code/x1/x1-shared-80a1ca.md) | `80:A1A0` | `0021A0` | 8/8 | 1 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:A1B7`](../native-code/x1/x1-shared-80a1ca.md) | `80:A1B7` | `0021B7` | 8/8 | 1 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:A1BF`](../native-code/x1/x1-shared-80a1ca.md) | `80:A1BF` | `0021BF` | 8/8 | 1 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:9C92`](../native-code/x1/x1-shared-80a1ca.md) | `80:9C92` | `001C92` | 8/8 | 2 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:9C97`](../native-code/x1/x1-shared-80a1ca.md) | `80:9C97` | `001C97` | 8/8 | 2 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:9CA0`](../native-code/x1/x1-shared-80a1ca.md) | `80:9CA0` | `001CA0` | 8/8 | 2 | — | First post-Sigma record, equipment transfer and the enclosing scene clock |
| X1 | [`80:991B`](../native-code/x1/x1-checkpoint-loader.md) | `80:991B` | `00191B` | 8/8 | 2 | — | Checkpoint directory, camera preload and player handoff |
| X1 | [`80:995D`](../native-code/x1/x1-checkpoint-loader.md) | `80:995D` | `00195D` | 8/8 | 2 | — | Checkpoint directory, camera preload and player handoff |
| X1 | [`80:9967`](../native-code/x1/x1-checkpoint-loader.md) | `80:9967` | `001967` | 8/8 | 2 | — | Checkpoint directory, camera preload and player handoff |
| X1 | [`81:81D2`](../native-code/x1/x1-player-states.md) | `81:81D2` | `0081D2` | 8/8 | 1 | — | Player phase dispatch, retained floor contact and landing priority |

## Initial volley and fractional reuse of projectile slots on the next attack

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:A94A`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A94A` | `03A94A` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A957`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A957` | `03A957` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A98F`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A98F` | `03A98F` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A996`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A996` | `03A996` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A99B`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A99B` | `03A99B` | 8/8 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A9A4`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A9A4` | `03A9A4` | 8/16 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA00`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA00` | `03AA00` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AA05`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AA05` | `03AA05` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`01:CE56`](../native-code/x2/x2-actor-croaker-hopper.md) | `01:CE56` | `00CE56` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`01:CE85`](../native-code/x2/x2-actor-croaker-hopper.md) | `01:CE85` | `00CE85` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`01:CEA6`](../native-code/x2/x2-actor-croaker-hopper.md) | `01:CEA6` | `00CEA6` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`01:CEAA`](../native-code/x2/x2-actor-croaker-hopper.md) | `01:CEAA` | `00CEAA` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`00:DB1C`](../native-code/x2/x2-actor-croaker-hopper.md) | `00:DB1C` | `005B1C` | 16/16 | 3 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`00:D15A`](../native-code/x2/x2-actor-croaker-hopper.md) | `00:D15A` | `00515A` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`00:D17C`](../native-code/x2/x2-actor-croaker-hopper.md) | `00:D17C` | `00517C` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |

## Croaker Hopper retreat, child contact and draw consumption

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:AAFF`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AAFF` | `03AAFF` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB13`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB13` | `03AB13` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB20`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB20` | `03AB20` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB2F`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB2F` | `03AB2F` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB32`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB32` | `03AB32` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB75`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB75` | `03AB75` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB7D`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB7D` | `03AB7D` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB88`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB88` | `03AB88` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC39`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC39` | `03AC39` | 8/8 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC5C`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC5C` | `03AC5C` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD6F`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD6F` | `03AD6F` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD7A`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD7A` | `03AD7A` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD9C`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD9C` | `03AD9C` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`00:DA97`](../native-code/x2/x2-actor-croaker-hopper.md) | `00:DA97` | `005A97` | 8/16 | 2 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`03:EAC3`](../native-code/x2/x2-shared-03909e.md) | `03:EAC3` | `01EAC3` | 8/8 | 1 | — | Cannon Driver opening smoke, allocation order and retained fractions |
| X2 | [`03:EB03`](../native-code/x2/x2-shared-03909e.md) | `03:EB03` | `01EB03` | 8/8 | 1 | — | Cannon Driver opening smoke, allocation order and retained fractions |
| X2 | [`03:EBC3`](../native-code/x2/x2-shared-03909e.md) | `03:EBC3` | `01EBC3` | 8/8 | 1 | — | Cannon Driver opening smoke, allocation order and retained fractions |
| X2 | [`03:EBCB`](../native-code/x2/x2-shared-03909e.md) | `03:EBCB` | `01EBCB` | 8/8 | 1 | — | Cannon Driver opening smoke, allocation order and retained fractions |

## X3 final selection, task allocation and actor 66

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:AEC1`](../native-code/x3/x3-shared-00af4a.md) | `00:AEC1` | `002EC1` | 8/8 | 3 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:AF4A`](../native-code/x3/x3-shared-00af4a.md) | `00:AF4A` | `002F4A` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:AF91`](../native-code/x3/x3-shared-00af4a.md) | `00:AF91` | `002F91` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:AFA9`](../native-code/x3/x3-shared-00af4a.md) | `00:AFA9` | `002FA9` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:AFD0`](../native-code/x3/x3-shared-00af4a.md) | `00:AFD0` | `002FD0` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:AFE3`](../native-code/x3/x3-shared-00af4a.md) | `00:AFE3` | `002FE3` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:AFFB`](../native-code/x3/x3-shared-00af4a.md) | `00:AFFB` | `002FFB` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B00F`](../native-code/x3/x3-shared-00af4a.md) | `00:B00F` | `00300F` | 8/8 | 2 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B03A`](../native-code/x3/x3-shared-00af4a.md) | `00:B03A` | `00303A` | 8/16 | 2 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B03F`](../native-code/x3/x3-shared-00af4a.md) | `00:B03F` | `00303F` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B04F`](../native-code/x3/x3-shared-00af4a.md) | `00:B04F` | `00304F` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B069`](../native-code/x3/x3-shared-00af4a.md) | `00:B069` | `003069` | 16/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B1A9`](../native-code/x3/x3-shared-00af4a.md) | `00:B1A9` | `0031A9` | 8/8 | 2 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B1C9`](../native-code/x3/x3-shared-00af4a.md) | `00:B1C9` | `0031C9` | 8/8 | 1 | — | Seventeen post-scroll requests, the two task gates and the final window crossing |
| X3 | [`00:B12E`](../native-code/x3/x3-shared-00b12e.md) | `00:B12E` | `00312E` | 8/8 | 5 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`00:B14D`](../native-code/x3/x3-shared-00b12e.md) | `00:B14D` | `00314D` | 8/8 | 5 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`00:B15A`](../native-code/x3/x3-shared-00b12e.md) | `00:B15A` | `00315A` | 8/8 | 5 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`00:B15D`](../native-code/x3/x3-shared-00b12e.md) | `00:B15D` | `00315D` | 8/8 | 5 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`00:B1A6`](../native-code/x3/x3-shared-00b12e.md) | `00:B1A6` | `0031A6` | 16/16 | 5 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`02:F2A7`](../native-code/x3/x3-shared-00b12e.md) | `02:F2A7` | `0172A7` | 8/8 | 3 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`02:F456`](../native-code/x3/x3-shared-00b12e.md) | `02:F456` | `017456` | 8/8 | 3 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`02:F465`](../native-code/x3/x3-shared-00b12e.md) | `02:F465` | `017465` | 8/16 | 3 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |
| X3 | [`02:F477`](../native-code/x3/x3-shared-00b12e.md) | `02:F477` | `017477` | 8/8 | 3 | — | Actor 66 action 20, seventeen table positions and the shared release pointer |

## Return task, actor 6B admission and final seven offsets

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:B071`](../native-code/x3/x3-actor-6b.md) | `00:B071` | `003071` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B094`](../native-code/x3/x3-actor-6b.md) | `00:B094` | `003094` | 8/8 | 2 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B0A6`](../native-code/x3/x3-actor-6b.md) | `00:B0A6` | `0030A6` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B0CA`](../native-code/x3/x3-actor-6b.md) | `00:B0CA` | `0030CA` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B0D5`](../native-code/x3/x3-actor-6b.md) | `00:B0D5` | `0030D5` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B0EC`](../native-code/x3/x3-actor-6b.md) | `00:B0EC` | `0030EC` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B0F6`](../native-code/x3/x3-actor-6b.md) | `00:B0F6` | `0030F6` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B100`](../native-code/x3/x3-actor-6b.md) | `00:B100` | `003100` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B112`](../native-code/x3/x3-actor-6b.md) | `00:B112` | `003112` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`00:B11C`](../native-code/x3/x3-actor-6b.md) | `00:B11C` | `00311C` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`07:FBDB`](../native-code/x3/x3-actor-6b.md) | `07:FBDB` | `03FBDB` | 8/8 | 4 | — | Seven-step transfer with a separate task caller |
| X3 | [`07:FC18`](../native-code/x3/x3-actor-6b.md) | `07:FC18` | `03FC18` | 8/8 | 3 | — | Seven-step transfer with a separate task caller |
| X3 | [`07:FC22`](../native-code/x3/x3-actor-6b.md) | `07:FC22` | `03FC22` | 8/8 | 4 | — | Seven-step transfer with a separate task caller |
| X3 | [`7E:2079`](../native-code/x3/x3-actor-6b.md) | `08:8079` | `040079` | 8/16 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`80:DD10`](../native-code/x3/x3-actor-6b.md) | `80:DD10` | `005D10` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |
| X3 | [`80:FD1A`](../native-code/x3/x3-actor-6b.md) | `80:FD1A` | `007D1A` | 8/8 | 1 | — | Seven-step transfer with a separate task caller |

## X1 ordinary checkpoint descent, saved support and the first landing script

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X1 | [`81:89F0`](../native-code/x1/x1-shared-8189f0.md) | `81:89F0` | `0089F0` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:89F2`](../native-code/x1/x1-shared-8189f0.md) | `81:89F2` | `0089F2` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:89FB`](../native-code/x1/x1-shared-8189f0.md) | `81:89FB` | `0089FB` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:89FD`](../native-code/x1/x1-shared-8189f0.md) | `81:89FD` | `0089FD` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:89FF`](../native-code/x1/x1-shared-8189f0.md) | `81:89FF` | `0089FF` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A01`](../native-code/x1/x1-shared-8189f0.md) | `81:8A01` | `008A01` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A03`](../native-code/x1/x1-shared-8189f0.md) | `81:8A03` | `008A03` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A05`](../native-code/x1/x1-shared-8189f0.md) | `81:8A05` | `008A05` | 16/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A07`](../native-code/x1/x1-shared-8189f0.md) | `81:8A07` | `008A07` | 16/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A0A`](../native-code/x1/x1-shared-8189f0.md) | `81:8A0A` | `008A0A` | 16/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A0C`](../native-code/x1/x1-shared-8189f0.md) | `81:8A0C` | `008A0C` | 16/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A0E`](../native-code/x1/x1-shared-8189f0.md) | `81:8A0E` | `008A0E` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A10`](../native-code/x1/x1-shared-8189f0.md) | `81:8A10` | `008A10` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A14`](../native-code/x1/x1-shared-8189f0.md) | `81:8A14` | `008A14` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A16`](../native-code/x1/x1-shared-8189f0.md) | `81:8A16` | `008A16` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A1A`](../native-code/x1/x1-shared-8189f0.md) | `81:8A1A` | `008A1A` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A1B`](../native-code/x1/x1-shared-8189f0.md) | `81:8A1B` | `008A1B` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A1D`](../native-code/x1/x1-shared-8189f0.md) | `81:8A1D` | `008A1D` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A1F`](../native-code/x1/x1-shared-8189f0.md) | `81:8A1F` | `008A1F` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A21`](../native-code/x1/x1-shared-8189f0.md) | `81:8A21` | `008A21` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A23`](../native-code/x1/x1-shared-8189f0.md) | `81:8A23` | `008A23` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A25`](../native-code/x1/x1-shared-8189f0.md) | `81:8A25` | `008A25` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A27`](../native-code/x1/x1-shared-8189f0.md) | `81:8A27` | `008A27` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A29`](../native-code/x1/x1-shared-8189f0.md) | `81:8A29` | `008A29` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A2B`](../native-code/x1/x1-shared-8189f0.md) | `81:8A2B` | `008A2B` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A2D`](../native-code/x1/x1-shared-8189f0.md) | `81:8A2D` | `008A2D` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A2F`](../native-code/x1/x1-shared-8189f0.md) | `81:8A2F` | `008A2F` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A33`](../native-code/x1/x1-shared-8189f0.md) | `81:8A33` | `008A33` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A34`](../native-code/x1/x1-shared-8189f0.md) | `81:8A34` | `008A34` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A38`](../native-code/x1/x1-shared-8189f0.md) | `81:8A38` | `008A38` | 8/8 | 2 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A39`](../native-code/x1/x1-shared-8189f0.md) | `81:8A39` | `008A39` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A3B`](../native-code/x1/x1-shared-8189f0.md) | `81:8A3B` | `008A3B` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A3D`](../native-code/x1/x1-shared-8189f0.md) | `81:8A3D` | `008A3D` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A40`](../native-code/x1/x1-shared-8189f0.md) | `81:8A40` | `008A40` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |
| X1 | [`81:8A44`](../native-code/x1/x1-shared-8189f0.md) | `81:8A44` | `008A44` | 8/8 | 1 | — | Action $22 times the descending beam, terrain probe and landing |

## Croaker Hopper charge admission, exposed companion and hidden release

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:A6BF`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A6BF` | `03A6BF` | 8/8 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A6CD`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A6CD` | `03A6CD` | 8/8 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A6D3`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A6D3` | `03A6D3` | 8/8 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A6EB`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A6EB` | `03A6EB` | 8/16 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:A6EE`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:A6EE` | `03A6EE` | 8/16 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB43`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB43` | `03AB43` | 8/8 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AB51`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AB51` | `03AB51` | 16/8 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC38`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC38` | `03AC38` | 8/8 | 1 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AC3D`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AC3D` | `03AC3D` | 8/8 | 4 | — | Croaker Hopper body, companion handoff and volley slots |
| X2 | [`07:AD91`](../native-code/x2/x2-actor-croaker-hopper.md) | `07:AD91` | `03AD91` | 8/8 | 4 | — | Croaker Hopper body, companion handoff and volley slots |

## Final arena exit, delayed player launch and stage deadline

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`00:9C28`](../native-code/x3/x3-boss-victory.md) | `00:9C28` | `001C28` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`00:9D5F`](../native-code/x3/x3-boss-victory.md) | `00:9D5F` | `001D5F` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`00:D983`](../native-code/x3/x3-boss-victory.md) | `00:D983` | `005983` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`00:DD59`](../native-code/x3/x3-boss-victory.md) | `00:DD59` | `005D59` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:8000`](../native-code/x3/x3-boss-victory.md) | `04:8000` | `020000` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:8049`](../native-code/x3/x3-boss-victory.md) | `04:8049` | `020049` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:81D0`](../native-code/x3/x3-boss-victory.md) | `04:81D0` | `0201D0` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:823C`](../native-code/x3/x3-boss-victory.md) | `04:823C` | `02023C` | 8/8 | 2 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9CFD`](../native-code/x3/x3-boss-victory.md) | `04:9CFD` | `021CFD` | 8/8 | 2 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9D12`](../native-code/x3/x3-boss-victory.md) | `04:9D12` | `021D12` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9D54`](../native-code/x3/x3-boss-victory.md) | `04:9D54` | `021D54` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9D98`](../native-code/x3/x3-boss-victory.md) | `04:9D98` | `021D98` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9DB3`](../native-code/x3/x3-boss-victory.md) | `04:9DB3` | `021DB3` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9DD4`](../native-code/x3/x3-boss-victory.md) | `04:9DD4` | `021DD4` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9DE4`](../native-code/x3/x3-boss-victory.md) | `04:9DE4` | `021DE4` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9DF0`](../native-code/x3/x3-boss-victory.md) | `04:9DF0` | `021DF0` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9E18`](../native-code/x3/x3-boss-victory.md) | `04:9E18` | `021E18` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:9E8C`](../native-code/x3/x3-boss-victory.md) | `04:9E8C` | `021E8C` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:A855`](../native-code/x3/x3-boss-victory.md) | `04:A855` | `022855` | 8/8 | 1 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:A86C`](../native-code/x3/x3-boss-victory.md) | `04:A86C` | `02286C` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |
| X3 | [`04:B900`](../native-code/x3/x3-boss-victory.md) | `04:B900` | `023900` | 8/8 | 3 | — | Blizzard Buffalo, the stage $0D window and the two stage exit timers |

## Blast Hornet stage columns, terrain sampling and the suspended Hangerter

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`05:C38F`](../native-code/x3/x3-actor-4b.md) | `05:C38F` | `02C38F` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C3B1`](../native-code/x3/x3-actor-4b.md) | `05:C3B1` | `02C3B1` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C3C9`](../native-code/x3/x3-actor-4b.md) | `05:C3C9` | `02C3C9` | 16/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C3E8`](../native-code/x3/x3-actor-4b.md) | `05:C3E8` | `02C3E8` | 16/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C425`](../native-code/x3/x3-actor-4b.md) | `05:C425` | `02C425` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C43C`](../native-code/x3/x3-actor-4b.md) | `05:C43C` | `02C43C` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C446`](../native-code/x3/x3-actor-4b.md) | `05:C446` | `02C446` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C479`](../native-code/x3/x3-actor-4b.md) | `05:C479` | `02C479` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C48B`](../native-code/x3/x3-actor-4b.md) | `05:C48B` | `02C48B` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C49D`](../native-code/x3/x3-actor-4b.md) | `05:C49D` | `02C49D` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C4A3`](../native-code/x3/x3-actor-4b.md) | `05:C4A3` | `02C4A3` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C4BB`](../native-code/x3/x3-actor-4b.md) | `05:C4BB` | `02C4BB` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C4E1`](../native-code/x3/x3-actor-4b.md) | `05:C4E1` | `02C4E1` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C4F2`](../native-code/x3/x3-actor-4b.md) | `05:C4F2` | `02C4F2` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C500`](../native-code/x3/x3-actor-4b.md) | `05:C500` | `02C500` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C509`](../native-code/x3/x3-actor-4b.md) | `05:C509` | `02C509` | 16/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C510`](../native-code/x3/x3-actor-4b.md) | `05:C510` | `02C510` | 8/8 | 1 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C52C`](../native-code/x3/x3-actor-4b.md) | `05:C52C` | `02C52C` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C538`](../native-code/x3/x3-actor-4b.md) | `05:C538` | `02C538` | 8/16 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C564`](../native-code/x3/x3-actor-4b.md) | `05:C564` | `02C564` | 8/8 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C5BB`](../native-code/x3/x3-actor-4b.md) | `05:C5BB` | `02C5BB` | 16/16 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C5BF`](../native-code/x3/x3-actor-4b.md) | `05:C5BF` | `02C5BF` | 16/16 | 2 | — | A linked column becomes a repeating falling obstacle |
| X3 | [`05:C62D`](../native-code/x3/x3-actor-hangerter.md) | `05:C62D` | `02C62D` | 16/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`05:C65B`](../native-code/x3/x3-actor-hangerter.md) | `05:C65B` | `02C65B` | 8/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`05:C65D`](../native-code/x3/x3-actor-hangerter.md) | `05:C65D` | `02C65D` | 8/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`05:C665`](../native-code/x3/x3-actor-hangerter.md) | `05:C665` | `02C665` | 8/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`05:C667`](../native-code/x3/x3-actor-hangerter.md) | `05:C667` | `02C667` | 8/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`05:C671`](../native-code/x3/x3-actor-hangerter.md) | `05:C671` | `02C671` | 8/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`05:C695`](../native-code/x3/x3-actor-hangerter.md) | `05:C695` | `02C695` | 8/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`05:C69A`](../native-code/x3/x3-actor-hangerter.md) | `05:C69A` | `02C69A` | 8/8 | 2 | — | Hangerter, the Intro scene owner and the suspended Chimera |
| X3 | [`04:C194`](../native-code/x3/x3-service-04c0f7.md) | `04:C194` | `024194` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:C196`](../native-code/x3/x3-service-04c0f7.md) | `04:C196` | `024196` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:C19A`](../native-code/x3/x3-service-04c0f7.md) | `04:C19A` | `02419A` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:C19F`](../native-code/x3/x3-service-04c0f7.md) | `04:C19F` | `02419F` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:C1B8`](../native-code/x3/x3-service-04c0f7.md) | `04:C1B8` | `0241B8` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:C1C3`](../native-code/x3/x3-service-04c0f7.md) | `04:C1C3` | `0241C3` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:C1CF`](../native-code/x3/x3-service-04c0f7.md) | `04:C1CF` | `0241CF` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:C1DA`](../native-code/x3/x3-service-04c0f7.md) | `04:C1DA` | `0241DA` | 8/16 | 1 | — | Terrain probes, position restoration and contact bits |
| X3 | [`04:CCA7`](../native-code/x3/x3-buster-hit.md) | `04:CCA7` | `024CA7` | 8/16 | 3 | — | Normal buster slot dispatch, launch and receiver contact |
| X3 | [`04:CF3D`](../native-code/x3/x3-buster-hit.md) | `04:CF3D` | `024F3D` | 8/16 | 3 | — | Normal buster slot dispatch, launch and receiver contact |

## Sole Solar attack or cancellation from the applied weather

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X2 | [`07:AE25`](../native-code/x2/x2-actor-sole-solar.md) | `07:AE25` | `03AE25` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AE30`](../native-code/x2/x2-actor-sole-solar.md) | `07:AE30` | `03AE30` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AE66`](../native-code/x2/x2-actor-sole-solar.md) | `07:AE66` | `03AE66` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AEAF`](../native-code/x2/x2-actor-sole-solar.md) | `07:AEAF` | `03AEAF` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AEBC`](../native-code/x2/x2-actor-sole-solar.md) | `07:AEBC` | `03AEBC` | 8/16 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AEF6`](../native-code/x2/x2-actor-sole-solar.md) | `07:AEF6` | `03AEF6` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF01`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF01` | `03AF01` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF07`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF07` | `03AF07` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF1F`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF1F` | `03AF1F` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF2D`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF2D` | `03AF2D` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF32`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF32` | `03AF32` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF44`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF44` | `03AF44` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF55`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF55` | `03AF55` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF64`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF64` | `03AF64` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF73`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF73` | `03AF73` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF81`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF81` | `03AF81` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF86`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF86` | `03AF86` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AF99`](../native-code/x2/x2-actor-sole-solar.md) | `07:AF99` | `03AF99` | 8/16 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AFD8`](../native-code/x2/x2-actor-sole-solar.md) | `07:AFD8` | `03AFD8` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AFE8`](../native-code/x2/x2-actor-sole-solar.md) | `07:AFE8` | `03AFE8` | 8/16 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:AFF9`](../native-code/x2/x2-actor-sole-solar.md) | `07:AFF9` | `03AFF9` | 8/16 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B003`](../native-code/x2/x2-actor-sole-solar.md) | `07:B003` | `03B003` | 8/16 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B01C`](../native-code/x2/x2-actor-sole-solar.md) | `07:B01C` | `03B01C` | 8/16 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B0E4`](../native-code/x2/x2-actor-sole-solar.md) | `07:B0E4` | `03B0E4` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B0FD`](../native-code/x2/x2-actor-sole-solar.md) | `07:B0FD` | `03B0FD` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B117`](../native-code/x2/x2-actor-sole-solar.md) | `07:B117` | `03B117` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B124`](../native-code/x2/x2-actor-sole-solar.md) | `07:B124` | `03B124` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B195`](../native-code/x2/x2-actor-sole-solar.md) | `07:B195` | `03B195` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B1A3`](../native-code/x2/x2-actor-sole-solar.md) | `07:B1A3` | `03B1A3` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B1BC`](../native-code/x2/x2-actor-sole-solar.md) | `07:B1BC` | `03B1BC` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B1CD`](../native-code/x2/x2-actor-sole-solar.md) | `07:B1CD` | `03B1CD` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B1E8`](../native-code/x2/x2-actor-sole-solar.md) | `07:B1E8` | `03B1E8` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B1ED`](../native-code/x2/x2-actor-sole-solar.md) | `07:B1ED` | `03B1ED` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B1FD`](../native-code/x2/x2-actor-sole-solar.md) | `07:B1FD` | `03B1FD` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B20F`](../native-code/x2/x2-actor-sole-solar.md) | `07:B20F` | `03B20F` | 8/8 | 1 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B3C2`](../native-code/x2/x2-actor-sole-solar.md) | `07:B3C2` | `03B3C2` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |
| X2 | [`07:B3CD`](../native-code/x2/x2-actor-sole-solar.md) | `07:B3CD` | `03B3CD` | 8/8 | 2 | — | Sole Solar rider motion, linked slots and attack phases |

## Intro stage fall, player transition and retained object timer

| Game | Entry | Source | File | M/X | Probes | Local gaps | Review |
| --- | --- | --- | --- | --- | ---: | --- | --- |
| X3 | [`03:AF49`](../native-code/x3/x3-shared-03afd5.md) | `03:AF49` | `01AF49` | 16/8 | 3 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:AFD5`](../native-code/x3/x3-shared-03afd5.md) | `03:AFD5` | `01AFD5` | 8/8 | 2 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:AFE2`](../native-code/x3/x3-shared-03afd5.md) | `03:AFE2` | `01AFE2` | 8/8 | 2 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B00E`](../native-code/x3/x3-shared-03afd5.md) | `03:B00E` | `01B00E` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B015`](../native-code/x3/x3-shared-03afd5.md) | `03:B015` | `01B015` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B01D`](../native-code/x3/x3-shared-03afd5.md) | `03:B01D` | `01B01D` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B020`](../native-code/x3/x3-shared-03afd5.md) | `03:B020` | `01B020` | 8/8 | 3 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B043`](../native-code/x3/x3-shared-03afd5.md) | `03:B043` | `01B043` | 8/8 | 3 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B04D`](../native-code/x3/x3-shared-03afd5.md) | `03:B04D` | `01B04D` | 8/8 | 3 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B055`](../native-code/x3/x3-shared-03afd5.md) | `03:B055` | `01B055` | 8/8 | 3 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B068`](../native-code/x3/x3-shared-03afd5.md) | `03:B068` | `01B068` | 8/8 | 2 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B079`](../native-code/x3/x3-shared-03afd5.md) | `03:B079` | `01B079` | 16/8 | 2 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B08E`](../native-code/x3/x3-shared-03afd5.md) | `03:B08E` | `01B08E` | 16/8 | 2 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B091`](../native-code/x3/x3-shared-03afd5.md) | `03:B091` | `01B091` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B09C`](../native-code/x3/x3-shared-03afd5.md) | `03:B09C` | `01B09C` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B0AD`](../native-code/x3/x3-shared-03afd5.md) | `03:B0AD` | `01B0AD` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B0B5`](../native-code/x3/x3-shared-03afd5.md) | `03:B0B5` | `01B0B5` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B0BE`](../native-code/x3/x3-shared-03afd5.md) | `03:B0BE` | `01B0BE` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`03:B0CD`](../native-code/x3/x3-shared-03afd5.md) | `03:B0CD` | `01B0CD` | 8/8 | 1 | — | Checkpoint three and the two fixed actors paired with stage 00 event $19 |
| X3 | [`08:D6EC`](../native-code/x3/x3-pool-f527-19.md) | `08:D6EC` | `0456EC` | 8/8 | 6 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D6F7`](../native-code/x3/x3-pool-f527-19.md) | `08:D6F7` | `0456F7` | 8/8 | 6 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D72C`](../native-code/x3/x3-pool-f527-19.md) | `08:D72C` | `04572C` | 8/8 | 3 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D739`](../native-code/x3/x3-pool-f527-19.md) | `08:D739` | `045739` | 8/8 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D753`](../native-code/x3/x3-pool-f527-19.md) | `08:D753` | `045753` | 8/8 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D767`](../native-code/x3/x3-pool-f527-19.md) | `08:D767` | `045767` | 8/8 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D782`](../native-code/x3/x3-pool-f527-19.md) | `08:D782` | `045782` | 8/8 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D794`](../native-code/x3/x3-pool-f527-19.md) | `08:D794` | `045794` | 8/8 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`08:D7B3`](../native-code/x3/x3-pool-f527-19.md) | `08:D7B3` | `0457B3` | 8/8 | 1 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`02:FCB1`](../native-code/x3/x3-pool-f527-19.md) | `02:FCB1` | `017CB1` | 8/8 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`02:FCCC`](../native-code/x3/x3-pool-f527-19.md) | `02:FCCC` | `017CCC` | 8/16 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`04:D1CA`](../native-code/x3/x3-pool-f527-19.md) | `04:D1CA` | `0251CA` | 8/8 | 2 | — | Stage 00 dialogue sequencing and linked window requests |
| X3 | [`04:D2D6`](../native-code/x3/x3-pool-f527-19.md) | `04:D2D6` | `0252D6` | 8/8 | 1 | — | Stage 00 dialogue sequencing and linked window requests |

Add the entry, canonical review and test module to `tools/parity/native_review_batches.json` and run `python -B tools/parity/native_review_queue.py --write`. A skipped test, a mocked entry or a stale address cannot satisfy the execution check.
