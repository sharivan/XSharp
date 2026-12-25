# X3 — Crush Crawfish detached pincer and owner acknowledgment

Static review of X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Event $54 selects action 4 through a byte-offset table. The body stores the throw angle at windup, samples the marker later and clears attachment even if all eight projectile slots are occupied. Projectile $24 role zero counts outward moves including the terrain correction, negates both speeds on any terrain flag, then acknowledges the owner instead of moving on the last return tick. This tick still reaches both contact passes but bypasses the visibility refresh. Body mode 4 published in $1F54 diverts even pending cleanup to a separate effect request before slot release. The M8/X8 dispatch convention is consistent with byte-sized adjacent state fields, immediate vector selectors, SEP exits and the local REP/SEP pairs. Wide X is retained across allocation and owner accesses. No emulator or XSharp execution was performed.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Crush Crawfish body direct page | +$01 | 1 | Body mode. Defeat sets 4 before the mirror used by the child is updated. | `03:D246`, `03:D25C` |
| Crush Crawfish body direct page | +$02 | 1 | Combat action as an even dispatch byte offset. The throw uses 4 and the following wait uses 8. | `03:D1EA`, `03:D51F`, `03:D491`, `03:D261` |
| Crush Crawfish body direct page | +$03 | 1 | Throw step as a byte offset. Zero winds up, 2 waits for the animation marker and 4 waits for reattachment. | `03:D521`, `03:D439`, `03:D446`, `03:D473`, `03:D266` |
| Crush Crawfish body direct page | +$0F | 1 | Body animation marker. Bit 6 permits the one-time release attempt. | `03:D45E`, `03:D460` |
| Crush Crawfish body direct page | +$11 | 1 | Body attributes including facing bit 6, combined with +$38 when copied to the child. | `03:D0FF`, `03:D67B`, `03:D604` |
| Crush Crawfish body direct page | +$35 | 1 | Elevation selector latched during windup. Zero selects horizontal motion, 2 diagonal. Read through the owner link by the child. | `03:D44C`, `03:D455`, `08:A822` |
| Crush Crawfish body direct page | +$38 | 1 | Attribute mask initially $29. ORed with body +$11 for the projectile flags. This body offset has a different meaning in the projectile. | `03:D101`, `03:D67D`, `03:D606` |
| Crush Crawfish body direct page | +$39 | 1 | Delay byte reset to 30 upon acknowledgment. | `03:D48D` |
| Crush Crawfish body direct page | +$3B | 1 | Bit 1 alternates the pincer and volley on successive aerial choices. | `03:D0EB`, `03:D513`, `03:D515`, `03:D517` |
| Crush Crawfish body direct page | +$3C | 1 | Bit 7 marks attachment. Release clears and return sets that bit alone. The waiting and defeat paths check the sign of the byte. | `03:D0F3`, `03:D469`, `03:D485`, `03:D24E`, `08:A8CD`, `08:A8D2` |
| Crush Crawfish body direct page | +$3D | 1 | The waiting path sets bit 0 when absent and clears the full byte when attachment is observed. | `03:D0EF`, `03:D47C`, `03:D483`, `03:D489` |
| Shared low RAM | $09E0 | 1 | Low byte of player integer Y. The aerial decision uses $90 and the later elevation decision uses $80. | `03:D50C`, `03:D44E` |
| Shared low RAM | $1F54 | 3 | Sequential mode, action and step mirrors. Both projectile dispatch and cleanup read the first byte to detect mode 4. | `03:D25E`, `03:D263`, `03:D268`, `08:A7E4`, `08:AA52` |
| Projectile pool slot at $1318 + $40 * i, i = 0..7 | +$00 | 2 | The allocator requires both status and mode to be zero. The factory increments the first byte and clears the second. Cleanup resets the word. | `02:D8E3`, `03:D666`, `03:D66E`, `02:D935` |
| Projectile $24 direct page | +$01 | 1 | Projectile mode offset. Zero primes, 2 runs and 4 retires. | `08:A7CA`, `08:A7DD`, `08:A7ED`, `08:A8C3` |
| Projectile $24 direct page | +$03 | 1 | Pincer phase offset. Zero initializes, 2 advances and 4 retracts. | `08:A7E1`, `08:A803`, `08:A869`, `08:A8B0`, `08:A8C7` |
| Projectile $24 direct page | +$05 | 2 | Integer X copied from the body. The fraction at +$04 is outside the copy and survives the reviewed clear routine. | `03:D686`, `04:D6E9` |
| Projectile $24 direct page | +$08 | 2 | Integer Y copied from the body. The fraction at +$07 is outside the copy and survives the reviewed clear routine. | `03:D68B`, `04:D6EE` |
| Projectile $24 direct page | +$0A | 1 | Object identifier $24 shared by the detached pincer and other projectile roles. | `03:D66B` |
| Projectile $24 direct page | +$11 | 1 | Inherited flags. Bit 6 set selects positive horizontal motion, clear selects negative. | `03:D67F`, `03:D608`, `08:A82B`, `08:A839` |
| Projectile $24 direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel units per move, initially +/-1024 or +/-722. Negated on terrain contact. | `08:A84C`, `08:A893`, `08:A899` |
| Projectile $24 direct page | +$1C | 2 | Signed vertical speed in 1/256 pixel units per move, subtracted by the movement helper. Initially zero or +722. | `08:A853`, `08:A89B`, `08:A8A1` |
| Projectile $24 direct page | +$20 | 2 | Descriptor offset $EF74 assigned during setup. The reviewed projectile layout locates it in bank $06. | `08:A858` |
| Projectile $24 direct page | +$26 | 1 | Pincer contact damage set to four. | `08:A86D` |
| Projectile $24 direct page | +$27 | 1 | Pincer health set to four. | `08:A86F` |
| Projectile $24 direct page | +$28 | 1 | Receiver byte initially 3 at allocation and changed to $0D by the pincer. | `02:D8FC`, `08:A873` |
| Projectile $24 direct page | +$31 | 2 | The factory copies a body word before the pincer setup replaces it with $F128. | `03:D60F`, `08:A85D` |
| Projectile $24 direct page | +$35 | 1 | Local elevation copy. Added to 8 on launch and 7 on return for the animation selectors. | `08:A825`, `08:A875`, `08:A8A5` |
| Projectile $24 direct page | +$37 | 1 | Role offset zero for the pincer. Defeat writes 6 before repeating the global mode test and replacing it with 8 for effect cleanup. | `03:D614`, `08:A7F1`, `08:A7F6`, `08:AA5B`, `08:AA5D` |
| Projectile $24 direct page | +$38 | 2 | Body direct-page address copied from D. Used as a 16-bit X index into the low RAM window for elevation and reattachment. No ROM bank byte is stored. | `03:D68E`, `03:D68F`, `08:A820`, `08:A8CB` |
| Projectile $24 direct page | +$3A | 1 | Move count modulo 256. Includes the first terrain hit. The decrement to zero triggers acknowledgment without another move. | `08:A865`, `08:A883`, `08:A8B7`, `08:A8B9` |
| ROM $06:E18E | +$10, +$20, +$60, +$70 | 4 | Each selected vector has two little-endian signed words, X followed by upward Y. Byte offsets $10, $20, $60 and $70 encode (+361,+361), (+512,0), (-512,0) and (-361,+361) before doubling. | `08:A831`, `08:A835`, `08:A83F`, `08:A843`, `08:A847`, `08:A84E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:D2A7` | `39 D4` | `03` | `03:D439` | `03:D1EC` | Action 4. Program-bank word at $D2A3 + 4. |
| `03:D43E` | `44 D4` | `03` | `03:D444` | `03:D43B` | Body step 0 starts windup. |
| `03:D440` | `5E D4` | `03` | `03:D45E` | `03:D43B` | Body step 2 polls the release marker. |
| `03:D442` | `7C D4` | `03` | `03:D47C` | `03:D43B` | Body step 4 awaits acknowledgment. |
| `03:D449` | `3F E1 02` | encoded | `02:E13F` | `03:D448` | Resolve horizontal facing from integer X. |
| `03:D465` | `F4 D5` | `03` | `03:D5F4` | `03:D464` | Program-bank call to the pincer factory. |
| `03:D5F7` | `DE D8 02` | encoded | `02:D8DE` | `03:D5F6` | Find the first slot whose initial word is zero. |
| `03:D5FD` | `64 D6` | `03` | `03:D664` | `03:D5FC` | Common slot and owner setup with a 16-bit child index. |
| `08:A7CF` | `DB A7` | `08` | `08:A7DB` | `08:A7CC` | Mode zero initializes the state and returns. |
| `08:A7D1` | `E4 A7` | `08` | `08:A7E4` | `08:A7CC` | Mode 2 checks the shared body state before role dispatch. |
| `08:A7D3` | `52 AA` | `08` | `08:AA52` | `08:A7CC` | Mode 4 performs cleanup, including the second defeat test. |
| `08:A7F4` | `52 AA` | `08` | `08:AA52` | `08:A7F3` | Jump to the shared cleanup dispatch in bank $08. |
| `08:A7FB` | `03 A8` | `08` | `08:A803` | `08:A7F8` | The pincer uses the first bank $08 handler word. |
| `08:A818` | `1E A8` | `08` | `08:A81E` | `08:A805` | Pincer step 0, initialize without integrating. |
| `08:A81A` | `83 A8` | `08` | `08:A883` | `08:A805` | Pincer step 2, integrate and probe terrain. |
| `08:A81C` | `B7 A8` | `08` | `08:A8B7` | `08:A805` | Pincer step 4, count down before moving. |
| `08:A809` | `74 CB 04` | encoded | `04:CB74` | `08:A808` | Weapon scan after the selected step returns. |
| `08:A80D` | `31 CB 04` | encoded | `04:CB31` | `08:A80C` | Player contact check after the weapon routine. |
| `08:A87B` | `67 B9 04` | encoded | `04:B967` | `08:A87A` | Load the selected outbound animation. |
| `08:A886` | `8E D7 02` | encoded | `02:D78E` | `08:A885` | Integrate X by addition and Y by subtraction. |
| `08:A88A` | `F7 C0 04` | encoded | `04:C0F7` | `08:A889` | Resolve terrain flags at the proposed position. |
| `08:A8D9` | `36 D6 02` | encoded | `02:D636` | `08:A8D8` | Refresh visibility on an ordinary return move. |
| `08:AA62` | `6C AA` | `08` | `08:AA6C` | `08:AA5F` | Offset zero clears the pincer slot without the defeat effect. |
| `08:AA6A` | `70 AA` | `08` | `08:AA70` | `08:AA5F` | Offset eight requests the defeat effect before clearing the slot. |
| `08:AA6D` | `33 D9 02` | encoded | `02:D933` | `08:AA6C` | Normal role-zero retirement. |
| `08:AA71` | `E0 D6 04` | encoded | `04:D6E0` | `08:AA70` | Request a separate effect at the current coordinates. |
| `08:AA75` | `33 D9 02` | encoded | `02:D933` | `08:AA74` | Defeat retirement converges with ordinary slot release. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Auxiliary slot search, separate from the projectile pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:D0EB

