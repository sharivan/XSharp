# X2 — Crystal Snail dive distance, scaled squares and strict trial bound

Entry `$00:CC51` at file offset `$004C51` in the unheadered image. X2 USA. The aligned dive at $07:B96B enters with D at the type 3 ID $1D slot, DBR=$06, M16/X8 and four absolute low-WRAM words, body X,Y then player X,Y. The routine saves P and D, uses D=0 for the actual calculation, then returns the distance in $00 with the original P and D restored. Its caller divides that word by four and takes only the low byte as the movement budget. The returned A is not the distance on every path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$33 | 1 | Dive movement count, decremented before each unobstructed move. | `07:B975` |
| Direct page zero | +$00 | 2 | Body X, major, trial candidate and output word. | `00:CC59`, `00:CC64`, `00:CC79`, `00:CC8F`, `00:CCC3`, `00:CCC5`, `00:CCC8`, `00:CCCE`, `00:CCDA` |
| Direct page zero | +$02 | 2 | Body Y, minor and shifted multiplicand. | `00:CC68`, `00:CC73`, `00:CC7D`, `00:CC89`, `00:CCAA` |
| Direct page zero | +$04 | 2 | Player X, absolute delta X and major square. | `00:CC5C`, `00:CC66`, `00:CC75`, `00:CCA6`, `00:CCBC`, `00:CCC0` |
| Direct page zero | +$06 | 2 | Player Y and low word of the sum of the two squares. | `00:CC6B`, `00:CCBE`, `00:CCCA` |
| Direct page zero | +$08 | 2 | Number of common right shifts. | `00:CC91`, `00:CCD0` |
| CPU registers | $4202 | 1 | Unsigned multiplicand. | `00:CC97`, `00:CCAC` |
| CPU registers | $4203 | 1 | Unsigned multiplier and trigger. | `00:CC9A`, `00:CCAF` |
| CPU registers | $4216 | 2 | 16-bit product. | `00:CCA3`, `00:CCB8` |
| Direct page, adjacent routine | $00 | 2 | The returned n satisfies n(n−1) ≤ u < n(n+1). Its range is 1 through 256. The caller must allow a two-byte clobber at its own D. The main distance routine above uses a different contract. | `00:CCE1`, `00:CCE4`, `00:CCE8`, `00:CCEC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B96C` | `51 CC 00` | encoded | `00:CC51` | `07:B96B` | Call with four low-WRAM words already staged and D still at the body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B96B

Invoke the routine and narrow the result to a movement budget.

```asm
; Source    M   X   Instruction       Interpretation
07:B96B  16   8   JSL $00CC51       ; Call with four low-WRAM words already staged and D still at the body.
07:B96F  16   8   LDA $0000         ; Reload the distance independently of the returned A.
07:B972  16   8   LSR A             ; Divide by four using two logical shifts.
07:B973  16   8   LSR A
07:B974  16   8   TAX               ; X is one byte.
07:B975  16   8   STX $33           ; Publish the low byte of the quotient.
```

### 00:CC51

Normalize two signed coordinate differences and record common shifts.

