# P02. Shell teardown and launched health

The five short-effect claims in $07:B7CB already carried their
own costs. The live visit now shares the remaining calculation
with `X3CrablasterBreakClock`. It includes signed positional sound
selection at $04:D6E0, the row-seven reward at $04:D5E5 and the
enemy release through $02:D917. The position uses the integer
difference before halving it with sign extension.

A reward is attributed only when the first free item slot
contains a newly launched health pickup at the original shell
coordinates. Each accepted slot is reserved for that attribution
through the end of the current enemy pass. Ambiguous or missing
rewards leave this part unpriced.

* At 721 the large reward costs 2,870 master cycles outside the
  short effects. At 787 the smaller one costs 2,766. The left
  branch adds 18 at 2838, 2904 and 4322.
* The item pass has already ended on the break visit. On the
  next visit it binds and draws the strip. $01:D75A installs
  velocity on the following visit without advancing position.
* At the apex the upward velocity crosses zero after integration.
  This path skips terrain and contact. The four measured crossings
  include both sizes.

The eighteen checks in `X3StageClockEvidenceTests` failed against
the [pickup command](p02-x3-pickup-command.md) build. All eighteen
now agree. Of 398 admitted visits, 384 match CPU work, up from
366. The other 380 projections retain their prior values. Device
work and record counts match on all 398. All 21 holds are
unchanged. This covers only the observed branches.
