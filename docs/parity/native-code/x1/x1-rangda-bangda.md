# X1 — Rangda Bangda wall travel, player bounds and contact flags

X1 USA v1.0, enemy $60 at $88:B452 (file $043452). An active wall runs its motion command, clamps the integer player X even at equality, then tests a wider descriptor against the updated player position. The clamp considers only X and sets a low side bit. The independent overlap test considers both axes and updates the high bits. The dispatcher uses 8-bit indices after SEP #$30. The wall switches explicitly to word coordinates and to 16-bit descriptor indices. Data reads assume the normal $86 data bank, consistent with the $80:801B load and the checked wall table hashes. RangdaWall.OnThink uses strict inequalities and a fixed distance of 16, so its explicit clamp misses the equality and one-pixel cases. Inspect player flags as well as position in future comparisons. In the stage 10 closing pass the east wall retires two visits before the west wall. That first completion starts the nose before the second wall has left the regular scan.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0A | 1 | Enemy type byte. $60 selects the moving-wall trampoline. | `80:D556` |
| Wall actor direct page | +$01 | 1 | Lifecycle table offset in bytes. $00 initializes, $02 updates and $04 publishes completion. | `88:B452`, `88:B554`, `88:B59D` |
| Wall actor direct page | +$02 | 1 | Motion table offset in bytes. $00 is an alternate sequence, $02 closes and $04 reopens. | `88:B487` |
| Wall actor direct page | +$03 | 1 | Zero means initialize this command. Nonzero selects movement. | `88:B51A`, `88:B51E`, `88:B562`, `88:B566` |
| Wall actor direct page | +$05 | 2 | Integer world X in pixels. Horizontal bounds and column alignment use this word. | `88:B52A`, `88:B572`, `88:B5E8`, `88:B616`, `88:B63D`, `88:B66A` |
| Wall actor direct page | +$08 | 2 | Integer world Y in pixels. Both travel tables use $0067. | `88:B52F`, `88:B577`, `88:B5F7` |
| Wall actor direct page | +$0B | 1 | Side byte. Zero selects west and one selects east in the paired coordinate tables. | `88:B520`, `88:B568`, `88:B5DE`, `88:B612` |
| Wall actor direct page | +$11 | 1 | Initial flags $2F west and $6F east. Bit 6 reflects the X offset of the contact descriptor. Map steps also change bit 4. | `88:B469`, `88:B547`, `88:B58D`, `88:B604`, `88:B684`, `84:9C3F` |
| Wall actor direct page | +$1A | 2 | Signed 8.8 horizontal velocity. $0100 is one pixel right per movement update and $FF00 one left. | `88:B537`, `88:B57F` |
| Wall actor direct page | +$20 | 2 | Descriptor address in the data bank. The caller saves the current word, temporarily installs $D579 and restores the saved value on hit or miss. | `88:B476`, `88:B47A`, `88:B5AB`, `88:B5B1`, `88:B5D1`, `84:9C47` |
| Wall actor direct page | +$33 | 1 | Remaining movement ticks. West closes for 65 and east for 63. Both reopen for 64. | `88:B543`, `88:B54E`, `88:B589`, `88:B597` |
| Wall actor direct page | +$35 | 1 | Restoration command byte. Starts at four and increments only on aligned pre-move X. | `88:B585`, `88:B676`, `88:B686` |
| Player slot at $0BA8 | +$05 | 2 | Player integer X at $0BAD. West writes at or below the limit, east at or above it. The separate probe reads the result afterward. | `88:B61C`, `88:B632`, `88:B643`, `88:B65B`, `84:9C21` |
| Player slot at $0BA8 | +$20 | 2 | Player contact descriptor word at $0BC8. A null word forces a probe miss without undoing horizontal correction. | `84:9C16`, `84:9C44` |
| Player slot at $0BA8 | +$2B | 1 | Bit 2 of $0BD3 is tested with a word mask of $0004. When clear, the position is adjusted one pixel toward the wall. Other bits are irrelevant to this test. | `88:B624`, `88:B627`, `88:B64D`, `88:B650` |
| Player slot at $0BA8 | +$2C | 1 | $0BD4 bits 1 and 0 are set by west and east clamps respectively. The box probe separately sets bit 7 on overlap. It sets bit 6 for a wall center left of the adjusted player center and clears it otherwise. A miss leaves bits 7 and 6 alone. | `88:B639`, `88:B662`, `88:B5BE`, `88:B5C3`, `88:B5CD` |
| Room WRAM | $1F42 | 1 | Each wall clears this byte during initialization and writes $80 on terminal dispatch. | `88:B46B`, `88:B5A2` |
| Scratch at $0000 | +$00 | 2 | First a temporary bound, then the horizontal extent sum, then the signed horizontal result. Only valid as a contact correction when carry is set. | `88:B621`, `88:B64A`, `84:9C55`, `84:9CB8`, `88:B5C6` |
| Scratch at $0000 | +$02 | 2 | Vertical extent sum and later signed vertical result for the probe. | `84:9C60`, `84:9CEF`, `84:9CFF` |
| Scratch at $0000 | +$10 | 2 | Zero or $FFFF according to the signed center difference on the current axis. BIT at $0F uses the low byte of this marker as its high byte. | `84:9C7E`, `84:9CA0`, `84:9CB0`, `84:9CCC`, `84:9CE7`, `84:9CF7` |
| Four-byte contact descriptor | +$00 | 1 | Signed X offset, reflected when bit 6 of the corresponding actor flags is set. | `84:9C66`, `84:9C74`, `84:9C80`, `84:9C8E` |
| Four-byte contact descriptor | +$01 | 1 | Signed Y offset. Neither actor applies the X reflection rule to this byte. | `84:9CBC`, `84:9CCE` |
| Four-byte contact descriptor | +$02 | 1 | Horizontal extent in pixels. The normal wall descriptor uses 14 and the temporary one uses 22. | `84:9C4E`, `84:9C52` |
| Four-byte contact descriptor | +$03 | 1 | Vertical extent in pixels. The normal wall descriptor uses 80 and the temporary one uses 88. | `84:9C59`, `84:9C5D` |
| Data bank $86 | $D57D | 8 | Inward starts. Two rows indexed by side, each containing little-endian X then Y. | `88:B527`, `88:B52C` |
| Data bank $86 | $D585 | 4 | Two inward velocities, west then east. Each is a signed word. | `88:B534` |
| Data bank $86 | $D589 | 8 | Outward starts. Two rows indexed by side in the same four-byte layout. | `88:B56F`, `88:B574` |
| Data bank $86 | $D591 | 4 | Two outward velocities, west then east. Each is a signed word. | `88:B57C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9B3` | `A7 FB` | `80` | `80:FBA7` | `80:D55A` | Enemy directory $80:F8F3 plus twice $60. The entry uses the program bank. |
| `80:FBA8` | `52 B4 88` | encoded | `88:B452` | `80:FBA7` | Long call to the moving-wall lifecycle dispatch. |
| `88:B457` | `5D B4` | `88` | `88:B45D` | `88:B454` | Lifecycle offset zero initializes the wall. |
| `88:B459` | `87 B4` | `88` | `88:B487` | `88:B454` | Lifecycle offset two executes the active wall. |
| `88:B45B` | `A0 B5` | `88` | `88:B5A0` | `88:B454` | Lifecycle offset four signals completion. |
| `88:B496` | `9C B4` | `88` | `88:B49C` | `88:B489` | Motion offset zero selects the alternate sequence. |
| `88:B498` | `1A B5` | `88` | `88:B51A` | `88:B489` | Motion offset two starts inward travel. |
| `88:B49A` | `62 B5` | `88` | `88:B562` | `88:B489` | Motion offset four starts outward travel. |
| `88:B48D` | `10 B6` | `88` | `88:B610` | `88:B48C` | Same-bank call to the X-only clamp. |
| `88:B490` | `A9 B5` | `88` | `88:B5A9` | `88:B48F` | Same-bank call to the wider contact probe. |
| `88:B5AF` | `79 D5` | `86` | `86:D579` | `88:B5AE` | Immediate word installed as the contact descriptor at +$20. Absolute indexed reads in the helper use the data bank. |
| `88:B5B7` | `0E 9C 84` | encoded | `84:9C0E` | `88:B5B6` | Shared two-axis contact routine with target X = $0BA8. |
| `88:B54B` | `3E 82 82` | encoded | `82:823E` | `88:B54A` | Apply the inward velocity before testing a new column. |
| `88:B560` | `D6 B5` | `88` | `88:B5D6` | `88:B55F` | Nonterminal step tests for a map stamp. |
| `88:B591` | `68 B6` | `88` | `88:B668` | `88:B590` | Test restoration before the outward movement. |
| `88:B594` | `3E 82 82` | encoded | `82:823E` | `88:B593` | Apply outward velocity after any restoration. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D523

