# X1 Penguin ending and the late OBJ pass

The [December handoff](handoff-2026-12-27/movies.md) reports the first
unassisted position, velocity and camera difference at sample 286. The
[existing assisted run](penguin-stage-ending/README.md) supplies the original
cadence. The scheduling tests below cover only the main dispatch.

## Which work was still running?

In the retained Rev 1 run, gameplay has already advanced at 285. The OBJ
worker still has one piece of the second Snow Shooter to visit. The output
cursor advances from 72 to 73 on the next video sample. The semi-charge
impact is in the earlier list at $0960. Its position and impact clock must
stay fixed until the next gameplay dispatch.

At all six interruptions $30 changes from 3 to 2 and $0B9D from $FF to 0.
The video counter $0B9E advances while $0B9C, the player and actor records
and camera remain unchanged. The return words at $013A and $0136 are
$9AA5 and $D58D. The next return at $0134 distinguishes $D637 (list $09E0)
from $D64E (list $0A20). The byte at $0E selects the actor pointer within
that list. Matching the group, image and table pointer to the
[assembly index](native-sprite-assemblies/x1.json) identifies the pending
assembly independently of the engine.

| Held input | Owner | Slot | Group and image | Parts left in this image | $E4 to $E3 |
| ---: | --- | --- | --- | ---: | --- |
| 286 | Snow Shooter | $1028 | $88 / 0 | 1 | 72 to 73 |
| 290 | Snow Shooter | $1028 | $88 / 0 | 8 | 63 to 71 |
| 292 | Snow Shooter | $0FE8 | $88 / 5 | 7 | 52 to 68 |
| 316 | Snow Shooter shot | $1428 | $88 / 10 | 0 | 56 to 56 |
| 371 | Snowball | $1028 | $8B / 1 | 2 | 49 to 51 |
| 382 | Snowball | $1028 | $8B / 1 | 5 | 54 to 59 |

The remaining count covers the current image. It can include a piece
already accepted before the pointer increment. At 292 the second shooter
also follows in the list. At 316 the final piece is already processed and
the task still has to return. Testing only the output count would miss
this case. The decoder hold at 72 and the post-yield hold at 527 belong
to other paths. At 526 the main task already has $30 = 2, $E4 = 0 and
$013A = $9C21. The snow estimate leaves that return to the scheduler.

## Estimating dispatch cost

The [engine](../../XSharp/Engine/X1StageGraphics.cs) measures work from
live actors, camera motion, the current pose and the previous upload.
The [snow estimate](../../XSharpShared/Engine/Timing/X1SnowMainWork.cs)
uses the existing 267,500 master-clock budget. A late pass uses the
ordinary pending-main-task state. One video input finishes the pass
without repeating actor physics, weapon contact, camera movement or RNG.

The [static path audit](../../tools/parity/test_x1_snow_paths.py) uses
reviewed USA 1.0 instructions as a proxy for Rev 1, with the
[nominal cost convention](../../tools/parity/test_x1_penguin_main_work.py).
It can run without a movie, ROM or saved cursor.
These are approximate increments over a quiet dispatch. The engine does
not simulate the CPU, bus contention, interrupt phase or individual pixels.

| Increment | Representative path and model |
| --- | --- |
| [Column](native-code/x1/x1-service-80b5e6.md) | $80:B636, $B686 and sixteen visits to $B70D cost 24,524 at the left edge and 24,560 at the right edge. Rotation through the next layout cell at $B767 adds 900. |
| [Row](native-code/x1/x1-service-80b58d.md) | $80:B656, $B79D, two segment headers and eighteen map cells cost 30,040 at the upper edge and 30,076 at the lower edge. Starting in local column 15 adds a third segment at $B7D9, about 1,818. |
| [Upload setup](native-code/x1/x1-service-848fca.md) | $84:8FDE through $9083 takes about 1,528 for a short request. A second run through $9011..9070 adds 972. The prior transfer still costs 256 per tile. |
| [Pellet admission](native-code/x1/x1-pool-f6a5-00.md) | The ordinary rightward request at $81:93A8 includes mapping, command dispatch, pose selection and the first slot test, about 3,514. Add 142 per occupied slot, 404 for the command queue and 882 for initialization over continuing flight. |
| [Rolling terrain](native-code/x1/x1-terrain-motion.md) | $84:92AC compares the integer X words. Three unobstructed probes cost about 9,106 against 220 when X stays in the same pixel. [Lower probes](native-code/x1/x1-terrain-slopes.md) add about 10,010 in air against 4,296 for a center floor contact. |
| [Snow Shooter](native-code/x1/x1-actor-53.md) | $87:DE93 costs 6,304 on a continuing idle visit and 6,462 in windup. Projectile $23 costs 4,786 on a continuing visit. |
| [Snowball](native-code/x1/x1-actor-54.md) | $87:E097 and $E167 contribute 7,714 before terrain. Flight at $E11F contributes 7,390 instead. Add 462 for the terrain entry and choose the two probe paths above. A rolling visit with horizontal movement and center floor contact therefore costs 21,578. |
| [Airborne X](native-code/x1/x1-shared-849495.md) | $81:9D5D calls the same $84:91BE terrain service. With no vertical contact, the upper or lower three probes cost 8,782 or 10,010. Subtract the quiet center contact cost of 4,296. |
| [Hidden Flammingle](native-code/x1/x1-actor-04.md) | $84:9B0B and $84:9B53 skip both sets of contact and weapon checks. The idle range test at $81:C119 remains. This path costs 5,268. |
| [Hidden igloo](native-code/x1/x1-actor-57.md) | $87:E3F9 counts regular slots for 4,276 plus 106 per occupied slot. The cooldown path at $E446 costs 1,510. |
| Other work | Reuse the [stage](penguin-stage-post-capsule/main-task.md), [vehicle](penguin-stage-ride-armor/main-task.md) and [highway](x1-intro/highway-graphics.md) rates for boots, player parts, shots, dust, charge and OBJ submission. |

