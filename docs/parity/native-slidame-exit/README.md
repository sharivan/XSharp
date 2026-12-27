# X2 Slidame field motion and terrain reset

The two implementations agree on the measured fields for all five
placements and five interrupted Intro branches, a total of **1,049
visit comparisons**. Each comparison includes the cumulative foreground
edits at that visit. The additional clock control changes two movement
requests on one visit.

| Variant or exit visit | Visits | Rows | Movement CPU / managed | Closure | Cells before / after reset | Different rows |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 179–338 | 160 | 16 / 16 | 8 | 244 / 278 | 0 |
| 1 | 228–404 | 177 | 16 / 16 | 8 | 248 / 336 | 0 |
| 2 | 249–432 | 184 | 16 / 16 | 8 | 288 / 376 | 0 |
| 3 | 249–432 | 184 | 12 / 12 | 40 | 208 / 328 | 0 |
| 4 | 286–469 | 184 | 16 / 16 | 8 | 304 / 384 | 0 |
| 221 | 220–251 | 32 | 2 / 2 | 0 | 106 / 278 | 0 |
| 299 | 298–329 | 32 | 0 / 0 | 0 | 210 / 278 | 0 |
| 313 | 312–343 | 32 | 0 / 0 | 2 | 244 / 278 | 0 |
| 314 | 313–344 | 32 | 0 / 0 | 2 | 244 / 278 | 0 |
| 315 | 314–345 | 32 | 0 / 0 | 1 | 244 / 278 | 0 |
| 221-late | 220–251 | 32 | 2 / 0 | 0 | 106 / 278 | 1 |

## Scope and reproduction

The [body](../native-code/x2/x2-actor-slidame.md) accepts the player on
visit zero. [The fields](../native-code/x2/x2-pool-f59a-03.md) are
allocated on visits 179, 228, 249, 249 and 286. Each trial includes all
five layers of state used by this comparison. They are the body, the
pair of side devices, the field count, the two CPU command sites and
the edited foreground. The table counts movement and closure requests
without evaluating audio output. Coordinates use 1/256 pixel units.

* `test_x2_slidame_exit.py` starts at one actual marker per run and
  supplies the stage foreground, the associated map pointers, the
  player's integer coordinates at (X−73,Y) and the camera at
  (X−128,Y−128). X and Y denote the marker. The player does not
  participate in collision. Each visit starts with the supplied clock
  and drained presentation cursors. The field scan precedes the body,
  then the two devices. The small-object pass follows them.
* The .NET fixture calls `AdvanceSlidameEncounter` in the existing
  integration host. It enables original slot limits, uses a 16 by 28
  scene test world, installs the expected map IDs and places two solid
  stops at X−96 and X+80 on the side row. Positions are absolute.
  The player has NoClip. Test scene and map identities exercise the
  actual controller and placement functions. No level artwork, pixel
  output or music is involved in the comparison.
* The supplied logic clock starts at 51 except for variant 2, which
  starts at 115 to align movement and closure requests with the
  [stage 09 probe](../../enemies/native/slidame-encounter-source.json).
  Camera X changes to X−385 at arrival plus 215. The five ordinary
  comparisons run from allocation through body retirement.

## Ordered updates

* Stage 09 variant 3 begins at (640,1904). On visit 344 the right
  field in slot $1638 reaches 648.5 and its integer X equals the
  shifted endpoint 648. The body clears the lone low stop bit and
  retains $80. On 345 the second left record at $1548 reaches 632
  and blocks the next record, still at 631.5. Both flags end at $81.
  The pair renews the closure request from 345 through 384, giving
  40 requests. Each other placement has eight.
* $2A:A8C4 writes 459, 456, 524, 376 and 544 cells during the field
  phase, with repeats. The script compares the Intro's 244 distinct
  cells with the archived translated digest. The restoration programs
  from $06:BB99 execute 16, 33, 40, 40 and 40 groups. Their 288, 432,
  512, 456 and 512 stores match all five archived group-order hashes.
  The managed comparison takes the last write per cell at each visit.
  It cannot establish order between overlapping stores within a visit.
* The CPU copies the full Intro state before visits 221, 299, 313,
  314 and 315. Each copy changes only the camera position and keeps
  the ordinary clock. Managed trials run the same prefixes again.
  The table includes one visit before the camera change and 30 after.
  On 221 the fields move before the exit and run once more before
  removal on 222. The body retires after 18 visits. Both side bursts
  occur after 27, nine visits after the body is gone. At 299 the
  near-target path shortens the burst delay to five.
* A camera change on 313 or 314 causes two bursts one visit later.
  With the change on 315 the narrow screen test parks the body first.
  The reset starts on 316, fields survive until the update on 317
  and the two bursts are absent. The CPU tests check the burst and
  teardown requests in addition to the shared comparison columns.

## Dispatcher clock control

On interrupted runs the managed dispatcher is created with the host
clock at zero. The `221-late` control creates it immediately before the
gate, with the previous host clock of 271. `X2ActorDispatcher.OnSpawn`
sets the counter origin there, so host visit 272 reads 1 instead of
16. The fixture checks both readings. The two movement requests on
visit 221 are absent with the later creation. The native schedule
remains unchanged. This differentiates fixture timing from an engine
difference under matching clocks. No full stage admission sequence
was simulated.

Run `python -B tools/parity/native_slidame_exit.py` to check the
saved results, or add `--compare-managed` for new measurements.
[managed.csv](managed.csv) begins with the trial key followed by
visit, state, bodyX, bodyY, devices, leftX, rightX, fields, movement, closure, cells, sha0, sha1, sha2, sha3, sha4, sha5, sha6, sha7. State is the body phase using native codes.
A missing side has X=−1. Body coordinates after release are retained
values. Cells count distinct edited 16-pixel coordinates. The eight
remaining signed big-endian words encode SHA-256 of sorted
`row,column,mapId` records joined by LF without a final newline.
[comparison.json](comparison.json) identifies the pinned input and
reports disagreements by column.
