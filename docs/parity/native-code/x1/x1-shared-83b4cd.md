# X1 — Armored Armadillo, roll impact, decision order and rebound axes

X1 USA v1.0, $83:B4CD at headerless file offset $01B4CD. A rolling wall hit draws for rock effects before deciding whether to open. A floor hit during ricochet decides first. Both open branches omit the shake request. On continued ricochet only one component reverses, with vertical contact taking priority. The opening move at $83:B5BE can reverse X and still select a landing on the same visit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = regular actor, $0E68 in the probe | +$02 | 1 | Combat action. | `83:B2E8` |
| D = regular actor, $0E68 in the probe | +$03 | 1 | Movement offset. | `83:B3E4`, `83:B465`, `83:B47C`, `83:B4FB` |
| D = regular actor, $0E68 in the probe | +$05 | 2 | Integer X. | `83:B535`, `83:B567`, `83:B58B` |
| D = regular actor, $0E68 in the probe | +$08 | 2 | Integer Y. | `83:B530`, `83:B562`, `83:B590` |
| D = regular actor, $0E68 in the probe | +$11 | 1 | Facing bit six. | `83:B47E`, `83:B500`, `83:B509` |
| D = regular actor, $0E68 in the probe | +$1A | 2 | Signed rightward rate. +$1B is its high byte. | `83:B48C`, `83:B4D3`, `83:B4D7`, `83:B4ED`, `83:B4F5`, `83:B502`, `83:B598`, `83:B59E`, `83:B5C6`, `83:B5CC` |
| D = regular actor, $0E68 in the probe | +$1C | 2 | Signed upward rate. | `83:B459`, `83:B45F`, `83:B48E`, `83:B4EB`, `83:B56F`, `83:B575` |
| D = regular actor, $0E68 in the probe | +$2B | 1 | Bits 0 and 1 for walls, 2 for floor, 3 for ceiling. | `83:B451`, `83:B474`, `83:B49F`, `83:B517`, `83:B54E`, `83:B5BE` |
| Low WRAM | $0000 | 2 | Rock center X. | `83:B537`, `83:B569`, `83:B58D` |
| Low WRAM | $0002 | 2 | Rock center Y. | `83:B532`, `83:B564`, `83:B592` |
| DBR $86 | $EE49 | 2 | Diagonal magnitude 361. | `83:B4E4`, `83:B4E8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B3DA` | `E4 B3` | `83` | `83:B3E4` | `83:B2EA` | Combat action 0. |
| `83:B442` | `9B AC 84` | encoded | `84:AC9B` | `83:B441` | Face the player. |
| `83:B446` | `E8 81 82` | encoded | `82:81E8` | `83:B445` | Subtract gravity before moving. |
| `83:B44A` | `EA 8E 84` | encoded | `84:8EEA` | `83:B449` | Advance ball pose. |
| `83:B44E` | `BE 91 84` | encoded | `84:91BE` | `83:B44D` | Refresh terrain contacts. |
| `83:B469` | `9B AC 84` | encoded | `84:AC9B` | `83:B468` | Face again. |
| `83:B46D` | `EA 8E 84` | encoded | `84:8EEA` | `83:B46C` | Advance pose. |
| `83:B471` | `E8 81 82` | encoded | `82:81E8` | `83:B470` | Apply gravity and move. |
| `83:B494` | `3E 82 82` | encoded | `82:823E` | `83:B493` | Horizontal motion only. |
| `83:B498` | `BE 91 84` | encoded | `84:91BE` | `83:B497` | Refresh terrain. |
| `83:B49C` | `EA 8E 84` | encoded | `84:8EEA` | `83:B49B` | Advance ball pose. |
| `83:B4A8` | `A2 88 80` | encoded | `80:88A2` | `83:B4A7` | Queue lateral impact command $48 before the burst at X plus or minus 16. |
| `83:B4C5` | `38 BB` | `83` | `83:BB38` | `83:B4C4` | Use the center prepared at $83:B4AB. Each admitted fragment consumes two additional draws. |
| `83:B4CA` | `86 90 84` | encoded | `84:9086` | `83:B4C9` | Only now draw for opening. |
| `83:B4DA` | `FE B9` | `83` | `83:B9FE` | `83:B4D9` | Initialize opening without a shake request. |
| `83:B4DF` | `11 A3 84` | encoded | `84:A311` | `83:B4DE` | Request eight horizontal shake ticks. |
| `83:B50C` | `0A 82 82` | encoded | `82:820A` | `83:B50B` | Move by both stored rates. |
| `83:B510` | `EA 8E 84` | encoded | `84:8EEA` | `83:B50F` | Advance pose. |
| `83:B514` | `BE 91 84` | encoded | `84:91BE` | `83:B513` | Read terrain. |
| `83:B521` | `86 90 84` | encoded | `84:9086` | `83:B520` | Draw before any burst. |
| `83:B53B` | `38 BB` | `83` | `83:BB38` | `83:B53A` | Request the floor burst after choosing to open. |
| `83:B542` | `A2 88 80` | encoded | `80:88A2` | `83:B541` | Queue lateral impact command $48. |
| `83:B546` | `FE B9` | `83` | `83:B9FE` | `83:B545` | Open with the current X sign and no shake. |
| `83:B54B` | `A2 88 80` | encoded | `80:88A2` | `83:B54A` | Queue lateral impact command $48. |
| `83:B56D` | `38 BB` | `83` | `83:BB38` | `83:B56C` | Issue the vertical burst. |
| `83:B57C` | `33 A3 84` | encoded | `84:A333` | `83:B57B` | Request eight vertical shake ticks. |
| `83:B596` | `38 BB` | `83` | `83:BB38` | `83:B595` | Issue the wall burst. |
| `83:B5A5` | `11 A3 84` | encoded | `84:A311` | `83:B5A4` | Request eight horizontal shake ticks. |
| `83:B5BB` | `BE 91 84` | encoded | `84:91BE` | `83:B5BA` | Refresh terrain on the body. |
| `83:B3E9` | `F9 B3` | `83` | `83:B3F9` | `83:B3E6` | Offset $00. Jump. |
| `83:B3EB` | `16 B4` | `83` | `83:B416` | `83:B3E6` | Offset $02. Curl. |
| `83:B3ED` | `41 B4` | `83` | `83:B441` | `83:B3E6` | Offset $04. Ball drop. |
| `83:B3EF` | `68 B4` | `83` | `83:B468` | `83:B3E6` | Offset $06. Rebound. |
| `83:B3F1` | `93 B4` | `83` | `83:B493` | `83:B3E6` | Offset $08. Roll. |
| `83:B3F3` | `FE B4` | `83` | `83:B4FE` | `83:B3E6` | Offset $0A. Ricochet. |
| `83:B3F5` | `A9 B5` | `83` | `83:B5A9` | `83:B3E6` | Offset $0C. Open. |
| `83:B3F7` | `E2 B5` | `83` | `83:B5E2` | `83:B3E6` | Offset $0E. Land. |
| `83:B4E5` | `49 EE` | `86` | `86:EE49` | `83:B4E4` | Diagonal vector component. |
| `83:B4E9` | `49 EE` | `86` | `86:EE49` | `83:B4E8` | Diagonal vector component. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B2E8

