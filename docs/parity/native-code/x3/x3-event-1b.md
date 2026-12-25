# X3 — One-shot map patch with a selectable origin

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 event $1B uses the sign of slot +$0B to choose a patch relative to the slot coordinates or to zero. The selector comes from +$0C, doubled at byte width. The patch interpreter selects a stage-local record in bank $05, writes map words before testing the camera window and conditionally prepares display updates. Both branches retire the event directly without rearming its source marker. None of the 673 type 2 rows in the 15 inventoried X3 streams place $1B. A separate constructor at $39:C0A0 can create such a slot, but its caller and gameplay reachability are unresolved.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct-page slot | +$00 | 2 | Low byte enables the normal pass when nonzero. Allocation requires the whole word to be zero. The constructor increments the low byte and retirement clears both. | `80:DB65`, `02:D892`, `39:C0A6`, `02:D92A` |
| Type 2 direct-page slot | +$05 | 2 | Integer X in pixels. Copied from scratch by the constructor and used only for the relative-origin branch. | `39:C079`, `39:C0BF` |
| Type 2 direct-page slot | +$08 | 2 | Integer Y in pixels. The high parameter bit suppresses the slot origin on both axes. | `39:C07E`, `39:C0C5` |
| Type 2 direct-page slot | +$0A | 1 | Event ID $1B, doubled to select a word at byte offset $36 in the bank $80 directory. | `39:C0AB`, `80:DB69`, `80:DB6B` |
| Type 2 direct-page slot | +$0B | 1 | Mode copied from absolute scratch $0000. Bit 7 clear uses slot coordinates. Bit 7 set clears the origin. Bits 0 through 6 do not enter this branch or the script selector. | `39:C0AE`, `39:C0B1`, `39:C073`, `39:C075` |
| Type 2 direct-page slot | +$0C | 1 | Patch selector from absolute scratch $0001 on the constructor route. The generic loader stores a two-byte source marker pointer here. This event consumes only the low byte. | `39:C0B4`, `39:C0B7`, `80:DF7C`, `39:C085`, `39:C091`, `02:C418` |
| Absolute work RAM | $002C | 4 | Little-endian X and Y origin words at $002C and $002E. Added to each run's corresponding displacement modulo 65536. | `39:C07B`, `39:C080`, `02:C403`, `02:C409`, `02:C496`, `02:C49F` |
| Absolute work RAM | $1FAE | 1 | Stage index widened and doubled to address relative word offsets beginning at $05:E739. The first offset is $001C, leaving space for fourteen stage entries. | `02:C426`, `02:C429`, `02:C42C`, `02:C42F` |
| Interpreter direct page $0000 | +$20 | 2 | Bank $05 script pointer from a second lookup at $E739 plus stage offset plus twice the low seven selector bits. The first pointer table word at $05:E755 resolves to $05:E7EC. | `02:C433`, `02:C436`, `02:C447` |
| Patch script in bank $05 | +$00 | 1 | Layer flag. A set low bit uses scene table $7E:E800 and zero map displacement. A clear low bit selects $7E:EC00 with displacement $7E00. Runs begin at +1. | `02:C44E`, `02:C44F`, `02:C45D`, `02:C462`, `04:BF26`, `04:BF32` |
| Seven-byte run | +$00 | 1 | Control byte. Low seven bits zero terminate. Bits 1 through 6 select the map count, bit 0 chooses Y when set and X when clear. Mask $81 is copied to both display headers. | `02:C475`, `02:C47A`, `02:C47B`, `02:C488`, `02:C48F`, `02:C66A`, `02:C66C` |
| Seven-byte run | +$01 | 4 | Two little-endian X and Y displacements in pixels at +1 and +3, added to the chosen origin before stepping by 16 pixels along one axis. | `02:C493`, `02:C496`, `02:C49C`, `02:C49F`, `02:C4D6` |
| Seven-byte run | +$05 | 2 | Byte offset from script start to the first replacement map word. Source stride is two bytes and the descriptor stride is seven bytes. | `02:C4A5`, `02:C4A8`, `02:C4AA`, `02:C4C2`, `02:C4CB`, `02:C4CD` |
| Interpreter direct page $0000 | +$28 | 2 | Layer addition to the scene-relative map address. A 16-bit index selects a word relative to $7E:2800. The map write precedes display-window filtering. | `02:C460`, `02:C4BF`, `02:C4C4`, `02:C4C8` |
| Absolute work RAM | $1FE4 | 2 | Number of accepted cells for a run or split segment. The adjacent word $1FE6 latches the first accepted address. | `02:C467`, `02:C46A`, `02:C4F6`, `02:C4FE`, `02:C57C`, `02:C6BA` |
| Absolute work RAM | $00A6 | 2 | Queue cursor relative to $7E:F000. The next record pair starts at the masked offset. This update alone does not establish display timing. | `02:C643`, `02:C646`, `02:C64A`, `02:C6C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F705` | `84 F7` | `80` | `80:F784` | `80:DB6D` | Directory word for $1B at $80:F6CF plus two times $1B. The second pass at $80:DB8E uses the same directory. |
| `80:F785` | `73 C0 39` | encoded | `39:C073` | `80:F784` | Long operand of the event veneer, followed by RTS. |
| `39:C088` | `11 C4 02` | encoded | `02:C411` | `39:C087` | Patch service retaining the slot coordinates. |
| `39:C08E` | `28 D9 02` | encoded | `02:D928` | `39:C08D` | Direct retirement after the relative-origin patch. |
| `39:C094` | `00 C4 02` | encoded | `02:C400` | `39:C093` | Patch service resetting the origin to zero. |
| `39:C09A` | `28 D9 02` | encoded | `02:D928` | `39:C099` | Direct retirement after the zero-origin patch. |
| `39:C0A1` | `8D D8 02` | encoded | `02:D88D` | `39:C0A0` | Separate constructor calls the type 2 allocator. |
| `05:E755` | `EC E7` | `05` | `05:E7EC` | `02:C433` | A concrete foreground example. Stage zero has relative index $001C, so selector zero reads the word at $05:E755. DB is $05. |
| `05:E7A7` | `1C ED` | `05` | `05:ED1C` | `02:C433` | Second-layer example. Stage seven has index $005E. Selector eight adds $10, locating its word at $05:E7A7 in DB=$05. |
| `04:BF1C` | `2F BF` | `04` | `04:BF2F` | `04:BF1B` | First layer scene directory setup. |
| `04:BF20` | `23 BF` | `04` | `04:BF23` | `04:BF1F` | Second layer scene directory setup. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Run the display test after each unconditional map write. |
| `02:C4E6` | `5A C5` | `02` | `02:C55A` | `02:C4E5` | Queue only when at least one map cell passed the window test. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | Long call to the first-layer address calculation. |
| `02:C4BA` | `1F BF 04` | encoded | `04:BF1F` | `02:C4B9` | Long call to the second-layer address calculation. |
| `02:C4F0` | `09 C5` | `02` | `02:C509` | `02:C4EF` | Check the selected camera's display window. |
| `02:C506` | `19 C7` | `02` | `02:C719` | `02:C505` | Compute the first accepted destination. |
| `02:C56D` | `43 C6` | `02` | `02:C643` | `02:C56C` | Construct display records for the second segment of a split run. |
| `02:C580` | `43 C6` | `02` | `02:C643` | `02:C57F` | Construct display records for the saved first segment or an unsplit run. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB63

