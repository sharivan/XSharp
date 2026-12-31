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
neighboring controls take the 158-clock exit and have the same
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
| 8 | 21,204 | 79,868 | 16 | 1, 1, 1 |
| 9 | 16,548 | 26,404 | 0 | 1, 1, 1 |
| 10 | 12,936 | 30,888 | 8 | 2, 1, 2 |
| 11 | 12,936 | 31,984 | 8 | 3, 1, 3 |
| 12 | 12,936 | 29,692 | 0 | 4, 1, 4 |
| 13 | 12,936 | 33,080 | 8 | 4, 1, 4 |
| 14 | 12,936 | 33,188 | 8 | 4, 1, 4 |

The local [clock](../../tools/parity/test_x2_airborne_buster_work.py)
counts four slow fetches for a long jump ($5C), irrespective of the
accumulator width. The previous counter charged an extra data read.
Correcting it removes eight clocks from each of the three projectiles
and six readers per visit. Only timing columns changed in the existing
five tables. The empty dispatch loop costs 4,962 clocks. The shot adds 74,906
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
| 8 | 483 | 577,702 | 226,996 | 2,656 | 14,344 |
| 14 | 490 | 586,687 | 180,648 | 11,730 | 14,438 |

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
at horizontal clocks 1074, 1076, 1098 and 1100. The NMI interrupts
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
| 1 | 7,918 | 798 | 148,696 | Rising |
| 3 | 7,998 | 798 | 81,156 | First negative vertical speed |
| 4 | 20,714 | 798 | 161,492 | Three floor probes without integer Y movement |
| 7 | 21,380 | 798 | 156,122 | Player contact reaches the Y test |
| 8 | 30,154 | 798 | 258,748 | Core and two satellites |
| 9 | 30,878 | 798 | 132,096 | Both satellites reach the Y test |
| 14 | 28,706 | 798 | 210,952 | All three weapon checks reject on X |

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

### First teleport and palette phase

A second control starts with the [CP0 preload and READY](../../tools/parity/test_ready_palette_dispatch.py).
The original stage 01 code leaves $1818 vacant until player dispatch 37.
At camera Y = 632 the search admits $FA07 at (128,896), ID $33, selector
$20. The next pass checks for a duplicate and pass 39 posts the first
palette write, leaving $8128 and 12 ticks. The test advances that actor
alone to pass 206, then includes it in the 34 setup passes and all 61
ordinary visits. The player remains within its activation window during
the gap. This assumes no palette pause or earlier missed player dispatch.
The [earlier comparison](handoff-2026-12-27/metrics.csv) has 729 active
player samples starting at 189. The first two [post-READY repeats](x23-movies/x2-clock-summary.csv)
are later, at 484 and 491. This places the join at 475 on pass 287.

The [palette variant](../../XSharp.Tests/Fixtures/Armor/x2-moth-approach-entry-main.csv)
reaches $812E with four ticks at the join. The next write at 479
advances to $8131. The actor occupies $1818 before the marker claims
$1838. [All six fragments](../../XSharp.Tests/Fixtures/Armor/x2-moth-approach-entry-fragments.csv)
move up one slot. Their draw parity changes with the slot and counter.
The variant also uses the starting camera limits (0,2048,512,760).

Both runs agree with the [14 original upload queues](../../XSharp.Tests/Fixtures/Armor/x2-moth-approach-entry-uploads.csv)
before transfer. The check covers each $0500 descriptor byte and the
ordered lengths at $7E:F000. On the pass preceding 483, X posts 512 and
384 bytes for destinations $6000 and $6100. Four separate 64-byte tile
runs bring $A6 to 272. No palette upload or fixed fill is pending then.
The BSNES run confirms those two uploads and four tile lengths.
The additional player palette request on the following pass is separate.

| Observation | Main without palette | $CF49 line / H | Main with palette | $CF49 line / H | Next display |
| ---: | ---: | --- | ---: | --- | --- |
| 479 | 192,360 | 119 / 1334 | 195,556 | 122 / 494 | Admitted |
| 483 | 296,870 | 209 / 706 | 298,236 | 210 / 722 | No admission |
| 490 | 250,028 | 168 / 264 | 251,394 | 169 / 320 | No admission |

Both controls start with an already posted first display at line 1 H0
and empty decoder. The same pad stays held. Of 16 displays, 14 advance
gameplay. Both repeats and the subsequent player dispatch match all 18
rows from 475 through 492 in position, stored velocity, action, step,
script, duration and admission. No recorded hold drives either test.

At 483 both synthetic runs reach the HUD before the interrupt. At 490
they return to $811A without the palette and $817C with it. The
original control at line 210 H714 still provides a useful
[phase sweep](../../XSharp.Tests/X2PostedSpriteTaskTests.cs).
The ninth call requires an offset of 4,404 to 6,578 CPU clocks there,
with $DD18 only from 5,884 to 5,906. These ranges locate the polling
window. Neither the synthetic runs nor the stored-shot regression below
apply any of those offsets.

At 490, rising past Y = 784 requests the first resource $36. The
[task scan](../../XSharp.Gameplay.X2/X2SpritePreparationClock.Slots.cs)
retains the old post from $810A through the branch reaching $812B.
Starting that job takes 2,276 clocks against 100 without a job. Slots
two through five and the last branch take another 1,008. The
[instruction tests](../../XSharp.Tests/X2ObjectSlotInterruptTests.cs)
cover 142 and 63 polling points respectively. An NMI accepted on the
last branch is blocked. An edge after its sample reaches the store
that clears $09CE, which allows a fresh display post.

## Stored shot and the two recorded returns, 29 December

Three read-only BizHawk 2.11 / BSNESv115+ passes at normal speed
agree on all 918 low-WRAM samples, including sample zero. The Linux
runs reported the Waterbox build warning and two X11 BadMatch warnings.
The evidence here covers CPU and memory only. No image timing was inferred.

The original $09CC is $8F at zero and through 188. Starting at 189, the
287 calls through 475 leave $AE. The second stock is still visible at
the join. Its countdown, level and selector (+5A/+5B/+82) are 2/1/6.
The sequence timer +80 is 7. The weapon and reader slots start with no
subpixels. Five of the six small debris slots retain 64/256 in Y.
Both fixed armor followers are active. Life and maximum life are 26.
The received state, CPU phase and initial queue are test inputs only.

The [original routines](../../tools/parity/test_x2_airborne_buster_work.py)
explain the change in the [work table](../../XSharp.Tests/Fixtures/Armor/x2-moth-stored-work.csv).
At $08:BE18 a nonzero +5B decrements +5A. On expiry it reloads two,
copies the selected row and toggles bit 1 of +82. The stored-shot
notification additionally needs level one, no first stock, a remaining
second stock and the low nibble of $09CC clear. This sends command 7
at 477. At the marker, $08:B078 consumes the stock only on successful
allocation. It ends the blink and restores the player palette. At 483
the extra work is 5,718 clocks for the active display path and 136
for the sequence timer restarting after expiry. The compact +20
descriptor still selects the airborne collision box.

The copy clears the word starting at $A1 and increments $A2. The
restore clears only $A1 before incrementing $A2. A later $A1 request
takes precedence, as on 479. Otherwise $7E:209A submits one 96-byte
DMA even when $A2 is two. Both requests survive the blocked NMI at
484. The normal NMI at 485 consumes them together with four 128-byte
uploads and eight tile runs. $9F3E tests bit zero of +7E before HP
or Start. Reaching the Start check instead adds 128 CPU clocks and
changes later polling phases even though the game never pauses.

The [third approach](../../XSharp.Tests/X2AirborneSearchTests.Approach.cs)
starts once at $812B on 475, line 95 H1278, master clock 2,398,056,718.
Two 416-byte requests and one player palette request are outstanding.
It advances independently with the held pad. A SHA-256 assertion checks
all 70 arrivals (14 passes times $CE75, $CF49, $DC50, $D25A and $812B)
as little-endian signed 64-bit master clocks in task order. An interrupted
pass can span two displays.

| Display | Main CPU clocks | $CF49 line / H | $CF49 master clock | Blocked NMI on next display | Saved PC | Handler clocks |
| ---: | ---: | --- | ---: | ---: | --- | ---: |
| 479 | 201,274 | 126 / 998 | 2,399,528,186 | none | — | — |
| 483 | 304,090 | 214 / 1306 | 2,401,077,990 | 2,401,091,800 | $00:DD18 | 5,312 |
| 490 | 251,394 | 169 / 354 | 2,403,517,222 | 2,403,593,372 | $00:817E | 5,378 |

The first interrupt follows $DD15 with $FA34 in A, at camera column
$19. HUD starts after RTI. The second interrupt follows $817C, after
the task has saved its stack. Neither runs a second actor pass.
This resolves the previously unobserved return addresses for this
interval. No asset, state or full CPU trace is required by the clock.

The independent run on the shared research branch at `b14ecf0e`
(`docs/parity/cloud-reviews/p01-moth-interrupt.md`) reports the same
three arrival times, both stacked return addresses and the 5,854-clock
difference. It also compares 26 consecutive video buffers at normal
speed and under frame advance. That check relates the two BSNES runs,
not the host renderer to BSNES.

## Absolute phase from the stored state, 29 December

The shared study `a780755a` identifies the first clock at V225. The
unmodified importer retained only low WRAM for X2 and X3. It lost the
absolute counter in both the neon entrance and Frost Shield. A cold
clock at V225 would place both on the wrong field.

`BsnesCx4Waterbox` checks the core, the game's memory block and the
Waterbox layout. In this build the count is a little-endian 64-bit word
at page `$5CE` offset `$498`, with a second low word of 32 bits twelve
bytes later. The file position depends on preceding dirty pages. Exclude
the one-page ELF `.invis` section at page `$210` from that count. The
sixteen stored X2/X3 starts cover five file positions. Never scan the
payload for possible counters. Unsupported layouts and disagreement
with V225 H0 leave the time unavailable without disabling input import.

With a continuous non-interlaced NTSC counter that starts on the even
field, one pair is 714,732 clocks. The even field lasts 357,368. The
odd field loses four clocks on line 240. The recovered counter already
includes elapsed refresh and DMA time. The next CPU operation must
charge only the stalls it crosses.

Both Moth entrances start at 2,228,483,912 on an odd field. The counter
also recovers every V and H in the 2,833-row observation of the neon
route. Frost Shield starts at 6,686,982,128, also odd. All 78 observed
task and handler starts across the three X3 clock fixtures have the
predicted field, line and horizontal master cycle. The recorded V, H
and field now serve as checks instead of constructor arguments.

The original port loop is still running at the initial boundary. The
first 23 posts are held. Both routes reach the same player entry on
display 189. The burner path publishes two additional descriptors for
190. From 484 to 495 inclusive, the neon route executes ten player
updates and the burner route executes twelve. Matching the initial
phase alone cannot supply this difference in work.

The optional `BsnesCx4ClockTests` inputs are `XSHARP_TEST_MOVIES` and
`XSHARP_TEST_X2_INTERRUPT` (the private scheduler CSV produced below).
Synthetic cases cover both sides of the short line, counter rollover,
refresh, page movement, stale mirrors and invalid headers.

## Receiver clock at the saved comparison (29 December)

The saved CPU is at the branch after $83F9. The other processor has
completed the read at $071D. The active selector is $53 and the transfer
from $0B:F3A2 is already in its last block. `X2PendingPortBlock.Resume`
requires the blocked post, consistent bank and cursor, the suspended
control path, and a matching display boundary. An unsupported start
returns no model. The reader retains control registers and clocks only.

Use integer units with C = 21,477,272 and S = 2,050,560. Subtract the
two outstanding CPU clocks from the saved phase, giving R = K − 2 S.
The pending reply occurs at A = R + 65 C for an ordinary match or
R + 129 C for the terminal header. Add 4 C when the sequence wraps.
A comparison at relative master clock t sees the new reply only when
t S > A. The next read is the first point at or after the next CPU
strobe on the grid A + 7 C + n (16 C), with n nonnegative. A write
coincident with this read is visible. The comparison result survives
an interrupt between the compare and its branch.

For both saved starts K = 139,112,168. All 5,771 data stores together
take 71,669 comparisons. The final drain and terminal header take
another 15 and 29. Sixteen blocked handlers return once to $83DF,
seven times to $83EB and eight times to $83EE. From the initial
boundary up to $8456 before RTS, the model counts 5,247,820 CPU
master clocks and 5,406,380 elapsed, including refresh. The return
adds 42. Omitting the two outstanding clocks leaves the first six
stores unchanged but changes the seventh from 12 to 13 comparisons
and affects 474 stores overall. These counts check the result and
do not pace the uploader.

Run `X2PendingPortBlockTests` with the same movie directory as
`BsnesCx4ClockTests`. This first check stops at the end of the interrupted block.

## From the terminal echo to admission (29 December)

The saved $8498 caller has one dependent left before the $8475 head.
The $09:8000 directory gives $0C:B51D for $5A (12 and 548 bytes) and
$0A:87F4 for $12 (1,934 bytes). An optional X2 USA test checks those
headers and the selector cursor without copying any contents.

`X2PortAdmission` continues on the same clock. The Waterbox reader
checks the receiver's saved returns, zero reset mask, timer gate,
retained high echo and the port shadow. The timer has 7,313 half cycles
to the next pulse at the initial boundary. The receiver drains the timer
20 half cycles before each terminal echo. It reads the mode at +137
from the echo and every 92 half cycles thereafter. The confirming read follows at +8. A write between
the two reads causes a direct retry at +24. A changed timer path is
unsupported. The two zero-mask resets each take 4,036 full receiver
cycles. The primary adds an eight-cycle call.

At $83C5 the read at +26 usable clocks must be strictly after the low
reply. The second strobe at +32 still sees the retained $BB, 53 to 54
and 47 to 48 master clocks before the identical high rewrite. Waiting
for the rewrite would add one attempt to each selection. The first
header samples seven half cycles after that rewrite, repeats at 20 and
replies after 73. The first sequence uses 15, 16 and 49 respectively.
Subsequent nonempty headers take 85 from acceptance.

| Request | Ready attempts | First header still old / new | Successful read | Header attempts |
| --- | ---: | --- | ---: | --- |
| $5A | 468 | +768 / +770 | +794 | 15, 18, 29 |
| $12 | 438 | +932 / +934 | +950 | 18, 28 |

Header offsets are elapsed master clocks from the low-byte write.
The second mode preserves the comparison flags across a return to
$83CA. The uploader sends 8,265 data bytes and makes 102,606 sequence
comparisons plus 60 drain comparisons. The original post survives 23
handlers. After slot zero suspends, the dispatcher clears the post
before the last empty descriptor. The first normal vector is at V225
+118, with $8103 on the stack. Restored Z takes the stale branch.
Admission at $8105 is at V225 +12,368. Both starts reach it after
7,990,384 usable and 8,231,784 elapsed clocks. No future input, retry
count or handler callback is used to advance this model.

`X2PortAdmissionTests` covers both starts, a synthetic full run, dirty
page shifts, negative stack and gate controls, the two sides of the
mode comparison and the optional directory check. The timing matches
the independent receiver study in research commit `59efce4b`.
## From the first post to player dispatch, 29 December

`X2ReadyAdmission` continues the same physical clock without taking a
new phase, retry count or saved CPU return address from a later display.
The first pass through $9851 prepares an empty display. $9868 allocates
the READY task and launches a fade in slot four. The next 164 passes
advance the existing READY program. $01:EABF, the animation branch,
the first camera assignment and the following stationary camera checks
have distinct costs. Slot four posts 15 times. Its two-visit wait,
final brightness clamp and return to the inactive list use separate
paths. $812B clears each post before the next idle poll.

Both entrances made 165 resident CX4 commands before gameplay. There
were 130 READY submissions and 35 empty lists. The stage life meter
clamps the initial 32 to the installed capacity of 26. Its $D25A to
$D36D interval costs 10,396 usable clocks. An empty queue takes 1,478
clocks to reach $7E:2680. A submitted record adds 1,996. The two device
status loops account for another 501,306 clocks across the sequence.
The command page is already resident and the HUD reserves 16 entries.

