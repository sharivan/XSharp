# X1 flooded pools and the fortress blend

USA 1.0 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Level package **02** selects stage `$02`. Package **11** uses decimal numbering and selects stage `$0B`. Coordinates are world pixels and right and bottom ends are exclusive. The [evidence](evidence.json) includes the headerless file offsets, placement records, palette ranges and CPU observations.

| Location | Surface source | Color source |
| --- | --- | --- |
| Chameleon pools | Foreground variant in BG1. The player can also trigger sprite effects. | BG palette 1, including the cycle at `$85:80DB`. The tested path has no color math. |
| Fortress shafts | High-priority BG2 tiles extend across the bottom 256-pixel row of the background from X 1024 to 2816. | BG palette 5, usually slot `$58`. In the active region the PPU takes the half sum of two opaque inputs, with BG2 in front of low BG1. |

Neither path requests the [stage 01 BG3 surface](../native-x1-stage-composition/README.md) or its follower. The tests found no window clipping of the surface. A region that **enables color math** and tiles that **bound the visible color** serve different purposes.

## Foreground placement

Start package 02 at checkpoint zero, camera (0,512), player (128,512). The [variant service](../native-code/x1/x1-stage-variant.md) checks overflow after testing the word at `$1F87` in 16-bit accumulator mode. Bit 6 of `$1F88` selects the altered layout. Controls include 00, 3F, 40, 5C, 80 and FF hex. Only `$7E:E841..E844` and `$7E:E864..E867` change in that foreground layout. Expanding the new scene IDs changes 340 16-pixel map words within the examined scene grid.

| Material change | Cells |
| --- | ---: |
| `00 to 0D` | 210 |
| `00 to 0E` | 43 |
| `3B to 0E` | 20 |
| `3B to 3B` | 60 |
| `3C to 3C` | 7 |

The variant has 63 surface cells (material `$0E`) and 210 submerged cells (`$0D`) in rows Y below 1024. The base grid has none there. Another 63 and 210 in the lower source rows are excluded from the foreground comparison. At Y 864 material `$0D` starts at X 1344 and occupies [1344,1392) and [1408,1664). At (1104,864) material `$3B` remains under the surface on both paths. Water contact cannot be inferred by extending the surface downward.

| Package | First Y | Surface X range |
| --- | ---: | --- |
| 02 | 688 | [608,768) |
| 02 | 688 | [1056,1184) |
| 02 | 704 | [288,384) |
| 02 | 848 | [1024,1392) |
| 02 | 848 | [1408,1664) |
| 11 | 768 | [1568,1600) |
| 11 | 768 | [2640,2736) |

