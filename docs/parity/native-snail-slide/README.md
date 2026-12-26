# Crystal Snail ice in X2

[Drift consumer](../native-code/x2/x2-shared-089481.md) ·
[Base handling](../native-code/x2/x2-shared-08d432.md) ·
[Player](../../../XSharp/Engine/Entities/PlayerTerrainMotion.cs) ·
[Comparison](comparison.json)

A player already on the slope can reach the base with the same
coordinates in the ROM and in XSharp. On the leftward descent the next
step differs by 16 subpixels. The ROM still applies slope drift. XSharp
has switched to level ice.

| Direction and prior sample | First motion CPU / C# | ΔX on visit 7 CPU / C# | Different X visits | Final X gap | Final bottom gap |
| --- | ---: | ---: | ---: | ---: | ---: |
| snail-1-0 | 2 / 1 | 1016 / 1016 | 13 | -1016 | -512 |
| snail-1-1 | 1 / 1 | 1016 / 1016 | 0 | +0 | +0 |
| snail--1-0 | 2 / 1 | -1016 / -1000 | 13 | -16 | +0 |
| snail--1-1 | 1 / 1 | -1016 / -1000 | 7 | -16 | +0 |

Final gaps are CPU minus C# in 1/256 pixels at visit 13. The number after
the direction is 1 for a prior sample, 0 for zero initial drift.

## Reproduction

Use the X2 USA stage-six foreground. Start standing at X 648.25, bottom
644.5 for positive motion or X 1880.25, bottom 1268.5 for negative motion.
The bottom is the first point below the nominal collision box. Both walking
velocities are zero and all inputs are neutral. The
[CPU test](../../../tools/parity/test_x2_bank08_ice.py) checks the actual
cells used in the two small translated neighborhoods of the .NET 9
fixture. The latter runs the production player with the X2 profile.

- **Without a prior sample** the CPU first consumes zero slope drift in
  `$08:C624` and `$08:C640`. The later `$00:CF10` pass prepares the
  magnitude 1,024, so movement starts on visit 2. The engine samples
  the foot and moves on visit 1.
- **With a prior sample** the CPU runs that terrain pass on visit 0. The
  engine receives the same starting drift before the first tick. Motion
  agrees on all thirteen rightward steps. The stored velocities still
  differ because the CPU reloads 1,024 after each movement while the
  engine ends with 1,016.
- **At the left base** the final vertical step on visit 6 puts the bottom
  at 1280.5. The center probe re-enters the floor handler for `$81`
  above `$B9`. Its next drift is −1,016. The engine reads `$B9` as
  level ice and transfers the existing −1,016 to the flat speed, losing
  16 before moving. Both stop on dry `$3B`. The CPU ends at
  1852 + 120/256 and the engine at 1852 + 136/256.

The same 54-byte pair runs at `$04:B876` in X3. Its
[stage-two probe](../native-ice-handoff/README.md) also follows the
separate level-ice velocity after slope drift. No `$BB` cell appears in
the supported X2 static foregrounds. These tests do not cover runtime
map replacement or establish the normal player path to each cell.

The [native table](native.csv) includes the final sampled material and
a flag for base recursion. The [managed table](managed.csv) has case key
then `visit x bottom dx dy slope flat vx vy material standing`. The material there is FootMaterial after the
tick. The velocity and stored drift fields are distinct. The managed
flat field is retained as an observation with no paired X2 column.

Run `python -B tools/parity/native_snail_slide.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` to compile a fresh
fixture. Add `--write` to that option to update the comparison.
