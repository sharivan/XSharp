# X2 — Rideroid G jump, air punch continuation and landing requests

Entry `$03:9AC1` at file offset `$019AC1` in the unheadered image. X2 USA type 3 ID $2F with D at the pilot, DBR=$06, M8, X8 and binary arithmetic. The active jump gate compares upward velocity sign, the prior ceiling bit and finally absolute X separation. AirPunch keeps the current velocities. Its end marker writes the action byte at $03:9B11 without clearing the phase. The resulting Jump or Fall resumes without a fresh impulse or script reset. Ordinary state changes use $03:9E2E, which clears that latch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $2F | $02 | 1 | Direct store on the AirPunch end marker. | `03:984B`, `03:9B11` |
| Type 3 ID $2F | $03 | 1 | Phase one suppresses fresh entry into Jump or Fall. | `03:9A82`, `03:9AE8`, `03:9C3C` |
| Type 3 ID $2F | $0F | 1 | Sign marks pose completion. | `03:9B03`, `03:9C8D` |
| Type 3 ID $2F | $10 | 1 | Force latch in bit 7. | `03:9A88`, `03:9AA2` |
| Type 3 ID $2F | $1A | 2 | Horizontal Q8 velocity can reverse at takeoff. | `03:9A96`, `03:9A9C` |
| Type 3 ID $2F | $1C | 2 | Signed upward Q8 velocity, high-byte sign tested before movement. | `03:9AA6`, `03:9AAA`, `03:9AC1`, `03:9AF6`, `03:9AF8`, `03:9B07`, `03:9C5C`, `03:9C60` |
| Type 3 ID $2F | $2B | 1 | Ceiling bit 3 and ground bit 2. | `03:9AC5`, `03:9AF0`, `03:9C4C` |
| Type 3 ID $2F | $2F | 1 | Set to eight on Jump and ordinary Fall entry, cleared on Land. | `03:9AB4`, `03:9C44`, `03:9C7F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:98CB` | `82 9A` | `03` | `03:9A82` | `03:984D` | Action $0C at $03:9A82. |
| `03:98CD` | `E4 9A` | `03` | `03:9AE4` | `03:984D` | Action $0E at $03:9AE4. |
| `03:98D5` | `3C 9C` | `03` | `03:9C3C` | `03:984D` | Action $16 at $03:9C3C. |
| `03:98D7` | `69 9C` | `03` | `03:9C69` | `03:984D` | Action $18 at $03:9C69. |
| `03:9A8D` | `42 CB 08` | encoded | `08:CB42` | `03:9A8C` | Obtain one random value. |
| `03:9AAF` | `1E 85 00` | encoded | `00:851E` | `03:9AAE` | Queue command $31. |
| `03:9AB9` | `D1 8B` | `03` | `03:8BD1` | `03:9AB8` | Attempt the existing linked $2C effect with parameter $12. |
| `03:9ABE` | `90 C6 08` | encoded | `08:C690` | `03:9ABD` | Install pose three. |
| `03:9ACE` | `2E 9E` | `03` | `03:9E2E` | `03:9ACD` | Switch to Fall without an arc step. |
| `03:9AD6` | `1B 9D` | `03` | `03:9D1B` | `03:9AD5` | Compare absolute X difference with 53. |
| `03:9ADD` | `2E 9E` | `03` | `03:9E2E` | `03:9ADC` | Switch to AirPunch before movement on the near branch. |
| `03:9AE0` | `19 D9 00` | encoded | `00:D919` | `03:9ADF` | Apply gravity and integrate the arc. |
| `03:9AED` | `90 C6 08` | encoded | `08:C690` | `03:9AEC` | Install pose five. |
| `03:9B01` | `2E 9E` | `03` | `03:9E2E` | `03:9B00` | Select Land through the regular latch-reset path. |
| `03:9B15` | `5C 9D` | `03` | `03:9D5C` | `03:9B14` | Check fist contact at the old position. |
| `03:9B18` | `19 D9 00` | encoded | `00:D919` | `03:9B17` | Apply the arc step. |
| `03:9B1C` | `73 C6 08` | encoded | `08:C673` | `03:9B1B` | Advance the script after contact. |
| `03:9C49` | `90 C6 08` | encoded | `08:C690` | `03:9C48` | Install pose three only on regular entry. |
| `03:9C55` | `2E 9E` | `03` | `03:9E2E` | `03:9C54` | Ground selects Land. |
| `03:9C65` | `19 D9 00` | encoded | `00:D919` | `03:9C64` | Subtract another 64 Q8, then move. |
| `03:9C76` | `B2 DF 08` | encoded | `08:DFB2` | `03:9C75` | Request shake with A=10, X=2, Y=1. |
| `03:9C7C` | `1E 85 00` | encoded | `00:851E` | `03:9C7B` | Queue command $32. |
| `03:9C82` | `FF 8B` | `03` | `03:8BFF` | `03:9C81` | Attempt $10 parameter $13. |
| `03:9C85` | `24 8C` | `03` | `03:8C24` | `03:9C84` | Attempt the two $09 children in order, stopping on failure. |
| `03:9C8A` | `90 C6 08` | encoded | `08:C690` | `03:9C89` | Set pose four. |
| `03:9C94` | `2E 9E` | `03` | `03:9E2E` | `03:9C93` | End marker selects Walk. |
| `03:9C97` | `73 C6 08` | encoded | `08:C673` | `03:9C96` | Tick pose four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:984B

