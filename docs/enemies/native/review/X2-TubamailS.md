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

## Defeat, launch jet and descending placements

X2/08 has six $57 generators and seven direct $58/01 placements. Both
produce the same flying child. $08:F8FA runs contact after movement. A
lethal hit on resistance row two leaves the body submitted on that visit.
The first dispatch of routine six restores the normal palette and holds
position. Only a zero horizontal speed gets a new ±448/256 launch with
zero vertical speed. The next twenty dispatches add 64/256 horizontally
until the previous speed has reached 1152/256 and 8/256 downward. With
no obstruction the displacement from rest is ±76.25 and +6.5625. The
old behavior moved on setup, missed an entire effect pass and retired
the slot on the final movement.

$08:FA4F tests timeout before terrain. The $06:D905 probes correct only
integer position. A side or floor hit ends the fall immediately. On
movement visits the second bit of $09CC clears the palette bits for the
flash. A terminal visit queues the common explosion, rolls the row-two
drop and still executes $08:FAA6. On a clock divisible by four there are
two distinct $23 requests in that order. The following enemy visit
releases the slot and decrements the population for a generated child.
Actors embedded in another game's stage retain their previous fallback.

$03:A569 attaches a type $10 helper with subtype $25 at horizontal setup.
The jet uses the existing group's selector 3 at $2F:F39D, frames 5, 6
and 7 for two visits each. $03:EC25 follows the parent by integer
coordinates until $03:A59C signals release. During defeat every visit,
including setup and the terminal visit, requests an independent $10/$14
smoke slot. Only success consumes the vertical displacement draw. Smoke
uses the same $03:EBC3 script as Cannon Driver, moves one pixel opposite
flight and half a pixel up, then retires one visit after its marker.
Neither effect uses a replacement image.

X2TubamailFallingTests exercises both directions, generated and placed
children, hit selection, the delayed cleanup, slot exhaustion, recycled
fractions, all eight displacements, four drop boundaries and palette
phase. The conditional test_x2_bank08_tubamail runs $08:FA04 and both
effect consumers with synthetic WRAM. test_movie_scene_tubamail_x2
checks independent perturbations of the countdown, animation and speed.
Historical traces without a fall controller retain position-only coverage.

A recorded comparison is still needed for the whole stage, forced fall
via $1F72, unusual material handlers, exact OAM ordering and the common
explosion's pixel palette. The test runs do not establish scene parity.