Seed the body flags before arena placement.

```asm
; Source    M   X   Instruction       Interpretation
03:D0EB   8   8   STZ $3B           ; Start the aerial attack alternator at zero.
03:D0ED   8   8   STZ $37
03:D0EF   8   8   STZ $3D           ; Clear the byte later touched by the detached wait.
03:D0F1   8   8   LDA #$80
03:D0F3   8   8   STA $3C           ; Initialize +$3C to $80, with the pincer attached.
03:D0F5   8   8   LDA #$04
03:D0F7   8   8   STA $26           ; Set body contact damage to four.
03:D0F9   8   8   LDA #$06
03:D0FB   8   8   STA $12
03:D0FD   8   8   LDA #$29
03:D0FF   8   8   STA $11           ; Seed facing and attribute flags with $29.
03:D101   8   8   STA $38           ; Save the same mask for child attribute construction.
03:D103   8   8   JSL $02E13F       ; Resolve facing against the player before changing coordinates.
```

### 03:D1EA

Dispatch combat actions by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
03:D1EA   8   8   LDX $02           ; Read the body action byte.
03:D1EC   8   8   JSR ($D2A3,X)     ; The seven words at $03:D2A3 serve offsets 0 through 12. Offset 4 enters pincer dispatch.
```

### 03:D50C

Select the next aerial attack after the body wait expires.

```asm
; Source    M   X   Instruction       Interpretation
03:D50C   8   8   LDA $09E0         ; Read the low byte of integer player Y.
03:D50F   8   8   CMP #$90
03:D511   8   8   BCS $03:D52B      ; Unsigned Y at least $90 takes the ground decision outside this trace.
03:D513   8   8   LDA $3B
03:D515   8   8   EOR #$02          ; Invert bit 1 of the aerial alternator.
03:D517   8   8   STA $3B           ; Preserve the alternation across attacks.
03:D519   8   8   BIT #$02
03:D51B   8   8   BEQ $03:D524      ; A cleared bit chooses the volley at $03:D524.
03:D51D   8   8   LDA #$04
03:D51F   8   8   STA $02           ; The set bit chooses pincer action 4.
03:D521   8   8   STZ $03           ; Start that action at step zero.
03:D523   8   8   RTS
```

### 03:D439

Dispatch windup, release and return wait.

```asm
; Source    M   X   Instruction       Interpretation
03:D439   8   8   LDX $03           ; Read the byte offset from the body step.
03:D43B   8   8   JMP ($D43E,X)     ; Index three consecutive words in bank $03, using offsets 0, 2 or 4.
```

### 03:D444

Latch the throw direction and elevation on the windup update.

```asm
; Source    M   X   Instruction       Interpretation
03:D444   8   8   LDA #$02
03:D446   8   8   STA $03           ; Advance the body to step 2.
03:D448   8   8   JSL $02E13F       ; Refresh the horizontal facing bit once.
03:D44C   8   8   STZ $35           ; Prepare horizontal selector zero.
03:D44E   8   8   LDA $09E0         ; Read only the low byte of player Y again.
03:D451   8   8   BMI $03:D457      ; Bit 7 set retains horizontal aim, including $80 through $8F on an unchanged aerial decision.
03:D453   8   8   LDA #$02
03:D455   8   8   STA $35           ; Below $80, save selector 2 for the diagonal throw.
03:D457   8   8   LDA #$02
03:D459   8   8   JSL $04B967       ; Start body animation 2.
03:D45D   8   8   RTS
```

### 03:D45E

Release once the marker contains bit 6.

```asm
; Source    M   X   Instruction       Interpretation
03:D45E   8   8   LDA $0F
03:D460   8   8   BIT #$40          ; Check marker mask $40.
03:D462   8   8   BEQ $03:D47B      ; With a clear bit the step remains unchanged.
03:D464   8   8   JSR $D5F4         ; Attempt to create role zero.
03:D467   8   8   LDA #$80
03:D469   8   8   TRB $3C           ; Clear only bit 7 of body +$3C on either allocator result.
03:D46B   8   8   LDA #$70
03:D46D   8   8   JSL $01802B       ; Request the release cue even after a failed allocation.
03:D471   8   8   LDA #$04
03:D473   8   8   STA $03           ; Enter step 4 without checking the child slot.
03:D475   8   8   LDA #$06
03:D477   8   8   JSL $04B967       ; Select detached body animation 6.
03:D47B   8   8   RTS
```

### 03:D47C

Wait for the child to restore the attachment bit.

```asm
; Source    M   X   Instruction       Interpretation
03:D47C   8   8   LDA $3D
03:D47E   8   8   LSR A             ; Expose bit 0 of +$3D in carry.
03:D47F   8   8   BCS $03:D485      ; Skip the one-bit write if already set.
03:D481   8   8   LDA #$01
03:D483   8   8   TSB $3D           ; Set bit 0 without disturbing the other flags.
03:D485   8   8   LDA $3C           ; Read the owner byte shared with the child.
03:D487   8   8   BPL $03:D499      ; Bit 7 clear returns immediately. This step has no local timeout.
03:D489   8   8   STZ $3D           ; Clear the entire +$3D byte on acknowledgment.
03:D48B   8   8   LDA #$1E
03:D48D   8   8   STA $39           ; Set the next decision delay to 30.
03:D48F   8   8   LDA #$08
03:D491   8   8   STA $02           ; Switch action to 8. This path leaves +$03 untouched.
03:D493   8   8   LDA #$00
03:D495   8   8   JSL $04B967       ; Select idle animation zero.
03:D499   8   8   RTS
```

### 03:D5F4

Allocate projectile $24 and specialize it as role zero.

```asm
; Source    M   X   Instruction       Interpretation
03:D5F4   8   8   REP #$10          ; Use a word index to address the child slot.
03:D5F6   8  16   JSL $02D8DE       ; Scan the eight-slot pool. The callee returns with 8-bit A, 16-bit X and an explicit Z result.
03:D5FA   8  16   BNE $03:D617      ; Z clear skips all child stores on exhaustion.
03:D5FC   8  16   JSR $D664         ; Initialize the shared projectile fields through X.
03:D5FF   8  16   LDA $16
03:D601   8  16   STA $0016,X       ; Copy +$16 again after the shared initialization.
03:D604   8  16   LDA $11
03:D606   8  16   ORA $38
03:D608   8  16   STA $0011,X       ; Repeat the combined body flags store.
03:D60B   8  16   REP #$20
03:D60D  16  16   LDA $31
03:D60F  16  16   STA $0031,X       ; Copy the body word at +$31 before the child sets its own value.
03:D612  16  16   SEP #$20
03:D614   8  16   STZ $0037,X       ; Zero selects the pincer role.
03:D617   8  16   SEP #$30          ; Both exits restore byte-sized A and X.
03:D619   8   8   RTS
```

### 02:D8DE

Scan eight projectile slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Widen the accumulator and both indexes.
02:D8E0  16  16   LDX #$1318        ; Start with slot $1318.
02:D8E3  16  16   LDA $0000,X       ; Read a word spanning status and mode.
02:D8E6  16  16   BEQ $02:D8F8      ; A zero word identifies the free slot.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Add a $40-byte stride.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Repeat below the exclusive limit $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; A = 1 clears Z on the failure exit.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return the chosen slot in X with Z set.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Restore byte accumulator access.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set the initial receiver byte to 3. The pincer later selects $0D.
02:D8FF   8  16   SEP #$22          ; SEP #$22 explicitly sets Z while leaving X wide.
02:D901   8  16   RTL
```