At the 166 vectors through player dispatch the idle branch on stale Z
executes 70 times. The other 96 resume at $8100. The last vector is at
V225 +132 and $8105 at +12,390. At the first $CEA4 both calls are at
V225 +16,582, absolute master clock 2,295,685,302. The test predicts
the values before opening the callback file. The 993 checks per entrance
cover the vector with its saved PC, admission, list entry, device command,
return to $D2AA, post clear and the first player call. This agrees with
the independent CPU work in research commit `d3ca01a5`.

The new normal-speed BSNES v115+ runs also cover the rest of both
recordings. The observer checks the initial memory and all later low
WRAM against the historical streams. The checker reconstructs every
beam coordinate, including the odd short line, from the absolute clock.
There was one Waterbox hash warning and two X11 BadMatch warnings per run.

| Entrance | Samples | CPU callbacks | Admissions | Player calls | Missing player calls after READY |
| --- | ---: | ---: | ---: | ---: | --- |
| Neons | 918 | 22,813 | 892 | 727 | 484 and 491 |
| Burner | 798 | 19,545 | 774 | 609 | None |

On Neons the interrupt stacks $8103 at 479, 483 and 490. The old post
is still set on 484 at $DD18 and on 491 at $817E. The decoder on 494
and 495 stacks $B31E and $B319 after the clear and still admits X.
On Burner even the return to $B329 on 490 retains the new post.
Testing only whether the CPU was in its idle loop gives the wrong rule.

To repeat privately, run `tools/parity/x2_stage_task_clock.py` with
`--capture`, a fresh private `--output`, `--movies`, `--emulator`,
`--rom`, `--cx4` and the two movie stems as positional arguments.
Omit `--capture` and the source paths for an offline recheck. Set
`XSHARP_TEST_X2_TASKS` to that output root, `XSHARP_TEST_MOVIES` to the
private BK2 directory and `XSHARP_TEST_ROM_X2` to the local X2 USA image
to enable the complete callback comparison in `X2ReadyAdmissionTests`.
Neither the optional clock nor the original observations supply a
gameplay decision to the free engine. The interval from $CEA4 to the
previous measured join at 475 remains to be integrated.

## Fractional command retirement on the slope, 29 December

The BSNESv115+ CPU debits a complete step before it finishes ticking
the beam. After correcting each line crossing for that step, the
number of CX4 ticks between A and B is
`ceil(B * 20000000 / 21477272) - ceil(A * 20000000 / 21477272)`.
The count must exceed the command work. The fractional phase belongs
to the absolute power-on clock. An arbitrary relative counter and beam
retain the previous conservative bounds. A missing page poll or an
intervening interrupt also prevents this shortcut.

The former bounds rejected a measured 8,889-tick command. At origin
3,617,066,332 and H138, the corrected interval has A = origin + 2,
B = origin + 9,548. Its 8,890 ticks permit retirement on line seven.
Moving both endpoints two clocks later leaves exactly 8,889 ticks,
which requires another line. A relative clock still rejects the tie.
The first control uses visits 321–323 and the two longer commands
check different trigger positions with the same work.

| Slope visit | CX4 work | Page reads | Command reads |
|---|---:|---:|---:|
| 321 | 8753 | 5 | 118 |
| 322 | 8889 | 13 | 118 |
| 323 | 8996 | 5 | 135 |
| 351 | 10159 | 8 | 135 |
| 352 | 10159 | 14 | 135 |

The normal-speed Linux run checked all 569 low-WRAM samples and
16,772 callbacks. BizHawk logged the known Waterbox warning and two
X11 BadMatch messages. Repeating the private observer above with
`--lists` and the stem `Moth Stage (slope jumps)` adds an 8 KiB
sample at each $D36D. Set `XSHARP_TEST_X2_LISTS` to the resulting
recording directory and provide `XSHARP_TEST_ROM_X2`. For every one
of the 568 visits, `X2PublishedListTests` reads the six live queues,
the published armor, X and the HUD reservation and computes the time
from $D36D through $7E:2680, both port writes and $D2AA. All four
boundaries match per visit. Each visit starts from an observed list
and clock. This proves the interval only. No movie is certified here.
See research revision `9cb5348a` for the independent CPU run and
`b1598154` for the shared X2/X3 divider.

## First player return, 29 December

The first call now includes the controller remap, weapon selector,
palette and tile requests and the initial teleport cell. It uses the
same clock as the earlier READY work. No observed player timestamp
is used to advance it.

| First call | Neons | Burner |
| --- | ---: | ---: |
| Raw pad | `$4000` | `$4120` |
| New weapon offset | `$00` | `$14` |
| Selector with call and return | 740 | 20,782 |
| Intrinsic clocks | 16,648 | 36,690 |
| Elapsed clocks including refresh | 17,168 | 37,810 |
| Absolute return at `$00:CEA8` | 2,295,702,470 | 2,295,723,112 |
| Pending descriptors | 2 | 4 |
| Transfer units | 9 | 41 |
| Player palette requests | 0 | 2 |

The mapped prior word in `$0A0E` survives the wait. A held shoulder
on the physical pad can therefore produce a new mapped edge even
when the NMI edge is clear. In the other direction a retained mapped
shoulder suppresses the switch. The one-visit cooldown wins over a new
edge. Both shoulders together still request the player palette.

The selector walks the available inventory. A newly selected weapon
uses the seven-byte descriptor list at `$06:9664` plus the group
and selector offsets. The indexed word accesses charge page carries
separately. The weapon cost in `$1F38` is a flat 32 units even when
the listed lengths differ. The initial `$2F:A49E` cell requests image
`$3C` and two more transfers of 224 and 64 bytes.

`tools/parity/test_x2_spawn_dispatch.py` runs the actual controller
and player code for seven entry cases and 22 directional selections.
`X2SpawnDispatchTests` compares the two directions, all ten offsets
and the empty inventory with synthetic and private descriptor lists.
`X2ReadyAdmissionTests` starts at the saved clock. On the shared
research branch, `be69ac95` extends the CPU comparison through both
final inputs. Its 727 and 609 player calls agree with the private
normal-speed observations. The two blocked Neons displays are 484
and 491. A retained decoder interrupt with a cleared post can still
admit a call. These comparisons constrain the remaining bridge from
the first return to the live actor and worker passes. They do not
pace ordinary playback.

## Teleport through release, 29 December

The next call to `$08:A5E7` installs speed `-$0800` and script
`$6F` without integrating Y. The descent at `$A60A` consults last
visit's contact bit before moving. A nonzero `+$64` costs 38 extra
master clocks even on the decrement to zero. The later terrain
pass can now see the floor. It preserves the subpixel, sets bit 2
in `+$2B` and changes the next action visit to the `$A616` path.
The latter selects script `$70`. Its incoming end marker, read at
`$A628`, releases X. There is no admission count in the rule.

Both private entrances contact the floor on player call 60, change
step on 61 and leave action `$22` on 69. Burner also crosses a
weapon selection during descent. Buster charge, direction timers
and palette transfers continue while X cannot walk. Across calls
2 through 69 the independent player intervals from `$CEA4` to
`$CEA8` total 925,432 master clocks in Neons and 943,778 in Burner.
The first pair, 12,614 and 12,700, previously had no supported
continuation.

`X2TeleportPlayerTests` checks the individual intervals and state
transitions together by digest. The record includes action and step,
requested Y, animation cursor, image, selector, charge and palette
state, terrain delay, transfer count, work units, palette requests,
corrected Y and contacts. Four synthetic descents vary the floor and
delay. The CPU test in `tools/parity/test_x2_spawn_dispatch.py`
isolates action and selection with controlled contact. These are
separate early and late visits. Intervening actors and uninterrupted
display admission still need integration. A new shot, release of a visible charge or an unsupported
selector must not inherit the cost of an ordinary descent.

## Charging through the first stride, 29 December

The two recorded entrances now resume the ordinary player call from
the actual outgoing teleport state. The final landing cell remains
cached. Action zero installs the standing script before selecting
action two. A manual dash from either substate of action two visits
$08:D673 from $BB8D, including the probes on both sides when the way
is clear. An ordinary running dash does not take that route. The
charge call at $BBD1 runs before dash selection. A palette request and
the change of charge phase at counter 80 have independent costs.

| Entrance | First standing call | First stride or dash | Next call | Total of calls 70–80 |
| --- | ---: | ---: | ---: | ---: |
| Neons | 30,328 | 17,490 | 48,472 | 245,992 |
| Burner | 30,248 | 42,898 | 22,952 | 241,466 |

Counts are intrinsic master clocks for $00:CEA4 through $CEA8. The
saved-state tests use the input stream and the direction timers carried
through release. In separate flat-ground controls, 27 calls with the
same held shot and two dash edges cost 528,056 and 523,530 clocks in
both the CPU and managed tests. The small-object worker is deliberately
absent in that control, so the initial spark retains a slot. The
recorded paths require the real late terrain result on the ramp and
the real slot retirements. Neither controlled sum is a display clock.

## From the first stride through takeoff, 29 December

The dash uses the previous contact before $00:CF1A resolves movement.
The center can land on each of the twelve ordinary ramp types. A side
probe inside the same material cannot set floor contact. On $39 or $3A
the center retries one map higher at $08:D4CA with $0E set to $80.
The retry adds 3,958 master clocks and applies the upper surface even
when the sampling row wraps. `test_x2_slope_work.py` checks a hit, a
miss, both side probes and both supports per type on the USA CPU.
Drifting materials still need the additional side pass.

| Entrance | Player visits | $CEA4 through $CEA8 | $CF1A through $CF1E |
| --- | --- | ---: | ---: |
| Neons | 70–97 | 546,172 | 470,066 |
| Burner | 70–96 | 528,378 | 449,370 |

`X2TeleportPlayerTests` now keeps the early and late calls together
on the loaded foreground, with the recorded inputs and a live spark
until its animation retires. Both paths climb from Y=943 to 927 and
clear floor contact on the jump. The original late contact changed
the next early call, so reproducing the early totals alone was
insufficient. This control keeps the camera bounded, uses a resident
list and omits other actors and effects. It cannot time the display
or predict the interrupted return on its own.

## First landing and enemy reservation, 29 December

The late pass uses the airborne floor selector written on launch.
Clearing it in midair falsely produces a floor contact five visits
early. The live selector remains 8 until the late collision at
$08:D265. At that point the mode is still 8 and contact bit 2 is
set. The next dispatch consumes the contact.

The paired dispatch test now reaches visits 126 and 125. Each digest
checks both work intervals in the table above and raw X and Y as four
little-endian 32-bit integers followed by mode, substate and contact
as three bytes per visit, starting at visit 70. The arrivals share
X=314+174/256. They retain different Y fractions. Expected work and
state come from the original player dispatches and late foreground
routine, independently of the managed planner.

The first camera search for the hanging actor needs a free enemy slot
and a live placement link even before the actor runs. The dispatch
test reserves the header on visits 100 and 99. The separate placement
tests exercise empty, partially occupied and full banks, reentry, the
two adjacent supports and the later Disk Boy entry. Callers with no
owner for these enemies still reject the event. The reservation does
not account for actor execution, animation, graphics loading or the
interrupt clock.

## Second jump and arm stocks, 29 December

The input edge for dash can coincide with a jump during walking.
$08:BB8D selects the new dash before $08:9CBD tests the jump.
The walk admission costs 6,350 master clocks including the JSR.
Action two additionally probes both walls. On the clear path this
adds 16,532 clocks, allowing for the shorter branches at $BB9C
and $BB4F. The previous decomposition counted ten of those clocks
in the probe instead of the shared startup. It matched the first
stride but missed both later walking dashes.

The paired control now retires the small dust slots when their
animation reaches the marker. Leaving six old slots occupied
would charge six extra header reads at the next dust allocation.
The input caller passes the arm upgrade from the original equipment.
$08:BBD1 reads the old palette pair before advancing the charge.
The two stored shots appear together at 140 and both change at 200.
Without the upgrade the counter still advances and wraps at 256.
`test_x2_held_stock_clock.py` isolates both blink phases and the
unarmored threshold and wrap.

The same digest layout now runs from visit 70 through 205 for
Neons and through 152 for Burner. Neons has reserved both additional
enemy links and holds two upgraded shots. Burner has two initial
stocks and releases the button on the next visit. Actor work,
the later special controls and full clock integration remain open.
These are dispatch indices, not movie input indices.

## Walking launch and simultaneous dash, 29 December

The next Neons jump starts with a stride and no fresh dash. The
ground controller rejected that edge. At $08:97DB, after the dash
check, $B9C8 selects the walk speed by magnitude. $9827 consumes the
first upward step during the same call. A simultaneous dash edge is
admitted first at $BB8D and leaves the jump at substate zero with
the boosted horizontal speed. The late terrain call needs $2F = 8
in either case.

The isolated original and managed tests use both directions, three
speeds and both button combinations. The original control includes
an inactive shot timer ($50 = $FF) and the player graphics base
($31 = $9609). A zero timer instead reloads a posture at $B94C and
a null graphics base changes the tile transfer work at $C9DF.
All twelve cases agree on work and motion. These are dispatch
checks. The stage still needs its actor visits and interrupt budget
from the opening.

## Air dash and first enemy slot reuse, 29 December

The second direction edge in the air was rejected before the caller
could reach the next shot. $08:BAE7 tests this edge before decrementing
the tap window. With the leg upgrade, a clear leading edge and ordinary
jump speed, $BB65 accepts it even on the last count. $9D04 sets the high
byte of vertical velocity to $FF and keeps the fraction. $C610 moves X
without gravity. The spark uses subtype two. It shares sheet $60,
animation one with the ground spark, but $01:EB52 retires it against
action $54 instead of $14.

A wider dash regression exposed a ten-clock error in the preceding
walking work. $BB8D costs 6,350 in both cases. At $B981 the helmet bit
alone replaces a taken branch with a two-byte immediate load of $18.
This adds ten clocks on entry, including on an air dash. With the same
running state and no shot, the first two calls cost 26,110 and 23,960
without a helmet, or 26,120 and 23,960 with it. The earlier stride
decomposition assumed that the helmet was always installed.

The two player digests now reach the last held fire visits, 239 and
152 respectively. At each visit the test separately checks a digest of
the active enemy slots after their controller pass, ordered by slot.
The digest includes ID, action, step, both positions with fractions,
seven-bit image, remaining time and script flags. There are 269 such
observations for Neons and 53 for Burner. The test keeps the actors
that are outside the draw window. The first hanging body starts
retirement at 205 and releases its slot at 206. The placement scan
reserves that slot for Disk Boy at 208 and his shield enters at 209.

This isolates active records at $0D18. The high graphics request bit,
support objects, projectile pools, stale bytes in free slots and the
complete actor timing and draw order still need their own comparisons.
The player clock excludes actor work and remains separate from the
uninterrupted display clock required for the column return.

## Releasing fire with two arm shots stored during the air dash, 29 December

On the first release after the held-fire prefix, $08:BD19 replaces
action $54 with $4A before the current action dispatch. $08:A7CF loads
the initial image, $08:AD75 restores air speed, and $08:BAB2 selects
action $4E for the next update. Neither X nor Y moves on the release
itself. The animation has already changed. No projectile has spawned.

The [CPU controls](../../tools/parity/test_x2_spawn_dispatch.py) vary
both directions, three tap counts, three palette states and whether
jump is newly pressed. Holding jump from the preceding visit takes
$08:A7ED through $08:A7FA, clears the vertical velocity and costs
128 more master clocks than a fresh press. The fresh press keeps
$0553. The palette update is independent, including the two-clock
difference between the alternating reloads. The
[managed controls](../../XSharp.Tests/X2GroundEntryTests.cs) check all
36 combinations. Before separating the two branches, all six tap and
facing cases failed on held jump.

