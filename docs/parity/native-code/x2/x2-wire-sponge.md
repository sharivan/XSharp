# X2 — Wire Sponge attack choices and storm timing

Event $23 indexes three nested word tables by byte offset. The combat path decrements boost before dispatch, then resolves contact and weapons. Attack choice carries the distance comparison through the shared random routine, so 96 pixels selects index 17 even on draw zero. A far draw of 15 yields another choice on a later update. A side-bolt call can consume multiple offsets for one projectile. Enumerating fixed body screen X values from 0 to 255 gives three successful side bolts for 64 through 191 and two elsewhere, assuming the storm reset the index to zero and the strike sequence runs to completion. The normal slot path enters with byte registers after $00:D1C7. The absolute ROM data reads assume DBR $06, consistent with the bank setup at $00:8038 and the reviewed X2 US tables. The program bank supplies indirect jump targets.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Wire Sponge direct page | +$0A | 1 | Event id. $23 doubles to byte offset $46 in the bank-zero event table. | `00:D221` |
| Wire Sponge direct page | +$01 | 1 | Body mode byte offset. Values 0, 2 and 4 select entry, combat and defeat. | `04:9A29`, `04:9D49` |
| Wire Sponge direct page | +$02 | 1 | Even byte offset into seven combat action words. A zero draw schedules another chooser visit. | `04:9CBF`, `04:9D32`, `04:9D83`, `04:9DB7`, `04:A663` |
| Wire Sponge direct page | +$03 | 1 | Nested action offset. During charge the six valid offsets run from 0 through $0A in steps of two. | `04:9DB9`, `04:A4F0`, `04:A503`, `04:A565`, `04:A5AE`, `04:A5BD`, `04:A615`, `04:A665` |
| Wire Sponge direct page | +$05 | 2 | Whole-pixel horizontal coordinate. Subtraction is 16-bit before the distance is converted to magnitude. | `00:D213`, `04:9D92`, `04:A98C` |
| Wire Sponge direct page | +$08 | 2 | Whole-pixel vertical coordinate. Storm and side bolt apply different upward offsets. | `00:D217`, `04:A5E4`, `04:A9A2` |
| Wire Sponge direct page | +$0F | 1 | Animation flags, bit 7 for terminal and bit 6 for marker. Terminal takes priority on the flash path. | `04:A56E`, `04:A5B7`, `04:A65F` |
| Wire Sponge direct page | +$20 | 2 | Standing shape offset $C989 written before drawing. It is not the base of the attack table. | `04:9D8B` |
| Wire Sponge direct page | +$26 | 1 | Contact damage switches from 5 to 7 for boost. Expiry checks the old countdown before restoring 5. | `04:9CBD`, `04:A62A` |
| Wire Sponge direct page | +$27 | 1 | Remaining HP in bits 0..6. Below ten arms the charge gate. Zero then selects defeat. | `04:9CFE`, `04:9D0C` |
| Wire Sponge direct page | +$28 | 1 | Weapon receiver row. Set to 9 normally, 5 while flashing and 0 by charge startup. | `04:9CDF`, `04:A507` |
| Wire Sponge direct page | +$33 | 1 | Charge timer starts at 72 and decrements once per four clock phases until 12. A successful storm reuses it as a 20-update strike delay. | `04:A52E`, `04:A544`, `04:A554`, `04:A5F3`, `04:A5FC`, `04:A602`, `04:A9B8` |
| Wire Sponge direct page | +$37 | 1 | Hit countdown checked before choosing the ordinary receiver. Accepted nonlethal damage sets it to 60. | `04:9CD9`, `04:9D14` |
| Wire Sponge direct page | +$39 | 2 | Strike counter storage. The low byte is cleared and compared in byte mode. INC in the offset loop touches both +$39 and +$3A. | `04:A5EF`, `04:A60D`, `04:A983`, `04:A98A` |
| Wire Sponge direct page | +$3D | 1 | Stores the accepted weapon column. The chooser compares the very same byte, increments on an ordinary match and clears on mismatch. | `04:9CF6`, `04:9DC9`, `04:9DD3`, `04:9DD7`, `04:9DD9` |
| Low WRAM | $0000 | 1 | Scratch row base, 0 or $10. The remaining unit in the far-row offset comes from C. | `04:9D8F`, `04:9DA5`, `04:9DB0` |
| Low WRAM | $0962 | 7 | Charge screen request. Includes the timer low byte at $0964 before decrement and a zero byte at $0965. | `04:A9B2`, `04:A9B5`, `04:A9BA`, `04:A9BD`, `04:A9C2`, `04:A9C7`, `04:A9CA` |
| Low WRAM | $09D6 | 2 | Shared random state. The new high byte is the high byte of the tripled old word. Add it to the previous low byte modulo 256 for the returned byte. | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57` |
| Low WRAM | $09DD | 2 | Player whole-pixel X in the distance subtraction. | `04:9D95` |
| WRAM bank $7F | $CD92 | 1 | Active seed count. Equality to 4 rejects action 8. Values greater than 4 do not take this equality branch. | `04:9DBF` |
| WRAM bank $7F | $CD93 | 1 | Cancellation flag cleared before weapon testing and set on weakness recoil. | `04:9CE3`, `04:9D2C` |
| WRAM bank $7F | $CD94 | 1 | Phase in combat. Zero bypasses the charge gate, 1 marks charge, 2 enables countdown and 3 marks eligibility. The chooser tests nonzero rather than just phase 3. | `04:9C94`, `04:9CB7`, `04:9CF8`, `04:9D08`, `04:9D6B`, `04:9D7D`, `04:A624` |
| WRAM bank $7F | $CD95 | 2 | Little-endian boost clock. Set to 600, tested before decrement by combat and after decrement by the chooser. | `04:9C9C`, `04:9CA0`, `04:9CA8`, `04:9CAD`, `04:9D73`, `04:A61C` |
| ROM bank $06 | $C9A7 | 33 | Two 16-byte draw windows with a skipped byte between them. Near draws produce 6 jumps, 5 throws, 3 guards and 2 climbs. Far draws give 3 jumps, 6 throws, 3 guards, 3 climbs and one pending choice. | `04:9DB4` |
| ROM bank $06 | $C9CF | 16 | Eight signed little-endian horizontal offsets. Pairs move left then right by 56, 112, 168 and 224 pixels. Y indexes by twice the low counter. | `04:A98F` |
| Aura slot indexed by X | +$02 | 2 | Owner address copied from D after a successful small-slot request for class $1F subtype $0C. | `04:A651` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Near call for an occupied event slot. |
| `00:FBD4` | `0D FD` | `00` | `00:FD0D` | `00:D225` | Event table $FB8E plus twice event $23 selects the Wire Sponge stub. |
| `00:FD0E` | `29 9A 04` | encoded | `04:9A29` | `00:FD0D` | Long call to the Wire Sponge body. |
| `04:9A2F` | `35 9A` | `04` | `04:9A35` | `04:9A2B` | Byte offset 00 from the bank $04 table at 9A2F selects entry. |
| `04:9A31` | `8C 9C` | `04` | `04:9C8C` | `04:9A2B` | Byte offset 02 from the bank $04 table at 9A2F selects combat. |
| `04:9A33` | `E5 A6` | `04` | `04:A6E5` | `04:9A2B` | Byte offset 04 from the bank $04 table at 9A2F selects defeat. |
| `04:9D5D` | `6B 9D` | `04` | `04:9D6B` | `04:9CC1` | Byte offset 00 from the bank $04 table at 9D5D selects action choice. |
| `04:9D5F` | `DC 9D` | `04` | `04:9DDC` | `04:9CC1` | Byte offset 02 from the bank $04 table at 9D5D selects jump. |
| `04:9D61` | `A1 9E` | `04` | `04:9EA1` | `04:9CC1` | Byte offset 04 from the bank $04 table at 9D5D selects horizontal hook. |
| `04:9D63` | `3F A1` | `04` | `04:A13F` | `04:9CC1` | Byte offset 06 from the bank $04 table at 9D5D selects spinning guard. |
| `04:9D65` | `61 A2` | `04` | `04:A261` | `04:9CC1` | Byte offset 08 from the bank $04 table at 9D5D selects ceiling hook. |
| `04:9D67` | `F0 A4` | `04` | `04:A4F0` | `04:9CC1` | Byte offset 0A from the bank $04 table at 9D5D selects charge. |
| `04:9D69` | `6C A6` | `04` | `04:A66C` | `04:9CC1` | Byte offset 0C from the bank $04 table at 9D5D selects recoil. |
| `04:A4F5` | `01 A5` | `04` | `04:A501` | `04:A4F2` | Byte offset 00 from the bank $04 table at A4F5 selects charge setup. |
| `04:A4F7` | `39 A5` | `04` | `04:A539` | `04:A4F2` | Byte offset 02 from the bank $04 table at A4F5 selects charge countdown. |
| `04:A4F9` | `6E A5` | `04` | `04:A56E` | `04:A4F2` | Byte offset 04 from the bank $04 table at A4F5 selects flash. |
| `04:A4FB` | `B7 A5` | `04` | `04:A5B7` | `04:A4F2` | Byte offset 06 from the bank $04 table at A4F5 selects storm. |
| `04:A4FD` | `FC A5` | `04` | `04:A5FC` | `04:A4F2` | Byte offset 08 from the bank $04 table at A4F5 selects strike. |
| `04:A4FF` | `5F A6` | `04` | `04:A65F` | `04:A4F2` | Byte offset 0A from the bank $04 table at A4F5 selects recovery. |
| `04:9CC5` | `52 D7 08` | encoded | `08:D752` | `04:9CC4` | Post-action player contact. |
| `04:9CE8` | `9A D7 08` | encoded | `08:D79A` | `04:9CE7` | Post-action weapon scan. |
| `04:9DAB` | `42 CB 08` | encoded | `08:CB42` | `04:9DAA` | Shared random draw preserving the caller flags. |
| `04:A54B` | `B0 A9` | `04` | `04:A9B0` | `04:A54A` | Publish the charge screen request before the countdown update. |
| `04:A57D` | `97 DA 00` | encoded | `00:DA97` | `04:A57C` | Search the small actor pool for a flash. |
| `04:A5C6` | `1C DB 00` | encoded | `00:DB1C` | `04:A5C5` | Find a projectile slot for the storm. |
| `04:A60B` | `69 A9` | `04` | `04:A969` | `04:A60A` | Try the next side bolt and consume rejected offsets. |
| `04:A62D` | `97 DA 00` | encoded | `00:DA97` | `04:A62C` | Search the small actor pool for the aura. |
| `04:A96A` | `1C DB 00` | encoded | `00:DB1C` | `04:A969` | Find a projectile slot before consuming any side-bolt offsets. |
| `04:9DB5` | `A7 C9` | `06` | `06:C9A7` | `04:9DB4` | Absolute indexed load base for the two draw windows under DBR $06. The second starts at base plus 17. |
| `04:A990` | `CF C9` | `06` | `06:C9CF` | `04:A98F` | Absolute indexed add base for the signed side-bolt displacements under DBR $06. Y is twice the attempt index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C9

Enter the ordinary actor update with byte registers after SEP #$30.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C9   8   8   LDA $00           ; Read the status byte at the current actor direct page.
00:D1CB   8   8   BEQ $00:D1D0      ; Skip the update for a free slot.
00:D1CD   8   8   JSR $D211         ; Call the common position snapshot and event dispatcher.
```

