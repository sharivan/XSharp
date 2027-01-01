# P02. Simultaneous projectile claims

At $00:DCC0 the X3 USA body dispatcher visits fifteen records
from $0D18 through $1098. A newly reused low record runs before
any surviving higher one. The managed update previously retained
entity creation order for ordinary body controllers.

The unassisted test first failed on display 4160. The owner at
$1418 reported a Crablaster spark (9) where the source contained
an Earth Commander arc (4). The task replay records the following
writes at $07:9D33 and $07:B93D after allocation by $02:D8DE.

| Display | Owner | Selector | Newly claimed slots |
| --- | --- | --- | --- |
| 4159 | $0D98 | 4 | $1398, $13D8 |
| 4160 | $0D58 | 4 | $1418, $1458 |
| 4160 | $0DD8 | 9 | $1498, $14D8 |
| 4232 | $0D58 | 4 | $1418, $1458 |

The independent engine orders ordinary native X3 body records by
slot within their existing update pass. Actors outside the body
pool and explicitly prioritized controllers keep their positions.
Projectiles still run in the earlier dispatcher. Their slot residue
is available when a later volley claims a vacated record.

Run `test_x3_frost_submission_order` with the US source and the
private recording, then `X3FrostSlotOrderTests` and
`X3StageTaskAdmissionTests` in Release. The latter checks every
projectile slot from 4158 through 4300, including the simultaneous
claims, releases and subsequent volleys. These controls do not
certify a movie or the other stage dispatchers.
