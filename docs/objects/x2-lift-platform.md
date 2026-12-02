# X2 Lift Platform presentation

## Distance retirement and placement re-entry (2026-12-02)

The runtime previously left moving platforms alive indefinitely: their neutral
object base did not enable distance retirement. They could travel away from
their authored position and consequently never become eligible to spawn again.

The X2 routine29:B8AA calls00:D813 before movement. It admits integer actor
origins in the half-open camera-relative rectangle X[-64,320), Y[-64,288),
using unsigned16-bit subtraction/addition. Outside that rectangle, the native
actor selects cleanup state04.29:B9BA clears all three thrusters and00:DB4B
clears the event occupancy and actor, allowing the placement to re-enter later.
This is an extended live region, so leaving the visible viewport alone does
not immediately remove the platform.

The imported-object base now enables the existing KillOnOffscreen property by
default, matching the enemy default. Explicit persistent controllers (including
the Kuwanger elevator and the Ride Armor) retain their own opt-outs.
LiftPlatform performs its source check before the movement controller,
using the existing KillOnOffscreen policy and RetireForProximity lifecycle.
Placed platforms use entering camera columns, and engine cleanup resets the
placement origin. Spawn initialization resets the route and creates three fresh
thrusters. Custom placements can still disable KillOnOffscreen explicitly.
No new persistence field or level re-export is required for this controller fix.
The source receipt/regeneration script includes the bounds and cleanup evidence.

Validation:19 focused platform cases and5404 engine tests pass (34 existing
skips). The muted D3D9 host on packaged X2/01 passes distance retirement,
original-placement column re-entry, fresh helpers, snapshot continuation and
unchanged asset-cache counts. The Sandbox rebuild completes without warnings.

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
