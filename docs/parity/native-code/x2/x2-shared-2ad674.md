# X2 — Sigma Virus defeat, nonzero palette gate and final progression handoff

Entry `$2A:D674` at file offset `$155674` in the unheadered image. The second Sigma form is an observed producer for the short boss-fade path. At stage 05 event 50 ($29:E71A), type 3 $67 has a replacement branch at $2A:E57B after loading. A free slot receives ID $5E, X=$0E80, Y=$0D80. $2A:D124 sets $1F72 to one. A fatal receiver result sets it to $FF at $2A:DCB4 and enters lifetime four. The progression path through $2A:D674 keeps $FF through accumulated wait count 246, then accepts status four and publishes variant five. The listing adds the missing rotation, size and oscillation loops to the previously documented setup, dialogue and palette code. D is the actor, DBR=$06, A8/X8 at dispatch. D=0 in the palette task. Decimal mode is clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F4F | 1 | Republished room signal during lifetime four. | `2A:D676` |
| Actor D | +$02 | 1 | Local phase offset, even and unscaled in the pointer table. | `2A:D679`, `2A:D67B`, `2A:D801`, `2A:D81D`, `2A:D83B`, `2A:D850`, `2A:D864`, `2A:D86D`, `2A:D2FD` |
| Actor D | +$13 | 1 | Direction index updated after the bounds correction. | `2A:D77B`, `2A:D797`, `2A:D7A2` |
| Actor D | +$39 | 2 | Remaining oscillations or long delay, followed by the eight-visit delay byte. Action four reuses the byte as a moving countdown, consumed only after an in-range result. | `2A:D7F9`, `2A:D841`, `2A:D844`, `2A:D84A`, `2A:D862`, `2A:D869`, `2A:D2D9`, `2A:D2F7` |
| Low WRAM | $0882 | 2 | Original size from $28:E006 and live size restored on phase $0C. | `2A:D7E4`, `2A:D7E9`, `2A:D7EC`, `2A:D7F1`, `2A:D7F4` |
| Low WRAM | $0898 | 1 | Displacement adjusted modulo 256 and recovered by sign. | `2A:D810`, `2A:D815`, `2A:D82E`, `2A:D833`, `2A:D838`, `2A:D854`, `2A:D859` |
| Low WRAM | $089F | 2 | Magnitude increasing by eight to $0600. | `2A:D768`, `2A:D76B`, `2A:D776`, `2A:D787` |
| Low WRAM | $08A1 | 1 | Current oscillation threshold index modulo four. | `2A:D7FB`, `2A:D80C`, `2A:D821`, `2A:D829` |
| Low WRAM | $08A8 | 1 | Enable for the periodic command clock. Clear on size restoration. | `2A:D7FE` |
| Cx4 in DBR $06 | $7F80 | 5 | Angle and magnitude words at byte offsets zero and three. | `2A:D784`, `2A:D78A`, `2A:D29C`, `2A:D2B7`, `2A:D2BA`, `2A:D2C5`, `2A:D2D3`, `2A:D2E4` |
| Actor D | +$03 | 1 | Action four phase offset two or four, reset on exit. | `2A:D25E`, `2A:D2DB`, `2A:D2DD`, `2A:D2FF` |
| Actor D | +$05 | 2 | Integer X. The fractional byte at +$04 never participates in the comparison. | `2A:DC22`, `2A:DC36` |
| Actor D | +$08 | 2 | Integer Y. A correction on this axis supersedes a horizontal return code. | `2A:DC3A`, `2A:DC4E` |
| Actor D | +$14 | 2 | Angle retained for the timed move. | `2A:D2E2` |
| Low WRAM | $0884 | 4 | Two 16-bit parameters loaded into the first device request in action four, phase two. | `2A:D299`, `2A:D29F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:D6A8` | `CE D6` | `2A` | `2A:D6CE` | `2A:D67B` | Lock and start the 120-visit wait. |
| `2A:D6AA` | `F4 D6` | `2A` | `2A:D6F4` | `2A:D67B` | Release the pool restrictions. |
| `2A:D6AC` | `04 D7` | `2A` | `2A:D704` | `2A:D67B` | Wait for the player ground bit. |
| `2A:D6AE` | `2D D7` | `2A` | `2A:D72D` | `2A:D67B` | Wait for the three counters to stop. |
| `2A:D6B0` | `51 D7` | `2A` | `2A:D751` | `2A:D67B` | Rotate and shrink. |
| `2A:D6B2` | `C5 D7` | `2A` | `2A:D7C5` | `2A:D67B` | Wait 60 and recenter. |
| `2A:D6B4` | `E3 D7` | `2A` | `2A:D7E3` | `2A:D67B` | Restore the saved size. |
| `2A:D6B6` | `06 D8` | `2A` | `2A:D806` | `2A:D67B` | Decrease the phase byte. |
| `2A:D6B8` | `2D D8` | `2A` | `2A:D82D` | `2A:D67B` | Recover to zero. |
| `2A:D6BA` | `44 D8` | `2A` | `2A:D844` | `2A:D67B` | Delay and repeat eight times. |
| `2A:D6BC` | `53 D8` | `2A` | `2A:D853` | `2A:D67B` | Make the final negative step. |
| `2A:D6BE` | `69 D8` | `2A` | `2A:D869` | `2A:D67B` | Wait 31 visits. |
| `2A:D6C0` | `72 D8` | `2A` | `2A:D872` | `2A:D67B` | Reduce scale to zero. |
| `2A:D6C2` | `99 D8` | `2A` | `2A:D899` | `2A:D67B` | Wait 240 visits. |
| `2A:D6C4` | `A2 D8` | `2A` | `2A:D8A2` | `2A:D67B` | Request dialogue $36. |
| `2A:D6C6` | `B2 D8` | `2A` | `2A:D8B2` | `2A:D67B` | Observe dialogue and post the palette task. |
| `2A:D6C8` | `C9 D8` | `2A` | `2A:D8C9` | `2A:D67B` | Observe status four. |
| `2A:D6CA` | `D9 D8` | `2A` | `2A:D8D9` | `2A:D67B` | Count down 63 and publish variant five. |
| `2A:D6CC` | `EA D8` | `2A` | `2A:D8EA` | `2A:D67B` | Return. |
| `2A:D790` | `E3 D9` | `2A` | `2A:D9E3` | `2A:D78F` | Use the relocated device command and apply its signed output to the position. |
| `2A:D793` | `1E DC` | `2A` | `2A:DC1E` | `2A:D792` | Check horizontal and then vertical limits. X receives zero, one or two. |
| `2A:D809` | `1E 85 00` | encoded | `00:851E` | `2A:D808` | Send command $7B on each downward step. |
| `2A:D265` | `97 D2` | `2A` | `2A:D297` | `2A:D260` | Offset two calculates a nonzero duration. |
| `2A:D267` | `E0 D2` | `2A` | `2A:D2E0` | `2A:D260` | Offset four applies a vector, bounds and countdown. |
| `2A:D2B2` | `83 26 7E` | encoded | `7E:2683` | `2A:D2B1` | Run the relocated command bridge with A=2 and Y=$15. |
| `2A:D2D0` | `83 26 7E` | encoded | `7E:2683` | `2A:D2CF` | Run the same bridge with A=2 and Y=5. |
| `2A:D2F0` | `E3 D9` | `2A` | `2A:D9E3` | `2A:D2EF` | Use the previously reviewed command $10 bridge and both signed 24-bit coordinate additions. |
| `2A:D2F3` | `1E DC` | `2A` | `2A:DC1E` | `2A:D2F2` | Resolve position after movement, leaving axis code in X and byte A. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DB47` | `035B47` | `2A:D781` | 4 | 2 | 2 | 8 | Four angle words indexed by twice the current direction byte. |
| `06:DB4F` | `035B4F` | `2A:D818` | 4 | 1 | 1 | 4 | Oscillation thresholds. From zero each four-pass group takes 13, 9, 9 and 5 negative steps. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:D674

Lifetime four holds the room signal while scheduling its local phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:D674   8   8   LDA #$7F
2A:D676   8   8   STA $1F4F         ; Republish $7F each visit. An intervening dialogue writer can replace it for part of that visit.
2A:D679   8   8   LDX $02           ; Even phase offsets run from zero through $24.
2A:D67B   8   8   JSR ($D6A8,X)     ; Dispatch one phase. The common continuation processes coordinates unless $08A4 is set.
```

