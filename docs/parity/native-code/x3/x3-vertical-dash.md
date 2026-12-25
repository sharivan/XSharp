# X3 — Vertical dash input, movement and stop timing

X3 USA. The player entry sets M and X to 8 bits at $04:8002 and installs direct page $09D8. The air gate spends any required chip charge before the obstruction probe. Up commands require held Up. Button dashes instead require held Dash without the opposing horizontal direction. Contact or lost input stops before motion, while timer underflow stops after a final subtraction from Y. The stop routes to $20 on ground contact or $6A in air. Recovery can move seven times before $08. The existing upward fixture shows 120 subpixels at step 34 with updated flags $86, then 1280 at step 35. The transition at step 46 still moves 1280. The up-release fixture at step 18 instead preserves Y, velocity and timer. These distinctions matter to ArmorAirDashControl when separating stored velocity from actual motion.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$02 | 1 | Even action byte offset. Upward dash uses $68, airborne recovery $6A, grounded stop $20 and ordinary fall $08. | `04:823F`, `04:A966`, `04:B900` |
| Player direct page ($09D8) | +$03 | 1 | Substate. A transition clears it. Both vertical handlers increment it from zero on their first update. | `04:B902`, `04:8C05`, `04:8C09`, `04:8BCA`, `04:8BCE` |
| Player direct page ($09D8) | +$04 | 1 | Fractional X byte. The overlap test with +$5E can clear +$2F independently of ceiling and input checks. | `04:8C37` |
| Player direct page ($09D8) | +$07 | 3 | Y coordinate in little-endian 16.8 format. Subtracting positive velocity moves upward. | `02:D815`, `02:D81A`, `02:D822`, `02:D826` |
| Player direct page ($09D8) | +$0F | 1 | Animation flags. Bits 0 to 3 index the speed table. Bit 6 permits two event calls on each continuing update carrying the flag. | `04:8C4B`, `04:8C61` |
| Player direct page ($09D8) | +$1A | 2 | Stored horizontal velocity. Upward integration does not apply it. Recovery clears it. | `04:8BD2` |
| Player direct page ($09D8) | +$1C | 2 | Signed vertical velocity, positive upward. Entry sets only +$1D before any early stop. Continuing motion replaces the whole word. | `04:8C0D`, `04:8C56`, `02:D818`, `04:8BD4` |
| Player direct page ($09D8) | +$1F | 1 | Horizontal acceleration byte cleared on entering recovery. The adjacent vertical acceleration byte survives. | `04:8BDB` |
| Player direct page ($09D8) | +$20 | 2 | Data-bank-relative collision descriptor selected by the two called helpers. For +$B6 = 0 the upward and recovery values are $B418 and $B404 respectively. | `04:8C30`, `04:8BD6` |
| Player direct page ($09D8) | +$36 | 2 | Held controls. Bit $0080 is Dash. The upper byte uses $01 for Right, $02 for Left and $08 for Up. | `04:A9D4`, `04:B560`, `04:B57A`, `04:B580`, `04:8BF9` |
| Player direct page ($09D8) | +$3B | 1 | Fresh direction edges in the upper input byte. Only mask $0B participates in initial command recognition. | `04:A8D6`, `04:A8EF` |
| Player direct page ($09D8) | +$4E | 1 | Recovery countdown initialized to eight, decremented before movement and steering. Zero requests fall. | `04:8BDF`, `04:8BEC` |
| Player direct page ($09D8) | +$51 | 1 | Remaining second-edge window. Set to twelve and decremented after failed recognition or admission. | `04:A8EA`, `04:A938` |
| Player direct page ($09D8) | +$52 | 1 | Upward motion timer. Initialized to $20 and decremented after moving. The stop test observes bit 7 of the decremented result. | `04:8C22`, `04:8C5D`, `04:8C5F` |
| Player direct page ($09D8) | +$53 | 1 | First-edge mask kept while waiting. Up survives only as the sole direction of the masked first edge. | `04:A8E2`, `04:A8ED`, `04:A92C` |
| Player direct page ($09D8) | +$54 | 1 | Command parser phase, used as a byte offset into two 16-bit handlers. Zero waits for a first edge and two waits for a second. | `04:A8CD`, `04:A8E6`, `04:A93C` |
| Player direct page ($09D8) | +$5C | 2 | Air-speed marker. Value $0375 requires an enhanced boot charge for the next admission even though upward motion is purely vertical. | `04:A975`, `04:8C29` |
| Player direct page ($09D8) | +$5E | 1 | Contact snapshot built from +$2B OR +$2C at $04:800E. Bit $08 stops motion before integration. Bit $04 routes a stop to action $20. | `04:8C35`, `04:8C3F`, `04:A7C5` |
| Player direct page ($09D8) | +$69 | 1 | Facing bit $40 selects which horizontal direction opposes button continuation. | `04:B574` |
| Player direct page ($09D8) | +$7E | 1 | Bit 6 distinguishes a Dash-button request (set) from a directional command (clear). The two paths check different held inputs. | `04:A92A`, `04:A9D2`, `04:B55A` |
| Player direct page ($09D8) | +$87 | 1 | Bit $04 signals exit from airborne recovery by steering or countdown expiry. | `04:8BF4` |
| Player direct page ($09D8) | +$B2 | 1 | Byte added to the base animation selector for both upward motion and recovery. | `04:8C17`, `04:8BE7` |
| Player direct page ($09D8) | +$C2 | 1 | Bit 0 is the extra airborne dash charge tested and consumed by TRB before the obstruction probe. | `04:A987` |
| ROM data bank $06 | $B346 | 14 | Seven verified little-endian speed words at two-byte stride. The first six are 120 and the last is 1280 subpixels per update. Only indices zero through six are attributed to selector $20. | `04:8C53` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:82B3` | `05 8C` | `04` | `04:8C05` | `04:8241` | Action $68 indexes the word at $824B + $68 in program bank $04. |
| `04:82B5` | `CA 8B` | `04` | `04:8BCA` | `04:8241` | Action $6A selects the adjacent airborne recovery handler. |
| `04:826B` | `30 8B` | `04` | `04:8B30` | `04:8241` | Grounded stop action $20 selects the ground recovery handler. |
| `04:8253` | `DA 84` | `04` | `04:84DA` | `04:8241` | The $08 fall request reaches the ordinary fall handler on dispatch. |
| `04:A8D2` | `D6 A8` | `04` | `04:A8D6` | `04:A8CF` | Phase $00 in the two-entry program-bank command table. |
| `04:A8D4` | `ED A8` | `04` | `04:A8ED` | `04:A8CF` | Phase $02 in the same table, a byte offset of one word. |
| `04:A921` | `5B A9` | `04` | `04:A95B` | `04:A920` | Command path calls the shared airborne gate. |
| `04:A9CC` | `5B A9` | `04` | `04:A95B` | `04:A9CB` | Button path calls the same airborne gate. |
| `04:A98C` | `E3 C9 04` | encoded | `04:C9E3` | `04:A98B` | Long address of the obstruction test after chip consumption. |
| `04:A936` | `BC A7` | `04` | `04:A7BC` | `04:A935` | Command route to the common vertical request. |
| `04:A9DE` | `BC A7` | `04` | `04:A7BC` | `04:A9DD` | Button route to the common vertical request. |
| `04:8C44` | `5A B5` | `04` | `04:B55A` | `04:8C43` | Continuation helper returns the decision in Z. |
| `04:8C59` | `67 B8` | `04` | `04:B867` | `04:8C58` | Wrapper for Y-only integration. |
| `04:B868` | `12 D8 02` | encoded | `02:D812` | `04:B867` | Long address of the Y-only integration routine. |
| `04:8C49` | `C3 A7` | `04` | `04:A7C3` | `04:8C48` | Common exit for contact, input and countdown stops. |
| `04:A7CE` | `00 B9` | `04` | `04:B900` | `04:A7CD` | Action setter used by the airborne stop. |
| `04:8BF7` | `5B A7` | `04` | `04:A75B` | `04:8BF6` | Request ordinary fall on the recovery exit tick. |
| `04:8C00` | `6C B8` | `04` | `04:B86C` | `04:8BFF` | Recovery applies velocity and acceleration through the shared motion wrapper. |
| `04:8C03` | `FB B8` | `04` | `04:B8FB` | `04:8C02` | Recovery animation advances only after a continuing movement tick. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Dispatch the action selected by the input controllers.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Load +$02 as a byte offset. Even values index little-endian words without a shift.
04:8241   8   8   JSR ($824B,X)     ; JSR through $04:824B in the current program bank. This dispatch does not range-check the index.
```

