# X3 — Giant Dam current, motor cutoffs and spray allocation

Column admission and processor tests of USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Event $0E has one veneer and eight placements, all in stage $04 with parameter zero. The two X coordinates 3328 and 4032 each occur at Y 640, 896, 1152 and 1408. These mark potential activation. Once a single matching slot survives, the regular handler independently samples the player for a signed position change and the camera center for a spray attempt. It does not read the marker coordinates or parameter to select a strength. XSharp maps the eight markers to twelve push volumes and one emitter. At $39:BB61 (headerless file $1CBB61), a controlled crossing now verifies both single and double admission. With two new contenders the first returns its marker link, and the second stays. No live gameplay route is implied.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page, $1D18 + $10 times index 0 through 15 | +$0A | 1 | ID byte. The same-ID finder compares this byte for all occupied event records and excludes the current direct page from its match count. | `80:DB69`, `39:BB6C` |
| Type 2 direct page, $1D18 + $10 times index 0 through 15 | +$01 | 1 | Unscaled phase offset. Zero checks for duplicate activations. Two evaluates lifetime and both outputs. Four selects the release stub. This handler only writes two. | `39:BB61`, `39:BB75` |
| Type 2 direct page, $1D18 + $10 times index 0 through 15 | +$0C | 2 | Optional bank-$7E marker offset assigned by $00:DF7C. Examples are $FB6A and $FB6F for records 72 and 73. The common exit clears the linked flag. | `39:BB7A` |
| Low WRAM | $1FE0 | 1 | Bit zero removes the upper half and bit one removes the lower half. Mask 0 admits [1088,1216), 1 admits [1152,1216), 2 admits [1088,1152), 3 retires the event. The interval builder reads a word but only these low two bits determine its bounds. | `39:BB8F`, `39:BBA2` |
| Low WRAM | $09DC | 3 | Player X in signed-delta Q8 position arithmetic. The slot lifetime and row search read only the integer word at $09DD. The displacement routine writes the low word and carries into $09DE. | `39:BB80`, `39:BBD1`, `04:DB86`, `04:DB8D`, `04:DB9D` |
| Low WRAM | $09E0 | 2 | Integer player Y, compared unsigned with the active half-open range. | `39:BBC4` |
| Low WRAM | $09DA | 1 | Player action. Values $10, $12, $4A, $4C and $2C return Z set, preventing the push. | `04:DC2A` |
| Low WRAM | $09FF | 1 | Player health. Only the low seven bits affect the test. | `04:DC23` |
| Low WRAM | $09F2 | 4 | Two consecutive 16-bit player velocity components. Both must be zero to fail the motion gate. No writes are made here. | `04:DB7E`, `04:DB81` |
| Low WRAM | $1E5D | 2 | Integer camera left. Strength lookup and initial effect X use separate offsets of 128 and 272 pixels. | `39:BBF4`, `39:BC41` |
| Low WRAM | $09D6 | 2 | Random state. A nonzero drift consumes the first draw. A free slot after a successful mask test consumes a second draw. | `04:BE38`, `04:BE43`, `04:BE47`, `04:BE4A` |
| Low WRAM | $0000 | 2 | Temporary top edge, then the signed Q8 displacement during player motion. Top is rebuilt after an effect slot is obtained. | `39:BBAE`, `39:BBC7`, `04:DB72`, `04:DB8A`, `39:BC63`, `39:BC72` |
| Low WRAM | $0002 | 2 | Exclusive bottom during player tests, then signed spray drift, then rebuilt bottom, finally a low-bit mask equal to active height minus one. | `39:BBBA`, `39:BBCC`, `39:BC00`, `39:BC53`, `39:BC5F`, `39:BC67`, `39:BC6E` |
| Low WRAM | $0004 | 1 | Selected emission mask kept across the first random call. | `39:BC08`, `39:BC0F` |
| Nine rows at DBR:$E06B, five bytes per row | +$00 | 2 | Unsigned lower-bound X in pixels, in row order 0, 3200, 3328, 3456, 3584, 3712, 3840, 3968, 4026. The highest matching threshold wins. | `39:BBE2` |
| Nine rows at DBR:$E06B, five bytes per row | +$02 | 2 | Signed Q8 delta in subpixels per update. The nine words represent 0, -64, -128, -128, -256, -512, -1024, -2048 and 0. Player and camera perform independent searches. | `39:BBEE` |
| Nine rows at DBR:$E06B, five bytes per row | +$04 | 1 | First roll masks in decimal row order 255, 127, 63, 63, 31, 31, 15, 7, 255. The zero-speed endpoints skip the mask read entirely. | `39:BC05` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$00 | 2 | The allocation scan requires a zero word. The current marks byte zero active and clears byte one for subsequent initialization. | `02:D85E`, `39:BC1A`, `39:BC1D` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$02 | 1 | Movement selector $08. | `39:BC22` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$03 | 1 | Initial countdown $FF. | `39:BC27` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$05 | 2 | Integer X, clamped to $0FBA. This store does not alter the preceding fractional byte. | `39:BC50` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$08 | 2 | Integer Y, chosen after allocation. This store does not alter fractional byte +$07. | `39:BC75` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$0A | 2 | Adjacent bytes for effect ID and initial selector, each set to $10. | `39:BC2C`, `39:BC31` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$11 | 1 | Initial flag value $30, with individual bits outside this event review. | `39:BC36` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$1A | 2 | Signed Q8 horizontal drift copied from the camera-selected row. | `39:BC56` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$1C | 2 | Initial vertical velocity word, zero. | `39:BC59` |
| Small effect record, $1818 + $20 times index 0 through 39 | +$1E | 2 | Two zeroed one-byte motion coefficients. | `39:BC39`, `39:BC3C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6EB` | `52 F7` | `80` | `80:F752` | `80:DB6D` | Directory word at base $F6CF plus 2 times $0E. Both dispatcher modes use this veneer. |
| `80:F753` | `61 BB 39` | encoded | `39:BB61` | `80:F752` | Three-byte operand of the unique matching JSL. The handler returns through the RTS at $80:F756. |
| `39:BB66` | `6C BB` | `39` | `39:BB6C` | `39:BB63` | Local phase $00, admission and duplicate check. |
| `39:BB68` | `7E BB` | `39` | `39:BB7E` | `39:BB63` | Local phase $02, active current and spray. |
| `39:BB6A` | `78 BB` | `39` | `39:BB78` | `39:BB63` | Local phase $04, shared cleanup. |
| `39:BB6D` | `E8 D3 04` | encoded | `04:D3E8` | `39:BB6C` | Count the other occupied event slots with this ID. |
| `39:BB7B` | `17 D9 02` | encoded | `02:D917` | `39:BB7A` | Long tail transfer to the common event release routine. |
| `39:BB99` | `BF BB` | `39` | `39:BBBF` | `39:BB98` | Check the player against the vertical interval and strip thresholds. |
| `39:BB9C` | `F2 BB` | `39` | `39:BBF2` | `39:BB9B` | Evaluate the independent camera path after the attempted push. |
| `39:BBC2` | `9F BB` | `39` | `39:BB9F` | `39:BBC1` | Compute the active half-open Y interval for the player. |
| `39:BBD5` | `E0 BB` | `39` | `39:BBE0` | `39:BBD4` | Look up the row by player X. |
| `39:BBDA` | `6F DB 04` | encoded | `04:DB6F` | `39:BBD9` | Apply the signed player displacement. |
| `39:BBFC` | `E0 BB` | `39` | `39:BBE0` | `39:BBFB` | Look up the row by camera left plus 128. |
| `39:BC0C` | `35 BE 04` | encoded | `04:BE35` | `39:BC0B` | First random draw, with byte registers. |
| `39:BC15` | `59 D8 02` | encoded | `02:D859` | `39:BC14` | Find a free $20-byte small-effect record, returning wide X. |
| `39:BC5D` | `9F BB` | `39` | `39:BB9F` | `39:BC5C` | Rebuild the active interval, preserving the wide effect index. |
| `39:BC6B` | `35 BE 04` | encoded | `04:BE35` | `39:BC6A` | Second random draw after allocation, with wide registers. |
| `04:DB78` | `23 DC` | `04` | `04:DC23` | `04:DB77` | Health and action eligibility via Z. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E06B` | `03606B` | `39:BBE2`, `39:BBEE` | 1 | 4 | 2 + 2 | 4 | Initial zero threshold and drift. The byte at +4 is not read on zero speed. |
| `06:E070` | `036070` | `39:BBE2`, `39:BBEE`, `39:BC05` | 7 | 5 | 2 + 2 + 1 | 35 | Operand `06:E06B`, first byte index 5. Seven inner rows read as two words and one byte. The camera path reads the mask only on nonzero drift. |
| `06:E093` | `036093` | `39:BBE2`, `39:BBEE` | 1 | 4 | 2 + 2 | 4 | Operand `06:E06B`, first byte index 40. Upper zero-speed threshold at 4026. The byte at +4 is skipped. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB69

Select the regular type 2 handler by event ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DB69   8   8   LDA $0A           ; The regular loop at $80:DB5D sets D to a $10-byte slot in [$1D18,$1E18), sets M/X to eight bits and skips inactive entries.
80:DB6B   8   8   ASL A             ; Double the byte ID into a word offset.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; JSR through $80:F6CF+X. ID $0E gives $80:F6EB. Its word is $F752. The low-bank alias has the same ROM bytes.
```

