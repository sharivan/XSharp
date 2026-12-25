# X2 — Crystal Snail ice block initialization and shared state

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Only type 2 ID $11 reaches $04:DD70 among 35 directory entries. Stage 06 has all three placements in the 13 packaged X2 streams. Native records 4, 78 and 86 at $29:E93F, $29:EB64 and $29:EBA0 have pixel coordinates (128,640), (2712,880) and (3168,880), respectively. Subtype, match and flags are zero. A slot that finds no other occupied slot with ID $11 advances to phase $02. Its next eligible invocation clears 18 shared bytes and seeds 18 integer Y words, then stays in phase $04. A duplicate instead clears its own placement status and retires. Separate type 3 ID $40 actors index both arrays by their own subtype and write changes back. Stage 06 supplies 26 such actors with selectors $00 through $11, including two placements each for $0A through $11.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 pool in low WRAM | $1D18 + $10 * n | 16 | Sixteen slots. Allocation and duplicate lookup read the initial word. The ordinary dispatcher tests byte zero and the restricted dispatcher tests its high bit. | `00:DACD`, `00:DAD0`, `00:DAD7`, `00:DADB`, `80:D066`, `80:D087`, `08:DE52` |
| Type 2 slot direct page | +$01 | 1 | Phase offset. Zero tests uniqueness, two initializes, four holds the slot. | `04:DD70`, `04:DD89`, `04:DDAC` |
| Type 2 slot direct page | +$0A | 1 | ID $11. Duplicate matching compares only this byte. | `00:DD75`, `80:D06A`, `08:DE59`, `08:DE5C` |
| Type 2 slot direct page | +$0B | 1 | Placement parameter from byte four. All three markers use zero. No initializer phase reads it. | `00:DD7B` |
| Type 2 slot direct page | +$0C | 2 | Placement offset in $7E. Duplicate retirement clears the pointed status byte if nonzero. | `00:DD92`, `00:DB4F`, `00:DB58` |
| WRAM bank $7E | $FA02 + 5 * n | 5 | Status byte, integer Y word at +1 and ROM record offset at +3. Column boundaries come from $7E:F800. | `00:DBAE`, `00:DD21`, `00:DD34`, `00:DD3D`, `00:DD60`, `00:DD9B` |
| Source bank $29 | $E93F, $EB64, $EBA0 | 7 | Type in the low nibble of byte zero, Y at +1, ID at +3, subtype at +4, X in the low thirteen bits at +5. | `00:DD4C`, `00:DD69`, `00:DD75`, `00:DD7B`, `00:DD81`, `00:DD86` |
| Scratch in low WRAM | $0000 + Y | 2 | One matched address per two-byte step. Self is written but excluded from the returned count. Only Y is examined by the marker. | `08:DE63`, `08:DE6D`, `08:DE6F`, `04:DD7F` |
| ROM data bank $06 | $F17C | 36 | Eighteen integer Y words. Selectors 0 through 7 start at 1008. Remaining values are 1264, 1152, 960, 1024, 1088, 1152, 1088, 1152, 1088 and 1152 pixels. | `04:DD9B`, `04:DD9D` |
| Shared WRAM bank $7F | $CD90 | 18 | State bytes through $CDA1. Zero initially. A damage path replaces two with $FF, blocking actor reentry. | `04:DD92`, `03:CB52`, `03:CBE6`, `03:CBFD` |
| Shared WRAM bank $7F | $CDB0 | 36 | Current integer Y words through $CDD3, indexed by twice the subtype. Falling contact updates the word. | `04:DDA0`, `03:CB44`, `03:CC3F` |
| Type 3 block direct page | +$0B | 1 | Selector for one of eighteen logical blocks. The actor guard compares this byte together with the ID. | `03:CB31`, `03:CD59`, `03:CB50`, `03:CC37` |
| Type 3 block direct page | +$35 | 4 | Original X and Y placement words used for the 256-pixel distance check independently on each axis. | `03:CB39`, `03:CB3D`, `03:CD22`, `03:CD33` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:D3DD` | `20 E9` | `29` | `29:E920` | `00:DBA1` | Stage 06 offset twelve in the word table at $29:D3D1. Stream in DB=$29. |
| `00:9903` | `50 DC` | `00` | `00:DC50` | `00:9902` | Moving-camera admission after the active pass. |
| `00:DC9E` | `E9 DC` | `00` | `00:DCE9` | `00:DC9D` | Horizontal entry scans one column. |
| `00:DCD7` | `E9 DC` | `00` | `00:DCE9` | `00:DCD6` | Vertical entry scans ten columns. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Select pool by the source type nibble. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Third of four words at $DA75. Offset four selects the type 2 pool. |
| `80:F85A` | `CB F8` | `80` | `80:F8CB` | `80:D06E` | ID $11 gives offset $22 at $80:F838. Restricted pass $80:D08F uses the same word in the mirrored program bank. |
| `80:F8CC` | `70 DD 04` | encoded | `04:DD70` | `80:F8CB` | The only JSL veneer to this handler in the 35-entry type 2 directory. |
| `04:DD75` | `7B DD` | `04` | `04:DD7B` | `04:DD72` | Phase zero, first of three contiguous bank-$04 words. |
| `04:DD77` | `8C DD` | `04` | `04:DD8C` | `04:DD72` | Phase two initializes the arrays. |
| `04:DD79` | `AF DD` | `04` | `04:DDAF` | `04:DD72` | Phase four retains the slot. |
| `04:DD7C` | `4A DE 08` | encoded | `08:DE4A` | `04:DD7B` | Type 2 duplicate search by byte ID. |
| `04:DD84` | `4B DB 00` | encoded | `00:DB4B` | `04:DD83` | Tail jump to release a duplicate and its placement status. |
| `03:CB24` | `2C CB` | `03` | `03:CB2C` | `03:CB21` | Block phase zero reads the initialized arrays. |
| `03:CB26` | `9A CB` | `03` | `03:CB9A` | `03:CB21` | Block phase two checks distance. |
| `03:CB28` | `9E CC` | `03` | `03:CC9E` | `03:CB21` | Block phase four removes a destroyed actor. |
| `03:CB2A` | `A7 CC` | `03` | `03:CCA7` | `03:CB21` | Block phase six releases the placement directly. |
| `03:CB2D` | `41 CD` | `03` | `03:CD41` | `03:CB2C` | Type 3 duplicate guard checks an ID and selector pair. |
| `03:CB9B` | `1C CD` | `03` | `03:CD1C` | `03:CB9A` | Check distance to original placement. |
| `03:CB59` | `4B DB 00` | encoded | `00:DB4B` | `03:CB58` | Release a duplicate or previously destroyed actor. |
| `03:CCA8` | `4B DB 00` | encoded | `00:DB4B` | `03:CCA7` | Retire the actor after phase four or six. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Reset sets the data bank after the word copy loop entered with REP #$30 at $801E.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Narrow the accumulator and indices.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; DB becomes $06. Long subroutine calls change the program bank independently.
```

