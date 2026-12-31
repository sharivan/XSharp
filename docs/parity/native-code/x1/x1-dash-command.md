# X1 — Horizontal dash input, movement and recovery

The local X1 ROM (header revision 00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1) runs the command parser before the fresh Dash button check. A matching horizontal edge is tested before the 12-update window decreases. A successful ground command enters state $14 immediately and leaves the parser armed. The button check cannot replace this origin because state $14 fails admission. Keep the command window at +$51 distinct from dash duration at +$52 and wall buffering at +$56. On uninterrupted flat ground the movement call precedes a signed countdown from $20, yielding 33 additions of $0375 in the rightward case. The final addition already reports recovery state $20. The historical BSNESv115+ CSV has a matching ROM SHA-1 and verified file SHA-256. Its right-2 steps 12 through 44 add 885 each, then step 45 selects state $04 with no displacement. In right-12, step 22 succeeds with +$51 still at one. In right-13, step 23 re-arms the window from idle. No emulator was run for this review.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Even byte offset in the player state table. Ground dash uses $14 and recovery uses $20. | `81:829C`, `81:976D`, `81:96BD`, `81:970D`, `81:95DD` |
| Player direct page $0BA8 | +$03 | 1 | Dash substate is $00 at entry, then $02. Recovery uses zero versus nonzero and increments once. | `81:96BF`, `81:8904`, `81:890F`, `81:970F`, `81:89A4` |
| Player direct page $0BA8 | +$04 | 3 | Little-endian 24-bit X position with eight fractional bits. Its upper byte is adjusted for signed velocity and carry. | `82:8241`, `82:8245`, `82:8251`, `82:8259` |
| Player direct page $0BA8 | +$1A | 2 | Signed 8.8 X velocity. At $0375 moving right, each full dash step adds 885 units of 1/256 pixel. | `81:9942`, `82:8243`, `82:8249` |
| Player direct page $0BA8 | +$20 | 2 | Record offset initialized to $BB38 for dash and restored to $A552 in recovery. | `81:8936`, `81:89B0` |
| Player direct page $0BA8 | +$2C | 1 | Additional contact flags. Bit $80 immediately permits wall buffering in the eligible states. | `81:813E`, `81:9748`, `81:97AD` |
| Player direct page $0BA8 | +$36 | 1 | Low held-input byte. Bit $80 sustains button-origin dash when opposite input is absent. | `81:9D37` |
| Player direct page $0BA8 | +$37 | 1 | Held horizontal bits Right $01 and Left $02. Used for facing, sustain and early movement out of recovery. | `81:9576`, `81:9D26`, `81:9D31`, `81:89E2` |
| Player direct page $0BA8 | +$3A | 1 | Low fresh-input byte. Bit $80 requests a button dash. | `81:9795` |
| Player direct page $0BA8 | +$3B | 1 | High fresh-input byte. Horizontal mask $03 drives the command. Bit $80 tests jump during dash and recovery. | `81:9727`, `81:973A`, `81:8955`, `81:89D9` |
| Player direct page $0BA8 | +$4E | 1 | Recovery countdown. Starts at eight and is decremented in the initialization update. | `81:89B6`, `81:89D0` |
| Player direct page $0BA8 | +$51 | 1 | Remaining matching opportunities. A new edge can succeed at one before the counter reaches zero. | `81:9735`, `81:9766` |
| Player direct page $0BA8 | +$52 | 1 | Dash duration counter. Starting at $20, each successful movement decrements it. A negative result selects recovery. | `81:8941`, `81:898B` |
| Player direct page $0BA8 | +$53 | 1 | First-edge horizontal mask. Any bit shared with the fresh input qualifies as a match. | `81:972D`, `81:9738`, `81:973A` |
| Player direct page $0BA8 | +$54 | 1 | Even parser byte offset. Zero waits for an initial edge and two waits for a match. Expiry clears this selector. | `81:971E`, `81:9731`, `81:976A` |
| Player direct page $0BA8 | +$55 | 1 | Dash marker initialized to $10 and cleared on the recovery-to-movement path. | `81:892A`, `81:95D9` |
| Player direct page $0BA8 | +$56 | 1 | Separate wall-request timer. Decremented if nonzero before either input check can reload it to ten. | `81:8287`, `81:828B`, `81:9754`, `81:97B9` |
| Player direct page $0BA8 | +$5C | 2 | Movement magnitude set to $0375 in dash and $0178 during recovery. This differs from stored velocity at +$1A. | `81:8931`, `81:89AB` |
| Player direct page $0BA8 | +$5E | 1 | Snapshot of +$2B OR +$2C. Mask $04 keeps the grounded path. Forward contact ($01 Right, $02 Left) prevents the add. | `81:8140`, `81:8967`, `81:897B` |
| Player direct page $0BA8 | +$69 | 1 | Facing bit $40 denotes Right. The word BIT at +$68 observes the same bit as the byte BIT at +$69. | `81:957C`, `81:9585`, `81:993A`, `81:8975`, `81:9D20`, `81:9D2B` |
| Player direct page $0BA8 | +$7E | 1 | Dash origin in bit $40. Clear selects directional continuation, set selects button continuation. | `81:9761`, `81:97C3`, `81:9D1A` |
| Absolute WRAM | $1F99 | 1 | X1 equipment byte. Both input paths require bit $08. | `81:9712`, `81:9789` |
| Absolute WRAM | $1F23 | 1 | Nonzero control lock blocks parsing and button admission when those checks execute. | `81:9719`, `81:9790` |
| State records at $86B9B1 (mirror $06B9B1) | +$3C | 6 | State $14 selects this row. Observed fields are X word $0375, second word $0000 and a zero byte. The sixth byte is outside the reviewed reads. | `81:9937`, `81:9944`, `81:994B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:8294` | `12 97` | `81` | `81:9712` | `81:8293` | JSR operand for the command parser, immediately before button processing. |
| `81:8297` | `89 97` | `81` | `81:9789` | `81:8296` | JSR operand for the separate button path. |
| `81:9723` | `27 97` | `81` | `81:9727` | `81:9720` | Parser offset $00. First little-endian entry, with program bank $81. |
| `81:9725` | `38 97` | `81` | `81:9738` | `81:9720` | Parser offset $02. Waiting-state entry, two bytes after the idle word. |
| `81:974D` | `24 9A 84` | encoded | `84:9A24` | `81:974C` | Long-call operand for the command wall probe. |
| `81:9758` | `6D 97` | `81` | `81:976D` | `81:9757` | Ordinary state and obstruction check for command admission. |
| `81:975D` | `76 95` | `81` | `81:9576` | `81:975C` | Refresh command facing from held directions. |
| `81:9781` | `AF 99 84` | encoded | `84:99AF` | `81:9780` | Long-call operand for the obstruction probe. |
| `81:97BD` | `6D 97` | `81` | `81:976D` | `81:97BC` | Button requests share the ordinary state filter. |
| `81:82B5` | `04 89` | `81` | `81:8904` | `81:829E` | Player table $8182A1 plus $14 selects horizontal dash. Entries are two bytes wide. |
| `81:8909` | `0D 89` | `81` | `81:890D` | `81:8906` | Dash substate $00 enters initialization. |
| `81:890B` | `43 89` | `81` | `81:8943` | `81:8906` | Dash substate $02 enters the active update directly. |
| `81:8914` | `2A 99` | `81` | `81:992A` | `81:8913` | Initialize velocity from the record chosen by state. |
| `81:8980` | `1A 9D` | `81` | `81:9D1A` | `81:897F` | JSR operand for origin-specific continuation. |
| `81:8988` | `3E 82 82` | encoded | `82:823E` | `81:8987` | Long call integrates signed horizontal velocity before decrementing duration. |
| `81:8990` | `09 97` | `81` | `81:9709` | `81:898F` | Expired duration reaches the same state setter as release and contact. |
| `81:82C1` | `A0 89` | `81` | `81:89A0` | `81:829E` | Player table $8182A1 plus $20 selects recovery. |
| `81:89E9` | `D7 95` | `81` | `81:95D7` | `81:89E8` | Held direction during recovery selects the state $04 setter. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:B9B7` | `0339B7` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 6. Pre-walk action $02, file $0339B7. The paired word reads and byte read under DBR $86 give Vx 256, Vy 0 and gravity 0. With player +$69 bit 6 clear the first word is negated. Only the first five bytes of this six-byte record are read. |
| `86:B9BD` | `0339BD` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 12. Walk action $04, file $0339BD. The paired word reads and byte read under DBR $86 give Vx 376, Vy 0 and gravity 0. With player +$69 bit 6 clear the first word is negated. Only the first five bytes of this six-byte record are read. |
| `86:B9ED` | `0339ED` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 60. Dash action $14, file $0339ED. The paired word reads and byte read under DBR $86 give Vx 885, Vy 0 and gravity 0. With player +$69 bit 6 clear the first word is negated. Only the first five bytes of this six-byte record are read. |
| `86:BA3B` | `033A3B` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 138. Armor sequence action $2E, file $033A3B. The paired word reads and byte read under DBR $86 give Vx -138, Vy 512 and gravity 64. With player +$69 bit 6 clear the first word is negated. Only the first five bytes of this six-byte record are read. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8130

Player update context and contact snapshot.

```asm
; Source    M   X   Instruction       Interpretation
81:8130   8   8   SEP #$30          ; Force byte accumulator and indexes before dispatch. Incoming widths do not affect SEP.
81:8132   8   8   PEA $0BA8         ; Push the player base for PLD.
81:8135   8   8   PLD               ; Direct-page operands below use $0BA8.
81:8136   8   8   JSL $849ACD       ; Run the player helper before combining contact flags.
81:813A   8   8   STA $65           ; Save the returned byte at +$65.
81:813C   8   8   LDA $2B
81:813E   8   8   ORA $2C
81:8140   8   8   STA $5E           ; Store the bitwise union of +$2B and +$2C in +$5E for movement tests.
```

### 81:8287

Process both dash requests before selecting the current state.

```asm
; Source    M   X   Instruction       Interpretation
81:8287   8   8   LDA $56
81:8289   8   8   BEQ $81:828D      ; Skip a zero wall buffer so it cannot wrap.
81:828B   8   8   DEC $56           ; Age the old wall buffer before any new request can write ten.
81:828D   8   8   JSR $A058         ; Run the preceding player helper.
81:8290   8   8   JSR $97C8         ; Process charging before dash admission.
81:8293   8   8   JSR $9712         ; Check directional command first.
81:8296   8   8   JSR $9789         ; Check fresh Dash against the state left by the command.
81:8299   8   8   JSR $9A66         ; Run the health-dependent +$73 helper before dispatch.
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Use +$02 directly as an even byte offset in the bank $81 word table.
```

### 81:9712

X1 command prerequisites and two-way parser dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:9712   8   8   LDA $1F99
81:9715   8   8   BIT #$08          ; Require boots bit $08.
81:9717   8   8   BEQ $81:96CA      ; Missing boots return via the shared RTS at $8196CA, bypassing the timer.
81:9719   8   8   LDA $1F23
81:971C   8   8   BNE $81:96CA      ; A nonzero control lock also suspends parsing.
81:971E   8   8   LDX $54
81:9720   8   8   JMP ($9723,X)     ; Use +$54 unchanged. Offsets $00 and $02 select two adjacent words.
```

