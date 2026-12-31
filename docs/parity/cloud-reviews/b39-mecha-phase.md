# B39 and B45 · Mecha Arm from first link delay to player release

**A one-update change to the five starting timers aligns all 1,890
measured poses in this control.** With the stock controller, a player
38 pixels to either side is caught one update late. Release into fall
is one update late in all six captures, including both centered starts.

The original is X2 USA `637079014421563283cded6aeaa0604597b2e33c`.
The managed run uses [the integration fixture](https://github.com/sharivan/XSharp/blob/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7/XSharp.Tests/CommonEnemyIntegrationTests.cs#L20-L35)
at `ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7`. The [actor source](https://github.com/sharivan/XSharp/blob/ce0f310a6cdcdf87e155493f6df2f85840e8997f/XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs#L96-L139)
is byte-identical at `ce0f310a6cdcdf87e155493f6df2f85840e8997f`. Only the first revision was executed.
These tests concern the timing of the poses in B39 and of the grip
event in B45. They make no statement about sound output or the
rendered player image. No equivalent X1 or X3 controller was tested.

## Align the clocks at the claw

1. Place the original type 3, ID $05 anchor from the specified event.
   Start at enemy visit 0. Camera left/top is (x−128,y−60).
   Give X 16 HP, descriptor $A153 and integer position (x+dx,y+90).
   There is no player physics pass. Keep $1F2B at 1 to skip stage
   events and camera updates. Run $00:CEAB through the boundary
   before $00:CF3C. The enemy pass at $00:CEEE precedes the small
   slots at $00:CF39. Leave ordinary slot scheduling enabled.
2. **Age 0 is visit 1.** Links $1818, $1838, $1858, $1878 and
   $1898 initialize with delays 4…8. Each +$1A word points back
   one record in the chain, the first to anchor $0D18. The claw
   at $0D58 points to $1898 via +$33. Age 1 still has the partial
   claw offset (0,20) while the links reach (0,70) later in that
   same update. The managed actor starts fully extended.
3. Compare ages 2…190 inclusive. At entry to each enemy pass take
   the five link positions, +$1E angles and +$1F countdowns. Compare
   them with the managed links at the end of that age. The native
   claw uses those positions **before** the small slots move again.
   Read the updated claw, player and hold counter after the pass.
   All coordinates below are relative to the anchor.
4. The managed fixture starts at (100,100). Use Spawn, then one
   PreThink, DoFrame and PostThink per age with no other entities
   stepping. Keep the actor's one-update delay on the bend command.
   Change only the initial timer values in independent test instances.
   Neither diagnostic changes the assembly on disk.

| Stage / event | dx | Native grip / fall | Stock capture / release | First tip difference | Different tip positions |
|---|---:|---|---|---:|---:|
| 00 / 44 | +0 | 4 / 91 | 4 / 92 | 58 | 60 |
| 09 / 41 | +0 | 4 / 97 | 4 / 98 | 58 | 66 |
| 00 / 44 | +38 | 19 / 91 | 20 / 92 | 8 | 68 |
| 09 / 41 | +38 | 19 / 127 | 20 / 128 | 8 | 102 |
| 00 / 44 | -38 | 27 / 133 | 28 / 134 | 8 | 103 |
| 09 / 41 | -38 | 27 / 99 | 28 / 100 | 8 | 75 |
| 00 / 44 | +47 | — | — | 8 | 20 |
| 09 / 41 | +47 | — | — | 8 | 20 |
| 00 / 44 | -47 | — | — | 8 | 18 |
| 09 / 41 | -47 | — | — | 8 | 18 |

At +38 in event 41, age 6 selects link angles (32,31,32,32,32)
for the claw. Stock has (31,32,32,32,32). Their tips still coincide.
At age 8 both claw angles are 28, but the original tip is (7,85)
and stock is (6,86). At 19 the original reaches (30,78) and sets
the latch. Stock reaches (29,78) and waits until 20.

## Changes measured across the ten starts

Each count is the number of differing ages for that group. A change
on one or all five links counts once. Groups can differ simultaneously.

| Initial timers | Tip XY | Tip angle | Hold | Capture | Player XY | Link XY | Link angles | Link timers |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 6…10, stock | 550 | 150 | 204 | 10 | 189 | 578 | 578 | 1690 |
| 5…9 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| 4…8 | 511 | 150 | 204 | 10 | 174 | 550 | 550 | 1690 |

With the one-update bend delay still present, the managed links need
4…8 at the **first** update to supply the next claw pose. Starting
at 5…9 and decrementing once gives this result. Starting directly at
4…8 advances them too soon. Check a packaged spawn against the first
two visits before applying that change. The partial pose and native
end-of-pass drawing order remain separate checks.

## Instruction and state boundaries

The [full annotated routines](../native-code/x2/x2-shared-078e68.md)
include the parent steering and the link command table. These sites
use DBR $06 for the signed pairs. Direct page D selects the current
link or claw. Y is twice the low six bits of its angle. The link adds
each signed pair to its predecessor. The claw adds another 12 to Y.

| Bus | Headerless file | A / index | Instruction | Meaning |
|---|---|---|---|---|
| `01:E742` | `00E742` | 8/8 | `ADC $0B` | Carry clear. Add ordinal 1…5 to 3. |
| `01:E744` | `00E744` | 8/8 | `STA $1F` | Save the initial link timer. |
| `01:E75D` | `00E75D` | 8/8 | `DEC $1F` | Only Z set admits a turn and reload to 3. |
| `01:E7DF` | `00E7DF` | 8/8 | `LDA $E755,Y` | Link X. The next byte is Y, read at $01:E7F9. |
| `07:8F01` | `038F01` | 8/8 | `LDA $C069,Y` | Claw X. Read Y at $07:8F1B. |
| `07:8F70` | `038F70` | 8/16 | `STA $7FCD6C` | Latch a valid overlap after the carry test and player guard. |
| `07:8D9B` | `038D9B` | 8/16 | `STA $7FCD69` | Enter the 50-count hold one age after the latch. |
| `07:8DD8` | `038DD8` | 8/16 | `STA $7FCD6C` | Clear the latch at distance under 24, select local phase 6. |
| `07:8E06` | `038E06` | 8/16 | `JSL $08DC3C` | Request fall after the last placement and speed reset. |
| `07:8E1A` | `038E1A` | 16/16 | `STA $7FCD6A` | Clear the target word and resume the waiting path. |

At phase 6 the latch is already clear but $7F:CD6A still points
to $09D8. Use the fall call on the following update to compare
release with IsCaptured. This also explains why comparing just the
latch leaves one apparent difference per capture at 5…9.

## Reproduction

The [numeric record](b39-mecha-phase.json) keeps event times, counts
and digests of the eight fields. It contains no state or graphics.
Run in `tools/parity`. The offline check needs the record and report.
For the full run supply the pinned X2 image, Git objects, .NET 9 and
a directory with the integration build, its dependencies and portable
symbols. The control checks the assembly IDs and seven source files.

```sh
python -B native_x2_mecha_phase.py
python -B native_x2_mecha_phase.py --rom
python -B native_x2_mecha_phase.py --assemblies "$XSHARP_TEST_MECHA_ASSEMBLIES" --write
python -B -m unittest test_x2_mecha_phase
```
