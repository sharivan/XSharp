# X1 — Camera-relative BG3 window with indirect HDMA

X1 USA 1.0, headerless SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The type 2 directory points to a two-state window controller. A busy bit can reject a fresh event. Otherwise it fills WRAM, queues a VRAM transfer, sets display controls, reserves a seven-byte HDMA descriptor and projects fixed world bounds into window coordinates. Setup immediately computes the first table. Subsequent visits update that table before considering retirement. The fixed-region test and the event-origin test must both report outside before display cleanup. None of the 417 type 2 placements in the 13 surveyed X1 streams uses this ID. The code alone establishes no active stage. In test_x1_window_bounds the artificial event is dispatched through $80:F61E. The ROM reads all four bounds, updates the proposed display list and publishes channel 7. The 417 type 2 placements remain a negative control.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page at $1D08 + $10 * i, 0 <= i < 16 | +$01 | 1 | Primary state used as a byte offset into the program-bank word table. Zero initializes and two updates. There is no local masking or range check. | `87:F8A0`, `87:F8A2`, `87:F8A9`, `87:F8F6` |
| Type 2 direct page at $1D08 + $10 * i, 0 <= i < 16 | +$02 | 1 | Byte offset of the selected HDMA descriptor. Valid offsets in the seven-record display scan are 0, 7, 14, 21, 28, 35 and 42. | `87:F952`, `87:F8E2`, `87:F8E4` |
| Type 2 direct page at $1D08 + $10 * i, 0 <= i < 16 | +$05 | 2 | Event X coordinate in pixels. The $82:806E origin test subtracts camera left and adds 64 before the unsigned comparison. | `87:F8B1` |
| Type 2 direct page at $1D08 + $10 * i, 0 <= i < 16 | +$08 | 2 | Event Y coordinate in pixels. The same origin test reads this only when the horizontal offset passes. | `87:F8B1` |
| Type 2 direct page at $1D08 + $10 * i, 0 <= i < 16 | +$0C | 2 | Optional offset in bank $7E. Shared release at $82:8387 clears the byte at this offset when the word is nonzero. | `87:F8E7`, `87:F8EC` |
| Shared low WRAM | $1F2C | 1 | Bit 7 rejects an uninitialized slot if already set. Initialization sets the bit. Ordinary retirement clears it, whereas rejection leaves it set. | `87:F8A4`, `87:F8A7`, `87:F8FA`, `87:F8B9` |
| Shared low WRAM | $1E4D | 2 | Camera left in pixels. The projected rectangle intersects horizontally for X 2049 through 2911. The wider check uses different limits. | `87:F997`, `87:F9A9`, `87:FA9C`, `87:FAB1` |
| Shared low WRAM | $1E50 | 2 | Camera top in pixels. The visible projection path accepts Y 384 through 719. The lower overflow rule applies through 495. | `87:F9D3`, `87:F9E5`, `87:FAB6`, `87:FACB` |
| ROM at DBR $86 | $E471 | 8 | Four consecutive world-coordinate words in pixels. Offsets 0, 2, 4 and 6 store right 2912, left 2304, bottom 720 and top 607. Projection and retirement both use these constants. | `87:F993`, `87:F9B1`, `87:F9CF`, `87:F9E8`, `87:FAA4`, `87:FAA9`, `87:FABE`, `87:FAC3` |
| Shared low WRAM | $0000 | 10 | Temporary words at offsets 0, 2, 4, 6 and 8 for left, right, top, bottom and middle count. The oversized lower band stores 240 in both final words. These are absolute accesses outside the actor direct page. | `87:F9CC`, `87:F9A6`, `87:F9E2`, `87:F9FA`, `87:F9FD`, `87:FA0C`, `87:FA13` |
| Shared low WRAM | $0AA1 | 49 | Seven display descriptors, each seven bytes. The active flag leads mode $41, destination $26, table pointer $00:0AD2 and indirect bank zero. X is a byte offset from the first record. | `87:F946`, `87:F94D`, `87:F956`, `87:F95B`, `87:F960`, `87:F965`, `87:F96A`, `87:F96F`, `87:F972`, `87:F8E4` |
| Staging at $00:0B22 | +$00 | 16 | One to five indirect entries of three bytes followed by zero. Each count is at most 127, followed by either $0AE2 for outside or $0AE4 for inside. The copy at $80:841C moves this block to $00:0AD2 when enabled. | `87:F97F`, `87:F985`, `87:F98B`, `87:FA32`, `87:FA48`, `87:FA5F`, `87:FA75`, `87:FA87`, `87:FA96` |
| Staging at $00:0B22 | +$10 | 4 | The outside left and right bytes are both zero. The next pair gives the clipped left and right. After the display copy these pairs occupy $00:0AE2 and $00:0AE4. The fallback only needs the zero pair. | `87:F979`, `87:FA16`, `87:FA1E`, `87:FA24` |
| Shared low WRAM | $00A3 | 1 | Byte offset to the next free transfer queue entry. The producer advances by eight using byte arithmetic. | `87:FB15`, `87:FB3A`, `87:FB3C` |
| Transfer queue at $0500 | + X | 8 | Control byte, destination VRAM word address, byte count, source address word, source bank. The request uses destination $0800 and size $0800 bytes. Consumer code at $80:8332 and following uses this same stride. | `87:FB1A`, `87:FB22`, `87:FB28`, `87:FB2E`, `87:FB35` |
| WRAM | $7F:D000 | 2048 | Source block filled through the WRAM port as four groups of 256 identical words. The queue entry references this bank and address directly. | `87:FAD8`, `87:FADD`, `87:FAE2`, `87:FAEB`, `87:FAF6`, `87:FB01`, `87:FB0C`, `87:FB2E`, `87:FB35` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F61F` | `A0 F8 87` | encoded | `87:F8A0` | `80:F61E` | The event veneer contains the complete long handler address immediately after the JSL opcode. |
| `87:F8F0` | `F4 F8` | `87` | `87:F8F4` | `87:F8A9` | Offset zero selects initialization. These two state words use program bank $87. |
| `87:F8F2` | `91 F9` | `87` | `87:F991` | `87:F8A9` | Offset two selects the updater. The initialized state also branches here directly on its first visit. |
| `87:F8AD` | `9A FA` | `87` | `87:FA9A` | `87:F8AC` | Same-bank call to the fixed-region test after both state handlers. |
| `87:F8B2` | `6E 80 82` | encoded | `82:806E` | `87:F8B1` | Long call to the slot-origin test made only when the fixed-region check sets carry. |
| `87:F8E8` | `87 83 82` | encoded | `82:8387` | `87:F8E7` | Normal retirement jumps to the shared linked-slot release. |
| `87:F8ED` | `87 83 82` | encoded | `82:8387` | `87:F8EC` | Conflict rejection jumps to the same release without resetting display controls. |
| `87:F8FE` | `D6 FA` | `87` | `87:FAD6` | `87:F8FD` | Initialization calls the WRAM fill and queued-transfer producer in the same bank. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E471` | `036471` | `87:F993` | 1 | 2 | 2 | 2 | Fixed read with reviewed DBR `$86`. World right bound 2912, read by the synthetic type 2 event $08. |
| `86:E473` | `036473` | `87:F9B1` | 1 | 2 | 2 | 2 | Fixed read with reviewed DBR `$86`. World left bound 2304, same controlled dispatch. |
| `86:E475` | `036475` | `87:F9E8` | 1 | 2 | 2 | 2 | Fixed read with reviewed DBR `$86`. World bottom bound 720, same controlled dispatch. |
| `86:E477` | `036477` | `87:F9CF` | 1 | 2 | 2 | 2 | Fixed read with reviewed DBR `$86`. World top bound 607, same controlled dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F61E

