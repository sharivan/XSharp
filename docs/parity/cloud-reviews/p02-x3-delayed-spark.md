# P02. Delayed shield scan against a lateral spark

The carried Frost Shield checks the previous $BACA shape
against the updated Crablaster spark at $D1F9. The spark's
own comparison against X is a separate call. Both use the
same submission flags. The delayed sweep still requires the
same projectile owner on both sides of the visit. New claims
and rotating arcs require their own shape history.

The direct $04:CC5C test checks both spark orientations.
At the observed horizontal differences of 54 and 40 the
right-facing branch costs 2,250 cycles. Differences of 22
and 21 exercise the miss and hit on adjacent pixels. A
positive hit remains outside this projection.

The [walk lead-in build](p02-x3-walk-lead-in.md) left
3159–3165 unpriced. All seven visits now agree on CPU,
device and records. Visit 3160 reaches 247,836 CPU cycles,
7,021 device cycles and 13 records. At 3165 the respective
totals are 242,124, 7,153 and 15.

The previous 767 estimates and all 21 held posts are
unchanged. Of 5,481 visits, 774 have exact device and
record totals and 772 have exact CPU budgets. Two CPU
deficits remain and 4,707 visits lack an estimate.
