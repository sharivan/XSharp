# P04 • Catfish's staging worker across 32 NMIs

The Catfish recordings contain **32 interruptions in the last scheduler
slot** during live play. Both counters advance at each of these positions.
The object loader is still waiting, yet X, enemies, effects and camera
can run again. A replay which runs the worker to completion on the first
visit changes the control bytes and stack immediately.

The [CPU checks](../../../tools/parity/test_x3_catfish_workers.py)
execute 155 consecutive updates in five intervals. Each begins with
one prior observation. Every comparison includes all 8,192 low bytes.
The [scheduler](../../../tools/parity/native_x3_catfish_scheduler.py)
tracks 64-byte return stacks independently, checks the active return
words, and runs the original suspension and resume code.

| Start | Compared | Active worker NMIs | Object set and final $F9 |
| --- | --- | ---: | --- |
| Climb | 526–541 | 6 | 04, $0A20 |
| Heart Tank | 177–212 | 0 | Meter and wall request |
| Heart Tank | 304–327 | 11 | 02, $1200 |
| Neons | 388–458 | 14 | 02, $1200 |
| Neons | 617–624 | 1 | 03, $0180 |

## When a worker shares a post

On a group change the [loader](../native-code/x3/x3-service-00b1dc.md)
puts the [staging worker](../native-code/x3/x3-resource-worker.md)
at offset $60. The descriptor at $40 waits with status two. The new
owner at $90 has status three and $F5 is one. The scheduler cleared
$09CE at $00:812E before entering that owner. An NMI during the work
therefore encounters an open gate.

After the NMI the worker continues from its own stack. A subsequent
negative bit test at $00:8189 sends it through $00:819E, storing S.
The jump at $00:81A0 returns to the scheduler with the post pending.
The scheduler can immediately admit another pass. Compare the
[earlier submission interruptions](../native-x3-catfish-posts/README.md)
where $09CE still holds $FF and the NMI cannot supply a new task.

A small dependency matters here. The [buffer initializer](../native-code/x3/x3-shared-00a21d.md)
at $00:A4BD supplies $2000 at $7F:D000. The worker compares its combined
produced and remaining length against this word at $00:B7C9. An
uninitialized zero in that location can change carry and leave a wrong
saved status at $02BD even with identical counters and positions.
This fixture uses the result of the initializer. The observed carry
alone would only constrain the comparison word.

At Heart Tank 322 the interrupted PC is $00:818E. The worker can visit
it twice with identical A, X, Y, status and stack depth. After a reference
in the eighth decision slot the copy poll returns through $B7DF. The
group poll then returns through $B764. The latter is the observed
position. The active return at S+1 and the zero budget in $FE distinguish
the two. Taking the first candidate would save a different pair of
cursors on the next suspension.

## A memory sample and its following interrupt

The [vector table](../../../tools/parity/native_x3_catfish_workers.py)
contains observations at $7E:2000 from separate private runs of the
three sources. The [scene reader](../native-x3-wall-posts/README.md)
checks the movie and memory digests and supplies P1. For a worker
interruption the probe uses PC and indexes to locate the visit, then
checks the complete register tuple. In the ordinary scheduler wait it
uses the poll phase from $02FD. All comparisons are conditional on
these measured positions. The timing of the beam remains a separate
question.

At 12 of the 32 positions the last write before the NMI falls **after**
the memory observation. The test explicitly compares the earlier state
and then executes the intervening instruction or pair of instructions.
Only the PC at the interrupt was measured directly. The earlier PC is a
compatible instruction boundary determined by the memory ordering.

| NMI | Earlier instruction in bank $00 | Interrupted PC | Change |
| --- | --- | --- | --- |
| Climb 532, 533 and Heart 306 | $B779 | $B77B | Shift the next decision into carry |
| Heart 307 | $B7F9 | $B7FD | Decrement the word balance and restore byte A |
| Heart 311 | $B7BF | $B7C1 | Store the reduced balance |
| Heart 323 | $B7E2 | $B7E4 | Spend a decision slot |
| Neons 435, 449 | $B781 | $B783 | Write the copy counter |
| Neons 437 | $B802 | $B806 | Decrement the slot budget and branch |
| Neons 439 | $B7D8 | $B7DB | Push the two bank bytes |
| Neons 442 | $B762 | $8187 | Push the active return |
| Neons 448 | $B795 | $B798 | Write the distance byte, then increment Y |

## Heart Tank and the platform

The earlier Heart Tank span uses the [seven meter attributes](../native-code/x3/x3-life-cycle.md)
written before contact. At 195 the pickup reads those attributes at
$01:EA26. HP still reads 20. By the [wall request](../native-x3-wall-posts/README.md)
at 209 it reads 22. In the climb the first worker request in the new
group uses key $70 for the [stationary deck](../native-x3-gravity-deck/README.md).
Its admission occurs later at 650.

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image and
`XSHARP_TEST_X3_CAPTURES` to the private parent of the scene directories.
Run `python3 -B -m unittest -v test_x3_catfish_workers` from `tools/parity`.
