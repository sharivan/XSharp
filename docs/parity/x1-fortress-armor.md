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

## Coverage

* [Original dispatches](../../tools/parity/test_x1_fortress_ambush.py)
  exercise the ordinary marker, both alignments of the flash and fade,
  all four combinations of the equipment checks, and a full actor bank.
* [Marker and companion](../../XSharp.Tests/X1FortressAmbushTests.cs)
  and [flash](../../XSharp.Tests/X1FortressAmbushBurstTests.cs) cover
  timing, positions, velocity, terrain, animation and requests.

These are controller tests. A request returned by a controller does
not certify its caller, a completed upload, a displayed portrait or the
subsequent fight. The earlier dynamic $66/00 request, the intersection of
the camera, window and player clocks, the challenger and the continuous
route through the room need independent integration coverage.
