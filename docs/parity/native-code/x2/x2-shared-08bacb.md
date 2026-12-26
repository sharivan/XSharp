# X2 — Ladder action selectors and the same-update descent handoff

Entry `$08:BACB` at file offset `$043ACB` in the unheadered image. Three short wrappers load byte action offsets and tail-call the shared selector at $08:C664. The other entries are $08:BAD2 at file $043AD2 and $08:BAD9 at file $043AD9. The existing player dispatch maps $26, $28 and $2A to $08:B282, $08:B2C1 and $08:B2F6 respectively. D=$09D8 and DBR=$06 on the reviewed paths. SEP forces byte widths and truncates high index halves, preserving hidden accumulator B. Each exit has A.low equal to the action, N=Z=0 from LDA and incoming C and V intact. The selector clears only +$03. The $28 descent caller immediately jumps to the new $2A handler after JSR and RTS.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$02 | 1 | Even offset in the player action table. | `08:C664` |
| Player at $09D8 | +$03 | 1 | New action phase reset to zero. | `08:C666` |
| Player at $09D8 | +$08 | 2 | Integer Y, incremented on the downward handoff. | `08:B2E2`, `08:B2E7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:972E` | `D2 BA` | `08` | `08:BAD2` | `08:972D` | Tail-call the top descent selector. |
| `08:B2EC` | `D9 BA` | `08` | `08:BAD9` | `08:B2EB` | Select ordinary ladder action $2A and clear its phase. |
| `08:B2EF` | `F6 B2` | `08` | `08:B2F6` | `08:B2EE` | Immediately enter the ladder handler. |
| `08:B376` | `CB BA` | `08` | `08:BACB` | `08:B375` | Tail-call the top climb selector. |
| `08:BAD0` | `64 C6` | `08` | `08:C664` | `08:BACF` | Transfer to the common selector. |
| `08:BAD7` | `64 C6` | `08` | `08:C664` | `08:BAD6` | Transfer to the common selector. |
| `08:BADE` | `64 C6` | `08` | `08:C664` | `08:BADD` | Transfer to the common selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:972D

Standing Down route after the $13 probe at Y plus 24.

```asm
; Source    M   X   Instruction       Interpretation
08:972D   8   8   JMP $BAD2         ; Tail-call the top descent selector.
```

### 08:B2E0

The sign branch at $08:B2DE falls through on descent completion.

```asm
; Source    M   X   Instruction       Interpretation
08:B2E0   8   8   REP #$21          ; Use binary word addition with clear carry.
08:B2E2  16   8   LDA $08
08:B2E4  16   8   ADC #$0018        ; Move down 24 whole pixels.
08:B2E7  16   8   STA $08           ; Preserve the fractional byte at +$07.
08:B2E9  16   8   SEP #$20
08:B2EB   8   8   JSR $BAD9         ; Select ordinary ladder action $2A and clear its phase.
08:B2EE   8   8   JMP $B2F6         ; Immediately enter the ladder handler.
```

### 08:B375

Up with the ladder top code at the current sample.

```asm
; Source    M   X   Instruction       Interpretation
08:B375   8   8   JMP $BACB         ; Tail-call the top climb selector.
```

### 08:BACB

Top climb request.

```asm
; Source    M   X   Instruction       Interpretation
08:BACB   8   8   SEP #$30          ; Force M8/X8.
08:BACD   8   8   LDA #$26          ; Action offset $26.
08:BACF   8   8   JMP $C664         ; Transfer to the common selector.
```

### 08:BAD2

Top descent request.

```asm
; Source    M   X   Instruction       Interpretation
08:BAD2   8   8   SEP #$30          ; Force M8/X8.
08:BAD4   8   8   LDA #$28          ; Action offset $28.
08:BAD6   8   8   JMP $C664         ; Transfer to the common selector.
```

### 08:BAD9

Ordinary ladder request.

```asm
; Source    M   X   Instruction       Interpretation
08:BAD9   8   8   SEP #$30          ; Force M8/X8.
08:BADB   8   8   LDA #$2A          ; Action offset $2A.
08:BADD   8   8   JMP $C664         ; Transfer to the common selector.
```

### 08:C664

Common selector from the player review.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Install the low accumulator as the new action.
08:C666   8   8   STZ $03           ; Clear phase with no flag change.
08:C668   8   8   RTS               ; Return directly to the original caller.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-08b957.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- Probe the actual $13 terrain tests with Up held at $08:B362 or Down held at $08:971A, a nonmatching tile and no input. On descent completion Y=$FFF8 wraps to $0010. By $08:B304 action $2A already has phase one. Separate wide-register probes verify truncation and flags without needing a specific incoming width.
- Player.SetState distinguishes top climb, top descent and ordinary ladder movement. UseOriginalLadderTiming has separate setup paths. Check the exact return update and fractional Y around the $28 to $2A handoff before equating host animation completion with this selector. The wrapper itself never requests an animation.
