# X3 Tunnel Rhino rolling rocks

## Identity and states

USA event $33 calls $02:E28B. The X3/07 file already places all four
rocks. Registration converts the placement data to a release direction
or a vertical drop. Unrecognized settings stay inactive. The carried
form $82 remains owned by GansekiCarrier. The [hanging rocks](X3-HangingRock.md)
are a separate event.

| Center | Release | Regression observation |
| --- | --- | --- |
| 3480, 1160 | Right | Rolls toward the ledge, loses horizontal speed, falls. |
| 3480, 1320 | Drop | Contacts material $3F, flashes and expires. |
| 3752, 1128 | Drop | Lands on a slope and starts rolling left. |
| 4056, 1000 | Left | Crosses the opposite slope and falls from its edge. |

The foreground initially contains the nine map IDs $0D through $15.
The actor has priority $0C and is present for contact with invisible
art. $02:E30D submits before state dispatch. $02:E6C8 tests an absolute
integer displacement of 592 or more on either axis from the saved
placement. The original receiver and body attributes are at $06:E388.
The contact and terrain half extents at $06:C540 are 23 with no inset.
The body deals 4 damage and has 32 HP.

## Warning and release

- $02:E4D4 calls $02:E624. $02:DA99 and $02:DAB8 each add 112 to
  the corresponding signed player delta and compare to 224 unsigned.
  Either axis in [-112,112) arms a 24-update warning. Leaving the
  range does not cancel the countdown.
- $02:E4E2 checks the counter before decrementing. At 24, 20, 16,
  12, 8 and 4 it draws two independent indices into $06:C54A.
  $02:E572 requests stationary smoke. $02:E72F requests a small chip
  at the second offset with selector $06:C58A[index].
- The effect $14 pointer at $00:F54F leads through $00:F613 to
  $01:F7AB. It takes two random velocities from $06:DAE6 and $06:DAF6,
  applies gravity 48/256, tests the low bit of $09CC for submission,
  and releases after a 48-count lifetime. An exhausted pool still
  consumes the two warning offset draws.
- $02:E63A applies patch zero at (X-16,Y-16). $05:ECAA repeats the
  vertical strip at $05:ED49 across three columns. The resulting
  rows are $2C, $2D and $2D. At this point priority changes to 6 and
  receiver $0D ($06:E667) switches to $02 ($06:E55D). The first
  movement and sprite submission follow on the next update.

## Motion and retirement

- $02:E65E starts the two rolls at signed speeds -16 and +16 with
  acceleration -5 and +5 in 8.8 units. $02:D7C2 subtracts the signed
  acceleration byte. Horizontal movement is capped at 640/256.
  The drop starts with gravity 32/256.
- $02:E408 checks a wall before checking the floor. $02:E3D7
  complements both horizontal speed and nonzero drag, swaps the
  rotation script and requests horizontal shake and smoke. Losing
  support clears horizontal speed and starts the ledge fall at 128/256.
  $02:E367 prioritizes the floor and limits subsequent free fall to
  4 pixels per update. The initial vertical drop has a separate path.
- $02:E482 handles the initial drop. On ordinary terrain $02:E5D2
  tests material 5..8 at (-11,26), then 9..12 at (17,26), and finally
  uses the 32-sector direction to the player. Landings request vertical
  shake and eight randomized fragments.
- The carried form and contacts with material $3F at (0,26) take the
  expiration path. $02:E514 submits at periods 2, 4, then 8 as the
  counter passes 32 and 16. Counts 64 and 32 request a burst each.
  $02:E6F4 uses the four selectors at $06:A76B twice. A weapon defeat
  requests a single burst on the following dispatch and skips drops.

## Validation and open work

X3RollingRockTests exercises the distance boundaries, activation by
either axis, resistance transition, defeat, opposite spin orders,
wall response, landing direction and lifetime range. The carried-rock
test checks both bursts. The muted --rolling-rocks smoke traverses the
camera admission strips on X3/07, checks all nine cells at each location,
the warnings, first 24 motion steps, selected poses and representative
ledge, slope, spike and retirement states. It runs with both allocation
modes. In the original-slot scenario the third rock inherits fractions
12/256 and 96/256 from an earlier occupant.

Selectors 02 and 05 in $3F:A240 advance through eight images in
opposite orders at 12 ticks each. The real sheet only has the verified
first pose. RockFrame tracks the source selector and the renderer uses
the available single frame. The animation test supplies eight test frame
slots. Exact rolling visuals, object slot reuse outside this route and
whole-scene comparison against an original movie remain open.
