# Flame Stag terrain and slam

Static analysis of the X2 USA image with SHA-1 `637079014421563283CDED6AEAA0604597B2E33C` and the two packaged foreground layouts. All coordinates below are integer world pixels unless a fractional part is shown.

## Which box touches the map

The four actor records at `$06:D044`, `$06:D04E`, `$06:D058` and `$06:D062` select different combat boxes. Bytes 5–9 are always `00 05 0A 13 06`. The terrain center is five pixels below the actor, with radii (10,19) and side inset 6. The body reaches 14 pixels above its origin and 24 below.

1. After integration, `$08:CD5E` calls `$08:CE4C`. Compare current and previous integer X. If they differ, test X ± 10 on the leading side at Y + 5, Y − 8 and Y + 18 in order, stopping at the first wall. The facing bit does not choose this side. The `$08:CF7D` correction places the edge immediately outside the wall.
2. At `$08:CD8D`, use the integer Y displacement. A subpixel movement with unchanged integer Y falls back to the stored upward speed. Probe the corrected X first, then X − 10 and X + 10. Ascent samples the head. Rest and descent probe the foot.
3. **The foot offset differs from the sample offset.** At `$08:CDE2` the NPC default is 4, raised to 6 for the player path or cleared by a nonzero slot byte +$2F. The body path here leaves +$2F clear. `$08:D14E` adds that lookahead before the material lookup. `$08:CBA2` turns the within-cell coordinate into a one-based depth and `$08:D242` subtracts that depth while adding back the lookahead. On a solid floor at F, the first downward probe can therefore hit at Y = F − 28 and the corrected origin is F − 25. Integer corrections retain both coordinate fractions.

The earlier [encounter notes](../../encounters/X2-FlameStag.md) give the Y + 24 foot position. The first possible body contact is four pixels earlier than the foot crossing the tile boundary.

| Stage | Open X interval | Wall stops, left and right | Floor | First slam sample hitting floor | First body sample hitting floor | Resting Y |
| --- | --- | --- | --- | --- | --- | --- |
| 04 | [3344,3568) | 3354, 3557 | 688 | 648 | 660 | 663 |
| 12 | [1312,1504) | 1322, 1493 | 1472 | 1432 | 1444 | 1447 |

The left wall in stage 04 contains material `$3D` on [384,432) in Y. Both that door and the regular `$3B` walls block the side probes. There are no sloped surfaces in these two room interiors. The flat resolver models these rooms and does not attempt to reproduce conveyor or slope behavior for unrelated layouts.

## Slam order

`$04:C848` calls `$00:D98D` to integrate first. For the attached player, the actor sets (+$29,+$2A) to (0,40) and calls `$08:CB5C` at `$04:C858`. The comparison is against the full material byte with zero meaning no impact. Even a nonzero material that would not block the actor can trigger this check. The controller requests player release, five points of damage before armor, sound `$22` and a shake. Only then does it cap stored fall speed at 12 pixels per update and call `$08:CD5E` for body terrain. The body floor bit starts the landing animation and a separate shake. The Y + 44 player attachment coordinate is independent of both probes.

## Volley

The two records at `$06:E10E` and `$06:E118` use matching terrain and contact rectangles with inset 3. The first has radii (9,6). The second has radii (6,9) and center X − 2 facing left or X + 2 facing right. `$07:EA1C` transitions the first shot to horizontal travel at the floor, while `$07:EB67` turns the second shot upward at a wall. `$07:EBA6` integrates once and calls the terrain service twice during the upward leg. Only the projectile controller owns those calls.

## Regression scope

`X2FlameStagTerrainTests` samples the packaged 04 and 12 levels, steps the entry rebound on both, and follows a controlled rematch grab through release and landing. It also checks probe order, fractional coordinates, airborne projectiles, mirrored wall contacts and a synthetic ceiling. Set `XSHARP_TEST_ROM_X2` to the source image for descriptor and instruction checks. These are targeted regressions with controlled inputs. No complete movie or rendering parity is asserted.
