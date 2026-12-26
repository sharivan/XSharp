# X2 — Morph Moth rolling alignment, wall reversal and asymmetric braking

Entry `$03:ADCF` at file offset `$01ADCF` in the unheadered image. X2 USA type 3 ID $3B with D at the cocoon, DBR=$06, M8, X8 and binary arithmetic on dispatch. Action $02 aligns the previous swing by testing bit seven across consecutive high angle bytes. Its rolling phase counts visits in a direction-dependent eight-pixel band only after at least one wall. A wall flips both direction bytes, clears horizontal speed and bypasses the clock-gated producer. Expiring in the band selects Brake before any motion. Brake subtracts or adds eight Q8 units per visit and switches to Catch as soon as the high velocity byte is zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $3B | $02 | 1 | Action offset. | `03:AE17` |
| Type 3 ID $3B | $03 | 1 | Roll alignment, movement and braking phases. | `03:ACF6`, `03:AD2F`, `03:AD78`, `03:ADEA`, `03:AE19` |
| Type 3 ID $3B | $05 | 2 | Integer X. Band tests use only the low byte. | `03:AD51`, `03:AD83`, `03:AD99` |
| Type 3 ID $3B | $11 | 1 | Active direction bit 6. | `03:AD59`, `03:AD7B`, `03:ADD7`, `03:ADDB`, `03:ADFA` |
| Type 3 ID $3B | $1A | 2 | Signed Q8 velocity. Brake reads the high byte alone. | `03:AD1E`, `03:ADE3`, `03:ADE5`, `03:AE08` |
| Type 3 ID $3B | $1F | 1 | Horizontal acceleration magnitude. | `03:AD5F` |
| Type 3 ID $3B | $2B | 1 | Prior wall bits refreshed by terrain. | `03:ADAD`, `03:ADAF` |
| Type 3 ID $3B | $33 | 1 | Retained direction bit 6. | `03:AD5B`, `03:ADDD`, `03:ADE1` |
| Type 3 ID $3B | $34 | 1 | Visits remaining in the direction-specific bands. | `03:AD6F`, `03:AD8B`, `03:ADA1` |
| Type 3 ID $3B | $36 | 1 | Byte wall count gates either countdown. | `03:AD65`, `03:AD7F`, `03:AD95`, `03:ADD5` |
| Type 3 ID $3B | $38 | 2 | Alignment increment $0200, zero or $FE00. | `03:AD05`, `03:AD07`, `03:AD14`, `03:AD1A`, `03:AD44` |
| Type 3 ID $3B | $3D | 1 | Previous angle high byte. | `03:AD35`, `03:AD3C` |
| Low WRAM | $1F53 | 2 | Swing angle. | `03:AD09`, `03:AD32`, `03:AD40`, `03:AD46` |
| Low WRAM | $09DD | 2 | Unsigned player X. | `03:AD4E` |
| Low WRAM | $09CC | 1 | Independent feedback clock. | `03:ADB3`, `03:ADED` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:ACFB` | `03 AD` | `03` | `03:AD03` | `03:ACF8` | Roll phase $00. |
| `03:ACFD` | `32 AD` | `03` | `03:AD32` | `03:ACF8` | Roll phase $02. |
| `03:ACFF` | `7B AD` | `03` | `03:AD7B` | `03:ACF8` | Roll phase $04. |
| `03:AD01` | `ED AD` | `03` | `03:ADED` | `03:ACF8` | Roll phase $06. |
| `03:AD2B` | `50 B6` | `03` | `03:B650` | `03:AD2A` | Select base pose zero through the recovery-aware wrapper. |
| `03:AD68` | `42 CB 08` | encoded | `08:CB42` | `03:AD67` | Obtain one draw. |
| `03:AD74` | `50 B6` | `03` | `03:B650` | `03:AD73` | Select base pose three. |
| `03:AD90` | `3A D9 00` | encoded | `00:D93A` | `03:AD8F` | Add eight to the horizontal speed and move. |
| `03:ADA6` | `19 D9 00` | encoded | `00:D919` | `03:ADA5` | Subtract eight and move. |
| `03:ADAA` | `5E CD 08` | encoded | `08:CD5E` | `03:ADA9` | Resolve contact at the moved origin. |
| `03:ADBD` | `A9 DF 08` | encoded | `08:DFA9` | `03:ADBC` | Start vertical shake seven. |
| `03:ADC3` | `1E 85 00` | encoded | `00:851E` | `03:ADC2` | Queue command $72. |
| `03:ADCD` | `D1 B2` | `03` | `03:B2D1` | `03:ADCC` | Delegate the independent every-fourth-clock shed test with zero Y offset. |
| `03:ADD2` | `1E 85 00` | encoded | `00:851E` | `03:ADD1` | Queue command $22. |
| `03:ADF7` | `1E 85 00` | encoded | `00:851E` | `03:ADF6` | Queue command $72 on multiples of sixteen. |
| `03:ADFF` | `3A D9 00` | encoded | `00:D93A` | `03:ADFE` | Add eight and move. |
| `03:AE05` | `19 D9 00` | encoded | `00:D919` | `03:AE04` | Subtract eight and move. |
| `03:AE13` | `D1 B2` | `03` | `03:B2D1` | `03:AE12` | Otherwise check shedding with zero Y offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:ACF6

Existing substate dispatcher anchoring the selected bank-$03 words.

```asm
; Source    M   X   Instruction       Interpretation
03:ACF6   8   8   LDX $03           ; Read the even substate byte.
03:ACF8   8   8   JMP ($ACFB,X)     ; Jump through the bank-$03 local table indexed by bytes.
```

### 03:AD03

Select angular speed by comparison with the center.

```asm
; Source    M   X   Instruction       Interpretation
03:AD03   8   8   SEP #$20
03:AD05   8   8   STZ $38           ; Clear both increment bytes first.
03:AD07   8   8   STZ $39
03:AD09   8   8   LDA $1F54
03:AD0C   8   8   CMP #$80          ; Compare the high byte with $80.
03:AD0E   8   8   BEQ $03:AD1C      ; Equality keeps zero.
03:AD10   8   8   BCS $03:AD18      ; Higher angles need a negative increment.
03:AD12   8   8   LDA #$02
03:AD14   8   8   STA $39           ; Lower angles add $0200.
03:AD16   8   8   BRA $03:AD1C      ; Go to the velocity reset.
```

### 03:AD18

Alignment initialization and existing pose call.

```asm
; Source    M   X   Instruction       Interpretation
03:AD18   8   8   LDA #$FE
03:AD1A   8   8   STA $39           ; Set the high byte to $FE for −512.
03:AD1C   8   8   REP #$20
03:AD1E  16   8   STZ $1A           ; Clear horizontal and upward speeds.
03:AD20  16   8   STZ $1C
03:AD22  16   8   SEP #$20
03:AD24   8   8   STZ $37           ; Reset display slice and wall count.
03:AD26   8   8   STZ $36
03:AD28   8   8   LDA #$00
03:AD2A   8   8   JSR $B650         ; Select base pose zero through the recovery-aware wrapper.
03:AD2D   8   8   LDA #$02
03:AD2F   8   8   STA $03           ; Continue in phase two.
03:AD31   8   8   RTS
```

### 03:AD32

Step the angle only when its high bit has not crossed.

```asm
; Source    M   X   Instruction       Interpretation
03:AD32   8   8   LDA $1F54
03:AD35   8   8   EOR $3D           ; XOR current and previous high bytes.
03:AD37   8   8   BMI $03:AD4C      ; The sign flag reports a changed bit seven.
03:AD39   8   8   LDA $1F54
03:AD3C   8   8   STA $3D           ; Save the old high byte.
03:AD3E   8   8   REP #$20
03:AD40  16   8   LDA $1F53
03:AD43  16   8   CLC
03:AD44  16   8   ADC $38           ; Add signed increment modulo 65536.
03:AD46  16   8   STA $1F53
03:AD49  16   8   SEP #$20
03:AD4B   8   8   RTS
```

### 03:AD4C

Crossing chooses a direction and one random countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:AD4C   8   8   REP #$20
03:AD4E  16   8   LDA $09DD
03:AD51  16   8   CMP $05           ; Compare player X against actor X.
03:AD53  16   8   SEP #$20
03:AD55   8   8   BCS $03:AD5D      ; Equal or greater skips the direction OR.
03:AD57   8   8   LDA #$40
03:AD59   8   8   TSB $11           ; Left player sets bit 6 in both attributes and retained direction.
03:AD5B   8   8   TSB $33
03:AD5D   8   8   LDA #$08
03:AD5F   8   8   STA $1F           ; Set horizontal acceleration to eight.
03:AD61   8   8   STZ $1E           ; Remove gravity.
03:AD63   8   8   STZ $28           ; Reset weapon response row and wall count.
03:AD65   8   8   STZ $36
03:AD67   8   8   JSL $08CB42       ; Obtain one draw.
03:AD6B   8   8   AND #$07
03:AD6D   8   8   INC A
03:AD6E   8   8   INC A
03:AD6F   8   8   STA $34           ; Store two through nine.
03:AD71   8   8   LDA #$03
03:AD73   8   8   JSR $B650         ; Select base pose three.
03:AD76   8   8   LDA #$04
03:AD78   8   8   STA $03           ; Enter phase four.
03:AD7A   8   8   RTS
```

