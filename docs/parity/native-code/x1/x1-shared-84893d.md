# X1 — Two 28-word transfers for a diagnostic row

X1 USA v1.0, $84:893D at headerless file offset $02093D. The callers at $84:85AC and $84:8645 finish constructing two buffers under M8/X8, D=$1E08 and DBR=$86. The shared routine consumes only the low byte at D+$29. The second destination is one 32-word tilemap row beyond the first. Neither call waits for DMA. The $80:8332 interrupt consumer reads two consecutive descriptors after the cursor advances. This row mode and the adjacent RGB display both use $0500, but their slot lengths and cursor handling differ.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E08 | +$29 | 1 | Pair index before the caller increments it. Both paths use 0 through 11. | `84:893F` |
| Low bank, DBR $86 | +$A3 | 1 | Eight-byte descriptor offset, advanced by two records. | `84:894E`, `84:8986` |
| Low bank, DBR $86 | +$500 | 16 | Pair at cursor X. Each record contains VMAIN, VMADD word, count word, source low word and source bank. | `84:8951`, `84:8958`, `84:895E`, `84:8961`, `84:8967`, `84:896D`, `84:8974`, `84:8977`, `84:897C`, `84:897F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:8965` | `00 F0` | `7E` | `7E:F000` | `84:8964` | First source with bank supplied at $84:897A. |
| `84:896B` | `00 F1` | `7E` | `7E:F100` | `84:896A` | Second source with the same bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:893D

Append two entries with a shared length and source bank. Keep X narrow.

```asm
; Source    M   X   Instruction       Interpretation
84:893D   8   8   REP #$20          ; REP #$20 leaves X8. A16 will read the next direct-page byte too.
84:893F  16   8   LDA $29
84:8941  16   8   AND #$00FF        ; Ignore D+$2A. Six shifts scale a row by 64 words.
84:8944  16   8   ASL A
84:8945  16   8   ASL A
84:8946  16   8   ASL A
84:8947  16   8   ASL A
84:8948  16   8   ASL A
84:8949  16   8   ASL A
84:894A  16   8   CLC
84:894B  16   8   ADC #$0842        ; VMADD for the upper row = $0842 + 64*row.
84:894E  16   8   LDX $00A3         ; Absolute LDX reads one byte at $00A3. The neighboring $A4 is independent.
84:8951  16   8   STA $0501,X
84:8954  16   8   CLC
84:8955  16   8   ADC #$0020        ; Both half-rows start two words into the 32-word row.
84:8958  16   8   STA $0509,X
84:895B  16   8   LDA #$0038        ; $0038 bytes covers 28 words, not the full 32 words.
84:895E  16   8   STA $0503,X
84:8961  16   8   STA $050B,X
84:8964  16   8   LDA #$F000        ; First DMA source offset $F000.
84:8967  16   8   STA $0505,X
84:896A  16   8   LDA #$F100        ; Second DMA source offset $F100.
84:896D  16   8   STA $050D,X
84:8970  16   8   SEP #$20          ; A8. $80 selects VRAM increment after the high byte.
84:8972   8   8   LDA #$80
84:8974   8   8   STA $0500,X
84:8977   8   8   STA $0508,X
84:897A   8   8   LDA #$7E          ; WRAM bank $7E for both source buffers.
84:897C   8   8   STA $0507,X
84:897F   8   8   STA $050F,X
84:8982   8   8   TXA               ; Return A = old cursor + 16 modulo 256 and X = old cursor.
84:8983   8   8   CLC
84:8984   8   8   ADC #$10
84:8986   8   8   STA $00A3         ; N, Z, V and C reflect the 8-bit addition. No bounds guard or retry.
84:8989   8   8   RTS               ; Return with M8/X8. D, DBR and Y unchanged.
```

## Sources

- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-shared-849156.md`
- `tools/parity/test_x1_bank84_rgb.py`

## Open questions

- Both callers are tested at all twelve rows, including the phase change at index 11. $80:8332 issues the two DMA requests. No VRAM writes or rendering are modeled.
- A synthetic $F0 cursor wraps to zero. The interrupt sees an empty queue even though the last two records are present. Normal occupancy near $F0 is unconfirmed.
- This mode is entered directly in tests. No equivalent retail action or XSharp scene is asserted.