### 81:9727

Arm on a fresh horizontal direction.

```asm
; Source    M   X   Instruction       Interpretation
81:9727   8   8   LDA $3B
81:9729   8   8   AND #$03          ; Keep the fresh Right ($01) and Left ($02) bits only.
81:972B   8   8   BEQ $81:9737      ; No horizontal edge leaves the parser idle.
81:972D   8   8   STA $53           ; Save the whole masked value.
81:972F   8   8   LDA #$02
81:9731   8   8   STA $54           ; Select the waiting handler.
81:9733   8   8   LDA #$0C
81:9735   8   8   STA $51           ; Set the remaining window to twelve. The arming call does not decrement it.
81:9737   8   8   RTS
```

### 81:9738

Test a second edge and give wall buffering priority in states $02 and $08.

```asm
; Source    M   X   Instruction       Interpretation
81:9738   8   8   LDA $53
81:973A   8   8   BIT $3B           ; BIT tests overlap with +$53, so an input containing both bits can match either one.
81:973C   8   8   BEQ $81:9766      ; Missing and purely opposite edges both age the same window.
81:973E   8   8   LDA $02
81:9740   8   8   CMP #$02
81:9742   8   8   BEQ $81:9748      ; State $02 checks the wall path first.
81:9744   8   8   CMP #$08
81:9746   8   8   BNE $81:9757      ; Aside from $02 and $08, go straight to ordinary admission.
81:9748   8   8   LDA $2C
81:974A   8   8   BMI $81:9752      ; A set sign bit in +$2C bypasses probing and grants the buffer.
81:974C   8   8   JSL $849A24       ; Query the two sides for wall eligibility.
81:9750   8   8   BCC $81:9757      ; Carry clear branches to regular admission at $819757.
81:9752   8   8   LDA #$0A
81:9754   8   8   STA $56           ; Write ten to the separate wall buffer and return without decrementing +$51.
81:9756   8   8   RTS
```

