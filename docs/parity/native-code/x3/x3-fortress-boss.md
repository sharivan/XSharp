# X3 — Doppler I corridor patches and Doppler II stage selection

In X3 USA, slot ID $21 requires ($1FD8 & $0F) == $0F and no other matching slot before applying both Doppler I patches. The patches alter access to the upper Press Disposer corridor. They do not write a boss ID. Doppler II independently tests bit $10 when the proposed stage is $0B. A clear bit changes the event stage to $0E for Vile Mk-II and the layout index to $10. A set bit retains $0B for Volt Kurageil. XSharp should keep the two decisions separate and distinguish event stage from layout index. The slot loop and layout loader set byte widths locally. The fortress selection fragment uses byte operands and assumes an 8-bit index at entry. Absolute ROM tables in the loader and slot code assume DBR $06 as in the stage variant documentation. The patch reader explicitly sets DBR $05.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Level slot direct page | +$00 | 1 | Dispatch marker in the 16-byte level slot. The outer pass checks one byte, but the duplicate scan includes the neighboring state byte in its zero test. | `00:DB65`, `04:D3F0`, `02:D92A` |
| Level slot direct page | +$01 | 1 | Byte displacement into the route table. Zero admits the event, two watches the window and four requests cleanup. | `3A:FA4A`, `3A:FA75`, `3A:FA91` |
| Level slot direct page | +$0A | 1 | Slot ID. Value $21 dispatches the patch controller. Matching uses this byte across the sixteen slots at $1D18 through $1E08. | `00:DB69`, `04:D3F7`, `04:D3FA` |
| Level slot direct page | +$0C | 2 | Optional little-endian offset into bank $7E. Failed admission stores $87 through a nonzero offset. | `02:D906`, `02:D911` |
| Low WRAM | +$1FD8 | 1 | Outcome byte. Bits 0 through 3 must all be set for the upper corridor. Bit 4 alone preserves Doppler II stage $0B. | `3A:FA55`, `3A:FA58`, `00:C4E9`, `00:C4EC` |
| Low WRAM | +$1E5D | 2 | Unsigned word controlling the lifetime of state 2 in the half-open interval [$1300,$1600). | `3A:FA7E`, `3A:FA81`, `3A:FA86` |
| Low WRAM | +$1FAF | 1 | Progress byte. Values 0 through 3 produce proposed stage numbers 10 through 13 before the Vile override. | `00:C4D4`, `00:C4E0` |
| Low WRAM | +$1FAE | 1 | Event stage. The map reader masks off the adjacent byte before looking up patch records. The layout routine remaps A without replacing the event stage. | `02:C426`, `02:C429`, `00:C4E2`, `00:C4F2`, `00:BE98` |
| ROM bank $06 | +$E0A1 | 2 | Two one-byte patch IDs $07 and $08 indexed by the original row number. | `3A:FAB5` |
| ROM bank $06 | +$E0A3 | 8 | Two pairs of X and Y anchor words in pixels, stride four. Rows are ($14E0,$0790) and ($14E0,$0690). | `3A:FA9E`, `3A:FAA8` |
| Absolute scratch | +$002C | 4 | The scan temporarily saves D in the first word. Each patch caller then writes the two origin words X and Y. The patch interpreter reads them after setting D to zero. | `04:D405`, `3A:FAA5`, `3A:FAAF`, `02:C496`, `02:C49F` |
| ROM bank $05 | +$E74D | 2 | Stage $0A directory displacement $0082 from $E739. The reader adds twice the patch number before loading the script address. | `02:C42F`, `02:C433` |
| Patch command after one-byte header | +$00 | 7 | Header byte, X and Y delta words, then a script-relative source word. Header $8F means seven vertical cells. The next header with low seven bits clear terminates the script. | `02:C473`, `02:C47A`, `02:C488`, `02:C493`, `02:C49C`, `02:C4A5` |
| Patch reader direct page at zero | +$20 | 2 | Little-endian script address in data bank $05. Y indexes seven-byte command records following the layer byte. | `02:C436`, `02:C447`, `02:C473` |
| Patch reader direct page at zero | +$24 | 2 | Source word address in bank $05. Each cell consumes two bytes. | `02:C4AA`, `02:C4C2`, `02:C4CB` |
| Layout reader direct page | +$10 | 3 | Long layout pointer assembled by two word loads. The second store also writes a fourth byte outside the pointer. | `00:BD1C`, `00:BD21`, `00:BD62`, `00:BD67` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F711` | `A2 F7` | `00` | `00:F7A2` | `00:DB6D` | Entry $21 at $F6CF + 2 * $21 in the level-slot dispatch table. |
| `00:F7A3` | `48 FA 3A` | encoded | `3A:FA48` | `00:F7A2` | Long call to the active Doppler I handler. |
| `3A:FA4F` | `55 FA` | `3A` | `3A:FA55` | `3A:FA4C` | State byte 0 selects initial admission. |
| `3A:FA51` | `7C FA` | `3A` | `3A:FA7C` | `3A:FA4C` | State byte 2 selects the window test. |
| `3A:FA53` | `78 FA` | `3A` | `3A:FA78` | `3A:FA4C` | State byte 4 selects cleanup. |
| `3A:FA63` | `E8 D3 04` | encoded | `04:D3E8` | `3A:FA62` | Long call to count other matching level slots. |
| `3A:FA6C` | `94 FA` | `3A` | `3A:FA94` | `3A:FA6B` | First call uses row zero. |
| `3A:FA71` | `94 FA` | `3A` | `3A:FA94` | `3A:FA70` | Second call uses row one. |
| `3A:FAB9` | `11 C4 02` | encoded | `02:C411` | `3A:FAB8` | Pass a one-byte patch number to the common map reader. |
| `05:E7C9` | `44 EE` | `05` | `05:EE44` | `02:C433` | Stage $0A patch $07. Word entry at $E739 + $82 + 2 * 7. |
| `05:E7CB` | `5B EE` | `05` | `05:EE5B` | `02:C433` | Stage $0A patch $08. Word entry at $E739 + $82 + 2 * 8. |
| `00:BD13` | `98 BE` | `00` | `00:BE98` | `00:BD12` | Resolve the foreground layout directory. |
| `00:BD57` | `98 BE` | `00` | `00:BE98` | `00:BD56` | Resolve the background layout directory again. |
| `06:89D4` | `98 FD 35` | encoded | `35:FD98` | `00:BD19` | Foreground layout for stage $0B at $89B3 + $21. The following load supplies the bank. |
| `06:89E3` | `FE FD 35` | encoded | `35:FDFE` | `00:BD19` | Foreground layout for event stage $0E at $89B3 + $30. The following load supplies the bank. |
| `06:8BFF` | `DE FD 35` | encoded | `35:FDDE` | `00:BD5F` | Background layout for stage $0B at $8BDE + $21. |
| `06:8C0E` | `DE FD 35` | encoded | `35:FDDE` | `00:BD5F` | Background layout for event stage $0E at $8BDE + $30. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB5D

Scan sixteen 16-byte level slots, using the direct page as the current record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5D   8   8   REP #$20          ; Use a word for the slot address. Initial index width is immaterial before SEP.
00:DB5F  16   8   LDA #$1D18
00:DB62  16   8   TCD               ; Move the slot address into D. This also sets the context for the duplicate scan.
00:DB63  16   8   SEP #$30          ; Use byte registers when dispatching.
00:DB65   8   8   LDA $00
00:DB67   8   8   BEQ $00:DB70      ; Skip any slot whose first byte is zero.
00:DB69   8   8   LDA $0A           ; Read ID at offset $0A and double it for a table of program-bank words.
00:DB6B   8   8   ASL A
00:DB6C   8   8   TAX
00:DB6D   8   8   JSR ($F6CF,X)     ; ID $21 gives byte offset $42. The entry at $00:F711 reaches $00:F7A2.
00:DB70   8   8   REP #$21          ; Clear carry and widen A before adding the stride to D.
00:DB72  16   8   TDC
00:DB73  16   8   ADC #$0010
00:DB76  16   8   CMP #$1E18
00:DB79  16   8   BCC $00:DB62      ; Iterate from $1D18 up to but excluding $1E18.
00:DB7B  16   8   SEP #$30
00:DB7D   8   8   RTS
```

