# P02. Large health reserve countdown

A full-health pickup that adds two units without filling the
reserve leaves its actor for four visits. The negative
duration counter in BigHealthRecover records the remaining
delay. At $01:D921 phase 6 mode 6 the item can retain its
falling velocity but neither moves nor checks terrain again.
It runs the lifetime check, hides, and releases the slot on
the last visit. The admission clock uses X3HealthItemClock
once per visit and checks the actor identity, position and
counter before accepting a survivor.

For example, the independent CPU at 2864–2867 spends 412
cycles per lifetime check plus 794, 794, 794 and 1,618 in
the item body. The [jump release](p02-x3-jump-release.md)
build had no estimate at 2864. It now matches 209,222 CPU
cycles, 7,872 device cycles and 13 records.

The eleven additional complete budgets include two full
countdowns at 1660–1663 and 2499–2502. The previous 816
totals and all 21 held posts are unchanged. Of 5,481 visits,
825 match CPU work and 827 match device work and record
counts. Two CPU deficits and 4,654 unpriced visits remain.
