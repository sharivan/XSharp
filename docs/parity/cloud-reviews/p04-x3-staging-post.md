# Catfish worker suspension and player restart

A worker can still be active when the next player update is due.
The [ordinary task return](../../../XSharpShared/Engine/Parity/X3TaskResumeClock.cs)
rejects a live final descriptor. That rejection remains in force.
The new [staging path](../../../XSharpShared/Engine/Parity/X3TaskStagingClock.cs)
starts from the interrupt accepted by the [worker](../x3-staging-worker.md).
It continues the same absolute clock through the normal handler,
the next negative BIT, task selection and the player fetch at $9987.

## Which post reaches the player

The scheduler clears $09CE at $812E before entering the final slot.
The player descriptor has status two and one visit remaining.
The running worker has status three. A waiting loader at $40 is
allowed because it cannot run before the newly posted player visit.

The worker resumes after RTI. The next negative BIT at $8189 saves
the worker stack and reaches $8108 after 472 CPU master clocks.
The successful task selection and restore then cost another 514.
The saved player stack advances from $0138 to $013D. The task count
advances once. The logic count has yet to advance at $9987. A post
already sampled by BIT or BMI takes effect at the next poll.
Retirement without another poll remains a separate path.

The ordinary DMA planner supplies the handler. The camera history
predicts tile payload lengths and the queue cursor checks their total.
An unresolved port, HDMA, missing suspension, stale acceptance time,
different player return or mismatched queue prevents the visit. The
private controls use the same acknowledged port as the CPU probe.

## Controls

The [CPU test](../../../tools/parity/test_x3_catfish_workers.py)
keeps the worker and player stacks live, checks the supplied interrupt
registers, executes the handler and continues the complete low-WRAM
comparison. The [managed tests](../../../XSharp.Tests/X3StagingWorkerTests.Posts.cs)
start each worker interval at its existing measured grant. The earlier
memory observation supplies the player stack and the queues. In the
twelve samples preceding a final write, that write belongs to the
worker and leaves these inputs unchanged. The BK2 supplies P1
independently. The US image, scene and archive digests are checked.

| Recording | Posts | Handler CPU | DMA operations | Bytes | DMA clocks | RTI to player | Total elapsed |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 11 | 102,922 | 40 | 12,992 | 104,958 | 24,550 | 239,510 |
| Neons to Heart Tank | 15 | 153,944 | 73 | 17,024 | 138,036 | 36,394 | 338,334 |
| Climb to body armor | 6 | 64,392 | 33 | 6,976 | 56,630 | 14,098 | 139,280 |

All clock columns are in master cycles. The total starts at interrupt
acceptance and includes DRAM refresh. Each row in the managed fixture
uses the handler CPU and transfer events from the probe. The independent
`dma_cost` and `beam` functions in `native_x3_poll_clock.py` account
for activation alignment and refresh from the acceptance phase.
The 32 returns include 146 DMA operations, 36,992 bytes and 530 stalls.

The CPU controls passed 29/29, including the original task, handler,
Frost Shield and poll checks. The worker cases require
`XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES`.
No movie sample or graphics input is installed into ordinary gameplay.
The preceding actor work, grant prediction and complete presentation
remain outside this comparison.
