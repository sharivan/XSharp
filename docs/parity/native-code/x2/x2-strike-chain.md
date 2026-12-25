# X2 — Strike Chain extension, pickups and return crossing

Static review of X2 USA actors $0C and $15. The active loop selects a $40-byte direct page and forces 8-bit A and indexes before dispatch. Both hooks test retained contacts before moving. With a stationary player, a clear path, no pickup and Shot held, the ordinary hook moves 15 times by 4 pixels and the charged hook 17 times by 6. The next update reverses velocity without taking a horizontal step. Only ordinary extension checks pickups and Shot. Both return paths test pickup before moving and gun crossing before player-follow correction. In the charged actor, $01:A746 saves the phase produced by the handler. X2StrikeChainControl.Step currently saves the incoming phase before its switch. A hit immediately after a transition can therefore restore a different phase. This is a static discrepancy, pending a targeted replay.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Strike Chain direct page | +$01 | 1 | Main routine as a byte offset into six program-bank words. $02 selects active processing and $0A requests cleanup. | `01:9816`, `01:998D`, `01:A6A4`, `01:A7FA`, `01:A86E` |
| Strike Chain direct page | +$02 | 1 | Phase offset, $00 launch, $02 extension, $04 return, $06 pull or $08 carry. Handlers can change it before the common tail reads it. | `01:98BD`, `01:98FE`, `01:991F`, `01:9940`, `01:9955`, `01:A73F`, `01:A744`, `01:A872` |
| Strike Chain direct page | +$04 | 3 | Wrapping horizontal position in units of 1/256 pixel. The fraction is +$04 and the integer is +$05..06. Gun crossing ignores the fraction. | `00:D9E6`, `00:D9EA`, `00:D9F6`, `00:D9FE`, `01:9A59`, `01:9B79`, `01:9B82` |
| Strike Chain direct page | +$08 | 2 | Integer hook Y, copied to the linked item before the hook step and saved by normal outer dispatch. | `00:D0F6`, `01:99E4`, `01:A851` |
| Strike Chain direct page | +$11 | 1 | Bit 6 supplies the sign choice for initial velocity via the 16-bit BIT at +$10. | `01:9871`, `01:9882`, `01:A6F3`, `01:A704` |
| Strike Chain direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per step. Initial magnitudes $0400 and $0600 become their two's complement at reversal. | `01:9889`, `01:9929`, `01:995F`, `01:A70B`, `01:A7D3`, `00:D9E8`, `00:D9EE`, `01:9B72` |
| Strike Chain direct page | +$22 | 2 | Integer X reference seeded by normal outer dispatch, consumed by the post-phase 12-pixel clamp. | `00:D0F4`, `01:9A5E`, `01:9A77`, `01:98F1`, `01:A777` |
| Strike Chain direct page | +$24 | 2 | Integer Y reference captured together with X on the normal dispatch path. | `00:D0F8`, `01:98F5`, `01:A77B` |
| Strike Chain direct page | +$2B | 1 | Contact bits retained from the probe. Mask $03 can latch before mask $0C is considered for return. | `01:992E`, `01:9949`, `01:A7A2`, `01:A7BD`, `01:98E7`, `01:A76D` |
| Strike Chain direct page | +$2D | 1 | Side material byte. $39 and $3A skip latching but leave the other reversal conditions active. | `01:9934`, `01:A7A8` |
| Strike Chain direct page | +$37 | 1 | Extension countdown. $10 ordinary and $12 charged. Decremented before deciding whether a movement step remains. | `01:9902`, `01:994F`, `01:A788`, `01:A7C3` |
| Strike Chain direct page | +$38 | 1 | Saved player-facing bit $40. The high byte of the word read at +$37 determines the gun offset sign. | `01:9875`, `01:A6F7`, `01:9B3A` |
| Strike Chain direct page | +$3D | 2 | Item slot address or zero. Scan uses $1518 + n * $30 for 0 through 15. Carry writes the item's integer coordinates through X. | `01:987D`, `01:A6FF`, `01:9C51`, `01:99DD`, `01:A84A` |
| Strike Chain direct page | +$3F | 1 | Charged-only checkpoint receives the phase after dispatch. Impact recovery copies it back into +$02. | `01:A746`, `01:A870` |
| Candidate item slot in X | +$0A | 1 | Only item types $01, $02 and $04 pass the attachment filter. | `01:9C6A` |
| Candidate item slot in X | +$28 | 1 | Attachment flag set to one after the first eligible overlap. | `01:9C55` |
| Linked item slot in X | +$05 | 2 | Integer X of the attached item receives the pre-motion hook position. | `01:99E1`, `01:A84E` |
| Linked item slot in X | +$08 | 2 | Integer Y copied from the hook before the step. | `01:99E6`, `01:A853` |
| Low WRAM | $09DD | 2 | Current player integer X for gun placement and follow displacement. | `01:9A4F`, `01:9B43` |
| Low WRAM | $09FA | 2 | Prior player integer X subtracted to calculate the post-step displacement. | `01:9A53` |
| Low WRAM | $0A0F | 1 | Ordinary extension checks bit 6 for Shot only after decrementing to a nonzero remainder. | `01:9964`, `01:9967` |
| Low WRAM | $1F44 | 1 | Current byte offset into the gun displacement table used on return. | `01:9B29` |
| Long WRAM address | $7FB800 | 2 | Shared rope Y and termination word. $FFFF signals removal when the gun crossing succeeds. | `01:9B22` |
| Strike Chain direct page | +$0F | 1 | Bit 7 gates the one-time launch probe and the transition into extension. | `01:98DF`, `01:A765` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F925` | `95 F9` | `00` | `00:F995` | `00:D104` | Word at $F90D + 2 * $0C points to the ordinary trampoline in the running code bank. |
| `00:F937` | `C2 F9` | `00` | `00:F9C2` | `00:D104` | Word at $F90D + 2 * $15 points to the charged trampoline. Addresses use the $00 LoROM view. |
| `00:F996` | `16 98 01` | encoded | `01:9816` | `00:F995` | Ordinary actor entry via a 24-bit JSL operand. |
| `00:F9C3` | `A4 A6 01` | encoded | `01:A6A4` | `00:F9C2` | Charged actor entry via a 24-bit JSL operand. |
| `01:981D` | `B1 98` | `01` | `01:98B1` | `01:9818` | Ordinary directory at $981B plus $02, the active handler. |
| `01:A6AB` | `33 A7` | `01` | `01:A733` | `01:A6A6` | Charged directory at $A6A9 plus $02, the active handler. |
| `01:A6AD` | `6C A8` | `01` | `01:A86C` | `01:A6A6` | Charged main routine $04 resumes from the post-handler phase. |
| `01:A6AF` | `66 A8` | `01` | `01:A866` | `01:A6A6` | Charged main routine $06 has a separate request before the same recovery. |
| `01:98D5` | `DF 98` | `01` | `01:98DF` | `01:98BF` | Ordinary phase $00 selects launch in a five-word table indexed by byte offset. |
| `01:98D7` | `18 99` | `01` | `01:9918` | `01:98BF` | Ordinary phase $02 selects extension in a five-word table indexed by byte offset. |
| `01:98D9` | `78 99` | `01` | `01:9978` | `01:98BF` | Ordinary phase $04 selects empty return in a five-word table indexed by byte offset. |
| `01:98DB` | `90 99` | `01` | `01:9990` | `01:98BF` | Ordinary phase $06 selects wall pull (body outside this review) in a five-word table indexed by byte offset. |
| `01:98DD` | `DB 99` | `01` | `01:99DB` | `01:98BF` | Ordinary phase $08 selects attached return in a five-word table indexed by byte offset. |
| `01:A75B` | `65 A7` | `01` | `01:A765` | `01:A741` | Charged phase $00 selects launch in a five-word table indexed by byte offset. |
| `01:A75D` | `A2 A7` | `01` | `01:A7A2` | `01:A741` | Charged phase $02 selects extension in a five-word table indexed by byte offset. |
| `01:A75F` | `E5 A7` | `01` | `01:A7E5` | `01:A741` | Charged phase $04 selects empty return in a five-word table indexed by byte offset. |
| `01:A761` | `FD A7` | `01` | `01:A7FD` | `01:A741` | Charged phase $06 selects wall pull (body outside this review) in a five-word table indexed by byte offset. |
| `01:A763` | `48 A8` | `01` | `01:A848` | `01:A741` | Charged phase $08 selects attached return in a five-word table indexed by byte offset. |
| `01:996C` | `E3 D9 00` | encoded | `00:D9E3` | `01:996B` | Ordinary extension calls the common signed horizontal step. |
| `01:A7D9` | `E3 D9 00` | encoded | `00:D9E3` | `01:A7D8` | Charged extension calls the same horizontal step. |
| `01:9987` | `6C 9B` | `01` | `01:9B6C` | `01:9986` | Ordinary return checks crossing after motion. |
| `01:A7F4` | `6C 9B` | `01` | `01:9B6C` | `01:A7F3` | Charged return uses the same crossing predicate. |
| `01:9B6D` | `29 9B` | `01` | `01:9B29` | `01:9B6C` | Fetch gun X in 16-bit A before testing return direction. |
| `01:9B87` | `1D 9B` | `01` | `01:9B1D` | `01:9B86` | Write the rope removal sentinel on successful crossing. |
| `01:9919` | `3A 9C` | `01` | `01:9C3A` | `01:9918` | Scan for pickups before an ordinary outgoing step. |
| `01:A7E6` | `3A 9C` | `01` | `01:9C3A` | `01:A7E5` | Charged pickup scan in phase $04. |
| `01:9C4C` | `65 D8 08` | encoded | `08:D865` | `01:9C4B` | Shared overlap predicate. Carry controls acceptance. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D0A5

Active weapon slot loop, starting at TCD. The preceding load supplies $10D8 on the first pass. The loop edge arrives with M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
00:D0A5  16   8   TCD               ; Use the slot address as direct page D.
00:D0A6  16   8   SEP #$30          ; Set M8/X8 before testing the slot or indexing any dispatch table.
00:D0A8   8   8   LDA $00
00:D0AA   8   8   BEQ $00:D0AF      ; Skip empty slots.
00:D0AC   8   8   JSR $D0F0         ; Normal updates enter the snapshot path at $D0F0.
00:D0AF   8   8   LDA $1F25
00:D0B2   8   8   BNE $00:D0DD      ; A nonzero $1F25 selects another path outside this loop fragment.
00:D0B4   8   8   REP #$21          ; Clear M and carry together for the 16-bit stride.
00:D0B6  16   8   TDC
00:D0B7  16   8   ADC #$0040        ; Advance D by $40 bytes.
00:D0BA  16   8   CMP #$1318
00:D0BD  16   8   BCC $00:D0A5      ; Repeat below the exclusive end $1318.
00:D0BF  16   8   SEP #$30
00:D0C1   8   8   RTS
```

