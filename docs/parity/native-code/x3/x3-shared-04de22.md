# X3 — Discrete launch velocity, coefficient selection and three-title execution controls

$04:DE22 (headerless file offset $025E22). A direct test can enter this 369-byte service in X3, although the pinned image contains no exact 24-bit operand for either mirror. It overwrites two target words with horizontal and upward velocities in 1/256 pixel units. It restores D and status, including the input carry, without guaranteeing reachability. The algebra shared with X1 and X2 admits row zero or one of 32 even output rows. An equal-height speed sweep in test_x3_launch_solver.py exercises all 64 rows read during these searches. Only X1 and X2 have proven launch callers here.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Solver scratch, D=$0000 | +$00 | 2 | Target X, then trial horizontal speed. Final speed is signed and uses 1/256 pixel units. | `04:DE33`, `04:DF68`, `04:DEB3` |
| Solver scratch, D=$0000 | +$02 | 2 | Target Y, then trial and final vertical speed. Ordinary positive output means up in the X1 pickaxe and X2 seed call conventions. | `04:DE45`, `04:DF89`, `04:DEE2` |
| Solver scratch, D=$0000 | +$04 | 2 | Integer source X. | `04:DE36` |
| Solver scratch, D=$0000 | +$06 | 2 | Integer source Y. | `04:DE42` |
| Solver scratch, D=$0000 | +$08 | 2 | Initial speed in 8.8 units. Replaced by scale before the first trial. | `04:DE5F`, `04:DE66`, `04:DF5A`, `04:DF7B` |
| Solver scratch, D=$0000 | +$0A | 2 | Unsigned horizontal distance after low-word subtraction. | `04:DE40`, `04:DED2` |
| Solver scratch, D=$0000 | +$0C | 2 | Absolute vertical distance after N-based upper clamp. | `04:DE5A` |
| Solver scratch, D=$0000 | +$0E | 2 | Vertical distance with the two bytes swapped. | `04:DE5D`, `04:DEEE` |
| Solver scratch, D=$0000 | +$10 | 2 | Low byte is the angle. The high byte stays $FF. | `04:DE31`, `04:DE7F`, `04:DE9C`, `04:DF41` |
| Solver scratch, D=$0000 | +$12 | 1 | Horizontal sign marker. One means the final word is negated. | `04:DE2C`, `04:DE3A`, `04:DEA7` |
| Solver scratch, D=$0000 | +$13 | 1 | Vertical sign marker. One selects the lower-target update. | `04:DE54`, `04:DEF5`, `04:DF2F` |
| Solver scratch, D=$0000 | +$14 | 2 | Trial count overwritten with time. The low byte is the signed projection multiplier. | `04:DEDE`, `04:DEF2`, `04:DF36`, `04:DF3D`, `04:DEC2` |
| Solver scratch, D=$0000 | +$16 | 2 | Step speed for the vertical accumulator. | `04:DEE4`, `04:DEEA`, `04:DF04`, `04:DF11` |
| Solver scratch, D=$0000 | +$18 | 1 | Angle step byte. A short fallback return leaves its prior value untouched. | `04:DE7B`, `04:DE93`, `04:DE9A`, `04:DE9E` |
| Solver scratch, D=$0000 | +$1A | 2 | Impossible-height flag for the most recent measured trial. The final direction does not refresh this field. | `04:DEE0`, `04:DF16`, `04:DE70`, `04:DE87` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:DE6B` | `41 DF` | `04` | `04:DF41` | `04:DE6A` | Use row zero for the first trial. |
| `04:DE6E` | `D9 DE` | `04` | `04:DED9` | `04:DE6D` | Measure vertical feasibility and time for the fallback. |
| `04:DE75` | `B8 DE` | `04` | `04:DEB8` | `04:DE74` | Check the projected distance unless the first height failed. |
| `04:DE82` | `41 DF` | `04` | `04:DF41` | `04:DE81` | Translate the current search angle to a pair of velocity words. |
| `04:DE85` | `D9 DE` | `04` | `04:DED9` | `04:DE84` | Measure time for this search trial. |
| `04:DE8C` | `B8 DE` | `04` | `04:DEB8` | `04:DE8B` | Check the search trial projection. |
| `04:DEA5` | `41 DF` | `04` | `04:DF41` | `04:DEA4` | Replace the last trial velocities with the selected output. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B55E` | `03355E` | `04:DF4E`, `04:DF54`, `04:DF6F`, `04:DF75` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Fallback Q13 pair at headerless offset $03355E. The test compares the entire 260-byte array across titles but excludes unused row one from this reader footprint. |
| `06:B566` | `033566` | `04:DF4E`, `04:DF54`, `04:DF6F`, `04:DF75` | 63 | 4 | 1 + 1 + 1 + 1 | 252 | Operand `06:B55E`, first byte index 8. Rows 2 through 64 are horizontal and vertical pairs. Odd rows 3..63 are trials. Even rows 2..64 are outputs. A horizontal sweep at scale 102 reaches every one. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:DE22

