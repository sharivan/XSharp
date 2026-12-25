# X3 — Camera lock rectangles, edge commands and release order

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 event $00 resolves a bank-$03 rectangle once and then tests the player on every eligible visit, including the first. A match writes the camera transition step and an ordered subset of requested limits. The separate retirement test follows the writes. Across 15 event streams 405 placements reference 373 distinct rectangle addresses. In 205 placements the event marker is outside its own half-open rectangle. Ten of 26 same-stage overlap pairs write a conflicting value to at least one shared edge. Slot order resolves such writes. Bank $80 addresses below use the same LoROM bytes as bank $00, matching the event directory's address convention. An offline check matched all 405 marker positions, rectangle edges and optional limit values in source order against the packaged camera-lock entities. This counts the shared 11.xlevel package once for stage $0B and again for the identical lock sequence at stage $0E.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F2A | 1 | Zero selects the regular type 2 pass. A nonzero byte selects the bit-7 filter. This flag can suppress normal locks without retiring them. | `80:DA23`, `80:DA26`, `80:DA28`, `80:DA2D` |
| Low WRAM | $1FAE | 1 | Stage index read on the first visit only. Its low byte is doubled to select a bank-$03 word. State two keeps the cached pointer. | `03:DD98`, `03:DD9B`, `03:DD9E`, `03:DDA0` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$00 | 1 | Status. Allocation requires status and the adjacent state to be zero. A new admission increments this byte to one. The lock handler never sets bit 7. | `02:D892`, `80:DF75`, `80:DB65`, `80:DB86`, `80:DB88`, `02:D92A` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$01 | 1 | Even byte displacement into $03:DD85. Zero resolves the pointer. Two reuses it. Both paths perform the same player test. | `03:DD7B`, `03:DD7D`, `03:DD8B` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$04 | 2 | Cached 16-bit rectangle address in DB=$03. It overlaps the old marker X low byte at +$05. The command cursor advances in X only. | `80:DF6B`, `03:DDAB`, `03:DDAF`, `03:DDED`, `03:DE04` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$06 | 2 | Retirement high threshold. The X test overwrites the original high byte of marker X. The Y test then overwrites the same word with camera Y plus 320. | `80:DF72`, `03:DE02`, `03:DE14`, `03:DE25`, `03:DE35` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$08 | 2 | Marker Y on admission. The retirement test reuses the word for camera X minus 64 and, if still resident, camera Y minus 64. | `80:DF53`, `80:DF59`, `03:DDFC`, `03:DE09`, `03:DE1F`, `03:DE2A` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$0A | 1 | Event ID. For this review the zero byte indexes the first word at $80:F6CF. Both dispatcher variants double this byte. | `80:DF5F`, `80:DB69`, `80:DB6D`, `80:DB8A`, `80:DB8E` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$0B | 1 | Unsigned rectangle selector for the current stage. The three high bits removed from X play no part in this value. | `80:DF65`, `03:DD8F`, `03:DD91`, `03:DD94` |
| Type 2 slot at D, $1D18 + $10 times slot index | +$0C | 2 | Address of a five-byte compact event row in bank $7E. Release clears its marker when the link is nonzero. The slot reset clears selected words without erasing the cached rectangle itself. | `80:DF7C`, `02:D91B`, `02:D91D`, `02:D924`, `02:D92A` |
| Bank $03 | $DE43 | 30 | Fifteen stage pointer words, $00 to $0E. The last redirects to the same row as $0B. No instruction here checks the stage or selector against row lengths. | `03:DDA0`, `03:DDA4` |
| Bank $03 | $DE61 | 910 | The span up to the first rectangle at $E1EF contains 455 pointer words. Adjacent distinct row bases imply capacities of 32, 32, 32, 32, 31, 48, 31, 52, 32, 32, 37, 32, 16 and 16 words in stage order $00 through $0D. There are 396 distinct pointer targets. The 405 placements use 373 of these words and 373 distinct targets. | `03:DDA0`, `03:DDA4`, `03:DDA8` |
| Rectangle in bank $03 | +$00 | 2 | Right edge, exclusive in the unsigned player comparison. The signed-difference retirement check retains equality with scroll X minus 64. | `03:DDB4`, `03:DDB7`, `03:DE06`, `03:DE0B` |
| Rectangle in bank $03 | +$02 | 2 | Left edge, inclusive for the player. At or beyond scroll X plus 320 it releases an ordinary ordered rectangle. | `03:DDB9`, `03:DDBC`, `03:DE11`, `03:DE16` |
| Rectangle in bank $03 | +$04 | 2 | Bottom edge, exclusive for the player. It must be strictly below scroll Y minus 64 for the lower-window release. | `03:DDC1`, `03:DDC4`, `03:DE27`, `03:DE2C` |
| Rectangle in bank $03 | +$06 | 2 | Top edge, inclusive for the player. The retirement check uses plus 320 on Y as well as X. | `03:DDC6`, `03:DDC9`, `03:DE32`, `03:DE37` |
| Rectangle in bank $03 | +$08 and following | 1 | One-based command IDs ending in zero. Across the placements, 125 lists have one command, 218 have two, 27 have three and 35 have four. The handler has no local maximum count. The used IDs span $01 to $90 with 80 distinct values. | `03:DDD3`, `03:DDD6`, `03:DDDD`, `03:DDE2`, `03:DDED` |
| Four-byte command at $03:F2CC + 4 times (ID - 1) | +$00 | 2 | Destination offset in DB=$03, addressing a low-WRAM mirror. All 782 command references across placed records point to $1E6E, $1E70, $1E78 or $1E7E. No placed list writes any one edge twice. | `03:DDE2`, `03:DDE5`, `03:DDE9` |
| Four-byte command at $03:F2CC + 4 times (ID - 1) | +$02 | 2 | Requested camera-origin limit in pixels. These are directed edge requests. No width or height is added by the native writer. | `03:DDE6`, `03:DDE9` |
| Low WRAM | $09DD | 2 | Player integer X used for the rectangle match. The marker only supplies a streaming location. In 205 of 405 placements it falls outside this half-open rectangle. | `03:DDB1`, `03:DDB4`, `03:DDB9` |
| Low WRAM | $09E0 | 2 | Player integer Y used only after both X checks succeed. | `03:DDBE`, `03:DDC1`, `03:DDC6` |
| Low WRAM | $1E62 | 2 | Transition step overwritten with two on every match, before reading the first command. The effective camera bounds are updated elsewhere. | `03:DDCB`, `03:DDCE`, `03:DDD3` |
| Low WRAM | $1E6E | 2 | Requested left limit, 179 references among the placed command lists. An omitted edge preserves its prior value. | `03:DDE2`, `03:DDE9` |
| Low WRAM | $1E70 | 2 | Requested right limit, 185 references. The exporter adds 256 for the corresponding world-space MaximumX. | `03:DDE2`, `03:DDE9` |
| Low WRAM | $1E78 | 2 | Requested top limit, 207 references. | `03:DDE2`, `03:DDE9` |
| Low WRAM | $1E7E | 2 | Requested bottom limit, 211 references. The exporter adds 224 for MaximumY, independently of the 384-pixel retirement window. | `03:DDE2`, `03:DDE9` |
| Low WRAM | $1E5D | 2 | Integer horizontal scroll used after lock writes. The lifetime of this slot depends on its entire rectangle. | `03:DDF5`, `03:DDF9`, `03:DDFF` |
| Low WRAM | $1E60 | 2 | Integer vertical scroll used if horizontal residency succeeded. | `03:DE18`, `03:DE1C`, `03:DE22` |
| Bank $03 command table | $F2CC | 576 | The span addressed by IDs $01 through $90 contains 144 four-byte cells. The largest placed selector $90 uses $03:F508, with destination $1E70 and value $0D40. The code does not encode a maximum index. | `03:DDDD`, `03:DDDF`, `03:DDE2`, `03:DDE6` |
| Bank $03 rectangle storage | $E1EF | 4317 | The area up to $F2CC has 396 distinct targets of directory words. The 82 words absent from placed selectors comprise 72 words pointing at 13 empty records and ten pointing at nonempty rectangles. A separate unreferenced nine-byte pattern at $E826 has four $2000 edges and a zero terminator. The half-open comparison makes these equal-edge rectangles empty. | `03:DDA8`, `03:DDB4`, `03:DDB9`, `03:DDD3` |
| Stage $01, record $03:E23A | +$08 | 5 | Parameter $06, marker $3C:D1DD at (1664,480). The rectangle covers [1568,1696) by [432,704). Commands $02, $1B, $17 and $60 request bottom 512, top 256, right 2048 and left 1280, then zero terminates the list. | `03:DDA8`, `03:DDD3`, `03:DDE2`, `03:DDE6`, `03:DDE9` |
| Stage $01, record $03:E221 | +$08 | 4 | Parameter $04, marker $3C:D1E4 at (1664,640), exactly on the excluded right edge. Its rectangle covers [1568,1664) by [512,704). Commands $02, $1B and $73 request bottom 512, top 256 and right 1536. At (1600,576) both rectangles apply if both are dispatched. The later slot determines the right edge, while only $06 writes the left edge. | `03:DDB7`, `03:DDD3`, `03:DDE9`, `80:DB73`, `80:DB79` |
| Stage $01, record $03:E297 | +$08 | 3 | Parameter $0E, marker $3C:D28B at (2688,1408). Commands $1F and $4A request right 2304 and top 1280 without setting a left limit. The native loop does not reconcile these with the previous left limit. BaseEngine.SetCameraConstraints can expand the world box when the directed right request is too small. | `03:DDA8`, `03:DDD3`, `03:DDE9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6CF` | `15 F7` | `80` | `80:F715` | `80:DB6D` | First word of the type 2 directory. Both the regular and restricted passes use this veneer for ID $00. |
| `80:F716` | `76 DD 03` | encoded | `03:DD76` | `80:F715` | The long operand of the ID $00 veneer selects the bank-$03 handler. |
| `80:DA29` | `7E DB` | `80` | `80:DB7E` | `80:DA28` | Restricted, high-bit-only slot loop. |
| `80:DA2E` | `5D DB` | `80` | `80:DB5D` | `80:DA2D` | Ordinary ascending slot loop. |
| `80:DF3C` | `32 D8 02` | encoded | `02:D832` | `80:DF3B` | Common allocator selected by the doubled source type. |
| `02:D83B` | `8D D8` | `02` | `02:D88D` | `02:D834` | Word at type 2 displacement four. The pool runs from $1D18 to $1E08. |
| `03:DD85` | `89 DD` | `03` | `03:DD89` | `03:DD7D` | Offset zero resolves the pointer and falls directly into the match test. |
| `03:DD87` | `AD DD` | `03` | `03:DDAD` | `03:DD7D` | Offset two reuses the pointer from +$04. |
| `03:DD81` | `F3 DD` | `03` | `03:DDF3` | `03:DD80` | Retirement always follows the rectangle test. |
| `03:DE3F` | `17 D9 02` | encoded | `02:D917` | `03:DE3E` | Long release call rearming the compact source marker. |
| `03:DDA1` | `43 DE` | `03` | `03:DE43` | `03:DDA0` | Stage-directory base operand. DB=$03 and X is twice the stage. |
| `03:DDE3` | `CC F2` | `03` | `03:F2CC` | `03:DDE2` | Destination table base. Y is four times the decremented command ID. |
| `03:DDE7` | `CE F2` | `03` | `03:F2CE` | `03:DDE6` | Corresponding value word. The table uses the same Y displacement. |
| `03:DE43` | `61 DE` | `03` | `03:DE61` | `03:DDA0` | Stage $00 selects this row for 23 camera-lock placements. |
| `03:DE45` | `A1 DE` | `03` | `03:DEA1` | `03:DDA0` | Stage $01 selects this row for 27 camera-lock placements. |
| `03:DE47` | `E1 DE` | `03` | `03:DEE1` | `03:DDA0` | Stage $02 selects this row for 26 camera-lock placements. |
| `03:DE49` | `21 DF` | `03` | `03:DF21` | `03:DDA0` | Stage $03 selects this row for 30 camera-lock placements. |
| `03:DE4B` | `61 DF` | `03` | `03:DF61` | `03:DDA0` | Stage $04 selects this row for 27 camera-lock placements. |
| `03:DE4D` | `9F DF` | `03` | `03:DF9F` | `03:DDA0` | Stage $05 selects this row for 40 camera-lock placements. |
| `03:DE4F` | `FF DF` | `03` | `03:DFFF` | `03:DDA0` | Stage $06 selects this row for 33 camera-lock placements. |
| `03:DE51` | `3D E0` | `03` | `03:E03D` | `03:DDA0` | Stage $07 selects this row for 51 camera-lock placements. |
| `03:DE53` | `A5 E0` | `03` | `03:E0A5` | `03:DDA0` | Stage $08 selects this row for 22 camera-lock placements. |
| `03:DE55` | `E5 E0` | `03` | `03:E0E5` | `03:DDA0` | Stage $09 selects this row for 25 camera-lock placements. |
| `03:DE57` | `25 E1` | `03` | `03:E125` | `03:DDA0` | Stage $0A selects this row for 30 camera-lock placements. |
| `03:DE59` | `6F E1` | `03` | `03:E16F` | `03:DDA0` | Stage $0B selects this row for 25 camera-lock placements. |
| `03:DE5B` | `AF E1` | `03` | `03:E1AF` | `03:DDA0` | Stage $0C selects this row for 13 camera-lock placements. |
| `03:DE5D` | `CF E1` | `03` | `03:E1CF` | `03:DDA0` | Stage $0D selects this row for 8 camera-lock placements. |
| `03:DE5F` | `6F E1` | `03` | `03:E16F` | `03:DDA0` | Stage $0E selects this row for 25 camera-lock placements. This is the same pointer as stage $0B. |
| `03:DEA1` | `EF E1` | `03` | `03:E1EF` | `03:DDA8` | Stage $01 parameter zero points at the first physical rectangle. |
| `03:DEA9` | `21 E2` | `03` | `03:E221` | `03:DDA8` | Stage $01 parameter $04, the narrow rectangle at the shared test point. |
| `03:DEAD` | `3A E2` | `03` | `03:E23A` | `03:DDA8` | Stage $01 parameter $06, the wider rectangle at the shared test point. |
| `03:DEBD` | `97 E2` | `03` | `03:E297` | `03:DDA8` | Stage $01 parameter $0E issues a right request with no left request. |
| `03:DE81` | `6C E6` | `03` | `03:E66C` | `03:DDA8` | Stage $00 parameter $10 has no placed event $00 in that stream. This nonempty record encodes top 1280 and left 5376. |
| `03:DE87` | `8D E6` | `03` | `03:E68D` | `03:DDA8` | Stage $00 parameter $13 has no placed event $00 in that stream. This nonempty record encodes right and left 6144. |
| `03:DED1` | `11 E3` | `03` | `03:E311` | `03:DDA8` | Stage $01 parameter $18 has no placed event $00 in that stream. This nonempty record encodes bottom 2304, top 2048, right and left 7424. |
| `03:DED3` | `1E E3` | `03` | `03:E31E` | `03:DDA8` | Stage $01 parameter $19 has no placed event $00 in that stream. This nonempty record encodes bottom and top 2048, right 7424 and left 6144. |
| `03:DED5` | `2B E3` | `03` | `03:E32B` | `03:DDA8` | Stage $01 parameter $1A has no placed event $00 in that stream. This nonempty record encodes bottom 2304, top 2048, right and left 7424. |
| `03:DED7` | `38 E3` | `03` | `03:E338` | `03:DDA8` | Stage $01 parameter $1B has no placed event $00 in that stream. This nonempty record encodes bottom and top 2304, right and left 7424. |
| `03:DF7F` | `0A E4` | `03` | `03:E40A` | `03:DDA8` | Stage $04 parameter $0F has no placed event $00 in that stream. This nonempty record encodes bottom 1792, right and left 2816. |
| `03:DF81` | `16 E4` | `03` | `03:E416` | `03:DDA8` | Stage $04 parameter $10 has no placed event $00 in that stream. This nonempty record encodes bottom 1280, right 4352 and left 2560. |
| `03:E139` | `B7 EE` | `03` | `03:EEB7` | `03:DDA8` | Stage $0A parameter $0A has no placed event $00 in that stream. This nonempty record encodes right 2816. |
| `03:E147` | `03 EF` | `03` | `03:EF03` | `03:DDA8` | Stage $0A parameter $11 has no placed event $00 in that stream. This nonempty record encodes bottom 512 and left 3328. |
| `03:DE93` | `CD E6` | `03` | `03:E6CD` | `03:DDA8` | Stage $00 parameter $19, an unused pointer to a zero-area rectangle with an empty list. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DA23

