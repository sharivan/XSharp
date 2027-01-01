# X3 detached ice hits a flying Earth Commander

The [two waits](p02-x3-two-ice-waits.md) follow an earlier contact.
At 3191 the parent delays the weapon pass. The rotor misses and the
moving body reaches the old child position. The first scan ends at
$04:CEDC and the feedback routine calls the pair a second time at
$04:D784. Both charges are separate. The repeated pair returns
penetrations of −2 and +2. Feedback compares their magnitudes with
the two radii from $06:BAD8. The CPU probes cross the 11 and 7 pixel
limits in both directions. The body takes 6,032 clocks outside motion,
animation and collisions. This includes 3,794 clocks of feedback.

The scan selects routine 6. The late weapon pass at $01:BCFE does
not decrement +$3A, move the ice or submit it. It sets the receiver
lock, makes four calls to $02:D9A8 and enters the shared wait. This
dispatch takes 14,552 clocks. Each search starts from the lowest
effect slot. Both pool exhaustion and an aligned direct page have
separate controls. The new fragments draw their velocities during
their own dispatches. A missing winner or a second hit remains
outside this projection.

Before the change the visit had no estimate. It now agrees on
245,490 CPU clocks, 5,104 device clocks and 11 records. The previous
3,702 estimates and 21 holds remain unchanged. Of 5,481 ordinary
visits 3,703 match on these three measures and 1,778 are unpriced.
This includes the separate destruction and release visits.
