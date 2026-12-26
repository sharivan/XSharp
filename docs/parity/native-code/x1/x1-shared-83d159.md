# X1 — Vile’s two Ride Armors, pursuit, punch, jump reversal and fall

X1 USA v1.0, $83:D159 at headerless file offset $01D159. Intro $32 actions $06, $08, $0A and $14 have counterparts at $83:E9C4 (file $01E9C4) and following for fortress $67 actions $02, $04, $06 and $10. Both act in M8/X8 with DBR $86, D at the slot and decimal mode clear. The paired code uses the same distances, signed subpixel speeds and animation group $52. Pursuit samples the range on both sides of movement. Punch samples the countdown on entry. Jump reads the high byte of a 16-bit BIT spanning the animation marker. Fall clamps speed before subtracting gravity.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Even action displacement. The range-crossing store leaves substep one intact. | `83:D18B`, `83:E9F6` |
| Actor direct page | +$03 | 1 | Walk, jump and fall use 0 and 1. Punch selects 0, 2 and 4. | `83:D159`, `83:D1AD`, `83:D1BA`, `83:D1D9`, `83:D1EF`, `83:D36C`, `83:E9C4`, `83:EA18`, `83:EA25`, `83:EA44`, `83:EA5A`, `83:EBD7` |
| Actor direct page | +$0F | 1 | Animation marker. Bits 0 and 1 select walk commands. Bit 7 ends the punch. | `83:D19E`, `83:D1DC`, `83:EA09`, `83:EA47` |
| Actor direct page | +$10 | 1 | One-shot reversal in bit 7. BIT reads this as the high byte of +$0F. | `83:D1F9`, `83:D20C`, `83:EA64`, `83:EA77` |
| Actor direct page | +$1A | 2 | Signed horizontal speed in subpixels per update. The jump preserves magnitude. | `83:D1F7`, `83:D201`, `83:EA62`, `83:EA6C` |
| Actor direct page | +$1C | 2 | Signed upward speed. The high byte alone controls the jump sign test. | `83:D16B`, `83:D16D`, `83:D206`, `83:D21F`, `83:D388`, `83:D38C`, `83:E9D6`, `83:E9D8`, `83:EA71`, `83:EA8A`, `83:EBF3`, `83:EBF7` |
| Actor direct page | +$2B | 1 | Latched contact flags. Floor $04 and ceiling $08 are distinct. | `83:D165`, `83:D223`, `83:D378`, `83:E9D0`, `83:EA8E`, `83:EBE3` |
| Actor direct page | +$34 | 1 | Punch delay. Decremented on the same visit as initialization. | `83:D1C5`, `83:D1CD`, `83:EA30`, `83:EA38` |
| Low WRAM | $0000 | 1 | Range byte before the walk step. The later comparison helper reuses this scratch. | `83:D17A`, `83:D184`, `83:E9E5`, `83:E9EF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D042` | `59 D1` | `83` | `83:D159` | `83:CFB6` | Intro $32 action $06, walk. |
| `83:D044` | `AD D1` | `83` | `83:D1AD` | `83:CFB6` | Intro $32 action $08, punch. |
| `83:D046` | `EF D1` | `83` | `83:D1EF` | `83:CFB6` | Intro $32 action $0A, jump. |
| `83:D050` | `6C D3` | `83` | `83:D36C` | `83:CFB6` | Intro $32 action $14, fall. |
| `83:D1B2` | `B8 D1` | `83` | `83:D1B8` | `83:D1AF` | Intro $32 punch entry. |
| `83:D1B4` | `CD D1` | `83` | `83:D1CD` | `83:D1AF` | Intro $32 punch wait. |
| `83:D1B6` | `DC D1` | `83` | `83:D1DC` | `83:D1AF` | Intro $32 punch attack. |
| `83:D162` | `07 8F 84` | encoded | `84:8F07` | `83:D161` | Intro $32 sequence setup. |
| `83:D1CA` | `07 8F 84` | encoded | `84:8F07` | `83:D1C9` | Intro $32 sequence setup. |
| `83:D1D4` | `07 8F 84` | encoded | `84:8F07` | `83:D1D3` | Intro $32 sequence setup. |
| `83:D21C` | `07 8F 84` | encoded | `84:8F07` | `83:D21B` | Intro $32 sequence setup. |
| `83:D375` | `07 8F 84` | encoded | `84:8F07` | `83:D374` | Intro $32 sequence setup. |
| `83:D172` | `F1 86` | `83` | `83:86F1` | `83:D171` | Intro $32 action and substep setter. |
| `83:D1E3` | `F1 86` | `83` | `83:86F1` | `83:D1E2` | Intro $32 action and substep setter. |
| `83:D22C` | `F1 86` | `83` | `83:86F1` | `83:D22B` | Intro $32 action and substep setter. |
| `83:D381` | `F1 86` | `83` | `83:86F1` | `83:D380` | Intro $32 action and substep setter. |
| `83:D178` | `E7 D6` | `83` | `83:D6E7` | `83:D177` | Intro $32 range classifier. |
| `83:D182` | `E7 D6` | `83` | `83:D6E7` | `83:D181` | Intro $32 range classifier. |
| `83:D19B` | `EA 8E 84` | encoded | `84:8EEA` | `83:D19A` | Intro $32 advance animation. |
| `83:D1E9` | `EA 8E 84` | encoded | `84:8EEA` | `83:D1E8` | Intro $32 advance animation. |
| `83:D1AB` | `55 D7` | `83` | `83:D755` | `83:D1AA` | Intro $32 late capture gate. |
| `83:D1ED` | `55 D7` | `83` | `83:D755` | `83:D1EC` | Intro $32 late capture gate. |
| `83:D22F` | `74 81 82` | encoded | `82:8174` | `83:D22E` | Intro $32 gravity and fixed-point motion. |
| `83:D391` | `74 81 82` | encoded | `82:8174` | `83:D390` | Intro $32 gravity and fixed-point motion. |
| `83:D1A7` | `A2 88 80` | encoded | `80:88A2` | `83:D1A6` | Intro $32 command queue. |
| `83:D211` | `A2 88 80` | encoded | `80:88A2` | `83:D210` | Intro $32 command queue. |
| `83:D175` | `17 CB` | `83` | `83:CB17` | `83:D174` | Intro $32 pursuit velocity. |
| `83:D17E` | `3E 82 82` | encoded | `82:823E` | `83:D17D` | Intro $32 fractional X integration. |
| `83:D193` | `2B CB` | `83` | `83:CB2B` | `83:D192` | Intro $32 distance comparison. |
| `83:D198` | `14 D7` | `83` | `83:D714` | `83:D197` | Intro $32 low-HP gate. |
| `83:D1BD` | `86 90 84` | encoded | `84:9086` | `83:D1BC` | Intro $32 next random value. |
| `83:D1E6` | `6C CB` | `83` | `83:CB6C` | `83:D1E5` | Intro $32 punch contact. |
| `83:D217` | `18 CD` | `83` | `83:CD18` | `83:D216` | Intro $32 linked effect request. |
| `83:E8C8` | `C4 E9` | `83` | `83:E9C4` | `83:E868` | Fortress $67 action $02, walk. |
| `83:E8CA` | `18 EA` | `83` | `83:EA18` | `83:E868` | Fortress $67 action $04, punch. |
| `83:E8CC` | `5A EA` | `83` | `83:EA5A` | `83:E868` | Fortress $67 action $06, jump. |
| `83:E8D6` | `D7 EB` | `83` | `83:EBD7` | `83:E868` | Fortress $67 action $10, fall. |
| `83:EA1D` | `23 EA` | `83` | `83:EA23` | `83:EA1A` | Fortress $67 punch entry. |
| `83:EA1F` | `38 EA` | `83` | `83:EA38` | `83:EA1A` | Fortress $67 punch wait. |
| `83:EA21` | `47 EA` | `83` | `83:EA47` | `83:EA1A` | Fortress $67 punch attack. |
| `83:E9CD` | `07 8F 84` | encoded | `84:8F07` | `83:E9CC` | Fortress $67 sequence setup. |
| `83:EA35` | `07 8F 84` | encoded | `84:8F07` | `83:EA34` | Fortress $67 sequence setup. |
| `83:EA3F` | `07 8F 84` | encoded | `84:8F07` | `83:EA3E` | Fortress $67 sequence setup. |
| `83:EA87` | `07 8F 84` | encoded | `84:8F07` | `83:EA86` | Fortress $67 sequence setup. |
| `83:EBE0` | `07 8F 84` | encoded | `84:8F07` | `83:EBDF` | Fortress $67 sequence setup. |
| `83:E9DD` | `F1 86` | `83` | `83:86F1` | `83:E9DC` | Fortress $67 action and substep setter. |
| `83:EA4E` | `F1 86` | `83` | `83:86F1` | `83:EA4D` | Fortress $67 action and substep setter. |
| `83:EA97` | `F1 86` | `83` | `83:86F1` | `83:EA96` | Fortress $67 action and substep setter. |
| `83:EBEC` | `F1 86` | `83` | `83:86F1` | `83:EBEB` | Fortress $67 action and substep setter. |
| `83:E9E3` | `55 EE` | `83` | `83:EE55` | `83:E9E2` | Fortress $67 range classifier. |
| `83:E9ED` | `55 EE` | `83` | `83:EE55` | `83:E9EC` | Fortress $67 range classifier. |
| `83:EA06` | `EA 8E 84` | encoded | `84:8EEA` | `83:EA05` | Fortress $67 advance animation. |
| `83:EA54` | `EA 8E 84` | encoded | `84:8EEA` | `83:EA53` | Fortress $67 advance animation. |
| `83:EA16` | `C3 EE` | `83` | `83:EEC3` | `83:EA15` | Fortress $67 late capture gate. |
| `83:EA58` | `C3 EE` | `83` | `83:EEC3` | `83:EA57` | Fortress $67 late capture gate. |
| `83:EA9A` | `74 81 82` | encoded | `82:8174` | `83:EA99` | Fortress $67 gravity and fixed-point motion. |
| `83:EBFC` | `74 81 82` | encoded | `82:8174` | `83:EBFB` | Fortress $67 gravity and fixed-point motion. |
| `83:EA12` | `A2 88 80` | encoded | `80:88A2` | `83:EA11` | Fortress $67 command queue. |
| `83:EA7C` | `A2 88 80` | encoded | `80:88A2` | `83:EA7B` | Fortress $67 command queue. |
| `83:E9E0` | `17 CB` | `83` | `83:CB17` | `83:E9DF` | Fortress $67 pursuit velocity. |
| `83:E9E9` | `3E 82 82` | encoded | `82:823E` | `83:E9E8` | Fortress $67 fractional X integration. |
| `83:E9FE` | `2B CB` | `83` | `83:CB2B` | `83:E9FD` | Fortress $67 distance comparison. |
| `83:EA03` | `82 EE` | `83` | `83:EE82` | `83:EA02` | Fortress $67 low-HP gate. |
| `83:EA28` | `86 90 84` | encoded | `84:9086` | `83:EA27` | Fortress $67 next random value. |
| `83:EA51` | `6C CB` | `83` | `83:CB6C` | `83:EA50` | Fortress $67 punch contact. |
| `83:EA82` | `18 CD` | `83` | `83:CD18` | `83:EA81` | Fortress $67 linked effect request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:CFB4

