# X3 — Neon Tiger charge jump, aerial claw and landing

Static review of the supplied USA X3 revision. The phase entry sets M8/X8. The charge action indexes bank-$13 words directly with even byte offsets. Launch stores an upward speed of eight pixels per update and a decrement of one quarter pixel per update squared. Movement precedes both comparisons. Integer player minus boss deltas must fall in [-48, 48) horizontally and [-24, 24) vertically, with unsigned 16-bit wrap after bias. On an uninterrupted search, movement 32 reaches zero vertical velocity. Movement 33 can still produce a claw because only a miss tests the new negative sign. Success commits the attack before seeking a slot. Both marker waits keep moving, and the floor probe first runs on a later dispatch of step $14. This ordering agrees with Charge, Move and Near in the managed controller.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Neon Tiger direct page | +$01 | 1 | Even phase byte offset. Combat uses $02. | `13:DCA2` |
| Neon Tiger direct page | +$02 | 1 | Even combat action offset. Charge uses $0C and recovery clears it to zero. | `13:DE48`, `13:E278` |
| Neon Tiger direct page | +$03 | 1 | Even byte offset into the charge subtable. $0C prepares launch, $0E seeks, $10 and $12 wait on attack markers, $14 probes the floor, $16 lands and $18 recovers. | `13:E0BB`, `13:E1BF`, `13:E1F0`, `13:E1FB`, `13:E21D`, `13:E22A`, `13:E23D`, `13:E251`, `13:E27A` |
| Neon Tiger direct page | +$04 | 3 | X position with fractional byte first and 16-bit integer at +$05. The range helper and initial claw copy omit the fraction. | `02:D791`, `02:D795`, `02:D7A2`, `02:DAAB`, `13:E482` |
| Neon Tiger direct page | +$07 | 3 | Y position with fractional byte first and 16-bit integer at +$08. The positive screen direction is down. | `02:D7A7`, `02:D7AB`, `02:DACA`, `13:E487` |
| Neon Tiger direct page | +$0F | 1 | Script flags. Bit $40 gates the active step and bit $80 gates terminal transitions. | `13:E1B9`, `13:E215`, `13:E224`, `13:E24B` |
| Neon Tiger direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update, cleared at launch. | `13:E1C7`, `13:E1C9`, `02:D715`, `02:D793` |
| Neon Tiger direct page | +$1C | 2 | Signed native vertical velocity in 1/256 pixel per update. Launch stores $0800 and the miss branch inspects the high byte after acceleration. | `13:E1C3`, `13:E1C5`, `02:D707`, `02:D7A9`, `13:E1EA` |
| Neon Tiger direct page | +$1E | 1 | Unsigned vertical acceleration subtracted from stored upward speed every motion call. $40 equals 0.25 pixel per update squared. | `13:E1CD`, `02:D6FC`, `02:D6FE` |
| Neon Tiger direct page | +$1F | 1 | Unsigned horizontal decrement used even during the jump. No write to this byte appears in the launch block. | `02:D70A`, `02:D70C` |
| Neon Tiger direct page | +$28 | 1 | Receiver restored to $19 when the recovery counter reaches zero. | `13:E27E` |
| Neon Tiger direct page | +$2B | 1 | Contact mask after terrain processing. Bit $04 selects the landing branch. | `13:E235`, `13:E237` |
| Neon Tiger direct page | +$36 | 1 | Charge level decremented once per expired ten-update recovery interval. | `13:E262` |
| Neon Tiger direct page | +$39 | 1 | Recovery timer expressed in body updates. Reloaded with ten while levels remain. | `13:E255`, `13:E25E`, `13:E268` |
| Neon Tiger direct page | +$3B | 1 | Claw variant byte set to one by the aerial path and copied on successful allocation. | `13:E205`, `13:E40C` |
| Low RAM | $09DD | 2 | Player integer X used by the horizontal range check. | `02:DAA7` |
| Low RAM | $09E0 | 2 | Player integer Y used by the vertical range check. | `02:DAC6` |
| Low RAM | $1F57 | 1 | Saved receiver restored together with the active one. | `13:E280` |
| Hostile slot indexed by X | +$0A | 1 | Hostile type byte set to $25. | `13:E468` |
| Hostile slot indexed by X | +$0B | 1 | Claw variant copied from the body. One selects the air form. | `13:E40E` |
| Hostile slot indexed by X | +$38 | 2 | Little-endian direct-page base of the parent. This value is produced dynamically by TDC. | `13:E48C`, `13:E48D` |
| Hostile slot indexed by X | +$3C | 1 | Claw dispatch offset $02 written only on successful allocation. | `13:E413` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:DCA9` | `40 DE` | `13` | `13:DE40` | `13:DCA4` | Phase $02 in the bank-$13 word table at $DCA7. |
| `13:DECC` | `BB E0` | `13` | `13:E0BB` | `13:DE4A` | Charge action $0C in the eight-word combat table at $DEC0. |
| `13:E0CA` | `AA E1` | `13` | `13:E1AA` | `13:E0BD` | Charge step $0A selects ground claw completion through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E0CC` | `B9 E1` | `13` | `13:E1B9` | `13:E0BD` | Charge step $0C selects launch through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E0CE` | `D6 E1` | `13` | `13:E1D6` | `13:E0BD` | Charge step $0E selects airborne search through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E0D0` | `11 E2` | `13` | `13:E211` | `13:E0BD` | Charge step $10 selects active-marker wait through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E0D2` | `20 E2` | `13` | `13:E220` | `13:E0BD` | Charge step $12 selects terminal-marker wait through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E0D4` | `2D E2` | `13` | `13:E22D` | `13:E0BD` | Charge step $14 selects floor probe through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E0D6` | `4B E2` | `13` | `13:E24B` | `13:E0BD` | Charge step $16 selects landing wait through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E0D8` | `5E E2` | `13` | `13:E25E` | `13:E0BD` | Charge step $18 selects charge recovery through a bank-$13 word at $E0C0 plus the unscaled byte offset. |
| `13:E1D7` | `F8 D6 02` | encoded | `02:D6F8` | `13:E1D6` | Integrate accelerated movement before the range checks. |
| `13:E1DD` | `99 DA 02` | encoded | `02:DA99` | `13:E1DC` | Horizontal radius test. |
| `13:E1E5` | `B8 DA 02` | encoded | `02:DAB8` | `13:E1E4` | Vertical radius test. |
| `13:E208` | `01 E4` | `13` | `13:E401` | `13:E207` | Attempt to allocate a claw in the current program bank. |
| `13:E20D` | `67 B9 04` | encoded | `04:B967` | `13:E20C` | Select the aerial claw script regardless of slot availability. |
| `13:E232` | `F7 C0 04` | encoded | `04:C0F7` | `13:E231` | Resolve terrain contact before the floor-bit test. |
| `13:E404` | `DE D8 02` | encoded | `02:D8DE` | `13:E403` | Request a free hostile slot. |
| `13:E40A` | `61 E4` | `13` | `13:E461` | `13:E409` | Populate the new slot and retain the parent address. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:DCA0

