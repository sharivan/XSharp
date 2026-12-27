# X2 Sole Solar sharing two object pools

**Three free effect slots delay the second plant by 43 visits.** Each plant
needs a stem, leaving just one charging effect. The first plant frees it on
visit 185. The second claims it immediately. Reversing the actor order moves
the delay from the beam to the first seeker.

## Which launches survive

B denotes a beam and S a seeker. The number after each letter is the visit
that requests the launch. A dash means no launch or no phase difference during
the indicated window. Counts are free slots **before** either stem is claimed.

| Effects | Shots | Order | Visits | First phase difference | CPU | XSharp |
| ---: | ---: | --- | ---: | ---: | --- | --- |
| 39 | 7 | S, B | 256 | — | B206, S212, S232, S252 | B206, S212, S232, S252 |
| 0 | 7 | S, B | 3 | 1 | — | — |
| 1 | 7 | S, B | 3 | 1 | — | — |
| 2 | 7 | S, B | 145 | 142 | — | — |
| 3 | 7 | S, B | 256 | 142 | S212, S232, B249, S252 | B206, S212, S232, S252 |
| 3 | 7 | B, S | 256 | 142 | B206, S255 | B206, S212, S232, S252 |
| 4 | 0 | S, B | 256 | 213 | — | B206, S212, S232, S252 |
| 4 | 1 | S, B | 256 | 213 | B206 | B206, S212, S232, S252 |
| 4 | 2 | S, B | 256 | 233 | B206, S212 | B206, S212, S232, S252 |
| 4 | 3 | S, B | 256 | — | B206, S212, S232 | B206, S212, S232, S252 |
| 4 | 4 | S, B | 256 | — | B206, S212, S232, S252 | B206, S212, S232, S252 |

The unpressured case agrees on both phase and frame sequences and every
request. With zero effects the native pair retries initialization. With one
only the first stem fits. With two both reach Open, then retry charging on
each visit from 142. With three the second retries through 184. Its saved
light and facing are refreshed before each attempt. The extra CPU control
changes light to 1 and player X to 1100 on visit 185. The first charge reaches
255 instead of wrapping, and the second can only start on 186, facing right.

The projectile check happens at the launch marker. No free slot for the
beam still advances the body to Recovering. A failed seeker reservation forces
the budget to one and the next end marker closes the burst. The separate
five-child guard precedes the marker check. A CPU control holds shots after
252, retires one beam explicitly after 377 and still takes the guard on 378
with one free slot. This establishes priority under held occupancy. Whether
five seekers from one plant coexist during regular play remains open.

## Scope of the measurement

The [actor study](../native-code/x2/x2-actor-sole-solar.md) identifies two
stage 02 placements at (904,952) and (1032,904). Visit 0 admits the pair
together, the weather owner and its companion. The stationary player is
(968,824), with camera center (968,884). Simultaneous admission and additional
busy headers are test inputs. A nonzero high byte occupies the allocator's
word while leaving the low activity byte clear.

The CPU advances player weapons, projectiles, actors and small objects for
the unpressured case and the three-effect S, B case. Other trials advance
the actors alone with the same light 1 through visit 21 and 0 thereafter.
StepSoleSolar visits the bodies in the indicated order under that light
and imports the same busy headers into the two X2 pools. The host leaves
these pools unchanged. SoleSolar.HasSpace uses the global entity count,
so both bodies can reach Charging on 142 even with two free effects and
can request all four launches with zero free projectile slots.

The [recording](managed.csv) contains the case name followed by
visit, first, second, frameA, frameB, commandA, commandB, effectsFree, shotsFree, seekers, beams. A and B in column names denote the first and
second actors. Commands are decimal 94 for beam and 19 for seeker, or zero.
The fixture counts created shots without stepping them. A seeker retires
on visit 255 in the three-effect S, B CPU trial. Do not use the later count
difference as a host lifetime measurement.

Run `python -B tools/parity/native_solar_slots.py` with the pinned X2 USA
image. Use `--compare-managed` on matching sources to rerun the fixture.
