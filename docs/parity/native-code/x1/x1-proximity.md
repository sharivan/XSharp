# X1 — Event ownership, four slot pools and proximity retirement

X1 USA 1.0 review, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Bank $80 addresses also map to the bank $00 code offsets used in the source receipts. A level rebuild indexes seven-byte ROM entries by 32-pixel columns and expands each into five bytes of WRAM. The scanner claims a placement only after its selected pool yields a zero word. A separate pointer lets a controller rearm a placement before clearing its slot. Gun Volt uses that path for rejected approaches and camera exits, and skips rearming on the lethal branch. XSharp can distinguish failure to reserve, release with reentry and release without reentry. A static pass from the words at $85:82C2 + 2*stage for stages $00..$0C reached the following pointer exactly at each repeated-column terminator. It found 1,147 entries across 840 populated columns, all with X >> 5 equal to the column and nondecreasing Y within that column. Counts by low nibble 0..3 were 87, 62, 417 and 581. Stage $03 had the largest list at 156 records. Stage $00 record 8 (zero-based) at $85:8322 maps to $7E:FA2A and selects pool 3, ID $29, parameter zero at (720,354). This traces a concrete placement to the controller without assuming its runtime slot. The stage $00 follow-up drives the $80:9A96 caller at file $001A96 through $80:9AA0 exclusive. Age zero ends at marker 57's first dispatch after a supplied right-edge scan. The camera starts at (3936,256) under the CP1 limits at $86:A80F. Initial idle X=4064 Y=352, 69 Right inputs, one Left, 26 Left with Dash, then neutral put the camera at X=4031 on 68 and X=4032 on 69. That crossing admits marker 60 ($85:84B7, file $0284B7) in $0EA8. Its first body step is 70 and first projectile request 185. The slot writer is $82:A043 under the producer's D. The cleanup at $82:83A5 precedes later carrier requests within the same scheduler call.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $7E:F800 | 514 | 257 little-endian word pointers into bank $7E. Entries c and c+1 delimit the half-open range for column c. Identical adjacent pointers mean an empty column. | `80:DBC9`, `80:DC39`, `80:DD0C`, `80:DD11`, `80:DD19` |
| WRAM placement at $7E:FA02 + 5*n | +$00 | 1 | State. Zero permits a claim, 1 marks a successful allocation, any nonzero value blocks rescanning. The builder preserves $87 unless separately cleared. | `80:DC00`, `80:DC08`, `80:DD3C`, `80:DD75`, `82:8381`, `82:8394` |
| WRAM placement at $7E:FA02 + 5*n | +$01 | 2 | Integer Y in pixels. The ordered column scan checks this word before reading the source pointer. | `80:DC0E`, `80:DD29`, `80:DDBC` |
| WRAM placement at $7E:FA02 + 5*n | +$03 | 2 | Little-endian address in source bank $85. It points to the event header, excluding the column-number byte. | `80:DBDF`, `80:DC15`, `80:DD45` |
| Bank $85 source event, 7 bytes | +$00 | 1 | Header. Bits 7..3 form the unsigned threshold operand. Bits 3..0 supply the pool selector. Only selectors 0 to 3 occurred in the checked stages. | `80:DBE1`, `80:DD52`, `80:DD54`, `80:DD61` |
| Bank $85 source event, 7 bytes | +$01 | 2 | Integer Y copied first to the lookup record and then from the source to the spawned slot. | `80:DBEA`, `80:DD7B`, `80:DD81` |
| Bank $85 source event, 7 bytes | +$03 | 1 | Controller ID in the selected pool. | `80:DD87`, `80:DD8A` |
| Bank $85 source event, 7 bytes | +$04 | 1 | Controller-specific parameter. | `80:DD8D`, `80:DD90` |
| Bank $85 source event, 7 bytes | +$05 | 2 | Low 13 bits are integer X. Bit 15 ends this column. Bits 13 and 14 are excluded from the spawned coordinate. | `80:DC22`, `80:DC26`, `80:DD93`, `80:DD99`, `80:DD9B` |
| Scanner direct page D = 0 | +$00 | 2 | Candidate camera scan X, measured in pixels. | `80:DCE7`, `80:DCFA` |
| Scanner direct page D = 0 | +$02 | 2 | Top of the current scan strip in pixels. | `80:DD2C`, `80:DDBF` |
| Scanner direct page D = 0 | +$04 | 2 | Unsigned height of the strip in pixels, upper bound excluded. | `80:DD2E`, `80:DDC1` |
| Scanner direct page D = 0 | +$10 | 2 | Initially addresses the column index, then holds the exclusive end of the event run in bank $7E. | `80:DD0F`, `80:DD1B`, `80:DD22`, `80:DDB5` |
| Scanner direct page D = 0 | +$14 | 2 | Current event address in bank $7E. The scanner advances by five per record. | `80:DD13`, `80:DD38`, `80:DD75`, `80:DDA5`, `80:DDB3` |
| Scanner direct page D = 0 | +$18 | 2 | Current event source address used under DB = $85. | `80:DD47`, `80:DD52`, `80:DD5F` |
| WRAM | $1FFE | 1 | Admission limit from the low byte of $1F20 shifted left four. Header values masked with $F8 may equal this limit. | `80:DC58`, `80:DD56` |
| Selected slot at X during spawn or D during update | +$00 | 2 | Allocation requires the entire word zero. A successful claim increments the low activity byte only. The high byte is the phase used by Gun Volt. | `82:82BE`, `82:82D8`, `82:830C`, `82:8326`, `80:DDA0`, `80:D508`, `82:D9EC`, `82:839A` |
| Selected slot at X during spawn or D during update | +$05 | 2 | Integer X used in the camera and approach comparisons. | `80:DD96`, `80:DD9D`, `82:8071`, `82:DA5E` |
| Selected slot at X during spawn or D during update | +$08 | 2 | Integer Y used in the camera comparison. | `80:DD7E`, `80:DD84`, `82:8080` |
| Selected slot at X during spawn or D during update | +$0A | 1 | Pool-specific ID. Enemy ID $29 indexes the Gun Volt stub. | `80:DD8A`, `80:D556` |
| Selected slot at X during spawn or D during update | +$0B | 1 | Parameter copied from source +4. Gun Volt bit 7 bypasses both approach rejection and proximity retirement. | `80:DD90`, `82:DA13`, `82:DA58` |
| Selected slot at X during spawn or D during update | +$0C | 2 | Address of the state byte in bank $7E, with zero treated as unlinked by the rearming service. This value survives common slot clearing. | `80:DDA7`, `82:8376`, `82:838B` |
| WRAM | $1E4D | 2 | Camera left in pixels. The unbiased X interval is [-64,320) relative to the left edge with 16-bit wrap. | `82:8073`, `82:807A` |
| WRAM | $1E50 | 2 | Camera top in pixels. The unbiased Y interval is [-64,288) relative to the top edge with 16-bit wrap. | `82:8082`, `82:8089` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:90BE` | `70 DB` | `80` | `80:DB70` | `80:90BD` | Conditional reset before level preparation. |
| `80:90C1` | `B4 9D` | `80` | `80:9DB4` | `80:90C0` | Level preparation with a tail jump to the index builder. |
| `80:9E7C` | `87 DB` | `80` | `80:DB87` | `80:9E7B` | Final preparation jump to build column ranges and placements. |
| `85:82C2` | `E2 82` | `85` | `85:82E2` | `80:DB9D` | Stage $00 stream. DB = $85 and the word offset is stage * 2. |
| `85:82DA` | `6D A5` | `85` | `85:A56D` | `80:DB9D` | Stage $0C stream at table offset $18, the last stream checked. |
| `80:DCA6` | `F1 DC` | `80` | `80:DCF1` | `80:DCA5` | Single-column scan. |
| `80:DCDF` | `F1 DC` | `80` | `80:DCF1` | `80:DCDE` | Vertical strip loop shares the same scan. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Long call to the four-way pool dispatcher. |
| `82:82B1` | `B9 82` | `82` | `82:82B9` | `82:82AE` | Pool 0, 16 slots at $1628 with stride $30. |
| `82:82B3` | `D3 82` | `82` | `82:82D3` | `82:82AE` | Pool 1, 31 slots at $1928 with stride $20. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Pool 2, 16 slots at $1D08 with stride $10. |
| `82:82B7` | `21 83` | `82` | `82:8321` | `82:82AE` | Pool 3, 15 slots at $0E68 with stride $40. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Active enemy slot dispatch. |
| `80:F945` | `94 FA` | `80` | `80:FA94` | `80:D55A` | Word at $F8F3 + 2 * $29 for the selected ID. |
| `80:FA95` | `E8 D9 82` | encoded | `82:D9E8` | `80:FA94` | Bank $82 Gun Volt controller. |
| `82:DA25` | `2D DA` | `82` | `82:DA2D` | `82:D9EE` | State offset zero initializes Gun Volt and reaches the side check at $DA58. |
| `82:DA0C` | `98 83 82` | encoded | `82:8398` | `82:DA0B` | Lethal path removes the slot alone. |
| `82:DA18` | `6E 80 82` | encoded | `82:806E` | `82:DA17` | Common camera rectangle test. |
| `82:DA22` | `87 83 82` | encoded | `82:8387` | `82:DA21` | Distance removal also reopens the event. |
| `82:DA6A` | `87 83 82` | encoded | `82:8387` | `82:DA69` | Rejected initial approach also reopens the event. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:90B8

One startup path conditionally clears the event workspace before level preparation.

```asm
; Source    M   X   Instruction       Interpretation
80:90B8   8   8   LDA $1F82         ; Read the startup flag in byte mode.
80:90BB   8   8   BNE $80:90C0      ; A nonzero value bypasses the clear and continues to level preparation.
80:90BD   8   8   JSR $DB70         ; Clear the event workspace including any saved markers.
80:90C0   8   8   JSR $9DB4         ; Enter the preparation routine whose final jump selects the builder.
```

### 80:9E7B

Tail transfer to build the lookup tables.

```asm
; Source    M   X   Instruction       Interpretation
80:9E7B   8   8   JMP $DB87         ; Use the existing two-byte return address.
```

### 80:DB70

Clear 1,024 bytes from $7E:FA02 through $7E:FE01 inclusive.

```asm
; Source    M   X   Instruction       Interpretation
80:DB70   8   8   PHB
80:DB71   8   8   PHD
80:DB72   8   8   LDA #$7E          ; Set DB to WRAM bank $7E via the stack.
80:DB74   8   8   PHA
80:DB75   8   8   PLB
80:DB76   8   8   REP #$30          ; Select 16-bit A and X for the descending word loop.
80:DB78  16  16   LDX #$03FE
80:DB7B  16  16   STZ $FA02,X       ; Clear the word at the current even offset.
80:DB7E  16  16   DEX
80:DB7F  16  16   DEX
80:DB80  16  16   BPL $80:DB7B      ; Continue through offset zero, stopping after X underflows.
80:DB82  16  16   SEP #$30          ; Return with both register sizes set to eight bits.
80:DB84   8   8   PLD
80:DB85   8   8   PLB
80:DB86   8   8   RTS
```

### 80:DB87

Prepare direct page zero, the ROM stream pointer and the two WRAM write cursors.

```asm
; Source    M   X   Instruction       Interpretation
80:DB87   8   8   PHB
80:DB88   8   8   PHD
80:DB89   8   8   PHP               ; Save the entry status before changing widths.
80:DB8A   8   8   REP #$20
80:DB8C  16   8   LDA #$0000
80:DB8F  16   8   TCD               ; D = 0 for all scratch offsets below.
80:DB90  16   8   SEP #$30          ; Use an eight-bit stage index and bank value.
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Select DB = $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Convert the stage byte into a two-byte table offset.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read the stage stream address from bank $85 using 16-bit A.
80:DBA0  16   8   STA $10           ; Seed the source cursor.
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14           ; Start writing the column index at $F800.
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; Start writing the five-byte event array at $FA02.
80:DBAC  16   8   STZ $00
80:DBAE  16   8   DEC $00           ; Initialize the last column to $FFFF.
```

### 80:DBB0

Expand gaps between populated columns into repeated pointers.

```asm
; Source    M   X   Instruction       Interpretation
80:DBB0  16   8   REP #$30          ; Widen X and Y for source pointers.
80:DBB2  16  16   LDA ($10)
80:DBB4  16  16   AND #$00FF        ; Get the next unsigned column number from the low byte.
80:DBB7  16  16   STA $02
80:DBB9  16  16   INC $10           ; Consume one byte of the ROM stream.
80:DBBB  16  16   CMP $00
80:DBBD  16  16   BEQ $80:DC2D      ; A repeated column number ends this stage.
80:DBBF  16  16   SEP #$20
80:DBC1   8  16   LDA #$7E
80:DBC3   8  16   PHA
80:DBC4   8  16   PLB               ; Select DB = $7E for the index writes.
80:DBC5   8  16   REP #$20
80:DBC7  16  16   LDA $18
80:DBC9  16  16   STA ($14)         ; Store the first available event address at every column up to the new one.
80:DBCB  16  16   INC $14
80:DBCD  16  16   INC $14
80:DBCF  16  16   INC $00           ; Advance the last indexed column by one.
80:DBD1  16  16   LDA $00
80:DBD3  16  16   CMP $02
80:DBD5  16  16   BNE $80:DBC7      ; An empty column has equal beginning and ending pointers.
80:DBD7  16  16   SEP #$20
80:DBD9   8  16   LDA #$85
80:DBDB   8  16   PHA
80:DBDC   8  16   PLB               ; Return to the ROM stream in bank $85.
80:DBDD   8  16   REP #$20
```

### 80:DBDF

Convert one source event to a five-byte record, retaining the special marker.

```asm
; Source    M   X   Instruction       Interpretation
80:DBDF  16  16   LDX $10           ; Keep the ROM header address in X until the back-reference is stored.
80:DBE1  16  16   LDA ($10)
80:DBE3  16  16   AND #$00FF
80:DBE6  16  16   STA $04           ; Save the first byte of the source event.
80:DBE8  16  16   INC $10
80:DBEA  16  16   LDA ($10)         ; Load the 16-bit Y coordinate at source +1.
80:DBEC  16  16   STA $06
80:DBEE  16  16   INC $10
80:DBF0  16  16   INC $10
80:DBF2  16  16   PHB
80:DBF3  16  16   SEP #$20
80:DBF5   8  16   LDA #$7E
80:DBF7   8  16   PHA
80:DBF8   8  16   PLB               ; Access the destination in bank $7E.
80:DBF9   8  16   REP #$20
80:DBFB  16  16   LDA ($18)
80:DBFD  16  16   AND #$00FF        ; Inspect only the old record's first byte.
80:DC00  16  16   CMP #$0087
80:DC03  16  16   BEQ $80:DC0A      ; Leave a preexisting $87 intact while replacing Y and the source pointer.
80:DC05  16  16   LDA #$0000
80:DC08  16  16   STA ($18)         ; Zero the state and the low Y byte. The following write supplies both Y bytes.
80:DC0A  16  16   INC $18
80:DC0C  16  16   LDA $06
80:DC0E  16  16   STA ($18)         ; Write Y at record +1.
80:DC10  16  16   INC $18
80:DC12  16  16   INC $18
80:DC14  16  16   TXA
80:DC15  16  16   STA ($18)         ; Write X as the bank-$85 source address at record +3.
80:DC17  16  16   INC $18
80:DC19  16  16   INC $18
80:DC1B  16  16   PLB               ; Restore ROM access. Cursor +3 still points to the ID.
80:DC1C  16  16   INC $10
80:DC1E  16  16   INC $10
80:DC20  16  16   INC $10
80:DC22  16  16   LDA ($10)         ; Inspect the high X byte at source +6.
80:DC24  16  16   INC $10
80:DC26  16  16   AND #$0080        ; Bit 7 terminates the current column.
80:DC29  16  16   BEQ $80:DBDF      ; If clear, the next byte begins another source record in this column.
80:DC2B  16  16   BRA $80:DBB2      ; Otherwise read another column number.
```

### 80:DC2D

Complete the index with identical end pointers through column index 256.

```asm
; Source    M   X   Instruction       Interpretation
80:DC2D  16  16   SEP #$20
80:DC2F   8  16   LDA #$7E
80:DC31   8  16   PHA
80:DC32   8  16   PLB               ; Write to WRAM again.
80:DC33   8  16   REP #$20
80:DC35  16  16   LDA $00
80:DC37  16  16   LDA $18
80:DC39  16  16   STA ($14)         ; Use the address following the last event as the end sentinel.
80:DC3B  16  16   INC $14
80:DC3D  16  16   INC $14
80:DC3F  16  16   INC $00
80:DC41  16  16   LDA $00
80:DC43  16  16   CMP #$0100
80:DC46  16  16   BNE $80:DC37      ; Fill through index $0100, allowing a next pointer for column $FF.
80:DC48  16  16   PLP               ; Recover the saved entry status.
```

### 80:DC49

Restore D and DB for the eight-bit startup path.

```asm
; Source    M   X   Instruction       Interpretation
80:DC49   8   8   PLD               ; Restore the caller's direct page.
80:DC4A   8   8   PLB
80:DC4B   8   8   RTS               ; Return via the original preparation call.
```

### 80:DC4C

Prepare the admission limit and zero direct page for camera scans.

```asm
; Source    M   X   Instruction       Interpretation
80:DC4C   8   8   PHB
80:DC4D   8   8   PHD
80:DC4E   8   8   PHP               ; Preserve the caller's status.
80:DC4F   8   8   SEP #$20
80:DC51   8   8   LDA $1F20         ; Load the byte used to build the upper limit.
80:DC54   8   8   ASL A
80:DC55   8   8   ASL A
80:DC56   8   8   ASL A
80:DC57   8   8   ASL A
80:DC58   8   8   STA $1FFE         ; Save ($1F20 << 4) modulo 256.
80:DC5B   8   8   REP #$30          ; Use 16-bit A, X and Y for scanner arithmetic.
80:DC5D  16  16   LDA #$0000
80:DC60  16  16   TCD               ; Set D to zero.
```

### 80:DCA5

Column scan from a horizontal camera crossing.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA5  16  16   JSR $DCF1         ; Call the shared routine with the horizontal strip.
```

