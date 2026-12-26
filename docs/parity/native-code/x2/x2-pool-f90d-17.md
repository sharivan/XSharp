# X2 — X2 weapon $17 follows the two charged Speed Burner actions

Static X2 USA review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. This pool is driven by player requests and has no stage placement family. Selection $10 and request $04 resolve to weapon $17 via $06AF74. The weapon queues a charged Speed Burner action and follows the player while the current action is $5C or $5E. Preserve the distinction between initialization and later suppression, and between the independent $31 requests in the player and weapon. Losing the action selects $0A before releasing the slot and both counters on its next dispatch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon direct page | +$00 | 1 | Activation flag. The player increments the low byte only after the descriptor succeeds. | `08:B737`, `08:B7EA`, `80:D0CE`, `00:DB69` |
| Weapon direct page | +$01 | 1 | Unscaled even state offset into $02B051. States four, six and eight share the same entry. | `02:B04C`, `02:B05F`, `02:B0B5`, `02:B0C0` |
| Weapon direct page | +$05 | 2 | Integer X copied from the player. | `02:B111`, `02:B173` |
| Weapon direct page | +$08 | 2 | Integer Y copied before the unsigned threshold check. | `02:B116`, `02:B0ED`, `02:B182` |
| Weapon direct page | +$0A | 1 | Weapon ID $17, written via Y before activation and doubled by the weapon scan. | `08:B923`, `80:D100`, `80:D102` |
| Weapon direct page | +$0F | 1 | Second frame byte. The low nibble selects between the two service entries. | `08:C6CD`, `02:B129`, `02:B12B` |
| Weapon direct page | +$11 | 1 | Player attribute bits $70 combined with $06. The auxiliary slot copies only the upper nibble. | `02:B083`, `02:B160`, `02:B162` |
| Weapon direct page | +$16 | 1 | Group $26 in the weapon. The child independently uses group $17. | `02:B09B`, `08:C697`, `01:F19F` |
| Weapon direct page | +$17 | 1 | Frame index with a pending-change flag in bit 7. The local event checks it before the list service clears it. | `08:C6D2`, `08:C6D6`, `02:B125`, `08:C9C1` |
| Weapon direct page | +$20 | 2 | Initializer writes the word $BA39. No later read inside the state machine establishes a specific collision effect. | `02:B087`, `02:B08A` |
| Weapon direct page | +$22 | 4 | Prior integer X and Y words, refreshed only by the ordinary dispatch path. | `80:D0F4`, `80:D0F8` |
| Weapon direct page | +$30 | 1 | Weapon-local flag. Bit zero toggles during active updates, but suppression writes an entire byte and interruption writes $0A. | `02:B065`, `02:B0B0`, `02:B0C2`, `02:B0D1`, `02:B0F9` |
| Weapon direct page | +$31 | 2 | Short base $A1AA. With DBR $05 the unsigned frame index selects a two-byte displacement added back to that base. | `02:B08C`, `02:B08F`, `08:C9DF`, `08:C9E1` |
| Player $09D8 | +$02 | 1 | Current action at $09DA. The follower tests the current action independently of the queued request. | `08:C664`, `08:962F`, `02:B11B` |
| Player $09D8 | +$30 | 1 | Player byte $0A08, set to $80 by either request writer and cleared on the suppressed path. Distinct from weapon +$30. | `08:DD58`, `08:DD66`, `02:B0FB` |
| Player $09D8 | +$33 | 1 | Even selection. $10 and a zero high byte select the reviewed base and surcharge words. | `08:B88A`, `08:B904` |
| Player $09D8 | +$35 | 1 | Active count at $0A0D. Claim increments it, state $0A decrements it. | `08:B735`, `08:B7E8`, `02:B102` |
| Player $09D8 | +$59 | 1 | Request $04 selects the second row. The caller clears this code on return. | `08:B8CC`, `08:B8D1`, `08:B797`, `08:B834` |
| Player $09D8 | +$5E | 1 | Contact byte $0A36. Bit $04 controls whether the initial request is replaced. | `02:B071`, `02:B074` |
| Player $09D8 | +$70 | 1 | $0A48. Any nonzero value suppresses this weapon. The player-side emission test examines bit zero only. | `02:B0A7`, `02:B0E1`, `08:C1D0` |
| Player $09D8 | +$75 | 1 | Player-side child count, capped at six at $08C1DA. The weapon-side emitter does not increment it. | `08:AC8A`, `08:AD09`, `08:C1D6`, `08:C1F5` |
| Player $09D8 | +$7D | 1 | $0A55, checked on admission then incremented on initialization and decremented by state $0A. | `08:B70D`, `08:B84F`, `02:B093`, `02:B105` |
| Player $09D8 | +$A3 | 1 | Pending action at $0A7B. Writers set bit 7 and store either $5C or $5E in the remaining bits. | `08:DD50`, `08:DD5E`, `08:9611`, `08:962D` |
| Low RAM | $1F40 | 2 | Zero bypasses the unsigned height comparison. Otherwise Y greater than this word blocks submission. | `02:B0E8`, `02:B0ED`, `02:B0F3`, `08:C01F` |
| Low RAM | $09CC | 1 | Low bit gates the weapon emitter. The independent player emitter tests two bits. | `02:B148`, `02:B14B`, `08:C1DC`, `08:C1DF` |
| ROM bank $06 | $AF61 | 22 | Two rows of eleven byte IDs. Selection $10 gives $0E on row zero and $17 on row one. | `08:B8FF`, `08:B908`, `08:B90C` |
| Low RAM | $1FC8 | 2 | Energy word at $1FB8 plus selection $10. Both deductions clamp before restoring bits $C000. | `08:B8A0`, `08:B8C6`, `08:B8E7`, `08:B8F9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F93B` | `CC F9` | `80` | `80:F9CC` | `80:D104` | The twenty-fourth local weapon word selects the bridge at $80F9CC. |
| `80:F9CD` | `4C B0 02` | encoded | `02:B04C` | `80:F9CC` | Three-byte operand $4C $B0 $02 enters the weapon state dispatcher. |
| `02:B051` | `5D B0` | `02` | `02:B05D` | `02:B04E` | State $00 selects word 0 to initialize. |
| `02:B053` | `B9 B0` | `02` | `02:B0B9` | `02:B04E` | State $02 selects word 1 to test player action. |
| `02:B055` | `B3 B0` | `02` | `02:B0B3` | `02:B04E` | State $04 selects word 2 to reset then test. |
| `02:B057` | `B3 B0` | `02` | `02:B0B3` | `02:B04E` | State $06 selects word 3 to reset then test. |
| `02:B059` | `B3 B0` | `02` | `02:B0B3` | `02:B04E` | State $08 selects word 4 to reset then test. |
| `02:B05B` | `02 B1` | `02` | `02:B102` | `02:B04E` | State $0A selects word 5 to retire. |
| `08:9690` | `7E AC` | `08` | `08:AC7E` | `08:9631` | Ground action $5C resolves to the first charged movement controller. |
| `08:9692` | `FD AC` | `08` | `08:ACFD` | `08:9631` | Air action $5E resolves to the second charged movement controller. |
| `80:F6B5` | `CC F7` | `80` | `80:F7CC` | `80:D01C` | For the $31 child read the word from $F653 + $62 in bank $80. |
| `80:F7CD` | `77 F1 01` | encoded | `01:F177` | `80:F7CC` | The full three-byte small-slot operand targets $01F177. |
| `06:828A` | `C5 85` | `06` | `06:85C5` | `01:8021` | Two consecutive byte loads at $018021 and $018026 use the $0110 offset from the unshifted entry. |
| `06:96B2` | `0D 98` | `06` | `06:980D` | `00:8715` | Y = $4E from $02B0C7 selects a bank $06 stream through the short directory. |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | Restricted weapon pass. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Ordinary weapon pass. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Dispatch after saving previous coordinates. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Dispatch without updating the coordinate snapshot. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Reserve one of nine weapon records. |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Reserve one of nine weapon records. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Use the common selection and cost logic. |
| `08:B7CB` | `37 B8` | `08` | `08:B837` | `08:B7CA` | Use the common selection and cost logic. |
| `02:B06E` | `4E DD 08` | encoded | `08:DD4E` | `02:B06D` | Queue the ground request unconditionally. |
| `02:B079` | `5C DD 08` | encoded | `08:DD5C` | `02:B078` | Override the request when contact bit $04 is clear. |
| `08:9616` | `9E B9` | `08` | `08:B99E` | `08:9615` | Test pending action admission. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | Apply the admitted action. |
| `02:B097` | `0C B1` | `02` | `02:B10C` | `02:B096` | Copy integer X and Y from the player. |
| `02:B0D4` | `0C B1` | `02` | `02:B10C` | `02:B0D3` | Copy integer X and Y from the player. |
| `02:B0BA` | `1B B1` | `02` | `02:B11B` | `02:B0B9` | Return Z for $5C or $5E. |
| `02:B0C5` | `3C B1` | `02` | `02:B13C` | `02:B0C4` | Run the zero-bias service. |
| `02:B0CA` | `07 87 00` | encoded | `00:8707` | `02:B0C9` | Pass transfer directory offset $4E. |
| `00:870F` | `13 87` | `00` | `00:8713` | `00:870E` | Resolve a data-bank directory word. |
| `02:B0A0` | `90 C6 08` | encoded | `08:C690` | `02:B09F` | Initialize the current sequence. |
| `01:F1A4` | `90 C6 08` | encoded | `08:C690` | `01:F1A3` | Initialize the current sequence. |
| `02:B0D7` | `73 C6 08` | encoded | `08:C673` | `02:B0D6` | Advance the current sequence. |
| `01:F1B0` | `73 C6 08` | encoded | `08:C673` | `01:F1AF` | Advance the current sequence. |
| `02:B0DB` | `25 B1` | `02` | `02:B125` | `02:B0DA` | Handle a changed frame before its flag clears. |
| `02:B137` | `00 80 01` | encoded | `01:8000` | `02:B136` | Use the biased service entry. |
| `02:B142` | `11 80 01` | encoded | `01:8011` | `02:B141` | Use the zero-bias service entry. |
| `02:B0A4` | `B8 C9 08` | encoded | `08:C9B8` | `02:B0A3` | Consume frame changes and resolve +$31. |
| `02:B0DE` | `B8 C9 08` | encoded | `08:C9B8` | `02:B0DD` | Consume frame changes and resolve +$31. |
| `02:B0AD` | `59 D8 00` | encoded | `00:D859` | `02:B0AC` | Submit the active actor. |
| `02:B0F6` | `59 D8 00` | encoded | `00:D859` | `02:B0F5` | Submit the active actor. |
| `01:F1B8` | `59 D8 00` | encoded | `00:D859` | `01:F1B7` | Submit the active actor. |
| `02:B0FF` | `48 B1` | `02` | `02:B148` | `02:B0FE` | Try the independent child under suppressed submission. |
| `02:B150` | `97 DA 00` | encoded | `00:DA97` | `02:B14F` | Allocate a small actor independently of the weapon. |
| `08:C1F0` | `97 DA 00` | encoded | `00:DA97` | `08:C1EF` | Allocate a small actor independently of the weapon. |
| `08:ACA9` | `D0 C1` | `08` | `08:C1D0` | `08:ACA8` | Player-side child request on the ground path. |
| `08:C1E4` | `1D C0` | `08` | `08:C01D` | `08:C1E3` | Check the player height threshold. |
| `08:C1EB` | `19 C2` | `08` | `08:C219` | `08:C1EA` | Test the extra player-side condition. |
| `02:B16C` | `42 CB 08` | encoded | `08:CB42` | `02:B16B` | Fetch the next offset sample. |
| `02:B179` | `42 CB 08` | encoded | `08:CB42` | `02:B178` | Fetch the next offset sample. |
| `01:F1AC` | `5C DB 00` | encoded | `00:DB5C` | `01:F1AB` | Release the small actor. |
| `02:B109` | `67 DB 00` | encoded | `00:DB67` | `02:B108` | Release the larger weapon record. |
| `2F:A072` | `F0 BB 2F` | encoded | `2F:BBF0` | `08:C6A5` | Group $26 selects a three-byte directory entry. $08C6A5 reads the short word and $08C6AD reads the bank. |
| `2F:A045` | `8B C6 2F` | encoded | `2F:C68B` | `08:C6A5` | Group $17 selects a three-byte directory entry. $08C6A5 reads the short word and $08C6AD reads the bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary nine-slot weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Begin at direct page $10D8.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip inactive slots.
80:D0AC   8   8   JSR $D0F0         ; Save coordinates before ordinary dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A new nonzero $1F25 switches to the restricted advance.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Step $40 bytes.
80:D0BA  16   8   CMP #$1318        ; Stop before $1318.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Positive entries bypass controller updates.
80:D0D0   8   8   JSR $D0FA         ; Negative entries skip the coordinate snapshot and enter at $D0FA.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Restricted presentation and advance

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Only resubmit skipped entries with +$0E bit 7 set.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; A cleared mode flag routes back to the ordinary pass.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040        ; Keep the same $40-byte stride.
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Save previous weapon coordinates

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save X as a word before the controller.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save Y alongside X.
```

### 80:D0FA

Doubled local ID dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D0FA  16   8   SEP #$20          ; The ordinary path arrives with M16, the restricted path with M8. Both force A8 here.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear bit 7 before the controller.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A             ; ID $17 becomes offset $2E in X8.
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Read the word at $F90D plus that byte offset.
```

