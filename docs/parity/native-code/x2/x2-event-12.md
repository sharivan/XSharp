# X2 — Wheel Gator sunset timer and duplicate retirement

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Exactly one of the 35 type 2 dispatch words, selector $12, reaches $04:DDB0 via $80:F8D0. Wheel Gator (stage 08) has all five placements. Native indices 1, 56, 102 and 114 at (128,656), (1568,1664), (3104,672) and (3264,448) use byte offset $00. Index 135 at (3712,1392) uses $08, starting at zero-based entry four. Coordinates and event indices are decimal. A free controller record is required. Initialization rejects any other occupied record of this selector, regardless of parameter, before loading a 4800-update delay. With the gate clear and HP nonzero, eligible update 4801 after initialization performs the first write. Successive writes are 1201 eligible updates apart. Cursor $00 permits eleven writes, ending at eligible update 16811. Cursor $08 permits seven, ending at update 12007. The final directory test is a hold, with neither retirement nor another write. The program bank of the handler is $04. The absolute directory read uses the normal data bank $06, while the source operand explicitly uses bank $05. All evidence here is static ROM, package and host inspection.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$00 | 1 | Active byte. Admission increments it from zero to one. Ordinary dispatch tests nonzero and restricted dispatch requires bit $80. The allocator and duplicate scan instead test a word including +$01. | `00:DD8B`, `80:D066`, `80:D087`, `00:DAD0`, `08:DE52`, `00:DB5E` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$01 | 1 | Local phase. Zero performs duplicate admission. The survivor increments to one, and all nonzero values run the timed path. | `04:DDB0`, `04:DDCD`, `00:DB5E` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$04 | 2 | Little-endian timer measured in eligible timed dispatches. Initialization writes 4800. Positive counts exclusively decrement. Each completed write reloads 1200. Its high byte replaces the placement X low byte. | `04:DDC5`, `04:DDE4`, `04:DDE9`, `04:DDF7` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$05 | 2 | Integer marker X during allocation, formed from thirteen packed bits. Initialization repurposes these two bytes as timer high and cursor. No range-based retirement is present in this root. | `00:DD81`, `00:DD88`, `04:DDC5`, `04:DDCB` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$06 | 1 | Unsigned byte offset, not a frame number. Starts from the source parameter unchanged. Two byte increments per completed write advance to the next directory word. No bounds clamp or even mask exists here. | `04:DDCB`, `04:DDED`, `04:DDFB`, `04:DE1D`, `04:DE1F` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$08 | 2 | Marker Y copied in whole pixels and unused by the timed path. | `00:DD69`, `00:DD6F` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$0A | 1 | Selector $12. Both dispatcher passes double it. The duplicate census compares the raw selector without comparing the source parameter. | `00:DD75`, `80:D06A`, `80:D08B`, `08:DE59`, `08:DE5C` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$0B | 1 | Packed record byte four. The first four stage 08 placements use zero. The fifth uses $08, skipping four two-byte directory entries. | `00:DD7B`, `04:DDC9` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$0C | 2 | Little-endian offset into bank $7E for the five-byte marker. A duplicate clears the referenced flag when this pointer is nonzero. | `00:DD92`, `00:DB4F`, `00:DB58` |
| Type 2 direct page $1D18 + $10 * i, i = 0..15 | +$0E | 2 | Trailing word cleared along with header words on duplicate retirement. Timer and cursor are not cleared by this operation. | `00:DB62` |
| Low WRAM | $1F2A | 1 | Selects the ordinary pass when zero and the restricted sign-bit pass otherwise. This gate is independent of the timed update check at $1F2C. | `80:CF3C` |
| Low WRAM | $1F2C | 1 | A nonzero low byte pauses the timer and suppresses even the zero-time directory read. | `04:DDD4`, `04:DDD7` |
| Low WRAM | $09FF | 1 | Player HP in bits zero through six. If they are all clear the update pauses even when bit 7 is set. | `04:DDDC`, `04:DDDF` |
| Low WRAM | $0000 + Y | 2 | Temporary candidate address. The counted prefix holds at most fifteen other matching records in two-byte strides. Self can write the next uncounted cell. | `08:DE63`, `08:DE6F`, `08:DE70` |
| Low WRAM | $002C | 2 | Temporary copy of D used to exclude the current record from the census. | `08:DE67`, `08:DE6A` |
| Low WRAM | $03A0 | 64 | Destination within the palette buffer at $0300. Index 80 in two-byte entries through index 111 inclusive. Each completed update writes 32 words. | `04:DE0C`, `04:DE13`, `08:8088` |
| Low WRAM | $00A1 | 1 | Byte incremented once after a complete block. The reviewed consumer treats it as a nonzero request and clears it after starting the transfer. | `04:DE1A`, `08:8079`, `08:8096` |
| Low WRAM | $1FAD | 1 | Stage number used to select the bank-$29 pointer at $D3D1 + 2 * stage. Wheel Gator supplies eight. | `00:DB9A`, `00:DBA1` |
| Low WRAM | $1E5D | 2 | Current integer camera X compared with prior X at $1E7A for a 32-pixel column crossing. | `00:DC5C`, `00:DC66`, `00:DC86`, `00:DCC8` |
| Low WRAM | $1E60 | 2 | Current integer camera Y compared with prior Y at $1E7C. The horizontal admission band starts 32 pixels above this Y and is 288 pixels high. | `00:DC8F`, `00:DCA0`, `00:DCAA`, `00:DCBA` |
| WRAM camera directory | $7E:F800 | 514 | 256 column starts plus the exclusive final pointer. Each little-endian word selects a run of five-byte records in the same WRAM bank. | `00:DBA6`, `00:DBCD`, `00:DC3D`, `00:DD04`, `00:DD09`, `00:DD11` |
| WRAM markers | $7E:FA02 + 5 * index | 5 | One status byte, a Y word at +$01 and a source pointer at +$03. For indices 1, 56, 102, 114 and 135 the corresponding flag addresses are $FA07, $FB1A, $FC00, $FC3C and $FCA5. | `00:DBAB`, `00:DC12`, `00:DC19`, `00:DD34`, `00:DD3D`, `00:DD60`, `00:DD92` |
| ROM bank $29, stage 08 stream begins at $F0B0 | Record +$00 | 7 | Seven-byte events follow a one-byte column header. The low nibble is the type, followed by Y word, selector, parameter and packed X word. Packed X bit 15 ends the column. The five records start at $F0B8, $F259, $F3B4, $F40D and $F4AB. The last uses parameter $08. The second is the last record of its column. | `00:DBB8`, `00:DBE3`, `00:DC2A`, `00:DD4C`, `00:DD72`, `00:DD78`, `00:DD86` |
| ROM bank $06 | $F1A0 | 24 | Eleven little-endian nonnegative offsets $3B18 through $3D98 in $40-byte steps, then $FFFF at byte offset $16. These are additive displacements, not absolute code addresses. Bit 15 stops the writer without retiring it. | `04:DDEF`, `04:DDF2`, `04:DE01` |
| ROM bank $05 | $B100 + directory word | 64 | Long source operand with the fetched displacement added in X. The first and last valid block starts are $05:EC18 and $05:EE98. The loop reads even offsets zero through $3E in each block. | `04:DE04`, `04:DE08`, `04:DE0F`, `04:DE10`, `04:DE16` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8D1` | `B0 DD 04` | encoded | `04:DDB0` | `80:F8D0` | The single selector $12 JSL operand in the X2 type 2 veneer. |
| `04:DDB5` | `4A DE 08` | encoded | `08:DE4A` | `04:DDB4` | Long call to the same-selector census at initialization. |
| `04:DDBD` | `4B DB 00` | encoded | `00:DB4B` | `04:DDBC` | Long tail transfer releasing the duplicate slot and its marker. |
| `80:CF42` | `7F D0` | `80` | `80:D07F` | `80:CF41` | Nonzero $1F2A selects the restricted pass. |
| `80:CF47` | `5E D0` | `80` | `80:D05E` | `80:CF46` | Zero $1F2A selects ordinary dispatch. |
| `80:F85C` | `D0 F8` | `80` | `80:F8D0` | `80:D06E` | Entry $12 of 35 consecutive little-endian words, program bank $80. The restricted JSR at $80:D08F uses the same directory. |
| `29:D3E1` | `B0 F0` | `29` | `29:F0B0` | `00:DBA1` | Stage $08 source stream word at $29:D3D1 + 2 * 8. DBR was loaded with $29 immediately before stage selection. |
| `00:DC9E` | `E9 DC` | `00` | `00:DCE9` | `00:DC9D` | Horizontal crossing calls the column reader. |
| `00:DCD7` | `E9 DC` | `00` | `00:DCE9` | `00:DCD6` | Vertical movement invokes the same column reader ten times. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Long call to allocate a record by the event type. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Third word of the bank-zero allocation directory. Type 2 supplies the doubled index four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F8D0

The only matching veneer in the X2 type 2 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F8D0   8   8   JSL $04DDB0       ; The indexed JSR reaches this veneer with byte A and indexes. The long call changes the program bank to $04 and leaves the data bank unchanged.
80:F8D4   8   8   RTS               ; Return to the indexed dispatcher after the root or its disposal tail returns long.
```

