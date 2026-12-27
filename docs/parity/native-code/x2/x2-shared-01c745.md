# X2 — Pararoid marker-gated ascent, landing direction and animation clocks

Entry `$01:C745` at file offset `$00C745` in the unheadered image. X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $12, D=$0D58 in the second-room replay, DBR=$06, M8/X8, decimal clear. Actions two and four share the rising, falling and landing states. Action six also shares the rise. Gravity updates precede position and terrain. $01:B8E2 checks only the high byte of horizontal velocity before an optional facing toggle. The same setup marker gates three different launches. Airborne descent and landing waits can advance the animation twice in one body call.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ID $12 direct page | +$03 | 1 | Step two rises, four falls or exits, six waits for landing. | `01:C768`, `01:C76A`, `01:C81C`, `01:C81E` |
| ID $12 direct page | +$05 | 2 | Integer X for the landing reface. | `01:C7A1` |
| ID $12 direct page | +$0F | 1 | Bit six gates the rise. Sign completes the landing wait. | `01:C78F`, `01:C7E2` |
| ID $12 direct page | +$11 | 1 | Facing bit six. | `01:C75E`, `01:C795`, `01:C7A9`, `01:C7D0` |
| ID $12 direct page | +$1A | 2 | Signed X speed. Only its upper byte is tested by $01:B8E2. | `01:B8E2`, `01:C773`, `01:C775`, `01:C7D6`, `01:C7DC`, `01:C814`, `01:C816` |
| ID $12 direct page | +$1C | 2 | Signed upward speed with a lower falling limit of -2048. | `01:C780`, `01:C784`, `01:C80C`, `01:C818`, `01:C81A` |
| ID $12 direct page | +$20 | 2 | Bank $06 descriptor address. | `01:C79C`, `01:C7EF` |
| ID $12 direct page | +$2B | 1 | Bits 0 and 1 denote side contact. Bits 2 and 3 denote floor and ceiling. | `01:C751`, `01:C76D`, `01:C800` |
| ID $12 direct page | +$2F | 1 | Terrain behavior marker during descent. | `01:C747`, `01:C789` |
| ID $12 direct page | +$39 | 1 | Gate zero projects, two polls the animation, four moves. | `01:C7B5`, `01:C7C2`, `01:C7F5`, `01:C820` |
| Low WRAM | $09DD | 2 | Player X at the landing marker. | `01:C79E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C7BA` | `C0 C7` | `01` | `01:C7C0` | `01:C7B7` | Byte offset $00. Test projected X once. |
| `01:C7BC` | `E0 C7` | `01` | `01:C7E0` | `01:C7B7` | Byte offset $02. Wait for the animation marker. |
| `01:C7BE` | `F8 C7` | `01` | `01:C7F8` | `01:C7B7` | Byte offset $04. Move and test contact. |
| `01:C79A` | `20 C3` | `06` | `06:C320` | `01:C799` | Return to the body descriptor after the negative marker. |
| `01:C7ED` | `2A C3` | `06` | `06:C32A` | `01:C7EC` | Switch to the jump descriptor at the ascent marker. |
| `01:C74A` | `8D D9 00` | encoded | `00:D98D` | `01:C749` | Integrate +$1C minus gravity and the signed horizontal movement. |
| `01:C74E` | `5E CD 08` | encoded | `08:CD5E` | `01:C74D` | Resolve the current terrain descriptor. |
| `01:C758` | `E2 B8` | `01` | `01:B8E2` | `01:C757` | Test +$1B without consuming the low speed byte. |
| `01:C765` | `90 C6 08` | encoded | `08:C690` | `01:C764` | Select landing animation $0E. |
| `01:C778` | `73 C6 08` | encoded | `08:C673` | `01:C777` | Advance the animation once here and again at $01:C47A. |
| `01:C78C` | `73 C6 08` | encoded | `08:C673` | `01:C78B` | Run a local animation advance before testing the sign. |
| `01:C7AC` | `6F C9` | `01` | `01:C96F` | `01:C7AB` | Advance the script cursor, clearing both dispatch levels. |
| `01:C7B1` | `90 C6 08` | encoded | `08:C690` | `01:C7B0` | Select animation $18 before the outer advance. |
| `01:C7CA` | `44 C9` | `01` | `01:C944` | `01:C7C9` | Check the camera window. The type dispatch clears carry through ASL on ID $12. |
| `01:C7F9` | `8D D9 00` | encoded | `00:D98D` | `01:C7F8` | Integrate gravity and both position words with fractional carries. |
| `01:C7FD` | `5E CD 08` | encoded | `08:CD5E` | `01:C7FC` | Resolve the terrain contact mask. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:B8E2

Test the signed speed's upper byte, preserving A high and both indexes.