The normal and filtered event scans set byte widths at $80:D3B7 and $80:D3D8. They double slot +$0A and use the bank $80 word at $F5B0 plus that byte offset.

```asm
; Source    M   X   Instruction       Interpretation
80:F61E   8   8   JSL $87F8A0       ; The word at $80:F5C0 resolves here for ID $08. Call the handler with D pointing at a 16-byte type 2 slot.
80:F622   8   8   RTS               ; Return to the scan after the handler returns long. The shared release path can leave X wide, but RTS consumes no index operand.
```

### 87:F8A0

Reject a conflicting first visit, otherwise service the state and then test two independent retirement conditions.

```asm
; Source    M   X   Instruction       Interpretation
87:F8A0   8   8   LDX $01           ; Read the byte offset into the two-word program-bank state table.
87:F8A2   8   8   BNE $87:F8A9      ; An initialized slot bypasses the shared busy-bit test.
87:F8A4   8   8   LDA $1F2C         ; Only offset zero checks the sign of the shared byte.
87:F8A7   8   8   BMI $87:F8EC      ; Bit 7 set rejects the new slot without resetting display state or clearing the shared bit.
87:F8A9   8   8   JSR ($F8F0,X)     ; Call initialization for offset zero or the table updater for two. Neither path returns until after building a table. Both return with byte widths.
87:F8AC   8   8   JSR $FA9A         ; Check camera position against the fixed rectangle with margins. The helper restores both byte widths and returns its decision in carry.
87:F8AF   8   8   BCC $87:F8EB      ; Clear carry keeps this event regardless of its own coordinates.
87:F8B1   8   8   JSL $82806E       ; $82:806E computes unsigned 16-bit (slot X minus camera X plus 64) and compares with 384. If smaller, it checks the Y equivalent against 352. It returns byte A and preserves index width.
87:F8B5   8   8   BCC $87:F8EB      ; Clear carry means the event origin remains within X offsets -64 through 319 and Y offsets -64 through 287. Retain the effect even though the fixed-region check failed.
87:F8B7   8   8   LDA #$80
87:F8B9   8   8   TRB $1F2C         ; Both outside checks passed. Clear only bit 7 of the shared byte.
87:F8BC   8   8   LDA #$13
87:F8BE   8   8   STA $00C0         ; Restore the main-screen shadow to $13.
87:F8C1   8   8   STA $212C         ; Write the same value to the main-screen port.
87:F8C4   8   8   STZ $00C1         ; Clear the sub-screen shadow.
87:F8C7   8   8   STZ $212D         ; Clear the sub-screen enable port.
87:F8CA   8   8   STZ $2124         ; Clear the BG3 and BG4 window setting.
87:F8CD   8   8   STZ $00C7         ; Clear its shadow.
87:F8D0   8   8   STZ $2130         ; Reset the first color control.
87:F8D3   8   8   STZ $00C9         ; Reset its shadow.
87:F8D6   8   8   STZ $2131         ; Reset the second color control.
87:F8D9   8   8   STZ $00CA         ; Reset its shadow.
87:F8DC   8   8   STZ $212E         ; Clear main-screen window masking.
87:F8DF   8   8   STZ $00CE         ; Reset the associated shadow.
87:F8E2   8   8   LDX $02           ; Load the saved descriptor byte offset, not an HDMA channel number.
87:F8E4   8   8   STZ $0AA1,X       ; Disable the selected record by clearing its first byte only.
87:F8E7   8   8   JML $828387       ; Tail-call $82:8387. It clears a byte at $7E:[slot +$0C] for a nonzero link, then zeros slot words +$00, +$02 and +$0E.
```

