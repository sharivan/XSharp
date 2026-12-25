# X3 — Walk Blaster attack and projectile submission

Static analysis of X3 USA SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. Actor $28 launches independent projectile $12. The final 32 moves use the counter only for expiry. DEC +$34 leaves A intact, so the masks at $3A:FA26..FA3C use the animation helper's output. With the normal two-tick loop, even moves leave A = $80 and odd moves retain the integer Y high byte from movement. At Y = 87 this requests submission on all moves 65 through 95, assuming no interruption. An out-of-window result and a full submission queue also have distinct consequences. These are CPU requests, not observed video frames.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body or projectile direct page | +$01 | 1 | Even routine offset. Two is active. Four selects body retirement or the projectile tail. | `07:E65D`, `07:E68F`, `07:E6FC`, `3A:F980`, `3A:F9A4`, `3A:FA13` |
| Body direct page | +$02 | 1 | Phase offsets 0 walk, 2 attack and 4 fall. Retirement interprets nonzero as silent. | `07:E6DC`, `07:E788`, `07:E797`, `07:E79A` |
| Body direct page | +$08 | 2 | Integer Y. Initialization subtracts ten modulo 256 from the low byte alone. Muzzle Y later uses both bytes. | `07:E693`, `07:E698`, `07:E97C` |
| Body direct page | +$20 | 2 | Descriptor offset in the normal data bank. Standing $C2AF, low $C2B9. | `07:E69F`, `07:E782`, `07:E83A`, `07:E86B` |
| Body direct page | +$35 | 1 | Step latch suppressing repeated displacement from a held flag. | `07:E73E`, `07:E88C`, `07:E897`, `07:E8C7` |
| Body direct page | +$36 | 1 | Patrol counter initialized to three. Aimed entries spend one and reactive crouching bypasses the debit. | `07:E685`, `07:E720`, `07:E75D`, `07:E760` |
| Body direct page | +$37 | 1 | Attack step. One selects high fire, four selects low fire. Repeated low fire sets three before increment. | `07:E775`, `07:E7EC`, `07:E82B`, `07:E875`, `07:E959` |
| Body direct page | +$38 | 1 | Flagged-update counter, initialized to six. Negative after decrement starts aim. | `07:E689`, `07:E714`, `07:E81B` |
| Body direct page | +$3A | 1 | Patrol script one forward or $0E reverse. Reverse inverts the horizontal step sign. | `07:E6AD`, `07:E754`, `07:E812`, `07:E899` |
| Body direct page | +$3B | 1 | Previous sample of $0A0D. Updated even for a rise outside reaction range. | `07:E681`, `07:E708`, `07:E70E`, `07:E76C` |
| Body direct page | +$3C | 1 | Sixteen-pass low-shot hold. The zero-producing decrement returns before another decision. | `07:E68B`, `07:E7E2`, `07:E821`, `07:E856` |
| Body or projectile direct page | +$0E | 1 | Window marker zero outside, $81 inside even if the chosen 32-entry queue is full. | `02:D658`, `02:D65F`, `07:E6D4`, `3A:F9F4` |
| Body or projectile direct page | +$0F | 1 | Script flags. Bit 7 marks a terminal record. The gait uses the low nibble as whole-pixel displacement. | `04:B9A4`, `07:E710`, `07:E7E6`, `07:E890` |
| Body or projectile direct page | +$12 | 1 | Queue byte offset six for the body and four after shot initialization. | `07:E675`, `07:E94E`, `3A:F996`, `02:D663` |
| Body or projectile direct page | +$13 | 1 | Script duration counter decremented before loading another record. Its path determines the returned accumulator. | `04:B94E`, `04:B99E`, `07:E8C2` |
| Body or projectile direct page | +$14 | 2 | Current script offset. Normal advances set DBR to $3F. | `04:B958`, `04:B961`, `04:B998` |
| Body or projectile direct page | +$16 | 1 | Group $59 obtained from the body row and copied to the independently allocated shot. | `02:E191`, `07:E947`, `07:E949`, `04:B96E` |
| Projectile direct page | +$02 | 1 | Early-release flag. Set on active window failure, clear for a normal 32-move tail. | `3A:F9A6`, `3A:FA07`, `3A:FA0F`, `3A:FA16` |
| Projectile direct page | +$09 | 1 | High byte of integer Y, returned in A after movement. A no-change script pass preserves this value. | `02:D7B9`, `02:D7BE`, `3A:FA1A`, `3A:FA26` |
| Projectile direct page | +$1A | 4 | Signed VX and VY words in 1/256 pixel units. Horizontal speed is plus or minus three pixels. VY is zero. | `3A:F9C2`, `3A:F9C4`, `02:D793`, `02:D7A9` |
| Projectile direct page | +$34 | 1 | Countdown 64 then 32. DEC controls expiry but does not load the byte into A. | `3A:F9B0`, `3A:FA00`, `3A:FA0D`, `3A:FA22` |
| Normal data bank $06 | $C2D3 | 16 | Four signed word pairs at stride four. High left, high right, low left, low right. | `07:E95F`, `07:E966`, `07:E976`, `07:E97F` |
| Script bank $3F | $9E28 | 8 | Two three-byte duration/flag/value records followed by a signed relative word -6. The effective sequence repeats every four admitted updates. | `04:B994`, `04:B963`, `04:B99E`, `04:B9A4` |
| Body direct page | +$10 | 1 | Retained facing and other flags. The comparison uses the whole byte, not only bit 6. | `07:E67D`, `07:E909`, `07:E90D`, `07:E914` |
| Body direct page | +$29 | 2 | Signed X and Y probe offsets. Clearance sets both, forward support changes Y, and centered support clears X. | `07:E8CC`, `07:E8E8`, `07:E8F1`, `07:E8F8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA7F` | `CF FB` | `00` | `00:FBCF` | `00:DD24` | Body ID $28, word at $FA2F plus $50. |
| `00:F8FC` | `93 F9` | `00` | `00:F993` | `00:DCBD` | Projectile ID $12, word at $F8D8 plus $24. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Shot queue handler at offset four. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Body queue handler at offset six. |
| `3F:810B` | `5E 9D` | `3F` | `3F:9D5E` | `04:B97C` | Group $59 record at $3F8000 plus three times the group. Offset read by $B97C, bank byte separately at $B984. |
| `07:E663` | `6F E6` | `07` | `07:E66F` | `07:E65F` | Initialize body at byte offset 0 of the program-bank table. |
| `07:E665` | `CC E6` | `07` | `07:E6CC` | `07:E65F` | Active body at byte offset 2 of the program-bank table. |
| `07:E667` | `9A E7` | `07` | `07:E79A` | `07:E65F` | Body defeat or removal at byte offset 4 of the program-bank table. |
| `07:E6FF` | `05 E7` | `07` | `07:E705` | `07:E6DE` | Patrol at byte offset 0 of the program-bank table. |
| `07:E701` | `E2 E7` | `07` | `07:E7E2` | `07:E6DE` | Attack at byte offset 2 of the program-bank table. |
| `07:E703` | `78 E8` | `07` | `07:E878` | `07:E6DE` | Fall at byte offset 4 of the program-bank table. |
| `3A:F986` | `92 F9` | `3A` | `3A:F992` | `3A:F982` | Initialize projectile at byte offset 0 of the program-bank table. |
| `3A:F988` | `EC F9` | `3A` | `3A:F9EC` | `3A:F982` | Contact travel at byte offset 2 of the program-bank table. |
| `3A:F98A` | `16 FA` | `3A` | `3A:FA16` | `3A:F982` | Tail or early exit at byte offset 4 of the program-bank table. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Snapshot and dispatch one active enemy. |
| `00:FBD0` | `5D E6 07` | encoded | `07:E65D` | `00:FBCF` | Long call the body in program bank $07. |
| `07:E670` | `5C E1 02` | encoded | `02:E15C` | `07:E66F` | The common setup returns M8/X8 at $02:E1A9. |
| `07:E678` | `3F E1 02` | encoded | `02:E13F` | `07:E677` | Set facing from the player minus body X. Nonnegative word difference sets bit 6. |
| `07:E6B0` | `67 B9 04` | encoded | `04:B967` | `07:E6AF` | Initialize the forward script without running the active logic. |
| `07:E6D1` | `36 D6 02` | encoded | `02:D636` | `07:E6D0` | Test the camera window before movement or attacks. |
| `07:E6D9` | `4A B9 04` | encoded | `04:B94A` | `07:E6D8` | Advance the script before checking motion flags. |
| `07:E6E2` | `74 CB 04` | encoded | `04:CB74` | `07:E6E1` | Process weapon contact after the phase handler. |
| `07:E6EE` | `31 CB 04` | encoded | `04:CB31` | `07:E6ED` | Run the player-contact service unless defeated. |
| `07:E71D` | `8C E8` | `07` | `07:E88C` | `07:E71C` | Apply a low-nibble displacement at most once per pose. |
| `07:E725` | `CA E8` | `07` | `07:E8CA` | `07:E724` | Probe the forward upper point. |
| `07:E72C` | `EF E8` | `07` | `07:E8EF` | `07:E72B` | Use the same horizontal offset at Y +26. |
| `07:E733` | `F8 E8` | `07` | `07:E8F8` | `07:E732` | Test Y +26 directly below the body. |
| `07:E73A` | `FF E8` | `07` | `07:E8FF` | `07:E739` | Refresh facing and possibly reset the terminal countdown. |
| `07:E758` | `67 B9 04` | encoded | `04:B967` | `07:E757` | Initialize that script. |
| `07:E767` | `67 B9 04` | encoded | `04:B967` | `07:E766` | Select aim script $0D. |
| `07:E76F` | `17 E9` | `07` | `07:E917` | `07:E76E` | Check distance against 112 pixels. |
| `07:E77A` | `67 B9 04` | encoded | `04:B967` | `07:E779` | Initialize script three. |
| `07:E78E` | `67 B9 04` | encoded | `04:B967` | `07:E78D` | Set script $0F. |
| `07:E7AB` | `6D D9 02` | encoded | `02:D96D` | `07:E7AA` | Request fragment zero. |
| `07:E7B1` | `6D D9 02` | encoded | `02:D96D` | `07:E7B0` | Request fragment one. |
| `07:E7B7` | `6D D9 02` | encoded | `02:D96D` | `07:E7B6` | Request fragment two. |
| `07:E7BD` | `6D D9 02` | encoded | `02:D96D` | `07:E7BC` | Request fragment three. |
| `07:E7C1` | `E0 D6 04` | encoded | `04:D6E0` | `07:E7C0` | Run the shared defeat service. |
| `07:E7DA` | `E5 D5 04` | encoded | `04:D5E5` | `07:E7D9` | Invoke the common drop routine with the selected row. |
| `07:E7DE` | `17 D9 02` | encoded | `02:D917` | `07:E7DD` | Release the enemy. Silent retirement enters here. |
| `07:E816` | `67 B9 04` | encoded | `04:B967` | `07:E815` | Start the selected gait. |
| `07:E849` | `90 E9` | `07` | `07:E990` | `07:E848` | Attempt effect request offset zero. |
| `07:E84E` | `90 E9` | `07` | `07:E990` | `07:E84D` | Attempt offset two independently of the first result. |
| `07:E859` | `32 E9` | `07` | `07:E932` | `07:E858` | Attempt firing with step four. |
| `07:E860` | `32 E9` | `07` | `07:E932` | `07:E85F` | Call with attack step one. |
| `07:E872` | `67 B9 04` | encoded | `04:B967` | `07:E871` | Initialize the selected script. Rising completion passes zero. |
| `07:E879` | `C2 D7 02` | encoded | `02:D7C2` | `07:E878` | Accelerate and integrate. |
| `07:E87D` | `4F BE 04` | encoded | `04:BE4F` | `07:E87C` | Probe using the retained center offsets. |
| `07:E935` | `DE D8 02` | encoded | `02:D8DE` | `07:E934` | The allocator returns M8/X16 with Z set on success. |
| `07:E98A` | `2B 80 01` | encoded | `01:802B` | `07:E989` | Submit the success notification. |
| `00:DC66` | `A9 DC` | `00` | `00:DCA9` | `00:DC65` | Snapshot and dispatch active records. |
| `00:F994` | `80 F9 3A` | encoded | `3A:F980` | `00:F993` | Enter bank $3A with the shot as direct page. |
| `3A:F9D0` | `67 B9 04` | encoded | `04:B967` | `3A:F9CF` | Initialize selector six, whose first duration is two. |
| `3A:F9ED` | `8E D7 02` | encoded | `02:D78E` | `3A:F9EC` | Integrate before testing the draw window. |
| `3A:F9F1` | `36 D6 02` | encoded | `02:D636` | `3A:F9F0` | Attempt submission. |
| `3A:F9F9` | `31 CB 04` | encoded | `04:CB31` | `3A:F9F8` | Request player contact. The result is ignored. |
| `3A:F9FD` | `4A B9 04` | encoded | `04:B94A` | `3A:F9FC` | Advance the animation even on active move 64. |
| `3A:FA1B` | `8E D7 02` | encoded | `02:D78E` | `3A:FA1A` | Normal movement returns the final Y high byte in A. |
| `3A:FA1F` | `4A B9 04` | encoded | `04:B94A` | `3A:FA1E` | Animation keeps that byte on countdown-only calls or returns $80 on a record change. |
| `3A:FA3F` | `36 D6 02` | encoded | `02:D636` | `3A:FA3E` | Attempt submission. No player contact or result check follows. |
| `3A:FA44` | `33 D9 02` | encoded | `02:D933` | `3A:FA43` | Release after move 96 or on the next pass after an early exit. |
| `07:E8EB` | `4F BE 04` | encoded | `04:BE4F` | `07:E8EA` | Return the probe result for the low-two-bit test. |
| `07:E8F4` | `4F BE 04` | encoded | `04:BE4F` | `07:E8F3` | The caller tests the low three bits. |
| `07:E8FB` | `4F BE 04` | encoded | `04:BE4F` | `07:E8FA` | The caller tests the low seven bits. |
| `07:E904` | `3F E1 02` | encoded | `02:E13F` | `07:E903` | Call the shared player-facing helper. |
| `07:E998` | `59 D8 02` | encoded | `02:D859` | `07:E997` | Find a free record at $1818 plus a multiple of $20. |
| `07:E9E8` | `67 B9 04` | encoded | `04:B967` | `07:E9E7` | Initialize selector zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC2

