# X1 — Air control, jump exits and the fall-speed limit

X1 USA 1.0 stores upward-positive signed VY in 1/256 pixel units. Held Jump is checked against the incoming sign, before gravity. With the standard $0553 impulse, constant $40 gravity and no interruptions, integrator call 21 leaves $0013 and call 22 moves down $2D subpixels while still in jump. On update 23 the negative sign triggers immediate fall initialization, discarding that remainder before the next $40 downward step. Releasing Jump also dispatches fall immediately. Ordinary ceiling contact only queues fall and returns. The falling path compares VY with $FA80 before subtracting gravity, so its ordinary limiting displacement is $05C0 downward. These are arithmetic consequences of the local instructions. XSharp uses downward-positive vertical velocity, so comparisons should invert the velocity sign and distinguish the prepared action from the first active update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Action byte. Even offsets $06, $08 and $24 select jump, fall and the Up-probe transition respectively. | `81:829C`, `81:95F4`, `81:965C`, `81:96E9`, `81:992A` |
| Player direct page $0BA8 | +$03 | 1 | Substate byte used directly as an offset in a program-bank word table. Jump uses $00/$02/$04 and fall uses $00/$02. | `81:8481`, `81:848E`, `81:84C9`, `81:851A`, `81:851D`, `81:8544`, `81:965E` |
| Player direct page $0BA8 | +$04 | 3 | Little-endian 16.8 X position, fraction first. Receives both integrated VX and the separate signed correction. | `82:8211`, `82:821E`, `81:9D0E`, `81:9D17` |
| Player direct page $0BA8 | +$07 | 3 | Little-endian 16.8 Y position, fraction first. A positive VY subtracts from this downward-increasing position. | `82:8225`, `82:8227`, `82:823A` |
| Player direct page $0BA8 | +$1A | 2 | Signed 8.8 horizontal velocity. Air callers clear it before reapplying held direction. Positive is right. | `81:84D9`, `81:84DB`, `81:85C9`, `81:998C`, `82:8191`, `82:820F` |
| Player direct page $0BA8 | +$1C | 2 | Signed 8.8 vertical velocity. The high byte at +$1D supplies the sign before jump gravity. Positive is upward. | `81:84E2`, `81:85D0`, `81:85D4`, `81:963D`, `81:9947`, `82:8183`, `82:8225` |
| Player direct page $0BA8 | +$1E | 1 | Unsigned acceleration subtracted from VY each integration in 1/256 pixel per update squared. Standard jump and fall load $40. The jump body has a conditional override. | `81:84AB`, `81:9643`, `81:994E`, `82:8178` |
| Player direct page $0BA8 | +$1F | 1 | Unsigned amount subtracted from VX by the selected integrator. Both ordinary air paths zero this byte. | `81:84DD`, `81:85C5`, `82:8186` |
| Player direct page $0BA8 | +$2F | 1 | Air request value $08 written on entry to jump and fall. Its use by collision code lies outside this movement path. | `81:95E6`, `81:9662` |
| Player direct page $0BA8 | +$37 | 1 | Held controls. This path consumes $80 Jump, $08 Up, $02 Left and $01 Right. Left is tested first. | `81:84EC`, `81:85B4`, `81:85DF`, `81:9576` |
| Player direct page $0BA8 | +$3B | 1 | Button edges, including $80 for a fresh Jump while falling. Bit $40 also participates in the auxiliary action test. | `81:84B1`, `81:8556`, `81:856D` |
| Player direct page $0BA8 | +$5C | 2 | Air-speed magnitude in 1/256 pixels per update. Standard $0178, dash $0375 or the absolute value of walking VX. | `81:9600`, `81:9624`, `81:9651`, `81:9982` |
| Player direct page $0BA8 | +$5E | 1 | Saved OR of +$2B and +$2C. The jump uses ceiling bit $08 and descent tests floor bit $04 and lateral bits $03. | `81:8140`, `81:84BC`, `81:8561`, `81:85B8` |
| Player direct page $0BA8 | +$5F | 2 | Signed VY threshold initialized to $FA80. It limits the incoming velocity before subtraction of the current gravity byte. | `81:8206`, `81:85CE` |
| Player direct page $0BA8 | +$69 | 1 | Direction byte. $00 selects negative VX and $40 positive VX. Word BIT starting one byte earlier reads bit 6 here into overflow. | `81:957C`, `81:9585`, `81:9984` |
| Player direct page $0BA8 | +$79 | 2 | Additional signed 8.8 displacement added after ordinary X motion without changing VX. Cleared during setup. | `81:81F4`, `81:9D05` |
| Player direct page $0BA8 | +$84 | 1 | Countdown in jump substate $04. Starts at two and returns to $02 on the second decrement. | `81:84CD`, `81:8514` |
| Player direct page $0BA8 | +$86 | 1 | Last attempted horizontal probe offset. The comparison result is returned separately via Z. | `81:9FD3` |
| Motion record at DB:$B9B1 + 3 * action | +$00 | 2 | Little-endian horizontal velocity before direction selection. Action times three selects the row. $06 maps to $86:B9C3 and $08 to $86:B9C9. | `81:9934`, `81:9937` |
| Motion record at DB:$B9B1 + 3 * action | +$02 | 2 | Little-endian vertical word. $86:B9C5 contains $0553 and $86:B9CB contains $0000. | `81:9944` |
| Motion record at DB:$B9B1 + 3 * action | +$04 | 1 | Gravity byte. $86:B9C7 and $86:B9CD both contain $40. The sixth byte is outside the reviewed loader's reads. | `81:994B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82A7` | `81 84` | `81` | `81:8481` | `81:829E` | Action table $82A1 plus byte offset $06 selects jump dispatch. |
| `81:82A9` | `1D 85` | `81` | `81:851D` | `81:829E` | Action table $82A1 plus byte offset $08 selects fall dispatch. |
| `81:8486` | `8C 84` | `81` | `81:848C` | `81:8483` | Jump table word at byte offset zero initializes action $06. |
| `81:8488` | `A2 84` | `81` | `81:84A2` | `81:8483` | Jump table word at byte offset two enters the active body. |
| `81:848A` | `14 85` | `81` | `81:8514` | `81:8483` | Jump table word at byte offset four enters the ceiling wait. |
| `81:8522` | `26 85` | `81` | `81:8526` | `81:851F` | Fall table word at byte offset zero enters bookkeeping that rejoins at $8542. |
| `81:8524` | `52 85` | `81` | `81:8552` | `81:851F` | Fall table word at byte offset two skips the vector reset. |
| `81:84D7` | `58 96` | `81` | `81:9658` | `81:84D6` | Tail request on the ordinary ceiling exit. |
| `81:84F3` | `58 96` | `81` | `81:9658` | `81:84F2` | Subroutine request on release. The return path dispatches fall immediately. |
| `81:8547` | `2A 99` | `81` | `81:992A` | `81:8546` | Fall initializer uses the same vector loader as a standard launch. |
| `81:8509` | `74 81 82` | encoded | `82:8174` | `81:8508` | Long call to the subtraction integrator from jump. |
| `81:85D7` | `74 81 82` | encoded | `82:8174` | `81:85D6` | Long call to the same integrator after the pre-gravity comparison. |
| `81:85DB` | `00 9D` | `81` | `81:9D00` | `81:85DA` | Post-integration signed X correction from fall. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8130

