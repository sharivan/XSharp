# X2 — Crystal Snail ground decision shared by recoil, opening and time release

Entry `$07:BE9B` at file offset `$03BE9B` in the unheadered image. The terminal recoil marker, ordinary opening continuation and slow-time release all jump to the same local helper. D is the body. The decision uses byte A and byte indexes. The routine reads +$2B bit two, chooses action zero when set and $0C otherwise, then clears the subphase. It returns with X equal to the new action and low A equal to the unmasked contact. DBR is unused by the decision and normally $06 for the preceding facing call.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Snail body at D | +$2B | 1 | Floor bit $04 selects idle. | `07:BE9D`, `07:BE9F` |
| Snail body at D | +$02 | 1 | Action zero or twelve. | `07:BEA5` |
| Snail body at D | +$03 | 1 | Reset regardless of the selected action. | `07:BEA7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B7D2` | `9B BE` | `07` | `07:BE9B` | `07:B7D1` | On the end marker choose the next action. |
| `07:BA23` | `B4 BD` | `07` | `07:BDB4` | `07:BA22` | Refresh facing from the player and body X words. |
| `07:BA26` | `9B BE` | `07` | `07:BE9B` | `07:BA25` | Then choose the next action. |
| `07:BB46` | `9B BE` | `07` | `07:BE9B` | `07:BB45` | Resolve ground after the effect request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B7CD

Recoil exit.

```asm
; Source    M   X   Instruction       Interpretation
07:B7CD   8   8   LDA $0F
07:B7CF   8   8   BPL $07:B7D4      ; Nonterminal frames continue separately.
07:B7D1   8   8   JMP $BE9B         ; On the end marker choose the next action.
```

### 07:BA22

Opening continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:BA22   8   8   JSR $BDB4         ; Refresh facing from the player and body X words.
07:BA25   8   8   JMP $BE9B         ; Then choose the next action.
```

### 07:BB45

Time release continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:BB45   8   8   JMP $BE9B         ; Resolve ground after the effect request.
```

### 07:BE9B

Store action and clear subphase.

```asm
; Source    M   X   Instruction       Interpretation
07:BE9B   8   8   LDX #$00          ; Default to idle.
07:BE9D   8   8   LDA $2B
07:BE9F   8   8   BIT #$04
07:BEA1   8   8   BNE $07:BEA5      ; Floor bit set retains X=0.
07:BEA3   8   8   LDX #$0C          ; No floor selects fall.
07:BEA5   8   8   STX $02
07:BEA7   8   8   STZ $03           ; Reset the subphase on both exits.
07:BEA9   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `tools/parity/test_x2_bank07_scene_bosses.py`

## Open questions

- CrystalSnailControl.LandOrFall maps Grounded to Idle and the other case to Fall. Preserve both the action change and phase reset. The ordinary opening caller updates facing even at horizontal equality before this selection.
- Exercise all three paths with zero, unrelated side flags, floor alone and floor plus high bits. Keep a nonzero starting subphase. Check the action word, X, A and the equality-facing result at $07:BA22. The release probe begins after the separate effect allocation and does not establish its success.