One enemy-loop path enters the dispatcher with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
80:D523  16   8   SEP #$30          ; Set M and X to 8 before inspecting this slot.
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Skip a zero status.
80:D529   8   8   BPL $80:D530      ; A positive status takes another path.
80:D52B   8   8   JSR $D550         ; Negative status enters the common dispatch directly.
80:D52E   8   8   BRA $80:D538      ; Continue to the next slot.
```

### 80:D550

Double the enemy type for a program-bank word table.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Force an 8-bit accumulator.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the slot flags at +$0E.
80:D556   8   8   LDA $0A           ; Read the type, $60 for a moving Rangda wall.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Type $60 uses byte offset $C0 from $80:F8F3.
```

### 80:FBA7

Wall type trampoline.

```asm
; Source    M   X   Instruction       Interpretation
80:FBA7   8   8   JSL $88B452       ; Enter the wall with the actor still in direct page.
80:FBAB   8   8   RTS
```

### 88:B452

Wall lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:B452   8   8   LDX $01           ; Use the lifecycle byte directly, without scaling.
88:B454   8   8   JMP ($B457,X)     ; Word entries at offsets $00, $02 and $04.
```

### 88:B45D

Initialize the wall and its ordinary descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:B45D   8   8   JSL $82827D       ; The shared initializer writes $02 to +$01 at $82:827F.
88:B461   8   8   LDA #$2F
88:B463   8   8   LDX $0B
88:B465   8   8   BEQ $88:B469      ; West keeps $2F, east substitutes $6F.
88:B467   8   8   LDA #$6F
88:B469   8   8   STA $11           ; The sides differ in bit 6.
88:B46B   8   8   STZ $1F42         ; Clear the shared completion byte. New walls reuse the two retired eye addresses on t169, before loading their closing origins on t170.
88:B46E   8   8   LDA #$04
88:B470   8   8   STA $12           ; Initialize +$12 to four.
88:B472   8   8   STA $30           ; Set +$30 from the same accumulator.
88:B474   8   8   LDA #$75
88:B476   8   8   STA $20           ; Low byte of the ordinary descriptor address.
88:B478   8   8   LDA #$D5
88:B47A   8   8   STA $21           ; High byte completes $D575.
88:B47C   8   8   LDA #$9B
88:B47E   8   8   STA $16           ; Initialize +$16 to $9B.
88:B480   8   8   LDA #$0E
88:B482   8   8   JSL $848F07       ; Pass selector $0E to the shared routine.
88:B486   8   8   RTL
```

