# P01 and G08 · Continuous X2 Moth gameplay

The CPU predicts **two blocked displays on Neons and none on Burner**
through display 495. The Neons camera holds the old post on 484.
The task yield holds it on 491. Eleven other interrupts arrive
inside the transfer worker after the old post was cleared. All
eleven admit the next player visit on that same display.

The [replay](../../../tools/parity/native_x2_moth_gameplay.py) starts
from each recording's [initial CPU and RAM](p01-moth-boot.md), the
X2 USA image and the controller log. It calculates the [transfer
schedule](p01-moth-modes.md) and carries the [READY state](p01-moth-ready.md)
through 188, rebuilds the two map directories, active links and
selector-zero resource metadata, then predicts the entire interval.
No subsequent frame observation supplies a clock, register, worker
cursor, upload length, random seed, admission or interrupt PC.

## Complete interval from the saved state

Each route covers low WRAM at all **496** samples including the
starting state. Count 24 samples through 23, 165 in READY through
188 and 307 in gameplay. That is 4,063,232 byte comparisons each.
The nine shared callbacks through the first player entry at 189
count once. The totals are 10,944 PC and register sets on Neons and
11,231 on Burner. Adding 165 READY transfers per entrance to the
gameplay counts gives 2,680 DMA starts across both routes. Each
category agrees with the [paired original observations](p01-moth-entry.md).
The paired controls preserve the emulator's load warnings there.

## Independent checks on displays 189 through 495

Normal and individually advanced playbacks agree with **15,957**
predicted callbacks. Each test compares the PC, master clock,
beam, A, X, Y, P, D, DBR and S. At each NMI it also checks the stacked
PC, status, pending post and three controller words. The 2,350
channel-zero starts agree on class, length and clock. All 614 samples
match all 8,192 bytes of low WRAM. Counts below are per route,
without doubling the work for the two playback modes.

| Observation | Neons (MN) | Burner (MB) |
| --- | ---: | ---: |
| CPU callbacks | 7,835 | 8,122 |
| Admitted player visits and commands | 305 | 307 |
| Low-WRAM bytes compared | 2,514,944 | 2,514,944 |
| NMI CPU clocks to RTI | 2,860,296 | 2,922,754 |
| DMA master clocks | 2,235,306 | 2,406,590 |
| Meter CPU clocks | 3,170,780 | 4,510,730 |
| List CPU clocks | 4,624,394 | 4,342,766 |
| Submitted records | 2,179 | 2,037 |
| Components examined | 12,754 | 13,470 |
| HG51B cycles | 1,880,874 | 1,947,088 |
| Page reads | 2,821 | 3,053 |
| Command reads | 27,575 | 28,531 |
| Wrapper CPU clocks including retries | 2,539,248 | 2,633,016 |

The first player calls both enter `$CEA4` at 16,102 usable
clocks after line 225. They reach `$CEA8` at 32,750 and 52,792.
The two routes already differ by 20,042 clocks here. The first
`$CF49` arrivals retain that difference at 68,356 and 88,398.
The `$D25A` to `$D36D` meter interval costs 10,396 on all
305 Neons visits. Burner uses 10,396 on 16 visits, 14,894 on
131 and 14,958 on 160. The two longer paths exceed the ordinary
HUD assumed by the published `999a448e` sprite preparation helper.

From `$D36D` to `$7E:2680` the player and two visible fixed
records bring base work to 6,890. Each additional priority record
adds 1,996. The [resident command model](p01-moth-cx4.md) uses
the actual submission writes and HG51B work. With both status loops
included, the wrapper costs 708 plus 78 per additional poll.
Each return feeds the following CPU work and wait loop.

## Which interrupts retain the post

The ordinary `$8100` and `$8103` waits account for 303 MN and
298 MB vectors. Every other vector is below. Positions count usable
master clocks relative to line 225 H0. Sample means the poll before
the final CPU cycle. H6 is the first eligible sample. The vector
callback follows completion by 94 clocks.