Set byte widths and assemble the contact snapshot for the player.

```asm
; Source    M   X   Instruction       Interpretation
81:8130   8   8   SEP #$30          ; SEP selects eight-bit accumulator and index registers for controller dispatch.
81:8132   8   8   PEA $0BA8         ; Push the player base $0BA8.
81:8135   8   8   PLD               ; PLD installs that base as D.
81:8136   8   8   JSL $849ACD       ; Sample the helper result for +$65 before merging contacts.
81:813A   8   8   STA $65           ; Save the returned byte separately from the collision bits.
81:813C   8   8   LDA $2B           ; Read the first contact byte.
81:813E   8   8   ORA $2C           ; Include the second contact source.
81:8140   8   8   STA $5E           ; Save their OR for the upcoming action tests.
```

### 81:81F4

Seed horizontal adjustment, collision record and pre-gravity fall threshold during player setup.

```asm
; Source    M   X   Instruction       Interpretation
81:81F4  16   8   STZ $79           ; Clear the full signed horizontal correction. REP #$20 at $81:81EE precedes the intervening long call, and subsequent word immediates confirm M=16.
81:81F6  16   8   LDA $05
81:81F8  16   8   STA $22           ; Copy the integer X coordinate.
81:81FA  16   8   LDA $08
81:81FC  16   8   STA $24           ; Copy the integer Y coordinate.
81:81FE  16   8   LDA #$A552
81:8201  16   8   STA $20           ; Record $A552, the collision record offset in the documented player data bank.
81:8203  16   8   LDA #$FA80        ; Signed $FA80 represents -1408 subpixels per update in the upward-positive velocity convention.
81:8206  16   8   STA $5F           ; Store the threshold used before the falling integrator.
```

