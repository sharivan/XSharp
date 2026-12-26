# X2 — Type 0 ID $19, one-pixel vertical camera step

USA X2. The sole type 0 ID $19 placement in the extracted events is stage 05, native index 7. Its record at $29:E5D1 has parameter 0, X $0180 (384), Y $0300 (768) and group-end flag 4. The immediately preceding type 1 ID $33 parameter $47 shares those coordinates and has a different dispatcher. Once invoked, $2A:F277 reads neither placement, subtype nor player position. It sets a one-time slot marker, can replace $1F36 with $80 and always advances integer camera Y by one. The sign of $1F3F controls only the replacement. The old Y is saved on every visit, including the first. Per-visit movement depends on the pool scan and on any other writers during the update.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 slot D | +$00 | 1 | Status tested by the alternate scan. Only a negative byte dispatches there. | `80:CFCB`, `80:CFCF`, `80:CFA9`, `00:DA82`, `80:DD8B` |
| Type 0 slot D | +$01 | 1 | First-visit marker. Only zero changes, and both cases execute the same camera step. | `2A:F277`, `2A:F27B` |
| Type 0 slot D | +$0A | 1 | Byte ID local to $F59A, doubled once for indexing. | `80:D001`, `80:D003`, `80:DD75` |
| Type 0 slot D | +$0E | 1 | Bit 7 gates a visibility check on positive status and is cleared before either handler entry. | `80:CFD6`, `80:CFFF` |
| Type 0 slot D | +$22 | 4 | Previous integer X and Y words, written on the ordinary path only. | `80:CFF5`, `80:CFF9` |
| Low WRAM | $1F3F | 1 | Bit 7 suppresses the write to $1F36 without suppressing the vertical step. | `2A:F27D`, `2A:F280` |
| Low WRAM | $1F36 | 1 | Conditional $80 replacement. The handler never clears it. | `2A:F284`, `80:8987` |
| Low WRAM | $1E60 | 2 | Integer camera Y, advanced one pixel per handler invocation. | `2A:F289`, `2A:F292` |
| Low WRAM | $1E7C | 2 | Receives the pre-increment camera Y word on both branches. | `2A:F28C`, `80:DCA3` |
| Low WRAM | $1F28 | 1 | Controls normal versus restricted traversal for the next slot. Both tails recheck the byte. | `80:CFB0`, `80:CFB3`, `80:CFDE`, `80:CFE1` |
| Type 0 slot D | +$0B | 1 | Event parameter zero. This handler does not read it. | `80:DD78`, `80:DD7B` |
| Type 0 slot D | +$0C | 2 | Compact source-row offset stored on successful placement. | `80:DD90`, `80:DD92` |
| Camera scan D = 0 | +$02 | 2 | Top edge of the strip for changed camera Y. Positive movement selects current camera Y plus $F0. | `80:DCB1`, `80:DCC1` |
| Camera scan D = 0 | +$04 | 2 | Strip height in pixels. The two directions both select $20. | `80:DCB6`, `80:DCC6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Skip the ordinary position copy. |
| `80:CFDB` | `34 D8 00` | encoded | `00:D834` | `80:CFDA` | Conditional visibility test outside the controller. |
| `80:F5CC` | `49 F6` | `80` | `80:F649` | `80:D005` | Type 0 ID $19, pool word at $F59A + $32. |
| `80:F64A` | `77 F2 2A` | encoded | `2A:F277` | `80:F649` | Type 0 ID $19 long controller entry. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Ordinary shared slot entry. |
| `29:D3DB` | `9E E5` | `29` | `29:E59E` | `80:DBA1` | Stage $05 stream, little-endian word in DBR $29 at $D3D1 + $0A. |
| `80:DD52` | `70 DA 00` | encoded | `00:DA70` | `80:DD51` | Select an allocation pool using X = two times the record family. |
| `00:DA75` | `7D DA` | `00` | `00:DA7D` | `00:DA72` | Type 0 allocator, program-bank table entry zero. |
| `80:CEDD` | `C3 CF` | `80` | `80:CFC3` | `80:CEDC` | Restricted type 0 pass. |
| `80:CEE2` | `A1 CF` | `80` | `80:CFA1` | `80:CEE1` | Ordinary type 0 pass. |
| `80:DCD7` | `E9 DC` | `80` | `80:DCE9` | `80:DCD6` | Test a vertical strip after a detected change. |
| `80:897F` | `73 CE` | `80` | `80:CE73` | `80:897E` | Shared object update. |
| `80:8982` | `50 DC` | `80` | `80:DC50` | `80:8981` | Shared proximity pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB94

Resolve the stage stream in data bank $29.

```asm
; Source    M   X   Instruction       Interpretation
80:DB94  16   8   SEP #$30
80:DB96   8   8   LDA #$29
80:DB98   8   8   PHA
80:DB99   8   8   PLB               ; Use DBR $29 for stage source data.
80:DB9A   8   8   LDA $1FAD
80:DB9D   8   8   ASL A             ; Stage 5 supplies byte displacement $0A.
80:DB9E   8   8   TAX
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA $D3D1,X       ; The indexed word is $E59E. Walking the seven-byte records from group $04 to group $0C places event 7 at $29:E5D1.
80:DBA4  16   8   STA $10
```

### 80:DD41

Allocate from the event family after the proximity test.

```asm
; Source    M   X   Instruction       Interpretation
80:DD41  16  16   PHB
80:DD42  16  16   SEP #$20
80:DD44   8  16   LDA #$29
80:DD46   8  16   PHA
80:DD47   8  16   PLB               ; Restore source bank $29 for this record.
80:DD48   8  16   REP #$20
80:DD4A  16  16   LDA ($18)
80:DD4C  16  16   AND #$000F        ; Take the low nibble of the record type. This event selects zero.
80:DD4F  16  16   ASL A
80:DD50  16  16   TAX
80:DD51  16  16   JSL $00DA70       ; Allocator returns byte A and word X. Failure bypasses all record writes.
```

### 00:DA70

Resolve the family-specific allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; The four family entries are words in program bank $00. Type 0 uses the first.
```

