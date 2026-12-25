# X1 — Wall slide admission, kick priority, descent and effect timing

On the reviewed X1 USA image, the falling controller can select $12/$00 without returning early. The next slide dispatch initializes and immediately executes the shared loop. A jump edge takes priority over the saved floor and side contacts. A continuing slide restores its signed vertical speed each update, then suppresses it for eight nonzero counter visits. The effect check sees the decremented counter, so it can allocate on the final stationary visit. For XSharp, keep admission, motion and post-motion allocation distinct. The call at $80:D22C enters $81:812E, which forces byte A and indexes, sets D=$0BA8 and snapshots the combined contacts before phase selection. The slide path reaches $82:820B with M=8 before REP. The air path branches there with M=16. The dispatch uses byte indexes, and the controller uses byte immediates and adjacent one-byte state fields except where REP expands them. The vector lookup assumes DB=$86 as in the X1 wall source receipt.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page D=$0BA8 | +$2B | 2 | Two separate contact bytes combined for +$5E. The second is cleared after the phase returns. | `81:813C`, `81:813E`, `81:8165` |
| Player direct page D=$0BA8 | +$02 | 1 | Even byte offset for the movement table. Slide is $12 and kick is $10. | `81:829C`, `81:96B4`, `81:9694`, `81:992A` |
| Player direct page D=$0BA8 | +$03 | 1 | Slide substate byte. $00 initializes and $02 continues the shared code. | `81:8834`, `81:883F`, `81:96B6` |
| Player direct page D=$0BA8 | +$04 | 3 | X position with eight fractional bits. Horizontal motion adds signed VX. | `82:820D`, `82:8211`, `82:821E`, `81:9C03` |
| Player direct page D=$0BA8 | +$07 | 3 | Y position with eight fractional bits. Positive VY is upward. | `82:8223`, `82:8227`, `82:823A`, `81:9BE2` |
| Player direct page D=$0BA8 | +$1A | 2 | Signed VX in units of 1/256 pixel per movement call. The hold does not zero it. | `81:9942`, `82:820F`, `81:85C9` |
| Player direct page D=$0BA8 | +$1C | 2 | Signed VY in units of 1/256 pixel per movement call. During the hold both bytes are cleared after restoration. | `81:9947`, `81:8859`, `81:88ED`, `81:88F1`, `81:88F9`, `81:88FB`, `82:8225` |
| Player direct page D=$0BA8 | +$20 | 2 | DB-relative descriptor pointer. The probe indexes offsets +5 to +9 with 16-bit X. | `81:9CD7`, `81:9CD9`, `81:9CE6`, `81:9CEB`, `81:9CEF`, `81:9CF3` |
| Player direct page D=$0BA8 | +$29 | 2 | Two one-byte probe coordinates relative to the player, horizontal then vertical. | `81:9CE9`, `81:9CF6` |
| Player direct page D=$0BA8 | +$2D | 1 | Compared with $36 to disallow falling entry and end an existing slide. | `81:85BC`, `81:88CD` |
| Player direct page D=$0BA8 | +$37 | 1 | Held input. The lowest two bits are matched against contact by intersection. | `81:85B4`, `81:88C5` |
| Player direct page D=$0BA8 | +$3B | 1 | Input edges. Bit 7 requests a kick before the previous floor and side checks. | `81:886E`, `81:8894`, `81:8896` |
| Player direct page D=$0BA8 | +$4E | 1 | Slide entry direction. Bit 6 participates in the pose, kick argument and effect X offset. | `81:8850`, `81:8885`, `81:889A`, `81:88B4`, `81:9BF7` |
| Player direct page D=$0BA8 | +$4F | 1 | Bit 6 chooses the side probe sign. The kick branch refreshes this byte from +$4E. | `81:889C`, `81:9CDE`, `81:9690` |
| Player direct page D=$0BA8 | +$5C | 2 | Horizontal speed parameter set to $0178, distinct from live VX. | `81:8857` |
| Player direct page D=$0BA8 | +$5E | 1 | Snapshot of +$2B OR +$2C, at $0C06. Bits 0 and 1 are directional and bit 2 denotes floor. | `81:8140`, `81:85B8`, `81:88BC`, `81:88C9` |
| Player direct page D=$0BA8 | +$61 | 2 | Preserved descent speed $FE00, restored a byte at a time on the ordinary motion path. | `81:885B`, `81:88EB`, `81:88EF` |
| Player direct page D=$0BA8 | +$69 | 1 | Facing bit 6 supplies the sign for the movement vector and is then recomputed for the current pose. | `81:993A`, `81:884E`, `81:888A`, `81:8890` |
| Player direct page D=$0BA8 | +$77 | 1 | Vertical hold counter initialized to eight. Motion tests its old value and effect admission tests the new value. | `81:884C`, `81:88F3`, `81:88F7`, `81:9BBB` |
| Player direct page D=$0BA8 | +$8A | 1 | OR of $1F0C, +$30 and +$89. A nonzero byte bypasses the $3E/$3F slide-side probe. | `81:8149`, `81:88D6`, `81:88D8` |
| DB:$B9B1 + 3 * state with DB=$86 | +$00 | 6 | For state $12 the selected record at $86:B9E7 holds VX magnitude $0100, VY $FE00 and a zero byte at +4. The loader does not consume +5. | `81:9937`, `81:9944`, `81:994B` |
| Effect slot $1928 + $20 * i for 0 <= i < 31 | +$00 | 2 | Availability checked as a word. Only the low byte is incremented at activation. | `82:82D8`, `81:9BCC` |
| Allocated effect slot in 16-bit X | +$0A | 2 | Two separate one-byte effect identifiers $10 and $0D. | `81:9BD1`, `81:9BD6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Direct long operand for the player wrapper. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Active phase at byte offset two of the word table at $81:819A. |
| `81:82B3` | `34 88` | `81` | `81:8834` | `81:829E` | Movement table at $82A1 indexed by even byte offset $12. This bank-local word selects the wall slide. |
| `81:82B1` | `0E 87` | `81` | `81:870E` | `81:829E` | The preceding two-byte word is the target of the $10 kick request on the next movement dispatch. |
| `81:8839` | `3D 88` | `81` | `81:883D` | `81:8836` | Slide table word zero at offset zero selects initialization. |
| `81:883B` | `6A 88` | `81` | `81:886A` | `81:8836` | Slide table word one at offset two enters the common path without resetting the counter. |
| `81:85C3` | `99 96` | `81` | `81:9699` | `81:85C2` | Returning slide request from the falling path. |
| `81:8848` | `2A 99` | `81` | `81:992A` | `81:8847` | Initialize the movement fields for the selected state. |
| `81:889F` | `D3 9C` | `81` | `81:9CD3` | `81:889E` | Probe the saved direction on the jump edge. |
| `81:88A7` | `24 9A 84` | encoded | `84:9A24` | `81:88A6` | Contact query before selecting kick. |
| `81:88BA` | `87 96` | `81` | `81:9687` | `81:88B9` | Kick request using the inverted direction in Y. |
| `81:88C3` | `CC 95` | `81` | `81:95CC` | `81:88C2` | Select state zero on prior floor contact. |
| `81:88D4` | `58 96` | `81` | `81:9658` | `81:88D3` | Select fall on lost contact or code $36. |
| `81:88DB` | `D3 9C` | `81` | `81:9CD3` | `81:88DA` | The ordinary slide path uses the same lookup for the $3E and $3F tests. |
| `81:88E2` | `7C 96` | `81` | `81:967C` | `81:88E1` | Select $0E/$00 on code $3E. |
| `81:88E9` | `CB 96` | `81` | `81:96CB` | `81:88E8` | Select $0C/$00 on code $3F. |
| `81:88FE` | `0A 82 82` | encoded | `82:820A` | `81:88FD` | Long call to the signed movement integrator. |
| `81:8902` | `B5 9B` | `81` | `81:9BB5` | `81:8901` | Continue directly into post-motion effect admission. |
| `81:9BC7` | `D3 82 82` | encoded | `82:82D3` | `81:9BC6` | Long call to the 31-slot allocator. |
| `81:9BEB` | `86 90 84` | encoded | `84:9086` | `81:9BEA` | Update the generator only on successful allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D22C

Call the player wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Enter bank $81 at $812E. The call encoding is independent of the incoming register widths.
```

