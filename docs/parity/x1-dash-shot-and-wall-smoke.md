# X1 dash shots and wall smoke

The dash reads the incoming animation flags at $81:8950 before the next
movement pose is selected. The first, second and following dash visits
give muzzle indices 38, 40 and 42. The previous selector omitted that
lookup. The new tests include the fourth and eighth visits.

Before the wall smoke at $81:9BB5 draws jitter, the player must clear
the water, delay and clock gates and reserve a small record. Exhaustion
leaves the seed alone. The horizontal offset uses the wall direction
and the placement uses the unresolved movement. Both fractions survive
from the last occupant. A later kick does not move that puff.

The first effect visit primes the stationary smoke clock. Display starts
on the following visit. The last visible update carries the terminal
marker at age 24. The next dispatch frees the record.

[The original calls](../../tools/parity/test_x1_player_effects.py)
exercise all five incoming flag values, the failed requests, a kick
and the retained fractions. [The engine controls](../../XSharp.Tests/X1WallDustTests.cs)
cover the dash ages, both wall directions, empty and full banks, script
clocks and release. An engine field match alone does not certify the
display layer or sprite order.
