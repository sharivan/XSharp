# X1 · A17 · Change of platform shape

The boarding actor selects $86:D29C during folding. The last fold selects
$86:D2A0 on visit 16. At the next dispatch $82:D86C corrects the rider
from 339 to 338 before $82:C726 applies the upward move. Carrying the
previous offset alone used to give 338 at visit 17 and 208 at visit 227.
The measured values are 337 and 207. Neither correction overwrites the
rider's subpixel fractions.

`test_x1_eagle_rider.py` follows the 410 common visits and separately
probes the boundaries of the new contact rectangle. Map writes and
the graphics request are excluded from this CPU run.
`X1EagleBoardingContactTests.cs` checks displacement and support using
the live body. `X1AirportRoutesTests.cs` keeps the two arrival paths and
the common ride separate, with and without original slot limits.
The approach to the two initial alignments, visible pixels and the
complete encounter after boarding remain open.

## Initial contact

The USA 1.0 analysis in the research branch at `60ddf7b9` also checks
the initial contact. The standing rectangle reaches both horizontal
edges at X 6164 and 6262 for Y 354. At X 6208 the upper face accepts
Y 354 through 360. Penetration eight switches to the horizontal
resolver. The previous implementation rejected boarding but left
X at 6167 or 6258 for two side contacts at Y 361. The original places
the player at 6164 or 6262 and keeps both fractions. The displacement
limit is six pixels. The two positions on either side of the center
exercise the direction change. Zero remaining HP also blocks entry
before the death sequence starts.