### 00:D0C8

Alternate scan entry after the slot pointer has been loaded. Its sign test matters when reasoning about snapshots.

```asm
; Source    M   X   Instruction       Interpretation
00:D0C8  16   8   SEP #$30          ; Force M8/X8 again.
00:D0CA   8   8   LDA $00
00:D0CC   8   8   BEQ $00:D0DD      ; Skip zero slots.
00:D0CE   8   8   BPL $00:D0D5      ; Nonnegative nonzero slots take the alternate path at $D0D5.
00:D0D0   8   8   JSR $D0FA         ; Negative slot flags call $D0FA directly and skip both snapshot stores.
```

### 00:D0F0

Save integer position, then select a two-byte code pointer by weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D0F0   8   8   REP #$20          ; Switch to 16-bit A, leaving X at 8 bits.
00:D0F2  16   8   LDA $05
00:D0F4  16   8   STA $22           ; Preserve the pre-update integer X even on return without a new terrain probe.
00:D0F6  16   8   LDA $08
00:D0F8  16   8   STA $24           ; Preserve the pre-update integer Y.
00:D0FA  16   8   SEP #$20          ; Common entry also reached from $D0D0 in M8. SEP makes both paths M8.
00:D0FC   8   8   LDA #$80
00:D0FE   8   8   TRB $0E           ; Clear bit 7 of the slot flag at +$0E.
00:D100   8   8   LDA $0A
00:D102   8   8   ASL A             ; Twice the actor ID is the byte offset, $18 or $2A here.
00:D103   8   8   TAX
00:D104   8   8   JMP ($F90D,X)     ; Indexed indirect JMP reads a word in the running program bank. Addresses here use bank $00 and its LoROM mirror.
```

### 00:F995

Ordinary weapon trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F995   8   8   JSL $019816       ; Long call to actor $0C with the slot direct page still installed.
00:F999   8   8   RTS               ; Return to the caller of the outer dispatch.
```

