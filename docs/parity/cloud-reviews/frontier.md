# Open direct transfers

This queue is regenerated from live annotated callers. Start with the linked caller and confirm its program bank, direct page, data bank, status and execution gates. The widths shown belong to that call instruction. A new note can expose additional destinations. See the [original queue](README.md), [completed follow-ups](follow-ups.md) and [byte partition](banks.md).

A documented byte already has a verified range in the documentation. Local only means the evidence is in a test or catalog. Neither implies an instruction starts there. Before extending a note, use `python -B tools/parity/native_lookup.py X2 --bus 7E:2683` with the wanted game and address. Check prior actor studies and symbol catalogs. Treat an unmapped target as a bank or runtime question before decoding.

The [JSON inventory](frontier.json) includes all direct callers and a separate list of possible missing successors at relative branches and block ends. They can overlap the direct queue. A return site can be inline data, a jump may never run and a restored P can change widths. These candidates need independent evidence. Indirect dispatch, unmatched data references and paths with no reviewed predecessor remain outside this inventory.

| Game | Direct targets | Distinct callers | Already documented | Local only | Unknown | Unmapped or outside | Possible successors |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 63 | 64 | 18 | 6 | 39 | 0 | 152 |
| X2 | 115 | 117 | 24 | 13 | 78 | 0 | 211 |
| X3 | 135 | 142 | 13 | 10 | 112 | 0 | 189 |

## X1

The [call index](../native-code/x1-calls.md) links the remaining sites. Rows are sorted by number of distinct instruction offsets and then by runtime address.

