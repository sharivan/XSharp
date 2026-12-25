# X2 — Type 2 camera admission, slot dispatch and retirement

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The stage reader builds five-byte WRAM records from seven-byte ROM events. An independent walk of 13 streams found 1,427 source events. All 529 type 2 records matched the inventory in source order by selector, parameter and position. Stages 0 through 11 have placements and stage 12 has none. The camera reader supplies X=$0004 to the allocator table for type 2, claims the first zero header word among sixteen $10-byte slots, marks the placement and sets the active byte to one. A full pool skips the record without claiming it. The reviewed frame path processes existing controllers before camera admission. The normal pass tests the low header byte for nonzero. A nonzero $1F2A restricts dispatch to negative low bytes. Both set A and X to eight bits before doubling the selector for JSR through $00:F838, the physical LoROM directory listed as $80:F838. The 35 verified entries include 28 long-call veneers to 21 distinct targets and seven immediate-return IDs. The two retirement paths differ in whether the linked placement is rearmed. Only selected slot words are cleared.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$00 | 2 | The allocator tests the whole header word for zero. The normal pass reads only the first byte and the restricted pass requires its high bit. Retirement clears both bytes. | `00:DAD0`, `00:DD8B`, `00:D066`, `00:D087`, `00:DB5E` |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$02 | 2 | Two additional actor-local bytes cleared by both retirement paths. | `00:DB60` |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$05 | 2 | Integer X in pixels. The camera copies thirteen source bits. | `00:DD81`, `00:DD88` |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$08 | 2 | Integer Y in pixels copied as two bytes. | `00:DD69`, `00:DD6F` |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$0A | 1 | Selector byte doubled in byte A to obtain a program-bank word offset. | `00:DD75`, `00:D06A`, `00:D08B` |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$0B | 1 | Unmodified source parameter byte. | `00:DD7B` |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$0C | 2 | Linked bank $7E placement address. Zero suppresses rearming. Retirement leaves the old link in the slot. | `00:DD92`, `00:DB4F` |
| Type 2 slot at $1D18 + $10 times index 0 through 15 | +$0E | 2 | Final slot word cleared by local retirement. | `00:DB62` |
| WRAM bank $7E | $F800 | 514 | 257 little-endian words delimiting 256 columns of 32 pixels. Adjacent pointers define the start and exclusive end. | `00:DBA6`, `00:DBCD`, `00:DC3D`, `00:DD04`, `00:DD09`, `00:DD11` |
| WRAM placement from $7E:FA02, stride 5 | +$00 | 1 | Zero admits allocation. One is written on success. The index builder preserves an existing $87. Linked retirement clears this byte. | `00:DC04`, `00:DD34`, `00:DD60`, `00:DB58` |
| WRAM placement from $7E:FA02, stride 5 | +$01 | 2 | Integer Y copied from source and used in the unsigned band test. | `00:DC12`, `00:DD21`, `00:DDA7` |
| WRAM placement from $7E:FA02, stride 5 | +$03 | 2 | Pointer to a seven-byte event under data bank $29. | `00:DC19`, `00:DD3D`, `00:DD47` |
| Bank $29 source event | +$00 | 1 | Low nibble is the allocation category. Type 2 indexes the allocator table at byte offset four. | `00:DD4A`, `00:DD4C`, `00:DD4F` |
| Bank $29 source event | +$01 | 2 | Integer Y stored little-endian. | `00:DBEE`, `00:DD66`, `00:DD6C` |
| Bank $29 source event | +$03 | 2 | The first byte is the selector and the second is the parameter. | `00:DD72`, `00:DD78` |
| Bank $29 source event | +$05 | 2 | Bits 0 through 12 are integer X. Bit 15 terminates the column. The camera copy discards bits 13 through 15. | `00:DC26`, `00:DC2A`, `00:DD7E`, `00:DD84`, `00:DD86` |
| Absolute low WRAM | $1F2A | 1 | A nonzero byte selects the restricted pass independently of the neighboring gate. | `00:CF3C`, `00:CF3F` |
| Absolute low WRAM | $1FAD | 1 | Stage index doubled in byte mode for the stream table. | `00:DB9A`, `00:DB9D` |
| Absolute low WRAM | $1E5D | 2 | Current camera left in whole pixels. | `00:DC5C`, `00:DC70`, `00:DC86`, `00:DCC8` |
| Absolute low WRAM | $1E60 | 2 | Current camera top in whole pixels. | `00:DC8F`, `00:DCA0`, `00:DCBA` |
| Absolute low WRAM | $1E7A | 2 | Previous camera left in whole pixels. | `00:DC59` |
| Absolute low WRAM | $1E7C | 2 | Previous camera top in whole pixels. | `00:DCA3` |
| Direct page zero during scan | +$02 | 2 | Top of the half-open band in pixels. Subtraction wraps to sixteen bits. | `00:DC96`, `00:DCB1`, `00:DCC1`, `00:DD24` |
| Direct page zero during scan | +$04 | 2 | Unsigned height in pixels, 288 for horizontal crossings or 32 for vertical strips. | `00:DC9B`, `00:DCB6`, `00:DCC6`, `00:DD26` |
| Direct page zero during scan | +$14 | 2 | Current bank $7E placement cursor. It advances by five on success, failure or an existing marker. | `00:DD0B`, `00:DD60`, `00:DD90`, `00:DD9E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9F34` | `8B DB` | `00` | `00:DB8B` | `00:9F33` | Stage index builder. |
| `00:897F` | `73 CE` | `00` | `00:CE73` | `00:897E` | Actor update before the camera pass. |
| `00:8982` | `50 DC` | `00` | `00:DC50` | `00:8981` | Camera admission after the actor update. |
| `00:CF42` | `7F D0` | `00` | `00:D07F` | `00:CF41` | Restricted type 2 pass. |
| `00:CF47` | `5E D0` | `00` | `00:D05E` | `00:CF46` | Ordinary type 2 pass. |
| `00:DC9E` | `E9 DC` | `00` | `00:DCE9` | `00:DC9D` | Horizontal strip reader. |
| `00:DCD7` | `E9 DC` | `00` | `00:DCE9` | `00:DCD6` | Vertical strip reader. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Category 2 uses byte offset 4 into the four-word bank $00 allocator table. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Allocate by doubled category with word X. |
| `01:FC76` | `4B DB 00` | encoded | `00:DB4B` | `01:FC75` | Rearm then retire. |
| `01:FB57` | `5C DB 00` | encoded | `00:DB5C` | `01:FB56` | Release the slot directly. |
| `00:F838` | `7E F8` | `00` | `00:F87E` | `00:D06E` | Selector $00 in the shared program-bank directory. Its veneer calls $02:EB1C and returns by RTS. |
| `00:F83A` | `83 F8` | `00` | `00:F883` | `00:D08F` | Selector $01 in the shared program-bank directory. Its veneer calls $01:F49E and returns by RTS. |
| `00:F83C` | `88 F8` | `00` | `00:F888` | `00:D06E` | Selector $02 in the shared program-bank directory. Its veneer calls $01:F5B1 and returns by RTS. |
| `00:F83E` | `8D F8` | `00` | `00:F88D` | `00:D08F` | Selector $03 in the shared program-bank directory. Its veneer calls $01:F6BA and returns by RTS. |
| `00:F840` | `92 F8` | `00` | `00:F892` | `00:D06E` | Selector $04 in the shared program-bank directory. Its veneer calls $01:F7B9 and returns by RTS. |
| `00:F842` | `97 F8` | `00` | `00:F897` | `00:D08F` | Selector $05 in the shared program-bank directory. Its veneer calls $01:FAE6 and returns by RTS. |
| `00:F844` | `9C F8` | `00` | `00:F89C` | `00:D06E` | Selector $06 in the shared program-bank directory. Its veneer calls $04:DB31 and returns by RTS. |
| `00:F846` | `A1 F8` | `00` | `00:F8A1` | `00:D08F` | Selector $07 in the shared program-bank directory. Its veneer calls $04:DC11 and returns by RTS. |
| `00:F848` | `A6 F8` | `00` | `00:F8A6` | `00:D06E` | Selector $08 in the shared program-bank directory. Its target immediately returns by RTS. |
| `00:F84A` | `A7 F8` | `00` | `00:F8A7` | `00:D08F` | Selector $09 in the shared program-bank directory. Its veneer calls $01:FB4B and returns by RTS. |
| `00:F84C` | `AC F8` | `00` | `00:F8AC` | `00:D06E` | Selector $0A in the shared program-bank directory. Its veneer calls $01:FBD8 and returns by RTS. |
| `00:F84E` | `B1 F8` | `00` | `00:F8B1` | `00:D08F` | Selector $0B in the shared program-bank directory. Its veneer calls $01:FC64 and returns by RTS. |
| `00:F850` | `B6 F8` | `00` | `00:F8B6` | `00:D06E` | Selector $0C in the shared program-bank directory. Its veneer calls $04:DC71 and returns by RTS. |
| `00:F852` | `BB F8` | `00` | `00:F8BB` | `00:D08F` | Selector $0D in the shared program-bank directory. Its veneer calls $2A:FA49 and returns by RTS. |
| `00:F854` | `C0 F8` | `00` | `00:F8C0` | `00:D06E` | Selector $0E in the shared program-bank directory. Its veneer calls $03:F615 and returns by RTS. |
| `00:F856` | `C5 F8` | `00` | `00:F8C5` | `00:D08F` | Selector $0F in the shared program-bank directory. Its veneer calls $03:F6F5 and returns by RTS. |
| `00:F858` | `CA F8` | `00` | `00:F8CA` | `00:D06E` | Selector $10 in the shared program-bank directory. Its target immediately returns by RTS. |
| `00:F85A` | `CB F8` | `00` | `00:F8CB` | `00:D08F` | Selector $11 in the shared program-bank directory. Its veneer calls $04:DD70 and returns by RTS. |
| `00:F85C` | `D0 F8` | `00` | `00:F8D0` | `00:D06E` | Selector $12 in the shared program-bank directory. Its veneer calls $04:DDB0 and returns by RTS. |
| `00:F85E` | `D5 F8` | `00` | `00:F8D5` | `00:D08F` | Selector $13 in the shared program-bank directory. Its veneer calls $01:FCB2 and returns by RTS. |
| `00:F860` | `DA F8` | `00` | `00:F8DA` | `00:D06E` | Selector $14 in the shared program-bank directory. Its veneer calls $01:FCF4 and returns by RTS. |
| `00:F862` | `DF F8` | `00` | `00:F8DF` | `00:D08F` | Selector $15 in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F864` | `E4 F8` | `00` | `00:F8E4` | `00:D06E` | Selector $16 in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F866` | `E9 F8` | `00` | `00:F8E9` | `00:D08F` | Selector $17 in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F868` | `EE F8` | `00` | `00:F8EE` | `00:D06E` | Selector $18 in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F86A` | `F3 F8` | `00` | `00:F8F3` | `00:D08F` | Selector $19 in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F86C` | `F8 F8` | `00` | `00:F8F8` | `00:D06E` | Selector $1A in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F86E` | `FD F8` | `00` | `00:F8FD` | `00:D08F` | Selector $1B in the shared program-bank directory. Its veneer calls $01:FE05 and returns by RTS. |
| `00:F870` | `02 F9` | `00` | `00:F902` | `00:D06E` | Selector $1C in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F872` | `07 F9` | `00` | `00:F907` | `00:D08F` | Selector $1D in the shared program-bank directory. Its veneer calls $01:FD1F and returns by RTS. |
| `00:F874` | `0C F9` | `00` | `00:F90C` | `00:D06E` | Selector $1E in the shared program-bank directory. Its target immediately returns by RTS. |
| `00:F876` | `0C F9` | `00` | `00:F90C` | `00:D08F` | Selector $1F in the shared program-bank directory. Its target immediately returns by RTS. |
| `00:F878` | `0C F9` | `00` | `00:F90C` | `00:D06E` | Selector $20 in the shared program-bank directory. Its target immediately returns by RTS. |
| `00:F87A` | `0C F9` | `00` | `00:F90C` | `00:D08F` | Selector $21 in the shared program-bank directory. Its target immediately returns by RTS. |
| `00:F87C` | `0C F9` | `00` | `00:F90C` | `00:D06E` | Selector $22 in the shared program-bank directory. Its target immediately returns by RTS. |
| `29:D3D1` | `F1 D3` | `29` | `29:D3F1` | `00:DBA1` | Stage 0 stream pointer in bank $29 at twice the stage number. |
| `29:D3DF` | `D6 EC` | `29` | `29:ECD6` | `00:DBA1` | Stage 7 stream pointer in bank $29 at twice the stage number. |
| `29:D3E9` | `30 FD` | `29` | `29:FD30` | `00:DBA1` | Stage 12 stream pointer in bank $29 at twice the stage number. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9F33

Build the stage placement index during setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9F33   8   8   JSR $DB8B         ; Call the bank $00 builder. Its status save precedes the explicit width changes.
```