### 00:D211

Convert the event id to a bank-zero dispatch offset.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20          ; Widen only A for the coordinate snapshot.
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Retain whole-pixel X before the update.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Retain whole-pixel Y.
00:D21B  16   8   SEP #$20          ; Restore A to a byte. Index registers were already bytes.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 before entering the event handler.
00:D221   8   8   LDA $0A           ; Event $23 supplies index $46 after ASL.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Tail-dispatch through the little-endian word at $00:FBD4 for Wire Sponge.
```

### 00:FD0D

Bridge the near event call to bank $04.

```asm
; Source    M   X   Instruction       Interpretation
00:FD0D   8   8   JSL $049A29       ; Call the long body entry.
00:FD11   8   8   RTS               ; Return to the common event loop.
```

### 04:9A29

Dispatch the body mode.

```asm
; Source    M   X   Instruction       Interpretation
04:9A29   8   8   LDX $01           ; Read the even byte offset for entry, combat or defeat.
04:9A2B   8   8   JSR ($9A2F,X)     ; Select one of three bank $04 words.
04:9A2E   8   8   RTL               ; Return through the event stub.
```

### 04:9C8C

Count down an active boost before choosing the action.

```asm
; Source    M   X   Instruction       Interpretation
04:9C8C   8   8   JSL $08E2E5       ; Run the $09FF low-seven-bit test. It can set +$30.
04:9C90   8   8   LDA $38
04:9C92   8   8   TSB $11           ; Set the flags requested by +$38 in +$11.
04:9C94   8   8   LDA $7FCD94
04:9C98   8   8   CMP #$02
04:9C9A   8   8   BNE $04:9CBF      ; Only phase 2 runs the pre-dispatch countdown.
04:9C9C   8   8   LDA $7FCD95
04:9CA0   8   8   ORA $7FCD96       ; OR both timer bytes before testing expiration.
04:9CA4   8   8   BEQ $04:9CB5      ; An already-zero timer restores ordinary contact damage.
04:9CA6   8   8   REP #$20
04:9CA8  16   8   LDA $7FCD95
04:9CAC  16   8   DEC A
04:9CAD  16   8   STA $7FCD95       ; Store one less as a 16-bit count.
04:9CB1  16   8   SEP #$20
04:9CB3   8   8   BRA $04:9CBF      ; Even a transition from 1 to 0 skips the expiry writes on this visit.
```

### 04:9CB5

Handle expiry, then enter the action selected by +$02.

```asm
; Source    M   X   Instruction       Interpretation
04:9CB5   8   8   LDA #$03
04:9CB7   8   8   STA $7FCD94       ; Mark another charge as eligible.
04:9CBB   8   8   LDA #$05
04:9CBD   8   8   STA $26           ; Set contact damage back to 5.
04:9CBF   8   8   LDX $02           ; Read the action as a byte offset, with no shift.
04:9CC1   8   8   JSR ($9D5D,X)     ; Call the chosen bank $04 action. The weapon test follows its return.
```

### 04:9CC4

Resolve contact and weapon response after the action.

```asm
; Source    M   X   Instruction       Interpretation
04:9CC4   8   8   JSL $08D752       ; Check the player against the post-action body.
04:9CC8   8   8   LDA $09FF
04:9CCB   8   8   BNE $04:9CD1      ; Only a zero $09FF takes the local +$30 write.
04:9CCD   8   8   LDA #$01
04:9CCF   8   8   STA $30           ; Set +$30 to 1.
04:9CD1   8   8   LDA $02
04:9CD3   8   8   CMP #$0A
04:9CD5   8   8   BEQ $04:9CE1      ; Charge owns its receiver. Skip the ordinary receiver assignment.
04:9CD7   8   8   LDA #$09
04:9CD9   8   8   LDX $37
04:9CDB   8   8   BEQ $04:9CDF      ; With no hit timer use row 9. Otherwise use row 5.
04:9CDD   8   8   LDA #$05
04:9CDF   8   8   STA $28           ; Write the selected receiver.
04:9CE1   8   8   LDA #$00
04:9CE3   8   8   STA $7FCD93       ; Clear the child cancellation signal before the scan.
04:9CE7   8   8   JSL $08D79A       ; Check weapon collisions.
04:9CEB   8   8   BEQ $04:9D36      ; No accepted hit goes to the common hit-flash update.
04:9CED   8   8   LDA #$21
04:9CEF   8   8   JSL $00851E       ; Request cue $21.
04:9CF3   8   8   LDA $1F2F
04:9CF6   8   8   STA $3D           ; Save the accepted weapon column in the same byte used during attack selection.
04:9CF8   8   8   LDA $7FCD94
04:9CFC   8   8   BNE $04:9D0C      ; Keep a nonzero phase unchanged.
04:9CFE   8   8   LDA $27
04:9D00   8   8   AND #$7F          ; Ignore HP bit 7.
04:9D02   8   8   CMP #$0A
04:9D04   8   8   BPL $04:9D0C      ; Masked HP of 10 or more skips arming.
04:9D06   8   8   LDA #$03
04:9D08   8   8   STA $7FCD94       ; A first hit below 10 HP arms phase 3.
04:9D0C   8   8   LDA $27
04:9D0E   8   8   AND #$7F
04:9D10   8   8   BEQ $04:9D3E      ; Zero HP takes the defeat path even after arming.
04:9D12   8   8   LDA #$3C
04:9D14   8   8   STA $37           ; Initialize the hit countdown to 60 before its common update.
04:9D16   8   8   LDA $1F2F
04:9D19   8   8   CMP #$0B
04:9D1B   8   8   BEQ $04:9D21      ; Column $0B forces recoil.
04:9D1D   8   8   CMP #$14
04:9D1F   8   8   BNE $04:9D36      ; Only $14 also takes recoil. Other columns reach the ordinary tail.
```

### 04:9D21

Select recoil or finish the ordinary hit update.

```asm
; Source    M   X   Instruction       Interpretation
04:9D21   8   8   LDA #$40
04:9D23   8   8   TRB $11           ; Clear direction bit 6.
04:9D25   8   8   LDA $1F2D
04:9D28   8   8   TSB $11           ; Set the flags supplied by the hit direction.
04:9D2A   8   8   LDA #$01
04:9D2C   8   8   STA $7FCD93       ; Publish child cancellation.
04:9D30   8   8   LDA #$0C
04:9D32   8   8   STA $02           ; Select action $0C for the following dispatch.
04:9D34   8   8   STZ $03           ; Restart at recoil substate zero.
04:9D36   8   8   JSR $A8ED         ; Update hit timing, including the initial hit.
04:9D39   8   8   JSL $00D859       ; Call the shared body tail.
04:9D3D   8   8   RTS
```

### 04:9D3E

Switch from combat to the defeat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
04:9D3E   8   8   LDA #$40
04:9D40   8   8   TRB $11           ; Replace bit 6 using the incoming hit flags.
04:9D42   8   8   LDA $1F2D
04:9D45   8   8   TSB $11           ; Apply $1F2D to the body.
04:9D47   8   8   LDA #$04
04:9D49   8   8   STA $01           ; Select body mode 4.
04:9D4B   8   8   STZ $02           ; Clear action.
04:9D4D   8   8   STZ $03           ; Clear substate.
04:9D4F   8   8   STZ $3B           ; Reset +$3B.
04:9D51   8   8   STZ $3C           ; Reset +$3C.
04:9D53   8   8   LDA #$01
04:9D55   8   8   STA $1F1D         ; Set the global $1F1D latch.
04:9D58   8   8   JSL $00D859       ; Finish this visit before the first defeat dispatch.
04:9D5C   8   8   RTS
```

