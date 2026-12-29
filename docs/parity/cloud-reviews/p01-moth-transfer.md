# P01 · From the active X2 Moth transfer to the first admitted task

Start from the [initial CPU and beam state](p01-moth-entry.md). Keep
the pending post through **23** interrupts. At the next one the CPU
stacks `$00:8103`, executes a normal handler with one 544-byte transfer
and reaches `$00:8105`. Both Moth entrances give the same result.

The test supplies the remaining branch time, lengths and the number of
poll attempts for each external comparison. It computes interrupt
positions and times separately. The supplied attempt counts still
depend on device response, including any time the CPU spent inside an
interrupt. The separate [receiver model](p01-moth-receiver.md)
now predicts those responses directly from the saved state through
the first terminal header. The [two remaining mode changes](p01-moth-modes.md)
extend the independent prediction to admission. The supplied counts
remain a separate cross-check here.

## Inputs to the clock

- The first callback places the entry 114 master clocks after the
  starting observation. The native interrupt and long jump take 94.
  The residual **20** clocks of the already executing `BNE` are thus
  a measured entrance condition. The first vector is a calibration
  check. The 23 following vector times and all 24 RTIs are comparisons.
- The clock reads the initial X count and Y cursor. For later blocks it
  takes lengths and per-comparison attempt counts from grouped CPU
  visits. It discards absolute hook times and interrupt markers from
  that input. A poll interrupted between `CMP` and `BNE` contributes
  to one logical comparison even if it spans two display samples.
- The additional hooks group consecutive calls by PC and retain only
  the first and last clocks and the number of visits per group. They
  never read the transfer data. Ordinary state, register and image
  checks run separately. All **34,983 groups** up to and
  including the first admission agree in both captures. These represent
  129,498 hook invocations per route. Interior timestamps
  of repeated instructions are not individual comparisons.

## Instruction and clock rules

[Transfer control](../native-code/x2/x2-service-008457.md) runs with
direct page zero and DBR six. In bank zero the LoROM offset for these
sites is the low word minus `$8000`. The table gives intrinsic master
clocks before refresh or interruption.

| PC | File | Execution rule | Clocks |
| --- | --- | --- | ---: |
| `$00:83DF` | `$0003DF` | `XBA`, long indexed read, `INY`, taken `BPL`, `XBA`. A8 and X16. A cursor wrap resets Y and increments the bank byte. | 124, or 180 at rollover |
| `$00:83EB` | `$0003EB` | `CMP $2140` tests the sequence. `BNE` repeats while Z is clear. | 52 on a retry, 46 on success |
| `$00:83F0` | `$0003F0` | `INC A`, `REP #$20`, word store at `$83F3` and `SEP #$20`. X stays 16 bits. | 94 |
| `$00:83F8` | `$0003F8` | `DEX` and `BNE`. At zero compare the last sequence at `$83FB`. | 36 taken, 30 at zero |
| `$00:83BB` | `$0003BB` | Submit mode, widen A, compare at `$83C5`, narrow A, retry on mismatch. | 180 on a retry |
| `$00:8404` | `$000404` | Count and destination, with the header token on the stack. The observed headers do not straddle a bank. | 670 to `$8447` |
| `$00:844C` | `$00044C` | `BVS` selects a nonempty block with a primed first write. The other path narrows both widths and returns. | 22 to `$83D0`, 94 to `$8456` |

There is one cursor rollover in the initial block. The full path has
8,265 word stores, 102,606 sequence
comparisons, 60 final comparisons,
137 header comparisons and 906
readiness comparisons. Polling at a fixed cost per store loses both
the return PC and the phase.

## Interrupts and handoff

The model uses 1,324 available clocks per ordinary line and removes
four on scanline 240 of each odd field. It restores 40 master clocks
for each crossed refresh at H = 538 minus the line origin modulo eight. Test the
pending interrupt **before the last CPU cycle** from H6. For a
taken branch the final cycle costs six. The readiness compare can
also be interrupted after `SEP` at `$00:83CA`.

The held handler samples the auto-read flag at a fixed instruction
offset. The first divider edge is the first multiple of 256 at or
after H130. Ready follows 33 half-periods of 128 clocks later.
Each failed check adds 66 clocks. Counts range from 42 through 46
retries over the 23 held posts. Those waits follow the absolute
beam without controller timestamps.

The dependent return at `$00:8498` advances to the next entry, then
returns through `$00:849C` to the head. The last return reaches the
[task yield](../native-code/x2/x2-life-cycle.md) at `$00:963E`.
The [scheduler](../native-code/x2/x2-boot-scheduler.md) saves a
one-scan suspension, advances past five empty slots and tests the
sixth descriptor at `$00:811F`. `STZ $09CE` at `$00:812B` clears
the old post. The idle loop alternates a 32-clock load with a
22-clock taken branch. At 24 the interrupted branch still uses the
old Z flag. It takes a further load and untaken branch to admit work.

The total from the starting sample to the first `INC $09CB` is
**8,231,784 master clocks**. CPU, handler and DMA work
account for 7,990,384. The other 241,400
are 6,035 refresh stalls. The following [READY setup and repeated
passes](p01-moth-entry.md) are now timed [through player entry](p01-moth-ready.md). This control is specific to X2 USA. The [Frost Shield
clock](p02-frost-clock.md) shares the ordinary inhibited-handler
timing model in X3. The games have different scheduler addresses.

## Reproduction

Run `python3 -B tools/parity/native_x2_moth_transfer.py` for the
[aggregate check](p01-moth-transfer.json). To repeat the clock
comparison provide `--private DIR --moth-pairs PAIRS --reference-dir
ROOT`. PAIRS and ROOT are the private input directories from the
[longer Moth control](p01-moth-entry.md). DIR holds `MN` in normal
mode and `MB` individually advanced. The common beam and RAM rows
must also agree with the longer controls. The two additional runs
agree on 24 image pairs, all domains and the grouped callbacks.

To make the two short runs in a new directory, also supply
`--capture --emulator EXE --movies FOLDER --rom SFC --cx4 FIRMWARE`.
Use `--write` only with the complete evidence to regenerate both
public files. The receipt includes the playback warnings and build
identifiers. Keep all captures and input files outside Git.
