# B72 • X3 lock streaming in the stage 05 package

With both stage metadata files, the measured slot sequence and limit
requests agree on the three tested paths. Omitting the native event list
changes the lock addresses on 241 Climb samples while preserving every
request. Checking the final camera limits alone misses the changed order.

## Controls

The [managed test](../../../tools/parity/test_x3_catfish_managed_locks.py)
uses the XSharp `999a448e` level loader, camera scanner, 16-slot pool,
physical trigger contacts and retirement paths. It imports 40 camera
locks, 13 dynamic lines and two background triggers in package order.
The X3 camera test host supplies the engine. An isolated copy of the
integration fixture supplies its level preparation and spawn helpers
without loading the enemy art roster. Player positions including the
fractional bytes, scroll and logic clock come from the private captures.
Every initial limit comes from the preceding sample.

Each admitted visit finishes previous reservations, advances residents
in slot order and runs the moving scanner at the end. The managed
`ApplyLimitsEvent` count is compared on each visit with half-open
contacts among the [native residents](../native-x3-catfish-locks/README.md).
The checks compare four requests, slot addresses, new or resident state,
each lock's complete bounds and each streamed sibling's position.
Only the lifetime of a dynamic line is exercised. No graphics change,
scene script or continuous player simulation is inferred.

| Recording | Inclusive samples | Start condition | Checked | Contacts |
|---|---|---|---:|---:|
| Begin | 240–1354 | Empty list at 239 | 1,115 | 542 |
| Climb | 361–919 | Empty list at 360, stop before capsule contact | 559 | 330 |
| Neons | 1–701 | Initial scan at 0 supplies the two residents | 701 | 563 |
| Total | | | 2,375 | 1,435 |

In particular, Begin 640 and Neons 255 reserve the two new locks after
testing the player. At 641 and 256, respectively, the new eligible
records first touch the player. Climb reproduces both the 381–382
transition and the longer wait for parameter $14, first eligible at
679 despite geometrical contact from 653.

## Why the native event list matters

`LevelEntityLoader.Prepare` checks the native set for the dynamic line's
position, property and orientation. Supplying only the authored line
leaves it outside the bounded camera list. The negative control removes
only `events/native.json` from the otherwise identical Climb fixture.

| Climb | With native events | Without native events |
|---|---|---|
| 465 | Two resident locks | Same |
| 466 | Type 2 ID $18, subtype $42 claims $1D38 at (1224, 1248) | First missing reservation |
| 467–546 | The line remains resident | Both original locks still match |
| 547 | Parameters $15 and $16 claim $1D48 and $1D58 | Same pair claims $1D38 and $1D48 |
| 628 | Line has retired | Both lock addresses still differ |
| 678 | Parameters $14 and $13 reuse $1D18 and $1D28 | Same, with the earlier pair still displaced |
| 788–919 | The earlier pair is gone | Complete agreement resumes |

All 559 contact counts and limit tuples match in the negative control.
The shifted pair has no competing writes in this window. The result
isolates a dependence on stage metadata under controlled timing. The
pictured X2 Crystal Snail approach is outside this X3 comparison.

## Reproduction

Use `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X3_WALL_MANAGED` as in the [follow check](../native-x3-catfish-camera/README.md).
Point `XSHARP_TEST_X3_CATFISH_LEVEL` at a private stage 05 X3 package
from `999a448e`. The test also accepts a local ZIP containing only
`entities/entities.json` and `events/native.json`. It verifies both
members by SHA-256 and reads no other member.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_locks
```
