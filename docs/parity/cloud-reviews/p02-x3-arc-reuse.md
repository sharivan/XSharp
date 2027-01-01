# P02. A projectile page with two owners in one visit

The projectile pass precedes the enemy pass. An ordinary
Earth Commander arc at routine 4 releases its page in 502
master cycles. A new arc on that page can be a later claim by
another commander. Count the old wrapper and release once,
clear the bit for the later search and require that search to
return the reclaimed bit. The newborn starts next time.
Other owner changes still fail admission.

A rotating arc can also outlive the body that supplied its
velocity. The first call binds segment two for 4,146 cycles
or 4,216 with the vertical flip. On the next call $04:ECC3
compares the cached facing before projecting both signed
speeds. The cleared parent ends the visit at $04:EC85 before
a tick or window check. The base cost is 1,826 cycles. A
turn adds 100 and negative X and Y add 8 and 40. The direct
CPU test crosses both variants, both directions, both cached
directions and all four sign paths. A segment change still
needs a separate path.

The [ground dash release build](p02-x3-dash-release.md)
left visit 841 unpriced. Two ordinary arcs retire and two
rotating arcs enter retirement at 1,974 cycles each. The
rotor and both rotating arcs give an occupied mask of $32.
The later volley receives $05, including the reclaimed page.
The resulting 268,604 CPU cycles, 7,970 device cycles and
16 records agree with the capture. The normal interrupt is
4,116 cycles away.

The previous 727 estimates and 21 held posts are unchanged.
This leaves 726 exact CPU totals and 728 exact device and
record totals in 728 projections. Two CPU deficits remain
and 4,753 visits have no budget.
