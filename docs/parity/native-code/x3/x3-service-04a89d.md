# X3 — Ladder entry, signed climbing motion and the lethal-contact action

USA X3 bank $04 maps the two requests to different actions. The Up path stores $2A in +$4E before selecting $24. The mount marker uses $2A as the next action. The four-call top-climb counter uses +$4E separately. Top descent enters $2A immediately after a 24-pixel Y adjustment. The top climb uses four fixed two-pixel steps. Normal climbing instead subtracts a signed 8.8 speed from 16.8 Y and doubles it with armor mask $0A. The wall material $3F path writes $80 to the health byte and selects $0C, whose four substates initialize, wait, schedule effects and stop. This is a static review of the pinned LoROM code in banks $04 and $02.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$02 | 1 | Even action offset into $04:824B. The setter also clears the adjacent substate. | `04:823F`, `04:B900` |
| Player direct page $09D8 | +$03 | 1 | Ladder actions latch one on setup. Action $0C instead advances through even offsets 0, 2, 4 and 6. | `04:B902`, `04:9F55`, `04:924B`, `04:925A`, `04:92A9`, `04:933E` |
| Player direct page $09D8 | +$4E | 1 | Mount continuation action $2A in state $24, then an independent count of four moving updates in state $26. | `04:84C1`, `04:9EFA`, `04:9F03`, `04:9F17` |
| Player direct page $09D8 | +$04 | 3 | X position with one low fractional byte and a two-byte integer coordinate. Alignment writes the integer word alone. | `04:9F24`, `04:9F2C` |
| Player direct page $09D8 | +$07 | 3 | Y position in 16.8 format, little-endian. Top alignment and descent write the integer word only. Integration includes the fractional byte. | `04:9EED`, `04:9F42`, `02:D815`, `02:D81A`, `02:D826`, `02:D82E` |
| Player direct page $09D8 | +$1C | 2 | Signed 8.8 velocity subtracted from Y. Positive means upward. Armor doubles the selected normal climb speed only. | `04:9EF2`, `04:9FA8`, `04:9FB9`, `02:D818` |
| Player direct page $09D8 | +$50 | 1 | Signed pose countdown. Negative permits normal ladder movement. Zero decrements to $FF and starts the supplied selector. | `04:9FF8`, `04:9FFA`, `04:A617`, `04:A61B`, `04:A61F` |
| Player direct page $09D8 | +$27 | 1 | Health at $09FF. The special contact writes $80, clearing all seven amount bits. | `04:A861` |
| Player direct page $09D8 | +$8B | 1 | Action $0C timer, initially 30 then 160 handler calls. Repeated burst requests use the low five bits before decrement. | `04:927C`, `04:92A3`, `04:92E3`, `04:9326`, `04:932C`, `04:9338` |
| Player direct page $09D8 | +$4F | 1 | First palette-step delay 60 calls, then three calls between steps. | `04:92DF`, `04:931B`, `04:9321` |
| Global work RAM | $1F25 | 7 | Seven consecutive flags set to one during setup and cleared on transition to substate four. | `04:9265`, `04:9268`, `04:926B`, `04:9270`, `04:92C8`, `04:92DA` |
| Effect pool $1818 | +$0A | 2 | Type and subtype bytes in each $20-byte record. Type $0E uses the loop index plus a scratch base of zero or eight. | `04:92FC`, `04:9304`, `04:9332`, `02:D865` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8271` | `DD 9E` | `04` | `04:9EDD` | `04:8241` | Action $26 climbs over the ladder top. |
| `04:8273` | `1C 9F` | `04` | `04:9F1C` | `04:8241` | Action $28 descends from the top. |
| `04:8275` | `51 9F` | `04` | `04:9F51` | `04:8241` | Action $2A performs ordinary ladder control. |
| `04:84C4` | `9D A8` | `04` | `04:A89D` | `04:84C3` | A successful Up probe tails into the mount request. |
| `04:A8AA` | `00 B9` | `04` | `04:B900` | `04:A8A9` | The mount request uses the shared action setter. |
| `04:9F47` | `BA A8` | `04` | `04:A8BA` | `04:9F46` | Top descent requests ordinary climbing. |
| `04:9F4A` | `51 9F` | `04` | `04:9F51` | `04:9F49` | Immediate entry after top descent, distinct from the return after mounting. |
| `04:9FDB` | `AC A8` | `04` | `04:A8AC` | `04:9FDA` | Up at a ladder top selects the $26 request. |
| `04:9F1A` | `67 B8` | `04` | `04:B867` | `04:9F19` | Top climbing integrates signed vertical speed. |
| `04:A001` | `67 B8` | `04` | `04:B867` | `04:A000` | Ordinary climbing reaches the same integrator conditionally. |
| `04:A006` | `17 A6` | `04` | `04:A617` | `04:A005` | Shared timer receives the normal ladder selector. |
| `04:B868` | `12 D8 02` | encoded | `02:D812` | `04:B867` | Long address of the vertical subtraction helper. |
| `04:8920` | `5D A8` | `04` | `04:A85D` | `04:891F` | Wall-contact request after the player gate. |
| `04:8A0F` | `5D A8` | `04` | `04:A85D` | `04:8A0E` | Second wall-contact request. |
| `04:A86A` | `00 B9` | `04` | `04:B900` | `04:A869` | Commit action $0C and clear its substate. |
| `04:8257` | `4B 92` | `04` | `04:924B` | `04:8241` | Action $0C reaches the nested dispatch. |
| `04:9250` | `58 92` | `04` | `04:9258` | `04:924D` | Substate $00 sets the initial timer. |
| `04:9252` | `99 92` | `04` | `04:9299` | `04:924D` | Substate $02 waits and starts the first burst. |
| `04:9254` | `1B 93` | `04` | `04:931B` | `04:924D` | Substate $04 schedules the later groups. |
| `04:9256` | `52 93` | `04` | `04:9352` | `04:924D` | Substate $06 is the terminal RTS. |
| `04:9336` | `E8 92` | `04` | `04:92E8` | `04:9335` | Repeated groups enter the same routine as the initial fall-through. |
| `04:92F2` | `59 D8 02` | encoded | `02:D859` | `04:92F1` | Long call to search the $20-byte effect pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8002

Establish byte accumulator and indexes and install the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
04:8002   8   8   SEP #$30          ; SEP fixes the operand widths before player processing.
04:8004   8   8   PEA $09D8         ; Push the player base as a word.
04:8007   8   8   PLD               ; D now points to $09D8.
```