Select the type 2 pass after the prior object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DA23   8   8   LDX $1F2A         ; Read the type 2 dispatch mask as a byte.
80:DA26   8   8   BEQ $80:DA2D      ; Zero selects the regular pass at $DA2D.
80:DA28   8   8   JSR $DB7E         ; Otherwise visit only slots with status bit 7 set.
80:DA2B   8   8   BRA $80:DA30      ; Join the next pass at $DA30.
```

### 80:DA2D

Regular dispatch call.

```asm
; Source    M   X   Instruction       Interpretation
80:DA2D   8   8   JSR $DB5D         ; Run the nonzero-status loop.
```

### 80:DB5D

Regular loop over 16 direct-page slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5D   8   8   REP #$20          ; Widen A for the initial slot base.
80:DB5F  16   8   LDA #$1D18
80:DB62  16   8   TCD               ; Install the slot as D.
80:DB63  16   8   SEP #$30          ; Set byte registers before checking status and indexing the directory.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; A zero status skips this slot.
80:DB69   8   8   LDA $0A           ; Read the event ID at +$0A.
80:DB6B   8   8   ASL A             ; Convert the ID to a byte offset in a word directory.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; ID zero reads the first program-bank pointer at $F6CF.
80:DB70   8   8   REP #$21          ; Use word arithmetic and clear carry, including after handlers that left X wide.
80:DB72  16   8   TDC
80:DB73  16   8   ADC #$0010        ; Advance D by the 16-byte stride.
80:DB76  16   8   CMP #$1E18
80:DB79  16   8   BCC $80:DB62      ; Continue while below the exclusive end $1E18.
80:DB7B  16   8   SEP #$30          ; Normalize M and X to eight bits.
80:DB7D   8   8   RTS
```