Normal enemy pool pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC2  16   8   LDA #$0D18        ; REP #$20 at $DCC0 selects word A. Start with the first slot at $0D18.
00:DCC5  16   8   TCD               ; Install the current record as direct page.
00:DCC6  16   8   SEP #$30          ; Select byte A and byte indexes for the controller.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip free records.
00:DCCC   8   8   JSR $DD10         ; Snapshot and dispatch one active enemy.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A changed $1F27 can divert the scan. Only the normal loop is shown.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance by $40 from the current direct page.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Use the exclusive limit $10D8, giving 15 slots.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Enemy directory dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear the previous high submission bit.
00:DD20   8   8   LDA $0A           ; Read actor ID $28 for Walk Blaster.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Double the byte ID to select a bank $00 word at $FA7F.
```

### 00:FBCF

Walk Blaster veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FBCF   8   8   JSL $07E65D       ; Long call the body in program bank $07.
00:FBD3   8   8   RTS
```

### 07:E65D

Body routine selection.

```asm
; Source    M   X   Instruction       Interpretation
07:E65D   8   8   LDX $01           ; Read the byte offset from +$01 using byte indexes inherited from the pool.
07:E65F   8   8   JSR ($E663,X)     ; Index the six consecutive near words at $E663.
07:E662   8   8   RTL
```

