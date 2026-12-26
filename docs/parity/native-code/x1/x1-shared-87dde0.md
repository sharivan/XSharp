# X1 — Storm Eagle defeat return, pose clock and rematch exit

X1 USA v1.0, $87:DDE0 at headerless file offset $03DDE0. Storm Eagle uses stage $05, event 105, type 2 $20 spawning actor $52. The same actor has a rematch route via stage $0A event 56. The room trigger observes player X 7040 then 7041 with camera (7008,47). The resulting actor enters combat and tests a normal pellet at (7216,198) with HP 1. The fatal branch sets $89/98 with cursor $AF:DBB4, marker $80 and clock 16, commits $1F42 bit zero and immediately queues $0E68 at $09A0. No local animation tick occurs in the waiting return, even when the filter clears. Stage $0A completion additionally unlocks a span of camera X values and sets checkpoint 2.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$11 | 1 | Display and palette attributes. The fatal branch sets bit zero. | `87:D9D5`, `87:DA0D` |
| Actor direct page | +$16 | 1 | Pose group $89 on defeat. | `87:D9D1` |
| Actor direct page | +$30 | 1 | Set when the player has no low-seven-bit HP after ordinary contact. | `87:DA1C` |
| Actor direct page | +$37 | 1 | Nonfatal recovery clock, 60 before the same-visit decrement. | `87:D9F2`, `87:D9F8`, `87:DA05` |
| Actor direct page | +$38 | 1 | Remembered sequence selector, 10 on defeat. | `87:D9D9` |
| Low WRAM | $0BD8 | 1 | The fatal path sets bit zero. | `87:D9C1` |
| Low WRAM | $1F0C | 1 | The fatal path sets bit zero. | `87:D9C4` |
| Low WRAM | $1F42 | 1 | Stage-specific flag. Bit zero is set on the fatal branch. | `87:D9E5` |
| Actor direct page | +$01 | 1 | Primary action offset. The fatal branch selects six. | `87:D85C` |
| Low WRAM | $1E60 | 2 | Maximum camera X after the rematch. | `87:DE00` |
| Low WRAM | $1E5E | 2 | Minimum camera X after the rematch. | `87:DE06` |
| Low WRAM | $1F81 | 1 | Respawn checkpoint 2 on rematch completion. | `87:DE0D` |
| Low WRAM | $1F7A | 1 | Unsigned stage ID. Stage $09 or higher enables the extra release work. | `87:DDE6` |
| Actor direct page | +$03 | 1 | Even displacement into the shared phase directory. Values from $14 hide the record. | `87:DE14` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:D9DC` | `07 8F 84` | encoded | `84:8F07` | `87:D9DB` | Pose initialization. |
| `87:D9E0` | `9B AC 84` | encoded | `84:AC9B` | `87:D9DF` | Facing helper. |
| `87:D9EB` | `A2 88 80` | encoded | `80:88A2` | `87:D9EA` | Positional command on a lethal hit. |
| `87:D9EF` | `B4 80 82` | encoded | `82:80B4` | `87:D9EE` | Immediate display attempt after defeat. |
| `87:D9FD` | `A2 88 80` | encoded | `80:88A2` | `87:D9FC` | Control request for a fresh surviving hit. |
| `87:DA10` | `03 9B 84` | encoded | `84:9B03` | `87:DA0F` | Body test after a miss or surviving hit. |
| `87:DA1F` | `B4 80 82` | encoded | `82:80B4` | `87:DA1E` | Ordinary display attempt. |
| `87:D867` | `E0 DD` | `87` | `87:DDE0` | `87:D85E` | Action $06 enters the shared defeat caller. |
| `87:DDE1` | `6D A6 84` | encoded | `84:A66D` | `87:DDE0` | Advance one shared defeat step and return a signed byte. |
| `87:DDF0` | `A2 87 80` | encoded | `80:87A2` | `87:DDEF` | Rematch command call. The tests observe its selector at the interface. |
| `87:DDF8` | `7F 88 80` | encoded | `80:887F` | `87:DDF7` | Short control request follows that call. |
| `87:DE11` | `98 83 82` | encoded | `82:8398` | `87:DE10` | Shared actor retirement. |
| `87:DE1B` | `B4 80 82` | encoded | `82:80B4` | `87:DE1A` | Actor visibility and queue insertion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:D9BB

Return from the weapon pass. Install the lethal pose before submission.

```asm
; Source    M   X   Instruction       Interpretation
87:D9BB   8   8   BEQ $87:DA00      ; Z set means no accepted hit. The nonfatal route still checks player contact.
87:D9BD   8   8   BPL $87:D9F2      ; N clear after a nonzero result takes the recovery path. The negative result wins before cooldown handling.
87:D9BF   8   8   LDA #$01
87:D9C1   8   8   TSB $0BD8         ; Set bit zero of the player flag while preserving its other bits.
87:D9C4   8   8   TSB $1F0C         ; Also set bit zero of the global flag.
87:D9C7   8   8   LDA #$06
87:D9C9   8   8   STA $01           ; Action 6 calls $87:DDE0 on the next admitted visit. Reset both subordinate offsets.
87:D9CB   8   8   STZ $02
87:D9CD   8   8   STZ $03
87:D9CF   8   8   LDA #$89
87:D9D1   8   8   STA $16           ; Set group $89 even when the preceding action used a different group.
87:D9D3   8   8   LDA #$01
87:D9D5   8   8   TSB $11           ; Restore bit zero of the actor attributes.
87:D9D7   8   8   LDA #$0A
87:D9D9   8   8   STA $38           ; Remember selector 10 in +$38.
87:D9DB   8   8   JSL $848F07       ; Initialize the group and selector now. The immediate clock is 16 in the event fixture.
87:D9DF   8   8   JSL $84AC9B       ; Recompute the facing bit after choosing the pose.
87:D9E3   8   8   LDA #$01
87:D9E5   8   8   TSB $1F42         ; Publish bit zero of $1F42.
87:D9E8   8   8   LDA #$13
87:D9EA   8   8   JSL $8088A2       ; Submit a positional CPU command. No audio content is represented.
87:D9EE   8   8   JML $8280B4       ; Queue this actor if visible and capacity remains. Skip the body contact check.
```

### 87:D9F2

Surviving hit, cooldown and body contact.

```asm
; Source    M   X   Instruction       Interpretation
87:D9F2   8   8   LDA $37
87:D9F4   8   8   BNE $87:DA00      ; A running cooldown suppresses the reload and command.
87:D9F6   8   8   LDA #$3C
87:D9F8   8   8   STA $37           ; Seed 60 only on a fresh nonfatal hit.
87:D9FA   8   8   LDA #$13
87:D9FC   8   8   JSL $8088A2       ; Issue the same control request as on defeat.
87:DA00   8   8   LDA $37
87:DA02   8   8   BEQ $87:DA0F
87:DA04   8   8   DEC A
87:DA05   8   8   STA $37           ; The reload visit itself leaves 59.
87:DA07   8   8   AND #$03
87:DA09   8   8   BNE $87:DA0F
87:DA0B   8   8   LDA #$0E
87:DA0D   8   8   TRB $11           ; Clear palette bits 1 through 3 on every multiple of four, including zero.
87:DA0F   8   8   JSL $849B03       ; Normal player contact still runs.
87:DA13   8   8   LDA $0BCF
87:DA16   8   8   AND #$7F          ; The low seven player HP bits decide whether to set the flag at +$30.
87:DA18   8   8   BNE $87:DA1E
87:DA1A   8   8   LDA #$01
87:DA1C   8   8   STA $30
87:DA1E   8   8   JML $8280B4       ; Submit the actor through the same camera and queue checks.
```

### 87:D85C

Confirm the body offset that reaches this return.

```asm
; Source    M   X   Instruction       Interpretation
87:D85C   8   8   LDX $01           ; DBR $86, M8/X8 and D at the actor record. The primary action is already an even displacement.
87:D85E   8   8   JMP ($D861,X)     ; Read the word at offset six in the program bank. The combat caller uses offset four.
```

### 87:DDE0

Shared defeat status and distinct room exits.

```asm
; Source    M   X   Instruction       Interpretation
87:DDE0   8   8   JSL $84A66D       ; The shared controller dispatches by direct-page byte +$03 and returns A8 with N reflecting completion.
87:DDE4   8   8   BPL $87:DE14      ; A nonnegative result keeps this actor active. A negative result takes the release path.
87:DDE6   8   8   LDA $1F7A         ; Reread stage after the common return.
87:DDE9   8   8   CMP #$09
87:DDEB   8   8   BCC $87:DE10      ; Unsigned stages below nine bypass rematch work.
87:DDED   8   8   LDA #$1B
87:DDEF   8   8   JSL $8087A2       ; Request selector $1B at the CPU command interface.
87:DDF3   8   8   LDA #$F5
87:DDF5   8   8   LDY #$03
87:DDF7   8   8   JSL $80887F       ; Submit the second control request through the short command queue.
87:DDFB   8   8   REP #$20          ; Widen A only.
87:DDFD  16   8   LDA #$1200
87:DE00  16   8   STA $1E60         ; Set the maximum camera X to 4608.
87:DE03  16   8   LDA #$0D00
87:DE06  16   8   STA $1E5E         ; Set the minimum to 3328.
87:DE09  16   8   SEP #$20          ; Return to byte stores for the checkpoint.
87:DE0B   8   8   LDA #$02
87:DE0D   8   8   STA $1F81         ; Write checkpoint two only after the upper and lower limits.
87:DE10   8   8   JML $828398       ; Tail-call retirement with D still pointing to the same boss. No display entry follows.
```

### 87:DE14

Waiting branch and cutoff.

```asm
; Source    M   X   Instruction       Interpretation
87:DE14   8   8   LDA $03           ; Read the shared phase after the common controller has already updated it.
87:DE16   8   8   CMP #$14
87:DE18   8   8   BCS $87:DE1E      ; Unsigned phase $14 or later suppresses this display attempt.
87:DE1A   8   8   JML $8280B4       ; Tail-call the visibility and queue service. It receives the current actor direct page.
```

### 87:DE1E

Waiting without presentation.

```asm
; Source    M   X   Instruction       Interpretation
87:DE1E   8   8   RTL               ; Return with the record retained. This branch does not queue or retire the actor.
```

## Sources

- `docs/parity/native-code/x1/x1-storm-eagle.md`
- `docs/parity/native-code/x1/x1-event-20.md`
- `docs/parity/native-code/x1/x1-shared-87de3f.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-84a76d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `XSharp.Bosses.X1/Eagle.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp.Bosses.X1/X1FortressMusicReturn.cs`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `tools/parity/test_x1_boss_victory.py`

## Open questions

- StormEagleControl selects pose 10 on defeat and returns $0D00 and $1200 on refight completion. Eagle.OnThink checks for at least three checkpoints before recording index 2. Recheck that condition with the fortress package and compare the same-visit presentation.
- Run test_x1_boss_victory.py with the X1 USA image. Age zero is the hit on the first vulnerable check. The entered room uses the stage foreground and a fixed camera. A second launch starts from 24 HP and a third misses by 128 pixels. These are isolated actor dispatches.
- For a live player, visit 1 starts a 60-count hold. Visit 61 restores $0BAA and stops before the external read at $84:9FBF. The signed terminal return, rematch selector and player handoff use separate states with +$03=$16 and timer 1. Rematch tests set the stage byte in the defeated actor and capture $80:87A2 at its interface. They do not run a second room or a device transfer.
- The player dispatch at $81:8258 consumes a positive $1F23 on its next admitted call. For an airborne player the following visit selects substate 2, with first gravity one visit later. Compare the order to PlayerX1Victory.AwaitLanding. No timing in rendered frames or other-game equivalence is inferred.