Intro $32 active selector.

```asm
; Source    M   X   Instruction       Interpretation
83:CFB4   8   8   LDX $02           ; Load the current even byte offset.
83:CFB6   8   8   JSR ($D03C,X)     ; Call the 16-bit address from the program bank.
```

### 83:D159

Intro $32 walk setup and floor gate.

```asm
; Source    M   X   Instruction       Interpretation
83:D159   8   8   LDX $03           ; Load the substep. Zero selects the initial visit.
83:D15B   8   8   BNE $83:D165      ; A nonzero value skips animation initialization.
83:D15D   8   8   INC $03           ; Persist one as the active walking substep.
83:D15F   8   8   LDA #$00          ; Use group $52 selector zero.
83:D161   8   8   JSL $848F07       ; Start the walking sequence.
83:D165   8   8   LDA $2B           ; Examine the previous contact mask.
83:D167   8   8   BIT #$04          ; Floor contact is bit 2.
83:D169   8   8   BNE $83:D174      ; With a floor, choose direction before moving.
83:D16B   8   8   STZ $1C           ; Clear both bytes of upward speed.
83:D16D   8   8   STZ $1D
83:D16F   8   8   LDA #$14          ; Request fall $14 without stepping this visit.
83:D171   8   8   JMP $86F1         ; Reset the substep and skip the capture gate.
```

