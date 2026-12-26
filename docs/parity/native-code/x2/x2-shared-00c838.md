# X2 — Direct pause bars, ownership and quarter-cell energy

Entry `$00:C838` at file offset `$004838` in the unheadered image. Pause setup calls $00:C838 under forced blank with D=0, DBR=$06 and M8/X8. It first writes a full fixed bar for index ten. The optional scan then visits indices nine through zero in descending order. Each uses bit six of $1FBB + twice the index for ownership, ignores bit seven and clamps the low five bits to 28. Each present bar writes nine consecutive VRAM words through $2118 and $2119. The seven interior cells represent four units each. The two highest optional indices use high byte $3C. All others including the fixed bar use $28. There is no inline queue or wait in this routine.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FBB + X | 1 | Ownership bit six and five-bit energy for even offsets zero through $12. | `00:C84B`, `00:C84E`, `00:C85D` |
| Bank $06 | $9C86 | 22 | Eleven little-endian VRAM word positions, read as two bytes at the same even offset. | `00:C873`, `00:C879` |
| Direct page zero | $00 | 1 | Clamped energy before transfer to X. | `00:C871`, `00:C88A` |
| Direct page zero | $02 | 1 | Interior positions remaining until the fill path reuses X. | `00:C88E`, `00:C8A4`, `00:C8AC` |
| Low WRAM | $0004 | 1 | Attribute byte common to every word of the selected bar. | `00:C83F`, `00:C85A`, `00:C884`, `00:C89E`, `00:C8B3`, `00:C8C1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C447` | `38 C8` | `00` | `00:C838` | `00:C446` | Build all bars before the first label or icon. |
| `00:C847` | `71 C8` | `00` | `00:C871` | `00:C846` | Write the always-present full bar. |
| `00:C867` | `71 C8` | `00` | `00:C871` | `00:C866` | Write the selected bar at its position. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9C86` | `031C86` | `00:C873`, `00:C879` | 11 | 2 | 1 + 1 | 22 | Eleven VRAM positions. Two byte loads share X, offset zero through twenty in steps of two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C446

Call from the display-off opening sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:C446   8   8   JSR $C838         ; Build all bars before the first label or icon.
```

### 00:C838

