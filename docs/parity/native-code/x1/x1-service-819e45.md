# X1 — Stage 08 tired idle triggers small effect $31/07

The idle call at $81:831B checks stage $08 and bit 6 of the current animation flags before testing floor support. The normal 172-tick blink script has no such flag. The tired script has one-tick markers at offsets 0, 40 and 80 in its 120-tick cycle. These are script positions, not absolute frame numbers. Each eligible call tries to create small effect $31, variant 7 at player X plus or minus 11 and Y minus 3. The sign comes from player +$69 bit 6. The effect's own script reaches a terminal flag after 24 qualifying advances. That last advance still moves and submits the effect. The next ordinary dispatch retires it. Static evidence separates the stage-specific effect from blink animation. XSharp's PlayerX1StandPresentation retains image and duration but its StandCells pairs alone do not encode the bit-6 event.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F7A | 1 | Stage selector. The idle helper permits exactly $08. | `81:9E45` |
| Low WRAM | $1F9A | 1 | Unsigned source of the health threshold. Two logical shifts yield its integer quarter. | `81:9A66` |
| Player direct page $0BA8 | +$27 | 1 | Current health. A value equal to the quarter threshold still takes the tired path. | `81:9A6B` |
| Player direct page $0BA8 | +$73 | 1 | Health-dependent pose offset. $1D converts $22 into $3F. Zero keeps normal idle. | `81:9A71`, `81:9A86`, `81:8315`, `81:8393` |
| Player direct page $0BA8 | +$03 | 1 | Idle dispatch byte. Offset 0 initializes the pose and offset 2 resumes at the effect gate. | `81:9A84`, `81:82E9`, `81:82F4` |
| Player direct page $0BA8 | +$69 | 1 | Horizontal orientation via bit 6 of the high byte in the 16-bit read at +$68. Set adds 11 pixels, clear subtracts 11. | `81:9E75`, `81:9E77` |
| Player direct page $0BA8 | +$05 | 2 | Integer X in world pixels. The spawn reads this word without copying the preceding fraction. | `81:9E7D` |
| Player direct page $0BA8 | +$08 | 2 | Integer Y in world pixels. The spawn subtracts 3 before writing the child word. | `81:9E6A`, `81:9E6C` |
| Player or effect direct page | +$0F | 1 | Current script flags. Player bit 6 admits an effect attempt. Effect bit 7 triggers retirement on the next handler visit. The generic animation tick interprets bit 7 as a link indicator. | `81:9E4C`, `82:F92E`, `84:8EFD`, `84:8F44` |
| Player or effect direct page | +$13 | 1 | Record countdown in script advances. The loader sets it before the advance routine decrements it. | `84:8F3E`, `84:8EEE` |
| Player or effect direct page | +$14 | 2 | Current 16-bit script cursor within the selected data bank. A normal advance steps three bytes. | `84:8F20`, `84:8F38`, `84:8EF8` |
| Player or effect direct page | +$16 | 1 | Assembly index. Three times this byte selects a 24-bit directory record. | `82:F926`, `84:8F0E`, `84:8F18` |
| Small-effect record $1928 + $20 * i | +$00 | 2 | Allocation tests a zero header word. The low byte marks activity, the high byte is state. There are 31 records, indices 0 through 30. | `82:82D8`, `81:9E56`, `80:D363`, `82:F8FE`, `82:F902`, `82:839A` |
| Small-effect record $1928 + $20 * i | +$0A | 1 | Small-pool identity $31. Doubling it yields the $62 byte offset into the bank-$80 dispatch table. | `81:9E5B`, `80:D36B`, `80:D36D` |
| Small-effect record $1928 + $20 * i | +$0B | 1 | Variant 7 selects animation 7 and the smaller acceleration shared by nonzero variants. | `81:9E65`, `82:F919`, `82:F928` |
| Small-effect record $1928 + $20 * i | +$11 | 1 | Copied player attributes. Initialization keeps mask $70 and sets $04. | `81:9E60`, `82:F908`, `82:F90C` |
| Small-effect record $1928 + $20 * i | +$04 | 3 | Fixed-point X with low fraction and two integer bytes. Spawn sets the integer word only. Integration adds horizontal velocity. | `81:9E7F`, `82:8211`, `82:821E` |
| Small-effect record $1928 + $20 * i | +$07 | 3 | Fixed-point Y with low fraction and two integer bytes. Spawn sets the integer word only. Integration subtracts vertical velocity. | `81:9E6F`, `82:8227`, `82:823A` |
| Small-effect record $1928 + $20 * i | +$1A | 2 | Signed horizontal 8.8 velocity. Initially zero and unchanged by variant 7's zero horizontal term. | `82:F912`, `82:81CB`, `82:820F` |
| Small-effect record $1928 + $20 * i | +$1C | 2 | Signed vertical 8.8 velocity, positive upward. The first step is 8/256 pixel. After 24 steps the velocity is 192/256 and the net upward shift is 2400/256 pixels. | `82:F914`, `82:81BD`, `82:8225` |
| Small-effect record $1928 + $20 * i | +$1E | 2 | Two unsigned increments in 1/256 pixel per update squared. Vertical byte 8 for variant 7, horizontal byte zero. | `82:F91D`, `82:F920`, `82:81B6`, `82:81C0` |
| ROM bank $AF | $A254 | 2 | Relative selector $22 entry. $A210 plus $0168 yields $A378. Twelve three-byte idle records total 172 timer advances with no bit-6 events. The following signed displacement of minus 36 loops to the start. | `84:8F34`, `84:8F36`, `84:8F03` |
| ROM bank $AF | $A28E | 2 | Relative selector $3F entry. $A210 plus $01DF yields $A3EF. Seventeen records total 120 advances. $A3EF, $A3FE and $A40D carry $40 for one tick each, at offsets 0, 40 and 80. The final link is minus 51. | `84:8F34`, `84:8F36`, `84:8F44`, `81:9E4C` |
| ROM bank $AF | $AE3E | 2 | Assembly $17 selector 7. $AE30 plus $00A5 yields $AED5. Four successive records have duration 8 each, but the effect checks the fourth record's $80 flag before its timer can run down. The three previous timers consume 24 advances. | `84:8F34`, `84:8F36`, `82:F92E`, `82:F930` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:829A` | `66 9A` | `81` | `81:9A66` | `81:8299` | Refresh the pose offset ahead of action selection. |
| `81:82A1` | `E9 82` | `81` | `81:82E9` | `81:829E` | First little-endian action word selects the idle dispatch. |
| `81:82EE` | `F2 82` | `81` | `81:82F2` | `81:82EB` | First of the two substate words, offset zero. |
| `81:82F0` | `1B 83` | `81` | `81:831B` | `81:82EB` | Second idle substate word, offset two. |
| `81:8318` | `07 8F 84` | encoded | `84:8F07` | `81:8317` | Initialize an idle script before the first event test. |
| `81:831C` | `45 9E` | `81` | `81:9E45` | `81:831B` | Near call to the stage-specific effect helper. |
| `81:8396` | `60 95` | `81` | `81:9560` | `81:8395` | Transfer the standing selector to the shared pose timer. |
| `81:9E51` | `D3 82 82` | encoded | `82:82D3` | `81:9E50` | Find a small-effect record. |
| `80:F431` | `40 F5` | `80` | `80:F540` | `80:D36F` | Small pool $31 uses $F3CF plus $62. This is a bank-local word, not a direct long actor pointer. |
| `80:F541` | `FE F8 82` | encoded | `82:F8FE` | `80:F540` | Long call from the $31 wrapper to its handler. |
| `82:F92B` | `07 8F 84` | encoded | `84:8F07` | `82:F92A` | Initialize the script by tail call. |
| `82:F933` | `98 83 82` | encoded | `82:8398` | `82:F932` | Terminal cleanup tail call. |
| `82:F937` | `EA 8E 84` | encoded | `84:8EEA` | `82:F936` | Advance the effect script. |
| `82:F93B` | `B2 81 82` | encoded | `82:81B2` | `82:F93A` | Update velocity and integrate positions. |
| `82:F93F` | `B4 80 82` | encoded | `82:80B4` | `82:F93E` | Submit the active effect to the presentation routine. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Assembly zero directory entry. The low word is read here, the bank byte at $84:8F24. |
| `AF:A048` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Assembly $18 uses the same script table as assembly zero. Directory stride is three bytes. |
| `AF:A045` | `30 AE AF` | encoded | `AF:AE30` | `84:8F1C` | Assembly $17 directory entry for the small effect. The selector table starts at $AF:AE30. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8299

