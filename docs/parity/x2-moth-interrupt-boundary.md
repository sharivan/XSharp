# X2 Moth, the first Neon delay

## Which update is missing

The [handoff](handoff-2026-12-27/movies.md) places the first unpaced
difference at 484. The [player samples](x23-movies/neons.csv) show a
display with no player dispatch. Positions and speeds below are in
1/256 pixel, with positive stored Y speed pointing up. The command,
Right + Y + B, stays held throughout this table. Every row has
action $50, substate 2.

| Display | X | Y | Vertical speed | Script / ticks | Next display |
| ---: | ---: | ---: | ---: | --- | --- |
| 479 | 179164 | 208200 | 1107 | 41931 / 1 | advances |
| 483 | 180668 | 204412 | 851 | 41940 / 1 | repeats |
| 484 | 180668 | 204412 | 851 | 41940 / 1 | advances |
| 485 | 181044 | 203625 | 787 | 41943 / 12 | advances |
| 490 | 182924 | 200650 | 467 | 41943 / 7 | repeats |
| 491 | 182924 | 200650 | 467 | 41943 / 7 | advances |

[The unpaced control](../../XSharp.Tests/X2MothCommandNeonTests.cs)
advances once for each input starting at 408. Its steps 71, 75 and 81
reach the states at 479, 483 and 490. The next steps reach 480, 485
and 492. The flight and firing clocks can therefore explain the next
*admitted* update without changing acceleration or holding an animation.
The existing cadence-assisted test remains separate.

## Costs and live data

`$00:9F3E` rejects a locked pause in 96 master clocks, bit zero of
$0A56 in 158, zero masked HP in 222 and no mapped Start edge in 286.
These counts include RTS and exclude the caller, refresh, HDMA and
interrupt service. A Start edge admitted past all three guards needs
the actual menu path. The clock rejects this unsupported case. The three
neighboring controls have the same ordinary pause outcome and the same
active arms and legs. Neither condition selects the two waits.

[The armor reader](../../XSharp.Gameplay.X2/X2SpriteArmor.cs) distinguishes
the live headers at $CF49 from published copies at $CF4E and $D36D.
A class-zero follower adds 740 clocks to the empty scan and 172 more
during initialization. A hidden slot still adds 48 at $D3F9. A visible
one adds 1,828 and one command record. The fixed order between the two
groups of three queues is body, legs, arms, X. A queued pointer remains
work even if its owner has since retired. The 64-record limit includes
fixed records. Reinitialization after a ground dash comes from the live
followers and the sheet change at $08:B97C. Equipment alone is insufficient.

At 483, $013A=$9904 and $0134=$DCD8 are the camera return chain.
Moving from (576,705) to (577,702) scans Y in [670,702) and columns
$11..$1A. Scratch $00=$0321, $06=2 places the interruption in **column
$19**, the ninth. Its four heights 640, 768, 784 and 800 all miss.
The [placed extra life](x2-life-up-placement.md) at (848,688) belongs to
**column $1A**, the tenth. The link $FA34 names row 10 at $29:D673.
It cannot have caused the earlier interrupt. It affects the remaining
work. Seven initial misses and one occupied hit followed by a miss
give 11,504 + 7 × 326 + 558 = 14,344 clocks for the scan. A retained
link in an empty slot cannot justify this path. The test requires a
unique active $1518-bank owner with the correct selector and subtype,
even when invisible.

### When the last marker is free

[The original column builder and scanner](../../tools/parity/test_x2_life_allocation.py)
give these alternatives for the same strip. The counts start at $DC50,
include its RTS and exclude the caller, refresh and interrupt service.

| Status before column $1A | Scan clocks | Result |
| --- | ---: | --- |
| Already marked | 14,344 | No call to $DA70 |
| First header vacant | 16,020 | $1518 takes the marker |
| One occupied word | 16,194 | $1548 takes the marker |
| Fifteen occupied words | 18,630 | $17E8 takes the marker |
| Sixteen occupied words | 17,792 | No marker written. Retry on a later search. |

