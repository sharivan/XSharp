# X2 — Opening scroll pair, staggered starts and four palette passes

Entry `$00:8C80` at file offset `$000C80` in the unheadered image. The loop at $00:8BE2 advances two 32-byte records before projecting the integer scroll words and yielding through the Start guard. With the $8BCC initialization, the first entry waits 16 updates and the second waits 24. Each then executes four passes from (-79,71). Each pass has a setup, 21 integrations while the vertical step is negative, and one final palette update before testing the repeat budget. Eleven attenuation updates separate successive passes. The first record retires on visit 142, the second on 150. A record active on entry still publishes the final integer pair on its retirement visit. The branch to the $6C handoff follows the last yield. The normal setup uses D=0, DBR=$06, M8/X8 and binary arithmetic. The worker saves D, temporarily points it at each record and restores it on return.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Record D | +$00 | 1 | Nonzero admits a visit. Fourth budget expiry clears the byte after the last palette write. | `00:8BD6`, `00:8BD9`, `00:8C87`, `00:8D93` |
| Record D | +$01 | 1 | Compact lane 0 or 1, also multiplied by eight for the projection. | `00:8BCC`, `00:8BD1`, `00:8CB9`, `00:8C8E` |
| Record D | +$02 | 3 | Horizontal position in 1/256 units. Low byte fractional, upper word projected. | `00:8D18`, `00:8DEA`, `00:8D57`, `00:8D5D`, `00:8D63`, `00:8C94`, `00:8C99` |
| Record D | +$05 | 3 | Vertical position with the same layout. | `00:8D1A`, `00:8DEF`, `00:8D6A`, `00:8D70`, `00:8D76`, `00:8C9E`, `00:8CA3` |
| Record D | +$08 | 1 | Compact state. Ordinary path 0 to 1 to 2 to 3, repeating through 4 and 2 or retiring in 3. | `00:8BDC`, `00:8BDF`, `00:8CC4`, `00:8D07`, `00:8D0E`, `00:8D34`, `00:8D90`, `00:8DB0` |
| Record D | +$09 | 3 | Signed vertical step with acceleration +$50. | `00:8D2A`, `00:8D2E`, `00:8D32`, `00:8D4E`, `00:8D7D`, `00:8D83`, `00:8D89` |
| Record D | +$0C | 3 | Positive horizontal step $0003CF. | `00:8D1E`, `00:8D22`, `00:8D26`, `00:8D55`, `00:8D5B`, `00:8D61` |
| Record D | +$0F | 1 | Initial update delay. | `00:8CE4`, `00:8CE7`, `00:8D0A` |
| Record D | +$10 | 1 | Low byte of palette destination offset. | `00:8CE9`, `00:8CEC`, `00:8CFA`, `00:8D37`, `00:8D96` |
| Record D | +$11 | 1 | Current attenuation per color field. | `00:8D13`, `00:8D3C`, `00:8D44`, `00:8D46`, `00:8D4C`, `00:8D9B`, `00:8DA8` |
| Record D | +$13 | 1 | Remaining passes. Initial four, tested after decrement. | `00:8CE0`, `00:8D8C` |
| WRAM | $09D8 | 24 | Three pairs of four-byte accumulators. The iterator updates only the two middle bytes of each accumulator in pairs zero and one. | `00:8DBE`, `00:8DCA`, `00:8DD6`, `00:8DDF`, `00:8C96`, `00:8C9B`, `00:8CA0`, `00:8CA5` |
| WRAM | $0000 | 4 | Absolute scratch words, first snapshot byte count or aligned attenuation, then output byte count. | `08:E3C5`, `08:E40E`, `08:E451`, `08:E3E6`, `08:E3FD` |
| WRAM | $0340 | 64 | First 32 bytes also provide the single common snapshot. Both halves are rewritten independently. | `08:E3CB`, `08:E3F5` |
| WRAM | $0880 | 32 | Sixteen frozen source colors for this sequence. | `08:E3CF`, `08:E3EF` |
| WRAM | $08C0 | 2 | Destination palette byte offset. The low byte changes per lane. | `08:E3C2`, `00:8CFC`, `00:8D39`, `00:8D98`, `08:E3E9` |
| WRAM | $08C2 | 6 | Three words holding scalar, original color and partially recombined result. | `08:E3E3`, `08:E408`, `08:E420`, `08:E438` |
| WRAM | $00A1 | 1 | Pending palette byte. An asynchronous consumer may clear it between visits. | `08:E404` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8CC0` | `C4 8C` | `00` | `00:8CC4` | `00:8CBD` | Lane 0, common phase dispatcher. |
| `00:8CC2` | `C4 8C` | `00` | `00:8CC4` | `00:8CBD` | Lane 1, common phase dispatcher. |
| `00:8CCB` | `DB 8C` | `00` | `00:8CDB` | `00:8CC8` | Index 0. Initialize. |
| `00:8CCD` | `0A 8D` | `00` | `00:8D0A` | `00:8CC8` | Index 1. Wait. |
| `00:8CCF` | `11 8D` | `00` | `00:8D11` | `00:8CC8` | Index 2. Reset motion. |
| `00:8CD1` | `37 8D` | `00` | `00:8D37` | `00:8CC8` | Index 3. Integrate or retire. |
| `00:8CD3` | `96 8D` | `00` | `00:8D96` | `00:8CC8` | Index 4. Increase attenuation. |
| `00:8CD5` | `0A 8D` | `00` | `00:8D0A` | `00:8CC8` | Index 5. Reuse wait and advance to six. |
| `00:8CD7` | `11 8D` | `00` | `00:8D11` | `00:8CC8` | Index 6. Reuse motion reset and advance to seven. |
| `00:8CD9` | `B3 8D` | `00` | `00:8DB3` | `00:8CC8` | Index 7. Jump back to phase three on the next call. |
| `00:8BA6` | `BC 8D` | `00` | `00:8DBC` | `00:8BA5` | Clear all three accumulator pairs. |
| `07:8075` | `B8 8D 00` | encoded | `00:8DB8` | `07:8074` | Far reset entry, separate from the two-record dispatcher. |
| `00:8DB9` | `BC 8D` | `00` | `00:8DBC` | `00:8DB8` | Call the near body before RTL. |
| `00:8BE3` | `80 8C` | `00` | `00:8C80` | `00:8BE2` | Update both active records in ascending address order. |
| `00:8BE6` | `F8 8D` | `00` | `00:8DF8` | `00:8BE5` | Copy integer pairs to the six BG scroll shadows. |
| `00:8BE9` | `32 88 00` | encoded | `00:8832` | `00:8BE8` | Wait once and test the Start escape even on the last iteration. |
| `00:8C8C` | `B9 8C` | `00` | `00:8CB9` | `00:8C8B` | Update the selected worker. There is no second activity check. |
| `00:8CDC` | `E5 8D` | `00` | `00:8DE5` | `00:8CDB` | Set just the integer positions. |
| `00:8CF7` | `B7 E3 08` | encoded | `08:E3B7` | `00:8CF6` | Save 32 bytes from palette buffer offset $40 and initialize the full offset word. |
| `00:8D04` | `DE E3 08` | encoded | `08:E3DE` | `00:8D03` | Apply maximum attenuation to the selected destination. |
| `00:8D16` | `E5 8D` | `00` | `00:8DE5` | `00:8D15` | Reset both integer words. |
| `00:8D41` | `DE E3 08` | encoded | `08:E3DE` | `00:8D40` | Apply the old attenuation before reducing it. |
| `00:8DA0` | `DE E3 08` | encoded | `08:E3DE` | `00:8D9F` | Publish from the shared snapshot with the current attenuation. |
| `08:E3F3` | `08 E4` | `08` | `08:E408` | `08:E3F2` | Subtract from the three color components independently. |
| `08:E424` | `51 E4` | `08` | `08:E451` | `08:E423` | Align the scalar with bits five through nine. |
| `08:E43C` | `51 E4` | `08` | `08:E451` | `08:E43B` | Align once more to bits ten through fourteen. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:873E` | `03073E` | `00:8CE4` | 2 | 1 | 1 | 2 | Delays for lane zero and one are 16 and 24. |
| `06:8740` | `030740` | `00:8CE9` | 2 | 1 | 1 | 2 | Palette byte offsets $40 and $60 from $0300. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8B92