### 80:DCDE

Column scan in the vertical camera loop.

```asm
; Source    M   X   Instruction       Interpretation
80:DCDE  16  16   JSR $DCF1         ; Process one column of the vertical strip.
80:DCE1  16  16   LDA $00
80:DCE3  16  16   CLC
80:DCE4  16  16   ADC #$0020
80:DCE7  16  16   STA $00           ; Advance candidate X by 32 pixels.
80:DCE9  16  16   DEC $06
80:DCEB  16  16   BNE $80:DCDE      ; Repeat until the column count is exhausted.
```

### 80:DCF1

Get a 32-pixel column and reject out-of-range coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DCF1  16  16   PHB               ; Preserve the outer data bank. The normal $80:9A9D caller reaches this scanner after the carrier pass. A marker claimed here first runs on the following visit.
80:DCF2  16  16   SEP #$20
80:DCF4   8  16   LDA #$7E
80:DCF6   8  16   PHA
80:DCF7   8  16   PLB               ; Read the index and records in bank $7E.
80:DCF8   8  16   REP #$20
80:DCFA  16  16   LDA $00
80:DCFC  16  16   AND #$FFE0        ; Round candidate X down to a multiple of 32.
80:DCFF  16  16   BIT #$E000
80:DD02  16  16   BEQ $80:DD07      ; Continue if X is in the unsigned interval [0,8192).
80:DD04  16  16   JMP $DDC8         ; Exit without touching any event.
```

### 80:DD07

Read a pair of adjacent column pointers.

```asm
; Source    M   X   Instruction       Interpretation
80:DD07  16  16   LSR A             ; Four right shifts give twice the column number. In the two-carrier input trial, crossing left X=4032 exposes X=4288 and column 134. The pointer lookup reaches stage $00 marker 60.
80:DD08  16  16   LSR A
80:DD09  16  16   LSR A
80:DD0A  16  16   LSR A
80:DD0B  16  16   CLC
80:DD0C  16  16   ADC #$F800        ; Index the word table at $7E:F800.
80:DD0F  16  16   STA $10
80:DD11  16  16   LDA ($10)         ; Fetch the first event address for this column.
80:DD13  16  16   STA $14           ; Save the candidate record pointer.
80:DD15  16  16   INC $10
80:DD17  16  16   INC $10
80:DD19  16  16   LDA ($10)         ; Read the next column's first address as this column's exclusive end.
80:DD1B  16  16   STA $10           ; Replace the temporary table pointer with the end address.
80:DD1D  16  16   LDY #$0001        ; Y indexes the word at event +1.
80:DD20  16  16   LDA $14
80:DD22  16  16   CMP $10
80:DD24  16  16   BNE $80:DD29      ; Process a nonempty range, including the next candidate after a skipped row.
80:DD26  16  16   JMP $DDC8         ; End pointer reached. Restore DB and return.
```

### 80:DD29

Seek the first record within the vertical strip.

```asm
; Source    M   X   Instruction       Interpretation
80:DD29  16  16   LDA ($14),Y       ; Read the event's Y word.
80:DD2B  16  16   SEC
80:DD2C  16  16   SBC $02           ; Subtract the scan top modulo 65536.
80:DD2E  16  16   CMP $04
80:DD30  16  16   BCC $80:DD3C      ; Unsigned difference below the height enters the contiguous candidate run.
80:DD32  16  16   LDA $14
80:DD34  16  16   CLC
80:DD35  16  16   ADC #$0005        ; Otherwise skip one five-byte record.
80:DD38  16  16   STA $14
80:DD3A  16  16   BRA $80:DD22      ; Compare the updated cursor with the exclusive end before trying again.
```

### 80:DD3C

Admit a free placement, then dispatch by its ROM header.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)
80:DD3E  16  16   AND #$00FF        ; Mask away the low Y byte and test the state only.
80:DD41  16  16   BNE $80:DDAD      ; Skip any nonzero state without pushing the ROM bank.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; Y now equals 3. Read the ROM address embedded in the WRAM record.
80:DD47  16  16   STA $18           ; Keep this address in direct-page scratch.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Select DB = $85 for the ROM header and low WRAM mirrors.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; Keep source bits 3 through 7 for the threshold test.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; Equality is eligible.
80:DD5B   8  16   BCS $80:DDAA      ; Reject only values strictly greater than $1FFE.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Use the low nibble as the pool selector. Actual stage records here select only 0..3.
80:DD64  16  16   ASL A             ; Scale by the two-byte entry size.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; The allocator returns with M = 8 and X = 16. Z signals success.
```

