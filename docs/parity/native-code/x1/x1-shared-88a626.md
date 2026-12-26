# X1 — Intro farewell, window signals and the last movement before handoff

X1 USA v1.0, $88:A626 at headerless file offset $042626. Regular actor $33 reaches action six after its second charge in x1-shared-88a708. The two holds run for 128 and 60 visits. The ally then turns at the first nonzero progress, waits for exactly four, follows the mouth signal and waits for the window to close. Seven pose visits prepare the ascent. The exit request tests the previous visibility byte before a final upward step. With the recorded floor and camera this is movement 19.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Primary state. Four requests cleanup. | `88:A6FB` |
| Actor direct page | +$02 | 1 | Action, already doubled. | `88:A3ED` |
| Actor direct page | +$03 | 1 | Substep within the selected action. Action four uses one as a latch. | `88:A61D`, `88:A626`, `88:A67F`, `88:A6C5`, `88:A6E0` |
| Actor direct page | +$0E | 1 | Visibility from the previous call to $82:80B4. Ordinary on-screen bounds relative to camera are X in [−32,288) and Y in [−16,240). | `88:A3F2`, `88:A6F5` |
| Actor direct page | +$0F | 1 | Sequence marker. Only bit seven arms ascent. | `88:A6DA` |
| Actor direct page | +$1C | 2 | Positive 8.8 upward speed, little endian. | `88:A6E4`, `88:A6E8`, `88:A703` |
| Actor direct page | +$33 | 1 | Facing bits merged into +$11 by the outer actor. | `88:A681`, `88:A685` |
| Actor direct page | +$34 | 1 | Hold timer, decremented before the zero test. | `88:A645`, `88:A648`, `88:A65A`, `88:A65D` |
| Low WRAM | $1F23 | 1 | First exit request byte. | `88:A6FD` |
| Low WRAM | $1F9B | 1 | Companion exit request, same value. | `88:A700` |
| Low WRAM | $1F26 | 1 | Nonzero enables the command after the second hold. | `88:A66B` |
| Low WRAM | $1F2C | 1 | Window in progress in bit seven. $83:F625 clears it after contraction. | `88:A6BB` |
| Low WRAM | $1F3C | 1 | Text cue counter. Worker command $8A increments it and termination clears it. | `88:A678`, `88:A68E`, `88:A69A` |
| Low WRAM | $1F3D | 1 | Nonzero resets the speaking sequence while progress remains nonzero. | `88:A6AA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:A3FF` | `19 A6` | `88` | `88:A619` | `88:A3EF` | Single pose latch. |
| `88:A401` | `26 A6` | `88` | `88:A626` | `88:A3EF` | Two holds and conversation. |
| `88:A403` | `C5 A6` | `88` | `88:A6C5` | `88:A3EF` | Departure. |
| `88:A62B` | `39 A6` | `88` | `88:A639` | `88:A628` | Step 00. Settle. |
| `88:A62D` | `48 A6` | `88` | `88:A648` | `88:A628` | Step 02. First hold. |
| `88:A62F` | `5D A6` | `88` | `88:A65D` | `88:A628` | Step 04. Second hold. |
| `88:A631` | `78 A6` | `88` | `88:A678` | `88:A628` | Step 06. Turn. |
| `88:A633` | `8E A6` | `88` | `88:A68E` | `88:A628` | Step 08. Speaker gate. |
| `88:A635` | `9A A6` | `88` | `88:A69A` | `88:A628` | Step 0A. Conversation. |
| `88:A637` | `BB A6` | `88` | `88:A6BB` | `88:A628` | Step 0C. Window gate. |
| `88:A6CA` | `D0 A6` | `88` | `88:A6D0` | `88:A6C7` | Step 00. Initialize. |
| `88:A6CC` | `DA A6` | `88` | `88:A6DA` | `88:A6C7` | Step 02. Test marker. |
| `88:A6CE` | `F5 A6` | `88` | `88:A6F5` | `88:A6C7` | Step 04. Move. |
| `88:A3F3` | `B4 80 82` | encoded | `82:80B4` | `88:A3F2` | Visibility bounds. |
| `88:A3F7` | `BE 91 84` | encoded | `84:91BE` | `88:A3F6` | Terrain. |
| `88:A640` | `07 8F 84` | encoded | `84:8F07` | `88:A63F` | Select a sequence. |
| `88:A655` | `7F 88 80` | encoded | `80:887F` | `88:A654` | Two-byte command. |
| `88:A674` | `A2 87 80` | encoded | `80:87A2` | `88:A673` | Conditional transfer request. |
| `88:A6B0` | `EA 8E 84` | encoded | `84:8EEA` | `88:A6AF` | Advance sequence. |
| `88:A6C3` | `8E A7` | `88` | `88:A78E` | `88:A6C2` | Action change in x1-shared-88a708. |
| `88:A6ED` | `A2 88 80` | encoded | `80:88A2` | `88:A6EC` | Positioned request. |
| `88:A704` | `5D 82 82` | encoded | `82:825D` | `88:A703` | Position integrator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:A3ED

