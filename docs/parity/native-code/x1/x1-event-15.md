# X1 — Dynamic resource line crossings and rearming

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 2 IDs $15 through $1A share a two-stage dispatcher. Each clean slot records the player's side on entry. Subsequent changes select the high parameter nibble on a negative coordinate difference or the low nibble on a nonnegative difference, including equality. The crossing writes a resource selector and calls its service before the camera can retire the slot. An ordered comparison across all 13 X1 packages matched 147 native rows to exported dynamic triggers by position, direction, property and both selector nibbles. There are 22 rows with identical nibbles, all ID $15. These still issue a request on every side change. Stage 03 event 115 with subtype $88 is one example.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shared WRAM | $1F08 | 1 | Last requested object group, an unsigned four-bit selector stored in one byte. | `83:FE12`, `83:FE15` |
| Shared WRAM | $1F09 | 1 | Last requested background group, an unsigned four-bit selector stored in one byte. | `83:FE27`, `83:FE2A` |
| Shared WRAM | $1F0A | 1 | Last requested palette group, an unsigned four-bit selector stored in one byte. | `83:FE3C`, `83:FE3F` |
| Type 2 direct page | +$00 | 1 | Active byte. Fresh camera admission increments zero to one. Normal dispatch requires nonzero and restricted dispatch additionally requires bit 7. | `80:DDA0`, `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 direct page | +$01 | 1 | First-level state byte. Initialization stores two, selecting the ongoing side dispatcher. Allocation tests this byte along with +$00. | `82:830C`, `83:FD80`, `83:FD97`, `82:839A` |
| Type 2 direct page | +$02 | 1 | Saved side. Zero denotes a nonnegative difference and two denotes a negative one. Forward transitions clear both +$02 and +$03 via a word store. | `83:FDA0`, `83:FDA2`, `83:FDB2`, `83:FDC5`, `82:839C` |
| Type 2 direct page | +$05 | 2 | Integer X in pixels, limited to 13 bits by the camera reader. This is the crossing coordinate for vertical lines and the camera-test X for all lines. | `80:DD96`, `80:DD9D`, `83:FDE1`, `82:8071` |
| Type 2 direct page | +$08 | 2 | Little-endian integer Y in pixels. This is the crossing coordinate for horizontal lines and the camera-test Y for all lines. | `80:DD7E`, `80:DD84`, `83:FDE1`, `82:8080` |
| Type 2 direct page | +$0A | 1 | Event ID from $15 through $1A. The low byte alone determines the axis and both resource-handler word offsets. | `80:DD8A`, `80:D3BD`, `83:FDD3`, `83:FDB4`, `83:FDC7` |
| Type 2 direct page | +$0B | 1 | Bits 7 through 4 select the backward group. Bits 3 through 0 select the forward group. This byte remains distinct from the ID even when read as the high half of a word. | `80:DD90`, `83:FDE4`, `83:FE0E`, `83:FE23`, `83:FE38` |
| Type 2 direct page | +$0C | 2 | Near pointer to the placement flag in bank $7E. Retirement writes only when this word is nonzero. | `80:DDA7`, `82:838B`, `82:8394` |
| ROM in bank $86 | $E4DC | 6 | One byte per event ID starting with $15. Three $05 offsets select X, followed by three $08 offsets selecting Y. The last word fetch also reads $E4E2, but X8 discards that extra byte. | `83:FDDA`, `83:FDDD` |
| Player base $0BA8 | +$05 or +$08 | 2 | Current integer X or Y, read as a word and compared to the marker on the same axis. Equality leaves N clear. | `83:FDDE`, `83:FDE1` |
| Camera WRAM | $1E4D | 2 | Integer camera left in pixels. A relative X of -64 is retained, while 320 is rejected. | `82:8073`, `82:807A` |
| Camera WRAM | $1E50 | 2 | Integer camera top in pixels. A relative Y of -64 is retained, while 288 is rejected. | `82:8082`, `82:8089` |
| Bank $7E placement record | +$00 | 1 | Active placement flag. Set only after a successful allocation, then cleared by the retirement path. | `80:DD3C`, `80:DD75`, `82:8394` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5DA` | `5F F6` | `80` | `80:F65F` | `80:D3C1` | Word at $80:F5B0 + 2 * $15. Both slot loops index this program-bank directory. |
| `80:F660` | `7B FD 83` | encoded | `83:FD7B` | `80:F65F` | Long operand in the ID $15 wrapper for vertical object tiles. |
| `80:F5DC` | `64 F6` | `80` | `80:F664` | `80:D3C1` | Word at $80:F5B0 + 2 * $16. Both slot loops index this program-bank directory. |
| `80:F665` | `7B FD 83` | encoded | `83:FD7B` | `80:F664` | Long operand in the ID $16 wrapper for vertical background tiles. |
| `80:F5DE` | `69 F6` | `80` | `80:F669` | `80:D3C1` | Word at $80:F5B0 + 2 * $17. Both slot loops index this program-bank directory. |
| `80:F66A` | `7B FD 83` | encoded | `83:FD7B` | `80:F669` | Long operand in the ID $17 wrapper for vertical palette. |
| `80:F5E0` | `6E F6` | `80` | `80:F66E` | `80:D3C1` | Word at $80:F5B0 + 2 * $18. Both slot loops index this program-bank directory. |
| `80:F66F` | `7B FD 83` | encoded | `83:FD7B` | `80:F66E` | Long operand in the ID $18 wrapper for horizontal object tiles. |
| `80:F5E2` | `73 F6` | `80` | `80:F673` | `80:D3C1` | Word at $80:F5B0 + 2 * $19. Both slot loops index this program-bank directory. |
| `80:F674` | `7B FD 83` | encoded | `83:FD7B` | `80:F673` | Long operand in the ID $19 wrapper for horizontal background tiles. |
| `80:F5E4` | `78 F6` | `80` | `80:F678` | `80:D3C1` | Word at $80:F5B0 + 2 * $1A. Both slot loops index this program-bank directory. |
| `80:F679` | `7B FD 83` | encoded | `83:FD7B` | `80:F678` | Long operand in the ID $1A wrapper for horizontal palette. |
| `83:FE08` | `E4 FD` | `83` | `83:FDE4` | `83:FE07` | High-nibble extraction for the object group. |
| `83:FE16` | `87 B0 80` | encoded | `80:B087` | `83:FE15` | Long object group service operand shared by both crossing directions. |
| `83:FE1D` | `E4 FD` | `83` | `83:FDE4` | `83:FE1C` | High-nibble extraction for the background group. |
| `83:FE2B` | `2C B4 80` | encoded | `80:B42C` | `83:FE2A` | Long background group service operand shared by both crossing directions. |
| `83:FE32` | `E4 FD` | `83` | `83:FDE4` | `83:FE31` | High-nibble extraction for the palette group. |
| `83:FE40` | `F3 B4 80` | encoded | `80:B4F3` | `83:FE3F` | Long palette group service operand shared by both crossing directions. |
| `83:FDED` | `05 FE` | `83` | `83:FE05` | `83:FDBC` | Backward vertical object tiles entry at byte offset 0 into six program-bank words. |
| `83:FDF9` | `0C FE` | `83` | `83:FE0C` | `83:FDCF` | Forward vertical object tiles entry at byte offset 0 into six program-bank words. |
| `83:FDEF` | `1A FE` | `83` | `83:FE1A` | `83:FDBC` | Backward vertical background tiles entry at byte offset 2 into six program-bank words. |
| `83:FDFB` | `21 FE` | `83` | `83:FE21` | `83:FDCF` | Forward vertical background tiles entry at byte offset 2 into six program-bank words. |
| `83:FDF1` | `2F FE` | `83` | `83:FE2F` | `83:FDBC` | Backward vertical palette entry at byte offset 4 into six program-bank words. |
| `83:FDFD` | `36 FE` | `83` | `83:FE36` | `83:FDCF` | Forward vertical palette entry at byte offset 4 into six program-bank words. |
| `83:FDF3` | `05 FE` | `83` | `83:FE05` | `83:FDBC` | Backward horizontal object tiles entry at byte offset 6 into six program-bank words. |
| `83:FDFF` | `0C FE` | `83` | `83:FE0C` | `83:FDCF` | Forward horizontal object tiles entry at byte offset 6 into six program-bank words. |
| `83:FDF5` | `1A FE` | `83` | `83:FE1A` | `83:FDBC` | Backward horizontal background tiles entry at byte offset 8 into six program-bank words. |
| `83:FE01` | `21 FE` | `83` | `83:FE21` | `83:FDCF` | Forward horizontal background tiles entry at byte offset 8 into six program-bank words. |
| `83:FDF7` | `2F FE` | `83` | `83:FE2F` | `83:FDBC` | Backward horizontal palette entry at byte offset 10 into six program-bank words. |
| `83:FE03` | `36 FE` | `83` | `83:FE36` | `83:FDCF` | Forward horizontal palette entry at byte offset 10 into six program-bank words. |
| `83:FD91` | `95 FD` | `83` | `83:FD95` | `83:FD82` | Primary offset zero initializes the baseline. |
| `83:FD93` | `A2 FD` | `83` | `83:FDA2` | `83:FD82` | Primary offset two dispatches the saved side. |
| `83:FDA7` | `AB FD` | `83` | `83:FDAB` | `83:FDA4` | Side offset zero means the most recent comparison was nonnegative. |
| `83:FDA9` | `C0 FD` | `83` | `83:FDC0` | `83:FDA4` | Side offset two means the most recent comparison was negative. |
| `83:FD86` | `6E 80 82` | encoded | `82:806E` | `83:FD85` | Common camera-margin test after all side handling. |
| `83:FD8C` | `87 83 82` | encoded | `82:8387` | `83:FD8B` | Retirement helper invoked on carry set. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Camera allocation by masked record type. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Type two at byte offset four selects the 16-byte controller pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B7