### 87:F8EB

Retain the event after either inside result.

```asm
; Source    M   X   Instruction       Interpretation
87:F8EB   8   8   RTL               ; Leave the descriptor and shared bit in place for a later visit.
```

### 87:F8EC

Reject startup without taking ownership.

```asm
; Source    M   X   Instruction       Interpretation
87:F8EC   8   8   JML $828387       ; Tail-call the same slot release as ordinary retirement, bypassing the display reset.
```

### 87:F8F4

Initial state. Claim the shared bit, queue the WRAM fill for transfer and look for an inactive HDMA record.

```asm
; Source    M   X   Instruction       Interpretation
87:F8F4   8   8   LDA #$02
87:F8F6   8   8   STA $01           ; Set the next state to byte offset two before any resource work.
87:F8F8   8   8   LDA #$80
87:F8FA   8   8   TSB $1F2C         ; Claim bit 7 of $1F2C, preserving every other bit.
87:F8FD   8   8   JSR $FAD6         ; Fill the transfer source and append an eight-byte transfer request. This returns in byte mode.
87:F900   8   8   LDA #$E0
87:F902   8   8   STA $2132         ; Write $E0 to the fixed-color port.
87:F905   8   8   STA $00CB         ; Write the same byte to $00CB. The other two shadows are not written here.
87:F908   8   8   LDA #$01
87:F90A   8   8   STA $2126         ; Initialize the left boundary port to one.
87:F90D   8   8   STZ $2127         ; Initialize the right boundary port to zero.
87:F910   8   8   LDA #$17
87:F912   8   8   STA $00C0         ; Set the main-screen shadow to $17. Unlike teardown this step leaves the hardware write to a separate path.
87:F915   8   8   LDA #$13
87:F917   8   8   STA $00C1         ; Set the sub-screen shadow to $13.
87:F91A   8   8   LDA #$03
87:F91C   8   8   STA $2124         ; Select the BG3 window behavior with $03.
87:F91F   8   8   STA $00C7         ; Mirror that selection.
87:F922   8   8   LDA #$02
87:F924   8   8   STA $2130         ; Set the first color-control register to $02.
87:F927   8   8   STA $00C9         ; Record the corresponding shadow.
87:F92A   8   8   LDA #$7F
87:F92C   8   8   STA $2131         ; Set the second color-control register to $7F.
87:F92F   8   8   STA $00CA         ; Record the corresponding shadow.
87:F932   8   8   LDA #$04
87:F934   8   8   STA $212E         ; Select BG3 for main-screen window masking with bit 2.
87:F937   8   8   STA $00CE         ; Record the masking shadow.
87:F93A   8   8   REP #$20          ; Use word A while clearing the two scroll words.
87:F93C  16   8   STZ $00BE         ; Clear the BG3 vertical scroll shadow.
87:F93F  16   8   STZ $00BC         ; Clear the BG3 horizontal scroll shadow.
87:F942  16   8   SEP #$20          ; Return to byte A for the descriptor scan.
87:F944   8   8   LDX #$00          ; Start at the first descriptor.
87:F946   8   8   LDA $0AA1,X       ; Read the active flag at this offset.
87:F949   8   8   BEQ $87:F952      ; The first zero flag wins.
87:F94B   8   8   TXA
87:F94C   8   8   CLC
87:F94D   8   8   ADC #$07          ; Advance by one seven-byte descriptor in byte arithmetic.
87:F94F   8   8   TAX
87:F950   8   8   BRA $87:F946      ; Repeat with no local end-of-array check. The normal consumer at $80:8281 visits seven records.
```

