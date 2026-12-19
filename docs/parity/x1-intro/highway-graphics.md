# X1 highway object graphics

The first repeated stage update in the opening movie occurs while loading
object graphics. The same compressed page finishes without a repeat later
in the same movie. The difference is the work already spent on scrolling,
actors, sprite assembly and transfers during those updates.

The evidence is X1 USA Rev 1, SHA-1
`C65216760BA99178100A10D98457CF11496C2097`, and the archived BSNESv115+
low-WRAM samples indexed by [clip 0](0.json), [clip 2](2.json) and
[clip 4](4.json). No new live emulator runs or screenshot comparisons
were used for these measurements. See [video holds](video-holds.md) for
the two clocks and [arrival decode](arrival-decode.md) for the decoder.

## Work before the decoder

* The stage at `$80:9A6A` advances logic and dispatches the actor pass
  at `$80:D1ED`, the event scan at `$80:DC36` and OAM at `$80:D56F`.
  The actor pass runs the camera and layer updates before it finishes
  the small effects. In this area the foreground follows the camera
  and the background moves by half its horizontal displacement.
* `$80:DE03` and `$80:DEF8` invoke `$80:B5D0` and `$80:B5DE`.
  `$80:BA53` copies foreground current and previous X from `$1E4D` and
  `$1E6A` to `$1FA3` and `$1FA7`. `$80:BA8A` does the same for
  background `$1E8D` and `$1EAA`. `$80:B5FE` masks each with `$FFF8`.
  A changed eight-pixel column calls `$80:B620`, then `$80:B660` and
  `$80:B670`. The loop over 16 map entries appends two 64-byte transfers
  plus headers and increments `$A5` by `$88`. For example, at 491 the
  foreground moves from 335 to 337, background from 167 to 168 and
  `$A5=$0110`. At 1894 only the foreground changes columns and
  `$A5=$0088`. The event scan uses the separate 32-pixel alignment
  at `$80:DC4B`. Do not use that alignment for drawing costs.
* `$80:D6A7` resolves a sprite recipe via the 24-bit pointer table
  at `$8D:8000` using slot bytes +$16 and +$17. The recipe starts
  with the OBJ count. `$80:D715` calls `$80:D76A` for each part,
  including parts subsequently rejected at the screen edge. X's
  unarmored walking images $03 through $0C have 5, 5, 6, 9, 7, 5, 9,
  10, 9 and 10 parts. The charge recipe $70 adds two to eight parts.
  `$E3` is the completed OAM cursor, including reserved HUD entries.
* At `$82:F554` the passing cars occupy small-effect slots of type
  $21. The damaged model invokes `$82:F5C8` for exhaust ($09). At
  488 both active cars are already left of the camera origin. Their
  $3C and $3B recipes still visit 26 and 41 parts respectively. At
  491 the damaged car reaches X = −96 relative to the camera and
  leaves on the next step. Counting only on-screen sprites would
  miss the change in work. The Road Attacker pair uses other slots
  and controllers.
* The player and weapon tile submissions share `$1F25` with the page
  uploader. `$80:B18B` waits if the running count is already 32 or
  higher. It can send 64 tiles in a single command if the initial
  count is below 32. A $FF separator forces another yield. At 789
  the player enters walking image $0A and submits 32 tiles, postponing
  the queued $1F upload until 790. At 485 a request of 24 allows
  the same command immediately, for 88 tiles combined.

## Cost calibration for groups 1 through 6

Use the same decoder units as the carrier. For each page, count groups
and literal bits from the ROM. Accumulate an estimate of available
master clocks for each accepted stage update. The last polling point
is after the group processed with 32 remaining, before decrement.
If the accumulated budget reaches the last poll but falls short of
the total, one more video interval runs without a new stage dispatch.

| Work | Estimated master clocks |
| --- | ---: |
| Quiet starting budget | 267,500 |
| Each layer changing eight-pixel columns | −22,500 |
| Each OBJ in X's current pose | −2,000 |
| Charge effect present | −20,000 |
| Falling | −8,000 |
| Each passing car | −31,000 |
| Each exhaust effect | −6,500 |
| Each active full buster shot | −12,000 |
| Page launch, once | −5,000 |
| Each tile submitted on the preceding update in the queue | −256 |

The rates approximate differences between adjacent decoder slices under
different loads. The estimate for a tile is 32 bytes at eight clocks per
byte. The other rates combine several operations. For instance a car's
total includes its controller and the object drawing loop. The first page
starts with zero prior tiles. Other animation work, particles, bank
boundaries, interrupts and transfer acknowledgements can change the
actual budget. No individual CPU cost is inferred from a movie index.

