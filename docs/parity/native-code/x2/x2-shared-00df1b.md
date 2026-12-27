# X2 — First background dispatch defers half tracking

Entry `$00:DF1B` at file offset `$005F1B` in the unheadered image. The first word at $00:DF09 selects this near routine while the background mode byte is zero. The caller $00:DEDC saves P and D, enters A16/X8 with D=$1E98 and DBR=$06, and unless +$12 inhibits it, copies the old X and Y words to +$22 and +$24. A zero mode writes byte two but does not reach $00:DF24 until the next dispatch. Neither coordinate changes in this handler. RTS leaves A.low=2 with the old high byte, M16/X8, N=Z=0 and unchanged carry and overflow. The caller still considers +$00 for the optional $00:B3B7 work, publishes the scroll words to $B9 and $BB and restores D and P.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Byte displacement in the background table. Zero advances to two without a second lookup. | `00:DEF0`, `00:DF1F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DF09` | `1B DF` | `00` | `00:DF1B` | `00:DEF2` | Offset zero. Prepare half tracking for the next dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DEF0

Shared dispatch with D=$1E98 after the optional position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
00:DEF0  16   8   LDX $01           ; Read the byte offset from +$01 with byte indexes.
00:DEF2  16   8   JSR ($DF09,X)     ; Call the selected routine in PBR=$00. Offset zero reads the word at $00:DF09.
```

### 00:DF1B

Mode zero. The last RTS is shared with the direct return mode.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1B  16   8   SEP #$20          ; Set M and keep X8.
00:DF1D   8   8   LDA #$02          ; Load the next even displacement. Preserve the hidden accumulator byte.
00:DF1F   8   8   STA $01           ; Change only the mode at $1E99. Leave the neighboring control byte intact.
00:DF21   8   8   REP #$20          ; Restore word A without changing N or Z.
00:DF23  16   8   RTS               ; Return to $00:DEF5 for the optional background call and normal publication.
```

## Sources

- `docs/parity/native-code/x2/x2-event-0c.md`
- `docs/parity/native-code/x2/x2-shared-00b3a9.md`
- `docs/parity/native-code/x2/x2-shared-00e05f.md`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `tools/parity/test_x2_bank00_checkpoint.py`
- `tools/parity/test_x2_demo_route.py`

## Open questions

- With +$00=0, initial position (0,0), offsets zero and camera (64,16), mode zero publishes (0,0) then (16,8). Starting directly at mode two publishes (16,8) then (32,8). The caller test separately checks both copy gates and a nonzero byte at +$02. The phase-four terminal control reaches zero mode with empty actor pools. This control does not identify the starting mode of every demo or checkpoint.
- BackgroundFollow.Reset chooses Half when no checkpoint mode overrides the default. OnThink calls Advance directly for ordinary tracking. The CPU control distinguishes two possible first publications. Compare the first enabled managed dispatch and its initial camera and offsets before assigning a one-update discrepancy to a stage. The routine does not establish visible scrolling on its own.