### 00:F9C2

Charged weapon trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F9C2   8   8   JSL $01A6A4       ; Long call to actor $15 with M8/X8 inherited from the weapon loop.
00:F9C6   8   8   RTS               ; Return to the caller of the outer dispatch.
```

### 01:9816

Ordinary routine directory.

```asm
; Source    M   X   Instruction       Interpretation
01:9816   8   8   LDX $01           ; Use the even main routine byte directly as a byte offset.
01:9818   8   8   JMP ($981B,X)     ; Routine $02 selects the active path at $98B1.
```

### 01:986A

Ordinary direction capture and initial velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:986A   8   8   LDA $09E9         ; Read player orientation and flags.
01:986D   8   8   AND #$70
01:986F   8   8   ORA #$06
01:9871   8   8   STA $11           ; Retain bit 6 in the hook flags.
01:9873   8   8   AND #$40
01:9875   8   8   STA $38           ; Store just the facing bit for later gun calculations.
01:9877   8   8   JSL $01892B       ; Place the hook at the firing origin.
01:987B   8   8   REP #$20
01:987D  16   8   STZ $3D           ; Clear the 16-bit item link.
01:987F  16   8   LDA #$0400
01:9882  16   8   BIT $10           ; With M16, V gets bit 6 of +$11.
01:9884  16   8   BVS $01:9889      ; Facing right keeps $0400. Otherwise select $FC00.
01:9886  16   8   LDA #$FC00
01:9889  16   8   STA $1A           ; Store signed velocity in 1/256 pixel units.
01:988B  16   8   STZ $1C           ; Start with no vertical speed.
```

### 01:98B1

Ordinary active-state guard.

```asm
; Source    M   X   Instruction       Interpretation
01:98B1   8   8   JSR $9BCF         ; Check player action and facing.
01:98B4   8   8   BEQ $01:98BD      ; A valid owner continues to substate dispatch.
01:98B6   8   8   LDA #$0A
01:98B8   8   8   STA $01           ; Otherwise schedule routine $0A.
01:98BA   8   8   STA $30           ; Also write $0A at +$30 before exiting.
01:98BC   8   8   RTL
```

### 01:98BD

Ordinary phase dispatch and common tail.

```asm
; Source    M   X   Instruction       Interpretation
01:98BD   8   8   LDX $02
01:98BF   8   8   JSR ($98D5,X)     ; Use the raw phase as a byte offset into five near words.
01:98C2   8   8   LDA $02
01:98C4   8   8   CMP #$06
01:98C6   8   8   BEQ $01:98CE      ; Only a resulting pull phase skips both follow corrections.
01:98C8   8   8   JSR $9A4D         ; Add player displacement and clamp the resulting horizontal offset.
01:98CB   8   8   JSR $9A7E         ; Recompute integer Y from the current player pose.
01:98CE   8   8   JSR $9ABF         ; Refresh rope coordinates even on the transition update.
01:98D1   8   8   JML $00D859       ; Tail transfer to the shared weapon service.
```

### 01:98DF

Ordinary launch guard.

