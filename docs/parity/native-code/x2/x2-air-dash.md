# X2 — Air dash admission, release and the grounded recovery fork

X2 USA, local SHA-1 637079014421563283cded6aeaa0604597b2e33c. The command and button routes share the boots, state, air speed and two-point probe gates. Origin changes the held-input test. A blocked side or lost input ends $54 before the step. Timer underflow ends it after step 17. Every exit uses +$5E bit $04 to choose $20 on support or $56 in air. State $56 waits until its first dispatch to clear velocity. It integrates at most seven gravity steps before entering $08. For XSharp, keep stored velocity, displacement and the recovery request distinct, and check support when routing the transition. The local horizontal and release fixtures exercise the airborne route. Static review only.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Even byte offset into the primary player-state word table. $06 and $08 are candidates for $54. Exit selects $20 or $56, and $56 requests $08. | `08:962F`, `08:BB6C`, `08:C664` |
| Player direct page | +$03 | 1 | Entry substate cleared by the state writer. Dash and both recovery handlers advance it from zero to one. Fall advances it to two. | `08:C666`, `08:9D04`, `08:9D08`, `08:9D89`, `08:9DD6`, `08:98A2`, `08:98AD` |
| Player direct page | +$04 | 3 | X coordinate in 1/256 pixel units, fraction first. The first byte also acts as a memory mask for BIT $04 at $9D47. | `08:9D47`, `00:D9EA`, `00:D9F6`, `00:D9FE`, `00:D9B6`, `00:D9C3` |
| Player direct page | +$07 | 3 | Y coordinate in 1/256 pixel units, increasing downward. The recovery integrator subtracts signed native VY. | `00:D9CC`, `00:D9DF` |
| Player direct page | +$0F | 1 | Animation flags. Bit $40 enables the conditional auxiliary request after a nonterminal dash step. | `08:9D77` |
| Player direct page | +$11 | 1 | Bit $40 signs the front probe offset before the command route refreshes facing at +$69. | `08:D614` |
| Player direct page | +$1A | 2 | Signed horizontal velocity in subpixels per update. The sign follows +$69 bit $40. The air recovery request retains it until entry. | `08:9D37`, `00:D9E8`, `08:9DDF`, `00:D936`, `08:BE8C` |
| Player direct page | +$1C | 2 | Signed vertical velocity, positive upward. Dash entry writes only the high byte. Recovery clears the word, then subtracts $40 each integrated update. | `08:9D0C`, `08:9DE1`, `00:D928`, `00:D9CA`, `08:BE91` |
| Player direct page | +$1E | 1 | Downward acceleration magnitude in subpixels per update squared, $40 in airborne recovery. | `08:9DE9`, `00:D91D`, `08:BE98` |
| Player direct page | +$1F | 1 | Horizontal velocity subtraction magnitude in the selected integrator. Cleared on airborne recovery entry. | `08:9DE5`, `00:D92B` |
| Player direct page | +$20 | 2 | Shape offset consumed as a 16-bit X index for DB-relative probe reads. Dash selects $B045 and both recovery handlers select $A153. | `08:D60E`, `08:D636`, `08:9D3C`, `08:9D93`, `08:9DDD` |
| Player direct page | +$29 | 1 | Horizontal probe offset. Byte 5 plus the signed quantity derived from byte 7 plus one. | `08:D61E` |
| Player direct page | +$2A | 1 | Vertical probe offset formed from shape bytes 6, 8 and 9 in opposite combinations. | `08:D62B`, `08:D643` |
| Player direct page | +$2F | 1 | Cleared conditionally during dash and on ground timeout, set to $08 on the fall request. Other uses are outside this trace. | `08:9D4B`, `08:B9B8`, `08:BA2E` |
| Player direct page | +$31 | 2 | Entry word $9609 for state $54. Its consumer is not traced here. | `08:9D41` |
| Player direct page | +$36 | 1 | Held action byte. Bit $80 is Dash for the button path. | `08:C30A` |
| Player direct page | +$37 | 1 | Held directional bits, Right $01 and Left $02. Either ends recovery. The command continuation tests the forward bit while button continuation vetoes the opposite bit. | `08:B96A`, `08:C2F9`, `08:C304`, `08:9DC4`, `08:9E13` |
| Player direct page | +$3A | 1 | Fresh action byte. Bit $80 requests a button dash. | `08:BB92` |
| Player direct page | +$3B | 1 | Fresh inputs. Right $01 and Left $02 feed the command parser, Shot $40 feeds the dash helpers and Jump $80 can interrupt ground recovery. | `08:BAF5`, `08:BB08`, `08:9D51`, `08:9DFB`, `08:9DBB` |
| Player direct page | +$4E | 1 | Recovery counter for both paths. Loaded with eight and decremented before input checks. | `08:9D99`, `08:9DB2`, `08:9DED`, `08:9E06` |
| Player direct page | +$4F | 1 | Cleared on either airborne exit and on ground timeout. The wider purpose is unresolved. | `08:9DB6`, `08:9E0A` |
| Player direct page | +$51 | 1 | Command window in admitted parser updates. The first edge loads twelve. The repeated edge is evaluated before decrement. | `08:BB03`, `08:BB42` |
| Player direct page | +$52 | 1 | Horizontal dash movement timer. Only successful steps decrement it. Signed underflow from $00 to $FF ends the dash. | `08:9D27`, `08:9D73` |
| Player direct page | +$53 | 1 | First fresh direction mask retained for the repeat test. | `08:BAFB`, `08:BB06` |
| Player direct page | +$54 | 1 | Command parser offset $00 or $02, independent of the primary state value $54. | `08:BAEC`, `08:BAFF`, `08:BB46` |
| Player direct page | +$55 | 1 | Separate byte initialized to $10 on entry. Ground timeout or steering clears it. Motion decrements +$52 instead. | `08:9D23`, `08:B9B6`, `08:B9C1` |
| Player direct page | +$56 | 1 | Independent wall buffer seeded with ten on qualifying command and button requests. | `08:BB22`, `08:BBB6` |
| Player direct page | +$59 | 1 | A nonzero pending action invokes the shot helper even without a fresh Shot edge. | `08:9D4D`, `08:9DA3`, `08:9DF7` |
| Player direct page | +$5C | 2 | Air speed magnitude. Exactly $0375 rejects a new air dash. Ground recovery restores $0178. The airborne recovery entry does not reset it. | `08:BB7B`, `08:9D2E`, `08:C66E` |
| Player direct page | +$5E | 1 | Contact flags. $01 right and $02 left block horizontal steps when facing that side. $04 selects ground recovery at the common exit. | `08:9D45`, `08:9D64`, `08:BA7B` |
| Player direct page | +$69 | 1 | Facing bit $40, set for right. A 16-bit BIT at +$68 reads this bit into V. | `08:B970`, `08:B979`, `08:9D30`, `08:9D5E`, `08:C2F3`, `08:C2FE`, `08:BE84` |
| Player direct page | +$6F | 1 | Additive selector offset for dash, recovery and ordinary fall animation entry. The special fall route uses fixed $4F. | `08:9D1C`, `08:9D9E`, `08:9DF2`, `08:98C8` |
| Player direct page | +$7E | 1 | Bit $40 tracks the origin of a dash. Clear for a directional command and set for the button route. | `08:BB3D`, `08:BBCB`, `08:C2ED` |
| Player direct page | +$87 | 1 | Bit $04 carries the airborne recovery exit into fall entry, where it suppresses default velocity setup and is consumed. | `08:9E0E`, `08:98B1`, `08:98BC` |
| Player direct page | +$A3 | 1 | Pending state override tested before dispatch. Bit 7 marks a pending request and the lower seven bits supply the state. | `08:9611`, `08:961A`, `08:962D` |
| Absolute, current data bank | $1FD0 | 1 | Equipment. Bit $08 is the boots requirement for airborne admission. | `08:BB65` |
| Absolute, current data bank | $1F36 | 1 | A nonzero control lock bypasses both dash input paths. | `08:BAE7`, `08:BB8D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:963C` | `A2 98` | `08` | `08:98A2` | `08:9631` | Fall after airborne recovery, state $08. |
| `08:9654` | `85 9D` | `08` | `08:9D85` | `08:9631` | Ground recovery, state $20. |
| `08:9688` | `04 9D` | `08` | `08:9D04` | `08:9631` | Horizontal air dash, state $54. |
| `08:968A` | `D2 9D` | `08` | `08:9DD2` | `08:9631` | Airborne recovery, state $56. |
| `08:BAF1` | `F5 BA` | `08` | `08:BAF5` | `08:BAEE` | Offset $00 records the first direction. |
| `08:BAF3` | `06 BB` | `08` | `08:BB06` | `08:BAEE` | Offset $02 waits for the matching edge. |
| `08:98A7` | `AB 98` | `08` | `08:98AB` | `08:98A4` | Substate $00 initializes fall. |
| `08:98A9` | `CD 98` | `08` | `08:98CD` | `08:98A4` | Substate $02 resumes the fall body. |
| `08:9603` | `D1 BB` | `08` | `08:BBD1` | `08:9602` | The buster handler is called before dash admission. |
| `08:9609` | `E7 BA` | `08` | `08:BAE7` | `08:9608` | Command parser before the button parser. |
| `08:960C` | `8D BB` | `08` | `08:BB8D` | `08:960B` | Fresh Dash button parser. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | A queued state can overwrite the earlier candidate. |
| `08:BB34` | `65 BB` | `08` | `08:BB65` | `08:BB33` | Command admission calls the shared airborne gate. |
| `08:BB39` | `6A B9` | `08` | `08:B96A` | `08:BB38` | The command route updates facing after clearance. |
| `08:BB40` | `6B BA` | `08` | `08:BA6B` | `08:BB3F` | Command entry to state $54. |
| `08:BBC5` | `65 BB` | `08` | `08:BB65` | `08:BBC4` | Physical Dash uses the same gate. |
| `08:BBCE` | `6B BA` | `08` | `08:BA6B` | `08:BBCD` | Button entry to state $54. |
| `08:BB85` | `0C D6 08` | encoded | `08:D60C` | `08:BB84` | Airborne clearance probe. |
| `08:D62E` | `60 CB` | `08` | `08:CB60` | `08:D62D` | First sample at the computed offsets. |
| `08:D646` | `60 CB` | `08` | `08:CB60` | `08:D645` | Second sample only when the first passes. |
| `08:BA70` | `64 C6` | `08` | `08:C664` | `08:BA6F` | Write $54 and clear the substate. |
| `08:9D5A` | `E7 B6` | `08` | `08:B6E7` | `08:9D59` | Dash shot handler. |
| `08:9D69` | `ED C2` | `08` | `08:C2ED` | `08:9D68` | Select the continuation test by origin. |
| `08:9D6E` | `79 BA` | `08` | `08:BA79` | `08:9D6D` | Shared release, blockage and timeout target. |
| `08:9D71` | `10 C6` | `08` | `08:C610` | `08:9D70` | Move X before the decrement. |
| `08:C611` | `E3 D9 00` | encoded | `00:D9E3` | `08:C610` | Three-byte X update without a Y step. |
| `08:BA77` | `64 C6` | `08` | `08:C664` | `08:BA76` | Request ground recovery $20. |
| `08:BA84` | `64 C6` | `08` | `08:C664` | `08:BA83` | Request air recovery $56. |
| `08:9D8C` | `69 C6` | `08` | `08:C669` | `08:9D8B` | Ground-only air-speed restoration. |
| `08:9DB9` | `B4 B9` | `08` | `08:B9B4` | `08:9DB8` | Timeout to idle. |
| `08:9DC2` | `C8 B9` | `08` | `08:B9C8` | `08:9DC1` | Ground jump path. |
| `08:9DCB` | `BF B9` | `08` | `08:B9BF` | `08:9DCA` | Ground horizontal-input path. |
| `08:9E04` | `9A B7` | `08` | `08:B79A` | `08:9E03` | Recovery shot handler. |
| `08:9E11` | `25 BA` | `08` | `08:BA25` | `08:9E10` | Both airborne exits request fall. |
| `08:9E1A` | `1A C6` | `08` | `08:C61A` | `08:9E19` | Integrate on nonterminal recovery updates. |
| `08:C61B` | `19 D9 00` | encoded | `00:D919` | `08:C61A` | Subtract acceleration and apply both velocities. |
| `08:BA2A` | `64 C6` | `08` | `08:C664` | `08:BA29` | Request fall $08. |
| `08:98B6` | `74 BE` | `08` | `08:BE74` | `08:98B5` | Ordinary fall velocity reload skipped by recovery. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9602