### 81:9757

Accept a command without fabricating a Dash button edge.

```asm
; Source    M   X   Instruction       Interpretation
81:9757   8   8   JSR $976D         ; Evaluate state and obstruction before refreshing facing.
81:975A   8   8   BNE $81:9766      ; A rejected request ages the original window.
81:975C   8   8   JSR $9576         ; Update +$69 using the held direction.
81:975F   8   8   LDA #$40
81:9761   8   8   TRB $7E           ; Clear just the origin bit $40 at +$7E.
81:9763   8   8   JMP $96B9         ; Enter dash without consuming a tick of +$51 or clearing +$54.
```

### 81:9766

Expire the waiting state only on a decrement to zero.

```asm
; Source    M   X   Instruction       Interpretation
81:9766   8   8   DEC $51           ; Age once after the match opportunity.
81:9768   8   8   BNE $81:976C      ; Retain the original mask while time remains.
81:976A   8   8   STZ $54           ; Clear only the parser selector. The old direction byte can remain nonzero.
81:976C   8   8   RTS
```

### 81:976D

Allow four state values to reach the shared obstruction check.

```asm
; Source    M   X   Instruction       Interpretation
81:976D   8   8   LDA $02
81:976F   8   8   BEQ $81:9780      ; State $00 takes the probe.
81:9771   8   8   CMP #$02
81:9773   8   8   BEQ $81:9780      ; State $02 also qualifies.
81:9775   8   8   CMP #$04
81:9777   8   8   BEQ $81:9780      ; State $04 also qualifies.
81:9779   8   8   CMP #$0A
81:977B   8   8   BEQ $81:9780      ; State $0A is the last accepted state.
81:977D   8   8   LDA #$01          ; Return nonzero on any other state, including an already admitted $14 dash.
81:977F   8   8   RTS
```