Select the combat phase in bank $13.

```asm
; Source    M   X   Instruction       Interpretation
13:DCA0   8   8   SEP #$30          ; SEP sets both the accumulator and index widths to eight bits before the phase lookup.
13:DCA2   8   8   LDX $01           ; Phase $02 addresses the second word in the table.
13:DCA4   8   8   JMP ($DCA7,X)     ; Use the phase directly as a byte offset in the program bank.
```

### 13:DE40

Call the current combat action before post-action processing.

```asm
; Source    M   X   Instruction       Interpretation
13:DE40   8   8   JSL $04D8D5       ; First shared combat call. Its internal work is outside this review.
13:DE44   8   8   JSL $02DF64       ; Second shared call precedes reading the action.
13:DE48   8   8   LDX $02           ; The charge action uses byte offset $0C.
13:DE4A   8   8   JSR ($DEC0,X)     ; The indexed JSR supplies the return address for the selected charge step.
```

### 13:E0BB

Dispatch the charge step through thirteen two-byte entries.

```asm
; Source    M   X   Instruction       Interpretation
13:E0BB   8   8   LDX $03           ; Read an even step in the range $00 through $18 for normal charge progression.
13:E0BD   8   8   JMP ($E0C0,X)     ; Tail-dispatch in program bank $13. The first word is at $E0C0 and the final word ends at $E0D9. No explicit bounds check occurs here.
```

