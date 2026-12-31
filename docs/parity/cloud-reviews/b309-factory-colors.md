# B309 · The pipe crawlers use OBJ 5 and two tile rows

The [factory report](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r162-factory-pipe-crawler-palette-b309)
has **two independent fixes** for the X1 module. Resolve Rolling Gabyoall's palette
from byte offset `$0026` (decimal 38) and apply resource `$15`'s two transfers before
composing its frames. Recoloring alone leaves **12 of 302** opaque points on frame 2.
The neighboring drops have separate owners. The same palette reaches them through
resource `$06`.

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Coordinates, counts and absolute visit
numbers are decimal. Addresses below give SNES bus / headerless file offset. This
extends the existing [crawler timing](../native-code/x1/x1-actor-rolling-gabyoall.md)
and [emitter](../native-code/x1/x1-actor-4c.md) checks.

## Bind the two heights

Rows 70 and 71 start on the lower and upper pipes next to the ladder at X=5792.
A terrain query at Y=560 finds material `$13`, then `$12` at 576, 592 and 608.
The original `84:90A0` / `0210A0` query at each crawler X, sampling Y−16, Y and Y+16, returns
`00 / 3B / 00`. For all six emitters it returns `3B / 00 / 00`. The other pairs
below give alternate locations to check if the camera is farther right. The field
report alone does not pin an absolute camera coordinate.

| Row | Event address | Type 3, parameter 0 | Origin X, Y |
| ---: | --- | --- | --- |
| 69 | `85:90DB` / `0290DB` | $4C emitter | 5760, 591 |
| 70 | `85:90E3` / `0290E3` | $4F crawler | 5885, 679 |
| 71 | `85:90EB` / `0290EB` | $4F crawler | 5897, 566 |
| 72 | `85:90F3` / `0290F3` | $4C emitter | 5952, 591 |
| 73 | `85:90FB` / `0290FB` | $4C emitter | 6144, 639 |
| 76 | `85:9113` / `029113` | $4F crawler | 6524, 711 |
| 77 | `85:911B` / `02911B` | $4F crawler | 6590, 599 |
| 78 | `85:9123` / `029123` | $4C emitter | 6592, 623 |
| 80 | `85:9133` / `029133` | $4C emitter | 6752, 623 |
| 81 | `85:913B` / `02913B` | $4F crawler | 6814, 599 |
| 82 | `85:9143` / `029143` | $4C emitter | 6880, 623 |
| 83 | `85:914B` / `02914B` | $4F crawler | 6934, 599 |
| 84 | `85:9153` / `029153` | $4F crawler | 6946, 711 |

Drive one right-edge admission per column, preserving the occupied slots. Hold
the camera at (5744,512) and X at (5800,624), with `$1F19=1` to skip camera and
player terrain updates. Set the draw seed at `$0BA6` to 2. Start t0 at the first
enemy visit after admitting 69–72. This places the two crawlers in `$0EA8` and
`$0EE8`. The other five crawlers are independent admission and initial pose checks.

## Which switch sets the colors

* Row 64 at `85:90B5` / `0290B5` uses type 2 ID `$18`, parameter `$23`.
  With both selectors initially 2, move player Y through 482, 483, 483, 482.
  Object set `$1F08` reads 2, 3, 3, 2. The service runs only on the two crossings.
* Row 67 at `85:90CB` / `0290CB` uses type 2 ID `$1A` with the same parameter.
  Crossing 415, 416, 416, 415 changes only `$1F0A`. The stage palette writes for
  selector 3, with extra selectors 0 and 5, stay below `$0400` in WRAM.
  Row 68 at `85:90D3` / `0290D3` selects cycle 7 over background colors
  `$50–5F` for a 120-tick period. Neither control targets OBJ 5.
* Stage 04 at `86:ACF6` / `032CF6` points to `86:AD88` / `032D88`. Selector 3 at
  `86:AD8E` / `032D8E` chooses the only set in this stage containing resource `$15`.
  Its records at `86:B5FC` / `0335FC` and `86:B602` / `033602` select `$06` and `$15`.
  Both use palette offset `$0026` and adjustment `$50`. The later `$19` and `$00`
  records target OBJ 4 and 6.
