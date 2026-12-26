# X2 — Violen weapon attachment refresh from the linked body

Entry `$29:AE4B` at file offset `$14AE4B` in the unheadered image. The attachment of type $5A role two dispatches on +$02 at $29:A8D5. Actions two and ten both reach this helper on substep zero. D addresses the attachment. DBR=$06 maps the body pointer into low WRAM. A and indexes enter in byte mode. REP #$10 widens only indexes so LDX reads the full linked address. The parent byte at +$11 supplies all bits except one through three, which are replaced with $0A. SEP truncates both indexes. The helper stores 30 at +$33 and returns short with A.low=30 and N=Z=0. C and V survive.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Attachment D | +$02 | 2 | Action then substep, both byte offsets. | `29:A8D5`, `29:A915`, `29:A9CF` |
| Attachment D | +$0C | 2 | Body address in a low-WRAM mirror. | `29:AE4D` |
| Linked body X | +$11 | 1 | Parent attribute sampled before movement. | `29:AE4F` |
| Attachment D | +$11 | 1 | Recomposed attribute. | `29:AE56` |
| Attachment D | +$33 | 1 | Timer initialized to 30. | `29:AE5C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A8E0` | `15 A9` | `29` | `29:A915` | `29:A8D7` | Reviewed attachment dispatch word. |
| `29:A91A` | `20 A9` | `29` | `29:A920` | `29:A917` | Reviewed attachment dispatch word. |
| `29:A8E8` | `CF A9` | `29` | `29:A9CF` | `29:A8D7` | Reviewed attachment dispatch word. |
| `29:A9D4` | `DA A9` | `29` | `29:A9DA` | `29:A9D1` | Reviewed attachment dispatch word. |
| `29:A921` | `4B AE` | `29` | `29:AE4B` | `29:A920` | Refresh before the direction-dependent speed setup. |
| `29:A9DB` | `4B AE` | `29` | `29:AE4B` | `29:A9DA` | Refresh before clearing +$39. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A8D5

Attachment action dispatcher from the existing link review.

```asm
; Source    M   X   Instruction       Interpretation
29:A8D5   8   8   LDX $02           ; Read +$02 as an offset.
29:A8D7   8   8   JSR ($A8DE,X)     ; Select a word in bank $29.
```

### 29:A915

Action two.

```asm
; Source    M   X   Instruction       Interpretation
29:A915   8   8   LDX $03           ; Read the substep.
29:A917   8   8   JMP ($A91A,X)     ; Use a second unscaled byte offset.
```

### 29:A920

Action two, initial substep.

```asm
; Source    M   X   Instruction       Interpretation
29:A920   8   8   JSR $AE4B         ; Refresh before the direction-dependent speed setup.
```

### 29:A9CF

Action ten.

```asm
; Source    M   X   Instruction       Interpretation
29:A9CF   8   8   LDX $03           ; Read the substep.
29:A9D1   8   8   JMP ($A9D4,X)     ; Use the action-ten table.
```

### 29:A9DA

Action ten, initial substep.

```asm
; Source    M   X   Instruction       Interpretation
29:A9DA   8   8   JSR $AE4B         ; Refresh before clearing +$39.
```

### 29:AE4B

Read through the link with 16-bit X and byte A.

```asm
; Source    M   X   Instruction       Interpretation
29:AE4B   8   8   REP #$10          ; Widen both indexes.
29:AE4D   8  16   LDX $0C           ; Load the full pointer from the attachment.
29:AE4F   8  16   LDA $0011,X       ; Read the body attribute via DBR.
29:AE52   8  16   AND #$F1          ; Keep bits zero and four through seven.
29:AE54   8  16   ORA #$0A          ; Set bits one and three.
29:AE56   8  16   STA $11           ; Store on the attachment.
29:AE58   8  16   SEP #$10          ; Truncate both indexes.
29:AE5A   8   8   LDA #$1E
29:AE5C   8   8   STA $33           ; Reload the attachment timer.
29:AE5E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/bosses/X2.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- Regression starts at the attachment dispatcher with D=$0D58 and pointer $0D18. Each action visits the same helper. Input values zero, $F1, $FF and $06 produce $0A, $FB, $FB and $0A. X narrows to $18. Stop immediately after each JSR to isolate the refresh from the movement logic.
- X2ActorDispatcher.AllocateLinkedEnemy can allocate and retain a separate slot for a linked enemy. This path additionally requires a current parent attribute read on each refresh. The Violen inventory marks the fight missing. Verify stale pointer behavior after owner retirement before adding any implicit relinking. The native helper performs no status or ID validation.
