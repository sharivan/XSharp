# X3 — Horizontal patch boundary, tail-first queue and row packing

$02:C584 (headerless file offset $014584). The patch interpreter uses one split when the accepted horizontal run crosses a 32-word row. The tail goes first, preserving each layer’s page pair. The final head submission restores the original source and leaves it at the first tail cell after consumption. The horizontal payload writer at $02:C6CB (file $0146CB) takes words 0,1 for the upper row and 2,3 for the lower. D=0, DBR=$05 for runs, M16/X16, binary arithmetic. The 101 bytes at X1 $04:8182 and X2 $2A:A984 match the X3 splitter after changing the four count operands from $1FA3 or $1FE0 to $1FE4.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | $08 | 2 | Second command displacement in destination words. Its parity chooses the boundary helper. | `02:C55B`, `02:C55E` |
| Direct page zero | $0C | 2 | First command destination. Restored before the head. | `02:C58A`, `02:C5D4`, `02:C5E5`, `02:C572` |
| Direct page zero | $12 | 2 | Saved head destination, separate from the long output pointers. | `02:C599`, `02:C56F` |
| Direct page zero | $14 | 3 | First queue record, in bank $7E. | `02:C6D1`, `02:C6DB` |
| Direct page zero | $18 | 3 | Second queue record, in bank $7E. | `02:C6E5`, `02:C6EF` |
| Direct page zero | $1C | 2 | Current script source. Points to the first tail ID after a split and final head consumption. | `02:C59C`, `02:C5C6`, `02:C577`, `02:C6B6` |
| Direct page zero | $1E | 2 | Saved source before skipping the head. | `02:C59E`, `02:C574` |
| Direct page zero | $22 | 2 | Inclusive end word on fit. Exclusive layer limit on split. | `02:C58C`, `02:C593`, `02:C5D2`, `02:C5DD` |
| Direct page zero | $24 | 2 | Descriptor address in the temporary data bank. Incremented after each word. | `02:C6CB`, `02:C6D5`, `02:C6DF`, `02:C6E9`, `02:C6ED` |
| Direct page zero | $26 | 2 | Transient full count then saved head length. | `02:C5A4`, `02:C5B1`, `02:C579` |
| Direct page zero | $28 | 2 | Layer displacement, zero or $7E00 under the reviewed interpreter. | `02:C5CB`, `02:C5CD` |
| Low WRAM | $1FE4 | 2 | Accepted count then remaining cells in the current segment. | `02:C584`, `02:C5B9`, `02:C5BC`, `02:C57C`, `02:C6BA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:C561` | `84 C5` | `02` | `02:C584` | `02:C560` | Horizontal split. |
| `02:C568` | `E9 C5` | `02` | `02:C5E9` | `02:C567` | Vertical split. |
| `02:C56D` | `43 C6` | `02` | `02:C643` | `02:C56C` | Tail pair. |
| `02:C580` | `43 C6` | `02` | `02:C643` | `02:C57F` | Final pair. |
| `02:C6AE` | `F4 C6` | `02` | `02:C6F4` | `02:C6AD` | Vertical payload. |
| `02:C6B3` | `CB C6` | `02` | `02:C6CB` | `02:C6B2` | Horizontal payload. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:C55A

Choose the horizontal test for an even second destination offset.

```asm
; Source    M   X   Instruction       Interpretation
02:C55A  16  16   PHY               ; Save the next script index.
02:C55B  16  16   LDA $08
02:C55D  16  16   LSR A
02:C55E  16  16   BCS $02:C567      ; The vertical $0001 case uses the existing column test.
02:C560  16  16   JSR $C584         ; Horizontal $0020. The initial destination comes from $02:C719 and is even.
02:C563  16  16   BCS $02:C57F      ; Carry set means the final word is inside the same row.
02:C565  16  16   BRA $02:C56C
```

### 02:C567

An optional first pair precedes the final pair.

