# B92 · First Sole Solar contact, HP write and missing ride

At X=1035 the compiled actor starts contact on **visit 96**. Its first
continuing contact takes HP from 16 to 14 on **97**. The X2 USA body
first corrects the falling player on **98**, without HP loss. Using the
same pre-actor coordinates with contact damage disabled leaves both
the correction and the downward ride missing.

## Matched input at the actor

Repeat the [open-body fall](../native-sole-solar/support.md) in Wire
Sponge at marker 11. Start the turret at (1032,904), facing the target
to its right, and raise it to Y=840 through visit 81. Start the neutral
player at (1035,780) on 82. The camera is fixed at (904,728) on the CPU
side. At each full $00:CE73 visit, record the player origin in 1/256 px
at $07:AE25 with D=$0D18. Check it again at $07:B3AE before processing
the support response.

The private `b278f85d` test build excludes `X3GravityWellLightTests.cs`
(CS0103). In `CommonEnemyIntegrationTests` translate the local origins to
stage coordinates by adding (932,804). Prepare the same turret and
target with the X2 player physics profile. Enable player contacts at 82,
then supply the **pre-actor** player position before each
`StepSoleSolar(body, 1)`. Count the actor's actual StartTouch and Touching
events against that player, and the player's health writes. The test
does not call a damage method or inject a collision decision.

| Visit | Y before both actor passes | Y after native | Native actor mask | Y after compiled | Compiled event | HP native / compiled |
|---:|---:|---:|---:|---:|---|---|
| 95 | 802.75 | 802.75 | 0 | 802.75 | none | 16 / 16 |
| 96 | 806.25 | 806.25 | 0 | 806.25 | StartTouch | 16 / 16 |
| 97 | 810 | 810 | 0 | 810 | Touching, first HP write | 16 / 14 |
| 98 | 814 | 812 | 4 | 814 | Touching | 16 / 14 |
| 99 | 812 | 811 | 4 | 812 | Touching | 16 / 14 |
| 100 | 811 | 811 | 4 | 811 | Touching | 16 / 14 |

On 98 the original corrects at $08:CD25. On 99 the previous support bit
is available to the player, and the current visit corrects once more.
In the compiled fixture the body reports `CollisionData.NONE`, damage 2
and right-facing bounds (1020,818) to (1041,846). The paired edge controls
show a second difference in acceptance.

| Tested X | Original support from 98 | Compiled touch from 96 | Compiled HP at 97 |
|---|---|---|---:|
| 1013, 1049 | no | no | 16 |
| 1014, 1047, 1048 | yes | no | 16 |
| 1015, 1035, 1046 | yes | yes | 14 |

## Independent no-damage control

At X=1035 set just the compiled body damage to zero before visit 82,
retaining the same entry positions through 206. One start and 110
continuing contacts occur, with zero HP writes. The actor still leaves
the input player Y unchanged. Native $08:CD46 carries the rider one pixel
down on each visit 143–184. Compiled `Track` follows the sign of the
player's Y relative to the body. The injected player first exceeds
Y=840 on 173, giving twelve downward steps before alignment.

| Visit | Original body Y | Compiled body Y | Player Y in / original out |
|---:|---:|---:|---|
| 143 | 841 | 840 | 811 / 812 |
| 172 | 870 | 840 | 840 / 841 |
| 173 | 871 | 841 | 841 / 842 |
| 184 | 882 | 852 | 852 / 853 |
| 206 | 882 | 852 | 853 / 853 |

Both controls reserve a beam on 206. Its origin is (1040,877) at native
$1318 and (1040,847) in the compiled fixture. The 30-pixel difference
already exists on the bodies. Treat the body support phase, the player's
next-visit mask and the rider-dependent vertical direction as separate
checks from the [stem draw](b91-solar-attachments.md).

The compiled control advances only the actor. It fixes the player inputs
even after a hit, leaves the player damage animation unadvanced and uses
the test fixture's inert effects. It does not predict an autonomous
XSharp route after contact or subsequent beam damage. The original CPU
fall does include player, terrain and camera updates.

Run with `XSHARP_TEST_ROM_X2` pointing at the pinned X2 USA image and
`XSHARP_TEST_B2_BUILD` at the local test output.

```sh
python tools/parity/test_x2_solar_ride.py
python tools/parity/test_x2_solar_ride_managed.py
```
