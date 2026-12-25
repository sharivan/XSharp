# X2 — Palette crossings and ordered partial row updates

On the local X2 US ROM, type 2 events $17 and $1A compare player X and Y respectively with the event marker. They change the palette only when the remembered side changes. The backward side selects the high nibble and equality belongs to the low-nibble side. The crossing call clears the extra directory displacement and visits just the chosen list, copying sixteen words per entry in order. Other rows retain their previous values in this pass. This differs from MMXCore.LoadPaletteDynamic rebuilding a palette cache through all selectors up to PalLoad. A static walk of stage IDs $00 through $0C using the LoadEvents layout found 26 markers of ID $17 and 32 of ID $1A. Both directions together select 56 distinct stage and selector pairs. The lists contain one to eight entries each. Stage $0B selector 2 demonstrates why the order of writes matters. No emulator trace was taken.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page, 16-byte record | +$00 | 1 | Active flag. Zero skips the record. The release word store clears this byte and the main state. | `00:D066`, `00:DB5E` |
| Type 2 direct page, 16-byte record | +$01 | 1 | Main state, expressed as byte offset 0 for initialization and 2 for active processing. | `01:FD24`, `01:FD3B`, `00:DB5E` |
| Type 2 direct page, 16-byte record | +$02 | 1 | Observed side. Offset 0 selects the nonnegative check and 2 the negative check. A forward crossing also clears +$03 because STZ uses a word. | `01:FD44`, `01:FD46`, `01:FD56`, `01:FD69`, `00:DB60` |
| Type 2 direct page, 16-byte record | +$05 | 2 | Integer X of the marker in pixels, compared with the player for event $17. Both event IDs use this coordinate for retention. | `01:FD85`, `00:D816` |
| Type 2 direct page, 16-byte record | +$08 | 2 | Integer Y of the marker in pixels, compared with the player for event $1A and used for vertical retention. | `01:FD85`, `00:D825` |
| Type 2 direct page, 16-byte record | +$0A | 1 | Event ID. It selects the outer handler and then the axis and directional subtable slots relative to ID $15. | `00:D06A`, `01:FD58`, `01:FD6B`, `01:FD77` |
| Type 2 direct page, 16-byte record | +$0B | 1 | High nibble selects the palette upon crossing to the negative side. Low nibble selects it upon crossing to the nonnegative side. The stage 0 marker at $29:D457 has ID $17, subtype $01 and integer position (4384, 640). | `01:FD88`, `01:FD8A`, `01:FDE8`, `01:FDEA` |
| Type 2 direct page, 16-byte record | +$0C | 2 | Optional offset of a byte in $7E WRAM that is cleared on release. Zero omits this write. | `00:DB4F`, `00:DB58` |
| Bank $06 | $F1B8 + (event ID - $15) | 1 | Coordinate displacement used for both the event and the player. The 16-bit read is narrowed by TAX with X8. | `01:FD7E`, `01:FD81`, `01:FD82`, `01:FD85` |
| Low WRAM | $1F1A | 1 | Palette selector written on each transition and read as the low byte of a word. The handler does not suppress repeated selector values. | `01:FDEC`, `00:B1DF`, `00:B1E2` |
| Low WRAM | $1FAD | 1 | Stage index. Doubling the masked byte addresses a word entry relative to bank $06 offset $9DD1. | `00:B1EB`, `00:B1EE`, `00:B1F1` |
| Bank $06, base $9DD1 | 2 * stage | 2 | Little-endian displacement to this stage's selector directory, in bytes from the base. Stage $0B gives $0088, locating its directory at $06:9E59. | `00:B1F3`, `00:B1F7` |
| Bank $06, base $9DD1 | stage displacement + 2 * selector | 2 | Byte displacement to the selected list, relative to the original base again. The crossing path adds no variant displacement. | `00:B1E7`, `00:B1F7`, `00:B1FA` |
| Palette list entry, 3-byte stride | +$00 | 2 | Source address in bank $05, or $FFFF to terminate the list. A valid entry reads exactly 32 source bytes. | `00:B1FE`, `00:B201`, `00:B206`, `00:B222` |
| Palette list entry, 3-byte stride | +$02 | 1 | Starting destination color index. In the 56 observed stage and selector pairs the starts are multiples of 16, ranging from 0 to 112. These are data observations, with no such guard in this loader. | `00:B20D`, `00:B210`, `00:B213`, `00:B224` |
| Global direct page, D = 0 | +$02 | 2 | Starts as the additional directory displacement, cleared for crossings. Reused as a descending word count initialized to 16 for each row. | `00:B1B5`, `00:B1E7`, `00:B21D`, `00:B22B` |
| Global direct page, D = 0 | +$10 | 2 | Source address used by short direct-page indirect indexed addressing. The active DBR supplies the bank. | `00:B206`, `00:B218`, `00:B222` |
| Low WRAM | $0300 + 2 * starting color index | 32 | One row of sixteen words. Stage $0B selector 2 writes color starts $20, $40, $60, $20, $30 in that order. The $05:E934 row replaces the earlier $05:FB2E row at $0340. The two $1A markers at $29:FC80 and $29:FC87 can select this list in opposite directions. | `00:B224`, `00:B227`, `00:B228`, `00:B234` |
| Low WRAM | $00A1 | 2 | Word incremented once at list termination while M16 is active. The later consumer is outside this review. | `00:B236` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F866` | `E9 F8` | `00` | `00:F8E9` | `00:D06E` | Type 2 word table at $00:F838, entry $17. X is twice the event ID. |
| `00:F86C` | `F8 F8` | `00` | `00:F8F8` | `00:D06E` | Entry $1A in the same table. |
| `00:F8EA` | `1F FD 01` | encoded | `01:FD1F` | `00:F8E9` | Long-call operand for the X-coordinate event. |
| `00:F8F9` | `1F FD 01` | encoded | `01:FD1F` | `00:F8F8` | Long-call operand for the Y-coordinate event. |
| `01:FD35` | `39 FD` | `01` | `01:FD39` | `01:FD26` | Initialization entry, indexed by main state 0. |
| `01:FD37` | `46 FD` | `01` | `01:FD46` | `01:FD26` | Active entry, indexed by main state 2. |
| `01:FD4B` | `4F FD` | `01` | `01:FD4F` | `01:FD48` | Previous nonnegative side, offset 0. |
| `01:FD4D` | `64 FD` | `01` | `01:FD64` | `01:FD48` | Previous negative side, offset 2. |
| `01:FD3E` | `77 FD` | `01` | `01:FD77` | `01:FD3D` | Initial side comparison using the shared axis table. |
| `01:FD95` | `DF FD` | `01` | `01:FDDF` | `01:FD60` | Backward word table, ID $17 at displacement 4. |
| `01:FD9B` | `DF FD` | `01` | `01:FDDF` | `01:FD60` | Backward word table, ID $1A at displacement 10 decimal. |
| `01:FDA7` | `E6 FD` | `01` | `01:FDE6` | `01:FD73` | Forward word table, ID $17 at displacement 4. |
| `01:FDAD` | `E6 FD` | `01` | `01:FDE6` | `01:FD73` | Forward word table, ID $1A at displacement 10 decimal. |
| `01:FDE2` | `88 FD` | `01` | `01:FD88` | `01:FDE1` | Extract the upper nibble in M8. |
| `01:FDF0` | `A8 B1 00` | encoded | `00:B1A8` | `01:FDEF` | Preserve the current event direct page around the palette load. |
| `00:B1AE` | `B2 B1` | `00` | `00:B1B2` | `00:B1AD` | Call the palette list reader with direct page zero. |
| `06:A11F` | `2E FB` | `05` | `05:FB2E` | `00:B1FE` | First source word for stage $0B selector 2. At $00:B218 the bank becomes $05 before $00:B222 reads it. Destination index $20. |
| `06:A128` | `34 E9` | `05` | `05:E934` | `00:B1FE` | Fourth source in the same list. It also targets index $20, replacing the first row. |
| `01:FD2A` | `13 D8 00` | encoded | `00:D813` | `01:FD29` | Check the camera after dispatch. |
| `01:FD30` | `4B DB 00` | encoded | `00:DB4B` | `01:FD2F` | Release an out-of-range slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the normal data bank after the startup word-copy loop.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Set both widths to eight bits before pushing the bank.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Pull $06 into DBR. The palette list reader restores this bank after every row.
```

