# X2 · Placement of the Wire Sponge pedestals

The X2 enemy module registers the [weather receiver](x2-weather-orbs.md).
The optional event scan must also accept its normal type three $20/00
placement. Seven initial checks stopped at the unsupported startup
routine, including the occupied-slot and saturated-bank controls.

## Slot occupancy and marker ownership

The $00:DC50 scan can reuse a slot with old link bytes. At the four
left-to-right crossings in Basic Movements, the camera reaches (448,784)
and the pedestal occupies (720,848). The fourth approach has a live
Croaker child with a stale link to the pedestal. That child occupies a
slot, without claiming the marker. It matters which records are busy
and which placements still own their markers.

| Old camera X | Busy mask | New slot | Scan clocks |
| ---: | --- | --- | ---: |
| 446 or 447 | $0003 | $0D98 | 4,198 |
| 447 | $0005 | $0D58 | 4,024 |
| 446 or 447, claimed | either | none | 2,174 |
| 447 | $7FFF | none | 5,448 |

The [managed checks](../../../XSharp.Tests/X2WeatherPlacementTests.cs)
use the placement list and the occupancy mask separately. They require
a successful allocation to prevent a second admission, a failed slot
probe to leave the event unclaimed, and the caller to opt into pending
enemies. A different subtype still needs a separate startup path.
The four original columns for $FA2A, $FA70, $FB6A and $FB9C require
3,850, 4,176, 4,730 and 3,850 clocks with no busy enemies and the
adjacent placements of the third pedestal already claimed.

The original controls are in the research branch, in
`tools/parity/test_x2_wire_orb.py` and
`docs/parity/cloud-reviews/b90-wire-orb-reuse.md`.
These tests exercise the scan given a correct set of owners. They do
not derive live claims from every ordinary or dynamic actor, and do
not certify the entire recording or its display output.
