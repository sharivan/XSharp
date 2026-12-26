# X2 — Reverse word fill and a twelve-by-twelve numbered region in WRAM

Entry `$00:A151` at file offset `$002151` in the unheadered image. The long adapter at $00:A151 calls the short body at $00:A155 (file $002155). Initialization fills the 4096-byte span starting at $7F:D000 with word $0200 in descending address order. A second pass places $2000 through $208F in ascending order, twelve words per row on a 64-byte pitch. The last of those words starts at $7F:D2D6. The remaining words retain $0200. The common context has M8/X8, binary arithmetic and DBR=$06. Only the scratch words require the low RAM mirror. No operation depends on D.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FAD | 1 | Stage gate on the near call only. | `00:9E12` |
| Direct page $0000 | $C1 | 1 | Display shadow set before the stage-five call. | `00:9E1B` |
| Low WRAM | $0000 | 2 | Current row start in bytes, incremented by $40 twelve times. | `00:A165`, `00:A174`, `00:A183`, `00:A189` |
| Low WRAM | $0002 | 2 | Row countdown from twelve to zero. | `00:A16B`, `00:A18D` |
| Bank $7F | $D000 | 4096 | 2048 words initialized to $0200, 144 then overwritten on a 32-word pitch. | `00:A15D`, `00:A177` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8A34` | `51 A1 00` | encoded | `00:A151` | `00:8A33` | The long entry preserves the same calling convention as cross-bank callers. |
| `00:9E1E` | `55 A1` | `00` | `00:A155` | `00:9E1D` | Enter at the near address and resume at $9E20. |
| `00:A152` | `55 A1` | `00` | `00:A155` | `00:A151` | Call the body with a local return. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8A33

Opening route described in x2-shared-008a5d.

```asm
; Source    M   X   Instruction       Interpretation
00:8A33   8   8   JSL $00A151       ; The long entry preserves the same calling convention as cross-bank callers.
```

### 00:9E12

A second route calls the body directly.

```asm
; Source    M   X   Instruction       Interpretation
00:9E12   8   8   LDA $1FAD         ; Read the current stage with DBR=$06 and D=0.
00:9E15   8   8   CMP #$05
00:9E17   8   8   BNE $00:9E20      ; All values except five skip the two preparatory actions.
00:9E19   8   8   LDA #$13
00:9E1B   8   8   STA $C1           ; Publish $13 in the display shadow before preparing WRAM.
00:9E1D   8   8   JSR $A155         ; Enter at the near address and resume at $9E20.
```

### 00:A151

Long entry.

```asm
; Source    M   X   Instruction       Interpretation
00:A151   8   8   JSR $A155         ; Call the body with a local return.
00:A154   8   8   RTL               ; Return using the original bank byte.
```

### 00:A155

Initialize and overlay words. No device accesses.

```asm
; Source    M   X   Instruction       Interpretation
00:A155   8   8   REP #$30          ; Force 16-bit accumulator and indexes.
00:A157  16  16   LDA #$0200
00:A15A  16  16   LDX #$0FFE        ; The last aligned word begins two bytes below $7F:E000.
00:A15D  16  16   STA $7FD000,X     ; Store both bytes before moving back by two.
00:A161  16  16   DEX
00:A162  16  16   DEX
00:A163  16  16   BPL $00:A15D      ; The final DEX underflows to $FFFE after writing $7F:D000.
00:A165  16  16   STZ $0000         ; Zero the byte offset in absolute WRAM, independent of D.
00:A168  16  16   LDA #$000C
00:A16B  16  16   STA $0002         ; Twelve rows remain.
00:A16E  16  16   LDA #$2000        ; First overlay word. It continues across row boundaries.
00:A171  16  16   LDY #$000C        ; Reload the twelve-word column count.
00:A174  16  16   LDX $0000         ; Load the start of this row.
00:A177  16  16   STA $7FD000,X     ; Overwrite one aligned word in the filled region.
00:A17B  16  16   INC A             ; One step in the sequence costs two bytes of output.
00:A17C  16  16   INX
00:A17D  16  16   INX
00:A17E  16  16   DEY
00:A17F  16  16   BNE $00:A177      ; Repeat until Y reaches zero.
00:A181  16  16   PHA               ; Save the next ordinal.
00:A182  16  16   CLC
00:A183  16  16   LDA $0000
00:A186  16  16   ADC #$0040        ; Move the row base forward by 32 words. Twenty words per row stay at the fill value.
00:A189  16  16   STA $0000
00:A18C  16  16   PLA               ; Recover the next ordinal, ending at $2090.
00:A18D  16  16   DEC $0002         ; The final decrement sets Z and clears N. The preceding row addition cleared C and V.
00:A190  16  16   BNE $00:A171
00:A192  16  16   SEP #$30          ; Force byte widths, truncating the last X=$02D8 to $D8.
00:A194   8   8   RTS               ; Return with B:A=$2090, X=$D8, Y=0 and scratch words $0300,0.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-008a5d.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `XSharp.Gameplay.X2/X2ObjectGraphicsTransferTask.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- X2ObjectGraphicsTransferTask.Resume models the separate $00:AE17 upload script. Here the CPU writes a numbered region to WRAM without using an upload budget or posting a transfer. A host implementation of the script alone cannot establish this preparation step.
- Check all 2048 final words, both external guard bytes, write order, working registers and return flags. The near route at $9E12 selects stage $05 alone. The distant opening call and that route give identical output with different $C1 preconditions.
- The nearby $8A44 selector $0E queues $0900 bytes from $2B:C1A0. The separately exercised $02:D4E7 selector $A6 can instead request $0800 bytes from $7F:D000 to VRAM word $3000. Confirm which consumer observes this particular buffer and when. A matching address alone cannot establish its lifetime or final display.