### 83:D174

Intro $32 pursuit and post-movement near gate.

```asm
; Source    M   X   Instruction       Interpretation
83:D174   8   8   JSR $CB17         ; Refresh +$33, set vx to +376 or −376 subpixels towards the player.
83:D177   8   8   JSR $D6E7         ; Classify integer separation before moving.
83:D17A   8   8   STX $0000         ; Save the range offset in absolute scratch, outside the actor.
83:D17D   8   8   JSL $82823E       ; Add the signed horizontal speed including the fraction.
83:D181   8   8   JSR $D6E7         ; Classify again using the new integer X.
83:D184   8   8   CPX $0000         ; Set Z if the two range offsets match.
83:D187   8   8   BEQ $83:D18D      ; Keep the walk on equal offsets, subject to the independent near gate.
83:D189   8   8   LDA #$04          ; A change initially requests decision $04.
83:D18B   8   8   STA $02           ; Only +$02 is overwritten. A far-to-middle crossing retains substep one.
83:D18D   8   8   LDA #$00
83:D18F   8   8   XBA               ; Clear the hidden accumulator high byte for a 16-bit argument.
83:D190   8   8   LDA #$20          ; Pass threshold 32.
83:D192   8   8   JSR $CB2B         ; Compare absolute displacement with that threshold. Scratch $0000 is now free.
83:D195   8   8   BCS $83:D19A      ; Carry set at 32 and above keeps the current result.
83:D197   8   8   JMP $D714         ; Below 32 choose punch $08 or low-HP retreat $18. This tail bypasses capture.
```

