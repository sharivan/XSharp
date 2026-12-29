# X1 scripted dispatch through the Penguin doors and exit

The ordinary movement row survives some controller changes. The door,
wait and victory routines selected at $81:8B57 and $81:8BB1 can therefore
run while the stored movement and displayed image still describe a
different action. XSharp exports the selected script and its step
separately. The comparison only uses an explicit pair and preserves the
capsule and carrier ownership checks. A trace recorded without these
fields cannot recover them from a pose.

## Supplemental route check

The packaged X1 controller run joins the post-capsule, vehicle, ending
and fight clips at identical low-memory boundaries. The original record
is historical X1 Rev 1. The [route regression](../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
tests script ownership at each sample and the action and step whenever
the script is active. This surface includes both door entries and the
end of the victory sequence.

| Selection | Added controller readings |
|---|---:|
| Door scroll $1C | 236 |
| Waiting $1E | 940 |
| Victory $1A | 470 |
| Hidden exit $18 | 92 |
| Total | 1,738 |

In this run the effective controller matched at 5,413 of 5,413 samples.
The raw movement family remains comparable at 3,675 samples. The 1,738
scripted selections do not supply a raw movement comparison. The
[synthetic controls](../../tools/parity/test_movie_scene_controller_x1.py)
also test older traces, partial fields, wrong actions and wrong steps.

This is a supplemental measurement of controller dispatch. It does not
replace the [five-route snapshot](cloud-reviews/x1-port-replay.md) with
counts combined from separate runs. Object slots, graphic layers,
within-layer order and complete movie validation have separate tests.
