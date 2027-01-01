# P01 · X2 Speed Burner aura before floor correction

The [charged aura](../native-code/x2/x2-pool-f90d-17.md) copies X at
$02:B10C before terrain correction. The dash is a scene-controlled
motion, so the regular gun socket does not mark it as integrated.
Use the requested displacement during an early-physics dash. Keep
the current origin when player physics follows weapons or the player
is held. The moving waterline and bubble emission follow the same
point as the aura, retaining the separate tile test.

The first probe failed on all three displaced early-physics cases.
The zero displacement and late-physics controls passed. The final
five cases and adjacent tests passed in a selection of 810 xUnit
tests. Two scene checks failed before identifying the charged actor.
The ordinary weapon control passed. The scene suite passed 387 tests.

Burner at 608 requested Y 599.79296875 and finished at 591.79296875.
The slot retains its own fraction, so the aura now copies Y 599.0625.
The dash still ends with five counts remaining. Across 136 occupied
observations the routine, position, facing, draw bit, contact gate,
image, flags, timer and script all agree. This includes the held
interval and both pending releases. Map priority agrees on 134
visible visits. The separate draw queue selector is still unknown.

All 797 transitions and 2,230 direct plus 735 supplemental order pairs
agree. The newly measured fields leave 89 weapon observations for
Crystal Hunter. The comparison only selects the charged weapon.
