# X3 stage 02 ice on both sides of the slope

[Native integration](../native-code/x3/x3-terrain-motion.md) ·
[Shape sampling](../native-code/x3/x3-shared-04c719.md) ·
[Managed physics](../../../XSharp/Engine/Entities/PlayerTerrainMotion.cs) ·
[Comparison](comparison.json)

Start standing, with no input and both walking speeds zero. Positive
direction uses X 872.25 and foot 682.5. Negative direction uses X
3288.25 and foot 1530.5. The foot coordinate is the first point
below the nominal collision box. All positions and shifts in the
recordings are in 1/256 pixel units. Scenario names give the sign and
then whether `$00:D9F7` ran before visit 1. The managed pre-sampled
cases initialize the signed drift to ±1,024. Visit 0 is the starting
sample. Each controller then runs for 13 visits.

| Trial | First motion CPU / C# | First nonzero flat field CPU / C# | ΔX at 7 CPU / C# | ΔX at 8 CPU / C# | Different X visits | X at 13, CPU minus C# |
| --- | --- | --- | --- | --- | ---: | ---: |
| ice-1-0 | 2 / 1 | 7 / 7 | 1016 / 1001 | 1001 / 986 | 13 | -911 |
| ice-1-1 | 1 / 1 | 6 / 7 | 1001 / 1001 | 986 / 986 | 0 | +0 |
| ice--1-0 | 2 / 1 | 8 / 7 | -1016 / -1000 | -1016 / -984 | 13 | +823 |
| ice--1-1 | 1 / 1 | 7 / 7 | -1016 / -1000 | -999 / -984 | 7 | -91 |

## Three independent checks

1. **Initial contact.** With zero starting drift the CPU stays put for
   one visit. `$04:B876` and `$04:B8AC` run before the late material
   pass. That pass arms the slope drift for visit 2. The managed
   controller moves 1,016 units on visit 1 in both directions.
2. **Transition.** With a prior sample, positive motion agrees on every
   position. The two implementations still expose different stored
   drift values. Use displacement and the post-update fields separately.
   Going left, after six downward steps of one pixel, the CPU has one
   more movement of −1,016 on visit 7 with no vertical displacement.
   The managed run has already slowed to −1,000.
3. **Level ice.** On these neutral visits, positive flat drift loses
   15 units per visit. Negative drift loses 17 on the CPU and 16 in
   the reference implementation. For a negative starting value the
   distinction first appears after separating the earlier transfer
   discrepancy. Compare the change from visit 7 to 8 in the two
   pre-sampled leftward runs. No walker velocity is needed.

The [native rows](native.csv) come from the original foreground.
The [managed rows](managed.csv) use the corresponding material cells
in a local test layout. Their columns are scenario followed by
`visit x bottom dx dy slope flat vx vy material standing`. Material and drift fields can be sampled at
different points in the update. The managed standing flag is a guard.
The CPU action, step and flags are preserved independently. These
local comparisons do not establish stage traversal parity.

Run `python -B tools/parity/native_ice_handoff.py` with the pinned X3 ROM.
Add `--compare-managed` to measure a new .NET checkout. Add `--write`
to that command to update the saved measurements. The [test](../../../tools/parity/test_native_ice_handoff.py)
uses the recorded hashes and requires both control directions.
