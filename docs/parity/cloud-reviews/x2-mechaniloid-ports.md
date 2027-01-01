# X2 CF-0 control-port wait before the palette request

The [locked fall](x2-mechaniloid-clock.md) follows the control-port
request at $07:9373. The first and checkpoint routes reach it with
different clock phases. Neither route uses a fixed display delay.

## The previous scheduler post

The [gate admission](../../../XSharp.Gameplay.X2/X2LockedFallStageTasks.HatchAdmission.cs)
starts at $00:812B of the preceding pass. With no decoder job, the slot
acknowledges the post and returns directly to $80F8. The existing display
wait distinguishes a completed LDA from a completed BEQ at the interrupt.
Full palette DMA takes precedence when both requests are present. The
handler reads the physical pad before the main routine maps it using the
six bindings. The previous mapped value determines new action presses.

| Route | Field | Palette queued | Post to NMI entry | Post to $00:CE75 | Resumed PC |
| --- | ---: | --- | ---: | ---: | --- |
| First | 5389 | Full | 248,408 | 268,778 | $8103 |
| First | 5390 | None | 245,650 | 261,482 | $8100 |
| First | 5391 | None | 249,798 | 265,644 | $8103 |
| Checkpoint | 6835 | Full and player | 237,472 | 257,820 | $8100 |
| Checkpoint | 6836 | None | 240,230 | 256,076 | $8103 |
| Checkpoint | 6837 | Full and player | 237,526 | 257,874 | $8100 |

The offsets are elapsed master clocks, including refresh. The six independent
tests take only the preceding slot state, its clock and one recorded pad as
inputs. The interrupt entry, main arrival, counters and seed are assertions.

## Stationary player before the item sweep

The [held player](../../../XSharp.Gameplay.X2/X2LockedFallStageTasks.Hold.cs)
continues from $00:CE75. The stationary lock preserves the pending vertical
velocity and copies the integer coordinates. Facing, directional timers,
the low-health warning and the palette countdown still run. In the frozen
short pool a negative charge particle advances its script. Camera rejection
prevents a draw request but does not freeze the cell.

| Field | Player call | Particle above empty scan | Total intrinsic | Including refresh |
| ---: | ---: | ---: | ---: | ---: |
| 5389 | 9,042 | 0 | 16,836 | 17,356 |
| 5390 | 9,042 | 0 | 16,836 | 17,316 |
| 5391 | 9,042 | 0 | 16,836 | 17,356 |
| 6835 | 9,114 | 2,754 | 19,662 | 20,262 |
| 6836 | 14,614 | 2,754 | 25,162 | 25,922 |
| 6837 | 9,114 | 2,862 | 19,770 | 20,370 |

Each visit costs 612 clocks before the player, 5,026 for the two empty
pools and their selectors, then 2,156 through $00:CED7. The particle
wrap costs 108 more than a regular cell. A palette change and a script
wrap are independent events. [Bounded CPU tests](../../../tools/parity/test_x2_gate_hold.py)
exercise the warning threshold, a new directional press, all four
palette selectors, the two countdown phases and both camera cuts.
[Managed tests](../../../XSharp.Tests/X2GateHoldTests.cs) use synthetic
palette rows and exercise unsupported slots. The six recorded visits
also check the absolute clocks at $00:CEA4, $00:CEA8, $00:CECA and
$00:CED7 and all WRAM outside the CPU stack page at $00:CED7.

## Waiting visits before the camera

On an unfinished visit the hatch submits its address through `$01:DDC3`.
A visible object with room in the queue costs 904 cycles including
the call. Rejection on X or Y costs 356 or 520. With all 32 places
occupied the visible flag survives and the 732-cycle path leaves
both the count and the next array untouched. The remaining item and
enemy slots still cost time while their dispatch is held.

Across three consecutive visits on each approach, slot zero and
the remaining sweeps take 624 + 5,258 + 3,918 cycles. After another
150 cycles the ordinary terrain planner checks the stationary
player for 13,652 cycles. The final 80 cycles reach `$00:CF26`.
The clock therefore advances 23,682 CPU cycles and 24,402 elapsed
cycles including refresh. No movie position is an input to this work.

A local CPU replay from each of the six `$00:CED7` samples agrees
with the planner outside the stack at `$00:CF26`. The five clock
boundaries from `$00:CEE4` through `$00:CF26` agree with live
measurements. The four visits that also have a preceding
`$00:812B` capture check the player and the outstanding owner
against the following post.