### 00:DA7D

Find a clear type 0 header.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D  16  16   REP #$30
00:DA7F  16  16   LDX #$1518
00:DA82  16  16   LDA $0000,X       ; Test +$00 and +$01 together. Both must be zero for allocation.
00:DA85  16  16   BEQ $00:DAFF      ; Success leaves X pointing at the free slot.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; Sixteen attempts at most.
00:DA90  16  16   BCC $00:DA82
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; A full pool returns 1 with Z clear.
00:DA96   8  16   RTL
```

### 00:DAFF

Return successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A while preserving X16.
00:DB01   8  16   RTL
```

### 80:DD55

Populate the item from the record only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
80:DD55   8  16   BNE $80:DD95      ; Failure jumps past the source marker and all slot writes.
80:DD57   8  16   SEP #$20
80:DD59   8  16   PHB
80:DD5A   8  16   LDA #$7E
80:DD5C   8  16   PHA
80:DD5D   8  16   PLB
80:DD5E   8  16   LDA #$01
80:DD60   8  16   STA ($14)         ; Mark the compact row occupied in WRAM bank $7E.
80:DD62   8  16   PLB               ; Back to $29 for the seven-byte event.
80:DD63   8  16   LDY #$0001
80:DD66   8  16   LDA ($18),Y
80:DD68   8  16   INY
80:DD69   8  16   STA $0008,X       ; The Y word is $0300.
80:DD6C   8  16   LDA ($18),Y
80:DD6E   8  16   INY
80:DD6F   8  16   STA $0009,X
80:DD72   8  16   LDA ($18),Y
80:DD74   8  16   INY
80:DD75   8  16   STA $000A,X       ; Source byte 3 supplies $19.
80:DD78   8  16   LDA ($18),Y
80:DD7A   8  16   INY
80:DD7B   8  16   STA $000B,X       ; Source byte 4 supplies parameter 0.
80:DD7E   8  16   LDA ($18),Y
80:DD80   8  16   INY
80:DD81   8  16   STA $0005,X
80:DD84   8  16   LDA ($18),Y
80:DD86   8  16   AND #$1F          ; Mask the high byte $81 to 1 for X $0180.
80:DD88   8  16   STA $0006,X
80:DD8B   8  16   INC $0000,X       ; Zero becomes positive 1. +$01 remains zero until the controller runs.
80:DD8E   8  16   REP #$20
80:DD90  16  16   LDA $14
80:DD92  16  16   STA $000C,X       ; Keep the row offset in +$0C.
```

### 80:CEDA

Select the alternate type 0 traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:CEDA   8   8   BEQ $80:CEE1      ; The zero path uses the ordinary pass.
80:CEDC   8   8   JSR $CFC3         ; Otherwise start in the restricted pass.
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Enter the ordinary traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1         ; Normal path starts with the first type 0 slot.
```

### 80:CFA1

Normal pass over sixteen type 0 slots.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518
80:CFA6  16   8   TCD               ; Install the slot base as D.
80:CFA7  16   8   SEP #$30
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip zero status. Both signs of nonzero status dispatch here.
80:CFAD   8   8   JSR $CFF1         ; Enter with the position snapshot enabled.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A nonzero mode byte changes the pass for later slots.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Stride $30 from $1518 through $17E8 inclusive.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFC3

Alternate type 0 scan for negative status.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518        ; Start with D at $1518 and force both register widths to bytes.
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; An inactive slot bypasses dispatch.
80:CFCF   8   8   BPL $80:CFD6      ; A positive slot takes the visibility test.
80:CFD1   8   8   JSR $CFFB         ; Negative status goes directly to the flag clear, skipping the position snapshot.
80:CFD4   8   8   BRA $80:CFDE
```

### 80:CFD6

Test alternate visibility and advance the scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E
80:CFD8   8   8   BPL $80:CFDE      ; Positive status needs bit 7 of +$0E to request a visibility check.
80:CFDA   8   8   JSL $00D834       ; Inside the camera margins this service publishes $81 to +$0E. Outside it clears +$0E.
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; A cleared $1F28 rejoins the normal scan tail.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030
80:CFE9  16   8   CMP #$1818        ; Add $30 per slot, stopping before $1818.
80:CFEC  16   8   BCC $80:CFC8
80:CFEE  16   8   SEP #$30
80:CFF0   8   8   RTS
```