### 80:DD6A

Claim the event and initialize its slot only after allocation succeeds.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; If Z = 0 the pool was full. Skip every claim and slot write.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Select $7E to update the placement state.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Mark the five-byte WRAM record as claimed with byte 1.
80:DD77   8  16   PLB               ; Restore $85 for source reads and low WRAM slot writes.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy the low Y byte.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Copy the high Y byte.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Transfer the controller ID.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Transfer the parameter byte.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy the low X byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Strip the top three bits of the packed X word.
80:DD9D   8  16   STA $0006,X       ; Commit the upper five X bits.
80:DDA0   8  16   INC $0000,X       ; Increment only the vacant slot's low byte to 1. Its phase byte remains zero.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Store the 16-bit WRAM record address in the slot for later retirement.
```

### 80:DDAA

Restore scanner state after either a ROM rejection or a completed claim.

```asm
; Source    M   X   Instruction       Interpretation
80:DDAA  16  16   REP #$20          ; A successful claim arrives in 16-bit mode. Rejected and full-pool branches arrive in eight-bit mode. REP forces 16-bit A for both.
80:DDAC  16  16   PLB               ; Restore DB = $7E for the following placement.
```

### 80:DDAD

Follow the remainder of the ordered run.

```asm
; Source    M   X   Instruction       Interpretation
80:DDAD  16  16   LDA $14
80:DDAF  16  16   CLC
80:DDB0  16  16   ADC #$0005        ; Advance one five-byte record for all outcomes, including pool failure.
80:DDB3  16  16   STA $14
80:DDB5  16  16   CMP $10
80:DDB7  16  16   BEQ $80:DDC8      ; Stop on reaching the next column's base.
80:DDB9  16  16   LDY #$0001
80:DDBC  16  16   LDA ($14),Y       ; Read the next placement's Y.
80:DDBE  16  16   SEC
80:DDBF  16  16   SBC $02
80:DDC1  16  16   CMP $04
80:DDC3  16  16   BCS $80:DDC8      ; After the first in-range row, the first out-of-strip record ends this scan. This depends on ordered Y.
80:DDC5  16  16   JMP $DD3C         ; Apply the same state and header tests to the next in-range row.
```

### 80:DDC8

Return to the camera sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DDC8  16  16   PLB               ; Restore the data bank saved by the outer scanner.
80:DDC9  16  16   RTS
```