Shared action selector in x1-shared-88a708. D is the $40-byte ally slot, $0EE8 in the test. DBR $86, binary, M8/X8. Program-bank words use even offsets.

```asm
; Source    M   X   Instruction       Interpretation
88:A3ED   8   8   LDX $02
88:A3EF   8   8   JSR ($A3FB,X)     ; The action returns here through RTS.
88:A3F2   8   8   JSL $8280B4       ; Assess visibility AFTER movement, including the visit that marks this slot for retirement.
88:A3F6   8   8   JSL $8491BE       ; Run the terrain helper. The normal contact here leaves the ally at integer Y=423.
88:A3FA   8   8   RTS
```

### 88:A619

Adjacent action four. Exercise separately, without inserting it into the recorded Intro path.

```asm
; Source    M   X   Instruction       Interpretation
88:A619   8   8   LDX $03
88:A61B   8   8   BNE $88:A625      ; Any nonzero step returns. The increment from zero makes this a latch.
88:A61D   8   8   INC $03
88:A61F   8   8   LDA #$04
88:A621   8   8   JSL $848F07       ; Select sequence four just once. No progression call here.
88:A625   8   8   RTS
```

### 88:A626

Action six. JMP leaves the return from $88:A3EF on the stack.

```asm
; Source    M   X   Instruction       Interpretation
88:A626   8   8   LDX $03           ; Substep is already doubled.
88:A628   8   8   JMP ($A62B,X)     ; Seven consecutive words are consumed by steps $00..0C. No local range test.
```

### 88:A639

Visit zero of action six.

```asm
; Source    M   X   Instruction       Interpretation
88:A639   8   8   LDA #$02
88:A63B   8   8   STA $03
88:A63D   8   8   LDA #$05
88:A63F   8   8   JSL $848F07       ; Initialize sequence five, image 18.
88:A643   8   8   LDA #$80
88:A645   8   8   STA $34           ; Store 128. The first decrement is on the next visit.
88:A647   8   8   RTS
```

### 88:A648

Visits 1 through 128.

```asm
; Source    M   X   Instruction       Interpretation
88:A648   8   8   DEC $34           ; Test Z after an eight-bit decrement. Neither countdown advances the image.
88:A64A   8   8   BNE $88:A65C
88:A64C   8   8   LDA #$04
88:A64E   8   8   STA $03
88:A650   8   8   LDY #$02
88:A652   8   8   LDA #$F6
88:A654   8   8   JSL $80887F       ; Submit the control pair A=$F6 and Y=$02 through the CPU ring.
88:A658   8   8   LDA #$3C
88:A65A   8   8   STA $34           ; Reload with 60 on the transition.
88:A65C   8   8   RTS
```

### 88:A65D

Visits 129 through 188.

