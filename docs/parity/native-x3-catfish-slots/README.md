# P02 and P04 • Ground dash dust in the Catfish effect bank

The six X3 movies have **316 complete dust lifetimes** in the
$1818–1D17 bank. Every $31 record has subtype zero. The first free word
at allocation predicts every address. The two position fractions persist
from the previous occupants, including 297 births where at least one
fraction is nonzero.

| Route | State candidates | Births | Nonzero fractions | Occupied rows | Held clock | Restricted pass |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Begin | 238 | 54 | 36 | 1,355 | 5 | 0 |
| Climbing to body armor | 92 | 22 | 22 | 550 | 0 | 0 |
| Heart Tank | 48 | 11 | 11 | 275 | 0 | 0 |
| Neons to Heart Tank | 41 | 10 | 9 | 250 | 0 | 0 |
| Frost Shield | 799 | 181 | 181 | 4,714 | 80 | 109 |
| Tornado Fang | 166 | 38 | 38 | 950 | 0 | 0 |
| Total | 1,384 | 316 | 297 | 8,094 | 85 | 109 |

## How the test identifies a birth

The [movie test](../../../tools/parity/test_x3_catfish_dust_movies.py)
uses $09CC to distinguish gameplay advances. It checks for dash action
$14 before or after each advance, taking the low seven bits of a pending
$0A7B request when its high bit is set. These are candidate states.
A state transition can involve other dispatches within the same visit.

For each candidate the probe supplies the prior player position and
attributes, flags, water line, Catfish map pointers and occupied status
words of other effects. It uses the new gameplay counter, and clears
the player success budget on entry into a new dash. It executes
[$04:B42F](../native-code/x3/x3-pool-f527-31.md) with DBR=$06,
D=$09D8 and byte registers. It then carries each allocated record
through retirement. The 32 bytes of each active slot are compared on
every observation and again on deletion. Later observations supply
camera position and the gate at $1F29. A private empty submission
queue isolates the slot from unrelated effects.

The [standalone controls](../../../tools/parity/test_x3_catfish_dash_dust.py)
vary both inhibit bits, phase and the six-success cap. With Y=128, a
water line of 127 blocks the request and 128 admits the first terrain
read. Material $11 at Y+34 stops before Y+16. At the second point it
still prevents allocation. $91 and $51 pass the exact comparison.
Forty headers of $0100 exhaust the bank even though the low status
bytes are zero. Freeing only $1CF8 permits a single successful request.

## Why occupancy exceeds 25 observations per birth

The normal sweep enters $01:FE20 once for initialization and 24 more
times for motion. At age n, the positive native vertical speed is
16n subpixels. The controller subtracts that speed from world Y.
Cumulative rise is 8n(n+1) subpixels. Age 24 sets the terminal flag
and still submits the result. Dispatch 26 follows $01:FE54, clears the
record and preserves the last coordinates. This accounts for 7,900
occupied observations. Another 85 retain the entire slot when $09CC
does not advance.

In Frost a positive status also skips the controller on [item
holds](../native-x3-frost-items/README.md). $00:DA16 reads $1F29 and
calls $00:DB2C. A visible slot can still be submitted through $00:DB4B.
There are 109 such retained rows on 32 restricted sweeps. Four
[task windows](../native-x3-frost-schedule/README.md) check 54 transitions,
including all these sweeps, with all low-WRAM bytes compared.

| Restricted samples | First normal sweep | Player action resumes |
| --- | ---: | ---: |
| 349–357 | 358 | 359 |
| 763–767 | 768 | 769 |
| 3,962–3,970 | 3,971 | 3,972 |
| 4,035–4,043 | 4,044 | 4,045 |

At 359 the saved dash enters $04:B42F with four prior successes. It
creates a fifth dust effect before the player finishes the visit in
action $20. Checking only the final player action loses this birth.

## XSharp at 999a448e

The dedicated `X3DashDust` in `XSharp/Engine/Entities/Effects` uses
`X3LogicCounter`, both terrain offsets, a six-success budget, retained
fractions and 24 movement steps. Its 13 `LadderGapPhysicsTests.X3DashDust`
cases passed against the private .NET 9 build. Twenty related cases
covering the ground spark, wall dust and wall-kick flash also passed.
The historical `movie_scene_actors_x3.py` static effect map lacks an
entry for `X3DashDust`. The CPU ownership count cannot determine how
many old managed records were missing or assigned to a different slot.
A live comparison of the restricted intervals still needs the managed
effect and scheduler clocks together.

Set `XSHARP_TEST_ROM_X3` for the standalone controls and
`XSHARP_TEST_X3_CAPTURES` for the same private
[scenes](../native-x3-wall-posts/README.md) as the full replay.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_dash_dust test_x3_catfish_dust_movies
```