Preserve P and D, use absolute scratch through D=0 and normalize X.

```asm
; Source    M   X   Instruction       Interpretation
04:DE22  16  16   PHP               ; The listing chooses M16/X16 with decimal clear, DBR=$06 for both device mirrors and the coefficient bank. All four combinations of native widths restore correctly in the test.
04:DE23  16  16   PHD
04:DE24  16  16   REP #$20
04:DE26  16  16   SEP #$10          ; Force byte indexes. This discards the high bytes of both X and Y.
04:DE28  16   8   LDA #$0000
04:DE2B  16   8   TCD               ; The caller can have actor D. The input block must already be at $00:0000.
04:DE2C  16   8   STZ $12           ; Clear the two sign bytes. Subsequent INC instructions still operate on words.
04:DE2E  16   8   LDA #$FFFF
04:DE31  16   8   STA $10           ; Angle byte $FF wraps to row zero after a byte INC. Its high byte stays $FF.
04:DE33  16   8   LDA $00
04:DE35  16   8   SEC
04:DE36  16   8   SBC $04           ; dx is the low word of target X minus source X.
04:DE38  16   8   BPL $04:DE40      ; Branch on N clear, independent of signed overflow.
04:DE3A  16   8   INC $12
04:DE3C  16   8   EOR #$FFFF
04:DE3F  16   8   INC A             ; Negate modulo 65536. Magnitude $8000 remains representable as an unsigned word.
```

### 04:DE40

Use the native sign after subtraction, then swap bytes for the vertical threshold.

```asm
; Source    M   X   Instruction       Interpretation
04:DE40  16   8   STA $0A
04:DE42  16   8   LDA $06
04:DE44  16   8   SEC
04:DE45  16   8   SBC $02           ; dy = source Y minus target Y. Normally positive for a higher target.
04:DE47  16   8   CMP #$0100        ; Only N after dy-$0100 matters. Word values $0100..$80FF clamp to $00FF, including the negative wrap corner.
04:DE4A  16   8   BMI $04:DE4F
04:DE4C  16   8   LDA #$00FF
04:DE4F  16   8   CMP #$0000
04:DE52  16   8   BPL $04:DE5A
04:DE54  16   8   INC $13           ; Increment the high sign byte at $13. The overlapping high byte at $14 is cleared on each time trial.
04:DE56  16   8   EOR #$FFFF
04:DE59  16   8   INC A
04:DE5A  16   8   STA $0C
04:DE5C  16   8   XBA               ; Swap both bytes of the magnitude. A target 256 pixels below yields threshold 1.
04:DE5D  16   8   STA $0E
04:DE5F  16   8   LDA $08
04:DE61  16   8   LSR A
04:DE62  16   8   LSR A
04:DE63  16   8   LSR A
04:DE64  16   8   LSR A
04:DE65  16   8   LSR A
04:DE66  16   8   STA $08           ; Keep the word shifted right five in $08. Only its low signed byte feeds the coefficient multiplications.
```

### 04:DE68