### 81:9780

Normalize probe carry to a zero-on-success result.

```asm
; Source    M   X   Instruction       Interpretation
81:9780   8   8   JSL $8499AF       ; Sample the side selected by +$11 bit $40 and check contact bits.
81:9784   8   8   BCS $81:977D      ; Carry set rejects via the same nonzero return.
81:9786   8   8   LDA #$00          ; Zero allows either caller to set its own origin.
81:9788   8   8   RTS
```

### 81:9789

Check the fresh Dash button and its additional wall-buffer states.

```asm
; Source    M   X   Instruction       Interpretation
81:9789   8   8   LDA $1F99
81:978C   8   8   BIT #$08
81:978E   8   8   BEQ $81:9788      ; Missing boots returns through $819788.
81:9790   8   8   LDA $1F23
81:9793   8   8   BNE $81:9788      ; The control lock suppresses button admission as well.
81:9795   8   8   LDA $3A
81:9797   8   8   BIT #$80          ; Test bit $80 in the low fresh-input byte.
81:9799   8   8   BEQ $81:9788      ; Held Dash alone cannot trigger entry.
81:979B   8   8   LDA $02
81:979D   8   8   CMP #$02
81:979F   8   8   BEQ $81:97AD      ; State $02 checks for a wall.
81:97A1   8   8   CMP #$08
81:97A3   8   8   BEQ $81:97AD      ; State $08 uses the same wall test.
81:97A5   8   8   CMP #$10
81:97A7   8   8   BEQ $81:97AD      ; Button requests also allow $10 into this test.
81:97A9   8   8   CMP #$12
81:97AB   8   8   BNE $81:97BC      ; State $12 is the fourth wall candidate. Others go to ordinary admission.
81:97AD   8   8   LDA $2C
81:97AF   8   8   BMI $81:97B7      ; A negative +$2C grants the buffer directly.
81:97B1   8   8   JSL $849A24       ; Probe the sides if contact did not already grant it.
81:97B5   8   8   BCC $81:97BC      ; Carry clear tries ordinary admission instead.
81:97B7   8   8   LDA #$0A
81:97B9   8   8   STA $56           ; Load the same ten-update wall buffer.
81:97BB   8   8   RTS
```