### 04:823F

Dispatch a player action by its even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Load the action after pending transitions, using an eight-bit index.
04:8241   8   8   JSR ($824B,X)     ; Read a word in program bank $04. The dispatch itself has no bounds check.
```

### 04:84BF

Commit the successful Up probe on the airborne path.

```asm
; Source    M   X   Instruction       Interpretation
04:84BF   8   8   LDA #$2A          ; Use the action offset $2A for ordinary climbing.
04:84C1   8   8   STA $4E           ; The mount reads this as a continuation at $04:9ED3. The separate top climb later uses the same byte as a counter.
04:84C3   8   8   JMP $A89D         ; Transfer to the action $24 request.
```

### 04:A89D

Clear two words and select the mount action.

```asm
; Source    M   X   Instruction       Interpretation
04:A89D   8   8   SEP #$30          ; Normalize to byte operations.
04:A89F   8   8   STZ $A7           ; Clear both bytes at +$A7 and +$A8.
04:A8A1   8   8   STZ $A8
04:A8A3   8   8   STZ $B4           ; Clear both bytes at +$B4 and +$B5.
04:A8A5   8   8   STZ $B5
04:A8A7   8   8   LDA #$24
04:A8A9   8   8   JMP $B900         ; Pass action $24 to the common state setter.
```

### 04:A8AC

Request the top climb.

```asm
; Source    M   X   Instruction       Interpretation
04:A8AC   8   8   SEP #$30
04:A8AE   8   8   LDA #$26
04:A8B0   8   8   JMP $B900         ; Enter action $26 with a fresh substate.
```

### 04:A8B3

Request a descent from the top.

```asm
; Source    M   X   Instruction       Interpretation
04:A8B3   8   8   SEP #$30
04:A8B5   8   8   LDA #$28
04:A8B7   8   8   JMP $B900         ; Enter action $28 with a fresh substate.
```

### 04:A8BA

Request regular climbing.

```asm
; Source    M   X   Instruction       Interpretation
04:A8BA   8   8   SEP #$30
04:A8BC   8   8   LDA #$2A
04:A8BE   8   8   JMP $B900         ; Select action $2A and reset the substate.
```

### 04:B900

Store the requested action without invoking its handler.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Use the supplied byte as the action table offset.
04:B902   8   8   STZ $03           ; Clear the substate even when the requested action equals the old one.
04:B904   8   8   RTS
```

