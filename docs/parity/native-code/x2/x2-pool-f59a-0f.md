# X2 — Stage 03 paired overlap gates and three-step map changes

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The only two type zero ID $0F rows are Bubble Crab stage events 113 and 125. This controller uses two distinct player overlap rectangles. The first hit schedules three operations at Y 1400, 1384 and 1368. Only a subsequent overlap with the second rectangle schedules the reverse order with a different map command. No separation edge or timeout is required. With successful overlap on visit zero, the earliest first series is visits 2, 10 and 18. A second hit on visit 19 gives visits 21, 29 and 37 for the return series and visit 38 for release. Counts are controller visits, independent of frame pacing. The two map records are indexed by stage and selector in bank $04.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ROM bank $04 | $DE2A | 2 | The fourth stage word is $0060. Add twice the selector and use the result as a byte index from $DE24 to read a bank $04 pointer. | `2A:A82F`, `2A:A833` |
| ROM bank $04 | $E2E1 and $E2EA | 9 | Each command has header one, a single $82 run, zero X and Y adjustments, a relative payload word and a zero terminator. Relative offsets $36 and $2F resolve to $04:E317 and $04:E319 respectively. | `2A:A847`, `2A:A873`, `2A:A896`, `2A:A89F`, `2A:A8A8` |
| WRAM map buffer | $7E2800 + X | 2 | The selected foreground command commits one word at the mapped coordinate. Both operations use the same three world positions in opposite orders. | `2A:A8B3`, `2A:A8C2`, `2A:A8C4` |
| Scenery slot at $1518 + n * $30 | +$01 | 1 | Lifecycle offset zero initializes, two runs, four releases. A transition to four still completes the sixth request. | `2A:EECD`, `2A:EEDA`, `2A:EF8A` |
| Scenery slot at $1518 + n * $30 | +$02 | 1 | Byte offset into four words. Zero tests rectangle A, two requests selector nine, four tests rectangle B, six requests selector ten. | `2A:EEE5`, `2A:EF01`, `2A:EF26`, `2A:EF6A` |
| Scenery slot at $1518 + n * $30 | +$03 | 1 | One-time latch. Cleared when the third request advances to the second wait. Never tests a leave-and-reenter edge. | `2A:EF0D`, `2A:EF11`, `2A:EF28`, `2A:EF71` |
| Scenery slot at $1518 + n * $30 | +$05 | 2 | Integer anchor X. Both passes submit the same X. The overlap service applies the horizontal center offset separately. | `80:CFF3`, `2A:EF36`, `2A:EF98` |
| Scenery slot at $1518 + n * $30 | +$08 | 2 | Integer anchor Y. The request selector and step index choose an operation and a signed distance from this anchor. | `80:CFF7`, `2A:EF4C`, `2A:EFAE` |
| Scenery slot at $1518 + n * $30 | +$0A | 1 | Unscaled type zero ID $0F selects word $F5B8. The bank $80 wrapper is at $F617. | `80:D001`, `80:D005` |
| Scenery slot at $1518 + n * $30 | +$20 | 2 | Data bank rectangle offset. Initially $E68B, switched to $E68F on first overlap before the first request. Two word values stored directly into this slot. | `2A:EEE1`, `2A:EF08`, `2A:EEF7`, `2A:EF60` |
| Scenery slot at $1518 + n * $30 | +$26 | 1 | Delay in controller visits. After a successful overlap the next visit seeds one. Requests follow at visits two, ten and eighteen relative to that overlap. | `2A:EF19`, `2A:EF1C`, `2A:EF2C`, `2A:EF79`, `2A:EF7C`, `2A:EF8E` |
| Scenery slot at $1518 + n * $30 | +$27 | 1 | Index sequence 2, 1, 0 then 0, 1, 2. The second sequence wraps $FF through zero before its first read. | `2A:EF15`, `2A:EF20`, `2A:EF3B`, `2A:EF75`, `2A:EF80`, `2A:EF9D` |
| ROM data bank $06 | $E68B | 4 | Signed center offset (-16,0) with half extents (8,20). Horizontal offset changes sign when +$11 bit six is set. | `2A:EEDE`, `2A:EEF7` |
| ROM data bank $06 | $E68F | 4 | Signed center offset (+80,0) with the same extents. Nonmirrored center moves 96 pixels to the right of the first center. | `2A:EF05`, `2A:EF60` |
| ROM data bank $06 | $E693 | 3 | Three signed bytes -16, zero and +16. Word reads are masked to the low byte. Selector nine visits Y 1400, 1384, 1368. Selector ten reverses that order. | `2A:EF3D`, `2A:EF40`, `2A:EF9F`, `2A:EFA2` |
| Low memory | $002C | 4 | Word pair of X and Y for the stage writer. The player overlap result gates each three-request pass independently. | `2A:EF38`, `2A:EF4E`, `2A:EF9A`, `2A:EFB0` |
| Bank $29 stage $03 event stream | $E150 and $E1A8 | 7 | Two distinct seven-byte type zero records. Indices 113 and 125 both have ID $0F, parameter zero and Y 1384. Their low thirteen X bits give 2984 and 3224, with bit fifteen ending each group. | `80:D001`, `2A:EF36`, `2A:EF4C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5B8` | `17 F6` | `80` | `80:F617` | `80:D005` | Program-bank word at $F59A plus twice ID $0F. Dispatch at $80D005 uses the $80 mirror. |
| `2A:EED2` | `D8 EE` | `2A` | `2A:EED8` | `2A:EECF` | Byte offset $00. Set up and fall through to the first overlap test. |
| `2A:EED4` | `E5 EE` | `2A` | `2A:EEE5` | `2A:EECF` | Byte offset $02. Select a phase. |
| `2A:EED6` | `BD EF` | `2A` | `2A:EFBD` | `2A:EECF` | Byte offset $04. Release on the visit following the last request. |
| `2A:EEEA` | `F2 EE` | `2A` | `2A:EEF2` | `2A:EEE7` | Byte offset $00. Wait for the first player overlap. |
| `2A:EEEC` | `0D EF` | `2A` | `2A:EF0D` | `2A:EEE7` | Byte offset $02. Arm the first pass once. |
| `2A:EEEE` | `5B EF` | `2A` | `2A:EF5B` | `2A:EEE7` | Byte offset $04. Wait for the second player overlap. |
| `2A:EEF0` | `6D EF` | `2A` | `2A:EF6D` | `2A:EEE7` | Byte offset $06. Arm the return pass once. |
| `2A:EEDF` | `8B E6` | `06` | `06:E68B` | `2A:EEDE` | Immediate word used as the first rectangle pointer under DBR $06. |
| `2A:EF06` | `8F E6` | `06` | `06:E68F` | `2A:EF05` | Immediate word used as the second rectangle pointer under DBR $06. |
| `2A:EF3E` | `93 E6` | `06` | `06:E693` | `2A:EF3D` | Indexed absolute base of the signed Y displacements, descending index order. |
| `2A:EFA0` | `93 E6` | `06` | `06:E693` | `2A:EF9F` | Same base, ascending index order. |
| `04:DE96` | `E1 E2` | `04` | `04:E2E1` | `2A:A833` | Stage $03 offset $60 plus selector nine doubled at directory base $DE24. |
| `04:DE98` | `EA E2` | `04` | `04:E2EA` | `2A:A833` | Stage $03 offset $60 plus selector ten doubled at directory base $DE24. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Save previous coordinates and dispatch type 0. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Shared helper. |
| `80:F618` | `CD EE 2A` | encoded | `2A:EECD` | `80:F617` | Select the scenery lifecycle. |
| `2A:EF55` | `11 A8 2A` | encoded | `2A:A811` | `2A:EF54` | Resolve the stage-relative command under bank $04. |
| `2A:EFB7` | `11 A8 2A` | encoded | `2A:A811` | `2A:EFB6` | Resolve the stage-relative command under bank $04. |
| `2A:EFBE` | `5C DB 00` | encoded | `00:DB5C` | `2A:EFBD` | Clear this slot without releasing the event marker. |
| `2A:A84C` | `EB A8` | `2A` | `2A:A8EB` | `2A:A84B` | Restore the caller context. |
| `2A:A8E9` | `67 A8` | `2A` | `2A:A867` | `2A:A8E8` | Shared helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA1