For $30 the last poll requires 810,620 clocks and completion requires
873,704. In the table below, charge is active throughout. There are no
enemy, player shot, child projectile or item slots active in this interval.
The final column is the measured count of groups remaining in `$FA`.

| Sample | Layer columns | X parts | Cars | Exhaust | Prior DMA | Estimated slice | Remaining |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 488 | 0 | 9 | 2 | 4 | 37 | 127,028 | 374 |
| 489 | 0 | 10 | 2 | 4 | 0 | 139,500 | 303 |
| 490 | 0 | 10 | 2 | 4 | 32 | 131,308 | 236 |
| 491 | 2 | 10 | 2 | 4 | 0 | 94,500 | 186 |
| 492 | 0 | 9 | 1 | 4 | 0 | 172,500 | 100 |
| 493 | 0 | 9 | 1 | 4 | 31 | 164,564 | 12 |

The estimate reaches 829,400 clocks on 493. Applying the decoder
formula to the first 428 groups actually consumed gives about 849,296.
Both values lie within the tail and predict a repeated logic clock
at 494. The later load of $30 starts at 1137 without those cars,
exhaust or charge particles. The first three updates give an estimated
726,668 clocks, below the last poll. The fourth crosses completion
and the logic clock advances normally.

### Isolated check

The following figures use the native pose, effect slots, layer scroll
and prior DMA on the observed page starts. This checks the cost model
in isolation. A full replay has to produce all of those inputs itself.
The decode count excludes the additional video interval on an overrun,
upload waits and the terminator.

| Clip | Group | Page keys in queue order | Decode updates by page | Additional video samples |
| --- | ---: | --- | --- | --- |
| 0 | 1 | 1F, 30 | 5, 6 | 494 |
| 0 | 2 | 1F, 1E | 3, 2 | none |
| 0 | 3 | 1E, 30 | 2, 4 | none |
| 0 | 4 | 2D, 2F, 23 | 6, 3, 3 | 1882 |
| 2 | 5 | 21, 22, 1F, 2F, 35 | 2, 2, 3, 3, 1 | none |
| 2 | 6 | 58, 35, 1D | 1, 1, 8 | none |

All 17 descriptor boundaries agree in this isolated check. In group 4
the $2D estimate is 1,350,776, between 1,335,748 and 1,396,272. For $23
the first two slices total 415,468, only 13,512 short of its final poll.
A fixed budget for every walking pose can introduce a false hold here.
Reproduce the ROM input to the table from the repository root with the
following PowerShell command. The output columns are the key, group
count, total literals, literals through the last poll and DMA entries.

```powershell
@'
import os, sys
from pathlib import Path
sys.path.insert(0, 'tools/parity')
from audit_x1_arrival_decode import queue, read_rom
rom = read_rom(Path(os.environ['XSHARP_TEST_ROM_X1_REV1']).read_bytes())
for group in range(1, 8):
    print('Group', group)
    for job in queue(rom, group=group):
        print(f'{job.key:02X}', job.groups, job.literals, job.through_poll, job.transfers)
'@ | python -B -
```

### Engine replay

Enable `sv_x1_transfer_timing 1` with the strict X1 profile and the
player-first controller order to opt into transfer timing. Only an Intro
graphics splitter requests one of the six highway queues. The scheduler
does not consult the movie, the original memory or the wall clock. It
retains the page, progress, pending uploads and previous DMA size across
save and load. Existing gameplay without the timing option keeps its clock.

Run the partial Intro regression with the archived inputs.

```powershell
python -B tools/parity/compare_x1_intro.py $env:XSHARP_TEST_X1_INTRO_CAPTURES $output --check
```

* `transfers0` consumes four consecutive input logs after READY. The 53
  waits in the first clip comprise two decoder tails, 45 main-task
  overruns during Crusher encounters and six during the first deck collapse.
  The second clip adds seven waits during the second collapse. The third
  adds four during road edits. The fourth has none. All 4,342 recorded
  scene samples match the run with save restores during the six queues,
  pending dispatches, deck motion and fragment flight. The standalone
  imports check sample zero before comparing 703, 1,108 and 349 CSV rows
  with the uninterrupted run. These checks cover selected fields and clocks.