### 00:F7A2

Enter the bank $3A route handler from the live slot table.

```asm
; Source    M   X   Instruction       Interpretation
00:F7A2   8   8   JSL $3AFA48       ; Call the long handler for slot ID $21. The similar code in bank $04 is not this dispatch target.
00:F7A6   8   8   RTS
```

### 3A:FA48

Dispatch on a byte offset into three adjacent words.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA48   8   8   SEP #$30          ; Force A and index registers to eight bits.
3A:FA4A   8   8   LDX $01           ; Read state offsets 0, 2 or 4. There is no bounds test here.
3A:FA4C   8   8   JMP ($FA4F,X)     ; Use the current program bank for this indexed jump.
```

### 3A:FA55

Require both officer destruction results.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA55   8   8   LDA $1FD8         ; Read the shared result flags.
3A:FA58   8   8   AND #$0F          ; Exclude the Vile outcome and all higher bits.
3A:FA5A   8   8   EOR #$0F          ; Invert only the four retained bits.
3A:FA5C   8   8   BEQ $3A:FA62      ; Continue when all four original bits were set.
3A:FA5E   8   8   JML $02D902       ; Otherwise tail-call $02:D902 without patching the map.
```

### 3A:FA62

Allow only one instance to apply both map patches.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA62   8   8   JSL $04D3E8       ; Scan the same slot range for other records with this ID. The helper returns with byte registers.
3A:FA66   8   8   TYA
3A:FA67   8   8   BNE $3A:FA78      ; A nonzero Y means another record matched. Go directly to the cleanup tail.
3A:FA69   8   8   LDX #$00
3A:FA6B   8   8   JSR $FA94         ; Pass row 0 to apply patch $07.
3A:FA6E   8   8   LDX #$01
3A:FA70   8   8   JSR $FA94         ; Pass row 1 to apply patch $08.
3A:FA73   8   8   LDA #$02
3A:FA75   8   8   STA $01           ; Move to state 2 after both calls.
3A:FA77   8   8   RTL
```

### 3A:FA78

Dispose of a duplicate or a state 4 slot.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA78   8   8   JML $02D928       ; Jump to the short cleanup path, bypassing the indirect marker write at $02:D911.
```

