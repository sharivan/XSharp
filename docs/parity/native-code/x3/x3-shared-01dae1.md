# X3 — Sub Tank placement identities, first support and the restricted item pass

$01:DAE1 (headerless file offset $00DAE1). This follows the four kind-zero ID five placements through script selection and terrain, then one instance through the existing acquisition sequence. DBR=$06 and D=$1518+$30*i for sixteen records, M8 X8, binary arithmetic. Selection uses the marker mask. Award storage separately uses the first unowned inventory byte. The restricted loop still advances the acquiring item because the high status bit is set.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item | +$00 | 1 | Active status, with sign bit allowing restricted updates. | `00:DACA`, `01:DC6E`, `01:DCA3` |
| Item | +$0B | 1 | Placement identity mask and persistence gate. | `01:DAE4`, `01:DBEC` |
| Item | +$11 | 1 | Attribute bits from the player and $7F:838C. | `01:DB0A`, `01:DB12` |
| Item | +$27 | 1 | Blink phase repurposed as acquisition timer. | `01:DB97`, `01:DBF6`, `01:DC76`, `01:DC7F` |
| Low WRAM | $1F28 | 1 | Item lane gate, read at entry and between slots. | `00:D9BE`, `00:DAAF`, `00:DADD`, `01:DC5D`, `01:DC91` |
| Low WRAM | $1F4F | 1 | Acquisition signal set before inventory changes. | `01:DC17`, `04:D164`, `01:DCAA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F4A5` | `E1 F4` | `00` | `00:F4E1` | `00:DB04` | Tank ID five. |
| `01:DADB` | `E1 DA` | `01` | `01:DAE1` | `01:DAD4` | Initialize. |
| `01:DADD` | `23 DB` | `01` | `01:DB23` | `01:DAD4` | Update. |
| `01:DADF` | `AA DC` | `01` | `01:DCAA` | `01:DAD4` | End. |
| `01:DB33` | `3B DB` | `01` | `01:DB3B` | `01:DB30` | Initial motion. |
| `01:DB35` | `83 DB` | `01` | `01:DB83` | `01:DB30` | Fall. |
| `01:DB37` | `D5 DB` | `01` | `01:DBD5` | `01:DB30` | Rest. |
| `01:DB39` | `1F DC` | `01` | `01:DC1F` | `01:DB30` | Acquire. |
| `01:DC24` | `2A DC` | `01` | `01:DC2A` | `01:DC21` | Try award. |
| `01:DC26` | `7F DC` | `01` | `01:DC7F` | `01:DC21` | Countdown. |
| `01:DC28` | `88 DC` | `01` | `01:DC88` | `01:DC21` | Release. |
| `00:D9C4` | `C2 DA` | `00` | `00:DAC2` | `00:D9C3` | Restricted sweep. |
| `00:D9C9` | `A0 DA` | `00` | `00:DAA0` | `00:D9C8` | Ordinary sweep. |
| `00:DAAD` | `F0 DA` | `00` | `00:DAF0` | `00:DAAC` | Full dispatch. |
| `00:DAD1` | `FA DA` | `00` | `00:DAFA` | `00:DAD0` | Dispatch without snapshot. |
| `00:F4E2` | `D2 DA 01` | encoded | `01:DAD2` | `00:F4E1` | Tank entry. |
| `01:DAD8` | `B2 DC` | `01` | `01:DCB2` | `01:DAD7` | Descriptor. |
| `01:DAE9` | `28 D9 02` | encoded | `02:D928` | `01:DAE8` | Free duplicate. |
| `01:DB1F` | `67 B9 04` | encoded | `04:B967` | `01:DB1E` | Script selection. |
| `01:DB24` | `8A D5 02` | encoded | `02:D58A` | `01:DB23` | Visibility. |
| `01:DB57` | `F8 D6 02` | encoded | `02:D6F8` | `01:DB56` | Motion. |
| `01:DB9A` | `F8 D6 02` | encoded | `02:D6F8` | `01:DB99` | Motion. |
| `01:DBD6` | `14 D6 01` | encoded | `01:D614` | `01:DBD5` | Terrain. |
| `01:DC0C` | `99 D6 01` | encoded | `01:D699` | `01:DC0B` | Standing overlap. |
| `01:D6B0` | `5C CC 04` | encoded | `04:CC5C` | `01:D6AF` | Player test. |
| `01:DCA6` | `30 D1 04` | encoded | `04:D130` | `01:DCA5` | Release hold. |
| `01:DCAE` | `28 D9 02` | encoded | `02:D928` | `01:DCAD` | Free slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D9BE