```asm
; Source    M   X   Instruction       Interpretation
01:98DF   8   8   LDA $0F
01:98E1   8   8   BPL $01:9913      ; A clear sign bit skips the probe and goes to script advancement.
01:98E3   8   8   JSL $08CD5E       ; Probe at the launch marker.
01:98E7   8   8   LDA $2B
01:98E9   8   8   BEQ $01:98FC      ; Zero contact enters the countdown setup.
01:98EB   8   8   LDA #$0A
01:98ED   8   8   STA $01           ; Any obstruction selects cleanup.
01:98EF   8   8   REP #$20
01:98F1  16   8   LDA $22
01:98F3  16   8   STA $05           ; Restore reference X.
01:98F5  16   8   LDA $24
01:98F7  16   8   STA $08           ; Restore reference Y before returning to the common tail.
01:98F9  16   8   SEP #$20
01:98FB   8   8   RTS
```

### 01:98FC

Ordinary clear-launch path.

```asm
; Source    M   X   Instruction       Interpretation
01:98FC   8   8   LDA #$02
01:98FE   8   8   STA $02           ; Enter extension after the launch probe succeeds.
01:9900   8   8   LDA #$10
01:9902   8   8   STA $37           ; Seed the countdown at 16. The zero-producing decrement will skip motion.
01:9904   8   8   JSR $9C01         ; Reposition using the current muzzle offset.
01:9907   8   8   JSR $9A9D         ; Request rope slots.
01:990A   8   8   JSR $9ABF         ; Publish initial coordinates.
01:990D   8   8   LDA #$03
01:990F   8   8   JSL $08C690       ; Select animation $03.
01:9913   8   8   JSL $08C673       ; Advance the script, also reached directly before the launch marker.
01:9917   8   8   RTS
```

### 01:9918

Ordinary outgoing pickup takes precedence over wall, timer and Shot.

```asm
; Source    M   X   Instruction       Interpretation
01:9918   8   8   JSR $9C3A         ; Try to attach an item before reading the previous contact.
01:991B   8   8   BEQ $01:992E      ; Z set means no item. Continue with the wall test.
01:991D   8   8   LDA #$08
01:991F   8   8   STA $02           ; Enter carry phase $08 on success.
01:9921   8   8   REP #$20
01:9923  16   8   LDA $1A
01:9925  16   8   EOR #$FFFF        ; Complement and increment the full signed velocity.
01:9928  16   8   INC A
01:9929  16   8   STA $1A           ; Commit reversed velocity without moving the hook this update.
01:992B  16   8   SEP #$20
01:992D   8   8   RTS
```

### 01:992E

Ordinary side contact and material exceptions.

```asm
; Source    M   X   Instruction       Interpretation
01:992E   8   8   LDA $2B
01:9930   8   8   BIT #$03
01:9932   8   8   BEQ $01:9949      ; No side bits means check vertical contact next.
01:9934   8   8   LDA $2D
01:9936   8   8   CMP #$39
01:9938   8   8   BEQ $01:9949      ; Material $39 cannot start a pull.
01:993A   8   8   CMP #$3A
01:993C   8   8   BEQ $01:9949      ; Material $3A also falls through to the vertical and timer checks.
01:993E   8   8   LDA #$06
01:9940   8   8   STA $02           ; Otherwise phase $06 takes precedence over any simultaneous vertical bits.
01:9942   8   8   LDA #$02
01:9944   8   8   JSL $08C690       ; Install pull selector $02.
01:9948   8   8   RTS
```

### 01:9949

Ordinary reversal gate.

```asm
; Source    M   X   Instruction       Interpretation
01:9949   8   8   LDA $2B
01:994B   8   8   BIT #$0C
01:994D   8   8   BNE $01:9953      ; Bits $0C schedule reversal without consuming time.
01:994F   8   8   DEC $37           ; Decrement before testing held Shot.
01:9951   8   8   BNE $01:9964      ; Only a nonzero remainder reaches the input test.
01:9953   8   8   LDA #$04
01:9955   8   8   STA $02           ; Select return phase $04. Shot release also enters at $9953.
01:9957   8   8   REP #$20
01:9959  16   8   LDA $1A
01:995B  16   8   EOR #$FFFF        ; Negate signed 8.8 velocity in 16-bit A.
01:995E  16   8   INC A
01:995F  16   8   STA $1A           ; Commit without calling the movement helper.
01:9961  16   8   SEP #$20
01:9963   8   8   RTS
```

### 01:9964

Ordinary held-Shot movement path.

```asm
; Source    M   X   Instruction       Interpretation
01:9964   8   8   LDA $0A0F         ; Read the player's shot-state byte.
01:9967   8   8   BIT #$40
01:9969   8   8   BEQ $01:9953      ; If bit 6 is clear, reverse even with time remaining.
01:996B   8   8   JSL $00D9E3       ; Move one signed step in X.
01:996F   8   8   JSL $08C673       ; Advance the animation.
01:9973   8   8   JSL $08CD5E       ; Produce contact information for the next extension decision.
01:9977   8   8   RTS
```

### 01:9978

Ordinary return pickup gate.

```asm
; Source    M   X   Instruction       Interpretation
01:9978   8   8   JSR $9C3A         ; Search at the current hook position before moving.
01:997B   8   8   BEQ $01:9982      ; No attachment continues to motion.
01:997D   8   8   LDA #$08
01:997F   8   8   STA $02           ; Select carry without a second velocity reversal.
01:9981   8   8   RTS
```

### 01:9982

Ordinary empty return.