The earlier inner scene phase initializes the first two scroll pairs.

```asm
; Source    M   X   Instruction       Interpretation
00:8B92   8   8   REP #$20
00:8B94  16   8   STZ $00B5         ; Set horizontal shadows one and two to zero.
00:8B97  16   8   STZ $00B9
00:8B9A  16   8   LDA #$0100
00:8B9D  16   8   STA $00B7         ; Both vertical shadows begin at 256.
00:8BA0  16   8   STA $00BB
00:8BA3  16   8   SEP #$20
00:8BA5   8   8   JSR $8DBC         ; Clear all three accumulator pairs.
00:8BA8   8   8   LDA #$01
00:8BAA   8   8   STA $09DE         ; Set only the high byte of the first vertical integer.
00:8BAD   8   8   STA $09E6         ; Mirror that initial 256 in the second pair.
```

### 07:8074

A later bank-$07 caller uses the same reset before seeding the third pair.

```asm
; Source    M   X   Instruction       Interpretation
07:8074   8   8   JSL $008DB8       ; Far reset entry, separate from the two-record dispatcher.
07:8078   8   8   REP #$20
07:807A  16   8   LDA #$0000
07:807D  16   8   STA $09E9         ; Third horizontal integer zero.
07:8080  16   8   LDA #$FF80
07:8083  16   8   STA $09ED         ; Third vertical integer -128.
07:8086  16   8   SEP #$20
```

