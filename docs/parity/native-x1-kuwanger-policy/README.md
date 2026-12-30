# B72 • The 14 Kuwanger package regions

The [CPU tests](../native-x1-kuwanger-locks/README.md) establish the
14 records in X1 USA 1.0 and the command stores at $81:F708.
The [package test](../../../tools/parity/test_x1_kuwanger_regions_managed.py)
checks the same 14 regions loaded together from stage 07. It uses
neither the Rev 1 movie nor its historical positions.

The test keeps all 14 native markers and the corresponding camera
entities. `LevelEntityLoader.Prepare` runs on those two metadata
lists in the empty level fixture. The test world uses the
[stage dimensions](../native-layouts/x1.md) of 8 by 24 scenes.
The trigger and player occupy a world with this extent. Only the
current trigger receives the player pass. The test bypasses the
column scan and admits each trigger exactly once for its comparison.

| Observation | Original object slots enabled | Ordinary loader |
|---|---|---|
| Origin after loading | Placement marker | Upper left edge of rectangle |
| `X1RegionIndex` | Correct on 14 | Absent on 14 |
| Admission after loading | Placed | Spawning |
| Marker and eight subpixel contact cases per region | 126 of 126 | 126 of 126 |
| Active or first failed scroll axis | 112 of 112 | 112 of 112 |
| Retirement requested just inside | 0 of 14 | 0 of 14 |
| Retirement requested just outside | 14 of 14 | 0 of 14 |

The contact comparison starts each pass from the full stage limits.
It checks both the apply count and the four resulting camera origin
limits. The 31-pixel strips keep their width. Each region rejects
the first coordinate outside its half-open range.

The lifetime comparison separates two decisions in
`XSharp/Engine/Entities/Triggers/CameraLockTrigger.cs`.

* `OutsideCameraScroll` tests both axes against the hitbox. Both
  loaders reproduce the same four admission edges and four release
  edges for each region. These direct calls include signed scroll
  inputs near the world origin.
* `TryRetireForCamera` checks the event identity first. With the
  view aligned to the rectangle's left edge, move from bottom + 64
  to bottom + 65. For the lowest region, index 0, use top − 319
  then top − 320 to stay within the world. On the second call
  the indexed trigger reports retirement, sets `KilledOnOffscreen`
  and is marked for removal. It remains alive until cleanup. The
  unindexed trigger sets neither flag in this callback. Both see
  exactly the requested view.

The [entry comparison](../native-x1-kuwanger-entry/README.md)
shows the separate effect of the index on follow timing. These
boundary tests omit allocation and cleanup, camera motion, normal
proximity updates and interactions between competing entities.
They cannot by themselves establish when an unindexed trigger
leaves a full stage.

## Reproduction

Use the [local build procedure](../native-field-controls/README.md)
for `999a448e642383ac27becbd99b747a622864db12`.
Set `XSHARP_TEST_ROM_X1` to the approved X1 USA 1.0 image and
`XSHARP_TEST_CLOCK_BUILD` to the local test output directory.

```sh
python tools/parity/test_x1_kuwanger_locks.py
python tools/parity/test_x1_kuwanger_regions_managed.py
```

For `ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7`, select its output
directory and append `--dec29` to the second command. Both builds
passed all 560 rows. The isolated second test project used a global
alias for `XSharp.Engine.Graphics.PrecacheAction` to satisfy missing
imports in three tests. The checked source files were unchanged.