On Neons, player visit 240 takes 22,634 clocks before the late
12,044-clock contact pass. X remains at (159011, 223521) in 1/256
units. The next action starts at image $52, with both stocks intact.
This extends only the player and contact checks. The actor digest
through 239 and the Burner prefix through 152 remain separate.

## First stored shot in air, 29 December

The next player dispatch uses $4E. The incoming flags at +0F
drive both the launch and the exit. On the seventh visit $08:C65F
selects the cell with flag $40. On the eighth visit $08:B05F
scans $10D8 through $12D8 in steps of 64. The first free slot
receives actor $03 and command $78. Each additional occupied slot
before success costs 174 master clocks. With all nine occupied,
the call takes 238 clocks more than first-slot success. Denial
keeps both stocks and still advances the animation. A successful
first launch clears +8E and leaves +8F and its palette active.

The [CPU forks](../../tools/parity/test_x2_spawn_dispatch.py)
and [managed comparisons](../../XSharp.Tests/X2GroundEntryTests.cs)
follow 22 visits facing each way. Releasing the direction clears
horizontal speed. Pressing it again on the terminal marker sets
the speed without moving or changing the image. The next dispatch
is $08/00 with +87 bit 2 set. The dry controls compare positions,
velocities, animation, slot scans and intrinsic clocks. They give
15,694 and 15,690 clocks on the successful launch visit for right
and left respectively. On the air-dash route these calls correspond
to player visits 241 through 262, with the first request at 248.

The live [first weapon owner](../../XSharp.Gameplay.X2/X2AirborneBusterTask.First.cs)
now performs the later +7D write in both directions. From visit 241
through 262 the player supplies the launch request and the actor
keeps its claim even on the dispatch that leaves $4E. Nothing injects
the charged count into that sequence. The [native control](../../tools/parity/test_x2_first_arm_flight.py)
and [slot tests](../../XSharp.Tests/X2FirstArmBusterTests.cs) cover a
free first slot and occupied prefixes, both vacant fractions, retained
speed words, the gun anchor and the first loop of group $9E.

| Local weapon visit | Right-facing handler clocks | Additional left-facing clocks | Graphics units |
| --- | ---: | ---: | ---: |
| 0, allocation | 1452 | 32 | 0 |
| 1, follow muzzle | 6892 | 32 | 9 |
| 2 and 4 | 5082 | 32 | 3 |
| 3 | 2754 | 32 | 0 |
| 5 | 2824 | 32 | 0 |
| 6, start flight | 6178 | 18 | 12 |
| 7, 9, 11 and 13 | 2604 | 6 | 0 |
| 8, 10 and 14 | 5992 | 6 | 12, 11 and 12 |
| 12, loop | 6100 | 6 | 12 |

Camera rejection still leaves the pending upload in the queue.
Horizontal rejection saves 432 clocks, vertical rejection 268.
The next 752-clock visit retires the weapon and releases both
counters. The 121 managed controls and seven original routine
checks cover these paths and the neighboring volley. They leave
the complete actor and display schedule at 484 open.

## Charge ownership, continued camera selection and arm contacts, 29 December

The entrance comparison in `2e149edb` consumes the same two controller
streams. These are logic visits counting the player teleport.
Camera observations start on the first walking pass.

* On release the first remaining difference was bit zero of X's
  `+$A5`. The charge particle still owned it. The action call starts
  the jump but the handler at `$2A:C195` in the `$0B48` pass clears
  that bit when the charge drops below phase four. The retirement
  costs 580 master clocks after the sprite is initialized. A failed
  reservation leaves the request bit set. Health loss uses a
  separate 522-clock branch.
* The [effect controls](../../XSharp.Tests/X2ChargeParticleWorkTests.cs)
  check entry, 22 image advances per loop, exact counters 80 and 140,
  both arm configurations, camera edges and slot loss. The private
  checks compare 2,201 bytes on the neons entrance and 1,330 on
  Burner. Both also check the four integer scroll words on each
  camera visit. There are 193 camera samples through visit 262 and
  83 through 152 respectively.
* The next difference was the hanging body in slot one at visit
  249. The shot overlaps the support before the released receiver.
  A lethal notification sets routine six. The next weapon pass at
  `$01:8AFE` rejoins routine two at an additional cost of 76 clocks
  and keeps its animation, travel and remaining contacts. The same
  shot can therefore deplete the falling body. The notification is
  conditional on the current primary box and a confirmed depletion.
  A nonlethal contact must go through the damage handler.
* The [release comparison](../../XSharp.Tests/X2TeleportPlayerTests.First.cs)
  checks 23 successive player and weapon passes and the active
  [enemy slots](../../XSharp.Tests/X2TeleportPlayerTests.Actors.cs).
  The original and managed fields agree on all 828 player, 263
  weapon and 1,128 enemy bytes. The earlier discrepancies were
  observed with the same inputs and initial state. These selected
  fields omit explosion owners and the complete draw list.

The 137 managed checks and 11 CPU controls passed. To repeat the
charge and flight probes, run `python -B -m unittest
test_x2_charge_particle_work test_x2_first_arm_flight test_x2_arm_flight_work` in
`tools/parity` with the X2 image configured. The two private
entrance checks also require `XSHARP_TEST_MOVIES`. They establish
the selected state through the first shot. The natural return to
the interrupt comparison remains open.

## Returning to the second stored shot, 29 December

The first core retires before the other arm stock is consumed. On the
Neon route the air dash ends with fire and jump held together. The new
jump speed is 1,363 subpixels per update at admission 286. Releasing jump
while keeping fire held gives zero vertical speed. Neither case moves X
on that pass. At 287 the second pose loads without integration. Motion
resumes on the next admission. The [CPU branches](../../tools/parity/test_x2_arm_recovery.py)
cover both facings. The [managed dispatch tests](../../XSharp.Tests/X2ArmRecoveryTests.cs)
also check the unoccupied weapon pool, tap timers, dash carry and the
facing change without losing the other flag bits.

The [actor control](../../XSharp.Tests/X2TeleportPlayerTests.Actors.cs)
now follows the drop draw and the six debris owners. The body enters
destruction at 254. The no-drop result at 255 leaves seed $79B9, and
the next six fragments leave $2F44. Five of their slots retain a
quarter-pixel Y fraction from earlier dust. Clearing those fractions
changes the drawn fragments even with identical integer positions.
Before the explosion completed its own animation the marker appeared
to require slot 9. The original clears $02 at the marker of its last
pose on 277, so the $FA25 placement on 279 can claim slot 1. The
occupancy at 287 is $FF. The eight occupied slots are the palette
task, an Item Tracer marker and six pieces. The two camera triggers
have their own allocation. A [seven-case occupancy matrix](../../XSharp.Tests/X2ActorPlacementTests.cs)
checks the separate header scan, duplicate links and the full pool.

The [release comparison](../../XSharp.Tests/X2TeleportPlayerTests.First.cs)
from admission 240 through 287 now agrees on 1,728 player bytes, 464
weapon bytes, 2,128 enemy bytes, 2,928 fragment bytes and 305 bytes
for the explosion and tracer. The camera check agrees on 1,744 bytes
from admission 70. These are exact comparisons of the fields written
by the tests. They omit several auxiliary owners and the complete
command list. The later clock comparison still has a separate initial
phase. The 382 managed tests, five CPU arm controls and marker matrix
passed. Run `test_x2_arm_recovery` alongside `test_x2_moth_approach`
in the Python suite.

## Following the input stream through the second arm shot, 30 December

The [two entrance tests](../../XSharp.Tests/X2TeleportPlayerTests.cs)
start with the embedded BSNES state. Count the port displays and READY
updates to select the first controller sample. The screen that requests
the player is also the screen that dispatches him. The check expects
input index 188. It does not reposition the cursor on entry to the
weapon or camera comparisons.

* READY and the teleport now use the same graphics transfer queue as
  the main actor dispatch. The first player call has already run when
  the ordinary clock takes over. Only its late terrain pass remains.
* The weapon bar reads the energy of the selected bank through the
  switches back to the buster. The helmet uses group $18. The calls
  to $08:B97C from standing and the two dash entries can invalidate
  the fixed followers even when the final action is different.
* The active palette transfer follows its own animation. The camera
  retains the result of the trigger visit. The ordinary small-effect
  scan supplies the copied Y fractions that the explosion later reuses.

The old display calculation failed both absolute timing checks. Encode
the BSNES task observations at $CF49, $D25A and $812B as little-endian
signed 64-bit master clocks, in that order on each visit. Before the
first enemy handler, all 597 arrivals agree. The last qualifying
triples are as follows.

| Entrance | Player visit | $CF49 | $D25A | $812B |
| --- | ---: | ---: | ---: | ---: |
| Neons | 100 | 2331229216 | 2331236008 | 2331275712 |
| Burner | 99 | 2330864646 | 2330871438 | 2330915590 |