### 2A:D766

Continue the three phase advances at $D751. Rotate using one of four directions.

```asm
; Source    M   X   Instruction       Interpretation
2A:D766   8   8   REP #$21          ; Widen A, clear carry and increment the magnitude by eight.
2A:D768  16   8   LDA $089F
2A:D76B  16   8   ADC #$0008
2A:D76E  16   8   CMP #$0600        ; Cap at $0600 inclusive.
2A:D771  16   8   BCC $2A:D776
2A:D773  16   8   LDA #$0600
2A:D776  16   8   STA $089F
2A:D779  16   8   SEP #$20
2A:D77B   8   8   LDA $13
2A:D77D   8   8   ASL A             ; Double the direction number for word indexing.
2A:D77E   8   8   TAX
2A:D77F   8   8   REP #$20
2A:D781  16   8   LDA $DB47,X       ; Read the angle from DBR $06.
2A:D784  16   8   STA $7F80
2A:D787  16   8   LDA $089F
2A:D78A  16   8   STA $7F83         ; The magnitude goes to the second parameter.
2A:D78D  16   8   SEP #$20
2A:D78F   8   8   JSR $D9E3         ; Use the relocated device command and apply its signed output to the position.
2A:D792   8   8   JSR $DC1E         ; Check horizontal and then vertical limits. X receives zero, one or two.
2A:D795   8   8   BEQ $2A:D7A4      ; Inside both intervals, retain direction.
2A:D797   8   8   LDA $13
2A:D799   8   8   DEX               ; A horizontal-only clamp has X=1 before this decrement.
2A:D79A   8   8   BNE $2A:D7A0
2A:D79C   8   8   EOR #$01          ; Toggle the low direction bit.
```