Try the row-zero fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:DE68  16   8   SEP #$20
04:DE6A   8   8   JSR $DF41         ; Compute both components before any reach test.
04:DE6D   8   8   JSR $DED9
04:DE70   8   8   LDA $1A           ; Nonzero means height failed before vertical speed could step down by another 64. Enter the angle search regardless of horizontal range.
04:DE72   8   8   BNE $04:DE79
04:DE74   8   8   JSR $DEB8
04:DE77   8   8   BCC $04:DEA7      ; Carry clear means a short horizontal projection at the fallback angle. Return that pair immediately.
```

### 04:DE79

Five angle decisions, subtracting the step on a short projection.

```asm
; Source    M   X   Instruction       Interpretation
04:DE79   8   8   LDA #$10          ; Step sizes are 16, 8, 4, 2 and 1.
04:DE7B   8   8   STA $18
04:DE7D   8   8   LDA #$20          ; Starting angle 32 selects coefficient row 33.
04:DE7F   8   8   STA $10
04:DE81   8   8   JSR $DF41
04:DE84   8   8   JSR $DED9
04:DE87   8   8   LDA $1A
04:DE89   8   8   BNE $04:DE97      ; An impossible height skips the projection and takes the addition branch.
04:DE8B   8   8   JSR $DEB8
04:DE8E   8   8   BCS $04:DE97      ; An unsigned projection equal to the magnitude also adds the step.
04:DE90   8   8   LDA $10
04:DE92   8   8   SEC
04:DE93   8   8   SBC $18           ; Only a reachable height with short projection lowers the angle.
04:DE95   8   8   BRA $04:DE9C
```

### 04:DE97

Increase the angle or join the decrement path and refine.

```asm
; Source    M   X   Instruction       Interpretation
04:DE97   8   8   LDA $10
04:DE99   8   8   CLC
04:DE9A   8   8   ADC $18           ; A larger angle increases the vertical share for ordinary positive scales.
04:DE9C   8   8   STA $10
04:DE9E   8   8   LSR $18           ; LSR halves the byte step. Reload for Z before taking the back edge.
04:DEA0   8   8   LDA $18
04:DEA2   8   8   BNE $04:DE81
04:DEA4   8   8   JSR $DF41         ; The last adjustment left an odd angle from 1 through 63. Emit the following even row without another flight or distance test.
```

### 04:DEA7

Restore the requested horizontal sign.

```asm
; Source    M   X   Instruction       Interpretation
04:DEA7   8   8   LDA $12
04:DEA9   8   8   BEQ $04:DEB5      ; Nonnegative dx jumps to PLD with A still narrow.
04:DEAB   8   8   REP #$20
04:DEAD  16   8   LDA $00
04:DEAF  16   8   EOR #$FFFF        ; Negate only horizontal velocity in word mode. The caller chooses how to interpret vertical velocity.
04:DEB2  16   8   INC A
04:DEB3  16   8   STA $00
```

### 04:DEB5

Restore D and P on both sign paths.

```asm
; Source    M   X   Instruction       Interpretation
04:DEB5   8   8   PLD               ; PLD is independent of M. This listing follows the nonnegative path. PLP also restores M and X.
04:DEB6   8   8   PLP
```

### 04:DEB7

Return with the supplied status.

```asm
; Source    M   X   Instruction       Interpretation
04:DEB7  16  16   RTL               ; A and X are scratch. Y retains only its low byte. Carry retains the entry value.
```

### 04:DEB8

Compare the high product word to unsigned distance.

```asm
; Source    M   X   Instruction       Interpretation
04:DEB8   8   8   LDA $00
04:DEBA   8   8   STA $211B         ; Two writes to M7A supply the low and high bytes of trial horizontal speed.
04:DEBD   8   8   LDA $01
04:DEBF   8   8   STA $211B
04:DEC2   8   8   LDA $14
04:DEC4   8   8   STZ $211C         ; Write zero then the trial time low byte to M7B. The high factor used by MPY is signed eight-bit.
04:DEC7   8   8   STA $211C
04:DECA   8   8   LDA $2134         ; Read and discard product bits 0..7.
04:DECD   8   8   REP #$20
04:DECF  16   8   LDA $2135         ; Use bits 8..23 as an unsigned word for CMP. Time 140 can therefore project as -116 times velocity before the shift.
04:DED2  16   8   CMP $0A
04:DED4  16   8   BCC $04:DED6      ; The relative displacement is zero. Both paths reach SEP with CMP carry intact.
04:DED6  16   8   SEP #$20
04:DED8   8   8   RTS
```

### 04:DED9

Measure how many trial steps stay strictly below the vertical threshold.

```asm
; Source    M   X   Instruction       Interpretation
04:DED9   8   8   PHP
04:DEDA   8   8   REP #$20
04:DEDC  16   8   SEP #$10
04:DEDE  16   8   STZ $14           ; Clear the count and impossible flag. Save trial vertical speed in $16.
04:DEE0  16   8   STZ $1A
04:DEE2  16   8   LDA $02
04:DEE4  16   8   STA $16
04:DEE6  16   8   LDA #$0000
04:DEE9  16   8   CLC
04:DEEA  16   8   ADC $16           ; Add into a word accumulator. Carry is an immediate exit before the threshold comparison.
04:DEEC  16   8   BCS $04:DF19
04:DEEE  16   8   CMP $0E
04:DEF0  16   8   BCS $04:DF19      ; Equality ends the loop without counting this step.
04:DEF2  16   8   INC $14
04:DEF4  16   8   PHA               ; Retain the accumulated sum while updating speed.
04:DEF5  16   8   LDX $13           ; Byte sign marker. Nonzero means target below the source in ordinary range.
04:DEF7  16   8   BEQ $04:DF09
04:DEF9  16   8   LDA $16
04:DEFB  16   8   CLC
04:DEFC  16   8   ADC #$0040        ; Add 64 to the current step speed.
04:DEFF  16   8   CMP #$2000
04:DF02  16   8   BCS $04:DF18      ; A result at least $2000 exits through PLA without setting the impossible flag or replacing $16.
04:DF04  16   8   STA $16
04:DF06  16   8   PLA
04:DF07  16   8   BRA $04:DEE9
```

### 04:DF09

Subtract 64 for a level or higher target.

```asm
; Source    M   X   Instruction       Interpretation
04:DF09  16   8   LDA $16
04:DF0B  16   8   SEC
04:DF0C  16   8   SBC #$0040
04:DF0F  16   8   BCC $04:DF16      ; Borrow sets the impossible flag, even if the last speed was zero.
04:DF11  16   8   STA $16
04:DF13  16   8   PLA               ; Restore the partial height and retry.
04:DF14  16   8   BRA $04:DEE9
```

### 04:DF16

Mark failure or pop the capped step.

```asm
; Source    M   X   Instruction       Interpretation
04:DF16  16   8   INC $1A           ; Only the subtract-borrow path increments $1A. The addition cap enters one instruction later.
04:DF18  16   8   PLA
```

### 04:DF19

Divide original vertical speed by 64 and add the step count for a lower target.

```asm
; Source    M   X   Instruction       Interpretation
04:DF19  16   8   LDA $02
04:DF1B  16   8   STA $4204         ; Write the original trial speed as a word to WRDIVL and WRDIVH.
04:DF1E  16   8   LDX #$40
04:DF20  16   8   STX $4206         ; Write byte divisor $40 to WRDIVB.
04:DF23  16   8   NOP               ; Eight NOPs separate divisor write and quotient read.
04:DF24  16   8   NOP
04:DF25  16   8   NOP
04:DF26  16   8   NOP
04:DF27  16   8   NOP
04:DF28  16   8   NOP
04:DF29  16   8   NOP
04:DF2A  16   8   NOP
04:DF2B  16   8   LDA $4214
04:DF2E  16   8   ASL A             ; Base time is twice floor(unsigned speed / 64).
04:DF2F  16   8   LDX $13
04:DF31  16   8   BEQ $04:DF3A
04:DF33  16   8   CLC
04:DF34  16   8   ADC $14           ; Add the count modulo 65536 for a lower target.
04:DF36  16   8   STA $14
04:DF38  16   8   PLP               ; Restore entry flags and widths.
```

### 04:DF39

Return the lower-target trial.

```asm
; Source    M   X   Instruction       Interpretation
04:DF39   8   8   RTS               ; The caller reloads $1A explicitly.
```

### 04:DF3A

Subtract the count for the other vertical direction.

```asm
; Source    M   X   Instruction       Interpretation
04:DF3A  16   8   SEC               ; This can wrap when the impossible flag is set. The caller then omits the horizontal check.
04:DF3B  16   8   SBC $14
04:DF3D  16   8   STA $14
04:DF3F  16   8   PLP
```

### 04:DF40

Return the second time trial.

```asm
; Source    M   X   Instruction       Interpretation
04:DF40   8   8   RTS               ; $14 holds the computed word, even when $1A is nonzero.
```

### 04:DF41

Index the 65-pair coefficient array and extract horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:DF41   8   8   LDA $10
04:DF43   8   8   INC A             ; Increment in byte mode before widening. $FF becomes zero.
04:DF44   8   8   REP #$30
04:DF46  16  16   AND #$00FF        ; Discard B before multiplying the row by four. The last row has byte offset $0100.
04:DF49  16  16   ASL A
04:DF4A  16  16   ASL A
04:DF4B  16  16   TAX
04:DF4C  16  16   SEP #$20
04:DF4E   8  16   LDA $B55E,X       ; Byte loads at DBR=$06 select a signed 16-bit Q13 horizontal coefficient.
04:DF51   8  16   STA $211B
04:DF54   8  16   LDA $B55F,X
04:DF57   8  16   STA $211B
04:DF5A   8  16   LDA $08
04:DF5C   8  16   STZ $211C         ; Load the M7B high byte with the signed speed scale after writing zero.
04:DF5F   8  16   STA $211C
04:DF62   8  16   LDA $2134         ; Discard bits 0..7. Store the next two bytes at $00 and $01.
04:DF65   8  16   LDA $2135
04:DF68   8  16   STA $00
04:DF6A   8  16   LDA $2136
04:DF6D   8  16   STA $01
```

