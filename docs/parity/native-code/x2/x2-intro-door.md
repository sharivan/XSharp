# X2 — Intro horizontal hatch, item scheduling and player action handoff

Static X2 USA analysis of stage 00 event 71, type 0 ID $06. The hatch promotes its own status to $FF as it sets $1F28. The held item loop still runs negative-status slots, while positive-status slots skip normal logic. Opening requests scroll Y from saved Y + 8 to $0510. Crossing integrates the player before comparing camera Y with the live minimum. Closing restores the saved speed but can replace the saved action request with $9E before player dispatch. The player action gate can defer either request. The item loops force 8-bit A and indexes at $00CFA7 and $00CFC9. The hatch uses local REP and SEP pairs, including 16-bit X for contact and 16-bit A for positions. The bank 08 player path uses byte actions and immediate masks. PHP and PLP wrappers here are entered with 8-bit A and indexes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item slot DP, $1518 + $30 times slot | +$00 | 1 | Sixteen slots indexed 0 through 15. Zero is inactive, bit 7 enables logic during held processing. The admitted hatch writes $FF. | `00:CFA9`, `00:CFCB`, `01:DD2D` |
| Item slot DP | +$01 | 1 | Hatch mode in even byte offsets $00, $02, $04, $06 and $08. | `01:DC93`, `01:DCA5`, `01:DD31`, `01:DD61`, `01:DD9B` |
| Item slot DP | +$08 | 2 | Integer Y in pixels. The closing display shifts by 16 while the saved origin remains fixed. | `00:CFF7`, `01:DCBB`, `01:DDA5` |
| Item slot DP | +$0A | 1 | Type 0 item ID. Doubling ID $06 selects the hatch wrapper. | `00:D001` |
| Item slot DP | +$0B | 1 | Parameter $80 for this event. Bit 7 selects the close cue. The open-map helper uses the lower seven bits. | `01:DDA9` |
| Item slot DP | +$0F | 1 | Script marker. Bit 7 admits each transition out of an animation wait. | `01:DD53`, `01:DDBF` |
| Item slot DP | +$1A | 2 | Original integer Y, 759 at event 71. Used for both the minimum scroll request and closing displacement. | `01:DCBD`, `01:DD6B`, `01:DD9F` |
| Item slot DP | +$1C | 2 | Saved player Y speed, signed 8.8. Only restored after the closing marker. | `01:DCF2`, `01:DDE7` |
| Item slot DP | +$20 | 2 | Contact descriptor word $E361. Bank 06 has signed zero offsets and unsigned radii 12 and 13 for this hatch. | `01:DCC2`, `01:DCE0` |
| WRAM | $1F25 | 6 | Six one-byte hold flags set to one on initial admission and cleared together at release. The fourth byte $1F28 chooses which item loop tail continues. | `01:DD09`, `01:DD12`, `01:DD18`, `00:CFB0`, `00:CFDE`, `01:DDD3`, `01:DDDC`, `01:DDE2` |
| WRAM | $1E60 | 2 | Current integer scroll Y in pixels. Exact equality after player motion permits closing. | `01:DD89` |
| WRAM | $1E78 | 2 | Requested minimum scroll Y in pixels, re-read during crossing. | `01:DD71`, `01:DD8C` |
| WRAM | $1E7E | 2 | Requested maximum scroll Y in pixels, set to $0510. | `01:DD77` |
| Player DP $09D8 | +$02 | 1 | Current action at $09DA. Even byte offset into the bank 08 dispatch table. | `08:DC67`, `08:95E9`, `08:B99E`, `08:C664`, `08:962F` |
| Player DP $09D8 | +$03 | 1 | Current step at $09DB, reset when an action is installed and optionally replaced by the saved byte. | `08:DC7E`, `08:C666`, `08:962B`, `08:A73E`, `08:A757`, `08:A763` |
| Player DP $09D8 | +$07 | 3 | Y coordinate with fraction at $09DF and integer word at $09E0. Integration subtracts sign-extended velocity with borrow. | `00:DA05`, `00:DA0A`, `00:DA16`, `00:DA1E` |
| Player DP $09D8 | +$1C | 2 | Vertical speed at $09F4. The door installs $FF40, producing +0.75 pixel per integration. | `01:DCEF`, `01:DD68`, `00:DA08`, `00:DA0E`, `01:DDE9` |
| Player DP $09D8 | +$27 | 1 | HP at $09FF. Release tests only the low seven bits. | `08:DCDD`, `08:DCE0` |
| Player DP $09D8 | +$30 | 1 | Admission blocker at $0A08, bypassed by a nonzero blink timer. The replacement request clears it. | `01:DCD1`, `08:95F7`, `08:DCF8` |
| Player DP $09D8 | +$5E | 1 | Bit 2 chooses step 4 over step 2 on entry to action $1E. | `08:A74F`, `08:A751` |
| Player DP $09D8 | +$6A | 1 | Saved action byte at $0A42. A pending request supersedes the current action when entering a new hold. | `08:DC76`, `08:DC7B`, `08:DC9F` |
| Player DP $09D8 | +$6B | 1 | Blink timer at $0A43. Active $18 bypasses its decrement in the normal player update. | `01:DCD6`, `08:95DF`, `08:95EF` |
| Player DP $09D8 | +$6E | 1 | Byte at $0A46 set to 1 on a new hold, cleared by restore, then set to $80 if the replacement path runs. | `08:DC86`, `08:DCAC`, `08:DCF5` |
| Player DP $09D8 | +$A3 | 1 | Pending action at $0A7B. Bit 7 requests a change, bits 0 through 6 identify the action. Rejected requests survive this dispatch. | `08:DC6E`, `08:DC8B`, `08:DC97`, `08:DCA4`, `08:DCED`, `08:9611`, `08:962D` |
| Player DP $09D8 | +$A5 | 1 | Flags at $0A7D. Bit 7 requests saved-step restoration. On a living release, bit 4 suppresses the replacement and causes bit 5 to be set. | `08:DC90`, `08:DCA9`, `08:DCE4`, `08:DCF2`, `08:DCFE`, `08:9621`, `08:9627` |
| Player DP $09D8 | +$A6 | 1 | Saved step at $0A7E. Zero for a saved pending action. Otherwise the interrupted step is kept. | `08:DC73`, `08:DC81`, `08:9629` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CFAE` | `F1 CF` | `00` | `00:CFF1` | `00:CFAD` | Normal slot call with a coordinate snapshot. |
| `00:CFD2` | `FB CF` | `00` | `00:CFFB` | `00:CFD1` | Negative-status held slot enters directly at the common dispatch. |
| `00:F5A6` | `EA F5` | `00` | `00:F5EA` | `00:D005` | Bank 00 type 0 table $F59A plus 2 times ID $06. |
| `00:F5EB` | `93 DC 01` | encoded | `01:DC93` | `00:F5EA` | Long entry into the horizontal hatch dispatcher. |
| `01:DC99` | `A3 DC` | `01` | `01:DCA3` | `01:DC95` | Bank 01 table at $DC99, mode $00 to initialize. Five local words indexed by byte offset. |
| `01:DC9B` | `D1 DC` | `01` | `01:DCD1` | `01:DC95` | Bank 01 table at $DC99, mode $02 to test admission. Five local words indexed by byte offset. |
| `01:DC9D` | `4F DD` | `01` | `01:DD4F` | `01:DC95` | Bank 01 table at $DC99, mode $04 to open. Five local words indexed by byte offset. |
| `01:DC9F` | `7D DD` | `01` | `01:DD7D` | `01:DC95` | Bank 01 table at $DC99, mode $06 to cross. Five local words indexed by byte offset. |
| `01:DCA1` | `BB DD` | `01` | `01:DDBB` | `01:DC95` | Bank 01 table at $DC99, mode $08 to close. Five local words indexed by byte offset. |
| `01:DCE1` | `65 D8 08` | encoded | `08:D865` | `01:DCE0` | Overlap routine receiving the player slot in 16-bit X. |
| `01:DCEA` | `64 DC 08` | encoded | `08:DC64` | `01:DCE9` | Queue the hold. |
| `01:DD34` | `92 DE` | `01` | `01:DE92` | `01:DD33` | Open the hatch maps on admission. |
| `01:DD5D` | `92 DE` | `01` | `01:DE92` | `01:DD5C` | Refresh the same open pattern on the marker. |
| `01:DD83` | `02 DA 00` | encoded | `00:DA02` | `01:DD82` | Run the shared vertical integrator with player DP. |
| `01:DDC9` | `F3 DD` | `01` | `01:DDF3` | `01:DDC8` | Restore the closed maps. |
| `01:DDCC` | `9C DC 08` | encoded | `08:DC9C` | `01:DDCB` | Queue saved action and step. |
| `01:DDD0` | `DD DC 08` | encoded | `08:DCDD` | `01:DDCF` | Conditionally override the queued request. |
| `08:9616` | `9E B9` | `08` | `08:B99E` | `08:9615` | Check whether the action can be installed. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | Install the action and reset the step. |
| `08:964C` | `34 A7` | `08` | `08:A734` | `08:9631` | Bank 08 action table $9634 plus byte offset $18. The held action returns immediately. |
| `08:9652` | `3E A7` | `08` | `08:A73E` | `08:9631` | Bank 08 action table $9634 plus byte offset $1E. Dispatch again by step. |
| `08:A743` | `49 A7` | `08` | `08:A749` | `08:A740` | First local word at $A743, selected by step zero after a replacement request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CFA1

Normal item scan and switch to held processing.

```asm
; Source    M   X   Instruction       Interpretation
00:CFA1   8   8   REP #$20          ; Force word A to load the first slot address. Entry widths do not affect this REP or the following TCD.
00:CFA3  16   8   LDA #$1518
00:CFA6  16   8   TCD               ; Set DP to the current slot. Both loops traverse $1518 through $17E8 in $30-byte steps.
00:CFA7  16   8   SEP #$30          ; Force byte A, X and Y before reading slot state.
00:CFA9   8   8   LDA $00
00:CFAB   8   8   BEQ $00:CFB0      ; Skip empty slots but still sample the current hold byte.
00:CFAD   8   8   JSR $CFF1         ; Snapshot coordinates and run the item by type.
00:CFB0   8   8   LDA $1F28
00:CFB3   8   8   BNE $00:CFDE      ; If this item just asserted the hold, continue through the held loop tail.
00:CFB5   8   8   REP #$21          ; Widen A and clear carry for DP + $30.
00:CFB7  16   8   TDC
00:CFB8  16   8   ADC #$0030
00:CFBB  16   8   CMP #$1818
00:CFBE  16   8   BCC $00:CFA6      ; Continue normal processing while the next DP is below $1818.
00:CFC0  16   8   SEP #$30
00:CFC2   8   8   RTS
```

### 00:CFC3

Held item scan and negative-status exemption.

```asm
; Source    M   X   Instruction       Interpretation
00:CFC3   8   8   REP #$20          ; Load the same first slot as the normal scan.
00:CFC5  16   8   LDA #$1518
00:CFC8  16   8   TCD
00:CFC9  16   8   SEP #$30          ; Force byte widths for the held scan too.
00:CFCB   8   8   LDA $00
00:CFCD   8   8   BEQ $00:CFDE      ; Status zero bypasses both action and visibility paths.
00:CFCF   8   8   BPL $00:CFD6      ; A positive status takes only the conditional display path.
00:CFD1   8   8   JSR $CFFB         ; A negative status still dispatches logic, skipping the normal coordinate snapshot. The admitted hatch stores $FF.
00:CFD4   8   8   BRA $00:CFDE      ; Recheck the hold after this action.
```

### 00:CFD6

Held display path and return to normal processing.

```asm
; Source    M   X   Instruction       Interpretation
00:CFD6   8   8   LDA $0E
00:CFD8   8   8   BPL $00:CFDE      ; Skip the display call when +$0E bit 7 is clear.
00:CFDA   8   8   JSL $00D834       ; Process the visible positive-status slot without invoking its type handler.
00:CFDE   8   8   LDA $1F28
00:CFE1   8   8   BEQ $00:CFB0      ; If the hold cleared, switch back through the normal tail before advancing DP.
00:CFE3   8   8   REP #$21          ; Clear carry and widen A for the held loop increment.
00:CFE5  16   8   TDC
00:CFE6  16   8   ADC #$0030
00:CFE9  16   8   CMP #$1818
00:CFEC  16   8   BCC $00:CFC8      ; Continue at the held TCD for the next of 16 slots.
00:CFEE  16   8   SEP #$30
00:CFF0   8   8   RTS
```

### 00:CFF1

Normal snapshot and common type dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:CFF1   8   8   REP #$20
00:CFF3  16   8   LDA $05
00:CFF5  16   8   STA $22           ; Save integer X before the normal action.
00:CFF7  16   8   LDA $08
00:CFF9  16   8   STA $24           ; Save integer Y. Held dispatch enters immediately after this store.
00:CFFB  16   8   SEP #$20          ; Common entry forces byte A. Both callers selected byte indexes.
00:CFFD   8   8   LDA #$80
00:CFFF   8   8   TRB $0E           ; Clear bit 7 of the slot display flag before running logic.
00:D001   8   8   LDA $0A
00:D003   8   8   ASL A             ; Double the byte ID for a local word table. ID $06 gives offset $0C.
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; Tail-dispatch through bank 00. The wrapper RTS returns to the active scan.
```

