# X1 — RGB component reader and writer vectors

X1 USA v1.0, $84:8D57 at headerless file offset $020D57. Use M8/X8, DBR=$86 and D=$1E08. A half contains eight lines of sixteen colors. $0300 + 32*(8*half+line) + 2*slot selects a little-endian color word. Two arrays of three in-bank function pointers perform the read and write. Only the selected five-bit channel wraps. A blue write clears bit 15 as a side effect. The code marks the palette dirty without issuing DMA here.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E08 | +$07 | 1 | Channel selector 0 red, 1 green, 2 blue. | `84:8D7B`, `84:8D96` |
| D = $1E08 | +$08 | 1 | Slot within the selected 16-color line. | `84:8D6C` |
| D = $1E08 | +$10 | 2 | Line, then BG/OBJ half. | `84:8D57`, `84:8D5D` |
| Low bank, DBR $86 | +$00 | 1 | Edit masks in bits 6 and 7. The caller ensures at least one is set. | `84:8D82` |
| Low bank, DBR $86 | +$02 | 2 | Byte offset in the 512-byte palette shadow. | `84:8D69`, `84:8D76`, `84:8DB2`, `84:8DC3`, `84:8DD9`, `84:8DED`, `84:8E0A`, `84:8E2C` |
| Low bank, DBR $86 | +$04 | 2 | Selected five-bit value before and after arithmetic. | `84:8DBB`, `84:8DD1`, `84:8DE5`, `84:8D89`, `84:8D8E`, `84:8D93` |
| Low bank, DBR $86 | +$300 | 512 | BGR555 shadow. The scanner can index all 256 words. | `84:8DB5`, `84:8DC6`, `84:8DDC`, `84:8E02`, `84:8E24`, `84:8E48` |
| Low bank, DBR $86 | +$A1 | 1 | Request publication of the palette. | `84:8D9F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:8D80` | `A3 8D` | `84` | `84:8DA3` | `84:8D7F` | Indexed pointer table in the program bank. Index red/green/blue by 0/2/4. Reader widens X and replaces it with the color offset. |
| `84:8D9B` | `A9 8D` | `84` | `84:8DA9` | `84:8D9A` | Indexed pointer table in the program bank. Recompute the component index and invoke its writer. |
| `84:8DA3` | `AF 8D` | `84` | `84:8DAF` | `84:8D7F` | Red reader. |
| `84:8DA5` | `C0 8D` | `84` | `84:8DC0` | `84:8D7F` | Green reader. |
| `84:8DA7` | `D6 8D` | `84` | `84:8DD6` | `84:8D7F` | Blue reader. |
| `84:8DA9` | `EA 8D` | `84` | `84:8DEA` | `84:8D9A` | Red writer. |
| `84:8DAB` | `07 8E` | `84` | `84:8E07` | `84:8D9A` | Green writer. |
| `84:8DAD` | `29 8E` | `84` | `84:8E29` | `84:8D9A` | Blue writer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:8D57

Compute one byte offset, call the selected reader, edit and dispatch its paired writer.

```asm
; Source    M   X   Instruction       Interpretation
84:8D57   8   8   LDA $11           ; Half zero starts at line zero. Half one starts at line eight.
84:8D59   8   8   ASL A
84:8D5A   8   8   ASL A
84:8D5B   8   8   ASL A
84:8D5C   8   8   CLC
84:8D5D   8   8   ADC $10
84:8D5F   8   8   REP #$20
84:8D61  16   8   AND #$00FF        ; Mask off hidden B before multiplying by the 32-byte stride.
84:8D64  16   8   ASL A
84:8D65  16   8   ASL A
84:8D66  16   8   ASL A
84:8D67  16   8   ASL A
84:8D68  16   8   ASL A
84:8D69  16   8   STA $0002         ; Store the line displacement in absolute scratch, outside the mode direct page.
84:8D6C  16   8   LDA $08
84:8D6E  16   8   AND #$00FF
84:8D71  16   8   ASL A
84:8D72  16   8   CLC
84:8D73  16   8   ADC $0002         ; Add twice the slot index to form the final displacement.
84:8D76  16   8   STA $0002
84:8D79  16   8   SEP #$20
84:8D7B   8   8   LDA $07
84:8D7D   8   8   ASL A
84:8D7E   8   8   TAX
84:8D7F   8   8   JSR ($8DA3,X)     ; Index red/green/blue by 0/2/4. Reader widens X and replaces it with the color offset.
84:8D82   8   8   LDA $0000
84:8D85   8   8   BIT #$40          ; Bit six selects increment, also when both edit bits are present.
84:8D87   8   8   BEQ $84:8D8E
84:8D89   8   8   INC $0004         ; Increment the low component byte only.
84:8D8C   8   8   BRA $84:8D91
```