Scan sixteen type zero slots.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518
80:CFA6  16   8   TCD               ; Set direct page to the selected slot.
80:CFA7  16   8   SEP #$30          ; Normalize A and indexes to eight bits.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip inactive entries.
80:CFAD   8   8   JSR $CFF1         ; Call the snapshot and dispatch path.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; Nonzero $1F28 diverts to the alternate stride path.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Advance by $30 bytes.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Repeat below the exclusive boundary $1818.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFC3

Scan type zero in the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; Skip an inactive slot.
80:CFCF   8   8   BPL $80:CFD6      ; Positive entries take the status-only path.
80:CFD1   8   8   JSR $CFFB         ; A negative active byte dispatches at $CFFB without taking a new snapshot.
80:CFD4   8   8   BRA $80:CFDE
```

### 80:CFDE

Select the next iteration on the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; When the mode clears, return to the ordinary loop test.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030
80:CFE9  16   8   CMP #$1818
80:CFEC  16   8   BCC $80:CFC8      ; Otherwise repeat the alternate scan below $1818.
80:CFEE  16   8   SEP #$30
80:CFF0   8   8   RTS
```

### 80:CFF1

Save previous coordinates and dispatch type 0.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save integer X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Save integer Y.
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:D001   8   8   LDA $0A           ; Read ID at +$0A and double it as a byte index.
80:D003   8   8   ASL A
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Jump through a word in the program bank. The $80 mirror is used here.
```

### 80:F617

Family table $F59A, ID $0F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F617   8   8   JSL $2AEECD       ; Long call into bank $2A.
80:F61B   8   8   RTS               ; Return to the scanner via its original near call.
```

