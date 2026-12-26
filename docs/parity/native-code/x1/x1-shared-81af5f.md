# X1 — RT-55J claw return, captured handoff and body pull

X1 USA v1.0, $81:AF5F at headerless file offset $00AF5F. After a normal stop the claw waits thirty visits, then accelerates back to the integer anchor. Wall contact permits a different branch that moves the body and the anchor together while the claw remains fixed. Returning with a captive sends $80 to body +$36 instead of one. The attachment overwrites only integer player coordinates. The pre-existing forward motion, capture admission and chain arithmetic are in x1-service-849b03 and x1-pool-f3cf-0d.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Claw direct page | +$01 | 1 | Claw phase. | `81:AF65`, `81:AF84`, `81:AF89` |
| Claw direct page | +$05 | 2 | Integer claw X. | `81:AFA9`, `81:AFD6`, `81:AFE3`, `81:B058` |
| Claw direct page | +$0C | 2 | Upstream body pointer. | `81:AFBD`, `81:AFF7`, `81:B00A`, `81:B04D`, `81:B071`, `81:B15B` |
| Claw direct page | +$11 | 1 | Inherited body attributes including facing. | `81:AF94`, `81:AFC4`, `81:B00C`, `81:B063` |
| Claw direct page | +$31 | 2 | Movable integer X anchor. | `81:AFA6`, `81:AFE0`, `81:B022`, `81:B044`, `81:B05B` |
| Claw direct page | +$37 | 1 | Claw chain freeze flag. | `81:AF74`, `81:B006` |
| Claw direct page | +$38 | 1 | Phase-specific delay. | `81:AF5F`, `81:AF6C`, `81:AF8D`, `81:AFFE`, `81:B002` |
| Body via claw +$0C | +$05 | 2 | Body integer X. | `81:B02D`, `81:B053`, `81:B170` |
| Body via claw +$0C | +$36 | 1 | Completion status. | `81:AFBD`, `81:AFF7`, `81:B071` |
| Low WRAM | $0B9C | 1 | Clock low bits for displacement and effects. | `81:B014`, `81:B032`, `81:B073` |
| Low WRAM | $0BD8 | 1 | Nonzero suppresses the optional pull. | `81:AF76` |
| Low WRAM | $0BAD | 2 | Player integer X. | `81:AFD8` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `81:AFDD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:AF68` | `EA 8E 84` | encoded | `84:8EEA` | `81:AF67` | Advance even when the last tick was spent. |
| `81:AF7C` | `86 90 84` | encoded | `84:9086` | `81:AF7B` | One random draw otherwise. |
| `81:AF91` | `EA 8E 84` | encoded | `84:8EEA` | `81:AF90` | Advance pose. |
| `81:AF9B` | `74 81 82` | encoded | `82:8174` | `81:AF9A` | Subtract the horizontal acceleration byte before moving. |
| `81:AFA1` | `95 81 82` | encoded | `82:8195` | `81:AFA0` | Add the acceleration byte instead. |
| `81:AFC0` | `A3 83 82` | encoded | `82:83A3` | `81:AFBF` | Release the projectile slot. |
| `81:AFCB` | `74 81 82` | encoded | `82:8174` | `81:AFCA` | Accelerate left and move. |
| `81:AFD1` | `95 81 82` | encoded | `82:8195` | `81:AFD0` | Accelerate right and move. |
| `81:AFFA` | `A3 83 82` | encoded | `82:83A3` | `81:AFF9` | Release projectile while retaining player capture. |
| `81:B06A` | `A3 83 82` | encoded | `82:83A3` | `81:B069` | Release claw. |
| `81:B07B` | `4A B1` | `81` | `81:B14A` | `81:B07A` | The request can follow release. |
| `81:B14B` | `D3 82 82` | encoded | `82:82D3` | `81:B14A` | Return byte A, word indexes. |
| `81:AE7C` | `5F AF` | `81` | `81:AF5F` | `81:AE26` | Stationary wait. |
| `81:AE7E` | `6C AF` | `81` | `81:AF6C` | `81:AE26` | Wall wait. |
| `81:AE80` | `90 AF` | `81` | `81:AF90` | `81:AE26` | Return. |
| `81:AE82` | `C4 AF` | `81` | `81:AFC4` | `81:AE26` | Captured return. |
| `81:AE84` | `FE AF` | `81` | `81:AFFE` | `81:AE26` | Body pull. |
| `81:B025` | `C6 C0` | `86` | `86:C0C6` | `81:B024` | Shared displacement table. |
| `81:B03B` | `C6 C0` | `86` | `86:C0C6` | `81:B03A` | Shared displacement table. |
| `81:B047` | `C6 C0` | `86` | `86:C0C6` | `81:B046` | Shared displacement table. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C0C6` | `0340C6` | `81:B01C` | 4 | 2 | 2 | 8 | Pull displacement magnitudes for clock residues zero through three. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:AE26

D the projectile, DBR $86, binary arithmetic, byte widths. Left and right refer to bit six copied from the body.

```asm
; Source    M   X   Instruction       Interpretation
81:AE26   8   8   JSR ($AE78,X)     ; Even byte offset dispatch. The RTS from each state resumes at the weapon sweep.
```

### 81:AF5F

Phase four after outward horizontal velocity reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
81:AF5F   8   8   DEC $38
81:AF61   8   8   BNE $81:AF67      ; Thirty visits from the value set at $81:AF50.
81:AF63   8   8   LDA #$08
81:AF65   8   8   STA $01           ; Select phase eight at zero without integrating this visit.
81:AF67   8   8   JSL $848EEA       ; Advance even when the last tick was spent.
81:AF6B   8   8   RTS
```