### 04:9EDD

Action $26 aligns Y and runs a four-update climb before waiting for the marker.

```asm
; Source    M   X   Instruction       Interpretation
04:9EDD   8   8   LDX $03
04:9EDF   8   8   BNE $04:9F01      ; A nonzero latch skips the initial alignment.
04:9EE1   8   8   INC $03           ; Mark setup complete.
04:9EE3   8   8   REP #$21          ; Use word A and clear carry.
04:9EE5  16   8   LDA $08
04:9EE7  16   8   AND #$FFF0        ; Round integer Y down to the cell edge.
04:9EEA  16   8   ADC #$FFF9        ; Add signed -7.
04:9EED  16   8   STA $08           ; Only the integer portion of Y changes here.
04:9EEF  16   8   LDA #$0200
04:9EF2  16   8   STA $1C           ; Write positive $0200, which the vertical integrator subtracts from Y.
04:9EF4  16   8   SEP #$20
04:9EF6   8   8   STZ $50           ; Clear the shot pose timer.
04:9EF8   8   8   LDA #$04
04:9EFA   8   8   STA $4E           ; Reuse +$4E as a four-call movement counter.
04:9EFC   8   8   LDA #$77
04:9EFE   8   8   JSR $B8F4         ; Initialize selector $77.
04:9F01   8   8   LDA $4E
04:9F03   8   8   BNE $04:9F17      ; Any nonzero pre-decrement count still runs the movement path.
04:9F05   8   8   STZ $1C           ; Zero both velocity bytes after the fourth movement call.
04:9F07   8   8   STZ $1D
04:9F09   8   8   LDA $0F
04:9F0B   8   8   BPL $04:9F12      ; Keep animating until the high marker bit is set.
04:9F0D   8   8   STZ $64           ; Release the ladder latch.
04:9F0F   8   8   JMP $A6EA         ; Return through the idle setter.
```

### 04:9F12

Wait for the top-climb marker.

```asm
; Source    M   X   Instruction       Interpretation
04:9F12   8   8   LDA #$77
04:9F14   8   8   JMP $A617         ; Use the pose timer for selector $77.
```

### 04:9F17

Move before the top-climb wait.

```asm
; Source    M   X   Instruction       Interpretation
04:9F17   8   8   DEC $4E           ; Decrement even on the first call, including a transition from one to zero.
04:9F19   8   8   JMP $B867         ; Subtract $0200 from Y on this path. Four calls move up eight pixels.
```

### 04:9F1C

