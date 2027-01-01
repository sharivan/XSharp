# X3 climb, suspended shots and capsule debris

The [first three interruptions](p04-x3-catfish-climb-orbit.md)
made a longer interval available for actor comparisons. Up to
display 236 the unassisted run still had 65 different velocity
pairs, 22 unmapped belt records and 492 active order inversions.

## Record reuse

* While the spark hangs at the mouth of the capsule, $04:F268
  preserves both velocity words. $04:F40F replaces them on release
  without moving the launch point. Seeding the words with +336
  and -752 leaves both values intact until the two aim passes,
  which write (-409,-307) and (-457,-228). The slot pool now keeps
  the final velocity on release. A suspended launch reads the
  retained words. A reflected spark has its own initialization.
* The arm core clears its lifecycle through $02:D933. Its speed
  remains in the slot when the next charged shot appears.
  $01:8FB2 initializes the anchored shot and $01:901F advances it.
  The horizontal write at $01:9054 leaves the vertical speed alone.
  The core and its children now use the same retention helper as
  the ordinary Buster, before ownership ends. The history page
  for the arm is unchanged.

## Belt and fragments

$07:A585 writes the owner of the belt and $02:F947 sets queue
six. The diagnostic joins the existing short record by selector
$27. It checks position, body slot, routine, command, pose, ticks,
queue and submission flag separately for all 22 observations.
The belt remains a logical controller. This check introduces no
second draw for the body.

$02:D9E5 writes queue six for all seven fragments of the capsule.
Changing the prior queue in each destination still leaves all
seven at six. Their submission keys now follow their physical
effect slots, including gaps between allocations.

## Playback checks

The three actor tests failed before the change. With the fix,
all six tests in `test_x3_climb_actor_slots` pass using the private
climb trace selected by `XSHARP_TEST_X3_CATFISH_CLIMB_TRACE`,
the local image, recording and scene captures. Displays 1–236
have 3,872 linked actors and all 65 retained velocity pairs
match. The 233 active sweeps contain 1,969 entries without a
duplicate. All 5,692 same-plane pairs agree.

The first movement difference remains at 237 in the 1,364-state
replay. The full saved lists have 5,643 equal pairs, 48 different
and 1,780 unavailable. Their first inversion is at 461, after
the paths have diverged. These totals do not certify later actor
behavior or final rendering.

The C# controls passed 702/702, including two independent
suspension tests with opposite speed signs, a fractional slot
and a second reservation after release. Separate complete
playbacks preserve the opening and neons metrics. Frost Shield
keeps 5,516 matching movement, task, camera and charge samples.
The local baseline predates the Earth Commander fragment order
change. Its 2,268 saved inversions remain unchanged.
