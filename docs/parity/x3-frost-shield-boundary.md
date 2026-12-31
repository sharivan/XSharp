# X3 Frost Shield task return and HP holds

## December 29 follow-up from the original pause

The **first lost post is at the return from command zero**. The interrupt
vector on the way to display 734 preserves PC $03:8DF0, S=$0134 before
stacking, A=$00B1, X=1, Y=0 and P=$B5. The [Linux observer](../../tools/parity/linux_x3_task_clock.py)
reads the stack at $00:1FF3, before the next JSL can overwrite the PC.
The game still has $09CE=$FF. The handler reads the controllers, returns
to the interrupted task, and its later acknowledgement consumes that post.
X, the camera and the two shots do not get an extra turn at 734.

The [CPU control](../../tools/parity/x3_task_work.py) starts with the
initial WRAM and suspended menu call stack. It runs the original scheduler
and movie inputs with ready ports and one ordinary grant per display. All
7,680 low-WRAM bytes outside the two stack pages match the reference on
every display from 0 through 732. At 733 only $30–31, $E4, $E9–EC and
$09CE disagree. The control has already returned to idle. At 734 it
advances X and reaches 493632 in the second shot instead of 492592.

The [managed clock](../../XSharp.Tests/X3TaskClockCaptureTests.cs)
has two starting conditions. The isolated control takes the first player
update at $00:9987 as its origin. The [saved-state test](../../XSharp.Tests/X3PauseReturnTests.cs)
predicts that same entry at tick 6,691,283,446 (display 13, V234 H650 in
master clocks), then passes the running clock to the same 802 tasks.
The CPU probe supplies the work
through the actor and camera passes, live slot contents and event links.
The clock then computes incoming events, meters, list order, CX4 work,
polling, interrupts, DMA and the next task fetch. No measured poll count,
hold flag or later phase drives that calculation.

| Work from the actual startup state | 722 | 733 |
| --- | ---: | ---: |
| Intrinsic CPU clocks from $9987 to $9C54 | 253,544 | 278,306 |
| Intrinsic CPU clocks from $9C54 to the last poll with ports ready | 45,384 | 46,526 |
| Of which meter work | 14,326 | 14,326 |
| Submissions | 14 | 14 |
| OAM entries examined and accepted, with 16 reserved | 54 | 63 |
| CX4 device cycles | 7,948 | 8,899 |
| Unsuccessful polls at $26B6 / $26D8 / $26E5 | 0 / 13 / 117 | 0 / 5 / 134 |
| Bytes transferred in preceding normal post | 640 | 544 |
| Bytes transferred in next normal post | 800 | 1,920 |

The table counts unsuccessful reads. Including each successful read,
the three loops have 1 / 14 / 118 visits at 722 and 1 / 6 / 135 at 733.
At $7E:26E5 the observer sees 118 visits before the display boundary
and 17 after it. The last of those 17 succeeds. At 789 the split falls
inside the page loop (5 + 1 visits), followed by 152 command reads.
At 827 all 7 page reads and 101 command reads precede the boundary.