### 3A:FA7C

Check the unsigned window in state 2.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA7C   8   8   REP #$20
3A:FA7E  16   8   LDA $1E5D         ; Read a word for both comparisons.
3A:FA81  16   8   CMP #$1300
3A:FA84  16   8   BCC $3A:FA8D      ; Values below $1300 leave the window.
3A:FA86  16   8   CMP #$1600
3A:FA89  16   8   SEP #$20          ; Restore byte A without disturbing carry from CMP.
3A:FA8B   8   8   BCC $3A:FA93      ; Stay in state 2 for $1300 through $15FF inclusive.
```

### 3A:FA8D

Schedule cleanup outside the window.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA8D  16   8   SEP #$20          ; Both entry paths restore byte A here, including the lower-bound branch that arrives in word mode.
3A:FA8F   8   8   LDA #$04
3A:FA91   8   8   STA $01           ; Select state 4 for the next dispatch. The branch to $3A:FA93 skips this store.
3A:FA93   8   8   RTL
```

### 04:D3E8

Count other occupied slots of the same ID as a byte displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:D3E8   8   8   REP #$30          ; Widen A and both indices.
04:D3EA  16  16   LDY #$0000        ; Start with zero bytes of matches.
04:D3ED  16  16   LDX #$1D18
04:D3F0  16  16   LDA $0000,X       ; Check a word, including the state byte. This is wider than the outer dispatch check.
04:D3F3  16  16   BEQ $04:D40F      ; Skip an all-zero leading word.
04:D3F5  16  16   SEP #$20
04:D3F7   8  16   LDA $000A,X       ; Compare candidate and current IDs as bytes.
04:D3FA   8  16   CMP $0A
04:D3FC   8  16   REP #$20
04:D3FE  16  16   BNE $04:D40F      ; Skip unequal IDs.
04:D400  16  16   TXA
04:D401  16  16   STA $0000,Y       ; Write the candidate address before testing for self. Only entries below the final Y are counted.
04:D404  16  16   TDC
04:D405  16  16   STA $002C         ; Copy current D into absolute scratch $002C for CPX.
04:D408  16  16   CPX $002C
04:D40B  16  16   BEQ $04:D40F      ; Exclude the current slot from the count.
04:D40D  16  16   INY               ; Advance Y by two bytes per other match.
04:D40E  16  16   INY
04:D40F  16  16   TXA
04:D410  16  16   CLC
04:D411  16  16   ADC #$0010        ; Advance to the next 16-byte record.
04:D414  16  16   TAX
04:D415  16  16   CMP #$1E18
04:D418  16  16   BCC $04:D3F0      ; Stop after the slot at $1E08.
04:D41A  16  16   SEP #$30          ; Y is at most 30 bytes for the other fifteen records. Narrowing preserves it.
04:D41C   8   8   RTL
```

### 02:D902

Handle a failed officer gate before clearing the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D902   8   8   SEP #$20
02:D904   8   8   REP #$10
02:D906   8  16   LDX $0C           ; Read the optional word pointer from slot offset $0C.
02:D908   8  16   BEQ $02:D928      ; Go straight to cleanup when the pointer is null.
02:D90A   8  16   PHB
02:D90B   8  16   LDA #$7E
02:D90D   8  16   PHA
02:D90E   8  16   PLB               ; Select bank $7E temporarily.
02:D90F   8  16   LDA #$87
02:D911   8  16   STA $0000,X       ; Store marker $87 at the referenced byte, then restore DBR.
02:D914   8  16   PLB
02:D915   8  16   BRA $02:D928      ; Join the same cleanup as the duplicate and window paths. This path retains a word index.
```