Enemy $14 active dispatch in x1-armored-armadillo. D at the boss, DBR $86, binary mode and M8/X8. The selected action returns to the weapon response pass.

```asm
; Source    M   X   Instruction       Interpretation
83:B2E8   8   8   LDX $02           ; Even byte offset.
83:B2EA   8   8   JSR ($B3DA,X)     ; Action 0.
```

### 83:B3E4

The movement offsets here extend the launch and opening scripts in the two prior reports.

```asm
; Source    M   X   Instruction       Interpretation
83:B3E4   8   8   LDX $03           ; Read even movement offset.
83:B3E6   8   8   JMP ($B3E9,X)     ; Tail-dispatch in bank $83.
```

### 83:B441

Ball drop after the curl marker.

```asm
; Source    M   X   Instruction       Interpretation
83:B441   8   8   JSL $84AC9B       ; Face the player.
83:B445   8   8   JSL $8281E8       ; Subtract gravity before moving.
83:B449   8   8   JSL $848EEA       ; Advance ball pose.
83:B44D   8   8   JSL $8491BE       ; Refresh terrain contacts.
83:B451   8   8   LDA $2B
83:B453   8   8   AND #$04
83:B455   8   8   BEQ $83:B467      ; Only floor contact bounces.
83:B457   8   8   REP #$20
83:B459  16   8   LDA $1C
83:B45B  16   8   EOR #$FFFF        ; Negate the signed upward rate.
83:B45E  16   8   INC A
83:B45F  16   8   STA $1C
83:B461  16   8   SEP #$20
83:B463   8   8   LDA #$06
83:B465   8   8   STA $03           ; Next visit runs the rebound.
83:B467   8   8   RTS
```