### 04:A8C8

Route the command parser according to its current phase.

```asm
; Source    M   X   Instruction       Interpretation
04:A8C8   8   8   LDA $1F36
04:A8CB   8   8   BNE $04:A85C      ; Bypass the command parser if $1F36 is nonzero.
04:A8CD   8   8   LDX $54           ; Use phase $00 or $02 as a byte offset into two program-bank addresses.
04:A8CF   8   8   JMP ($A8D2,X)     ; Enter first-edge detection or the waiting phase.
```

### 04:A8D6

Arm a directional command from fresh input.

```asm
; Source    M   X   Instruction       Interpretation
04:A8D6   8   8   LDA $3B
04:A8D8   8   8   AND #$0B          ; Keep fresh Up, Left and Right bits only.
04:A8DA   8   8   BEQ $04:A8EC      ; An empty mask leaves the parser idle.
04:A8DC   8   8   CMP #$08
04:A8DE   8   8   BEQ $04:A8E2      ; Preserve Up only if the masked value equals $08. A horizontal diagonal loses Up at the AND below.
04:A8E0   8   8   AND #$03
04:A8E2   8   8   STA $53           ; Remember the first edge for comparison with later fresh presses.
04:A8E4   8   8   LDA #$02
04:A8E6   8   8   STA $54           ; Set waiting phase.
04:A8E8   8   8   LDA #$0C
04:A8EA   8   8   STA $51           ; Initialize the window to twelve accepted parser updates.
04:A8EC   8   8   RTS
```