### 02:D928

Clear the dispatch and state words.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; A becomes 16-bit. X is unused and may also arrive as 16-bit from $02:D915.
02:D92A  16   8   STZ $00           ; Clear offsets $00 and $01 together.
02:D92C  16   8   STZ $02           ; Clear offsets $02 and $03 together.
02:D92E  16   8   STZ $0E           ; Clear the final word at offsets $0E and $0F.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 3A:FA94

Convert each anchor to a map origin and load the matching patch number.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA94   8   8   PHP               ; Preserve the byte-mode caller status.
3A:FA95   8   8   SEP #$20
3A:FA97   8   8   PHX               ; Save the row index, either zero or one.
3A:FA98   8   8   TXA
3A:FA99   8   8   ASL A             ; Two left shifts multiply the row by four for paired little-endian words.
3A:FA9A   8   8   ASL A
3A:FA9B   8   8   TAX
3A:FA9C   8   8   REP #$20
3A:FA9E  16   8   LDA $E0A3,X       ; With DBR $06 both records supply X = $14E0.
3A:FAA1  16   8   CLC
3A:FAA2  16   8   ADC #$FFF0
3A:FAA5  16   8   STA $002C         ; Save X minus 16 as $14D0 in absolute scratch.
3A:FAA8  16   8   LDA $E0A5,X       ; The two Y anchors are $0790 and $0690.
3A:FAAB  16   8   CLC
3A:FAAC  16   8   ADC #$FFE0
3A:FAAF  16   8   STA $002E         ; Save Y minus 32 as $0770 or $0670.
3A:FAB2  16   8   SEP #$20
3A:FAB4   8   8   PLX               ; Restore the original byte index for the separate ID array.
3A:FAB5   8   8   LDA $E0A1,X       ; Read patch $07 or $08 from $06:E0A1 plus the original row.
3A:FAB8   8   8   JSL $02C411       ; Apply one patch to the current stage. The callee saves and restores D, DBR and status.
3A:FABC   8   8   PLP               ; Restore status saved at $3A:FA94.
```

### 3A:FABD

Return after the restored byte-mode status.

```asm
; Source    M   X   Instruction       Interpretation
3A:FABD   8   8   RTS               ; Return to the first or second patch caller.
```

### 02:C411

Resolve the stage-relative patch directory and select foreground defaults.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30          ; Force byte registers. XBA, LDA and XBA preserve the patch index in A and clear its hidden high byte.
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Multiply the patch ID by two to address a word entry.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Use bank $05 for the directory and its 16-bit pointers.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Set D to zero so scratch $2C and $2E name the absolute origin written by the caller.
02:C424   8   8   REP #$31          ; Widen A and both indices and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Use only the low byte of the stage word.
02:C42C  16  16   ASL A             ; Double the stage ID. Its high bit cannot reach carry after the mask.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; For stage $0A, the word at $05:E74D is $0082. Add twice the patch number to get $0090 or $0092.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Fetch $EE44 or $EE5B from $05:E7C9 or $05:E7CB.
02:C436  16  16   STA $20           ; Store the resulting bank-$05 script pointer.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Initialize the foreground destination selector to $5000.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Copy the foreground base word to scratch.
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)         ; Dereference the script pointer. Both reviewed records begin with a nonzero word and low bit set.
02:C449  16  16   BNE $02:C44E      ; Nonempty records continue to the layer choice.
02:C44B  16  16   JMP $C4EB         ; An empty script jumps to the common restore sequence.
```

