# P04 • Begin from the first interrupted wait through the return to task zero

The [timing check](../../../tools/parity/test_x3_begin_clock.py)
extends the [interlude control](../native-x3-catfish-interlude/README.md).
The long operation in Catfish Begin occupies one scheduler pass. The CPU
takes 36 inhibited NMIs at observations 39–74, resumes at $00:998C,
clears the outstanding post at $00:812E and waits at $00:8103. The
next regular vector at observation 75 saves $00:8106.

## What determines the result

The [model](../../../tools/parity/native_x3_begin_clock.py) takes the
counters and beam positions of the vectors at 38 and 39. They fix V225 H0
of field 39 at counter 4,042,116,360 with even parity. The first vector
is already at $00:8455, past the successful branch. For the rest of the
operation the external input consists of counts of consecutive comparisons
at four CPU addresses. Counts split by a vector are reunited. The model
discards their timestamps and the locations of all interruptions.

| Comparison | Calls | CPU clocks for one retry |
| --- | ---: | ---: |
| $00:8450 | 161,427 | 52 |
| $00:8460 | 148 | 52 |
| $00:84AC | 308 | 52 |
| $00:842A | 1,477 | 218 nested or 250 on the tail |

The counts identify ten blocks, including the one interrupted at entry.
The first three setup loops reach $842A 387 times each. The fourth
takes the second mode comparison and reaches $842A 316 times. The saved
Y at $0138 runs from $CB through $CE before the final return to $84E7.
Each indexed load at $84FD crosses a page after the increment at $850B.
The test reads the saved Y only while that stack frame is active.

The model regenerates 52,147 callback groups covering 202,447 visits.
For each group it checks PC, first and last clock and count. It also
checks the saved PC, Z, X and stack pointer at each vector. Timing
does not identify the external contents. The model never reads them or
uses any device-port values. Predicting the wait counts themselves and
the interval before vector 39 remains open.

## Why X and Y move by 382

An ordinary advancing iteration takes 300 master clocks including
one successful compare and branch. Each failed compare adds 52.
The following offsets normalize the interrupted PC to the top of the
wait. Add the first offset and subtract the second.

| Saved PC | Offset | Visits |
| --- | ---: | ---: |
| $00:8450 | 0 | 12 |
| $00:8453 | 30 | 22 |
| $00:8455 | 46 | 1 |

The remaining vector at 70 saves $00:8427 during setup. The intervals
39–44, 45–50, 51–68 and 71–74 contain 30 adjacent pairs with no block
transition. For every pair, subtract 262 refresh stalls of 40, the
inhibited NMI including its automatic pad wait, and 382 iterations of
300. With the PC offsets applied, the remainder is exactly divisible by
52. The 130,888 extra comparisons agree with the observed counts after
accounting for any comparison already in progress. The five pairs
crossing block boundaries require the explicit setup or exit paths.

## Handler and scheduler clocks

The earlier 2,380-clock measurement covers one successful pad test.
Hardware vectoring and the jump add 94. RTI adds 52. The
[shared clock](../../../tools/parity/native_x3_poll_clock.py)
starts auto-read on the first 256-clock tick at or after V225 H130,
then counts 33 half periods of 128 clocks. The first $7E:25DC is
1,364 intrinsic clocks after $7E:2000. Its read samples 26 clocks later.
Each busy iteration adds 66. Across the 36 visits the retry counts are
42 on four, 43 on eight, 44 on thirteen and 45 on eleven. These reproduce
the 1,615 $7E:25DC entries and all 36 $7E:25E2 exits. Together with
the vector and RTI entries that checks 1,723 clock and beam observations.

| Work between the 39 and 75 vector callbacks | Master clocks |
| --- | ---: |
| External CPU path through the near return | 11,999,360 |
| 36 inhibited handlers including entry and RTI | 195,150 |
| Scheduler until $00:8103 | 1,812 |
| 5,399 waits and a final load | 291,578 |
| 9,432 refresh stalls | 377,280 |
| Total | 12,865,180 |

The near return is at 4,054,679,324. The scheduler reaches its wait at
4,054,681,176. The next vector is at 4,054,981,648. The last entry cost
replaces the entry cost already past at the first callback. This accounts
for CPU scheduling only. It leaves the 37 partial low-WRAM comparisons
at observations 38–74 separate from full-state checks.

## Reproducing the checks

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_begin_clock
```

The aggregate ledger and the split-wait test run without private inputs.
The instruction and return checks use X3 USA and the
[private Begin inputs](../native-x3-catfish-opening/README.md).
Set `XSHARP_TEST_X3_BEGIN_CLOCKS` to the parent of `xc3joy` and
`xc3count` for the paired control. Both folders have `normal` and
`paused-a` subfolders. Each has `beam.csv`. The latter route also has
`counts.csv` in each mode. Keep `XSHARP_TEST_X3_BEGIN_VECTORS` set
to the earlier 1–75 vector log.

For the two extra measurements use the Begin movie from
`linux_field_interrupts.MOVIES["CB"]`, over 39–74. Both routes observe
$7E:2000, $7E:25DC, $7E:25E2 and $7E:2042. The second adds the
`native_x2_moth_transfer.CLOCKS` grouping callback for the four
comparison PCs above, $00:8455, $00:8458, $00:845D, $7E:2000 and
$7E:2042. Ignore grouped callbacks with `emu.framecount() < 38`.
These groups record CPU timing and counts only. The checks compare the
timing and control fields in all four logs against each other and
the vectors against the earlier route.

### Repeating the three measurements on Linux

The [paired recorder](../../../tools/parity/linux_x3_begin_clock.py)
runs BizHawk 2.11 and BSNESv115+ on private displays with audio muted.
Use a new directory outside Git. The six portable copies and their
observations need about 850 MiB. Omit all four source options to check
a saved directory again. The independent scene file is required in both
cases.

```sh
export XSHARP_TEST_X3_BEGIN_CLOCKS="$PRIVATE/catfish-begin-clock"
export XSHARP_TEST_X3_BEGIN_VECTORS="$XSHARP_TEST_X3_BEGIN_CLOCKS/vectors/normal/beam.csv"
python3 -B tools/parity/linux_x3_begin_clock.py "$XSHARP_TEST_X3_BEGIN_CLOCKS" \
  --scene "$XSHARP_TEST_X3_CAPTURES/Catfish Stage (begin)/scene-memory.bin" \
  --emulator "$EMUHAWK" --movie "$XSHARP_TEST_MOVIES/Catfish Stage (begin).bk2" \
  --rom "$XSHARP_TEST_ROM_X3" --cx4 "$XSHARP_TEST_CX4"
PYTHONPATH=tools/parity python3 -B -m unittest test_linux_x3_begin_clock \
  test_x3_catfish_opening test_x3_catfish_interlude test_x3_begin_clock
```

On January 1, 2027 each normal run agreed with its stepped partner on
the selected images, five memory domains, controller state and callback
sequence. The first pair supplied 75 consecutive vectors. Both later
pairs had 1,723 observations over 36 displays and agreed on interrupt
timing with the first pair. The two loop counts matched in all 52,147
groups. Each process reported one Waterbox memory hash warning and two
X11 BadMatch warnings. These results cover the opening interval only.