### 80:DB7E

Restricted pass with the same slot range and program-bank directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB7E   8   8   REP #$20
80:DB80  16   8   LDA #$1D18        ; Start at $1D18.
80:DB83  16   8   TCD               ; Install this slot as D.
80:DB84  16   8   SEP #$30          ; Force byte A and indexes.
80:DB86   8   8   LDA $00
80:DB88   8   8   BPL $80:DB91      ; A nonnegative status byte skips the call. A normally claimed status of one is skipped.
80:DB8A   8   8   LDA $0A
80:DB8C   8   8   ASL A
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; Use the same ID-to-veneer table as the regular pass.
80:DB91   8   8   REP #$21
80:DB93  16   8   TDC
80:DB94  16   8   ADC #$0010        ; Advance by one 16-byte slot.
80:DB97  16   8   CMP #$1E18
80:DB9A  16   8   BCC $80:DB83      ; Repeat through the slot at $1E08.
80:DB9C  16   8   SEP #$30          ; Restore byte widths on exit.
80:DB9E   8   8   RTS
```

### 80:F715

ID $00 bank-switch veneer. The scheduler selects 8-bit A and indexes before the indirect JSR.

```asm
; Source    M   X   Instruction       Interpretation
80:F715   8   8   JSL $03DD76       ; Long call to the X3 camera-lock routine in bank $03.
80:F719   8   8   RTS               ; Return to the scheduler by its local JSR. Neither RTS nor the next REP depends on the returned index width.
```

### 03:DD76

Save DB and explicitly bind bank $03 for the pointer and instruction-data reads.

```asm
; Source    M   X   Instruction       Interpretation
03:DD76   8   8   PHB               ; Preserve the incoming data bank.
03:DD77   8   8   LDA #$03
03:DD79   8   8   PHA
03:DD7A   8   8   PLB               ; Install $03 using a byte push. Absolute low addresses continue to address the WRAM mirror.
03:DD7B   8   8   LDX $01           ; The state is already an even byte offset.
03:DD7D   8   8   JSR ($DD85,X)     ; Call initialization for zero or the resident test for two.
03:DD80   8   8   JSR $DDF3         ; Test release after player processing, whether or not the rectangle matched.
03:DD83   8   8   PLB               ; Restore DB. Release can leave X at 16 bits. Neither final instruction uses an index operand.
03:DD84   8   8   RTL               ; Return to the bank-$80 veneer.
```

### 03:DD89

Resolve the slot's sub-ID to a cached pointer and fall through on this same visit.

```asm
; Source    M   X   Instruction       Interpretation
03:DD89   8   8   LDA #$02
03:DD8B   8   8   STA $01           ; Switch the slot to state two before looking up the record.
03:DD8D   8   8   REP #$30          ; Use 16-bit A and indexes for both pointer reads.
03:DD8F  16  16   LDA $0B           ; Read the parameter and the low byte of the row link together.
03:DD91  16  16   AND #$00FF        ; Keep only the parameter byte at +$0B.
03:DD94  16  16   ASL A
03:DD95  16  16   STA $0000         ; Save twice the parameter in absolute scratch $0000, independent of D.
03:DD98  16  16   LDA $1FAE         ; Read the current stage selector.
03:DD9B  16  16   AND #$00FF        ; Discard the adjacent byte.
03:DD9E  16  16   ASL A             ; Double the stage for a table of words.
03:DD9F  16  16   TAX
03:DDA0  16  16   LDA $DE43,X       ; Get the stage's row address from $03:DE43 plus twice the stage.
03:DDA3  16  16   CLC
03:DDA4  16  16   ADC $0000         ; Add the parameter displacement to the row, not to the directory base.
03:DDA7  16  16   TAX
03:DDA8  16  16   LDA $0000,X       ; Dereference the row word in DB=$03. The result is an absolute offset in this bank.
03:DDAB  16  16   STA $04           ; Cache the record pointer at +$04. Its high byte now occupies the first byte of the old marker X.
```

### 03:DDAD

Resident test and byte-command loop. REP normalizes either the byte-mode dispatch or word-mode fallthrough.

```asm
; Source    M   X   Instruction       Interpretation
03:DDAD   8   8   REP #$30          ; Establish word widths even on direct state-two entry.
03:DDAF  16  16   LDX $04           ; Reload the cached record address, ignoring the original event coordinates.
03:DDB1  16  16   LDA $09DD         ; Use the integer player X word.
03:DDB4  16  16   CMP $0000,X
03:DDB7  16  16   BCS $03:DDF0      ; An unsigned X at or above the right edge is outside.
03:DDB9  16  16   CMP $0002,X
03:DDBC  16  16   BCC $03:DDF0      ; An unsigned X below the left edge is outside.
03:DDBE  16  16   LDA $09E0         ; Use the integer player Y word.
03:DDC1  16  16   CMP $0004,X
03:DDC4  16  16   BCS $03:DDF0      ; Bottom equality is outside.
03:DDC6  16  16   CMP $0006,X
03:DDC9  16  16   BCC $03:DDF0      ; Top equality is allowed.
03:DDCB  16  16   LDA #$0002
03:DDCE  16  16   STA $1E62         ; Every match sets the 16-bit transition step to two before processing commands.
03:DDD1  16  16   SEP #$20          ; Narrow only A. X retains the 16-bit record cursor.
03:DDD3   8  16   LDA $0008,X       ; Read one byte from record +$08 plus the running command count.
03:DDD6   8  16   BEQ $03:DDF0      ; Zero ends the sequence without touching omitted limits.
03:DDD8   8  16   REP #$20
03:DDDA  16  16   AND #$00FF        ; Clear the hidden high byte after widening A.
03:DDDD  16  16   DEC A             ; Convert the one-based command ID to a zero-based index.
03:DDDE  16  16   ASL A
03:DDDF  16  16   ASL A             ; The second shift gives a four-byte record displacement.
03:DDE0  16  16   TAY
03:DDE1  16  16   PHX               ; Save the current rectangle cursor while X becomes the write destination.
03:DDE2  16  16   LDA $F2CC,Y       ; Load the absolute low-WRAM destination from the selected command.
03:DDE5  16  16   TAX
03:DDE6  16  16   LDA $F2CE,Y       ; Read its 16-bit value from the next word.
03:DDE9  16  16   STA $0000,X       ; Write the requested limit. A higher slot can overwrite this edge in the same pass.
03:DDEC  16  16   PLX               ; Restore the rectangle cursor.
03:DDED  16  16   INX               ; Advance one command byte without modifying the slot's cached pointer.
03:DDEE  16  16   BRA $03:DDD1      ; Repeat through the zero terminator.
```

### 03:DDF0

Return from a completed list or a failed rectangle comparison.

```asm
; Source    M   X   Instruction       Interpretation
03:DDF0   8  16   SEP #$30          ; Force both widths to eight. Failed word comparisons arrive with A still wide.
03:DDF2   8   8   RTS
```

### 03:DDF3

Test rectangular residency against two 384-pixel scroll windows using subtraction signs.

```asm
; Source    M   X   Instruction       Interpretation
03:DDF3   8   8   REP #$30          ; Widen both register classes for edge arithmetic.
03:DDF5  16  16   LDA $1E5D
03:DDF8  16  16   SEC
03:DDF9  16  16   SBC #$0040        ; Subtract 64 pixels from horizontal scroll.
03:DDFC  16  16   STA $08           ; Store the lower window boundary in the slot at +$08.
03:DDFE  16  16   CLC
03:DDFF  16  16   ADC #$0180        ; Add 384 to get scroll X plus 320.
03:DE02  16  16   STA $06           ; Use slot +$06 for the upper boundary.
03:DE04  16  16   LDX $04           ; Use the cached pointer, even after the command cursor advanced.
03:DE06  16  16   LDA $0000,X
03:DE09  16  16   CMP $08
03:DE0B  16  16   BMI $03:DE3C      ; Release when right minus the lower boundary has its sign bit set. Equality survives.
03:DE0D  16  16   CMP $06
03:DE0F  16  16   BMI $03:DE18      ; If right is below the upper boundary, proceed directly to the Y test.
03:DE11  16  16   LDA $0002,X
03:DE14  16  16   CMP $06
03:DE16  16  16   BPL $03:DE3C      ; Otherwise release when left is at or beyond the upper boundary.
03:DE18  16  16   LDA $1E60
03:DE1B  16  16   SEC
03:DE1C  16  16   SBC #$0040        ; Build the Y window from camera Y minus 64.
03:DE1F  16  16   STA $08           ; Reuse the same low-bound scratch word.
03:DE21  16  16   CLC
03:DE22  16  16   ADC #$0180
03:DE25  16  16   STA $06           ; The Y upper boundary also uses plus 320.
03:DE27  16  16   LDA $0004,X
03:DE2A  16  16   CMP $08
03:DE2C  16  16   BMI $03:DE3C      ; A bottom edge below the low boundary releases the slot.
03:DE2E  16  16   CMP $06
03:DE30  16  16   BMI $03:DE39      ; A bottom edge below the upper boundary avoids the top check.
03:DE32  16  16   LDA $0006,X
03:DE35  16  16   CMP $06
03:DE37  16  16   BPL $03:DE3C      ; Top at or beyond the upper boundary releases the slot.
03:DE39  16  16   SEP #$30          ; The retained path leaves both registers in byte mode.
03:DE3B   8   8   RTS
```

### 03:DE3C

Out-of-range release.

```asm
; Source    M   X   Instruction       Interpretation
03:DE3C  16  16   SEP #$30          ; Change A and indexes to bytes for the shared release entry.
03:DE3E   8   8   JSL $02D917       ; Rearm the linked event row and retire the slot. The callee leaves 16-bit indexes.
```

### 03:DE42

Return after release.

```asm
; Source    M   X   Instruction       Interpretation
03:DE42   8  16   RTS               ; Return before the stage directory. The next byte belongs to a pointer word.
```

### 02:D917

Rearm without erasing the cached rectangle bytes. The next claim starts with state zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Use a 16-bit link offset with a byte marker store.
02:D91B   8  16   LDX $0C           ; Fetch the link at +$0C, beyond the lock scratch words.
02:D91D   8  16   BEQ $02:D928      ; A null link skips the row write but still releases the slot.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Use data bank $7E temporarily.
02:D924   8  16   STZ $0000,X       ; Clear the compact event marker for another admission.
02:D927   8  16   PLB               ; Restore the lock routine's bank.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Zero status and state together.
02:D92C  16  16   STZ $02           ; Clear +$02 and +$03.
02:D92E  16  16   STZ $0E           ; Clear the final two bytes of this 16-byte slot.
02:D930  16  16   SEP #$20          ; Narrow A but leave indexes wide.
02:D932   8  16   RTL
```