### 00:F5EA

Type 0 item $06 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F5EA   8   8   JSL $01DC93       ; Call the horizontal hatch in bank 01.
00:F5EE   8   8   RTS
```

### 01:DC93

Hatch mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:DC93   8   8   LDX $01           ; Use +$01 as a byte offset, already even.
01:DC95   8   8   JSR ($DC99,X)     ; Call one of five words in bank 01. No local bounds check.
01:DC98   8   8   RTL
```

### 01:DCA3

Initialize the contact and mode fields.

```asm
; Source    M   X   Instruction       Interpretation
01:DCA3   8   8   LDA #$02
01:DCA5   8   8   STA $01           ; Enter mode $02 for the next dispatch.
01:DCA7   8   8   LDA $7F8238
01:DCAB   8   8   STA $18           ; Copy the first slot attribute from the long-address table.
01:DCAD   8   8   LDA $7F8338
01:DCB1   8   8   ORA #$20
01:DCB3   8   8   STA $11           ; Install the second attribute with bit 5 set.
01:DCB5   8   8   LDA #$04
01:DCB7   8   8   STA $12           ; Initialize +$12 to 4.
01:DCB9   8   8   REP #$20
01:DCBB  16   8   LDA $08
01:DCBD  16   8   STA $1A           ; Keep original integer Y across the later sprite displacement.
01:DCBF  16   8   LDA #$E361
01:DCC2  16   8   STA $20           ; Bind the $E361 contact descriptor in the bank 06 data layout.
01:DCC4  16   8   SEP #$20
01:DCC6   8   8   LDA #$1B
01:DCC8   8   8   STA $16           ; Set assembly index $1B.
01:DCCA   8   8   LDA #$02
01:DCCC   8   8   JSL $08C690       ; Select script 2.
01:DCD0   8   8   RTS
```