### 81:829C

Select the player action by an unscaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Load +$02 directly into the eight-bit X register.
81:829E   8   8   JMP ($82A1,X)     ; Read the little-endian handler address from the program bank. Offsets $06 and $08 choose jump and fall.
```

### 81:8440

Enter the jump controller on the walking request update.

```asm
; Source    M   X   Instruction       Interpretation
81:8440   8   8   JSR $95E2         ; Call the launch request to select the vector and write $06/$00.
81:8443   8   8   JMP $8481         ; Enter jump dispatch immediately after the request returns.
```

### 81:8481

Dispatch the three reviewed jump substates.

```asm
; Source    M   X   Instruction       Interpretation
81:8481   8   8   LDX $03           ; Use +$03 as a byte offset into the jump table.
81:8483   8   8   JMP ($8486,X)     ; Select initialization, active jump or the short ceiling wait at offsets $00, $02 or $04.
```

### 81:848C

Start the jump and continue into the active body.

```asm
; Source    M   X   Instruction       Interpretation
81:848C   8   8   LDA #$02
81:848E   8   8   STA $03           ; Select substate $02 before processing any motion.
81:8490   8   8   JSR $9978         ; Apply direction to the stored air speed.
81:8493   8   8   LDA #$06
81:8495   8   8   JSL $8088CD       ; Issue the jump cue using argument $06.
81:8499   8   8   LDA #$01
81:849B   8   8   CLC
81:849C   8   8   ADC $6F           ; Add the current pose offset to the base index $01.
81:849E   8   8   JSL $848F07       ; Select the jump script. Execution continues at $81:84A2 on this same update.
```

### 81:84A2

Apply the gravity override if selected, then handle prior ceiling contact before testing Jump.

```asm
; Source    M   X   Instruction       Interpretation
81:84A2   8   8   LDA $1F9E
81:84A5   8   8   BPL $81:84AD      ; Nonnegative values leave the current gravity byte alone.
81:84A7   8   8   BIT #$01
81:84A9   8   8   BNE $81:84AD      ; A set low bit also skips the override.
81:84AB   8   8   STA $1E           ; Copy the entire negative even byte into the unsigned gravity field.
81:84AD   8   8   LDA $59
81:84AF   8   8   BNE $81:84B7      ; A nonzero +$59 takes the auxiliary action path.
81:84B1   8   8   LDA $3B
81:84B3   8   8   BIT #$40
81:84B5   8   8   BEQ $81:84BC      ; Otherwise bypass it when bit 6 of +$3B is clear.
81:84B7   8   8   LDA #$01
81:84B9   8   8   JSR $93A8         ; Run the auxiliary helper with jump argument $01.
81:84BC   8   8   LDA $5E
81:84BE   8   8   BIT #$08
81:84C0   8   8   BEQ $81:84D9      ; No ceiling flag in the saved contacts means ordinary air control.
81:84C2   8   8   JSR $9E97         ; Test the special ceiling interaction.
81:84C5   8   8   BEQ $81:84D6      ; A zero result goes to the request-only fall exit.
81:84C7   8   8   LDA #$04
81:84C9   8   8   STA $03           ; For the other result select jump substate $04.
81:84CB   8   8   LDA #$02
81:84CD   8   8   STA $84           ; Start a two-dispatch countdown.
81:84CF   8   8   LDA #$0F
81:84D1   8   8   JSL $84A333       ; Call the ceiling interaction helper with argument $0F.
81:84D5   8   8   RTS               ; Return without normal jump movement.
```

### 81:84D6

Prepare fall after ordinary ceiling contact.

```asm
; Source    M   X   Instruction       Interpretation
81:84D6   8   8   JMP $9658         ; Tail-jump to the request routine. Its RTS returns to the controller caller without dispatching the new fall state.
```

### 81:84D9

Rebuild horizontal movement and test the incoming vertical sign.

```asm
; Source    M   X   Instruction       Interpretation
81:84D9   8   8   STZ $1A           ; Clear the low byte of VX.
81:84DB   8   8   STZ $1B           ; Clear the high byte as well.
81:84DD   8   8   STZ $1F           ; Clear the horizontal acceleration term.
81:84DF   8   8   JSR $9978         ; Select signed VX from held input and the air-speed word.
81:84E2   8   8   LDA $1D           ; Read VY high before applying this update's gravity.
81:84E4   8   8   BPL $81:84EC      ; Zero and positive VY continue to the held-button test.
81:84E6   8   8   JSR $9658         ; Negative incoming VY requests $08/$00.
81:84E9   8   8   JMP $851D         ; Dispatch fall immediately, before running the jump integrator.
```

### 81:84EC

Test held Jump on the nonnegative branch.

```asm
; Source    M   X   Instruction       Interpretation
81:84EC   8   8   LDA $37           ; Use held buttons at +$37.
81:84EE   8   8   BIT #$80
81:84F0   8   8   BNE $81:84F8      ; Bit 7 set permits continued ascent control.
81:84F2   8   8   JSR $9658         ; Releasing Jump requests $08/$00 even with positive VY.
81:84F5   8   8   JMP $851D         ; Continue into the fall initializer on the release update.
```

### 81:84F8

Check the upward ladder request before jump motion.

```asm
; Source    M   X   Instruction       Interpretation
81:84F8   8   8   BIT #$08
81:84FA   8   8   BEQ $81:8508      ; Skip the probe unless Up is held in the still-live button byte.
81:84FC   8   8   JSR $9FB1         ; Probe three horizontal samples for type $12.
81:84FF   8   8   BNE $81:8508      ; No matching sample resumes ordinary jump movement.
81:8501   8   8   LDA #$2A
81:8503   8   8   STA $4E           ; Write $2A to the auxiliary state byte.
81:8505   8   8   JMP $96E5         ; Request $24/$00 before applying jump velocity.
```

### 81:8508

Integrate an uninterrupted jump update.

```asm
; Source    M   X   Instruction       Interpretation
81:8508   8   8   JSL $828174       ; Apply gravity, update both signed velocities, then move X and Y.
81:850C   8   8   JSR $9D00         ; Apply the separate signed horizontal adjustment after movement.
81:850F   8   8   LDA #$23
81:8511   8   8   JMP $9536         ; Tail-call the pose update with jump base $23.
```

### 81:8514

Spend two updates in the ceiling interaction substate.

```asm
; Source    M   X   Instruction       Interpretation
81:8514   8   8   DEC $84           ; Decrement the counter set to two at $81:84CD.
81:8516   8   8   BNE $81:851C      ; Keep substate $04 while the counter is nonzero.
81:8518   8   8   LDA #$02
81:851A   8   8   STA $03           ; Restore substate $02 at zero.
81:851C   8   8   RTS               ; Even on expiration this dispatch returns without integrating motion.
```

### 81:851D

Dispatch prepared or active fall.

```asm
; Source    M   X   Instruction       Interpretation
81:851D   8   8   LDX $03           ; Load the saved substate as a byte offset.
81:851F   8   8   JMP ($8522,X)     ; Use the two program-bank words at $8522 and $8524. The initialization entry reaches $8542 after a bookkeeping branch.
```

### 81:8542

Initialize fall once and test prior support before ordinary descent.

```asm
; Source    M   X   Instruction       Interpretation
81:8542   8   8   LDA #$02
81:8544   8   8   STA $03           ; Mark the fall active. Later $08/$02 updates start directly at $8552.
81:8546   8   8   JSR $992A         ; Reload action $08's vector, clearing VX and VY and restoring gravity $40.
81:8549   8   8   LDA #$04
81:854B   8   8   CLC
81:854C   8   8   ADC $6F           ; Add the pose offset to fall base $04.
81:854E   8   8   JSL $848F07       ; Select the fall script before the active body.
81:8552   8   8   LDA $59
81:8554   8   8   BNE $81:855C      ; A nonzero +$59 selects the auxiliary fall path.
81:8556   8   8   LDA $3B
81:8558   8   8   BIT #$40
81:855A   8   8   BEQ $81:8561      ; With +$59 clear, skip it when bit 6 of +$3B is clear.
81:855C   8   8   LDA #$04
81:855E   8   8   JSR $93A8         ; Run the auxiliary helper with fall argument $04.
81:8561   8   8   LDA $5E
81:8563   8   8   BIT #$04
81:8565   8   8   BEQ $81:856D      ; If saved floor contact is absent, continue to the airborne action checks.
81:8567   8   8   JSR $9665         ; Request landing.
81:856A   8   8   JMP $85F6         ; Run landing dispatch on the same update.
```

### 81:856D

Choose whether to examine fresh Jump during descent.

```asm
; Source    M   X   Instruction       Interpretation
81:856D   8   8   LDA $3B           ; Read the button edge byte, distinct from the held input.
81:856F   8   8   BIT #$80
81:8571   8   8   BEQ $81:85B4      ; With no new Jump, branch directly to the lateral contact check. The intervening wall and jump paths are separate.
```

### 81:85B4

Check held lateral contact before integrating descent.

```asm
; Source    M   X   Instruction       Interpretation
81:85B4   8   8   LDA $37
81:85B6   8   8   AND #$03          ; Keep the two horizontal direction bits.
81:85B8   8   8   BIT $5E
81:85BA   8   8   BEQ $81:85C5      ; Skip the state request if neither aligns with the saved contact bits.
81:85BC   8   8   LDA $2D
81:85BE   8   8   CMP #$36
81:85C0   8   8   BEQ $81:85C5      ; Type $36 also bypasses that request.
81:85C2   8   8   JSR $9699         ; Call the lateral-contact state request. Control returns to the movement path.
```

### 81:85C5

Limit incoming downward speed before gravity, then move.

```asm
; Source    M   X   Instruction       Interpretation
81:85C5   8   8   STZ $1F           ; Clear the horizontal acceleration byte.
81:85C7   8   8   REP #$20          ; Switch to word operations for the speed reset and comparison.
81:85C9  16   8   STZ $1A           ; Clear VX so no direction produces zero ordinary horizontal speed.
81:85CB  16   8   JSR $9978         ; Rebuild VX. PHP/PLP in the helper restores M=16 here.
81:85CE  16   8   LDA $5F           ; Fetch the pre-gravity VY threshold, initialized to $FA80.
81:85D0  16   8   CMP $1C           ; Compute flags for threshold minus VY, without changing either word.
81:85D2  16   8   BMI $81:85D6      ; Skip replacement if bit 15 of that difference is set. This is BMI, with no signed overflow correction.
81:85D4  16   8   STA $1C           ; Replace VY with the threshold before gravity. With $40 gravity this allows $FA40 after integration.
81:85D6  16   8   JSL $828174       ; Integrate with M=16 at entry, in contrast to the M=8 jump call.
81:85DA  16   8   JSR $9D00         ; Apply the separate X correction. The helper returns with M=8.
```

### 81:85DD

Probe for a ladder after fall movement.

```asm
; Source    M   X   Instruction       Interpretation
81:85DD   8   8   SEP #$20          ; Explicitly select byte operations again.
81:85DF   8   8   LDA $37
81:85E1   8   8   BIT #$08
81:85E3   8   8   BEQ $81:85F1      ; Without Up, finish the normal fall pose.
81:85E5   8   8   JSR $9FB1         ; Probe after moving. The jump path probes before moving.
81:85E8   8   8   BNE $81:85F1      ; No match goes to the normal pose tail.
81:85EA   8   8   LDA #$2A
81:85EC   8   8   STA $4E           ; Save $2A in the same byte used by the jumping path.
81:85EE   8   8   JMP $96E5         ; Request $24/$00 after this update's displacement.
```

### 81:85F1

Finish an uninterrupted fall.

```asm
; Source    M   X   Instruction       Interpretation
81:85F1   8   8   LDA #$26
81:85F3   8   8   JMP $9536         ; Tail-call the shared pose helper with fall base $26.
```

### 81:9576

Give held Left priority in the direction test.

```asm
; Source    M   X   Instruction       Interpretation
81:9576   8   8   LDA $37
81:9578   8   8   BIT #$02          ; BIT immediate tests bit 1 without modifying A.
81:957A   8   8   BEQ $81:957F      ; Test Right only if Left was absent.
81:957C   8   8   STZ $69           ; Clear the direction byte. STZ leaves Z clear from the successful bit test.
81:957E   8   8   RTS               ; Return with Z clear, including when both direction bits were held.
```

### 81:957F

Test Right after the Left test failed.

```asm
; Source    M   X   Instruction       Interpretation
81:957F   8   8   BIT #$01
81:9581   8   8   BEQ $81:9587      ; No horizontal input returns with Z set and leaves facing untouched.
81:9583   8   8   LDA #$40
81:9585   8   8   STA $69           ; Record $40 for the positive direction. The preceding load also leaves Z clear.
81:9587   8   8   RTS
```

### 81:95E2

Prepare a ground jump, distinguishing full walking from the standard and dash-speed cases.

```asm
; Source    M   X   Instruction       Interpretation
81:95E2   8   8   SEP #$30          ; Force byte operands before reading the current action.
81:95E4   8   8   LDA #$08
81:95E6   8   8   STA $2F           ; Set the air value $08 at +$2F.
81:95E8   8   8   LDA $02
81:95EA   8   8   CMP #$04
81:95EC   8   8   BEQ $81:9614      ; A current action of $04 takes the walking-speed route before the dash test.
81:95EE   8   8   LDA $55
81:95F0   8   8   BNE $81:9646      ; A nonzero +$55 uses the dash-speed route.
81:95F2   8   8   LDA #$06
81:95F4   8   8   STA $02           ; Select jump action $06.
81:95F6   8   8   STZ $03           ; Leave the substate at initialization.
81:95F8   8   8   JSR $992A         ; Load the standard jump vector without applying displacement.
81:95FB   8   8   REP #$20
81:95FD  16   8   LDA #$0178
81:9600  16   8   STA $5C           ; Store horizontal magnitude $0178. The following bookkeeping returns at $9613.
```

### 81:9614

Preserve the magnitude of walking VX and select exceptional impulses.

```asm
; Source    M   X   Instruction       Interpretation
81:9614   8   8   LDA #$06
81:9616   8   8   STA $02           ; Select action $06.
81:9618   8   8   STZ $03           ; Clear its substate.
81:961A   8   8   REP #$20
81:961C  16   8   LDA $1A
81:961E  16   8   BPL $81:9624      ; Skip two's complement for nonnegative VX.
81:9620  16   8   EOR #$FFFF
81:9623  16   8   INC A
81:9624  16   8   STA $5C           ; Retain the absolute walking speed as the new air-speed magnitude.
81:9626  16   8   CMP #$01C8
81:9629  16   8   BEQ $81:9635      ; Magnitude $01C8 selects upward impulse $0621.
81:962B  16   8   CMP #$0198
81:962E  16   8   BEQ $81:963A      ; Magnitude $0198 selects upward impulse $05C9.
81:9630  16   8   SEP #$20
81:9632   8   8   JMP $992A         ; For other walking speeds use the normal vector loader in byte mode.
```

### 81:9635

Choose the larger walking impulse.

```asm
; Source    M   X   Instruction       Interpretation
81:9635  16   8   LDA #$0621        ; The branch from $9629 arrives with M=16.
81:9638  16   8   BRA $81:963D      ; Join the common impulse write with $0621.
```

### 81:963A

Write the exceptional walking impulse and gravity.

```asm
; Source    M   X   Instruction       Interpretation
81:963A  16   8   LDA #$05C9        ; The branch from $962E arrives with M=16 and selects $05C9.
81:963D  16   8   STA $1C           ; Write VY directly for both exceptional magnitudes, bypassing the ordinary vector load.
81:963F  16   8   SEP #$20
81:9641   8   8   LDA #$40
81:9643   8   8   STA $1E           ; Set the gravity byte to $40.
81:9645   8   8   RTS
```

### 81:9646

Prepare a dash-speed jump.

```asm
; Source    M   X   Instruction       Interpretation
81:9646   8   8   LDA #$06
81:9648   8   8   STA $02           ; Select jump.
81:964A   8   8   STZ $03           ; Defer initialization until jump dispatch.
81:964C   8   8   REP #$20
81:964E  16   8   LDA #$0375
81:9651  16   8   STA $5C           ; Set air-speed magnitude to $0375.
81:9653  16   8   SEP #$20
81:9655   8   8   JMP $992A         ; Load the same action $06 vector as the standard jump.
```

### 81:9658

Request fall without modifying velocity or position.

```asm
; Source    M   X   Instruction       Interpretation
81:9658   8   8   SEP #$30          ; Select byte operands regardless of the caller.
81:965A   8   8   LDA #$08
81:965C   8   8   STA $02           ; Switch action to $08.
81:965E   8   8   STZ $03           ; Queue fall initialization.
81:9660   8   8   LDA #$08
81:9662   8   8   STA $2F           ; Set +$2F to the air value $08.
81:9664   8   8   RTS               ; The caller determines whether initialization happens immediately.
```

### 81:96E5

Select the shared ladder entry action.

```asm
; Source    M   X   Instruction       Interpretation
81:96E5   8   8   SEP #$30
81:96E7   8   8   LDA #$24
81:96E9   8   8   STA $02           ; Write action $24 after a successful Up probe.
81:96EB   8   8   STZ $03           ; Queue substate zero.
81:96ED   8   8   RTS
```

### 81:992A

Load action-dependent motion from the six-byte records in data bank $86.

```asm
; Source    M   X   Instruction       Interpretation
81:992A   8   8   LDA $02
81:992C   8   8   STA $0000         ; Save the action byte to absolute scratch.
81:992F   8   8   ASL A
81:9930   8   8   CLC
81:9931   8   8   ADC $0000         ; Form three times the action by adding it to its double.
81:9934   8   8   TAX               ; The even action numbers $06 and $08 yield byte offsets $12 and $18.
81:9935   8   8   REP #$20
81:9937  16   8   LDA $B9B1,X       ; Read the VX word at DB:$B9B1+X. Both reviewed rows contain zero.
81:993A  16   8   BIT $68
81:993C  16   8   BVS $81:9942      ; Keep the word when bit 6 of +$69 is set, otherwise negate it.
81:993E  16   8   EOR #$FFFF
81:9941  16   8   INC A
81:9942  16   8   STA $1A           ; Store signed VX.
81:9944  16   8   LDA $B9B3,X       ; Read VY at row offset two, $0553 for jump and $0000 for fall.
81:9947  16   8   STA $1C           ; Write VY without sign reversal.
81:9949  16   8   SEP #$20          ; Return to byte reads.
81:994B   8   8   LDA $B9B5,X       ; Read row offset four. Both rows give $40.
81:994E   8   8   STA $1E           ; Write gravity. Offset five is not read by these instructions.
```

### 81:9978

Set signed VX from the stored air-speed magnitude.

```asm
; Source    M   X   Instruction       Interpretation
81:9978   8   8   PHP               ; Save status for both the M=8 jump and M=16 fall callers. The listing shows the jump entry.
81:9979   8   8   SEP #$30          ; Use byte control inputs.
81:997B   8   8   JSR $9576         ; Resolve Left before Right and return Z for neither.
81:997E   8   8   BEQ $81:998E      ; With neither direction, go straight to PLP. The caller's existing VX is retained.
81:9980   8   8   REP #$20          ; Load the entire magnitude as a word.
81:9982  16   8   LDA $5C
81:9984  16   8   BIT $68           ; Word BIT at +$68 puts bit 6 of +$69 into V.
81:9986  16   8   BVS $81:998C      ; Right keeps the positive magnitude.
81:9988  16   8   EOR #$FFFF        ; For Left, complement then increment.
81:998B  16   8   INC A
81:998C  16   8   STA $1A           ; Write the signed word to VX.
```

### 81:998E

Restore the caller's operand widths.

```asm
; Source    M   X   Instruction       Interpretation
81:998E  16   8   PLP               ; The write path arrives with M=16, while the no-input path arrives with M=8. PLP restores the saved status in either case.
```

### 81:998F

Return to air control.

```asm
; Source    M   X   Instruction       Interpretation
81:998F   8   8   RTS               ; RTS has no immediate operand. Jump resumes with M=8 and fall with M=16.
```

### 81:9D00

Apply a second signed horizontal displacement after the main movement.

```asm
; Source    M   X   Instruction       Interpretation
81:9D00   8   8   REP #$21          ; REP clears M and carry. The jump entry is shown. Fall also calls this routine with M already clear.
81:9D02  16   8   STZ $0000         ; Zero the sign-extension scratch word.
81:9D05  16   8   LDA $79           ; Read the extra horizontal displacement.
81:9D07  16   8   BPL $81:9D0C      ; Nonnegative values need no sign extension.
81:9D09  16   8   DEC $0000         ; For negative corrections prepare an all-ones extension.
81:9D0C  16   8   ADC $04           ; Add to the fractional and low integer X bytes.
81:9D0E  16   8   STA $04           ; Commit the low word.
81:9D10  16   8   SEP #$20          ; Return to byte operations while preserving carry.
81:9D12   8   8   LDA $06
81:9D14   8   8   ADC $0000         ; Include both the signed extension and the carry.
81:9D17   8   8   STA $06           ; Commit the high X byte independently of stored VX.
81:9D19   8   8   RTS
```

### 81:9FB1

Test up to three samples for the ladder type.

```asm
; Source    M   X   Instruction       Interpretation
81:9FB1   8   8   STZ $2A           ; Clear the vertical sample offset.
81:9FB3   8   8   STZ $29           ; Start at horizontal offset zero.
81:9FB5   8   8   JSR $9D70         ; Read the first sample.
81:9FB8   8   8   CMP #$12
81:9FBA   8   8   BEQ $81:9FD0      ; A type $12 match skips the remaining probes.
81:9FBC   8   8   LDA #$08
81:9FBE   8   8   STA $29           ; Set horizontal offset +8.
81:9FC0   8   8   JSR $9D70         ; Read the second sample.
81:9FC3   8   8   CMP #$12
81:9FC5   8   8   BEQ $81:9FD0      ; Stop on a type $12 match.
81:9FC7   8   8   LDA #$F8
81:9FC9   8   8   STA $29           ; Set horizontal offset -8.
81:9FCB   8   8   JSR $9D70         ; Read the third sample.
81:9FCE   8   8   CMP #$12          ; The final comparison also supplies Z on a full miss.
81:9FD0   8   8   PHP               ; Preserve the comparison flags across the offset copy.
81:9FD1   8   8   LDA $29
81:9FD3   8   8   STA $86           ; Save the last attempted offset even on a miss.
81:9FD5   8   8   PLP               ; Restore the comparison result for the caller's BNE.
```

### 81:9FD6

Return the saved probe status.

```asm
; Source    M   X   Instruction       Interpretation
81:9FD6   8   8   RTS               ; All three probe paths use the byte-mode input flags restored by PLP.
```

### 82:8174

Subtract byte accelerations from the signed 8.8 velocities before movement.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Save caller status. The jump call enters in byte mode and the falling call enters with M=16.
82:8175   8   8   REP #$20          ; Perform arithmetic in words.
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Isolate unsigned gravity by masking away +$1F.
82:817D  16   8   SBC $1C           ; Form gravity minus incoming VY with carry set.
82:817F  16   8   EOR #$FFFF        ; Complement and increment to obtain VY minus gravity.
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store the new upward-positive VY before position changes.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Keep only the unsigned horizontal term at +$1F.
82:818B  16   8   SBC $1A           ; Form horizontal term minus VX, then negate.
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store VX minus the horizontal term. Ordinary air control cleared that term.
82:8193  16   8   BRA $82:820B      ; Continue at the shared signed position integrator.
```