### 03:D664

Initialize the projectile at the body integer position.

```asm
; Source    M   X   Instruction       Interpretation
03:D664   8  16   REP #$10
03:D666   8  16   INC $0000,X       ; Activate the selected slot.
03:D669   8  16   LDA #$24
03:D66B   8  16   STA $000A,X       ; Store projectile ID $24.
03:D66E   8  16   STZ $0001,X       ; Start the child in mode zero.
03:D671   8  16   LDA $18
03:D673   8  16   STA $0018,X       ; Propagate the body +$18 byte.
03:D676   8  16   LDA $16
03:D678   8  16   STA $0016,X       ; Copy the body +$16 byte.
03:D67B   8  16   LDA $11
03:D67D   8  16   ORA $38
03:D67F   8  16   STA $0011,X       ; Combine body +$11 with mask +$38 for the child.
03:D682   8  16   REP #$20
03:D684  16  16   LDA $05
03:D686  16  16   STA $0005,X       ; Copy integer X only, leaving child +$04 untouched.
03:D689  16  16   LDA $08
03:D68B  16  16   STA $0008,X       ; Copy integer Y only, leaving child +$07 untouched.
03:D68E  16  16   TDC               ; Transfer the current body direct-page register to the wide accumulator.
03:D68F  16  16   STA $0038,X       ; Store that 16-bit body base in the child, later loaded into X.
03:D692  16  16   SEP #$20          ; Return with M8/X16 to the factory.
03:D694   8  16   RTS
```