Existing active pilot dispatch anchoring the action words.

```asm
; Source    M   X   Instruction       Interpretation
03:984B   8   8   LDX $02           ; Read the even action offset.
03:984D   8   8   JSR ($98BF,X)     ; Call its bank $03 handler. Body submission follows at $03:9850 even if the handler just selected another action.
```

### 03:9A82

Launch once, including the existing linked-effect call site.

```asm
; Source    M   X   Instruction       Interpretation
03:9A82   8   8   LDX $03
03:9A84   8   8   BNE $03:9AC1      ; Resume directly at the active gate if phase is already nonzero.
03:9A86   8   8   INC $03
03:9A88   8   8   LDA $10
03:9A8A   8   8   BMI $03:9AA0      ; A forced jump bypasses the draw.
03:9A8C   8   8   JSL $08CB42       ; Obtain one random value.
03:9A90   8   8   AND #$01
03:9A92   8   8   BNE $03:9AA0      ; Odd keeps horizontal direction.
03:9A94   8   8   REP #$20
03:9A96  16   8   LDA $1A
03:9A98  16   8   EOR #$FFFF        ; Negate the signed word on even.
03:9A9B  16   8   INC A
03:9A9C  16   8   STA $1A
03:9A9E  16   8   SEP #$20
03:9AA0   8   8   LDA #$80
03:9AA2   8   8   TRB $10           ; Clear the force latch after either path.
03:9AA4   8   8   LDA #$53
03:9AA6   8   8   STA $1C           ; Write the low byte of upward speed $0553.
03:9AA8   8   8   LDA #$05
03:9AAA   8   8   STA $1D
03:9AAC   8   8   LDA #$31
03:9AAE   8   8   JSL $00851E       ; Queue command $31.
03:9AB2   8   8   LDA #$08
03:9AB4   8   8   STA $2F           ; Initialize the airborne field.
03:9AB6   8   8   LDA #$12
03:9AB8   8   8   JSR $8BD1         ; Attempt the existing linked $2C effect with parameter $12.
03:9ABB   8   8   LDA #$03
03:9ABD   8   8   JSL $08C690       ; Install pose three.
```

### 03:9AC1

Descent and ceiling have priority over range.

```asm
; Source    M   X   Instruction       Interpretation
03:9AC1   8   8   LDA $1D
03:9AC3   8   8   BMI $03:9ACB      ; A negative speed is downward.
03:9AC5   8   8   LDA $2B
03:9AC7   8   8   BIT #$08          ; Test ceiling.
03:9AC9   8   8   BEQ $03:9AD0
03:9ACB   8   8   LDA #$16
03:9ACD   8   8   JMP $9E2E         ; Switch to Fall without an arc step.
```

