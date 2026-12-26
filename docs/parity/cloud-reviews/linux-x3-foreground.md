# X3 USA, stage 04 foreground through the upper door

Family 2 record 6 (`$3C:DCBF`, file `$1E5CBF`) at (1152,1920) uses `$08/80`. The `$39:BA6D` predicate accepts 1024 ≤ X < 2032. Its caller needs both an allocated event and an eligible visit. In this CP0 route the door delays removal until X=2075.

## Admission and release

Counts identify completed advances. A PC callback tagged n sees the counter before image n+1. The first `$00:9ABC` at counter 827 sets `$1FAE=4` and `$1FB5=0`. A camera move from 895 to 897 scans the column and assigns `$1D28`, linked through `$FA20`. The first `$39:B9DF` visit changes the shadows one advance later. The following NMI copies `$C9/$CA` at `$7E:2101/2106` and `$C1/$C2` at `$7E:2336/233B`. The table shows post-advance shadows in TM, TS, CGWSEL and CGADSUB order.

| Advance | Player | Camera | $09DA | $1F2A | Slot | Phase | $FA20 | Shadows |
| ---: | --- | --- | --- | ---: | --- | ---: | --- | --- |
| 1517 | (1023, 1919) | (895, 1792) | `04` | 0 | `0000` | 0 | `8000` | `13 00 00 00` |
| 1518 | (1025, 1919) | (897, 1792) | `04` | 0 | `1D28` | 0 | `8001` | `13 00 00 00` |
| 1519 | (1026, 1919) | (898, 1792) | `04` | 0 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 1520 | (1028, 1919) | (900, 1792) | `04` | 0 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 2103 | (1668, 2191) | (1536, 2048) | `04` | 0 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 2104 | (1670, 2191) | (1536, 2048) | `04` | 0 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 4789 | (2020, 623) | (1792, 512) | `04` | 0 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 4790 | (2021, 623) | (1792, 512) | `04` | 1 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 4904 | (2031, 623) | (1846, 512) | `1C` | 1 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 4905 | (2032, 623) | (1848, 512) | `1C` | 1 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 5092 | (2075, 687) | (2048, 512) | `1E` | 1 | `1D28` | 2 | `8001` | `13 10 02 4B` |
| 5093 | (2075, 687) | (2048, 512) | `1E` | 0 | `0000` | 0 | `8000` | `13 00 00 00` |
| 5094 | (2075, 687) | (2048, 512) | `00` | 0 | `0000` | 0 | `8000` | `13 00 00 00` |

The `$39:B9FD` check (file `$1CB9FD`) is absent during the entire 4790–5092 door interval. Advance 4905 crosses 2032 while the player is in action `$1C`. There are 188 advances from crossing to release. At 5093 the door flag has dropped when `$39:B9FD`, `$39:BA80` and `$39:BA03` run. The display registers still receive `13 10 02 4B`. They receive `13 00 00 00` on 5094. Seven earlier advances also lack the call, with unchanged `$09CC` at 2650, 2655, 2662, 2666, 2679, 2684, 2740.

The paired images at 1516–1524, 4901–4911 and 5089–5097 have zero changed dots. The register taps establish the edge timing. Only the interior sample has a visible overlap.

## Controlled boundary tests

Reuse the state at 2085. On advance 2103 with D=`$1D28`, supply a word in A at `$39:BA72` (file `$1CBA72`) for the two comparisons. Restore A=1668 on exit with the resulting flags intact. P at input is `$14`, with 16-bit A and 8-bit X/Y. The player does not move to the test position. The first control passing at 1024 uses the same natural player and camera as the one failing at 1023.

| A | Kept | Return PC | P | Changed dots against normal, 2102–2106 |
| ---: | --- | --- | --- | --- |
| 1023 | no | `39:BA83` | `B5` | 0, 0, 375, 348, 348 |
| 1024 | yes | `39:BA7F` | `B4` | 0, 0, 0, 0, 0 |
| 2031 | yes | `39:BA7F` | `B4` | 0, 0, 0, 0, 0 |
| 2032 | no | `39:BA83` | `37` | 0, 0, 375, 348, 348 |

Outside the interval only `$C2/$C9/$CA`, `$1D28/$1D29` and `$FA20` differ in WRAM on advance 2103. The next three images exactly match the disabled control. For each boundary trial the other four memory domain hashes match the normal run on all five advances.

## Visible overlap

One control temporarily zeros `$C2/$C9/$CA` between `$7E:20FF` and `$7E:233E` in each NMI, restoring all three shadows before the next game visit. Five more views isolate BG1, BG2, OBJ, the backgrounds together and the backdrop. Normal and control logs agree on inputs to the scene, counters, lag flags and all five memory domains.

Across 33 images from 2089 through 2121, both isolated tilemaps match 3,784,704 RGB5 dots at the previous scroll, with one line added to Y before lookup. At all 6,127 dots that changed, the disabled view equals BG1 with sprites hidden. The enabled color is the floor of (BG1 + OBJ) / 2 per five-bit channel. These checks cover measured overlaps. They leave other layer priorities and other kinds of actors open.

Image 2104 has 375 changed dots. Use camera (1536,2048) and BG2 (896,1408). Map locations are byte offsets in VRAM. OBJ slots 24 and 28 use attribute `$62`.

| Pixel | BG1 map | Word | BG1 index | BG1 alone | OAM | OBJ index | OBJ alone | Visible |
| --- | --- | --- | --- | --- | ---: | --- | --- | --- |
| (131, 137) | `A460` | `7EB9` | `76` | `0905` | 24 | `99` | `40C4` | `24E4` |
| (135, 131) | `A420` | `7EA9` | `72` | `1DAC` | 28 | `99` | `40C4` | `2D28` |
| (138, 130) | `A422` | `7EA8` | `78` | `1947` | 28 | `97` | `7E00` | `49A3` |
| (128, 142) | `A460` | `7EB9` | `71` | `1D8B` | none | — | — | `1D8B` |

Use the displayed pose for the overlap. Both transfers from the preceding `$0500/$0508` records match current VRAM byte for byte. The first targets `$C000` and the second targets `$C200`. The pose pointer comes from `$18`.

| Image | WRAM at | Position | Pose | Marker | Pointer | First source | Second source |
| ---: | ---: | --- | --- | --- | --- | --- | --- |
| 2104 | 2103 | (1668, 2191) | `0C` | `89` | `0DBAA2` | `2DA4A0` | `2DA6A0` |
| 2105 | 2104 | (1670, 2191) | `16` | `89` | `0DBBD4` | `2DCD00` | `2DCF00` |

## Reproduction

Use the pinned X3 USA image, CX4 and Linux BizHawk 2.11 BSNESv115+. The approach starts at power on. The climb branches from 2085. Layer and comparison trials load the appropriate approach or climb state. Keep the original Lua recipes, raw observations and all inputs private. See the [receipt](linux-x3-foreground.json) for route hashes, per-image counts and the two queued transfers.

Run `python -B tools/parity/linux_x3_foreground.py FIRST --capture --private-recipes RECIPES --emulator PATH/EmuHawk.exe --rom X3 --cx4 CX4 --timeout 3900`. Use a new directory outside Git for each capture. Run the same verifier with `FIRST --repeat SECOND` to compare every CSV, image, memory block and completion receipt. Add `--markdown` to regenerate this guide. No XSharp replay is included.
