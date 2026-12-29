# P01 · Entering Moth Stage from an active transfer in X2 USA

**ENG-20261229-02.** Both entrances already have a running task at
sample zero. They reach the first player call at **the same clock**.
The first difference among the measured player entry and return clocks
is at `$00:CEA8` after that call. Apply the resulting requests at the
next admitted NMI. A delay chosen by stage or movie cannot model the
difference between the entrances.

## Starting state and admission

- The CPU reports `$00:83FA` on the initial sample at V225 H0. This is
  the displacement byte of `BNE` at `$00:83F9` (file `$0003F9`).
  Stacked P is `$65`, A is eight bits and X and Y are sixteen. Z is
  clear after the nonzero count. D is zero, DBR is six and S moves
  from `$0135` to `$0131` on entry. The first vector callback follows
  after 114 master clocks and stacks `$00:83DF`. The [port loop](../native-code/x2/x2-service-008457.md)
  owns this interval. Its contents are immaterial here.
- Recover the field **from the initial master counter alone**. In
  this BSNESv115+ NTSC mode take the even field at power-on as zero.
  Subtract 225 × 1,364 from the counter and divide by 714,732,
  the length of two non-interlaced fields. A remainder below 357,368
  selects the even field. Otherwise subtract 357,368 and select the
  odd field. The residual is H in master clocks at V225. Both starts
  give odd parity and zero residual. This uses the counter preserved
  in the state. A low-WRAM block or a newly zeroed clock cannot
  establish the same phase.
- All later CPU and port callbacks are independent checks of that
  choice. Three X3 controls at V225 also agree with the parity and
  half-dot inferred from their callbacks. This predicts the beam
  grid. The arrival of an instruction on that grid still depends
  on the interrupted work and the handler.
- The first **23** vectors find `$09CE=FF`. The return PCs fall at
  `$83DF` once, `$83EB` eleven times, `$83EE` ten times and `$83CA`
  once. None admits a new pass. On display 23 the task yields, the
  [scheduler](../native-code/x2/x2-boot-scheduler.md) checks six
  descriptors at `$00:811F` and clears the post at `$00:812B`.
  At 24 the new post reaches `$00:8105 INC $09CB`.

## How the first player task becomes eligible

The [READY gate](../native-code/x2/x2-shared-0098b7.md) is independent
of post admission. Starting from sample 23, a separate 65C816 execution
of `$00:9785` performs the one-time setup and 164 repeated updates.
On the repeated path it dispatches the effects, updates the two cameras,
prepares the display and only then tests `$1CF8`. The draw byte at
`$1D06` is nonzero on 130 updates, from 58 through 187. At 188 the last
effect slot is clear. The CPU writes `$D2=04`, clears `$D3` and increments
`$1F39`. The following dispatch reaches `$00:98D6`.

This control compares all 32 bytes of the slot and five phase bytes on
every pass, 6,105 comparisons per route. It supplies a ready device and
observes the single seed request without retaining a store to `$70:0006`.
Its purpose is to recover the gate. Timing comes from the separate
emulator observations. The first 138 low-WRAM samples agree across
routes. The data differ from sample 138, before the clock changes.

At 189 the [player path](../native-code/x2/x2-life-cycle.md) reaches
the update gate, the RNG call at `$00:98FB`, `$00:CE75`, `INC $09CC` at
`$00:CE8C` and `$00:CEA4 JSL $089428`. All 165 earlier admitted passes
and this first player pass enter with only the 544-byte OAM DMA.

## Who builds the first two lists

- The neons route publishes two descriptors at
  [`$08:CA56`](../native-code/x2/x2-service-08c9b8.md). With D at
  `$09D8` and DBR at five, a byte store advances the exclusive cursor
  `$A4` from zero to 16. The burner route first commits 16 bytes at
  [`$00:8773`](../native-code/x2/x2-shared-008707.md). Its `$08:CA56`
  then advances the cursor to 32. Both writes precede `$00:CEA8`.
- At 190 the neons transfers are 544, 224 and 64 bytes in order.
  Burner issues 544, 96, 384, 64, 224 and 64. The 96-byte CGRAM transfer
  requires `$A1=0` and nonzero `$A2`. When `$A1` is set, the 512-byte
  transfer takes priority. Each eight-byte general descriptor drives
  one transfer. All of these transfers use channel zero.
- On 211, [`$00:B696`](../native-code/x2/x2-shared-00b441.md) writes
  160 to `$00A6` with 16-bit A and DBR `$18`. On 212 the first tile
  list transfers 64, 64, 8 and 8 bytes. Four four-byte headers account
  for the other 16 cursor bytes. Using the entire cursor as DMA length
  overcharges the work.

From neons to burner the recorded player return at 189 moves later by
20,642 master clocks. The scheduler clear moves by 25,910. At 190
the vector is 14 clocks earlier, RTI is 6,320 later and the first
player call is 6,360 later. These are diagnostic differences between
two native paths. Neither is an offset to add to the managed clock.

## Controls through display 495

Each cell counts transfers and payload bytes. The checks reconstruct
the DMA sizes at the channel trigger, verify the observed destination
and match queue consumption to the pending post on every display.

| Transfer | Neons | Burner |
| --- | ---: | ---: |
| OAM | 470 / 255,680 | 472 / 256,768 |
| Full CGRAM | 24 / 12,288 | 38 / 19,456 |
| Partial CGRAM | 124 / 11,904 | 88 / 8,448 |
| General VRAM | 171 / 61,152 | 195 / 73,856 |
| Tile strips | 522 / 24,464 | 576 / 28,224 |

| Diagnostic | Neons | Burner |
| --- | ---: | ---: |
| CPU callbacks in each paired run | 10,944 | 11,231 |
| Initial register row plus writes | 13,253 | 13,558 |
| Additional producer callbacks | 396 | 393 |
| Passes at `$8105` | 470 | 472 |
| Player calls at `$CEA4` | 305 | 307 |
| Player calls during 484–495 | 10 | 12 |

The [two held posts](p01-moth-interrupt.md) at 484 and 491 remain
specific to the neons path within these observations. A later callback
can execute before the vector on the same display. At 491, `$00:817C`
precedes `$7E:2000`. Select the vector by PC, not by row position.
The continuous, unpaced engine comparison from the starting state
remains open.

## Reproduction

Two normal and two individually advanced read-only movie runs use
muted BizHawk 2.11 on Linux with Xvfb, BSNESv115+ and CX4. Each pair
agrees on 496 samples, all measured CPU and write callbacks and 21
chosen images and domain checks. A third pass per route enables
additional producer hooks. All common CPU and write rows still agree.
The [receipt](p01-moth-entry.json) records the executable, module,
warnings and totals. No replay, state, image or transfer contents are
needed for the public check.

Run `python3 -B tools/parity/linux_x2_moth_entry.py`. With the private
evidence, add `--private DIR --reference-dir ROOT`. Use `MN` and `MB`
subdirectories containing `normal`, `paused-a` and `writers`. ROOT
contains each reference recording directory with `scene-memory.bin`.
To record from scratch, use a fresh DIR and add `--capture --emulator
EXE --movies FOLDER --rom SFC --cx4 FIRMWARE`. Add `--write` only to
regenerate the two public files after all comparisons.
