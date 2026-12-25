# X2 — Camera admission, event indexing and retirement

Static review of the SHA-1-pinned X2 USA image. A separate clear and a stage index rebuild treat status $87 differently. Two setup branches step the camera toward its initial Y before ordinary movement scans. With no intervening changes to the seed, eight downward strips cover [target Y + 16, target Y + 272). CameraEventScanner.Step initially tests [target Y - 32, target Y + 256) in each of ten columns. The reader tests Y before status and stops at the first miss following a Y hit. Allocation uses four first-free pools, then claims the row. Aclanda illustrates how distance retirement can release the row while destruction retains it. A direct parse of stage indices 0 through 12 yielded 1,427 events across types 0 through 3 (145, 203, 529 and 550 respectively). Each repeated final column ended exactly at the following table offset, every packed X matched its column, and Y never decreased within a column.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor slot | +$00 | 2 | Free only when both bytes are zero. Admission increments the low byte. Teardown clears the full word. | `00:DA82`, `00:DA9C`, `00:DAD0`, `00:DAEA`, `00:DD8B`, `00:DB5E` |
| Actor slot | +$02 | 2 | Local state word cleared at teardown. | `00:DB60` |
| Actor slot | +$0C | 2 | Link to the five-byte record in bank $7E. Zero suppresses the event write. A new allocation overwrites the old link. | `00:DD92`, `00:DB3A`, `00:DB4F` |
| Actor slot | +$0E | 2 | The inner rectangle helper clears the low byte or writes $81. Slot teardown clears both bytes. | `00:DB62`, `00:D87B`, `00:D882` |
| WRAM | $1FAD | 1 | Stage index doubled in byte mode for the bank $29 word table. | `00:DB9A`, `00:DBA1` |
| WRAM | $7E:F800 | 514 | Directory of 257 little-endian offsets in bank $7E. Entry c and entry c+1 delimit column c. Equal offsets denote an empty column. | `00:DBA6`, `00:DBCD`, `00:DC3D`, `00:DD04`, `00:DD09`, `00:DD11` |
| WRAM | $7E:FA02 | 1024 | Separately cleared area. The builder appends five-byte rows from this base with no local capacity check. The largest of the 13 parsed stages uses 795 bytes. | `00:DB7F`, `00:DBAB`, `00:DC0C`, `00:DC12`, `00:DC19` |
| Source event in bank $29 | +$00 | 1 | Low four bits select an allocator. All 1,427 checked events use values 0 through 3. No role is assigned here to the high nibble. | `00:DBE5`, `00:DD4A`, `00:DD4C` |
| Source event in bank $29 | +$01 | 2 | Little-endian Y in pixels. Copied to the row and the live slot. | `00:DBEE`, `00:DD66`, `00:DD6C` |
| Source event in bank $29 | +$03 | 2 | ID followed by parameter. These bytes are copied verbatim into slot offsets +$0A and +$0B. | `00:DD72`, `00:DD78` |
| Source event in bank $29 | +$05 | 2 | Bits 0 through 12 are integer X. Bit 15 ends the column. Bits 13 and 14 are discarded by the X copy. | `00:DC26`, `00:DC2A`, `00:DD7E`, `00:DD84`, `00:DD86` |
| Row in bank $7E | +$00 | 1 | Zero allows admission. Success writes $01. All nonzero statuses block allocation. Rebuilding keeps $87 alone, provided the area has not been cleared first. | `00:DBFF`, `00:DC07`, `00:DC0C`, `00:DD34`, `00:DD39`, `00:DD60`, `00:DB45`, `00:DB58` |
| Row in bank $7E | +$01 | 2 | Integer Y for the unsigned strip test. The reader skips initial misses, then stops at the first miss following a hit. | `00:DC12`, `00:DD21`, `00:DDA7` |
| Row in bank $7E | +$03 | 2 | Source address in bank $29. The event remains seven bytes in ROM while each indexed WRAM row occupies five bytes. | `00:DC19`, `00:DD3D`, `00:DD3F`, `00:DD4A` |
| WRAM | $1FB5 | 1 | A nonzero value skips the full row clear at two reviewed setup branches. The second branch writes one after the setup call. The complete lifetime of this byte is outside this trace. | `00:8EA5`, `00:97DB`, `00:97E8` |
| WRAM | $1E5D | 2 | Integer camera X in pixels. Horizontal and vertical scan positions both use the new X. | `00:DC5C`, `00:DC70`, `00:DC86`, `00:DCC8` |
| WRAM | $1E60 | 2 | Integer camera Y in pixels used to form both bands. | `00:8EBB`, `00:8ED0`, `00:8EE0`, `00:97F6`, `00:980B`, `00:981B`, `00:DC8F`, `00:DCA0`, `00:DCAA`, `00:DCBA` |
| WRAM | $1E7A | 2 | Previous camera X used for direction and column crossing. | `00:DC59` |
| WRAM | $1E7C | 2 | Previous camera Y. Any change selects a vertical strip. | `00:8EC2`, `00:8EE3`, `00:97FD`, `00:981E`, `00:DCA3` |
| Scanner direct page | +$00 | 2 | Current sample X. The reader rounds it down to a multiple of 32. | `00:DC73`, `00:DC8D`, `00:DCCF`, `00:DCDF`, `00:DCF2` |
| Scanner direct page | +$02 | 2 | Strip top, with 16-bit wrapping at the upper map edge. | `00:DC96`, `00:DCB1`, `00:DCC1`, `00:DD24`, `00:DDAA` |
| Scanner direct page | +$04 | 2 | Unsigned upper-exclusive Y extent of 288 or 32 pixels. | `00:DC9B`, `00:DCB6`, `00:DCC6`, `00:DD26`, `00:DDAC` |
| Scanner direct page | +$06 | 2 | Remaining columns in the vertical strip. | `00:DCD4`, `00:DCE1` |
| Scanner direct page | +$10 | 2 | Directory word address, overwritten with the exclusive row end address for this column. | `00:DD07`, `00:DD11`, `00:DD13`, `00:DD1A`, `00:DDA0` |
| Scanner direct page | +$14 | 2 | Current row address in bank $7E. Both skip loops add five. Success publishes this same value in the slot. | `00:DD0B`, `00:DD30`, `00:DD3D`, `00:DD60`, `00:DD90`, `00:DD9E` |
| Scanner direct page | +$18 | 2 | Current source event offset under bank $29. The index builder uses this scratch for its WRAM destination in a separate phase. | `00:DBAE`, `00:DC19`, `00:DD3F`, `00:DD4A`, `00:DD66` |
| Actor slot | +$05 | 2 | Integer X reconstructed from the low 13 bits of the packed source coordinate. | `00:DD81`, `00:DD88` |
| Actor slot | +$08 | 2 | Integer Y copied from source bytes +$01 and +$02. | `00:DD69`, `00:DD6F` |
| Actor slot | +$0A | 2 | Single-byte event ID and adjacent single-byte parameter. | `00:DD75`, `00:DD7B` |
| Setup direct page | +$D6 | 2 | Camera Y target T. With no other writers, the scan samples T minus 224 through T in steps of 32. The following overshoot restores both camera Y words. | `00:8EB5`, `00:8ED3`, `00:8EDE`, `00:97F0`, `00:980E`, `00:9819` |
| Setup direct page | +$3C | 1 | Substate. Zero enters setup, a nonzero value selects the next strip. | `00:8E64`, `00:8E75` |
| Setup direct page | +$D3 | 1 | Substate. Zero enters setup, a nonzero value selects the next strip. | `00:979A`, `00:97AB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8E5C` | `64 8E` | `00` | `00:8E64` | `00:8E59` | First program-bank word of the state table indexed by $3B. |
| `00:8EAB` | `74 DB` | `00` | `00:DB74` | `00:8EAA` | Program-bank call on the zero gate path. |
| `00:8EDC` | `50 DC` | `00` | `00:DC50` | `00:8EDB` | Tail-call to scan a setup sample, with byte widths restored. |
| `00:978A` | `9A 97` | `00` | `00:979A` | `00:9787` | First program-bank word of the state table indexed by $D2. |
| `00:97E1` | `74 DB` | `00` | `00:DB74` | `00:97E0` | Second program-bank call on a zero gate. |
| `00:9817` | `50 DC` | `00` | `00:DC50` | `00:9816` | Equivalent tail-call for the other stepped setup path. |
| `00:9F34` | `8B DB` | `00` | `00:DB8B` | `00:9F33` | Program-bank call to the directory builder. |
| `00:DA75` | `7D DA` | `00` | `00:DA7D` | `00:DA72` | Type 0, entry 0 of four program-bank words. Examines 16 slots of $30 bytes at $1518. |
| `00:DA77` | `97 DA` | `00` | `00:DA97` | `00:DA72` | Type 1, entry 1 of four program-bank words. Examines 40 slots of $20 bytes at $1818. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Type 2, entry 2 of four program-bank words. Examines 16 slots of $10 bytes at $1D18. |
| `00:DA7B` | `E5 DA` | `00` | `00:DAE5` | `00:DA72` | Type 3, entry 3 of four program-bank words. Examines 15 slots of $40 bytes at $0D18. |
| `00:DC9E` | `E9 DC` | `00` | `00:DCE9` | `00:DC9D` | Call the horizontal reader first when the camera changes column. |
| `00:DCD7` | `E9 DC` | `00` | `00:DCE9` | `00:DCD6` | Call the same reader ten times on a vertical change. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Long call to the event pool dispatcher with the doubled type in X. |
| `00:DDB1` | `34 DD` | `00` | `00:DD34` | `00:DDB0` | In-range successor bypasses the first-hit search. |
| `29:AF1A` | `13 D8 00` | encoded | `00:D813` | `29:AF19` | Distance predicate for this actor. A carry-set result requests retirement. |
| `29:AF20` | `59 D8 00` | encoded | `00:D859` | `29:AF1F` | Separate inner rectangle predicate for an actor still eligible to remain active. |
| `29:AF25` | `4B DB 00` | encoded | `00:DB4B` | `29:AF24` | Distance retirement rearms the linked row. |
| `29:B14D` | `5C DB 00` | encoded | `00:DB5C` | `29:B14C` | Destruction clears the slot without rearming the row. |
| `29:D3D1` | `F1 D3` | `29` | `29:D3F1` | `00:DBA1` | Stage 0 (decimal), 74 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3D3` | `26 D6` | `29` | `29:D626` | `00:DBA1` | Stage 1 (decimal), 159 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3D5` | `CD DA` | `29` | `29:DACD` | `00:DBA1` | Stage 2 (decimal), 108 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3D7` | `05 DE` | `29` | `29:DE05` | `00:DBA1` | Stage 3 (decimal), 156 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3D9` | `8E E2` | `29` | `29:E28E` | `00:DBA1` | Stage 4 (decimal), 105 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3DB` | `9E E5` | `29` | `29:E59E` | `00:DBA1` | Stage 5 (decimal), 119 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3DD` | `20 E9` | `29` | `29:E920` | `00:DBA1` | Stage 6 (decimal), 126 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3DF` | `D6 EC` | `29` | `29:ECD6` | `00:DBA1` | Stage 7 (decimal), 128 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3E1` | `B0 F0` | `29` | `29:F0B0` | `00:DBA1` | Stage 8 (decimal), 148 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3E3` | `0C F5` | `29` | `29:F50C` | `00:DBA1` | Stage 9 (decimal), 104 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3E5` | `0F F8` | `29` | `29:F80F` | `00:DBA1` | Stage 10 (decimal), 70 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3E7` | `21 FA` | `29` | `29:FA21` | `00:DBA1` | Stage 11 (decimal), 105 records. Bank $29 word. Parsing ends at the following table offset. |
| `29:D3E9` | `30 FD` | `29` | `29:FD30` | `00:DBA1` | Stage 12 (decimal), 25 records. Bank $29 word. Parsing ends at the following table offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8E57

Dispatch the stage setup state.

```asm
; Source    M   X   Instruction       Interpretation
00:8E57   8   8   LDX $3B           ; Read the byte offset from $3B.
00:8E59   8   8   JMP ($8E5C,X)     ; The zero entry selects the setup and stepped-scan handler.
```

### 00:8E64

Choose initial setup or repeated scanning.

```asm
; Source    M   X   Instruction       Interpretation
00:8E64   8   8   LDX $3C           ; Test the setup substate in $3C.
00:8E66   8   8   BNE $00:8EC8      ; A nonzero substate jumps to the next camera step at $8EC8.
```

### 00:8E75

Latch the subsequent scan path.

```asm
; Source    M   X   Instruction       Interpretation
00:8E75   8   8   INC $3C           ; Increment the initially zero substate before loading the stage.
```

### 00:8EA5

First conditional clear at stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8EA5   8   8   LDA $1FB5         ; Test the byte which gates the independent row clear.
00:8EA8   8   8   BNE $00:8EAD      ; A nonzero value skips only this call.
00:8EAA   8   8   JSR $DB74         ; Clear the old rows, including $87 markers.
00:8EAD   8   8   JSR $9D67         ; Both paths continue through the stage setup routine.
```