$DA82 checks the full header word. Even a zero occupancy byte with a
nonzero routine skips one vacancy for 174 clocks. The new owner keeps
its previous fractions, speed, contact flags and all bytes outside
the nine writes at +0, +5..6 and +8..13. The priority queues for this
pass were already constructed. No sprite is added on reservation.
Setup, launch and apex precede the first possible draw.

Supply a per-search `X2TriggerPlacementBuffer` to `FinishPostedTask`.
Its `ItemSlots` holds the changed bank after a claim or the unchanged
bank on exhaustion. An empty span means the item allocator did not run.
Both strips see any successful claim immediately. The instruction clock
uses the decision recorded during the search, so an NMI at $DD60,
$DD92 or either return from $DA70 never reserves another slot.
[Posted task tests](../../XSharp.Tests/X2PostedSpriteTaskTests.cs)
vary the initial line and horizontal phase across twelve such boundaries.
These controls keep the observed ninth column separate from the later
allocation. They do not identify the actual occupancy in the recording.

## From the interrupt back to the scheduler

[FinishPostedTask](../../XSharp.Gameplay.X2/X2SpriteCommandClock.Task.cs)
follows the posted task from $CF49 through the priority queues, Cx4
command zero, the short cleanup and the next slot test at $810A.
The input clock, prior page residency and live records are independent
inputs. [Boundary tests](../../XSharp.Tests/X2PostedSpriteTaskTests.cs)
use a synthetic command with one piece per record.

| Initial line / H | Later boundary | Continuation |
| --- | --- | --- |
| 214 / 1300 | $CF4E at 216 / 928 | $DD1A |
| 214 / 1302 and 1324 | $CF4E at 216 / 930 and 952 | $DD18 |
| 214 / 1326 | $CF4E at 216 / 954 | $DD15 |
| 196 / 16 | command returns at 224 / 180 | $8118 |
| 196 / 18 and 40 | command returns at 224 / 182 and 204 | $817E |
| 196 / 42 | command returns at 224 / 206 | $817C |

The $DD18 and $817E cases represent different progress through one
scheduler pass. In either case an NMI before $812B can spend a display
while the previous post is still set. The interrupted task continues.
After acknowledgment, the normal host consumes that display without
sampling the pad again, advancing gameplay, draining the decoder twice
or drawing another random value. The pending edge across the JSL to the
Cx4 routine has its own test. [Admission tests](../../XSharp.Tests/X2ArmorAdmissionTests.cs)
also exercise the runnable normal clock, including an earlier start and
the same display without armor.

## Player work before the copy

The dry, rising $50/$02 path reads the arm stock and the previous
animation marker before advancing the script. The local CPU test
and the managed clock use the player graphics directory at $9609.
With a zero directory the CPU undercounts cache misses. From $A3C8
the first 14 admitted player calls produce three pairs of transfers,
with 27, 28 and 27 bytes in the respective lists. The marker at
$A3D1 invokes $08:B078. The new $A3D4 entry has frame byte $E1,
which reuses cached image $61 without another transfer.

The marker costs 21,204 intrinsic master clocks with weapon slot zero
free and another 174 for each occupied slot it passes. If all nine
are occupied, the 15,802-clock failure keeps the stock. The caller
must supply occupancy for this operation. A successful dispatch exposes
the request for actor $1D, updates +$35, +$8F and +$A5 and posts cue 6.
The weapon slot still has its own work after the player.

`X2AirborneBusterWorkTests` generates all 14 transitions before opening
the table of observations. The states, positions, stored velocities,
script pointer and remaining duration agree with the admitted updates
at 475–490. The comparison checks the duplicate row at 484 separately.
It does not use the recorded advance bit to pace the simulation.
`tools/parity/test_x2_airborne_buster_work.py` also covers release of
jump, horizontal direction, falling, the slot scan and exhaustion.