### 87:F952

Configure an indirect two-register transfer, then update the table on this same visit.

```asm
; Source    M   X   Instruction       Interpretation
87:F952   8   8   STX $02           ; Retain X in the slot for later deactivation.
87:F954   8   8   LDA #$41
87:F956   8   8   STA $0AA2,X       ; Descriptor mode $41 selects indirect HDMA and the two-register transfer pattern.
87:F959   8   8   LDA #$26
87:F95B   8   8   STA $0AA3,X       ; Destination offset $26 starts the pair at $2126 and $2127.
87:F95E   8   8   LDA #$D2
87:F960   8   8   STA $0AA4,X       ; The table address low byte is $D2.
87:F963   8   8   LDA #$0A
87:F965   8   8   STA $0AA5,X       ; The table address high byte is $0A.
87:F968   8   8   LDA #$00
87:F96A   8   8   STA $0AA6,X       ; Set the table bank to zero.
87:F96D   8   8   LDA #$00
87:F96F   8   8   STA $0AA7,X       ; Set the indirect data bank to zero as well.
87:F972   8   8   INC $0AA1,X       ; Activate the previously zero flag only after filling the other six fields.
87:F975   8   8   BRA $87:F991      ; Branch to the regular state without an additional subroutine return address.
```

### 87:F977

Fallback table for a rectangle outside the viewport. Entry comes from word-mode comparisons in the updater.

```asm
; Source    M   X   Instruction       Interpretation
87:F977  16   8   REP #$20          ; Keep A at sixteen bits for overlapping word stores.
87:F979  16   8   STZ $0B32         ; Clear the outside boundary pair in staging memory.
87:F97C  16   8   LDA #$0001
87:F97F  16   8   STA $0B22         ; Start a one-line entry at offset zero.
87:F982  16   8   LDA #$00E2
87:F985  16   8   STA $0B23         ; Overwrite the second byte with the pointer low byte $E2.
87:F988  16   8   LDA #$000A
87:F98B  16   8   STA $0B24         ; Finish the pointer as $0AE2 and write the following zero count. The resulting table has one indirect entry and a terminator.
87:F98E  16   8   SEP #$20          ; Restore byte A before returning.
87:F990   8   8   RTS               ; Return to the fixed-region retirement check even when nothing intersected.
```

### 87:F991

Project the horizontal interval. Camera values are word coordinates. Comparisons use unsigned subtraction flags.