## Three uninterrupted hatch waits

The [held display](../../../XSharp.Gameplay.X2/X2LockedFallStageTasks.HatchDisplay.cs)
continues the first item sweep through the next three acknowledgements
without restoring a post, reading the later actor list or resetting
the CPU clock. Only the first work area, its absolute clock, the
headerless image and the subsequent controller words feed the check.

The foreground, adjustment check and half-speed background take 5,704,
194 and 3,244 CPU cycles. Camera position stays fixed. The palette
actors continue running even with ordinary triggers held. An active
animation counts down while the gated routine can stay on its first
visit. When a row is uploaded, the palette buffer and $A1 change and
$08:C9AA leaves the color count at zero. A quiet pass retains the
earlier terrain byte. Clearing it unconditionally first failed at
the second post of the initial approach.

| Display | Palette and trigger CPU cycles | Elapsed from $CF26 to $812B | CX4 components | Command reads |
| ---: | ---: | ---: | ---: | ---: |
| 5388 | 16,530 | 51,418 | 22 | 50 |
| 5389 | 15,168 | 49,586 | 22 | 51 |
| 5390 | 15,168 | 50,016 | 22 | 50 |
| 6834 | 16,688 | 53,750 | 22 | 51 |
| 6835 | 15,092 | 52,114 | 20 | 50 |
| 6836 | 16,454 | 53,672 | 20 | 50 |

The normal task-zero path prices the HUD, priority queues, command
and yield after the held trigger pass. The inactive slot scan then
reaches $812B. All six posts and all six following item sweeps agree
outside the stack. Checks also cover $CF2F, $CF49, $CF4E, $DC50,
$D25A, $D36D and the first slot-one test after packing. Later
observations are assertions only. The measured cases require
stationary bounds, resident command pages, no intervening transfer
slot or blocked NMI, and the hatch as the final submission.

## Before the hatch appears

The two `--approach` runs start at the first item sweep ($00:CED7)
in 5128 and 6580. The earlier test could enter only with the hatch
already placed. Starting one field earlier also exposed a held-only
player dispatch at $00:CE75. The checks now carry one clock and one
WRAM copy in each run, including the 27 and 22 extra displays before
contact. They compare the non-stack bytes at $00:CF26, $00:812B and
the next $00:CED7. Later snapshots never supply inputs.

* The active player enters after 596 CPU clocks, excluding refresh.
  $08:9611 chooses the terminal fall with a fractional step or the
  sustained $22 action. The first route pays 682 more clocks when the
  animation jumps. On retry the action keeps charging. $BBD1 changes
  the tier only after displaying the previous palette. In 6590 the
  change costs 116 clocks and the short effect handler takes 26 more.
* The empty item pass costs 4,076 through $00:CEE4. $00:DC50 places
  the object in 5135 and 6587, after the item scan. $01:DCA3 first
  consumes it in 5136 and 6588, selecting action two, reading the
  two attributes from bank $7F and saving the vertical coordinate.
  This takes 6,490 clocks for the measured script address. A miss on
  the vertical axis costs 7,932. Horizontal misses skip the second
  axis and retain the branch cost for the sign of the first.
* The camera writes both bytes of the vertical shadows. The foreground
  crosses a page together with the background in 5139 and 6590. The
  palette trigger in 5150 and 6598 selects two rows. The first row
  begins at $0320 and the second at $03C0. Queuing both still posts
  one palette request.

This covers two unobstructed descents. An unrelated active weapon,
enemy or item requires its own visit. The initial state and external
port acknowledgements are still inputs. No whole-movie claim follows
from these checks.

## First contact with the hatch

Extending the opening check back one more item sweep originally stopped
on a live player and an unheld door in both entrances. At $01:DCD1 the
door tests the player with $08:D865. Its box has radii 12 and 13, the
player has 6 and 14, and the player's center is one pixel above the
stored Y. Contact includes equality. At Y = 732 there is still a gap
of one pixel to the door at 759. At 733 it closes. The two calls that
latch the hatch are at 5155 and 6602, from actions $08 and $22.

* $08:DC64 saves the current action, substate and descent speed. The
  mode stays unchanged until $08:9611 consumes the pending $98 on the
  next player pass. This path costs 474 additional CPU clocks.
