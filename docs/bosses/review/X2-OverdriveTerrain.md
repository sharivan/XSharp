# Overdrive Ostrich terrain integration

The callback runs directly after `Move()`. Its velocity is the applied displacement in engine coordinates, so subtracting it recovers the pre-movement position. Keep `WORLD_OFFSET` only at the layout lookup. `Functions.GetSceneCellFromPos` and `GetSceneLeftTop` account for it. The native tile boundaries are integer multiples of 16.

## Evidence

The local US X2 image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.

- `06:CF06/CF10/CF1A` bytes 5 through 9 select terrain centers, radii and insets. Standing/running feet are 34 pixels below the origin and the airborne foot is 25 pixels below.
- `08:CD5E..CE4B`, `CE4C..CEAC`, `CF7D` and `D0DC` check integer horizontal movement before vertical contact. Side and ceiling corrections preserve the fractions. The side flag feeds the existing recoil branch.
- `08:CDE2..CE4B` selects four pixels of floor lookahead for an ordinary actor and zero with nonzero $2F. The corner probes clear bit 7 of the probe mode and retain its low bits. Only the center can resolve a slope. `08:ED3F..EDCA` sets and clears the hop flag. `08:ED0E` can restore standing geometry before landing.
- `08:CB6F`, `D14E`, `D242` and `D26A..D42E` use one-based local pixels. `SnesSlopeSurface` returns a downward offset from the tile top. Subtract one pixel and the foot offset to place the origin. The extra probe depth does not affect the resting position.
- `08:D432` redirects center probes of materials 39 and 3A to the tile immediately above. Both arenas actually use these base tiles.

## Verification and scope

The tests read the local Sandbox archives `X2/07.xlevel` and `X2/12.xlevel` without starting the engine. An independent read of the JSON maps confirmed all 44 expected sample positions across 22 columns, including base redirects at X=6280 and 7032 in 07, and X=1560 in 12. Additional synthetic cases cover corner reach, facing, a ceiling, lateral recoil, fractions and hop lookahead.

This helper targets the arena materials and geometry. It does not emulate conveyor transport, spike effects, malformed or stacked slope bases, or unrelated player-only material responses. The hop flag is derived from active controller state, so residue from a hop interrupted by recoil is not established.
