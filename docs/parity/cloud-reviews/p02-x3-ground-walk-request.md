# X3 walk request from rest

The next change after [shield feedback](p02-x3-crab-feedback.md)
covers the idle visit that requests a walk. The arm selector still
sees action 0. The return sees action 2, phase 0, with no displacement.
$04:A62A records the request in +$69. The two probes at $04:C9E3
use the incoming +$11 facing. The right request costs 54 extra clocks.
The left incoming direction costs 24 plus 32 for each terrain lookup.

The twelve isolated controls cross both directions with a neutral
arm, continuing fire and expiry. At 3215 both sides have image 0
and timer 80. Treating that as an ordinary tick yielded 122,496
clocks. The underflow at $04:A61F reinstalls the entire cell, matching
the existing armor request. The visit now takes 123,636 CPU clocks,
4,035 device clocks and eight records. At 1441 the corresponding
values are 218,622, 7,852 and 16.

All eight added anchors lacked estimates. The 21 newly priced visits
match all three measures. The previous 4,355 matches and 21 holds are
unchanged. Of 5,481 ordinary visits, 4,376 match and 1,105 remain open.