### 04:A8ED

Match the second edge before decreasing the timer.

```asm
; Source    M   X   Instruction       Interpretation
04:A8ED   8   8   LDA $53
04:A8EF   8   8   BIT $3B           ; Require overlap between stored direction and fresh high input byte. A second edge may include another direction.
04:A8F1   8   8   BEQ $04:A938      ; An unmatched edge takes the countdown path without replacing the stored direction.
04:A8F3   8   8   LDA $02
04:A8F5   8   8   CMP #$02
04:A8F7   8   8   BEQ $04:A8FD
04:A8F9   8   8   CMP #$08
04:A8FB   8   8   BNE $04:A90B      ; Only actions $02 and $08 run the following wall-buffer checks.
04:A8FD   8   8   LDA $2C
04:A8FF   8   8   BMI $04:A907
04:A901   8   8   JSL $04CA52       ; If +$2C bit 7 was clear, test for the alternate contact condition.
04:A905   8   8   BCC $04:A90B      ; Carry clear skips the wall buffer.
04:A907   8   8   LDA #$0A
04:A909   8   8   STA $56           ; Load ten ticks into the separate wall buffer.
04:A90B   8   8   JSR $A93F         ; Try ground admission first.
04:A90E   8   8   BNE $04:A920      ; A nonzero result permits the air gate to run.
04:A910   8   8   LDA $53
04:A912   8   8   AND #$03
04:A914   8   8   BEQ $04:A938      ; An Up-only command cannot become a ground dash.
04:A916   8   8   JSR $A62A         ; Apply facing from horizontal input.
04:A919   8   8   LDA #$40
04:A91B   8   8   TRB $7E           ; Clear button origin for the ground command.
04:A91D   8   8   JMP $A79A         ; Tail-call the ground dash request.
```

### 04:A920

Admit a directional air command.