### 00:DB96

Stage stream selection after D=0 and SEP #$30.

```asm
; Source    M   X   Instruction       Interpretation
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Select DB=$29 for the source event stream.
00:DB9A   8   8   LDA $1FAD         ; Use twice the stage ID as a byte offset.
00:DB9D   8   8   ASL A
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Stage $06 selects $29:D3DD, containing $E920.
00:DBA4  16   8   STA $10           ; Store the source offset. The three ID $11 records are in columns 4, 84 and 99.
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; Initialize the column directory offset.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18           ; Initialize the five-byte placement list offset.
```

### 00:98FF

The ordinary stage route processes active actor slots before scanning moving-camera bands.

```asm
; Source    M   X   Instruction       Interpretation
00:98FF   8   8   JSR $CE73         ; The active pass includes the type 2 handler loop.
00:9902   8   8   JSR $DC50         ; Slots allocated here must await a later eligible dispatch on this route.
```

### 00:DC50

Moving-camera scan. Save DB, D and P before selecting word arithmetic and D=0.

```asm
; Source    M   X   Instruction       Interpretation
00:DC50   8   8   PHB
00:DC51   8   8   PHD
00:DC52   8   8   PHP
00:DC53   8   8   REP #$30          ; Select 16-bit operands and indices.
00:DC55  16  16   LDA #$0000
00:DC58  16  16   TCD               ; Set the direct page to zero.
00:DC59  16  16   LDA $1E7A
00:DC5C  16  16   CMP $1E5D
00:DC5F  16  16   BMI $00:DC77      ; Negative old-X minus current-X selects the rightward branch.
00:DC61  16  16   AND #$FFE0        ; Mask positions to 32-pixel columns.
00:DC64  16  16   STA $00
00:DC66  16  16   LDA $1E5D
00:DC69  16  16   AND #$FFE0
00:DC6C  16  16   CMP $00
00:DC6E  16  16   BEQ $00:DCA0      ; Skip the horizontal scan if both columns match.
00:DC70  16  16   LDA $1E5D
00:DC73  16  16   STA $00           ; A leftward crossing uses current camera X.
00:DC75  16  16   BRA $00:DC8F      ; Join the common Y band.
```