### 81:AF6C

Phase six after a wall strike.

```asm
; Source    M   X   Instruction       Interpretation
81:AF6C   8   8   DEC $38
81:AF6E   8   8   BNE $81:AF8F      ; Wait from the previously selected 60 or 30 ticks.
81:AF70   8   8   STZ $1A
81:AF72   8   8   STZ $1B           ; Clear the full horizontal velocity.
81:AF74   8   8   STZ $37           ; Unfreeze chain progression.
81:AF76   8   8   LDA $0BD8
81:AF79   8   8   BNE $81:AF82      ; Nonzero player status forces a regular return without drawing.
81:AF7B   8   8   JSL $849086       ; One random draw otherwise.
81:AF7F   8   8   LSR A
81:AF80   8   8   BCC $81:AF87      ; An even low byte chooses a body pull.
81:AF82   8   8   LDA #$08
81:AF84   8   8   STA $01           ; Odd chooses the ordinary return.
81:AF86   8   8   RTS
```

### 81:AF87

Start phase twelve.

```asm
; Source    M   X   Instruction       Interpretation
81:AF87   8   8   LDA #$0C
81:AF89   8   8   STA $01           ; The claw stays put while the body approaches.
81:AF8B   8   8   LDA #$14
81:AF8D   8   8   STA $38           ; Wait twenty before the first movement.
81:AF8F   8   8   RTS
```

### 81:AF90

Phase eight, regular return.

```asm
; Source    M   X   Instruction       Interpretation
81:AF90   8   8   JSL $848EEA       ; Advance pose.
81:AF94   8   8   LDA $11
81:AF96   8   8   ASL A
81:AF97   8   8   ASL A
81:AF98   8   8   BCC $81:AFA0      ; Test inherited facing bit six.
81:AF9A   8   8   JSL $828174       ; Subtract the horizontal acceleration byte before moving.
81:AF9E   8   8   BRA $81:AFA4
```

### 81:AFA0

Leftward launch.

```asm
; Source    M   X   Instruction       Interpretation
81:AFA0   8   8   JSL $828195       ; Add the acceleration byte instead.
```

### 81:AFA4

Check horizontal crossing after movement.

```asm
; Source    M   X   Instruction       Interpretation
81:AFA4   8   8   REP #$20
81:AFA6  16   8   LDA $31
81:AFA8  16   8   SEC
81:AFA9  16   8   SBC $05           ; Compare anchor minus current X as an unsigned word.
81:AFAB  16   8   SEP #$20
81:AFAD   8   8   BEQ $81:AFB9      ; SEP preserves word equality. Equal always completes.
81:AFAF   8   8   LDA #$00
81:AFB1   8   8   ROR A
81:AFB2   8   8   LSR A             ; Shift carry to bit six.
81:AFB3   8   8   EOR $11
81:AFB5   8   8   AND #$40
81:AFB7   8   8   BNE $81:AFC3      ; Continue while right-facing and X greater than anchor, or left-facing and X smaller.
81:AFB9   8   8   LDA #$01
81:AFBB   8   8   LDY #$36
81:AFBD   8   8   STA ($0C),Y       ; Notify the parent through the word pointer at +$0C.
81:AFBF   8   8   JSL $8283A3       ; Release the projectile slot.
81:AFC3   8   8   RTS
```