### 00:8EB0

Seed the first stepped scan from the stage camera target.

```asm
; Source    M   X   Instruction       Interpretation
00:8EB0   8   8   REP #$20          ; Select word arithmetic while retaining byte indices.
00:8EB2  16   8   LDA $1E60
00:8EB5  16   8   STA $D6           ; Remember the initial camera Y as target T.
00:8EB7  16   8   SEC
00:8EB8  16   8   SBC #$0100
00:8EBB  16   8   STA $1E60         ; Store T minus 256 in current camera Y.
00:8EBE  16   8   SEC
00:8EBF  16   8   SBC #$0020
00:8EC2  16   8   STA $1E7C         ; Seed previous Y with T minus 288.
00:8EC5  16   8   SEP #$20          ; Return to byte accumulator mode before leaving.
00:8EC7   8   8   RTS
```

### 00:8EC8

Advance this setup path one strip at a time.

```asm
; Source    M   X   Instruction       Interpretation
00:8EC8   8   8   REP #$21          ; Clear carry and select a word accumulator.
00:8ECA  16   8   LDA $1E60
00:8ECD  16   8   ADC #$0020        ; Add 32 to the current camera Y.
00:8ED0  16   8   STA $1E60         ; Publish the sample before testing it.
00:8ED3  16   8   CMP $D6
00:8ED5  16   8   BEQ $00:8ED9      ; Equality still executes the scan at T.
00:8ED7  16   8   BPL $00:8EDE      ; After equality has been excluded, a clear N flag finishes the sweep.
00:8ED9  16   8   SEP #$20
00:8EDB   8   8   JMP $DC50         ; Tail-call the ordinary scanner for each sample up to and including T.
```

