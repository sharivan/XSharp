# P02. Ordinary Frost Shield release

The final $01:A672 dispatch at routine $0A clears the weapon
header. There is no movement, terrain, animation or drawing
service on this visit. The CPU fixture returns 364 cycles on
a page boundary and 394 on an ordinary weapon slot. This
holds after flight, falling, growth and recoil, with either
state of the damage inhibit. The managed test checks the
aligned control and all nine slots.

The [Crablaster first pass build](p02-x3-crablaster-first-pass.md)
had no estimate at 811. The first weapon there releases its
slot while the next one continues falling. The new projection
matches 246,140 CPU cycles, 9,094 device cycles and 17 records.
Another release at 4377 still has an unpriced rotor removal.

The 737 previous estimates and all 21 held posts remain
unchanged. There are 736 exact CPU totals and 738 exact
device and record totals. Two CPU deficits remain and 4,743
of 5,481 visits still lack an estimate.
