# Kangaroo landing and dash jump in X3

The landing action differs in 18 of 24 cases. The dash jumps have 3 horizontal and 0 vertical differences across 42 visits. All displacements use 256 units per pixel. [Full dash samples](dash.csv) preserve the native substeps and the action selected by each side.

## One new edge at landing

On the stage 07 foreground, run 22 boarding visits from (4224,1440). Jump on the first idle visit only. Support returns after visit 53. Clone the pre-update state and apply each requested edge once as both held and newly pressed. The managed control starts at the matching falling-to-landing dispatch on 54 with ground support at local (128,159). It uses the real input, `OnThink` and `DoPhysics` methods. Each case starts independently.

| Visit | Input | Native action | Managed action | Native ΔX | Managed ΔX |
| ---: | --- | --- | --- | ---: | ---: |
| 54 | Jump | Landing | Landing | 0 | 0 |
| 55 | None | Landing | Landing | 0 | 0 |
| 55 | Jump | Landing | Jumping | 0 | 0 |
| 55 | Up + Jump | Dismounting | Dismounting | 0 | 0 |
| 55 | Shot | Punch | Punch | 0 | 0 |
| 55 | Jump + Shot | Punch | Jumping | 0 | 0 |
| 55 | Dash | Dashing | Dashing | 1024 | 1024 |
| 55 | Right | Landing | Walking | 304 | 0 |
| 55 | Left | Landing | Walking | -304 | 0 |
| 56 | Jump | Landing | Jumping | 0 | 0 |
| 57 | Jump | Landing | Jumping | 0 | 0 |
| 58 | Jump | Landing | Jumping | 0 | 0 |
| 59 | Jump | Landing | Jumping | 0 | 0 |
| 60 | Jump | Landing | Jumping | 0 | 0 |
| 61 | Jump | Landing | Jumping | 0 | 0 |
| 62 | Jump | Landing | Jumping | 0 | 0 |
| 63 | Jump | Landing | Jumping | 0 | 0 |
| 64 | Jump | Landing | Jumping | 0 | 0 |
| 65 | Jump | Landing | Jumping | 0 | 0 |
| 66 | Jump | Landing | Jumping | 0 | 0 |
| 67 | Jump | Landing | Jumping | 0 | 0 |
| 68 | Jump | Landing | Jumping | 0 | 0 |
| 69 | Jump | Idle | Jumping | 0 | 0 |
| 70 | Jump | Jumping | Jumping | 0 | 0 |

The [landing handler](../native-code/x3/x3-shared-039a5e.md) accepts a new jump on 70, one visit after the return to idle. Earlier jump edges are consumed without a later jump. Test 55 with Shot plus Jump, then Up plus Jump. The two chords reach different native checks. Movement can occur before the landing action has ended.

## Transition from horizontal to vertical movement

Both actors initially face right on a supplied floor. Hold Dash on visits 1–3. On visit 4 release Dash and pulse Jump with the listed direction. Keep only that direction through visit 14. In the managed test remove the supplied support before visit 5. There are no platform contacts or terrain obstacles in this part of the managed test.

| Direction | Visit | Native ΔX | Managed ΔX | Native ΔY | Managed ΔY |
| --- | ---: | ---: | ---: | ---: | ---: |
| None | 12 | 1024 | 1024 | 0 | 0 |
| None | 13 | 1024 | 0 | -1299 | -1299 |
| None | 14 | 0 | 0 | -1235 | -1235 |
| Right | 12 | 1024 | 1024 | 0 | 0 |
| Right | 13 | 2048 | 1024 | -1299 | -1299 |
| Right | 14 | 1024 | 1024 | -1235 | -1235 |
| Left | 12 | 1024 | 1024 | 0 | 0 |
| Left | 13 | 0 | -1024 | -1299 | -1299 |
| Left | 14 | -1024 | -1024 | -1235 | -1235 |

On visit 13 the [jump path](../native-code/x3/x3-shared-0399b0.md) runs `$02:D7F3` and `$02:D6F8`. The first uses the old positive dash speed. The second uses the newly selected direction. A left input therefore cancels the first move. Check the transition out of `ChimeraRideArmor.UpdateVehicle` and how `IntegratePhysicsVelocity` schedules the horizontal-only phase.

## Scope and reproduction

The managed fixture uses a synthetic constant pose and support contact with a mounted pilot. It does not replay boarding, the first jump, post-think combat, or a full scene. The native test executes the stage and fixed-slot handlers using the pinned image, including the boarding overlap. Neither fixture observes PPU output.

The [input matrix](comparison.json) records each action and signed X change on the requested landing visit. In [managed.csv](managed.csv), the first column is `ride-visit-mask` with zero visit for the dash cases. Remaining columns are visit, action, ΔX, ΔY, stored VX and stored VY. The last four are in 1/256 pixel units. The first stored landing visit is 54. The dash records begin at 1.

Run `python -B tools/parity/native_kangaroo_inputs.py` to check recorded observations against X3. Use `--compare-managed` to run the 27 temporary .NET 9 tests. Add `--write` only to record a reviewed comparison.
