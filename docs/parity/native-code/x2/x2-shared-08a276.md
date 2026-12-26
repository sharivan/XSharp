# X2 — Giga Crush midpoint extents and the zero-radius tail calls

Entry `$08:A276` at file offset `$042276` in the unheadered image. The player dispatch uses M8/X8, DBR=$06, D=$09D8 and binary arithmetic. Outer radius +$4E feeds $08:A276. Inner radius +$99 feeds $08:A302 at file $042302. A nonzero radius r seeds x=0, y=r and a word error of 3 minus 2r. While the unsigned low bytes satisfy y >= x, the walker stores x at scratch[128-y] then y at scratch[128-x]. A negative error adds 4x and 6. A nonnegative error adds 4(x-y) and 10, then decrements y. In both cases the carry from the first word addition participates in the second. Every iteration advances x. Nonzero returns are short, A.low=y, C clear and Y unchanged. Zero jumps to the corresponding plotter and inherits its outputs.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$4E | 1 | Outer radius. | `08:A276` |
| Bank $7F | $BA01 | 128 | Outer symmetric extents. The plotter starts at offset 127 relative to the preceding byte. | `08:A2B8`, `08:A2C2` |
| Player at $09D8 | +$99 | 1 | Inner radius. | `08:A302` |
| Bank $7F | $CC41 | 128 | Inner symmetric extents. The plotter starts at offset 127 relative to the preceding byte. | `08:A344`, `08:A34E` |
| Low WRAM | $0000 | 2 | x initialized as a word and incremented as a byte. | `08:A27D`, `08:A2CD`, `08:A2F9`, `08:A359`, `08:A385` |
| Low WRAM | $0002 | 2 | Zero-extended y with a word decrement. | `08:A283`, `08:A2DF`, `08:A2EE`, `08:A36B`, `08:A37A` |
| Low WRAM | $0004 | 2 | Signed midpoint error, modulo 65536. | `08:A2A5`, `08:A2C8`, `08:A2D3`, `08:A2F4`, `08:A354`, `08:A380` |
| Low WRAM | $0010 | 2 | Low index 127-y. Word INC, byte LDX. | `08:A28E`, `08:A2B5`, `08:A2F1`, `08:A341`, `08:A37D` |
| Low WRAM | $0014 | 1 | Upper index 127-x. | `08:A293`, `08:A2BF`, `08:A2FC`, `08:A34B`, `08:A388` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A07B` | `76 A2` | `08` | `08:A276` | `08:A07A` | Outer midpoint or first outer plot. |
| `08:A07E` | `02 A3` | `08` | `08:A302` | `08:A07D` | Inner midpoint or first inner plot. |
| `08:A081` | `8E A3` | `08` | `08:A38E` | `08:A080` | Always draw the outer bounds. |
| `08:A084` | `30 A4` | `08` | `08:A430` | `08:A083` | Always draw the inner bounds. |
| `08:A27B` | `8E A3` | `08` | `08:A38E` | `08:A27A` | Zero takes the plot path with the original JSR return address. |
| `08:A307` | `30 A4` | `08` | `08:A430` | `08:A306` | Zero takes the plot path with the original JSR return address. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A07A

Phase $0C call order. Both midpoint walks precede both normal plot calls.

```asm
; Source    M   X   Instruction       Interpretation
08:A07A   8   8   JSR $A276         ; Outer midpoint or first outer plot.
08:A07D   8   8   JSR $A302         ; Inner midpoint or first inner plot.
08:A080   8   8   JSR $A38E         ; Always draw the outer bounds.
08:A083   8   8   JSR $A430         ; Always draw the inner bounds.
```

### 08:A276

Outer radius test.

```asm
; Source    M   X   Instruction       Interpretation
08:A276   8   8   LDA $4E           ; Load the current radius byte.
08:A278   8   8   BNE $08:A27D
08:A27A   8   8   JMP $A38E         ; Zero takes the plot path with the original JSR return address.
```

### 08:A27D

Outer initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:A27D   8   8   STZ $0000         ; Clear both bytes of x.
08:A280   8   8   STZ $0001
08:A283   8   8   STA $0002         ; Zero-extend the radius to a word y.
08:A286   8   8   STZ $0003
08:A289   8   8   LDA #$7F
08:A28B   8   8   SEC
08:A28C   8   8   SBC $4E
08:A28E   8   8   STA $0010         ; Only the low byte receives 127 minus r.
08:A291   8   8   LDA #$7F
08:A293   8   8   STA $0014         ; Set the upper index to 127.
08:A296   8   8   LDA $4E
08:A298   8   8   REP #$20          ; Use word A with byte indexes.
08:A29A  16   8   AND #$00FF        ; Remove hidden B before the shift. Carry out is zero.
08:A29D  16   8   ASL A
08:A29E  16   8   ADC #$FFFD        ; Twice r minus three.
08:A2A1  16   8   EOR #$FFFF        ; Negate as a word for the initial error.
08:A2A4  16   8   INC A
08:A2A5  16   8   STA $0004
08:A2A8  16   8   SEP #$20
```