### 00:DB8B

Select the stage stream and initialize the WRAM cursors.

```asm
; Source    M   X   Instruction       Interpretation
00:DB8B   8   8   PHB               ; Save data bank, direct page and status.
00:DB8C   8   8   PHD
00:DB8D   8   8   PHP
00:DB8E   8   8   REP #$20
00:DB90  16   8   LDA #$0000
00:DB93  16   8   TCD               ; Set D to zero for low WRAM scratch.
00:DB94  16   8   SEP #$30          ; Normalize both widths to bytes before the stage lookup.
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Select data bank $29 for the ROM directory.
00:DB9A   8   8   LDA $1FAD         ; Read the stage number. Stages 0 through 12 were checked.
00:DB9D   8   8   ASL A             ; Double the stage byte for the two-byte table stride.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Read the pointer at $29:D3D1 plus twice the stage.
00:DBA4  16   8   STA $10           ; Save the bank $29 stream cursor.
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; Start the WRAM column directory at $F800.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18           ; Start the placement list at $FA02 after 257 words.
00:DBB0  16   8   STZ $00
00:DBB2  16   8   DEC $00           ; Initialize the previous column to $FFFF.
```

### 00:DBB4

Expand source columns into pointers and placement records.

```asm
; Source    M   X   Instruction       Interpretation
00:DBB4  16   8   REP #$30          ; Widen X and Y on first entry. Later column iterations already have word indices.
00:DBB6  16  16   LDA ($10)         ; Fetch the column byte in a word read.
00:DBB8  16  16   AND #$00FF
00:DBBB  16  16   STA $02           ; Keep the zero-extended column.
00:DBBD  16  16   INC $10           ; Consume only its first byte.
00:DBBF  16  16   CMP $00
00:DBC1  16  16   BEQ $00:DC31      ; A repeated column terminates the source stream.
00:DBC3  16  16   SEP #$20
00:DBC5   8  16   LDA #$7E
00:DBC7   8  16   PHA
00:DBC8   8  16   PLB               ; Select WRAM for the directory writes.
00:DBC9   8  16   REP #$20
00:DBCB  16  16   LDA $18
00:DBCD  16  16   STA ($14)         ; Write the placement cursor for each intervening column and the new one.
00:DBCF  16  16   INC $14
00:DBD1  16  16   INC $14
00:DBD3  16  16   INC $00           ; Advance the previous-column index once per directory word.
00:DBD5  16  16   LDA $00
00:DBD7  16  16   CMP $02
00:DBD9  16  16   BNE $00:DBCB      ; Loop until the supplied column is covered.
00:DBDB  16  16   SEP #$20
00:DBDD   8  16   LDA #$29
00:DBDF   8  16   PHA
00:DBE0   8  16   PLB               ; Select bank $29 again.
00:DBE1   8  16   REP #$20
00:DBE3  16  16   LDX $10           ; Retain the address of this seven-byte ROM event in X.
00:DBE5  16  16   LDA ($10)
00:DBE7  16  16   AND #$00FF
00:DBEA  16  16   STA $04           ; Save its header in scratch.
00:DBEC  16  16   INC $10
00:DBEE  16  16   LDA ($10)         ; Read the event Y word at source bytes 1 and 2.
00:DBF0  16  16   STA $06           ; Hold Y while changing banks.
00:DBF2  16  16   INC $10
00:DBF4  16  16   INC $10
00:DBF6  16  16   PHB
00:DBF7  16  16   SEP #$20
00:DBF9   8  16   LDA #$7E
00:DBFB   8  16   PHA
00:DBFC   8  16   PLB               ; Select WRAM for the placement record.
00:DBFD   8  16   REP #$20
00:DBFF  16  16   LDA ($18)
00:DC01  16  16   AND #$00FF
00:DC04  16  16   CMP #$0087        ; Test the old marker for the retained value $87.
00:DC07  16  16   BEQ $00:DC0E      ; Preserve that marker when rebuilding.
00:DC09  16  16   LDA #$0000
00:DC0C  16  16   STA ($18)         ; Otherwise clear the marker word. The next write replaces its high byte.
00:DC0E  16  16   INC $18
00:DC10  16  16   LDA $06
00:DC12  16  16   STA ($18)         ; Store integer Y at record offset 1.
00:DC14  16  16   INC $18
00:DC16  16  16   INC $18
00:DC18  16  16   TXA
00:DC19  16  16   STA ($18)         ; Store the original bank $29 event address at offset 3.
00:DC1B  16  16   INC $18
00:DC1D  16  16   INC $18
00:DC1F  16  16   PLB               ; Restore the ROM bank with the record cursor advanced by five.
00:DC20  16  16   INC $10
00:DC22  16  16   INC $10
00:DC24  16  16   INC $10
00:DC26  16  16   LDA ($10)         ; Read the final source byte after skipping ID, parameter and low X.
00:DC28  16  16   INC $10
00:DC2A  16  16   AND #$0080        ; Bit 7 of byte 6 ends the column.
00:DC2D  16  16   BEQ $00:DBE3      ; A clear bit begins another event in the same column.
00:DC2F  16  16   BRA $00:DBB6      ; A set bit returns to the column reader.
```