### 00:DC77

Horizontal entry and vertical movement tests.

```asm
; Source    M   X   Instruction       Interpretation
00:DC77  16  16   AND #$FFE0
00:DC7A  16  16   STA $00
00:DC7C  16  16   LDA $1E5D
00:DC7F  16  16   AND #$FFE0
00:DC82  16  16   CMP $00
00:DC84  16  16   BEQ $00:DCA0      ; Skip a horizontal scan within the same column.
00:DC86  16  16   LDA $1E5D
00:DC89  16  16   CLC
00:DC8A  16  16   ADC #$0100        ; Rightward crossing uses camera X plus 256.
00:DC8D  16  16   STA $00
00:DC8F  16  16   LDA $1E60
00:DC92  16  16   SEC
00:DC93  16  16   SBC #$0020
00:DC96  16  16   STA $02           ; Set the band start 32 pixels above camera Y.
00:DC98  16  16   LDA #$0120
00:DC9B  16  16   STA $04           ; Scan a height of 288 pixels.
00:DC9D  16  16   JSR $DCE9         ; Search the selected column.
00:DCA0  16  16   LDA $1E60
00:DCA3  16  16   CMP $1E7C
00:DCA6  16  16   BEQ $00:DCE5      ; No Y change finishes the scan.
00:DCA8  16  16   BPL $00:DCBA      ; A nonnegative difference after excluding equality selects the downward band.
00:DCAA  16  16   LDA $1E60
00:DCAD  16  16   SEC
00:DCAE  16  16   SBC #$0020
00:DCB1  16  16   STA $02           ; Upward movement uses camera Y minus 32 pixels.
00:DCB3  16  16   LDA #$0020
00:DCB6  16  16   STA $04           ; Use a band 32 pixels high.
00:DCB8  16  16   BRA $00:DCC8      ; Join the ten-column sweep.
```

### 00:DCBA

Vertical entry scans ten columns at 32-pixel intervals.

```asm
; Source    M   X   Instruction       Interpretation
00:DCBA  16  16   LDA $1E60
00:DCBD  16  16   CLC
00:DCBE  16  16   ADC #$00F0        ; Downward movement starts at camera Y plus 240 pixels.
00:DCC1  16  16   STA $02
00:DCC3  16  16   LDA #$0020
00:DCC6  16  16   STA $04           ; Set band height to 32 pixels.
00:DCC8  16  16   LDA $1E5D
00:DCCB  16  16   SEC
00:DCCC  16  16   SBC #$0020
00:DCCF  16  16   STA $00           ; Begin at camera X minus 32 pixels.
00:DCD1  16  16   LDA #$000A
00:DCD4  16  16   STA $06           ; Set the count to ten.
00:DCD6  16  16   JSR $DCE9         ; Process the next column.
00:DCD9  16  16   LDA $00
00:DCDB  16  16   CLC
00:DCDC  16  16   ADC #$0020
00:DCDF  16  16   STA $00           ; Advance by 32 pixels.
00:DCE1  16  16   DEC $06
00:DCE3  16  16   BNE $00:DCD6      ; Repeat while columns remain.
00:DCE5  16  16   PLP               ; Recover caller widths from the saved status.
```

### 00:DCE6

The ordinary caller saved byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE6   8   8   PLD               ; Restore D and DB before returning.
00:DCE7   8   8   PLB
00:DCE8   8   8   RTS
```

### 00:DCE9

Read the 32-pixel column from the placement directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE9  16  16   PHB
00:DCEA  16  16   SEP #$20
00:DCEC   8  16   LDA #$7E
00:DCEE   8  16   PHA
00:DCEF   8  16   PLB               ; Select DB=$7E for status records and the column directory.
00:DCF0   8  16   REP #$20
00:DCF2  16  16   LDA $00
00:DCF4  16  16   AND #$FFE0        ; Round X down to a 32-pixel boundary.
00:DCF7  16  16   BIT #$E000
00:DCFA  16  16   BEQ $00:DCFF      ; Only candidates below $2000 have no bits in $E000.
00:DCFC  16  16   JMP $DDB3         ; Invalid column returns through the common bank restore.
```

