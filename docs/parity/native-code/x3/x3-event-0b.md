# X3 — Checkpoint direction and one-time admission

X3 USA, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. Type 2 event $0B reaches $3D:FF1D through $80:F743. A fresh slot rejects selectors at or below $1FB5, then checks the chosen coordinate immediately. A clear direction bit requires the player's integer coordinate to exceed the anchor. A set bit accepts equality or a smaller coordinate. The position test needs no previous coordinate and precedes camera retention. Later visits reuse the cached axis and skip the checkpoint comparison. All 28 placements across 15 streams require player X greater than marker X, including the alternate stage 14 stream in package 11. Decimal stages 0 through 12 and 14 have markers, stage 13 has none. Fourteen parameters are $01, thirteen are $02 and one is $03. The ROM event records, native package rows, exported checkpoint triggers and source inventory agree on the 28 marker positions and numbers.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page, $1D18 + $10 times slot | +$00 | 1 | Status byte. The ordinary slot pass tests for nonzero, while a second pass tests bit 7. Retirement clears the status and initialization byte together. | `02:D92A`, `80:DB65`, `80:DB86`, `02:D892`, `80:DF75` |
| Type 2 direct page, $1D18 + $10 times slot | +$01 | 1 | Initialization byte. Zero performs an unsigned checkpoint comparison. Any nonzero value skips the comparison and axis setup on the next visit. | `3D:FF1D`, `3D:FF21`, `02:D92A`, `02:D892` |
| Type 2 direct page, $1D18 + $10 times slot | +$02 | 1 | Cached axis byte. The first visit stores $00 to compare X or $40 to compare Y. The load remains one byte because only A was widened. | `3D:FF36`, `3D:FF3A`, `3D:FF3C`, `02:D92C` |
| Type 2 direct page, $1D18 + $10 times slot | +$05 | 2 | Integer event X in pixels, also used for the horizontal camera-margin test even when the trigger compares Y. | `3D:FF3E`, `02:D58D`, `80:DF6B`, `80:DF72` |
| Type 2 direct page, $1D18 + $10 times slot | +$08 | 2 | Integer event Y in pixels, also used for the vertical camera-margin test even when the trigger compares X. | `3D:FF45`, `02:D59C`, `80:DF53`, `80:DF59` |
| Type 2 direct page, $1D18 + $10 times slot | +$0B | 1 | Packed event parameter. Bits 0 through 5 select a zero-based checkpoint. Bits 7 and 6 together select the accepted side. $00 requires player X > event X, $40 player Y > event Y, $80 player X <= event X and $C0 player Y <= event Y. Only the axis is cached. All packaged X3 rows have both high bits clear. | `3D:FF23`, `3D:FF25`, `3D:FF32`, `3D:FF34`, `3D:FF4F`, `3D:FF55`, `3D:FF57`, `80:DF65` |
| Type 2 direct page, $1D18 + $10 times slot | +$0C | 2 | Offset of the compact five-byte source row in bank $7E. Zero skips the external byte clear. The slot retains this link after retirement until reuse. | `02:D91B`, `02:D91D`, `02:D924`, `80:DF7C` |
| Type 2 direct page, $1D18 + $10 times slot | +$0E | 2 | Final word of the 16-byte record. Retirement clears it separately from the two words at +$00 and +$02. | `02:D92E` |
| Absolute low WRAM | $1FB5 | 1 | Current checkpoint selector. The handler compares the original byte only at initialization. On the accepted side it replaces the byte with the low six parameter bits. A later reload uses this number as a zero-based index. The handler itself performs no checkpoint-list bounds check. | `3D:FF27`, `3D:FF59`, `80:E603` |
| Absolute low WRAM | $09DD | 2 | Unsigned player integer X in pixels. The event X is the left operand of CMP. Subpixels do not affect the comparison. | `3D:FF40` |
| Absolute low WRAM | $09E0 | 2 | Unsigned player integer Y in pixels, tested against the event Y word. | `3D:FF47` |
| Absolute low WRAM | $1E5D | 2 | Horizontal camera origin, subtracted from event X before applying the retention margin. | `02:D58F` |
| Absolute low WRAM | $1E60 | 2 | Vertical camera origin, subtracted from event Y only after X passes the margin test. | `02:D59E`, `80:DE79` |
| Type 2 direct page, $1D18 + $10 times slot | +$0A | 1 | Event ID doubled in byte A to form a byte offset into the bank-relative word directory. ID $0B produces offset $16. | `80:DB69`, `80:DB8A`, `80:DF5F` |
| Program bank $80 | $F6CF | 70 | 35 consecutive little-endian two-byte entries, IDs $00 to $22. Both indexed calls use the program bank. Neither loop checks the ID against the directory length. | `80:DB6D`, `80:DB8E` |
| Absolute low WRAM | $1FAE | 1 | Separate stage selector. The reload resolver masks the low byte and doubles it for the stage row, without altering the checkpoint byte. | `80:E60D`, `80:E610`, `80:E613`, `80:DD84` |
| ROM data bank $06 | $A8E4 | 30 | Fifteen stage-row displacements, two bytes each. Each selected row in turn contains two-byte record displacements, also relative to $A8E4. The actual checkpoint records occupy 32 bytes each. Stage 10 selectors 2 and 3 resolve to $06:ADCC and $06:ADEC. The alternate stage 14 selectors 1 and 2 resolve to $06:AFCC and $06:AFEC. | `80:E615`, `80:E61D` |
| Absolute low WRAM | $1F2A | 1 | Zero selects the nonzero-status pass. Any nonzero value selects the sign-bit-filtered pass, skipping status $01. | `80:DA23`, `80:DA26` |
| Scanner D = $0000 | +$02 | 2 | Top Y of the admission band. For a horizontal camera entry this is camera Y minus 32 pixels, modulo 65536. | `80:DE80`, `80:DF0E`, `80:DF94` |
| Scanner D = $0000 | +$04 | 2 | Admission height, 288 pixels for horizontal entry. Comparison is unsigned and excludes the far edge. | `80:DE85`, `80:DF10`, `80:DF96` |
| Scanner D = $0000 | +$14 | 2 | Cursor into compact bank-$7E rows. Each row holds a status byte, a two-byte Y and a two-byte pointer into bank $3C. This cursor becomes the slot's rearm link. | `80:DF0B`, `80:DF1A`, `80:DF1E`, `80:DF27`, `80:DF4A`, `80:DF7A`, `80:DF88`, `80:DF91` |
| Scanner D = $0000 | +$18 | 2 | Source record offset in bank $3C. The low type nibble selects the pool. Y is at +$01, ID at +$03, parameter at +$04 and packed X at +$05 in each seven-byte record. | `80:DF29`, `80:DF34`, `80:DF50`, `80:DF5C`, `80:DF62`, `80:DF68`, `80:DF6E` |
| ROM data bank $3C | $CE4B | 30 | Fifteen reviewed stage entries of two bytes each through index $0E. A word gives the starting offset of its event stream in this same bank. The selection code does not bound the stage number. | `80:DD83`, `80:DD87`, `80:DD8B`, `80:DD8E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6E5` | `43 F7` | `80` | `80:F743` | `80:DB6D` | Type 2 selector $0B. The two-byte word lies at $F6CF + 2 * $0B in the program bank. The sign-filtered pass at $80:DB8E uses the same entry. |
| `80:F744` | `1D FF 3D` | encoded | `3D:FF1D` | `80:F743` | Long operand of the type 2 event $0B veneer, with the handler bank encoded explicitly. |
| `3D:FF2F` | `17 D9 02` | encoded | `02:D917` | `3D:FF2E` | Retire an equal or older checkpoint before testing the selected coordinate. |
| `3D:FF5D` | `17 D9 02` | encoded | `02:D917` | `3D:FF5C` | Retire immediately after delivering the checkpoint. |
| `3D:FF61` | `8A D5 02` | encoded | `02:D58A` | `3D:FF60` | Return the padded camera-window result in carry only for a direction mismatch. |
| `3D:FF67` | `17 D9 02` | encoded | `02:D917` | `3D:FF66` | Retire an untriggered slot that is outside the allowed camera margin. |
| `80:DA29` | `7E DB` | `80` | `80:DB7E` | `80:DA28` | Near call for the negative-status pass. |
| `80:DA2E` | `5D DB` | `80` | `80:DB5D` | `80:DA2D` | Near call for the ordinary pass. |
| `80:DE88` | `D3 DE` | `80` | `80:DED3` | `80:DE87` | Program-bank call to the column reader for the horizontal admission band. |
| `80:DF3C` | `32 D8 02` | encoded | `02:D832` | `80:DF3B` | Long call to allocate a slot using the doubled type index. |
| `02:D83B` | `8D D8` | `02` | `02:D88D` | `02:D834` | Type 2 entry at byte offset four of the bank-$02 pool table. |
| `3C:CE5F` | `F3 F1` | `3C` | `3C:F1F3` | `80:DD8B` | Decimal stage 10 stream, containing the same-X pair at $3C:F547 and $3C:F55C. |
| `3C:CE67` | `D2 FB` | `3C` | `3C:FBD2` | `80:DD8B` | Decimal stage 14 alternate stream. Its two point selectors match those in stage 11, but the checkpoint record directory is distinct. |
| `80:E5D2` | `01 E6` | `80` | `80:E601` | `80:E5D1` | Player placement resolves the currently stored point in the same program bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D58A