### 80:F9CC

Cross-bank weapon bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9CC   8   8   JSL $02B04C       ; Enter bank $02 with the current weapon direct page.
80:F9D0   8   8   RTS               ; The long return lands here before the near return to the scan.
```

### 02:B04C

Weapon $17 state table

```asm
; Source    M   X   Instruction       Interpretation
02:B04C   8   8   LDX $01           ; Use +$01 as the byte offset without another shift.
02:B04E   8   8   JMP ($B051,X)     ; Six words in program bank $02 include three aliases.
```

### 02:B05D

Set up the player-following slot

```asm
; Source    M   X   Instruction       Interpretation
02:B05D   8   8   LDA #$02
02:B05F   8   8   STA $01           ; Set state $02 for the next dispatch.
02:B061   8   8   LDA #$FF
02:B063   8   8   STA $10           ; Write $FF at +$10.
02:B065   8   8   STZ $30           ; Clear the local flag.
02:B067   8   8   LDA #$02
02:B069   8   8   STA $18
02:B06B   8   8   STZ $12
02:B06D   8   8   JSL $08DD4E       ; First write the player effect code $DC.
02:B071   8   8   LDA $0A36
02:B074   8   8   BIT #$04
02:B076   8   8   BNE $02:B07C      ; With contact bit $04 set, retain $DC.
02:B078   8   8   JSL $08DD5C       ; With the bit clear, replace it with $DE.
02:B07C   8   8   LDA $09E9
02:B07F   8   8   AND #$70
02:B081   8   8   ORA #$06
02:B083   8   8   STA $11           ; Use player attribute bits $70 and force $06.
02:B085   8   8   REP #$20
02:B087  16   8   LDA #$BA39
02:B08A  16   8   STA $20           ; Install the $BA39 word at +$20.
02:B08C  16   8   LDA #$A1AA
02:B08F  16   8   STA $31           ; Install the $A1AA word at +$31.
02:B091  16   8   SEP #$20
02:B093   8   8   INC $0A55         ; Increment player +$7D once.
02:B096   8   8   JSR $B10C         ; Copy integer X and Y.
02:B099   8   8   LDA #$26
02:B09B   8   8   STA $16
02:B09D   8   8   LDA #$00
02:B09F   8   8   JSL $08C690       ; Start group $26, sequence zero.
02:B0A3   8   8   JSL $08C9B8       ; Process changed frame data before testing $0A48.
02:B0A7   8   8   LDA $0A48
02:B0AA   8   8   BNE $02:B0B0      ; Nonzero skips the initial submission.
02:B0AC   8   8   JML $00D859       ; Zero takes the common submission tail.
```

### 02:B0B0

First update with nonzero $0A48

```asm
; Source    M   X   Instruction       Interpretation
02:B0B0   8   8   INC $30           ; Increment +$30 to one. This path never calls $B148.
02:B0B2   8   8   RTL
```

### 02:B0B3

States $04, $06 and $08 reset

```asm
; Source    M   X   Instruction       Interpretation
02:B0B3   8   8   LDA #$02
02:B0B5   8   8   STA $01           ; Restore state $02.
02:B0B7   8   8   STZ $30           ; Zero +$30 and continue to the same action check immediately.
```

### 02:B0B9

Test for either charged action

```asm
; Source    M   X   Instruction       Interpretation
02:B0B9   8   8   JSR $B11B
02:B0BC   8   8   BEQ $02:B0CD      ; Equality with either action takes the follow path.
02:B0BE   8   8   LDA #$0A
02:B0C0   8   8   STA $01           ; On any other action schedule state $0A.
02:B0C2   8   8   STA $30           ; Also store $0A at +$30.
02:B0C4   8   8   JSR $B13C         ; Run the same service used for a zero frame nibble.
02:B0C7   8   8   LDY #$4E
02:B0C9   8   8   JML $008707       ; Tail call with Y equal to $4E. The two counters remain unchanged here.
```

### 02:B0CD

Follow and compare before submission

```asm
; Source    M   X   Instruction       Interpretation
02:B0CD   8   8   LDA $30
02:B0CF   8   8   EOR #$01
02:B0D1   8   8   STA $30           ; Invert only bit zero of +$30.
02:B0D3   8   8   JSR $B10C         ; Refresh position before the animation update.
02:B0D6   8   8   JSL $08C673
02:B0DA   8   8   JSR $B125         ; Test the pending frame before $08C9B8 can clear its high bit.
02:B0DD   8   8   JSL $08C9B8
02:B0E1   8   8   LDA $0A48
02:B0E4   8   8   BNE $02:B0F9      ; A nonzero $0A48 goes directly to the suppressed path.
02:B0E6   8   8   REP #$20
02:B0E8  16   8   LDA $1F40
02:B0EB  16   8   BEQ $02:B0EF      ; A zero word at $1F40 bypasses the comparison.
02:B0ED  16   8   CMP $08           ; Compare the nonzero threshold against the new integer Y as unsigned words.
02:B0EF  16   8   SEP #$20
02:B0F1   8   8   BEQ $02:B0F5      ; Both zero threshold and equality submit.
02:B0F3   8   8   BCC $02:B0F9      ; A strictly smaller nonzero threshold suppresses submission.
02:B0F5   8   8   JML $00D859       ; All remaining cases submit.
```

### 02:B0F9

Suppressed presentation

```asm
; Source    M   X   Instruction       Interpretation
02:B0F9   8   8   STA $30           ; Store the incoming byte at +$30. It is $0A48 or the low byte of $1F40 because CMP leaves A unchanged.
02:B0FB   8   8   STZ $0A08         ; Clear player +$30.
02:B0FE   8   8   JSR $B148         ; Offer a separate small-slot request. State $02 remains active.
02:B101   8   8   RTL
```

### 02:B102

State $0A teardown

```asm
; Source    M   X   Instruction       Interpretation
02:B102   8   8   DEC $0A0D         ; Decrement the shared player action count.
02:B105   8   8   DEC $0A55         ; Balance the increment at $B093.
02:B108   8   8   JML $00DB67       ; Clear the weapon slot through the $40-byte family release helper.
```

### 02:B10C

Copy player coordinates

```asm
; Source    M   X   Instruction       Interpretation
02:B10C   8   8   REP #$20
02:B10E  16   8   LDA $09DD
02:B111  16   8   STA $05           ; Copy only integer X, leaving the fractional byte untouched.
02:B113  16   8   LDA $09E0
02:B116  16   8   STA $08           ; Do the same for Y.
02:B118  16   8   SEP #$20
02:B11A   8   8   RTS
```

### 02:B11B

Two accepted player actions

```asm
; Source    M   X   Instruction       Interpretation
02:B11B   8   8   LDA $09DA
02:B11E   8   8   CMP #$5C          ; Compare player +$02 to ground action $5C.
02:B120   8   8   BEQ $02:B124      ; Return the equality flag immediately on a match.
02:B122   8   8   CMP #$5E          ; Otherwise return the flag from the air action $5E comparison.
02:B124   8   8   RTS
```

### 02:B125

Frame-dependent service selection

```asm
; Source    M   X   Instruction       Interpretation
02:B125   8   8   LDA $17
02:B127   8   8   BPL $02:B13B      ; If +$17 bit 7 is clear, return without a call.
02:B129   8   8   LDA $0F
02:B12B   8   8   AND #$0F
02:B12D   8   8   BEQ $02:B13C      ; Nibble zero takes $B13C instead.
02:B12F   8   8   CLC
02:B130   8   8   ADC #$13
02:B132   8   8   ASL A
02:B133   8   8   TAY               ; Nonzero nibble n supplies Y = 2 * ($13 + n), from $28 through $44.
02:B134   8   8   LDX #$10
02:B136   8   8   JSL $018000       ; X is $10 for this call.
02:B13A   8   8   RTS
```

### 02:B13B

No frame change

```asm
; Source    M   X   Instruction       Interpretation
02:B13B   8   8   RTS               ; Return without altering the service selection.
```

### 02:B13C

Zero-nibble or interrupted-action service

```asm
; Source    M   X   Instruction       Interpretation
02:B13C   8   8   REP #$10
02:B13E   8  16   LDY #$0110        ; Pass the full word $0110.
02:B141   8  16   JSL $018011
02:B145   8  16   SEP #$10          ; Restore byte indexes after the service.
02:B147   8   8   RTS
```

### 02:B148

Conditional small-slot request

```asm
; Source    M   X   Instruction       Interpretation
02:B148   8   8   LDA $09CC
02:B14B   8   8   AND #$01
02:B14D   8   8   BNE $02:B191      ; Odd $09CC values return directly.
02:B14F   8   8   JSL $00DA97       ; Search the $1818 pool, returning X16.
```

### 02:B153

Independent small actor $31

```asm
; Source    M   X   Instruction       Interpretation
02:B153   8  16   BNE $02:B18F      ; Nonzero allocation result skips every child write.
02:B155   8  16   INC $0000,X       ; Claim the free slot before filling it.
02:B158   8  16   LDA #$31
02:B15A   8  16   STA $000A,X       ; Write $31 into this separate pool.
02:B15D   8  16   STZ $000B,X       ; Clear subtype.
02:B160   8  16   LDA $11
02:B162   8  16   AND #$F0
02:B164   8  16   ORA #$04
02:B166   8  16   STA $0011,X       ; Keep the upper attribute nibble and use low nibble four.
02:B169   8  16   REP #$20
02:B16B  16  16   JSL $08CB42
02:B16F  16  16   AND #$000F        ; Keep four low bits of the first sample.
02:B172  16  16   CLC
02:B173  16  16   ADC $05
02:B175  16  16   STA $0005,X       ; Child X is owner X plus 0 to 15.
02:B178  16  16   JSL $08CB42
02:B17C  16  16   AND #$001F        ; Keep five low bits of the second sample.
02:B17F  16  16   STA $0000
02:B182  16  16   LDA $08
02:B184  16  16   CLC
02:B185  16  16   ADC #$FFF0        ; Start sixteen above the owner.
02:B188  16  16   CLC
02:B189  16  16   ADC $0000
02:B18C  16  16   STA $0008,X       ; Child Y ranges from owner Y minus 16 through owner Y plus 15.
02:B18F  16  16   SEP #$30          ; Restore byte widths on failure or success.
02:B191   8   8   RTS
```

### 80:CEB0

Select a weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; At this scheduler site a zero mode byte chooses the ordinary pass.
80:CEB5   8   8   JSR $D0C2         ; Nonzero requests the restricted pass.
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Ordinary weapon pass call

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Run the same slot pool without the sign restriction.
```

