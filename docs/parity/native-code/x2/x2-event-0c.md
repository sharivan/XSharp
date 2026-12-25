# X2 — Wire Sponge background transitions and re-entry

In X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c, type 2 ID $0C alone reaches $04:DC71 through the directory word at $80:F850 and veneer at $80:F8B6. The stage $02 source contains two entrances at (1920,640) and (1920,896), both with parameter zero. Either can drive one background controller. Its first visit scans all sixteen small slots for a second live $0C. Player position and the remembered horizontal band then select either a 20-update BG2 hide with half-speed tracking or two successive hidden page rises. An east exit in the upper region leaves the source event marked, whereas west exits and duplicates clear the linked byte for later admission. The receiver uses D=$1E98, word A and byte indexes. Its mode-$02 distance correction uses thresholds 16 and 264 pixels and a 256-pixel page adjustment for large gaps.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$00 | 1 | Activation byte. Allocation increments it to one. The ordinary scan checks nonzero and the restricted scan requires bit 7. The allocator and duplicate scan both test the word including +$01. | `00:DD8B`, `00:D066`, `00:D087`, `08:DE52`, `00:DB5E` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$01 | 1 | One-time initialization flag. Only a zero value runs the duplicate scan. | `04:DC71`, `04:DC80`, `00:DB5E` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$02 | 1 | Current action. Values 0 and 4 alias the outer countdown, 2 is the two-page rise, 6 is idle. A rejected band crossing preserves this value. | `04:DC84`, `04:DCB5`, `04:DD6B`, `04:DCE9`, `04:DD34` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$03 | 1 | Phase local to the action. Zero initializes. One indicates the outer timer. Middle phases 2 and 4 wait for successive page completions. | `04:DD6D`, `04:DCC7`, `04:DCEC`, `04:DCF9`, `04:DD1C` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$04 | 1 | Most recently sampled band 0, 2 or 4, initialized to sentinel 6. Updated before the Y admission check. | `04:DC88`, `04:DCAE`, `04:DD55` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$05 | 1 | Originally X low, then the previous sampled band. The control thresholds use player X instead of this placement coordinate. | `00:DD81`, `04:DCB0`, `04:DD57` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$06 | 1 | Originally X high masked to five bits. Outer actions repurpose it as the twenty-visit countdown. | `00:DD88`, `04:DCCB`, `04:DCDE` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$08 | 2 | Placement Y in integer pixels. The camera row determines admission. The controller itself checks player Y. | `00:DD69`, `00:DD6F` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$0A | 1 | Event ID $0C, the duplicate key and the directory index before doubling. | `00:DD75`, `00:D06A`, `08:DE5C` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$0B | 1 | Source parameter zero in both stage $02 records. The reviewed controller does not consult it. | `00:DD7B` |
| Type 2 slot D=$1D18 + $10 times index 0..15 | +$0C | 2 | Pointer to the five-byte camera row in bank $7E. A null pointer suppresses the status clear. | `00:DD92`, `00:DB4F`, `00:DB58` |
| WRAM $7E:0000 | $00C1 | 1 | Main-screen enable mask. The handler clears or sets bit 1 only. A retirement leaves it unchanged. | `04:DCCF`, `04:DCE4`, `04:DD0D`, `04:DD38` |
| WRAM $7E:0000 | $09DD | 2 | Unsigned player X in integer pixels. West boundary 1728, upper east boundary 3008. | `04:DC94`, `04:DCA0`, `04:DD46` |
| WRAM $7E:0000 | $09E0 | 2 | Unsigned integer Y. Values below 1024 enable upper exit and nonzero band changes. | `04:DC8C`, `04:DD61` |
| WRAM $7E:0000 | $1E98 | 1 | Nonzero enables the auxiliary background update. Outer startup increments it, hold clears it. | `04:DCDA`, `00:DEF5`, `00:E014` |
| WRAM $7E:0000 | $1E99 | 1 | Even receiver mode offset. Values $02, $06 and $0C select half tracking, rise and hold. | `04:DCD4`, `00:DEF0`, `00:E02C`, `00:E00E` |
| WRAM $7E:0000 | $1E9A | 2 | Low byte is the rise step and high byte the saved return mode. The completion store clears both after X8 restores the mode. | `00:E027`, `00:E02F`, `00:DFF0`, `00:DFFF`, `00:E003` |
| WRAM $7E:0000 | $1E9D | 2 | Background X in pixels. First page zero, second page 256. The receiver publishes the current word at $00B9. | `04:DD00`, `04:DD20`, `04:DD25`, `00:DEFC`, `00:DEFE` |
| WRAM $7E:0000 | $1EA0 | 2 | Background Y in pixels. First page sets 1280. Second page uses the completed first Y. The receiver publishes it at $00BB. | `04:DD06`, `00:DFEC`, `00:DFF9`, `00:DF01`, `00:DF03` |
| WRAM $7E:0000 | $1EAA | 1 | Nonzero suppresses the previous-coordinate copy in the camera receiver. | `04:DCD7`, `00:DEE4`, `00:E011` |
| WRAM $7E:0000 | $1EB4 | 2 | Exact Y to reach after the 256-pixel displacement. Word arithmetic subtracts sixteen each subsequent visit. | `00:DFE6`, `00:DFFB` |
| WRAM $7E:0000 | $1F2A | 1 | Nonzero selects the restricted type 2 scan. Independent of $1F2B. | `00:CF3C`, `00:CF3F` |
| WRAM $7E:0000 | $1F2B | 1 | Nonzero skips the camera trio before the separate event pass. | `00:CF21`, `00:CF24` |
| WRAM $7E:0000 | $1F3A | 2 | Low byte is busy. The request sets only that byte to six. Completion clears a word including $1F3B. The role of the neighbor is unresolved. | `00:E032`, `04:DD15`, `04:DD2D`, `00:E005` |
| ROM data bank $06 | $F170 | 4 | Two little-endian unsigned X thresholds 2128 and 2704. The scan reads at most two words, advancing X by two each time. | `04:DD44`, `04:DD49`, `04:DD4E` |
| ROM source bank $29 | $DBC2 | 7 | Stage $02 row 32 at column $3C. Type 2, Y=640, ID $0C, parameter zero, X=1920. | `00:DD4A`, `00:DD66`, `00:DD72`, `00:DD78`, `00:DD7E` |
| ROM source bank $29 | $DBC9 | 7 | Stage $02 row 33 in the same column. Type 2, Y=896, ID $0C, parameter zero, X=1920. | `00:DD4A`, `00:DD66`, `00:DD72`, `00:DD78`, `00:DD7E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:D3D5` | `CD DA` | `29` | `29:DACD` | `00:DBA1` | Stage two word in the $29:D3D1 source table. The next stream starts at $29:DE05. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Long call to the allocator dispatcher. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Offset four selects the type 2 pool. |
| `00:CF2D` | `DC DE` | `00` | `00:DEDC` | `00:CF2C` | Run the camera receiver before the marker. |
| `00:CF42` | `7F D0` | `00` | `00:D07F` | `00:CF41` | Sign-bit-only small-slot pass. |
| `00:CF47` | `5E D0` | `00` | `00:D05E` | `00:CF46` | Ordinary small-slot pass. |
| `00:F850` | `B6 F8` | `00` | `00:F8B6` | `00:D06E` | ID $0C uses this program-bank word. The inventory labels the same physical entry $80:F850 and the veneer $80:F8B6. |
| `80:F8B7` | `71 DC 04` | encoded | `04:DC71` | `80:F8B6` | Long address in the only matching JSL and RTS veneer. |
| `04:DC76` | `4A DE 08` | encoded | `08:DE4A` | `04:DC75` | Count other live markers sharing this ID. |
| `04:DC7D` | `4B DB 00` | encoded | `00:DB4B` | `04:DC7C` | Retire the duplicate and release the row. |
| `04:DC9D` | `5C DB 00` | encoded | `00:DB5C` | `04:DC9C` | Upper east exit retains the row mark. |
| `04:DCA9` | `4B DB 00` | encoded | `00:DB4B` | `04:DCA8` | West exit releases the row. |
| `04:DCB3` | `40 DD` | `04` | `04:DD40` | `04:DCB2` | Classify the current player position. |
| `04:DCBB` | `C3 DC` | `04` | `04:DCC3` | `04:DCB7` | Action zero, left outer band. |
| `04:DCBD` | `EC DC` | `04` | `04:DCEC` | `04:DCB7` | Action two, middle sequence. |
| `04:DCBF` | `C3 DC` | `04` | `04:DCC3` | `04:DCB7` | Action four, right outer band and initial default. |
| `04:DCC1` | `14 DD` | `04` | `04:DD14` | `04:DCB7` | Action six, inactive RTS embedded at the end of the first request. |
| `04:DCF1` | `F7 DC` | `04` | `04:DCF7` | `04:DCEE` | Middle phase zero sets the first page. |
| `04:DCF3` | `15 DD` | `04` | `04:DD15` | `04:DCEE` | Middle phase two waits for the first completion. |
| `04:DCF5` | `2D DD` | `04` | `04:DD2D` | `04:DCEE` | Middle phase four waits for the second completion. |
| `04:DD11` | `19 E0 00` | encoded | `00:E019` | `04:DD10` | Request the initial rise. |
| `04:DD29` | `19 E0 00` | encoded | `00:E019` | `04:DD28` | Request the second rise. |
| `04:DD3C` | `09 E0 00` | encoded | `00:E009` | `04:DD3B` | Hold the final page. |
| `00:E01A` | `1D E0` | `00` | `00:E01D` | `00:E019` | Local mode-six setup. |
| `00:DF0B` | `24 DF` | `00` | `00:DF24` | `00:DEF2` | Background mode two computes half tracking. |
| `00:DF0F` | `DB DF` | `00` | `00:DFDB` | `00:DEF2` | Mode six uses a separate two-entry rise table. |
| `00:DF15` | `23 DF` | `00` | `00:DF23` | `00:DEF2` | Mode twelve returns without motion. |
| `00:DFE0` | `E4 DF` | `00` | `00:DFE4` | `00:DFDD` | Step zero remembers Y and displaces it by 256. |
| `00:DFE2` | `F3 DF` | `00` | `00:DFF3` | `00:DFDD` | Step two moves upward sixteen pixels. |
| `00:DF25` | `85 E0` | `00` | `00:E085` | `00:DF24` | Compute vertical target first. |
| `00:DF28` | `7B E0` | `00` | `00:E07B` | `00:DF27` | Compute horizontal target second. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB8B