### 13:E1AA

Leave the ground claw and enter the jump preparation pose.

```asm
; Source    M   X   Instruction       Interpretation
13:E1AA   8   8   LDA $0F
13:E1AC   8   8   BPL $13:E1B8      ; Keep step $0A until bit 7 of the script flags is set. The return is also shared by step $0C.
13:E1AE   8   8   LDA #$0C
13:E1B0   8   8   STA $03           ; Schedule jump preparation at step $0C.
13:E1B2   8   8   LDA #$03
13:E1B4   8   8   JSL $04B967       ; Select script $03. Its terminal flag controls launch.
13:E1B8   8   8   RTS
```

### 13:E1B9

Arm the upward launch without displacing the body on this update.

```asm
; Source    M   X   Instruction       Interpretation
13:E1B9   8   8   LDA $0F
13:E1BB   8   8   BPL $13:E1B8      ; A clear terminal flag returns through $13:E1B8.
13:E1BD   8   8   LDA #$0E
13:E1BF   8   8   STA $03           ; Step $0E runs the movement and proximity checks on the next dispatch.
13:E1C1   8   8   LDA #$08
13:E1C3   8   8   STA $1D           ; Set the high byte of the upward velocity to eight.
13:E1C5   8   8   STZ $1C           ; Clear the fractional byte to complete $0800.
13:E1C7   8   8   STZ $1A           ; Clear horizontal fractional velocity.
13:E1C9   8   8   STZ $1B           ; Clear the signed horizontal high byte. The horizontal acceleration byte at +$1F is untouched here.
13:E1CB   8   8   LDA #$40
13:E1CD   8   8   STA $1E           ; Set vertical deceleration to $40 units of 1/256 pixel per update squared.
13:E1CF   8   8   LDA #$05
13:E1D1   8   8   JSL $04B967       ; Select script $05 before returning.
13:E1D5   8   8   RTS
```

### 13:E1D6

Test horizontal and vertical distance after applying both acceleration and motion.

```asm
; Source    M   X   Instruction       Interpretation
13:E1D6   8   8   JSL $02D6F8       ; Subtract the acceleration bytes from stored velocities and apply the new velocities to the coordinates.
13:E1DA   8   8   LDY #$30          ; Use a horizontal radius of 48 pixels.
13:E1DC   8   8   JSL $02DA99       ; Compare the integer X difference using the biased unsigned test.
13:E1E0   8   8   BCS $13:E1EA      ; A horizontal miss skips the vertical comparison and reaches the velocity sign test.
13:E1E2   8   8   LDY #$18          ; Use a vertical radius of 24 pixels.
13:E1E4   8   8   JSL $02DAB8       ; Compare integer Y with the same asymmetric endpoints.
13:E1E8   8   8   BCC $13:E1F9      ; A vertical hit after a horizontal hit wins even on the first descending update.
```

### 13:E1EA