The regular type 2 pass dispatches active slots with byte A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:DB63   8   8   SEP #$30          ; Select byte widths after D has been set to the current $10-byte slot.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; An inactive slot skips the call.
80:DB69   8   8   LDA $0A
80:DB6B   8   8   ASL A             ; Double the event ID to index the 35-word directory.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; For $1B, $F6CF plus $36 reads the word at $80:F705 in the program bank.
```

### 80:F784

Only veneer associated with event $1B in the X3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F784   8   8   JSL $39C073       ; Enter bank $39 with D still pointing at the event slot.
80:F788   8   8   RTS               ; The long return from the retirement helper lands here. Return to the scheduler.
```

### 39:C073

Use a slot-relative origin when the parameter has bit 7 clear.

```asm
; Source    M   X   Instruction       Interpretation
39:C073   8   8   LDA $0B           ; Load the parameter as a byte. Only its sign is tested here.
39:C075   8   8   BMI $39:C091      ; Bit 7 selects the zero-origin service.
39:C077   8   8   REP #$20          ; Widen A for the two integer positions.
39:C079  16   8   LDA $05
39:C07B  16   8   STA $002C         ; Copy slot +$05 to absolute scratch $002C.
39:C07E  16   8   LDA $08
39:C080  16   8   STA $002E         ; Copy slot +$08 to absolute scratch $002E.
39:C083  16   8   SEP #$20          ; Restore byte A before reading the selector.
39:C085   8   8   LDA $0C           ; Take only the low byte at +$0C.
39:C087   8   8   JSL $02C411       ; Call the patch writer that retains both supplied offsets.
39:C08B   8   8   LDA $01           ; The patch service restores D and P. Load +$01 without testing its value.
39:C08D   8   8   JML $02D928       ; Tail-call retirement, skipping source marker rearming.
```