### 00:8DB8

Long wrapper for the shared clear.

```asm
; Source    M   X   Instruction       Interpretation
00:8DB8   8   8   JSR $8DBC         ; Call the near body before RTL.
00:8DBB   8   8   RTL
```

### 00:8DBC

Clear six four-byte accumulators with 12 word stores.

```asm
; Source    M   X   Instruction       Interpretation
00:8DBC   8   8   REP #$20
00:8DBE  16   8   STZ $09D8         ; First eight-byte pair begins at $09D8.
00:8DC1  16   8   STZ $09DA
00:8DC4  16   8   STZ $09DC
00:8DC7  16   8   STZ $09DE
00:8DCA  16   8   STZ $09E0         ; Second pair at $09E0.
00:8DCD  16   8   STZ $09E2
00:8DD0  16   8   STZ $09E4
00:8DD3  16   8   STZ $09E6
00:8DD6  16   8   STZ $09E8         ; Third pair at $09E8.
00:8DD9  16   8   STZ $09EA
00:8DDC  16   8   STZ $09EC
00:8DDF  16   8   STZ $09EE         ; Last store ends at $09EF.
00:8DE2  16   8   SEP #$20          ; Return with byte A.
00:8DE4   8   8   RTS
```

### 00:8BCC

Inner phase two. The $6C actor study continues from the following reset.

```asm
; Source    M   X   Instruction       Interpretation
00:8BCC   8   8   STZ $0A19         ; Assign record zero to output pair zero.
00:8BCF   8   8   LDA #$01
00:8BD1   8   8   STA $0A39         ; Assign record one to output pair one.
00:8BD4   8   8   LDA #$01
00:8BD6   8   8   STA $0A18         ; Enable both workers.
00:8BD9   8   8   STA $0A38
00:8BDC   8   8   STZ $0A20         ; Clear both phase numbers.
00:8BDF   8   8   STZ $0A40
00:8BE2   8   8   JSR $8C80         ; Update both active records in ascending address order.
00:8BE5   8   8   JSR $8DF8         ; Copy integer pairs to the six BG scroll shadows.
00:8BE8   8   8   JSL $008832       ; Wait once and test the Start escape even on the last iteration.
00:8BEC   8   8   LDA $0A18
00:8BEF   8   8   ORA $0A38
00:8BF2   8   8   BNE $00:8BE2      ; Repeat if either worker remains active.
```

### 00:8C80

