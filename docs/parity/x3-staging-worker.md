# X3 • Catfish staging after player admission

The private reference for the three routes starts at each saved CPU,
uses the input log once and carries CPU state across successive returns.
The CPU probe in the research branch (through `60ddf7b9`, see
`docs/parity/native-x3-catfish-workers/README.md`) checks the initial
8,192 low WRAM bytes and those of every later sample against BSNESv115+.
On these runs $09CB and $09CC can both advance even when the graphics
job has not finished. Holding the player for the whole job loses an
admission. Finishing that job immediately loses a worker stack.

| Route | Inputs | Requests at $00:B730 | Worker interruptions | RTI to BIT, CPU master cycles |
| --- | ---: | --- | ---: | ---: |
| Heart Tank | 481 | $28, $29, $08 | 11 | 280–3,142 |
| Neons to heart tank | 701 | $28, $29, $08, $36 | 15 | 22–4,164 |
| Climbing to body armor | 1,363 | $70, $88, $89 | 6 | 254–2,032 |

`X3StagingWorker` follows the control bits and back-reference lengths
from the private image. It counts the source bank carry, the $7F:D000
comparison initialized by $00:A4BD, both polls on the eighth copy and
the stack changes around $00:8189. A post received on BIT or BMI is too
late to change that branch. A last literal can retire without another
test. After suspension the worker continues with its own control byte,
copy phase and source pointer on the next visit.

`X3StagingWorkerTests` starts each slice at a measured scheduler grant,
either $00:B730 or the restored $00:8159. It checks the predicted
return PC, stack pointer and beam at interrupt acceptance, CPU work
left before BIT, work to dispatch and retirement after the final
$00:B816. The 472 cycles after BIT are independent of the interrupt
handler and DRAM refresh. The three private tests require
`XSHARP_TEST_ROM_X3`. Synthetic inputs exercise the neighboring polls,
a bank carry, malformed data and a pending interrupt during retirement.

These tests cover the last scheduler slot. They supply its grant time.
They do not predict the preceding actor work, change ordinary playback,
emit tiles or certify the rest of the scene. The low-WRAM comparison
belongs to the reference CPU. Graphics, actor visibility, order within
each layer and the live renderer require their own comparisons.
