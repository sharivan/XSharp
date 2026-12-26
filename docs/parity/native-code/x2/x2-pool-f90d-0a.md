# X2 — Spin Wheel $0A saves its movement state across impacts and links to a dust slot

X2 USA 637079014421563283cded6aeaa0604597b2e33c. Weapon $0A in the nine-slot $10D8 pool is the ordinary Spin Wheel. The normal dispatcher snapshots integer coordinates. The active handler restores a second pair of state bytes around each movement step and clears the working substate before returning. Primary states four and six share one handler, preserving the saved pair while subtracting eight per update. A ten-count interval costs $50 if uninterrupted. Entering state eight with a nonnegative high byte re-enters this same handler. A negative value selects teardown.  The secondary countdown debits only twenty-nine times and transfers the remainder to vertical velocity on the thirtieth visit. Starting from $0400, these paths give $03B0 after a full impact or $0318 after the secondary countdown alone. Landing places dust at Y+8. Subsequent copies use Y+10.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon | +$00 | 1 | Activity byte checked by both scans. | `80:D0A8`, `80:D0CA` |
| Weapon | +$01 | 1 | Primary phase. Four and six alias one handler. | `07:848D`, `07:84AA`, `07:8530`, `07:880B`, `07:8820` |
| Weapon | +$02 | 1 | Movement offset while active. Working index for impact or teardown on other paths. | `07:850F`, `07:8514`, `07:851C`, `07:87D7`, `07:8827` |
| Weapon | +$03 | 1 | Working movement substep. | `07:850B`, `07:8518`, `07:853F`, `07:855A`, `07:862C`, `07:872D` |
| Weapon | +$05 | 2 | Integer X. | `01:8955`, `80:D0F2`, `07:85E0`, `07:88D8` |
| Weapon | +$08 | 2 | Integer Y. | `01:895E`, `80:D0F6`, `07:85E5`, `07:88DD` |
| Weapon | +$0A | 1 | ID in the weapon pool. | `80:D100` |
| Weapon | +$0F | 1 | Sequence marker. Sign bit advances the opening and terminal waits. | `07:854E`, `07:8851` |
| Weapon | +$11 | 1 | Facing is bit six. The placement helper reads the bit through a word at +$10. | `07:84BF`, `07:84C9`, `01:8949`, `07:8704`, `07:870C` |
| Weapon | +$12 | 1 | Queue selector set to two. | `07:84B6` |
| Weapon | +$16 | 1 | Sequence directory index $46. | `07:84F0` |
| Weapon | +$18 | 1 | Byte initialized to two and passed to the child. | `07:84B2`, `07:85D9` |
| Weapon | +$1A | 2 | Signed horizontal speed added to fractional X. | `07:8892`, `07:889C`, `00:D9B4` |
| Weapon | +$1C | 2 | Signed vertical speed subtracted from fractional Y. | `07:8692`, `07:8764`, `00:D99C`, `00:D9CA`, `07:8949` |
| Weapon | +$1E | 1 | Downward acceleration zero-extended before use. | `07:8588`, `00:D991`, `00:D993` |
| Weapon | +$1F | 1 | Direction mask zero or $FF. | `07:84C7`, `07:84CF`, `07:8700`, `07:8889`, `07:88E8` |
| Weapon | +$20 | 2 | Probe descriptor word $B754. | `07:84DF` |
| Weapon | +$22 | 2 | Saved integer X on the ordinary path. | `80:D0F4` |
| Weapon | +$24 | 2 | Saved integer Y used when support is lost. | `80:D0F8`, `07:8689` |
| Weapon | +$2B | 1 | Side flags $03 and support bit $04. | `07:8678`, `07:867A`, `07:867E`, `07:86BE`, `07:86C0`, `07:86C4` |
| Weapon | +$2E | 1 | Sample byte compared to $33 during landing. | `07:86F0`, `07:86F2` |
| Weapon | +$2F | 1 | Zero for extended rolling probe, one for falling. | `07:859E`, `07:8672`, `07:86B8` |
| Weapon | +$30 | 1 | Contact inhibition byte. | `07:84D3`, `07:8549`, `07:87EC`, `07:8818`, `07:8844` |
| Weapon | +$31 | 2 | Postprocessing descriptor word $9F2E. | `07:84DA` |
| Weapon | +$37 | 2 | Magnitude word reused for vertical speed during secondary motion. | `07:84E4`, `07:86CD`, `07:8758`, `07:8788`, `07:8800`, `07:88BB` |
| Weapon | +$38 | 1 | Magnitude high byte doubles as the speed band and termination sign. | `07:8505`, `07:851E`, `07:8823`, `07:88C2` |
| Weapon | +$39 | 1 | Previous high byte for band-change detection. | `07:8507`, `07:8520`, `07:87D5`, `07:87DE` |
| Weapon | +$3A | 1 | Persisted movement table offset. | `07:84EA`, `07:850D`, `07:8516` |
| Weapon | +$3B | 1 | Persisted movement step. | `07:84EC`, `07:8509`, `07:851A` |
| Weapon | +$3C | 1 | Launch pose byte reused as a ten-decrement impact timer. | `08:B78A`, `01:892B`, `07:87F4`, `07:8814`, `07:881C` |
| Weapon | +$3D | 1 | Landing and secondary countdown. | `07:8605`, `07:8620`, `07:8742`, `07:874F` |
| Weapon | +$3E | 2 | Optional dust address. Cleared on init and set only on allocation success. | `07:84E6`, `07:85C7`, `07:8834`, `07:88D6`, `07:8902`, `07:8912`, `07:8920` |
| Dust | +$01 | 1 | Zero initializes once. | `07:85F0`, `01:8589`, `01:858D` |
| Dust | +$02 | 1 | Creation value $0C. | `07:85F5` |
| Dust | +$03 | 1 | Nonzero enables submission. The clock still advances while zero. | `07:85F8`, `07:8908`, `07:8916`, `07:8932`, `01:85AD` |
| Dust | +$05 | 2 | X follows parent. | `07:85E2`, `07:88DA` |
| Dust | +$08 | 2 | Y starts eight below the parent and follows ten below. | `07:85EB`, `07:88E3` |
| Dust | +$0A | 1 | Effect ID seven. | `07:85CE`, `80:D153` |
| Dust | +$0B | 1 | Nonzero triggers selector change and clears. | `07:85D1`, `07:892D`, `01:859B`, `01:85A5` |
| Dust | +$11 | 1 | Copied flags with facing bit synchronized. | `07:85D6`, `07:88F8` |
| WRAM | $0A0D | 1 | Shared weapon count guarded before decrement. | `07:8873`, `07:8879` |
| WRAM | $1FAD | 1 | Value $0E chooses special landing and rolling paths. | `07:85AA`, `07:864F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F921` | `8B F9` | `80` | `80:F98B` | `80:D104` | Weapon $0A directory slot. |
| `80:F98C` | `8D 84 07` | encoded | `07:848D` | `80:F98B` | Call the ordinary Spin Wheel. |
| `07:849E` | `A8 84` | `07` | `07:84A8` | `07:848F` | Initialize. |
| `07:84A0` | `FF 84` | `07` | `07:84FF` | `07:848F` | Move. |
| `07:84A2` | `D3 87` | `07` | `07:87D3` | `07:848F` | Impact. |
| `07:84A4` | `D3 87` | `07` | `07:87D3` | `07:848F` | Impact alias. |
| `07:84A6` | `23 88` | `07` | `07:8823` | `07:848F` | Check terminal eligibility. |
| `07:8537` | `3F 85` | `07` | `07:853F` | `07:8511` | Opening. |
| `07:8539` | `5A 85` | `07` | `07:855A` | `07:8511` | Landing. |
| `07:853B` | `2C 86` | `07` | `07:862C` | `07:8511` | Rolling. |
| `07:853D` | `2D 87` | `07` | `07:872D` | `07:8511` | Secondary motion. |
| `07:855F` | `65 85` | `07` | `07:8565` | `07:855C` | Initial probe. |
| `07:8561` | `99 85` | `07` | `07:8599` | `07:855C` | Move until contact. |
| `07:8563` | `10 86` | `07` | `07:8610` | `07:855C` | Delay. |
| `07:8634` | `3C 86` | `07` | `07:863C` | `07:862E` | Start. |
| `07:8636` | `63 86` | `07` | `07:8663` | `07:862E` | Ground. |
| `07:8638` | `AA 86` | `07` | `07:86AA` | `07:862E` | Air. |
| `07:863A` | `25 87` | `07` | `07:8725` | `07:862E` | Special stage. |
| `07:8735` | `3D 87` | `07` | `07:873D` | `07:872F` | Start interval. |
| `07:8737` | `49 87` | `07` | `07:8749` | `07:872F` | Countdown. |
| `07:8739` | `7B 87` | `07` | `07:877B` | `07:872F` | Hop. |
| `07:873B` | `B6 87` | `07` | `07:87B6` | `07:872F` | Fall. |
| `07:87E6` | `EA 87` | `07` | `07:87EA` | `07:87D9` | Prepare. |
| `07:87E8` | `FB 87` | `07` | `07:87FB` | `07:87D9` | Subtract eight. |
| `07:882C` | `32 88` | `07` | `07:8832` | `07:8829` | Release dust. |
| `07:882E` | `51 88` | `07` | `07:8851` | `07:8829` | Wait. |
| `07:8830` | `73 88` | `07` | `07:8873` | `07:8829` | Retire. |
| `07:84C2` | `2B 89 01` | encoded | `01:892B` | `07:84C1` | Pose offsets. |
| `07:8500` | `13 D8 00` | encoded | `00:D813` | `07:84FF` | Lifetime. |
| `07:85C2` | `B1 DA 00` | encoded | `00:DAB1` | `07:85C1` | Small effect allocation. |
| `07:8883` | `67 DB 00` | encoded | `00:DB67` | `07:8882` | Release. |
| `07:8938` | `8D D9 00` | encoded | `00:D98D` | `07:8937` | Integrate with acceleration. |
| `07:8729` | `AF D9 00` | encoded | `00:D9AF` | `07:8728` | Integrate. |
| `07:88A4` | `1C D7 08` | encoded | `08:D71C` | `07:88A3` | Slope class. |
| `07:8493` | `73 C6 08` | encoded | `08:C673` | `07:8492` | Sequence clock. |
| `07:8497` | `B8 C9 08` | encoded | `08:C9B8` | `07:8496` | Postprocessing. |
| `07:849B` | `59 D8 00` | encoded | `00:D859` | `07:849A` | Position queue. |
| `07:861E` | `D3 88` | `07` | `07:88D3` | `07:861D` | Delay sync. |
| `07:8632` | `D3 88` | `07` | `07:88D3` | `07:8631` | Rolling sync. |
| `07:8733` | `D3 88` | `07` | `07:88D3` | `07:8732` | Secondary sync. |
| `07:8525` | `C0 88` | `07` | `07:88C0` | `07:8524` | Band changed. |
| `07:87E3` | `C0 88` | `07` | `07:88C0` | `07:87E2` | Impact band changed. |
| `07:866A` | `A1 88` | `07` | `07:88A1` | `07:8669` | Slope adjustment. |
| `07:866D` | `87 88` | `07` | `07:8887` | `07:866C` | Sign. |
| `07:864D` | `FD 88` | `07` | `07:88FD` | `07:864C` | Enable effect. |
| `07:8769` | `0D 89` | `07` | `07:890D` | `07:8768` | Disable effect. |
| `07:88CE` | `1B 89` | `07` | `07:891B` | `07:88CD` | Effect band. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Snapshot. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Skip snapshot. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Weapon pass. |
| `80:CEC8` | `07 D1` | `80` | `80:D107` | `80:CEC7` | Effect pass. |
| `80:F9F8` | `23 FA` | `80` | `80:FA23` | `80:D157` | Small effect $07 slot. |
| `80:FA24` | `89 85 01` | encoded | `01:8589` | `80:FA23` | Linked dust controller. |
| `01:85B3` | `59 D8 00` | encoded | `00:D859` | `01:85B2` | Dust submission. |
| `01:85AA` | `73 C6 08` | encoded | `08:C673` | `01:85A9` | Advance dust sequence. |
| `01:85A2` | `90 C6 08` | encoded | `08:C690` | `01:85A1` | Change dust sequence. |
| `80:D114` | `4D D1` | `80` | `80:D14D` | `80:D113` | Effect dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8
80:D0A5  16   8   TCD               ; Set the direct page to the slot base.
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Call the position snapshot path on nonzero status.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318        ; Nine $40-byte slots end before $1318.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Alternate weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Only negative status reaches the handler.
80:D0D0   8   8   JSR $D0FA         ; Skip the normal snapshot.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Restricted resubmission and scan continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; A nonnegative +$0E skips resubmission.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Honor a change of scan mode.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Save the previous integer coordinates and dispatch by local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; The rolling controller later uses this Y word.
80:D0FA  16   8   SEP #$20          ; The restricted pass enters here. A is already a byte on that path.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Table byte displacement $14 is twice weapon ID $0A.
```

### 80:F98B

Weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F98B   8   8   JSL $07848D       ; The long return lands on the short return here.
80:F98F   8   8   RTS
```