### 84:8D8E

Compute one byte offset, call the selected reader, edit and dispatch its paired writer.

```asm
; Source    M   X   Instruction       Interpretation
84:8D8E   8   8   DEC $0004         ; The alternate branch decrements without saturation.
84:8D91   8   8   LDA #$E0
84:8D93   8   8   TRB $0004         ; TRB clears the top three bits. Both $FF and $20 wrap.
84:8D96   8   8   LDA $07
84:8D98   8   8   ASL A
84:8D99   8   8   TAX
84:8D9A   8   8   JSR ($8DA9,X)     ; Recompute the component index and invoke its writer.
84:8D9D   8   8   LDA #$01
84:8D9F   8   8   STA $00A1         ; Set the palette-upload request. A=1, N and Z clear. Y and D preserved.
84:8DA2   8   8   RTS
```

### 84:8DAF

Read red from bits 0..4.

```asm
; Source    M   X   Instruction       Interpretation
84:8DAF   8   8   PHP               ; Save P. REP #$30 gives a word index and word color.
84:8DB0   8   8   REP #$30
84:8DB2  16  16   LDX $0002
84:8DB5  16  16   LDA $0300,X
84:8DB8  16  16   AND #$001F        ; Read red from bits 0..4.
84:8DBB  16  16   STA $0004         ; Publish the component in absolute scratch $0004.
84:8DBE  16  16   PLP
```

### 84:8DBF

Read red from bits 0..4.

```asm
; Source    M   X   Instruction       Interpretation
84:8DBF   8   8   RTS               ; P restored. X returns truncated to the original index width.
```

### 84:8DC0

Read green from bits 5..9 with five logical shifts.

```asm
; Source    M   X   Instruction       Interpretation
84:8DC0   8   8   PHP               ; Save P. REP #$30 gives a word index and word color.
84:8DC1   8   8   REP #$30
84:8DC3  16  16   LDX $0002
84:8DC6  16  16   LDA $0300,X
84:8DC9  16  16   AND #$03E0        ; Read green from bits 5..9 with five logical shifts.
84:8DCC  16  16   LSR A             ; Read green from bits 5..9 with five logical shifts.
84:8DCD  16  16   LSR A
84:8DCE  16  16   LSR A
84:8DCF  16  16   LSR A
84:8DD0  16  16   LSR A
84:8DD1  16  16   STA $0004         ; Publish the component in absolute scratch $0004.
84:8DD4  16  16   PLP
```

### 84:8DD5

Read green from bits 5..9 with five logical shifts.

```asm
; Source    M   X   Instruction       Interpretation
84:8DD5   8   8   RTS               ; P restored. X returns truncated to the original index width.
```

### 84:8DD6

Read blue from bits 10..14. Two shifts then XBA put it in the low byte.

```asm
; Source    M   X   Instruction       Interpretation
84:8DD6   8   8   PHP               ; Save P. REP #$30 gives a word index and word color.
84:8DD7   8   8   REP #$30
84:8DD9  16  16   LDX $0002
84:8DDC  16  16   LDA $0300,X
84:8DDF  16  16   AND #$7C00        ; Read blue from bits 10..14. Two shifts then XBA put it in the low byte.
84:8DE2  16  16   LSR A
84:8DE3  16  16   LSR A
84:8DE4  16  16   XBA               ; Read blue from bits 10..14. Two shifts then XBA put it in the low byte.
84:8DE5  16  16   STA $0004         ; Publish the component in absolute scratch $0004.
84:8DE8  16  16   PLP
```

### 84:8DE9