Check a padded 256 by 224 camera window with unsigned 16-bit subtraction and addition.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20          ; Switch only A to word width.
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Compute event X minus camera X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040        ; Bias by 64 pixels, modulo 65536.
02:D596  16   8   CMP #$0180        ; Accept a biased X below 384. Ordinary relative X ranges from -64 through +319.
02:D599  16   8   BCS $02:D5A8      ; If X is outside, retain carry set and skip the Y test.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Compute the analogous vertical displacement.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040        ; Bias Y by 64 pixels.
02:D5A5  16   8   CMP #$0160        ; Accept a biased Y below 352. Ordinary relative Y ranges from -64 through +287.
02:D5A8  16   8   SEP #$20          ; Return to byte A without disturbing comparison carry.
02:D5AA   8   8   RTL               ; Return carry clear only when both comparisons passed.
```

### 02:D832

Allocation table dispatch uses two bytes per type.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30          ; Keep both registers word-sized.
02:D834  16  16   JMP ($D837,X)     ; The program-bank word at $02:D83B selects the type 2 slot scan.
```

### 02:D88D

Type 2 allocation scans the same pool in ascending address order. A free record requires a zero word.

```asm
; Source    M   X   Instruction       Interpretation
02:D88D  16  16   REP #$30          ; Keep both A and indexes word-sized for the slot-status test.
02:D88F  16  16   LDX #$1D18        ; Start at the lowest type 2 slot.
02:D892  16  16   LDA $0000,X       ; Read +$00 and +$01 together. This also requires the checkpoint initialization byte to be zero.
02:D895  16  16   BEQ $02:D8C1      ; Select the first available record, with its address in X.
02:D897  16  16   TXA
02:D898  16  16   CLC
02:D899  16  16   ADC #$0010        ; Add $10 to reach the next slot.
02:D89C  16  16   TAX
02:D89D  16  16   CPX #$1E18        ; The upper limit $1E18 is exclusive.
02:D8A0  16  16   BCC $02:D892      ; Continue while a candidate remains.
02:D8A2  16  16   SEP #$20          ; Use byte A for the failure return.
02:D8A4   8  16   LDA #$01          ; Return one, making Z clear when the pool is full.
02:D8A6   8  16   RTL
```