### 01:DCD1

Admission predicate and overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:DCD1   8   8   LDA $0A08
01:DCD4   8   8   BEQ $01:DCDB      ; With player +$30 clear, test overlap immediately.
01:DCD6   8   8   LDA $0A43
01:DCD9   8   8   BEQ $01:DCE8      ; Otherwise a zero blink timer prevents admission.
01:DCDB   8   8   REP #$10
01:DCDD   8  16   LDX #$09D8        ; Pass the full player slot address in X.
01:DCE0   8  16   JSL $08D865       ; Test the current player descriptor against the hatch descriptor.
01:DCE4   8  16   SEP #$10
01:DCE6   8   8   BCS $01:DCE9      ; Carry set admits the player. SEP #$10 preserved carry.
01:DCE8   8   8   RTS
```

### 01:DCE9

Request a hold, preserve motion and keep the hatch running.

```asm
; Source    M   X   Instruction       Interpretation
01:DCE9   8   8   JSL $08DC64       ; Request player action $18 unless already held.
01:DCED   8   8   REP #$20
01:DCEF  16   8   LDA $09F4
01:DCF2  16   8   STA $1C           ; Copy native player Y speed before the opening sequence.
01:DCF4  16   8   REP #$30
01:DCF6  16  16   LDA $0A0B
01:DCF9  16  16   CLC
01:DCFA  16  16   ADC #$0100
01:DCFD  16  16   TAY
01:DCFE  16  16   JSL $018011       ; Pass Y = word at $0A0B + $0100 to the bank 01 helper.
01:DD02  16  16   SEP #$30
01:DD04   8   8   LDA #$01
01:DD06   8   8   TSB $09E6         ; Set bit 0 of player +$0E.
01:DD09   8   8   STA $1F25         ; Write one to each of six consecutive hold bytes.
01:DD0C   8   8   STA $1F26
01:DD0F   8   8   STA $1F27
01:DD12   8   8   STA $1F28         ; Select held item processing at the next loop-tail test.
01:DD15   8   8   STA $1F29
01:DD18   8   8   STA $1F2A
01:DD1B   8   8   JSL $08DDF6       ; Clear the enemy pool.
01:DD1F   8   8   JSL $08DF05       ; Clear hostile shots.
01:DD23   8   8   JSL $08DEE9       ; Clear effects.
01:DD27   8   8   JSL $08DF21       ; Clear player shot slots and reset weapon state.
01:DD2B   8   8   LDA #$FF
01:DD2D   8   8   STA $00           ; Make slot status negative. The held loop continues to dispatch this hatch.
01:DD2F   8   8   LDA #$04
01:DD31   8   8   STA $01           ; Enter opening mode $04.
01:DD33   8   8   JSR $DE92         ; Write the open pattern at the saved origin.
01:DD36   8   8   JSL $00D859       ; Refresh visibility from scroll-relative coordinates.
01:DD3A   8   8   LDY #$01
01:DD3C   8   8   LDA #$F6
01:DD3E   8   8   JSL $0084FB       ; Submit command $F6 with Y = 1.
01:DD42   8   8   LDA #$F1
01:DD44   8   8   JSL $0084FB       ; Submit command $F1.
01:DD48   8   8   LDA #$36
01:DD4A   8   8   JSL $008549       ; Submit the opening cue $36.
01:DD4E   8   8   RTS
```

### 01:DD4F

Wait for the opening marker.

```asm
; Source    M   X   Instruction       Interpretation
01:DD4F   8   8   JSL $08C673       ; Advance the current script.
01:DD53   8   8   LDA $0F
01:DD55   8   8   BMI $01:DD5C      ; Bit 7 of +$0F ends this wait.
01:DD57   8   8   JSL $00D859       ; Refresh visibility on unmarked updates.
01:DD5B   8   8   RTS
```

### 01:DD5C

Set vertical crossing targets.

```asm
; Source    M   X   Instruction       Interpretation
01:DD5C   8   8   JSR $DE92         ; Repeat the open map write on the marker.
01:DD5F   8   8   LDA #$06
01:DD61   8   8   STA $01           ; Select crossing mode $06.
01:DD63   8   8   REP #$20
01:DD65  16   8   LDA #$FF40
01:DD68  16   8   STA $09F4         ; Install signed 8.8 speed $FF40. Subtracting it advances Y by 192 subpixels.
01:DD6B  16   8   LDA $1A
01:DD6D  16   8   CLC
01:DD6E  16   8   ADC #$0008
01:DD71  16   8   STA $1E78         ; Request minimum scroll Y = saved hatch Y + 8, giving 767 here.
01:DD74  16   8   LDA #$0510
01:DD77  16   8   STA $1E7E         ; Request maximum scroll Y = 1296. Neither horizontal limit is written.
01:DD7A  16   8   SEP #$20
01:DD7C   8   8   RTS
```

### 01:DD7D

Move before testing exact scroll equality.

```asm
; Source    M   X   Instruction       Interpretation
01:DD7D   8   8   PHD
01:DD7E   8   8   PEA $09D8
01:DD81   8   8   PLD               ; Switch DP from the hatch to player $09D8.
01:DD82   8   8   JSL $00DA02       ; Integrate Y even on the update that will start closing.
01:DD86   8   8   PLD               ; Restore hatch DP before reading its fields.
01:DD87   8   8   REP #$20
01:DD89  16   8   LDA $1E60
01:DD8C  16   8   CMP $1E78         ; Compare current scroll Y against the live request.
01:DD8F  16   8   SEP #$20
01:DD91   8   8   BNE $01:DDB3      ; Any inequality leaves mode $06 unchanged. SEP #$20 preserved Z.
01:DD93   8   8   LDA #$03
01:DD95   8   8   JSL $08C690       ; Select closing script 3.
01:DD99   8   8   LDA #$08
01:DD9B   8   8   STA $01           ; Enter mode $08.
01:DD9D   8   8   REP #$20
01:DD9F  16   8   LDA $1A
01:DDA1  16   8   CLC
01:DDA2  16   8   ADC #$0010
01:DDA5  16   8   STA $08           ; Displace hatch Y by 16 from the saved origin.
01:DDA7  16   8   SEP #$20
01:DDA9   8   8   LDA $0B
01:DDAB   8   8   BPL $01:DDB4      ; Parameter bit 7 clear chooses the alternate cue.
01:DDAD   8   8   LDA #$37
01:DDAF   8   8   JSL $008549       ; The Intro parameter $80 selects cue $37.
01:DDB3   8   8   RTS
```

### 01:DDB4

Alternate close cue.

```asm
; Source    M   X   Instruction       Interpretation
01:DDB4   8   8   LDA #$36
01:DDB6   8   8   JSL $008549       ; Submit $36 if the high parameter bit is clear.
01:DDBA   8   8   RTS
```

### 01:DDBB

Wait for the closing marker.

```asm
; Source    M   X   Instruction       Interpretation
01:DDBB   8   8   JSL $08C673       ; Advance the closing script.
01:DDBF   8   8   LDA $0F
01:DDC1   8   8   BMI $01:DDC8      ; A negative marker takes the release path.
01:DDC3   8   8   JSL $00D859       ; Refresh visibility while waiting.
01:DDC7   8   8   RTS
```

### 01:DDC8

Release the player and retire the hatch.

```asm
; Source    M   X   Instruction       Interpretation
01:DDC8   8   8   JSR $DDF3         ; Restore both rows using the original Y.
01:DDCB   8   8   JSL $08DC9C       ; Queue the saved action and arm step restoration.
01:DDCF   8   8   JSL $08DCDD       ; Immediately reconsider that request using HP and player +$A5 bit 4.
01:DDD3   8   8   STZ $1F25         ; Clear the same six hold bytes used on admission.
01:DDD6   8   8   STZ $1F26
01:DDD9   8   8   STZ $1F27
01:DDDC   8   8   STZ $1F28         ; The item loop can return to normal dispatch for the following slot.
01:DDDF   8   8   STZ $1F29
01:DDE2   8   8   STZ $1F2A
01:DDE5   8   8   REP #$20
01:DDE7  16   8   LDA $1C
01:DDE9  16   8   STA $09F4         ; Restore saved Y speed independently of which action request survived.
01:DDEC  16   8   SEP #$20
01:DDEE   8   8   JSL $00DB5C       ; Retire this hatch after the restoration.
01:DDF2   8   8   RTS
```

### 00:DA02

Signed Y integration through player DP.

```asm
; Source    M   X   Instruction       Interpretation
00:DA02   8   8   PHP               ; Save caller widths for the return through either sign path.
00:DA03   8   8   REP #$20
00:DA05  16   8   LDA $07
00:DA07  16   8   SEC
00:DA08  16   8   SBC $1C           ; Subtract the 8.8 speed from the fraction and low integer byte.
00:DA0A  16   8   STA $07           ; Retain the fractional remainder. Carry still records the low-word borrow.
00:DA0C  16   8   SEP #$20
00:DA0E   8   8   BIT $1D
00:DA10   8   8   BMI $00:DA1A      ; Test the sign of the speed high byte without disturbing carry.
00:DA12   8   8   LDA $09
00:DA14   8   8   SBC #$00          ; Nonnegative speed uses $00 as the sign extension.
00:DA16   8   8   STA $09           ; Update the high position byte with borrow.
00:DA18   8   8   PLP
```

### 00:DA19

Nonnegative speed return.

```asm
; Source    M   X   Instruction       Interpretation
00:DA19   8   8   RTL               ; Caller widths restored by PLP.
```

### 00:DA1A

Negative speed high-byte correction.

```asm
; Source    M   X   Instruction       Interpretation
00:DA1A   8   8   LDA $09
00:DA1C   8   8   SBC #$FF          ; The hatch uses this $FF sign extension. Add one to the high byte only when the low subtraction had no borrow.
00:DA1E   8   8   STA $09           ; Complete the 24-bit position update.
00:DA20   8   8   PLP
```

### 00:DA21

Negative speed return.

```asm
; Source    M   X   Instruction       Interpretation
00:DA21   8   8   RTL               ; Return to the hatch with its original status flags.
```

### 08:DC64

Hold entry with an existing request.

```asm
; Source    M   X   Instruction       Interpretation
08:DC64   8   8   PHP
08:DC65   8   8   SEP #$30          ; Both action and request are bytes.
08:DC67   8   8   LDA $09DA
08:DC6A   8   8   CMP #$18
08:DC6C   8   8   BEQ $08:DC95      ; An already active $18 uses a separate cancellation path.
08:DC6E   8   8   LDX $0A7B
08:DC71   8   8   BPL $08:DC7B      ; No pending high bit means save the current action and step instead.
08:DC73   8   8   STZ $0A7E         ; A pending request takes precedence and receives a saved step of zero.
08:DC76   8   8   STX $0A42         ; Preserve the full pending byte including its high bit.
08:DC79   8   8   BRA $08:DC84      ; Continue to the shared hold request.
```

### 08:DC7B

Hold entry with the current action.

```asm
; Source    M   X   Instruction       Interpretation
08:DC7B   8   8   STA $0A42         ; Save the current action still in A.
08:DC7E   8   8   LDA $09DB
08:DC81   8   8   STA $0A7E         ; Save its step at player +$A6.
08:DC84   8   8   LDA #$01
08:DC86   8   8   STA $0A46         ; Set +$6E to one on either new hold path.
08:DC89   8   8   LDA #$98
08:DC8B   8   8   STA $0A7B         ; Queue $98, the pending flag plus action $18.
08:DC8E   8   8   LDA #$80
08:DC90   8   8   TRB $0A7D         ; Suppress step restoration for this hold.
08:DC93   8   8   PLP
```

### 08:DC94

New hold return.

```asm
; Source    M   X   Instruction       Interpretation
08:DC94   8   8   RTL               ; PLP restored hatch caller widths.
```

### 08:DC95

Already held.

```asm
; Source    M   X   Instruction       Interpretation
08:DC95   8   8   LDA #$80
08:DC97   8   8   TRB $0A7B         ; Clear the pending bit without overwriting the saved action or step.
08:DC9A   8   8   PLP
```

### 08:DC9B

Existing hold return.

```asm
; Source    M   X   Instruction       Interpretation
08:DC9B   8   8   RTL               ; Return with original status.
```

### 08:DC9C

First close call queues the saved pair.

```asm
; Source    M   X   Instruction       Interpretation
08:DC9C   8   8   PHP
08:DC9D   8   8   SEP #$30
08:DC9F   8   8   LDA $0A42
08:DCA2   8   8   ORA #$80
08:DCA4   8   8   STA $0A7B         ; Set the pending bit on the saved action and queue it.
08:DCA7   8   8   LDA #$80
08:DCA9   8   8   TSB $0A7D         ; Set bit 7 so a successful dispatch restores +$A6 after action initialization.
08:DCAC   8   8   STZ $0A46         ; Clear +$6E before the second close call.
08:DCAF   8   8   PLP
```

### 08:DCB0

Restore request return.

```asm
; Source    M   X   Instruction       Interpretation
08:DCB0   8   8   RTL               ; Return to the second close call.
```

### 08:DCDD

Second close call conditionally replaces the request.

```asm
; Source    M   X   Instruction       Interpretation
08:DCDD   8   8   LDA $09FF
08:DCE0   8   8   AND #$7F
08:DCE2   8   8   BEQ $08:DD01      ; Zero low seven HP bits leave the saved request and restore flag intact.
08:DCE4   8   8   LDA $0A7D
08:DCE7   8   8   BIT #$10
08:DCE9   8   8   BNE $08:DCFC      ; When bit 4 is set, retain the saved pair and set another flag.
08:DCEB   8   8   LDA #$9E
08:DCED   8   8   STA $0A7B         ; Otherwise replace the queued action with $9E, selecting action $1E.
08:DCF0   8   8   LDA #$80
08:DCF2   8   8   TRB $0A7D         ; Cancel step restoration for the replacement.
08:DCF5   8   8   STA $0A46         ; Set +$6E to $80, using A preserved by TRB.
08:DCF8   8   8   STZ $0A08         ; Clear the player +$30 admission blocker on this branch.
08:DCFB   8   8   RTL
```

### 08:DCFC

Alternate release and common early return.

```asm
; Source    M   X   Instruction       Interpretation
08:DCFC   8   8   LDA #$20
08:DCFE   8   8   TSB $0A7D         ; Set +$A5 bit 5 without touching bit 7 or the pending action.
08:DD01   8   8   RTL               ; Zero HP branches directly here.
```

### 08:95DF

Blink processing before player action consumption.

```asm
; Source    M   X   Instruction       Interpretation
08:95DF   8   8   LDA $6B
08:95E1   8   8   BEQ $08:95F9      ; A zero blink timer skips this visibility and expiry logic.
08:95E3   8   8   LDA $6B
08:95E5   8   8   AND #$01
08:95E7   8   8   STA $0E           ; Copy blink parity into player +$0E.
08:95E9   8   8   LDA $02
08:95EB   8   8   CMP #$18
08:95ED   8   8   BEQ $08:95F9      ; Active action $18 skips the countdown. This tests the current action.
08:95EF   8   8   DEC $6B
08:95F1   8   8   BNE $08:95F9      ; A remaining nonzero timer preserves +$30.
08:95F3   8   8   LDA #$01
08:95F5   8   8   STA $0E           ; Force visibility on expiry.
08:95F7   8   8   STZ $30           ; Clear the same +$30 that the hatch tests.
```

### 08:9611

Consume an allowed action request, then dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; If no high bit is set, dispatch the current action.
08:9615   8   8   JSR $B99E         ; Check the current action against the pending request.
08:9618   8   8   BEQ $08:962F      ; A zero result bypasses consumption and leaves the request queued.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Remove bit 7 from an accepted request.
08:961E   8   8   JSR $C664         ; Install the action and reset its step.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; Skip restoration if +$A5 bit 7 is clear.
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5           ; Consume the restore flag once.
08:9629   8   8   LDA $A6
08:962B   8   8   STA $03           ; Replace the zero step with the saved step.
08:962D   8   8   STZ $A3           ; Clear the consumed request byte.
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; The action itself is the word-table byte offset. $18 returns immediately, $1E dispatches by step.
```