## The second shot between the two player calls

At the eighth admitted player call (483 in the observation), the request
has raised +$35 to one. +$7D is still zero. [The actor pass](native-code/x2/x2-pool-f90d-1d.md)
initializes the core and satellites 2 and 1 in that order. With both
pools free, +$35 and +$7D then read three. On the next visit $08:BBD9
returns early on +$7D, keeping charge at eight. An isolated player call
without the prior actor pass continues charging. Changing +$35 alone
does not reproduce this difference.

The [local CPU test](../../tools/parity/test_x2_arm_flight_work.py)
runs $00:CEAB up to $00:CECA with the weapon and small-effect pools,
retaining each slot's own X and Y fractions. The table uses rightward
motion, a fixed camera at (576,705), empty pools at entry, a resource
base of zero and dry terrain. All counts refer to admitted calls.

| Call, starting at one | Player clocks | $CEAB to $CECA | Additional $1F38 units | Queues $EA, $EB, $EC |
| ---: | ---: | ---: | ---: | --- |
| 8 | 21,204 | 79,940 | 16 | 1, 1, 1 |
| 9 | 16,548 | 26,476 | 0 | 1, 1, 1 |
| 10 | 12,936 | 30,960 | 8 | 2, 1, 2 |
| 11 | 12,936 | 32,056 | 8 | 3, 1, 3 |
| 12 | 12,936 | 29,764 | 0 | 4, 1, 4 |
| 13 | 12,936 | 33,152 | 8 | 4, 1, 4 |
| 14 | 12,936 | 33,260 | 8 | 4, 1, 4 |

The empty dispatch loop costs 4,962 clocks. The shot adds 74,978
clocks on the marker visit. Each satellite requests small effect $05
three times, in order 2, 1, 0. The readers keep their own fractions
and read the earlier integer coordinates and draw selector from the
satellite's ring at $7F:B800 or $7F:B900. The first two visits still
consume work while the entire trail is hidden. A full table stops the
search and preserves earlier reservations. After a reflection or a
nonlethal impact, each reader retires when the terminal X reaches it.

`X2AirborneBusterTaskTests` checks [180 observations](../../XSharp.Tests/Fixtures/Armor/x2-airborne-volley.csv)
across the two directions, including queue order, hidden readers, bank
occupancy and a save and restore during flight. `X2PurpleTrailTests`
uses the engine's weapon factory and small slots. The scene comparison
checks the core, satellite and reader links against unique active slots.
The compiled transfer lists cover family $54 images 0 through 4.

## From the preceding horizontal strip to the marker

The [coupled check](../../XSharp.Tests/X2AirborneSearchTests.cs) starts
the camera at (565,736) with the foreground from the stage 01 package,
the airborne player and both armor followers. It holds Right + Y + B
and retains the results of each visit. The [independent CPU control](../../tools/parity/test_x2_airborne_search.py)
executes $CE75 up to $CF49, then the scan at $DC50, on the USA image.
It reads the original stage foreground and event list and clears the
consumed queues between calls. The [14 rows](../../XSharp.Tests/Fixtures/Armor/x2-airborne-search.csv)
check the component times before refresh, camera and background,
queue lengths and all 48 bytes of the first item. The item column is
included in the main column. No enemies are active in this control.

| Call | Matching player sample | Camera | Main | Item | Scan |
| ---: | ---: | --- | ---: | ---: | ---: |
| 4 | 479 | 571,717 | 139,180 | 0 | 13,786 |
| 7 | 482 | 576,705 | 133,144 | 0 | 19,664 |
| 8 | 483 | 577,702 | 227,068 | 2,656 | 14,344 |
| 14 | 490 | 586,687 | 180,720 | 11,730 | 14,438 |