* `main0` and `main2` are diagnostics. They supply the original main-task
  waits using the preceding `$0B9D` flag.
  When the engine itself requested the wait it consumes the input once
  through the usual path. The separate decoder runs on
  engine inputs and decides for itself whether its last poll overran.
  The group, descriptor, busy bit and tile count agree on all 60 and 42
  active samples respectively. This isolates the decoder from unrelated
  work that postpones a gameplay update. The externally paced tests
  cannot establish autonomous parity.

### Main-task work during Crusher encounters

At 1399 the stack words at `$013A`, `$0136` and `$0134` are `$9AA5`,
`$D58D` and `$D637`. The OAM pass has reached the Gun Volt slot at
`$0F28`. The recipe at `$8D:8EDC` points to `$8E:DAEF` with 37 parts.
The cursor at `$8E:DB47` has consumed 22 of them, leaving 15. The next
video interval catches the interrupted OBJ horizontal check at
`$80:D7A7`. At 1400 the console resumes this work before another stage
dispatch. The timing option consumes the video input without advancing
any controller, RNG, animation or the camera.

This pass also includes two terrain operations by Crusher and a new
burst of six debris slots alongside six older pieces. These hidden
controllers and the allocator still cost time. At 1399 the six searches
from `$82:82D3` pass 92 occupied slots in total. At 1395 they pass 69.
The earlier update completed with 68 drawn parts compared with 65 at
1399. A threshold on visible parts alone cannot explain the delay.
At 1395 and 1399 the head at X=1808 opens both columns using
`$82:89B9`. The right column is provisionally replaced before the left.
The first time only that right column needs a second pass. The next time
`$82:8AE0` also finds the two damaged cells above the new cut. Each
`$82:8B62` rebuild reads three neighbors via `$84:90A0`, writes the map
via `$84:9111` and checks whether it needs uploading via `$80:B8C1`.
Even though both hits are off the left edge and queue zero map bytes,
they have different costs. The terrain routine reports the actual work,
including a partial break and any previously broken neighbors.

The opt-in model estimates extra work in master clocks over an ordinary
stage dispatch. It shares the 267,500 clock budget with the decoder.
These rates are calibrated estimates, not instruction timings. The OAM
loop visits even clipped entries. The estimate uses the assembly counts
from `$8D:8000` and a linear approximation of horizontal clipping on
large poses. This is independent of renderer visibility on the host.
Each occupied position visited during a particle reservation costs about
140 clocks, and an existing chip costs about 1,525 before submission.
The controller terms also account for patrol terrain, active drilling,
links and weapon collision scans. A previous player DMA request costs
256 clocks per tile. The prior request and pending wait survive a save.
The work does not accumulate across idle frames.

The patrol branch at `$82:97A0` first runs after setup. The extra carrier
moving through the right margin, Gun Volt's 37 parts, the pellets and
their impacts account for the second cluster. Later updates alternate
between hidden and submitted chips as the camera crosses foreground and
background columns. A missed dispatch need not interrupt OBJ assembly.
At 1629 and 1632 it can also be the scheduler tail. The model checks
total estimated work instead of the return address.

The 45 main-task waits in this interval are an in-sample check. The
other six captures lack a matching Crusher encounter. No controller
reads recorded holds, a frame index or console RAM to make this decision.
These rates do not establish cycle accuracy on other routes.

### Save continuity during the drill

The save just before the first main-task wait includes a body, the head
and seven links. Restoring the motion of each actor by value left the
links alive after the head retired. Once all references have resolved,
the body and links now rejoin the head's controller. The body also uses
that controller's animation cursor again.

Two pellets already in flight lost their stored horizontal speed on
impact at 1407 and 1411. The original slots at `$1228` and `$1268`
retain `+$0600` at offset `+$1A` in routine `$08` before retirement.
`$81:A2C4` does not advance a pellet again during that transfer.
The initial attachment is still needed to select this path. Named saves
now retain the attachment, its initialization tick and each link's head
reference. The legacy positional layout stays unchanged. Older saves
that omitted these data cannot recover them unambiguously.

### Small explosion viewport

The second recording creates a hidden `$02/05` burst at 656. Initialization
at `$81:EE97` submits the image through `$82:80B4`, retaining the slot even
when the image falls outside the draw window. On later updates `$81:EEB2`
tests the new scroll and retires it if still outside. At native size the
window relative to camera top left is [-32, 288) by [-16, 240). The slot
is free at 657. This check runs after the camera only for original X1 slots.

### Falling road and detached hull

