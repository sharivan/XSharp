# P02 and P04. Ground arm ownership in X3

The X3 action table at $04:824B selects $04:93FC for $4A and
$04:9481 for $4C. Both enter with substate zero and dispatch with
substate two. The first charged shot has its own ground action. A
second, stored shot selects the other action. The probes enter with
flat support and a stationary camera. They reach the idle request
after 17 and 28 visits respectively, with the arm image still visible.

The comparison reads the native action and substate independently
of the observed arm. The trace must report an active controller,
an air or ground flag, and the selected shot. A bare movement name,
an old pose and a dash retained during arm control cannot substitute
for that evidence. The raw state metric keeps its previous scope.

In the six private X3 scene captures, the new families cover the
sixteen first-shot visits in Frost Shield, displays 1120 to 1135.
On a single independent trace the effective controller metric
moves from 5500 matches and 16 unavailable to 5516 matches. The
change only classifies actions. It makes no claim about sprite
order, complete actor coverage or movie parity.

Run `test_movie_scene_controller_x3` and `test_x3_arm_exit` from
`tools/parity` with the existing X3 source and capture variables.
The source checks enter both ground actions. The synthetic controls
reject switched shots, the air branch and unsupported substates.