Action $28 re-centers X and enters regular climbing on the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
04:9F1C   8   8   LDX $03
04:9F1E   8   8   BNE $04:9F37      ; Skip alignment after initialization.
04:9F20   8   8   INC $03           ; Latch the substate.
04:9F22   8   8   REP #$21          ; Clear carry before word arithmetic.
04:9F24  16   8   LDA $05
04:9F26  16   8   AND #$FFF0
04:9F29  16   8   ADC #$0008
04:9F2C  16   8   STA $05           ; Write the 16-pixel cell center without changing fractional X.
04:9F2E  16   8   SEP #$20
04:9F30   8   8   STZ $50           ; Clear the shot pose timer.
04:9F32   8   8   LDA #$78
04:9F34   8   8   JSR $B8F4         ; Initialize selector $78.
04:9F37   8   8   LDA $0F
04:9F39   8   8   BPL $04:9F4C      ; A clear marker continues this selector.
04:9F3B   8   8   REP #$21          ; Clear carry and widen A.
04:9F3D  16   8   LDA $08
04:9F3F  16   8   ADC #$0018
04:9F42  16   8   STA $08           ; Move integer Y down by $18, retaining fractional Y.
04:9F44  16   8   SEP #$20
04:9F46   8   8   JSR $A8BA         ; Install action $2A and reset +$03.
04:9F49   8   8   JMP $9F51         ; Continue directly into the new handler in this same call.
```

### 04:9F4C

Advance the top descent.

```asm
; Source    M   X   Instruction       Interpretation
04:9F4C   8   8   LDA #$78
04:9F4E   8   8   JMP $A617         ; Continue selector $78 through the common pose timer.
```

### 04:9F51

Action $2A initializes, tests for a shot, then computes signed ladder velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:9F51   8   8   LDX $03
04:9F53   8   8   BNE $04:9F6D      ; Only a zero substate runs entry setup.
04:9F55   8   8   INC $03           ; Set the local latch to one.
04:9F57   8   8   INC $64           ; Increment the ladder flag.
04:9F59   8   8   STZ $5E           ; Clear the combined contact byte and both component bytes.
04:9F5B   8   8   STZ $2B
04:9F5D   8   8   STZ $2C
04:9F5F   8   8   JSR $AF67         ; Load the movement record for this action.
04:9F62   8   8   JSR $B905         ; Reset the stored horizontal speed to $0178.
04:9F65   8   8   LDA #$29
04:9F67   8   8   CLC
04:9F68   8   8   ADC $6F
04:9F6A   8   8   JSR $B8F4         ; Start the selector formed by $29 plus the pose offset.
04:9F6D   8   8   LDA $59
04:9F6F   8   8   BNE $04:9F77      ; A queued request enters the firing path immediately.
04:9F71   8   8   LDA $3B
04:9F73   8   8   BIT #$40
04:9F75   8   8   BEQ $04:9F7F      ; With no request and no new Shot press, skip firing.
04:9F77   8   8   JSR $A62A         ; Resolve horizontal facing before firing.
04:9F7A   8   8   LDA #$29
04:9F7C   8   8   JSR $A407         ; Use the launch routine with ladder selector $29. Its exits restore byte indexes.
04:9F7F   8   8   STZ $1C           ; Clear both bytes of vertical speed before any input tests.
04:9F81   8   8   STZ $1D
04:9F83   8   8   LDA $37
04:9F85   8   8   BIT #$08
04:9F87   8   8   BEQ $04:9F96      ; Without Up bypass the upper probe.
04:9F89   8   8   STZ $29           ; Center the probe horizontally.
04:9F8B   8   8   LDA #$EA
04:9F8D   8   8   STA $2A           ; Use signed vertical offset -22.
04:9F8F   8   8   JSR $B5AD         ; Sample the material above the player.
04:9F92   8   8   CMP #$33
04:9F94   8   8   BCS $04:9FAC      ; An unsigned result of $33 or greater leaves speed zero and skips direction selection.
04:9F96   8   8   REP #$10          ; Only X and Y widen for loading a signed speed.
04:9F98   8  16   LDX #$FE88        ; Default to -$0178, which moves downward under subtraction.
04:9F9B   8  16   LDA $37
04:9F9D   8  16   BIT #$0C
04:9F9F   8  16   BEQ $04:9FAA      ; No vertical input keeps the cleared word.
04:9FA1   8  16   BIT #$04
04:9FA3   8  16   BNE $04:9FA8      ; Down prevails over Up when both reach this check.
04:9FA5   8  16   LDX #$0178        ; Up alone selects +$0178.
04:9FA8   8  16   STX $1C           ; Write the selected 16-bit speed.
04:9FAA   8  16   SEP #$10          ; Restore byte indexes on all paths through the direction test.
04:9FAC   8   8   REP #$20          ; Widen only the accumulator to test armor and double the word.
04:9FAE  16   8   LDA $1FD1
04:9FB1  16   8   AND #$000A
04:9FB4  16   8   CMP #$000A
04:9FB7  16   8   BNE $04:9FBB      ; Missing either arms or boots skips the multiplier.
04:9FB9  16   8   ASL $1C           ; Double the signed 8.8 speed to magnitude $02F0.
04:9FBB  16   8   SEP #$20          ; Return to byte A.
04:9FBD   8   8   LDA $B6
04:9FBF   8   8   BEQ $04:9FC7      ; A zero character byte selects vertical offset zero.
04:9FC1   8   8   LDA #$04
04:9FC3   8   8   STA $2A           ; The other character uses +4.
04:9FC5   8   8   BRA $04:9FC9      ; Join the terrain check.
```

