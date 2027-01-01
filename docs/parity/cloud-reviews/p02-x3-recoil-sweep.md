# X3 airborne recoil while the shield keeps its slot

After [the spark stops](p02-x3-spark-stop.md), the nearest gap is in
the taking-damage action. During ordinary airborne recoil $04:868D
checks the previous terminal marker, then $86B3 ticks and $86E6 tests
the new marker. Movement and the tick stay in separate clocks. The
remaining branch takes 928 clocks plus ten on image 53. Input still
advances the command countdown. The gate at +$30 excludes hostile
contacts while the later protection timer is zero.

The marker requests one short effect. The isolated CPU checks cover
slots 0, 6, 7 and 39 and a full pool. A repeated image 52 still
advances the script. The new spark starts hidden. It follows X and
checks the old effect marker even on the final visit. The geometry
tests cover its five cells and the three player and armor images.

The first run left 3191 outside the projection because the detached
ice changes routine when a receiver is hit. That branch remains open.
The 36 other focused visits were unpriced and now agree on CPU time,
device time and records. At 3187 the figures are 191,990 clocks, 6,957
device clocks and 15 records. At 3565 they are 155,830, 7,338 and ten.
All 3,599 earlier projections and the 21 holds are unchanged.
Of 5,481 ordinary visits 3,635 match on those three measures and
1,846 remain unpriced.
