# X2 — Camera admission, six slot queues and restored-list displacement

Static X2 USA review of $00:D834 and its neighbors. The wide and narrow gates test integer camera-relative positions using unsigned 16-bit comparisons after adding margins. Passing either gate writes $81 at object +$0E before selecting a queue. Each of six lists holds at most 32 direct-page words. A full list drops the append without clearing $81, so this byte is an admission marker, not proof of a rendered sprite. Held item and event passes retest only previously marked positive slots. Separate backup and restore routines preserve all six lists. A conditional cleanup then examines all 32 physical cells in each of the middle four lists, independent of counts, and puts selected records at camera X + 384. Code addresses are ROM entries in banks $00, $01 and $29. The saved list in $7F is data, not relocated code. Actor calls enter with byte A and indices as seen at the held-loop SEP and the existing capsule dispatch. The geometry comparisons widen only A. Queue dispatch explicitly narrows both registers.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current object direct page | +$00 | 1 | Header tested by the held loops. Zero skips the slot, $01..$7F use the previous marker, $80..$FF call the type handler. | `00:CFCB`, `00:D1EB` |
| Current object direct page | +$05 | 2 | Integer object X in pixels. All three tests subtract the camera word before applying their biases. | `00:D816`, `00:D837`, `00:D85C` |
| Current object direct page | +$08 | 2 | Integer object Y in pixels. No fractional bytes or sprite extents participate in the gates. | `00:D825`, `00:D846`, `00:D86B` |
| Current object direct page | +$0E | 1 | Wide and narrow admission overwrite this byte with $81 or zero. Held loops inspect only bit 7. Capacity is checked after the $81 write. | `00:CFD6`, `00:D1F6`, `00:D856`, `00:D87B`, `00:D882` |
| Current object direct page | +$12 | 1 | Byte offset into $00:D88F. Nonnegative offsets are not masked, scaled or bounds-checked. Negative selectors map to offset $0A. | `00:D886`, `00:D888`, `00:D88A` |
| Low WRAM mirror | $1E5D | 2 | Camera X integer in pixels, subtracted for the three predicates and used as the base of the displacement write. | `00:D818`, `00:D839`, `00:D85E`, `00:A005` |
| Low WRAM mirror | $1E60 | 2 | Camera Y integer in pixels. Each predicate proceeds to Y only after passing X. | `00:D827`, `00:D848`, `00:D86D` |
| Low WRAM mirror | $00E8 | 1 | Unsigned count for $0700. Counts below 32 permit a single append and increment. Higher values remain unchanged. | `00:D89B`, `00:D8AC` |
| Low WRAM mirror | $0700 | 64 | 32 little-endian direct-page base words for selector $0A or negative selectors. The stride is two bytes. Excluded from the displacement scan. | `00:D8A7` |
| Low WRAM mirror | $00E9 | 1 | Unsigned count for $0740. Counts below 32 permit a single append and increment. Higher values remain unchanged. | `00:D8B0`, `00:D8C1` |
| Low WRAM mirror | $0740 | 64 | 32 little-endian direct-page base words for selector $00. The stride is two bytes. All 32 cells participate in the displacement scan. | `00:D8BC`, `00:A010` |
| Low WRAM mirror | $00EA | 1 | Unsigned count for $0780. Counts below 32 permit a single append and increment. Higher values remain unchanged. | `00:D8C5`, `00:D8D6` |
| Low WRAM mirror | $0780 | 64 | 32 little-endian direct-page base words for selector $02. The stride is two bytes. All 32 cells participate in the displacement scan. | `00:D8D1`, `00:A036` |
| Low WRAM mirror | $00EB | 1 | Unsigned count for $07C0. Counts below 32 permit a single append and increment. Higher values remain unchanged. | `00:D8DA`, `00:D8EB` |
| Low WRAM mirror | $07C0 | 64 | 32 little-endian direct-page base words for selector $04. The stride is two bytes. All 32 cells participate in the displacement scan. | `00:D8E6`, `00:A05C` |
| Low WRAM mirror | $00EC | 1 | Unsigned count for $0800. Counts below 32 permit a single append and increment. Higher values remain unchanged. | `00:D8EF`, `00:D900` |
| Low WRAM mirror | $0800 | 64 | 32 little-endian direct-page base words for selector $06. The stride is two bytes. All 32 cells participate in the displacement scan. | `00:D8FB`, `00:A082` |
| Low WRAM mirror | $00ED | 1 | Unsigned count for $0840. Counts below 32 permit a single append and increment. Higher values remain unchanged. | `00:D904`, `00:D915` |
| Low WRAM mirror | $0840 | 64 | 32 little-endian direct-page base words for selector $08. The stride is two bytes. Excluded from the displacement scan. | `00:D910` |
| WRAM bank $7F | $B400 | 12 | Backup of $00:00E2..00ED. The final six bytes are the per-list counts. Roles of the first six bytes are outside this trace. | `00:9FA9`, `00:9FC8` |
| WRAM bank $7F | $B40C | 384 | Contiguous snapshot of $00:0700..087F. The block copy preserves six complete arrays regardless of count. | `00:9FB5`, `00:9FD4` |
| Low WRAM mirror | $1F37 | 1 | Bit $40 in this byte enables the additional cleanup after restoration. The backup caller shown here initializes the field to one. | `00:9F6C`, `00:8FF8`, `00:995F` |
| Cleanup direct page | +$00 | 2 | Replacement integer X, computed once as (camera X + $0180) modulo 65536. | `00:A00B`, `00:A02A`, `00:A050`, `00:A076`, `00:A09C` |
| Record selected by a saved list word | +$05 | 2 | Integer X overwritten for addresses in [$10D8,$1318) or [$0B48,$0CC8). No header or queue-count test is made. | `00:A02C`, `00:A052`, `00:A078`, `00:A09E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CFDB` | `34 D8 00` | encoded | `00:D834` | `00:CFDA` | Held item display call. |
| `00:D1FB` | `34 D8 00` | encoded | `00:D834` | `00:D1FA` | Alternate event display call. |
| `29:93D5` | `34 D8 00` | encoded | `00:D834` | `29:93D4` | Capsule body tail jump. |
| `01:CDB2` | `59 D8 00` | encoded | `00:D859` | `01:CDB1` | Overlay tail jump. |
| `29:938F` | `13 D8 00` | encoded | `00:D813` | `29:938E` | Capsule carry-only gate. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Selector $00 appends at $0740 with count $E9. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Selector $02 appends at $0780 with count $EA. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Selector $04 appends at $07C0 with count $EB. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Selector $06 appends at $0800 with count $EC. |
| `00:D897` | `04 D9` | `00` | `00:D904` | `00:D88C` | Selector $08 appends at $0840 with count $ED. |
| `00:D899` | `9B D8` | `00` | `00:D89B` | `00:D88C` | Selector $0A or a negative value appends at $0700 with count $E8. |
| `00:9F73` | `9D 9F` | `00` | `00:9F9D` | `00:9F72` | Bank-local call to save the display list storage. |
| `00:8FF6` | `BC 9F` | `00` | `00:9FBC` | `00:8FF5` | First bank-local list restoration call. |
| `00:995D` | `BC 9F` | `00` | `00:9FBC` | `00:995C` | Second bank-local list restoration call. |
| `00:8FFE` | `95 A1` | `00` | `00:A195` | `00:8FFD` | Conditional cleanup after the first restoration. |
| `00:9965` | `95 A1` | `00` | `00:A195` | `00:9964` | Conditional cleanup after the second restoration. |
| `00:A1CA` | `03 A0` | `00` | `00:A003` | `00:A1C9` | Same-bank cleanup tail jump after restoring the list snapshot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CFC3