### 00:DB02

Find a free weapon slot

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Use the same nine-slot base as the scheduler.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; Success requires a zero header word, then branches to $DAFF.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Each record is $40 bytes.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Exhaustion returns one in A8.
00:DB1B   8  16   RTL
```

### 00:DAFF

Free slot found

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force the Z flag and byte A, leaving X at 16 bits.
00:DB01   8  16   RTL
```

### 00:DA97

Independent small-slot pool

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; The child uses $1818, outside the weapon pool.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Success returns through $DAFF.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Stop before $1D18 after forty records.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return one on exhaustion.
00:DAB0   8  16   RTL
```

### 00:DB67

Weapon retirement

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the first word, freeing the record.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Also clear the +$2C word.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:DD4E

Queue the ground action

```asm
; Source    M   X   Instruction       Interpretation
08:DD4E   8   8   LDA #$DC
08:DD50   8   8   STA $0A7B         ; Store $DC, the request bit plus action $5C.
08:DD53   8   8   LDA #$80
08:DD55   8   8   TRB $0A7D         ; Drop bit 7 from $0A7D.
08:DD58   8   8   STA $0A08         ; Store $80 at $0A08.
08:DD5B   8   8   RTL
```

### 08:DD5C

Replace with the air action

```asm
; Source    M   X   Instruction       Interpretation
08:DD5C   8   8   LDA #$DE
08:DD5E   8   8   STA $0A7B         ; Store $DE, the request bit plus action $5E.
08:DD61   8   8   LDA #$80
08:DD63   8   8   TRB $0A7D         ; Drop bit 7 from $0A7D.
08:DD66   8   8   STA $0A08         ; Store $80 at $0A08 again.
08:DD69   8   8   RTL
```

### 08:962F

Player action dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Use player +$02 as a byte offset.
08:9631   8   8   JMP ($9634,X)     ; The bank $08 word table selects the ground and air controllers used by the follower check.
```