### 88:B487

Order of action, horizontal correction and contact probe.

```asm
; Source    M   X   Instruction       Interpretation
88:B487   8   8   LDX $02           ; Read the command as a byte offset.
88:B489   8   8   JSR ($B496,X)     ; Call the motion routine. Its RTS returns here even on a setup or final tick.
88:B48C   8   8   JSR $B610         ; Correct player X before testing the contact boxes.
88:B48F   8   8   JSR $B5A9         ; Run the independent wider probe, including when the clamp made no write.
88:B492   8   8   JML $8280B4       ; Tail-call the common actor routine.
```

### 88:B51A

Command $02 sets up inward travel without spending a movement tick.

```asm
; Source    M   X   Instruction       Interpretation
88:B51A   8   8   LDX $03
88:B51C   8   8   BNE $88:B54A      ; Nonzero phase skips initialization and moves.
88:B51E   8   8   INC $03           ; Mark the next call as a movement update.
88:B520   8   8   LDA $0B
88:B522   8   8   ASL A
88:B523   8   8   ASL A
88:B524   8   8   TAX               ; Index a four-byte coordinate pair by side.
88:B525   8   8   REP #$20
88:B527  16   8   LDA $D57D,X       ; Read west $1408 or east $14F6.
88:B52A  16   8   STA $05           ; Write the integer X word.
88:B52C  16   8   LDA $D57F,X       ; Both rows have Y = $0067.
88:B52F  16   8   STA $08           ; Store the integer Y word.
88:B531  16   8   TXA
88:B532  16   8   LSR A
88:B533  16   8   TAX               ; Halve the coordinate offset for the two-byte velocity table.
88:B534  16   8   LDA $D585,X       ; Signed velocities are $0100 west and $FF00 east.
88:B537  16   8   STA $1A           ; Install horizontal velocity.
88:B539  16   8   SEP #$20
88:B53B   8   8   LDA #$41
88:B53D   8   8   LDX $0B
88:B53F   8   8   BEQ $88:B543      ; West keeps $41 ticks. East takes $3F.
88:B541   8   8   LDA #$3F
88:B543   8   8   STA $33           ; Store the movement countdown.
88:B545   8   8   LDA #$10
88:B547   8   8   TRB $11           ; Clear bit 4 of the wall flags.
88:B549   8   8   RTS
```