```asm
; Source    M   X   Instruction       Interpretation
04:A920   8   8   JSR $A95B         ; Air admission returns zero on success.
04:A923   8   8   BNE $04:A938      ; A rejected request consumes a parser tick.
04:A925   8   8   JSR $A62A         ; Update facing from held Left or Right if present.
04:A928   8   8   LDA #$40
04:A92A   8   8   TRB $7E           ; Clear +$7E bit 6. Continuation now uses directional input.
04:A92C   8   8   LDA $53           ; The stored first edge selects vertical versus horizontal motion.
04:A92E   8   8   BIT #$08
04:A930   8   8   BNE $04:A935      ; Up takes the vertical request.
04:A932   8   8   JMP $A7A1         ; Otherwise request the forward air dash.
```

### 04:A935

Forward the Up command.

```asm
; Source    M   X   Instruction       Interpretation
04:A935   8   8   JMP $A7BC         ; Request action $68 without ticking the parser window.
```

### 04:A938

Age a waiting command.

```asm
; Source    M   X   Instruction       Interpretation
04:A938   8   8   DEC $51           ; Decrement only after a failed match or admission.
04:A93A   8   8   BNE $04:A93E
04:A93C   8   8   STZ $54           ; At zero reset the phase, leaving the previous direction byte intact.
04:A93E   8   8   RTS
```

### 04:A95B

Filter airborne dash candidates.

```asm
; Source    M   X   Instruction       Interpretation
04:A95B   8   8   LDA $B6
04:A95D   8   8   BNE $04:A970      ; Reject the nonzero +$B6 player variant.
04:A95F   8   8   LDA $1FD1
04:A962   8   8   BIT #$08          ; Require the boots bit of $1FD1.
04:A964   8   8   BEQ $04:A970
04:A966   8   8   LDA $02
04:A968   8   8   CMP #$06
04:A96A   8   8   BEQ $04:A973      ; Action $06 can proceed to the air-speed test.
04:A96C   8   8   CMP #$08
04:A96E   8   8   BEQ $04:A973      ; Action $08 is the other accepted action.
04:A970   8   8   LDA #$01          ; Return A = 1 and Z clear on rejection.
04:A972   8   8   RTS
```

### 04:A973

Spend the extra dash before probing for an obstruction.

```asm
; Source    M   X   Instruction       Interpretation
04:A973   8   8   REP #$20          ; Temporarily widen A for the stored air-speed comparison. Index registers remain 8-bit.
04:A975  16   8   LDA $5C
04:A977  16   8   CMP #$0375
04:A97A  16   8   SEP #$20
04:A97C   8   8   BNE $04:A98B      ; A value other than $0375 skips the chip charge check. SEP #$20 preserves Z.
04:A97E   8   8   LDA $1FD7
04:A981   8   8   BIT #$80          ; At dash speed require the enhanced boots bit of $1FD7.
04:A983   8   8   BEQ $04:A970
04:A985   8   8   LDA #$01
04:A987   8   8   TRB $C2           ; TRB tests the previous low bit and clears it in the same operation.
04:A989   8   8   BEQ $04:A970      ; Reject if the extra charge was already clear.
04:A98B   8   8   JSL $04C9E3       ; Run the facing-side probe after consuming the charge.
04:A98F   8   8   BCS $04:A970      ; Carry set rejects without restoring the charge.
04:A991   8   8   LDA #$00          ; Return zero on admission.
04:A993   8   8   RTS
```

### 04:A9CB

Select an airborne action for a button request after ground admission failed.

```asm
; Source    M   X   Instruction       Interpretation
04:A9CB   8   8   JSR $A95B         ; Use the same airborne gate as directional commands.
04:A9CE   8   8   BNE $04:A993      ; A rejected request returns via $04:A993.
04:A9D0   8   8   LDA #$40
04:A9D2   8   8   TSB $7E           ; Set button origin for the continuation helper.
04:A9D4   8   8   LDA $37           ; Test held directions, independent of the remembered command edge.
04:A9D6   8   8   BIT #$08
04:A9D8   8   8   BNE $04:A9DD      ; Held Up selects vertical motion even if a horizontal direction is also held.
04:A9DA   8   8   JMP $A7A1         ; Otherwise select the forward dash.
```