Held item pass establishes the slot direct page and separates status classes.

```asm
; Source    M   X   Instruction       Interpretation
00:CFC3   8   8   REP #$20          ; Use word A to load an initial slot address.
00:CFC5  16   8   LDA #$1518
00:CFC8  16   8   TCD               ; TCD installs the current object base. Subsequent iterations reenter here.
00:CFC9  16   8   SEP #$30          ; Both A and indices are explicitly byte-sized.
00:CFCB   8   8   LDA $00
00:CFCD   8   8   BEQ $00:CFDE      ; A zero header byte skips the object.
00:CFCF   8   8   BPL $00:CFD6      ; Positive status enters the prior-marker test.
00:CFD1   8   8   JSR $CFFB         ; Negative status calls the type handler instead.
00:CFD4   8   8   BRA $00:CFDE      ; Bypass the display-only path.
```

### 00:CFD6

Retest held items only when prior marker bit 7 is set.

```asm
; Source    M   X   Instruction       Interpretation
00:CFD6   8   8   LDA $0E           ; Read the previous value of slot +$0E.
00:CFD8   8   8   BPL $00:CFDE      ; Bit 7 clear bypasses even the camera test.
00:CFDA   8   8   JSL $00D834       ; Call the wide admission and enqueue service.
```

### 00:D1E3