### 80:DF2B

Scanner excerpt after loading a source pointer into $18. D is zero and the scanner has word indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:DF2B  16  16   PHB               ; Save the compact-row bank.
80:DF2C  16  16   SEP #$20
80:DF2E   8  16   LDA #$3C
80:DF30   8  16   PHA
80:DF31   8  16   PLB               ; Select DB=$3C for the packed event record.
80:DF32   8  16   REP #$20
80:DF34  16  16   LDA ($18)
80:DF36  16  16   AND #$000F        ; Keep the type nibble from the source.
80:DF39  16  16   ASL A             ; Double the type. Type 2 selects offset four.
80:DF3A  16  16   TAX
80:DF3B  16  16   JSL $02D832       ; Call the shared slot allocator. It returns M=8 and X=16.
```

### 02:D832

Allocation by type.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30          ; Select word widths explicitly.
02:D834  16  16   JMP ($D837,X)     ; Dispatch at $D837 plus the caller's doubled event type.
```

### 02:D88D

First available type 2 slot in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
02:D88D  16  16   REP #$30
02:D88F  16  16   LDX #$1D18        ; Start the scan at $1D18.
02:D892  16  16   LDA $0000,X       ; Read both status and first state as a word.
02:D895  16  16   BEQ $02:D8C1      ; An all-zero word selects this slot.
02:D897  16  16   TXA
02:D898  16  16   CLC
02:D899  16  16   ADC #$0010        ; Add the 16-byte stride.
02:D89C  16  16   TAX
02:D89D  16  16   CPX #$1E18
02:D8A0  16  16   BCC $02:D892      ; Visit offsets below $1E18.
02:D8A2  16  16   SEP #$20
02:D8A4   8  16   LDA #$01          ; No slot. A=1 clears Z and the scanner makes no claim.
02:D8A6   8  16   RTL
```

### 02:D8C1

Shared allocation success exit.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP explicitly sets both M and Z, leaving X wide and pointing at the free slot.
02:D8C3   8  16   RTL
```