The first road section starts falling at sample 2324. The original sets
`$0B9D` to `$FF` on the dispatches below. The following video sample
repeats the previous gameplay tick. The scheduler consumes the controller
sample during the wait, without advancing the scene twice.

| Encounter | Dispatch with pending work | Repeated sample |
| --- | --- | --- |
| First | 2324, 2326, 2328, 2330, 2332, 2335 | 2325, 2327, 2329, 2331, 2333, 2336 |
| Second | 604, 606, 609, 611, 616, 621, 659 | 605, 607, 610, 612, 617, 622, 660 |

At `$82:E62A` the road gives way. Assembly `$27` image 0 contributes 42
pieces and the hull in `$2F` image `$11` contributes 36. The released
rotor in `$36` visits 12, 9, 4 and 9 pieces in successive poses even
when the vertical clip rejects every piece. At `$81:EEB2` the final
two pieces of an explosion enter the queue before the effect retires.

The counts alone cannot distinguish several dispatches.

* Samples 2335 in the first movie and 613 in the second both submit
  109 accepted and nine clipped pieces. Only the first moves the hull
  horizontally at `$82:BD58`, leading to three extra terrain probes
  at `$84:92AC`.
* In the second movie 609 and 615 both have 108 accepted and nine
  clipped pieces. At 609 the player starts moving at `$81:83A6`.
  At 615 the player exits at `$81:83F4` before displacement.
* The terrain patch at `$82:E68D` and the new effects take place at
  2386 and 659. The first has one burst and no previous tile transfer.
  The second has two bursts and 25 previous DMA tiles. Only the second
  crosses the dispatch budget.

The costs in `X1HighwayMainWork` are estimates calibrated on these two
routes. The model uses the current controllers, positions, animation
recipes and upload state. Additional routes are needed to test its
predictions outside these recordings.

### Deck and hull impacts

At `$82:E6BF` the road calls `$82:E6D4` twice with flags `$00` and `$40`.
Each call independently reserves a stationary `$22/03` effect through
`$82:82D3`. At `$82:E6FA` the road emits nine moving `$24` fragments
in descending order from 8 to 0. The first hull bounce at `$82:BB48`
calls `$82:BD11` for six `$25` fragments, 5 through 0. The final
impact at `$82:BB7A` requests `$22/04` sixteen pixels below the hull.
On success `$82:BBA8` emits seven more fragments, 12 through 6,
from the hull center. Stationary effects continue outside the draw
window and remain allocated across movie boundaries.

| Recording | First sample | Stationary effect position | Addresses | Logic updates |
| --- | ---: | --- | --- | ---: |
| First deck | 2386 | 2672, 616 | `$1968`, `$1988` | 29 |
| First wreck | 2411 | 2708, 592 | `$1928` | 35 |
| Second deck | 659 | 3312, 616 | `$1928`, `$1988` | 29 |
| Second wreck | 685 | 3348, 592 | `$1948` | 35 |

The moving controllers at `$82:F690` and `$82:F6F6` use the tables
at `$86:DF16` and `$86:DF4C`. Gravity precedes displacement at `$82:81E8`.
The retirement box at `$82:806E` spans [-64, 320) by [-64, 288) relative
to the camera. The draw window at `$82:80B4` is smaller. Twenty of the
22 pieces in each encounter retire on the first update. The two surviving
hull pieces stay hidden for 22 logic updates, covering 23 video samples
in the second movie.

The release routine at `$82:8398` clears only the words at offsets
`+00`, `+02` and `+0E`. The next occupant can inherit the position
fractions (`+04`, `+07`), velocities (`+1A`, `+1C`) and acceleration
(`+1E`). Smoke writes `$78` at `$81:F01A`, the detached rotor writes
`$20` at `$82:F4B7` and Crusher fragments write `$40` at `$81:F44D`.
A lemon impact stores the projectile address at `+1A` via `$84:A549`.
The slot bank `$1928` through `$1D07` is identical at the movie join.
A `$25/0C` fragment at 2411 leaves a Y fraction of `$88` and Y velocity
of `$01C0` for the second wreck's impact at 685.

The regression compares the live records and the full set of retirements
by slot, type and variant on each update. It also checks final positions,
velocities and acceleration in the released slots. A repeated video sample
retains the removal markers without counting them twice. All 91 samples with
small bursts in each fight now agree on slot, integer position and
visibility, including the former mismatches at 665, 673 and 681.
The restored run also checks level preparation for optional effect
modules after static precache callbacks have already run. A separate
Direct3D 11 and OpenGL test places fragments in view to check the
deck and rotor sheets. The two movie routes cannot validate their
on-screen appearance because the fragments stay outside the draw window.