### 04:9D6B

Prefer a charge when eligible and the countdown is zero.

```asm
; Source    M   X   Instruction       Interpretation
04:9D6B   8   8   LDA $7FCD94
04:9D6F   8   8   BEQ $04:9D86      ; Phase zero goes straight to a random choice.
04:9D71   8   8   REP #$20
04:9D73  16   8   LDA $7FCD95
04:9D77  16   8   BNE $04:9D86      ; A nonzero 16-bit timer also selects a random choice. The target repeats REP #$20.
04:9D79  16   8   SEP #$20
04:9D7B   8   8   LDA #$01
04:9D7D   8   8   STA $7FCD94       ; Move to phase 1. If the countdown just reached zero, this can precede the normal phase-2 expiry path.
04:9D81   8   8   LDA #$0A
04:9D83   8   8   STA $02           ; Select charge for the next action dispatch without drawing a random value.
04:9D85   8   8   RTS
```

### 04:9D86

Use a distance-dependent random table with the comparison carry intact.

```asm
; Source    M   X   Instruction       Interpretation
04:9D86   8   8   REP #$20          ; Accept either accumulator width on entry. REP makes both paths word-sized.
04:9D88  16   8   LDA #$C989
04:9D8B  16   8   STA $20           ; Set the standing shape offset to $C989.
04:9D8D  16   8   LDX #$00          ; The two-byte LDX immediate confirms byte indices while A is a word.
04:9D8F  16   8   STX $0000         ; Initialize the scratch row offset to zero.
04:9D92  16   8   LDA $05
04:9D94  16   8   SEC
04:9D95  16   8   SBC $09DD         ; Subtract player X from the integer body X.
04:9D98  16   8   BPL $04:9D9E      ; A nonnegative delta skips the complement and increment.
04:9D9A  16   8   EOR #$FFFF
04:9D9D  16   8   INC A
04:9D9E  16   8   CMP #$0060        ; Compare absolute distance with 96. The carry is part of the later table index.
04:9DA1  16   8   BMI $04:9DA8      ; In the ordinary room, closer targets skip the $10 write and leave C clear.
04:9DA3  16   8   LDX #$10
04:9DA5  16   8   STX $0000         ; Set row base $10 for distant targets. The carry still contributes one.
04:9DA8  16   8   SEP #$20
04:9DAA   8   8   JSL $08CB42       ; PHP and PLP inside the random routine preserve the distance carry.
04:9DAE   8   8   AND #$0F          ; Keep the low four draw bits without changing carry.
04:9DB0   8   8   ADC $0000         ; Index is 0..15 nearby or 17..32 at distance 96 and above.
04:9DB3   8   8   TAX
04:9DB4   8   8   LDA $C9A7,X       ; Under DBR $06, index 16 is skipped and index 32 reads zero at $06:C9C7.
04:9DB7   8   8   STA $02           ; Store the action byte directly. Zero leaves the decision pending.
04:9DB9   8   8   STZ $03           ; Clear the substate before any rejection.
04:9DBB   8   8   CMP #$08
04:9DBD   8   8   BNE $04:9DC7      ; Only ceiling action 8 checks the active seed count.
04:9DBF   8   8   LDA $7FCD92
04:9DC3   8   8   CMP #$04
04:9DC5   8   8   BEQ $04:9D86      ; Exactly four active seeds consume a fresh draw in this same call.
```