### 03:9AD0

Near test uses a zero B byte.

```asm
; Source    M   X   Instruction       Interpretation
03:9AD0   8   8   LDA #$00
03:9AD2   8   8   XBA               ; Clear B before loading the threshold.
03:9AD3   8   8   LDA #$35
03:9AD5   8   8   JSR $9D1B         ; Compare absolute X difference with 53.
03:9AD8   8   8   BCS $03:9ADF
03:9ADA   8   8   LDA #$0E
03:9ADC   8   8   JMP $9E2E         ; Switch to AirPunch before movement on the near branch.
```

### 03:9ADF

Continue the jump.

```asm
; Source    M   X   Instruction       Interpretation
03:9ADF   8   8   JSL $00D919       ; Apply gravity and integrate the arc.
03:9AE3   8   8   RTS
```

### 03:9AE4

AirPunch entry and terrain precedence.

```asm
; Source    M   X   Instruction       Interpretation
03:9AE4   8   8   LDX $03
03:9AE6   8   8   BNE $03:9AF0
03:9AE8   8   8   INC $03           ; Set the latch retained on completion.
03:9AEA   8   8   LDA #$05
03:9AEC   8   8   JSL $08C690       ; Install pose five.
03:9AF0   8   8   LDA $2B
03:9AF2   8   8   BIT #$08          ; Test ceiling before floor.
03:9AF4   8   8   BEQ $03:9AFA
03:9AF6   8   8   STZ $1C           ; Zero upward speed on a ceiling hit.
03:9AF8   8   8   STZ $1D
03:9AFA   8   8   BIT #$04          ; Test floor in the original contact byte.
03:9AFC   8   8   BEQ $03:9B03
03:9AFE   8   8   LDA #$18
03:9B00   8   8   JMP $9E2E         ; Select Land through the regular latch-reset path.
```

### 03:9B03

Script completion with downward velocity.

```asm
; Source    M   X   Instruction       Interpretation
03:9B03   8   8   LDA $0F
03:9B05   8   8   BPL $03:9B14      ; A nonnegative marker keeps attacking.
03:9B07   8   8   LDA $1D
03:9B09   8   8   BPL $03:9B0F      ; Nonnegative velocity resumes Fall.
03:9B0B   8   8   LDA #$0C
03:9B0D   8   8   BRA $03:9B11      ; Negative velocity resumes Jump by a direct action store.
```

### 03:9B0F

Both completion paths preserve phase.

```asm
; Source    M   X   Instruction       Interpretation
03:9B0F   8   8   LDA #$16          ; Select Fall.
03:9B11   8   8   STA $02           ; Only the action byte changes. The next action sees phase one.
03:9B13   8   8   RTS
```

### 03:9B14

Active attack, then movement, then animation.

```asm
; Source    M   X   Instruction       Interpretation
03:9B14   8   8   JSR $9D5C         ; Check fist contact at the old position.
03:9B17   8   8   JSL $00D919       ; Apply the arc step.
03:9B1B   8   8   JSL $08C673       ; Advance the script after contact.
03:9B1F   8   8   RTS
```

### 03:9C3C

Fall entry and ground exit.

```asm
; Source    M   X   Instruction       Interpretation
03:9C3C   8   8   LDX $03
03:9C3E   8   8   BNE $03:9C4C      ; A retained AirPunch phase skips initialization.
03:9C40   8   8   INC $03
03:9C42   8   8   LDA #$08
03:9C44   8   8   STA $2F           ; Initialize airborne field.
03:9C46   8   8   LDA #$03
03:9C48   8   8   JSL $08C690       ; Install pose three only on regular entry.
03:9C4C   8   8   LDA $2B
03:9C4E   8   8   BIT #$04          ; Check ground before descent.
03:9C50   8   8   BEQ $03:9C57
03:9C52   8   8   LDA #$18
03:9C54   8   8   JMP $9E2E         ; Ground selects Land.
```