### 08:AC7E

Ground action initialization

```asm
; Source    M   X   Instruction       Interpretation
08:AC7E   8   8   LDX $03
08:AC80   8   8   BNE $08:ACA8      ; Skip first-update writes once +$03 is nonzero.
08:AC82   8   8   INC $03
08:AC84   8   8   LDA #$FF
08:AC86   8   8   STA $1D
08:AC88   8   8   STZ $64
08:AC8A   8   8   STZ $75           ; Reset the separate player-side small-actor count.
08:AC8C   8   8   LDA #$3A
08:AC8E   8   8   JSL $008549
08:AC92   8   8   JSR $B97C
08:AC95   8   8   LDA #$13
08:AC97   8   8   CLC
08:AC98   8   8   ADC $6F
08:AC9A   8   8   JSR $C65A
08:AC9D   8   8   LDA #$10
08:AC9F   8   8   STA $55
08:ACA1   8   8   LDA #$30
08:ACA3   8   8   STA $52           ; Seed the ground timer to $30.
08:ACA5   8   8   JSR $AD8F         ; Apply signed speed setup.
08:ACA8   8   8   JSR $C1D0         ; Run a separate $31 request in the player controller.
```

### 08:ACFD

Air action initialization

```asm
; Source    M   X   Instruction       Interpretation
08:ACFD   8   8   LDX $03
08:ACFF   8   8   BNE $08:AD27      ; The nonzero substate skips initialization.
08:AD01   8   8   INC $03
08:AD03   8   8   LDA #$FF
08:AD05   8   8   STA $1D
08:AD07   8   8   STZ $64
08:AD09   8   8   STZ $75           ; Reset the player-side small-actor count.
08:AD0B   8   8   LDA #$3A
08:AD0D   8   8   JSL $008549
08:AD11   8   8   JSR $B97C
08:AD14   8   8   LDA #$13
08:AD16   8   8   CLC
08:AD17   8   8   ADC $6F
08:AD19   8   8   JSR $C65A
08:AD1C   8   8   LDA #$10
08:AD1E   8   8   STA $55
08:AD20   8   8   LDA #$18
08:AD22   8   8   STA $52           ; Seed the air timer to $18.
08:AD24   8   8   JSR $AD8F         ; Use the same signed speed setup.
```

