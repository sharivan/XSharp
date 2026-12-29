# B37 and B38 • X2 Slidame, the two moving banks and the jump window

Use the [three open shafts](../native-x2-slidame-ladder/README.md)
and their clocks, scroll, initial 16 HP and falling poses. Count
from the first owner visit at zero. These are packaged layout and
controller comparisons at `999a448e642383ac27becbd99b747a622864db12`.
They measure collision geometry and player actions. Art, the
display path and a full approach from a stage checkpoint remain
outside this test.

## Where each bank stops

| Stage, event | Rise ends | Fields released | First pressure at rest | Lethal pair at rest | First stop if alive | Both stop if alive | Owner parked if alive |
|---|---:|---:|---:|---:|---:|---:|---:|
| 00, 56 | 105 | 179 | 289 | 290 | 306 | 307 | 315 |
| 09, 55 | 154 | 228 | 259 | 339 | 355 | 356 | 364 |
| 09, 40 | 175 | 249 | 280 | 360 | 376 | 377 | 385 |

Leaving the controls neutral and taking the ladder are different
runs from the same state. In the first, X dies **before** the
moving fronts reach their endpoints. The second uses Right, then
Down, then neutral exactly as in the ladder comparison. X waits
below with all 16 HP as both banks finish. The head, both devices
and all six, eight or ten field positions are compared on each visit,
including each field's range bit for contact on the next visit.
The first return step is one visit after release.

The [field owner](../native-code/x2/x2-actor-slidame.md) releases
the devices 16 pixels left and 14 right of its anchor. They move
out two pixels on each of 33 visits, wait through release and
return by half a pixel 133 times. A segment starts on a 16-pixel
grid and receives its signed eight-pixel correction before the
first return step. The [field controller](../native-code/x2/x2-pool-f59a-03.md)
compares the integer coordinate at $01:D7D3. Each position retains
its fractional byte.

On return step 127 the second right record reaches marker X plus
8.5. The low side flag stops all later records on the right in
the same scan. The owner clears the one-sided flag. On step 128
the first right record moves again, then the second repeats its
test at zero speed. The second left record stops at marker X
minus 8 in events 56 and 55. In event 40 the third left record
stops at marker X plus 8. Both low flags now survive the owner
pass. The CPU test checks every executing slot and width for the
step ($01:D7A3, 8/8), equality branch ($01:D7D3, 16/16), flag
store ($01:D7E1, 8/16) and inhibited branch ($01:D76F, 8/16).

## Unequal openings in the same shaft

The test follows twelve local 16-pixel map columns on five rows.
It checks each row against its own release state and subsequent
map writes. At event 40, the counter-stage marker is (896, 2928).
After both sides stop, the original central cells still present
in each band are as follows.

| Y | Remaining X interval, inclusive | Map ID retained | Width in pixels |
|---:|---:|---:|---:|
| 2720 | 912–927 | 79 | 16 |
| 2816 | 896–927 | 79 | 32 |
| 2912 | 880–911 | 79 | 32 |
| 2944 | 880–911 | 70 | 32 |
| 2960 | 880–911 | 137 | 32 |

The upper row still has two central cells at visit 376. The
left field claims the next one on visit 377. The asymmetric
placement therefore produces a real step in the remaining map
columns. An unchanged cell can still be occupied by an active
field. The first row also lies above this fixture's viewport.
These numbers alone cannot identify a visible seam.

## Jump at the pinch

The counter-stage player starts 40 pixels left of the center.
The left front carries the integer X coordinate one pixel every
other visit, leaving the controller's horizontal speed at zero.
Pressing Jump on the first paired contact prepares the upward
speed of 1363/256 at $08:B9DD. The later field pass consumes the
paired contacts at $01:ADEF, leaving zero health. The next
scheduler visit selects action $0C. The speed word retains its
value but there is no displacement. The six holds and the
stationary fields are checked for the next 25 visits. Releasing
and pressing Jump again cannot recover this state. The same
pinch is lethal with neutral input or Jump plus either direction.

At the same zero-health write, XSharp's `HealthChangedEvent`
still sees the jump action and VY −1363/256. The setter in
`Sprite.cs` lines 380–392 then calls `Break`. With the normal
spawn flag, `Player.OnBreak` at lines 5063–5089 immediately
clears velocity, freezes the player and selects `DYING`. The
resulting positions and zero HP agree. The CPU retains the old
velocity word and waits for the next dispatch to change action.

The existing device-free player fixture uses `Probe.Prepare`
instead of `Sprite.OnSpawn`. For the death comparison the
harness calls `EnableDamage` once before the first visit to
supply the same `breakable` flag as `Sprite.cs` line 1017.
It selects the player-only branch of `BaseEngine.cs` line 2613
when the player freezes. The next three visits retain the
pinch position and all field coordinates. A negative control
on event 40 omits that flag. Zero HP then fails to enter
`DYING`, the attachments keep moving and X rises 1299/256
on visit 361. That outcome depends on the unarmed test player.
This control does not run the full death or retry sequence.

## Jump at first contact

On events 55 and 40, holding Left + Jump one visit after
unilateral contact prepares the same upward speed and leaves
health at 16. Player position and velocity agree through the
next 44 visits of input. The first displacement has VX −376/256
and a net displacement of 392/256 to the right. The field writes
the integer while preserving the fractional movement to the left.
The original action stays $06 through input 23. The managed
player uses `JUMP` through input 3 and `GOING_UP` on 4–23.
Both enter the wall slide on 24, hold Y on 25–32 and move down
512/256 on each of 33–44.

## Reproduction

The [CPU check](../../../tools/parity/test_x2_slidame_closure.py)
requires an approved X2 image in `XSHARP_TEST_ROM_X2`. It covers
2005 scheduler visits by reusing unchanged prefixes. The
[managed check](../../../tools/parity/test_x2_slidame_closure_managed.py)
requires the [matching Release build](../native-x2-slidame-ladder/README.md#reproduction)
in `XSHARP_TEST_CLOCK_BUILD` and both original stage packages
at this revision. It repeats 3425 visits in ten independent runs.
The wall slide needs an effect duration that the unloaded
fixture omits. The local in-memory sequence is non-colliding and
contains no image data. Nothing is drawn. The input and actor
tests do not depend on the effect's appearance.

```sh
python tools/parity/test_x2_slidame_closure.py --replay
python tools/parity/test_x2_slidame_closure_managed.py
```
