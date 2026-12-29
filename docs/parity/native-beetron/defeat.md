# B60 · X2 Beetron destruction

The [CPU tests](../../../tools/parity/test_x2_beetron_defeat.py) use the
[wall fixture](README.md) and [weapon controls](contact.md). They keep
the original 48 HP and apply one published normal buster record at the
body origin on consecutive actor visits. This schedule chooses the exact
fatal visit. It does not measure the player's firing rate.

## First difference to check

The [fatal branch](../native-code/x2/x2-shared-07d558.md) at `$07:D1EE`
selects a timed fall. Killing the body while it spins leaves both links
active until the next enemy visit. That visit releases the jet and loads
180. The first actual falling step comes one visit later. The drill remains
until the 180th step, which releases it **before** searching for fragments.

In XSharp `999a448e642383ac27becbd99b747a622864db12` the specialized
`Beetron.ContactWait.cs:91–96` death hook in
`XSharp.Enemies.X2/Enemies/Functional` releases both links.
`Beetron.cs:132–138,166–175,238–255` starts the timed fall on charge
expiry and rolls the pickup at the end. A damage kill needs the separate
state transition and surviving-link checks below. This is a source
comparison, without a live host replay.

## A one-visit change can keep the wall closed

Count the entrance alignment as zero. This corresponds to visit 98 of
the [B57 approach](README.md). The normal shot removes three HP. Its
sixteenth hit returns `$FF` at `$07:D1DA`, with N set and Z clear.
The action has already run when this result is tested.

| Last shot | What already ran on that visit | Wall | Startup effects at wall | Final seven | Last body origin |
| --- | --- | --- | ---: | --- | --- |
| 55 | Clear sweep at 768/256 | Closed | 0 | Yes | (357,2866) |
| 56 | Impact at 792/256, both links released | Closed | 0 | No | (357,2866) |
| 57 | All six map writes and wall searches | Open | 24 | Yes | (581,2786) |
| Stop after 15 shots on 55 | 3 HP remain, ordinary impact on 56 | Open | 24 on 57 | No timed fall | (331,2747) |

On 56 the fatal path sees action six. It clears the pending action before
`$07:D47B` can run, and keeps `+$3B` zero. On 57 it sees action four
after the edit, sets `+$3B` to one and enters the fall. Existing map and
effect writes survive. A direct camera rejection instead clears the body
through `$00:DB4B` on the following visit and emits no burst.

The two special-wall kills have null drill and jet pointers. The
selector write at `$07:D1FA` on 57 uses X zero and reaches low WRAM
`$000B`. During descent the unguarded `$07:D5B3` path uses X zero
for the odd/even writes at `$0003` in both cases. These are scratch
accesses. They create no additional child in the probe.

## What makes the longer sequence

For the isolated spin kill, the controlled hits run on 2 through 17.
Visit 18 initializes the fall at (280,2747) without moving. Gravity
starts on 19. Requests and effect attempts use the low byte of the
global logic counter, so their phase can change relative to death.

| Condition during the 180 moving visits | Observed action |
| --- | --- |
| Every 16th global tick | Advance random state once and request command $23 or $26 before the slot search. |
| Every 8th global tick | Draw two more values. Try ID $02, parameter 5, at X offsets -8 to +20 in steps of four and Y offsets -2, +2, +6 or +10. |
| First 179 visits | Clear the drill's display gate on even ticks and set it on odd ticks if linked. |
| Last visit | Release links. If the burst latch is set, search seven times. Roll the row-zero pickup separately and clear through $00:DB5C. |

The spin control has 22 effect attempts on global ticks 24 through
192 and 11 command requests on 32 through 192. Its body ends at
(280,2818) on 198. The timer keeps running after a terrain correction.
A full pool still consumes the corresponding random draws. On a final
step with every other slot occupied, releasing the drill permits just
the first fragment, parameter `$C4`.

An independent **timeout** control uses event 45, a starting height of
1440 between the two high walls, and the original foreground. The
camera follows 88 pixels behind pre-step X through the charge.
Visits 24–142 move. Tick 143 expires without motion at
(2087 + 208/256,1440), retaining horizontal speed 1024/256 and 48 HP.
Tick 144 initializes the fall. On 324 the last seven attempts start at
(2597,1700). All three strips remain intact. The controlled camera and
starting line establish the response to a missed charge. Ordinary
playback on this line has not been measured.

## Fragment motion is independent of explosion duration

The [ordinary edit](../native-code/x2/x2-shared-07d47b.md) first creates
seven ID `$2B` records with offsets relative to the body.

| Parameter | X offset | Y offset |
| --- | ---: | ---: |
| $C4 | -18 | +5 |
| $C5 | +9 | -7 |
| $C6 | 0 | +8 |
| $C7 | +42 | 0 |
| $C8 | +48 | 0 |
| $CB | -8 | -24 |
| $CA | -16 | -8 |

The next sixteen use `$CC` and column coordinates. The last search is
for an [ID $02 explosion](../native-code/x2/x2-pool-f653-02.md).
With seed `$0D37` and the whole pool available, ID `$02` remains
active through age 21 and clears on 22. The 23 fragments stay active
through individual ages 52–83. Their age-zero visit sets velocity and
gravity but does not move. At age one, even-numbered slots can submit.
At age two the other slots can submit. Both sets move every surviving
visit. No visibility or audible playback is inferred from a request.

For age *n* in 1/256-pixel units, X is the initial position plus
*n* × initial X speed. Y is the initial position minus *n* × initial
native upward speed plus 24 × *n* × (*n* + 1). The first two entrance
fragments have speed pairs (384,1280) and (-512,512). The test checks
the formula for all 23 until each pre-step camera rejection.
A single explosion request at the actor does not account for those
lifetimes, their independent motion or pressure on later allocations.