Select the health-dependent pose offset before action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:8299   8   8   JSR $9A66         ; The byte-mode player path calls the offset helper before selecting the action.
81:829C   8   8   LDX $02           ; Use the action as an even byte offset.
81:829E   8   8   JMP ($82A1,X)     ; Action zero indexes the first word at $81:82A1.
```

### 81:9A66

Set the tired offset at or below the quarter threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:9A66   8   8   LDA $1F9A         ; Read the unsigned threshold source.
81:9A69   8   8   LSR A             ; Two logical right shifts divide by four, dropping the remainder.
81:9A6A   8   8   LSR A
81:9A6B   8   8   CMP $27           ; Compare the quotient against the player's health.
81:9A6D   8   8   BCC $81:9A74      ; Carry clear means health is greater than the quotient.
81:9A6F   8   8   LDA #$1D
81:9A71   8   8   STA $73           ; Store $1D for the low-health path. This path does not itself reset +$03.
81:9A73   8   8   RTS
```

### 81:9A74

Clear the offset and selectively restart the action.

```asm
; Source    M   X   Instruction       Interpretation
81:9A74   8   8   LDA $73
81:9A76   8   8   BEQ $81:9A88      ; If already clear, keep the current substate.
81:9A78   8   8   LDA $02
81:9A7A   8   8   BEQ $81:9A84      ; An idle player leaving this condition restarts its substate.
81:9A7C   8   8   CMP #$18
81:9A7E   8   8   BNE $81:9A86      ; Other actions skip the substate reset except for $18.
81:9A80   8   8   LDA $6A
81:9A82   8   8   BNE $81:9A86      ; Action $18 restarts only with +$6A zero.
81:9A84   8   8   STZ $03           ; Reset the substate before the next dispatch.
81:9A86   8   8   STZ $73           ; Drop the tired offset.
81:9A88   8   8   RTS
```

