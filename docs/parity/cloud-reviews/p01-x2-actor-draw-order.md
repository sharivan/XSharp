# P01 · X2 USA · Effect and enemy order in the running game

## What changed

The cell's priority at `+$11` selects its map plane. It does not select
which sprite covers a peer on that plane. `$00:D88C` uses the selector
at `+$12` and `$00:D42A` walks the lists front to back. XSharp draws
each layer in the opposite direction. Keep the original dispatch order
within each list and insert the newly admitted actor at its own position.
Sorting the layer by creation time, entity index or raw address would
change unrelated actors and fail for the player and for slot reuse.

* `98984f019` covers smoke, charge, spark, wall kick and contact flash.
  In Begin with Neons the CPU submits smoke `$1838` in list 0,
  charge `$0B48` in list 2, then the fixed body parts and X on 263.
  On 264 and 265 the spark `$1858` joins after charge in list 2.
  A second smoke at `$1878` joins after the first smoke on 266.
  The earlier insertion test painted smoke before charge. The trace
  also had the spark in front of smoke. The new regression exercises
  insertion in both directions, including a reused lower slot.
* `9b17218c2` covers Hanged Reploid, its separate support and detached
  pieces, Disk Boy and shield. On 289 there is no Reploid entry.
  On 290 `$0D18` follows X in list 4. On 291 the support `$1838`
  follows its owner. The test originally returned append (`-1`)
  instead of insertion index 0 against X. The camera has reserved
  both enemy slots before their controls bind. Resolve ownership
  from that pool so release and reuse cannot leave a stale address.
  The detached pieces use list 2. The shield uses list 0, ahead of
  its own body in list 2. On 398 the shield `$0DD8` is still ahead
  of the reused body slot `$0D18`.
* `3a96a0c29` places the three arm images and six history readers
  relative to X through sixteen visits. Adding X to the test exposed
  an inversion even though the weapons were internally sorted. The
  command begun on 483 reaches `$00:D42A` on 484. `$1158` precedes
  X. The core `$10D8` and satellite `$1118` follow X. The satellites
  later exchange lists. The early weapon pass precedes the lower
  addresses of the readers. Recheck order on each selector change.
