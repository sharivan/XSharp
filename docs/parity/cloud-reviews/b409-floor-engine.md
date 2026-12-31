# B409 · X2 floor explosions on both Zero routes

The [CPU study](b409-zero-floor-bursts.md) gives two windows relative to
the strike H. The original Zero body tests H+1 through H+61, including
its exit visit. The small object tests H through H+58, including its
creation visit. Both mask the running clock. These windows are invariant
even when the number of successful tests varies.

| Case | H mod 16 | Lower | Upper |
| --- | ---: | ---: | ---: |
| CPU, recovered parts, H = 1819 | 11 | 8 | 4 |
| CPU, duel, H = 1644 | 12 | 8 | 4 |
| Packaged, recovered parts, ordinary walk | 3 | 8 | 3 |
| Packaged, duel, ordinary walk | 7 | 8 | 4 |
| Packaged, recovered parts, wait 8 more visits | 11 | 8 | 4 |
| Packaged, duel, wait 5 more visits | 12 | 8 | 4 |

The original packaged test saw no lower effects. Adding the second
producer exposed the three upper effects on the ordinary recovered path.
They occur at H+13, H+29 and H+45. The next boundary H+61 belongs only
to the lower producer. A second discrepancy appeared at residues 0 and 5
when late initialization skipped H and left H+59 eligible. The small
object now handles the first visit on successful reservation.

`X2FinalRouteTests` checks every emission time and both coordinate masks.
Waiting before walking changes the arrival phase without writing a clock.
The extra cases run through Zero's departure. The three ordinary routes
retain the rest of the stage, including the final encounters. Extending
the experimental five-visit delay to the original Virus input script
changed the intermediate HP from 46 to 54. That input variant has no
matching native Virus reference and is outside the burst comparison.
The CPU pool and RNG checks belong to `test_x2_zero_floor`. The packaged
tests do not certify a whole movie or unmeasured render details.