```asm
; Source    M   X   Instruction       Interpretation
01:9982   8   8   JSL $00D9E3       ; Advance before testing the gun.
01:9986   8   8   JSR $9B6C         ; Compare the new integer X with the gun.
01:9989   8   8   BEQ $01:998F      ; Z set leaves the hook in flight.
01:998B   8   8   LDA #$0A
01:998D   8   8   STA $01           ; Schedule cleanup on crossing.
01:998F   8   8   RTS
```

### 01:99DB

Ordinary attached return.

```asm
; Source    M   X   Instruction       Interpretation
01:99DB   8   8   REP #$30          ; Use 16-bit A and indexes for the item pointer and both coordinates.
01:99DD  16  16   LDX $3D           ; Load the absolute item slot address.
01:99DF  16  16   LDA $05
01:99E1  16  16   STA $0005,X       ; Copy the hook integer X before moving.
01:99E4  16  16   LDA $08
01:99E6  16  16   STA $0008,X       ; Copy integer Y without overwriting the item's fractional byte.
01:99E9  16  16   SEP #$30          ; Restore M8/X8.
01:99EB   8   8   JSL $00D9E3       ; Now advance the hook itself.
01:99EF   8   8   JSR $9B6C         ; Apply the same crossing test as empty return.
01:99F2   8   8   BEQ $01:99F8      ; Stay in carry phase until crossing.
01:99F4   8   8   LDA #$0A
01:99F6   8   8   STA $01           ; Request cleanup.
01:99F8   8   8   RTS
```

### 01:A6A4

Charged routine directory.

```asm
; Source    M   X   Instruction       Interpretation
01:A6A4   8   8   LDX $01           ; Load the main routine byte as in the ordinary actor.
01:A6A6   8   8   JMP ($A6A9,X)     ; Resolve the near handler from a separate six-word directory.
```

### 01:A6EC

Charged direction capture and initial velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:A6EC   8   8   LDA $09E9
01:A6EF   8   8   AND #$70
01:A6F1   8   8   ORA #$06
01:A6F3   8   8   STA $11           ; Copy the facing bit into the actor flags.
01:A6F5   8   8   AND #$40
01:A6F7   8   8   STA $38           ; Cache the isolated bit for gun calculations.
01:A6F9   8   8   JSL $01892B       ; Set initial firing position.
01:A6FD   8   8   REP #$20
01:A6FF  16   8   STZ $3D           ; Clear the 16-bit item link.
01:A701  16   8   LDA #$0600
01:A704  16   8   BIT $10           ; M16 reads facing from bit 6 of +$11.
01:A706  16   8   BVS $01:A70B      ; Keep $0600 when facing right, else load $FA00.
01:A708  16   8   LDA #$FA00
01:A70B  16   8   STA $1A           ; Store a signed six-pixel step.
01:A70D  16   8   STZ $1C           ; Clear vertical velocity.
```

### 01:A733

Charged active-state guard.

```asm
; Source    M   X   Instruction       Interpretation
01:A733   8   8   JSR $9BCF         ; Run the same player-action and orientation check.
01:A736   8   8   BEQ $01:A73F      ; Valid owners enter charged phase dispatch.
01:A738   8   8   LDA #$0A
01:A73A   8   8   STA $01           ; Set cleanup routine $0A on rejection.
01:A73C   8   8   STA $30           ; Set the companion byte at +$30.
01:A73E   8   8   RTL
```

### 01:A73F

Charged substate dispatch and post-handler checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:A73F   8   8   LDX $02
01:A741   8   8   JSR ($A75B,X)     ; Invoke the selected phase before reading the checkpoint value.
01:A744   8   8   LDA $02           ; Read the phase after the handler has returned, including any transition.
01:A746   8   8   STA $3F           ; Save this resulting phase for the next impact or reflection.
01:A748   8   8   LDA $02
01:A74A   8   8   CMP #$06
01:A74C   8   8   BEQ $01:A754      ; Skip follow corrections only for the latched phase.
01:A74E   8   8   JSR $9A4D         ; Apply player horizontal displacement and clamp.
01:A751   8   8   JSR $9A7E         ; Update Y from the current pose.
01:A754   8   8   JSR $9ABF         ; Publish the rope after the follow correction.
01:A757   8   8   JML $00D859       ; Tail transfer to the shared weapon service.
```

### 01:A765

Charged launch guard.

```asm
; Source    M   X   Instruction       Interpretation
01:A765   8   8   LDA $0F
01:A767   8   8   BPL $01:A799      ; No marker yet, skip to script advancement and gun placement.
01:A769   8   8   JSL $08CD5E       ; Probe at the marker.
01:A76D   8   8   LDA $2B
01:A76F   8   8   BEQ $01:A782      ; No contact permits charged extension.
01:A771   8   8   LDA #$0A
01:A773   8   8   STA $01           ; Otherwise schedule cleanup.
01:A775   8   8   REP #$20
01:A777  16   8   LDA $22
01:A779  16   8   STA $05           ; Restore reference X.
01:A77B  16   8   LDA $24
01:A77D  16   8   STA $08           ; Restore reference Y before the common tail.
01:A77F  16   8   SEP #$20
01:A781   8   8   RTS
```

### 01:A782

Charged clear-launch path.