### 82:820B

Integrate two 24-bit positions from the newly stored 16-bit velocities.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Select word operations and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add VX to the low X word including the fractional byte.
82:8211  16   8   STA $04           ; Write the low X word.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Read the VX sign while preserving the carry from ADC.
82:8219   8   8   BPL $82:821C      ; Nonnegative VX uses zero extension, negative VX uses $FF.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Add high X, sign extension and low-word carry.
82:821E   8   8   STA $06           ; Store high X.
82:8220   8   8   REP #$20
82:8222  16   8   SEC               ; Start the Y subtraction with no borrow.
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract VY because the stored position increases downward.
82:8227  16   8   STA $07           ; Write fractional and low integer Y bytes.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Initialize a zero extension in absolute scratch.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use zero for nonnegative VY and $FF for negative VY.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Subtract the extension with the borrow retained from the low word.
82:823A   8   8   STA $09           ; Write the high integer Y byte.
82:823C   8   8   PLP               ; Restore the status saved at the integrator entry.
```

### 82:823D

Return to jump or fall movement.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; RTL returns in the original caller width, shown for jump.
```

## Sources

- `docs/parity/iceless/ground-jump-source.json`
- `docs/parity/iceless/ground-jump-fix/README.md`
- `docs/parity/iceless/ceiling-source.json`
- `docs/parity/iceless/landing-source.json`
- `docs/parity/iceless/ladder-source.json`
- `docs/parity/x1-intro/player-air.md`
- `XSharp.Physics/VerticalPhysics.cs`
- `XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs`

## Open questions

- Static review of the pinned USA 1.0 image only. No emulator trace or running XSharp comparison was made. The Intro presentation note supplies context for poses on the relocated Rev 1 build.
- The motion records assume DB=$86 as in the ground-jump receipt. Their bytes were checked locally. Establishing DB on every possible caller and determining the sixth byte's purpose remain open.
- The fall entry at $81:8526 branches through bookkeeping before $81:8542. This note leaves its runtime result, the source of gravity overrides, external forces and changes to the threshold unmodeled.
- Fresh Jump during descent can divert to other actions. Helmet behavior, wall actions, the full ladder transition, collision resolution and animation timing require separate review. The arithmetic example assumes those paths do not intervene.
