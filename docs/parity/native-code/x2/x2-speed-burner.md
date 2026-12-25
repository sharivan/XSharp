# X2 — Speed Burner charged displacement and preemption

Static analysis of the pinned US X2 ROM. Action $5C seeds 48, action $5E seeds 24. Each accepted update adds signed VX to the entire 24-bit X position before testing the decremented byte for a negative result. With no interruptions and constant facing this gives 49 or 25 steps of 1141 subpixels, respectively 218 + 101/256 or 111 + 109/256 pixels in magnitude. The source retains the low VY byte with high byte $FF and does not integrate it in this step. Ground jump admission precedes the support test. Airborne +$2F clearing uses the intersection of contacts and the X fraction. A post-step actor request in either action depends on a script flag. These distinctions matter when comparing controller state as well as displacement.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Action and even byte index into the bank $08 dispatch table. $5C is the grounded run and $5E is the airborne run. | `08:962F`, `08:C664` |
| Player direct page | +$03 | 1 | Entry substate. Zero initializes, nonzero resumes, state changes clear the byte. | `08:AC7E`, `08:AC82`, `08:ACFD`, `08:AD01`, `08:C666` |
| Player direct page | +$04 | 3 | X with one fractional byte at +$04 and a little-endian integer at +$05..+$06. The fraction is also the mask operand in an airborne test. | `00:D9E6`, `00:D9EA`, `00:D9F6`, `00:D9FE`, `08:AD29` |
| Player direct page | +$0F | 1 | Animation record byte one. Bit 6 enables the variant-specific actor request on a surviving move. | `08:C6CD`, `08:ACF1`, `08:AD53` |
| Player direct page | +$14 | 2 | Animation record offset in the active animation data bank. Byte one becomes +$0F. | `08:C6C5`, `08:C6CB`, `08:C6D0` |
| Player direct page | +$1A | 2 | Signed little-endian horizontal velocity in 1/256 pixel units. Right is $0475 and left is $FB8B. | `08:AD9D`, `00:D9E8`, `00:D9EE` |
| Player direct page | +$1C | 2 | Stored vertical velocity. Only +$1D is overwritten with $FF at entry. Neither byte contributes to the charged X step. | `08:AC86`, `08:AD05` |
| Player direct page | +$20 | 2 | Descriptor offset loaded into X by the clearance test. Absolute indexed accesses use DBR. The routine replaces $B045 with $A153 on direct jump or support loss. | `08:ADA2`, `08:D5B7`, `08:C3C4` |
| Descriptor in DBR indexed by the word from player +$20 | +$05 | 4 | Relative bytes +5 and +6 supply the probe center. +7 offsets X in each direction. +8 is subtracted from Y before the extra two-pixel adjustment. | `08:D5B9`, `08:D5BD`, `08:D5C5`, `08:D5D9`, `08:D5ED` |
| Player direct page | +$29 | 2 | Byte X and Y offsets used by the three clearance queries, in that order. | `08:D5C3`, `08:D5C8`, `08:D5DC`, `08:D5F0` |
| Player direct page | +$2F | 1 | Set to 8 by support loss. Airborne action $5E clears it when +$5E AND +$04 is nonzero. Other uses are outside this review. | `08:BA2E`, `08:AD2D` |
| Player direct page | +$30 | 1 | Cleared before ground jump, support loss and both direct and timed recovery exits. | `08:ACBA`, `08:ACC8`, `08:ACE5`, `08:AD47` |
| Player direct page | +$37 | 1 | Held direction bits. Opposite input is $02 while facing right or $01 while facing left. | `08:ACE1`, `08:AD43` |
| Player direct page | +$3B | 1 | New input byte containing the grounded jump trigger in bit 7. | `08:ACAB`, `08:ACAD` |
| Player direct page | +$52 | 1 | Remaining counter seeded with $30 or $18. A negative byte after a successful step ends the run. | `08:ACA3`, `08:AD22`, `08:ACED`, `08:AD4F` |
| Player direct page | +$55 | 1 | Mode byte set to $10 on entry to either charged run. | `08:AC9F`, `08:AD1E` |
| Player direct page | +$5C | 2 | Unsigned horizontal speed in 1/256 pixel units, retained by the immediate recovery state writer. | `08:AD94` |
| Player direct page | +$5E | 1 | Contact masks $01 for right, $02 for left and $04 for support. The separate air-state intersection uses all eight bits. | `08:ACBF`, `08:ACD5`, `08:AD27`, `08:AD37`, `08:BA7B` |
| Player direct page | +$69 | 1 | Bit 6 is set facing right. The word read from +$68 sees it at bit 14, which is copied into V by BIT. | `08:AD96`, `08:ACCF`, `08:ACDB`, `08:AD31`, `08:AD3D` |
| Optional actor indexed by X on allocator success | +$0A | 2 | ID $0B followed by the requested ground ($01) or air ($02) variant. | `08:C240`, `08:C24D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9690` | `7E AC` | `08` | `08:AC7E` | `08:9631` | Word at $9634 + $5C in the program bank for ground movement. The selector is a byte offset, with stride two between neighboring entries. |
| `08:9692` | `FD AC` | `08` | `08:ACFD` | `08:9631` | Word at $9634 + $5E in the same bank for air movement. No bounds check occurs in the indirect jump. |
| `08:ACA6` | `8F AD` | `08` | `08:AD8F` | `08:ACA5` | Set charged ground velocity. |
| `08:AD25` | `8F AD` | `08` | `08:AD8F` | `08:AD24` | Set charged airborne velocity. |
| `08:ACB2` | `B5 D5 08` | encoded | `08:D5B5` | `08:ACB1` | Check clearance before admitting the fresh grounded jump. |
| `08:ACB8` | `BF C3` | `08` | `08:C3BF` | `08:ACB7` | Restore the descriptor before the jump. |
| `08:ACC6` | `BF C3` | `08` | `08:C3BF` | `08:ACC5` | Restore the descriptor before support loss. |
| `08:ACBD` | `C8 B9` | `08` | `08:B9C8` | `08:ACBC` | Transfer to the shared jump handler. |
| `08:ACCB` | `25 BA` | `08` | `08:BA25` | `08:ACCA` | Transfer to the support-loss action. |
| `08:ACEB` | `10 C6` | `08` | `08:C610` | `08:ACEA` | Ground X-only integration. |
| `08:AD4D` | `10 C6` | `08` | `08:C610` | `08:AD4C` | Air X-only integration. |
| `08:C611` | `E3 D9 00` | encoded | `00:D9E3` | `08:C610` | Long call to the signed X integrator. The operand includes the bank byte. |
| `08:ACE8` | `72 BA` | `08` | `08:BA72` | `08:ACE7` | Ground interruption or expiry. |
| `08:AD4A` | `79 BA` | `08` | `08:BA79` | `08:AD49` | Air interruption or expiry. |
| `08:BA77` | `64 C6` | `08` | `08:C664` | `08:BA76` | Request action $20. |
| `08:BA84` | `64 C6` | `08` | `08:C664` | `08:BA83` | Request action $56. |
| `08:ACF8` | `32 C2` | `08` | `08:C232` | `08:ACF7` | Ground post-step actor request. |
| `08:AD5A` | `32 C2` | `08` | `08:C232` | `08:AD59` | Air post-step actor request. |
| `08:C236` | `97 DA 00` | encoded | `00:DA97` | `08:C235` | Find an available actor slot. |
| `08:D5CB` | `60 CB` | `08` | `08:CB60` | `08:D5CA` | First jump clearance sample. |
| `08:D5DF` | `60 CB` | `08` | `08:CB60` | `08:D5DE` | Second jump clearance sample. |
| `08:D5F3` | `60 CB` | `08` | `08:CB60` | `08:D5F2` | Third jump clearance sample. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:962F

