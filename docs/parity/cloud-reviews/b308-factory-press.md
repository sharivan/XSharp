# B308 · The factory press queues an address and restores Y before drawing

**Remove the extra 48-pixel draw offset on the ordinary Compressor path.**
The original adds 48 while checking visibility and lifetime, then restores
Y. The object writer later reads the restored coordinate through the
queued address. The five packaged frame bounds already match the native
pieces relative to this logical origin. Keep the original placement,
shaft, plate and visibility math separate from the drawing change.

There is a second issue. An eligible `$2A` under a descending press
moves its final position up **six** pixels, after the terrain correction.
This only affects some impacts. It cannot explain an idle displacement.

This extends [R161](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r161-factory-press-alignment-b308),
the [press controller](../native-code/x1/x1-actor-compressor.md)
and [B307 paired runs](b307-factory-chute.md). X1 USA 1.0, SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`. Address pairs give SNES bus and headerless ROM
offset. Positions and visit counts are decimal. Terrain spans and piece
bounds use **exclusive** right and bottom edges. The player collision
helper counts touching edges inclusively.

## Scene anchors

The level package retains all four type 3, ID `39`, parameter zero
placements at Y 263. Each starts with Y 246 and a centered plate at
Y 294. The collision column extends from Y 172 to 280 and has half-width
13. The plate covers Y 278 to 310 with half-width 30. The original
material lookup at `84:90A0` / `0210A0` locates each 32-pixel ceiling gap
inside material `3B` at Y 256. It also separates the two belt heights.
At Y 480 all four centers have material `33`.

| Row | Bus / offset | Anchor X | Ceiling gap X | X from gap center | Belt X | Belt Y | Code |
| ---: | --- | ---: | --- | ---: | --- | ---: | --- |
| 56 | `85:9076` / `029076` | 4576 | 4560–4592 | +0 | 4448–4640 | 432 | `38` |
| 58 | `85:9086` / `029086` | 4818 | 4800–4832 | +2 | 4672–4896 | 400 | `38` |
| 59 | `85:908E` / `02908E` | 4978 | 4960–4992 | +2 | 4928–5120 | 400 | `37` |
| 61 | `85:909E` / `02909E` | 5232 | 5216–5248 | +0 | 5184–5344 | 432 | `38` |

Rows 56 and 58 fit the left belt and the adjacent raised belt described
in R161. The reverse belt under row 59 and the far press at row 61
serve as controls. Keep the two-pixel source asymmetry of the inner
pair. The 26-pixel shaft fits both gaps. This is a geometry match
without a registration of the original screenshots.

## Submission and object assembly

For each placement take a controlled right-edge crossing and hold a
camera at (anchor X − 128, 256). The ordinary pass initializes at t0.
For one visit t1 move the player from 64 to 31 pixels left of the press,
at Y 386. Return to 64 pixels left on t2. No `$2A` is active in these
cycles. The 20 tremor visits end at t21 two pixels left of home. The
first downward movement is t22. Its final X is the original anchor.

The native writer at `80:D585` / `005585` consumes `$0E68` in queue 3.
The observed word read at `80:D6D9` / `0056D9` matches the retained
actor's logical Y. At rest the visible subset has 22
pieces and ends at Y 310. Recenter only the writer's camera Y after
queueing to expose all pieces of each pose. Their outer X bounds are
−32 to +32. Every placement produces the same five vertical bounds.

| Pose | Pieces | Top relative to Y | Native bottom | Projected host bottom |
| ---: | ---: | ---: | ---: | ---: |
| 0 | 36 | -104 | 64 | 112 |
| 1 | 28 | -103 | 64 | 112 |
| 2 | 28 | -102 | 64 | 112 |
| 3 | 28 | -100 | 64 | 112 |
| 4 | 28 | -104 | 64 | 112 |

A separate idle control moves only camera Y on the next visit of row
56. At 310 the shifted Y 294 is 16 pixels above the view. At 311
submission stops. The wider lifetime reaches 64 pixels above the
view. On release the inactive record retains the shifted integer Y,
and the source occupancy clears.

| Camera Y | Queued | Active | Source occupied | Stored Y |
| ---: | ---: | ---: | ---: | ---: |
| 310 | 1 | 1 | 1 | 246 |
| 311 | 0 | 1 | 1 | 246 |
| 358 | 0 | 1 | 1 | 246 |
| 359 | 0 | 0 | 0 | 294 |

## Floor and object support

Without another actor, every impact leaves the native bottom one pixel
above the belt. The first return movement follows 44 visits later.
The host projection holds the same logical Y and evaluates its default
draw formula at that Y. At row 56, for instance, the extra offset takes
the bottom from 431 to 479, just before the hot strip.

| Row | Impact t | Logical Y | Pieces at impact | Native bottom | Projected host bottom | Rise t | Wait again t | Wait Y |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 56 | 43 | 367 | 36 | 431 | 479 | 87 | 167 | 245 + 144/256 |
| 58 | 39 | 335 | 34 | 399 | 447 | 83 | 142 | 245 + 112/256 |
| 59 | 39 | 335 | 34 | 399 | 447 | 83 | 142 | 245 + 112/256 |
| 61 | 43 | 367 | 36 | 431 | 479 | 87 | 167 | 245 + 144/256 |

Now take the [B307](b307-factory-chute.md) shooter runs at the last
descending visit. Here t0 is the **chute birth**. Put a standing rider
25 pixels to the opposite side from the incoming child, 19 below
the press origin. Both branches have the same player and child. In
the control set only child `+$30` to one to exclude it from the
first-overlap scan. The moving press grants identical rider displacement
in both branches.

| Chute | t | Previous Y | Rider ΔY | Press Y eligible | Press Y excluded | Native bottom eligible | Native bottom excluded |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 55 | 235 | 360 | 9 | 361 | 367 | 425 | 431 |
| 57 | 198 | 327 | 8 | 329 | 335 | 393 | 399 |
| 60 | 188 | 327 | 8 | 329 | 335 | 393 | 399 |

## Solid surfaces

These single-visit probes branch from the row 56 idle pose. Player
descriptor `$86:A552`, 16 HP, initial actor contact zero. The column
runs first. At ΔX 19 both shapes set flags but at 20 only the plate
does. In the plate band, 36 is still a horizontal contact and 37
misses. Values below are relative to the logical origin before dispatch.

| ΔX,ΔY | Player `+$2C` | Player push X,Y |
| --- | ---: | --- |
| 25,18 | 0 | 0,0 |
| 25,19 | 4 | 0,0 |
| 25,25 | 4 | 0,-2 |
| 25,26 | 2 | 6,0 |
| 36,19 | 4 | 0,0 |
| 37,19 | 0 | 0,0 |
| 19,19 | 6 | 0,0 |
| 20,19 | 4 | 0,0 |
| 0,-87 | 4 | 0,0 |
| 0,-80 | 1 | -6,0 |
| 25,79 | 8 | 0,1 |

A second set starts at ΔX 25 and ΔY 19 for each listed solo visit.
At t43 the player receives the integrated nine-pixel step before terrain
reduces the final step to seven. The ascent has no such transfer.

| t | Player flags | Carry calls | Player ΔX,ΔY | Press ΔX,ΔY |
| ---: | ---: | ---: | --- | --- |
| 22 | 4 | 1 | 0,2 | 2,2 |
| 40 | 4 | 1 | 0,8 | 0,8 |
| 43 | 4 | 1 | 0,9 | 0,7 |
| 44 | 4 | 0 | 0,0 | 0,0 |
| 87 | 4 | 0 | 0,0 | 0,-2 |

## XSharp handoff at `8a7af9301`

- [Compressor](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.X1/Enemies/Functional/Compressor.cs#L47-L64) sets `CurrentAnimation.Offset`
  to (0,48) both at spawn and on think. [EnemyDefinition](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.Common/EnemyDefinition.cs#L196-L214)
  sends the frame origins to [SpriteSheet](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Graphics/SpriteSheet.cs#L103-L110).
  The [five frame bounds](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.X1/Assets/Enemies/Compressor.json) without that offset equal
  the native rectangles above.
- The [ordinary sprite path](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Sprite.cs#L2248-L2251) calls
  [Animation](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Graphics/Animation.cs#L325-L334). Its default
  [DrawOrigin](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Graphics/Animation.cs#L164) adds the offset to the
  [floored sprite position](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Entity.cs#L195). At pose zero
  `height − originY = 168 − 104 = 64`. Adding 48 again gives 112.
  The [integration test](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Tests/CompressorIntegrationTests.cs#L13-L46) currently asserts
  the extra offset twice. Replace those assertions with actual frame
  edges at idle and impact. Preserve the plate center offset of 48.
- [CompressorMotion](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.X1/Enemies/Functional/CompressorMotion.cs#L75-L91) assigns resolved terrain Y
  and starts holding. That block has no conditional six-pixel correction.
  The [pressure input](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Enemies.X1/Enemies/Functional/Compressor.cs#L61-L64) addresses the earlier
  wait condition. It cannot substitute for the separate overlap test at
  impact. Check the rider transfer against the integrated position
  before applying either correction.

## CPU checkpoints

D is the active regular slot for controller calls. DBR is `$86` there.
The object writer uses a separate index and data bank. All listed sites
are decoded directly from the private image.

| Bus / offset | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- |
| `83:E233` / `01E233` | 16/8 | `SBC #$0011` | Subtract 17 from placement Y with carry set. |
| `83:E1E0` / `01E1E0` | 16/8 | `ADC #$0030` | Add 48 only for the submission and retention gates. |
| `83:E1E7` / `01E1E7` | 8/8 | `JSL $8280B4` | The queue stores a slot pointer. |
| `83:E1EB` / `01E1EB` | 8/8 | `JSL $82806E` | Carry set retires the record. |
| `83:E1FD` / `01E1FD` | 16/8 | `SBC #$0030` | A retained record removes the temporary shift. |
| `83:E200` / `01E200` | 16/8 | `STA $08` | Restore logical Y before the object list writer runs. |
| `80:D6D9` / `0056D9` | 16/16 | `LDA $08,X` | DBR $8D, the low WRAM mirror. X is the queued slot. |
| `80:D6DB` / `0056DB` | 16/16 | `ADC $18` | Add signed slot +$19. All sampled press values are zero. |
| `80:D6DE` / `0056DE` | 16/16 | `SBC $1E50` | Subtract camera Y from the restored coordinate. |
| `83:E3EE` / `01E3EE` | 8/8 | `JSL $82D7D0` | Column contact, descriptor $86:D160. |
| `83:E3FF` / `01E3FF` | 8/8 | `JSL $82D7D0` | Plate contact, descriptor $86:D156. |
| `83:E353` / `01E353` | 8/8 | `JSL $82C70E` | During descent only the final shape can grant carry. |
| `83:E357` / `01E357` | 8/8 | `JSL $8491BE` | Resolve foreground terrain after moving the rider. |
| `83:E37B` / `01E37B` | 8/8 | `JSL $849B7E` | Z set skips the adjustment. The first eligible ID must be $2A. |
| `83:E38A` / `01E38A` | 16/8 | `SBC #$0006` | Subtract six from post-terrain logical Y. |

## Reproduce and verify

Run `python -B tools/parity/native_x1_factory_press.py --write --check-host`
with `XSHARP_TEST_ROM_X1` and the pinned revision available. Omit `--write`
to compare [generated output](../../../tools/parity/native_x1_factory_press.py).
Without historical Git objects omit `--check-host`. Run
`python -B -m unittest discover -s tools/parity -p test_x1_factory_press.py`
for the [regressions](../../../tools/parity/test_x1_factory_press.py).

The ROM trials use the original map, queue, actor and CPU object writer.
They measure geometry before pixel opacity, scanline limits, background
priority or video scaling. The historical comparison uses source and
frame metadata only. Validate the normal drawing path and any presentation
overrides on the running host. Player tests supply isolated starting
positions. No complete stage, X2 or X3 parity claim follows.
