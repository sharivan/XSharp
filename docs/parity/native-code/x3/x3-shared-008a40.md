# X3 — Two staggered opening records, four movements and one shared palette backup

$00:8A40 (headerless file offset $000A40). $00:89A8 starts two records at $0A18 and $0A38. With byte registers, DBR=$06, D initially zero and binary arithmetic, $00:8A40 advances each once per admitted visit, then $00:8BB8 publishes integer coordinates. The first record captures a single sixteen-color source via $04:D9A7 (file $0259A7). Both records fade that same source into distinct destinations via $04:D9CE (file $0259CE). With the scheduler wait acknowledged and no early exit, record zero retires after 142 visits and record one after 150.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0A18 | 64 | Two records in ascending address order. The exclusive end is $0A58. | `00:89B2`, `00:89B5`, `00:8A46`, `00:8A6C`, `00:8A70` |
| Record D | +$00 | 1 | Active latch. Inactive records preserve the last published values. | `00:8A47`, `00:8A49`, `00:8B53`, `00:89C8`, `00:89CB` |
| Record D | +$01 | 1 | Selector, also choosing the start delay, destination palette range and scroll record. | `00:8A4E`, `00:8A79`, `00:8AA2`, `00:8AAE` |
| Record D | +$02 | 3 | Horizontal 24-bit position, fraction first. | `00:8AD8`, `00:8BAA`, `00:8B17`, `00:8B1D`, `00:8B23`, `00:8A54`, `00:8A59` |
| Record D | +$05 | 3 | Vertical 24-bit position, fraction first. | `00:8ADA`, `00:8BAF`, `00:8B2A`, `00:8B30`, `00:8B36`, `00:8A5E`, `00:8A63` |
| Record D | +$08 | 1 | Byte state, doubled for dispatch. | `00:8A84`, `00:8AC7`, `00:8ACE`, `00:8AF4`, `00:8B50`, `00:8B70`, `00:8B75` |
| Record D | +$09 | 3 | Vertical increment. The high-byte sign gates motion. | `00:8AEA`, `00:8AEE`, `00:8AF2`, `00:8B0E`, `00:8B3D`, `00:8B43`, `00:8B49` |
| Record D | +$0C | 3 | Fixed horizontal increment. | `00:8ADE`, `00:8AE2`, `00:8AE6`, `00:8B15`, `00:8B1B`, `00:8B21` |
| Record D | +$0F | 1 | Delay count. | `00:8AA7`, `00:8ACA` |
| Record D | +$10 | 1 | Low byte of the destination offset. | `00:8AAC`, `00:8ABC`, `00:8AF9`, `00:8B58` |
| Record D | +$11 | 1 | Amount applied before either -2 or +3 adjustment. | `00:8AD3`, `00:8AFC`, `00:8B04`, `00:8B06`, `00:8B0C`, `00:8B68` |
| Record D | +$13 | 1 | Motion passes remaining. | `00:8AA0`, `00:8B4C` |
| Low WRAM | $0880 | 32 | One shared unmodified source, copied before either destination is dimmed. | `04:D9BF`, `04:D9DF` |
| Low WRAM | $08C0 | 2 | Byte offset from $0300. Full word initialized once. | `04:D9B2`, `00:8ABC`, `04:D9D9` |
| Low WRAM | $08C2 | 6 | Amount, original word and intermediate channel combination. | `04:D9D3`, `04:D9F8`, `04:DA10`, `04:DA28` |
| Low WRAM | $00A1 | 1 | Post-transfer palette request count. Consumption occurs outside the record update. | `04:D9F4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8A80` | `84 8A` | `00` | `00:8A84` | `00:8A7D` | Selector zero. |
| `00:8A82` | `84 8A` | `00` | `00:8A84` | `00:8A7D` | Selector one. |
| `00:8A8B` | `9B 8A` | `00` | `00:8A9B` | `00:8A88` | Initialize. |
| `00:8A8D` | `CA 8A` | `00` | `00:8ACA` | `00:8A88` | Initial wait. |
| `00:8A8F` | `D1 8A` | `00` | `00:8AD1` | `00:8A88` | Seed. |
| `00:8A91` | `F7 8A` | `00` | `00:8AF7` | `00:8A88` | Move. |
| `00:8A93` | `56 8B` | `00` | `00:8B56` | `00:8A88` | Darken. |
| `00:8A95` | `CA 8A` | `00` | `00:8ACA` | `00:8A88` | Alternate wait. |
| `00:8A97` | `D1 8A` | `00` | `00:8AD1` | `00:8A88` | Alternate seed. |
| `00:8A99` | `73 8B` | `00` | `00:8B73` | `00:8A88` | Return to motion. |
| `00:89BF` | `40 8A` | `00` | `00:8A40` | `00:89BE` | Update. |
| `00:89C2` | `B8 8B` | `00` | `00:8BB8` | `00:89C1` | Publish. |
| `00:89C5` | `79 88 00` | encoded | `00:8879` | `00:89C4` | Wait. |
| `00:8A4C` | `79 8A` | `00` | `00:8A79` | `00:8A4B` | Select state. |
| `00:8A9C` | `A5 8B` | `00` | `00:8BA5` | `00:8A9B` | Position. |
| `00:8AB7` | `A7 D9 04` | encoded | `04:D9A7` | `00:8AB6` | Backup. |
| `00:8AC4` | `CE D9 04` | encoded | `04:D9CE` | `00:8AC3` | First dim. |
| `00:8AD6` | `A5 8B` | `00` | `00:8BA5` | `00:8AD5` | Reposition. |
| `00:8B01` | `CE D9 04` | encoded | `04:D9CE` | `00:8B00` | Brighten. |
| `00:8B60` | `CE D9 04` | encoded | `04:D9CE` | `00:8B5F` | Darken. |
| `04:D9E3` | `F8 D9` | `04` | `04:D9F8` | `04:D9E2` | Subtract. |
| `04:DA14` | `41 DA` | `04` | `04:DA41` | `04:DA13` | Green. |
| `04:DA2C` | `41 DA` | `04` | `04:DA41` | `04:DA2B` | Blue. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:87F4` | `0307F4` | `00:8AA4` | 2 | 1 | 1 | 2 | The two initial delays. |
| `06:87F6` | `0307F6` | `00:8AA9` | 2 | 1 | 1 | 2 | The two destination offsets. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:89A8

Outer iteration and transition.

```asm
; Source    M   X   Instruction       Interpretation
00:89A8   8   8   STZ $0A19         ; Assign selectors zero and one.
00:89AB   8   8   LDA #$01
00:89AD   8   8   STA $0A39
00:89B0   8   8   LDA #$01
00:89B2   8   8   STA $0A18         ; Activate both records.
00:89B5   8   8   STA $0A38
00:89B8   8   8   STZ $0A20         ; Seed both state bytes to zero.
00:89BB   8   8   STZ $0A40
00:89BE   8   8   JSR $8A40         ; Always update the lower address first.
00:89C1   8   8   JSR $8BB8         ; Gather scroll words after the two local copies.
00:89C4   8   8   JSL $008879       ; One ordinary opening wait, which may also redirect the sequence.
00:89C8   8   8   LDA $0A18
00:89CB   8   8   ORA $0A38
00:89CE   8   8   BNE $00:89BE      ; Test both activity bytes after the wait, including the last retirement.
00:89D0   8   8   LDA #$04
00:89D2   8   8   STA $38           ; Advance outer state to four. Clear the next four bytes.
00:89D4   8   8   STZ $39
00:89D6   8   8   STZ $3A
00:89D8   8   8   STZ $3B
00:89DA   8   8   STZ $3C
00:89DC   8   8   RTS
```

### 00:8A40

Track two 32-byte records through D.

```asm
; Source    M   X   Instruction       Interpretation
00:8A40   8   8   PHD
00:8A41   8   8   LDA #$0A
00:8A43   8   8   XBA
00:8A44   8   8   LDA #$18
00:8A46   8   8   TCD               ; Install D=$0A18 while retaining the caller’s D.
00:8A47   8   8   LDA $00
00:8A49   8   8   BEQ $00:8A68      ; Inactive records leave the existing scroll scratch intact.
00:8A4B   8   8   JSR $8A79         ; An active update can clear activity on this visit. Still copy its resulting coordinates.
00:8A4E   8   8   LDA $01
00:8A50   8   8   ASL A
00:8A51   8   8   ASL A
00:8A52   8   8   ASL A
00:8A53   8   8   TAX               ; Selector times eight maps to BG1 or BG2.
00:8A54   8   8   LDA $03
00:8A56   8   8   STA $09D9,X       ; Copy +3,+4 from the horizontal 24-bit value. Omit the fraction at +2.
00:8A59   8   8   LDA $04
00:8A5B   8   8   STA $09DA,X
00:8A5E   8   8   LDA $06
00:8A60   8   8   STA $09DD,X       ; Copy +6,+7 from the vertical 24-bit value. Omit the fraction at +5.
00:8A63   8   8   LDA $07
00:8A65   8   8   STA $09DE,X
00:8A68   8   8   REP #$20
00:8A6A  16   8   CLC
00:8A6B  16   8   TDC
00:8A6C  16   8   ADC #$0020        ; Stride $20.
00:8A6F  16   8   TCD
00:8A70  16   8   CMP #$0A58        ; Stop at $0A58, exclusive.
00:8A73  16   8   SEP #$20
00:8A75   8   8   BNE $00:8A47
00:8A77   8   8   PLD
00:8A78   8   8   RTS               ; B:A=$0A58, M8/X8, C set and V clear. N/Z follow restored D. X and Y depend on the last active update. DBR unchanged.
```

### 00:8A79

First dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:8A79   8   8   LDA $01
00:8A7B   8   8   ASL A
00:8A7C   8   8   TAX
00:8A7D   8   8   JMP ($8A80,X)     ; Selectors zero and one share the second dispatch.
```

