# D-Rex on X1

The [source review](native-code/x1/x1-actor-62.md) starts at package 11
event 88. The lower controller uses selector $62. The movable head is a
separate regular actor. Its blast uses the hostile projectile lane. The
earlier factory supplied no working encounter. Both the original-object
record and the saved `boss_drex` alias now enter the optional boss module.

The lower body slides the arena background twice before attempting to
allocate the head. The individual passes and the first initialized
head have different priorities. An earlier free slot has already missed
its turn. Allocation must preserve that distinction, including when the
regular lane is full.

## Movement and contact

A controlled CPU run initially disagreed at the first encounter step.
The lower body enters with its airborne counter set. Selecting the next
head action also leaves the current pose clock alone on that visit.
After those two corrections, the first remaining branch difference was
visit 1128. The test supplied no further player actions, but the moving
platform had already displaced X before the head sampled his position.
The former controller reused the initial X coordinate.

At $88:C002, the 38-pixel half-width descriptor pushes first. The
46-pixel probe then sees the corrected integer coordinates. Only a true
rider receives the platform's integer delta at $82:C70E. The player's
fraction bytes stay untouched. The checks cover both horizontal edges,
the sign change at the midpoint, wall contact after displacement,
carry at the top and the underside. A grounded crush requests 127.
Two prior opposing contacts request 6 when the guard is clear. Both
CPU paths stop at the damage request and do not infer a later result.

## Coverage

`test_x1_drex_motion.py` runs the X1 USA room routines. The paired
`X1DRexControlTests` compare the lower and upper records on every visit,
including positions, fractions, motion and action clocks. The regular
branch spans 2,000 visits and separately compares the hostile lane.
The supplied lethal pellet at the first bounce recovery exercises
799 visits through the final request. The controlled fixture holds
small-effect capacity full and suspends the player controller.
`X1DRexIntegrationTests.cs` separately covers the package entry, saved
alias, initial actor order, resource group $A0, attack choices and
weapon columns.

The background renderer, available small-effect slots, player response
to the two damage requests, end-to-end room approach and exact video
order still need integrated measurement. These checks establish no
whole-movie result.