### 83:D19A

Intro $32 walk marker and late capture test.

```asm
; Source    M   X   Instruction       Interpretation
83:D19A   8   8   JSL $848EEA       ; Advance group $52 before reading the marker.
83:D19E   8   8   LDA $0F
83:D1A0   8   8   AND #$03          ; Only the two least significant bits participate.
83:D1A2   8   8   BEQ $83:D1AA      ; Skip the command on marker zero.
83:D1A4   8   8   ORA #$38          ; Form command $39 or $3A on ordinary visits 12 and 36.
83:D1A6   8   8   JSL $8088A2       ; Submit one command. Device effects are outside the probe.
83:D1AA   8   8   JMP $D755         ; Run the readiness check even if the next action has changed.
```

### 83:D1AD

Intro $32 punch substeps.

```asm
; Source    M   X   Instruction       Interpretation
83:D1AD   8   8   LDX $03           ; Read an even byte offset.
83:D1AF   8   8   JMP ($D1B2,X)     ; The bank-local dispatch does not push a new return.
```

### 83:D1B8

Intro $32 punch windup entry.

```asm
; Source    M   X   Instruction       Interpretation
83:D1B8   8   8   LDA #$02          ; Advance directly to the wait row.
83:D1BA   8   8   STA $03
83:D1BC   8   8   JSL $849086       ; Draw once, including when HP later changes.
83:D1C0   8   8   AND #$0F          ; Retain values 0–15.
83:D1C2   8   8   CLC               ; Force carry clear before the addition.
83:D1C3   8   8   ADC #$0F          ; The initial count is 15–30.
83:D1C5   8   8   STA $34           ; Store the byte before animation setup.
83:D1C7   8   8   LDA #$02
83:D1C9   8   8   JSL $848F07       ; Start selector two, then fall straight into DEC.
```

### 83:D1CD

Intro $32 punch wait, including the entry visit.

```asm
; Source    M   X   Instruction       Interpretation
83:D1CD   8   8   DEC $34           ; Decrement on every visit. The first returned count is 14–29.
83:D1CF   8   8   BNE $83:D1DB      ; A nonzero result returns without advancing the sequence.
83:D1D1   8   8   LDA #$01          ; Selector one is the actual attack.
83:D1D3   8   8   JSL $848F07
83:D1D7   8   8   LDA #$04          ; Store substep four on expiry.
83:D1D9   8   8   STA $03
83:D1DB   8   8   RTS               ; Even the expiry visit returns without checking capture.
```

### 83:D1DC

Intro $32 punch completion check.

```asm
; Source    M   X   Instruction       Interpretation
83:D1DC   8   8   LDA $0F           ; Read the marker before the hitbox or animation changes.
83:D1DE   8   8   BPL $83:D1E5      ; N clear permits an active visit.
83:D1E0   8   8   LDA #$04          ; Terminal entry requests decision $04.
83:D1E2   8   8   JMP $86F1         ; Return through the setter without testing readiness.
```

### 83:D1E5

Intro $32 active punch.

```asm
; Source    M   X   Instruction       Interpretation
83:D1E5   8   8   JSR $CB6C         ; $83:CB6C tests bit 6 and uses bits 4–5 to select a temporary box. Its damage byte is three.
83:D1E8   8   8   JSL $848EEA       ; Advance after the contact attempt. The active row lasts 24 visits in this sequence.
83:D1EC   8   8   JMP $D755         ; Allow capture after each active visit, including the one exposing the terminal marker.
```