Item lane choice.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BE   8   8   LDX $1F28
00:D9C1   8   8   BEQ $00:D9C8      ; Zero enters the ordinary sweep.
00:D9C3   8   8   JSR $DAC2         ; A nonzero gate selects restricted dispatch.
00:D9C6   8   8   BRA $00:D9CB
```

### 00:D9C8

Ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; The ordinary walker also rechecks $1F28 after each item.
```

### 00:DAA0

Ordinary item steps.

```asm
; Source    M   X   Instruction       Interpretation
00:DAA0   8   8   REP #$20
00:DAA2  16   8   LDA #$1518
00:DAA5  16   8   TCD
00:DAA6  16   8   SEP #$30
00:DAA8   8   8   LDA $00
00:DAAA   8   8   BEQ $00:DAAF
00:DAAC   8   8   JSR $DAF0         ; Snapshot integer coordinates, then dispatch.
00:DAAF   8   8   LDA $1F28
00:DAB2   8   8   BNE $00:DADD      ; Switch lanes immediately if the item set the gate.
00:DAB4   8   8   REP #$21
00:DAB6  16   8   TDC
00:DAB7  16   8   ADC #$0030        ; Stride 48 through the last record at $17E8.
00:DABA  16   8   CMP #$1818
00:DABD  16   8   BCC $00:DAA5
00:DABF  16   8   SEP #$30
00:DAC1   8   8   RTS
```

### 00:DAC2

Restricted item steps.

```asm
; Source    M   X   Instruction       Interpretation
00:DAC2   8   8   REP #$20
00:DAC4  16   8   LDA #$1518
00:DAC7  16   8   TCD
00:DAC8  16   8   SEP #$30
00:DACA   8   8   LDA $00
00:DACC   8   8   BEQ $00:DADD
00:DACE   8   8   BPL $00:DAD5      ; Only an active negative status enters dispatch here.
00:DAD0   8   8   JSR $DAFA         ; Skip the coordinate snapshot for the held item.
00:DAD3   8   8   BRA $00:DADD
```

### 00:DAD5

Other restricted slots and continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAD5   8   8   LDA $0E
00:DAD7   8   8   BPL $00:DADD      ; Positive active records only have a conditional submission.
00:DAD9   8   8   JSL $02D611
00:DADD   8   8   LDA $1F28
00:DAE0   8   8   BEQ $00:DAAF      ; If the held item just cleared the gate, return to the ordinary increment.
00:DAE2   8   8   REP #$21
00:DAE4  16   8   TDC
00:DAE5  16   8   ADC #$0030
00:DAE8  16   8   CMP #$1818
00:DAEB  16   8   BCC $00:DAC7
00:DAED  16   8   SEP #$30
00:DAEF   8   8   RTS
```

### 00:DB00

ID selection.

```asm
; Source    M   X   Instruction       Interpretation
00:DB00   8   8   LDA $0A           ; Double the ID and index a table in bank zero.
00:DB02   8   8   ASL A
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)
```

### 00:F4E1

ID five.

```asm
; Source    M   X   Instruction       Interpretation
00:F4E1   8   8   JSL $01DAD2       ; Call the tank routine.
00:F4E5   8   8   RTS
```

### 01:DAD2

Tank dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:DAD2   8   8   LDX $01
01:DAD4   8   8   JSR ($DADB,X)     ; Raw mode offset.
01:DAD7   8   8   JSR $DCB2         ; Refresh the descriptor on exit, normally $D50B.
01:DADA   8   8   RTL
```

### 01:DAE1

Already collected.

```asm
; Source    M   X   Instruction       Interpretation
01:DAE1   8   8   LDA $1FD1         ; An intersecting ownership bit releases the record before script selection.
01:DAE4   8   8   AND $0B
01:DAE6   8   8   BEQ $01:DAED
01:DAE8   8   8   JSL $02D928
01:DAEC   8   8   RTS
```

### 01:DAED

Fresh tank.

