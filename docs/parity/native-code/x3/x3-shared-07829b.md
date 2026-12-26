# X3 — CX4 opening request carries 36 triplets and 54 endpoint pairs

$07:829B (headerless file offset $03829B). Every admitted iteration runs the WRAM-port fill, $07:82DA (file $0382DA) to stage the records and $07:829B to fill the parameter window, then calls the boot-installed $7E:26B2 with A=5 and Y=0. This ordering is independent of the later phase update. D=0, DBR=$06, binary M8/X8. This is CPU-side evidence. The projected coordinates are not inferred from the input.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Page zero | $00 | 2 | Input copy loop counter. The adjacent byte is explicitly zeroed before widening. | `07:82DD`, `07:82DF`, `07:830D` |
| Low WRAM | $0A58 | 4 | Three current parameters and the phase ramp. | `07:8011`, `07:8017`, `07:801D`, `07:8023`, `07:82A7`, `07:82B3`, `07:82BF`, `07:82CD` |
| CX4 window | $6000 + 16i | 16 | Only the three low-byte and word pairs are initialized. | `07:82E6`, `07:82E9`, `07:82EC`, `07:82F2`, `07:82F8`, `07:82FE` |
| CX4 window | $6B00 | 110 | Count followed by 54 pairs of vertex indices. | `07:8317` |
| CX4 window | $7F80 | 15 | Five consecutive parameter fields. | `07:829E`, `07:82AA`, `07:82B6`, `07:82C2`, `07:82C7`, `07:82D0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:80CD` | `67 83` | `07` | `07:8367` | `07:80CC` | Recurring fill. |
| `07:80D0` | `DA 82` | `07` | `07:82DA` | `07:80CF` | Record preparation. |
| `07:80D3` | `9B 82` | `07` | `07:829B` | `07:80D2` | Parameter block. |
| `07:80E0` | `B2 26 7E` | encoded | `7E:26B2` | `07:80DF` | Relocated request. |
| `07:80E5` | `9E 83` | `07` | `07:839E` | `07:80E4` | CPU response consumer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B122` | `033122` | `07:82EF`, `07:82F5`, `07:82FB` | 36 | 6 | 2 + 2 + 2 | 216 | Three short words per input vertex. The positive count at $06:B121 supplies the loop bound. |
| `06:B1FA` | `0331FA` | `07:8314` | 55 | 2 | 2 | 110 | Operand `06:B1F8`, first byte index 2. Count word and 54 endpoint pairs. The read order is descending and excludes index zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:800E

Initial phase values.

```asm
; Source    M   X   Instruction       Interpretation
07:800E   8   8   LDA $B11A
07:8011   8   8   STA $0A58         ; Load the three input bytes in order before the first request.
07:8014   8   8   LDA $B11B
07:8017   8   8   STA $0A59
07:801A   8   8   LDA $B11C
07:801D   8   8   STA $0A5A
07:8020   8   8   STZ $0A5C
07:8023   8   8   STZ $0A5B         ; The fourth parameter begins at zero. Later admitted iterations use the current four bytes.
```

### 07:80CC

Request order.

```asm
; Source    M   X   Instruction       Interpretation
07:80CC   8   8   JSR $8367
07:80CF   8   8   JSR $82DA         ; Build the vertex and endpoint records only after programming the zero fill in x3-shared-078321.
07:80D2   8   8   JSR $829B         ; Publish parameters after the count and endpoint copy.
07:80D5   8   8   LDA #$31
07:80D7   8   8   STA $4200
07:80DA   8   8   SEI               ; Mask CPU interrupts around the WRAM request.
07:80DB   8   8   LDA #$05
07:80DD   8   8   LDY #$00
07:80DF   8   8   JSL $7E26B2       ; The relocated service polls bit six, writes $05, $00, $00 to $7F4D..4F and waits again.
07:80E3   8   8   CLI
07:80E4   8   8   JSR $839E         ; Consume the returned records after CLI. See the separate drawing loop review.
```

### 07:829B

Five three-byte parameter fields.

```asm
; Source    M   X   Instruction       Interpretation
07:829B   8   8   LDA $B121
07:829E   8   8   STA $7F80         ; Count 36, extended with two zero bytes.
07:82A1   8   8   STZ $7F81
07:82A4   8   8   STZ $7F82
07:82A7   8   8   LDA $0A58
07:82AA   8   8   STA $7F83         ; Second field low byte from $0A58.
07:82AD   8   8   STZ $7F84
07:82B0   8   8   STZ $7F85
07:82B3   8   8   LDA $0A59
07:82B6   8   8   STA $7F86         ; Third field low byte from $0A59.
07:82B9   8   8   STZ $7F87
07:82BC   8   8   STZ $7F88
07:82BF   8   8   LDA $0A5A
07:82C2   8   8   STA $7F89         ; Fourth field starts with $0A5A.
07:82C5   8   8   LDA #$90
07:82C7   8   8   STA $7F8A         ; Only this middle byte is nonzero, a fixed $90.
07:82CA   8   8   STZ $7F8B
07:82CD   8   8   LDA $0A5B
07:82D0   8   8   STA $7F8C         ; Fifth field starts with the current ramp byte.
07:82D3   8   8   STZ $7F8D
07:82D6   8   8   STZ $7F8E
07:82D9   8   8   RTS               ; A low and N/Z reflect $0A5B. Last two STZ operations preserve flags. C/V, B, X, Y, D, DBR and widths unchanged.
```

### 07:82DA

Sparse coordinate records and descending endpoint copy.

```asm
; Source    M   X   Instruction       Interpretation
07:82DA   8   8   LDA $B121
07:82DD   8   8   STA $00           ; Set the page-zero word to 36 by clearing the adjacent byte.
07:82DF   8   8   STZ $01
07:82E1   8   8   LDX #$00
07:82E3   8   8   TXY
07:82E4   8   8   REP #$30          ; Widen both A and indexes only after clearing X and Y.
07:82E6  16  16   STZ $6000,X       ; Three zero words precede three unaligned word stores. They leave low bytes at +0, +4 and +8 zero.
07:82E9  16  16   STZ $6004,X
07:82EC  16  16   STZ $6008,X
07:82EF  16  16   LDA $B122,Y
07:82F2  16  16   STA $6001,X       ; Write the three ROM words at offsets one, five and nine. Bytes three, seven and eleven through fifteen are untouched.
07:82F5  16  16   LDA $B124,Y
07:82F8  16  16   STA $6005,X
07:82FB  16  16   LDA $B126,Y
07:82FE  16  16   STA $6009,X
07:8301  16  16   CLC
07:8302  16  16   TYA
07:8303  16  16   ADC #$0006        ; Advance source by six bytes.
07:8306  16  16   TAY
07:8307  16  16   CLC
07:8308  16  16   TXA
07:8309  16  16   ADC #$0010        ; Advance destination by sixteen bytes.
07:830C  16  16   TAX
07:830D  16  16   DEC $00           ; Count down as a word. The fixed revision has a positive count.
07:830F  16  16   BNE $07:82E6
07:8311  16  16   LDX #$006E        ; Start at index 110 and descend by two through index two.
07:8314  16  16   LDA $B1F8,X
07:8317  16  16   STA $6AFE,X       ; The base operands precede the first actual records by two bytes. Copy 55 words from $06:B1FA..B267 to $6B00..6B6D, writing the count last.
07:831A  16  16   DEX
07:831B  16  16   DEX
07:831C  16  16   BNE $07:8314
07:831E  16  16   SEP #$30
07:8320   8   8   RTS               ; Return B:A=$0036, X=0, Y=$D8, Z set by DEX and N/C/V clear. Page-zero count exhausted and both widths narrow.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0088a2.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-008bb4.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`

## Open questions

- Regression. Use the real boot copy, admit the wait once and seed ready device status. Inspect all sparse records, the descending 110 bytes, the fixed $90, the three command bytes and the final poll. Repeat with four distinct parameter bytes.
- X2Cx4Geometry computes heading and polar velocity for X2. Its result is not a fixture for the X3 opening record format. Capture projected $6001 and $6005 words and the $6600 region at the $07:80E4 handoff for a managed comparison.
- No device response is synthesized on the real request path. The consumer tests use separate, explicitly seeded fixtures.