```asm
; Source    M   X   Instruction       Interpretation
02:C567  16  16   JSR $C5E9
02:C56A  16  16   BCS $02:C57F
02:C56C  16  16   JSR $C643         ; Submit the wrapped cells at the advanced source first.
02:C56F  16  16   LDA $0012
02:C572  16  16   STA $0C           ; Restore destination.
02:C574  16  16   LDA $001E
02:C577  16  16   STA $1C           ; Restore starting source.
02:C579  16  16   LDA $0026
02:C57C  16  16   STA $1FE4         ; Reload only the number of cells before the seam.
02:C57F  16  16   JSR $C643         ; Submit the head or the entire unsplit run. No second boundary test.
02:C582  16  16   PLY               ; Restore the script index and set N/Z from that word.
02:C583  16  16   RTS
```

### 02:C584

Compare the inclusive endpoint. On crossing, prepare the tail.

```asm
; Source    M   X   Instruction       Interpretation
02:C584  16  16   LDA $1FE4
02:C587  16  16   ASL A             ; Each accepted 16×16 cell spans two destination words per row.
02:C588  16  16   DEC A
02:C589  16  16   CLC
02:C58A  16  16   ADC $0C
02:C58C  16  16   STA $22           ; Last word = first destination + 2×count − 1.
02:C58E  16  16   LDA $0C
02:C590  16  16   ORA #$001F        ; Inclusive end of the containing 32-word row.
02:C593  16  16   CMP $22
02:C595  16  16   BCS $02:C5E8      ; Unsigned greater or equal returns with C set. Z means exact fit. X, source, count and destination unchanged. A is the row end.
02:C597  16  16   LDA $0C
02:C599  16  16   STA $0012         ; Preserve the original destination.
02:C59C  16  16   LDA $1C
02:C59E  16  16   STA $001E         ; Preserve the original script data pointer.
02:C5A1  16  16   LDA $1FE4
02:C5A4  16  16   STA $0026         ; Transient full count. The store below replaces it.
02:C5A7  16  16   LDA $0C
02:C5A9  16  16   ORA #$001F
02:C5AC  16  16   INC A
02:C5AD  16  16   SEC
02:C5AE  16  16   SBC $0C
02:C5B0  16  16   LSR A
02:C5B1  16  16   STA $0026         ; Head cells = (32 − (destination & 31)) / 2 for these even destinations.
02:C5B4  16  16   EOR #$FFFF
02:C5B7  16  16   INC A
02:C5B8  16  16   CLC
02:C5B9  16  16   ADC $1FE4
02:C5BC  16  16   STA $1FE4         ; Subtract the head length by adding its word negation to the original count.
02:C5BF  16  16   LDA $0026
02:C5C2  16  16   ASL A
02:C5C3  16  16   CLC
02:C5C4  16  16   ADC $1C
02:C5C6  16  16   STA $1C           ; Advance the source by two bytes per skipped head cell.
02:C5C8  16  16   LDX #$5800        ; Foreground window [$5000,$5800).
02:C5CB  16  16   LDA $28
02:C5CD  16  16   BEQ $02:C5D2
02:C5CF  16  16   LDX #$6000        ; A nonzero layer word selects [$5800,$6000).
02:C5D2  16  16   STX $22
02:C5D4  16  16   LDA $0C
02:C5D6  16  16   AND #$FFE0        ; Preserve the row, clear the horizontal displacement.
02:C5D9  16  16   CLC
02:C5DA  16  16   ADC #$0400        ; Step to the next $400-word page.
02:C5DD  16  16   CMP $22
02:C5DF  16  16   BCC $02:C5E5      ; Crossing the upper bound, including exact equality, requires a backward wrap.
02:C5E1  16  16   SEC
02:C5E2  16  16   SBC #$0800        ; Return to the first page in the same layer.
02:C5E5  16  16   STA $0C
02:C5E7  16  16   CLC               ; C clear means two submissions. A=new destination, X=exclusive limit, N/Z from the compare or subtraction, V from the last ADC or SBC.
02:C5E8  16  16   RTS               ; Y, DBR, D and widths survive either outcome.
```