### 83:D1EF

Intro $32 jump initiation. M16 reads +$0F and +$10 as a single word.

```asm
; Source    M   X   Instruction       Interpretation
83:D1EF   8   8   LDX $03           ; Check whether this jump has already launched.
83:D1F1   8   8   BNE $83:D21F      ; Continuation does not revisit the reversal flag.
83:D1F3   8   8   INC $03           ; Store substep one.
83:D1F5   8   8   REP #$20          ; Widen the accumulator only.
83:D1F7  16   8   LDA $1A           ; Reuse the previous signed horizontal speed.
83:D1F9  16   8   BIT $0F           ; N comes from +$10 bit 7. The marker sign at +$0F cannot select this branch.
83:D1FB  16   8   BPL $83:D201      ; When the flag is clear, preserve both speed bytes.
83:D1FD  16   8   EOR #$FFFF        ; Complement the speed.
83:D200  16   8   INC A             ; Complete the two’s-complement reversal.
83:D201  16   8   STA $1A           ; Persist the resulting vx.
83:D203  16   8   LDA #$0553        ; Start with upward speed 1363 before gravity.
83:D206  16   8   STA $1C
83:D208  16   8   SEP #$20          ; Restore M8 before clearing a byte flag.
83:D20A   8   8   LDA #$80          ; Only the high bit is consumed.
83:D20C   8   8   TRB $10           ; Clear +$10 bit 7 and preserve the others.
83:D20E   8   8   LDA #$38
83:D210   8   8   JSL $8088A2       ; Request command $38 once.
83:D214   8   8   LDA #$0C
83:D216   8   8   JSR $CD18         ; Request linked effect $2C/$0C through the existing helper.
83:D219   8   8   LDA #$03          ; Select sequence three.
83:D21B   8   8   JSL $848F07       ; Initialize the jump and continue into the first movement test.
```

### 83:D21F

Intro $32 jump termination, before gravity.

```asm
; Source    M   X   Instruction       Interpretation
83:D21F   8   8   LDA $1D           ; Read the high byte of the signed upward speed.
83:D221   8   8   BMI $83:D229      ; A prior negative result requests fall immediately.
83:D223   8   8   LDA $2B
83:D225   8   8   BIT #$08          ; Ceiling contact is bit 3.
83:D227   8   8   BEQ $83:D22E      ; Move only if both exit conditions are clear.
83:D229   8   8   LDA #$14          ; Request fall $14.
83:D22B   8   8   JMP $86F1         ; Skip both motion and the readiness check on transition.
```

### 83:D22E

Intro $32 airborne integration.

```asm
; Source    M   X   Instruction       Interpretation
83:D22E   8   8   JSL $828174       ; Apply gravity 64 before movement. Upward speed becomes 1299 on launch.
83:D232   8   8   RTS               ; Return without a capture check.
```

### 83:D36C

Intro $32 fall entry and landing.

```asm
; Source    M   X   Instruction       Interpretation
83:D36C   8   8   LDX $03           ; Test substep before setup.
83:D36E   8   8   BNE $83:D378      ; Keep the current sequence on later visits.
83:D370   8   8   INC $03           ; Arm the falling substep.
83:D372   8   8   LDA #$03          ; Initialize selector three even on the first grounded visit.
83:D374   8   8   JSL $848F07
83:D378   8   8   LDA $2B           ; Read the previous contact result.
83:D37A   8   8   BIT #$04
83:D37C   8   8   BEQ $83:D383      ; No floor permits another step.
83:D37E   8   8   LDA #$16          ; With a floor, select landing $16 as covered in x1-shared-8382ff.
83:D380   8   8   JMP $86F1         ; Return without adding motion or gravity.
```

### 83:D383

Intro $32 fall speed limit.

```asm
; Source    M   X   Instruction       Interpretation
83:D383   8   8   REP #$20          ; Widen A for the speed word.
83:D385  16   8   LDA #$FA80        ; $FA80 represents −1408 subpixels in the upward convention.
83:D388  16   8   CMP $1C           ; Compute flags for −1408 minus current speed.
83:D38A  16   8   BMI $83:D38E      ; Test N only. Within the observed movement range this skips the clamp for speeds above −1408.
83:D38C  16   8   STA $1C           ; Set the downward limit before integration.
83:D38E  16   8   SEP #$20          ; Return to M8.
83:D390   8   8   JSL $828174       ; Subtract 64, giving −1472 at the saturated step.
83:D394   8   8   RTS               ; Return with both widths at eight.
```