```asm
; Source    M   X   Instruction       Interpretation
01:DAED   8   8   LDA #$02
01:DAEF   8   8   STA $01
01:DAF1   8   8   STZ $12
01:DAF3   8   8   STZ $18
01:DAF5   8   8   STZ $28           ; No attachment.
01:DAF7   8   8   LDA #$FF
01:DAF9   8   8   STA $26           ; Initialize lifetime and marker to $FF.
01:DAFB   8   8   STA $2F
01:DAFD   8   8   LDA $7F828C       ; Copy the current long-addressed byte independently of the mask.
01:DB01   8   8   STA $18
01:DB03   8   8   LDA $09E9
01:DB06   8   8   AND #$30
01:DB08   8   8   ORA #$04          ; Player bits four and five plus four.
01:DB0A   8   8   STA $11
01:DB0C   8   8   LDA $7F838C
01:DB10   8   8   AND #$01
01:DB12   8   8   TSB $11           ; Include only bit zero from $7F:838C.
01:DB14   8   8   JSL $02D636
01:DB18   8   8   LDA #$96
01:DB1A   8   8   STA $16
01:DB1C   8   8   LDA #$00
01:DB1E   8   8   JSL $04B967       ; Script family $96, selector zero.
01:DB22   8   8   RTS
```

### 01:DB23

Visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
01:DB23   8   8   JSL $02D58A       ; Outside the active region call the persistent release service.
01:DB27   8   8   BCC $01:DB2E
01:DB29   8   8   JSL $02D917
01:DB2D   8   8   RTS
```

### 01:DB2E

Actions.

```asm
; Source    M   X   Instruction       Interpretation
01:DB2E   8   8   LDX $02           ; Offsets zero, two, four and six.
01:DB30   8   8   JMP ($DB33,X)
```

### 01:DB3B

Start motion.

```asm
; Source    M   X   Instruction       Interpretation
01:DB3B   8   8   LDX $03
01:DB3D   8   8   BNE $01:DB50
01:DB3F   8   8   INC $03
01:DB41   8   8   REP #$20
01:DB43  16   8   STZ $1A
01:DB45  16   8   STZ $1C           ; Zero vertical speed regardless of parameter, unlike a tossed life.
01:DB47  16   8   SEP #$20
01:DB49   8   8   LDA #$37
01:DB4B   8   8   STA $1E           ; Gravity 55 subpixels. No integration yet.
01:DB4D   8   8   STZ $1F
01:DB4F   8   8   RTS
```

### 01:DB50

Detect descent.

```asm
; Source    M   X   Instruction       Interpretation
01:DB50   8   8   LDA $2B
01:DB52   8   8   BIT #$08
01:DB54   8   8   BNE $01:DB62
01:DB56   8   8   JSL $02D6F8       ; With no ceiling, integrate first.
01:DB5A   8   8   JSL $02D636
01:DB5E   8   8   LDA $1D
01:DB60   8   8   BPL $01:DB6B      ; A negative velocity enters falling on visit three.
01:DB62   8   8   LDA #$02
01:DB64   8   8   STA $02
01:DB66   8   8   STZ $1C           ; Clear both speed bytes.
01:DB68   8   8   STZ $1D
01:DB6A   8   8   RTS
```

### 01:DB6B

Ascent overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:DB6B   8   8   JSL $01D614       ; Terrain before overlap. Z clear selects action six, resets step and sets $1F4F.
01:DB6F   8   8   JSL $01D699
01:DB73   8   8   BEQ $01:DB7E
01:DB75   8   8   LDA #$06
01:DB77   8   8   STA $02
01:DB79   8   8   STZ $03
01:DB7B   8   8   STA $1F4F
01:DB7E   8   8   JSL $04B94A
01:DB82   8   8   RTS
```

### 01:DB83

Falling through support transition.

