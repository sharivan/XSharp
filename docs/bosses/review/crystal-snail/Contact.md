# Crystal Snail contact and terrain

## X2 USA actor $1D

The USA revision has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
The behavior dispatch at $07:B5E5 precedes both pairs of contact calls.
The following details refine the [room review](../../encounters/X2-CrystalSnail.md).

- $07:B5E8 issues `REP #$20` before `BIT $39`. The overflow flag sees **bit 6
  of $3A** in this 16-bit operation. The sheltered state selects $06:C614.
  An open shell selects $06:C628. The actor's facing is independent.
- $07:B5F8 skips the shell pair for a detached body. Otherwise $08:D752
  checks player contact, then $08:D79A scans for the first eligible weapon
  on row 0. Reflection through $08:DB7D sets the flag tested at $07:B606,
  starting the five-turn push. $07:BD97 moves the actor one pixel away from
  the player, going left at equality. Player contact alone never sets the push.
- $07:B60C omits the exposed receiver while sheltered. $07:C007 consumes
  the two-point ejection impact before the second contact pair. A nonzero
  result skips that pair. Ordinary hits use row 7. During the hurt countdown
  row 5 still accepts columns $04 and $1D for eight and one HP respectively.
- $08:D865 tests inclusive integer edges. $11 bit 6 mirrors horizontal
  offsets. $07:B69A applies the new facing from $39 after the terrain
  sweep, so a turn uses the old facing for contact. Both receivers use the
  same four-point player damage from $07:B43F.

The five-byte combat records are followed by the terrain records used
when the respective descriptor remains selected at the end of the turn.
All table dimensions below are half extents in pixels. Signed center
offsets assume a left-facing body.

| Address | Purpose | Center | Combat | Terrain | Vertical inset for side probes |
| --- | --- | --- | --- | --- | --- |
| $06:C60A | Entry shell | (0,0) | 12 × 16 | 18 × 17 | 5 |
| $06:C614 | Sheltered | (0,0) | 12 × 16 | 18 × 22 | 5 |
| $06:C61E | Exposed | (-3,4) | 12 × 18 | 18 × 22 | 5 |
| $06:C628 | Attached shell while open | (6,-4) | 11 × 16 | Replaced by C61E before sweep | — |

$08:DA9B uses the two-byte offsets at $06:F3A4 for 38 weapon columns.
Row 0 at $06:F456 always reflects. Row 7 at $06:F514 accepts three HP
from column $0D and four from $16. Only those two columns dislodge the
shell after acceptance ($07:B67A). Column $09 also deals three HP
without dislodging it. Column $07 reflects on all three rows.

## Foreground and timing

- $07:B469 suppresses $08:CD5E until the countdown at $07:B4CF expires.
  The first sweep occurs on movement 30. The velocity high byte reaches
  zero through braking at $07:B4D5 before touching the floor.
- $08:CE4C selects the side from the integer origin change. $08:CD8D
  uses vertical speed for an unchanged integer Y. $08:CDE2 suppresses
  four extra pixels of floor reach while +$2F is nonzero. $07:B443 sets
  this flag during entry. $07:B87E sets it on each dive dispatch, even on
  a transition to opening. $08:D242 clears it on floor correction.
- Floor correction preserves the two subpixel bytes and incident speed.
  $07:B5AE reverses that speed, subtracts three, then applies gravity on
  the first four contacts. The fifth clears +$2F and starts the pause.
  $07:BE83 switches to the taller exposed terrain descriptor on emergence.

`X2CrystalSnailTerrainTests` reads both foreground packages, including
the left-hand $3D door in stage 06 and the deeper roof in stage 12. With
tick zero at admission and no wait, projected bounce cues are at ticks
386, 414, 438, 458 and 474. The floor correction places the body at
page-relative Y 174 during the bounce and 169 after emergence.
`X2CrystalSnailContactTests` checks the two facing directions, exposed
and protected receivers, the table offsets and all 114 weapon responses
when `XSHARP_TEST_ROM_X2` is supplied. These are static source and
controller checks. The timing is calculated from a fixed frame phase.
A live movie still needs to verify absolute dispatch order, rendered
alignment and the overlap of multiple player weapons.