### 88:B54A

Close one step and choose the final command or an intermediate column.

```asm
; Source    M   X   Instruction       Interpretation
88:B54A   8   8   JSL $82823E       ; Add the signed velocity to the horizontal position.
88:B54E   8   8   DEC $33           ; Count a completed movement tick.
88:B550   8   8   BNE $88:B55D      ; Only a nonterminal tick tests for a column boundary.
88:B552   8   8   LDA #$04
88:B554   8   8   STA $01           ; Schedule lifecycle offset $04 for the next dispatch.
88:B556   8   8   LDA #$03
88:B558   8   8   JSL $848000       ; Issue map command $03 on the terminal tick.
88:B55C   8   8   RTS
```

### 88:B55D

Nonterminal inward step.

```asm
; Source    M   X   Instruction       Interpretation
88:B55D   8   8   LDA #$00
88:B55F   8   8   JMP $B5D6         ; Tail-call the column test with map command zero.
```

### 88:B562

Command $04 uses different starting coordinates for outward travel.

```asm
; Source    M   X   Instruction       Interpretation
88:B562   8   8   LDX $03
88:B564   8   8   BNE $88:B590      ; After setup, move via $88:B590.
88:B566   8   8   INC $03           ; Mark setup complete.
88:B568   8   8   LDA $0B
88:B56A   8   8   ASL A
88:B56B   8   8   ASL A
88:B56C   8   8   TAX               ; Index the outward coordinate pairs by four times the side.
88:B56D   8   8   REP #$20
88:B56F  16   8   LDA $D589,X       ; Read west $1448 or east $14B7.
88:B572  16   8   STA $05           ; Store integer X.
88:B574  16   8   LDA $D58B,X       ; Read Y = $0067 for either side.
88:B577  16   8   STA $08           ; Store integer Y.
88:B579  16   8   TXA
88:B57A  16   8   LSR A
88:B57B  16   8   TAX
88:B57C  16   8   LDA $D591,X       ; Read $FF00 west or $0100 east at twice the side index.
88:B57F  16   8   STA $1A           ; Set the outward velocity.
88:B581  16   8   SEP #$20
88:B583   8   8   LDA #$04
88:B585   8   8   STA $35           ; Start restoration at command $04.
88:B587   8   8   LDA #$40
88:B589   8   8   STA $33           ; Both sides run $40 movement ticks.
88:B58B   8   8   LDA #$10
88:B58D   8   8   TSB $11           ; Set flag bit 4.
88:B58F   8   8   RTS
```

### 88:B590

Restore before stepping outward.

```asm
; Source    M   X   Instruction       Interpretation
88:B590   8   8   JSR $B668         ; Check the current X before moving.
88:B593   8   8   JSL $82823E       ; Apply horizontal velocity.
88:B597   8   8   DEC $33           ; Spend one movement tick.
88:B599   8   8   BNE $88:B59F      ; Leave the lifecycle unchanged until the counter expires.
88:B59B   8   8   LDA #$04
88:B59D   8   8   STA $01           ; Select terminal lifecycle $04.
88:B59F   8   8   RTS
```

### 88:B5A0

Signal wall completion.

```asm
; Source    M   X   Instruction       Interpretation
88:B5A0   8   8   LDA #$80
88:B5A2   8   8   STA $1F42         ; Write $80 to the shared room byte on this wall dispatch. The east and west actors write this at t234 and t236. A single east allocation also reaches the acknowledgement.
88:B5A5   8   8   JML $828398       ; Tail-call the common retirement routine.
```

### 88:B5A9

Temporarily substitute the contact box and set high player flags.

