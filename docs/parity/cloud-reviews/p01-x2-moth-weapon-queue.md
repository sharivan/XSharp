# P01 · X2 Crystal Hunter and the early weapon queue

The [Crystal Hunter controller](../native-code/x2/x2-crystal-hunter.md)
exposes the weapon's actual phase, velocity, animation, contact gate and
receiver. A pending impact requests routine $06. A capture request
selects $08/00 before the next dispatcher sets $08/02. The comparison
resolves the captive by its managed identity and unique enemy slot. It
checks the floor bit and expiry once attached. Missing and conflicting
owners stay unresolved.

Mapping $07 exposed **48 order differences** in the supplemental CPU
observations in Burner. The first was on 446 between the crystal in
$10D8 and dash smoke in $1838. Both select queue zero. $08:B87E clears
the weapon selector on reservation and $02:B06B clears it for the
charged Speed Burner. The original slot owner now supplies the early
weapon submission order to both, before the small effects. The usual
fallback remains in force without an owned slot or with the slot limit
disabled. The ordinary flame does not take the aura's selector.

The two allocation orders first failed against both the missing selector
and the inverted smoke order. An ordinary flame control passed. The
three new comparison cases first lacked a weapon owner or measurements.
The expanded comparison suite passed 390 tests.

In Burner all 225 weapon observations match. They include 89 crystal
positions, velocities, contact gates and animations, 87 captive links
and substates, and 86 attached floor and expiry samples. All 222 visible
weapon selectors and map priorities agree. The 6,380 occupied actor
observations now have matching owners and selectors. There are 48,531
matching fields, no differing fields and 804 unavailable fields.
All 797 transitions, 2,593 direct and 809 supplemental order pairs match.
This does not establish whole-scene parity.

The corrected selection passed 902 xUnit tests. Neons matches 7,690
occupied observations and 62,737 comparable fields. Slope Jumps
matches 5,767 occupied observations and 56,451 comparable fields.
Their 917 and 568 gameplay transitions agree. The unresolved order
counts are seven and three respectively.