| Target | File | Evidence | Sites | Example caller | M/X |
| --- | --- | --- | ---: | --- | --- |
| `80:89E1` | `0009E1` | unaccounted | 2 | [JSR 80:925E](../native-code/x1/x1-shared-80935d.md) | 8/8 |
| `80:8AEA` | `000AEA` | documented byte | 1 | [JSR 80:8A9B](../native-code/x1/x1-shared-80935d.md) | 16/8 |
| `80:A1CA` | `0021CA` | unaccounted | 1 | [JSR 80:A04E](../native-code/x1/x1-shared-80891b.md) | 8/8 |
| `80:A258` | `002258` | unaccounted | 1 | [JSR 80:A051](../native-code/x1/x1-shared-80891b.md) | 8/8 |
| `80:A2CD` | `0022CD` | unaccounted | 1 | [JSR 80:A054](../native-code/x1/x1-shared-80891b.md) | 8/8 |
| `80:A371` | `002371` | unaccounted | 1 | [JSR 80:A057](../native-code/x1/x1-shared-80891b.md) | 8/8 |
| `80:A441` | `002441` | unaccounted | 1 | [JSR 80:A05A](../native-code/x1/x1-shared-80891b.md) | 8/8 |
| `80:A520` | `002520` | unaccounted | 1 | [JMP 80:9D65](../native-code/x1/x1-shared-808b90.md) | 8/8 |
| `80:ABB0` | `002BB0` | unaccounted | 1 | [JSR 80:9BF0](../native-code/x1/x1-boss-victory.md) | 8/8 |
| `80:C262` | `004262` | unaccounted | 1 | [JSR 80:BCE3](../native-code/x1/x1-shared-80c18d.md) | 8/8 |
| `80:C590` | `004590` | unaccounted | 1 | [JSR 80:C497](../native-code/x1/x1-pause-open.md) | 8/8 |
| `80:C617` | `004617` | unaccounted | 1 | [JSR 80:C561](../native-code/x1/x1-pause-open.md) | 8/8 |
| `80:C9AE` | `0049AE` | unaccounted | 1 | [JSR 80:C487](../native-code/x1/x1-pause-open.md) | 8/8 |
| `80:CC56` | `004C56` | documented byte | 1 | [JSR 80:C766](../native-code/x1/x1-pause-open.md) | 8/8 |
| `80:D902` | `005902` | unaccounted | 1 | [JMP 80:D84F](../native-code/x1/x1-life-cycle.md) | 8/16 |
| `80:D90B` | `00590B` | unaccounted | 1 | [JSR 80:D58E](../native-code/x1/x1-service-819588.md) | 8/16 |
| `80:E9D8` | `0069D8` | documented byte | 1 | [JSR 80:E6C9](../native-code/x1/x1-pool-f3cf-3d.md) | 8/8 |
| `80:ECFB` | `006CFB` | unaccounted | 1 | [JSR 80:EBE6](../native-code/x1/x1-service-80e596.md) | 8/8 |
| `80:EE49` | `006E49` | unaccounted | 1 | [JSR 80:EAD9](../native-code/x1/x1-service-80e596.md) | 8/8 |
| `81:9C85` | `009C85` | unaccounted | 1 | [JSR 81:8B0A](../native-code/x1/x1-life-cycle.md) | 8/8 |
| `81:9E0E` | `009E0E` | unaccounted | 1 | [JSR 81:8A7B](../native-code/x1/x1-life-cycle.md) | 8/8 |
| `81:9FD7` | `009FD7` | unaccounted | 1 | [JSR 81:8151](../native-code/x1/x1-player-states.md) | 8/8 |
| `82:8538` | `010538` | documented byte | 1 | [JSR 82:842E](../native-code/x1/x1-boomerang-cutter.md) | 8/8 |
| `82:BCA9` | `013CA9` | unaccounted | 1 | [JSR 82:BD3B](../native-code/x1/x1-event-1b.md) | 8/8 |
| `82:BCCD` | `013CCD` | unaccounted | 1 | [JSR 82:BD49](../native-code/x1/x1-event-1b.md) | 8/8 |
| `82:C4E5` | `0144E5` | unaccounted | 1 | [JSR 82:C4DD](../native-code/x1/x1-event-14.md) | 8/8 |
| `82:C533` | `014533` | unaccounted | 1 | [JSR 82:C3E4](../native-code/x1/x1-event-14.md) | 8/8 |
| `82:DE86` | `015E86` | unaccounted | 1 | [JMP 82:DE2A](../native-code/x1/x1-bosspider.md) | 16/8 |
| `82:DFC0` | `015FC0` | unaccounted | 1 | [JMP 82:DF9B](../native-code/x1/x1-service-80d2c1.md) | 8/8 |
| `83:871D` | `01871D` | documented byte | 1 | [JSR 83:837F](../native-code/x1/x1-pool-f6a5-19.md) | 8/8 |
| `83:875B` | `01875B` | documented byte | 1 | [JSR 83:80DB](../native-code/x1/x1-pool-f6a5-19.md) | 8/8 |
| `83:879E` | `01879E` | documented byte | 1 | [JSR 83:80DE](../native-code/x1/x1-pool-f6a5-19.md) | 8/8 |
| `83:87BB` | `0187BB` | documented byte | 1 | [JMP 83:810C](../native-code/x1/x1-ride-armor.md) | 8/8 |
| `83:8810` | `018810` | documented byte | 1 | [JSR 83:80F4](../native-code/x1/x1-ride-armor.md) | 8/8 |
| `83:88C4` | `0188C4` | documented byte | 1 | [JSR 83:80E6](../native-code/x1/x1-ride-armor.md) | 8/8 |
| `83:8948` | `018948` | documented byte | 1 | [JSR 83:806C](../native-code/x1/x1-pool-f6a5-19.md) | 8/8 |
| `83:8969` | `018969` | documented byte | 1 | [JSR 83:84CF](../native-code/x1/x1-pool-f6a5-19.md) | 8/8 |
| `83:9DC5` | `019DC5` | unaccounted | 1 | [JMP 83:9CF9](../native-code/x1/x1-rolling-shield.md) | 8/8 |
| `83:A55B` | `01A55B` | documented byte | 1 | [JSR 83:A4FB](../native-code/x1/x1-shared-8088a2.md) | 8/8 |
| `83:B3C7` | `01B3C7` | local only | 1 | [JMP 83:B340](../native-code/x1/x1-armored-armadillo.md) | 8/8 |
| `83:BACA` | `01BACA` | local only | 1 | [JSR 83:B8D0](../native-code/x1/x1-service-83b9c8.md) | 8/8 |
| `84:8705` | `020705` | unaccounted | 1 | [JSR 84:8485](../native-code/x1/x1-shared-849156.md) | 8/8 |
| `84:9FF2` | `021FF2` | documented byte | 1 | [JSL 87:C0E6](../native-code/x1/x1-shared-84a2a7.md) | 8/8 |
| `84:A014` | `022014` | documented byte | 1 | [JSL 88:CEA6](../native-code/x1/x1-actor-65.md) | 8/8 |
| `84:A026` | `022026` | unaccounted | 1 | [JSL 88:D70F](../native-code/x1/x1-actor-66.md) | 8/8 |
| `84:A038` | `022038` | unaccounted | 1 | [JSL 88:D7E2](../native-code/x1/x1-actor-66.md) | 8/8 |
| `84:B479` | `023479` | local only | 1 | [JSR 84:B473](../native-code/x1/x1-actor-03.md) | 8/8 |
| `84:B514` | `023514` | local only | 1 | [JMP 84:B476](../native-code/x1/x1-actor-03.md) | 8/8 |
| `87:8000` | `038000` | unaccounted | 1 | [JSL 80:EFED](../native-code/x1/x1-life-cycle.md) | 8/8 |
| `87:813B` | `03813B` | unaccounted | 1 | [JSL 80:EFE9](../native-code/x1/x1-life-cycle.md) | 8/8 |
| `87:9D6A` | `039D6A` | unaccounted | 1 | [JMP 87:9D23](../native-code/x1/x1-pool-f3cf-28.md) | 8/8 |
| `87:9E3F` | `039E3F` | unaccounted | 1 | [JMP 87:9D95](../native-code/x1/x1-pool-f3cf-28.md) | 8/8 |
| `87:9E43` | `039E43` | unaccounted | 1 | [JMP 87:9D8E](../native-code/x1/x1-pool-f3cf-28.md) | 8/8 |
| `87:C242` | `03C242` | unaccounted | 1 | [JMP 87:C100](../native-code/x1/x1-shared-84a2a7.md) | 8/8 |
| `87:C646` | `03C646` | documented byte | 1 | [JSR 87:C5E1](../native-code/x1/x1-actor-sky-claw.md) | 8/8 |
| `87:CF38` | `03CF38` | documented byte | 1 | [JSR 87:CB12](../native-code/x1/x1-event-1d.md) | 8/8 |
| `87:DE3F` | `03DE3F` | local only | 1 | [JSR 87:D9AA](../native-code/x1/x1-pool-f3cf-29.md) | 8/8 |
| `88:8E4F` | `040E4F` | local only | 1 | [JSR 88:8ACA](../native-code/x1/x1-sting-chameleon.md) | 8/8 |
| `88:9AAD` | `041AAD` | unaccounted | 1 | [JMP 88:9A73](../native-code/x1/x1-pool-f6a5-1b.md) | 8/8 |
| `88:9AE7` | `041AE7` | unaccounted | 1 | [JSR 88:99C9](../native-code/x1/x1-pool-f6a5-1b.md) | 8/8 |
| `88:9B12` | `041B12` | documented byte | 1 | [JSR 88:9A56](../native-code/x1/x1-pool-f6a5-1b.md) | 8/8 |
| `88:9B70` | `041B70` | unaccounted | 1 | [JSR 88:9A7A](../native-code/x1/x1-pool-f6a5-1b.md) | 8/8 |
| `88:DB7E` | `045B7E` | unaccounted | 1 | [JMP 88:DB77](../native-code/x1/x1-actor-3c.md) | 8/8 |

## X2

The [call index](../native-code/x2-calls.md) links the remaining sites. Rows are sorted by number of distinct instruction offsets and then by runtime address.