Dispatch the player action using an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Load +$02. Byte indices agree with the adjacent action and substate and the immediate byte loads in the selected routines, including LDX #$00 at $08:B97C.
08:9631   8   8   JMP ($9634,X)     ; Use a little-endian word in the current program bank. Offsets $5C and $5E select the two charged runs.
```

### 08:AC7E

Enter action $5C once and offer a jump before checking support.

```asm
; Source    M   X   Instruction       Interpretation
08:AC7E   8   8   LDX $03
08:AC80   8   8   BNE $08:ACA8      ; Skip initialization on subsequent updates. Both paths reach the pre-step call at $ACA8.
08:AC82   8   8   INC $03           ; Mark entry complete.
08:AC84   8   8   LDA #$FF
08:AC86   8   8   STA $1D           ; Overwrite only the high byte of native VY. +$1C survives.
08:AC88   8   8   STZ $64           ; Clear +$64 at startup.
08:AC8A   8   8   STZ $75           ; Reset the count used by $C1D0.
08:AC8C   8   8   LDA #$3A
08:AC8E   8   8   JSL $008549       ; Issue command $3A once.
08:AC92   8   8   JSR $B97C         ; Set up the player sprite selection before the animation call.
08:AC95   8   8   LDA #$13
08:AC97   8   8   CLC
08:AC98   8   8   ADC $6F           ; Form the animation selector $13 + offset +$6F.
08:AC9A   8   8   JSR $C65A         ; Initialize the selected animation via $C690.
08:AC9D   8   8   LDA #$10
08:AC9F   8   8   STA $55           ; Store $10. The jump dispatcher tests this byte before choosing the dash jump.
08:ACA1   8   8   LDA #$30
08:ACA3   8   8   STA $52           ; Seed 48. The first decrement occurs on this same pass if movement is admitted.
08:ACA5   8   8   JSR $AD8F         ; Install signed VX, unsigned speed and the charged configuration.
08:ACA8   8   8   JSR $C1D0         ; Run the conditional actor $31 request before jump and support checks.
08:ACAB   8   8   LDA $3B
08:ACAD   8   8   BIT #$80
08:ACAF   8   8   BEQ $08:ACBF      ; Skip jump admission when the newly pressed mask lacks $80.
08:ACB1   8   8   JSL $08D5B5       ; Test candidate clearance at up to three horizontal offsets.
08:ACB5   8   8   BCS $08:ACBF      ; Carry set rejects the jump and resumes the support test.
08:ACB7   8   8   JSR $C3BF         ; Restore descriptor word $A153.
08:ACBA   8   8   STZ $30           ; Clear +$30 before transferring control.
08:ACBC   8   8   JMP $B9C8         ; Jump takes priority. This path bypasses both X integration and timer decrement.
```

### 08:ACBF

Check support after a skipped or rejected jump.

```asm
; Source    M   X   Instruction       Interpretation
08:ACBF   8   8   LDA $5E
08:ACC1   8   8   BIT #$04
08:ACC3   8   8   BNE $08:ACCD      ; Contact bit 2 set continues the run. Otherwise take the unsupported exit.
08:ACC5   8   8   JSR $C3BF         ; Restore descriptor word $A153.
08:ACC8   8   8   STZ $30           ; Clear +$30 before leaving.
08:ACCA   8   8   JMP $BA25         ; Request $08 with +$2F = 8. No burn step is consumed.
```

### 08:ACCD

Use facing to select the wall mask and then the opposite held direction.

```asm
; Source    M   X   Instruction       Interpretation
08:ACCD   8   8   LDA #$01
08:ACCF   8   8   BIT $69
08:ACD1   8   8   BVS $08:ACD5      ; BIT copies +$69 bit 6 to V. Right keeps $01, left loads $02.
08:ACD3   8   8   LDA #$02
08:ACD5   8   8   BIT $5E
08:ACD7   8   8   BNE $08:ACE5      ; A nonzero intersection with the facing contact mask cancels before motion.
08:ACD9   8   8   LDA #$02
08:ACDB   8   8   BIT $69
08:ACDD   8   8   BVS $08:ACE1      ; Right keeps $02 for the opposite input. Left substitutes $01.
08:ACDF   8   8   LDA #$01
08:ACE1   8   8   BIT $37
08:ACE3   8   8   BEQ $08:ACEA      ; An unheld opposite direction admits the step. Holding it reaches the early exit.
08:ACE5   8   8   STZ $30           ; Clear +$30 here on either early cancellation or post-step expiry.
08:ACE7   8   8   JMP $BA72         ; Request $20 and reset the substate, leaving velocity and +$5C untouched here.
```

### 08:ACEA

Perform the grounded X step before expiring or advancing animation.

```asm
; Source    M   X   Instruction       Interpretation
08:ACEA   8   8   JSR $C610         ; Integrate signed VX into X through the thin $C610 wrapper.
08:ACED   8   8   DEC $52           ; Decrement one byte after motion. Zero still permits the next step.
08:ACEF   8   8   BMI $08:ACE5      ; Negative after decrement exits, including the 49th step from normal entry.
08:ACF1   8   8   BIT $0F
08:ACF3   8   8   BVC $08:ACFA      ; Skip the optional actor when current script flags lack bit 6.
08:ACF5   8   8   LDA #$01
08:ACF7   8   8   JSR $C232         ; Request actor $0B with variant $01.
08:ACFA   8   8   JMP $C65F         ; Advance the animation after the request.
```

### 08:ACFD

Enter action $5E and check cancellation without the grounded jump path.

```asm
; Source    M   X   Instruction       Interpretation
08:ACFD   8   8   LDX $03
08:ACFF   8   8   BNE $08:AD27      ; Subsequent updates enter at $AD27, after the three-byte JSR at $AD24.
08:AD01   8   8   INC $03           ; Mark airborne entry complete.
08:AD03   8   8   LDA #$FF
08:AD05   8   8   STA $1D           ; Set only the high byte of VY to $FF.
08:AD07   8   8   STZ $64           ; Clear +$64 once.
08:AD09   8   8   STZ $75           ; Clear +$75 once.
08:AD0B   8   8   LDA #$3A
08:AD0D   8   8   JSL $008549       ; Issue command $3A.
08:AD11   8   8   JSR $B97C         ; Select the player sprite as on ground.
08:AD14   8   8   LDA #$13
08:AD16   8   8   CLC
08:AD17   8   8   ADC $6F           ; Use $13 + offset +$6F for animation selection.
08:AD19   8   8   JSR $C65A         ; Initialize the animation.
08:AD1C   8   8   LDA #$10
08:AD1E   8   8   STA $55           ; Store the same $10 mode as ground.
08:AD20   8   8   LDA #$18
08:AD22   8   8   STA $52           ; Seed 24. No support gate is required for this action to move.
08:AD24   8   8   JSR $AD8F         ; Use the same signed speed setup as $5C.
08:AD27   8   8   LDA $5E           ; Load contact bits.
08:AD29   8   8   BIT $04           ; Opcode $24 is direct-page BIT. Test A against the X fraction at +$04, unlike the immediate mask at $ACC1.
08:AD2B   8   8   BEQ $08:AD2F      ; Skip clearing +$2F when the contact byte and fractional X share no set bit.
08:AD2D   8   8   STZ $2F           ; Clear +$2F on nonzero intersection before testing for interruption.
08:AD2F   8   8   LDA #$01
08:AD31   8   8   BIT $69
08:AD33   8   8   BVS $08:AD37      ; Facing right selects contact mask $01. Left selects $02.
08:AD35   8   8   LDA #$02
08:AD37   8   8   BIT $5E
08:AD39   8   8   BNE $08:AD47      ; Facing-wall contact cancels before displacement.
08:AD3B   8   8   LDA #$02
08:AD3D   8   8   BIT $69
08:AD3F   8   8   BVS $08:AD43      ; Right selects opposite input $02. Left selects $01.
08:AD41   8   8   LDA #$01
08:AD43   8   8   BIT $37
08:AD45   8   8   BEQ $08:AD4C      ; Advance only if the opposite input is clear. No jump button read occurs on this path.
08:AD47   8   8   STZ $30           ; Clear +$30 on early exit or expiry.
08:AD49   8   8   JMP $BA79         ; Choose recovery from contact bit 2 at exit.
```

### 08:AD4C

Perform the airborne X step and check for expiration.

```asm
; Source    M   X   Instruction       Interpretation
08:AD4C   8   8   JSR $C610         ; Integrate X only.
08:AD4F   8   8   DEC $52           ; Decrement the byte after motion.
08:AD51   8   8   BMI $08:AD47      ; Branch on a negative result. From 24, the 25th move takes this exit.
08:AD53   8   8   BIT $0F
08:AD55   8   8   BVC $08:AD5C      ; BIT +$0F supplies V from animation flag bit 6. Clear skips the actor request.
08:AD57   8   8   LDA #$02
08:AD59   8   8   JSR $C232         ; Request actor $0B with variant $02. The controlling test here uses the animation flag.
08:AD5C   8   8   JMP $C65F         ; Advance the animation on a surviving update.
```

### 08:AD8F

Set both velocity conventions and the charged configuration.

```asm
; Source    M   X   Instruction       Interpretation
08:AD8F   8   8   REP #$20          ; Widen the accumulator only. Index registers remain byte sized.
08:AD91  16   8   LDA #$0475
08:AD94  16   8   STA $5C           ; Store the unsigned base speed $0475 = 1141 in units of 1/256 pixel per update.
08:AD96  16   8   BIT $68           ; In word mode V receives bit 14, the same flag as +$69 bit 6 in byte mode.
08:AD98  16   8   BVS $08:AD9D      ; Right keeps positive $0475. Otherwise load the two's complement $FB8B.
08:AD9A  16   8   LDA #$FB8B
08:AD9D  16   8   STA $1A           ; Save the signed velocity used by the X integrator.
08:AD9F  16   8   LDA #$B045
08:ADA2  16   8   STA $20           ; Set descriptor offset $B045, later indexed through +$20 in jump admission.
08:ADA4  16   8   LDA #$9609
08:ADA7  16   8   STA $31           ; Store $9609 at +$31..+$32. Its interpretation is outside this trace.
08:ADA9  16   8   SEP #$20          ; Restore byte accumulator for the caller.
08:ADAB   8   8   RTS
```

### 08:C610

Bridge the local calls to the cross-bank X integrator.

```asm
; Source    M   X   Instruction       Interpretation
08:C610   8   8   JSL $00D9E3       ; JSL passes the current player direct page to $00:D9E3. Its PHP and PLP preserve the entry widths.
08:C614   8   8   RTS
```

### 00:D9E3

Add the low word and propagate carry for nonnegative VX.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP               ; Save processor flags so the caller resumes in its original mode.
00:D9E4   8   8   REP #$21          ; REP #$21 clears carry and selects a word accumulator.
00:D9E6  16   8   LDA $04           ; Read X fraction and low integer byte together.
00:D9E8  16   8   ADC $1A           ; Add the two-byte signed velocity as a raw word.
00:D9EA  16   8   STA $04           ; Write the low 16 bits of the sum.
00:D9EC  16   8   SEP #$20          ; Return to byte arithmetic without losing carry.
00:D9EE   8   8   BIT $1B           ; BIT tests the sign of the VX high byte and preserves carry.
00:D9F0   8   8   BMI $00:D9FA      ; Negative velocity requires sign extension by $FF.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; Nonnegative velocity increments the X high byte only on carry.
00:D9F6   8   8   STA $06           ; Store the high byte. No Y coordinate is read or written.
00:D9F8   8   8   PLP               ; Restore entry status after completing positive integration.
```