### 07:E66F

Initialize the body once.

```asm
; Source    M   X   Instruction       Interpretation
07:E66F   8   8   JSL $02E15C       ; The common setup returns M8/X8 at $02:E1A9.
07:E673   8   8   LDA #$06
07:E675   8   8   STA $12           ; Choose submission list offset six.
07:E677   8   8   JSL $02E13F       ; Set facing from the player minus body X. Nonnegative word difference sets bit 6.
07:E67B   8   8   LDA $11
07:E67D   8   8   STA $10           ; Store the flag byte for later comparison.
07:E67F   8   8   STZ $37           ; Reset attack phase.
07:E681   8   8   STZ $3B           ; Initial previous player-shot count is zero.
07:E683   8   8   LDA #$03
07:E685   8   8   STA $36           ; Start with three patrol attacks available.
07:E687   8   8   LDA #$06
07:E689   8   8   STA $38           ; Start the terminal flag countdown at six.
07:E68B   8   8   STZ $3C           ; No low-shot hold on entry.
07:E68D   8   8   LDA #$02
07:E68F   8   8   STA $01           ; Set active routine $02.
07:E691   8   8   STZ $02           ; Select the walking phase.
07:E693   8   8   LDA $08
07:E695   8   8   SEC               ; Set carry for subtraction while A is still eight bits.
07:E696   8   8   SBC #$0A
07:E698   8   8   STA $08           ; Write only the low integer Y byte after subtracting ten. There is no borrow propagation into +$09.
07:E69A   8   8   REP #$20
07:E69C  16   8   LDA #$C2AF
07:E69F  16   8   STA $20           ; Choose standing descriptor offset $C2AF.
07:E6A1  16   8   STZ $1A           ; Clear horizontal velocity.
07:E6A3  16   8   STZ $1C           ; Clear vertical velocity.
07:E6A5  16   8   SEP #$20
07:E6A7   8   8   STZ $1E           ; Clear vertical acceleration.
07:E6A9   8   8   STZ $2F
07:E6AB   8   8   LDA #$01
07:E6AD   8   8   STA $3A           ; Remember forward script one.
07:E6AF   8   8   JSL $04B967       ; Initialize the forward script without running the active logic.
07:E6B3   8   8   RTS
```

### 02:E15C