On a miss, end the search only for strictly negative native vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
13:E1EA   8   8   LDA $1D           ; Test the high byte of updated velocity, whose native positive direction is up.
13:E1EC   8   8   BPL $13:E1F8      ; A zero or positive value keeps step $0E. The apex still permits a later test.
13:E1EE   8   8   LDA #$14
13:E1F0   8   8   STA $03           ; Switch to the landing search at step $14 without another movement on this update.
13:E1F2   8   8   LDA #$0B
13:E1F4   8   8   JSL $04B967       ; Select falling script $0B on the missed-attack path.
13:E1F8   8   8   RTS
```

### 13:E1F9

Commit to one air claw and start its script even when the hostile pool is full.

```asm
; Source    M   X   Instruction       Interpretation
13:E1F9   8   8   LDA #$10
13:E1FB   8   8   STA $03           ; Step $10 is committed before allocation, so a failed attempt cannot retry through the proximity check.
13:E1FD   8   8   LDA #$73
13:E1FF   8   8   JSL $01802B       ; Send cue ID $73 before requesting a slot.
13:E203   8   8   LDA #$01
13:E205   8   8   STA $3B           ; Set claw variant 1 for the aerial form.
13:E207   8   8   JSR $E401         ; Attempt allocation. This caller does not branch on the result.
13:E20A   8   8   LDA #$10
13:E20C   8   8   JSL $04B967       ; Start script $10 on either allocation result.
13:E210   8   8   RTS
```

### 13:E211

Wait for the active marker while continuing airborne movement.

```asm
; Source    M   X   Instruction       Interpretation
13:E211   8   8   JSL $02D6F8       ; Apply gravity and move before sampling the script flags.
13:E215   8   8   LDA $0F
13:E217   8   8   BIT #$40          ; Check the attack marker independently of the terminal flag.
13:E219   8   8   BEQ $13:E21F      ; No marker keeps the current step.
13:E21B   8   8   LDA #$12
13:E21D   8   8   STA $03           ; Advance to $12 once, with no additional child allocation.
13:E21F   8   8   RTS
```

### 13:E220

Wait for the terminal marker of the air strike.

```asm
; Source    M   X   Instruction       Interpretation
13:E220   8   8   JSL $02D6F8       ; Continue accelerated motion without the floor probe.
13:E224   8   8   LDA $0F
13:E226   8   8   BPL $13:E22C      ; A clear bit 7 leaves the controller waiting in $12.
13:E228   8   8   LDA #$14
13:E22A   8   8   STA $03           ; Schedule $14 and retain the current script. The missed-attack route selected $0B separately.
13:E22C   8   8   RTS
```

### 13:E22D

Begin the floor test and fall through to the landing marker check on contact.

```asm
; Source    M   X   Instruction       Interpretation
13:E22D   8   8   JSL $02D6F8       ; Move before requesting terrain resolution.
13:E231   8   8   JSL $04C0F7       ; Run the terrain helper before inspecting the contact mask.
13:E235   8   8   LDA $2B
13:E237   8   8   BIT #$04          ; Only floor bit $04 is tested here.
13:E239   8   8   BEQ $13:E22C      ; A miss shares the preceding RTS at $13:E22C.
13:E23B   8   8   LDA #$16
13:E23D   8   8   STA $03           ; Record landing step $16.
13:E23F   8   8   LDA #$70
13:E241   8   8   JSL $01802B       ; Send cue ID $70 for the landing.
13:E245   8   8   LDA #$0C
13:E247   8   8   JSL $04B967       ; Select script $0C. Execution immediately reaches the step $16 check.
```

### 13:E24B

Wait on the landing pose and arm charge recovery.

```asm
; Source    M   X   Instruction       Interpretation
13:E24B   8   8   LDA $0F           ; Read the fresh flags on the contact update or the current flags on a later dispatch.
13:E24D   8   8   BPL $13:E25D      ; Wait for the terminal marker before starting the countdown.
13:E24F   8   8   LDA #$18
13:E251   8   8   STA $03           ; Enter recovery step $18.
13:E253   8   8   LDA #$0A
13:E255   8   8   STA $39           ; Set ten updates for the first charge-level decrement.
13:E257   8   8   LDA #$00
13:E259   8   8   JSL $04B967       ; Select script zero during recovery.
13:E25D   8   8   RTS
```

### 13:E25E

Count down each remaining nonfinal charge level.

```asm
; Source    M   X   Instruction       Interpretation
13:E25E   8   8   DEC $39           ; Decrement the timer before testing it.
13:E260   8   8   BNE $13:E283      ; Return immediately while the timer is nonzero.
13:E262   8   8   DEC $36           ; Consume one charge level after ten updates.
13:E264   8   8   BEQ $13:E26F      ; Zero selects the final restoration path.
13:E266   8   8   LDA #$0A
13:E268   8   8   STA $39           ; Reload ten for another interval.
13:E26A   8   8   JSR $E3BF         ; Refresh the level-dependent state after decrement.
13:E26D   8   8   BRA $13:E283      ; Skip receiver restoration while any charge remains.
```

### 13:E26F

Restore the idle action and both receiver values at zero charge.

```asm
; Source    M   X   Instruction       Interpretation
13:E26F   8   8   JSR $E3BF         ; Refresh again at level zero.
13:E272   8   8   LDA #$00
13:E274   8   8   JSL $04B967       ; Reselect script zero.
13:E278   8   8   STZ $02           ; Return to action zero.
13:E27A   8   8   STZ $03           ; Clear the charge step.
13:E27C   8   8   LDA #$19
13:E27E   8   8   STA $28           ; Restore receiver $19.
13:E280   8   8   STA $1F57         ; Write the same value to the saved receiver in low RAM.
13:E283   8   8   RTS
```

### 13:E401

Allocate a claw with 16-bit slot indexing and an 8-bit accumulator.

```asm
; Source    M   X   Instruction       Interpretation
13:E401   8   8   REP #$10          ; Widen both index registers while preserving byte-sized writes.
13:E403   8  16   JSL $02D8DE       ; Request a hostile slot in X.
13:E407   8  16   BNE $13:E416      ; A nonzero result skips all slot writes and goes directly to width restoration.
13:E409   8  16   JSR $E461         ; Initialize the shared projectile fields on success.
13:E40C   8  16   LDA $3B           ; Read the variant from the parent direct page.
13:E40E   8  16   STA $000B,X       ; Copy the variant into the new slot.
13:E411   8  16   LDA #$02
13:E413   8  16   STA $003C,X       ; Set the child subtype to $02, identifying the claw path.
13:E416   8  16   SEP #$10          ; Both paths restore eight-bit index registers.
13:E418   8   8   RTS
```

### 13:E461

Populate the new hostile record and store its parent direct-page address.

```asm
; Source    M   X   Instruction       Interpretation
13:E461   8  16   REP #$10          ; The claw allocator already entered with X and Y wide.
13:E463   8  16   INC $0000,X       ; Increment the slot status byte.
13:E466   8  16   LDA #$25
13:E468   8  16   STA $000A,X       ; Install hostile type $25.
13:E46B   8  16   LDA $18
13:E46D   8  16   STA $0018,X       ; Copy the parent byte at +$18.
13:E470   8  16   LDA $16
13:E472   8  16   INC A
13:E473   8  16   STA $0016,X       ; Store the parent assembly number plus one.
13:E476   8  16   LDA $11
13:E478   8  16   ORA $38           ; Combine the two parent attribute bytes before adding two.
13:E47A   8  16   CLC
13:E47B   8  16   ADC #$02
13:E47D   8  16   STA $0011,X       ; Write the resulting byte to the slot.
13:E480   8  16   REP #$20          ; Use 16-bit transfers for coordinates and owner address.
13:E482  16  16   LDA $05
13:E484  16  16   STA $0005,X       ; Copy integer X, excluding the fractional byte.
13:E487  16  16   LDA $08
13:E489  16  16   STA $0008,X       ; Copy integer Y, excluding the fractional byte.
13:E48C  16  16   TDC               ; TDC retrieves the current parent direct-page base.
13:E48D  16  16   STA $0038,X       ; Store that 16-bit base as the owner reference, with no bank byte.
13:E490  16  16   SEP #$20          ; Narrow A and keep indexes wide for the caller.
13:E492   8  16   RTS
```

### 02:D6F8

Apply unsigned acceleration bytes to signed velocity words before integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Save the caller status, including both width bits.
02:D6F9   8   8   REP #$20          ; Use word arithmetic for both components.
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Zero-extend the low acceleration byte.
02:D701  16   8   SBC $1C           ; Compute acceleration minus old vertical velocity.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A             ; The complement and increment reverse that difference.
02:D707  16   8   STA $1C           ; Store old vertical velocity minus the unsigned value at +$1E.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Keep the horizontal acceleration byte at +$1F.
02:D70F  16   8   SBC $1A           ; Apply the same reversed subtraction to X.
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Store the updated horizontal velocity.
02:D717  16   8   BRA $02:D78F      ; Enter the position integrator after its own status save.
```

