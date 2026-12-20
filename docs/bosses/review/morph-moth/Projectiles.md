# Morph Moth projectiles and cocoon fragments

Measurements use the supplied X2 USA image, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. The body emits a request. `MorphMothShot` reserves a slot before creating the controller. Projectile $22 and $23 share eight main slots starting at $1318. Shell halves and dust use the forty small slots starting at $1818. A skipped allocation consumes no random draw.

## Cocoon scrap

- $03:B2D1 creates $22/00 at the cocoon's integer X and the integer Y plus the requested offset. $29:C7C5 initializes 3 HP, damage 2, receiver 3, centered radii (4, 4) and group $4F. One draw selects $0C through $0F.
- The first active visit to $29:C843 samples the **current** owner horizontal speed. It adds a random value from −512 through 511 and sets upward speed to a second draw from 512 through 1535. Both are in 1/256 pixels. The next visit subtracts 64 from upward speed before integration. Only this variant checks the camera bounds before motion.
- $03:AF45 creates $22/02 away from the cocoon. Two Cx4 command $13 projections use opposite headings on a 512-unit circle. Magnitude $C0 gives an offset in whole pixels. Magnitude $0800 gives speed in 1/256 pixels. $03:AFDD negates the second Y result to store upward velocity. The projectile travels **toward** the cocoon.
- $29:C879 checks inclusive integer overlap with the owner before movement. If the cocoon's scale is at least $0A00, subtract 4 on contact. Otherwise retire without reducing it. The maximum is 120 movement updates. Both retirement paths still run the collision and drawing pass on that update. The next slot visit releases the projectile.
- $29:C81E scans weapons before the player. Receiver 3 at $06:F4C8 is shared with Wire Sponge seeds. A lethal hit suppresses contact, requests the common explosion and sound $23, then releases the slot on its next visit.

## Adult scales and dust

$29:8DE9 creates $23/00 at the integer body position. $29:C8B0 selects group $69, script 0. The 10 × 10 projectile deals 2 damage, never scans weapons and travels downward by two pixels. $29:C8FE checks visibility first. Every sixteenth movement update attempts small effect $10/23 at the pre-move position.

$06:E87B maps the effect to group $69, script 1. Service $10 at $03:EBC3 looks for the terminal flag **before** advancing, then moves one pixel down and draws. The final pose appears on update 12. The next visit removes it.

## Split shell

$03:B23B requests two $37/02 actors with opposite facing and horizontal speeds of −128 and +128. $01:F068 uses descriptor $06:ED3C for group $4E, script 4, pose 9. $00:D919 applies gravity 8 before displacement. The draw gate at $01:F128 compares the post-increment counter with address bit 5. The first small slot draws on odd updates and the second on even updates. The slots can outlive the body’s transformation timer.

## Validation scope

`X2MorphMothProjectileTests` includes a source-dependent check of the four code ranges, all 38 resistance entries and the two small-effect descriptors. Deterministic tests cover draw order, fixed-point trajectories, overlap and scale thresholds, retirement, save continuity, dust timing and shell parity. These checks do not certify slot timing, palette uploads or whole-scene parity in a recorded playthrough.
