# X1 Missile damage and first strip

The [retained event 46 source](../missile-controller-source.json) selects
32 HP and damage row 3 at 86:EFD7. Column 17 deals zero damage. Columns
1, 2, 4 and 28 deal 2, 4, 32 and 16 respectively. The preparation path
at 87:BCD2 loads six ticks before the first pair of explosions.

`X1MissileReviewLethalColumnStartsOnlyOneStripCountdown` exercises the
receiver through `Sprite.Hurt`, including repeated contacts during
destruction. The integration check covers HP, phase, motion, visibility
and the first pair of effects. The existing controller matched these
source rules on inspection. Live weapon collision order and the precise
subtype 05 visual remain outside this check.