### 00:DC31

Finish the directory through its exclusive end pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:DC31  16  16   SEP #$20
00:DC33   8  16   LDA #$7E
00:DC35   8  16   PHA
00:DC36   8  16   PLB               ; Select bank $7E for the remaining directory words.
00:DC37   8  16   REP #$20
00:DC39  16  16   LDA $00
00:DC3B  16  16   LDA $18           ; Reuse the final placement cursor.
00:DC3D  16  16   STA ($14)         ; Fill each trailing directory word with this address.
00:DC3F  16  16   INC $14
00:DC41  16  16   INC $14
00:DC43  16  16   INC $00
00:DC45  16  16   LDA $00
00:DC47  16  16   CMP #$0100        ; Include index $100 so column $FF has an end pointer.
00:DC4A  16  16   BNE $00:DC3B      ; Continue until the final pointer is written.
00:DC4C  16  16   PLP               ; Restore incoming status.
```

### 00:DC4D

Return from placement indexing.

```asm
; Source    M   X   Instruction       Interpretation
00:DC4D   8   8   PLD               ; Restore D and DB. The return instructions are width independent.
00:DC4E   8   8   PLB
00:DC4F   8   8   RTS
```

### 00:897E

Existing controllers run before camera admission in this update.

```asm
; Source    M   X   Instruction       Interpretation
00:897E   8   8   JSR $CE73         ; Run the actor pass, which saves and restores the caller status and D.
00:8981   8   8   JSR $DC50         ; Scan for newly exposed placements after the actor pass returns.
```

### 00:CE73

Establish the actor pass register convention.

```asm
; Source    M   X   Instruction       Interpretation
00:CE73   8   8   PHP               ; Preserve the status and direct page used by the outer caller.
00:CE74   8   8   PHD
00:CE75   8   8   REP #$20
00:CE77  16   8   SEP #$10          ; Start the checks with byte indices.
00:CE79  16   8   LDX $1F2B
```

### 00:CF2F

Select the preceding object pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2F   8   8   LDX $1F29         ; Read the preceding pool gate.
00:CF32   8   8   BEQ $00:CF39      ; Zero selects its ordinary pass.
00:CF34   8   8   JSR $D02D         ; The restricted preceding pass exits via $D05B.
00:CF37   8   8   BRA $00:CF3C      ; Rejoin at the type 2 gate.
```