### 83:B468

Ball rebound. No terrain call occurs in this handler.

```asm
; Source    M   X   Instruction       Interpretation
83:B468   8   8   JSL $84AC9B       ; Face again.
83:B46C   8   8   JSL $848EEA       ; Advance pose.
83:B470   8   8   JSL $8281E8       ; Apply gravity and move.
83:B474   8   8   LDA $2B           ; Read the previous floor result.
83:B476   8   8   AND #$04
83:B478   8   8   BEQ $83:B492
83:B47A   8   8   LDA #$08
83:B47C   8   8   STA $03           ; This retained bit selects rolling.
83:B47E   8   8   LDA $11
83:B480   8   8   ASL A
83:B481   8   8   ASL A             ; Bit six becomes carry.
83:B482   8   8   REP #$20
83:B484  16   8   LDA #$0600
83:B487  16   8   BCS $83:B48C      ; Right gives +1536, left gives -1536.
83:B489  16   8   LDA #$FA00
83:B48C  16   8   STA $1A
83:B48E  16   8   STZ $1C           ; Stop vertical motion.
83:B490  16   8   SEP #$20
83:B492   8   8   RTS
```

### 83:B493

Rolling movement before the rock request in x1-pool-f3cf-22.

```asm
; Source    M   X   Instruction       Interpretation
83:B493   8   8   JSL $82823E       ; Horizontal motion only.
83:B497   8   8   JSL $8491BE       ; Refresh terrain.
83:B49B   8   8   JSL $848EEA       ; Advance ball pose.
83:B49F   8   8   LDA $2B
83:B4A1   8   8   AND #$03          ; Mask both wall bits.
83:B4A3   8   8   BEQ $83:B4FD      ; No wall returns.
83:B4A5   8   8   LDA #$48
83:B4A7   8   8   JSL $8088A2       ; Queue lateral impact command $48 before the burst at X plus or minus 16.
```

### 83:B4C4

Rolling decision follows the burst. M16/X8 at the shared rock call.

```asm
; Source    M   X   Instruction       Interpretation
83:B4C4  16   8   JSR $BB38         ; Use the center prepared at $83:B4AB. Each admitted fragment consumes two additional draws.
83:B4C7  16   8   SEP #$20
83:B4C9   8   8   JSL $849086       ; Only now draw for opening.
83:B4CD   8   8   AND #$0F          ; Keep the low nibble.
83:B4CF   8   8   CMP #$06
83:B4D1   8   8   BCS $83:B4DC      ; Six and above continue into ricochet.
83:B4D3   8   8   LDA $1B
83:B4D5   8   8   EOR #$80          ; Flip the X rate sign bit so the opening rate points away from the wall.
83:B4D7   8   8   STA $1B
83:B4D9   8   8   JMP $B9FE         ; Initialize opening without a shake request.
```

### 83:B4DC

Enter ricochet.