### 08:C1D0

Independent player request for small ID $31

```asm
; Source    M   X   Instruction       Interpretation
08:C1D0   8   8   LDA $70
08:C1D2   8   8   BIT #$01
08:C1D4   8   8   BNE $08:C216      ; Player +$70 bit zero blocks this request.
08:C1D6   8   8   LDA $75
08:C1D8   8   8   CMP #$06
08:C1DA   8   8   BCS $08:C216      ; Reject counts of six or more.
08:C1DC   8   8   LDA $09CC
08:C1DF   8   8   BIT #$03
08:C1E1   8   8   BNE $08:C216      ; Require both low clock bits clear.
08:C1E3   8   8   JSR $C01D
08:C1E6   8   8   BEQ $08:C1EA      ; Zero passes the height test.
08:C1E8   8   8   BCC $08:C216      ; Otherwise carry clear prevents the claim.
08:C1EA   8   8   JSR $C219
08:C1ED   8   8   BEQ $08:C216      ; Zero from the second helper prevents allocation.
08:C1EF   8   8   JSL $00DA97       ; Request the same small pool as $02B14F.
```

### 08:C1F3

Player-side child placement

```asm
; Source    M   X   Instruction       Interpretation
08:C1F3   8  16   BNE $08:C216      ; Failure bypasses the count and slot writes.
08:C1F5   8  16   INC $75           ; This separate player route increments +$75.
08:C1F7   8  16   INC $0000,X
08:C1FA   8  16   LDA #$31
08:C1FC   8  16   STA $000A,X       ; Child ID $31, subtype zero.
08:C1FF   8  16   STZ $000B,X
08:C202   8  16   LDA $11
08:C204   8  16   STA $0011,X
08:C207   8  16   REP #$21
08:C209  16  16   LDA $08
08:C20B  16  16   ADC #$000F
08:C20E  16  16   STA $0008,X       ; Write player Y plus fifteen.
08:C211  16  16   LDA $05
08:C213  16  16   STA $0005,X       ; Copy player X without random displacement.
08:C216  16  16   SEP #$30
08:C218   8   8   RTS
```

### 80:D018