### 00:CF39

Use a byte gate to select the type 2 pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; The ordinary preceding pass exits via $D02A.
00:CF3C   8   8   LDX $1F2A         ; Load $1F2A alone. Both incoming paths return with byte X.
00:CF3F   8   8   BEQ $00:CF46      ; Zero selects the ordinary type 2 scan.
00:CF41   8   8   JSR $D07F         ; Any nonzero value selects the restricted scan.
00:CF44   8   8   BRA $00:CF49      ; Bypass the ordinary scan after the restricted pass.
```

### 00:CF46

Rejoin after either type 2 scan.

```asm
; Source    M   X   Instruction       Interpretation
00:CF46   8   8   JSR $D05E         ; Run the ordinary scan.
00:CF49   8   8   JSR $CF80         ; Advance to the next pool.
00:CF4C   8   8   PLD               ; Restore D saved at $CE74.
00:CF4D   8   8   PLP               ; Restore the outer processor status.
```

### 00:CF4E

Return to the frame caller.

```asm
; Source    M   X   Instruction       Interpretation
00:CF4E   8   8   RTS               ; The update at $897E resumes with the camera scan.
```

### 00:D02A

Ordinary preceding pool exit.

```asm
; Source    M   X   Instruction       Interpretation
00:D02A  16   8   SEP #$30          ; Both width flags are set before returning to $CF3C.
00:D02C   8   8   RTS
```

### 00:D05B

Restricted preceding pool exit.

```asm
; Source    M   X   Instruction       Interpretation
00:D05B  16   8   SEP #$30          ; Restore byte A and byte indices before the type 2 gate.
00:D05D   8   8   RTS
```

### 00:D05E

Dispatch every nonzero low header in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
00:D05E   8   8   REP #$20
00:D060  16   8   LDA #$1D18        ; Start at the first type 2 slot.
00:D063  16   8   TCD               ; Make D the current slot base.
00:D064  16   8   SEP #$30          ; Normalize both widths to bytes before reading state or selector.
00:D066   8   8   LDA $00           ; Read the low header byte only.
00:D068   8   8   BEQ $00:D071      ; Zero skips the handler even if the second header byte is nonzero.
00:D06A   8   8   LDA $0A           ; Read the event ID.
00:D06C   8   8   ASL A             ; Double the byte ID for a two-byte directory stride.
00:D06D   8   8   TAX               ; Transfer the offset to byte X.
00:D06E   8   8   JSR ($F838,X)     ; Indexed JSR resolves a program-bank word. A veneer issues JSL and returns by RTS, or the target is already an RTS.
```

