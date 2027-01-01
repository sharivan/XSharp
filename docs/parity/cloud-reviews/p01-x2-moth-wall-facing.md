# P01 · X2 slide facing across the kick

A slide can turn its pose away from the wall on the same dispatch that
requests the kick. The pose flag was correct while the saved direction
+$69 still pointed at the wall. This occurred on Neons display 589 and
Burner displays 528–529.

$08:9BF9 stores the wall side XOR the advanced animation's turn bit in
+$69 before updating +$11. The kick initializer at $08:9AA9 restores
the retained wall side from +$4F. Weapon selection now keeps the
direction returned by movement when it has no turn of its own.

All four mirrored cases in X2WallFacingTests failed before the change
and passed afterward, with the jump pressed either on the turn or one
visit later. The direction matched in all 1,338 states checked by
X2RuntimeReadyTests across both entrances. These checks cover player
state through both retained displays and leave scene validation open.
