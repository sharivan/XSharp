# X2 — Dynamic weapon labels, icon strides and the separate Exit block

Entry `$00:C8C8` at file offset `$0048C8` in the unheadered image. The shared label writer at $00:C91D serves both $00:C8C8 and $00:C8E7 (file $0048E7). All use D=0, DBR=$06, M8/X8 and binary arithmetic. The fixed row at byte offset $14 comes first, then acquired rows $12 through zero in steps of two. A zero-terminated byte stream supplies each label. The ordinary icon is two by two with word offsets 0,1,16,17 from its first value. The Exit call at offset $16 instead uses four successive values. It runs after the lives update. No path displays the pointer at $06:9CE2 as an icon.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FBB + X | 1 | Acquisition bit six drives V via BIT. | `00:C8D7` |
| Direct page zero | $10 | 2 | Current DBR-relative stream pointer, later reused for the icon VRAM address. | `00:C8F9`, `00:C907`, `00:C928`, `00:C92E`, `00:C945`, `00:C953` |
| Direct page zero | $00 | 2 | Upper right icon word used to derive the lower pair. | `00:C905`, `00:C910`, `00:C951`, `00:C95C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:9CE2` | `FA 9C` | `06` | `06:9CFA` | `00:C925` | Row 0 label. 9 data bytes precede the terminator. |
| `06:9CE4` | `04 9D` | `06` | `06:9D04` | `00:C925` | Row 1 label. 8 data bytes precede the terminator. |
| `06:9CE6` | `0D 9D` | `06` | `06:9D0D` | `00:C925` | Row 2 label. 6 data bytes precede the terminator. |
| `06:9CE8` | `14 9D` | `06` | `06:9D14` | `00:C925` | Row 3 label. 7 data bytes precede the terminator. |
| `06:9CEA` | `1C 9D` | `06` | `06:9D1C` | `00:C925` | Row 4 label. 8 data bytes precede the terminator. |
| `06:9CEC` | `25 9D` | `06` | `06:9D25` | `00:C925` | Row 5 label. 7 data bytes precede the terminator. |
| `06:9CEE` | `2D 9D` | `06` | `06:9D2D` | `00:C925` | Row 6 label. 8 data bytes precede the terminator. |
| `06:9CF0` | `36 9D` | `06` | `06:9D36` | `00:C925` | Row 7 label. 8 data bytes precede the terminator. |
| `06:9CF2` | `3F 9D` | `06` | `06:9D3F` | `00:C925` | Row 8 label. 7 data bytes precede the terminator. |
| `06:9CF4` | `47 9D` | `06` | `06:9D47` | `00:C925` | Row 9 label. 8 data bytes precede the terminator. |
| `06:9CF6` | `50 9D` | `06` | `06:9D50` | `00:C925` | Row 10 label. 8 data bytes precede the terminator. |
| `06:9CF8` | `59 9D` | `06` | `06:9D59` | `00:C925` | Exit label. 4 data bytes precede the terminator. |
| `00:C44A` | `C8 C8` | `00` | `00:C8C8` | `00:C449` | Write labels and ordinary icons. |
| `00:C44D` | `C0 C9` | `00` | `00:C9C0` | `00:C44C` | Write the two lives words with carry inherited from the last ordinary icon. |
| `00:C450` | `E7 C8` | `00` | `00:C8E7` | `00:C44F` | Write the separate fixed Exit group. |
| `00:C8D0` | `1D C9` | `00` | `00:C91D` | `00:C8CF` | Write its label. |
| `00:C8D3` | `3D C9` | `00` | `00:C93D` | `00:C8D2` | Write its icon. |
| `00:C8DD` | `1D C9` | `00` | `00:C91D` | `00:C8DC` | Write the acquired label. |
| `00:C8E0` | `3D C9` | `00` | `00:C93D` | `00:C8DF` | Append its icon and establish C for the subsequent lives call. |
| `00:C8EF` | `1D C9` | `00` | `00:C91D` | `00:C8EE` | Write the fixed Exit label. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9C9C` | `031C9C` | `00:C93F` | 11 | 2 | 2 | 22 | Ordinary VRAM positions for the icons. |
| `06:9C9C` | `031C9C` | `00:C8F3` | 12 | 2 | 2 | 24 | Same directory including the last position selected by X=$16. This call uses only that last word. |
| `06:9CB4` | `031CB4` | `00:C91F` | 12 | 2 | 2 | 24 | VRAM label positions for both ordinary and Exit calls. |
| `06:9CCC` | `031CCC` | `00:C947` | 11 | 2 | 2 | 22 | Ordinary icon base values. The Exit handler does not index this array. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C449

Caller order at pause opening.

```asm
; Source    M   X   Instruction       Interpretation
00:C449   8   8   JSR $C8C8         ; Write labels and ordinary icons.
00:C44C   8   8   JSR $C9C0         ; Write the two lives words with carry inherited from the last ordinary icon.
00:C44F   8   8   JSR $C8E7         ; Write the separate fixed Exit group.
```

### 00:C8C8

Ordinary rows. The final RTS also terminates the label helper through a backward branch.

```asm
; Source    M   X   Instruction       Interpretation
00:C8C8   8   8   LDA #$80
00:C8CA   8   8   STA $2115         ; Select word increment after the high byte.
00:C8CD   8   8   LDX #$14          ; Fixed offset $14 is independent of acquisition.
00:C8CF   8   8   JSR $C91D         ; Write its label.
00:C8D2   8   8   JSR $C93D         ; Write its icon.
00:C8D5   8   8   LDX #$12          ; Start the ten optional rows at $12.
00:C8D7   8   8   BIT $1FBB,X       ; Memory BIT imports bit six into V independent of the A value.
00:C8DA   8   8   BVC $00:C8E2      ; V clear skips both writes.
00:C8DC   8   8   JSR $C91D         ; Write the acquired label.
00:C8DF   8   8   JSR $C93D         ; Append its icon and establish C for the subsequent lives call.
00:C8E2   8   8   DEX
00:C8E3   8   8   DEX
00:C8E4   8   8   BPL $00:C8D7      ; Repeat through zero. Final X=$FE sets N and clears Z.
00:C8E6   8   8   RTS               ; Return to the caller. When reached via $C930 it instead returns to the relevant label call site.
```

### 00:C8E7

Exit row. X=$16 would exceed the ordinary icon-value range.

```asm
; Source    M   X   Instruction       Interpretation
00:C8E7   8   8   LDA #$80
00:C8E9   8   8   STA $2115         ; Set VMAIN to $80 again.
00:C8EC   8   8   LDX #$16          ; Use index eleven for the label and icon positions.
00:C8EE   8   8   JSR $C91D         ; Write the fixed Exit label.
00:C8F1   8   8   REP #$20
00:C8F3  16   8   LDA $9C9C,X       ; Read only the icon position from the shared tables.
00:C8F6  16   8   STA $2116
00:C8F9  16   8   STA $10           ; Remember the starting VRAM word.
00:C8FB  16   8   LDA #$381A        ; Use an immediate first value independent of $9CCC.
00:C8FE  16   8   STA $2118
00:C901  16   8   INC A
00:C902  16   8   STA $2118         ; Write the adjacent upper word.
00:C905  16   8   STA $00
00:C907  16   8   LDA $10
00:C909  16   8   CLC
00:C90A  16   8   ADC #$0020        ; Start the second row one 32-word line lower.
00:C90D  16   8   STA $2116
00:C910  16   8   LDA $00
00:C912  16   8   INC A             ; Add one to the last upper value instead of the ordinary increment of fifteen.
00:C913  16   8   STA $2118
00:C916  16   8   INC A
00:C917  16   8   STA $2118         ; Write the fourth successive value.
00:C91A  16   8   SEP #$20
00:C91C   8   8   RTS               ; Return with byte A, X=$16 and Y equal to the label length.
```

### 00:C91D

Shared byte-coded label. DBR supplies both the pointer directory and the selected stream.

```asm
; Source    M   X   Instruction       Interpretation
00:C91D   8   8   REP #$20
00:C91F  16   8   LDA $9CB4,X       ; Read the VRAM position with a word load at an even byte offset.
00:C922  16   8   STA $2116
00:C925  16   8   LDA $9CE2,X       ; Use the same offset into the twelve short pointers at $06:9CE2.
00:C928  16   8   STA $10           ; Save the stream address at D+$10.
00:C92A  16   8   SEP #$20
00:C92C   8   8   LDY #$00          ; Begin at byte zero.
00:C92E   8   8   LDA ($10),Y       ; Read one label byte using DBR=$06.
00:C930   8   8   BEQ $00:C8E6      ; Zero terminates without a VRAM write. The branch reuses the RTS at $C8E6.
00:C932   8   8   STA $2118
00:C935   8   8   LDA #$28
00:C937   8   8   STA $2119         ; Commit high attribute $28 and advance one VRAM word.
00:C93A   8   8   INY
00:C93B   8   8   BRA $00:C92E      ; Continue with the next byte. No length guard.
```

### 00:C93D

Two rows of two words for ordinary icons.

```asm
; Source    M   X   Instruction       Interpretation
00:C93D   8   8   REP #$20
00:C93F  16   8   LDA $9C9C,X       ; Fetch the starting VRAM position from $06:9C9C + X.
00:C942  16   8   STA $2116
00:C945  16   8   STA $10           ; Save that word while the same scratch previously held the label pointer.
00:C947  16   8   LDA $9CCC,X       ; Read one of eleven base values.
00:C94A  16   8   STA $2118
00:C94D  16   8   INC A
00:C94E  16   8   STA $2118         ; Upper right is the first value plus one.
00:C951  16   8   STA $00           ; Remember that upper right value.
00:C953  16   8   LDA $10
00:C955  16   8   CLC
00:C956  16   8   ADC #$0020        ; Lower left begins 32 words below the first address.
00:C959  16   8   STA $2116
00:C95C  16   8   LDA $00
00:C95E  16   8   CLC
00:C95F  16   8   ADC #$000F        ; Add fifteen to upper right. This yields the first value plus sixteen and clears C for every reviewed row.
00:C962  16   8   STA $2118
00:C965  16   8   INC A
00:C966  16   8   STA $2118         ; Lower right is one more. INC and the subsequent SEP leave C unchanged.
00:C969  16   8   SEP #$20
00:C96B   8   8   RTS               ; Return with M8/X8. X is still the even selector.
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

- The package exporter reads 24 bytes from $06:9CCC for icon values. The last two bytes coincide with the first label pointer at $06:9CE2. The ordinary native icon reader uses only 22 bytes. X2PauseMenuRaster.Row likewise handles indices zero through ten. The original Exit label and four icon writes already match the existing package VRAM template at their eight word addresses.
- Compare all twelve terminated streams, both position tables and the packaged icon-value span in memory. Sparse and complete inventories verify CPU order, including the fixed row. Each ordinary second-row addition leaves C clear, independent of the initial C. The following lives service consumes that flag.
- The eight-bit label cursor wraps if no zero byte appears. All twelve reviewed streams terminate within ten bytes including the terminator. No malformed-table behavior, visible pixel equality or alternate regional layout is inferred.