### 00:DCFF

Resolve the column boundaries into offsets.

```asm
; Source    M   X   Instruction       Interpretation
00:DCFF  16  16   LSR A             ; Four right shifts after masking give twice the column number.
00:DD00  16  16   LSR A
00:DD01  16  16   LSR A
00:DD02  16  16   LSR A
00:DD03  16  16   CLC
00:DD04  16  16   ADC #$F800        ; Use directory base $7E:F800.
00:DD07  16  16   STA $10
00:DD09  16  16   LDA ($10)
00:DD0B  16  16   STA $14           ; Store the initial row offset.
00:DD0D  16  16   INC $10
00:DD0F  16  16   INC $10
00:DD11  16  16   LDA ($10)
00:DD13  16  16   STA $10           ; Next directory word is the exclusive end.
00:DD15  16  16   LDY #$0001        ; Use Y=1 to read the Y coordinate.
00:DD18  16  16   LDA $14
00:DD1A  16  16   CMP $10
00:DD1C  16  16   BNE $00:DD21      ; An unexhausted range reaches the coordinate test.
00:DD1E  16  16   JMP $DDB3         ; Exit at column end.
```

### 00:DD21

Search for the first row whose unsigned Y minus band start is below band height.

```asm
; Source    M   X   Instruction       Interpretation
00:DD21  16  16   LDA ($14),Y
00:DD23  16  16   SEC
00:DD24  16  16   SBC $02
00:DD26  16  16   CMP $04
00:DD28  16  16   BCC $00:DD34      ; In-range rows reach the status test.
00:DD2A  16  16   LDA $14
00:DD2C  16  16   CLC
00:DD2D  16  16   ADC #$0005        ; Advance by five bytes per placement.
00:DD30  16  16   STA $14
00:DD32  16  16   BRA $00:DD1A      ; Check for column end before the next Y test.
```

### 00:DD34

Resolve each eligible placement to a seven-byte ROM record.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)
00:DD36  16  16   AND #$00FF        ; Use the low status byte only.
00:DD39  16  16   BNE $00:DD98      ; A nonzero status skips allocation.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Y has advanced to three, selecting the bank-local ROM offset.
00:DD3F  16  16   STA $18
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Select DB=$29 for the event bytes.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Use the type nibble. The three markers have type 2.
00:DD4F  16  16   ASL A             ; Double the type for the allocator word table.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; The allocator returns byte A and word X. Z set means success.
```

### 00:DD55

Populate a new slot after the allocator returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; No slot leaves the status clear.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Select DB=$7E for a one-byte status store.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Set placement status to one.
00:DD62   8  16   PLB               ; Return to DB=$29 for the seven-byte record.
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy source Y into slot +$08 and +$09.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Source byte three is the ID at slot +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Byte four becomes the parameter at +$0B. No initializer phase reads it.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Source byte five is the low X coordinate.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Mask the last byte to five X coordinate bits.
00:DD88   8  16   STA $0006,X       ; Store the high X byte.
00:DD8B   8  16   INC $0000,X       ; Mark the allocated slot active with value one.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Store the WRAM placement offset for later release.
```

### 00:DD95

Allocation success enters with M16. Failure may enter with M8. REP normalizes both.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95  16  16   REP #$20          ; Widen A before advancing the row.
00:DD97  16  16   PLB               ; Restore the placement bank.
00:DD98  16  16   LDA $14
00:DD9A  16  16   CLC
00:DD9B  16  16   ADC #$0005        ; Add the five-byte record stride.
00:DD9E  16  16   STA $14
00:DDA0  16  16   CMP $10
00:DDA2  16  16   BEQ $00:DDB3      ; Exit at column end.
00:DDA4  16  16   LDY #$0001
00:DDA7  16  16   LDA ($14),Y
00:DDA9  16  16   SEC
00:DDAA  16  16   SBC $02
00:DDAC  16  16   CMP $04
00:DDAE  16  16   BCS $00:DDB3      ; An out-of-band row ends this run after processing has started.
00:DDB0  16  16   JMP $DD34         ; Test the next eligible row status.
```

### 00:DDB3

Column exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DDB3  16  16   PLB               ; Restore the original data bank.
00:DDB4  16  16   RTS
```

