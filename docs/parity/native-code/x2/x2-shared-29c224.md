# X2 — Zero reunion, two windows and entry to the shared exit

Entry `$29:C224` at file offset `$14C224` in the unheadered image. The complete-parts actor starts action ten with X=3520 and velocity +896 subpixels. D points at the $68 record, DBR=$06 and registers are bytes. $29:C224 moves before testing the signed result of X minus 3696. Reaching the threshold starts action twelve, clears the step and active latch, selects pose zero and requests selector $32. Negative $1F3F runs the normal dialogue animation helper. The already reviewed three projectile checks then schedule action fourteen. A 60-visit delay precedes selector $33. Its closure takes action eighteen to the shared exit code at $29:C2E4.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Complete-parts action, advancing into the common tail at eighteen. | `29:C235`, `29:C2C7` |
| Actor at D | +$03 | 1 | Reset on reaching the first destination. | `29:C237` |
| Actor at D | +$05 | 2 | Post-movement X coordinate. | `29:C22A` |
| Actor at D | +$11 | 1 | Direction during and after the second approach window. | `29:C2C9`, `29:C2CD` |
| Low WRAM | $1F3F | 1 | Sign bit defers the next movement. | `29:C2C0` |
| Long WRAM | $7F:CD90 | 1 | Active during travel. | `29:C23B`, `29:C2DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:C225` | `AF D9 00` | encoded | `00:D9AF` | `29:C224` | Integrate the actor position. |
| `29:C240` | `90 C6 08` | encoded | `08:C690` | `29:C23F` | Select pose zero before the existing selector $32 call. |
| `29:C2D2` | `90 C6 08` | encoded | `08:C690` | `29:C2D1` | Install it. |
| `29:C2D6` | `31 C6` | `29` | `29:C631` | `29:C2D5` | Request the paired attachments. |
| `29:C2E1` | `D6 C6` | `29` | `29:C6D6` | `29:C2E0` | Run the normal dialogue animation path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:C224

Move before the first integer threshold and prepare the window

```asm
; Source    M   X   Instruction       Interpretation
29:C224   8   8   JSL $00D9AF       ; Integrate the actor position.
29:C228   8   8   REP #$20          ; Widen A for X.
29:C22A  16   8   LDA $05           ; Load moved X.
29:C22C  16   8   CMP #$0E70        ; Compare with 3696.
29:C22F  16   8   SEP #$20          ; Narrow A, retaining the sign result.
29:C231   8   8   BMI $29:C248      ; A negative comparison exits this visit.
29:C233   8   8   LDA #$0C          ; Select action twelve.
29:C235   8   8   STA $02           ; Commit the action.
29:C237   8   8   STZ $03           ; Clear its step.
29:C239   8   8   LDA #$00          ; Load zero.
29:C23B   8   8   STA $7FCD90       ; Disable the active effect.
29:C23F   8   8   JSL $08C690       ; Select pose zero before the existing selector $32 call.
```

### 29:C248

Return after the approach or the window request

```asm
; Source    M   X   Instruction       Interpretation
29:C248   8   8   RTS               ; Return to the common actor submission.
```

### 29:C2C0

Resume the exit approach when the second window clears

```asm
; Source    M   X   Instruction       Interpretation
29:C2C0   8   8   LDA $1F3F         ; Read the window lock.
29:C2C3   8   8   BMI $29:C2E0      ; Negative stays in the dialogue helper.
29:C2C5   8   8   LDA #$12          ; Load action eighteen.
29:C2C7   8   8   STA $02           ; Publish the first shared exit step.
29:C2C9   8   8   LDA $11           ; Read attributes.
29:C2CB   8   8   EOR #$40          ; Toggle facing.
29:C2CD   8   8   STA $11           ; Store the new direction.
29:C2CF   8   8   LDA #$06          ; Select pose six.
29:C2D1   8   8   JSL $08C690       ; Install it.
29:C2D5   8   8   JSR $C631         ; Request the paired attachments.
29:C2D8   8   8   LDA #$01          ; Prepare one.
29:C2DA   8   8   STA $7FCD90       ; Set the active flag.
29:C2DE   8   8   BRA $29:C2E3      ; Return without another dialogue tick.
```

### 29:C2E0

Locked-window update and return

```asm
; Source    M   X   Instruction       Interpretation
29:C2E0   8   8   JSR $C6D6         ; Run the normal dialogue animation path.
29:C2E3   8   8   RTS               ; Return to the actor dispatcher.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-shared-29c740.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `tools/parity/native_map_programs.py`
- `tools/parity/test_x2_bank29_reunion.py`

## Open questions

- The complete-parts test starts the first approach on visit 845. Visit 895 crosses the comparison at X=3698. Status from the separate Start-held worker for selector $32 begins on 986 with 285 entries. The actor sees a clear window on 1321. Steps four and six start on 1334 and 1361. The third request on 1381 enters action fourteen. Selector $33 is requested on 1441. That worker registers on 1532 with 179 entries.
- The later window closes in time for action eighteen on 1761. The next visit begins the shared travel with the retained positive velocity. The engine's current $68 gap includes the two distinct window waits and marker clock. The fixture executes the player, effects and actual worker program with separately replayed status. No event data, rendered text, input recording or hardware scan timing is inferred.