Resolve the Wire Sponge event stream and the WRAM row base.

```asm
; Source    M   X   Instruction       Interpretation
00:DB8B   8   8   PHB
00:DB8C   8   8   PHD
00:DB8D   8   8   PHP
00:DB8E   8   8   REP #$20          ; Start with a word accumulator for TCD.
00:DB90  16   8   LDA #$0000
00:DB93  16   8   TCD               ; Use direct page zero for loader scratch.
00:DB94  16   8   SEP #$30
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Use data bank $29 for the stage table and stream.
00:DB9A   8   8   LDA $1FAD
00:DB9D   8   8   ASL A             ; Double the byte at $1FAD. Stage two therefore uses offset four.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Fetch a two-byte source offset. Stage two begins at $29:DACD.
00:DBA4  16   8   STA $10           ; Store the compressed stream cursor.
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; Reserve WRAM $F800 onward for the column directory.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18           ; WRAM rows begin at $FA02 immediately after 257 words.
```

### 00:CF21

Order the receiver before the event pass when camera work is enabled.

```asm
; Source    M   X   Instruction       Interpretation
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F      ; Nonzero $1F2B skips the camera trio. The later type 2 scan still has its own independent gate.
00:CF26   8   8   JSR $DDDC         ; Advance the primary camera.
00:CF29   8   8   JSR $D228         ; Apply the pending background anchor if present.
00:CF2C   8   8   JSR $DEDC         ; Advance the receiver before the marker can request either page.
00:CF2F   8   8   LDX $1F29
00:CF32   8   8   BEQ $00:CF39      ; Select an intervening object pass using $1F29.
```