### 81:AFC4

Phase ten. A captured return omits the normal animation advance.

```asm
; Source    M   X   Instruction       Interpretation
81:AFC4   8   8   LDA $11
81:AFC6   8   8   ASL A
81:AFC7   8   8   ASL A
81:AFC8   8   8   BCC $81:AFD0      ; Select acceleration from inherited facing.
81:AFCA   8   8   JSL $828174       ; Accelerate left and move.
81:AFCE   8   8   BRA $81:AFD4
```

### 81:AFD0

Leftward launch.

```asm
; Source    M   X   Instruction       Interpretation
81:AFD0   8   8   JSL $828195       ; Accelerate right and move.
```

### 81:AFD4

Captured return checks crossing after moving the player.

```asm
; Source    M   X   Instruction       Interpretation
81:AFD4   8   8   REP #$20
81:AFD6  16   8   LDA $05
81:AFD8  16   8   STA $0BAD         ; Copy only integer X.
81:AFDB  16   8   LDA $08
81:AFDD  16   8   STA $0BB0         ; Copy only integer Y.
81:AFE0  16   8   LDA $31
81:AFE2  16   8   SEC
81:AFE3  16   8   SBC $05
81:AFE5  16   8   SEP #$20
81:AFE7   8   8   BEQ $81:AFF3      ; Same equality shortcut as the regular return.
81:AFE9   8   8   LDA #$00
81:AFEB   8   8   ROR A
81:AFEC   8   8   LSR A
81:AFED   8   8   EOR $11
81:AFEF   8   8   AND #$40
81:AFF1   8   8   BNE $81:AFFD      ; Same side test.
81:AFF3   8   8   LDA #$80
81:AFF5   8   8   LDY #$36
81:AFF7   8   8   STA ($0C),Y       ; Notify body +$36 with a negative status. The subsequent body pass can change player placement again.
81:AFF9   8   8   JSL $8283A3       ; Release projectile while retaining player capture.
81:AFFD   8   8   RTS
```

### 81:AFFE

Phase twelve. Body pull.

```asm
; Source    M   X   Instruction       Interpretation
81:AFFE   8   8   LDA $38
81:B000   8   8   BEQ $81:B008      ; Skip an already expired delay.
81:B002   8   8   DEC $38
81:B004   8   8   BNE $81:B07D      ; The one-to-zero visit falls through into displacement.
81:B006   8   8   STZ $37           ; Clear the chain freeze.
81:B008   8   8   REP #$10
81:B00A   8  16   LDX $0C
81:B00C   8  16   LDA $11
81:B00E   8  16   AND #$40
81:B010   8  16   REP #$20
81:B012  16  16   BEQ $81:B032      ; Branch on facing. Both A and indexes are now words.
81:B014  16  16   LDA $0B9C
81:B017  16  16   AND #$0003        ; Four slots keyed by the global counter, independent of the local timer.
81:B01A  16  16   ASL A
81:B01B  16  16   TAX
81:B01C  16  16   LDA $C0C6,X       ; Unsigned word sequence 5, 0, 3, 0.
81:B01F  16  16   CLC
81:B020  16  16   ADC $31
81:B022  16  16   STA $31           ; Advance the anchor.
81:B024  16  16   LDA $C0C6,X
81:B027  16  16   LDX $0C
81:B029  16  16   CLC
81:B02A  16  16   ADC $0005,X
81:B02D  16  16   STA $0005,X       ; Advance upstream integer X by the same amount, without collision processing here.
81:B030  16  16   BRA $81:B056
```

### 81:B032

Left-facing branch.

