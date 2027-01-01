# X3 intact Crablaster struck by a shield

After the [projectile reservations](p02-x3-crab-reservations.md),
the enemy still finishes its current patrol, rest or volley visit
before checking for a hit. Preserve the owner's patrol timer through
the defeat transition. A lethal hit repeats the shield pair and skips
the later player pair. The feedback depends on the shield radius,
direction and penetration into the receiver.

The zero horizontal speed control failed at 3,282 clocks against 3,368.
At $04:CFB6 the unsigned weapon and receiver origins decide direction
before either hitbox offset. Equality takes the rightward path, which
costs 86 extra clocks. Moving the receiver six units to either side
distinguishes that comparison from one on the displaced centers.
The same decision applies to the rotor and Earth Commander.

Eight additional visits now match CPU and device clocks and record
counts. At 2837 those values are 221,068, 8,615 and 13. At 3139 they
are 154,886, 8,414 and 10. The 4,347 previous matches and all 21
holds remain unchanged. Of 5,481 ordinary visits 4,355 match and
1,126 remain unpriced.
