# P01. X2 Moth interrupts and the partial palette transfer

Both [paired entrances](p01-moth-entry.md) cover displays 1 through
495. Replaying the original 65C816 handler from each observed vector
predicts **990 of 990** RTI clocks and **2,680 of 2,680** writes to
`$420B` with the correct transfer type, length and master clock.
This is a separate run for each vector. It tests work **after** the
admission decision. Predicting the decision needs the preceding task.

The compiled [normal planner](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs)
and its blocked counterpart agree with **778** RTI clocks.
Their first misses are at 215 in neons (1,108 master clocks early)
and 190 in burner (1,056 early). In each of the 212 differing
handlers the normal planner omits a 96-byte palette transfer.
Clearing only `$A2` in a separate execution of those 212 handlers
reproduces the compiled transfer count, CPU work, DMA work and
end clock in every case. The historical planner is experimental.
The [Windows update](engine-feedback.md#eng-20261229-03) confirms
the local change `074001af` already includes this path and still
observes the first unpaced difference at 484. The figures below
measure only the published planner.

| Observation | Neons | Burner |
| --- | ---: | ---: |
| Held | 25 | 23 |
| Ordinary | 322 | 346 |
| Full | 24 | 38 |
| Partial | 124 | 88 |
| Full with both flags set | 13 | 8 |
| Short ready work | 21 | 29 |
| Executed instructions | 169,834 | 172,285 |
| Channel-zero starts | 1,311 | 1,369 |
| CPU work | 4,201,508 | 4,263,966 |
| DMA work | 2,957,746 | 3,129,030 |
| Managed RTI clocks equal | 371 | 407 |

## Apply the gate before testing palette flags

The [annotated listing](../native-code/x2/x2-service-7e2043.md)
maps ROM `$08:8043` (file `$040043`) to `$7E:2043`. The ordinary
display path tests `$09CE | $09D0` at `$7E:2303`. When the post is
already set, skip video transfers and keep both palette flags. The
pad service still runs. With admission, initialize OAM first. At
`$7E:2079` (ROM `$08:8079`, file `$040079`), A is 8 bits, X and Y
are 16 bits, D is zero and DBR is six. A nonzero `$A1` transfers 512
bytes and clears both flags. Only when `$A1` is zero can `$A2` select
the 96 bytes starting at `$0420`. Either 1 or 2 requests the same
work here. No observed invocation uses fixed fill or inline uploads.

| Runtime | Instruction or group | CPU master clocks |
| --- | --- | ---: |
| `$7E:2076` | `STZ $4304` clears the source bank after OAM | 30 |
| `$7E:2079` | `LDA $A1` and taken `BEQ` when Z is set | 46 |
| `$7E:209A` | `LDA $A2` and untaken `BEQ` for a partial request | 40 |
| `$7E:209E` | Two byte load/store pairs set the index and destination | 92 |
| `$7E:20A8` | Two word load/store pairs set source and count | 120 |
| `$7E:20B4` | `LDA #$01` and `STA $420B` start channel zero | 46 |
| `$7E:20B9` | `STZ $A2` after the transfer | 24 |

The first six rows total **374**. In the planner's convention the
next opcode fetch is already counted at both DMA boundaries. Use
an eight-clock halted cycle and 96 bytes. Subtract **98** from the
following ordinary path, since it already contains 30 + 46 + 46
clocks and only the 24-clock clear remains. The resulting CPU
difference is **276**. Full upload retains its own 312 and 28.
Recompute bus alignment and DRAM refresh for later transfers.
The elapsed deficit ranges from 1,056 to 1,130. A constant addition
would miss subsequent alignment. OAM and partial write callbacks
are 4,910 clocks apart on 166 visits and 4,918 on 46.

## Neons near the two held posts

The last column is the managed RTI clock minus the observed RTI
clock when each calculation starts from that vector. The transfer
count includes OAM. No residual is carried to the next display.

| Display | Service | `$A1` | `$A2` | Starts | Difference |
| ---: | --- | ---: | ---: | ---: | ---: |
| 479 | ordinary | 0 | 0 | 1 | 0 |
| 480 | full | 1 | 1 | 10 | 0 |
| 482 | partial | 0 | 1 | 6 | -1,076 |
| 483 | ordinary | 0 | 0 | 7 | 0 |
| 484 | held | 0 | 2 | 0 | 0 |
| 485 | partial | 0 | 2 | 14 | -1,104 |
| 490 | ordinary | 0 | 0 | 5 | 0 |
| 491 | held | 0 | 0 | 0 | 0 |
| 492 | ordinary | 0 | 0 | 11 | 0 |

At 483 and 490 the whole service agrees. At 484 the earlier task
is still active, so the request survives until 485. A direct charge
at 484 would invert the dependency. The clock difference at 482
alone does not prove that it caused the later loss. Compare the
[interrupted tasks](p01-moth-interrupt.md) separately.

## Bounds and reproduction

The [control](https://github.com/sharivan/XSharp/blob/research/snes-trilogy-native-routines/tools/parity/native_x2_moth_nmi.py) reads
the earlier low WRAM, controller input for this display, absolute
entry clock, CPU registers and tile header lengths. It checks the
general descriptor hash at entry and reads the size words at
`$0503 + 8i`. Each tile consumes its size plus four bytes. No
transfer payload is required. The short command class assumes a
ready device, checked against the read cursor on all 50 admitted
calls with pending work. There is no prediction of peripheral
readiness outside this sample. The auto-read poll uses the first
divider edge at or after H130 plus 33 half-periods of 128 clocks.

CPU work starts at `$7E:2000` and stops before `RTI` at `$7E:2042`.
The CPU comparison includes A, X, Y, D, DBR, S, P and three pad
words. A write callback precedes the six-clock I/O cycle. The
following opcode costs another eight clocks before DMA. A following
`TXA` halts on its six-clock internal cycle for the general queue.
The [X3 clock control](p02-frost-clock.md) shares the bus arithmetic.
No X1 or X3 service equivalence is assumed.

Run `python3 -B tools/parity/native_x2_moth_nmi.py` to check the
[summary](p01-moth-nmi.json) and this page. For the full check
supply `--moth-pairs PAIRS --reference-dir ROOT --assembly-dir BIN`.
Use the private PAIRS and ROOT from the [entry study](p01-moth-entry.md)
and the .NET 9 output containing XSharpShared, XSharp and
XSharp.Gameplay.X2 from `999a448e642383ac27becbd99b747a622864db12`. The command checks both
playback modes and the producer run before comparing the compiled
planners. Use `--write` with all inputs to regenerate the summary
and page. Keep inputs, assemblies and captures outside Git.