### 04:9DC7

Inspect the shared +$3D byte after the seed gate.

```asm
; Source    M   X   Instruction       Interpretation
04:9DC7   8   8   LDA $02
04:9DC9   8   8   CMP $3D
04:9DCB   8   8   BNE $04:9DD7      ; Unequal values take the store followed by clear.
04:9DCD   8   8   LDA $3D
04:9DCF   8   8   CMP #$03
04:9DD1   8   8   BEQ $04:9D86      ; The retry requires both equality and value 3. Neither reviewed row contains action 3.
04:9DD3   8   8   INC $3D           ; On equality increment +$3D, leaving the action intact.
04:9DD5   8   8   BRA $04:9DDB      ; Bypass the clearing pair.
```

### 04:9DD7

Clear the comparison byte on a mismatch.

```asm
; Source    M   X   Instruction       Interpretation
04:9DD7   8   8   STA $3D           ; Write the selected action to +$3D.
04:9DD9   8   8   STZ $3D           ; Immediately clear that exact same byte. This does not retain a last-action id.
04:9DDB   8   8   RTS               ; Return to post-action contact and hit checks.
```

### 08:CB42

Advance the shared draw and restore the caller flags.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP               ; Save caller flags including distance carry.
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6         ; Read the old two-byte state.
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6         ; Compute three times the old state modulo 65536 in binary mode.
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Write the high byte of that product to the high seed byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6         ; Add the old low byte in byte mode with carry cleared.
08:CB57   8   8   STA $09D6         ; Update the low byte and leave that same value in A.
08:CB5A   8   8   PLP               ; Restore the caller flags, including C and both register widths.
```

### 08:CB5B

Return to this byte-sized caller after PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; The next mask changes N and Z but preserves C.
```

