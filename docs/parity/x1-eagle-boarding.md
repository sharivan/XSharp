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

The USA 1.0 analysis in the research branch at `60ddf7b9` adds
initial side contacts that do not start boarding. Their horizontal
correction needs separate coverage before closing A17.