### 82:82AC

Dispatch using an even byte offset in program bank $82.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30          ; Select word-sized A and X for each scan.
82:82AE  16  16   JMP ($82B1,X)     ; Four words occupy $82B1..$82B8. Only offsets 0,2,4,6 are valid for this table.
```

### 82:82B9

Search type 0 in ascending address order across 16 slots.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9  16  16   REP #$30
82:82BB  16  16   LDX #$1628        ; Start at $1628.
82:82BE  16  16   LDA $0000,X       ; Read the full occupancy and phase word.
82:82C1  16  16   BEQ $82:833B      ; A zero word selects this slot without modifying it.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Advance by $30 bytes.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928        ; The first address outside the pool is $1928.
82:82CC  16  16   BCC $82:82BE      ; Repeat while X is below the end.
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Return A = 1, Z = 0 and M = 8 on exhaustion.
82:82D2   8  16   RTL
```

### 82:82D3

Search type 1 in ascending address order across 31 slots.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3  16  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X       ; Read the full occupancy and phase word.
82:82DB  16  16   BEQ $82:833B      ; A zero word selects this slot without modifying it.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The first address outside the pool is $1D08.
82:82E6  16  16   BCC $82:82D8      ; Repeat while X is below the end.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return A = 1, Z = 0 and M = 8 on exhaustion.
82:82EC   8  16   RTL
```

### 82:8307

Search type 2 in ascending address order across 16 slots.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; Start at $1D08.
82:830C  16  16   LDA $0000,X       ; Read the full occupancy and phase word.
82:830F  16  16   BEQ $82:833B      ; A zero word selects this slot without modifying it.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by $10 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08        ; The first address outside the pool is $1E08.
82:831A  16  16   BCC $82:830C      ; Repeat while X is below the end.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Return A = 1, Z = 0 and M = 8 on exhaustion.
82:8320   8  16   RTL
```