### 07:848D

Run the primary phase and common postprocessing.

```asm
; Source    M   X   Instruction       Interpretation
07:848D   8   8   LDX $01
07:848F   8   8   JSR ($849E,X)     ; Use the phase byte directly, with no further doubling.
07:8492   8   8   JSL $08C673       ; Even a phase change falls through to the sequence clock.
07:8496   8   8   JSL $08C9B8
07:849A   8   8   JML $00D859       ; Finish through the position submission service.
```

### 07:84A8

Seed the wheel, choose facing and resolve the initial position.

```asm
; Source    M   X   Instruction       Interpretation
07:84A8   8   8   LDA #$02
07:84AA   8   8   STA $01           ; Begin active updates next visit.
07:84AC   8   8   LDA #$FF
07:84AE   8   8   STA $10
07:84B0   8   8   LDA #$02
07:84B2   8   8   STA $18
07:84B4   8   8   LDA #$02
07:84B6   8   8   STA $12
07:84B8   8   8   LDA $09E9
07:84BB   8   8   AND #$70
07:84BD   8   8   ORA #$06
07:84BF   8   8   STA $11           ; Keep player bits four through six, then set bits one and two.
07:84C1   8   8   JSL $01892B       ; Use the launch offset indexed by +$3C before this byte becomes a countdown.
07:84C5   8   8   LDA #$FF
07:84C7   8   8   STA $1F
07:84C9   8   8   LDA $11
07:84CB   8   8   BIT #$40
07:84CD   8   8   BEQ $07:84D1
07:84CF   8   8   STZ $1F           ; Facing bit six set means use the positive speed sign.
07:84D1   8   8   LDA #$01
07:84D3   8   8   STA $30
07:84D5   8   8   REP #$20
07:84D7  16   8   LDA #$9F2E
07:84DA  16   8   STA $31
07:84DC  16   8   LDA #$B754
07:84DF  16   8   STA $20
07:84E1  16   8   LDA #$0400
07:84E4  16   8   STA $37           ; Initial magnitude is $0400.
07:84E6  16   8   STZ $3E           ; No child link is installed initially.
07:84E8  16   8   SEP #$20
07:84EA   8   8   STZ $3A
07:84EC   8   8   STZ $3B
07:84EE   8   8   LDA #$46
07:84F0   8   8   STA $16
07:84F2   8   8   LDA #$00
07:84F4   8   8   JSL $08C690       ; Choose sequence zero for directory index $46.
07:84F8   8   8   LDA $17
07:84FA   8   8   ORA #$80
07:84FC   8   8   STA $17
07:84FE   8   8   RTS
```