### 04:A4F0

Dispatch one of six charge substates.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F0   8   8   LDX $03           ; Use the unscaled substate byte.
04:A4F2   8   8   JMP ($A4F5,X)     ; Tail-jump within bank $04. The selected handler returns to the combat caller.
```

### 04:A501

Initialize the screen request and process the first countdown visit immediately.

```asm
; Source    M   X   Instruction       Interpretation
04:A501   8   8   LDA #$02
04:A503   8   8   STA $03           ; Select the charge loop.
04:A505   8   8   STZ $2F           ; Clear +$2F.
04:A507   8   8   STZ $28           ; Set receiver row zero.
04:A509   8   8   LDA #$10
04:A50B   8   8   JSL $08C690       ; Start animation $10.
04:A50F   8   8   LDA #$0C
04:A511   8   8   STA $00CB         ; Initialize the request triplet to $0C,0,0.
04:A514   8   8   STZ $00CC
04:A517   8   8   STZ $00CD
04:A51A   8   8   REP #$30
04:A51C  16  16   PHB               ; Preserve DBR before the block move.
04:A51D  16  16   LDX #$C9DF
04:A520  16  16   LDY #$08DF
04:A523  16  16   LDA #$0006        ; Set transfer length minus one.
04:A526  16  16   MVN $06,$00       ; MVN copies seven bytes from $06:C9DF to $00:08DF. The encoded bank bytes are destination then source.
04:A529  16  16   PLB               ; Restore the data bank.
04:A52A  16  16   SEP #$30
04:A52C   8   8   LDA #$48
04:A52E   8   8   STA $33           ; Set the charge timer to 72.
04:A530   8   8   STZ $00C9         ; Clear the $00C9 control byte.
04:A533   8   8   LDA #$74
04:A535   8   8   JSL $00851E       ; Request cue $74 and fall through to the charge loop.
04:A539   8   8   LDA #$0C
04:A53B   8   8   STA $00CB         ; Refresh the request triplet before testing the timer.
04:A53E   8   8   STZ $00CC
04:A541   8   8   STZ $00CD
04:A544   8   8   LDA $33
04:A546   8   8   CMP #$0C
04:A548   8   8   BEQ $04:A55B      ; An existing value of 12 ends this loop. The preceding decrement alone does not advance state.
04:A54A   8   8   JSR $A9B0         ; Publish the current timer to the screen request.
04:A54D   8   8   LDA $09CC
04:A550   8   8   AND #$03
04:A552   8   8   BNE $04:A556      ; Skip the decrement on three of four logic clock phases.
04:A554   8   8   DEC $33           ; Count down only when the low two clock bits are zero.
04:A556   8   8   JSL $08C673       ; Advance animation on all nonterminal visits.
04:A55A   8   8   RTS
```

### 04:A55B

Switch to the flash script.

```asm
; Source    M   X   Instruction       Interpretation
04:A55B   8   8   STZ $08DF         ; Clear the first transferred byte.
04:A55E   8   8   LDA #$10
04:A560   8   8   STA $00CA         ; Set the $00CA request to $10.
04:A563   8   8   LDA #$04
04:A565   8   8   STA $03           ; Select substate 4.
04:A567   8   8   LDA #$11
04:A569   8   8   JSL $08C690       ; Start selector $11 and return before advancement.
04:A56D   8   8   RTS
```

### 04:A56E

Test end and marker flags in priority order.

```asm
; Source    M   X   Instruction       Interpretation
04:A56E   8   8   BIT $0F           ; BIT exposes bits 7 and 6 of the animation flags through N and V.
04:A570   8   8   BMI $04:A5AC      ; Bit 7 wins and enters the storm transition.
04:A572   8   8   BVC $04:A5A5      ; Without bit 6, just advance the current animation.
04:A574   8   8   LDA #$29
04:A576   8   8   JSL $00851E       ; Cue $29 precedes any allocation attempt.
04:A57A   8   8   REP #$10
04:A57C   8  16   JSL $00DA97       ; Search the small actor slots with 16-bit indices.
```

### 04:A580

Create a flash only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:A580   8  16   BNE $04:A5A5      ; A full small pool skips the actor and the $00CA clear.
04:A582   8  16   INC $0000,X       ; Claim the slot returned in X.
04:A585   8  16   LDA #$1F
04:A587   8  16   STA $000A,X       ; Use class $1F.
04:A58A   8  16   LDA #$0A
04:A58C   8  16   STA $000B,X       ; Select flash subtype $0A.
04:A58F   8  16   LDA $11
04:A591   8  16   STA $0011,X       ; Copy body flags.
04:A594   8  16   REP #$20
04:A596  16  16   LDA $05
04:A598  16  16   STA $0005,X       ; Copy body X.
04:A59B  16  16   LDA $08
04:A59D  16  16   STA $0008,X       ; Copy body Y.
04:A5A0  16  16   SEP #$30
04:A5A2   8   8   STZ $00CA         ; Clear $00CA only on this success path.
```

