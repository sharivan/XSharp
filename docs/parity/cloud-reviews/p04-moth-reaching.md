# P04 • X2 Moth, reaching the capsule

On input **105** the CPU finishes the preceding sprite command.
It services the interrupt after restoring NMITIMEN and resumes
at $00:D2AA. X gets no new player visit. The first repeated
counter with unfinished actor work comes later, at **284**.
The remaining task then moves the camera three pixels while
X stays in place.

The [CPU model](../../../tools/parity/native_x2_moth_reaching.py)
runs from the archived start of *Moth Stage (reaching the
capsule)* and all 967 P1 inputs. It checks **7,929,856
bytes** across the 968 low-WRAM samples, including the initial
state. The [receipt](p04-moth-reaching.json) separates the 824
ordinary polls, 104 returns to interrupted tasks with an empty
post and 39 with an outstanding post. All 927 visits to $00:CEA4
agree with the measured increments of $09CB. None of the 40
repeats starts a player visit.

## First differences in XSharp

The movie review at `999a448e` first differs on camera, charge
clock, charge palette timer, image timer, logic counter, position
and RNG at 105. These fields all stay fixed on that input. Player
coordinates below use 1/256 pixel and camera coordinates use
integer pixels. Display numbers include sample zero at startup.

| Sample | $09CB | X, Y | Camera | RNG | Image timer | Charge, palette |
|---|---:|---|---|---|---:|---|
| 103 | 31 | 210688, 220023 | 695, 731 | $1FC1 | 3 | 182, 1 |
| 104 | 32 | 211573, 221495 | 698, 737 | $5F20 | 2 | 183, 2 |
| 105 | 32 | 211573, 221495 | 698, 737 | $5F20 | 2 | 183, 2 |
| 106 | 33 | 212458, 222967 | 701, 742 | $B39B | 1 | 184, 1 |
| 114 | 41 | 219538, 234743 | 729, 760 | $AD8D | 1 | 192, 1 |
| 115 | 41 | 219538, 234743 | 729, 760 | $AD8D | 1 | 192, 1 |
| 116 | 42 | 220423, 236215 | 733, 760 | $0895 | 4 | 193, 2 |
| 283 | 208 | 353769, 224784 | 1250, 760 | $3EEE | 3 | 200, 0 |
| 284 | 208 | 353769, 224784 | 1253, 760 | $2340 | 3 | 200, 0 |

The later paired clock in that revision accepts the prefix through
283 with holds at 105, 115 and 282. Its
`OnlyAnExplicitPrefixCanStopBeforeAnIncompleteActorUpdate` test
also confirms rejection at 284. This agrees with the first actor
continuation below. The old whole-scene comparison and the
prefix clock exercise different paths. The
[first missing controller fields at 449](p04-moth-wait.md)
need the capsule wait action as well.

## Establish the first vector

[Burner 797](p01-moth-slope.md) and reaching 0 share the full low
sample. The model reads the reaching save directly. Its V225 H0
counter is 2,513,304,612 on an even field. PC $00:8102 and
MAR $00:8101 place the CPU in the first operand read of
`LDA $09CE`. A=$0100, X=$FF, Y=0, P=$36, D=0, DB=$06 and S=$02FF.
The two saved Linux 2.11 Waterbox return addresses at offsets
+$ED8 and +$F28 select the first half of that slow read. The
device divider confirms the phase with no outstanding advance.
Eight clocks for the opcode and four for the operand leave
20 clocks in the instruction. The first vector arrives 114 clocks
after H0 and stacks $00:8103.

Restore the event links, active load set $0C, other bookkeeping
and acknowledgment from the archive. Rebuild both map layers.
Check the bindings and relocated code against the saved copies.
Only after the final task does the test read the independent
low-WRAM samples. Neither the later PCs nor the hold indices
supply the timing calculation.

## Finish a masked command before vectoring

All CPU offsets below exclude 40 refresh clocks per line. At 104
the handler resumes the decoder at $00:B30B. The player runs
once. The [resident command](p01-moth-cx4.md) at $7E:2680
has ten page-selection reads and 118 command reads. The extra
126 retries at 78 clocks each place the return past V225.
The wrapper masks NMI at $7E:26A4, then restores $4200 at
$7E:26D1. Its masked interval leaves low WRAM intact.
$7E:26D4 starts 4,094 clocks into the next field, samples
at +4,130 and completes the RTL at +4,138. Native entry adds
94 clocks. The vector is at +4,232 usable clocks or +4,352
including refresh.

