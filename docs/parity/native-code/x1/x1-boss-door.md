# X1 — Vertical boss door from contact through scroll equality and release

Static review of the pinned X1 USA 1.0 item $07 controller. Contact writes $FF to keep the door active during the restricted item pass. An opening update consumes the sole low-bit command marker on call 42 ($AF:B047) and reaches the endpoint on call 52 ($AF:B050), counting the first state $04 call as one. That endpoint installs speed and both scroll limits. Each subsequent state $06 call integrates player X before comparing scroll, including the equality call that selects closing. The closing endpoint arrives on state $08 call 84 ($AF:B088). Counts sum the delay bytes preceding the first record with bit 7 of its flags set. On release the controller restores incoming VX and displaces the door by $0400. At unchanged target scroll the ordinary bounds check then retires the door on the same dispatch. These are handler calls, independent of display rate or movie indexing.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Door slot direct page | +$00 | 1 | Status byte. Contact writes $FF and the out-of-window clear resets it along with the state. | `81:E759`, `82:839A`, `80:D31E`, `80:D322` |
| Door slot direct page | +$01 | 1 | Byte displacement into the five-word table at $81:E6C5. Values $00, $02, $04, $06, $08 select initialization, contact, opening, traversal and closing. | `81:E6B5`, `81:E6D1`, `81:E75D`, `81:E795`, `81:E7CC`, `82:839A` |
| Door slot direct page | +$05 | 2 | Live horizontal pixel coordinate. Closing starts at anchor +16 and completion adds 1024 before the same-dispatch bounds check. | `81:E6E7`, `81:E7D6`, `81:E821`, `81:E827`, `82:8071` |
| Door slot direct page | +$08 | 2 | Vertical pixel coordinate used by the post-dispatch bounds check. | `82:8080` |
| Door slot direct page | +$0B | 1 | Event parameter. Bit 7 selects the second-door closing command. The open-map helper uses the low seven bits as the record index. | `81:E7E2`, `81:E7E4`, `81:E8CD`, `81:E8CF` |
| Door slot direct page | +$0C | 2 | Optional link into bank $7E. Retirement clears the linked byte only if this offset is nonzero. | `82:838B`, `82:838D`, `82:8394` |
| Door slot direct page | +$0F | 1 | Current record flags. Bit 7 marks a sequence endpoint. In state $04 any nonzero low seven bits can request a command for a newly loaded record. | `84:8F44`, `81:E773`, `81:E77F`, `81:E7F8` |
| Door slot direct page | +$13 | 1 | Remaining animation calls before advancing. On the call that reaches zero the next record loads and its flags take effect at once. | `84:8EEE`, `84:8EF0`, `84:8F3E` |
| Door slot direct page | +$14 | 2 | Bank-local animation cursor. Initialization briefly stores the group base, then selects a three-byte record. Later ticks advance by three on the nonterminal path. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8`, `84:8EFA` |
| Door slot direct page | +$16 | 1 | Animation group $1B, multiplied by three for the long-pointer lookup. | `81:E6F4`, `84:8F0E`, `84:8F1C` |
| Door slot direct page | +$17 | 1 | Third animation byte with bit 7 set by the loader as a fresh-record marker. Opening consumes that bit before testing command flags. | `84:8F49`, `84:8F4D`, `81:E76B`, `81:E771` |
| Door slot direct page | +$1A | 2 | Fixed horizontal pixel anchor copied from live X only at initialization. Used for both camera limits and the closing position. | `81:E6E9`, `81:E79F`, `81:E7D0` |
| Door slot direct page | +$1C | 2 | Entry horizontal velocity word copied from the player on acceptance and read back at the closing endpoint. | `81:E71E`, `81:E81C` |
| Low WRAM | $0BAA | 1 | Player state. The ordinary path holds in $18, traverses in $1C, closes in $1E and ends in $00. Restoration calls interleave these writes. | `84:9F94`, `84:9FB0`, `84:9FD8`, `84:9FDF`, `84:9FE8`, `84:9FFE` |
| Low WRAM | $0BAB | 1 | Player substate. Cleared when starting and finishing the closing hold. | `84:9FEB`, `84:A001` |
| Low WRAM | $0C12 | 1 | Backup for the entry to player hold $18. | `84:9F8C`, `84:9FAD` |
| Low WRAM | $0C15 | 1 | Separate backup for the entry to player traversal $1C. | `84:9FD0`, `84:9FDC` |
| Low WRAM | $0C16 | 1 | Companion player byte. It mirrors the prior state on the first two state changes, holds $1E during closure and clears on release. | `84:9F8F`, `84:9FB3`, `84:9FD3`, `84:9FE2`, `84:9FEE`, `84:A004` |
| Low WRAM | $0BAC | 3 | Player horizontal position at direct page $0BA8 plus four. One fractional byte precedes the two integer pixel bytes. | `81:E7AF`, `82:8241`, `82:8245`, `82:8251`, `82:8259` |
| Low WRAM | $0BC2 | 2 | Signed horizontal velocity in 1/256 pixel per integration. The movement helper reads it as +$1A only while D is $0BA8. | `81:E71B`, `81:E79C`, `82:8243`, `82:8249`, `81:E81E` |
| Low WRAM | $1E4D | 2 | Current horizontal scroll in whole pixels. State $06 requires exact equality with $1E60 after the motion call. | `81:E7BA`, `81:E7BD`, `82:8073` |
| Low WRAM | $1E5E | 2 | Requested minimum horizontal scroll, set to the saved anchor plus eight pixels. | `81:E7A8` |
| Low WRAM | $1E60 | 2 | Requested maximum horizontal scroll. The compare uses this live register on each traversal update. | `81:E7A5`, `81:E7BD` |
| Low WRAM | $1F13 | 6 | Six individual bytes. Contact writes one to each and the closing endpoint clears them in the same order. The separate consumers are outside this trace. | `81:E735`, `81:E744`, `81:E808`, `81:E817` |
| Animation directory in bank $AF | $B01C | 4 | Two little-endian offsets relative to the group base. Sequence zero starts at $B020 and sequence one at $B055. | `84:8F34`, `84:8F36` |
| Group $1B record in bank $AF | +$00 | 3 | Countdown, flags, pose in that order. A record carrying flag $80 ends the door phase on load, before any of its countdown is consumed. | `84:8EFA`, `84:8F3C`, `84:8F42`, `84:8F47` |
| Door slot direct page | +$0A | 1 | Item ID. Value $07 selects this controller through the indexed jump in the item scheduler. | `80:D354`, `80:D358` |
| Door slot direct page | +$27 | 2 | Bank-local map cursor. The first open map is at $D913 + 12 * (parameter & $7F), the first closed map at $D8CB + 6 * stage. Both indirect reads rely on the caller data bank. | `81:E83E`, `81:E840`, `81:E8DF`, `81:E8E1` |
| Low WRAM | $1F16 | 1 | One of the six hold bytes. Nonzero selects restricted item updates. The scheduler rechecks after each active slot so both transitions can affect later slots in the same pass. | `81:E73E`, `80:D303`, `80:D331`, `81:E811` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D301` | `44 D3` | `80` | `80:D344` | `80:D300` | Normal item call saves the prior position before the ID lookup. |
| `80:D325` | `4E D3` | `80` | `80:D34E` | `80:D324` | Frozen item call for a negative status byte starts after both position snapshots. |
| `80:F344` | `7F F3` | `80` | `80:F37F` | `80:D358` | Item $07 indexes the bank-$80 dispatch table at $F336 + 2 * 7. |
| `80:F380` | `B5 E6 81` | encoded | `81:E6B5` | `80:F37F` | The item trampoline calls the bank-$81 door controller. |
| `81:E6BB` | `6E 80 82` | encoded | `82:806E` | `81:E6BA` | Post-dispatch bounds test shared by the five states. |
| `81:E6C1` | `87 83 82` | encoded | `82:8387` | `81:E6C0` | Out-of-window tail transfer with no local return. |
| `81:E6C5` | `CF E6` | `81` | `81:E6CF` | `81:E6B7` | State $00 selects the handler to initialize. The offset is measured in bytes within program bank $81. |
| `81:E6C7` | `FD E6` | `81` | `81:E6FD` | `81:E6B7` | State $02 selects the handler to wait for contact. The offset is measured in bytes within program bank $81. |
| `81:E6C9` | `67 E7` | `81` | `81:E767` | `81:E6B7` | State $04 selects the handler to open. The offset is measured in bytes within program bank $81. |
| `81:E6CB` | `AE E7` | `81` | `81:E7AE` | `81:E6B7` | State $06 selects the handler to advance the player and wait for the camera. The offset is measured in bytes within program bank $81. |
| `81:E6CD` | `F4 E7` | `81` | `81:E7F4` | `81:E6B7` | State $08 selects the handler to close. The offset is measured in bytes within program bank $81. |
| `81:E6F9` | `07 8F 84` | encoded | `84:8F07` | `81:E6F8` | Animation initialization for the opening sequence. |
| `81:E70D` | `0E 9C 84` | encoded | `84:9C0E` | `81:E70C` | Contact predicate, with the player slot address in X. |
| `81:E716` | `85 9F 84` | encoded | `84:9F85` | `81:E715` | Save player state for the opening hold. |
| `81:E760` | `CB E8` | `81` | `81:E8CB` | `81:E75F` | First reveal call on accepted contact in program bank $81. |
| `81:E789` | `AD 9F 84` | encoded | `84:9FAD` | `81:E788` | Restore the held state and consume an RNG value. |
| `81:E78D` | `C9 9F 84` | encoded | `84:9FC9` | `81:E78C` | Select the player traversal state. |
| `81:E791` | `CB E8` | `81` | `81:E8CB` | `81:E790` | Second call to the open-map writer in program bank $81. |
| `81:E7B4` | `3E 82 82` | encoded | `82:823E` | `81:E7B3` | Player X integration under a temporary direct page. |
| `81:E7C7` | `07 8F 84` | encoded | `84:8F07` | `81:E7C6` | Select the closing sequence. |
| `81:E7DB` | `DC 9F 84` | encoded | `84:9FDC` | `81:E7DA` | Restore the state saved before traversal. |
| `81:E7DF` | `E6 9F 84` | encoded | `84:9FE6` | `81:E7DE` | Enter the player landing state. |
| `81:E7F5` | `EA 8E 84` | encoded | `84:8EEA` | `81:E7F4` | Advance the closing frame timer. |
| `81:E802` | `2C E8` | `81` | `81:E82C` | `81:E801` | Restore the closed foreground from the stage record in program bank $81. |
| `81:E805` | `FE 9F 84` | encoded | `84:9FFE` | `81:E804` | Clear player state on release. |
| `84:9FB7` | `86 90 84` | encoded | `84:9086` | `84:9FB6` | RNG advance on exit from the opening hold. |
| `AF:A051` | `1C B0 AF` | encoded | `AF:B01C` | `84:8F1C` | Entry $1B in the three-byte animation directory. The word load reads $B01C and $84:8F24 reads bank $AF. Sequence offsets are relative to this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D2F4

