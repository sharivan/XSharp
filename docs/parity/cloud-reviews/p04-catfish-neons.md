# P04 · X3 USA · Catfish Neons

The CPU predicts **701 player admissions in 701 inputs** and 15
interruptions of staging work. Two adjacent returns differ by 2,102
clocks from RTI to the next negative BIT. The deciding flag is the
one sampled by the interrupted CPU. A fresh read at RTI would incorrectly
save the task immediately at 443.

## The boundaries to compare in XSharp

The state contains PC $008104, MAR $008103 and four clocks of the
opcode fetch already spent. Finish `LDA $09CE` in 28 clocks. NMI saves
$8106 and reaches $7E:2000 at H122. The [shorter Heart Tank route](p04-catfish-heart.md)
is in the high operand of the same instruction at its origin. An idle
return on either route may still have $A0=$60 after the last worker
retires. Four do here. The remaining 15 with that owner actually
interrupt the worker.

At the H0 boundary of 442 and 443 the interrupt will see an open
$09CE. Both visits stack S=$02B6 after entry, D=0 and DBR=$06.
They must not use the same saved PC. Both have byte A and word
indexes. All listed PCs are in bank $00 with file offset PC minus
$8000.

| Input | Operation | Last-cycle test | Resume and first negative poll |
|---:|---|---:|---|
| 436 | $818E RTS | +24 | $B765 restores P from the caller. The next poll is 2,340 clocks later. |
| 439 | $B7D8 PEA | +24 | $B7DB pulls DBR=$06, saves P and calls the poll. Allow 118 clocks. |
| 442 | $B762 JSR | +18 | $8187 runs SEP. The new post is visible to BIT in 22 clocks. |
| 443 | $8189 BIT | +34 | $818C uses the old N=0. The next negative BIT is 2,124 clocks away. |

```asm
; Every nonfinal copy in this path polls with M8/X16.
B7D8  PEA $7F06      ; push $7F then $06, 40 clocks total
B7DB  PLB            ; 28, leave $7F under the temporary bank
B7DC  PHP            ; 22, keep the caller's flags including C
B7DD  JSR $8187      ; 46, push $B7DF
8187  SEP #$20       ; 22, keep both 16-bit indexes
8189  BIT $09CE      ; 32, N takes bit 7 of memory
818C  BMI $818F      ; 16 if clear, use the existing flags
818E  RTS            ; return to the decoder if the old test was clear
```

On 439 PEA starts eight clocks before H0. It pushes the low byte
last. Sample before that write and take the vector at +126.
On 443 SEP starts at −12 and ends at +10. Its test at +4 misses
the +6 threshold. BIT begins at +10 and completes at +42. The
NMI posts $FF before the BMI executes, but RTI restores P=$26.
After the next negative test the [same five-byte save](p04-catfish-heart.md#pass-the-post-between-stacks)
takes 318 clocks to $81A0 and another 154 to $8108.

## Conditional controls

At each of $B7D8, $B7DB, $8187, $8189 and $818C the
[ROM test](../../../tools/parity/test_x3_catfish_neons.py) replaces
the pending byte in scratch WRAM. Both the prior and incoming value
range over $00, $01, $7F, $80 and $FF. This yields 125 cases.
Before BIT the new value controls the branch. At BMI only the old
value matters, including all 12 cases where the sign changes.
The 50 negative tests write $0102 to $90 and $02B5 to $94.
The other 75 reach RTS with status three and S=$02BA.
The test checks the stacked bank, return, status and full indexes.
It isolates the pending byte without running an interrupt.

The [worker](../native-code/x3/x3-resource-worker.md) enters at
$B730 on 433, 447, 451 and 620 and retires at $B816 on 443, 449,
453 and 621. Of 1,078 polls, 1,063 have a clear post. The
[previous checks](../native-x3-catfish-workers/README.md) provide
an independent register and stack comparison after prediction.
The two last columns below exclude the 52-clock RTI and refresh.
H0, test and entry positions use the same units as the Heart Tank
table. The origin of each input is V225 H0.

| Input | H0 PC | Last PC | Test | Return PC | P | Entry | After RTI to BIT | To dispatch |
|---:|---|---|---:|---|---|---:|---:|---:|
| 434 | $B7FF | $B7FF | 14 | $B802 | $24 | 114 | 1,618 | 2,090 |
| 435 | $B781 | $B781 | 6 | $B783 | $24 | 108 | 1,386 | 1,858 |
| 436 | $818E | $818E | 24 | $B765 | $26 | 124 | 2,340 | 2,812 |
| 437 | $B802 | $B804 | 16 | $B806 | $24 | 118 | 598 | 1,070 |
| 438 | $B78C | $B78C | 12 | $B793 | $A5 | 112 | 2,550 | 3,022 |
| 439 | $B7D8 | $B7D8 | 24 | $B7DB | $24 | 126 | 118 | 590 |
| 440 | $B771 | $B772 | 26 | $B779 | $A4 | 126 | 4,164 | 4,636 |
| 441 | $B7B3 | $B7A9 | 38 | $B7AC | $27 | 140 | 1,108 | 1,580 |
| 442 | $B762 | $B762 | 18 | $8187 | $24 | 120 | 22 | 494 |
| 443 | $8187 | $8189 | 34 | $818C | $26 | 136 | 2,124 | 2,596 |
| 448 | $B795 | $B797 | 8 | $B798 | $A4 | 110 | 1,152 | 1,624 |
| 449 | $B781 | $B781 | 12 | $B783 | $25 | 114 | 1,386 | 1,858 |
| 452 | $B7B3 | $B7A9 | 38 | $B7AC | $27 | 140 | 1,436 | 1,908 |
| 453 | $B7C4 | $B7C6 | 10 | $B7C7 | $04 | 112 | 364 | 836 |
| 621 | $B78C | $B78C | 6 | $B793 | $A4 | 106 | 1,238 | 1,710 |

## Repeat

Use the [Heart Tank procedure](p04-catfish-heart.md#evidence-and-reproduction)
with `--key NC` and the Neons movie in both modes. The pair directory
can contain both HC and NC. Run the following commands from XSharp.

```sh
python -B tools/parity/native_x3_catfish_neons.py --write \
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES"
python -B tools/parity/test_x3_catfish_neons.py
```

The [summary](p04-catfish-neons.json) checks 13,807 visits and
2,365 DMA starts (690,912 bytes). All 5,750,784
low-WRAM byte comparisons include the initial observation. Inputs,
the authorized revision and initial state suffice to compute this
before opening the observations. Muted BizHawk 2.11 BSNESv115+
runs agree at 35 image checkpoints. Both reported one
Waterbox hash warning and two X11 BadMatch warnings. The two native
image streams do not measure managed rendering. Free engine behavior
remains open. Keep all recordings, memory, states and images private.