### 04:DDB0

Initialize only the first surviving owner.

```asm
; Source    M   X   Instruction       Interpretation
04:DDB0   8   8   LDX $01           ; Read the byte immediately above the active flag in this 16-byte controller record.
04:DDB2   8   8   BNE $04:DDD0      ; Any nonzero phase bypasses the duplicate scan and enters the timed path.
04:DDB4   8   8   JSL $08DE4A       ; Count other occupied records with the same selector. The helper returns byte indexes.
04:DDB8   8   8   CPY #$00          ; Y counts two bytes per other match.
04:DDBA   8   8   BEQ $04:DDC0      ; Only a zero count starts this controller.
04:DDBC   8   8   JML $00DB4B       ; Tail-transfer to the disposal helper, which returns directly to the veneer. No timer or upload is started for the duplicate.
```

### 04:DDC0

Initialize the wait and byte cursor, then return.

```asm
; Source    M   X   Instruction       Interpretation
04:DDC0   8   8   REP #$20          ; Widen only the accumulator.
04:DDC2  16   8   LDA #$12C0
04:DDC5  16   8   STA $04           ; Load the word delay with $12C0, decimal 4800. It reuses the slot bytes that included X low at +$05.
04:DDC7  16   8   SEP #$20          ; Narrow A again.
04:DDC9   8   8   LDA $0B           ; Read the raw event parameter.
04:DDCB   8   8   STA $06           ; Replace the former X high byte with this unscaled directory byte offset.
04:DDCD   8   8   INC $01           ; Increment phase zero to one.
04:DDCF   8   8   RTL               ; Initialization consumes no countdown tick and does not test HP.
```