```asm
; Source    M   X   Instruction       Interpretation
01:B8E2   8   8   LDA $1B           ; Load +$1B. A zero result returns with incoming carry unchanged.
01:B8E4   8   8   BEQ $01:B8EE
01:B8E6   8   8   CMP #$01          ; Test upper byte one.
01:B8E8   8   8   BEQ $01:B8EE
01:B8EA   8   8   CMP #$FE          ; Otherwise test $FE. The prefix $FF used by -1 does not match.
01:B8EC   8   8   BEQ $01:B8EE      ; This last branch and fall-through reach the same RTS. Z remains significant.
01:B8EE   8   8   RTS               ; Z set exactly for 0, 1 and 254.
```

### 01:C745

Apply gravity and test the floor before side response.

```asm
; Source    M   X   Instruction       Interpretation
01:C745   8   8   LDA #$FF
01:C747   8   8   STA $2F           ; Mark the fall mode in +$2F.
01:C749   8   8   JSL $00D98D       ; Integrate +$1C minus gravity and the signed horizontal movement.
01:C74D   8   8   JSL $08CD5E       ; Resolve the current terrain descriptor.
01:C751   8   8   LDA $2B
01:C753   8   8   AND #$04          ; Isolate the floor result.
01:C755   8   8   BEQ $01:C76D      ; Branch to the airborne path if clear.
01:C757   8   8   JSR $B8E2         ; Test +$1B without consuming the low speed byte.
01:C75A   8   8   BEQ $01:C762      ; Skip the toggle for the ordinary speed classes.
01:C75C   8   8   LDA #$40
01:C75E   8   8   EOR $11           ; Toggle the direction bit only on a predicate miss.
01:C760   8   8   STA $11
01:C762   8   8   LDA #$0E
01:C764   8   8   JSL $08C690       ; Select landing animation $0E.
01:C768   8   8   INC $03
01:C76A   8   8   INC $03           ; Finish advancing the step to six. The outer animation service still runs.
01:C76C   8   8   RTS
```

### 01:C76D

Stop lateral movement on side contact and apply the falling limit.

```asm
; Source    M   X   Instruction       Interpretation
01:C76D   8   8   LDA $2B
01:C76F   8   8   AND #$03          ; Mask either side.
01:C771   8   8   BEQ $01:C777
01:C773   8   8   STZ $1A           ; Clear both velocity bytes if a side touched.
01:C775   8   8   STZ $1B
01:C777   8   8   JSL $08C673       ; Advance the animation once here and again at $01:C47A.
01:C77B   8   8   REP #$20
01:C77D  16   8   LDA #$F800        ; Compare the signed lower bound -2048 with the post-integration speed.
01:C780  16   8   CMP $1C
01:C782  16   8   BMI $01:C786      ; Retain ordinary values above the bound.
01:C784  16   8   STA $1C           ; Clamp after motion, including an equal-value write.
01:C786  16   8   SEP #$20
01:C788   8   8   RTS
```

### 01:C789

Advance the landing pose and reface before choosing the next step.

```asm
; Source    M   X   Instruction       Interpretation
01:C789   8   8   STZ $2F           ; Clear fall behavior.
01:C78B   8   8   JSL $08C673       ; Run a local animation advance before testing the sign.
01:C78F   8   8   LDA $0F
01:C791   8   8   BPL $01:C7B4      ; Keep waiting if the new marker has bit seven clear.
01:C793   8   8   LDA #$40
01:C795   8   8   TSB $11           ; Tentatively face right.
01:C797   8   8   REP #$20
01:C799  16   8   LDA #$C320
01:C79C  16   8   STA $20           ; Restore descriptor $06:C320.
01:C79E  16   8   LDA $09DD
01:C7A1  16   8   CMP $05           ; Compare integer X against player X with unsigned carry.
01:C7A3  16   8   SEP #$20
01:C7A5   8   8   BCS $01:C7AB      ; Equality keeps bit six set.
01:C7A7   8   8   LDA #$40
01:C7A9   8   8   TRB $11           ; Face left for a strictly smaller player X.
01:C7AB   8   8   JSR $C96F         ; Advance the script cursor, clearing both dispatch levels.
01:C7AE   8   8   LDA #$18
01:C7B0   8   8   JSL $08C690       ; Select animation $18 before the outer advance.
01:C7B4   8   8   RTS
```

### 01:C7B5

Dispatch the rising gate from step two.

```asm
; Source    M   X   Instruction       Interpretation
01:C7B5   8   8   LDX $39           ; The gate is +$39 rather than the outer step at +$03.
01:C7B7   8   8   JMP ($C7BA,X)     ; Reuse these offsets in all three jump actions.
```

### 01:C7C0

Project 64 pixels in the selected direction.