Ordinary type 2 slot call. The slot base is already in D and SEP establishes byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B7  16   8   SEP #$30          ; Reduce the accumulator and index registers to eight bits.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip any slot with zero active byte.
80:D3BD   8   8   LDA $0A           ; Read the event ID, not the subtype.
80:D3BF   8   8   ASL A             ; Double it for the two-byte directory stride.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Call a word in program bank $80. The six entries below all lead to $83:FD7B.
```

### 80:D3D8

Restricted type 2 pass uses the same directory with a sign filter.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D8  16   8   SEP #$30          ; Reset both widths for each slot.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip slots whose active byte lacks bit 7. The ordinary camera allocation starts a fresh slot at one.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A             ; Use the same scaled ID.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; If eligible, dispatch through the identical type 2 directory.
```

### 80:F65F

ID $15 for vertical object tiles. Package census in decimal, 97 rows in stages 00 through 11.

```asm
; Source    M   X   Instruction       Interpretation
80:F65F   8   8   JSL $83FD7B       ; Long call leaves the event direct page and packed subtype available to the common handler.
80:F663   8   8   RTS               ; Near return to the type 2 slot loop.
```

### 80:F664

ID $16 for vertical background tiles. Package census in decimal, 3 rows in stages 00 and 01.

```asm
; Source    M   X   Instruction       Interpretation
80:F664   8   8   JSL $83FD7B       ; Long call leaves the event direct page and packed subtype available to the common handler.
80:F668   8   8   RTS               ; Near return to the type 2 slot loop.
```

