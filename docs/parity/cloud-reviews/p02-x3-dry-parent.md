# X3 dry shield before and after receiver contact

The [fall checks](p02-x3-unarmed-fall.md) left two dry shield
dispatches open. The initial case uses routine 2. A lethal receiver
can set routine 6 before the same visit's deferred weapon pass. Its
extra work at $01:BCFE restores phase four and leaves the routine
unchanged. The 254 clocks recur on every subsequent dry scan.

The isolated controls compare both directions with two consecutive
images. The routine 2 body costs 3,324 clocks before the draw window
when facing left and 3,356 when facing right. Both visits in routine
6 add 254, including the second one. All four paths scan once and
read the muzzle once.

The first phase-four scan still sees a lock inherited at allocation.
Treating that lock as zero added 2,522 and 2,468 collision clocks at
2804 and 4617. Those entries remain open here. The other visits add
447 exact CPU, device and record totals, including 3935 with feedback
on the same visit. All 3,870 earlier matches and 21 holds are unchanged.
Of 5,481 ordinary visits 4,317 match and 1,164 remain unpriced.