* $01:8011 restores the normal player palette. $01:DD1B clears the
  enemy, auxiliary, item and weapon headers, then restores the hatch
  as $04FF. $08:DF3D preserves type one in the short pool, even with
  an inactive header. Skipping the two clears costs 86 fewer clocks.
* $01:DE92 writes the six maps here as well as at the end of the
  opening. The visibility pass publishes the hatch before $01:DD3A
  submits three command pairs. Their offsets wrap separately.
* The first item pass changes from active to held at $00:CFB3. Both
  entries cost 75,300 CPU clocks up to $00:CEE4 and 92,956 through
  $00:CF26 before refresh. Moving the item to another empty slot
  shifts time from the held tail to the active scan.

From this item pass onward, each check keeps the clock and WRAM
from the preceding approach through release at 5391 or 6837. The three command-ready
bits and the closing acknowledgement still come from outside the
simulation.

## Opening script before motion

The two `--approach` checks reach the held state at $00:CED7 at 5156
and 6603. They carry the same clock and non-stack memory
through the two openings, 203 moving visits, 162 stationary waits and
the releases. Each opening consumes 52 visits at $01:DD4F. The next
two interrupts acknowledge the remaining command pairs. The queue starts
with read and write offsets $16 and $1A on entry, $06 and $0A on retry.

* In each route, 36 visits count down and 15 advance to another pose.
  From $00:CED7 to $00:CF26 those paths take 23,614 and 24,188 CPU
  clocks before memory refresh. At 5179 and 6626 the script advances
  from $C8FB to $C8FE. The indexed read at $08:C6D0 reaches $C900
  and costs another six clocks. The adjacent low bytes $FD, $FE, $FF
  and $00 exercise zero, one, two and zero extra reads at $08:C6CB
  and $08:C6D0 combined.
* At 5207 and 6654, $08:C673 encounters the end marker at $C919.
  From $01:DD5C the call to $01:DE92 selects six separate map words
  from $E365 through $E36F, offset by twelve times the low seven bits
  of the door selector. This writes three columns in two rows and
  queues 96 bytes of descriptors. Closing uses paired map words.
  The terminal visit takes 64,430 CPU clocks to $00:CF26. The camera
  receives $02FF and a limit of $0510. The signed speed is $FF40.
  The first displacement occurs on the following visit.

The checks compare the intermediate display and the next item sweep
against independent observations. No later capture replaces the working
memory. The timing of the boss graphics loader still needs independent
derivation.

## Moving hatch before the stationary wait

The same `--approach` run covers 102 moving visits at 5208–5309 and
101 at 6655–6755. At $01:DD7D the hatch calls $00:DA02, subtracting
the signed speed at player +1C from a 16.8 position. A speed of
−192 advances the player down three quarters of a pixel. The test
against the lower bound uses $1E60 and $1E78 **before** the camera
moves. At 5308 there is still a pixel to go. The script changes on
the following visit.

From $00:CED7 to the return at $01:DDB3, slot zero takes 1,368 CPU
clocks in motion and 3,412 on reaching the bound. The latter path
selects action three via $08:C690, installs the first script cell
and queues one effect via $8549. In both cases the player is the
last submission. The hatch starts submitting on the next visit.

For each of the 203 samples, start at the item sweep and check
$CEE4, $CEF1, $CF1A, $CF1E and $CF26. Time agrees at every boundary
and the memory at $CF26 agrees outside the CPU stack page. The continuous check also starts at the first moving sweep of each
route. It carries that state through 183 and 182 complete displays,
respectively, until the next item sweep releases the player. The
independent per-visit checks remain useful for isolating an error.

### Downward scroll and first enemy reservation

$B560..B699 takes an 18-block row at camera Y + $E8. The existing
camera planner splits the row at map boundaries. Each segment produces
a pair of transfers, one per tile row. The [row writer](../../../XSharp.Gameplay.X2/X2LockedFallStageTasks.HatchScroll.cs)
uses both placement maps and both tile directories to fill the live
$F000 queue. Across 203 displays, 149 enqueue nothing, 28 enqueue
160 bytes and 26 enqueue 320 bytes. A synthetic case spans three
pages and crosses the VRAM boundary on each layer.