```asm
; Source    M   X   Instruction       Interpretation
01:DB83   8   8   LDA $2B
01:DB85   8   8   BIT #$04
01:DB87   8   8   BEQ $01:DB99      ; The previous contact flags select rest.
01:DB89   8   8   STZ $2F
01:DB8B   8   8   LDA #$04
01:DB8D   8   8   STA $02
01:DB8F   8   8   LDA $26
01:DB91   8   8   BPL $01:DB97
01:DB93   8   8   LDA #$F0
01:DB95   8   8   STA $26           ; Replace the negative lifetime with 240.
01:DB97   8   8   STZ $27
01:DB99   8   8   JSL $02D6F8       ; Integrate even on the transition.
01:DB9D   8   8   REP #$20
01:DB9F  16   8   LDA $1C
01:DBA1  16   8   CMP #$FB00        ; Enforce the usual falling limit of five pixels on the new velocity within expected bounds.
01:DBA4  16   8   BPL $01:DBAB
01:DBA6  16   8   LDA #$FB00
01:DBA9  16   8   STA $1C
01:DBAB  16   8   SEP #$20
01:DBAD   8   8   LDA $26
01:DBAF   8   8   CMP #$3C
01:DBB1   8   8   BCS $01:DBB9
01:DBB3   8   8   LDA $09CC
01:DBB6   8   8   LSR A
01:DBB7   8   8   BCC $01:DBBD      ; Alternate submissions below sixty remaining.
01:DBB9   8   8   JSL $02D636
01:DBBD   8   8   JSL $01D614       ; Resolve terrain before overlap.
01:DBC1   8   8   JSL $01D699
01:DBC5   8   8   BEQ $01:DBD0
01:DBC7   8   8   LDA #$06
01:DBC9   8   8   STA $02
01:DBCB   8   8   STZ $03
01:DBCD   8   8   STA $1F4F         ; Signal acquisition if contact was accepted.
01:DBD0   8   8   JSL $04B94A
01:DBD4   8   8   RTS
```

### 01:DBD5

Standing support check.

```asm
; Source    M   X   Instruction       Interpretation
01:DBD5   8   8   JSL $01D614       ; Refresh terrain. An unsupported record returns to falling at zero initial speed.
01:DBD9   8   8   LDA $2B
01:DBDB   8   8   BIT #$04
01:DBDD   8   8   BNE $01:DBE8
01:DBDF   8   8   LDA #$02
01:DBE1   8   8   STA $02
01:DBE3   8   8   STZ $1C
01:DBE5   8   8   STZ $1D
01:DBE7   8   8   RTS
```

### 01:DBE8

Expiry gate.

```asm
; Source    M   X   Instruction       Interpretation
01:DBE8   8   8   LDA $28
01:DBEA   8   8   BNE $01:DC07      ; Attached records bypass the countdown.
01:DBEC   8   8   LDA $0B
01:DBEE   8   8   BNE $01:DC07      ; Any nonzero mask also bypasses it. Every native placement uses a nonzero mask.
01:DBF0   8   8   LDA $26
01:DBF2   8   8   CMP #$3C
01:DBF4   8   8   BCS $01:DBF8
01:DBF6   8   8   DEC $27
01:DBF8   8   8   DEC $26
01:DBFA   8   8   BNE $01:DC01
01:DBFC   8   8   LDA #$04
01:DBFE   8   8   STA $01           ; Otherwise select end mode after expiry.
01:DC00   8   8   RTS
```

### 01:DC01

Standing contact.

```asm
; Source    M   X   Instruction       Interpretation
01:DC01   8   8   LDA $27
01:DC03   8   8   BIT #$01
01:DC05   8   8   BNE $01:DC0B      ; Blink skips submission only.
01:DC07   8   8   JSL $02D636
01:DC0B   8   8   JSL $01D699       ; Check for the living player and both suppression gates.
01:DC0F   8   8   BEQ $01:DC1A
01:DC11   8   8   LDA #$06
01:DC13   8   8   STA $02           ; Store action six now. Inventory writes occur on the next visit.
01:DC15   8   8   STZ $03
01:DC17   8   8   STA $1F4F         ; Set global signal six.
01:DC1A   8   8   JSL $04B94A
01:DC1E   8   8   RTS
```

### 01:D699

