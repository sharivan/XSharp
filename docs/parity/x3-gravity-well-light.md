# X3 · Catfish’s retained Gravity Well light

The USA routine at `$01:CC5A` asks for a draw with the camera that
precedes the actor pass. At `$01:CC5E` it advances the light even when
the platform lies outside that window. The resource at `$3F:A04B`
starts the stationary light. Its three-byte entries carry duration,
flags and assembly. The last entry has a relative loop.

The independent controls on the shared research branch at `8492eda5`,
under `docs/parity/native-x3-gravity-deck`, found a retained owner in
slot `$0D18`. In Frost Shield and Tornado Fang this actor is offscreen
from the saved state to the final observation. Reinitializing its
script on import loses every state in both runs. An unchanged
coordinate and a matching owner cannot detect this.

| Recording | Initial cursor | Countdown | Assembly | Ordinary visits |
| --- | --- | --- | --- | --- |
| Frost Shield | A063 | 2 | 2 | 5,445 |
| Tornado Fang | A084 | 3 | 3 | 2,035 |
| Catfish climb after initialization | A04B | 60 | 0 | 712 |

`X3GravityWellLightTests` hashes the initial script, then every ordinary
visit in order. Each record contains the remaining tick byte, the
little-endian cursor word and the assembly byte with bit 7 cleared.
The test clears the supplied RAM immediately after import. Frost
additionally has 37 restricted passes and 33 holds without an ordinary
actor visit. The visit counts here are supplied by independent
observations. Reproducing that schedule belongs to the interrupt and
health tests.

A stationary owner accepts only a live cursor in the idle list,
a countdown within that entry and the corresponding assembly from
`+17`. It recovers flags from the resource. The working byte at `+16`
can differ. One clock left on the final cell must return directly to
the first cell. A zero, expired, misaligned, charged or inconsistent
entry leaves the spawn script intact.

The saved draw bit at `+0E` survives import. A native camera event
retests the signed draw rectangle on the next ordinary pass. Tests
exercise both inclusive edges and the pixels just outside each edge.
Existing authored placement keeps its own visibility. The scene
reader can compare the draw bit and the three script fields on a
hidden slot. The test deliberately leaves other work separate,
including charged motion, ride contact, native pass admission and
the order of overlapping pieces on the Windows renderer.

## Blocking faces and rider selection

The idle collision at `$01:CC73` calls `$04:BFAE` with the platform
rectangle at `$06:C5D4`. The ride bit and blocking faces serve different
purposes. With the standing player box `$06:B404`, the shared horizontal
edge at 38 pixels blocks movement even with zero correction. At 39 it
does nothing. Seven pixels of penetration at the top still allow a ride
and correct Y by up to two pixels. At depth eight the same overlap
pushes sideways, up to six pixels. The center tie pushes left.
The lower face pushes down one to three pixels. Preserve the fractional
positions and velocity on all paths.

The former top-only response lost those side and ceiling contacts.
Only a rider receives the platform displacement. A blocked side does
not grant a wall jump. Clear stale contacts before the next visit,
including after an exit or when the player disables collision. The
named snapshot field defaults to no obstruction for older snapshots.

Run `python3 -B -m unittest test_x3_gravity_platform_edges` from
`tools/parity` with the private X3 image. The controls save the
platform's previous position as the dispatcher does. Vary that position
to check carry separately, and repeat the edges at three signed
vertical speeds. The managed `X3GravityWellPlatformSupportTests`
also exercise the order of contact and motion during a charged rise,
hold and descent. These synthetic contacts do not establish a new
visible discrepancy in the retained offscreen owner.