Small-slot dispatch for $31

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Twice $31 is byte offset $62.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; The small-actor table is $F653.
```

### 80:F7CC

Bridge for both $31 emitters

```asm
; Source    M   X   Instruction       Interpretation
80:F7CC   8   8   JSL $01F177       ; Enter the common child controller.
80:F7D0   8   8   RTS               ; Return to its own scan.
```

### 01:F177

Child $31 initial state

```asm
; Source    M   X   Instruction       Interpretation
01:F177   8   8   LDA $01
01:F179   8   8   BNE $01:F1A7      ; Skip setup if already initialized.
01:F17B   8   8   INC $01           ; Latch the first update.
01:F17D   8   8   STZ $18
01:F17F   8   8   LDA $11
01:F181   8   8   AND #$70
01:F183   8   8   ORA #$04
01:F185   8   8   STA $11           ; Mask attributes to bits $70 and force $04.
01:F187   8   8   STZ $12
01:F189   8   8   REP #$20
01:F18B  16   8   STZ $1A           ; Clear both rate words.
01:F18D  16   8   STZ $1C
01:F18F  16   8   LDA #$0010
01:F192  16   8   LDX $0B
01:F194  16   8   BEQ $01:F199      ; Zero subtype keeps $0010 instead of $0008.
01:F196  16   8   LDA #$0008
01:F199  16   8   STA $1E           ; Store the word at +$1E.
01:F19B  16   8   SEP #$20
01:F19D   8   8   LDA #$17
01:F19F   8   8   STA $16           ; Group $17 here is independent of the spawning weapon ID.
01:F1A1   8   8   LDA $0B
01:F1A3   8   8   JML $08C690       ; Tail select the sequence from the subtype.
```

### 01:F1A7

Child $31 end test

```asm
; Source    M   X   Instruction       Interpretation
01:F1A7   8   8   LDA $0F
01:F1A9   8   8   BPL $01:F1AF      ; A clear sign bit preserves the child.
01:F1AB   8   8   JML $00DB5C       ; Negative status removes the child without retiring the weapon.
```

### 01:F1AF

Child $31 live path

```asm
; Source    M   X   Instruction       Interpretation
01:F1AF   8   8   JSL $08C673       ; Advance the sequence.
01:F1B3   8   8   JSL $00D957       ; Call the motion helper.
01:F1B7   8   8   JML $00D859       ; Submit the child.
```

### 00:8036

Usual absolute data bank

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Select byte widths after the word-mode startup loop.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; PLB sets DBR to $06.
```

### 08:B711

Weapon reservation at the first caller

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; This helper opens X to 16 bits and searches the weapon pool.
```

### 08:B715

First conditional weapon activation

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Exhaustion skips descriptor lookup.
08:B717   8  16   JSR $B837         ; Compute the actor and debit through the shared descriptor route.
08:B71A   8  16   BEQ $08:B795      ; A zero result skips activation.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Store $18 for accepted actor $17.
08:B720   8  16   JSR $C4E9
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A nonzero +$3D blocks ordinary activation even after descriptor processing.
08:B735   8  16   INC $35           ; Increment player +$35.
08:B737   8  16   INC $0000,X       ; Claim the candidate record.
08:B73A   8  16   STZ $0018,X       ; Clear the parameter before any request-specific copy.
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Selection $10 leaves Y zero.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Store subtype zero in that case.
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; With ordinary DBR the $18 pose gate is zero at $06AFF3.
08:B767   8  16   BEQ $08:B795      ; Take the common exit.
```

### 08:B795

First request exit

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8  16   SEP #$10          ; Restore byte indexes.
08:B797   8   8   STZ $59           ; Clear the pending shot code.
08:B799   8   8   RTS
```

### 08:B7C4

Second weapon reservation

```asm
; Source    M   X   Instruction       Interpretation
08:B7C4   8   8   JSL $00DB02       ; A second admission route uses the same physical pool.
```

### 08:B7C8

Second conditional weapon activation

```asm
; Source    M   X   Instruction       Interpretation
08:B7C8   8  16   BNE $08:B832      ; Exhaustion returns immediately through the local exit.
08:B7CA   8  16   JSR $B837         ; Run the same descriptor selection.
08:B7CD   8  16   BEQ $08:B832
08:B7CF   8  16   INC A
08:B7D0   8  16   STA $1F1E         ; Record actor plus one before the final gate.
08:B7D3   8  16   JSR $C4E9
08:B7D6   8  16   BIT $87
08:B7D8   8  16   BVC $08:B7E4
08:B7DA   8  16   LDA #$40
08:B7DC   8  16   TRB $87
08:B7DE   8  16   LDA #$03
08:B7E0   8  16   JSL $008549
08:B7E4   8  16   LDA $3D
08:B7E6   8  16   BNE $08:B832      ; A nonzero +$3D skips activation.
08:B7E8   8  16   INC $35           ; Increment the player count.
08:B7EA   8  16   INC $0000,X       ; Mark the slot active.
08:B7ED   8  16   STZ $0018,X
08:B7F0   8  16   LDA $59
08:B7F2   8  16   BEQ $08:B7F9
08:B7F4   8  16   LDA $A9
08:B7F6   8  16   STA $0018,X
08:B7F9   8  16   LDY #$0000
08:B7FC   8  16   LDA $33
08:B7FE   8  16   CMP #$0C
08:B800   8  16   BNE $08:B80D      ; Selection $10 uses the zero subtype.
08:B802   8  16   LDA $1F35
08:B805   8  16   BEQ $08:B80D
08:B807   8  16   STA $0030,X
08:B80A   8  16   LDY #$0001
08:B80D   8  16   TYA
08:B80E   8  16   STA $000B,X       ; Commit the subtype.
08:B811   8  16   LDA $1F1E
08:B814   8  16   AND #$FF
08:B816   8  16   TAY
08:B817   8  16   LDA $AFDB,Y
08:B81A   8  16   BEQ $08:B832      ; The $18 pose gate again chooses the exit.
```

### 08:B832

Second request exit

```asm
; Source    M   X   Instruction       Interpretation
08:B832   8  16   SEP #$10
08:B834   8   8   STZ $59           ; Clear the pending request and return with byte indexes.
08:B836   8   8   RTS
```

### 08:B837

Descriptor occupancy filter

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856      ; Request $04 proceeds to the selection filter.
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856      ; Selection $10 is outside the exemptions.
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; Reject a nonzero player count.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856      ; Require player +$7D zero as well.
08:B853   8  16   LDA #$00          ; Return zero on conflict.
08:B855   8  16   RTS
```

### 08:B856

Preserve candidate before the special selection

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Selection $10 skips the extra selection $02 test.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Preserve the allocated slot in Y16.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X       ; First read a provisional actor by half the request code.
08:B86A   8  16   STA $000A,Y       ; This ID can be replaced before the header is claimed.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Clear +$12 against the saved candidate.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Selection $10 takes the special-weapon route.
08:B885   8  16   JMP $B926
```

### 08:B888

Base cost and admission gate

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; Load selection and its high byte together. Index $0010 requires the high byte to be zero.
08:B88C  16  16   LDA $AF28,X       ; With DBR $06 the base word is $0100 at $AF38.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0
08:B89D  16  16   LSR $0002         ; Equipment mask $0005 halves the base debit when both bits are set.
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; Zero whole points reject the request.
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA      ; Selection $10 bypasses the $12 minimum check.
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D
```