Contact predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:D699   8   8   LDA $0A8E
01:D69C   8   8   BNE $01:D6BA
01:D69E   8   8   LDA $09FF
01:D6A1   8   8   AND #$7F
01:D6A3   8   8   BEQ $01:D6BA
01:D6A5   8   8   LDA $1F1D         ; Unlike extra lives, a nonzero $1F1D prevents overlap.
01:D6A8   8   8   BNE $01:D6BA
01:D6AA   8   8   REP #$10
01:D6AC   8  16   LDX #$09D8
01:D6AF   8  16   JSL $04CC5C       ; Test with X=$09D8 and 16-bit indexes.
01:D6B3   8  16   SEP #$10
01:D6B5   8   8   BCC $01:D6BA
01:D6B7   8   8   LDA #$01          ; Restore byte indexes and return A low one, Z clear on intersection.
01:D6B9   8   8   RTL
```

### 01:D6BA

Rejected.

```asm
; Source    M   X   Instruction       Interpretation
01:D6BA   8   8   LDA #$00          ; Return zero with Z set.
01:D6BC   8   8   RTL
```

### 01:DC1F

Acquisition steps.

```asm
; Source    M   X   Instruction       Interpretation
01:DC1F   8   8   LDX $03           ; The adjacent inventory code is covered by the Sub Tank review.
01:DC21   8   8   JMP ($DC24,X)
```

### 01:DC5D

Hold activation.

```asm
; Source    M   X   Instruction       Interpretation
01:DC5D   8   8   STA $1F28         ; The item gate changes during ordinary dispatch.
01:DC60   8   8   STA $1F29
01:DC63   8   8   STA $1F2A
01:DC66   8   8   STA $1F2B
01:DC69   8   8   STA $09E6
01:DC6C   8   8   LDA #$80
01:DC6E   8   8   TSB $00           ; Set status bit seven before the next restricted pass.
01:DC70   8   8   JSL $04D0E8
01:DC74   8   8   LDA #$50
01:DC76   8   8   STA $27           ; Load the 80-visit countdown.
01:DC78   8   8   LDA #$19
01:DC7A   8   8   JSL $01802B
01:DC7E   8   8   RTS
```

### 01:DC7F

Hold countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:DC7F   8   8   DEC $27           ; Decrement to zero then select step four. Release runs on the next visit.
01:DC81   8   8   BNE $01:DC87
01:DC83   8   8   LDA #$04
01:DC85   8   8   STA $03
01:DC87   8   8   RTS
```

### 01:DC88

Release visit.

```asm
; Source    M   X   Instruction       Interpretation
01:DC88   8   8   STZ $1F25
01:DC8B   8   8   STZ $1F26
01:DC8E   8   8   STZ $1F27
01:DC91   8   8   STZ $1F28         ; Return the item gate to ordinary operation.
01:DC94   8   8   STZ $1F29
01:DC97   8   8   STZ $1F2A
01:DC9A   8   8   STZ $1F2B
01:DC9D   8   8   LDA #$04
01:DC9F   8   8   STA $01           ; Schedule disposal at mode four.
01:DCA1   8   8   LDA #$80
01:DCA3   8   8   TRB $00
01:DCA5   8   8   JSL $04D130       ; The helper clears $1F4F at $04:D164.
01:DCA9   8   8   RTS
```

### 04:D161

Signal cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:D161   8   8   STZ $0A46         ; Clear $1F4F and restore status before RTL.
04:D164   8   8   STZ $1F4F
04:D167   8   8   PLP
```

### 01:DCAA

Ordinary disposal.

```asm
; Source    M   X   Instruction       Interpretation
01:DCAA   8   8   STZ $1F4F         ; Clear the signal again and free the record.
01:DCAD   8   8   JSL $02D928
01:DCB1   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-01dabd.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/SubTankItem.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`

## Open questions

- Regression. test_x3_bank01_03_hud.py enumerates the four markers and uses the expanded stage layouts. Stage 2 event 61 ($3C:D6DC, mask $10) first rests at Y=775+8/256 on visit 13. Stage 5 event 110 ($3C:E394, $20) reaches 1911+220/256 on visit 5. Stage 7 event 48 ($3C:E9EE, $40) reaches 1079+220/256 on visit 5. Stage 8 event 29 ($3C:ED6C, $80) reaches 583+112/256 on visit 8.
- For stage 7, supply a living player at the marker after 17 visits and start with equipment byte one. Counting contact as one, visit two writes $80 to $1FB7 and $41 to $1FD1. Visits three through 83 use the restricted sweep. At 82 the timer reaches zero, at 83 the gates clear and at 84 ordinary disposal runs. Reintroducing the same identity frees it immediately.
- XSharp. BaseEngine.StartSubTankAcquiring requests Freeze(84, SubTankAcquiringStep). Compare its start, player release and item destruction separately against the 80 countdown visits and 81 restricted dispatches. Equal disposal counts alone cannot establish parity. Camera, player state, initial slot and uninterrupted scheduler inputs are supplied.