### 2A:D79E

Horizontal-only continuation.

```asm
; Source    M   X   Instruction       Interpretation
2A:D79E   8   8   BRA $2A:D7A2      ; Skip the second XOR and publish the changed direction.
```

### 2A:D7A0

The vertical result takes precedence, including at a corner.

```asm
; Source    M   X   Instruction       Interpretation
2A:D7A0   8   8   EOR #$03          ; Toggle both bits for a vertical clamp.
2A:D7A2   8   8   STA $13           ; Publish for the next visit. $D7A4 continues the size countdown.
```

### 2A:D7E3

Phase $0C restores the original size one unit at a time.

```asm
; Source    M   X   Instruction       Interpretation
2A:D7E3   8   8   CLC
2A:D7E4   8   8   LDA $0883
2A:D7E7   8   8   ADC #$01
2A:D7E9   8   8   STA $0883         ; Store the increment before comparing with the saved byte.
2A:D7EC   8   8   CMP $0882
2A:D7EF   8   8   BCC $2A:D805      ; Below target, defer all later changes.
2A:D7F1   8   8   LDA $0882
2A:D7F4   8   8   STA $0883         ; Cap the live byte at the original.
2A:D7F7   8   8   LDA #$08
2A:D7F9   8   8   STA $39           ; Arm eight oscillations with table index zero. Clear the repeating request flag.
2A:D7FB   8   8   STZ $08A1
2A:D7FE   8   8   STZ $08A8
2A:D801   8   8   INC $02           ; Advance to $0E.
2A:D803   8   8   INC $02
2A:D805   8   8   RTS
```

### 2A:D806

Phase $0E decrements the displacement through a table threshold.

```asm
; Source    M   X   Instruction       Interpretation
2A:D806   8   8   LDA #$7B
2A:D808   8   8   JSL $00851E       ; Send command $7B on each downward step.
2A:D80C   8   8   LDX $08A1         ; Read the current byte index before advancing it.
2A:D80F   8   8   CLC
2A:D810   8   8   LDA $0898
2A:D813   8   8   ADC #$FF          ; Add $FF with clear carry, producing a one-unit decrease modulo 256.
2A:D815   8   8   STA $0898
2A:D818   8   8   CMP $DB4F,X       ; Four unsigned thresholds in DBR $06.
2A:D81B   8   8   BCS $2A:D82C      ; Remain in this phase through equality. The first strictly smaller byte starts recovery.
2A:D81D   8   8   INC $02
2A:D81F   8   8   INC $02
2A:D821   8   8   INC $08A1         ; Increment then mask to two bits.
2A:D824   8   8   LDA $08A1
2A:D827   8   8   AND #$03
2A:D829   8   8   STA $08A1
2A:D82C   8   8   RTS
```

