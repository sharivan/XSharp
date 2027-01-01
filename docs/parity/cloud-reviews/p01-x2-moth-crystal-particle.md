# P01 · X2 charge particle after a Crystal Hunter contact

The settled weapon at $01:8F8E can correct either axis after X's gun
request. The effect dispatcher follows the weapon dispatcher. Its
$2A:C1C5 samples X before terrain correction. With early player physics,
the gun and particle therefore share the requested position only until
a weapon moves X. Keep the crystal's actual displacement for the particle,
reset it on the next player visit and leave the gun origin unchanged.
The effect keeps the fractions belonging to its own slot. Held updates
continue to sample X's current position.

Four signed push cases first failed against the previous controller.
The non-contact control passed. All five and the surrounding selection
passed together in 545 tests. The checks include the particle's next
read, a later terrain adjustment and the original shared-slot allocator.

Burner at 439 first showed the one-pixel difference. The request was
(732.453125, 857.57421875). The settled block pushed X one pixel up.
The particle in $0B48 now reads (732, 856), while the gun keeps the
request. The pool agrees on all 359 comparable positions, up from 358.
All 797 gameplay transitions and the 2,038 direct and 727 supplemental
order comparisons still agree. This corrects the one measurable actor
field difference. Shield occupancy and unmapped weapon and scenery
selectors are separate work.

The Neons and Slope Jumps unassisted traces were byte-identical to
their pre-change controls. Their 917 and 568 gameplay transitions
still match. Seven and three order pairs remain unobserved.