### 02:D8C1

Shared successful allocation return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set byte A and force Z set without changing the successful word index in X.
02:D8C3   8  16   RTL               ; Return to the event reader.
```

### 02:D917

Clear the optional event bookkeeping byte, restore the data bank and reset the small slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20          ; Use byte A for the association clear.
02:D919   8   8   REP #$10          ; Use word indexes for the optional WRAM offset.
02:D91B   8  16   LDX $0C           ; Read the two-byte association from +$0C.
02:D91D   8  16   BEQ $02:D928      ; A zero offset skips the bank change and external clear.
02:D91F   8  16   PHB               ; Save the caller's data bank.
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select bank $7E using the pushed byte.
02:D924   8  16   STZ $0000,X       ; Clear exactly one byte at $7E:0000 plus X.
02:D927   8  16   PLB               ; Restore the saved data bank.
02:D928   8  16   REP #$20          ; Widen A to clear three words.
02:D92A  16  16   STZ $00           ; Clear +$00 and +$01, including the initialization byte.
02:D92C  16  16   STZ $02           ; Clear +$02 and +$03, including the cached axis.
02:D92E  16  16   STZ $0E           ; Clear +$0E and +$0F. Coordinates, parameter and association are untouched by these stores.
02:D930  16  16   SEP #$20          ; Restore byte A. Indexes remain 16-bit.
02:D932   8  16   RTL               ; Return directly to the veneer after the handler's long tail transfer.
```