### 2A:D82D

Phase $10 restores the displacement.

```asm
; Source    M   X   Instruction       Interpretation
2A:D82D   8   8   CLC
2A:D82E   8   8   LDA $0898
2A:D831   8   8   ADC #$01          ; Increase the displacement one unit per visit.
2A:D833   8   8   STA $0898
2A:D836   8   8   BMI $2A:D843      ; Continue while the updated byte is negative.
2A:D838   8   8   STZ $0898         ; Normalize to zero, select $12 and arm eight visits.
2A:D83B   8   8   INC $02
2A:D83D   8   8   INC $02
2A:D83F   8   8   LDA #$08
2A:D841   8   8   STA $3A
2A:D843   8   8   RTS
```

### 2A:D844

Phase $12 delays between oscillations.

```asm
; Source    M   X   Instruction       Interpretation
2A:D844   8   8   DEC $3A           ; Decrement the short delay before testing for zero.
2A:D846   8   8   BNE $2A:D852
2A:D848   8   8   LDA #$0E
2A:D84A   8   8   DEC $39           ; Only decrement the repeat count on expiry.
2A:D84C   8   8   BNE $2A:D850      ; Repeat at $0E until all eight have completed.
2A:D84E   8   8   LDA #$14          ; Last delay enters phase $14.
2A:D850   8   8   STA $02
2A:D852   8   8   RTS
```

### 2A:D853

Phase $14 performs a final decrease.

```asm
; Source    M   X   Instruction       Interpretation
2A:D853   8   8   CLC
2A:D854   8   8   LDA $0898
2A:D857   8   8   ADC #$FF          ; Starting at zero, reach $F3 after thirteen decrements.
2A:D859   8   8   STA $0898
2A:D85C   8   8   CMP #$F4
2A:D85E   8   8   BCS $2A:D868      ; Unsigned $F4 still waits.
2A:D860   8   8   LDA #$1F
2A:D862   8   8   STA $39           ; Arm 31 and advance to $16.
2A:D864   8   8   INC $02
2A:D866   8   8   INC $02
2A:D868   8   8   RTS
```

### 2A:D869

Phase $16 holds before the scale reduction.

```asm
; Source    M   X   Instruction       Interpretation
2A:D869   8   8   DEC $39           ; Decrement first. On zero select $18, whose $0880 countdown is covered in x2-shared-2ad8eb.
2A:D86B   8   8   BNE $2A:D871
2A:D86D   8   8   INC $02
2A:D86F   8   8   INC $02
2A:D871   8   8   RTS
```

### 2A:D25E

Action four phase dispatch, extending the setup in x2-shared-2ada71.

```asm
; Source    M   X   Instruction       Interpretation
2A:D25E   8   8   LDX $03
2A:D260   8   8   JMP ($D263,X)     ; The existing offset-zero review covers the angle input and channel plan. The remaining entries route to duration and motion.
```

### 2A:D297

Compute duration from two ordered Cx4 requests.

```asm
; Source    M   X   Instruction       Interpretation
2A:D297   8   8   REP #$20          ; Use word A for the two inputs.
2A:D299  16   8   LDA $0884
2A:D29C  16   8   STA $7F80         ; Place the first word in the low two bytes of $7F80..82.
2A:D29F  16   8   LDA $0886
2A:D2A2  16   8   STA $7F83         ; Place the second word at $7F83.
2A:D2A5  16   8   SEP #$20
2A:D2A7   8   8   STZ $7F82
2A:D2AA   8   8   STZ $7F85         ; Zero both high bytes before the first device call.
2A:D2AD   8   8   LDA #$02
2A:D2AF   8   8   LDY #$15
2A:D2B1   8   8   JSL $7E2683       ; Run the relocated command bridge with A=2 and Y=$15.
2A:D2B5   8   8   REP #$20
2A:D2B7  16   8   LDA $7F80
2A:D2BA  16   8   STA $7F81         ; Read the device word then stage it one byte higher for the next command.
2A:D2BD  16   8   LDA #$0300
2A:D2C0  16   8   STA $7F83         ; Use $0300 as the second word.
2A:D2C3  16   8   SEP #$20
2A:D2C5   8   8   STZ $7F80         ; Clear the low byte of the shifted operand and the high byte of the second one.
2A:D2C8   8   8   STZ $7F85
2A:D2CB   8   8   LDA #$02
2A:D2CD   8   8   LDY #$05
2A:D2CF   8   8   JSL $7E2683       ; Run the same bridge with A=2 and Y=5.
2A:D2D3   8   8   LDA $7F80
2A:D2D6   8   8   BNE $2A:D2D9      ; A nonzero low result is already the duration.
2A:D2D8   8   8   INC A             ; Replace zero with one to exclude countdown underflow on the first step.
2A:D2D9   8   8   STA $39
2A:D2DB   8   8   INC $03           ; Advance the phase offset by two.
2A:D2DD   8   8   INC $03
2A:D2DF   8   8   RTS
```