### 04:DF6F

Read the paired vertical coefficient and truncate the index.

```asm
; Source    M   X   Instruction       Interpretation
04:DF6F   8  16   LDA $B560,X       ; The second word is the Q13 vertical coefficient.
04:DF72   8  16   STA $211B
04:DF75   8  16   LDA $B561,X
04:DF78   8  16   STA $211B
04:DF7B   8  16   LDA $08
04:DF7D   8  16   STZ $211C
04:DF80   8  16   STA $211C
04:DF83   8  16   LDA $2134
04:DF86   8  16   LDA $2135         ; Copy product bits 8..23 into $02 and $03 in little-endian order.
04:DF89   8  16   STA $02
04:DF8B   8  16   LDA $2136
04:DF8E   8  16   STA $03
04:DF90   8  16   SEP #$10          ; X becomes a byte. Row 64 clears its visible index to zero. Callers needing a slot pointer must preserve it.
04:DF92   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-actor-30.md`
- `docs/parity/native-code/x2/x2-shared-0481c1.md`
- `XSharpShared/Math/Fixed/Physics/MovementUtil.Discrete.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeProjectile.cs`
- `XSharp.Enemies.X2/Enemies/Functional/ScramblerMotion.cs`
- `XSharp.Enemies.X2/Enemies/AclandaAimData.cs`
- `XSharp.Enemies.X2/Enemies/AclandaHead.cs`
- `XSharp.Tests/X2WireSpongeProjectileTests.cs`
- `XSharp.Tests/X2ScramblerReviewTests.cs`
- `XSharp.Tests/AclandaHeadTests.cs`
- `XSharp.Tests/Fixtures/X2/aclanda-aim.csv`

