# X3 Catfish · Placement owners between camera scans

The [running scene](../../../XSharp.Tests/X3CameraSequenceTests.Placements.cs)
starts with the [saved links](p04-x3-saved-event-links.md). A live slot
must point back to its placement at offset 12. A linked Heart Tank
with no slot requires an already collected item at the same position.
The sequence now returns its event allocations on every path, including
worker dispatch and the final yield. They identify the next owners in
the playing stage.

The next scan first drops retired owners. A collected Heart Tank
retains its link. Actor identity, slot address and spawn time all
matter. A trigger can retire and reacquire its previous slot within
one visit. The recorded link bytes serve only as assertions.

## Controls

Freezing links at startup first changed the acknowledgement by 1,422
clocks at Heart Tank input 348, 5,468 at Neons input 101 and 2,710 at
climb input 263. Keeping the same object in the same slot failed again
on Neons input 373.

The CPU trace at inputs 373 through 377 clears $7E:FAC0 and the slot
at $1D48, then reserves both again. The PCs after the writes are
$02:D927, $02:D92C, $00:DF4C and $00:DF78. Input 378 keeps the owner.
The Heart Tank uses $1518 starting at input 45. The busy flag rises
at 114 and drops at 203. At 204 only the slot is released. Its marker
remains active through the final input.

| Scene | Initial live owners | Allocations | Links cleared | Collected links retained | Scans |
| --- | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 6 | 4 | 1 | 1 | 481 |
| Neons | 5 | 18 | 17 | 0 | 701 |
| Climb | 8 | 16 | 18 | 1 | 1,355 |

All 383,087 placement statuses and the scheduler assertions match in
the three muted runs. The eight blocked climb posts cause no extra
scan. The actor work and the remaining producer memory still come
from the private clock export. The integration test runs without
rendering. The separate capsule display test exercises presentation.
