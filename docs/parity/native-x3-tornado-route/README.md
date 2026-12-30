# P04 • Tornado Fang from the first observation

All **2,035 consecutive tasks** match every byte of the low 8 KiB.
The [route test](../../../tools/parity/test_x3_tornado_route.py)
starts at observation zero. Both counters advance once on every task.
The wall request at 869 occurs during the first charged drill. The
next six visits preserve the [request and impulse sequence](../native-x3-wall-posts/README.md)
when the other actors, camera, damage checks and weapon slots run too.

## What the test supplies

The [scene reader](../../../tools/parity/native_x3_catfish_scenes.py)
validates the six-recording collection by file digest and decodes
each movie's P1 inputs independently. This run uses only Tornado Fang.
The [task probe](../../../tools/parity/native_x3_catfish_tasks.py)
prepares stage 05, including object metadata from sets 00 and 05.
It receives each recorded poll phase from the saved PC at $02FD.
There are 899 interrupts at $00:8103 and 1,136 at $00:8106.

All later checks compare against memory **after** the task returns.
There is no reseeding of HP, action, camera, RNG, object history or
contact results. The scheduler phases remain inputs and the ports
respond as ready. This run checks the CPU's behavior given the observed
interrupt positions. It cannot determine the beam phase.

## Actor records

The [census](../../../tools/parity/native_x3_catfish_routes.py) follows
the nine slot ranges of `movie_scene_actors_x3.py` at XSharp `999a448e`.
An occupied slot counts once per observation, including a retained or
offscreen owner. The totals exclude observation zero.

| First slot | Occupied records | Detail |
| --- | ---: | --- |
| $0AE8 | 4,070 | Two records per task |
| $0B48 | 249 | First slot only |
| $0CC8 | 0 | |
| $0D18 | 3,092 | Includes 2,035 [Gravity Well](../native-x3-gravity-deck/README.md) records |
| $10D8 | 1,636 | 1,152 ordinary and 484 charged drills |
| $1318 | 1,470 | Hostile projectiles |
| $1518 | 0 | |
| $1818 | 7,803 | Small effects |
| $1D18 | 2,446 | Events |
| Total | **20,766** | |

The nine ordinary starts use selector $0E. The first slot launches
at 276, 457, 643, 1343 and 1679. The second and third launch together
at 467. Later they launch separately at 1420 and 1508. The two $17
occupations at $10D8 span 784–1202 and 1820–1884.

## Independent managed checks

A private code-only build of XSharp `999a448e` passed all fifteen
cases below with the private recordings. These are targeted assertions
on controllers. They use retained state and other inputs identified
in each fixture. They do not establish whole-scene parity in XSharp.

| Managed fixture | Cases | Coverage |
| --- | ---: | --- |
| `LadderGapPhysicsTests.TornadoFangSlotMatchesEveryCapturedOrdinaryAndChargedRecord` | 1 | All 1,636 ordinary and charged records, given the launch inputs, receiver contacts and held poses |
| `X3ArmOrbHistoryTests.CapturedLaunchesPredictOrbiterAndReaderLifetimes` | 3 | Climb, Neons and Frost Shield |
| `X3ArmOrbHistoryTests.PairedReadsDoNotDoubleAdvanceAndRetireOneVisitApartAfterWrapping` | 1 | A wrapped history with paired reads and delayed retirement |
| `LadderGapPhysicsTests.X3BoundCommandNeonRetainsRecordedGesture` | 4 | Two windows each in Climb and Neons, including the input bindings |
| `SpecialChargeCaptureTests.X3SpecialChargeMarkersFollowCapturedWeaponHolds` | 6 | Frost Shield charge and release windows |

For the native check, set `XSHARP_TEST_ROM_X3` to the reviewed USA
image and `XSHARP_TEST_X3_CAPTURES` to the private directory containing
the Tornado Fang folder with `source.bk2` and `scene-memory.bin`.
From `tools/parity`, run `python3 -B -m unittest -v test_x3_tornado_route`.
The full check takes several minutes.
