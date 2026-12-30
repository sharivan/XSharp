# B162 · Garakuta returning-piece contact in the compiled build

[Four different poses](b162-moth-scraps.md) provide a controlled test
of the report. In revision `b278f85d` the loose effects are harmless.
The linked shots deal one damage. Their left-facing public contact boxes
are 4, 16, 4 and 10 pixels left of the ROM centers respectively.

## A hit on one side and a miss on the other

Use the [same marker 112 controls](b162-moth-scraps.md#two-uses-of-each-pose)
and the second returner at visit 176, slot `$1358`, subtype 1.
The origin after movement is (3865,1757). Its `$06:DE30` center offset
in the left-facing case is (+8,−14). Both tests use a 12 by 28 player
box centered one pixel above the player anchor. The .NET test translates
the integer origin to (100,100), keeping every relative offset.

| X anchor | ROM player HP | Compiled piece overlap |
|---|---|---|
| (3873,1744) | 16 → 15 at $08:D9E9 | No |
| (3857,1744) | 16 | Yes |

The second row is a way to obtain a hitbox overlap outside the native
range. The compiled test checks the shape presented to collision and
the contact amount. It does not execute a full damage dispatch, camera
or invulnerability loop. There is no confirmed position for the R10
report, so this discrepancy alone cannot identify the reported actor.

## The two transforms

`GarakutaPiece.GetHitbox` reads the correct descriptor and applies
the facing sign to its X offset. `Entity.Hitbox` mirrors this local box
again when Direction differs from DefaultDirection, here RIGHT.
`Sprite.Hitbox` retains that result for these unrotated pieces. For the
left-facing controls the local X reproduces the ROM center. The public
X then lands on the opposite side.

| Subtype | Group $1F pose | Left local X | Left public X | Right local and public X | Center Y | Half size |
|---:|---:|---:|---:|---:|---:|---|
| 0 | 9 | +2 | −2 | −2 | −33 | (4,4) |
| 1 | 10 | +8 | −8 | −8 | −14 | (6,7) |
| 2 | 11 | +2 | −2 | −2 | −29 | (6,6) |
| 3 | 12 | +5 | −5 | −5 | −13 | (6,6) |

All eight instances keep `CheckTouchingEntities=true` and
`ContactDamage=1`. All four `X2EnemyDebris` instances select the same
sheet and corresponding logical frame with `CheckTouchingEntities=false`.

There is a second difference even with the centers aligned.
`Entity.IntersectsHitbox` uses the ordinary `Box.IsOverlaping` bounds.
The four exact summed edges around each compiled center miss, the
four points one pixel inward hit and the four one pixel outward miss.
The native descriptor check accepts the exact edges.

The [paired test](../../../tools/parity/test_x2_moth_scraps_managed.py)
evaluates those 12 offsets around each ROM center, then the center
and its horizontal reflection. The 112 comparisons include 35 native-only
hits and five compiled-only overlaps. Left-facing pieces account for all
five extra overlaps and 19 of the misses. A repair can check that the
local box uses the default orientation exactly once, then retest the
edge rule independently. These observations do not justify disabling
contact on either the returning pieces or the protected body.

## Repetition

Run `python tools/parity/test_x2_moth_scraps_managed.py -v`
with `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_B2_BUILD`.
The local .NET 9 projection of `b278f85d` excluded
`X3GravityWellLightTests.cs` after CS0103. The probe checks the
assembly and PDB identities and hashes each listed source file. It
uses the existing headless fixture, integer origins and the actual
piece and debris initializers. No visual or playthrough comparison is
inferred from a logical frame number.