### 04:A9DD

Forward the button request.

```asm
; Source    M   X   Instruction       Interpretation
04:A9DD   8   8   JMP $A7BC         ; Join the same vertical entry as the Up command.
```

### 04:A7BC

Request vertical dash.

```asm
; Source    M   X   Instruction       Interpretation
04:A7BC   8   8   SEP #$30          ; Force 8-bit accumulator and index widths.
04:A7BE   8   8   LDA #$68
04:A7C0   8   8   JMP $B900         ; Write action $68 and reset the substate through the common setter.
```

### 04:8C05

Initialize the upward action once.

```asm
; Source    M   X   Instruction       Interpretation
04:8C05   8   8   LDX $03
04:8C07   8   8   BNE $04:8C35      ; Skip all entry writes on a nonzero substate.
04:8C09   8   8   INC $03           ; Mark initialization complete.
04:8C0B   8   8   LDA #$FF
04:8C0D   8   8   STA $1D           ; Set only the high byte of vertical velocity to $FF. An immediate stop preserves the low byte.
04:8C0F   8   8   STZ $75           ; Clear the entry flag at +$75.
04:8C11   8   8   JSR $A68A         ; Select the player sheet. On the +$B6 = 0 route, $04:A6A8 selects $33 or $34.
04:8C14   8   8   LDA #$20
04:8C16   8   8   CLC
04:8C17   8   8   ADC $B2           ; Add the selector offset to the base value $20.
04:8C19   8   8   JSR $B8F4         ; Initialize the animation before reading its flags.
04:8C1C   8   8   LDA #$40
04:8C1E   8   8   STA $55           ; Set +$55 to $40.
04:8C20   8   8   LDA #$20
04:8C22   8   8   STA $52           ; Start the motion countdown at 32.
04:8C24   8   8   REP #$20
04:8C26  16   8   LDA #$0375
04:8C29  16   8   STA $5C           ; Write the air-speed marker $0375, separate from vertical velocity.
04:8C2B  16   8   LDA #$D334
04:8C2E  16   8   STA $31           ; Store $D334 at +$31 as a two-byte value.
04:8C30  16   8   JSR $B658         ; Choose the active collision descriptor. The X path writes $B418 to +$20 and returns with 8-bit A via $04:B668.
```

### 04:8C33

Stop before moving on contact or failed input.

```asm
; Source    M   X   Instruction       Interpretation
04:8C33   8   8   SEP #$20          ; Reassert 8-bit accumulator width for the common update.
04:8C35   8   8   LDA $5E
04:8C37   8   8   BIT $04           ; Test the contact mask against +$04, the fractional X byte.
04:8C39   8   8   BEQ $04:8C3D
04:8C3B   8   8   STZ $2F           ; Clear +$2F only on a nonzero overlap. This test alone does not stop the dash.
04:8C3D   8   8   LDA #$08
04:8C3F   8   8   BIT $5E
04:8C41   8   8   BNE $04:8C48      ; Contact bit $08 requests a stop without consulting controls.
04:8C43   8   8   JSR $B55A         ; Test continuation for the recorded input origin.
04:8C46   8   8   BNE $04:8C4B      ; Z clear reaches vertical integration. Z set falls through to stop.
04:8C48   8   8   JMP $A7C3         ; Common stop used before motion and after timer underflow.
```

### 04:B55A

