# Road Attacker projectile at the right edge

Only [clip 4, TAScar](frame-advance-tascar.json) of the seven Intro
movies has live type $0A projectiles in the $1428..$1627 pool. These
are Road Attacker shots. The projectile assembly number $21 does not
refer to small-effect slot type $21.

## Dispatch and projection

* On USA Rev 1, `$82:8C14` sets phase 2, assembly $21 and script 0.
  `$82:8C2F` clears palette bits, leaving palette 0 even under the
  highway lighting. Bit 6 of +$11 selects horizontal velocity
  ±$0400. `$82:8C4E` moves the active projectile on subsequent
  updates. The only image is 0.
* `$80:D6A7` reads the assembly table. Entry $21 at `$8D:8063` points
  to `$8D:8AC5`, whose first image at `$8E:90BB` consists of two 8×8
  pieces using tile $FE at (0, −4) and (−8, −4). The former is
  horizontally flipped. These nine bytes and both pointers agree on
  the USA ROM used for the asset and the Rev 1 movie ROM.
* `$80:D76A` transforms each anchor. It adds $10 to the resulting
  horizontal position and rejects unsigned values at least $010F.
  A part at screen X=255 therefore cannot submit even its first
  column. Its sibling at 247 can still draw. The full projectile
  remains active. The 16×8 atlas is valid for ordinary positions.
* [The export recipe](../../enemies/x1-projectile-art-recipes.json)
  requests frame 0 in `X1PieceFrames`. The existing exporter saves
  both offsets and sizes as `X1Pieces`. The engine's original animation
  path splits the existing texture at the boundary, after mirroring.
  There is no projectile lifetime, damage or physics change.

## Reference and limits

A scan of the uninterrupted replay found all 612 initialized projectile
records at the same camera-relative integer coordinates with matching
image and draw flag. Nine other records are pending allocations with
stale image bytes. Only the initialized records were projected. After
excluding repeated logic samples and shots with no on-screen opaque
pixels, the normal-speed recording contains 533 shot projections.

The [regression](../../../tools/parity/test_x1_road_shot_pixels.py)
finds all last-column crossings in the original memory stream and checks
the previous, current and following submissions. These use the next
displayed PNG. They all pass through X=253, 255 and 258 at Y=167.
The old middle crop contained 28 opaque texels instead of 22. The
correction removes six excess pixels in each crossing.

| WRAM sample | Slot | PNG | Visible matching texels before, at and after the edge |
| ---: | --- | ---: | --- |
| 595 | $1468 | 596 | 19/38, 11/22, 5/10 |
| 686 | $1428 | 687 | 38/38, 22/22, 10/10 |
| 767 | $1428 | 768 | 38/38, 22/22, 10/10 |

At 595 the foreground truck covers the bottom half of the shot. The
full projection scan found 22,131 matching RGB555 values across 22,802
opaque pixels, including the covered ones. There were 498 fully matching
projections. The other 35 occur at 371–376 and 426–431 (roadside lamps),
521–528, 591–592, 594–597 and 637–644 (foreground trucks), and 716
(an explosion). These overlaps remain outside the isolated sprite
check. This comparison does not validate the complete renderer or
vehicle controller.

For the recorded edge checks, set `XSHARP_TEST_X1_INTRO_VIDEO` to
the folder containing `4/normal` and run
`python -B -m unittest tools.parity.test_x1_road_shot_pixels`.
The [C# tests](../../../XSharp.Tests/RoadAttackerSpawnTests.cs)
check both facings using the runtime sheet and the existing
[slot lifetime fixture](road-shots.csv).