```asm
; Source    M   X   Instruction       Interpretation
83:B4DC   8   8   LDA #$08
83:B4DE   8   8   JSL $84A311       ; Request eight horizontal shake ticks.
83:B4E2   8   8   REP #$20
83:B4E4  16   8   LDA $EE49         ; Word $0169 at $86:EE49.
83:B4E7  16   8   ASL A             ; Shift clears carry for this value.
83:B4E8  16   8   ADC $EE49         ; Multiply by three, yielding 1083.
83:B4EB  16   8   STA $1C           ; Launch upward.
83:B4ED  16   8   LDX $1B           ; Use the old high-byte sign for the horizontal component.
83:B4EF  16   8   BMI $83:B4F5
83:B4F1  16   8   EOR #$FFFF        ; Rightward motion becomes leftward.
83:B4F4  16   8   INC A
83:B4F5  16   8   STA $1A
83:B4F7  16   8   SEP #$20
83:B4F9   8   8   LDA #$0A
83:B4FB   8   8   STA $03           ; Select offset ten.
83:B4FD   8   8   RTS
```

### 83:B4FE

Ricochet without gravity.

```asm
; Source    M   X   Instruction       Interpretation
83:B4FE   8   8   LDA #$40
83:B500   8   8   TRB $11           ; Clear direction.
83:B502   8   8   LDA $1B
83:B504   8   8   AND #$80
83:B506   8   8   LSR A
83:B507   8   8   EOR #$40          ; Convert the X sign to the opposite direction bit.
83:B509   8   8   TSB $11
83:B50B   8   8   JSL $82820A       ; Move by both stored rates.
83:B50F   8   8   JSL $848EEA       ; Advance pose.
83:B513   8   8   JSL $8491BE       ; Read terrain.
83:B517   8   8   LDA $2B
83:B519   8   8   BNE $83:B51C      ; Any contact enters collision handling.
83:B51B   8   8   RTS
```

### 83:B51C

Floor can open immediately.

```asm
; Source    M   X   Instruction       Interpretation
83:B51C   8   8   BIT #$04
83:B51E   8   8   BEQ $83:B548      ; Only floor makes a decision draw.
83:B520   8   8   JSL $849086       ; Draw before any burst.
83:B524   8   8   AND #$0F
83:B526   8   8   CMP #$06
83:B528   8   8   BCS $83:B548      ; A draw of six or greater keeps the ball closed.
83:B52A   8   8   REP #$20
83:B52C  16   8   LDA #$0010
83:B52F  16   8   CLC
83:B530  16   8   ADC $08           ; Offset Y by +16.
83:B532  16   8   STA $0002
83:B535  16   8   LDA $05
83:B537  16   8   STA $0000
83:B53A  16   8   JSR $BB38         ; Request the floor burst after choosing to open.
83:B53D  16   8   SEP #$20
83:B53F   8   8   LDA #$48
83:B541   8   8   JSL $8088A2       ; Queue lateral impact command $48.
83:B545   8   8   JMP $B9FE         ; Open with the current X sign and no shake.
```

### 83:B548

Closed collision, vertical priority.

```asm
; Source    M   X   Instruction       Interpretation
83:B548   8   8   LDA #$48
83:B54A   8   8   JSL $8088A2       ; Queue lateral impact command $48.
83:B54E   8   8   LDA $2B
83:B550   8   8   BIT #$0C          ; Either vertical bit selects this path.
83:B552   8   8   REP #$20          ; REP preserves Z.
83:B554  16   8   BEQ $83:B581      ; No vertical contact selects the horizontal branch.
83:B556  16   8   LSR A
83:B557  16   8   LSR A
83:B558  16   8   LSR A             ; Floor bit into carry.
83:B559  16   8   LDA #$0010
83:B55C  16   8   BCS $83:B561      ; Floor adds 16. Ceiling alone subtracts 16.
83:B55E  16   8   LDA #$FFF0
83:B561  16   8   CLC
83:B562  16   8   ADC $08
83:B564  16   8   STA $0002
83:B567  16   8   LDA $05
83:B569  16   8   STA $0000
83:B56C  16   8   JSR $BB38         ; Issue the vertical burst.
83:B56F  16   8   LDA $1C
83:B571  16   8   EOR #$FFFF        ; Reverse Y only.
83:B574  16   8   INC A
83:B575  16   8   STA $1C
83:B577  16   8   SEP #$20
83:B579   8   8   LDA #$08
83:B57B   8   8   JSL $84A333       ; Request eight vertical shake ticks.
83:B57F   8   8   BRA $83:B5A8      ; Return.
```

