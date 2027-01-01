# X3 shield defeat and late projectile scan

The visit before the [commander pieces](p02-x3-commander-pieces.md) at input
2973 was unpriced. The receiver check at $07:995D defeats a commander in its
ground phase. Feedback at $04:CEDC repeats the weapon pair. The branch at
$04:CFA8 uses the shield's retained horizontal velocity. At −200 with X
facing right, the receiver spends 5,022 clocks outside delegated services,
skipping the player comparison and drawing. The opposite facing saves 24,
positive velocity saves 64 and zero velocity adds 26.

The late scan at $04:CC0E uses the old shield position. The low rotating arc
misses and its upper counterpart wins before submission. Both initializations
remain chargeable once, at 4,146 and 4,216 clocks. Outside pair services the
scan through a winner costs 676 plus 202 per earlier slot and 110 per earlier
comparison, or 2,126 here. Exhaustion still costs 1,830 plus 110 per pair.
The projection requires the live shield's recorded winner and a matching
collider, and rejects unsupported retirements.

The unassisted replay now gives 253,164 CPU clocks, 6,340 device clocks and
12 records at this visit, with 25,924 clocks to spare. All 938 earlier
projections and all 21 holds remain unchanged. Of 5,481 reviewed visits,
939 have projections, 937 match CPU time, and all 939 match device time
and records. The two earlier lower bounds and 4,542 unpriced visits remain
open. Nine CPU checks, the isolated defeat and scan test, the full evidence
test and 110 neighbouring checks passed. These checks cover the reviewed
branches only.
