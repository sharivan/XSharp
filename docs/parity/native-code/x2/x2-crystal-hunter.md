# X2 — Crystal Hunter hit admission, retained enemy and frozen platform

X2 USA actor $07 stores a receiver pointer before looking up the damage response. On the ordinary positive-damage path a surviving receiver puts the projectile in main routine $08, substate $00. Only the next weapon dispatch checks receiver ID $35 and, for other IDs, changes that receiver to routine $06 and substate $00 in a single word store. The script marker commits formation before the next floor probe, using the saved contact bit. The falling and bouncing paths copy integer coordinates back only after free motion. A floor contact returns before that copy and the shatter test. All addresses are from a static, SHA1-checked LoROM decode. The bank-$06 response and collision records use the data bank assumed by the existing extraction.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $07 weapon record | +$00 | 1 | Nonzero slot status permits scanning. Slots begin at $10D8 and repeat every $40 bytes through $12D8. | `08:D7B1`, `08:D7C7`, `08:D7CB` |
| Actor $07 weapon record | +$01 | 1 | Main dispatch byte. $04 reflects, $06 removes a lethal shot, $08 runs the crystal and $0A removes an excluded shot. | `01:8D1C`, `08:DB82`, `08:DB31`, `08:DB13`, `01:8E31` |
| Actor $07 weapon record | +$02 | 1 | Even substate offset. $00 attaches, $02 forms, $04 falls, $06 bounces, $08 rests and $0A breaks. | `08:DB16`, `01:8DD4`, `01:8E20`, `01:8E96`, `01:8EAD`, `01:8EE4`, `01:8F06` |
| Actor $07 weapon record | +$03 | 1 | Nested state cleared for capture or shatter and set to $02 on shatter entry. | `08:DB19`, `01:8F08`, `01:8FD1`, `01:8F16` |
| Actor $07 weapon record | +$05 | 2 | Integer X in pixels. The independent fractional byte at +$04 is outside both word copies. | `01:8E42`, `01:8FA4` |
| Actor $07 weapon record | +$08 | 2 | Integer Y in pixels. The independent fractional byte at +$07 is outside both word copies. | `01:8E47`, `01:8FA9` |
| Actor $07 weapon record | +$0A | 1 | Actor ID. The receiver masks the word load to eight bits and uses ID $07 as the response column. | `00:D100`, `08:DAA0`, `08:DAA3`, `08:DAA9` |
| Actor $07 weapon record | +$0E | 1 | Drawing byte. The post-dispatch test considers zero for substates $04 and higher. Shatter explicitly clears it. | `00:D0FE`, `01:8DDF`, `01:8F6A` |
| Actor $07 weapon record | +$0F | 1 | Bit 7 marks the formation transition and is checked before advancing the animation. | `01:8E6A`, `01:8E6C`, `01:8E9C` |
| Actor $07 weapon record | +$1A | 2 | Signed horizontal velocity in native subpixels per update. Reversal negates the word and the formation marker clears it. | `01:8D96`, `01:8E83` |
| Actor $07 weapon record | +$1C | 2 | Signed vertical velocity, positive upward. The first landing stores the logical half of its two's-complement negative. | `01:8E54`, `01:8E85`, `01:8EBE`, `01:8ECD`, `01:8EF1` |
| Actor $07 weapon record | +$1E | 2 | Gravity word initialized to $0040 when formation completes. The low byte supplies the movement decrement. | `01:8E8A`, `01:8EC3` |
| Actor $07 weapon record | +$20 | 2 | Bank-$06 box address. The four bytes encode offsets and half-extents in pixels. The normal box at $B69C is (0,0,16,21), the temporary break box at $B698 is (0,6,16,15). | `01:8E52`, `01:8FB6`, `01:8FD6` |
| Actor $07 weapon record | +$2B | 1 | Floor contact in bit 2. Formation reads the prior result, while falling and bouncing read immediately after probing. | `01:8E8E`, `01:8E98`, `01:8EA5`, `01:8EDC` |
| Actor $07 weapon record | +$2C | 1 | Player contact flags seeded with $80. Bit 0 controls an extra helper after contact resolution. | `01:8F79`, `01:8F96`, `01:8F99` |
| Actor $07 weapon record | +$30 | 1 | Nonzero value excludes the slot from the common scan. Reversal sets 30 before decrementing on the same dispatch. | `08:D7B6`, `08:DB23`, `08:DB93`, `01:8DA0`, `01:8DA6` |
| Actor $07 weapon record | +$38 | 2 | Low WRAM receiver address copied from D before the response lookup. Meaningful for follow and cleanup only once attachment has succeeded. | `08:DAAE`, `08:DAAF`, `01:8E24`, `01:8DE5`, `01:8FA2` |
| Actor $07 weapon record | +$3A | 1 | Remaining settled dispatches. A zero initial value disables the countdown. Only the transition from one to zero requests shattering. | `01:8E58`, `01:8E61`, `01:8EFC`, `01:8F00` |
| Receiver record | +$01 | 2 | Adjacent main state and substate bytes. Little-endian $0006 writes $06 then $00, leaving status and +$03 intact. | `01:8E49`, `01:8E4C` |
| Receiver record | +$05 | 2 | Integer X. Initial attachment reads the receiver and free movement writes it back. | `01:8E3F`, `01:8FA6` |
| Receiver record | +$08 | 2 | Integer Y. A floor snap alone does not trigger this follow write. | `01:8E44`, `01:8FAB` |
| Receiver record | +$0A | 1 | ID $35 skips attachment even after a surviving ordinary hit. | `01:8E26`, `01:8E29` |
| Receiver record | +$0C | 2 | Optional WRAM offset. A nonzero word leads to one byte being cleared in bank $7E. | `01:8DF0`, `01:8DF6`, `01:8DFC` |
| Receiver record | +$0E | 1 | Nonzero value required for the illustrated hit scan. Retirement clears the word beginning here. | `08:D7A8`, `01:8DED` |
| Receiver record | +$27 | 1 | Health in bits 0 through 6. The scan clears bit 7 and ordinary hits set it after deciding survival. | `08:D79C`, `08:D7A0`, `08:DB09`, `08:DB28`, `08:DB36` |
| Receiver record | +$28 | 1 | Response row number. Multiply by two for a little-endian relative offset, then add the projectile ID as a byte column. | `08:DAB2`, `08:DAB7`, `08:DAB9`, `08:DABD`, `08:DAD4` |
| Receiver record | +$30 | 1 | The common scan exits if this receiver gate is nonzero before checking any weapon. | `08:D7A4`, `08:D7A6` |
| Low WRAM mirror | $09F3 | 1 | High byte of player horizontal speed, in integer pixels per update. Its byte magnitude must be at least three after overlap. | `01:8FC1`, `01:8FC6`, `01:8FC9` |
| Low WRAM mirror | $0A0D | 1 | Shared outgoing count decremented at formation or an earlier removal. Successful fragment reservations also increment it. | `01:8E72`, `01:8DB2`, `01:8F6D`, `01:8F2A` |
| Low WRAM mirror | $0A82 | 1 | Total ordinary Crystal Hunter count. Retained through formation, released on removal. | `01:8E03`, `01:8DB5`, `01:8F70` |
| Low WRAM mirror | $1F45 | 1 | Shared count incremented on retained attachment and decremented on retained cleanup. ID $35 bypasses both operations. | `01:8E38`, `01:8E00` |
| Low WRAM mirror | $1F72 | 1 | Nonzero scene value seeds a $F0 lifetime at attachment. | `01:8E5A`, `01:8E5D`, `01:8E61` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Program-bank jump from a successful overlap to receiver classification. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response $80 masks to byte offset zero in the bank-$08 special-handler directory. |
| `00:F91B` | `7C F9` | `00` | `00:F97C` | `00:D104` | Word at $F90D + 2 times $07 selects the weapon trampoline. |
| `00:F97D` | `1C 8D 01` | encoded | `01:8D1C` | `00:F97C` | Long-call operand for ordinary Crystal Hunter. |
| `01:8D25` | `8E 8D` | `01` | `01:8D8E` | `01:8D1E` | Bank-$01 main directory at $8D21 plus even byte offset $04 reflection. |
| `01:8D27` | `AE 8D` | `01` | `01:8DAE` | `01:8D1E` | Bank-$01 main directory at $8D21 plus even byte offset $06 lethal-hit removal. |
| `01:8D29` | `D4 8D` | `01` | `01:8DD4` | `01:8D1E` | Bank-$01 main directory at $8D21 plus even byte offset $08 crystal controller. |
| `01:8D2B` | `6D 8F` | `01` | `01:8F6D` | `01:8D1E` | Bank-$01 main directory at $8D21 plus even byte offset $0A exception cleanup. |
| `01:8E12` | `1E 8E` | `01` | `01:8E1E` | `01:8DD6` | Bank-$01 subroutine directory at $8E12 plus even byte offset $00 attach. |
| `01:8E14` | `6A 8E` | `01` | `01:8E6A` | `01:8DD6` | Bank-$01 subroutine directory at $8E12 plus even byte offset $02 form. |
| `01:8E16` | `A1 8E` | `01` | `01:8EA1` | `01:8DD6` | Bank-$01 subroutine directory at $8E12 plus even byte offset $04 fall. |
| `01:8E18` | `D8 8E` | `01` | `01:8ED8` | `01:8DD6` | Bank-$01 subroutine directory at $8E12 plus even byte offset $06 bounce. |
| `01:8E1A` | `FC 8E` | `01` | `01:8EFC` | `01:8DD6` | Bank-$01 subroutine directory at $8E12 plus even byte offset $08 settle. |
| `01:8E1C` | `14 8F` | `01` | `01:8F14` | `01:8DD6` | Bank-$01 subroutine directory at $8E12 plus even byte offset $0A shatter. |
| `01:8E50` | `9C B6` | `06` | `06:B69C` | `01:8E4F` | Immediate word loaded for weapon +$20. Interpreted in data bank $06 as the body collision rectangle. |
| `01:8FB4` | `98 B6` | `06` | `06:B698` | `01:8FB3` | Immediate word installed for the overlap check only, using the same bank-$06 box layout. |
| `01:8ED0` | `A0 8F` | `01` | `01:8FA0` | `01:8ECF` | First free-motion path copies the new integer position. |
| `01:8EF4` | `A0 8F` | `01` | `01:8FA0` | `01:8EF3` | Second free-motion path calls the same retained-body copy. |
| `01:8E99` | `5E CD 08` | encoded | `08:CD5E` | `01:8E98` | Long-call operand for the floor probe on every formation tick after attachment. |
| `01:8FBC` | `65 D8 08` | encoded | `08:D865` | `01:8FBB` | Long-call operand for the alternate player overlap test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D79A

