# P02. Ground spark with a carried weapon

The carried strip passes through image 58 twice. On the second
cell at $3F:D074, bit six of player +$0F is set. $04:8AA8 tests
it before the tick changes the displayed image to 59. This is
the same ground spark request as the ordinary 55 to 56 pair.
The live clock requires the new spark in a free slot past any
dust reservation.

The isolated `test_x3_player_action_work` check samples both
cells with zero, three, seven, eight or forty occupied slots.
The no-marker branch costs 52 master cycles. A successful
request adds 730 plus 174 per occupied slot. Exhaustion adds
7,364 and leaves all slots untouched.

Five visits failed against the [reward build](p02-x3-shell-reward.md).
The two $1878 requests were short by 1,252 each. The two $1918
requests needed 2,122 each and the $18F8 request needed 1,948.
The five new checks in `X3StageClockEvidenceTests` now agree.
Of the 398 admitted visits, 389 match CPU work, up from 384.
The other 393 costs are unchanged. Device and record counts
agree on all 398. All 21 holds are preserved.
