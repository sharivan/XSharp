# Source-style picker priority in 2D

`!picker` follows the two-pass rule in Valve SDK2013, rather than acting as a
strict line-of-sight selector. `FindPickerEntity` first asks `FindEntityForward`
for a solid trace hit. If that fails, `FindEntityNearestFacing` finds the most
aligned candidate with a normalized dot product strictly above0.95. Despite
its name, the fallback does not minimize distance. The SDK explicitly permits
this fallback to select through walls/objects.

The XSharp projection uses a horizontal ray at the player's hitbox centre and
its current left/right facing. It prefers the closest contact-enabled or solid
spatial sprite intersecting that ray. A solid foreground tile in front of the
candidate prevents the primary result; then the angular fallback applies.
Slopes use their actual collision triangles rather than full16x16 rectangles.
Water, ladders, non-solid cells and decorative background maps do not occlude.
An obstacle touched at the ray endpoint counts; the cell behind an exact grid
edge does not block a ray departing in the opposite direction.

Fallback candidates need not render visibly or be inside the current viewport.
They must be active spatial sprites in the same layout coordinate space as the
player. Removed/dormant actors, HUDs and nonspatial logic entities do not qualify.
Equal alignment retains stable factory order; primary distance ties use the
lower entity index. A delayed `!picker` target is still evaluated at delivery,
using the current player facing, actors and geometry. Explicit targetnames,
entity handles and the other procedural selectors are unchanged.

## Shared geometry/query API

`HorizontalRay.IntersectionDistance` accepts the existing fixed-point boxes or
right triangles and returns the horizontal intersection distance, or null. It
handles inside starts, both directions, fractional coordinates and all slope
orientations without invoking a renderer or simulation controller. The analytic
calculation uses double precision over fixed-point shape coordinates.

`World.FirstSolidOnHorizontalRay` reads the prepared foreground collision row
and stops at the first solid cross-section within the requested distance. It
has no side effects on the world's existing collision checker or player state.
Neither API changes ordinary player physics, actor motion or the RNG.

## Reference and validation boundary

Pinned primary code:
[player.cpp](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/player.cpp)
and [entitylist.cpp](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/entitylist.cpp).
`source-picker-reference.json` retains blob identities, symbols and the explicit
2D adaptations. The earlier note that missing hard occlusion was necessarily a
picker defect is superseded by this source review: hard occlusion of the fallback
would contradict the SDK. XSharp still does not implement Source BSP/PVS,
3D eye angles, network edicts or its collision-group system.

Tests cover primary/fallback priority in both facings, walls, angular priority,
strict cone admission, stable ties, hidden/offscreen actors, coordinate-space
isolation, delayed dispatch and unchanged motion/frame/RNG. Geometry cases cover
all slope orientations, occupied/empty slope portions, exact-grid endpoints,
non-solids/backgrounds, fractional positions and degenerate triangles.

Final checks:6,302 engine cases pass with34 existing skips, including26 new picker/
ray cases. Sandbox and LevelEditor compile without warnings/errors; engine/shared
modules match the tested copies. See `entity-picker-validation.json`. No new
interactive renderer or original-game measurement is claimed.
