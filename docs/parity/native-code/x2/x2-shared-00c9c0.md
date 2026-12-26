# X2 — Lives words and the carry inherited from the icon writer

Entry `$00:C9C0` at file offset `$0049C0` in the unheadered image. This service emits two words at VRAM $58B5 and $58D5 with high byte $28. Its first byte addition uses incoming C. The second addition explicitly clears C. The direct call at $00:C44C follows the ordinary icon scan with DBR=$06, D=0, byte registers and binary arithmetic. At least the fixed icon always runs. Its final word ADC at $00:C95F and every possible later acquired icon leave carry clear on this revision. The remaining index steps, BIT and branches preserve that value. Thus the normal first low byte is lives plus $56 modulo 256, followed by that result plus sixteen modulo 256.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FB3 | 1 | Unmasked lives count. | `00:C9CF` |
| VRAM word | $58B5 | 2 | Upper word with attribute $28 and low byte lives + $56 + C. | `00:C9CA`, `00:C9D4`, `00:C9DA` |
| VRAM word | $58D5 | 2 | Lower word with the same attribute and a wrapped low-byte increment of sixteen. | `00:C9E2`, `00:C9EB`, `00:C9F0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C44D` | `C0 C9` | `00` | `00:C9C0` | `00:C44C` | Enter the lives writer with C clear from the last ordinary icon. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C44C

Opening call after $C8C8.

```asm
; Source    M   X   Instruction       Interpretation
00:C44C   8   8   JSR $C9C0         ; Enter the lives writer with C clear from the last ordinary icon.
```

### 00:C95C

Carry source in the preceding icon helper.

```asm
; Source    M   X   Instruction       Interpretation
00:C95C  16   8   LDA $00           ; Reload the upper right word.
00:C95E  16   8   CLC               ; Clear carry explicitly.
00:C95F  16   8   ADC #$000F        ; No selected upper right word exceeds $FFF0, so adding fifteen leaves C clear.
00:C962  16   8   STA $2118
00:C965  16   8   INC A             ; INC affects only N and Z.
00:C966  16   8   STA $2118
00:C969  16   8   SEP #$20          ; SEP narrows A without affecting C.
00:C96B   8   8   RTS
```

### 00:C9C0

Absolute byte count with two word-address updates.

```asm
; Source    M   X   Instruction       Interpretation
00:C9C0   8   8   LDA #$80
00:C9C2   8   8   STA $2115         ; Select VRAM word advance after writing $2119.
00:C9C5   8   8   REP #$20
00:C9C7  16   8   LDA #$58B5
00:C9CA  16   8   STA $2116         ; Install the first address as a 16-bit write.
00:C9CD  16   8   SEP #$20
00:C9CF   8   8   LDA $1FB3         ; Read the raw lives byte without a mask.
00:C9D2   8   8   ADC #$56          ; The incoming carry is still live. Add $56 in byte arithmetic.
00:C9D4   8   8   STA $2118
00:C9D7   8   8   PHA               ; Save the first low byte before changing A width.
00:C9D8   8   8   LDA #$28
00:C9DA   8   8   STA $2119         ; Set the upper attribute byte to $28.
00:C9DD   8   8   REP #$20
00:C9DF  16   8   LDA #$58D5
00:C9E2  16   8   STA $2116         ; Position the second word 32 addresses below the first.
00:C9E5  16   8   SEP #$20
00:C9E7   8   8   PLA               ; Pull the original single byte in M8.
00:C9E8   8   8   CLC               ; Discard any carry from the first sum.
00:C9E9   8   8   ADC #$10          ; Compute the lower value modulo 256. C and V reflect this sum on return.
00:C9EB   8   8   STA $2118
00:C9EE   8   8   LDA #$28
00:C9F0   8   8   STA $2119         ; Reuse the fixed high byte even on overflow.
00:C9F3   8   8   RTS               ; Return A=$28, N and Z clear. X, Y, D, DBR and byte widths survive.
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

- X2PauseMenuRaster.Draw accepts lives zero through nine under Begin validation. Its Lives branch computes $2856 + lives and $2866 + lives, matching both words over that domain with the observed caller carry. A direct call with C set shifts both low bytes by one. Outside this domain the CPU retains high byte $28 even when a low byte wraps.
- Check both initial carry values with every valid lives count and with synthetic wrap boundaries. Trip the actual four page writers with empty and full acquisitions. The $C8C8 input flags alone do not determine its output carry. Inspect the last executed ordinary icon addition.
- The following Exit block is independent of lives, and the pause video state has additional NMI timing. The CPU test validates port writes without asserting which field displays them.
