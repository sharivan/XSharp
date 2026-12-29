# P04 • Catfish's retained Gravity Well platform

The deck owns $0D18 for the entirety of the Tornado Fang and Frost Shield
recordings, including their initial states. It stays outside the native
submission window in both. In the climb it appears at observation 650,
is submitted at 652–838 and **supports X for 11 visits at 769–779**.

The [movie regression](../../../tools/parity/test_x3_gravity_posts.py)
checks all 15 enemy slots across 11,455 observations. It finds exactly
one selector $37 owner on 8,266 observations, all in $0D18. There are
none in the opening, Heart Tank or neons-to-Heart-Tank runs. The first
occupied record in each of the other three supplies a starting state.
The original enemy dispatcher then reproduces **all 64 bytes** on each
of the 8,263 later occupied observations.

| Recording | Occupied | Initialization | Ordinary visits | Restricted passes | No actor pass |
| --- | ---: | ---: | ---: | ---: | ---: |
| Climbing to body armor | 714 | 1 | 712 | 0 | 0 |
| Tornado Fang | 2036 | 0 | 2035 | 0 | 0 |
| Frost Shield | 5516 | 0 | 5445 | 37 | 33 |

The test supplies the observed actor counter $09CC, player position and
action, $1F27 and the **preceding** camera. The deck itself is never
reloaded after the initial record. Other enemies and charged fields are
absent from this isolation. It verifies the deck given those inputs.
It cannot predict an interruption time or a whole-scene trajectory.

## Admission, support and camera order

[Placement 10](../native-code/x3/x3-actor-37.md) in stage 05 has parameter
zero, position (1080,896) and marker link $FA34. The original object
loader for set 04 installs key $70 at $7F:8270 and $7F:8370. The resulting
values $30 and $2B enter +$18 and +$11 on initialization. On the climb,
observation 650 contains the newly allocated record. At 651 the body has
state $02/00, zero velocities, rectangle $C5D4 and home Y 896. All three
recordings retain those coordinates, including zero fractions.

On an ordinary visit, $01:CC5A requests submission. $01:CC5E advances
the script even when the request is outside camera bounds. The
[boundary controls](../../../tools/parity/test_x3_gravity_deck.py)
check the inclusive camera intervals X 793–1112 and Y 641–928 for this
deck. At observation 838, camera Y changes from 643 to 639 after the
enemy pass. The deck retains +$0E = $81 at 838 and clears it at 839.
Using the new camera too early loses the final in-range visit.

During the descent at 769, the player still has action $08/02 and native
VY −320. $04:C021 sets +$2C bit 0 in the deck. The player receives
$04 at $0A04 and the deck takes $01:CC7C. The stationary platform adds
zero displacement at $04:C07F. The isolated support test starts with the
player support byte cleared every visit and recovers the exact eleven
contacts. At 780, X jumps and the platform's support bit clears.

The standalone controls at X 1094 preserve the player's Y fraction.
Y 866 misses the top. Integer Y 867, 868 and 869 end at 867. Starting
at Y 871 ends at 869 because $04:C03C limits the correction input to
three before the decrement.

## Three reasons an idle script can hold

In Frost Shield the first 12 continuations advance $09CB while $09CC
stays fixed. Another 21 hold both counters, including the
[interrupted task at 734](../native-x3-frost-post/README.md). The
remaining 37 unchanged records coincide with the
[HP transactions](../native-x3-frost-items/README.md). Both counters
advance but $1F27 routes this positive header through the restricted
scan. $00:DCF9 can redraw a previously submitted record if +$0E is
negative. This path skips the body controller.

## Managed import check

At XSharp `999a448e`, `X3TerrainImport.RestoreStationaryGravityPlatform`
retains an unambiguous idle owner at the precise slot and restores its
fractional origin. `movie_scene_actors_x3.py` recognizes the enemy and
compares position and velocity. The native targets in each occupied
record are (1080,896) and (0,0).

There is a separate timer question. `X3GravityWellPlatform.OnSpawn`
selects the beginning of the idle script. `ResumeStationary` sets the
origin, home Y and initialization latch. The reviewed path has no restore
of +$14 or +$13. A fresh native initialization gives pointer $A04B with
60 ticks. The imported Frost Shield and Tornado Fang records begin at
$A063 with two ticks and $A084 with three ticks respectively. A managed
script retaining the initial timer would have the correct stationary
coordinates and a different phase. Neither recording brings that owner
back into submission range, so these observations cannot demonstrate
a visible discrepancy.

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. The optional scene
test uses the [six private movie inputs](../native-x3-wall-posts/README.md)
under `XSHARP_TEST_X3_CAPTURES`. Run in `tools/parity`.

```sh
python3 -B -m unittest -v test_x3_gravity_deck test_x3_gravity_posts
```
