# Additional routine probes

After the [41 original assignments](status.md), 98 additional test methods exercise the 51 entries listed here. Multiple entries may share a review, and an existing listing can gain an execution check. A probe uses the pinned ROM revision and private memory. Status reads, command results and unrelated services can be controlled by the fixture. These tests establish no elapsed console time or whole-scene parity.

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

Add the entry, canonical review and test module to `tools/parity/native_review_batches.json` and run `python -B tools/parity/native_review_queue.py --write`. A skipped test, a mocked entry or a stale address cannot satisfy the execution check.