```asm
; Source    M   X   Instruction       Interpretation
87:F991   8   8   REP #$20          ; Widen A only. This is the second table destination and the fall-through target from setup.
87:F993  16   8   LDA $E471         ; Read the world right bound 2912 from $86:E471.
87:F996  16   8   SEC
87:F997  16   8   SBC $1E4D         ; Subtract the camera left coordinate.
87:F99A  16   8   BCC $87:F977      ; Borrow selects the fallback table.
87:F99C  16   8   BEQ $87:F977      ; Equality is also outside at this edge.
87:F99E  16   8   CMP #$0100
87:F9A1  16   8   BCC $87:F9A6      ; Keep positive differences below 256.
87:F9A3  16   8   LDA #$00FF        ; Clamp a larger difference to 255.
87:F9A6  16   8   STA $0002         ; Save the right edge as a word in absolute scratch.
87:F9A9  16   8   LDA $1E4D
87:F9AC  16   8   CLC
87:F9AD  16   8   ADC #$0100        ; Form camera X plus 256 in word arithmetic.
87:F9B0  16   8   SEC
87:F9B1  16   8   SBC $E473         ; Subtract the left bound 2304 from the viewport end.
87:F9B4  16   8   BCC $87:F977      ; Reject a viewport ending before the bound.
87:F9B6  16   8   BEQ $87:F977      ; An end exactly at the left bound is outside too.
87:F9B8  16   8   CMP #$0100
87:F9BB  16   8   BCC $87:F9C2      ; A positive difference below 256 needs conversion to a screen coordinate.
87:F9BD  16   8   LDA #$0000        ; Otherwise clamp the left edge to zero.
87:F9C0  16   8   BRA $87:F9CC      ; Join the common left-edge write.
```

### 87:F9C2

Complete the left edge and evaluate vertical entry.

```asm
; Source    M   X   Instruction       Interpretation
87:F9C2  16   8   STA $0000         ; Save the positive viewport overlap for subtraction.
87:F9C5  16   8   LDA #$0100
87:F9C8  16   8   SEC
87:F9C9  16   8   SBC $0000         ; Compute 256 minus the overlap, equivalent here to 2304 minus camera X.
87:F9CC  16   8   STA $0000         ; Store the projected left edge.
87:F9CF  16   8   LDA $E477         ; Read the upper world bound 607.
87:F9D2  16   8   SEC
87:F9D3  16   8   SBC $1E50         ; Subtract camera Y.
87:F9D6  16   8   BMI $87:F9DF      ; Test the result sign bit, rather than unsigned borrow, for clipping to row zero.
87:F9D8  16   8   CMP #$00E0
87:F9DB  16   8   BCS $87:F977      ; A nonnegative top at 224 or later is outside.
87:F9DD  16   8   BRA $87:F9E2      ; Keep the nonnegative visible top.
```

### 87:F9DF

Test the lower bound. A rectangle extending below the viewport uses a fixed 240-line count.

```asm
; Source    M   X   Instruction       Interpretation
87:F9DF  16   8   LDA #$0000        ; Clamp a negative projected top to zero.
87:F9E2  16   8   STA $0004         ; Save the projected top, zero through 223 on the accepted path.
87:F9E5  16   8   LDA $1E50
87:F9E8  16   8   CMP $E475         ; Compare the camera top with the world bottom 720.
87:F9EB  16   8   BCS $87:F977      ; Equality or greater selects the fallback table.
87:F9ED  16   8   CLC
87:F9EE  16   8   ADC #$00E0        ; Form camera Y plus 224.
87:F9F1  16   8   SEC
87:F9F2  16   8   SBC $E475         ; Subtract the bottom bound.
87:F9F5  16   8   BCS $87:FA02      ; If the bottom fits or equals the viewport end, compute the actual difference.
87:F9F7  16   8   LDA #$00F0
87:F9FA  16   8   STA $0006         ; For a bottom below the viewport, write 240 to bottom scratch.
87:F9FD  16   8   STA $0008         ; Set the middle count itself to 240, independent of the previously calculated top.
87:FA00  16   8   BRA $87:FA16      ; Bypass the normal subtraction of top from bottom.
```

### 87:FA02

Build variable-length indirect records in the staging buffer. Each entry has a line-count byte and a little-endian address word.