### 00:DA70

Select a pool from the doubled event type.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; Type 2 uses the word at $DA79.
```

### 00:DACB

Find a vacant type 2 slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30
00:DACD  16  16   LDX #$1D18        ; Start at $1D18.
00:DAD0  16  16   LDA $0000,X
00:DAD3  16  16   BEQ $00:DAFF      ; A zero first word selects the slot.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Each slot spans sixteen bytes.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; The exclusive end is $1E18.
00:DADE  16  16   BCC $00:DAD0      ; Repeat below that end.
00:DAE0  16  16   SEP #$20
00:DAE2   8  16   LDA #$01          ; On exhaustion return one with Z clear.
00:DAE4   8  16   RTL
```

### 00:DAFF

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. Return the 16-bit slot address in X.
00:DB01   8  16   RTL
```

### 80:D064

Ordinary slot dispatch in the inventory mirror. TCD has just installed the current slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D064  16   8   SEP #$30          ; Normalize A and X to bytes.
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071      ; Skip an inactive slot.
80:D06A   8   8   LDA $0A           ; Read the ID independently of its parameter.
80:D06C   8   8   ASL A
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; The doubled ID $11 gives byte offset $22 into the 35-word table.
```

### 80:D085

Restricted slot pass uses the same program-bank table.

```asm
; Source    M   X   Instruction       Interpretation
80:D085  16   8   SEP #$30          ; Normalize both widths.
80:D087   8   8   LDA $00
80:D089   8   8   BPL $80:D092      ; Only bit 7 set passes. A newly admitted value one is skipped.
80:D08B   8   8   LDA $0A
80:D08D   8   8   ASL A
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Use the same doubled ID when eligible.
```

### 80:F8CB

The only type 2 veneer for this target.

```asm
; Source    M   X   Instruction       Interpretation
80:F8CB   8   8   JSL $04DD70       ; JSL into bank $04 with D still pointing to the short slot.
```

### 80:F8CF

The short return is independent of operand width.

```asm
; Source    M   X   Instruction       Interpretation
80:F8CF   8   8   RTS               ; Shown for the ordinary M8/X8 path. Duplicate retirement returns M8/X16 to the same RTS.
```

### 04:DD70

Three-word local phase table.

```asm
; Source    M   X   Instruction       Interpretation
04:DD70   8   8   LDX $01           ; Read the phase byte, separate from the placement parameter.
04:DD72   8   8   JMP ($DD75,X)     ; Use byte offsets zero, two or four in bank $04. No local range check.
```

### 04:DD7B

Phase zero rejects a duplicate initializer by ID.

```asm
; Source    M   X   Instruction       Interpretation
04:DD7B   8   8   JSL $08DE4A       ; Return twice the number of other matching slots in Y.
04:DD7F   8   8   CPY #$00          ; The search restores byte indices.
04:DD81   8   8   BEQ $04:DD87      ; Zero continues to the phase change.
04:DD83   8   8   JML $00DB4B       ; Tail jump to placement-aware retirement. Neither shared array is touched.
```

### 04:DD87

A unique marker arms the next phase and returns.

```asm
; Source    M   X   Instruction       Interpretation
04:DD87   8   8   LDA #$02
04:DD89   8   8   STA $01           ; Set phase two. The arrays still retain their old values on this invocation.
04:DD8B   8   8   RTL
```

### 04:DD8C

Phase two initializes two disjoint arrays in descending selector order.

```asm
; Source    M   X   Instruction       Interpretation
04:DD8C   8   8   SEP #$30          ; Force byte A and indices.
04:DD8E   8   8   LDX #$11          ; Start at selector $11, the last of eighteen.
04:DD90   8   8   LDA #$00
04:DD92   8   8   STA $7FCD90,X     ; Clear the selector-specific state byte.
04:DD96   8   8   DEX
04:DD97   8   8   BPL $04:DD92      ; Include zero. Wrapping to $FF sets N and ends this loop.
04:DD99   8   8   REP #$20          ; Widen A only for the coordinate copy.
04:DD9B  16   8   LDX #$22          ; Start at byte offset $22, twice the last selector.
04:DD9D  16   8   LDA $F17C,X       ; Load a Y word from inherited DB:$F17C plus twice the selector.
04:DDA0  16   8   STA $7FCDB0,X     ; Store it in the separate word array. Bytes $CDA2 through $CDAF remain untouched.
04:DDA4  16   8   DEX
04:DDA5  16   8   DEX
04:DDA6  16   8   BPL $04:DD9D      ; Two decrements per word. Offset zero is included before wrapping to $FE.
04:DDA8  16   8   SEP #$30          ; Return to byte widths.
04:DDAA   8   8   LDA #$04
04:DDAC   8   8   STA $01           ; Set phase four and retain the active and placement status bytes.
04:DDAE   8   8   RTL
```

