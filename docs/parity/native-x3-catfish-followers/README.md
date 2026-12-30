# P02 and P04 • Who owns the two unbound Catfish banks

The X3 table in `docs/parity/cloud-reviews/movie-followup.md` at
`999a448e` lists 22,430 occupied `pool0AE8` rows and 2,808 occupied
`pool0B48` rows without a binding. Across these six recordings, every
first-bank row belongs to an armor part and every second-bank row to the
charge effect. Their positions can disagree within a single update.

| Route | Samples | Arms and legs | Charge | Charge before a position correction |
| --- | ---: | ---: | ---: | ---: |
| Begin | 1,355 | 2,230 | 22 | 0 |
| Climbing to body armor | 1,364 | 2,728 | 283 | 16 |
| Heart Tank | 482 | 964 | 383 | 13 |
| Neons to Heart Tank | 702 | 1,404 | 244 | 30 |
| Frost Shield | 5,516 | 11,032 | 1,627 | 10 |
| Tornado Fang | 2,036 | 4,072 | 249 | 1 |
| Total | 11,455 | 22,430 | 2,808 | 70 |

The [bounded CPU test](../../../tools/parity/test_x3_catfish_followers.py)
uses X3 USA, byte A and indexes on entry, DBR $06 and a player page of
$09D8. Each movie supplies the initial $0AE8–0CC7 once. The probe carries
all 480 bytes, including inactive records, and compares them after each
transition. Player state, charge phase, gameplay clock and camera come
from the observations. The queue starts empty for each charge submission.
The test checks the records and the effects of dispatch on them. Queue
contents and the scheduling of unrelated actors are outside this check.

## Fixed armor

At Begin 240 the player control becomes 2. [The initializer](../native-code/x3/x3-shared-00da7f.md)
tests $1FD1=$DA and enables arms at $0AE8 and legs at $0B28.
The other five recordings already have both. The body at $0B08 remains
inactive even when [the ordinary selector](../native-code/x3/x3-service-04a63c.md)
writes $5D to all three +$10 bytes. On the [alternate route](../native-code/x3/x3-shared-04a6bf.md),
$04:A68A selects player family $33 and companion base $35. Climb has 63
such observations and Neons has 134.

$00:DA7F visits all three records. $01:8372 initializes family +$16 from
base +$10 and ordinal +$0B (0 or 2) when control is zero. On subsequent
visits it still copies player integer X and Y, visibility, attributes,
image and +$19. Both active records have status and control 1 even with
visibility zero. Frost has 63 hidden samples and Tornado has 30.

The 11,162 modeled sweeps omit held gameplay clocks and the initial
observations. Frost 3 changes visibility on a held clock. The
[pause return](../native-code/x3/x3-shared-008824.md) at $00:D0FE copies
four saved bytes from $1ED8+$22 through +$25 to $09E6, $0AF6, $0B16
and $0B36. The first gameplay increment is at 13.

## The early charge position

The [ID 1 effect](../native-code/x3/x3-pool-f8a4-01.md) occupies only
$0B48 here. The observed phase change 2 to 4 at raw count 20 with bit 0
of $0A5F clear admits $04:B691. The allocator writes status $FF.
The other eleven records stay inactive, including $0B68 whose +$13
receives a write through $0B48+$33 on initialization. Fourteen births,
two inherited effects and fifteen retirements give 2,805 modeled ID 1
visits including the retirements. Sixteen Frost samples retain an active
effect through a held clock. Heart Tank ends with one active.

In 2,738 occupied observations the effect and the final player coordinates
coincide. The other 70 use a second check. For 27 short intervals the
[task probe](../native-x3-catfish-workers/README.md) runs from a prior
observation with P1 inputs and measured interrupt positions, checking
all 8,192 low-WRAM bytes at 72 transitions. It records player words at
$01:855E, after the charge slot has copied both axes. Those early words
supply the isolated effect probe. No expected slot coordinates are
substituted.

The next position correction is [horizontal at $04:C32D or downward at
$04:C48B](../native-code/x3/x3-service-04c0f7.md) in 50 and three cases,
respectively. The other 17 use [the vertical store at $04:C61E](../native-code/x3/x3-terrain-motion.md).
Nine of the 70 also execute $04:C08B and $04:C097 with D=$0D18 before
the correction. These two writes preserve the coordinates in all nine.
The arms and legs subsequently copy the corrected words at $01:8398
and $01:839D.

| Observation | Charge X, Y | Player and parts X, Y |
| --- | ---: | ---: |
| Climb 88 | 1155, 1713 | 1155, 1711 |
| Heart Tank 307 | 1520, 1378 | 1520, 1375 |
| Neons 316 | 1442, 1873 | 1446, 1873 |
| Frost 930 | 2384, 1186 | 2384, 1183 |
| Tornado 1702 | 2155, 1171 | 2155, 1167 |

## XSharp control at 999a448e

The [managed control](../../../tools/parity/native_x3_catfish_charge_control.py)
calls `NativeChargeParticles.Stage` with `OriginalGame.X3`, the preceding
stage and the measured counter and phase. It advances on changes of
$09CC. `NativeChargeParticles.Image` receives age zero on activation,
then the carried age. Climb and Heart Tank start active, so the first
image supplies the inherited age modulo 22 once in each scene.
All 11,455 presence and family checks agree with +$16 minus $6E for
active effects and zero otherwise. All 2,808 active image checks agree
with the low seven bits of +$17, including the two initial ages.

The X2-only paths in `Player.X2ArmorFollowers.cs` and
`Player.X2ChargeParticle.cs` do not create equivalent X3 slot bindings.
`ChargingEffect.cs` reads a dedicated X2 position for that path and
`Charger.Origin` rounded down for X3, including a refresh in `OnPostThink`.
A comparison using final player positions would miss the earlier charge
origin in the 70 cases above. A live managed check still needs to sample
the origin before and after terrain correction. These helper results
leave the movie bindings, independent charge initiation, rendering and
the input-to-logic clock open.

Use the private files described in the [scene test](../native-x3-wall-posts/README.md).
The CPU test requires `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES`.
The managed control requires the capture directory, a .NET 9 SDK and the
directory containing `XSharp.dll` and `XSharpShared.dll` from the named build.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_followers
python3 -B tools/parity/native_x3_catfish_charge_control.py "$XSHARP_BIN"
```
