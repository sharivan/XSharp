# Strict X1 ceiling resolution after both movement axes

The [wall timing milestone](../wall-fix/README.md) first differed at Iceless198:
XSharp added one vertical pixel at a ledge while native velocity still matched.
That displacement later blocked the original wall kick at206. The retained native
side flags197..206 contain no ceiling contact; this was an engine false positive.

The generic upward sweep resolves Y before moving X. On198, its old horizontal
position overlaps a ceiling tile; after the actual rightward displacement, X's
head has already cleared the tile. The original resolves contact after moving
both axes, so the old-X obstruction must not adjust the final position.

## Original evidence

`../ceiling-source.json` retains reviewed USA1.0/Rev1 source:

- `$84:91CE` resolves horizontal contact and then vertical contact at the moved
  position. `$84:91F5` probes the ceiling at current integer X/Y, center/left/right.
- `$84:9542` corrects only integer Y while retaining the fractional byte.
- The X1 shape at `$86:A552` supplies center00/FF, half-width07, half-height11
  and side inset08; the implementation does not replace it with the X2 hull.
- `$81:84BC` consumes old head contact on the following jump-controller update.
  Its secondary helmet interaction has an explicitly reviewed relocated long
  call in USA Rev1; the raw original/revision bytes remain visible.
- Original WRAM side flags are read from the hash-verified retained scene dump;
  no new emulator session or RAM writes are used by the extraction script.

Only strict X1 enables the existing deferred world-ceiling policy. It tests the
head after both axes, retains speed on the collision update and consumes the
contact on the next controller update. Solid-sprite collision keeps its existing
separate behavior. General X1/X2/X3 defaults remain unchanged.

The native regression covers197..219, including false ceiling clearance and the
following kick. A separate actual-solid-ceiling case verifies that contact still
pushes out and stops the jump on the following controller update. Existing X2
ceiling and corner tests remain regression coverage for the reused solver path.

See the [cross-game review](../../../physics-cross-game-calibration.md) before
promoting defaults. This correction does not establish whole-scene, camera or
console loading/lag parity.

## Production replay

The complete418-input production replay now matches player position and stored
velocity through229, extending the previous197-input prefix. Positions match229
results (54.7847%), velocities320 (76.5550%), and joint motion229 (54.7847%).
Aligned frame zero is excluded and all additional engine fractional bytes are
audited. The first remaining joint difference is230 during heart acquisition.
The maximum observed position errors fall to4.4571pixels X and1.8243pixels Y.
Camera first differs at1 and RNG318; whole-scene fidelity remains unproven.

The full6854-test suite passed with X1/X2 source checks enabled; both the native
ledge and actual-solid-ceiling tests passed. Production host and Sandbox built
without warnings/errors. No new emulator capture, source cadence assistance or
per-frame state correction was used. `xsharp-300.png` is the actual production
render after this correction, rather than an inferred trajectory drawing.