### 80:DF3F

Populate the newly claimed slot. The source parameter at +4 becomes the slot's +$0B.

```asm
; Source    M   X   Instruction       Interpretation
80:DF3F   8  16   BNE $80:DF7F      ; Z clear on exhaustion skips both the row marker and the slot writes.
80:DF41   8  16   SEP #$20
80:DF43   8  16   PHB
80:DF44   8  16   LDA #$7E
80:DF46   8  16   PHA
80:DF47   8  16   PLB               ; Select WRAM bank $7E.
80:DF48   8  16   LDA #$01
80:DF4A   8  16   STA ($14)         ; Mark the compact row with byte one.
80:DF4C   8  16   PLB               ; Restore DB=$3C to load the event.
80:DF4D   8  16   LDY #$0001        ; Start at +1, the first byte of integer Y.
80:DF50   8  16   LDA ($18),Y
80:DF52   8  16   INY
80:DF53   8  16   STA $0008,X       ; Install marker Y low.
80:DF56   8  16   LDA ($18),Y
80:DF58   8  16   INY
80:DF59   8  16   STA $0009,X       ; Install marker Y high.
80:DF5C   8  16   LDA ($18),Y
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Copy ID $00 for this handler.
80:DF62   8  16   LDA ($18),Y
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X       ; Copy the full parameter byte. No high-bit mask applies.
80:DF68   8  16   LDA ($18),Y
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X       ; Copy marker X low.
80:DF6E   8  16   LDA ($18),Y
80:DF70   8  16   AND #$1F          ; Keep five high X bits and discard the column terminator and other flags.
80:DF72   8  16   STA $0006,X       ; Complete the 13-bit X coordinate.
80:DF75   8  16   INC $0000,X       ; Increment the initially zero status to one. The state at +1 remains zero.
80:DF78   8  16   REP #$20          ; Select a word for the reverse link.
80:DF7A  16  16   LDA $14
80:DF7C  16  16   STA $000C,X       ; Store the compact-row address for release at +$0C.
```