* The offset addresses `86:8159` / `030159`. Its program at `86:8393` / `030393`
  supplies 16 little-endian BGR555 words from `85:C720` / `02C720`.
  First color `$80` plus `$50` selects CGRAM `$D0–DF`. The object loader's
  WRAM writes at `$04A0–04BF` match the source byte for byte.
  Their SHA-256 is `8e6822af25f4ff35063bd429cfa03fc5790cb7abd86ad7ad03bd7ba5211bb56d`. All 16 words differ. Index zero is transparent
  when sampled as OBJ. Of the remaining 15 only index 1 has equal RGB channels.

## Follow the actor and the drops separately

The table pairs at `86:A680` / `032680` and `86:A67A` / `03267A` bind `$4F` to script
group/resource `15/15` and `$4C` to `0D/06`. The object service publishes
tile base `$20` or `$00` at `$7F:8200+resource` and base attribute `$2B` at
`$7F:8300+resource`. The initializer copies them to actor offsets `+$18` and
`+$11`. Bit 6 changes orientation. Bits 1–3 select palette 5 throughout.

* `+$01/+$02` on row 70 changes from patrol `02/00` to `04/00` at t40 and
  `04/02` at t41, returning to patrol at t70. The next selection at t110
  enters `04/06` at t111. After 128 updates it becomes `04/08` at t239,
  then resumes patrol at t259. Both bodies keep script group `$15` at
  `+$16`. The extension is assembled on the same actor. Neither requests a
  hostile slot in these visits.
* At t58, t155 and t252, the observed creator direct pages `$0E68` and `$0F28`
  (69 and 72) write `$1F` into `$1428` and `$1468` respectively. The drops
  copy group `$0D` and attribute `$2B`. The hostile pass has already run, so
  both first draw at t59. The right and left drops enter phase 4 at t84
  and t89. Both slots are free by t124.
* Across the 260 visits, the ordinary writer packs 1870 crawler pieces,
  980 emitter pieces and 572 drop pieces. Every piece from
  these owners selects OBJ 5. Sampling the emitter and drop tiles uses the
  `$06` worker throughout.

## Separate palette mismatch from tile placement

The assembly pointer at `8D:803F` / `06803F` selects the eight frame pointers
at `8D:8735` / `068735`. The scatter entry at `86:F1E1` / `0371E1` points to
`86:F358` / `037358`. These are the two actual transfer records for resource `$15`.

| Staging WRAM | VRAM word | Bytes | Relative tile IDs | Source tile indices |
| --- | --- | ---: | --- | --- |
| `7F:0300` | `7200` | 320 | 0–9 | 0–9 |
| `7F:0440` | `7300` | 256 | 16–23 | 10–17 |

A contiguous array indexes the second row six tiles too far into the decoded
resource. To isolate that change, keep the OAM pieces, clipping, flips, source
worker and palette fixed. Compare the first opaque color index per owner and
coordinate against a single contiguous placement starting at VRAM word `$7200`.
The optional host check reads the packaged atlas, subtracts each frame origin,
and verifies every opaque coordinate and color index against this flat control.
It normalizes horizontal reflection with `x → −1−x`. Frame 6 submits one fully
transparent piece under both layouts.

| Assembly frame | First t, normal / flipped | Pieces | Native opaque colors | Native pixels | Flat pixels | Different opacity | Different index where both opaque |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 0 / 69 | 4 | 11 | 308 | 326 | 202 | 30 |
| 1 | 60 / 65 | 4 | 10 | 328 | 180 | 148 | 0 |
| 2 | 52 / 142 | 4 | 8 | 302 | 12 | 290 | 0 |
| 3 | 45 / 135 | 4 | 10 | 328 | 180 | 148 | 0 |
| 4 | 175 / 126 | 2 | 7 | 210 | 98 | 112 | 0 |
| 5 | 164 / 115 | 2 | 7 | 210 | 98 | 112 | 0 |
| 6 | 170 / 121 | 1 | 0 | 0 | 0 | 0 | 0 |
| 7 | 41 / 130 | 4 | 11 | 308 | 326 | 202 | 30 |

