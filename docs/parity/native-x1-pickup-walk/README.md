# B99 • X1 walking through an ordinary health refill

**Keep the X1 walk phase across a refill.** A two-HP and an eight-HP
pickup both preserve the active cell and the time still to spend in
that cell. This differs from the X3 result. Permanent tanks and entry
into the pause menu are outside this comparison.

The [CPU checks](../../../tools/parity/test_x1_pickup_walk.py) extend
the [item and floor tests](../../../tools/parity/test_x1_bank81_effects.py)
and the [isolated hold in the attract sequence](../../../tools/parity/test_x1_attract_edges.py).
Those controls already establish placement, pickup or hold behavior.
Here the walking action executes before the item on every visit, including
the last held visit. Run with the approved X1 image in `XSHARP_TEST_ROM_X1`.

```sh
python tools/parity/test_x1_pickup_walk.py
```

## Why the next cell survives

The accumulator and index registers are eight bits wide on entry to
[$82:E4CE](../native-code/x1/x1-sub-tanks.md). With HP below capacity,
$82:E52F takes the direct recovery path. The item sets seven consecutive
hold bytes at $1F13 through $1F19 and its own high status bit. The call
at $82:E561 saves action $04 twice, at $0C12 and $0C16. The single-byte
store at [$84:9F94](../native-code/x1/x1-shared-849f97.md) changes
$0BAA to $18 while $0BAB stays at $02.

[$80:D22C](../native-code/x1/x1-service-80d2c1.md) still dispatches
the player. Action $18 immediately returns at $81:8B43. With $1F16 set,
the restricted item sweep at $80:D25F reaches the same item. Every
fourth item visit adds one HP. On the next visit after the last HP
award, $82:E59B clears all seven holds. $84:9FB0 writes the saved $04
back to $0BAA, leaving $0BAB at $02. The second save is cleared.

On the first free player visit [$81:8405](../native-code/x1/x1-player-states.md)
reads the word at $81:840A. It reaches $81:8425 without entering
$81:840C or reinstalling the first cell. With floor contact and a held
direction, [$81:8468](../native-code/x1/x1-service-819536.md) updates
speed. The long call at $81:846B moves the player by 376/256 pixel.
With the optional parity gate clear, $81:847D reaches $81:9536 and
consumes one tick of the retained cell.

## Phase and input controls

A second set of probes starts at (512, 192), DBR $86, HP 14/22.
It supplies held left and floor contact and starts each recovery at
the already successful item action. The 26 ordinary and 28 firing
phases each run against both sizes. All 108 combinations preserve
position, script pointer, cell, time and shot timeout through the
last held visit. These are cell numbers and remaining ticks.

| Row | After moving visit 19 | At release | First free visit |
|---|---:|---:|---:|
| Ordinary | 10/1 | 10/1 | 11/3 |
| Firing | 19/1 | 19/1 | 20/3 |

The firing control starts the timer at 31 to keep a positive value
through a whole cycle. This models the branch, without asserting a
31-visit duration for a single shot. Another 28 cases time the shot
to reach zero on contact. The timer stays at zero until the first
free visit. Underflow then selects the ordinary script, restores
the previous duration at $81:9559 and spends one tick.

Reversing moves right by 376/256 pixel. Releasing direction or
running into a wall requests idle. The resume count is ten on release
and zero at a wall. Removing floor contact requests fall. In all
three stationary exits the old cell and its remaining time survive
the first free visit.

## Overlap, item sweep and timing

The coupled check starts a supported player at (166, 111), facing a
drop that settled through the real launch and landing routine. The floor
starts at Y 128. Input is held left and the support bit is supplied.
After player processing, $82:E4B9 calls the collision routine with
M=8, X=16 and X=$0BA8. $82:E4BD restores eight-bit indexes without
destroying carry. On the first accepted overlap, $82:E4C1 writes phase
six and branches directly to recovery on the same visit.

| Award and starting HP | Drop position | Shape | Contact | Last award | Release | Next move |
|---|---|---|---:|---:|---:|---:|
| 2 at 14/22, ordinary | (128, 123) | $D89B | 19 | +8 | +9 | +10 |
| 8 at 14/22, firing | (128, 121) | $D8A5 | 18 | +32 | +33 | +34 |
| 8 at 21/22, ordinary | (128, 121) | $D8A5 | 18 | +4 | +5 | +6 |

A plus sign counts item visits from successful contact. Each fourth
visit reaches the external call at $82:E58E. The probe observes that
entry and continues at the caller without a device response. At
capacity, the final award selects release even with an unspent budget.
The first free visit clears the drop slot in the ordinary sweep.

Each scheduled window starts at $80:D203. The player call stops before
$81:816B, then its independent suffix starts at $81:817F with the same
stack. No read of the omitted +$83 counter is allowed. The window
normally ends before $80:D267. On release it ends before the external
comparison at $84:9FBF. The next window uses WRAM as observed, with
reads of the now unknown checkpoint byte prohibited through its mirrors.
No external value, interrupt, presentation or elapsed time is inferred.

## Which XSharp state to compare

At `999a448e642383ac27becbd99b747a622864db12`,
`XSharp/Engine/Entities/Player.cs` lines 1359 and 1360 clear
`x1WalkGunFrame` and `x1WalkGunRemaining` on entry to walking
from another state. `PlayerX1GunPose.cs` lines 69 through 81 advance
the active pair. The X1 ordinary hold preserves the walking substate.
Forcing a reset on the first free visit would lose the phase in
25 of the 26 ordinary contact positions for either size. The one
exception occurs after a full cycle, when the first cell is already
loaded with its full duration.

Check award timing separately from walking phase. In
`XSharp/Engine/BaseEngine.cs` lines 6993 through 7001 and 7030
through 7038 the X1 path calls `Freeze(4)`. Lines 7092 through
7097 start at zero. Lines 1999 through 2006 check the prior count
before incrementing it, so each callback is due on the fifth
screen update. Nothing in the X1 callback requests a separate
release visit. This distinction affects the number of held visits
even when the resumed cell agrees.