### 82:8321

Search type 3 in ascending address order across 15 slots.

```asm
; Source    M   X   Instruction       Interpretation
82:8321  16  16   REP #$30
82:8323  16  16   LDX #$0E68        ; Start at $0E68.
82:8326  16  16   LDA $0000,X       ; Read the full occupancy and phase word.
82:8329  16  16   BEQ $82:833B      ; A zero word selects this slot without modifying it.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; The first address outside the pool is $1228.
82:8334  16  16   BCC $82:8326      ; Repeat while X is below the end.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return A = 1, Z = 0 and M = 8 on exhaustion.
82:833A   8  16   RTL
```

### 82:833B

Common first-free exit.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together, preserving X as the first vacant address. No slot data is written by the allocator.
82:833D   8  16   RTL
```

### 80:D500

Visit enemy slots in the same range as the type-3 allocator.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Set the first enemy address.
80:D505  16   8   TCD               ; Set D to the current slot.
80:D506  16   8   SEP #$30          ; Use byte registers for the occupancy test and indirect controller lookup.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip a slot with a zero activity byte. Allocation separately requires the entire word to be zero.
80:D50C   8   8   JSR $D546         ; Dispatch this active enemy.
80:D50F   8   8   REP #$21          ; Widen A and clear carry for the next address.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance D by $40 bytes through A.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Loop through $11E8 inclusive.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Prepare the current enemy and resolve its controller.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X as a word.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y as a word.
80:D550  16   8   SEP #$20          ; Use byte A for flags and the controller ID.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of slot +$0E.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the slot ID as a byte offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Indirect program-bank dispatch. ID $29 selects $F945.
```