### 07:84FF

Resume the saved movement machine, save its new state and detect speed band changes.

```asm
; Source    M   X   Instruction       Interpretation
07:84FF   8   8   JSL $00D813
07:8503   8   8   BCS $07:8528      ; Outside the wider lifetime window, force the terminal path.
07:8505   8   8   LDA $38
07:8507   8   8   STA $39
07:8509   8   8   LDA $3B
07:850B   8   8   STA $03
07:850D   8   8   LDX $3A
07:850F   8   8   STX $02
07:8511   8   8   JSR ($8537,X)     ; Use +$3A as the movement table offset and +$3B as its step.
07:8514   8   8   LDA $02
07:8516   8   8   STA $3A
07:8518   8   8   LDA $03
07:851A   8   8   STA $3B
07:851C   8   8   STZ $02           ; The working +$02 is cleared independently of the saved movement state.
07:851E   8   8   LDA $38
07:8520   8   8   CMP $39
07:8522   8   8   BEQ $07:8527
07:8524   8   8   JSR $88C0         ; Only a changed high byte requests reselection.
07:8527   8   8   RTS
```

### 07:8528

Force the terminal state outside the window.

```asm
; Source    M   X   Instruction       Interpretation
07:8528   8   8   LDA #$FF
07:852A   8   8   STA $37           ; Set both magnitude bytes to $FF.
07:852C   8   8   STA $38
07:852E   8   8   LDA #$08
07:8530   8   8   STA $01           ; Select phase eight with a cleared working step.
07:8532   8   8   STZ $02
07:8534   8   8   STZ $03
07:8536   8   8   RTS
```

### 07:853F

Start the opening step.

```asm
; Source    M   X   Instruction       Interpretation
07:853F   8   8   LDX $03
07:8541   8   8   BNE $07:854E
07:8543   8   8   LDA #$4D
07:8545   8   8   JSL $00851E       ; Send the one-time driver command.
07:8549   8   8   STZ $30
07:854B   8   8   INC $03           ; Use a nonzero flag, not a word-table index.
07:854D   8   8   RTS
```

### 07:854E

Wait for the sequence marker.

```asm
; Source    M   X   Instruction       Interpretation
07:854E   8   8   LDA $0F
07:8550   8   8   BMI $07:8553      ; Advance when +$0F is negative.
07:8552   8   8   RTS
```

### 07:8553

Move to the first downward step.

```asm
; Source    M   X   Instruction       Interpretation
07:8553   8   8   LDA #$02
07:8555   8   8   STA $02           ; Movement offset two starts at step zero.
07:8557   8   8   STZ $03
07:8559   8   8   RTS
```

### 07:855A

Choose the landing substep.

```asm
; Source    M   X   Instruction       Interpretation
07:855A   8   8   LDX $03
07:855C   8   8   JMP ($855F,X)     ; The table covers the initial material test, motion and delay.
```

### 07:8565

Test the material at zero probe displacement.

```asm
; Source    M   X   Instruction       Interpretation
07:8565   8   8   SEP #$20
07:8567   8   8   STZ $29
07:8569   8   8   STZ $2A
07:856B   8   8   JSL $08CB5C
07:856F   8   8   CMP #$33
07:8571   8   8   BCC $07:857E      ; Only a value below $33 continues.
07:8573   8   8   LDA #$FF
07:8575   8   8   STA $38           ; Mark the magnitude negative and select phase eight otherwise.
07:8577   8   8   LDA #$08
07:8579   8   8   STA $01
07:857B   8   8   STZ $02
07:857D   8   8   RTS
```

### 07:857E

Begin downward motion.

```asm
; Source    M   X   Instruction       Interpretation
07:857E   8   8   REP #$20
07:8580  16   8   STZ $1A
07:8582  16   8   STZ $1C           ; Clear both velocity words.
07:8584  16   8   SEP #$20
07:8586   8   8   LDA #$40
07:8588   8   8   STA $1E           ; Set the downward acceleration magnitude to $40.
07:858A   8   8   LDA #$0A
07:858C   8   8   STA $3D
07:858E   8   8   LDA #$01
07:8590   8   8   JSL $08C690
07:8594   8   8   LDA #$02
07:8596   8   8   STA $03           ; The next movement update runs step two.
07:8598   8   8   RTS
```

### 07:8599

Move and test for landing or the $0E stage shortcut.

