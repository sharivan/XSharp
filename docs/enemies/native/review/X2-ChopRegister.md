# X2 Chop Register, event 08

Static review used the supplied X2 image with SHA-1
`637079014421563283CDED6AEAA0604597B2E33C` and the existing
`x2/08-chop-register` descriptor. Stage 05 in the supplied level sandbox
places event 47 at (3704, 392). The arena uses absolute coordinates.

- $29:8000–8172 waits for player X >= 3616. Opening includes the 126-tick
  delay, scale ramp to 72, braking, angular alignment and 63-tick hold.
- $29:8173–83A0 selects a vertical pass with horizontal charge, an aimed
  dash or a slash. $06:C101 chooses from the RNG low nibble twice, then the
  third decision forces the slash without a draw. The slash requests cue 74.
  The routine creates no separate hostile projectile.
- $29:8400–8533 and $29:8717–881F control spin, aiming and arena bounds.
  The implementation reuses X2Cx4Geometry for heading and velocity.
- $29:8534–8716 samples seven depths from $06:C0EE. The inner four use
  weapon row 6 at $06:F4EE. The outer three reflect and deal contact damage
  2. The active body starts with 32 HP. $29:83A1 and $08:E10B drive the
  255-tick death sequence, with sound and visual gates every 16 and 8 ticks.

The renderer uses the supplied diagnostic palette and three atlas poses.
The floating-point projection of Cx4 command 2D and the use of the engine
frame counter for the two native counters need live calibration. The pivot
is the engine origin. It retains native fractional motion, while the seven
projected collision samples use integer offsets. Shared engine effects and
hit feedback approximate native allocation and palette flashes. The room
lock, player lock, stage completion and already-cleared event substitution
remain outside this actor. A direct break before activation uses ordinary
engine cleanup.

`X2ChopRegisterReviewTests` checks entry, adjacent opening transitions,
collision regions, weapon responses, all three attacks and RNG consumption.
`ChopRegisterControlsOwnPoseDamageAndDelayedRemoval` checks the actor bridge,
pose, effect count, absence of shots and delayed removal. These are focused
regressions. No live scene or frame parity was measured.