### 08:A2AA

Outer extent stores and negative error.

```asm
; Source    M   X   Instruction       Interpretation
08:A2AA   8   8   LDA $0002
08:A2AD   8   8   CMP $0000         ; Unsigned low byte comparison.
08:A2B0   8   8   BCC $08:A301      ; Exit when y is smaller than x.
08:A2B2   8   8   LDA $0000
08:A2B5   8   8   LDX $0010
08:A2B8   8   8   STA $7FBA01,X     ; Store x at 128 minus y.
08:A2BC   8   8   LDA $0002
08:A2BF   8   8   LDX $0014
08:A2C2   8   8   STA $7FBA01,X     ; Store y at 128 minus x.
08:A2C6   8   8   REP #$20
08:A2C8  16   8   LDA $0004
08:A2CB  16   8   BPL $08:A2DB      ; Test the sign of the word error.
08:A2CD  16   8   LDA $0000
08:A2D0  16   8   ASL A
08:A2D1  16   8   ASL A
08:A2D2  16   8   CLC
08:A2D3  16   8   ADC $0004         ; Add error to four times x.
08:A2D6  16   8   ADC #$0006        ; Retain the carry into the addition of six.
08:A2D9  16   8   BRA $08:A2F4      ; Leave y unchanged.
```

### 08:A2DB

Outer nonnegative error.

```asm
; Source    M   X   Instruction       Interpretation
08:A2DB  16   8   LDA $0000
08:A2DE  16   8   SEC
08:A2DF  16   8   SBC $0002         ; Form x minus y as a word.
08:A2E2  16   8   ASL A
08:A2E3  16   8   ASL A
08:A2E4  16   8   CLC
08:A2E5  16   8   ADC $0004         ; Add the error to the shifted difference.
08:A2E8  16   8   ADC #$000A        ; Retain the carry into the addition of ten.
08:A2EB  16   8   STA $0004         ; This path writes the new error twice.
08:A2EE  16   8   DEC $0002         ; Decrement the full y word.
08:A2F1  16   8   INC $0010         ; Advance the lower offset as a word despite its byte initialization.
```

### 08:A2F4

Outer shared step.

```asm
; Source    M   X   Instruction       Interpretation
08:A2F4  16   8   STA $0004         ; Store the new error.
08:A2F7  16   8   SEP #$20
08:A2F9   8   8   INC $0000         ; Increment the low x byte.
08:A2FC   8   8   DEC $0014         ; Decrement the upper offset byte.
08:A2FF   8   8   BRA $08:A2AA      ; Compare again.
```

### 08:A301

Outer normal return.

```asm
; Source    M   X   Instruction       Interpretation
08:A301   8   8   RTS               ; Carry is clear from CMP on the failed y >= x test.
```

### 08:A302

Inner radius test.

```asm
; Source    M   X   Instruction       Interpretation
08:A302   8   8   LDA $99           ; Load the current radius byte.
08:A304   8   8   BNE $08:A309
08:A306   8   8   JMP $A430         ; Zero takes the plot path with the original JSR return address.
```

### 08:A309

