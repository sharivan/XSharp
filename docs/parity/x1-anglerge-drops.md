# X1 · A12 · Anglerge · Successive drop origins

Before the correction the Anglerge recovery visit left both the body
and seed unchanged and requested no items. $82:B800 updates the
body before each call. Both marker 19 and marker 33 use those mutated
coordinates. The foreground is cleared at the earlier body anchor.

| Row | Applied offset | Total offset | Seed after draw | Result from seed $34B0 |
| --- | --- | --- | --- | --- |
| 3 | +14, −40 | +14, −40 | $9E4E | Empty |
| 5 | +32, −18 | +46, −58 | $DA28 | Small health |
| 1 | +20, 0 | +66, −58 | $8EB6 | Small health |

The regular item lane can have zero, one or two vacancies. Every draw
still occurs. The first failed allocation leaves the source positions and
the later RNG steps intact. Row five also applies to fortress patrols.
The original life path at $84:A3F7 uses this same lane. Its motion policy
stays independent of the slot admission check.

`test_x1_anglerge_drops.py` and `X1AnglergeDropTests.cs` exercise the
two placements, slot pressure, retained fractions, the patrol and
life selections, the subtraction boundaries of each supported row and
rejection of unknown rows. The direct CPU windows stop before unrelated
device calls. Item pickup and persistence still need route-level evidence.

The controlled encounter in the research branch at `60ddf7b9`
observes the last hit on 791, setup on 792 and 120 subsequent visits.
On 912 the 27 map cells clear and two small health items remain at
(4428,575) and (4448,575). The managed body-only setup uses the same
intervals after a separate lethal input. It leaves the antenna in the
first stage-object slot. Its vacancy counts include this owner.
