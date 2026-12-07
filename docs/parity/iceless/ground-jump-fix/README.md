# Strict X1 ground-jump request and initialization

The preceding [walking milestone](../walking-fix/README.md) first diverged at
Iceless display112. Native X remained at the dash's last position, with VX0 and
VY1363/256 upward in state06/00. XSharp kept dash motion and had no stored jump
impulse until the next update. There are no held source gameplay updates in
this movie, so this is controller ordering rather than console loading/lag.

## Retained original source

`../ground-jump-source.json` retains both USA1.0 and the movie's USA Rev1 spans:

- `$81:95E2..9657` requests06/00 and selects the jump vector without moving.
  Its accepted-dash branch chooses horizontal air-speed0375 for later control.
- `$86:B9C3` is the six-byte vector selected through DB86 by `$81:992A`:
  VX0000, VY0553, AY40. Reading bank81 at the same16-bit address would read code,
  not this table. The vector is unchanged in the reviewed revision.
- `$81:848C` initializes06/02 and the jump animation/sound. `$81:84D9..8513`
  clears horizontal velocity, reapplies held direction and performs the ascent/
  Jump-release checks before motion/gravity.
- `$81:8440` calls the request and immediately dispatches jump initialization
  from full walking. Pre-walk's tail request and the dash request instead return
  without dispatching initialization on their request update.

Early bank81 routines relocate by5bytes in Rev1, later helpers by10. The receipt
also checks one explicitly reviewed24-bit LDA operand relocation in the request.
All original/revision bytes remain visible. The small extraction helper's default
ladder receipt remains identical; there is no general assembly transpiler.

## Engine behavior and scope

Only `StrictMegaManXPhysicsProfile` now selects the existing ground-jump preparation
and immediate full-walking launch policies. General X1, calibrated X2 and X3 keep
their previous settings. The implementation reuses the production jump controller
and ballistic integration; it adds no movie-frame conditions or state correction.

The exact regression fixture starts once in native Iceless frame111's dash state
and checks112..120 positions and stored velocities. A separate flat-floor test
checks the original full/pre-walk dispatch distinction. The existing full ladder/
walking fixture and X2 jumping fixtures remain regression coverage.

The [cross-game follow-up](../../../physics-cross-game-calibration.md) still requires
reviewing these nuances across the trilogy before promoting common defaults.

## Production replay and remaining work

The complete418-input production run now matches X/Y/VX/VY jointly through122
(previous milestone:111). Exact position matches123results (29.4258%), exact
velocity242 (57.8947%), and joint motion122 (29.1866%). Aligned frame zero is
excluded; the independent audit checks all additional engine fractional residues.
The first remaining joint difference is123, at the native wall-slide request.
Camera still first differs at1 and RNG at318. These motion counts do not certify
sprite animation, complete actor/camera behavior or native state translation.

The full6851-test suite passed with X1/X2 original-ROM checks enabled. The focused
jump/dispatch tests passed, and both production comparison host and Sandbox built
with zero warnings/errors. The retained original capture was reused without
starting BizHawk or modifying the movie/ROM. No reference cadence or per-frame
trajectory correction was supplied to the engine.
