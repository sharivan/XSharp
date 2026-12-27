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

## Regression scope

Run the [component tests](../../XSharp.Tests/X2ContinuationGridControlTests.cs)
with the following filter.

```powershell
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X2ContinuationGridControlTests
```

Synthetic cases cover the 320 legal direction combinations, both feedback
outcomes, simultaneous actions, edge filtering, cursor clock, display
overrides and the holds on each side of forced blank. The optional test
uses the same `XSHARP_TEST_X2_OPENING` folder as the opening menu.
It locates the route by state and starts with zero UI ordinals, an
explicit assumption checked against the local grid when setup completes.
All input comes from the BK2. The three list completions, the external
decision and the end of the WRAM clear are observed boundaries. The
test checks every intervening ordinary scheduler pass and display
record. It is an assisted component comparison. It does not establish
independent power-on timing, whole-scene parity or visual equivalence.