### 04:DDAF

Phase four retains the unique slot.

```asm
; Source    M   X   Instruction       Interpretation
04:DDAF   8   8   RTL               ; Immediate return. No repeat initialization, camera gate or self-retirement occurs here.
```

### 08:DE4A

Duplicate scan includes resident phase-four slots and ignores their positions and parameters.

```asm
; Source    M   X   Instruction       Interpretation
08:DE4A   8   8   REP #$30          ; Use 16-bit slot addresses and scratch offsets.
08:DE4C  16  16   LDY #$0000        ; Clear the output byte offset.
08:DE4F  16  16   LDX #$1D18        ; Start at the first type 2 slot.
08:DE52  16  16   LDA $0000,X
08:DE55  16  16   BEQ $08:DE71      ; Only a zero first word skips an unoccupied slot.
08:DE57  16  16   SEP #$20          ; Read a single ID byte.
08:DE59   8  16   LDA $000A,X
08:DE5C   8  16   CMP $0A           ; Compare to the current ID.
08:DE5E   8  16   REP #$20
08:DE60  16  16   BNE $08:DE71      ; Different IDs do not enter the scratch list.
08:DE62  16  16   TXA
08:DE63  16  16   STA $0000,Y       ; Write the matched slot address before checking self. A self entry can be overwritten.
08:DE66  16  16   TDC
08:DE67  16  16   STA $002C         ; Save the caller direct page at $002C.
08:DE6A  16  16   CPX $002C
08:DE6D  16  16   BEQ $08:DE71      ; Self does not advance the list cursor.
08:DE6F  16  16   INY               ; Two increments per other match. Y is at most 30 for the active caller.
08:DE70  16  16   INY
08:DE71  16  16   TXA
08:DE72  16  16   CLC
08:DE73  16  16   ADC #$0010        ; Advance by sixteen bytes.
08:DE76  16  16   TAX
08:DE77  16  16   CMP #$1E18
08:DE7A  16  16   BCC $08:DE52      ; Continue below the exclusive pool end.
08:DE7C  16  16   SEP #$30          ; Return byte A and indices.
08:DE7E   8   8   RTL
```

### 00:DB4B