| Issuing input | Submissions | Parts | CX4 ticks | Entry | Retry clocks | RTL after H0 |
|---|---:|---:|---:|---:|---:|---:|
| 104 | 8 | 64 | 8603 | 340486 | 9828 | 4138 |
| 342 | 25 | 67 | 10041 | 343516 | 10764 | 8104 |
| 350 | 26 | 70 | 10197 | 346622 | 12948 | 13394 |
| 368 | 15 | 39 | 6342 | 346184 | 6786 | 6794 |
| 371 | 14 | 32 | 5611 | 339052 | 7332 | 204 |

At 105 the pending post blocks all channel-zero transfers.
At 115 the interrupted decoder instead resumes at $00:B2E1
after three transfers. It reaches $00:8125 without starting a
player pass. The two stationary observations require independent
tests for the post and the task's remaining work.

## Split tasks and the camera

* At 281, `INC` at $00:D397 is interrupted after two submissions.
  Resume at $00:D399, retain those two and add ten at 282.
  The [receipt](p04-moth-reaching.json) gives the two counts for
  all 22 split lists. Their meter and packing
  intervals exclude the interrupt handler.
* At 283, the player and the foreground camera reach different
  points of the same pass. The branch at $08:D870 begins at +8,
  samples at +24 and ends at +30. The vector at +124 retains
  D=$0F58 for [actor $64](../native-code/x2/x2-actor-64.md).
  Return at $08:D875 with byte A and word indexes. The rest of
  the pass reaches $00:CF49 at 284. The same logic count spans
  176 changed bytes at $09D0..1E61. These include two RNG bytes,
  $0A01..02, four fixed-slot bytes, 167 effect bytes and $1E5D.
* The ten repeats with actor work are 284 through 300 on even
  inputs, plus 308. A rule that merely skips all work when the
  logic count repeats loses the tail on each of these inputs.
* Nine resumed commands enter before the end of V240. At 310 the
  page poll itself meets the short line. At 312 and 360 it falls
  during the busy command. The latter two debits are 12,272 and
  9,544 clocks. Shorten only the affected interval.
* At 373 a word PHY at $00:B2CD puts the high byte at $02BE four
  clocks before H0 and the low byte four clocks after H0. At 375
  another instruction, $00:817C, begins at +6 before the vector.
  The return PC for that interrupt is $00:817E.

## Window and transfer timing

Channels 7 and 6 become active at 497. The NMI selects the active
lists before the next task stages the following pair. Reuse the
[two-channel window requests](p04-catfish-climb.md) for
312 inputs through 808. The
69,912 HDMA halts cost 2,310,042 clocks,
including 837,830 before idle. Advance the CX4
status reads individually in these fields. At each line boundary
allow for the remainder of a four-clock read half or a six-clock
taken-branch idle before testing elapsed device ticks.

At 636, $08:C9DF reads through `(d),Y` with D=$0D18 and
16-bit A and indexes. The eight CPU steps cost
8, 8, 6, 8, 8, 6, 8 and 8 clocks. The unaligned direct page
adds the first idle before the two pointer reads. Indexing adds
the second idle after them. An HDMA request arrives 24 clocks
after the instruction begins, at usable offset 76,528. Putting
both idles first preserves the 60-clock CPU sum but changes this
halt from 30 to 32 clocks. In a separate timing control that
order moves command entry from 151,778 to 151,814, gives one
page read instead of two and changes the stacked PC at 637
from $00:8100 to $00:8103.

The [Linux callbacks](../../../tools/parity/linux_x2_moth_reaching.py)
place the load at V20 H270, absolute clock 2,740,310,848,
with D=$0D18 and P=$04. At 637 the $7E:2000 vector arrives
at clock 2,740,589,496 with $00:8100 stacked. The callback
times provide an independent check on the order of the idles.

Task three first restores S=$01FD and returns to $00:E6C5 at
586. The NMI and foreground block moves each take 52 clocks
per byte. Across the route, 2,483 DMA requests account for
812,310 bytes. The 927 commands use 7,496 submissions,
48,369 component visits and 6,792,400
CX4 ticks. The receipt stores counts, addresses and state
comparisons. It contains no transfer payloads.

## Reproduce

Run `python -m unittest test_x2_moth_reaching` in `tools/parity`.
Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to repeat
the private playback. For the optional [callback comparison](../../../tools/parity/native_x2_moth_reaching_sites.py),
also set `XSHARP_TEST_X2_REACH_PAIR` to the directory holding
the normal and paused-a logs. Each mode supplies 288,844
callbacks at 267 distinct sites, including the two expanded
status loops and the detailed scheduler wait on inputs 630–647.
Compare each PC, timestamp, beam position and CPU register
set. Check the interrupted PC and status, handler post and
pad at RTI. Compare each transfer by kind, length and clock.
The core replay uses the pinned game, save and input log.
Rendered output, desktop frame timing and a continuous managed
replay beyond the incomplete actor boundary remain separate.
