# B227. Centipede and Final Stage each complete three passes per red frame

The first moving light in stage 5 is a sprite. Its sweep alone
triggers **zero color readbacks** in both tested routes. The
red alarm adds three reads and three uploads on each of 124
rendered ticks. At 4× this represents **21 MiB per active tick**
of 32-bit pixel data in the two directions. The count comes from
the actual XSharp layer dispatch in `12d90e3ea87b48a14846a9298e24379a6834dbf2`.

## Six renders of the first corridor

This test follows [B62's isolated color check](b62-centipede-alarm.md)
and its [software pass measurements](b62-alarm-passes.md).
Here the level package, number of writers, eligible sprites and
number of passes are observed together. The host uses
`PackagedStage` with stored sprite frames, original slots, native
camera bounds and `SnesPassCapture` with a logical blend target.
The fixed-white capability is enabled as on the DX9 host.

For each route load stage 5, checkpoint zero in level test.
After 370 neutral updates, enable GodMode, set player (730,440)
and camera (602,272) and run 100 more neutral updates. Keep
the stage actors under ordinary control. Call `TickAndRender`
on T0–294 with Right held on T0–117 and Jump on T40–75.
Only the contact runs also hold Jump on T125–161. On this jump
X rises into the moving light
at T131. Without the second jump the light keeps moving and
all 295 ticks complete without a color pass.

| Route | Scale | Second jump | Active ticks | Reads | Uploads | Combined MiB |
|---|---:|---|---:|---:|---:|---:|
| Original | 1× | Yes | 124 | 372 | 372 | 162.75 |
| Original | 4× | No | 0 | 0 | 0 | 0 |
| Original | 4× | Yes | 124 | 372 | 372 | 2604 |
| X2Final | 1× | Yes | 124 | 372 | 372 | 162.75 |
| X2Final | 4× | No | 0 | 0 | 0 | 0 |
| X2Final | 4× | Yes | 124 | 372 | 372 | 2604 |

Each read and upload is checked for the entire target size,
256 × 224 or 1024 × 896. The physical target remains selected
for the alarm even with a 256 × 224 blend target present.
The test supplies zeroes and a single opaque probe word
`$FF182038` on readback. It reads that word back from the
uploaded texture after CPU color composition. All three calls
on every active tick produce the expected five-bit result for
the host's own red setting. The mock captures calls without a
GPU. The MiB figures are calculated as width × height × 4 × 2
per completed pair. They exclude staging, texture padding and
drawing. No estimate of Windows frame time follows.

## What each pass contains

* None of the 1,770 rendered ticks contains an
  `IX2SearchlightWindow` entity. That projection path is used by
  `SeaCanthllerSearchlight`. Here `BleckerSpotlight` is an
  `IX2SpotlightColor` writer. The presence of a moving light
  does not by itself identify the window path.
* `RenderStageColor` first finishes the combined lower maps.
  The middle pass covers one uninterrupted run of plane 0
  sprites. The last finishes the upper foreground. The trace
  identifies sprite submissions by palette reference between
  the latest render-target switch and the readback. The first
  and last passes have no sprite submissions.
* In the middle pass the block uses OBJ palette 7 on all 124
  active ticks. It is alone on 64 of them.
  On the other 60, the light with
  palette 6 follows in the same pass. The eligible sprite list is unchanged
  between the two stage variants. The alternating visibility
  changes the number of sprite submissions without opening
  another pass.
* `SnesWindowColorFrame.FixedWhiteAddition` requires math
  enable `$37` and equal components. The alarm's `$13` and
  red-only settings take the general path in `FinishSnesPass`.
  `DX9Engine.ReadSnesColorPixels` lines 57–70 call
  `GetRenderTargetData` for that path. This last link is a
  source check. The capture measures the calls up to the
  readback and the subsequent uploads using memory textures.

## Moving-source CPU control

The [actor listing](../native-code/x2/x2-actor-blecker-spotlight.md)
and [visibility lists](../native-code/x2/x2-service-00d834.md)
cover the full routines. This replay supplies each measured
integer player and camera position to the X2 USA CPU harness
on the original stage 5 foreground. It exercises just the
moving actor, its dependencies and the fixed-color stores.
It does not simulate a second player or replay movie input.

Start type 3 ID `$55` route 0 from `$29:E5F1`, ROM `$14E5F1`,
at (825,376). Use D = `$0DD8`, DBR = `$06`, 8-bit accumulator
and index registers. Supply 32 preliminary visits with the
T0 coordinates to align the measured sweep. Use `T + 1`
modulo 256 for `$09CC` to align the observed draw parity.
Clear the list count and presentation bit before each visit.
The resulting X and Y and selector 8 submission match the
host on all 295 ticks with the jump and all 295 without it.

The player descriptor at `$06:A153` (ROM `$032153`) has offsets
(0,−1) and radii (6,14). The light at `$06:D88F` (ROM
`$03588F`) has zero offsets and radii (16,16). At T130 the
player's top is 393 and the light ends at 392. At T131 X is
at (837,404), camera (709,280), and the light at (819,376).
The CPU passes the overlap and foreground tests on that visit.
It freezes the remaining sweep count at 49 until T261.

| T | Player Y | Light X | OBJ | Phase / sweep count | Raw `$CB` | CPU red | XSharp red | Reads |
|---:|---:|---:|---:|---|---:|---:|---:|---:|
| 130 | 408 | 818 | 1 | 2 / 49 | 0 | 0 | — | 0 |
| 131 | 404 | 819 | 0 | 4 / 49 | 0 | 0 | 0 | 0 |
| 132 | 401 | 819 | 1 | 4 / 49 | 0 | 0 | 0 | 0 |
| 133 | 398 | 819 | 0 | 4 / 49 | 1 | 1 | 1 | 3 |
| 149 | 378 | 819 | 0 | 4 / 49 | 17 | 17 | 17 | 3 |
| 150 | 379 | 819 | 1 | 4 / 49 | 14 | 14 | 18 | 3 |
| 163 | 411 | 819 | 0 | 4 / 49 | 1 | 1 | 31 | 3 |
| 164 | 415 | 819 | 1 | 4 / 49 | 0 | 0 | 0 | 0 |
| 181 | 431 | 819 | 0 | 4 / 49 | 49 | 17 | 17 | 3 |
| 213 | 431 | 819 | 0 | 4 / 49 | 81 | 17 | 17 | 3 |
| 245 | 431 | 819 | 0 | 4 / 49 | 113 | 17 | 17 | 3 |
| 259 | 431 | 819 | 0 | 4 / 49 | 1 | 1 | 31 | 3 |
| 260 | 431 | 819 | 1 | 2 / 49 | 0 | 0 | 0 | 0 |
| 261 | 431 | 820 | 0 | 2 / 48 | 0 | 0 | — | 0 |

A dash means no host write. The shared native alarm clears on
T260. The harness leaves `$CA` at `$13` with red zero. During
recovery the first difference is T150, on the nineteenth visit
after detection. The host and CPU reds differ on 56
ticks. The active versus inactive decision agrees throughout.
The other eligible sprites in this test never divide the single
OBJ run. More complex rooms can split it.

| SNES | Headerless ROM | M/X | Instruction | Role |
|---|---|---|---|---|
| `29:99C3` | `1499C3` | 8/16 | `JSL $08D865` | Test the player receiver with X = $09D8. Carry clear misses. |
| `29:99E5` | `1499E5` | 8/8 | `JSL $08CB5C` | Query the player tile. An exact $0F rejects. |
| `29:99FF` | `1499FF` | 8/8 | `INC $1F57` | Start the shared alarm before returning to presentation. |
| `29:9A84` | `149A84` | 8/8 | `BNE $29:9A8E` | A masked value other than one bypasses the full timer reload. |
| `29:9A96` | `149A96` | 8/8 | `STA $CB` | Store the whole channel byte. Later port writes select its red component. |
| `29:9AB5` | `149AB5` | 8/8 | `JSL $00D859` | Offer the recovering light on odd sums of clock and route. |
| `00:D88C` | `00588C` | 8/8 | `JMP ($D88F,X)` | Selector 8 leads to $00:D904 and appends D to $0840 with count $ED. |

## Reproduction and next measurement

Set `XSHARP_TEST_X2_SHAFT_BUILD` to the pinned build's
`XSharp.Tests/bin/Release/net9.0` directory in its source tree
and `XSHARP_TEST_ROM_X2` to the private USA image. The probe
checks 14 linked or compiled sources against the portable symbols
and verifies the [stage package](b275-sigma-descent.md).
From `tools/parity` run `python -B -m unittest test_x2_alarm_render`
or regenerate with `python -B managed_x2_alarm_render.py --write`.

For the reported slowdown compare the second jump with its
control at the same camera. Time the three DX9 reads separately
from the managed transfers, color operation, draw calls and
present. The moving-only interval still needs Windows profiling
if it is slow with zero readbacks. Preserve the alternating
light and block order and check the color discrepancy separately.
