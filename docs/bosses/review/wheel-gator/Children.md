# Wheel Gator children (X2 USA)

The encounter allocates projectile `$1F` at `$03:C008` via `$00:DB1C`. In original-slot mode this shares eight 64-byte records at `$1318`. The handler at `$03:E2C2` dispatches seven even variants. Gator checks `$1F55` before drilling. Group `$62` actors hold that gate while in use, whereas spit and debris can coexist with the drill.

| Variant | Entry | Behavior |
|---|---|---|
| 00 | `$03:E2D5` | Non-damaging splash. Use group `$62`, selector 2 until the animation reports bit 7. |
| 02 | `$03:E332` | Start on the center of the player's 16-pixel column at camera Y + 192. Rise at 3.25 px/tick with 16 ticks of terrain grace. A ceiling hit schedules 11 waiting ticks, then horizontal travel toward the center for the rest of the 96-tick budget. Gravity resumes afterward. |
| 04, 06 | `$03:E438`, `$03:E467` | Spend one update requesting graphics, then launch at 2.5 px/tick horizontally and 5 upward. Bounce below camera Y + 184. After a wall hit wait 20 ticks and reverse X speed, applying only vertical motion during the climb. Ceiling or timer expiry initiates the return arc. Retire below camera Y + 240. |
| 08, 0A | `$03:E5B0`, `$03:E5BD` | Spit moves immediately at 4 px/tick horizontally, either level or at 2.5 upward. Select the group `$61` animation using the swallowed attack column at `$06:E145`. Terrain impact enters the shared explosion path at `$08:E0F0` with cue `$23`. |
| 0C | `$03:E640` | Clamp X to camera-relative 32–224. Rise to the wave sample, track its low Y byte while moving toward the player, then reuse the vertical attack after wall contact. |

The wheel and lure family uses cue `$4D` and group `$62` selector 1. Collision records at `$06:E131` and `$06:E13B` give combat radii 8 and 3, with terrain radii 7 and 3 respectively. Both attacks deal 2 contact damage. Motion uses signed Q8 speeds, with gravity subtracting 64 per tick from upward speed when enabled.

Wall debris `$37/10` at `$03:C043` uses the small slot allocator `$00:DA97` (40 × 32 bytes at `$1818`). Only a successful allocation consumes two random words. The first supplies the horizontal magnitude masked with `$03FF`, the second the upward speed masked with `$07FF` and biased by −1024. The chip originates 35 pixels toward the wall and moves away. The descriptor at `$06:ED74` selects group `$61`, animation `$12`. The small-object routine `$01:F068` starts motion after initialization and alternates drawing by slot parity.

## Verification and limits

`X2WheelGatorProjectileTests` covers dispatch inputs, waiting intervals, surface travel, impact and release, debris allocation and replay from the ceiling wait. Set `XSHARP_TEST_ROM_X2` for the source fingerprints and selector table check. Native allocation limits and residual fractions depend on the original-slot option. The host uses the preloaded atlas without simulating graphics transfer contention. The tests exercise a flat synthetic arena. A full per-frame comparison of the shared slots, graphics and owner/child scheduling against a recorded encounter remains open.
