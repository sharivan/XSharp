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

## Entry music and jaw visibility

The [original actor passes](cloud-reviews/b347-drex-planes.md) and
`X1DRexStageTests` use the lower slot's first pass as t0. In the package
X reaches the room from checkpoint 5 through the normal door.

* At t0–33 the two vertical sweeps run with BG2 off. At t34 the jaw
  becomes eligible for display with the last setup scroll (978, 152).
  At t35 its own anchor takes over at (530, 176).
* At rest the anchor is (530, −1). All 3,276 opaque pixels in the third
  and fourth columns of the package belong to the third column, high BG2,
  palette 5. The previous combined map pass put these pixels behind low
  BG1. The room now places high BG2 after low BG1 and OBJ 1. The upper
  jaw and projectiles keep their own OBJ priorities.
* The alignment transition requests X1 command $23 (t35 in this run).
  The extra two updates after reaching 32 HP bring the release and $24
  to t242. The previous implementation requested neither. The automated
  test checks both the requests and channel 3 playback revisions with
  muted output. A missing native cue uses the existing fortress track.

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

The final GPU image, available small-effect slots, player response to
the two damage requests and exact video order still need integrated
measurement. These checks establish no
whole-movie result.