```asm
; Source    M   X   Instruction       Interpretation
88:A65D   8   8   DEC $34
88:A65F   8   8   BNE $88:A677      ; Last nonzero timer at age 187.
88:A661   8   8   LDA #$06
88:A663   8   8   STA $03
88:A665   8   8   LDA #$01
88:A667   8   8   JSL $848F07       ; Select sequence one, image four.
88:A66B   8   8   LDA $001F26       ; Explicit bank zero. Only the request is conditional.
88:A66F   8   8   BEQ $88:A677
88:A671   8   8   LDA #$26
88:A673   8   8   JSL $8087A2       ; Observe A=$26 at the transfer boundary. The command payload and elapsed time are outside this test.
88:A677   8   8   RTS
```

### 88:A678

Read the progress value left by the preceding text visit.

```asm
; Source    M   X   Instruction       Interpretation
88:A678   8   8   LDA $1F3C
88:A67B   8   8   BEQ $88:A68D      ; Hold step six while zero. The sign of the window flag is immaterial here.
88:A67D   8   8   LDA #$08
88:A67F   8   8   STA $03
88:A681   8   8   LDA $33
88:A683   8   8   EOR #$40          ; Toggle bit six once. The usual $40 turns to zero.
88:A685   8   8   STA $33
88:A687   8   8   LDA #$02
88:A689   8   8   JSL $848F07       ; Load sequence two. Its first image remains four for six ticks.
88:A68D   8   8   RTS
```

### 88:A68E

Wait for the fourth progress mark.

```asm
; Source    M   X   Instruction       Interpretation
88:A68E   8   8   LDA $1F3C
88:A691   8   8   CMP #$04          ; Equality only. A jump from three to five would leave the ally waiting.
88:A693   8   8   BNE $88:A699
88:A695   8   8   LDA #$0A
88:A697   8   8   STA $03           ; Enter conversation without decrementing the image timer.
88:A699   8   8   RTS
```

### 88:A69A