Ordinary item loop scans sixteen slots at stride $30 and rechecks the freeze flag after each one. REP and SEP establish all operand widths used by the dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D2F4   8   8   REP #$20
80:D2F6  16   8   LDA #$1628        ; First slot base is $1628.
80:D2F9  16   8   TCD               ; Use the slot as direct page.
80:D2FA  16   8   SEP #$30          ; Force 8-bit A, X and Y before each item call.
80:D2FC   8   8   LDA $00
80:D2FE   8   8   BEQ $80:D303      ; Skip inactive slots.
80:D300   8   8   JSR $D344         ; Ordinary dispatch includes the position snapshots.
80:D303   8   8   LDA $1F16
80:D306   8   8   BNE $80:D331      ; When the door has set $1F16, use frozen processing for the remaining slots in this pass.
80:D308   8   8   REP #$21          ; Clear carry and widen A for the next direct page.
80:D30A  16   8   TDC
80:D30B  16   8   ADC #$0030        ; Advance by the $30-byte item stride.
80:D30E  16   8   CMP #$1928
80:D311  16   8   BCC $80:D2F9      ; Continue below the exclusive upper bound $1928.
80:D313  16   8   SEP #$30          ; Normalize widths before return.
80:D315   8   8   RTS
```

### 80:D316

Frozen item loop processes negative status bytes, including the door after contact.

```asm
; Source    M   X   Instruction       Interpretation
80:D316   8   8   REP #$20
80:D318  16   8   LDA #$1628        ; Restart at the first slot on entry from the outer scheduler.
80:D31B  16   8   TCD               ; Select the next slot as direct page.
80:D31C  16   8   SEP #$30          ; Select byte register widths.
80:D31E   8   8   LDA $00
80:D320   8   8   BEQ $80:D331      ; Status zero skips the slot.
80:D322   8   8   BPL $80:D329      ; Nonzero status values with bit 7 clear use the display-only branch.
80:D324   8   8   JSR $D34E         ; The door status $FF selects item dispatch without position snapshots.
80:D327   8   8   BRA $80:D331      ; Recheck the flag after the item call.
```

### 80:D329

The frozen pass switches back to ordinary dispatch as soon as the hold clears.

```asm
; Source    M   X   Instruction       Interpretation
80:D329   8   8   LDA $0E
80:D32B   8   8   BPL $80:D331      ; Skip display when bit 7 of +$0E is clear.
80:D32D   8   8   JSL $8280B4       ; Submit an existing pose without invoking the item state handler.
80:D331   8   8   LDA $1F16
80:D334   8   8   BEQ $80:D303      ; If the closing endpoint cleared $1F16, resume the ordinary stride path immediately.
80:D336   8   8   REP #$21          ; Widen A and clear carry.
80:D338  16   8   TDC
80:D339  16   8   ADC #$0030        ; Advance one item slot.
80:D33C  16   8   CMP #$1928
80:D33F  16   8   BCC $80:D31B      ; Keep frozen processing while the new slot address remains below $1928.
80:D341  16   8   SEP #$30          ; Restore 8-bit A and indices before returning.
80:D343   8   8   RTS
```

### 80:D344

Standard item dispatch saves the current slot position and selects a two-byte code pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Snapshot horizontal position in +$22.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Snapshot vertical position in +$24.
80:D34E  16   8   SEP #$20          ; Select byte A. Frozen processing can enter here directly.
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear the top bit of +$0E before invoking the item handler.
80:D354   8   8   LDA $0A           ; Read the item ID.
80:D356   8   8   ASL A             ; Double the ID to index two-byte entries.
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; ID $07 gives $0E and selects the word at $80:F344.
```