### 08:C01D

Player-side threshold comparison

```asm
; Source    M   X   Instruction       Interpretation
08:C01D   8   8   REP #$20
08:C01F  16   8   LDA $1F40
08:C022  16   8   BEQ $08:C026      ; Zero leaves Z set.
08:C024  16   8   CMP $08           ; Otherwise compare the unsigned height word against player Y and preserve flags through the width change.
08:C026  16   8   SEP #$20
08:C028   8   8   RTS
```

### 08:C219

Player-side extra sample gate

```asm
; Source    M   X   Instruction       Interpretation
08:C219   8   8   STZ $29
08:C21B   8   8   LDA #$22
08:C21D   8   8   STA $2A           ; First try the $22 Y offset.
08:C21F   8   8   JSL $08CB5C
08:C223   8   8   CMP #$11
08:C225   8   8   BEQ $08:C231      ; A match with $11 returns equality immediately.
08:C227   8   8   LDA #$10
08:C229   8   8   STA $2A           ; Otherwise retry with $10.
08:C22B   8   8   JSL $08CB5C
08:C22F   8   8   CMP #$11          ; Final comparison supplies Z to $C1ED.
08:C231   8   8   RTS
```

### 08:B6E2

First caller early exit

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10
08:B6E4   8   8   STZ $59           ; Discard the pending code without allocating.
08:B6E6   8   8   RTS
```

### 08:B6E7

First admission gate

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Reject if the player count has reached the selection limit.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; Reject a nonzero action latch.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2      ; Bit $04 at player +$A5 blocks the special path.
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2      ; Selection $10 also needs player +$7D zero.
```

### 08:B79A

Second admission gate

```asm
; Source    M   X   Instruction       Interpretation
08:B79A   8   8   STA $0000
08:B79D   8   8   LDA $35
08:B79F   8   8   CMP $67
08:B7A1   8   8   BCS $08:B795      ; Use the same unsigned count cutoff.
08:B7A3   8   8   LDA $1F1E
08:B7A6   8   8   BNE $08:B795      ; The action latch must be clear.
08:B7A8   8   8   LDA $33
08:B7AA   8   8   BEQ $08:B7C4
08:B7AC   8   8   LDA $A5
08:B7AE   8   8   BIT #$04
08:B7B0   8   8   BNE $08:B795      ; Check player +$A5 bit $04 before exemptions.
08:B7B2   8   8   LDA $33
08:B7B4   8   8   CMP #$02
08:B7B6   8   8   BEQ $08:B7C4
08:B7B8   8   8   CMP #$06
08:B7BA   8   8   BEQ $08:B7C4
08:B7BC   8   8   CMP #$0C
08:B7BE   8   8   BEQ $08:B7C4
08:B7C0   8   8   LDA $7D
08:B7C2   8   8   BNE $08:B832      ; The $10 route requires player +$7D zero.
```

### 08:B8BA

Resolve the charged actor

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002         ; Debit the base cost and clamp a negative result to zero.
08:B8BE  16  16   BPL $08:B8C3
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Write the base result with bits $C000 set.
08:B8C9  16  16   STZ $0004         ; Default to the ordinary row at $06AF61.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only request $04 enters the charged row.
08:B8D6  16  16   LDA $AF3E,X       ; Selection $10 reads surcharge $0200 at $06AF4E.
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7
08:B8E4  16  16   LSR $0002         ; Equipment bit zero halves the extra debit.
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002         ; Saturate the second subtraction separately.
08:B8F1  16  16   BPL $08:B8F6
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; An eleven-byte displacement selects the charged row.
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33
08:B906   8  16   LSR A
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Half $10 plus eleven gives $13.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; $06AF74 contains $17. Without that displacement $06AF69 contains $0E.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; The $17 result takes the ordinary record write.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Commit the selected actor

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Store ID $17 via the saved record pointer in Y.
08:B926   8  16   STZ $0012,X       ; On this path X still holds $0013, so this store clears absolute $0025. The record +$12 was already cleared at $B87E.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Return the candidate in X.
08:B92D   8  16   SEP #$20          ; Ensure byte A, also on early exits arriving in word mode.
08:B92F   8  16   RTS
```

### 08:9611

Admit the pending action

```asm
; Source    M   X   Instruction       Interpretation
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; If bit 7 is clear, dispatch without a change.
08:9615   8   8   JSR $B99E
08:9618   8   8   BEQ $08:962F      ; Rejected requests survive this pass.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Strip the request bit from $DC or $DE.
08:961E   8   8   JSR $C664         ; Install the new player action.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; Both weapon writers clear the restore flag. When still clear, skip the saved substate.
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5
08:9629   8   8   LDA $A6
08:962B   8   8   STA $03
08:962D   8   8   STZ $A3           ; Clear the consumed request.
```

### 08:B99E

Player action filter

```asm
; Source    M   X   Instruction       Interpretation
08:B99E   8   8   LDA $02
08:B9A0   8   8   CMP #$0C
08:B9A2   8   8   BEQ $08:B9B0      ; Current action $0C returns with Z set.
08:B9A4   8   8   CMP #$58
08:B9A6   8   8   BNE $08:B9B0      ; Actions other than $0C and $58 return with Z clear.
08:B9A8   8   8   LDA $A3
08:B9AA   8   8   CMP #$8C
08:B9AC   8   8   BEQ $08:B9B1      ; Current $58 admits only request $8C.
08:B9AE   8   8   LDA #$00          ; A pending $DC or $DE against $58 is rejected.
08:B9B0   8   8   RTS
```

### 08:B9B1

Exceptional admission

```asm
; Source    M   X   Instruction       Interpretation
08:B9B1   8   8   LDA #$01          ; Return nonzero only on the exceptional $58 to $8C request path.
08:B9B3   8   8   RTS
```

### 08:C664

Apply action

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store the accepted action in player +$02.
08:C666   8   8   STZ $03           ; Reset its substate.
08:C668   8   8   RTS
```

### 08:C673