* `d3b7aff38` adds the Disk Boy projectile in list 4 on input 138
  and Garakuta Robot after the two Reploids on 328 in Slope Jumps.
  The uncharged hook uses list 0. The charged hook follows smoke
  and precedes the spark in list 2. The first five cases failed
  on the old engine. The CPU supplement also found five inversions
  against the shield on 51–55. On release both `$CEBA` and `$CF00`
  submit the hook. The regression exercises its move behind the
  shield when only the late pass remains. See the
  [Strike Chain dispatch](../x2-moth-interrupt-boundary.md#the-first-airborne-strike-chain).

## Reproduction

Use the [paired stage captures](../x2-moth-interrupt-boundary.md#slope-jumps-display-and-stage-palette-split).
Set `XSHARP_TEST_X2_NEONS_VIDEO`, `XSHARP_TEST_X2_BURNER_VIDEO` and
`XSHARP_TEST_X2_SLOPE_VIDEO` to the respective parents of `normal` and
`paused-a`. Each mode contributes its own `calls.csv` and `low.bin`.
Run the following filters against the same Release build.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X2EffectSubmission|FullyQualifiedName~X2CameraSubmission|FullyQualifiedName~X2SlotDrawOrder|FullyQualifiedName~X2AirborneSearchTests'
```

The [effect test](../../../XSharp.Tests/X2EffectSubmissionTests.cs)
uses actual slot selectors and CPU call order. It constructs the
corresponding sprites for each call. It checks the five effect types
in either insertion direction. The [camera test](../../../XSharp.Tests/X2CameraEnemyPoolTests.cs)
also covers slots reserved before actor startup. The following counts
are per playback mode. A pair counts once for each co-occurrence.

| Route | Effect calls | Pairs | Independent states |
| --- | ---: | ---: | ---: |
| Begin with Neons | 960 | 887 | 918 |
| Begin with Burner | 668 | 599 | 798 |
| Slope Jumps | 677 | 615 | 569 |
| Total | 2,305 | 2,101 | 2,285 |

For the CPU controls use Python 3.14, the X2 USA image, the original
movies and `XSHARP_TEST_X2_TASKS`. From `tools/parity` run
`python -B -m unittest discover -p 'test_x2_neons_*.py'`.
The 31 December run also included `test_movie_scene_actors` and
its X1, X2 and X3 variants, for 178 passing cases.

## Independent checks and remaining differences

Repeat the [unassisted recording procedure](p02-x3-live-actors.md#p02-handoff)
with the corresponding X2 movie and `XSHARP_TEST_X2_CAPTURES`. Keep
the diagnostics in new private files. On all 918 Neons states the
before/after comparison found changes only in the drawing order.
The initial 189 unavailable position samples are still unavailable.

| Recording and revision | Equal order | Different | Unavailable | First difference |
| --- | ---: | ---: | ---: | --- |
| Neons before the fixes | 1,965 | 1,170 | 1,168 | 264, spark and smoke |
| Neons after effects | 1,996 | 1,139 | 1,168 | 290, Reploid and X |
| Neons after the enemy fixes | 2,817 | 318 | 1,168 | 483, second arm shot and X |
| Neons after the arm fix | 3,076 | 59 | 1,168 | 490, `$1118` and X |
| Burner after the fixes | 1,820 | 0 | 639 | None among comparable pairs |
| Slope Jumps before the hook and enemy changes | 1,867 | 524 | 718 | 138, `$1318` and X |
| Slope Jumps after the fixes | 2,391 | 0 | 718 | None among comparable pairs |

The first unavailable pair in Neons is `$1878` and `$1838` at 266.
Packers may already have cleared a list's count. A stale pointer
cannot establish order. Preserve unknown comparisons in the general
diagnostic even where a separate CPU capture resolves the pair.

## Supplementary CPU comparisons

`3fe341091` checks the paired display recordings and matches unique
`$00:D42A` submissions to the same input of an unassisted trace.
Run this offline after exporting each trace. Set the three trace
variables to the corresponding private JSONL or JSONL.GZ files.

```sh
python3.14 -B tools/parity/x2_movie_submissions.py "$XSHARP_TEST_X2_NEONS_VIDEO" --movie neons --trace "$NEONS_TRACE"
python3.14 -B tools/parity/x2_movie_submissions.py "$XSHARP_TEST_X2_BURNER_VIDEO" --movie burner --trace "$BURNER_TRACE"
python3.14 -B tools/parity/x2_movie_submissions.py "$XSHARP_TEST_X2_SLOPE_VIDEO" --movie slope --trace "$SLOPE_TRACE"
```

The diagnostic preserves the ordinary counts. It verifies both runs,
the full low WRAM digest, the queue at command construction and its
accepted objects on the next upload where available. An already known
native order must agree when both addresses are unique. Only the
unavailable column above is split in the next table. Missing commands,
repeated addresses and tied or absent managed ranks stay unresolved.
A pair on another input cannot fill a gap.

| Recording | Additional equal | Additional different | Still unavailable | First additional difference |
| --- | ---: | ---: | ---: | --- |
| Neons | 1,121 | 43 | 4 | 443, explosion and shield |
| Burner | 567 | 72 | 0 | 566, smoke and Heart Tank |
| Slope Jumps before the late hook fix | 710 | 5 | 3 | 51, hook and shield |
| Slope Jumps after the late hook fix | 715 | 0 | 3 | None among comparable pairs |

The next reproducible cases are the enemy explosion in `$1838`
against the stored shot (18) and shield (14), starting at 443, and
the Heart Tank in `$1518` against dash smoke in Burner (72). Check
the live item reservation and explosion slot. The remaining 11
additional Neons inversions involve satellites after the first
extra player dispatch. For the timing discrepancy see the
[CPU and display checks](../x2-moth-interrupt-boundary.md#neons-sprite-order-and-the-dash-spark).
On 484 the engine advances logic to 183 instead of 182. There is
also no new player call at 491. The first position and camera
differences remain at 484 in Neons. The corresponding fields agree
wherever comparable in Burner and Slope Jumps. Before and after
the Slope Jumps fixes only drawing order changed across the 569
traced states. No input was shifted. None of these measurements
certifies a whole scene.