Input order and state dispatch. Byte immediates at $961C and $9625, byte state and substate at +$02 and +$03, and SEP #$30 in the request paths establish M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
08:9602   8   8   JSR $BBD1         ; Run the buster handler before either dash parser and movement dispatch.
08:9605   8   8   JSR $C520         ; Intervening call. Its other effects are outside this review.
08:9608   8   8   JSR $BAE7         ; Check the double-tap route first.
08:960B   8   8   JSR $BB8D         ; Check the fresh Dash button next, reading the then-current state.
08:960E   8   8   JSR $BFAD         ; A further handler still runs before state dispatch.
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; No pending high bit goes straight to dispatch.
08:9615   8   8   JSR $B99E         ; Gate a queued override using the current player state.
08:9618   8   8   BEQ $08:962F      ; A zero return bypasses the override.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F
08:961E   8   8   JSR $C664         ; Install the pending low seven bits as a state and clear its substate.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; Skip the substate override unless +$A5 has bit 7 set.
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5           ; Consume the substate override flag.
08:9629   8   8   LDA $A6
08:962B   8   8   STA $03           ; Copy the requested substate from +$A6.
08:962D   8   8   STZ $A3           ; Clear the consumed pending request.
08:962F   8   8   LDX $02           ; Read an even byte offset directly, with no shift or local bounds check.
08:9631   8   8   JMP ($9634,X)     ; The program bank supplies the bank byte for each little-endian word at $08:9634 + X.
```

### 08:BAE7

Command parser dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:BAE7   8   8   LDA $1F36
08:BAEA   8   8   BNE $08:BA8D      ; An input lock exits to the RTS at $BA8D.
08:BAEC   8   8   LDX $54           ; Read parser offset $00 or $02.
08:BAEE   8   8   JMP ($BAF1,X)     ; Index two bank-$08 words by the raw parser byte.
```

