# X3 Crablaster spark at a solid map cell

After [the firing poses](p02-x3-armed-idle.md), the next retirement
near the interrupt was 1493. The CPU at $04:F100 moves each spark,
then reads the material at its center. If the low nibble is nonzero,
$04:F126 stores four in +$01 and +$02. This costs 662 clocks outside
motion and the direct lookup. It precedes player contact, the script
tick, the submission check and the decrement of +$3C. Even with one
tick left the old timer is preserved. On the next visit $04:F1E3
releases the slot through $02:D933 for 532 clocks. A ring attached to
the shooter is outside this estimate.

The scheduler now uses the ordinary countdown before the final
48-tick blink phase. The probe varies three projectile slots, three
countdowns and both prior submission values, then runs both visits.
All 22 focused sweeps were unpriced. At 1492 the two moving sparks
stop at the ceiling. The two releases at 1493 now give 230,966 CPU
clocks, 8,120 device clocks and nine records. The single stop and
release at 4257 and 4258 match as well.

The 3,577 earlier estimates and all 21 holds are unchanged.
Of 5,481 ordinary visits, 3,599 match CPU time, device time and
record count. The other 1,882 are unpriced.