The descending band scans ten columns. At 5225 and 6673 the search
finds the unclaimed $FB6A record. The first free enemy header is at
$0D18. The placement flag changes now, while initialization has to
wait until the gate releases the enemy pool. Using only actor headers
would also admit an already claimed event on the first moving visit.

The first attempt that carried the clock through the next player
pass differed at $02EC and $02ED. A local instruction replay shows
that the JSR at $7E:2236 leaves $38 at $02ED. If a tile upload runs,
the PHA at $7E:243B replaces the pair with the final transfer length.
Passing the live descriptor lengths to the normal NMI reproduces the
DMA timing. The check includes those two stack bytes and the return
at $02FD. Only the actor stack page $0100..01FF is excluded.

## The entire stationary wait

The optional `--approach` window begins before each hatch appears.
It extends the two observer windows to 5128 through 5420 and 6580
through 6866. All 580 display states agree with the independent low
WRAM and the full memory digests. The 6,870 controller inputs, all five
domain histories, the earlier interrupt and comparison rows, the hatch
rows and all 130 earlier snapshots are unchanged. The new capture holds
2,858 WRAM samples. A muted normal-speed BSNES run took 636 seconds
including the additional hooks. Two X11 BadMatch warnings occurred.
There were no Waterbox hash mismatches. This capture produces no images.

| Route | First post at $812B | NMI | First $CE75 | First $CED7 | Release $CED7 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Entry | 1,896,954,598 | 1,897,205,754 | 1,897,221,964 | 1,897,239,320 | 1,926,185,586 |
| Retry | 2,413,716,718 | 2,413,956,970 | 2,413,973,180 | 2,413,999,102 | 2,442,944,344 |

Start from the scheduler post that closed the hatch. The next NMI
accepts one queued effect. This needs one external ready bit. $09D4
then advances one pair and the acknowledgement at $FFFE increments.
The synthetic tests also cover a busy port, an extra pair waiting,
both wraps, invalid cursors and missing or unsolicited readiness.

The same clock and memory now cross the 81 stationary displays on each
route. This covers 162 full posts and 164 item sweeps outside the stack
page. The 164 sweeps include the two releases. The observer supplies
no replacement state in that interval. The approach trace connects
this wait to the two earlier moving sweeps at 5208 and 6655.

## Closing the hatch

From $00:CED7 the [item sweep](../../../XSharp.Gameplay.X2/X2LockedFallStageTasks.Hatch.cs)
advances the held door's script. The six terrain cells use the saved Y
coordinate. The closing sprite is 16 pixels lower. Applying the release
alone at this earlier entry left the saved action at zero instead of $88
with zero HP. The first action request runs before the health test.

| Measured interval | Intrinsic clocks on both routes |
| --- | ---: |
| Item sweep to $01:DDBB, slot zero | 624 |
| Final marker to $01:DDC8 | 920 |
| Six visible maps to $01:DDCB | 40,226 |
| Queue saved action to $01:DDCF | 352 |

For the 1,434 instructions across these four intervals, 42,122 clocks
plus 31 or 32 refreshes give 43,362 on first entry and 43,402 on return.
The [camera controls](../../../XSharp.Tests/X2GateHatchTests.cs) cover
full, partial and empty transfer lists. Clipping suppresses both VRAM
rows for a cell while preserving collision. The long terrain store at
$08:CBDE can cross a bank even though the tile read at $00:B742 uses
bank $7E. A separate case covers that distinction.

The [release](../../../XSharp.Gameplay.X2/X2LockedFallStageTasks.Door.cs)
starts at [$01:DDCF](../native-code/x2/x2-intro-door.md), after the
saved action request. The second player check masks the health byte.
With zero HP the existing request survives. With bit 4 of $0A7D set,
only bit 5 is added. Otherwise the request becomes $9E, the saved
phase bit clears, and the player marker and action timer change.
In all three cases the hatch restores the signed Y speed, releases
the six held pools and retires only the three words at +0, +2 and +14.

The [CPU checks](../../../tools/parity/test_x2_gate_selection.py) and
[clock tests](../../../XSharp.Tests/X2GateDoorReleaseTests.cs) cover
first, interior and last slots, high-bit-only health and both flag paths.
Each vacant item after the door costs 242 clocks. Each vacant enemy
before the owner also costs 242 clocks. The pools have distinct strides.
An occupied intermediate slot requires a separate controller visit.
The owner preserves both integer coordinates before clearing its
previous submission flag and selecting $07:934F.

