# X2 — Rabbit Ride Armor dash arbitration, continuation and dash punch

Entry `$03:83C9` at file offset `$0183C9` in the unheadered image. With D=$0CC8, DBR=$06, decimal clear, byte A and indices, $03:80D1 checks the double tap before $03:80D4 checks the dash button. Both consume Z and V from the action classifier. A match during actions 2, 4 or $0A enters dash $0E. Action $1A substate 2 instead raises a request in +$10 bit four without replacing the current action. The first case forces a tap to win on simultaneous input because the next recognizer sees action $0E. In the second case the later button check can set bit three again. Dash attack $12 preserves the current speed and decrements the existing timer even when its movement is cancelled.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rabbit at $0CC8 | $02 | 2 | Even action offset and its substate. The dash punch completion keeps the substate. | `03:88EA`, `03:88D5`, `03:8922`, `03:83C9`, `03:842A`, `03:84BB` |
| Rabbit at $0CC8 | $0B | 3 | Tap latch, remaining opportunities and original direction mask. | `03:88AC`, `03:88B6`, `03:88B8`, `03:88BC`, `03:88BF`, `03:88E3`, `03:88E7` |
| Rabbit at $0CC8 | $0F | 1 | Negative marker ends recovery or the active dash punch. | `03:8451`, `03:84AF` |
| Rabbit at $0CC8 | $10 | 1 | Bits one, three and four control hurt, button mode and boosted charge request. | `03:88A6`, `03:88CE`, `03:88DD`, `03:88E1`, `03:891B`, `03:892A`, `03:892E`, `03:8AD2` |
| Rabbit at $0CC8 | $1A | 2 | Signed movement velocity. | `03:8CE2` |
| Rabbit at $0CC8 | $2B | 1 | Prior ground and side contacts. | `03:8404`, `03:8498`, `03:84A9` |
| Rabbit at $0CC8 | $2C | 1 | Byte timer decremented after ordinary motion but before attack motion. | `03:8421`, `03:8496`, `03:84B5`, `03:8CEE` |
| Rabbit at $0CC8 | $31 | 1 | Reset dust count for each speed load. | `03:8CE6` |
| Rabbit at $0CC8 | $33 | 1 | Facing selects the held or opposed direction mask. | `03:8ADA`, `03:8AE5`, `03:8AF9`, `03:8CDA` |
| Rabbit at $0CC8 | $34 | 2 | Unsigned speed magnitude retained for jumping. | `03:8432`, `03:8436`, `03:8CD8` |
| Rabbit at $0CC8 | $36 | 2 | Held controller word. | `03:846E`, `03:8AE0`, `03:8AEB`, `03:8AEF`, `03:8AFF` |
| Rabbit at $0CC8 | $3A | 2 | Newly pressed controller word. | `03:88B0`, `03:88C1`, `03:890C`, `03:83F0`, `03:845A` |
| Rabbit at $0CC8 | $3E | 1 | Destruction selector. The terminal sign at +$10 alone does not set this gate. | `03:88A2`, `03:8902` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:88C6` | `EA 88` | `03` | `03:88EA` | `03:88C5` | Read the action class through Z and V. |
| `03:88D3` | `38 88` | `03` | `03:8838` | `03:88D2` | Enter action $0E. The successful ordinary path skips the decrement. |
| `03:8913` | `EA 88` | `03` | `03:88EA` | `03:8912` | Recheck the current action, which a tap may just have changed. |
| `03:8920` | `38 88` | `03` | `03:8838` | `03:891F` | Enter action $0E with fresh substate. |
| `03:83D2` | `D3 8C` | `03` | `03:8CD3` | `03:83D1` | Use speed index zero, $0400 and 64. |
| `03:83D7` | `2D 88` | `03` | `03:882D` | `03:83D6` | Request rider pose six. |
| `03:83DA` | `90 C6 08` | encoded | `08:C690` | `03:83D9` | Start script six. |
| `03:83DE` | `66 8C` | `03` | `03:8C66` | `03:83DD` | Request quota-limited dust before testing any interruption. |
| `03:83E1` | `22 88` | `03` | `03:8822` | `03:83E0` | Check the ordinary exit chord. |
| `03:83E8` | `38 88` | `03` | `03:8838` | `03:83E7` | Select exit. |
| `03:83F9` | `38 88` | `03` | `03:8838` | `03:83F8` | Select jump while retaining the speed magnitude. |
| `03:8402` | `38 88` | `03` | `03:8838` | `03:8401` | Select $12, preserving the timer. |
| `03:840D` | `38 88` | `03` | `03:8838` | `03:840C` | Select fall. |
| `03:8414` | `D2 8A` | `03` | `03:8AD2` | `03:8413` | Test held continuation according to bit three. |
| `03:841B` | `38 88` | `03` | `03:8838` | `03:841A` | Enter dash recovery $10. |
| `03:841E` | `E3 D9 00` | encoded | `00:D9E3` | `03:841D` | Apply X velocity before checking expiry. |
| `03:8426` | `73 C6 08` | encoded | `08:C673` | `03:8425` | Advance on ordinary active or hurt visits. |
| `03:843B` | `2D 88` | `03` | `03:882D` | `03:843A` | Select rider pose seven. |
| `03:843E` | `90 C6 08` | encoded | `08:C690` | `03:843D` | Start recovery script seven. |
| `03:8442` | `22 88` | `03` | `03:8822` | `03:8441` | Check the exit chord first. |
| `03:8449` | `38 88` | `03` | `03:8838` | `03:8448` | Select exit. |
| `03:8458` | `38 88` | `03` | `03:8838` | `03:8457` | Select standing. |
| `03:8463` | `38 88` | `03` | `03:8838` | `03:8462` | Select jump. |
| `03:846C` | `38 88` | `03` | `03:8838` | `03:846B` | Select ground punch. |
| `03:8477` | `38 88` | `03` | `03:8838` | `03:8476` | Select walk. |
| `03:847A` | `73 C6 08` | encoded | `08:C673` | `03:8479` | Advance the current pose. |
| `03:84A1` | `38 88` | `03` | `03:8838` | `03:84A0` | Enter fall. |
| `03:84BF` | `D2 8A` | `03` | `03:8AD2` | `03:84BE` | The held-input helper affects travel but does not end this strike. |
| `03:84C4` | `E3 D9 00` | encoded | `00:D9E3` | `03:84C3` | Apply X movement only if still held. |
| `03:84C8` | `73 C6 08` | encoded | `08:C673` | `03:84C7` | Advance the script even on a released button. |
| `03:8CF3` | `49 85 00` | encoded | `00:8549` | `03:8CF2` | Send CPU command $30 for either row. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B2E8` | `0332E8` | `03:8CD5` | 2 | 2 | 2 | 4 | Ordinary dash and charged release speed words, $0400 and $0600. |
| `06:B2EC` | `0332EC` | `03:8CEB` | 2 | 1 | 1 | 2 | Counter seeds 64 and 16. Expiry tests differ by action. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:88A2