### 80:DF1E

Admission guard for a compact row already selected by the camera scan. Y is one before this block.

```asm
; Source    M   X   Instruction       Interpretation
80:DF1E  16  16   LDA ($14)         ; Read the marker at the current five-byte row.
80:DF20  16  16   AND #$00FF        ; Discard the following Y byte.
80:DF23  16  16   BNE $80:DF82      ; Any nonzero marker skips the allocation.
80:DF25  16  16   INY
80:DF26  16  16   INY
80:DF27  16  16   LDA ($14),Y       ; Read the packed bank-$3C record offset at row +3.
80:DF29  16  16   STA $18           ; Keep the source address in scratch $18.
```

### 80:DF7F

Advance after a claim or failed allocation. The nonzero-marker branch enters at $DF82.

```asm
; Source    M   X   Instruction       Interpretation
80:DF7F  16  16   REP #$20          ; Force word A. Failed allocation arrives in byte mode.
80:DF81  16  16   PLB               ; Restore the compact row bank after reading the source.
80:DF82  16  16   LDA $14
80:DF84  16  16   CLC
80:DF85  16  16   ADC #$0005
80:DF88  16  16   STA $14           ; Advance the row pointer by five bytes.
80:DF8A  16  16   CMP $10
80:DF8C  16  16   BEQ $80:DF9D      ; Stop at the exclusive end.
80:DF8E  16  16   LDY #$0001        ; Set Y to one for the next cached Y coordinate.
80:DF91  16  16   LDA ($14),Y
80:DF93  16  16   SEC
80:DF94  16  16   SBC $02           ; Subtract the scan band start with 16-bit wraparound.
80:DF96  16  16   CMP $04
80:DF98  16  16   BCS $80:DF9D      ; A result at least as large as the band height ends this run.
80:DF9A  16  16   JMP $DF1E         ; Otherwise return to the marker guard with Y still one.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Triggers/CameraLockTrigger.cs`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`
- `XSharp/Engine/Entities/NativeCameraBoundsController.cs`

## Open questions

- The directory lengths follow adjacent distinct row addresses and the first physical rectangle. The handler itself has no range or command-count checks. Ten nonempty records lack matching placed event selectors in the checked streams. Scripted use, historical purpose and reachability are unconfirmed.
- Package comparison used entities/entities.json from X3/00.xlevel through 13.xlevel. It reconstructed markers from the region origin plus CameraEntryOffset, added 256 and 224 only to the native far edges, and compared optional writes in event order. This checks stored metadata. It cannot establish dynamic residency, response timing or a particular overlap order.
- The signed subtraction tests were checked numerically for 428 distinct axis intervals at all scroll values 0 through 8191. All 3,506,176 cases matched the ordinary edge tests used in CameraLockTrigger. Coordinates outside this range, actual camera trajectories and interaction with shake were not emulated.
- NativeCameraBoundsControl.Request changes requested bounds without resetting TransitionStep. Its default of two agrees with the lock writer, but a different imported step would require separate tracing. BaseEngine and the optional bounds controller can normalize the host world box. No gameplay divergence or whole-scene parity is asserted.
