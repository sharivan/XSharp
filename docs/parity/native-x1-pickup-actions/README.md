# B99 • Adjacent actions and blinking in X1

The [walking comparison](../native-x1-pickup-walk/README.md) establishes
that ordinary recovery saves the action byte. What survives depends
on the substate already present. A pickup after the fifth pre-walk
visit is an important control. It saves $04 with substate zero, before
the first full-speed walk. The first free player visit then initializes
the script. A pickup during a full walk saves $04 with substate two and
continues the script.

## Successful-contact controls

The [action tests](../../../tools/parity/test_x1_pickup_actions.py)
exercise the two-HP and eight-HP item at each of seven points. Begin
with 14/22 HP. The item enters at $82:E4CE after the player action.
The test supplies the contact and direction bits used by the action.
It executes the held player, then the recovering item, on each of 9
or 33 visits. Both velocity words, both coordinates with fractions,
script pointer, cell, remaining ticks, shot timeout and the timers at
+$4E and +$52 stay fixed. The retained substate is still present
when $84:9FB0 restores the saved byte.

| Interrupted action | At contact | First free visit | Change in X, Y in 1/256 pixel |
|---|---|---|---:|
| Idle | $00/02, 0/77 | $00/02, 0/76 | 0, 0 |
| Fourth pre-walk visit | $02/02, 81/4 | $04/00, 81/4 | 0, 0 |
| Fifth pre-walk visit | $04/00, 81/4 | $04/02, 3/1 | −376, 0 |
| Rising jump | $06/02, 23/1 | $06/02, 24/4 | −376, −1107 |
| Fall | $08/02, 25/1 | $08/02, 26/4 | −376, +256 |
| Landing | $0A/02, 29/3 | $00/00, 29/3 | 0, 0 |
| Ground dash | $14/02, 55/1 | $14/02, 56/2 | −885, 0 |

Each pair in the table gives hexadecimal action/substate followed by
decimal cell/ticks. The [jump and fall](../native-code/x1/x1-airborne-movement.md)
use the jump request at $81:95E2 and the independent fall initializer
at $81:8542, respectively. The fall continues at $81:8552. The
[ground dash](../native-code/x1/x1-dash-command.md) spends the next
visit's movement before its countdown changes from 29 to 28.

## The walk pauses while the visibility bit keeps changing

The second CPU test places X at (166, 111) above the same controlled
floor as the walking tests. Start with 60 updates of protection
(+$6B), a nonzero +$30 and a separate countdown of 24 at +$56.
Only the initial support is supplied. On each visit the only supplied
input is raw held left, $0200 at $A7. The harness clears the work
list and enters at [$80:9A6A](../native-code/x1/x1-life-cycle.md).
The clock starts at 236 or 237 and wraps during the experiment.
The player and item run through the same boundaries as in
`test_x1_pickup_walk.py`.

* The small drop at X 128, Y 123 makes contact on visit 19, with 41
  protection updates left. The large drop at X 128, Y 121 makes
  contact on 18, with 42 left. Both start from 14/22 HP.
* [$82:E54A](../native-code/x1/x1-sub-tanks.md) forces the player's
  +$0E to one at contact, even if it was zero during the player pass.
* On every held visit [$81:8275](../native-code/x1/x1-player-states.md)
  still writes the low bit of the new clock. The branch at $81:827B
  skips the protection decrement during action $18. The separate
  countdown at +$56 reaches zero on visit 24 during either hold.
* The release visits at 28 and 51 still see the held player.
  Position and protection resume together on visits 29 and 52.

The notification calls are observed only at entry and return. Each
jump, landing or dash initialization has one such call. Each credited
HP has one. No external response, time or content is modeled. Both
tests stop before the external comparison at $84:9FBF. Independent
player entries disallow reads of the unknown checkpoint byte.

Run from the checkout with the approved X1 image in `XSHARP_TEST_ROM_X1`.

```sh
python tools/parity/test_x1_pickup_actions.py
```

## Managed comparison of the visibility flags

The [optional .NET control](../../../tools/parity/test_x1_pickup_blink_managed.py)
uses `999a448e642383ac27becbd99b747a622864db12` and the same
[build prerequisites](../native-field-controls/README.md).
With `XSHARP_TEST_CLOCK_BUILD` pointing at that build, run
`python tools/parity/test_x1_pickup_blink_managed.py`. The symbol
check includes `X1RecoilBlinkTests.cs` and `PlayerCheats.cs`.

The fixture starts a recoil and lets the normal exit install 60
protected visits. Set the starting logic clock, begin walking, then
supply left on every admitted player pre-think. The object receives
`OnCollecting` on the same moving visit as its CPU contact. This
checks the visibility latch independently of managed overlap.

At the reference revision, `PlayerCheats.OnBlink` uses the correct
global parity once the player is already protected. However,
`Sprite.OnPostThink` is where the blink callback normally runs.
`BaseEngine.OnFrame` returns during the freeze, preserving the last
`InvisibleOnNextFrame` value while the global clock keeps advancing.
With a starting clock of 236, the large refill keeps the hidden
indicator from visit 18 through 57. On the CPU the contact itself
writes one, and subsequent visits alternate with the clock.

| Diagnostic | Visibility differences in 190 visits |
|---|---:|
| Unchanged build | 52 |
| Four updates per HP and a separate release | 46 |
| Same timing, force visible on contact, refresh parity during the hold | 0 |

The timing control uses the same callback substitution as the walking
comparison. The last control calls the existing blink setter at the
retained blink age on held visits. It adds no player updates. The
test checks all 570 visits for motion, walk ticks, HP, protection,
blink age, clock and the visibility flag. This isolates two separate
timing effects without changing the engine. The test stops at the
logical flags and makes no claim about displayed output.