### 00:D064

Regular type 2 slot pass with D at the current record. Widths shown on a repeated iteration.

```asm
; Source    M   X   Instruction       Interpretation
00:D064  16   8   SEP #$30          ; Force M8 and X8 for the event dispatch.
00:D066   8   8   LDA $00           ; Test the active byte of the current event.
00:D068   8   8   BEQ $00:D071      ; An empty slot bypasses the handler.
00:D06A   8   8   LDA $0A           ; Use the event number as an unsigned byte.
00:D06C   8   8   ASL A
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; Index the program-bank word table by twice the event number. The two palette cases have separate stubs.
```

### 00:F8E9

Type 2 event $17 stub.

```asm
; Source    M   X   Instruction       Interpretation
00:F8E9   8   8   JSL $01FD1F       ; Use the common line handler with the current direct page.
00:F8ED   8   8   RTS
```

### 00:F8F8

Type 2 event $1A stub.

```asm
; Source    M   X   Instruction       Interpretation
00:F8F8   8   8   JSL $01FD1F       ; Use the same handler. The axis comes from a table indexed by event ID.
00:F8FC   8   8   RTS
```

### 01:FD1F

Save status and dispatch the main state.

```asm
; Source    M   X   Instruction       Interpretation
01:FD1F   8   8   PHP
01:FD20   8   8   REP #$20          ; Enable word loads and subtraction for the coordinate test.
01:FD22  16   8   SEP #$10          ; Use byte indices even when loading a word from the event record.
01:FD24  16   8   LDX $01           ; State is already a byte offset into a word table.
01:FD26  16   8   JSR ($FD35,X)     ; Call initialization or the active side check. A palette change returns with M8, while no change leaves M16.
```