### 3D:FF1D

One-time admission uses an unsigned checkpoint number and the current global selector.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF1D   8   8   LDA $01           ; Read the event's local initialization byte.
3D:FF1F   8   8   BNE $3D:FF38      ; A nonzero byte skips both the minimum-checkpoint comparison and the axis write.
3D:FF21   8   8   INC $01           ; Mark a fresh slot initialized before checking whether its checkpoint is already stale.
3D:FF23   8   8   LDA $0B
3D:FF25   8   8   AND #$3F          ; Keep only the six-bit checkpoint number.
3D:FF27   8   8   CMP $1FB5         ; Compare against the whole current byte without masking the existing value.
3D:FF2A   8   8   BEQ $3D:FF2E      ; An equal number is stale. Retire without testing the player's location.
3D:FF2C   8   8   BCS $3D:FF32      ; After equality was excluded, carry set means strictly greater. A smaller unsigned candidate falls through to the same retirement tail.
3D:FF2E   8   8   JML $02D917       ; Transfer to the retirement helper without another return address.
```

### 3D:FF32

Cache only the axis selector and fall through to the initial comparison.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF32   8   8   LDA $0B           ; Read the original packed parameter again.
3D:FF34   8   8   AND #$40          ; Keep bit 6 in its original position.
3D:FF36   8   8   STA $02           ; Store $00 for X or $40 for Y. No separate direction latch is written.
```

### 3D:FF38

Compare the event X with the player's integer X, using word A and byte X.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF38   8   8   REP #$20          ; Switch A to 16 bits without widening the indexes.
3D:FF3A  16   8   LDX $02           ; Read the cached axis as a single byte.
3D:FF3C  16   8   BNE $3D:FF45      ; Any nonzero value selects Y. New slots can store only $00 or $40.
3D:FF3E  16   8   LDA $05           ; Use the integer event X word.
3D:FF40  16   8   CMP $09DD         ; Carry is set when event X is greater than or equal to player X, unsigned.
3D:FF43  16   8   BRA $3D:FF4A      ; Keep the comparison flags and join the common direction test.
```

### 3D:FF45

Compare the event Y with the player's integer Y using the same operand order.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF45  16   8   LDA $08           ; Read the integer event Y word.
3D:FF47  16   8   CMP $09E0         ; Carry is set when event Y is greater than or equal to player Y.
```

### 3D:FF4A