### 02:D78F

Integrate X by addition and Y by subtraction in native coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Clear carry and select 16-bit A for the fractional and low integer position bytes.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Write the low X word after adding signed horizontal velocity.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; A nonnegative high velocity byte keeps A at zero. A negative byte produces $FF for sign extension.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Propagate the carry and sign extension into the X page.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract native vertical velocity with carry set, so positive velocity moves upward.
02:D7AB  16   8   STA $07           ; Store the fractional and low integer Y bytes. The page adjustment follows this excerpt.
```

### 02:DA99

Compute the horizontal half-open proximity interval.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP               ; Preserve caller flags for restoration before the carry result.
02:DA9A   8   8   REP #$20          ; Use 16-bit arithmetic while Y remains eight bits.
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF
02:DAA0  16   8   STA $0000         ; Store the zero-extended radius from Y.
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002         ; Store twice the radius for an unsigned comparison.
02:DAA7  16   8   LDA $09DD
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Subtract the boss integer X from the player integer X.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000         ; Bias by one radius, wrapping at 16 bits.
02:DAB1  16   8   CMP $0002         ; Accept only values below twice the radius.
02:DAB4  16   8   BCS $02:DAD8      ; At or above the limit, return with carry set.
02:DAB6  16   8   BRA $02:DAD5      ; Otherwise restore the caller status and explicitly clear carry.
```