### 80:FA94

Gun Volt dispatch stub.

```asm
; Source    M   X   Instruction       Interpretation
80:FA94   8   8   JSL $82D9E8       ; Run the selected enemy controller in bank $82.
80:FA98   8   8   RTS               ; Return to the enemy loop.
```

### 82:D9E8

Gun Volt updates its state before evaluating combat and distance.

```asm
; Source    M   X   Instruction       Interpretation
82:D9E8   8   8   LDA $33
82:D9EA   8   8   TSB $11           ; Set the selected bits in local flags.
82:D9EC   8   8   LDX $01
82:D9EE   8   8   JSR ($DA25,X)     ; Use the phase byte as a word-table offset. State zero reaches the initialization path.
82:D9F1   8   8   JSL $849B03       ; First post-state service.
82:D9F5   8   8   JSL $849B43       ; The next service supplies the zero flag for the combat branch.
82:D9F9   8   8   BEQ $82:DA13      ; A zero result proceeds directly to the proximity policy.
82:D9FB   8   8   LDA $27
82:D9FD   8   8   AND #$7F          ; Isolate the lower seven bits of the life byte.
82:D9FF   8   8   BNE $82:DA0F      ; Nonzero life takes the surviving-hit branch.
82:DA01   8   8   JSL $84A4AB       ; Call the first lethal-path service.
82:DA05   8   8   LDA #$01
82:DA07   8   8   JSL $84A37F       ; Run the next service with A = 1.
82:DA0B   8   8   JML $828398       ; Remove the slot directly, leaving the event marked as claimed.
```

