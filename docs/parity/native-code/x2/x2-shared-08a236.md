# X2 — Giga Crush paired outer and inner interval initialization

Entry `$08:A236` at file offset `$042236` in the unheadered image. The setup at $08:9F10 calls $08:A236 immediately after an MVN to bank zero. The carry path at $08:A054 calls $08:A256, file $042256, after restoring DBR. Both require M16 and X16 on entry. PEA followed by two PLBs supplies the WRAM bank and a fixed $06 return bank. D, Y, carry and overflow are unchanged. Each routine returns with A equal to its fill word, X=$FFFE and N=Z=0 from the second PLB. The caller narrows both register classes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7F | $B800 | 512 | Outer buffer A. 256 two-byte rows initialized to $FF00. | `08:A240` |
| Bank $7F | $C640 | 512 | Outer buffer B. 256 two-byte rows initialized to $FF00. | `08:A24D` |
| Bank $7F | $C840 | 512 | Inner buffer A. 256 two-byte rows initialized to $00FF. | `08:A260` |
| Bank $7F | $CA40 | 512 | Inner buffer B. 256 two-byte rows initialized to $00FF. | `08:A26D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9F11` | `36 A2` | `08` | `08:A236` | `08:9F10` | Initialize the two outer alternatives. |
| `08:A055` | `56 A2` | `08` | `08:A256` | `08:A054` | Initialize the two inner alternatives. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9F10

Phase $1A after two MVNs.

```asm
; Source    M   X   Instruction       Interpretation
08:9F10  16  16   JSR $A236         ; Initialize the two outer alternatives.
08:9F13  16  16   SEP #$30          ; Narrow after the call.
```

### 08:A054

Phase $08 after the new channel is staged.

```asm
; Source    M   X   Instruction       Interpretation
08:A054  16  16   JSR $A256         ; Initialize the two inner alternatives.
08:A057  16  16   SEP #$30          ; Narrow after the call.
```

### 08:A236

Outer bounds initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:A236  16  16   PEA $067F         ; Push $06 and $7F for the two PLBs.
08:A239  16  16   PLB
08:A23A  16  16   LDX #$01FE        ; Start at the last complete pair.
08:A23D  16  16   LDA #$FF00        ; Word $FF00 encodes the full 0 to 255 interval.
08:A240  16  16   STA $B800,X       ; Write low left byte then high right byte to A.
08:A243  16  16   DEX
08:A244  16  16   DEX
08:A245  16  16   BPL $08:A240      ; Continue until X crosses below zero.
08:A247  16  16   LDX #$01FE        ; Restart at offset $01FE.
08:A24A  16  16   LDA #$FF00
08:A24D  16  16   STA $C640,X       ; Use the same interval for B.
08:A250  16  16   DEX
08:A251  16  16   DEX
08:A252  16  16   BPL $08:A24D
08:A254  16  16   PLB               ; Output DBR is $06.
08:A255  16  16   RTS
```

### 08:A256

Inner bounds initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:A256  16  16   PEA $067F         ; Push $06 and $7F for the two PLBs.
08:A259  16  16   PLB
08:A25A  16  16   LDX #$01FE        ; Start at the last complete pair.
08:A25D  16  16   LDA #$00FF        ; Word $00FF encodes the empty 255 to 0 interval.
08:A260  16  16   STA $C840,X       ; Write low left byte then high right byte to A.
08:A263  16  16   DEX
08:A264  16  16   DEX
08:A265  16  16   BPL $08:A260      ; Continue until X crosses below zero.
08:A267  16  16   LDX #$01FE        ; Restart at offset $01FE.
08:A26A  16  16   LDA #$00FF
08:A26D  16  16   STA $CA40,X       ; Use the same interval for B.
08:A270  16  16   DEX
08:A271  16  16   DEX
08:A272  16  16   BPL $08:A26D
08:A274  16  16   PLB               ; Output DBR is $06.
08:A275  16  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/x2-giga-crush-source.json`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharp.Tests/X2GigaWindowTests.cs`
- `tools/parity/test_x2_bank08_services.py`

## Open questions

- X2GigaWindowControl.FillWindow yields the same 256 little-endian intervals. The host iterates forwards while the two native loops write the last row first. Both words in each pair, their write order, register widths and the exact 1,024 WRAM byte stores are probed.
- These loops stop at offset $01FE. The extra writes at offset $0200 arise in the later plotter. Measuring an interrupt or a rendering read during the initialization would be needed to attribute a visible effect to the reversed store order.
