# X2 — Quarter-health pose offset and recovery edge

Entry `$08:BFAD` at file offset `$043FAD` in the unheadered image. The player update calls $08:BFAD before dispatch. D=$09D8, DBR=$06 and M8/X8. Two logical right shifts floor the unsigned maximum health divided by four. CMP tests that threshold against current health. At or below the threshold every visit stores $1E to +$73. Above it a nonzero old offset triggers a single recovery edge. Only action zero or action $18 with +$6A zero also clears phase +$03. All recovery paths clear the old offset, leaving it zero on subsequent healthy calls. The standing handler at $08:96CC adds this byte to its sequence choice. This is an offset, not a countdown.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$02 | 2 | Action and phase. Only the second byte can change here. | `08:BFBF`, `08:BFC3`, `08:BFCB` |
| Player at $09D8 | +$27 | 1 | Current whole health. | `08:BFB2` |
| Player at $09D8 | +$6A | 1 | Nonzero prevents phase reset for action $18. | `08:BFC7` |
| Player at $09D8 | +$73 | 1 | Animation offset zero or $1E in these paths. | `08:BFB8`, `08:BFBB`, `08:BFCD` |
| Low WRAM | $1FD1 | 1 | Whole maximum health. | `08:BFAD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:960F` | `AD BF` | `08` | `08:BFAD` | `08:960E` | Apply the low-health offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:960E

After movement admission checks and before requested-action handling.

```asm
; Source    M   X   Instruction       Interpretation
08:960E   8   8   JSR $BFAD         ; Apply the low-health offset.
```

### 08:BFAD

Set the offset on every low-health visit.

```asm
; Source    M   X   Instruction       Interpretation
08:BFAD   8   8   LDA $1FD1         ; Load the maximum health byte.
08:BFB0   8   8   LSR A
08:BFB1   8   8   LSR A             ; Second logical shift gives floor(maximum / 4).
08:BFB2   8   8   CMP $27
08:BFB4   8   8   BCC $08:BFBB      ; Carry clear means current health exceeds that threshold.
08:BFB6   8   8   LDA #$1E
08:BFB8   8   8   STA $73           ; Use sequence offset 30. Carry remains set and N=Z=0.
08:BFBA   8   8   RTS
```

### 08:BFBB

Healthy path.

```asm
; Source    M   X   Instruction       Interpretation
08:BFBB   8   8   LDA $73
08:BFBD   8   8   BEQ $08:BFCF      ; Zero old offset means no recovery edge.
08:BFBF   8   8   LDA $02
08:BFC1   8   8   BEQ $08:BFCB      ; Standing always reinitializes its phase on recovery.
08:BFC3   8   8   CMP #$18
08:BFC5   8   8   BNE $08:BFCD      ; Other actions except $18 preserve their phase.
08:BFC7   8   8   LDA $6A
08:BFC9   8   8   BNE $08:BFCD      ; The $18 reset requires +$6A zero.
08:BFCB   8   8   STZ $03           ; Clear the phase only on these two routes.
08:BFCD   8   8   STZ $73           ; Consume the old offset without changing flags.
08:BFCF   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-shared-00d4bb.md`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- For capacities 16, 17, 18, 19 and 32, probe one HP below, equal to and above the integer threshold. Distinguish the first recovered update from another healthy call. Check action zero, both $18 conditions and action two.
- Player.Tired uses an inclusive quarter under StrictMegaManXPhysicsProfile and a strict ratio comparison in its other branch. The latter can differ at exact equality. Player.GetAnimation selects a tired standing pose. Check which profile and phase reset are actually used by the X2 host, including the $18 case. The test covers the selector, not rendered poses.
