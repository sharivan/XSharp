# Overdrive Ostrich arena bands

The climbing shaft and the arena retry place separate copies of scene
$2F. Their locations come from the native event stream. At $03:F412 the
first visit checks every other occupied scene slot for the same selector.
If both copies are new, the first to run vacates its slot. A later
arrival cannot displace an established owner. This check uses the whole
header word. The type-two background visibility marker remains independent
and can hide BG2 while the surviving controller continues to update.

On its first visit the owner initializes the list without publishing it.
Subsequent visits build alternating lists from the unsigned camera X.

| First line | Line count | Right shift |
| ---: | ---: | ---: |
| 0 | 20 | 2 |
| 20 | 12 | 3 |
| 32 | 8 | 4 |
| 40 | 8 | 5 |
| 48 | 8 | 6 |
| 56 | 8 | 7 |
| 64 | 24 | 8 |
| 88 | 8 | 5 |
| 96 | 8 | 4 |
| 104 | 16 | 3 |
| 120 | 24 | 2 |
| 144 | 1 | 1 |

The last word remains in the horizontal scroll register until the end
of the visible area. The vertical origin wraps at 256. The first visible
line uses source row one. The two resident maps match the first two
scenes of the second layout row, including the palette index and tile
reflections at all 131,072 pixels. Each index is opaque. The renderer
prepares twelve strips from that layout and keeps the regular renderer
for modified or incomplete maps. No capture or tile data is stored here.

The arena changes the object order as well as the scroll. On admission
$08:E7F1 selects mode two in the register shadow. The rear runner's OBJ
priority zero falls between the low parts of BG2 and BG1. Retaining
mode one hides the runner behind the opaque BG2 map. The rematch keeps its
own background scroll, but switches to mode two as well. The two projections
in slots $0D58 and $0D98 have priority zero. After their exit the full-size
body returns to the ordinary sprite plane. See `test_x2_ostrich_rematch.py`
and `X2RematchPauseRoomsTests.cs` for the handoff.

`test_x2_ostrich_bands.py` checks the original duplicate guard, both
buffer halves and the list entries. `X2OstrichBandTests.cs` checks the
stage, package and event guards, activity, render data and the change in
object priority. These tests do not cover the entire stage or the live
checkpoint restart.