### 00:CF34

Restricted intervening pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF34   8   8   JSR $D02D         ; Run the alternate pass.
00:CF37   8   8   BRA $00:CF3C      ; Join the independent type 2 selection.
```

### 00:CF39

Choose the event scan independently of the receiver.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; Run the ordinary intervening pass when $1F29 is clear.
00:CF3C   8   8   LDX $1F2A
00:CF3F   8   8   BEQ $00:CF46      ; A zero $1F2A selects all live type 2 slots.
00:CF41   8   8   JSR $D07F         ; Otherwise the sign-bit-only scan can omit both active markers.
00:CF44   8   8   BRA $00:CF49      ; Skip the ordinary pass.
```

### 00:CF46

Dispatch the ordinary small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF46   8   8   JSR $D05E         ; Visit nonzero +$00 bytes in ascending slot order.
```

### 00:D05E

Call the type 2 veneer for each active record.

```asm
; Source    M   X   Instruction       Interpretation
00:D05E   8   8   REP #$20
00:D060  16   8   LDA #$1D18        ; Start at the first of sixteen $10-byte records.
00:D063  16   8   TCD               ; D points to the current event record.
00:D064  16   8   SEP #$30          ; Restore byte widths before every dispatch, including after a wide-index retirement.
00:D066   8   8   LDA $00
00:D068   8   8   BEQ $00:D071      ; Skip records whose first byte is zero.
00:D06A   8   8   LDA $0A
00:D06C   8   8   ASL A             ; Double the event ID for the bank $00 word table. ID $0C supplies offset $18.
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; JSR ($F838,X) reads $F8B6 at $00:F850. The inventory names its $80 mirror.
00:D071   8   8   REP #$21          ; Clear carry and widen A after the handler. Index width is irrelevant until the next SEP.
00:D073  16   8   TDC
00:D074  16   8   ADC #$0010        ; Advance the direct page by sixteen bytes.
00:D077  16   8   CMP #$1E18
00:D07A  16   8   BCC $00:D063      ; Repeat below $1E18.
00:D07C  16   8   SEP #$30
00:D07E   8   8   RTS
```

### 00:D07F

Restricted scan requires bit 7 of the slot byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D07F   8   8   REP #$20
00:D081  16   8   LDA #$1D18        ; Use the same pool as the ordinary scan.
00:D084  16   8   TCD
00:D085  16   8   SEP #$30
00:D087   8   8   LDA $00
00:D089   8   8   BPL $00:D092      ; A new activation writes one and this marker never sets bit 7 itself.
00:D08B   8   8   LDA $0A
00:D08D   8   8   ASL A
00:D08E   8   8   TAX
00:D08F   8   8   JSR ($F838,X)     ; Negative active bytes use the same table and veneers.
00:D092   8   8   REP #$21
00:D094  16   8   TDC
00:D095  16   8   ADC #$0010        ; Advance one record.
00:D098  16   8   CMP #$1E18
00:D09B  16   8   BCC $00:D084      ; Use the same exclusive end.
00:D09D  16   8   SEP #$30
00:D09F   8   8   RTS
```

### 00:DD34

Use the zero-status, in-range camera row to select a pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)
00:DD36  16  16   AND #$00FF        ; Check only the status byte of the five-byte WRAM row.
00:DD39  16  16   BNE $00:DD98      ; Skip an already claimed row.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Y has advanced from the row Y offset one to source-pointer offset three.
00:DD3F  16  16   STA $18           ; Keep the two-byte packed source address in direct-page scratch.
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Set DB=$29 for the stage source records.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Mask the source type to its low nibble.
00:DD4F  16  16   ASL A             ; Type two selects byte offset four in the allocation table.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; The allocator returns A8, X16 and Z set on success.
```

### 00:DA70

Select the sixteen-record pool for type 2.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; Use the third word at $00:DA79 when X is four.
```

### 00:DACB

Find a free local record.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30
00:DACD  16  16   LDX #$1D18        ; Start at $1D18.
00:DAD0  16  16   LDA $0000,X
00:DAD3  16  16   BEQ $00:DAFF      ; Only a zero first word qualifies as free.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance one $10-byte slot.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18
00:DADE  16  16   BCC $00:DAD0      ; Continue below $1E18, testing up to sixteen slots.
00:DAE0  16  16   SEP #$20
00:DAE2   8  16   LDA #$01          ; A full pool returns one and clears Z.
00:DAE4   8  16   RTL
```

### 00:DAFF

Return a free record in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set A8 and Z together without narrowing either index.
00:DB01   8  16   RTL
```

### 00:DD55