### 03:AD7B

Existing positive-acceleration branch at the countdown edge.

```asm
; Source    M   X   Instruction       Interpretation
03:AD7B   8   8   BIT $11           ; Attribute bit 6 reaches V.
03:AD7D   8   8   BVS $03:AD95
03:AD7F   8   8   LDA $36
03:AD81   8   8   BEQ $03:AD8F      ; A zero wall count skips the band test.
03:AD83   8   8   LDA $05
03:AD85   8   8   AND #$F8
03:AD87   8   8   CMP #$58          ; The low X byte must be $58 through $5F.
03:AD89   8   8   BNE $03:AD8F
03:AD8B   8   8   DEC $34
03:AD8D   8   8   BEQ $03:ADE8      ; Expiry selects Brake before motion.
03:AD8F   8   8   JSL $00D93A       ; Add eight to the horizontal speed and move.
03:AD93   8   8   BRA $03:ADA9      ; Join the common terrain check.
```

### 03:AD95

Opposite band and shared post-movement wall gate.

```asm
; Source    M   X   Instruction       Interpretation
03:AD95   8   8   LDA $36
03:AD97   8   8   BEQ $03:ADA5      ; Require a prior wall.
03:AD99   8   8   LDA $05
03:AD9B   8   8   AND #$F8
03:AD9D   8   8   CMP #$A8          ; Check low X byte $A8 through $AF.
03:AD9F   8   8   BNE $03:ADA5
03:ADA1   8   8   DEC $34
03:ADA3   8   8   BEQ $03:ADE8      ; Take the same expiry branch.
03:ADA5   8   8   JSL $00D919       ; Subtract eight and move.
03:ADA9   8   8   JSL $08CD5E       ; Resolve contact at the moved origin.
03:ADAD   8   8   LDA $2B
03:ADAF   8   8   BIT #$03
03:ADB1   8   8   BNE $03:ADCF      ; Either low contact bit selects the wall response.
03:ADB3   8   8   LDA $09CC
03:ADB6   8   8   AND #$07          ; Every eighth clock requests feedback.
03:ADB8   8   8   BNE $03:ADC6
03:ADBA   8   8   LDA #$07
03:ADBC   8   8   JSL $08DFA9       ; Start vertical shake seven.
03:ADC0   8   8   LDA #$72
03:ADC2   8   8   JSL $00851E       ; Queue command $72.
03:ADC6   8   8   STZ $0000
03:ADC9   8   8   STZ $0001
03:ADCC   8   8   JMP $B2D1         ; Delegate the independent every-fourth-clock shed test with zero Y offset.
```