At 284 the surviving impact's +$30 is 2 and the dash lemon's +$30 is 0.
The ordinary lemon joins at 285. Both lemons participate in the next
weapon scans. The impact still contributes its assembly and script reloads
while $84:9B5F excludes it from the descriptor tests. An eligible shot
adds 2,026 clocks for the representative horizontal miss. An excluded shot
adds only 44 for the gate. Charging it for three extra descriptor tests
would incorrectly delay 284.

## Controls and uncertainty

The integrated synthetic test failed before the change. With a completed
semi-charge contact and two active lemons, the engine reported no pending
main task. The same test now checks that the preceding row update returns
on time, the column update overruns, and the next video input consumes
the pending work exactly once. Its actors use different positions from
the capture.

Given the captured controller inputs, the cost model identifies six late
passes in 382 admitted updates. For each update, the test records the
prediction before reading the next video sample. It reserves $30, $013A,
the OBJ cursor and the gameplay hold for checking the outcome.

| Gameplay update | Estimated clocks | Difference from budget | Next video input |
| ---: | ---: | ---: | --- |
| 284 | 266,964 | −536 | advances |
| 285 | 269,524 | +2,024 | late OBJ pass |
| 287 | 251,106 | −16,394 | advances |
| 315 | 268,480 | +980 | late return after last part |
| 320 | 262,850 | −4,650 | advances |
| 526 | 238,196 | −29,304 | already yielded |

The boundary is narrow. All classifications hold for a common budget
from 266,964 inclusive to 268,480 exclusive. At 284 and 285 the other
work totals 245,386 and 247,946 respectively. The rolling contribution
can vary above 19,554 through 22,114 without changing either decision.
The nominal 21,578 follows the paths above. A retrospective calculation
using the final piece gives 267,500 + 1,640 − 247,946 = 21,194. This
cross-check assumes a full accepted piece remained. It cannot determine
the exact interrupt time.

Changing one regular animation tick to a linear reload at $84:8EF2
adds about 498 clocks and leaves just 38 at 284. A terminal branch adds
about 594 and could reverse that decision. The estimate uses continuing
visits and representative horizontal misses. It does not count each
animation reload, changing collision path, dropped command or access
penalty. A different phase or several coincident changes can exceed
these margins. Do not infer cycle accuracy from the six agreements.

## Verification and remaining work

Run the checks from the repository root with the test audio muted.

```sh
export XSHARP_MUTE_AUDIO=1
python -B -m unittest discover -s tools/parity -p 'test_x1_snow*.py' -v
python -B -m unittest discover -s tools/parity -p test_x1_penguin_ending.py -v
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X1Snow|FullyQualifiedName~X1SemiChargeImpact'
```

The scroll audit reconstructs $A5 for every admitted snow update.
It checks the half-speed background assumption on both axes. The six
other retained Penguin references contain 10,033 samples with no active
snow bodies. All 1,187 camera band changes in those controls also match
the native queue length.

The [integrated test](../../XSharp.Tests/X1SnowGraphicsTests.cs) uses a
synthetic scene with no movie input or recorded wait schedule. The
[controller comparison](../../XSharp.Tests/X1SnowMainWorkTests.cs) uses
captured actor fields and transfer demand. The latter measures a scheduling
decision with known inputs. It cannot establish that the live engine
reaches those inputs. All six observations come from one route.
A second independent route with snow actors is still needed.

On Windows, replay the original chain without `--native-cadence`, with
audio muted. Check the admission and impact before 286, the two nearby
interruptions at 290 and 292, the pending projectile at 302, its return
at 316, the slot replacement at 365 and the two Snowball tails. Investigate
the scheduler return at 527 separately. Then check the boss door, player
action and image timers, RNG and every actor slot including hidden ones.
Keep the historical six-field totals separate from these timing checks.