### 2A:D2E0

Timed move ends at either limit or countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
2A:D2E0   8   8   REP #$20
2A:D2E2  16   8   LDA $14           ; Copy the angle word retained from phase zero.
2A:D2E4  16   8   STA $7F80
2A:D2E7  16   8   LDA #$0300
2A:D2EA  16   8   STA $7F83         ; Magnitude is fixed at $0300.
2A:D2ED  16   8   SEP #$20
2A:D2EF   8   8   JSR $D9E3         ; Use the previously reviewed command $10 bridge and both signed 24-bit coordinate additions.
2A:D2F2   8   8   JSR $DC1E         ; Resolve position after movement, leaving axis code in X and byte A.
2A:D2F5   8   8   BNE $2A:D2FB      ; A correction exits without consuming a timer count.
2A:D2F7   8   8   DEC $39
2A:D2F9   8   8   BNE $2A:D301      ; Stay in action four while the decremented duration remains positive.
2A:D2FB   8   8   LDA #$08
2A:D2FD   8   8   STA $02           ; Select action eight and restart at phase zero.
2A:D2FF   8   8   STZ $03
2A:D301   8   8   RTS
```

### 2A:DC1E

Horizontal lower limit with byte index and widened A.

```asm
; Source    M   X   Instruction       Interpretation
2A:DC1E   8   8   LDX #$00          ; Start with axis indicator zero.
2A:DC20   8   8   REP #$20
2A:DC22  16   8   LDA $05
2A:DC24  16   8   CMP #$0E20        ; Unsigned equality with $0E20 is in bounds.
2A:DC27  16   8   BCS $2A:DC2E
2A:DC29  16   8   LDA #$0E21        ; Only a value strictly below that bound receives $0E21.
2A:DC2C  16   8   BRA $2A:DC36
```

### 2A:DC2E

Horizontal upper limit and vertical lower limit.

```asm
; Source    M   X   Instruction       Interpretation
2A:DC2E  16   8   CMP #$0EE0
2A:DC31  16   8   BCC $2A:DC3A      ; An X strictly below $0EE0 skips correction.
2A:DC33  16   8   LDA #$0EDF
2A:DC36  16   8   STA $05           ; Replace the integer word, retaining +$04.
2A:DC38  16   8   LDX #$01          ; Report one unless the vertical test overrides it.
2A:DC3A  16   8   LDA $08
2A:DC3C  16   8   CMP #$0D20
2A:DC3F  16   8   BCS $2A:DC46      ; Y equal to $0D20 remains unchanged.
2A:DC41  16   8   LDA #$0D21        ; A smaller Y is raised to $0D21.
2A:DC44  16   8   BRA $2A:DC4E
```

### 2A:DC46

Vertical upper limit and priority return.

```asm
; Source    M   X   Instruction       Interpretation
2A:DC46  16   8   CMP #$0D90
2A:DC49  16   8   BCC $2A:DC52      ; Y strictly below $0D90 needs no correction.
2A:DC4B  16   8   LDA #$0D8F
2A:DC4E  16   8   STA $08           ; Write the integer Y while retaining +$07.
2A:DC50  16   8   LDX #$02          ; Overwrite the indicator with two even if X changed.
2A:DC52  16   8   SEP #$20
2A:DC54   8   8   TXA               ; TXA after SEP sets N and Z from the code. C retains the final Y comparison.
2A:DC55   8   8   RTS               ; Return A8/X8 with Y unchanged.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-actor-fishern.md`
- `docs/parity/native-code/x2/x2-shared-2adcb8.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-shared-2ad8eb.md`
- `docs/parity/native-code/x2/x2-shared-2add04.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-0093a8.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/test_x2_bank00_defeat.py`
- `tools/parity/test_x2_room_effects.py`

## Open questions

- The regression starts after the preceding form has requested replacement, with $67 in $0D18, lifetime six, +$02=1, stage 05 and variant four. $0040 nonzero leaves the old form waiting. Zero with the enemy pool full retires the old form without a successor. With a free $0D58 it enters $5E. Hold player ground bit four and $09DB=8. The third $5E visit sets the gate. Visit 427 clears $0895. Keep the combat action fixed at this point and alternate the real $01:8C34 weapon with the $2A:D1D6 receiver tail, player and body at ($0E80,$0D80), player HP eight, action $42, logic ticks 0..16. The first changed routing field on the lethal tick is body +$01=4, followed by clears at +$02/+03, $1F1D=1 and $1F72=$FF.
- Count defeat visits from one after the hit. With the controlled Cx4 output, +$02 reaches $08 on visit 123, $0A on 435, $0C on 495, $0E on 608, $14 on 816, $16 on 829, $18 on 860, $1A on 996 and $1C on 1236. Visit 1237 requests message $36, sets $1F3F bit seven and enters $1E. A busy visit cannot post the palette task. Entering the real dialogue close with one shrinking extent lets $02:E66E release the gate. The next $2A:D8B2 visit posts $93A8 to task $20 and advances to $20.
- Accumulate waits from zero independently of actor visits. The $00:93A8 regression runs both palette ranges through the actual arithmetic and intercepts only $816B. At counts 0, 62 and 154 the status byte $0058 becomes 0, 1 and 2. At 246 both 3 and 4 are written without yielding. The task retires. There is no status 5 or $FF. The first black sample at $0300 is then $7FFF, the second at $0480 is zero. The $0400..047F gap is outside the two walks. See x2-shared-0093a8 for the ordinary control and range comparison.
- $2A:D8C9 accepts four on the next observation and writes +$39=63 and +$02=$22. On the 63rd subsequent body visit, $2A:D8DD increments $1F36, $2A:D8E2 publishes $1FAE=5 and +$02 becomes $24. At this boundary the test sees $1F36=1, $1F72=$FF, $1F1D=1 and $1F4F=$7F. Do not route this final form through the ordinary status-five hold in $2A:C02C. The reviewed X2 module does not register this encounter. The generic Boss.OnThink timing alone does not imply this handoff.
- This is a controlled CPU chain. The external request at $008457 is intercepted. The relocated Cx4 wrapper runs after its real loader, with idle status and zero output displacement. The first effect pair runs, repeated region requests are intercepted, and the reader delay is excluded. The previous fight, unrestricted combat movement, concurrent task effects, hardware output and whole-movie reachability remain open. No claim of uniqueness across indirect or overlapping WRAM writes or other games is made.
- Both rotation at $2A:D792 and the timed move at $2A:D2F2 call $2A:DC1E (file $155C1E). Integer X in [$0E20,$0EE0) and Y in [$0D20,$0D90) survive. Below either lower bound the integer is set one pixel above it. At or above either upper bound the integer becomes one pixel below it. The fractional bytes survive both stores. Corner corrections change both coordinates but return two, so rotation flips both direction bits. A timed move ends before decrement when either axis is corrected. Otherwise expiry alone changes action. The 49-pair direct test includes both equalities, zero and $FFFF.
- Action four substep two uses the actual $00:CE41 loader and $7E:2683 bridge for commands $15 and $05. Supplying a constant $7F80 read of 0, 1, 2 or $1234 gives timers 1, 1, 2 or 52. On the next substep, a supplied horizontal displacement of minus one subpixel at $0E20.00 reaches $0E21.FF. A simultaneous plus 256 vertical displacement at $0D8F.00 returns code two. The tests trace operands and control response. They do not simulate Cx4 arithmetic. The registered Sigma Virus stub still needs both consumers and the asymmetric lower-bound behavior.