### 00:8EDE

Restore both Y words after the first overshoot.

```asm
; Source    M   X   Instruction       Interpretation
00:8EDE  16   8   LDA $D6           ; Retrieve T in word mode.
00:8EE0  16   8   STA $1E60         ; Restore current camera Y.
00:8EE3  16   8   STA $1E7C         ; Make previous Y identical so this final step causes no new Y strip.
00:8EE6  16   8   SEP #$20          ; Resume byte accumulator mode for the remaining setup.
```

### 00:9785

Dispatch the stage setup state.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2           ; Read the byte offset from $D2.
00:9787   8   8   JMP ($978A,X)     ; The zero entry selects the setup and stepped-scan handler.
```

### 00:979A

Choose initial setup or repeated scanning.

```asm
; Source    M   X   Instruction       Interpretation
00:979A   8   8   LDX $D3           ; Test the setup substate in $D3.
00:979C   8   8   BNE $00:9803      ; A nonzero substate jumps to the next camera step at $9803.
```

### 00:97AB

Latch the subsequent scan path.

```asm
; Source    M   X   Instruction       Interpretation
00:97AB   8   8   INC $D3           ; Increment the initially zero substate before loading the stage.
```

### 00:97DB

Second conditional clear at stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:97DB   8   8   LDA $1FB5         ; Test the same byte.
00:97DE   8   8   BNE $00:97E3      ; A nonzero value leaves old rows available for the builder.
00:97E0   8   8   JSR $DB74         ; Zero requests a full $0400-byte clear.
00:97E3   8   8   JSR $9D67         ; The setup call also runs on the skip path.
00:97E6   8   8   LDA #$01
00:97E8   8   8   STA $1FB5         ; This path writes $01 to the gate after the call.
```

### 00:97EB

Seed the parallel setup path.

```asm
; Source    M   X   Instruction       Interpretation
00:97EB   8   8   REP #$20
00:97ED  16   8   LDA $1E60
00:97F0  16   8   STA $D6           ; Save initial camera Y as T.
00:97F2  16   8   SEC
00:97F3  16   8   SBC #$0100
00:97F6  16   8   STA $1E60         ; Seed current camera Y at T minus 256.
00:97F9  16   8   SEC
00:97FA  16   8   SBC #$0020
00:97FD  16   8   STA $1E7C         ; Previous camera Y starts 32 pixels above that value.
00:9800  16   8   SEP #$20          ; Return with byte A.
00:9802   8   8   RTS
```