### 01:FD29

Test retention after processing the line. Entry widths describe the palette-changing path.

```asm
; Source    M   X   Instruction       Interpretation
01:FD29   8   8   JSL $00D813       ; Run the position test after the side check. Its first REP also accepts the unchanged M16 path.
01:FD2D   8   8   BCC $01:FD33      ; Carry clear keeps the record.
01:FD2F   8   8   JSL $00DB4B       ; Outside the window, release the record. This path reaches PLP with X16.
```

### 01:FD33

Restore saved status. Widths here show the release path.

```asm
; Source    M   X   Instruction       Interpretation
01:FD33   8  16   PLP               ; Restore the status saved on entry, including caller widths. The retained path has X8.
```

### 01:FD34

Return after restoring dispatcher status.

```asm
; Source    M   X   Instruction       Interpretation
01:FD34   8   8   RTL               ; Return to the selected bank-zero stub.
```

### 01:FD39

Initialize the main state and record a negative side when necessary.

```asm
; Source    M   X   Instruction       Interpretation
01:FD39  16   8   LDX #$02
01:FD3B  16   8   STX $01           ; Set the active state to byte offset 2.
01:FD3D  16   8   JSR $FD77         ; Read the side through the same comparison used for active updates.
01:FD40  16   8   BPL $01:FD46      ; If nonnegative, rely on a fresh zero side byte and proceed directly to its check.
01:FD42  16   8   LDX #$02
01:FD44  16   8   STX $02           ; On the negative side seed the latch with 2. The fall-through check sees the same position.
```

### 01:FD46

Choose the branch for the previously observed side.

