# X2 — Flame Stag airborne defeat and the two landing gates

Entry `$04:C250` at file offset `$024250` in the unheadered image. X2 USA. Type three ID $38, $04:BE9E offset four. DBR=$06, D at the body, M8 X8, decimal clear. The lethal exit at $04:C0FE switches modes and submits the current frame. On the next actor visit, defeat offset zero selects pose $14 and immediately erases both launch speeds. The shared freeze and release run before either grounding check. Every further call requires player and body floor bits, even while polling the palette status or completing the room. Failed checks submit a frame and return without advancing the common machine.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D at body | +$01 | 1 | Mode four selects defeat. | `04:BE9E` |
| D at body | +$3D | 1 | Nested callback offset zero then two. | `04:C250`, `04:C266` |
| D at body | +$33 | 1 | Shared status zero, one and finally $FF. | `04:C262`, `04:C2C1` |
| D at body | +$11 | 1 | Sprite attributes and horizontal-facing bit six. | `04:C25B`, `04:C26D`, `04:C279` |
| D at body | +$1A | 2 | Signed 8.8 horizontal velocity. | `04:C285`, `04:C2C7` |
| D at body | +$1C | 2 | Signed 8.8 upward speed. | `04:C28A`, `04:C2A9`, `04:C2AD`, `04:C2C9` |
| D at body | +$1E | 1 | Gravity $40 while resolving terrain. | `04:C29A`, `04:C2CD` |
| D at body | +$2B | 1 | Body floor contact bit two. | `04:C2BB` |
| Low WRAM | $0A03 | 2 | Player contact pair. Either bit two admits the body check. | `04:C2B1`, `04:C2B4` |
| Low WRAM | $1F36 | 1 | Positive ordinary stage completion signal. | `04:C2E3` |
| Low WRAM | $1FC9 | 1 | Ordinary stage-four completion byte. | `04:C2E0` |
| Low WRAM | $1FD9 | 1 | Rematch bit three. | `04:C2F1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:BEA7` | `50 C2` | `04` | `04:C250` | `04:BEA0` | Flame Stag defeat callback at offset four. |
| `04:C255` | `59 C2` | `04` | `04:C259` | `04:C252` | Offset zero sets the defeat pose and falls through to the poll. |
| `04:C257` | `94 C2` | `04` | `04:C294` | `04:C252` | Offset two resumes the poll without selecting the pose. |
| `04:C291` | `90 C6 08` | encoded | `08:C690` | `04:C290` | Install pose $14 and continue on this same visit. |
| `04:C29D` | `8D D9 00` | encoded | `00:D98D` | `04:C29C` | Apply movement. |
| `04:C2A1` | `5E CD 08` | encoded | `08:CD5E` | `04:C2A0` | Resolve terrain and publish contact bits. |
| `04:C2D0` | `73 C6 08` | encoded | `08:C673` | `04:C2CF` | Advance the animation. |
| `04:C2D4` | `CB BF 2A` | encoded | `2A:BFCB` | `04:C2D3` | Run one visit of the common freeze, palette and burst machine. |
| `04:C2D9` | `DF E2 08` | encoded | `08:E2DF` | `04:C2D8` | Compare the stage with the rematch stage. |
| `04:C2E7` | `5C DB 00` | encoded | `00:DB5C` | `04:C2E6` | Retire the body on either terminal path. |
| `04:C2EC` | `F1 E2 08` | encoded | `08:E2F1` | `04:C2EB` | Set the negative reload signal. |
| `04:C2F7` | `59 D8 00` | encoded | `00:D859` | `04:C2F6` | Submit the current frame. Neither the animation tick nor the common callback executes here. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:BE9E