### 81:82E9

Select idle entry or continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:82E9   8   8   LDX $03           ; Substate 0 initializes the idle action. Substate 2 jumps directly to the effect check.
81:82EB   8   8   JMP ($82EE,X)     ; Read two-byte targets in bank $81. The adjacent words are data.
```

### 81:82F2

Prepare the initial idle state.

```asm
; Source    M   X   Instruction       Interpretation
81:82F2   8   8   LDA #$02
81:82F4   8   8   STA $03           ; Set the next idle dispatch to offset 2.
81:82F6   8   8   REP #$20          ; Widen A for the word stores.
81:82F8  16   8   LDA #$0178
81:82FB  16   8   STA $5C           ; Store the idle motion parameter.
81:82FD  16   8   LDA #$A552
81:8300  16   8   STA $20           ; Install the first idle descriptor.
81:8302  16   8   LDA #$A597
81:8305  16   8   STA $31           ; Install the second descriptor.
81:8307  16   8   JSR $992A         ; Set movement parameters. The helper narrows A at $81:9949.
```

### 81:830A

Select the pose on idle entry.

```asm
; Source    M   X   Instruction       Interpretation
81:830A   8   8   SEP #$20          ; Ensure byte A after movement setup.
81:830C   8   8   JSR $9588         ; The player pose helper chooses assembly $00 or $18.
81:830F   8   8   LDA #$00
81:8311   8   8   CLC
81:8312   8   8   ADC $6F           ; Add the current base selector.
81:8314   8   8   CLC
81:8315   8   8   ADC $73           ; Add the health-dependent offset to select the script.
81:8317   8   8   JSL $848F07       ; Load the first record before falling through to the effect check. The script helper preserves P.
```

### 81:831B

Read the current script event before testing support.

```asm
; Source    M   X   Instruction       Interpretation
81:831B   8   8   JSR $9E45         ; Both idle paths call the stage-specific helper.
81:831E   8   8   LDA $5E
81:8320   8   8   BIT #$04          ; Only after that call, test floor bit 2.
81:8322   8   8   BNE $81:8327      ; A set bit continues ordinary idle input.
81:8324   8   8   JMP $9658         ; Loss of support transfers control to the fall request.
```

### 81:8390

Supply the standing script selector on the idle continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:8390   8   8   LDA #$22          ; Normal standing uses $22.
81:8392   8   8   CLC
81:8393   8   8   ADC $73           ; With +$73 equal to $1D this becomes $3F.
81:8395   8   8   JMP $9560         ; Tail-call the pose timer. The helper can restart or advance the script, after the earlier idle effect check.
```

