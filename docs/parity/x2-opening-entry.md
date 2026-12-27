# X2 connected opening diagnostics

[`X2OpeningEntry`](../../XSharp.Gameplay.X2/X2OpeningEntry.cs) connects the
cold jump at `$835C` to the first
[opening](x2-opening-sequence.md), [point](x2-opening-point.md),
[menu](x2-opening-menu.md) and [continuation grid](x2-continuation-grid.md).
It can reach the stage selector's pending setup command or its bypass.
The host's power-on routing and pacing stay unchanged.

## Ownership

Call `X2BootstrapEntry.TakeOpening()` once and pass the result to the
opening constructor. Keep the same RNG, metadata reader and point job
buffers alive. Supply the sixteen retained UI ordinals from before the
[header decision](native-code/x2/x2-shared-00e56b.md). A mismatch applies
the default zero copy. The diagnostic assumes no later writes to those
retained bytes before `$EE66`.

The clock already belongs to an admitted pass. Both the first opening
dispatch and the later selector gate share their incoming passes. The
entry counts only new admissions and serviced NMIs, wrapping the two
counters independently. Use `Opening`, `Point`, `Grid`, `Clock`, the live
RNG and the pad for observation. Let the entry advance them. Moving the
clock independently stops execution at `ClockChanged`.

## Serving a stop

| `Stop` | Owner action |
| --- | --- |
| `Field` | Call `AdvanceField` with the next physical pad sample. A gated NMI still polls the pad. A masked edge preserves the latch and NMI count. |
| `CommandReady` | Also supply the readiness of `PendingCommand`. A failed comparison leaves the oldest command queued. |
| `PointActor` | Pass the intrinsic CPU work of `$8908` through the return at `$890E` to `CompleteActors`. The [point setup](native-code/x2/x2-additional-checkpoints-00.md) then calls selector `$25`. |
| `PortComparison` | Answer just the indicated comparison with `AdvancePort`. A retry takes its own CPU work. Both nonzero-head requests traverse all dependent transfers before the primary. |
| `ChoiceActors` | Supply the final choice-one pass's actor and finalizer work through `$91F5` to `CompleteActors`. The [route](native-code/x2/x2-shared-0084ef.md) continues into grid setup and selector `$1E`. |
| `Confirmation` | Read the edited cells. An external owner supplies the result and intrinsic CPU work through `RejectConfirmation` or `AcceptConfirmation`. Acceptance also requires the owner's complete 45-byte post-entry state at `$1FAD..1FD9`. |
| `SelectorSetup`, `SelectorBypass` | Call `TakeStage()` once. Keep the same clock, RNG, pad, counters, comparison word and unsent command order. On the open branch the selector has completed its eight display lists and still owns a setup request. |
| `NextScene`, `Timeout`, `OtherChoice` | The caller has reached a branch outside this route. |

When `SceneSignalRequired` is true the field also needs the post-actor
`$1F36` byte. The sign bit is tested even on the visit interrupted by
Start. External CPU costs use positive, even intrinsic master clocks.
They exclude refresh, NMIs and waiting for the next field. The entry
retains any unfinished work and requests each intervening controller
sample. Without the actual result or cost, leave the service pending.

## Timing and verification

The [list and opening scheduler](x2-opening-scheduler.md) uses the same
absolute NTSC clock as the [port transfers](native-code/x2/x2-service-008457.md).
The jump at `$8913` and the direct-page change at `$EE2E..EE32` belong to
the returning pass. The latter precedes the three
[grid lists](native-code/x2/x2-shared-00edd8.md). After the first
presentation, a two-count wait still consumes its first admission.
The forced-blank wait, display mask, interruptible `$DA55` clear, inactive
yield and `$96CE` reset wait remain separate. The gate branches on the
external post-entry state. A zero gate never starts a selector list.

Only known command IDs affect the NMI cost. The entry preserves the cold
queue, tracks the Start interruption and the three argument-pair calls
at `$905E`, `$91FA` and `$EF20`, and observes the cursor clear before a
nonzero transfer's first shadow comparison. The diagnostic does not
generate audio, provide a receiver, interpret the grid or derive progress.

[Connected tests](../../XSharp.Tests/X2OpeningEntryTests.cs) use synthetic
resources, explicit service responses and a cold handoff reached through
the public bootstrap control. Long synthetic work stresses crossings.
No elapsed recording interval controls the tests or entry. Run them
with the existing scheduler and clock tests.

```powershell
dotnet test XSharp.Tests -c Release --filter "FullyQualifiedName~X2OpeningEntryTests|FullyQualifiedName~X2OpeningSchedulerTests|FullyQualifiedName~X2BootstrapEntryTests|FullyQualifiedName~X2ContinuationStageWorkTests"
```

This remains a nominal control model. It inherits the opening scheduler's
bounded dispatch and decoder assumptions. Ordinary actor execution,
display finalization, the grid's `$F30B` work, dynamic draw queues and
individual instruction boundaries are not fully timed. A foreground
service that overruns the otherwise idle part of its pass can change
the result. The synthetic route does not establish complete power-on
playback or visual parity.