### 02:C44E

Interpret three seven-cell vertical runs in each Doppler I patch.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; Both scripts begin with $01, so the foreground path keeps X zero.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2         ; The alternate layer would use $5800.
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE         ; The alternate path would use the second layer base.
02:C45D  16  16   LDX #$7E00
02:C460  16  16   STX $28           ; Store the layer displacement, zero for both reviewed patches.
02:C462  16  16   LDY #$0001        ; Skip the one-byte script header.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Reset run-local counters before decoding a new record.
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA
02:C473  16  16   LDA ($20),Y       ; Read the run header. Each script contains three $8F headers followed by a zero terminator.
02:C475  16  16   AND #$007F
02:C478  16  16   BEQ $02:C4EB      ; A zero low seven-bit field ends the script.
02:C47A  16  16   LSR A             ; For $8F the length becomes seven and carry is set.
02:C47B  16  16   BCC $02:C486      ; An even header would retain horizontal stepping.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA         ; Two increments select the Y coordinate at offset two for vertical runs.
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08
02:C488  16  16   STA $0A           ; Store the run length in cells.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Preserve header bits 7 and 0.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add X deltas 0, 16 and 32 to the common $14D0 origin.
02:C498  16  16   STA $00
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; The Y delta is zero in these six runs.
02:C4A1  16  16   STA $02
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; The final word in each seven-byte record is relative to the start of its own script.
02:C4AA  16  16   STA $24           ; Store the source pointer in bank $05.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY               ; Preserve the next command offset while processing the current cell.
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Only a nonzero layer displacement calls the other address helper.
02:C4B3  16  16   JSL $04BF1B       ; Compute the foreground cell offset.
02:C4B7  16  16   BRA $02:C4BD      ; Join the common cell write.
```

### 02:C4B9

Alternate layer address helper.

```asm
; Source    M   X   Instruction       Interpretation
02:C4B9  16  16   JSL $04BF1F       ; The two Doppler I records skip this call.
```

### 02:C4BD

Write a map word and advance the selected coordinate by sixteen pixels.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add the layer displacement to the returned offset.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read a source map word through the relative pointer.
02:C4C4  16  16   STA $7E2800,X     ; Write one foreground map word. Two scripts times three columns times seven rows yields 42 writes.
02:C4C8  16  16   JSR $C4EF         ; Invoke the per-cell update helper.
02:C4CB  16  16   INC $24           ; Advance the source by one two-byte map ID.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Select coordinate offset zero or two.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010
02:C4D9  16  16   STA $00,X         ; Advance by 16 pixels. The vertical runs span $0770 to $07D0 and $0670 to $06D0.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Continue the current run until the cell count is exhausted.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; Skip the extra update when its run counter is zero.
02:C4E5  16  16   JSR $C55A         ; Call the pending run update.
02:C4E8  16  16   JMP $C467         ; Interpret the next record using the restored Y offset.
```