```asm
; Source    M   X   Instruction       Interpretation
01:C7C0   8   8   LDA #$02
01:C7C2   8   8   STA $39           ; Change gate to two before the test.
01:C7C4   8   8   LDA #$00
01:C7C6   8   8   XBA               ; Set B to zero so the widened distance is $0040.
01:C7C7   8   8   LDA #$40
01:C7C9   8   8   JSR $C944         ; Check the camera window. The type dispatch clears carry through ASL on ID $12.
01:C7CC   8   8   BCC $01:C7E0      ; Stay in the current direction if inside.
01:C7CE   8   8   LDA #$40
01:C7D0   8   8   EOR $11           ; Toggle bit six when outside.
01:C7D2   8   8   STA $11
01:C7D4   8   8   REP #$20
01:C7D6  16   8   LDA $1A
01:C7D8  16   8   EOR #$FFFF        ; Negate the full word.
01:C7DB  16   8   INC A
01:C7DC  16   8   STA $1A           ; Store the reversed velocity before falling through.
01:C7DE  16   8   SEP #$20
```

### 01:C7E0

Arm movement only when the animation reports bit six.

```asm
; Source    M   X   Instruction       Interpretation
01:C7E0   8   8   LDA #$40
01:C7E2   8   8   BIT $0F           ; Test the marker without altering carry.
01:C7E4   8   8   BEQ $01:C7F7      ; A missing bit keeps gate two.
01:C7E6   8   8   LDA $11
01:C7E8   8   8   ASL A
01:C7E9   8   8   ASL A             ; Shift direction into carry. No branch uses it here.
01:C7EA   8   8   REP #$20
01:C7EC  16   8   LDA #$C32A
01:C7EF  16   8   STA $20           ; Select descriptor $06:C32A for the jump.
01:C7F1  16   8   SEP #$20
01:C7F3   8   8   LDA #$04
01:C7F5   8   8   STA $39           ; Store gate four. Movement begins next visit.
01:C7F7   8   8   RTS
```

### 01:C7F8

Stop the ascent on ceiling, wall or negative post-gravity speed.

```asm
; Source    M   X   Instruction       Interpretation
01:C7F8   8   8   JSL $00D98D       ; Integrate gravity and both position words with fractional carries.
01:C7FC   8   8   JSL $08CD5E       ; Resolve the terrain contact mask.
01:C800   8   8   LDA $2B
01:C802   8   8   BIT #$08
01:C804   8   8   BNE $01:C818      ; Ceiling wins and skips the horizontal reset.
01:C806   8   8   AND #$03
01:C808   8   8   BNE $01:C814      ; A side alone clears both velocities.
01:C80A   8   8   REP #$20
01:C80C  16   8   LDA $1C           ; Load all sixteen bits before narrowing M.
01:C80E  16   8   SEP #$20
01:C810   8   8   BMI $01:C818      ; SEP preserved N. Zero continues rising, a negative speed ends this step.
01:C812   8   8   BRA $01:C822      ; Return without a transition.
```

### 01:C814

Store the transition velocities and clear the gate.

```asm
; Source    M   X   Instruction       Interpretation
01:C814   8   8   STZ $1A           ; Clear signed horizontal velocity.
01:C816   8   8   STZ $1B
01:C818   8   8   STZ $1C           ; Clear signed upward velocity on every transition.
01:C81A   8   8   STZ $1D
01:C81C   8   8   INC $03
01:C81E   8   8   INC $03           ; Complete the step increment to four.
01:C820   8   8   STZ $39           ; Reset the inner gate. Action six will use its own phase four.
01:C822   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-pool-f653-16.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-shared-01c9d9.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `tools/bizhawk/MMX2_PararoidS38_Capture.lua`
- `docs/enemies/native/captures/pararoid-s38-free-body.csv`
- `docs/enemies/native/captures/pararoid-s38-free-body-rng.csv`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Free.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `XSharp.Tests/PararoidS38FreeMotionTests.cs`
- `tools/parity/native_pararoid_choice.py`
- `tools/parity/test_x2_pararoid_free.py`

## Open questions

- At frame 19041 the captured high jump starts with horizontal -320 and upward 1280. The $40 animation marker advances the gate to four on 19050. Movement begins on the following pass. The step changes to four on 19077, landing occurs on 19107 and the negative marker returns to action zero on 19123. The immediately following short jumps land on 19177 and 19246. In the final ascent action six reaches its separate step four on 19379.
- test_x2_pararoid_free.py compares the original second-room terrain and archived body data, checks the high-byte predicate for all 256 byte values and distinguishes contact from a capped fall. Velocities +320, -320 and zero all bypass the toggle. Injected -1 and +512 produce it. PararoidS38FreeMotion has no counterpart to this conditional landing toggle. No naturally selected jump examined here supplied either discriminating speed.
- The prepared simultaneous ceiling and side flags preserve horizontal speed at $01:C804. PararoidS38FreeMotion.Rise clears it whenever the returned direction also has a horizontal bit. The CPU control starts after the sampler and does not establish a naturally simultaneous result. The ordinary room tests exercise the incoming masks separately. The falling cap uses a subtraction sign rather than a saturating signed compare for arbitrary corrupt velocities.
- The 551 body samples omit the weapon and player contact resolution outside the motion path. The measured marker order depends on the chosen animation and the shared advance at $01:C47A. See x2-shared-01c48f for program choice and x2-shared-01c55b for projected room boundaries.
