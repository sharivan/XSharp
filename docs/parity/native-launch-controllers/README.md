# X2 launch controllers and the common velocity helper

For each input, the historical runner invokes the two actor methods or
the Aclanda calculation in .NET 9. A separate column invokes the shared
MovementUtil calculation with the Aclanda coefficients for every input.
The dive control applies the existing ScramblerMotion.Confine method.
Head uses the shared helper directly, so its columns are one observation.

| Family | Cases | Actor calculation differs | Common helper differs |
|---|---:|---:|---:|
| seed | 8 | 7 | 0 |
| dive | 7 | 3 | 0 |
| head | 50 | 0 | 0 |

## Differing velocity pairs before movement

| Family | Case | Target minus source | Anchor offset | CPU row | CPU | Actor | Common |
|---|---:|---|---:|---:|---|---|---|
| seed | 1 | (0,0) | 0 | 64 | (0,1536) | (18,1535) | (0,1536) |
| seed | 2 | (48,0) | 0 | 50 | (262,1513) | (281,1509) | (262,1513) |
| seed | 3 | (-48,0) | 0 | 50 | (-262,1513) | (-281,1509) | (-262,1513) |
| seed | 4 | (-19,-60) | 0 | 56 | (-150,1528) | (-131,1530) | (-150,1528) |
| seed | 5 | (100,90) | 0 | 40 | (445,1469) | (463,1464) | (445,1469) |
| seed | 7 | (10,-300) | 0 | 64 | (0,1536) | (18,1535) | (0,1536) |
| seed | 8 | (50,256) | 0 | 50 | (262,1513) | (281,1509) | (262,1513) |
| dive | 1 | (0,0) | 0 | 64 | (0,1664) | (20,1663) | (0,1664) |
| dive | 2 | (64,64) | 0 | 50 | (284,1639) | (264,1642) | (284,1639) |
| dive | 3 | (-64,64) | 0 | 50 | (-284,1639) | (-264,1642) | (-284,1639) |

All pairs use 1/256 pixel units. In this table and the aim rows, positive Y
means up for the seed and head, down for the dive. Coordinate inputs use
the original integer words. The seven dive offsets include both boundaries
of the half-open interval [-384,384). The uniform source (1024,512) in
seed and dive controls keeps their target deltas within ordinary room
coordinates.

- The [CPU reader](../native-code/x2/x2-shared-0481c1.md) increments the
  byte angle before lookup. Angle 255 wraps to pair zero, 32 checks pair
  33 and the final odd angle selects an even pair. Equal-height dx=48
  checks 0,33,49,57,53,51 and emits 50. The historical seed and dive
  methods use the angle itself after their initial fallback trial.
  The [three-title test](../native-code/x3/x3-shared-04de22.md) checks
  the relocated services, the common coefficient table and the reachable
  search rows. A service in X3 does not establish use by an X3 actor.
- The CPU scenarios execute from $03:DA5F and $02:B2FC for the seed
  and dive. They measure the stored pair after the caller's direction
  and anchor handling. The 50 head inputs use the tracked Aclanda fixture,
  including both orientations. They execute from $29:B29D with the launch
  marker and an empty projectile pool, through allocation and velocity
  installation. The .NET head calculation matches the expression in
  AclandaHeadTests. It does not run the head's attack selection.
- Each multiplication and division consumes the result implied by the
  preceding Mode 7 or divider register writes. The test checks the
  signed multiplier, the divisor and the eight-NOP wait without modelling
  device latency. A velocity pair alone does not predict a hit.

## First difference per motion field

The motion samples use **positive Y down** for both actors, including
velocity. Missing fields agree through the final observed visit. Of 12
seed visits 12 have a difference.
Of 26 dive visits 2 have a difference.

| Scenario | Field | Visit | CPU | Managed |
|---|---|---:|---:|---:|
| seedFlight | x256 | 1 | 25862 | 25881 |
| seedFlight | y256 | 1 | 31319 | 31323 |
| seedFlight | vx | 1 | 262 | 281 |
| seedFlight | vy | 1 | -1449 | -1445 |
| diveFlight | x256 | 26 | 76800 | 76820 |
| diveFlight | y256 | 26 | 77184 | 77183 |
| diveFlight | vx | 25 | 0 | 20 |
| diveFlight | vy | 25 | 1664 | 1663 |

- Seed starts at (100,128) with player (148,128). $00:D15A visits
  projectile $10/08 with its owner held stationary. The first visit
  selects the launch, subtracts 64 from upward speed and immediately
  moves. WireSpongeProjectile.Advance gets the same coordinates and
  empty terrain. No grapple or storm state is exercised.
- Scrambler starts at (300,300) with player (300,365) and camera
  (172,196). One $00:D1C1 admission pass corresponds to construction.
  Visits 1 through 26 then run the normal enemy walker with a free pool.
  The .NET side calls ScramblerMotion.Advance with visibility and rotor
  allocation true. Visit 24 produces the marker. On 25 the hover step
  completes before the CPU launches. Gravity and first dive motion follow
  on 26. The status fields cover action, substep and receiver expansion.
- These are bounded empty-map tests. The CPU uses a synthetic zero
  material table with stationary player coordinates and no attack
  records. The managed observations used a small device-free .NET 9
  fixture linked against matching historical research assemblies.
  Changes to the sound queue, sprite output, collision in occupied rooms
  and later untethering are outside this measurement.

## Reproduction

Run `python -B tools/parity/native_launch_controllers.py` with
`XSHARP_TEST_ROM_X2` to check the historical measurement. Supply
`--compare-managed` to repeat in a temporary test assembly, and add
`--write` to record the new observations. No engine sources are edited.

`native.csv` has a header and leaves fields of the other scenario type
empty. The common `managed.csv` format has no header. The family name
selects the following integer columns.

- seed and dive use `case target_x target_y source_x source_y offset speed vx vy commonX commonY`.
- head uses `case target_x target_y source_x source_y offset speed vx vy`.
- seedFlight uses `visit x256 y256 vx vy`.
- diveFlight uses `visit x256 y256 vx vy state step expanded`.
