# X1 top-ladder exit correction

The X1 profile previously used the legacy ladder implementation. X1 strict
selected X1 physics/buster and the boots requirement, but that did not make all
movement controllers native. In the Iceless baseline the ladder-exit velocity
first differed at frame53, followed by position at54.

Static source is retained in `../ladder-source.json`, with a regenerating script
at `tools/parity/extract_x1_ladder_source.py`. USA1.0 uses top exit81:8D69,
descent81:8DAB and body81:8DE1. USA Rev1 relocates these by ten bytes, including
their local call/jump targets. The retained source validates those relocations
rather than incorrectly comparing identical addresses between revisions.

Both revisions retain the fraction of Y while aligning its integer to the
cell boundary minus7, select upward speed0200 and initialize timer4. The
move routine at81:8D8E runs before the timer/zero-speed test; the zero-timer
update still displaces X before clearing VY. The request preceding initialization
also retains the held ladder speed0178 without moving. Current Up/Down input
is tested directly, independently of the horizontal movement-input delay.

The X1 profile now selects the existing native ladder phases, immediate ladder
input, seven-update mount and24-pixel top descent. Its computed movement-order
policy preserves the final top-exit displacement without adding serialized
player/profile fields. Other game presets retain their selected movement order.
The shared top-exit request also selects its native ladder velocity when the
player was stationary beforehand. The legacy custom preset retains its previous ladder handling.

## Validation

- The73-state device-free Iceless fixture covers native frames0..72, actual
  exported collision cells and unchanged input, translated by whole cells into
  the headless test world. It checks every X/Y/VX/VY fractional bit and ladder,
  top-exit and standing states.
- 1,046 focused ladder/physics tests passed with four ROM-conditional skips.
- With the source ROMs enabled, the complete engine suite passed **6,840 tests
  with zero skips/failures**. The movie host and Sandbox builds have zero
  warnings/errors.
- The full muted production DX9 replay used the same418 original inputs,
  one initial state alignment and no reference-cadence or trajectory correction.
  Independent auditing recomputes the retained reports' exact-motion counts.

| Exact input results | Baseline | After ladder repair |
| --- | ---: | ---: |
| Position |53 /418 |73 /418 |
| Velocity |230 /418 |235 /418 |
| Position and velocity together |52 /418 (12.4402%) |73 /418 (17.4641%) |
| First position/velocity difference |54 /53 |74 /74 |

The complete ladder exit now matches. At frame73 the original already requests
pre-walking while the engine remains standing; at74 both position and velocity
diverge by one pixel/unit. Walking initialization is the next physics issue.
Camera and whole-scene parity are still incomplete, and the Iceless maneuver
still fails to collect the heart. These counts do not certify full player state,
all actors or entire-stage fidelity.

## What “X1 strict” enables in this run

`report.json` now records the effective configuration. The run used
`playerProfile=x1-strict`, `physicsProfile=x1`, `busterProfile=x1-strict`, X1 boots,
original object-slot limits and the corrected native ladder policy. Horizontal
input latency remains1. Native walking-stop, wall-jump, wall-slide and landing
timing flags are false in the current X1 preset; enabling policies calibrated
for X2 would require confirming X1's own code first. The optional native camera
and animation controllers currently belong to X2's content module. A complete
native X1 state/actor-pool importer is not implemented here.

Thus X1 strict is the available game-specific preset with strict upgrade/buster
rules, not a switch proving that every subsystem already matches the SNES.
There is no additional single completed “total X1 fidelity” preset omitted from
this replay. The serialized configuration makes the actual coverage explicit.
