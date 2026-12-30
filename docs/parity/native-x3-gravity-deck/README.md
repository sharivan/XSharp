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

The [historical actor reader](../../../tools/parity/test_x3_retained_gravity.py)
at XSharp `c2cf539e` accepts the enemy in both recordings.
It compares two vectors per observation. **All 15,104 vectors
agree** with the positions and velocities of the managed owner at
`999a448e`, including both starting states. Its slot stays $0D18.
The test supplies an unambiguous stationary owner at the stage
placement, calls `RestoreX3Terrain` once, and runs that object with
a blank sheet. It compares fixed-point values without rounding.
A one-bit error in managed X fails. The velocity controls include
a native upward subpixel and an opposite managed Y sign.

The reader does not project the light animation. Extending the
comparison to the actual `NativeSpriteAnimation` object reveals a
separate import problem. `OnSpawn` runs `SelectLight(0)` and
`ResumeStationary` restores origin, home Y and initialization.
The script still begins at $A04B, 60 ticks, cell zero. The original
two starting states are partway through the idle loop.

| Scene | Native pointer | Ticks | Cell | Samples | Wrong pointer | Wrong ticks | Wrong cell |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Frost Shield | $A063 | 2 | 2 | 5,516 | 5,516 | 5,516 | 5,516 |
| Tornado Fang | $A084 | 3 | 3 | 2,036 | 1,884 | 2,036 | 1,686 |

### One change at import

For a known idle record, read the word at +$14 and the remaining
byte at +$13. Use the matching entry in the three-byte script in
bank $3F, table $3F:A047 (file $1FA047). The next two bytes of the
entry supply flags and the cell masked by $7F. Compare the cell
against the low seven bits at +$17. The flags here are inferred
from the entry. The native byte at +$16 is not a copy of them.

In the isolated control, set the cursor, countdown, flags and cell
once after import. All 7,552 script states agree through both ends.
No later phase, position or velocity is fed back. The test **supplies
the visit gate** from the actor counter advance and the restriction
at the new sample. In Frost Shield there are five transitions into
and five out of $1F27. Using the old value on those edges advances
the wrong visit. Running on every input instead gives 5,515 incorrect
script states after a correct origin. In [Tornado Fang](../cloud-reviews/p04-tornado-full.md)
all 2,035 inputs advance the deck.

This isolates the import and update rule. Restrict any repair to
a valid cursor and remaining time on the retained idle owner.
Moving platforms, reactions, missing owners, first spawn and
ride contact require separate tests. Neither movie brings this
owner back on screen, so no visible defect follows from this check.

### Reproduction

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. The optional
scene tests use the [six private movie inputs](../native-x3-wall-posts/README.md)
under `XSHARP_TEST_X3_CAPTURES`. For the managed test set
`XSHARP_TEST_X3_WALL_MANAGED` to the trusted .NET 9 test output at
`999a448e` with `XSharp.Tests.dll` and its dependencies. Keep the
pinned reader commit available locally. The test checks the hashes
of its five Python modules before loading them in memory.
Run from `tools/parity`.

```sh
python3 -B -m unittest -v test_x3_gravity_deck test_x3_gravity_posts test_x3_retained_gravity
```

### Current managed regression, 30 December

The current importer restores the script cursor and countdown directly.
Use `XSHARP_TEST_X3_GRAVITY_MANAGED` for a current Release directory
containing `XSharp.Tests.dll` and its dependencies. The two build
settings are independent. Keep `XSHARP_TEST_X3_WALL_MANAGED` reserved
for the historical comparison above when running this module.

```sh
python3 -B -m unittest -v test_x3_retained_gravity.PassGate test_x3_retained_gravity.ImportedGravity
```

With the current build the unmodified import and the one-time explicit
seed each agree on the pointer, countdown, script flags and masked cell
at all 5,516 Frost Shield and 2,036 Tornado Fang observations. The
original reader still compares both vectors. The deliberately incorrect
clock that ticks on every display differs at 5,515 Frost Shield states.
The historical test keeps its original failure counts. Neither comparison
establishes whole-scene parity.