First horizontal edge and tap window.

```asm
; Source    M   X   Instruction       Interpretation
03:88A2   8   8   LDA $3E
03:88A4   8   8   BNE $03:88A1      ; A nonzero destruction substate returns immediately through the nearby RTS.
03:88A6   8   8   LDA $10
03:88A8   8   8   BIT #$02
03:88AA   8   8   BNE $03:88A1      ; Hurt also freezes the window.
03:88AC   8   8   LDX $0B
03:88AE   8   8   BNE $03:88BF      ; A live window skips initial capture.
03:88B0   8   8   LDA $3B
03:88B2   8   8   AND #$03          ; Only the two horizontal edge bits matter.
03:88B4   8   8   BEQ $03:88BE
03:88B6   8   8   STA $0D           ; Save the complete nonzero mask, including both directions together.
03:88B8   8   8   INC $0B           ; Mark the window live.
03:88BA   8   8   LDA #$0C
03:88BC   8   8   STA $0C           ; Allow twelve further visits.
03:88BE   8   8   RTS
```

### 03:88BF

Matching tap in ordinary actions.

```asm
; Source    M   X   Instruction       Interpretation
03:88BF   8   8   LDA $0D
03:88C1   8   8   BIT $3B           ; Test intersection with the original mask.
03:88C3   8   8   BEQ $03:88E3
03:88C5   8   8   JSR $88EA         ; Read the action class through Z and V.
03:88C8   8   8   BNE $03:88E3      ; Ineligible actions still age the window.
03:88CA   8   8   BVS $03:88D5      ; Charge action gets a separate substate check.
03:88CC   8   8   LDA #$08
03:88CE   8   8   TRB $10           ; Clear the button-mode bit for a double tap.
03:88D0   8   8   LDA #$0E
03:88D2   8   8   JMP $8838         ; Enter action $0E. The successful ordinary path skips the decrement.
```