### 00:8A84

State dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:8A84   8   8   LDA $08
00:8A86   8   8   ASL A
00:8A87   8   8   TAX
00:8A88   8   8   JMP ($8A8B,X)     ; Eight near pointers. The normal entry reaches states zero through four only.
```

### 00:8A9B

State 0, set up one record.

```asm
; Source    M   X   Instruction       Interpretation
00:8A9B   8   8   JSR $8BA5         ; Initialize integer scroll without clearing fractions yet.
00:8A9E   8   8   LDA #$04
00:8AA0   8   8   STA $13           ; Four motion passes.
00:8AA2   8   8   LDX $01
00:8AA4   8   8   LDA $87F4,X       ; Initial waits $10 and $18 by record.
00:8AA7   8   8   STA $0F
00:8AA9   8   8   LDA $87F6,X       ; Palette byte offsets $40 and $60.
00:8AAC   8   8   STA $10
00:8AAE   8   8   LDA $01
00:8AB0   8   8   BNE $00:8ABA      ; Only selector zero copies the source.
00:8AB2   8   8   LDA #$02
00:8AB4   8   8   LDY #$20
00:8AB6   8   8   JSL $04D9A7       ; Copy $20 bytes beginning at $0340 to $0880. This also zeroes the high byte of $08C0.
00:8ABA   8   8   LDA $10
00:8ABC   8   8   STA $08C0         ; Replace only the low destination byte.
00:8ABF   8   8   LDA #$1F
00:8AC1   8   8   LDY #$20
00:8AC3   8   8   JSL $04D9CE       ; Subtract 31 from all three channels for the first publication.
00:8AC7   8   8   INC $08           ; Enter wait state one.
00:8AC9   8   8   RTS
```

### 00:8ACA

States 1 and 5, delay.

```asm
; Source    M   X   Instruction       Interpretation
00:8ACA   8   8   DEC $0F           ; Predecrement. A zero seed would wrap to 255.
00:8ACC   8   8   BNE $00:8AD0
00:8ACE   8   8   INC $08           ; Only reaching zero advances the state.
00:8AD0   8   8   RTS
```

### 00:8AD1

States 2 and 6, motion seed.

```asm
; Source    M   X   Instruction       Interpretation
00:8AD1   8   8   LDA #$1F
00:8AD3   8   8   STA $11           ; Start the darkening amount at 31.
00:8AD5   8   8   JSR $8BA5         ; Reset integer positions, then clear both fractions.
00:8AD8   8   8   STZ $02
00:8ADA   8   8   STZ $05
00:8ADC   8   8   LDA #$CF
00:8ADE   8   8   STA $0C           ; Horizontal increment $0003CF, or 975 units of 1/256 pixel.
00:8AE0   8   8   LDA #$03
00:8AE2   8   8   STA $0D
00:8AE4   8   8   LDA #$00
00:8AE6   8   8   STA $0E
00:8AE8   8   8   LDA #$83
00:8AEA   8   8   STA $09           ; Vertical increment $FFF983, or minus 1661 in the same units.
00:8AEC   8   8   LDA #$F9
00:8AEE   8   8   STA $0A
00:8AF0   8   8   LDA #$FF
00:8AF2   8   8   STA $0B
00:8AF4   8   8   INC $08           ; The ordinary path enters state three.
00:8AF6   8   8   RTS
```

### 00:8AF7

State 3, decrease subtraction and move only while the vertical increment is negative.

```asm
; Source    M   X   Instruction       Interpretation
00:8AF7   8   8   LDA $10
00:8AF9   8   8   STA $08C0
00:8AFC   8   8   LDA $11
00:8AFE   8   8   LDY #$20
00:8B00   8   8   JSL $04D9CE       ; Use the old amount before decreasing it.
00:8B04   8   8   DEC $11
00:8B06   8   8   DEC $11           ; Decrease by two and clamp any negative byte to zero.
00:8B08   8   8   LDA $11
00:8B0A   8   8   BPL $00:8B0E
00:8B0C   8   8   STZ $11
00:8B0E   8   8   LDA $0B
00:8B10   8   8   BPL $00:8B4C      ; Check the top byte of the current vertical increment before adding either component.
00:8B12   8   8   CLC               ; Horizontal fraction first, then carry through integer low and high.
00:8B13   8   8   LDA $02
00:8B15   8   8   ADC $0C
00:8B17   8   8   STA $02
00:8B19   8   8   LDA $03
00:8B1B   8   8   ADC $0D
00:8B1D   8   8   STA $03
00:8B1F   8   8   LDA $04
00:8B21   8   8   ADC $0E
00:8B23   8   8   STA $04
00:8B25   8   8   CLC
00:8B26   8   8   LDA $05           ; Reset carry and do the vertical 24-bit addition.
00:8B28   8   8   ADC $09
00:8B2A   8   8   STA $05
00:8B2C   8   8   LDA $06
00:8B2E   8   8   ADC $0A
00:8B30   8   8   STA $06
00:8B32   8   8   LDA $07
00:8B34   8   8   ADC $0B
00:8B36   8   8   STA $07
00:8B38   8   8   CLC
00:8B39   8   8   LDA $09           ; Add $50 to the 24-bit vertical increment after moving.
00:8B3B   8   8   ADC #$50
00:8B3D   8   8   STA $09
00:8B3F   8   8   LDA $0A
00:8B41   8   8   ADC #$00
00:8B43   8   8   STA $0A
00:8B45   8   8   LDA $0B
00:8B47   8   8   ADC #$00
00:8B49   8   8   STA $0B
00:8B4B   8   8   RTS               ; The 21st addition takes the increment to +19. The next visit detects that sign.
```

### 00:8B4C

One motion pass completed.

```asm
; Source    M   X   Instruction       Interpretation
00:8B4C   8   8   DEC $13           ; Count down from four.
00:8B4E   8   8   BEQ $00:8B53
00:8B50   8   8   INC $08           ; Enter state four only when another pass remains.
00:8B52   8   8   RTS
```

### 00:8B53

Last pass.

```asm
; Source    M   X   Instruction       Interpretation
00:8B53   8   8   STZ $00           ; Clear activity with state still three. The caller publishes the final position once.
00:8B55   8   8   RTS
```

### 00:8B56

State 4, darken for the next pass.

```asm
; Source    M   X   Instruction       Interpretation
00:8B56   8   8   LDA $10
00:8B58   8   8   STA $08C0
00:8B5B   8   8   LDA $11
00:8B5D   8   8   LDY #$20
00:8B5F   8   8   JSL $04D9CE       ; Apply old amounts 0, 3, ... 30.
00:8B63   8   8   CLC
00:8B64   8   8   LDA $11
00:8B66   8   8   ADC #$03
00:8B68   8   8   STA $11           ; Advance by three, reaching 33 on visit eleven.
00:8B6A   8   8   CMP #$20
00:8B6C   8   8   BCC $00:8B72
00:8B6E   8   8   LDA #$02
00:8B70   8   8   STA $08           ; Restart at state two, where the amount is reset before another application.
00:8B72   8   8   RTS
```

### 00:8B73

State 7.

```asm
; Source    M   X   Instruction       Interpretation
00:8B73   8   8   LDA #$03
00:8B75   8   8   STA $08           ; Select state three on the next visit. No motion on this one.
00:8B77   8   8   RTS
```

### 00:8BA5

Integer position seed.

```asm
; Source    M   X   Instruction       Interpretation
00:8BA5   8   8   REP #$20
00:8BA7  16   8   LDA #$FFB1
00:8BAA  16   8   STA $03           ; Horizontal minus 79.
00:8BAC  16   8   LDA #$0047
00:8BAF  16   8   STA $06           ; Vertical plus 71.
00:8BB1  16   8   SEP #$20
00:8BB3   8   8   RTS               ; Low fractions are outside these two word stores.
```

### 04:D9A7

Capture a contiguous source.

```asm
; Source    M   X   Instruction       Interpretation
04:D9A7   8   8   REP #$30
04:D9A9  16  16   AND #$00FF        ; Ignore B and multiply byte A by 32.
04:D9AC  16  16   ASL A
04:D9AD  16  16   ASL A
04:D9AE  16  16   ASL A
04:D9AF  16  16   ASL A
04:D9B0  16  16   ASL A
04:D9B1  16  16   TAX
04:D9B2  16  16   STX $08C0         ; Keep the full destination offset.
04:D9B5  16  16   STY $0000         ; Save a byte length. The equality loop requires a positive even value for a bounded ordinary copy.
04:D9B8  16  16   LDY #$0000
04:D9BB  16  16   LDA $000300,X     ; Read bank zero explicitly.
04:D9BF  16  16   STA $0880,Y       ; Write consecutive words through DBR.
04:D9C2  16  16   INX
04:D9C3  16  16   INX
04:D9C4  16  16   INY
04:D9C5  16  16   INY
04:D9C6  16  16   CPY $0000
04:D9C9  16  16   BNE $04:D9BB
04:D9CB  16  16   SEP #$30
04:D9CD   8   8   RTL               ; Exit M8/X8 with X and Y truncated, N clear, Z and C set by the final equal compare.
```

### 04:D9CE

Apply one subtraction to the whole saved block.

```asm
; Source    M   X   Instruction       Interpretation
04:D9CE   8   8   REP #$30
04:D9D0  16  16   AND #$00FF
04:D9D3  16  16   STA $08C2         ; Zero-extend the byte amount.
04:D9D6  16  16   STY $0002         ; Use absolute scratch independent of D.
04:D9D9  16  16   LDX $08C0         ; Read both destination bytes. Selector one relies on earlier initialization of the high byte.
04:D9DC  16  16   LDY #$0000
04:D9DF  16  16   LDA $0880,Y       ; Always recompute from the backup, never from the last dimmed output.
04:D9E2  16  16   JSR $D9F8
04:D9E5  16  16   STA $000300,X     ; Write the new word through bank zero.
04:D9E9  16  16   INX
04:D9EA  16  16   INX
04:D9EB  16  16   INY
04:D9EC  16  16   INY
04:D9ED  16  16   CPY $0002
04:D9F0  16  16   BNE $04:D9DF
04:D9F2  16  16   SEP #$30
04:D9F4   8   8   INC $00A1         ; Increment the byte palette request once per block, even if the words match.
04:D9F7   8   8   RTL               ; M8/X8, N/Z follow the request increment, C set from equality. D and DBR retained.
```

### 04:D9F8

Per-word operation, valid here for amounts zero through 31.

```asm
; Source    M   X   Instruction       Interpretation
04:D9F8  16  16   STA $08C4
04:D9FB  16  16   LDA $08C2
04:D9FE  16  16   STA $0000         ; Copy amount for this word.
04:DA01  16  16   LDA $08C4
04:DA04  16  16   AND #$001F        ; Retain red.
04:DA07  16  16   SEC
04:DA08  16  16   SBC $0000
04:DA0B  16  16   BPL $04:DA10
04:DA0D  16  16   LDA #$0000        ; Negative difference clamps to zero.
04:DA10  16  16   STA $08C6
04:DA13  16  16   JSR $DA41         ; Move the amount to green bit positions.
04:DA16  16  16   LDA $08C4
04:DA19  16  16   AND #$03E0        ; Retain green, subtract and clamp in place.
04:DA1C  16  16   SEC
04:DA1D  16  16   SBC $0000
04:DA20  16  16   BPL $04:DA25
04:DA22  16  16   LDA #$0000
04:DA25  16  16   ORA $08C6
04:DA28  16  16   STA $08C6
04:DA2B  16  16   JSR $DA41         ; Shift another five bits for blue.
04:DA2E  16  16   LDA $08C4
04:DA31  16  16   AND #$7C00        ; Ignore the unused high bit of the saved word.
04:DA34  16  16   SEC
04:DA35  16  16   SBC $0000
04:DA38  16  16   BPL $04:DA3D
04:DA3A  16  16   LDA #$0000
04:DA3D  16  16   ORA $08C6         ; Merge all three results without channel borrow.
04:DA40  16  16   RTS
```

### 04:DA41

Advance the channel mask.

```asm
; Source    M   X   Instruction       Interpretation
04:DA41  16  16   ASL $0000         ; Five word shifts of absolute scratch.
04:DA44  16  16   ASL $0000
04:DA47  16  16   ASL $0000
04:DA4A  16  16   ASL $0000
04:DA4D  16  16   ASL $0000
04:DA50  16  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-008b7c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0088a2.md`
- `XSharpShared/Graphics/Snes/SnesTileRenderer.cs`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- Regression. Execute all 150 waits with synthetic distinct palettes and no Start. Check each record’s visits, all four 21-step motions, 11-visit darken intervals and the final fractional residues $FB and $5F despite both displayed integer coordinates reaching zero. Check the single backup, 244 palette publications and the untouched third background.
- SnesTileRenderer.SubtractFixedColor implements the same clamped five-bit differences for valid channel amounts. These routines mutate palette words from a retained source and increment a transfer request. A per-pixel operation alone does not account for the shared backup, start offset and staggered publication. X3StageOpening.ScrollOffset models another stage-specific fill.
- The wait probe assumes admission and does not invoke the interrupt-side palette consumer. The request count is therefore cumulative. No physical frame duration, early Start path, display output or ordinary entry into states five through seven is claimed.