### 04:A5A5

Advance the flash script.

```asm
; Source    M   X   Instruction       Interpretation
04:A5A5   8   8   SEP #$10          ; Normalize X and Y even on the wide-index failure path.
04:A5A7   8   8   JSL $08C673       ; Advance after the marker test.
04:A5AB   8   8   RTS
```

### 04:A5AC

Enter the storm wait.

```asm
; Source    M   X   Instruction       Interpretation
04:A5AC   8   8   LDA #$06
04:A5AE   8   8   STA $03           ; Set substate 6.
04:A5B0   8   8   LDA #$34
04:A5B2   8   8   JSL $08C690       ; Start selector $34 without advancing it here.
04:A5B6   8   8   RTS
```

### 04:A5B7

Commit the strike transition before attempting to create the storm.

```asm
; Source    M   X   Instruction       Interpretation
04:A5B7   8   8   LDA $0F
04:A5B9   8   8   BPL $04:A5F5      ; While bit 7 is clear, advance the current animation only.
04:A5BB   8   8   LDA #$08
04:A5BD   8   8   STA $03           ; Select substate 8 before requesting a slot.
04:A5BF   8   8   LDA #$2B
04:A5C1   8   8   JSL $00851E       ; Request cue $2B even on failure.
04:A5C5   8   8   JSL $00DB1C       ; Search the eight projectile slots. The allocator returns byte A and word indices.
```

