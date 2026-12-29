# X1 Kuwanger elevator and foreground camera

The camera has a tracking position, a displayed position and a
previous-scroll pair. Reading only the tracking position hides the two
pulses at the end of the climb. The lower limit changes independently
of the visible top.

| Visit | Displayed top | Previous top | Effective lower limit |
| ---: | ---: | ---: | ---: |
| 1327 | 2606 | 2606 | 4352 |
| 1328 | 2608 | 2606 | 2606 |
| 1329 | 2607 | 2608 | 2605 |
| 1330 | 2606 | 2607 | 2604 |
| 1331 | 2604 | 2606 | 2602 |

The [USA 1.0 actor and camera probe](../../tools/parity/test_x1_elevator_camera.py)
and the [managed check](../../XSharp.Tests/X1ElevatorCameraTests.cs)
use the same initial support and preserve the player's fractional
height. Their digest covers 1,365 consecutive visits for lift and
player Y, displayed and previous scroll in both axes and all four
effective limits. The player remains on the platform. This control
does not exercise enemy scheduling, repeated boarding, player actions,
interrupts, rendering or a complete recording.