### 83:E866

Fortress $67 active selector.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02           ; Load the current even byte offset.
83:E868   8   8   JSR ($E8C6,X)     ; Call the 16-bit address from the program bank.
```

### 83:E9C4

Fortress $67 walk setup and floor gate.

```asm
; Source    M   X   Instruction       Interpretation
83:E9C4   8   8   LDX $03           ; Load the substep. Zero selects the initial visit.
83:E9C6   8   8   BNE $83:E9D0      ; A nonzero value skips animation initialization.
83:E9C8   8   8   INC $03           ; Persist one as the active walking substep.
83:E9CA   8   8   LDA #$00          ; Use group $52 selector zero.
83:E9CC   8   8   JSL $848F07       ; Start the walking sequence.
83:E9D0   8   8   LDA $2B           ; Examine the previous contact mask.
83:E9D2   8   8   BIT #$04          ; Floor contact is bit 2.
83:E9D4   8   8   BNE $83:E9DF      ; With a floor, choose direction before moving.
83:E9D6   8   8   STZ $1C           ; Clear both bytes of upward speed.
83:E9D8   8   8   STZ $1D
83:E9DA   8   8   LDA #$10          ; Request fall $10 without stepping this visit.
83:E9DC   8   8   JMP $86F1         ; Reset the substep and skip the capture gate.
```

### 83:E9DF

Fortress $67 pursuit and post-movement near gate.

```asm
; Source    M   X   Instruction       Interpretation
83:E9DF   8   8   JSR $CB17         ; Refresh +$33, set vx to +376 or −376 subpixels towards the player.
83:E9E2   8   8   JSR $EE55         ; Classify integer separation before moving.
83:E9E5   8   8   STX $0000         ; Save the range offset in absolute scratch, outside the actor.
83:E9E8   8   8   JSL $82823E       ; Add the signed horizontal speed including the fraction.
83:E9EC   8   8   JSR $EE55         ; Classify again using the new integer X.
83:E9EF   8   8   CPX $0000         ; Set Z if the two range offsets match.
83:E9F2   8   8   BEQ $83:E9F8      ; Keep the walk on equal offsets, subject to the independent near gate.
83:E9F4   8   8   LDA #$00          ; A change initially requests decision $00.
83:E9F6   8   8   STA $02           ; Only +$02 is overwritten. A far-to-middle crossing retains substep one.
83:E9F8   8   8   LDA #$00
83:E9FA   8   8   XBA               ; Clear the hidden accumulator high byte for a 16-bit argument.
83:E9FB   8   8   LDA #$20          ; Pass threshold 32.
83:E9FD   8   8   JSR $CB2B         ; Compare absolute displacement with that threshold. Scratch $0000 is now free.
83:EA00   8   8   BCS $83:EA05      ; Carry set at 32 and above keeps the current result.
83:EA02   8   8   JMP $EE82         ; Below 32 choose punch $04 or low-HP retreat $14. This tail bypasses capture.
```

### 83:EA05

Fortress $67 walk marker and late capture test.

```asm
; Source    M   X   Instruction       Interpretation
83:EA05   8   8   JSL $848EEA       ; Advance group $52 before reading the marker.
83:EA09   8   8   LDA $0F
83:EA0B   8   8   AND #$03          ; Only the two least significant bits participate.
83:EA0D   8   8   BEQ $83:EA15      ; Skip the command on marker zero.
83:EA0F   8   8   ORA #$38          ; Form command $39 or $3A on ordinary visits 12 and 36.
83:EA11   8   8   JSL $8088A2       ; Submit one command. Device effects are outside the probe.
83:EA15   8   8   JMP $EEC3         ; Run the readiness check even if the next action has changed.
```

### 83:EA18

Fortress $67 punch substeps.

```asm
; Source    M   X   Instruction       Interpretation
83:EA18   8   8   LDX $03           ; Read an even byte offset.
83:EA1A   8   8   JMP ($EA1D,X)     ; The bank-local dispatch does not push a new return.
```

### 83:EA23

Fortress $67 punch windup entry.

```asm
; Source    M   X   Instruction       Interpretation
83:EA23   8   8   LDA #$02          ; Advance directly to the wait row.
83:EA25   8   8   STA $03
83:EA27   8   8   JSL $849086       ; Draw once, including when HP later changes.
83:EA2B   8   8   AND #$0F          ; Retain values 0–15.
83:EA2D   8   8   CLC               ; Force carry clear before the addition.
83:EA2E   8   8   ADC #$0F          ; The initial count is 15–30.
83:EA30   8   8   STA $34           ; Store the byte before animation setup.
83:EA32   8   8   LDA #$02
83:EA34   8   8   JSL $848F07       ; Start selector two, then fall straight into DEC.
```

### 83:EA38

Fortress $67 punch wait, including the entry visit.

```asm
; Source    M   X   Instruction       Interpretation
83:EA38   8   8   DEC $34           ; Decrement on every visit. The first returned count is 14–29.
83:EA3A   8   8   BNE $83:EA46      ; A nonzero result returns without advancing the sequence.
83:EA3C   8   8   LDA #$01          ; Selector one is the actual attack.
83:EA3E   8   8   JSL $848F07
83:EA42   8   8   LDA #$04          ; Store substep four on expiry.
83:EA44   8   8   STA $03
83:EA46   8   8   RTS               ; Even the expiry visit returns without checking capture.
```

### 83:EA47

Fortress $67 punch completion check.

```asm
; Source    M   X   Instruction       Interpretation
83:EA47   8   8   LDA $0F           ; Read the marker before the hitbox or animation changes.
83:EA49   8   8   BPL $83:EA50      ; N clear permits an active visit.
83:EA4B   8   8   LDA #$00          ; Terminal entry requests decision $00.
83:EA4D   8   8   JMP $86F1         ; Return through the setter without testing readiness.
```

### 83:EA50

Fortress $67 active punch.

```asm
; Source    M   X   Instruction       Interpretation
83:EA50   8   8   JSR $CB6C         ; $83:CB6C tests bit 6 and uses bits 4–5 to select a temporary box. Its damage byte is six.
83:EA53   8   8   JSL $848EEA       ; Advance after the contact attempt. The active row lasts 24 visits in this sequence.
83:EA57   8   8   JMP $EEC3         ; Allow capture after each active visit, including the one exposing the terminal marker.
```

### 83:EA5A

Fortress $67 jump initiation. M16 reads +$0F and +$10 as a single word.

```asm
; Source    M   X   Instruction       Interpretation
83:EA5A   8   8   LDX $03           ; Check whether this jump has already launched.
83:EA5C   8   8   BNE $83:EA8A      ; Continuation does not revisit the reversal flag.
83:EA5E   8   8   INC $03           ; Store substep one.
83:EA60   8   8   REP #$20          ; Widen the accumulator only.
83:EA62  16   8   LDA $1A           ; Reuse the previous signed horizontal speed.
83:EA64  16   8   BIT $0F           ; N comes from +$10 bit 7. The marker sign at +$0F cannot select this branch.
83:EA66  16   8   BPL $83:EA6C      ; When the flag is clear, preserve both speed bytes.
83:EA68  16   8   EOR #$FFFF        ; Complement the speed.
83:EA6B  16   8   INC A             ; Complete the two’s-complement reversal.
83:EA6C  16   8   STA $1A           ; Persist the resulting vx.
83:EA6E  16   8   LDA #$0553        ; Start with upward speed 1363 before gravity.
83:EA71  16   8   STA $1C
83:EA73  16   8   SEP #$20          ; Restore M8 before clearing a byte flag.
83:EA75   8   8   LDA #$80          ; Only the high bit is consumed.
83:EA77   8   8   TRB $10           ; Clear +$10 bit 7 and preserve the others.
83:EA79   8   8   LDA #$38
83:EA7B   8   8   JSL $8088A2       ; Request command $38 once.
83:EA7F   8   8   LDA #$0C
83:EA81   8   8   JSR $CD18         ; Request linked effect $2C/$0C through the existing helper.
83:EA84   8   8   LDA #$03          ; Select sequence three.
83:EA86   8   8   JSL $848F07       ; Initialize the jump and continue into the first movement test.
```

### 83:EA8A

Fortress $67 jump termination, before gravity.

```asm
; Source    M   X   Instruction       Interpretation
83:EA8A   8   8   LDA $1D           ; Read the high byte of the signed upward speed.
83:EA8C   8   8   BMI $83:EA94      ; A prior negative result requests fall immediately.
83:EA8E   8   8   LDA $2B
83:EA90   8   8   BIT #$08          ; Ceiling contact is bit 3.
83:EA92   8   8   BEQ $83:EA99      ; Move only if both exit conditions are clear.
83:EA94   8   8   LDA #$10          ; Request fall $10.
83:EA96   8   8   JMP $86F1         ; Skip both motion and the readiness check on transition.
```

### 83:EA99

Fortress $67 airborne integration.

```asm
; Source    M   X   Instruction       Interpretation
83:EA99   8   8   JSL $828174       ; Apply gravity 64 before movement. Upward speed becomes 1299 on launch.
83:EA9D   8   8   RTS               ; Return without a capture check.
```

### 83:EBD7

Fortress $67 fall entry and landing.

```asm
; Source    M   X   Instruction       Interpretation
83:EBD7   8   8   LDX $03           ; Test substep before setup.
83:EBD9   8   8   BNE $83:EBE3      ; Keep the current sequence on later visits.
83:EBDB   8   8   INC $03           ; Arm the falling substep.
83:EBDD   8   8   LDA #$03          ; Initialize selector three even on the first grounded visit.
83:EBDF   8   8   JSL $848F07
83:EBE3   8   8   LDA $2B           ; Read the previous contact result.
83:EBE5   8   8   BIT #$04
83:EBE7   8   8   BEQ $83:EBEE      ; No floor permits another step.
83:EBE9   8   8   LDA #$12          ; With a floor, select landing $12 as covered in x1-shared-8382ff.
83:EBEB   8   8   JMP $86F1         ; Return without adding motion or gravity.
```

### 83:EBEE

Fortress $67 fall speed limit.

```asm
; Source    M   X   Instruction       Interpretation
83:EBEE   8   8   REP #$20          ; Widen A for the speed word.
83:EBF0  16   8   LDA #$FA80        ; $FA80 represents −1408 subpixels in the upward convention.
83:EBF3  16   8   CMP $1C           ; Compute flags for −1408 minus current speed.
83:EBF5  16   8   BMI $83:EBF9      ; Test N only. Within the observed movement range this skips the clamp for speeds above −1408.
83:EBF7  16   8   STA $1C           ; Set the downward limit before integration.
83:EBF9  16   8   SEP #$20          ; Return to M8.
83:EBFB   8   8   JSL $828174       ; Subtract 64, giving −1472 at the saturated step.
83:EBFF   8   8   RTS               ; Return with both widths at eight.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `docs/parity/native-code/x1/x1-shared-8382ff.md`
- `docs/parity/native-code/x1/x1-shared-83cd41.md`
- `docs/parity/native-code/x1/x1-shared-83cbb2.md`
- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-83e813.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `tools/parity/test_x1_armor_choice.py`
- `tools/parity/test_x1_armor_handoff.py`
- `tools/parity/native_x1_armor_choice.py`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `tools/parity/test_x1_armor_motion.py`

