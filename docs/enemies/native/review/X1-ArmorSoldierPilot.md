# X1 Armor Soldier on foot

The explicit pilot and the soldier whose armor was taken share state `14` in
`ArmorSoldier.cs`. The source record in `docs/objects/x1-ride-armor-source.json`
pins the X1 USA revision. At `83:C9E6` the gunner selects script `1B` and calls
`83:CB05` on attack entry, including the update when the recovery counter
expires. The unsigned integer X comparison faces right on equality. The shot
allocation in `83:CA02..CA34` copies integer coordinates with offsets of
19 pixels toward the target and 7 pixels up. Previously a fractional origin
carried into the shot and a same-pixel target could be treated as farther left.

The assembly 4F sidecar for the pilot gives eight updates before the fire flag
is tested on update 9. The end flag starts recovery on update 17. The next
attack begins on update 77 and fires on update 85. Tests count controller
updates from entry, with the target moving across the soldier during windup.

Projectile 15 initializes horizontal velocity to signed `0300` before moving
on its next update (`81:B379..B3D8`). The referenced X1 USA collision record
at `86:C2CD` has half extents 5 and 4. The old implementation delayed stored
velocity until movement and used the 8 by 8 art size for both bounds. The
regression checks the 10 by 8 collision box separately from frame 55.

These controller checks do not establish viewport culling, exhausted projectile
slots, hit ordering, or movie parity. The one-frame projectile loop does not
distinguish an advancing animation clock from a held pose visually.
