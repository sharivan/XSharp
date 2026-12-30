# B166 · Morph Moth corridor camera requests

The first failing input to the camera policy is **(4864,4608)** in
scroll coordinates. The level's two horizontal edges both say **4864**
in world coordinates. These encode the same directed request. X2 USA
uses it at the first door's exit while the current checkpoint is still
3. XSharp ca446c28 throws in `NativeCameraBoundsControl.Request` on this
input. The controlled host run uses the packaged lock, both object-slot
settings and the horizontal edges of the volume. It does not replay the
private Windows session or identify its exact input or subpixel.

## Three locks

The [placements](../native-placements/x2.md#stage-01) select the
[lock directory](../native-camera-locks/x2.md). An integer coordinate
on the left or top edge qualifies. Right and bottom are excluded. The
point which admits an event to the camera band can lie inside this box.
The [isolated CPU tests](../../../tools/parity/test_x2_moth_corridor.py)
check the 16 combinations of both sides of each edge with fractions
255 for each lock. The writes at $02:EB8F use DB=$02, M16 and X16.
They set requests after the current camera pass. Values here are decimal.

| Stage 01 event | Marker and placement | Region X × Y | Commands in order | World edges L/R |
| --- | --- | --- | --- | --- |
| 133 | $1A (4224,1888) | [4208,4240) × [1856,1920) | $24 right 4608, $28 left 4096 | 4096 / 4864 |
| 154 | $18 (4992,1952) | [4976,5008) × [1920,1984) | $24 right 4608, $25 top 1792, $29 left 4864 | 4864 / 4864 |
| 156 | $1C (5104,1952) | [5104,5136) × [1952,1984) | $26 left 5120 | 5120 / retained |

The middle record at $29:DAA7 uses $82:EC57 → $82:F023. Its world
right edge includes 256 pixels of viewport. Native right $1E70
contains the furthest allowed scroll X. The remaining requested words
are $1E6E left, $1E78 top and $1E7E bottom. Effective limits reside at
$1E66, $1E68, $1E6A and $1E6C. The corridor top and bottom both stay
1792, equivalent to the world interval [1792,2016).

## Entry from checkpoint 3

The [CPU harness](../../../tools/parity/native_x2_moth_corridor.py)
starts the native checkpoint, gives 45 neutral visits and then makes
one controlled placement to isolate the first door. Place the player at
(4830,1967), camera at (4608,1792) with horizontal limits (4096,4608),
refill the event band and hold Right. Visit 0 is the first dispatch of
$00:9785 after this placement. No coordinates, slots or limits are
replaced thereafter. This omits the earlier journey from the checkpoint.
It uses the shared foreground, loader and presentation-queue assumptions
of the X2 stage harness. Visits carry no timing claim relative to VBlank.

| Visit | Player X | Scroll X | Requested X | Effective X | Observation |
| ---: | ---: | ---: | --- | --- | --- |
| 8 | 4838 | 4608 | 4096 / 4608 | 4096 / 4608 | Event 150 opens at (4856,1959) |
| 60 | 4838 | 4608 | 4864 / 4864 | 4610 / 4610 | Door writes both limits before camera |
| 177 | 4891 | 4864 | 4864 / 4864 | 4864 / 4864 | Scroll reaches room |
| 178 | 4891 | 4864 | 4864 / 4864 | 4864 / 4864 | Equality selects closing |
| 260 | 4891 | 4864 | 4864 / 4864 | 4864 / 4864 | $1F28 clears |
| 320 | 4975 | 4864 | 4864 / 4864 | 4864 / 4864 | Last visit outside |
| 321 | 4976 | 4864 | 4864 / 4608 | 4864 / 4864 | First $18 application, checkpoint 3 |
| 322 | 4978 | 4864 | 4864 / 4608 | 4864 / 4862 | First inverted effective pair |
| 332 | 4992 | 4864 | 4864 / 4608 | 4864 / 4862 | Still checkpoint 3 |
| 333 | 4994 | 4864 | 4864 / 4608 | 4864 / 4862 | Event 153 changes to checkpoint 4 |
| 343 | 5008 | 4864 | 4864 / 4608 | 4864 / 4862 | No further application |

The checkpoint marker at (4992,1936) tests X **strictly greater**
than 4992. $01:FCA0 changes $1FB4 before that visit's lock writes.
The 16-pixel offset between the volume edge and this threshold explains
how a player arriving from checkpoint 3 can encounter the failure before
reaching checkpoint 4.

## Restart in the corridor and next door

The independent checkpoint 4 start uses the actual spawn
(4992,1792), no placement adjustment, neutral through visit 44 and Right
from 45. Here 0 is the first $D2=4 update. The player descends through
Y=1912, 1920 and 1928 on visits 16, 17 and 18. Event 154 in $1D28
first writes on 17. On 18, $00:E1E4 takes **current scroll minus 2**,
so the effective maximum becomes 4862. On 19–168 $00:E095 clamps X to
4862 and $00:E0B9 immediately restores 4864. The maximum remains 4862
because the next transition uses scroll 4864 again. The trigger stops
writing after 58. The request persists.

* At 117, X=5094 starts the second door at (5112,1959). Its slot
  $1548 sets the hold. No camera lock runs while crossing its
  neighbor $1C at X=5104 on visit 191.
* At 169, $01:E0C3 and $01:E0C6 replace right and left by 5120.
  Both effective edges become 4866 on this visit. Scroll starts moving
  on 170. At 220 the right edge reaches 5120 while the left is 4991.
* At 285 both effective edges are 5120, with scroll 5119.
  Scroll reaches 5120 on 286. $01:E0EC observes equality and $01:E0FE
  selects closing on 287.

Although the visible scroll stays fixed in the corridor, normalizing the
effective pair immediately can change the player's edge. The CPU checks
the right side first when the candidate exceeds the maximum. With
candidate 4872 and player X=5114+177/256, the inverted effective pair
clips the player to **5110+177/256**. Substituting 4864 for the maximum
gives **5112+177/256**. Both end at scroll 4864. The second number also
matches XSharp's full-width control without an active policy. These
are synthetic edge checks. The real door takes control earlier.

## Host comparison

The [compiled test](../../../tools/parity/test_x2_moth_corridor_managed.py)
loads the level's camera objects and native events into the existing test
host. It exercises `CameraLockTrigger`, `BaseEngine.SetCameraConstraints`,
the X2 bounds observer, camera update and the door's destination and
completion calls. It isolates those steps from terrain movement, panel
animation, rendering and the rest of the game loop.

* With the observer active, (4992,1919), (4975,1967) and (5008,1967)
  do not enter. (4992,1920), (4976,1967) and (5007,1967) all reproduce
  the exception in both slot modes. The explicit edges are left, right
  and top. The published world box still spans X=4864..5120. The
  observer retains the directed [4864,4864] request separately.
  On camera update `ToLimits` subtracts 256 from the far edge and
  `Request` rejects (4864,4608) before installing it. Both numerical
  pairs remain (4864,4864) when caught.
* Without the observer, the fixed-room branch keeps a full viewport.
  Treating the visible box as the pending request would miss the failure.
  The wider $1A request passes. It replaces the prior scroll request
  (3328,4096) with (4096,4608) on the camera update. The next update
  installs that effective pair at the tested player position.
* An isolated $1C touch with the old room's right edge would also throw,
  on (5120,4864). In the actual CPU crossing it does not write. In the
  standard X2 host crossing control the contact callback runs with
  `DoorHoldsCameraTriggers` clear. The door has already installed a
  pending world box [5120,5376], so the recorded left-only request
  preserves the correct far edge. A synthetic trigger hold suppresses
  that callback. Both cases and an independent override of the stale
  $18 request end at scroll 5120 and world X=5120..5376.

A safe host contract needs to distinguish directed requests, ordered
scroll clipping and the full viewport used for published geometry.
Preserve the door's replacement of both horizontal limits. Review the
integer player edge separately when enforcing a minimum viewport width.

## Reproduce

Use `XSHARP_TEST_ROM_X2` for the pinned USA image and
`XSHARP_TEST_CA_BUILD` for the ca446c28 .NET 9 test directory with
portable symbols. An optional second control uses
`XSHARP_TEST_B2_BUILD` for b278f85d. Its private test projection excludes
`X3GravityWellLightTests.cs` after CS0103 in that unrelated file.
The compiled test checks source hashes in the debug documents for each
revision. Missing inputs skip their respective tests.

```sh
cd tools/parity
python -m unittest -v test_x2_moth_corridor test_x2_moth_corridor_managed
```
