# X3 Catfish · Continuous camera and tile queue

The [camera sequence](p04-x3-camera-owners.md) initializes both 64-byte
planes once, from the embedded save. Before each scan the
[projection](../../../XSharp.Tests/X3CameraSequenceTests.Planes.cs)
advances the existing camera clock using X's integer position, HP,
the level's boundary requests and the capsule owner. The ordinary
queue has no other producers. Its cursor comes from the projected
strip lengths and their headers.

This removes 147 input bytes per visit. The two planes, four published
scroll words, item gate, queue cursor and four player position words
are compared to the CPU producer, then replaced with the projection.
Each projected boundary is also checked against the playing stage.

## Ordering

* Ignoring new destinations first failed at Neons input 200 and
  Heart Tank input 309 at $1E71 and at climb input 426 at $1E6F.
  Room triggers publish **after** both planes have advanced.
* Applying every change after follow then failed at climb input 920.
  The capsule at $13:C179 pins the view before follow. Its release at
  $05:C9E6 also precedes follow, first visible at input 1313. Delaying
  either write leaves the effective lower edge at $1E6C one step behind.
* The Heart Tank suppresses both camera calls on 89 visits, starting
  at contact (114) and ending before release (203). X has already
  moved on contact. His previous position remains frozen through
  release. The two decisions therefore use different stages of the
  same item acquisition.

## CPU and queue check

The [private exporter](../../../tools/parity/x3_camera_work.py) measures
from entry through RTS at $00:DFC6..DFFD and $00:E0C6..E0F2. It excludes
the intervening caller, refresh and HDMA stops. It rejects missing or
reordered calls, an unexpected gate and a second queue producer. Each
route hashes little-endian unsigned 32-bit triples of physical input,
combined CPU clocks and queue bytes. The
[aggregate](../../../XSharp.Tests/Fixtures/Armor/x3-camera-scroll.json)
is checked independently in Python and C#.

| Scene | Player visits | CPU clocks | Queue bytes |
| --- | ---: | ---: | ---: |
| Heart Tank | 481 | 7,503,520 | 19,928 |
| Neons | 701 | 14,666,234 | 40,512 |
| Climb | 1,355 | 27,544,440 | 75,496 |
| Total | 2,537 | 49,714,194 | 135,936 |

The [existing exports](p04-x3-saved-event-links.md) stay valid. The
combined actor interval still includes the camera calls, so the
sequence does not add this measured component twice. The other actor
work, display lists and competing uploads still require observations.
This is a logic and timing check with a separate capsule render test.
