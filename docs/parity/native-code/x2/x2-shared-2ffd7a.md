# X2 — Type $6B palette lookup and shared descending word copy

Entry `$2F:FD7A` at file offset `$17FD7A` in the unheadered image. All three role-eight expiry paths call $2F:FD7A with D on the actor, DBR=$06, A8 and X8. Group g and frame f select one byte at $06:DCB0 + 8g + f for the duration. The source offset comes from the word at $06:DCA8 + 2g, plus 32f, in bank five. The copy begins at $FDB1 in word A with byte indices. PHD and PLD temporarily select D=0, allowing the absolute scratch pointer at $0010 to be used by long indirect indexed addressing. Each word writes its low byte first. X and Y then decrease by two before the sign test. PLD restores actor D and SEP restores byte A. Assigning one to $00A1 publishes the update with N/Z clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$33 | 1 | Countdown reloaded before the transfer. | `2F:FD86` |
| Actor at D | +$35 | 1 | Group index for both lookups. | `2F:FD7A`, `2F:FD8F` |
| Actor at D | +$36 | 1 | Frame for timing and address selection. | `2F:FD80`, `2F:FD9C` |
| Low WRAM | $0010 | 3 | Long source pointer shared with role ten. | `2F:FD8A`, `2F:FD99`, `2F:FDA7`, `2F:FDAA`, `2F:FDB6` |
| Low WRAM | $0300 | 256 | First page of palette staging. Only two subranges are touched by these callers. | `2F:FDB8` |
| Low WRAM | $00A1 | 1 | Publication request. | `2F:FDC6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:DCA8` | `B8 FD` | `05` | `05:FDB8` | `2F:FD96` | Group 0 source base in bank five. |
| `06:DCAA` | `E2 F7` | `05` | `05:F7E2` | `2F:FD96` | Group 1 source base in bank five. |
| `06:DCAC` | `E2 F8` | `05` | `05:F8E2` | `2F:FD96` | Group 2 source base in bank five. |
| `06:DCAE` | `E2 F9` | `05` | `05:F9E2` | `2F:FD96` | Group 3 source base in bank five. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DCA8` | `035CA8` | `2F:FD96` | 4 | 2 | 2 | 8 | Four base words, one per group. |
| `06:DCB0` | `035CB0` | `2F:FD83` | 28 | 1 | 1 | 28 | Three full duration groups and four reached entries of the last group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FD7A

Load the hold duration and select the 32-byte source

```asm
; Source    M   X   Instruction       Interpretation
2F:FD7A   8   8   LDA $35           ; Read the current group.
2F:FD7C   8   8   ASL A             ; Multiply by two.
2F:FD7D   8   8   ASL A             ; Multiply by four.
2F:FD7E   8   8   ASL A             ; Multiply by eight.
2F:FD7F   8   8   CLC               ; Exclude shift carry.
2F:FD80   8   8   ADC $36           ; Add the current frame.
2F:FD82   8   8   TAX               ; Index the duration bytes.
2F:FD83   8   8   LDA $DCB0,X       ; Read the duration.
2F:FD86   8   8   STA $33           ; Reload the actor timer.
2F:FD88   8   8   LDA #$05          ; Select source bank five.
2F:FD8A   8   8   STA $0012         ; Store it via the absolute scratch mirror.
2F:FD8D   8   8   REP #$20          ; Use 16-bit A, keeping byte indices.
2F:FD8F  16   8   LDA $35           ; Load the group and following byte.
2F:FD91  16   8   AND #$00FF        ; Keep the group alone.
2F:FD94  16   8   ASL A             ; Double for word offsets.
2F:FD95  16   8   TAX               ; Transfer low byte to X.
2F:FD96  16   8   LDA $DCA8,X       ; Read the group base.
2F:FD99  16   8   STA $0010         ; Set pointer low and high bytes.
2F:FD9C  16   8   LDA $36           ; Read the frame and following byte.
2F:FD9E  16   8   AND #$00FF        ; Mask off the neighbor.
2F:FDA1  16   8   ASL A             ; Multiply by two.
2F:FDA2  16   8   ASL A             ; Multiply by four.
2F:FDA3  16   8   ASL A             ; Multiply by eight.
2F:FDA4  16   8   ASL A             ; Multiply by sixteen.
2F:FDA5  16   8   ASL A             ; Multiply by 32.
2F:FDA6  16   8   CLC               ; Clear carry.
2F:FDA7  16   8   ADC $0010         ; Add the base as a 16-bit word.
2F:FDAA  16   8   STA $0010         ; Store the resulting source offset.
2F:FDAD  16   8   LDX #$9E          ; Highest destination word starts at $039E.
2F:FDAF  16   8   LDY #$1E          ; Highest source word starts at offset 30.
```

### 2F:FDB1

Copy descending words with D temporarily zero

```asm
; Source    M   X   Instruction       Interpretation
2F:FDB1  16   8   PHD               ; Save actor D.
2F:FDB2  16   8   PEA $0000         ; Push page zero.
2F:FDB5  16   8   PLD               ; Set D to zero.
2F:FDB6  16   8   LDA [$10],Y       ; Read a word through the long scratch pointer at offset Y.
2F:FDB8  16   8   STA $0300,X       ; Store a word in low WRAM at $0300 plus X.
2F:FDBB  16   8   DEX               ; Decrease X once.
2F:FDBC  16   8   DEX               ; Decrease X again.
2F:FDBD  16   8   DEY               ; Decrease Y once.
2F:FDBE  16   8   DEY               ; Decrease Y again and set N on underflow.
2F:FDBF  16   8   BPL $2F:FDB6      ; Continue while the byte is nonnegative.
2F:FDC1  16   8   PLD               ; Restore actor D.
2F:FDC2  16   8   SEP #$20          ; Resume byte A.
2F:FDC4   8   8   LDA #$01          ; Load one.
2F:FDC6   8   8   STA $00A1         ; Set the palette request flag directly.
2F:FDC9   8   8   RTS               ; Return short with byte widths.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-00a409.md`
- `docs/parity/native-code/x2/x2-shared-2ffb34.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `tools/parity/test_x2_banks15_29.py`
- `tools/parity/test_x2_late_successors.py`

## Open questions

- Normal groups zero through two consume eight consecutive delay bytes each. The final group reads only four, so the receipt stops after 28. All four base words are checked separately. With X=$9E and Y=$1E the 16 descending words span $0380..$039F, X ends at $7E and Y at $FE. The companion $FB24 call enters only $FDB1 with X=$50 and Y=$0E. It performs eight transfers, ending with X=$40 and Y=$FE. Regressions compare ordered writes against private reads for both entry contracts.
- The initial frame range is established by the actor substeps, with no bounds check in the common copy. No generic engine animation is assumed to reproduce the overlapping destinations, reverse word order or dirty-byte assignment. Check concurrent updates and interrupt consumption separately. The data receipts here cover the duration bytes and address words only.