```asm
; Source    M   X   Instruction       Interpretation
07:8599   8   8   JSR $8937
07:859C   8   8   LDA #$01
07:859E   8   8   STA $2F           ; Use the short ground probe.
07:85A0   8   8   JSL $08CD5E
07:85A4   8   8   LDA $2B
07:85A6   8   8   BIT #$04
07:85A8   8   8   BNE $07:85BD      ; Contact bit two enters the landing branch.
07:85AA   8   8   LDA $1FAD
07:85AD   8   8   CMP #$0E
07:85AF   8   8   BNE $07:85BC      ; The fallback Y threshold applies only on stage $0E.
07:85B1   8   8   REP #$20
07:85B3  16   8   LDA $08
07:85B5  16   8   CMP #$00A8
07:85B8  16   8   SEP #$20
07:85BA   8   8   BCS $07:85BD      ; A Y word of $00A8 is sufficient.
07:85BC   8   8   RTS
```

### 07:85BD

Optionally allocate the linked effect and always start the delay.

```asm
; Source    M   X   Instruction       Interpretation
07:85BD   8   8   SEP #$20
07:85BF   8   8   REP #$10
07:85C1   8  16   JSL $00DAB1
07:85C5   8  16   BNE $07:85FB      ; On failure bypass child initialization, but still select step four.
07:85C7   8  16   STX $3E           ; Keep the new child slot address as a word.
07:85C9   8  16   INC $0000,X
07:85CC   8  16   LDA #$07
07:85CE   8  16   STA $000A,X       ; The child has its own ID $07 in another pool.
07:85D1   8  16   STZ $000B,X
07:85D4   8  16   LDA $11
07:85D6   8  16   STA $0011,X
07:85D9   8  16   LDA $18
07:85DB   8  16   STA $0018,X
07:85DE   8  16   REP #$20
07:85E0  16  16   LDA $05
07:85E2  16  16   STA $0005,X
07:85E5  16  16   LDA $08
07:85E7  16  16   CLC
07:85E8  16  16   ADC #$0008        ; Initial placement uses wheel Y plus eight.
07:85EB  16  16   STA $0008,X
07:85EE  16  16   SEP #$20
07:85F0   8  16   STZ $0001,X
07:85F3   8  16   LDA #$0C
07:85F5   8  16   STA $0002,X       ; Set both child step bytes to $0C.
07:85F8   8  16   STA $0003,X
07:85FB   8  16   SEP #$10
07:85FD   8   8   LDA #$50
07:85FF   8   8   JSL $00851E
07:8603   8   8   LDA #$1E
07:8605   8   8   STA $3D           ; Start a thirty-call delay even on allocation failure.
07:8607   8   8   STZ $1C
07:8609   8   8   STZ $1D
07:860B   8   8   LDA #$04
07:860D   8   8   STA $03
07:860F   8   8   RTS
```

### 07:8610

Keep the child positioned while the landing delay runs.

```asm
; Source    M   X   Instruction       Interpretation
07:8610   8   8   LDA $09CC
07:8613   8   8   AND #$0F
07:8615   8   8   BNE $07:861D      ; The driver call follows the low nibble of a global byte, independently of the countdown.
07:8617   8   8   LDA #$50
07:8619   8   8   JSL $00851E
07:861D   8   8   JSR $88D3         ; This update does not guard against a zero link.
07:8620   8   8   DEC $3D           ; Transition on the thirtieth decrement.
07:8622   8   8   BEQ $07:8625
07:8624   8   8   RTS
```

### 07:8625

Enter rolling movement.

```asm
; Source    M   X   Instruction       Interpretation
07:8625   8   8   LDA #$04
07:8627   8   8   STA $02           ; Start the rolling table at offset zero.
07:8629   8   8   STZ $03
07:862B   8   8   RTS
```

### 07:862C

Choose a rolling substep and then update the child.

```asm
; Source    M   X   Instruction       Interpretation
07:862C   8   8   LDX $03
07:862E   8   8   JSR ($8634,X)     ; Four local slots indexed without doubling.
07:8631   8   8   JMP $88D3         ; Unconditional tail transfer to the position copier.
```

### 07:863C

Initialize rolling and choose a stage-specific path.

```asm
; Source    M   X   Instruction       Interpretation
07:863C   8   8   REP #$20
07:863E  16   8   STZ $1A
07:8640  16   8   SEP #$20
07:8642   8   8   LDA #$4E
07:8644   8   8   JSL $00851E
07:8648   8   8   LDA #$40
07:864A   8   8   STA $1E
07:864C   8   8   JSR $88FD         ; Enable the linked effect if present.
07:864F   8   8   LDA $1FAD
07:8652   8   8   CMP #$0E
07:8654   8   8   BEQ $07:865A      ; Stage $0E selects the fourth table entry.
07:8656   8   8   LDA #$02
07:8658   8   8   BRA $07:8660
```

### 07:865A

Special stage rolling entry.

```asm
; Source    M   X   Instruction       Interpretation
07:865A   8   8   STZ $1C
07:865C   8   8   STZ $1D
07:865E   8   8   LDA #$06          ; Step six omits gravity and surface adjustment.
07:8660   8   8   STA $03
07:8662   8   8   RTS
```

### 07:8663

Adjust speed and test support.

```asm
; Source    M   X   Instruction       Interpretation
07:8663   8   8   STZ $30
07:8665   8   8   LDA $38
07:8667   8   8   BMI $07:86A3      ; A negative magnitude advances to movement six.
07:8669   8   8   JSR $88A1
07:866C   8   8   JSR $8887
07:866F   8   8   JSR $8937
07:8672   8   8   STZ $2F           ; Use the extended support probe.
07:8674   8   8   JSL $08CD5E
07:8678   8   8   LDA $2B
07:867A   8   8   BIT #$03
07:867C   8   8   BNE $07:86A3      ; Either side bit takes priority over support.
07:867E   8   8   BIT #$04
07:8680   8   8   BEQ $07:8687
07:8682   8   8   STZ $1C           ; Supported rolling clears both vertical speed bytes.
07:8684   8   8   STZ $1D
07:8686   8   8   RTS
```

### 07:8687

Derive a launch velocity from the previous Y word when support ends.

```asm
; Source    M   X   Instruction       Interpretation
07:8687   8   8   REP #$20
07:8689  16   8   LDA $24
07:868B  16   8   SEC
07:868C  16   8   SBC $08           ; Subtract the current Y from saved integer Y.
07:868E  16   8   XBA
07:868F  16   8   AND #$FF00        ; Only the wrapped low byte survives as the high speed byte.
07:8692  16   8   STA $1C
07:8694  16   8   SEP #$20
07:8696   8   8   LDA #$50
07:8698   8   8   JSL $00851E
07:869C   8   8   LDA #$04
07:869E   8   8   STA $03           ; Select rolling step four and suppress the child.
07:86A0   8   8   JMP $890D
```

### 07:86A3

