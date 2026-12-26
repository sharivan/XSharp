# X1 — Launch Octopus defeat return, pose clock and rematch exit

X1 USA v1.0, $81:C9C4 at headerless file offset $00C9C4. Launch Octopus uses stage $01, event 66, actor $07. The same actor has a rematch route via stage $0B event 52. At the first weapon check, completion of the action precedes the $81:C549 hit scan. A normal pellet at (7616,674) with HP 1 selects $76/80, cursor $AF:D589 and clock 6. It sets bit zero of $0BD8 and $1F0C and queues $0E68 at $09E0 on the hit visit. A 128-pixel miss leaves $81 in +$27, with bit seven set even though no damage is taken. The animation call depends on $1F15 being zero. With the restriction active the cursor and clock remain unchanged for 60 visits. With $1F15 clear a synthetic waiting step $14 still runs the pose clock after the display cutoff.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Primary action offset. The fatal branch selects six. | `81:C429` |
| Low WRAM | $1F7A | 1 | Unsigned stage ID. Stage $09 or higher enables the extra release work. | `81:C9CA` |
| Low WRAM | $1F15 | 1 | Nonzero during the initial hold. It suppresses the pose tick but permits submission. | `81:C9E3` |
| Actor direct page | +$03 | 1 | Even displacement into the shared phase directory. Values from $14 hide the record. | `81:C9EC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:C434` | `C4 C9` | `81` | `81:C9C4` | `81:C42B` | Action $06 enters the shared defeat caller. |
| `81:C9C5` | `6D A6 84` | encoded | `84:A66D` | `81:C9C4` | Advance one shared defeat step and return a signed byte. |
| `81:C9D4` | `A2 87 80` | encoded | `80:87A2` | `81:C9D3` | Rematch command call. The tests observe its selector at the interface. |
| `81:C9DC` | `7F 88 80` | encoded | `80:887F` | `81:C9DB` | Short control request follows that call. |
| `81:C9E0` | `98 83 82` | encoded | `82:8398` | `81:C9DF` | Shared actor retirement. |
| `81:C9E9` | `EA 8E 84` | encoded | `84:8EEA` | `81:C9E8` | Pose advance if the filter is clear. |
| `81:C9F3` | `B4 80 82` | encoded | `82:80B4` | `81:C9F2` | Actor visibility and queue insertion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:C429

Confirm the body offset that reaches this return.

```asm
; Source    M   X   Instruction       Interpretation
81:C429   8   8   LDX $01           ; DBR $86, M8/X8 and D at the actor record. The primary action is already an even displacement.
81:C42B   8   8   JMP ($C42E,X)     ; Read the word at offset six in the program bank. The combat caller uses offset four.
```

### 81:C9C4

Shared defeat status and distinct room exits.

```asm
; Source    M   X   Instruction       Interpretation
81:C9C4   8   8   JSL $84A66D       ; The shared controller dispatches by direct-page byte +$03 and returns A8 with N reflecting completion.
81:C9C8   8   8   BPL $81:C9E3      ; A nonnegative result keeps this actor active. A negative result takes the release path.
81:C9CA   8   8   LDA $1F7A         ; Reread stage after the common return.
81:C9CD   8   8   CMP #$09
81:C9CF   8   8   BCC $81:C9DF      ; Unsigned stages below nine bypass rematch work.
81:C9D1   8   8   LDA #$1C
81:C9D3   8   8   JSL $8087A2       ; Request selector $1C at the CPU command interface.
81:C9D7   8   8   LDA #$F5
81:C9D9   8   8   LDY #$03
81:C9DB   8   8   JSL $80887F       ; Submit the second control request through the short command queue.
81:C9DF   8   8   JML $828398       ; Tail-call retirement with D still pointing to the same boss. No display entry follows.
```

### 81:C9E3

Waiting branch and cutoff.

```asm
; Source    M   X   Instruction       Interpretation
81:C9E3   8   8   LDA $1F15         ; Read the enemy update filter.
81:C9E6   8   8   BNE $81:C9EC      ; A nonzero filter skips only the pose advance.
81:C9E8   8   8   JSL $848EEA       ; Tick the pose even when the later display check will reject the actor.
81:C9EC   8   8   LDA $03           ; Read the shared phase after the common controller has already updated it.
81:C9EE   8   8   CMP #$14
81:C9F0   8   8   BCS $81:C9F6      ; Unsigned phase $14 or later suppresses this display attempt.
81:C9F2   8   8   JML $8280B4       ; Tail-call the visibility and queue service. It receives the current actor direct page.
```

### 81:C9F6

Waiting without presentation.

```asm
; Source    M   X   Instruction       Interpretation
81:C9F6   8   8   RTL               ; Return with the record retained. This branch does not queue or retire the actor.
```

## Sources

- `docs/parity/native-code/x1/x1-launch-octopus.md`
- `docs/parity/native-code/x1/x1-shared-81c54d.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-84a76d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `XSharp.Bosses.X1/Octopus.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp.Bosses.X1/X1FortressMusicReturn.cs`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `tools/parity/test_x1_boss_victory.py`

## Open questions

- LaunchOctopusControl exposes DefeatStep.Animate and Draw, while Octopus.OnThink only supplies the finished input after the shared sequence. Verify whether the active body pose advances after the actor filter clears.
- Run test_x1_boss_victory.py with the X1 USA image. Age zero is the hit on the first vulnerable check. The entered room uses the stage foreground and a fixed camera. A second launch starts from 24 HP and a third misses by 128 pixels. These are isolated actor dispatches.
- For a live player, visit 1 starts a 60-count hold. Visit 61 restores $0BAA and stops before the external read at $84:9FBF. The signed terminal return, rematch selector and player handoff use separate states with +$03=$16 and timer 1. Rematch tests set the stage byte in the defeated actor and capture $80:87A2 at its interface. They do not run a second room or a device transfer.
- The player dispatch at $81:8258 consumes a positive $1F23 on its next admitted call. For an airborne player the following visit selects substate 2, with first gravity one visit later. Compare the order to PlayerX1Victory.AwaitLanding. No timing in rendered frames or other-game equivalence is inferred.
