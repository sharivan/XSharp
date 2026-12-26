# X2 — Last inward window step, two palette rows and fixed-color descent

Entry `$00:A985` at file offset `$002985` in the unheadered image. The state-four branch at $00:A983 falls through after adding two to +$35 and obtaining an unsigned result at least $81. D=$0D18, DBR=$06, M8/X8, binary mode. For a zero initial counter the caller takes 65 steps, writes a final crossed pair of left and right edges at 128 and 127 and decrements integer Y from 128 to 63. The continuation copies two independently indexed rows of sixteen words each, increments the pending byte, restores full-width edges, sets the type $42 conversion flag and enters state six with counter 31.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent D | +$35 | 1 | Inward sweep progress then fixed-color descent. | `00:A966`, `00:A973`, `00:A97F`, `00:A9EF` |
| Parent D | +$36 | 1 | Saved stage read at both widths, with high-byte masking on the second access. | `00:A985`, `00:A9A2`, `00:A9A4` |
| Parent D | +$08 | 2 | Integer Y decremented once for each even updated counter. | `00:A977`, `00:A97B` |
| Parent D | +$3A | 1 | Flag tested by the type $42 children. | `00:A9EB` |
| Low WRAM | $0480 | 64 | Two contiguous palette rows published together. | `00:A996`, `00:A9B7`, `00:A9C5` |
| Low WRAM | $00A1 | 1 | Palette pending increment. | `00:A9C5` |
| Low WRAM | $00CB | 3 | Three components set to maximum before the descent. | `00:A9CA`, `00:A9CD`, `00:A9D0` |
| PPU | $2125 | 3 | Window-selection and boundary writes on completion. | `00:A968`, `00:A96D`, `00:A9D6`, `00:A9D9`, `00:A9DE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A9F6` | `16 AC` | `00` | `00:AC16` | `00:A9F5` | Both threshold paths enter the child producer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8860` | `030860` | `00:A98E` | 8 | 2 | 2 | 16 | First palette offsets for saved stages one through eight. |
| `06:8870` | `030870` | `00:A9AF` | 8 | 2 | 2 | 16 | Second palette offsets for the same eight stages. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A963

Existing caller isolated for the exact transfer threshold.

```asm
; Source    M   X   Instruction       Interpretation
00:A963   8   8   LDA #$FF
00:A965   8   8   SEC
00:A966   8   8   SBC $35           ; Use 255 minus the old counter.
00:A968   8   8   STA $2127         ; Right edge first.
00:A96B   8   8   LDA $35
00:A96D   8   8   STA $2126         ; Then left edge from the old counter.
00:A970   8   8   CLC
00:A971   8   8   ADC #$02          ; Add two with C cleared.
00:A973   8   8   STA $35
00:A975   8   8   AND #$01
00:A977   8   8   BNE $00:A97F      ; Only even updated values move the parent.
00:A979   8   8   REP #$20
00:A97B  16   8   DEC $08           ; Decrement integer Y with M16.
00:A97D  16   8   SEP #$20
00:A97F   8   8   LDA $35
00:A981   8   8   CMP #$81          ; Unsigned threshold 129.
00:A983   8   8   BCC $00:A9F5      ; Lower values bypass both copies.
```

### 00:A985

First row at $0480.

```asm
; Source    M   X   Instruction       Interpretation
00:A985   8   8   LDA $36           ; Byte read strips any high adjacent field.
00:A987   8   8   DEC A
00:A988   8   8   ASL A
00:A989   8   8   TAX               ; X indexes the first stage table.
00:A98A   8   8   LDY #$00
00:A98C   8   8   REP #$30          ; Word data and indexes.
00:A98E  16  16   LDA $8860,X       ; Select the offset without the earlier twelve-byte bias.
00:A991  16  16   TAX
00:A992  16  16   LDA $05B100,X     ; Load one source word.
00:A996  16  16   STA $0480,Y       ; Write the low WRAM row.
00:A999  16  16   INX
00:A99A  16  16   INX
00:A99B  16  16   INY
00:A99C  16  16   INY
00:A99D  16  16   CPY #$0020        ; Y counts bytes, increasing by two.
00:A9A0  16  16   BCC $00:A992      ; Exactly sixteen iterations.
```

### 00:A9A2

Second row at $04A0.

```asm
; Source    M   X   Instruction       Interpretation
00:A9A2  16  16   LDA $36           ; Now M16. The read also fetches the byte at +$37.
00:A9A4  16  16   AND #$00FF        ; Explicitly discard that byte.
00:A9A7  16  16   DEC A
00:A9A8  16  16   ASL A
00:A9A9  16  16   TAX               ; Recompute the same index.
00:A9AA  16  16   LDY #$0000
00:A9AD  16  16   REP #$30
00:A9AF  16  16   LDA $8870,X       ; Read the second directory.
00:A9B2  16  16   TAX
00:A9B3  16  16   LDA $05B100,X     ; Use the same long base, with a different offset.
00:A9B7  16  16   STA $04A0,Y       ; Write another sixteen words.
00:A9BA  16  16   INX
00:A9BB  16  16   INX
00:A9BC  16  16   INY
00:A9BD  16  16   INY
00:A9BE  16  16   CPY #$0020
00:A9C1  16  16   BCC $00:A9B3
00:A9C3  16  16   SEP #$30          ; Restore byte modes.
```

### 00:A9C5

Publish both rows and reset the window.

```asm
; Source    M   X   Instruction       Interpretation
00:A9C5   8   8   INC $00A1         ; Increment the pending byte with wrap.
00:A9C8   8   8   LDA #$1F
00:A9CA   8   8   STA $00CB         ; Fixed components all become 31.
00:A9CD   8   8   STA $00CC
00:A9D0   8   8   STA $00CD
00:A9D3   8   8   STZ $00C8
00:A9D6   8   8   STZ $2125         ; Clear window-selection register.
00:A9D9   8   8   STZ $2126         ; Reset the left edge in this same call.
00:A9DC   8   8   LDA #$FF
00:A9DE   8   8   STA $2127         ; Restore right edge 255.
00:A9E1   8   8   STZ $00C9
00:A9E4   8   8   LDA #$3F
00:A9E6   8   8   STA $00CA         ; Set final color control $3F.
00:A9E9   8   8   LDA #$01
00:A9EB   8   8   STA $3A           ; Enable type $42 conversion to the existing polar path.
00:A9ED   8   8   LDA #$1F
00:A9EF   8   8   STA $35           ; Countdown starts at 31.
00:A9F1   8   8   LDA #$06
00:A9F3   8   8   STA $01           ; Next phase is six.
00:A9F5   8   8   JMP $AC16         ; Both threshold paths enter the child producer.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-pool-f653-42.md`
- `docs/parity/native-code/x2/x2-shared-00acff.md`
- `docs/parity/native-code/x2/x2-shared-00abcc.md`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_bank00_award.py`

## Open questions

- The regression runs every saved stage with the global stage fixed at fourteen. For the tested rows the second byte offset exceeds the first by $342E. Both are loaded separately from the image. Tests compare both 32-byte destinations to their sources and verify adjoining guard bytes. The $A1 increment wraps when seeded with $FF. A forced odd count $7F becomes $81 and reaches the copy without decrementing Y.
- During the uninterrupted parent test the writes complete on visit 83. Visits 84 through 115 emit 31 down to zero to all three fixed-color shadows. Visit 116 sees the negative counter and selects state eight. The test observes the direct register writes before and after crossing within visit 83. Their order does not establish that the crossed window was ever visible.
- X2NormalNmiWorkPlanner accepts a Boolean palettePending. The producer here performs INC on a byte. An isolated run of the relocated $7E:2043 consumer skips the full transfer when the byte wraps to zero and requests it for all seven positive cases. Only a trace of outstanding work can establish whether the forced wrap can occur in the scene. PaletteAnimation manages a separate clock. This sequence ties the timing to the parent counter and the two direct window writes.