### 81:812E

Select the player page and preserve the combined contacts for the controller.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP               ; Save the caller status and direct page. The first three instructions do not depend on incoming M or X.
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Force byte accumulator and index registers.
81:8132   8   8   PEA $0BA8         ; Push the 16-bit literal $0BA8.
81:8135   8   8   PLD               ; PLD consumes that word, making player +$5E address $0C06.
81:8136   8   8   JSL $849ACD       ; Call the helper before combining contacts.
81:813A   8   8   STA $65           ; Save its byte separately at +$65.
81:813C   8   8   LDA $2B
81:813E   8   8   ORA $2C           ; Combine +$2B and +$2C by bitwise OR.
81:8140   8   8   STA $5E           ; Store the prior floor and side mask used by both fall and slide.
81:8142   8   8   LDA $1F0C
81:8145   8   8   ORA $30
81:8147   8   8   ORA $89
81:8149   8   8   STA $8A           ; Capture $1F0C OR +$30 OR +$89 for the special probe gate.
```

### 81:8160

Dispatch the selected player phase after intervening input preparation.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01           ; Read +$01 as an unscaled byte index.
81:8162   8   8   JSR ($819A,X)     ; The active phase at offset two selects $81:8258. Its ordinary movement path reaches the dispatch below.
81:8165   8   8   STZ $2C           ; After returning from the phase, clear +$2C without modifying the previously saved mask.
```