Claim and unpack the seven-byte placements into the selected record.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; If the pool was full the camera row remains unclaimed.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Mark the linked bank $7E row with one only after successful allocation.
00:DD62   8  16   PLB               ; Restore the source bank $29. Low absolute slot writes still map to WRAM.
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy the low Y byte from source +$01.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Complete Y. The two stage $02 markers have Y=640 and Y=896.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy ID $0C from packed source +$03.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy the parameter, zero in both records. The marker does not branch on it.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy X low. Both placements are at X=1920.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Discard the high three source flag bits when forming X.
00:DD88   8  16   STA $0006,X       ; This X word is later reused as previous band and timer by $04:DC71.
00:DD8B   8  16   INC $0000,X       ; Set the newly allocated record active with byte one.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Store the full WRAM row pointer at slot +$0C.
```

### 80:F8B6

Type 2 directory entry $0C reaches the stage handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F8B6   8   8   JSL $04DC71       ; The directory uses the $80 LoROM mirror. The equivalent bank $00 dispatcher calls the same bytes at $00:F8B6. JSL supplies program bank $04.
80:F8BA   8   8   RTS               ; Return to the slot scan. This RTS is width-independent. An exit through $00:DB4B can leave wide indexes.
```

### 04:DC71

Check for another live instance only on first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:DC71   8   8   LDX $01           ; The slot scan supplies D equal to this record base and both registers in byte mode.
04:DC73   8   8   BNE $04:DC8A      ; An initialized record skips duplicate detection and initial state writes.
04:DC75   8   8   JSL $08DE4A       ; Count other nonempty records with this event ID. $08:DE4A restores byte widths.
04:DC79   8   8   TYA               ; Use the low byte of Y, a byte offset equal to two per other match.
04:DC7A   8   8   BEQ $04:DC80      ; Continue only when this is the sole matching live record.
04:DC7C   8   8   JML $00DB4B       ; Clear the linked source status and retire the duplicate.
```

### 04:DC80

Initialize the marker and test the upper east exit with unsigned coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:DC80   8   8   INC $01           ; Advance the once-only flag to one.
04:DC82   8   8   LDA #$04
04:DC84   8   8   STA $02           ; Seed action $04, the outer path, before evaluating any band.
04:DC86   8   8   LDA #$06
04:DC88   8   8   STA $04           ; Seed the sampled band with sentinel $06 so the first sample differs.
04:DC8A   8   8   REP #$20          ; Read integer player coordinates as unsigned words. X and Y indexes remain eight bits.
04:DC8C  16   8   LDA $09E0
04:DC8F  16   8   CMP #$0400
04:DC92  16   8   BCS $04:DCA0      ; At player Y >= 1024 bypass the east exit even beyond its X threshold.
04:DC94  16   8   LDA $09DD
04:DC97  16   8   CMP #$0BC0
04:DC9A  16   8   BCC $04:DCA0      ; Below 3008 pixels continue to the west test.
04:DC9C  16   8   JML $00DB5C       ; For Y < 1024 and X >= 3008 clear only the marker record, retaining its source event status.
```

### 04:DCA0

Test the west limit at every height.

```asm
; Source    M   X   Instruction       Interpretation
04:DCA0  16   8   LDA $09DD
04:DCA3  16   8   CMP #$06C0
04:DCA6  16   8   BCS $04:DCAC      ; Player X >= 1728 remains eligible, including equality.
04:DCA8  16   8   JML $00DB4B       ; At X < 1728 clear the linked status byte before retiring the local record.
```

### 04:DCAC

Sample player position, then dispatch the resulting action on the same visit.

```asm
; Source    M   X   Instruction       Interpretation
04:DCAC  16   8   SEP #$20          ; Restore byte accumulator mode before the band and action accesses.
04:DCAE   8   8   LDA $04
04:DCB0   8   8   STA $05           ; Save the last sampled band, including rejected crossings.
04:DCB2   8   8   JSR $DD40         ; Update the band and conditionally replace the active action.
04:DCB5   8   8   LDX $02           ; Use the action byte as the table offset. It can differ from the just-sampled band.
04:DCB7   8   8   JSR ($DCBB,X)     ; Read one of four bank $04 words at offsets 0, 2, 4 and 6.
04:DCBA   8   8   RTL               ; Return to the type 2 veneer.
```

### 04:DD40

Resolve two inclusive X thresholds and remember rejected crossings.

```asm
; Source    M   X   Instruction       Interpretation
04:DD40   8   8   REP #$20          ; Only A is widened. Index X starts at zero and Y limits the scan to two words.
04:DD42  16   8   LDX #$00
04:DD44  16   8   LDY #$02
04:DD46  16   8   LDA $09DD
04:DD49  16   8   CMP $F170,X       ; With DB=$06, compare X position to $0850 and $0A90, little-endian words at $06:F170 and $06:F172.
04:DD4C  16   8   BCC $04:DD53      ; A strictly smaller position stops before this threshold. Equality advances to the next band.
04:DD4E  16   8   INX               ; Advance by two bytes per crossed threshold.
04:DD4F  16   8   INX
04:DD50  16   8   DEY
04:DD51  16   8   BNE $04:DD49      ; A second success leaves byte offset four without a third read.
04:DD53  16   8   SEP #$20
04:DD55   8   8   STX $04           ; Store $00 below 2128, $02 for 2128..2703, and $04 from 2704 up.
04:DD57   8   8   CPX $05
04:DD59   8   8   BEQ $04:DD6F      ; If the band is unchanged, continue the current action. Changing only Y does not reconsider a rejected crossing.
04:DD5B   8   8   CPX #$00
04:DD5D   8   8   BEQ $04:DD6B      ; Entering band zero always commits.
04:DD5F   8   8   REP #$20
04:DD61  16   8   LDA $09E0
04:DD64  16   8   CMP #$0400        ; For the other two bands compare player Y as a word.
04:DD67  16   8   SEP #$20
04:DD69   8   8   BCS $04:DD6F      ; SEP #$20 preserves carry. Y >= 1024 keeps the old action, even though the newly sampled band was stored.
04:DD6B   8   8   STX $02           ; Select this band as the action.
04:DD6D   8   8   STZ $03           ; Reset its local phase on every accepted band change.
04:DD6F   8   8   RTS
```