### 00:9803

Repeat the 32-pixel stepped scan in the second setup path.

```asm
; Source    M   X   Instruction       Interpretation
00:9803   8   8   REP #$21          ; Clear carry and switch to word arithmetic.
00:9805  16   8   LDA $1E60
00:9808  16   8   ADC #$0020
00:980B  16   8   STA $1E60         ; Store Y plus 32 before comparing it with T.
00:980E  16   8   CMP $D6
00:9810  16   8   BEQ $00:9814      ; The sample exactly at T still runs.
00:9812  16   8   BPL $00:9819      ; Only overshoot ends the sweep for ordinary camera positions.
00:9814  16   8   SEP #$20
00:9816   8   8   JMP $DC50         ; Use the same scanner as the other setup path.
```

### 00:9819

Synchronize camera Y on completion.

```asm
; Source    M   X   Instruction       Interpretation
00:9819  16   8   LDA $D6
00:981B  16   8   STA $1E60         ; Restore current camera Y from T.
00:981E  16   8   STA $1E7C         ; Restore the same T as previous Y.
00:9821  16   8   SEP #$20          ; Resume the next setup phase with 8-bit A.
```

### 00:9F33

Stage setup invokes the directory builder.

```asm
; Source    M   X   Instruction       Interpretation
00:9F33   8   8   JSR $DB8B         ; Rebuild the directory and refresh the rows. This call has no unconditional row clear of its own.
00:9F36   8   8   LDX #$00          ; The next immediate is byte-sized, consistent with restoration of byte index mode at $DC4C.
```

### 00:D813

Return carry set outside the wider actor retirement rectangle.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Use integer coordinates and a word accumulator. The Aclanda path illustrates 8-bit indices.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Use actor X relative to the camera.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias by 64 pixels before comparing as unsigned.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Reject if the wrapped result is 384 or more. An X rejection skips Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Compare relative Y with the same bias.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; For the Y axis a result of 352 or more sets carry.
00:D831  16   8   SEP #$20          ; Return to byte accumulator mode without altering carry.
00:D833   8   8   RTL
```

### 00:D859

Test the narrower rectangle while the slot remains active.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020        ; Bias horizontal displacement by 32.
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; A result of 320 or more clears the local flag.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010        ; Bias vertical displacement by 16.
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; A result below 256 reaches the inner path.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear only +$0E. This leaves the slot and event status claimed.
00:D87D   8   8   RTL
```

### 00:D87E

Set the local flag inside the narrow rectangle.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81 in slot+$0E.
00:D884   8   8   SEP #$30          ; Set both widths to eight bits.
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; Keep a nonnegative selector.
00:D88A   8   8   LDX #$0A          ; Negative selectors become $0A.
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch to the next helper. Its table and effects are outside this review.
```

### 00:DA70

Select a pool by twice the source type nibble.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Normalize both register widths before dispatch.
00:DA72  16  16   JMP ($DA75,X)     ; The program bank supplies four adjacent word targets. No range check precedes this jump.
```

### 00:DA7D

Search the 16 type 0 slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D  16  16   REP #$30
00:DA7F  16  16   LDX #$1518        ; First slot at $1518.
00:DA82  16  16   LDA $0000,X       ; Read the entire leading word.
00:DA85  16  16   BEQ $00:DAFF      ; A zero word selects this slot and branches to the common success return.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance by $30 bytes.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; Exclusive pool limit $1818.
00:DA90  16  16   BCC $00:DA82      ; Continue only below that limit.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; No slot available. Return A=1 with Z clear.
00:DA96   8  16   RTL
```

### 00:DA97

Search the 40 type 1 slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97  16  16   REP #$30
00:DA99  16  16   LDX #$1818        ; First slot at $1818.
00:DA9C  16  16   LDA $0000,X       ; Read the entire leading word.
00:DA9F  16  16   BEQ $00:DAFF      ; A zero word selects this slot and branches to the common success return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Exclusive pool limit $1D18.
00:DAAA  16  16   BCC $00:DA9C      ; Continue only below that limit.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; No slot available. Return A=1 with Z clear.
00:DAB0   8  16   RTL
```

### 00:DACB

Search the 16 type 2 slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30
00:DACD  16  16   LDX #$1D18        ; First slot at $1D18.
00:DAD0  16  16   LDA $0000,X       ; Read the entire leading word.
00:DAD3  16  16   BEQ $00:DAFF      ; A zero word selects this slot and branches to the common success return.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance by $10 bytes.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; Exclusive pool limit $1E18.
00:DADE  16  16   BCC $00:DAD0      ; Continue only below that limit.
00:DAE0  16  16   SEP #$20
00:DAE2   8  16   LDA #$01          ; No slot available. Return A=1 with Z clear.
00:DAE4   8  16   RTL
```

### 00:DAE5

Search the 15 type 3 slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5  16  16   REP #$30
00:DAE7  16  16   LDX #$0D18        ; First slot at $0D18.
00:DAEA  16  16   LDA $0000,X       ; Read the entire leading word.
00:DAED  16  16   BEQ $00:DAFF      ; A zero word selects this slot and branches to the common success return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Exclusive pool limit $10D8.
00:DAF8  16  16   BCC $00:DAEA      ; Continue only below that limit.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; No slot available. Return A=1 with Z clear.
00:DAFE   8  16   RTL
```

### 00:DAFF