### 00:D9F9

Return to the charged movement wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; Return after PLP restored the byte-mode caller.
```

### 00:D9FA

Propagate a borrow for negative VX.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Add $FF plus carry from the low word. Without carry the high byte decreases by one, otherwise it is unchanged modulo 256.
00:D9FE   8   8   STA $06           ; Store the high byte of the 24-bit X coordinate.
00:DA00   8   8   PLP               ; Restore flags and widths.
```

### 00:DA01

Return on the negative velocity path.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; The wrapper resumes at $08:C614.
```

### 08:D5B5

Evaluate the grounded jump clearance gate before any burner displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:D5B5   8   8   REP #$10          ; Widen index registers for descriptor access while keeping byte arithmetic.
08:D5B7   8  16   LDX $20           ; Load the offset from +$20 into X. Indexed absolute accesses use the current data bank.
08:D5B9   8  16   LDA $0006,X
08:D5BC   8  16   SEC
08:D5BD   8  16   SBC $0008,X
08:D5C0   8  16   SEC
08:D5C1   8  16   SBC #$02
08:D5C3   8  16   STA $2A           ; Store probe Y as byte [+6] minus [+8] minus 2 from the descriptor.
08:D5C5   8  16   LDA $0005,X
08:D5C8   8  16   STA $29           ; Start with X at descriptor byte [+5].
08:D5CA   8  16   JSR $CB60         ; Query the probe at the current +$29 and +$2A.
08:D5CD   8  16   AND #$3F          ; Classify the low six bits.
08:D5CF   8  16   CMP #$33
08:D5D1   8  16   BCS $08:D5F9      ; A result at least $33 immediately selects the high-class handling path.
08:D5D3   8  16   LDX $20
08:D5D5   8  16   LDA $0005,X
08:D5D8   8  16   CLC
08:D5D9   8  16   ADC $0007,X
08:D5DC   8  16   STA $29           ; Next use descriptor [+5] plus [+7].
08:D5DE   8  16   JSR $CB60         ; Query the second probe with the same Y.
08:D5E1   8  16   AND #$3F
08:D5E3   8  16   CMP #$33
08:D5E5   8  16   BCS $08:D5F9      ; Early high-class results stop the remaining probes.
08:D5E7   8  16   LDX $20
08:D5E9   8  16   LDA $0005,X
08:D5EC   8  16   SEC
08:D5ED   8  16   SBC $0007,X
08:D5F0   8  16   STA $29           ; Last use descriptor [+5] minus [+7].
08:D5F2   8  16   JSR $CB60         ; Query the third probe.
08:D5F5   8  16   AND #$3F
08:D5F7   8  16   CMP #$33          ; Compare the masked result with $33. Carry feeds the common decision.
08:D5F9   8  16   SEP #$10          ; Restore byte indexes without changing carry.
08:D5FB   8   8   BCC $08:D60B      ; A below-threshold third result returns with carry clear, permitting the jump.
08:D5FD   8   8   CMP #$3C
08:D5FF   8   8   BNE $08:D60A      ; High-class values other than $3C set carry and deny the jump.
08:D601   8   8   LDA $1FD0
08:D604   8   8   BIT #$01
08:D606   8   8   BEQ $08:D60A      ; Class $3C requires bit 0 at $1FD0. A zero bit rejects the jump.
08:D608   8   8   CLC               ; The exception returns clear immediately, including when a later candidate was never probed.
08:D609   8   8   RTL
```