Fixed bar and the ten optional high bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:C838   8   8   LDA #$80
00:C83A   8   8   STA $2115         ; VMAIN $80 increments the VRAM word address after writing its high byte.
00:C83D   8   8   LDA #$28
00:C83F   8   8   STA $0004         ; Use $28 as the initial high attribute.
00:C842   8   8   LDA #$1C
00:C844   8   8   LDX #$14          ; X=$14 is a byte offset for row ten, with A=28.
00:C846   8   8   JSR $C871         ; Write the always-present full bar.
00:C849   8   8   LDX #$12          ; Begin at index nine.
00:C84B   8   8   LDA $1FBB,X       ; Read the high byte of the inventory pair.
00:C84E   8   8   BIT #$40
00:C850   8   8   BEQ $00:C86A      ; Bit six clear skips the row entirely.
00:C852   8   8   LDY #$28
00:C854   8   8   CPX #$10
00:C856   8   8   BCC $00:C85A      ; Byte offsets below $10 keep $28.
00:C858   8   8   LDY #$3C          ; Offsets $10 and $12 use $3C.
00:C85A   8   8   STY $0004
00:C85D   8   8   AND #$1F          ; Remove the ownership and high status bits.
00:C85F   8   8   CMP #$1D
00:C861   8   8   BCC $00:C865      ; Accept zero through 28.
00:C863   8   8   LDA #$1C          ; Clamp 29 through 31 to 28.
00:C865   8   8   PHX               ; Save the outer selector because the writer consumes X.
00:C866   8   8   JSR $C871         ; Write the selected bar at its position.
00:C869   8   8   PLX
00:C86A   8   8   SEP #$20
00:C86C   8   8   DEX
00:C86D   8   8   DEX               ; Two decrements reach the previous word offset.
00:C86E   8   8   BPL $00:C84B
00:C870   8   8   RTS               ; Return M8/X8, X=$FE, N set and Z clear from the final DEX. C is path-dependent.
```

### 00:C871

The helper needs byte registers, D=0 for counters and DBR=$06 for the position table.

```asm
; Source    M   X   Instruction       Interpretation
00:C871   8   8   STA $00           ; Save the energy before reading the VRAM address.
00:C873   8   8   LDA $9C86,X       ; Low byte of the selected word position in the eleven-entry table at $06:9C86.
00:C876   8   8   STA $2116
00:C879   8   8   LDA $9C87,X       ; Load the high byte from the same position plus one.
00:C87C   8   8   STA $2117
00:C87F   8   8   LDA #$10
00:C881   8   8   STA $2118         ; Write the leading cap.
00:C884   8   8   LDA $0004
00:C887   8   8   STA $2119         ; Commit the high attribute to advance the VRAM address.
00:C88A   8   8   LDX $00           ; X becomes the energy remaining.
00:C88C   8   8   LDA #$07
00:C88E   8   8   STA $02           ; Seven interior positions remain.
00:C890   8   8   LDY #$04          ; Spend at most four units at this position.
00:C892   8   8   LDA #$11          ; Start at the empty cell value.
00:C894   8   8   DEX
00:C895   8   8   BMI $00:C89B      ; DEX from zero to $FF stops before applying another increment.
00:C897   8   8   INC A             ; Each successfully consumed unit increases the cell value once.
00:C898   8   8   DEY
00:C899   8   8   BNE $00:C894
00:C89B   8   8   STA $2118         ; Write the resulting interior word, low byte first.
00:C89E   8   8   LDA $0004
00:C8A1   8   8   STA $2119
00:C8A4   8   8   DEC $02
00:C8A6   8   8   BEQ $00:C8BC      ; After seven cells jump straight to the trailing cap.
00:C8A8   8   8   CPX #$FF
00:C8AA   8   8   BNE $00:C890      ; Continue the regular loop unless energy has underflowed.
00:C8AC   8   8   LDX $02           ; Use the remaining position count as a fill counter.
00:C8AE   8   8   LDA #$11
00:C8B0   8   8   STA $2118         ; Write an empty interior cell at each unfilled position.
00:C8B3   8   8   LDA $0004
00:C8B6   8   8   STA $2119
00:C8B9   8   8   DEX
00:C8BA   8   8   BNE $00:C8AE
00:C8BC   8   8   LDA #$16
00:C8BE   8   8   STA $2118         ; Write the trailing cap.
00:C8C1   8   8   LDA $0004
00:C8C4   8   8   STA $2119
00:C8C7   8   8   RTS               ; Return with the attribute in A. The optional caller restores its own X.
```

## Sources

- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-shared-00ca79.md`
- `docs/parity/native-code/x2/x2-shared-00c96c.md`
- `docs/native-pause-menus.md`
- `tools/PauseMenuExtractor/Program.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuRaster.cs`
- `XSharp.Tests/X2PauseMenuTests.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- X2PauseMenuRaster.Row computes the same seven values from display energy and uses the high attribute for indices eight and nine. Its input validates -1 through 28, whereas the CPU can receive 29 through 31 and clamps them locally. The host composes each row as a unit. Native opening emits all bars before any dynamic labels.
- Compare the 22 bar-position bytes in the existing package against the two interleaved ROM reads. Run all 256 raw input bytes on rotating slot indices, then verify the all-owned ordering and the fixed row. The table addresses are VRAM word positions. The two byte loads use an even selector and a stride of two.
- The tests observe CPU data-port writes in VMAIN $80 order. They do not simulate the display blank interval or whether a subsequent writer replaces a word. The $0600 health and reserve producers execute separately.