### 80:F37F

Item $07 crosses from the scheduler bank to the door code.

```asm
; Source    M   X   Instruction       Interpretation
80:F37F   8   8   JSL $81E6B5       ; Use the bank-$81 controller for item $07.
80:F383   8   8   RTS               ; Return to the scheduler through its original short call.
```

### 81:E6B5

Dispatch one door state, then test the updated slot position. The handlers use byte state and immediate loads, with REP/SEP pairs for wider operations.

```asm
; Source    M   X   Instruction       Interpretation
81:E6B5   8   8   LDX $01           ; Use the byte substate directly as a displacement. The five assignments span $00 to $08 in steps of two.
81:E6B7   8   8   JSR ($E6C5,X)     ; Call the word selected in the current code bank. No bounds check here.
81:E6BA   8   8   JSL $82806E       ; Test the door coordinates after the selected handler returns, including any final repositioning.
81:E6BE   8   8   BCC $81:E6C4      ; Carry clear keeps this slot inside the active window.
81:E6C0   8   8   JML $828387       ; Carry set transfers control to the common out-of-window path.
```

### 81:E6C4

Return to the caller for an in-range slot.

```asm
; Source    M   X   Instruction       Interpretation
81:E6C4   8   8   RTL               ; Long return bypasses the five pointer words that follow.
```