### 08:BAF5

Record the first horizontal edge.

```asm
; Source    M   X   Instruction       Interpretation
08:BAF5   8   8   LDA $3B
08:BAF7   8   8   AND #$03          ; Only fresh Right ($01) and Left ($02) survive.
08:BAF9   8   8   BEQ $08:BB05      ; Ignore updates with neither edge.
08:BAFB   8   8   STA $53           ; Record the direction mask.
08:BAFD   8   8   LDA #$02
08:BAFF   8   8   STA $54           ; Switch the parser to the waiting entry.
08:BB01   8   8   LDA #$0C
08:BB03   8   8   STA $51           ; Start a twelve-update window.
08:BB05   8   8   RTS
```

### 08:BB06

Check for a repeated direction before reducing the window.

```asm
; Source    M   X   Instruction       Interpretation
08:BB06   8   8   LDA $53
08:BB08   8   8   BIT $3B           ; Any intersection with the saved mask counts as a repeated edge.
08:BB0A   8   8   BEQ $08:BB42      ; No repeat advances the timeout.
08:BB0C   8   8   LDA $02
08:BB0E   8   8   CMP #$02
08:BB10   8   8   BEQ $08:BB16      ; Walking and falling run the additional wall check.
08:BB12   8   8   CMP #$08
08:BB14   8   8   BNE $08:BB24      ; Other states proceed to ground admission.
08:BB16   8   8   LDA $2C
08:BB18   8   8   BMI $08:BB20      ; A negative +$2C bypasses the wall helper and loads the kick buffer.
08:BB1A   8   8   JSL $08D673       ; Check for a wall before attempting the dash.
08:BB1E   8   8   BCC $08:BB24      ; Clear carry skips the buffer write.
08:BB20   8   8   LDA #$0A
08:BB22   8   8   STA $56           ; Load ten updates into the separate wall buffer.
08:BB24   8   8   JSR $BB49         ; Ground admission runs first.
08:BB27   8   8   BNE $08:BB33      ; Any rejection proceeds to the airborne gate.
08:BB29   8   8   JSR $B96A         ; Choose facing from held directions.
08:BB2C   8   8   LDA #$40
08:BB2E   8   8   TRB $7E           ; Clear the button-origin bit for a command dash.
08:BB30   8   8   JMP $BA64         ; Request a ground dash.
```

### 08:BB33

Accepted airborne command.

```asm
; Source    M   X   Instruction       Interpretation
08:BB33   8   8   JSR $BB65         ; Apply the same airborne gate as button admission.
08:BB36   8   8   BNE $08:BB42      ; Rejection consumes one parser tick.
08:BB38   8   8   JSR $B96A         ; Update facing after the geometry query.
08:BB3B   8   8   LDA #$40
08:BB3D   8   8   TRB $7E           ; Clear bit $40, making held forward the continuation condition.
08:BB3F   8   8   JMP $BA6B         ; Request $54 without reducing the parser window.
```

### 08:BB42

Command timeout.

```asm
; Source    M   X   Instruction       Interpretation
08:BB42   8   8   DEC $51           ; Decrement only on a missed or rejected request.
08:BB44   8   8   BNE $08:BB48      ; Stay armed while time remains.
08:BB46   8   8   STZ $54           ; Reset the parser to entry $00.
08:BB48   8   8   RTS
```

### 08:BB49

Ground gate only accepts states $00, $02, $04 and $0A for probing.

```asm
; Source    M   X   Instruction       Interpretation
08:BB49   8   8   LDA $02
08:BB4B   8   8   BEQ $08:BB5C      ; Idle reaches the probe.
08:BB4D   8   8   CMP #$02
08:BB4F   8   8   BEQ $08:BB5C      ; State $02 also reaches the probe.
08:BB51   8   8   CMP #$04
08:BB53   8   8   BEQ $08:BB5C      ; State $04 also reaches the probe.
08:BB55   8   8   CMP #$0A
08:BB57   8   8   BEQ $08:BB5C      ; State $0A is the last accepted case.
08:BB59   8   8   LDA #$01          ; Other states, including $06 and $08, return nonzero.
08:BB5B   8   8   RTS
```

### 08:BB5C

Ground probe result.

