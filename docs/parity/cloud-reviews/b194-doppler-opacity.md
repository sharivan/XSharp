# B194 · Which secondary rows can show through the foreground?

ENG-20261229-15, R47. These counts reuse the [609 camera
positions](b194-doppler-background.md) and the two origins established
there. The report has no frame number. The sweep controls the camera
independently of X, including positions whose reachability in play
remains open. Rows below are in the host convention, sampling world
Y plus one at screen Y zero.

## Load and occupancy

* `$00:87D7` with X=0 writes 256 words beginning at VRAM word `$1000`.
  `$00:B47A` at selector `$1E` resolves `$06:F4FF`, resource `$7C`,
  19,776 bytes at word `$1100`. Run the worker independently and use the
  entire result after the 512-byte prefix. Stage 13 dynamic selector
  zero has no further queue items.
* `$00:BD0C` points both planes to `$14:C200`. Map ID zero uses tile
  zero in all four quadrants. The bitwise union of its four index planes
  is empty on all eight rows. A zero cell contributes no opaque pixels.
  Of 65,536 positions per secondary scene, scenes 0, 1 and 2 have
  respectively 0, 49,152 and 49,150 nonzero indices. No high-priority
  BG2 tile occurs in these three scenes.
* With the two planes enabled, count a nonzero BG2 position only when
  BG1 is transparent there. At the checkpoint (256,3584) BG1 covers
  every position in the final 33 rows where the secondary scene has
  already reached its zero strip. At X 1792 with the same Y these
  rows are fully transparent on both planes, using **either** origin.

## First difference between the two origins

The control holds the maps, loaded tiles and foreground fixed. Native
uses secondary Y equal to foreground Y minus 3072. Undriven uses
512 plus half the change from 3584. Lost and gained positions count
only differences in which BG2 positions can show through. Clear rows
have zero nontransparent positions across both planes over 256 pixels.

| Foreground at X 1792 | Native clear rows | Undriven clear rows | Lost | Gained |
| ---: | ---: | ---: | ---: | ---: |
| 3584 | 33 | 33 | 0 | 0 |
| 3582 | 31 | 32 | 258 | 2 |
| 3580 | 29 | 31 | 514 | 2 |
| 3456 | 0 | 0 | 12096 | 2 |
| 3328 | 0 | 0 | 12290 | 0 |
| 3120 | 0 | 0 | 32 | 0 |
| 3070 through 2560 | 0 | 0 | 0 | 0 |

Across the sweep, 232 positions lose some uncovered secondary pixels.
The counts sum to 1,879,000 lost and 168 gained over the sampled
positions. There are 32 positions with extra fully clear rows, totaling
272. At Y 3552 the native origin leaves one such row and the undriven
origin leaves 17. At Y 3520 only the undriven origin still has one.

At all 256 sampled negative secondary Y positions the foreground covers
the entire viewport and the native secondary plane is transparent.
Restoring the missing scene submissions alone cannot alter either
plane's visible coverage there. The first measured discrepancy worth
checking in a captured playthrough is the vertical rate earlier in the
ascent. No color conclusion follows from a transparent position. This
test omits backdrop color, palettes, other layers, window registers and
color math. It computes neither a screenshot nor final host output.

## Controls for changing tiles

Run each admitted `$02` actor through `$07:84EB` with its camera held
in range. Setup is visit zero. Drain the queue between visits and
observe the descriptors at `$04:BCE6`.

* Subtype 6 first writes 512 bytes to word `$36A0` at visit 1, then
  visits 12, 24 through 96. The first source repeats at 96. All eight
  transfers preserve all 1,024 occupied positions of tiles 618–633.
* Subtype 5 writes 416 bytes to word `$21E0` at visits 1, 6, 12 and
  18. Neither loaded map references tiles 286–298.
* [The hatch patch](b194-doppler-hatch.md) replaces three instances of
  map 161 at `$7E:3D8C` with maps 1, 2 and 3. All four maps are fully
  opaque. These actor checks isolate eligibility and local changes.
  They do not reproduce the global order of queue consumers.

With `XSHARP_TEST_ROM_X3` set to the pinned USA image, run
`python -B -m unittest -v test_x3_doppler_opacity` from `tools/parity`.
All calculations use memory local to the process.
