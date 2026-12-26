# X3 — Map inspection, optional setup, display bridge and label queue

X3 USA, $03:874C at headerless file offset $01874C. Direct invocation at $03:874C distinguishes two setup paths. Both create a record at $1E18, run the display bridge with D zero and wait for external signals. Nine phase entries select labels, point inspection and two row views. The short bridge calls the real display pass and copied WRAM vector. The test supplies idle Cx4 status. The CPU outputs do not establish any coprocessor result.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E18, inspection state | +$01 | 1 | Even dispatch offset. | `03:87B1` |
| DBR $06 | $A5F2 | 6 | ASCII POS X. The two pointer bytes are loaded separately. | `03:8802`, `03:8806`, `03:8A92` |
| DBR $06 | $A5F8 | 6 | ASCII POS Y. The two pointer bytes are loaded separately. | `03:881C`, `03:8820`, `03:8A92` |
| DBR $06 | $A5FE | 11 | ASCII CH CELL NO. The two pointer bytes are loaded separately. | `03:8836`, `03:883A`, `03:8A92` |
| DBR $06 | $A609 | 8 | ASCII CELL NO. The two pointer bytes are loaded separately. | `03:8850`, `03:8854`, `03:8A92` |
| DBR $06 | $A611 | 8 | ASCII HIT  NO. The two pointer bytes are loaded separately. | `03:886A`, `03:886E`, `03:8A92` |
| D = $1E18, inspection state | +$00 | 2 | Active byte and phase. | `03:8760`, `03:8768`, `03:87EF` |
| D = $1E18, inspection state | +$04 | 2 | Inspection X. | `03:876D` |
| D = $1E18, inspection state | +$07 | 2 | Inspection Y. | `03:8774` |
| D = $1E18, inspection state | +$0E | 2 | Saved display masks. | `03:8791`, `03:8796`, `03:87C2`, `03:87C7` |
| D = $1E18, inspection state | +$10 | 2 | Initial X copy. | `03:876F` |
| D = $1E18, inspection state | +$12 | 2 | Initial Y copy. | `03:8776` |
| D = $1E18, inspection state | +$14 | 2 | Selected map. | `03:8764` |
| D = $1E18, inspection state | +$16 | 3 | Long material pointer. | `03:877B`, `03:8787` |
| D = $1E18, inspection state | +$19 | 2 | Short label pointer in DBR $06. | `03:8802`, `03:8806`, `03:8A92` |
| D = $1E18, inspection state | +$1F | 2 | Cursor X and Y. | `03:8780` |
| D = $1E18, inspection state | +$21 | 2 | Sampled map. | `03:8766` |
| Low WRAM | $1E5D | 2 | Camera X. | `03:876A` |
| Low WRAM | $1E60 | 2 | Camera Y. | `03:8771` |
| Low WRAM | $09C2 | 3 | Active material table. | `03:8778`, `03:8784` |
| Low WRAM | $09CE | 1 | External frame signal. | `03:87A9`, `03:87AC`, `03:87CD`, `03:87D0` |
| Low WRAM | $00A3 | 1 | Request byte. | `03:878B`, `03:87D7` |
| Low WRAM | $00A5 | 1 | Inline cursor. | `03:8A71`, `03:8AA4` |
| Low WRAM | $00A8 | 1 | Initial skip bit and exit mask. | `03:874C`, `03:87B9` |
| Low WRAM | $00AC | 1 | Cycle mask. | `03:8C25` |
| Low WRAM | $00C1 | 2 | Active display masks. | `03:878E`, `03:8793`, `03:879A`, `03:879D`, `03:87C4`, `03:87C9`, `03:8C2C`, `03:8C34` |
| Low WRAM | $0000 | 2 | Label destination. | `03:87F3`, `03:87F8`, `03:8A79`, `03:8A7F` |
| Low WRAM | $0002 | 1 | Count in characters. | `03:87FD`, `03:8A85`, `03:8A9F` |
| I/O | $2105 | 1 | BGMODE write. | `03:87A2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:87DB` | `ED 87` | `03` | `03:87ED` | `03:87B3` | Offset $00. Queue labels. |
| `03:87DD` | `74 88` | `03` | `03:8874` | `03:87B3` | Offset $02. Viewport, point and cursor. |
| `03:87DF` | `C1 88` | `03` | `03:88C1` | `03:87B3` | Offset $04. Start map rows. |
| `03:87E1` | `2C 89` | `03` | `03:892C` | `03:87B3` | Offset $06. Publish map IDs. |
| `03:87E3` | `16 89` | `03` | `03:8916` | `03:87B3` | Offset $08. Wait after map rows. |
| `03:87E5` | `C1 88` | `03` | `03:88C1` | `03:87B3` | Offset $0A. Start material rows. |
| `03:87E7` | `D8 89` | `03` | `03:89D8` | `03:87B3` | Offset $0C. Publish material IDs. |
| `03:87E9` | `16 89` | `03` | `03:8916` | `03:87B3` | Offset $0E. Wait after material rows. |
| `03:87EB` | `ED 87` | `03` | `03:87ED` | `03:87B3` | Offset $10. Restore labels. |
| `03:8756` | `5B 80 01` | encoded | `01:805B` | `03:8755` | Use the shared service from x3-service-04b6d6. |
| `03:87A6` | `5E D7 00` | encoded | `00:D75E` | `03:87A5` | Call the D-zero display wrapper. |
| `00:D764` | `59 DD` | `00` | `00:DD59` | `00:D763` | Short bridge to $03:8DA0. |
| `03:87B7` | `25 8C` | `03` | `03:8C25` | `03:87B6` | Apply the optional display cycle. |
| `03:8809` | `71 8A` | `03` | `03:8A71` | `03:8808` | Append inline record. |
| `03:8823` | `71 8A` | `03` | `03:8A71` | `03:8822` | Append inline record. |
| `03:883D` | `71 8A` | `03` | `03:8A71` | `03:883C` | Append inline record. |
| `03:8857` | `71 8A` | `03` | `03:8A71` | `03:8856` | Append inline record. |
| `03:8871` | `71 8A` | `03` | `03:8A71` | `03:8870` | Append inline record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:874C