```asm
; Source    M   X   Instruction       Interpretation
08:BB5C   8   8   JSL $08D60C       ; Use the same obstruction probe as airborne admission.
08:BB60   8   8   BCS $08:BB59      ; Carry set returns failure.
08:BB62   8   8   LDA #$00          ; A zero return authorizes the ground dash.
08:BB64   8   8   RTS
```

### 08:BB65

Shared airborne eligibility.

```asm
; Source    M   X   Instruction       Interpretation
08:BB65   8   8   LDA $1FD0         ; Read the equipment byte.
08:BB68   8   8   BIT #$08
08:BB6A   8   8   BEQ $08:BB76      ; Boots bit $08 is mandatory.
08:BB6C   8   8   LDA $02
08:BB6E   8   8   CMP #$06
08:BB70   8   8   BEQ $08:BB79      ; Jump $06 qualifies.
08:BB72   8   8   CMP #$08
08:BB74   8   8   BEQ $08:BB79      ; Fall $08 qualifies.
08:BB76   8   8   LDA #$01          ; Reject with A=1 and Z clear.
08:BB78   8   8   RTS               ; The button parser also branches directly to this return.
```

### 08:BB79

Check the stored air speed and probe clearance.

```asm
; Source    M   X   Instruction       Interpretation
08:BB79   8   8   REP #$20          ; Widen A for the whole speed word.
08:BB7B  16   8   LDA $5C
08:BB7D  16   8   CMP #$0375        ; Compare +$5C, independent of the sign or current value of +$1A.
08:BB80  16   8   SEP #$20
08:BB82   8   8   BEQ $08:BB76      ; Reject exactly $0375. SEP restored byte width while preserving Z.
08:BB84   8   8   JSL $08D60C       ; Probe the current shape before the command route updates +$69.
08:BB88   8   8   BCS $08:BB76      ; Either sample at or above the unsigned threshold rejects.
08:BB8A   8   8   LDA #$00          ; A=0 authorizes the air dash.
08:BB8C   8   8   RTS
```

### 08:BB8D

Fresh button path and wall buffer.

```asm
; Source    M   X   Instruction       Interpretation
08:BB8D   8   8   LDA $1F36
08:BB90   8   8   BNE $08:BB8C      ; Input lock exits via the preceding RTS.
08:BB92   8   8   LDA $3A
08:BB94   8   8   BIT #$80
08:BB96   8   8   BEQ $08:BB8C      ; A fresh +$3A bit $80 is required.
08:BB98   8   8   LDA $02
08:BB9A   8   8   CMP #$02
08:BB9C   8   8   BEQ $08:BBAA      ; State $02 checks the wall buffer.
08:BB9E   8   8   CMP #$08
08:BBA0   8   8   BEQ $08:BBAA      ; State $08 checks it too.
08:BBA2   8   8   CMP #$10
08:BBA4   8   8   BEQ $08:BBAA      ; State $10 checks it too.
08:BBA6   8   8   CMP #$12
08:BBA8   8   8   BNE $08:BBB8      ; Skip the check outside $02, $08, $10 and $12.
08:BBAA   8   8   LDA $2C
08:BBAC   8   8   BMI $08:BBB4      ; Negative +$2C arms the buffer directly.
08:BBAE   8   8   JSL $08D673       ; Otherwise test for a wall.
08:BBB2   8   8   BCC $08:BBB8      ; Clear carry skips buffering.
08:BBB4   8   8   LDA #$0A
08:BBB6   8   8   STA $56           ; Arm the independent ten-update wall buffer.
08:BBB8   8   8   JSR $BB49         ; Try ground admission first.
08:BBBB   8   8   BNE $08:BBC4      ; A nonzero return permits the airborne test.
08:BBBD   8   8   LDA #$40
08:BBBF   8   8   TSB $7E           ; Set the button-origin bit for the ground route.
08:BBC1   8   8   JMP $BA64         ; Request ground dash.
```

### 08:BBC4

Accepted airborne button.

```asm
; Source    M   X   Instruction       Interpretation
08:BBC4   8   8   JSR $BB65         ; Boots, $06/$08, air-speed and geometry gate.
08:BBC7   8   8   BNE $08:BB8C      ; A rejected button request returns immediately.
08:BBC9   8   8   LDA #$40
08:BBCB   8   8   TSB $7E           ; Set +$7E bit $40. This path skips the command facing helper.
08:BBCD   8   8   JMP $BA6B         ; Both origins install state $54.
```

### 08:B96A

Command facing, Left wins when both are held.

```asm
; Source    M   X   Instruction       Interpretation
08:B96A   8   8   LDA $37
08:B96C   8   8   BIT #$02          ; Check held Left first.
08:B96E   8   8   BEQ $08:B973      ; Only its absence permits the Right check.
08:B970   8   8   STZ $69           ; Zero means facing left.
08:B972   8   8   RTS
```

### 08:B973

Command facing, Right or neither.

```asm
; Source    M   X   Instruction       Interpretation
08:B973   8   8   BIT #$01
08:B975   8   8   BEQ $08:B97B      ; Neither held preserves facing.
08:B977   8   8   LDA #$40
08:B979   8   8   STA $69           ; Set facing bit $40 for Right.
08:B97B   8   8   RTS
```

### 08:D60C

Two-point obstruction test. REP #$11 clears carry and widens X only. Offsets in this probe are byte arithmetic, with shape reads through DB:X.