### 04:DCC3

Outer actions $00 and $04 initialize the same hide interval.

```asm
; Source    M   X   Instruction       Interpretation
04:DCC3   8   8   LDX $03
04:DCC5   8   8   BNE $04:DCDE      ; If the local phase is already nonzero, decrement the pending timer instead.
04:DCC7   8   8   INC $03           ; Set phase one, which is a flag on this path.
04:DCC9   8   8   LDA #$14
04:DCCB   8   8   STA $06           ; Initialize a twenty-visit countdown. The entry visit does not decrement it.
04:DCCD   8   8   LDA #$02
04:DCCF   8   8   TRB $00C1         ; Clear only bit 1 of the main-screen enable shadow to hide BG2.
04:DCD2   8   8   LDA #$02
04:DCD4   8   8   STA $1E99         ; Select background tracking mode $02.
04:DCD7   8   8   STZ $1EAA         ; Allow the background pass to save the previous camera coordinates again.
04:DCDA   8   8   INC $1E98         ; Increment the background update flag as a byte. No store clears the separate rise-busy byte here.
04:DCDD   8   8   RTS
```

### 04:DCDE

Restore the BG2 bit at countdown zero.

```asm
; Source    M   X   Instruction       Interpretation
04:DCDE   8   8   DEC $06           ; Predecrement the countdown. With setup at visit zero, zero occurs at visit twenty.
04:DCE0   8   8   BNE $04:DCEB      ; Keep the current action while the result is nonzero.
04:DCE2   8   8   LDA #$02
04:DCE4   8   8   TSB $00C1         ; Restore bit 1 without replacing the rest of the main-screen mask.
04:DCE7   8   8   LDA #$06
04:DCE9   8   8   STA $02           ; Select action $06, an idle return until a new accepted crossing.
04:DCEB   8   8   RTS
```

### 04:DCEC

Middle action dispatches its own three phases.

```asm
; Source    M   X   Instruction       Interpretation
04:DCEC   8   8   LDX $03           ; The same +$03 used as a flag by outer actions is an even offset here.
04:DCEE   8   8   JMP ($DCF1,X)     ; Read a word in program bank $04 at $DCF1 plus phase 0, 2 or 4. The selected RTS returns to $04:DCBA.
```

### 04:DCF7

Start the first hidden page at (0,1280).

```asm
; Source    M   X   Instruction       Interpretation
04:DCF7   8   8   LDA #$02
04:DCF9   8   8   STA $03           ; Advance to the first busy wait.
04:DCFB   8   8   REP #$20          ; Widen A for the integer coordinate stores.
04:DCFD  16   8   LDA #$0000
04:DD00  16   8   STA $1E9D         ; Replace background X with zero.
04:DD03  16   8   LDA #$0500
04:DD06  16   8   STA $1EA0         ; Set background Y to 1280 pixels.
04:DD09  16   8   SEP #$20
04:DD0B   8   8   LDA #$02
04:DD0D   8   8   TRB $00C1         ; Clear the BG2 main-screen bit before the request.
04:DD10   8   8   JSL $00E019       ; Select camera mode $06 and set its busy latch. The camera receiver advances on its next pass.
04:DD14   8   8   RTS               ; This RTS also serves as the action $06 entry.
```

### 04:DD15

Wait until the first page completes, then request (256,1280).

```asm
; Source    M   X   Instruction       Interpretation
04:DD15   8   8   LDA $1F3A
04:DD18   8   8   BNE $04:DD2C      ; The nonzero busy byte returns without changing the phase.
04:DD1A   8   8   LDA #$04
04:DD1C   8   8   STA $03           ; Select the final wait.
04:DD1E   8   8   LDA #$00
04:DD20   8   8   STA $1E9D         ; Write the new horizontal low byte.
04:DD23   8   8   LDA #$01
04:DD25   8   8   STA $1E9E         ; Write high byte one. Y retains the position reached on the previous completion.
04:DD28   8   8   JSL $00E019       ; Start the second rise without showing BG2 between requests.
04:DD2C   8   8   RTS
```

### 04:DD2D

Show BG2 and freeze its final coordinates after the second completion.

```asm
; Source    M   X   Instruction       Interpretation
04:DD2D   8   8   LDA $1F3A
04:DD30   8   8   BNE $04:DD3F      ; Do nothing while the second request is busy.
04:DD32   8   8   LDA #$06
04:DD34   8   8   STA $02           ; Select completed action $06.
04:DD36   8   8   LDA #$02
04:DD38   8   8   TSB $00C1         ; Set bit 1 in the main-screen mask.
04:DD3B   8   8   JSL $00E009       ; Request mode $0C and stop the background refresh helper.
04:DD3F   8   8   RTS
```

### 08:DE4A

Scan sixteen small records and return two per matching record other than self.