Scan enemy contacts with M8, as required by the one-byte mask. REP widens indexes and clears overflow.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Use word indexes for weapon-slot addresses. The initial index width is immaterial after this instruction.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Strip the high health flag and store the low seven bits even on a later rejection.
08:D7A2   8  16   BEQ $08:D7D0      ; Reject zero remaining health.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A nonzero receiver +$30 prevents the scan.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require nonzero receiver +$0E.
08:D7AC   8  16   LDX #$10D8        ; Start at weapon slot $10D8.
08:D7AF   8  16   SEP #$20          ; Each iteration restores byte data after the word stride calculation.
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip an inactive slot.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip a weapon with nonzero +$30.
08:D7BB   8  16   JSL $08D865       ; Test overlap with the receiver still in D and the weapon address in X.
08:D7BF   8  16   BCC $08:D7C4      ; No overlap advances to the next slot.
08:D7C1   8  16   JMP $DA9B         ; The first overlap tail-jumps to the receiver, keeping M8 and X16.
```

### 08:D7C4

Advance by one weapon record or finish with no result.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21          ; Select word arithmetic and clear carry before adding the stride.
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; The nine candidate slots have a $40-byte stride.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Loop below exclusive bound $1318. Return in byte mode on exhaustion or rejection.
08:D7D0  16  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; Return zero without selecting a hit.
08:D7D4   8   8   RTL
```