Call 7 moves right from X = 574 to 576. The new column admits both
the [extra life](x2-life-up-placement.md) at $FA34 and a type 3 camera
lock at $FA39, (832,800). Each occupied item slot before the first free
one adds 174 clocks. With all 16 slots occupied, both strips fail to
place the life. The scan takes 24,884 clocks and still creates the lock.
Releasing slot 4 allows the next scan to retry in 16,716 clocks. In
the successful first case the next scan finds the life already owned.

The first dispatch of the life uses the preceding camera at (576,705).
Y = 688 is one pixel outside the top submission limit. Call 10 first
queues it. Call 11 probes (849,695), reaches material 2 and sets Y to
687 + 110/256. The last move before support leaves the fraction at 220.
Tests also vary the incoming fraction, the ceiling flag, all twelve
slope materials and flat support. A moving lower camera limit adds
236 clocks per visit even when both camera coordinates are unchanged
between the two experiments.

Starting $80F8 on line 1 at horizontal clock 0 admits all 14 calls
in this control. In a separate test, start the shot visit on line 40
at horizontal clocks 1002, 1004, 1026 and 1028. The NMI interrupts
column $19 with continuations $DD1A, $DD18, $DD18 and $DD15. The
discarded update leaves the three shot parts, 16 transfer units,
player and seed intact. The next admitted call advances the shot once.
Starting on line 14 at clock 0 avoids the interruption. This bounds
the effect of entry phase without choosing a phase from the movie.

## Disk Boy and the hidden shield

The [earlier observation](../enemies/native/disk-boy-validation.md) places
the hop decision at 457. A separate control starts the body at (720,896)
with the player inside 128 pixels, $1F1E clear, player +$2F = 8 and
the seed $EE5C. The decision draws $CB27. After the initial action
and 18 moves the body has Y = 848 + 66/256, upward speed 135/256,
script $F309 and pose 4. The owner suppresses the shield, which still
checks its link on every visit. The two tests use the [existing motion
controllers](../../XSharp.Tests/X2DiskBoyHopTests.cs) and [original
dispatchers](../../tools/parity/test_x2_disk_boy_ascent.py) independently.
The camera, lock, item and weapon controls are the same as above.

| Call | Body | Shield | Combined main work | What changed |
| ---: | ---: | ---: | ---: | --- |
| 1 | 7,926 | 798 | 148,704 | Rising |
| 3 | 8,006 | 798 | 81,164 | First negative vertical speed |
| 4 | 20,722 | 798 | 161,500 | Three floor probes without integer Y movement |
| 7 | 21,388 | 798 | 156,130 | Player contact reaches the Y test |
| 8 | 30,162 | 798 | 258,828 | Core and two satellites |
| 9 | 30,886 | 798 | 132,176 | Both satellites reach the Y test |
| 14 | 28,714 | 798 | 211,032 | All three weapon checks reject on X |

The [two 14-call runs](../../XSharp.Tests/Fixtures/Armor/x2-disk-boy-ascent.csv)
vary the incoming fractions of the vacant weapon and reader slots. With
zero fractions, calls 10 and 13 each take 724 clocks longer. An integer
center moves one pixel across the horizontal overlap threshold, so
$08:D911 falls through to the vertical comparison. Only the three
weapon slots participate. The six trail readers belong to another pool.
The body posts last in $EA. The shield posts nothing.

Both runs starting on line 1 finish without a discarded update. These
controls do not identify the movie's vacant slot bytes or cover the
other enemy and fragment slots, the earlier shot, a hit or a landing.

## Both holds from a single ascent

The [X2 CPU control](../../tools/parity/test_x2_moth_approach.py)
starts the first stored shot from the airborne state at 428. The
preceding proximity bands and seed $6BAA are explicit setup inputs.
The seed is a predecessor of the observed drop, so agreement with that
drop is a consistency check. There are 61 calls through $CE75..CF49.
The support on $0D58 releases at 437, the 8 HP body receives lethal
damage at 442, and the drop and six fragment spawns leave $79B9 and
$2F44. Disk Boy draws $CB27 at 457. The other released body in $0D98
lands at Y = 927 + 128/256. The shield retains its previous visibility
bit while absent from the live sprite list.

