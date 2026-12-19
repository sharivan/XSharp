# X2 Tubamail S and its released Tubamail

The X2 USA controller range in `direct-control-source.json` matches the supplied
image (SHA-256 of the 880-byte range at `$08:F793` starts with `B824E81F34E8CAA6`).
The generator at `$08:F83A` releases an ascending child four pixels above it.
The opening script in `TubamailS.animations.json` places the one-update release
after 4 + 4 + 16 ticks.

The child stores the integer spawn height at `$08:F8C5..F8D1`. The vertical
routines at `$08:F92C..F9A7` compare unsigned 16-bit heights after movement.
For example, a rising child at Y 280.75 has reached a player at Y 280.00.
Previously the child rose one more step to Y 279.00. The comparison now
ignores fractions while movement retains them. The ascending route checks
after ten unconditional moves. Its travel bound includes equality while the
descending route stops strictly beyond its bound.

Vertical setup and the horizontal setup at `$08:F9B5` write speeds without an
integration step. The engine now exposes those speeds during setup and the
16-update launch delay. Previously it retained zero on vertical setup and
the previous rise velocity throughout the hold.

`X2TubamailSReviewTests.cs` exercises release timing, both launch directions,
whole-pixel alignment, the initial rise gate, the wrapped upper limit and
the acceleration cap. The generator does not select the descending variant.
The level-wide allocation counter, failed spawns, cosmetic allocations,
terrain, death timing and full-scene parity remain outside these checks.