### 81:829C

Select a movement handler by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Read the main state byte.
81:829E   8   8   JMP ($82A1,X)     ; The word at $82A1+$12 is $8834. The adjacent prior word at +$10 selects the kick.
```

### 81:85B4

Falling path at the wall check. A successful request rejoins regular falling motion.

```asm
; Source    M   X   Instruction       Interpretation
81:85B4   8   8   LDA $37
81:85B6   8   8   AND #$03          ; Retain only the two horizontal input bits.
81:85B8   8   8   BIT $5E           ; Test overlap with the preceding side contacts.
81:85BA   8   8   BEQ $81:85C5      ; No matching side skips the slide request.
81:85BC   8   8   LDA $2D
81:85BE   8   8   CMP #$36
81:85C0   8   8   BEQ $81:85C5      ; Code $36 also suppresses admission.
81:85C2   8   8   JSR $9699         ; Request slide via a returning call. This is not an immediate transfer into its initializer.
81:85C5   8   8   STZ $1F           ; All paths clear +$1F before the 16-bit velocity work.
81:85C7   8   8   REP #$20
81:85C9  16   8   STZ $1A           ; Zero the full VX, then let held input supply a signed value.
81:85CB  16   8   JSR $9978         ; This helper preserves P with PHP and PLP.
81:85CE  16   8   LDA $5F
81:85D0  16   8   CMP $1C
81:85D2  16   8   BMI $81:85D6      ; Skip the write when the sign flag from the 16-bit limit minus VY comparison is set.
81:85D4  16   8   STA $1C           ; Otherwise replace VY with the word at +$5F.
81:85D6  16   8   JSL $828174       ; Call ordinary movement on the request update. Later falling logic is outside this block.
```

### 81:9699

Request slide without loading its vector.

```asm
; Source    M   X   Instruction       Interpretation
81:9699   8   8   SEP #$30          ; Force 8-bit A and indexes.
81:969B   8   8   LDA $1F9E
81:969E   8   8   BPL $81:96AC      ; When bit 7 of $1F9E is clear, leave +$27 alone.
81:96A0   8   8   LDA $27
81:96A2   8   8   CMP #$01
81:96A4   8   8   BEQ $81:96AC      ; Value one is also exempt.
81:96A6   8   8   DEC $27           ; Decrement modulo 256 before setting bit 7.
81:96A8   8   8   LDA #$80
81:96AA   8   8   TSB $27           ; TSB merges $80 into the decremented value.
81:96AC   8   8   STZ $55           ; Clear +$55, +$2F and +$6C on every request.
81:96AE   8   8   STZ $2F
81:96B0   8   8   STZ $6C
81:96B2   8   8   LDA #$12
81:96B4   8   8   STA $02           ; Set the main state to $12.
81:96B6   8   8   STZ $03           ; Clear its substate for the next dispatch. VX and VY are untouched by this helper.
81:96B8   8   8   RTS
```

### 81:8834

Dispatch slide entry or continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:8834   8   8   LDX $03           ; Load substate as a byte offset. The observed writer values are zero and two.
81:8836   8   8   JMP ($8839,X)     ; Two little-endian words begin at $8839. There is no local bounds check.
```