### 03:9C57

Bound descent before gravity.

```asm
; Source    M   X   Instruction       Interpretation
03:9C57   8   8   REP #$20
03:9C59  16   8   LDA #$FA80        ; Signed Q8 limit is −1408.
03:9C5C  16   8   CMP $1C
03:9C5E  16   8   BMI $03:9C62      ; Keep a slower descent when the difference is negative.
03:9C60  16   8   STA $1C           ; Clamp before integration.
03:9C62  16   8   SEP #$20
03:9C64   8   8   JSL $00D919       ; Subtract another 64 Q8, then move.
03:9C68   8   8   RTS
```

### 03:9C69

Land entry performs one ordered sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:9C69   8   8   LDX $03
03:9C6B   8   8   BNE $03:9C8D      ; Skip all requests on later visits.
03:9C6D   8   8   INC $03
03:9C6F   8   8   LDX #$02
03:9C71   8   8   LDY #$01
03:9C73   8   8   LDA #$0A
03:9C75   8   8   JSL $08DFB2       ; Request shake with A=10, X=2, Y=1.
03:9C79   8   8   LDA #$32
03:9C7B   8   8   JSL $00851E       ; Queue command $32.
03:9C7F   8   8   STZ $2F           ; Clear airborne field.
03:9C81   8   8   JSR $8BFF         ; Attempt $10 parameter $13.
03:9C84   8   8   JSR $8C24         ; Attempt the two $09 children in order, stopping on failure.
03:9C87   8   8   LDA #$04
03:9C89   8   8   JSL $08C690       ; Set pose four.
```

### 03:9C8D

Land checks completion before advancing.

```asm
; Source    M   X   Instruction       Interpretation
03:9C8D   8   8   LDA $0F
03:9C8F   8   8   BPL $03:9C96      ; Nonnegative flags request another script tick.
03:9C91   8   8   LDA #$0A
03:9C93   8   8   JMP $9E2E         ; End marker selects Walk.
```

### 03:9C96

Sustained Land.

```asm
; Source    M   X   Instruction       Interpretation
03:9C96   8   8   JSL $08C673       ; Tick pose four.
03:9C9A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-pool-fa37-21.md`
- `docs/parity/native-code/x2/x2-shared-038128.md`
- `docs/parity/native-code/x2/x2-shared-038634.md`
- `docs/enemies/native/review/X2-RideroidG.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGAnimation.cs`
- `XSharp.Tests/X2RideroidGReviewTests.cs`
- `docs/parity/native-code/x2/x2-pool-f653-2c.md`
- `docs/parity/native-code/x2/x2-pool-f653-09.md`
- `tools/parity/test_x2_bank03_rideroid.py`

## Open questions

- Begin grounded Walk at (100,100) with player (120,76). The first visit moves +376 Q8 then selects Jump. Visit two requests the linked effect and sets upward speed $0553. The near test selects AirPunch before movement. After visits 3 through 20 without contacts, pose pointer $D282 has marker $80 and velocity $00D3. The marker selects $0116 as the little-endian action and phase pair. The next Fall visit retains $D282 and reduces velocity to $0093.
- Replace the speed at that marker with $FFC0. It selects $010C and the subsequent Jump gate switches to Fall without another random draw or linked effect. Ceiling clears the speed before this decision and ground wins over the marker. Airborne Fall tests $FA81, $FA80 and $FA00 before gravity. The two faster descents both leave $FA40. The native bound uses the sign of the subtraction in the observed velocity range, without signed-overflow correction.
- With zero through three free effect slots the first Land visit creates as many of $10/$13, $09/$00, $09/$00 in that order as capacity allows. Random consumption is one draw per successful $09. There is a separate allocation attempt for the first $09 even if the $10 failed. The next 14 visits omit these requests and select Walk on local visit 15. RideroidGMotion.Advance models the retained latch and ordinary descent cap. Its movement result exposes a cue but no such effect allocation sequence or related random consumption. Screen displacement and rendering remain unmeasured.