### Falling road and Jamminger handoff

The third movie uses the same main dispatch budget. The ROM's single
section controller (`$82:E96B`) requests the map update at `$82:E988`,
and the joined controller does so at `$82:E864`. Both call `$84:8011`
before handing off the slab. The input/output queue in XSharp can
apply the edit on its next pass, so account for this work at the
controller call. The export test compares offsets, widths and variants
against the extracted cells. The four rows use the Rev 1 table at
`$84:B8AC`. Split each row where it crosses a 256-pixel page.

| Release | Variant | First pixel | Cells per row | Row segments | Repeated video sample |
| ---: | --- | ---: | ---: | ---: | ---: |
| 377 | Single | 3952 | 4 | 4 | 378 |
| 540 | Single | 4208 | 4 | 4 | none |
| 646 | Single | 4336 | 4 | 8 | 647 |
| 741 | Right | 4464 | 6 | 4 | 742 |
| 828 | Both | 4624 | 4 | 4 | 829 |
| 945 | Single | 4784 | 4 | 4 | none |

All four repeats have the preceding `$0B9D` set to `$FF`. The video counter
advances with unchanged `$0B9C`, image, VRAM, OAM and CGRAM, even though
other WRAM bytes change. The two independent image captures agree
[at every index](frame-advance-falling-floor.json).

The incremental costs in X1HighwayMainWork are estimates for dispatch
pressure. A release includes the patch call, traversing the rows and
cells, and extra segment headers. The controller and OBJ work includes
the slabs, chips, impacts, nearby Bomb Been enemies, bombs, explosions
and the charge effect. Allocation scans cost more when many small effect
slots are occupied. The slab term includes submission on its release
update. Integrated motion at `$82:E79A` starts on a later update.

The first release coincides with both scrolling layers. The third spans
the page boundary at 4352. The interrupted task at that point still had
the last chip at `$1AC8` in `$80:D75A`. After the wider fourth edit it was
in `$80:D79F` on a charge particle at `$0C98`. The fifth release competes
with two explosions, two bombs and a failed final chip allocation. The
warning at 798 has no terrain replacement and adds no wait. No movie
index or captured scheduler flag enters the estimate. Other routes,
including simultaneous deck and road work, need separate validation.

The deck left `$FB00` in the vertical speed word of the first `$1628` slot.
It survives the handoff from the second movie. A new `$01` ammunition
pickup at sample 232 of the third movie retains it through initialization.
At the next movie's sample 96 the preceding road slab instead left `$F850`.
`$81:DEC3` initializes the pose, `$81:DF21` launches without drawing and
`$81:DF51` switches to falling without advancing the script. Collection
after drawing at `$81:DFB5` or `$81:E012` keeps the last pose for one update.
The tests compare the stored speeds and position, spawn and collection
flags, cursor age, draw presence and sprite sheet crop through the final
ground and airborne pickups (299 and 134). These are draw submissions,
not a pixel comparison with XSharp's framebuffer.

When Bomb Been dies at 814, `$82:9F79` calls `$84:A4B5` and jumps to
`$82:8387`. The only RNG update is the general stage draw (`$AB28` to `$0129`).
Feeding that value to a generic drop table created an extra large health
pickup. The explosion emitter copies integer coordinates and leaves
fractions +4 and +7 of the small effect slot intact. At `$1B68` both
fractions are zero while the victim had `$45` and `$58`. Jamminger uses
the same emitter at `$83:DD86`. At samples 96, 210 and 223 in the fourth
movie its explosions instead reuse `$00`/`$20` and `$C0`/`$3C`. Compare the
effect slot, subpixels, age, pose and visibility through retirement.

The boundary also carries the active object graphics line at X = 5024
in `$1D28`. The controller was reserved at 968, observed X on the left
at 969 and crossed at 1050. At standalone import, match the active
record by location, orientation, property and both values. Restore
the last observed side (+2) without emitting a crossing. A reservation
with +1 still zero must wait for its first dispatch.

## Group 7 needs the intermediate polls

The TAScar case has a different scheduling hazard. The $1D page starts
at 701. At 711 the decoder has 220 groups left. Its next interrupt check
is after processing 29 more groups, including the one at 192 remaining.
From the ROM mask bytes this costs approximately 57,204 clocks.
`$80:8121` can return control to the dispatcher at `$80:8099` only
after paying this work. The main pass then has less time to finish.

