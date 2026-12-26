# X2 — Capsule hologram, mouth transition and idle text-slot latch

Entry `$29:B4BE` at file offset `$14B4BE` in the unheadered image. D is the $5C world actor, DBR=$06 and byte registers. The speaking route at $29:B4AA first checks the window lock $1F3F. A clear sign selects action four and returns before touching the mouth latch. With the lock set, nonzero task state $0060 permits animation. The comparison uses $1F51 and the previous +$36. A change from zero selects pose one. A change from nonzero selects pose two. Both changes immediately advance the selected animation. An idle task skips pose selection and animation but still latches $1F51.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$36 | 1 | Last observed mouth byte, retained after the lock clears. | `29:B4BE`, `29:B4C2`, `29:B4DB` |
| Low WRAM | $1F51 | 1 | Current text signal, also copied during the idle closing period. | `29:B4D8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:B4C9` | `90 C6 08` | encoded | `08:C690` | `29:B4C8` | Install that pose. |
| `29:B4D1` | `90 C6 08` | encoded | `08:C690` | `29:B4D0` | Install the new animation. |
| `29:B4D5` | `73 C6 08` | encoded | `08:C673` | `29:B4D4` | Advance the held or newly selected pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:B4BE

Compare the current signal and choose the closed pose from the old zero

```asm
; Source    M   X   Instruction       Interpretation
29:B4BE   8   8   CMP $36           ; Compare the current mouth byte against its latch.
29:B4C0   8   8   BEQ $29:B4D4      ; Equal keeps the same pose but still advances.
29:B4C2   8   8   LDA $36           ; Load the old byte to choose a new pose.
29:B4C4   8   8   BNE $29:B4CE      ; A nonzero old value selects pose two.
29:B4C6   8   8   LDA #$01          ; Zero selects pose one.
29:B4C8   8   8   JSL $08C690       ; Install that pose.
29:B4CC   8   8   BRA $29:B4D4      ; Join the common advancement.
```

### 29:B4CE

Advance and latch, including the separate idle entry

```asm
; Source    M   X   Instruction       Interpretation
29:B4CE   8   8   LDA #$02          ; Select pose two for an old nonzero value.
29:B4D0   8   8   JSL $08C690       ; Install the new animation.
29:B4D4   8   8   JSL $08C673       ; Advance the held or newly selected pose.
29:B4D8   8   8   LDA $1F51         ; Reload the current mouth signal, also reached directly when slot three is idle.
29:B4DB   8   8   STA $36           ; Save the byte for the next comparison.
29:B4DD   8   8   RTS               ; Return to the world blink check.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-4d.md`
- `docs/parity/native-code/x2/x2-shared-29b571.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `tools/parity/extract_x2_capsule_hologram.py`
- `tools/parity/native_dialogue_programs.py`
- `XSharp/Engine/Players/X2ArmorCapsuleHologramControl.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`
- `XSharp/Engine/Entities/HUD/X2CapsuleDialogueHUD.cs`
- `XSharp.Tests/X2CapsuleHologramTests.cs`
- `tools/parity/test_x2_bank29_hologram.py`

## Open questions

- The regression includes a real stage 01 text worker replay without copying message data. With Start held, the first visible status occurs after visit 131. The world requests its portrait on 132 and the later slot first submits on 133. On 138 the old zero selects pose one. Visits 167 through 169 switch in succession to two, one and two. Each fresh selection has seven visits remaining after this same-pass advancement. The portrait uses its separate selectors three and four.
- The task retires after 215, with $1F50=0 and $1F51=1. World visits 216 through 265 latch the byte without advancing speech. The small actor clears the lock on 265. At 266 action four takes effect before the latch. A second test changes the mouth while $0060 is zero, then changes it after clearing the lock. Only the first value is consumed.
- A delayed Start from world visit 221 produces nine status changes. The world reacts on visits 226, 255, 256, 257, 263, 292, 293, 294 and 303. The worker clears at 303. The camera and player restore call is on 391. This uses an independent text task with replayed suspension signals after the two actor scans. X2ArmorCapsuleHologramControl.Speak agrees on the previous-value test. Preserve the extra latch path when the worker is idle during window closure.