### 04:A5C9

Initialize the storm and its strike sequence only on success.

```asm
; Source    M   X   Instruction       Interpretation
04:A5C9   8  16   BNE $04:A5F5      ; No free slot leaves the previous timer and index in place despite the new substate.
04:A5CB   8  16   INC $0000,X       ; Claim the returned slot.
04:A5CE   8  16   LDA #$10
04:A5D0   8  16   STA $000A,X       ; Projectile id $10.
04:A5D3   8  16   LDA #$0A
04:A5D5   8  16   STA $000B,X       ; Storm subtype $0A.
04:A5D8   8  16   LDA $11
04:A5DA   8  16   STA $0011,X       ; Inherit flags.
04:A5DD   8  16   REP #$20
04:A5DF  16  16   LDA $05
04:A5E1  16  16   STA $0005,X       ; Set storm X equal to body X.
04:A5E4  16  16   LDA $08
04:A5E6  16  16   SEC
04:A5E7  16  16   SBC #$0052
04:A5EA  16  16   STA $0008,X       ; Position the storm 82 pixels above the body.
04:A5ED  16  16   SEP #$20
04:A5EF   8  16   STZ $39           ; Clear the low byte of the strike index.
04:A5F1   8  16   LDA #$14
04:A5F3   8  16   STA $33           ; Set the first strike delay to 20.
```

### 04:A5F5

