# Wire Sponge seeds and lightning

Static inspection of X2 USA, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
The actor body is event $23. The projectile dispatcher $03:D5C9 selects
handlers by subtype. Its group $3E animation selectors also serve the
small-slot children. This review excludes the four hook roles.

## Seed and stem

* $04:A455 allocates projectile $10/08 at (body X, body Y − 32), clears
  the stem pointer and increments $7F:CD92 only after success.
* $03:DA27 selects row 3 during the update and clears it on return.
  $03:DA3B sets selector $26, HP 5, contact damage 2, gravity $40 and
  command $73. $04:81C1 uses a speed of $0600, tests 45° and performs
  five bisection steps if needed. The input height is clamped to 255 on
  the upward side before swapping bytes. The Q13 pair at $06:B332 is
  multiplied by 48 and shifted by eight. No random number is consumed.
* $03:DAA6 integrates on the launch update. The fall cap of $0800 is
  applied after displacement. $06:DF3D has two 4 × 4 half extents, with
  terrain inset 2. A ceiling contact clears vertical speed and stays in
  flight. Other impacts select floor, left wall, right wall in order.
  The corresponding orientation offsets are $00, $20 and $60.
* $03:DB13 requests a small $1F/08 actor on the following update. This
  update has no player or weapon pass. $03:EFFC/$03:F009 chains indices
  0, 1 and 2, with index 2 stationary. The tip requests weapon collision
  only once it is following its support. $03:DB51 checks the player
  first, then $08:D79A. $06:F3A4 row 3 points to $06:F4C8. A normal
  shot deals 3, a semi-charged shot deals 5 and Crystal Hunter reflects.
* $08:DD6A quantizes the vector to the player into 32 sectors. Clearing
  bit 0 leaves 16 orientations. Each moving part turns by one sector
  relative to the next support, using its current orientation on an
  exact match. $06:DF78 and $06:EA59 share asymmetric anchor offsets and
  flips. Tip selectors are $2F..33 and stem selectors are $2A..2E.
  $03:F087 updates links from tip towards base. Offsets are subtracted
  once for the new orientation and once for the supporting part.
* $7F:CD94 equal to 1 cancels a seed. The same chain cleanup runs at
  zero tip HP. $03:F146 passes removal along the stem and $03:F159
  decrements the seed count at the last link. The controller folds
  links into the projectile, preserving a single active-seed count
  through growth. The host reserves the small slots individually.

If no segment can be allocated, the controller removes the unsupported
tip. A partial chain treats the final allocated link as the base. This
is a safe allocation policy. Native exhaustion and the case where a
support is allocated in an earlier slot still need live scheduling checks.

## Storm, lightning and charge effects

| Native role | Routine | Selector | Clock and contact |
| --- | --- | --- | --- |
| $10/0A, storm | $03:DC43 | $24 | Initial bolt, Y − 82 |
| $10/0E, lightning | $03:DCEE | $24 | Side bolts, Y − 34 |
| $1F/0A, flash | $03:F166 | $25 | 26 advances before removal, no hitbox |
| $1F/0C, aura | $03:F19A | $28 | Follows the live owner while $7F:CD94 equals 2 |

Both bolt handlers alternate palette bits $0C and $0A, starting at $0C.
They sample the previous animation flag as a byte offset into $06:DF4C,
then advance and draw. The ten active updates use X radius 8, center Y
from −112 through 32 in steps of 16 and Y radii 16, 32, 48, 64, 80,
96, 80, 64, 48, 32. Contact damage is 2. The terminal flag removes
the bolt before another hit. The $10/0C handler at $03:DC9D has its own
selector $29 and separate box. Neither reviewed bolt request uses it.

Charge, flash and bolt cues $74, $29 and $2B belong to the body. The
projectile returns only the seed cue $73. $04:A619 stores 600 in the
boost counter. $04:9C94 tests the counter before decrementing, so the
last decrement to zero still keeps the aura on that update.

## Checks

`X2WireSpongeProjectileTests` exercises the launch vector, same-tick
movement, growth, limited slots, weapon response, both bolts, flash and
boost lifetime. Set `XSHARP_TEST_ROM_X2` to run the revision-specific
checks against the local image. They verify source spans, every damage
column and all ten bolt descriptors. Actual graphics, contact order
between competing slots, controller input and whole-scene parity have
not been compared against a recorded fight here.