```asm
; Source    M   X   Instruction       Interpretation
00:CC51  16   8   PHP               ; Save caller P including M16/X8.
00:CC52  16   8   PHD               ; Save the actor direct page.
00:CC53  16   8   REP #$30          ; Use word A and indexes.
00:CC55  16  16   LDA #$0000
00:CC58  16  16   TCD               ; Set D to zero.
00:CC59  16  16   LDA $00           ; Read body X.
00:CC5B  16  16   SEC
00:CC5C  16  16   SBC $04           ; Subtract player X with carry set.
00:CC5E  16  16   BPL $00:CC64      ; A nonnegative difference is ready.
00:CC60  16  16   EOR #$FFFF        ; Negate the negative word.
00:CC63  16  16   INC A
00:CC64  16  16   STA $00           ; Record the magnitude.
00:CC66  16  16   STA $04           ; Keep another copy for the axis exchange.
00:CC68  16  16   LDA $02           ; Read body Y.
00:CC6A  16  16   SEC
00:CC6B  16  16   SBC $06           ; Subtract player Y.
00:CC6D  16  16   BPL $00:CC73      ; Keep a nonnegative value.
00:CC6F  16  16   EOR #$FFFF        ; Negate a negative difference.
00:CC72  16  16   INC A
00:CC73  16  16   STA $02           ; Save its magnitude.
00:CC75  16  16   CMP $04           ; Compare Y magnitude with X.
00:CC77  16  16   BMI $00:CC7F      ; Skip the swap when the subtraction is negative for room coordinates.
00:CC79  16  16   STA $00           ; Place the larger Y magnitude first.
00:CC7B  16  16   LDA $04
00:CC7D  16  16   STA $02           ; Place the old X magnitude second.
00:CC7F  16  16   LDX #$0000        ; Initialize the shift count.
00:CC82  16  16   LDA $00
00:CC84  16  16   BIT #$FF00        ; Any upper-byte bit requires another paired shift.
00:CC87  16  16   BEQ $00:CC8F      ; Both operands now fit the multiplier.
00:CC89  16  16   LSR $02           ; Shift the minor distance.
00:CC8B  16  16   LSR A             ; Shift the major distance.
00:CC8C  16  16   INX               ; Count discarded bits.
00:CC8D  16  16   BRA $00:CC84      ; Repeat the width test.
```

### 00:CC8F

Square each byte through the multiplier and advance while the trial is strictly smaller.

```asm
; Source    M   X   Instruction       Interpretation
00:CC8F  16  16   STA $00           ; Store the scaled major.
00:CC91  16  16   STX $08           ; Save the shift count.
00:CC93  16  16   SEP #$20          ; Switch to byte A for the ports.
00:CC95   8  16   LDA $00
00:CC97   8  16   STA $4202         ; Write the major as multiplicand.
00:CC9A   8  16   STA $4203         ; Trigger the major square.
00:CC9D   8  16   NOP               ; Start four delay NOPs.
00:CC9E   8  16   NOP
00:CC9F   8  16   NOP
00:CCA0   8  16   NOP
00:CCA1   8  16   REP #$20
00:CCA3  16  16   LDA $4216         ; Read the 16-bit product.
00:CCA6  16  16   STA $04           ; Preserve the major square.
00:CCA8  16  16   SEP #$20
00:CCAA   8  16   LDA $02           ; Load the scaled minor byte.
00:CCAC   8  16   STA $4202         ; Write the second multiplicand.
00:CCAF   8  16   STA $4203         ; Trigger the minor square.
00:CCB2   8  16   NOP               ; Begin the second equal delay.
00:CCB3   8  16   NOP
00:CCB4   8  16   NOP
00:CCB5   8  16   NOP
00:CCB6   8  16   REP #$20
00:CCB8  16  16   LDA $4216         ; Read the minor square.
00:CCBB  16  16   CLC
00:CCBC  16  16   ADC $04           ; Add the major square, dropping any carry at the next CLC.
00:CCBE  16  16   STA $06           ; Save the low word as the comparison threshold.
00:CCC0  16  16   LDA $04           ; Begin with the major square.
00:CCC2  16  16   CLC               ; Clear carry on every trial.
00:CCC3  16  16   ADC $00           ; Add the candidate twice.
00:CCC5  16  16   ADC $00           ; This second addition includes carry from the first.
00:CCC7  16  16   INC A             ; Finish the trial by adding one.
00:CCC8  16  16   INC $00           ; Increment the candidate before the comparison.
00:CCCA  16  16   CMP $06           ; Unsigned trial versus the low word of the sum.
00:CCCC  16  16   BCC $00:CCC2      ; Only a strictly smaller trial repeats.
00:CCCE  16  16   DEC $00           ; Undo the final increment even on equality.
00:CCD0  16  16   LDX $08           ; Read the saved shift count into X.
00:CCD2  16  16   BEQ $00:CCDC      ; With no shift, leave the result in memory and the rejected trial in A.
00:CCD4  16  16   LDA $00           ; Reload the accepted distance.
00:CCD6  16  16   ASL A             ; Multiply by two once per discarded bit.
00:CCD7  16  16   DEX
00:CCD8  16  16   BNE $00:CCD6      ; Repeat until X is zero.
00:CCDA  16  16   STA $00           ; Publish the scaled result.
00:CCDC  16  16   PLD               ; Restore D.
00:CCDD  16  16   PLP               ; Restore the original flags and widths.
```

