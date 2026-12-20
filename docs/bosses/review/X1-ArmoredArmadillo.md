# X1 Armored Armadillo control

The supplied X1 USA image has SHA1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The catalog's event `14` reaches `80:FA2B` and then `83:B144` via the
`80:F8F3` directory. Projectile `04` uses a separate directory at `80:F793`
and reaches `83:B93B` through `80:F808`. The controller is independent of
the legacy boss class. The [optional X1 module](armored-armadillo/README.md) now supplies the host.

## Reviewed behavior

| Source | Controller rule |
| --- | --- |
| `83:B151..B2E7`, `84:AAD3` | Cleared ordinary stages retire. Refights bypass that gate. The opening 60 ticks include admission. The first floor impact returns half the falling speed. Health starts filling after the entrance marker and advances only on odd gameplay ticks. A ten-tick pause precedes the first roll. |
| `83:B3E4..B5F4`, `82:81E8`, `86:EE49` | The jump sets upward speed `0506`. Gravity subtracts `40` before motion. Closed-ball rebound reads the existing floor latch without a fresh terrain probe. Horizontal rolling uses six pixels per update. Wall samples below six start opening. A diagonal ricochet uses three times `0169` on each axis and resolves vertical contact before wall contact. |
| `83:B5F5..B69C`, `86:C980..C9AF` | A 30-tick wait selects by integer distance at 80 and 128 pixels. The initial roll counts toward the two-choice limit. Forced alternation spends no selection sample. |
| `83:B69D..B783`, `86:C970` | Each volley starts with three to five requests. Decrement precedes allocation. A fire marker can coincide with a new guard. Direction changes on the turn marker. |
| `83:BA20..BAC9`, `83:B784..B825` | The candidate must be within 80 horizontal and 36 vertical pixels, both exclusive. The projectile is claimed before the guard sample. Samples below four skip guarding. A reflected Buster during guard can start a counter. The eight directions are attempted in descending order and exhausted slots truncate the burst. |
| `83:B2ED..B3D9`, `83:B826..B907`, `86:EFB9`, `86:F0A9` | Immunity decrements before contact. Buster variants 01 through 03 inflict one damage when exposed. Electric Spark actors 0C and 15 inflict three and six. Their special reaction holds the actor, then removes the armor after a slide. Closed-ball protection and guarding are lost. The defeat state hands off to the host. |
| `83:B93B..B9C7`, `86:EE37`, `82:80B4` | A straight shot starts 15 pixels forward and 14 up. Counter shots start at the body. Motion begins on the projectile's initialization update. Hit retirement and camera bounds use the moved position. |

Marker ages come from the durations and control flags selected by `83:B9C8`
and advanced by `84:8EEA`. Assembly 62 selectors 12 and 5 in decimal issue
fire at 24 and turn at 28, with a 40-update cycle. The counter releases at
108. Selector 14 contains 22 four-update records before the 20-update hold. The landing transition takes 25 advances while armored and 29 after
armor loss. The ball uses assembly 63. These ages describe logic markers only.

## Integration boundary

- Call `Step` once per active gameplay update. Supply integer pixel coordinates,
  resolved contact flags at the branch, and gameplay clock parity. Apply the
  returned movement in subpixels with positive Y up. A collision can change
  the stored velocity after the current movement. Positions and collision
  corrections belong to the host.
- Supply the first in-range active unclaimed projectile, using its mirrored
  horizontal hit center and origin Y. Mark it claimed if requested. Provide
  separate guard and decision samples in native order. The caller owns RNG
  advancement, including any debris draws before a wall decision.
- Supply confirmed weapon contact and incoming side. Other weapon damage and
  shield-piercing exceptions are resolved externally. The host owns projectile
  slots, body contact damage, shared damage effects and defeat processing.
- The isolated tests exercise entrance, roll and ricochet, attack choices,
  allocation pressure, defense and counter, damage, armor loss, projectile
  retirement and scalar snapshot continuation. A snapshot omits external
  position, slot state and RNG.
- Both packaged encounters exercise door ownership, actions, sound requests,
  armor fragments and save restoration. See the [integration results](armored-armadillo/README.md)
  for what remains unverified. Neither case qualifies as a verified movie.
