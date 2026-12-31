# B405/B406 · Last hub visit and player departure in the X2 package

The [CPU continuation](b406-rematch-continuation.md) exercises the last
fight, the [three message schedules](b405-sigma-hub.md) exercise the
text worker, and the [departure trace](b406-sigma-departure.md) separates
the player and campaign tasks. The package had been skipping the first
two stationary beam visits on a return to checkpoint 1. X was already
at Y=776 where the CPU still showed 768. The gate started at 21, closed
at 328, produced no regional explosions and took the long victory route.

## Package changes

The hub and active rematches use the same initial beam phases. The
hub's $0E controller runs before the camera. It waits for the settled
player, holds control and requests speaker $30. The small pass registers
the task, then requests its font before opening. The corrected request
is at 24 and the first eligible explosion is at 25. The room and the
Zero sequence use the same region emitter. Phase, extent, origin and
sound callback are caller inputs.

At $2A:EFFA the same random sequence runs during printing, window
closure and departure. Explosion retirement uses the published scroll,
including the latest shake. The $08:B0C4 pin captures the preceding
published scroll on the second exit visit. It updates the scene bounds
controller so its next pass keeps the new request. Applying a separate
camera clamp produced Y=787 where the pulsed path required 789 on
visit 336. The ordinary victory pose and its music are bypassed for the
completed X2 hub. When X first leaves the active area the last scan
still runs. The fade admits no further births.

## Repeatable observations

Run `XSharp.Tests` in Release with the `X2RematchHubTests` and
`X2RematchExitTests` filters and local X2 packages. The new hub test
enters the Ostrich rematch through the room loader with seven victories.
It exercises the completion callback after admission and aligns the
initial clock and random seed **once** for each comparison. A test
override supplies only the separate text worker's input on clock 139.

| Incoming clock | Text input | Last message visit | Births through departure |
|---|---|---:|---:|
| 108 | Start, both slot policies | 333 | 187 |
| 139 | Start | 333 | 187 |
| 139 | Shot | 488 | 264 |
| 139 | Shot on page waits only | 1102 | 571 |

The test checks the text and window boundaries, control ownership, each
camera Y, the time and position of every birth, and each address for the
bounded pool. For clock 108 the final random state is $BE5D. X disappears
on departure visit 65 at Y=719+98/256. Five additional visits confirm the
emitter stops. The clock 139 cases test the first emission on the opposite
clock parity.

These tests isolate a gameplay interval. They do not establish a natural
incoming seed after a managed battle, the subsequent campaign gates,
audio samples or whole-frame parity.
