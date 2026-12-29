# P04 • Tornado Fang through both Crablaster encounters

The hit at 1422 depends on jumping. Keeping the dash for one more update
leaves X at 22 HP. Jumping on the next update shifts the three-point hit
to 1423. Both the X3 USA CPU and the controlled XSharp `999a448e` player
show this change.

The first difference in the compared managed fields is the second body's
action code on its lethal hit at **1538**. Both sides already have zero
HP and a pending death. [The CPU](../native-code/x3/x3-actor-crablaster.md)
clears +$02 at $07:B74F and sets routine four. Crablaster still reports
action six through `ActionCode`, which supplies the movie actor's action.
Both remove the body on the next update. The surviving numeric difference
does not establish a visible error or a different death time.

## The three ordinary launches that meet receivers

The [screenless control](../../../tools/parity/test_x3_catfish_managed_crablaster.py)
runs 1341–1650 without replacing X, firing positions, collision outcomes
or drill state during the run. The player, ordinary weapons, previously
reserved enemy projectiles and Crablaster bodies run in that order.
`BaseEngine` gives the slotted enemy projectiles negative controller
priorities. The two bodies have the default priority.

| First visit | Drill | Contacts with body | Contact with discharge ring | Pending cleanup |
| ---: | --- | --- | --- | ---: |
| 1343 | $10D8 | 1343, 1373, 1403, 1433, 1463 | 1493 | 1517 |
| 1420 | $1118 | 1420, 1450, 1480, 1510 | None | 1601 |
| 1508 | $1158 | 1508, 1538 | None | 1623 |

Each body starts at 12 HP. The first loses ten, then a separate ring
absorbs the next two points. The second takes a two-point hit at 1508
and another at 1510. The shell threshold explains the short interval.
At four HP the active delay ends after one body visit. At 1538 the last
two points send the drill to routine six and the body to destruction.

All 310 player observations agree on health, position, velocity, firing
timer, charge, stocks, energy and active drill count. All **473** drill
records agree on the compared fields. They comprise 458 routine-two
records, eleven surviving-target responses, one lethal response and three
pending clearances. For the two contact responses the observer reads the
managed pending flag and disabled byte. Once any of the seven contacts
has been spent, the native parameter is projected as two. These are
translations of managed state. The movement, animation, counters and
contact budget are read directly.

Together with the [other two windows](../native-x3-catfish-drill-admission/README.md)
this covers all 1,152 ordinary slot records and all nine ordinary launches
from player input. There are three starting states across the windows.
The charged attachment differences remain separate.

## The spark and the ring

| Record family | Initialized observations | Compared fields |
| --- | ---: | --- |
| $0D58 and $0E18 | 175 and 174 | HP, drill delay, attack timer, action, pose, ticks, origin, velocity, shell and pending removal |
| $1398 and $13D8 | 70 and 97 | HP, subpixel origin, pose and ticks |
| $1498 and $14D8 | 97 and 80 | Same |
| $1318 ring | 32 | Same |

The counts start at initialization and include the last occupied response
before cleanup. All 376 child records agree. At 1422 the spark in $1498
meets the jump request. X loses health immediately and starts recoil at
1423. The single-edge control removes only Jump from input 1422. It
restores the CPU at 1421 and runs both changed visits through a fixed
$00:8103 wait. The managed side repeats the prior inputs from 1341.
All earlier visits agree between the two managed runs. Both changed
visits agree with the CPU on the compared player, weapon and actor fields.

On 1515 the ring still sees an active first body. The body requests
retirement later that update. At 1516 the ring sees routine four and
schedules its own release. Moving the bodies before the projectiles in
a control changes the ring from image 31 with two ticks to image 30 with
one tick at 1515. It then disappears at 1516. All earlier records and
all player, weapon and body fields remain equal in that control.

## Fixed-camera CPU controls

The [three independent probes](../../../tools/parity/test_x3_crablaster_drill.py)
set DBR=$06, M=8/X=8 with actor D selected per call. The body at
(1952,1168) receives 42 visits after setup. A held player origin at
(1917,1167) with image 58 supplies a single direct $0E reservation.
$01:A9F6 projects the drill to (1947,1163). The weapon, projectiles
and body then advance on a fixed camera at (1782,1024).

* Initial HP 12 and 7 leave at least five. $07:B6F2 goes through the
  shared response and the delay counts down from 16. At initial HP 6
  or 4, $07:B709 clears it on the next visit. Initial HP 2 reaches
  $07:B74F immediately.
* With the camera held, the first drill contacts every 30 visits. The
  broken shell lets the ring receive the sixth hit at 150 and a seventh
  at 180. The budget reaches zero at 181 and the slot clears at 182.
  The moving camera in the recording removes this pair earlier.
* $04:F137 checks the owner active byte. $04:F13F separately tests
  routine four. Either an inactive or a retiring owner reaches $04:F196.
  Only a live owner in this matrix reaches the coordinate copy.

## Reproduction and limits

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. For the second
module, also set `XSHARP_TEST_X3_CAPTURES` to the private recordings
directory and `XSHARP_TEST_X3_CRAB_MANAGED` to the directory of a trusted
.NET 9 build from `999a448e`, including `XSharp.Enemies.Common.dll` and
`XSharp.Enemies.X3.dll`. The latter needs the two Crablaster JSON
metadata resources registered under its normal manifest names.

The local code-only build lacked these resources. A private build of
the unchanged enemy sources kept the collision box, logical indices and
animation control metadata. Its 34 frame entries were empty one-pixel
placeholders with a zero palette. The fixture uses blank logical sequences
and no rendering or audio device. No visual comparison follows from it.

The test supplies a stationary first body for 40 visits before 1341 and
the second placement's admission at 1365. Separate enemy families supply
only occupation of their projectile slots and the fractional bytes left
when those slots are freed. The current X centers the next camera. A
47 by 15 collision grid from $04:BE53 includes the terrain above the
viewport. Omitted families, drops, debris and exact interrupt times are
outside the comparison.

```sh
cd tools/parity
python3 -B -m unittest test_x3_crablaster_drill
python3 -B -m unittest test_x3_catfish_managed_crablaster
```