### 00:CCDE

Return with the caller widths restored.

```asm
; Source    M   X   Instruction       Interpretation
00:CCDE  16   8   RTL               ; The caller reloads $0000 explicitly.
```

### 00:CCDF

Independent entry $00:CCDF, headerless file $004CDF. The preceding RTL prevents fall-through. Enter in native mode with decimal clear, B:A = unsigned word u and two writable bytes at D+0. No device reads or pointer inputs. The displayed widths are those of the direct test.

```asm
; Source    M   X   Instruction       Interpretation
00:CCDF  16  16   REP #$20          ; REP selects word arithmetic, including the previously hidden B byte.
00:CCE1  16  16   STZ $00           ; Start the direct-page output n at zero. X, Y, D and DBR are untouched.
00:CCE3  16  16   SEC               ; Before trial n the remainder is u minus n(n−1). Start without borrow.
00:CCE4  16  16   SBC $00           ; Subtract n once. If it fails, A contains the wrapped negative remainder.
00:CCE6  16  16   BCC $00:CCF0      ; A failed first subtraction skips the second and keeps n.
00:CCE8  16  16   SBC $00           ; A successful first subtraction left carry set. Subtract n once more.
00:CCEA  16  16   BCC $00:CCF0      ; The second failure also leaves n unchanged.
00:CCEC  16  16   INC $00           ; Only a completed pair costs 2n. The n=0 pair succeeds even for u=0.
00:CCEE  16  16   BRA $00:CCE3      ; Advance to the next trial. For u=65535 the failing n is 256.
```

### 00:CCF0

Both borrow exits return here. This is a same-bank subroutine.

```asm
; Source    M   X   Instruction       Interpretation
00:CCF0  16  16   RTS               ; RTS leaves M16, N=1, Z=C=V=0 and an unchanged index width. Use D+0 for the count, not the failed subtraction in A.
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-shared-08dd85.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/bosses/review/crystal-snail/Timing.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `tools/parity/test_x2_bank07_snail_dive.py`
- `tools/parity/test_x1_tile_viewer.py`

## Open questions

- For room-scale inputs take absolute differences, sort them major first and shift both right until the major fits in a byte. Two pairs of writes to $4202 and $4203 request the squares. The fixture responds to the two specific $4216 reads with those unsigned products and verifies port order. The code includes four NOPs before each REP. No cycle-level device timing is modeled.
- The loop tries each successive square by adding twice the current candidate plus one. It stops when the trial meets or exceeds the sum, then backs off one. The major is the minimum result before rescaling. A 3,4 displacement gives 4, the diagonal 3,3 gives 4 and 80,0 gives 80. The stage-six visit with −184,+137 yields 229 before the caller loads 57. Tests also cover swapped axes, signs and two rounds of scaling.
- CrystalSnailControl.Distance agrees with the in-room controls. It masks the sum to sixteen bits but uses a wider trial. At synthetic 200,160 the sum wraps to 64 and both retain 200. At synthetic 255,0 the first native trial wraps to zero, continues and returns 361 versus 255 in the managed expression, implying a timer of 90 versus 63. These large cases establish arithmetic behavior only. Their reachability in the encounter and termination for arbitrary word inputs remain unproved.
- The independent 18 bytes at $00:CCDF also occur at X1 $80:CF3E. The pinned X3 image lacks that exact sequence. In X3, $00:CCDF belongs to a selector reader. Equal offsets would misidentify this helper.
- The tests for $00:CCDF enter it explicitly. No same-bank JSR/JMP operand or JSL/JML to the bank 00/80 aliases was found in the pinned image. An indirect caller is possible. No evidence connects this count to the distance, a boss, or a particular XSharp helper.