### 04:DDD0

Pause or decrement on subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
04:DDD0   8   8   REP #$20          ; Widen A for both masked checks and the timer.
04:DDD2  16   8   SEP #$10          ; Force eight-bit indexes for the first directory read.
04:DDD4  16   8   LDA $1F2C
04:DDD7  16   8   AND #$00FF        ; Keep only the low byte of the word at $1F2C.
04:DDDA  16   8   BNE $04:DE21      ; A nonzero gate leaves both timer and cursor unchanged.
04:DDDC  16   8   LDA $09FF
04:DDDF  16   8   AND #$007F        ; Use only the low seven HP bits. Bit 7 alone does not admit an update.
04:DDE2  16   8   BEQ $04:DE21      ; Zero HP freezes the same state.
04:DDE4  16   8   LDA $04
04:DDE6  16   8   BEQ $04:DDED      ; Only an already-zero timer permits a directory test.
04:DDE8  16   8   DEC A             ; Decrement a positive word by one.
04:DDE9  16   8   STA $04           ; Store the countdown even on the one-to-zero transition.
04:DDEB  16   8   BRA $04:DE21      ; Return without writing this update. The zero path is taken on the next eligible visit.
```

### 04:DDED

Stop on a negative offset or copy exactly 32 words.

```asm
; Source    M   X   Instruction       Interpretation
04:DDED  16   8   LDX $06           ; Read the byte cursor into X without multiplying by two.
04:DDEF  16   8   LDA $F1A0,X       ; Read a little-endian word at DBR:$F1A0 + X. Under DBR=$06 offset $16 is the terminator.
04:DDF2  16   8   BMI $04:DE21      ; Any negative word exits before reload. The cursor and zero timer persist, so the same test can run again.
04:DDF4  16   8   LDA #$04B0
04:DDF7  16   8   STA $04           ; Reload $04B0, decimal 1200, before the copy.
04:DDF9  16   8   REP #$10          ; A stays wide. Widen both indexes for the transfer loop.
04:DDFB  16  16   LDA $06
04:DDFD  16  16   AND #$00FF        ; Discard the byte at +$07 from the widened cursor load.
04:DE00  16  16   TAX
04:DE01  16  16   LDA $F1A0,X       ; Fetch the same directory word again using zero-extended X.
04:DE04  16  16   TAX               ; Use the word as a displacement from the explicit long base $05:B100.
04:DE05  16  16   LDY #$0000        ; Y starts at byte offset zero in the destination.
04:DE08  16  16   LDA $05B100,X     ; Load one word using long indexed addressing. Bank $05 is explicit in the opcode.
04:DE0C  16  16   STA $03A0,Y       ; Store to low WRAM $03A0 + Y, ending at the word at $03DE.
04:DE0F  16  16   INX               ; Two increments advance X by one word.
04:DE10  16  16   INX
04:DE11  16  16   INY               ; Two increments advance Y by one word.
04:DE12  16  16   INY
04:DE13  16  16   CPY #$0040        ; The exclusive destination displacement is $40 bytes.
04:DE16  16  16   BCC $04:DE08      ; Repeat while Y is below 64. The last source access starts at offset plus $3E.
04:DE18  16  16   SEP #$30          ; Narrow A and indexes before publishing the result.
04:DE1A   8   8   INC $00A1         ; Increment the absolute byte at $00A1 once per completed transfer. This schedules work separately from this WRAM copy.
04:DE1D   8   8   INC $06           ; Increment the local cursor once.
04:DE1F   8   8   INC $06           ; Increment it again for the next little-endian word.
```

### 04:DE21

Return from timed and paused paths.

```asm
; Source    M   X   Instruction       Interpretation
04:DE21  16   8   SEP #$30          ; Force both widths to eight bits. Early exits arrive with A16 and the completed-copy path arrives with A8. SEP is the same size on both paths.
04:DE23   8   8   RTL               ; Return to the veneer. The data starting at $04:DE24 is outside this controller.
```

### 08:DE4A

Count all other occupied controllers of the same selector.

```asm
; Source    M   X   Instruction       Interpretation
08:DE4A   8   8   REP #$30          ; Use word A, X and Y for headers, addresses and byte displacement.
08:DE4C  16  16   LDY #$0000        ; Start the result displacement at zero.
08:DE4F  16  16   LDX #$1D18        ; First candidate address is $1D18.
08:DE52  16  16   LDA $0000,X       ; Test the two-byte header, including phase.
08:DE55  16  16   BEQ $08:DE71      ; Skip only when the entire header is zero.
08:DE57  16  16   SEP #$20          ; Use byte A to compare selector bytes.
08:DE59   8  16   LDA $000A,X       ; Load candidate +$0A.
08:DE5C   8  16   CMP $0A           ; Compare with current +$0A. The parameter is not compared.
08:DE5E   8  16   REP #$20          ; Restore word A without changing the comparison result.
08:DE60  16  16   BNE $08:DE71      ; Skip a different selector.
08:DE62  16  16   TXA
08:DE63  16  16   STA $0000,Y       ; Stage the matching address at absolute scratch plus Y before testing for self.
08:DE66  16  16   TDC               ; Read the caller direct-page base.
08:DE67  16  16   STA $002C         ; Save that address for the word comparison.
08:DE6A  16  16   CPX $002C
08:DE6D  16  16   BEQ $08:DE71      ; Do not count the current record. Its provisional scratch write lies outside the counted prefix unless overwritten by a later match.
08:DE6F  16  16   INY               ; Advance Y twice per other match. At most 15 other records give Y=$1E.
08:DE70  16  16   INY
08:DE71  16  16   TXA
08:DE72  16  16   CLC
08:DE73  16  16   ADC #$0010        ; Advance to the next $10-byte slot.
08:DE76  16  16   TAX
08:DE77  16  16   CMP #$1E18        ; The exclusive end is $1E18.
08:DE7A  16  16   BCC $08:DE52      ; Continue while the candidate is below the end.
08:DE7C  16  16   SEP #$30          ; Return with byte widths. Every possible Y result fits in a byte.
08:DE7E   8   8   RTL
```

### 00:DB4B

Release duplicate admission and clear selected header words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Make A a byte for the optional marker reset.
00:DB4D   8   8   REP #$10          ; Use 16-bit X for the WRAM address.
00:DB4F   8  16   LDX $0C           ; Read the little-endian marker pointer at slot +$0C.
00:DB51   8  16   BEQ $00:DB5C      ; No link skips the external reset.
00:DB53   8  16   PHB               ; Preserve the incoming data bank.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily map absolute references into bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear one byte at $7E:X to rearm the WRAM marker.
00:DB5B   8  16   PLB               ; Restore the previous bank.
00:DB5C   8  16   REP #$20          ; Clear local words using A16.
00:DB5E  16  16   STZ $00           ; Clear the active flag and phase together.
00:DB60  16  16   STZ $02           ; Clear the word at +$02.
00:DB62  16  16   STZ $0E           ; Clear the final word at +$0E. No bulk record erase occurs.
00:DB64  16  16   SEP #$20          ; Return with A8 and X16. The next controller iteration normalizes both widths.
00:DB66   8  16   RTL               ; The JML disposal path returns to $80:F8D4.
```