### 80:F669

ID $17 for vertical palette. Package census in decimal, 25 rows in stages 00, 01, 02, 04, 05, 06, 08, 09, 10 and 11.

```asm
; Source    M   X   Instruction       Interpretation
80:F669   8   8   JSL $83FD7B       ; Long call leaves the event direct page and packed subtype available to the common handler.
80:F66D   8   8   RTS               ; Near return to the type 2 slot loop.
```

### 80:F66E

ID $18 for horizontal object tiles. Package census in decimal, 16 rows in stages 02, 04, 05, 06, 07, 09 and 12.

```asm
; Source    M   X   Instruction       Interpretation
80:F66E   8   8   JSL $83FD7B       ; Long call leaves the event direct page and packed subtype available to the common handler.
80:F672   8   8   RTS               ; Near return to the type 2 slot loop.
```

### 80:F673

ID $19 for horizontal background tiles. Package census in decimal, no primary placements in stages 00 through 12.

```asm
; Source    M   X   Instruction       Interpretation
80:F673   8   8   JSL $83FD7B       ; Long call leaves the event direct page and packed subtype available to the common handler.
80:F677   8   8   RTS               ; Near return to the type 2 slot loop.
```

### 80:F678

ID $1A for horizontal palette. Package census in decimal, 6 rows in stages 03, 04, 07, 08 and 09.

