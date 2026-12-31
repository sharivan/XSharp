# X2 fortress waits and wall sparks (B416 and B419)

These US ROM controls measure actor and player dispatches. They use
local ROM bytes and controlled receiver states. No input recording,
audio waveform or pixel identity is inferred from these checks.

## B416 — the camera reaches the tank

[The tank probe](../../../tools/parity/test_x2_serges_wait.py) runs the
hull setup with scroll X = 2687, advances support 3 via the actual
$00:CFF1 wrapper and admits the request at scroll X = 2688. $03:D25A
calls $08:DCDD after the player turn. It sets $0A46 to $80 and $0A7B
to $9E, leaving the incoming speed registers unchanged.

On X's next turn $08:A749 samples support. An airborne X selects
step 2 and image $1B, clears both speed words and does not move.
Subsequent turns apply gravity of 64/256 pixel per visit before
the support resolves contact. A previous landing during the door
transition has no bearing on this test. The current ground result
selects step 4 and image zero. The landing speed remains stored
without integration. Holding charge leaves +$57 unchanged.

| Entry Y in 1/256 px | Incoming vertical speed, down positive | First support | First idle | Settled Y in 1/256 px |
| ---: | ---: | ---: | ---: | ---: |
| 88110 | 1024 | 13 | 14 | 92590 |
| 80148 | -467 | 21 | 22 | 92564 |
| 80060 | 384 | 21 | 22 | 92476 |

The fast falls reach the support at integer Y = 365. $08:CC7F
corrects by at most two pixels per pass, to 363 then 361. A grounded
control enters idle immediately and retains the incoming horizontal
speed of 376/256. All four cases check each of the first 25 dispatches.

## B419 — the two corners in the Agile Flyer room

[The entry helper](../../../tools/parity/x2_agile_room.py) uses event
104 of stage 11, the room loader and the actor slots. The projectile
pass starts at $00:D1AA and enters $29:CCD6 for family $2A. This
includes the split parents, the allocation order and both branches.
[The contact probe](../../../tools/parity/test_x2_agile_flyer_contacts.py)
keeps X at a chosen position. Only the positive control sharing the
extending arm's footprint isolates the child after its allocation.

* The rising children start at x = 26 and 230, y = 43 relative to the
  camera. The first move has no prior submission. The second can hit.
* $29:CDC1 checks the wide removal window before movement. $29:CDEE
  calls $08:D752 after movement, before $00:D859. $08:D758 reads the
  preceding value of +$0E on the **attacker**. X's own +$0E was tested
  both clear and set. Both inputs gave the same damage boundaries.
* The narrow window uses integer X from -32 to 287 and Y from -16 to
  239. At move 17 the child moves from -13 to -16.5, tests contact
  one last time and loses admission. It continues to -65.5, schedules
  release on visit 32 and leaves the slot on visit 33.
* With X at x = 22 or 234 and descriptor $A153, y = -39 loses two
  HP on the inclusive last edge. At -40 and -48 X keeps all HP.
  The attack controls this limit independently of X’s display flag.
  The six horizontal routes have no split-child damage call. Platform
  contact and the satellite have independent dispatches.

## Reproduction

With the approved X2 image configured as `XSHARP_TEST_ROM_X2`, run
`python -B -m unittest test_x2_agile_flyer_contacts test_x2_serges_wait`
from `tools/parity`.
