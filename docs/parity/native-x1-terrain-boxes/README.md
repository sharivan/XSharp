# X1 terrain shapes behind actor contact pointers

6 controller tests link 9 literal stores to 42 distinct physical bytes used by the terrain service. The separate [contact comparison](../native-x1-contact-boxes/README.md) follows the rectangle at the same pointer. The two uses can overlap other records. Count the union of physical offsets across reports.

Every reported range requires the original word store to slot +$20, both bytes of a subsequent LDY $20,X and a matching field fetch in the same test with D zero, DBR $86, M8 and X16. One slot must witness every credited field. A fixture overwrite of either pointer byte discards the original store, even when the new value is identical. The player control and untraced inputs receive no byte credit. No terrain instruction in these groups reads descriptor +4.

| Case | Pointer | Producer | Terrain bytes | Ceiling | Floor | Side |
| --- | --- | --- | --- | --- | --- | --- |
| [Bomb Been](../native-code/x1/x1-actor-19.md) | 86:C111 | 82:8C8D | 86:C116–C11A | 0 / 0 / 0 | 121 / 120 / 120 | 110 / 108 / 108 |
| [Bee Blader round](../native-code/x1/x1-pool-f793-0d.md) | 86:C141 | 82:8EAA | 86:C146–C14A | 0 / 0 / 0 | 5 / 1 / 1 | 5 / 4 / 4 |
| [Bosspider child](../native-code/x1/x1-bosspider.md) | 86:C3D7 | 88:81BC | 86:C3DC–C3E0 | 36 / 36 / 36 | 162 / 158 / 158 | 123 / 121 / 120 |
| [Thunder Slimer](../native-code/x1/x1-actor-03.md) | 86:C4CB | 84:AEF3 | 86:C4D0–C4D4 | 4 / 4 / 4 | 274 / 274 / 274 | 17 / 17 / 17 |
| [Bee Blader approach](../native-code/x1/x1-shared-82bbd1.md) | 86:CC18 | 82:B92D | 86:CC1D–CC20 | 0 / 0 / 0 | 18 / 17 / 17 | 0 / 0 / 0 |
| [Bee Blader wreck](../native-code/x1/x1-shared-82bbd1.md) | 86:CC22 | 82:BAAF | 86:CC27–CC2B | 32 / 32 / 32 | 184 / 178 / 178 | 32 / 32 / 32 |
| [Spark Mandrill landing](../native-code/x1/x1-shared-889bee.md) | 86:CFB8 | 88:9C41 | 86:CFBD–CFC0 | 0 / 0 / 0 | 27 / 26 / 26 | 0 / 0 / 0 |
| [Spark Mandrill dash](../native-code/x1/x1-shared-88a068.md) | 86:CFD1 | 88:A0DF | 86:CFD6–CFDA | 0 / 0 / 0 | 37 / 37 / 37 | 37 / 36 / 36 |
| [Deck](../native-code/x1/x1-event-1b.md) | 86:DA27 | 82:E60F | 86:DA2C–DA2F | 0 / 0 / 0 | 56 / 56 / 55 | 0 / 0 / 0 |

Each triple counts the center, first edge and second edge. An earlier solid sample can suppress later calls. Counts include controlled variations of a test and cannot be interpreted as elapsed game frames.

## Operand order

The [reviewed readers](../native-code/x1/x1-pool-f793-28.md) use +5 and +6 as center offsets, +7 and +8 as half-extents, and +9 as a vertical inset. Bit 6 of slot +$11 negates the horizontal center in byte arithmetic. The ceiling reads center Y minus height at $84:91F9 and $84:91FD. The floor adds height at $84:9261. Both test the center X before subtracting and adding width. A side probe at $84:92B9 picks the width operation by the sign of the low displacement byte. It tries center Y, then Y − height + inset, then Y + height − inset. The catalog credits the inset only if that read occurred.

The [Spark Mandrill dash](../native-code/x1/x1-shared-88a068.md) illustrates the overlap. $88:A0DF stores $CFD1, so the side samples read $86:CFD6..CFDA. Then $88:A104 installs $CFD6 for the fist. Its first four bytes coincide with the first four terrain bytes from the preceding descriptor. The fifth is an inset in the terrain pass. The regular contact comparison does not read it.

The [Bee Blader round](../native-code/x1/x1-pool-f793-0d.md) initializes one pass after allocation. Its first move checks player contact at the uncorrected position, then the wall and floor. A distinct missile control runs all twelve acceleration steps without the terrain service. The missile descriptor adds no terrain bytes.

## Reproduction

The ordinary check redecodes the instructions and verifies recorded counts and source hashes. Replay uses the named tests and immutable X1 USA image. The initial poses, stage and synthetic controls are documented in each test. Use XSHARP_TEST_ROM_X1 for the approved cartridge.

~~~sh
python -B tools/parity/native_x1_terrain_boxes.py
python -B tools/parity/native_x1_terrain_boxes.py --replay
python -B -m unittest discover -s tools/parity -p test_native_x1_terrain_boxes.py
~~~