Switch to the secondary motion table.

```asm
; Source    M   X   Instruction       Interpretation
07:86A3   8   8   LDA #$06
07:86A5   8   8   STA $02           ; Offset six uses a separate movement machine.
07:86A7   8   8   STZ $03
07:86A9   8   8   RTS
```

### 07:86AA

Resolve rolling step four in the air.

```asm
; Source    M   X   Instruction       Interpretation
07:86AA   8   8   STZ $30
07:86AC   8   8   LDA $38
07:86AE   8   8   BMI $07:871B
07:86B0   8   8   JSR $8887
07:86B3   8   8   JSR $8937
07:86B6   8   8   LDA #$01
07:86B8   8   8   STA $2F
07:86BA   8   8   JSL $08CD5E
07:86BE   8   8   LDA $2B
07:86C0   8   8   BIT #$04
07:86C2   8   8   BNE $07:86D7      ; Ground contact takes priority here.
07:86C4   8   8   BIT #$03
07:86C6   8   8   BNE $07:86FC      ; Side contact without ground reverses direction.
07:86C8   8   8   REP #$20
07:86CA  16   8   LDA $37
07:86CC  16   8   SEC
07:86CD  16   8   SBC #$0004        ; Open air costs four magnitude units per call.
07:86D0  16   8   STA $37
07:86D2  16   8   SEP #$20
07:86D4   8   8   JMP $890D
```

### 07:86D7

Resolve landing with or without a side hit.

```asm
; Source    M   X   Instruction       Interpretation
07:86D7   8   8   BIT #$03
07:86D9   8   8   BNE $07:871B      ; A simultaneous side hit advances to movement six.
07:86DB   8   8   JSR $891B
07:86DE   8   8   REP #$20
07:86E0  16   8   LDA $1C
07:86E2  16   8   EOR #$FFFF
07:86E5  16   8   INC A
07:86E6  16   8   LSR A             ; Negate the vertical speed and apply a logical right shift.
07:86E7  16   8   STA $1C
07:86E9  16   8   CMP #$0600
07:86EC  16   8   SEP #$20
07:86EE   8   8   BCC $07:86F7      ; A result below $0600 returns to rolling. At or above that value the second threshold is tested.
07:86F0   8   8   LDA $2E
07:86F2   8   8   CMP #$33
07:86F4   8   8   BCC $07:86F7
07:86F6   8   8   RTS
```

### 07:86F7

Resume supported rolling.

```asm
; Source    M   X   Instruction       Interpretation
07:86F7   8   8   LDA #$02
07:86F9   8   8   STA $03           ; Set step two.
07:86FB   8   8   RTS
```

### 07:86FC

Reverse the horizontal sign on an airborne side hit.

```asm
; Source    M   X   Instruction       Interpretation
07:86FC   8   8   LDA $1F
07:86FE   8   8   EOR #$FF
07:8700   8   8   STA $1F           ; Complement the direction byte.
07:8702   8   8   LDA #$40
07:8704   8   8   TRB $11
07:8706   8   8   LDA $1F
07:8708   8   8   BNE $07:870E
07:870A   8   8   LDA #$40
07:870C   8   8   TSB $11           ; Set the facing bit only for zero.
07:870E   8   8   REP #$20
07:8710  16   8   LDA $37
07:8712  16   8   SEC
07:8713  16   8   SBC #$0010        ; Subtract sixteen from magnitude.
07:8716  16   8   STA $37
07:8718  16   8   SEP #$20
07:871A   8   8   RTS
```

### 07:871B

Enable the child before switching movement tables.

```asm
; Source    M   X   Instruction       Interpretation
07:871B   8   8   JSR $88FD
07:871E   8   8   LDA #$06
07:8720   8   8   STA $02           ; Reset the secondary table offset for movement six.
07:8722   8   8   STZ $03
07:8724   8   8   RTS
```

### 07:8725

Stage-specific horizontal travel.

```asm
; Source    M   X   Instruction       Interpretation
07:8725   8   8   JSR $8887
07:8728   8   8   JSL $00D9AF       ; Use position integration without subtracting acceleration.
07:872C   8   8   RTS
```

### 07:872D

Choose the secondary motion step.

```asm
; Source    M   X   Instruction       Interpretation
07:872D   8   8   LDX $03
07:872F   8   8   JSR ($8735,X)
07:8732   8   8   JMP $88D3         ; This path also resynchronizes the linked child unconditionally.
```

### 07:873D

Seed the secondary countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:873D   8   8   JSR $88FD
07:8740   8   8   LDA #$1E
07:8742   8   8   STA $3D           ; Set thirty and move to step two.
07:8744   8   8   LDA #$02
07:8746   8   8   STA $03
07:8748   8   8   RTS
```

### 07:8749

Count down and subtract eight only on nonterminal visits.

```asm
; Source    M   X   Instruction       Interpretation
07:8749   8   8   STZ $30
07:874B   8   8   LDA $38
07:874D   8   8   BMI $07:8770      ; Negative magnitude takes precedence over decrement.
07:874F   8   8   DEC $3D
07:8751   8   8   BEQ $07:8760      ; For an uninterrupted delay, twenty-nine subtractions cost $E8.
07:8753   8   8   REP #$20
07:8755  16   8   LDA $37
07:8757  16   8   SEC
07:8758  16   8   SBC #$0008        ; Subtract eight from the entire word.
07:875B  16   8   STA $37
07:875D  16   8   SEP #$20
07:875F   8   8   RTS
```

### 07:8760

Apply the remaining magnitude to vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
07:8760   8   8   REP #$20
07:8762  16   8   LDA $37
07:8764  16   8   STA $1C           ; Copy the word before suppressing the effect and entering step four.
07:8766  16   8   SEP #$20
07:8768   8   8   JSR $890D
07:876B   8   8   LDA #$04
07:876D   8   8   STA $03
07:876F   8   8   RTS
```

### 07:8770

Force primary phase eight.

```asm
; Source    M   X   Instruction       Interpretation
07:8770   8   8   SEP #$20
07:8772   8   8   LDA #$08
07:8774   8   8   STA $01           ; Leave the secondary countdown early.
07:8776   8   8   STZ $02
07:8778   8   8   STZ $03
07:877A   8   8   RTS
```

### 07:877B

Feed vertical speed back into the magnitude.

```asm
; Source    M   X   Instruction       Interpretation
07:877B   8   8   STZ $30
07:877D   8   8   LDA $38
07:877F   8   8   BMI $07:87A2
07:8781   8   8   JSR $8937
07:8784   8   8   REP #$20
07:8786  16   8   LDA $1C
07:8788  16   8   STA $37           ; Store the post-integration velocity in the magnitude word.
07:878A  16   8   SEP #$20
07:878C   8   8   LDA #$01
07:878E   8   8   STA $2F
07:8790   8   8   JSL $08CD5E
07:8794   8   8   LDA $2B
07:8796   8   8   BIT #$03
07:8798   8   8   BEQ $07:879B      ; Maintain this step while side contacts persist.
07:879A   8   8   RTS
```

