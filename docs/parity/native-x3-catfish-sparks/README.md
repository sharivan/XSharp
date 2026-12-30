# P04 • Four sources of X3 player effect $0B

The missing subtype-zero producer is the [tail jump at
$04:86F4](../native-code/x3/x3-shared-009b44.md). Three other sites
use short calls. All four reach [$04:B497](../native-code/x3/x3-service-04b497.md)
with D=$09D8, DBR=$06 and byte A and indexes. The six Catfish movies
have 87 successful admissions and 1,039 occupied rows.

| Subtype | Player action | Caller | Births | Occupied rows | First submission |
| --- | --- | --- | ---: | ---: | --- |
| 0 | $0E | $04:86F4 | 3 | 51 | Second dispatch |
| 1 | $14 ground dash | $04:8AAE | 66 | 802 | Second dispatch |
| 2 | $54 horizontal air dash | $04:8B28 | 6 | 66 | Second dispatch |
| 3 | $68 upward dash | $04:8C6D | 12 | 120 | First dispatch |

## Which marker belongs to the request

Action $0E advances the player animation at $04:86D9 before the marker
test. $04:86E6 reads bit zero of +$0F. A set bit with $1FD1 bit two
clear selects subtype zero. Frost Shield 3,187 and 3,565 and Tornado
Fang 1,427 take this path. In each case the prior marker is zero and
the new marker is one. The slot lasts 17 occupied observations and
tracks integer player position even on the visit that frees it.

The three dash requests instead test bit six before advancing the player
animation. The upward marker is $44 for two visits. Both issue requests
in each of six runs. The pairs start at Climb 819 and 877 and Neons
365, 423, 521 and 579. The two records initialize a visit apart. They
can occupy different coordinates because each retains its own origin.
Their individual lifetimes are ten occupied observations. The first
update already tests action $68 and submits the new record.

## Allocation and retirement

The [movie probe](../../../tools/parity/test_x3_catfish_sparks.py)
uses the measured player action and marker, attributes, competing slot
headers, camera and scan gate. Each candidate retains the same player
action across the measured transition. On ground dashes the
[dust request](../native-x3-catfish-slots/README.md) precedes the spark.
Dust takes the earlier slot twice in Begin, three times in Climb and
seven times in Frost. At Begin 481 and 1,028 the full CPU check
observes $04:B45A before $04:8AAE. It also exercises all three tail
jumps and all six upward pairs. The second Neons pair starts from
observation 387 so the earlier worker state is present.

The producer leaves coordinates alone. $01:F5D9 and $01:F5DE copy
the integer player position on initialization. All 87 births agree
with the current observation and 84 retain at least one nonzero
fraction. Subtypes 1–3 keep that origin. The test compares all 32 bytes
through deletion without reloading occupied spark slots.

The first sweep changes status $01 to $81. Later restricted scans
therefore execute the handler, including three occupied rows during
Frost item holds. Two other occupied rows retain the effect when
the gameplay clock is unchanged. The [standalone controls](../../../tools/parity/test_x3_movement_sparks.py)
also cover a restricted scan before initialization, in which status
$01 still bypasses dispatch. On unrestricted input, subtypes 1 and 2
last 15 occupied visits at a constant matching action. A different
action can remove either before its animation reaches the end marker.

## Managed comparison at 999a448e

`Player.cs` and `BaseEngine.StartDashSparkEffect` select
`X3GroundDashSpark` on the ground route. The seven ground spark cases
in `LadderGapPhysicsTests` passed on the private .NET 9 build, including
an early jump and a full pool. Two X3 `ArmorAirDashTests` also passed
for the original horizontal and vertical trace fixture and chip reuse.
Those tests establish movement and the animation flag. The
`ArmorAirDashControl` snapshot has no individual $0B slot. The
historical `movie_scene_actors_x3.py` static effect map has no $0B
entry. A live managed comparison still needs the action $0E effect,
horizontal spark and two separate upward reservations.

Use `XSHARP_TEST_ROM_X3` for the standalone suite. Add
`XSHARP_TEST_X3_CAPTURES` for the same private
[scenes](../native-x3-wall-posts/README.md) as the full replay.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_movement_sparks test_x3_catfish_sparks
```
