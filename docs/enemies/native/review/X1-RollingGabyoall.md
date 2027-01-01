# X1 Rolling Gabyoall (event $4F)

Source review uses the local X1 USA revision identified by the existing
`x1/4f-rolling-gabyoall` packet and `RollingGabyoall.animations.json`.

- `$87:D179` and `$87:D30A` compare integer X words. The forty-tick
  decision latches the side. The next dispatch at `$87:D1E9` selects
  the transformation and applies its speed without moving.
- After horizontal motion at `$82:823E`, `$87:D368` compares the integer
  coordinate against the saved origin and reverses at 48 pixels on either
  side. It leaves the fraction untouched. For example, from X=100 the
  leftward step to 52.75 already turns, with +192/256 stored for the next step.
- `$87:D11E..D164` gives bit 4 priority when choosing the collider. Bit 5
  skips player contact. Both bits together skip the weapon check as well.
  Script 2's `$22` retains shot reflection in the host. Script 1's `$31`
  ignores shots for five updates. No projectile launch appears in this dispatch.

The `X1RollingGabyoall` integration tests exercise integer and fractional
boundaries, stored velocity, direction, decision timing, animation, contact
boxes and shot responses using the existing headless fixture. This review
does not establish weapon damage table equivalence, native collision order,
slot lifetime, visual fidelity or whole-scene parity.

## Stage 04 graphics, B309

The [transfer review](../../../parity/cloud-reviews/b309-factory-colors.md)
identifies palette $0026 and two runs from the start of resource $15.
The stage package test now counts all eight poses at each of the seven
placements facing both ways. The texture test verifies the assembled
colors and transparency against an independent digest. This leaves the
$4C emitter, its falling drops and normal camera transitions to check.