The earlier [two-shot control](#two-shots-with-the-camera-and-actors-running)
began after a different room history. In the actual run the palette
controllers still occupy $1818 and $1838. The difference before $9C54
at 733 includes 5,816 more clocks before $DA08 and 2,648 more in the
small-effect pass. Both meter selectors $1F22 and $1F23 are zero. The
game builds both meters, with HP 21 of 22 and Frost Shield energy 25 of
28. At the measured $9C54 phase, setting just those two selectors to
two cuts the meter work to 1,250 clocks and the task advances. A transfer
queued for the next ordinary post cannot explain the interruption.

The clock predicts no blocked post through 732. At 733 the successful
read begins at tick 6,948,932,738. NMI is accepted on the RTL at
6,948,932,924 and the first vector instruction runs 62 clocks later.
The blocked handler takes 20 unsuccessful JOY reads. The next $9987
fetch is at 6,949,318,244 on display 735.

After that first prediction the **CPU reference** uses the observed
interrupt contexts to generate later actor inputs. It resumes the same
state without importing later WRAM. Two stores span the display sample.
At 756 the completed pointer store changes $1C–1D before vector entry.
At 827 the completed STZ clears $09CE. All other low-WRAM bytes outside
the stack pages agree through 828. The managed clock carries its original
phase over 802 tasks and predicts the 14 blocked posts and the next
fetch at 6,982,906,316 on 829. At 789 a longer command with no map
transfer saves $03:8DF0 again. At 827 the saved $00:8131 is already
past the STZ. The next task starts on 828.

This is a timing regression. The managed engine still needs its own
actor work and complete room state before applying this clock to
ordinary playback. The experiment supplies no pacing or state corrections.

### From the saved branch to the active scheduler

The [Waterbox reader](../../XSharp/Engine/Demos/BsnesCx4Waterbox.cs)
checks the saved $00:8106 fetch against the CPU registers, trailing
read on the thread stack and the relative CPU and secondary clocks.
The first pending branch has 16 master clocks left at tick 6,686,982,128.
A second admissible substep would leave 14. Missing pages, another
instruction, an incompatible stack or an inconsistent clock leave this
observation unset. Five other X3 recordings retain their independent
absolute clock without claiming this pending branch.

The [CPU exporter](../../tools/parity/x3_pause_work.py) uses the initial
WRAM, controller inputs and the suspended calls. It emits instructions,
transfer requests, sprite parameters and direct line counts. It records
a zero-distance branch using its condition flags because both paths
fetch the same next opcode. It never supplies a measured vector time,
HDMA stall length or retry count. The [pause clock](../../XSharpShared/Engine/Parity/X3PauseReturnClock.cs)
uses the bus steps to place refresh, channel zero DMA, channel seven
HDMA and CX4 status reads. An instruction without reviewed bus steps
cannot cross a line request.

The first vector at $7E:2000 arrives 110 clocks after H0. Channel seven
remains latched during the third task even when the owner is cleared.
Its 678 requests stall the three displays for 6,102, 6,216 and 6,196
clocks. Omitting the second line table changes the third stacked PC
and vector from $00:8103 at +108 to $00:8106 at +134. The three sprite
commands cost 3,180 device cycles each. Their respective page and
command reads are 14/49, 11/49 and 2/50 including the successful polls.
All 13 service, RTI and admission edges agree with the [independent
origin study](https://github.com/sharivan/XSharp/blob/a4860906f47ea5a27aed4ffcde4d1ad8818b205e/docs/parity/cloud-reviews/p02-frost-origin.md).
The [later independent carry](https://github.com/sharivan/XSharp/blob/b159815454fc8024287e7957277b9e14dc3d8a28/docs/parity/cloud-reviews/p02-frost-carry.md)
also obtains the 14 lost posts and the successful store at 827.
The independent predictor does not take suspended PCs from the capture.
Our CPU comparison still uses the observed interrupt positions for
the later actor inputs as described above.

The [completed independent run](https://github.com/sharivan/XSharp/blob/48c3816ec92a4112b237ead7a7f55c678edf65b3/docs/parity/cloud-reviews/p02-frost-complete.md)
counts 5,515 interrupts, 5,494 admissions and 5,482 player calls.
The 12 early admissions cover the pause, and 21 later displays lose
their post. All 37 HP recovery visits are genuine player calls.
Selecting them with the previous sample's flags at $1F25–2B includes
the release but excludes the contact. The two active blink sequences
at 764–768 and 4364–4368 start in opposite phases. They continue
while charge is held. The [shield-mode control](https://github.com/sharivan/XSharp/blob/e2e9a266b98cfa75fb1ecf68079dde4bacb8de6e/docs/parity/cloud-reviews/engine-replies.md)
preserves eight contacts but changes the stacked PC at 2911 and 3985.
The first altered window agrees again at 3166. A stack difference
remains after the second. Equal contacts or hold counts alone cannot
certify the shield mode.

Run the existing private export with `--work` in a fresh directory.
Set `XSHARP_TEST_X3_CLOCK` to that directory, `XSHARP_TEST_ROM_X3` to
the authorized image and `XSHARP_TEST_MOVIES` to the movie folder.
The saved-state test additionally reads the private `pause.jsonl` and
the embedded startup state. Older exports still support the isolated
control. With local resources present the combined X2/X3 clock and
corridor tests passed 58 of 58, including both origins and all three
HDMA displays. The Python pause and task controls passed nine of nine.
The repeated export at that revision reproduced the pause input byte
for byte. Splitting the absolute JSR into six bus cycles later changed
the representation of 49 calls. All 13 work totals and event offsets
in clocks stayed identical.
No emulator resources or raw observations are bundled here.

### Continue to the last recorded input

The short export still stops at 828. Add `--complete-frost` to the
`--all-x3 --work` command below to continue the same CPU state after
the first corridor. Use a fresh private destination for each run.
The [long tests](../../XSharp.Tests/X3TaskClockCaptureTests.cs) read
`continuous.jsonl`, `continuation.jsonl` and the final work item in
`terminal.jsonl`. The export checks all later low-WRAM observations
outside the stack pages, including the display between each interrupted
pass and its return. It uses the recorded vector sites to suspend the
original CPU for generating later actor work. The managed admission
clock receives the preceding work and the initial phase. It must find
the interrupted instruction, discarded post and subsequent controller
sample itself.

There are 5,481 ordinary player work items with a following input.
After the first fourteen discarded posts, the next seven are at
2904, 2910, 2916, 3984, 4011, 4336 and 4354. The 21 blocked handlers
make 607 busy reads in total. At the next normal interrupt the saved
PCs break down as follows.

| Saved PC | Returns |
| --- | ---: |
| `$00:8103` | 2,478 |
| `$00:8106` | 3,002 |
| `$00:8131` | 1 |

Input 5515 has its own terminal acknowledgement. VBlank H0 is at
master clock 8,657,498,252. NMI is accepted at H26. Entry takes 62 clocks.
The 32-clock jump reaches `$7E:2000` at H120. The post is admitted at
+12,356. The game resumes at `$00:9987` after 514 CPU clocks
and a 40-clock refresh.
Camera work begins at +93,378, and the store to
`$09CE` completes at +125,474. Stop the clock at this store. The
recording supplies no next controller sample or following interrupt.

The [recovery receipt](x23-movies/health-recovery.csv) contains 47
checkpoints. The long control also counts the 37 recovery calls across
all 5,482 player work items and compares both charge-blink windows.
Read the previous restriction latch to classify the current player
call. For an ordinary enemy such as the Gravity Well platform, the
current restriction latch selects the restricted scan later in the
same update.

The optional test is a CPU timing comparison. It still needs the
original actor work. Ordinary playback cannot use measured suspension
sites, scripted holds or later actor memory to establish scene parity.

### Independent research cross-check

The [paired review at 383e0e80](https://github.com/sharivan/XSharp/blob/383e0e80b20363e56f21c221a10a404d84e19ec9/docs/parity/cloud-reviews/p02-frost-interrupt.md)
compares normal playback and individual advances. At the same $7E:2000
callback all seven entries in its table match this separate normal run
for saved PC and P, X, S, V/H, post, descriptor cursor and tile cursor.
The jump from the vector to this callback takes 32 clocks. Displays 784
and 788 interrupt the lists at $03:8FA7 and $03:8FDF. At 2911 and 4012
the CPU has already returned from the command and holds at $00:817F.
At 828 it has reached $00:8131 and the post is clear.

The [actor breakdown](https://github.com/sharivan/XSharp/blob/383e0e80b20363e56f21c221a10a404d84e19ec9/docs/parity/native-x3-frost-post/README.md)
also gives 324,832 intrinsic clocks from $9987 to the first $26E5 read
at 733, agreeing with 278,306 + 46,526 here. Its independent controls
isolate a 2,340-clock saving from removing the two palette owners.
Other effects and earlier work still contribute to the corridor gap.
The [five item transactions](https://github.com/sharivan/XSharp/blob/383e0e80b20363e56f21c221a10a404d84e19ec9/docs/parity/native-x3-frost-items/README.md)
account for 37 active player visits to action $18. The first award
after contact at 763 is on 767 and the player is free on 769. This
item hold runs while gameplay counters advance.

The [independent Frost survey at 2820f317](https://github.com/sharivan/XSharp/blob/2820f317e956a8e6214411304ac525df4fa360d0/docs/parity/cloud-reviews/p02-frost-list-interrupts.md)
matches all 22 local decisions at $7E:2000. The callbacks have the
same V/H, tick, S, stacked PC and P, X, Y and post. RTI fetches match,
as do the busy retries for the 21 held posts. The vector in the local
task inputs is $00:1FF3. It is 62 usable clocks after acceptance and
32 before $7E:2000. The two callback sites account for the difference
between 62 and 94.

The [170-task list control](https://github.com/sharivan/XSharp/blob/a780755a290b3587903ddff923f59fbadc18a7c0/docs/parity/cloud-reviews/p02-frost-engine.md)
starts at $03:8DAE with the observed phase for each list. This checks
the return cost separately from the earlier actor and meter producers.
The resident model matches both read counts and the two return clocks
on all 170 tasks, with 2,816 submissions. The last task of each of
five windows lacks the next observation and is excluded.
Forcing both CX4 pages absent at the same entry as the resident test
changes the decision at 827 from $00:8131 to $03:8DF0. The next
task is then 357,184 clocks late. The control keeps the same sprite
submissions and controller sequence. Treating every command as a
fresh cache would turn the successful acknowledgement into a hold.


### Verification on Linux

All six fresh runs matched the recorded player and WRAM hashes across
11,455 samples. The observer checked 38 interrupt vectors, including two
controls where the task advances. Each launch logged one Waterbox hash
warning and two X11 BadMatch warnings. The memory checks passed, and
this run makes no claim about the display output. The focused Python
suite passed 78 tests. The isolated .NET clock and corridor suite passed
34 tests with the private workload present and no skips, including the
absolute-clock check and the negative CX4 cache control.

### Current packaged run

The fresh unassisted packaged trace starts from the initial state.
X and the moving camera remain aligned through display 733. Both
sides have X at 1888 + 141/256 there. The native game retains that
coordinate for 734. The engine advances by 376/256 to 1890 + 5/256.
The earlier loss of the controller reading at 350 has been resolved.
The first nine recovery visits now all report HEALTH_HOLD, followed
by POST_DASH on 359. The later dispatcher discrepancy begins before
the HP values first diverge.

At the second contact the missed admissions after 733, 756 and 761
have already changed the sequence of controller inputs. The managed
countdown also lasts five player visits, but it starts two displays
early. HP reaches 22 on display 765 instead of 767. Altering the item's
clock would disturb the first contact and leave the post error intact.
These comparisons use the original display indices throughout.

| HEALTH_HOLD in the original | Managed runs in chronological order |
| --- | --- |
| 350–358 | 350–358 |
| 764–768 | 762–766 |
| 3963–3971 | 4025–4033 |
| 4036–4044 | 4335–4351 |
| 4364–4368 | — |

This lists the two sequences independently. There are five native runs
over 37 displays and four managed runs over 40. The later actor paths
have diverged. Matching later runs to particular item owners requires
an independent check of their spawn, weapon hits and pickup history.

Across all 5,516 observations position, RNG, task and logic counters
each agree 734 times and differ 4,782 times. Camera first differs at
734 and velocity at 795. The dispatcher family agrees 5,260 times,
differs 240 times starting at 762, and lacks a reading 16 times
starting at 1120. Image and image timer each lack three readings
starting at 3170. Their first differences are at 736 and 734
respectively. Unread states remain open.

The [independent timing check at 4fbb7744](https://github.com/sharivan/XSharp/blob/4fbb7744ce28ce5d7c8aa76d6576c630b0d6a817/docs/parity/cloud-reviews/p02-frost-clock.md)
also predicts the $03:8DF0 holds at 733 and 789, the advance at 827
and the $00:817F holds at 2910 and 4011. It starts six short spans at
separate phases and checks 39 complete low-WRAM observations. That
covers the late returns independently of the earlier continuous test.

### Determining which emitter is still active

The [Catfish cross-check at 3cd30470](https://github.com/sharivan/XSharp/blob/3cd3047018fdf3f76c8bc5cf2d22927de464e26a/docs/parity/cloud-reviews/p04-catfish-interrupts.md)
and the normal-speed observations here agree on all 16 decisions.
The callbacks at $7E:2000 match in V/H, master clock, stacked PC
and P, X and Y, S and $09CE. The RTI clocks also match. At all 15
blocked posts, counting $7E:25DC fetches before RTI gives the published
number of busy reads plus one successful read. The advance after 832
is a normal post with the final clear already complete.

The survey's inner return word at $0132–0133 is live only when the
interrupted call still owns that stack space. At the three Catfish
boundaries below S is already $0133 before stacking. The earlier
observation still contains the previous emitter's return address.

| Recording and task | Saved PC | X | Meaning |
| --- | --- | --- | --- |
| Opening 880 | $03:8F2C | $0D98 | The inner call has returned and the next list is being tested |
| Climb 238 | $03:8F67 | $0B28 | The next fixed-slot draw test precedes loading X |
| Climb 241 | $03:8F6C | $0AE8 | X has changed and the JSR has yet to push its return |

The same distinction applies to Frost 777. Inside the emitter, X can
also be a directory index. From the instruction after TAX at $03:8FB0
through the PLX at $03:8FBD the actor pointer is the saved word at
$0130. At Frost 756 and 4336 this gives $0D98 and $18F8, respectively.
A PHX that finishes across the sample can leave the old stack bytes
behind at the earlier observation. Before TAX the register itself
therefore remains the source, including at Frost 783 and 3984.

The [handler regression](../../XSharp.Tests/X3TaskClockCaptureTests.cs)
checks all 36 blocked posts in Frost and both Catfish recordings. It
compares 19 suspended calls by caller, inner return, slot and event
and requires the other 17 to have no suspended call. It also compares
each busy-read count and the RTI fetch after accounting for refresh.
The focused rerun passed 20 CPU and observer tests and all 33 isolated
managed tests with the private inputs present.

## What the existing samples show

The [December 27 measurement](handoff-2026-12-27/metrics.csv) has 5,516
observations including frame zero. Position, camera, RNG, the logic and
task counters, the image timer, the charge clock and the charge palette
timer first differ at 734. The image changes at 736, charge phase at 743,
HP at 765 and velocity at 795. Controller family first lacks an observation
at 350 and first differs at 793. These are the original measurements.

The [task receipt](x23-movies/task-boundaries.csv) names the earlier
sample. The next task counter independently identifies the hold.

| Earlier sample | Work in progress | Next observation |
| --- | --- | --- |
| Frost 733 and 789 | Command zero, return word $8DEF in bank $03 | Hold |
| Frost 827 and Catfish opening 832 | Task zero saved | Advance |
| Frost 2910 and 4011 | Task zero saved | Hold |
| Catfish opening 537 | List return $8DE2/$8F22, slot $0D58 | Hold |
| Catfish opening 877 and climb 154 and 160 | Command zero | Hold |

The [ordinary shot](x23-movies/projectiles.csv) launched at 583 in slot 1
has X values 491552, 492592, 492592 and 493632 in 1/256 pixels at 732–735.
Its stored horizontal speed remains 1024. The image is 20, 21, 21, 21.
The [charged shield](x23-movies/charged-shield.csv) launched at 2760 has
timer 255, 254, 254, 253 at 2909–2912. The repeated visits leave the
weapon state in place. Adjusting projectile speed would affect both moving
neighbors.

Across [six movies](x23-movies/clock-summary.csv), 36 of the 73 repeated
tasks follow player dispatch. The 38 pending posts after dispatch contain
11 command calls, 23 other sprite visits and four saved tasks. The last
group splits evenly between holds and advances. The [work checks](../../tools/parity/test_x3_frame_work.py)
also distinguish 722 from 733 despite two columns, a $110 transfer cursor,
14 candidates in the same type order, speed 376 and the same buttons.
The hold following 789 needs no map transfer.

## Where the interrupt lands

At 733 the [sprite builder](native-code/x3/x3-shared-00dd55.md) has
called the [CX4 wrapper](native-code/x3/x3-service-7e26a0.md).
The successful $7E:26E5 poll, mask, untaken branch, shadow reload and
$4200 restore cost 142 CPU master clocks. NMI is disabled through the
store. An edge already pending at restoration can be accepted on the
44-clock RTL. The [following stack observation](../../tools/parity/test_x3_nmi_context.py)
supported the inference of PC $03:8DF0, S=$0134, A=$00B1, X=1, Y=0 and P=$B5.
The JSL to the [empty consumer](native-code/x3/x3-shared-05a216.md)
reused the PC bytes with $03:8DF3. Returning from that consumer would
instead leave A low zero and Z set.

At 2911 and 4012 the saved PC itself is $00:817F, with A=S=$0138. The
[scheduler](native-code/x3/x3-boot-scheduler.md) has stored the descriptor
and stack but has yet to clear the pending byte. $09CE still inhibits both
transfer paths of the [ordinary NMI](native-code/x3/x3-interrupts.md).
The handler increments $09CF, posts $FF and polls both controllers.
The later STZ at $00:812E clears that post before another pass can use it.
If the interrupt is accepted **on** the STZ, the write finishes before
vectoring and the normal transfer path sees the cleared byte.

[The bounded clock](../../XSharpShared/Engine/Parity/X3TaskReturnClock.cs)
starts with an independently supplied CPU phase at the successful final
poll or at $00:998C with the caller's current stack pointer. It takes
1,046 intrinsic clocks from the poll to $00:998C on the empty-consumer,
no-copy, no-extra-command, [active return](native-code/x3/x3-additional-checkpoints-12.md).
From $00:998C it takes 316 clocks through the stack write and 1,628 through
the acknowledgement with five inactive intervening descriptors. Counts
exclude DRAM refresh, vectoring, handler work and implied-cycle replacement.
The scan stops before starting or resuming another task. The final
descriptor is read only after acknowledgement.

The synthetic BSNES NTSC controls sweep even horizontal phases. From
line 224 H1192 the successful command poll reaches the RTL interrupt.
At H1190 the JSL is already complete at acceptance. From $00:998C at
line 224 H1062–1096 the return PC is $00:817F. A start on line 223 H1104
takes the interrupt before the STZ and H1102 takes it on the STZ. These
phases are synthetic. The December 29 measurements above establish the
successful poll and entry into the interrupt. The clock assumes IRQ
masked and no HDMA. It models the blocked
NMI including both pad histories and RTI.

## From the sprite lists to the command

The [submission clock](../../XSharpShared/Engine/Parity/X3SpriteListClock.cs)
can now start at $03:8DAE, after the three setup calls in the
[sprite builder](native-code/x3/x3-actor-hanging-rock.md). Its inputs are
the beam phase, live low WRAM, transfer sizes and the CX4 status waits.
It follows the camera and reservation writes, six lists, four fixed
layers and the command through the acknowledgement and the next task.
The supplied clock advances in place. The code never reads a movie name,
sample number or a recorded hold.

The [CPU controls](../../tools/parity/test_x3_sprite_list_work.py) retain
writes to the CX4 aperture and check the emitted coordinates, attributes,
stack words and the source pointer. The queues at $0700..087F contain
word pointers. Even a removed slot or a duplicate pointer is submitted
once per reservation. Between the two groups of three queues, the body,
boots and arms check both ownership and a nonzero draw byte. X only
checks the draw byte. The 23 recorded caller and emitter pairs all occur
with the indicated slots when exercised separately.

| Work before the successful completion poll | Intrinsic master clocks |
| --- | ---: |
| Empty lists, unowned armor, hidden player, ports ready | 2,550 |
| Each reserved pointer | +1,996 |
| Each owned but hidden armor part | +48 |
| Each visible armor part with an owner | +1,828 |
| Visible player | +1,756 |
| Six pointers and all four visible layers, ports ready | 21,766 |
| Each busy read in any of the three polling loops | +78 |

A delay at $7E:26B6 can lead to an interrupt inside the
wrapper. The two later loops execute with NMI disabled. They can lead
to the same elapsed time but a different saved PC. The model requires
ordinary task zero, no HDMA, at most 32 pointers per queue and no output
overlapping the header at $6620. The bounded path accepts up to 512 busy
reads before masking and 512 more across the two masked loops.

The [managed controls](../../XSharp.Tests/X3SpriteListClockTests.cs)
exercise interrupts at the record entry, the two nested saves, the
return and the command. In one synthetic layout the lift is entry 1
of 3 at $0802 and record 10 of 12, counting from zero. Five earlier
dust entries and the four fixed layers are followed by a pointer
before the lift. With four, five or six dust entries the CPU needs
19,744, 21,740 or 23,736 clocks to reach $03:8FA5 inside the lift.
After the interrupt the remaining path costs 4,018 clocks to the poll
in each case. The different starting phases in this test illustrate why
the recorded return words alone cannot supply the phase at Frost 733.
The meter calls below cover setup with no boss bar. The Linux run
also checks the live CX4 polling loops.

## Incoming columns and the meter calls

The [camera event clock](../../XSharpShared/Engine/Parity/X3EventClock.cs)
can begin at $00:9C54 after the actor and camera passes. It uses the
ordered stage directory, live link flags and the low WRAM slot headers.
It checks the entering horizontal band when a 32-pixel boundary is crossed,
then ten bands on any vertical movement. A successful search marks the
placement before a possible second visit on a diagonal. A failed search
leaves the marker available. The allocator tests **both** status bytes.
A slot with a zero first byte can therefore be unavailable. On reuse,
the sprite pass reads the new actor even through an old reservation.

[The original CPU test](../../tools/parity/test_x3_event_work.py)
builds the Catfish directory at $00:DD75. The [managed test](../../XSharp.Tests/X3EventClockTests.cs)
uses the 151 entries in the shipped level. The tests cover 34 starting
states, 15 successful placements across four pools and 280 distinct
interrupt edges through $00:DD59. They include map wrap, an exhausted
pool, retained markers, the pause gates and the stacked return address.
Opening a menu or admitting a second display edge is outside this path.

The [shot table](x23-movies/projectiles.csv) stores the camera used by
the weapon pass. The next row provides the position after camera follow.
The first four controls use those coordinates with two occupied records
in each pool. The available slots and link flags are controlled inputs.

| Sample | Horizontal camera | Event column | Work from $9C54 to $DD59 |
| --- | --- | --- | ---: |
| 711 | 1726 to 1728 | $3E, marker 63, Earth Commander at (2000, 1104) | 4,692 |
| 722 | 1742 to 1744 | No column | 1,140 |
| 733 | 1759 to 1760 | $3F, empty | 2,282 |
| 756 | 1791 to 1794 | $40, empty | 2,282 |

A second control holds the two map strips, 13 queue pointers, fixed player,
meter inputs, status reads and scheduler descriptors equal. The successful
command poll is 32,644 clocks after entry for 722 and 33,786 for 733.
A post can be lost with just this difference. However, at the earliest
even edge that allows 722 to advance, 733 has already entered the
scheduler. The first such edge is 2,638 clocks after the earlier poll.
The last eligible sample on the command RTL is 178 clocks after its poll.
Even with the extra 1,142 clocks the later update needs at least
**1,318 more clocks** to reach the inferred command interruption under
these conditions. The adjacent two-clock tests bracket both limits.
Sixteen additional busy reads fall short and seventeen suffice in that
control. This does not measure a device wait in the movie.

The [meter clock](../../XSharpShared/Engine/Parity/X3MeterClock.cs)
can also start at $00:DD59. It follows the player, Ride Armor and weapon
meter states through $03:8DAE with no active boss bar. It checks setup,
refresh, hidden bars, clamping, reservation bytes and the returned dirty
bits. The [72 original states](../../tools/parity/test_x3_meter_work.py)
and [385 interrupt edges](../../XSharp.Tests/X3MeterClockTests.cs)
include Frost Shield selector $0E, health 21 of 22 and energy 23 of 28.
With the same amounts a clean pair costs 1,250 clocks and two refresh
requests cost 5,138. At line 218 H0 only the latter loses the next post
in the isolated one-player control. The test supplies both dirty bits.

## Two shots with the camera and actors running

[The corridor probe](../../tools/parity/test_x3_frost_corridor.py)
starts at the first launch with the previous subpixels, the arm and leg
upgrades, 21 of 22 HP, the two current meters and the Catfish directory.
It loads both maps, applies the forward transition at placement 35 and
keeps the room between locks $12 and $16. It taps Shoot, releases for
nine updates, holds Shoot from update 10 and adds Right from update 34.
Each task runs from $9987 through the ordinary handler to the next $9987.
This control assumes one normal post per update, ready ports and no HDMA.
It does not consult the observed holds or reset the actors on each pass.

The native run matches the previous camera coordinates and all twelve
projectile fields on 147 rows in the first slot and 151 rows in the second
through sample 733. At 734 it already reaches 493632, the position observed
at 735. The extra update is a deliberate negative control.

[The offscreen platform](../../XSharp.Tests/X3GravityWellPlatformImportTests.cs)
occupies $0D18 at the start of both Frost Shield and Tornado Fang.
The probe initializes this ordinary $37 owner at (1080,896) through
$01:CBA9. Removing it leaves the two shots, camera, sprite counts and
transfers unchanged at both crossings. It saves 4,446 clocks on each
of those visits and moves the Earth Commander from $0D98 to $0D58.
Only the first location agrees with the later return at 756. The test
does not establish the exact animation timer at the start. The
[actor reader](../../tools/parity/movie_scene_actors_x3.py) now measures
the hidden deck's position and velocity independently of effect $37.

The [task rows](../../XSharp.Tests/Fixtures/Armor/x3-frost-tasks.csv)
cover 26 consecutive updates starting at index 137 after the launch.
Their [310 records](../../XSharp.Tests/Fixtures/Armor/x3-frost-records.csv)
contain only the inputs needed to recheck order and command timing.
The native check executes page zero on the data the CPU actually wrote.
The [managed check](../../XSharp.Tests/X3FrostCorridorTests.cs) uses
the packaged event directory, six lists, both upgrades and the player.
It measures the sprite components from the source image and checks
cost, OAM use, transfer count and byte total independently.

| Work | 722 | 733 |
| --- | ---: | ---: |
| CPU from $9987 to $9C54 | 250,816 | 269,842 |
| CPU from $9C54 to final LDA, immediately ready | 32,308 | 33,450 |
| Submitted actors | 14 | 14 |
| Examined and accepted OAM entries, with 16 reserved | 56 | 55 |
| CX4 device cycles | 8,156 | 8,049 |
| Bytes in preceding normal post | 640 | 640 |
| Bytes queued for next normal post | 800 | 1,824 |

Of the 20,168 extra intrinsic CPU clocks, 19,026 precede the event scan.
The extra 1,024 bytes are two player graphics transfers **after**
acknowledgement. Charging them to the preceding handler would move the
edge in the wrong update.

### Delay before the next post

The [shared device model](../../XSharpShared/Engine/Parity/Cx4DeviceTiming.cs)
uses the [same NTSC synchronization rule as X2](x2-graphics-interrupt-clock.md#measuring-command-zero).
Starting with an idle device, it checks the two cache choices separately
and samples status four clocks before the end of each long load. Tests
compare the same BRL phase in the two games, including both sides of
a strobe boundary. A caller can still provide busy-read counts instead.
The single-post path rejects excessively long masked waits.

Start the control at a neutral yield, then carry the same physical clock
through all 26 prefixes, camera events, meter calls, sprite submissions,
DMA and controller polls. Use only the measured CPU prefix for each
task before $9C54. The remaining CPU budget at acknowledgement is positive
in all four residency controls.

| Resident pages | 722 spare clocks | 733 spare clocks |
| --- | ---: | ---: |
| Both | 37,040 | 17,200 |
| Only one, either way | 35,734 | 15,854 |
| Neither | 34,432 | 14,548 |

In a separate phase sweep with both pages resident, giving the later
pass 43,922 clocks at $9C54 reaches the inferred $03:8DF0 return.
Two more clocks place the interrupt at $00:817F. The corresponding
values with neither page resident are 46,570 and 46,572. The chained
control has 63,464 clocks available in those two cases. A lost post
by itself does not identify the call interrupted.

These controlled estimates for a populated room omit the initial RNG,
previous slot contents, prior palette work and other active actors.
The December 29 measurement above starts with the recording's actual
state. No measured delay or frame-specific exception is inserted into
gameplay.

## From the acknowledgement to the next task

[The continuation](../../XSharpShared/Engine/Parity/X3TaskResumeClock.cs)
now follows both entry points through the next fetch at $00:9987. A
post lost before $00:812E consumes its controller edges. A normal
interrupt after the clear preserves the accumulator across RTI, so
an interrupted load can require one more empty poll. The caller
provides the two JOY samples separately. The clock checks the intervening
descriptors and includes OAM, palette, descriptor, inline and high
WRAM uploads. Unresolved port acknowledgements, other runnable tasks
and HDMA require more context.

[Camera work](../../XSharpShared/Engine/Parity/X3CameraStripClock.cs)
also keeps the individual payloads. For a row at starting column 15,
eighteen cells split as 1, 16 and 1. Each span needs headers for both
halves. The resulting cursor is $A8 instead of the two-span $A0.
The tests compare both the command lengths and the cost of issuing them.

## Weapon state at a held post

[The original CPU control](../../tools/parity/test_x3_frost_task_boundary.py)
starts with the published launcher and two vacant slot fractions. Each
pass includes $00:D973, which clears the prior $1F1E request. Starting
at the later player entry would reject shot two at $04:A424. With
graphics resident at $1F64, 147 records from the first shot and 153
from the second match the 12 weapon fields, including contact gates,
draw state, phase and stored speeds. A separate cold start clears the
gate on the second upload.

The CPU enters the command interrupt with both slots populated.
From $03:8DF0 to the new poll, all 192 player bytes and both 64-byte
weapon records stay unchanged. The next normal post advances the
second shot by 1,040 subpixels. A separate charged release reaches 254
on its own timer. Interrupting at $00:817F preserves 254 until the next
post decrements it to 253. Interrupting after the clear at $00:8131
reaches the same state with one fewer display in both controls.

These probes control the entry point, launch inputs and camera. They
do not reconstruct the entire earlier scene, the first shot's later
contacts or the instant at which the hardware interrupts the movie.
The managed return tests use synthetic beam phases. Neither test drives
the engine from recorded hold bits.

## Earlier controller gap

[HP samples](x23-movies/health-recovery.csv) show contact at 349 with
19 HP, awards at 353 and 357, release after the player visit at 358 and
the first free visit at 359. The five windows starting at 349, 763, 3962,
4035 and 4363 contain 37 candidate held visits including releases.
The published controller metric has 53 unavailable observations. The
overlap requires a new native and managed comparison.

[The item routine](native-code/x3/x3-sub-tanks.md) checks zero HP before
each countdown, selects release for the next item visit on abort and
clamps a due award to capacity before notifying and spending one point.
The [CPU probe](../../tools/parity/test_x3_health_command.py) covers HP at
and above capacity. Before the fix a zero injected on the due visit could
revive X, an early abort waited for the next award, and 17 HP with capacity
16 remained 17. These injection controls isolate the native rule.

Ordinary HP and [Heart Tank](native-code/x3/x3-life-cycle.md) use
[$04:D0E8 and $04:D130](native-code/x3/x3-boss-door.md). The
[player service](native-code/x3/x3-player-states.md) calls the
[charge palette clock](native-code/x3/x3-service-04b6d6.md) before action
admission. A visible charge must still advance during $18. Release queues
the saved action. An interrupted fall resumes at $08/00. Before the fix
the ordinary HP control retained palette timer 2 instead of 1 and resumed
with Y velocity 5.25 instead of 0.25. The existing Heart Tank controls
exercise both held and released shot input.

The trace adds an optional healthHold observation specific to the refill
callbacks. Saved callbacks keep the captured amount and the same timer
fields. The first timer at one belongs to contact. Later timers at one
can follow a due award. The native comparison requires a unique HP item,
matching gates, latch, countdown and release request. Ammo, unrelated
freezes and an old trace without this signal cannot establish ownership.

## Absolute JSR at a transfer request, 29 December

An absolute `JSR` in the measured slow memory reads its opcode and
both operand bytes before the idle cycle and the two stack writes.
The six bus intervals cost 8, 8, 8, 6, 8 and 8 master clocks. A halt
after the third interval sees 24 clocks and a six-clock bus step
ahead. Moving the idle earlier gives 22 and eight despite the same
46-clock total. The previous pause planner treated the call as one
indivisible interval. `test_x3_pause_work.py` now checks the split,
the incompatible total and the separate indexed JSR and long call.

The [Catfish climb comparison](https://github.com/sharivan/XSharp/commit/08c35a228d1a4725aa40cc5e5677e7ddd48f7ef4)
on the shared research branch found 1,178 altered callback times out
of 9,403 on displays 968 through 972 with the early idle. Low WRAM
was identical. This is a timing control for the same CPU path. It
does not imply a one-display delay in the engine or change a complete
instruction sum during a Frost Shield pause with HDMA disabled.

## Reproduction and remaining checks

Run with XSHARP_MUTE_AUDIO=1. The [return tests](../../XSharp.Tests/X3TaskReturnClockTests.cs)
cover both sides of the saved stack and acknowledgement, intervening
descriptors, controller gating, invalid pad words and rejected contexts.
The [HP tests](../../XSharp.Tests/X3RecoveryTimingTests.cs),
[wake tests](../../XSharp.Tests/X3HeartTankWakeTests.cs) and
[trace tests](../../XSharp.Tests/MovieSceneTraceTests.cs) check both
weapon orders, callback and countdown round trips, early cap, abort,
release, pose, motion and profile isolation.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
python3 -B tools/parity/linux_x3_task_clock.py "$XSHARP_TEST_X3_CAPTURES" --all-x3 \
    --capture --emulator "$EMUHAWK" --movies "$XSHARP_TEST_MOVIES" \
    --rom "$XSHARP_TEST_ROM_X3" --cx4 "$XSHARP_TEST_CX4" --work "$XSHARP_TEST_X3_CLOCK"
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3TaskClockCapture|FullyQualifiedName~X3TaskReturnClock|FullyQualifiedName~X3TaskResumeClock|FullyQualifiedName~X3CameraStrip|FullyQualifiedName~X3EventClock|FullyQualifiedName~X3FrostCorridor|FullyQualifiedName~X2Cx4SpriteWork|FullyQualifiedName~X2SpriteCommandClock|FullyQualifiedName~X3MeterClock|FullyQualifiedName~X3SpriteListClock|FullyQualifiedName~PlayerWeaponSchedulingTests|FullyQualifiedName~X3HealthRecovery|FullyQualifiedName~X3HeartTank|FullyQualifiedName~MovieSceneTraceTests|FullyQualifiedName~FrostShield|FullyQualifiedName~X3MovieProjectile'
(cd tools/parity && python3 -B -m unittest test_linux_x3_task_clock test_movie_scene_controller_x3 test_x3_clock_summary test_x3_nmi_context test_x3_health_command test_x3_frame_work test_x3_task_resume test_x3_frost_task_boundary test_x3_frost_corridor test_movie_scene_actors_x3 test_x3_sprite_list_work test_x3_meter_work test_x3_event_work)
```

Use fresh private capture and work folders outside Git. The optional
handler test needs the X3 USA image and a local `handlers.jsonl`
alongside the existing task inputs for each of the three recordings.
To regenerate the derived inputs from verified captures, choose a
fresh `XSHARP_TEST_X3_CLOCK` directory outside Git and run

```sh
python3 -B tools/parity/linux_x3_task_clock.py "$XSHARP_TEST_X3_CAPTURES" --all-x3 --work "$XSHARP_TEST_X3_CLOCK"
```

The handlers are expectations only. The clock receives the task
inputs without reading the saved return or observed retry count. The observer
runs the six recordings in Linux BizHawk 2.11, BSNESv115+, at 100% with no
frame skip or sound. Only the three with task boundaries receive extra
CPU hooks. With existing verified
captures, omit the options from `--capture` through `--cx4`. The broader
tests also read the other three X3 WRAM streams produced by the
[ordinary observer](../../tools/parity/linux_wram_reference.py). The
Windows graphical runner is separate. Compare before and after each
held post including 2910–2912, 4011–4012 and both Catfish controls.
Keep the scene verification open until ordinary engine playback accounts
for each actor, command, interrupt path and display configuration.
Full parity still requires frame zero and every input, all player, camera
and entity states including invisible and logical actors, animation,
layers and order within each layer.

## Small effects during a health award

The restricted walker at `$00:DB34` accepts negative small-object
headers even when the ordinary stage update is suspended. The ice
pieces (`$37`, header `$88`) still integrate on contact and through the
interior of the hold. The ground spark (`$0B/01`, header `$81`) sees
the previous dash at contact, then action `$18` on the next visit.
New dust (`$31`) waits for the regular pass. On release the normal
walker owns the visit, so a piece must move only once. A generic
freeze or a host without original slots does not enter this path.

The receiver in [X3RestrictedEffectTests](../../XSharp.Tests/X3RestrictedEffectTests.cs)
uses the existing [fragment fixture](x23-movies/frost-fragments.csv)
from age zero. On the first restricted pass the previous engine left
a piece at (1967.5, 1217.28125) instead of (1968.5, 1223.65625).
The test now compares 263 occupied records over 68 visits including
the last unrestricted visit before contact, all nine restricted visits
and release. It checks motion, visible and invisible submissions, image,
slot retirement, the stationary camera and player, and the resulting HP.
Separate controls cover active and pending sparks and dust, an unrelated
freeze, and custom scheduling.

The independent `bde03377` study on the research branch
(`docs/parity/cloud-reviews/b167-x3-tail.md`) traced one slot across
owners. Suppressing the ice pass at 349–357 changes the retained Y
fraction at 468 from 176 to 240. The later vertical edge at 4190
accepts an increase of 47 subpixels and rejects 48. That lost movement
changes the retained X fraction by 128. At 5451 the horizontal edge
rejects an increase of 63 and accepts 64, extending the piece to 5452
under the altered history. Those are controlled CPU and projection
observations with two supplied inputs at 5032. The focused regression
does not replay those later owners, establish continuous interrupt
timing at 733–734 or compare every actor and layer in the movie.

## Ordinary camera work before the event scan

The ordinary task now isolates both camera calls from the measured
prefix. [The exporter](../../tools/parity/x3_task_work.py) saves the
two camera records and the current and prior player coordinates before
`$00:DFC6`. The [C# model](../../XSharpShared/Engine/Parity/X3CameraVisitClock.cs)
predicts follow, clamping, the corresponding player correction,
secondary scroll, page handling and both strip builders. Each interval
ends at its own RTS. The caller still pays for the JSRs and the
intervening `$00:DD27` call. Transfer payload and CPU work are distinct.

The [synthetic calls](../../tools/parity/test_x3_camera_visit_work.py)
cover 76 inputs against the original program. In one control the strip
builders alone account for 61,258 master clocks. The primary and
secondary paths contribute another 3,842 and 1,510, giving 66,610.
The same pair of uploads can follow different camera paths. Unsupported
camera modes, forced rows and the fall into the player death service
are outside this model.

The private checks compare all 128 output bytes of the two camera
records, the player's corrected X and the recombined CPU prefix. The
final words and expected duration only enter the assertions. All 25
Frost Shield, eight Catfish Begin and eight Catfish Climb projections
agree with the prior visits. The table shows representative CPU master
clocks, excluding hardware stalls.

| Input | Camera | Other measured work | Prefix |
| --- | ---: | ---: | ---: |
| Frost 722 | 64,470 | 189,074 | 253,544 |
| Frost 732 | 8,638 | 202,162 | 210,800 |
| Frost 733 | 64,470 | 213,836 | 278,306 |
| Frost 735 | 8,638 | 202,228 | 210,866 |
| Frost 789 | 8,638 | 249,778 | 258,416 |
| Frost 827 | 64,470 | 212,414 | 276,884 |
| Catfish Begin 537 | 132,798 | 144,442 | 277,240 |
| Catfish Climb 154 | 63,976 | 212,842 | 276,818 |

The same camera cost occurs on both sides of the Frost boundary. A
controller return still depends on the incoming CPU phase, all the
other walkers and the interrupt path. In the packaged replay X and the
logic counter agree through 733 at the walk boundary. The original
holds X at 483,469 subpixels and counter 234 at 734. The host advances
to 483,845 and 235. This projection leaves the live scheduler open.
Older private inputs without a camera projection retain their measured
prefix. They cannot validate these two calls independently.

The existing private commands above also exercise this projection.
For the standalone camera inputs run

```sh
(cd tools/parity && python3 -B -m unittest test_x3_camera_visit_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3CameraVisitClock|FullyQualifiedName~X3CameraStripClock|FullyQualifiedName~X3TaskClockCapture'
```

## Charging the ordinary actor dispatcher

From `$00:D957` to `$00:DA3A`, the ordinary unfrozen path spends
2,070 CPU master clocks on its fixed work and 26,222 on the eight
empty walks. A nonempty slot adds 40 at the first five pools, 174 in
`$1818` and 114 in `$1D18` and `$0AE8`. The actor called by that
slot has its own cost. The projection records the activity test at each
visit since an earlier actor can change a later record in the same pass.

When `$1F35` is set, the calls at `$D9E7` and `$D9F4` replace the
earlier pair. The total is unchanged for the same eight masks. Frost
2904, 2910, 2916, 3984 and 4011 use this order. The two checks
can also admit two walks with distinct occupants, as shown below.
A skipped or stopped traversal retains measured dispatch work. Both
orders and all eight mask widths have independent controls from
the X3 USA program and the managed clock.

| Input | Actor dispatcher | Camera | Still measured | Prefix |
| --- | ---: | ---: | ---: | ---: |
| Frost 722 | 30,794 | 64,470 | 158,280 | 253,544 |
| Frost 732 | 30,714 | 8,638 | 171,448 | 210,800 |
| Frost 733 | 30,714 | 64,470 | 183,122 | 278,306 |
| Frost 735 | 30,714 | 8,638 | 171,514 | 210,866 |
| Frost 789 | 33,042 | 8,638 | 216,736 | 258,416 |
| Frost 827 | 30,580 | 64,470 | 181,834 | 276,884 |
| Frost 2904 | 31,316 | 64,256 | 177,976 | 273,548 |
| Catfish Begin 537 | 30,166 | 132,798 | 114,276 | 277,240 |
| Catfish Climb 154 | 30,486 | 63,976 | 182,356 | 276,818 |

The wrapper, fixed actor, player, nested jobs and post-pass work still
depend on measured execution. The three private inputs provide 41
visits. Their pre-existing totals are checked before comparing the
interrupt and resume. Inputs without masks keep their earlier path.
This accounting does not yet schedule the live return at 734.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ActorSweepClock|FullyQualifiedName~X3TaskClockCapture'
```

## Collision lookups inside the measured actor work

The X3 USA terrain lookup can start from the actor's direct page at
`$04:BE53` or from X at `$04:BE62` with D already zero. Both entries
reach the same room and tile lookup at `$04:BF2F` and return at
`$04:BEBF`. Only the offsets' signs affect the branch costs. Extending
each negative axis saves six clocks on the branch and spends 38 on
the high-byte decrement. Saving and restoring a wide index adds 16.
The direct entry takes 88 additional clocks to select the record and
scratch page. The caller still owns the JSR.

| Input | Direct | Indexed | Lookup clocks | Actor and wrapper work still measured |
| --- | ---: | ---: | ---: | ---: |
| Frost 722 | 3 | 16 | 42,356 | 115,924 |
| Frost 732 | 3 | 19 | 49,072 | 122,376 |
| Frost 733 | 3 | 19 | 49,072 | 134,050 |
| Frost 735 | 3 | 19 | 49,072 | 122,442 |
| Frost 789 | 3 | 11 | 31,312 | 185,424 |
| Frost 827 | 5 | 13 | 40,240 | 141,594 |
| Frost 2904 | 3 | 4 | 15,780 | 162,196 |
| Catfish Begin 537 | 5 | 6 | 24,644 | 89,632 |
| Catfish Climb 154 | 3 | 12 | 33,636 | 148,720 |

The private projections check 711 calls across 41 ordinary visits,
including 135 direct entries. The controls execute both entries at
both accumulator and index widths with offsets −128, −1, 0 and 127
on each axis. They include a low-byte carry, a wrapped coordinate and
restoration of X and D. On 733 the camera, dispatcher and queries
account for 144,256 of the 278,306 CPU master clocks. Query inputs
are sampled at call entry. This check leaves their generation by the
live actors, the remaining work and the live 734 hold open.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_terrain_lookup_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3TerrainLookupClock|FullyQualifiedName~X3TaskClockCapture'
```

## Rebuilding the indexed probes from actor and terrain data

In the 41 selected visits, every indexed query originates in the
`$04:C0F7` dispatcher. The 133 entries include one null descriptor.
The clock reads each actor at entry and uses its descriptor in bank
`$06` to generate the signed offsets. The packaged foreground supplies
the material at each generated position. All 576 indexed probes agree
in order, with 525 empty cells and 51 flat floor contacts. The 135
direct queries remain separate.

The side pass compares integer X words, then uses the sign of their
low-byte difference to choose the offset. Its response depends on
the sign of that offset. A hit shortens the pass and moves X before
the vertical probes. The sign of the integer Y difference selects the
upper or lower edge. Equal Y words use the positive-up speed instead.
`$1F2E` and actor byte `+$2F` select the floor lookahead. A null descriptor
returns without clearing the old contact mask.

| Input | Entries | Dispatch clocks excluding lookups | Still measured |
| --- | ---: | ---: | ---: |
| Frost 722 | 3 | 25,318 | 90,606 |
| Frost 732 | 4 | 29,642 | 92,734 |
| Frost 733 | 4 | 29,642 | 104,408 |
| Frost 735 | 4 | 29,708 | 92,734 |
| Frost 789 | 3 | 19,044 | 166,380 |
| Frost 827 | 3 | 23,168 | 118,426 |
| Frost 2904 | 1 | 7,410 | 154,786 |
| Frost 3984 | 1 | 7,412 | 148,434 |
| Frost 4354 | 3 | 19,392 | 123,154 |
| Catfish Begin 537 | 2 | 10,492 | 79,140 |
| Catfish Climb 154 | 2 | 18,166 | 130,554 |

Removing the measured dispatcher without replacing it left the
733 actor total at 153,480 instead of 183,122. The two weapons, item
and player add 8,098, 9,808, 4,324 and 7,412 clocks respectively,
excluding the 19 indexed probes. The preceding 732 has identical
dispatch and lookup work. At 733 the camera adds 55,832 clocks and
the measured remainder adds 11,674 compared with 732. On 735 the
remainder returns to 92,734. Of the 278,306 CPU master clocks on 733,
173,898 now have separate models. The selected calls compare the final integer
positions and masks as well as the generated probes. Only empty and
`$3B` surfaces are supported. Scratch, actor side effects and the live
schedule are still outside this clock. The continuous control still
uses measured prefixes.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_terrain_contact_work test_x3_terrain_lookup_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3TerrainContactClock|FullyQualifiedName~X3TaskClockCapture'
```

## Charge palette, animation ticks and pose transfers

The 41 selected visits include 41 calls to `$04:AF13`, 716 animation
ticks at `$04:B94A` and nine visits to the pose-transfer service. The
clock uses the saved fields on entry, script records in bank `$3F`
and transfer tables in bank `$05`. Its inputs contain no expected
timing or frame index. The comparisons check the timer, script pointer,
flags, pending pose, transfer cursor, upload budget and palette selector.

The charge timer decrements before testing. A highlighted program
loads sixteen words through the biased copy at `$01:804A`. Its zero
companion restores the ordinary program via `$04:B6D6`. Buster and
Hyper Charge alone check the all-chip override. The stock and health
gates at `$04:AF42` can also enqueue a notification. These controls
measure WRAM work with no sound output.

| Input | Ticks | Transfer calls | Palette, ticks and transfers | Still measured |
| --- | ---: | ---: | ---: | ---: |
| Frost 722 | 15 | 0 | 4,850 | 85,756 |
| Frost 732 | 15 | 0 | 4,276 | 88,458 |
| Frost 733 | 15 | 1 | 15,686 | 88,722 |
| Frost 735 | 15 | 0 | 4,276 | 88,458 |
| Frost 789 | 32 | 0 | 12,238 | 154,142 |
| Frost 827 | 15 | 1 | 15,306 | 103,120 |
| Frost 2904 | 15 | 0 | 6,046 | 148,740 |
| Frost 3984 | 19 | 0 | 8,014 | 140,420 |
| Frost 4354 | 17 | 0 | 11,544 | 111,610 |
| Catfish Begin 537 | 10 | 0 | 3,630 | 75,510 |
| Catfish Climb 154 | 7 | 0 | 3,244 | 127,310 |

On 733 the active blink countdown is one, with selector two and
weapon `$0E`. Restoring the ordinary palette costs 6,102 clocks versus
222 on 732 and 735. Four additional script advances cost 2,404. One
of them follows a relative word before the next pose. Two transfer
records for the player add 3,126 and advance the queue cursor by 16.
Without these services, all four focused task controls failed.

Together these changes explain 11,410 of the 11,674 additional clocks
outside camera work. The remaining 264 break down into 56 for the
call at `$04:809E`, 120 for the eighth steering check at `$01:A7BF`
and 88 across four pairs of alternating effect slots at `$02:FDE1`.
Those caller paths remain measured here. The pose service counts
records and updates queue accounting without reproducing VRAM
contents. The long control still uses the measured prefix.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_display_work test_x3_terrain_contact_work test_x3_terrain_lookup_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ChargePaletteClock|FullyQualifiedName~X3ActorDisplayClock|FullyQualifiedName~X3TaskClockCapture'
```

## Player pose request, shield steering and alternating effects

The same 41 isolated tasks contain 41 player pose requests, nine flight
steering checks and 245 alternating effect branches. All four focused
clock comparisons failed after removing these intervals from the
measured work and before adding their high-level models. The new
inputs are optional for older private controls.

* `$04:8090` compares the low table byte first, then the pose without
  its pending bit. The gate costs 144 on a changed table, 174 on a
  retained pose, and 230 on a changed pose in the same table. Include
  the call here and the transfer body only in the existing service.
* `$01:A7BF` tests for equality with eight after incrementing the
  one-byte timer. Without a pulse, the vertical speed loses its high
  byte. On a pulse, up wins over down and the low byte survives.
  The unaligned paths cost 164 while waiting, 272 for up, 282 for
  down and 284 for neutral. The game and the clock share only this
  steering rule. The game has no dependency on measured time.
* `$02:FDE1` uses the incremented timer and the alternate selector.
  With an unaligned direct page the two branches cost 162 and 160
  on an even pair, 144 and 156 on an odd pair. Include the final jump
  or return here and leave the visibility routine outside the gate.

| Input | Steering | Alternating effects | Three gates | Still measured |
| --- | ---: | ---: | ---: | ---: |
| Frost 722 | 1 | 8 | 1,538 | 84,218 |
| Frost 732 | 1 | 8 | 1,538 | 86,920 |
| Frost 733 | 1 | 8 | 1,802 | 86,920 |
| Frost 735 | 1 | 8 | 1,538 | 86,920 |
| Frost 789 | 0 | 13 | 2,168 | 151,974 |
| Frost 827 | 0 | 8 | 1,518 | 101,602 |
| Frost 2904 | 0 | 2 | 496 | 148,244 |
| Frost 3984 | 0 | 4 | 774 | 139,646 |
| Frost 4354 | 0 | 8 | 1,374 | 110,236 |
| Catfish Begin 537 | 0 | 0 | 174 | 75,336 |
| Catfish Climb 154 | 0 | 0 | 174 | 127,136 |

The increase from 210,800 to 278,306 clocks in the front of the task
from 732 to 733 is now accounted for. Camera strips add 55,832,
the charge palette 5,880, animation ticks 2,404, two pose records
3,126, the request 56, the neutral pulse 120 and four alternating
pairs 88. The 735 control takes 210,866. All three inputs leave the
same 86,920 clocks measured. These are checks of the differential,
with measured work still required to schedule the 734 return and the
later interruptions. They do not certify the complete scene.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_dispatch_work test_x3_actor_display_work test_x3_terrain_contact_work test_x3_terrain_lookup_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ActorDispatchClock|FullyQualifiedName~X3FrostShieldTests|FullyQualifiedName~X3TaskClockCapture'
```

## Actor motion before visibility and collision

The ten entries at `$02:D6F8..D831` share a 24-bit position and signed
16-bit speed. The horizontal axis adds velocity and the vertical axis
subtracts it. Accelerated paths wrap the velocity word first. Only
`$D7C2` sign-extends each acceleration byte before subtraction. The
ordinary Frost Shield uses `$D7F3` for horizontal motion, `$D7C2` in
flight and `$D6F8` with unsigned acceleration after impact. Its speed
clamp still follows movement. The game and clock share the arithmetic
only. The clock also counts the direct-page penalty and the two
different sign extensions of the resulting speed.

The 41 task inputs include 551 moves and 582,274 clocks in these
services. Each call stores the initial actor values and an independent
final position and velocity check. Removing the measured intervals
without computing motion failed all four task comparisons. The old
projections are still accepted. A private comparison against the
previous shield control matched 152,688 visits with both facings,
five materials, resident and absent graphics, neutral, both D-pad
directions and their simultaneous input, with and without impacts.

| Input | Moves | Motion clocks | Still measured |
| --- | ---: | ---: | ---: |
| Frost 722 | 12 | 12,772 | 71,446 |
| Frost 732 | 13 | 13,924 | 72,996 |
| Frost 733 | 13 | 13,924 | 72,996 |
| Frost 735 | 13 | 13,924 | 72,996 |
| Frost 789 | 23 | 24,882 | 127,092 |
| Frost 827 | 13 | 13,814 | 87,788 |
| Frost 2904 | 10 | 9,854 | 138,390 |
| Frost 3984 | 12 | 12,184 | 127,462 |
| Frost 4354 | 13 | 14,230 | 96,006 |
| Catfish Begin 537 | 8 | 9,154 | 66,182 |
| Catfish Climb 154 | 6 | 5,360 | 121,776 |

The 733 increment is unchanged. The remaining prefix, including
visibility, still requires measurement. Input, collision, rendering
and the complete scene retain their own checks.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_motion_work test_x3_actor_dispatch_work test_x3_actor_display_work test_x3_terrain_contact_work test_x3_terrain_lookup_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ActorMotionClock|FullyQualifiedName~X3FrostShieldTests|FullyQualifiedName~X3TaskClockCapture'
```

## Recoil through the left edge

A separate boundary test found early removal of the ordinary Frost
Shield. Starting with material `$33` at `$01:A732` selects phase
`$0C`. During recoil, `$01:A915` reverses horizontal speed and calls
`$02:D7F3` without a terrain probe. Moving left by two pixels from
zero leaves the actor's position word at `$FFFE`. Treating that word
as a large positive coordinate caused four managed tests to fail.

`$01:A9CD` calls `$02:D636`. The camera subtraction and 32-pixel margin
wrap to 16 bits before the unsigned size check. With camera left 30,
the relative position is -32. The actor keeps `+0E=$81`, enters
the display queue and reverses again on the next visit. Camera left
31 puts it at -33. It clears the flag, changes to removal routine
`$0A` and retires on its next update. The managed controller preserves
the requested viewport size and the exclusive upper edge.

The CPU check covers both shield variants, both facings and the native
width. Managed controls also cover an authored width of 320. This is
a neighboring state regression. It does not account for a held input
or establish that the recorded path reaches this edge.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_frost_recoil)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3FrostShieldTests'
```

## Visibility and list order before the CX4 pass

The 41 inputs pass through 388 lifetime tests at `$02:D58A` and 623
submissions at `$02:D636`. The model starts with six empty lists,
computes acceptance from the actor, camera and selector, and rebuilds
all 575 active pointer words in service order. Compare both the counts
at `$E8..ED` and each active word in the lists at `$0700..087F` with
the private CPU result. This catches reordering even when the clock
and total number of visible actors agree.

The lifetime test returns carry without writing a sprite list. The
submission routine sets `+0E=$81` before checking capacity. A full
32-entry list therefore keeps the visibility flag and drops the
pointer. Negative selectors choose list zero, as does `$0A`. Selector
`$0C` returns with no append. The additional `$D5AB`, `$D5DA` and
`$D611` controls cover variable margins and the larger window.
`$D5DA` deliberately uses the padded width on both axes.

| Input | Checks | Pointers | Window clocks | Still measured |
| --- | ---: | ---: | ---: | ---: |
| Frost 722 | 21 | 11 | 13,264 | 58,182 |
| Frost 732 | 22 | 11 | 13,676 | 59,320 |
| Frost 733 | 22 | 11 | 13,676 | 59,320 |
| Frost 735 | 22 | 11 | 13,676 | 59,320 |
| Frost 789 | 46 | 24 | 29,200 | 97,892 |
| Frost 827 | 23 | 11 | 14,088 | 73,700 |
| Frost 2904 | 21 | 14 | 14,554 | 123,836 |
| Frost 3984 | 27 | 16 | 17,886 | 109,576 |
| Frost 4354 | 27 | 13 | 16,596 | 79,410 |
| Catfish Begin 537 | 12 | 9 | 8,696 | 57,486 |
| Catfish Climb 154 | 19 | 16 | 14,896 | 106,880 |

Removing the 661,496 clocks without a replacement failed all four
task comparisons. The updated projection leaves any incomplete list
in the measured interval. The comparison ends at the CPU submission
order. Later OAM composition, priority against the background and
full-scene pixel agreement still require their own evidence.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_window_work test_x3_frost_recoil test_x3_actor_motion_work test_x3_actor_dispatch_work test_x3_actor_display_work test_x3_terrain_contact_work test_x3_terrain_lookup_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ActorWindowClock|FullyQualifiedName~X3TaskClockCapture'
```

## Actor comparisons and receiver scans

The 41 task projections exercise 355 calls to
[`$04:CC5C`](native-code/x3/x3-buster-hit.md) and 160 receiver scans at
`$04:CB74`. Of those comparisons, 140 are nested in the weapon scan.
Their 849,532 clocks are counted only once. The remaining scan work
costs 372,532. The focused clock checks all failed when these intervals
were omitted. A separate negative-X miss control caught a 54-clock
double count of the sign branch.

* Sign-extend each descriptor offset, then negate it for X or Y if the
  corresponding actor flag is set. The word difference wraps before
  taking its magnitude. The two radius sums occupy one byte each.
  Horizontal separation leaves the Y radius sum in scratch. An absent
  descriptor leaves both prior scratch words unchanged.
* The receiver clears the high bit of its health, then checks zero life,
  the damage gate and visibility. It scans nine weapon records in
  ascending slot order. A disabled record is skipped. Families `$0C`
  and `$15` end the scan, while `$12` skips a receiver with nonzero
  `+2F`. Stop at the jump to damage handling on a hit.
* The 4011 control includes one successful weapon scan and a second
  pair check from the contact-point routine. Check the selected slot,
  inclusive overlap and comparison order separately from the response.
  The synthetic edge controls also exercise the live buster predicate
  with fractional actor origins.

| Input | Pairs | Scans | Contact clocks | Still measured |
| --- | ---: | ---: | ---: | ---: |
| Frost 722 | 4 | 2 | 13,918 | 44,264 |
| Frost 732 | 7 | 2 | 21,050 | 38,270 |
| Frost 733 | 7 | 2 | 21,050 | 38,270 |
| Frost 735 | 7 | 2 | 21,050 | 38,270 |
| Frost 789 | 11 | 4 | 36,350 | 61,542 |
| Frost 827 | 8 | 4 | 27,656 | 46,044 |
| Frost 2904 | 13 | 4 | 43,438 | 80,398 |
| Frost 3984 | 17 | 4 | 52,572 | 57,004 |
| Frost 4011 | 19 | 5 | 59,284 | 52,870 |
| Frost 4354 | 8 | 4 | 27,388 | 52,022 |
| Catfish Begin 537 | 4 | 3 | 16,276 | 41,210 |
| Catfish Climb 154 | 13 | 7 | 51,652 | 55,228 |

Actor dispatch and damage responses remain within the measured work.
These timings alone do not determine the complete playfield.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_collision_work test_x3_actor_window_work test_x3_frost_recoil test_x3_actor_motion_work test_x3_actor_dispatch_work test_x3_actor_display_work test_x3_terrain_contact_work test_x3_terrain_lookup_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ActorCollisionClock|FullyQualifiedName~X3TaskClockCapture'
```

## Retained limits on reused effect records

The release at `$02:D928` leaves `+0C` in the effect pool. Both
`$02:D9A8` and `$02:D9C0` clear scratch `$000C` during allocation.
The new fragment therefore inherits the slot's previous word and its
position fractions. Frost Shield and Ray Splasher now consume that
limit at the same point as the ride armor pieces.

At `$02:FDAD`, compare the nonzero limit with the integer part of Y.
When Y exceeds the limit, replace its integer part, clear the word
and halve the wrapped 16-bit negation of vertical speed with a logical
shift. Gravity runs afterwards. At Y = 256.75 and speed `$0300`, limit
255 leads to Y values 33136 and 848 in raw 8.8 units on the first two
updates. Limits 0, 256 and 257 give 65008 and 64336 and remain intact.
The pre-change Frost and Ray controls both retained 255 after crossing.

These are synthetic reuse controls, separate from the two recorded
Frost fragment tracks starting at 291 and 3166. They do not establish
that an old limit was consumed on either recorded path.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_fragment_limit)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~WeaponFragmentsReadTheReusedSlotLimit|FullyQualifiedName~FrostFragmentsReplayToRetirement'
```

## From an admitted slot to its actor routine

The original family byte is sampled at the call, before the actor can
replace itself. For the first five pools the wrapper clears bit 7 of
`+0E`. Four save integer X and Y at `+22` and `+24` before dispatch
(360 clocks). The `$0B48` wrapper skips those copies (186 clocks).
The last three pools enter the family stub directly. Their indexed
call and the `$1818` bit clear belong to the existing sweep.

The wrapped eight-bit family index selects a bank-zero pointer.
A return alone takes 42 clocks. A long call followed by that return
takes 104, excluding the nested body. Both orders of the weapon pass
and both values of the high family bit were checked in synthetic CPU
controls. All 957 admissions in the 41 captured visits took the long
call. The managed test checks both the stub and the destination,
then accounts for 216,648 clocks across those visits. The earlier
projection failed when this work was removed from its measured input.

| Input | Admissions | Wrapper clocks | Still measured |
| --- | ---: | ---: | ---: |
| Frost 722 | 22 | 5,354 | 38,910 |
| Frost 732 | 20 | 4,426 | 33,844 |
| Frost 733 | 20 | 4,426 | 33,844 |
| Frost 735 | 20 | 4,426 | 33,844 |
| Frost 789 | 38 | 8,458 | 53,084 |
| Frost 827 | 20 | 4,786 | 41,258 |
| Frost 2904 | 25 | 5,840 | 74,558 |
| Frost 3984 | 24 | 6,096 | 50,908 |
| Frost 4011 | 22 | 6,248 | 46,622 |
| Frost 4354 | 24 | 6,642 | 45,380 |
| Catfish Begin 537 | 16 | 3,464 | 37,746 |
| Catfish Climb 154 | 21 | 5,784 | 49,444 |

The family inputs are still observed. Actor bodies and work outside
the eight walks retain separate measured intervals.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_wrapper_work test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ActorWrapperClock|FullyQualifiedName~X3TaskClockCapture'
```

## Preserving the producer on short-lived trails

The X3 arm-orb readers at `$01:C518` and the detached Frost Shield trail
at `$01:BD8E` write their producer's `$10D8` pool address to `+0C` of
the admitted effect. The owner reference used while the effect is
alive still controls its behavior. The pool also needs that word
after retirement for the next occupant.

Before this change an admitted orb reader retained zero instead of
`$1118`, and a Frost trail kept the previous `$1234` in the same
control. The tests cover a full pool, partial volleys, X2 and a
producer without a native record. A failed admission or unowned
producer leaves the word alone.

The private continuous Frost projection has seven changes of this
word after its starting state. Six come from the `$32` reader and
one from the `$10` trail. At 733 six active fragments have `$10D8`
and two have `$1198`. Each takes the nonzero comparison and keeps
its height. None of the 9,719 active fragment observations has a
nonzero word strictly below Y. The crossing case is still a separate
synthetic control.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_fragment_limit)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~FrostTrailLinksOnlyAnAdmittedNativeWeapon|FullyQualifiedName~X3ArmOrbHistory|FullyQualifiedName~FrostFragmentsReplayToRetirement'
```

## Counting moving fragments before integration

`$02:FD23` first tests the global release bit. The ordinary entry at
`$02:FD2B` skips that check. After setup, only a nonzero low gravity
byte and positive vertical speed bypass the family check. In the
other cases a non-ice piece gains bit 6 of its live byte. Then
`$FDAD` tests the retained word and the lifetime check sees the
corrected integer height. An off-screen ice piece decrements its
counter before releasing the slot, without reaching the motion call.

The clock includes the JSL instructions, excluding the nested window,
motion and animation work and the subsequent flicker decision. Creation
and the body of the release helper remain measured. The private projection
checks the pre-motion or pre-release state, including the Y word, vertical
speed, active bits, age, retained limit and shared count.

Of the 41 visits, 31 contain moving or retiring fragments. The 250 calls
include 87 ice and 163 common pieces. Of those, 180 read nonzero retained
limits and five retire before motion. The caller accounts for 163,910
master clocks. At 733 each of the four ice pieces costs 678 and each
of the four common pieces 624. Clearing the retained limits prematurely
would remove 432 clocks before the list work.

| Input | Calls | Nonzero limit | Caller clocks | Still measured |
| --- | ---: | ---: | ---: | ---: |
| Frost 722 | 8 | 8 | 5,208 | 33,702 |
| Frost 732 | 8 | 8 | 5,208 | 28,636 |
| Frost 733 | 8 | 8 | 5,208 | 28,636 |
| Frost 735 | 8 | 8 | 5,208 | 28,636 |
| Frost 789 | 14 | 9 | 9,108 | 43,976 |
| Frost 827 | 8 | 3 | 5,330 | 35,928 |
| Frost 2904 | 2 | 2 | 1,400 | 73,158 |
| Frost 3984 | 4 | 4 | 2,800 | 48,108 |
| Frost 4011 | 1 | 1 | 700 | 45,922 |
| Frost 4354 | 8 | 8 | 5,600 | 39,780 |
| Catfish Begin 537 | 0 | 0 | 0 | 37,746 |
| Catfish Climb 244 | 9 | 4 | 5,696 | 35,362 |

```sh
(cd tools/parity && python3 -B -m unittest test_x3_fragment_work test_x3_fragment_limit)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3FragmentClock|FullyQualifiedName~X3TaskClockCapture|FullyQualifiedName~FragmentUsesSourceVelocityRows'
```

## Repeating the weapon and companion walks

The X3 dispatcher reads `$1F35` twice. A new attachment between
the two checks can admit the `$10D8` and `$0B48` walks both early
and late. The second pair adds 4,908 master clocks plus 40 per active
slot on those later visits. Use the activity tests at each traversal.
At 2760, the first weapon and companion are both present at the early
checks. Only the weapon remains for the second pass, adding 4,948.
The previous single-pass clock missed all four CPU controls, including
empty and full second passes.

The complete export now projects nested services in all 5,482 Frost
prefixes from the first active task through the last input. The
5,445 paired camera calls include five returns from recovery where
the dispatcher is only partially traversed. Those five and the 37
restricted visits retain measured dispatch work. For the other
5,440 tasks, the masks cover all eight pools. Five include the second
weapon and companion walks, adding 24,740 clocks overall.
The export checks 46,846 terrain lookups, 9,365 contact calls,
66,784 admissions and 9,571 moving fragment calls.

| Frost input | Camera | Dispatcher | Included second pair | Remaining | Prefix |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 13 | 8,532 | 29,250 | 0 | 21,776 | 78,154 |
| 349 | Held | Measured | 0 | 66,250 | 138,988 |
| 358 | 8,638 | Measured | 0 | 56,364 | 135,016 |
| 722 | 64,470 | 30,794 | 0 | 33,702 | 253,544 |
| 732 | 8,638 | 30,714 | 0 | 28,636 | 210,800 |
| 733 | 64,470 | 30,714 | 0 | 28,636 | 278,306 |
| 735 | 8,638 | 30,714 | 0 | 28,636 | 210,866 |
| 763 | Held | Measured | 0 | 59,572 | 156,022 |
| 768 | 8,638 | Measured | 0 | 56,394 | 143,030 |
| 789 | 8,638 | 33,042 | 0 | 43,976 | 258,416 |
| 827 | 64,470 | 30,580 | 0 | 35,928 | 276,884 |
| 2760 | 36,352 | 34,224 | 4,948 | 41,474 | 159,932 |
| 3508 | 8,638 | 35,060 | 4,948 | 54,020 | 164,754 |
| 3819 | 36,554 | 34,050 | 4,948 | 41,758 | 151,488 |
| 4573 | 8,532 | 35,094 | 4,948 | 42,472 | 131,754 |
| 5294 | 8,512 | 34,050 | 4,948 | 41,744 | 123,500 |
| 5515 | 8,532 | 29,250 | 0 | 21,786 | 78,108 |

The complete controller test keeps one clock after the pause. It checks
the 21 discarded posts, 607 busy reads, the saved PCs and the final
acknowledgement without synthesizing another input. The CPU projection
checks the nested calls against observed entries. A measured interval
is still needed for unmodeled work. These counts do not establish the
live hold at 734 or the visual order of the whole scene.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_actor_sweep_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ActorSweepClockTests|FullyQualifiedName~X3TaskClockCaptureTests'
```

## Mapping the controller before actor dispatch

The X3 USA path from `$00:9987` to `$00:D957` spends 530 CPU master
clocks outside the two services, 2,004 mapping all six active bindings,
and 376 advancing the seed. Each disabled binding saves 34 clocks. The
inhibit at `$1F24` skips mapping, saves another 40 and retains the
held, previous and newly pressed words. The seed still advances.
Substituting the complete X2 admission charged 3,524 clocks instead of
2,910 and incorrectly remapped inhibited input. Both games now use
the same mask comparison and seed arithmetic with separate callers.

The 41 observed entries all used the ordinary 2,910-clock path. The
managed projection compares all three words and the seed before
the first actor runs. Removing this interval from the supplied work
without adding the decoder left the previous model short by 2,910.

| Input | Previously measured | Remaining |
| --- | ---: | ---: |
| Frost 722 | 33,702 | 30,792 |
| Frost 732 | 28,636 | 25,726 |
| Frost 733 | 28,636 | 25,726 |
| Frost 735 | 28,636 | 25,726 |
| Frost 789 | 43,976 | 41,066 |
| Frost 827 | 35,928 | 33,018 |
| Catfish Begin 537 | 37,746 | 34,836 |
| Catfish Climb 154 | 49,444 | 46,534 |

The long Frost test starts the mapped history at the first active
prefix and then uses the raw word from each predicted normal handler.
All 5,481 transitions through the last input agree for current,
previous and newly pressed JOY, and for all three mapped words.
Twenty-one take two posts. Ignoring the previous raw word written
by a discarded post fails at 797, 4013 and 4338. In each, a release
changed the first sample and the second kept that released state.

The residual includes
other player and actor services. The live return at 734 remains open.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_main_input_work test_linux_x3_task_clock)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3MainInputClockTests|FullyQualifiedName~X2NormalPlayerAdmissionTests|FullyQualifiedName~RngObservationTests|FullyQualifiedName~X3TaskClockCapture'
```

## Carrying the seed across the full Frost input history

The first active prefix supplies the initial seed. From there the
test carries it through 5,481 input transitions, advancing once at
each admission. Before accounting for later actor draws the first
error was `$B37D` instead of `$505D` at 291.

The `$1818` pool supplies the observed admissions. Each new fragment
draws twice for motion. A surviving shell break uses four pieces and
does not roll a drop. When a Crablaster dies, `$02:D96D` draws four
orientation values before checking vacancies. One more draw selects
the item. All 13 such volleys in this input contain all four pieces.
The test rejects a partial group, where the occupied slots alone would
not tell how many orientations were attempted.

| Newly occupied fragments | Count | Motion draws |
| --- | ---: | ---: |
| Frost Shield | 72 | 144 |
| Crablaster shell | 56 | 112 |
| Earth Commander and rotor | 20 | 40 |

The 296 motion draws and 65 death draws account for 361 calls over
29 updates. The other 5,452 use only the input draw. With these events,
the seed and controls match on every transition including the 21
display holds. Only the seed at the first active prefix is loaded into
the running calculation. The later seeds are comparisons. This checks
the cumulative number of draws. The ordering among consumers and the
cause of each admission still need separate controls.

## Rebinding the fixed armor pieces

At `$01:836B`, the sign of `+01` suppresses drawing while preserving
the prior pose. Zero initializes the sheet from `+10` and the component
number at `+0B`, clears `+18`, then copies X's integer position and pose.
A positive value skips the rebind. Neither fraction comes from X.
Changing Y to a different component number left this selection intact.

For an admitted record the three paths take 120, 716 and 544 CPU
master clocks respectively on the three fixed pages. Aligned controls
take 108, 644 and 502. Applying 544 uniformly failed both sign-set
controls and the initial entry. All six private component replays
still agree across the menu and assembly changes.

The 41 timing visits contain 82 armor calls. The arms and legs both
rebind in Catfish Climb 160 and Frost 756, 827 and 2916. The other 74
calls reuse the sheet. The caller checks the dispatch table, then
the managed follower compares the resulting slot with the observation.
Those calls account for 45,984 clocks. Omitting them left the first
Frost control short by 1,088.

| Input | Armor clocks | Remaining |
| --- | ---: | ---: |
| Frost 722 | 1,088 | 29,704 |
| Frost 732 | 1,088 | 24,638 |
| Frost 733 | 1,088 | 24,638 |
| Frost 735 | 1,088 | 24,638 |
| Frost 756 | 1,432 | 37,714 |
| Frost 789 | 1,088 | 39,978 |
| Frost 827 | 1,432 | 31,586 |
| Frost 2916 | 1,432 | 37,440 |
| Catfish Begin 537 | 1,088 | 33,748 |
| Catfish Climb 160 | 1,432 | 53,090 |

The timing accounts for complete calls within a projected wrapper.
The earlier player work supplying the pose and the choice to rebind
are still observed at the call boundary.

```sh
(cd tools/parity && python3 -B -m unittest test_x3_armor_follower_work test_x3_scene_services)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3ArmorFollower|FullyQualifiedName~X3TaskClockCapture'
```

## Timing the charge particles separately

An admitted charge effect at `$01:84C1` checks its own previous
selection. When that selection still matches, subtract one from the
counter with byte wraparound. A changed selection uses the current
counter capped at `$8C`. The effect writes the transient value to
`+1E` even on the final visit. Compare that byte separately from the
retained inactive state. A live effect then runs its animation and
visibility check. Both services already have independent clocks.

The entry, initialization, health, family and release paths agree
on 988 synthetic calls with both direct page alignments. For the 41
timing controls, 20 charge effects pass the wrapper. Nineteen use
1,216 clocks. Crossing the third threshold adds 54 at Frost 4354.
Together they replace 24,374 measured clocks. Ignoring the effect
left the first occupied control short by 1,216.

| Input | Charge clocks | Remaining |
| --- | ---: | ---: |
| Frost 722 | 1,216 | 28,488 |
| Frost 732 | 1,216 | 23,422 |
| Frost 733 | 1,216 | 23,422 |
| Frost 735 | 1,216 | 23,422 |
| Frost 789 | 1,216 | 38,762 |
| Frost 827 | 1,216 | 30,370 |
| Frost 2916 | 0 | 37,440 |
| Frost 4354 | 1,270 | 34,512 |

The remaining interval still contains body updates, weapon handlers
and their unmodeled services. This check does not change live pacing.

## Ordinary shield flight and first impact

The body at `$01:A672` compares the accelerated speed with its cap.
A rightward shot already at the cap after acceleration skips the
store. The leftward shot at equality pays for the store. The falling
branch subtracts the unsigned acceleration before checking its
vertical limit. A hit on the floor adds 82 clocks on an ordinary
weapon page. Lift the flags from the completed animation tick before
a growth marker replaces the sequence.

At 733 the falling shot uses 854 clocks and the flying one uses
1,078 outside their nested services. Steering, script, motion,
terrain and visibility retain independent checks. The steering
pulse resets the second timer from 7 to 0. The next admitted input
at 735 sees 0 and increments it to 1. Omitting the body work at 722
lost 1,970 clocks including a 38-clock decrement on the falling shot.

At 787 the second actor enters `$01:A80E` via routine 6. The four
searches start at `$1818` each time and find slots 4, 15, 16 and 17.
Those 52 occupied iterations cost 174 clocks each. With the initial
path and four successful starts, the call takes 18,376 clocks before
adding visibility. The fragment counter changes from two to six.
The seed stays put until the fragments run. When all 40 slots are
busy, stopping after the first miss undercounts by 20,880 clocks.
The CPU makes all four attempts. The object count is unchanged.

The 41 controls cover 36 ordinary calls totaling 52,456 clocks.
The flight and growth tests cover 876 synthetic inputs. Another 124
checks isolate the queued first impact, including holes in the pool,
full occupancy and count rollover. The remaining interval includes
the player, enemy and projectile handlers. Unrecognized shield paths
retain measured body work.

| Input | Ordinary shields | Remaining |
| --- | ---: | ---: |
| Frost 722 | 1,970 | 26,518 |
| Frost 732 | 1,932 | 21,490 |
| Frost 733 | 1,932 | 21,490 |
| Frost 735 | 1,932 | 21,490 |
| Frost 783 | 1,992 | 28,692 |
| Frost 787 | 19,290 | 91,914 |
| Frost 789 | 1,806 | 36,956 |
| Frost 800 | 3,232 | 26,406 |
| Frost 804 | 1,808 | 26,172 |
| Frost 827 | 854 | 29,516 |
| Frost 4354 | 854 | 33,658 |

```sh
(cd tools/parity && python3 -B -m unittest test_x3_frost_body_work test_x3_frost_burst_work)
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3FrostBodyClockTests|FullyQualifiedName~X3FrostBurstClockTests|FullyQualifiedName~X3TaskClockCaptureTests'
```

## Palette programs and the retained platform

The two effect slots `$1818` and `$1838` run `$02:FE6C`. After the
health check, the gate compares both player coordinates with a
half-open rectangle from `$06:DBE1`. A closed gate freezes the
countdown and cursor even with one tick left. An admitted step
uses the next three-byte cell in bank `$05` and reads a signed
relative jump at a terminator. The number of color words affects
the copy time. The test checks that the rest of each effect record
stays unchanged. It does not compare the resulting colors.

At 733 the first program fails the upper X bound after 718 clocks
and the second decrements its timer in 1,066. The retained platform
adds 1,130. It still runs when outside the window. The window, light
script and actor pair belong to earlier services. The new timing
excludes them and checks their ordinals and owner against the same
sweep. Side, top and bottom contacts have different direct-page
costs. The [platform controls](x3-gravity-well-light.md) cover these
cases separately from the offscreen miss.

The 41 controls include 82 palette calls and 25 idle platform calls.
Together they account for 127,388 clocks. Before this split the
first Catfish control lost 3,816 clocks if its measured remainder
was removed. The adjacent 732, 733 and 735 tasks each account for
2,914 more clocks. There is no ordinary task at 734. Player work,
other actors and any unsupported modes remain measured.

| Input | Palette and platform | Remaining |
| --- | ---: | ---: |
| Catfish begin 537 | 3,816 | 29,932 |
| Catfish begin 832 | 6,962 | 34,920 |
| Catfish climb 241 | 3,816 | 22,258 |
| Frost 722 | 2,914 | 23,604 |
| Frost 732 | 2,914 | 18,576 |
| Frost 733 | 2,914 | 18,576 |
| Frost 735 | 2,914 | 18,576 |
| Frost 761 | 4,598 | 24,058 |
| Frost 787 | 2,914 | 89,000 |
| Frost 789 | 2,914 | 34,042 |
| Frost 827 | 2,914 | 26,602 |
| Frost 2910 | 4,598 | 31,544 |
| Frost 3984 | 4,598 | 39,512 |
| Frost 4354 | 2,914 | 30,744 |

### Recovery passes with no full dispatch mask

The continuous projection has 5,482 task prefixes. A regular mask
links two palette programs and the idle platform on 5,440 of them,
accounting for 18,380,730 clocks. The five recovery intervals include
37 tasks without a camera pass and five release tasks. Requiring the
entire wrapper list lost the isolated services on those 42 inputs.

The exporter now accepts the ordered direct entries when all the
bodies and their nested intervals returned. These stopped walks have
no mask. The other admission work stays measured. A missing return,
incomplete set of links or a nested call in place of the direct entry
leaves that interval measured too.

A separate check against the recorded dispatch intervals recovers
84 palette calls and five platform calls totaling 96,394 clocks.
On 763 through 767 the palette programs advance or wait during
recovery. The platform resumes at 768. The independent 25 sampled
visits agree with the continuous sweep records. When comparing
the full pre-list WRAM projections, the stack bytes at `$02FC`
and `$02FD` differ on 25 and 12 samples respectively. This check
does not substitute one stack for the other.

## Player contact before the camera

At `$04:B58A`, a nonzero player byte `+64` skips terrain and the Y
correction. When terrain runs, use the returned integer position. The
signed word `Y + 16 - $1E6A` decides whether to add 16 to the player's
integer Y. Zero leaves it unchanged. The fraction is retained.
The controls at `$1E6A = 1024` enter contact at Y 1008. Moving up
one pixel invokes the correction and ends at Y 1023. Holding still
or moving down one pixel ends at Y 1008 or 1009. Unsigned arithmetic
fails across the signed boundary and on wraparound.

The projected sweep identifies the player contact by its own call
interval. The outer part costs 468 clocks without a correction and
500 with one. The nested terrain cost remains separate. The projected
position must match both axes at camera entry. Missing camera, missing
return or an ambiguous contact leaves this interval measured.

The continuous pass contains 5,445 linked calls and 37 tasks without
a camera pass. The linked calls account for 2,548,260 clocks. In
the 25 independent controls the subtotal is 11,700. Remaining measured
work is 18,108 each at 732, 733 and 735, then 33,574 at 789, 26,134
at 827, 31,076 at 2910 and 39,044 at 3984.

The [separate service controls](../../tools/parity/test_x3_sweep_services.py)
also distinguish an empty vehicle at `$0CC8` and the camera anchor
at `$1F42`. The latter is a word pointer. A real owner contributes
its two reference coordinates relative to the foreground camera,
then the routine clears the pointer. An empty pointer after this
step does not establish an empty pointer at entry. Both gates remain
measured in this projection. Occupied vehicle work and target pointers
outside low WRAM are outside the scope of the isolated clock.

## Earth Commander rotor and small explosion

At `$04:EB26` keep the two rectangles separate. In an ordinary
undamaged pass, test lifetime before checking the weapon slots.
When the parent is already in its death routine the rotor bypasses
the scan and schedules release, costing 634 clocks. A live parent
and empty hit result still require a second test for submission.
An accepted draw costs 750 outside the nested services, a rejected
draw 820. The 395 exit takes that longer branch. The 2034 exit
bypasses the scan. The next release visit costs 554.

Read the parent pointer from the rotor at entry. The private
recomposition used the preceding projected memory and checked the
parent's active byte and routine against its next dispatch when
available. It did not use that later state as input. A reused
parent slot with another family does not validate the link.

For the small explosion at `$01:F31C` use the flag from the completed
animation tick. A high marker ends the effect without submitting the
last image again. The rotor instead continues its loop on a high
marker. The first 722 control lost 988 clocks when the two body
intervals were omitted. Across the 25 controls, 44 rotors and 16
small explosions account for 39,712 clocks.

The continuous projection covers 3,222 rotor visits and 460 explosion
visits, totaling 2,573,468 clocks. Three weapon hits and two calls
which issue fragments still use measured work. Remaining measured
work is 17,120 at 732, 733 and 735, then 31,836 at 789, 24,634 at 827,
29,338 at 2910 and 37,544 at 3984. Timing these calls does not
verify ownership of every drawn piece, layer or palette.

## Launched health, contact and release

The first negative control uses the new floor result at `$01:D777`.
It advances support one visit early. A large item first touching the
floor still spends 1,802 clocks outside nested calls. The preceding
floor bit selects another integration for 2,024 clocks. The first
supported call initializes the animation and spends 3,298. Later
ordinary calls spend 1,946. The small item adds 18 for dispatch on
each of those paths. When the old timer falls below 60, decrement
the blink byte before deciding whether to submit. Both visible and
hidden visits can still probe terrain, test X and advance the pose.

The launch visit at `$01:D6BD` following initialization assigns the
upward impulse without moving. The apex preserves the fraction,
changes phase and skips both terrain and the pair. The first 722
control loses 2,380 clocks if initialization is omitted. Across the
25 controls there are 18 item calls worth 33,626 clocks. The residual
is 15,416 at 732, 733 and 735, then 29,420 at 789, 22,814 at 827,
27,634 at 2910 and 37,544 at 3984.

For the continuous check, match the item slot to its own lifetime,
motion, draw, terrain, player pair and animation calls. The draw can
precede a floor correction. Link it to the integrated position and
use the corrected position for the pair. Capture `$09FF`, `$1FD2`,
`$1FB7` and `$0A42` at entry. The private recomposition takes the
actor's entry HP and the other inputs from the preceding projected
memory. Verify changes against the later HP, reserve and action
request, with the HP refresh bit masked. At release a saved dash
uses `$04:D155`. The walk and jump paths through `$04:D15C` take
106 additional clocks. These controls cover eight HP awards and
fourteen units in the first tank, including the clipped unit at 3166.

All 801 calls in the projection, including 42 without complete
sweep masks, account for 1,448,592 clocks outside the nested services.
The supported paths exclude placed items, lifetime rejection, ceiling
collision, support loss, terminal blink, interrupted awards, exact
reserve fill and subsequent tanks. This accounts for item timing
within the projected inputs. It cannot establish full scene parity.

## Earth Commander in the task sweep

The [trace](../../tools/parity/x3_task_work.py) now links the calls to
`$07:995D` with the corresponding motion, terrain, animation, weapon scan,
player contact and visibility intervals. The [managed check](../../XSharp.Tests/X3TaskClockCaptureTests.Commanders.cs)
replays the [body work](../../XSharpShared/Engine/Parity/X3EarthCommanderClock.cs)
using the actual 64-byte slot before each visit. It verifies the next
state, coordinates, allocation mask and owner pointer. A busy projectile
slot can have a zero low byte. Test the whole header when building the
input mask. Replacing a rotor with an unrelated object invalidates the
link even when the address still matches.

The isolated controller and the continuous export answer different
questions. For the latter, exclude the intervals already charged for
nested services. Apply the remaining body clocks after the health item
subtraction and reconstruct both totals in reverse. The first pilot check
failed by 2,550 master clocks when the body was omitted. The 25 pilot inputs include 44 calls worth 123,516 master clocks.
The residual is 12,866 at 732, 733 and 735, then 24,094 at 789, 17,664 at
827, 22,484 at 2910 and 32,394 at 3984.

Across all 5,482 projected task inputs, 3,338 calls account for 9,381,626
master clocks. These include 14 initializations, 3,206 airborne visits,
104 ground visits and 14 releases. There are 139 volley requests and 11
rotor loss transitions. Six calls use a direct entry list on partial
sweeps. The ten damage or destruction calls still belong to the residual.
The [synthetic tests](../../tools/parity/test_x3_commander_work.py) cover
an unavailable rotor, a recycled owner, reordered services, a nonzero
second header byte and allocation failure. This projection is limited
to the reviewed branches and cannot certify the complete movie.

## Vehicle and scroll work inside the sweep

The player trace can stop part way through the object sweep. The
[projection](../../tools/parity/x3_task_work.py) counts the instructions
between each JSR and its return site only if the whole callee fits in
one of the selected intervals. The calls themselves belong to the
walker. An interrupted call, an occupied vehicle and an unknown anchor
remain in the measured remainder. Older exports without this breakdown
keep their previous total.

| Call site | Callee | Observed state | Complete calls | Master clocks per call |
| --- | --- | --- | ---: | ---: |
| `$00:D980` | `$00:DA3B` | `$0CC8 = 0` | 5,445 | 96 |
| `$00:DA10` | `$00:DD27` | `$1F42 = 0` | 5,445 | 148 |

Two independent trace passes agree across all 5,482 inputs. There are
5,440 with both services, five with only the first, five with only the
second and 32 with neither. The 25 pilot checks overlap the series and
are excluded from that count. [Managed reconstruction](../../XSharp.Tests/X3TaskClockCaptureTests.Services.cs)
adds back 1,328,580 clocks in all, preserving every previous total.
At 732, 733 and 735 the remaining work falls from 12,866 to 12,622.
At 789 it falls from 24,094 to 23,850. These measurements do not resolve
the complete scheduling difference.

The [controlled calls](../../tools/parity/test_x3_sweep_projection.py)
also cover a live anchor. With owner `$1098`, the routine reads the
reference and camera, stores the wrapped background position
`($FFD3, $0017)`, and clears `$1F42` in 568 clocks. This input is a
separate control. The continuous export never takes the nonzero path.

## The player prepass before shoulder selection

The vehicle and scroll calls leave 12,622 master clocks unassigned on
each of 732, 733 and 735. Walking the unassigned spans puts all eight
spans of 733 inside the player dispatch. The first group runs from
`$04:8000` up to the call at `$804B`. The three calls from `$BE53`
through `$BEBF` were already charged to the map lookup. They are
excluded from this sum. The caller at `$00:D98B` remains in the sweep.

| Call or span | Clocks on 733 | State to check |
| --- | ---: | --- |
| $8000 through the return from $CAFB | 798 | Signed velocity, facing and +$2E |
| $800C to $801B | 242 | Direction index, combined contacts and control flags |
| $801D | 364 | Water line and previous gravity |
| $8020 and $8023 | 1,140 | History at +$72 and +$AE, two lower probes |
| $8026 | 632 | Previous +$AF bit 0, upper probe |
| $8029 | 184 | Inactive +$74 |
| $802C to $8049 | 438 | Saved edge and two input masks |
| Total excluding map reads | 3,798 | 8,824 clocks remain |

At `$CAFB` either nonzero velocity byte makes the sign of the velocity
decisive. Only zero speed consults bit 6 of +$11. The index at +$65
also depends on four 8-bit comparisons at `$CAD9`. The first branch
takes $82 past the threshold and rejects $83 because CPX wraps. The
clock preserves that flag behavior. The [water line](native-code/x3/x3-shared-04b162.md)
uses an unsigned comparison instead. A disabled line and equality both
retain gravity but cost different amounts. Fire in either override mask
clears the corresponding bit in +$36, +$3A and the saved +$A0 before
merging the two words.

The [controlled probes](../../tools/parity/test_x3_player_prepass.py)
exercise 52 direction cases and 20 combinations of water and input,
including a high-byte-only velocity, the high-bit water comparison
and both sides of each threshold. Missing reads, an active effect,
and a window cut between the two lower probes leave this span in
the measured remainder. The [managed checks](../../XSharp.Tests/X3TaskClockCaptureTests.Prepass.cs)
compare the twelve output fields and the cost after all three map
lookups have been removed. They restore this work **before** adding
the vehicle and scroll clocks. Reversing the order counts 244 clocks
twice on these visits. Older exports remain readable.

Across the 5,482 inputs, two separate native passes agree on all 18
entry fields, all 12 exit fields and the work between them. The
[prepass clock](../../XSharpShared/Engine/Parity/X3PlayerPrepassClock.cs)
accounts for 20,713,808 master clocks across eight distinct costs
from 3,600 through 3,814. The 25 pilot checks overlap these inputs.
The remainder at 789 falls from 23,850 to 20,052. At 733 the next
call is the shoulder selection at `$04:804B`. This comparison
checks the distribution of work within a visit. It does not prove the
complete frame schedule or the rendered image.

## Shoulder selection and the two charge guards

After the prepass, `$04:804B`, `$804E` and `$8051` call three separate
routines. [The CPU trace](cloud-reviews/p02-frost-shoulders.md)
includes the JSR and the matching RTS for each one. The
[managed clock](../../XSharpShared/Engine/Parity/X3PlayerShoulderClock.cs)
tests the delay before Zero, the locks and the shoulder edge.
The Cursor and Tornado Fang checks use the weapon **after** selection.
Only Fang tests the active count before the charge. With a blinking
charge, bit zero of the held high byte decides whether the global gate
is read. The high two bits of the meter do not count as energy.

The selector reaches the weapon list six times in 5,482 visits. In
those cases the trace keeps the search and transfer in the remainder
and accounts for just the two charge guards. All other visits include
the selector. Partial calls, cancellation and live charge allocations
are excluded. The [native controls](../../tools/parity/test_x3_player_shoulders.py)
cover a cut between calls, a longer cancellation, the timer and
alternate guard exits. The [managed checks](../../XSharp.Tests/X3TaskClockCaptureTests.Shoulders.cs)
restore these clocks inside the prepass remainder and compare the
timer on return. Earlier exports without this block remain readable.

| Display | Before | Selector | Cursor | Fang | Remaining |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 732, 733, 735 | 8,824 | 332 | 220 | 218 | 8,054 |
| 789 | 20,052 | 332 | 220 | 218 | 19,282 |
| 828 | 8,346 | 332 | 220 | 218 | 7,576 |
| 996 | 30,004 | deferred | 220 | 628 | 29,156 |

The projection assigns 4,863,122 clocks across all 5,482 visits.
The 25 pilot visits overlap the same inputs. In the continuous
comparison every earlier field, including the scheduler times,
remains unchanged. The [five remaining spans](cloud-reviews/p02-frost-residual.md)
on 733 still need independent clocks. The 9,636 additional clocks
for presentation on this visit are already assigned elsewhere.