### 39:C091

Use the same selector relative to the coordinate origin.

```asm
; Source    M   X   Instruction       Interpretation
39:C091   8   8   LDA $0C           ; Read slot +$0C at byte width.
39:C093   8   8   JSL $02C400       ; Clear both origin words in the service before applying the selected patch.
39:C097   8   8   LDA $01           ; The returned status again selects byte A.
39:C099   8   8   JML $02D928       ; Retire through the same direct cleanup entry.
```

### 02:D928

Clear the slot without writing through its marker pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Widen A to clear word pairs.
02:D92A  16   8   STZ $00           ; Clear +$00 and +$01, freeing the slot for the word-based search.
02:D92C  16   8   STZ $02           ; Clear +$02 and +$03.
02:D92E  16   8   STZ $0E           ; Clear +$0E and +$0F. Coordinates and +$0A through +$0D are untouched.
02:D930  16   8   SEP #$20          ; Return with byte A.
02:D932   8   8   RTL               ; Resume the veneer at $80:F788.
```

### 80:DF75

Contrast the normal camera-stream loader's use of the same slot field.

```asm
; Source    M   X   Instruction       Interpretation
80:DF75   8  16   INC $0000,X       ; Activate the selected slot using the allocator's 16-bit X.
80:DF78   8  16   REP #$20          ; Widen A before copying the marker reference.
80:DF7A  16  16   LDA $14           ; Read the stream marker pointer from direct-page scratch.
80:DF7C  16  16   STA $000C,X       ; Store both pointer bytes at +$0C. The $1B handler would read the low one.
```

### 39:C0A0

Separate constructor with an unconfirmed caller. Neither handler exit falls through here.

```asm
; Source    M   X   Instruction       Interpretation
39:C0A0   8   8   JSL $02D88D       ; The allocator forces word A and indexes itself. Its return fixes M8 and X16 on both outcomes.
```

### 39:C0A4

Populate the allocated slot from absolute scratch, including an explicit selector byte.

```asm
; Source    M   X   Instruction       Interpretation
39:C0A4   8  16   BNE $39:C0C8      ; On exhaustion skip all record writes.
39:C0A6   8  16   INC $0000,X       ; Increment the zero header's low byte to one.
39:C0A9   8  16   LDA #$1B
39:C0AB   8  16   STA $000A,X       ; Set the type 2 event ID to $1B.
39:C0AE   8  16   LDA $0000         ; Read the origin-mode byte from $0000.
39:C0B1   8  16   STA $000B,X       ; Store the mode at +$0B.
39:C0B4   8  16   LDA $0001         ; Read the selector from $0001.
39:C0B7   8  16   STA $000C,X       ; Write one byte at +$0C, leaving +$0D unchanged.
39:C0BA   8  16   REP #$20          ; Copy coordinate words using the 16-bit slot offset in X.
39:C0BC  16  16   LDA $002C
39:C0BF  16  16   STA $0005,X       ; Copy absolute $002C into slot +$05.
39:C0C2  16  16   LDA $002E
39:C0C5  16  16   STA $0008,X       ; Copy absolute $002E into slot +$08.
39:C0C8  16  16   SEP #$30          ; Both exits set A and indexes to byte widths.
39:C0CA   8   8   RTL
```

### 02:D88D

Search sixteen type 2 records in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
02:D88D   8   8   REP #$30          ; Force word accumulator and indexes independently of constructor entry flags.
02:D88F  16  16   LDX #$1D18        ; Begin at $1D18.
02:D892  16  16   LDA $0000,X
02:D895  16  16   BEQ $02:D8C1      ; The entire first word must be zero for a free slot.
02:D897  16  16   TXA
02:D898  16  16   CLC
02:D899  16  16   ADC #$0010        ; Advance by $10 bytes.
02:D89C  16  16   TAX
02:D89D  16  16   CPX #$1E18
02:D8A0  16  16   BCC $02:D892      ; Continue below the exclusive limit $1E18.
02:D8A2  16  16   SEP #$20          ; Narrow only A on failure.
02:D8A4   8  16   LDA #$01          ; Return one with Z clear to suppress construction.
02:D8A6   8  16   RTL
```