### 07:879B

Return to rolling setup.

```asm
; Source    M   X   Instruction       Interpretation
07:879B   8   8   LDA #$04
07:879D   8   8   STA $02           ; Reset movement to four and step to zero.
07:879F   8   8   STZ $03
07:87A1   8   8   RTS
```

### 07:87A2

Stop horizontal motion and suppress the child.

```asm
; Source    M   X   Instruction       Interpretation
07:87A2   8   8   STZ $1A
07:87A4   8   8   STZ $1B
07:87A6   8   8   LDA #$06
07:87A8   8   8   STA $03           ; Negative magnitude selects step six.
07:87AA   8   8   JMP $890D
```

### 07:87B6

Fall until ground contact.

```asm
; Source    M   X   Instruction       Interpretation
07:87B6   8   8   STZ $30
07:87B8   8   8   JSR $8937
07:87BB   8   8   LDA #$01
07:87BD   8   8   STA $2F
07:87BF   8   8   JSL $08CD5E
07:87C3   8   8   LDA $2B
07:87C5   8   8   BIT #$04
07:87C7   8   8   BNE $07:87CA      ; Only ground bit two advances.
07:87C9   8   8   RTS
```

### 07:87CA

Enter phase eight after the fall.

```asm
; Source    M   X   Instruction       Interpretation
07:87CA   8   8   LDA #$08
07:87CC   8   8   STA $01           ; Clear both working step bytes.
07:87CE   8   8   STZ $02
07:87D0   8   8   STZ $03
07:87D2   8   8   RTS
```

### 07:87D3

Shared impact handler for phases four and six.

```asm
; Source    M   X   Instruction       Interpretation
07:87D3   8   8   LDA $38
07:87D5   8   8   STA $39
07:87D7   8   8   LDX $02
07:87D9   8   8   JSR ($87E6,X)     ; Use working +$02 without restoring +$3A.
07:87DC   8   8   LDA $38
07:87DE   8   8   CMP $39
07:87E0   8   8   BEQ $07:87E5
07:87E2   8   8   JSR $88C0         ; A changed magnitude band requests a sequence update.
07:87E5   8   8   RTS
```

### 07:87EA

Start an impact interval.

```asm
; Source    M   X   Instruction       Interpretation
07:87EA   8   8   LDA #$01
07:87EC   8   8   STA $30
07:87EE   8   8   STZ $1C
07:87F0   8   8   STZ $1D
07:87F2   8   8   LDA #$0A
07:87F4   8   8   STA $3C           ; Set ten. No loss of magnitude on this setup visit.
07:87F6   8   8   LDA #$02
07:87F8   8   8   STA $02           ; Select working offset two.
07:87FA   8   8   RTS
```

### 07:87FB

Debit magnitude before touching the impact counter.

```asm
; Source    M   X   Instruction       Interpretation
07:87FB   8   8   REP #$20
07:87FD  16   8   LDA $37
07:87FF  16   8   SEC
07:8800  16   8   SBC #$0008        ; Subtract eight as a word.
07:8803  16   8   STA $37
07:8805  16   8   SEP #$20
07:8807   8   8   BPL $07:8810      ; SEP changes width without resetting the subtraction sign.
07:8809   8   8   LDA #$08
07:880B   8   8   STA $01           ; A negative result enters phase eight immediately.
07:880D   8   8   STZ $02
07:880F   8   8   RTS
```

### 07:8810

Finish the interval on its tenth successful decrement.

```asm
; Source    M   X   Instruction       Interpretation
07:8810   8   8   LDA #$01
07:8812   8   8   STA $30
07:8814   8   8   DEC $3C           ; Count only nonnegative results.
07:8816   8   8   BNE $07:8822
07:8818   8   8   STZ $30
07:881A   8   8   LDA #$0A
07:881C   8   8   STA $3C
07:881E   8   8   LDA #$02
07:8820   8   8   STA $01           ; Resume primary phase two. The saved movement pair survives.
07:8822   8   8   RTS
```

### 07:8823

Select termination or re-enter the shared interval.

```asm
; Source    M   X   Instruction       Interpretation
07:8823   8   8   LDA $38
07:8825   8   8   BPL $07:87D3      ; Positive or zero high byte branches back to the impact machine.
07:8827   8   8   LDX $02
07:8829   8   8   JMP ($882C,X)     ; Negative high byte selects the terminal table.
```

### 07:8832

Stop the linked effect and begin the last sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:8832   8   8   REP #$30
07:8834  16  16   LDX $3E
07:8836  16  16   BEQ $07:883E      ; Unlike the position copier, teardown explicitly checks for a null link.
07:8838  16  16   STZ $0000,X
07:883B  16  16   STZ $0002,X       ; Clear the first four bytes of the child.
07:883E  16  16   STZ $1A
07:8840  16  16   SEP #$30
07:8842   8   8   LDA #$01
07:8844   8   8   STA $30
07:8846   8   8   LDA #$0A
07:8848   8   8   JSL $08C690       ; Select sequence ten and advance to the wait step.
07:884C   8   8   LDA #$02
07:884E   8   8   STA $02
07:8850   8   8   RTS
```

### 07:8851

Continue terminal motion until sign marker or support.

```asm
; Source    M   X   Instruction       Interpretation
07:8851   8   8   LDA $0F
07:8853   8   8   BMI $07:8873      ; Negative sequence control finishes before further movement.
07:8855   8   8   JSR $8937
07:8858   8   8   STZ $29
07:885A   8   8   STZ $2A
07:885C   8   8   JSL $08CB5C
07:8860   8   8   CMP #$33
07:8862   8   8   BCS $07:886E      ; A sample of $33 or more bypasses the second probe.
07:8864   8   8   JSL $08CD5E
07:8868   8   8   LDA $2B
07:886A   8   8   BIT #$04
07:886C   8   8   BEQ $07:8872      ; Return with vertical speed unchanged if unsupported.
```

### 07:886E

Stop vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
07:886E   8   8   STZ $1C
07:8870   8   8   STZ $1D           ; Clear the high byte too.
07:8872   8   8   RTS
```

### 07:8873

Release the wheel and decrement the active count without underflow.

```asm
; Source    M   X   Instruction       Interpretation
07:8873   8   8   LDA $0A0D
07:8876   8   8   BEQ $07:887C      ; Skip the decrement when already zero.
07:8878   8   8   DEC A
07:8879   8   8   STA $0A0D
07:887C   8   8   LDA #$01
07:887E   8   8   STA $30
07:8880   8   8   SEP #$30
07:8882   8   8   JSL $00DB67       ; Clear the wheel header. The primary dispatcher still has common work.
07:8886   8   8   RTS
```

