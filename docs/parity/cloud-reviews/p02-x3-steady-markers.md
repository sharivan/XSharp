# X3 resident marker visits

The [airborne sweep](p02-x3-shield-air.md) still left the first and last
reviewed visits unpriced. At input 14 the palette and object tile markers
call $39:BF8D for 770 clocks each. The background marker calls $03:C473
for 710. The three bodies spend 2,250 clocks outside the pool wrappers and
the lifetime windows at $02:D58A. The windows use the newly advanced
camera. Together with the other services, input 14 reaches 78,728 CPU
clocks, 3,180 device clocks and three records.

Record the player's observed side before the sweep. The projection
requires the same live marker, side and position afterwards, then checks
the wrapped sign of the player offset. Equality is forward. The existing
marker clock supplies the steady body cost. A new observation, crossing
or retirement still requires its own branch. In particular, 126 and 128
have projections while the transfer at 127 remains outside this path.

Ten unpriced checks at the two ends of the replay now match. The full
evidence test, five CPU checks and 46 neighbouring tests passed, including
the unassisted marker owners through the route. All 1,611 earlier
estimates and all 21 holds remained unchanged. Of the 1,173 new visits,
1,170 match CPU time. Charge preparation at 683, 998 and 3277 still gives
lower bounds. Totals are 2,779 matching CPU, 2,784 matching device and
records, and 2,697 unpriced visits out of 5,481.