### 08:A7CA

Read the mode of projectile $24.

```asm
; Source    M   X   Instruction       Interpretation
08:A7CA   8   8   LDX $01           ; Use +$01 as a byte offset.
08:A7CC   8   8   JMP ($A7CF,X)     ; Dispatch through bank $08 words at $A7CF. This path uses offsets 0, 2 and 4.
```

### 08:A7DB

Prime the new slot without moving.

```asm
; Source    M   X   Instruction       Interpretation
08:A7DB   8   8   LDA #$02
08:A7DD   8   8   STA $01           ; Select active mode 2.
08:A7DF   8   8   STZ $02           ; Clear the secondary state.
08:A7E1   8   8   STZ $03           ; Clear the step for pincer setup.
08:A7E3   8   8   RTL               ; Return before the active mode handler.
```

### 08:A7E4

Check published defeat before the role handler.

```asm
; Source    M   X   Instruction       Interpretation
08:A7E4   8   8   LDA $1F54         ; Read the global mode published at $03:D25E.
08:A7E7   8   8   CMP #$04
08:A7E9   8   8   BNE $08:A7F6      ; Except for mode 4, proceed to the stored role.
08:A7EB   8   8   LDA #$04
08:A7ED   8   8   STA $01           ; Enter cleanup mode immediately.
08:A7EF   8   8   LDA #$06
08:A7F1   8   8   STA $37           ; Write role 6 provisionally. The next handler tests the mirror again.
08:A7F3   8   8   JMP $AA52         ; Skip movement and normal owner acknowledgment.
```

