# X3 saved scheduler load through the first player visit

The ordinary return assumes an active player. Four X3 inputs instead
start with that player suspended at the initial VBlank edge. The CPU
is partway through LDA $09CE. The [saved access reader](../../../XSharp/Engine/Demos/BsnesCx4Waterbox.cs)
checks the instruction, stack and remaining slow read. The last bus
cycle must still sample the pending NMI at H6 or later.

The [load clock](../../../XSharpShared/Engine/Parity/X3TaskLoadClock.cs)
finishes the in-flight read and accepts the interrupt before $8106.
LDA read zero while the post was clear. RTI restores that result, so
the taken branch and one repeated read cost 54 CPU master cycles.
The usual 530-cycle dispatch then restores the player at $9987,
S=$013D. The first input and display upload use the saved state and
the initial controller row.

| Input | Remaining load | DMA bytes | DMA clocks | First $9987 | Elapsed |
| --- | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 14 | 544 | 4,384 | 4,800,102,568 | 12,920 |
| Neons to Heart Tank | 28 | 544 | 4,376 | 4,512,422,942 | 12,926 |
| Climb to body armor | 14 | 1,056 | 8,496 | 4,972,000,128 | 17,436 |
| Tornado Fang | 22 | 1,056 | 8,496 | 5,638,130,360 | 17,444 |

The [tests](../../../XSharp.Tests/X3TaskLoadTests.cs) verify all four
archive and scene digests. The $9987 fetches and DMA costs come from
the first CPU pass of `native_x3_catfish_cpu.replay`. Only the initial
BK2 state and buttons drive the managed call. The following memory
observations check the task and video counters and both pad histories.
Synthetic cases reject a consumed edge, an unverified residue, a
different player stack and active work in the scheduler.

The saved branch in Frost Shield and staging jump in the Catfish
opening remain separate. This boundary covers the first player
admission only.