```asm
; Source    M   X   Instruction       Interpretation
08:DE4A   8   8   REP #$30          ; Use A16 and word indexes throughout the walk, except for the ID comparison.
08:DE4C  16  16   LDY #$0000        ; Y is a byte offset in a low-WRAM list, initially zero.
08:DE4F  16  16   LDX #$1D18        ; First slot is $1D18.
08:DE52  16  16   LDA $0000,X
08:DE55  16  16   BEQ $08:DE71      ; A zero word at +$00 skips the ID comparison. A nonzero header can include a slot awaiting initialization.
08:DE57  16  16   SEP #$20
08:DE59   8  16   LDA $000A,X
08:DE5C   8  16   CMP $0A           ; Compare the single ID byte at +$0A with the current marker. Parameter and placement coordinates are ignored.
08:DE5E   8  16   REP #$20
08:DE60  16  16   BNE $08:DE71      ; REP #$20 leaves the comparison flags intact.
08:DE62  16  16   TXA
08:DE63  16  16   STA $0000,Y       ; Write the matching address to the scratch list before testing for self.
08:DE66  16  16   TDC
08:DE67  16  16   STA $002C         ; Keep the current direct-page address in temporary storage at $002C.
08:DE6A  16  16   CPX $002C
08:DE6D  16  16   BEQ $08:DE71      ; A self match leaves Y unchanged. Only the first Y bytes form the resulting list.
08:DE6F  16  16   INY               ; Each distinct matching slot contributes a two-byte address.
08:DE70  16  16   INY
08:DE71  16  16   TXA
08:DE72  16  16   CLC
08:DE73  16  16   ADC #$0010        ; Advance by $10 bytes.
08:DE76  16  16   TAX
08:DE77  16  16   CMP #$1E18
08:DE7A  16  16   BCC $08:DE52      ; Stop at $1E18 exclusive.
08:DE7C  16  16   SEP #$30          ; Return A8 and byte indexes. Y cannot exceed thirty for a live caller in the pool.
08:DE7E   8   8   RTL
```

### 00:DB4B

Release the source link for a duplicate or westward exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; The duplicate arrives with A8 and the west exit with A16. Force byte stores on either path.
00:DB4D   8   8   REP #$10          ; Read the little-endian link in X16.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; A null link goes directly to the common local cleanup.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Use bank $7E temporarily.
00:DB58   8  16   STZ $0000,X       ; Clear one byte at the linked address so the source can be considered again.
00:DB5B   8  16   PLB               ; Restore the data bank before falling through to disposal.
```

### 00:DB5C

Clear the slot without necessarily releasing its source.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C  16   8   REP #$20          ; The upper east exit enters in A16/X8. The linked cleanup can fall through in A8/X16. REP widens only A.
00:DB5E  16   8   STZ $00           ; Clear bytes +$00 and +$01.
00:DB60  16   8   STZ $02           ; Clear action and phase at +$02 and +$03.
00:DB62  16   8   STZ $0E           ; Also clear +$0E and +$0F. Other bytes, including the source link, are not wiped here.
00:DB64  16   8   SEP #$20          ; Restore A8 before returning to the veneer. Neither exit explicitly shows BG2.
00:DB66   8   8   RTL
```

### 00:E019

Long entry for either page request.

```asm
; Source    M   X   Instruction       Interpretation
00:E019   8   8   JSR $E01D         ; The local helper installs mode $06. It restores the caller status before RTS.
00:E01C   8   8   RTL
```

### 00:E01D

Install the rise mode without losing the prior mode on a restart.

```asm
; Source    M   X   Instruction       Interpretation
00:E01D   8   8   PHP
00:E01E   8   8   SEP #$30          ; Select byte widths for the mode and request flags.
00:E020   8   8   LDA $1E99
00:E023   8   8   CMP #$06
00:E025   8   8   BEQ $00:E02A      ; If already in mode six, preserve the saved return mode.
00:E027   8   8   STA $1E9B         ; Otherwise save the outgoing mode.
00:E02A   8   8   LDA #$06
00:E02C   8   8   STA $1E99         ; Set the camera receiver to mode $06.
00:E02F   8   8   STZ $1E9A         ; Set the rise substate to zero.
00:E032   8   8   STA $1F3A         ; Set the single busy byte to six, leaving its neighbor untouched on request.
00:E035   8   8   PLP               ; Restore the incoming widths.
```

### 00:E036

Return to the long entry.

```asm
; Source    M   X   Instruction       Interpretation
00:E036   8   8   RTS               ; Status restored to byte widths for the $0C caller.
```

### 00:E009

Hold the scroll after the second page.

```asm
; Source    M   X   Instruction       Interpretation
00:E009   8   8   PHP
00:E00A   8   8   SEP #$20
00:E00C   8   8   LDA #$0C
00:E00E   8   8   STA $1E99         ; Use background mode $0C, whose table target is RTS.
00:E011   8   8   STA $1EAA         ; Also inhibit the previous-coordinate copy with $0C at $1EAA.
00:E014   8   8   STZ $1E98         ; Disable the additional background work guarded by $1E98.
00:E017   8   8   PLP               ; Restore caller status.
```

### 00:E018

Return to the marker after freezing the receiver.

```asm
; Source    M   X   Instruction       Interpretation
00:E018   8   8   RTL               ; The marker resumes at $04:DD3F.
```

### 00:DEDC

Run the background receiver and publish its scroll words.

