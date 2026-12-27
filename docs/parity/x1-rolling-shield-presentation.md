# X1 Rolling Shield presentation

The X1 pause menu already selects weapon byte `$06` for Rolling Shield.
The packaged 12 × 11 meter icon matches the decoded RGBA from the recorded
meter entry. Both weapon actors used a generated approximation even though
the common sheet `Sprites.X.Weapons.png` contains the original parts.

## Reading the two assemblies

The X1 US 1.0 [weapon dispatch](native-code/x1/x1-rolling-shield.md) points
to two sprite groups. Their frame lists supply placement and flips. Image
transfers supply the actual tile contents, including when two poses share
the same arrangement.

| Actor | Group | Animation | Frame list | Tile transfers |
| --- | --- | --- | --- | --- |
| Ordinary shot `$09` | `$48` | `$AF:C289` | `$8D:9308` | `$85:AF87` |
| Charged barrier `$12` | `$8E` | `$AF:DDC4` | `$8D:A4D2` | `$85:AFB9` |

The stock descriptor identifies the procedural atlas. In this case the
precache step uses the common sheet when available at its original size.
An authored replacement atlas or package without that sheet continues
through the existing atlas loader. Neither path opens a ROM during play.

`X1RollingShieldPresentation` maps the row at Y 824–887. The muzzle
includes two isolated sparks and a final column separated by blank space
on the sheet. The rotating shot uses images 1, 2, 4, 3 in that order.
The vertical poses have opposite one-pixel offsets. Charged formation
includes an asymmetric middle row and expanding arcs with overlapping
pieces. The last sphere on the sheet uses the base palette. Rendering maps
it through the five packaged rows and applies the same per-object view
test to both directions.

## Weapon visits

Count initialization as the first visit to the weapon slot. The numbers
below describe the resulting sequence, independent of stage or replay.

* Both slots initialize without submitting an image. The first inner
  handler installs the startup sequence. Detecting the end marker advances
  that sequence once more before the next handler takes over.
* The shot shows the muzzle on visits 2–5 and activates on visit 6. Motion
  starts on visit 7. A change of floor support skips the wall check and
  animation advance. The second accepted wall hit schedules the centered
  small burst (`$83:941C` to `$84:A4AB`). Leaving the view alone retires
  the slot via `$83:9420` without a burst.
* The barrier forms on visits 2–38. Visit 39 selects the sustained image
  and consumes the first palette tick. The first row change occurs on
  visit 40. Blinking and the sound request follow X1's logic counter.
  The view check uses the previous center. The follow step at `$83:9DC5`
  copies X's integer position while retaining the weapon slot fractions.
* Ending the barrier schedules retraction on the next visit.
  `$83:9D6A` restores the base palette via `$82:8000` before the eleven
  visible retraction visits. The pulse index can remain unchanged.

## Verification and limits

`RollingShieldTests` covers script progression and weapon dispatch.
`X1RollingShieldPresentationTests` exercises real weapon actors, the
render submission path, fallback frames and the difference between
impact and offscreen retirement. Three hashes compare decoded pixels
on a transparent 64 × 64 canvas with the original X1 tile transfers
composed in object priority order. Each pose uses left then right
orientation. Five ordinary poses, ten formation poses and five sustained
palette rows give 40 comparisons. No source image or ROM data is stored
in these expectations.

Windows playback still needs to establish continuous agreement after the
Armadillo reward, including sprite limits, transfer timing, slope motion,
enemy projectile contacts and the other live or hidden objects. The
pixel comparisons cover the weapon in isolation.
