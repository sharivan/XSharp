# Door edits, collision and DMA requests

Run `python tools/parity/native_door_maps.py --write` with the three pinned USA images, the checked-in level packages and the [layout](../native-layouts/README.md) and [auxiliary map](../native-aux-maps/README.md) receipts. Omit `--write` to verify. Run `python -m unittest discover -s tools/parity -p test_native_door_maps.py` for the boundary cases.

## Evidence and limits

The placement stream supplies coordinates, ID and parameter. Each placement gets a fresh view of the unmodified foreground. The fixture expands the reviewed layout in Python and installs its map and material pointers in WRAM. It executes X1 scene substitutions at `80:BC72` and X3 directory selection at `00:BE98`. Additional cases set bit 6 in one progress byte. X3 stage 14 (decimal) selects directory 16 and the secondary event stream of `11.xlevel`. Its closing lookup still uses stage 14.

Each scenario starts at the three patch call sites when present, including X3's two bypass checks. The animation, admission test, room script, traversal, automatic scroll and other actors are outside these call windows. This tests what each call would do, without assuming that every door is reachable in one game. The three operations are ordered samples, without a frame count. Each starts with an empty queue and a synthetic camera at `(max(0,x-120), max(0,y-112))`. Every edited cell fits. The extra tests put each edge exactly on, inside and outside the camera bounds.

| Game | ID 07 | Other doors | Cases with variants | DMA starts | Effective source bytes | Shared with prior layouts | Remaining before global union |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.json) | 28 | 2 | 36 | 1278 | 1287 | 921 | 366 |
| [X2](x2.json) | 21 | 9 | 30 | 1080 | 1650 | 1116 | 534 |
| [X3](x3.json) | 40 | 25 | 74 | 2640 | 1685 | 1136 | 549 |

## What was read

Each JSON range has a bus address, headerless hexadecimal file offset, byte count and digest. `readBytes` includes repeated accesses for the named field. `ranges` merges only adjacent records and counts each file byte once. `overlaps` locates intersections with the layout reports. The global ledger must still intersect these with other studies. No extra credit goes to code, scene definitions, queue storage, DMA registers or a second copy of the same record in another mirror.

| Game | Opening IDs | Closing IDs | Published map descriptors | Masked-in material bytes |
| --- | ---: | ---: | ---: | ---: |
| X1 | 264 | 66 | 848 | 109 |
| X2 | 348 | 114 | 1056 | 132 |
| X3 | 408 | 132 | 1016 | 129 |

The table below lists only indirectly read ID records. In the X1 interval `86:D892..DD20`, these readers establish 330 of 1,167 bytes. Unselected rows and padding remain outside this measurement. In particular, the opening selector `14` hex would index `86:DA03..DA0E`, between two observed rows. No such opening was needed.

| Game | Operation | Inclusive bus interval | First file offset | Bytes |
| --- | --- | --- | --- | ---: |
| X1 | opening | `86:D913..DA02` | `035913` | 240 |
| X1 | opening | `86:DA0F..DA26` | `035A0F` | 24 |
| X1 | closing | `86:D8D1..D8E8` | `0358D1` | 24 |
| X1 | closing | `86:D8EF..D912` | `0358EF` | 36 |
| X1 | closing | `86:DBB6..DBBB` | `035BB6` | 6 |
| X2 | opening | `06:E365..E370` | `036365` | 12 |
| X2 | opening | `06:E405..E4A0` | `036405` | 156 |
| X2 | opening | `06:E4AD..E4D0` | `0364AD` | 36 |
| X2 | opening | `06:E4DD..E50C` | `0364DD` | 48 |
| X2 | opening | `06:E519..E524` | `036519` | 12 |
| X2 | opening | `06:E531..E56C` | `036531` | 60 |
| X2 | opening | `06:E579..E590` | `036579` | 24 |
| X2 | closing | `06:E375..E3BC` | `036375` | 72 |
| X2 | closing | `06:E3C3..E3CE` | `0363C3` | 12 |
| X2 | closing | `06:E3D5..E3F2` | `0363D5` | 30 |
| X3 | opening | `06:D653..D72A` | `035653` | 216 |
| X3 | opening | `06:D737..D7F6` | `035737` | 192 |
| X3 | closing | `06:D59F..D5EC` | `03559F` | 78 |
| X3 | closing | `06:D5F3..D5F8` | `0355F3` | 6 |
| X3 | closing | `06:D5FF..D62E` | `0355FF` | 48 |