Start with M8/X8 and DBR $06. The previous routine ends in RTL at $03:874B. No ordinary gameplay entry is established.

```asm
; Source    M   X   Instruction       Interpretation
03:874C   8   8   LDA $00A8         ; Read the same input byte used to leave.
03:874F   8   8   BIT #$10
03:8751   8   8   BNE $03:8759      ; Bit four skips only the initial resource call.
03:8753   8   8   LDY #$12          ; Y = $12.
03:8755   8   8   JSL $01805B       ; Use the shared service from x3-service-04b6d6.
```

### 03:8759

The viewport setup in x3-shared-00b87b continues here through material and cursor initialization. The point at +$1B/1D is left alone.

```asm
; Source    M   X   Instruction       Interpretation
03:8759   8   8   REP #$20
03:875B  16   8   PHD               ; Keep the calling D on the stack throughout the loop.
03:875C  16   8   LDA #$1E18
03:875F  16   8   TCD               ; D = $1E18.
03:8760  16   8   STZ $00           ; Reset active flag and phase together.
03:8762  16   8   STZ $02
03:8764  16   8   STZ $14           ; Clear selection.
03:8766  16   8   STZ $21           ; Clear last map sample.
03:8768  16   8   INC $00           ; Activate, with phase zero.
03:876A  16   8   LDA $1E5D
03:876D  16   8   STA $04           ; Initial viewport X.
03:876F  16   8   STA $10           ; Save another copy.
03:8771  16   8   LDA $1E60
03:8774  16   8   STA $07           ; Initial viewport Y.
03:8776  16   8   STA $12           ; Save another copy.
03:8778  16   8   LDA $09C2
03:877B  16   8   STA $16           ; Low word of the current material table.
03:877D  16   8   LDA #$7080
03:8780  16   8   STA $1F           ; Cursor X = 128, Y = 112.
03:8782  16   8   SEP #$30
03:8784   8   8   LDA $09C4
03:8787   8   8   STA $18           ; Complete the long material pointer after narrowing.
```

### 03:8789

Select the display mode, issue a single display pass and wait. Two more bytes remain on the stack while waiting.

```asm
; Source    M   X   Instruction       Interpretation
03:8789   8   8   LDA #$04
03:878B   8   8   STA $00A3         ; Request four.
03:878E   8   8   LDA $00C1
03:8791   8   8   STA $0E           ; Keep both prior masks.
03:8793   8   8   LDA $00C2
03:8796   8   8   STA $0F
03:8798   8   8   LDA #$17
03:879A   8   8   STA $00C1         ; Install $17 and clear the second byte.
03:879D   8   8   STZ $00C2
03:87A0   8   8   LDA #$09
03:87A2   8   8   STA $2105         ; Write $09 to BGMODE.
03:87A5   8   8   JSL $00D75E       ; Call the D-zero display wrapper.
03:87A9   8   8   STZ $09CE         ; Clear the latch before every visit.
03:87AC   8   8   LDA $09CE
03:87AF   8   8   BEQ $03:87AC      ; Wait until an external writer sets it.
```

### 00:D75E