### 80:F752

Bridge the short directory call to the long current handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F752   8   8   JSL $39BB61       ; Only directory entry $0E of the 35 words resolves to this JSL and RTS pair. The alternate dispatcher at $80:DB8E uses the same directory.
80:F756   8   8   RTS               ; The long return resumes here, then RTS resumes the caller of the veneer.
```

### 39:BB61

Dispatch by the local phase byte.

```asm
; Source    M   X   Instruction       Interpretation
39:BB61   8   8   LDX $01           ; X is byte-sized on entry from the type 2 loop. Read the slot phase without another shift.
39:BB63   8   8   JMP ($BB66,X)     ; Tail-dispatch through three bank-$39 words for offsets zero, two and four. There is no range check here.
```

### 39:BB6C

Admit a sole current controller.

```asm
; Source    M   X   Instruction       Interpretation
39:BB6C   8   8   JSL $04D3E8       ; Scan the sixteen small event slots. $04:D3E8 compares the ID at +$0A of nonzero header words and increments Y by two per matching slot other than D. It returns with byte A and indexes.
39:BB70   8   8   TYA               ; Transfer the accumulated byte count into A to set Z.
39:BB71   8   8   BNE $39:BB7A      ; Another match goes straight to the release jump. The decision does not compare parameter or coordinates.
39:BB73   8   8   LDA #$02
39:BB75   8   8   STA $01           ; Move the admitted slot to phase two.
39:BB77   8   8   RTL               ; Do not attempt a push or spray during admission.
```

### 39:BB78

Release the duplicate, expired or explicitly terminated controller.

```asm
; Source    M   X   Instruction       Interpretation
39:BB78   8   8   SEP #$20          ; Normalize A to eight bits. This also accepts a wide entry from either failed player-X comparison.
39:BB7A   8   8   JML $02D917       ; Tail-call $02:D917. A nonzero slot +$0C is used to clear a bank-$7E byte, then the local words at +$00, +$02 and +$0E are cleared. No new return address is pushed.
```

### 39:BB7E

Check the controller lifetime before either output.

```asm
; Source    M   X   Instruction       Interpretation
39:BB7E   8   8   REP #$20          ; Use a 16-bit unsigned player coordinate for the range test.
39:BB80  16   8   LDA $09DD         ; Read integer player X, omitting the fraction at $09DC.
39:BB83  16   8   CMP #$0BC0
39:BB86  16   8   BCC $39:BB78      ; Retire below $0BC0 (3008).
39:BB88  16   8   CMP #$1100
39:BB8B  16   8   BCS $39:BB78      ; Retire at or above $1100 (4352). This operating range extends past the nonzero-speed strips.
39:BB8D  16   8   SEP #$20          ; Use byte A for the motor mask.
39:BB8F   8   8   LDA $1FE0
39:BB92   8   8   AND #$03          ; Keep the two motor destruction bits.
39:BB94   8   8   CMP #$03
39:BB96   8   8   BEQ $39:BB78      ; Both set retire the entire event before any random draw.
39:BB98   8   8   JSR $BBBF         ; Sample player position and apply an eligible push.
39:BB9B   8   8   JSR $BBF2         ; Regardless of carry from the push path, independently try to allocate spray.
39:BB9E   8   8   RTL               ; Both paths have restored byte A and indexes.
```

### 39:BB9F

Produce a half-open vertical interval in zero-page scratch.

```asm
; Source    M   X   Instruction       Interpretation
39:BB9F  16   8   PHP               ; PHP saves wide A. X is byte-sized from $BBC1 or word-sized from $BC5C. REP forces the same body for both.
39:BBA0  16   8   REP #$30
39:BBA2  16  16   LDA $1FE0         ; The low two bits of the word at $1FE0 are the only bits shifted into carry.
39:BBA5  16  16   LDY #$0440        ; Initially admit the upper row starting at 1088.
39:BBA8  16  16   LSR A
39:BBA9  16  16   BCC $39:BBAE      ; Bit zero clear keeps the low bound. If set, drop the upper half.
39:BBAB  16  16   LDY #$0480
39:BBAE  16  16   STY $0000         ; Save the inclusive top.
39:BBB1  16  16   LDY #$04C0        ; Initially include the lower row up to 1216 exclusive.
39:BBB4  16  16   LSR A
39:BBB5  16  16   BCC $39:BBBA      ; Bit one clear keeps that limit. If set, drop the lower half.
39:BBB7  16  16   LDY #$0480
39:BBBA  16  16   STY $0002         ; Save the exclusive bottom. With both bits set the resulting interval would be empty, already rejected at $BB96.
39:BBBD  16  16   PLP               ; Restore A and index widths for the actual call site.
```

### 39:BBBE

Return after restoring the incoming widths.

```asm
; Source    M   X   Instruction       Interpretation
39:BBBE  16   8   RTS               ; This RTS is width-independent. The second caller regains its full 16-bit effect-slot index.
```

### 39:BBBF

Sample the player once using vertical limits and an X-indexed speed.

```asm
; Source    M   X   Instruction       Interpretation
39:BBBF   8   8   REP #$20          ; Widen A at the actual entry. $BBC0 is the operand byte.
39:BBC1  16   8   JSR $BB9F         ; Build the active row interval.
39:BBC4  16   8   LDA $09E0         ; Use the integer player Y at $09E0.
39:BBC7  16   8   CMP $0000
39:BBCA  16   8   BCC $39:BBDD      ; Skip a player above the inclusive top.
39:BBCC  16   8   CMP $0002
39:BBCF  16   8   BCS $39:BBDD      ; Skip a player at or below the exclusive bottom in screen coordinates.
39:BBD1  16   8   LDA $09DD         ; Read integer player X before any displacement.
39:BBD4  16   8   JSR $BBE0         ; Return a signed Q8 delta from the threshold table.
39:BBD7  16   8   BEQ $39:BBDD      ; Zero disables the push without affecting the camera path.
39:BBD9  16   8   JSL $04DB6F       ; Request a position-only update after the health, action and velocity tests. The helper preserves M and X.
39:BBDD  16   8   SEP #$20          ; All exits restore byte A.
39:BBDF   8   8   RTS
```

### 39:BBE0

Search the nine records backwards in five-byte steps.

```asm
; Source    M   X   Instruction       Interpretation
39:BBE0  16   8   LDY #$28          ; Start at byte offset $28 = 8 times 5. Y remains eight bits wide on both callers.
39:BBE2  16   8   CMP $E06B,Y       ; Compare the unsigned sample coordinate with DBR:$E06B+Y. Under DBR $06 the first threshold is zero, ensuring termination before underflow.
39:BBE5  16   8   BCS $39:BBEE      ; First threshold less than or equal to the sample wins.
39:BBE7  16   8   DEY               ; Five DEY instructions select the previous row.
39:BBE8  16   8   DEY
39:BBE9  16   8   DEY
39:BBEA  16   8   DEY
39:BBEB  16   8   DEY
39:BBEC  16   8   BRA $39:BBE2      ; Repeat using the same coordinate in A.
```

### 39:BBEE

Read the signed motion word and leave the selected row in Y.

```asm
; Source    M   X   Instruction       Interpretation
39:BBEE  16   8   LDA $E06D,Y       ; Offset two gives the signed 8.8 delta. The LDA sets Z for the caller. Below $0C80 and from $0FBA onward the selected word is zero.
39:BBF1  16   8   RTS
```

### 39:BBF2

Use camera position for spray strength and the first random gate.

```asm
; Source    M   X   Instruction       Interpretation
39:BBF2   8   8   REP #$20          ; Widen A before camera arithmetic.
39:BBF4  16   8   LDA $1E5D         ; Read the foreground camera left coordinate.
39:BBF7  16   8   CLC
39:BBF8  16   8   ADC #$0080        ; Add 128 using 16-bit arithmetic, independently of player Y or velocity.
39:BBFB  16   8   JSR $BBE0         ; Look up the same table with this new coordinate.
39:BBFE  16   8   BEQ $39:BC78      ; Zero drift skips the random call and allocator.
39:BC00  16   8   STA $0002         ; Keep the signed drift temporarily in scratch $0002.
39:BC03  16   8   SEP #$20          ; Narrow A for the mask.
39:BC05   8   8   LDA $E06F,Y       ; Read offset four in the selected row.
39:BC08   8   8   STA $0004         ; Preserve the mask for this roll.
39:BC0B   8   8   JSL $04BE35       ; Draw once, returning the low random byte in A.
39:BC0F   8   8   AND $0004
39:BC12   8   8   BNE $39:BC78      ; Any set bit under the selected mask cancels the attempt.
39:BC14   8   8   JSL $02D859       ; Find a free small-effect slot. Both outcomes return byte A and 16-bit indexes.
```

### 39:BC18

Check allocator status before touching the result.

```asm
; Source    M   X   Instruction       Interpretation
39:BC18   8  16   BNE $39:BC78      ; Z clear means no free slot. The first draw remains consumed, but no height draw is made.
```

### 39:BC1A

Initialize one effect, preserving its position fractions.

```asm
; Source    M   X   Instruction       Interpretation
39:BC1A   8  16   INC $0000,X       ; The selected header word was zero. Increment its activity byte.
39:BC1D   8  16   STZ $0001,X       ; Clear the initialization substate.
39:BC20   8  16   LDA #$08
39:BC22   8  16   STA $0002,X       ; Set movement selector $08.
39:BC25   8  16   LDA #$FF
39:BC27   8  16   STA $0003,X       ; Store the initial $FF countdown.
39:BC2A   8  16   LDA #$10
39:BC2C   8  16   STA $000A,X       ; Set effect ID $10.
39:BC2F   8  16   LDA #$10
39:BC31   8  16   STA $000B,X       ; Set its initial selector to $10 independently.
39:BC34   8  16   LDA #$30
39:BC36   8  16   STA $0011,X       ; Seed flags with $30.
39:BC39   8  16   STZ $001F,X       ; Zero the two acceleration bytes.
39:BC3C   8  16   STZ $001E,X
39:BC3F   8  16   REP #$20          ; Use word A while retaining the 16-bit slot base in X.
39:BC41  16  16   LDA $1E5D
39:BC44  16  16   CLC
39:BC45  16  16   ADC #$0110        ; Compute camera left plus 272, equivalent to right plus 16 on a 256-pixel viewport.
39:BC48  16  16   CMP #$0FBA
39:BC4B  16  16   BCC $39:BC50      ; Keep smaller results and clamp larger or equal results to 4026.
39:BC4D  16  16   LDA #$0FBA
39:BC50  16  16   STA $0005,X       ; Write only integer X. Slot fraction +$04 survives.
39:BC53  16  16   LDA $0002
39:BC56  16  16   STA $001A,X       ; Store the earlier signed drift before scratch $0002 is reused.
39:BC59  16  16   STZ $001C,X       ; Clear vertical velocity.
39:BC5C  16  16   JSR $BB9F         ; Recompute the interval, now preserving the wide index.
39:BC5F  16  16   LDA $0002
39:BC62  16  16   SEC
39:BC63  16  16   SBC $0000         ; Subtract the top from the exclusive bottom.
39:BC66  16  16   DEC A             ; Subtract one more to form $003F or $007F.
39:BC67  16  16   STA $0002         ; Replace the former speed scratch with the height mask.
39:BC6A  16  16   JSL $04BE35       ; Only successful allocation reaches this second draw. PHP and PLP preserve wide A and indexes.
39:BC6E  16  16   AND $0002         ; Keep six or seven low bits only.
39:BC71  16  16   CLC
39:BC72  16  16   ADC $0000         ; Add the top to obtain a Y within the surviving rows.
39:BC75  16  16   STA $0008,X       ; Write integer Y, preserving the fraction at +$07.
```

### 39:BC78

Normalize both widths on all emitter exits.

```asm
; Source    M   X   Instruction       Interpretation
39:BC78  16  16   SEP #$30          ; SEP #$30 accepts any of the short-circuit input widths and the wide normal completion.
39:BC7A   8   8   RTS               ; Return to the event before the next unrelated handler.
```

### 04:DB6F

Conditionally add the signed displacement to the 24-bit horizontal position.

```asm
; Source    M   X   Instruction       Interpretation
04:DB6F  16   8   PHP               ; Save status from $39:BBD9 before selecting the widths needed for each step.
04:DB70  16   8   REP #$20
04:DB72  16   8   STA $0000         ; Store the signed word in $0000, overwriting the no-longer-needed top bound.
04:DB75  16   8   SEP #$20          ; Use a byte accumulator to read health and the action.
04:DB77   8   8   JSR $DC23         ; Return Z set if the player fails any eligibility test.
04:DB7A   8   8   BEQ $04:DBA3      ; Reject an ineligible player without testing speed.
04:DB7C   8   8   REP #$20          ; Return to 16-bit arithmetic.
04:DB7E  16   8   LDA $09F2
04:DB81  16   8   ORA $09F4         ; Combine both full velocity words. A nonzero vertical velocity alone can admit a push.
04:DB84  16   8   BEQ $04:DBA3      ; No motion skips the position write.
04:DB86  16   8   LDA $09DC         ; Read the fractional and low integer bytes of player X together.
04:DB89  16   8   CLC
04:DB8A  16   8   ADC $0000         ; Add the table displacement with carry initially clear.
04:DB8D  16   8   STA $09DC         ; Store the low word. No velocity word is changed.
04:DB90  16   8   SEP #$20          ; Select byte A without losing the low-word carry.
04:DB92   8   8   LDA #$00
04:DB94   8   8   BIT $0001         ; Use bit 7 of the saved high displacement byte for the sign.
04:DB97   8   8   BPL $04:DB9A      ; Keep zero for nonnegative deltas, otherwise decrement to $FF.
04:DB99   8   8   DEC A
04:DB9A   8   8   ADC $09DE         ; Add the sign extension and the retained carry into the high integer byte.
04:DB9D   8   8   STA $09DE         ; Complete the 24-bit position update.
04:DBA0   8   8   PLP               ; Restore the saved caller status.
```

### 04:DBA1

Return successful displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:DBA1  16   8   CLC               ; Clear carry after the saved status has been restored.
04:DBA2  16   8   RTL
```

