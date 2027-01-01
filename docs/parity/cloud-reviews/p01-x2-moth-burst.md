# P01 · Reploid flash and the six fragment slots

The arm contact left a depleted body in the early enemy pool. Its next
visit now draws the row-zero drop, reserves the flash and queues the
positioned cue. The following enemy visit releases the body and reserves
up to six fragments. Their small-object visits draw successive X and Y
velocities from the running generator. Gravity advances before motion.
Slot parity and the incremented counter decide which pieces request a
draw. The ordinary old-position check governs release.

## Controls

The earlier host ended on display 442. The new run reaches the flash
in `$1838` on 443 with seed `$79B9`. The six fragments take slots 2
through 7 on 444 and leave seed `$2F44`. Slots 2 through 6 retain the
old quarter-pixel Y fraction. The optional memory check follows every
pose, fraction, speed and counter. The source tests cover the seven
new scripts and all vertical clips of the six fragment frames.

All 804 CPU arrivals from display 189 through 456 agree in Neons.
Burner retains all 456 through 340. The guard wait expires next in
Neons. The two discarded posts and the second arm stock are later.