### 2A:EECD

Select the scenery lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
2A:EECD   8   8   LDX $01
2A:EECF   8   8   JMP ($EED2,X)     ; +$01 is already a byte offset into three bank $2A words.
```

### 2A:EED8

Set up and fall through to the first overlap test.

```asm
; Source    M   X   Instruction       Interpretation
2A:EED8   8   8   LDA #$02
2A:EEDA   8   8   STA $01           ; Select lifecycle two.
2A:EEDC   8   8   REP #$20
2A:EEDE  16   8   LDA #$E68B
2A:EEE1  16   8   STA $20           ; Install the first rectangle reference as a word.
2A:EEE3  16   8   SEP #$20
```

### 2A:EEE5

Select a phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:EEE5   8   8   LDX $02
2A:EEE7   8   8   JMP ($EEEA,X)     ; +$02 selects wait, descending index order, second wait or ascending index order.
```

### 2A:EEF2

Wait for the first player overlap.

```asm
; Source    M   X   Instruction       Interpretation
2A:EEF2   8   8   REP #$10
2A:EEF4   8  16   LDX #$09D8        ; Supply the player slot in 16-bit X.
2A:EEF7   8  16   JSL $08D865       ; Test the rectangle via the shared overlap service.
2A:EEFB   8  16   SEP #$10
2A:EEFD   8   8   BCC $2A:EF0C      ; Clear carry returns without changing the phase.
2A:EEFF   8   8   LDA #$02
2A:EF01   8   8   STA $02           ; Advance to phase two.
2A:EF03   8   8   REP #$20
2A:EF05  16   8   LDA #$E68F
2A:EF08  16   8   STA $20           ; Replace the rectangle immediately for the later test.
2A:EF0A  16   8   SEP #$20
2A:EF0C   8   8   RTL
```

### 2A:EF0D

Arm the first pass once.

```asm
; Source    M   X   Instruction       Interpretation
2A:EF0D   8   8   LDX $03
2A:EF0F   8   8   BNE $2A:EF1C      ; Nonzero +$03 skips the initial seed.
2A:EF11   8   8   INC $03           ; Latch this phase.
2A:EF13   8   8   LDA #$03
2A:EF15   8   8   STA $27           ; Seed three, decremented before each use.
2A:EF17   8   8   LDA #$01
2A:EF19   8   8   STA $26           ; Start with a one-visit delay.
2A:EF1B   8   8   RTL
```

### 2A:EF1C

Submit three requests in descending index order.