```asm
; Source    M   X   Instruction       Interpretation
01:A782   8   8   LDA #$02
01:A784   8   8   STA $02           ; Enter extension.
01:A786   8   8   LDA #$12
01:A788   8   8   STA $37           ; Seed 18 updates, allowing 17 steps before expiration.
01:A78A   8   8   JSR $9C01         ; Place the hook at the current muzzle.
01:A78D   8   8   JSR $A8BA         ; Request charged rope slots.
01:A790   8   8   JSR $9ABF         ; Publish initial coordinates.
01:A793   8   8   LDA #$07
01:A795   8   8   JSL $08C690       ; Select animation $07.
01:A799   8   8   JSL $08C673       ; Advance the script, also reached directly before the launch marker.
01:A79D   8   8   JSL $01892B       ; Charged launch refreshes gun placement after advancing.
01:A7A1   8   8   RTS
```

### 01:A7A2

Charged side-contact gate, with no outgoing item search.

```asm
; Source    M   X   Instruction       Interpretation
01:A7A2   8   8   LDA $2B
01:A7A4   8   8   BIT #$03
01:A7A6   8   8   BEQ $01:A7BD      ; Without bits $03, skip the side-material test.
01:A7A8   8   8   LDA $2D
01:A7AA   8   8   CMP #$39
01:A7AC   8   8   BEQ $01:A7BD      ; Exclude material $39.
01:A7AE   8   8   CMP #$3A
01:A7B0   8   8   BEQ $01:A7BD      ; Exclude material $3A.
01:A7B2   8   8   LDA #$06
01:A7B4   8   8   STA $02           ; Other side hits select pull phase $06 first.
01:A7B6   8   8   LDA #$09
01:A7B8   8   8   JSL $08C690       ; Select the charged pull animation $09.
01:A7BC   8   8   RTS
```

### 01:A7BD

Charged vertical-contact and timeout reversal.

```asm
; Source    M   X   Instruction       Interpretation
01:A7BD   8   8   LDA $2B
01:A7BF   8   8   BIT #$0C
01:A7C1   8   8   BNE $01:A7C7      ; Any bit in $0C skips the decrement and reverses.
01:A7C3   8   8   DEC $37           ; Decrement the remaining extension budget.
01:A7C5   8   8   BNE $01:A7D8      ; Any nonzero remainder goes directly to motion without consulting Shot.
01:A7C7   8   8   LDA #$04
01:A7C9   8   8   STA $02           ; Enter return phase $04.
01:A7CB   8   8   REP #$20
01:A7CD  16   8   LDA $1A
01:A7CF  16   8   EOR #$FFFF        ; Complement and increment the velocity word.
01:A7D2  16   8   INC A
01:A7D3  16   8   STA $1A           ; Store its negative without stepping.
01:A7D5  16   8   SEP #$20
01:A7D7   8   8   RTS
```

### 01:A7D8

Charged extension step.

```asm
; Source    M   X   Instruction       Interpretation
01:A7D8   8   8   JSL $00D9E3       ; Move by the signed horizontal velocity.
01:A7DC   8   8   JSL $08C673       ; Advance the animation.
01:A7E0   8   8   JSL $08CD5E       ; Probe terrain for the next decision.
01:A7E4   8   8   RTS
```

### 01:A7E5

First eligible charged pickup phase.

```asm
; Source    M   X   Instruction       Interpretation
01:A7E5   8   8   JSR $9C3A         ; Try attachment only after extension has ended.
01:A7E8   8   8   BEQ $01:A7EF      ; When no item was attached, branch to motion at $A7EF.
01:A7EA   8   8   LDA #$08
01:A7EC   8   8   STA $02           ; Switch to carry and keep the existing return velocity.
01:A7EE   8   8   RTS
```

### 01:A7EF

Charged empty return.

```asm
; Source    M   X   Instruction       Interpretation
01:A7EF   8   8   JSL $00D9E3       ; Move first.
01:A7F3   8   8   JSR $9B6C         ; Test crossing before the player-follow adjustment.
01:A7F6   8   8   BEQ $01:A7FC      ; Z set means continue next update.
01:A7F8   8   8   LDA #$0A
01:A7FA   8   8   STA $01           ; Select cleanup on a crossing.
01:A7FC   8   8   RTS
```

### 01:A848

Charged attached return.

```asm
; Source    M   X   Instruction       Interpretation
01:A848   8   8   REP #$30          ; Use M16/X16 for item writes.
01:A84A  16  16   LDX $3D           ; Read the saved item-slot address.
01:A84C  16  16   LDA $05
01:A84E  16  16   STA $0005,X       ; Write integer X before advancing the hook.
01:A851  16  16   LDA $08
01:A853  16  16   STA $0008,X       ; Copy integer Y at the same pre-step position.
01:A856  16  16   SEP #$30          ; Restore M8/X8.
01:A858   8   8   JSL $00D9E3       ; Advance only after both item writes.
01:A85C   8   8   JSR $9B6C         ; Check for crossing.
01:A85F   8   8   BEQ $01:A865      ; Stay attached while Z is set.
01:A861   8   8   LDA #$0A
01:A863   8   8   STA $01           ; Request cleanup.
01:A865   8   8   RTS
```

### 01:A866

Charged reflection prefix and common hit recovery.

```asm
; Source    M   X   Instruction       Interpretation
01:A866   8   8   LDA #$07
01:A868   8   8   JSL $08DFF5       ; Reflection sends request $07 before joining regular impact recovery.
01:A86C   8   8   LDA #$02          ; Routine $04 enters directly here.
01:A86E   8   8   STA $01           ; Resume active processing.
01:A870   8   8   LDA $3F           ; Read the previously committed post-dispatch phase.
01:A872   8   8   STA $02           ; Restore that phase before the debit and subsequent active dispatch.
```