### 04:DBA3

Restore status for either rejection path.

```asm
; Source    M   X   Instruction       Interpretation
04:DBA3   8   8   PLP               ; PLP accepts 8-bit A after the action check or 16-bit A after the velocity check.
```

### 04:DBA4

Return rejection without affecting spray.

```asm
; Source    M   X   Instruction       Interpretation
04:DBA4  16   8   SEC               ; Set carry. The event still calls its spray service.
04:DBA5  16   8   RTL
```

### 04:DC23

Return eligibility through the processor zero flag.

```asm
; Source    M   X   Instruction       Interpretation
04:DC23   8   8   LDA $09FF
04:DC26   8   8   AND #$7F          ; Ignore the high bit of the health byte.
04:DC28   8   8   BEQ $04:DC3F      ; Zero masked health returns with Z set.
04:DC2A   8   8   LDA $09DA         ; Compare the ordinary player action byte.
04:DC2D   8   8   CMP #$10
04:DC2F   8   8   BEQ $04:DC3F      ; Reject action $10.
04:DC31   8   8   CMP #$12
04:DC33   8   8   BEQ $04:DC3F      ; Reject action $12.
04:DC35   8   8   CMP #$4A
04:DC37   8   8   BEQ $04:DC3F      ; Reject action $4A.
04:DC39   8   8   CMP #$4C
04:DC3B   8   8   BEQ $04:DC3F      ; Reject action $4C.
04:DC3D   8   8   CMP #$2C          ; The final comparison against $2C supplies Z directly to the caller.
04:DC3F   8   8   RTS               ; An unmatched living player returns with Z clear.
```

