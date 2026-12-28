# X1 Penguin ending and the late OBJ pass

The [December handoff](handoff-2026-12-27/movies.md) reports the first
unassisted position, velocity and camera difference at sample 286. The
[existing assisted run](penguin-stage-ending/README.md) supplies the original
cadence. The [packaged-level regression](../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
now reaches the boss door with the eight original holds from initial
state and pad alone. The earlier paths and controls below explain the
six holds during OBJ. The last hold occurs after the task has yielded.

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
$013A = $9C21. The saved task pointer distinguishes that return from an
interruption in the OBJ list.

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

## Post-yield dispatch

At 526 the scheduler has saved the main stack pointer $0138 in $34.
The event latch $0B9D is still $FF. At 527 the return through $80:80B9
leaves this record on the stack.

| Bytes | Meaning |
| --- | --- |
| $0133–34 | $0138, the previous stack pointer |
| $0135 | Status $30 |
| $0136–38 | Return address $80:80B9 |

The word $9C21 at $013A belongs to saved registers. The latch clears
at $80:80CC before the next task scan. The video clock advances, both
task and gameplay counters hold, and $0BA5–1FFF are unchanged.
The engine consumes a missed dispatch without scheduling another OBJ pass.

The [CPU comparison](../../tools/parity/test_x1_snow_scheduler.py) runs
the USA 1.0 stage routine from $80:9A6A through $80:9B04. Each of 13
independent trials starts with the preceding Rev 1 record, current pad,
stage data, placement ownership and previous attributes. It checks the
completed OBJ count and all bytes at $0BA5–1FFF. At the six interruptions
the completed reference is the following sample. These short trials test
the individual paths. The continuous run below tests reachability.

For the trial at 526 the full nominal path costs 327,264 clocks.
Suppressing the following five services together reduces this to 297,566.
The same reduction follows from five separate trials.

| Service | Marginal clocks | Test |
| --- | ---: | --- |
| Falling ammo, collected | 21,568 | Drop at $1658 including the last OBJ submission |
| Closed door | 3,096 | Contact check at $1688 |
| Inactive camera region | 1,262 | Remove the owner at $1D08 |
| Active camera region | 1,928 | Remove the owner at $1D18 |
| New checkpoint | 1,844 | Reserve the placement at $7E:FBBA before the event scan |

Moving the ammo one pixel right keeps the collection branch. Two pixels
right leaves it falling and costs 20,014. The preceding falling visit at
525 costs 19,648. The estimate uses the two alternatives at the same
dispatch, with the same admission and camera conditions. Adding 29,698
to the earlier estimate of 238,196 gives 267,894, just 394 over budget.
Missing the collection gives 266,340. Omitting any one service also
allows the next dispatch. The nominal instruction totals and the
engine's dispatch estimate have different baselines. Only the marginal
costs enter that estimate. The absolute interrupt phase remains unknown.

## Continuous ending

The regression loads stage 8 with original slot ownership, imports the
first 8 KiB once, enables live transfer timing and feeds 838 video inputs
from $A7. It checks the previous and newly pressed bits at $A9 and $AB,
and excludes software overrides at $1F48. There is no wait list in the
input. Its assertions include the following.

* All 839 samples check X's subpixel position, stored speeds, HP, action,
  image and ticks, shot timer, charge phase and countdown, both clocks,
  RNG and camera. The door shares action control with X until closing.
* The decoder holds at 72. Six late OBJ passes hold at 286, 290, 292,
  316, 371 and 382. The post-yield return holds at 527.
* All 31 slots at $0E68–1627 are checked for occupancy, including empty
  and newly reserved records. The 4,326 occupied records check owner type,
  reservation and position. Initialized sprites also check visibility.
  The bird, shooter and shot check animation pointers and ticks. The igloo
  checks its spawn clock and the snowball checks phase, image and speeds.
* On the landing request at 404, $81:95CC retains the last firing tick.
  The first idle dispatch at $81:957F consumes it at 405. With timer
  inputs 0, 1 and 2 the first idle image lasts 80, 2 and 2 ticks
  respectively. The [transition tests](../../XSharp.Tests/X1BusterTransitionTests.cs)
  also check the following idle visit.

The low-RAM checks leave other fields, small effects and event records
outside this continuous comparison. In particular, the CPU trials cover
the complete drop record at selected inputs. They do not establish
continuous parity for the engine's drop bank or the PPU.

## Joined clips and departure

The same [regression](../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
checks two longer runs on the packaged stage. A join requires the last
8,192 bytes of one capture to equal the first 8,192 of the next. Each
run imports one initial record, with no readjustment at the joins.

| Starting capture | Joined captures | Checked samples |
| --- | --- | ---: |
| Beginning, READY | Cave | 3,830 |
| Post-capsule | Ride Armor, ending, fight through the victory fade | 5,413 |

These runs compare both counters, subpixel position, stored speeds, HP,
RNG and foreground camera. The engine samples the live shake without a
draw call. In the Ride Armor section, two landings each produce four
pulses. Reading the unshaken camera loses all eight. Using the last
rendered view shifts them by one sample in a headless replay.

At fight sample 2676, $D3 changes from $04 to $08. The next dispatch
uses $80:9B86. It calls $80:D203 and $80:D585 without incrementing
$0B9C. That clock stays at 139 through the last fade sample. At 2682
$81:8CA5 calls $80:87A2 with command $21. The task stays suspended
through 2697 and returns at 2698. Its scan counter $0B9B stays at 53,
and the wait word at $0C33 stays at 360. At 2699 the next scan sets
them to 54 and 359. Older snapshots with a remaining count of 377
still need the cue call. Counts 376 down to 361 represent its hold.

Thirteen independent [departure trials](../../tools/parity/test_x1_snow_scheduler.py)
check $0BA5–1FFF on the player and OBJ paths through the last upward
step. The probe stops before the audio command at 2682 and the video
standard read at 3147. The capture supplies the observed duration of
the audio transfer. The probe does not emulate that device.

The cave and capsule start records do not join. At fight sample 3239
the stage record clears. The last 15 source samples belong to the
transition to the weapon demonstration. They are outside these checks.
The historical [fight report](penguin-fight/README.md) ends earlier,
at the viewport crossing.

## Buster and blink clocks

The joined runs and the separate capsule check now compare phase,
countdown, palette level, timer, cursor and sound flag. They also
compare the firing selector and the remaining pose timer while the
selector is active. The first 128 READY records have an empty player
bank. The zero there is not a firing request. After a hit or in a boss
wait, the inactive selector can coexist with a stale timer.

* Boarding at post-capsule sample 663 erased countdown 139 and cursor 2.
  The vehicle gate at $81:97E4 cancels the charge and leaves those two
  bytes alone. A control with an active charge at 101 reaches the same
  idle phase at 101. Stepping out of the armor retains the registers.
  Idle values also survive the capsule and the boss defeat hold.
* At fight sample 1856, $81:97C8 precedes $81:BD16. The dash stop cell
  reaches five ticks and the countdown drops from 125 to 124 before the
  ice takes control. Idle begins at 80 ticks on 1857. The palette
  advances through the lock. The countdown stays at 124 through 1976,
  then falls to 123. A charged shot owner at +$7D instead returns
  before the palette step.
* The recoil exit on 2006 installs protection after $81:826C. On 2007
  the current low bit of $0B9C hides the sprite. The renderer latches
  the result later, but $81:97F9 already sees +$0E clear. This delays
  only the palette, leaving the countdown at 93. Changing the previous
  clock by one reverses the hidden and visible steps. The installation
  and expiration steps remain visible for either clock phase.

The [CPU checks](../../tools/parity/test_x1_snow_scheduler.py) run the
USA 1.0 routines with the previous Rev 1 player and stage records.
They check $0BA8 through $0C2F across 18 dispatches, then vary the
charge, ownership and blink clock independently. The
[player tests](../../XSharp.Tests/X1RecoilBlinkTests.cs) run the
recovery with and without a charge on both phases through wraparound.
There are 10,853 samples across the three runs. The 839 ending samples
are already part of the longer join. These checks do not measure audio
output, unseen input during the capsule sequence or the PPU palette.

## Door checkpoint

X reaches the marker at 7424 on ending sample 664 and passes it on
665. The first run wrote checkpoint 2 at 665. In the capture $1F81
stays at 1 through sample 809. While $1F18 owns the door, $80:D2A0
selects $80:D3D2 instead of $80:D3B1. The branch at $80:D3DC skips
the positive active byte in $1D28. The slot keeps the ordinary
type 2/$0B marker until the full scan resumes on 810. The comparison
at $81:FF35 and the write at $81:FF4E then run on that same update.

The [CPU test](../../tools/parity/test_x1_snow_scheduler.py) checks
the dispatch on both sides of entry and release and around the crossing.
Setting the priority bit in the occupied slot makes it run even in
the restricted scan. The engine's ordinary axis markers wait during
the crossing. Because the panel animation finishes after the normal
trigger pass, the door rechecks them on release, before the battle
starts. Waiting for the next trigger pass delayed the write until 811.

The [stage checks](../../XSharp.Tests/X1PenguinEndingRouteTests.cs)
compare the checkpoint throughout each run. An independent death after
playback consumes one life and spawns X at checkpoint 2, at X = 7552
and Y = 264 after the first eight-pixel step from 256. The
[axis tests](../../XSharp.Tests/StreamedCheckpointTests.cs) cover all
four directions.

## The occupied capsule

The [capsule start](penguin-stage-capsule/native/metadata.json) is a
separate recording. Its first enemy slot already holds an initialized
type $4D at (2528 + 130/256, 624 + 122/256), eight ticks from the next
idle row. A new camera admission instead produced a pending body with
both fractions zero. The diagnostic adapter used to correct that body
by reflection. The engine's [startup path](../../XSharp/Engine/Demos/BizHawkImport.cs)
now claims the occupied slot before the camera scan. It checks a unique
stationary placement, original ownership, position and the complete
idle animation row. Rising capsules need a different terrain state.

The [decoder](../../XSharp/Engine/Players/X1ArmorCapsuleWorldControl.cs)
uses the three-byte rows starting at $AF:B6E5. Image zero occurs twice,
with distinct pointers and flags. [Negative tests](../../XSharp.Tests/X1CapsuleWorldTests.cs)
alter the record length, owner, phase, visibility, pointer, flags,
duration, group and image. The continuous test checks all 1,610 samples
for slot, position, visibility, main phase, image, script pointer and
ticks in addition to the motion and clock fields above.

At input 947 the capsule clears $A7, $A9 and $AB after X's last free
step. The original button stream is unavailable for 662 inputs with
$1F48 set. The test repeats the previous held buttons for the contact
step, then supplies neutral input until release. With the previous X
fraction $88, a step of $0178 makes the new fraction zero. The centering
write at $87:CCD4 changes only the pixel word. Supplying the cleared port
on the contact step instead leaves fraction $88 and causes the later
ledge discrepancy. The automatic walk uses the engine's own commands.
This route is a controlled reconstruction. It cannot authenticate the
missing inputs or substitute for playback of the original BK2.

## Verification and remaining work

Run the checks from the repository root with the test audio muted.

```sh
export XSHARP_MUTE_AUDIO=1
export XSHARP_TEST_AUDIO_DEVICE=0
# Set XSHARP_TEST_ROM_X1 to the approved local USA image for the CPU cases.
python -B -m unittest discover -s tools/parity -p 'test_x1_snow*.py' -v
python -B -m unittest discover -s tools/parity -p test_x1_penguin_ending.py -v
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X1Snow|FullyQualifiedName~X1SemiChargeImpact|FullyQualifiedName~X1BusterTransition|FullyQualifiedName~X1PenguinEndingRoute'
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
audio muted. Check the rendered frames, including the partial OBJ lists
and door. Expand the remaining actor and event comparisons and keep the
historical six-field totals separate from these timing checks.