### 08:A7F6

Select the active projectile role.

```asm
; Source    M   X   Instruction       Interpretation
08:A7F6   8   8   LDX $37           ; The factory stores the role as an even offset, not an ordinal.
08:A7F8   8   8   JMP ($A7FB,X)     ; Offsets 0, 2, 4 and 6 select words relative to $08:A7FB.
```

### 08:A803

Run the pincer step before contact and animation.

```asm
; Source    M   X   Instruction       Interpretation
08:A803   8   8   LDX $03           ; Read the pincer step from +$03.
08:A805   8   8   JSR ($A818,X)     ; Call the setup, outbound or return routine through the three bank $08 words.
08:A808   8   8   JSL $04CB74       ; Poll weapons after every step, including acknowledgment.
08:A80C   8   8   JSL $04CB31       ; Run the player contact routine after weapon polling.
08:A810   8   8   JSL $04B94A       ; Advance the selected animation.
08:A814   8   8   JML $04BCA2       ; Tail-transfer to the common final routine.
```

### 08:A81E

Read the saved throw angle through the owner link.

```asm
; Source    M   X   Instruction       Interpretation
08:A81E   8   8   REP #$10          ; Widen both index registers for the body address.
08:A820   8  16   LDX $38           ; Use the body direct-page base saved at $03:D68F.
08:A822   8  16   LDA $0035,X       ; Load the windup selector from body +$35.
08:A825   8  16   STA $35           ; Retain it locally for both script selections.
08:A827   8  16   SEP #$10
08:A829   8   8   BEQ $08:A839      ; Z still reflects the owner byte. Zero selects the horizontal branch.
08:A82B   8   8   LDA $11
08:A82D   8   8   BIT #$40
08:A82F   8   8   BEQ $08:A835      ; A clear child facing bit selects the negative-X diagonal.
08:A831   8   8   LDX #$10          ; Offset $10 gives (+361,+361) before doubling.
08:A833   8   8   BRA $08:A845      ; Join the vector load.
```