### 08:DA9B

Write the Crystal Hunter target and classify the response.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Store the weapon address as a word.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Save the zero-extended projectile ID for the response column.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only ID $07 performs this target-pointer write.
08:DAAE  16  16   TDC               ; D holds the receiver record, independent of the projectile record in X.
08:DAAF  16  16   STA $0038,X       ; Save D into weapon +$38 before any rejection, deflection or HP debit.
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double receiver +$28 for a word offset in the row directory.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; For rows 1, 2 and 3 read relative offsets $0066, $00FE and $0124 from the table at $06:F3A4.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the zero-extended projectile ID to the row offset. This is a byte column.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005         ; Clear the special-result byte before classifying the response.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Keep the projectile ID across scratch reuse.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Set the provisional result to one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA               ; Zero the hidden high accumulator byte before later transferring the byte selector to a word index.
08:DAD4   8  16   LDA $F3A4,Y       ; Column $07 reads $01 at $06:F411 and $80 at both $06:F4A9 and $06:F4CF.
08:DAD7   8  16   BPL $08:DAE7      ; A clear sign bit goes to ordinary damage handling.
08:DAD9   8  16   STX $0000         ; Save the projectile pointer while X becomes a dispatch offset.
08:DADC   8  16   AND #$7F          ; Mask bit 7. The remainder is already a byte offset.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Response $80 selects the first program-bank word at $08:DB79.
08:DAE2   8  16   LDX $0000         ; Restore the original weapon address after the special handler.
08:DAE5   8  16   BRA $08:DB38      ; Bypass HP subtraction and the hit-flag write.
```

### 08:DAE7

For ordinary responses, debit HP before assigning the capture routine.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; Nonzero response keeps the preliminary result byte.
08:DAE9   8  16   STZ $0004         ; Zero response clears the result but rejoins the HP calculation.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7      ; ID $19 takes a separate cue path.
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; ID $07 skips that path along with other IDs outside $19 and $1A.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; Issue the separate $34 request for IDs $19 or $1A.
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Mask the previous high bit before the subtraction.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the selected byte from the low seven HP bits.
08:DB05   8  16   BMI $08:DB28      ; A negative result goes to the lethal branch.
08:DB07   8  16   BEQ $08:DB28      ; Exact zero is lethal as well. Row 1 with one HP cannot form a crystal here.
08:DB09   8  16   STA $27           ; Store the positive remainder.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Request $20 at accepted contact, before formation.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set weapon main routine $08. Actor $07 resolves it through $01:8D29.
08:DB16   8  16   STZ $0002,X       ; Initialize the capture substate to zero.
08:DB19   8  16   STZ $0003,X       ; Also clear the nested state byte.
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; ID $0F skips the weapon gate increment.
08:DB23   8  16   INC $0030,X       ; Actor $07 increments +$30 to exclude this slot from the next contact scan.
08:DB26   8  16   BRA $08:DB34      ; Join the receiver hit-flag update.
```