Inner initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:A309   8   8   STZ $0000         ; Clear both bytes of x.
08:A30C   8   8   STZ $0001
08:A30F   8   8   STA $0002         ; Zero-extend the radius to a word y.
08:A312   8   8   STZ $0003
08:A315   8   8   LDA #$7F
08:A317   8   8   SEC
08:A318   8   8   SBC $99
08:A31A   8   8   STA $0010         ; Only the low byte receives 127 minus r.
08:A31D   8   8   LDA #$7F
08:A31F   8   8   STA $0014         ; Set the upper index to 127.
08:A322   8   8   LDA $99
08:A324   8   8   REP #$20          ; Use word A with byte indexes.
08:A326  16   8   AND #$00FF        ; Remove hidden B before the shift. Carry out is zero.
08:A329  16   8   ASL A
08:A32A  16   8   ADC #$FFFD        ; Twice r minus three.
08:A32D  16   8   EOR #$FFFF        ; Negate as a word for the initial error.
08:A330  16   8   INC A
08:A331  16   8   STA $0004
08:A334  16   8   SEP #$20
```

### 08:A336

Inner extent stores and negative error.

```asm
; Source    M   X   Instruction       Interpretation
08:A336   8   8   LDA $0002
08:A339   8   8   CMP $0000         ; Unsigned low byte comparison.
08:A33C   8   8   BCC $08:A38D      ; Exit when y is smaller than x.
08:A33E   8   8   LDA $0000
08:A341   8   8   LDX $0010
08:A344   8   8   STA $7FCC41,X     ; Store x at 128 minus y.
08:A348   8   8   LDA $0002
08:A34B   8   8   LDX $0014
08:A34E   8   8   STA $7FCC41,X     ; Store y at 128 minus x.
08:A352   8   8   REP #$20
08:A354  16   8   LDA $0004
08:A357  16   8   BPL $08:A367      ; Test the sign of the word error.
08:A359  16   8   LDA $0000
08:A35C  16   8   ASL A
08:A35D  16   8   ASL A
08:A35E  16   8   CLC
08:A35F  16   8   ADC $0004         ; Add error to four times x.
08:A362  16   8   ADC #$0006        ; Retain the carry into the addition of six.
08:A365  16   8   BRA $08:A380      ; Leave y unchanged.
```

### 08:A367

Inner nonnegative error.

```asm
; Source    M   X   Instruction       Interpretation
08:A367  16   8   LDA $0000
08:A36A  16   8   SEC
08:A36B  16   8   SBC $0002         ; Form x minus y as a word.
08:A36E  16   8   ASL A
08:A36F  16   8   ASL A
08:A370  16   8   CLC
08:A371  16   8   ADC $0004         ; Add the error to the shifted difference.
08:A374  16   8   ADC #$000A        ; Retain the carry into the addition of ten.
08:A377  16   8   STA $0004         ; This path writes the new error twice.
08:A37A  16   8   DEC $0002         ; Decrement the full y word.
08:A37D  16   8   INC $0010         ; Advance the lower offset as a word despite its byte initialization.
```

### 08:A380

Inner shared step.

```asm
; Source    M   X   Instruction       Interpretation
08:A380  16   8   STA $0004         ; Store the new error.
08:A383  16   8   SEP #$20
08:A385   8   8   INC $0000         ; Increment the low x byte.
08:A388   8   8   DEC $0014         ; Decrement the upper offset byte.
08:A38B   8   8   BRA $08:A336      ; Compare again.
```

### 08:A38D

Inner normal return.

```asm
; Source    M   X   Instruction       Interpretation
08:A38D   8   8   RTS               ; Carry is clear from CMP on the failed y >= x test.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/x2-giga-crush-source.json`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharp.Tests/X2GigaWindowTests.cs`
- `tools/parity/test_x2_bank08_services.py`

## Open questions

- X2GigaWindowControl.Circle implements the intermediate carry and the same two stores. For radii 1, 2, 3, 15, 32, 49, 120, 126 and 127 the probe compares the ordered writes and final word error against an independent recurrence. The radius-127 inner test is synthetic. Captured attacks never require that argument.
- At radius zero the host skips Circle and calls Plot once. The native JMP draws once and the caller draws again. The $04 borrow case executes twenty MVN byte transfers at $08:A3D6, not ten. In the normal cleared case the final buffers agree in all captured rows. Check interruption between draws before attributing any visible effect to the extra pass.
- The lower index increments as a word after a byte-only initialization. Its inherited high byte survives the bounded inputs and is never read by LDX in this loop. Out-of-range radius behavior is not a managed input contract.