### 81:E6CF

State $00 initializes the fixed anchor and selects animation zero.

```asm
; Source    M   X   Instruction       Interpretation
81:E6CF   8   8   LDA #$02
81:E6D1   8   8   STA $01           ; Wait for contact on the next dispatch.
81:E6D3   8   8   LDA $7F8219
81:E6D7   8   8   STA $18           ; Copy the first resource byte from $7F8219.
81:E6D9   8   8   LDA $7F8319
81:E6DD   8   8   ORA #$20
81:E6DF   8   8   STA $11           ; Preserve the second resource byte with bit 5 forced on.
81:E6E1   8   8   LDA #$04
81:E6E3   8   8   STA $12           ; Initialize slot byte $12 to four.
81:E6E5   8   8   REP #$20          ; Widen the accumulator only for the two words below.
81:E6E7  16   8   LDA $05
81:E6E9  16   8   STA $1A           ; Save the original world X independently of the movable slot X.
81:E6EB  16   8   LDA #$D8C7
81:E6EE  16   8   STA $20           ; Set the door slot word at $20 to $D8C7. Its consumer is outside this block.
81:E6F0  16   8   SEP #$20
81:E6F2   8   8   LDA #$1B
81:E6F4   8   8   STA $16           ; Select animation group $1B.
81:E6F6   8   8   LDA #$00
81:E6F8   8   8   JSL $848F07       ; Initialize sequence zero with A equal to zero.
81:E6FC   8   8   RTS
```

### 81:E6FD

State $02 filters the player flags before testing contact.

```asm
; Source    M   X   Instruction       Interpretation
81:E6FD   8   8   LDA $0BD8
81:E700   8   8   BEQ $81:E707      ; When $0BD8 is zero proceed directly to the contact check.
81:E702   8   8   LDA $0C13
81:E705   8   8   BEQ $81:E714      ; Reject this update only for nonzero $0BD8 with zero $0C13.
81:E707   8   8   REP #$10          ; Use a 16-bit X register for the player slot address.
81:E709   8  16   LDX #$0BA8
81:E70C   8  16   JSL $849C0E       ; Test against the player slot at $0BA8.
81:E710   8  16   SEP #$10          ; Restore byte indices while preserving the returned carry.
81:E712   8   8   BCS $81:E715      ; Carry set accepts contact. Carry clear leaves the door waiting.
81:E714   8   8   RTS
```

### 81:E715

Accept contact, save horizontal velocity and prepare the open foreground.

