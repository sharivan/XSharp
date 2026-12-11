# Penguin Stage (begin): measured parity, 2026-12-11

This movie is **not reproduced identically** by the current XSharp gameplay
adapter. The result below is a bounded diagnostic, not a whole-scene certificate
or a percentage of project completion. No gameplay physics was changed in this
measurement.

## Original reference

- User movie: `Penguin Stage (begin).bk2`,991 inputs, X1 stage08/checkpoint0.
- Original ROM: USA Rev1, SHA1 `C65216760BA99178100A10D98457CF11496C2097`.
- BizHawk2.11, BSNESv115+. The movie starts from that core's save state; a
  Snes9x state cannot replace it. New independent X1 investigations still use
  Snes9x. Capture ran muted/unthrottled on the private desktop and preserved the
  user's configuration/movie. It used original inputs and read-only WRAM.
- All992 states, including frame zero, are retained. WRAM is compressed
  losslessly in `native/scene.bin.gz`; metadata hashes refer to the decompressed
  bytes. There are no emulator lag frames, but the player's logic counter is
  unchanged through127 input results before initialization. Teleport begins
  at128; the first post-teleport idle state is158.

The source state has an uninitialized player slot at frame zero. The existing
idle/ladder adapter now rejects it explicitly rather than treating zero state
bytes as a playable standing X. An opening/teleport state adapter remains open.

## Production XSharp diagnostic

The production DX9 engine used the actual imported X1/08 package, with
`x1-strict` player, physics and buster profiles, original object-slot policy,
normal collision, and neither GodMode nor NoClip. It was muted. No ROM was
opened by the runtime. This was not an SDL rendering/performance test.

One initial alignment at original frame158 supplies player position, stored
velocity, health, facing, X1 boots when present, camera and RNG. The unchanged
original inputs159..991 then run autonomously: no source-assisted cadence or
per-frame position/state/RNG correction. The initial aligned state is excluded
from the833-input denominator. Original frame numbers are preserved.

The imported map's source hash is the supported USA revision
`449A00631208FBCC8D58209E66D0D488674B7FB1`; the movie uses Rev1. This distinction
is explicit in `engine/report.json`. A matching revision/geometry comparison
is still needed before attributing every discrepancy to a physics algorithm.
Native actor pools, event queues and animation clocks are not imported. The
engine has its normal420-update checkpoint warmup; actor phases can differ.

| Quantity | Exact results out of833 | First differing original frame |
| --- | ---: | ---: |
| X/Y position, all fractional bits |112 (13.445378%) |271 |
| Stored VX/VY, all fractional bits |448 (53.781513%) |398 |
| Position and velocity together |112 (13.445378%) |271 |
| Camera X/Y |222 (26.650660%) |381 |
| RNG seed |127 (15.246098%) |216 |

Velocity or RNG coincidences after trajectory divergence do not repair the
replay. These percentages apply to this conditional suffix only. The full991
inputs, all entities, sprite pixels and complete startup are not certified.

At271, both runs still walk with identical X/VX/VY, but XSharp's Y is one pixel
above the original (`1182` versus `1183`). The subsequent terrain contact keeps
fractional vertical differences. At381, XSharp first loses one horizontal pixel
without a stored-VX difference; camera X follows that difference. At398, XSharp
has already stopped falling while the original still has VY=-1 pixel/update.
At413, XSharp first loses HP; the original keeps16 HP throughout. The XSharp
player eventually dies. The unmatched scene initialization and earlier motion
divergence prevent blaming that later damage on a particular enemy controller.

Standing/pre-walk/walk transition categories also match through270. Native and
engine FSM values have different encodings; the contract compares the reviewed
categories rather than equating their numeric IDs. Exact native animation
cursors/PPU frames are not certified. Frame300 images retain a visual sample,
with different host output sizes; they are not a pixel-difference test.

## Repeatable checks and remaining work

```powershell
python tools/parity/run_x1_penguin_begin_replay.py --movie "C:\Program Files\BizHawk\Movies\Penguin Stage (begin).bk2" --output C:\Temp\penguin-begin-recheck
```

The shared regression runner invokes this production check when the external
movie exists. The protected bounds are motion159..270, stored velocity through
397, camera through380, RNG through215, HP through412, and the standing/walking
transitions through270. The runner also checks rejection of the unsupported
frame-zero startup. Later discrepancies are retained, not asserted as correct.

Next calibration work: support the complete opening state, compare revision
collision data at271, isolate the first ground-contact discrepancy in a focused
strict-X1 regression, and import/align native actor and event state before
claiming whole-scene RNG/enemy parity. Preserve existing X2/X3 calibration and
the bounded Iceless contract while doing so.
