# P02. Carried ice and the X3 stage clock

This extends [ordinary shield admission](p02-x3-active-task-admission.md)
through the seven later waits in the same US input. Admission still
depends on the completed actor pass. An unsupported pass contributes
no wait. This is a timing and movement regression, without movie or
stage certification.

## Timing

The dry shield sets $1F35. A receiver sees the previous shield
position. On a lethal shell hit $04:D784 checks the same pair again.
After the projectile and receiver passes, $04:CC0E compares the shield
against updated projectiles. Moving the arm first would change the
work even if both passes emitted the same number of objects. The
projection also visits Earth Commander and its parts, the dash and
rising player, and the short clear for departing fragments.

The page write precedes the command. The first successful page read
cannot precede the next line. The command then requires its own
synchronization. The lower bound advances to that line, accounting
for refresh and the odd short line, and omits residual poll alignment.
The measured path continues to use explicit retry counts.

| Completed task | Projected CPU | Measured CPU | CX4 clocks on both paths | Records | Retained display |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 2904 | 270552 | 273548 | 8354 | 17 | 2905 |
| 2910 | 265890 | 265890 | 8769 | 20 | 2911 |
| 2916 | 269292 | 270094 | 9056 | 18 | 2917 |
| 3984 | 270952 | 271544 | 8497 | 19 | 3985 |
| 4011 | 264904 | 264904 | 11134 | 19 | 4012 |
| 4336 | 275132 | 276136 | 9401 | 17 | 4337 |
| 4354 | 266374 | 266562 | 9010 | 16 | 4355 |

The numbers are observations. None of the task indices or target
totals are inputs to the scheduler. The independent run projected
398 completed tasks. All had matching record counts. CPU cost matched
exactly on 110 and device cost matched exactly on 358. The other
estimates were lower. The resulting 21 waits leave the observed
position, velocity, camera, health and RNG aligned through the last
display. Presentation differences remain, including the grounded
arm exit at 1136.

## Motion after admission

An ordinary shot leaves both speed words in its slot. An attached
shield follows the muzzle without rewriting them. Earth Commander
body damage at display 3182 sets the health flag and preserves the
jump velocity through the end of the pass. The next player dispatch
enters recoil. A health refill during an ordinary walk restarts the
walking row. Keeping the old stride at 4369 overestimated the player
sprite cost on the following five passes.

The detached shield reaches the floor with $09CC equal to 152 at
5024. The trail and the change from one to three pixels per tick
share the same gate. Using the host tick delayed both, leaving the
child four pixels short before the receiver scan. The corrected child
reaches X 1922 at 5031 and hits the crab at 5032. The four pieces
launch on the next dispatch, bringing the random sequence back into
step at 5033 and 5034.

## Reproduction

Run `X3StageTaskAdmissionTests` and `X3StageClockEvidenceTests`
with the existing X3 source and capture variables and a full private
[clock export](p02-x3-fragment-launch.md) including `--complete-frost`.
The latter test first records the entire unassisted pass. It then
requires the same record count and checks both projected budgets
against the CPU and device evidence for every supported task.
The [ordinary shield note](p02-x3-active-task-admission.md) gives
the separate unassisted trace comparison. The mirrored tile tests
also vary the host tick independently of the gameplay phase.