The [managed approach](../../XSharp.Tests/X2AirborneSearchTests.Approach.cs)
uses separate motion controllers to reach those enemy states. Its
player and physical clock join at 475 with the preceding X, Y,
air-dash descriptor $B045, charge 1 and camera (565,723). The old
descriptor shortens the combat box. The early scan at camera X = 545
has already admitted the Item Tracer marker, graphics splitter and
camera lock. These three handlers add 3,856 clocks at 483. They also
occupy the first two trigger slots, adding 348 clocks to the preceding
placement scan. The marker has no draw call.

| Observation | Main before refresh | $CF49 line / H | Next display |
| ---: | ---: | --- | --- |
| 483 | 296,982 | 209 / 806 | No admission |
| 490 | 250,140 | 168 / 374 | No admission |

These numbers use the controlled case with no palette actor, an
already posted first display at line 1 H0 and empty decoder. The same
pad stays held. Of 16 displays, 14 advance gameplay. Both repeats and
the subsequent player dispatch match all 18 rows from 475 through 492
in position, stored velocity, action, step, script, duration and
admission. No recorded hold drives the test. The first interrupt
occurs **after** the camera search in this control. The second falls
at the register save for object set 12, with continuation $B24A.
Neither is a measurement of the exact interruption in the recording.

At 490, rising past Y = 784 requests the first resource $36. The
[task scan](../../XSharp.Gameplay.X2/X2SpritePreparationClock.Slots.cs)
retains the old post from $810A through the branch reaching $812B.
Starting that job takes 2,276 clocks against 100 without a job. Slots
two through five and the last branch take another 1,008. The
[instruction tests](../../XSharp.Tests/X2ObjectSlotInterruptTests.cs)
cover 142 and 63 polling points respectively. An NMI accepted on the
last branch is blocked. An edge after its sample reaches the store
that clears $09CE, which allows a fresh display post.

## Limits and reproduction

The times above are **phase controls**, not measured entry clocks for
the movie. The available samples do not give the pre-copy CPU phase,
the full live queues, item owner and cache state together. A real
bank-$29 check validates the directory independently. The timing model
covers uninterrupted flight before the speed cap. Impacts, detachment,
other live actors and the starting phase still need a combined timing
check against the recording.
The controlled interval selects both holds independently. It does not
establish the uninterrupted route from the beginning of the movie.

On Windows, use the existing muted BSNESv115+ capture path and sample
$CF49, $CF4E, $DC50, $DD18, $9F3E, $D36D, $7E:2680, $D2AA, $817E and
$812B with the CPU beam, pending interrupts, $09CE and task stack.
Retain the six lengths and pointers, all three fixed slots before and
after publication, and the $1518 owner of $FA34. Check 479, 483 and 490
and repeat on the Burner entrance, Gator, Sponge and Stag. Then run an
unpaced scene from input zero including invisible actors.

Run the managed checks with audio muted and the optional local X2
image configured. No movie file is required for the synthetic tests.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2CameraColumnInterrupt|FullyQualifiedName~X2Sprite|FullyQualifiedName~X2TaskYieldInterrupt|FullyQualifiedName~X2PostedSpriteTask|FullyQualifiedName~X2ArmorAdmission|FullyQualifiedName~X2Moth|FullyQualifiedName~X2PlacedLife|FullyQualifiedName~X2AirborneBuster|FullyQualifiedName~X2AirborneSearch|FullyQualifiedName~X2PurpleTrail|FullyQualifiedName~DiskBoy|FullyQualifiedName~X2Scriver|FullyQualifiedName~X2ObjectSlotInterrupt|FullyQualifiedName~X2SmallObjectWorkPlanner'
(cd tools/parity && python -B -m unittest test_x2_airborne_search test_x2_disk_boy_ascent test_x2_moth_approach)
```