### 08:DB28

Separate lethal hits from routine $08 and mark ordinary contact.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Discard the low HP bits.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Set the result to $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Use weapon main routine $06 for a lethal result, distinct from receiver routine $06 during attachment.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the high bit on both ordinary branches, including the zero-HP result.
```

### 08:DB7D

Handle response $80 without assigning the capture substate.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Retrieve the weapon address saved before dispatch.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Main routine $04 selects reversal on actor $07.
08:DB85   8  16   STZ $0002,X       ; Reset the weapon substate.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96      ; ID $04 skips the increment.
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; ID $0F also skips it.
08:DB93   8  16   INC $0030,X       ; Block another contact for actor $07.
08:DB96   8  16   STZ $0004         ; Clear the ordinary result.
08:DB99   8  16   INC $0005         ; Set the special-result byte by incrementing the cleared scratch slot.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Request $2A and return to the special-response caller.
08:DBA2   8  16   RTS
```

### 00:D0A6

Ordinary weapon-slot entry after TCD.

```asm
; Source    M   X   Instruction       Interpretation
00:D0A6  16   8   SEP #$30          ; Establish M8 and X8 before reading the slot.
00:D0A8   8   8   LDA $00
00:D0AA   8   8   BEQ $00:D0AF      ; Skip inactive slots.
00:D0AC   8   8   JSR $D0F0         ; Dispatch a live weapon in its own direct page.
```

### 00:D0F0

Save previous integer position before selecting the actor.

```asm
; Source    M   X   Instruction       Interpretation
00:D0F0   8   8   REP #$20
00:D0F2  16   8   LDA $05
00:D0F4  16   8   STA $22           ; Save X as a word.
00:D0F6  16   8   LDA $08
00:D0F8  16   8   STA $24           ; Save Y as a word.
00:D0FA  16   8   SEP #$20
00:D0FC   8   8   LDA #$80
00:D0FE   8   8   TRB $0E           ; Clear bit 7 of the drawing byte, preserving the other bits.
00:D100   8   8   LDA $0A
00:D102   8   8   ASL A             ; Double the one-byte actor ID for the word directory.
00:D103   8   8   TAX
00:D104   8   8   JMP ($F90D,X)     ; Actor $07 selects entry $00:F91B.
```

### 00:F97C