### 83:B581

Horizontal collision, M16/X8 at entry.

```asm
; Source    M   X   Instruction       Interpretation
83:B581  16   8   LSR A             ; Low contact bit into carry.
83:B582  16   8   LDA #$0010
83:B585  16   8   BCS $83:B58A      ; Bit zero chooses +16. Otherwise use -16.
83:B587  16   8   LDA #$FFF0
83:B58A  16   8   CLC
83:B58B  16   8   ADC $05
83:B58D  16   8   STA $0000
83:B590  16   8   LDA $08
83:B592  16   8   STA $0002
83:B595  16   8   JSR $BB38         ; Issue the wall burst.
83:B598  16   8   LDA $1A
83:B59A  16   8   EOR #$FFFF        ; Reverse X only.
83:B59D  16   8   INC A
83:B59E  16   8   STA $1A
83:B5A0  16   8   SEP #$20
83:B5A2   8   8   LDA #$08
83:B5A4   8   8   JSL $84A311       ; Request eight horizontal shake ticks.
83:B5A8   8   8   RTS
```

### 83:B5BA

Open-body motion in x1-service-83b9c8 restores descriptor $C94F before this call.

```asm
; Source    M   X   Instruction       Interpretation
83:B5BA   8   8   JSL $8491BE       ; Refresh terrain on the body.
83:B5BE   8   8   LDA $2B
83:B5C0   8   8   AND #$03
83:B5C2   8   8   BEQ $83:B5D0      ; Both paths continue to the floor test at $83:B5D0.
83:B5C4   8   8   REP #$20
83:B5C6  16   8   LDA $1A
83:B5C8  16   8   EOR #$FFFF        ; Wall contact negates the horizontal rate.
83:B5CB  16   8   INC A
83:B5CC  16   8   STA $1A
83:B5CE  16   8   SEP #$20          ; Restore byte A before testing the floor.
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-service-83b9c8.md`
- `docs/parity/native-code/x1/x1-shared-83b3c7.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-22.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `tools/parity/test_x1_armadillo.py`

## Open questions

- Regression case. With the player 56 pixels left of spawn, stage 03 bounces at visit 329. Visit 330 moves upward 1402 subpixels before consuming the old floor bit and selecting -1536 horizontal speed. At visit 360, seeding $0BA6 with $0123 and no free effects yields two draws and a decision of 15. Four free effects yield ten draws and a decision of four. Only the first case requests a horizontal shake.
- Seed nine at the wall yields ceiling, right wall and floor at visits 391, 406 and 422. In an isolated floor retest with five free effect slots, $0123 produces first nibble six and final nibble four. The first governs the bounce. Seed $0100 instead opens with horizontal rate -256. Forcing -256 toward the first wall just after opening exercises the separate wall correction at $83:B5BE.
- ArmoredArmadilloControl.Roll preserves the draw order. On a rolling wall hit it calls IArmadilloFrame.Impact before Uncurl. Armadillo.Impact checks for the Open state only after emitting fragments, while the controller is still in Roll on that path. This can start a horizontal shake even on the opening result. Floor opening calls Impact after the transition. Verify the host camera effect independently of the state and attempted movement.
- The static terrain and retained effect allocations permit deterministic branch tests. Exact live pool pressure, shake presentation and simultaneous wall and floor contact require separate scene traces.