```asm
; Source    M   X   Instruction       Interpretation
08:D60C   8   8   REP #$11
08:D60E   8  16   LDX $20           ; Load the current shape offset from the player before the dash changes it.
08:D610   8  16   LDA $0007,X       ; Read shape byte 7 and add one.
08:D613   8  16   INC A
08:D614   8  16   BIT $11
08:D616   8  16   BVS $08:D61B      ; When +$11 bit $40 is set keep the positive offset, otherwise negate it.
08:D618   8  16   EOR #$FF
08:D61A   8  16   INC A
08:D61B   8  16   ADC $0005,X       ; Add shape byte 5 with the carry cleared by REP.
08:D61E   8  16   STA $29           ; Keep the horizontal probe coordinate in +$29.
08:D620   8  16   LDA $0006,X
08:D623   8  16   CLC
08:D624   8  16   ADC $0008,X
08:D627   8  16   SEC
08:D628   8  16   SBC $0009,X
08:D62B   8  16   STA $2A           ; First vertical offset is shape[6] + shape[8] - shape[9] modulo 256.
08:D62D   8  16   JSR $CB60         ; Query the first sample.
08:D630   8  16   AND #$3F          ; Strip the top two result bits.
08:D632   8  16   CMP #$33
08:D634   8  16   BCS $08:D64E      ; A masked value of $33 through $3F exits immediately with carry set.
08:D636   8  16   LDX $20           ; Reload the active shape offset for the second sample.
08:D638   8  16   LDA $0006,X
08:D63B   8  16   SEC
08:D63C   8  16   SBC $0008,X
08:D63F   8  16   CLC
08:D640   8  16   ADC $0009,X
08:D643   8  16   STA $2A           ; Second vertical offset is shape[6] - shape[8] + shape[9] modulo 256.
08:D645   8  16   JSR $CB60         ; Repeat the query at the second vertical coordinate.
08:D648   8  16   AND #$3F
08:D64A   8  16   CMP #$33          ; Compare the second six-bit result with the same threshold.
08:D64C   8  16   BCS $08:D64E      ; The branch target equals fall-through. Carry from CMP is the return value.
08:D64E   8  16   SEP #$10          ; Restore X8 without changing carry.
08:D650   8   8   RTL
```

### 08:BA6B

Install the airborne state.

```asm
; Source    M   X   Instruction       Interpretation
08:BA6B   8   8   SEP #$30          ; Force both registers to byte width.
08:BA6D   8   8   LDA #$54
08:BA6F   8   8   JMP $C664         ; Tail call the shared writer with $54.
```

### 08:C664

Request a state for dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store the state byte.
08:C666   8   8   STZ $03           ; Clear the adjacent substate byte. This writer performs no movement or velocity reset.
08:C668   8   8   RTS
```

### 08:9D04

State $54 initialization. First dispatch falls through to the held-input and collision checks.

```asm
; Source    M   X   Instruction       Interpretation
08:9D04   8   8   LDX $03
08:9D06   8   8   BNE $08:9D45      ; An initialized dash skips the setup writes.
08:9D08   8   8   INC $03           ; Advance the zero entry substate to one.
08:9D0A   8   8   LDA #$FF
08:9D0C   8   8   STA $1D           ; Replace only the high byte of native VY. The low byte survives.
08:9D0E   8   8   STZ $75           ; Clear the byte at +$75. Its broader purpose is unresolved.
08:9D10   8   8   LDA #$0A
08:9D12   8   8   JSL $008549       ; Issue request $0A through the common long call.
08:9D16   8   8   JSR $B97C         ; Run the equipment-dependent setup helper.
08:9D19   8   8   LDA #$13
08:9D1B   8   8   CLC
08:9D1C   8   8   ADC $6F           ; Add the animation offset to base $13.
08:9D1E   8   8   JSR $C65A         ; Apply the entry animation selector.
08:9D21   8   8   LDA #$10
08:9D23   8   8   STA $55           ; Seed +$55 independently of the timer decremented here.
08:9D25   8   8   LDA #$10
08:9D27   8   8   STA $52           ; Seed the movement timer with $10, decimal 16.
08:9D29   8   8   REP #$20          ; Widen A, leaving indexes at eight bits.
08:9D2B  16   8   LDA #$0375
08:9D2E  16   8   STA $5C           ; Store the unsigned air-speed magnitude for admission checks.
08:9D30  16   8   BIT $68           ; BIT on the word at +$68 puts +$69 bit 6 in V.
08:9D32  16   8   BVS $08:9D37      ; Keep positive speed when facing right.
08:9D34  16   8   LDA #$FC8B        ; Otherwise use the signed negative of $0375.
08:9D37  16   8   STA $1A           ; Write signed VX, 885 subpixels per update in the chosen direction.
08:9D39  16   8   LDA #$B045
08:9D3C  16   8   STA $20           ; Install shape offset $B045.
08:9D3E  16   8   LDA #$9609
08:9D41  16   8   STA $31           ; Store the separate word $9609 at +$31. No bank is inferred.
08:9D43  16   8   SEP #$20          ; Restore byte accumulator for the shared body.
```

### 08:9D45

Admission to the current horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
08:9D45   8   8   LDA $5E
08:9D47   8   8   BIT $04           ; BIT $04 reads the direct-page byte at +$04. This is a memory mask, distinct from the immediate #$04 used by the later exit fork.
08:9D49   8   8   BEQ $08:9D4D      ; Skip clearing +$2F if (+$5E AND +$04) is zero.
08:9D4B   8   8   STZ $2F           ; Clear +$2F on an intersection.
08:9D4D   8   8   LDA $59
08:9D4F   8   8   BNE $08:9D57      ; A pending +$59 request takes the shot helper.
08:9D51   8   8   LDA $3B
08:9D53   8   8   BIT #$40
08:9D55   8   8   BEQ $08:9D5C      ; Otherwise skip the helper if fresh Shot is absent.
08:9D57   8   8   LDA #$13
08:9D59   8   8   JSR $B6E7         ; Handle the shot using animation base $13 before motion.
08:9D5C   8   8   LDA #$01
08:9D5E   8   8   BIT $69
08:9D60   8   8   BVS $08:9D64      ; Right uses contact mask $01, left uses $02.
08:9D62   8   8   LDA #$02
08:9D64   8   8   BIT $5E
08:9D66   8   8   BNE $08:9D6D      ; A facing-side contact exits without the held-input test, motion or timer decrement.
08:9D68   8   8   JSR $C2ED         ; Return continuation in Z using the command or button rule.
08:9D6B   8   8   BNE $08:9D70      ; Z clear authorizes a movement update.
08:9D6D   8   8   JMP $BA79         ; Release, obstruction and signed timeout share the support fork.
```

### 08:9D70

Successful horizontal step and timeout.