```asm
; Source    M   X   Instruction       Interpretation
81:E715   8   8   JSL $849F85       ; Enter the player hold helper before sampling speed.
81:E719   8   8   REP #$20
81:E71B  16   8   LDA $0BC2
81:E71E  16   8   STA $1C           ; Keep the complete incoming horizontal speed word for the release path.
81:E720  16   8   REP #$30          ; Switch both widths to 16 for the following Y argument.
81:E722  16  16   LDA $0BDB
81:E725  16  16   CLC
81:E726  16  16   ADC #$0100
81:E729  16  16   TAY
81:E72A  16  16   JSL $828011       ; Pass Y equal to the word at $0BDB plus $0100, modulo 65536.
81:E72E  16  16   SEP #$30          ; Restore 8-bit accumulator and indices.
81:E730   8   8   LDA #$01
81:E732   8   8   TSB $0BB6         ; Set only bit zero in $0BB6.
81:E735   8   8   STA $1F13         ; Write one to all six bytes from $1F13 through $1F18. Closing clears the same range.
81:E738   8   8   STA $1F14
81:E73B   8   8   STA $1F15
81:E73E   8   8   STA $1F16
81:E741   8   8   STA $1F17
81:E744   8   8   STA $1F18
81:E747   8   8   JSL $84A187       ; First of four preparation calls under the six flags.
81:E74B   8   8   JSL $84A28B       ; Second preparation call.
81:E74F   8   8   JSL $84A26F       ; Third preparation call.
81:E753   8   8   JSL $84A2A7       ; Last preparation call before updating this slot.
81:E757   8   8   LDA #$FF
81:E759   8   8   STA $00           ; Set the slot status to $FF.
81:E75B   8   8   LDA #$04
81:E75D   8   8   STA $01           ; Enter opening state $04.
81:E75F   8   8   JSR $E8CB         ; Apply the open maps before any state $04 animation update.
81:E762   8   8   JSL $8280B4       ; Submit the slot to the shared display routine.
81:E766   8   8   RTS
```

### 81:E767

State $04 tests a new-frame flag separately from the open endpoint.

```asm
; Source    M   X   Instruction       Interpretation
81:E767   8   8   JSL $848EEA       ; Advance the door animation.
81:E76B   8   8   LDA $17
81:E76D   8   8   BPL $81:E77F      ; Skip the one-shot test if bit 7 of $17 is clear.
81:E76F   8   8   AND #$7F
81:E771   8   8   STA $17           ; Consume the high bit while retaining bits 0 through 6.
81:E773   8   8   LDA $0F
81:E775   8   8   AND #$7F
81:E777   8   8   BEQ $81:E77F      ; Skip the command for a zero low-seven-bit frame value.
81:E779   8   8   LDA #$40
81:E77B   8   8   JSL $8088CD       ; Request command $40 on a qualifying new frame.
81:E77F   8   8   LDA $0F
81:E781   8   8   BMI $81:E788      ; The high bit of $0F ends opening independently of the command gate.
81:E783   8   8   JSL $8280B4       ; Keep drawing the door while waiting.
81:E787   8   8   RTS
```

### 81:E788