### 02:D8C1

Return the available slot offset in the 16-bit index.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z while leaving X wide.
02:D8C3   8  16   RTL
```

### 02:C400

Zero-origin entry from the negative parameter path.

```asm
; Source    M   X   Instruction       Interpretation
02:C400   8   8   PHP               ; Save the caller's status for the shared return.
02:C401   8   8   SEP #$30          ; Normalize A and indexes to byte widths.
02:C403   8   8   STZ $002C         ; Clear both bytes of X origin.
02:C406   8   8   STZ $002D
02:C409   8   8   STZ $002E         ; Clear both bytes of Y origin.
02:C40C   8   8   STZ $002F
02:C40F   8   8   BRA $02:C414      ; Skip the other entry's PHP and join at the selector conversion.
```

### 02:C411

Preserve the supplied coordinates and select the stage-local script.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Save the event caller's status.
02:C412   8   8   SEP #$30          ; Normalize widths without clearing the origin scratch.
02:C414   8   8   XBA               ; Clear the hidden high byte with XBA, zero and XBA.
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the selector in byte mode. Inputs differing only in bit 7 alias.
02:C419   8   8   TAY               ; Retain the even byte offset in Y.
02:C41A   8   8   PHD               ; Save the event direct page and the data bank.
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Switch DB to $05 for the stage and script pointer tables.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Set D to zero so direct-page operands now address global scratch.
02:C424   8   8   REP #$31          ; Use word accumulator and indexes, and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Retain the stage byte only.
02:C42C  16  16   ASL A             ; Double the stage. Its zero extension guarantees carry clear for the addition below.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the per-stage relative index from $05:E739 to the doubled selector.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read the resulting little-endian bank $05 script pointer. No range comparison occurs.
02:C436  16  16   STA $20           ; Install the script address in scratch.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Default the display destination base to $5000.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Copy the first layer's descriptor base.
02:C444  16  16   LDX #$0000        ; Default the map displacement to zero.
02:C447  16  16   LDA ($20)         ; Read the first word, which includes the layer byte and first control byte.
02:C449  16  16   BNE $02:C44E      ; Any nonzero word reaches the layer test.
02:C44B  16  16   JMP $C4EB         ; An entirely zero word exits before parsing runs.
```

### 02:C44E