### 07:8887

Apply positive horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:8887   8   8   REP #$20
07:8889  16   8   LDA $1F
07:888B  16   8   AND #$00FF
07:888E  16   8   BNE $07:8896      ; A nonzero direction selects the negated magnitude.
07:8890  16   8   LDA $37
07:8892  16   8   STA $1A
07:8894  16   8   BRA $07:889E
```

### 07:8896

Apply the two's complement and restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
07:8896  16   8   LDA $37
07:8898  16   8   EOR #$FFFF
07:889B  16   8   INC A             ; Complete the negation.
07:889C  16   8   STA $1A
07:889E  16   8   SEP #$30
07:88A0   8   8   RTS
```

### 07:88A1

Add a signed movement adjustment by slope class.

```asm
; Source    M   X   Instruction       Interpretation
07:88A1   8   8   SEP #$30
07:88A3   8   8   JSL $08D71C
07:88A7   8   8   ASL A             ; Double the index for the word table. With DB=$06 its six words are +16, -20, 0, -16, -4, -4.
07:88A8   8   8   TAX
07:88A9   8   8   REP #$20
07:88AB  16   8   LDA $37
07:88AD  16   8   STA $0000
07:88B0  16   8   CLC
07:88B1  16   8   ADC $B75E,X
07:88B4  16   8   BMI $07:88BB      ; Negative results are committed.
07:88B6  16   8   CMP #$0400
07:88B9  16   8   BCS $07:88BD      ; A nonnegative candidate at or above $0400 leaves the old speed intact. No saturation store occurs.
07:88BB  16   8   STA $37
07:88BD  16   8   SEP #$20
07:88BF   8   8   RTS
```

### 07:88C0

React to a changed speed band.

```asm
; Source    M   X   Instruction       Interpretation
07:88C0   8   8   SEP #$30
07:88C2   8   8   LDX $38
07:88C4   8   8   BMI $07:88D0      ; Ignore negative bands.
07:88C6   8   8   LDA $B76A,X       ; With DB=$06, bands 0 through 4 select 4, 4, 3, 3, 2.
07:88C9   8   8   JSL $08C690
07:88CD   8   8   JSR $891B         ; Update the linked effect too.
07:88D0   8   8   SEP #$30
07:88D2   8   8   RTS
```

### 07:88D3

Synchronize the child coordinates and facing.

```asm
; Source    M   X   Instruction       Interpretation
07:88D3   8   8   PHP
07:88D4   8   8   REP #$30
07:88D6  16  16   LDX $3E           ; No zero check between loading the link and storing through X.
07:88D8  16  16   LDA $05
07:88DA  16  16   STA $0005,X
07:88DD  16  16   LDA $08
07:88DF  16  16   CLC
07:88E0  16  16   ADC #$000A        ; Following uses +10 rather than the initial +8.
07:88E3  16  16   STA $0008,X
07:88E6  16  16   SEP #$20
07:88E8   8  16   LDA $1F
07:88EA   8  16   BEQ $07:88F3
07:88EC   8  16   LDA $0011,X
07:88EF   8  16   AND #$BF          ; Clear bit six on the negative side.
07:88F1   8  16   BRA $07:88F8
```

### 07:88F3

Set bit six on the positive side and write back.

```asm
; Source    M   X   Instruction       Interpretation
07:88F3   8  16   LDA $0011,X
07:88F6   8  16   ORA #$40
07:88F8   8  16   STA $0011,X       ; Both sides store through the same unguarded index.
07:88FB   8  16   PLP
```

### 07:88FC

Return to the movement caller.

```asm
; Source    M   X   Instruction       Interpretation
07:88FC   8   8   RTS               ; PLP restored the caller widths.
```

### 07:88FD

Enable the linked submission gate.

```asm
; Source    M   X   Instruction       Interpretation
07:88FD   8   8   PHP
07:88FE   8   8   SEP #$20
07:8900   8   8   REP #$10
07:8902   8  16   LDX $3E
07:8904   8  16   BEQ $07:890B      ; Skip a missing link before writing one.
07:8906   8  16   LDA #$01
07:8908   8  16   STA $0003,X
07:890B   8  16   PLP
```

### 07:890C

Return from gate set.

```asm
; Source    M   X   Instruction       Interpretation
07:890C   8   8   RTS               ; Restore the caller.
```

### 07:890D

Disable the linked submission gate.

```asm
; Source    M   X   Instruction       Interpretation
07:890D   8   8   PHP
07:890E   8   8   SEP #$20
07:8910   8   8   REP #$10
07:8912   8  16   LDX $3E
07:8914   8  16   BEQ $07:8919      ; Skip a missing link before clearing the byte.
07:8916   8  16   STZ $0003,X
07:8919   8  16   PLP
```

### 07:891A

Return from gate clear.

```asm
; Source    M   X   Instruction       Interpretation
07:891A   8   8   RTS               ; Restore the caller.
```

### 07:891B

Change the child selector and enable its gate.

```asm
; Source    M   X   Instruction       Interpretation
07:891B   8   8   PHP
07:891C   8   8   SEP #$20
07:891E   8   8   REP #$10
07:8920   8  16   LDX $3E
07:8922   8  16   BEQ $07:8935      ; This path does guard the link.
07:8924   8  16   LDA #$00
07:8926   8  16   XBA
07:8927   8  16   LDA $38
07:8929   8  16   TAY
07:892A   8  16   LDA $B772,Y       ; With DB=$06, bands 0 through 4 select 7, 7, 6, 6, 5.
07:892D   8  16   STA $000B,X       ; Write the child selector byte.
07:8930   8  16   LDA #$01
07:8932   8  16   STA $0003,X
07:8935   8  16   PLP
```

### 07:8936

Return from the selector update.

```asm
; Source    M   X   Instruction       Interpretation
07:8936   8   8   RTS               ; Restore the caller.
```

### 07:8937

Move first and then limit downward speed.

```asm
; Source    M   X   Instruction       Interpretation
07:8937   8   8   JSL $00D98D       ; Integrate with gravity before the clamp.
07:893B   8   8   REP #$20
07:893D  16   8   LDA $1C
07:893F  16   8   BPL $07:894B
07:8941  16   8   CMP #$FC00
07:8944  16   8   BCS $07:894B      ; Negative speeds below $FC00 are replaced by $FC00.
07:8946  16   8   LDA #$FC00
07:8949  16   8   STA $1C
07:894B  16   8   SEP #$20
07:894D   8   8   RTS
```

### 00:D813