Placement-aware retirement shared by rejected markers and actors.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Widen X for the placement offset.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; A zero offset skips the external status write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Install DB=$7E temporarily.
00:DB58   8  16   STZ $0000,X       ; Clear exactly one placement byte, permitting a later scan to admit it again.
00:DB5B   8  16   PLB               ; Restore the data bank.
00:DB5C   8  16   REP #$20          ; Use word stores on this slot.
00:DB5E  16  16   STZ $00           ; Clear active and phase together.
00:DB60  16  16   STZ $02           ; Clear offsets two and three.
00:DB62  16  16   STZ $0E           ; Clear +$0E and +$0F. The entire slot is not erased.
00:DB64  16  16   SEP #$20          ; Restore byte A. X remains sixteen bits.
00:DB66   8  16   RTL
```

### 03:CB1F

Separate type 3 ID $40 actor dispatcher. D now names an actor slot.

```asm
; Source    M   X   Instruction       Interpretation
03:CB1F   8   8   LDX $01
03:CB21   8   8   JMP ($CB24,X)     ; Four bank-local words select entry, active, removal or release.
```

### 03:CB2C

Actor entry reads the shared Y word and state byte using its own subtype.

```asm
; Source    M   X   Instruction       Interpretation
03:CB2C   8   8   JSR $CD41         ; The actor duplicate guard compares the full ID and parameter pair.
03:CB2F   8   8   BNE $03:CB58      ; A duplicate releases its own placement.
03:CB31   8   8   LDA $0B           ; Use the actor subtype, with packaged values $00 through $11.
03:CB33   8   8   ASL A             ; Double to obtain word offsets. No local range check.
03:CB34   8   8   TAX
03:CB35   8   8   REP #$20
03:CB37  16   8   LDA $05
03:CB39  16   8   STA $35           ; Retain the original placement X.
03:CB3B  16   8   LDA $08
03:CB3D  16   8   STA $37           ; Retain the original placement Y.
03:CB3F  16   8   LDA $D50D,X       ; Read X separately from the word table at DB:$D50D.
03:CB42  16   8   STA $05           ; Replace actor integer X.
03:CB44  16   8   LDA $7FCDB0,X     ; Read the initialized or updated Y word from bank $7F.
03:CB48  16   8   STA $08           ; Replace actor integer Y.
03:CB4A  16   8   STZ $1A           ; Clear both velocity words.
03:CB4C  16   8   STZ $1C
03:CB4E  16   8   SEP #$20
03:CB50   8   8   LDX $0B           ; Use the undoubled subtype for the state array.
03:CB52   8   8   LDA $7FCD90,X
03:CB56   8   8   BPL $03:CB5C      ; A nonnegative state continues. Bit 7 set rejects the placement.
03:CB58   8   8   JML $00DB4B       ; Release a duplicate or previously destroyed actor.
```

### 03:CD41

Type 3 duplicate guard checks the two-byte identity in a different pool.

```asm
; Source    M   X   Instruction       Interpretation
03:CD41   8   8   REP #$30
03:CD43  16  16   TDC
03:CD44  16  16   STA $0000         ; Save the actor direct page.
03:CD47  16  16   LDX #$0D18        ; First candidate is $0D18.
03:CD4A  16  16   LDY #$000F        ; Inspect fifteen slots.
03:CD4D  16  16   CPX $0000
03:CD50  16  16   BEQ $03:CD5E      ; Exclude self.
03:CD52  16  16   LDA $0000,X
03:CD55  16  16   BEQ $03:CD5E      ; Exclude empty slots.
03:CD57  16  16   LDA $0A
03:CD59  16  16   CMP $000A,X       ; Use a 16-bit comparison covering both ID and subtype.
03:CD5C  16  16   BEQ $03:CD6A      ; An equal pair rejects this placement.
03:CD5E  16  16   TXA
03:CD5F  16  16   CLC
03:CD60  16  16   ADC #$0040        ; Stride is $40 bytes.
03:CD63  16  16   TAX
03:CD64  16  16   DEY
03:CD65  16  16   BNE $03:CD4D      ; Continue while the count is nonzero.
03:CD67  16  16   SEP #$32          ; Set both byte widths and return Z set on success.
03:CD69   8   8   RTS
```

### 03:CD6A

A matching actor pair aborts the scan.

```asm
; Source    M   X   Instruction       Interpretation
03:CD6A  16  16   SEP #$30
03:CD6C   8   8   REP #$02          ; Return Z clear on a duplicate.
03:CD6E   8   8   RTS
```

### 03:CB9A

Active block lifetime depends on distance to the placement independently of the marker.

```asm
; Source    M   X   Instruction       Interpretation
03:CB9A   8   8   JSR $CD1C         ; Compare the player to the saved coordinates.
03:CB9D   8   8   BCC $03:CBA4      ; Carry clear retains an actor within range on both axes.
03:CB9F   8   8   LDA #$06
03:CBA1   8   8   STA $01           ; Otherwise select phase six for retirement on a later dispatch.
03:CBA3   8   8   RTL
```

### 03:CD1C

Separate axis thresholds against saved coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:CD1C   8   8   REP #$20
03:CD1E  16   8   LDA $09DD
03:CD21  16   8   SEC
03:CD22  16   8   SBC $35           ; Subtract the original X from player X.
03:CD24  16   8   BPL $03:CD2A      ; Convert a negative result to its magnitude.
03:CD26  16   8   EOR #$FFFF
03:CD29  16   8   INC A
03:CD2A  16   8   CMP #$0100
03:CD2D  16   8   BCS $03:CD3E      ; Return carry set immediately if X distance is at least 256 pixels.
03:CD2F  16   8   LDA $09E0
03:CD32  16   8   SEC
03:CD33  16   8   SBC $37           ; Repeat for the original Y.
03:CD35  16   8   BPL $03:CD3B      ; Nonnegative values skip conversion.
03:CD37  16   8   EOR #$FFFF
03:CD3A  16   8   INC A
03:CD3B  16   8   CMP #$0100        ; Compare Y distance with 256 and return the carry result.
03:CD3E  16   8   SEP #$20
03:CD40   8   8   RTS
```

