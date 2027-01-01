# Catfish worker retirement and the idle scheduler

The 42 [worker grants](p04-x3-staging-grant.md) lead to 32
[interruptions](p04-x3-staging-post.md) and ten uninterrupted
retirements. The original interrupt interface correctly rejected
the latter. Each completed worker now retains the absolute boundary
after the final jump from $B816 to $815A. A last literal or copy
interrupted before that boundary cannot use this path.

The [release clock](../../../XSharpShared/Engine/Parity/X3StagingRetirementClock.cs)
starts at $815A. The task selects its own descriptor and clears it.
The search advances past $60, clears $09CE again at $8128 and reaches
$80FB after 276 CPU master cycles. The ordinary stack setup reaches
the first poll at $8103 after another 82. Both paths use the same
polling loop. A vector before TXS uses the worker stack. A vector
after TXS uses the idle stack at $02FF.

If the vector interrupts the read, the zero flag on return still
describes the earlier unposted state. The branch runs once more.
Six returns to $8106 therefore need 584 CPU clocks from RTI to
$9987. Four returns to $8103 need 562. Both restore S=$013D.
Two final jumps also cross DRAM refresh, so starting a new clock
at the old jump counter plus 24 would misplace the next interrupt.

## Controls

The [CPU probe](../../../tools/parity/test_x3_catfish_workers.py)
checks the live worker, scheduler and player stacks, counts both
pieces of the release and measures each normal handler. The
[managed fixture](../../../XSharp.Tests/X3StagingWorkerTests.Posts.cs)
continues the exact clock from the worker. Its display observation
supplies the released descriptor, saved player and upload queues.
The BK2 supplies the next controller sample. The following observation
checks the stacked PC, input words and counters. The interrupt acceptance
and empty poll counts use the independent wait calculation in
`native_x3_poll_clock.py`. The elapsed assertion ends at the next $9987.

| Route | Ends | Empty polls | Scheduler CPU | Handler CPU | DMA operations | Bytes | DMA clocks | Refresh stalls | Elapsed |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 3 | 4,591 | 250,674 | 25,348 | 8 | 3,072 | 24,772 | 228 | 309,914 |
| Neons to Heart Tank | 4 | 4,738 | 259,532 | 34,410 | 12 | 4,512 | 36,388 | 248 | 340,250 |
| Climb to body armor | 3 | 3,242 | 177,828 | 22,890 | 4 | 1,728 | 13,936 | 162 | 221,134 |
| Total | 10 | 12,571 | 688,034 | 82,648 | 24 | 9,312 | 75,096 | 638 | 871,298 |

Time is in master cycles. The [negative cases](../../../XSharp.Tests/X3StagingRetirementClockTests.cs)
reject stale clocks, unfinished releases, earlier vectors and a
VBlank during the release before $80FB. The three private recordings
use the same image and capture root as the earlier grant test.
The following loader visits that copy staged data remain separate.
This comparison does not establish presentation parity.