Each of the 63 Chameleon cells was also read by the [type 1 ID 18 follower](../native-code/x1/x1-pool-f3cf-18.md) lookup at `$82:EF35`, entering the current foreground through `$84:90A0`. This controlled sample stops before pose selection. The effect rounds Y to `(playerY+8) & $FFF0`, temporarily adds an eight-pixel probe offset and accepts exactly `$0E`. For the left pool the accepted inputs are X [288,384), Y [696,712). Events 2 and 18 place these effects. The [player's own effects](../native-code/x1/x1-water-surface.md) have additional HP and edge gates.

All 126 top quadrants use BG1 palette 1. Of these, 106 have high priority and 20 low. The [background camera](../native-code/x1/x1-event-03.md) at checkpoint zero uses mode `$0E`, which targets half horizontal speed and Y minus 256. High BG2 tiles occur only in [16,240) × [512,688) of this background. The shallow edges project above this strip. For a visible world X and left camera L, BG2 X is `X−L+floor(L/2)`, at least `floor(X/2)`. The deeper cells start at X 1024 or beyond, outside that strip at stable scroll. Event 0, type 1 ID `$33` selector `$16`, loads 16 colors at CGRAM index `$10`. Its player interval is [0,1984). Slots 11, 12, 17, 18, 19, 1A and 1B hex change over three eight-visit phases. The later type 2 ID 04 crossings at X 5184 and 6976 lie well beyond the pools.

| Chameleon sample | Map | BG1 word | Priority | CGRAM | BGR555 across the three phases |
| --- | --- | --- | --- | --- | --- |
| (288,705) | 2AC | 27A1 | High | 19 | 4DA8 / 7B55 / 724D |
| (608,689) | 297 | 27A1 | High | 19 | 4DA8 / 7B55 / 724D |
| (1056,689) | 2AC | 27A1 | High | 19 | 4DA8 / 7B55 / 724D |
| (1024,849) | 322 | 078B | Low | 19 | 4DA8 / 7B55 / 724D |
| (1408,849) | 329 | 278B | High | 19 | 4DA8 / 7B55 / 724D |

## Fortress controls and geometry

The [full-speed mode](../native-code/x1/x1-shared-80dfca.md) at checkpoints 3 and 4 keeps both scrolls aligned on the controlled camera steps. The initial screen controls match the Chameleon cases. At checkpoint 3 the player begins at (1600,512), camera (1536,512). [Event 42](../native-code/x1/x1-event-00.md) at `$85:A400` uses rectangle `$86:EC82`. Every player visit in [1664,1712) × [656,704) reaches `$81:F708` four times. Selectors 3E, 3F, 2E and 0A hex set the two screen control pairs, minimum camera X 1536 and maximum camera Y 768. The enable persists after leaving that rectangle. At checkpoint 4 the player begins at (2832,512), camera (2704,512). [Event 59](../native-code/x1/x1-event-04.md) at `$85:A486` enables on crossing X 2816 to the left at `$81:FC24` and clears on the forward crossing at `$81:FC3B`.

The camera preload admits the real placements. Subsequent visits control player coordinates directly. The table records writes by the [display publisher](../native-code/x1/x1-shared-808a45.md), in hexadecimal order TM, TS, CGWSEL, CGADSUB, HDMAEN.

| Package | Checkpoint | Flag 1F88 | Player | Writer | 212C 212D 2130 2131 420C |
| --- | ---: | --- | --- | --- | --- |
| 02 | 0 | 00 | (128,624) | None | `17 00 00 00 00` |
| 02 | 0 | 5C | (128,624) | None | `17 00 00 00 00` |
| 11 | 3 | 00 | (1664,655) | None | `17 00 00 00 00` |
| 11 | 3 | 00 | (1664,656) | 81:F708 ×4 | `17 15 02 7F 00` |
| 11 | 3 | 00 | (1688,680) | 81:F708 ×4 | `17 15 02 7F 00` |
| 11 | 3 | 00 | (1584,780) | None | `17 15 02 7F 00` |
| 11 | 4 | 00 | (2832,624) | None | `17 00 00 00 00` |
| 11 | 4 | 00 | (2816,624) | None | `17 00 00 00 00` |
| 11 | 4 | 00 | (2815,624) | 81:FC24 | `17 15 02 7F 00` |
| 11 | 4 | 00 | (2816,624) | 81:FC3B | `17 00 00 00 00` |

The reset sets the window enable masks to zero. The sampled setup, event visits and publisher do not rewrite `$2123..212B` or `$212E..212F`. Fixed color writes are `20 40 80` hex, setting all components to zero. Under `17 15 02 7F`, the main screen enables BG1, BG2, BG3 and OBJ. The subscreen excludes BG2. CGWSEL selects the subscreen without color-window clipping and CGADSUB requests half addition. These samples use opaque tiles on both screens, with no intervening sprite or BG3.

The bottom BG2 strip contains 7,168 high priority, palette 5 descriptors. All 458,752 pixels have nonzero indices. The initial pattern writer [at $80:8B90](../native-code/x1/x1-shared-808b90.md) makes tile 08 solid index 8. 6,678 descriptors select this tile. The [stage transfer](../native-stage-jobs/x1.md) supplies the remaining characters from resource 94 hex. Events 41 and 58 select palette program `$15` at `$85:80F8`, covering player X [1376,2960). Only 539 pixels, on tiles AE and AF hex, use slots 51 through 53 that change every eight visits. The first 16 lines use none of the cycling slots.

| World | BG2 slot | BG2 alone | BG1 slot | BG1 alone | Half sum |
| --- | --- | --- | --- | --- | --- |
| (1568,768) | 58 | 40C0 | 5B | 18C4 | 2CC2 |
| (1575,770) | 54 | 7357 | 59 | 0C80 | 3DEB |
| (1578,859) | 53 | 4945 / 3CE2 / 59EA | 5A | 10A2 | 2CE3 / 24C2 / 3546 |
| (2656,768) | 58 | 40C0 | 5B | 18C4 | 2CC2 |
| (2663,770) | 54 | 7357 | 59 | 0C80 | 3DEB |
| (2700,824) | 52 | 3CE2 / 59EA / 4945 | 5B | 18C4 | 28C3 / 3947 / 3104 |

The last columns are conditional BGR555 values before brightness, using `floor((main+sub)/2)` per channel. To test the normal non-interlaced projection at a given published scroll, subtract horizontal scroll from world X and vertical scroll plus one from world Y. At (1536,719) the first three samples land at (32,48), (39,50), (42,139). At (2560,655) the other three land at (96,112), (103,114), (140,168). Select a published frame without foreground objects over those points. Compare both planes and the palette phase independently of their final sum.

## Engine and replay

[BackgroundFollow](../../../XSharp/Engine/Entities/Logical/BackgroundFollow.cs) provides full and half-X tracking with a 16-pixel step and 256-pixel correction. The fortress branch of [DrawBlendedLayers](../../../XSharp/Engine/SnesColorComposition.cs) samples lower terrain and actors separately from upper background. [ForegroundBlend.Composite](../../../XSharp/Engine/Entities/Logical/ForegroundBlend.cs) averages opaque five-bit channels. These source paths are consistent with the two opaque input samples. Live layer priority, preemption by sprites, palette timing and rendered parity need separate measurement.

Run `python -B tools/parity/native_x1_flooded_pools.py` with `XSHARP_TEST_ROM_X1` set. Use `--write` after reviewing changed evidence. The [tests](../../../tools/parity/test_x1_flooded_pools.py) also compare the camera encodings when all three revisions are supplied. The probes follow the [stage admission fixtures](../../../tools/parity/test_x1_stage_admission.py). They substitute the audited level buffers, omit external transfers and scheduler waits, and execute camera and display code separately from the [palette worker](../native-palette-cycles/README.md). Only the listed CPU paths and conditional colors are established. No image or tile data is emitted.