```asm
; Source    M   X   Instruction       Interpretation
08:9D70   8   8   JSR $C610         ; Integrate only the horizontal position.
08:9D73   8   8   DEC $52           ; Decrement after displacement. Zero still permits one more step.
08:9D75   8   8   BMI $08:9D6D      ; The $00 to $FF change requests recovery after the seventeenth step.
08:9D77   8   8   BIT $0F
08:9D79   8   8   BVC $08:9D80      ; Skip the secondary request if animation bit $40 is clear.
08:9D7B   8   8   LDA #$02
08:9D7D   8   8   JSR $C232         ; Request the auxiliary effect with A=$02 only while the dash continues.
08:9D80   8   8   LDA #$5C
08:9D82   8   8   JMP $B930         ; Continue via the animation tail with selector $5C.
```

### 08:C2ED

Command-origin continuation returns BIT flags to the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:C2ED   8   8   BIT $7E
08:C2EF   8   8   BVS $08:C2FC      ; If +$7E bit 6 is set use the button route instead.
08:C2F1   8   8   LDA #$01
08:C2F3   8   8   BIT $69
08:C2F5   8   8   BVS $08:C2F9      ; Right selects $01. Left selects $02.
08:C2F7   8   8   LDA #$02
08:C2F9   8   8   BIT $37           ; Return Z clear only with the forward direction held. This path does not read Dash or reject the opposite bit separately.
08:C2FB   8   8   RTS
```

### 08:C2FC

Button-origin continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:C2FC   8   8   LDA #$02
08:C2FE   8   8   BIT $69
08:C300   8   8   BVS $08:C304      ; Facing right tests Left ($02). Facing left tests Right ($01).
08:C302   8   8   LDA #$01
08:C304   8   8   BIT $37
08:C306   8   8   BNE $08:C30D      ; An opposite input forces failure even when Dash is held.
08:C308   8   8   LDA #$80
08:C30A   8   8   BIT $36           ; Otherwise return Z clear only for held Dash, +$36 bit 7.
08:C30C   8   8   RTS
```

### 08:C30D

Opposite direction veto.

```asm
; Source    M   X   Instruction       Interpretation
08:C30D   8   8   LDA #$00          ; Force Z set for the branch at $9D6B.
08:C30F   8   8   RTS
```

### 08:C610

Horizontal movement call.

```asm
; Source    M   X   Instruction       Interpretation
08:C610   8   8   JSL $00D9E3       ; Long call to the X-only integrator with status saved there.
08:C614   8   8   RTS
```

### 00:D9E3

Add VX to the low word of a three-byte X coordinate.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP               ; Save the caller status, M8/X8 on this path.
00:D9E4   8   8   REP #$21          ; Enter A16 with carry cleared.
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A
00:D9EA  16   8   STA $04           ; Store fraction and integer low byte together. Preserve carry for the high byte.
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B
00:D9F0   8   8   BMI $00:D9FA      ; Negative VX requires a sign-extension byte of $FF.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; Add the low-word carry to the high coordinate byte.
00:D9F6   8   8   STA $06           ; Store the high byte for nonnegative VX.
00:D9F8   8   8   PLP               ; Restore the status saved on entry.
```

### 00:D9F9

Nonnegative VX return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; Return to $08:C614 with caller M8/X8.
```

### 00:D9FA

Negative VX high byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Add the carry and $FF to sign-extend negative VX.
00:D9FE   8   8   STA $06           ; Store the high coordinate byte.
00:DA00   8   8   PLP               ; Restore entry status.
```

### 00:DA01

Negative VX return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; Return with caller M8/X8.
```

### 08:BA79

Choose recovery using the support bit on every exit from state $54.

```asm
; Source    M   X   Instruction       Interpretation
08:BA79   8   8   SEP #$30
08:BA7B   8   8   LDA $5E           ; Read the contact byte again at the common exit.
08:BA7D   8   8   BIT #$04          ; Test literal mask $04 for support.
08:BA7F   8   8   BNE $08:BA72      ; Support redirects the dash exit to ground recovery.
08:BA81   8   8   LDA #$56
08:BA83   8   8   JMP $C664         ; Without support, install $56 and clear its substate. Velocity is still retained here.
```

### 08:BA72

Grounded recovery request.

```asm
; Source    M   X   Instruction       Interpretation
08:BA72   8   8   SEP #$30
08:BA74   8   8   LDA #$20
08:BA76   8   8   JMP $C664         ; Install $20 with substate zero through the same writer.
```

### 08:9D85

Ground recovery entry and expiry.

```asm
; Source    M   X   Instruction       Interpretation
08:9D85   8   8   LDX $03
08:9D87   8   8   BNE $08:9DA3      ; Initialized ground recovery skips the speed reset.
08:9D89   8   8   INC $03           ; Mark the first $20 dispatch complete.
08:9D8B   8   8   JSR $C669         ; Reset +$5C to $0178 on the ground route.
08:9D8E   8   8   REP #$20
08:9D90  16   8   LDA #$A153
08:9D93  16   8   STA $20           ; Select the same $A153 shape as airborne recovery.
08:9D95  16   8   SEP #$20
08:9D97   8   8   LDA #$08
08:9D99   8   8   STA $4E           ; Load the eight-update recovery timer.
08:9D9B   8   8   LDA #$17
08:9D9D   8   8   CLC
08:9D9E   8   8   ADC $6F
08:9DA0   8   8   JSR $C65A         ; Apply animation base $17 plus +$6F.
08:9DA3   8   8   LDA $59
08:9DA5   8   8   BNE $08:9DAD      ; A pending shot invokes the common recovery shot helper.
08:9DA7   8   8   LDA $3B
08:9DA9   8   8   BIT #$40
08:9DAB   8   8   BEQ $08:9DB2      ; Skip that helper without a fresh or pending request.
08:9DAD   8   8   LDA #$17
08:9DAF   8   8   JSR $B79A         ; Handle recovery shooting using base $17.
08:9DB2   8   8   DEC $4E           ; Decrement before fresh Jump or held direction is examined.
08:9DB4   8   8   BNE $08:9DBB      ; Only a nonexpired recovery accepts input here.
08:9DB6   8   8   STZ $4F           ; Clear +$4F on timeout.
08:9DB8   8   8   JMP $B9B4         ; Select idle through $B9B4.
```

### 08:9DBB

Ground recovery jump priority.

```asm
; Source    M   X   Instruction       Interpretation
08:9DBB   8   8   LDA $3B
08:9DBD   8   8   BIT #$80
08:9DBF   8   8   BEQ $08:9DC4      ; No fresh Jump leaves the horizontal test available.
08:9DC1   8   8   JMP $B9C8         ; A fresh Jump takes the jump path before the held-direction test.
```

