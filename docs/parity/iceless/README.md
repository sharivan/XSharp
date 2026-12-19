# Iceless movie baseline —2026-12-07

The table below preserves the original baseline. The subsequent
[source-backed X1 ladder repair](ladder-fix/README.md) advances the exact-motion
prefix from52 to73 input results. The subsequent [native walking correction](walking-fix/README.md)
advances it to111. The [strict X1 jump correction](ground-jump-fix/README.md)
extends the exact-motion prefix to122. The [strict X1 wall timing correction](wall-fix/README.md)
advances it to197. The [strict X1 ceiling correction](ceiling-fix/README.md)
extends it to229. The [strict X1 heart acquisition correction](heart-fix/README.md)
extends it to318 and matches HP/RNG throughout. The [strict X1 floor/landing correction](landing-fix/README.md)
matches all Y/VX/VY results; a native stale-slot platform carry leaves a one-pixel
X difference from319, and full-movie parity remains incomplete.

**The current XSharp execution does not reproduce this recording exactly.**
At the original baseline below, the engine stayed below Kuwanger's heart.
The linked corrections now reach and collect it, but remaining motion and camera
differences still prevent a complete parity claim.

The user's `Iceless.bk2` contains418 input frames and begins from a BSNESv115+
save state in X1 USA Rev1, stage7/checkpoint1. Its SHA256 is
`690C286E9D5C13BA36126C255EDEA7D624F21DA3D5D95ECB71FC28FD42DF753F`.
The exact movie/core/ROM were replayed privately with sound muted. The original
capture only reads state and advances ordinary movie input; no RAM writes,
input replacement, stage teleport or overclock was used. There were zero lagged
frames and zero held gameplay-clock updates.

The engine used the production X1 strict profile, X1 boots and the current
standalone Kuwanger asset. Frame zero was aligned once: paused ladder state,
position, velocity, health, camera and RNG. The replay thereafter applied the
unchanged BK2 inputs without positional/velocity/lag corrections.

| Exact equality across418 input results | Frames | Percent |
| --- | ---: | ---: |
| X and Y together |53 |12.6794% |
| VX and VY together |230 |55.0239% |
| Position and velocity together |52 |12.4402% |

Equality includes all four extra engine fractional-byte residues. The artificially
aligned frame zero is excluded. The52 joint matches are the initial stationary
ladder interval; later coincident velocities do not recover the trajectory.

## First divergences

- **Frame53, velocity/state:** the original requests top-ladder exit `$26/00`
  with VY376/256 upward. XSharp still has LADDER and VY0.
- **Frame54, position:** native Y becomes1095.9921875 after its16-pixel
  transition. XSharp Y is1110.5234375, having moved only376/256 upward.
- By native frame67, X is standing at Y1087.9921875. The engine stands at
  Y1087.5234375. Subsequent movement, jumping and wall jumps diverge further.
- Camera matches the aligned frame zero, then diverges at frame1: native
  `(1536,991)`, engine `(1536,983)`. Camera adaptation is a separate deficiency.
- RNG first differs at frame318 in this initialized replay. No whole-entity
  fidelity claim follows from the preceding matching seeds.
- Native frame229 begins heart acquisition; at frame300 the original is on
  the upper ledge while the engine remains below. Final HP is13 versus11.

The largest observed trajectory errors are54.5546875 horizontal pixels and
225.94140625 vertical pixels. The complete per-frame data, source hashes and
independent audit are retained here.

## Revision and initialization limits

The shipped stage asset identifies USA1.0; the movie identifies USA Rev1.
Kuwanger was additionally exported from the matching Rev1 ROM in both binary
and editable form outside the repository. All uncompressed map/entity/checkpoint
data and nested resource-snapshot contents match the shipped asset; only the
top-level source-ROM SHA1 differs (ZIP encoding/order can differ). The observed
motion discrepancy is therefore not explained by a changed imported map.

The diagnostic imports only the listed player/camera/RNG initial conditions,
not all actor pools, saved animation clocks or pending native events. Percentages
describe this conditional **player-motion** test; they are not percentages of
whole-scene fidelity. Rendered entities, palette animation and all native locals
remain outside this baseline's proof. The first52 exact stationary player frames
do establish that the first velocity/position divergences occur during departure
from the ladder rather than being a frame-zero coordinate mismatch.

## Evidence and reproduction

- `native/metadata.json` and `native/frames.csv`: original playback identity/data.
- `native/scene.bin.gz`: all419 sampled8KiB low-WRAM states; decompress to
  `scene.bin` to reuse the unchanged source hash and existing tooling.
- `comparison.csv` and `report.json`: production-engine outputs.
- `motion-audit.json`: independently recomputed exact-motion counts.
- `native-300.png` and `xsharp-300.png` show the two hosts at different
  presentation scales. The [frame audit](frame-advance.json) confirms the
  original picture at 300. The exact same PNG occurs on 231–310 and
  again on 312. Keep the input index and WRAM trace for timing.

See [the X1 movie host](../../../tools/XSharp.X1MovieParity/README.md) for its
commands and explicit initialization. The original baseline motivated the
ladder and wall-jump repairs linked above. Current open comparisons concern the
native platform slot-residue carry, camera control and complete actor-state
initialization; they must not be disguised as further player trajectory offsets.