### 02:C4EB

Restore the caller environment.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore DBR, then D and the saved status.
02:C4EC  16  16   PLD
02:C4ED  16  16   PLP
```

### 02:C4EE

Return to the route handler.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Resume at $3A:FABC with the caller widths.
```

### 00:C4CF

Read fortress progress after the special stage-selection branch.

```asm
; Source    M   X   Instruction       Interpretation
00:C4CF   8   8   LDA #$FF
00:C4D1   8   8   STA $1EBF         ; Store the $FF selection marker.
00:C4D4   8   8   LDA $1FAF         ; Read the fortress progression byte.
00:C4D7   8   8   CMP #$04
00:C4D9   8   8   BCC $00:C4DF      ; Values zero through three enter the fortress stage calculation.
00:C4DB   8   8   LDA #$05          ; Larger values select the literal stage value $05 on this path.
00:C4DD   8   8   BRA $00:C4E2      ; Join the common stage write.
```

### 00:C4DF

Select the Doppler II event stream independently of the officer flags.

```asm
; Source    M   X   Instruction       Interpretation
00:C4DF   8   8   CLC
00:C4E0   8   8   ADC #$0A          ; Add ten. Progress one gives the initial stage $0B.
00:C4E2   8   8   STA $1FAE         ; Write the proposed event stage.
00:C4E5   8   8   CMP #$0B
00:C4E7   8   8   BNE $00:C4F5      ; Only proposed stage $0B consults the Vile result.
00:C4E9   8   8   LDA $1FD8
00:C4EC   8   8   BIT #$10          ; Test bit 4 alone. Bit 5 and both officer fields are irrelevant here.
00:C4EE   8   8   BNE $00:C4F5      ; A set bit retains stage $0B for Volt Kurageil.
00:C4F0   8   8   LDA #$0E
00:C4F2   8   8   STA $1FAE         ; A clear bit substitutes stage $0E for Vile Mk-II.
00:C4F5   8   8   LDA #$0C
00:C4F7   8   8   STA $01           ; Advance the selection state to $0C.
00:C4F9   8   8   STZ $02           ; Reset both nested state bytes.
00:C4FB   8   8   STZ $03
00:C4FD   8   8   LDA $29
00:C4FF   8   8   STA $1FD6         ; Preserve the original selection byte separately from the event stage.
```

### 00:BE98

Choose a layout directory by testing the original stage byte.

```asm
; Source    M   X   Instruction       Interpretation
00:BE98   8   8   LDA $1FAE         ; Read the event stage again for each layer.
00:BE9B   8   8   CMP #$03
00:BE9D   8   8   BEQ $00:BEB2      ; Stage 3 has a separate dependency.
00:BE9F   8   8   CMP #$0E
00:BEA1   8   8   BEQ $00:BEBD      ; Stage $0E goes directly to layout $10.
00:BEA3   8   8   CMP #$02
00:BEA5   8   8   BNE $00:BEC4      ; Stage $0B takes the unchanged path, as do other non-special IDs.
00:BEA7   8   8   BIT $1FC0
00:BEAA   8   8   BVC $00:BEC1      ; Stage 2 retains its own index if bit 6 of $1FC0 is clear.
00:BEAC   8   8   LDA #$0E
00:BEAE   8   8   BRA $00:BEC4      ; The stage 2 override selects directory $0E without repeating the event-stage test.
```

### 00:BEB2

