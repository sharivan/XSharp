# X3 — Forward air dash, recovery and ordinary jump release

X3 changes from jump or fall to $54 on an accepted horizontal request. A forward command checks held facing direction. A button dash rejects the opposite direction and tests held Dash. Contact and input checks precede X movement, but timer underflow follows it. The stop helper selects $20 on contact bit $04 and $56 otherwise. Existing BSNES fixture horizontal steps 14 through 30 show seventeen X advances of 885 subpixels with Y fixed, including the last step into $56. In release steps 17 and 18, letting go of Dash leaves the timer at 12, Y speed at -45 and both coordinates unchanged. The next seven steps change only Y and step 26 switches to fall without motion. XSharp's split between Motion and Velocity models this distinction. Ordinary Jump release instead runs fall inline. In neons.csv, X3 trigger 205 frames 252 and 253 switch from $06.02 with VY +659 to $08.02 with VY -64 and displacements X +376 and Y +64. The ordinary fall entry reloads speed before gravity. Post-dash recovery sets +$87 bit 2, causing the next fall entry to skip that reload.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$02 | 1 | Even byte offset into the state dispatch table. This trace follows $06 jump, $08 fall, $54 horizontal air dash and $56 recovery. | `04:823F` |
| Player direct page ($09D8) | +$03 | 1 | Substate. Zero admits setup. Dash and recovery increment it once on entry. | `04:8AB6`, `04:8ABA`, `04:8B7A`, `04:8B7E`, `04:845C`, `04:8469`, `04:84DA`, `04:84E8` |
| Player direct page ($09D8) | +$04 | 3 | 24-bit X position with low fractional byte, in 1/256 pixel units. Dash checks that same low byte against contact before deciding whether to clear +$2F. | `04:8AF2`, `02:D791`, `02:D795`, `02:D7A2` |
| Player direct page ($09D8) | +$07 | 3 | 24-bit screen Y position, low fractional byte first. Positive native VY decreases this value. | `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Player direct page ($09D8) | +$1A | 2 | Signed 8.8 horizontal speed. $0375 right or $FC8B left. Cleared when airborne recovery begins. | `04:8AE9`, `04:8B82`, `04:8497`, `04:858C`, `04:AFBA` |
| Player direct page ($09D8) | +$1C | 2 | Signed 8.8 vertical speed, positive upward. Horizontal entry sets the high byte to $FF and retains the low byte. Recovery clears both bytes. | `04:8ABE`, `04:8B84`, `04:84A0`, `04:8593`, `04:8597`, `02:D701`, `02:D707` |
| Player direct page ($09D8) | +$1E | 2 | Pair of unsigned acceleration bytes. +$1E subtracts $40 from Y speed. +$1F subtracts zero from X speed in recovery. | `04:8B8B`, `04:8B8F`, `04:849B`, `04:8588`, `02:D6FC`, `02:D70A` |
| Player direct page ($09D8) | +$2F | 1 | Auxiliary latch. Active dash clears it if contact AND fractional X is nonzero. The fall request at $04:A75B writes $08. | `04:8AF6` |
| Player direct page ($09D8) | +$37 | 1 | High byte of held input. Bits 0 and 1 are Right and Left. Either ends recovery. Bit 7 keeps an ordinary jump active until the sign or contact check exits. | `04:B56F`, `04:8BBC`, `04:84AA` |
| Player direct page ($09D8) | +$3B | 1 | High byte of fresh input. Bit 7 gates the new Jump checks in fall. Bit 6 participates in the action checks. | `04:8AFC`, `04:8BA4`, `04:8483`, `04:8523` |
| Player direct page ($09D8) | +$4E | 1 | Recovery countdown in player updates, predecremented from eight. The ladder mount instead uses this byte for continuation action $2A. | `04:8B93`, `04:8BAF`, `04:85AE` |
| Player direct page ($09D8) | +$52 | 1 | Remaining horizontal dash counter, initialized to $10 and decremented after motion. The negative result triggers exit. | `04:8AD9`, `04:8B1E` |
| Player direct page ($09D8) | +$5C | 2 | Positive air-speed magnitude, in 1/256 pixel units per update. | `04:8AE0`, `04:AFB0` |
| Player direct page ($09D8) | +$5E | 1 | Contact bits. $01 right, $02 left, $04 floor and $08 ceiling. Facing-side contact cancels dash motion. Floor contact changes stop routing. | `04:8AF0`, `04:8B0F`, `04:A7B1`, `04:848E`, `04:8517` |
| Player direct page ($09D8) | +$5F | 2 | Default fall-speed comparison word $FA80, or -1408 in 1/256 pixel units. Applied before gravity. It is not an invariant lower bound on the post-step velocity. | `04:8193`, `04:8591`, `04:8595`, `04:8597` |
| Player direct page ($09D8) | +$69 | 1 | Facing flag. Bit 6 set means right. The wide BIT at +$68 reads this in the high byte. | `04:8AE2`, `04:8B09`, `04:B569`, `04:AFB2` |
| Player direct page ($09D8) | +$79 | 2 | Extra signed 8.8 X displacement applied after normal motion. The horizontal dash path bypasses this helper. | `04:B545`, `04:B54C` |
| Player direct page ($09D8) | +$7E | 1 | Bit 6 identifies button origin when set. Clear selects the held forward direction requirement. | `04:B563` |
| Player direct page ($09D8) | +$87 | 1 | Bit 2 marks a special fall entry. Recovery sets it, then fall clears it, skips the state motion reload and selects animation $57. | `04:8BB7`, `04:84EC`, `04:84F7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8251` | `5C 84` | `04` | `04:845C` | `04:8241` | State $06, ordinary jump. Entry word at $824B + $06. |
| `04:8253` | `DA 84` | `04` | `04:84DA` | `04:8241` | State $08, fall. Jump release also goes here directly. |
| `04:826B` | `30 8B` | `04` | `04:8B30` | `04:8241` | State $20, grounded post-dash handling. |
| `04:829F` | `B6 8A` | `04` | `04:8AB6` | `04:8241` | State $54, forward air dash. |
| `04:82A1` | `7A 8B` | `04` | `04:8B7A` | `04:8241` | State $56, airborne recovery. |
| `04:8461` | `67 84` | `04` | `04:8467` | `04:845E` | Jump substate zero, enter and continue. |
| `04:8463` | `7F 84` | `04` | `04:847F` | `04:845E` | Jump substate $02, skip initialization. |
| `04:8465` | `D1 84` | `04` | `04:84D1` | `04:845E` | Jump substate $04, decrement delay. |
| `04:84B1` | `5B A7` | `04` | `04:A75B` | `04:84B0` | Release sets state $08 and returns. |
| `04:84B4` | `DA 84` | `04` | `04:84DA` | `04:84B3` | Tail jump runs fall entry on release. |
| `04:84DF` | `E3 84` | `04` | `04:84E3` | `04:84DC` | Fall substate zero, including the release path. |
| `04:84E1` | `08 85` | `04` | `04:8508` | `04:84DC` | Fall substate $02, continue. |
| `04:84F1` | `67 AF` | `04` | `04:AF67` | `04:84F0` | Load ordinary falling motion. Its lookup uses the data bank, independently of the program bank. |
| `04:858F` | `A6 AF` | `04` | `04:AFA6` | `04:858E` | Restore steering in the word-width fall path. |
| `04:859D` | `40 B5` | `04` | `04:B540` | `04:859C` | Apply the additional X term after ordinary fall movement. |
| `04:8B14` | `63 B5` | `04` | `04:B563` | `04:8B13` | Program-bank JSR returns the horizontal continuation decision in Z. |
| `04:8B19` | `AF A7` | `04` | `04:A7AF` | `04:8B18` | Program-bank tail call for contact, release or elapsed timer. |
| `04:8B1C` | `62 B8` | `04` | `04:B862` | `04:8B1B` | Horizontal movement wrapper. Reached before timer decrement. |
| `04:8BC3` | `6C B8` | `04` | `04:B86C` | `04:8BC2` | Vertical motion wrapper for airborne recovery. |
| `04:A7A6` | `00 B9` | `04` | `04:B900` | `04:A7A5` | Set state $54 and zero the substate. |
| `04:A7BA` | `00 B9` | `04` | `04:B900` | `04:A7B9` | Set airborne recovery state $56 and zero the substate. |
| `04:B86D` | `F8 D6 02` | encoded | `02:D6F8` | `04:B86C` | Long-call operand for acceleration and both coordinate updates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D6F8

Apply the two packed acceleration bytes before the coordinate step. Shown for the byte-width entry.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Preserve entry status.
02:D6F9   8   8   REP #$20          ; The arithmetic always runs with word A.
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Mask to unsigned Y acceleration at +$1E.
02:D701  16   8   SBC $1C           ; Subtract VY from acceleration, then negate that result.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Store VY minus Y acceleration.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Mask to the independent X acceleration at +$1F.
02:D70F  16   8   SBC $1A           ; Subtract VX, then negate.
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Store VX minus X acceleration.
02:D717  16   8   BRA $02:D78F      ; Integrate the resulting velocities.
```

