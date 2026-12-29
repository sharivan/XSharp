# First fortress encounter on X1

## Scripted actor and companion

[Stage 09 actor $66](native-code/x1/x1-actor-66.md) has one ordinary
placement, event 45. It enters with parameter six. Dynamic requests from
the armor and the earlier stage effect have different parameters. The
ordinary actor starts at (2176,1280) and preserves the fractions of its
record. Its scripted movement to X = 2688 goes through the mirrored wall
check in the same visit. In the packaged room that resolves to X = 2683.

Reaching X = 2304 selects the running phase. The following dispatch
starts two independent countdowns. The hold releases after 180 visits
even though the command stream continues until visit 289. Returning to
the left does not cancel either countdown. A nonzero progress value
bypasses the ordinary sequence.

The companion waits for the window's two closing states and a separate
signal before jumping. Crossing the vertical threshold selects the next
phase from the previous integer position. Movement still runs on the
visit that opens dialogue. The subsequent flash issues 255 scatter
requests, including one on the last countdown visit. The next 192 visits
include 175 movement updates. The transfer wait and brightness decay use
their own clocks. The terrain check runs after the phase, including
during the transfer wait.

Encounter progress two overrides the spawn parameter. At the Arm Parts
handoff, the message and the award use two distinct equipment reads.
Changing ownership during the 60-visit delay can change the award without
changing the message that was selected.

## Armor controller

The $67 admission distinguishes progress zero, one, two and three.
At two the requests go to the companion and challenger. At three the
actor retires. The ordinary actor waits for the displayed left edge
to meet the effective limit before checking the window on a later visit.
The armor shares movement with the Intro. Its decision uses distance
thresholds 32 and 160 and compares the low seven health bits against
seven. The far branch can draw twice. The retreat completes its final
grounded step before the shot and checks readiness on the next visit.

### Capture gates in both rooms

The readiness check at $83:D755 or $83:EEC3 belongs to the exit that
the current action takes. Looking only at the new action number let
capture interrupt the punch wait, combo startup and the retreat shot.
It also missed a decision that had just selected a jump.

* A decision reaches the check after all random draws.
* Walking checks distance again after moving. At 31 pixels or less it
  selects an attack immediately, bypassing capture. Crossing from
  160 or more to the middle band preserves the walk substep. The next
  decision skips both facing and animation setup.
* Dash entries $0C and $0E in the Intro use the same handler. Selecting
  an attack at close range returns before displacement or capture.
  A moving step reaches the check. The combo reaches it on the first
  real step, after 61 stationary visits.
* The punch countdown and terminal marker skip capture. The active
  punch checks after advancing its animation. The retreat shot returns
  directly to the decision, which checks on the next visit.

The near jump sets a separate reversal flag. After a dash and a punch,
the flag reverses the retained horizontal speed once on jump entry at
$83:D1F9. A jump entered without this flag keeps the old speed. The
control uses the Intro opening seed and two targets 39 pixels away.
Before the change both jumps moved eight pixels too far toward X on
the first airborne update.

## Coverage

* [Original dispatches](../../tools/parity/test_x1_fortress_ambush.py)
  exercise the ordinary marker, both alignments of the flash and fade,
  all four combinations of the equipment checks, and a full actor bank.
* [Marker and companion](../../XSharp.Tests/X1FortressAmbushTests.cs)
  and [flash](../../XSharp.Tests/X1FortressAmbushBurstTests.cs) cover
  timing, positions, velocity, terrain, animation and requests.
* [Armor](../../XSharp.Tests/X1FortressArmorTests.cs) checks admission,
  the decision table, draw counts and both directions of the retreat.
  The source probes are [choice](../../tools/parity/test_x1_armor_choice.py)
  and [handoff](../../tools/parity/test_x1_armor_handoff.py).
* [Capture checks](../../XSharp.Tests/X1ArmorCaptureGateTests.cs)
  cover both dash entries, decision overrides, punch windup and
  completion, combo startup and the two retreat directions. The
  [decision motion tests](../../XSharp.Tests/X1ArmorDecisionMotionTests.cs)
  reverse the target near the outer boundary and compare the jump
  displacement, speed and random seed with the original.
* [Dash and combo readiness](../../tools/parity/test_x1_armor_gates.py),
  [movement](../../tools/parity/test_x1_armor_motion.py) and
  [dash timing](../../tools/parity/test_x1_armor_dash.py) call both
  original action dispatchers on USA X1 1.0.

These are controller tests. A request returned by a controller does
not certify its caller, a completed upload, a displayed portrait or the
subsequent fight. The earlier dynamic $66/00 request, the intersection of
the camera, window and player clocks, the challenger and the continuous
route through the room need independent integration coverage.
