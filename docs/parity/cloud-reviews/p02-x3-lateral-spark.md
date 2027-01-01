# P02. Lateral spark components

The Crablaster spark alternates sheet $20 images 11, 12 and
33. All three have one 16-pixel component at a vertical offset
of −8. Only image 33 had a reviewed row in the device estimate.
The sprite submission now prices the other two cells with the
same mirrored clipping rule. The separate loop cost still
belongs to the transition from 33 to 11.

`X3CatfishSpriteRowsTests` adds 2,816 comparisons against the
source walk. The [shield windup build](p02-x3-shield-windup.md)
had no estimate at 347, 1482 or 1487. Those visits now agree
at 258,074, 270,376 and 260,442 CPU master cycles respectively.

All 105 additional visits match CPU, device and record totals.
The previous 607 estimates are unchanged. This gives 710 exact
CPU budgets and 712 exact device and record counts in 712
projected visits. All 21 held posts are preserved. The other
4,769 visits still lack a budget.