```asm
; Source    M   X   Instruction       Interpretation
88:B5A9   8   8   REP #$10          ; Use 16-bit X and Y for descriptor and object pointers.
88:B5AB   8  16   LDX $20           ; Save the current descriptor, normally $D575.
88:B5AD   8  16   PHX
88:B5AE   8  16   LDX #$D579
88:B5B1   8  16   STX $20           ; Install $D579 for this call only. Its bytes describe zero offsets and extents 22 and 88.
88:B5B3   8  16   LDX #$0BA8        ; X addresses the player slot.
88:B5B6   8  16   JSL $849C0E       ; Carry reports two-axis overlap. Scratch word $0000 gives the signed horizontal result.
88:B5BA   8  16   BCC $88:B5D0      ; A miss preserves all player bits here, even if a low side bit was set earlier.
88:B5BC   8  16   LDA #$80
88:B5BE   8  16   TSB $0BD4         ; Latch bit 7 on overlap. Y=103 sets upper bits $C0 west or $80 east. Y=216 misses for the same X and keeps only any low clamp bit.
88:B5C1   8  16   LDA #$40
88:B5C3   8  16   TSB $0BD4         ; Initially set bit 6 as well.
88:B5C6   8  16   LDY $0000         ; Read a word, so bit 15 determines the sign.
88:B5C9   8  16   BPL $88:B5D0      ; Keep bit 6 for a nonnegative horizontal result.
88:B5CB   8  16   LDA #$40
88:B5CD   8  16   TRB $0BD4         ; A negative result clears only bit 6.
88:B5D0   8  16   PLX
88:B5D1   8  16   STX $20           ; Restore the saved descriptor on both paths.
88:B5D3   8  16   SEP #$10          ; Restore byte indices.
88:B5D5   8   8   RTS
```

### 88:B5D6

Issue a column stamp only at the side-specific inward alignment.

```asm
; Source    M   X   Instruction       Interpretation
88:B5D6   8   8   STA $0000         ; Save the byte command in absolute scratch.
88:B5D9   8   8   REP #$20
88:B5DB  16   8   LDA #$0008
88:B5DE  16   8   LDX $0B
88:B5E0  16   8   BEQ $88:B5E5      ; West keeps eight, east uses seven.
88:B5E2  16   8   LDA #$0007
88:B5E5  16   8   STA $0001         ; Store the required low nibble as a word.
88:B5E8  16   8   LDA $05
88:B5EA  16   8   AND #$000F
88:B5ED  16   8   CMP $0001
88:B5F0  16   8   BNE $88:B60D      ; Skip the stamp unless X modulo 16 matches.
88:B5F2  16   8   LDA $05
88:B5F4  16   8   STA $002C         ; Pass the current integer X to the map routine.
88:B5F7  16   8   LDA $08
88:B5F9  16   8   CLC
88:B5FA  16   8   ADC #$FFB0
88:B5FD  16   8   STA $002E         ; Pass Y minus 80.
88:B600  16   8   SEP #$20
88:B602   8   8   LDA #$10
88:B604   8   8   TSB $11           ; Set flag bit 4.
88:B606   8   8   LDA $0000         ; Reload the original map command.
88:B609   8   8   JSL $848011       ; Call the position-based map entry.
```

### 88:B60D

Restore byte width and return.

```asm
; Source    M   X   Instruction       Interpretation
88:B60D  16   8   SEP #$20          ; Restore an 8-bit accumulator after either the unaligned 16-bit path or the map call.
88:B60F   8   8   RTS
```

### 88:B610

West bound compares unsigned word coordinates and accepts equality.

```asm
; Source    M   X   Instruction       Interpretation
88:B610   8   8   REP #$20          ; Use a 16-bit accumulator. Indices stay 8-bit.
88:B612  16   8   LDX $0B
88:B614  16   8   BNE $88:B63D      ; Nonzero side selects the east calculation with M still 16.
88:B616  16   8   LDA $05
88:B618  16   8   CLC
88:B619  16   8   ADC #$0010        ; West limiting coordinate L = wall X + 16.
88:B61C  16   8   CMP $0BAD
88:B61F  16   8   BCC $88:B665      ; Skip only if L is below player X. Equality enters the write path.
88:B621  16   8   STA $0000         ; Save L in absolute scratch.
88:B624  16   8   LDA $0BD3
88:B627  16   8   BIT #$0004        ; Test bit 2 of the low byte at $0BD3.
88:B62A  16   8   BNE $88:B62F      ; A set bit keeps L unchanged.
88:B62C  16   8   DEC $0000         ; A clear bit chooses L minus one.
88:B62F  16   8   LDA $0000
88:B632  16   8   STA $0BAD         ; Overwrite the player integer X word, leaving the fraction at $0BAC untouched. On t181 the west limit is X=5155. At equality with floor clear the stored X is 5154, fraction unchanged.
88:B635  16   8   SEP #$20
88:B637   8   8   LDA #$02
88:B639   8   8   TSB $0BD4         ; OR $02 into the player contact byte.
88:B63C   8   8   RTS
```