| Route | Display | Instruction | Start | Sample | End | Vector | Saved PC | Post |
| --- | ---: | --- | ---: | ---: | ---: | ---: | --- | --- |
| MN | 484 | 00DD15 | -6 | 10 | 18 | 112 | 00DD18 | blocked |
| MN | 491 | 00817C | 4 | 20 | 26 | 120 | 00817E | blocked |
| MN | 494 | 00B31D | 8 | 16 | 24 | 118 | 00B31E | retained |
| MN | 495 | 00B317 | 0 | 40 | 48 | 142 | 00B319 | retained |
| MB | 485 | 00B2ED | -2 | 22 | 30 | 124 | 00B2EF | retained |
| MB | 486 | 008186 | 6 | 30 | 38 | 132 | 008189 | retained |
| MB | 487 | 00B2EB | -8 | 16 | 24 | 118 | 00B2ED | retained |
| MB | 490 | 00B327 | -38 | 8 | 16 | 110 | 00B329 | retained |
| MB | 491 | 00B332 | 4 | 12 | 20 | 114 | 00B334 | retained |
| MB | 492 | 00B2E8 | -8 | 16 | 24 | 118 | 00B2EA | retained |
| MB | 493 | 00B2AB | -14 | 26 | 34 | 128 | 00B2AD | retained |
| MB | 494 | 00B317 | -14 | 26 | 34 | 128 | 00B319 | retained |
| MB | 495 | 00B294 | 10 | 30 | 38 | 132 | 00B295 | retained |

* On MN 484, `$DD18` resumes the ninth column. The task reaches
  `$D25A` at 8,958 and `$D2AA` at 53,138. See the
  [player timer controls](p01-moth-hold.md).
* On MN 490, `$D2AA` occurs at 345,760. The next 1,132 clocks
  put `$817C` four clocks **inside** display 491, ahead of the
  interrupt callback. SEP samples at H20 and completes at H26.
  The vector enters at H120. After RTI at 5,338 the task resumes
  at `$817E` at 5,390. The `$812B` clear arrives at 8,824.
  Neither held interrupt performs DMA or admits another player visit.
* The worker runs after `$812B`. An interrupt there posts with
  DMA enabled. Its return continues the interrupted instruction
  stream. The next set post at `$8186` saves slot six
  at `$819D` and returns to `$80F8` without clearing the post.
  The scheduler can admit task zero immediately. On MN 494 the
  accepted INY uses an eight-clock PC read instead of its six-clock
  idle. The resulting continuation is `$B31E` at vector H118.

## State boundaries and limits

The attribute table at `$7F:8300` matters even when callback
times agree. The stage 01 load set supplies the high metadata used
by the hanging actor on MN 289. For the `$B2F7` comparison, the
word produced by `$00:A151` equals the word in both initial states
and reproduces carry across the worker polls. The same archive check
covers every reconstructed load-set byte, including `$7F:830A`.
This establishes initial values without identifying their last writer.
The model also assumes the [ready peripheral](p01-moth-nmi.md)
and resident command pages throughout the measured interval.

The field sample and interrupt stack belong to distinct instants.
For example, at the start of MB 485 the word store at `$B2ED`
has begun but has not committed to low WRAM. Use the earlier bytes
for the observation at H0, complete the CPU operation, and then
deliver the interrupt. The pre-instruction copy is valid for these
observed crossings. Other bus alignments need their own checks.

The [receipt](p01-moth-gameplay.json) records selected callback
offsets in the order display, saved PC, vector, RTI, `$8105`,
`$CE75`, `$CEA4`, `$CEA8`, `$CF49`, `$D25A`, `$D36D`,
`$7E:2680`, `$D2AA`, `$812B`. A missing callback remains null.
No observations after display 495 are asserted.

Run `python3 -B tools/parity/native_x2_moth_gameplay.py` for the
published arithmetic. For both private playbacks, supply
`--moth-pairs PAIRS --reference-dir ROOT` as in the
[entry study](p01-moth-entry.md). Add `--write` to regenerate.
The optional replay test uses `XSHARP_TEST_MOTH_PAIRS` and
`XSHARP_TEST_SCENE_DIR`. Keep images, movie states, low WRAM and
transfer contents private. This test covers the original CPU
schedule. It does not run a managed stage or compare rendered output.
