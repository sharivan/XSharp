# Linked part schedules in X2 and X3

In [X2 CF-0](../native-code/x2/x2-actor-0e.md), five roles consume 35 different selectors. The existing [command study](../native-code/x2/x2-shared-08c705.md) and [countdown study](../native-code/x2/x2-shared-08c6db.md) predict the timing. This check runs the original role branches and verifies when each acknowledgement occurs. An [X3 routine](../native-code/x3/x3-service-04b9b2.md) has the same local behavior under the supplied WRAM conditions. No direct JSL to its two entry points was found in either mirror. Its use in a live X3 scene is unknown.

| Game | Family word | File | Base | Setter | Advance | Direct JSL encodings |
| --- | --- | --- | --- | --- | --- | ---: |
| [X2](x2.json) | `08:85DD` | `0405DD` | `08:85DF` | `08:C705` | `08:C6DB` | 32 + 6 |
| [X3](x3.json) | `02:C73F` | `01473F` | `02:C741` | `04:B9DC` | `04:B9B2` | 0 + 0 |

Each table has 3,657 identical bytes after the near family word. Their SHA-256 is `4b3a8e447da8e4710c68630014f31e0d4cfebe27273308865f3a33a48a669ff2`. X1 lacks this exact contiguous byte string. The 214 reader bytes starting at each advance entry differ at five operands only, covering the two bank constants and three address bytes of the directory. The JSL counts are pattern searches. In X2 the CPU also reaches every reported call site.

## Field layout and boundaries

The 38 near displacements are relative to the base. Program order differs from selector order. The headers contain duration, row count and tag, each one byte. There are 95 headers and 393 rows per image. A row occupies eight bytes. Its first byte goes to child +$10. Its second writes +$17 unless it equals $FF. The third adds controller +$12 modulo 256, targeting child +$12. The fourth writes child +$11. The final two words go to +$1A and +$1C. Each child also receives the header tag at +$19. The preserve rule applies to 357 rows. 10 rows add a nonzero value.

Each final zero duration has a padding byte, then a signed displacement relative to the address of the displacement itself. All 38 return to the first header of their own program. The code tests the zero duration, skips the padding and adds the word modulo 65536. The low WRAM links come from $7F:BE00 plus controller +$10, then advance by two per row.

## Timing by selector

The setter loads the first group immediately. Period counts subsequent advance calls through the first reload. Full and Low are the first advance on which the countdown equals the tag or its low nibble. A dash means no match over a complete cycle. The final column gives the observed X2 result from the [caller records](commands.json). It includes the high request bit in the command value. Signals specify the bit mask ORed into $1F53.