```asm
; Source    M   X   Instruction       Interpretation
01:FD46  16   8   LDX $02           ; Use byte offset 0 or 2.
01:FD48  16   8   JMP ($FD4B,X)     ; The selected routine returns directly to the wrapper.
```

### 01:FD4F

Transition from nonnegative to negative.

```asm
; Source    M   X   Instruction       Interpretation
01:FD4F  16   8   JSR $FD77         ; Compare the current coordinate again.
01:FD52  16   8   BPL $01:FD63      ; Nonnegative leaves the old side unchanged and skips loading.
01:FD54  16   8   LDX #$02
01:FD56  16   8   STX $02           ; Latch the negative side before dispatch.
01:FD58  16   8   LDA $0A           ; This word includes the subtype in its high byte. TAX keeps only the low byte after subtraction and doubling.
01:FD5A  16   8   SEC
01:FD5B  16   8   SBC #$0015
01:FD5E  16   8   ASL A
01:FD5F  16   8   TAX
01:FD60  16   8   JSR ($FD91,X)     ; Index the backward table by twice the event number minus twice $15. For $17 and $1A select the high nibble.
```

### 01:FD63

Return from the side handler.

```asm
; Source    M   X   Instruction       Interpretation
01:FD63   8   8   RTS               ; The palette call leaves M8. The unchanged-side branch reaches this same return with M16.
```

### 01:FD64

Transition from negative to nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
01:FD64  16   8   JSR $FD77         ; Compare the coordinate selected by the axis table.
01:FD67  16   8   BMI $01:FD76      ; Remain on the negative side while the result has bit 15 set.
01:FD69  16   8   STZ $02           ; A word clear resets the side and the neighboring byte at +$03. Equality reaches this path.
01:FD6B  16   8   LDA $0A
01:FD6D  16   8   SEC
01:FD6E  16   8   SBC #$0015
01:FD71  16   8   ASL A
01:FD72  16   8   TAX
01:FD73  16   8   JSR ($FDA3,X)     ; The forward table selects the low nibble for both palette events.
```

### 01:FD76

Return from the side handler.

```asm
; Source    M   X   Instruction       Interpretation
01:FD76   8   8   RTS               ; The palette call leaves M8. The unchanged-side branch reaches this same return with M16.
```

### 01:FD77

Choose the axis and compare two integer words.

```asm
; Source    M   X   Instruction       Interpretation
01:FD77  16   8   LDA $0A
01:FD79  16   8   SEC
01:FD7A  16   8   SBC #$0015        ; Subtract the first line ID. The 8-bit TAX discards the high byte.
01:FD7D  16   8   TAX
01:FD7E  16   8   LDA $F1B8,X       ; Read a word in bank $06, taking only its low byte as the coordinate offset. Entries $06:F1BA and $06:F1BD supply 5 and 8.
01:FD81  16   8   TAX
01:FD82  16   8   LDA $09D8,X       ; Read player integer X at $09DD or Y at $09E0.
01:FD85  16   8   CMP $00,X         ; Compare against the same offset in the current event. Callers use N from the 16-bit difference, with no overflow correction.
01:FD87  16   8   RTS
```

### 01:FD88

Unpack the backward selector.

```asm
; Source    M   X   Instruction       Interpretation
01:FD88   8   8   LDA $0B           ; Read only the subtype byte.
01:FD8A   8   8   AND #$F0          ; Mask away the forward selector before four logical shifts.
01:FD8C   8   8   LSR A
01:FD8D   8   8   LSR A
01:FD8E   8   8   LSR A
01:FD8F   8   8   LSR A
01:FD90   8   8   RTS
```

### 01:FDDF

Handle a backward palette crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:FDDF  16   8   SEP #$30          ; Reduce the accumulator to a byte before extracting the selector.
01:FDE1   8   8   JSR $FD88         ; Extract the upper nibble.
01:FDE4   8   8   BRA $01:FDEC      ; Join the common palette write.
```

