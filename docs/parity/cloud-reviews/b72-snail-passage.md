# B72 · Follow the player through the Crystal Snail gap

**A 73-pixel difference in vertical scroll is reproducible at the
reported passage.** At visit 298 the original camera is at Y=586.
The XSharp camera without the optional X2 bounds controller reaches
513. The first difference is eleven visits earlier. Applying the
same stage events with that controller active agrees on all 800
vertical positions in the two approach controls.

The field report has no input log. These are controlled entries into
the original level. The comparison isolates the camera using the
positions produced by the original player. The exact field run,
XSharp movement and final rendered pixels still need verification.

## A test for the engine checkout

At [999a448e](https://github.com/sharivan/XSharp/tree/999a448e642383ac27becbd99b747a622864db12)
the Level Sandbox reads `--native-camera-bounds` in
`XSharpDemo/Program.cs`. Follow `SandboxContent.CreateModules` to
`XSharp.Gameplay.X2/Module.cs`. With the option absent, the X2
controller named `camera-bounds` is omitted. With the option set,
`NativeCameraBoundsController` retains the current box when the
marker requests a change, advances the old request after follow,
then latches the new request. Check both launch configurations at
the shaft. The usual eight-pixel follow speed is still needed.
Changing just that speed would also affect motion outside the lock.

| Visit | X, Y of player | CPU scroll Y | Controller active | Controller absent |
|---:|---|---:|---:|---:|
| 286 | 4985,705 | 609 | 609 | 609 |
| 287 | 4985,703 | 607 | 607 | 601 |
| 288 | 4985,702 | 606 | 606 | 593 |
| 289 | 4985,701 | 604 | 604 | 585 |
| 298 | 4985,701 | 586 | 586 | 513 |
| 299 | 4985,701 | 584 | 584 | 512 |
| 304 | 4985,705 | 574 | 574 | 520 |
| 309 | 4985,715 | 587 | 587 | 560 |
| 322 | 4979,702 | 593 | 593 | 585 |
| 364 | 5030,687 | 512 | 512 | 512 |

The table follows the **later** wall jump. The first marker change
at 287 is shared. On 286 the center is still in rectangle $08.
Moving just two pixels up crosses Y=704 into $09. Camera follow,
its effective bounds and the next request now have different values.

## Controller-only route after placement

Use the [same X2 revision, ground and event setup](b72-snail-cliff.md)
with a single initial placement on the **left** ledge. Start X at
(4840,687), scroll at (4712,559), with effective and requested limits
(4624,4864,512,1280). There are no further writes to place objects,
move X, adjust the camera, force damage or open the door. The CP2
inventory and player initialization are shared. The left and top
limits are assumptions about the preceding route.

| Input | Visits, inclusive |
|---|---|
| Right | 7–39 and 155–668 |
| Left | 40–102 |
| B | 51–74, 152–176 and 271–294 |
| Final B, choose one | 313–336 or 296–319 |

Other buttons remain clear. Prefix visits 1–295 run once. The test
forks the resulting CPU state and keeps every peripheral input fixed
apart from the last jump. The two paths contain 1,336 observations
and require 1,041 dispatches after setup. A visit starts at $00:9785.
The [regenerable receipt](b72-snail-passage.json) includes separate
digests over positions, fractions, limits, important writes, events
and slot histories. These are independent of wall-clock speed.

### Block and camera events

* This window admits $51/03 in $0D98, linked to $7E:FC55. Crossing
  X=4880 starts the shake on 39. The wall jump returns X to safety
  while the block slides left. The projection requests start after
  the first impact on 87. The block reaches its stop on 137 and
  leaves the slot on 139. The floor change makes the path underneath
  passable. The [movement notes](../native-code/x2/x2-actor-51.md)
  cover the speed, carry and map changes.
* $1D18 holds lock $08 at the start. The scanner adds $09 to $1D28
  on 26 at scroll X=4736, in the 32-pixel column containing X=4992.
  It becomes active on 27. The lower $0D region enters $1D38 on 35,
  activates on 36 and retires on 261. It does not change the player
  bounds during these tests. Door $07/0A appears in $1518 on 249.
* The [two rectangles](../native-code/x2/x2-event-00.md) write the
  requested maximum top-left Y at $1E7E. They touch without overlap.
  At 287 $02:EB8F requests 512 **after** the camera update. At 288
  the current scroll is 606. The effective maximum becomes 604 and
  clamps the following visit. The 1280 destination on 304 briefly
  interrupts this process on the later route.

The relevant [clamp](../native-code/x2/x2-camera-scroll.md) runs with
D=$1E58, A16 and X8. These are SNES addresses. The entry at $00:E229
maps to file $006229 in the headerless image.

```asm
00:E229  LDA $26      ; requested maximum Y
00:E22B  CMP $14      ; compare with the effective maximum
00:E22D  BEQ $E26C    ; unchanged destination ends the pass
00:E22F  CMP $08      ; request minus the current scroll
00:E231  BPL $E23E    ; N clear selects release or equality
00:E233  LDA $08      ; contraction begins at the current scroll
00:E235  SEC          ; subtract the complete transition step
00:E236  SBC $0A      ; step is two in these windows
00:E238  CMP $26
00:E23A  BPL $E26A    ; N clear keeps the step result
00:E23C  BRA $E268    ; otherwise select the exact request
```

The downstream store at $00:E26A writes $14, meaning $1E6C.
The release branch also uses the lower focus target and integer
player motion. At 309 on the later route it can already restore
1280. On 308 the scroll was 584 and the effective maximum was 588.

### Consequences of wall-jump timing

| Observation | B on 313 | B on 296 |
|---|---|---|
| Requests after the first 512 | 1280 on 304, then 512 on 322 | Stays at 512 |
| HP | 16 throughout | 16 to 14 on 312 at (4979,661) |
| Camera Y reaches 512 | 364 | 335 |
| Door begins opening | 407 | 411 |
| Both requested X limits become 5120 | 459 | 463 |
| Scroll X reaches 5120 | 576 | 580 |
| Door starts closing | 577 | 581 |
| Door retires | 659 | 663 |
| Final player X | 5159 | 5152 |

The [earlier right ledge test](b72-snail-cliff.md) shows why a door
request differs from a streamed lock. In both full passages the
request precedes $00:DDDE. The opening visit changes the limits
while scroll X stays at 4864. Crossing begins at 4866 next time.
The checkpoint event $0B/03 waits in $1D38 with byte +1 still zero
from 473 or 477 until door retirement. That same visit advances
it to one and releases the two camera markers. Both paths have
maximum absolute camera steps of five pixels per axis.

## Managed comparison and controls

The fixture loads 24 lock regions from the unchanged stage package,
then uses the existing event spawner, triggers, camera and player
profile. Only the camera-related entity rows are included in the
fixture. The two metadata entries are hash checked. The comparison
supplies player coordinates including both fractions and the times
at which the CPU requested a horizontal crystal impact. It supplies
no per-visit camera coordinates or limit requests.

The 154-visit right ledge control and the first 400 visits of each
passage give 954 observations per configuration. Sixteen combinations
exercise bounds control, optional native placement metadata,
original object slots and the admission visit of `CrystalImpact`.
The managed interval ends before each door changes the X request.

| Route | Differing scroll Y without controller | Largest absolute error | Differing scroll Y with controller |
|---|---|---:|---:|
| Right ledge | 1–33 | 51 at 8 | 0 of 154 |
| Jump 313 | 287–313 and 322–363 | 73 at 298 | 0 of 400 |
| Jump 296 | 287–334 | 73 at 298 | 0 of 400 |

The number of contacts agrees on every visit. The presence of
`events/native.json` and the slot option do not change these Y
results. With the original slots enabled, the two long runs also
match the lock addresses and the retirement at 261. With the slots
disabled the lower region disappears one visit later. The isolated
right window assigns the two already visible regions in reverse
order relative to the CPU strip preload. Neither region overwrites
the other in these controls.

**Horizontal pulses are a separate timing question.** With the
impact clock advanced on the request visit, `ObserveForegroundScroll`
agrees on X throughout. Advancing it starting the following visit
instead changes 58 horizontal observations on each route. The
managed `EventScroll` omits the pulse in both controls on 28 visits
and `PreviousScroll` lacks it on the next 28. The entity supplying
the impact is created explicitly in this control. The [block and
actor dispatcher](b72-snail-impact.md) now isolate the first tick.
Ordinary dispatch changes 56 observations per window. Confirm the
shared event scan and final display timing in the live engine.

## Reproduction

Run at the XSharp root with `XSHARP_TEST_ROM_X2` pointing to the
private X2 USA image. The first test checks the native route. The
second also requires .NET 9 and `XSHARP_TEST_CLOCK_BUILD` pointing
to the matching 999a448e test output with the gameplay and enemy
assemblies. The comparison builds its control outside Git without
rebuilding the engine. It reads just the event and entity metadata
from `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`.

```sh
python -B tools/parity/native_x2_snail_passage.py > /tmp/b72-snail-passage.json
cmp /tmp/b72-snail-passage.json docs/parity/cloud-reviews/b72-snail-passage.json
python -B tools/parity/test_x2_snail_passage.py -v
python -B tools/parity/test_x2_snail_managed.py -v
```