The alternate event loop uses a different first slot but the same three status classes.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD               ; Begin with D=$0D18 and install the current slot address on each pass.
00:D1E9  16   8   SEP #$30          ; Force byte A and byte indices.
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Skip a free slot.
00:D1EF   8   8   BPL $00:D1F6      ; Positive status checks +$0E instead of running the type handler.
00:D1F1   8   8   JSR $D21B         ; Negative status dispatches the object's own code.
00:D1F4   8   8   BRA $00:D1FE      ; Continue without the separate display call.
```

### 00:D1F6

Retest previously marked positive event slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; Skip the service if bit 7 was clear.
00:D1FA   8   8   JSL $00D834       ; Call the same wide test used by held items.
```

### 29:93D0

An active capsule body uses the wide path directly.

```asm
; Source    M   X   Instruction       Interpretation
29:93D0   8   8   JSL $08C9B8       ; Request graphics after body dispatch.
29:93D4   8   8   JML $00D834       ; Tail-call the wide gate without the held-loop bit test.
```

### 01:CDAD

Actor $4E chooses the narrower gate.

```asm
; Source    M   X   Instruction       Interpretation
01:CDAD   8   8   JSL $08C9B8       ; Request overlay graphics.
01:CDB1   8   8   JML $00D859       ; Tail-call the narrow admission path.
```

### 29:938E

Distinguish the capsule's earlier carry-only test.

```asm
; Source    M   X   Instruction       Interpretation
29:938E   8   8   JSL $00D813       ; Ask for the separate outside-window result.
29:9392   8   8   BCC $29:9398      ; Carry clear continues normal processing.
29:9394   8   8   JML $00DB4B       ; Carry set takes the alternate object path.
```

### 00:D813

Return carry set for a point outside the separate horizontal or vertical range.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Widen A while retaining the caller's index width.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Compute object X minus camera X in 16-bit arithmetic.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Add 64 with carry cleared.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Reject if unsigned biased X is at least 384. Accepted signed X deltas are -64 through 319.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Form the corresponding Y delta.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Biased Y must be below 352 to clear carry. Accepted Y deltas are -64 through 287.
00:D831  16   8   SEP #$20          ; Narrow A without changing carry. This helper does not touch +$0E or a queue.
00:D833   8   8   RTL
```

### 00:D834

Wide admission requires X in [-96,351] and Y in [-80,303] relative to the camera.

```asm
; Source    M   X   Instruction       Interpretation
00:D834   8   8   REP #$20          ; Switch to word A for integer positions. The following SEC starts a subtraction without borrow.
00:D836  16   8   SEC
00:D837  16   8   LDA $05
00:D839  16   8   SBC $1E5D         ; Subtract camera X from slot +$05 modulo 65536.
00:D83C  16   8   CLC
00:D83D  16   8   ADC #$0060        ; Bias X by 96 after clearing carry.
00:D840  16   8   CMP #$01C0
00:D843  16   8   BCS $00:D854      ; Unsigned biased X at least 448 rejects immediately, including equality.
00:D845  16   8   SEC
00:D846  16   8   LDA $08
00:D848  16   8   SBC $1E60         ; Subtract camera Y from slot +$08.
00:D84B  16   8   CLC
00:D84C  16   8   ADC #$0050        ; Bias Y by 80 after clearing carry.
00:D84F  16   8   CMP #$0180
00:D852  16   8   BCC $00:D87E      ; Unsigned biased Y below 384 enters shared acceptance. Equality fails.
00:D854  16   8   SEP #$20          ; Both failure paths return to byte A.
00:D856   8   8   STZ $0E           ; Clear the complete marker byte without freeing the slot.
00:D858   8   8   RTL
```

### 00:D859

Narrow admission requires X in [-32,287] and Y in [-16,239] relative to the camera.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20          ; Use the same 16-bit wrapped arithmetic with smaller margins.
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020        ; Bias X by 32.
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject biased X greater than or equal to 320.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010        ; Bias Y by 16.
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Admit only biased Y below 256.
00:D879  16   8   SEP #$20          ; Narrow A on rejection.
00:D87B   8   8   STZ $0E           ; Clear the marker. No list count is modified.
00:D87D   8   8   RTL
```