### 08:9DC4

Ground recovery horizontal check.

```asm
; Source    M   X   Instruction       Interpretation
08:9DC4   8   8   LDA $37
08:9DC6   8   8   BIT #$03
08:9DC8   8   8   BEQ $08:9DCD      ; No horizontal input continues the recovery pose.
08:9DCA   8   8   JMP $B9BF         ; Left or Right routes to the state $04 writer.
```

### 08:9DCD

Ground recovery continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:9DCD   8   8   LDA #$50
08:9DCF   8   8   JMP $B957         ; Tail call the recovery animation helper with selector $50.
```

### 08:C669

Ground recovery air-speed reset.

```asm
; Source    M   X   Instruction       Interpretation
08:C669   8   8   REP #$20          ; Widen A for the speed word.
08:C66B  16   8   LDA #$0178
08:C66E  16   8   STA $5C           ; Restore the default $0178 speed, 376 subpixels per update.
08:C670  16   8   SEP #$20          ; Restore A8.
08:C672   8   8   RTS
```

### 08:B9B4

Ground recovery timeout destination.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B4   8   8   SEP #$30
08:B9B6   8   8   STZ $55           ; Clear the separate dash byte.
08:B9B8   8   8   STZ $2F           ; Clear +$2F.
08:B9BA   8   8   STZ $02           ; Install idle $00.
08:B9BC   8   8   STZ $03           ; Reset its substate.
08:B9BE   8   8   RTS
```

### 08:B9BF

Ground recovery directional destination.

```asm
; Source    M   X   Instruction       Interpretation
08:B9BF   8   8   SEP #$30
08:B9C1   8   8   STZ $55           ; Clear the separate dash byte.
08:B9C3   8   8   LDA #$04
08:B9C5   8   8   JMP $C664         ; Request $04 through the shared writer.
```

### 08:9DD2

Airborne recovery initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:9DD2   8   8   LDX $03
08:9DD4   8   8   BNE $08:9DF7      ; Skip this reset after the first recovery dispatch.
08:9DD6   8   8   INC $03           ; Advance +$03 to one.
08:9DD8   8   8   REP #$20          ; Set A16 for three word stores.
08:9DDA  16   8   LDA #$A153
08:9DDD  16   8   STA $20           ; Select shape offset $A153.
08:9DDF  16   8   STZ $1A           ; Clear both bytes of VX.
08:9DE1  16   8   STZ $1C           ; Clear both bytes of VY. The partial entry write no longer matters.
08:9DE3  16   8   SEP #$20          ; Restore A8 for the acceleration and timer bytes.
08:9DE5   8   8   STZ $1F           ; Zero horizontal deceleration.
08:9DE7   8   8   LDA #$40
08:9DE9   8   8   STA $1E           ; Set downward acceleration to $40, 64 subpixels per update squared.
08:9DEB   8   8   LDA #$08
08:9DED   8   8   STA $4E           ; Load eight and immediately run the first timer check.
08:9DEF   8   8   LDA #$17
08:9DF1   8   8   CLC
08:9DF2   8   8   ADC $6F
08:9DF4   8   8   JSR $C65A         ; Apply selector $17 plus the current animation offset.
```

### 08:9DF7

Recovery shooting, timeout and the shared airborne exit.

```asm
; Source    M   X   Instruction       Interpretation
08:9DF7   8   8   LDA $59
08:9DF9   8   8   BNE $08:9E01      ; Pending shot takes the helper.
08:9DFB   8   8   LDA $3B
08:9DFD   8   8   BIT #$40
08:9DFF   8   8   BEQ $08:9E06      ; Otherwise skip it when fresh Shot is absent.
08:9E01   8   8   LDA #$17
08:9E03   8   8   JSR $B79A         ; Handle shooting with base $17 before checking the timer.
08:9E06   8   8   DEC $4E           ; Predecrement the recovery counter.
08:9E08   8   8   BNE $08:9E13      ; Only nonzero remaining time can advance gravity.
08:9E0A   8   8   STZ $4F           ; Clear +$4F for both timeout and steering exits.
08:9E0C   8   8   LDA #$04
08:9E0E   8   8   TSB $87           ; Set bit $04 so the fall entry bypasses default velocity setup.
08:9E10   8   8   JMP $BA25         ; Request fall with no further integration in this handler.
```

### 08:9E13

Steering can end airborne recovery before a gravity step.

```asm
; Source    M   X   Instruction       Interpretation
08:9E13   8   8   LDA $37
08:9E15   8   8   BIT #$03
08:9E17   8   8   BNE $08:9E0A      ; Either direction held goes directly to the fall request.
08:9E19   8   8   JSR $C61A         ; Run the general acceleration and movement routine with VX and horizontal acceleration zero.
08:9E1C   8   8   LDA #$50
08:9E1E   8   8   JMP $B957         ; Tail call the animation handler with selector $50.
```

### 08:C61A

Recovery movement call.

```asm
; Source    M   X   Instruction       Interpretation
08:C61A   8   8   JSL $00D919       ; This helper updates both axes. The recovery entry values suppress X displacement.
08:C61E   8   8   RTS
```

### 00:D919

Update native velocity using byte magnitudes and word arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save M8/X8 before widening A.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Extract just the low byte of the acceleration pair.
00:D922  16   8   SBC $1C           ; Form gravity minus VY, then negate by complement and increment.
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store VY minus gravity. A first recovery step from zero produces $FFC0.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Mask off the adjacent shape byte.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Store VX minus +$1F, zero for a normal recovery.
00:D938  16   8   BRA $00:D9B0      ; Continue into the common integrator with A16 and saved flags still stacked.
```

### 00:D9B0

Integrate the newly stored velocities into two three-byte positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21          ; Clear carry and keep A16.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add native VX to the low X word.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Use $00 for the positive sign extension and $FF for negative.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Commit the high X byte including carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract native VY, so a negative VY increases downward screen Y.
00:D9CC  16   8   STA $07           ; Store the low Y word and retain borrow.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Prepare an absolute scratch byte for the high subtraction.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Negative VY sets the scratch byte to $FF via decrement.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Subtract sign extension and the borrow from the low word.
00:D9DF   8   8   STA $09           ; Store the high Y byte.
00:D9E1   8   8   PLP               ; Restore caller status from $00:D919.
```

### 00:D9E2

Recovery return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return with the original M8/X8 to $08:C61E.
```