Actor $07 trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:F97C   8   8   JSL $018D1C       ; Enter bank $01 with M8 and X8.
00:F980   8   8   RTS
```

### 01:8D1C

Index the main routine with the already-even state byte.

```asm
; Source    M   X   Instruction       Interpretation
01:8D1C   8   8   LDX $01           ; Read only the weapon main state.
01:8D1E   8   8   JMP ($8D21,X)     ; Main states $04, $06, $08 and $0A select reflection, lethal cleanup, the crystal controller and deferred cleanup.
```

### 01:8D8E

Return a reflected shot to flight.

```asm
; Source    M   X   Instruction       Interpretation
01:8D8E   8   8   REP #$20
01:8D90  16   8   LDA $1A
01:8D92  16   8   EOR #$FFFF
01:8D95  16   8   INC A
01:8D96  16   8   STA $1A           ; Store two's-complement negative horizontal velocity.
01:8D98  16   8   SEP #$20
01:8D9A   8   8   LDA #$02
01:8D9C   8   8   STA $01           ; Set main state $02 for flight.
01:8D9E   8   8   LDA #$1E
01:8DA0   8   8   STA $30           ; Set +$30 to 30, immediately falling into the shared decrement.
01:8DA2   8   8   LDA $30
01:8DA4   8   8   BEQ $01:8DA8      ; Zero skips the decrement.
01:8DA6   8   8   DEC $30           ; The reflection update itself leaves 29 in the gate.
```

### 01:8DAE

Remove the ordinary projectile after a lethal hit.

```asm
; Source    M   X   Instruction       Interpretation
01:8DAE   8   8   JSL $08E167       ; Request the impact effect via the shared helper.
01:8DB2   8   8   DEC $0A0D         ; Release the outgoing count.
01:8DB5   8   8   DEC $0A82         ; Release the total count.
01:8DB8   8   8   JML $00DB67       ; Clear the weapon through the shared tail.
```

### 01:8DD4

Run the capture substate before testing the resulting substate and draw status.

```asm
; Source    M   X   Instruction       Interpretation
01:8DD4   8   8   LDX $02           ; Use the current substate as a byte offset.
01:8DD6   8   8   JSR ($8E12,X)     ; Call one of six bank-$01 handlers.
01:8DD9   8   8   LDA $02           ; Read the potentially changed substate after the handler returns.
01:8DDB   8   8   CMP #$04
01:8DDD   8   8   BCC $01:8E0A      ; Substates below $04 always reach the presentation tail.
01:8DDF   8   8   LDA $0E
01:8DE1   8   8   BNE $01:8E0A      ; For $04 and above, a nonzero draw byte also reaches that tail.
```

### 01:8DE3

Release the retained enemy when the post-handler draw byte is zero.

```asm
; Source    M   X   Instruction       Interpretation
01:8DE3   8   8   REP #$30
01:8DE5  16  16   LDX $38           ; Load the word pointer retained in the weapon.
01:8DE7  16  16   STZ $0000,X       ; Clear receiver +$00 and +$01 together.
01:8DEA  16  16   STZ $0002,X       ; Clear receiver +$02 and +$03.
01:8DED  16  16   STZ $000E,X       ; Clear receiver +$0E and +$0F.
01:8DF0  16  16   LDA $000C,X       ; Read the optional receiver link before testing whether it exists.
01:8DF3  16  16   TAX
01:8DF4  16  16   SEP #$20
01:8DF6   8  16   BEQ $01:8E00      ; Skip the secondary write on a null link.
01:8DF8   8  16   PEA $067E         ; Push bank values so the first PLB selects $7E and the second restores $06.
01:8DFB   8  16   PLB
01:8DFC   8  16   STZ $0000,X       ; Clear a single byte at the linked WRAM offset.
01:8DFF   8  16   PLB               ; Restore data bank $06 from the other stacked byte.
01:8E00   8  16   DEC $1F45         ; Release the count incremented when the receiver was attached.
01:8E03   8  16   DEC $0A82         ; Release the total actor count. Formation has already released the outgoing count.
01:8E06   8  16   JML $00DB67       ; Tail-jump to weapon cleanup with X still 16-bit.
```

### 01:8E0A

Presentation path entered from the byte-mode branches at $01:8DDD and $01:8DE1.

```asm
; Source    M   X   Instruction       Interpretation
01:8E0A   8   8   JSL $08C9B8       ; Run the common presentation helper.
01:8E0E   8   8   JML $00D859       ; Tail-jump to the draw and visibility routine.
```

### 01:8E1E

Exclude receiver ID $35 on the first capture dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8E1E   8   8   LDA #$02
01:8E20   8   8   STA $02           ; Advance the substate to $02 before the exception test.
01:8E22   8   8   REP #$10
01:8E24   8  16   LDX $38           ; Load receiver record address with a word index.
01:8E26   8  16   LDA $000A,X       ; Read its ID as a byte.
01:8E29   8  16   CMP #$35
01:8E2B   8  16   SEP #$10
01:8E2D   8   8   BNE $01:8E38      ; Any other ID takes the retained-body path.
01:8E2F   8   8   LDA #$0A
01:8E31   8   8   STA $01           ; ID $35 changes weapon main state to $0A for removal on the next dispatch.
01:8E33   8   8   JSL $08E167       ; Request the impact effect and return without changing the receiver to state $06.
01:8E37   8   8   RTS
```

### 01:8E38

Attach the receiver and initialize formation.