### 00:D87E

Mark an accepted slot before dispatching by queue selector.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20          ; Both successful gates arrive with 16-bit A and immediately narrow it.
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Replace +$0E with $81 even if the chosen queue will be full.
00:D884   8   8   SEP #$30          ; Force byte A and byte indices.
00:D886   8   8   LDX $12           ; Load +$12 as a byte offset, with no doubling.
00:D888   8   8   BPL $00:D88C      ; Values $00..$7F are used directly. Only even offsets $00..$0A are defined by the six entries.
00:D88A   8   8   LDX #$0A          ; Any negative byte ($80..$FF) becomes offset $0A.
00:D88C   8   8   JMP ($D88F,X)     ; Read the 16-bit handler in program bank $00. The first entry selects the second physical list.
```

### 00:D89B

Append the slot base to the $0700 list for selector $0A or a negative selector.

```asm
; Source    M   X   Instruction       Interpretation
00:D89B   8   8   LDA $00E8         ; Read the unsigned byte count at $00E8.
00:D89E   8   8   CMP #$20
00:D8A0   8   8   BCS $00:D8AF      ; A count of 32 or more returns immediately. The prior $81 marker remains set.
00:D8A2   8   8   ASL A             ; Double the old count to a byte offset from 0 through 62.
00:D8A3   8   8   TAX
00:D8A4   8   8   REP #$20
00:D8A6  16   8   TDC               ; TDC supplies the current 16-bit slot base, without a bank byte.
00:D8A7  16   8   STA $0700,X       ; Write that word at $0700 + twice the old count.
00:D8AA  16   8   SEP #$20
00:D8AC   8   8   INC $00E8         ; Increment $00E8 only after the word store, with A back in byte mode.
00:D8AF   8   8   RTL
```

### 00:D8B0

Append the slot base to the $0740 list for selector $00.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9         ; Read the unsigned byte count at $00E9.
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; A count of 32 or more returns immediately. The prior $81 marker remains set.
00:D8B7   8   8   ASL A             ; Double the old count to a byte offset from 0 through 62.
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC               ; TDC supplies the current 16-bit slot base, without a bank byte.
00:D8BC  16   8   STA $0740,X       ; Write that word at $0740 + twice the old count.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Increment $00E9 only after the word store, with A back in byte mode.
00:D8C4   8   8   RTL
```

### 00:D8C5

Append the slot base to the $0780 list for selector $02.

```asm
; Source    M   X   Instruction       Interpretation
00:D8C5   8   8   LDA $00EA         ; Read the unsigned byte count at $00EA.
00:D8C8   8   8   CMP #$20
00:D8CA   8   8   BCS $00:D8D9      ; A count of 32 or more returns immediately. The prior $81 marker remains set.
00:D8CC   8   8   ASL A             ; Double the old count to a byte offset from 0 through 62.
00:D8CD   8   8   TAX
00:D8CE   8   8   REP #$20
00:D8D0  16   8   TDC               ; TDC supplies the current 16-bit slot base, without a bank byte.
00:D8D1  16   8   STA $0780,X       ; Write that word at $0780 + twice the old count.
00:D8D4  16   8   SEP #$20
00:D8D6   8   8   INC $00EA         ; Increment $00EA only after the word store, with A back in byte mode.
00:D8D9   8   8   RTL
```