Resolve the body parameter row.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Widen A and indexes. The direct page still selects the enemy.
02:E15E  16  16   STZ $30           ; Clear the word at +$30.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Convert the unsigned actor ID to a zero-based index.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the index to four times itself. For $28 the row begins $C3 bytes after $E28E.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Reset horizontal speed.
02:E175  16  16   STZ $1C           ; Reset vertical speed.
02:E177  16  16   STZ $1E           ; Clear both acceleration bytes.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Initialize routine two.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Read contact damage 3 at $06:E353 with the normal data bank.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Read HP 15 from the next byte.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Read receiver index two.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Read group $59 at $06:E351.
02:E193   8  16   LDA $E28F,X
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; Use the zero-extended second row byte $50 to index bank $7F.
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Store the selected resource byte.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Store the initial flag byte.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Return with byte widths.
02:E1AB   8   8   RTL
```

### 07:E6CC

Active body ordering.

```asm
; Source    M   X   Instruction       Interpretation
07:E6CC   8   8   LDA $10
07:E6CE   8   8   TSB $11           ; Merge retained flags into the active flags.
07:E6D0   8   8   JSL $02D636       ; Test the camera window before movement or attacks.
07:E6D4   8   8   LDA $0E
07:E6D6   8   8   BEQ $07:E6F6      ; Zero +$0E schedules silent retirement.
07:E6D8   8   8   JSL $04B94A       ; Advance the script before checking motion flags.
07:E6DC   8   8   LDX $02
07:E6DE   8   8   JSR ($E6FF,X)     ; Call walk, attack or fall by even phase offset.
07:E6E1   8   8   JSL $04CB74       ; Process weapon contact after the phase handler.
07:E6E5   8   8   BEQ $07:E6ED      ; Zero result skips flag clearing.
07:E6E7   8   8   BMI $07:E6F2      ; A negative result requests the defeat path.
07:E6E9   8   8   LDA #$0E
07:E6EB   8   8   TRB $11           ; Clear mask $0E on positive result.
07:E6ED   8   8   JSL $04CB31       ; Run the player-contact service unless defeated.
07:E6F1   8   8   RTS
```

### 07:E6F2

Queue ordinary defeat.

```asm
; Source    M   X   Instruction       Interpretation
07:E6F2   8   8   STZ $02           ; Zero phase allows debris and an item roll on the next pass.
07:E6F4   8   8   BRA $07:E6FA      ; Enter the common retirement transition.
```

### 07:E6F6

Queue silent retirement or finish the defeat transition.

```asm
; Source    M   X   Instruction       Interpretation
07:E6F6   8   8   LDA #$02
07:E6F8   8   8   STA $02           ; Offscreen sets phase two to bypass debris.
07:E6FA   8   8   LDA #$04
07:E6FC   8   8   STA $01           ; Select routine four for the following pass.
07:E6FE   8   8   RTS
```

### 07:E705

Check shot activity before gait timing.

```asm
; Source    M   X   Instruction       Interpretation
07:E705   8   8   LDA $0A0D
07:E708   8   8   CMP $3B           ; Compare the current byte counter with the previous sample.
07:E70A   8   8   BEQ $07:E710      ; Equal skips reaction.
07:E70C   8   8   BPL $07:E76C      ; BPL tests the sign of the wrapped difference. With ordinary small counts this is an increase.
07:E70E   8   8   STA $3B           ; Store a decreased count too.
07:E710   8   8   LDA $0F
07:E712   8   8   BPL $07:E718      ; Only flag bit 7 lets this update decrement the patrol clock.
07:E714   8   8   DEC $38
07:E716   8   8   BMI $07:E760      ; The seventh flagged update from six enters aim without processing a step.
07:E718   8   8   LDA $0F
07:E71A   8   8   BEQ $07:E720      ; Exactly zero requests terrain checks. Nonzero flags use the step latch.
07:E71C   8   8   JSR $E88C         ; Apply a low-nibble displacement at most once per pose.
07:E71F   8   8   RTS
```

### 07:E720

Test terrain and facing on a zero flag.

```asm
; Source    M   X   Instruction       Interpretation
07:E720   8   8   LDA $36
07:E722   8   8   BEQ $07:E74A      ; Reverse immediately after the attack budget is spent.
07:E724   8   8   JSR $E8CA         ; Probe the forward upper point.
07:E727   8   8   BIT #$03
07:E729   8   8   BNE $07:E74A      ; Any of the bottom two result bits reverses motion.
07:E72B   8   8   JSR $E8EF         ; Use the same horizontal offset at Y +26.
07:E72E   8   8   AND #$07
07:E730   8   8   BEQ $07:E74A      ; No low three bits means insufficient forward support.
07:E732   8   8   JSR $E8F8         ; Test Y +26 directly below the body.
07:E735   8   8   AND #$7F
07:E737   8   8   BEQ $07:E78B      ; No low seven bits under center enters falling.
07:E739   8   8   JSR $E8FF         ; Refresh facing and possibly reset the terminal countdown.
07:E73C   8   8   STZ $02
07:E73E   8   8   STZ $35           ; Clear the one-step latch.
07:E740   8   8   RTS
```

### 07:E74A

Reverse the animation selector.

```asm
; Source    M   X   Instruction       Interpretation
07:E74A   8   8   LDX #$0E
07:E74C   8   8   LDA $3A
07:E74E   8   8   CMP #$01
07:E750   8   8   BEQ $07:E754      ; Forward chooses $0E. Otherwise select $01.
07:E752   8   8   LDX #$01
07:E754   8   8   STX $3A           ; Save the new movement script. Facing itself need not change.
07:E756   8   8   TXA
07:E757   8   8   JSL $04B967       ; Initialize that script.
07:E75B   8   8   LDA #$03
07:E75D   8   8   STA $36           ; Replenish the three-attack budget.
07:E75F   8   8   RTS
```

### 07:E760

Enter the normal aimed attack.

```asm
; Source    M   X   Instruction       Interpretation
07:E760   8   8   DEC $36           ; Spend a patrol attack.
07:E762   8   8   STZ $37           ; Start at attack step zero.
07:E764   8   8   LDA #$0D
07:E766   8   8   JSL $04B967       ; Select aim script $0D.
07:E76A   8   8   BRA $07:E786      ; Share the phase switch with the reactive crouch.
```

### 07:E76C

React to a newly observed player shot.

```asm
; Source    M   X   Instruction       Interpretation
07:E76C   8   8   STA $3B           ; Record the count even when the range test will fail.
07:E76E   8   8   JSR $E917         ; Check distance against 112 pixels.
07:E771   8   8   BNE $07:E710      ; Out of range resumes the current gait.
07:E773   8   8   LDA #$03
07:E775   8   8   STA $37           ; Jump directly to crouch step three, skipping the patrol debit at $E760.
07:E777   8   8   LDA #$03
07:E779   8   8   JSL $04B967       ; Initialize script three.
07:E77D   8   8   REP #$20
07:E77F  16   8   LDA #$C2B9
07:E782  16   8   STA $20           ; Install the low receiver descriptor as the crouch begins.
07:E784  16   8   SEP #$20
07:E786   8   8   LDA #$02
07:E788   8   8   STA $02           ; Enter attack phase two.
07:E78A   8   8   RTS
```

### 07:E78B

Begin unsupported fall.

```asm
; Source    M   X   Instruction       Interpretation
07:E78B   8   8   LDA #$0F
07:E78D   8   8   JSL $04B967       ; Set script $0F.
07:E791   8   8   LDA #$40
07:E793   8   8   STA $1E           ; Set acceleration to 64 subpixels per update squared.
07:E795   8   8   LDA #$04
07:E797   8   8   STA $02           ; Select falling phase four.
07:E799   8   8   RTS
```

### 07:E79A

Process a queued defeat unless this is silent retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:E79A   8   8   LDA $02
07:E79C   8   8   BNE $07:E7DD      ; Nonzero phase skips all fragments and the item roll.
07:E79E   8   8   LDA #$02
07:E7A0   8   8   STA $0000         ; Stage the first shared request byte.
07:E7A3   8   8   LDA #$2B
07:E7A5   8   8   STA $0001         ; Stage the companion request byte.
07:E7A8   8   8   LDA #$00
07:E7AA   8   8   JSL $02D96D       ; Request fragment zero.
07:E7AE   8   8   LDA #$01
07:E7B0   8   8   JSL $02D96D       ; Request fragment one.
07:E7B4   8   8   LDA #$02
07:E7B6   8   8   JSL $02D96D       ; Request fragment two.
07:E7BA   8   8   LDA #$03
07:E7BC   8   8   JSL $02D96D       ; Request fragment three.
07:E7C0   8   8   JSL $04D6E0       ; Run the shared defeat service.
07:E7C4   8   8   LDX $1F2F         ; Use the current global weapon selector, not a local cached copy.
07:E7C7   8   8   LDA $BC26,X
07:E7CA   8   8   BEQ $07:E7D7      ; Zero lookup chooses default row two.
07:E7CC   8   8   DEC A
07:E7CD   8   8   BEQ $07:E7D3      ; One selects row seven.
07:E7CF   8   8   LDA #$08
07:E7D1   8   8   BRA $07:E7D9      ; The other nonzero values select row eight.
```

### 07:E7D3

First override.

```asm
; Source    M   X   Instruction       Interpretation
07:E7D3   8   8   LDA #$07
07:E7D5   8   8   BRA $07:E7D9      ; Send row seven to the shared drop service.
```

### 07:E7D7

Roll and release, or release directly.

```asm
; Source    M   X   Instruction       Interpretation
07:E7D7   8   8   LDA #$02
07:E7D9   8   8   JSL $04D5E5       ; Invoke the common drop routine with the selected row.
07:E7DD   8   8   JSL $02D917       ; Release the enemy. Silent retirement enters here.
07:E7E1   8   8   RTS
```

### 07:E7E2

Attack dispatch by terminal pose and step.

```asm
; Source    M   X   Instruction       Interpretation
07:E7E2   8   8   LDA $3C
07:E7E4   8   8   BNE $07:E821      ; An active hold bypasses all decisions and only decrements +$3C.
07:E7E6   8   8   LDA $0F
07:E7E8   8   8   CMP #$80
07:E7EA   8   8   BNE $07:E823      ; Attack requires exactly $80, stronger than the walker's sign test.
07:E7EC   8   8   LDA $37
07:E7EE   8   8   BEQ $07:E842      ; Step zero goes to high recoil preparation.
07:E7F0   8   8   CMP #$01
07:E7F2   8   8   BEQ $07:E85F      ; Step one attempts the high shot.
07:E7F4   8   8   CMP #$02
07:E7F6   8   8   BEQ $07:E835      ; Step two begins crouching.
07:E7F8   8   8   CMP #$03
07:E7FA   8   8   BEQ $07:E846      ; Step three requests the two stationary effects.
07:E7FC   8   8   CMP #$04
07:E7FE   8   8   BEQ $07:E854      ; Step four starts a hold and attempts the low shot.
07:E800   8   8   CMP #$05
07:E802   8   8   BEQ $07:E824      ; Step five decides between repeating and rising.
07:E804   8   8   CMP #$06
07:E806   8   8   BEQ $07:E866      ; Step six restores standing bounds.
07:E808   8   8   LDX #$01
07:E80A   8   8   LDA $3A
07:E80C   8   8   CMP #$01
07:E80E   8   8   BEQ $07:E812      ; Step seven or any unmatched value resumes the saved direction.
07:E810   8   8   LDX #$0E
07:E812   8   8   STX $3A           ; Normalize the walking selector to one or $0E.
07:E814   8   8   TXA
07:E815   8   8   JSL $04B967       ; Start the selected gait.
07:E819   8   8   LDA #$06
07:E81B   8   8   STA $38           ; Reset the terminal countdown to six.
07:E81D   8   8   STZ $02           ; Return to walking.
07:E81F   8   8   BRA $07:E823      ; Skip the hold decrement.
```

