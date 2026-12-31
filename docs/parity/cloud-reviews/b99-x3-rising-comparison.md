# B99 · X3 jump recovery in a compiled player

**The first different field is the rising image.** In the XSharp
`ce0f310a6` control, keeping B down resumes the interrupted
cell. The [X3 USA player](b99-x3-rising-refill.md) restarts its
jump script at `$3F:CF03`. Horizontal position, vertical displacement,
speed, HP, award visits and the first free update agree.

## Motion and image are separate observations

Read the native action and step at `$09DA` as a little-endian word.
Managed state names are recorded independently. `Age` is the managed
`JumpScriptAge`, including its retained value after the switch to
`FALL`. Both pose columns show decimal image and remaining ticks.

| Gain | Sample | Visit | ROM action | XSharp state | Age | ROM pose | XSharp pose |
| ---: | --- | ---: | --- | --- | ---: | --- | --- |
| 2 | Contact | 6 | `0206` | `JUMP` | 6 | 24,2 | 24,2 |
| 2 | Release | 15 | `0018` | `JUMP` | 6 | 24,2 | 24,2 |
| 2 | Hold B | 16 | `0206` | `JUMP` | 7 | 23,3 | 24,1 |
| 2 | Hold B again | 17 | `0206` | `GOING_UP` | 8 | 23,2 | 25,4 |
| 2 | B up | 16 | `0208` | `FALL` | 7 | 25,3 | 25,3 |
| 8 | Contact | 5 | `0206` | `JUMP` | 5 | 24,3 | 24,3 |
| 8 | Release | 38 | `0018` | `JUMP` | 5 | 24,3 | 24,3 |
| 8 | Hold B | 39 | `0206` | `JUMP` | 6 | 23,3 | 24,2 |
| 8 | Hold B again | 40 | `0206` | `JUMP` | 7 | 23,2 | 24,1 |
| 8 | B up | 39 | `0208` | `FALL` | 6 | 25,3 | 25,3 |

The ROM sets action `$18` during the hold. The managed player keeps
`JUMP` while the engine blocks updates. On the release visit both
unfreeze with the prior pose still held. On the following visit
`JUMP` can therefore be the expected state while the pose differs.
The small-item control reaches `GOING_UP` at 17, the large at 41.
Action `$0206` continues in the ROM at those visits. The managed
no-pickup run also changes its state at age 8 and matches every
sampled air cell. The state name alone cannot diagnose this error.

With B held throughout or pressed again on the first free visit,
all four resumed samples differ for each size. Releasing one visit
later leaves only the first sample different. Releasing during
the freeze or on the first free visit gives matching fall cells
on all four. Across the ten pickup runs and one no-item run, motion
and HP agree on 328 samples from launch. There are 18 different
image/timer pairs among 317 samples from visit 1. Visit 0 prepares
the jump and has no managed air cell.

## Reproduction and limits

Use the pinned X3 image and inputs of the [native control](b99-x3-rising-refill.md).
Start each compiled player on the equipped fixture's flat floor at
X=102, remove armor, set 4/16 HP, supply ten neutral visits, then
jump. Invoke the real item callback after the player at the native
contact, visit 6 or 5. Each visit processes the engine's frame and
screen clocks. Held updates push keys only. Compare managed signed
16.16 motion with native 8.8 displacement from launch and reverse
the vertical speed sign. This isolates the recovery after contact.
The item trajectory, overlap, full engine scheduler and final
rendered frame remain outside the compiled comparison.

The script checks three assembly IDs against their portable PDBs
and 12 source hashes at `ce0f310a6cdcdf87e155493f6df2f85840e8997f`.
At `8a7af9301` the
[recovery handler](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX3HeartTank.cs#L14-L33)
and [air pose selector](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX1AirPresentation.cs#L81-L104)
are unchanged. [Player.cs](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Player.cs#L427-L435)
has intervening edits for walls, doors and dialogue and retains
the same age expression. Only the earlier build ran here. Keep
the velocity test independent when checking a presentation fix.

Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_REFILL_BUILD` to the
private ROM and trusted Release net9.0 test directory. With .NET 9
on PATH and the build commit available locally, run
`python -B tools/parity/managed_x3_refill_jump.py`. Add `--write` to
regenerate. SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