```asm
; Source    M   X   Instruction       Interpretation
80:F678   8   8   JSL $83FD7B       ; Long call leaves the event direct page and packed subtype available to the common handler.
80:F67C   8   8   RTS               ; Near return to the type 2 slot loop.
```

### 83:FD7B

Set up the common handler after a byte-width call from bank $80.

```asm
; Source    M   X   Instruction       Interpretation
83:FD7B   8   8   PHP               ; Save flags including the caller's register widths.
83:FD7C   8   8   REP #$20          ; Widen coordinate arithmetic to 16 bits.
83:FD7E  16   8   SEP #$10          ; Keep X and Y byte-wide. This truncates word loads transferred into X.
83:FD80  16   8   LDX $01           ; Read the primary state as an unscaled byte offset.
83:FD82  16   8   JSR ($FD91,X)     ; Call initialization at offset zero or the side dispatcher at offset two.
```

### 83:FD85

Check camera retention after the entire side action.

```asm
; Source    M   X   Instruction       Interpretation
83:FD85  16   8   JSL $82806E       ; Unchanged sides return with M16. Resource paths return with M8. The helper begins with REP #$20 and always returns with M8.
```

### 83:FD89

Retire only after any crossing has submitted its request.

```asm
; Source    M   X   Instruction       Interpretation
83:FD89   8   8   BCC $83:FD8F      ; Clear carry retains the slot.
83:FD8B   8   8   JSL $828387       ; Set carry invokes placement rearming and slot clearing. This call returns with X16.
```

### 83:FD8F

Restore entry status after either camera result.

```asm
; Source    M   X   Instruction       Interpretation
83:FD8F   8   8   PLP               ; The retained path has X8 and the retired path has X16. PLP restores M8/X8 for both.
```

### 83:FD90

