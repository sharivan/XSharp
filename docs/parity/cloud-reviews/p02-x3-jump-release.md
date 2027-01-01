# P02. The first fall with the shield arm occupied

The [carried rise](p02-x3-carried-rise.md) still excluded a
jump released while ice fragments held the arm. At $01:BD2A
the parent tests their count before the effects pass. For a
nonempty count it occupies the slot for 220 cycles without a
late scan or a sprite. One and four fragments take the same
path. Zero advances the phase and takes 258 cycles. The
fragment image 12 has one small component at vertical offset
−4. Its row and the three falling pose sheets add 5,632
checks across both clip edges and all mirror combinations.

At $04:84B0 jump release resets vertical velocity before
gravity. Steering runs twice but the second indexed dispatch
is bypassed. The airborne entry costs 32 cycles less facing
right at $04:AF79. The complete action, including motion and
animation, costs 7,698 cycles left and 7,702 right for both
tested horizontal speeds. Tests also reject a second release
after the first fall.

All five previously unpriced visits 4138–4142 match the
independent CPU and CX4 budgets and record counts. The last
has 248,788 CPU cycles, 9,951 device cycles and 14 records.
All 811 previous estimates and 21 held posts are unchanged.
Of 5,481 visits, 814 match CPU and 816 match device work and
record count. Two CPU deficits and 4,665 unpriced visits remain.