### 04:9FC7

Check for loss of support and an upward exit at the ladder top.

```asm
; Source    M   X   Instruction       Interpretation
04:9FC7   8   8   STZ $2A           ; Zero the vertical offset for the first character.
04:9FC9   8   8   JSR $B5AD         ; Read the material with the current probe offsets.
04:9FCC   8   8   CMP #$00
04:9FCE   8   8   BEQ $04:9FE3      ; A zero result drops the player regardless of Jump.
04:9FD0   8   8   CMP #$13
04:9FD2   8   8   BNE $04:9FDD      ; A non-top material still permits a jump release.
04:9FD4   8   8   LDA $37
04:9FD6   8   8   BIT #$08
04:9FD8   8   8   BEQ $04:9FDD      ; A top without Up also goes to the jump test.
04:9FDA   8   8   JMP $A8AC         ; Top material $13 with Up requests the climb before testing Jump.
```

### 04:9FDD

Check a fresh Jump or a lost ladder.

```asm
; Source    M   X   Instruction       Interpretation
04:9FDD   8   8   LDA $3B
04:9FDF   8   8   BIT #$80
04:9FE1   8   8   BEQ $04:9FE8      ; No jump edge proceeds to the lower probe.
04:9FE3   8   8   STZ $64           ; Release the ladder flag.
04:9FE5   8   8   JMP $A75B         ; Request falling action $08.
```

### 04:9FE8

Check the lower material.

```asm
; Source    M   X   Instruction       Interpretation
04:9FE8   8   8   LDA #$10
04:9FEA   8   8   STA $2A           ; Set the vertical offset to +16 pixels.
04:9FEC   8   8   JSR $B5AD         ; Sample below the current position.
04:9FEF   8   8   CMP #$3B
04:9FF1   8   8   BNE $04:9FF8      ; Other materials keep ladder control.
04:9FF3   8   8   STZ $64           ; Material $3B clears the ladder flag.
04:9FF5   8   8   JMP $A6EA         ; Switch to idle.
```

### 04:9FF8

Gate motion separately from stored speed.

```asm
; Source    M   X   Instruction       Interpretation
04:9FF8   8   8   LDA $50
04:9FFA   8   8   BPL $04:A003      ; A nonnegative pose timer skips integration but still reaches the animation helper.
04:9FFC   8   8   LDA $1D
04:9FFE   8   8   BEQ $04:A008      ; When the timer is negative, a zero velocity high byte returns immediately.
04:A000   8   8   JSR $B867         ; Integrate only on the moving path.
04:A003   8   8   LDA #$79
04:A005   8   8   JMP $A617         ; Pass selector $79 to the pose timer.
```

### 04:A008

Return without advancing the ladder pose.

```asm
; Source    M   X   Instruction       Interpretation
04:A008   8   8   RTS               ; This exit leaves both the position and animation clock unchanged in this handler.
```

### 04:A617

Apply the firing timer shared by all four ladder selectors.

```asm
; Source    M   X   Instruction       Interpretation
04:A617   8   8   LDX $50
04:A619   8   8   BMI $04:A627      ; An already negative timer advances the current selector.
04:A61B   8   8   DEC $50           ; Decrement only a nonnegative timer.
04:A61D   8   8   BPL $04:A627      ; A remaining nonnegative value still advances the current animation.
04:A61F   8   8   JSR $B8F4         ; The transition from zero to $FF instead starts the supplied selector.
04:A622   8   8   LDA #$50
04:A624   8   8   STA $6F           ; Reset the selector offset to $50.
04:A626   8   8   RTS
```

### 04:A627

Continue the current animation.

```asm
; Source    M   X   Instruction       Interpretation
04:A627   8   8   JMP $B8FB         ; Tail-call the advance wrapper.
```

### 04:B867

Call the signed vertical integrator.

```asm
; Source    M   X   Instruction       Interpretation
04:B867   8   8   JSL $02D812       ; Both ladder calls enter with M8 and X8. The vertical dash call at $04:8C58 enters with M16 and X8. PHP and PLP in $02:D812 restore the calling path's own widths.
04:B86B   8   8   RTS
```

