# X2 continuation grid control

[`X2ContinuationGridControl`](../../XSharp.Gameplay.X2/X2ContinuationGridControl.cs)
models the US revision's [route one](native-code/x2/x2-shared-0084ef.md)
after [opening menu](x2-opening-menu.md) choice one. It ends when the
grid returns to the caller at `$00:922F`. It does not load a stage.

## Calling the control

1. Supply the sixteen UI ordinals for the [setup copy](native-code/x2/x2-shared-00edd8.md)
   at `$EE66`. The preceding [display reset](native-code/x2/x2-shared-0087af.md)
   clears brightness at `$87F4`. For each `SetupList` request, call
   `ResumeAfterList()` once after the complete list and its following
   scheduler wait. These lists can perform work across multiple fields.
2. Poll the controller independently with `X2OpeningPad.Poll`. While
   `Delay` is nonzero, call `Advance(pad.Pressed)` once per admitted
   ordinary scheduler pass, including when the delay is two. Both the
   [rise](native-code/x2/x2-shared-0085f7.md) and the
   [descent](native-code/x2/x2-shared-008619.md) suspend presentation.
3. At `Confirmation` the visit stops before the external service at
   `$00:F163`. `Cells` includes the current edit while the display
   retains its previous poses. Only an owner with an external result
   can call `ResolveConfirmation(accepted)` to finish that same visit.
   If unavailable, leave the request pending. The controller has no
   default decision, progress interpretation or persistence side effect.
4. After the descent, forced blank and the `$A3` mask each have a
   separate wait. At `Clear` the owner runs the non-atomic `$DA55`
   clear, then calls `CompleteClear()`. The inactive path waits once
   before `Returned`. No further pad events belong to this instance.

## Input and display

The [direction handler](native-code/x2/x2-shared-00ee81.md) tests both
vertical edges before it tests horizontal eligibility. It wraps the axes
afterward. In the UI action range `$00:EE9A..EEE2`, B decrements a
cell modulo eight and skips Y's increment. On the fifth row B falls
through to Y, which requests confirmation there. Start also requests
confirmation after any same-visit edit. These are the physical BK2
bindings B = `Keys.JUMP` and Y = `Keys.SHOT`.

The [cursor](native-code/x2/x2-shared-018256.md) caches the current
position before accepted feedback moves the scene to row four.
Its group `$55` [clock](native-code/x2/x2-service-08c690.md) ticks
even when feedback suppresses its draw request. Both cursor poses
have six records of six ticks each, starting at `$2F:D142` and
`$2F:D156`. Changing grid rows preserves this clock. Changing from a
grid cell to the control row or back restarts it.

[`GetCell`](native-code/x2/x2-shared-00f418.md) exposes positions and
logical display ordinals. The [marker](native-code/x2/x2-shared-00f4f5.md)
has its own pose. The temporary presentation override leaves the edited
ordinals intact. This is a UI-level projection. It omits the separate
`$F30B` data service and intermediate scratch format, palette controls,
queue admission, drawing, audio and the enclosing CPU scheduler.

## Return to the stage selector

After an external acceptance, create
[`X2ContinuationStageTransition`](../../XSharp.Gameplay.X2/X2ContinuationStageTransition.cs)
from the grid and the 45 post-entry bytes at `$1FAD..1FD9`.
Call the transition's `Advance()` on subsequent scheduler passes.
Keep polling the same pad and complete the grid clear as above.

At `$922F` the [mode dispatch](native-code/x2/x2-stage-route.md)
enters `$9639` with `$D0=2`, skipping the fresh-game initializer.
The same visit marks submode one and runs the
[display reset](native-code/x2/x2-shared-00859d.md), clears
`$09D8..1F75`, disables the [HDMA descriptors](native-code/x2/x2-shared-0087fc.md)
and requests the final `$86CD` wait. A host with a low-WRAM shadow
can project these writes with `ApplySetup` while `SetupDelay` is one.
The host remains responsible for device operations and elapsed time.

The next admitted pass publishes
[`Handoff`](../../XSharp.Gameplay.X2/X2StageProgress.cs) at the
[`$96D1` gate](native-code/x2/x2-stage-select.md).
Its `Selector` owns further control. The snapshot preserves all eleven
weapon words, raw equipment and tank bytes. Only bit 14 of the first
eight words contributes to the selection mask. No progress is derived
from UI cells.

## Regression scope

Run the [grid](../../XSharp.Tests/X2ContinuationGridControlTests.cs) and
[stage entry](../../XSharp.Tests/X2ContinuationStageTests.cs) tests together.

```powershell
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X2Continuation
```

Synthetic cases cover the 320 legal direction combinations, both feedback
outcomes, simultaneous actions, edge filtering, cursor clock, display
overrides and the holds on each side of forced blank. The optional test
uses the same `XSHARP_TEST_X2_OPENING` folder as the opening menu.
It locates the route by state and starts with zero UI ordinals, an
explicit assumption checked against the local grid when setup completes.
All input comes from the BK2. The three list completions, the external
decision, the post-entry inventory and the completion of the WRAM clear
are observed inputs. The test follows intervening scheduler passes,
display records and inventory retention through the first phase-two
selector pass. The eight [list waits](native-code/x2/x2-shared-00bc9c.md)
and the final setup command use observed task returns. This assisted
comparison does not establish independent power-on timing, whole-scene
parity or visual equivalence.