Iterator. The final comparison sets C. The final PLD sets N and Z from the restored direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:8C80   8   8   PHD               ; Save D including its high byte.
00:8C81   8   8   LDA #$0A
00:8C83   8   8   XBA               ; Set B=$0A for the full-width transfer to D.
00:8C84   8   8   LDA #$18
00:8C86   8   8   TCD               ; Begin with D=$0A18.
00:8C87   8   8   LDA $00
00:8C89   8   8   BEQ $00:8CA8      ; An inactive entry leaves its projection untouched.
00:8C8B   8   8   JSR $8CB9         ; Update the selected worker. There is no second activity check.
00:8C8E   8   8   LDA $01           ; Multiply the lane byte by eight.
00:8C90   8   8   ASL A
00:8C91   8   8   ASL A
00:8C92   8   8   ASL A
00:8C93   8   8   TAX
00:8C94   8   8   LDA $03
00:8C96   8   8   STA $09D9,X       ; Project the first integer word as two byte stores. Leave the fraction and fourth byte untouched.
00:8C99   8   8   LDA $04
00:8C9B   8   8   STA $09DA,X
00:8C9E   8   8   LDA $06
00:8CA0   8   8   STA $09DD,X       ; Project the second integer at offset five.
00:8CA3   8   8   LDA $07
00:8CA5   8   8   STA $09DE,X
00:8CA8   8   8   REP #$20
00:8CAA  16   8   CLC
00:8CAB  16   8   TDC               ; Use the full current D for the next slot address.
00:8CAC  16   8   ADC #$0020        ; Advance by 32 bytes in binary mode.
00:8CAF  16   8   TCD
00:8CB0  16   8   CMP #$0A58        ; The first address beyond the two slots is $0A58.
00:8CB3  16   8   SEP #$20
00:8CB5   8   8   BNE $00:8C87      ; Loop under M8. The comparison survives SEP.
00:8CB7   8   8   PLD               ; Restore the incoming D.
00:8CB8   8   8   RTS               ; B:A=$0A58, C set, V clear. X is the last projected offset or unchanged. Y depends on the worker, remaining unchanged on a fully inactive pass.
```

### 00:8CB9

First program-bank selection.

```asm
; Source    M   X   Instruction       Interpretation
00:8CB9   8   8   LDA $01
00:8CBB   8   8   ASL A             ; Double the lane index.
00:8CBC   8   8   TAX
00:8CBD   8   8   JMP ($8CC0,X)     ; Both legal entries share the same second dispatch.
```

### 00:8CC4

Second selection. Both tables assume a valid index.

```asm
; Source    M   X   Instruction       Interpretation
00:8CC4   8   8   LDA $08
00:8CC6   8   8   ASL A             ; Double the compact phase index.
00:8CC7   8   8   TAX
00:8CC8   8   8   JMP ($8CCB,X)     ; Choose the worker without creating another return address.
```

### 00:8CDB

Phase zero. The first record snapshots a shared source before either record darkens its destination.

```asm
; Source    M   X   Instruction       Interpretation
00:8CDB   8   8   JSR $8DE5         ; Set just the integer positions.
00:8CDE   8   8   LDA #$04
00:8CE0   8   8   STA $13           ; Four passes to complete.
00:8CE2   8   8   LDX $01
00:8CE4   8   8   LDA $873E,X       ; Lane selects 16 or 24.
00:8CE7   8   8   STA $0F
00:8CE9   8   8   LDA $8740,X       ; Destination offset is $40 or $60.
00:8CEC   8   8   STA $10
00:8CEE   8   8   LDA $01
00:8CF0   8   8   BNE $00:8CFA      ; Only lane zero snapshots the source.
00:8CF2   8   8   LDA #$02
00:8CF4   8   8   LDY #$20
00:8CF6   8   8   JSL $08E3B7       ; Save 32 bytes from palette buffer offset $40 and initialize the full offset word.
00:8CFA   8   8   LDA $10
00:8CFC   8   8   STA $08C0         ; Replace only the low byte. Both workers rely on $08C1=0.
00:8CFF   8   8   LDA #$1F
00:8D01   8   8   LDY #$20
00:8D03   8   8   JSL $08E3DE       ; Apply maximum attenuation to the selected destination.
00:8D07   8   8   INC $08           ; Advance to the delay phase.
00:8D09   8   8   RTS
```

### 00:8D0A

Phase one or five. The same handler increments the active phase.

```asm
; Source    M   X   Instruction       Interpretation
00:8D0A   8   8   DEC $0F           ; Decrement before testing. A forced initial zero wraps to $FF.
00:8D0C   8   8   BNE $00:8D10
00:8D0E   8   8   INC $08           ; Enter phase two or six on zero.
00:8D10   8   8   RTS
```

### 00:8D11

Phase two or six. This tick resets without integrating or rewriting the palette.

```asm
; Source    M   X   Instruction       Interpretation
00:8D11   8   8   LDA #$1F
00:8D13   8   8   STA $11           ; Set attenuation to 31.
00:8D15   8   8   JSR $8DE5         ; Reset both integer words.
00:8D18   8   8   STZ $02           ; Clear both fractional bytes separately.
00:8D1A   8   8   STZ $05
00:8D1C   8   8   LDA #$CF
00:8D1E   8   8   STA $0C           ; Initialize horizontal increment $0003CF, or 975 units of 1/256.
00:8D20   8   8   LDA #$03
00:8D22   8   8   STA $0D
00:8D24   8   8   LDA #$00
00:8D26   8   8   STA $0E
00:8D28   8   8   LDA #$83
00:8D2A   8   8   STA $09           ; Initialize vertical increment $FFF983, or -1661 units of 1/256.
00:8D2C   8   8   LDA #$F9
00:8D2E   8   8   STA $0A
00:8D30   8   8   LDA #$FF
00:8D32   8   8   STA $0B
00:8D34   8   8   INC $08           ; The next state is three on the ordinary path.
00:8D36   8   8   RTS
```

### 00:8DE5

Shared position setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8DE5   8   8   REP #$20
00:8DE7  16   8   LDA #$FFB1
00:8DEA  16   8   STA $03           ; Horizontal integer -79.
00:8DEC  16   8   LDA #$0047
00:8DEF  16   8   STA $06           ; Vertical integer 71.
00:8DF1  16   8   SEP #$20
00:8DF3   8   8   RTS
```

