# X2 USA startup work clock

The [startup controller](x2-bootstrap-control.md) can use a continuous
nominal clock from power-on through the first call at `$CE5B`. The driver
stops with the caller's display post still pending. The ordinary diagnostic
can continue through the first three checks under the direct readback
assumption below. Further progress requires host-supplied status reads
and comparison outcomes. These classes have no dependency on a capture,
movie index, renderer, audio device or emulator process.

## Connected entry and explicit stops

Construct [X2BootstrapEntry](../../XSharp.Gameplay.X2/X2BootstrapEntry.cs)
at master clock zero. Inspect `Stop` after every call. The entry owns a single
NTSC clock and controller. Only the external diagnostic may advance them
directly before the handoff. Missing input leaves the entry at that boundary.

| Stop | Host action |
| --- | --- |
| ResetDisplay | Call AdvanceReset once per display edge. Neither reset edge polls the controller. |
| StartupLists | Bind both lists and the retained word via SupplyLists, or call BeginLists with the first physical pad sample. |
| ListRequest | Supply the single request for PendingList and the retained word via SupplyList. The current field has already consumed its sample. |
| Field | Call AdvanceField with one pad sample. A poll during a synchronous transfer keeps the current pass. |
| Diagnostic | Supply the complete service externally or call BeginDiagnosticReadback with the current second-controller B state. The latter requires the ordinary route and faithful local write readback. |
| MaskedDisplay | Consume the physical input row. Call AdvanceMaskedDisplay once, without a pad poll or a new task admission. |
| DiagnosticCommand | Call TryAdvanceDiagnosticCheck with the command, status reads and comparison result, or handle the remainder externally. |
| DiagnosticRegisters | Supply the repeated comparison result with a null command and no status reads, or handle the remainder externally. |
| ReadMarker, RecheckMarker | Supply the live marker before the visits reaching $822D and $8246 respectively. The intervening hold consumes no speculative marker read. |
| Header | Supply the count of unequal bytes in the 32-byte comparison and the resulting setting command. HeaderKnown is false until this decision. |
| CommandReady | Supply a controller sample and the readiness result for PendingCommand together. A negative response preserves the queue head. |
| PortComparison | Supply the outcome at PortPoll with AdvancePort. No controller sample is consumed by a comparison. |
| Opening | Call TakeOpening once. The pass entering $8815 already has its post and polled pad. PendingCommands preserves every unsent command in order. |
| Transferred | The opening owns the clock. The bootstrap cannot run again. |
| UnsupportedMarker, ClockChanged | Stop. The alternate marker route or an external clock change outside the diagnostic is outside this model. |

The [connected tests](../../XSharp.Tests/X2BootstrapEntryTests.cs) first
run the reset and literal-only lists with the retained header still unknown.
They then use an explicitly synthetic return phase and comparison results
to exercise ownership through the jump. They neither determine the external
service duration nor establish independent playback.

## Running the pre-diagnostic path

1. Construct [X2BootstrapReset](../../XSharp.Gameplay.X2/X2BootstrapReset.cs)
   with the host's high-WRAM header comparison. Call `AdvanceToDisplay` until
   `Control` exists. Those edges have no pad sample in the task controller.
2. Pass the reset object, both reviewed list requests and the retained
   validation word to [X2BootstrapListClock](../../XSharp.Gameplay.X2/X2BootstrapListClock.cs).
   Call `Advance` for each subsequent input until `Completed`. The second upload
   is still pending at this point. The driver invokes `BeginFirstPass` itself.
3. Call `AdvanceSetup` per input until `AtDiagnostic`. The two refresh waits
   are separate. The final rise suspends before the diagnostic can run.
   Continue with the same controller and pad at the host boundary.

The BSNESv115+ assumption uses the BizHawk 2.11 core's
[reset sequence](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/cpu.cpp) and
[vector entry](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/processor/wdc65816/instruction.cpp).
Intrinsic work excludes refresh, which the existing NTSC clock applies.
The [startup loops](native-code/x2/x2-boot-scheduler.md) give these counts.

| Work | Intrinsic master clocks |
| --- | ---: |
| Reset and vector | 186 |
| Cumulative work before the first descending store | 168744 |
| 4079 descending word clears | 4079 × 88 − 6 |
| Cumulative work to the first `$8100` poll | 530490 |
| Empty poll with taken branch | 54 |
| Native NMI entry, relocated jump and RTI | 62 + 32 + 52 |