Distinguish button and directional continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:B55A   8   8   BIT $7E
04:B55C   8   8   BVS $04:B572      ; BIT copies +$7E bit 6 into V. The button path branches to $04:B572.
04:B55E   8   8   LDA #$08
04:B560   8   8   BIT $37           ; For a command, return the Z flag from held Up alone. No opposite-direction rejection is performed.
04:B562   8   8   RTS
```

### 04:B572

Check opposite input for the button path.

```asm
; Source    M   X   Instruction       Interpretation
04:B572   8   8   LDA #$02
04:B574   8   8   BIT $69           ; Read facing from bit 6 of +$69.
04:B576   8   8   BVS $04:B57A      ; Facing right preserves the Left mask $02. Facing left loads the Right mask $01.
04:B578   8   8   LDA #$01
04:B57A   8   8   BIT $37
04:B57C   8   8   BNE $04:B583      ; An opposite horizontal direction forces failure even with Dash held.
04:B57E   8   8   LDA #$80
04:B580   8   8   BIT $36           ; Otherwise return the Z flag from held Dash. Up can be released.
04:B582   8   8   RTS
```

### 04:B583

Reject opposite horizontal input.

```asm
; Source    M   X   Instruction       Interpretation
04:B583   8   8   LDA #$00          ; Set Z by loading zero before returning.
04:B585   8   8   RTS
```

### 04:8C4B

Integrate vertical motion and then test expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:8C4B   8   8   LDA $0F           ; Use the animation flag byte before the animation clock advances.
04:8C4D   8   8   AND #$0F          ; Mask out event and loop bits, then double the nibble to address 16-bit words.
04:8C4F   8   8   ASL A
04:8C50   8   8   TAX
04:8C51   8   8   REP #$20
04:8C53  16   8   LDA $B346,X       ; With DBR = $06, rows 0 through 5 at $06:B346 give $0078 and row 6 gives $0500. No bounds check restricts this to seven rows.
04:8C56  16   8   STA $1C           ; Store native positive-up velocity in units of 1/256 pixel per update.
04:8C58  16   8   JSR $B867         ; Move only Y through the wrapper at $04:B867.
04:8C5B  16   8   SEP #$20
04:8C5D   8   8   DEC $52           ; Decrement after displacement, including the first update.
04:8C5F   8   8   BMI $04:8C48      ; The sign test stops on $00 to $FF. Starting at $20 permits 33 integrations if uninterrupted.
04:8C61   8   8   BIT $0F           ; Read bit 6 of the same flag byte into V.
04:8C63   8   8   BVC $04:8C70      ; Skip both event calls when bit 6 is clear.
04:8C65   8   8   LDA #$0A
04:8C67   8   8   JSL $01802B       ; Request event $0A. This path does not detect a rising edge.
04:8C6B   8   8   LDA #$03
04:8C6D   8   8   JSR $B497         ; Request the associated effect with argument $03.
04:8C70   8   8   JMP $B8FB         ; Advance the animation only on a continuing update.
```

### 04:B867

Bridge to the Y-only integrator.

```asm
; Source    M   X   Instruction       Interpretation
04:B867  16   8   JSL $02D812       ; Long call with A already 16-bit. The callee saves and restores processor flags.
04:B86B  16   8   RTS
```

### 02:D812

Subtract positive upward velocity from the three-byte Y coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:D812  16   8   PHP               ; Save incoming status, including 16-bit A on this call.
02:D813  16   8   REP #$20
02:D815  16   8   LDA $07
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract velocity from the fractional and low integer bytes of Y.
02:D81A  16   8   STA $07           ; Retain the subtraction carry for the high byte.
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; A negative velocity branches to a separate sign-extension path. The reviewed upward table supplies positive values.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; Subtract the borrow from the high position byte.
02:D826   8   8   STA $09
02:D828   8   8   PLP               ; Restore caller widths before the long return.
```

### 02:D829

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
02:D829  16   8   RTL               ; The dash caller supplied 16-bit A and 8-bit indices.
```

### 04:A7C3

Select the stop action using the contact snapshot.

```asm
; Source    M   X   Instruction       Interpretation
04:A7C3   8   8   SEP #$30
04:A7C5   8   8   LDA $5E
04:A7C7   8   8   BIT #$04          ; Check bit $04 of the same contact mask on every stop cause.
04:A7C9   8   8   BNE $04:A7A8      ; Ground contact branches to $04:A7A8, requesting action $20 instead of airborne recovery.
04:A7CB   8   8   LDA #$6A
04:A7CD   8   8   JMP $B900         ; Otherwise request $6A with substate zero. No velocity or image is reset by the setter.
```

### 04:A7A8

Handle a grounded stop.