Convert the comparison carry to a direction bit, update the checkpoint on a match and retire.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF4A  16   8   SEP #$20          ; Restore byte A without changing carry.
3D:FF4C   8   8   LDA #$00          ; Zero A while preserving the coordinate comparison carry.
3D:FF4E   8   8   ROR A             ; Rotate carry into bit 7. Equality puts $80 in A.
3D:FF4F   8   8   EOR $0B           ; XOR with the original event parameter.
3D:FF51   8   8   AND #$80          ; Discard all but the direction mismatch bit.
3D:FF53   8   8   BNE $3D:FF60      ; Mismatch waits or retires according to camera bounds. A match bypasses that check.
3D:FF55   8   8   LDA $0B
3D:FF57   8   8   AND #$3F          ; Read the six-bit checkpoint number anew. There is no second comparison with $1FB5.
3D:FF59   8   8   STA $1FB5         ; Replace the global checkpoint byte. The handler does not reload stage data here.
3D:FF5C   8   8   JML $02D917       ; Retire on this update after writing the checkpoint.
```

### 3D:FF60

On the wrong side of the threshold, keep the event only within the padded camera window.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF60   8   8   JSL $02D58A       ; Test both integer event coordinates against the camera, regardless of the selected axis.
3D:FF64   8   8   BCC $3D:FF6A      ; Carry clear retains the initialized event.
3D:FF66   8   8   JML $02D917       ; Carry set releases the event without changing the checkpoint.
```

### 3D:FF6A

Wait with the cached axis and initial comparison already consumed.

```asm
; Source    M   X   Instruction       Interpretation
3D:FF6A   8   8   RTL               ; Return to $80:F747 without clearing the slot.
```

### 80:DA23

The type 2 pass is selected by the low WRAM byte $1F2A.

```asm
; Source    M   X   Instruction       Interpretation
80:DA23   8   8   LDX $1F2A         ; Read the pass selector using the byte indexes left by the preceding object loop.
80:DA26   8   8   BEQ $80:DA2D      ; Zero selects the normal nonzero-status scan.
80:DA28   8   8   JSR $DB7E         ; Any nonzero selector restricts dispatch to negative status bytes.
80:DA2B   8   8   BRA $80:DA30      ; Rejoin after exactly one of the two type 2 scans.
```

### 80:DA2D

Ordinary type 2 update.

```asm
; Source    M   X   Instruction       Interpretation
80:DA2D   8   8   JSR $DB5D         ; Scan every nonzero type 2 slot, including newly claimed status $01.
```

### 80:DB5D

