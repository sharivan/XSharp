# X3 Frost Shield against the Earth Commander rotor

Removal differs at 2 of three positions for
the real rotor. The original test projectile differs at
0 positions. A separate test projectile
with zero contact damage and explicit response 3 differs at
0 positions. The CPU and managed
rectangles agree in 9 of nine comparisons.

| Managed projectile | Initial Y offset | CPU top..bottom | Managed top..bottom | CPU damage/response | Managed damage/response | CPU removed | Managed removed |
|---|---:|---|---|---|---|---:|---:|
| rotor | 33 | 16..24 | 16..24 | 0/3 | 0/0 | 1 | 0 |
| rotor | 34 | 17..25 | 17..25 | 0/3 | 0/0 | 1 | 0 |
| rotor | 35 | 18..26 | 18..26 | 0/3 | 0/0 | 0 | 0 |
| probe | 33 | 16..24 | 16..24 | 0/3 | 3/3 | 1 | 1 |
| probe | 34 | 17..25 | 17..25 | 0/3 | 3/3 | 1 | 1 |
| probe | 35 | 18..26 | 18..26 | 0/3 | 3/3 | 0 | 0 |
| explicit | 33 | 16..24 | 16..24 | 0/3 | 0/3 | 1 | 1 |
| explicit | 34 | 17..25 | 17..25 | 0/3 | 0/3 | 1 | 1 |
| explicit | 35 | 18..26 | 18..26 | 0/3 | 0/3 | 0 | 0 |

The first two rectangles overlap the shield. The second touches its
bottom edge at +17. The third starts one pixel below. The CPU X interval
is −12 through +12 relative to the held origin. Both shield and rotor
hit tests use integer positions. Removal means a zero active byte on the
CPU and MarkedToRemove immediately after the managed weapon update.

## Why two fields matter

The [rotor initializer](../native-code/x3/x3-pool-f8d8-03.md) clears
+$26 at $04:EB42 and writes 3 to +$28 at $04:EB46.
The [shield scan](../native-code/x3/x3-shared-04cc0e.md) reads +$28.
A zero response stops the scan and leaves the projectile active.
The historical EarthCommanderRotor sets ContactDamage to zero and
inherits the nullable ShieldResponse default. Intercept falls back
to contact damage. The recorded-slot tests use the response as their
synthetic projectile's damage. Passing that control therefore does not
establish the effective response for the real rotor.

When reviewing an engine change, preserve zero contact damage and
exercise an explicit shield response of 3 for this projectile. Recheck
all three relative positions using the real type. The CPU leaves the
owner pointer and descriptor in place during a clear. The next arc can
reuse those bytes. The test named
`test_admitted_rotor_center_and_stale_descriptor_on_slot_reuse` checks
that additional CPU behavior independently. The comparison here ends
after the rotor interception decision.

## Reproduction and limits

- CPU uses stage 01 terrain, a fixed camera at (2304,1280) and a charged
  release at visit zero. The formed shield is at (2481,1435). Admit only
  the body ID $06 at the same X on visit 45, using the listed Y offsets.
  On 46 the rotor initializes, then follows the body's one-pixel integer
  rise before the delayed weapon scan. The retained +$20 descriptor
  $06:D14D supplies offset (0,−12) and half sizes (12,4).
- The device-free FormShield helper creates a left-facing charged weapon.
  The real rotor uses its own spawn method and hitbox. Its relative
  position is supplied without a moving owner. Each test drives one
  weapon OnThink with one live projectile, without ticking enemy AI.
  The probe uses Incoming from FrostShieldIntegrationTests. The explicit
  control uses the same bounds with ContactDamage=0 and ShieldResponse=3.
  Historical measurements used a small .NET 9 fixture with matching
  prebuilt research assemblies and empty test resources.
- This is a controlled placement, independent of the earlier
  [captured slot rows](../x23-movies/shield-scan.csv). Those rows
  include a removal of ID $03 at 2972. They do not supply this
  experiment's world positions or its scheduling.

Run `python -B tools/parity/native_frost_rotor.py` with `XSHARP_TEST_ROM_X3`
to verify the historical recording. Add `--compare-managed` to launch
a new comparison in the shared test assembly. Use `--write` together
with that option to update the recording. The managed CSV has no header.
Its columns are `case delta left right top bottom damage response excluded removed`.
