# X1 idle and walking transitions

This correction follows the original X1 controller, rather than enabling an
unverified X2 timing preset. The retained source in `../walking-source.json`
checks USA1.0 and the USA Rev1 used by the Iceless movie. Early bank81 walking
routines relocate by five bytes in Rev1, while their later helpers relocate by
ten; local call/jump operands require the corresponding reviewed relocation.
`tools/parity/extract_x1_walking_source.py` regenerates that receipt and the
consecutive81-state fixture from the retained original trace and imported map.
The existing ladder extraction remains byte-equivalent with its default options.

## Controller behavior

- Idle at `$81:831B` tests current held direction, requests pre-walk `$02/00`
  without displacement, and uses `$4F` for a fast walking restart.
- Pre-walk initialization/control at `$81:83A1` starts a five-update countdown.
  The first four updates move at `$0100`. The zero-count update requests full
  walking `$04/00` without displacement and retains the previous velocity.
- Full walking at `$81:840C` initializes `$0178` on the next update. Direction,
  support and release tests run before motion; release requests idle while the
  previous speed remains stored until idle initialization.
- `$81:9576` selects direction from held Left/Right without the engine's extra
  generic ground-turn pause. Other profiles retain their own selected policies.

Only the `x1-strict` preset now selects these reviewed walking policies and current-update
horizontal input. Native idle records its known floor support: leaving the
ladder while stationary must not cause the next walking displacement to fire a
second landing callback and prematurely change pre-walk into full walking.
The general `x1`, common and X2/X3 presets keep their own defaults.
`StrictMegaManXPhysicsProfile` derives from `MegaManXPhysicsProfile`, which
continues deriving from the shared profile. Reports and new movie headers name
the calibrated preset `x1-strict` explicitly. The existing X2 release,
landing, wall and ladder tests remain regression coverage; X1 has not acquired
unreviewed X2 wall/landing policies through this change.

The headless test executes the real player controller, collision and animation
clock across native frames0..80, checking every position, stored velocity and
ladder/standing/pre-walking/walking state. It includes the four one-pixel steps
and stationary full-walk request. Additional release/transition cases cover
both horizontal directions and full/pre-walking release.

## Diagnostic initialization

The production replay adapter now explicitly sets sprite facing, in addition
to controller-state direction; these are separate engine properties. It also
imports the native initial walking-restart counter once. This removes an
initialization discrepancy, not an original-input change. No trajectory,
velocity, RNG or state is corrected from the reference during replay.

The complete run remains a conditional player-motion diagnostic. It does not
import all native actors/events/animation state and does not certify entire
scene parity or autonomous console loading/lag behavior. Original Iceless has
no held gameplay updates, so source-cadence assistance is disabled.

## Full production replay

The unchanged418 movie inputs now match position and stored velocity exactly
through frame111 (previous ladder-only milestone: through73). The first motion
difference is112, at the ground-jump request; native motion pauses with VY1363
while the engine already starts integrating the jump. Camera still differs at1,
and RNG at318. Native heart acquisition is not reproduced by this milestone.

| Exact equality across418 input results | Count | Percentage |
| --- | ---: | ---: |
| X/Y together |111 |26.5550% |
| VX/VY together |241 |57.6555% |
| Position and velocity together |111 |26.5550% |

The independently audited CSV includes all four extra engine fractional-byte
residues; aligned frame zero is checked and excluded. Initialization also fixes
facing as described above, so the milestone is the combined controller/adapter
repair. It is not proof that all later coincident velocities repair the path.
The complete6848-test suite passed with X1/X2 original-source checks enabled;
six independent motion-auditor tests passed. Both production host and Sandbox
built with zero warnings/errors. No new live-original capture was necessary.

The [cross-game follow-up](../../../physics-cross-game-calibration.md) requires
checking these nuances in X2/X3 and promoting common behavior after validation.