Both recorded visits execute 239 instructions. The hatch and remaining
items take 5,054 intrinsic clocks, then the enemy scan takes 848.
Four refreshes occur before $00:CEE4. One more occurs during the
first enemy scan only. This gives 6,102 elapsed clocks on first entry
and 6,062 after the checkpoint.

## The call before the fall

At $07:934F, setup takes 266 intrinsic master clocks to $00:AD18
and another 762 through its RTL. The owner has written $0040 = $0101,
load set 10, palette 5 and the player flags before checking $1F39. A
zero byte skips selection. Any other value reaches $00:8457 with
selector $26 after another 182 clocks. Both paths end with a 32-clock
JML to $00:B1A8. The actual elapsed intervals include DRAM refresh.

The dependent calls preserve the descriptor index across the RTS.
$00:848B loads from $8088,Y. Before this change, four of nine index
controls reached the next $837B six clocks early. Index $78 is the
first crossing on this read. Index $79 starts the penalty on the
initial $8087,Y read. The two costs are independent. Controls include
both boundaries and the return through zero when the index wraps.

For the active selector the offset is $A8. Calls $4D, $4F and $54
precede the primary $26. The timing caller reads the USA directory,
source cursor and block lengths. It skips the payload. The host
provides one comparison outcome at a time. A blocked NMI can occur
between comparison and branch, including the extra SEP after a word
comparison. The physical clock continues through the calls and the
[graphics scheduler](x2-mechaniloid-clock.md).

| CPU observation | First entry | Checkpoint return |
| --- | ---: | ---: |
| Hatch $01:DDCF | 1926228948 | 2442987746 |
| Enemy pass $00:CEE4 | 1926234162 | 2442992960 |
| Entry $07:934F | 1926235050 | 2442993808 |
| Entry $00:8457 | 1926236300 | 2442995058 |
| Comparison branches | 123,881 | 123,019 |
| Blocked NMI vectors during selection | 27 | 26 |
| Palette command $00:B1A8 | 1935894970 | 2452484714 |
| Decoder decision $00:812B | 1935973856 | 2452569614 |
| Loading visits after setup | 46 | 47 |

## Returning control to the live stage

The packaged checkpoint starts X at Y = 736. After the panel motion
the position is 811.75. At release the held camera region has already
seen the player at $1D28. Its request sets $1E78 to 768 with the
effective top and viewport still at 767. The next two updates move
$1E6A and $1E60 in that order. Applying the contact a frame later had
left the first moving view at 767. The door now lets the same native
region reapply its bounds on release with its ordinary contact checks.

Action $1E initializes the air pose on its first visit. $08:A76E
checks the preceding contact before $08:C61A moves X. In dry air the
displacement reaches 1,472 subpixels per update and the stored speed
stays at 1,408. The old ordinary fall moved on the setup visit. On
the return, 76 of 83 vertical positions and all 83 stored speeds
differed. Floor contact is visit 77, at 1183.5. The standing pose
starts on visit 78.

`X2Cf0HatchStageTests` checks these 83 updates with the button held
and released and follows both through the playable handoff. The
return's 83 logic visits were compared separately against the muted
BSNES capture through display 6947, omitting repeated displays only
from the logic comparison. Position, vertical speed and camera top
agree. Before the change the host with preloaded art advanced the owner
to the wait on visit 45 instead of 47, making the next two transitions
early as well. There were six phase mismatches. The first fall dispatch
is visit zero. The decoder can release its slot after the owner has
already polled on the current visit.

The floor-panel callback now distinguishes the two measured preloaded
paths. The ordinary one admits at +46 and the sustained level-two
palette at +47. The test keeps checking all 33 timer reads and both
assembly steps. Direct entry without the floor panel keeps its own
timer. With a live loader only the actual slot status decides. A
preloaded host does not model the resource decoder or its interrupts.

`TheChargedRetryMatchesTheFirstFallThroughAssembly` reads the 83 low
WRAM samples at 6865–6947 from `$XSHARP_TEST_X2_CF0/normal`, after
checking their combined SHA-256. On the retry the four owner phases,
wait timer, assembly step, player coordinates, vertical speed, standing
flag, camera top and charge palette agree. The earlier lifetime, charge
counter and complete image remain separate checks. The uncharged
package control starts at the checkpoint height and is not a comparison
against the lower initial Y of the first entrance.