```asm
; Source    M   X   Instruction       Interpretation
00:DEDC   8   8   PHP               ; Save status and D. This caller uses byte indexes.
00:DEDD   8   8   PHD
00:DEDE   8   8   REP #$20
00:DEE0  16   8   LDA #$1E98
00:DEE3  16   8   TCD               ; Use D=$1E98, distinct from the marker direct page.
00:DEE4  16   8   LDX $12
00:DEE6  16   8   BNE $00:DEF0      ; If $1EAA is nonzero skip the previous-coordinate copy.
00:DEE8  16   8   LDA $05
00:DEEA  16   8   STA $22           ; Copy background integer X to the previous-X word.
00:DEEC  16   8   LDA $08
00:DEEE  16   8   STA $24           ; Copy background integer Y to the previous-Y word.
00:DEF0  16   8   LDX $01
00:DEF2  16   8   JSR ($DF09,X)     ; Dispatch an even byte offset through the mode table in bank $00.
00:DEF5  16   8   LDX $00
00:DEF7  16   8   BEQ $00:DEFC      ; Skip the additional background service if +$00 is zero.
00:DEF9  16   8   JSR $B3B7         ; Call the background refresh service with A16. Its PHP and PLP preserve the widths.
00:DEFC  16   8   LDA $05
00:DEFE  16   8   STA $00B9         ; Publish horizontal scroll to the word at $00B9.
00:DF01  16   8   LDA $08
00:DF03  16   8   STA $00BB         ; Publish vertical scroll to the word at $00BB.
00:DF06  16   8   PLD               ; Restore the caller direct page.
```

### 00:DF07

Restore the receiver caller status.

```asm
; Source    M   X   Instruction       Interpretation
00:DF07  16   8   PLP               ; PLP returns to byte A and byte indexes on the standard call path.
```

### 00:DF08

Finish the receiver pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DF08   8   8   RTS               ; Return before the later small-slot scan.
```

### 00:DF23

Mode $0C leaves the coordinates in place.

```asm
; Source    M   X   Instruction       Interpretation
00:DF23  16   8   RTS               ; Immediate return to the shared publication path.
```

### 00:DFDB

Mode six dispatches the camera-side step.

```asm
; Source    M   X   Instruction       Interpretation
00:DFDB  16   8   LDX $02           ; Read the byte at $1E9A. The current direct page is the receiver.
00:DFDD  16   8   JMP ($DFE0,X)     ; The bank $00 table has two words at offsets 0 and 2.
```

### 00:DFE4

Move down one page on the first receiver visit after a request.

```asm
; Source    M   X   Instruction       Interpretation
00:DFE4  16   8   LDA $08
00:DFE6  16   8   STA $1C           ; Remember the target Y word at $1EB4.
00:DFE8  16   8   CLC
00:DFE9  16   8   ADC #$0100        ; Add 256 pixels to that Y position.
00:DFEC  16   8   STA $08           ; Publish the displaced Y in the receiver record.
00:DFEE  16   8   LDX #$02
00:DFF0  16   8   STX $02           ; Switch to substate two for subsequent visits.
00:DFF2  16   8   RTS
```

### 00:DFF3

Rise in sixteen-pixel steps until the saved coordinate is reached.

```asm
; Source    M   X   Instruction       Interpretation
00:DFF3  16   8   LDA $08
00:DFF5  16   8   SEC
00:DFF6  16   8   SBC #$0010        ; Subtract sixteen pixels as a 16-bit word.
00:DFF9  16   8   STA $08           ; Install the new Y before testing it.
00:DFFB  16   8   CMP $1C
00:DFFD  16   8   BNE $00:E008      ; Return until exact equality. An uninterrupted 256-pixel displacement needs sixteen such visits.
00:DFFF  16   8   LDX $03
00:E001  16   8   STX $01           ; Restore the saved mode via the 8-bit X register.
00:E003  16   8   STZ $02           ; A remains wide. This clears both the substate and the saved mode at $1E9A..1E9B.
00:E005  16   8   STZ $1F3A         ; The word store clears both $1F3A and $1F3B. The marker tests only the former.
00:E008  16   8   RTS
```

### 00:DF24

Mode two computes half-camera targets and corrects the horizontal distance.

```asm
; Source    M   X   Instruction       Interpretation
00:DF24  16   8   JSR $E085         ; Compute Y from the camera and the retained vertical offset.
00:DF27  16   8   JSR $E07B         ; Compute X in the same way.
00:DF2A  16   8   SEC
00:DF2B  16   8   LDA $05
00:DF2D  16   8   SBC $22
00:DF2F  16   8   BMI $00:DF4F      ; Use the sign bit of the 16-bit difference from previous X.
00:DF31  16   8   CMP #$0010
00:DF34  16   8   BMI $00:DF6F      ; Keep the target if the nonnegative difference is less than sixteen.
00:DF36  16   8   CMP #$0108
00:DF39  16   8   BMI $00:DF45      ; For 16..263 use the positive step branch.
00:DF3B  16   8   SEC
00:DF3C  16   8   LDA $05
00:DF3E  16   8   SBC #$0100
00:DF41  16   8   STA $05           ; At 264 or more use target minus 256 instead of a step.
00:DF43  16   8   BRA $00:DF6F      ; Continue with Y.
```

### 00:DF45

Advance right by one ordinary step.

```asm
; Source    M   X   Instruction       Interpretation
00:DF45  16   8   CLC
00:DF46  16   8   LDA $22
00:DF48  16   8   ADC #$0010
00:DF4B  16   8   STA $05           ; Install previous X plus sixteen.
00:DF4D  16   8   BRA $00:DF6F      ; Join vertical correction.
```

### 00:DF4F

Correct a negative horizontal difference.

```asm
; Source    M   X   Instruction       Interpretation
00:DF4F  16   8   EOR #$FFFF
00:DF52  16   8   INC A             ; Complete two's complement negation to obtain the magnitude.
00:DF53  16   8   CMP #$0010
00:DF56  16   8   BMI $00:DF6F      ; Keep the target below sixteen.
00:DF58  16   8   CMP #$0108
00:DF5B  16   8   BMI $00:DF67      ; Use a step below 264.
00:DF5D  16   8   CLC
00:DF5E  16   8   LDA $05
00:DF60  16   8   ADC #$0100
00:DF63  16   8   STA $05           ; For the larger gap use target plus 256.
00:DF65  16   8   BRA $00:DF6F      ; Join vertical correction.
```

### 00:DF67

Advance left by one ordinary step.

```asm
; Source    M   X   Instruction       Interpretation
00:DF67  16   8   SEC
00:DF68  16   8   LDA $22
00:DF6A  16   8   SBC #$0010
00:DF6D  16   8   STA $05           ; Install previous X minus sixteen.
```

### 00:DF6F

Correct the vertical distance on the same receiver visit.

```asm
; Source    M   X   Instruction       Interpretation
00:DF6F  16   8   SEC
00:DF70  16   8   LDA $08
00:DF72  16   8   SBC $24
00:DF74  16   8   BMI $00:DF94      ; A negative difference takes the upward path.
00:DF76  16   8   CMP #$0010
00:DF79  16   8   BMI $00:DFB4      ; Keep the target below sixteen pixels.
00:DF7B  16   8   CMP #$0108
00:DF7E  16   8   BMI $00:DF8A      ; Step for distances from sixteen through 263.
00:DF80  16   8   SEC
00:DF81  16   8   LDA $08
00:DF83  16   8   SBC #$0100
00:DF86  16   8   STA $08           ; For the larger gap use target minus 256.
00:DF88  16   8   BRA $00:DFB4      ; Return through the shared RTS.
```

### 00:DF8A

Step downward from the previous coordinate.

```asm
; Source    M   X   Instruction       Interpretation
00:DF8A  16   8   CLC
00:DF8B  16   8   LDA $24
00:DF8D  16   8   ADC #$0010
00:DF90  16   8   STA $08           ; Install previous Y plus sixteen.
00:DF92  16   8   BRA $00:DFB4      ; Return through the shared RTS.
```

### 00:DF94

Compare magnitude on the upward path.

```asm
; Source    M   X   Instruction       Interpretation
00:DF94  16   8   EOR #$FFFF
00:DF97  16   8   INC A             ; Complete the magnitude calculation.
00:DF98  16   8   CMP #$0010
00:DF9B  16   8   BMI $00:DFB4      ; Keep the target below sixteen.
00:DF9D  16   8   CMP #$0108
00:DFA0  16   8   BMI $00:DFAC      ; Use one step while below 264.
00:DFA2  16   8   CLC
00:DFA3  16   8   LDA $08
00:DFA5  16   8   ADC #$0100
00:DFA8  16   8   STA $08           ; For the larger gap install target plus 256.
00:DFAA  16   8   BRA $00:DFB4      ; Jump to the shared RTS.
```

### 00:DFAC

Step upward or return.

```asm
; Source    M   X   Instruction       Interpretation
00:DFAC  16   8   SEC
00:DFAD  16   8   LDA $24
00:DFAF  16   8   SBC #$0010
00:DFB2  16   8   STA $08           ; Install previous Y minus sixteen.
00:DFB4  16   8   RTS               ; Return to the common background publication path.
```

### 00:E07B

Compute the horizontal tracking target.

```asm
; Source    M   X   Instruction       Interpretation
00:E07B  16   8   LDA $1E5D
00:E07E  16   8   LSR A             ; Logical right shift halves the unsigned integer camera X.
00:E07F  16   8   CLC
00:E080  16   8   ADC $0A           ; Add the retained receiver X offset.
00:E082  16   8   STA $05           ; Install the raw target before distance correction.
00:E084  16   8   RTS
```

### 00:E085

Compute the vertical tracking target.

```asm
; Source    M   X   Instruction       Interpretation
00:E085  16   8   LDA $1E60
00:E088  16   8   LSR A             ; Logical right shift halves the unsigned integer camera Y.
00:E089  16   8   CLC
00:E08A  16   8   ADC $0C           ; Add the retained receiver Y offset.
00:E08C  16   8   STA $08           ; Install the raw target before distance correction.
00:E08E  16   8   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x2-event-review.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Logical/BackgroundTransition.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Tests/X2BackgroundTransitionTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `tools/levels/test_x2_scenery_transition.py`
- `docs/parity/native-code/x2/x2-proximity.md`
- `XSharp/Engine/Levels/CameraEventScanner.cs`