### 81:9E45

Qualify a stage-specific event using byte flags.

```asm
; Source    M   X   Instruction       Interpretation
81:9E45   8   8   LDA $1F7A
81:9E48   8   8   CMP #$08          ; Require stage selector $08.
81:9E4A   8   8   BNE $81:9E84      ; All other stages return without allocation.
81:9E4C   8   8   BIT $0F           ; BIT in 8-bit mode copies bit 6 of player +$0F into V. The accumulator is not a bit mask for BVC.
81:9E4E   8   8   BVC $81:9E84      ; Skip allocation if event bit 6 is clear.
81:9E50   8   8   JSL $8282D3       ; The small-effect search returns with byte A, wide X and Z indicating a free header.
```

### 82:82D3

Search 31 small-effect records in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Widen A and indexes before scanning.
82:82D5  16  16   LDX #$1928        ; First candidate is $1928.
82:82D8  16  16   LDA $0000,X       ; Inspect a full header word. Both active and state bytes must be zero.
82:82DB  16  16   BEQ $82:833B      ; A free header branches to the shared success exit without activating it yet.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance $20 bytes per occupied slot.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The exclusive bound is $1D08. The final candidate is $1CE8.
82:82E6  16  16   BCC $82:82D8      ; Repeat while X remains below the exclusive bound.
82:82E8  16  16   SEP #$20          ; Leave X wide on failure.
82:82EA   8  16   LDA #$01          ; Return A=1 and Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Signal allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X still holds the full 16-bit candidate address.
82:833D   8  16   RTL
```

### 81:9E54

Write the small-effect request and world position.

```asm
; Source    M   X   Instruction       Interpretation
81:9E54   8  16   BNE $81:9E82      ; On exhaustion jump to the mode reset, leaving the pool unchanged.
81:9E56   8  16   INC $0000,X       ; Increment just the low activity byte of the zero header.
81:9E59   8  16   LDA #$31
81:9E5B   8  16   STA $000A,X       ; Assign the small-pool identity $31.
81:9E5E   8  16   LDA $11
81:9E60   8  16   STA $0011,X       ; Copy the player's current attribute byte.
81:9E63   8  16   LDA #$07
81:9E65   8  16   STA $000B,X       ; Select variant 7.
81:9E68   8  16   REP #$21          ; Widen A and clear carry before coordinate arithmetic.
81:9E6A  16  16   LDA $08
81:9E6C  16  16   ADC #$FFFD        ; Subtract three pixels from integer player Y modulo 65536.
81:9E6F  16  16   STA $0008,X       ; Only the integer Y word is written. Fraction +$07 remains untouched.
81:9E72  16  16   LDA #$FFF5        ; Default horizontal displacement is minus eleven pixels.
81:9E75  16  16   BIT $68           ; With M16, BIT reads +$68 and +$69. V receives bit 14 of the word, which is bit 6 of +$69.
81:9E77  16  16   BVC $81:9E7C      ; If the bit is clear retain minus eleven.
81:9E79  16  16   LDA #$000B        ; Otherwise use plus eleven.
81:9E7C  16  16   CLC
81:9E7D  16  16   ADC $05           ; Add integer player X after clearing carry.
81:9E7F  16  16   STA $0005,X       ; Write integer X without replacing fraction +$04.
81:9E82  16  16   SEP #$30          ; Normalize A and both indexes on success and exhaustion.
```

### 81:9E84

Return to the idle floor test.

```asm
; Source    M   X   Instruction       Interpretation
81:9E84   8   8   RTS               ; Early stage or flag failure also reaches this return in byte mode.
```

### 80:D35B

Dispatch active records in the ordinary small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at the same pool base used by allocation.
80:D360  16   8   TCD               ; Use each record as direct page.
80:D361  16   8   SEP #$30          ; Dispatch in byte mode.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip records whose low activity byte is zero.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the display byte before running the actor.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the byte identity for a two-byte jump-table entry.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; ID $31 selects $80:F431 from table $80:F3CF.
80:D372   8   8   REP #$21          ; Widen A and clear carry after each dispatched or skipped record.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Move to the next $20-byte record.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before $1D08.
80:D37D  16   8   SEP #$30          ; Leave the loop in byte mode.
80:D37F   8   8   RTS
```

