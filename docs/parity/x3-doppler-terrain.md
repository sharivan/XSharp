# Moving terrain in Doppler I

The stage $0A directory contains eight instances of [type 3 ID $36](native-code/x3/x3-actor-36.md),
one [wall owner $38](native-code/x3/x3-actor-38.md) and one
[reset $41](native-code/x3/x3-actor-41.md). The enemy registry returned
no actor type for any of the three IDs before this change.

## Ceiling strips

$07:F885 gives each strip its own bit in $1F54. A completed strip
selects removal on its first visit. An unspent one checks the signed
difference between its integer X and the player's X. At the ordinary
threshold, equality still waits. Only +$3B is written before comparing
the full word. A reused slot keeps the high byte at +$3C.

| Subtype | Proximity in a clean slot | Cells across | Lowering steps |
| --- | ---: | ---: | ---: |
| 0–3 | 64 | 4 | 3, 3, 4, 3 |
| 4–7 | 50 | 3 | 4, 5, 4, 3 |

After activation each step takes eight visits. Every one of them
restarts a 16-count horizontal impact. The last visit changes three
rows, moving the lethal edge down by one cell. The next visit after
the final step sets the completion bit without another impact.
Removal via $02:D928 takes a separate visit.

## Alternating walls

$05:BBE6 submits the wall from the second visit on. The first wall
waits while the player is at least 64 pixels below its anchor.
The next four walls bypass this test. At movement visit 60 each
of the first four requests a successor in the ordinary enemy pool,
one band up and 144 pixels from its own initial X, facing the other
way. A full pool consumes the request.

The moving edge is written at the start column and at each subsequent
16-pixel interval before the half-pixel integration. An unchanged
initial integer X can request the first column twice. Endpoint equality
suppresses the next integration. A separate update writes the final
edge. Only the root sets bit 0 of $1F53. A child already moving when
that bit becomes set retires without a final patch if the player
reaches Y $06AF. The CPU checks the adjacent Y and the reversed
direction with both initial half-pixel phases.

$04:DD5A uses the rectangle 54 pixels behind the leading edge with
half sizes 64 and 68. At depth eight the vertical correction runs
first. The corrected feet can suppress the horizontal correction in
a five-pixel margin. Both displacements are bounded independently.
On the back side of a left-moving wall, $04:DE1A still has X=$09D8.
Its low nibble sets the ceiling flag. $05:BD0A requests 127 damage
on a lateral ladder contact or two opposing contacts retained from
the previous movement. The second side test precedes transfer of
integer horizontal displacement to a supported player.

## Returning to the entrance

$3C:B52A accepts the reset only with the closure bit set and the
player to the left of X $0930. It rebuilds five alternating edges,
spends one visit changing phase and clears one of 40 interior columns
per visit. Each column has eight cells. The next visit clears just
the closure bit, and the last visit releases the marker through
$02:D917. The player no longer controls the reset after entry.

## Checks and limits

The [CPU checks](../../tools/parity/test_x3_doppler_terrain.py)
use the private X3 USA image and the original room. The
[managed tests](../../XSharp.Tests/X3DopplerTerrainTests.cs) use
the X3 stage 10 package and exercise the registry, maps, slots,
movement, support and return. The [resource task](../../build/StageEffectResources.targets)
selects set 1, transfer $BE and palette $01E6. It preserves the gap
between the two OBJ rows of group $98 pose 1. The local build checks
the digest without adding extracted material to the repository.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
(cd tools/parity && python3 -B -m unittest test_x3_doppler_terrain)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~DopplerTerrain|FullyQualifiedName~X3Doppler|FullyQualifiedName~TombortChecksRider'
```

The current movies do not reach Doppler I. Simultaneous support
from two actors, a checkpoint reload during motion and the displayed
order relative to the scrolling layers still need live checks.