### 88:B63D

East bound mirrors the correction and shares the no-write return.

```asm
; Source    M   X   Instruction       Interpretation
88:B63D  16   8   LDA $05
88:B63F  16   8   SEC
88:B640  16   8   SBC #$0010        ; East limiting coordinate R = wall X minus 16.
88:B643  16   8   CMP $0BAD
88:B646  16   8   BEQ $88:B64A      ; Equality explicitly enters the write path.
88:B648  16   8   BCS $88:B665      ; With equality excluded, skip only when R exceeds player X.
88:B64A  16   8   STA $0000         ; Save R in scratch.
88:B64D  16   8   LDA $0BD3
88:B650  16   8   BIT #$0004        ; Use the same bit 2 as on the west side.
88:B653  16   8   BNE $88:B658      ; A set bit preserves R.
88:B655  16   8   INC $0000         ; A clear bit chooses R plus one.
88:B658  16   8   LDA $0000
88:B65B  16   8   STA $0BAD         ; Commit the integer X only. The east limit is X=5339. At equality with floor clear the stored X is 5340. Floor set gives exactly 5339.
88:B65E  16   8   SEP #$20
88:B660   8   8   LDA #$01
88:B662   8   8   TSB $0BD4         ; OR $01 into the contact byte.
```

### 88:B665

Restore byte width and return.

```asm
; Source    M   X   Instruction       Interpretation
88:B665  16   8   SEP #$20          ; Both skipped writes enter with M = 16. The east write falls through with M already 8.
88:B667   8   8   RTS
```

### 88:B668

Restore one command when pre-move X ends in seven.

```asm
; Source    M   X   Instruction       Interpretation
88:B668   8   8   REP #$20
88:B66A  16   8   LDA $05
88:B66C  16   8   AND #$000F
88:B66F  16   8   CMP #$0007        ; Compare the low nibble with seven on either side.
88:B672  16   8   SEP #$20
88:B674   8   8   BNE $88:B688      ; Skip unaligned pre-move coordinates.
88:B676   8   8   LDA $35
88:B678   8   8   JSL $848000       ; Dispatch the current command.
88:B67C   8   8   LDA $35
88:B67E   8   8   CMP #$07
88:B680   8   8   BNE $88:B686      ; Only command seven changes the wall flag.
88:B682   8   8   LDA #$10
88:B684   8   8   TRB $11           ; Clear bit 4 at the last restoration.
88:B686   8   8   INC $35           ; Increment the command after use.
88:B688   8   8   RTS
```

### 84:9C0E

Probe requires a nonzero current descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read the wall descriptor from direct page with a 16-bit index.
84:9C11   8  16   BNE $84:9C16      ; Continue only for a nonzero pointer.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; A missing wall box returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Require the target descriptor as well.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read the descriptor word at target +$20.
84:9C19   8  16   BNE $84:9C1E      ; Both actors have descriptors.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Otherwise return no contact.
84:9C1D   8  16   RTL
```

### 84:9C1E

Stage coordinates and object flags before borrowing direct page.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save target X.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Save target Y.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Save wall X.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Save wall Y.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Save the target flags at $0008.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Save the wall flags at $0009.
84:9C44   8  16   LDY $0020,X       ; Y now points at the target descriptor.
84:9C47   8  16   LDX $20           ; X now points at the wall descriptor.
84:9C49   8  16   PHD               ; Preserve the actor direct page.
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Use direct page zero for scratch variables until $84:9D03.
```

### 84:9C4E