### 80:F540

Bridge the local table to the bank-$82 effect handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F540   8   8   JSL $82F8FE       ; Call the small-pool $31 implementation with the effect as direct page.
80:F544   8   8   RTS               ; Return to the small-pool scan after the long call completes.
```

### 82:F8FE

Initialize the first dispatch of small effect $31.

```asm
; Source    M   X   Instruction       Interpretation
82:F8FE   8   8   LDA $01
82:F900   8   8   BNE $82:F92E      ; Any nonzero state takes the continuation.
82:F902   8   8   INC $01           ; Promote the zero state to one.
82:F904   8   8   STZ $18           ; Clear the auxiliary byte.
82:F906   8   8   LDA $11
82:F908   8   8   AND #$70          ; Keep attribute bits 4 through 6 from the source.
82:F90A   8   8   ORA #$04
82:F90C   8   8   STA $11           ; Set bit 2 and save the resulting attributes.
82:F90E   8   8   STZ $12           ; Clear the adjacent attribute byte.
82:F910   8   8   REP #$20
82:F912  16   8   STZ $1A           ; Zero horizontal speed.
82:F914  16   8   STZ $1C           ; Zero vertical speed.
82:F916  16   8   LDA #$0010
82:F919  16   8   LDX $0B
82:F91B  16   8   BEQ $82:F920      ; Variant zero keeps acceleration $0010.
82:F91D  16   8   LDA #$0008        ; Every nonzero variant, including 7, uses $0008.
82:F920  16   8   STA $1E           ; Write both bytes, clearing the horizontal term at +$1F.
82:F922  16   8   SEP #$20
82:F924   8   8   LDA #$17
82:F926   8   8   STA $16           ; Select assembly $17.
82:F928   8   8   LDA $0B           ; Use the variant as the script selector.
82:F92A   8   8   JML $848F07       ; Tail-call initialization. This branch skips motion and the explicit display submission.
```

### 82:F92E

Check for a terminal flag before advancing.

```asm
; Source    M   X   Instruction       Interpretation
82:F92E   8   8   LDA $0F
82:F930   8   8   BPL $82:F936      ; Continue while bit 7 of the current flags is clear.
82:F932   8   8   JML $828398       ; A terminal record retires on this dispatch without decrementing its duration again.
```

### 82:F936

Advance, integrate and submit the small effect.

```asm
; Source    M   X   Instruction       Interpretation
82:F936   8   8   JSL $848EEA       ; Advance the script first. Entering a terminal record does not cancel this pass.
82:F93A   8   8   JSL $8281B2       ; Update both speeds and integrate positions.
82:F93E   8   8   JML $8280B4       ; Transfer to presentation even when the script just loaded its terminal flags.
```

### 82:8398

Retire the small effect by clearing three words.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and state together, making the header eligible for allocation.
82:839C  16   8   STZ $02           ; Clear offsets 2 and 3.
82:839E  16   8   STZ $0E           ; Clear display and script flags. Neither position fraction is reset here.
82:83A0  16   8   SEP #$20          ; Return in byte accumulator mode.
82:83A2   8   8   RTL
```

### 82:81B2

