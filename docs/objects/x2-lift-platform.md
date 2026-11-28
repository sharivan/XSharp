# X2 Lift Platform presentation

The Gator platform has a body and three independent native stage effects. Body
arrow mirroring is separate from flame mirroring: flag40 mirrors the body's
horizontal arrow, while only the right-side flame is mirrored. Copying the body
direction to every helper would put the exhaust on the wrong side again.

Parent29:B824 allocates effect10 in the1818..1D18 stage-effect pool three times,
initializes subtypes27/28/29 and retains their addresses. Initializer03:EAC3
resolves DB06:E7EF rows to graphics9D, sheet7E, selectors0/3/4 and attribute02.
State0C at03:EB98 consumes a pending selector request, otherwise advances the
native three-byte animation. Byte03 gates drawing independently of the clock.

Parent29:BA18 reads three selector/visibility pairs from06:DBCD on route entry:

| Route kind | Lower effect | Left effect | Right effect |
| --- | --- | --- | --- |
| Up | selector0, visible | selector3, hidden | selector3, hidden |
| Right | selector1, visible | selector3, visible | selector3, hidden |
| Down | selector2, visible | selector3, hidden | selector3, hidden |
| Left | selector1, visible | selector3, hidden | selector3, visible |

Selectors0/1/2 use atlas images0..2,3..5 and6..7. The side jet uses8..10, with
two-update durations. Hidden clocks still advance. Requests reset the clock at
route admission; boarding's temporary eight-update vertical response does not
invent another request merely because actual velocity changes. Parent29:B9D3
copies integer X/Y, and29:B9BA removes all helpers when the placement retires.

XSharp shares the precached platform atlas/palette among its body and three
non-solid helper sprites. Clocks, visibility, requests and parent references
survive snapshots. Helpers cannot spawn independently by proximity and are
removed with the body. Initialization admits all three slots together; capacity
refusal uses normal deferred cancellation and one warning.

Regenerate routes, requests, animation scripts and the bounded source receipt:

```powershell
python tools/parity/extract_lift_platform_source.py
```

This uses the existing C# EnemyExtractor for assembly7E's ten selectors. It does
not introduce a runtime ROM dependency or require re-exporting levels: packaged
placements already create this optional game-specific class.

Ten headless cases passed, covering all five initial routes, arrow direction,
24-update helper cycles, side mirroring, non-solid behavior, positions, draw
priority and parent removal. The combined runtime follow-up group passed80 cases.
A muted DX9 smoke on packaged X2/01 passed right/left/up requests, rendered host
updates,12-update save/restore continuation, parent cleanup and unchanged asset
caches. Whole-scene SNES ordering and original stage-effect pool pressure remain
outside this scoped presentation validation.