Return a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and selects an 8-bit accumulator. X remains 16-bit. The caller branches on Z.
00:DB01   8  16   RTL
```

### 00:DB36

Mark the linked event before clearing the slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB36   8  16   SEP #$20          ; The first two instructions select byte writes and a word index regardless of entry widths.
00:DB38   8  16   REP #$10
00:DB3A   8  16   LDX $0C           ; Load the bank-relative pointer from the current actor direct page.
00:DB3C   8  16   BEQ $00:DB5C      ; A zero link skips the event write.
00:DB3E   8  16   PHB
00:DB3F   8  16   LDA #$7E
00:DB41   8  16   PHA
00:DB42   8  16   PLB               ; Select WRAM bank $7E for the link.
00:DB43   8  16   LDA #$87
00:DB45   8  16   STA $0000,X       ; Store $87. The index builder explicitly preserves this status.
00:DB48   8  16   PLB
00:DB49   8  16   BRA $00:DB5C      ; Join the ordinary slot teardown without clearing the status again.
```

### 00:DB4B

Release a linked event for subsequent scans.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Set A to 8 bits and the index registers to 16 bits before reading the link.
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read the link at actor+$0C.
00:DB51   8  16   BEQ $00:DB5C      ; A missing link still permits local teardown.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily select bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear only the event status byte. Coordinates and source pointer survive.
00:DB5B   8  16   PLB               ; Restore the previous bank and fall through.
```

### 00:DB5C

Clear local slot state while leaving the event record alone.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8  16   REP #$20          ; Direct callers can enter here to retain the existing event status.
00:DB5E  16  16   STZ $00           ; Zero the leading word. The allocator now sees this slot as available.
00:DB60  16  16   STZ $02           ; Clear both bytes at +$02.
00:DB62  16  16   STZ $0E           ; Clear +$0E and +$0F. The link at +$0C is untouched.
00:DB64  16  16   SEP #$20          ; Return in byte accumulator mode.
00:DB66   8  16   RTL
```

### 00:DB74

Clear the WRAM row storage separately from building the index.

```asm
; Source    M   X   Instruction       Interpretation
00:DB74   8   8   PHB
00:DB75   8   8   PHD
00:DB76   8   8   LDA #$7E          ; The immediate byte selects WRAM. The callers here enter in byte accumulator mode.
00:DB78   8   8   PHA
00:DB79   8   8   PLB
00:DB7A   8   8   REP #$30          ; Switch to word stores and a word offset.
00:DB7C  16  16   LDX #$03FE        ; Start at the final word of the $0400-byte area.
00:DB7F  16  16   STZ $FA02,X       ; Clear two bytes at $7E:FA02+X.
00:DB82  16  16   DEX
00:DB83  16  16   DEX
00:DB84  16  16   BPL $00:DB7F      ; Subtract two per iteration down through offset zero, clearing $FA02 through $FE01 inclusive.
00:DB86  16  16   SEP #$30          ; Return with both widths set to 8 bits.
00:DB88   8   8   PLD
00:DB89   8   8   PLB
00:DB8A   8   8   RTS
```

### 00:DB8B

Resolve the stage stream and initialize three independent cursors.

```asm
; Source    M   X   Instruction       Interpretation
00:DB8B   8   8   PHB
00:DB8C   8   8   PHD
00:DB8D   8   8   PHP               ; Save the caller flags for restoration at $DC4C.
00:DB8E   8   8   REP #$20
00:DB90  16   8   LDA #$0000
00:DB93  16   8   TCD               ; Direct page starts at zero.
00:DB94  16   8   SEP #$30          ; Use byte registers for the stage index.
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Bank $29 supplies both the pointer table and the packed stream.
00:DB9A   8   8   LDA $1FAD         ; Stage selector. The byte shift converts the stage to a word-table offset.
00:DB9D   8   8   ASL A
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Fetch the little-endian source address with 16-bit A and 8-bit X.
00:DBA4  16   8   STA $10           ; $10 advances through compressed column headers and seven-byte events.
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; $14 starts at the first WRAM directory entry.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18           ; $18 starts just after 257 directory words.
00:DBB0  16   8   STZ $00
00:DBB2  16   8   DEC $00           ; Use $FFFF as the last column before column zero.
00:DBB4  16   8   REP #$30          ; A, X and Y are now 16-bit.
```

### 00:DBB6

Expand skipped columns into repeated directory words.

```asm
; Source    M   X   Instruction       Interpretation
00:DBB6  16  16   LDA ($10)         ; Read a column header in bank $29.
00:DBB8  16  16   AND #$00FF
00:DBBB  16  16   STA $02           ; Keep only the byte column index.
00:DBBD  16  16   INC $10           ; Consume one byte, despite the word load.
00:DBBF  16  16   CMP $00
00:DBC1  16  16   BEQ $00:DC31      ; A repeated header ends the entire stage stream. Fill the trailing directory.
00:DBC3  16  16   SEP #$20
00:DBC5   8  16   LDA #$7E
00:DBC7   8  16   PHA
00:DBC8   8  16   PLB               ; Switch the indirect destination to bank $7E.
00:DBC9   8  16   REP #$20
00:DBCB  16  16   LDA $18
00:DBCD  16  16   STA ($14)         ; Store the next available row offset for this column.
00:DBCF  16  16   INC $14
00:DBD1  16  16   INC $14
00:DBD3  16  16   INC $00           ; Move the column counter forward, initially wrapping $FFFF to zero.
00:DBD5  16  16   LDA $00
00:DBD7  16  16   CMP $02
00:DBD9  16  16   BNE $00:DBCB      ; Repeat through the specified column, giving empty columns identical adjacent offsets.
00:DBDB  16  16   SEP #$20
00:DBDD   8  16   LDA #$29
00:DBDF   8  16   PHA
00:DBE0   8  16   PLB               ; Return to bank $29 for the source.
00:DBE1   8  16   REP #$20
```