Choose the layer from the low bit of the header.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A             ; Move header bit zero to carry.
02:C44F  16  16   BCS $02:C460      ; Odd headers keep the default foreground parameters.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2         ; Even headers select base $5800.
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE         ; Use the second descriptor base.
02:C45D  16  16   LDX #$7E00        ; Use $7E00 as an additional byte displacement within the work RAM map region.
02:C460  16  16   STX $28           ; Save the layer displacement for each map write.
02:C462  16  16   LDY #$0001        ; The first seven-byte run starts one byte past the script header.
```

### 02:C465

Decode a run, form its origin and source pointer, and enter the foreground address helper.

```asm
; Source    M   X   Instruction       Interpretation
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Reset the first-visible-cell latch and accepted count for each run.
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020        ; Default to a second output address $20 words away.
02:C470  16  16   STZ $1FEA         ; Select the X coordinate by default.
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Ignore bit 7 for termination and count.
02:C478  16  16   BEQ $02:C4EB      ; Stop if the low seven bits are zero.
02:C47A  16  16   LSR A             ; Bits 1 through 6 form the map count, with direction in carry.
02:C47B  16  16   BCC $02:C486      ; A clear direction bit steps horizontally.
02:C47D  16  16   LDX #$0001        ; Vertical runs use an output address difference of one.
02:C480  16  16   INC $1FEA         ; Two word increments select scratch +$02, the Y coordinate.
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08           ; Store the second output address difference.
02:C488  16  16   STA $0A           ; Save the remaining map count.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Carry control bits 7 and 0 into the eventual display records.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add the X origin to the run's 16-bit X displacement.
02:C498  16  16   STA $00           ; Store the resulting world X modulo $10000.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; Repeat for Y.
02:C4A1  16  16   STA $02           ; Store the current world Y.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; The offset at run +5 is relative to the script start.
02:C4AA  16  16   STA $24           ; Save the bank $05 source word address.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY               ; Preserve the next run offset while calculating each map position.
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; The second layer uses a different scene table.
02:C4B3  16  16   JSL $04BF1B       ; Resolve the first layer's byte displacement.
02:C4B7  16  16   BRA $02:C4BD      ; Join the common map store.
```

### 02:C4B9

Second-layer address lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:C4B9  16  16   JSL $04BF1F       ; Calculate a byte displacement using the second scene directory.
```

### 02:C4BD

Write every map word and track the subset requiring display updates.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Restore the offset of the next seven-byte run.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add the layer displacement in word arithmetic.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read one replacement map word through DB=$05.
02:C4C4  16  16   STA $7E2800,X     ; Write the map word to $7E:2800 plus the 16-bit index before camera checks.
02:C4C8  16  16   JSR $C4EF         ; Test the display window and remember the first accepted source.
02:C4CB  16  16   INC $24           ; Advance the source pointer by two bytes.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Select $00 for X or $02 for Y.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Advance by one 16-pixel map cell.
02:C4D9  16  16   STA $00,X         ; Update the selected coordinate.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; Consume one map word.
02:C4DE  16  16   BNE $02:C4AE      ; Repeat for the remainder of this run.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; If no cell qualified, continue without any display request.
02:C4E5  16  16   JSR $C55A         ; Schedule the accepted portion and handle destination boundaries.
02:C4E8  16  16   JMP $C467         ; The saved Y offset already points to the next run.
```

### 02:C4EB

Common script return restores the event context.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore the caller's DB.
02:C4EC  16  16   PLD               ; Restore the event slot direct page.
02:C4ED  16  16   PLP               ; Restore the caller's M8 and X8 flags on both event routes.
```

### 02:C4EE

Resume the caller after applying the patch.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Return to $39:C08B or $39:C097 with byte widths.
```

### 04:BF1B

First-layer address entry.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1B  16  16   JSR $BF2F         ; Use the scene-index directory in $7E:E800.
04:BF1E  16  16   RTL
```

### 04:BF1F