## Open questions

- Regression in test_x3_launch_solver.py. Equal-height speed $0600 with dx=135 checks rows 0,33,17,9,5,7 and emits row 8, giving (974,1187). At 136 the service returns (1086,1086) from row zero. A separate sweep uses synthetic $0CC0 to distinguish all even outputs. The tests supply completed signed Mode 7 products and unsigned quotients after checking the observed register writes. They establish CPU arithmetic and ordering without measuring device latency.
- In X3 neither long mirror of this address appears as a three-byte operand. All three bank-local occurrences of bytes 22 DE begin JSL $02:D8DE. Dynamic address formation, indirect callers and other revisions remain open. DBR=$06 is the tested mapping. No X3 actor association or active use follows from this service alone.
- X1 $84:ACB4 plus $84:ADEB and X2 $04:81C1 match the 369 X3 bytes once seven local calls and four indexed loads are relocated. X1 inserts another entry before its direction reader. All 130 coefficient words match X1 $86:BBD7 and X2 $06:B332. The controls exercise X1 Dig Labour $83:CEE4 in both facings, X2 Wire Sponge $03:DA5F, Scrambler $02:B2FC and Aclanda $29:B29D. Seed motion is a separate slice after the control request. The dive integrates on its next update.
- XSharp MovementUtil.GetObliqueLaunchVelocity increments the angle and converts to positive-down Y. WireSpongeProjectile.Aim and ScramblerMotion.Aim use the angle itself after the first trial in this source revision. Seven of eight seed expectations and three of seven dive expectations differ from the CPU, while all 50 Aclanda fixture pairs agree. For a seed at dx=48, dy=0 the CPU emits (262,1513) before motion. The historical theory expects (281,1509). These are X2 controller comparisons only.
