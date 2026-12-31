# B195. High BG2 against the player and the charged shot

The [lift control](b195-kaiser-engine-trails.md) already verifies
the five object groups in submission order. This comparison uses
the same captures and stage input, with the extra display at 6590
preserved in the native checks. It extends all nine windows over
t182..225 with four digests per window. The existing pose, coverage
and object color digests stay identical.

## Native priority

Mode 1 resolves the first opaque OBJ at each position before applying
the relative priority of the two maps. The high tiles cover a winning
OBJ2. A winning OBJ3 stays in front. The BG2 page is at $5800 and
uses row five. Its two horizontal copies scroll together.

| Draw covered by BG2 high | Selected positions |
| --- | ---: |
| Charged buster | 5,521 |
| Trail | 158 |
| X | 108 |

That makes 5,787 positions in 21 visits. A further 4,922 selected
positions meet high foreground tiles. The two masks are disjoint on
this route. The [observer](../../../tools/parity/test_x3_kaiser_engine_trails.py)
also checks the full physical OAM, the display registers and the
captured RGB at each selected position. Six positions on the early
pair have a winner outside the selected objects. Those six stay in the
physical count. The stage comparison projects only the five object
groups and the two high planes. The [charge control](b195-kaiser-engine-particles.md)
checks the six positions separately with the gauge, player and effect.

## Packaged stage

On the integrated baseline the two package variants passed the object
checks and returned a blank BG2 cover in t184..185, losing the first
24 opaque positions on t185. Projecting the original page alone also
showed a three-pixel vertical error on t185, 187, 189, 191 and 193.
The anchor had included the preceding shake before the renderer
applied the current sample. Kaiser now builds its world position
from the unshaken camera. Its vertical offset still includes the
one-line BG fetch bias.

Kaiser registers one extra indexed crop with its BG2 sheet. The
engine records the overlapping actor pixels after that page and
before foreground layer one. It marks opaque low-priority pixels,
clears the same positions when an opaque OBJ3 wins and ignores
transparent pixels in both maps and objects. It sends the resulting
indices with the original page palette and fading control. Other
sprites and X3 pages use the ordinary path unless their sheet was
explicitly registered.

The [stage test](../../../XSharp.Tests/DopplerSigmaPageTests.cs)
uses the actual sprite calls, the scene's high foreground callback,
its camera transform and the live indexed terrain atlas. It compares
the BG2 and BG1 indices on the selected positions. For exact colors
it also compares the BGR555 words before and after the high foreground.
Older packages keep the two known differing colors on t186..218.
Their indices and coverage stay under test. This checks the stage
inputs to the backend. A complete RGB24 stage readback is still
separate.

## Calibration and scope

The short entry skips earlier terrain visits. With its default
animation clock, the high foreground had the right indices but
20 selected positions used the wrong colors. At t0 the capture has
animation $4B in slot $1838 on the second step with three ticks left.
The stage fixture restores this clock once alongside the existing
object slots. The paired observer checks the pointer, time remaining
and colors $1D..1F on each visit t0..225. The ordinary stage clock
is unchanged. The existing one-health intervention on t190 still
isolates the lethal contact.

At both 1× and 4×, 599 observed sprite calls in the 44 visits
resulted in 24 uploads of the 96 by 112 indexed mask and 24 draws.
The three extra visits before t185 include the charging effect,
outside the five selected groups. A warm CPU replay of the lists
over 300 passes used 26 to 59 microseconds per visit across eight
runs and allocated no further managed bytes in the observer.
This excludes uploads, backend draw time and cold source reads.
Textures must be axis-aligned L8 or ARGB crops with the page scale.
The test covers the standard 256 by 224 camera. Timing on the
affected Direct3D 9 host is still open.

## Reproduction

Use the same two isolated runs as the [trail study](b195-kaiser-engine-trails.md).
From `tools/parity`, run the following with the supplied X3 USA image
and the paths to the two lift passes and the missile control.

```sh
python -B -m unittest test_x3_kaiser_engine_trails test_x3_kaiser_engine_shots test_x3_kaiser_release_charge
```

For the console test runner, select `LiftShotComposes` and
`HighPageUsesTheLastOpaqueObject` on the Release build of XSharp.Tests.
