# X2 · The Ride Chaser across the two ramps

B79 exposed a difference between the timing of X's armor and the
vehicle. The [mounted route](https://github.com/sharivan/XSharp/blob/258d6aaa/docs/parity/cloud-reviews/b79-x2-ride-chaser-gear.md)
uses stage 07, marker 15, then Right after boarding. Times below count
vehicle visits from marker setup. They identify observations in the
test route.

## First divergence

At T59, the hull is still descending. The center probe at (994,5570)
sees material $3F. The previous resolver accepted it as a flat surface
and changed grade 1 to 4. At $08:D51F, a recessed material ($3E or
$3F) needs two pixels of penetration after deducting the extension
of the probe. The extension is four on the ground and zero in the air.

The center therefore fails this test. The left probe at (982,5570)
finds a $3A base. At $08:D432 either side may look one cell higher.
At (982,5554) the material is $03. The vehicle retains grade 1 and
sets integer Y to 5555 while keeping the vertical fraction. On T62
support ends. The controller sees this result at the next dispatch.

## Independent countdowns

On T63 the jump to $02:A42C from $02:A174 skips the hull decrement
at $08:C673. X still executes the recovery pose. The first fall step
uses $02:A201 and resumes the hull clock. The same recovery after
the uphill crest starts while support is still present, so X and the
vehicle keep time together there.

| Transition | First X images | First hull images |
| --- | --- | --- |
| Descending | 106 at T53, 105 at T61 | 1 at T53, 2 at T61 |
| Losing support | 106 at T70, 104 at T78 | 1 at T71, 0 at T79 |
| Climbing | 106 at T121, 105 at T129 | 1 at T121, 2 at T129 |
| Crest | 106 at T140, 104 at T148 | 1 at T140, 0 at T148 |

At the crest, $02:A381 uses CX4 division with the full magnitude of
the speed shifted left eight bits. The divisor is 236 for grades 0
and 1, and 251 otherwise. Truncating a reciprocal before multiplication
changed the flight. The route reaches the crest at horizontal speed
864 and leaves at vertical speed 937 in units of 1/256 pixel per
visit. A manual jump selects the full recovery at $02:A695 even
from level ground. With Up held, X releases and the vehicle continues
this recovery alone.

## Controls

`test_x2_ride_chaser_floor.py` checks all 16 depths on both recessed
materials, with and without extension, and six combinations of floor
and side flags. `X2RideChaserTerrainTests.cs` checks the route through
both ramps, two lateral probes, 60 signed speed and grade pairs,
release and the adjacent depths. The route tests the assembled rider
and hull in isolation. Other stage actors, full object ordering and
complete displayed frames remain outside this comparison.