Progress zero ends conversation even if the mouth signal is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
88:A69A   8   8   LDA $1F3C
88:A69D   8   8   BNE $88:A6AA      ; Any nonzero progress, including five, still uses the speaking path.
88:A69F   8   8   LDA #$0C
88:A6A1   8   8   STA $03
88:A6A3   8   8   LDA #$01
88:A6A5   8   8   JSL $848F07       ; Reload sequence one and wait in substep $0C.
88:A6A9   8   8   RTS
```

### 88:A6AA

Speaking path.

```asm
; Source    M   X   Instruction       Interpretation
88:A6AA   8   8   LDA $1F3D
88:A6AD   8   8   BNE $88:A6B4      ; BNE restarts the sequence.
88:A6AF   8   8   JSL $848EEA       ; Zero alone advances the current sequence.
88:A6B3   8   8   RTS
```

### 88:A6B4

Pause or scroll.

```asm
; Source    M   X   Instruction       Interpretation
88:A6B4   8   8   LDA #$02
88:A6B6   8   8   JSL $848F07       ; Reload sequence two every visit with a nonzero mouth byte.
88:A6BA   8   8   RTS               ; The window wait shares this return.
```

### 88:A6BB

Wait for closure.

```asm
; Source    M   X   Instruction       Interpretation
88:A6BB   8   8   LDA $1F2C
88:A6BE   8   8   BMI $88:A6BA      ; N set while the window is open. The lower seven bits can survive release.
88:A6C0   8   8   LDA #$08
88:A6C2   8   8   JMP $A78E         ; Commit action eight and clear the substep through $A78E.
```

### 88:A6C5

Action eight. The first sequence visit follows the transition.

```asm
; Source    M   X   Instruction       Interpretation
88:A6C5   8   8   LDX $03
88:A6C7   8   8   JMP ($A6CA,X)     ; Three near words, offset by +$03.
```

### 88:A6D0

Sequence four. Substep zero continues into the step-two test.

```asm
; Source    M   X   Instruction       Interpretation
88:A6D0   8   8   LDA #$02
88:A6D2   8   8   STA $03
88:A6D4   8   8   LDA #$04
88:A6D6   8   8   JSL $848F07       ; Initialize sequence four. The following tick shows image 12.
88:A6DA   8   8   LDA $0F
88:A6DC   8   8   BPL $88:A6F0      ; BPL skips the launch. The sixth update shows image 17 and leaves marker $80 for the seventh.
88:A6DE   8   8   LDA #$04
88:A6E0   8   8   STA $03           ; Select ascent for the next visit.
88:A6E2   8   8   LDA #$A6
88:A6E4   8   8   STA $1C           ; Low byte of the upward rate.
88:A6E6   8   8   LDA #$0A
88:A6E8   8   8   STA $1D           ; High byte. The positive word is $0AA6, or 2726 subpixels.
88:A6EA   8   8   LDA #$0F
88:A6EC   8   8   JSL $8088A2       ; Submit command $0F with the horizontal displacement handled by $80:88A2.
88:A6F0   8   8   JSL $848EEA       ; Advance on every visit including launch. No Y integration yet.
88:A6F4   8   8   RTS
```

### 88:A6F5

Ascent and exit request.

```asm
; Source    M   X   Instruction       Interpretation
88:A6F5   8   8   LDA $0E           ; Previous visibility byte. In the sample it becomes zero at the end of movement 18.
88:A6F7   8   8   BNE $88:A703      ; Any nonzero value retains the slot. No local Y comparison.
88:A6F9   8   8   LDA #$04
88:A6FB   8   8   STA $01           ; Set primary state four. The next visit releases this actor.
88:A6FD   8   8   STA $1F23         ; Post the first exit flag.
88:A700   8   8   STA $1F9B         ; Publish its companion before moving.
88:A703   8   8   JSL $82825D       ; Subtract $0AA6 from 24-bit Y even after posting the flags. X is stationary in the fixture.
88:A707   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-1a.md`
- `docs/parity/native-code/x1/x1-actor-3c.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `docs/parity/native-code/x1/x1-service-83f67e.md`
- `docs/parity/native-code/x1/x1-shared-88a708.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/x1-intro/rescue.csv`
- `docs/parity/x1-intro/dialogue-portraits.md`
- `docs/parity/native-dialogue-programs/x1.md`
- `tools/parity/test_x1_bank83_riders.py`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs`
- `XSharp.Enemies.X1/NPCs/Zero.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`
- `tools/parity/test_x1_intro_successors.py`

## Open questions

- test_farewell_from_initial_hold_through_last_movement uses the Rev 1 fixture for the encounter coordinates and sample numbering. The tested v1.0 program starts at $84:C8CC, ten bytes before the Rev 1 address. Anchor $88:96E3 on sample 2200. With Start held during the task, its real CPU yields and the window reproduce registration at 2290, turn at 2292, speaker gate at 2332, termination at 2602, release at 2692, new action at 2693, launch at 2700 and exit at 2719. The worker runs separately and supplies progress, mouth and task state after the actor visits. No emulated display or measured upload duration.
- test_exhausted_window_is_not_an_exhausted_portrait fills the 31 small slots. $83:F74A fails, yet both portraits can be reserved. The ship switches to primary four while the ally still waits in 06/06 for nonzero progress. Freeing a small slot later produces no retry in these handlers. Successful window allocation also works with zero free portrait slots. Whether either exhaustion occurs in normal play remains open.
- IntroRescueMotion.AdvanceFarewell matches 128 and 60. Zero.Converse forces left on nonzero progress where the ROM toggles once. The ordinary right-facing case agrees. IntroRescue.AdvanceDeparture compares post-move integer Y against camera top minus 32. At Y=108528 subpixels and top 256 both tests request on movement 19. test_previous_visibility_differs_from_a_post_move_camera_cutoff sets top 253 and Y=423+82/256 on the same floor. Native requests on 19 at Y=221 exactly, the C# expression first succeeds on 20. Changing the fraction to 81 gives 19 for both. This evaluates the expression, without running the managed engine. The scene and trigger are specific to X1.
