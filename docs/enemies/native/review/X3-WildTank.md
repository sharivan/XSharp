# Wild Tank, X3 event $1D

Reviewed the supplied X3 image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) against `x3/1d-wild-tank`, `projectile-review.md` and `native/projectile-source.json`. This is a functional controller review. No live capture or scene parity is claimed.

- $07:D011..D0E7 selects a buried ambush for placement 0 or an exposed tank for placement 1. $02:DA99 accepts integer horizontal offsets from -16 through +15. $07:D164 moves upward by 32 subpixels before checking the 80-tick timer. Selector $19 resolves outside the regular table at $3F:94CF with its end flag set, so the next update moves once more before stopping. The adapter keeps a valid body pose for that transition.
- $07:D19B..D2C7 and $07:D379..D3E7 drive the 60-update wait, half-pixel patrol, leading-edge probes, three-shot volley, 48-update reloads and two-pixel charge. Integer distance must be below 64 and fewer than two shells can be live when entering a new volley.
- $07:D276 stores horizontal speed $0200 or $FE00, and $07:D27C sets the timer to $46. On the first 69 visits to action 08, $07:D28D branches over both the support check and the movement call. Dust still uses the shared logic clock. Visit 70 increments the expired timer back to one and samples the leading tread. Clear terrain permits the first two-pixel step via $02:D7F3. An obstruction instead turns the tank and starts a 60-update wait. Later movement updates repeat the same probe.
- Assembly $29 at $3F:94D2 supplies the frame durations. Selector 04 enters the single launch event on update 24 and the final recoil pose on update 62. $07:D2C8 and $06:C10B select the mirrored muzzle. The three velocities at $06:D28F are used in reverse order, with one's complement for left shots.
- $04:F8DE..FB23 and $02:D7C2 advance projectile $0D. Gravity takes effect before motion. The launch pose lasts through update 14, the horizontal pose spans 15 through 26, the flipped launch pose spans 27 through 40 and the vertical pose follows. A planted shell waits for the owner's last recoil before its 127-update countdown and 16-update expiry phase.

With original slots enabled, the marker at `$07:D248` is consumed even if
`$07:D2C8` fails to allocate. A successful request keeps the record fractions
and initializes without movement. The next active pass integrates before
submission. `$04:F970` handles release separately. `X3EnemyVolleySlotTests`
checks a full pool, the last free record, launch pose, velocity and owner loss.

`X3WildTankReviewTests.cs` covers placement, emergence and distance boundaries, unsupported tread reversal, directional velocity and pose changes, all three launches, both charge directions through update 71, the pose during the delay, reversal at an unsupported edge, planting, timeout and owner removal. The additional tests below exercise the body and projectile together.

## Contact, shell return and removal

- $07:D0A0 tests visibility before motion. The tank continues dispatching outside the draw window while its +3C count is nonzero. $04:F8F0 increments it and $04:F970 decrements it at release. XSharp tracks shell references until removal. A culled shell frees its original slot on its next dispatch without debris.
- $06:C101 separates the body contact radii (14,17) from its weapon radii (16,17). The shell uses five paired records at $06:D25D. Its horizontal flight contact spans 46 pixels but its weapon target spans only 10. Landing uses a 12 by 26 box. Activation uses a 16 by 26 box. The next planted dispatch sets the tall contact record even when the pose stays still.
- $06:E31A selects receiver 04 for the tank. $04:F8F0 selects receiver 07 for the shell. The extractor records both 38-byte rows at $06:E5A9 and $06:E6D9. Shell response 80 reflects, zero ignores. $04:F9BE tests columns 1B, 09, 0F and 12 after a surviving hit while planted. Only 1B and 09 leave the default four HP shell alive.
- $04:FAA6 checks the owner even while counting down, except when changing to expiry. $04:FACA requires both integer distances below 16. It copies the shell flag into owner +39. $07:D0BD subtracts three HP on each body update before checking weapons until the tank dies or an ordinary shell clears that flag. Tests cover both outcomes, including the delayed defeat dispatch.
- $07:D3E8 groups emergence dust by $09CC modulo 16. $07:D312 uses the offsets at $06:C117 and upward speed 0050. $04:F970 and $07:D0F1 request selectors 0B through 10 via $02:D9C0, followed by an explosion. The tank also requests drop row zero. Tests check the existing assembly frames for both sets of fragments.

## Flight and terrain

- $04:F927 sets +2F. $04:F9AD integrates the accelerated velocity and tests the draw window before terrain. $04:FA06 invokes $04:C0F7 with the five-pixel radii and zero inset in the second record of each flight shape. $04:C17B therefore uses zero floor lookahead. $04:C117 falls through to the floor probe via a relative branch when vertical speed and the scratch flag are both zero.
- The side pass at $04:C1E5 tests the leading edge at the center, top and bottom. $04:C316 corrects the integer X. $04:C126 then tests the vertical axis at that corrected X. $04:C535 combines floor bit 2 with the side bits. $04:FA0E gives the floor priority even at a corner. The shell stops, moves down eight pixels, selects the short landing record and enters pose 23. A wall or ceiling alone selects detonation.
- $04:BE62 produces one-based coordinates within a cell. The slope handlers at $04:C627, C6AB, C719 and C78D only accept the central bottom sample. The quarter-tile families use two right shifts. The side and ceiling tables route those same materials to $04:C716. Flat and slope correction preserve the fractional position bytes.
- The shared two-axis path also covers the previous explicit second probes for De Voux, Meta Capsule shots and Notor Banger. Single-axis consumers keep their existing early-return behavior.

## Regression scope

The focused shell tests cover all twelve slope materials at pixel seven, adjacent ticks, a flat corner, a stationary vertical component, both walls, the ceiling and culling before correction. At the level 08 placement (1840, 928), the first shell reaches the opposite wall on flight update 49. The second lands on the spike floor on update 51. With empty initial fractions it plants at (1946.9375, 978.5). Reusing the first shell's original slot carries (0.625, 0.25) into launch and yields (1946.5625, 978.75) after the integer corrections. The muted map regression checks both configurations and the transition to the standing hitbox. These are XSharp integration results checked against the code and layout, without a live movie comparison.

Remaining gaps include conveyor motion, slope-base transitions, special body reaction 84, the alternating palette mask at $04:FB1A, live timing of sound and drops, and whole-scene comparison. The expiry countdown keeps the projectile visible while the original masks palette bits on alternate updates.
