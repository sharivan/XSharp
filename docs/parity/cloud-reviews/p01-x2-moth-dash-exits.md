# P01 · X2 dash exits and firing duration

The [air dash](../native-code/x2/x2-air-dash.md) release at $08:9D6D
enters recovery before $B930. The steering and timeout exits at
$08:9E10 request fall before $B957. Both leave the firing countdown
untouched. Intermediate recovery visits still consume it. Fall entry
at $08:98BA consumes bit 2 of +$87 and selects row $4F while the shot
is still active. A new accepted firing pose replaces this row.
The ground dash jump request at $08:9CCC also bypasses the countdown.

The charged Speed Burner leaves $5E with the outgoing dash cell and
its remaining ticks. Recovery initializes with a new movement clock,
which cannot reconstruct the lifetime of an interrupted startup cell.

Seven of eight new tests failed before the change. The fourth-movement
reversal already held two ticks. Other reversals, steering, timeout and
jump preparation exposed the lost ticks. The focused run passed all
647 tests including neighboring special weapons, armor and movement.

In the complete unassisted Burner run, all five player image differences
are gone. The two armor followers also lose ten image differences and
fourteen pending-bit differences. The observable player images agree at
609 of 609 states in Burner, 729 of 729 in Neons and 569 of 569 in Slope
Jumps. There are 189 unavailable player images in each opening capture.
All 797, 917 and 568 transitions agree. A charge particle position and
incomplete actor comparisons remain open in Burner.
