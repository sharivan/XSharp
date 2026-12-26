# X2 — Magna Centipede final body orientation merge

Entry `$04:B2E4` at file offset `$0232E4` in the unheadered image. The active body at $04:AD56 applies the drain, reloads +$11 and calls the byte helper with D on event $34. The helper masks A to six bits, ORs the entire +$33 byte and returns the new +$11 in low A. N and Z follow the OR. Carry and overflow survive this helper. No indexes or data bank are consumed by the direct-page operations. At the call site M and X are set and DBR=$06.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event $34 at D | +$11 | 1 | Attribute read by the caller and replaced by the helper. | `04:AD59`, `04:B2E8` |
| Event $34 at D | +$33 | 1 | Body orientation bits combined with the low six input bits. | `04:B2E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AD5C` | `E4 B2` | `04` | `04:B2E4` | `04:AD5B` | Reapply the body orientation before testing draw suppression. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AD59

Existing post-drain call.

```asm
; Source    M   X   Instruction       Interpretation
04:AD59   8   8   LDA $11           ; Load the body attribute after the drain handler.
04:AD5B   8   8   JSR $B2E4         ; Reapply the body orientation before testing draw suppression.
```

### 04:B2E4

Merge through low A.

```asm
; Source    M   X   Instruction       Interpretation
04:B2E4   8   8   AND #$3F          ; Remove the old horizontal and vertical flags.
04:B2E6   8   8   ORA $33           ; Use all eight bits from direct page.
04:B2E8   8   8   STA $11           ; Save the byte without changing N or Z.
04:B2EA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `XSharp.Bosses.X2/MagnaCentipede.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- MagnaCentipede maps FacingRight to Direction and Inverted to UpsideDown independently of the selected palette. That covers the two upper bits when +$33 is restricted to them. The helper itself would also set any lower bits supplied in +$33.
- Cross initial attributes $00, $40, $80 and $FF with all four orientation pairs and a deliberately invalid low mask. Check the complete output and flags before the +$36 draw gate. An invalid mask tests the operation only. Its reachability in the encounter remains unconfirmed.