```asm
; Source    M   X   Instruction       Interpretation
2A:EF1C   8   8   DEC $26
2A:EF1E   8   8   BNE $2A:EF5A      ; Wait while +$26 is nonzero after decrement.
2A:EF20   8   8   DEC $27           ; Decrement the index to 2, 1, then 0.
2A:EF22   8   8   BNE $2A:EF2A      ; Only the last request changes the phase.
2A:EF24   8   8   LDA #$04
2A:EF26   8   8   STA $02           ; Select the second wait before issuing the last request.
2A:EF28   8   8   STZ $03           ; Rearm the latch.
2A:EF2A   8   8   LDA #$08
2A:EF2C   8   8   STA $26           ; Reload eight even on the final request.
2A:EF2E   8   8   LDA #$0C
2A:EF30   8   8   JSL $00851E       ; Issue the common notification before writing coordinates.
2A:EF34   8   8   REP #$20
2A:EF36  16   8   LDA $05
2A:EF38  16   8   STA $002C         ; Use integer X unchanged.
2A:EF3B  16   8   LDX $27
2A:EF3D  16   8   LDA $E693,X       ; Load the offset at a one-byte stride.
2A:EF40  16   8   AND #$00FF        ; Discard the neighboring byte.
2A:EF43  16   8   BIT #$0080
2A:EF46  16   8   BEQ $2A:EF4B
2A:EF48  16   8   ORA #$FF00        ; Sign-extend a negative low byte.
2A:EF4B  16   8   CLC
2A:EF4C  16   8   ADC $08
2A:EF4E  16   8   STA $002E         ; Submit integer Y plus the signed offset.
2A:EF51  16   8   LDA #$0009
2A:EF54  16   8   JSL $2AA811       ; Call the shared writer with selector nine.
2A:EF58  16   8   SEP #$20
2A:EF5A   8   8   RTL
```

### 2A:EF5B

Wait for the second player overlap.

```asm
; Source    M   X   Instruction       Interpretation
2A:EF5B   8   8   REP #$10
2A:EF5D   8  16   LDX #$09D8
2A:EF60   8  16   JSL $08D865       ; The same service now sees the second rectangle.
2A:EF64   8  16   SEP #$10
2A:EF66   8   8   BCC $2A:EF6C      ; A miss returns in phase four.
2A:EF68   8   8   LDA #$06
2A:EF6A   8   8   STA $02           ; A hit selects phase six without executing its seed yet.
2A:EF6C   8   8   RTL
```

### 2A:EF6D

Arm the return pass once.

```asm
; Source    M   X   Instruction       Interpretation
2A:EF6D   8   8   LDX $03
2A:EF6F   8   8   BNE $2A:EF7C      ; Repeated visits go straight to the timer.
2A:EF71   8   8   INC $03
2A:EF73   8   8   LDA #$FF
2A:EF75   8   8   STA $27           ; Seed $FF so increment wraps to zero on the first request.
2A:EF77   8   8   LDA #$01
2A:EF79   8   8   STA $26           ; Again delay one visit.
2A:EF7B   8   8   RTL
```

### 2A:EF7C

Submit the matching three requests in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
2A:EF7C   8   8   DEC $26
2A:EF7E   8   8   BNE $2A:EFBC      ; Wait until the decremented timer is zero.
2A:EF80   8   8   INC $27           ; Advance index to 0, 1, then 2.
2A:EF82   8   8   LDA $27
2A:EF84   8   8   CMP #$02
2A:EF86   8   8   BNE $2A:EF8C      ; Only index two requests release.
2A:EF88   8   8   LDA #$04
2A:EF8A   8   8   STA $01           ; Select lifecycle four but still issue the final write.
2A:EF8C   8   8   LDA #$08
2A:EF8E   8   8   STA $26           ; Reload eight.
2A:EF90   8   8   LDA #$0C
2A:EF92   8   8   JSL $00851E       ; Use the same notification for each request.
2A:EF96   8   8   REP #$20
2A:EF98  16   8   LDA $05
2A:EF9A  16   8   STA $002C         ; Submit the same integer X.
2A:EF9D  16   8   LDX $27
2A:EF9F  16   8   LDA $E693,X       ; Read the same offset table.
2A:EFA2  16   8   AND #$00FF
2A:EFA5  16   8   BIT #$0080
2A:EFA8  16   8   BEQ $2A:EFAD
2A:EFAA  16   8   ORA #$FF00        ; Sign-extend the low byte.
2A:EFAD  16   8   CLC
2A:EFAE  16   8   ADC $08
2A:EFB0  16   8   STA $002E         ; Store integer Y plus the offset.
2A:EFB3  16   8   LDA #$000A
2A:EFB6  16   8   JSL $2AA811       ; Call the shared writer with selector ten.
2A:EFBA  16   8   SEP #$20
2A:EFBC   8   8   RTL
```

### 2A:EFBD

Release on the visit following the last request.

```asm
; Source    M   X   Instruction       Interpretation
2A:EFBD   8   8   JML $00DB5C       ; Enter the slot-only release, skipping the linked-event reset at $00:DB4B.
```

### 00:DB5C

Clear this slot without releasing the event marker.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear activity and lifecycle together.
00:DB60  16   8   STZ $02           ; Clear phase and latch together.
00:DB62  16   8   STZ $0E           ; Clear status bytes. No +$0C dereference occurs here.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 2A:A811

Resolve the stage-relative command under bank $04.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP
2A:A812   8   8   SEP #$30          ; Reduce the selector to a byte, then double it for a word offset.
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Set the data bank to four.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Reset direct page to zero for scratch fields.
2A:A824   8   8   REP #$31
2A:A826  16  16   LDA $1FAD         ; Read the stage number.
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add the stage offset to twice the selector.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Load the command pointer at that combined offset.
2A:A836  16  16   STA $20           ; Store the command pointer in scratch, distinct from the actor rectangle.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)
2A:A849  16  16   BNE $2A:A84E      ; A nonempty header enters the command parser.
2A:A84B  16  16   JMP $A8EB
```