At 712 both layers change columns. The active enemy slots include two
chassis and two upper bodies with different driver states, plus a round
in the child pool. The main task at $30 is running (3), decoder task
$90 is waiting (2), `$FA=192` and `$0B9D=$FF`. At 713 the main task
is waiting and $90 is running again. The completed OAM cursor advances
from 74 to 86. Logic does not advance but the decoder now has only 28
groups left. At 714 it finishes in the last uninterruptible tail.
The next page, $26, starts at 723 and reaches 31 remaining at 725,
followed by the tail at 726.

Group 7 comes from `$86:B6CC`. Task $60 reads `$9F:81EE` and `$9F:C666`.
The ROM test in `test_audit_x1_arrival_decode.py` counts the literal bits
through **every** poll. The first prefix includes `groups % 32 + 1`
groups, then each further prefix adds 32. The model charges 1,804 clocks
per group, 40 per literal and 328 per poll. At the start of a dispatch,
an interrupted decoder can hold the CPU up to the next poll. If the main
pass still fits, the decoder has already advanced by that amount and the
estimate counts it only once. Otherwise the save state keeps the poll
position and the remaining main work. The next video interval pays the
remainder from an estimated 335,000 clocks without another stage dispatch.
The decoder can then miss its final poll independently. For $26 reaching
the poll exactly at 200,196 clocks also commits the final 31 groups.

| Page | Groups | Literals | Last poll | End | Requested tiles |
| --- | ---: | ---: | ---: | ---: | --- |
| $1D | 784 | 3,335 | 1,494,404 | 1,555,608 | 64, wait, 64, wait, 64, wait, 4 |
| $26 | 132 | 565 | 200,196 | 262,040 | 33 |

The player shares `$1F25` with the stage. At exactly 4/16 HP the strict
X1 profile uses the tired pose (`$81:9A70`). Its first idle transition
at `$AF:A3EF` changes $1E to $00 at 708 and requests 32 tiles. At 716
the pre-walk shot at `$81:9496` requests 30. Jump preparation branches
from `$81:83C9` without replacing the current pose. The $20 reload at
719 needs 32 and blocks the stage request. At 722 the 31 tiles for $21
leave room to **start** the final four-tile request, for a total of 35.
The next 32-tile request at 727 postpones $26 until 728.

### Car work and the preceding child slots

The Road Attacker estimate uses assembly $1F for the two halves and
fragments, plus the $21 projectile. The controller estimates are 25,000
for driving, 26,800 for coasting, 14,000 for stopped and 6,500 during
destruction. Contact at `$81:DE1C` costs an additional estimated 8,000.
The fragment pass at `$81:F36E` incurs allocation work even while hidden.
`$81:8271` skips the player's OBJ submission on alternating protected
updates. The tile pass still runs. These estimates are route-calibrated
and do not model the CPU instruction by instruction.

On the tested route this produces main-task waits at 582, 594 and 751
as well as the interrupted pass at 713. The jump pressed at 582 reaches
the next stage update at 583. The two decoder tails account for 714 and
726. All 28 occupied queue samples agree on group, page, busy status
and total DMA tiles. The save regression restores the first car wait,
active group, interrupted main pass and decoder tail separately. The
group 8 carrier uses the [separate arrival budget](arrival-decode.md).

Two earlier discrepancies were invisible in a standalone import.

* The Bomb Been launcher at `$82:A05B..A068` overwrites only the integer
  coordinates of a reused child slot. In the falling floor movie the
  bombs inherit $A8/$18 and $A8/$D8. The planted positions leave $28/$98
  and $28/$58 for later projectiles. Losing those bytes changed the
  Road Attacker comparison starting at TAScar 243. The new check covers
  287 bomb observations, including launch, fractional position, flight
  speed, stationary fuse, blast and retirement. It groups planted phases
  together. Blink cadence and unused speed words after landing remain
  outside this comparison.
* `$80:D4EA` scans $0E68 before $0EA8. During both deliveries
  `$81:DA96/$81:DAC8` read the carrier's **current** position. A recycled
  engine index could move the car first. The relative error matched the
  preceding carrier displacement on all 204 descent and launch samples.
  The first car survived four extra updates and delayed the RNG advance
  at 236. Linked cars now run after the carrier and before their shell and
  clamp, independent of entity allocation order.