Return to the long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
83:FD90   8   8   RTL               ; The wrapper still has its own RTS to execute.
```

### 83:FD95

Initialize the previous side and fall through to the normal comparison.

```asm
; Source    M   X   Instruction       Interpretation
83:FD95  16   8   LDX #$02
83:FD97  16   8   STX $01           ; Record primary state $02 with a byte store.
83:FD99  16   8   JSR $FDD3         ; Compute the side from the current integer coordinates.
83:FD9C  16   8   BPL $83:FDA2      ; A nonnegative difference uses the existing zero side of a clean slot. There is no explicit zero store on this path.
83:FD9E  16   8   LDX #$02
83:FDA0  16   8   STX $02           ; A negative difference stores side $02 as one byte.
```

### 83:FDA2

Select the handler for the previously recorded side.

```asm
; Source    M   X   Instruction       Interpretation
83:FDA2  16   8   LDX $02           ; Load +$02 as a byte offset, either zero or two.
83:FDA4  16   8   JMP ($FDA7,X)     ; Tail jump to the side-specific comparison. On initialization the second comparison sees the same coordinates and no change.
```

### 83:FDAB

From a nonnegative baseline, act only on a new negative difference.

```asm
; Source    M   X   Instruction       Interpretation
83:FDAB  16   8   JSR $FDD3         ; Compare along the selected axis.
83:FDAE  16   8   BPL $83:FDBF      ; A zero or positive result leaves the latch and selector untouched.
83:FDB0  16   8   LDX #$02
83:FDB2  16   8   STX $02           ; Remember the negative side before requesting any resource.
83:FDB4  16   8   LDA $0A           ; Read ID and packed subtype together as a word.
83:FDB6  16   8   SEC
83:FDB7  16   8   SBC #$0015        ; Subtract the first resource line ID.
83:FDBA  16   8   ASL A             ; Multiply by two for the word table.
83:FDBB  16   8   TAX               ; X8 discards the upper result, leaving offsets $00 through $0A for the six IDs.
83:FDBC  16   8   JSR ($FDED,X)     ; Use the backward table. The selected path takes the upper nibble and returns in M8.
```

### 83:FDBF

Return from the previous-nonnegative comparison.

```asm
; Source    M   X   Instruction       Interpretation
83:FDBF  16   8   RTS               ; An unchanged side reaches RTS with M16. The crossing path reaches it with M8. Both resume at the camera call.
```

### 83:FDC0

From a negative baseline, equality already counts as a forward crossing.

```asm
; Source    M   X   Instruction       Interpretation
83:FDC0  16   8   JSR $FDD3         ; Compare again using the event's axis.
83:FDC3  16   8   BMI $83:FDD2      ; Remain on the negative side if the result sign bit is set.
83:FDC5  16   8   STZ $02           ; M16 clears both +$02 and +$03. The backward transition only writes the low byte.
83:FDC7  16   8   LDA $0A           ; Read ID and subtype as one word.
83:FDC9  16   8   SEC
83:FDCA  16   8   SBC #$0015        ; Normalize relative to ID $15.
83:FDCD  16   8   ASL A             ; Scale for the forward table.
83:FDCE  16   8   TAX               ; Keep the low eight bits of the doubled result.
83:FDCF  16   8   JSR ($FDF9,X)     ; Select the lower nibble through the second six-word table.
```

### 83:FDD2

Return from the previous-negative comparison.

```asm
; Source    M   X   Instruction       Interpretation
83:FDD2  16   8   RTS               ; As at $83:FDBF, the unchanged path has M16 and a completed crossing has M8.
```

### 83:FDD3

Choose the crossing axis and return the comparison flags.

```asm
; Source    M   X   Instruction       Interpretation
83:FDD3  16   8   LDA $0A           ; The low byte is the ID, the high byte the parameter.
83:FDD5  16   8   SEC
83:FDD6  16   8   SBC #$0015        ; Subtract $0015 from the word.
83:FDD9  16   8   TAX               ; X8 retains just ID minus $15, now an index from zero through five.
83:FDDA  16   8   LDA $E4DC,X       ; M16 reads overlapping words from $86:E4DC. Only one low byte is used per ID.
83:FDDD  16   8   TAX               ; X8 selects offset $05 for IDs $15 to $17, or $08 for $18 to $1A.
83:FDDE  16   8   LDA $0BA8,X       ; Read player X at $0BAD or player Y at $0BB0.
83:FDE1  16   8   CMP $00,X         ; Compare with the corresponding slot coordinate. BPL and BMI consume N from the wrapped 16-bit difference, with no overflow correction.
83:FDE3  16   8   RTS               ; RTS preserves N for the caller.
```

### 83:FDE4

Extract a backward selector in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
83:FDE4   8   8   LDA $0B           ; Read the subtype independently of the event ID.
83:FDE6   8   8   AND #$F0          ; Keep its upper four bits.
83:FDE8   8   8   LSR A
83:FDE9   8   8   LSR A
83:FDEA   8   8   LSR A
83:FDEB   8   8   LSR A             ; After four logical shifts A holds a selector from zero through fifteen.
83:FDEC   8   8   RTS
```

### 83:FE05

Select the backward object group.

```asm
; Source    M   X   Instruction       Interpretation
83:FE05  16   8   SEP #$30          ; Switch to byte mode before reading the packed parameter.
83:FE07   8   8   JSR $FDE4         ; Extract bits 7 through 4.
83:FE0A   8   8   BRA $83:FE12      ; Join the same store and service call as a forward crossing.
```

### 83:FE0C

Select the forward object group.

```asm
; Source    M   X   Instruction       Interpretation
83:FE0C  16   8   SEP #$30          ; Reduce both widths to eight bits.
83:FE0E   8   8   LDA $0B           ; Read the packed subtype.
83:FE10   8   8   AND #$0F          ; Keep bits 3 through 0.
```