At line 225 the clock has admitted 297900 intrinsic clocks and 1468 word
stores. The predicted first cleared byte is `$1466`. At the following display
edge the CPU has admitted 644788 intrinsic clocks. Subtracting 530490
and taking the remainder modulo 54 puts the registered slot 34 clocks into
the poll. The remaining 20 branch clocks, 62 vector clocks and 32 jump
clocks put the first handler at 664382. These values follow from the
power-on origin and the stated core profile. Phase 34 is inside the
32 through 42 window for the reviewed first taken branch. A different
reset phase requires its own calculation. Later polling follows
the [NMI transition](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/irq.cpp) and last-cycle sampling.

## Startup graphics interrupts

At `StartupLists` the eager `SupplyLists` call binds both payloads without
a poll. Alternatively, `BeginLists(sample)` uses the first normal NMI and
runs the requester through the empty ordinary slots. The first RTI ends
at 676562 master clocks. Slot-zero admission adds 388 intrinsic clocks.
Registration, the wait and the empty slots add 2766 more. Two refresh
stalls bring the first `$812B` dispatch to 679796, line 236 at H=524.

At `ListRequest` the CPU is inside the field. `Control` describes the
admitted requester. No decoder work has been charged. `PendingList` is
`$20` for resource `$0F` and later `$2C` for resource `$24`.
`SupplyList` resumes that dispatch without another pad poll. Use the
same retained `$7F:D000` word for both. `AdvanceField` can reach the
second request after publication and consumption of the first upload.
Missing resource data leaves the clock at the dispatch. An input reader
can continue through the movie independently, but those later inputs
cannot advance the bootstrap while the request remains open.

For the two reset requests, the [connected worker](../../XSharp.Gameplay.X2/X2BootstrapListClock.cs)
uses the [instruction clock](x2-graphics-interrupt-clock.md) from the first
`$812B` dispatch. If the CPU accepts a display interrupt, `AdvanceField`
stops at the end of that instruction. `PendingGraphicsInterrupt` reports
its master clock and whether an implied instruction replaced its idle.
The next sample starts vector entry. A subsequent `$8186` BIT can observe
the new post. A BIT that already executed keeps its original result.

The decoder can compute a private cooperative checkpoint ahead of CPU
time. Its remaining work is charged once after RTI and before another
signal access. The entry exposes neither the checkpoint's produced bytes
nor an intermediate CPU register snapshot. A post made before `$8125`
can be cleared there. A post after the store survives the jump at `$8128`
and admits the requester immediately. A transition too late for that jump
is sampled during the stack restart or the following poll.

The [synthetic tests](../../XSharp.Tests/X2BootstrapInterruptTests.cs)
use literal-only runs and overlapping copies. On the literal-only path
the four interrupting worker instructions end at H=26, 14, 12 and 30
on line 225. The second publication ends at 3182000 master clocks and
the call at `$CE5B` at 7109902. These figures apply to the constructed
streams only. The retained word at `$7F:D000` remains caller input.
The reset clear does not reach it.

The [palette service](native-code/x2/x2-service-018011.md) contributes 424
clocks on entry, 548 per record, 234 per word and 248 on termination. The
ROM-backed test checks the two counts 16 and 64 for `$5E` and 32 for `$12`.
[Display setup](native-code/x2/x2-shared-0087af.md) and
[refresh](native-code/x2/x2-shared-0087fc.md) share their work constants
with the opening. The [rise](native-code/x2/x2-shared-0085f7.md) charges
the saturation branch and the final completion visit separately.

## Interrupt work

[Normal mode](../../XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs) services
[fixed fills](native-code/x2/x2-service-7e219d.md) before descriptors and
tiles. The six bits select 4096, 4096, 4096, 1024, 768 and 768 bytes. A zero
mask preserves the previous work. Each DMA uses the live divider phase.