### 03:88D5

Matching tap during charge and ordinary expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:88D5   8   8   LDA $03
03:88D7   8   8   CMP #$02
03:88D9   8   8   BNE $03:88E3      ; Only charged substate two can request this dash.
03:88DB   8   8   LDA #$08
03:88DD   8   8   TRB $10           ; Clear button mode before raising bit four.
03:88DF   8   8   LDA #$10
03:88E1   8   8   TSB $10           ; Leave the charge action intact.
03:88E3   8   8   DEC $0C           ; A charged match also consumes one opportunity.
03:88E5   8   8   BNE $03:88E9
03:88E7   8   8   STZ $0B           ; Clear only the active latch at zero.
03:88E9   8   8   RTS
```

### 03:88EA

Eligibility flags for both recognizers.

```asm
; Source    M   X   Instruction       Interpretation
03:88EA   8   8   LDA $02
03:88EC   8   8   CMP #$02
03:88EE   8   8   BEQ $03:88FC      ; Equal to two, four or ten returns Z set and V clear.
03:88F0   8   8   CMP #$04
03:88F2   8   8   BEQ $03:88FC
03:88F4   8   8   CMP #$0A
03:88F6   8   8   BEQ $03:88FC
03:88F8   8   8   CMP #$1A
03:88FA   8   8   BEQ $03:88FF      ; Equal to $1A returns Z and V set.
03:88FC   8   8   REP #$40          ; Clear V without touching the Z result from the last comparison.
03:88FE   8   8   RTS
```

### 03:88FF

Charge classification.

```asm
; Source    M   X   Instruction       Interpretation
03:88FF   8   8   SEP #$40          ; Set V while retaining Z.
03:8901   8   8   RTS
```

### 03:8902

Low-byte dash button after tap processing.

```asm
; Source    M   X   Instruction       Interpretation
03:8902   8   8   LDA $3E
03:8904   8   8   BNE $03:88A1      ; The terminal substate blocks this recognizer.
03:8906   8   8   LDA $10
03:8908   8   8   BIT #$02
03:890A   8   8   BNE $03:88A1      ; Hurt blocks the button too.
03:890C   8   8   LDA $3A
03:890E   8   8   BIT #$80          ; Bit seven of the new low controller byte is the button edge.
03:8910   8   8   BEQ $03:8930
03:8912   8   8   JSR $88EA         ; Recheck the current action, which a tap may just have changed.
03:8915   8   8   BNE $03:8930
03:8917   8   8   BVS $03:8922      ; V set redirects to the charge request.
03:8919   8   8   LDA #$08
03:891B   8   8   TSB $10           ; Select button-mode continuation.
03:891D   8   8   LDA #$0E
03:891F   8   8   JMP $8838         ; Enter action $0E with fresh substate.
```

### 03:8922

Charge request through button.

```asm
; Source    M   X   Instruction       Interpretation
03:8922   8   8   LDA $03
03:8924   8   8   CMP #$02
03:8926   8   8   BNE $03:8930      ; Only substate two permits the request.
03:8928   8   8   LDA #$08
03:892A   8   8   TSB $10           ; Set button mode even after a simultaneous tap.
03:892C   8   8   LDA #$10
03:892E   8   8   TSB $10           ; Raise the request bit.
03:8930   8   8   RTS
```

### 03:83C9

Dash entry and immediate exit.

```asm
; Source    M   X   Instruction       Interpretation
03:83C9   8   8   LDX $03
03:83CB   8   8   BNE $03:83DD      ; A resumed punch skips reloading motion and timer.
03:83CD   8   8   INC $03
03:83CF   8   8   LDY #$00
03:83D1   8   8   JSR $8CD3         ; Use speed index zero, $0400 and 64.
03:83D4   8   8   LDA #$06
03:83D6   8   8   JSR $882D         ; Request rider pose six.
03:83D9   8   8   JSL $08C690       ; Start script six.
03:83DD   8   8   JSR $8C66         ; Request quota-limited dust before testing any interruption.
03:83E0   8   8   JSR $8822         ; Check the ordinary exit chord.
03:83E3   8   8   BEQ $03:83EA
03:83E5   8   8   LDA #$16
03:83E7   8   8   JMP $8838         ; Select exit.
```

### 03:83EA

Dash jump.

```asm
; Source    M   X   Instruction       Interpretation
03:83EA   8   8   LDA $10
03:83EC   8   8   BIT #$02
03:83EE   8   8   BNE $03:8425      ; Hurt allows script advance but skips movement and decrement.
03:83F0   8   8   LDA $3B
03:83F2   8   8   BIT #$80
03:83F4   8   8   BEQ $03:83FB      ; New B precedes a simultaneous attack.
03:83F6   8   8   LDA #$08
03:83F8   8   8   JMP $8838         ; Select jump while retaining the speed magnitude.
```

### 03:83FB

Dash attack.

```asm
; Source    M   X   Instruction       Interpretation
03:83FB   8   8   BIT #$40
03:83FD   8   8   BEQ $03:8404      ; Check a new attack before terrain support.
03:83FF   8   8   LDA #$12
03:8401   8   8   JMP $8838         ; Select $12, preserving the timer.
```

### 03:8404

Dash support.

```asm
; Source    M   X   Instruction       Interpretation
03:8404   8   8   LDA $2B
03:8406   8   8   BIT #$04
03:8408   8   8   BNE $03:840F      ; Prior support allows the wall test.
03:840A   8   8   LDA #$18
03:840C   8   8   JMP $8838         ; Select fall.
```

### 03:840F

Wall or release.

```asm
; Source    M   X   Instruction       Interpretation
03:840F   8   8   BIT #$03
03:8411   8   8   BNE $03:8418      ; Either low contact bit selects immediate recovery.
03:8413   8   8   JSR $8AD2         ; Test held continuation according to bit three.
03:8416   8   8   BNE $03:841D      ; Only a nonzero result permits displacement.
03:8418   8   8   LDA #$10
03:841A   8   8   JMP $8838         ; Enter dash recovery $10.
```

### 03:841D

Ordinary displacement and timer.

```asm
; Source    M   X   Instruction       Interpretation
03:841D   8   8   JSL $00D9E3       ; Apply X velocity before checking expiry.
03:8421   8   8   DEC $2C           ; Decrement even at zero.
03:8423   8   8   BMI $03:8418      ; Negative enters recovery, skipping the script update.
03:8425   8   8   JSL $08C673       ; Advance on ordinary active or hurt visits.
03:8429   8   8   RTS
```

### 03:842A

Recovery initialization and exit.

```asm
; Source    M   X   Instruction       Interpretation
03:842A   8   8   LDX $03
03:842C   8   8   BNE $03:8441      ; Resume testing after setup.
03:842E   8   8   INC $03
03:8430   8   8   LDA #$78
03:8432   8   8   STA $34           ; Reset magnitude to $0178.
03:8434   8   8   LDA #$01
03:8436   8   8   STA $35
03:8438   8   8   LDA #$07
03:843A   8   8   JSR $882D         ; Select rider pose seven.
03:843D   8   8   JSL $08C690       ; Start recovery script seven.
03:8441   8   8   JSR $8822         ; Check the exit chord first.
03:8444   8   8   BEQ $03:844B
03:8446   8   8   LDA #$16
03:8448   8   8   JMP $8838         ; Select exit.
```

### 03:844B

Recovery marker.

```asm
; Source    M   X   Instruction       Interpretation
03:844B   8   8   LDA $10
03:844D   8   8   BIT #$02
03:844F   8   8   BNE $03:8479      ; Hurt bypasses script completion and input.
03:8451   8   8   LDA $0F
03:8453   8   8   BPL $03:845A      ; A negative marker ends recovery before input.
03:8455   8   8   LDA #$02
03:8457   8   8   JMP $8838         ; Select standing.
```

### 03:845A

Recovery jump.

```asm
; Source    M   X   Instruction       Interpretation
03:845A   8   8   LDA $3B
03:845C   8   8   BIT #$80
03:845E   8   8   BEQ $03:8465      ; New B wins over attack.
03:8460   8   8   LDA #$08
03:8462   8   8   JMP $8838         ; Select jump.
```

### 03:8465

Recovery strike.

```asm
; Source    M   X   Instruction       Interpretation
03:8465   8   8   BIT #$40
03:8467   8   8   BEQ $03:846E      ; Check attack before horizontal directions.
03:8469   8   8   LDA #$06
03:846B   8   8   JMP $8838         ; Select ground punch.
```

### 03:846E

Recovery walk.

```asm
; Source    M   X   Instruction       Interpretation
03:846E   8   8   LDA $37
03:8470   8   8   BIT #$03
03:8472   8   8   BEQ $03:8479      ; Either held direction ends recovery.
03:8474   8   8   LDA #$04
03:8476   8   8   JMP $8838         ; Select walk.
```

### 03:8479

Recovery script.

```asm
; Source    M   X   Instruction       Interpretation
03:8479   8   8   JSL $08C673       ; Advance the current pose.
03:847D   8   8   RTS
```

### 03:8496

Dash strike after the existing $19 constructor.

```asm
; Source    M   X   Instruction       Interpretation
03:8496   8   8   DEC $2C           ; Decrement before checking support, hurt or cancellation.
03:8498   8   8   LDA $2B
03:849A   8   8   BIT #$04
03:849C   8   8   BNE $03:84A3      ; Support allows the strike.
03:849E   8   8   LDA #$18
03:84A0   8   8   JMP $8838         ; Enter fall.
```

### 03:84A3

Dash strike completion.

```asm
; Source    M   X   Instruction       Interpretation
03:84A3   8   8   LDA $10
03:84A5   8   8   BIT #$02
03:84A7   8   8   BNE $03:84C7      ; Hurt skips all tests below, with the timer already spent.
03:84A9   8   8   LDA $2B
03:84AB   8   8   BIT #$03
03:84AD   8   8   BNE $03:84B3      ; Either side contact ends the attack.
03:84AF   8   8   LDA $0F
03:84B1   8   8   BPL $03:84BE      ; A negative marker also ends it.
03:84B3   8   8   LDX #$0E
03:84B5   8   8   LDA $2C
03:84B7   8   8   BPL $03:84BB      ; A nonnegative post-decrement timer permits resumed dash.
03:84B9   8   8   LDX #$10          ; A negative timer instead selects recovery.
03:84BB   8   8   STX $02           ; Change only the action, retaining the existing substate.
03:84BD   8   8   RTS
```

### 03:84BE

Dash strike travel.

```asm
; Source    M   X   Instruction       Interpretation
03:84BE   8   8   JSR $8AD2         ; The held-input helper affects travel but does not end this strike.
03:84C1   8   8   BEQ $03:84C7
03:84C3   8   8   JSL $00D9E3       ; Apply X movement only if still held.
03:84C7   8   8   JSL $08C673       ; Advance the script even on a released button.
03:84CB   8   8   RTS
```

### 03:8AD2

Tap continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:8AD2   8   8   LDA $10
03:8AD4   8   8   BIT #$08
03:8AD6   8   8   BNE $03:8AE3      ; Button mode uses the later path.
03:8AD8   8   8   LDA #$01
03:8ADA   8   8   BIT $33
03:8ADC   8   8   BVS $03:8AE0      ; Facing $40 tests held Right, facing zero tests held Left.
03:8ADE   8   8   LDA #$02
03:8AE0   8   8   BIT $37           ; Z clear signals permission to move. Carry stays intact.
03:8AE2   8   8   RTS
```

