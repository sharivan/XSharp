# X2 receiver visibility at the CPU ports

The [reviewed uploader](native-code/x2/x2-service-008457.md) establishes
the CPU comparison order and the [transfer directory](native-port-transfers/x2.md)
establishes block sizes. The [original structural probes](native-port-transfers/README.md)
supply explicit acknowledgements. They contain no receiver execution times.
The optional [timing adapter](../../XSharp.Gameplay.X2/X2PortReceiverTiming.cs)
combines that structure with the live master clock. The receiver or its
host supplies the first instant each expected reply is stable at the CPU.

## Using the adapter

The connected [bootstrap](../../XSharp.Gameplay.X2/X2BootstrapEntry.cs),
[opening](../../XSharp.Gameplay.X2/X2OpeningEntry.cs) and
[stage scheduler](../../XSharp.Gameplay.X2/X2StageEntryScheduler.cs) expose
`IX2PortTransferOwner`. The underlying cold clock and opening scheduler also
support it. At a pending comparison, call `owner.TryAdvancePort(receiver)`.
The callback observes a read-only comparison containing the selector,
block index and length, sequence or header token, byte index, retry count,
CPU write clocks and the upcoming operand read clocks.

* Return `null` if the required timing is unknown. The call returns false
  and leaves time, cursor and comparison unchanged.
* Return an `X2PortVisibility` in absolute master clocks for the current
  reply. For the readiness word, supply separate times for the low and
  high bytes. Each byte must be stable at or before its own strobe.
* If a duration is measured from this submission's port-zero write, use
  `comparison.AfterWrite(lowDelay, highDelay)`. Omit the second delay
  for a single-byte poll. An initial shadow or selector-zero ready read
  has no preceding write. Use absolute visibility for those cases.
* A true result means one comparison ran. A failed match consumes CPU
  time and can lead to another comparison or a display boundary. The
  owning scheduler continues to handle display work and controller reads.
  The callback must leave the owner and its clock unchanged.

The absolute times describe the start of a stable matching value for the
current request. A receiver with a shorter matching pulse or ambiguous
clock phase must resolve that uncertainty before supplying visibility.
Existing explicit Boolean replies remain available.

## CPU-side windows

The [bus timing](../../XSharpShared/Engine/Parity/SnesCpuBusTiming.cs)
gives eight master clocks for each of three slow instruction bytes and six
for each I/O access. The [read strobe](x2-graphics-interrupt-clock.md)
is four clocks before its bus cycle ends. A single CMP therefore samples
at 26 clocks from opcode start and a word adds the second sample at 32.
STA writes occur at 30 and, for the word, 36. The
[NTSC clock](../../XSharpShared/Engine/Parity/SnesNtscCpuClock.cs) may add
40 clocks between the two bus cycles. An interrupt cannot separate the
two writes of one word store.

| Comparison | First read after the latest $2140 write, intrinsic clocks | Failed comparison |
| --- | ---: | --- |
| $83B6 shadow at $2142 | No submit | 52 clocks, same shadow |
| $83C5 ready word after a mode write | 72 low, 78 high | 180 clocks, resubmit mode |
| $8447 header token, including the terminal header | 26 | 52 clocks, same token |
| $83EB sequence with another source byte to fetch | 214 | 52 clocks, no further prefetch |
| $83FB last sequence | 84 | 52 clocks, same sequence |

After a successful word comparison, each header writes ports 3, 2, 1, 0
in that order. The first three writes precede the token by 244, 158 and
74 intrinsic clocks. A bank rollover after the fourth header byte adds
56 clocks between ports 3 and 2. The same rollover on a data prefetch
raises the first sequence-read distance from 214 to 270. A zero header
count still requires a token acknowledgement. The first header uses $CC.
The next header adds four to the last sequence modulo 256 and repeats the
addition on a zero result. Each data block restarts at sequence zero.

The [tests](../../XSharp.Tests/X2PortReceiverTimingTests.cs) exercise
visibility on each side of the read strobes, retries, terminal headers,
bank crossings, sequence wrap, display service and the five-selector
request. They use synthetic response times. The adapter splits the
existing foreground intervals before the stores without adding work.

## Cold upload interrupt positions

For the three chained requests and the later selector `$11`,
[the cold clock](../../XSharp.Gameplay.X2/X2BootstrapColdClock.cs) runs
[a CPU timing schedule](../../XSharp.Gameplay.X2/X2PortInterruptClock.cs)
from `$837B` through `$8456`. The schedule checks the cost and final
cursor of every interval against the original framing implementation.
Each six-clock I/O cycle and each eight-clock slow read or write finishes
before vector entry. The four separate header stores can straddle an
interrupt. The two bus cycles of the data store stay together. A pending
interrupt that misses the final RTS sample carries into the caller.

[Focused regressions](../../XSharp.Tests/X2PortInterruptClockTests.cs)
place the display transition inside the ready word, an index increment,
a word store, the terminal return and the [cold call chain](native-code/x2/x2-shared-0081df.md).
The first two continuations cost 174 and 78 intrinsic clocks. The first
sets the marker at the end of the 40-clock store at `$8257`, before
`$825D` can start the next request. None of those interrupts admits
another ordinary pass.

Opening and stage transfers still use the nominal display-edge model.
The receiver oscillator phase, reply visibility and command readiness
remain external. The CPU timing alone cannot establish independent
whole-movie timing. No transferred payload or playback device is needed.
