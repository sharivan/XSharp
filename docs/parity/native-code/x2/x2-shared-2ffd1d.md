# X2 — The seven-step scene palette signals completion only on the seventh copy

Entry `$2F:FD1D` at file offset `$17FD1D` in the unheadered image. At $00:A69D the third successful launch check clears $1F55, sets $1F56 to 75 and selects offset six. The following iteration enters this long service with D=0, DBR=$06 and M8/X8. Only a decrement to zero copies a row. It reloads four before reading a byte offset from $06:DDDB and copying 32 bytes from $05:D3E0 plus the offset to $0340. Publication writes $A1=1, then advances the index. The first publication issues a zero-argument command. The seventh returns A.low=1 with Z clear. All other returns have A.low=0 with Z set. The caller consumes Z and disables further palette calls.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F56 | 1 | Countdown initialized at 75 then reloaded with four. | `2F:FD1D`, `2F:FD24` |
| Low WRAM | $1F55 | 1 | Zero-based table index until incremented for completion tests. | `2F:FD34`, `2F:FD4D`, `2F:FD50`, `2F:FD53`, `2F:FD5A` |
| D | $10 | 3 | Long source pointer to $05:D3E0. Y supplies the row and byte. | `2F:FD2A`, `2F:FD2E`, `2F:FD32`, `2F:FD3C` |
| Low WRAM | $0340 | 32 | Destination row for every publication. | `2F:FD3E`, `2F:FD43` |
| Low WRAM | $00A1 | 1 | Palette pending, set before count and command. | `2F:FD4A`, `2F:FD4D`, `2F:FD60` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:FD61` | `49 85 00` | encoded | `00:8549` | `2F:FD60` | Issue command $1D with argument zero through the long writer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DDDB` | `035DDB` | `2F:FD37` | 7 | 1 | 1 | 7 | One byte offset per publication, four distinct rows in ascending then descending order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FD1D

Timer, row copy and terminal return.

```asm
; Source    M   X   Instruction       Interpretation
2F:FD1D   8   8   DEC $1F56         ; Decrement the full byte first.
2F:FD20   8   8   BNE $2F:FD64      ; Nonzero takes the return-zero path.
2F:FD22   8   8   LDA #$04
2F:FD24   8   8   STA $1F56         ; Next interval is four even on the last copy.
2F:FD27   8   8   PHD               ; Save D. The pointer is built relative to the same D.
2F:FD28   8   8   LDA #$E0
2F:FD2A   8   8   STA $10           ; Low byte of the long pointer.
2F:FD2C   8   8   LDA #$D3
2F:FD2E   8   8   STA $11           ; High byte selects $D3E0.
2F:FD30   8   8   LDA #$05
2F:FD32   8   8   STA $12           ; Bank $05, independent of DBR.
2F:FD34   8   8   LDX $1F55
2F:FD37   8   8   LDY $DDDB,X       ; Read 0, 32, 64, 96, 64, 32, 0 by byte index.
2F:FD3A   8   8   LDX #$00
2F:FD3C   8   8   LDA [$10],Y       ; Read a byte through the long pointer plus Y.
2F:FD3E   8   8   STA $0340,X       ; Store sequentially into the low WRAM palette shadow.
2F:FD41   8   8   INY
2F:FD42   8   8   INX
2F:FD43   8   8   CPX #$20          ; Stop after 32 byte writes.
2F:FD45   8   8   BNE $2F:FD3C
2F:FD47   8   8   PLD               ; Restore D before publication.
2F:FD48   8   8   LDA #$01
2F:FD4A   8   8   STA $00A1         ; Post a pending palette update.
2F:FD4D   8   8   INC $1F55         ; Increment after the row.
2F:FD50   8   8   LDA $1F55
2F:FD53   8   8   CMP #$07
2F:FD55   8   8   BNE $2F:FD5A      ; Index seven alone falls through.
2F:FD57   8   8   LDA #$01          ; Return one, C set from CMP, N=Z=0.
2F:FD59   8   8   RTL
```

### 2F:FD5A

First-copy request and common zero result.

```asm
; Source    M   X   Instruction       Interpretation
2F:FD5A   8   8   CMP #$01          ; A still contains the incremented step.
2F:FD5C   8   8   BNE $2F:FD64      ; Bypass for all later copies.
2F:FD5E   8   8   LDA #$1D
2F:FD60   8   8   JSL $008549       ; Issue command $1D with argument zero through the long writer.
2F:FD64   8   8   LDA #$00          ; Return zero on a wait or nonterminal copy.
2F:FD66   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-service-008549.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `tools/parity/test_x2_bank00_scenes.py`

## Open questions

- Relative to the first countdown visit as one, copies occur at 75, 79, 83, 87, 91, 95 and 99. The integrated scene observes 207 through 231 in steps of four. Each publication is compared in memory with its indexed source. There is exactly one ($1D,0) CPU request. The test clears $A1 before each visit and checks that visit 232 leaves it clear.
- PaletteAnimation.OnThink and ApplyFrame consume a configured definition and clock. Compare the logical first and last publication times before using those semantics here. This service posts a pending flag even on its terminal return. X2NormalNmiWorkPlanner can charge for a pending palette separately. The measured 32-byte CPU copy does not imply a 32-byte device transfer.
- An initial countdown of zero wraps to 255. The caller stops the state at seven, with no guard inside this helper against an additional index. Confirm whether other consumers can replace the pending row before NMI. Row contents and visible colors are deliberately left to the supplied image.
