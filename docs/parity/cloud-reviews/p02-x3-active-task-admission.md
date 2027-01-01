# P02. Independent X3 stage admission

The first open combined difference on the US Frost Shield input advances
from display 734 to 2905. This is a partial result. The route still
has seven later missed holds. No movie or stage is certified.

## What the scheduler observes

For an initialized stage playback with the original object slots and no
paired clock, the package takes the initial NTSC field and stage context
from the start. It saves a snapshot of the player, camera and pool owners
before the actor sweep. At the next physical display it accounts for the
completed sweep, using the previous pad and the resulting actors. The
existing wait path consumes one input row when the normal post cannot be
admitted. That row has no actor sweep to charge again. The separately
requested paired clock retains its previous behavior.

The projection prices the supported player actions, camera walk, active
pool visits, visibility, contacts, movement, graphics and armor passes.
A released fragment leaves the small pool, while the player's dust budget
still counts previous launches during the same dash. An ordinary shield
can reserve four fragments before the short actor pass. A breaking shell
reserves its own pieces and explosion separately.

Each reviewed image supplies a component count. Components near clipping
boundaries receive the cheaper clipped cost. The package counts both
mirror axes and the high OAM table work. A full list, an unreviewed image
or a different contact or visibility result cannot establish a wait.
Pending pose packets belong to the preceding task. The current pose
producer affects the next ordinary NMI. The projection uses minimum DMA
alignment and command retries, leaves unknown event visits and page
waits uncharged, then runs the return and interrupt model. This does
not reconstruct all polling phases. See the [phase controls](p02-x3-phase-margin.md).

## Evidence

The [previous player projection](p02-x3-live-player.md) and
[actor projection](p02-x3-live-actors.md) supply isolated controls.
For task 733 the package computes 278,198 intrinsic clocks through
the camera visit. The private CPU export measures 278,306. The 108
clock gap comes from a repeated animation. Fourteen sprite records
produce 8,899 device clocks. On the original failure the package
entered task 82 and logic 235 at 734. The revised package retains 81
and 234 and resumes on the following input.

The independent test compares task and logic counters from 13 through
2904. Position, velocity, camera and RNG are checked from 721 through
2904. It also compares charge state, pose and every occupied weapon
slot through 829. The captured comparisons happen after each input.
The held rows are 734, 757, 762, 778, 781, 784, 788, 790, 792, 794,
796, 801, 805 and 817. The separate unassisted trace covers all 5,516
states including the start. Its movement, camera, health and RNG metric
agrees on the first 2,905.

## Repeating the checks

Run `X3StageTaskAdmissionTests` in the Release package with the
existing X3 capture and source variables. The component and transfer
directory checks use the private source only in the test process.
For the independent comparison run
`PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState` with
the original Frost Shield BK2, a fresh private gzip trace and
`tools/parity/compare_movie_scene.py`. For comparison against
instruction work, rebuild the [private clock](p02-x3-fragment-launch.md)
with `--complete-frost` and run `X3TaskClockCaptureTests` and
`X3FrostSubmissionOrderTests`. Neither clock export nor comparison
trace is a playback input.