### 08:BA25

Fall request from airborne recovery.

```asm
; Source    M   X   Instruction       Interpretation
08:BA25   8   8   SEP #$30
08:BA27   8   8   LDA #$08
08:BA29   8   8   JSR $C664         ; Request $08 and clear the substate.
08:BA2C   8   8   LDA #$08
08:BA2E   8   8   STA $2F           ; Set +$2F to $08 independently of the new state byte.
08:BA30   8   8   RTS
```

### 08:98A2

Fall substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:98A2   8   8   LDX $03           ; Read the substate byte reset by the writer.
08:98A4   8   8   JMP ($98A7,X)     ; Use raw byte offsets $00 and $02 into the bank-$08 word table.
```

### 08:98AB

Fall entry normally loads motion parameters.

```asm
; Source    M   X   Instruction       Interpretation
08:98AB   8   8   LDA #$02
08:98AD   8   8   STA $03           ; Set the subsequent substate to $02.
08:98AF   8   8   LDA #$04
08:98B1   8   8   BIT $87
08:98B3   8   8   BNE $08:98BA      ; A set +$87 bit $04 diverts recovery away from default initialization.
08:98B5   8   8   JSR $BE74         ; The ordinary branch reads new velocities and acceleration.
08:98B8   8   8   BRA $08:98C5      ; Continue with the ordinary fall selector.
```

### 08:98BA

One-shot fall entry after recovery.

```asm
; Source    M   X   Instruction       Interpretation
08:98BA   8   8   LDA #$04
08:98BC   8   8   TRB $87           ; Consume only +$87 bit $04.
08:98BE   8   8   LDA #$4F
08:98C0   8   8   JSR $C65A         ; Request the fixed selector $4F.
08:98C3   8   8   BRA $08:98CD      ; Join the fall body without the normal velocity reload.
```

### 08:98C5

Ordinary fall animation selection.

```asm
; Source    M   X   Instruction       Interpretation
08:98C5   8   8   LDA #$04
08:98C7   8   8   CLC
08:98C8   8   8   ADC $6F           ; Add +$6F to base $04.
08:98CA   8   8   JSR $C65A         ; Request the normal selector and fall through to the same body.
```

### 08:BE74

Velocity setup skipped after airborne recovery. The effective data bank is inherited, so the absolute table operands do not assert a ROM bank.

```asm
; Source    M   X   Instruction       Interpretation
08:BE74   8   8   LDA $02
08:BE76   8   8   STA $0000         ; Save the raw state to absolute scratch.
08:BE79   8   8   ASL A
08:BE7A   8   8   CLC
08:BE7B   8   8   ADC $0000         ; Compute three times the even state offset, giving a six-byte stride.
08:BE7E   8   8   TAX
08:BE7F   8   8   REP #$20
08:BE81  16   8   LDA $AE5D,X       ; Take the horizontal word at DB:$AE5D + X.
08:BE84  16   8   BIT $68
08:BE86  16   8   BVS $08:BE8C      ; Keep positive speed for right-facing motion, otherwise negate.
08:BE88  16   8   EOR #$FFFF
08:BE8B  16   8   INC A
08:BE8C  16   8   STA $1A           ; Reload VX.
08:BE8E  16   8   LDA $AE5F,X
08:BE91  16   8   STA $1C           ; Reload VY from the next word.
08:BE93  16   8   SEP #$20
08:BE95   8   8   LDA $AE61,X
08:BE98   8   8   STA $1E           ; Reload the one-byte gravity value at DB:$AE61 + X.
08:BE9A   8   8   RTS
```

## Sources

- `docs/parity/player-armor-source.json`
- `docs/parity/command-dash/README.md`
- `docs/parity/x2-neon-dash-release.md`
- `XSharp/Engine/Players/ArmorAirDashControl.cs`
- `XSharp.Tests/ArmorAirDashTests.cs`
- `XSharp.Tests/Fixtures/Armor/x2-air-dash.csv`
- `XSharp/Engine/Entities/PlayerArmorDash.cs`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- Supported exit is a potential managed discrepancy. At $08:9D47 the direct-page BIT $04 uses the current X fraction as a dynamic mask on +$5E and controls only the +$2F clear at $08:9D4B. The actual support check is immediate BIT #$04 at $08:BA7D. Release and blockage reach $08:9D6D before motion, timeout after motion at $08:9D75. With support, $08:BA7F branches to $08:BA72 and installs $20/00 instead of $56/00. Ground recovery restores +$5C at $08:9D8B and tests fresh Jump at $08:9DBB before horizontal steering.
- ArmorAirDashControl.cs lines 48-52, 118-125 and 147-153 expose only $56 for X2 horizontal recovery after input loss, side obstruction or timeout. Advance receives no support flag. PlayerArmorDash.cs lines 29-42 reset usage and cancel when Landed is true before calling Advance. Lines 62-73 project accepted updates as FALL. This path has no explicit handoff to POST_DASH.
- Player.cs lines 1946-1952 consume floor contact before UpdateArmorAirDash. OnLanded can choose LAND at lines 1419-1436. The grounded release and side-contact branches at lines 2670-2686 and 2711-2719 require Dashing, defined at line 619 as PRE_DASH or DASH. The air controller uses FALL. Landed at lines 990-991 can depend on deferred contact. The timing of this property relative to native +$5E remains unverified.
- The X2 air dash fixture has 36 rows in $54 and 24 in $56, all with contacts zero, and no $20 rows. A future matched capture should distinguish support alone while still holding forward from support plus release, side contact or timeout. Check the incoming contact byte, displacement, next state and first recovery input. This comparison uses static source and existing fixtures only. No emulator or builds were run.
- The probe offsets and unsigned result threshold are verified. This review does not resolve DB for every shape, the terrain code lookup inside $CB60, the producers of the contact bits, or synchronization of +$11 and +$69.
- The trace ends at the join into the fall body. Weapon-triggered overrides, animation internals, auxiliary effects and other callers can alter the wider update. No claim of complete gameplay parity is made.