Use the [exporter's RGB conversion](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/EnemyExtractor/RuntimeArtExporter.cs#L246-L253)
of eight times each five-bit component. Every native index used on these
crawler frames differs in RGB from the corresponding diagnostic gray. This
comparison precedes scene lighting, blending and background occlusion.

## Host handoff

In [the stage package](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel), all 13 checked object origins and IDs
match. The [X1 roster](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.X1/Roster.cs#L34) supplies the
[crawler](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.X1/Enemies/Functional/RollingGabyoall.cs#L14-L22)
through [module lookup](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/BaseEngine.cs#L5140-L5146).
The [recipe](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/enemies/x1-art-recipes.json#L555-L578) chooses diagnostic grayscale.
Its [packaged definition](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.X1/Assets/Enemies/RollingGabyoall.json#L1-L16) has context −1/−1 and
tile bias 0. [Precache](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.Common/EnemyDefinition.cs#L163-L169)
uses this palette and sheet. [OnCreate](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.Common/ContentEnemy.cs#L56-L63)
selects the definition key.

For this actor, check `PaletteIndex = 38` with the
[byte offset reader](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/EnemyExtractor/SpriteExtractor.cs#L87-L92).
Use the two scatter destinations when preparing the frames. The existing
[context and flat paths](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/EnemyExtractor/RuntimeArtExporter.cs#L202-L227)
copy contiguous decoded chunks. Merely supplying context 4/3 still requires
the split inside this resource. Preserve the independent drop owner, leave
the other palette slots alone and compare both headings including frame 6.

## Selected executed instructions

| Bus / file | M/X bits | 65C816 | Observation |
| --- | --- | --- | --- |
| `80:B087` / `003087` | 8/8 | `JSR $B08B` | Request the new object set after crossing row 64. |
| `80:B4FD` / `0034FD` | 8/8 | `PHP ` | Save status on entry to the separate stage palette service. |
| `80:D257` / `005257` | 8/8 | `JSR $D4A3` | Visit the hostile slots before their sources. |
| `80:D271` / `005271` | 8/8 | `JSR $D500` | Walk the regular enemy slots. |
| `87:D119` / `03D119` | 8/8 | `LDX $01` | Read the primary phase from the actor direct page. |
| `87:D179` / `03D179` | 8/8 | `JSL $82827D` | Initialize the crawler from its enemy ID. |
| `82:828A` / `01028A` | 8/8 | `LDA $A5E4,X` | DB=$86, X=$9C on $4F and $96 on $4C. Read the script group. |
| `82:8293` / `010293` | 8/8 | `LDA $7F8200,X` | X is now the resource ID. Read the tile base for +$18. |
| `82:8299` / `010299` | 8/8 | `LDA $7F8300,X` | Fetch the base attribute for +$11. Both IDs get $2B. |
| `87:D2EA` / `03D2EA` | 8/8 | `JSR $D328` | Classify the patrol draw. |
| `87:D2ED` / `03D2ED` | 8/8 | `BNE $87:D327` | Z clear skips the choice. Both tested choices fall through. |
| `87:CA41` / `03CA41` | 8/16 | `JSL $828358` | DP remains the $4C emitter. Look for an empty hostile slot. |
| `87:CA45` / `03CA45` | 8/16 | `BNE $87:CA78` | Z clear exits on failure. In these visits Z is set and X selects a free slot. |
| `87:CA4C` / `03CA4C` | 8/16 | `STA $000A,X` | Write A=$1F to the projectile selector. |
| `87:CA56` / `03CA56` | 8/16 | `STA $0011,X` | Inherit the emitter attribute. |
| `87:CA5B` / `03CA5B` | 8/16 | `STA $0016,X` | Inherit script group $0D. |

## Reproduce and limits

From the repository root set `XSHARP_TEST_ROM_X1` to the approved private
image. The host check reads Git revision `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b` with `git show`.
The native and flat probes run without that checkout. Only numerical
comparisons leave memory.

```sh
python -B tools/parity/native_x1_factory_colors.py --write --check-host
python -B tools/parity/test_x1_factory_colors.py -v
```

These are linked event, object task, enemy and OAM probes with a fixed
camera. They do not replay the user's screenshot or execute the managed
renderer. Retest the final scene with the corrected exporter, including
the other crawler origins and a normal room transition. The stage, event
IDs and palette selection here apply only to X1. No X2 or X3 binding follows
from this result.
