# X2 Bar Waying

The supplied X2 revision `637079014421563283CDED6AEAA0604597B2E33C` and the event 1B entry in `conversion-progress.json` identify the common body and its linked extension. This review uses the existing atlas. The animation selector is 2B from $06:A381, independent of the art recipe's sheet number.

* $04:94C4..9583 dispatches the patrol and watch placements, copies orientation, loads 21 HP and contact damage 2, then runs a one-update initial decision followed by 16-update intervals. The high bit reverses the support offset. Only the deployment branch creates the linked tip. Unsupported map variants remain idle.
* $04:9584..964C tests the strict 112-pixel watch distance, integrates a one-pixel horizontal step and probes both supports at plus and minus 18. $04:9892..98C4 uses signed body-minus-player X. The random helper preserves carry, affecting rows in $06:C5A7.
* $04:964D..96FD uses the opening selector in $2F:B709. Its final pose first appears after 52 advances. On the next update a free slot permits a tip 48 pixels behind the direction of travel. Rejected allocation keeps the body on the last pose. Contact transfers and the body gains six HP after the tip locks.
* $04:9740..9831 advances the tip 3.5 pixels per update, then waits for the first pose of the six-pose cycle after terrain contact. $06:C541 changes the body rectangle at 28 and 60 pixels of extension. The engine flips local hitboxes with the sprite.

`X2BarWayingReviewTests` checks placement, RNG boundaries, delayed movement, both support directions, windup, allocation retry and latch timing. `X2BarWayingReviewLinksOneTipThenRetiresItWithItsOwner` covers actor creation, movement and removal together.

## Deployment in the installed stages

At $04:9687 a word BIT starting at +$10 reads bit 7 of +$11 as the
negative flag. BPL therefore keeps +48 for an upright body. An inverted
body executes the -48 load at $04:968B. This corrects the earlier branch
annotation in the [reviewed listing](../../../parity/native-code/x2/x2-actor-bar-waying.md).
The native velocity is subtracted from Y. A ceiling sentry starts its
tip pivot 48 pixels above the body and then advances downward. Starting
it below the body placed the bottom of the assembly in the floor before
the first step and left the weapon receiver at its shortest height.
Event placements use this body pivot. Directly spawned extensions keep
the existing external mount convention.

$04:979B advances the extension accumulator before the solid tile
correction at $04:97A3. The first pose of script three carries flag
$40. The tip waits for this flag after contact, then locks on pose 15
from script four. The body remains on pose 12. The [queue reader](../../../parity/native-code/x2/x2-service-00d25a.md)
at $00:D3D7 packs selector six before selector eight at $00:D3EE.
The body therefore covers the overlapping shaft.

| Stage | Marker | Floor Y | Travel updates | Body height |
| --- | --- | ---: | ---: | ---: |
| 00 | (4568, 574) | 656 | 19 | 96 |
| 00 | (4888, 590) | 640 | 10 | 64 |
| 00 | (5208, 590) | 640 | 10 | 64 |
| 04 | (840, 1808) | 1856 | 10 | 64 |

The body handles the first overlapping native player weapon at $04:9549
using response row three at $06:F4C8. Its 24-pixel-wide receiver grows
at 28 and 60 integer pixels. The tip's separate 8-pixel-wide descriptor
at $04:97DC handles damage to X. The 24-pixel-wide solid descriptor
remains in effect for blocking. The two actors share a single weapon
damage path. Losing the owner releases the tip's enemy slot.

`X2BarWayingDeploymentTests` loads all four placements and their actual
foreground cells, checks the assembly order, pressure on the final slot,
the contact geometry and a purple buster core at four heights. The
pre-existing patrol, windup, latch and direct-spawn tests remain enabled.
Slope correction, precise overlap correction against the player or a
vehicle, command $70, drops, 60-update destruction effects and the
rendered result still need separate comparison on Windows.