### 08:D60A

Return the clearance result in carry.

```asm
; Source    M   X   Instruction       Interpretation
08:D60A   8   8   SEC               ; Set carry for denial. The low-class branch reaches RTL directly.
08:D60B   8   8   RTL               ; The $ACB5 branch tests carry, not the returned accumulator.
```

### 08:C3BF

Replace the charged descriptor on a ground jump or support loss.

```asm
; Source    M   X   Instruction       Interpretation
08:C3BF   8   8   REP #$20
08:C3C1  16   8   LDA #$A153
08:C3C4  16   8   STA $20           ; Write the word $A153 to +$20, replacing $B045.
08:C3C6  16   8   SEP #$20          ; Restore the byte accumulator before returning.
08:C3C8   8   8   RTS
```

### 08:BA25

Take the support-loss transition.

```asm
; Source    M   X   Instruction       Interpretation
08:BA25   8   8   SEP #$30
08:BA27   8   8   LDA #$08
08:BA29   8   8   JSR $C664         ; Request action $08 and clear the substate.
08:BA2C   8   8   LDA #$08
08:BA2E   8   8   STA $2F           ; Set +$2F to 8. This handler does not move X or replace +$5C.
08:BA30   8   8   RTS
```

### 08:BA72

Request grounded recovery.