### 02:D812

Subtract 8.8 velocity from the low word of the 16.8 vertical position, then propagate the borrow.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP               ; Save caller status including operand widths.
02:D813   8   8   REP #$20          ; Select a 16-bit accumulator.
02:D815  16   8   LDA $07
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract speed from the fraction and low integer byte together.
02:D81A  16   8   STA $07           ; Write the low 16 bits of position Y.
02:D81C  16   8   SEP #$20          ; Select byte A while retaining the borrow flag.
02:D81E   8   8   BIT $1D           ; Read the velocity sign without changing carry.
02:D820   8   8   BMI $02:D82A      ; A negative speed needs a sign-extension byte of $FF.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; Subtract a zero extension plus any borrow from the high coordinate byte.
02:D826   8   8   STA $09           ; Store the resulting high byte.
02:D828   8   8   PLP               ; Restore the byte-width caller status.
```

### 02:D829

Nonnegative speed return.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Return to $04:B86B with caller widths restored.
```

### 02:D82A

Complete the high byte for negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract the signed extension and outstanding borrow.
02:D82E   8   8   STA $09           ; Update the high integer byte.
02:D830   8   8   PLP               ; Restore caller status.
```

### 02:D831

Negative speed return.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Return to the same bank $04 wrapper.
```

### 04:8905

One wall-contact route identifies material $3F.

```asm
; Source    M   X   Instruction       Interpretation
04:8905   8   8   CMP #$3F
04:8907   8   8   BEQ $04:891B      ; A match reaches the extra player gate at $891B.
```

### 04:891B

Test the wall-contact gate.

```asm
; Source    M   X   Instruction       Interpretation
04:891B   8   8   LDA $8A
04:891D   8   8   BNE $04:890B      ; A nonzero player +$8A routes to the ordinary kick instead.
04:891F   8   8   JMP $A85D         ; Otherwise select the lethal-contact request.
```

### 04:8A0A

A separate wall path uses the same material comparison.

```asm
; Source    M   X   Instruction       Interpretation
04:8A0A   8   8   CMP #$3F
04:8A0C   8   8   BNE $04:8A11      ; Continue normal movement for a different material.
04:8A0E   8   8   JMP $A85D         ; The $3F match also reaches the lethal request.
```

### 04:A85D

Force the zero-health action.

```asm
; Source    M   X   Instruction       Interpretation
04:A85D   8   8   SEP #$30          ; Normalize accumulator and indexes to byte width.
04:A85F   8   8   LDA #$80
04:A861   8   8   STA $27           ; Set the health byte to $80, leaving the low seven HP bits at zero.
04:A863   8   8   STA $30           ; Also write $80 to +$30.
04:A865   8   8   STZ $6C           ; Clear +$6C.
04:A867   8   8   LDA #$0C
04:A869   8   8   JMP $B900         ; Select action $0C via the same state setter used by ladders.
```

### 04:924B