### 82:DA0F

Protect flagged placements from distance removal.

```asm
; Source    M   X   Instruction       Interpretation
82:DA0F   8   8   LDA #$0E
82:DA11   8   8   TRB $11           ; Clear the hit-related mask before checking distance.
82:DA13   8   8   LDA $0B
82:DA15   8   8   BMI $82:DA1D      ; Parameter bit 7 bypasses the rectangle check.
82:DA17   8   8   JSL $82806E       ; Test current integer coordinates against the live camera.
82:DA1B   8   8   BCS $82:DA21      ; Carry set means the origin lies outside at least one bound.
82:DA1D   8   8   JML $8280B4       ; Take the normal continuation without releasing the placement.
```

### 82:DA21

Distance exit.

```asm
; Source    M   X   Instruction       Interpretation
82:DA21   8   8   JML $828387       ; Tail-call the release routine with event rearming.
```

### 82:DA58

Initialization also gates the placement by player side.

```asm
; Source    M   X   Instruction       Interpretation
82:DA58   8   8   LDA $0B
82:DA5A   8   8   BMI $82:DA67      ; Parameter bit 7 skips the comparison.
82:DA5C   8   8   REP #$20
82:DA5E  16   8   LDA $05
82:DA60  16   8   CMP $0BAD         ; Compare unsigned event X with the player X word.
82:DA63  16   8   BCC $82:DA68      ; Only event X strictly below player X is rejected. Equality enters normal processing.
82:DA65  16   8   SEP #$20          ; Restore byte A for the normal return.
82:DA67   8   8   RTS
```

### 82:DA68

Skip the remaining controller update on rejected entry.

```asm
; Source    M   X   Instruction       Interpretation
82:DA68  16   8   PLA               ; A is still 16 bits. Pull off the two-byte state JSR return address.
82:DA69  16   8   JML $828387       ; Tail-call the rearming path, which returns through the outer long call.
```

### 82:806E