### 81:883D

Initialize slide once and fall through into the common controller.

```asm
; Source    M   X   Instruction       Interpretation
81:883D   8   8   LDA #$02
81:883F   8   8   STA $03           ; Select +$03=$02 for subsequent visits.
81:8841   8   8   LDA #$07
81:8843   8   8   JSL $8088CD       ; Submit command $07.
81:8847   8   8   JSR $992A         ; Use state $12 to select the record at DB:$B9E7.
81:884A   8   8   LDA #$08
81:884C   8   8   STA $77           ; Start eight stationary vertical updates.
81:884E   8   8   LDA $69
81:8850   8   8   STA $4E           ; Preserve the entry direction before the pose code changes +$69.
81:8852   8   8   REP #$20
81:8854  16   8   LDA #$0178
81:8857  16   8   STA $5C           ; Save $0178 to +$5C. The actual VX from the vector remains in +$1A.
81:8859  16   8   LDA $1C
81:885B  16   8   STA $61           ; Save the full signed VY word, $FE00 on this record.
81:885D  16   8   STZ $79           ; M=16 clears both +$79 and +$7A.
81:885F  16   8   SEP #$20          ; Return to byte A before animation selection.
81:8861   8   8   LDA #$17
81:8863   8   8   CLC
81:8864   8   8   ADC $6F
81:8866   8   8   JSL $848F07       ; Request animation $17 plus +$6F, then execute the same loop as substate two.
```

### 81:992A

Read the six-byte movement record indexed by three times the even state.

```asm
; Source    M   X   Instruction       Interpretation
81:992A   8   8   LDA $02
81:992C   8   8   STA $0000         ; Save the unscaled state in scratch RAM.
81:992F   8   8   ASL A
81:9930   8   8   CLC
81:9931   8   8   ADC $0000         ; Add the original to twice the state. $12 gives byte offset $36.
81:9934   8   8   TAX
81:9935   8   8   REP #$20
81:9937  16   8   LDA $B9B1,X       ; Read the horizontal magnitude at DB:$B9B1+$36, here $0100.
81:993A  16   8   BIT $68           ; With M=16, V comes from bit 6 of +$69.
81:993C  16   8   BVS $81:9942      ; Keep positive VX if the facing bit is set.
81:993E  16   8   EOR #$FFFF        ; Otherwise take the two-byte complement and increment to negate.
81:9941  16   8   INC A
81:9942  16   8   STA $1A           ; Store signed VX.
81:9944  16   8   LDA $B9B3,X
81:9947  16   8   STA $1C           ; Copy the signed vertical word from DB:$B9E9.
81:9949  16   8   SEP #$20          ; Only the first byte of the final pair is read here.
81:994B   8   8   LDA $B9B5,X
81:994E   8   8   STA $1E           ; Write zero to +$1E for slide. This byte write does not set +$1F.
81:9950   8   8   LDA $818533       ; The two long reads compare ROM bytes. Both are $10 on this image.
81:9954   8   8   CMP $81966A
81:9958   8   8   BEQ $81:995F      ; Equality skips the TSB below.
81:995A   8   8   LDA #$80
81:995C   8   8   TSB $1F9E         ; Only a mismatch sets bit 7 of $1F9E.
81:995F   8   8   RTS
```

