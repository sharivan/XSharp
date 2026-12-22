# Toxic Seahorse on X3 stage 04

The [X3 module](../../../../XSharp.Bosses.X3/Module.cs) binds the ordinary
body event `$57/00` at (6304,1152). The [room study](../../encounters/X3-ToxicSeahorse.md)
identifies the door and camera handoff. Closing the door admits the boss.
The [body controller](../X3-ToxicSeahorse.md) controls its descent, 32 HP
introduction, jumps, single and paired shots, liquid movement and defeat.
The stage 12 teleporter still needs a separate selector before the rematch
can be enabled.

## Source and integration evidence

- [Art](Art.md) and [export recipe](runtime-art.json) describe the static
  tile page and pose-specific transfers. The two packaged atlases contain
  42 body poses and ten shot and effect frames. The extractor checks tile
  indices against the supplied revision. The fight loads packaged assets.
- [Palette](Palette.md) covers the liquid and restoration transitions.
  [Contact](Contact.md) covers receivers and weapon interactions.
- [Acid projectiles](Projectile.md) and [effects](Effects.md) describe the
  children, slot allocation and impact processing. A buster shot can hit
  an orb before reaching the body. The regression checks that a normal
  shot debits the orb by three HP, capped at its remaining health, while
  both copies of the boss HP stay unchanged.

## Packaged regression

[LevelSmoke](../../../../tests/XSharp.LevelSmoke/ToxicSeahorseSmoke.cs)
runs from checkpoint 2 with `--toxic-seahorse` in
[Test-Regressions](../../../../tools/Test-Regressions.ps1). It crosses the
door, checks the camera at (6144,1024), verifies the health fill and
restores a mid-jump save to compare 55 subsequent updates. It uses
GodMode during combat, selected random seeds and placed buster shots
to reach the branches below. Frame numbers count test updates from the
fixture start. They are local observations, unsuitable as ROM timing targets.

| Event | Observed update |
| --- | ---: |
| Admission and first descent | 295 and 296 |
| Health fill and combat handoff | 411 and 477 |
| Single and paired attacks | 565 and 3026 |
| Dissolve, hidden placement, return and palette restoration start | 3155, 3321, 3441 and 3479 |
| Lethal hit and single victory notification | 5256 and 5859 |

The current fixture records 21 interceptions with ordinary allocation and
17 with original slots. Both routes report a single victory on update 5859.
The [slot and contact study](Projectile.md#slot-order-and-fractional-contact)
explains the four differences. This test checks the consequences of
each interception independently of the total. It also checks both palette
transitions over 116 updates each.

## Remaining checks

The group `$17` spray still needs artwork. Frozen fragments need their
alternate palette. Review the remaining weapon and vehicle responses,
effect pressure, native slot ordering, random draws and defeat presentation.
Full parity requires a comparison of X, camera, visible and hidden entities
and the remaining game state on every frame of an original recording.
