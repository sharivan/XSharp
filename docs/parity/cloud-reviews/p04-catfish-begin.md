# P04 · X3 USA · Catfish Begin from an interrupted decoder

**1,354 inputs, 1,310 scheduler passes, 1,108 player calls.** The
[earlier two ranges](../native-x3-catfish-complete/README.md) meet
without reloading observation 74. The CPU now reproduces all 8,192
low-WRAM bytes at each of the 37 intermediate observations. This
adds 303,104 byte comparisons and 74 occupied effect records. The
only external timing parameter is the first device acknowledgement,
calibrated on input 38. See the exact scope below.

## Restore the running task

At the saved V225 H0, the CPU counter is 4,028,536,452. The Waterbox
thread is two master clocks into the slow fetch of `JMP $B779` at
$00:B806, ROM $003806. PC has advanced to $B807 and MAR still holds
$B806. Verify the pinned thread stack and both independent device
clock phases. D=0, DBR=$7F, S=$02BE, A=$0350, X=$0CC9, Y=$B4E9,
P=$24, M8/X16. Of 24 clocks, 22 remain. The test before the final
read is at +14. Stack $B779 and P. The vector reaches $7E:2000 at
+116 with S=$02BA. Restarting the fetch shifts the clock by two.

The [decoder](../native-code/x3/x3-resource-worker.md) owns descriptor
$60. Validate the four saved returns on the [other stack](../native-x3-catfish-opening/README.md).
The worker yields via $819E at 1, 2, 5, 8, 9, 10, 15, 16, 17 and
22. These interrupts all allow a new scheduler pass. At 16 the BIT
at $8189 finishes reading the old zero before the vector writes $FF.
RTI resumes at BMI with the saved flags. The next test can see the post.

## Blank before enabling the display

The earlier memory match before the fourth push at $87F2 was one
compatible stop. The CPU clock places the sampling boundary inside
$8807, before that fourth push. The third counter value, 2, remains
at $0137. The clock resolves the ambiguity between writes. Use the
[blanking routine](../native-code/x3/x3-shared-0087d7.md) with
byte A and indexes. The file offsets in bank $04 are $025A79
and $025A70. In bank zero subtract $8000.

```asm
04:DA79  STA $4200    ; input 27, write bit 0 of the shadow, disable NMI
04:DA7C  RTL          ; return to the blanking task
00:87DB  STZ $420C    ; one HDMA control outside the regular vector
                      ; run the two VRAM passes, eight words per countdown
00:8807  LDX #$07     ; fetch starts 8 clocks before H0 of 28
                      ; the remaining writes finish under the mask
04:DA70  STA $4200    ; +26,842 including refresh, set bit 7
04:DA73  RTL          ; first accept, effective test +26,108 before refresh
00:8823  RTS          ; saved continuation, executed after RTI
```

The extra $420C strobe is 98 clocks after the first STA starts.
At 28 allow 26,116 CPU clocks through RTL, 94 to enter, and 20
refresh periods of 40. The vector arrives at +27,010. Automatic pad
read is already complete. The pending post blocks transfer, and
the interrupted task clears it. A new pass starts on 29.

## Derive the waits from one measured response

The [CPU control path](../native-code/x3/x3-shared-00850f.md) starts
with the retained byte at $2142 matching $7E:FFFE. The previous high
echo at $2141 is already $BB. Use D=0, DBR=$06 and word indexes.
The accumulator alternates between bytes and words.

```asm
8415  LDA $02        ; byte mode, compare $F9 then $FA
8422  STA $2140      ; request, low write at +30
8425  REP #$20
8427  LDA #$BBAA
842A  CMP $2140      ; low read at +26, high at +32
842D  SEP #$20       ; preserve Z
842F  BNE $8415      ; 218 clocks per failed $F9, 250 for $FA
8431  LDA #$CC       ; start the header path
                      ; $10..12 pointer, Y offset, X word count
84A9  STA $2140      ; low token, overflow holds nonzero count
84AC  CMP $2140
84AF  BNE $84AC      ; 52 clocks on inequality
84B1  BVS $8435      ; nonempty, prime without a previous-byte poll
                      ; later iterations use $8450, last uses $8460
84B3  SEP #$30       ; empty, truncate indexes
84B5  LDA #$01
84B7  STA $7EFFFE    ; expected value for the next request
84BB  RTS
```

