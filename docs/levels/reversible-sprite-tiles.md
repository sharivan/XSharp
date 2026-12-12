# Reversible sprite placement in a layout

Status: proposed. The current boss door has its own local six-map lifecycle.
The reusable input pair below is not yet shipped.

## Contract

* Expose MakeSolid and RestoreSprite as inherited inputs on Sprite, callable
  from C#, script and entity outputs. A read-only IsMapSolid distinguishes
  placement from ordinary solid sprite collision. OnMadeSolid and
  OnSpriteRestored fire after successful transitions, once per change.
* Keep the same entity reference, target name, output connections and controller
  state. Do not kill and recreate the actor. Suspend its normal drawing,
  physics, damage, AI, animation clock and offscreen retirement while placed.
  Keep explicit inputs and an optional small activation trigger alive.
* Store placement ownership in the layout. A handle identifies the layout,
  entity generation and original cells, independently of the actor's later
  position. Release handles on level unload or deletion. Repeated calls in
  the same state do nothing.

## Implementation sequence

1. Extend LayoutMapChanges with a reversible placement operation built on
   SetMapLocal. Validate and resolve the complete pattern before mutating
   anything. Preserve empty cells, IDs, collision, slopes, priority, flips,
   palette references and the original scene/block templates. Retain the
   exact occupied cells, allowing holes and multiple scenes. Keep a stack
   per cell so removing a lower placement leaves the upper one visible.
   Writes made underneath a placement update the underlying layer.
2. Support explicit metatile patterns and a fallback for authored sprites.
   At level precache prepare the selected pose's visible animation layers,
   palette, pivot, transforms and collision mask. Keep partial edge coverage
   and transparent gaps. Never fill every touched cell just because a
   rectangular hitbox overlaps it. Keep drawing data separate from collision.
   Reuse prepared assets and reject unsupported poses before changing state.
3. Commit both representation changes at one simulation boundary. A contact
   must see exactly one solid in the same frame. Transfer support to the
   moving sprite before applying its first displacement, preserving rider
   position and jump behavior. Check ceiling, crush and adjacent-wall cases.
4. Serialize ownership, ordered overlays, original cells, pose, controller
   state and pending transitions. Restore before the first collision query.
   Test save/load, replay, checkpoint reset, destruction, resource changes
   and unloading without stale references or extra entity allocations.
5. Migrate boss_door. Ready places the closed pattern and keeps the trigger.
   Opening restores the underlying cells and enables the sprite. Open and
   Closing remain controller states. The next Ready captures current terrain.
   Native maps shipped with the object already drawn require an explicit
   underlay supplied by the exporter for the first activation.
6. Investigate Magnet Centipede and Crystal Snail independently. Identify
   event families, tile writes, initial backing maps, collision, movement,
   activation conditions, return paths and respawn in the X2 source.
   Verify whether each block actually exchanges tiles and sprites. Do not
   assume that sharing a visual effect means sharing an object controller.
   Export decoded placement, underlay and trigger properties into both
   editable and runtime levels. Keep native parameters out of Sprite.
7. Add editor previews for both representations and inspect the footprint,
   activation trigger and map restoration. Gate migration with repeated
   open/close cycles, out-of-order overlaps, placement across scene edges,
   pre-existing animated tiles, empty cells, invalid IDs and player contact
   during activation. Compare event frames against the original before
   claiming parity. Use existing captures first, then targeted muted BSNES
   observations if static analysis cannot establish behavior.