```asm
; Source    M   X   Instruction       Interpretation
01:8E38   8   8   INC $1F45         ; Count the retained crystal only after the ID exception.
01:8E3B   8   8   REP #$30
01:8E3D  16  16   LDX $38           ; Reload the word pointer after the earlier byte-index reset.
01:8E3F  16  16   LDA $0005,X
01:8E42  16  16   STA $05           ; Set integer X from the receiver. Weapon +$04 retains its own fraction.
01:8E44  16  16   LDA $0008,X
01:8E47  16  16   STA $08           ; Set integer Y without overwriting weapon +$07.
01:8E49  16  16   LDA #$0006
01:8E4C  16  16   STA $0001,X       ; The word $0006 sets receiver main state $06 and clears its substate in one write.
01:8E4F  16  16   LDA #$B69C
01:8E52  16  16   STA $20           ; Install the $06:B69C body box.
01:8E54  16  16   STZ $1C           ; Clear vertical velocity. Horizontal velocity is cleared later on the marker.
01:8E56  16  16   SEP #$30
01:8E58   8   8   STZ $3A           ; Default to no countdown.
01:8E5A   8   8   LDA $1F72
01:8E5D   8   8   BEQ $01:8E63      ; A zero scene byte skips the limited lifetime.
01:8E5F   8   8   LDA #$F0
01:8E61   8   8   STA $3A           ; Seed 240 settled updates.
01:8E63   8   8   LDA #$02
01:8E65   8   8   JSL $08C690       ; Select script 2 and return before the formation floor probe.
01:8E69   8   8   RTS
```

### 01:8E6A

Use the existing animation marker and saved ground contact before refreshing either.

```asm
; Source    M   X   Instruction       Interpretation
01:8E6A   8   8   LDA $0F
01:8E6C   8   8   BPL $01:8E98      ; A clear bit 7 bypasses the transition but still probes the floor and advances animation.
01:8E6E   8   8   LDA #$08
01:8E70   8   8   STA $02           ; Provisionally select settled substate $08.
01:8E72   8   8   DEC $0A0D         ; Release only the outgoing weapon count.
01:8E75   8   8   LDA #$43
01:8E77   8   8   JSL $00851E       ; Request formation cue $43.
01:8E7B   8   8   LDA #$03
01:8E7D   8   8   JSL $08C690       ; Select script 3.
01:8E81   8   8   REP #$20
01:8E83  16   8   STZ $1A           ; Clear horizontal speed as a word.
01:8E85  16   8   STZ $1C           ; Clear vertical speed as a word.
01:8E87  16   8   LDA #$0040
01:8E8A  16   8   STA $1E           ; Write gravity $0040.
01:8E8C  16   8   SEP #$20
01:8E8E   8   8   LDA $2B
01:8E90   8   8   BIT #$04
01:8E92   8   8   BNE $01:8E98      ; The old ground bit retains $08. The fresh probe has not yet run.
01:8E94   8   8   LDA #$04
01:8E96   8   8   STA $02           ; Without saved support, choose falling substate $04.
01:8E98   8   8   JSL $08CD5E       ; Refresh floor contact, including on an unmarked formation update.
01:8E9C   8   8   JSL $08C673       ; Advance the current animation after probing.
01:8EA0   8   8   RTS
```

### 01:8EA1

On first floor contact, bounce and return before copying the position.

```asm
; Source    M   X   Instruction       Interpretation
01:8EA1   8   8   JSL $08CD5E       ; Probe before applying gravity.
01:8EA5   8   8   LDA $2B
01:8EA7   8   8   BIT #$04
01:8EA9   8   8   BEQ $01:8EC3      ; No support takes the free-motion path.
01:8EAB   8   8   LDA #$06
01:8EAD   8   8   STA $02           ; Select bounce substate $06.
01:8EAF   8   8   LDA #$1E
01:8EB1   8   8   JSL $08DFA9       ; Invoke the landing helper with $1E.
01:8EB5   8   8   REP #$20
01:8EB7  16   8   LDA $1C
01:8EB9  16   8   EOR #$FFFF        ; Begin negating the signed native vertical word.
01:8EBC  16   8   INC A
01:8EBD  16   8   LSR A             ; Logical shift halves the negated word, dropping its low bit.
01:8EBE  16   8   STA $1C           ; Store bounce velocity and return before follow, break and solid-contact helpers.
01:8EC0  16   8   SEP #$20
01:8EC2   8   8   RTS
```

### 01:8EC3

Move a freely falling crystal.

```asm
; Source    M   X   Instruction       Interpretation
01:8EC3   8   8   JSL $00D919       ; Apply gravity and integrate position.
01:8EC7   8   8   LDA #$FB
01:8EC9   8   8   CMP $1D
01:8ECB   8   8   BMI $01:8ECF      ; Branch on the sign of $FB minus the current high velocity byte.
01:8ECD   8   8   STA $1D           ; Clamp only the high byte. The low byte survives.
01:8ECF   8   8   JSR $8FA0         ; Copy integer coordinates to the receiver after integration.
01:8ED2   8   8   JSR $8FB1         ; Check for player-induced shattering.
01:8ED5   8   8   JMP $8F77         ; Continue with the player contact routine.
```

### 01:8ED8

Settle on the second landing, otherwise integrate and follow.

