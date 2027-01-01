# P02. Earth Commander rotation and ground motion

The two rotating projectiles read the owner's previous
velocity, a cached direction and the prior submission. The
active body costs 2,268 cycles plus 246 for that submission,
100 for a turn, 8 for negative X and 40 for negative Y.
At $04:ED17 a segment reload adds 1,820 cycles, or 1,790
when segment three wraps to zero. That wrap installs a
two-tick cell. Independent CPU tests cover both variants,
both cached facings and both submission states.

The two colliders are different. The upper projectile flips
the vertical offset of $D173. The lower projectile uses the
wider $D15F. The body separately probes terrain before and
after $02:D6F8. Its landing speed applies after the second
probe. The clock checks the resulting phase, velocity and
volley. Seventeen additional images of sheet 9 add 23,936
checks against the source across both clip edges and mirrors.

Compared with [reserve contact](p02-x3-reserve-contact.md),
all 29 previously unpriced visits from 4430 to 4458 now agree
on CPU cycles, device cycles and records. Visits 4382, 4385
and 4393 still encounter unpriced shatter pieces. All 830
prior estimates and 21 held posts remain unchanged. Of 5,481
visits, 857 match the CPU and 859 match the device and list
totals. Two CPU deficits and 4,622 unpriced visits remain.