### 00:D071

Advance from the actual direct page after the handler.

```asm
; Source    M   X   Instruction       Interpretation
00:D071   8   8   REP #$21          ; Force word A and clear carry. X may be wide after a handler. No index-dependent instruction occurs before the next SEP.
00:D073  16   8   TDC               ; Recover the slot address from D. This relies on the handler restoring the slot direct page.
00:D074  16   8   ADC #$0010        ; Advance by sixteen bytes.
00:D077  16   8   CMP #$1E18        ; The exclusive bound is $1E18 and the last base is $1E08.
00:D07A  16   8   BCC $00:D063      ; Read the next slot below the unsigned bound. A newly activated later slot can still be visited.
00:D07C  16   8   SEP #$30          ; Restore byte widths.
00:D07E   8   8   RTS
```

### 00:D07F

The restricted pass requires header bit 7.

```asm
; Source    M   X   Instruction       Interpretation
00:D07F   8   8   REP #$20
00:D081  16   8   LDA #$1D18        ; Begin at the same first slot.
00:D084  16   8   TCD               ; Set the direct page.
00:D085  16   8   SEP #$30          ; Force both register widths to bytes.
00:D087   8   8   LDA $00           ; Read just the low header.
00:D089   8   8   BPL $00:D092      ; Skip $00 through $7F, including the $01 published by camera admission.
00:D08B   8   8   LDA $0A           ; Read the ID for a sign-set header.
00:D08D   8   8   ASL A             ; Double the byte selector.
00:D08E   8   8   TAX               ; Transfer to byte X.
00:D08F   8   8   JSR ($F838,X)     ; Use the same program-bank table as the ordinary pass.
```

### 00:D092