Complete the separate stage 3 dependency.

```asm
; Source    M   X   Instruction       Interpretation
00:BEB2   8   8   BIT $1FBE
00:BEB5   8   8   BVC $00:BEC1      ; Retain the original stage if bit 6 of $1FBE is clear.
00:BEB7   8   8   LDA #$0F
00:BEB9   8   8   BRA $00:BEC4      ; Otherwise use directory $0F.
```

### 00:BEBD

Map the live Vile stage to directory sixteen.

```asm
; Source    M   X   Instruction       Interpretation
00:BEBD   8   8   LDA #$10          ; Stage $0E uses $10 for both layers. This changes A only.
00:BEBF   8   8   BRA $00:BEC4      ; Continue to the three-byte index calculation.
```

### 00:BEC1

Calculate a three-byte directory index without changing $1FAE.

```asm
; Source    M   X   Instruction       Interpretation
00:BEC1   8   8   LDA $1FAE         ; Reload the original stage when a dependency test failed.
00:BEC4   8   8   STA $0000         ; Keep a temporary copy of the layout index.
00:BEC7   8   8   ASL A
00:BEC8   8   8   CLC
00:BEC9   8   8   ADC $0000         ; Add the original to twice the value for a three-byte pointer table.
00:BECC   8   8   TAX               ; X becomes $21 for stage $0B or $30 for stage $0E.
00:BECD   8   8   RTS
```

### 00:BD0C

Load the foreground layout through the remapped index.

```asm
; Source    M   X   Instruction       Interpretation
00:BD0C   8   8   PHP
00:BD0D   8   8   SEP #$30          ; Use byte registers before directory lookup.
00:BD0F   8   8   JSR $BE81         ; Clear layer buffers. The helper returns in byte mode.
00:BD12   8   8   JSR $BE98         ; Calculate the foreground directory byte offset.
00:BD15   8   8   REP #$20
00:BD17  16   8   STZ $D6           ; Select the foreground pass.
00:BD19  16   8   LDA $89B3,X       ; Read the low word of the selected bank-$06 layout pointer.
00:BD1C  16   8   STA $10           ; Store the low word in direct-page scratch.
00:BD1E  16   8   LDA $89B5,X       ; Read the pointer bank and one trailing byte with a word load.
00:BD21  16   8   STA $12           ; Only the first three bytes at $10 form the long pointer.
```

### 00:BD51

Recompute the directory index for the background after processing the foreground.

```asm
; Source    M   X   Instruction       Interpretation
00:BD51   8   8   JSR $BD90         ; Process the foreground, then explicitly restore byte register widths.
00:BD54   8   8   SEP #$30
00:BD56   8   8   JSR $BE98         ; Repeat the same index calculation for the background.
00:BD59   8   8   REP #$20
00:BD5B  16   8   INC $D6           ; Advance the layer selector by two.
00:BD5D  16   8   INC $D6
00:BD5F  16   8   LDA $8BDE,X       ; Both background entries resolve to $35:FDDE on this revision.
00:BD62  16   8   STA $10           ; Replace the foreground pointer in the scratch area.
00:BD64  16   8   LDA $8BE0,X       ; Read the bank and the following byte.
00:BD67  16   8   STA $12           ; Complete the background long pointer.
```

## Sources

- `docs/levels/native-stage-variants.md`
- `docs/bosses/encounters/X3-Godkarmachine.md`
- `docs/bosses/encounters/X3-PressDisposer.md`
- `docs/bosses/encounters/X3-VileMkII.md`
- `docs/bosses/encounters/X3-VoltKurageil.md`

## Open questions

- The dispatch and stage selection are static evidence. The named encounters and their placements come from the linked stage and boss notes. Actual door admission, session overrides and save restoration were not exercised.
- The caller that establishes DBR $06, the source of the $1E5D window word and the full map update queue after each cell write remain outside this trace.
- The duplicate test rejects any other matching occupied slot. If several uninitialized copies coexist, their update order matters. No such scene or exact frame sequence was captured.