### 02:D78F

Integrate signed 8.8 velocities into 24-bit coordinates, Y positive down and native VY positive up.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Clear carry for the X sum.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Commit the low word of X plus updated VX.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Negative VX needs $FF sign extension.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Commit the extended X byte with carry.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract updated VY from screen Y.
02:D7AB  16   8   STA $07           ; Store the low Y word.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Start with zero sign extension.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; For negative VY decrement the extension byte to $FF.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract the extension and propagate the low-word borrow.
02:D7BE   8   8   STA $09           ; Store the high Y byte.
02:D7C0   8   8   PLP               ; Restore caller flags and widths before RTL at $02:D7C1.
```

### 04:8190

Store the default fall-speed limit. REP #$20 at $04:8180 precedes a status-preserving long call.

```asm
; Source    M   X   Instruction       Interpretation
04:8190  16   8   LDA #$FA80        ; Load signed -1408 in 1/256 pixel units.
04:8193  16   8   STA $5F           ; Install the word compared before fall integration.
```

### 04:823F

Dispatch by player state. X is a byte offset, with two bytes per bank-$04 entry.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Load the state byte. The player entry $04:8002 forces M/X to eight bits and $04:8004 loads D=$09D8 through PEA and PLD. The substate is a separate byte.
04:8241   8   8   JSR ($824B,X)     ; Call the bank-$04 word at $824B plus X. Only the listed entries are considered here.
```