### 00:8036

Startup establishes the default data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Enter with 16-bit A and indexes from REP #$30 at $00:801E. The relocation loop through BPL at $00:8034 leaves those widths intact. SEP #$30 now narrows both for the bank selection.
00:8038   8   8   LDA #$06          ; Select bank $06.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR=$06. The event reader temporarily changes DBR and restores it. The root itself contains no PLB.
```

### 80:CF3C

Select the restricted controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF3C   8   8   LDX $1F2A         ; Read the byte scheduler gate at $1F2A.
80:CF3F   8   8   BEQ $80:CF46      ; Zero selects the normal pass.
80:CF41   8   8   JSR $D07F         ; Nonzero selects sign-only dispatch.
80:CF44   8   8   BRA $80:CF49      ; Skip the ordinary pass after the restricted one.
```

### 80:CF46

Ordinary controller scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:CF46   8   8   JSR $D05E         ; Call the regular pass when $1F2A is clear.
```

### 80:D05E

Ordinary ascending controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20          ; Make A16 for the direct-page address.
80:D060  16   8   LDA #$1D18        ; Start at $1D18.
80:D063  16   8   TCD               ; Set D to the slot address for this iteration.
80:D064  16   8   SEP #$30          ; Normalize both widths before reading the slot, including after a wide-index disposal exit.
80:D066   8   8   LDA $00           ; Read only the low active byte.
80:D068   8   8   BEQ $80:D071      ; Zero skips this slot. A freshly admitted value of one is dispatched.
80:D06A   8   8   LDA $0A           ; Load the event selector from +$0A.
80:D06C   8   8   ASL A             ; Double the selector as a byte offset into the bank-local word table.
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; Indexed JSR through $80:F838. Selector $12 gives displacement $24 and uses $80:F85C.
80:D071   8   8   REP #$21          ; Set A16 and clear carry. The duplicate path can still have X16 here. No index operand occurs before the next SEP.
80:D073  16   8   TDC               ; Recover the current slot address.
80:D074  16   8   ADC #$0010        ; Advance by the 16-byte record stride.
80:D077  16   8   CMP #$1E18        ; Stop at exclusive $1E18.
80:D07A  16   8   BCC $80:D063      ; Continue through $1E08 in ascending order.
80:D07C  16   8   SEP #$30          ; Narrow both widths on exit.
80:D07E   8   8   RTS
```

### 80:D07F

