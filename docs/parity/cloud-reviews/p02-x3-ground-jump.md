# X3 ground jump before the first rise

The [neutral rise](p02-x3-unarmed-rise.md) starts on different
visits depending on the incoming action. $04:C988 samples the space
above X at the center, right and left in that order. The projection
requires three open probes. A walk calls $04:A6FE and continues at
$04:845C immediately. The idle and established dash returns leave
action 6 at phase zero, with vertical speed 1,363 and no new tick.

The isolated dash with +$55 clear took 9,896 clocks facing left.
Setting the latch took 9,814 through $04:A74A. A fresh dash press
is separate from a running dash. Dust can be allocated before these
probes. At 2979 and five other visits the initial estimate missed
424 clocks because $01:F613 also retires the previous dash spark
when its owner changes to action 6.

The nine anchors initially lacked projections. At 2915 the result
is 208,038 CPU clocks, 9,021 device clocks and 19 records. At 4137
the immediate rise gives 213,324, 8,971 and 12. All 19 additions
match these three measures. The previous 4,500 matches and 21 holds
are unchanged. Of 5,481 ordinary visits, 4,519 match and 962 remain
open.
