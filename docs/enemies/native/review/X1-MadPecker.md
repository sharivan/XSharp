# X1 Mad Pecker (object 1E)

The supplied X1 USA image matches the SHA-1 and all three Mad Pecker span
hashes in [x1-direct-ai-source.json](../x1-direct-ai-source.json).
This corrects the retry interval in the [earlier review](../x1-direct-ai-ports.md).

In mode 6 the nonzero choice at `$82:A918` branches back to `$82:A906`.
Reloading 60 reaches the same decrement at `$82:A90A` as an ineligible
update. The counter therefore ends at 59. The branch neither advances
animation twice nor consumes a second RNG draw. While eligibility holds,
the next decision is 59 updates later. In contrast, allocation failure
and a successful spit leave 60 on entry to mode 6.

`X1MadPeckerReviewTests` checks the population boundary, allocation failure,
both rejecting choice groups, draw count and the following successful retry.
`MadPeckerHoldsCreeperUntilTheFirstReleaseFlag` checks both facing directions,
63/64-pixel range, allocation on attack tick 18 and the original animation
flag on tick 31. It observes the child before its own movement update.
These are static-source expectations. Original slot pressure, destruction
order, live rendering and frame-by-frame scene parity remain unverified.