Body callback dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:BE9E   8   8   LDX $01           ; Read the top-level byte offset.
04:BEA0   8   8   JMP ($BEA3,X)     ; Dispatch through the current program bank. The lethal receiver stores offset four.
```

### 04:C250

Dispatch inside mode four.

```asm
; Source    M   X   Instruction       Interpretation
04:C250   8   8   LDX $3D           ; Index the two words with the local phase byte.
04:C252   8   8   JMP ($C255,X)     ; The target returns to the caller of the body dispatcher.
```

### 04:C259

Prepare the death frame, facing and transient launch.

```asm
; Source    M   X   Instruction       Interpretation
04:C259   8   8   LDA $36           ; Merge the cached attribute mask without clearing other bits.
04:C25B   8   8   TSB $11
04:C25D   8   8   LDA #$01
04:C25F   8   8   STA $1F1D         ; Keep player input locked.
04:C262   8   8   STZ $33           ; Shared completion starts at zero.
04:C264   8   8   LDA #$02
04:C266   8   8   STA $3D           ; Retain the second callback on later visits.
04:C268   8   8   REP #$20          ; Word A only. Clear bit six of +$11 without changing +$12.
04:C26A  16   8   LDA #$0040
04:C26D  16   8   TRB $11
04:C26F  16   8   LDA $05
04:C271  16   8   CMP $09DD         ; N from body X minus player X controls facing within the room.
04:C274  16   8   BPL $04:C27B
04:C276  16   8   LDA #$0040
04:C279  16   8   TSB $11           ; Set bit six when the player is farther right.
04:C27B  16   8   LDA #$0100
04:C27E  16   8   BIT $10           ; Word BIT takes V from bit six of +$11.
04:C280  16   8   BVC $04:C285
04:C282  16   8   LDA #$FF00        ; Negative one pixel per visit on the right-facing branch.
04:C285  16   8   STA $1A           ; Store the temporary horizontal speed.
04:C287  16   8   LDA #$0221
04:C28A  16   8   STA $1C           ; Vertical speed $0221 is also erased on the action-zero path.
04:C28C  16   8   SEP #$20
04:C28E   8   8   LDA #$14
04:C290   8   8   JSL $08C690       ; Install pose $14 and continue on this same visit.
```

### 04:C294

Freeze bypasses motion. Later visits probe terrain before limiting the fall.

```asm
; Source    M   X   Instruction       Interpretation
04:C294   8   8   LDA $02           ; Action zero enters shared freeze unconditionally.
04:C296   8   8   BEQ $04:C2C5
04:C298   8   8   LDA #$40
04:C29A   8   8   STA $1E           ; Restore gravity $40.
04:C29C   8   8   JSL $00D98D       ; Apply movement.
04:C2A0   8   8   JSL $08CD5E       ; Resolve terrain and publish contact bits.
04:C2A4   8   8   REP #$20
04:C2A6  16   8   LDA #$F800
04:C2A9  16   8   CMP $1C           ; Use N from $F800 minus the post-contact speed in the expected falling range.
04:C2AB  16   8   BMI $04:C2AF
04:C2AD  16   8   STA $1C           ; Clamp a fall to eight pixels per visit.
04:C2AF  16   8   SEP #$20
04:C2B1   8   8   LDA $0A03         ; Accept bit two of either player contact byte.
04:C2B4   8   8   ORA $0A04
04:C2B7   8   8   AND #$04
04:C2B9   8   8   BEQ $04:C2F6      ; An airborne player goes to submission alone.
04:C2BB   8   8   LDA $2B
04:C2BD   8   8   AND #$04
04:C2BF   8   8   BEQ $04:C2F6      ; A grounded player also needs body floor contact.
04:C2C1   8   8   LDA $33
04:C2C3   8   8   BMI $04:C2D8      ; Negative +$33 completes on the next admitted poll.
04:C2C5   8   8   REP #$20          ; Erase both velocity words even on the first setup.
04:C2C7  16   8   STZ $1A
04:C2C9  16   8   STZ $1C
04:C2CB  16   8   SEP #$20
04:C2CD   8   8   STZ $1E           ; Clear gravity before advancing the sprite.
04:C2CF   8   8   JSL $08C673       ; Advance the animation.
04:C2D3   8   8   JSL $2ABFCB       ; Run one visit of the common freeze, palette and burst machine.
04:C2D7   8   8   RTS               ; Return without rechecking +$33.
```

### 04:C2D8

Terminal room decision and shared retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:C2D8   8   8   JSL $08E2DF       ; Compare the stage with the rematch stage.
04:C2DC   8   8   BEQ $04:C2EB      ; Z selects the reload path.
04:C2DE   8   8   LDA #$FF
04:C2E0   8   8   STA $1FC9         ; Write the stage-specific reward byte.
04:C2E3   8   8   INC $1F36         ; Increment the stage signal from zero.
04:C2E6   8   8   JSL $00DB5C       ; Retire the body on either terminal path.
04:C2EA   8   8   RTS
```

### 04:C2EB

Rematch completion.

```asm
; Source    M   X   Instruction       Interpretation
04:C2EB   8   8   JSL $08E2F1       ; Set the negative reload signal.
04:C2EF   8   8   LDA #$08
04:C2F1   8   8   TSB $1FD9         ; Merge bit three into the rematch mask.
04:C2F4   8   8   BRA $04:C2E6      ; Join the shared retirement path.
```

### 04:C2F6

Airborne return.

```asm
; Source    M   X   Instruction       Interpretation
04:C2F6   8   8   JSL $00D859       ; Submit the current frame. Neither the animation tick nor the common callback executes here.
04:C2FA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-0093a8.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `tools/parity/test_x2_bank00_defeat.py`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `docs/parity/native-code/x2/x2-flame-stag.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/FlameStag.cs`
- `tools/parity/test_x2_boss_victory.py`

## Open questions

- Use defeat_samples(image, 4) with event 103 X=3456, controlled Y=560 and one HP. Time zero is the $04:C0C6 receiver visit. The display list contains $10:8BDD then $10:9A2C at t1. Common entry is t1 and release is t61. With the player grounded, the stage map admits registration R at t89. The same body lands at t89 but waits until t101 if player ground is withheld through t100. The ordinary case signals victory at t671, equal to R+582. These are admitted visits with measured task status supplied before the body, without a recorded input movie.
- Place the player one pixel left, level or one pixel right. Temporary horizontal stores are $0100, $0100 and $FF00. All three end the visit with zero velocities and gravity. A synthetic falling speed $F710 clamps to $F800 after terrain. Set only the high player-contact byte bit two to admit the body-floor test.
- Once R registers task $93A8, the normal next poll seeing status five is at R+489. It advances +$33 to one. The sign test at R+521 then admits the final 60 visits. A deliberately skipped window with +$35 held at two for one probe leaves +$03=2 and +$33=0 on status $FF. This demonstrates the exact comparison. It does not prove that the missed window occurs in normal gameplay.
- FlameStagControl.Defeat performs the dual ground check and wait for exactly five. FlameStag derives the two signals from ExplodingFrameCounter at 489 and 521 and overrides the finish gate. Boss.OnThink uses a generic non-X1 modulo-five effect pattern and starts the first flash at tick 150. Compare those clocks separately against the ROM task and allocation order. Engine drawing and device output are outside this CPU probe.