### 04:BE35

Advance the random state shared by the two spray gates.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35   8   8   PHP               ; Preserve incoming status, byte registers on the first call and wide registers on the second.
04:BE36   8   8   REP #$20
04:BE38  16   8   LDA $09D6         ; Read the two-byte random state.
04:BE3B  16   8   ASL A
04:BE3C  16   8   CLC
04:BE3D  16   8   ADC $09D6         ; Add the old word to its shifted copy, producing the low sixteen bits of three times the old state.
04:BE40  16   8   XBA               ; Exchange the accumulator bytes before byte operations.
04:BE41  16   8   SEP #$20
04:BE43   8   8   STA $09D7         ; Write the product high byte as the new high state byte.
04:BE46   8   8   CLC
04:BE47   8   8   ADC $09D6         ; Add it to the old low state byte modulo 256.
04:BE4A   8   8   STA $09D6         ; Store that sum as the new low byte. Only its masked low bits are used here.
04:BE4D   8   8   PLP               ; Restore caller widths before returning.
```

### 04:BE4E

Return the roll with original register widths.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E   8   8   RTL               ; The low result byte participates in both tests. The height mask discards the high accumulator byte even on the wide return.
```

### 02:D859

Scan the small-effect pool in increasing address order.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30          ; Widen A and indexes together.
02:D85B  16  16   LDX #$1818        ; Start at the first of forty $20-byte records.
02:D85E  16  16   LDA $0000,X       ; Read a full header word, not just the activity byte.
02:D861  16  16   BEQ $02:D8C1      ; A zero word selects the current slot without changing it.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by one $20-byte record.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; $1D18 is exclusive. The last candidate starts at $1CF8.
02:D86C  16  16   BCC $02:D85E      ; Continue while below that boundary.
02:D86E  16  16   SEP #$20          ; Restore byte A while preserving 16-bit indexes.
02:D870   8  16   LDA #$01          ; Nonzero A clears Z and signals failure.
02:D872   8  16   RTL
```

### 02:D8C1

Signal successful reservation search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP #$22 sets Z and byte A without narrowing X. The caller initializes the still-free slot.
02:D8C3   8  16   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/x3-open-event-audit.md`
- `tools/levels/hooks/x3_current.py`
- `XSharp/Engine/Entities/Triggers/TriggerPush.cs`
- `XSharp/Engine/Entities/Logical/CurrentParticles.cs`
- `XSharp.Tests/CurrentParticleTests.cs`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-event-0c.md`
- `tools/parity/test_native_event_handlers.py`
- `XSharp/Engine/Entities/Effects/CurrentParticle.cs`

## Open questions

- Regression. test_x3_secondaries.py initializes stage $04 at $00:DD75 and supplies a one-pixel horizontal camera crossing before $00:DE3A. Each of records 70..73 ($3C:DE98..DEAD starts) and 84..87 ($3C:DF03..DF18 starts) admits individually at top Y equal to marker Y minus 112. The event pass then changes phase from 0 to 2 without a push or draw. The second pass samples both outputs. For three consecutive paired sweeps through $00:DA16 and the supplied $80:DA16 alias, the normalized instruction traces, player X, first effect record and RNG state agree. Long calls use the same bank. No external writer of phase 4 was established.
- Data reads use DBR $06, consistent with the startup bank setup and the nine physical threshold rows. The program-bank table and its long-call veneer are independent of DBR. The handler itself does not load a bank register.
- The XSharp hook merges adjacent equal strengths and binds motor outputs to six push strips per half and a single emitter. It does not create one contending $10-byte type 2 slot per marker. TriggerPush also checks engine conditions such as NoClip and stage exit. These extra predicates alone do not prove a reachable gameplay discrepancy.
- CurrentParticles samples the engine viewport center and right edge plus 16. The CPU uses fixed additions of 128 and 272 to camera left. These expressions agree for the native viewport, with differences possible at other widths. Original small-effect capacity in XSharp depends on UseOriginalObjectSlots.
- The spray now runs through $02:F2FE. See x3-shared-02f2fe and test_x3_secondaries.py for movement, retirement and reuse. The actor passes do not measure hardware output, wall correction or input-driven progression through the stage.
- Camera X 3071 to 3072 selects the 3328 column. The marker interval [top-32, top+256) includes both Y 1152 and Y 1408 for top 1153..1184. On either endpoint, $1D18 sees the later contender through $04:D3E8 and releases $7E:FB6A. The surviving $1D28 sees no remaining duplicate and keeps $7E:FB6F. Repeating the supplied crossing frees the first link again. The existing actor emits only once. The controls at top 1152 and 1185 each admit just one.
- The boundary matrix supplies player X and camera center together across all nine thresholds, then varies them independently. X 3968 receives -2048 subpixels while camera left 3072 supplies -64 to the effect. Zero velocity, low health zero or a blocked action suppresses the player displacement without inhibiting the independent emitter. An isolated nonzero vertical component suffices. The displacement writes directly into position and leaves both velocity words unchanged.
- Seed $08E6 reaches $1A00 on the first draw. A full pool stops there. With a successful reservation the state becomes $4E4E and integer Y is 1166 for masks 0 and 1, or 1102 for mask 2. Mask 3, player X below 3008 or X at least 4352 releases the event without a draw. X at 3008 or 4351 retains it. These are synthetic gate inputs after the original admission.
- The isolated admission-only visit and marker contention have no direct counterpart in the merged XSharp volumes. Whether that distinction changes a run depends on the camera crossing and where the player and emitter are at that instant. No behavioral deviation is inferred from the structural difference alone.