### 01:FDE6

Handle a forward palette crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:FDE6  16   8   SEP #$30          ; Set byte widths before accessing +$0B.
01:FDE8   8   8   LDA $0B
01:FDEA   8   8   AND #$0F          ; Select the low nibble, including the equality case.
```

### 01:FDEC

Store the requested selector and invoke its loader.

```asm
; Source    M   X   Instruction       Interpretation
01:FDEC   8   8   STA $1F1A         ; Overwrite the stage palette selector without checking its old value.
01:FDEF   8   8   JSL $00B1A8       ; Load this selector's list immediately. There is no loop through earlier selectors at this call site.
01:FDF3   8   8   RTS
```

### 00:B1A8

Switch from an event direct page to the global scratch area.

```asm
; Source    M   X   Instruction       Interpretation
00:B1A8   8   8   PHD               ; Preserve the current slot base.
00:B1A9   8   8   PEA $0000
00:B1AC   8   8   PLD               ; Set D to zero from the immediate word on the stack.
00:B1AD   8   8   JSR $B1B2         ; Call the shared palette routine.
00:B1B0   8   8   PLD               ; Restore D before returning to the event.
00:B1B1   8   8   RTL
```

### 00:B1B2

Begin the crossing-specific directory lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:B1B2   8   8   PHP
00:B1B3   8   8   REP #$30          ; Use 16-bit accumulator and indices for offsets and word copies.
00:B1B5  16  16   STZ $02           ; Set the extra byte displacement to zero.
00:B1B7  16  16   BRA $00:B1DF      ; Skip the intervening conditional displacement logic entirely on this entry.
```

### 00:B1DF

Resolve a selector through two tables of byte offsets relative to $06:9DD1.

```asm
; Source    M   X   Instruction       Interpretation
00:B1DF  16  16   LDA $1F1A         ; Mask to the byte at $1F1A. A subtype supplies values 0 through 15 with no further index guard here.
00:B1E2  16  16   AND #$00FF
00:B1E5  16  16   ASL A
00:B1E6  16  16   CLC
00:B1E7  16  16   ADC $02           ; Add the extra displacement to the doubled selector, zero extra on this path.
00:B1E9  16  16   STA $00           ; Save the selector's byte displacement.
00:B1EB  16  16   LDA $1FAD         ; The stage index also comes from the low byte of a word read.
00:B1EE  16  16   AND #$00FF
00:B1F1  16  16   ASL A
00:B1F2  16  16   TAY
00:B1F3  16  16   LDA $9DD1,Y       ; Read the directory displacement at base plus twice the stage. Stage $0B reads $0088 at $06:9DE7.
00:B1F6  16  16   CLC
00:B1F7  16  16   ADC $00           ; Add twice the selector. Stage $0B and selector 2 give index $008C.
00:B1F9  16  16   TAY
00:B1FA  16  16   LDA $9DD1,Y       ; Read the list displacement at the combined index. For this example $06:9E5D contains $034E, resolving to $06:A11F.
00:B1FD  16  16   TAY               ; Y now addresses the first entry relative to the same table base.
```

### 00:B1FE