Advance the sequence before the local frame test

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the byte timer first.
08:C679   8   8   BNE $08:C6D8      ; A nonzero remainder skips the record read.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance the short script pointer by three.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; A negative flag selects the relative step.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Add the stream displacement before the next record.
08:C68E  16   8   BRA $08:C6C1
```

### 08:C690

Resolve the selected sequence

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save the input sequence, masked later.
08:C697  16  16   LDA $16           ; Take the group from +$16.
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Multiply the group by three to locate a short pointer and bank byte.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Read the low word of the group directory entry.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the third byte for the data bank.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the sequence index.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Fetch the relative sequence word.
08:C6BF  16  16   ADC $14           ; Resolve against the group base.
```

### 08:C6C1

Install the current three-byte frame record

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Save the resolved pointer. The advancing path can arrive with byte indexes.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Load the timer from the first byte.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Copy the second byte to flags.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Store the third byte as the frame index.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Raise bit 7 to signal a pending change.
```

### 08:C6D8

Sequence exit

```asm
; Source    M   X   Instruction       Interpretation
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore the caller widths before the long return.
```

### 08:C9B8

Resolve the relative frame list

```asm
; Source    M   X   Instruction       Interpretation
08:C9B8   8   8   PHP
08:C9B9   8   8   SEP #$30
08:C9BB   8   8   LDA $17
08:C9BD   8   8   BPL $08:C9B6      ; A clear sign bit returns without consuming a change.
08:C9BF   8   8   AND #$7F
08:C9C1   8   8   STA $17           ; Strip the high bit before indexing.
08:C9C3   8   8   PEA $0605         ; Stage bank $05 for the reads and bank $06 for restoration.
08:C9C6   8   8   PLB
08:C9C7   8   8   REP #$30
08:C9C9  16  16   LDA $10
08:C9CB  16  16   AND #$00FF
08:C9CE  16  16   ASL A
08:C9CF  16  16   TAX
08:C9D0  16  16   LDA $7F8000,X     ; Fetch the word indexed by twice the low byte at +$10.
08:C9D4  16  16   STA $0000
08:C9D7  16  16   LDA $17
08:C9D9  16  16   AND #$00FF
08:C9DC  16  16   ASL A             ; Multiply the new frame index by two.
08:C9DD  16  16   TAY
08:C9DE  16  16   CLC
08:C9DF  16  16   LDA ($31),Y       ; Read the offset from $05A1AA plus that index.
08:C9E1  16  16   ADC $31           ; Add the base back to get the list address.
08:C9E3  16  16   TAX
08:C9E4  16  16   LDA $00A4
08:C9E7  16  16   AND #$00FF
08:C9EA  16  16   TAY
08:C9EB  16  16   SEP #$20
08:C9ED   8  16   LDA $0000,X
08:C9F0   8  16   BEQ $08:CA59      ; A zero list byte immediately exits.
```

### 08:CA59

Frame list return setup

```asm
; Source    M   X   Instruction       Interpretation
08:CA59   8  16   PLB               ; Pop bank $06 before restoring the caller flags.
08:CA5A   8  16   PLP
```

### 01:8000

Biased service entry

```asm
; Source    M   X   Instruction       Interpretation
01:8000   8   8   PHP
01:8001   8   8   PHD
01:8002   8   8   SEP #$20
01:8004   8   8   REP #$10
01:8006   8  16   STX $0002         ; Save X, then keep its low byte only.
01:8009   8  16   STZ $0003
01:800C   8  16   ASL $0002         ; Produce a byte displacement of $20 from X = $10.
01:800F   8  16   BRA $01:801D      ; The common path uses Y as a byte offset.
```

### 01:8011

Zero-bias service entry

```asm
; Source    M   X   Instruction       Interpretation
01:8011   8  16   PHP
01:8012   8  16   PHD
01:8013   8  16   SEP #$20
01:8015   8  16   REP #$10
01:8017   8  16   STZ $0002         ; Clear both bias bytes. Y remains $0110.
01:801A   8  16   STZ $0003
```

### 01:801D

Resolve the service pointer

```asm
; Source    M   X   Instruction       Interpretation
01:801D   8  16   PEA $0000
01:8020   8  16   PLD               ; Use zero direct page temporarily.
01:8021   8  16   LDA $817A,Y       ; With Y = $0110 the pointer reads begin at $06:828A.
01:8024   8  16   STA $10
01:8026   8  16   LDA $817B,Y       ; Read the next byte for the high half.
01:8029   8  16   STA $11           ; The assembled pointer is $85C5 in the normal data bank.
```

### 00:8707

Interrupted-action transfer request

```asm
; Source    M   X   Instruction       Interpretation
00:8707   8   8   REP #$20
00:8709  16   8   PHD
00:870A  16   8   LDA #$0000
00:870D  16   8   TCD               ; Switch to zero direct page while retaining Y.
00:870E  16   8   JSR $8713         ; Pass the byte offset $4E into the transfer directory.
```

### 00:8713

Transfer directory consumer

```asm
; Source    M   X   Instruction       Interpretation
00:8713  16   8   REP #$20
00:8715  16   8   LDA $9664,Y       ; Under normal DBR $06, $9664 plus $4E reads $980D.
00:8718  16   8   STA $10           ; Save this short pointer at direct page $10.
00:871A  16   8   LDY #$00
00:871C  16   8   LDX $A4
00:871E  16   8   REP #$21
00:8720  16   8   LDA ($10),Y       ; The stream is read in words.
00:8722  16   8   BIT #$0001
00:8725  16   8   BNE $00:8771      ; Bit zero terminates the stream.
```

### 00:8771

Transfer exit

```asm
; Source    M   X   Instruction       Interpretation
00:8771  16   8   SEP #$30          ; Restore byte widths.
00:8773   8   8   STX $A4           ; Publish the updated cursor.
00:8775   8   8   RTS
```

### 00:8711

Restore the interrupted slot

```asm
; Source    M   X   Instruction       Interpretation
00:8711   8   8   PLD               ; Recover the weapon direct page before the long return.
00:8712   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-speed-burner.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-service-08ba64.md`

## Open questions

- All control flow is static. The ordering of player and weapon passes, damage outcomes, interruptions and visible lifetimes have not been observed in an emulator.
- The action table accepts $04, $06 and $08 as aliases. No incoming write to those values was established for this ID. The $BA39 word is recorded without claiming its downstream interpretation.
- The ordinary data bank is taken as $06 except where the local code switches banks. Service calls and frame pointers describe control only. The data rendered by these services and the distribution of helper samples were not reconstructed.