Restricted ascending controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20          ; Make A16 for the direct-page address.
80:D081  16   8   LDA #$1D18        ; Start at $1D18.
80:D084  16   8   TCD               ; Set D to the slot address for this iteration.
80:D085  16   8   SEP #$30          ; Normalize both widths before reading the slot, including after a wide-index disposal exit.
80:D087   8   8   LDA $00           ; Read only the low active byte.
80:D089   8   8   BPL $80:D092      ; Skip every value with bit 7 clear, including the ordinary $01 marker used here.
80:D08B   8   8   LDA $0A           ; Load the event selector from +$0A.
80:D08D   8   8   ASL A             ; Double the selector as a byte offset into the bank-local word table.
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Indexed JSR through $80:F838. Selector $12 gives displacement $24 and uses $80:F85C.
80:D092   8   8   REP #$21          ; Set A16 and clear carry. The duplicate path can still have X16 here. No index operand occurs before the next SEP.
80:D094  16   8   TDC               ; Recover the current slot address.
80:D095  16   8   ADC #$0010        ; Advance by the 16-byte record stride.
80:D098  16   8   CMP #$1E18        ; Stop at exclusive $1E18.
80:D09B  16   8   BCC $80:D084      ; Continue through $1E08 in ascending order.
80:D09D  16   8   SEP #$30          ; Narrow both widths on exit.
80:D09F   8   8   RTS
```

### 00:DB8B

Build a column index and five-byte WRAM markers from the bank-$29 event stream.

```asm
; Source    M   X   Instruction       Interpretation
00:DB8B   8   8   PHB               ; Preserve DBR, D and P before using scanner scratch.
00:DB8C   8   8   PHD
00:DB8D   8   8   PHP
00:DB8E   8   8   REP #$20
00:DB90  16   8   LDA #$0000
00:DB93  16   8   TCD               ; Use direct page zero.
00:DB94  16   8   SEP #$30          ; Narrow both registers for stage selection.
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Set DBR=$29 for the stage directory and event stream.
00:DB9A   8   8   LDA $1FAD         ; Read the stage number.
00:DB9D   8   8   ASL A             ; Multiply by two for a little-endian pointer table.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20          ; Widen A, keeping the byte index.
00:DBA1  16   8   LDA $D3D1,X       ; Stage $08 indexes $29:D3E1 and selects $29:F0B0.
00:DBA4  16   8   STA $10           ; Keep the stream pointer in direct-page scratch.
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; Initial pointer directory destination is $7E:F800.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18           ; The first five-byte runtime event record is at $7E:FA02.
00:DBB0  16   8   STZ $00
00:DBB2  16   8   DEC $00           ; Initialize previous column to $FFFF.
00:DBB4  16   8   REP #$30          ; Use word widths for cursor arithmetic.
00:DBB6  16  16   LDA ($10)
00:DBB8  16  16   AND #$00FF        ; Mask the column header to one byte.
00:DBBB  16  16   STA $02           ; Retain its value for filling the column directory.
00:DBBD  16  16   INC $10           ; Skip the single header byte.
00:DBBF  16  16   CMP $00
00:DBC1  16  16   BEQ $00:DC31      ; A repeated column marks the end of the source stream.
00:DBC3  16  16   SEP #$20
00:DBC5   8  16   LDA #$7E
00:DBC7   8  16   PHA
00:DBC8   8  16   PLB               ; Select WRAM for the column pointer list.
00:DBC9   8  16   REP #$20
00:DBCB  16  16   LDA $18
00:DBCD  16  16   STA ($14)         ; Write the current marker pointer, including through empty columns.
00:DBCF  16  16   INC $14           ; Advance the column pointer address twice.
00:DBD1  16  16   INC $14
00:DBD3  16  16   INC $00           ; Move to the next column number.
00:DBD5  16  16   LDA $00
00:DBD7  16  16   CMP $02
00:DBD9  16  16   BNE $00:DBCB      ; Continue through the selected column.
00:DBDB  16  16   SEP #$20
00:DBDD   8  16   LDA #$29
00:DBDF   8  16   PHA
00:DBE0   8  16   PLB               ; Restore bank $29 for the next event record.
00:DBE1   8  16   REP #$20
00:DBE3  16  16   LDX $10           ; Save the seven-byte source record address in X.
00:DBE5  16  16   LDA ($10)
00:DBE7  16  16   AND #$00FF        ; Extract the complete first source byte.
00:DBEA  16  16   STA $04           ; Save it at scratch +$04.
00:DBEC  16  16   INC $10           ; Advance from the event header to Y.
00:DBEE  16  16   LDA ($10)
00:DBF0  16  16   STA $06           ; Save the integer Y word.
00:DBF2  16  16   INC $10
00:DBF4  16  16   INC $10
00:DBF6  16  16   PHB               ; Preserve DBR before switching to WRAM.
00:DBF7  16  16   SEP #$20
00:DBF9   8  16   LDA #$7E
00:DBFB   8  16   PHA
00:DBFC   8  16   PLB               ; Select bank $7E for the output marker.
00:DBFD   8  16   REP #$20
00:DBFF  16  16   LDA ($18)
00:DC01  16  16   AND #$00FF
00:DC04  16  16   CMP #$0087
00:DC07  16  16   BEQ $00:DC0E      ; Preserve a preexisting marker flag $87. Otherwise initialize the status before storing Y.
00:DC09  16  16   LDA #$0000
00:DC0C  16  16   STA ($18)         ; Clear the first word. The next write replaces the second byte.
00:DC0E  16  16   INC $18
00:DC10  16  16   LDA $06
00:DC12  16  16   STA ($18)         ; Store integer Y at marker +$01.
00:DC14  16  16   INC $18
00:DC16  16  16   INC $18
00:DC18  16  16   TXA               ; Recover the source event pointer.
00:DC19  16  16   STA ($18)         ; Store it at marker +$03.
00:DC1B  16  16   INC $18
00:DC1D  16  16   INC $18
00:DC1F  16  16   PLB               ; Restore the stream bank after advancing the marker cursor by five.
00:DC20  16  16   INC $10
00:DC22  16  16   INC $10
00:DC24  16  16   INC $10
00:DC26  16  16   LDA ($10)         ; Read from the high byte of packed X.
00:DC28  16  16   INC $10
00:DC2A  16  16   AND #$0080        ; Bit $80 there marks the final record of this column.
00:DC2D  16  16   BEQ $00:DBE3      ; If clear continue with another seven-byte event under the same header.
00:DC2F  16  16   BRA $00:DBB6      ; Otherwise fetch another column header.
```

### 00:DC31

Finish the column directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DC31  16  16   SEP #$20
00:DC33   8  16   LDA #$7E
00:DC35   8  16   PHA
00:DC36   8  16   PLB               ; Select WRAM again.
00:DC37   8  16   REP #$20
00:DC39  16  16   LDA $00
00:DC3B  16  16   LDA $18
00:DC3D  16  16   STA ($14)         ; Fill remaining directory words with the exclusive marker end.
00:DC3F  16  16   INC $14
00:DC41  16  16   INC $14
00:DC43  16  16   INC $00           ; Increment the column counter.
00:DC45  16  16   LDA $00
00:DC47  16  16   CMP #$0100        ; Include the sentinel pointer for column 256.
00:DC4A  16  16   BNE $00:DC3B      ; Continue until the final pointer has been stored.
00:DC4C  16  16   PLP               ; Restore the status saved before initialization.
```