### 81:97BC

Mark accepted button origin.

```asm
; Source    M   X   Instruction       Interpretation
81:97BC   8   8   JSR $976D         ; Reuse the command path's four-state admission filter.
81:97BF   8   8   BNE $81:9788      ; Nonzero leaves the origin latch unchanged.
81:97C1   8   8   LDA #$40
81:97C3   8   8   TSB $7E           ; Set +$7E bit $40 without altering other bits.
81:97C5   8   8   JMP $96B9         ; Select the common dash entry.
```

### 81:9576

Apply held Left before testing Right.

```asm
; Source    M   X   Instruction       Interpretation
81:9576   8   8   LDA $37
81:9578   8   8   BIT #$02
81:957A   8   8   BEQ $81:957F      ; Only if Left is absent, try Right.
81:957C   8   8   STZ $69           ; Left clears +$69, including when both horizontal directions are held.
81:957E   8   8   RTS
```

### 81:957F

Select Right or preserve the previous facing.

```asm
; Source    M   X   Instruction       Interpretation
81:957F   8   8   BIT #$01
81:9581   8   8   BEQ $81:9587      ; Neither direction leaves +$69 alone.
81:9583   8   8   LDA #$40
81:9585   8   8   STA $69           ; Set the facing byte to $40 for Right.
81:9587   8   8   RTS
```

### 81:96B9