Open endpoint installs speed and camera limits. Motion waits for the next door dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:E788   8   8   JSL $849FAD       ; Restore the saved player state and invoke the RNG helper on this endpoint.
81:E78C   8   8   JSL $849FC9       ; Request player state $1C for traversal.
81:E790   8   8   JSR $E8CB         ; Reveal the foreground a second time immediately before state $06.
81:E793   8   8   LDA #$06
81:E795   8   8   STA $01           ; Select the scroll wait state. This path returns without invoking player motion.
81:E797   8   8   REP #$20          ; Switch to 16-bit A for velocity and camera words.
81:E799  16   8   LDA #$0074
81:E79C  16   8   STA $0BC2         ; Write $0074, or 116/256 pixel per horizontal integration.
81:E79F  16   8   LDA $1A
81:E7A1  16   8   CLC
81:E7A2  16   8   ADC #$0008        ; The camera target uses the original door anchor plus eight pixels.
81:E7A5  16   8   STA $1E60         ; Set the requested maximum horizontal scroll.
81:E7A8  16   8   STA $1E5E         ; Set the requested minimum to the same left-edge coordinate.
81:E7AB  16   8   SEP #$20
81:E7AD   8   8   RTS
```

### 81:E7AE

State $06 integrates player X before testing scroll equality, even on the transition to closing.

```asm
; Source    M   X   Instruction       Interpretation
81:E7AE   8   8   PHD               ; Save the door direct page.
81:E7AF   8   8   PEA $0BA8
81:E7B2   8   8   PLD               ; Temporarily point direct page at player $0BA8.
81:E7B3   8   8   JSL $82823E       ; Accumulate horizontal speed into the player once, including the equality update.
81:E7B7   8   8   PLD               ; Restore the door direct page before reading any slot fields.
81:E7B8   8   8   REP #$20          ; Compare full horizontal coordinates.
81:E7BA  16   8   LDA $1E4D
81:E7BD  16   8   CMP $1E60         ; Compare the current left scroll against the requested maximum, not the player position.
81:E7C0  16   8   SEP #$20          ; Return to byte A while preserving Z from CMP.
81:E7C2   8   8   BNE $81:E7EC      ; Any inequality, including overshoot, exits without requesting closure.
81:E7C4   8   8   LDA #$01
81:E7C6   8   8   JSL $848F07       ; Start group $1B sequence one on equality.
81:E7CA   8   8   LDA #$08
81:E7CC   8   8   STA $01           ; The next dispatch runs the closing timer.
81:E7CE   8   8   REP #$20
81:E7D0  16   8   LDA $1A
81:E7D2  16   8   CLC
81:E7D3  16   8   ADC #$0010
81:E7D6  16   8   STA $05           ; Set live door X to saved anchor plus 16 pixels. Leave the anchor intact.
81:E7D8  16   8   SEP #$20
81:E7DA   8   8   JSL $849FDC       ; Restore the pre-traversal player state.
81:E7DE   8   8   JSL $849FE6       ; Immediately enter player state $1E and reset its substate.
81:E7E2   8   8   LDA $0B
81:E7E4   8   8   BPL $81:E7ED      ; Bit 7 clear chooses the ordinary command at $81:E7ED.
81:E7E6   8   8   LDA #$41
81:E7E8   8   8   JSL $8088CD       ; Bit 7 set requests the second-door command $41.
81:E7EC   8   8   RTS               ; Shared return for the unequal-scroll and second-door paths.
```

### 81:E7ED

First-door closure command.

```asm
; Source    M   X   Instruction       Interpretation
81:E7ED   8   8   LDA #$40
81:E7EF   8   8   JSL $8088CD       ; Send $40 for closing when the high bit of the parameter is clear.
81:E7F3   8   8   RTS
```

### 81:E7F4

State $08 advances the closing sequence until its endpoint.

```asm
; Source    M   X   Instruction       Interpretation
81:E7F4   8   8   JSL $848EEA       ; Decrement the animation timer and advance a record on expiry.
81:E7F8   8   8   LDA $0F
81:E7FA   8   8   BMI $81:E801      ; A negative frame flag transfers immediately to completion.
81:E7FC   8   8   JSL $8280B4       ; Otherwise submit the current door pose.
81:E800   8   8   RTS
```

### 81:E801

Restore the closed map and player, then put the door outside the live window.

```asm
; Source    M   X   Instruction       Interpretation
81:E801   8   8   JSR $E82C         ; Write closed maps using the fixed anchor before displacing the door.
81:E804   8   8   JSL $849FFE       ; Reset player state, substate and the companion byte.
81:E808   8   8   STZ $1F13         ; Clear all six bytes set at contact, beginning at $1F13.
81:E80B   8   8   STZ $1F14
81:E80E   8   8   STZ $1F15
81:E811   8   8   STZ $1F16
81:E814   8   8   STZ $1F17
81:E817   8   8   STZ $1F18         ; Last byte of that range.
81:E81A   8   8   REP #$20          ; Restore the 16-bit incoming horizontal speed, then update the live X word.
81:E81C  16   8   LDA $1C
81:E81E  16   8   STA $0BC2         ; The saved $1C word replaces the forced $0074 value.
81:E821  16   8   LDA $05
81:E823  16   8   CLC
81:E824  16   8   ADC #$0400        ; Add $0400 pixels to live X, which had already moved right by $0010.
81:E827  16   8   STA $05           ; At the equality scroll this puts the slot 1032 pixels to the right of the left edge.
81:E829  16   8   SEP #$20
81:E82B   8   8   RTS               ; Return to the bounds check without writing a sixth dispatch state.
```

### 81:E82C

Close helper prefix computes the stage-dependent record address and recovers the original anchor.

```asm
; Source    M   X   Instruction       Interpretation
81:E82C   8   8   REP #$20
81:E82E  16   8   LDA $1F7A         ; Load the stage word and keep its low byte.
81:E831  16   8   AND #$00FF
81:E834  16   8   ASL A
81:E835  16   8   STA $27           ; Temporarily store twice the stage index.
81:E837  16   8   ASL A
81:E838  16   8   ADC $27           ; Add the doubled index to four times the index. The masked input prevents a carry from the shift.
81:E83A  16   8   CLC
81:E83B  16   8   ADC #$D8CB        ; Select one six-byte stage record from $D8CB in the data bank.
81:E83E  16   8   STA $27           ; Install its 16-bit pointer.
81:E840  16   8   LDA ($27)         ; Read the top map word.
81:E842  16   8   STA $0008         ; Store the map ID in absolute scratch.
81:E845  16   8   LDA $1A
81:E847  16   8   STA $0000         ; Select the original column, independent of current door X.
```

### 81:E8CB

Open helper prefix uses the low seven event bits to address a twelve-byte record.

```asm
; Source    M   X   Instruction       Interpretation
81:E8CB   8   8   REP #$20
81:E8CD  16   8   LDA $0B
81:E8CF  16   8   AND #$007F        ; Discard the command-select bit and the adjacent byte.
81:E8D2  16   8   ASL A
81:E8D3  16   8   ASL A
81:E8D4  16   8   STA $0000         ; Save four times the masked subtype.
81:E8D7  16   8   ASL A
81:E8D8  16   8   ADC $0000         ; Add four times the subtype to eight times the subtype. The preceding shift cannot overflow.
81:E8DB  16   8   CLC
81:E8DC  16   8   ADC #$D913        ; Add the record offset to $D913 in the current data bank.
81:E8DF  16   8   STA $27           ; Install the address in the door slot.
81:E8E1  16   8   LDA ($27)         ; Read the first map word through the computed address.
81:E8E3  16   8   STA $0008         ; Store the word in absolute scratch.
81:E8E6  16   8   LDA $1A
81:E8E8  16   8   STA $0000         ; Begin at the fixed anchor.
```

### 82:806E

The common visibility test uses unsigned 16-bit biased differences.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract current left scroll from slot X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias by 64 before comparing, modulo 65536.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject X outside the inclusive relative interval -64 through 319. On rejection carry remains set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Repeat relative to the current top scroll for Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; The vertical interval is -64 through 287 inclusive.
82:808C  16   8   SEP #$20          ; Return to byte A without changing carry.
82:808E   8   8   RTL
```