### 03:8AE3

Button continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:8AE3   8   8   LDA #$02
03:8AE5   8   8   BIT $33
03:8AE7   8   8   BVS $03:8AEB      ; Facing $40 rejects Left, facing zero rejects Right.
03:8AE9   8   8   LDA #$01
03:8AEB   8   8   BIT $37
03:8AED   8   8   BNE $03:8AF4      ; Any opposed input rejects movement even with both directions down.
03:8AEF   8   8   LDA $36
03:8AF1   8   8   BIT #$80          ; Otherwise Z reflects the held button.
03:8AF3   8   8   RTS
```

### 03:8AF4

Opposed input.

```asm
; Source    M   X   Instruction       Interpretation
03:8AF4   8   8   LDA #$00          ; Force Z set.
03:8AF6   8   8   RTS
```

### 03:8AF7

Separate opposite-direction predicate for the charged release.

```asm
; Source    M   X   Instruction       Interpretation
03:8AF7   8   8   LDA #$02
03:8AF9   8   8   BIT $33
03:8AFB   8   8   BVS $03:8AFF      ; Facing $40 tests Left, facing zero tests Right.
03:8AFD   8   8   LDA #$01
03:8AFF   8   8   BIT $37           ; Nonzero means opposed, independent of the held dash button.
03:8B01   8   8   RTS
```

### 03:8CD3

Shared motion setup for ordinary and charged travel.

```asm
; Source    M   X   Instruction       Interpretation
03:8CD3   8   8   REP #$20
03:8CD5  16   8   LDA $B2E8,Y       ; Y is zero for ordinary dash, two for a charged release.
03:8CD8  16   8   STA $34           ; Preserve unsigned magnitude in the source.
03:8CDA  16   8   BIT $32           ; Word BIT exposes the facing bit through V.
03:8CDC  16   8   BVS $03:8CE2
03:8CDE  16   8   EOR #$FFFF        ; Negate the speed when facing left.
03:8CE1  16   8   INC A
03:8CE2  16   8   STA $1A           ; Commit the signed velocity.
03:8CE4  16   8   SEP #$20
03:8CE6   8   8   STZ $31           ; Reset the dust quota.
03:8CE8   8   8   TYA
03:8CE9   8   8   LSR A             ; Divide the original byte index by two for the timer table.
03:8CEA   8   8   TAY
03:8CEB   8   8   LDA $B2EC,Y       ; Load 64 or 16 as a byte.
03:8CEE   8   8   STA $2C
03:8CF0   8   8   LDA #$30
03:8CF2   8   8   JSL $008549       ; Send CPU command $30 for either row.
03:8CF6   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `docs/parity/native-code/x2/x2-pool-f653-09.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp/Engine/Entities/IPlayerVehicle.cs`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `docs/parity/native-code/x1/x1-shared-83875b.md`
- `docs/parity/native-code/x1/x1-shared-838969.md`
- `tools/parity/test_x1_bank03.py`
- `tools/parity/test_x2_bank03_rabbit_attacks.py`

## Open questions

- At stage 6 X=1057 the dash button displaces the source by four on the very first input visit. The ordinary timer expires by sign after 65 accepted movements, at X=1317. Adding an attack edge on local visit two enters $12 with no movement on that visit. On 21 it returns to $0E with substate one and timer 43. Recovery starts on 65 at X=1313. In isolated callbacks a dash-punch timer of one decrements to zero and can still restore dash. Only zero to $FF forces recovery on that path.
- X1 $83:83BB has the same 65-step motion in the controlled comparison. Its $83:875B and $83:879E reject terminal bit seven. X2 checks +$3E and hurt instead. Even after a lethal two-point hit, once hurt clears at the end of visit nine, a new dash edge on ten can move from X=1050 to 1054 with zero HP. This remains subject to the later forced ejection. The X1 comparison isolates the dust call and does not compare terrain or effects.
- The generic ArmorOnly branch of RideroidG has no player-facing dash callbacks. Reusing X1 RideArmorControl unchanged would suppress the lethal interval via its Overheating gate. The tests control button edges and frame phase, with no physical input polling or rendering.
