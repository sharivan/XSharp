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

## Projection and room ownership

The diagnostic atlas repeated the grip across the blade. $29:8534 requests
Cx4 command 08 instead. The build validates the 73 records and 45 vertices
from $28:E000 against the [reviewed geometry](../../../parity/native-cx4-inputs/x2.json)
and writes their normalized representation under `obj`. The renderer rotates,
scales and projects the segments into two bitplanes using a 96×96 surface.
$29:85CE anchors it at the transformed Z = −128 reference. The normal and
hit palettes follow $06:C13F and $06:C147. The atlas remains available to
the editor and builds that lack the optional source.

$29:8041..8067 requests the viewport at (3584, 280) after the entry gate.
The encounter preserves any pending destination and holds input through the
opening. $29:8160..816C releases input. Victory releases both Y bounds and
the far X bound at $29:83DF..83EE after all 255 destruction visits. An
abandoned encounter restores the approach unless a later owner replaced it.

## Display and final item

The camera test at `$29:85F1` sets the main screen to `$17` while the
projected center is in range. Out of range and on the final death update
the same screen is `$13`. The extra bit enables the CX4 background.
The automatic world layer draws the projection above the room tiles.
Barrier Attacker uses a separate mechanism. Its initializer at
`$03:A86E` sets OBJ priority 3 in both directions.

On the last of the 255 destruction visits, the shared effect runs before
the room bounds are restored. `$29:83F5` then uses row one of `$08:DFF5`.
It draws once even with a full item bank. The successful allocation takes
the integer coordinates of the projected center and the two fractions
already in the chosen slot.

| Low byte | Item |
| --- | --- |
| 0–59 | Small health |
| 60–144 | Large health |
| 145–194 | Small weapon energy |
| 195–239 | Large weapon energy |
| 240–255 | Extra life |

`test_x2_bank29_chop.py` exercises the original dispatcher for all 256
values with a free and a full bank. `X2ChopRegisterRoomTests` checks the
order of the restored bounds, final draw, item and actor removal.

`X2ChopRegisterReviewTests` checks entry, adjacent opening transitions,
collision regions, weapon responses, all three attacks and RNG consumption.
`ChopRegisterControlsOwnPoseDamageAndDelayedRemoval` checks the actor bridge,
pose, effect count, absence of shots and delayed removal. `X2ChopRegisterRoomTests` compares four
projected poses against the independent CPU model, checks the runtime color
runs and exercises both room-control paths. The collision samples still use
the existing floating-point projection. Exact CX4 overlap with individual sprites,
hit feedback and event substitution after a clear require
further comparison. No live scene or frame parity was measured.