```asm
; Source    M   X   Instruction       Interpretation
08:BA72   8   8   SEP #$30
08:BA74   8   8   LDA #$20
08:BA76   8   8   JMP $C664         ; Tail-call the state writer with action $20.
```

### 08:BA79

Select grounded or aerial recovery from $5E.

```asm
; Source    M   X   Instruction       Interpretation
08:BA79   8   8   SEP #$30
08:BA7B   8   8   LDA $5E
08:BA7D   8   8   BIT #$04          ; Immediate BIT #$04 tests support here. This differs from the direct-page operand at $AD29.
08:BA7F   8   8   BNE $08:BA72      ; Supported exits use the ground recovery handler.
08:BA81   8   8   LDA #$56
08:BA83   8   8   JMP $C664         ; Otherwise request $56 through the state writer.
```

### 08:C664

Write the next action without touching movement registers.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store the action byte.
08:C666   8   8   STZ $03           ; Clear its substate to force initialization on the next dispatch.
08:C668   8   8   RTS
```

### 08:C232

Save the post-motion variant and try to allocate an actor.

```asm
; Source    M   X   Instruction       Interpretation
08:C232   8   8   STA $0000         ; Save variant $01 for ground or $02 for air in absolute scratch $0000.
08:C235   8   8   JSL $00DA97       ; Allocate via $00:DA97. It returns with byte accumulator and word X via $00:DAAC or $00:DAFF.
```

### 08:C239

Initialize an optional actor only when the allocation succeeded.

```asm
; Source    M   X   Instruction       Interpretation
08:C239   8  16   BNE $08:C250      ; Nonzero means no slot was found. Skip all actor writes and restore byte indexes.
08:C23B   8  16   INC $0000,X       ; Increment the free slot's first byte.
08:C23E   8  16   LDA #$0B
08:C240   8  16   STA $000A,X       ; Set actor ID $0B at slot +$0A.
08:C243   8  16   LDA $A2
08:C245   8  16   ORA $69
08:C247   8  16   STA $0011,X       ; Save the bitwise union of player +$A2 and +$69 at slot +$11.
08:C24A   8  16   LDA $0000
08:C24D   8  16   STA $000B,X       ; Store the saved ground or air variant at slot +$0B.
08:C250   8  16   SEP #$10          ; Restore byte indexes before returning.
08:C252   8   8   RTS
```

### 08:C6C3

Identify the script source of the post-step flag on the animation initialization path.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C3  16  16   SEP #$30          ; The $C690 initialization entry used REP #$30. The advance path also joins here with byte indexes. SEP #$30 makes both widths byte sized.
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Load the duration from byte zero of the current animation record.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y       ; Read byte one with Y = 1 through the animation pointer at +$14.
08:C6CD   8   8   STA $0F           ; Write that script byte to +$0F. Both charged runs use its bit 6.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Store byte two of the record.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set its high bit.
08:C6D8   8   8   PLB               ; Restore the prior data bank.
08:C6D9   8   8   PLP               ; Restore the entry processor status.
```

### 08:C6DA

Return from the animation routine.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; On the charged setup path the saved entry flags select byte accumulator and indexes.
```

## Sources

- `docs/parity/x2-speed-burner/README.md`
- `EnemyExtractor/PlayerWeaponExtractor.SpeedBurner.cs`
- `XSharpShared/Engine/Players/X2/X2SpeedBurnerDashControl.cs`
- `XSharp/Engine/Entities/PlayerSpeedBurner.cs`
- `XSharp.Tests/X2SpeedBurnerTests.cs`

## Open questions

- Static analysis only. Distances assume binary arithmetic and no external position correction, collision response or state change. No emulator or gameplay test was run.
- An update reaching $AD29 with contact $04 and X fraction $00 skips the clear. The same contact with fraction $04 performs it. Whether this affects a particular movie or was intended is unresolved.
- The actor $0B request here is gated by script bit 6. The airborne code reviewed here contains no fresh-jump test. Other sources of jump effects and the actor's later behavior are outside the review.
- Descriptor accesses depend on DBR. The current bank value, meanings of individual probe classes, $9609 configuration word and later recovery updates are not established by this slice.