### 00:DBE3

Expand each seven-byte source event into a five-byte WRAM row.

```asm
; Source    M   X   Instruction       Interpretation
00:DBE3  16  16   LDX $10           ; Preserve the event start in X before advancing the source cursor.
00:DBE5  16  16   LDA ($10)
00:DBE7  16  16   AND #$00FF
00:DBEA  16  16   STA $04           ; Cache the first byte. Allocation later rereads it through the saved pointer.
00:DBEC  16  16   INC $10
00:DBEE  16  16   LDA ($10)
00:DBF0  16  16   STA $06           ; Save the source Y word at +$01.
00:DBF2  16  16   INC $10
00:DBF4  16  16   INC $10
00:DBF6  16  16   PHB
00:DBF7  16  16   SEP #$20
00:DBF9   8  16   LDA #$7E
00:DBFB   8  16   PHA
00:DBFC   8  16   PLB               ; Address the WRAM destination in bank $7E.
00:DBFD   8  16   REP #$20
00:DBFF  16  16   LDA ($18)
00:DC01  16  16   AND #$00FF        ; Only the previous status byte participates in this comparison.
00:DC04  16  16   CMP #$0087
00:DC07  16  16   BEQ $00:DC0E      ; If status is $87, keep it and still refresh the Y word and source link.
00:DC09  16  16   LDA #$0000
00:DC0C  16  16   STA ($18)         ; For any other status clear a word. Its high byte is overwritten by the Y write.
00:DC0E  16  16   INC $18
00:DC10  16  16   LDA $06
00:DC12  16  16   STA ($18)         ; Store the Y word at row+$01.
00:DC14  16  16   INC $18
00:DC16  16  16   INC $18
00:DC18  16  16   TXA
00:DC19  16  16   STA ($18)         ; Store the original source address at row+$03.
00:DC1B  16  16   INC $18
00:DC1D  16  16   INC $18           ; The destination has advanced five bytes.
00:DC1F  16  16   PLB               ; Restore source bank $29.
00:DC20  16  16   INC $10
00:DC22  16  16   INC $10
00:DC24  16  16   INC $10
00:DC26  16  16   LDA ($10)         ; Source cursor is now at +$06, the high byte of packed X.
00:DC28  16  16   INC $10           ; Advance to the next event or header.
00:DC2A  16  16   AND #$0080        ; Bit 7 ends this column.
00:DC2D  16  16   BEQ $00:DBE3      ; Clear bit means another seven-byte event in the current column.
```

### 00:DC2F

Advance to the next column header.

```asm
; Source    M   X   Instruction       Interpretation
00:DC2F  16  16   BRA $00:DBB6      ; A set terminal bit transfers control to the header reader.
```

### 00:DC31

Close the last column and pad the remaining directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DC31  16  16   SEP #$20
00:DC33   8  16   LDA #$7E
00:DC35   8  16   PHA
00:DC36   8  16   PLB               ; Return to WRAM for the remaining directory writes.
00:DC37   8  16   REP #$20
00:DC39  16  16   LDA $00
00:DC3B  16  16   LDA $18
00:DC3D  16  16   STA ($14)         ; Fill successive entries with the first offset past the last row.
00:DC3F  16  16   INC $14
00:DC41  16  16   INC $14
00:DC43  16  16   INC $00
00:DC45  16  16   LDA $00
00:DC47  16  16   CMP #$0100        ; The loop writes through directory slot 256, the exclusive end offset for column 255.
00:DC4A  16  16   BNE $00:DC3B      ; Repeated end offsets make all remaining columns empty.
00:DC4C  16  16   PLP               ; Restore the saved caller status. The following return instructions are width independent.
```

### 00:DC4D

Restore the saved direct page and data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:DC4D   8   8   PLD               ; Use the illustrated byte-mode caller after PLP.
00:DC4E   8   8   PLB
00:DC4F   8   8   RTS               ; Return to the stage loader.
```

### 00:DC50

Compare the current and prior camera X columns.

```asm
; Source    M   X   Instruction       Interpretation
00:DC50   8   8   PHB
00:DC51   8   8   PHD
00:DC52   8   8   PHP               ; Save caller status. Byte mode is illustrated at entry, with both widths explicitly set to 16 at $DC53.
00:DC53   8   8   REP #$30
00:DC55  16  16   LDA #$0000
00:DC58  16  16   TCD               ; Direct page zero holds the band and iterator scratch.
00:DC59  16  16   LDA $1E7A         ; Start with previous camera X.
00:DC5C  16  16   CMP $1E5D
00:DC5F  16  16   BMI $00:DC77      ; A negative 16-bit difference (previous minus current) takes the rightward path.
00:DC61  16  16   AND #$FFE0        ; Clear the low five bits to compare 32-pixel columns.
00:DC64  16  16   STA $00
00:DC66  16  16   LDA $1E5D
00:DC69  16  16   AND #$FFE0
00:DC6C  16  16   CMP $00
00:DC6E  16  16   BEQ $00:DCA0      ; Unchanged column skips the horizontal pass.
00:DC70  16  16   LDA $1E5D
00:DC73  16  16   STA $00           ; For leftward entry use the new camera X.
00:DC75  16  16   BRA $00:DC8F      ; Build a full-height band.
```

### 00:DC77

Choose the entering right column.

```asm
; Source    M   X   Instruction       Interpretation
00:DC77  16  16   AND #$FFE0        ; Round previous camera X down to a column.
00:DC7A  16  16   STA $00
00:DC7C  16  16   LDA $1E5D
00:DC7F  16  16   AND #$FFE0
00:DC82  16  16   CMP $00
00:DC84  16  16   BEQ $00:DCA0      ; No horizontal rescan for motion within a column.
00:DC86  16  16   LDA $1E5D
00:DC89  16  16   CLC
00:DC8A  16  16   ADC #$0100        ; For rightward entry add 256 pixels to current X.
00:DC8D  16  16   STA $00           ; The reader aligns this sample to a column.
```