The pointer rolls over at each 32 KiB bank boundary. The control tests
use lengths, flags and clocks. No payload is logged. The saved device
is in its ordinary loop at $046D. Work before the first mode change
is still unresolved. The [short capture](../../../tools/parity/linux_x3_catfish_phase.py)
records only execution addresses and master clocks. Use the last
failure and first success of the three tests below. All positions
are opcode times relative to H0 of 38, including refresh.

| Test | Write | Failure | Success | Possible first response ticks |
| --- | ---: | ---: | ---: | ---: |
| $842A | repeated | 226,802 | 227,060 | 25 |
| $84AC | 227,812 | 228,558 | 228,610 | 3 |
| $8450 | 228,842 | 229,372 | 229,424 | 1 |

Remove refresh before adding the bus offset, then restore stalls.
Let C=21,477,272 and S=2,050,560. Express a CPU strobe as elapsed
master clocks from the archive times S. The device publishes at
`1,185,881,384 − 2S + nC`. At equality the CPU still reads the previous
value. Thus the first comparison pair admits 1,284,035 through
1,284,059 inclusive. The high publication follows 14 ticks later.
The first header samples after seven more ticks, repeats every 20,
then responds 73 ticks later. For the first word use 15, 16 and 49.
The header leaves 1,284,051–1,284,053. The word leaves **1,284,051**.
Advancing the last success by two clocks excludes every candidate.
Delaying it by 14 leaves more than one.
This is a fit using eight opcode times. Do not use it as an initial
constant in the engine or count these timing points as an independent
prediction.

After that use the [X2 mode clock](p01-moth-modes.md) with timer
zero initially 13,945 ticks from the pulse, recurring every 16,384.
There are three empty loops and zero split-read retries on each of
the four later requests. For ordinary words take the first poll at
or after the write, starting seven ticks after the previous echo at
intervals of 16. Allow 65 ticks, four extra on the low counter wrap.
A terminal header costs 129 instead of 65. A subsequent nonterminal
header adds 20. The CPU handler can interrupt any poll. The device
clock keeps advancing.

| Start | Mode | First write to low response, floor | Tests | $8431 | $84BB |
| ---: | --- | ---: | ---: | --- | --- |
| 38 | $F9 | 207,278 | 924 | 38 +227,134 | 44 +55,890 |
| 44 | $F9 | 86,553 | 387 | 44 +146,136 | 50 +190,566 |
| 50 | $F9 | 86,581 | 387 | 50 +280,812 | 68 +114,792 |
| 68 | $F9 | 86,562 | 387 | 68 +205,038 | 69 +308,480 |
| 69 | $FA | 86,624 | 316 | 70 +41,534 | 74 +55,070 |

The fifth request passes through vector 70 between the width change
and the immediate load. Across the five requests there are 2,401
mode comparisons, 363 header checks, 13,144 word strobes, 163,080
ordinary comparisons and 178 final comparisons. The 2,940 time
observations on 38 include the calibration. On 39–74 the
[earlier grouped trace](../native-x3-catfish-wait/README.md) now
serves only as a check. All 52,147 groups agree on site, count, first
and last clock, covering 202,447 visits. The final return runs on 74,
acknowledging the pass started on 38. The first $DD59 call is on 75.
The first $9C54 is on 240.

## Sample before choosing the next player call

Selected boundaries include every live gameplay interruption. H0 PC
crosses the sampling boundary. Test excludes refresh. Entry includes
it. P is hexadecimal. Waits count failed automatic pad tests.