### 08:A835

Choose the left diagonal.

```asm
; Source    M   X   Instruction       Interpretation
08:A835   8   8   LDX #$70          ; Offset $70 gives (-361,+361) before doubling.
08:A837   8   8   BRA $08:A845      ; Continue at the common vector load.
```

### 08:A839

Choose horizontal travel from facing bit 6.

```asm
; Source    M   X   Instruction       Interpretation
08:A839   8   8   LDA $11
08:A83B   8   8   BIT #$40
08:A83D   8   8   BEQ $08:A843      ; Branch left when bit 6 is clear.
08:A83F   8   8   LDX #$20          ; Offset $20 gives (+512,0) before doubling.
08:A841   8   8   BRA $08:A845      ; Continue at the common vector load.
```

### 08:A843

Choose horizontal travel to the left.

```asm
; Source    M   X   Instruction       Interpretation
08:A843   8   8   LDX #$60          ; Offset $60 gives (-512,0) before doubling.
```

### 08:A845

Double both signed vector words and initialize contact and script fields.

```asm
; Source    M   X   Instruction       Interpretation
08:A845   8   8   REP #$20          ; Use 16-bit A and the selected 8-bit byte offset.
08:A847  16   8   LDA $06E18E,X     ; Read X from a four-byte vector record at $06:E18E + X.
08:A84B  16   8   ASL A
08:A84C  16   8   STA $1A           ; Store the doubled horizontal component.
08:A84E  16   8   LDA $06E190,X     ; Read the adjacent vertical word.
08:A852  16   8   ASL A
08:A853  16   8   STA $1C           ; Positive stored Y moves upward because integration subtracts this word.
08:A855  16   8   LDA #$EF74
08:A858  16   8   STA $20           ; Write descriptor offset $EF74.
08:A85A  16   8   LDA #$F128
08:A85D  16   8   STA $31           ; Overwrite the copied +$31 word with $F128.
08:A85F  16   8   SEP #$20
08:A861   8   8   LDA #$40
08:A863   8   8   TSB $00           ; Set bit 6 of child status without clearing the active bit.
08:A865   8   8   STZ $3A           ; Reset the byte counter before motion.
08:A867   8   8   LDA #$02
08:A869   8   8   STA $03           ; Set step 2 for the next update.
08:A86B   8   8   LDA #$04
08:A86D   8   8   STA $26           ; Set contact damage to four.
08:A86F   8   8   STA $27           ; Set health to four.
08:A871   8   8   LDA #$0D
08:A873   8   8   STA $28           ; Select receiver $0D.
08:A875   8   8   LDA $35
08:A877   8   8   CLC
08:A878   8   8   ADC #$08
08:A87A   8   8   JSL $04B967       ; Apply script 8 or 10 from the saved selector plus eight.
08:A87E   8   8   JSL $02D636       ; Refresh visibility before the common collision calls.
08:A882   8   8   RTS
```

### 08:A883

Count each outward move and reverse both components on first contact.