### 00:DC8F

Process the horizontal band before testing vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
00:DC8F  16  16   LDA $1E60
00:DC92  16  16   SEC
00:DC93  16  16   SBC #$0020        ; The upper edge is current camera Y minus 32 modulo $10000.
00:DC96  16  16   STA $02
00:DC98  16  16   LDA #$0120
00:DC9B  16  16   STA $04           ; Use an exclusive height of $0120 (288 pixels).
00:DC9D  16  16   JSR $DCE9         ; Read a single column. Even a larger displacement makes only this one horizontal call.
```

### 00:DCA0

Classify vertical motion and form the upper strip.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA0  16  16   LDA $1E60
00:DCA3  16  16   CMP $1E7C         ; Subtract previous Y from current Y for the comparison.
00:DCA6  16  16   BEQ $00:DCE5      ; Equal Y ends the scan.
00:DCA8  16  16   BPL $00:DCBA      ; With equality excluded, a clear N flag selects the lower strip.
00:DCAA  16  16   LDA $1E60
00:DCAD  16  16   SEC
00:DCAE  16  16   SBC #$0020        ; Upward motion starts 32 pixels above current Y.
00:DCB1  16  16   STA $02
00:DCB3  16  16   LDA #$0020
00:DCB6  16  16   STA $04           ; Use a 32-pixel height.
00:DCB8  16  16   BRA $00:DCC8      ; Proceed to the ten-column pass.
```

### 00:DCBA

Form the lower strip.

```asm
; Source    M   X   Instruction       Interpretation
00:DCBA  16  16   LDA $1E60
00:DCBD  16  16   CLC
00:DCBE  16  16   ADC #$00F0        ; Downward motion starts 240 pixels below current camera Y.
00:DCC1  16  16   STA $02
00:DCC3  16  16   LDA #$0020
00:DCC6  16  16   STA $04           ; Use the same 32-pixel height.
```

### 00:DCC8

Scan the vertical strip from left to right.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC8  16  16   LDA $1E5D
00:DCCB  16  16   SEC
00:DCCC  16  16   SBC #$0020        ; Begin at camera X minus 32 pixels.
00:DCCF  16  16   STA $00
00:DCD1  16  16   LDA #$000A
00:DCD4  16  16   STA $06           ; Ten samples cover the left margin through the right margin.
00:DCD6  16  16   JSR $DCE9         ; The same reader enforces bounds and suppresses rows already claimed in the horizontal pass.
00:DCD9  16  16   LDA $00
00:DCDB  16  16   CLC
00:DCDC  16  16   ADC #$0020        ; Advance horizontally by one column.
00:DCDF  16  16   STA $00
00:DCE1  16  16   DEC $06
00:DCE3  16  16   BNE $00:DCD6      ; Continue until all ten calls have run.
00:DCE5  16  16   PLP               ; Restore caller status, including register widths.
```

### 00:DCE6

Finish the scan in the saved caller context.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE6   8   8   PLD               ; The epilogue is independent of the restored widths.
00:DCE7   8   8   PLB               ; Restore the data bank.
00:DCE8   8   8   RTS
```

### 00:DCE9

Reject columns outside the native 8192-pixel span.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE9  16  16   PHB               ; Save the incoming data bank.
00:DCEA  16  16   SEP #$20
00:DCEC   8  16   LDA #$7E
00:DCEE   8  16   PHA
00:DCEF   8  16   PLB               ; Access the directory and rows in bank $7E.
00:DCF0   8  16   REP #$20
00:DCF2  16  16   LDA $00
00:DCF4  16  16   AND #$FFE0        ; Align the sample to a multiple of 32.
00:DCF7  16  16   BIT #$E000        ; Any of the three high bits marks an invalid sample, including left-edge underflow.
00:DCFA  16  16   BEQ $00:DCFF      ; Continue only for X from 0 through 8191.
00:DCFC  16  16   JMP $DDB3         ; Invalid samples restore the bank and return without a directory read.
```

### 00:DCFF

Resolve the half-open range of row addresses for one column.

```asm
; Source    M   X   Instruction       Interpretation
00:DCFF  16  16   LSR A             ; Shift the aligned value four times to get twice the column number.
00:DD00  16  16   LSR A
00:DD01  16  16   LSR A
00:DD02  16  16   LSR A
00:DD03  16  16   CLC
00:DD04  16  16   ADC #$F800        ; Add $F800 to select the directory word.
00:DD07  16  16   STA $10
00:DD09  16  16   LDA ($10)         ; Load the first row offset.
00:DD0B  16  16   STA $14           ; The current row cursor lives at $14.
00:DD0D  16  16   INC $10
00:DD0F  16  16   INC $10
00:DD11  16  16   LDA ($10)         ; Read the adjacent directory word.
00:DD13  16  16   STA $10           ; Reuse $10 as the exclusive end offset.
00:DD15  16  16   LDY #$0001        ; Y indexes the row coordinate at +$01.
00:DD18  16  16   LDA $14
00:DD1A  16  16   CMP $10           ; Compare the current row address with the end before every initial probe.
00:DD1C  16  16   BNE $00:DD21      ; A nonempty range enters the initial Y search.
00:DD1E  16  16   JMP $DDB3         ; Equal pointers also handle empty columns.
```

### 00:DD21

Find the first row inside the strip.

```asm
; Source    M   X   Instruction       Interpretation
00:DD21  16  16   LDA ($14),Y       ; Read integer event Y through the WRAM row pointer.
00:DD23  16  16   SEC
00:DD24  16  16   SBC $02           ; Subtract strip top using word arithmetic.
00:DD26  16  16   CMP $04
00:DD28  16  16   BCC $00:DD34      ; Unsigned difference below height is a hit.
00:DD2A  16  16   LDA $14
00:DD2C  16  16   CLC
00:DD2D  16  16   ADC #$0005        ; Skip any initial miss by exactly five bytes.
00:DD30  16  16   STA $14
00:DD32  16  16   BRA $00:DD1A      ; Test the end pointer again before reading another row.
```

### 00:DD34

Validate availability and request the corresponding slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)         ; Read a word at row start.
00:DD36  16  16   AND #$00FF        ; Discard the adjacent low byte of Y.
00:DD39  16  16   BNE $00:DD98      ; Any nonzero status skips allocation and uses the post-hit loop.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Y now equals three, selecting the source pointer.
00:DD3F  16  16   STA $18           ; The saved offset will be interpreted in bank $29.
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Switch from WRAM to the packed source bank.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)         ; Read source type directly from bank $29.
00:DD4C  16  16   AND #$000F        ; Keep the type nibble.
00:DD4F  16  16   ASL A             ; Double it to index two-byte pool targets.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; The allocator returns with 8-bit A, 16-bit X and Z set if X identifies a free slot.
```

