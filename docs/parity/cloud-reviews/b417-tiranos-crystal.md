# B417. Tiranos and Crystal Hunter in the third X-Hunter stage

## Which object

The X2 USA stage 11 stream places type 3, ID `3F`, parameter zero at
(944, 3160), event 21. This is the [Tiranos patrol](../native-code/x2/x2-actor-tiranos.md)
on the platform starting at (928, 3168), west of the ladder at X1088.
The same ID occurs four times in stage 11 and thirteen times in stage 8.

## Reproduction and source

In the [packaged-stage test](../../../XSharp.Tests/X2TiranosCrystalHunterStageTests.cs),
X starts on the right and uses an ordinary, horizontal Crystal Hunter.
Before the change, both slot configurations left the patrol at ten HP
when X fired before the salvo. Shooting into the salvo reversed the
crystal, leaving 29 on its reflection timer at the crossing. After
separating the two receivers, the shot reached Tiranos. A further check
found X still at full health on the update when the moving round should hit.

The [CPU test](../../../tools/parity/test_x2_tiranos_crystal.py) reads
the original event directory and foreground. A stationary player at
(1032, 3151), a held camera and a standing fire request are fixtures.
`$08:B711` allocates the weapon. The normal `$00:CEAB..CF10` dispatch
runs the weapon, projectile and enemy pools in their original order.

* `$03:C7CD` selects row one for the body. Both `$03:C839` and
  `$03:C87D` call `$08:D79A`. The Crystal Hunter lookup reads
  `$06:F411` and subtracts one HP. A survivor gets the retained
  weapon link and capture routine `08`. A lethal hit schedules
  routine `06` for the shot and state `04` for the body.
* The first round is allocated on patrol visit 77. This is projectile
  `1C`. It moves at `$03:E277`, then calls `$08:D752` at `$03:E27B`.
  Its own pass never calls the incoming weapon scan. The collision
  half-extents at `$06:E122 + 2/+3` are one pixel per axis, independent
  of the 8×8 image. Relative to standing X, both endpoints count at
  X offsets −7 through +7 and Y offsets −16 through +14.

## Ordered checks

X fires after patrol visit 60 or 78. The first flight update is offset
zero. The CPU and packaged tests cover both starts, including the
following crossing and formation in the second case.

| Offset | Observation |
| ---: | --- |
| 0 | Crystal at (1016, 3148) travelling left. |
| 6 | Crystal at (996, 3149), round at (993, 3153). Neither reverses or loses HP. |
| 9 | Body HP changes from ten to nine. The crystal owns the surviving body. |
| 10 | The body remains at (969, 3151) while the forming crystal starts at image 6. |
| 16 | The round is still travelling right at (1023, 3153). |
| 17 | The round retires on contact with X, costing two HP. |
| 18, 21, 24 | Assembly changes to images 7, 8 and 9. |
| 28 | Image 10 and solid crystal at (969, 3146). The body has stayed at its capture point. |

Separate controls use one remaining HP, all seventeen placements
with an overlapping crystal, and the inclusive edges and their
neighbours. The stage test also checks the next player update for
recoil. Coverage concerns these combat interactions on foot. It
does not establish full-stage display or audio parity.