### 07:E821

Consume one hold pass.

```asm
; Source    M   X   Instruction       Interpretation
07:E821   8   8   DEC $3C           ; Even when decrement reaches zero this update does not retest shot activity.
07:E823   8   8   RTS
```

### 07:E824

Choose repeated low fire.

```asm
; Source    M   X   Instruction       Interpretation
07:E824   8   8   LDA $0A0D
07:E827   8   8   BEQ $07:E831      ; Zero active player shots chooses rising.
07:E829   8   8   LDA #$03
07:E82B   8   8   STA $37           ; Reset step to three so the common increment produces four.
07:E82D   8   8   LDA #$04
07:E82F   8   8   BRA $07:E871      ; Select low recoil without requesting the stationary pair again.
```

### 07:E831

Start rising.

```asm
; Source    M   X   Instruction       Interpretation
07:E831   8   8   LDA #$05
07:E833   8   8   BRA $07:E871      ; Select script five with the low descriptor still active.
```

### 07:E835

Enter crouch after a high shot.

```asm
; Source    M   X   Instruction       Interpretation
07:E835   8   8   REP #$20
07:E837  16   8   LDA #$C2B9
07:E83A  16   8   STA $20           ; Write low receiver offset $C2B9.
07:E83C  16   8   SEP #$20
07:E83E   8   8   LDA #$03
07:E840   8   8   BRA $07:E871      ; Select script three.
```

### 07:E842

Enter high recoil.

```asm
; Source    M   X   Instruction       Interpretation
07:E842   8   8   LDA #$02
07:E844   8   8   BRA $07:E871      ; Select script two before advancing to step one.
```

### 07:E846

Finish crouching.

```asm
; Source    M   X   Instruction       Interpretation
07:E846   8   8   LDA #$00
07:E848   8   8   JSR $E990         ; Attempt effect request offset zero.
07:E84B   8   8   LDA #$02
07:E84D   8   8   JSR $E990         ; Attempt offset two independently of the first result.
07:E850   8   8   LDA #$04
07:E852   8   8   BRA $07:E871      ; Select low recoil script four.
```

### 07:E854

Attempt low fire.

```asm
; Source    M   X   Instruction       Interpretation
07:E854   8   8   LDA #$10
07:E856   8   8   STA $3C           ; Set hold to 16 before allocation.
07:E858   8   8   JSR $E932         ; Attempt firing with step four.
07:E85B   8   8   LDA #$10
07:E85D   8   8   BRA $07:E871      ; Enter script $10 even if allocation failed.
```

### 07:E85F

Attempt high fire.

```asm
; Source    M   X   Instruction       Interpretation
07:E85F   8   8   JSR $E932         ; Call with attack step one.
07:E862   8   8   LDA #$0F
07:E864   8   8   BRA $07:E871      ; Enter script $0F regardless of success.
```

### 07:E866

Finish rising and perform the common attack transition.

```asm
; Source    M   X   Instruction       Interpretation
07:E866   8   8   REP #$20
07:E868  16   8   LDA #$C2AF
07:E86B  16   8   STA $20           ; Restore standing bounds.
07:E86D  16   8   SEP #$20
07:E86F   8   8   LDA #$00
07:E871   8   8   JSL $04B967       ; Initialize the selected script. Rising completion passes zero.
07:E875   8   8   INC $37           ; Increment step after every shared transition.
07:E877   8   8   RTS
```

### 07:E878

Falling phase.

```asm
; Source    M   X   Instruction       Interpretation
07:E878   8   8   JSL $02D7C2       ; Accelerate and integrate.
07:E87C   8   8   JSL $04BE4F       ; Probe using the retained center offsets.
07:E880   8   8   AND #$7F
07:E882   8   8   BNE $07:E885      ; A nonzero low-seven-bit result queues defeat.
07:E884   8   8   RTS
```

### 07:E885

Defeat on landing.

```asm
; Source    M   X   Instruction       Interpretation
07:E885   8   8   LDA #$04
07:E887   8   8   STA $01           ; Choose retirement routine four.
07:E889   8   8   STZ $02           ; Allow normal defeat effects.
07:E88B   8   8   RTS
```

### 07:E88C

Gate pose displacement.

```asm
; Source    M   X   Instruction       Interpretation
07:E88C   8   8   LDA $35
07:E88E   8   8   BNE $07:E8C2      ; An existing latch bypasses displacement.
07:E890   8   8   LDA $0F
07:E892   8   8   AND #$0F
07:E894   8   8   BEQ $07:E8C9      ; Skip zero low nibble.
07:E896   8   8   TAX
07:E897   8   8   INC $35           ; Set the latch before moving.
07:E899   8   8   LDA $3A
07:E89B   8   8   CMP #$0E
07:E89D   8   8   BNE $07:E8A5      ; Only the reverse selector inverts bit six.
07:E89F   8   8   LDA $11
07:E8A1   8   8   EOR #$40
07:E8A3   8   8   BRA $07:E8A7      ; Use the inverted flags for this step only.
```

### 07:E8A5

Select the horizontal sign.

```asm
; Source    M   X   Instruction       Interpretation
07:E8A5   8   8   LDA $11
07:E8A7   8   8   BIT #$40
07:E8A9   8   8   REP #$20
07:E8AB  16   8   BNE $07:E8B7      ; Test Z from BIT. REP changes accumulator width without disturbing Z.
07:E8AD  16   8   TXA
07:E8AE  16   8   EOR #$FFFF
07:E8B1  16   8   INC A
07:E8B2  16   8   ORA #$FF00        ; Sign-fill a negated nonzero nibble.
07:E8B5  16   8   BRA $07:E8BB      ; Proceed to integer displacement.
```

### 07:E8B7

Move once and release the pose latch.

```asm
; Source    M   X   Instruction       Interpretation
07:E8B7  16   8   TXA
07:E8B8  16   8   AND #$00FF        ; Keep only the positive low byte.
07:E8BB  16   8   CLC
07:E8BC  16   8   ADC $05
07:E8BE  16   8   STA $05           ; Write integer X and retain the fraction.
07:E8C0  16   8   SEP #$20
07:E8C2   8   8   LDA $13
07:E8C4   8   8   DEC A
07:E8C5   8   8   BNE $07:E8C9      ; Keep the latch until the script timer equals one.
07:E8C7   8   8   STZ $35           ; Allow the next pose to move.
07:E8C9   8   8   RTS
```

### 07:E917

Measure horizontal reaction distance.

```asm
; Source    M   X   Instruction       Interpretation
07:E917   8   8   REP #$20
07:E919  16   8   LDA $05
07:E91B  16   8   SEC
07:E91C  16   8   SBC $09DD         ; Use the wrapped integer X difference.
07:E91F  16   8   BPL $07:E925      ; Negate negative values.
07:E921  16   8   EOR #$FFFF
07:E924  16   8   INC A
07:E925  16   8   CMP #$0070        ; Compare magnitude with $70.
07:E928  16   8   SEP #$20
07:E92A   8   8   BPL $07:E92F      ; Equality and larger magnitudes report out of range.
07:E92C   8   8   LDA #$00          ; Return zero for distances below 112.
07:E92E   8   8   RTS
```

