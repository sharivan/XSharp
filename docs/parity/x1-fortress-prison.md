# The two stage 09 prison markers on X1

[Actor $64](native-code/x1/x1-actor-64.md) has two placements, events 49
and 54. Each requests a regular record before trying to allocate the
small field. The field repeats a fifteen-visit cycle until released. The
entry progress and the release signal are separate. Advancing progress
alone never releases a field that is already active.

After the signal, the controller waits 32 visits before releasing the
field. The following visit tries to allocate up to twenty pieces in the
small bank. Failure stops the list at its successfully allocated prefix.
The wall edit still runs. It uses the same eight fixed foreground cells
for either placement. Entry after the encounter bypasses both the field
and the fragment requests.

The [source probes](../../tools/parity/test_x1_capsule_release.py) include
a full pool with a deliberately seeded stale address. XSharp only
releases a child actually linked to the controller. The response to a
failed first allocation followed by that stale address is outside the
parity claim. The [packaged tests](../../XSharp.Tests/X1PrisonCapsuleTests.cs)
cover both placements, free-record boundaries, the linked field and the
absolute map edit. They provide the encounter signals directly. They do
not verify the continuous room, the arrival of those signals from the
battle or the graphical composition on screen.

The build extracts group $9D locally using
[the stage resource target](../../build/X1PrisonCapsule.targets). The art
check compares those poses with an independent compositor using the same
local game revision. Actual display timing requires a graphical replay.