### 08:B99E

Action gate returns permission via Z.

```asm
; Source    M   X   Instruction       Interpretation
08:B99E   8   8   LDA $02
08:B9A0   8   8   CMP #$0C
08:B9A2   8   8   BEQ $08:B9B0      ; Current action $0C returns with Z set from CMP, so the caller leaves the request untouched.
08:B9A4   8   8   CMP #$58
08:B9A6   8   8   BNE $08:B9B0      ; Other actions except $58 return with Z clear, accepting the request.
08:B9A8   8   8   LDA $A3
08:B9AA   8   8   CMP #$8C
08:B9AC   8   8   BEQ $08:B9B1      ; Current action $58 permits only request $8C, excluding both $98 and $9E.
08:B9AE   8   8   LDA #$00          ; Return Z set on rejection.
08:B9B0   8   8   RTS
```

### 08:B9B1

Action $58 exception.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B1   8   8   LDA #$01          ; Force Z clear for request $8C.
08:B9B3   8   8   RTS
```

### 08:C664

Action initializer.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Write the unflagged action.
08:C666   8   8   STZ $03           ; Reset the step before any optional restoration.
08:C668   8   8   RTS
```

### 08:A734

Action $18.

```asm
; Source    M   X   Instruction       Interpretation
08:A734   8   8   RTS               ; The action body is a bare return. The hatch has its own Y integrator call.
```