### 07:E92F

Outside reaction range.

```asm
; Source    M   X   Instruction       Interpretation
07:E92F   8   8   LDA #$01          ; Return nonzero to resume walking.
07:E931   8   8   RTS
```

### 07:E932

Allocate a shot and resolve its muzzle.

```asm
; Source    M   X   Instruction       Interpretation
07:E932   8   8   REP #$10          ; Widen indexes for slot addresses.
07:E934   8  16   JSL $02D8DE       ; The allocator returns M8/X16 with Z set on success.
07:E938   8  16   BNE $07:E98D      ; Failure skips all child writes and the notification.
07:E93A   8  16   INC $0000,X       ; Activate the free slot at X.
07:E93D   8  16   LDA #$12
07:E93F   8  16   STA $000A,X       ; Set projectile ID $12.
07:E942   8  16   LDA $18
07:E944   8  16   STA $0018,X       ; Copy parent +$18.
07:E947   8  16   LDA $16
07:E949   8  16   STA $0016,X       ; Copy parent group $59.
07:E94C   8  16   LDA #$06
07:E94E   8  16   STA $0012,X       ; Initial list offset six is overwritten by projectile initialization.
07:E951   8  16   LDA $11
07:E953   8  16   STA $0011,X       ; Copy facing and flags. No parent pointer is assigned.
07:E956   8  16   LDY #$0000
07:E959   8  16   LDA $37
07:E95B   8  16   CMP #$01
07:E95D   8  16   BEQ $07:E962      ; Only step one uses the first two signed XY pairs.
07:E95F   8  16   LDY #$0008        ; The low muzzle starts eight bytes later.
07:E962   8  16   LDA $11
07:E964   8  16   BIT #$40
07:E966   8  16   BEQ $07:E96C      ; Left retains the pair. Right advances four bytes.
07:E968   8  16   INY
07:E969   8  16   INY
07:E96A   8  16   INY
07:E96B   8  16   INY
07:E96C   8  16   REP #$20
07:E96E  16  16   TYA
07:E96F  16  16   AND #$00FF
07:E972  16  16   TAY
07:E973  16  16   LDA $05
07:E975  16  16   CLC
07:E976  16  16   ADC $C2D3,Y       ; Add signed X from $06:C2D3 + Y. Offsets 0, 4, 8 and 12 give -32, +32, -4 and +4.
07:E979  16  16   STA $0005,X       ; Write integer X without touching slot +$04.
07:E97C  16  16   LDA $08
07:E97E  16  16   CLC
07:E97F  16  16   ADC $C2D5,Y       ; Add signed Y, -3 high or +16 low.
07:E982  16  16   STA $0008,X       ; Preserve slot +$07.
07:E985  16  16   SEP #$30
07:E987   8   8   LDA #$29
07:E989   8   8   JSL $01802B       ; Submit the success notification.
07:E98D   8   8   SEP #$30          ; Both success and failure restore byte widths.
07:E98F   8   8   RTS
```

### 02:D8DE

Scan eight independent projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Begin at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Both active and routine bytes must be zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance one $40-byte record.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Stop before $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return nonzero on exhaustion with byte A and word indexes.
02:D8F7   8  16   RTL
```

### 02:D8F8

Initialize a free slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set +$28 to three before the caller fills the record.
02:D8FF   8  16   SEP #$22          ; Explicitly set Z for success.
02:D901   8  16   RTL
```

### 00:DC5B

Normal projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DC5B  16   8   LDA #$1318        ; REP at $DC59 selects word A.
00:DC5E  16   8   TCD               ; Set the projectile direct page.
00:DC5F  16   8   SEP #$30          ; Dispatch in byte widths.
00:DC61   8   8   LDA $00
00:DC63   8   8   BEQ $00:DC68      ; Skip inactive records.
00:DC65   8   8   JSR $DCA9         ; Snapshot and dispatch active records.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; A nonzero $1F26 can divert processing.
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Advance by $40.
00:DC73  16   8   CMP #$1518
00:DC76  16   8   BCC $00:DC5E      ; The exclusive end matches the allocator.
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 00:DCA9

Projectile directory dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Snapshot integer X.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Snapshot integer Y.
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear the previous high submission bit.
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Double ID $12 to select the word at $F8FC.
```

### 00:F993

Projectile veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F993   8   8   JSL $3AF980       ; Enter bank $3A with the shot as direct page.
00:F997   8   8   RTS
```

### 3A:F980

Projectile routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3A:F980   8   8   LDX $01
3A:F982   8   8   JSR ($F986,X)     ; Use +$01 as an even byte offset into the six near words at $F986.
3A:F985   8   8   RTL
```

### 3A:F992

Initialize without moving.

```asm
; Source    M   X   Instruction       Interpretation
3A:F992   8   8   SEP #$20
3A:F994   8   8   LDA #$04
3A:F996   8   8   STA $12           ; Use submission list four.
3A:F998   8   8   LDA #$01
3A:F99A   8   8   STA $26           ; Set contact damage one.
3A:F99C   8   8   LDA #$01
3A:F99E   8   8   STA $27           ; Set +$27 to one.
3A:F9A0   8   8   STA $30
3A:F9A2   8   8   LDA #$02
3A:F9A4   8   8   STA $01           ; Select active routine two.
3A:F9A6   8   8   STZ $02           ; Clear the early-release flag.
3A:F9A8   8   8   STZ $1F
3A:F9AA   8   8   STZ $1E           ; Clear both acceleration bytes together with the preceding store.
3A:F9AC   8   8   STZ $2F
3A:F9AE   8   8   LDA #$40
3A:F9B0   8   8   STA $34           ; Initialize 64 active moves.
3A:F9B2   8   8   LDA $11
3A:F9B4   8   8   BIT #$40
3A:F9B6   8   8   REP #$20
3A:F9B8  16   8   BEQ $3A:F9BF      ; Z from the byte-facing BIT selects left.
3A:F9BA  16   8   LDA #$0300
3A:F9BD  16   8   BRA $3A:F9C2      ; Right uses +$0300 in 1/256 pixel units.
```

### 3A:F9BF

Commit velocities and load the projectile script.

```asm
; Source    M   X   Instruction       Interpretation
3A:F9BF  16   8   LDA #$FD00        ; Left uses -$0300.
3A:F9C2  16   8   STA $1A           ; Store signed VX.
3A:F9C4  16   8   STZ $1C           ; Zero VY, leaving integer Y high unchanged during normal flight.
3A:F9C6  16   8   LDA #$D2D1
3A:F9C9  16   8   STA $20           ; Select the centered descriptor at $06:D2D1.
3A:F9CB  16   8   SEP #$20
3A:F9CD   8   8   LDA #$06
3A:F9CF   8   8   JSL $04B967       ; Initialize selector six, whose first duration is two.
3A:F9D3   8   8   RTS
```

### 3A:F9EC

Active projectile movement.

```asm
; Source    M   X   Instruction       Interpretation
3A:F9EC   8   8   JSL $02D78E       ; Integrate before testing the draw window.
3A:F9F0   8   8   JSL $02D636       ; Attempt submission.
3A:F9F4   8   8   LDA $0E
3A:F9F6   8   8   BEQ $3A:FA05      ; Only a zero window result selects early release.
3A:F9F8   8   8   JSL $04CB31       ; Request player contact. The result is ignored.
3A:F9FC   8   8   JSL $04B94A       ; Advance the animation even on active move 64.
3A:FA00   8   8   DEC $34           ; Spend one active move.
3A:FA02   8   8   BEQ $3A:FA0B      ; Zero starts the non-contact tail.
3A:FA04   8   8   RTS
```

### 3A:FA05

Out-of-window retirement.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA05   8   8   LDA #$01
3A:FA07   8   8   STA $02           ; Set the early-release flag.
3A:FA09   8   8   BRA $3A:FA11      ; Skip the 32-move initialization.
```

