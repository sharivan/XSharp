# X1 — Boomer Kuwanger defeat return, pose clock and rematch exit

X1 USA v1.0, $87:907E at headerless file offset $03907E. Boomer Kuwanger uses stage $07, event 81, actor $05. The same actor has a rematch route via stage $09 event 93. The first hit scan at $87:8C4E accepts a normal pellet at (2000,172) with HP 1. A fatal hit publishes $75/9B through $09A0, cursor $AF:D3D2, clock 3 and marker $0F on the hit visit. The same launch against HP 24 leaves 23 HP, dispatching recoil instead of defeat. The $1F15 filter prevents a local pose tick for the first 60 visits. With the filter clear the caller ticks even at offsets $14 and $16, then skips the display list. Launch Octopus and Armored Armadillo share that ordering.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Primary action offset. The fatal branch selects six. | `87:8A7E` |
| Low WRAM | $1F7A | 1 | Unsigned stage ID. Stage $09 or higher enables the extra release work. | `87:9084` |
| Low WRAM | $1F15 | 1 | Nonzero during the initial hold. It suppresses the pose tick but permits submission. | `87:909D` |
| Actor direct page | +$03 | 1 | Even displacement into the shared phase directory. Values from $14 hide the record. | `87:90A6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:8A89` | `7E 90` | `87` | `87:907E` | `87:8A80` | Action $06 enters the shared defeat caller. |
| `87:907F` | `6D A6 84` | encoded | `84:A66D` | `87:907E` | Advance one shared defeat step and return a signed byte. |
| `87:908E` | `A2 87 80` | encoded | `80:87A2` | `87:908D` | Rematch command call. The tests observe its selector at the interface. |
| `87:9096` | `7F 88 80` | encoded | `80:887F` | `87:9095` | Short control request follows that call. |
| `87:909A` | `98 83 82` | encoded | `82:8398` | `87:9099` | Shared actor retirement. |
| `87:90A3` | `EA 8E 84` | encoded | `84:8EEA` | `87:90A2` | Pose advance if the filter is clear. |
| `87:90AD` | `B4 80 82` | encoded | `82:80B4` | `87:90AC` | Actor visibility and queue insertion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:8A7E

Confirm the body offset that reaches this return.

```asm
; Source    M   X   Instruction       Interpretation
87:8A7E   8   8   LDX $01           ; DBR $86, M8/X8 and D at the actor record. The primary action is already an even displacement.
87:8A80   8   8   JMP ($8A83,X)     ; Read the word at offset six in the program bank. The combat caller uses offset four.
```

### 87:907E

Shared defeat status and distinct room exits.

```asm
; Source    M   X   Instruction       Interpretation
87:907E   8   8   JSL $84A66D       ; The shared controller dispatches by direct-page byte +$03 and returns A8 with N reflecting completion.
87:9082   8   8   BPL $87:909D      ; A nonnegative result keeps this actor active. A negative result takes the release path.
87:9084   8   8   LDA $1F7A         ; Reread stage after the common return.
87:9087   8   8   CMP #$09
87:9089   8   8   BCC $87:9099      ; Unsigned stages below nine bypass rematch work.
87:908B   8   8   LDA #$1A
87:908D   8   8   JSL $8087A2       ; Request selector $1A at the CPU command interface.
87:9091   8   8   LDA #$F5
87:9093   8   8   LDY #$03
87:9095   8   8   JSL $80887F       ; Submit the second control request through the short command queue.
87:9099   8   8   JML $828398       ; Tail-call retirement with D still pointing to the same boss. No display entry follows.
```

### 87:909D

Waiting branch and cutoff.

```asm
; Source    M   X   Instruction       Interpretation
87:909D   8   8   LDA $1F15         ; Read the enemy update filter.
87:90A0   8   8   BNE $87:90A6      ; A nonzero filter skips only the pose advance.
87:90A2   8   8   JSL $848EEA       ; Tick the pose even when the later display check will reject the actor.
87:90A6   8   8   LDA $03           ; Read the shared phase after the common controller has already updated it.
87:90A8   8   8   CMP #$14
87:90AA   8   8   BCS $87:90B0      ; Unsigned phase $14 or later suppresses this display attempt.
87:90AC   8   8   JML $8280B4       ; Tail-call the visibility and queue service. It receives the current actor direct page.
```

### 87:90B0

Waiting without presentation.

```asm
; Source    M   X   Instruction       Interpretation
87:90B0   8   8   RTL               ; Return with the record retained. This branch does not queue or retire the actor.
```

## Sources

- `docs/parity/native-code/x1/x1-boomer-kuwanger.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-34.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-84a76d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `XSharp.Bosses.X1/Kuwanger.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp.Bosses.X1/X1FortressMusicReturn.cs`
- `XSharp.Bosses.X1/Controllers/BoomerKuwangerControl.cs`
- `tools/parity/test_x1_boss_victory.py`

## Open questions

- Kuwanger.OnThink exits early during the explosion. BoomerKuwangerControl waits for DefeatFinished. Compare the late unfiltered pose clock with that branch. The default X1FortressMusicReturn command matches selector $1A.
- Run test_x1_boss_victory.py with the X1 USA image. Age zero is the hit on the first vulnerable check. The entered room uses the stage foreground and a fixed camera. A second launch starts from 24 HP and a third misses by 128 pixels. These are isolated actor dispatches.
- For a live player, visit 1 starts a 60-count hold. Visit 61 restores $0BAA and stops before the external read at $84:9FBF. The signed terminal return, rematch selector and player handoff use separate states with +$03=$16 and timer 1. Rematch tests set the stage byte in the defeated actor and capture $80:87A2 at its interface. They do not run a second room or a device transfer.
- The player dispatch at $81:8258 consumes a positive $1F23 on its next admitted call. For an airborne player the following visit selects substate 2, with first gravity one visit later. Compare the order to PlayerX1Victory.AwaitLanding. No timing in rendered frames or other-game equivalence is inferred.