The [connected comparison](../../XSharp.Tests/X2AirborneSearchTests.Approach.cs)
continues the Neons room with the original body, shield, fragments,
trigger owners, item slots and seed. It checks the same 18 player
observations at 475–492 as the independent timing control. The player
waits twice. At the first blocked interrupt the return is $DD18 in
column $19. The next blocked interrupt returns at $817E. The initial
connected comparison was eight clocks late and fourteen clocks early.
The [burst and hop checks](#connecting-the-burst-and-hop-to-the-two-blocked-interrupts)
below now require the same 70 exact times as the isolated control.

The two entrance tests and their neighboring actor, terrain, charge,
HUD, palette and sprite tests passed (406 total). To repeat the join
include `FullyQualifiedName~X2TeleportPlayerTests` in the managed
filter below with the private movie directory and X2 image configured.

## Hanging bodies and the support scan, 30 December

Both entrance checks first disagreed on the hanging actor. Run its
three passes in order. The body owns the link, the small object draws
later and the next body pass can free the slot before that scan.

* $01:BDE2 takes 2,732 master clocks without drawing or ticking a pose.
  $01:BE4F searches the small slots in increasing order using $00:DA97.
  It takes 4,688 clocks for the first vacancy and 174 more per occupied
  slot. With all forty occupied the 9,566-clock path retries next time.
  Only the integer coordinates change when anchoring at body Y minus 20.
* The support follows the body's X while the timer is at least five.
  At four or below it uses the anchor. $01:BF1F retains the link for
  the remainder of the visit. $01:BF7E removes it before the next scan.
  Releasing it one pass too early gives a different occupancy mask.
* $08:CD5E distinguishes a stopped body from a moving body whose
  integer Y has not changed. The paths differ by 22 clocks. Probe
  before adding gravity. The approach lands at Y 943 on visit 166
  of the neon entrance, culls the draw at 196 and reaches $BE3B and
  $DB4B on visits 205 and 206. Scriver and Disk Boy use the same
  three-probe calculation for the reviewed floor types.

The [CPU cases](../../tools/parity/test_x2_reploid_entrance_work.py)
cover vacancies, exhaustion, retry and the ordered motion receipt.
The [managed controls](../../XSharp.Tests/X2AirborneSearchTests.Reploid.cs)
compare the same work and state. All 21 CPU and 412 managed checks in
the affected suites passed. Include `test_x2_reploid_entrance_work`,
`test_x2_bank01_reploid`, `test_x2_disk_boy_ascent` and
`test_x2_moth_approach` in the CPU selection below.

The continuous comparison above now covers 1,080 consecutive arrival
values, including overlapping supports. The final triples are

| Entrance | Player visit | $CF49 | $D25A | $812B |
| --- | ---: | ---: | ---: | ---: |
| Neons | 208 | 2369851018 | 2369857810 | 2369898522 |
| Burner | 152 | 2349752172 | 2349755640 | 2349791920 |

The first missing dispatch in the longer run is Disk Boy and his
shield on visit 209. The three arrivals are 7,566, 7,526 and 8,190
clocks early there. This result does not close the later two residuals
or establish whole-scene agreement.

## The shield and sound request during a stride, 30 December

The longer route admits Disk Boy, then runs the owner in the next
type 3 scan. At $05:8C53 the first empty two-byte header wins. The
initial call takes 4,038 master clocks plus 174 per occupied slot.
A full pool takes 4,240 and changes the body to deletion without a pose.
A newly allocated shield in a later slot takes 1,966 more on that pass.
An earlier slot waits for the next scan.

At a horizontal distance of at least 128, $05:8CBF starts the guard
and consumes the first of sixty ticks immediately. The first two
left-facing visits take 4,728 and 6,954 for the body, 2,916 and 7,242
for the shield. The active rectangles differ even though both images
use the owner's origin. Offscreen rejection changes the contact path
of the next visit. In the visible case the shield joins $E9. The
charge particle, body and small effects in $EA follow in that order.

After restoring both calls the three arrivals first disagreed by 386
clocks at visit 212. During a jump from the stride, $08:97DB reaches
$08:9827 immediately and posts sound command 8. A dash posts 10.
The next admission must see that request. The button controls exercise
both directions and three speeds. Only the request and the work it
causes are measured here.

The two entrances now match 1,173 consecutive values. Each check packs
the three original pre-instruction times as little-endian signed 64-bit
words in visit order, starting on display 189. The hash is compared
against the live calculation without reloading the intermediate states.

| Entrance | Last visit | $CF49 | $D25A | $812B |
| --- | ---: | ---: | ---: | ---: |
| Neons | 239 | 2380881314 | 2380884822 | 2380933204 |
| Burner | 152 | 2349752172 | 2349755640 | 2349791920 |

`X2AirborneSearchTests` checks queue eligibility, both facing directions,
both culling axes, 59 guard visits, and allocation on either side of the
owner. The short native checks and the longer entrance tests can be run
with the local X2 image and the existing private movie directory.

```sh
(cd tools/parity && python -B -m unittest test_x2_disk_boy_guard test_x2_spawn_dispatch test_x2_disk_boy_ascent test_x2_moth_approach)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2AirborneSearchTests|FullyQualifiedName~X2TeleportPlayerTests'
```

The sections below continue past the guard's wait through the charged
release and the later hop.

## Charged release and two lethal contacts, 30 December

The first new discrepancy was on visit 248. A single live but masked
weapon still costs 54 extra cycles on each of seven scans. At $08:D79A the receiver's previous visibility controls entry.
The projectile's own $30 mask controls participation independently of
sprite submission. On a hit, $08:E191 checks the geometry again, then
$08:DB40 chooses the recoil branch by horizontal speed. At zero speed
the raw X coordinates break the tie.

The $11 hanging actor tests its support first ($06:C2E0). The narrow
$06:B688 shot on visit 249 depletes the one-point support and bypasses
the other boxes. The support survives as an occupied slot until the
next visit. The wide $06:B68C shot on visit 254 depletes the eight-point
falling body ($06:C2FE). In both cases the weapon remains available.
A separate native control gives the receiver nine points. One point
remains and the shot changes to routine 8 instead of 6. This measurement covers
only the first charged buster projectile.

At this step the two entrance checks cover 1,218 arrivals. They keep both prior
digests and extend the Neons digest from the initial display through
visit 254. The final times at $CF49, $D25A and $812B are 2386265714,
2386281250 and 2386323718. The SHA-256 is
`030f9c1084433d3816ee7a945ac4832deb1b368d5de26eb7c5be6e4ca4d5e37f`.
The first additional enemy work is the death routine on visit 255.
The following check includes that routine and its later allocations.

```sh
(cd tools/parity && python -B -m unittest test_x2_charged_reploid_clock test_x2_airborne_search test_x2_bank01_reploid test_x2_disk_boy_guard)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2ChargedReploidContactTests|FullyQualifiedName~X2AirborneSearchTests|FullyQualifiedName~X2TeleportPlayerTests'
```

## Connecting the burst and hop to the two blocked interrupts

On the Neons route the charged hit selects destruction at 254. The
body's call at 255 takes a row-zero draw, queues sound $23 and reserves
a flash. The seed then equals $79B9. The positioned sound uses the signed
difference between source and player. The negative clamp and the first
nonnegative position have different costs. The following call attempts
six separate fragment reservations in descending subtype order. Each
search restarts at $1818. Even a full pool runs all six attempts.
Initialization consumes the random velocity draws but submits no fragment.
The flash advances *before* checking the marker. The last two images
match, but only the first is submitted.

At 269 the guard's timer expires. Its intact shield stays allocated
without a draw. $05:8C83 dispatches the distance decision and the new
state in the same call. At a separation of 71, band two, $EE5C advances
to $CB27. The low nibble selects a hop. $05:8DFA sets upward speed $0507
and does not move the body. On the next visit gravity produces $04C7.
The separate guard controls check all three decision bands, both facing
directions, an immediate choice and a wait that just expired.

The original also queues two commands during the air-dash transition,
7 then 10. A ready NMI consumes one entry at a time. Dropping the
second request loses 386 CPU clocks before refresh stalls on admission
275. The air-dash spark then contributes its own allocation, visits,
submission order and release. The continuous comparison now uses the
same effect service as the earlier dash. Audio output stays muted.

| Last admission | $CF49 | $D25A | $812B |
| --- | ---: | ---: | ---: |
| 268 | 2391231214 | 2391234716 | 2391283176 |
| 287 | 2398013218 | 2398016592 | 2398056718 |

The two entrance digests now cover **1,317** pre-instruction arrivals
(287 Neons and 152 Burner triples). Neons through 287 hashes to
`2bba1eaa77e6cf3bd752fc5654b9babc195f14f38d3eb2a05e89e99e90076ca0`.
Both the isolated control and the same clock carried forward from entry
match all 70 subsequent arrivals across 14 admitted calls. The $CF49
times are 2401077990 and 2403517222 on the two interrupted passes.
The first blocked NMI enters at 2401091800, with return $DD18 in column
$19. The second enters at 2403593372, returning at $817E. No correction
is applied between calls. The exact checks use the actor, graphics and
input models for this section. The shorter Burner route and the later
Neons scene still need continuous coverage. This is not a verified movie.

```sh
(cd tools/parity && python -B -m unittest test_x2_reploid_burst_clock test_x2_bank01_reploid test_x2_disk_boy_guard test_x2_disk_boy_ascent)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2AirborneSearchTests|FullyQualifiedName~X2TeleportPlayerTests|FullyQualifiedName~X2DiskBoyHopTests'
```

## The airborne Speed Burner and the previous damage gate

On the second Moth entrance, the Fire release at admission 153 still
finishes the ordinary rising jump. $08:B6E7 scans the weapon slots.
Each occupied slot before the first free one adds 174 master cycles.
The caller supplies that slot. The flame copies the owner's integer
coordinates and keeps its own position fractions. It arms the player
on the following visit. The initial projectile and the dash ask for
different sounds on 153 and 154.

$08:AD01 enters $5E. All 25 horizontal steps include the last one
where the timer underflows. The player changes to $56 at 178. The
flame now has +$30 = $0A and still owns its slot, but submits no
object. Its exit restores the palette and ordinary weapon page. On
179 the player selects the recovery pose, requests $08, and the
weapon handler releases the slot and clears both projectile counts.

The receiver at $0D18 can see two separate gates.

* $08:D761 reads the player's +$8A before it tests the player box.
  The visible path costs 414 master cycles with a nonzero gate and
  2,796 for the original miss. A hidden receiver already left at 264.
* $06:BA39 describes the carried flame. A nonzero +$30 skips the
  intersection work, even on its final invisible visit. Otherwise
  the horizontal and vertical misses have distinct costs. A genuine
  overlap stays outside this dry, unobstructed path.

The test keeps the pre-release checks at 152. The 27 new calls add
108 timestamps at $CE75, $CEA8, $CF26 and $CF2F, as well as the 81
later timestamps at $CF49, $D25A and $812B. The two entrance checks
now cover 1,398 later timestamps in total (287 Neons and 179 Burner
triples). Each timestamp is the master's pre-instruction tick as
a little-endian 64-bit integer. The real input words drive the clock.
The comparison includes an independent 25-byte record per call
for player position, mode, animation, contacts, dash timer, charge,
stock and flame activity. Camera, active enemies and effect checks
also continue through 179.

| Local source or check | SHA-256 |
| --- | --- |
| Burner task observer, `tasks.csv` | `f532bc2e8f7cefc5ff39859ddce0dfff0cd4a948a3eacf05b0570fe568b3da19` |
| Burner pre-instruction observations, `burner.states.gz` | `85ece98f02e6ae673cd8c278d2fdae396e9cccfc45b1c666ac0fc1da9aaa820f` |
| Burner 1–179, three arrivals per call | `c442a5f0178cbb758ef5ff66d32f903e47d9c0f43b1d27af1542c1c1a06b55a2` |
| Burner 153–179, four earlier arrivals per call | `1ebd04e5ca8d69479e4d4e4e1ce339652f432e070c6796c1310fbc89807b5238` |
| Burner 153–179, 675 bytes at $CF26 | `90599a01dcc5a5312b229982dce4c4de74d33fa7fd5e3004b5de28b026447c5b` |

Independent ROM probes run the release in both directions at both
stored charge levels, step each carrier through removal and check
all nine allocation positions. The launch selector, movement and
transfer checks still require the local X2 USA image. The entrance
test also requires the two private movies. Later Burner visits,
unmodeled contacts and whole-scene comparisons remain open.

```sh
(cd tools/parity && python -B -m unittest test_x2_airborne_burner_work test_x2_arm_flight_work test_x2_charged_reploid_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2AirborneBurnerTests|FullyQualifiedName~X2TeleportPlayerTests'
```

## Retiring the first two fragments after the blocked passes

The continuous Neons test now finishes displays 492–496 (admissions
302–306). The previous test stopped on 492 after the player call.
Continuing the six ordinary debris updates failed on 493. Two slots
return from $01:F10C with carry set. Both fragments have integer Y 976
before motion, against a newly tracked camera Y of 684. The X coordinates
685 and 754 still lie inside the horizontal window.

For an unlinked $2B, $01:F10A increments the counter before $00:D813
checks the old position. X outside −64 through 319 exits first. Otherwise
the Y limits are −64 through 287. $00:DB5C clears words +$00, +$02 and
+$0E. Velocity, fractions and animation remain in place. The horizontal
exit takes 966 clocks and the vertical one takes 1,114, including the
104 already charged by the small-object scanner. The counter advanced
from 46 to 47 in $1898 and $18B8. Both handlers ran once on 493, with
neither called again during this interval. The other four kept moving.

The player test now carries the live small-slot mask through this scan.
It keeps the original 70 clock checks and the 475–492 player comparison.
It also checks eight pre-instruction observations per added call at
$CE75, $CEA8, $CF26, $CF2F, $CF49, $DC50, $D25A and $812B. A separate
digest covers the action, 16.8 position, velocities, animation, facing,
buster fields, both camera pairs, random seed, logic counter and the
40-bit occupancy mask (50 bytes per call, including zero extension).
The task-clock test recomputes both digests from the original files
independently. The engine receives neither recorded times nor memory
at this boundary.

| Private Neons observation | SHA-256 |
| --- | --- |
| `tasks.csv` | `88d06d1f7af43db452e826c5fab7d43e8f8416c8c5de97baab61bb5b17d90851` |
| `scene-memory.bin` | `7c11c018afe607df15fea33a159329247e50087ddaad32d956e8bc913aa37d80` |
| `neons.states.gz` | `9bc65beb3a278d53cbd6af6a00b94a7f30195e9048076370e19b21d0dfa7fa6f` |

Use the same X2 task root and inputs as above. The two boundary tests
also check signed offsets that wrap through zero.

```sh
(cd tools/parity && python -B -m unittest test_x2_reploid_burst_clock test_x2_stage_task_clock test_x2_moth_approach)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2AirborneSearchTests|FullyQualifiedName~X2TeleportPlayerTests'
```

## The hop ends during the second airborne shot

The same controller run now reaches display 498 (admission 308).
On 497 the first terrain probe at $08:CD5E reports contact. Disk Boy
moves down first, keeps the fractional Y, snaps to Y 893 and enters
action 6 step 6. $05:8E35 requests sound 9 before $8E3B installs pose 2.
The shield stays attached and hidden. Its slot continues to cost 798
clocks. The following call decrements the pose timer with no further
movement, floor test or sound. The X2 sound queue stays live with host
output muted.

The body uses the same signed panning work at $00:851E as the released
Reploid. The native and managed tests check 16 visits for each of nine
cases, including both headings, a hidden previous body, a new offscreen
submission and the four panning thresholds. The first frame change costs
574 extra clocks. The tests stop before the guard chooses another action.

The seven calls on 492–498 now check 56 absolute callback times and
350 state bytes. The earlier interrupted pair and the 475–492 player
checks still run. The last arm image is selected on 498. Extending the
test to the release of that image is a separate step.

```sh
(cd tools/parity && python -B -m unittest test_x2_disk_boy_ascent test_x2_reploid_burst_clock test_x2_stage_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2AirborneSearchTests|FullyQualifiedName~X2DiskBoyHopTests|FullyQualifiedName~X2TeleportPlayerTests'
```

## Falling while the second arm shot is still active

The last arm image at `$A3DA` sets a negative flag on display 498.
The test originally failed on the next dispatch, before the first
ordinary fall step. At `$08:B010` the player has already handled
steering and jump release. `$B016` sets bit 2 at +$87. The exit
clears bit 0 of +$7E, then `$BA25` selects state 08/00. Neither
coordinate advances on this call. The arm image, charge mode and
counts for the moving shot parts survive the handoff.

On display 500, `$98BA` consumes bit 2 and keeps both velocities
before integration. The player reaches 08/02 and loads `$A530`
with three transfers. Ordinary falling resumes with no new shot
request. The native and managed controls cover both headings,
six controller and speed combinations, and one or three live parts
over three consecutive calls. Reloading the player while the shot
is in flight also preserves the counters.

The controller run through display 508 (admission 318) compares
136 absolute execution times from 492 through 508. The small actor
mask changes from FF to CF on 493, to 8F on 500 and to 8B on 508.

### Air dash with the second shot still in flight

The [button control](../../tools/parity/test_x2_arm_recovery.py) starts
in free fall. The path at `$08:BB8D` follows the ordinary tap timer.
It checks saved contact bit 7 before using the forward probes. When
the way is clear `$BBCB` sets bit 6 of +$7E. This is independent of
bit 0, which stopped selecting the arm action on release. The
directional double tap at `$BB24` leaves bit 6 alone. On a continuing
button dash `$C2ED` checks the held button for another 68 clocks.

The manual launch retains the low byte of vertical velocity, sets
the high byte to FF and moves horizontally by $375. It posts sound
$0A and refreshes armor. In the Neons recording the first four
scripts are `$A614`, `$A617`, `$A61A` and `$A61D`. The last one
reserves the first available small slot for a spark. This slot
previously belonged to retired debris. The [continuous test](../../XSharp.Tests/X2AirborneSearchTests.Approach.cs)
tracks the two occupants separately, including the retained fraction.

The [core control](../../tools/parity/test_x2_arm_flight_work.py)
follows the projectile with a separate test camera. At `$2A:C287`
the new speed drives motion before the stored value is limited.
The left path takes its clamp branch on equality with -$800. The
right path only clamps above +$800. In both directions the step
after reaching the limit therefore moves $840 while retaining $800
in magnitude. The control checks equality and both neighboring
values, then follows three successive visits in both directions.

The extended 492–512 interval now checks 168 absolute execution
times and 1,134 selected state bytes. It includes all four new
visits through admission 322. The state comparison now includes
+$7D, +$7E, +$52 and +$55 on every visit. The mask goes from $8B
back to $8F on 512.

```sh
(cd tools/parity && python -B -m unittest test_x2_airborne_buster_work test_x2_stage_task_clock test_x2_arm_recovery test_x2_arm_flight_work)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2AirborneBusterWorkTests|FullyQualifiedName~X2TeleportPlayerTests|FullyQualifiedName~X2ArmRecoveryTests|FullyQualifiedName~X2AirborneBusterTaskTests'
```

### Disk Boy raises the shield during the landing exit

The [CPU cases](../../tools/parity/test_x2_disk_boy_ascent.py)
continue the sixteen recovery visits past the last tick of `$2F:F301`.
At `$05:8E4C` the owner selects action 2. The loop at `$8C83` reaches
`$8D4F`, installs animation 8 and reaches `$8D65` on that same visit.
The timer is already 59 on return. The next visit leaves 58. Neither
visit draws another random number or repeats the landing sound.
The transition takes 2,698 master clocks more than the steady guard
with the same receiver and camera. The two script operations account
for 806 and 1,178 clocks and the additional branches account for 714.

The shield retains its own two fractional bytes when following the
owner. During the hop the draw bit clears, while bit 0 of +$0E survives.
The [paired cases](../../XSharp.Tests/X2AirborneSearchTests.Guard.cs)
start with that bit clear or set. With X 30 pixels to the right and
the owner facing left, the first visible shield costs 2,916 or 7,296
clocks respectively. Both then cost 7,296. Moving the lower draw
boundary by one pixel checks that the bit clears after a rejected
submission. In Neons the prior submission survives the hop. The
shield therefore tests all three airborne shots on its first return,
and joins queue $E9 before the body in $EA.

### End of landing, shot retirement and magnetic field

The linked [entrance](../../XSharp.Tests/X2AirborneSearchTests.Approach.cs)
now reaches display 529. Across displays 492–529 the two independent
checks cover 304 absolute dispatch times and 2,052 selected state
bytes. The player, shot pools, enemies and small actors advance from
the entrance without resetting the clock or supplying phase hints.

* The surviving Hanged Reploid sees the landing marker at 515.
  $01:BFAE selects step 6. On the next visit $01:BFCA compares
  the integer player and body X positions, turns on equality or
  above, and sets the horizontal speed to ±384 and the upward speed
  to 512 subpixels. The actor stays at the same position during
  preparation. The [CPU comparison](../../tools/parity/test_x2_reploid_entrance_work.py)
  includes 68 visits spanning both headings and equality.
* The first satellite misses the display queue at 517. $00:D859
  takes 294 clocks for an X miss and 458 for a Y miss versus 842
  for a submission. The following handler changes routine. $2A:C402
  posts the trail terminator on a separate visit, then advances
  the cursor while the satellite holds its slot. The core retires
  at 521. The remaining satellite takes the horizontal speed without
  advancing on that visit. [Four independent exits](../../tools/parity/test_x2_arm_flight_work.py)
  compare every handler, live slot and draw queue through the last
  release, including saves during the drain.
* The search posts small object $1B at 517 in the free slot $1878.
  On its first visit the header scan counts four other occupied
  slots. At 519 X is above the allowed interval. $29:D25A tests
  player coordinates, $29:D2DA requests the neutral palette and
  $00:DB4B retires the field. The [range controls](../../tools/parity/test_x2_magnetic_field_work.py)
  cover the four stage rows and duplicate ownership. The scheduling
  model handles the request only. Palette contents, in-range
  emission and gravity changes remain outside this check.

### Last dash step and second support

The last dash step moves X before decrementing the timer. The
underflow at `$08:9D70` takes the branch to `$9D6D` and skips both
the spark request and the animation tick. The body still has the
compact descriptor. On the next dispatch `$08:9DD2` restores the
standing descriptor, zeroes both signed velocities and keeps
the unsigned air speed. Steering takes the fall exit immediately.
With no direction held, the eight-visit timer runs through zero.
The [cartridge controls](../../tools/parity/test_x2_neons_dash.py)
and [recovery tests](../../XSharp.Tests/X2ArmRecoveryTests.cs)
use both headings and hold both second-shot slots. They check the
timer, velocity, pose, movement and dispatch cost through the next
fall visits. See the [independent trace](cloud-reviews/p01-neons-air-dash.md).

In the continuous entrance the spark vacates `$1858` at 525. The
placement scan reserves enemy slot 1 for a second hanging Reploid at
527. Its actor initializes at 528 and requests the first free small
slot at 529. The left edge of the first field is inclusive. The
`$01:C2F6` comparison costs an extra 166 clocks inside the field
even with the neutral strength. At or beyond the right edge it costs
56 extra clocks. The first support call at X = 928 therefore costs
5,202 clocks with two busy slots. The [boundary tests](../../XSharp.Tests/X2AirborneSearchTests.Reploid.cs)
compare all four regions, both sides of each endpoint and the three
gravity values with their bank 06 tables. They do not establish
which weather changes occur later in this scene.

### Hidden satellite, support release and jump cue

The continuous Neons check reaches display **531**. For displays
492–531 it checks 320 dispatch timestamps and 2,160 selected bytes.
It retains the [529 and 530 checks](cloud-reviews/p01-neons-exit.md)
and adds the [531 check](cloud-reviews/p01-neons-release.md). A CPU
replay with the approved X2 USA image and the Neons movie reproduced
the published cumulative digests through 574. This extends the managed
comparison by two displays. It does not establish later managed timing.

Before the change, six contact cases rejected a live satellite and the
connected check requested a second support despite the slot still
being occupied. After the impact fix, both the jump test and the
connected check reached the unsupported step 8 marker at 531.
The [managed cases](../../XSharp.Tests/X2AirborneSearchTests.Satellite.cs)
now check the following behavior.

* Slot $0D58 retains the old half-pixel in Y. At 530 the body moves
  from X928 to X929 before testing the support. Both satellites have
  left the drawing queue. $1118 misses, then $1158 still hits at
  (934,814). The [CPU contact controls](cloud-reviews/p01-neons-invisible-satellite.md)
  cover both axes, exact depletion and overkill. The owner costs 18,278
  clocks. Its support remains in queue 3 after the body for 1,886 clocks.
* $2A:C399 resumes the projectile before checking the old draw flag.
  The [CPU cases](../../tools/parity/test_x2_neons_satellite_resume.py)
  measure 76 additional clocks with either flag. On 531 the weapon
  sweep takes 4,256. The owner removes $1858, regains eight HP and
  stays at the same position for 14,890 clocks. The [older survivor](cloud-reviews/p01-neons-reploid.md)
  posts cue 08 and enters the jump step for 3,932 clocks. Six controls
  straddle the signed cue-distance boundaries.
* Isolated weapon scans continue from this state with a stationary
  camera and player. They compare costs and both active counters
  through slot releases on 549 and 562. Overlap still requires the
  caller to report depletion to the weapon task before its next visit.

Run with audio output muted, `XSHARP_TEST_ROM_X2` and
`XSHARP_TEST_MOVIES` set to the authorized private inputs.

```sh
(cd tools/parity && python -B -m unittest test_x2_neons_impact test_x2_neons_exit test_x2_neons_release test_x2_neons_reploid test_x2_neons_satellite_resume)
XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2AirborneSearchTests|FullyQualifiedName~X2TeleportPlayerTests.BothEntrancesMatchEveryTeleportVisit&DisplayName~neons'
```

### Reploid side probes and ascent

At 532 the existing motion controller tested the upper side at Y911,
then the center at Y925 and the lower side at Y939. It skipped the
ceiling. The [CPU controls](../../tools/parity/test_x2_neons_hop.py)
record the actual $08:CB6F probe arguments. The leading side for
the first rightward hop is X650. Its opposite-direction control
uses X637. In either case $06:C2FE gives a half-height of 16 and
an inset of 4. The two axes use this order.

| Axis | Positions |
| --- | --- |
| Horizontal | Leading edge at Y925, Y913 and Y937 |
| Upward | Y909 at the corrected X, X−5 and X+5 |
| Downward | Bottom plus four at X, X−5 and X+5 |

The [managed tests](../../XSharp.Tests/X2AirborneSearchTests.Hop.cs)
check the first 13 movement calls in either direction and six cases
with one solid cell. A wall or ceiling stops horizontal velocity and
keeps the moving Y velocity. The snap preserves both fractional
bytes. X keeps his original terrain dimensions. The actor skips
the extra player write at $08:CF9F.

The connected Neons check reached the unimplemented jump at 532
after the 531 hashes passed. It now checks 352 dispatch timestamps
and 2,376 selected bytes for displays 492–535. The CPU comparison
derives the 535 prefix from the same approved Neons recording
and checks the cumulative digests published through 574 in the
[release study](cloud-reviews/p01-neons-release.md). The managed
comparison continues weapon scans in isolation from 536 through
562. It does not advance the entire scene during those scans.

```sh
(cd tools/parity && python3.14 -B -m unittest test_x2_neons_hop)
```

### The second arm shot stays active at the wall

The [wall study](cloud-reviews/p01-neons-wall.md) separates early
movement from the late terrain snap. In the connected test, the first
side bit returned on 535 made the next call reject a live second shot
as an ordinary dash shot. Loading the adjacent modes also lost the two
part counts. The [dispatch planner](../../XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs)
and [weapon task](../../XSharp.Gameplay.X2/X2AirborneBusterTask.cs)
now accept matching active counters after the slide and kick transitions.
With a jump edge from free fall, the retained side bit still requires
the head and wall probes. Twelve isolated CPU controls vary the
jump edge, previous slide, side contact and number of parts.

The connected replay additionally found three differences in the test's
room state. The camera lock at $02:EF4D writes both Y limits after
tracking. Entry into the slide clears +$2F at $08:BA5B, changing the
floor probe cost by 18 master clocks. A direct kick from free fall keeps
the previous value. The slide and kick post commands $12 and $08
through $00:8549. Both commands cost time on the next NMI with playback
disabled.

[The managed check](../../XSharp.Tests/X2AirborneSearchTests.Wall.cs)
now reaches the Reploid landing on 544 with the flash in slot 2
allocated on 540. It compares 424 timestamps and 2,862 selected bytes
for 492–544 with the CPU. The remaining weapon scans to 562 are
isolated. These checks do not compare rendered pixels or audio samples.

### From the first landing to the last satellite

The connected test next rejected the stationary Reploid on 545.
$01:C043 holds the landed pose until its marker, then decrements a
nonzero wait. Without a wait it selects another jump using the saved
heading, or a turn if the last hop has ended. The new CPU controls
check both headings, three hop indices and waits of 0, 1 and 120.
The actor keeps the landing velocity while waiting.

The second Reploid exposed a separate error. The [fall planner](../../XSharp.Gameplay.X2/X2ReploidWork.Entrance.cs)
previously refused a downward speed above 1,472 subpixels per step.
The [CPU probes](../../tools/parity/test_x2_neons_hop.py) confirm
the floor test precedes integration even at 4,096. At 556 the body
falls from Y923.5 to Y929.75, reaching 1,600. The next probe snaps
the body to Y927.75 and clears the speed. These checks cover the
hidden body after its draw bit clears on 554.

The same entrance now checks the new camera gate $FA20 on the way
up, a direct kick from free fall on 561 and retirement of the last
satellite on 562. The connected comparison covers 568 timestamps
and 3,834 selected bytes for 492–562, including each weapon scan
and the flash allocation. The [release study](cloud-reviews/p01-neons-release.md)
provides cumulative controls at 549, 554–557 and 562.

### Charge after the second shot

The next rejected dispatch was 563. Both projectile counts (+$35 and
+$7D) had reached zero on 562, leaving the arm flags and the held
charge intact. The [player checks](../../XSharp.Tests/X2AirborneSearchTests.Wall.cs)
and [CPU controls](../../tools/parity/test_x2_neons_hop.py) follow the
counter from 9 to 10 and exercise the threshold and palette reloads.
The early update takes 1,080 clocks. Reaching 20 takes 2,346 clocks
and sets bit 0 of +$A5. At 573 the reused effect pool assigns $0B48
and command 2 reaches $00:8549. The next pass keeps the effect alive.
These checks measure command scheduling with sound muted.

Disk Boy and its guard both stop submitting sprites on 569. Their
next contact checks use the previous draw flags. The live random
stream and floor marker select the [second jump](cloud-reviews/p01-neons-second-hop.md)
on 572. Movement starts on 573. Both landed Reploids leave the
vertical active area on that pass as their camera-relative Y plus
64 goes from 351 to 355. Each takes 742 clocks to return its
placement link on 574.

The connected comparison now covers 664 timestamps and 4,482
selected bytes from 492 through 574. It uses the [wall](cloud-reviews/p01-neons-wall.md)
and [release](cloud-reviews/p01-neons-release.md) reference digests.
The player and object checks do not measure rendered pixels or PCM.

### Disk Boy and shield departure

The [third kick](cloud-reviews/p01-neons-wall.md) and the first
descending floor probe of the [second hop](cloud-reviews/p01-neons-second-hop.md)
agreed with the connected dispatch through 595. The test expected
only the lower camera lock. The stage table at $02:EF43 also has
a gate at X in [800,832) and Y in [640,704). On 596 it writes 768
to the pending maximum X after tracking. Honoring that request
in the test brought the connected comparison through 605.

The next call tried to move Disk Boy past the active window.
The [body and shield planner](../../XSharp.Gameplay.X2/X2DiskBoyHopWork.cs)
now exposes the two calls separately. On 605 Disk Boy starts
287 pixels below the camera and can still move. On 606 the old
origin starts 293 pixels below the new camera. The actor switches
to mode 04 without integrating another step and the hidden shield
follows. Those visits cost 788 and 676 clocks. On 607 the linked
body clears its placement and the shield releases its own slot
for 666 and 414 clocks. An unlinked body takes 518 clocks instead.

[Adjacent CPU controls](../../tools/parity/test_x2_neons_hop.py)
check both axes, the shorter draw window, and both placement cases.
The same movie replay now agrees with the connected comparison
on 928 timestamps and 6,264 selected bytes from 492 through 607.

### Extra life, ramp and heart placement

The next unsupported visit was 613, after the last horizontal
miss at 612. The [extra life](cloud-reviews/p01-neons-life.md)
now takes the spare count from the initial state. At 613 X earns
the third life and the item posts command $1A. The selected sprite
remains in the queue and the animation waits. The next pass clears
the header only. The two calls cost 12,360 and 792 clocks.

The [contact controls](../../XSharp.Tests/X2AirborneSearchTests.Life.cs)
check masked HP, the cap at nine and both player descriptors.
The item offset is (+1,−2) from its current integer origin.
With the item resting at (848,687) both descriptors accept
player X from 837 through 861. The standing Y interval is
663–709. The shorter dash box accepts 663–697. The falling
path uses a different jump to the same award routine.

The clock then rejected landing on material 02 at 617. Both
classifications on 617–620 now use the actual material. The
[84 speed controls](cloud-reviews/p01-neons-climb.md) cover the
previous velocity, stationary facing and requested direction.
The landing clears the floor reach and posts command 9. The dash
posts $0A on 621.

At 623 selector $0B reuses the vacant item slot. Its integer
origin, mask and link replace the old ones. It inherits Y fraction
$DC, vertical speed −110 and floor bit 2. The connected comparison
now covers 1,056 timestamps and 7,128 selected bytes through
placement. This does not include the first heart handler on 624.

### Heart descent, dash effects and the second jump

The first missing handler was the heart at 624. It reads resource
$36 and the current stage priority, producing tile page $70 and
attributes $28 in this run. The item keeps the old floor bit until
the fourth visit, when $01:E3F6 consumes it before integrating the
new velocity. The [five slot controls](../../XSharp.Tests/X2AirborneSearchTests.Heart.cs)
compare twelve consecutive handler times per case. Removing the
floor bit delays support by four visits with fraction $DC and by
five with fraction zero. The raw final Y varies from 153,418 to
153,530.

At 624 dust follows the item in $E9. The spark initializes on
that call and first enters $EA after the charge particle at 625.
Both submissions follow the small pool order.
Omitting command 8 from $08:983B on the jump
at 645 made the next entry 386 clocks early with identical selected
state. The [CPU check](../../tools/parity/test_x2_neons_hop.py)
observes that call, the slide and the wall kick without playback.

The connected input run now matches all 1,552 timestamps and 10,476
selected bytes from 492 through 685. The heart still misses X by
four pixels on that final visit. Isolated calls at $00:F603 confirm
that the next contact keeps the sprite, sets the ownership bit and
closes seven gates before the camera check. At full capacity the
mask changes and removal follows without a pause. These contact
controls do not establish the full interrupted dispatch.

### Heart grant and return to the fall

The connected run first rejected the ordinary actor pass on 686.
The $1518 item changes $1F28 inside its handler. The next slot
uses the other loop at $CFB0 or $CFDE, adding 54 clocks on both
transitions. The positive hidden marker at $1838 and four triggers
wait. The negative palette and effect entries at $1818 and $0B48
continue. The [worker study](cloud-reviews/p01-moth-workers.md)
and [item study](cloud-reviews/p01-neons-life.md) describe the
pools and original contact.

There are seven observed sites per display on 686–774. The
[CPU comparison](../../tools/parity/test_x2_neons_hop.py) omits the
skipped $CF26 call from the digest. X moves before the pickup on
686, then stays put for the 89 early dispatches from 687 through
775. The entry takes 458 clocks while held, down from 596. Charge
stays at 133 while the palette and directional timers run.

The eightieth wait call selects step 4 on 766. The following eight
visits toggle bit 2 in seven CPU-owned HUD flags before redraw.
The grants at 770 and 774 each post command $15 and bring both HP
and capacity to 27 and 28 respectively. On 775 $01:E541 restores
the flags to $34. Camera and terrain resume immediately. Clearing
$1F4F on that visit made the HUD timing differ by 190 clocks because
$00:9F3E still sees 6 after the seven gates at $1F25–2B reopen.
$1F4F returns to zero on 776.

On 776 $08:BEEE bypasses weapon selection (−284) and $08:9613
restores the saved fall (+588). All twelve CPU controls reproduce
the 304-clock excess over a direct fall and identical 192-byte
player records. They vary facing, horizontal input and palette
timer. Raw Y changes from 151,372 to 152,012 at $CEA8 and then
to 151,500 after the two-pixel late correction.

The [managed controls](../../XSharp.Tests/X2AirborneSearchTests.Grant.cs)
and [recording](cloud-reviews/p01-moth-full.md) now cover the
connected comparison from 492 through 776 with 2,191 matching
timestamps and 15,390 matching selected bytes. The landing during
a continued charge on 777 is the next rejected dispatch.

### Holding the arm charge through the last input

The first unsupported dispatch on 777 had a floor contact, no
direction and an inactive shot timer ($50 = $FF). $08:99AA decrements
the landing delay on entry. A direction can shorten the pose for
three visits. On the fourth visit $99AE clears the grace timer before
checking direction. $B957 sees a negative timer on standing entry and
advances the new image immediately. The charge reaches 140 on 782
and 200 on 842. The first threshold stores both shots and selects
the new blink. The second upgrades both shots without restarting it.

On 811 a dash press and a left edge arrive together while X faces
right. $BB4B saves two CMP/BEQ pairs (64 clocks) relative to a walk.
$C2FC tests the opposite direction before checking the dash button.
X emits dust and enters recovery without moving. $9DCA selects the
walk on 812 and movement starts on 813. The late sweep loses the
floor on 819. On 820 $97FA tests support before the D-pad. A fall
is selected without moving or advancing the walk image. On a
supported stop the player instead sets a ten-visit grace period.
The [CPU controls](../../tools/parity/test_x2_neons_hop.py) and
[managed calls](../../XSharp.Tests/X2AirborneSearchTests.Tail.cs)
vary facing, edge, prior mode, support and landing countdown.

The first event scan mismatch came at 840. A vertical sweep at
camera (768,516) rediscovered the marker at (816,768). Losing the
entrance link $FA25 at the handoff had allowed the camera to claim
a second slot, adding 2,104 elapsed clocks at the HUD boundary.
The entrance now passes that live owner along with its slot mask.
It remains occupied through the last display.

### Neons coverage and independent replay

A muted, isolated BizHawk 2.11 task observation for the entire
917-input BK2 reproduced both previous SHA-256 values for the
918 low WRAM samples and 22,813 callbacks. The observer reported
one Waterbox hash warning and two X11 BadMatch warnings. Both
the source audit and the second offline verification passed.
The trace has 892 scheduler admissions and 727 player calls.

| Displays | Connected managed coverage |
| --- | --- |
| 1–23 | Resume the outstanding transfer from the saved state. The post remains blocked for 23 interrupts. The first admission is on interrupt 24. |
| 24–189 | The ready check compares 994 timed events including the first player dispatch and return. |
| 189–475 | 287 triples at $CF49, $D25A and $812B, from teleport to the weapon handoff. |
| 476–491 | 70 timestamps over 14 admitted calls. Display 484 finishes the interrupted event scan and 491 the interrupted slot return. Neither takes another player input. |
| 492–917 | 3,319 timestamps and 23,004 selected state bytes, checked against both CPU execution and the new observation. |

The managed run starts with the BK2 core state, including its
receiver pulse, low memory, equipment, seed and inventory.
It uses the recorded input stream, X2 USA tables, the packaged
stage 01 foreground, the entrance camera bounds, controller map
and the actor models for this route. It carries the clock through
the handoffs. The optional private observations supply checks.
The last 54-byte selection per display covers motion, animation,
arm state, cameras, RNG, logic counter and the small-pool mask.
The comparison does not cover every WRAM byte, the unrestricted
game host, rendered pixels or audio output.

Set `XSHARP_TEST_X2_TASKS` to the parent of the Neons capture
directory for `test_x2_neons_hop`, `test_x2_stage_task_clock`
and the Neons case of `X2ReadyAdmissionTests`. The connected
entry runs in `X2TeleportPlayerTests` with the ROM and BK2 alone
when the packaged stage is installed.

### Neons sprite order and the dash spark

The first attribute difference was dust in slot $1838 on display 262.
The managed estimate retained the flip ($40) and dropped the OBJ
priority and palette ($64 on the CPU). Correct timing alone left
1,485 of 4,597 submissions with the wrong $11 byte. The breakdown
was 397 effects, 189 pickups, 297 Disk Boy and shield entries, and
602 Reploid, support and fragment entries.

The [owner lookup](../../XSharp.Gameplay.X2/X2ActorGraphics.cs)
uses the resource pair at $06:A34D and the resident page tables
read by $00:DA22. The first completed load set gives Disk Boy
sheet $7D, tile base $70 and attributes $2F. The Reploid has
sheet $0D, base zero and attributes $2B. Children use their
owner's page. Independent CPU calls and a changed palette
control check this distinction. Dust, sparks and pickups already
held the full $11 byte before their list submissions.

For 14 submissions on displays 625–638, the spark in $1878 also
kept Y=670 instead of 668. $08:C232 reserves a slot. $01:EB25
copies both integer coordinates after the late terrain pass and
preserves the slot fractions. The normal ground and air variants
hold that origin even if X moves or turns. Subtype zero alone
follows X again at $01:EB40 in the CPU control.

[CPU execution and a separate BizHawk observation](../../tools/parity/test_x2_neons_hop.py)
agree at all 727 visits to $D36D during gameplay, including the
submission delayed from display 483 to 484. Each sample starts with
seven byte counts for $E8, $E9, $EA, the fixed entries, $EB, $EC
and $ED. Each entry carries a 16-bit owner address, sheet, image,
$11 and a 16-bit Y in little-endian order. The native comparison
keeps the raw image byte. The [connected test](../../XSharp.Tests/X2AirborneSearchTests.Lists.cs)
uses the seven-bit image index read by the CX4 work model.

| Display range | Calls | Ordered entries |
| --- | ---: | ---: |
| 189–257 | 69 | 255 |
| 258–427 | 170 | 1,257 |
| 428–475 | 48 | 449 |
| 476–491 | 14 | 156 |
| 492–917 | 426 | 2,480 |

The slot address distinguishes eight pairs with identical sheet,
image index, attributes and Y in one list. On 266 the two dust
entries are $1838 then $1878. On 521 the $EC list starts with
$1158 and ends with $0BE8 despite their matching fields. A sort by
address or by OBJ priority would discard the source order.
The fixed entries on this route are legs, arms and X, in that order.
All five managed comparisons pass. The display check below follows
these command inputs through projection and final composition.

### Burner recovery and shoulder selection

The original [recovery study](cloud-reviews/p01-burner-recovery.md)
isolated the end of the aura. Replaying the connected entrance before
this change lost 68 master clocks at $CEA8 on display 368 and rejected
the left shoulder on 377. Clearing all arm state at retirement had
discarded the selected weapon, the manual dash marker and the old
charge count. The retiring slot clears +$35 and +$7D. $08:BBD1
continues to read the upgrade flag. The idle cost is 968 with the
upgrade, 900 for an ordinary buster without it, and 758 for an
unupgraded special weapon. The tests vary both flags across all eleven
weapon offsets and retain the separate fire gate for $04, $06 and $0C.

The selector at $08:BECC uses the owned weapons and current choice
before movement. $08:BD4A submits command 3 for the changes to $0C
on 377 and $02 on 395. Omitting it lost 426 clocks at the next
admission. The two-shoulder return to zero on 379 skips that call.
The manual air dash issues command 10 at $08:9D12 on 394. The jump
edge on 398 survives in the mapped pad while $08:9D51 tests fire.
These are command timings. Output remained muted.

The [connected entrance](../../XSharp.Tests/X2TeleportPlayerTests.Burner.cs)
uses the same initial state, stage package, inventory and controller
stream as the earlier release test. Displays 368–400 add 264 exact
arrival times at $CE75, $CEA8, $CF26, $CF2F, $CF49, $DC50, $D25A
and $812B. The 1,815 selected bytes include the 54-byte Neons
selection plus the weapon at +$33. Ordered submissions
at $D36D now cover 212 player visits and 1,228 entries, with the
same owner, image, attribute, Y and list checks as Neons.

[Original CPU and isolated BizHawk BSNES observations](../../tools/parity/test_x2_burner_selection.py)
agree through 797 on 4,783 timestamps, 33,495 selected bytes and 3,535
entries over 609 visits. The independent check also keeps the raw
image byte, X and tile page. It does not extend the managed result.

### Crystal Hunter after the Burner recovery

The connected control still starts from the embedded state. Before
this change, the fire edge on 401 reached the stored second-arm path,
which rejected the selected weapon. The [player dispatcher](../../XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Crystal.cs)
now spends the selected inventory word and keeps the phase of the
dash animation. In the [original player calls](cloud-reviews/p01-burner-player.md),
both successful requests cost 5,920 master clocks. The airborne shot
uses alignment $2C. The ground shot uses $28. The manual dash release
on 406 keeps both countdowns and the current coordinates.

The [weapon pass](../../XSharp.Gameplay.X2/X2CrystalHunterTask.cs)
uses the released slot. It runs before the body and the shield.
The [receiver study](cloud-reviews/p01-burner-guard.md) separates
the shield loss on 402 from the surviving body hit on 419.
On 403 the impact flash claims the first free small slot, advances
on initialization and enters priority zero. It retains slot $1838
through the Item Tracer allocation at $1858 and clears on 410.
The camera scan admits the two accompanying triggers as well.
The second shot starts with X fraction 64 and Y fraction 16,
both left by the first. The body clears palette bits $0E for
its hit submission. Later receivers see the inhibited shot.

The [contact controls](../../tools/parity/test_x2_burner_selection.py)
exercise both actor headings, both weapon headings and 512 pairs
of inclusive edges and fallback boundaries. A right-facing receiver
adds 40 clocks when the contact calculation uses the horizontal
edge. The surviving branch pays for the word-indexed request
at $08:DB0D. The probe also clocks all eight flash visits,
including removal, and seven allocation capacities.

On 401–419 the connected XSharp control, CPU replay and isolated
BizHawk observations agree on 152 more timestamps, 1,166 selected
bytes and 150 ordered submissions. The selected bytes add the energy
word, total weapon count, frozen count and each live shot's subpixel
position, velocity, countdown, animation address, image and contact
mask. Across 189–419 the logical lists cover 231 visits and 1,378
entries. This reaches the body request with the old weapon position.

### From capture to a jump off the crystal

The [capture pass](cloud-reviews/p01-burner-crystal.md) attaches
the shot to Disk Boy on 420. The previous control stopped there.
The shield marks itself for removal now and releases its slot on
421. The body restores its palette and reselects pose four each
visit, skipping both receiver scans. The stationary shot starts
probing the floor on 421. It keeps the fractional bytes and snaps
to Y890 over the first floor pixel at 912. The last formation
marker on 438 posts $43 and clears +35 while +AA stays set.

The [player](../../XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Crystal.cs)
preserves the shooting pose through the jump and returns to the
ordinary animation bank on 436 with its remaining duration. The
charge effect enters its own slot on 439 before Disk Boy in the
same list. The crystal tests X three times. The second call moves
his integer Y and the last tests that new position for wall contact.
On 440 the released jump enters the landing handler from +2C while
tile contact +2B is clear. The dash takes him outside the crystal
on 444 and its jump edge still works on 445.

Ten independent floor controls cover both directions and both
boundaries of a tile. Another 336 [CPU calls](../../tools/parity/test_x2_burner_selection.py)
and [managed controls](../../XSharp.Tests/X2AirborneSearchTests.Crystal.cs)
cover the upper surface in both player stances and both orientations
of each actor. They include exact horizontal equality, one pixel
beyond and the two-pixel limit on vertical correction.

For 420–452 the connected control agrees with the CPU and BizHawk on
264 timestamps, 2,512 selected bytes and 274 more ordered submissions.
From 439 the bytes include actor contact, both palette timers and
the selector. This brings the 189–452 lists to 264 visits and 1,652
entries.

### The magnetic field, wall kicks and the end of the capture

The prior connected run stopped on admission of small actor $1B
at 453. The [steady field](../../XSharp.Gameplay.X2/X2SteadyMagneticField.cs)
initializes on 454 and requests small palette $33 and stage graphics
$02/07 on 455. The latter runs in the enemy pool. It queues 512 bytes
at VRAM word $2800 from $2B:F300 or $2B:F500 and contributes no OBJ.
The isolated [CPU controls](../../tools/parity/test_x2_burner_selection.py)
vary both allocation masks, test the two horizontal margins and both
vertical edges, and follow $01:AD3C through release one visit after a
camera miss. The field still holds its pointer until its own exit.

X is inside the lifetime margin at X781 on 456. He is outside the
interval starting at 928 where gravity would fall from 64 to 32.
Four rejected columns precede the first fragment at 995. The second
fragment appears at 991 on 461. Each keeps the slot's previous Y
fraction and samples its own target speed. When X reaches Y789 on
482 the field releases its children. Both loose fragments continue
accelerating independently. The [slot tests](../../XSharp.Tests/X2AirborneSearchTests.Field.cs)
cover allocation before and after the owner, including the difference
in the first eligible visit. Alternating fields and heavy projectiles
are outside this connected interval.

The slide on 470 clears floor state. The next visit posts $12 and
the wall kick posts $08 on 475. The settled crystal leaves the visible
area on 505. [Its last visit](../../XSharp.Gameplay.X2/X2CrystalHunterTask.cs)
on 506 still runs the support check and advances the animation to
39 before releasing both slots and the enemy placement. The previous
control retired it with 40 ticks remaining. Eight isolated releases
vary player overlap and animation reload, including the backward loop
at $BA9D. Flight still retires before movement on a visibility miss.

The connected XSharp check matches the original CPU and the isolated
BizHawk capture on 608 more timestamps, 9,501 selected bytes and 634
ordered entries for 453–528. The new selection adds the enemy mask,
gravity, polarity, emission delay, retained crystal countdown, item
record fields and each fragment's slot, position, speed and target.
From 189 through 528 the ordered lists cover 340 visits and 2,286
entries.

### Held selection, the camera lock and a first-visit wall kick

On 529 the [held selector](../../XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Selection.cs)
returns to the buster before the kick. The old charge phase survives
the shoulder edge. Switching to weapon $14 at 540 with +$8E clear
posts cue 3, clears both blink bytes and skips the decrement at $BE18.
At 559 the new tier fills both stock markers. Changing to Speed
Burner at 580 preserves the live blink and skips the cue. The
[paired tests](../../XSharp.Tests/X2AirborneSearchTests.Selection.cs)
compare 90 airborne calls with and without stock, including the
previous, next and simultaneous shoulders, a held shoulder without
a fresh edge and both values of the dash marker.

The camera gate at 536 requests a right limit of 768. Omitting the
request made the next tracking call 344 clocks short, even though
the camera position still agreed. On 572 X reaches 897 while the
camera stops at 768. The hanging body at Y848 has just left its
retention window, so $01:C2AC frees the support before the small
pool scan. The CPU controls bracket both horizontal thresholds and
the bottom edge with and without a link. The field's retired slot
now contains the dash spark. The state check follows the new owner's
attributes there. The life pickup on 553 raised the count from two
to three, and the heart uses the same item slot from 563.

A jump on the first visit to $9BAF bypasses the slide delay. The
stored vertical velocity is then −512 through the kick preparation,
independent of the incoming velocity. The previous dispatch kept
−320 on 601–605 despite matching every timestamp and position.
The connected run through 606 matches 624 additional timestamps,
9,556 selected bytes and 503 ordered submissions against the original
CPU and the isolated BizHawk observation. That brings the ordered
lists to 418 visits and 2,789 submissions since 189.

### The carried Speed Burner across a Heart Tank

The [original CPU study](cloud-reviews/p01-burner-aura.md) separated
the weapon, camera and terrain calls. The connected test first failed
on 607 because release required a free jump in $06/02. X was already
in $10/04, still rising after the kick. The change reuses the first
free weapon slot, including its fractions, and advances the kick
before the carrier copies integer X and Y. On 608 the aura keeps
Y599 even though the short dash box moves the player to Y591 in
the later floor pass.

The heart disables terrain and tracking on 610–698. The weapon runs
before the pickup, so its held submissions instead span 611–699. The
held scan still reads visibility and queues the previous image.
The timer at +$52 stays at 21 while the direction timer expires. On
699 the grant reopens terrain and camera. On 700 the player restores
the saved substate at $08:962B, skipping the dash initializer and
decrementing +$52 to 20. Reinitializing would have left 23 there.

On 704–715, the camera moves the player's integer X back to 1016.
The fractional byte and the aura already copied at X1019–1021
survive the clamp. The opposite direction on 716 ends the dash with
five ticks left. The next jump at $08:9DC1 runs before the walk
branch. The retiring weapon clears +$35 and +$7D on this same call.
The [boundary tests](../../XSharp.Tests/X2AirborneSearchTests.Burner.cs)
also cover both headings, contacts on each side, interruption during
initialization, fresh fire and dash edges, idle recovery, held
visibility and the camera edges in both directions.

The same connected run through 717 matches 799 more arrival times,
15,528 selected bytes and 446 ordered submissions. The comparison
omits $CF26 only while the original $1F28 gate is set and requires
the same ordering of all remaining sites. This brings the ordered
lists to 529 visits and 3,235 submissions since 189.

### The first jump after the carried shot

At 718 the pad still holds fire without a fresh edge. The aura has
released both counters. The previous projection rejected that
combination when the charge phase read zero. $08:BC19 starts a new
charge with counter zero in place of the stale 187. On the same
visit, $08:9832 runs the horizontal jump call twice. The first
terrain query uses +$11 and the command sequence reads +$69. The
[isolated tests](../../tools/parity/test_x2_burner_selection.py)
also vary the two headings independently, with neutral, left and
right inputs. All 12 dispatches agree on timing and velocities.
Contact against a wall still follows the separate wall gate.

The [managed controls](../../XSharp.Tests/X2AirborneSearchTests.Selection.cs)
and original calls also agree on 50 additional initial and early
charge cases with either shoulder and both prior marker values.
On 738 the counter reaches 20, $08:BC4E queues command 2 and
$08:BC54 requests the particle. On 772 $08:998F queues the landing
cue even though the new mode is $0A.

The final 80 visits add 640 entry times, 9,480 selected state bytes
and 300 ordered submissions. This reaches the last input at 797
with 609 player visits and 3,535 sprite submissions since 189.
The test uses the saved state and mapped inputs throughout. The
paired emulator records and CPU projections provide the expected
digests. Timing and logical lists do not establish final OAM,
RGB or PCM agreement.

Use Python 3.14, the private X2 ROM and BK2 and the parent of the
Burner capture produced by `x2_stage_task_clock.py --lists`.

```sh
(cd tools/parity && XSHARP_TEST_X2_TASKS="$PRIVATE/burner" python -B -m unittest test_x2_burner_selection test_x2_burner_recovery)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2TeleportPlayerTests|FullyQualifiedName~X2AirborneSearchTests'
```

### Neons display from the saved state through the final input

[Two independent BizHawk 2.11 runs](../../tools/parity/linux_x2_neons_display.py)
used the original US image, BSNESv115+, the verified movie and its
embedded state. Normal playback and a paused launch with frame advance
agree on 918 native 256 × 224 displays, including display zero. The
observer compares every domain snapshot, CPU callback, recorded
display port write and native screen. It also compares the full queue
and display buffers between runs. The low WRAM and queue streams
match the earlier task observation.

The command observer counted 892 posts, 727 player passes, 892 CX4
commands, 4,727 actor records and 24,984 accepted components. The
fixed group and player go between the third and fourth writable queues.
The measured register order confirms the ordinary Mode 1 path with
BG3 priority, no HDMA, color math or window mask. The busiest visible
line needs at most 24 objects and 28 eight-pixel columns. A separate
control rejects lines that could lose objects or tiles at the hardware
limits.

* The saved state supplies two distinct object tables. They happen
  to agree at the Neons entrance. The frame-zero checks below cover
  starts where the pending upload differs from the current display.
* The first post on display 24 reuses the saved table. Later posts
  display the preceding command. The pass started at 483 submits at
  484, when no upload takes place. The command at 490 waits through
  491. The comparison follows 891 uploads. The last command at 917
  has no following display in the movie.
* The [managed projection](../../XSharp.Gameplay.X2/X2SpriteProjection.cs)
  retains the world X word and tile bias. It rebuilds the first HUD
  meter and packs all accepted components in order. A vertically
  rejected component can update the next X byte. The high table keeps
  untouched groups, and hiding the unused tail writes only Y.
* The [display path](../../XSharp.Gameplay.X2/X2Mode1Display.cs)
  resolves the first opaque object at each point before checking its
  priority against BG1, BG2 and BG3. A later object cannot show through
  a foreground tile that hides the first one. Five-bit brightness
  precedes channel expansion. The [connected check](../../XSharp.Tests/X2AirborneSearchTests.Presentation.cs)
  uses the computed table, camera, background scroll, brightness,
  VRAM and CGRAM. All 52,641,792 RGB24 pixels agree by exact
  per-display digest.

| SHA-256 input in display order | Digest |
| --- | --- |
| 60,162,048 VRAM bytes | `afd066d7f0b6e09159628ab2040c46d1f0e3595822d4d59a547b2b28b7d01f13` |
| 470,016 CGRAM bytes | `67dc765efe9d84f3fe8d52decddb8ac1db9e448260781745b4c8ed290b99117e` |
| 499,392 OAM bytes | `6016a37a6296494b9dc3ac9b18264b35820c4a7add3c30d85398b92790a3ef2f` |
| Four little-endian scroll words followed by brightness | `35b24719e094b02103c9d161ecb1eb5c3913f0d619fed5b145a74167addf6d4f` |
| 918 concatenated binary SHA-256 values of unscaled RGB24 | `cb6cc685b8c1a540836297f38c40ba288265e55718a321a183bdca4e2488eed2` |

Reproduce in an unused private directory outside Git. Use `--index`
without `--capture` to verify an existing pair and save its missing
RGB24 index. With only the image, movie and packaged level the
managed test already verifies all five aggregate hashes. Setting
`XSHARP_TEST_X2_NEONS_VIDEO` adds a comparison after each display.
The Python CPU control uses Python 3.14 with `compression.zstd`.
The paired picture check needs Pillow.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
export XSHARP_TEST_X2_NEONS_VIDEO="$PRIVATE/neons-display"
python -B tools/parity/linux_x2_neons_display.py "$XSHARP_TEST_X2_NEONS_VIDEO" --capture \
  --emulator "$EMUHAWK" --movies "$XSHARP_TEST_MOVIES" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
(cd tools/parity && python3.14 -B -m unittest test_linux_x2_neons_display)
(cd tools/parity && python -B -m unittest test_linux_x2_neons_display test_native_obj_order)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2TeleportPlayerTests|FullyQualifiedName~X2SpriteProjectionTests|FullyQualifiedName~X2Mode1VideoMemoryTests|FullyQualifiedName~X2AirborneSearchTests'
```

### Neons tile and palette reconstruction

The [memory path](../../XSharp.Gameplay.X2/X2Mode1VideoMemory.cs)
starts with the embedded VRAM and CGRAM plus the distinct 512-byte
palette buffer at $0300. The captured video pages after display zero
are optional test outputs. The first VRAM change is at display 190.
The first CGRAM change is at 215. Across the movie 215 displays change
VRAM and 323 change CGRAM.

* The CPU enqueues 356 direct sprite transfers from banks $2C–$2F
  and 18 transfers from decoded objects in bank $7F. Some uploads
  repeat resident data. Every command runs in order on the next
  granted NMI. The two blocked displays retain the queued data.
* For camera movement, the managed path uses both layouts of the
  packaged stage, its scenes and blocks, and the two tile-definition
  pointers at $09C5 and $09C8. The signed difference of coordinates
  masked to eight pixels selects the edge. A column streams 16 cells
  and a row streams 18. The two maps share the same addressing rules
  with different VRAM bases. The connected run streams 164 columns
  and 105 rows.
* The CPU's $08:BE34 and $08:BE4A branches run 155 and 152 times.
  The selected program comes from the charge index **before** it
  toggles. Two late $08:C411 restores take precedence. The actor at
  $08:C9B2 updates 58 rows, the loader at $00:AD86 requests nine
  programs, and the field at $29:D2DA restores three colors once.
* The 726 visible post-gameplay grants include 66 full palette copies
  and 264 player-only copies. On 43 full copies both requests are
  set. A full write wins, while a player-only copy updates 96 bytes
  beginning at color $90. The final charge request on 917 has no
  following display here.

The [original CPU control](../../tools/parity/test_linux_x2_neons_display.py)
restores the resident map data from the embedded state, follows the
original code from that start and checks the queued bytes against
BizHawk. It reconstructs both VRAM and CGRAM from the generated
$0500 descriptors, decoded resources, $7E:F000 packets and $0300
palette shadow. The managed comparison uses the package instead of
these resident map pages. Both agree on every displayed byte.
The synthetic [boundary tests](../../XSharp.Tests/X2Mode1VideoMemoryTests.cs)
cover the negative and wrapped camera directions, inactive requests,
overlapping transfers and malformed source ranges.

### Burner display from the saved state through the final input

The same [paired observer](../../tools/parity/linux_x2_neons_display.py)
used the Burner BK2 and its own embedded state. Both BSNESv115+ runs
in BizHawk 2.11 at 100% agree on all 798 native 256 × 224 displays,
including display zero. The recorded queues, callbacks, PPU writes,
memory streams and native images match. The observer counted 774
posts, 609 player passes, 774 CX4 commands, 3,665 records and 21,088
accepted components. It followed 773 uploads before the final
command. The busiest lines use at most 23 objects and 27 tiles.

The first mismatch on display 190 was the weapon icon in OAM.
At byte $1C the managed projection left $08 in place of $18.
$00:D5D1 uses slots 7–15 of the 16 reserved slots for the
selected weapon. The [CPU test](../../tools/parity/test_x2_weapon_hud.py)
and [managed test](../../XSharp.Tests/X2SpriteProjectionTests.cs)
compare all 256 packed meter values, including zero energy.

* Suppressing the selection palette changes CGRAM byte $160 on
  display 190 from $8C to $D0. $08:BF8E stages the icon and
  $08:BF9D stages the normal player colors. Charge restores use
  the selected weapon. Both CPU and managed checks cover 66
  combinations of ownership, shoulder input and charge stock.
* Suppressing the aura palette changes byte $120 on display 344
  from $0D to $D0. $02:B136 alternates the two flash programs and
  $02:B141 restores the weapon row. Of the 608 subsequent grants,
  74 copy the full palette, including 12 with both requests set.
  Another 161 copy only the player window. CGRAM changes on 228
  displays and VRAM on 178.
* The CPU compares every grant against the observed VRAM and
  CGRAM. Among the 323 direct descriptors are transfers of 512
  bytes from $2B:F300 and $2B:F500 to VRAM byte $5000. Camera
  movement again streams 164 columns and 105 rows.
* The [connected managed check](../../XSharp.Tests/X2TeleportPlayerTests.cs)
  generates all 45,760,512 RGB24 pixels from the BK2 start, inputs,
  local US image and packaged map. It compares these five digests
  even when the optional private capture directory is absent.

| SHA-256 input in display order | Digest |
| --- | --- |
| 52,297,728 VRAM bytes | `7b17afe1ae7b1aff547f704319bc33ff128e61b3a68d583e7aeabb2782dfb4f5` |
| 408,576 CGRAM bytes | `d31a6a57c15f9fb4265b37008a570de8c9d18438883ccd0767b792a4f7941916` |
| 434,112 OAM bytes | `85184a374bd55508853782ecdb8c5a9a2c77231aff83bde959fa454dbb8b8912` |
| Four little-endian scroll words followed by brightness | `bea4f6ab171a4af71c0f72b1963101ee4414ab26d7b499a7304bc2340fe2f111` |
| 798 concatenated binary SHA-256 values of unscaled RGB24 | `621167209d3c4323d0f395e5558264bd37a7cad732f1a967508e579a2ca28154` |

For optional per-display diagnostics, set the Burner directory
separately. The Neons controls and default selection remain unchanged.
Use an unused directory for capture. Omit `--capture` and the source
paths to check an existing pair.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
export XSHARP_TEST_X2_BURNER_VIDEO="$PRIVATE/burner-display"
python -B tools/parity/linux_x2_neons_display.py "$XSHARP_TEST_X2_BURNER_VIDEO" --movie burner --capture \
  --emulator "$EMUHAWK" --movies "$XSHARP_TEST_MOVIES" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
(cd tools/parity && python3.14 -B -m unittest test_linux_x2_neons_display)
(cd tools/parity && python -B -m unittest test_linux_x2_neons_display test_x2_weapon_hud)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2TeleportPlayerTests|FullyQualifiedName~X2SpriteProjectionTests|FullyQualifiedName~X2SpawnDispatchTests|FullyQualifiedName~X2Mode1VideoMemoryTests'
```

### Initial video domains across X2 states

The compact 544-byte table at $52C + $C80 belongs to the next CX4
upload. It matches the visible object table at the Neons and Burner
entrances and at Slope Jumps. Testing all ten X2 starts with embedded
states exposed two counterexamples. Reaching the Capsule differed by
70 bytes and Sea Canthller by four. Both failed the managed digest
before separating the two tables.

The BSNESv115+ PPU stores its 128 objects after CGRAM at page $52A +
$52C. Each ten-byte record has a nine-bit X, biased Y, tile, name
select, two flips, priority, palette and size. Repacking those fields
reproduces the visible 544 bytes for all ten starts. The CX4 table
stays separate for the following upload. A full import additionally
reads VRAM and CGRAM at page $51A + $32C and page $52A + $32C. The
[reader](../../XSharp/Engine/Demos/BsnesCx4Waterbox.cs) requires the
verified X2 memory block, timing, page states and dirty map. An
invalid page or object flag prevents the optional video import while
the independently verified CPU counter stays usable.

The [per-state test](../../XSharp.Tests/X2TeleportPlayerTests.Video.cs)
hashes the three binary SHA-256 values in VRAM, CGRAM, OAM order.
It also checks the matching WRAM palette shadows. The controls use
the Neons and Slope Jumps recordings already observed. The Burner
and Neons embedded states are byte-identical. The seven remaining
starts were read while paused with no input applied and no frame
advance. The X2 recording from reset has no embedded state.

To reproduce one of those [paused reads](../../tools/parity/linux_x2_initial_video.py)
in an unused private directory, select its BK2 explicitly.

```sh
export XSHARP_TEST_X2_INITIAL_VIDEO="$PRIVATE/sea-start"
python -B tools/parity/linux_x2_initial_video.py "$XSHARP_TEST_X2_INITIAL_VIDEO" --capture \
  --movie "$XSHARP_TEST_MOVIES/Sea Canthller.bk2" --emulator "$EMUHAWK" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
(cd tools/parity && python -B -m unittest test_linux_x2_initial_video)
```

### Three suspended Moth loads

The [slope study](cloud-reviews/p01-moth-slope.md) restored the CPU
through all 568 displays. To check the corresponding managed start,
the [first-dispatch test](../../XSharp.Tests/X2SchedulerStartTests.cs)
uses only the embedded BSNESv115+ state, the first physical pad and
the local X2 image. A new wait loop at this position put the first
vector at +116 in all three cases. The [CPU controls](../../tools/parity/test_x2_moth_saved_load.py)
measure the following master clocks from each movie's V225 H0.

| Movie suffix | Suspended read | Remaining | NMI | $CE75 | $CEA4 | $CEA8 |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| slope jumps | $00:8100 | 26 | 120 | 15966 | 16562 | 28520 |
| reaching the capsule | $00:8101 | 20 | 114 | 15960 | 16556 | 34434 |
| capsule | $06:09CE | 4 | 120 | 15952 | 16548 | 28636 |

The reader verifies the fetch, saved caller, registers and both
clock dividers. A four-clock debt on the opcode gives 24 clocks
remaining in the synthetic neighbor. At the data read the NMI
sample has already passed. The CPU finishes the zero load, takes
the 22-clock branch and enters the interrupt before the next fetch.
For the two earlier reads that branch runs after RTI.

The managed caller keeps the live inventory and the arm state.
This lets a stationary player retain the shot command bits through
an idle selector visit. The charged start continues from $4F to
$50 with its existing effect slot. These checks finish at the
first return from the player handler. The later route and video
are independent coverage goals.

```sh
(cd tools/parity && python -B -m unittest test_x2_moth_saved_load)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter FullyQualifiedName~X2SchedulerStartTests
```

### Slope jumps through the first jump

The CPU replay of the 568 pads from the embedded state reproduced
4,661,248 low-WRAM bytes across the 568 acknowledgements. The
[managed run](../../XSharp.Tests/X2MothSlopeStartTests.cs) now takes
the slope movie from its saved start through acknowledgement 38.
It uses the initial state, local stage data and pads, without a
new snapshot between updates. The [CPU test](../../tools/parity/test_x2_moth_saved_load.py)
regenerates both digests for these 38 visits. Each update contributes
76 bytes including movement, animation, commands, weapon, camera,
queues and seed, plus seven arrival times at NMI, $CE75, $CEA8,
$CF49, $D25A, $D2AA and $812B.

Weapon IDs change from 0 to 20, 18, 16 and 12 on visits 8, 16, 23
and 35. The old selector stopped at 24 when the player dashed with
L still held. The jump starts on 26, also without a direction.
$BBBF sets bit $40 at player +$7E for the button dash. This survives
the next movement and charge checks. The command dash at $BB3D
clears it, as in the Neons air dash.

The first Up + Right pad on 32 exposed 8,102 missing intrinsic
clocks. $9882 probes the ladder at the current coordinates before
motion and $C52E checks the horizontal command. The CPU control
sweeps 34 positions around a ladder in stage 2. Eight managed cases
check both boundaries, mounting, offset +$86, movement and timing.
The first shot is covered by the extension below.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2MothSlopeStart|FullyQualifiedName~X2GroundEntry'
```

### The first airborne Strike Chain

The next Fire press on 39 used to reach a held-charge check with
an empty projectile pool and stop. The [weapon dispatch](../../XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Strike.cs)
now distinguishes the initial edge from the repeated edge at
$08:C43E. The physical pad still controls charge. On later visits
the player claims a second slot while $1F35 is set. Its +$30 byte
inhibits contact during the enemy scan. The late weapon scan
returns the extra charge and clears that slot. After the HUD
update, energy is $5BC0 on all 18 visits.

The [actor pass](../../XSharp.Gameplay.X2/X2StrikeChainTask.cs)
uses the existing Strike Chain and link controllers. On launch,
$CEBA initializes the hook before the enemies. $CF00 then visits
it again. Both submissions refer to the same address and use the
final pose. On following visits only the late scan runs.

| Visit | Observation at the CPU and managed boundaries |
| ---: | --- |
| 39 | First release, two hook entries ahead of the player |
| 41 | Nine links allocated from the tip toward the gun |
| 49 | Right edge meets material $3B, fall keeps the firing pose, camera admits Disk Boy |
| 50 | Hook engages, Disk Boy allocates the shield |
| 51–54 | Pull replaces the integer player position, retaining the fractions |
| 55 | Gun crosses the tip, vertical speed clears and all nine links retire |
| 56 | Hook and temporary request retire, player count returns to zero |

The saved-state controls retain the check at 38 and now verify
4,256 player and world bytes, 392 clock readings and 2,101 bytes
for energy, command, tip and link projections through 56. The CPU
also checks 11 synthetic $B6E7 branches including the last available
unit, full pool, repeated request and a rejection after the debit.
The connected case covers a rightward uncharged shot before the
first charge tier, dry terrain, vacant items, and two missed enemy
receivers. Other hook paths still need their own timing checks.
Visit 57 starts the post-hook descent with an active shooting pose.

### Recovering the pose and jumping from the slope

The connected test formerly rejected the held arm on visit 57.
The retired tip leaves its trigger bits in +$A5. The new charge
can start while the shot timer at +$50 still controls the pose.
The moving and standing animation handlers both age that timer.

| Visit | CPU observation also checked in the connected run |
| ---: | --- |
| 58–59 | X lands and the first charge particle appears |
| 65–66 | The grounded sweep reports a wall and floor together, then clears the side bit when X stops |
| 67 | Pressing left still probes the lower corner on the right, which is blocked |
| 68 | The next probe on the left clears and walk grace selects $C664 |
| 74–75 | The moving shooting pose ends and X jumps left |
| 99 | The right foot samples $39 and reads slope 1 above it. Y changes from 784 to 783 |
| 100 | Dispatch consumes the floor contact from the jump apex |
| 108 | Down stops the walk and advances the directional sequence from 2 to 4 |

The independent CPU cases cover both facings and each blocking
height at $08:D60C. The $08:C314 cases put $39 and $3A below
a slope on each side of the player. The side branch at $D4CD
keeps the upper material and snaps to the edge of the lower cell.

Through 109 the comparison covers 8,284 bytes of player and world
state and 763 clock readings from the same saved start. The earlier
38 and 56 boundaries and hook projections remain checked separately.
The next visit selects Disk Boy's throw.

### Disk Boy's throw and the route to the second palette

Visit 110 formerly expected the shield wait. The owner actually
chooses the throw in the same call that expires the wait. The
[throw timing](../../XSharp.Gameplay.X2/X2DiskBoyGuardWork.Throw.cs)
uses the band selected by the actor and its previous animation.
The shield goes off the display list and keeps its receiver bit.
The release marker posts cue $3B before requesting a projectile.

The [$1318 work](../../XSharp.Gameplay.X2/X2DiskBoyProjectileWork.cs)
uses the existing disk motion controller. Each pass accounts for
the integer aim loop, player contact check and draw decision. The
projectile runs before the enemy pool and submits behind the player.
The final 29 ticks blink without dropping the contact bit.

| Visit | Observation |
| ---: | --- |
| 137–138 | The cue and reservation precede the first disk handler by one visit |
| 148 | The body returns to guard and decrements its freshly loaded timer |
| 152, 195 | The disk crosses X, brakes and starts its 30-tick wait |
| 207 | The next selection hides the shield again |
| 215 | The camera admits two graphics triggers |
| 225 | The disk aims using the current integer coordinates |
| 228–229 | The owner and shield retire. The disk remains active |
| 238 | The disk releases its own header. The old owner ID is still $49 |
| 285 | The first support starts in the small actor pool |

The connected test checks 23,940 player and world bytes and 2,205
timestamps through visit 315. A further 2,222 bytes cover 101 disk
calls, including its last visit. The [CPU controls](../../tools/parity/test_x2_disk_boy_throw.py)
start synthetic throws on either side of the player, verify all three
decision bands and a full pool, and check ticks, state and animation
through both flight directions. These controls cover a single disk
missing the player, with the owner's ID retained on retirement.
Visit 316 requests two more palette placements.

### Palette siblings and the intact robot on the slope

At visit 316 the camera admits two $33 entries. On visit 317 slot
five ($FB15, selector $1F) takes 9,068 master clocks at $01:F1BB.
Slot six ($FB1A, selector $20) sees the original $FA07 placement
in slot zero and returns after 880. The duplicate scan reads the
surviving lower headers and the original later headers, including
siblings admitted in the same pass.

The camera places a Garakuta Robot at (2336, 416) on visit 326.
Initialization at $07:A3D5 retains the $80 and $20 fractions in
$0D98. The first integration follows on 328. Routine $A599 samples
the pursuit sign again at counter $C0 on 333 and the floor snaps
the integer Y to 431 on 337. Terrain descriptor $06:C491 uses a
mirrored (1, -3) center and half extents (9, 19), leaving eight
pixels to the leading edge in either direction.
[Six CPU controls](../../tools/parity/test_x2_garakuta_work.py)
each run 25 handlers with different fractions, both directions and
a player crossing before the next sampling tick. They cover the
intact layer with no player or weapon hits.

At 354, clearing both fractions on placement had moved the $CF49
timestamp by 6,808 clocks. Two Hanged Reploids reusing $0D18 and
$0D58 inherit Y fractions $4F and $A0. Restoring those bytes from
the suspended pool brings all 2,716 timestamps and 29,488 projected
player and world bytes through visit 388 into agreement. A separate
digest checks 1,116 bytes from the first 62 robot visits. The next
input releases the charged Strike Chain during a dash.

### Charged Strike Chain and checkpoint startup

The same replay previously failed at visit 389 with a held-charge
guard on the first released input. $08:BD5D consumes both stocks
and $08:B6E7 reserves a charged tip ($15). On the enhanced arm
the base debit is 64 subunits. $06:AF4A supplies a zero surcharge.
The displayed palette returns to normal as the aura releases +$A5
bit zero. Later synthetic requests use the ordinary ID and refund
the debit, leaving the original charged hook in the first slot.

| Visits | Measured behavior |
| ---: | --- |
| 389–390 | $01:A6A4 retains the old +$37 timer and starts with +$17 equal to $0C |
| 397–400 | The dash jump changes the live gun pose. The wind-up continues to read the reserved +$3C for X until the hook extends |
| 410–412 | The ceiling sets +$2B bit three. The next $9856 reaches $BA25 before clearing velocity. The following fall initializes the firing pose |
| 415–417 | Contact with material $3B precedes the switch to phase six and the first pull |
| 419–420 | $07:A48E puts the robot in mode four. $A57F retires its linked placement on the next visit |
| 425–426 | The camera admits $0B/$01. $01:FC64 stores the checkpoint axis on its first visit |
| 427–428 | The gun crosses the tip, the links clear and the tip releases +$7D |

The [CPU controls](../../tools/parity/test_x2_moth_saved_load.py)
cover charged slot admission, active and pending stock, equipment
reductions and the checkpoint's unsigned X and Y comparisons. The
checkpoint tests include equality, both polarities, early removal,
cached axes and linked and unlinked headers. The [robot controls](../../tools/parity/test_x2_garakuta_work.py)
check each camera boundary and both release costs. Through visit 428,
the connected test matches 32,528 player and world bytes, 2,996
timestamps, 6,391 bytes from the two hook flights and 1,656 bytes
from 92 intact robot calls. The checkpoint is still pending here.

### Slope jumps through the last input

The next failure was the missing NMI entry at 429. The preceding
decoder service had already consumed it. Carry that entry to the
following sample without consuming another input or advancing the
sound command queue again. For the same reason, the CPU display sample still
sees the transfer offset and tile budget at 452 and 453. Reading
them after acknowledgement had returned zero for both bytes.

* The charged gun times out on the fall. The next landing keeps the
  selected weapon and the arm bits through the walk and dash jump.
* At 459 player X equals the horizontal checkpoint coordinate (2688).
  $01:FC91 still leaves $1FB4 at zero. At 460 it writes one.
* The third hook is an ordinary shot. The later gun offsets reach
  a new indexed page during extension. Releasing the physical button
  at 478 ends the short charge while the synthetic edge keeps the
  firing pose through the wall pull.
* All 568 inputs from the saved BK2 state now agree on 43,168
  projected player and world bytes, 3,976 full-width clock readings,
  8,212 hook bytes and 568 checkpoint values. The native CPU and
  the managed gameplay clock compute these independently. The
  earlier disk, robot and launch checks are retained. This does
  not establish a visual match or exercise a live host.

Use the local USA X2 image, the supplied movie directory and the
corresponding packaged stage as in the earlier checks.

```sh
(cd tools/parity && python3.14 -B -m unittest test_x2_moth_saved_load test_x2_garakuta_work)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true --filter 'FullyQualifiedName~X2MothSlopeStartTests|FullyQualifiedName~X2GarakutaWorkTests|FullyQualifiedName~X2TeleportPlayerTests'
```

### Slope jumps display and stage palette split

The two isolated BizHawk 2.11 BSNESv115+ passes on the USA game agree
on the starting display and all 568 inputs. One ran normally, the other
paused and advanced one field at a time. Both ran muted at 100% with clock
throttling, no fast-forward and no skipped images. Each logged a Waterbox
hash warning on state load and two X11 BadMatch messages. The two runs
agree on the five domain histories, PPU writes, scheduler observations,
sprite queues and every 256 × 224 screen. The low WRAM stream also matches
the earlier independent replay (SHA-256
`37490f70940f29c7f1eff1839dcfe05ad5f9279a593c8cd7f88be2916d26ed24`).
Keep the recordings, screenshots, state, logs and memory dumps private.

The saved field is already bright. Use the saved $B4 value of 15 and
both the displayed and pending OAM tables. On this route $7E:232B runs
568 times. There are 568 commands, 4,186 records and 20,809 accepted
parts. The first grant displays the saved pending table. Only 567 new
commands can reach the screen before the recording ends.

| First mismatch | Evidence | Change and guard |
| --- | --- | --- |
| Display 52, OAM $0040, $ED expected and $AE produced | On command 51 the shield at $0D58 precedes the ordinary hook at $10D8. $D8BC, $D8D1 and $D8E6 select $E9, $EA and $EB. | The replay builds the shield before the late weapon, the charged tip behind the dust and the links between the enemies and small supports. Hash the six counts plus the fixed count at $D36D and each owner, group, frame, flags and Y at $D42A in both CPU and managed tests. |
| Display 359, CGRAM $0020, $00 expected and $44 produced | During visit 358, $08:C9A3 updates $033A and $08:C9B2 increments $A1. The $00:B224 loop then overwrites the row at $0320 and writes rows at $0340 and $0380. $B236 increments $A1 again. | Each three-byte descriptor under $06:9DD1 copies 16 colors from bank $05 to $0300 plus twice the destination index. Process overlapping rows in order, request the full grant at the terminator and wait for NMI before changing visible colors. Cover both directions, equality, overlaps and an empty list. |
| Display 407, the observer rejected a 35th sprite column | Fields 407–414 and 420–427 reach 35 columns with at most 31 objects. The 34-column budget drops the right half of HUD slot zero at x=16. | Compare all 15,872 pixels on the 62 affected lines with the actual screens. Keeping the rejected column changes 428 colors. The line sets and color counts are checked per field. |

The native CPU writes 13,536 horizontal and 28,544 vertical inline packet
bytes. Of 567 following grants, 325 use neither palette flag, 157 the
player flag, 73 only the full flag and 12 both. The managed test checks
OAM, VRAM, CGRAM, camera and background scroll, brightness and the SHA-256
of each RGB24 screen for all 569 displays. The index digest is
`87fcc7f798e773687940fe38412657330d130a62cc965c9d67c17753526ef0c0`.
Neons and Burner retain their original independent references.

Use the same private inputs as Burner. With Pillow and a fresh directory
outside Git, reserve at least 768 MiB for the pair. Skip the capture line
if the pair is available. The index command verifies an existing index
and only writes a missing one. Run the managed tests above with the
three video variables set to compare individual outputs in addition to
their aggregate hashes.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
export XSHARP_TEST_X2_SLOPE_VIDEO="$PRIVATE/slope-display"
python -B tools/parity/linux_x2_neons_display.py "$XSHARP_TEST_X2_SLOPE_VIDEO" --movie slope --capture \
  --emulator "$EMUHAWK" --movies "$XSHARP_TEST_MOVIES" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
python -B tools/parity/linux_x2_neons_display.py "$XSHARP_TEST_X2_SLOPE_VIDEO" --movie slope --index
(cd tools/parity && python -B -m unittest test_linux_x2_neons_display.Presentation.test_slope_paired_displays_include_the_clipped_health_meter)
(cd tools/parity && python3.14 -B -m unittest test_linux_x2_neons_display.Presentation.test_suspended_slope_shadow_and_both_vram_queues)
```

The result covers this projection and the software display path. Checking
all live actors, unprojected state, the host GPU and sound remains separate.
The movie stays outside the whole-scene registry.

## Limits and reproduction

The Neons and Burner checks combine the connected gameplay controls
with the CPU-side Mode 1 renderer in the test harness. They do not
exercise the live host's stage player, GPU presentation or PCM stream.
Extend timing and submission checks to Gator, Sponge and Stag.
Full scene verification and the unpaced host integration remain open.

Use a new private directory outside Git for the optional Linux measurement.
Omit the capture flag and input paths to check an existing observation.

```sh
python -B tools/parity/x2_moth_interrupt_reference.py "$PRIVATE/irq" --capture \
  --emulator "$EMUHAWK" --movies "$XSHARP_TEST_MOVIES" \
  --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
```

Run the managed checks with audio muted and the optional local X2
image configured. No movie file is required for the synthetic tests.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2PortAdmission|FullyQualifiedName~X2PendingPortBlock|FullyQualifiedName~BsnesCx4Clock|FullyQualifiedName~X2PortInterruptClock|FullyQualifiedName~X2CameraColumnInterrupt|FullyQualifiedName~X2Sprite|FullyQualifiedName~X2TaskYieldInterrupt|FullyQualifiedName~X2PostedSpriteTask|FullyQualifiedName~X2ArmorAdmission|FullyQualifiedName~X2Moth|FullyQualifiedName~X2StoredArm|FullyQualifiedName~X2ArmRecovery|FullyQualifiedName~X2PlacedLife|FullyQualifiedName~X2AirborneBuster|FullyQualifiedName~X2FirstArmBuster|FullyQualifiedName~X2GroundEntry|FullyQualifiedName~X2AirborneSearch|FullyQualifiedName~X2PurpleTrail|FullyQualifiedName~DiskBoy|FullyQualifiedName~X2Scriver|FullyQualifiedName~X2ObjectSlotInterrupt|FullyQualifiedName~X2SmallObjectWorkPlanner'
(cd tools/parity && python -B -m unittest test_x2_spawn_dispatch test_x2_airborne_search test_x2_disk_boy_ascent test_x2_magnetic_field_work test_x2_neons_dash test_x2_neons_hop test_x2_arm_recovery test_x2_reploid_entrance_work test_x2_stage_task_clock test_x2_moth_approach test_x2_airborne_buster_work test_x2_first_arm_flight test_x2_arm_flight_work test_x2_moth_interrupt_reference)
```
