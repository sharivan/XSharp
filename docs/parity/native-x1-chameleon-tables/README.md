# X1 Sting Chameleon data consumers

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The controlled runs start at the camera scanner with the original placement and foreground. They hold the player and camera fixed inside the room, set `$1F26=0` and use one-based boss visits as the low-byte clock. There is no input replay or PPU simulation.

## Entrance and the first weapon check

| Stage | Marker | Address | File | Camera | Player | $1E90 | HDMA updates | First scan |
| --- | ---: | --- | --- | --- | --- | --- | ---: | ---: |
| `02` | 74 | `85:8A03` | `028A03` | (7936, 256) | (7992, 399) | `$0200` | 472 | 532 |
| `0B` | 23 | `85:A36D` | `02A36D` | (768, 256) | (824, 399) | `$0100` | 472 | 532 |

Both entrances use slot `$0E68`. The first decrement occurs on admission. The requested player lock is released on visit 531 when the new delay of 30 becomes 29. The next call selects a contact descriptor after the action step. The [boss handoff test](../../../tools/parity/test_x1_boss_victory.py) also reaches that first check under a different fixed camera.

| Visit | Main / step | Timer | Y | HP | Change |
| ---: | --- | ---: | ---: | ---: | --- |
| 1 | `00/01` | 59 | 320 | 0 | Admission |
| 60 | `02/00` | 30 | 320 | 0 | Hover |
| 90 | `02/02` | 60 | 320 | 0 | Descend |
| 150 | `02/04` | 90 | 350 | 0 | Appear |
| 240 | `02/06` | 0 | 350 | 0 | Fall |
| 263 | `02/08` | 0 | 414 | 0 | Landing |
| 279 | `02/0A` | 0 | 414 | 0 | Pose |
| 451 | `02/0C` | 0 | 414 | 0 | Health fill |
| 514 | `02/0E` | 63 | 414 | 32 | Resume pose |
| 531 | `04/00` | 29 | 414 | 32 | Combat |

The pose pauses at marker 1 on visit 451. HP advances on odd **local** fill counts, beginning on visit 452 and reaching 32 on visit 514. The marker then runs to completion on 530.

## CPU reads

| Source | File | Bytes | Evidence |
| --- | --- | ---: | --- |
| `86:C71F` | `03471F` | 50 | All 50 pose codes at $88:871F, pending bit set and cleared |
| `86:C751` | `034751` | 32 | Eight rectangles selected by $88:872A and fetched by $84:9C0E |
| `86:C776` | `034776` | 5 | Five bytes consumed from the falling and moving actor’s terrain descriptor |
| `86:C77B` | `03477B` | 36 | Ground and eight airborne marker rectangles passed to $84:9B03 |

These 123 bytes overlap other investigations. The [contact receipts](../native-x1-contact-boxes/README.md) already document the first body and ground contact records, plus the separate aiming probes. Count each physical offset only once. The pointer `$86:C771` does not establish a read of its first five bytes. Only `$86:C776..C77A` entered the terrain receipts.

The test selects all 22 scripts in group `$23` through `$84:8F07` and advances each through its first cycle. It enters the visible body check at `$88:871A` once per orientation and marker state for each distinct pose. A positioned weapon passes the horizontal comparison and misses vertically. This establishes the lookup and full descriptor fetch, without assuming all poses are naturally exposed to weapon damage. `XSharp.Tests/X1ChameleonAtlasTests.cs` already compares the numeric arrays. The [machine-readable observations](x1.json) link each first script row to its CPU reads.

The tongue test starts with an explicit aim and an off-target player. The first call selects the animation. Ground selector 7 tests marker 1 on calls 18–21. Air selectors 12–15 test their odd marker on calls 9–10 and the next even marker on calls 11–14. The two orientations use the same descriptor addresses. The separate aim selector at `$88:8E4F` runs before an airborne attack.

## Published BG2 scroll requests

The publisher at `$80:83D9` writes channel 7 with mode `$42`, port `$210F`, table `$00:0AD2` and indirect bank `$86`. The first 32 consecutive publications exercise every phase. Seven headers each specify 32 lines and restart at the same pointer. Phase zero starts at `$86:C7AF`, phase 31 at `$86:C7ED`. The terminator at `$0B37` precedes an extra pointer write. Only the seven preceding headers request reads. Visit 532 retains phase 24 from visit 531.

Under normal transfer semantics the union of those requests spans 63 words, `$86:C7AF..C82C`. The final word of a nominal 64-word table is outside every request. These 126 bytes are stored under `hdmaRanges` separately from the audited CPU ranges. No running device was observed fetching them. The display effect, scanline timing and contention remain open. A separate artificial pressure test fills all seven descriptors. The search then uses `$0AD2` as an eighth slot. The publisher overwrites this temporary record with table data.

## Reproduction

Use the approved image via `XSHARP_TEST_ROM_X1`.

```sh
python -B tools/parity/native_x1_chameleon_tables.py --write
python -B tools/parity/native_x1_chameleon_tables.py
python -B -m unittest discover -s tools/parity -p test_x1_chameleon_tables.py
```