```asm
; Source    M   X   Instruction       Interpretation
04:A7A8   8   8   SEP #$30
04:A7AA   8   8   LDA #$20
04:A7AC   8   8   JMP $B900         ; Route to the shared setter with action $20.
```

### 04:B900

Change action without executing the new handler here.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Store the requested action.
04:B902   8   8   STZ $03           ; Clear substate so its next dispatch performs entry work.
04:B904   8   8   RTS
```

### 04:8BCA

Initialize airborne recovery once.

```asm
; Source    M   X   Instruction       Interpretation
04:8BCA   8   8   LDX $03
04:8BCC   8   8   BNE $04:8BEC      ; An initialized recovery goes directly to the countdown.
04:8BCE   8   8   INC $03           ; Mark recovery initialized.
04:8BD0   8   8   REP #$20
04:8BD2  16   8   STZ $1A           ; Clear horizontal velocity as a word.
04:8BD4  16   8   STZ $1C           ; Clear vertical velocity as a word.
04:8BD6  16   8   JSR $B645         ; Restore the ordinary collision descriptor. The X path writes $B404 at +$20 and returns with 8-bit A via $04:B655.
```

### 04:8BD9

Count down before testing horizontal steering.

```asm
; Source    M   X   Instruction       Interpretation
04:8BD9   8   8   SEP #$20
04:8BDB   8   8   STZ $1F           ; Zero horizontal acceleration while retaining +$1E for gravity.
04:8BDD   8   8   LDA #$08
04:8BDF   8   8   STA $4E           ; Initialize +$4E to eight.
04:8BE1   8   8   JSR $A68A         ; Select the recovery sheet.
04:8BE4   8   8   LDA #$21
04:8BE6   8   8   CLC
04:8BE7   8   8   ADC $B2           ; Add +$B2 to recovery selector $21.
04:8BE9   8   8   JSR $B8F4         ; Initialize the recovery script.
04:8BEC   8   8   DEC $4E           ; Decrement immediately, including on entry. $04:8BED is the operand of this instruction.
04:8BEE   8   8   BNE $04:8BF9      ; Nonzero remaining time permits the steering test.
04:8BF0   8   8   STZ $4F           ; Both expiry and steering clear +$4F.
04:8BF2   8   8   LDA #$04
04:8BF4   8   8   TSB $87           ; Set the $04 recovery signal in +$87.
04:8BF6   8   8   JMP $A75B         ; Request action $08 before gravity, movement or animation advance.
```

### 04:8BF9

Advance unsteered recovery only.

```asm
; Source    M   X   Instruction       Interpretation
04:8BF9   8   8   LDA $37
04:8BFB   8   8   BIT #$03          ; Mask held Left and Right, excluding Up and Dash.
04:8BFD   8   8   BNE $04:8BF0      ; Either horizontal bit exits through $04:8BF0, even on the entry update.
04:8BFF   8   8   JSR $B86C         ; Apply gravity and movement only on the seven possible continuing updates.
04:8C02   8   8   JMP $B8FB         ; Advance recovery animation after motion.
```

## Sources

- `XSharp/Engine/Players/ArmorAirDashControl.cs`
- `XSharp/Engine/Players/X3ArmorDashData.cs`
- `XSharp.Tests/Fixtures/Armor/x3-air-dash-source.json`
- `XSharp.Tests/Fixtures/Armor/x3-air-dash.csv`
- `docs/parity/command-dash/README.md`
- `docs/parity/command-dash/x3-command-dash.csv`
- `docs/parity/x3-frost-shield/README.md`

## Open questions

- Static decoding and existing captures only. These windows do not exercise simultaneous ceiling and ground contacts, every opposite-direction combination, or every obstruction and charge combination.
- The absolute speed lookup assumes DBR $06 as set at $00:8038..803B. The seven decoded words agree with the existing X3 table. DBR was not traced dynamically across all callers.
- The reason for the fractional X overlap test at $04:8C37 and the broader effects of clearing +$2F remain unresolved. The grounded branch is established statically and needs a dedicated captured example.
- The animation comparison uses ordinary selector offset zero. Alternate weapon selectors, effect-slot allocation, rendering and audio output are outside this review.