With a pending display post, [blocked service](../../XSharp.Gameplay.X2/X2BlockedNmiWorkPlanner.cs)
skips the upload and sound paths of the [normal NMI](native-code/x2/x2-interrupts.md).
Its input must be an absolute noninterlaced NTSC clock at handler entry,
including a call delayed within lines 225 through 261. It uses the original
line 225 origin to determine the [automatic read divider](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp),
[busy bit](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/io.cpp) and [read strobe](https://raw.githubusercontent.com/TASEmulators/BizHawk/2.11/waterbox/bsnescore/bsnes/sfc/cpu/memory.cpp).
Each unsuccessful comparison adds 66 intrinsic clocks. Both planners leave
vector entry, the relocated jump and RTI to their caller.

## Ordinary diagnostic with direct readback

At `Diagnostic`, the host may continue to own the entire service. It must
account for time, yields and polls, then call `ResumeDiagnostic` at the
return to `$CE63`. Alternatively, [the ordinary diagnostic clock](../../XSharp.Gameplay.X2/X2BootstrapDiagnosticClock.cs)
assumes an immediately readable register and RAM write, with no device
waits or read faults. It uses the live clock, pad, post and slot-zero task.
The [selector](native-code/x2/x2-shared-13f800.md) consults the held B
button on port two at initialization. A port-one B press cannot select
detailed output. A host with port-two B held must handle the detailed
route externally. The single-player BK2 reader rejects active port-two
buttons.

The [first three checks](native-code/x2/x2-shared-13f8b7.md) use the
[short prefix and suffix](native-code/x2/x2-shared-13fa57.md). An
ordinary success appends no report. A counted wait and empty scheduler
tail cost 1,798 intrinsic clocks. Initialization before that wait costs
1,722 clocks. After scheduler admission the prefix through masking costs
762 clocks and the successful suffix before the wait costs 658 clocks.

| Check | Intrinsic work between the two gates |
| --- | ---: |
| Ten register rows and terminator | 2,398 |
| Sixteen triplets with sixteen patterns | 86,186 |
| 3,072 RAM addresses with sixteen patterns | 12,994,622 |

One matching RAM pattern takes 260 clocks. Each final untaken loop branch
saves six. The RAM check runs to each physical display edge with the NMI
enable bit clear. The pass, pending post and pad remain unchanged through
these edges. The last piece enables interrupts and yields before a new
ordinary poll. Neither input history nor a fixed field count enters the
calculation.

With literal-only test lists, the first masked edge is at 8,526,320
master clocks. There are 12,660,980 intrinsic clocks of RAM work left.
The 37 unpolled intervals include the interval finishing that work. The
next read admits check six, which stops at `$13:F9FD` before the call for
[command $5C](native-code/x2/x2-shared-13f9ef.md). The nominal clock there
is 21,762,558 for the synthetic streams. No busy duration or matching
response is inferred. The private low-WRAM comparison checks the mask and
status bytes through observation 61. Observation 62 has advanced past the
call, so only the shared admission, pad and check selection are compared
to that stop. A separate passive check follows the recorded suspensions
through observation 66 with each clock still stopped before the call.

## Host-supplied command checks

At `DiagnosticCommand`, `TryAdvanceDiagnosticCheck` requires the command
in `DiagnosticClock.PendingCommand`, the complete sequence of status bytes
read at `$00:7F5E` and the outcome of the following comparison. The CPU
uses bit six in each byte. Three clear readings end the initial, page and
command loops of [the shared wrapper](native-code/x2/x2-service-00d25a.md).
The [instruction planner](../../XSharp.Gameplay.X2/X2SpriteCommandWorkPlanner.cs)
charges 708 intrinsic clocks for the wrapper plus 78 per busy retry.
The calling JSL costs another 62 clocks. The wrapper restores the already
masked shadow. The outer gate re-enables NMI after the comparison.

| Stop | Positive comparison | Intrinsic work after the wrapper |
| --- | --- | ---: |
| `DiagnosticCommand` for `$5C` at `$13:F9FD` | 48 matching bytes | 5,866 |
| `DiagnosticCommand` for `$89` at `$13:FA2D` | Three matching bytes | 198 |
| `DiagnosticRegisters` at `$13:F8BF` | Ten matching register rows and terminator | 2,398 without a wrapper |

Supply a null command and an empty status sequence for the repeated
register pass. Each successful call also charges the 658-clock suffix and
1,798-clock wait. An incomplete or extra read, a wrong command, an unknown
or failed comparison, or a crossing of the next VBlank before the scheduler
can enter its display poll leaves the clock and pass unchanged. The host
may take over the remainder and call `ResumeDiagnostic` at `$CE63`.

Two ordinary admissions follow successful checks. After the 262-clock
resume and dispatch, the [terminal scan](native-code/x2/x2-shared-13f800.md)
costs 900 clocks through both returns, sets `$D6` positive and takes the
mandatory 1,798-clock wait. On the next admission, 366 clocks include
the return from the wait, positive branch, cleanup and return to `$CE63`.
The first descending step uses that same pass. The [command tests](../../XSharp.Tests/X2BootstrapCommandTests.cs)
use synthetic responses to verify these transitions and the display
boundary. Low WRAM shows the resulting state changes and counters but
does not establish any command's poll count or return phase.

## Continuing after the diagnostic

The [cold continuation](../../XSharp.Gameplay.X2/X2BootstrapColdClock.cs)
starts at `$CE63`. Pass the same controller, the absolute clock on return,
the number of unequal header bytes and the resulting command byte from
`$7E:FFCA`. The [header comparison](native-code/x2/x2-shared-0082b4.md)
visits all 32 bytes and adds eight clocks for each difference. The supplied
count must agree with the controller's original match decision. This driver
covers the clear cold marker path and assumes it stays clear through both
reads. An altered marker requires the other path in the controller.

* At `Field`, call `AdvanceField` with the next sample. Supply command readiness
  only if `PendingCommand` is present. A failed readiness test leaves the
  command queued. An interrupted service resumes without a new ordinary pass.
* At `Port`, inspect `PortPoll` and call `AdvancePort` with the result of that
  comparison. A negative result takes the corresponding retry branch.
* At `Opening`, the CPU has executed the jump at `$835C`. Continue with the
  live clock and pad in this same pass. A late command can remain pending.

The tile requests at `$823B` and `$828B` take the positive-selector path at
`$8669`. Each record writes four queue bytes and two bytes per source word.
The `$06` records contain 21, 1, 21, 1 and 20 words. Its indirect reads cross
the page 65 times, including the final terminator read. The `$05` records
contain 12 words each with no page crossing. The image-backed test checks
these counts and the terminal `$11` selector. Palette requests follow the
[copy waits](native-code/x2/x2-shared-0084f5.md) in the control flow.

Synthetic immediate responses in the [clock tests](../../XSharp.Tests/X2BootstrapColdClockTests.cs)
still require 30 interrupted NMIs for the three cold uploads at the tested
entry phase. This is a lower-bound experiment with a synthetic diagnostic
return. The tests also hold the ready comparison across multiple interrupts
and leave a command waiting for another field.

Inside [the uploader](../../XSharp.Gameplay.X2/X2PortInterruptClock.cs),
the CPU finishes the instruction that samples NMI before entering the
blocked handler. The [cold chain](native-code/x2/x2-shared-0081df.md)
keeps this interrupt state across the returns and calls at `$824F..8264`.
The store at `$8257` changes the cold marker before the second call.
A host inspecting the controller at a display boundary can distinguish
those events. The surrounding short scheduler paths and the external
diagnostic still require their own timing assumptions.

## Outstanding timing dependencies

Cx4 status reads and comparison results remain external. A command spanning
an additional display, detailed output and faulty device readback also
require an external service.

The [port transfer work](../../XSharp.Gameplay.X2/X2PortTransferWork.cs)
tracks [CPU comparisons](native-code/x2/x2-service-008457.md), byte counts
and bank crossings from the [reviewed framing](native-port-transfers/x2.md).
Its constructor charges through the first comparison boundary. Each
`Advance` takes the outcome at that boundary. The caller supplies port
acknowledgements and schedules refresh and interrupts separately. No
payload or receiving-device behavior enters this calculation.

Connected schedulers can instead use the [receiver visibility adapter](x2-port-receiver-timing.md)
to compare externally supplied response times against each CPU read strobe.
An unknown response leaves the current comparison pending.

| Request | Opaque bytes | Blocks | Intrinsic lower bound for `$837B` through RTS |
| --- | ---: | ---: | ---: |
| `$00` | 2803 | 2 | 843902 |
| `$01` | 7054 | 1 | 2121018 |
| `$02` | 24244 | 3 | 7279610 |
| `$11` | 356 | 1 | 111618 |

These bounds suppose immediate success on every comparison. They exclude
outer calls and selector work. A failed ready comparison adds 180 clocks,
other retries add 52. The low-WRAM samples omit the port echoes and high-WRAM
header. The assisted test therefore still supplies service boundaries after
`$CE5B`, separately from the ordinary diagnostic test. End-to-end
independent playback remains unverified.