### 01:A899

End of the charged hit path after the resource debit.

```asm
; Source    M   X   Instruction       Interpretation
01:A899   8   8   JMP $A733         ; Jump back to the charged active guard in the same invocation.
```

### 00:D9E3

Common fixed-point X step, nonnegative completion.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP               ; Save caller flags, including widths.
00:D9E4   8   8   REP #$21          ; Clear M and carry for a 16-bit add.
00:D9E6  16   8   LDA $04           ; Read fractional X and the low integer byte together.
00:D9E8  16   8   ADC $1A           ; Add the two velocity bytes.
00:D9EA  16   8   STA $04           ; Write the low word of the 24-bit coordinate.
00:D9EC  16   8   SEP #$20          ; Switch to 8-bit A without disturbing carry.
00:D9EE   8   8   BIT $1B           ; BIT transfers velocity sign into N and preserves carry.
00:D9F0   8   8   BMI $00:D9FA      ; Negative velocity needs an $FF high extension byte.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; For nonnegative velocity add only carry to the top coordinate byte.
00:D9F6   8   8   STA $06           ; Finish the 24-bit position.
00:D9F8   8   8   PLP               ; Restore caller status.
```

### 00:D9F9

Positive branch exit following PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; Return to the M8/X8 hook path.
```

### 00:D9FA

Negative step completion.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Add $FF plus carry, subtracting one when the low word did not carry.
00:D9FE   8   8   STA $06           ; Write the high coordinate byte.
00:DA00   8   8   PLP               ; Restore the original status.
```

### 00:DA01

Negative branch exit following PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; Return with the same widths as the calling chain handler.
```

### 01:9A4D

Apply player motion to integer X after the selected phase completes.

```asm
; Source    M   X   Instruction       Interpretation
01:9A4D   8   8   REP #$20
01:9A4F  16   8   LDA $09DD
01:9A52  16   8   SEC
01:9A53  16   8   SBC $09FA         ; Subtract the player's prior integer X from the current X.
01:9A56  16   8   CLC
01:9A57  16   8   ADC $05           ; Add that displacement to the stepped hook.
01:9A59  16   8   STA $05           ; Write only integer X, preserving +$04.
01:9A5B  16   8   LDX #$00
01:9A5D  16   8   SEC
01:9A5E  16   8   SBC $22           ; Compare against the reference at +$22, not against the muzzle.
01:9A60  16   8   BPL $01:9A67      ; Nonnegative displacement needs no magnitude conversion.
01:9A62  16   8   INX               ; Remember a negative displacement in X.
01:9A63  16   8   EOR #$FFFF
01:9A66  16   8   INC A
01:9A67  16   8   CMP #$000C
01:9A6A  16   8   BCC $01:9A7B      ; Unsigned magnitude below 12 leaves the candidate unchanged.
01:9A6C  16   8   LDA #$000C
01:9A6F  16   8   TXY
01:9A70  16   8   BEQ $01:9A76      ; X equal to zero selects positive 12, otherwise negate it.
01:9A72  16   8   EOR #$FFFF
01:9A75  16   8   INC A
01:9A76  16   8   CLC
01:9A77  16   8   ADC $22           ; Add the signed limit to the reference.
01:9A79  16   8   STA $05           ; Replace the candidate with the clamped integer X.
01:9A7B  16   8   SEP #$20          ; Return to M8.
01:9A7D   8   8   RTS
```

### 01:9B1D

Signal rope termination on crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:9B1D  16   8   REP #$20          ; Force 16-bit A for the sentinel.
01:9B1F  16   8   LDA #$FFFF
01:9B22  16   8   STA $7FB800       ; Publish $FFFF to the shared rope Y word.
01:9B26  16   8   SEP #$20          ; Return in M8, even to a 16-bit caller.
01:9B28   8   8   RTS
```

### 01:9B29

Compute current gun X, returning M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
01:9B29   8   8   LDX $1F44         ; Read the current pose offset as a byte index.
01:9B2C   8   8   LDA $B5F6,X       ; Read the unsigned X magnitude from DBR:$B5F6 plus the index.
01:9B2F   8   8   STA $0000         ; Place the low byte in absolute scratch.
01:9B32   8   8   STZ $0001         ; Zero-extend before selecting sign.
01:9B35   8   8   REP #$20          ; Widen A for the signed offset and integer position.
01:9B37  16   8   LDA $0000
01:9B3A  16   8   BIT $37           ; BIT spans countdown +$37 and facing +$38. V reads bit 6 of +$38, independent of countdown.
01:9B3C  16   8   BVS $01:9B42      ; Right-facing gun uses positive magnitude. Left-facing negates the word.
01:9B3E  16   8   EOR #$FFFF
01:9B41  16   8   INC A
01:9B42  16   8   CLC
01:9B43  16   8   ADC $09DD         ; Add the signed offset to the player's current integer X.
01:9B46  16   8   RTS               ; Return the 16-bit sum in A without narrowing.
```

### 01:9B6C

Entry to the shared crossing test.

```asm
; Source    M   X   Instruction       Interpretation
01:9B6C   8   8   JSR $9B29         ; The gun calculation returns M16. Decode the following stores and comparisons accordingly.
```

### 01:9B6F

Negative velocity includes equality at the muzzle.