Initialize the state for immediate dash dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:96B9   8   8   SEP #$30          ; Restore byte widths.
81:96BB   8   8   LDA #$14
81:96BD   8   8   STA $02           ; Write state $14.
81:96BF   8   8   STZ $03           ; Clear the substate to select initialization.
81:96C1   8   8   RTS
```

### 81:8904

Select initialization or continued motion.

```asm
; Source    M   X   Instruction       Interpretation
81:8904   8   8   LDX $03           ; Read +$03 as a byte index.
81:8906   8   8   JMP ($8909,X)     ; The word at $818909 starts a dash. The word at $81890B resumes it.
```

### 81:890D

Initialize horizontal movement and fall through to the active update.

```asm
; Source    M   X   Instruction       Interpretation
81:890D   8   8   LDA #$02
81:890F   8   8   STA $03           ; Select substate $02 for later visits.
81:8911   8   8   STZ $75           ; Reset the counter checked by $819C0B.
81:8913   8   8   JSR $992A         ; Load signed velocity from the state record before the first movement.
81:8916   8   8   LDA #$08
81:8918   8   8   JSL $8088CD       ; Issue the entry event with argument $08.
81:891C   8   8   JSR $9588         ; Prepare player presentation fields.
81:891F   8   8   LDA #$13
81:8921   8   8   CLC
81:8922   8   8   ADC $6F
81:8924   8   8   JSL $848F07       ; Select the entry sequence using $13 plus +$6F.
81:8928   8   8   LDA #$10
81:892A   8   8   STA $55           ; Set +$55 to $10, distinct from the timer.
81:892C   8   8   REP #$20          ; Switch to 16-bit writes while indexes stay short.
81:892E  16   8   LDA #$0375
81:8931  16   8   STA $5C           ; Set the movement magnitude at +$5C to $0375.
81:8933  16   8   LDA #$BB38
81:8936  16   8   STA $20           ; Install the $BB38 record offset at +$20.
81:8938  16   8   LDA #$A597
81:893B  16   8   STA $31           ; Store $A597 at +$31.
81:893D  16   8   SEP #$20          ; Restore byte accumulator.
81:893F   8   8   LDA #$20
81:8941   8   8   STA $52           ; Seed +$52 with $20, then execute the same active update immediately.
```

### 81:8943

Run active action checks before the ground and input tests.

```asm
; Source    M   X   Instruction       Interpretation
81:8943   8   8   JSR $9C0B         ; Run the helper gated by +$75 and the update counter.
81:8946   8   8   LDA $59
81:8948   8   8   BNE $81:8950      ; Nonzero +$59 takes the action helper without testing a fresh edge.
81:894A   8   8   LDA $3B
81:894C   8   8   BIT #$40
81:894E   8   8   BEQ $81:8955      ; Otherwise skip it unless +$3B bit $40 is fresh.
81:8950   8   8   LDA #$13
81:8952   8   8   JSR $93A8         ; Pass argument $13 to the action helper.
81:8955   8   8   LDA $3B
81:8957   8   8   BIT #$80
81:8959   8   8   BEQ $81:8967      ; No fresh jump bit $80 proceeds to ground contact.
81:895B   8   8   JSL $849958       ; Probe before allowing a jump.
81:895F   8   8   BCS $81:8967      ; Carry set suppresses the jump.
81:8961   8   8   JSR $9E04         ; Run the common dash-exit helper.
81:8964   8   8   JMP $95E2         ; Transfer to jump handling before testing dash continuation.
```

### 81:8967

Leave the ground before evaluating forward contact.

```asm
; Source    M   X   Instruction       Interpretation
81:8967   8   8   LDA $5E
81:8969   8   8   BIT #$04
81:896B   8   8   BNE $81:8973      ; Contact bit $04 keeps the grounded path.
81:896D   8   8   JSR $9E04         ; Otherwise run the exit helper.
81:8970   8   8   JMP $9658         ; Transfer to the state $08 setter.
```

### 81:8973

Check forward blockage and the origin-specific hold requirement.

```asm
; Source    M   X   Instruction       Interpretation
81:8973   8   8   LDA #$01
81:8975   8   8   BIT $69
81:8977   8   8   BVS $81:897B      ; Facing Right keeps contact mask $01. Left selects $02.
81:8979   8   8   LDA #$02
81:897B   8   8   BIT $5E
81:897D   8   8   BNE $81:8984      ; Forward contact enters recovery before position integration.
81:897F   8   8   JSR $9D1A         ; Test continuing input without changing origin.
81:8982   8   8   BNE $81:8987      ; A nonzero bit test result permits movement.
81:8984   8   8   JMP $9709         ; Blocked or released input selects recovery immediately.
```

### 81:8987

Apply movement before the duration test.

```asm
; Source    M   X   Instruction       Interpretation
81:8987   8   8   JSL $82823E       ; Add signed +$1A to horizontal position.
81:898B   8   8   DEC $52           ; Decrement only after movement.
81:898D   8   8   BPL $81:8992      ; Zero still continues. First negative value $FF ends the dash.
81:898F   8   8   JMP $9709         ; Move number 33 already selects state $20 on this update.
```

### 81:8992

Finish a continuing dash update.

```asm
; Source    M   X   Instruction       Interpretation
81:8992   8   8   BIT $0F
81:8994   8   8   BVC $81:899B      ; Skip the optional helper when +$0F bit $40 is clear.
81:8996   8   8   LDA #$01
81:8998   8   8   JSR $9C66         ; Pass $01 for this event.
81:899B   8   8   LDA #$35
81:899D   8   8   JMP $9536         ; Continue via the player animation helper with argument $35.
```

### 81:9D1A

Continue a command only while facing-direction input remains held.

```asm
; Source    M   X   Instruction       Interpretation
81:9D1A   8   8   BIT $7E
81:9D1C   8   8   BVS $81:9D29      ; A set origin bit selects button handling.
81:9D1E   8   8   LDA #$01
81:9D20   8   8   BIT $69
81:9D22   8   8   BVS $81:9D26      ; Facing Right retains mask $01. Left uses $02.
81:9D24   8   8   LDA #$02
81:9D26   8   8   BIT $37           ; Return the zero flag from the forward input test. Dash button state is irrelevant here.
81:9D28   8   8   RTS
```

### 81:9D29

Continue a button dash only without opposing input.

```asm
; Source    M   X   Instruction       Interpretation
81:9D29   8   8   LDA #$02
81:9D2B   8   8   BIT $69
81:9D2D   8   8   BVS $81:9D31      ; Facing Right checks Left ($02). Facing Left checks Right ($01).
81:9D2F   8   8   LDA #$01
81:9D31   8   8   BIT $37
81:9D33   8   8   BNE $81:9D3A      ; Any opposite input forces the zero result.
81:9D35   8   8   LDA #$80
81:9D37   8   8   BIT $36           ; Otherwise return the zero flag from held Dash at +$36 bit $80.
81:9D39   8   8   RTS
```

### 81:9D3A

Force recovery on opposing button-dash input.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3A   8   8   LDA #$00          ; Set the zero flag for the caller.
81:9D3C   8   8   RTS
```