Advance the restricted pass using identical bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:D092   8   8   REP #$21          ; Use word A with carry clear. X can vary after a handler and is normalized before reuse.
00:D094  16   8   TDC               ; Recover the address from D.
00:D095  16   8   ADC #$0010        ; Advance by sixteen bytes.
00:D098  16   8   CMP #$1E18        ; Use the same exclusive pool end.
00:D09B  16   8   BCC $00:D084      ; Loop below the unsigned bound.
00:D09D  16   8   SEP #$30          ; Return with byte accumulator and indices.
00:D09F   8   8   RTS
```

### 00:F8A6

Immediate return for selector $08.

```asm
; Source    M   X   Instruction       Interpretation
00:F8A6   8   8   RTS               ; Return without touching the slot.
```

### 00:F8CA

Immediate return for selector $10.

```asm
; Source    M   X   Instruction       Interpretation
00:F8CA   8   8   RTS               ; Return without touching the slot.
```

### 00:F90C

Shared return for selectors $1E through $22.

```asm
; Source    M   X   Instruction       Interpretation
00:F90C   8   8   RTS               ; Five directory words resolve to this same RTS. No slot is released.
```

### 00:DA70

Choose the allocator by doubled category.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Force word widths for the four-address table.
00:DA72  16  16   JMP ($DA75,X)     ; X=$0004 selects the third word at $00:DA79. The selected allocator owns the long return.
```

### 00:DACB

Find the first slot with a zero two-byte header.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30          ; Set both widths to 16 bits even on a direct call.
00:DACD  16  16   LDX #$1D18        ; Start at the first of sixteen bases.
00:DAD0  16  16   LDA $0000,X       ; Check bytes +$00 and +$01 together.
00:DAD3  16  16   BEQ $00:DAFF      ; Zero selects the shared success exit. The caller still owns activation.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance by the slot stride.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; Compare to the first address beyond the pool.
00:DADE  16  16   BCC $00:DAD0      ; Continue below the unsigned limit.
00:DAE0  16  16   SEP #$20          ; Restore byte A while leaving X wide.
00:DAE2   8  16   LDA #$01          ; Full pool returns A=1 and Z clear. X is $1E18.
00:DAE4   8  16   RTL
```

### 00:DAFF

Signal a free slot while leaving its address in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. The allocator returns byte A and word X on both exits.
00:DB01   8  16   RTL
```

### 01:FC75

Retirement example with a placement reset.

```asm
; Source    M   X   Instruction       Interpretation
01:FC75   8   8   JML $00DB4B       ; Tail-call the placement-reset path.
```

### 01:FB56

Retirement example retaining the placement marker.

```asm
; Source    M   X   Instruction       Interpretation
01:FB56   8   8   JML $00DB5C       ; Tail-call slot cleanup directly, bypassing the link.
```

### 00:DB4B

Rearm the linked placement before freeing the slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Select byte A to clear only the placement marker.
00:DB4D   8   8   REP #$10          ; Use word X for the link.
00:DB4F   8  16   LDX $0C           ; Read the record address at slot +$0C.
00:DB51   8  16   BEQ $00:DB5C      ; A null link skips the external write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily select WRAM bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear the placement marker before the slot header. The record Y and ROM pointer survive.
00:DB5B   8  16   PLB               ; Restore the caller data bank and proceed into retirement.
```

### 00:DB5C

Clear only three words on either retirement route.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8  16   REP #$20          ; Force word stores. This path is index independent and can also be entered directly with byte X.
00:DB5E  16  16   STZ $00           ; Clear state and substate, freeing the allocator header.
00:DB60  16  16   STZ $02           ; Clear slot bytes +$02 and +$03.
00:DB62  16  16   STZ $0E           ; Clear the final word. Bytes +$04 through +$0D including the old link remain untouched.
00:DB64  16  16   SEP #$20          ; Restore byte A without narrowing the word X used by the link path.
00:DB66   8  16   RTL
```

### 00:DC50

Scan a newly exposed left column on an aligned crossing.

```asm
; Source    M   X   Instruction       Interpretation
00:DC50   8   8   PHB               ; Save data bank, direct page and processor status.
00:DC51   8   8   PHD
00:DC52   8   8   PHP
00:DC53   8   8   REP #$30          ; Force word A and indices for the camera calculation.
00:DC55  16  16   LDA #$0000
00:DC58  16  16   TCD               ; Use zero direct page for scan scratch.
00:DC59  16  16   LDA $1E7A         ; Compare previous camera X with current X.
00:DC5C  16  16   CMP $1E5D
00:DC5F  16  16   BMI $00:DC77      ; A negative subtraction selects the rightward path.
00:DC61  16  16   AND #$FFE0        ; Align previous X to 32 pixels.
00:DC64  16  16   STA $00
00:DC66  16  16   LDA $1E5D
00:DC69  16  16   AND #$FFE0
00:DC6C  16  16   CMP $00
00:DC6E  16  16   BEQ $00:DCA0      ; An unchanged aligned column needs no horizontal scan.
00:DC70  16  16   LDA $1E5D
00:DC73  16  16   STA $00           ; Use the current left edge when crossing to a lower column.
00:DC75  16  16   BRA $00:DC8F      ; Join the horizontal band calculation.
```

### 00:DC77

Handle rightward entry, then select the vertical band.

