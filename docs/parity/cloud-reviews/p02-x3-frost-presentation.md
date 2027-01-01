# P02. Ground requests and charged Frost Shield

The [carried shield pass](p02-x3-carried-task-admission.md) left the
ground arm exit as the first player image difference. In the US input,
$4A reaches the terminal marker at 1135. The next action is already
idle at 1136, but the image remains 85 with seven ticks. The idle script
starts at 1137 with image zero and all eighty ticks. A separate stored
shot control exercises the same transition from $4C, image 90. Both
controls check that the following idle tick advances normally.

During pre-walk, expiration of the firing timer binds the eight-tick
neutral row. It leaves the separate movement deadline alone. The
four synthetic controls move expiration across the four active
startup ticks. A stationary jump request keeps the outgoing firing
cell and remaining time until the first moving jump update.

## Two writes to the same timer

The player and attached arm share +$50. The player normally decrements
at $04:A5E0 or $04:A61B. The late arm increments at $01:BB7A or
$01:BBF1. A request that returns early misses only the first write.
The implementation retains the signed elapsed age relative to the
ordinary sixteen-tick duration. A negative age also keeps horizontal
dash recovery from rebinding the firing row every tick.

On child allocation $01:BC1B clears +$50. Replaying the original
tasks at 3166 and 4976 gives 26 and 34 before dispatch, both zero
afterward. At 4117 and 5385 the socket is missing. The late increment
has already happened. The timer retains 33 and 21 respectively.
The two resulting recovery intervals include a new walking row and
a separate landing. Their pose clocks advance even when the displayed
frame repeats.

## Verification

Run the two `X3ArmorPoseClockRetainsTheGroundArmMarkerUntilIdle`
cases, `X3PreWalkExpiryRestartsTheEightTickRowWithoutDelayingMovement`
and `X3StageTaskAdmissionTests`. The independent input pass checks
the early neutral and firing rows, both releases and both missed
sockets. The dash recovery test covers the second cell beginning
at 5378, previously reported as one tick instead of six. Use
`test_x3_frost_firing_clock` for the independent 65816 controls
and the comparison procedure from the carried shield note for the
whole timeline. A pose comparison cannot establish the entire
selector state, actor records or sprite ordering. In particular,
the airborne recoil exit can bind a neutral fall while the firing
timer still has time remaining. No movie or stage is certified.

### Independent firing clock checks

The unassisted input agrees at all 5,516 recorded states for movement,
health, camera, RNG, control family, pose and pose timer. The separate
managed probe inspects the firing timer before the player, after the
player and after the weapon. Set `XSHARP_TEST_X3_EARTH_MANAGED` to the
directory containing the built `XSharp.Tests.dll` and supply
`XSHARP_TEST_X3_FROST_INITIAL_WRAM`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_ROM_X3`. Run `test_x3_frost_firing_clock` from
`tools/parity`. All ten controls ran with the private fixtures.

The probe samples 5,503 visits. The timer exceeds 16 on 1,026 of them.
The last increment after losing an attachment, the two writes of zero
on release, and the pickup freezes have separate assertions. The
managed firing projection still returns 255 when shooting is off.
The captured timer is zero with an inactive selector at 3183–3214.
The timer and the selector also disagree at 3591–3592 on leaving
airborne recoil. The comparison against modified CPU writes remains a
separate negative control for all five exits.
