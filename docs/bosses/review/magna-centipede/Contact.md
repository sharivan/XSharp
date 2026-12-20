# Magna Centipede contact and magnetic fan

Source: X2 USA, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
All addresses below are SNES bus addresses. Measurements are from static
code and the extracted foreground maps.

## Event $34

- `$04:AC0C–AC3C` selects the centered `$06:CEC8` descriptor. Combat radii
  are 11 and 20 pixels. Terrain uses 35 and 20, with 5 pixels of inset.
  `$04:ACAE` calls `$08:CD5E` before tail alignment and the weapon pass.
  The movement routines leave +$2F clear, so the ordinary four-pixel
  floor lookahead applies even while the boss crosses the room.
- Applying those probes to the packaged 05 room gives wall stops at
  X 7475 and 7628 and vertical stops at Y 1348 and 1467. The lower west
  doorway uses material $3D. The rematch room in 12 gives X 563 and 716
  and Y 1060 and 1211. Its west edge is material $3B throughout.
  These are geometry tests only. They do not exercise the rematch warp.
- `$06:F3A4` selects `$06:F4EE` for row 6 and `$06:F430` for row 5.
  Both reflect column $07. The hurt row still accepts $04 for 8 and
  $1D for 1. The two tail-breaking columns $1B and $20 deal 2 and 4
  respectively on the ordinary row.

## Projectile $14

`$04:B404` requests slots from the eight-object pool at $1318 in role
order 2, 1, 0. `$08:E2D4` copies only the integer coordinates. Initialization
at `$04:CE82` sets HP 2, contact 3, assembly $3F, animation $17 and
an 8 by 8 combat box. `$04:CF2B` calls player contact without a weapon scan.

`$06:E04D` places the three origins above, diagonally above and beside
the owner. `$06:E053` has four triplets selected by facing and inversion.
The first update initializes and admits the sprite to the draw list.
The next dispatch at `$04:CF37` tail-calls Cx4 projection at speed $400.
Movement starts on the following update. The tenth movement is the first
to steer, and the ninetieth movement is the last to steer. The shot then
continues straight. `$04:CFD5` targets the player's integer X plus -24,
0 or 24 according to role and the player's integer Y. The turn is four
units in a 512-unit circle. The two flip bits determine its sign. The
unsigned test at `$04:CF5C` suppresses turning for differences -5 through
+4 before masking the new heading. `$00:D859` admits relative coordinates
[-32,288) by [-16,240). A failed admission retires the projectile on
the next dispatch.

`X2MagnaCentipedeContactTests` checks the two packages and, when
`XSHARP_TEST_ROM_X2` is set, compares the revision, receiver rows, radii,
offsets and angles against the image. `X2MagnaCentipedeProjectileTests`
covers launch timing, steering, save continuity and retirement. No
frame-by-frame comparison against a live Cx4 capture is implied.