```asm
; Source    M   X   Instruction       Interpretation
00:DC77  16  16   AND #$FFE0        ; Align previous X on the rightward path.
00:DC7A  16  16   STA $00
00:DC7C  16  16   LDA $1E5D
00:DC7F  16  16   AND #$FFE0
00:DC82  16  16   CMP $00
00:DC84  16  16   BEQ $00:DCA0      ; Skip the right-edge scan if the aligned column is unchanged.
00:DC86  16  16   LDA $1E5D
00:DC89  16  16   CLC
00:DC8A  16  16   ADC #$0100        ; The entering right edge is current X plus 256.
00:DC8D  16  16   STA $00
00:DC8F  16  16   LDA $1E60
00:DC92  16  16   SEC
00:DC93  16  16   SBC #$0020        ; Start 32 pixels above the camera top.
00:DC96  16  16   STA $02
00:DC98  16  16   LDA #$0120        ; The horizontal band spans 288 pixels.
00:DC9B  16  16   STA $04
00:DC9D  16  16   JSR $DCE9         ; Process this column before any vertical scan.
00:DCA0  16  16   LDA $1E60
00:DCA3  16  16   CMP $1E7C         ; Compare current and previous Y.
00:DCA6  16  16   BEQ $00:DCE5      ; Unchanged Y ends the scan.
00:DCA8  16  16   BPL $00:DCBA      ; Nonnegative motion after the equality test selects the lower band.
00:DCAA  16  16   LDA $1E60
00:DCAD  16  16   SEC
00:DCAE  16  16   SBC #$0020        ; For upward motion start at current Y minus 32.
00:DCB1  16  16   STA $02
00:DCB3  16  16   LDA #$0020        ; The upper band is 32 pixels tall.
00:DCB6  16  16   STA $04
00:DCB8  16  16   BRA $00:DCC8      ; Join the ten-column loop.
```

### 00:DCBA

Scan ten columns across the top or bottom band.

```asm
; Source    M   X   Instruction       Interpretation
00:DCBA  16  16   LDA $1E60
00:DCBD  16  16   CLC
00:DCBE  16  16   ADC #$00F0        ; Downward entry starts at current Y plus 240.
00:DCC1  16  16   STA $02
00:DCC3  16  16   LDA #$0020        ; The lower band spans 32 pixels.
00:DCC6  16  16   STA $04
00:DCC8  16  16   LDA $1E5D
00:DCCB  16  16   SEC
00:DCCC  16  16   SBC #$0020        ; Start one column before the current left edge.
00:DCCF  16  16   STA $00
00:DCD1  16  16   LDA #$000A        ; Visit ten columns.
00:DCD4  16  16   STA $06
00:DCD6  16  16   JSR $DCE9         ; Read one column with word indices.
00:DCD9  16  16   LDA $00
00:DCDB  16  16   CLC
00:DCDC  16  16   ADC #$0020        ; Move 32 pixels right.
00:DCDF  16  16   STA $00
00:DCE1  16  16   DEC $06
00:DCE3  16  16   BNE $00:DCD6      ; Repeat until the ten-column count expires.
00:DCE5  16  16   PLP               ; Restore incoming status.
```

### 00:DCE6

Restore the camera caller context.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE6   8   8   PLD               ; Recover the original direct page and data bank.
00:DCE7   8   8   PLB
00:DCE8   8   8   RTS
```

### 00:DCE9

Resolve an aligned column against WRAM.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE9  16  16   PHB               ; Save the incoming data bank.
00:DCEA  16  16   SEP #$20
00:DCEC   8  16   LDA #$7E
00:DCEE   8  16   PHA
00:DCEF   8  16   PLB               ; Read the directory and records in $7E.
00:DCF0   8  16   REP #$20
00:DCF2  16  16   LDA $00
00:DCF4  16  16   AND #$FFE0        ; Align X to 32 pixels.
00:DCF7  16  16   BIT #$E000        ; Reject bits 13 through 15, including wrapped negative edges.
00:DCFA  16  16   BEQ $00:DCFF      ; Only columns 0 through 255 enter the lookup.
00:DCFC  16  16   JMP $DDB3         ; An invalid X returns through the common bank restore.
```

### 00:DCFF

Read a half-open range from adjacent directory words.

```asm
; Source    M   X   Instruction       Interpretation
00:DCFF  16  16   LSR A             ; Four right shifts of aligned X give twice the column number.
00:DD00  16  16   LSR A
00:DD01  16  16   LSR A
00:DD02  16  16   LSR A
00:DD03  16  16   CLC
00:DD04  16  16   ADC #$F800        ; Add the directory base.
00:DD07  16  16   STA $10
00:DD09  16  16   LDA ($10)         ; Read the first record pointer.
00:DD0B  16  16   STA $14           ; Save the cursor.
00:DD0D  16  16   INC $10           ; Advance the directory address by two bytes.
00:DD0F  16  16   INC $10
00:DD11  16  16   LDA ($10)         ; Read the next column pointer as the exclusive end.
00:DD13  16  16   STA $10
00:DD15  16  16   LDY #$0001        ; Set word Y to one for the record Y field.
00:DD18  16  16   LDA $14
00:DD1A  16  16   CMP $10
00:DD1C  16  16   BNE $00:DD21      ; A nonempty range can start looking for a matching row.
00:DD1E  16  16   JMP $DDB3         ; An empty or exhausted range returns.
```

