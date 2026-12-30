# P01 · Both X2 Moth mode changes through the first admission

The initial archive and the X2 USA image suffice to predict the
transfer schedule in **both** Moth entrances. This includes the
[active block](p01-moth-receiver.md), two further requests,
8,265 word stores in all, 23 held posts and the first
ordinary service. The CPU stacks `$8103` at display 24. It reaches
the vector at V225+118 and `$8105` at V225+12,368. From the initial
sample that is **8,231,784 master clocks**.

All 34,983 groups agree with the paired controls per
entrance, representing 129,498 callbacks. The observations
contain the first and last clock and the count in each group. Both
predictions finish before importing any observed lengths, attempts,
interrupts or beam positions. The [older conditional clock](p01-moth-transfer.md)
still tests CPU and interrupt costs separately. The [READY clock](p01-moth-ready.md)
takes its entrance from this prediction and the [bootstrap
execution](p01-moth-boot.md), including the calculated RAM at 23.

## Why the last mode comparison succeeds

The returned **high byte already equals `$BB`** in the saved state.
The receiver clears the incoming ports at `$047D`. That operation
does not clear the CPU-facing echo. The high byte stays valid
throughout the transfer. The receiver publishes the low ready byte
at `$06FA` and rewrites the same high byte at `$06FF` 14 half cycles
later. The intervening CPU compare succeeds in **both** cases.

`$00:83BB` (file `$0003BB`) loads the mode in A8 with X16, DBR six
and D zero. Its `STA $2140` publishes at +54 usable clocks from
the load. `REP #$20` and `LDA #$BBAA` take A to 16 bits.
`$00:83C5 CMP $2140` reads at +26 and +32 from that opcode.
Convert both times to master clocks **including** refresh. Compare
the first strobe to the low publication. Preserve Z through `SEP`,
the possible interrupt returning to `$83CA` and the branch. A failed
attempt adds 180 usable clocks before interruptions. The final
branch is six clocks shorter.

| Mode | Empty receiver scans | Half cycles to high rewrite | CPU compares | High rewrite still ahead at CPU high read |
| --- | ---: | ---: | ---: | ---: |
| Dependent `$F9` | 3 | 8,620 | 468 | 53–54 master clocks |
| Primary `$FA` | 3 | 8,636 | 438 | 47–48 master clocks |

Requiring two newly written bytes delays each success by one attempt
at its observed entrance. The high rewrite still matters as the
starting point of the receiver's next polling loop.

## Deriving the request sizes

Read the [loader stack and header instructions](../native-code/x2/x2-service-008457.md)
with little-endian words. In this Waterbox layout WRAM starts at
`$5AE46C` relative to the activated block. Check the saved return
words at `$0136`, `$0139` and `$013C` for `$8497`, `$8474`
and `$963D`. The first count after the active block is zero.

1. `$00:8498 PLY` restores the byte at `$0138`. Increment it as
   `$8499` does, then read the next selector via `$06:8088,Y`.
   The following byte is the terminator. Use the head saved at
   `$013B` after returning to `$8475`.
2. `$00:8388` addresses a three-byte directory record at
   `$09:8000 + 3n`. The low word masked by `$7FFF` is an offset,
   the third byte selects the bank relative to nine. Read just
   the first two bytes of each four-byte header as a count.
   Advance by four plus that count. These later blocks have no
   bank crossing. Reject a different path.
3. The dependent selection `$5A` has counts 12 and 548, then zero.
   The primary selection `$12` has 1,934, then zero. Neither destination
   fields nor body contents enter the model.

## Receiver timing rule

Use the integer scale of the [saved clock](p01-moth-receiver.md).
A half cycle costs C units and one master clock costs S. A denotes
the preceding terminal echo in those units. W denotes the mode
write in elapsed master clocks multiplied by S. Reads at equality
see the CPU write, while the CPU must read **after** a receiver
publication. Use the [BSNESv115+ I/O direction](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/smp/io.cpp)
and [SPC700 operation times](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/processor/spc700/instructions.cpp).
Receiver PCs are in its own address space.