Return carry set outside the camera rectangle, using the Gun Volt entry widths.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Use word arithmetic for integer coordinates.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Form X minus camera left.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias by 64 pixels modulo 65536.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Exit with carry set if the biased X is at least 384.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Form Y minus camera top.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Carry is set if the biased Y is at least 352. At camera top 256 the second bomb of marker 57 is still retained at integer Y=543, then released before the carrier pass on visit 185 in the equipped control.
82:808C  16   8   SEP #$20          ; Restore byte A without changing carry.
82:808E   8   8   RTL
```

### 82:8372

Candidate marker-preserving removal service adjacent to normal retirement. Reachability unresolved.

```asm
; Source    M   X   Instruction       Interpretation
82:8372   8   8   SEP #$20          ; Entry widths shown as byte mode. The first two instructions force M = 8 and X = 16 for any native caller.
82:8374   8   8   REP #$10
82:8376   8  16   LDX $0C
82:8378   8  16   BEQ $82:8398      ; Skip the state write if there is no event pointer.
82:837A   8  16   PHB
82:837B   8  16   LDA #$7E
82:837D   8  16   PHA
82:837E   8  16   PLB               ; Select DB = $7E.
82:837F   8  16   LDA #$87
82:8381   8  16   STA $0000,X       ; Store $87 at the supplied event pointer, a value the builder preserves.
82:8384   8  16   PLB
82:8385   8  16   BRA $82:8398      ; Join slot removal without clearing the marker.
```

### 82:8387

Rearm the pointed event if present.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20          ; Force byte A, including the approach-rejection path arriving with word A.
82:8389   8   8   REP #$10          ; Use a 16-bit placement pointer.
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; A zero pointer skips rearming, still clearing the slot.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Temporarily set DB to $7E.
82:8394   8  16   STZ $0000,X       ; Clear exactly one byte, leaving Y and the ROM pointer unchanged.
82:8397   8  16   PLB               ; Restore DB before falling into the common removal path.
```

### 82:8398

Clear three words to release the current slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20          ; Direct lethal entry may retain X = 8. No indexed operand here depends on X.
82:839A  16  16   STZ $00           ; Clear activity and phase together.
82:839C  16  16   STZ $02           ; Clear local bytes +2 and +3.
82:839E  16  16   STZ $0E           ; Clear +$0E and +$0F. The ID, coordinates and pointer remain untouched.
82:83A0  16  16   SEP #$20          ; Return with byte A.
82:83A2   8  16   RTL
```

## Sources

- `docs/parity/event-activation-source.json`
- `docs/levels/entity-proximity-activation.md`
- `docs/levels/x1-event-review.md`
- `EnemyExtractor/Cpu65816.cs`
- `tools/parity/test_x1_bomb_slot_order.py`
- `tools/parity/native_bomb_slot_order.py`
- `tools/parity/test_native_bomb_slot_order.py`
- `docs/parity/native-code/x1/x1-actor-19.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `XSharp/Engine/Entities/Enemies/BombBeen/BombBeen.cs`
- `XSharp/Engine/Entities/Enemies/BombBeen/BombBeenBomb.cs`

## Open questions

- The original proximity analysis is static. test_x1_bomb_slot_order and native_bomb_slot_order add a bounded scheduler and .NET comparison for selected Bomb Been placements. The player action trial calls $80:E559, $81:813C, $81:8258, $81:818F and $81:9D5D on a shared WRAM state. Inputs drive the action and terrain routines without later position writes. Secondary contacts, the outer player wrapper, BG2 and rendering are outside that model.
- Stock equipment leaves both earlier projectiles planted, so marker 60 reserves $14A8. Granting the leg upgrade at $1F99=$08 in the intro is artificial. With that flag only, the input trial reverses far enough to aim left. On 185 the native projectile pass vacates $1468 before marker 60 requests it. The managed DoFrame still sees the outgoing owner until PostThink and selects $14A8. The next shot on 187 takes the other slot. Two projectiles differ across 42 rows through 206. Moving the second admission by one visit in either direction removes the conflict in these runs.
- The independent gap trial starts at marker 64 and supplies the target coordinates. Marker 67 is claimed on the right on 46, then marker 60 on the left on 49. The $1428 retirement coincides with marker 67's first request on 162. The managed trial instead gives $1428 to marker 60 on 165. Moving only the outgoing projectile's step before the conflicting request restores agreement in both controlled scenes. Walking and jumping over the gap reach the unmodelled device boundary $81:8526. Both controls stop there. Reachability under ordinary intro inputs remains open.
- The table builder preserves marker $87 if the independent clear is skipped. No direct long caller of the candidate $82:8372 writer was established. This does not establish the marker's gameplay meaning or lifespan across loads.
- The reviewed streams cover stage indices $00..$0C. No bounds check for malformed columns, selectors or stream length was found in these routines. The absolute meaning of the $1F20 threshold and source header bits outside the tested masks remains open.
- Gun Volt illustrates a controller policy. The same subtype bits can have other meanings for other IDs. The internals of the combat, drawing and nonzero state handlers are outside this review.