### 00:DD21

Search for the first row inside the unsigned band.

```asm
; Source    M   X   Instruction       Interpretation
00:DD21  16  16   LDA ($14),Y       ; Load integer Y at record offset 1.
00:DD23  16  16   SEC
00:DD24  16  16   SBC $02           ; Subtract the top with 16-bit wrap.
00:DD26  16  16   CMP $04
00:DD28  16  16   BCC $00:DD34      ; Accept unsigned differences below the band height.
00:DD2A  16  16   LDA $14
00:DD2C  16  16   CLC
00:DD2D  16  16   ADC #$0005        ; Skip one five-byte record outside the band.
00:DD30  16  16   STA $14
00:DD32  16  16   BRA $00:DD1A      ; Check the exclusive end before trying again.
```

### 00:DD34

Check the marker and resolve the source category.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)         ; Load the placement header from WRAM.
00:DD36  16  16   AND #$00FF        ; Mask the neighboring byte to examine the marker alone.
00:DD39  16  16   BNE $00:DD98      ; A nonzero marker skips the record without a bank change.
00:DD3B  16  16   INY               ; Move Y from offset 1 to offset 3.
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Read the ROM event pointer.
00:DD3F  16  16   STA $18
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Select bank $29 for the original event.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)         ; Read source bytes 0 and 1 as a word.
00:DD4C  16  16   AND #$000F        ; Keep only the category nibble.
00:DD4F  16  16   ASL A             ; Double it for the allocator table.
00:DD50  16  16   TAX               ; Transfer to word X.
00:DD51  16  16   JSL $00DA70       ; Type 2 enters with X=$0004. Allocation returns byte A, word indices and Z as the success flag.
```

### 00:DD55

Claim the record, copy event fields, activate the slot and bind its link.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; Z clear skips all writes for this event and rejoins the advance path.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Select bank $7E for the marker write.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Mark the placement with one before populating the slot.
00:DD62   8  16   PLB               ; Restore bank $29. The low slot addresses map to the WRAM mirror.
00:DD63   8  16   LDY #$0001        ; Set word Y to source offset one.
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Write integer Y low.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Write integer Y high.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Write the ID at slot +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Write the source parameter at +$0B.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Write integer X low.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Discard the three upper source bits including the column terminator.
00:DD88   8  16   STA $0006,X       ; Complete the 13-bit X coordinate.
00:DD8B   8  16   INC $0000,X       ; Increment the free low header byte from zero to one.
00:DD8E   8  16   REP #$20          ; Widen A for the link.
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Store the WRAM placement address at slot +$0C.
```

### 00:DD95

Advance after successful or failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95   8  16   REP #$20          ; Force word A after failure. A successful link write already used word A.
00:DD97  16  16   PLB               ; Restore bank $7E after the allocator path.
00:DD98  16  16   LDA $14           ; A previously marked record also rejoins here without a bank pop.
00:DD9A  16  16   CLC
00:DD9B  16  16   ADC #$0005        ; Advance by the five-byte WRAM stride.
00:DD9E  16  16   STA $14
00:DDA0  16  16   CMP $10
00:DDA2  16  16   BEQ $00:DDB3      ; Stop at the column end.
00:DDA4  16  16   LDY #$0001        ; Return to the next record Y field.
00:DDA7  16  16   LDA ($14),Y
00:DDA9  16  16   SEC
00:DDAA  16  16   SBC $02           ; Compute its wrapped distance from the band top.
00:DDAC  16  16   CMP $04
00:DDAE  16  16   BCS $00:DDB3      ; After the first match the first out-of-band row ends this column. All 13 checked streams have nondecreasing Y within each column.
00:DDB0  16  16   JMP $DD34         ; Continue with the next marker test.
```

### 00:DDB3

Return from the column reader.

```asm
; Source    M   X   Instruction       Interpretation
00:DDB3  16  16   PLB               ; Restore the bank saved at $DCE9.
00:DDB4  16  16   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/x2-event-review.md`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp.Tests/CameraPaletteSlotTests.cs`

## Open questions

- Static decode and independent stream comparison only. No capture establishes how often slots fill, which actors contribute to every restricted pass or the scheduling of every stage transition.
- CameraEventScanner.Step matches the moving camera bands. InScanOrder keeps a candidate in the first matching band only. The native reader checks the placement marker each time and can retry a failed allocation in a later band. This difference in attempts does not establish a visible difference. CameraEventSpawner uses the $1D18 pool selectively when original slots are enabled.
- The 35 entries establish the inventoried directory size. Neither pass checks the selector against that count locally. The seven immediate-return IDs have no source placements and contain no local retirement logic. Handler-specific lifetimes and dynamic children are outside this review.