### 3A:FA0B

Queue tail or early release.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA0B   8   8   LDA #$20
3A:FA0D   8   8   STA $34           ; Start a 32-move tail.
3A:FA0F   8   8   STZ $02           ; Clear the early-release flag.
3A:FA11   8   8   LDA #$04
3A:FA13   8   8   STA $01           ; Both exits select routine four.
3A:FA15   8   8   RTS
```

### 3A:FA16

Tail submission uses A rather than the decremented byte.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA16   8   8   LDA $02
3A:FA18   8   8   BNE $3A:FA43      ; Early release skips movement and animation.
3A:FA1A   8   8   JSL $02D78E       ; Normal movement returns the final Y high byte in A.
3A:FA1E   8   8   JSL $04B94A       ; Animation keeps that byte on countdown-only calls or returns $80 on a record change.
3A:FA22   8   8   DEC $34           ; DEC direct page changes memory and N/Z, leaving A intact.
3A:FA24   8   8   BEQ $3A:FA43      ; Only zero uses the countdown to skip submission and release immediately.
3A:FA26   8   8   CMP #$20          ; CMP sees the accumulator surviving the calls. No LDA +$34 occurs.
3A:FA28   8   8   BPL $3A:FA34      ; BPL tests the sign of byte A minus $20. A = $80 takes this branch.
3A:FA2A   8   8   CMP #$10
3A:FA2C   8   8   BPL $3A:FA3A      ; The second BPL tests the sign of A minus $10.
3A:FA2E   8   8   AND #$07
3A:FA30   8   8   BNE $3A:FA42      ; In the remaining path, nonzero low three bits skip the request.
3A:FA32   8   8   BRA $3A:FA3E      ; A = 0 reaches the submission call.
```

### 3A:FA34

Test bit zero.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA34   8   8   AND #$01
3A:FA36   8   8   BNE $3A:FA42      ; Odd values skip submission.
3A:FA38   8   8   BRA $3A:FA3E      ; The $80 returned on script changes passes.
```

### 3A:FA3A

Test two bits or submit.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA3A   8   8   AND #$03
3A:FA3C   8   8   BNE $3A:FA42      ; A nonzero low pair skips the request.
3A:FA3E   8   8   JSL $02D636       ; Attempt submission. No player contact or result check follows.
3A:FA42   8   8   RTS
```

### 3A:FA43

Final release.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA43   8   8   JSL $02D933       ; Release after move 96 or on the next pass after an early exit.
3A:FA47   8   8   RTS
```

### 02:D78E

Track the movement return value used by tail mode.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Clear carry and select word A.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Write fraction and low integer X.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Sign-extend VX across the page boundary.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Store X high after propagating carry.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C
02:D7AB  16   8   STA $07           ; Subtract VY from the lower Y word.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; For zero VY the scratch byte remains zero and carry is set.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Store Y high. A retains this same byte.
02:D7C0   8   8   PLP               ; Restore status only, preserving A.
```

### 02:D7C1

Return from movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Tail caller resumes in byte mode.
```

### 04:B94A

Animation advancement on a movement pass.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP               ; Save status, not A.
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement the script timer in memory.
04:B950   8   8   BNE $04:B9AF      ; Nonzero branches directly to register restoration without any A write.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB               ; An expired timer selects script bank $3F.
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Advance the script pointer by three bytes.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; A nonnegative flag loads the next record directly.
04:B961  16   8   STA $14           ; Point to the terminal displacement.
04:B963  16   8   ADC ($14)         ; For the shot loop add -6 to $9E2E, returning to $9E28.
04:B965  16   8   BRA $04:B998      ; Use the resolved record.
```

### 04:B967

Resolve the initial record for group $59, selector six.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E         ; Save the selector. Only its low byte is used.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C         ; Compute three times the masked group byte.
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Read the word at $3F:810B for group $59.
04:B980  16  16   STA $14           ; Store the offset $9D5E.
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Read the associated bank byte $3F at $3F:810D.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Use the selected bank for indirect reads.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Double the masked selector. Six gives offset twelve.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Read relative word $00CA from $3F:9D6A.
04:B996  16  16   ADC $14           ; Add the directory base for $3F:9E28.
```

### 04:B998

Load the next record or restore without changing A.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16  16   STA $14           ; Initialization arrives M16/X16, advancement M16/X8. STA is independent of index width.
04:B99A  16  16   SEP #$30          ; Normalize both widths.
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Reload duration. Both shot records last two passes.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Store the flags. The second record has bit 7 set.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Store the record's third byte.
04:B9AB   8   8   LDA #$80          ; The final load on the record-change path leaves $80 in A.
04:B9AD   8   8   TSB $17           ; TSB writes memory without changing A.
04:B9AF   8   8   PLB               ; Both paths restore the data bank.
04:B9B0   8   8   PLP               ; Restore processor status, not A.
```

### 04:B9B1

Return from script processing.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; The original byte-mode caller sees the surviving accumulator.
```

### 02:D636

Separate the draw-window result from queue capacity.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Measure integer X relative to camera X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Unsigned biased width $140 admits relative X from -32 through 287.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Measure integer Y relative to camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Biased height $120 admits -32 through 255.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Out of window clears +$0E before returning.
02:D65A   8   8   RTL
```

### 02:D65B

Mark in-window before selecting the queue.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 before checking queue fullness.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Use +$12 directly for normal nonnegative offsets.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Near word at offset four selects the shot queue and six the body queue.
```

### 02:D6B9

Submit one projectile direct-page address.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; At count 32 or above return with +$0E still $81. No pointer is enqueued.
02:D6C0   8   8   ASL A             ; Double the count for word indexing.
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC
02:D6C5  16   8   STA $07C0,X       ; Store current D in the selected list.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB         ; Increment the corresponding byte count.
02:D6CD   8   8   RTL
```

### 02:D6CE