```asm
; Source    M   X   Instruction       Interpretation
87:FA02  16   8   STA $0006         ; Save camera Y plus 224 minus world bottom.
87:FA05  16   8   LDA #$00E0
87:FA08  16   8   SEC
87:FA09  16   8   SBC $0006         ; Subtract this excess from 224 for the projected bottom.
87:FA0C  16   8   STA $0006         ; Store bottom in screen coordinates.
87:FA0F  16   8   SEC
87:FA10  16   8   SBC $0004         ; Subtract the clipped top.
87:FA13  16   8   STA $0008         ; Store the interior line count. At camera Y 496 the top is 111 and this count is 113. At Y 495 the other path instead selects 240.
87:FA16  16   8   STZ $0B32         ; Set both outside boundary bytes to zero.
87:FA19  16   8   SEP #$20          ; Return to byte arithmetic. All table stores from here are individual bytes.
87:FA1B   8   8   LDA $0000
87:FA1E   8   8   STA $0B34         ; Write the left edge at staging offset $12.
87:FA21   8   8   LDA $0002
87:FA24   8   8   STA $0B35         ; Write the right edge at offset $13.
87:FA27   8   8   LDY #$00          ; Y is a byte cursor into the table starting at $0B22.
87:FA29   8   8   LDA $0004         ; Use the low byte of the top as the leading outside run length.
87:FA2C   8   8   BEQ $87:FA58      ; Skip a zero top entirely to avoid an early terminator.
87:FA2E   8   8   BPL $87:FA48      ; A positive count through 127 needs one outside record.
87:FA30   8   8   LDA #$7F
87:FA32   8   8   STA $0B22,Y       ; For counts 128 through 223 emit 127 lines first.
87:FA35   8   8   LDA #$E2
87:FA37   8   8   STA $0B23,Y       ; Write the outside pair address low byte.
87:FA3A   8   8   LDA #$0A
87:FA3C   8   8   STA $0B24,Y       ; Complete the address $0AE2. Three increments skip the entire record.
87:FA3F   8   8   INY
87:FA40   8   8   INY
87:FA41   8   8   INY
87:FA42   8   8   LDA $0004
87:FA45   8   8   SEC
87:FA46   8   8   SBC #$7F          ; Remove the 127 lines already represented.
87:FA48   8   8   STA $0B22,Y       ; Write the remaining upper outside count.
87:FA4B   8   8   LDA #$E2
87:FA4D   8   8   STA $0B23,Y       ; Use the low byte of $0AE2 again.
87:FA50   8   8   LDA #$0A
87:FA52   8   8   STA $0B24,Y       ; Finish the outside pointer and advance the cursor by three.
87:FA55   8   8   INY
87:FA56   8   8   INY
87:FA57   8   8   INY
87:FA58   8   8   LDA $0008         ; Load the middle count. The 240-line case also enters here.
87:FA5B   8   8   BPL $87:FA75      ; Values with bit 7 clear fit a single entry.
87:FA5D   8   8   LDA #$7F
87:FA5F   8   8   STA $0B22,Y       ; Start the long middle case with 127 lines.
87:FA62   8   8   LDA #$E4
87:FA64   8   8   STA $0B23,Y       ; The interior pair is two bytes after the outside pair.
87:FA67   8   8   LDA #$0A
87:FA69   8   8   STA $0B24,Y       ; Complete the pointer $0AE4, then advance Y by three.
87:FA6C   8   8   INY
87:FA6D   8   8   INY
87:FA6E   8   8   INY
87:FA6F   8   8   LDA $0008
87:FA72   8   8   SEC
87:FA73   8   8   SBC #$7F          ; The 240-line case leaves 113 lines after this subtraction.
87:FA75   8   8   STA $0B22,Y       ; Write the remaining interior count.
87:FA78   8   8   LDA #$E4
87:FA7A   8   8   STA $0B23,Y       ; Write the interior pointer low byte.
87:FA7D   8   8   LDA #$0A
87:FA7F   8   8   STA $0B24,Y       ; Finish the $0AE4 pointer and advance by three.
87:FA82   8   8   INY
87:FA83   8   8   INY
87:FA84   8   8   INY
87:FA85   8   8   LDA #$01
87:FA87   8   8   STA $0B22,Y       ; Return to the outside pair for one line.
87:FA8A   8   8   LDA #$E2
87:FA8C   8   8   STA $0B23,Y       ; Write the low byte of the outside address.
87:FA8F   8   8   LDA #$0A
87:FA91   8   8   STA $0B24,Y       ; Complete the final pointer to $0AE2.
87:FA94   8   8   LDA #$00
87:FA96   8   8   STA $0B25,Y       ; Append the zero terminator. At most five three-byte entries plus one terminator fit before the outside pair at offset $10.
87:FA99   8   8   RTS               ; Return with byte A and byte indexes, ready for the retirement checks.
```