### 00:D8DA

Append the slot base to the $07C0 list for selector $04.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB         ; Read the unsigned byte count at $00EB.
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; A count of 32 or more returns immediately. The prior $81 marker remains set.
00:D8E1   8   8   ASL A             ; Double the old count to a byte offset from 0 through 62.
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC               ; TDC supplies the current 16-bit slot base, without a bank byte.
00:D8E6  16   8   STA $07C0,X       ; Write that word at $07C0 + twice the old count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Increment $00EB only after the word store, with A back in byte mode.
00:D8EE   8   8   RTL
```

### 00:D8EF

Append the slot base to the $0800 list for selector $06.

```asm
; Source    M   X   Instruction       Interpretation
00:D8EF   8   8   LDA $00EC         ; Read the unsigned byte count at $00EC.
00:D8F2   8   8   CMP #$20
00:D8F4   8   8   BCS $00:D903      ; A count of 32 or more returns immediately. The prior $81 marker remains set.
00:D8F6   8   8   ASL A             ; Double the old count to a byte offset from 0 through 62.
00:D8F7   8   8   TAX
00:D8F8   8   8   REP #$20
00:D8FA  16   8   TDC               ; TDC supplies the current 16-bit slot base, without a bank byte.
00:D8FB  16   8   STA $0800,X       ; Write that word at $0800 + twice the old count.
00:D8FE  16   8   SEP #$20
00:D900   8   8   INC $00EC         ; Increment $00EC only after the word store, with A back in byte mode.
00:D903   8   8   RTL
```

### 00:D904

Append the slot base to the $0840 list for selector $08.

```asm
; Source    M   X   Instruction       Interpretation
00:D904   8   8   LDA $00ED         ; Read the unsigned byte count at $00ED.
00:D907   8   8   CMP #$20
00:D909   8   8   BCS $00:D918      ; A count of 32 or more returns immediately. The prior $81 marker remains set.
00:D90B   8   8   ASL A             ; Double the old count to a byte offset from 0 through 62.
00:D90C   8   8   TAX
00:D90D   8   8   REP #$20
00:D90F  16   8   TDC               ; TDC supplies the current 16-bit slot base, without a bank byte.
00:D910  16   8   STA $0840,X       ; Write that word at $0840 + twice the old count.
00:D913  16   8   SEP #$20
00:D915   8   8   INC $00ED         ; Increment $00ED only after the word store, with A back in byte mode.
00:D918   8   8   RTL
```

### 00:9F6A

Capture the list state before another entity pass.

```asm
; Source    M   X   Instruction       Interpretation
00:9F6A   8   8   LDA #$01
00:9F6C   8   8   STA $1F37         ; Set $1F37 to one on this entry.
00:9F6F   8   8   STZ $1F24         ; Clear $1F24.
00:9F72   8   8   JSR $9F9D         ; Back up the count region and six pointer lists.
00:9F75   8   8   JSR $D25A         ; Enter the shared entity pass after backup.
```

### 00:9F9D

Save the count region and 384 pointer bytes to bank $7F.

```asm
; Source    M   X   Instruction       Interpretation
00:9F9D   8   8   PHB               ; Preserve the data bank because each MVN updates it.
00:9F9E   8   8   REP #$30          ; Select word A, X and Y for both moves.
00:9FA0  16  16   LDX #$00E2
00:9FA3  16  16   LDY #$B400
00:9FA6  16  16   LDA #$000B        ; MVN uses count minus one, so $000B transfers 12 bytes.
00:9FA9  16  16   MVN $00,$7F       ; Operand byte order is destination $7F then source $00. Copy $00:E2..ED, including all six queue counts, to $7F:B400..B40B.
00:9FAC  16  16   LDX #$0700
00:9FAF  16  16   LDY #$B40C
00:9FB2  16  16   LDA #$017F        ; $017F means 384 bytes, matching six $40-byte lists.
00:9FB5  16  16   MVN $00,$7F       ; Copy $00:0700..087F to $7F:B40C..B58B regardless of the counts.
00:9FB8  16  16   SEP #$30          ; Return to byte A and indices.
00:9FBA   8   8   PLB               ; Restore the caller's data bank.
00:9FBB   8   8   RTS
```

### 00:8FF0

Restore list state and conditionally run the displacement cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:8FF0   8   8   LDA #$01
00:8FF2   8   8   STA $1F71         ; Set $1F71 to one before restoration.
00:8FF5   8   8   JSR $9FBC         ; Call the inverse block moves.
00:8FF8   8   8   BIT $1F37         ; BIT puts bit 6 of $1F37 into V.
00:8FFB   8   8   BVC $00:9000      ; Skip cleanup when bit 6 is clear.
00:8FFD   8   8   JSR $A195         ; Run cleanup when the tested bit is set.
00:9000   8   8   JSR $D25A         ; Proceed to the entity pass.
```