## CPU contract

The call sites enter and return with M8/X8, decimal mode clear, DBR `86` and D=`1628` in X1 or DBR `06` and D=`1518` in X2 and X3. The JSR widens A only. An 8-bit ID read at `+0A` selects the second tables in the sequels. Opening masks `+0B` with `7F` (X3 `3F`) and forms 12 times that index as 8× plus 4×. Closing uses 6 times the stage byte as 4× plus 2×. Shifts leave C clear in these domains. CLC precedes the addition of each base. The slot pointer at `+27` advances two bytes at a time and ends on the last word. The loads are `LDA ($27)` with M16. The intervening calls can change flags. No caller predicate is inferred from the final flags.

| Game and ID | Open / restore | Open base / close base | Write / queue | Material reader | DMA consumer |
| --- | --- | --- | --- | --- | --- |
| X1 `07` | `81:E8CB` / `81:E82C` | `86:D913` / `86:D8CB` | `84:9111` / `80:B8D7` | `84:90A4` | `80:BA09` |
| X1 `15` | `81:E8CB` / `81:E82C` | `86:D913` / `86:D8CB` | `84:9111` / `80:B8D7` | `84:90A4` | `80:BA09` |
| X1 `16` | `81:E8CB` / `81:EDBC` | `86:D913` / `86:DBB6` | `84:9111` / `80:B8D7` | `84:90A4` | `80:BA09` |
| X2 `07` | `01:E240` / `01:E192` | `06:E405` / `06:E375` | `08:CBCD` / `00:B69A` | `08:CB60` | `7E:2408` |
| X2 `11` | `01:E240` / `01:E192` | `06:E519` / `06:E3BD` | `08:CBCD` / `00:B69A` | `08:CB60` | `7E:2408` |
| X2 `06` | `01:DE92` / `01:DDF3` | `06:E365` / `06:E375` | `08:CBCD` / `00:B69A` | `08:CB60` | `7E:2408` |
| X3 `07` | `01:E317` / `01:E269` | `06:D653` / `06:D59F` | `04:BEC0` / `00:BB6C` | `04:BE53` | `7E:244E` |
| X3 `11` | `01:E317` / `01:E269` | `06:D737` / `06:D5F9` | `04:BEC0` / `00:BB6C` | `04:BE53` | `7E:244E` |

For vertical doors, `+1A` anchors X and `+08` gives Y. For X2's horizontal hatch, `+05` gives X and `+1A` anchors Y. Treat the six positions as two strips of three. The first strip spans offsets −16, 0 and +16 on its long axis. The second is 16 pixels right or down. Opening consumes six words in strip order 0,1,2,3,4,5. Closing consumes three words and uses each twice in order 0,3,1,4,2,5. X1 ID `16` restores only cells 0,1,2 from a fixed triplet at `86:DBB6`. X1 ID `15` only calls the opening helper once.

Each map number goes to `0008`, with coordinates in `0000` and `0002`. The foreground helper indexes the 32-column grid at `7E:E800`. Its scene byte chooses a 512-byte record at `7E:2000` (X2/X3 `7E:2800`). The word offset within the scene depends on the two 16-pixel cell indices. The material query uses a separate point actor at D=`1000`, with zero offsets in `+29,+2A`. It loads a word at the material base plus the map ID and discards the adjacent high byte with `AND #$00FF`. Only the low byte counts.