### 83:FE12

Publish the object group even if its value matches the previous selector.

```asm
; Source    M   X   Instruction       Interpretation
83:FE12   8   8   STA $1F08         ; Write a single byte to $1F08 before invoking the service.
83:FE15   8   8   JSL $80B087       ; Schedule the object group task through $80:B087.
83:FE19   8   8   RTS               ; Return to the side-specific indirect caller with M8/X8.
```

### 83:FE1A

Select the backward background group.

```asm
; Source    M   X   Instruction       Interpretation
83:FE1A  16   8   SEP #$30          ; Switch to byte mode before reading the packed parameter.
83:FE1C   8   8   JSR $FDE4         ; Extract bits 7 through 4.
83:FE1F   8   8   BRA $83:FE27      ; Join the same store and service call as a forward crossing.
```

### 83:FE21

Select the forward background group.

```asm
; Source    M   X   Instruction       Interpretation
83:FE21  16   8   SEP #$30          ; Reduce both widths to eight bits.
83:FE23   8   8   LDA $0B           ; Read the packed subtype.
83:FE25   8   8   AND #$0F          ; Keep bits 3 through 0.
```

### 83:FE27

Publish the background group even if its value matches the previous selector.

```asm
; Source    M   X   Instruction       Interpretation
83:FE27   8   8   STA $1F09         ; Write a single byte to $1F09 before invoking the service.
83:FE2A   8   8   JSL $80B42C       ; Schedule the background group task through $80:B42C.
83:FE2E   8   8   RTS               ; Return to the side-specific indirect caller with M8/X8.
```

### 83:FE2F

Select the backward palette group.

```asm
; Source    M   X   Instruction       Interpretation
83:FE2F  16   8   SEP #$30          ; Switch to byte mode before reading the packed parameter.
83:FE31   8   8   JSR $FDE4         ; Extract bits 7 through 4.
83:FE34   8   8   BRA $83:FE3C      ; Join the same store and service call as a forward crossing.
```

### 83:FE36

Select the forward palette group.

```asm
; Source    M   X   Instruction       Interpretation
83:FE36  16   8   SEP #$30          ; Reduce both widths to eight bits.
83:FE38   8   8   LDA $0B           ; Read the packed subtype.
83:FE3A   8   8   AND #$0F          ; Keep bits 3 through 0.
```

### 83:FE3C

Publish the palette group even if its value matches the previous selector.

```asm
; Source    M   X   Instruction       Interpretation
83:FE3C   8   8   STA $1F0A         ; Write a single byte to $1F0A before invoking the service.
83:FE3F   8   8   JSL $80B4F3       ; Call the stage palette service through $80:B4F3.
83:FE43   8   8   RTS               ; Return to the side-specific indirect caller with M8/X8.
```

### 82:806E

Test the event position against a padded camera rectangle, using unsigned comparisons after wrapping arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:806E  16   8   REP #$20          ; Normalize A to 16 bits, including on a resource call return.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract the integer camera left from the marker X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias the result by 64 pixels.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Carry set rejects values outside the half-open X interval [-64, 320) in camera coordinates.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract the camera top from marker Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Bias Y by the same 64 pixels.
82:8089  16   8   CMP #$0160        ; Y must lie in [-64, 288) for carry clear.
82:808C  16   8   SEP #$20          ; Return A to byte mode without changing carry.
82:808E   8   8   RTL               ; Carry survives the return for the event handler.
```

### 82:8387

Release the placement flag in bank $7E and clear the local state words.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Widen the index registers for the placement address.
82:838B   8  16   LDX $0C           ; Read the saved low word at slot +$0C.
82:838D   8  16   BEQ $82:8398      ; If it is zero, skip the placement write and still release the slot.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select WRAM bank $7E temporarily.
82:8394   8  16   STZ $0000,X       ; Clear one byte at the placement pointer to permit reentry.
82:8397   8  16   PLB               ; Restore the previous data bank.
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear the active byte and primary state together.
82:839C  16  16   STZ $02           ; Clear the previous side and its adjacent byte together.
82:839E  16  16   STZ $0E           ; Also clear the final slot word at +$0E.
82:83A0  16  16   SEP #$20          ; Return with M8 and X16. The event handler restores the original index width.
82:83A2   8  16   RTL
```