### 81:9709

Select recovery after release, contact or timeout.

```asm
; Source    M   X   Instruction       Interpretation
81:9709   8   8   SEP #$30
81:970B   8   8   LDA #$20
81:970D   8   8   STA $02           ; Set state $20 without changing position or velocity here.
81:970F   8   8   STZ $03           ; Clear the substate so recovery initializes on its next dispatch.
81:9711   8   8   RTS
```

### 81:992A

Load the dash velocity from the shared state-indexed records.

```asm
; Source    M   X   Instruction       Interpretation
81:992A   8   8   LDA $02
81:992C   8   8   STA $0000         ; Keep the even state byte in scratch.
81:992F   8   8   ASL A
81:9930   8   8   CLC
81:9931   8   8   ADC $0000         ; Compute three times the state value. State $14 gives byte offset $3C.
81:9934   8   8   TAX
81:9935   8   8   REP #$20          ; Read words with an 8-bit index.
81:9937  16   8   LDA $B9B1,X       ; With reset DBR $86, the dash row at $86B9ED holds $0375. Its LoROM mirror $06B9ED has the same word. Each even state increment of two advances six bytes.
81:993A  16   8   BIT $68           ; In a word BIT, overflow comes from bit 14, i.e. bit $40 of +$69.
81:993C  16   8   BVS $81:9942      ; Retain the positive magnitude when facing Right. Otherwise complement and increment.
81:993E  16   8   EOR #$FFFF
81:9941  16   8   INC A
81:9942  16   8   STA $1A           ; Write signed horizontal velocity, $0375 or $FC8B for dash.
81:9944  16   8   LDA $B9B3,X
81:9947  16   8   STA $1C           ; The next word is zero for this row.
81:9949  16   8   SEP #$20          ; Switch to byte reads for the next field.
81:994B   8   8   LDA $B9B5,X
81:994E   8   8   STA $1E           ; Store the fifth byte (zero for state $14). The subsequent unrelated checks are outside this block.
```

### 82:823E

Integrate the low position word and handle nonnegative velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP               ; Preserve the caller status.
82:823F   8   8   REP #$21          ; Clear carry and widen A.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add signed velocity to the fractional and low integer bytes.
82:8245  16   8   STA $04           ; Store the low word without losing carry.
82:8247  16   8   SEP #$20          ; Restore byte accumulator.
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; Velocity high bit selects the negative extension.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Carry alone advances the high byte on nonnegative motion.
82:8251   8   8   STA $06           ; Complete the 24-bit X coordinate.
82:8253   8   8   PLP               ; Restore caller flags before the following RTL.
```

### 82:8254

Return after nonnegative integration.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; The calling dash routine uses byte accumulator and indexes.
```

### 82:8255

Propagate a negative displacement into the top byte.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add $FF and the low-word carry to sign-extend the velocity.
82:8259   8   8   STA $06           ; Write the high byte of horizontal position.
82:825B   8   8   PLP               ; Restore the saved flags.
```

### 82:825C

Return after negative integration.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Resume the dash countdown in the calling path.
```

### 81:89A0

Initialize recovery and count down before checking directional input.