## Open questions

- Verified in test_x1_armor_motion.py on both actors. From integer X=400, a target at +33 remains outside the near branch after walking while −33 enters it. Far-to-middle crossings at +160 and −161 leave step one. IntroArmorCombat.Advance case 6 uses Enter(4), which clears Step. A target reversal before the following decision exposes the native skipped facing call. Test the frequency of this crossing against actual movement.
- test_x1_armor_handoff.py starts from the recorded release coordinates and seed 5920 with HP 16, no incoming weapon or body contact and player X fixed at 7451 or 7529. Dash, punch and near jump selector match the measured C# states through visit 46. Visit 47 enters with vx −1024 or +1024. The negative BIT flag reverses it, giving +1024 or −1024. IntroArmorCombat.Advance case 10 keeps the incoming horizontal sign. Positions differ by eight pixels immediately and sixteen on visit 48. See native_x1_armor_choice.py for paired rows. This is a controlled actor trajectory.
- A floor-free jump reaches up=19 after step 21 and −45 after step 22. Visit 23 selects fall without moving. A synthetic long fall starting below −1408 also exposes the clamp. IntroArmorCombat.AirStep subtracts 64 with no local cap. A stage route reaching that high downward speed still needs confirmation.
- The near walk exit, launch, fall and punch wait all bypass the player readiness test. The measured early-stun example concerns the separate firing exit in x1-actor-scrap-robo. Do not extend its timing result to these other branches without an aligned capture case. No equivalent X2 or X3 attack table is assumed.