### 82:823E

Player horizontal motion with D equal to $0BA8. The low word comprises the fraction and the low pixel byte.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Set 16-bit A and clear carry.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add the 8.8 velocity word to the low 16 bits of horizontal position.
82:8245  16   8   STA $04           ; Keep the resulting fractional part in player byte +$04.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B           ; Test the velocity sign without disturbing carry from the low word.
82:824B   8   8   BMI $82:8255      ; Negative horizontal speed takes the sign-extension path. Door speed $0074 takes the fallthrough.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Add carry from the low word to the high pixel byte.
82:8251   8   8   STA $06           ; Complete the 24-bit position write.
82:8253   8   8   PLP               ; Recover the caller widths from the saved status.
```

### 82:8254

Return for nonnegative player velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Normal exit to $81:E7B7 for speed $0074.
```

### 82:8255

Signed extension for the general negative-speed path.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add $FF plus the low-word carry to the high byte.
82:8259   8   8   STA $06           ; Store the new high pixel byte.
82:825B   8   8   PLP               ; Restore the caller status before returning.
```

### 82:825C

Return for negative player velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Caller status restored on this path too.
```

### 82:8387

The carry-set exit clears a linked byte when present and retires the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use 16-bit X to read the slot link.
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; A zero link skips the indirect clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Set DB to $7E while preserving the old bank on the stack.
82:8394   8  16   STZ $0000,X       ; Clear a single byte at $7E:0000 plus X.
82:8397   8  16   PLB               ; Restore DB before clearing direct-page fields.
82:8398   8  16   REP #$20          ; Each following clear covers a word.
82:839A  16  16   STZ $00           ; Clear status and dispatch state together.
82:839C  16  16   STZ $02           ; Clear the next two slot bytes.
82:839E  16  16   STZ $0E           ; Clear the word covering the animation flag at +$0F.
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL               ; Return directly to the outer caller, with 16-bit indices.
```

### 84:8EEA

Tick a door animation under saved status and bank. The next record starts three bytes after the current one.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30          ; Force byte A, X and Y.
84:8EEE   8   8   DEC $13           ; Decrement the timer once per call.
84:8EF0   8   8   BNE $84:8F4F      ; Skip loading a new record if time remains. The bank and status restore is shared with initialization.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use data bank $AF for animation records.
84:8EF6   8   8   REP #$21          ; Clear carry and use a 16-bit record address.
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Add the three-byte record stride.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; If the old record has bit 7 clear, use the next record directly. Both door states consume an endpoint as soon as it loads.
84:8F01  16   8   STA $14           ; Generic endpoint continuation stores the address of a relative word.
84:8F03  16   8   ADC ($14)         ; Apply the word at the new address to form the next pointer.
84:8F05  16   8   BRA $84:8F38      ; Join the common record loader.
```

### 84:8F07

Initialize the animation pointer from an indexed long base and a relative sequence word.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30          ; Select 16-bit A and indices for table math.
84:8F0B  16  16   STA $000E         ; Save the requested sequence. Only the low byte is used.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Discard the adjacent direct-page byte before multiplying the group by three.
84:8F13  16  16   STA $000C         ; Save the byte-sized group in a scratch word.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Add one copy to the doubled group to obtain the long-pointer byte offset.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; For group $1B the index is $51. Fetch the base word from $AF:A051.
84:8F20  16  16   STA $14           ; Temporarily store the group base.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read the third byte of the same entry as the data bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Set DB to $AF for this group.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF        ; Keep the low sequence byte and double it to index 16-bit offsets.
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read the little-endian offset at $AF:B01C plus twice the sequence. The two offsets are $0004 and $0039.
84:8F36  16  16   ADC $14           ; Add the group base to the relative offset. The preceding ASL of a masked byte left carry clear.
```

### 84:8F38

Load the record at A. X is 16 on initialization and 8 on an advance. Neither path indexes data before SEP normalizes both widths.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Install the current record address. Group $1B starts at $AF:B020 for opening and $AF:B055 for closing.
84:8F3A  16  16   SEP #$30          ; Select byte widths for all three record fields.
84:8F3C   8   8   LDA ($14)         ; The first byte sets the delay until the next advance.
84:8F3E   8   8   STA $13           ; Reload the countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y       ; Read the second byte as animation flags.
84:8F44   8   8   STA $0F           ; Both door states test this byte immediately after the call.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y       ; Read the pose byte at offset two.
84:8F49   8   8   STA $17           ; Store the new pose.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Force bit 7 high as a fresh-record indication.
```