```asm
; Source    M   X   Instruction       Interpretation
08:A883   8   8   INC $3A           ; Increment the byte counter before moving, including the impact tick.
08:A885   8   8   JSL $02D78E       ; Integrate the two velocity components.
08:A889   8   8   JSL $04C0F7       ; Run the terrain correction before inspecting the flags.
08:A88D   8   8   LDA $2B
08:A88F   8   8   BEQ $08:A8B2      ; Zero flags skip both negations and the script change.
08:A891   8   8   REP #$20
08:A893  16   8   LDA $1A
08:A895  16   8   EOR #$FFFF
08:A898  16   8   INC A
08:A899  16   8   STA $1A           ; Complement and increment the horizontal word to negate it.
08:A89B  16   8   LDA $1C
08:A89D  16   8   EOR #$FFFF
08:A8A0  16   8   INC A
08:A8A1  16   8   STA $1C           ; Negate vertical speed even for a side contact. Retain the corrected position.
08:A8A3  16   8   SEP #$20
08:A8A5   8   8   LDA $35
08:A8A7   8   8   CLC
08:A8A8   8   8   ADC #$07
08:A8AA   8   8   JSL $04B967       ; Select return script 7 or 9 using the same saved selector.
08:A8AE   8   8   LDA #$04
08:A8B0   8   8   STA $03           ; Set pincer step 4.
08:A8B2   8   8   JSL $02D636       ; Both outbound paths refresh visibility.
08:A8B6   8   8   RTS
```

### 08:A8B7

Count down before any return move.

```asm
; Source    M   X   Instruction       Interpretation
08:A8B7   8   8   DEC $3A           ; Decrement the byte count with no saturation.
08:A8B9   8   8   BEQ $08:A8C1      ; Zero acknowledges the owner immediately. For a nonwrapping outward count N this yields N - 1 return moves.
08:A8BB   8   8   JSL $02D78E       ; Move with reversed speed, skipping terrain checks.
08:A8BF   8   8   BRA $08:A8D8      ; Continue at the return visibility refresh.
```

### 08:A8C1

Acknowledge the owner and queue ordinary cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:A8C1   8   8   LDA #$04
08:A8C3   8   8   STA $01           ; Mode 4 sends the next dispatch to cleanup.
08:A8C5   8   8   STZ $02           ; Clear the secondary state.
08:A8C7   8   8   STZ $03           ; Clear the motion step.
08:A8C9   8   8   REP #$10
08:A8CB   8  16   LDX $38           ; Reload the linked body address with 16-bit X.
08:A8CD   8  16   LDA $003C,X       ; Read body flags directly through the link.
08:A8D0   8  16   ORA #$80
08:A8D2   8  16   STA $003C,X       ; Set bit 7 while preserving all seven lower bits.
08:A8D5   8  16   SEP #$10
08:A8D7   8   8   RTS               ; Return directly to $08:A808 without a move, owner position snap or visibility refresh.
```

### 08:A8D8

Refresh only on nonterminal return moves.

```asm
; Source    M   X   Instruction       Interpretation
08:A8D8   8   8   JSL $02D636       ; Recompute visibility after integration.
08:A8DC   8   8   RTS               ; Resume the common weapon and player checks.
```

### 03:D244

Choose the defeat animation from attachment state.

```asm
; Source    M   X   Instruction       Interpretation
03:D244   8   8   LDA #$04
03:D246   8   8   STA $01           ; Set body mode 4 for defeat.
03:D248   8   8   STZ $02           ; Clear the action.
03:D24A   8   8   STZ $03           ; Clear the step.
03:D24C   8   8   STZ $3A           ; Reset body +$3A, distinct from the child distance byte.
03:D24E   8   8   LDA $3C
03:D250   8   8   BPL $03:D256      ; A missing pincer selects animation $0D.
03:D252   8   8   LDA #$0C          ; An attached pincer selects animation $0C.
03:D254   8   8   BRA $03:D258      ; Converge on animation selection.
```

### 03:D256

Select the detached defeat animation.

```asm
; Source    M   X   Instruction       Interpretation
03:D256   8   8   LDA #$0D          ; Use $0D when the attachment flag is clear.
```

### 03:D258

Install the defeat animation before publishing the mode.

```asm
; Source    M   X   Instruction       Interpretation
03:D258   8   8   JSL $04B967       ; Apply the selector chosen by the attachment test.
```

### 03:D25C

Mirror the body state for projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:D25C   8   8   LDA $01
03:D25E   8   8   STA $1F54         ; Publish body mode, including 4 on defeat.
03:D261   8   8   LDA $02
03:D263   8   8   STA $1F55         ; Publish body action.
03:D266   8   8   LDA $03
03:D268   8   8   STA $1F56         ; Publish body step.
03:D26B   8   8   JSL $02D636       ; Refresh body visibility.
03:D26F   8   8   JSL $04B94A       ; Clock the selected body animation.
03:D273   8   8   JML $04BCA2       ; Transfer to the common final routine.
```