### 81:886A

Update the pose, then handle a jump edge before checking floor or side loss.

```asm
; Source    M   X   Instruction       Interpretation
81:886A   8   8   LDA $59
81:886C   8   8   BNE $81:8874      ; Nonzero +$59 enters the optional $93A8 call.
81:886E   8   8   LDA $3B
81:8870   8   8   BIT #$40
81:8872   8   8   BEQ $81:8879      ; With +$59 zero, require input bit 6 to enter that call.
81:8874   8   8   LDA #$17
81:8876   8   8   JSR $93A8         ; Call with selector $17.
81:8879   8   8   LDA #$39
81:887B   8   8   JSR $9536         ; Run pose handling with $39.
81:887E   8   8   LDA $0F
81:8880   8   8   AND #$40
81:8882   8   8   STA $0000         ; Put only bit 6 of +$0F in scratch RAM.
81:8885   8   8   LDA $4E
81:8887   8   8   EOR $0000
81:888A   8   8   STA $69           ; Displayed direction is saved direction XOR the extracted bit.
81:888C   8   8   LDA $11
81:888E   8   8   AND #$3F
81:8890   8   8   ORA $69
81:8892   8   8   STA $11           ; Keep the lower six flags and install the computed orientation.
81:8894   8   8   LDA $3B
81:8896   8   8   BIT #$80
81:8898   8   8   BEQ $81:88BC      ; Without jump edge bit 7, continue to the floor test. An edge bypasses that test and the slide hold.
81:889A   8   8   LDA $4E
81:889C   8   8   STA $4F           ; Supply saved direction to the descriptor probe.
81:889E   8   8   JSR $9CD3         ; Probe returns Z from its comparison with $3C.
81:88A1   8   8   BNE $81:88A6      ; Only $3C enters the extra helper.
81:88A3   8   8   JSR $98F2         ; Optional $98F2 action. Both paths continue.
81:88A6   8   8   JSL $849A24       ; Run the kick contact probe. The caller reads +$2C and later replaces Y.
81:88AA   8   8   LDA $2C
81:88AC   8   8   BIT #$03
81:88AE   8   8   BEQ $81:88B4      ; When neither low bit is set, skip the explicit +$81 write.
81:88B0   8   8   LDA #$01
81:88B2   8   8   STA $81           ; Set +$81 to one for a low-bit hit.
81:88B4   8   8   LDA $4E
81:88B6   8   8   EOR #$40          ; Flip bit 6 of saved direction for the Y argument.
81:88B8   8   8   TAY
81:88B9   8   8   JMP $9687         ; Tail-call the kick request. It flips bit 6 again before storing +$4F.
```

### 81:9687

Consume the kick direction argument and reset the kick substate.

```asm
; Source    M   X   Instruction       Interpretation
81:9687   8   8   SEP #$30
81:9689   8   8   STZ $55           ; Clear +$55 and +$6C.
81:968B   8   8   STZ $6C
81:968D   8   8   TYA
81:968E   8   8   EOR #$40          ; Invert bit 6 of Y. On the slide path the two XOR operations cancel.
81:9690   8   8   STA $4F           ; Store the restored entry direction. The kick initializer is a later operation.
81:9692   8   8   LDA #$10
81:9694   8   8   STA $02           ; Select kick $10.
81:9696   8   8   STZ $03           ; Request initialization with substate zero.
81:9698   8   8   RTS
```

### 81:88BC

Check the saved floor bit first on the non-kick branch.

```asm
; Source    M   X   Instruction       Interpretation
81:88BC   8   8   LDA $5E
81:88BE   8   8   BIT #$04
81:88C0   8   8   BEQ $81:88C5      ; Without floor bit 2, test held direction against side contact.
81:88C2   8   8   JMP $95CC         ; Floor takes priority over loss of side contact and skips movement here.
```