### 00:DD55

Claim the row and copy the placement into the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; On failure, leave the row untouched and continue with the next row in this band.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Temporarily select bank $7E.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Write status $01 only after successful allocation.
00:DD62   8  16   PLB               ; Restore bank $29. Its low addresses mirror WRAM for the slot stores.
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy Y low to slot+$08.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Copy Y high to slot+$09.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy the event ID to +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy its parameter to +$0B.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy integer X low to +$05.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Keep five high X bits and discard the other three, including the column terminator.
00:DD88   8  16   STA $0006,X       ; Complete the 13-bit X value. Neither position fraction is written here.
00:DD8B   8  16   INC $0000,X       ; Turn the free leading byte from zero to one.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Link slot+$0C to the five-byte WRAM row for retirement.
```

### 00:DD95

Restore the bank on both allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95   8  16   REP #$20          ; Failure enters with byte A, success with word A. REP establishes word mode on both paths.
00:DD97  16  16   PLB               ; Pop the bank saved at $DD41, returning to the WRAM rows.
```

### 00:DD98

Walk the contiguous run of Y hits.

```asm
; Source    M   X   Instruction       Interpretation
00:DD98  16  16   LDA $14
00:DD9A  16  16   CLC
00:DD9B  16  16   ADC #$0005        ; Advance to the following five-byte row.
00:DD9E  16  16   STA $14
00:DDA0  16  16   CMP $10
00:DDA2  16  16   BEQ $00:DDB3      ; Stop on the exclusive directory end.
00:DDA4  16  16   LDY #$0001        ; Reset Y after the source copy or allocation attempt.
00:DDA7  16  16   LDA ($14),Y       ; Read next row Y.
00:DDA9  16  16   SEC
00:DDAA  16  16   SBC $02
00:DDAC  16  16   CMP $04
00:DDAE  16  16   BCS $00:DDB3      ; Unlike the initial search, the first subsequent Y miss ends this column, even after an occupied or failed hit.
00:DDB0  16  16   JMP $DD34         ; In-range neighbors go straight to the status test.
```

### 00:DDB3

Finish one column.

```asm
; Source    M   X   Instruction       Interpretation
00:DDB3  16  16   PLB               ; Restore the bank saved at reader entry.
00:DDB4  16  16   RTS               ; Return with word accumulator and index registers.
```

### 29:AF19

Aclanda chooses distance retirement or the inner rectangle helper.

```asm
; Source    M   X   Instruction       Interpretation
29:AF19   8   8   JSL $00D813       ; Test the wider rectangle before drawing or retiring.
29:AF1D   8   8   BCS $29:AF24      ; Carry set selects retirement and rearming.
29:AF1F   8   8   JSL $00D859       ; Inside the wider limits, test the narrower rectangle at $00:D859.
```

### 29:AF23

Return from the inner rectangle path.

```asm
; Source    M   X   Instruction       Interpretation
29:AF23   8   8   RTS               ; Return without the event-clear call.
```

### 29:AF24

Retire Aclanda after a distance failure.

```asm
; Source    M   X   Instruction       Interpretation
29:AF24   8   8   JSL $00DB4B       ; Use the service that releases the linked event for re-entry.
```

### 29:AF28

Return from the rearming service.

```asm
; Source    M   X   Instruction       Interpretation
29:AF28   8  16   RTS               ; The service leaves 16-bit indices enabled.
```

### 29:B14C

Contrast the end of the Aclanda destruction path.

```asm
; Source    M   X   Instruction       Interpretation
29:B14C   8   8   JSL $00DB5C       ; Call local slot teardown directly, retaining the linked event status. The instructions here are independent of index width.
29:B150   8   8   RTS               ; Return to the body dispatcher.
```

## Sources

- `docs/levels/entity-proximity-activation.md`
- `docs/levels/native-spatial-triggers.md`
- `tools/parity/extract_event_activation_source.py`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`

## Open questions

- The stepped setup comparison isolates the shown paths. Scheduling, intervening camera writers, additional admission paths and checkpoint-specific entry conditions need a trace before changing XSharp bootstrap timing.
- The review does not establish the lifetime of $1FB5 or every producer of status $87. Table words beyond stage index 12 were not followed as stages.
- No emulator, rendering or frame comparison was run. Actor-specific destruction policies, indirect callees after $D88C and concurrent slot pressure remain outside this static review.