### 00:8D37

Phase three publishes color first. Only a strictly negative vertical increment integrates this visit.

```asm
; Source    M   X   Instruction       Interpretation
00:8D37   8   8   LDA $10
00:8D39   8   8   STA $08C0         ; Select the destination using the lane offset low byte.
00:8D3C   8   8   LDA $11
00:8D3E   8   8   LDY #$20
00:8D40   8   8   JSL $08E3DE       ; Apply the old attenuation before reducing it.
00:8D44   8   8   DEC $11
00:8D46   8   8   DEC $11           ; Subtract two modulo 256.
00:8D48   8   8   LDA $11
00:8D4A   8   8   BPL $00:8D4E
00:8D4C   8   8   STZ $11           ; Clamp negative results to zero.
00:8D4E   8   8   LDA $0B
00:8D50   8   8   BPL $00:8D8C      ; Use the sign of the current 24-bit increment, before acceleration.
00:8D52   8   8   CLC
00:8D53   8   8   LDA $02
00:8D55   8   8   ADC $0C           ; Integrate the first three-byte position, starting with its fraction.
00:8D57   8   8   STA $02
00:8D59   8   8   LDA $03
00:8D5B   8   8   ADC $0D
00:8D5D   8   8   STA $03
00:8D5F   8   8   LDA $04
00:8D61   8   8   ADC $0E           ; Propagate carry into the high byte.
00:8D63   8   8   STA $04
00:8D65   8   8   CLC               ; Reset carry between the two additions.
00:8D66   8   8   LDA $05
00:8D68   8   8   ADC $09           ; Integrate the second position with the old vertical step.
00:8D6A   8   8   STA $05
00:8D6C   8   8   LDA $06
00:8D6E   8   8   ADC $0A
00:8D70   8   8   STA $06
00:8D72   8   8   LDA $07
00:8D74   8   8   ADC $0B           ; Finish at the high byte.
00:8D76   8   8   STA $07
00:8D78   8   8   CLC
00:8D79   8   8   LDA $09
00:8D7B   8   8   ADC #$50          ; Accelerate by 80 units of 1/256 after both position updates.
00:8D7D   8   8   STA $09
00:8D7F   8   8   LDA $0A
00:8D81   8   8   ADC #$00
00:8D83   8   8   STA $0A
00:8D85   8   8   LDA $0B
00:8D87   8   8   ADC #$00
00:8D89   8   8   STA $0B           ; After 21 additions the vertical step is +19. The next visit reaches the budget check.
00:8D8B   8   8   RTS
```