- `$0750` returns to `$047B` and then `$02FC`. The first load
  midpoint at `$046A` is `A + 137 C`. The confirming comparison
  follows eight half cycles later. An idle round takes 92 half
  cycles. Take the first pair whose second read is at or after W.
  If only the second sees the write, retry the load at +24 from
  the first. In both recordings the first matching pair is stable.
- The short path requires a quiet timer zero. Its saved divider starts
  at receiver object offset `$8C` with a 128-step half period. The
  counter advances on falling edges. The target is 64 and the
  interval is 16,384 half cycles. At `$0747` the output is drained
  20 half cycles before the echo. The test checks for a crossing
  through the last `$02FC` read and rejects the busy path.
- The dispatch at `$048D` and `$0549` routes `$F9` directly to
  `$06F5`. For `$FA` the call at `$05A6` adds eight full cycles.
  The reset mask at `$C3` is zero. The timing below counts **full**
  receiver cycles, including calls and returns where indicated.

| Receiver range | Work | Full cycles |
| --- | --- | ---: |
| `$0D73` to RET | One register helper | 41 |
| `$0443` through the tail call | Two register helpers | 101 |
| `$0651` to RET | Eight passes with the zero mask | 1,084 |
| `$059E` to RET | One 80-entry clear | 805 |
| `$0588` through return | Includes `$0651`, one indexed clear and two direct clears | 3,840 |
| `$056C` through return | Includes `$0588` and eight mask tests | 4,036 |

From the matching `$046A` midpoint, finish the half read, spend 45
full cycles on the dispatch, add the optional eight, then eight for
the call, 4,036 in reset and seven through the low publication.
The first pair starts 413 half cycles after A. The resulting low
publication is at `A + 8,606 C` or `A + 8,622 C`.

## After readiness

| Receiver polling site | First midpoint after publication (half cycles) | Period | To echo |
| --- | ---: | ---: | ---: |
| `$0702`, first header after the high rewrite | 7 | 20 | 73 |
| `$070B`, first sequence after a nonempty header | 15 | 16 | 49 |
| `$071D`, next sequence | 7 | 16 | 65 |
| `$071D`, further nonempty header | 7 | 16 | 85 |
| `$071D`, terminal header | 7 | 16 | 129 |

The first row starts from the high rewrite H. Take the smallest
`R = H + 7 C + n × 20 C` at or after the `$8444` publication,
with nonnegative n. The echo is `R + 73 C`. Relative to that
publication, hypothetical CPU reads give the following boundaries
in elapsed master clocks. The actual last strobes include refresh.

| Selection | Still old | New echo | Last actual read | Attempts at `$8447` |
| --- | ---: | ---: | ---: | ---: |
| `$5A` | +768 | +770 | +794 | 15 |
| `$12` | +932 | +934 | +950 | 18 |

In the polling table, add four half cycles on Y rollover at `$0725` for
the last three rows. The CPU primes the first store at `$83D0`
without a preceding `$83EB` comparison. Across all blocks, the
`$83EB` total is **102,606**. The final polls at `$83FB`
take 15, 14, 16 and 15 comparisons. The six header counts are
29, 15, 18, 29, 18 and 28. Interrupts advance the receiver clock
even during the second mode wait.

## Reproduction and limits

Run `python3 -B tools/parity/native_x2_moth_modes.py` to check the
[aggregate](p01-moth-modes.json) and the report. Supply the three
private directories from the [transfer study](p01-moth-transfer.md)
with `--private DIR --moth-pairs PAIRS --reference-dir ROOT`. Add
`--write` to regenerate. The test module `test_x2_moth_modes` uses
`XSHARP_TEST_MOTH_TIMING`, `XSHARP_TEST_MOTH_PAIRS` and
`XSHARP_TEST_SCENE_DIR`. The aggregate contains timings and counts.
The private comparison inherits the paired capture warnings.
This covers the pinned X2 USA state and BSNESv115+ layout. Other
modes, timer activity, cache contents, a cold start, X1 and X3
require independent controls.