### 87:FA9A

Check the wider fixed region independently of both viewport intersection and the slot origin.

```asm
; Source    M   X   Instruction       Interpretation
87:FA9A   8   8   REP #$30          ; Widen A and both indexes. Each SEC before subtraction starts an independent unsigned comparison.
87:FA9C  16  16   LDA $1E4D
87:FA9F  16  16   SEC
87:FAA0  16  16   SBC #$0040        ; Form camera X minus 64 modulo 65536.
87:FAA3  16  16   SEC
87:FAA4  16  16   SBC $E471         ; Compare with right bound 2912.
87:FAA7  16  16   BCS $87:FAD3      ; Carry marks a position past the right margin. A wrapped subtraction for camera X below 64 also sets this condition.
87:FAA9  16  16   LDA $E473         ; Load left bound 2304.
87:FAAC  16  16   SEC
87:FAAD  16  16   SBC #$0140        ; Subtract 320 to obtain 1984.
87:FAB0  16  16   SEC
87:FAB1  16  16   SBC $1E4D         ; Compare that threshold with camera X.
87:FAB4  16  16   BCS $87:FAD3      ; Camera X at or below 1984 is outside.
87:FAB6  16  16   LDA $1E50
87:FAB9  16  16   SEC
87:FABA  16  16   SBC #$0040        ; Form camera Y minus 64, also modulo 65536.
87:FABD  16  16   SEC
87:FABE  16  16   SBC $E475         ; Compare with bottom 720.
87:FAC1  16  16   BCS $87:FAD3      ; The lower outside threshold is 784 for ordinary camera coordinates.
87:FAC3  16  16   LDA $E477         ; Load the upper bound 607.
87:FAC6  16  16   SEC
87:FAC7  16  16   SBC #$0140        ; Subtract 320 here too, giving 287.
87:FACA  16  16   SEC
87:FACB  16  16   SBC $1E50         ; Compare that threshold with camera Y.
87:FACE  16  16   BCS $87:FAD3      ; Camera Y at or below 287 is outside.
87:FAD0  16  16   SEP #$30          ; Clear carry from the final comparison survives SEP. The retained rectangle spans X 1985 through 2975 and Y 288 through 783 inclusive.
87:FAD2   8   8   RTS               ; Return clear to skip the slot-origin test.
```

### 87:FAD3

Return to the caller with the outside result.

```asm
; Source    M   X   Instruction       Interpretation
87:FAD3  16  16   SEP #$30          ; Restore byte widths without changing the set carry flag.
87:FAD5   8   8   RTS               ; The caller now checks the event origin before releasing anything.
```

### 87:FAD6

Prepare a constant WRAM block and append its transfer request to the shared queue.

