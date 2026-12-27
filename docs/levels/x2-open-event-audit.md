# X2 type 2 event audit

This audit covers five selectors and ten camera markers. The
[runtime matrix](type2-runtime-coverage.md#x2) now lists both BG2 scrolling
controllers as direct. The two constructors and the falling ice initializer
still need runtime routes. The
[dispatch inventory](native-event-handlers-source.json) and the local X2 USA
image (headerless SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`) agree
on the roots. IDs and addresses use hexadecimal.
Stage numbers, native event indices, pixel coordinates and counts use decimal.

| Stage | ID | Trampoline | Entry | Native indices and marker coordinates |
| --- | --- | --- | --- | --- |
| X2/00 | `05` | `80:F897` | `01:FAE6` | 20 (4560, 640), 34 (5472, 832) |
| X2/00 | `07` | `80:F8A1` | `04:DC11` | 38 (5552, 912), 45 (6352, 912) |
| X2/07 | `0E` | `80:F8C0` | `03:F615` | 32 (1536, 4784), 37 (1696, 5312) |
| X2/07 | `0F` | `80:F8C5` | `03:F6F5` | 97 (6112, 384) |
| X2/06 | `11` | `80:F8CB` | `04:DD70` | 4 (128, 640), 78 (2712, 880), 86 (3168, 880) |

All ten parameters are `00`. The [camera reader](native-spatial-triggers.md#x2-streamed-camera-locks-and-shared-controller-slots)
admits them through `00:DACB` into 16 shared slots. The ordinary pass at
`00:D05E` uses the table at `80:F838`. The marker controls admission.
Resident controllers read player X and Y from `09DD` and `09E0`.

## Overdrive Ostrich background

On the first update both handlers call `08:DE4A`. Another active slot with
the **same ID** causes retirement through `00:DB4B`, which clears the linked
event status when present. The two IDs can coexist. An admitted controller
starts with previous band `06`, selects a band immediately and remembers it.
A band change resets the action. Staying in a band lets the action finish
and then idle.

| ID | Position test in execution order | Action |
| --- | --- | --- |
| `0E` | Y < 1152 at `03:F630` | Retire through `00:DB5C`, leaving event status set |
| `0E` | Otherwise X < 1600 or X ≥ 5936 | Half-speed tracking, bands `00` and `04` |
| `0E` | Otherwise 1600 ≤ X < 5936 | Two rising pages, band `02` |
| `0F` | Y < 256 | Half-speed tracking, band `00` |
| `0F` | Y ≥ 256 | Two rising pages, band `02` |

The unsigned comparisons at `03:F6D5` and `03:F7A2` use two words at
`06:F176` and one at `06:F17A`, respectively. The data bank is `06`.
There is no position-based exit in `0F`.

- **Half-speed tracking.** `03:F653` and `03:F723` clear bit `02` of
  `00C1`, set mode `02` and show BG2 again after 20 countdown updates.
  Only `0E` clears the pending rise flag `1F3A` here, at `03:F66A`.
- **Two rising pages.** `03:F68C..F6D4` and `03:F759..F7A1` are identical.
  They hide BG2, request (0, 256) through `00:E019`, wait for `1F3A` to
  clear, request (256, 256) and wait again. They then show BG2 and call
  `00:E009` to hold the page. Each rise at `00:DFDB` first adds 256 to
  background Y and then subtracts 16 per update until the original Y returns.

The [exporter](../../ROMExporter/MegaEDX/MMXCoreLoader.cs) binds
[BackgroundTransition](../../XSharp/Engine/Entities/Logical/BackgroundTransition.cs)
and [BackgroundFollow](../../XSharp/Engine/Entities/Logical/BackgroundFollow.cs)
for Wire Sponge `0C` and Overdrive Ostrich `0E` and `0F`. In X2/07 the
three entrances target one `desert_background` receiver. Two markers
with the same target and band mode compete for one controller. Different
axes can coexist. The first two checkpoints use half-speed tracking.
The third starts with BG2 at the held second page. This initial mode is
inferred from the exported checkpoint coordinates. The
[overlay palette](../../ROMExporter/LevelWriter.Animations.cs)
comes from type 1 `32`. Native row 96 at the same position as row 97
is another independent type 1 event, `2F`.

## Opening stage and Crystal Snail

The [earlier review](x2-event-review.md) gives the child positions and
receiver details. The following order matters when sharing slots.

- **05** counts other `03` records, then on the next update allocates from
  twice the count up to selector `04`, stepping by two. A full pool
  leaves the request pending. The child at `01:F6BA` tests 4352 ≤ X < 5632
  before requesting type 0 `08` and optional type 1 `10`. Its repeat
  countdown is 120 updates.
- **07** requests one `06` when the initial count is zero. After initialization,
  `04:DB4B` runs the group action **before** `04:DBFA` checks 5376 ≤ X < 6400.
  The action attempts five type 0 `09` actors at (5552, 972), releases a
  partial group on failure and sets a 300-update countdown on success.
  Both constructors finish through `00:DB4B`. The four markers lack
  exported constructors. Numeric matches in the type 3 enemy roster
  cannot establish these type 0 actor routes.
- **11** rejects a duplicate through `00:DB4B`. On the next update
  `04:DD8C` clears 18 bytes at `7F:CD90` and copies 18 Y words from
  `06:F17C` to `7F:CDB0`. State `04` returns without repeating the writes.
  The [receiver](../parity/x2-spin-wheel/drillable-block-source.json) at
  `03:CB2C` indexes both arrays. The 26 type 3 `40` records use 18 distinct
  indices. The two palette entities at each marker belong to type 1 `33`.
  The shared initializer and [ice actor](../objects/implementation-progress.json)
  remain open.

## Reference checks

Run `python -B -m unittest discover -s tools/parity -p test_x2_open_event_audit.py`.
The [tests](../../tools/parity/test_x2_open_event_audit.py) check the recorded
roots and package rows. Operand checks use `XSHARP_TEST_ROM_X2` or
`XSharp/Assets/ROMs/BestGame.mmx` when available.

[Generation tests](../../tools/levels/test_x2_scenery_transition.py) verify
the placement order, axes and parameters. The [engine tests](../../XSharp.Tests/X2BackgroundTransitionTests.cs)
load the packaged entrances with bounded camera slots, check the page
position and visibility on updates 0 through 34, and interrupt a rise on
both axes. The muted LevelSmoke case `--x2-desert-background` starts at
each of the three checkpoints, admits a marker through the camera and
replays the final 25 updates from a mid-rise snapshot. It observes the
background controller. Pixel matching and whole-scene parity remain open.
