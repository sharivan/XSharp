# X2 — Stage-dependent setup lists and the unconditional final yield

Entry `$00:9D98` at file offset `$001D98` in the unheadered image. The checkpoint reader at $9D67 loads the first four selectors into $1F18..1B and clears $1F1C before this continuation. D=0, DBR=$06, M8/X8, binary arithmetic. Every path resets display and loader controls and the $7F:8000..83FF range, submits list $20 and yields. Stage two then requests $68 and $6E. The existing stage-three path also covers stage ten and stage twelve with selector four. The continuation at $00:9DF6 (file $001DF6) selects another pair only for stage four. The later stage-eight and stage-twelve selector-nine pair uses the unconditional $9E63 yield as its second wait. Every path reaches that wait even when it skips both lists.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F22 | 2 | Display controls zero and four, written in reverse order. | `00:9D9A`, `00:9D9D` |
| Low WRAM | $1F1F | 2 | Two separate bytes cleared before the common list. | `00:9DA0`, `00:9DA3` |
| Low WRAM | $1FAD | 1 | Global stage, checked independently around the list calls. | `00:9DB1`, `00:9DB4`, `00:9DF6`, `00:9DF9` |
| D | $C1 | 1 | TM shadow changed to $13 for stage two. | `00:9DBA` |
| Low WRAM | $00CF | 1 | Mode shadow changed to one for stage four. | `00:9DFF` |
| WRAM | $7F:8000 | 1024 | Long clear range reset through the helper at $ADD3. | `00:9DA6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9DA7` | `D3 AD` | `00` | `00:ADD3` | `00:9DA6` | Clear the long bank-$7F range without touching $7F:8400. |
| `00:9DAC` | `B6 AF` | `00` | `00:AFB6` | `00:9DAB` | Submit common list $20. |
| `00:9DAF` | `5F 81` | `00` | `00:815F` | `00:9DAE` | Wait one count after the common list. |
| `00:9DBF` | `B6 AF` | `00` | `00:AFB6` | `00:9DBE` | Submit list $68. |
| `00:9DC2` | `5F 81` | `00` | `00:815F` | `00:9DC1` | Wait before the second list. |
| `00:9DC7` | `B6 AF` | `00` | `00:AFB6` | `00:9DC6` | Submit list $6E. |
| `00:9DCA` | `5F 81` | `00` | `00:815F` | `00:9DC9` | Yield before the existing $9DCC tests. |
| `00:9E05` | `B6 AF` | `00` | `00:AFB6` | `00:9E04` | Submit list $3A. |
| `00:9E08` | `5F 81` | `00` | `00:815F` | `00:9E07` | Wait between requests. |
| `00:9E0D` | `B6 AF` | `00` | `00:AFB6` | `00:9E0C` | Submit list $3C. |
| `00:9E10` | `5F 81` | `00` | `00:815F` | `00:9E0F` | Wait before stage-five handling at $9E12. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9D98

Common controls and additional stage-two requests.

```asm
; Source    M   X   Instruction       Interpretation
00:9D98   8   8   LDA #$04
00:9D9A   8   8   STA $1F23         ; Select four in the second display control.
00:9D9D   8   8   STZ $1F22         ; Clear the first display control.
00:9DA0   8   8   STZ $1F1F         ; Clear the adjoining loader bytes.
00:9DA3   8   8   STZ $1F20
00:9DA6   8   8   JSR $ADD3         ; Clear the long bank-$7F range without touching $7F:8400.
00:9DA9   8   8   LDY #$20
00:9DAB   8   8   JSR $AFB6         ; Submit common list $20.
00:9DAE   8   8   JSR $815F         ; Wait one count after the common list.
00:9DB1   8   8   LDA $1FAD
00:9DB4   8   8   CMP #$02          ; Only stage two enters this pair.
00:9DB6   8   8   BNE $00:9DCC
00:9DB8   8   8   LDA #$13
00:9DBA   8   8   STA $C1           ; Set the main-screen shadow to $13.
00:9DBC   8   8   LDY #$68
00:9DBE   8   8   JSR $AFB6         ; Submit list $68.
00:9DC1   8   8   JSR $815F         ; Wait before the second list.
00:9DC4   8   8   LDY #$6E
00:9DC6   8   8   JSR $AFB6         ; Submit list $6E.
00:9DC9   8   8   JSR $815F         ; Yield before the existing $9DCC tests.
```

### 00:9DF6

Join after the stage-three, ten and twelve checks.

```asm
; Source    M   X   Instruction       Interpretation
00:9DF6   8   8   LDA $1FAD         ; Re-read stage after any preceding requests.
00:9DF9   8   8   CMP #$04
00:9DFB   8   8   BNE $00:9E12      ; Only stage four selects this pair.
00:9DFD   8   8   LDA #$01
00:9DFF   8   8   STA $00CF         ; Change the mode shadow to one.
00:9E02   8   8   LDY #$3A
00:9E04   8   8   JSR $AFB6         ; Submit list $3A.
00:9E07   8   8   JSR $815F         ; Wait between requests.
00:9E0A   8   8   LDY #$3C
00:9E0C   8   8   JSR $AFB6         ; Submit list $3C.
00:9E0F   8   8   JSR $815F         ; Wait before stage-five handling at $9E12.
```

## Sources

- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-shared-0087af.md`
- `docs/parity/native-code/x2/x2-shared-00a151.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `tools/parity/native_notes/x2-shared-0092f2.json`
- `tools/parity/test_x2_bank00_checkpoint.py`

## Open questions

- Regression runs the real checkpoint reader for all thirteen stage indices, points four, five and nine on stage twelve, and two extra stage-seven cases. It checks list and wait order, the disabled stage-seven path, stage-five helper selection, the bank-$7F guard and the $C1 and $CF outcomes. The test intercepts list execution, waits and the stage-five helper, preserving the explicit stage tests.
- In the selected stage-twelve cases, checkpoint four yields first selector four and requests $6A,$22. Point five takes neither additional pair. Point nine yields selector nine and requests $30,$32. The tests obtain the branch selector from each physical row. The hardware code checks $1F18, so an alternate first selector changes the outcome.
- MMXCore.ObjLoad, TileLoad and PalLoad can select different resources at the same stage. Reconcile those overrides and the exported checkpoint set before deciding that a stage-only resource preload reproduces this order. No upload payload or display timing is reconstructed.