The queue routine runs after the WRAM write. It checks the unrounded pixel differences against `-16 ≤ x-cameraX < 272` and `-16 ≤ y-cameraY < 240`. An excluded point still changes collision. Each admitted point reads eight descriptor bytes via four word loads and emits two 8-byte entries at `7E:F000` plus cursor `A5` (X2/X3 `A6`). Each requests four payload bytes. For the top row the VRAM word address is `5000h + 400h*((x>>8)&1) + 40h*((y>>4)&15) + 2*((x>>4)&15)`. Add `20h` for the bottom row. The consumer executes from ROM on X1. X2 and X3 execute the WRAM copies made by the bounded reset loop at `00:801A`, from `08:8408` and `08:844E` respectively. The checker matches every VMAIN, VMADD and channel-zero register write through `420B` and verifies cursor reset. The PPU, DMA completion, NMI scheduling and queue contention are unmeasured.

## Shared scenes and special branches

Stage and event numbers here and in the case records are decimal. Selectors, parameters, addresses and explicit hexadecimal literals use base 16. The JSON reports the six cell indices that differ between the original foreground and the end of the local restore window. Alias materials are sampled before, after initial opening, after repeat and after restoration.

- **X1 stage 1** events 60 and 64 touch scene `14` in grid positions (28,2) and (28,1). At (7176,423), above event 60, the same WRAM word `7E:4940` changes map 337 → 595 → 337. The native material changes `3D → 0D → 3D`. The queue adds no independent request per alias. The two world Y positions wrap to the same BG1 row.
- **X1 stage 10** event 75 restores different right-column map IDs while preserving all six original materials. Stage 5 ID `16` opens both strips but closes only one. Stage 9 event 42, ID `15`, shares position and pattern with ID `07` event 41.
- **X2** the hatch at (7304,759) uses horizontal strips. The two rows wrap from `53CE,53D0,53D2` to `500E,5010,5012` in BG1 word addresses. Eight ID `11` placements reach separate tables when their shared writer is called. Their admission checks remain outside this test.
- **X3 stage 9** event 32 has parameter `11`. The five-bit test at `01:E219` bypasses closing, so no closed row is credited for this operation. Its six materials remain `00`. Stage 10 event 43 has parameter `43`. The bit-6 branch at `01:E13D` bypasses only the initial edit. The later call at `01:E18A` opens pattern 3. Its initially passable cells become `3D` on restoration.
- **X3 stage 10** events 105, 107, 122 and 124 touch scene `1B` at (22,5), (21,6) and (21,7). Three cells of each edit have two other owners. Event 105 also replaces three left-side `3B` materials with `3D` at the end of the test.

## XSharp comparison

[The level exporter](../../levels/native-boss-doors.md) and `MegaEDXCore/MegaEDX/BossDoorMaps.cs` supply the patterns. The 89 ID `07` doors, the X2 hatch and 25 X3 ID `11` doors match their package at each actually executed edit. The skipped X3 close does not establish a match for its exported closed values. The X1 stage 9 alias matches one shared `boss_door`. The X1 stage 5 gate and eight X2 ID `11` placements have no `boss_door` at that position. Other script handling remains possible.

`BossDoor.Panel` uses strip order, while the native restore requests interleave strips. `BossDoor.SetPanels` calls `SetMapLocal`, and `LayoutMapChanges.WriteLocalMap` copies the selected scene on first edit. `LayoutWorldGeometry.PlaceGeometry` tracks covers per world cell. The measured native aliases above are concrete comparison targets for that design. This study exercises the native routines and reads package metadata. It does not run the managed controller or assert visible-frame parity.

Related notes are `x1-boss-door`, `x1-pool-f336-15`, `x1-pool-f336-16`, `x2-pool-f59a-07`, `x2-service-01de92`, `x3-service-01e317` and the X2 and X3 `service-7e219d` reviews.