```asm
; Source    M   X   Instruction       Interpretation
81:89A0   8   8   LDX $03
81:89A2   8   8   BNE $81:89C1      ; Once initialized, skip the setup.
81:89A4   8   8   INC $03           ; Advance substate from zero to one. This handler distinguishes zero from nonzero.
81:89A6   8   8   REP #$20          ; Prepare word stores with byte indexes.
81:89A8  16   8   LDA #$0178
81:89AB  16   8   STA $5C           ; Restore $0178 at +$5C, leaving +$1A alone in this block.
81:89AD  16   8   LDA #$A552
81:89B0  16   8   STA $20           ; Restore $A552 at +$20.
81:89B2  16   8   SEP #$20          ; Restore byte accumulator.
81:89B4   8   8   LDA #$08
81:89B6   8   8   STA $4E           ; Load eight before the first recovery decrement.
81:89B8   8   8   LDA #$16
81:89BA   8   8   CLC
81:89BB   8   8   ADC $6F
81:89BD   8   8   JSL $848F07       ; Select the recovery sequence using $16 plus +$6F.
81:89C1   8   8   LDA $59
81:89C3   8   8   BNE $81:89CB      ; Existing action state can reach the helper.
81:89C5   8   8   LDA $3B
81:89C7   8   8   BIT #$40
81:89C9   8   8   BEQ $81:89D0      ; Otherwise skip it unless bit $40 is fresh.
81:89CB   8   8   LDA #$16
81:89CD   8   8   JSR $942B         ; Pass $16 to the recovery action helper.
81:89D0   8   8   DEC $4E           ; Count this update immediately.
81:89D2   8   8   BNE $81:89D9      ; Only a nonzero remainder allows jump and horizontal checks.
81:89D4   8   8   STZ $4F           ; Clear +$4F on expiry.
81:89D6   8   8   JMP $95CC         ; Go to the idle setter.
```

### 81:89D9

Test jump during recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:89D9   8   8   LDA $3B
81:89DB   8   8   BIT #$80
81:89DD   8   8   BEQ $81:89E2      ; No fresh jump proceeds to the held-direction test.
81:89DF   8   8   JMP $95E2         ; A fresh jump takes precedence over direction.
```

### 81:89E2

Resume movement on horizontal input.

```asm
; Source    M   X   Instruction       Interpretation
81:89E2   8   8   LDA $37
81:89E4   8   8   BIT #$03
81:89E6   8   8   BEQ $81:89EB      ; Neither held horizontal bit leaves recovery running.
81:89E8   8   8   JMP $95D7         ; Any held horizontal bit transfers to the state $04 setter.
```

### 81:89EB

Maintain recovery when stationary.

```asm
; Source    M   X   Instruction       Interpretation
81:89EB   8   8   LDA #$29
81:89ED   8   8   JMP $9560         ; Pass $29 to the animation helper.
```

### 81:95D7

Exit recovery with movement requested.

```asm
; Source    M   X   Instruction       Interpretation
81:95D7   8   8   SEP #$30          ; Select byte widths.
81:95D9   8   8   STZ $55           ; Clear the dash marker.
81:95DB   8   8   LDA #$04
81:95DD   8   8   STA $02           ; Set +$02 to $04 without writing +$1A here.
81:95DF   8   8   STZ $03           ; Clear the substate for the next dispatch.
81:95E1   8   8   RTS
```

## Sources

- `docs/parity/command-dash/README.md`
- `docs/parity/command-dash/manifest.json`
- `docs/parity/command-dash/x1-command-dash.csv`
- `docs/parity/player-armor-source.json`
- `tools/parity/extract_armor_source.py`
- `tools/parity/test_x1_motion_rows.py`

## Open questions

- Static analysis plus a check of archived input rows only. Simultaneous opposing inputs, wall cases, obstacles and interrupting actions need separate traces. The 33-addition result assumes every continuation and contact test passes.
- Reset selects DBR $86 at $80:801B through $80:801E. The movement row was checked at both $86B9ED and $06B9ED. The archived input rows do not log DBR at the load. Collision sampling internals, the wall buffer consumer, animation timing and later position correction are outside this review.
- The four direct probes change bit 6 of +$69 independently of +$11. They start at $81:992A in M8/X8 and stop after the store at $81:994E. This verifies the velocity load, not entry into every action or motion after a terrain correction. See the separate jump row in x1-shared-8183c4 and the action $2E dispatcher in x1-service-819588.
