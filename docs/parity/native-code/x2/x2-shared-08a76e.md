# X2 — Player wait integrates before the terminal clamp and defers loss of support

Entry `$08:A76E` at file offset `$04276E` in the unheadered image. X2 USA. $08:A73E serves both $1E and $46. The word table at $08:A743 maps the byte at +$03 to setup, airborne and grounded steps. The $9E request from $08:DCDD normally starts action $1E at step zero and does not issue itself again. Setup without floor selects script $4F, step two and the action motion record. The airborne step runs $00:D919 before limiting downward speed for the next visit. A previous floor contact selects step four and starts script $49 without integrating or clearing velocity. Grounded updates always advance that script. Loss of support only resets +$03 when the action differs from $46. D=$09D8, DBR=$06, A8/X8, binary arithmetic. RTS and both script tails leave byte widths. The motion return retains flags from the final compare.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$5E | 1 | Previous terrain and object contact. Bit two reports support. | `08:A76E`, `08:A770`, `08:A795`, `08:A797` |
| Player at D | +$03 | 1 | Even local displacement, four on landing and zero on the ordinary loss path. | `08:A776`, `08:A79B` |
| Player at D | +$2F | 1 | Cleared when selecting the ground pose from the airborne step. | `08:A778` |
| Player at D | +$5F | 2 | Terminal upward speed checked only after integration in this step. | `08:A784`, `08:A786` |
| Player at D | +$1C | 2 | Upward 8.8 velocity. Position uses the pre-clamp result. | `08:A77F`, `08:A786`, `08:A78A` |
| Player at D | +$02 | 1 | Action $46 suppresses the reinitialization gate. | `08:A78F`, `08:A791` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A77D` | `5A C6` | `08` | `08:C65A` | `08:A77C` | Tail to script initialization, without an integration. |
| `08:A780` | `1A C6` | `08` | `08:C61A` | `08:A77F` | Run the gravity and deceleration wrapper. No script advance. |
| `08:A79E` | `5F C6` | `08` | `08:C65F` | `08:A79D` | Advance the current script on every path including loss. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A76E

Step two, when the previous contact snapshot says floor.

```asm
; Source    M   X   Instruction       Interpretation
08:A76E   8   8   LDA $5E           ; Load the contact snapshot formed before dispatch.
08:A770   8   8   BIT #$04          ; Test floor bit two.
08:A772   8   8   BEQ $08:A77F      ; No floor allows an integration.
08:A774   8   8   LDA #$04          ; Select the grounded step.
08:A776   8   8   STA $03           ; Write the displacement before any script code.
08:A778   8   8   STZ $2F           ; Clear the movement gate but leave speeds unchanged.
08:A77A   8   8   LDA #$49          ; Select the waiting pose.
08:A77C   8   8   JMP $C65A         ; Tail to script initialization, without an integration.
```

### 08:A77F

Step two, still airborne. The terminal limit applies after both position writes.

```asm
; Source    M   X   Instruction       Interpretation
08:A77F   8   8   JSR $C61A         ; Run the gravity and deceleration wrapper. No script advance.
08:A782   8   8   REP #$20          ; Widen A for the speed bound.
08:A784  16   8   LDA $5F           ; Load the terminal upward word.
08:A786  16   8   CMP $1C           ; Compare to the already integrated signed speed.
08:A788  16   8   BMI $08:A78C      ; A negative wrapped difference leaves the new speed unchanged.
08:A78A  16   8   STA $1C           ; Replace the stored speed, without changing the position just written.
08:A78C  16   8   SEP #$20          ; Narrow A while preserving comparison flags.
08:A78E   8   8   RTS               ; Near return.
```

### 08:A78F

Step four. An unsupported normal wait schedules initialization for the next visit.

```asm
; Source    M   X   Instruction       Interpretation
08:A78F   8   8   LDA $02           ; Read the action as well as the table-selected step.
08:A791   8   8   CMP #$46          ; Check the shared $46 entry.
08:A793   8   8   BEQ $08:A79D      ; That action skips the support test.
08:A795   8   8   LDA $5E           ; Read the same combined probe byte.
08:A797   8   8   BIT #$04          ; Inspect bit two.
08:A799   8   8   BNE $08:A79D      ; Floor leaves the step unchanged.
08:A79B   8   8   STZ $03           ; Loss resets just the step, without entering the initializer immediately.
08:A79D   8   8   JMP $C65F         ; Advance the current script on every path including loss.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_bank01_rocket.py`
- `tools/parity/test_x2_bank07_snail_entry.py`
- `XSharp/Engine/Players/X2PlayerWaitControl.cs`
- `XSharp.Tests/X2PlayerWaitNativeTests.cs`
- `XSharp.Tests/X2OverdriveRocketControlTests.cs`
- `tools/parity/test_x2_late_actor_steps.py`

## Open questions

- Start a living, unlocked player at (136,168) over a synthetic $3B floor Y=192 and issue $08:DCDD once before $00:CE73. Visit one enters airborne wait with +$13=4 and zero speeds. Contact is written at the end of five, recognized on six. The landing script starts at 80 while the upward word retains −256. Removing only the support cell before visit eleven still gives an advance to 75. Visit twelve sees no contact, resets the phase and advances to 74. Visit thirteen initializes airborne wait without moving. Gravity first moves Y again on fourteen.
- Test the limit using +$1C=+$5F=$FA80, +$1E=$40, Y=0. Motion integrates a downward 1472 subpixels, then stores 1408 downward. BMI observes the high bit of the wrapped difference from the post-motion speed. This differs from the order in hurt at $08:9A1A. Both sign outcomes occur in the regression. On the grounded alias control, $46/04 stays at step four with no support and advances the same timer as $1E/04. No normal producer or airborne setup for $46 is assumed.
- X2PlayerWaitControl.Advance already distinguishes MotionY and VelocityY and advances the ground script on the reinitialization request. X2PlayerWaitNativeTests checks 2520 one-step combinations using action $1E and intercepted script calls. The full ROM regression adds delayed contact, real timer writes, loss of support and the $46 control. The host class explicitly models $1E. An equivalent $46 implementation, scene owner scheduling and X1 or X3 counterparts remain unverified.
