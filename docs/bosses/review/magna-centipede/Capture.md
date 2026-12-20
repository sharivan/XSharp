# Magna Centipede capture and drain

Static review of the supplied X2 USA image. Addresses below are SNES CPU addresses.

## Invisible roles

- The body enters the pull at $04:B097. $04:B317 saves a target 24 pixels behind and 43 above its origin, mirrored on the ceiling. Role 2 copies the player's integer position at $04:B22F. $04:B4EE requests Cx4 vector normalization ($0D, length $0400) each update. $04:B580 adds or subtracts the player's horizontal speed magnitude ($0A34, player +$5C) according to held input. Right wins on opposing input. $04:B538 publishes integer positions to the player.
- The helper decrements its 120-tick lifetime before checking arrival at $04:B547. The distance test is strictly less than eight. The body reads the arrival latch at $04:B00C before its own timeout. The host retains fractional motion on the helper and evaluates the latch next turn.
- $04:B5F4 starts the grip. $04:B620 uses the low nibble of the animation marker as a byte offset into $06:CEF6. Signed pairs at offsets 0, 2, 4 and 6 are (26, -43), (24, -43), (13, -47) and (-2, -34). Bit 4 suppresses the position write after detachment. $04:B668 counts any fresh button edge once per update. Escape requires 33 minus current HP edges before the 60th tick. The capture API suppresses ordinary movement without writing an unrelated input lock.
- $04:B714 requests role 3. $04:B299 starts with horizontal speed ±4, vertical speed zero. $00:D919 applies gravity of 64/256 before motion. $04:B2BB releases on any side or floor contact (player +$2B mask 7) or when the 60-tick countdown reaches zero, so at most 59 displacements occur. The host derives these contacts with flat arena probes while player physics is delegated.

## Cumulative drain

$04:B6A2 dispatches using the body counter +$39. Each restriction includes all preceding levels.

1. $04:B6EB repeatedly resets charge state and issues sound command 03. XSharp cancels the charge and its audio through player control.
2. $04:B6E6 writes 1 to $0A3F (player +$67). $08:B6EC and $08:B79F compare the outstanding shot count (+$35) against that limit. XSharp uses its buster count and active switch-blocking shots.
3. $04:B6D1 tests signed horizontal speed outside [-768, 768) subpixels. Writing 3 to $0A04 injects both side contacts, consumed together with ordinary tile contacts at $08:9436. This is asymmetric at exactly ±3 pixels.
4. $04:B6BD clamps upward speeds of at least 1280 subpixels to 896. Downward motion is unaffected.

The active boss supplies the cumulative count. Defeat and removal immediately stop the restrictions. No player snapshot field, inventory, shared buster or physics profile changes are needed.

## Evidence limits

`X2MagnaCentipedeCaptureTests` covers the motion helpers and `LadderGapPhysicsTests.MagnaCentipede*` covers the speed boundaries. See `X2MagnaCentipedeControlTests` for the body clock, escape, drain pulse and throw requests. The host uses the existing hurt image and capture policy. Cx4 rounding, grip flicker, the original full-screen pulse, special-weapon slot accounting and the exact order of helper/player collision ticks still require live reference comparison. The helper state resides on the boss and does not model separate SNES allocator failure.
