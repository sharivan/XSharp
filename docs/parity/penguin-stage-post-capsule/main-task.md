# X1 stage 08 main-task wait

The post-capsule recording pauses gameplay for one video sample at local
input 197, or 1806 when chained to the capsule. The other recording,
`Penguin Stage (non stop ostrich)`, reaches the same encounter on a
different trajectory and pauses at 198. Neither pause has a graphics
queue. The earlier and later queue waits use the
[object decoder](../penguin-stage-cave/graphics.md).

## Controller boundary

All addresses below refer to X1 USA Rev 1, SHA-1
`C65216760BA99178100A10D98457CF11496C2097`. On both preceding samples,
$0B9D is $FF, $A0 selects the main task, $30 is 3 and $40, $90 and $F4
are zero. The following sample has $30 equal to 2, $0B9D cleared,
$0B9E advanced and $0B9C unchanged. $0BA8–1D07 remains byte-identical.

The return words $9AA5, $D58D, $D637 and $D717 identify the stage
call at $80:9AA3, the OBJ builder at $80:D56F, the list at $80:D625
and the assembly walker at $80:D6A7. The return address left by the
interrupt is in the part test on one route and in the final OAM clear
loop on the other.

| Route | Input | Main stack from inner call | Interrupt address | Completed OAM cursor |
| --- | ---: | --- | --- | --- |
| Post capsule | 197 | $0132 | $012F → $80:D788 | 70 → 77 |
| Non stop ostrich | 198 | $0131 | $0134 → $80:D5CA | 74 → 80 |

## Dispatch costs

The [static audit](../../../tools/parity/test_x1_penguin_main_work.py)
counts reviewed instruction paths with the project's 65C816 decoder.
The estimates use six master clocks per FastROM or internal cycle and
eight for stack and WRAM access. They include width changes and the
extra cycle for an unaligned direct page. Branch choices are explicit.
The audit does not run instructions. It calculates the path totals
without reading any movie or knowing the resulting waits.

| Rev 1 work | Selected path | Estimated clocks | Model |
| --- | --- | ---: | ---: |
| Jamminger common pass | $80:D530, $83:DD67, animation, contact, weapon scan and viewport | 6,834 | 6,800 |
| Pursuit addition | $83:DDDF includes one four-iteration aim at $84:A081 | 3,650 | 3,650 |
| Wait addition | $83:DEA6 takes the countdown branch | 98 | 100 |
| Other movement | $83:DE5C deceleration or $83:DED6 integration | 1,308 or 810 | 1,200 |
| Visible idle Flammingle | $81:C06D dispatches both the moving head and the base | 10,468 | 10,400 |
| Active shot per receiver | $84:9B43 and the horizontal rejection path at $84:9C0E | 2,026 | 2,000 |
| Small explosion | $81:EEB2, continuing animation | 1,430 | 1,400 |
| Rising dash dust | $82:F935 and $82:81B2 | 2,382 | 2,400 |

The common costs include visiting eight weapon slots. The additional
per-shot cost applies to occupied slots. A Flammingle checks weapons
twice at $81:C09A and $81:C0B9. Each Jamminger has one descriptor.
The engine uses the [highway](../x1-intro/highway-graphics.md) rates
for shot dispatch and clipped OBJ parts. The player and scrolling use
the same quiet budget as the stage decoder, with 2,000 clocks per player
part and 22,500 per changed layer column. Prior uploads add 256 per tile.

Both routes have two pursuing Jammingers and one waiting, one visible
Flammingle, two active shots, a small explosion and two changed columns.
The X1 full charge is on its six-part wide cell, assembly $9E image $04.
The number of dust actors, horizontal clipping and preceding transfers
differ. The model charges the following amounts before the next dispatch.

| Route | Controller work | Ten weapon checks | OBJ work | X, columns and prior tiles | Total |
| --- | ---: | ---: | ---: | ---: | ---: |
| Post capsule | 53,800 | 20,000 | 119,587 | 79,288 (48 tiles) | 272,675 |
| Non stop ostrich | 51,400 | 20,000 | 120,803 | 77,496 (41 tiles) | 269,699 |

Both exceed the 267,500-clock budget. The next largest estimated pass is
246,648. The existing pending-main-task state consumes one video input
before starting another stage dispatch. This state and prior tile demand
already serialize with the transfer state.

## Checks and limits

The [dispatch tests](../../../XSharp.Tests/X1PenguinMainWorkTests.cs)
use slots, camera, player image and preceding tile requests from the
captures, then check the prediction against the next sample. The two
Penguin routes contain 192 and 246 updates with an initialized
Jamminger. The same workload calculation predicts no waits on 138
updates from Intro 3, 221 from Intro 4 and 437 from the Kuwanger
elevator. Those three checks cover this subset of actors only.
Production activates this pass for stage 08 under strict X1 transfer timing.

Set `XSHARP_TEST_ROM_X1_REV1` for the ROM checks,
`XSHARP_TEST_X1_CAPTURES` for the alternate Penguin and Kuwanger
captures and `XSHARP_TEST_X1_INTRO_CAPTURES` for the numbered Intro
folders. Run `python -B tools/parity/test_x1_penguin_main_work.py -v`
and filter the C# tests with `FullyQualifiedName~X1PenguinMainWorkTests`.

Instruction path lengths can vary with direction, contact, animation
reloads and projection. In particular the second route has only 2,199
clocks of predicted excess. These measurements do not establish exact
cycle counts, every possible trajectory, or the later vehicle waits.
