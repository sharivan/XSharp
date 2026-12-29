# X3 scenery admission and pause restoration

Static audit of the USA image identified by the [dispatch inventory](native-event-handlers-source.json).
The two open IDs in the [coverage matrix](type2-runtime-coverage.md#x3) have
**four native placements and no dedicated runtime markers**. Both have
additional resource metadata in the pause return path. Three shared IDs
account for eleven more placements. Stage numbers, coordinates, indices and
update counts are decimal. Addresses, selector values and transfer sizes are hex.

| ID | Stage and native indices | Trampoline → handler | Evidence in the package |
| --- | --- | --- | --- |
| 05 | 03, 34 and 124 | `80:F72E` → `03:C4CF` | `X3BeetleSky` controls the BG2 pages. The overlay belongs to 1E. |
| 09 | 02, 49 and 71 | `80:F73D` → `03:C5A5` | The three snow markers belong to 03. |
| 0E | 04, 70–73 and 84–87 | `80:F752` → `39:BB61` | Twelve push volumes and a shared current emitter. |
| 10 | 00, 94 | `80:F757` → `39:BC7B` | One persistent parallax plane. |
| 1E | 03, 42 and 56 | `80:F793` → `04:E1E5` | One persistent overlay with two camera regions. |

## Additional resource route

On return from pause `00:CB28` calls `00:CC88`. After the ordinary object and
tile queues, `00:CCDF` reads `1F60` and `00:CD13` reads `1F61`. The positive
selectors below call `00:B47A`. Each selector is already a **byte offset** into
`06:F3C3`. The record's first byte indexes `06:F732 + 5 × ID`. The following
words give the size and VRAM destination with the terminal flag in bit 15.

| Event | Writer | Field and value | Record | Graphics ID and source | Bytes | VRAM word |
| --- | --- | --- | --- | --- | --- | --- |
| 05 | `03:C540` | `1F61=68` | `06:F5D7` | `55` at `22:9E17` | 1000 | 5800 |
| 09 | `03:C678` | `1F60=3A` | `06:F553` | `44` at `21:BDC3` | 1000 | 0800 |
| 03 snow | `03:C270` | `1F60=3C` | `06:F559` | `51` at `22:9123` | 0800 | 0800 |
| 10 | `39:BD47` | `1F60=4C` | `06:F583` | `A3` at `28:BFF4` | 1000 | 07FC |
| 1E | `04:E29B` | `1F60=64` | `06:F5CB` | `86` at `27:E79E` | 1000 | 0800 |

Between the two reads, `00:CD08` uses `06:8943 + stage`. Stages 02 and 03
select `32` and `66`, uploading `0200` and `02E0` bytes at word zero.
The [pause contexts](../parity/pause-menus/x3-restore-contexts.csv) and
[Escape contexts](../parity/pause-menus/x3-exit-restore-contexts.csv) key
these stages by object and background selector, all with background zero.
They do not record either additional field. No specific duration for these
combinations follows from the existing samples.

## 05 Gravity Beetle

The markers at (2560,2944) and (6560,384) have parameters 00 and 01.
`03:C4DA` waits for player X ≥ 2560 before checking duplicates. A duplicate
branches to `03:C515`, skipping the clear of `1F61` at `03:C512`.
Initialization selects `1E99=0C` (Hold) and clears both BG2 coordinates.
The high bit of slot byte 00 is set during loading and cleared at `03:C55F`.
This matters when `1F2A` selects the restricted dispatcher at `00:DB7E`.

`03:C526` waits for `0040` to clear, saves `1F18` in slot byte 03 and
sets `1F18/1F19=13/01`. Calls to `00:B1DC` and `00:B5A5` are separated by
another wait for `0040`. The transfer record at `06:A10D` reads `7F:0000`.
Object record `08:8A57` references the same graphics ID 55 as the pause
record. [LoadX3StagedTiles](../../MegaEDXCore/MegaEDX/MMXCore.cs#L799)
already handles this pair. [DynamicTileTransferX3ReconstructsStagedGraphics](../../XSharp.Tests/NativeLevelAnimationTests.cs#L412)
checks the snapshot at byte offset `9000`. BG2SC `59` at `00:A1DE` places
the two screen pages at word `5800`.

Once `1F5D` bit 2 clears, `03:C56D` advances `1E9D` by camera X minus
previous camera X minus `09CC & 1` with 16-bit wrap. The packaged
[background follower](../../XSharp/Engine/Entities/Logical/BackgroundFollow.cs)
has `CheckpointModes=Half,Hold,Hold`. Hold keeps its last position. The
[sky controller](../../XSharp/Engine/Entities/Logical/X3BeetleSky.cs) takes over after
admission, models the transfer waits and selects both pages with the
alternating step. See the [stage 03 capture](../parity/cloud-reviews/x3-beetle-sky.md).
The external condition for state 04 cleanup remains open.

## 09 Blizzard Buffalo

The two entrances are (3200,1408) and (3968,1472). The [camera rectangles](x3-event-review.md#buffalo-camera-regions)
start at `06:E013`. Initialization samples `1FC0` bit 6 into the inverted
flag at slot byte 0B. With Triad Thunder, `03:C741` sets scroll to
(camera X − 3072, camera Y). Otherwise it uses (0,256).

`03:C668` and `03:C680` request selectors 1 and 2. The records at
`06:A0E1` and `06:A0EC` transfer `0200` bytes from `2C:82E0` to word zero
and `1000` bytes from `3E:E580` to word `0800`. The counter reaches 3
without requesting selector 3. BG3SC `0A` arranges two pages vertically
(256 × 512). All 2,048 map words use palette bank zero and low priority.
The lower page contains only tile zero, whose source is blank. This explains
the fixed offset without assuming the state machine stops when unarmed.

`03:C799` resets CGRAM entries 0–3 to `0000,39CE,318C,294A`. The 64-update
ramp at `03:C69A` leads to `C9/CA=02/7F` and `C1/C2=14/13`. After a
30-update hold the controller checks sustain. Exit holds 30 updates,
restores over 64 and sets a 60-update re-entry delay. The
[exporter](../../ROMExporter/MegaEDX/MMXCoreLoader.cs#L43) takes selector 3
for snow, expects palette bank 1 and places extra pages horizontally.
The [regeneration check](../../tools/levels/scenery_programs.py) expects a
single 256 × 256 snow plane in stage 02. A separate vertical plane,
weapon sample, admission, palette and transition state are still needed.
The foreground variant in directory 14 supplies only the layout.

## Shared routes

- **0E** uses `39:BB7E` for player X in [3008,4352) and the two motor
  flags in `1FE0`. The [hook](../../tools/levels/hooks/x3_current.py)
  binds six `trigger_push` volumes per half to the two motors and
  `env_current_particles` through `UpperCurrent` and `LowerCurrent`.
  The parameters cover the field independently of the eight admissions.
- **10** waits for X ≥ 6672 at `39:BCDF`. The [plane](../../XSharp/Engine/Entities/Logical/ParallaxPlane.cs)
  has `BackgroundSwitchFrame=132`, `StartDelay=140`, `BackgroundTileBank=2`
  and `BackgroundRisePixels=157`. The native first-slot and palette tests
  at `39:BDC7` still need automatic freeze and `RestoreBackground` signaling.
- **1E** checks two regions at `04:E366`. Selectors 2 and 3 populate BG3
  with BG3SC `09`. The [overlay](../../XSharp/Engine/Entities/Logical/ScrollingOverlay.cs)
  uses `ActivationBounds`, `AdditionalBounds`, `StartDelay=32` and
  `ScrollStep=-2`. Both this actor and the intro plane have
  `SpawnOnNear=false`, bypassing per-marker admission and retirement.

Run `python -B -m unittest discover -s tools/parity -p test_x3_open_event_audit.py`.
The optional ROM check uses `XSHARP_TEST_ROM_X3` or the local X3 image.
It reads metadata only. No decoded image comparison, DMA timing or traversal
is claimed.
