# P04 • One Begin task across 36 interrupt reentries

The [interlude test](../../../tools/parity/test_x3_catfish_interlude.py)
extends the [opening marker check](../native-x3-catfish-opening/README.md).
It starts at observation 37 and compares 1,609 bytes of control, input,
player and effect state at each observation 38–75. The external operation
remains opaque. These are partial CPU comparisons. The count of transitions
verified against all 8,192 low-WRAM bytes stays at 11,412.

## Where the game task stops

NMI 38 admits one task pass. From $00:8106 the CPU executes 131 instructions
to $00:9B9B, just before the stage-dependent read and tail jump at $00:9B9E.
The [stage logic](../native-code/x3/x3-life-cycle.md) has installed phase 2
at $D2 and cleared $D3. Stack pointer $013B leaves the original near return
to $00:998C at $013C. Task zero is running, with $09CE set, task counter
190, logic counter 30 and interrupt counter 7.

The test never enters the external routine. At each observed reentry it
supplies the interrupted PC, stack pointer, flags and indexes. It uses a
zero accumulator sentinel. The program never reads the interrupted A from
the private log. It executes the [relocated NMI](../native-code/x3/x3-interrupts.md)
through register restoration and checks the status and return PC on the
stack. All 36 visits skip $7E:2409, call the pad reader at $7E:25DC,
repost $FF and advance $09CF. Each takes 85 instructions before RTI.
The intrinsic estimate is 2,380 master clocks per visit, excluding hardware
entry, refresh and RTI. No DMA starts on this path.

| NMIs | S at $7E:2000 | Observed control |
| --- | --- | --- |
| 39–69 | $0131 | 31 returns to the external loop |
| 70 | $0137 | One return to $00:8427 |
| 71–74 | $0137 | Four more returns to the loop |

The loop PCs are $00:8450 (12), $00:8453 (22) and $00:8455 (1).
Across 30 adjacent pairs, X decreases by 382 and Y increases by 382.
These intervals run from 39 to 44, 45 to 50, 51 to 68 and 71 to 74.
The observations do not establish a constant throughput across boundaries.

## Where the scheduler resumes

After NMI 74 the probe supplies the external return registers P=$35, X=0
and Y=$C9 from the saved task context. The active return word still leads
to $00:998C. In 95 instructions the [scheduler](../native-code/x3/x3-shared-00816e.md)
saves task zero with status 2, delay 1 and S=$0138, clears $09CE at
$00:812E and reaches $00:8103. NMI 75 takes the next ordinary task pass
from this computed control state. The test never reloads observation 74.

The compared ranges are $0030–00A0, $00A8–00B3, $00D0–00D3,
$09CB–09D0, $09D8–0A97, $1818–1D17, $1E18 and $1F63. At 74 the
five active saved bytes at $0139–013D are also checked against the
expected save layout. They include the supplied external return registers.
The test uses the three private inputs listed in the opening check.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_interlude
```