### 81:88C5

Require a matching horizontal direction and permitted surface.

```asm
; Source    M   X   Instruction       Interpretation
81:88C5   8   8   LDA $37
81:88C7   8   8   AND #$03
81:88C9   8   8   BIT $5E           ; Use a bitwise overlap test. It does not require equality of both masks.
81:88CB   8   8   BEQ $81:88D3      ; No overlap selects fall.
81:88CD   8   8   LDA $2D
81:88CF   8   8   CMP #$36
81:88D1   8   8   BNE $81:88D6      ; Any value other than $36 passes this second condition.
81:88D3   8   8   JMP $9658         ; Tail-call the fall request without spending the hold counter.
```

### 81:88D6

Check the first special probe result.

```asm
; Source    M   X   Instruction       Interpretation
81:88D6   8   8   LDA $8A
81:88D8   8   8   BNE $81:88EB      ; Nonzero +$8A bypasses both special-result tests.
81:88DA   8   8   JSR $9CD3         ; Recompute the descriptor probe using +$4F as it stands.
81:88DD   8   8   CMP #$3E
81:88DF   8   8   BNE $81:88E4      ; If A differs from $3E, test $3F.
81:88E1   8   8   JMP $967C         ; $3E requests $0E/$00.
```

### 81:88E4

Check the second special probe result.

```asm
; Source    M   X   Instruction       Interpretation
81:88E4   8   8   CMP #$3F
81:88E6   8   8   BNE $81:88EB      ; Any remaining code other than $3F permits slide motion.
81:88E8   8   8   JMP $96CB         ; $3F requests $0C/$00.
```

### 81:88EB

Restore VY, optionally suppress it, move, then evaluate the effect gates.

```asm
; Source    M   X   Instruction       Interpretation
81:88EB   8   8   LDA $61
81:88ED   8   8   STA $1C           ; Restore low byte of VY.
81:88EF   8   8   LDA $62
81:88F1   8   8   STA $1D           ; Restore high byte of VY.
81:88F3   8   8   LDA $77
81:88F5   8   8   BEQ $81:88FD      ; A zero counter on entry allows descent now.
81:88F7   8   8   DEC $77           ; Spend one count before clearing both bytes, including on the one-to-zero transition.
81:88F9   8   8   STZ $1C           ; Force zero VY for this movement call.
81:88FB   8   8   STZ $1D           ; Clear the signed high byte as well. VX is unchanged.
81:88FD   8   8   JSL $82820A       ; Add VX and subtract VY without acceleration.
81:8901   8   8   JMP $9BB5         ; The effect handler sees the updated coordinates and post-decrement counter.
```

### 81:95CC

Return to state zero on prior floor contact.

```asm
; Source    M   X   Instruction       Interpretation
81:95CC   8   8   SEP #$30
81:95CE   8   8   STZ $55           ; Clear +$55 and +$2F.
81:95D0   8   8   STZ $2F
81:95D2   8   8   STZ $02           ; Set state and substate to zero.
81:95D4   8   8   STZ $03
81:95D6   8   8   RTS
```

### 81:9658

Request falling after side loss.

```asm
; Source    M   X   Instruction       Interpretation
81:9658   8   8   SEP #$30
81:965A   8   8   LDA #$08
81:965C   8   8   STA $02           ; Select $08/$00.
81:965E   8   8   STZ $03
81:9660   8   8   LDA #$08
81:9662   8   8   STA $2F           ; Set +$2F to $08 before returning.
81:9664   8   8   RTS
```

### 81:967C

Route result $3E.

```asm
; Source    M   X   Instruction       Interpretation
81:967C   8   8   SEP #$30
81:967E   8   8   STZ $6C           ; Clear +$6C.
81:9680   8   8   LDA #$0E
81:9682   8   8   STA $02           ; Select $0E/$00.
81:9684   8   8   STZ $03
81:9686   8   8   RTS
```

### 81:96CB

Route result $3F.