```asm
; Source    M   X   Instruction       Interpretation
81:B032  16  16   LDA $0B9C
81:B035  16  16   AND #$0003
81:B038  16  16   ASL A
81:B039  16  16   TAX
81:B03A  16  16   LDA $C0C6,X       ; Read the same four words.
81:B03D  16  16   EOR #$FFFF
81:B040  16  16   INC A
81:B041  16  16   CLC
81:B042  16  16   ADC $31
81:B044  16  16   STA $31           ; Subtract from the anchor.
81:B046  16  16   LDA $C0C6,X
81:B049  16  16   EOR #$FFFF
81:B04C  16  16   INC A
81:B04D  16  16   LDX $0C
81:B04F  16  16   CLC
81:B050  16  16   ADC $0005,X
81:B053  16  16   STA $0005,X       ; Subtract from the body.
```

### 81:B056

Release test with no equality shortcut.

```asm
; Source    M   X   Instruction       Interpretation
81:B056  16  16   SEP #$10
81:B058  16   8   LDA $05
81:B05A  16   8   SEC
81:B05B  16   8   SBC $31           ; Carry set if projectile X is at least the new anchor.
81:B05D  16   8   SEP #$20
81:B05F   8   8   LDA #$00
81:B061   8   8   ROR A
81:B062   8   8   ROR A             ; Two rotations move carry to bit six.
81:B063   8   8   EOR $11
81:B065   8   8   AND #$40
81:B067   8   8   BEQ $81:B073      ; Right-facing equality continues. Left-facing equality completes.
81:B069   8   8   JSL $8283A3       ; Release claw.
81:B06D   8   8   LDA #$01
81:B06F   8   8   LDY #$36
81:B071   8   8   STA ($0C),Y       ; Notify body even though the claw is now inactive. Its +$0C pointer survives.
81:B073   8   8   LDA $0B9C
81:B076   8   8   AND #$03
81:B078   8   8   BNE $81:B07D      ; Only clock values divisible by four request the effect.
81:B07A   8   8   JSR $B14A         ; The request can follow release.
81:B07D   8   8   RTS
```

### 81:B14A

Small-effect request.

```asm
; Source    M   X   Instruction       Interpretation
81:B14A   8   8   JSL $8282D3       ; Return byte A, word indexes.
```

### 81:B14E

Effect allocation result.

```asm
; Source    M   X   Instruction       Interpretation
81:B14E   8  16   BNE $81:B184      ; Pool full skips all writes.
81:B150   8  16   INC $0000,X
81:B153   8  16   STZ $000B,X       ; Subtype zero.
81:B156   8  16   LDA #$09
81:B158   8  16   STA $000A,X       ; Effect nine.
81:B15B   8  16   LDY $0C           ; Reload the parent through the claw's short pointer.
81:B15D   8  16   LDA $11
81:B15F   8  16   AND #$40
81:B161   8  16   REP #$20
81:B163  16  16   BEQ $81:B16A
81:B165  16  16   LDA #$0010        ; Right-facing displacement +16.
81:B168  16  16   BRA $81:B16D
```

### 81:B16A

Left displacement or common writes.

```asm
; Source    M   X   Instruction       Interpretation
81:B16A  16  16   LDA #$FFF0        ; Left-facing displacement -16.
81:B16D  16  16   STA $0000
81:B170  16  16   LDA $0005,Y
81:B173  16  16   CLC
81:B174  16  16   ADC $0000
81:B177  16  16   STA $0005,X       ; Write integer X relative to body, not claw.
81:B17A  16  16   LDA $0008,Y
81:B17D  16  16   CLC
81:B17E  16  16   ADC #$0020
81:B181  16  16   STA $0008,X       ; Place 32 pixels below the body.
```

### 81:B184

Join after either outcome.

```asm
; Source    M   X   Instruction       Interpretation
81:B184  16  16   SEP #$30          ; Restore both byte widths.
81:B186   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-81c7cd.md`
- `docs/levels/x1-chameleon-arena.md`
- `tools/levels/hooks/chameleon.py`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x1_rt55j.py`

## Open questions

- Regression case. Check the twenty-tick delay, 5+0+3+0 movement sequence, equality with both facings and effect request on release. With a regular zero-fraction left launch from the stage 02 body at X 1744, the claw reaches zero horizontal rate at X 1615 and completes on integer equality at 1708.
- The current direct capsule hook lacks both body motion and capture. For a future XSharp test, compare projectile movement before the actor sweep. The player can be repositioned twice on the captured return, once by the claw and again by the body with the negative completion byte.
- The probe supplies an independent successful contact return where necessary. It does not simulate cartridge feedback, rendering, segment updates or the complete player and event schedules. No X2 or X3 behavior is inferred.