### 80:CFF1

Save integer position on ordinary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Store X in the slot snapshot.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Store Y before entering the shared dispatch tail.
```

### 80:CFFB

Read the type 0 slot selector.

```asm
; Source    M   X   Instruction       Interpretation
80:CFFB  16   8   SEP #$20          ; Either entry has byte indices. Normal entry has word A until this SEP.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear bit 7 of +$0E before calling the handler.
80:D001   8   8   LDA $0A
80:D003   8   8   ASL A             ; ID $19 times two is $32.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Use program-bank word $80:F5CC. Bank $80 mirrors bank $00 here.
```

### 80:F649

Bridge from the near dispatch to the far controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F649   8   8   JSL $2AF277       ; The full long operand selects bank $2A.
80:F64D   8   8   RTS               ; RTL from $2A:F297 lands here. RTS resumes the slot scan.
```

### 2A:F277

Mark the first visit and advance camera Y on every dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:F277   8   8   LDX $01
2A:F279   8   8   BNE $2A:F27D      ; Any nonzero state skips just one increment.
2A:F27B   8   8   INC $01           ; Zero becomes one with no extra setup delay.
2A:F27D   8   8   LDA $1F3F
2A:F280   8   8   BMI $2A:F287      ; Bit 7 set preserves the existing $1F36. Both branches advance Y.
2A:F282   8   8   LDA #$80
2A:F284   8   8   STA $1F36         ; Replace the entire byte with $80 when bit 7 of $1F3F is clear.
2A:F287   8   8   REP #$21          ; Clear carry and widen only A.
2A:F289  16   8   LDA $1E60
2A:F28C  16   8   STA $1E7C         ; Copy the old integer Y to $1E7C before the addition.
2A:F28F  16   8   ADC #$0001
2A:F292  16   8   STA $1E60         ; Write Y + 1 modulo $10000. The fractional byte is untouched.
2A:F295  16   8   SEP #$20          ; Return in byte mode. No call, retirement or timer is present.
2A:F297   8   8   RTL
```

### 80:DCA0

Compare current Y with the previous camera word in the proximity scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA0  16  16   LDA $1E60
80:DCA3  16  16   CMP $1E7C
80:DCA6  16  16   BEQ $80:DCE5      ; Skip the Y scan if unchanged.
80:DCA8  16  16   BPL $80:DCBA      ; For an uninterrupted +1 write, the difference is positive.
80:DCAA  16  16   LDA $1E60
80:DCAD  16  16   SEC
80:DCAE  16  16   SBC #$0020        ; Negative differences sample the upper strip instead.
80:DCB1  16  16   STA $02
80:DCB3  16  16   LDA #$0020
80:DCB6  16  16   STA $04
80:DCB8  16  16   BRA $80:DCC8
```

### 80:DCBA

Build the lower scan strip.

```asm
; Source    M   X   Instruction       Interpretation
80:DCBA  16  16   LDA $1E60
80:DCBD  16  16   CLC
80:DCBE  16  16   ADC #$00F0        ; Start the strip 240 pixels below current camera Y.
80:DCC1  16  16   STA $02
80:DCC3  16  16   LDA #$0020
80:DCC6  16  16   STA $04           ; Use height 32 even for a one-pixel step.
80:DCC8  16  16   LDA $1E5D
80:DCCB  16  16   SEC
80:DCCC  16  16   SBC #$0020
80:DCCF  16  16   STA $00
80:DCD1  16  16   LDA #$000A
80:DCD4  16  16   STA $06
80:DCD6  16  16   JSR $DCE9         ; Begin at camera X minus 32 and call the strip scan.
```

### 80:897E

One concrete main-loop consumer of the sign of $1F36.

```asm
; Source    M   X   Instruction       Interpretation
80:897E   8   8   JSR $CE73         ; Call the object update before the proximity and camera-related passes.
80:8981   8   8   JSR $DC50
80:8984   8   8   JSR $D25A
80:8987   8   8   LDA $1F36
80:898A   8   8   BPL $80:8993      ; Only a negative completion byte enters the advance path.
80:898C   8   8   JSR $8653
80:898F   8   8   INC $3A           ; Two increments advance the script state by two. This consumer is conditional on the outer script reaching it.
80:8991   8   8   INC $3A
80:8993   8   8   RTS
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-gator-scroll.md`

## Open questions

- The static event and code do not establish the live camera trajectory or duration. Capture the slot status and $1F28 together with $1F3F, $1F36, $1E60 and $1E7C across the object and camera passes.
- The adjacent type 1 event has no demonstrated ownership link to this controller. Runtime activation order and the ultimate consumer of the completion signal on this route remain unverified.