### 08:AA52

Allow a new defeat to override pending ordinary pincer cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:AA52   8   8   LDA $1F54         ; Read the global mode again even when entered directly from mode 4.
08:AA55   8   8   CMP #$04
08:AA57   8   8   BNE $08:AA5D      ; If the mirror differs from 4, keep the current role, normally zero for an acknowledged pincer.
08:AA59   8   8   LDA #$08
08:AA5B   8   8   STA $37           ; Replace the role with 8 while defeat is published.
08:AA5D   8   8   LDX $37
08:AA5F   8   8   JMP ($AA62,X)     ; Select one of five bank $08 words at even byte offsets 0 through 8.
```

### 08:AA6C

Free a normally returned pincer.

```asm
; Source    M   X   Instruction       Interpretation
08:AA6C   8   8   JML $02D933       ; Tail-transfer directly to shared slot clearing.
```

### 08:AA70

Request a defeat effect, then free the pincer.

```asm
; Source    M   X   Instruction       Interpretation
08:AA70   8   8   JSL $04D6E0       ; Use the child integer position as effect origin.
08:AA74   8   8   JML $02D933       ; Clear the projectile even when the separate effect allocation fails.
```

### 04:D6E0

Stage the effect request at the child coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP               ; Save caller flags for the shared allocator exit.
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Request cue $23.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Store integer child X in scratch word $0000.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Store integer child Y in scratch word $0002.
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Store $0508 as two adjacent setup bytes.
04:D6F9  16   8   BRA $04:D6AF      ; Branch with M16/X8 to the effect allocator.
```

### 04:D6AF

Allocate the auxiliary slot and restore caller flags on either result.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10          ; Widen the slot index.
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; Request a separate slot from $02:D859.
04:D6B7   8  16   BNE $04:D6DE      ; On failure jump directly to flag restoration.
04:D6B9   8  16   INC $0000,X       ; Mark the effect slot active.
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Set the effect object ID to 2.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Copy scratch byte $08 into effect +$16.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Copy scratch byte $05 into effect +$0B.
04:D6CD   8  16   STZ $0018,X       ; Zero effect +$18.
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Copy the integer X word.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy the integer Y word.
04:D6DE  16  16   PLP               ; Restore the status saved at $04:D6E0, including M8/X8 for this call.
```

### 04:D6DF

Return to the cleanup handler.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; The caller continues at the unconditional slot release.
```

### 02:D933

Release a slot by clearing selected words.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Use word stores while preserving the index width.
02:D935  16   8   STZ $00           ; Clear status and mode, making the first word eligible for a later allocation.
02:D937  16   8   STZ $02           ; Clear both state bytes.
02:D939  16   8   STZ $0E           ; Clear +$0E and +$0F together.
02:D93B  16   8   STZ $2C           ; Clear +$2C and +$2D. This routine leaves the coordinate fractions and owner link in memory.
02:D93D  16   8   SEP #$20          ; Restore the byte accumulator.
02:D93F   8   8   RTL
```

## Sources

- `docs/bosses/review/X3-CrushCrawfish.md`
- `docs/bosses/review/crush-crawfish/Projectile.md`
- `docs/bosses/review/crush-crawfish/Contact.md`
- `XSharp.Bosses.X3/Controllers/CrushCrawfishControl.cs`
- `XSharp.Bosses.X3/Controllers/CrushCrawfishProjectileControl.cs`
- `XSharp.Bosses.X3/CrushCrawfishShot.cs`
- `XSharp.Tests/X3CrushCrawfishControlTests.cs`
- `XSharp.Tests/X3CrushCrawfishProjectileControlTests.cs`

## Open questions

- The order of body and projectile ticks, camera movement, collision side effects and effective animation timing need consecutive reference updates. The final return skips $02:D636 whereas CrushCrawfishProjectileControl.Advance recomputes Visible after MoveClaw. A camera crossing on this tick is an untested case.
- Allocation failure leaves bit 7 clear in this path. A permanent encounter stall is not established because other actors, damage or room transitions may intervene. A full byte of outward moves can wrap, but no long trajectory was observed.
- The defeat path references shared $1F54 rather than reading the linked owner. The managed host has separate owner-lifetime guards. Exact ordering of shared-state publication and optional effect allocation was not tested.
- This review covers the detachable pincer. Body grab and escape, volley and reverse carry follow other paths. The wider uses of body +$3D, descriptor +$31 and low bits of +$3C remain outside this trace.