### 00:8D8C

First nonnegative vertical step. The position remains unchanged.

```asm
; Source    M   X   Instruction       Interpretation
00:8D8C   8   8   DEC $13           ; Consume one of four passes.
00:8D8E   8   8   BEQ $00:8D93      ; The last one clears activity.
00:8D90   8   8   INC $08           ; Otherwise enter phase four.
00:8D92   8   8   RTS
```

### 00:8D93

Final pass.

```asm
; Source    M   X   Instruction       Interpretation
00:8D93   8   8   STZ $00           ; Leave phase three and both integers intact. The iterator publishes them once more.
00:8D95   8   8   RTS
```

### 00:8D96

Phase four. Eleven submissions at 0, 3, ..., 30 precede the motion reset.

```asm
; Source    M   X   Instruction       Interpretation
00:8D96   8   8   LDA $10
00:8D98   8   8   STA $08C0         ; Restore this record’s low destination byte.
00:8D9B   8   8   LDA $11
00:8D9D   8   8   LDY #$20
00:8D9F   8   8   JSL $08E3DE       ; Publish from the shared snapshot with the current attenuation.
00:8DA3   8   8   CLC
00:8DA4   8   8   LDA $11
00:8DA6   8   8   ADC #$03          ; Increase by three only after the call.
00:8DA8   8   8   STA $11
00:8DAA   8   8   CMP #$20
00:8DAC   8   8   BCC $00:8DB2      ; Stay in phase four below 32.
00:8DAE   8   8   LDA #$02
00:8DB0   8   8   STA $08           ; At 33 switch to phase two. The next visit resets to 31 without submitting 33.
00:8DB2   8   8   RTS
```

### 00:8DB3

Extra handler selected at index seven.

```asm
; Source    M   X   Instruction       Interpretation
00:8DB3   8   8   LDA #$03
00:8DB5   8   8   STA $08           ; Force phase three and return without integrating.
00:8DB7   8   8   RTS
```

### 08:E3B7

Snapshot helper. The examined caller supplies A=2, Y=$20. Word strides assume an even nonzero byte count.

```asm
; Source    M   X   Instruction       Interpretation
08:E3B7   8   8   REP #$30
08:E3B9  16  16   AND #$00FF        ; Discard B before multiplying the palette index by 32.
08:E3BC  16  16   ASL A
08:E3BD  16  16   ASL A
08:E3BE  16  16   ASL A
08:E3BF  16  16   ASL A
08:E3C0  16  16   ASL A
08:E3C1  16  16   TAX
08:E3C2  16  16   STX $08C0         ; Store the full offset $0040. This initializes the high byte for later low-byte writes.
08:E3C5  16  16   STY $0000         ; Save the caller byte count in absolute low RAM.
08:E3C8  16  16   LDY #$0000
08:E3CB  16  16   LDA $000300,X     ; Read from bank zero at $0340 plus the running displacement.
08:E3CF  16  16   STA $0880,Y       ; Copy sixteen words into the shared buffer.
08:E3D2  16  16   INX
08:E3D3  16  16   INX
08:E3D4  16  16   INY
08:E3D5  16  16   INY
08:E3D6  16  16   CPY $0000
08:E3D9  16  16   BNE $08:E3CB      ; Stop on equality with the even length.
08:E3DB  16  16   SEP #$30          ; Narrow both register classes before RTL.
08:E3DD   8   8   RTL
```

### 08:E3DE

Apply the snapshot to a selected palette destination. Each pass recomputes from the same source.