Accumulate the unsigned acceleration components into signed velocities.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP               ; Save the status for restoration after the shared integrator.
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF        ; Keep unsigned byte +$1E only.
82:81BB  16   8   ADC $1C           ; Add the vertical acceleration to the signed 8.8 velocity.
82:81BD  16   8   STA $1C           ; Variant 7 adds 8 units of 1/256 pixel per update to the upward velocity.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF        ; Keep unsigned byte +$1F as the horizontal term.
82:81C5  16   8   SBC $1A           ; Compute the horizontal term minus old horizontal velocity.
82:81C7  16   8   EOR #$FFFF        ; Complement and increment to obtain old velocity minus the horizontal term.
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Horizontal velocity stays zero for this initialization.
82:81CD  16   8   BRA $82:820B      ; Continue with the shared position integration.
```

### 82:820B

Apply signed 8.8 motion to 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Clear carry before the low-word X addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal velocity to fraction and integer low byte.
82:8211  16   8   STA $04           ; Store the low 16 position bits.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use $00 for nonnegative speed or $FF for negative sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry into the high X byte.
82:821E   8   8   STA $06           ; Commit X high.
82:8220   8   8   REP #$20
82:8222  16   8   SEC               ; Begin the Y subtraction with no borrow.
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity from the low Y word.
82:8227  16   8   STA $07           ; Commit fraction and low integer Y.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Initialize the high-byte sign extension to zero without disturbing carry.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Only negative vertical velocity requires $FF extension.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Subtract the extension and propagate the previous borrow.
82:823A   8   8   STA $09           ; Commit high Y.
82:823C   8   8   PLP               ; Restore entry flags and register widths.
```

### 82:823D

Return from motion integration.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The effect caller saved byte A and byte indexes.
```

### 84:8EEA

Advance one animation timer or follow the current script link.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP               ; Protect caller mode and data bank.
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current byte duration.
84:8EF0   8   8   BNE $84:8F4F      ; If time remains, restore registers without changing the cursor or flags.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use bank $AF for advancing these script records.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance a 16-bit cursor by the three-byte record size.
84:8EFD  16   8   LDY $0F           ; Test previous record flags in an 8-bit Y.
84:8EFF  16   8   BPL $84:8F38      ; Nonnegative flags select the next triplet directly.
84:8F01  16   8   STA $14           ; A terminal player record points to a following relative displacement.
84:8F03  16   8   ADC ($14)         ; Add the displacement to the cursor after the old record.
84:8F05  16   8   BRA $84:8F38      ; Use the same record loader as initial selection.
```

### 84:8F07

Resolve a selected assembly and animation script.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP               ; Preserve the incoming status and data bank.
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the selector for the word lookup below.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Zero-extend the assembly byte.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Compute three times the assembly ID for the long-pointer directory.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the low word of the directory pointer from bank $AF.
84:8F20  16  16   STA $14           ; Save it as the temporary table base.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Fetch the matching third byte.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install the selected data bank.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF        ; Use only the low selector byte.
84:8F32  16  16   ASL A             ; Multiply by two for the relative word table.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read the unsigned displacement at base plus twice the selector.
84:8F36  16  16   ADC $14           ; Add the assembly base. The selector shift cleared carry.
```

### 84:8F38

Install one animation triplet or return without changing it.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the current script address. Initialization arrives with wide indexes, advancement with byte indexes.
84:8F3A  16  16   SEP #$30          ; Normalize both widths before reading the three byte fields.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Set the duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Copy flags to +$0F, the source of both the player's event and the effect's terminal test.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Set the image selector.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set the image refresh bit.
84:8F4F   8   8   PLB               ; Restore the caller's data bank, including the timer-only fast path.
84:8F50   8   8   PLP               ; Restore the original status.
```

### 84:8F51

Return from the script service.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Both reviewed callers enter and leave in byte mode.
```

## Sources

- `docs/parity/x1-intro/player-stand.md`
- `XSharp/Engine/Entities/PlayerX1StandPresentation.cs`
- `docs/parity/x1-intro/intro-pulse.md`
- `docs/parity/x1-capsule-acquisition.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`

## Open questions

- Static analysis of the local X1 revision only. No emulator or engine runs. Script offsets count uninterrupted timer advances, not display frames. The player can restart or suspend a script and can change actions between checks.
- The gate is a level test. A stalled player marker could be sampled again if the caller continues running. A full pool drops that attempt. No retry queue or duplicate-suppression latch was found in this helper.
- The predicted 24 motion steps apply to the ordinary advancing path with an intact effect slot. Paused scheduling, offscreen behavior, actual visibility and the graphical interpretation of the effect were not tested.
- The XSharp comparison is limited to PlayerX1StandPresentation.cs. The missing event bit in its duration/image pairs does not exclude another producer elsewhere. The standing capture documentation refers to a different revision and was used only to locate the script format.