## Reproduce with local inputs

The comparison uses the first private [scheduler replay](x2-mechaniloid-clock.md)
in `XSHARP_TEST_X2_CF0_INTERRUPTS` plus a second observer from reset.
Use BizHawk 2.11 on Linux, BSNESv115+, no sound from launch, 100%
throttle, no frameskip and 256 × 224 at 8:7. The observer checks
the active CX4 installation first. Both outputs stay outside Git.

```sh
python3 tools/parity/test_x2_gate_selection.py
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_PORTS" --ports \
    --capture --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X2" --compare "$CF0_NORMAL"
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_PORTS" --ports
dotnet test XSharp.Tests --filter 'FullyQualifiedName~X2MechaniloidCarriesThePortWait|FullyQualifiedName~X2PortSelectionTests|FullyQualifiedName~X2GateDoorReleaseTests'
```

The second observer ran for 6,870 fields. Five domain histories and
66 low-WRAM samples matched the independent normal replay. There were two
X11 BadMatch warnings and no Waterbox hash mismatch.
These port observations do not compare images.

For the January 1 check, two fresh runs from reset reproduced the
[paired result](cf-0/paired.json) through 10,350 fields each. The
normal and individually stepped runs matched the recorded RGBA,
controller, low-WRAM and domain digests. The independent interrupt
observer also matched the fresh normal run through 6,920 fields and
165 low-WRAM samples. These comparisons check the reference runs.
The ordinary XSharp host still needs to derive the transfer itself.

```sh
export CF0_NORMAL="$XSHARP_TEST_X2_CF0/normal"
python3 tools/parity/test_x2_mechaniloid_recording.py ControllerReference.test_private_replay_when_available
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_INTERRUPTS" --compare "$CF0_NORMAL"
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_PORTS" --ports --compare "$CF0_NORMAL"
```

To add the earlier sweep, choose a fresh private directory. The original
port observer remains usable without hatch samples.

```sh
export XSHARP_TEST_X2_CF0_PORTS="$CF0_HATCH"
python3 tools/parity/linux_x2_mechaniloid_clock.py "$XSHARP_TEST_X2_CF0_PORTS" --hatch \
    --capture --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X2" --compare "$CF0_NORMAL"
python3 tools/parity/test_x2_mechaniloid_recording.py
python3 tools/parity/test_x2_gate_selection.py
dotnet test XSharp.Tests --filter 'FullyQualifiedName~X2GateHatch|FullyQualifiedName~X2GateDoorRelease|FullyQualifiedName~X2MechaniloidCarriesThePortWait'
```

For the full wait use a fresh `XSHARP_TEST_X2_CF0_PORTS` directory
and replace `--hatch` with `--approach` in the capture command. To check
an existing capture, omit `--capture`, `--emulator` and `--rom`.
The same C# tests accept either recording. The earlier controls remain
available with their original observers.

The muted BSNES run with `--hatch` started at power-on. Its 6,870 inputs,
five domain histories, interrupt and comparison logs and all 110 earlier
samples matched the original observer byte for byte. The additional
20 samples have a distinct digest. Both control windows matched the
independent normal run. There were two X11 BadMatch warnings and no
Waterbox hash mismatch.

With these samples the test initializes the work area at $00:CED7
on display 5388 or 6834 and carries it through the next three
acknowledgements. It checks the intermediate hatch clocks on the
opening and compares both memory outside the CPU stack and time at
$01:DDCF. The older trace starts at $01:DDCF.
In either case the test uses the same work area to check the clock
at $00:CEE4 and the clock and memory outside the CPU stack at $07:934F.
The same work area carries the actor request to the wrapper check.
The subsequent control bits choose each comparison branch. Branch
addresses and times, vector entries, service calls and returns are
checked outputs. Neither the clock nor the actor state is restored
from later observations to correct a difference. The named snapshot
round trip during the fall retains the active task.

Remaining work includes deriving the initial receiving-side state and
each comparison from control timing alone, prehistory before the slot post,
automatic integration in the ordinary gameplay host and the full set
of graphics and actor fields. The wrapper supports nonzero heads and
uninterrupted walks between transfers. An unsupported interruption in
the walk stops this path explicitly. No whole-recording verification
is claimed.