```asm
; Source    M   X   Instruction       Interpretation
01:8ED8   8   8   JSL $08CD5E       ; Refresh the floor bit.
01:8EDC   8   8   LDA $2B
01:8EDE   8   8   BIT #$04
01:8EE0   8   8   BEQ $01:8EE7      ; Branch to movement when the floor bit is clear.
01:8EE2   8   8   LDA #$08
01:8EE4   8   8   STA $02           ; Select settled state and return before copying the coordinates.
01:8EE6   8   8   RTS
```

### 01:8EE7

Continue free motion in the bounce substate.

```asm
; Source    M   X   Instruction       Interpretation
01:8EE7   8   8   JSL $00D919       ; Apply gravity and integrate while airborne.
01:8EEB   8   8   LDA #$FB
01:8EED   8   8   CMP $1D
01:8EEF   8   8   BMI $01:8EF3      ; Use the same high-byte comparison as free fall.
01:8EF1   8   8   STA $1D           ; Replace only the high byte when the branch falls through.
01:8EF3   8   8   JSR $8FA0         ; Copy the new integer position.
01:8EF6   8   8   JSR $8FB1         ; Check the alternate break rectangle.
01:8EF9   8   8   JMP $8F77         ; Tail-jump to player contact.
```

### 01:8EFC

Tick the lifetime only on a settled dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8EFC   8   8   LDA $3A
01:8EFE   8   8   BEQ $01:8F0A      ; Zero disables expiry.
01:8F00   8   8   DEC $3A           ; Decrement the remaining settled updates.
01:8F02   8   8   BNE $01:8F0A      ; A nonzero remainder skips the transition.
01:8F04   8   8   LDA #$0A
01:8F06   8   8   STA $02           ; Select shatter state $0A for the next subdispatch.
01:8F08   8   8   STZ $03           ; Reset its nested state.
01:8F0A   8   8   JSL $08C673       ; Advance animation even on the expiry update.
01:8F0E   8   8   JSR $8FB1         ; Perform the break test.
01:8F11   8   8   JMP $8F77         ; Continue with player contact without a follow copy.
```

### 01:8F6D

Deferred main-state cleanup for the ID $35 exception.

```asm
; Source    M   X   Instruction       Interpretation
01:8F6D   8   8   DEC $0A0D         ; Release the outgoing count.
01:8F70   8   8   DEC $0A82         ; Release the total count without touching $1F45.
01:8F73   8   8   JML $00DB67       ; Clear this weapon slot.
```

### 01:8FA0

Write integer positions to the captive after free movement.

```asm
; Source    M   X   Instruction       Interpretation
01:8FA0   8   8   REP #$30
01:8FA2  16  16   LDX $38           ; Resolve the retained enemy pointer.
01:8FA4  16  16   LDA $05
01:8FA6  16  16   STA $0005,X       ; Copy integer X, leaving receiver +$04 untouched.
01:8FA9  16  16   LDA $08
01:8FAB  16  16   STA $0008,X       ; Copy integer Y, leaving receiver +$07 untouched.
01:8FAE  16  16   SEP #$30          ; Restore both byte widths for the break helper.
01:8FB0   8   8   RTS
```

### 01:8FB1

Temporarily replace the collision box to test shattering.

```asm
; Source    M   X   Instruction       Interpretation
01:8FB1   8   8   REP #$10
01:8FB3   8  16   LDX #$B698
01:8FB6   8  16   STX $20           ; Install the break rectangle from $06:B698.
01:8FB8   8  16   LDX #$09D8        ; Use player record $09D8 as the other participant.
01:8FBB   8  16   JSL $08D865       ; Check overlap against the alternate rectangle.
01:8FBF   8  16   BCC $01:8FD3      ; No overlap goes directly to restoring the original rectangle.
01:8FC1   8  16   LDA $09F3         ; Read only the high byte of the player's horizontal velocity.
01:8FC4   8  16   BPL $01:8FC9      ; A nonnegative byte needs no negation.
01:8FC6   8  16   EOR #$FF          ; The byte at $01:8FC7 is the immediate operand of this complement.
01:8FC8   8  16   INC A
01:8FC9   8  16   CMP #$03
01:8FCB   8  16   BMI $01:8FD3      ; Magnitudes below three bypass shattering.
01:8FCD   8  16   LDA #$0A
01:8FCF   8  16   STA $02           ; Queue substate $0A.
01:8FD1   8  16   STZ $03           ; Reset the nested shatter state.
01:8FD3   8  16   LDX #$B69C
01:8FD6   8  16   STX $20           ; All exit paths restore the $06:B69C body rectangle.
01:8FD8   8  16   SEP #$10          ; Restore byte indexes.
01:8FDA   8   8   RTS
```

### 01:8F14

Shatter the crystal, then trigger the outer zero-draw cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:8F14   8   8   LDA #$02
01:8F16   8   8   STA $03           ; Mark nested state $02.
01:8F18   8   8   JSL $08E0F0       ; Request the impact effect.
01:8F1C   8   8   REP #$10
01:8F1E   8  16   LDY #$0007        ; Count down from seven for up to eight allocations.
01:8F21   8  16   JSL $00DAB1       ; Try to reserve an effect slot.
01:8F25   8  16   BNE $01:8F5C      ; Stop on the first allocation failure and continue to the common end.
01:8F27   8  16   INC $0000,X       ; Activate the slot.
01:8F2A   8  16   INC $0A0D         ; Increment the shared count for each success.
01:8F2D   8  16   LDA #$08
01:8F2F   8  16   STA $000A,X       ; Write effect ID $08.
01:8F32   8  16   JSL $08CB42       ; Request a random byte for the variant.
01:8F36   8  16   AND #$01
01:8F38   8  16   CLC
01:8F39   8  16   ADC #$25
01:8F3B   8  16   ORA #$80
01:8F3D   8  16   STA $000B,X       ; Store $A5 or $A6, including bit 7.
01:8F40   8  16   JSL $08CB42       ; Request a second byte for bit 6.
01:8F44   8  16   AND #$40
01:8F46   8  16   ORA $11
01:8F48   8  16   STA $0011,X       ; Merge that bit with the parent flags.
01:8F4B   8  16   REP #$20
01:8F4D  16  16   LDA $05
01:8F4F  16  16   STA $0005,X       ; Set the fragment integer X.
01:8F52  16  16   LDA $08
01:8F54  16  16   STA $0008,X       ; Set the fragment integer Y.
01:8F57  16  16   SEP #$20
01:8F59   8  16   DEY
01:8F5A   8  16   BPL $01:8F21      ; Repeat while the decremented index remains nonnegative.
01:8F5C   8  16   SEP #$10
01:8F5E   8   8   LDA #$2C
01:8F60   8   8   JSL $00851E       ; Request $2C even on early exit.
01:8F64   8   8   LDA #$08
01:8F66   8   8   JSL $08DFF5       ; Pass row $08 to the item helper.
01:8F6A   8   8   STZ $0E           ; Clear +$0E so the post-handler check retires both records on this dispatch.
01:8F6C   8   8   RTS
```