| Input | H0 PC | Accept PC | Test | Return | P | Entry | Waits | Player |
| ---: | --- | --- | ---: | --- | --- | ---: | ---: | ---: |
| 16 | 008187 | 008189 | 26 | 00818C | 26 | 128 | 0 | 0 |
| 28 | 008807 | 04DA73 | 26108 | 008823 | B5 | 27,010 | 0 | 0 |
| 39 | 008453 | 008453 | 6 | 008455 | 67 | 108 | 44 | 0 |
| 70 | 008425 | 008425 | 10 | 008427 | 07 | 110 | 44 | 0 |
| 74 | 008450 | 008450 | 12 | 008453 | 65 | 112 | 45 | 0 |
| 538 | 038F9A | 038F9A | 18 | 038F9C | 04 | 120 | 45 | 0 |
| 833 | 00812E | 00812E | 8 | 008131 | 37 | 110 | 0 | 1 |
| 878 | 7E26DE | 7E26F4 | 10766 | 038DF0 | B5 | 11,188 | 0 | 0 |
| 881 | 038F29 | 038F2B | 14 | 038F2C | 27 | 114 | 43 | 0 |
| 884 | 038FD7 | 038FDA | 36 | 038FDC | 04 | 138 | 43 | 0 |
| 887 | 038F9F | 038F9F | 18 | 038FA1 | 04 | 120 | 44 | 0 |
| 891 | 038F89 | 038F89 | 26 | 038F8C | 24 | 128 | 45 | 0 |
| 895 | 038FDC | 038FDC | 6 | 038FDF | 04 | 108 | 45 | 0 |

At **833** the sample following input 832 still has $09CE=$FF.
The $812E clear straddles H0, from −16 to +16. Its test at +8
accepts NMI. The vector sees zero, transfers 1,344 bytes and posts
fresh work. $8131 occurs twice on 833, first with the new $FF, then
after a fresh dispatch and clear. Counting that continuation as a
second input would double the player update. Holding X because of
the sampled $FF would lose it. The seven live holds are 538, 878,
881, 884, 887, 891 and 895. At 878 the CX4 mask defers the vector
until +11,188. No new player update runs on any of the seven.

## Scope of the comparison

The [receipt](p04-catfish-begin.json) checks 27,431 CPU
events, 3,509 DMA starts carrying 1,197,920 bytes,
13,148 observed transfer and control writes and
11,100,160 low-WRAM byte comparisons including the origin.
The paired muted BizHawk 2.11 BSNESv115+ runs agree on 44
image checkpoints. Each produced one Waterbox hash warning and two
X11 BadMatch warnings.

Together with [Frost Shield](p02-frost-complete.md), [Heart Tank](p04-catfish-heart.md),
[Neons](p04-catfish-neons.md), [the climb](p04-catfish-climb.md) and
[Tornado Fang](p04-tornado-full.md), this covers all 11,449 transitions
and six initial samples. There are 93,839,360 low-WRAM byte comparisons,
206,409 main CPU events, 11,376 dispatches, 11,162 player visits and
227 image checkpoints. The totals exclude overlapping detailed
captures. Five paths run from the private archive alone with the
accepted X3 ROM. Begin requires the one fitted phase. Images compare
two emulator modes. Independent startup timing, unobserved memory,
managed behavior and Windows pixels remain open.

## Reproduction

Use Python 3.14 and Pillow. Keep all captures, recordings, firmware,
images and emulator files private. The reference root must hold the
original Begin archive and prior low-WRAM stream. Set
`XSHARP_TEST_X3_BEGIN_CLOCKS` to the parent of the two prior
`xc3count` runs. See [the grouped observer](../native-x3-catfish-wait/README.md#reproducing-the-checks).

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key BC --mode "$mode" \
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$BEGIN_MOVIE" \
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
  python -B tools/parity/linux_x3_catfish_phase.py --mode "$mode" \
    --base "$XSHARP_TEST_X3_BEGIN_PHASE" --movie "$BEGIN_MOVIE" \
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_catfish_begin.py --write \
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES" \
  --phase "$XSHARP_TEST_X3_BEGIN_PHASE" --counts "$XSHARP_TEST_X3_BEGIN_CLOCKS"
python -B tools/parity/test_x3_catfish_begin.py
```

Without arguments the generator checks the aggregate files offline.