### 03:ADCF

A wall suppresses normal feedback and shedding on this visit.

```asm
; Source    M   X   Instruction       Interpretation
03:ADCF   8   8   LDA #$22
03:ADD1   8   8   JSL $00851E       ; Queue command $22.
03:ADD5   8   8   INC $36           ; Increment the byte wall count.
03:ADD7   8   8   LDA $11
03:ADD9   8   8   EOR #$40          ; Toggle direction in the active attributes.
03:ADDB   8   8   STA $11
03:ADDD   8   8   LDA $33
03:ADDF   8   8   EOR #$40          ; Toggle the retained direction too.
03:ADE1   8   8   STA $33
03:ADE3   8   8   STZ $1A           ; Zero both horizontal velocity bytes before returning.
03:ADE5   8   8   STZ $1B
03:ADE7   8   8   RTS
```

### 03:ADE8

Countdown exit.

```asm
; Source    M   X   Instruction       Interpretation
03:ADE8   8   8   LDA #$06
03:ADEA   8   8   STA $03           ; Set phase six without an arc step or terrain call.
03:ADEC   8   8   RTS
```

### 03:ADED

Existing brake step for negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
03:ADED   8   8   LDA $09CC
03:ADF0   8   8   AND #$0F          ; Check the low four bits of the game clock.
03:ADF2   8   8   BNE $03:ADFA
03:ADF4   8   8   LDA #$72
03:ADF6   8   8   JSL $00851E       ; Queue command $72 on multiples of sixteen.
03:ADFA   8   8   BIT $11
03:ADFC   8   8   BVC $03:AE04      ; Clear V takes the opposite acceleration.
03:ADFE   8   8   JSL $00D93A       ; Add eight and move.
03:AE02   8   8   BRA $03:AE08      ; Join the high-byte check.
```

### 03:AE04

Existing brake step for positive velocity and completion test.

```asm
; Source    M   X   Instruction       Interpretation
03:AE04   8   8   JSL $00D919       ; Subtract eight and move.
03:AE08   8   8   LDA $1B           ; Read only the high velocity byte.
03:AE0A   8   8   BEQ $03:AE15      ; Values from zero to +255 finish immediately.
03:AE0C   8   8   STZ $0000
03:AE0F   8   8   STZ $0001
03:AE12   8   8   JMP $B2D1         ; Otherwise check shedding with zero Y offset.
```

### 03:AE15

Enter Catch without clearing the residual velocity here.

```asm
; Source    M   X   Instruction       Interpretation
03:AE15   8   8   LDA #$04
03:AE17   8   8   STA $02           ; Change action to four.
03:AE19   8   8   STZ $03           ; Clear the substate for thread creation.
03:AE1B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-shared-03b364.md`
- `docs/parity/native-code/x2/x2-shared-03b4ac.md`
- `docs/parity/native-code/x2/x2-shared-03b650.md`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-pool-fa37-22.md`
- `XSharp.Bosses.X2/Controllers/MorphMothTerrain.cs`
- `XSharp.Bosses.X2/Controllers/X2FlatTerrain.cs`
- `XSharp.Tests/X2MorphMothTerrainTests.cs`
- `tools/parity/test_x2_bank03_moth.py`

## Open questions

- Count from the first ordinary Drop visit. Test the original stage 1 and 12 foregrounds with a shape-zero descriptor, X at room center, Y 64 pixels below the top, zero velocities, gravity 64, angle $80A1, previous sign clear and random seed zero. The floor at local Y=192 stops the body at 191 on visit 31. Visit 32 resets motion. Visit 33 crosses the stored sign and the draw seeds two. With player X ten pixels right, the wall occurs on visit 114 at local X=229+200/256. Brake starts at 175 with velocity −480. Visit 235 selects Catch at X=117+72/256 with velocity zero.
- With the player ten pixels left the wall is at X=26+56/256 on visit 114. Brake starts at 179 with +512 and Catch starts at 212 at X=139+176/256 with +248. Independently, post-step words $0100 and $FFFF keep braking. $00FF and zero finish. The controlled alignment cases cover all three initial angle comparisons and both crossing directions. Queue cursors reset per visit, without running attacks by spawned $22 children.
- MorphMothControl.Cocoon uses the same high-byte completion criterion, post-movement wall response and timer bands. The native count decrements once per qualifying visit rather than once per band crossing. This room test supplies prior integer coordinates before each action and leaves managed terrain probe equivalence and simultaneous player damage open.
