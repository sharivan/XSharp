# X2 — Stage Select map, five palette bands and repeated endpoint transfers

Entry `$2A:AEFA` at file offset `$152EFA` in the unheadered image. After $00:BF1B calls $2A:ADF2, D=$1E98 and DBR=$06. A changed band at $2A:AEF7 selects this path with byte widths. It widens A and indices, masks the adjacent old band, and moves 64 bytes from bank $05 to low WRAM $03C0. Restoring DBR before the next lookup is essential. The five words at $06:9982 select six more bytes in bank $05 to overwrite $03D6..$03DB. Both moves use MVN with inclusive count minus one in A. The second PLB restores DBR and the code increments $00A1 once in byte mode. The outer routine subsequently mirrors only the low nine position bits to $00B7 and restores D.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Map controller at D | +$2A | 2 | Current and previous bands. Both word loads discard the old high byte. | `2A:AEFC`, `2A:AF1D` |
| Low WRAM | $03C0 | 64 | Base destination. | `2A:AF09`, `2A:AF11`, `2A:AF18` |
| Low WRAM | $03D6 | 6 | Overlay destination within that base. | `2A:AF28`, `2A:AF2E` |
| Low WRAM | $00A1 | 1 | Incremented once after the two moves, with byte wrap. | `2A:AF34` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:AF25` | `82 99` | `06` | `06:9982` | `2A:AF24` | Five near words selected by twice the current band. |
| `06:9982` | `16 D8` | `05` | `05:D816` | `2A:AF24` | Overlay for band 0 read in bank $05 by the second MVN. |
| `06:9984` | `82 F0` | `05` | `05:F082` | `2A:AF24` | Overlay for band 1 read in bank $05 by the second MVN. |
| `06:9986` | `88 F0` | `05` | `05:F088` | `2A:AF24` | Overlay for band 2 read in bank $05 by the second MVN. |
| `06:9988` | `8E F0` | `05` | `05:F08E` | `2A:AF24` | Overlay for band 3 read in bank $05 by the second MVN. |
| `06:998A` | `58 F0` | `05` | `05:F058` | `2A:AF24` | Overlay for band 4 read in bank $05 by the second MVN. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9982` | `031982` | `2A:AF24` | 5 | 2 | 2 | 10 | Source offsets for the six-byte overlay. DBR is restored before the lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:AEFA

First two bands select the low base

```asm
; Source    M   X   Instruction       Interpretation
2A:AEFA   8   8   REP #$30          ; Widen A and both indices.
2A:AEFC  16  16   LDA $2A           ; Load current and preceding bands together.
2A:AEFE  16  16   AND #$00FF        ; Keep only the current band.
2A:AF01  16  16   CMP #$0002        ; Compare with two.
2A:AF04  16  16   BCS $2A:AF0E      ; Carry selects the upper source range.
2A:AF06  16  16   LDX #$D800        ; Load the source offset $D800.
2A:AF09  16  16   LDY #$03C0        ; Load destination $03C0.
2A:AF0C  16  16   BRA $2A:AF14      ; Join the first move.
```

### 2A:AF0E

Remaining bands and common base and overlay transfers

```asm
; Source    M   X   Instruction       Interpretation
2A:AF0E  16  16   LDX #$F042        ; Use source offset $F042 instead.
2A:AF11  16  16   LDY #$03C0        ; Use the same destination.
2A:AF14  16  16   LDA #$003F        ; Load 64 minus one.
2A:AF17  16  16   PHB               ; Save DBR across MVN.
2A:AF18  16  16   MVN $05,$00       ; Copy 64 bytes from bank $05 into bank zero.
2A:AF1B  16  16   PLB               ; Restore DBR=$06 for the lookup.
2A:AF1C  16  16   PHB               ; Save it again.
2A:AF1D  16  16   LDA $2A           ; Reload both band bytes.
2A:AF1F  16  16   AND #$00FF        ; Mask off the previous value.
2A:AF22  16  16   ASL A             ; Convert the band to a word offset.
2A:AF23  16  16   TAX               ; Use X for the pointer selection.
2A:AF24  16  16   LDA $9982,X       ; Load a source word from the five-entry table.
2A:AF27  16  16   TAX               ; Install the bank-$05 source offset.
2A:AF28  16  16   LDY #$03D6        ; Move the destination to byte 22 of the base.
2A:AF2B  16  16   LDA #$0005        ; Load six minus one.
2A:AF2E  16  16   MVN $05,$00       ; Overwrite three color words.
2A:AF31  16  16   PLB               ; Restore DBR=$06.
2A:AF32  16  16   SEP #$30          ; Return to byte widths.
2A:AF34   8   8   INC $00A1         ; Increment the publication byte after both transfers.
2A:AF37   8   8   RTS               ; Return to the shadow-scroll update.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-shared-2aaf38.md`
- `docs/parity/native-code/x2/x2-shared-00bc9c.md`
- `docs/parity/native-code/x2/x2-pool-f653-25.md`
- `tools/parity/test_x2_bank00_select.py`
- `docs/native-pause-menus.md`
- `tools/parity/test_x2_bank2a_map.py`

## Open questions

- For integer positions 256..319, 320..351, 352..383, 384..415 and 416..512, the computed bands are 4, 3, 2, 1 and 0. Bands zero and one use the first base, the rest use the second. At band zero the overlay source is exactly the overwritten portion of the base. The two moves are still performed. The regression checks every integer endpoint, including odd values as arithmetic controls, and the exact order and addresses of 70 writes per refresh against the revision without exporting palette data.
- With all eight weapons and cursor offset 63, visits two and three both transfer band four. The forced endpoint sets +$2B=$FF every visit, defeating the equal-band early return. Left after visit three clears the latch. In the rising pass the four changes occur on visits 36, 52, 68 and 84. Right after visit 133 restarts the decreasing route, changing bands on 183, 199, 215 and 231. Forced refresh resumes on 264. The test runs the actual map wrapper and isolated direction and transition calls in this order, omitting unrelated marker updates and hardware consumption.
- The byte counter wraps from $FF to zero. Its evolution here is before asynchronous consumption. Do not coalesce equal endpoint transfers in an engine comparison solely on the basis of equal final palette bytes. The existing pause-menu implementation does not verify this stage-selection sequence. Live CGRAM timing, concurrent transfers and displayed colors remain open.
