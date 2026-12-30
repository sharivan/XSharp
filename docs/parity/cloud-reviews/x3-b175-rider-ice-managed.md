# R27 / B175 · X3 rear pellet in b278f85d

The compiled engine accepts the same five overlaps as the
[CPU control](x3-b175-rider-ice.md). It holds all three airborne
positions until escape. The wait controller in the ROM falls to the floor
while the player is still trapped.

The table uses Y in 1/256 px and positive VY upward. H is the local
contact visit. The first column of numbers samples the projectile after
its flight step, before the engine processes touches. The other columns
show the player after both passes.

| Phase | Managed player Y / VY before touch | Managed state at end of H | Managed Y / VY on H+2 | Native Y / VY on H+2 | Native Y / managed Y on H+30 |
| --- | ---: | --- | ---: | ---: | ---: |
| Ascent | 224616 / 851 | `GOING_UP` | 224616 / 0 | 224680 / −64 | 233384 / 224616 |
| Apex | 219377 / 19 | `GOING_UP` | 219377 / 0 | 219441 / −64 | 233393 / 219377 |
| Descent | 223646 / −704 | `FALL` | 223646 / 0 | 223710 / −64 | 233310 / 223646 |
| Landing | 233438 / −1344 | `STAND` | 233438 / 0 | 233438 / −1344 | 233438 / 233438 |
| Standing | 233216 / 0 | `STAND` | 233216 / 0 | 233216 / 0 | 233216 / 233216 |

- `SnowRiderPellet.OnPreThink` reaches (5119,872) at H=65 or
  (5149,902) at H=80. At landing, the fixture has already corrected the
  player to Y = 233438. The CPU overlap at `$08:BD51` sees 234206 and
  that visit ends at 233438.
- `TryFreeze → Player.BeginEncounterHold` sets VY to zero immediately
  and holds the same actor reference on all five paths. The CPU request
  at `$04:D1CA` retains VY. The airborne speeds agree at zero on H+1.
  Managed airborne states stay `GOING_UP`, `GOING_UP` and `FALL` while
  `$04:9379` enters `1E:02`. Both grounded controls have stationary Y.
- On H+2, `Player.DoPhysics` still returns on `EncounterHeld`.
  `$04:93B8` in the CPU control has already integrated 64 subpixels
  downward. The first managed downward step is H+31 after escape.
- `AdvanceIce` arms 30 on H and follows integer player Y minus one from
  H+1. All five eighth edges on H+30 clear both the hold and
  `ActiveIce`. Seven at the apex retain both and reset the window to
  30 visits with zero presses. HP remains 16.

## Scope

From `tools/parity`, run `python -B -m unittest test_x3_rider_ice_managed`
with `XSHARP_TEST_X3_RIDER_B2_MANAGED` pointing to private .NET 9
assemblies for `b278f85d`. The test assembly excluded only
`X3GravityWellLightTests.cs` because of CS0103 for `StepGravityPlatform`.
The private X3 enemy assembly used unchanged source with only SnowRider
logical sequences, hitboxes and identification fields, single-pixel
placeholder frames and an empty palette. Audio was disabled. These
stand-ins supply the controller and collision tests. They cannot validate
rendering.

The harness calls `LadderGapPhysicsTests.PrepareDrillReceiver` with a
local solid floor at 128, X3 physics, original slots and a fixed camera.
An extra settling interval from visit 16 puts the player at Y=911 with
zero fraction before the jump. The local origin corresponds to
(4992,800). The mounted shooter stays at its stop. `Fire` creates the
rear shot at the CPU muzzle boundary on visit 49. The test calls player
`Tick` followed by pellet `PreThink`, `DoFrame` and `PostThink`.
Collision acceptance uses the ordinary touching pass. These observations
exclude stage admission, full scheduler timing, additional rounds and
the unidentified field recording.