Advance the storm script even after allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
04:A5F5   8   8   SEP #$10          ; The pre-end branch arrives with byte indices and both allocation results arrive with word indices. SEP joins them in byte mode.
04:A5F7   8   8   JSL $08C673       ; Advance the current script.
04:A5FB   8   8   RTS
```

### 04:A5FC

Issue timed strikes and enable the boosted phase.

```asm
; Source    M   X   Instruction       Interpretation
04:A5FC   8   8   DEC $33
04:A5FE   8   8   BNE $04:A65C      ; A nonzero decremented delay returns immediately.
04:A600   8   8   LDA #$14
04:A602   8   8   STA $33           ; Reset the delay to 20 before the slot test.
04:A604   8   8   LDA #$2B
04:A606   8   8   JSL $00851E       ; Request cue $2B.
04:A60A   8   8   JSR $A969         ; Try a side bolt. This call returns byte indices.
04:A60D   8   8   LDA $39
04:A60F   8   8   CMP #$03
04:A611   8   8   BMI $04:A65C      ; For ordinary small counts, keep striking until at least three offset attempts have been consumed.
04:A613   8   8   LDA #$0A
04:A615   8   8   STA $03           ; Select recovery.
04:A617   8   8   REP #$20
04:A619  16   8   LDA #$0258
04:A61C  16   8   STA $7FCD95       ; Set the 16-bit boost timer to 600.
04:A620  16   8   SEP #$20
04:A622   8   8   LDA #$02
04:A624   8   8   STA $7FCD94       ; Phase 2 enables countdown.
04:A628   8   8   LDA #$07
04:A62A   8   8   STA $26           ; Raise contact damage to 7 before checking aura availability.
04:A62C   8   8   JSL $00DA97       ; Try to allocate the optional aura. Return with 16-bit indices.
```

### 04:A630

Attach an optional aura to the boosted body.

```asm
; Source    M   X   Instruction       Interpretation
04:A630   8  16   BNE $04:A65C      ; Failure preserves the boost and skips the selector change.
04:A632   8  16   INC $0000,X       ; Claim a small actor slot.
04:A635   8  16   LDA #$1F
04:A637   8  16   STA $000A,X       ; Class $1F.
04:A63A   8  16   LDA #$0C
04:A63C   8  16   STA $000B,X       ; Aura subtype $0C.
04:A63F   8  16   LDA $11
04:A641   8  16   STA $0011,X       ; Copy flags.
04:A644   8  16   REP #$20
04:A646  16  16   LDA $05
04:A648  16  16   STA $0005,X       ; Copy X.
04:A64B  16  16   LDA $08
04:A64D  16  16   STA $0008,X       ; Copy Y.
04:A650  16  16   TDC
04:A651  16  16   STA $0002,X       ; TDC supplied the body direct-page base as the owner address.
04:A654  16  16   SEP #$20
04:A656   8  16   LDA #$1F
04:A658   8  16   JSL $08C690       ; Only this successful allocation selects animation $1F.
```

### 04:A65C

Return from the strike path.

```asm
; Source    M   X   Instruction       Interpretation
04:A65C   8  16   SEP #$10          ; Force byte indices both after the allocator and on the earlier timer exits.
04:A65E   8   8   RTS
```

### 04:A65F

Return from recovery to attack selection.

```asm
; Source    M   X   Instruction       Interpretation
04:A65F   8   8   LDA $0F
04:A661   8   8   BPL $04:A667      ; Only the terminal flag clears the action and substate.
04:A663   8   8   STZ $02           ; Select the chooser.
04:A665   8   8   STZ $03           ; Reset its substate.
04:A667   8   8   JSL $08C673       ; Advance the script even on completion.
04:A66B   8   8   RTS
```

### 04:A969

Try to reserve one projectile for this strike.

```asm
; Source    M   X   Instruction       Interpretation
04:A969   8   8   JSL $00DB1C       ; The allocator leaves X and Y wide on both outcomes.
```

### 04:A96D

Retry out-of-room offsets against the same reserved slot.

```asm
; Source    M   X   Instruction       Interpretation
04:A96D   8  16   BNE $04:A9AD      ; A full pool consumes no offsets.
04:A96F   8  16   INC $0000,X       ; Claim the slot once, outside the retry loop.
04:A972   8  16   LDA #$10
04:A974   8  16   STA $000A,X       ; Projectile id $10.
04:A977   8  16   LDA #$0E
04:A979   8  16   STA $000B,X       ; Side bolt subtype $0E.
04:A97C   8  16   LDA $11
04:A97E   8  16   STA $0011,X       ; Copy flags.
04:A981   8  16   REP #$20
04:A983  16  16   LDA $39
04:A985  16  16   AND #$00FF        ; Mask to the low byte of the strike index.
04:A988  16  16   ASL A
04:A989  16  16   TAY               ; Y is twice that index for signed word offsets.
04:A98A  16  16   INC $39           ; Increment a word at +$39 before testing bounds, even for rejected candidates.
04:A98C  16  16   LDA $05
04:A98E  16  16   CLC
04:A98F  16  16   ADC $C9CF,Y       ; Add the selected offset to body X with carry clear.
04:A992  16  16   STA $0005,X       ; Write candidate X into the reserved projectile.
04:A995  16  16   SEC
04:A996  16  16   SBC $1E5D         ; Subtract camera X.
04:A999  16  16   SEC
04:A99A  16  16   SBC #$0008
04:A99D  16  16   CMP #$00F0
04:A9A0  16  16   BCS $04:A983      ; Retry when unsigned (candidate X - camera X - 8) is 240 or more. For body screen X in 0..255 and an initial index 0..2, the first four offsets always contain an accepted candidate at or after that index.
04:A9A2  16  16   LDA $08
04:A9A4  16  16   SEC
04:A9A5  16  16   SBC #$0022
04:A9A8  16  16   STA $0008,X       ; Set accepted Y to body Y minus 34.
04:A9AB  16  16   SEP #$20
04:A9AD   8  16   SEP #$10          ; Restore byte indices on success and failure.
04:A9AF   8   8   RTS
```

### 04:A9B0

Publish the charge screen request.

```asm
; Source    M   X   Instruction       Interpretation
04:A9B0   8   8   LDA #$7E
04:A9B2   8   8   STA $0962         ; Begin with $7E.
04:A9B5   8   8   STZ $0963         ; Zero the next byte.
04:A9B8   8   8   LDA $33
04:A9BA   8   8   STA $0964         ; Publish the pre-decrement timer.
04:A9BD   8   8   STZ $0965         ; Clear the timer high byte.
04:A9C0   8   8   LDA #$01
04:A9C2   8   8   STA $0966         ; Write 1.
04:A9C5   8   8   LDA #$10
04:A9C7   8   8   STA $0967         ; Write $10.
04:A9CA   8   8   STZ $0968         ; Terminate this seven-byte write with zero.
04:A9CD   8   8   RTS
```

## Sources

- `docs/bosses/review/X2-WireSponge.md`
- `docs/bosses/review/wire-sponge/Projectiles.md`
- `docs/bosses/review/wire-sponge/Timing.md`
- `MegaEDXCore/Research/mmx2-wire-sponge.json`
- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`

## Open questions

- Static control flow only. No frame capture establishes which timer and action combinations occur in play or how the shared RNG aligns with other actors.
- Absolute data addressing uses the normal $06 data bank. An exhaustive trace of DBR preservation across other actors and interrupts is outside this review.
- Successful storm setup and a stationary body are assumptions for the two- versus three-bolt count. The retry loop has no local offset bound. Out-of-room positions, stale indices on storm allocation failure, and encounter timing still need a live test.
- The screen request is documented through its producer. This does not establish the displayed weather or rendering order.