Second-layer address entry.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1F  16  16   JSR $BF23         ; Use the scene-index directory in $7E:EC00.
04:BF22  16  16   RTL
```

### 04:BF23

Install the second-layer long pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:BF23  16  16   LDA #$EC00
04:BF26  16  16   STA $10           ; Set the low word to $EC00.
04:BF28  16  16   LDA #$007E
04:BF2B  16  16   STA $12           ; Set the bank byte to $7E.
04:BF2D  16  16   BRA $04:BF39      ; Join the common address arithmetic.
```

### 04:BF2F

Install the first-layer long pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Set the low word to $E800.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Set the bank byte to $7E.
```

### 04:BF39

Convert the current pixel coordinates to a scene-local word offset and select the scene.

```asm
; Source    M   X   Instruction       Interpretation
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0        ; Within a 256-pixel scene, keep the four-bit map row.
04:BF3E  16  16   ASL A
04:BF3F  16  16   STA $04           ; Multiply the row number by 32 bytes.
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; Extract the map column times two bytes.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; Save the cell byte displacement inside the scene.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F        ; Use five bits of the X scene index.
04:BF57  16  16   STA $04           ; Keep the scene column.
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00        ; Use five bits of the Y scene index.
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; After three shifts the scene row contributes 32 directory bytes per row.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read from the long WRAM pointer plus the scene index.
04:BF67  16  16   AND #$00FF        ; Retain one scene ID byte.
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA               ; Exchange bytes and shift once for a $0200-byte scene stride.
04:BF6C  16  16   ASL A
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the scene-local displacement.
04:BF70  16  16   TAX               ; Return the byte offset in A and X.
04:BF71  16  16   RTS
```

### 02:C4EF

Count display candidates and preserve the first accepted cell of this run.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EF  16  16   JSR $C509         ; Use the final Z and C flags returned by the camera comparison.
02:C4F2  16  16   BEQ $02:C4F6      ; Equality is accepted before the carry rejection, even on the early X return.
02:C4F4  16  16   BCS $02:C508      ; Reject a strictly higher unsigned value.
02:C4F6  16  16   INC $1FE4         ; Count an accepted map word.
02:C4F9  16  16   LDA $1FE6
02:C4FC  16  16   BNE $02:C508      ; Only the first accepted word initializes source and destination.
02:C4FE  16  16   INC $1FE6         ; Latch that the first cell has been seen.
02:C501  16  16   LDA $24
02:C503  16  16   STA $1C           ; Remember the current script data address.
02:C505  16  16   JSR $C719         ; Calculate its first display destination from the current pixel coordinates.
02:C508  16  16   RTS
```

### 02:C509

Compare aligned cell centers against the camera pair for the active layer.

```asm
; Source    M   X   Instruction       Interpretation
02:C509  16  16   LDA #$1E5D
02:C50C  16  16   STA $14           ; Use the first-layer camera X address.
02:C50E  16  16   LDA #$1E60
02:C511  16  16   STA $18           ; Use the corresponding camera Y address.
02:C513  16  16   LDA $28
02:C515  16  16   BEQ $02:C521      ; Keep these pointers for zero layer displacement.
02:C517  16  16   LDA #$1E9D
02:C51A  16  16   STA $14           ; Otherwise use $1E9D for X.
02:C51C  16  16   LDA #$1EA0
02:C51F  16  16   STA $18           ; The other Y address is $1EA0.
02:C521  16  16   LDA ($14)
02:C523  16  16   CLC
02:C524  16  16   ADC #$0080        ; Camera X plus $80 gives the horizontal reference.
02:C527  16  16   STA $22           ; Save the reference in scratch.
02:C529  16  16   LDA $00
02:C52B  16  16   AND #$FFF0        ; Round current X down to a cell edge.
02:C52E  16  16   CLC
02:C52F  16  16   ADC #$0008        ; Test the center of the 16-pixel cell.
02:C532  16  16   SEC
02:C533  16  16   SBC $22
02:C535  16  16   CLC
02:C536  16  16   ADC #$0098        ; Bias the signed displacement by $98 before the unsigned test.
02:C539  16  16   CMP #$0130
02:C53C  16  16   BCS $02:C559      ; An X result at or above $130 returns immediately. Exact equality is accepted by $C4F2 without a Y comparison.
02:C53E  16  16   LDA ($18)
02:C540  16  16   CLC
02:C541  16  16   ADC #$0070        ; For smaller X results use camera Y plus $70.
02:C544  16  16   STA $22           ; Replace the horizontal reference with the vertical one.
02:C546  16  16   LDA $02
02:C548  16  16   AND #$FFF0        ; Align Y before adding the eight-pixel center offset.
02:C54B  16  16   CLC
02:C54C  16  16   ADC #$0008
02:C54F  16  16   SEC
02:C550  16  16   SBC $22
02:C552  16  16   CLC
02:C553  16  16   ADC #$0078        ; Bias the vertical displacement by $78.
02:C556  16  16   CMP #$00F0        ; Return unsigned flags relative to $F0. Equality is accepted.
02:C559  16  16   RTS
```