Type 2 slot pass for any nonzero status. The loop advances the direct page through 16 records.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5D   8   8   REP #$20          ; Force word A for the first slot address. The first SEP normalizes both register widths before reading any slot.
80:DB5F  16   8   LDA #$1D18        ; Begin at $1D18.
80:DB62  16   8   TCD               ; Set the direct-page base from A for each iteration.
80:DB63  16   8   SEP #$30          ; Select byte A, X and Y before reading status and ID.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; Skip a zero status byte.
80:DB69   8   8   LDA $0A           ; Load the type 2 event ID.
80:DB6B   8   8   ASL A             ; Multiply by two in byte A. ID $0B becomes byte offset $16.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; Call through the program-bank word at $F6CF plus X. ID $0B selects $F743.
80:DB70   8   8   REP #$21          ; Set word A and clear carry for the slot step. Index width can be eight or sixteen after the handler. It is unused until the next SEP.
80:DB72  16   8   TDC               ; Recover the current slot from D without depending on the callee's X.
80:DB73  16   8   ADC #$0010        ; Advance by 16 bytes.
80:DB76  16   8   CMP #$1E18
80:DB79  16   8   BCC $80:DB62      ; Repeat below $1E18, the exclusive pool end.
80:DB7B  16   8   SEP #$30          ; Restore byte register widths on completion.
80:DB7D   8   8   RTS
```

### 80:DB7E

Alternate type 2 slot pass. Only records with a negative status byte are dispatched.

```asm
; Source    M   X   Instruction       Interpretation
80:DB7E   8   8   REP #$20          ; Prepare word A for slot addressing.
80:DB80  16   8   LDA #$1D18        ; Begin at the same pool address.
80:DB83  16   8   TCD               ; Set direct page to the current slot.
80:DB84  16   8   SEP #$30          ; Select byte widths before the sign and ID tests.
80:DB86   8   8   LDA $00
80:DB88   8   8   BPL $80:DB91      ; Skip status $00 through $7F. A newly claimed status of $01 fails this pass.
80:DB8A   8   8   LDA $0A           ; Read the same slot ID.
80:DB8C   8   8   ASL A             ; Multiply by two to select a word.
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; Use the same bank-relative call directory as the ordinary pass.
80:DB91   8   8   REP #$21          ; Prepare the address increment independently of the returned carry. Index width is unused before SEP.
80:DB93  16   8   TDC
80:DB94  16   8   ADC #$0010        ; Advance by the same 16-byte stride.
80:DB97  16   8   CMP #$1E18
80:DB9A  16   8   BCC $80:DB83      ; Repeat for slots below $1E18.
80:DB9C  16   8   SEP #$30          ; Leave byte A and indexes.
80:DB9E   8   8   RTS
```

### 80:DD7E

Select the original bank-$3C stream for a stage. SEP establishes byte registers regardless of the incoming index width.

```asm
; Source    M   X   Instruction       Interpretation
80:DD7E  16   8   SEP #$30          ; Set byte A and byte indexes before reading the stage.
80:DD80   8   8   LDA #$3C
80:DD82   8   8   PHA
80:DD83   8   8   PLB               ; Load $3C as the source data bank.
80:DD84   8   8   LDA $1FAE         ; Read the decimal stage index.
80:DD87   8   8   ASL A             ; Multiply by two for the little-endian pointer entry.
80:DD88   8   8   TAX
80:DD89   8   8   REP #$20          ; Read the selected word with byte X.
80:DD8B  16   8   LDA $CE4B,X       ; Load from $3C:CE4B plus twice the stage. Decimal stage 10 uses $3C:CE5F.
80:DD8E  16   8   STA $10           ; Save the low word of the bank-$3C source stream.
```

### 80:DE79

Horizontal camera movement enters one selected column with a 288-pixel admission band.

```asm
; Source    M   X   Instruction       Interpretation
80:DE79  16  16   LDA $1E60         ; Use the current camera Y for the band.
80:DE7C  16  16   SEC
80:DE7D  16  16   SBC #$0020        ; Set its upper coordinate to camera Y minus 32.
80:DE80  16  16   STA $02           ; Write the inclusive top to scanner scratch.
80:DE82  16  16   LDA #$0120
80:DE85  16  16   STA $04           ; Write height $0120. Admissible Y is camera Y minus 32 through camera Y plus 255 before wrapping.
80:DE87  16  16   JSR $DED3         ; Read the chosen 32-pixel column. This admission band differs from the later event-retention test.
```

### 80:DF0B

Entry band test in the column reader. The directory supplies a five-byte row cursor with Y equal to one.

```asm
; Source    M   X   Instruction       Interpretation
80:DF0B  16  16   LDA ($14),Y       ; Read the source row's cached vertical position.
80:DF0D  16  16   SEC
80:DF0E  16  16   SBC $02           ; Subtract the admission band top as an unsigned word.
80:DF10  16  16   CMP $04
80:DF12  16  16   BCC $80:DF1E      ; Values strictly below the band height reach the availability test.
80:DF14  16  16   LDA $14
80:DF16  16  16   CLC
80:DF17  16  16   ADC #$0005        ; Skip five bytes after a missed leading row.
80:DF1A  16  16   STA $14           ; Keep the advanced row pointer.
80:DF1C  16  16   BRA $80:DF04      ; Retry the column end check.
```

### 80:DF1E

A free source row leads to a seven-byte bank-$3C event record and a type-specific slot request.

```asm
; Source    M   X   Instruction       Interpretation
80:DF1E  16  16   LDA ($14)
80:DF20  16  16   AND #$00FF        ; Only the marker at row +$00 determines availability.
80:DF23  16  16   BNE $80:DF82      ; Already claimed rows bypass allocation.
80:DF25  16  16   INY
80:DF26  16  16   INY
80:DF27  16  16   LDA ($14),Y       ; Read the source pointer from row +$03.
80:DF29  16  16   STA $18           ; Store the low word in scanner scratch with direct page zero.
80:DF2B  16  16   PHB               ; Save the source-row data bank.
80:DF2C  16  16   SEP #$20
80:DF2E   8  16   LDA #$3C
80:DF30   8  16   PHA
80:DF31   8  16   PLB               ; Select bank $3C for the seven-byte source record and low WRAM mirrors.
80:DF32   8  16   REP #$20          ; Select word A again before reading the source type.
80:DF34  16  16   LDA ($18)
80:DF36  16  16   AND #$000F        ; Keep the type nibble from the low source byte.
80:DF39  16  16   ASL A             ; Double type 2 to obtain byte offset four.
80:DF3A  16  16   TAX
80:DF3B  16  16   JSL $02D832       ; Call the pool dispatcher with word registers. A returns as a byte and Z reports allocation success.
```

### 80:DF3F

On successful allocation, claim the source row and copy the parameter and integer coordinates into the type 2 slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DF3F   8  16   BNE $80:DF7F      ; A full pool returns Z clear. Skip all writes and restore the previous bank.
80:DF41   8  16   SEP #$20
80:DF43   8  16   PHB               ; Save the source data bank.
80:DF44   8  16   LDA #$7E
80:DF46   8  16   PHA
80:DF47   8  16   PLB               ; Switch to $7E for the claim.
80:DF48   8  16   LDA #$01
80:DF4A   8  16   STA ($14)         ; Mark the compact source row $01.
80:DF4C   8  16   PLB               ; Restore $3C to read the original record.
80:DF4D   8  16   LDY #$0001        ; Skip the type byte using word Y.
80:DF50   8  16   LDA ($18),Y
80:DF52   8  16   INY
80:DF53   8  16   STA $0008,X       ; Write the low byte of event Y.
80:DF56   8  16   LDA ($18),Y
80:DF58   8  16   INY
80:DF59   8  16   STA $0009,X       ; Complete the integer Y word.
80:DF5C   8  16   LDA ($18),Y
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Store event ID $0B for checkpoint records.
80:DF62   8  16   LDA ($18),Y
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X       ; Copy the entire parameter, retaining both high bits.
80:DF68   8  16   LDA ($18),Y
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X       ; Store the low byte of event X.
80:DF6E   8  16   LDA ($18),Y
80:DF70   8  16   AND #$1F          ; Keep five X high bits and discard the column terminator and other packed flags.
80:DF72   8  16   STA $0006,X       ; Complete the 13-bit X coordinate.
80:DF75   8  16   INC $0000,X       ; Increment only the first byte of the formerly free word. Status is now one and +$01 stays zero.
80:DF78   8  16   REP #$20          ; Widen A for the association word.
80:DF7A  16  16   LDA $14
80:DF7C  16  16   STA $000C,X       ; Link the slot to the compact $7E row offset, independently of the ROM source offset.
80:DF7F  16  16   REP #$20          ; Normalize A after the two allocation outcomes.
80:DF81  16  16   PLB               ; Restore the compact-directory data bank.
```

