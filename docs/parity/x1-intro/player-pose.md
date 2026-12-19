# Strict X1 walking presentation

The Intro recordings expose a difference between a walking controller and
the image on screen. An accepted movement sample can have the correct
position, velocity, gun origin and walking state while the shared atlas
advances to the wrong pose.

## Reference and timing

X1 USA Rev 1 keeps the player at `$0BA8`. For an active walking script
(`+$02/+$03 = $04/$02`), the low nibble of `+$0F` is the pose entry,
`+$13` is the remaining duration and `+$17` contains the image. The
request `$04/$00` still has the previous image and does not count as an
initialized walking sample. Sample 0 is the movie's starting state.

| Script | Images | Duration of each entry in controller updates | Total |
| --- | --- | --- | --- |
| Walking, `$AF:A39E` | `$03–$0C` | 2, 2, 3, 3, 3, 2, 2, 3, 3, 3 | 26 |
| Firing, `$AF:A424` | `$0D–$16` | 3, 3, 3, 2, 3, 3, 3, 3, 2, 3 | 28 |

The game advances the clock on the initialization update. The row changes
at `$81:940C` and `$81:954F` keep the current entry and remaining duration.
Two transition cases explain outliers in the Intro movies.

* **Falling floor area, samples 493–496.** The falling player has a final
  firing tick left (`+$50 = 0`). The first walking update at `$81:8421`
  selects the firing duration of 3. The shot timer underflows, the row
  changes and the clock advances. Samples 494 and 495 both use image
  `$03` with 2 and 1 updates left. The next image appears at 496.
* **Cars before Vile, samples 222–239.** The preparation timer `+$4E`
  reaches zero at sample 230. The branch at `$81:83F4` requests walking
  and returns before the firing timer code at `$81:956A`. The timer
  `+$50` stays at 8 for both 229 and 230. The firing pose remains on
  sample 238 with the timer at zero and changes to the regular row on
  sample 239. The charge and fire checks still execute on the transition.

## XSharp mapping

The existing walking and firing atlas rows each expose ten poses at
sequence offsets `0, 1, 3, 6, 9, 12, 14, 16, 19, 22`. Both share a 26-tick
animation. Strict X1 exposes the separate controller clock through
`Player.X1WalkingPresentationIndex` and `Player.X1WalkingPresentationTicks`.
The base sprite and equipped layers use that offset during drawing. The
ordinary animation still controls events and collision geometry. Both
edge cases for the firing timer require the strict X1 buster and physics.

Before the change, the shared sequence selected a different pose entry
from `+$0F` on 2,369 of 3,214 initialized walking samples across the seven
Intro clips. Of those 3,214 samples, 600 used the firing row. For example,
in the first Bee Blader movie, samples 936–941 used native images
`0D 0D 0E 0E 0E 0F`, while the shared atlas offsets translated to
`0E 0E 0F 0F 0F 10`. The totals measure the selected atlas entries,
independent of palette, origin, occlusion and pixels.

After the change, the continuous replay matches the active row, pose
entry and remaining countdown in all 3,214 samples. The seven clips
contribute 1,558, 333, 520, 185, 445, 156 and 17 samples respectively.
The comparison also rejects an active walking pose outside these updates.

## Regression checks

* Run `dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X1WalkingPresentation`
  for both directions, the row changes, preparation and shot expiry.
* `tools/XSharp.X1MovieParity/IntroSeries.cs` writes the actual atlas
  offset, timer and firing flag. `audit_walking` in
  `tools/parity/compare_x1_intro.py` compares these against each WRAM
  sample. A request or another controller must have no active walk record.
* As a visual cross-check, the normal-speed captures of the first Bee
  Blader movie show the ten regular poses at samples 265, 266, 270, 271,
  274, 278, 279, 282, 286 and 287. The firing poses appear at 577, 579,
  584, 585, 587, 590, 593, 596, 599 and 601. These samples identify the
  atlas order. They do not prove full pixel equality or placement.
  The walking checks also leave jump, fall and other animation rows open.