### 02:C719

Compute the first display destination for an accepted segment.

```asm
; Source    M   X   Instruction       Interpretation
02:C719  16  16   LDA $00
02:C71B  16  16   AND #$0100        ; X bit 8 distinguishes the adjacent 256-pixel page.
02:C71E  16  16   ASL A
02:C71F  16  16   ASL A
02:C720  16  16   CLC
02:C721  16  16   ADC $1FE2         ; Add $0400 for the second page to the layer base.
02:C724  16  16   STA $0C           ; Save the selected page base.
02:C726  16  16   LDA $00
02:C728  16  16   AND #$00F0
02:C72B  16  16   LSR A
02:C72C  16  16   LSR A
02:C72D  16  16   LSR A
02:C72E  16  16   STA $0E           ; Save twice the map column within that page.
02:C730  16  16   LDA $02
02:C732  16  16   AND #$00F0        ; Keep the map row in Y.
02:C735  16  16   ASL A
02:C736  16  16   ASL A
02:C737  16  16   CLC
02:C738  16  16   ADC $0E           ; A row contributes $40 destination words, then add the column offset.
02:C73A  16  16   ADC $0C           ; Include the page base.
02:C73C  16  16   STA $0C           ; Store the resulting destination word address.
02:C73E  16  16   RTS
```

### 02:C55A

Choose which destination boundary to check.

```asm
; Source    M   X   Instruction       Interpretation
02:C55A  16  16   PHY               ; Save the next run index for the script interpreter.
02:C55B  16  16   LDA $08
02:C55D  16  16   LSR A             ; The address difference is $20 for a horizontal run and one for a vertical run.
02:C55E  16  16   BCS $02:C567      ; An odd difference selects the vertical check.
02:C560  16  16   JSR $C584         ; Check whether the horizontal span crosses the current row boundary.
02:C563  16  16   BCS $02:C57F      ; Carry set means the whole span fits in one submission.
02:C565  16  16   BRA $02:C56C      ; Otherwise submit the wrapped tail first.
```

### 02:C567

Submit one segment or the wrapped tail followed by the saved initial segment.

```asm
; Source    M   X   Instruction       Interpretation
02:C567  16  16   JSR $C5E9         ; Check whether a vertical run crosses its destination page.
02:C56A  16  16   BCS $02:C57F      ; A span that fits needs only the final submission.
02:C56C  16  16   JSR $C643         ; Submit the wrapped portion first.
02:C56F  16  16   LDA $0012
02:C572  16  16   STA $0C           ; Restore the saved destination.
02:C574  16  16   LDA $001E
02:C577  16  16   STA $1C           ; Restore the first source word address.
02:C579  16  16   LDA $0026
02:C57C  16  16   STA $1FE4         ; Restore the initial segment length.
02:C57F  16  16   JSR $C643         ; Submit the initial or unsplit segment.
02:C582  16  16   PLY               ; Restore the script index before returning.
02:C583  16  16   RTS
```

### 02:C643

Write the headers of two queued records for the submitted segment.