### 80:DF82

After the first in-band row, visit consecutive rows only while Y stays inside the same admission band.

```asm
; Source    M   X   Instruction       Interpretation
80:DF82  16  16   LDA $14
80:DF84  16  16   CLC
80:DF85  16  16   ADC #$0005        ; Add the compact five-byte row stride.
80:DF88  16  16   STA $14           ; Update the candidate cursor.
80:DF8A  16  16   CMP $10
80:DF8C  16  16   BEQ $80:DF9D      ; Stop at the column's exclusive end.
80:DF8E  16  16   LDY #$0001        ; Select the Y word at row offset one.
80:DF91  16  16   LDA ($14),Y
80:DF93  16  16   SEC
80:DF94  16  16   SBC $02           ; Measure Y relative to the admission top.
80:DF96  16  16   CMP $04
80:DF98  16  16   BCS $80:DF9D      ; The first out-of-band row ends this contiguous run.
80:DF9A  16  16   JMP $DF1E         ; Try the next eligible row in source order.
```

### 80:DF9D

Complete the column reader.

```asm
; Source    M   X   Instruction       Interpretation
80:DF9D  16  16   PLB               ; Restore the caller's data bank.
80:DF9E  16  16   RTS               ; Return to the camera scan.
```

### 80:E5CC