Read blue from bits 10..14. Two shifts then XBA put it in the low byte.

```asm
; Source    M   X   Instruction       Interpretation
84:8DE9   8   8   RTS               ; P restored. X returns truncated to the original index width.
```

### 84:8DEA

Replace bits zero through four. Preserve bit 15.

```asm
; Source    M   X   Instruction       Interpretation
84:8DEA   8   8   PHP               ; Preserve P, then widen the accumulator and both indices.
84:8DEB   8   8   REP #$30
84:8DED  16  16   LDX $0002
84:8DF0  16  16   LDA $0300,X
84:8DF3  16  16   AND #$FFE0        ; Replace bits zero through four. Preserve bit 15.
84:8DF6  16  16   STA $0300,X
84:8DF9  16  16   LDA $0004
84:8DFC  16  16   AND #$001F
84:8DFF  16  16   ORA $0300,X       ; OR the new value with the already masked palette word.
84:8E02  16  16   STA $0300,X
84:8E05  16  16   PLP
```

### 84:8E06

Replace bits zero through four. Preserve bit 15.

```asm
; Source    M   X   Instruction       Interpretation
84:8E06   8   8   RTS               ; Return with caller widths restored, leaving A and X as scratch.
```

### 84:8E07

Replace green after five left shifts. Preserve bit 15.

```asm
; Source    M   X   Instruction       Interpretation
84:8E07   8   8   PHP               ; Preserve P, then widen the accumulator and both indices.
84:8E08   8   8   REP #$30
84:8E0A  16  16   LDX $0002
84:8E0D  16  16   LDA $0300,X
84:8E10  16  16   AND #$FC1F        ; Replace green after five left shifts. Preserve bit 15.
84:8E13  16  16   STA $0300,X
84:8E16  16  16   LDA $0004
84:8E19  16  16   AND #$001F
84:8E1C  16  16   ASL A
84:8E1D  16  16   ASL A
84:8E1E  16  16   ASL A
84:8E1F  16  16   ASL A
84:8E20  16  16   ASL A
84:8E21  16  16   ORA $0300,X       ; OR the new value with the already masked palette word.
84:8E24  16  16   STA $0300,X
84:8E27  16  16   PLP
```

### 84:8E28

Replace green after five left shifts. Preserve bit 15.

```asm
; Source    M   X   Instruction       Interpretation
84:8E28   8   8   RTS               ; Return with caller widths restored, leaving A and X as scratch.
```

### 84:8E29

Replace blue. The $03FF mask also clears bit 15.

```asm
; Source    M   X   Instruction       Interpretation
84:8E29   8   8   PHP               ; Preserve P, then widen the accumulator and both indices.
84:8E2A   8   8   REP #$30
84:8E2C  16  16   LDX $0002
84:8E2F  16  16   LDA $0300,X
84:8E32  16  16   AND #$03FF        ; Replace blue. The $03FF mask also clears bit 15.
84:8E35  16  16   STA $0300,X
84:8E38  16  16   LDA $0004
84:8E3B  16  16   AND #$001F
84:8E3E  16  16   SEP #$20          ; Briefly select M8 for the byte exchange.
84:8E40   8  16   XBA
84:8E41   8  16   REP #$20
84:8E43  16  16   ASL A             ; Two word shifts finish positioning the blue field.
84:8E44  16  16   ASL A
84:8E45  16  16   ORA $0300,X       ; OR the new value with the already masked palette word.
84:8E48  16  16   STA $0300,X
84:8E4B  16  16   PLP
```

### 84:8E4C

Replace blue. The $03FF mask also clears bit 15.

```asm
; Source    M   X   Instruction       Interpretation
84:8E4C   8   8   RTS               ; Return with caller widths restored, leaving A and X as scratch.
```

## Sources

- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-shared-849156.md`
- `tools/parity/test_x1_bank84_rgb.py`
- `tools/parity/native_notes/x1-shared-84898a.json`

## Open questions

- The 360 component trials combine both halves, boundary lines and slots, each component, three masks and five component values. Their input colors are synthetic words, including bit 15.
- The sequels and XSharp have not been shown to implement these editor controls. The arithmetic does not describe normal palette fading.
