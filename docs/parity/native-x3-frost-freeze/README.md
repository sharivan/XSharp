# X3 P02. Frost fragments during health recovery

## Current controller check

The current fixture removes the pending spawn before announcing
an actor manually. Each fragment now starts once, including the four
created just before recovery. Visiting effects through the hold
matches the recorded fragment bank except for observations 3166–3257.
Within that interval the comparison retains 92 differences at full
precision and 83 at integer precision. Physical addresses differ from
3191 through 3257. The count differs only at 3251. The alternative
that skips the held visits remains a separate control.

## Earlier investigation

In the Frost Shield recording the first managed fragment diverges at
349, well before the first lost post. The small effect dispatcher
continues to visit the pieces under the health hold. The managed
post-camera group stops. Restoring only those visits moves the first
slot or position difference to 787.

## Which effects still move

[The CPU probe](../../../tools/parity/native_x3_frost_effect_dispatch.py)
starts at the scheduler waits after 348 and 4362. Each normal path
checks the entire low 8192 bytes at each observation. At $00:DB0F the
ordinary dispatcher tests a small effect. When $1F29=1 the restricted
test is at $00:DB34. Both use eight-bit A and indices with D at the
slot. Every restricted header read for ID $37 here returns $88.
The negative bit admits the piece. A zero returned for this one read
skips a visit without freeing the slot or replacing its coordinates.

| Held observations | Camera X | Player X minus 128 | Occupied $37 tests | Tests if skipped |
| --- | ---: | ---: | ---: | ---: |
| 349–357 | 1811 | 1814 | 30 | 36 |
| 763–767 | 1808 | 1812 | 20 | 20 |
| 4363–4367 | 1829 | 1827 | 20 | 20 |

The first visit at 349 already moves four pieces. $1878 retires at
351 and accounts for the six missing header tests. In 349–776 the only
difference between $09D6 and $1817 inclusive is the piece count at
$0A82 in 351–378. The effects above $1817 keep their fractional
coordinates on reuse. For example, the Y fractions at $1858, $1878,
$1898 and $18B8 have the following decimal values.

| Observation | Ordinary | Skip restricted calls |
| --- | --- | --- |
| 721 | 72, 160, 160, 112 | 72, 96, 96, 176 |
| 733 and 734 | 232, 64, 64, 16 | 232, 0, 0, 80 |

The other 17 different bytes at 733 and 734 are in retired $1978.
The active integer positions agree there. These are comparisons at
the recorded interrupt positions. They do not establish the timing
or cause of the post lost at 734.

[The cursor check](../../../tools/parity/test_x3_frost_effect_dispatch.py)
reaches $03:8F19 at 777 by matching the PC, stack, A and X. It leaves
Y free. At X=$1318 the recorded run has Y=$C0. Skipping restricted
calls adds $1878 and $18B8 to the $0740 list before $1958 and moves
Y to $E0. Both runs have the same four $0800 entries. The altered
CPU run stops there. Forcing the recorded vector 778 would silently
replace the cursor.

## A separate managed control

[The two profiles](../../../tools/parity/test_x3_catfish_managed_frost_freeze.py)
start from the same inputs as the [camera control](../native-x3-frost-fragment-camera/README.md).
`fragment-motion` keeps the current camera and skips the effect
group while frozen. `fragment-held` calls the same activation path
for pending `X3FrostFragment` instances only. During the hold it
passes the last completed camera. It never advances the player or
other effects to accomplish this. `BaseEngine` in `999a448e` and
`ec8ed7b1` requires `!Freezing` for `AdvanceAfterCameraControllers`,
and `X3WeaponFragment.UpdateAfterCamera` is true. The hold therefore
has a counterpart in the engine. The helper is still a controlled
projection, with the [earlier enemy and weapon assumptions](../native-x3-frost-rotor/README.md)
and logical metadata, separate from a full level run.

The two profiles have identical main and player pose outputs at all
5,503 observations from 13 to 5515. Three of five holds have active
pieces. In those 19 observations the trial makes 70 calls, with one
retirement. Across 349–776 the two sets of occupied slots and 8.8
positions agree with their respective CPU choices at every observation.

Over the whole route, use the recording through 5031 and the
[alternate detached damage column](../native-x3-detached-impact/README.md)
afterward. This keeps the later test about fragments on one damage
branch. Changing the visits reduces slot or position mismatches
from 1,252 observations to 306. The remaining windows are 787–847,
2059–2133, 3166–3273 and 5032–5093. Slot sets still differ in 129
observations and counts differ at 3245, 3251 and 5086. The trial
does not attribute those differences to the hold.

## Repeat

Use the private X3 USA and Frost Shield inputs described in the
camera control. With `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES`
set, run `python -B -m unittest test_x3_frost_effect_dispatch` from
`tools/parity`. Add `XSHARP_TEST_X3_FROST_INITIAL_WRAM` and
`XSHARP_TEST_X3_EARTH_MANAGED` for `test_x3_catfish_managed_frost_freeze`
against a current .NET 9 test build. No recorded
memory, controller archive or game resources are included.