```asm
; Source    M   X   Instruction       Interpretation
01:9B6F  16   8   STA $0000         ; Save gun X in absolute scratch.
01:9B72  16   8   LDA $1A           ; Read the full signed velocity.
01:9B74  16   8   BPL $01:9B7F      ; Nonnegative velocity uses the opposite predicate at $9B7F.
01:9B76  16   8   LDA $0000
01:9B79  16   8   CMP $05           ; CMP computes flags for the wrapped word gunX minus hookX.
01:9B7B  16   8   BPL $01:9B86      ; If N is clear, including exact equality, a left-moving hook has arrived.
01:9B7D  16   8   BRA $01:9B8E      ; Otherwise return Z set to continue.
```

### 01:9B7F

Nonnegative velocity excludes equality at the muzzle.

```asm
; Source    M   X   Instruction       Interpretation
01:9B7F  16   8   LDA $0000
01:9B82  16   8   CMP $05           ; Again compare integer gun X against hook X.
01:9B84  16   8   BPL $01:9B8E      ; N clear, including equality, keeps a right-moving hook active.
01:9B86  16   8   JSR $9B1D         ; N set from $9B82 or N clear from $9B79 signals rope termination. The helper returns M8.
```

### 01:9B89

Crossed result.

```asm
; Source    M   X   Instruction       Interpretation
01:9B89   8   8   SEP #$20          ; Explicitly ensure M8 following the sentinel write.
01:9B8B   8   8   LDA #$01          ; Return A=1 and Z clear so the caller schedules cleanup.
01:9B8D   8   8   RTS
```

### 01:9B8E

Continue result.

```asm
; Source    M   X   Instruction       Interpretation
01:9B8E  16   8   SEP #$22          ; SEP #$22 sets M and Z together. The caller branches on Z, without needing A=0.
01:9B90   8   8   RTS
```

### 01:9C3A

Pickup scan from the first of sixteen candidate slots.

```asm
; Source    M   X   Instruction       Interpretation
01:9C3A   8   8   REP #$10          ; Widen X and Y, retaining M8.
01:9C3C   8  16   LDX #$1518        ; First candidate slot is $1518.
01:9C3F   8  16   SEP #$20          ; Reset M8 after each 16-bit stride.
01:9C41   8  16   LDA $0000,X
01:9C44   8  16   BEQ $01:9C5B      ; Skip inactive slots.
01:9C46   8  16   JSR $9C6A         ; Check the type in the candidate's +$0A byte.
01:9C49   8  16   BNE $01:9C5B      ; Skip types other than $01, $02 and $04.
01:9C4B   8  16   JSL $08D865       ; Call the shared overlap test with the candidate in X.
01:9C4F   8  16   BCC $01:9C5B      ; Clear carry rejects the overlap.
01:9C51   8  16   STX $3D           ; Store the first accepted 16-bit address in the hook link.
01:9C53   8  16   LDA #$01
01:9C55   8  16   STA $0028,X       ; Set the candidate's attachment byte to 1.
01:9C58   8  16   SEP #$30          ; Restore M8/X8 while preserving Z clear from LDA #$01.
01:9C5A   8   8   RTS
```

### 01:9C5B

Advance candidate address, or report no match.

```asm
; Source    M   X   Instruction       Interpretation
01:9C5B   8  16   REP #$21          ; Clear carry and M, keeping X16.
01:9C5D  16  16   TXA
01:9C5E  16  16   ADC #$0030        ; Advance $30 bytes per candidate.
01:9C61  16  16   TAX
01:9C62  16  16   CMP #$1818
01:9C65  16  16   BCC $01:9C3F      ; Scan through $17E8, stopping before $1818.
01:9C67  16  16   SEP #$32          ; Set the M, X and Z flags to report an unambiguous miss.
01:9C69   8   8   RTS
```

### 01:9C6A

Accepted pickup ID predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:9C6A   8  16   LDA $000A,X       ; Read the prospective item's type byte with 16-bit X.
01:9C6D   8  16   CMP #$01
01:9C6F   8  16   BEQ $01:9C79      ; Type $01 returns immediately with Z set.
01:9C71   8  16   CMP #$02
01:9C73   8  16   BEQ $01:9C79      ; Type $02 likewise succeeds.
01:9C75   8  16   CMP #$04
01:9C77   8  16   BEQ $01:9C79      ; Zero branch displacement means both paths reach RTS. The caller consumes the final comparison's Z for $04.
01:9C79   8  16   RTS
```

## Sources

- `docs/parity/x2-strike-chain/README.md`
- `EnemyExtractor/PlayerWeaponExtractor.StrikeChain.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp.Tests/X2StrikeChainTests.cs`

## Open questions

- No emulator or managed tests were run in this static review. The existing charged-impact test advances once in stable phase $02 before impact. Check a hit immediately after phase $00 to $02 and $02 to $04, and compare the next direction, timer and saved phase with the ROM.
- The active scan snapshots before dispatch. The alternate $00:D0D0 call can bypass that snapshot for slots with bit 7 set. Which gameplay conditions route a live chain through that path is unverified.
- The full wall-pull handler, overlap geometry, contact generation, item release and resource accounting are outside this review. Gun offsets assume the normal data bank and pose index. No bounds on that index are inferred.
- Gun equality should stop the negative-velocity return and let the nonnegative return advance once more under stationary conditions. Test both directions with equal integer positions, retained fractional X and a moving player.