Lifetime check in biased coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; X plus $40 relative to origin must be below $0180.
00:D822  16   8   BCS $00:D831
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Y uses the same bias with limit $0160. Carry set rejects.
00:D831  16   8   SEP #$20
00:D833   8   8   RTL
```

### 00:DAB1

Allocate a small effect independently of the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8  16   REP #$30
00:DAB3  16  16   LDX #$0B48
00:DAB6  16  16   LDA $0000,X       ; Check both header bytes for zero.
00:DAB9  16  16   BEQ $00:DAFF
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8        ; Twelve slots at stride $20 from $0B48.
00:DAC4  16  16   BCC $00:DAB6
00:DAC6  16  16   SEP #$20
00:DAC8   8  16   LDA #$01          ; Return one on exhaustion.
00:DACA   8  16   RTL
```

### 00:DAFF

A free slot has been found.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z for the allocation caller.
00:DB01   8  16   RTL
```

### 00:DB67

Clear the weapon header and flags.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Zero words at +$00, +$02, +$0E and +$2C.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D98D

Subtract acceleration from signed vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF
00:D996  16   8   SBC $1C           ; Subtract speed from acceleration and negate the result before integration.
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C
00:D99E  16   8   BRA $00:D9B0
```

### 00:D9AF

Integrate horizontal speed by addition and vertical speed by subtraction.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; The gravity path enters here after its own PHP.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Positive speed moves up.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate the vertical borrow to the high byte.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP
```

### 00:D9E2

Return from integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Restore the slot update caller.
```

### 01:892B

Apply launch offsets from the cached pose.

```asm
; Source    M   X   Instruction       Interpretation
01:892B   8   8   LDX $3C           ; Read the original +$3C.
01:892D   8   8   LDA $B5F6,X
01:8930   8   8   STA $0000
01:8933   8   8   STZ $0001
01:8936   8   8   STZ $0003
01:8939   8   8   LDA $B5F7,X
01:893C   8   8   STA $0002
01:893F   8   8   BPL $01:8944
01:8941   8   8   DEC $0003
01:8944   8   8   REP #$20          ; BIT below spans +$10 and +$11, so V reflects +$11 bit six.
01:8946  16   8   LDA $0000
01:8949  16   8   BIT $10
01:894B  16   8   BVS $01:8951
01:894D  16   8   EOR #$FFFF
01:8950  16   8   INC A
01:8951  16   8   CLC
01:8952  16   8   ADC $09DD         ; Use player integer X.
01:8955  16   8   STA $05
01:8957  16   8   LDA $09E0
01:895A  16   8   CLC
01:895B  16   8   ADC $0002         ; Add sign-extended Y offset to player integer Y.
01:895E  16   8   STA $08
01:8960  16   8   SEP #$20
01:8962   8   8   RTL
```

### 80:CEB0

Select alternate weapon scan when requested.

```asm
; Source    M   X   Instruction       Interpretation
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Zero chooses the ordinary pass.
80:CEB5   8   8   JSR $D0C2
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Ordinary weapon scan followed by effect scan selection.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Weapons run before the linked small effects at this scheduler site.
80:CEBD   8   8   LDA $1F25         ; The scheduler checks $1F25 again.
80:CEC0   8   8   BEQ $80:CEC7
80:CEC2   8   8   JSR $D124
80:CEC5   8   8   BRA $80:CECA
```

### 80:CEC7

Select the ordinary effect loop.

```asm
; Source    M   X   Instruction       Interpretation
80:CEC7   8   8   JSR $D107         ; Update the child pool.
```

### 80:D107

Scan twelve effect records.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116
80:D113   8   8   JSR $D14D         ; Use their own dispatcher.
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020
80:D11C  16   8   CMP #$0CC8        ; The bound matches the allocator.
80:D11F  16   8   BCC $80:D10C
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D14D

Dispatch the effect-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E
80:D153   8   8   LDA $0A
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; ID seven uses the word at $F9F8.
```

### 80:FA23

Effect $07 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA23   8   8   JSL $018589       ; Call the handler for the wheel-linked dust.
80:FA27   8   8   RTS
```

### 01:8589

Initialize linked dust.

```asm
; Source    M   X   Instruction       Interpretation
01:8589   8   8   LDA $01
01:858B   8   8   BNE $01:859B
01:858D   8   8   INC $01           ; Increment phase once.
01:858F   8   8   STZ $12
01:8591   8   8   LDA #$46
01:8593   8   8   STA $16
01:8595   8   8   LDA #$05
01:8597   8   8   JML $08C690       ; Begin sequence five and return without a position submission.
```

### 01:859B

Consume a pending selector.

```asm
; Source    M   X   Instruction       Interpretation
01:859B   8   8   LDA $0B
01:859D   8   8   BEQ $01:85A9      ; Zero chooses an ordinary sequence tick instead.
01:859F   8   8   AND #$7F
01:85A1   8   8   JSL $08C690
01:85A5   8   8   STZ $0B           ; Clear the one-shot request.
01:85A7   8   8   BRA $01:85AD
```

### 01:85A9

Tick before checking the submission gate.

```asm
; Source    M   X   Instruction       Interpretation
01:85A9   8   8   JSL $08C673       ; Run this tick even when the gate is closed.
01:85AD   8   8   LDA $03
01:85AF   8   8   BNE $01:85B2      ; Any nonzero gate allows submission.
01:85B1   8   8   RTL
```

### 01:85B2

Submit linked dust.

```asm
; Source    M   X   Instruction       Interpretation
01:85B2   8   8   JML $00D859       ; The queue selector was cleared at initialization.
```

### 08:B76F

Accepted player request supplies a pose offset through the weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX               ; Preserve the allocated slot index.
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A
08:B780   8  16   PLX
08:B781   8  16   LDA $0F           ; Read the sequence flag again after the call.
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X       ; Cache twice the selector sum in the slot. The placement helper reads this byte.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-spin-wheel.md`
- `docs/parity/native-code/x2/x2-service-01892b.md`
- `XSharpShared/Engine/Players/X2/X2SpinWheelControl.cs`
- `XSharpShared/Engine/Players/X2/X2SpinWheelDustControl.cs`
- `XSharp/Engine/Entities/Weapons/X2SpinWheelWeapon.cs`
- `XSharp.Tests/X2SpinWheelTests.cs`

## Open questions

- Code in banks $01, $07 and $08 reads the listed absolute lookup tables under the DB=$06 assumption used in XSharp research. Program-bank pointers are verified in their own banks. The stage tuple directory has no direct weapon entries.
- Allocation failure is possible in the scan. The unchecked copier would index low memory at X=0 when +$3E stays zero. X2SpinWheelWeapon.UpdateDust returns if no linked effect exists. No runtime trace established whether exhaustion occurs or whether the low-memory writes influence later services. The numeric delays count handler visits, independent of pauses or scheduling.
- The accepted player request illustrates the shared pose publication. The weapon dispatch proves $0A directly. This note does not reconstruct every player admission path or every external impact writer.