### 00:DC50

Select a leftward column when horizontal scroll crosses a boundary.

```asm
; Source    M   X   Instruction       Interpretation
00:DC50   8   8   PHB               ; Save bank, direct page and flags for the camera scan.
00:DC51   8   8   PHD
00:DC52   8   8   PHP
00:DC53   8   8   REP #$30          ; Use word A and indexes.
00:DC55  16  16   LDA #$0000
00:DC58  16  16   TCD               ; Use direct page zero.
00:DC59  16  16   LDA $1E7A
00:DC5C  16  16   CMP $1E5D
00:DC5F  16  16   BMI $00:DC77      ; A negative old-minus-current result selects the rightward case.
00:DC61  16  16   AND #$FFE0        ; Align the previous X to a 32-pixel column.
00:DC64  16  16   STA $00           ; Save the aligned value.
00:DC66  16  16   LDA $1E5D
00:DC69  16  16   AND #$FFE0        ; Align current X.
00:DC6C  16  16   CMP $00
00:DC6E  16  16   BEQ $00:DCA0      ; The same column leaves only vertical scanning.
00:DC70  16  16   LDA $1E5D
00:DC73  16  16   STA $00           ; Use current X as the left edge to admit.
00:DC75  16  16   BRA $00:DC8F      ; Join the common 288-pixel-high scan.
```

### 00:DC77

Check the rightward column before a vertical band.

```asm
; Source    M   X   Instruction       Interpretation
00:DC77  16  16   AND #$FFE0
00:DC7A  16  16   STA $00           ; Save the old aligned X.
00:DC7C  16  16   LDA $1E5D
00:DC7F  16  16   AND #$FFE0
00:DC82  16  16   CMP $00
00:DC84  16  16   BEQ $00:DCA0      ; Skip the horizontal pass if the aligned coordinate did not change.
00:DC86  16  16   LDA $1E5D
00:DC89  16  16   CLC
00:DC8A  16  16   ADC #$0100        ; Select new X plus 256 pixels.
00:DC8D  16  16   STA $00           ; Store the entering right-side column coordinate.
00:DC8F  16  16   LDA $1E60
00:DC92  16  16   SEC
00:DC93  16  16   SBC #$0020        ; Start the horizontal scan 32 pixels above the camera.
00:DC96  16  16   STA $02           ; Set the top of the admission band.
00:DC98  16  16   LDA #$0120
00:DC9B  16  16   STA $04           ; Use height $0120, decimal 288.
00:DC9D  16  16   JSR $DCE9         ; Visit the horizontal column first.
00:DCA0  16  16   LDA $1E60
00:DCA3  16  16   CMP $1E7C
00:DCA6  16  16   BEQ $00:DCE5      ; No vertical change ends the scan.
00:DCA8  16  16   BPL $00:DCBA      ; A nonnegative nonzero difference selects the lower band.
00:DCAA  16  16   LDA $1E60
00:DCAD  16  16   SEC
00:DCAE  16  16   SBC #$0020
00:DCB1  16  16   STA $02           ; For upward motion set top to current Y minus 32.
00:DCB3  16  16   LDA #$0020
00:DCB6  16  16   STA $04           ; Set height to 32.
00:DCB8  16  16   BRA $00:DCC8      ; Jump to the ten-column loop.
```

### 00:DC4D

Leave the stage directory builder.

```asm
; Source    M   X   Instruction       Interpretation
00:DC4D   8   8   PLD               ; Restore D and the original DBR. PLD, PLB and RTS have fixed lengths regardless of restored M and X.
00:DC4E   8   8   PLB
00:DC4F   8   8   RTS
```

### 00:DCBA

Scan ten columns for vertical changes.

```asm
; Source    M   X   Instruction       Interpretation
00:DCBA  16  16   LDA $1E60
00:DCBD  16  16   CLC
00:DCBE  16  16   ADC #$00F0        ; The downward band starts at current Y plus 240.
00:DCC1  16  16   STA $02           ; Set its top.
00:DCC3  16  16   LDA #$0020
00:DCC6  16  16   STA $04           ; Use band height 32.
00:DCC8  16  16   LDA $1E5D
00:DCCB  16  16   SEC
00:DCCC  16  16   SBC #$0020        ; Start at current X minus 32 for either vertical direction.
00:DCCF  16  16   STA $00           ; Store the first X coordinate.
00:DCD1  16  16   LDA #$000A
00:DCD4  16  16   STA $06           ; Set the ten-column count.
00:DCD6  16  16   JSR $DCE9         ; Scan one column with the previously selected vertical band.
00:DCD9  16  16   LDA $00
00:DCDB  16  16   CLC
00:DCDC  16  16   ADC #$0020        ; Move 32 pixels right.
00:DCDF  16  16   STA $00           ; Store the next X.
00:DCE1  16  16   DEC $06           ; Decrement the remaining columns.
00:DCE3  16  16   BNE $00:DCD6      ; Loop for all ten columns.
00:DCE5  16  16   PLP               ; Restore P at the shared scan exit.
```