### 04:845C

Decode ordinary jump substate.

```asm
; Source    M   X   Instruction       Interpretation
04:845C   8   8   LDX $03           ; Use the byte substate directly, without scaling.
04:845E   8   8   JMP ($8461,X)     ; Index the three words before $8467 by offsets $00, $02 and $04.
```

### 04:8467

Initialize the ordinary jump, then enter the checks shared by jump substate $02.

```asm
; Source    M   X   Instruction       Interpretation
04:8467   8   8   LDA #$02
04:8469   8   8   STA $03           ; Select the ongoing path for subsequent updates.
04:846B   8   8   JSR $AFA6         ; Update air steering.
04:846E   8   8   LDA #$08
04:8470   8   8   JSL $01802B       ; Issue request $08.
04:8474   8   8   JSR $A63C         ; Prepare the player sheet.
04:8477   8   8   LDA #$01
04:8479   8   8   CLC
04:847A   8   8   ADC $6F
04:847C   8   8   JSR $B8F4         ; Select animation $01 plus +$6F.
04:847F   8   8   LDA $59
04:8481   8   8   BNE $04:8489      ; A nonzero +$59 bypasses the fresh-input requirement.
04:8483   8   8   LDA $3B
04:8485   8   8   BIT #$40
04:8487   8   8   BEQ $04:848E      ; Skip the action helper if +$3B bit 6 is also clear.
04:8489   8   8   LDA #$01
04:848B   8   8   JSR $A32F         ; Action check with selector $01.
04:848E   8   8   LDA $5E
04:8490   8   8   BIT #$08
04:8492   8   8   BEQ $04:8497      ; Without upper contact, proceed to the speed and held-button tests.
04:8494   8   8   JMP $A75B         ; Ceiling contact tail-calls the state request. This branch does not dispatch fall inline.
```

### 04:8497

Prepare steering and check the sign of native Y speed.

