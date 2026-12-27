# X2 continuation route timing

The optional [scheduler](../../XSharp.Gameplay.X2/X2ContinuationStageScheduler.cs)
covers the open [selector branch](native-code/x2/x2-stage-select.md)
through the [eight setup lists](native-code/x2/x2-shared-00bc9c.md).
It uses the ordinary X2 task slot, the existing slot-six graphics worker
and the shared NTSC clock. This component leaves engine pacing unchanged.

## Clock ownership

The [foreground counts](../../XSharp.Gameplay.X2/X2ContinuationStageWork.cs)
start after slot zero resumes. They exclude refresh and interrupt work.
At the grid return, charge `GridReturn` once from `$EE04` through the
`$96CE` setup wait, including the shared reset. The nominal cost is 319404
master clocks. The following normal NMI sees `$A3=7`, so the host accounts
for all three fixed fills before resuming the gate.

Use the [stage transition](x2-continuation-grid.md) to obtain the
post-entry selector. After its slot resumes at `$96D1`, pass the open
selector, list provider, live clock, current port latch, retained graphics
word and busy-poll count to `X2ContinuationStageScheduler`. It charges the
305092 clocks of `OpenGate` itself. That includes the second `$DA55`
clear, the call through the scene table and the direct-page alignment
penalty at `$BC6E`. Its first admission includes the already serviced poll.
Its NMI counter counts only subsequent interrupts.

Call `AdvanceField` for each later field. A busy foreground can poll the
controller without admitting another task. The decoder may also yield
or retire before the next signal. Each list uses a single transfer.
The final list's terminator crosses from `$06:F9FB` to `$06:FA00`.
After a list retires, publication and the list's own suspension precede
the next transfer. At `SetupCommand`, stop and return control to the
selector owner. The subsequent palette, Cx4, command and actor work is
external. This is a model of admissions and control transitions. It
does not measure exact interrupt timing inside a worker step.

## Tests

The [work tests](../../XSharp.Tests/X2ContinuationStageWorkTests.cs)
cover both NTSC field lengths. The [scheduler tests](../../XSharp.Tests/X2ContinuationStageSchedulerTests.cs)
also use small synthetic lists. With `XSHARP_TEST_ROM_X2` and
`XSHARP_TEST_X2_OPENING` set, the capture case uses the original controller
rows, the source lists and one observed gate boundary with preexisting
inventory. It assumes an even initial field, zero retained graphics word
and zero extra busy polls. It predicts all subsequent list waits and
worker admissions up to the setup command without using later observations
as timing inputs. The wider grid comparison still needs external completion
signals and a post-entry inventory. Neither case establishes whole-scene parity.

```powershell
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X2Continuation
```