### 01:8F77

Player contact tail shared by free motion and the settled handler.

```asm
; Source    M   X   Instruction       Interpretation
01:8F77   8   8   LDA #$80
01:8F79   8   8   STA $2C           ; Initialize +$2C to $80.
01:8F7B   8   8   LDA $09DA         ; Read the player's +$02 byte.
01:8F7E   8   8   CMP #$24
01:8F80   8   8   BEQ $01:8F9F      ; Skip contact for player state $24.
01:8F82   8   8   CMP #$26
01:8F84   8   8   BEQ $01:8F9F      ; Skip state $26.
01:8F86   8   8   CMP #$28
01:8F88   8   8   BEQ $01:8F9F      ; Skip state $28.
01:8F8A   8   8   CMP #$2A
01:8F8C   8   8   BEQ $01:8F9F      ; Skip state $2A.
01:8F8E   8   8   JSL $08CC7F       ; Request the initial player displacement.
01:8F92   8   8   JSL $08D651       ; Call the second contact helper.
01:8F96   8   8   LDA $2C
01:8F98   8   8   LSR A
01:8F99   8   8   BCC $01:8F9F      ; Skip the final helper when bit 0 of +$2C was clear.
01:8F9B   8   8   JSL $08CD2E       ; Run the additional contact handler when bit 0 was set.
01:8F9F   8   8   RTS
```

## Sources

- `docs/parity/x2-crystal-hunter/README.md`
- `docs/parity/x2-crystal-hunter/contact-source.json`
- `docs/parity/x2-crystal-hunter/source.json`
- `tools/parity/extract_crystal_hunter_contact_source.py`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterControl.cs`

## Open questions

- Static control flow does not establish the ordering of every enemy callback, live collisions, rendering, or all resistance rows. A nonzero target pointer alone proves neither an accepted hit nor a capture.
- The existing contact extractor labels $01:8FC7 for 20 bytes as the follow routine. That address is the operand of EOR at $01:8FC6. The complete integer follow routine spans $01:8FA0 through $01:8FB0, 17 bytes. The $01:8E1E formation receipt also ends inside the call at $01:8E9C. Through its RTS the two handlers occupy $83 bytes.
- The admitted-hit scan shown here is the path through $08:D79A. Other callers may use different admission logic. This review does not assign a meaning to every special response or the optional WRAM link at receiver +$0C.
- Test the first landing and second landing separately from the free-motion frames when comparing target attachment, player contact and shattering. The static early returns alone do not establish a host discrepancy.
