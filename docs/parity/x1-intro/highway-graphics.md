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

* `transfers0` accepts one input per video tick after the READY handoff.
  Before this change the first motion divergence was at 494. There is
  now one decoder hold through 1399. Restoring during every one of the
  first three queues preserves all 2,182 recorded scene samples and the
  entire player trace. Save continuity also covers samples where the
  simulation has already diverged from the console.
* `main0` and `main2` are diagnostics. They supply the original main-task
  waits using the preceding `$0B9D` flag. The separate decoder runs on
  engine inputs and decides for itself whether its last poll overran.
  The group, descriptor, busy bit and tile count agree on all 60 and 42
  active samples respectively. This isolates the decoder from unrelated
  work that postpones a gameplay update. The externally paced tests
  cannot establish autonomous parity.

### First outstanding main-task delay

At 1399 the stack words at `$013A`, `$0136` and `$0134` are `$9AA5`,
`$D58D` and `$D637`. The OAM pass has reached the Gun Volt slot at
`$0F28`. The recipe at `$8D:8EDC` points to `$8E:DAEF` with 37 parts.
The cursor at `$8E:DB47` has consumed 22 of them, leaving 15. The next
video interval catches the interrupted OBJ horizontal check at
`$80:D7A7`. At 1400 the console resumes this work before another stage
dispatch. XSharp advances gameplay instead.

This pass also includes two terrain operations by Crusher and a new
burst of six debris slots alongside six older pieces. These hidden
controllers and the allocator still cost time. At 1399 the six searches
from `$82:82D3` pass 92 occupied slots in total. At 1395 they pass 69.
The earlier update completed with 68 drawn parts compared with 65 at
1399. A threshold on visible parts alone cannot explain the delay.
The model still needs controller, allocation and OAM work between polls.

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

To model this case, retain each poll's cumulative cost and account for
decoder work from the video boundary through the next poll before
admitting work for the next stage update. When the main pass overruns,
resume the unfinished pass with a fresh video interval, including the
remaining OAM work. The two adjacent holds have distinct causes.
The traffic/exhaust rates above do not describe the Road Attacker
controller, its driver, damage flicker, shot or its debris. Validate
those costs separately before enabling the group. The group 8 carrier
uses the [separate arrival budget](arrival-decode.md).
