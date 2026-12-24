# Reversible sprite placement in the foreground

## Inputs for gameplay sprites

| Input | Effect |
|---|---|
| `MakeSolid` | Select ordinary solid sprite collision. |
| `MakeNonSolid` | Disable ordinary sprite collision. |
| `MoveToWorld` | Place the configured pattern or hold the current pose in the foreground. |
| `RestoreFromWorld` | Release only this placement and resume the same sprite. |

`StartAsWorldGeometry` defaults to false. Set it to place after spawn.
`IsWorldGeometry` reports the active representation. The outputs
`OnMovedToWorld` and `OnRestoredFromWorld` fire once per explicit transition.
Repeated inputs are safe. Collision inputs during placement configure the
sprite that will return. The foreground keeps its own collision until release.
Controller updates, movement, damage and ordinary touch dispatch are suspended.
Use a separate trigger or an output connection to release the placement.
Deletion and transfers to a menu release the occupied area without
sending a restoration output. A change of drawing layer within gameplay
keeps the placement. A transferred door releases its closed panels.
Subsequent opening and closing callbacks in the menu leave the gameplay
foreground intact.

## Authoring

Use `WorldMaps` for prepared foreground metatile IDs in row-major order.
`WorldMapColumns` defaults to one. Set `WorldMapOffset` in pixels relative
to the origin. The cell containing that point anchors the first entry.
For example, [12, 13, 65535, 14] with two columns leaves the bottom-left
cell untouched. The complete pattern is resolved before changing the map.
Only the affected scene and block instances are patched. Removing a lower
placement preserves later ones. SetMapLocal writes beneath a cover update
the terrain revealed after the last owner releases it.

Without a pattern the foreground draws the stationary sprite using its
prepared graphics. Its individual hitbox rectangles participate in world
pixel and trace queries. This path leaves the map IDs unchanged. Transparent
pixels are a rendering detail. Define separate hitbox parts for collision gaps.
Pose rendering runs after the lower tile grid. It does not bake arbitrary
sprites into the tileset or assign them independent tile priorities.

The boss door uses the same placement stack while retaining a separate
trigger and animation controller. The initial native underlay comes from
OpeningMaps. Further closing cycles cover the current terrain. Map saves
record the underlay. Entity state holds placement order and resolved IDs
for reconstruction without replaying outputs. Use the same build for saves.

## Follow-up validation

Verify rider handoff, ceilings and crush, animated resources and full
checkpoint replay. Check custom rendering overrides with multiple layers.

1. Investigate Magnet Centipede and Crystal Snail independently. Identify
   event families, tile writes, initial backing maps, collision, movement,
   activation conditions, return paths and respawn in the X2 source.
   Verify whether each block actually exchanges tiles and sprites. Do not
   assume that sharing a visual effect means sharing an object controller.
   Export decoded placement, underlay and trigger properties into both
   editable and runtime levels. Keep native parameters out of Sprite.
2. Add editor previews for both representations and inspect the footprint,
   activation trigger and map restoration. Gate migration with repeated
   open/close cycles, out-of-order overlaps, placement across scene edges,
   pre-existing animated tiles, empty cells, invalid IDs and player contact
   during activation. Compare event frames against the original before
   claiming parity. Use existing captures first, then targeted muted BSNES
   observations if static analysis cannot establish behavior.