```asm
; Source    M   X   Instruction       Interpretation
08:E3DE   8   8   REP #$30
08:E3E0  16  16   AND #$00FF        ; Attenuation comes from the low byte only.
08:E3E3  16  16   STA $08C2
08:E3E6  16  16   STY $0002         ; Save the byte length, here 32.
08:E3E9  16  16   LDX $08C0         ; Use all sixteen destination bits.
08:E3EC  16  16   LDY #$0000
08:E3EF  16  16   LDA $0880,Y       ; Read the unmodified source color.
08:E3F2  16  16   JSR $E408         ; Subtract from the three color components independently.
08:E3F5  16  16   STA $000300,X     ; Write the new word into the lower palette buffer at offset X.
08:E3F9  16  16   INX
08:E3FA  16  16   INX
08:E3FB  16  16   INY
08:E3FC  16  16   INY
08:E3FD  16  16   CPY $0002
08:E400  16  16   BNE $08:E3EF      ; Advance by words to the exact byte count.
08:E402  16  16   SEP #$30
08:E404   8   8   INC $00A1         ; Increment the pending palette byte once per call. A wrap to zero is possible.
08:E407   8   8   RTL
```

### 08:E408

Color calculation for amounts zero through 31. Each negative subtraction is replaced by zero. Bit 15 is discarded.

```asm
; Source    M   X   Instruction       Interpretation
08:E408  16  16   STA $08C4         ; Keep the source word for all three masks.
08:E40B  16  16   LDA $08C2
08:E40E  16  16   STA $0000         ; Stage the scalar at bit zero.
08:E411  16  16   LDA $08C4
08:E414  16  16   AND #$001F        ; First field, bits zero through four.
08:E417  16  16   SEC
08:E418  16  16   SBC $0000
08:E41B  16  16   BPL $08:E420
08:E41D  16  16   LDA #$0000        ; Clamp the first result.
08:E420  16  16   STA $08C6
08:E423  16  16   JSR $E451         ; Align the scalar with bits five through nine.
08:E426  16  16   LDA $08C4
08:E429  16  16   AND #$03E0        ; Mask the second field before subtracting.
08:E42C  16  16   SEC
08:E42D  16  16   SBC $0000
08:E430  16  16   BPL $08:E435
08:E432  16  16   LDA #$0000
08:E435  16  16   ORA $08C6         ; Combine the two independently clamped fields.
08:E438  16  16   STA $08C6
08:E43B  16  16   JSR $E451         ; Align once more to bits ten through fourteen.
08:E43E  16  16   LDA $08C4
08:E441  16  16   AND #$7C00        ; Mask the third field.
08:E444  16  16   SEC
08:E445  16  16   SBC $0000
08:E448  16  16   BPL $08:E44D
08:E44A  16  16   LDA #$0000
08:E44D  16  16   ORA $08C6         ; Combine the clamped third field with the first two.
08:E450  16  16   RTS
```

### 08:E451

Word alignment helper.

```asm
; Source    M   X   Instruction       Interpretation
08:E451  16  16   ASL $0000         ; Five left shifts move the scalar one field.
08:E454  16  16   ASL $0000
08:E457  16  16   ASL $0000
08:E45A  16  16   ASL $0000
08:E45D  16  16   ASL $0000
08:E460  16  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-6c.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-07d081.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `XSharp.Gameplay.X2/X2PlayerAnimationControl.cs`
- `XSharp/Engine/Entities/Logical/CameraIntro.cs`
- `tools/parity/test_x2_scene_services.py`

## Open questions

- The engine idle importer X2PlayerAnimationControl.ImportInitialState treats $09D8 as a gameplay player record. Here those bytes hold three pairs of scroll accumulators. CameraIntro.Step moves one horizontal coordinate toward a checkpoint. Its inputs omit these two independent records, their palette snapshot and the transition guard. Keep the opening interpretation local to this phase.
- The regression runs $8BCC through the first $8BF4 boundary with only the input guard intercepted, no asynchronous palette consumption and a synthetic color source. It checks all 150 projections, 168 integration visits, one snapshot, 244 calls to the palette writer and both retirement visits. Another test verifies retained fractions and the inactive path with nonzero D.
- The table has eight entries. The observed start-and-repeat path uses only zero through four. Tests force entries five through seven to verify their dispatch semantics. Locate a live writer before treating them as normal states. Measure actual accepted calls per video frame, visible palette publication and the effect of the Start escape separately.