## Open questions

- Timing is in eligible dispatches. With the receiver and marker each running once per pass, the two requests occur at visits 0 and 17. Completion at 34 shows BG2. Outer visibility returns at 20. Neither retirement restores the mask, and the native rise busy flag survives an outer interruption. No emulator or rendered-frame comparison was performed.
- Static difference in the handling of offsets. Native outer startup at $04:DCC3 does not reset $1EA2 or $1EA4. Mode two adds those words to the halved camera coordinates at $00:E080 and $00:E08A. BackgroundTransition.OnThink passes a zero offset to BackgroundFollow.Change. A nonzero retained offset would differ. The packaged Wire Sponge transition uses zero force offsets at checkpoints 0 and 1, so a visible divergence there has not been established.
- The marker reads unsigned 16-bit coordinates, while BackgroundTransition.OnThink compares signed floored integers. The duplicate helper compares event ID across the physical pool. XSharp compares receiver name and layout among live or spawning markers. Both packaged placements share one receiver. The reviewed data does not establish a disagreement for ordinary stage coordinates.
- BackgroundFollow.RiseTo explicitly installs both coordinates on its second request. Native $04:DD20 and $04:DD25 only rewrite X. Both give Y=1280 on an uninterrupted completion. Other writers, interrupted transitions and independent camera or event gates require a trace to establish any gameplay difference.
- The package event hash agrees with the local source inventory. Existing X2BackgroundTransitionTests cover admission, countdown, duplicate retirement and interruptions. No tests were run in this static review. The auxiliary tile update at $00:B3B7 and precise display latency remain outside this analysis.
