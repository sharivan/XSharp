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

## Power-on reference on Linux, 29 December

The two independent normal-speed runs of *Chop Register Floor Travel
With CSG* start without a saved state or SaveRAM. Both used BizHawk
2.11 with BSNESv115+, the USA X2 revision, a verified CX4 loaded by the
core and a private read-only movie. Sound was off, clock throttling on,
speed 100% and frame skipping off. The movie omits the CX4 header.
The [separate power-on check](../../tools/parity/linux_x2_power_reference.py)
requires the firmware digest and the emulator's active firmware receipt
even in this case. The ordinary importer still requires a saved state.

From zero through input 7,600 both runs produced identical 8,192-byte
WRAM samples and identical player traces. The low-WRAM digest matches
the [published receipt](movie-wram-receipts.json) and the independent
stepped check reported in the shared research branch at `460f1453`.
The two normal-speed Linux traces also agree on all 43 post-input lag
flags at 1, 2, 25 through 61, 681, 4938, 4954 and 4960. The last sample
is stage 05, mode 04, submode 04. Both runs reported two X11 BadMatch
warnings and no Waterbox hash mismatch. No image comparison follows
from these observations.

For a new measurement use a new private directory. To verify an existing
measurement run the same command without `--capture` and the source
options. The optional adapter supplies the managed opening controls.

```sh
python -B tools/parity/linux_x2_power_reference.py "$PRIVATE/x2-reset" --capture --adapter \
  --emulator "$EMUHAWK" --movies "$XSHARP_TEST_MOVIES" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
export XSHARP_TEST_X2_RESET_LINUX="$PRIVATE/x2-reset"
export XSHARP_TEST_X2_OPENING="$PRIVATE/x2-reset"
(cd tools/parity && python -B -m unittest test_linux_x2_power_reference test_linux_movie_audit)
```

The generic saved-stage replay still rejects this startup mode.
Connecting the reset, opening and stage-entry routines to live gameplay
with the original input edges and dispatch timing is outstanding.
The comparison has no verified XSharp frames for this recording.