### 03:CBDF

One block damage path persists the next state byte.

```asm
; Source    M   X   Instruction       Interpretation
03:CBDF   8   8   LDX $0B
03:CBE1   8   8   LDA $7FCD90,X     ; Read the shared state.
03:CBE5   8   8   INC A
03:CBE6   8   8   STA $7FCD90,X     ; Store the incremented byte before updating the map.
03:CBEA   8   8   JSR $CD05         ; Pass the new state to the map helper.
03:CBED   8   8   LDX $0B
03:CBEF   8   8   LDA $7FCD90,X
03:CBF3   8   8   CMP #$02
03:CBF5   8   8   BEQ $03:CBFB      ; State two is replaced by the negative sentinel.
03:CBF7   8   8   JML $08C690       ; Other values continue to the animation service.
```

### 03:CBFB

Second damage stage marks the selector destroyed.

```asm
; Source    M   X   Instruction       Interpretation
03:CBFB   8   8   LDA #$FF
03:CBFD   8   8   STA $7FCD90,X     ; Write $FF, which the entry test rejects on subsequent placements.
03:CC01   8   8   LDA #$04
03:CC03   8   8   STA $01           ; Select removal phase four.
03:CC05   8   8   RTL
```

### 03:CC31

Falling block contact writes back its current height.

```asm
; Source    M   X   Instruction       Interpretation
03:CC31   8   8   LDA $2B
03:CC33   8   8   BIT #$04
03:CC35   8   8   BEQ $03:CC58      ; Without contact bit two skip the write.
03:CC37   8   8   LDA $0B
03:CC39   8   8   ASL A             ; Double the selector for word access.
03:CC3A   8   8   TAX
03:CC3B   8   8   REP #$20
03:CC3D  16   8   LDA $08
03:CC3F  16   8   STA $7FCDB0,X     ; Persist the current integer Y.
03:CC43  16   8   SEP #$20
03:CC45   8   8   LDX $0B
03:CC47   8   8   LDA $7FCD90,X     ; Read the byte state by undoubled subtype.
03:CC4B   8   8   JSR $CD05         ; Refresh the map with that state.
03:CC4E   8   8   LDA #$22
03:CC50   8   8   JSL $00851E       ; Submit a system command after the map update.
03:CC54   8   8   STZ $02           ; Reset the movement substate.
03:CC56   8   8   BRA $03:CC9A      ; Rejoin the active actor tail.
```

### 03:CC9E

Block retirement leaves the resident type 2 initializer alone.

```asm
; Source    M   X   Instruction       Interpretation
03:CC9E   8   8   LDA #$02
03:CCA0   8   8   JSR $CD05         ; Phase four requests the final map state.
03:CCA3   8   8   JSL $08E0F0       ; Run the removal helper.
03:CCA7   8   8   JML $00DB4B       ; Phase six enters here directly. Release only the current actor placement.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x2-event-review.md`
- `docs/levels/x2-open-event-audit.md`
- `docs/parity/x2-spin-wheel/drillable-blocks.md`
- `docs/parity/x2-spin-wheel/drillable-block-source.json`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`

## Open questions

- The type 2 switch in MMXCoreLoader.LoadEventsToEngine preserves each native row through AddOriginalEvent but has no X2 ID $11 constructor. The similarly numbered door case belongs to type 0 and another game. LevelEntityLoader has no native X2 $11 route in the reviewed event pass. The packaged stage has two env_palette_animation entries at each marker, no dedicated initializer there and 26 original_object entries for ID $40. No shared two-phase initialization or duplicate retirement was found on that route.
- Static data and code checks only. The ordinary moving-camera scan is included. Initial preload, checkpoint restart timing, competing slots and external pool clearing remain unverified. A phase $04 slot prevents another initializer by ID while resident. No guarantee of permanence across stage reloads.
- The type 3 excerpts establish the shared layout and a write-back path, not full enemy behavior or rendering. Table bases $F17C and $D50D depend on inherited DB=$06, consistent with reset setup and existing research. The inventory uses $80 for the low ROM mirror. The matching $00 bank code does not imply a separate copy in WRAM.