### 00:DCE6

Leave the scrolling admission routine.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE6   8   8   PLD               ; Restore D and DBR, then return. The restored widths have no effect on these encodings.
00:DCE7   8   8   PLB
00:DCE8   8   8   RTS
```

### 00:DCE9

Column lookup bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE9  16  16   PHB               ; Save caller bank.
00:DCEA  16  16   SEP #$20
00:DCEC   8  16   LDA #$7E
00:DCEE   8  16   PHA
00:DCEF   8  16   PLB               ; Select WRAM bank $7E.
00:DCF0   8  16   REP #$20
00:DCF2  16  16   LDA $00
00:DCF4  16  16   AND #$FFE0        ; Align the X coordinate down to a multiple of 32.
00:DCF7  16  16   BIT #$E000
00:DCFA  16  16   BEQ $00:DCFF      ; Accept only aligned values below $2000, covering 256 columns.
00:DCFC  16  16   JMP $DDB3         ; Out-of-range values take the common return.
```

### 00:DCFF

Resolve the half-open marker interval for one column.

```asm
; Source    M   X   Instruction       Interpretation
00:DCFF  16  16   LSR A             ; Shift the aligned pixel coordinate right four times, yielding twice the column number.
00:DD00  16  16   LSR A
00:DD01  16  16   LSR A
00:DD02  16  16   LSR A
00:DD03  16  16   CLC
00:DD04  16  16   ADC #$F800        ; Index the word directory at $7E:F800.
00:DD07  16  16   STA $10           ; Keep the directory address.
00:DD09  16  16   LDA ($10)
00:DD0B  16  16   STA $14           ; Cache the first marker pointer.
00:DD0D  16  16   INC $10           ; Advance two bytes to the adjacent pointer.
00:DD0F  16  16   INC $10
00:DD11  16  16   LDA ($10)
00:DD13  16  16   STA $10           ; Cache that pointer as the exclusive end.
00:DD15  16  16   LDY #$0001        ; Offset one addresses marker Y.
00:DD18  16  16   LDA $14
00:DD1A  16  16   CMP $10
00:DD1C  16  16   BNE $00:DD21      ; A nonempty interval proceeds to the band test.
00:DD1E  16  16   JMP $DDB3         ; An empty or exhausted interval returns.
```

### 00:DD21

Find the first in-band row.

```asm
; Source    M   X   Instruction       Interpretation
00:DD21  16  16   LDA ($14),Y
00:DD23  16  16   SEC
00:DD24  16  16   SBC $02           ; Subtract the top of the band from marker Y modulo 65536.
00:DD26  16  16   CMP $04
00:DD28  16  16   BCC $00:DD34      ; Unsigned difference below height is inside.
00:DD2A  16  16   LDA $14
00:DD2C  16  16   CLC
00:DD2D  16  16   ADC #$0005        ; Otherwise advance by the five-byte marker stride.
00:DD30  16  16   STA $14           ; Save the new pointer.
00:DD32  16  16   BRA $00:DD1A      ; Compare against the exclusive end.
```

### 00:DD34

Read the availability flag and route by the event type.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)
00:DD36  16  16   AND #$00FF        ; Low byte is the marker status.
00:DD39  16  16   BNE $00:DD98      ; A nonzero flag skips allocation.
00:DD3B  16  16   INY               ; Two increments advance Y from one to three.
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Load the bank-$29 source pointer from marker +$03.
00:DD3F  16  16   STA $18           ; Store it in direct-page scratch.
00:DD41  16  16   PHB               ; Preserve bank $7E.
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Use DBR=$29 for event source data.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; The low nibble of source byte zero selects event type.
00:DD4F  16  16   ASL A             ; Convert the type to a word displacement.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; Type 2 passes X=$0004 to the allocator directory. Both relevant exits return A8 with X16.
```

### 00:DD55

Install the marker and copy the source fields on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; Full controller bank skips the flag write and the slot initialization.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Select WRAM to mark this row.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Set marker status to one.
00:DD62   8  16   PLB               ; Restore $29 for source reads. Absolute slot accesses in low RAM use the bank mirror.
00:DD63   8  16   LDY #$0001        ; Begin with byte one of the seven-byte source event.
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy integer Y low to slot +$08.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Copy Y high to +$09.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy source byte three to selector +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy byte four as the raw +$0B parameter.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy integer X low to slot +$05.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Keep the low five bits of the packed high byte. Column-end metadata does not become part of X.
00:DD88   8  16   STA $0006,X       ; Store X high at +$06 until controller initialization replaces it.
00:DD8B   8  16   INC $0000,X       ; Increment the low header byte to one. Phase +$01 remains zero after the allocator word test.
00:DD8E   8  16   REP #$20          ; Widen A for the marker link.
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Store the WRAM marker address at +$0C for possible release.
```

### 00:DD95

