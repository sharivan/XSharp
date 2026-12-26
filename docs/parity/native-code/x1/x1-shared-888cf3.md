# X1 — Sting Chameleon defeat return, pose clock and rematch exit

X1 USA v1.0, $88:8CF3 at headerless file offset $040CF3. Sting Chameleon uses stage $02, event 74, actor $0A. The same actor has a rematch route via stage $0B event 23. The hit scan at $88:8744 accepts the normal pellet at (8144,415) with HP 1. The initial $23/80, cursor $AF:B62D and clock 4 are queued through $09E0 on the hit. Both $0BD8 and $1F0C remain zero in this fixture. Unlike Octopus and Kuwanger, this caller advances even when $1F15 is set. Four visits after the hit the cursor is $B630. At eight it is $B633, with frame byte $85, marker $80 and clock 127. At 60 the clock is 75. A phase at least $14 blocks both animation and submission, unlike Mandrill.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Primary action offset. The fatal branch selects six. | `88:853E` |
| Low WRAM | $00C0 | 2 | Main and sub-screen shadow bytes restored on the rematch path. | `88:8D10`, `88:8D13` |
| PPU registers | $2130..$2131 | 2 | CGWSEL and CGADSUB, written in descending order on rematch completion. | `88:8D16`, `88:8D19` |
| Low WRAM | $1F7A | 1 | Unsigned stage ID. Stage $09 or higher enables the extra release work. | `88:8CF9` |
| Actor direct page | +$03 | 1 | Even displacement into the shared phase directory. Values from $14 hide the record. | `88:8D20` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:8549` | `F3 8C` | `88` | `88:8CF3` | `88:8540` | Action $06 enters the shared defeat caller. |
| `88:8CF4` | `6D A6 84` | encoded | `84:A66D` | `88:8CF3` | Advance one shared defeat step and return a signed byte. |
| `88:8D03` | `A2 87 80` | encoded | `80:87A2` | `88:8D02` | Rematch command call. The tests observe its selector at the interface. |
| `88:8D0B` | `7F 88 80` | encoded | `80:887F` | `88:8D0A` | Short control request follows that call. |
| `88:8D1D` | `98 83 82` | encoded | `82:8398` | `88:8D1C` | Shared actor retirement. |
| `88:8D27` | `EA 8E 84` | encoded | `84:8EEA` | `88:8D26` | Pose tick only when the phase has not reached $14. |
| `88:8D2B` | `B4 80 82` | encoded | `82:80B4` | `88:8D2A` | Actor visibility and queue insertion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:853E

Confirm the body offset that reaches this return.

```asm
; Source    M   X   Instruction       Interpretation
88:853E   8   8   LDX $01           ; DBR $86, M8/X8 and D at the actor record. The primary action is already an even displacement.
88:8540   8   8   JMP ($8543,X)     ; Read the word at offset six in the program bank. The combat caller uses offset four.
```

### 88:8CF3

Shared defeat status and distinct room exits.

```asm
; Source    M   X   Instruction       Interpretation
88:8CF3   8   8   JSL $84A66D       ; The shared controller dispatches by direct-page byte +$03 and returns A8 with N reflecting completion.
88:8CF7   8   8   BPL $88:8D20      ; A nonnegative result keeps this actor active. A negative result takes the release path.
88:8CF9   8   8   LDA $1F7A         ; Reread stage after the common return.
88:8CFC   8   8   CMP #$09
88:8CFE   8   8   BCC $88:8D1C      ; Unsigned stages below nine bypass rematch work.
88:8D00   8   8   LDA #$1C
88:8D02   8   8   JSL $8087A2       ; Request selector $1C at the CPU command interface.
88:8D06   8   8   LDA #$F5
88:8D08   8   8   LDY #$03
88:8D0A   8   8   JSL $80887F       ; Submit the second control request through the short command queue.
88:8D0E   8   8   LDA #$17
88:8D10   8   8   STA $00C0         ; Write $17 to the main-screen shadow.
88:8D13   8   8   STZ $00C1         ; Clear the paired sub-screen shadow.
88:8D16   8   8   STZ $2131         ; Zero CGADSUB before CGWSEL.
88:8D19   8   8   STZ $2130         ; Zero CGWSEL. The test checks write order only.
88:8D1C   8   8   JML $828398       ; Tail-call retirement with D still pointing to the same boss. No display entry follows.
```

### 88:8D20

Waiting branch and cutoff.

```asm
; Source    M   X   Instruction       Interpretation
88:8D20   8   8   LDA $03           ; Read the shared phase after the common controller has already updated it.
88:8D22   8   8   CMP #$14
88:8D24   8   8   BCS $88:8D2E      ; Unsigned phase $14 or later suppresses this display attempt.
88:8D26   8   8   JSL $848EEA       ; Advance on every eligible waiting visit, regardless of $1F15.
88:8D2A   8   8   JML $8280B4       ; Tail-call the visibility and queue service. It receives the current actor direct page.
```

### 88:8D2E

Waiting without presentation.

```asm
; Source    M   X   Instruction       Interpretation
88:8D2E   8   8   RTL               ; Return with the record retained. This branch does not queue or retire the actor.
```

## Sources

- `docs/parity/native-code/x1/x1-sting-chameleon.md`
- `docs/parity/native-code/x1/x1-shared-88877b.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-84a76d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `XSharp.Bosses.X1/Chameleon.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp.Bosses.X1/X1FortressMusicReturn.cs`
- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `tools/parity/test_x1_boss_victory.py`

## Open questions

- Chameleon.OnThink advances its local animation while exploding. Compare the first 60 visits, the later visibility cutoff and the stage $0B color-math cleanup. The managed comment uses a different address from this revision.
- Run test_x1_boss_victory.py with the X1 USA image. Age zero is the hit on the first vulnerable check. The entered room uses the stage foreground and a fixed camera. A second launch starts from 24 HP and a third misses by 128 pixels. These are isolated actor dispatches.
- For a live player, visit 1 starts a 60-count hold. Visit 61 restores $0BAA and stops before the external read at $84:9FBF. The signed terminal return, rematch selector and player handoff use separate states with +$03=$16 and timer 1. Rematch tests set the stage byte in the defeated actor and capture $80:87A2 at its interface. They do not run a second room or a device transfer.
- The player dispatch at $81:8258 consumes a positive $1F23 on its next admitted call. For an airborne player the following visit selects substate 2, with first gravity one visit later. Compare the order to PlayerX1Victory.AwaitLanding. No timing in rendered frames or other-game equivalence is inferred.