Add descriptor extents in byte arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Sum the two horizontal extents from descriptor byte 2.
84:9C55   8  16   STA $00           ; Store the low byte, discarding any carry.
84:9C57   8  16   STZ $01           ; Zero-extend to a word.
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Repeat with vertical extents at byte 3.
84:9C60   8  16   STA $02           ; Store their low-byte sum.
84:9C62   8  16   STZ $03           ; Zero-extend the vertical sum.
84:9C64   8  16   REP #$21          ; Select a word accumulator and clear carry before coordinate arithmetic.
```

### 84:9C66

Resolve the signed, optionally reflected horizontal origin offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Skip sign extension if target byte 0 is nonnegative.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07           ; With M = 16, bit 14 of the word at $07 is target flag bit 6.
84:9C76  16  16   BVC $84:9C7C      ; If clear, leave the target offset unchanged. Otherwise negate it.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Save the adjusted target offset.
84:9C7E  16  16   STZ $10           ; Clear the word that will record the sign of the center difference.
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Apply the same sign extension to the wall offset.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; This word includes wall flag bit 6.
84:9C90  16  16   BVC $84:9C96      ; Only a set bit reflects the wall offset. The temporary wall descriptor has zero X offset.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
```

### 84:9C96

Return the signed horizontal penetration in scratch and reject separated X intervals.

```asm
; Source    M   X   Instruction       Interpretation
84:9C96  16  16   ADC $0C           ; Add wall X to its adjusted offset with carry still clear from $84:9C64.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; After both subtractions, A = adjusted wall X minus adjusted target X.
84:9C9E  16  16   BPL $84:9CA6      ; For a nonnegative difference, keep sign marker zero.
84:9CA0  16  16   DEC $10           ; For a negative difference, mark $0010 as $FFFF and take the absolute value.
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04           ; Save absolute center separation.
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract separation from summed extents. Carry stays set for equality.
84:9CAD  16  16   INC A             ; Increment the result without changing carry, so a touching pair has magnitude one.
84:9CAE  16  16   STA $04           ; Save the unsigned result before applying direction.
84:9CB0  16  16   BIT $0F           ; The high byte of this word is the low byte of the marker at $10.
84:9CB2  16  16   BMI $84:9CB8      ; A wall left of the target keeps the positive magnitude. Otherwise negate it.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00           ; Store signed horizontal correction for the caller.
84:9CBA  16  16   BCC $84:9D01      ; A horizontal miss exits immediately with carry clear.
```

### 84:9CBC

Require vertical overlap and preserve its carry for the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Sign-extend the target Y offset when needed.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Save the target Y offset.
84:9CCC  16  16   STZ $10           ; Reset the sign marker for the Y axis.
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Sign-extend wall Y offset when needed.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Finish adjusted wall Y minus adjusted player Y.
84:9CE5  16  16   BPL $84:9CED      ; Positive or zero keeps the marker clear.
84:9CE7  16  16   DEC $10           ; Negative difference marks the sign before taking the magnitude.
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06           ; Save absolute vertical separation.
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Carry is set exactly when the summed Y extents cover the separation, including equality.
84:9CF4  16  16   INC A             ; Convert touching edges to magnitude one without altering carry.
84:9CF5  16  16   STA $06           ; Save the unsigned vertical result.
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; The sign marker selects the sign of the output word.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Store the vertical result. The wall caller only reads the horizontal one.
```

### 84:9D01

Restore the caller context while preserving carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9D01  16  16   SEP #$20          ; Return with M = 8. The index registers remain 16-bit.
84:9D03   8  16   PLD               ; Restore the original actor direct page.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Carry survived the restores and indicates whether both axes passed.
```

## Sources

- `docs/bosses/encounters/X1-Rangda.md`
- `MegaEDXCore/Research/mmx1-rangda-bangda.json`
- `XSharp.Bosses.X1/RangdaWall.cs`
- `XSharp.Bosses.X1/RangdaRoom.cs`
- `XSharp.Tests/X1RangdaTests.cs`
- `tools/parity/test_x1_fortress_victory.py`
- `docs/parity/native-code/x1/x1-actor-5d.md`
- `docs/parity/native-code/x1/x1-actor-5e.md`
- `docs/parity/native-code/x1/x1-actor-5f.md`
- `docs/parity/native-code/x1/x1-shared-849495.md`

## Open questions

- The CPU fixture uses DBR $86, two ordered regular slots and a fixed player descriptor $A552. No emulator movie or managed parity measurement covers these contacts.
- The terrain service maps $0BD3 bit 2 to floor contact. The equality tests seed both values, holding the fraction at 73. Check player pass timing, other descriptors and the managed response to side and overlap bits. RangdaWall.OnThink uses strict edge comparisons and assigns the edge without a one-pixel correction.
- The seeded closing run measures the first acknowledgement at t234 and the second at t236. With only one available slot the east wall still releases the nose. Confirm naturally constrained allocation, command zero and reopening separately.