```asm
; Source    M   X   Instruction       Interpretation
04:8497   8   8   STZ $1A           ; Zero the low byte of VX.
04:8499   8   8   STZ $1B           ; Clear the high byte as well.
04:849B   8   8   STZ $1F           ; Zero the second acceleration byte.
04:849D   8   8   JSR $AFA6         ; Apply held horizontal input.
04:84A0   8   8   LDA $1D           ; Test the signed high byte of stored Y speed before integrating the current update.
04:84A2   8   8   BPL $04:84AA      ; Nonnegative speed reaches the Jump button test, including exactly zero.
04:84A4   8   8   JSR $A75B         ; Negative speed requests state $08 and resets its substate.
04:84A7   8   8   JMP $84DA         ; Dispatch fall during the current player update.
```

### 04:84AA

Letting go of Jump in an ordinary ascent dispatches fall immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:84AA   8   8   LDA $37
04:84AC   8   8   BIT #$80          ; Check held +$37 bit 7, not the fresh edge.
04:84AE   8   8   BNE $04:84B6      ; Held Jump keeps the ascent path.
04:84B0   8   8   JSR $A75B         ; Release calls $04:A75B, which commits $08 through $04:B900 and writes $08 to +$2F.
04:84B3   8   8   JMP $84DA         ; Execute fall entry now. No separate jump motion ran first.
```

### 04:84B6

Check held Up before the normal movement call.

```asm
; Source    M   X   Instruction       Interpretation
04:84B6   8   8   BIT #$08
04:84B8   8   8   BEQ $04:84C6      ; Skip the extra query if Up is clear.
04:84BA   8   8   JSR $B723         ; Test the alternate transition.
04:84BD   8   8   BNE $04:84C6      ; Nonzero result rejoins normal movement.
04:84BF   8   8   LDA #$2A
04:84C1   8   8   STA $4E           ; Seed +$4E with $2A on acceptance.
04:84C3   8   8   JMP $A89D         ; Exit to the alternate state request.
```

### 04:84C6

Continue the jump if no transition was taken.

```asm
; Source    M   X   Instruction       Interpretation
04:84C6   8   8   JSR $B86C         ; Apply acceleration and displacement.
04:84C9   8   8   JSR $B540         ; Call the post-motion helper.
04:84CC   8   8   LDA #$51
04:84CE   8   8   JMP $A5D9         ; Continue animation with $51.
```

### 04:84D1

Countdown-only jump substate.

```asm
; Source    M   X   Instruction       Interpretation
04:84D1   8   8   DEC $84           ; Decrement the separate delay.
04:84D3   8   8   BNE $04:84D9      ; While nonzero, return before input and movement.
04:84D5   8   8   LDA #$02
04:84D7   8   8   STA $03           ; Return to the regular $02 substate on expiry.
04:84D9   8   8   RTS
```

### 04:84DA

Dispatch fall, including direct jumps from the ascent controller.

```asm
; Source    M   X   Instruction       Interpretation
04:84DA   8   8   LDX $03           ; A freshly requested fall has substate zero.
04:84DC   8   8   JMP ($84DF,X)     ; Branch through bank-$04 words at $84DF plus substate.
```

### 04:84E3

Initialize fall. The recovery flag controls whether speed is replaced.

```asm
; Source    M   X   Instruction       Interpretation
04:84E3   8   8   JSR $A63C         ; Prepare the player sheet.
04:84E6   8   8   LDA #$02
04:84E8   8   8   STA $03           ; Set substate $02 for future updates.
04:84EA   8   8   LDA #$04
04:84EC   8   8   BIT $87
04:84EE   8   8   BNE $04:84F5      ; A pending +$87 bit 2 skips the ordinary speed setup.
04:84F0   8   8   JSR $AF67         ; State $08 makes $AF67 read the six-byte motion record at DB:$B28A, using $B272 + 3 times the even state byte. DB=$06 supplies VX=0, VY=0 and downward acceleration $40.
04:84F3   8   8   BRA $04:8500      ; Select the normal fall animation.
```

### 04:84F5

Consume the recovery marker without resetting stored speeds.

```asm
; Source    M   X   Instruction       Interpretation
04:84F5   8   8   LDA #$04
04:84F7   8   8   TRB $87           ; Clear only +$87 bit 2.
04:84F9   8   8   LDA #$57
04:84FB   8   8   JSR $B8F4         ; Select animation $57 directly.
04:84FE   8   8   BRA $04:8508      ; Join normal fall checks without calling $AF67.
```

### 04:8500

Start normal fall animation and check for early landing.

```asm
; Source    M   X   Instruction       Interpretation
04:8500   8   8   LDA #$05
04:8502   8   8   CLC
04:8503   8   8   ADC $6F
04:8505   8   8   JSR $B8F4         ; Select $05 plus +$6F.
04:8508   8   8   LDA $59
04:850A   8   8   BNE $04:8512      ; Route nonzero +$59 to the action check.
04:850C   8   8   LDA $3B
04:850E   8   8   BIT #$40
04:8510   8   8   BEQ $04:8517      ; Otherwise require fresh bit 6.
04:8512   8   8   LDA #$05
04:8514   8   8   JSR $A32F         ; Pass the fall selector $05.
04:8517   8   8   LDA $5E
04:8519   8   8   BIT #$04
04:851B   8   8   BEQ $04:8523      ; Without floor contact, proceed to fresh-Jump and wall checks.
04:851D   8   8   JSR $A767         ; Request the landing state.
04:8520   8   8   JMP $85B8         ; Dispatch it immediately.
```

### 04:8523

Take the ordinary release path with no fresh Jump.

```asm
; Source    M   X   Instruction       Interpretation
04:8523   8   8   LDA $3B
04:8525   8   8   BIT #$80          ; Test the high byte of fresh input, distinct from held input at $04:84AC.
04:8527   8   8   BEQ $04:8573      ; Clear branches to the wall checks at $04:8573. Their common movement path resumes at $04:8588.
```

### 04:8588

Recompute steering, limit vertical speed and move.

```asm
; Source    M   X   Instruction       Interpretation
04:8588   8   8   STZ $1F           ; Clear X acceleration while still in byte mode.
04:858A   8   8   REP #$20          ; Use word speeds.
04:858C  16   8   STZ $1A           ; Clear VX before reapplying steering.
04:858E  16   8   JSR $AFA6         ; The helper saves and restores processor status.
04:8591  16   8   LDA $5F           ; Read the fall-speed bound.
04:8593  16   8   CMP $1C
04:8595  16   8   BMI $04:8599      ; Keep VY when the 16-bit subtraction bound minus VY has its sign bit set.
04:8597  16   8   STA $1C           ; Otherwise write the bound before applying gravity.
04:8599  16   8   JSR $B86C         ; Apply acceleration and position updates. The long-call helper restores word A here.
04:859C  16   8   JSR $B540         ; Apply the extra X displacement. This call returns with byte A.
```

### 04:859F

Check for the optional Up transition after fall movement.

```asm
; Source    M   X   Instruction       Interpretation
04:859F   8   8   SEP #$20          ; Keep byte A for controls.
04:85A1   8   8   LDA $37
04:85A3   8   8   BIT #$08
04:85A5   8   8   BEQ $04:85B3      ; No Up goes straight to fall animation.
04:85A7   8   8   JSR $B723         ; Check whether the alternative is available.
04:85AA   8   8   BNE $04:85B3      ; A nonzero result continues normal fall.
04:85AC   8   8   LDA #$2A
04:85AE   8   8   STA $4E           ; Store $2A as the continuation action for the ladder mount.
04:85B0   8   8   JMP $A89D         ; Enter the ladder action selector.
```

### 04:85B3

Continue ordinary falling after motion.

```asm
; Source    M   X   Instruction       Interpretation
04:85B3   8   8   LDA #$55
04:85B5   8   8   JMP $A5D9         ; Use animation base $55.
```

### 04:8AB6

Initialize horizontal dash once. Speed stores use word A and byte X.

```asm
; Source    M   X   Instruction       Interpretation
04:8AB6   8   8   LDX $03           ; Read the substate as an eight-bit index.
04:8AB8   8   8   BNE $04:8AF0      ; Skip setup once initialized. Entry also runs the continuation check.
04:8ABA   8   8   INC $03           ; Mark $54.01 active.
04:8ABC   8   8   LDA #$FF
04:8ABE   8   8   STA $1D           ; Replace only the high byte of stored vertical speed. The low byte survives.
04:8AC0   8   8   STZ $75           ; Clear the auxiliary byte on entry.
04:8AC2   8   8   LDA #$0A
04:8AC4   8   8   JSL $01802B       ; Issue request $0A once.
04:8AC8   8   8   JSR $A63C         ; Prepare the player sheet.
04:8ACB   8   8   LDA #$16
04:8ACD   8   8   CLC
04:8ACE   8   8   ADC $6F
04:8AD0   8   8   JSR $B8F4         ; Select the $16 plus +$6F animation.
04:8AD3   8   8   LDA #$40
04:8AD5   8   8   STA $55           ; Seed +$55 independently of the motion countdown.
04:8AD7   8   8   LDA #$10
04:8AD9   8   8   STA $52           ; Set +$52 to $10. The zero value still admits a motion step.
04:8ADB   8   8   REP #$20          ; Widen A only for signed 8.8 speeds.
04:8ADD  16   8   LDA #$0375
04:8AE0  16   8   STA $5C           ; Keep the positive speed magnitude for future airborne admission checks.
04:8AE2  16   8   BIT $68           ; Word BIT sees bit 6 of +$69 as V.
04:8AE4  16   8   BVS $04:8AE9      ; Right keeps +$0375. Left loads its two's complement.
04:8AE6  16   8   LDA #$FC8B
04:8AE9  16   8   STA $1A           ; Commit signed X speed, independent of retained Y speed.
04:8AEB  16   8   JSR $B658         ; Call $B658 with A wide to select the dash record at +$20. The helper returns in byte mode.
```

### 04:8AEE

Byte-width dash continuation after setup or from substate one.

```asm
; Source    M   X   Instruction       Interpretation
04:8AEE   8   8   SEP #$20
04:8AF0   8   8   LDA $5E           ; Load contact flags.
04:8AF2   8   8   BIT $04           ; Intersect contact with the X fraction at +$04. The operand is direct page, unlike the literal $04 floor mask at $04:A7B3.
04:8AF4   8   8   BEQ $04:8AF8
04:8AF6   8   8   STZ $2F           ; Clear +$2F on a nonzero intersection.
04:8AF8   8   8   LDA $59
04:8AFA   8   8   BNE $04:8B02      ; An active +$59 also reaches the action helper.
04:8AFC   8   8   LDA $3B
04:8AFE   8   8   BIT #$40
04:8B00   8   8   BEQ $04:8B07      ; Skip the helper unless +$59 or fresh +$3B bit 6 is set.
04:8B02   8   8   LDA #$16
04:8B04   8   8   JSR $A32F         ; Pass $16 before testing movement.
04:8B07   8   8   LDA #$01
04:8B09   8   8   BIT $69
04:8B0B   8   8   BVS $04:8B0F      ; Use side mask $01 when facing right and $02 when facing left.
04:8B0D   8   8   LDA #$02
04:8B0F   8   8   BIT $5E
04:8B11   8   8   BNE $04:8B18      ; Facing-side obstruction stops the dash before movement.
04:8B13   8   8   JSR $B563         ; Get continuation Z from the button or directional command path.
04:8B16   8   8   BNE $04:8B1B      ; Z clear authorizes the horizontal step.
04:8B18   8   8   JMP $A7AF         ; Stop here on release or obstruction. Timer underflow branches back here after movement.
```

### 04:8B1B

Apply X motion before testing the decremented timer.

```asm
; Source    M   X   Instruction       Interpretation
04:8B1B   8   8   JSR $B862         ; Dispatch X-only motion through $04:B862 to $02:D7F3. That routine adds VX to X with sign extension and leaves Y unchanged.
04:8B1E   8   8   DEC $52           ; Decrement once per accepted movement.
04:8B20   8   8   BMI $04:8B18      ; $00 becomes $FF. Keep this final movement and request the stop state.
04:8B22   8   8   BIT $0F
04:8B24   8   8   BVC $04:8B2B      ; Skip the effect if animation flag bit 6 is clear.
04:8B26   8   8   LDA #$02
04:8B28   8   8   JSR $B497         ; Request effect $02.
04:8B2B   8   8   LDA #$66
04:8B2D   8   8   JMP $A5D9         ; Tail-call the animation helper with base $66.
```

### 04:8B7A

Initialize airborne recovery and clear both speeds.

```asm
; Source    M   X   Instruction       Interpretation
04:8B7A   8   8   LDX $03
04:8B7C   8   8   BNE $04:8BA0      ; Subsequent updates resume at the action check.
04:8B7E   8   8   INC $03           ; Enter $56.01.
04:8B80   8   8   REP #$20          ; Widen A for two complete speed words.
04:8B82  16   8   STZ $1A           ; Zero X speed on the first recovery update.
04:8B84  16   8   STZ $1C           ; Discard the retained Y word.
04:8B86  16   8   JSR $B645         ; Call $B645 with A wide to select the recovery record at +$20. The helper returns in byte mode.
```

### 04:8B89

Count recovery and select the fall mode. The setup helper has already narrowed A.

```asm
; Source    M   X   Instruction       Interpretation
04:8B89   8   8   SEP #$20          ; Confirm byte A before writing the two independent acceleration bytes.
04:8B8B   8   8   STZ $1F           ; Clear X acceleration in the second byte.
04:8B8D   8   8   LDA #$40
04:8B8F   8   8   STA $1E           ; Set Y acceleration to $40 subpixels per update squared.
04:8B91   8   8   LDA #$08
04:8B93   8   8   STA $4E           ; Load eight countdown ticks, including this one.
04:8B95   8   8   JSR $A63C         ; Prepare the player sheet.
04:8B98   8   8   LDA #$1E
04:8B9A   8   8   CLC
04:8B9B   8   8   ADC $6F
04:8B9D   8   8   JSR $B8F4         ; Use animation $1E plus +$6F.
04:8BA0   8   8   LDA $59
04:8BA2   8   8   BNE $04:8BAA      ; Active +$59 takes the action helper directly.
04:8BA4   8   8   LDA $3B
04:8BA6   8   8   BIT #$40
04:8BA8   8   8   BEQ $04:8BAF      ; Otherwise require fresh +$3B bit 6.
04:8BAA   8   8   LDA #$1E
04:8BAC   8   8   JSR $A407         ; Pass $1E before decrementing recovery.
04:8BAF   8   8   DEC $4E           ; Count this update before checking steering.
04:8BB1   8   8   BNE $04:8BBC      ; Only nonzero time can reach the vertical helper.
04:8BB3   8   8   STZ $4F           ; Both expiry and steering clear +$4F.
04:8BB5   8   8   LDA #$04
04:8BB7   8   8   TSB $87           ; Set +$87 bit 2 while preserving other flags.
04:8BB9   8   8   JMP $A75B         ; Request fall without another integration step. The next fall entry tests the +$87 bit just set.
```

### 04:8BBC

Check held steering before vertical recovery movement.

```asm
; Source    M   X   Instruction       Interpretation
04:8BBC   8   8   LDA $37
04:8BBE   8   8   BIT #$03
04:8BC0   8   8   BNE $04:8BB3      ; Either held horizontal direction exits early, including on recovery entry.
04:8BC2   8   8   JSR $B86C         ; Apply acceleration and both axes. With VX zero and +$1F zero, only Y changes. Seven neutral updates can reach this call.
04:8BC5   8   8   LDA #$5A
04:8BC7   8   8   JMP $A617         ; Continue animation with selector $5A.
```

### 04:A7A1

Request horizontal air dash after the airborne gate has succeeded.

```asm
; Source    M   X   Instruction       Interpretation
04:A7A1   8   8   SEP #$30          ; Normalize byte widths at the common target of $04:A932 (command) and $04:A9DA (button).
04:A7A3   8   8   LDA #$54
04:A7A5   8   8   JMP $B900         ; Pass $54 to the player state writer.
```

### 04:A7AF

Route a horizontal stop according to contact.

```asm
; Source    M   X   Instruction       Interpretation
04:A7AF   8   8   SEP #$30          ; Enter byte mode before reading contact.
04:A7B1   8   8   LDA $5E
04:A7B3   8   8   BIT #$04          ; Here the mask is immediate $04, unlike $04:8AF2.
04:A7B5   8   8   BNE $04:A7A8      ; On the floor branch to $04:A7A8 for state $20.
04:A7B7   8   8   LDA #$56
04:A7B9   8   8   JMP $B900         ; Otherwise pass $56 to the state writer.
```

### 04:AFA6

Select horizontal speed only when directional input is present.

```asm
; Source    M   X   Instruction       Interpretation
04:AFA6   8   8   PHP               ; Save the caller's widths. Jump enters with byte A and fall with word A.
04:AFA7   8   8   SEP #$30          ; Normalize to byte mode for the input helper.
04:AFA9   8   8   JSR $A62A         ; Resolve held Left first, then Right.
04:AFAC   8   8   BEQ $04:AFBC      ; No steering leaves the caller's cleared VX alone.
04:AFAE   8   8   REP #$20          ; Use the full 8.8 magnitude.
04:AFB0  16   8   LDA $5C
04:AFB2  16   8   BIT $68
04:AFB4  16   8   BVS $04:AFBA      ; Facing right preserves the positive value.
04:AFB6  16   8   EOR #$FFFF        ; Invert then increment to negate leftward speed.
04:AFB9  16   8   INC A
04:AFBA  16   8   STA $1A           ; Store signed VX.
04:AFBC  16   8   PLP               ; Restore the caller's flags and widths before the return at $04:AFBD.
```

### 04:AFBD

Return after PLP. RTS has the same encoding for both tested accumulator widths.

```asm
; Source    M   X   Instruction       Interpretation
04:AFBD   8   8   RTS               ; The caller regains its flags and accumulator width. Both the byte jump path and word fall path keep byte indexes.
```

### 04:B540

Add the extra signed X term after regular motion.

```asm
; Source    M   X   Instruction       Interpretation
04:B540   8   8   REP #$21          ; Use word A and clear carry.
04:B542  16   8   STZ $0000         ; Prepare a zero extension in scratch.
04:B545  16   8   LDA $79
04:B547  16   8   BPL $04:B54C      ; A nonnegative +$79 keeps that zero.
04:B549  16   8   DEC $0000         ; Negative values need $FF extension for the high byte.
04:B54C  16   8   ADC $04           ; Add the extra signed X displacement to the low word.
04:B54E  16   8   STA $04           ; Store X fraction and low pixel byte.
04:B550  16   8   SEP #$20          ; Retain carry while switching to byte A.
04:B552   8   8   LDA $06
04:B554   8   8   ADC $0000         ; Add the sign extension and carry.
04:B557   8   8   STA $06           ; Commit the high X byte.
04:B559   8   8   RTS
```

### 04:B563

Resolve continuation for a horizontal command.

```asm
; Source    M   X   Instruction       Interpretation
04:B563   8   8   BIT $7E           ; BIT puts the origin latch bit 6 in V.
04:B565   8   8   BVS $04:B572      ; Button origin branches to $04:B572. There, the opposite direction cancels before +$36 bit 7 is tested.
04:B567   8   8   LDA #$01
04:B569   8   8   BIT $69
04:B56B   8   8   BVS $04:B56F      ; Facing right keeps $01. Facing left selects $02.
04:B56D   8   8   LDA #$02
04:B56F   8   8   BIT $37           ; Test held forward. The caller continues only when Z is clear.
04:B571   8   8   RTS
```

### 04:B86C

Call the shared movement integrator. Jump and recovery use byte A, fall may enter with word A.

```asm
; Source    M   X   Instruction       Interpretation
04:B86C   8   8   JSL $02D6F8       ; The long-call target saves and restores the incoming widths.
04:B870   8   8   RTS
```

## Sources

- `docs/parity/player-armor-source.json`
- `docs/parity/command-dash/README.md`
- `XSharp.Tests/Fixtures/Armor/x3-air-dash-source.json`
- `XSharp.Tests/Fixtures/Armor/x3-air-dash.csv`
- `docs/parity/x23-movies/README.md`
- `XSharp/Engine/Players/ArmorAirDashControl.cs`
- `docs/parity/x23-movies/neons.csv`
- `docs/parity/x3-player-wait-source.json`

## Open questions

- Static decode and previously captured samples only. No new emulator run. The checked free-air release fixture does not exercise the $20 ground stop, simultaneous opposite directions, or a blocked second request.
- The collision probe, firing helpers and animation scripts are called here. Their internal side effects are outside this trace.
- DB=$06 for motion tables is consistent with the startup load near $00:8036 and the player wait notes. This trace does not independently establish every caller's data bank. The release path assumes no floor, fresh Jump or wall transition. Separate firing-state jump paths are outside this trace.
- The isolated $04:AFA6 control in test_x3_victoroid_shot.py now verifies the return through $04:AFBD with M8 and M16, X8 and DBR=$06. Holding both directions selects the negative speed. No direction preserves the old speed. The separate free-air fixture remains unchanged.