Program bank zero. x3-shared-00dd55 explains the call from $00:DD59 into $03:8DA0 and x3-service-7e26a0 covers the copied entry used by this display pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D75E   8   8   PHD               ; Save mode D.
00:D75F   8   8   PEA $0000         ; Push literal zero.
00:D762   8   8   PLD               ; Install D = 0 for the common display pass.
00:D763   8   8   JSR $DD59         ; Short bridge to $03:8DA0.
00:D766   8   8   PLD               ; Restore the inspection direct page.
00:D767   8   8   RTL
```

### 03:87B1

One signaled update with D at $1E18, DBR $06, M8/X8 and binary mode. The camera study x3-shared-00b87b identifies the same phase-two entry.

```asm
; Source    M   X   Instruction       Interpretation
03:87B1   8   8   LDX $01           ; Even byte offset.
03:87B3   8   8   JSR ($87DB,X)     ; Short call through program bank $03. No bounds check.
```

### 03:87B6

All short phase calls return here. Exit restores both saved bytes and D before the second wait.

```asm
; Source    M   X   Instruction       Interpretation
03:87B6   8   8   JSR $8C25         ; Apply the optional display cycle.
03:87B9   8   8   LDA $00A8
03:87BC   8   8   AND #$70          ; Only bits four through six matter.
03:87BE   8   8   CMP #$70
03:87C0   8   8   BNE $03:87A9      ; All three must be set to leave.
03:87C2   8   8   LDA $0E
03:87C4   8   8   STA $00C1         ; Restore first mask.
03:87C7   8   8   LDA $0F
03:87C9   8   8   STA $00C2         ; Restore second mask.
03:87CC   8   8   PLD               ; Recover caller D.
```

### 03:87CD

Fresh signal at the end.

```asm
; Source    M   X   Instruction       Interpretation
03:87CD   8   8   STZ $09CE         ; Clear the latch even if the previous signal is still high.
03:87D0   8   8   LDA $09CE
03:87D3   8   8   BEQ $03:87D0      ; No timeout.
03:87D5   8   8   LDA #$04
03:87D7   8   8   STA $00A3         ; Issue request four again.
03:87DA   8   8   RTL               ; Return long. No BGMODE restore here.
```

### 03:8C25

Optional mask cycle after the selected phase runs.

```asm
; Source    M   X   Instruction       Interpretation
03:8C25   8   8   LDA $00AC
03:8C28   8   8   AND #$80          ; Test $00AC bit seven.
03:8C2A   8   8   BEQ $03:8C37
03:8C2C   8   8   LDA $00C1
03:8C2F   8   8   INC A             ; Increment before masking.
03:8C30   8   8   AND #$13          ; Retain bit four and the low pair.
03:8C32   8   8   ORA #$04
03:8C34   8   8   STA $00C1         ; $17 cycles to $14, $15, $16 and $17.
03:8C37   8   8   RTS
```

### 03:87ED

Offsets zero and $10 both lead to the same five labels.

```asm
; Source    M   X   Instruction       Interpretation
03:87ED   8   8   LDA #$02
03:87EF   8   8   STA $01           ; Set phase two before queueing.
```

### 03:87F1

Label POS X.

```asm
; Source    M   X   Instruction       Interpretation
03:87F1   8   8   LDA #$44          ; Destination word $0844 split across two byte loads.
03:87F3   8   8   STA $0000
03:87F6   8   8   LDA #$08
03:87F8   8   8   STA $0001
03:87FB   8   8   LDA #$06          ; Character count 6.
03:87FD   8   8   STA $0002
03:8800   8   8   LDA #$F2          ; Low byte of $06:A5F2.
03:8802   8   8   STA $19
03:8804   8   8   LDA #$A5          ; High byte of the same short pointer.
03:8806   8   8   STA $1A
03:8808   8   8   JSR $8A71         ; Append inline record.
```

### 03:880B

Label POS Y.

```asm
; Source    M   X   Instruction       Interpretation
03:880B   8   8   LDA #$64          ; Destination word $0864 split across two byte loads.
03:880D   8   8   STA $0000
03:8810   8   8   LDA #$08
03:8812   8   8   STA $0001
03:8815   8   8   LDA #$06          ; Character count 6.
03:8817   8   8   STA $0002
03:881A   8   8   LDA #$F8          ; Low byte of $06:A5F8.
03:881C   8   8   STA $19
03:881E   8   8   LDA #$A5          ; High byte of the same short pointer.
03:8820   8   8   STA $1A
03:8822   8   8   JSR $8A71         ; Append inline record.
```

### 03:8825

Label CH CELL NO.

```asm
; Source    M   X   Instruction       Interpretation
03:8825   8   8   LDA #$84          ; Destination word $0884 split across two byte loads.
03:8827   8   8   STA $0000
03:882A   8   8   LDA #$08
03:882C   8   8   STA $0001
03:882F   8   8   LDA #$0B          ; Character count 11.
03:8831   8   8   STA $0002
03:8834   8   8   LDA #$FE          ; Low byte of $06:A5FE.
03:8836   8   8   STA $19
03:8838   8   8   LDA #$A5          ; High byte of the same short pointer.
03:883A   8   8   STA $1A
03:883C   8   8   JSR $8A71         ; Append inline record.
```

### 03:883F

Label CELL NO.

```asm
; Source    M   X   Instruction       Interpretation
03:883F   8   8   LDA #$4F          ; Destination word $084F split across two byte loads.
03:8841   8   8   STA $0000
03:8844   8   8   LDA #$08
03:8846   8   8   STA $0001
03:8849   8   8   LDA #$08          ; Character count 8.
03:884B   8   8   STA $0002
03:884E   8   8   LDA #$09          ; Low byte of $06:A609.
03:8850   8   8   STA $19
03:8852   8   8   LDA #$A6          ; High byte of the same short pointer.
03:8854   8   8   STA $1A
03:8856   8   8   JSR $8A71         ; Append inline record.
```

### 03:8859

Label HIT  NO.

```asm
; Source    M   X   Instruction       Interpretation
03:8859   8   8   LDA #$6F          ; Destination word $086F split across two byte loads.
03:885B   8   8   STA $0000
03:885E   8   8   LDA #$08
03:8860   8   8   STA $0001
03:8863   8   8   LDA #$08          ; Character count 8.
03:8865   8   8   STA $0002
03:8868   8   8   LDA #$11          ; Low byte of $06:A611.
03:886A   8   8   STA $19
03:886C   8   8   LDA #$A6          ; High byte of the same short pointer.
03:886E   8   8   STA $1A
03:8870   8   8   JSR $8A71         ; Append inline record.
```

### 03:8873

Label phase complete.

```asm
; Source    M   X   Instruction       Interpretation
03:8873   8   8   RTS               ; Return to the common mask cycle.
```

### 03:8A71

Inline data at $0600. Each X increment wraps separately in eight bits. x3-shared-00d415 documents the corresponding reader at $7E:227F.

```asm
; Source    M   X   Instruction       Interpretation
03:8A71   8   8   LDX $00A5         ; Existing byte cursor.
03:8A74   8   8   LDA #$80
03:8A76   8   8   STA $0600,X       ; Control $80.
03:8A79   8   8   LDA $0000
03:8A7C   8   8   STA $0601,X       ; Destination low byte.
03:8A7F   8   8   LDA $0001
03:8A82   8   8   STA $0602,X       ; Destination high byte.
03:8A85   8   8   LDA $0002
03:8A88   8   8   ASL A             ; Double character count for payload bytes.
03:8A89   8   8   STA $0603,X
03:8A8C   8   8   INX
03:8A8D   8   8   INX
03:8A8E   8   8   INX
03:8A8F   8   8   INX
03:8A90   8   8   LDY #$00          ; Start at character zero.
03:8A92   8   8   LDA ($19),Y       ; Read one character through D+$19 and DBR $06.
03:8A94   8   8   STA $0600,X
03:8A97   8   8   LDA #$20
03:8A99   8   8   STA $0601,X       ; Attribute $20.
03:8A9C   8   8   INX
03:8A9D   8   8   INX
03:8A9E   8   8   INY
03:8A9F   8   8   CPY $0002         ; Compare characters consumed.
03:8AA2   8   8   BNE $03:8A92
03:8AA4   8   8   STX $00A5         ; Publish the byte cursor.
03:8AA7   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00b87b.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/World/Layout.cs`
- `XSharp/Engine/World/Map.cs`
- `tools/parity/native_layouts.py`
- `docs/parity/native-code/x1/x1-shared-848373.md`
- `tools/parity/test_x1_map_inspector.py`
- `tools/parity/test_native_relocation.py`
- `tools/parity/test_x3_map_inspector.py`

## Open questions

- Regression case. Enter with D = $0D18 and masks $A7/$B6, testing $00A8 equal to zero or $10. Both call $00:D75E then $00:DD59 and $03:8DA0. With idle status the original vector at $7E:26A0 executes and returns. A $60 input keeps the loop active. $F0 restores D and the saved masks but another signal is required for RTL.
- Starting at a zero cursor, the five labels occupy 98 bytes. The relocated reader issues five channel-zero requests with payload lengths 12, 12, 22, 16 and 16, then clears $00A5. The tests run the queue reader directly with D and DBR zero. DMA and interrupts are not simulated.
- X1 $84:833D starts at the resource call setup corresponding to X3 $03:8753. x1-shared-848373 and test_x1_map_inspector confirm identical text in all three revisions. In X3 the third string crosses $06:A5FF into $06:A600. No X2 controller is inferred from the shared text.
- BaseEngine's D1 and D3 toggles concern hitboxes and bounds. There is no verified managed counterpart for this nine-phase mode. No explicit 24-bit pointer to $03:874C or its high mirror was found in the pinned image. Find a caller, confirm the external signal and capture the actual device state before making a reachability claim.
