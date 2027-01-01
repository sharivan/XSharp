# X3 Catfish · Meter state across camera visits

The [camera sequence](p04-x3-camera-planes.md) now supplies another
16 bytes per visit from the playing stage and the initial save. The
[projection](../../../XSharp.Tests/X3CameraSequenceTests.Meters.cs)
keeps the full energy words, HP, capacity, selectors, ordinary
boss and vehicle state and the reservation at $E4. It compares each
input to the CPU producer before replacing the observed bytes.
The returned meter state is checked against the subsequent display
and used on the next visit.

## First mismatches

* At Neons input 80, treating every unselected weapon as mode 6
  predicted $1F23 = 6 instead of 4. The switch at $04:B028 arms
  the clear at $03:92AB, including on later visits. Only unselected
  setup at $03:91BC goes to 6. The distinction costs 1,122 master
  clocks per visit with twenty HP. At input 207 the pickup writes
  $DC00 at $1FC9. The Buster leaves this refresh request pending.
* At Heart Tank input 198, HP alone predicted $15 at $09FF instead
  of $95. The pickup at $01:E9E2..E9EA updates capacity, increments
  health and sets the refresh bit, also at 202. The meter clears it
  before returning. Both increments leave a clean HP value at the
  display boundary.
* The [stage clock](../../../XSharp/Engine/Demos/X3StageTaskClock.cs)
  carries the weapon mode through unpriced player visits. The Frost
  Shield control switches away from Tornado Fang and keeps mode 4
  for 222 displays before the next switch.

## Work and reservation

The CPU counts cover the three meter calls from $00:DD59 through
$03:8DAE. The seven selection controls in
[X3MeterClockTests](../../../XSharp.Tests/X3MeterClockTests.cs) use
the same inputs as the direct
[CPU probe](../../../tools/parity/test_x3_meter_work.py).
The resulting reservation is sixteen sprites and four bytes on all
2,537 visits. Eight blocked climb posts retain sixteen at $E4 when
observed. The ordinary command clears the reservation before observation.

| Scene | Visits | Meter clocks |
| --- | ---: | ---: |
| Heart Tank | 481 | 4,675,320 |
| Neons | 701 | 7,152,788 |
| Climb | 1,355 | 13,170,600 |
| Total | 2,537 | 24,998,708 |

Existing exports remain valid. The sequence still requires observations
for the rest of the actor interval, display lists and competing uploads.
The managed meter inputs cover the selections and pickups exercised
here. They do not establish every weapon, boss or vehicle path.
