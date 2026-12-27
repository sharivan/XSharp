# X1 Road Attacker carrier flight and delivery bounds

The stage $00 trial compares 788 calls to the carrier's flight controller. Horizontal position differs on 330 samples, velocity on 190 and requested vehicle X on 2. See `comparison.json` for each field count and the first unequal sample in each trial.

## First changed motion

At visit 695 the ROM returns X=7488.25, VX=1.375. XSharp returns X=7487.875, VX=0. X is in pixels and VX is in pixels per visit.

In $88:9719 with +$3A zero the upper test compares integer X minus 64 to $1E58 plus 256. The active camera ceiling is 7424, so reaching 7744 stores 7743. The lower store writes 7040. Both stores stop the carrier and leave +$04 intact. Visits 885 and 893 retain fractions 0 and 3/8 respectively at the upper stop.

In the measured RoadCarrierMotion.Advance, Step below four limits the entire fixed-point coordinate to 7040 through 7487⅞. This is a separate bound from the camera constraint with right edge 7680 requested in RoadAttackerCarrier. The motion method has no ceiling argument. Observe the requested position in the callback before any managed allocation.

| Visit | Native request (X, Y) | XSharp request (X, Y) | Native X − XSharp X |
| ---: | ---: | ---: | ---: |
| 489 | 7206, 272 | 7206, 272 | 0 |
| 732 | 7536, 271 | 7487, 271 | 49 |
| 979 | 7743, 271 | 7487, 271 | 256 |

## Single-step controls

These start at whole pixels during phase 6 on an odd tick. They supply the listed limit to the ROM only. The reduced 7168 ceiling tests the same integer stopping coordinate as the managed bound. It is an artificial input, outside the main trace.

| Trial | Initial X | Initial VX | $1E58 | Native X | Native VX | XSharp X | XSharp VX |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| lower_inside | 7042 | -1.375 | 7424 | 7040.625 | -1.375 | 7040.625 | -1.375 |
| lower_cross | 7041 | -1.375 | 7424 | 7040.625 | 0 | 7040 | 0 |
| upper_inside | 7486 | 1.375 | 7424 | 7487.375 | 1.375 | 7487.375 | 1.375 |
| upper_cross | 7487 | 1.375 | 7424 | 7488.375 | 1.375 | 7487.875 | 0 |
| upper_reduced | 7487 | 1.375 | 7168 | 7487.375 | 0 | 7487.875 | 0 |
| upper_actual | 7743 | 1.375 | 7424 | 7743.375 | 0 | 7487.875 | 0 |

## Scope and reproduction

A visit counts one supplied logic tick from an isolated highway setup. The native scanner admits marker 87 at $85:858B. Checkpoint 1 bounds, camera, player (6720, 432), stock equipment, the original foreground and a $1234 random seed are initial conditions. The player receives Right via the bounded movement path in test_x1_bomb_slot_order. Later coordinates come from player, terrain, camera and event updates. There is no continuous playthrough from stage start, hardware timing measurement or override of later positions.

At visit 200 player X reaches 7008 and the event requests checkpoint 2 and horizontal camera limits 6976 and 7424. Allocation follows at 201. Two CPU-side BG2 transfers and a phase change precede flight at 237. The run ends after visit 1024, before the next projectile contact reaches $84:9D07. One earlier vehicle leaves by distance at 622. The carrier completion count stays zero.

The .NET 9 fixture calls RoadCarrierMotion.Advance on its real state and supplies even ticks, the six observed turn inputs, zero completions and empty handoff signals. It checks the controller and its emission callback only. The native requests create real vehicles during the same ordinary actor sweep. The managed test does not exercise slot allocation, the player, the camera, the complete scene or rendering. Verification of a specific behavioral change still requires checking those integrations.

Use the header in `native.csv` for both recordings. Positions and VX use 1/256 pixel with right and down positive. Player X and requested vehicle coordinates are integer pixels. The random field is a byte offset after masking with six. Unused inputs and requests are −1. The pulse column records the command branch only.

Set `XSHARP_TEST_ROM_X1` for native replay. The fresh managed comparison requires .NET 9.

```sh
python -B tools/parity/native_road_carrier_bound.py
python -B tools/parity/native_road_carrier_bound.py --compare-managed
python -B -m unittest discover -s tools/parity -p test_native_road_carrier_bound.py
```