### 2A:A84E

Parse the command header and coordinate fields.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Both reviewed headers have low bit one. Keep the initial map selection.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA
2A:A85D  16  16   LDX #$7E00
2A:A860  16  16   STX $28
2A:A862  16  16   LDY #$0001        ; Begin at command offset one.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F        ; Mask out the upper flag of the run byte.
2A:A878  16  16   BEQ $2A:A8EB      ; Zero ends this command.
2A:A87A  16  16   LSR A             ; Shift to derive a count and a stride choice.
2A:A87B  16  16   BCC $2A:A886      ; Both $82 records retain a word stride of $20 in +$08.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Store the resulting count of one.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add the signed horizontal adjustment to caller X.
2A:A898  16  16   STA $00
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Add the signed vertical adjustment to caller Y.
2A:A8A1  16  16   STA $02
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Resolve the payload relative to the command base.
2A:A8AA  16  16   STA $24
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9
2A:A8B3  16  16   JSL $08CC28       ; The two records use the first coordinate mapping path.
2A:A8B7  16  16   BRA $2A:A8BD
```

### 2A:A8EB

Restore the caller context.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore the original DBR.
2A:A8EC  16  16   PLD               ; Restore the actor direct page.
2A:A8ED  16  16   PLP               ; Restore the incoming widths before the long return.
```

### 00:8036

Establish the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; The reset loop arrives with word A and indexes before setting byte widths.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Pull $06 as DBR. The controller inherits the ordinary data-bank convention.
```

### 80:CFD6

Alternate positive-slot path.

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E
80:CFD8   8   8   BPL $80:CFDE      ; Only a negative status byte invokes the helper.
80:CFDA   8   8   JSL $00D834       ; Bypass the ID controller entirely.
```

### 2A:A8BD

Commit one map word for each of these two commands.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Combine the mapped offset and map base.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Read one payload word.
2A:A8C4  16  16   STA $7E2800,X     ; Commit the map word to the bank $7E buffer.
2A:A8C8  16  16   JSR $A8EF
2A:A8CB  16  16   INC $24           ; Advance the payload pointer twice.
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010        ; Advance the selected axis by sixteen.
2A:A8D9  16  16   STA $00,X
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; The reviewed commands each consume one iteration.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8
2A:A8E5  16  16   JSR $A95A
2A:A8E8  16  16   JMP $A867         ; Return to the run header and read the zero terminator.
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-gator-scroll.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-actor-installer.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`

## Open questions

- Static review only. The placement tuples agree with the packaged level. Admission, player pose, mirror state, crossing order and simultaneous activation were not measured. The second rectangle can remain unoccupied indefinitely on these paths.
- The centered case assumes +$11 bit six is clear, yielding first and second X centers 2968 and 3064 for event 113, or 3208 and 3304 for event 125. Check both facing values and exact contact limits against the player descriptor. The rectangle offsets and signed request deltas use ordinary DBR $06.
- The command decoder is covered through its structure and coordinates. Final terrain, screen refresh, event rearming and any canonical object name remain unverified. No spawned child or per-request allocation test occurs at either call site.