### 02:C6A5

Existing source-bank and axis selection.

```asm
; Source    M   X   Instruction       Interpretation
02:C6A5   8  16   PLB               ; Use the layer bank saved from $09C7 or $09CA. Absolute $1FEA now requires a bank with the low WRAM mapping.
02:C6A6   8  16   REP #$20
02:C6A8  16  16   LDA $1FEA
02:C6AB  16  16   BEQ $02:C6B2      ; Zero selects the horizontal path.
02:C6AD  16  16   JSR $C6F4         ; Existing vertical packer alternates the two outputs instead.
02:C6B0  16  16   BRA $02:C6B5
```

### 02:C6B2

Route the current descriptor before advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
02:C6B2  16  16   JSR $C6CB         ; One four-word descriptor at DBR:($24).
02:C6B5  16  16   PLB               ; Restore script bank $05.
02:C6B6  16  16   INC $1C
02:C6B8  16  16   INC $1C
02:C6BA  16  16   DEC $1FE4         ; Each call consumes one replacement ID. Zero is not a safe initial count.
02:C6BD  16  16   BNE $02:C68A
```

### 02:C6CB

Horizontal payload writer.

```asm
; Source    M   X   Instruction       Interpretation
02:C6CB  16  16   LDA ($24)         ; Y starts at four for the first cell, past the command header.
02:C6CD  16  16   INC $24
02:C6CF  16  16   INC $24
02:C6D1  16  16   STA [$14],Y       ; Top left to command one.
02:C6D3  16  16   INY
02:C6D4  16  16   INY
02:C6D5  16  16   LDA ($24)
02:C6D7  16  16   INC $24
02:C6D9  16  16   INC $24
02:C6DB  16  16   STA [$14],Y       ; Top right two bytes later.
02:C6DD  16  16   DEY               ; Back up to the same starting offset for command two.
02:C6DE  16  16   DEY
02:C6DF  16  16   LDA ($24)
02:C6E1  16  16   INC $24
02:C6E3  16  16   INC $24
02:C6E5  16  16   STA [$18],Y       ; Bottom left to command two.
02:C6E7  16  16   INY
02:C6E8  16  16   INY
02:C6E9  16  16   LDA ($24)
02:C6EB  16  16   INC $24
02:C6ED  16  16   INC $24
02:C6EF  16  16   STA [$18],Y       ; Bottom right two bytes later.
02:C6F1  16  16   INY
02:C6F2  16  16   INY
02:C6F3  16  16   RTS               ; Y advanced by four, $24 by eight, A=last source word, N/Z from Y. X, C, V, D, DBR and widths unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-event-1b.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-21.md`
- `docs/parity/native-code/x3/x3-shared-13cfe6.md`
- `docs/parity/native-code/x2/x2-event-1b.md`
- `XSharp/Engine/Entities/Logical/MapPatch.cs`
- `XSharp.Tests/X1HighwayGraphicsTests.cs`

## Open questions

- Regression. Compare every splitter byte across the three revisions with explicit operand substitutions. Sweep both pages in each layer, all even columns and exact fit versus one-cell spill. Use distinct synthetic descriptor words through the real queue writer. Check tail-first command destinations and payloads, the final source, queue cursor and preserved script index.
- MapPatch.Write checks resolved replacements and mutates the foreground layout. X1HighwayGraphicsTests separately models extra work on a page crossing. Compare X3 background edits and CPU submission order at the page seam, including the extra pair of headers. Equal final map cells cannot establish queue timing.
- The horizontal path takes a positive accepted count. The test covers one seam at a time. Longer raw runs are filtered upstream and the splitter does not iterate across multiple pages. Event $1B placement and visibility remain separate questions.