Action $0C uses a nested four-entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:924B   8   8   LDX $03           ; Load the substate as the byte index.
04:924D   8   8   JMP ($9250,X)     ; Offsets 0, 2, 4 and 6 index bank $04 words. The dispatch has no bounds check.
```

### 04:9258

Substate zero initializes a 30-call wait.

```asm
; Source    M   X   Instruction       Interpretation
04:9258   8   8   LDA #$02
04:925A   8   8   STA $03           ; Select the first timed substate.
04:925C   8   8   STA $0E           ; Write $02 to the display byte before the later $1E store.
04:925E   8   8   INC $6E           ; Increment the player control gate.
04:9260   8   8   REP #$20          ; Use three word writes to set six consecutive bytes to one.
04:9262  16   8   LDA #$0101
04:9265  16   8   STA $1F25         ; Begin the global flag span at $1F25.
04:9268  16   8   STA $1F27
04:926B  16   8   STA $1F29
04:926E  16   8   SEP #$20          ; Narrow A to write the seventh byte without touching $1F2C.
04:9270   8   8   STA $1F2B         ; Complete the span at $1F2B.
04:9273   8   8   JSR $B6D6         ; Refresh the player palette. The shared exit at $04:B71A selects byte A and indexes.
04:9276   8   8   STZ $6B           ; Clear the two player counters at +$6B and +$58.
04:9278   8   8   STZ $58
04:927A   8   8   LDA #$1E
04:927C   8   8   STA $8B           ; Seed +$8B with $1E and copy the same value to +$64 and +$0E.
04:927E   8   8   STA $64
04:9280   8   8   STA $0E
04:9282   8   8   LDA $B6
04:9284   8   8   BNE $04:9290      ; A nonzero character selects the alternate pose path.
04:9286   8   8   JSR $A63C         ; Select standard pose data.
04:9289   8   8   LDA #$7A
04:928B   8   8   JSR $B8F4         ; Start selector $7A.
04:928E   8   8   BRA $04:9298      ; Return without decrementing +$8B.
```

### 04:9290

Initialize the alternate character pose.

```asm
; Source    M   X   Instruction       Interpretation
04:9290   8   8   JSR $A68A         ; Use the alternate pose service.
04:9293   8   8   LDA #$1D
04:9295   8   8   JSR $B8F4         ; Start selector $1D.
04:9298   8   8   RTS               ; Shared return for setup and the first countdown.
```

### 04:9299

Substate two expires into the longer effect schedule.

```asm
; Source    M   X   Instruction       Interpretation
04:9299   8   8   LDA $8B
04:929B   8   8   CMP #$02
04:929D   8   8   BNE $04:92A3      ; Only a pre-decrement count of two changes the attribute mask.
04:929F   8   8   LDA #$0E
04:92A1   8   8   TRB $11           ; Clear bits $0E of +$11.
04:92A3   8   8   DEC $8B           ; Decrement the first countdown.
04:92A5   8   8   BNE $04:9298      ; Wait until zero.
04:92A7   8   8   LDA #$04
04:92A9   8   8   STA $03           ; Advance to substate four.
04:92AB   8   8   LDA $B6
04:92AD   8   8   BNE $04:92C2      ; Skip the first character's cleanup for the alternate character.
04:92AF   8   8   LDY #$04
04:92B1   8   8   JSL $00872F       ; Submit a CPU-side transfer request. The shared exit at $00:8799 restores both byte widths.
04:92B5   8   8   STZ $19           ; Clear the local display bytes.
04:92B7   8   8   STZ $0E
04:92B9   8   8   STZ $0AE8         ; Clear the three $20-spaced records at $0AE8, $0B08 and $0B28.
04:92BC   8   8   STZ $0B08
04:92BF   8   8   STZ $0B28
04:92C2   8   8   LDA #$0F
04:92C4   8   8   JSL $01802B       ; Call the shared command producer, which preserves status.
04:92C8   8   8   STZ $1F25         ; Clear the seven flags set in substate zero.
04:92CB   8   8   STZ $1F26
04:92CE   8   8   STZ $1F27
04:92D1   8   8   STZ $1F28
04:92D4   8   8   STZ $1F29
04:92D7   8   8   STZ $1F2A
04:92DA   8   8   STZ $1F2B
04:92DD   8   8   LDA #$3C
04:92DF   8   8   STA $4F           ; Set the first palette-step delay to 60 calls.
04:92E1   8   8   LDA #$A0
04:92E3   8   8   STA $8B           ; Set the second countdown to 160 calls.
04:92E5   8   8   STZ $0000         ; Select burst index base zero and fall through to the allocator.
```

### 04:92E8

Allocate at most eight effect records per burst, reusing the same code for subsequent groups.

```asm
; Source    M   X   Instruction       Interpretation
04:92E8   8   8   REP #$10          ; Keep A byte-sized and widen indexes for the slot address and loop count.
04:92EA   8  16   LDA $B6
04:92EC   8  16   BNE $04:9318      ; Only character zero attempts allocations.
04:92EE   8  16   LDY #$0007        ; Count from seven down through zero.
04:92F1   8  16   JSL $02D859       ; Find an empty $20-byte slot. The helper returns M8 and X16 on both paths.
04:92F5   8  16   BNE $04:9318      ; Abort this burst immediately on exhaustion.
04:92F7   8  16   INC $0000,X       ; Mark the slot active.
04:92FA   8  16   LDA #$0E
04:92FC   8  16   STA $000A,X       ; Assign actor type $0E.
04:92FF   8  16   TYA
04:9300   8  16   CLC
04:9301   8  16   ADC $0000         ; Add the current burst base to the descending index.
04:9304   8  16   STA $000B,X       ; Store the subtype. The first group ranges from seven to zero and later groups from fifteen to eight.
04:9307   8  16   REP #$20          ; Widen A for integer coordinate copies.
04:9309  16  16   LDA $05
04:930B  16  16   STA $0005,X       ; Copy the player's integer X only.
04:930E  16  16   LDA $08
04:9310  16  16   STA $0008,X       ; Copy the player's integer Y only.
04:9313  16  16   SEP #$20          ; Return to byte A before the next allocation.
04:9315   8  16   DEY
04:9316   8  16   BPL $04:92F1      ; Continue until the signed index becomes negative.
04:9318   8  16   SEP #$10          ; Restore byte indexes before returning.
04:931A   8   8   RTS
```

### 04:931B

Substate four schedules palette steps and repeated bursts. Substate six shares the final return.

```asm
; Source    M   X   Instruction       Interpretation
04:931B   8   8   DEC $4F
04:931D   8   8   BNE $04:9326      ; A nonzero palette delay skips this step.
04:931F   8   8   LDA #$03
04:9321   8   8   STA $4F           ; The first delay of 60 becomes a repeating delay of three.
04:9323   8   8   JSR $B4C0         ; Increment the bounded palette components. The service restores byte widths at $04:B508.
04:9326   8   8   LDA $8B
04:9328   8   8   CMP #$01
04:932A   8   8   BCC $04:9338      ; A zero countdown never schedules a burst.
04:932C   8   8   AND #$1F          ; Mask the pre-decrement counter modulo 32.
04:932E   8   8   BNE $04:9338      ; Only positive multiples of 32 qualify, including the initial $A0.
04:9330   8   8   LDA #$08
04:9332   8   8   STA $0000         ; Use index base eight for all repeated groups.
04:9335   8   8   JSR $92E8         ; Try the same allocation loop at $A0, $80, $60, $40 and $20.
04:9338   8   8   DEC $8B           ; Decrement after checking for a group.
04:933A   8   8   BNE $04:9352      ; Return early while time remains.
04:933C   8   8   LDA #$06
04:933E   8   8   STA $03           ; Advance to the terminal offset six.
04:9340   8   8   LDA #$80
04:9342   8   8   INC $1F1C         ; Increment the global completion byte.
04:9345   8   8   LDY $B6
04:9347   8   8   BEQ $04:934C      ; Only the alternate character sets its high bit explicitly.
04:9349   8   8   TSB $1F1C         ; OR in bit 7.
04:934C   8   8   STZ $1F1F         ; Clear the two trailing global bytes at $1F1F and $1F20.
04:934F   8   8   STZ $1F20
04:9352   8   8   RTS               ; Substate six enters this RTS directly.
```

### 02:D859

Scan the effect pool in $20-byte steps with word indexes.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Widen both A and indexes for the search.
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A zero header word selects the free return at $02:D8C1.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance one record.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; The exclusive end is $1D18, for 40 candidate records.
02:D86C  16  16   BCC $02:D85E      ; Continue below that unsigned address.
02:D86E  16  16   SEP #$20          ; Keep the slot index wide and return a byte result.
02:D870   8  16   LDA #$01          ; A nonzero result signals exhaustion.
02:D872   8  16   RTL
```

### 02:D8C1

Return the selected effect slot in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z, retaining the 16-bit slot index.
02:D8C3   8  16   RTL
```

## Sources

- `docs/parity/x3-presentation-checks.md`
- `docs/parity/player-armor-source.json`
- `docs/development/player-armors.md`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`

## Open questions

- The analysis counts calls to the selected state. It does not identify a one-to-one mapping to video frames, actual allocation success or the external consumer that leaves action $0C.
- Player.cs models the mount timer and the four top-climb steps separately. Its original-timing comments cite X2. No X3 playback comparison was run for fractional positions, simultaneous Up and Down, shot locks or marker timing.
- The normal wall-contact callers gate the lethal action. This note does not claim every $3F material contact kills the player. The actor type $0E behavior and the meaning of each global latch remain outside this review.