The later player placement path consumes a checkpoint independently of the event handler.

```asm
; Source    M   X   Instruction       Interpretation
80:E5CC   8   8   PHP               ; Save caller status. The following masks establish the actual lookup widths.
80:E5CD   8   8   SEP #$20          ; Select byte A.
80:E5CF   8   8   REP #$10          ; Select word indexes.
80:E5D1   8  16   JSR $E601         ; Resolve the stage and checkpoint into the record displacement in X.
```

### 80:E601

Separate reload resolver, called with word indexes. This explains the global byte's later use without implying an immediate reload by the event.

```asm
; Source    M   X   Instruction       Interpretation
80:E601   8  16   REP #$20          ; Read the checkpoint and stage as words, masking each down to its low byte.
80:E603  16  16   LDA $1FB5         ; Read the global checkpoint previously selected by an event or another writer.
80:E606  16  16   AND #$00FF
80:E609  16  16   ASL A             ; Double the zero-based checkpoint for the two-byte row entry.
80:E60A  16  16   STA $0000         ; Save the row-relative index in scratch.
80:E60D  16  16   LDA $1FAE         ; Read the stage selector.
80:E610  16  16   AND #$00FF
80:E613  16  16   ASL A             ; Double its low byte for the first directory lookup.
80:E614  16  16   TAX
80:E615  16  16   LDA $A8E4,X       ; Fetch the stage-row displacement from the $06:A8E4 table.
80:E618  16  16   CLC
80:E619  16  16   ADC $0000         ; Add the saved checkpoint index to the row displacement.
80:E61C  16  16   TAX
80:E61D  16  16   LDA $A8E4,X       ; Read the record displacement from the same base plus that sum.
80:E620  16  16   TAX               ; Return this displacement in X. The caller accesses each field relative to the record base $A8E4 plus X.
80:E621  16  16   SEP #$20          ; Restore byte A and keep word indexes.
80:E623   8  16   RTS
```

### 80:F743

Type 2 event $0B veneer. The return instruction uses no width-dependent operand. Widths shown for RTS follow the waiting path.

```asm
; Source    M   X   Instruction       Interpretation
80:F743   8   8   JSL $3DFF1D       ; Call the checkpoint handler with the event in direct page and byte A, X and Y.
80:F747   8   8   RTS               ; Return to the indexed dispatcher. A surviving slot returns with byte indexes. The retirement service leaves word indexes.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `docs/parity/native-code/x3/x3-proximity.md`
- `tools/parity/test_native_event_handlers.py`
- `XSharp/Engine/Entities/Triggers/CheckpointTriggerOnce.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Tests/StreamedCheckpointTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`

## Open questions

- Static review of the pinned ROM, source inventory and package records. No emulator or engine run. The other three direction encodings are implemented by this routine but absent from these 28 X3 placements.
- The reset of a nonzero link makes the source bookkeeping byte available again. A future admission still depends on the event scanner, camera position, available slots and source flags. No immediate respawn is implied.
- CheckpointTriggerOnce.OnThink rechecks progression on each active update. The ROM compares only on initialization. Decimal stage 10 is a specific ordering case. Rows at $3C:F547 and $3C:F55C share X=5504 and appear in the order 3 at Y=1664 and 2 at Y=1920. If both already waited and the point 3 slot ran before the point 2 slot, the final write could select 2. If both first ran past the threshold, the second initialization would instead reject 2. This conditional result does not establish simultaneous admission in an actual playthrough.
- The exporter writes trigger_checkpoint at the source position. The level loader matches that position and the low six bits to recover CheckpointActivation. Unmatched authored triggers retain touch behavior. The code comparison concerns the streamed native route only.
- For that pair, the horizontal entry band could include both at camera Y=1665 through 1696. The retention window could contain both at Y=1633 through 1728. The two exported checkpoint cameras have Y=1536 and 1792. Whether the live camera, player and available slots meet the simultaneous-wait conditions remains open.
