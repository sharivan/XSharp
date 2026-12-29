# X2 Ride Chaser rider and hull in Overdrive Ostrich

[Report B79](field-reports-2026-12-29.md#r18-x2-ride-chaser-armor-on-the-indoor-ramp-b79)
affects any equipped rider. On the first mounted update, the old host
hid X and added eleven to the hull's drawing index. An empty machine
then switched from cell 0 to cell 11, which already had the blue
rider painted on it. Both placements did it with or without equipment.

## Two actors and two clocks

At $02:A431 X selects his own script. The hook at $08:B3A4 binds
and consumes its first visit immediately. Queue 4 contains the
hull, behind the rider. The helmet changes X's base group from
$00 to $18. The three fixed followers copy position, facing and
image from X. Draw X, arms, legs, then body so that the body's opaque
pixels take precedence. These are the same [locally prepared
layers](x2-ride-chaser-pilot.md) used by the opening controller.

| Selector | Pilot images and durations in updates |
|---|---|
| $7E level | 104 × 8 |
| $7B lean | 104 × 8, 106 × 8, 105 × 8 |
| $7F recover | 105 × 8, 106 × 8, 104 × 8 |
| $80 turn | 104 × 7, 107 × 8, 108 × 9, 108 × 6, 107 × 8, 104 × 9, 104 × 9 |

Each script repeats its final cell. The two visits to image 108
are distinct cells. Holding Left from local update 20 at placement
15 produces a turn on 23. X reverses on 46 while the hull waits
until 70. From 52 to 59 he shows 107 over the final turning hull.
The level exit retains the final pilot script. On the slope at
placement 68 the same exit selects $7B. A jump selects $7F whether
or not a shot is fired at the same time.

## Checks and limits

[The CPU cases](../../../tools/parity/test_x2_ride_chaser_pilot.py)
use the original type-one placements and dispatch, with fixed camera
and explicit inputs. They check all sixteen equipment masks, the three
linked slots, adjacent direction changes and the separate jumping path.
[The actor cases](../../../XSharp.Tests/X2MountedPlayerTests.cs)
exercise the mounted selector and actual render calls with a fixture
sheet. They check layer order, mirroring, no equipment, a full set,
each individual part, mixed equipment, firing and exit. Reading the
selected pose twice cannot consume a visit. If the optional local bank
is missing, older packages can still use their combined stock image.

The [independent comparison](https://github.com/sharivan/XSharp/blob/258d6aaa/docs/parity/cloud-reviews/b79-x2-ride-chaser-gear.md)
also measures the terrain probes and crest division on a longer drive.
These checks isolate the rider from ground resolution. They exclude
the Windows framebuffer, the free player's motion after ejection and
a complete stage playthrough.