```asm
; Source    M   X   Instruction       Interpretation
87:FAD6   8   8   LDA #$7F
87:FAD8   8   8   STA $2183         ; Set the WRAM port bank selector. Its low bit selects the upper 64 KiB.
87:FADB   8   8   LDA #$D0
87:FADD   8   8   STA $2182         ; Set the high address byte to $D0.
87:FAE0   8   8   LDA #$00
87:FAE2   8   8   STA $2181         ; Set the low byte to zero. The queued source later confirms $7F:D000.
87:FAE5   8   8   LDA #$17
87:FAE7   8   8   LDX #$30
87:FAE9   8   8   LDY #$00          ; Initialize the decrementing byte count to zero. The loop executes before decrement, so each group writes 256 pairs.
87:FAEB   8   8   STA $2180         ; Write the constant low byte through the auto-increment port.
87:FAEE   8   8   STX $2180         ; Write the constant high byte through the same port.
87:FAF1   8   8   DEY
87:FAF2   8   8   BNE $87:FAEB      ; Loop through the first 512 bytes.
87:FAF4   8   8   LDY #$00
87:FAF6   8   8   STA $2180         ; Begin each pair in group two.
87:FAF9   8   8   STX $2180         ; Complete the pair.
87:FAFC   8   8   DEY
87:FAFD   8   8   BNE $87:FAF6      ; Finish the second 512-byte group.
87:FAFF   8   8   LDY #$00
87:FB01   8   8   STA $2180         ; Begin each pair in group three.
87:FB04   8   8   STX $2180         ; Complete the pair.
87:FB07   8   8   DEY
87:FB08   8   8   BNE $87:FB01      ; Finish the third 512-byte group.
87:FB0A   8   8   LDY #$00
87:FB0C   8   8   STA $2180         ; Begin each pair in group four.
87:FB0F   8   8   STX $2180         ; Complete the pair.
87:FB12   8   8   DEY
87:FB13   8   8   BNE $87:FB0C      ; Finish the last group. The four loops write 2048 bytes altogether.
87:FB15   8   8   LDX $00A3         ; Read a byte offset into the transfer queue.
87:FB18   8   8   LDA #$00
87:FB1A   8   8   STA $0500,X       ; Write the transfer control byte zero.
87:FB1D   8   8   REP #$20          ; Widen A for the three unaligned queue words, leaving X at eight bits.
87:FB1F  16   8   LDA #$0800
87:FB22  16   8   STA $0501,X       ; Set the destination VRAM word address to $0800.
87:FB25  16   8   LDA #$0800
87:FB28  16   8   STA $0503,X       ; Set the byte transfer length to $0800.
87:FB2B  16   8   LDA #$D000
87:FB2E  16   8   STA $0505,X       ; Write source address $D000.
87:FB31  16   8   SEP #$20          ; Restore byte A.
87:FB33   8   8   LDA #$7F
87:FB35   8   8   STA $0507,X       ; Write the source bank $7F.
87:FB38   8   8   TXA
87:FB39   8   8   CLC
87:FB3A   8   8   ADC #$08          ; Advance the queue cursor by one eight-byte record.
87:FB3C   8   8   STA $00A3         ; Publish the new cursor. This append does not itself perform the VRAM transfer.
87:FB3F   8   8   RTS               ; Return to display setup with eight-bit A and indexes.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-chameleon-arena.md`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `tools/parity/test_x1_window_bounds.py`
- `tools/parity/native_x1_stage_composition.py`

## Open questions

- An active slot at $1D08 with ID $08, synthetic origin (2336,641) and a controlled rearm byte enters the real dispatcher. No surveyed placement uses this ID. A search for JSL $87:F8A0 found only $80:F61E. The JSL $82:8307 producers at $82:C35C, $82:F0B6, $82:F0F7 and $83:FE75 write other IDs. An indirect constructor, a stage and a live trigger for this display remain unverified. The handler never directly reads +$0B.
- CameraEventSpawner models the X1 event pool. The pool alone cannot establish that a stage needs this unplaced effect. Running a seeded slot does not imply a visible XSharp discrepancy. Do not attach the projected bounds to the stage 02 pool or the normal stage 06 water markers without independent evidence.
- DBR $86 is supplied at dispatch. The probe sees low and high bytes of $86:E471..E478 (file $036471..036478) in the projection and again at $87:FA9A. With camera (2176,512) the pending indirect list selects $0AE2 for 95 lines, $0AE4 for 113, then $0AE2 for one, followed by zero. The two pairs are (0,0) and (128,255). Running $80:83D9 copies the list and both pairs from $0B22 to $0AD2, programs channel 7 with mode $41, BBAD $26, bank zero and indirect bank zero. No pixel output or scanline phase is inferred.
- The descriptor scan has no visible seven-record limit or failure return. The queue append likewise has no local capacity check. Availability of both resources, sharing of the staging buffer and preservation of unrelated display state in real play were not tested. No other ROM revision was checked.
- Horizontal camera positions 2048 and 2912 select only the outside pair. At 2049 and 2911 the inside pairs are (255,255) and (0,1). Vertical positions 383 and 720 are also outside. At 384 the leading 223 and forced inside count 240 each split into two runs. At 496 the runs are 111,113,1. At 719 a single inside line precedes the closing outside line. Only the requested run lengths are checked.
- With the selected origin, X 1984 and 2976 or Y 287 and 784 release the descriptor and rearm. One pixel inward keeps it. At X 2976 a synthetic origin X 3008 retains the controller since the second test then passes. A busy $1F2C bit 7 rejects initialization without clearing the owner. The setup writes 2048 bytes to $2180 after setting the WRAM address and the CPU requests a $0800-byte DMA from $7F:D000 to VRAM word $0800 with VMAIN zero. The MMIO trace logs port writes and never emulates the WRAM address counter or performs the DMA.