Read one three-byte list entry and prepare one 32-byte transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:B1FE  16  16   LDA $9DD1,Y       ; Read the source address at the entry head.
00:B201  16  16   CMP #$FFFF
00:B204  16  16   BEQ $00:B236      ; The $FFFF word ends the list without consuming a destination byte.
00:B206  16  16   STA $10           ; Save the source address in the global direct page.
00:B208  16  16   LDA #$0005
00:B20B  16  16   STA $12           ; Store the word $0005 at $12. The following short indirect load uses DBR, set independently by PLB.
00:B20D  16  16   LDA $9DD3,Y       ; Only the low byte at entry offset 2 gives the starting color index.
00:B210  16  16   AND #$00FF
00:B213  16  16   ASL A             ; Convert the color index to a byte index.
00:B214  16  16   TAX
00:B215  16  16   PEA $0605         ; Push $06 then $05. The two separate bank pulls bracket one copy.
00:B218  16  16   PLB               ; Set DBR to $05 for the source and the low WRAM mirror.
00:B219  16  16   PHY               ; Save the current list index while Y counts source bytes.
00:B21A  16  16   LDA #$0010
00:B21D  16  16   STA $02           ; Initialize the count to sixteen words.
00:B21F  16  16   LDY #$0000        ; Begin at the first source byte.
```

### 00:B222

Copy one row, advance the cursor and return to the entry test.

```asm
; Source    M   X   Instruction       Interpretation
00:B222  16  16   LDA ($10),Y       ; Load one word from bank $05 using the source address in scratch and Y.
00:B224  16  16   STA $0300,X       ; Write it to the low WRAM mirror beginning at $0300 plus twice the destination index.
00:B227  16  16   INX
00:B228  16  16   INX
00:B229  16  16   INY
00:B22A  16  16   INY
00:B22B  16  16   DEC $02           ; Both indices advance by two bytes per word. Decrement the 16-bit remaining count.
00:B22D  16  16   BNE $00:B222      ; Repeat for sixteen words total.
00:B22F  16  16   PLY               ; Restore the list displacement.
00:B230  16  16   INY               ; The three increments skip a source word and a destination byte.
00:B231  16  16   INY
00:B232  16  16   INY
00:B233  16  16   PLB               ; Pull $06 to access the next directory record.
00:B234  16  16   BRA $00:B1FE      ; Continue in source order, even if a later entry overwrites a previous row.
```

### 00:B236

Signal completion once per list.

```asm
; Source    M   X   Instruction       Interpretation
00:B236  16  16   INC $00A1         ; Increment the 16-bit word at $00A1, including when the first entry was already a terminator.
00:B239  16  16   PLP               ; Restore the caller's M8 and X8 status for this crossing.
```

### 00:B23A

Return after status restoration.

```asm
; Source    M   X   Instruction       Interpretation
00:B23A   8   8   RTS               ; Return to the direct-page restoration in the wrapper.
```

### 00:D813

Check the marker against the camera after a palette change.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Enable 16-bit arithmetic regardless of which side routine returned.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract foreground scroll X from the marker X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; An unsigned biased distance of at least $0180 rejects X outside [-64, 320) for ordinary stage positions.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract foreground scroll Y from the marker Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; The Y window is [-64, 288). The comparison leaves carry set on rejection.
00:D831  16   8   SEP #$20          ; Restore M8 without changing carry.
00:D833   8   8   RTL
```

### 00:DB4B

Release the camera marker and reset the side latch.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Use a word index for the optional WRAM link.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; No link skips the external byte clear.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select WRAM bank $7E while saving and restoring the prior DBR.
00:DB58   8  16   STZ $0000,X       ; Clear the linked byte at $7E:0000 plus the offset.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20          ; Enable word stores for clearing the slot.
00:DB5E  16  16   STZ $00           ; Clear availability and main state together.
00:DB60  16  16   STZ $02           ; Clear the side and its adjacent byte before reuse.
00:DB62  16  16   STZ $0E           ; Also reset the final word of this 16-byte slot.
00:DB64  16  16   SEP #$20          ; Leave M8 and X16. The wrapper restores the saved status.
00:DB66   8  16   RTL
```

## Sources

- `docs/levels/native-spatial-triggers.md`
- `docs/levels/native-spatial-triggers-source.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The data bank is assumed to be $06 on ordinary entry, consistent with startup, the palette loop's explicit restoration and the matching X2 table in MMXCore. The entire call chain was not audited for every bank change.
- This describes the CPU buffer writes only. Display transfer timing, the consumer of $00A1, interactions with palette animation and complete routes through these markers remain unverified.
- Object and background graphics use other branch targets. The alternative code between $00B1B9 and $00B1DE is skipped by this entry and is not interpreted here.