### 08:A73E

Action $1E.

```asm
; Source    M   X   Instruction       Interpretation
08:A73E   8   8   LDX $03           ; The replacement path starts with step zero.
08:A740   8   8   JMP ($A743,X)     ; Use the step as a word-table byte offset in bank 08.
```

### 08:A749

First update of replacement action $1E.

```asm
; Source    M   X   Instruction       Interpretation
08:A749   8   8   LDA #$49
08:A74B   8   8   STA $6F           ; Initialize +$6F to $49.
08:A74D   8   8   STZ $64           ; Clear +$64.
08:A74F   8   8   LDA $5E
08:A751   8   8   BIT #$04
08:A753   8   8   BNE $08:A761      ; Select a distinct step when +$5E bit 2 is set.
08:A755   8   8   LDA #$02
08:A757   8   8   STA $03           ; Select step 2 on a clear bit.
08:A759   8   8   LDA #$4F
08:A75B   8   8   JSR $C65A         ; Pass $4F to the script wrapper.
08:A75E   8   8   JMP $BE74         ; Tail-call the movement helper.
```

### 08:A761

Alternate first update of action $1E.

```asm
; Source    M   X   Instruction       Interpretation
08:A761   8   8   LDA #$04
08:A763   8   8   STA $03           ; Select step 4 when +$5E bit 2 is set.
08:A765   8   8   STZ $2F           ; Clear +$2F on this branch.
08:A767   8   8   STZ $55           ; Clear +$55 too.
08:A769   8   8   LDA #$49
08:A76B   8   8   JMP $C65A         ; Tail-call the script wrapper with $49.
```

## Sources

- `docs/bosses/review/x2-intro-door/Logic.md`
- `MegaEDXCore/Research/mmx2-intro-hatch.json`
- `docs/parity/x23-movies/README.md`
- `tools/levels/test_native_boss_doors.py`

## Open questions

- Static decoding cannot identify the update that switches from the door minimum 767 to the separate camera event 68 minimum 768, nor the frame of boss admission.
- The entry selectors for the two item loops, the full lifetime of the other five hold bytes and the producer of player +$A5 bit 4 remain outside this trace. The bit-5 write is proven here, its later consumer is not.
- No emulator playback or whole-scene comparison was performed. The player action gate applies only when the normal dispatcher is reached. No timing or frequency is assumed for rejected requests.