### 84:8F4F

Shared exit from the animation helpers.

```asm
; Source    M   X   Instruction       Interpretation
84:8F4F   8   8   PLB               ; Restore the original data bank.
84:8F50   8   8   PLP               ; Restore the caller widths and flags.
```

### 84:8F51

Return to the byte-width door caller.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Long return after PLP.
```

### 84:9F85

Entry to the player hold helper. Analysis stops at the state change.

```asm
; Source    M   X   Instruction       Interpretation
84:9F85   8   8   LDA $0BAA
84:9F88   8   8   CMP #$18
84:9F8A   8   8   BEQ $84:9FAC      ; State $18 is already held. Skip saving it over the prior state.
84:9F8C   8   8   STA $0C12         ; Preserve the pre-hold state for the opening endpoint.
84:9F8F   8   8   STA $0C16         ; Mirror the state in the companion byte.
84:9F92   8   8   LDA #$18
84:9F94   8   8   STA $0BAA         ; Put the player in state $18.
```

### 84:9FAC

The existing hold guard returns directly to the accepting door handler.

```asm
; Source    M   X   Instruction       Interpretation
84:9FAC   8   8   RTL               ; Return without replacing the saved state when the entry state was already $18.
```

### 84:9FAD

Leave the opening hold. Follow the helper only through its RNG call.

```asm
; Source    M   X   Instruction       Interpretation
84:9FAD   8   8   LDA $0C12
84:9FB0   8   8   STA $0BAA         ; Restore the state from $0C12.
84:9FB3   8   8   STZ $0C16         ; Clear the companion byte before entering the traversal helper.
84:9FB6   8   8   JSL $849086       ; The RNG call is on the transition from opening to traversal, before the first movement dispatch.
```

### 84:9FC9

Select traversal state unless already active.

```asm
; Source    M   X   Instruction       Interpretation
84:9FC9   8   8   LDA $0BAA
84:9FCC   8   8   CMP #$1C
84:9FCE   8   8   BEQ $84:9FDB      ; An existing $1C leaves the saved state unchanged.
84:9FD0   8   8   STA $0C15         ; Store the state to be restored on scroll equality.
84:9FD3   8   8   STA $0C16         ; Copy it to the companion byte.
84:9FD6   8   8   LDA #$1C
84:9FD8   8   8   STA $0BAA         ; Set the traversal state.
84:9FDB   8   8   RTL
```

### 84:9FDC

Transient restoration at scroll equality.

```asm
; Source    M   X   Instruction       Interpretation
84:9FDC   8   8   LDA $0C15
84:9FDF   8   8   STA $0BAA         ; Restore the state saved at entry to $1C.
84:9FE2   8   8   STZ $0C16         ; Clear the companion byte.
84:9FE5   8   8   RTL
```

### 84:9FE6

Select state $1E immediately after restoration.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Enter player state $1E.
84:9FEB   8   8   STZ $0BAB         ; Reset the player substate.
84:9FEE   8   8   STA $0C16         ; Write $1E to the companion byte as well.
84:9FF1   8   8   RTL
```

### 84:9FFE

Finish the closing hold.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Reset the main player state to zero.
84:A001   8   8   STZ $0BAB         ; Reset the substate to zero.
84:A004   8   8   STZ $0C16         ; Reset the companion byte to zero.
84:A007   8   8   RTL
```

## Sources

- `docs/levels/native-boss-doors.md`
- `docs/levels/native-boss-doors-source.json`
- `docs/parity/penguin-stage-ending/README.md`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `XSharp/Engine/Entities/Objects/BossDoorSprite.cs`
- `XSharp.Audio.Tests/NativeBossDoorSoundTests.cs`

## Open questions

- The ROM inspection is static. No live capture or controller parity run was performed. The existing Penguin movie notes use USA Rev 1 addresses and timing observations.
- XSharp BossDoor.OnOpening checks frameCounter == 44. Compare the origin of that counter with native call 42 before inferring a timing discrepancy. NativeBossDoorSoundTests checks the command count and values without asserting the update index.
- Compare the placement of the first and last horizontal integration in the XSharp player and door update order, especially when the camera already equals the target. This trace does not determine the number of scrolling updates.
- The map helpers are traced through the first cell lookup only. Their indirect reads assume the bank $86 layout identified in native-boss-doors-source.json. Bank setup, contact geometry, the other five hold consumers, remaining effects of the preparation calls and boss admission are outside this trace.