Advance to the next marker after a spawn, failed attempt or prior activation.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95  16  16   REP #$20          ; Force word A after the allocation branch. This instruction also accepts the A8 failure path.
00:DD97  16  16   PLB               ; Restore the bank used by the WRAM directory.
00:DD98  16  16   LDA $14
00:DD9A  16  16   CLC
00:DD9B  16  16   ADC #$0005        ; Advance five bytes, including when a nonzero status skipped the allocation.
00:DD9E  16  16   STA $14           ; Save the updated marker pointer.
00:DDA0  16  16   CMP $10
00:DDA2  16  16   BEQ $00:DDB3      ; Stop at the end of this column.
00:DDA4  16  16   LDY #$0001        ; Restore Y to the marker height offset.
00:DDA7  16  16   LDA ($14),Y
00:DDA9  16  16   SEC
00:DDAA  16  16   SBC $02
00:DDAC  16  16   CMP $04
00:DDAE  16  16   BCS $00:DDB3      ; After the first in-band row, stop at the first out-of-band result.
00:DDB0  16  16   JMP $DD34         ; Continue checking status on the next in-band row.
```

### 00:DDB3

Column scan return.

```asm
; Source    M   X   Instruction       Interpretation
00:DDB3  16  16   PLB               ; Restore the bank saved by $00:DCE9.
00:DDB4  16  16   RTS
```

### 00:DA70

Dispatch the already doubled event type.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Force word A and indexes.
00:DA72  16  16   JMP ($DA75,X)     ; Program-bank indirect jump. The type 2 byte offset $04 resolves $00:DA79 to $00:DACB.
```

### 00:DACB

Allocate the lowest free type 2 controller slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30          ; Select word widths for the header and pointer.
00:DACD  16  16   LDX #$1D18        ; Start at $1D18.
00:DAD0  16  16   LDA $0000,X       ; Read the entire header, not just the byte used for ordinary dispatch.
00:DAD3  16  16   BEQ $00:DAFF      ; Zero word returns success with X at the free slot.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance by 16 bytes.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; Check exclusive $1E18 after each occupied slot.
00:DADE  16  16   BCC $00:DAD0      ; Repeat within the sixteen records.
00:DAE0  16  16   SEP #$20          ; Narrow A, leave indexes wide.
00:DAE2   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
00:DAE4   8  16   RTL
```

### 00:DAFF

Successful search preserves the candidate pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. The caller therefore falls through its BNE with byte A and 16-bit X.
00:DB01   8  16   RTL
```

### 08:8079

One CPU-side consumer of the pending palette request.

Executed from `7E:2079` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8079  7E:2079   8  16   LDA $A1           ; Here D is zero, A is a byte and indexes were widened by $08:8043. This tests the shared request written through absolute $00A1 by the event.
08:807B  7E:207B   8  16   BEQ $08:809A      ; Zero skips this transfer block.
08:807D  7E:207D   8  16   STZ $2121         ; Reset the destination index.
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301         ; Select the palette data port for channel zero.
08:8085  7E:2085   8  16   LDY #$0300
08:8088  7E:2088   8  16   STY $4302         ; Load the source address $0300. Its full buffer includes the range changed by this controller.
08:808B  7E:208B   8  16   LDY #$0200
08:808E  7E:208E   8  16   STY $4305         ; Set a $0200-byte transfer length.
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B         ; Start channel zero. Multiple pending requests are consumed by one nonzero test here.
08:8096  7E:2096   8  16   STZ $A1           ; Clear the shared request byte.
08:8098  7E:2098   8  16   STZ $A2           ; Also clear the adjacent byte.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-level-animation.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/event-activation-source.json`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharpShared/Engine/Levels/PaletteAnimationData.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp.Tests/PaletteAnimationEntityTests.cs`
- `tools/levels/palette_programs.py`

## Open questions

- The five packaged env_palette_animation instances share animations/gator-sunset.json, use InitialDelay=4800, StartFrame values 0,0,0,0,4, camera-column admission, Respawnable=false and KillOnOffscreen=false. The packaged program has eleven 1201-update entries, FirstColor=80 and LoopFrame=-1. The data describe controller timing. A visible first change or exact upload schedule has not been measured here.
- PaletteAnimation.OnPostSpawn tests another living, non-removing entity with the same Program and layout. The ROM checks the occupied header word and selector only, including slots whose initialization has not run. With two newly queued matching records and no earlier owner, ascending native dispatch discards the first and lets the later one initialize. An equivalent simultaneous host spawn order has not been demonstrated.
- Native duplicate disposal releases its WRAM marker when +$0C is nonzero. CameraEventSpawner.Scan skips dead non-respawnable entities unless killed offscreen. The packaged placements disable respawning and OnPostSpawn uses Kill for duplicates. Whether a practical re-entry after losing the original owner differs is unresolved, since reaching the native terminator leaves the owner alive. The managed 16-slot reservation also depends on UseOriginalObjectSlots.
- PaletteAnimation.AdvanceSequence uses Enabled, player life and configured activation bounds. It does not locally read an equivalent of $1F2C. External scheduling may suppress updates. Native $04:DDD0 has no direct $1F38 graphics-work test, unlike the other palette actor discussed in native-level-animation.md. No claim of global timing equivalence is made.
- PaletteSequenceControl represents delay with negative Remaining and stops on Remaining=1 at the final nonlooping frame. The native cursor instead advances to $16, spends the final 1200 decrements and then repeatedly reads the negative sentinel with timer zero. The two hold the last output through different internal states. No runtime fault follows from that distinction alone.
- The camera reader evidence covers an already built WRAM stream and scrolling admission. Startup population order, reset by stage transitions, every scheduler path into the dispatcher and the timing of CPU requests relative to display updates were not measured. The program-bank $80 dispatcher mirrors the bank-$00 ROM bytes. Bank $06 is inherited by the directory lookup, consistent with startup and the reviewed package offsets.
