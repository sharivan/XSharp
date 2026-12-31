# P02. Catfish movement and visibility at each actor visit

The next two service inputs after [terrain](p02-x3-live-terrain.md)
come from the live object slots. The test keeps both endpoints of each
game update, builds the actor calls in pool order, then checks each
record before passing it to the task calculation. This covers the dry
prefix of Frost Shield from update 13 to 733. No start time, number
of lookups or visibility decision is copied from an expected row.

## Motion

The US CPU distinguishes the result at the integrator return from
the velocity and height at the end of the update. For example, the
recovery reaches vertical speed −13 at 307 before the controller clears
the speed. The second shield integrates 1,040 horizontal subpixels at
733 before applying the cap of 1,024. Jump release at 89 and the first
fall after the ceiling hit at 500 both clear the upward speed before
gravity. All integration calls here move at least one subpixel.

The package matched 3,122 service entries, inputs, provisional positions
and speeds. The motion routines cost 3,024,640 master clocks. The
13 calls on update 733 account for 13,924.

## Visibility and lifetime

The CPU used camera X 1,495 for the enemy visit at 116. It used 1,498
for dash dust and the event markers later in that update. Reading one
origin across the whole pass would miss a camera change on 460 updates.
The rotor submits before its body changes the rotor position. The
recovery submits its provisional height before floor correction.
During the pickup, shell fragments replay the last visible submission
while Frost fragments keep their own lifetime and alternating gates.

All 5,518 decisions matched, including 769 outside the requested
window. These services account for 3,500,796 master clocks, including
13,676 on update 733. The retained platform stays outside the window for
all 712 ordinary draws. Its selector 6 comes from the separate actor
study at `$01:CBC1`. This route cannot establish its overlap order.

The focused checks passed 123 Python tests and 294 Release tests. The
earlier export passed 293 and skipped the optional destruction-cost
sensitivity check. The task calculation still consumes other CPU inputs,
including collision boxes and animation ticks. Unassisted playback
continues to diverge at 734.