### 80:DD3C

Trace a candidate from the camera column into the type-based allocator.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)         ; Read the placement record in bank $7E after the vertical band test.
80:DD3E  16  16   AND #$00FF
80:DD41  16  16   BNE $80:DDAD      ; A nonzero placement flag suppresses repeat allocation.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; Y has advanced from one to three, where the source record pointer is stored.
80:DD47  16  16   STA $18           ; Save the pointer for reading an event in bank $85.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Switch DB to $85 while reading the source record.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; Mask the first byte with $F8 for the admission comparison.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; Equality with $1FFE passes.
80:DD5B   8  16   BCS $80:DDAA      ; A strictly greater masked byte skips this event.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Keep the low nibble for the allocator dispatch.
80:DD64  16  16   ASL A             ; Type two selects byte offset four.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Allocate by type. Both success and failure return with M8/X16.
```

### 80:DD6A

On success copy coordinates, ID, packed subtype and placement pointer to the small slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; A nonzero result skips admission and leaves the placement unclaimed.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Use bank $7E to mark the placement.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Set its active flag to one.
80:DD77   8  16   PLB               ; Return to the source event bank.
80:DD78   8  16   LDY #$0001        ; Start copying at source byte one.
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy low Y to slot +$08.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Copy high Y to +$09.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Source byte three selects the event ID.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Source byte four is the packed pair of selectors.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy low X to +$05.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Discard the top three bits of the source X high byte.
80:DD9D   8  16   STA $0006,X       ; Store the remaining five bits at +$06.
80:DDA0   8  16   INC $0000,X       ; Increment the previously zero active byte to one.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Save the low word of the placement address at +$0C.
80:DDAA  16  16   REP #$20          ; Normalize M on both success and rejection.
80:DDAC  16  16   PLB               ; Restore the previous data bank.
```

### 82:82AC

Type two enters the small controller pool through the allocator directory.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30
82:82AE  16  16   JMP ($82B1,X)     ; The camera reader supplies X=$0004. Read the third program-bank word at $82:82B5.
```

### 82:8307

Search the sixteen 16-byte slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; Start at $1D08.
82:830C  16  16   LDA $0000,X       ; Read the complete first word, including primary state.
82:830F  16  16   BEQ $82:833B      ; A zero word selects the slot and branches to the common success return.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by $10 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Continue while below the exclusive boundary $1E08.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Return a nonzero byte if the pool is exhausted.
82:8320   8  16   RTL
```

### 82:833B

Return an allocated slot address in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 selects M8 and explicitly sets Z. X remains 16-bit.
82:833D   8  16   RTL               ; The caller uses BNE on this status.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/native-spatial-triggers-source.json`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Triggers/ChangeDynamicPropertyTrigger.cs`
- `XSharp/Engine/Entities/Triggers/SplitterTrigger.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/X1TransferTiming.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`

## Open questions

- Static ROM and packaged-row review only. The stage lists count placements, not observed crossings or complete routes. ID $19 has code for a horizontal background change but no row in the 13 packaged streams. No other activation source was established.
- In XSharp, matched streamed triggers track the last side independently of their finite touch box. SplitterTrigger compares floored coordinates with ordinary less-than. The ROM tests the sign bit of a 16-bit subtraction, so equivalence assumes the coordinate difference fits a signed word. No wraparound was demonstrated in play.
- The original calls the object scheduling wrapper even for repeated group values, with no stage check in this handler. XSharp's streamed receiver calls QueueX1ObjectGraphics, whose timing model requires stage 00, enabled X1 timing, strict player physics and player-before-actor updates. This timing restriction does not imply missing ObjectTile assignments elsewhere.
- No emulator or project tests ran. Camera admission order in a saturated pool, same-update multiple crossings, resource completion and alternate camera dimensions remain unverified in motion. The handler contains no local bounds checks for malformed state bytes.