| Target | File | Evidence | Sites | Example caller | M/X |
| --- | --- | --- | ---: | --- | --- |
| `00:84F5` | `0004F5` | unaccounted | 2 | [JSR 00:8274](../native-code/x2/x2-shared-008619.md) | 8/8 |
| `04:B740` | `023740` | local only | 2 | [JMP 04:ABED](../native-code/x2/x2-shared-08ca5c.md) | 8/8 |
| `00:84E3` | `0004E3` | unaccounted | 1 | [JSR 00:9F96](../native-code/x2/x2-pause-open.md) | 8/8 |
| `00:885B` | `00085B` | unaccounted | 1 | [JSL 07:816E](../native-code/x2/x2-actor-6c.md) | 8/8 |
| `00:8A5D` | `000A5D` | unaccounted | 1 | [JSR 00:8A30](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |
| `00:8A8D` | `000A8D` | unaccounted | 1 | [JSR 00:8A37](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |
| `00:8C80` | `000C80` | unaccounted | 1 | [JSR 00:8BE2](../native-code/x2/x2-actor-6c.md) | 8/8 |
| `00:8DF8` | `000DF8` | unaccounted | 1 | [JSR 00:8BE5](../native-code/x2/x2-actor-6c.md) | 8/8 |
| `00:8FDB` | `000FDB` | unaccounted | 1 | [JMP 00:8F8F](../native-code/x2/x2-pool-f90d-10.md) | 8/8 |
| `00:A151` | `002151` | unaccounted | 1 | [JSL 00:8A33](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |
| `00:A6ED` | `0026ED` | unaccounted | 1 | [JSR 00:A294](../native-code/x2/x2-additional-checkpoints-05.md) | 8/8 |
| `00:A702` | `002702` | unaccounted | 1 | [JSR 00:A330](../native-code/x2/x2-additional-checkpoints-03.md) | 8/8 |
| `00:ABCC` | `002BCC` | unaccounted | 1 | [JSR 00:A7E9](../native-code/x2/x2-boss-victory.md) | 8/8 |
| `00:ACFF` | `002CFF` | unaccounted | 1 | [JMP 00:AB96](../native-code/x2/x2-shared-00ea07.md) | 8/8 |
| `00:B347` | `003347` | unaccounted | 1 | [JSR 00:9E85](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |
| `00:B3A9` | `0033A9` | unaccounted | 1 | [JSR 00:DE04](../native-code/x2/x2-camera-scroll.md) | 16/8 |
| `00:B3B7` | `0033B7` | unaccounted | 1 | [JSR 00:DEF9](../native-code/x2/x2-event-0c.md) | 16/8 |
| `00:B441` | `003441` | unaccounted | 1 | [JSR 00:B37A](../native-code/x2/x2-additional-checkpoints-07.md) | 16/16 |
| `00:C46E` | `00446E` | documented byte | 1 | [JSR 00:C38F](../native-code/x2/x2-pause-return.md) | 8/8 |
| `00:C838` | `004838` | documented byte | 1 | [JSR 00:C446](../native-code/x2/x2-pause-open.md) | 8/8 |
| `00:C8C8` | `0048C8` | documented byte | 1 | [JSR 00:C449](../native-code/x2/x2-pause-open.md) | 8/8 |
| `00:C8E7` | `0048E7` | documented byte | 1 | [JSR 00:C44F](../native-code/x2/x2-pause-open.md) | 8/8 |
| `00:C9C0` | `0049C0` | documented byte | 1 | [JSR 00:C44C](../native-code/x2/x2-pause-open.md) | 8/8 |
| `00:CB05` | `004B05` | unaccounted | 1 | [JSR 00:C3D2](../native-code/x2/x2-pause-open.md) | 8/8 |
| `00:D7E6` | `0057E6` | unaccounted | 1 | [JMP 00:D750](../native-code/x2/x2-actor-0e.md) | 8/16 |
| `00:E4D5` | `0064D5` | unaccounted | 1 | [JSR 00:E394](../native-code/x2/x2-additional-checkpoints-06.md) | 8/8 |
| `00:E56B` | `00656B` | unaccounted | 1 | [JSR 00:E557](../native-code/x2/x2-actor-pararoid-r5.md) | 8/8 |
| `00:F013` | `007013` | unaccounted | 1 | [JSR 00:EF91](../native-code/x2/x2-shared-0085f7.md) | 8/8 |
| `00:F418` | `007418` | unaccounted | 1 | [JSL 00:EF56](../native-code/x2/x2-shared-0085f7.md) | 8/8 |
| `00:F4A4` | `0074A4` | unaccounted | 1 | [JSR 00:EFCC](../native-code/x2/x2-stage-route.md) | 8/8 |
| `00:F4DA` | `0074DA` | unaccounted | 1 | [JSR 00:EF5A](../native-code/x2/x2-shared-0085f7.md) | 8/8 |
| `01:8115` | `008115` | unaccounted | 1 | [JSL 00:BA8B](../native-code/x2/x2-actor-69.md) | 8/8 |
| `01:C2F6` | `00C2F6` | unaccounted | 1 | [JSR 01:BE25](../native-code/x2/x2-actor-hanged-reploid.md) | 8/8 |
| `01:DC7E` | `00DC7E` | unaccounted | 1 | [JSR 01:DAA3](../native-code/x2/x2-sub-tanks.md) | 8/8 |
| `02:A305` | `012305` | unaccounted | 1 | [JSR 02:A0A0](../native-code/x2/x2-pool-f90d-25.md) | 8/8 |
| `02:A5E3` | `0125E3` | unaccounted | 1 | [JSR 02:A17C](../native-code/x2/x2-pool-f90d-24.md) | 8/8 |
| `02:AA17` | `012A17` | unaccounted | 1 | [JSR 02:A989](../native-code/x2/x2-actor-road-rider.md) | 8/8 |
| `02:AA45` | `012A45` | unaccounted | 1 | [JSR 02:A986](../native-code/x2/x2-actor-road-rider.md) | 8/8 |
| `02:C11B` | `01411B` | unaccounted | 1 | [JSL 2F:F6C7](../native-code/x2/x2-actor-refleczer.md) | 8/8 |
| `03:8AB1` | `018AB1` | unaccounted | 1 | [JSR 03:8070](../native-code/x2/x2-pool-f90d-19.md) | 8/8 |
| `03:8B02` | `018B02` | unaccounted | 1 | [JSR 03:9CB0](../native-code/x2/x2-actor-rideroid-g.md) | 8/8 |
| `03:8B11` | `018B11` | unaccounted | 1 | [JSR 03:9CAD](../native-code/x2/x2-actor-rideroid-g.md) | 8/8 |
| `03:8B7C` | `018B7C` | unaccounted | 1 | [JSR 03:9CB3](../native-code/x2/x2-actor-rideroid-g.md) | 8/8 |
| `03:963F` | `01963F` | documented byte | 1 | [JSR 03:913D](../native-code/x2/x2-actor-sea-canthller.md) | 8/8 |
| `03:9671` | `019671` | documented byte | 1 | [JSR 03:9140](../native-code/x2/x2-actor-sea-canthller.md) | 8/8 |
| `03:B4AC` | `01B4AC` | local only | 1 | [JSR 03:AC82](../native-code/x2/x2-pool-fa37-22.md) | 8/8 |
| `04:A371` | `022371` | local only | 1 | [JMP 04:A2C4](../native-code/x2/x2-pool-fa37-10.md) | 8/16 |
| `04:B2E4` | `0232E4` | local only | 1 | [JSR 04:AD5B](../native-code/x2/x2-magna-centipede.md) | 8/8 |
| `04:B538` | `023538` | local only | 1 | [JSR 04:B2E0](../native-code/x2/x2-service-08dc3c.md) | 8/8 |
| `04:B6A2` | `0236A2` | local only | 1 | [JSR 04:AD56](../native-code/x2/x2-magna-centipede.md) | 8/8 |
| `04:BBE8` | `023BE8` | unaccounted | 1 | [JMP 04:B797](../native-code/x2/x2-fortress-boss.md) | 8/8 |
| `04:BC3C` | `023C3C` | unaccounted | 1 | [JSR 04:B850](../native-code/x2/x2-fortress-boss.md) | 8/8 |
| `04:BC6B` | `023C6B` | unaccounted | 1 | [JSR 04:B853](../native-code/x2/x2-fortress-boss.md) | 8/8 |
| `04:BCD1` | `023CD1` | unaccounted | 1 | [JSL 29:9BFA](../native-code/x2/x2-pool-fa37-25.md) | 8/8 |
| `04:D7C4` | `0257C4` | unaccounted | 1 | [JSR 04:D745](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |
| `07:8000` | `038000` | unaccounted | 1 | [JSL 00:882D](../native-code/x2/x2-actor-6c.md) | 8/8 |
| `07:A60E` | `03A60E` | documented byte | 1 | [JSR 07:A484](../native-code/x2/x2-actor-garakuta-robot.md) | 8/8 |
| `07:BD72` | `03BD72` | local only | 1 | [JSR 07:B690](../native-code/x2/x2-crystal-snail.md) | 8/8 |
| `07:BD97` | `03BD97` | local only | 1 | [JSR 07:B68D](../native-code/x2/x2-crystal-snail.md) | 8/8 |
| `07:BE83` | `03BE83` | local only | 1 | [JSR 07:BB0A](../native-code/x2/x2-crystal-snail.md) | 8/8 |
| `07:BE9B` | `03BE9B` | local only | 1 | [JMP 07:BB45](../native-code/x2/x2-crystal-snail.md) | 8/8 |
| `07:C021` | `03C021` | local only | 1 | [JMP 07:B87B](../native-code/x2/x2-crystal-snail.md) | 8/8 |
| `07:CE77` | `03CE77` | local only | 1 | [JSR 07:CBB7](../native-code/x2/x2-bubble-crab.md) | 8/8 |
| `07:CF2C` | `03CF2C` | local only | 1 | [JSR 07:CBBA](../native-code/x2/x2-bubble-crab.md) | 8/8 |
| `07:DB87` | `03DB87` | unaccounted | 1 | [JSR 07:D820](../native-code/x2/x2-sea-canthller.md) | 8/8 |
| `07:DC0B` | `03DC0B` | documented byte | 1 | [JSR 07:DAA2](../native-code/x2/x2-actor-sea-canthller.md) | 8/8 |
| `07:F4F9` | `03F4F9` | unaccounted | 1 | [JSR 07:F498](../native-code/x2/x2-pool-f653-15.md) | 8/8 |
| `07:F50F` | `03F50F` | unaccounted | 1 | [JSR 07:F296](../native-code/x2/x2-pool-f653-15.md) | 8/16 |
| `08:A20E` | `04220E` | documented byte | 1 | [JSR 08:A074](../native-code/x2/x2-pool-f9ea-00.md) | 8/8 |
| `08:A222` | `042222` | documented byte | 1 | [JSR 08:A077](../native-code/x2/x2-pool-f9ea-00.md) | 8/8 |
| `08:A236` | `042236` | documented byte | 1 | [JSR 08:9F10](../native-code/x2/x2-pool-f90d-0f.md) | 16/16 |
| `08:A276` | `042276` | documented byte | 1 | [JSR 08:A07A](../native-code/x2/x2-pool-f9ea-00.md) | 8/8 |
| `08:A302` | `042302` | documented byte | 1 | [JSR 08:A07D](../native-code/x2/x2-pool-f9ea-00.md) | 8/8 |
| `08:A38E` | `04238E` | documented byte | 1 | [JSR 08:A080](../native-code/x2/x2-pool-f9ea-00.md) | 8/8 |
| `08:A430` | `042430` | documented byte | 1 | [JSR 08:A083](../native-code/x2/x2-pool-f9ea-00.md) | 8/8 |
| `08:A59F` | `04259F` | documented byte | 1 | [JSL 08:9ED8](../native-code/x2/x2-pool-f9ea-00.md) | 8/8 |
| `08:A5C3` | `0425C3` | documented byte | 1 | [JSL 08:A160](../native-code/x2/x2-pool-f90d-0f.md) | 8/8 |
| `08:BACB` | `043ACB` | unaccounted | 1 | [JMP 08:B375](../native-code/x2/x2-service-08b957.md) | 8/8 |
| `08:BAD2` | `043AD2` | unaccounted | 1 | [JMP 08:972D](../native-code/x2/x2-player-states.md) | 8/8 |
| `08:BAD9` | `043AD9` | unaccounted | 1 | [JSR 08:B2EB](../native-code/x2/x2-service-08b957.md) | 8/8 |
| `08:BE18` | `043E18` | documented byte | 1 | [JSR 08:BBD4](../native-code/x2/x2-buster-storage.md) | 8/8 |
| `08:BFAD` | `043FAD` | unaccounted | 1 | [JSR 08:960E](../native-code/x2/x2-air-dash.md) | 8/8 |
| `08:C00B` | `04400B` | unaccounted | 1 | [JSR 08:9445](../native-code/x2/x2-pool-f653-0c.md) | 8/8 |
| `08:C253` | `044253` | unaccounted | 1 | [JSR 08:A6FF](../native-code/x2/x2-pool-f653-0e.md) | 8/8 |
| `08:C2A6` | `0442A6` | unaccounted | 1 | [JSR 08:9C41](../native-code/x2/x2-wall-contact.md) | 8/8 |
| `08:C375` | `044375` | unaccounted | 1 | [JSR 08:9AC1](../native-code/x2/x2-wall-contact.md) | 8/8 |
| `08:C3C9` | `0443C9` | unaccounted | 1 | [JSR 08:A671](../native-code/x2/x2-service-08b97c.md) | 8/8 |
| `08:C43E` | `04443E` | documented byte | 1 | [JSR 08:9470](../native-code/x2/x2-player-states.md) | 8/8 |
| `08:C52E` | `04452E` | documented byte | 1 | [JSR 08:95FF](../native-code/x2/x2-player-states.md) | 8/8 |
| `08:CD4D` | `044D4D` | unaccounted | 1 | [JSL 01:B863](../native-code/x2/x2-actor-pararoid-r5.md) | 8/8 |
| `08:DBDF` | `045BDF` | unaccounted | 1 | [JSL 00:E0F7](../native-code/x2/x2-camera-scroll.md) | 16/8 |
| `08:DCB1` | `045CB1` | unaccounted | 1 | [JSL 01:E0AA](../native-code/x2/x2-pool-f59a-07.md) | 8/8 |
| `08:DCCC` | `045CCC` | unaccounted | 1 | [JSL 01:E10C](../native-code/x2/x2-pool-f59a-07.md) | 8/8 |
| `08:DD15` | `045D15` | documented byte | 1 | [JSL 29:962F](../native-code/x2/x2-actor-4d.md) | 8/8 |
| `08:E07F` | `04607F` | documented byte | 1 | [JMP 08:E032](../native-code/x2/x2-actor-chop-register.md) | 8/8 |
| `08:E191` | `046191` | unaccounted | 1 | [JSL 08:DB5D](../native-code/x2/x2-actor-42.md) | 8/16 |
| `15:F92C` | `0AF92C` | unaccounted | 1 | [JSL 00:A297](../native-code/x2/x2-additional-checkpoints-05.md) | 8/8 |
| `15:F95A` | `0AF95A` | unaccounted | 1 | [JSL 00:A3A1](../native-code/x2/x2-additional-checkpoints-03.md) | 8/8 |
| `15:F979` | `0AF979` | unaccounted | 1 | [JSL 00:A513](../native-code/x2/x2-additional-checkpoints-07.md) | 8/8 |
| `15:F9A0` | `0AF9A0` | unaccounted | 1 | [JSL 00:A3A9](../native-code/x2/x2-additional-checkpoints-03.md) | 8/8 |
| `15:F9C7` | `0AF9C7` | unaccounted | 1 | [JSL 00:A3A5](../native-code/x2/x2-additional-checkpoints-03.md) | 8/8 |
| `15:F9D3` | `0AF9D3` | unaccounted | 1 | [JSL 2A:C12E](../native-code/x2/x2-boss-damage.md) | 8/8 |
| `15:F9E3` | `0AF9E3` | unaccounted | 1 | [JSL 2A:C154](../native-code/x2/x2-boss-damage.md) | 8/8 |
| `29:AE23` | `14AE23` | unaccounted | 1 | [JSR 29:A55E](../native-code/x2/x2-pool-fa37-28.md) | 8/8 |
| `29:AE6D` | `14AE6D` | unaccounted | 1 | [JSR 29:A2DC](../native-code/x2/x2-fortress-boss.md) | 8/8 |
| `29:B571` | `14B571` | documented byte | 1 | [JMP 29:B4A6](../native-code/x2/x2-shared-02e7b4.md) | 8/8 |
| `29:C740` | `14C740` | unaccounted | 1 | [JSR 29:C3F7](../native-code/x2/x2-shared-29c7a7.md) | 8/8 |
| `2A:D8EB` | `1558EB` | unaccounted | 1 | [JSR 2A:D68F](../native-code/x2/x2-shared-2ac082.md) | 8/8 |
| `2A:D9DF` | `1559DF` | unaccounted | 1 | [JSL 29:CF38](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:DCB8` | `155CB8` | unaccounted | 1 | [JSR 2A:D1D9](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:DCC7` | `155CC7` | unaccounted | 1 | [JSR 2A:D0D9](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:DD14` | `155D14` | unaccounted | 1 | [JSR 2A:DC94](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:E5E4` | `1565E4` | unaccounted | 1 | [JSL 2A:E28B](../native-code/x2/x2-pool-fa37-30.md) | 16/8 |
| `2A:F4F3` | `1574F3` | unaccounted | 1 | [JSR 2A:F35A](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |
| `2A:F514` | `157514` | unaccounted | 1 | [JSR 2A:F33A](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |

## X3

The [call index](../native-code/x3-calls.md) links the remaining sites. Rows are sorted by number of distinct instruction offsets and then by runtime address.

| Target | File | Evidence | Sites | Example caller | M/X |
| --- | --- | --- | ---: | --- | --- |
| `00:9043` | `001043` | unaccounted | 2 | [JSR 00:898B](../native-code/x3/x3-shared-0084ca.md) | 8/8 |
| `00:D521` | `005521` | documented byte | 2 | [JSR 00:C938](../native-code/x3/x3-pause-open.md) | 8/8 |
| `00:DA7F` | `005A7F` | unaccounted | 2 | [JSR 00:A5F0](../native-code/x3/x3-shared-0081c0.md) | 8/8 |
| `01:81D3` | `0081D3` | unaccounted | 2 | [JSL 00:C048](../native-code/x3/x3-shared-008824.md) | 8/8 |
| `03:DB75` | `01DB75` | unaccounted | 2 | [JSR 03:DA65](../native-code/x3/x3-ride-dock.md) | 8/8 |
| `3C:B0F6` | `1E30F6` | unaccounted | 2 | [JSR 3C:AD6A](../native-code/x3/x3-pool-f8d8-18.md) | 8/8 |
| `3C:B136` | `1E3136` | unaccounted | 2 | [JSR 3C:AD57](../native-code/x3/x3-actor-rolling-rock.md) | 8/8 |
| `00:8555` | `000555` | unaccounted | 1 | [JSR 00:A369](../native-code/x3/x3-shared-00e49e.md) | 8/8 |
| `00:88A2` | `0008A2` | unaccounted | 1 | [JSL 07:8181](../native-code/x3/x3-actor-07.md) | 8/8 |
| `00:8B7C` | `000B7C` | unaccounted | 1 | [JSR 00:897C](../native-code/x3/x3-shared-0084ca.md) | 8/8 |
| `00:9050` | `001050` | unaccounted | 1 | [JSR 00:8F09](../native-code/x3/x3-shared-008669.md) | 8/8 |
| `00:90DE` | `0010DE` | unaccounted | 1 | [JSR 00:8FDD](../native-code/x3/x3-shared-008669.md) | 8/8 |
| `00:9571` | `001571` | unaccounted | 1 | [JSR 00:915C](../native-code/x3/x3-additional-checkpoints-00.md) | 8/8 |
| `00:95BD` | `0015BD` | unaccounted | 1 | [JSR 00:915F](../native-code/x3/x3-additional-checkpoints-00.md) | 8/8 |
| `00:95DC` | `0015DC` | unaccounted | 1 | [JSR 00:9353](../native-code/x3/x3-shared-008669.md) | 16/8 |
| `00:A370` | `002370` | unaccounted | 1 | [JSR 00:A345](../native-code/x3/x3-shared-008641.md) | 8/8 |
| `00:A3AE` | `0023AE` | unaccounted | 1 | [JSR 00:99D3](../native-code/x3/x3-life-cycle.md) | 8/8 |
| `00:A3BC` | `0023BC` | unaccounted | 1 | [JSR 00:9A82](../native-code/x3/x3-additional-checkpoints-00.md) | 8/8 |
| `00:B297` | `003297` | unaccounted | 1 | [JSR 00:8E54](../native-code/x3/x3-shared-008824.md) | 8/8 |
| `00:B67A` | `00367A` | unaccounted | 1 | [JSL 39:C05D](../native-code/x3/x3-event-14.md) | 8/8 |
| `00:B819` | `003819` | unaccounted | 1 | [JSR 00:A285](../native-code/x3/x3-additional-checkpoints-00.md) | 8/8 |
| `00:B822` | `003822` | unaccounted | 1 | [JSR 00:A288](../native-code/x3/x3-additional-checkpoints-00.md) | 8/8 |
| `00:B87B` | `00387B` | unaccounted | 1 | [JSR 00:DFEE](../native-code/x3/x3-camera-scroll.md) | 16/8 |
| `00:B889` | `003889` | unaccounted | 1 | [JSR 00:E0E3](../native-code/x3/x3-camera-scroll.md) | 16/8 |
| `00:CA81` | `004A81` | unaccounted | 1 | [JSR 00:C9DF](../native-code/x3/x3-pause-open.md) | 8/8 |
| `00:CAA9` | `004AA9` | unaccounted | 1 | [JSR 00:C99C](../native-code/x3/x3-pause-open.md) | 8/8 |
| `00:CC88` | `004C88` | unaccounted | 1 | [JSR 00:CB28](../native-code/x3/x3-shared-00cd6e.md) | 8/8 |
| `00:D113` | `005113` | documented byte | 1 | [JSR 00:CC5B](../native-code/x3/x3-shared-00d415.md) | 8/8 |
| `00:D160` | `005160` | documented byte | 1 | [JSR 00:CC67](../native-code/x3/x3-shared-00d415.md) | 8/8 |
| `00:D1EB` | `0051EB` | documented byte | 1 | [JSR 00:CC5E](../native-code/x3/x3-shared-00d415.md) | 8/8 |
| `00:D23C` | `00523C` | documented byte | 1 | [JSR 00:CC64](../native-code/x3/x3-shared-00d415.md) | 8/8 |
| `00:D451` | `005451` | documented byte | 1 | [JSR 00:CC61](../native-code/x3/x3-shared-00d415.md) | 8/8 |
| `00:D5B9` | `0055B9` | unaccounted | 1 | [JSR 00:CB8D](../native-code/x3/x3-shared-00d415.md) | 8/8 |
| `00:D6D6` | `0056D6` | unaccounted | 1 | [JSR 00:D67B](../native-code/x3/x3-pause-open.md) | 8/8 |
| `00:DD27` | `005D27` | unaccounted | 1 | [JSR 00:DA10](../native-code/x3/x3-actor-meta-capsule.md) | 8/8 |
| `00:E480` | `006480` | unaccounted | 1 | [JML 3F:E39D](../native-code/x3/x3-boss-victory.md) | 8/8 |
| `00:E66F` | `00666F` | documented byte | 1 | [JMP 00:E918](../native-code/x3/x3-pool-f527-19.md) | 8/8 |
| `00:E921` | `006921` | documented byte | 1 | [JSR 00:E90F](../native-code/x3/x3-pool-f527-19.md) | 8/8 |
| `00:EA2F` | `006A2F` | unaccounted | 1 | [JMP 00:EB74](../native-code/x3/x3-shared-00e49e.md) | 8/8 |
| `00:EBE0` | `006BE0` | unaccounted | 1 | [JSR 00:EB6E](../native-code/x3/x3-shared-00e49e.md) | 8/8 |
| `00:EFC9` | `006FC9` | unaccounted | 1 | [JSR 00:EF3E](../native-code/x3/x3-stage-route.md) | 8/8 |
| `00:F322` | `007322` | unaccounted | 1 | [JSL 00:EF03](../native-code/x3/x3-shared-00a52b.md) | 8/8 |
| `00:F3E4` | `0073E4` | unaccounted | 1 | [JSR 00:EF07](../native-code/x3/x3-shared-00a52b.md) | 8/8 |
| `01:80B8` | `0080B8` | unaccounted | 1 | [JSL 80:C015](../native-code/x3/x3-actor-69.md) | 8/8 |
| `01:81A6` | `0081A6` | unaccounted | 1 | [JSL 80:C02F](../native-code/x3/x3-shared-01819a.md) | 8/8 |
| `01:81BC` | `0081BC` | unaccounted | 1 | [JSL 80:C098](../native-code/x3/x3-shared-01819a.md) | 8/8 |
| `01:AF4A` | `00AF4A` | documented byte | 1 | [JSL 01:BEB4](../native-code/x3/x3-tornado-fang.md) | 8/8 |
| `01:C046` | `00C046` | documented byte | 1 | [JSR 01:BFF4](../native-code/x3/x3-tornado-fang.md) | 8/8 |
| `01:DABD` | `00DABD` | unaccounted | 1 | [JSR 01:D938](../native-code/x3/x3-life-cycle.md) | 8/8 |
| `01:DCB2` | `00DCB2` | unaccounted | 1 | [JSR 01:DAD7](../native-code/x3/x3-sub-tanks.md) | 8/8 |
| `01:EA43` | `00EA43` | unaccounted | 1 | [JSR 01:E897](../native-code/x3/x3-life-cycle.md) | 8/8 |
| `01:FCB5` | `00FCB5` | unaccounted | 1 | [JSR 01:FC6A](../native-code/x3/x3-actor-trapper.md) | 8/8 |
| `02:C584` | `014584` | unaccounted | 1 | [JSR 02:C560](../native-code/x3/x3-event-1b.md) | 16/16 |
| `02:EDBC` | `016DBC` | unaccounted | 1 | [JSR 02:ECE6](../native-code/x3/x3-actor-50.md) | 8/8 |
| `02:F02D` | `01702D` | unaccounted | 1 | [JSR 02:ECAF](../native-code/x3/x3-actor-50.md) | 8/8 |
| `03:84B1` | `0184B1` | documented byte | 1 | [JSL 00:C446](../native-code/x3/x3-additional-checkpoints-14.md) | 8/8 |
| `03:86E9` | `0186E9` | unaccounted | 1 | [JSL 00:C3E6](../native-code/x3/x3-shared-03807d.md) | 8/8 |
| `03:9B4B` | `019B4B` | unaccounted | 1 | [JSR 03:9864](../native-code/x3/x3-shared-03a25c.md) | 8/8 |
| `03:A39E` | `01A39E` | unaccounted | 1 | [JSR 03:94F8](../native-code/x3/x3-pool-f7a8-19.md) | 8/8 |
| `03:A3B2` | `01A3B2` | unaccounted | 1 | [JSR 03:94D3](../native-code/x3/x3-shared-03a25c.md) | 8/8 |
| `03:A419` | `01A419` | unaccounted | 1 | [JSR 03:94D6](../native-code/x3/x3-shared-03a25c.md) | 8/8 |
| `03:A44E` | `01A44E` | unaccounted | 1 | [JMP 03:9513](../native-code/x3/x3-pool-f7a8-19.md) | 8/8 |
| `03:A4A3` | `01A4A3` | unaccounted | 1 | [JSR 03:94FB](../native-code/x3/x3-pool-f7a8-19.md) | 8/8 |
| `03:A4B7` | `01A4B7` | unaccounted | 1 | [JSR 03:94FE](../native-code/x3/x3-pool-f7a8-19.md) | 8/8 |
| `03:A4D0` | `01A4D0` | unaccounted | 1 | [JSR 03:9510](../native-code/x3/x3-pool-f7a8-19.md) | 8/8 |
| `03:A554` | `01A554` | unaccounted | 1 | [JSR 03:94ED](../native-code/x3/x3-pool-f7a8-19.md) | 8/8 |
| `03:A5EC` | `01A5EC` | unaccounted | 1 | [JSR 03:946F](../native-code/x3/x3-pool-f7a8-19.md) | 8/8 |
| `03:A74D` | `01A74D` | unaccounted | 1 | [JSR 03:94D9](../native-code/x3/x3-shared-03a25c.md) | 8/8 |
| `03:A7B2` | `01A7B2` | unaccounted | 1 | [JSR 03:9D2B](../native-code/x3/x3-shared-03a25c.md) | 8/8 |
| `03:A7BF` | `01A7BF` | unaccounted | 1 | [JSR 03:94E0](../native-code/x3/x3-shared-03a25c.md) | 8/8 |
| `03:A7D9` | `01A7D9` | unaccounted | 1 | [JSR 03:94E5](../native-code/x3/x3-shared-03a25c.md) | 8/8 |
| `03:B97C` | `01B97C` | unaccounted | 1 | [JSL 07:B358](../native-code/x3/x3-actor-carry-arm.md) | 16/8 |
| `03:B984` | `01B984` | unaccounted | 1 | [JSR 03:B953](../native-code/x3/x3-additional-checkpoints-00.md) | 16/8 |
| `03:BA9D` | `01BA9D` | unaccounted | 1 | [JSR 03:B3A0](../native-code/x3/x3-shared-03bb11.md) | 8/8 |
| `03:BB75` | `01BB75` | unaccounted | 1 | [JSR 03:AA9C](../native-code/x3/x3-pool-f8d8-1c.md) | 8/8 |
| `03:BB84` | `01BB84` | unaccounted | 1 | [JSL 05:A48A](../native-code/x3/x3-actor-61.md) | 8/8 |
| `03:CFD9` | `01CFD9` | local only | 1 | [JSR 03:C8DD](../native-code/x3/x3-shared-0084bc.md) | 8/8 |
| `03:DAE7` | `01DAE7` | unaccounted | 1 | [JSR 03:D82C](../native-code/x3/x3-ride-dock.md) | 8/8 |
| `03:DB11` | `01DB11` | unaccounted | 1 | [JSR 03:D97D](../native-code/x3/x3-shared-048cd4.md) | 8/8 |
| `03:DB3D` | `01DB3D` | unaccounted | 1 | [JSR 03:D82F](../native-code/x3/x3-ride-dock.md) | 8/8 |
| `03:DB86` | `01DB86` | unaccounted | 1 | [JSR 03:DA9E](../native-code/x3/x3-shared-048cd4.md) | 8/8 |
| `04:8E49` | `020E49` | unaccounted | 1 | [JSL 03:AED5](../native-code/x3/x3-shared-0084bc.md) | 8/8 |
| `04:A79A` | `02279A` | unaccounted | 1 | [JMP 04:A91D](../native-code/x3/x3-vertical-dash.md) | 8/8 |
| `04:A7D0` | `0227D0` | unaccounted | 1 | [JSR 04:8222](../native-code/x3/x3-actor-01.md) | 8/8 |
| `04:A81C` | `02281C` | unaccounted | 1 | [JMP 04:9245](../native-code/x3/x3-additional-checkpoints-00.md) | 8/8 |
| `04:A93F` | `02293F` | documented byte | 1 | [JSR 04:A90B](../native-code/x3/x3-vertical-dash.md) | 8/8 |
| `04:AFBF` | `022FBF` | unaccounted | 1 | [JSR 04:804B](../native-code/x3/x3-boss-victory.md) | 8/8 |
| `04:B097` | `023097` | unaccounted | 1 | [JSL 00:D657](../native-code/x3/x3-pause-open.md) | 8/8 |
| `04:B104` | `023104` | unaccounted | 1 | [JSR 04:8210](../native-code/x3/x3-player-states.md) | 8/8 |
| `04:B162` | `023162` | unaccounted | 1 | [JSR 04:801D](../native-code/x3/x3-player-states.md) | 8/8 |
| `04:B209` | `023209` | unaccounted | 1 | [JSR 04:8023](../native-code/x3/x3-player-states.md) | 8/8 |
| `04:B264` | `023264` | unaccounted | 1 | [JSR 04:8026](../native-code/x3/x3-player-states.md) | 8/8 |
| `04:B3C4` | `0233C4` | unaccounted | 1 | [JMP 04:8A26](../native-code/x3/x3-service-04b871.md) | 8/8 |
| `04:B4BC` | `0234BC` | unaccounted | 1 | [JML 03:B978](../native-code/x3/x3-additional-checkpoints-00.md) | 8/8 |
| `04:B4C0` | `0234C0` | unaccounted | 1 | [JSR 04:9323](../native-code/x3/x3-pool-f527-0e.md) | 8/8 |
| `04:B6C3` | `0236C3` | unaccounted | 1 | [JSL 00:C7A0](../native-code/x3/x3-pause-open.md) | 8/8 |
| `04:B7C5` | `0237C5` | unaccounted | 1 | [JSR 04:8051](../native-code/x3/x3-boss-victory.md) | 8/8 |
| `04:DBC6` | `025BC6` | local only | 1 | [JSL 08:A759](../native-code/x3/x3-pool-f527-23.md) | 8/8 |
| `04:DCC5` | `025CC5` | unaccounted | 1 | [JSL 00:D64B](../native-code/x3/x3-pause-open.md) | 8/8 |
| `04:DCD4` | `025CD4` | unaccounted | 1 | [JSL 00:D66A](../native-code/x3/x3-pause-open.md) | 8/8 |
| `04:DCE1` | `025CE1` | unaccounted | 1 | [JSL 00:D664](../native-code/x3/x3-pause-open.md) | 8/8 |
| `05:AA37` | `02AA37` | local only | 1 | [JSR 05:A6B6](../native-code/x3/x3-actor-61.md) | 8/8 |
| `05:AA52` | `02AA52` | local only | 1 | [JSR 05:A7DB](../native-code/x3/x3-actor-61.md) | 8/8 |
| `05:AAD1` | `02AAD1` | local only | 1 | [JSR 05:AA06](../native-code/x3/x3-doppler-route.md) | 8/8 |
| `05:B050` | `02B050` | local only | 1 | [JSR 05:AF56](../native-code/x3/x3-actor-63.md) | 8/8 |
| `05:B075` | `02B075` | local only | 1 | [JSR 05:AE51](../native-code/x3/x3-actor-63.md) | 8/8 |
| `05:C2A5` | `02C2A5` | unaccounted | 1 | [JSR 05:C129](../native-code/x3/x3-actor-trapper.md) | 8/8 |
| `07:8321` | `038321` | unaccounted | 1 | [JSL 00:8997](../native-code/x3/x3-shared-0084ca.md) | 8/8 |
| `07:8363` | `038363` | unaccounted | 1 | [JSL 00:899B](../native-code/x3/x3-shared-0084ca.md) | 8/8 |
| `07:A22D` | `03A22D` | unaccounted | 1 | [JSR 07:A293](../native-code/x3/x3-actor-0a.md) | 8/8 |
| `07:A254` | `03A254` | unaccounted | 1 | [JSR 07:A1A6](../native-code/x3/x3-actor-0a.md) | 8/16 |
| `07:A275` | `03A275` | unaccounted | 1 | [JSR 07:A290](../native-code/x3/x3-actor-0a.md) | 8/8 |
| `07:AFBA` | `03AFBA` | unaccounted | 1 | [JSR 07:AD78](../native-code/x3/x3-actor-wall-cancer.md) | 8/8 |
| `07:AFE1` | `03AFE1` | unaccounted | 1 | [JSR 07:AD75](../native-code/x3/x3-actor-wall-cancer.md) | 8/8 |
| `07:B2EE` | `03B2EE` | unaccounted | 1 | [JSR 07:B0DC](../native-code/x3/x3-actor-carry-arm.md) | 8/8 |
| `07:BAAA` | `03BAAA` | unaccounted | 1 | [JSR 07:BA95](../native-code/x3/x3-event-0c.md) | 8/8 |
| `07:BAF7` | `03BAF7` | unaccounted | 1 | [JSR 07:BAA2](../native-code/x3/x3-event-0c.md) | 8/16 |
| `07:D312` | `03D312` | unaccounted | 1 | [JSR 07:D2AD](../native-code/x3/x3-actor-wild-tank.md) | 8/8 |
| `07:D3E8` | `03D3E8` | unaccounted | 1 | [JSR 07:D168](../native-code/x3/x3-actor-wild-tank.md) | 8/8 |
| `07:FD20` | `03FD20` | unaccounted | 1 | [JSL 04:97C6](../native-code/x3/x3-pool-f527-13.md) | 8/16 |
| `08:972A` | `04172A` | unaccounted | 1 | [JSL 13:DAA6](../native-code/x3/x3-actor-48.md) | 8/8 |
| `08:A55F` | `04255F` | unaccounted | 1 | [JSR 08:A3EA](../native-code/x3/x3-blast-hornet.md) | 8/8 |
| `08:BDF5` | `043DF5` | unaccounted | 1 | [JSR 08:BDA8](../native-code/x3/x3-actor-snow-rider.md) | 8/8 |
| `08:C69C` | `04469C` | unaccounted | 1 | [JSR 08:C4CC](../native-code/x3/x3-actor-drill-waying.md) | 8/8 |
| `13:C591` | `09C591` | documented byte | 1 | [JMP 13:C20C](../native-code/x3/x3-service-04d4c9.md) | 8/8 |
| `13:D17E` | `09D17E` | local only | 1 | [JSR 13:CA98](../native-code/x3/x3-actor-5a.md) | 8/8 |
| `13:D1ED` | `09D1ED` | local only | 1 | [JSR 13:C643](../native-code/x3/x3-actor-5a.md) | 8/8 |
| `13:D299` | `09D299` | local only | 1 | [JSR 13:C7DD](../native-code/x3/x3-actor-5a.md) | 8/8 |
| `3C:A73B` | `1E273B` | unaccounted | 1 | [JSR 3C:A0CD](../native-code/x3/x3-pool-f527-20.md) | 8/8 |
| `3C:A8AA` | `1E28AA` | unaccounted | 1 | [JSR 3C:A51E](../native-code/x3/x3-actor-hell-crusher.md) | 8/8 |
| `3C:A9CA` | `1E29CA` | unaccounted | 1 | [JSR 3C:A616](../native-code/x3/x3-actor-hell-crusher.md) | 8/8 |
| `3C:A9DB` | `1E29DB` | unaccounted | 1 | [JSR 3C:A213](../native-code/x3/x3-actor-hell-crusher.md) | 8/8 |
| `3C:B149` | `1E3149` | unaccounted | 1 | [JSR 3C:AE68](../native-code/x3/x3-pool-f8d8-18.md) | 8/8 |
| `3F:E2FC` | `1FE2FC` | unaccounted | 1 | [JSR 3F:E252](../native-code/x3/x3-boss-victory.md) | 8/8 |
| `3F:E34A` | `1FE34A` | unaccounted | 1 | [JMP 3F:E255](../native-code/x3/x3-boss-victory.md) | 8/8 |

Run `python -B tools/parity/native_review_queue.py --write` to update this list after regenerating the native code and staging any new evidence files.