```asm
; Source    M   X   Instruction       Interpretation
02:C643  16  16   LDA $00A6
02:C646  16  16   AND #$07FF        ; Use the low 11 bits of the queue cursor.
02:C649  16  16   CLC
02:C64A  16  16   ADC #$F000        ; The first record starts relative to $7E:F000.
02:C64D  16  16   STA $14           ; Save its low address word.
02:C64F  16  16   LDA $1FE4
02:C652  16  16   ASL A
02:C653  16  16   ASL A
02:C654  16  16   ADC #$0004        ; Reserve four header bytes plus four bytes per accepted cell.
02:C657  16  16   ADC $14
02:C659  16  16   STA $18           ; The second record follows the first.
02:C65B  16  16   LDA #$007E
02:C65E  16  16   STA $16           ; Set both long-pointer bank bytes to $7E.
02:C660  16  16   STA $1A
02:C662  16  16   SEP #$20          ; Narrow A for the two control bytes. Indexes remain wide.
02:C664   8  16   LDY #$0000
02:C667   8  16   LDA $1FE8
02:C66A   8  16   STA [$14],Y       ; Write the preserved control mask to the first header.
02:C66C   8  16   STA [$18],Y       ; Repeat it for the second header.
02:C66E   8  16   INY
02:C66F   8  16   REP #$20
02:C671  16  16   LDA $0C
02:C673  16  16   STA [$14],Y       ; The first destination word occupies bytes one and two.
02:C675  16  16   CLC
02:C676  16  16   ADC $08           ; Add the direction-dependent difference for the other destination.
02:C678  16  16   STA [$18],Y       ; Store the second destination as a word.
02:C67A  16  16   INY
02:C67B  16  16   INY
02:C67C  16  16   SEP #$20          ; Narrow A for each payload byte count.
02:C67E   8  16   LDA $1FE4
02:C681   8  16   ASL A
02:C682   8  16   ASL A
02:C683   8  16   STA [$14],Y       ; Header byte three is four times the segment's cell count.
02:C685   8  16   STA [$18],Y       ; Both records use the same count.
```

### 02:C6B5

After the per-cell payload helper, update the submission cursor.

```asm
; Source    M   X   Instruction       Interpretation
02:C6B5  16  16   PLB               ; Restore DB=$05 before advancing the script data pointer.
02:C6B6  16  16   INC $1C           ; Advance by two bytes per cell.
02:C6B8  16  16   INC $1C
02:C6BA  16  16   DEC $1FE4         ; Consume one cell from the segment.
02:C6BD  16  16   BNE $02:C68A      ; More cells return to payload preparation.
02:C6BF  16  16   TYA
02:C6C0  16  16   CLC
02:C6C1  16  16   ADC $18           ; Add the final payload index to the second record address.
02:C6C3  16  16   SEC
02:C6C4  16  16   SBC #$F000        ; Express the next cursor relative to $F000.
02:C6C7  16  16   STA $00A6         ; Write the updated queue cursor and return with word widths.
02:C6CA  16  16   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.Breakables.cs`
- `XSharp/Engine/Entities/Logical/MapPatch.cs`

## Open questions

- Static analysis only. No direct long call or tail jump to $39:C0A0 was found in the checked image. The constructor's input widths are unknown. Its initial JSL has fixed length and the allocator immediately forces both registers wide, so the displayed M8/X8 at that one call is a decoding convention.
- In the generic camera-stream reader +$0C holds a marker pointer. The dedicated constructor instead supplies a selector byte at that offset. No placed event demonstrates how a normal stage would choose this path.
- The exporter retains original rows. Its type 2 switch contains no explicit $1B case. ForegroundCells in MMXCoreLoader.Breakables.cs decodes foreground headers for other callers, and MapPatch can apply authored map changes. Neither proves an active $1B route.
- The two example script addresses illustrate real pointer resolution, without implying either selector is requested by a game event. No display transfer completion, rendered changes or malformed script behavior was tested.
- The queue analysis follows the control headers, segment order and cursor update only. Display payload construction and hardware consumption were excluded.