| ID | X2 start | X3 start | Rows per group | Durations | Period | Full | Low | X2 role / command / signal / visit |
| --- | --- | --- | ---: | --- | ---: | ---: | ---: | --- |
| `00` | `08:862B` | `02:C78D` | 4 | 8, 16, 16, 16 | 56 | 55 | 55 | `02 / 82 / 04` / 55 |
| `01` | `08:86BB` | `02:C81D` | 4 | 8, 16, 16, 16 | 56 | 55 | 55 | `04 / 82 / 08` / 55 |
| `02` | `08:874B` | `02:C8AD` | 4 | 16, 16, 16, 16 | 64 | 63 | 63 | `02 / 84 / 04` / 63 |
| `03` | `08:87DB` | `02:C93D` | 4 | 32, 32 | 64 | 63 | 63 | `04 / 84 / 08` / 63 |
| `04` | `08:886F` | `02:C9D1` | 4 | 32, 32 | 64 | 63 | 63 | `02 / 86 / 04` / 63 |
| `05` | `08:88B9` | `02:CA1B` | 4 | 32, 32 | 64 | 63 | 63 | `04 / 86 / 08` / 63 |
| `06` | `08:8825` | `02:C987` | 4 | 32, 32 | 64 | 63 | 63 | `02 / 8A / 04` / 63 |
| `07` | `08:8903` | `02:CA65` | 4 | 16, 16, 16, 16 | 64 | 63 | 63 | `04 / 8A / 08` / 63 |
| `08` | `08:8993` | `02:CAF5` | 4 | 16, 16, 16, 16 | 64 | 63 | 63 | No known selection |
| `09` | `08:8A6D` | `02:CBCF` | 4 | 8, 16 | 24 | 23 | 23 | `04 / 88 / 08` / 23 |
| `0A` | `08:8A23` | `02:CB85` | 4 | 8, 16 | 24 | 23 | 23 | `02 / 88 / 04` / 23 |
| `0B` | `08:8B01` | `02:CC63` | 4 | 4, 4 | 8 | 7 | 7 | `04 / 8E / 08` / 7 |
| `0C` | `08:8AB7` | `02:CC19` | 4 | 4, 4 | 8 | 7 | 7 | `02 / 8E / 04` / 7 |
| `0D` | `08:8B4B` | `02:CCAD` | 5 | 32, 32 | 64 | 63 | 63 | `06 / 84 / 01` / 63 |
| `0E` | `08:8BA5` | `02:CD07` | 5 | 64 | 64 | 63 | 63 | `08 / 84 / 02` / 63 |
| `0F` | `08:8BD4` | `02:CD36` | 5 | 64 | 64 | 63 | 63 | `06 / 8A / 01` / 63 |
| `10` | `08:8C03` | `02:CD65` | 5 | 64 | 64 | — | 63 | No known selection |
| `11` | `08:8C32` | `02:CD94` | 5 | 64 | 64 | 63 | 63 | No known selection |
| `12` | `08:8C61` | `02:CDC3` | 5 | 64 | 64 | — | 63 | `08 / 8A / 02` / 63 |
| `13` | `08:8C90` | `02:CDF2` | 2 | 32, 32 | 64 | 63 | 63 | `0C / 84 / 20` / 63 |
| `14` | `08:8CBA` | `02:CE1C` | 5 | 64 | 64 | 63 | 63 | `06 / 8C / 01` / 63 |
| `15` | `08:8CE9` | `02:CE4B` | 5 | 64 | 64 | — | 63 | `08 / 8C / 02` / 63 |
| `16` | `08:8D18` | `02:CE7A` | 2 | 32, 32 | 64 | 63 | 63 | `0C / 8C / 20` / 63 |
| `17` | `08:8D42` | `02:CEA4` | 4 | 32, 32 | 64 | 63 | 63 | `04 / 8C / 08` / 63 |
| `18` | `08:8D8C` | `02:CEEE` | 4 | 32, 32 | 64 | 63 | 63 | `02 / 8C / 04` / 63 |
| `19` | `08:8DD6` | `02:CF38` | 5 | 16, 16, 16, 16, 16, 16, 16 | 112 | 111 | 111 | `06 / 90 / 01` / 111 |
| `1A` | `08:8F07` | `02:D069` | 5 | 96, 16 | 112 | — | 111 | `08 / 90 / 02` / 111 |
| `1B` | `08:8F61` | `02:D0C3` | 5 | 16, 16, 8, 8, 8, 8, 32 | 96 | 95 | 95 | `06 / 92 / 01` / 95 |
| `1C` | `08:9092` | `02:D1F4` | 5 | 16, 16, 1 | 33 | — | 32 | `06 / 94 / 01` / — |
| `1D` | `08:9117` | `02:D279` | 5 | 16, 16 | 32 | 31 | 31 | `08 / 94 / 02` / 31 |
| `1E` | `08:9171` | `02:D2D3` | 5 | 16, 16 | 32 | — | 31 | `06 / 96 / 01` / — |
| `1F` | `08:91CB` | `02:D32D` | 5 | 16, 16, 1 | 33 | 32 | 32 | `08 / 96 / 02` / 32 |
| `20` | `08:9250` | `02:D3B2` | 2 | 8, 8, 8, 8, 1 | 33 | 32 | 32 | `0C / 94 / 20` / 32 |
| `21` | `08:92B3` | `02:D415` | 2 | 8, 8, 8, 8, 1 | 33 | 32 | 32 | `0C / 96 / 20` / 32 |
| `22` | `08:9316` | `02:D478` | 5 | 8, 16 | 24 | 23 | 23 | `08 / 88 / 02` / 23 |
| `23` | `08:9370` | `02:D4D2` | 5 | 8 | 8 | 7 | 7 | `08 / 8E / 02` / 7 |
| `24` | `08:939F` | `02:D501` | 5 | 8, 16 | 24 | 23 | 23 | `06 / 88 / 01` / 23 |
| `25` | `08:93F9` | `02:D55B` | 5 | 8 | 8 | 7 | 7 | `06 / 8E / 01` / 7 |

## What to check in XSharp

The X2 owner writes $90 to both command bytes at $07:970B. In the paired fixture role $06 uses selector $19, role $08 uses $1A and masks the tag. Neither bit arrives on visit 110. On visit 111 the first sets bit zero, the second adds bit one and the owner changes to action $0C. The role $06 alternatives $1C and $1E do not acknowledge before looping. Retain the ability to replace an in-flight command. The X2 boss module lacks an explicit $0E registration. Check the active role order and the [refresh routine](../native-code/x2/x2-shared-08c861.md) when adding coverage. The existence of the X3 bytes alone does not indicate an X3 actor.

## Reproduction boundary

Run `python -B tools/parity/native_linked_roles.py` with all three pinned images. Add `--write` to refresh. Both readers execute 1,972 advance calls per image, with a deliberately large adjustment to verify byte wrap. X2 also executes the 56 even command positions from active roles. They use preassigned, nonoverlapping test links and a stationary owner. The role probes stop before $08:C8F6 translates the group. The count omits actor scheduling, collision, slot allocation and room transitions. Neither probe establishes scene parity.