Submit one body direct-page address.

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; At count 32 or above return with +$0E still $81. No pointer is enqueued.
02:D6D5   8   8   ASL A             ; Double the count for word indexing.
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC
02:D6DA  16   8   STA $0800,X       ; Store current D in the selected list.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Increment the corresponding byte count.
02:D6E2   8   8   RTL
```

### 02:D933

Clear the projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear active and routine bytes.
02:D937  16   8   STZ $02           ; Clear phase and adjacent byte.
02:D939  16   8   STZ $0E           ; Clear submission status and animation flags.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. The coordinate fractions survive.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 07:E8CA

Forward patrol clearance probe.

```asm
; Source    M   X   Instruction       Interpretation
07:E8CA   8   8   LDA #$08
07:E8CC   8   8   STA $2A           ; Set Y offset to +8.
07:E8CE   8   8   LDX #$D0          ; Default X offset $D0 means -48 pixels.
07:E8D0   8   8   LDA $3A
07:E8D2   8   8   CMP #$0E
07:E8D4   8   8   BEQ $07:E8E0      ; Selector $0E reverses the facing test.
07:E8D6   8   8   LDA $11
07:E8D8   8   8   BIT #$40
07:E8DA   8   8   BEQ $07:E8E8      ; Left retains -48. Right substitutes +40.
07:E8DC   8   8   LDX #$28
07:E8DE   8   8   BRA $07:E8E8      ; Both offsets use the same terrain helper.
```

### 07:E8E0

Reverse patrol clearance and common probe.

```asm
; Source    M   X   Instruction       Interpretation
07:E8E0   8   8   LDA $11
07:E8E2   8   8   BIT #$40
07:E8E4   8   8   BNE $07:E8E8      ; While reversing, facing right keeps the left offset.
07:E8E6   8   8   LDX #$28
07:E8E8   8   8   STX $29           ; Save the byte offset for both forward probes.
07:E8EA   8   8   JSL $04BE4F       ; Return the probe result for the low-two-bit test.
07:E8EE   8   8   RTS
```

### 07:E8EF

Forward support probe.

```asm
; Source    M   X   Instruction       Interpretation
07:E8EF   8   8   LDA #$1A
07:E8F1   8   8   STA $2A           ; Change only Y to +26.
07:E8F3   8   8   JSL $04BE4F       ; The caller tests the low three bits.
07:E8F7   8   8   RTS
```

### 07:E8F8

Center support probe.

```asm
; Source    M   X   Instruction       Interpretation
07:E8F8   8   8   STZ $29           ; Set X to zero, retaining Y = +26.
07:E8FA   8   8   JSL $04BE4F       ; The caller tests the low seven bits.
07:E8FE   8   8   RTS
```

### 07:E8FF

Check the updated facing flags.

```asm
; Source    M   X   Instruction       Interpretation
07:E8FF   8   8   LDA $11
07:E901   8   8   STA $11
07:E903   8   8   JSL $02E13F       ; Call the shared player-facing helper.
07:E907   8   8   LDA $11
07:E909   8   8   CMP $10           ; Compare the entire updated flag byte against +$10.
07:E90B   8   8   BEQ $07:E914      ; Unchanged flags skip the clock reset.
07:E90D   8   8   STA $10           ; Save the new flags.
07:E90F   8   8   LDA #$06
07:E911   8   8   STA $38           ; A changed byte reloads the terminal countdown with six.
07:E913   8   8   RTS
```

### 07:E914

Unchanged facing.

```asm
; Source    M   X   Instruction       Interpretation
07:E914   8   8   STA $10           ; Refresh the saved byte without resetting +$38.
07:E916   8   8   RTS
```

### 07:E990

Allocate each crouch effect independently.

```asm
; Source    M   X   Instruction       Interpretation
07:E990   8   8   REP #$10          ; Select word indexes while retaining byte A.
07:E992   8  16   XBA
07:E993   8  16   LDA #$00
07:E995   8  16   XBA
07:E996   8  16   TAY               ; Two swaps around LDA #0 zero-extend the request offset into Y, either zero or two.
07:E997   8  16   JSL $02D859       ; Find a free record at $1818 plus a multiple of $20.
07:E99B   8  16   BNE $07:E9EC      ; Failure skips this request only.
07:E99D   8  16   INC $0000,X       ; Activate the effect.
07:E9A0   8  16   LDA #$10
07:E9A2   8  16   STA $000A,X       ; Set effect ID $10.
07:E9A5   8  16   LDA #$01
07:E9A7   8  16   STA $0001,X       ; Start at routine one.
07:E9AA   8  16   STZ $0002,X       ; Clear local phase.
07:E9AD   8  16   STZ $0003,X       ; Clear local substate.
07:E9B0   8  16   STZ $0018,X       ; Clear resource byte +$18.
07:E9B3   8  16   LDA #$34
07:E9B5   8  16   STA $0011,X       ; Use flags $34.
07:E9B8   8  16   LDA #$17
07:E9BA   8  16   STA $0016,X       ; Choose group $17.
07:E9BD   8  16   LDA #$02
07:E9BF   8  16   STA $0012,X       ; Choose queue offset two.
07:E9C2   8  16   LDA $11
07:E9C4   8  16   BIT #$40
07:E9C6   8  16   BEQ $07:E9CC      ; Facing left uses the first two words. Facing right adds four to Y.
07:E9C8   8  16   INY
07:E9C9   8  16   INY
07:E9CA   8  16   INY
07:E9CB   8  16   INY
07:E9CC   8  16   REP #$20
07:E9CE  16  16   LDA $05
07:E9D0  16  16   CLC
07:E9D1  16  16   ADC $C2E3,Y       ; Signed offsets at $06:C2E3 are +23, +39, -23 and -39 whole pixels.
07:E9D4  16  16   STA $0005,X       ; Write integer X only.
07:E9D7  16  16   LDA $08
07:E9D9  16  16   CLC
07:E9DA  16  16   ADC #$0016
07:E9DD  16  16   STA $0008,X       ; Set integer Y to body Y +22.
07:E9E0  16  16   PHD
07:E9E1  16  16   TXA
07:E9E2  16  16   TCD               ; Install the child direct page for initialization.
07:E9E3  16  16   SEP #$30
07:E9E5   8   8   LDA #$00
07:E9E7   8   8   JSL $04B967       ; Initialize selector zero.
07:E9EB   8   8   PLD               ; Restore the parent direct page. No ongoing link is installed.
07:E9EC   8   8   SEP #$10          ; Restore byte indexes, also on failure.
07:E9EE   8   8   RTS
```

### 02:D859

Search the separate effect pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Accept a free word at slot offset zero.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Stride $20 gives 40 records before $1D18.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Continue below the exclusive limit.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return nonzero on exhaustion.
02:D872   8  16   RTL
```

### 02:D8C1

Effect allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Restore byte A and set Z. X remains the slot address and Y still holds the effect offset.
02:D8C3   8  16   RTL
```

### 02:E13F

Choose the direction facing the player.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Compute player X minus body X as a wrapped word.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; Zero faces right along with positive differences.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; Negative difference clears facing bit 6.
02:E150   8   8   BRA $02:E156      ; Restore caller status.
```

### 02:E152

Set right-facing bit.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set bit 6 without replacing other flags.
02:E156   8   8   PLP               ; Restore saved processor status.
```

### 02:E157

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; Both reviewed Walk Blaster callers use byte A and indexes.
```

## Sources

- `docs/enemies/native/review/X3-WalkBlaster.md`
- `docs/enemies/native/projectile-source.json`
- `docs/enemies/native/conversion-progress.json`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/WalkBlaster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/WalkBlasterShot.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp.Tests/X3WalkBlasterReviewTests.cs`

## Open questions

- WalkBlasterShot.OnPreThink and X3WalkBlasterReviewTests use remaining-count masks and expect only moves 68, 72, 76, 80 and 88 after contact. The CPU comparison uses A. For an uninterrupted shot with Y high zero it requests 65..95 inclusive. For Y high one it requests even moves 66..94. Check A at $3A:FA26, the queue count and actual video separately before changing visible timing.
- A full list at $02:D6BE or $02:D6D3 prevents enqueue without clearing +$0E. Only the window rejection here guarantees the early-exit test sees zero. No stage trace established list saturation.
- WalkBlaster.OnPostSpawn subtracts ten from the entire ordinate. The original low-byte store wraps within the same page for initial integer Y low 0..9, a potential 256-pixel difference. Whether a real placement reaches that edge is unknown.
- The project roster and event metadata establish the mapping. No stage spawn, live $0A0D equivalence, special hit routine, alternate pool pass, rendering, or frame parity was validated. Normal absolute table references assume DBR $06.