### 00:9957

A second entry performs the same conditional restoration sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9957   8   8   LDA #$01
00:9959   8   8   STA $1F71         ; Set $1F71 before the copy.
00:995C   8   8   JSR $9FBC         ; Restore counts and all pointer cells.
00:995F   8   8   BIT $1F37
00:9962   8   8   BVC $00:9967      ; If $1F37 bit 6 is clear go directly to the entity pass.
00:9964   8   8   JSR $A195         ; Otherwise call the same cleanup.
00:9967   8   8   JSR $D25A         ; Resume the entity pass.
```

### 00:9FBC

Restore the entire snapshot, including pointer cells above the active counts.

```asm
; Source    M   X   Instruction       Interpretation
00:9FBC   8   8   PHB               ; Preserve DBR across both MVN instructions.
00:9FBD   8   8   REP #$30          ; Use word A and indices.
00:9FBF  16  16   LDX #$B400
00:9FC2  16  16   LDY #$00E2
00:9FC5  16  16   LDA #$000B
00:9FC8  16  16   MVN $7F,$00       ; Copy 12 bytes from $7F:B400 to $00:00E2. The first encoded bank byte is now destination $00.
00:9FCB  16  16   LDX #$B40C
00:9FCE  16  16   LDY #$0700
00:9FD1  16  16   LDA #$017F
00:9FD4  16  16   MVN $7F,$00       ; Copy all $180 bytes from $7F:B40C to $00:0700.
00:9FD7  16  16   SEP #$30          ; Narrow both A and indices.
00:9FD9   8   8   PLB               ; Restore DBR.
00:9FDA   8   8   RTS
```

### 00:A195

Both arms of the cleanup converge on a direct jump into the list scan.

```asm
; Source    M   X   Instruction       Interpretation
00:A195   8   8   LDA $0A66
00:A198   8   8   BNE $00:A1B8      ; A nonzero $0A66 bypasses the palette and four local resets, but still reaches the scan.
00:A19A   8   8   REP #$31          ; Widen A and indices, clear carry.
00:A19C  16  16   LDA $0A0B
00:A19F  16  16   AND #$00FF        ; Isolate the selected weapon byte.
00:A1A2  16  16   ADC #$0100
00:A1A5  16  16   TAY
00:A1A6  16  16   JSL $018011       ; Request the palette indexed by $0100 plus that byte. The service saves P at entry.
00:A1AA  16  16   SEP #$30          ; Restore byte widths locally.
00:A1AC   8   8   STZ $0A33         ; Start clearing $0A33, $0A32, $0A66 and $0A67 on this path.
00:A1AF   8   8   STZ $0A32
00:A1B2   8   8   STZ $0A66
00:A1B5   8   8   STZ $0A67
00:A1B8   8   8   STZ $1F45         ; Both paths clear $1F45, $1F32, $1F64 and $1F35.
00:A1BB   8   8   STZ $1F32
00:A1BE   8   8   STZ $1F64
00:A1C1   8   8   STZ $1F35
00:A1C4   8   8   LDA #$04
00:A1C6   8   8   TRB $0A7D         ; Reset bit $04 of $0A7D.
00:A1C9   8   8   JMP $A003         ; Tail-jump into a scan of the four middle lists. Its RTS returns to the restore caller.
```

### 00:A003

Create the replacement world X integer in direct-page scratch.

```asm
; Source    M   X   Instruction       Interpretation
00:A003   8   8   REP #$31          ; REP #$31 selects word A and indices and clears carry.
00:A005  16  16   LDA $1E5D
00:A008  16  16   ADC #$0180        ; Add 384 to the camera X word modulo 65536. This is beyond the wide gate's +351 maximum.
00:A00B  16  16   STA $00           ; Save that integer in direct-page scratch for all four loops.
```

### 00:A00D

Inspect all 32 words of the $0740 list in descending order.

```asm
; Source    M   X   Instruction       Interpretation
00:A00D  16  16   LDX #$003E        ; Start at byte offset $003E, the last complete word. No queue count is read.
00:A010  16  16   LDA $0740,X       ; Read a 16-bit slot base from $0740 + X.
00:A013  16  16   CMP #$10D8
00:A016  16  16   BCC $00:A01F      ; Below $10D8, try the second range.
00:A018  16  16   CMP #$1318
00:A01B  16  16   BCS $00:A01F      ; At or above $1318, fall through to the second range check.
00:A01D  16  16   BRA $00:A029      ; A pointer in [$10D8,$1318) goes directly to the write.
```

### 00:A01F

Apply the other range test and move eligible records referenced by $0740.

```asm
; Source    M   X   Instruction       Interpretation
00:A01F  16  16   CMP #$0B48
00:A022  16  16   BCC $00:A02F      ; Below $0B48, skip this cell.
00:A024  16  16   CMP #$0CC8
00:A027  16  16   BCS $00:A02F      ; At or above $0CC8, skip it. The second accepted interval is [$0B48,$0CC8).
00:A029  16  16   TAY               ; Use the qualifying slot word as an absolute Y offset, without checking alignment or current occupancy.
00:A02A  16  16   LDA $00
00:A02C  16  16   STA $0005,Y       ; Replace integer X at slot +$05 with the saved camera X plus 384. Fractional X is untouched.
00:A02F  16  16   DEX
00:A030  16  16   DEX
00:A031  16  16   BPL $00:A010      ; Step back two bytes while X is nonnegative. Offset zero is processed.
```

### 00:A033

Inspect all 32 words of the $0780 list in descending order.

```asm
; Source    M   X   Instruction       Interpretation
00:A033  16  16   LDX #$003E        ; Start at byte offset $003E, the last complete word. No queue count is read.
00:A036  16  16   LDA $0780,X       ; Read a 16-bit slot base from $0780 + X.
00:A039  16  16   CMP #$10D8
00:A03C  16  16   BCC $00:A045      ; Below $10D8, try the second range.
00:A03E  16  16   CMP #$1318
00:A041  16  16   BCS $00:A045      ; At or above $1318, fall through to the second range check.
00:A043  16  16   BRA $00:A04F      ; A pointer in [$10D8,$1318) goes directly to the write.
```

### 00:A045

Apply the other range test and move eligible records referenced by $0780.

```asm
; Source    M   X   Instruction       Interpretation
00:A045  16  16   CMP #$0B48
00:A048  16  16   BCC $00:A055      ; Below $0B48, skip this cell.
00:A04A  16  16   CMP #$0CC8
00:A04D  16  16   BCS $00:A055      ; At or above $0CC8, skip it. The second accepted interval is [$0B48,$0CC8).
00:A04F  16  16   TAY               ; Use the qualifying slot word as an absolute Y offset, without checking alignment or current occupancy.
00:A050  16  16   LDA $00
00:A052  16  16   STA $0005,Y       ; Replace integer X at slot +$05 with the saved camera X plus 384. Fractional X is untouched.
00:A055  16  16   DEX
00:A056  16  16   DEX
00:A057  16  16   BPL $00:A036      ; Step back two bytes while X is nonnegative. Offset zero is processed.
```

### 00:A059

Inspect all 32 words of the $07C0 list in descending order.

```asm
; Source    M   X   Instruction       Interpretation
00:A059  16  16   LDX #$003E        ; Start at byte offset $003E, the last complete word. No queue count is read.
00:A05C  16  16   LDA $07C0,X       ; Read a 16-bit slot base from $07C0 + X.
00:A05F  16  16   CMP #$10D8
00:A062  16  16   BCC $00:A06B      ; Below $10D8, try the second range.
00:A064  16  16   CMP #$1318
00:A067  16  16   BCS $00:A06B      ; At or above $1318, fall through to the second range check.
00:A069  16  16   BRA $00:A075      ; A pointer in [$10D8,$1318) goes directly to the write.
```

### 00:A06B

Apply the other range test and move eligible records referenced by $07C0.

```asm
; Source    M   X   Instruction       Interpretation
00:A06B  16  16   CMP #$0B48
00:A06E  16  16   BCC $00:A07B      ; Below $0B48, skip this cell.
00:A070  16  16   CMP #$0CC8
00:A073  16  16   BCS $00:A07B      ; At or above $0CC8, skip it. The second accepted interval is [$0B48,$0CC8).
00:A075  16  16   TAY               ; Use the qualifying slot word as an absolute Y offset, without checking alignment or current occupancy.
00:A076  16  16   LDA $00
00:A078  16  16   STA $0005,Y       ; Replace integer X at slot +$05 with the saved camera X plus 384. Fractional X is untouched.
00:A07B  16  16   DEX
00:A07C  16  16   DEX
00:A07D  16  16   BPL $00:A05C      ; Step back two bytes while X is nonnegative. Offset zero is processed.
```

### 00:A07F

Inspect all 32 words of the $0800 list in descending order.

```asm
; Source    M   X   Instruction       Interpretation
00:A07F  16  16   LDX #$003E        ; Start at byte offset $003E, the last complete word. No queue count is read.
00:A082  16  16   LDA $0800,X       ; Read a 16-bit slot base from $0800 + X.
00:A085  16  16   CMP #$10D8
00:A088  16  16   BCC $00:A091      ; Below $10D8, try the second range.
00:A08A  16  16   CMP #$1318
00:A08D  16  16   BCS $00:A091      ; At or above $1318, fall through to the second range check.
00:A08F  16  16   BRA $00:A09B      ; A pointer in [$10D8,$1318) goes directly to the write.
```

### 00:A091

Apply the other range test and move eligible records referenced by $0800.

```asm
; Source    M   X   Instruction       Interpretation
00:A091  16  16   CMP #$0B48
00:A094  16  16   BCC $00:A0A1      ; Below $0B48, skip this cell.
00:A096  16  16   CMP #$0CC8
00:A099  16  16   BCS $00:A0A1      ; At or above $0CC8, skip it. The second accepted interval is [$0B48,$0CC8).
00:A09B  16  16   TAY               ; Use the qualifying slot word as an absolute Y offset, without checking alignment or current occupancy.
00:A09C  16  16   LDA $00
00:A09E  16  16   STA $0005,Y       ; Replace integer X at slot +$05 with the saved camera X plus 384. Fractional X is untouched.
00:A0A1  16  16   DEX
00:A0A2  16  16   DEX
00:A0A3  16  16   BPL $00:A082      ; Step back two bytes while X is nonnegative. Offset zero is processed.
```

### 00:A0A5

Return from the four-list scan.

```asm
; Source    M   X   Instruction       Interpretation
00:A0A5  16  16   SEP #$30          ; Restore byte A and indices after the last list.
00:A0A7   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `tools/parity/extract_x2_giga_crush.py`
- `tools/parity/extract_x2_capsule_world.py`
- `XSharp.Tests/NativeX2CapsuleOverlayMachine.cs`
- `XSharp.Tests/X2OverdriveRunnerControlTests.cs`
- `XSharp/Engine/Players/X2ArmorCapsuleWorldControl.cs`

## Open questions

- XSharp.Tests/NativeX2CapsuleOverlayMachine.cs stops at $00:D859 with Draw=true. That test boundary does not execute the camera gate, slot marker update or capacity checks. X2ArmorCapsuleWorldControl reports a draw request independently of this native queue.
- No live scheduler or display trace. Queue consumption order, clearing between passes, final OAM contents and the visual effects of saturation or repeated pointers were not established.
- The standard low WRAM mirror is assumed for absolute addresses. The displacement path checks numeric ranges only. The identities and liveness of all referenced records, the reason for the cleanup flag and whether unused cells hold stale values remain unverified.