### 02:DAB8

Repeat the biased interval check with player and body Y.

```asm
; Source    M   X   Instruction       Interpretation
02:DAB8   8   8   PHP               ; The caller enters this independent long call in eight-bit mode.
02:DAB9   8   8   REP #$20
02:DABB  16   8   TYA
02:DABC  16   8   AND #$00FF
02:DABF  16   8   STA $0000         ; Store the vertical radius in the same temporary word.
02:DAC2  16   8   ASL A
02:DAC3  16   8   STA $0002         ; Store its doubled value.
02:DAC6  16   8   LDA $09E0
02:DAC9  16   8   SEC
02:DACA  16   8   SBC $08           ; Compute player integer Y minus body integer Y.
02:DACC  16   8   CLC
02:DACD  16   8   ADC $0000         ; Bias the difference by the radius.
02:DAD0  16   8   CMP $0002         ; Compare as an unsigned word, including the negative endpoint only.
02:DAD3  16   8   BCS $02:DAD8      ; Branch to the miss return or fall through to the hit return.
```

### 02:DAD5

Restore status for an in-range result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD5  16   8   PLP               ; Recover the M8/X8 status saved by the tested axis.
```

### 02:DAD6

Return an accepted coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Clear carry after PLP to preserve the comparison outcome.
02:DAD7   8   8   RTL
```

### 02:DAD8

Restore status for an out-of-range result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Recover the caller status before setting the result flag.
```

### 02:DAD9

Return a rejected coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Set carry for either axis outside its interval.
02:DADA   8   8   RTL
```

## Sources

- `docs/bosses/review/X3-NeonTiger.md`
- `docs/bosses/review/neon-tiger/Timing.md`
- `docs/bosses/review/neon-tiger/Projectiles.md`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`

## Open questions

- The movement counts follow from arithmetic with no intervening action changes. No emulator, controller playback or whole-scene comparison was run.
- The native acceleration helper also reads +$1F. Managed Move assumes no horizontal acceleration here. Confirm the prior value across all charge entry and interruption paths before asserting equivalence.
- The motion excerpt ends at the low Y word write. Its upper page adjustment, the implementation of terrain resolution, damage interruptions and the child contact loop are outside these blocks.