```asm
; Source    M   X   Instruction       Interpretation
81:96CB   8   8   SEP #$30
81:96CD   8   8   LDA #$80
81:96CF   8   8   STA $27           ; Set +$27 to $80 and clear +$6C.
81:96D1   8   8   STZ $6C
81:96D3   8   8   LDA #$0C
81:96D5   8   8   STA $02           ; Select $0C/$00.
81:96D7   8   8   STZ $03
81:96D9   8   8   STA $30           ; STZ did not change A, so also store $0C to +$30.
81:96DB   8   8   RTS
```

### 81:9CD3

Form a signed side offset and a vertical probe byte from the current descriptor.

```asm
; Source    M   X   Instruction       Interpretation
81:9CD3   8   8   SEP #$20
81:9CD5   8   8   REP #$11          ; Clear C and widen indexes. A stays eight bits.
81:9CD7   8  16   LDX $20           ; Use the direct-page word as a 16-bit DB-relative descriptor address.
81:9CD9   8  16   LDA $0007,X
81:9CDC   8  16   ADC #$08          ; Add eight to descriptor byte +7 with incoming C clear.
81:9CDE   8  16   BIT $4F
81:9CE0   8  16   BVS $81:9CE5      ; Bit 6 of player +$4F keeps the positive offset. Otherwise negate it.
81:9CE2   8  16   EOR #$FF
81:9CE4   8  16   INC A
81:9CE5   8  16   CLC
81:9CE6   8  16   ADC $0005,X
81:9CE9   8  16   STA $29           ; Store descriptor[5] plus signed (descriptor[7]+8), modulo 256.
81:9CEB   8  16   LDA $0006,X
81:9CEE   8  16   CLC
81:9CEF   8  16   ADC $0008,X
81:9CF2   8  16   SEC
81:9CF3   8  16   SBC $0009,X
81:9CF6   8  16   STA $2A           ; Store descriptor[6]+descriptor[8]-descriptor[9] as one byte.
81:9CF8   8  16   JSR $9D70         ; Obtain the code through a gated lookup.
81:9CFB   8  16   CMP #$3C          ; Return A unchanged and Z set for $3C. SEP #$10 restores byte indexes without changing Z.
81:9CFD   8  16   SEP #$10
81:9CFF   8   8   RTS
```

### 81:9D70

Gate the lookup using a player flag.

```asm
; Source    M   X   Instruction       Interpretation
81:9D70   8  16   LDA $7E
81:9D72   8  16   BIT #$10
81:9D74   8  16   BNE $81:9D7B      ; Bit 4 set forces code zero through the alternate return.
81:9D76   8  16   JSL $8490A0       ; Call the external terrain lookup for the prepared offsets.
81:9D7A   8  16   RTS
```

### 81:9D7B

Return the no-lookup code.

```asm
; Source    M   X   Instruction       Interpretation
81:9D7B   8  16   LDA #$00          ; Force A to zero, which fails all three special comparisons.
81:9D7D   8  16   RTS
```

### 82:820A

Integrate the two signed velocity words into 24-bit positions and restore P.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; On the slide path $81:88FD enters here with M=8 and X=8. PHP saves these flags.
82:820B   8   8   REP #$21          ; Slide reaches this REP with M=8. The alternate air path at $82:8193 branches here with M=16. Both leave REP with a 16-bit accumulator and carry clear.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Store the low two bytes of X plus VX, retaining carry.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; For negative VX, decrement zero to form the $FF sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Carry and sign extension reach the top X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract signed VY from the low two Y bytes. $FE00 advances Y by two pixels.
82:8227  16   8   STA $07           ; Store low Y, including its fraction.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use zero for nonnegative VY or $FF for a negative value.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Finish the subtraction using carry from the low word.
82:823C   8   8   PLP               ; Restore the caller status. The slide call entered with 8-bit A and indexes.
```

### 82:823D

Return to the slide handler after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Continue at $81:8901 for this call.
```

### 81:9BB5

Test conditions for a post-motion effect.

