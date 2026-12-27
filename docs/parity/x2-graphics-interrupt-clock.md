# X2 graphics interrupt and sprite command timing

This optional clock covers the normal X2 USA graphics path on the
BSNESv115+ NTSC profile. It does not change engine pacing. The host supplies
the incoming CPU phase, the live queues, and the actor records prepared by
[$D42A](native-code/x2/x2-service-00d25a.md). The
[graphics scheduler](../physics-graphics-scheduler.md) describes the source
of the two interrupted jobs and the remaining whole-scene requirements.

## Which interrupt can run

The native post-main CPU callbacks show the interrupt-disable flag set
throughout both intervals, including every observed instruction inside the
slot-six copies. The shadow loaded at `$7E:269E` and `$7E:26CD` is `$B1`.
Although that shadow enables both timer bits, the H/V IRQ cannot vector
with I set. The incoming [NMI](native-code/x2/x2-interrupts.md) can.
The clock makes no claim about other IRQ configurations or clear-I paths.

In the [core's interrupt logic](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/irq.cpp), the two-clock delay
and four-clock hold expose NMI at H=6 on line 225. Sampling immediately
precedes the last bus or idle cycle. A transition arriving on the last
cycle waits for a later eligible instruction. When the sampled instruction
uses [a replaceable idle](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/wdc65816/memory.cpp), a slow read
adds two clocks. A write to `$4200` changes the enable after its own sample.
Restoring the enable while the VBlank line is asserted can therefore
interrupt after the next RTL. The original driver acknowledges the line at
`$7E:2017` and restores the shadow at `$7E:22E9`.

[The decoder clock](../../XSharp.Gameplay.X2/X2GraphicsDecodeClock.cs)
charges each existing dispatcher step once, including source bank crossings,
the optional validation branch, the second poll for an eighth-token copy
and the final display clear. It checks the sum against the existing CPU
cost. Its physical clock additionally includes refresh, interrupt service,
DMA and the idle substitution. Call `Dispatch` at `$812B` and `Advance` until
`BetweenPasses`. With an object loader, call its ordinary `Visit` before
`Dispatch`. General and palette uploads come from that same loader queue.
Supply extra tile lengths and command status with `SetNextNmi`. A blocked
service leaves pending transfers alone. The API assumes that the host has
already handled earlier interrupt work at the incoming boundary. Nested
or overlapping display interrupts are outside this model.

| Source entry into slot six | Interrupted instruction | Handler entry | Handler elapsed | Next boundary | Remaining |
| ---: | --- | ---: | ---: | ---: | ---: |
| 4641981954 | `$B2DE` INY | 4642133994 | 17846 | 4642153812 | 32 |
| 4767405128 | `$B2DA` STA | 4767569484 | 17838 | 4767588902 | 0 |

The first post reaches another BIT and suspends the task. The second post
arrives inside the last copy and is discarded at `$8125`. The
[dispatcher regression](../../XSharp.Tests/X2GraphicsDecodeDispatcherTests.cs)
uses the native initial clock and resource as inputs. Its assertions cover
these handler entries, durations and outcomes without supplying a particular
interrupted instruction. [Synthetic tests](../../XSharp.Tests/X2GraphicsDecodeClockTests.cs)
move the transition across a final store and across the SEP before BIT.

## Measuring command zero

[The work calculation](../../XSharp.Gameplay.X2/X2Cx4SpriteWork.cs) follows
[page 00](native-cx4-programs/program.md#page-00). Supply the headerless
image, camera Y, the reserved OAM count at `$E4`, and ordered actor records.
For each record, group and frame select the two pointer tables. The calculation
reads only timing-relevant metadata. It counts accepted and rejected
components, mirror paths, every fourth high-table write, the 128-entry exit
and the loop clearing unused entries. No tile or sprite output is produced.

The [device's execution loop](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/hg51b/hg51b.cpp) spends one
clock per instruction. Taken jumps add two and a taken skip adds one in the
[control operations](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/hg51b/instructions.cpp). With the
[reviewed wait settings](native-cx4-programs/README.md), a
[ROM bus request](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/hg51b/registers.cpp) starts with five clocks.
The increment and WAIT fetch consume two, leaving three more for that WAIT.
A program page miss costs 256 word waits. The residency of the previous
program page and that of page zero are separate host inputs. The
[page-select write and command write](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/coprocessor/hitachidsp/memory.cpp)
use different program-bank state.

[The sprite command clock](../../XSharp.Gameplay.X2/X2SpriteCommandClock.cs)
starts at `$7E:2680` with the device idle. It assumes the
[20 MHz oscillator](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cartridge/load.cpp), the
[NTSC colorburst](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/emulator/emulator.hpp) times six, and the core's
[delayed synchronization profile](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/interface/configuration.hpp).
With [scanline synchronization](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp), the running bit
can first change on a line boundary. The first synchronization after a write
accounts for work since the preceding synchronization. The core debits a
whole CPU step before advancing the counter, so work on the device depends
on the step crossing each of the two line edges.

During a masked command wait the two status loops use the same 78-clock
iteration. Nine eight-clock reads split into 4 + 4, followed by a single
six-clock branch idle. The successful page read starts 126 clocks before
the command write. If the write is at horizontal clock H, the preceding
line crossed at phase `(126 - H) mod 78`. The first successful read strobe
is at H minus 90, between 0 and 76. This also applies after a cache miss.
For a later edge L lines away and E physical clocks from that first
edge, the command loop crosses it at `(E - 40L - H) mod 78`. E includes
the odd-field short line. The device receives E plus the last step's
remaining clocks minus the first step's remaining clocks. The intervening
refresh stalls affect only the CPU loop phase.

The model retains the six-clock uncertainty bound outside that uninterrupted
poll sequence. It always bounds the unknown device divider phase. If the
bounds disagree on the retirement line it raises `NotSupportedException`
and leaves the live clock at the device write. The status comparison uses
the [read strobe](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/memory.cpp) four clocks before LDA ends. Only
bit six is predicted. The ordinary case has the existing display post set,
so a deferred NMI uses blocked service and cannot admit a second pass.

| CPU origin at `$CF4E` | Records | Accepted | Device clocks | Page select H | Page reads | Command reads | Slot one |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 4641952254 | 3 | 13 | 2864 | 26 | 18 | 50 | 4641978550 |
| 4767381882 | 1 | 10 | 2407 | 990 | 6 | 33 | 4767401724 |

The [ROM-backed tests](../../XSharp.Tests/X2SpriteCommandClockTests.cs)
use actor register observations and assume resident pages in both windows.
The read counts are outputs. A resident page is consistent with the first
ready sample immediately after the next line in both cases. Cache history
and oscillator selection were not independently captured. Tests also cover
cache misses, the mask/restore interval and a read straddling a line.
[Component tests](../../XSharp.Tests/X2Cx4SpriteWorkTests.cs) use synthetic
metadata to cover clipping, flipping, grouping and early termination.

## Evidence limits

The USA image SHA-1 is `637079014421563283CDED6AEAA0604597B2E33C`.
The LF-normalized private post-main instruction log has SHA-256
`350ED88BA605DEEE029FED5EA406E755E8EDCA9AFBE6FC88A1E24B3B2129064A`.
The corresponding decoder log has SHA-256
`6B202C8037A47CED402683108A29764DA289662F59F57F75A2BDFE143A58677D`.
Source phases are independently observed in the
[task boundaries](gap-graphics-scheduler-boundaries.csv) and
[workload intervals](gap-graphics-workload-phases.csv). These component
checks do not establish initial actor selection, whole-movie timing,
physical hardware behavior or full scene parity.