```asm
; Source    M   X   Instruction       Interpretation
81:9BB5   8   8   LDA $70
81:9BB7   8   8   BIT #$01
81:9BB9   8   8   BNE $81:9C08      ; Suppress when +$70 bit 0 is set.
81:9BBB   8   8   LDA $77
81:9BBD   8   8   BNE $81:9C08      ; Skip if the decremented hold counter is still nonzero.
81:9BBF   8   8   LDA $0B9C
81:9BC2   8   8   BIT #$03
81:9BC4   8   8   BNE $81:9C08      ; Require the low two bits of $0B9C to be zero.
81:9BC6   8   8   JSL $8282D3       ; Request a free slot. The allocator returns M=8 and X=16.
```

### 81:9BCA

Populate the allocated slot from the moved player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:9BCA   8  16   BNE $81:9C08      ; Nonzero return means the pool is full.
81:9BCC   8  16   INC $0000,X       ; Increment the first byte of the selected free slot.
81:9BCF   8  16   LDA #$10
81:9BD1   8  16   STA $000A,X       ; Write $10 to slot +$0A.
81:9BD4   8  16   LDA #$0D
81:9BD6   8  16   STA $000B,X       ; Write $0D to slot +$0B.
81:9BD9   8  16   LDA $11
81:9BDB   8  16   EOR #$40
81:9BDD   8  16   STA $0011,X       ; Copy the player flags with bit 6 inverted.
81:9BE0   8  16   REP #$21          ; Widen A and clear carry before adding 12.
81:9BE2  16  16   LDA $08
81:9BE4  16  16   ADC #$000C
81:9BE7  16  16   STA $0008,X       ; Set effect integer Y to player integer Y plus 12.
81:9BEA  16  16   JSL $849086       ; Update the generator at $0BA6 and return with M=16.
81:9BEE  16  16   AND #$0003
81:9BF1  16  16   STA $0000         ; Retain its low two result bits as an unsigned offset from zero through three.
81:9BF4  16  16   LDA #$000C
81:9BF7  16  16   BIT $4D
81:9BF9  16  16   BVS $81:9BFE      ; BIT on a word at +$4D reads bit 6 of +$4E into V. Set selects +12, clear selects -12.
81:9BFB  16  16   LDA #$FFF4
81:9BFE  16  16   CLC
81:9BFF  16  16   ADC $0000         ; Add the zero-to-three offset to the signed displacement.
81:9C02  16  16   CLC
81:9C03  16  16   ADC $05
81:9C05  16  16   STA $0005,X       ; Set effect integer X relative to the moved player, using the original slide direction.
```

### 81:9C08

Normalize the status on all effect exits.

```asm
; Source    M   X   Instruction       Interpretation
81:9C08  16  16   SEP #$30          ; The shown incoming widths describe success. Early exits can have different widths, all normalized by SEP.
81:9C0A   8   8   RTS
```

### 82:82D3

Scan the small-effect slot bank for the first free word.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Expand both accumulator and indexes.
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero leading word selects this slot and branches to the success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride is $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08. The half-open interval holds 31 slots.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; On exhaustion return one, clearing Z. X remains 16 bits.
82:82EC   8  16   RTL
```

### 82:833B

Return a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while leaving the 16-bit index intact.
82:833D   8  16   RTL
```

## Sources

- `docs/parity/iceless/wall-source.json`
- `docs/parity/iceless/wall-fix/README.md`
- `docs/parity/iceless/landing-fix/README.md`

## Open questions

- Static analysis of SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1 only. No new emulator run, timing capture, other revision verification or XSharp parity test.
- The fall excerpt begins after earlier admission gates. It does not model other callers, collision resolution or the later fall tail. The exact meanings of +$27, +$2D value $36 and +$8A remain open.
- The side probe documents descriptor arithmetic and the returned codes. Map decoding, the $3C action, the full $84:9A24 probe and its collision side effects are outside this pass.
- The effect code establishes allocation and initial fields. Visibility, graphics, lifetime and exact update alignment to a movie require separate evidence. A slot is eligible only if all gates pass.
